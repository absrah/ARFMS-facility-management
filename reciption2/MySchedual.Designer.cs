namespace Maintainance
{
    partial class MyScheduleForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlFilters = new Panel();
            btnDashboard = new Button();
            btnClear = new Button();
            btnFilter = new Button();
            cboStatus = new ComboBox();
            lblFrom = new Label();
            lblStatus = new Label();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            lblTo = new Label();
            dgvSchedule = new DataGridView();
            colTaskID = new DataGridViewTextBoxColumn();
            colFacility = new DataGridViewTextBoxColumn();
            colScheduledAt = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colSummary = new DataGridViewTextBoxColumn();
            pnlFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).BeginInit();
            SuspendLayout();
            // 
            // pnlFilters
            // 
            pnlFilters.Controls.Add(btnDashboard);
            pnlFilters.Controls.Add(btnClear);
            pnlFilters.Controls.Add(btnFilter);
            pnlFilters.Controls.Add(cboStatus);
            pnlFilters.Controls.Add(lblFrom);
            pnlFilters.Controls.Add(lblStatus);
            pnlFilters.Controls.Add(dtFrom);
            pnlFilters.Controls.Add(dtTo);
            pnlFilters.Controls.Add(lblTo);
            pnlFilters.Dock = DockStyle.Top;
            pnlFilters.Location = new Point(0, 0);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(879, 70);
            pnlFilters.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(772, 21);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(94, 29);
            btnDashboard.TabIndex = 8;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnClear
            // 
            btnClear.AutoSize = true;
            btnClear.Location = new Point(672, 20);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnFilter
            // 
            btnFilter.AutoSize = true;
            btnFilter.Location = new Point(586, 20);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(80, 30);
            btnFilter.TabIndex = 6;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "All", "Pending", "In Progress", "Done" });
            cboStatus.Location = new Point(440, 20);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(140, 28);
            cboStatus.TabIndex = 5;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 25);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(380, 25);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status:";
            // 
            // dtFrom
            // 
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(65, 20);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(120, 27);
            dtFrom.TabIndex = 1;
            dtFrom.Value = new DateTime(2025, 8, 10, 0, 0, 0, 0);
            // 
            // dtTo
            // 
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(240, 20);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(120, 27);
            dtTo.TabIndex = 3;
            dtTo.Value = new DateTime(2025, 8, 25, 0, 0, 0, 0);
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(200, 25);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(28, 20);
            lblTo.TabIndex = 2;
            lblTo.Text = "To:";
            // 
            // dgvSchedule
            // 
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.AllowUserToDeleteRows = false;
            dgvSchedule.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSchedule.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSchedule.Columns.AddRange(new DataGridViewColumn[] { colTaskID, colFacility, colScheduledAt, colStatus, colSummary });
            dgvSchedule.Dock = DockStyle.Fill;
            dgvSchedule.Location = new Point(0, 70);
            dgvSchedule.Name = "dgvSchedule";
            dgvSchedule.ReadOnly = true;
            dgvSchedule.RowHeadersVisible = false;
            dgvSchedule.RowHeadersWidth = 51;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSchedule.Size = new Size(879, 380);
            dgvSchedule.TabIndex = 1;
            dgvSchedule.CellContentClick += dataGridView1_CellContentClick;
            // 
            // colTaskID
            // 
            colTaskID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTaskID.DataPropertyName = "TaskID";
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            colTaskID.DefaultCellStyle = dataGridViewCellStyle1;
            colTaskID.FillWeight = 8F;
            colTaskID.HeaderText = "Task ID";
            colTaskID.MinimumWidth = 75;
            colTaskID.Name = "colTaskID";
            colTaskID.ReadOnly = true;
            colTaskID.Width = 80;
            // 
            // colFacility
            // 
            colFacility.DataPropertyName = "Facility";
            colFacility.FillWeight = 20F;
            colFacility.HeaderText = "Facility";
            colFacility.MinimumWidth = 6;
            colFacility.Name = "colFacility";
            colFacility.ReadOnly = true;
            // 
            // colScheduledAt
            // 
            colScheduledAt.DataPropertyName = "ScheduledAt";
            dataGridViewCellStyle2.Format = "g";
            colScheduledAt.DefaultCellStyle = dataGridViewCellStyle2;
            colScheduledAt.FillWeight = 20F;
            colScheduledAt.HeaderText = "Scheduled At";
            colScheduledAt.MinimumWidth = 6;
            colScheduledAt.Name = "colScheduledAt";
            colScheduledAt.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 15F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colSummary
            // 
            colSummary.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSummary.DataPropertyName = "Summary";
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            colSummary.DefaultCellStyle = dataGridViewCellStyle3;
            colSummary.FillWeight = 35F;
            colSummary.HeaderText = "Summary";
            colSummary.MinimumWidth = 6;
            colSummary.Name = "colSummary";
            colSummary.ReadOnly = true;
            // 
            // MyScheduleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(879, 450);
            Controls.Add(dgvSchedule);
            Controls.Add(pnlFilters);
            // FormBorderStyle = FormBorderStyle.FixedDialog;
            // MaximizeBox = false;
            Name = "MyScheduleForm";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "My Schedule";
            Load += MyScheduleForm_Load;
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSchedule).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilters;
        private Label lblFrom;
        private DateTimePicker dtFrom;
        private Label lblTo;
        private DateTimePicker dtTo;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Button btnFilter;
        private DataGridView dgvSchedule;
        private DataGridViewTextBoxColumn colTaskID;
        private DataGridViewTextBoxColumn colFacility;
        private DataGridViewTextBoxColumn colScheduledAt;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colSummary;
        private Button btnClear;
        private Button btnDashboard;
    }
}
