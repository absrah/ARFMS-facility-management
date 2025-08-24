namespace Maintainance
{
    partial class RepairForm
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
            lblRequester = new Label();
            cboRequester = new ComboBox();
            lblIssue = new Label();
            txtIssue = new TextBox();
            lblPriority = new Label();
            cboPriority = new ComboBox();
            lblRequestDate = new Label();
            dtRequestDate = new DateTimePicker();
            label1 = new Label();
            dtNeededBy = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            label3 = new Label();
            cboAssignedTo = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            lblFrom = new Label();
            dtFrom = new DateTimePicker();
            lblTo = new Label();
            dtTo = new DateTimePicker();
            lblFStatus = new Label();
            cboFilterStatus = new ComboBox();
            lblFAssigned = new Label();
            cboFilterAssignedTo = new ComboBox();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            dgvRepairs = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnDashboard = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRepairs).BeginInit();
            SuspendLayout();
            // 
            // lblRequester
            // 
            lblRequester.Anchor = AnchorStyles.Left;
            lblRequester.AutoSize = true;
            lblRequester.Location = new Point(12, 23);
            lblRequester.Name = "lblRequester";
            lblRequester.Size = new Size(78, 20);
            lblRequester.TabIndex = 2;
            lblRequester.Text = "Requester:";
            // 
            // cboRequester
            // 
            cboRequester.Anchor = AnchorStyles.None;
            cboRequester.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRequester.FormattingEnabled = true;
            cboRequester.Location = new Point(96, 20);
            cboRequester.Name = "cboRequester";
            cboRequester.Size = new Size(289, 28);
            cboRequester.TabIndex = 4;
            // 
            // lblIssue
            // 
            lblIssue.AutoSize = true;
            lblIssue.Location = new Point(19, 74);
            lblIssue.Name = "lblIssue";
            lblIssue.Size = new Size(44, 20);
            lblIssue.TabIndex = 5;
            lblIssue.Text = "Issue:";
            // 
            // txtIssue
            // 
            txtIssue.Location = new Point(96, 71);
            txtIssue.Multiline = true;
            txtIssue.Name = "txtIssue";
            txtIssue.ScrollBars = ScrollBars.Vertical;
            txtIssue.Size = new Size(289, 31);
            txtIssue.TabIndex = 6;
            // 
            // lblPriority
            // 
            lblPriority.Anchor = AnchorStyles.Left;
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(12, 117);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(59, 20);
            lblPriority.TabIndex = 7;
            lblPriority.Text = "Priority:";
            // 
            // cboPriority
            // 
            cboPriority.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.FormattingEnabled = true;
            cboPriority.Items.AddRange(new object[] { "Low", "Medium", "High", "Urgent" });
            cboPriority.Location = new Point(96, 117);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(289, 28);
            cboPriority.TabIndex = 8;
            // 
            // lblRequestDate
            // 
            lblRequestDate.Anchor = AnchorStyles.Left;
            lblRequestDate.AutoSize = true;
            lblRequestDate.Location = new Point(12, 163);
            lblRequestDate.Name = "lblRequestDate";
            lblRequestDate.Size = new Size(101, 20);
            lblRequestDate.TabIndex = 9;
            lblRequestDate.Text = "Request Date:";
            // 
            // dtRequestDate
            // 
            dtRequestDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtRequestDate.Format = DateTimePickerFormat.Short;
            dtRequestDate.Location = new Point(130, 163);
            dtRequestDate.Name = "dtRequestDate";
            dtRequestDate.Size = new Size(181, 27);
            dtRequestDate.TabIndex = 10;
            dtRequestDate.Value = new DateTime(2025, 8, 23, 17, 16, 29, 0);
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(12, 209);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 11;
            label1.Text = "Needed By:";
            // 
            // dtNeededBy
            // 
            dtNeededBy.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtNeededBy.Format = DateTimePickerFormat.Short;
            dtNeededBy.Location = new Point(119, 209);
            dtNeededBy.Name = "dtNeededBy";
            dtNeededBy.ShowCheckBox = true;
            dtNeededBy.Size = new Size(192, 27);
            dtNeededBy.TabIndex = 12;
            dtNeededBy.Value = new DateTime(2025, 8, 23, 17, 44, 18, 0);
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(19, 262);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 20);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status:";
            // 
            // cboStatus
            // 
            cboStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(new object[] { "waiting", "accept", "denied" });
            cboStatus.Location = new Point(96, 262);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(289, 28);
            cboStatus.TabIndex = 14;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(12, 313);
            label3.Name = "label3";
            label3.Size = new Size(92, 20);
            label3.TabIndex = 15;
            label3.Text = "Assigned To:";
            // 
            // cboAssignedTo
            // 
            cboAssignedTo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAssignedTo.FormattingEnabled = true;
            cboAssignedTo.Location = new Point(110, 313);
            cboAssignedTo.Name = "cboAssignedTo";
            cboAssignedTo.Size = new Size(275, 28);
            cboAssignedTo.TabIndex = 16;
            // 
            // lblNotes
            // 
            lblNotes.Anchor = AnchorStyles.None;
            lblNotes.Location = new Point(19, 360);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(51, 20);
            lblNotes.TabIndex = 17;
            lblNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Anchor = AnchorStyles.None;
            txtNotes.Location = new Point(96, 360);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(289, 30);
            txtNotes.TabIndex = 18;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(440, 20);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(46, 20);
            lblFrom.TabIndex = 19;
            lblFrom.Text = "From:";
            // 
            // dtFrom
            // 
            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(504, 18);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(104, 27);
            dtFrom.TabIndex = 20;
            dtFrom.Value = new DateTime(2025, 8, 23, 18, 55, 19, 0);
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(633, 23);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(28, 20);
            lblTo.TabIndex = 21;
            lblTo.Text = "To:";
            // 
            // dtTo
            // 
            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(684, 18);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(104, 27);
            dtTo.TabIndex = 22;
            dtTo.Value = new DateTime(2025, 8, 23, 18, 56, 11, 0);
            // 
            // lblFStatus
            // 
            lblFStatus.AutoSize = true;
            lblFStatus.Location = new Point(440, 74);
            lblFStatus.Name = "lblFStatus";
            lblFStatus.Size = new Size(52, 20);
            lblFStatus.TabIndex = 23;
            lblFStatus.Text = "Status:";
            // 
            // cboFilterStatus
            // 
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.FormattingEnabled = true;
            cboFilterStatus.Items.AddRange(new object[] { "All, waiting, accept, denied" });
            cboFilterStatus.Location = new Point(510, 74);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(217, 28);
            cboFilterStatus.TabIndex = 24;
            // 
            // lblFAssigned
            // 
            lblFAssigned.AutoSize = true;
            lblFAssigned.Location = new Point(440, 140);
            lblFAssigned.Name = "lblFAssigned";
            lblFAssigned.Size = new Size(72, 20);
            lblFAssigned.TabIndex = 27;
            lblFAssigned.Text = "Assigned:";
            // 
            // cboFilterAssignedTo
            // 
            cboFilterAssignedTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterAssignedTo.FormattingEnabled = true;
            cboFilterAssignedTo.Location = new Point(550, 140);
            cboFilterAssignedTo.Name = "cboFilterAssignedTo";
            cboFilterAssignedTo.Size = new Size(177, 28);
            cboFilterAssignedTo.TabIndex = 28;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(440, 202);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(221, 27);
            txtSearch.TabIndex = 29;
            // 
            // btnRefresh
            // 
            btnRefresh.AutoSize = true;
            btnRefresh.Location = new Point(684, 199);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 30);
            btnRefresh.TabIndex = 30;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // dgvRepairs
            // 
            dgvRepairs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRepairs.Location = new Point(440, 235);
            dgvRepairs.Name = "dgvRepairs";
            dgvRepairs.RowHeadersWidth = 51;
            dgvRepairs.Size = new Size(358, 214);
            dgvRepairs.TabIndex = 31;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 409);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(66, 29);
            btnAdd.TabIndex = 32;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(84, 409);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(76, 29);
            btnUpdate.TabIndex = 33;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(166, 409);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 29);
            btnDelete.TabIndex = 34;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(254, 409);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(65, 29);
            btnClear.TabIndex = 35;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(325, 409);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(94, 29);
            btnDashboard.TabIndex = 36;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // RepairForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDashboard);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvRepairs);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearch);
            Controls.Add(cboFilterAssignedTo);
            Controls.Add(lblFAssigned);
            Controls.Add(cboFilterStatus);
            Controls.Add(lblFStatus);
            Controls.Add(dtTo);
            Controls.Add(lblTo);
            Controls.Add(dtFrom);
            Controls.Add(lblFrom);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(cboAssignedTo);
            Controls.Add(label3);
            Controls.Add(cboStatus);
            Controls.Add(lblStatus);
            Controls.Add(dtNeededBy);
            Controls.Add(label1);
            Controls.Add(dtRequestDate);
            Controls.Add(lblRequestDate);
            Controls.Add(cboPriority);
            Controls.Add(lblPriority);
            Controls.Add(txtIssue);
            Controls.Add(lblIssue);
            Controls.Add(cboRequester);
            Controls.Add(lblRequester);
            Name = "RepairForm";
            Text = "Repair Form";
            ((System.ComponentModel.ISupportInitialize)dgvRepairs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRequester;
        private ComboBox cboRequester;
        private Label lblIssue;
        private TextBox txtIssue;
        private Label lblPriority;
        private ComboBox cboPriority;
        private Label lblRequestDate;
        private DateTimePicker dtRequestDate;
        private Label label1;
        private DateTimePicker dtNeededBy;
        private Label lblStatus;
        private ComboBox cboStatus;
        private Label label3;
        private ComboBox cboAssignedTo;
        private Label lblNotes;
        private TextBox txtNotes;
        private Label lblFrom;
        private DateTimePicker dtFrom;
        private Label lblTo;
        private DateTimePicker dtTo;
        private Label lblFStatus;
        private ComboBox cboFilterStatus;
        private Label lblFAssigned;
        private ComboBox cboFilterAssignedTo;
        private TextBox txtSearch;
        private Button btnRefresh;
        private DataGridView dgvRepairs;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnDashboard;
    }
}