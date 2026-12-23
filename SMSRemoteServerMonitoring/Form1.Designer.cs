
namespace SMSRemoteServerMonitoring
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebar = new FlowLayoutPanel();
            lblAppTitle = new Label();
            btnDashboard = new Button();
            btnServerMonitoring = new Button();
            btnPerformance = new Button();
            btnAlerts = new Button();
            btnHistory = new Button();
            btnReports = new Button();
            btnSettings = new Button();
            pnlHeader = new Panel();
            lblDashboardTitlelblDashboardTitle = new Label();
            pnlCPU = new Panel();
            lblCPUDescription = new Label();
            lblCPUValue = new Label();
            lblCPUTitle = new Label();
            pnlRAM = new Panel();
            lblRAMDescription = new Label();
            lblRAMValue = new Label();
            lblRAMTitle = new Label();
            pnlDisk = new Panel();
            lblDiskDescription = new Label();
            lblDiskValue = new Label();
            lblDiskTitle = new Label();
            pnlServer = new Panel();
            lblServerDescription = new Label();
            lblServerValue = new Label();
            lblServerTitle = new Label();
            pnlPerformance = new Panel();
            lblPerformanceTitle = new Label();
            agentTimer = new System.Windows.Forms.Timer(components);

            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlCPU.SuspendLayout();
            pnlRAM.SuspendLayout();
            pnlDisk.SuspendLayout();
            pnlServer.SuspendLayout();
            pnlPerformance.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnServerMonitoring);
            pnlSidebar.Controls.Add(btnPerformance);
            pnlSidebar.Controls.Add(btnAlerts);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.FlowDirection = FlowDirection.TopDown;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(10, 20, 10, 10);
            pnlSidebar.Size = new Size(230, 698);
            pnlSidebar.TabIndex = 0;
            pnlSidebar.WrapContents = false;

            // lblAppTitle
            lblAppTitle.BackColor = Color.Transparent;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.FromArgb(96, 165, 250);
            lblAppTitle.Location = new Point(13, 20);
            lblAppTitle.Margin = new Padding(3, 0, 3, 25);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(205, 55);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "SERVER MONITOR";
            lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;

            // btnDashboard
            btnDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(59, 130, 246);
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(13, 100);
            btnDashboard.Margin = new Padding(3, 0, 3, 8);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(205, 46);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "   Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;

            // btnServerMonitoring
            btnServerMonitoring.BackColor = Color.FromArgb(30, 41, 59);
            btnServerMonitoring.FlatAppearance.BorderSize = 0;
            btnServerMonitoring.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnServerMonitoring.FlatStyle = FlatStyle.Flat;
            btnServerMonitoring.Font = new Font("Segoe UI", 10F);
            btnServerMonitoring.ForeColor = Color.FromArgb(203, 213, 225);
            btnServerMonitoring.Location = new Point(13, 154);
            btnServerMonitoring.Margin = new Padding(3, 0, 3, 8);
            btnServerMonitoring.Name = "btnServerMonitoring";
            btnServerMonitoring.Size = new Size(205, 46);
            btnServerMonitoring.TabIndex = 2;
            btnServerMonitoring.Text = "   Server Monitoring";
            btnServerMonitoring.TextAlign = ContentAlignment.MiddleLeft;
            btnServerMonitoring.UseVisualStyleBackColor = false;

            // btnPerformance
            btnPerformance.BackColor = Color.FromArgb(30, 41, 59);
            btnPerformance.FlatAppearance.BorderSize = 0;
            btnPerformance.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnPerformance.FlatStyle = FlatStyle.Flat;
            btnPerformance.Font = new Font("Segoe UI", 10F);
            btnPerformance.ForeColor = Color.FromArgb(203, 213, 225);
            btnPerformance.Location = new Point(13, 208);
            btnPerformance.Margin = new Padding(3, 0, 3, 8);
            btnPerformance.Name = "btnPerformance";
            btnPerformance.Size = new Size(205, 46);
            btnPerformance.TabIndex = 3;
            btnPerformance.Text = "   Performance";
            btnPerformance.TextAlign = ContentAlignment.MiddleLeft;
            btnPerformance.UseVisualStyleBackColor = false;

            // btnAlerts
            btnAlerts.BackColor = Color.FromArgb(30, 41, 59);
            btnAlerts.FlatAppearance.BorderSize = 0;
            btnAlerts.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnAlerts.FlatStyle = FlatStyle.Flat;
            btnAlerts.Font = new Font("Segoe UI", 10F);
            btnAlerts.ForeColor = Color.FromArgb(203, 213, 225);
            btnAlerts.Location = new Point(13, 262);
            btnAlerts.Margin = new Padding(3, 0, 3, 8);
            btnAlerts.Name = "btnAlerts";
            btnAlerts.Size = new Size(205, 46);
            btnAlerts.TabIndex = 4;
            btnAlerts.Text = "   Alerts & SMS";
            btnAlerts.TextAlign = ContentAlignment.MiddleLeft;
            btnAlerts.UseVisualStyleBackColor = false;

            // btnHistory
            btnHistory.BackColor = Color.FromArgb(30, 41, 59);
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10F);
            btnHistory.ForeColor = Color.FromArgb(203, 213, 225);
            btnHistory.Location = new Point(13, 316);
            btnHistory.Margin = new Padding(3, 0, 3, 8);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(205, 46);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "   Monitoring History";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = false;

            // btnReports
            btnReports.BackColor = Color.FromArgb(30, 41, 59);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10F);
            btnReports.ForeColor = Color.FromArgb(203, 213, 225);
            btnReports.Location = new Point(13, 370);
            btnReports.Margin = new Padding(3, 0, 3, 8);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(205, 46);
            btnReports.TabIndex = 6;
            btnReports.Text = "   Reports & Analytics";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.UseVisualStyleBackColor = false;

            // btnSettings
            btnSettings.BackColor = Color.FromArgb(30, 41, 59);
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI", 10F);
            btnSettings.ForeColor = Color.FromArgb(203, 213, 225);
            btnSettings.Location = new Point(13, 424);
            btnSettings.Margin = new Padding(3, 0, 3, 8);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(205, 46);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "   Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = false;

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblDashboardTitlelblDashboardTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(230, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(952, 80);
            pnlHeader.TabIndex = 1;

            // lblDashboardTitlelblDashboardTitle
            lblDashboardTitlelblDashboardTitle.AutoSize = true;
            lblDashboardTitlelblDashboardTitle.BackColor = Color.Transparent;
            lblDashboardTitlelblDashboardTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblDashboardTitlelblDashboardTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDashboardTitlelblDashboardTitle.Location = new Point(28, 18);
            lblDashboardTitlelblDashboardTitle.Name = "lblDashboardTitlelblDashboardTitle";
            lblDashboardTitlelblDashboardTitle.Size = new Size(439, 45);
            lblDashboardTitlelblDashboardTitle.TabIndex = 0;
            lblDashboardTitlelblDashboardTitle.Text = "Server Monitoring Dashboard";

            // pnlCPU
            pnlCPU.BackColor = Color.White;
            pnlCPU.BorderStyle = BorderStyle.FixedSingle;
            pnlCPU.Controls.Add(lblCPUDescription);
            pnlCPU.Controls.Add(lblCPUValue);
            pnlCPU.Controls.Add(lblCPUTitle);
            pnlCPU.Location = new Point(261, 94);
            pnlCPU.Name = "pnlCPU";
            pnlCPU.Size = new Size(210, 130);
            pnlCPU.TabIndex = 2;

            // lblCPUDescription
            lblCPUDescription.AutoSize = true;
            lblCPUDescription.Font = new Font("Segoe UI", 9F);
            lblCPUDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblCPUDescription.Location = new Point(15, 95);
            lblCPUDescription.Name = "lblCPUDescription";
            lblCPUDescription.Size = new Size(142, 20);
            lblCPUDescription.TabIndex = 2;
            lblCPUDescription.Text = "Processor utilization";

            // lblCPUValue
            lblCPUValue.AutoSize = true;
            lblCPUValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblCPUValue.ForeColor = Color.FromArgb(37, 99, 235);
            lblCPUValue.Location = new Point(15, 35);
            lblCPUValue.Name = "lblCPUValue";
            lblCPUValue.Size = new Size(81, 57);
            lblCPUValue.TabIndex = 1;
            lblCPUValue.Text = "0%";

            // lblCPUTitle
            lblCPUTitle.AutoSize = true;
            lblCPUTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCPUTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblCPUTitle.Location = new Point(15, 8);
            lblCPUTitle.Name = "lblCPUTitle";
            lblCPUTitle.Size = new Size(111, 23);
            lblCPUTitle.TabIndex = 0;
            lblCPUTitle.Text = "CPU USAGE";

            // pnlRAM
            pnlRAM.BackColor = Color.White;
            pnlRAM.BorderStyle = BorderStyle.FixedSingle;
            pnlRAM.Controls.Add(lblRAMDescription);
            pnlRAM.Controls.Add(lblRAMValue);
            pnlRAM.Controls.Add(lblRAMTitle);
            pnlRAM.Location = new Point(495, 94);
            pnlRAM.Name = "pnlRAM";
            pnlRAM.Size = new Size(210, 130);
            pnlRAM.TabIndex = 3;
            pnlRAM.Paint += pnlRAM_Paint;

            // lblRAMDescription
            lblRAMDescription.AutoSize = true;
            lblRAMDescription.Font = new Font("Segoe UI", 9F);
            lblRAMDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblRAMDescription.Location = new Point(15, 95);
            lblRAMDescription.Name = "lblRAMDescription";
            lblRAMDescription.Size = new Size(136, 20);
            lblRAMDescription.TabIndex = 2;
            lblRAMDescription.Text = "Memory utilization";

            // lblRAMValue
            lblRAMValue.AutoSize = true;
            lblRAMValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblRAMValue.ForeColor = Color.FromArgb(147, 51, 234);
            lblRAMValue.Location = new Point(15, 35);
            lblRAMValue.Name = "lblRAMValue";
            lblRAMValue.Size = new Size(81, 57);
            lblRAMValue.TabIndex = 1;
            lblRAMValue.Text = "0%";

            // lblRAMTitle
            lblRAMTitle.AutoSize = true;
            lblRAMTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRAMTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblRAMTitle.Location = new Point(15, 8);
            lblRAMTitle.Name = "lblRAMTitle";
            lblRAMTitle.Size = new Size(118, 23);
            lblRAMTitle.TabIndex = 0;
            lblRAMTitle.Text = "RAM USAGE";
            lblRAMTitle.UseMnemonic = false;

            // pnlDisk
            pnlDisk.BackColor = Color.White;
            pnlDisk.BorderStyle = BorderStyle.FixedSingle;
            pnlDisk.Controls.Add(lblDiskDescription);
            pnlDisk.Controls.Add(lblDiskValue);
            pnlDisk.Controls.Add(lblDiskTitle);
            pnlDisk.Location = new Point(261, 246);
            pnlDisk.Name = "pnlDisk";
            pnlDisk.Size = new Size(210, 130);
            pnlDisk.TabIndex = 4;

            // lblDiskDescription
            lblDiskDescription.AutoSize = true;
            lblDiskDescription.Font = new Font("Segoe UI", 9F);
            lblDiskDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblDiskDescription.Location = new Point(15, 95);
            lblDiskDescription.Name = "lblDiskDescription";
            lblDiskDescription.Size = new Size(133, 20);
            lblDiskDescription.TabIndex = 2;
            lblDiskDescription.Text = "Storage utilization";

            // lblDiskValue
            lblDiskValue.AutoSize = true;
            lblDiskValue.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblDiskValue.ForeColor = Color.FromArgb(234, 88, 12);
            lblDiskValue.Location = new Point(15, 35);
            lblDiskValue.Name = "lblDiskValue";
            lblDiskValue.Size = new Size(81, 57);
            lblDiskValue.TabIndex = 1;
            lblDiskValue.Text = "0%";

            // lblDiskTitle
            lblDiskTitle.AutoSize = true;
            lblDiskTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDiskTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblDiskTitle.Location = new Point(15, 8);
            lblDiskTitle.Name = "lblDiskTitle";
            lblDiskTitle.Size = new Size(117, 23);
            lblDiskTitle.TabIndex = 0;
            lblDiskTitle.Text = "DISK USAGE";
            lblDiskTitle.UseMnemonic = false;

            // pnlServer
            pnlServer.BackColor = Color.White;
            pnlServer.BorderStyle = BorderStyle.FixedSingle;
            pnlServer.Controls.Add(lblServerDescription);
            pnlServer.Controls.Add(lblServerValue);
            pnlServer.Controls.Add(lblServerTitle);
            pnlServer.Location = new Point(495, 246);
            pnlServer.Name = "pnlServer";
            pnlServer.Size = new Size(210, 130);
            pnlServer.TabIndex = 5;

            // lblServerDescription
            lblServerDescription.AutoSize = true;
            lblServerDescription.Font = new Font("Segoe UI", 9F);
            lblServerDescription.ForeColor = Color.FromArgb(100, 116, 139);
            lblServerDescription.Location = new Point(15, 95);
            lblServerDescription.Name = "lblServerDescription";
            lblServerDescription.Size = new Size(128, 20);
            lblServerDescription.TabIndex = 2;
            lblServerDescription.Text = "Connection status";

            // lblServerValue
            lblServerValue.AutoSize = true;
            lblServerValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblServerValue.ForeColor = Color.FromArgb(22, 163, 74);
            lblServerValue.Location = new Point(15, 38);
            lblServerValue.Name = "lblServerValue";
            lblServerValue.Size = new Size(171, 50);
            lblServerValue.TabIndex = 1;
            lblServerValue.Text = "ONLINE";

            // lblServerTitle
            lblServerTitle.AutoSize = true;
            lblServerTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblServerTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblServerTitle.Location = new Point(15, 8);
            lblServerTitle.Name = "lblServerTitle";
            lblServerTitle.Size = new Size(149, 23);
            lblServerTitle.TabIndex = 0;
            lblServerTitle.Text = "SERVER STATUS";
            lblServerTitle.UseMnemonic = false;

            // pnlPerformance
            pnlPerformance.BackColor = Color.White;
            pnlPerformance.BorderStyle = BorderStyle.FixedSingle;
            pnlPerformance.Controls.Add(lblPerformanceTitle);
            pnlPerformance.Location = new Point(250, 440);
            pnlPerformance.Name = "pnlPerformance";
            pnlPerformance.Size = new Size(650, 230);
            pnlPerformance.TabIndex = 6;

            // lblPerformanceTitle
            lblPerformanceTitle.AutoSize = true;
            lblPerformanceTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPerformanceTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblPerformanceTitle.Location = new Point(15, 12);
            lblPerformanceTitle.Name = "lblPerformanceTitle";
            lblPerformanceTitle.Size = new Size(325, 28);
            lblPerformanceTitle.TabIndex = 0;
            lblPerformanceTitle.Text = "SERVER PERFORMANCE HISTORY";

            // agentTimer
            agentTimer.Interval = 2000;

            // Form1
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1182, 698);
            Controls.Add(pnlPerformance);
            Controls.Add(pnlServer);
            Controls.Add(pnlDisk);
            Controls.Add(pnlRAM);
            Controls.Add(pnlCPU);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SMS Remote Server Monitoring System";
            Load += Form1_Load;

            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCPU.ResumeLayout(false);
            pnlCPU.PerformLayout();
            pnlRAM.ResumeLayout(false);
            pnlRAM.PerformLayout();
            pnlDisk.ResumeLayout(false);
            pnlDisk.PerformLayout();
            pnlServer.ResumeLayout(false);
            pnlServer.PerformLayout();
            pnlPerformance.ResumeLayout(false);
            pnlPerformance.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel pnlSidebar;
        private Label lblAppTitle;
        private Button btnDashboard;
        private Button btnServerMonitoring;
        private Button btnPerformance;
        private Button btnAlerts;
        private Button btnHistory;
        private Button btnReports;
        private Button btnSettings;
        private Panel pnlHeader;
        private Label lblDashboardTitlelblDashboardTitle;
        private Panel pnlCPU;
        private Label lblCPUTitle;
        private Label lblCPUValue;
        private Label lblCPUDescription;
        private Panel pnlRAM;
        private Label lblRAMDescription;
        private Label lblRAMValue;
        private Label lblRAMTitle;
        private Panel pnlDisk;
        private Label lblDiskDescription;
        private Label lblDiskValue;
        private Label lblDiskTitle;
        private Panel pnlServer;
        private Label lblServerDescription;
        private Label lblServerValue;
        private Label lblServerTitle;
        private Panel pnlPerformance;
        private Label lblPerformanceTitle;
        private System.Windows.Forms.Timer agentTimer;
    }
}
