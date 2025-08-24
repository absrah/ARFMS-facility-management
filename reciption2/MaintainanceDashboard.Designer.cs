namespace Maintainance
{
    partial class MaintainanceDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStripDashboard = new MenuStrip();
            miFile = new ToolStripMenuItem();
            miExit = new ToolStripMenuItem();
            miMaintenance = new ToolStripMenuItem();
            miMySchedule = new ToolStripMenuItem();
            miRepairRequests = new ToolStripMenuItem();
            miReports = new ToolStripMenuItem();
            miHelp = new ToolStripMenuItem();
            miAbout = new ToolStripMenuItem();
            mainPanel = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnMySchedule = new Button();
            btnLogout = new Button();
            btnSupplies = new Button();
            btnTasks = new Button();
            btnRepair = new Button();
            lblHeader = new Label();
            panelMain = new Panel();
            menuStripDashboard.SuspendLayout();
            mainPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripDashboard
            // 
            menuStripDashboard.ImageScalingSize = new Size(20, 20);
            menuStripDashboard.Items.AddRange(new ToolStripItem[] { miFile, miMaintenance, miHelp });
            menuStripDashboard.Location = new Point(0, 0);
            menuStripDashboard.Name = "menuStripDashboard";
            menuStripDashboard.Size = new Size(800, 28);
            menuStripDashboard.TabIndex = 0;
            menuStripDashboard.Text = "menuStrip1";
            // 
            // miFile
            // 
            miFile.DropDownItems.AddRange(new ToolStripItem[] { miExit });
            miFile.Name = "miFile";
            miFile.Size = new Size(46, 24);
            miFile.Text = "File";
            // 
            // miExit
            // 
            miExit.Name = "miExit";
            miExit.Size = new Size(116, 26);
            miExit.Text = "Exit";
            miExit.Click += miExit_Click;
            // 
            // miMaintenance
            // 
            miMaintenance.DropDownItems.AddRange(new ToolStripItem[] { miMySchedule, miRepairRequests, miReports });
            miMaintenance.Name = "miMaintenance";
            miMaintenance.Size = new Size(108, 24);
            miMaintenance.Text = "Maintenance";
            // 
            // miMySchedule
            // 
            miMySchedule.Name = "miMySchedule";
            miMySchedule.Size = new Size(198, 26);
            miMySchedule.Text = "My Schedule";
            miMySchedule.Click += miMySchedule_Click;
            // 
            // miRepairRequests
            // 
            miRepairRequests.Name = "miRepairRequests";
            miRepairRequests.Size = new Size(198, 26);
            miRepairRequests.Text = "Repair Requests";
            // 
            // miReports
            // 
            miReports.Name = "miReports";
            miReports.Size = new Size(198, 26);
            miReports.Text = "Reports";
            // 
            // miHelp
            // 
            miHelp.DropDownItems.AddRange(new ToolStripItem[] { miAbout });
            miHelp.Name = "miHelp";
            miHelp.Size = new Size(55, 24);
            miHelp.Text = "Help";
            // 
            // miAbout
            // 
            miAbout.Name = "miAbout";
            miAbout.Size = new Size(133, 26);
            miAbout.Text = "About";
            miAbout.Click += miAbout_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.LightSteelBlue;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(tableLayoutPanel1);
            mainPanel.Controls.Add(lblHeader);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(10);
            mainPanel.Size = new Size(800, 422);
            mainPanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableLayoutPanel1.Controls.Add(btnSupplies, 0, 1);
            tableLayoutPanel1.Controls.Add(btnTasks, 1, 0);
            tableLayoutPanel1.Controls.Add(btnRepair, 2, 1);
            tableLayoutPanel1.Controls.Add(btnLogout, 1, 2);
            tableLayoutPanel1.Controls.Add(btnMySchedule, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 50);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(778, 360);
            tableLayoutPanel1.TabIndex = 11;
            // 
            // btnMySchedule
            // 
            btnMySchedule.Anchor = AnchorStyles.None;
            btnMySchedule.AutoSize = true;
            btnMySchedule.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnMySchedule.Location = new Point(336, 120);
            btnMySchedule.Name = "btnMySchedule";
            btnMySchedule.Size = new Size(103, 30);
            btnMySchedule.TabIndex = 6;
            btnMySchedule.Text = "My Schedule";
            btnMySchedule.UseVisualStyleBackColor = true;
            btnMySchedule.Click += btnMySchedule_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.None;
            btnLogout.AutoSize = true;
            btnLogout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogout.Location = new Point(355, 255);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(66, 30);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click_1;
            // 
            // btnSupplies
            // 
            btnSupplies.Anchor = AnchorStyles.None;
            btnSupplies.AutoSize = true;
            btnSupplies.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnSupplies.Location = new Point(67, 120);
            btnSupplies.Name = "btnSupplies";
            btnSupplies.Size = new Size(121, 30);
            btnSupplies.TabIndex = 10;
            btnSupplies.Text = "Supply Request";
            btnSupplies.UseVisualStyleBackColor = true;
            btnSupplies.Click += btnSupplies_Click;
            // 
            // btnTasks
            // 
            btnTasks.Anchor = AnchorStyles.None;
            btnTasks.AutoSize = true;
            btnTasks.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnTasks.Location = new Point(317, 30);
            btnTasks.Name = "btnTasks";
            btnTasks.Size = new Size(141, 30);
            btnTasks.TabIndex = 8;
            btnTasks.Text = "Maintenance Tasks";
            btnTasks.UseVisualStyleBackColor = true;
            btnTasks.Click += btnTasks_Click;
            // 
            // btnRepair
            // 
            btnRepair.Anchor = AnchorStyles.None;
            btnRepair.AutoSize = true;
            btnRepair.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRepair.Location = new Point(586, 120);
            btnRepair.Name = "btnRepair";
            btnRepair.Size = new Size(125, 30);
            btnRepair.TabIndex = 9;
            btnRepair.Text = "Repair Requests";
            btnRepair.UseVisualStyleBackColor = true;
            btnRepair.Click += btnRepair_Click;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.ForeColor = Color.DarkBlue;
            lblHeader.Location = new Point(10, 10);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(778, 40);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "ARFMS – Maintenance";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            lblHeader.Click += lblHeader_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Controls.Add(mainPanel);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 28);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(800, 422);
            panelMain.TabIndex = 1;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelMain);
            Controls.Add(menuStripDashboard);
            // MainMenuStrip = menuStripDashboard;
            Name = "Dashboard";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            // WindowState = FormWindowState.Maximized;
            menuStripDashboard.ResumeLayout(false);
            menuStripDashboard.PerformLayout();
            mainPanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripDashboard;
        private ToolStripMenuItem miFile;
        private ToolStripMenuItem miExit;
        private ToolStripMenuItem miMaintenance;
        private ToolStripMenuItem miMySchedule;
        private ToolStripMenuItem miRepairRequests;
        private ToolStripMenuItem miReports;
        private ToolStripMenuItem miHelp;
        private ToolStripMenuItem miAbout;
        private Panel mainPanel;
        private Label lblHeader;
        private Panel panelMain;
        private Button btnSupplies;
        private Button btnRepair;
        private Button btnTasks;
        private Button btnLogout;
        private Button btnMySchedule;
        private TableLayoutPanel tableLayoutPanel1;
    }
}