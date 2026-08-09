namespace StudentRole
{
    partial class StudentDashboard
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
            lblWelcome = new Label();
            lblTitle = new Label();
            btnSearchFacilities = new Button();
            btnMyBookings = new Button();
            btnReview = new Button();
            btnProfile = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(61, 66);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(211, 59);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(358, 66);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(147, 59);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label2";
            // 
            // btnSearchFacilities
            // 
            btnSearchFacilities.Location = new Point(163, 436);
            btnSearchFacilities.Name = "btnSearchFacilities";
            btnSearchFacilities.Size = new Size(210, 46);
            btnSearchFacilities.TabIndex = 2;
            btnSearchFacilities.Text = "Search facilities";
            btnSearchFacilities.UseVisualStyleBackColor = true;
            btnSearchFacilities.Click += btnSearchFacilities_Click;
            // 
            // btnMyBookings
            // 
            btnMyBookings.Location = new Point(758, 436);
            btnMyBookings.Name = "btnMyBookings";
            btnMyBookings.Size = new Size(189, 46);
            btnMyBookings.TabIndex = 3;
            btnMyBookings.Text = "My Booking";
            btnMyBookings.UseVisualStyleBackColor = true;
            btnMyBookings.Click += btnMyBookings_Click;
            // 
            // btnReview
            // 
            btnReview.Location = new Point(758, 535);
            btnReview.Name = "btnReview";
            btnReview.Size = new Size(189, 46);
            btnReview.TabIndex = 4;
            btnReview.Text = "Submit Review";
            btnReview.UseVisualStyleBackColor = true;
            btnReview.Click += btnReview_Click;
            // 
            // btnProfile
            // 
            btnProfile.Location = new Point(163, 535);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(210, 46);
            btnProfile.TabIndex = 5;
            btnProfile.Text = "Update Profile ";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(476, 603);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(174, 46);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnlogout_Click;
            // 
            // StudentDashboard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(btnLogout);
            Controls.Add(btnProfile);
            Controls.Add(btnReview);
            Controls.Add(btnMyBookings);
            Controls.Add(btnSearchFacilities);
            Controls.Add(lblTitle);
            Controls.Add(lblWelcome);
            Name = "StudentDashboard";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentDashboard";
            Load += StudentDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Label lblTitle;
        private Button btnSearchFacilities;
        private Button btnMyBookings;
        private Button btnReview;
        private Button btnProfile;
        private Button btnLogout;
    }
}