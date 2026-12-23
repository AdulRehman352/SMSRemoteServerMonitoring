
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMSRemoteServerMonitoring
{
    public partial class Form2 : Form
    {
        private readonly string connectionString =
            "Server=MANI-PC;Database=SMSRemoteMonitoringDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private Label lblTotal = null!;
        private Label lblCPU = null!;
        private Label lblRAM = null!;
        private Label lblDisk = null!;
        private DataGridView dgvHistory = null!;
        private Label lblStatus = null!;
        private Button btnRefresh = null!;

        public Form2()
        {
            InitializeComponent();
            InitializeReportsUI();
            Load += async (s, e) => await LoadReportsAsync();
        }

        private void InitializeReportsUI()
        {
            Text = "Reports & Analytics";
            Size = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            MinimumSize = new Size(900, 600);

            Label title = new Label
            {
                Text = "REPORTS & ANALYTICS",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 60, 100),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Controls.Add(title);

            lblTotal = CreateCard("Total Records", 25, 80);
            lblCPU = CreateCard("Average CPU", 285, 80);
            lblRAM = CreateCard("Average RAM", 545, 80);
            lblDisk = CreateCard("Average Disk", 805, 80);

            btnRefresh = new Button
            {
                Text = "Refresh Reports",
                Location = new Point(25, 180),
                Size = new Size(160, 38),
                BackColor = Color.FromArgb(30, 90, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            btnRefresh.Click += async (s, e) =>
                await LoadReportsAsync();

            Controls.Add(btnRefresh);

            lblStatus = new Label
            {
                Text = "Loading...",
                Location = new Point(210, 190),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            Controls.Add(lblStatus);

            Label historyTitle = new Label
            {
                Text = "MONITORING HISTORY",
                Location = new Point(25, 240),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 60, 100)
            };

            Controls.Add(historyTitle);

            dgvHistory = new DataGridView
            {
                Location = new Point(25, 280),
                Size = new Size(1030, 360),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9),
                EnableHeadersVisualStyles = false
            };

            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 90, 160);

            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvHistory.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            Controls.Add(dgvHistory);
        }

        private Label CreateCard(string heading, int x, int y)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(240, 85),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label headingLabel = new Label
            {
                Text = heading,
                Location = new Point(12, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray
            };

            Label valueLabel = new Label
            {
                Text = "0",
                Location = new Point(12, 38),
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 90, 160)
            };

            panel.Controls.Add(headingLabel);
            panel.Controls.Add(valueLabel);
            Controls.Add(panel);

            return valueLabel;
        }

        private async Task LoadReportsAsync()
        {
            btnRefresh.Enabled = false;
            lblStatus.Text = "Loading reports...";

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string summaryQuery = @"
                    SELECT
                        COUNT(*) AS TotalRecords,
                        ISNULL(AVG(CAST(CPUUsage AS FLOAT)), 0) AS AverageCPU,
                        ISNULL(AVG(CAST(RAMUsage AS FLOAT)), 0) AS AverageRAM,
                        ISNULL(AVG(CAST(DiskUsage AS FLOAT)), 0) AS AverageDisk
                    FROM dbo.MonitoringHistory;";

                using SqlCommand summaryCommand =
                    new SqlCommand(summaryQuery, connection);

                using SqlDataReader reader =
                    await summaryCommand.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    lblTotal.Text =
                        Convert.ToInt32(reader["TotalRecords"]).ToString();

                    lblCPU.Text =
                        $"{Convert.ToDouble(reader["AverageCPU"]):F2}%";

                    lblRAM.Text =
                        $"{Convert.ToDouble(reader["AverageRAM"]):F2}%";

                    lblDisk.Text =
                        $"{Convert.ToDouble(reader["AverageDisk"]):F2}%";
                }

                await reader.CloseAsync();

                string historyQuery = @"
                    SELECT TOP 200
                        H.HistoryID,
                        S.ComputerName,
                        S.ServerType,
                        H.CPUUsage,
                        H.RAMUsage,
                        H.DiskUsage,
                        H.ServerStatus,
                        H.RecordedAt
                    FROM dbo.MonitoringHistory H
                    INNER JOIN dbo.Servers S
                        ON H.ServerID = S.ServerID
                    ORDER BY H.RecordedAt DESC;";

                using SqlCommand historyCommand =
                    new SqlCommand(historyQuery, connection);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(historyCommand);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvHistory.DataSource = table;

                dgvHistory.Columns["HistoryID"].HeaderText = "Record ID";
                dgvHistory.Columns["ComputerName"].HeaderText = "Server";
                dgvHistory.Columns["ServerType"].HeaderText = "Type";
                dgvHistory.Columns["CPUUsage"].HeaderText = "CPU %";
                dgvHistory.Columns["RAMUsage"].HeaderText = "RAM %";
                dgvHistory.Columns["DiskUsage"].HeaderText = "Disk %";
                dgvHistory.Columns["ServerStatus"].HeaderText = "Status";
                dgvHistory.Columns["RecordedAt"].HeaderText = "Date & Time";

                dgvHistory.Columns["RecordedAt"].DefaultCellStyle.Format =
                    "dd-MMM-yyyy hh:mm:ss tt";

                lblStatus.Text =
                    $"Report generated successfully. Records displayed: {table.Rows.Count}";
                lblStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Report Error: " + ex.Message;
                lblStatus.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Reports Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }
    }
}
