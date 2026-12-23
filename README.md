# SMS-Based Remote Server Monitoring System

## Project Overview
The SMS-Based Remote Server Monitoring System is a C# Windows Forms application developed to monitor local and remote servers.

It monitors CPU usage, RAM usage, disk usage and server online/offline status. It also stores monitoring history and manages alerts through a SQL Server database.

## Technologies Used
- C#
- .NET 9
- Windows Forms
- Microsoft SQL Server Express
- SQL Server Management Studio (SSMS)
- LiveCharts
- HTTP Communication
- Visual Studio Community 2022

## Main Features
- Local Server Monitoring
- Remote Server Monitoring
- CPU Usage Monitoring
- RAM Usage Monitoring
- Disk Usage Monitoring
- Online/Offline Server Status
- Warning and Critical Alerts
- Monitoring History
- Reports and Analytics
- SQL Server Database Integration
- SMS Alert Logging (Demo Mode)

## Database Tables
- AdminUsers
- Servers
- MonitoringHistory
- Alerts
- AlertSettings
- SMSLogs

## Project Structure
- SMSRemoteServerMonitoring: Main Windows Forms application.
- RemoteMonitoringAgent: Console application that provides remote server monitoring data.
- SMS_Remote_Monitoring_ERD.drawio: Database ER diagram.
- SMS_Remote_Monitoring_ERD.png: ER diagram image.
- Documentation: Project documentation.

## Requirements
- Windows 10 or Windows 11
- Visual Studio 2022
- .NET 9 SDK
- SQL Server Express
- SQL Server Management Studio

## How to Run
1. Open the main solution in Visual Studio 2022.
2. Configure the SQL Server connection string according to your SQL Server instance.
3. Make sure the SMSRemoteMonitoringDB database is available.
4. Build and run the main Windows Forms application.
5. Run RemoteMonitoringAgent.exe on the computer that needs to be monitored.
6. For remote monitoring, enter the remote computer's IP address in the main application.
7. Ensure port 5000 is accessible between the computers.

## SMS Functionality
The current project records demo SMS alerts in the database. Actual SMS delivery requires integration with an SMS gateway.

## Developed By
- Abdul Rehman — Roll No. 31
- Muneeb — Roll No. 14

## University
University of Haveli, Kahuta, Azad Jammu & Kashmir

**Semester:** 4th Semester  
**Subject:** Advanced Database Management Systems (ADBMS)  
**Submitted To:** Sir Faisal Altaf  
**Submission Date:** 24 December 2026