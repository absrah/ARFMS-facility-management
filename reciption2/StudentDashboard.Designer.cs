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
            lblWelcome.Location = new Point(33, 31);
            lblWelcome.Margin = new Padding(2, 0, 2, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(57, 15);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(193, 31);
            lblTitle.Margin = new Padding(2, 0, 2, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(38, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "label2";
            // 
            // btnSearchFacilities
            // 
            btnSearchFacilities.Location = new Point(199, 327);
            btnSearchFacilities.Margin = new Padding(2, 1, 2, 1);
            btnSearchFacilities.Name = "btnSearchFacilities";
            btnSearchFacilities.Size = new Size(113, 22);
            btnSearchFacilities.TabIndex = 2;
            btnSearchFacilities.Text = "Search facilities";
            btnSearchFacilities.UseVisualStyleBackColor = true;
            btnSearchFacilities.Click += btnSearchFacilities_Click;
            // 
            // btnMyBookings
            // 
            btnMyBookings.Location = new Point(519, 327);
            btnMyBookings.Margin = new Padding(2, 1, 2, 1);
            btnMyBookings.Name = "btnMyBookings";
            btnMyBookings.Size = new Size(102, 22);
            btnMyBookings.TabIndex = 3;
            btnMyBookings.Text = "My Booking";
            btnMyBookings.UseVisualStyleBackColor = true;
            btnMyBookings.Click += btnMyBookings_Click;
            // 
            // btnReview
            // 
            btnReview.Location = new Point(519, 374);
            btnReview.Margin = new Padding(2, 1, 2, 1);
            btnReview.Name = "btnReview";
            btnReview.Size = new Size(102, 22);
            btnReview.TabIndex = 4;
            btnReview.Text = "Submit Review";
            btnReview.UseVisualStyleBackColor = true;
            btnReview.Click += btnReview_Click;
            // 
            // btnProfile
            // 
            btnProfile.Location = new Point(199, 374);
            btnProfile.Margin = new Padding(2, 1, 2, 1);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(113, 22);
            btnProfile.TabIndex = 5;
            btnProfile.Text = "Update Profile ";
            btnProfile.UseVisualStyleBackColor = true;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(367, 406);
            btnLogout.Margin = new Padding(2, 1, 2, 1);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 22);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnlogout_Click;
            // 
            // StudentDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnLogout);
            Controls.Add(btnProfile);
            Controls.Add(btnReview);
            Controls.Add(btnMyBookings);
            Controls.Add(btnSearchFacilities);
            Controls.Add(lblTitle);
            Controls.Add(lblWelcome);
            Margin = new Padding(2, 1, 2, 1);
            Name = "StudentDashboard";
            Size = new Size(816, 489);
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