namespace reciption2
{
    partial class recipt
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
            label1 = new Label();
            date = new Label();
            ID = new Label();
            label4 = new Label();
            label5 = new Label();
            studentEmail = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            studentName = new Label();
            facilityName = new Label();
            studentPhone = new Label();
            label13 = new Label();
            price = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(350, 22);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 0;
            label1.Text = "ARFMS";
            // 
            // date
            // 
            date.AutoSize = true;
            date.Location = new Point(12, 21);
            date.Name = "date";
            date.Size = new Size(83, 15);
            date.TabIndex = 1;
            date.Text = "YYYY-MM-DD";
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(93, 416);
            ID.Name = "ID";
            ID.Size = new Size(18, 15);
            ID.TabIndex = 2;
            ID.Text = "ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.Location = new Point(124, 109);
            label4.Name = "label4";
            label4.Size = new Size(100, 17);
            label4.TabIndex = 3;
            label4.Text = "Student Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label5.Location = new Point(124, 170);
            label5.Name = "label5";
            label5.Size = new Size(103, 17);
            label5.TabIndex = 4;
            label5.Text = "Student Phone:";
            // 
            // studentEmail
            // 
            studentEmail.AutoSize = true;
            studentEmail.Location = new Point(264, 231);
            studentEmail.Name = "studentEmail";
            studentEmail.Size = new Size(16, 15);
            studentEmail.TabIndex = 5;
            studentEmail.Text = "...";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label7.Location = new Point(124, 292);
            label7.Name = "label7";
            label7.Size = new Size(96, 17);
            label7.TabIndex = 6;
            label7.Text = "Facility Name:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label8.Location = new Point(124, 353);
            label8.Name = "label8";
            label8.Size = new Size(42, 17);
            label8.TabIndex = 7;
            label8.Text = "price:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(153, 39);
            label9.Name = "label9";
            label9.Size = new Size(174, 30);
            label9.TabIndex = 8;
            label9.Text = "Booking Receipt";
            // 
            // studentName
            // 
            studentName.AutoSize = true;
            studentName.Location = new Point(264, 109);
            studentName.Name = "studentName";
            studentName.Size = new Size(16, 15);
            studentName.TabIndex = 9;
            studentName.Text = "...";
            // 
            // facilityName
            // 
            facilityName.AutoSize = true;
            facilityName.Location = new Point(264, 292);
            facilityName.Name = "facilityName";
            facilityName.Size = new Size(16, 15);
            facilityName.TabIndex = 10;
            facilityName.Text = "...";
            // 
            // studentPhone
            // 
            studentPhone.AutoSize = true;
            studentPhone.Location = new Point(264, 170);
            studentPhone.Name = "studentPhone";
            studentPhone.Size = new Size(16, 15);
            studentPhone.TabIndex = 11;
            studentPhone.Text = "...";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label13.Location = new Point(124, 231);
            label13.Name = "label13";
            label13.Size = new Size(98, 17);
            label13.TabIndex = 12;
            label13.Text = "Student Email:";
            // 
            // price
            // 
            price.AutoSize = true;
            price.Location = new Point(264, 355);
            price.Name = "price";
            price.Size = new Size(16, 15);
            price.TabIndex = 13;
            price.Text = "...";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 414);
            label2.Name = "label2";
            label2.Size = new Size(79, 17);
            label2.TabIndex = 14;
            label2.Text = "ID number:";
            // 
            // recipt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 450);
            Controls.Add(label2);
            Controls.Add(price);
            Controls.Add(label13);
            Controls.Add(studentPhone);
            Controls.Add(facilityName);
            Controls.Add(studentName);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(studentEmail);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(ID);
            Controls.Add(date);
            Controls.Add(label1);
            Name = "recipt";
            Text = "recipt";
            Load += recipt_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label date;
        private Label ID;
        private Label label4;
        private Label label5;
        private Label studentEmail;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label studentName;
        private Label facilityName;
        private Label studentPhone;
        private Label label13;
        private Label price;
        private Label label2;
    }
}