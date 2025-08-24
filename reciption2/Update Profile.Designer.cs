namespace StudentRole
{
    partial class Update_Profile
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
            lblNamef = new Label();
            lblEmail = new Label();
            lblPhone = new Label();
            lblIDu = new Label();
            lblPassword = new Label();
            lblTitleu = new Label();
            txtEmail = new TextBox();
            txtName = new TextBox();
            txtPhone = new TextBox();
            txtIDu = new TextBox();
            txtPassword = new TextBox();
            btnSave = new Button();
            btnCancelu = new Button();
            btnReset = new Button();
            btnbacku = new Button();
            SuspendLayout();
            // 
            // lblNamef
            // 
            lblNamef.AutoSize = true;
            lblNamef.Location = new Point(58, 146);
            lblNamef.Name = "lblNamef";
            lblNamef.Size = new Size(135, 32);
            lblNamef.TabIndex = 0;
            lblNamef.Text = "Full Name :";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(71, 225);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(83, 32);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email :";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(71, 274);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(94, 32);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone :";
            // 
            // lblIDu
            // 
            lblIDu.AutoSize = true;
            lblIDu.Location = new Point(71, 78);
            lblIDu.Name = "lblIDu";
            lblIDu.Size = new Size(132, 32);
            lblIDu.TabIndex = 3;
            lblIDu.Text = "StudentID :";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(70, 333);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(123, 32);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password :";
            // 
            // lblTitleu
            // 
            lblTitleu.AutoSize = true;
            lblTitleu.Location = new Point(321, 23);
            lblTitleu.Name = "lblTitleu";
            lblTitleu.Size = new Size(173, 32);
            lblTitleu.TabIndex = 5;
            lblTitleu.Text = "Update Profile ";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(330, 218);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(327, 39);
            txtEmail.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(330, 143);
            txtName.Name = "txtName";
            txtName.Size = new Size(327, 39);
            txtName.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(330, 274);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(327, 39);
            txtPhone.TabIndex = 9;
            // 
            // txtIDu
            // 
            txtIDu.Location = new Point(330, 78);
            txtIDu.Name = "txtIDu";
            txtIDu.ReadOnly = true;
            txtIDu.Size = new Size(327, 39);
            txtIDu.TabIndex = 10;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(330, 330);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(327, 39);
            txtPassword.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(97, 633);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancelu
            // 
            btnCancelu.Location = new Point(553, 633);
            btnCancelu.Name = "btnCancelu";
            btnCancelu.Size = new Size(150, 46);
            btnCancelu.TabIndex = 13;
            btnCancelu.Text = "Cancel";
            btnCancelu.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(312, 633);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 46);
            btnReset.TabIndex = 15;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            // 
            // btnbacku
            // 
            btnbacku.Location = new Point(773, 633);
            btnbacku.Name = "btnbacku";
            btnbacku.Size = new Size(230, 46);
            btnbacku.TabIndex = 16;
            btnbacku.Text = "Back to dashboard";
            btnbacku.UseVisualStyleBackColor = true;
            btnbacku.Click += btnbacku_Click;
            // 
            // Update_Profile
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(btnbacku);
            Controls.Add(btnReset);
            Controls.Add(btnCancelu);
            Controls.Add(btnSave);
            Controls.Add(txtPassword);
            Controls.Add(txtIDu);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(txtEmail);
            Controls.Add(lblTitleu);
            Controls.Add(lblPassword);
            Controls.Add(lblIDu);
            Controls.Add(lblPhone);
            Controls.Add(lblEmail);
            Controls.Add(lblNamef);
            Name = "Update_Profile";
            Text = "Update_Profile";
            Load += Update_Profile_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNamef;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblIDu;
        private Label lblPassword;
        private Label lblTitleu;
        private TextBox txtEmail;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtIDu;
        private TextBox txtPassword;
        private Button btnSave;
        private Button btnCancelu;
        private Button btnReset;
        private Button btnbacku;
    }
}