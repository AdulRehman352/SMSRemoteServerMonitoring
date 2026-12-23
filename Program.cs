
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

class Program
{
    [StructLayout(LayoutKind.Sequential)]
    private struct FILETIME
    {
        public uint Low;
        public uint High;
    }

    [DllImport("kernel32.dll")]
    private static extern bool GetSystemTimes(out FILETIME idleTime, out FILETIME kernelTime, out FILETIME userTime);

    private static ulong previousIdle;
    private static ulong previousKernel;
    private static ulong previousUser;
    private static bool firstReading = true;

    [StructLayout(LayoutKind.Sequential)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX memory);

    static async Task Main()
    {
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://+:5000/");
        listener.Start();

        Console.WriteLine("Remote Monitoring Agent Started");
        Console.WriteLine("Listening on port 5000...");
        Console.WriteLine("Computer Name: " + Environment.MachineName);

        while (true)
        {
            HttpListenerContext context = await listener.GetContextAsync();

            try
            {
                double cpu = GetCpuUsage();
                double ram = GetRamUsage();
                double disk = GetDiskUsage();

                var data = new
                {
                    ComputerName = Environment.MachineName,
                    CPU = Math.Round(cpu, 2),
                    RAM = Math.Round(ram, 2),
                    Disk = Math.Round(disk, 2),
                    Status = "Online"
                };

                string json = JsonSerializer.Serialize(data);
                byte[] response = Encoding.UTF8.GetBytes(json);

                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = response.Length;

                await context.Response.OutputStream.WriteAsync(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                context.Response.Close();
            }
        }
    }

    private static double GetCpuUsage()
    {
        if (!GetSystemTimes(out FILETIME idle, out FILETIME kernel, out FILETIME user))
            return 0;

        ulong idleNow = ((ulong)idle.High << 32) | idle.Low;
        ulong kernelNow = ((ulong)kernel.High << 32) | kernel.Low;
        ulong userNow = ((ulong)user.High << 32) | user.Low;

        if (firstReading)
        {
            previousIdle = idleNow;
            previousKernel = kernelNow;
            previousUser = userNow;
            firstReading = false;
            return 0;
        }

        ulong idleDifference = idleNow - previousIdle;
        ulong kernelDifference = kernelNow - previousKernel;
        ulong userDifference = userNow - previousUser;
        ulong totalDifference = kernelDifference + userDifference;

        previousIdle = idleNow;
        previousKernel = kernelNow;
        previousUser = userNow;

        if (totalDifference == 0)
            return 0;

        double usage = (1.0 - (double)idleDifference / totalDifference) * 100.0;
        return Math.Clamp(usage, 0, 100);
    }

    private static double GetRamUsage()
    {
        MEMORYSTATUSEX memory = new MEMORYSTATUSEX();
        memory.dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>();

        if (!GlobalMemoryStatusEx(ref memory) || memory.ullTotalPhys == 0)
            return 0;

        double usedMemory = memory.ullTotalPhys - memory.ullAvailPhys;
        return (usedMemory / memory.ullTotalPhys) * 100;
    }

    private static double GetDiskUsage()
    {
        DriveInfo drive = new DriveInfo(@"C:\");

        if (!drive.IsReady || drive.TotalSize == 0)
            return 0;

        double usedSpace = drive.TotalSize - drive.AvailableFreeSpace;
        return (usedSpace / drive.TotalSize) * 100;
    }
}

