namespace Maintainance
{
    partial class SupplyRequestForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            splitMain = new SplitContainer();
            tlpEditor = new TableLayoutPanel();
            lblItem = new Label();
            txtItemName = new TextBox();
            lblQuantity = new Label();
            flpQty = new FlowLayoutPanel();
            lblUnit = new Label();
            txtQuantity = new TextBox();
            txtUnit = new TextBox();
            lblPriority = new Label();
            cboPriority = new ComboBox();
            lblNeededBy = new Label();
            dtNeededBy = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnGrid = new TableLayoutPanel();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            btnClearFilters = new Button();
            btnClearEditor = new Button();
            btnDashboard = new Button();
            rightHost = new Panel();
            lblFilter = new Label();
            dgvRequests = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            tlpEditor.SuspendLayout();
            flpQty.SuspendLayout();
            btnGrid.SuspendLayout();
            rightHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 0);
            splitMain.Margin = new Padding(3, 2, 3, 2);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(tlpEditor);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(rightHost);
            splitMain.Size = new Size(700, 338);
            splitMain.SplitterDistance = 298;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 0;
            // 
            // tlpEditor
            // 
            tlpEditor.ColumnCount = 2;
            tlpEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpEditor.Controls.Add(lblItem, 0, 0);
            tlpEditor.Controls.Add(txtItemName, 1, 0);
            tlpEditor.Controls.Add(lblQuantity, 0, 1);
            tlpEditor.Controls.Add(flpQty, 1, 1);
            tlpEditor.Controls.Add(lblPriority, 0, 2);
            tlpEditor.Controls.Add(cboPriority, 1, 2);
            tlpEditor.Controls.Add(lblNeededBy, 0, 3);
            tlpEditor.Controls.Add(dtNeededBy, 1, 3);
            tlpEditor.Controls.Add(lblStatus, 0, 4);
            tlpEditor.Controls.Add(cboStatus, 1, 4);
            tlpEditor.Controls.Add(lblNotes, 0, 5);
            tlpEditor.Controls.Add(txtNotes, 1, 5);
            tlpEditor.Controls.Add(btnGrid, 0, 6);
            tlpEditor.Dock = DockStyle.Fill;
            tlpEditor.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpEditor.Location = new Point(0, 0);
            tlpEditor.Margin = new Padding(3, 2, 3, 2);
            tlpEditor.Name = "tlpEditor";
            tlpEditor.Padding = new Padding(10, 9, 10, 9);
            tlpEditor.RowCount = 8;
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 71F));
            tlpEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpEditor.Size = new Size(298, 338);
            tlpEditor.TabIndex = 0;
            // 
            // lblItem
            // 
            lblItem.Anchor = AnchorStyles.Left;
            lblItem.AutoSize = true;
            lblItem.Location = new Point(13, 12);
            lblItem.Name = "lblItem";
            lblItem.Size = new Size(31, 15);
            lblItem.TabIndex = 0;
            lblItem.Text = "Item";
            // 
            // txtItemName
            // 
            txtItemName.Dock = DockStyle.Fill;
            txtItemName.Location = new Point(110, 11);
            txtItemName.Margin = new Padding(3, 2, 3, 2);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(175, 23);
            txtItemName.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Left;
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(13, 34);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(53, 15);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity";
            // 
            // flpQty
            // 
            flpQty.AutoSize = true;
            flpQty.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpQty.Controls.Add(lblUnit);
            flpQty.Controls.Add(txtQuantity);
            flpQty.Controls.Add(txtUnit);
            flpQty.Dock = DockStyle.Fill;
            flpQty.Location = new Point(110, 33);
            flpQty.Margin = new Padding(3, 2, 3, 2);
            flpQty.Name = "flpQty";
            flpQty.Size = new Size(175, 18);
            flpQty.TabIndex = 3;
            flpQty.WrapContents = false;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(3, 0);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(29, 15);
            lblUnit.TabIndex = 0;
            lblUnit.Text = "Unit";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(38, 2);
            txtQuantity.Margin = new Padding(3, 2, 3, 2);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(70, 23);
            txtQuantity.TabIndex = 1;
            // 
            // txtUnit
            // 
            txtUnit.Location = new Point(114, 2);
            txtUnit.Margin = new Padding(3, 2, 3, 2);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(70, 23);
            txtUnit.TabIndex = 2;
            txtUnit.Text = "pcs";
            // 
            // lblPriority
            // 
            lblPriority.Anchor = AnchorStyles.Left;
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(13, 56);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(45, 15);
            lblPriority.TabIndex = 4;
            lblPriority.Text = "Priority";
            // 
            // cboPriority
            // 
            cboPriority.Dock = DockStyle.Fill;
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.Items.AddRange(new object[] { "low", "normal", "high", "urgent" });
            cboPriority.Location = new Point(110, 55);
            cboPriority.Margin = new Padding(3, 2, 3, 2);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(175, 23);
            cboPriority.TabIndex = 5;
            // 
            // lblNeededBy
            // 
            lblNeededBy.Anchor = AnchorStyles.Left;
            lblNeededBy.AutoSize = true;
            lblNeededBy.Location = new Point(13, 78);
            lblNeededBy.Name = "lblNeededBy";
            lblNeededBy.Size = new Size(64, 15);
            lblNeededBy.TabIndex = 6;
            lblNeededBy.Text = "Needed By";
            // 
            // dtNeededBy
            // 
            dtNeededBy.Dock = DockStyle.Fill;
            dtNeededBy.Format = DateTimePickerFormat.Short;
            dtNeededBy.Location = new Point(110, 77);
            dtNeededBy.Margin = new Padding(3, 2, 3, 2);
            dtNeededBy.Name = "dtNeededBy";
            dtNeededBy.ShowCheckBox = true;
            dtNeededBy.Size = new Size(175, 23);
            dtNeededBy.TabIndex = 7;
            dtNeededBy.Value = new DateTime(2025, 8, 23, 16, 23, 32, 0);
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(13, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 8;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.Dock = DockStyle.Fill;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "pending", "approved", "rejected", "fulfilled", "cancelled" });
            cboStatus.Location = new Point(110, 99);
            cboStatus.Margin = new Padding(3, 2, 3, 2);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(175, 23);
            cboStatus.TabIndex = 9;
            // 
            // lblNotes
            // 
            lblNotes.Anchor = AnchorStyles.Left;
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(13, 164);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(38, 15);
            lblNotes.TabIndex = 10;
            lblNotes.Text = "Notes";
            // 
            // txtNotes
            // 
            txtNotes.Dock = DockStyle.Fill;
            txtNotes.Location = new Point(110, 121);
            txtNotes.Margin = new Padding(3, 2, 3, 2);
            txtNotes.MinimumSize = new Size(4, 76);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(175, 101);
            txtNotes.TabIndex = 11;
            // 
            // btnGrid
            // 
            btnGrid.ColumnCount = 3;
            tlpEditor.SetColumnSpan(btnGrid, 2);
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            btnGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            btnGrid.Controls.Add(btnUpdate, 0, 0);
            btnGrid.Controls.Add(btnAdd, 1, 0);
            btnGrid.Controls.Add(btnDelete, 2, 0);
            btnGrid.Controls.Add(btnClearFilters, 1, 1);
            btnGrid.Controls.Add(btnClearEditor, 0, 1);
            btnGrid.Controls.Add(btnDashboard, 2, 1);
            btnGrid.Dock = DockStyle.Fill;
            btnGrid.Location = new Point(10, 224);
            btnGrid.Margin = new Padding(0);
            btnGrid.Name = "btnGrid";
            btnGrid.Padding = new Padding(9, 8, 9, 8);
            btnGrid.RowCount = 2;
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            btnGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            btnGrid.Size = new Size(278, 71);
            btnGrid.TabIndex = 0;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(12, 10);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(80, 22);
            btnUpdate.TabIndex = 0;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(98, 10);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 22);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(184, 10);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(82, 22);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClearFilters
            // 
            btnClearFilters.Location = new Point(98, 37);
            btnClearFilters.Margin = new Padding(3, 2, 3, 2);
            btnClearFilters.Name = "btnClearFilters";
            btnClearFilters.Size = new Size(80, 22);
            btnClearFilters.TabIndex = 4;
            btnClearFilters.Text = "Reset";
            btnClearFilters.UseVisualStyleBackColor = true;
            // 
            // btnClearEditor
            // 
            btnClearEditor.Location = new Point(12, 37);
            btnClearEditor.Margin = new Padding(3, 2, 3, 2);
            btnClearEditor.Name = "btnClearEditor";
            btnClearEditor.Size = new Size(80, 22);
            btnClearEditor.TabIndex = 3;
            btnClearEditor.Text = "Clear ";
            btnClearEditor.UseVisualStyleBackColor = true;
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(184, 37);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(82, 22);
            btnDashboard.TabIndex = 12;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            // 
            // rightHost
            // 
            rightHost.Controls.Add(lblFilter);
            rightHost.Controls.Add(dgvRequests);
            rightHost.Dock = DockStyle.Fill;
            rightHost.Location = new Point(0, 0);
            rightHost.Margin = new Padding(3, 2, 3, 2);
            rightHost.Name = "rightHost";
            rightHost.Padding = new Padding(7, 6, 7, 6);
            rightHost.Size = new Size(396, 338);
            rightHost.TabIndex = 0;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Dock = DockStyle.Top;
            lblFilter.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilter.Location = new Point(7, 6);
            lblFilter.Name = "lblFilter";
            lblFilter.Padding = new Padding(0, 3, 0, 0);
            lblFilter.Size = new Size(43, 22);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Filter";
            lblFilter.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.GridColor = Color.Gainsboro;
            dgvRequests.Location = new Point(7, 6);
            dgvRequests.Margin = new Padding(3, 2, 3, 2);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(382, 326);
            dgvRequests.TabIndex = 1;
            // 
            // SupplyRequestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(700, 338);
            Controls.Add(splitMain);
            Margin = new Padding(3, 2, 3, 2);
            Name = "SupplyRequestForm";
            Text = "Supply Requests";
            Load += SupplyRequestForm_Load;
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            tlpEditor.ResumeLayout(false);
            tlpEditor.PerformLayout();
            flpQty.ResumeLayout(false);
            flpQty.PerformLayout();
            btnGrid.ResumeLayout(false);
            rightHost.ResumeLayout(false);
            rightHost.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private TableLayoutPanel tlpEditor;
        private Label lblItem;
        private TextBox txtItemName;
        private Label lblQuantity;
        private Label lblPriority;
        private Label lblNeededBy;
        private Label lblStatus;
        private Label lblNotes;
        private FlowLayoutPanel flpQty;
        private Label lblUnit;
        private TextBox txtQuantity;
        private TextBox txtUnit;
        private ComboBox cboPriority;
        private DateTimePicker dtNeededBy;
        private ComboBox cboStatus;
        private TextBox txtNotes;
        private TableLayoutPanel btnGrid;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnClearFilters;
        private Button btnClearEditor;
        private Panel rightHost;
        private DataGridView dgvRequests;
        private Label lblFilter;
        private Button btnDashboard;
    }
}
