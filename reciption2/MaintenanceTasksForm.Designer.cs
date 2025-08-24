namespace Maintainance
{
    partial class MaintenanceTasksForm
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
            lblFrom = new Label();
            dtFrom = new DateTimePicker();
            dtTo = new DateTimePicker();
            lblStatusFilter = new Label();
            cboStatusFilter = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            dgvTasks = new DataGridView();
            lblStatusEdit = new Label();
            cboStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnMarkInProgress = new Button();
            btnMarkDone = new Button();
            btnDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTasks).BeginInit();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(525, 21);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 20);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From:";
            // 
            // dtFrom
            // 
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(525, 44);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(126, 27);
            dtFrom.TabIndex = 1;
            dtFrom.Value = new DateTime(2025, 8, 24, 2, 2, 22, 0);
            // 
            // dtTo
            // 
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(657, 44);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(131, 27);
            dtTo.TabIndex = 2;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(525, 90);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(49, 20);
            lblStatusFilter.TabIndex = 3;
            lblStatusFilter.Text = "Status";
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(525, 113);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(263, 28);
            cboStatusFilter.TabIndex = 4;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(525, 154);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(53, 20);
            lblSearch.TabIndex = 5;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(525, 177);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(263, 27);
            txtSearch.TabIndex = 6;
            txtSearch.Text = "Search. . . ";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(525, 222);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(263, 29);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // dgvTasks
            // 
            dgvTasks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTasks.Location = new Point(3, 4);
            dgvTasks.MultiSelect = false;
            dgvTasks.Name = "dgvTasks";
            dgvTasks.ReadOnly = true;
            dgvTasks.RowHeadersVisible = false;
            dgvTasks.RowHeadersWidth = 51;
            dgvTasks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTasks.Size = new Size(516, 258);
            dgvTasks.TabIndex = 8;
            // 
            // lblStatusEdit
            // 
            lblStatusEdit.AutoSize = true;
            lblStatusEdit.Location = new Point(13, 283);
            lblStatusEdit.Name = "lblStatusEdit";
            lblStatusEdit.Size = new Size(49, 20);
            lblStatusEdit.TabIndex = 9;
            lblStatusEdit.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(68, 283);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(194, 28);
            cboStatus.TabIndex = 10;
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(13, 329);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(48, 20);
            lblNotes.TabIndex = 11;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.AcceptsReturn = true;
            txtNotes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNotes.Location = new Point(68, 317);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(681, 96);
            txtNotes.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom;
            btnSave.Location = new Point(68, 419);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(134, 29);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnMarkInProgress
            // 
            btnMarkInProgress.Anchor = AnchorStyles.Bottom;
            btnMarkInProgress.Location = new Point(233, 419);
            btnMarkInProgress.Name = "btnMarkInProgress";
            btnMarkInProgress.Size = new Size(134, 29);
            btnMarkInProgress.TabIndex = 14;
            btnMarkInProgress.Text = "Mark In Progress";
            btnMarkInProgress.UseVisualStyleBackColor = true;
            // 
            // btnMarkDone
            // 
            btnMarkDone.Anchor = AnchorStyles.Bottom;
            btnMarkDone.Location = new Point(416, 419);
            btnMarkDone.Name = "btnMarkDone";
            btnMarkDone.Size = new Size(134, 29);
            btnMarkDone.TabIndex = 15;
            btnMarkDone.Text = "Mark Done";
            btnMarkDone.UseVisualStyleBackColor = true;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Bottom;
            btnDashboard.Location = new Point(584, 419);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(134, 29);
            btnDashboard.TabIndex = 16;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // MaintenanceTasksForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDashboard);
            Controls.Add(btnMarkDone);
            Controls.Add(btnMarkInProgress);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cboStatus);
            Controls.Add(lblStatusEdit);
            Controls.Add(dgvTasks);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(cboStatusFilter);
            Controls.Add(lblStatusFilter);
            Controls.Add(dtTo);
            Controls.Add(dtFrom);
            Controls.Add(lblFrom);
            Name = "MaintenanceTasksForm";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "Maintenance Tasks";
            // WindowState = FormWindowState.Maximized;
            Load += MaintenanceTasksForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTasks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private DateTimePicker dtFrom;
        private DateTimePicker dtTo;
        private Label lblStatusFilter;
        private ComboBox cboStatusFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private DataGridView dgvTasks;
        private Label lblStatusEdit;
        private ComboBox cboStatus;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnMarkInProgress;
        private Button btnMarkDone;
        private Button btnDashboard;
    }
}