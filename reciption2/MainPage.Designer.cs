namespace reciption2
{
    partial class MainPage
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
            SuspendLayout();
            // 
            // button4
            // 
            button4.Location = new Point(40, 117);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // bookingbtn
            // 
            bookingbtn.Location = new Point(314, 79);
            bookingbtn.Name = "bookingbtn";
            bookingbtn.Size = new Size(75, 23);
            bookingbtn.TabIndex = 4;
            bookingbtn.Text = "Booking";
            bookingbtn.UseVisualStyleBackColor = true;
            bookingbtn.Click += bookingbtn_Click;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(bookingbtn);
            Controls.Add(button4);
            Name = "MainPage";
            Size = new Size(816, 489);
            Load += UserControl1_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button button4;
        private Button bookingbtn;
    }
}
