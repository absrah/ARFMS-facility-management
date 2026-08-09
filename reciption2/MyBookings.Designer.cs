namespace StudentRole
{
    partial class MyBookings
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
            lblstudent = new Label();
            btndelete = new Button();
            btnView = new Button();
            dgvMyBookings = new DataGridView();
            lblmyTitle = new Label();
            btnEdit = new Button();
            btnPay = new Button();
            btnRefresh = new Button();
            btnbackk = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).BeginInit();
            SuspendLayout();
            // 
            // lblstudent
            // 
            lblstudent.AutoSize = true;
            lblstudent.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblstudent.Location = new Point(93, 78);
            lblstudent.Name = "lblstudent";
            lblstudent.Size = new Size(146, 45);
            lblstudent.TabIndex = 0;
            lblstudent.Text = "Student :";
            lblstudent.Click += lblstudent_Click;
            // 
            // btndelete
            // 
            btndelete.Location = new Point(711, 596);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(200, 50);
            btndelete.TabIndex = 2;
            btndelete.Text = "Delete Booking";
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btncancel_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(274, 652);
            btnView.Name = "btnView";
            btnView.Size = new Size(200, 50);
            btnView.TabIndex = 3;
            btnView.Text = "View Details";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // dgvMyBookings
            // 
            dgvMyBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyBookings.Location = new Point(93, 152);
            dgvMyBookings.Name = "dgvMyBookings";
            dgvMyBookings.RowHeadersWidth = 82;
            dgvMyBookings.Size = new Size(937, 420);
            dgvMyBookings.TabIndex = 4;
            dgvMyBookings.CellContentClick += dgvMyBookings_CellContentClick;
            // 
            // lblmyTitle
            // 
            lblmyTitle.AutoSize = true;
            lblmyTitle.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblmyTitle.Location = new Point(57, 9);
            lblmyTitle.Name = "lblmyTitle";
            lblmyTitle.Size = new Size(234, 50);
            lblmyTitle.TabIndex = 5;
            lblmyTitle.Text = "My Booking";
            lblmyTitle.Click += lblmyTitle_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(173, 596);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(200, 50);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit Booking";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(594, 652);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(200, 50);
            btnPay.TabIndex = 7;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(843, 60);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(200, 50);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnbackk
            // 
            btnbackk.Location = new Point(843, 652);
            btnbackk.Name = "btnbackk";
            btnbackk.Size = new Size(279, 46);
            btnbackk.TabIndex = 9;
            btnbackk.Text = "back to dashboard";
            btnbackk.UseVisualStyleBackColor = true;
            btnbackk.Click += btnbackk_Click;
            // 
            // MyBookings
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(btnbackk);
            Controls.Add(btnRefresh);
            Controls.Add(btnPay);
            Controls.Add(btnEdit);
            Controls.Add(lblmyTitle);
            Controls.Add(dgvMyBookings);
            Controls.Add(btnView);
            Controls.Add(btndelete);
            Controls.Add(lblstudent);
            Name = "MyBookings";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "MyBookings";
            Load += MyBookings_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblstudent;
        private Button btndelete;
        private Button btnView;
        private DataGridView dgvMyBookings;
        private Label lblmyTitle;
        private Button btnEdit;
        private Button btnPay;
        private Button btnRefresh;
        private Button btnbackk;
    }
}