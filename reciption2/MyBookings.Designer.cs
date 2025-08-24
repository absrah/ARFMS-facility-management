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
            lblstudent.Location = new Point(140, 111);
            lblstudent.Margin = new Padding(2, 0, 2, 0);
            lblstudent.Name = "lblstudent";
            lblstudent.Size = new Size(54, 15);
            lblstudent.TabIndex = 0;
            lblstudent.Text = "Student :";
            lblstudent.Click += lblstudent_Click;
            // 
            // btndelete
            // 
            btndelete.Location = new Point(482, 353);
            btndelete.Margin = new Padding(2, 1, 2, 1);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(108, 23);
            btndelete.TabIndex = 2;
            btndelete.Text = "Delete Booking";
            btndelete.UseVisualStyleBackColor = true;
            btndelete.Click += btncancel_Click;
            // 
            // btnView
            // 
            btnView.Location = new Point(170, 378);
            btnView.Margin = new Padding(2, 1, 2, 1);
            btnView.Name = "btnView";
            btnView.Size = new Size(108, 23);
            btnView.TabIndex = 3;
            btnView.Text = "View Details";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;
            // 
            // dgvMyBookings
            // 
            dgvMyBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyBookings.Location = new Point(149, 145);
            dgvMyBookings.Margin = new Padding(2, 1, 2, 1);
            dgvMyBookings.Name = "dgvMyBookings";
            dgvMyBookings.RowHeadersWidth = 82;
            dgvMyBookings.Size = new Size(505, 197);
            dgvMyBookings.TabIndex = 4;
            dgvMyBookings.CellContentClick += dgvMyBookings_CellContentClick;
            // 
            // lblmyTitle
            // 
            lblmyTitle.AutoSize = true;
            lblmyTitle.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblmyTitle.Location = new Point(130, 78);
            lblmyTitle.Margin = new Padding(2, 0, 2, 0);
            lblmyTitle.Name = "lblmyTitle";
            lblmyTitle.Size = new Size(112, 25);
            lblmyTitle.TabIndex = 5;
            lblmyTitle.Text = "My Booking";
            lblmyTitle.Click += lblmyTitle_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(192, 353);
            btnEdit.Margin = new Padding(2, 1, 2, 1);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(108, 23);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit Booking";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(352, 378);
            btnPay.Margin = new Padding(2, 1, 2, 1);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(108, 23);
            btnPay.TabIndex = 7;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(553, 102);
            btnRefresh.Margin = new Padding(2, 1, 2, 1);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(108, 23);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnbackk
            // 
            btnbackk.Location = new Point(515, 378);
            btnbackk.Margin = new Padding(2, 1, 2, 1);
            btnbackk.Name = "btnbackk";
            btnbackk.Size = new Size(126, 22);
            btnbackk.TabIndex = 9;
            btnbackk.Text = "back to dashboard";
            btnbackk.UseVisualStyleBackColor = true;
            btnbackk.Click += btnbackk_Click;
            // 
            // MyBookings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnbackk);
            Controls.Add(btnRefresh);
            Controls.Add(btnPay);
            Controls.Add(btnEdit);
            Controls.Add(lblmyTitle);
            Controls.Add(dgvMyBookings);
            Controls.Add(btnView);
            Controls.Add(btndelete);
            Controls.Add(lblstudent);
            Margin = new Padding(2, 1, 2, 1);
            Name = "MyBookings";
            Size = new Size(816, 489);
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