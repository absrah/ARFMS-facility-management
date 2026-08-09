namespace StudentRole
{
    partial class SearchFacilities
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
            cmbUni = new ComboBox();
            btnSearch = new Button();
            btnBook = new Button();
            btnBack = new Button();
            dgvFacilities = new DataGridView();
            lblsearch = new Label();
            lbluni = new Label();
            lbltype = new Label();
            cmbType = new ComboBox();
            lbldate = new Label();
            datetime = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvFacilities).BeginInit();
            SuspendLayout();
            // 
            // cmbUni
            // 
            cmbUni.FormattingEnabled = true;
            cmbUni.Location = new Point(149, 51);
            cmbUni.Margin = new Padding(2, 1, 2, 1);
            cmbUni.Name = "cmbUni";
            cmbUni.Size = new Size(132, 23);
            cmbUni.TabIndex = 0;
            cmbUni.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(500, 50);
            btnSearch.Margin = new Padding(2, 1, 2, 1);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(81, 22);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnBook
            // 
            btnBook.Location = new Point(421, 119);
            btnBook.Margin = new Padding(2, 1, 2, 1);
            btnBook.Name = "btnBook";
            btnBook.Size = new Size(137, 22);
            btnBook.TabIndex = 3;
            btnBook.Text = "book selected";
            btnBook.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(63, 119);
            btnBack.Margin = new Padding(2, 1, 2, 1);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(171, 22);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back to dashboard";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // dgvFacilities
            // 
            dgvFacilities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFacilities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacilities.Location = new Point(58, 164);
            dgvFacilities.Margin = new Padding(2, 1, 2, 1);
            dgvFacilities.Name = "dgvFacilities";
            dgvFacilities.ReadOnly = true;
            dgvFacilities.RowHeadersWidth = 82;
            dgvFacilities.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacilities.Size = new Size(513, 141);
            dgvFacilities.TabIndex = 5;
            dgvFacilities.CellContentClick += dgvFacilities_CellContentClick;
            // 
            // lblsearch
            // 
            lblsearch.AutoSize = true;
            lblsearch.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblsearch.Location = new Point(58, 13);
            lblsearch.Margin = new Padding(2, 0, 2, 0);
            lblsearch.Name = "lblsearch";
            lblsearch.Size = new Size(176, 30);
            lblsearch.TabIndex = 6;
            lblsearch.Text = "Search Facilities";
            lblsearch.Click += lblsearch_Click;
            // 
            // lbluni
            // 
            lbluni.AutoSize = true;
            lbluni.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbluni.Location = new Point(22, 51);
            lbluni.Margin = new Padding(2, 0, 2, 0);
            lbluni.Name = "lbluni";
            lbluni.Size = new Size(96, 21);
            lbluni.TabIndex = 7;
            lbluni.Text = "University :";
            // 
            // lbltype
            // 
            lbltype.AutoSize = true;
            lbltype.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltype.Location = new Point(297, 48);
            lbltype.Margin = new Padding(2, 0, 2, 0);
            lbltype.Name = "lbltype";
            lbltype.Size = new Size(54, 21);
            lbltype.TabIndex = 8;
            lbltype.Text = "Type :";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(360, 50);
            cmbType.Margin = new Padding(2, 1, 2, 1);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(132, 23);
            cmbType.TabIndex = 9;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // lbldate
            // 
            lbldate.AutoSize = true;
            lbldate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbldate.Location = new Point(22, 83);
            lbldate.Margin = new Padding(2, 0, 2, 0);
            lbldate.Name = "lbldate";
            lbldate.Size = new Size(115, 21);
            lbldate.TabIndex = 10;
            lbldate.Text = "Chose a date :";
            // 
            // datetime
            // 
            datetime.Location = new Point(149, 83);
            datetime.Margin = new Padding(2, 1, 2, 1);
            datetime.Name = "datetime";
            datetime.Size = new Size(217, 23);
            datetime.TabIndex = 11;
            // 
            // SearchFacilities
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(datetime);
            Controls.Add(lbldate);
            Controls.Add(cmbType);
            Controls.Add(lbltype);
            Controls.Add(lbluni);
            Controls.Add(lblsearch);
            Controls.Add(dgvFacilities);
            Controls.Add(btnBack);
            Controls.Add(btnBook);
            Controls.Add(btnSearch);
            Controls.Add(cmbUni);
            Margin = new Padding(2, 1, 2, 1);
            Name = "SearchFacilities";
            Size = new Size(632, 342);
            Load += SearchFacilities_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFacilities).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbUni;
        private Button btnSearch;
        private Button btnBook;
        private Button btnBack;
        private DataGridView dgvFacilities;
        private Label lblsearch;
        private Label lbluni;
        private Label lbltype;
        private ComboBox cmbType;
        private Label lbldate;
        private DateTimePicker datetime;
    }
}