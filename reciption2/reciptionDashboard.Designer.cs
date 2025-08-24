namespace reciption2
{
    partial class reciptionDashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button4 = new Button();
            bookingbtn = new Button();
            Feedback = new Button();
            label1 = new Label();
            name = new Label();
            label3 = new Label();
            btnLogOut = new Button();
            SuspendLayout();
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 14.25F);
            button4.Location = new Point(320, 226);
            button4.Name = "button4";
            button4.Size = new Size(178, 39);
            button4.TabIndex = 3;
            button4.Text = "Manage Students";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // bookingbtn
            // 
            bookingbtn.Font = new Font("Segoe UI", 14.25F);
            bookingbtn.Location = new Point(320, 271);
            bookingbtn.Name = "bookingbtn";
            bookingbtn.Size = new Size(178, 39);
            bookingbtn.TabIndex = 4;
            bookingbtn.Text = "Booking";
            bookingbtn.UseVisualStyleBackColor = true;
            bookingbtn.Click += bookingbtn_Click;
            // 
            // Feedback
            // 
            Feedback.Font = new Font("Segoe UI", 14.25F);
            Feedback.Location = new Point(320, 316);
            Feedback.Name = "Feedback";
            Feedback.Size = new Size(178, 39);
            Feedback.TabIndex = 5;
            Feedback.Text = "feedbacks";
            Feedback.UseVisualStyleBackColor = true;
            Feedback.UseWaitCursor = true;
            Feedback.Click += Feedback_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(271, 63);
            label1.Name = "label1";
            label1.Size = new Size(144, 40);
            label1.TabIndex = 6;
            label1.Text = "Welcome";
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            name.Location = new Point(417, 63);
            name.Name = "name";
            name.Size = new Size(88, 40);
            name.TabIndex = 7;
            name.Text = "name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(365, 125);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 8;
            label3.Text = "Reception Page";
            // 
            // btnLogOut
            // 
            btnLogOut.Font = new Font("Segoe UI", 14.25F);
            btnLogOut.Location = new Point(320, 361);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(178, 39);
            btnLogOut.TabIndex = 9;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.UseWaitCursor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // reciptionDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnLogOut);
            Controls.Add(label3);
            Controls.Add(name);
            Controls.Add(label1);
            Controls.Add(Feedback);
            Controls.Add(bookingbtn);
            Controls.Add(button4);
            Name = "reciptionDashboard";
            Size = new Size(816, 489);
            Load += MainPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button4;
        private Button bookingbtn;
        private Button Feedback;
        private Label label1;
        private Label name;
        private Label label3;
        private Button btnLogOut;
    }
}
