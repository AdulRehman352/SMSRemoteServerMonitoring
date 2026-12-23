
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMSRemoteServerMonitoring
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            "Server=MANI-PC;Database=SMSRemoteMonitoringDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private bool databaseErrorShown = false;
        private bool isLoadingAlerts = false;
        private bool isFetching = false;
        private bool isLoadingHistory = false;
        private bool isLoadingSettings = false;

        private CartesianChart cpuChart = null!;
        private CartesianChart ramChart = null!;
        private LineSeries<double> cpuSeries = null!;
        private LineSeries<double> ramSeries = null!;

        private double[] cpuValues = new double[10];
        private double[] ramValues = new double[10];

        private System.Windows.Forms.Timer monitoringTimer = null!;
        private System.Windows.Forms.Timer alertsRefreshTimer = null!;

        private ComboBox cmbServerMode = null!;
        private TextBox txtServerIP = null!;
        private Button btnConnect = null!;

        private GroupBox serverPanel = null!;
        private GroupBox alertsPanel = null!;

        private DataGridView dgvAlerts = null!;
        private Label lblAlertsStatus = null!;
        private Label lblSmsStatus = null!;

        private Panel historyPanel = null!;
        private DataGridView dgvHistory = null!;

        private Panel settingsPanel = null!;
        private ComboBox cmbSettingsServer = null!;
        private NumericUpDown numCPUWarning = null!;
        private NumericUpDown numCPUCritical = null!;
        private NumericUpDown numRAMWarning = null!;
        private NumericUpDown numRAMCritical = null!;
        private NumericUpDown numDiskWarning = null!;
        private NumericUpDown numDiskCritical = null!;

        private static readonly HttpClient agentClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(3)
        };

        public class AgentData
        {
            public string ComputerName { get; set; } = "";
            public double CPU { get; set; }
            public double RAM { get; set; }
            public double Disk { get; set; }
            public string Status { get; set; } = "";
        }

        public Form1()
        {
            InitializeComponent();

            ApplyProfessionalCardStyles();

            InitializeCharts();
            InitializeServerSelection();
            InitializeAlertsPanel();
            InitializeHistoryPanel();
            InitializeSettingsPanel();

            InitializeNavigation();

            InitializeMonitoring();
            InitializeAlertsRefresh();

            btnReports.Click += BtnReports_Click;
        }

        // PROFESSIONAL METRIC CARD STYLING

        private void ApplyProfessionalCardStyles()
        {
            StyleMetricCard(pnlCPU, Color.FromArgb(37, 99, 235));
            StyleMetricCard(pnlRAM, Color.FromArgb(147, 51, 234));
            StyleMetricCard(pnlDisk, Color.FromArgb(234, 88, 12));
            StyleMetricCard(pnlServer, Color.FromArgb(22, 163, 74));

            StyleMetricTitle(lblCPUTitle);
            StyleMetricTitle(lblRAMTitle);
            StyleMetricTitle(lblDiskTitle);
            StyleMetricTitle(lblServerTitle);

            StyleMetricDescription(lblCPUDescription);
            StyleMetricDescription(lblRAMDescription);
            StyleMetricDescription(lblDiskDescription);
            StyleMetricDescription(lblServerDescription);

            lblCPUValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblRAMValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblDiskValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblServerValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            pnlPerformance.BackColor = Color.White;
            pnlPerformance.BorderStyle = BorderStyle.FixedSingle;

            lblPerformanceTitle.ForeColor =
                Color.FromArgb(30, 41, 59);
        }

        private void StyleMetricCard(Panel panel, Color accentColor)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.None;

            panel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode =
                    System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using Pen borderPen = new Pen(
                    Color.FromArgb(226, 232, 240), 1);

                e.Graphics.DrawRectangle(
                    borderPen,
                    0,
                    0,
                    panel.Width - 1,
                    panel.Height - 1);

                using SolidBrush accentBrush =
                    new SolidBrush(accentColor);

                e.Graphics.FillRectangle(
                    accentBrush,
                    0,
                    0,
                    panel.Width,
                    5);
            };

            panel.Invalidate();
        }

        private void StyleMetricTitle(Label label)
        {
            label.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold);

            label.ForeColor =
                Color.FromArgb(51, 65, 85);
        }

        private void StyleMetricDescription(Label label)
        {
            label.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Regular);

            label.ForeColor =
                Color.FromArgb(100, 116, 139);
        }

        // NAVIGATION

        private void InitializeNavigation()
        {
            btnDashboard.Click += (s, e) => ShowPage("Dashboard");
            btnServerMonitoring.Click += (s, e) => ShowPage("Server Monitoring");
            btnPerformance.Click += (s, e) => ShowPage("Performance");

            btnAlerts.Click += async (s, e) =>
            {
                ShowPage("Alerts");
                await LoadAlertsAsync();
            };

            btnHistory.Click += async (s, e) =>
            {
                ShowPage("Monitoring History");
                await LoadHistoryAsync();
            };

            btnSettings.Click += async (s, e) =>
            {
                ShowPage("Settings");
                await LoadSettingsServersAsync();
            };

            ShowPage("Dashboard");
        }

        private void ShowPage(string page)
        {
            bool dashboard = page == "Dashboard";
            bool serverMonitoring = page == "Server Monitoring";
            bool performance = page == "Performance";
            bool alerts = page == "Alerts";
            bool history = page == "Monitoring History";
            bool settings = page == "Settings";

            pnlCPU.Visible = dashboard || serverMonitoring || performance;
            pnlRAM.Visible = dashboard || serverMonitoring || performance;
            pnlDisk.Visible = dashboard || serverMonitoring;
            pnlServer.Visible = dashboard || serverMonitoring;

            pnlPerformance.Visible = dashboard || performance;
            serverPanel.Visible = dashboard || serverMonitoring;

            alertsPanel.Visible = alerts;
            historyPanel.Visible = history;
            settingsPanel.Visible = settings;

            SetNavigationButton(btnDashboard, dashboard);
            SetNavigationButton(btnServerMonitoring, serverMonitoring);
            SetNavigationButton(btnPerformance, performance);
            SetNavigationButton(btnAlerts, alerts);
            SetNavigationButton(btnHistory, history);
            SetNavigationButton(btnSettings, settings);

            if (page == "Dashboard")
            {
                pnlPerformance.Location = new Point(250, 440);
                pnlPerformance.Size = new Size(650, 230);

                cpuChart.Location = new Point(20, 45);
                cpuChart.Size = new Size(290, 160);

                ramChart.Location = new Point(340, 45);
                ramChart.Size = new Size(290, 160);

                serverPanel.Location = new Point(920, 440);
            }
            else if (page == "Performance")
            {
                pnlPerformance.Location = new Point(270, 180);
                pnlPerformance.Size = new Size(850, 350);

                cpuChart.Location = new Point(20, 55);
                cpuChart.Size = new Size(390, 250);

                ramChart.Location = new Point(430, 55);
                ramChart.Size = new Size(390, 250);
            }
            else if (page == "Server Monitoring")
            {
                serverPanel.Location = new Point(700, 400);
            }

            if (alerts)
                alertsPanel.BringToFront();
            else if (history)
                historyPanel.BringToFront();
            else if (settings)
                settingsPanel.BringToFront();

            if (serverPanel.Visible)
                serverPanel.BringToFront();

            if (dashboard || serverMonitoring || performance)
                pnlPerformance.BringToFront();
        }

        private void SetNavigationButton(Button button, bool active)
        {
            button.BackColor = active
                ? Color.FromArgb(37, 99, 235)
                : Color.FromArgb(30, 41, 59);

            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
        }

        private void BtnReports_Click(object? sender, EventArgs e)
        {
            using (Form2 reportsForm = new Form2())
            {
                reportsForm.ShowDialog(this);
            }
        }

        // CHARTS

        private void InitializeCharts()
        {
            cpuSeries = new LineSeries<double>
            {
                Name = "CPU Usage (%)",
                Values = cpuValues,
                Fill = null,
                GeometrySize = 8
            };

            cpuChart = new CartesianChart
            {
                Location = new Point(20, 45),
                Size = new Size(290, 160),
                Series = new ISeries[] { cpuSeries },
                YAxes = new Axis[]
                {
                    new Axis
                    {
                        Name = "CPU %",
                        MinLimit = 0,
                        MaxLimit = 100
                    }
                }
            };

            ramSeries = new LineSeries<double>
            {
                Name = "RAM Usage (%)",
                Values = ramValues,
                Fill = null,
                GeometrySize = 8
            };

            ramChart = new CartesianChart
            {
                Location = new Point(340, 45),
                Size = new Size(290, 160),
                Series = new ISeries[] { ramSeries },
                YAxes = new Axis[]
                {
                    new Axis
                    {
                        Name = "RAM %",
                        MinLimit = 0,
                        MaxLimit = 100
                    }
                }
            };

            pnlPerformance.Controls.Add(cpuChart);
            pnlPerformance.Controls.Add(ramChart);
        }

        // SERVER CONNECTION PANEL

        private void InitializeServerSelection()
        {
            serverPanel = new GroupBox
            {
                Text = "SERVER CONNECTION",
                Location = new Point(920, 440),
                Size = new Size(260, 230),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            Label lblMode = new Label
            {
                Text = "Select Monitoring Mode:",
                Location = new Point(15, 30),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            cmbServerMode = new ComboBox
            {
                Location = new Point(15, 55),
                Size = new Size(220, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9)
            };

            cmbServerMode.Items.AddRange(new object[]
            {
                "Local Computer",
                "Remote Server"
            });

            cmbServerMode.SelectedIndex = 0;

            Label lblIP = new Label
            {
                Text = "Remote Server IP Address:",
                Location = new Point(15, 95),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };

            txtServerIP = new TextBox
            {
                Location = new Point(15, 120),
                Size = new Size(220, 25),
                Enabled = false,
                PlaceholderText = "Enter server IP address"
            };

            btnConnect = new Button
            {
                Text = "Check Connection",
                Location = new Point(15, 160),
                Size = new Size(220, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            cmbServerMode.SelectedIndexChanged += CmbServerMode_SelectedIndexChanged;
            btnConnect.Click += BtnConnect_Click;

            serverPanel.Controls.Add(lblMode);
            serverPanel.Controls.Add(cmbServerMode);
            serverPanel.Controls.Add(lblIP);
            serverPanel.Controls.Add(txtServerIP);
            serverPanel.Controls.Add(btnConnect);

            Controls.Add(serverPanel);
            serverPanel.BringToFront();

            lblServerValue.Text = "Connecting...";
        }

        // ALERTS PANEL

        private void InitializeAlertsPanel()
        {
            alertsPanel = new GroupBox
            {
                Text = "SYSTEM ALERTS - WARNING & CRITICAL",
                Location = new Point(250, 100),
                Size = new Size(900, 550),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Visible = false
            };

            lblAlertsStatus = new Label
            {
                Text = "Loading alerts...",
                Location = new Point(15, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray
            };

            lblSmsStatus = new Label
            {
                Text = "SMS Demo: Initializing...",
                Location = new Point(500, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            dgvAlerts = new DataGridView
            {
                Location = new Point(15, 55),
                Size = new Size(870, 475),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9),
                EnableHeadersVisualStyles = false
            };

            dgvAlerts.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 90, 160);

            dgvAlerts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvAlerts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvAlerts.ColumnHeadersHeight = 32;
            dgvAlerts.RowTemplate.Height = 28;

            dgvAlerts.CellFormatting += DgvAlerts_CellFormatting;

            alertsPanel.Controls.Add(lblAlertsStatus);
            alertsPanel.Controls.Add(lblSmsStatus);
            alertsPanel.Controls.Add(dgvAlerts);

            Controls.Add(alertsPanel);
        }

        private void InitializeAlertsRefresh()
        {
            alertsRefreshTimer = new System.Windows.Forms.Timer
            {
                Interval = 5000
            };

            alertsRefreshTimer.Tick += async (sender, e) =>
            {
                await LoadAlertsAsync();
            };

            alertsRefreshTimer.Start();
            _ = LoadAlertsAsync();
        }

        private async Task LoadAlertsAsync()
        {
            if (isLoadingAlerts)
                return;

            isLoadingAlerts = true;

            try
            {
                await ProcessDemoSmsAsync();

                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string query = @"
                    SELECT TOP 50
                        A.AlertID,
                        S.ComputerName,
                        A.MetricName,
                        A.AlertLevel,
                        A.AlertMessage,
                        A.AlertTime
                    FROM dbo.Alerts A
                    INNER JOIN dbo.Servers S
                        ON A.ServerID = S.ServerID
                    ORDER BY A.AlertTime DESC;";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvAlerts.DataSource = table;

                if (dgvAlerts.Columns.Contains("AlertID"))
                    dgvAlerts.Columns["AlertID"]!.Visible = false;

                if (dgvAlerts.Columns.Contains("ComputerName"))
                    dgvAlerts.Columns["ComputerName"]!.HeaderText = "Server";

                if (dgvAlerts.Columns.Contains("MetricName"))
                    dgvAlerts.Columns["MetricName"]!.HeaderText = "Metric";

                if (dgvAlerts.Columns.Contains("AlertLevel"))
                    dgvAlerts.Columns["AlertLevel"]!.HeaderText = "Level";

                if (dgvAlerts.Columns.Contains("AlertMessage"))
                    dgvAlerts.Columns["AlertMessage"]!.HeaderText = "Message";

                if (dgvAlerts.Columns.Contains("AlertTime"))
                {
                    dgvAlerts.Columns["AlertTime"]!.HeaderText = "Date & Time";

                    dgvAlerts.Columns["AlertTime"]!.DefaultCellStyle.Format =
                        "dd-MMM-yyyy hh:mm:ss tt";
                }

                lblAlertsStatus.Text = table.Rows.Count == 0
                    ? "No alerts found."
                    : $"Latest Alerts: {table.Rows.Count}";

                lblAlertsStatus.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblAlertsStatus.Text =
                    "Unable to load alerts: " + ex.Message;

                lblAlertsStatus.ForeColor = Color.Red;
            }
            finally
            {
                isLoadingAlerts = false;
            }
        }

        private async Task ProcessDemoSmsAsync()
        {
            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string insertQuery = @"
                    INSERT INTO dbo.SMSLogs
                    (
                        AlertID,
                        PhoneNumber,
                        Message,
                        SMSStatus,
                        SentAt
                    )
                    SELECT
                        A.AlertID,
                        'DEMO-MODE',
                        LEFT(
                            CONCAT(
                                'SMS DEMO: ',
                                A.AlertLevel,
                                ' alert on ',
                                S.ComputerName,
                                '. ',
                                A.MetricName,
                                ': ',
                                A.AlertMessage
                            ),
                            500
                        ),
                        'Demo - Not Sent',
                        GETDATE()
                    FROM dbo.Alerts A
                    INNER JOIN dbo.Servers S
                        ON A.ServerID = S.ServerID
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM dbo.SMSLogs L
                        WHERE L.AlertID = A.AlertID
                    );";

                using SqlCommand insertCommand =
                    new SqlCommand(insertQuery, connection);

                await insertCommand.ExecuteNonQueryAsync();

                using SqlCommand countCommand =
                    new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.SMSLogs;",
                        connection);

                int totalLogs =
                    Convert.ToInt32(
                        await countCommand.ExecuteScalarAsync());

                lblSmsStatus.Text =
                    $"SMS Demo Logs: {totalLogs} (Not Sent)";

                lblSmsStatus.ForeColor = Color.DarkBlue;
            }
            catch (Exception ex)
            {
                lblSmsStatus.Text =
                    "SMS Demo Error: " + ex.Message;

                lblSmsStatus.ForeColor = Color.Red;
            }
        }

        private void DgvAlerts_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvAlerts.Columns[e.ColumnIndex].Name == "AlertLevel"
                && e.Value != null)
            {
                string level = e.Value.ToString() ?? "";

                if (level.Equals(
                    "Critical",
                    StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor = Color.MistyRose;
                    e.CellStyle.ForeColor = Color.DarkRed;

                    e.CellStyle.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (level.Equals(
                    "Warning",
                    StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor = Color.LemonChiffon;
                    e.CellStyle.ForeColor = Color.DarkOrange;

                    e.CellStyle.Font =
                        new Font("Segoe UI", 9, FontStyle.Bold);
                }
            }
        }

        // MONITORING HISTORY

        private void InitializeHistoryPanel()
        {
            historyPanel = new Panel
            {
                Location = new Point(250, 100),
                Size = new Size(900, 550),
                BackColor = Color.White,
                Visible = false
            };

            Label title = new Label
            {
                Text = "MONITORING HISTORY",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 60, 100)
            };

            Button refreshButton = new Button
            {
                Text = "Refresh History",
                Location = new Point(730, 10),
                Size = new Size(150, 35),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            refreshButton.Click += async (s, e) =>
                await LoadHistoryAsync();

            dgvHistory = new DataGridView
            {
                Location = new Point(10, 60),
                Size = new Size(870, 470),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9)
            };

            historyPanel.Controls.Add(title);
            historyPanel.Controls.Add(refreshButton);
            historyPanel.Controls.Add(dgvHistory);

            Controls.Add(historyPanel);
        }

        private async Task LoadHistoryAsync()
        {
            if (isLoadingHistory)
                return;

            isLoadingHistory = true;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string query = @"
                    SELECT TOP 200
                        H.HistoryID,
                        S.ComputerName,
                        H.CPUUsage,
                        H.RAMUsage,
                        H.DiskUsage,
                        H.ServerStatus,
                        H.RecordedAt
                    FROM dbo.MonitoringHistory H
                    INNER JOIN dbo.Servers S
                        ON H.ServerID = S.ServerID
                    ORDER BY H.RecordedAt DESC;";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvHistory.DataSource = table;

                if (dgvHistory.Columns.Contains("HistoryID"))
                    dgvHistory.Columns["HistoryID"]!.Visible = false;

                if (dgvHistory.Columns.Contains("ComputerName"))
                    dgvHistory.Columns["ComputerName"]!.HeaderText = "Server";

                if (dgvHistory.Columns.Contains("CPUUsage"))
                    dgvHistory.Columns["CPUUsage"]!.HeaderText = "CPU %";

                if (dgvHistory.Columns.Contains("RAMUsage"))
                    dgvHistory.Columns["RAMUsage"]!.HeaderText = "RAM %";

                if (dgvHistory.Columns.Contains("DiskUsage"))
                    dgvHistory.Columns["DiskUsage"]!.HeaderText = "Disk %";

                if (dgvHistory.Columns.Contains("ServerStatus"))
                    dgvHistory.Columns["ServerStatus"]!.HeaderText = "Status";

                if (dgvHistory.Columns.Contains("RecordedAt"))
                {
                    dgvHistory.Columns["RecordedAt"]!.HeaderText =
                        "Recorded At";

                    dgvHistory.Columns["RecordedAt"]!.DefaultCellStyle.Format =
                        "dd-MMM-yyyy hh:mm:ss tt";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load monitoring history:\n" + ex.Message,
                    "History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingHistory = false;
            }
        }

        // ALERT SETTINGS

        private void InitializeSettingsPanel()
        {
            settingsPanel = new Panel
            {
                Location = new Point(250, 100),
                Size = new Size(900, 550),
                BackColor = Color.White,
                Visible = false
            };

            Label title = new Label
            {
                Text = "ALERT SETTINGS",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 60, 100)
            };

            Label serverLabel = new Label
            {
                Text = "Select Server:",
                Location = new Point(20, 75),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cmbSettingsServer = new ComboBox
            {
                Location = new Point(180, 70),
                Size = new Size(300, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbSettingsServer.SelectedIndexChanged += async (s, e) =>
            {
                if (!isLoadingSettings)
                    await LoadSelectedSettingsAsync();
            };

            numCPUWarning = CreateThresholdInput(180, 150);
            numCPUCritical = CreateThresholdInput(180, 195);
            numRAMWarning = CreateThresholdInput(180, 240);
            numRAMCritical = CreateThresholdInput(180, 285);
            numDiskWarning = CreateThresholdInput(180, 330);
            numDiskCritical = CreateThresholdInput(180, 375);

            AddSettingsLabel("CPU Warning (%)", 20, 155);
            AddSettingsLabel("CPU Critical (%)", 20, 200);
            AddSettingsLabel("RAM Warning (%)", 20, 245);
            AddSettingsLabel("RAM Critical (%)", 20, 290);
            AddSettingsLabel("Disk Warning (%)", 20, 335);
            AddSettingsLabel("Disk Critical (%)", 20, 380);

            Button saveButton = new Button
            {
                Text = "Save Alert Settings",
                Location = new Point(180, 440),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            saveButton.Click += SaveSettings_Click;

            Label note = new Label
            {
                Text = "Warning and Critical values control automatic database alerts.",
                Location = new Point(20, 505),
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9)
            };

            settingsPanel.Controls.Add(title);
            settingsPanel.Controls.Add(serverLabel);
            settingsPanel.Controls.Add(cmbSettingsServer);
            settingsPanel.Controls.Add(numCPUWarning);
            settingsPanel.Controls.Add(numCPUCritical);
            settingsPanel.Controls.Add(numRAMWarning);
            settingsPanel.Controls.Add(numRAMCritical);
            settingsPanel.Controls.Add(numDiskWarning);
            settingsPanel.Controls.Add(numDiskCritical);
            settingsPanel.Controls.Add(saveButton);
            settingsPanel.Controls.Add(note);

            Controls.Add(settingsPanel);
        }

        private NumericUpDown CreateThresholdInput(int x, int y)
        {
            return new NumericUpDown
            {
                Location = new Point(x, y),
                Size = new Size(150, 30),
                Minimum = 0,
                Maximum = 100,
                DecimalPlaces = 2,
                Increment = 1,
                Font = new Font("Segoe UI", 10)
            };
        }

        private void AddSettingsLabel(string text, int x, int y)
        {
            settingsPanel.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            });
        }

        private async Task LoadSettingsServersAsync()
        {
            if (isLoadingSettings)
                return;

            isLoadingSettings = true;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                using SqlCommand command = new SqlCommand(
                    "SELECT ServerID, ComputerName FROM dbo.Servers ORDER BY ComputerName;",
                    connection);

                using SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbSettingsServer.DataSource = null;
                cmbSettingsServer.DisplayMember = "ComputerName";
                cmbSettingsServer.ValueMember = "ServerID";
                cmbSettingsServer.DataSource = table;

                if (table.Rows.Count > 0)
                    await LoadSelectedSettingsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load server settings:\n" + ex.Message,
                    "Settings Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingSettings = false;
            }
        }

        private async Task LoadSelectedSettingsAsync()
        {
            if (cmbSettingsServer.SelectedItem is not DataRowView row)
                return;

            int serverID = Convert.ToInt32(row["ServerID"]);

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                string query = @"
                    SELECT TOP 1
                        CPUWarning,
                        CPUCritical,
                        RAMWarning,
                        RAMCritical,
                        DiskWarning,
                        DiskCritical
                    FROM dbo.AlertSettings
                    WHERE ServerID = @ServerID;";

                using SqlCommand command =
                    new SqlCommand(query, connection);

                command.Parameters.Add("@ServerID", SqlDbType.Int).Value =
                    serverID;

                using SqlDataReader reader =
                    await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    numCPUWarning.Value =
                        Convert.ToDecimal(reader["CPUWarning"]);

                    numCPUCritical.Value =
                        Convert.ToDecimal(reader["CPUCritical"]);

                    numRAMWarning.Value =
                        Convert.ToDecimal(reader["RAMWarning"]);

                    numRAMCritical.Value =
                        Convert.ToDecimal(reader["RAMCritical"]);

                    numDiskWarning.Value =
                        Convert.ToDecimal(reader["DiskWarning"]);

                    numDiskCritical.Value =
                        Convert.ToDecimal(reader["DiskCritical"]);
                }
                else
                {
                    numCPUWarning.Value = 70;
                    numCPUCritical.Value = 90;
                    numRAMWarning.Value = 75;
                    numRAMCritical.Value = 90;
                    numDiskWarning.Value = 80;
                    numDiskCritical.Value = 95;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to read alert thresholds:\n" + ex.Message,
                    "Settings Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void SaveSettings_Click(object? sender, EventArgs e)
        {
            if (cmbSettingsServer.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Please select a server first.");
                return;
            }

            if (numCPUWarning.Value >= numCPUCritical.Value ||
                numRAMWarning.Value >= numRAMCritical.Value ||
                numDiskWarning.Value >= numDiskCritical.Value)
            {
                MessageBox.Show(
                    "Each Warning value must be lower than its Critical value.",
                    "Invalid Thresholds",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int serverID = Convert.ToInt32(row["ServerID"]);

            try
            {
                using SqlConnection connection =
                    new SqlConnection(connectionString);

                await connection.OpenAsync();

                using SqlTransaction transaction =
                    connection.BeginTransaction();

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM dbo.AlertSettings
                        WHERE ServerID = @ServerID
                    )
                    BEGIN
                        UPDATE dbo.AlertSettings
                        SET CPUWarning = @CPUWarning,
                            CPUCritical = @CPUCritical,
                            RAMWarning = @RAMWarning,
                            RAMCritical = @RAMCritical,
                            DiskWarning = @DiskWarning,
                            DiskCritical = @DiskCritical
                        WHERE ServerID = @ServerID;
                    END
                    ELSE
                    BEGIN
                        INSERT INTO dbo.AlertSettings
                        (
                            ServerID,
                            CPUWarning,
                            CPUCritical,
                            RAMWarning,
                            RAMCritical,
                            DiskWarning,
                            DiskCritical
                        )
                        VALUES
                        (
                            @ServerID,
                            @CPUWarning,
                            @CPUCritical,
                            @RAMWarning,
                            @RAMCritical,
                            @DiskWarning,
                            @DiskCritical
                        );
                    END;";

                using SqlCommand command =
                    new SqlCommand(query, connection, transaction);

                command.Parameters.Add("@ServerID", SqlDbType.Int).Value =
                    serverID;

                command.Parameters.AddWithValue(
                    "@CPUWarning", numCPUWarning.Value);

                command.Parameters.AddWithValue(
                    "@CPUCritical", numCPUCritical.Value);

                command.Parameters.AddWithValue(
                    "@RAMWarning", numRAMWarning.Value);

                command.Parameters.AddWithValue(
                    "@RAMCritical", numRAMCritical.Value);

                command.Parameters.AddWithValue(
                    "@DiskWarning", numDiskWarning.Value);

                command.Parameters.AddWithValue(
                    "@DiskCritical", numDiskCritical.Value);

                await command.ExecuteNonQueryAsync();

                transaction.Commit();

                MessageBox.Show(
                    "Alert settings saved successfully.",
                    "Settings Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save settings:\n" + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SERVER MODE

        private void CmbServerMode_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            bool remoteMode = cmbServerMode.SelectedIndex == 1;

            txtServerIP.Enabled = remoteMode;
            lblServerValue.Text = "Not Connected";

            cpuValues = new double[10];
            ramValues = new double[10];

            cpuSeries.Values = cpuValues;
            ramSeries.Values = ramValues;
        }

        private string GetAgentUrl()
        {
            string host;

            if (cmbServerMode.SelectedIndex == 0)
            {
                host = "localhost";
            }
            else
            {
                host = txtServerIP.Text.Trim();

                if (!IPAddress.TryParse(host, out _))
                    throw new Exception(
                        "Please enter a valid server IP address.");
            }

            return $"http://{host}:5000/";
        }

        private async Task<int> GetServerIDAsync(SqlConnection connection)
        {
            string serverType =
                cmbServerMode.SelectedIndex == 0 ? "Local" : "Remote";

            string ipAddress =
                cmbServerMode.SelectedIndex == 0
                    ? "localhost"
                    : txtServerIP.Text.Trim();

            string query = @"
                SELECT TOP 1 ServerID
                FROM dbo.Servers
                WHERE ServerType = @ServerType
                AND IPAddress = @IPAddress;";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@ServerType", SqlDbType.NVarChar, 20).Value =
                serverType;

            command.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 50).Value =
                ipAddress;

            object? result = await command.ExecuteScalarAsync();

            if (result == null || result == DBNull.Value)
                throw new Exception(
                    "Server record not found in Servers table. Check the IP and ServerType in SSMS.");

            return Convert.ToInt32(result);
        }

        // SAVE MONITORING DATA

        private async Task SaveMonitoringDataAsync(AgentData data)
        {
            using SqlConnection connection =
                new SqlConnection(connectionString);

            await connection.OpenAsync();

            int serverID = await GetServerIDAsync(connection);

            using SqlCommand command =
                new SqlCommand("dbo.sp_SaveMonitoringHistory", connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@ServerID", SqlDbType.Int).Value =
                serverID;

            SqlParameter cpuParameter =
                command.Parameters.Add("@CPUUsage", SqlDbType.Decimal);

            cpuParameter.Precision = 5;
            cpuParameter.Scale = 2;
            cpuParameter.Value = Math.Round(data.CPU, 2);

            SqlParameter ramParameter =
                command.Parameters.Add("@RAMUsage", SqlDbType.Decimal);

            ramParameter.Precision = 5;
            ramParameter.Scale = 2;
            ramParameter.Value = Math.Round(data.RAM, 2);

            SqlParameter diskParameter =
                command.Parameters.Add("@DiskUsage", SqlDbType.Decimal);

            diskParameter.Precision = 5;
            diskParameter.Scale = 2;
            diskParameter.Value = Math.Round(data.Disk, 2);

            command.Parameters.Add(
                "@ServerStatus",
                SqlDbType.NVarChar,
                20).Value = data.Status;

            await command.ExecuteNonQueryAsync();
        }

        // MANUAL CONNECTION CHECK

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            btnConnect.Text = "Checking...";

            try
            {
                string json =
                    await agentClient.GetStringAsync(GetAgentUrl());

                AgentData? data =
                    JsonSerializer.Deserialize<AgentData>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (data == null)
                    throw new Exception("Invalid Agent response.");

                lblServerValue.Text = "Online";

                MessageBox.Show(
                    $"Agent Connected Successfully!\n\n" +
                    $"Computer: {data.ComputerName}\n" +
                    $"CPU: {data.CPU:F2}%\n" +
                    $"RAM: {data.RAM:F2}%\n" +
                    $"Disk: {data.Disk:F2}%",
                    "Connection Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblServerValue.Text = "Offline";

                MessageBox.Show(
                    "Agent Connection Failed:\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnConnect.Enabled = true;
                btnConnect.Text = "Check Connection";
            }
        }

        // LIVE MONITORING

        private void InitializeMonitoring()
        {
            monitoringTimer = new System.Windows.Forms.Timer
            {
                Interval = 2000
            };

            monitoringTimer.Tick += MonitoringTimer_Tick;
            monitoringTimer.Start();
        }

        private async void MonitoringTimer_Tick(
            object? sender, EventArgs e)
        {
            if (isFetching)
                return;

            isFetching = true;

            try
            {
                string json =
                    await agentClient.GetStringAsync(GetAgentUrl());

                AgentData? data =
                    JsonSerializer.Deserialize<AgentData>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (data == null)
                    throw new Exception("Invalid Agent response.");

                cpuValues =
                    cpuValues.Skip(1).Append(data.CPU).ToArray();

                cpuSeries.Values = cpuValues;

                ramValues =
                    ramValues.Skip(1).Append(data.RAM).ToArray();

                ramSeries.Values = ramValues;

                lblCPUValue.Text = $"{data.CPU:F0}%";
                lblRAMValue.Text = $"{data.RAM:F0}%";
                lblDiskValue.Text = $"{data.Disk:F0}%";
                lblServerValue.Text = data.Status;

                lblServerValue.ForeColor =
                    data.Status.Equals(
                        "Online",
                        StringComparison.OrdinalIgnoreCase)
                    ? Color.FromArgb(22, 163, 74)
                    : Color.FromArgb(220, 38, 38);

                try
                {
                    await SaveMonitoringDataAsync(data);
                    databaseErrorShown = false;
                }
                catch (Exception dbEx)
                {
                    if (!databaseErrorShown)
                    {
                        databaseErrorShown = true;

                        MessageBox.Show(
                            "SQL Database Error:\n\n" + dbEx.Message,
                            "Database Connection Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch
            {
                lblServerValue.Text = "Offline";
                lblServerValue.ForeColor =
                    Color.FromArgb(220, 38, 38);
            }
            finally
            {
                isFetching = false;
            }
        }

        // FORM EVENTS

        private void pnlRAM_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            monitoringTimer?.Stop();
            monitoringTimer?.Dispose();

            alertsRefreshTimer?.Stop();
            alertsRefreshTimer?.Dispose();

            base.OnFormClosed(e);
        }
    }
}
