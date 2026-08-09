namespace StudentRole
{
    partial class Review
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
            lblFacility = new Label();
            lblFeedback = new Label();
            lblRating = new Label();
            btnSubmit = new Button();
            btnCancel = new Button();
            cmbFacility = new ComboBox();
            cmbRating = new ComboBox();
            txtFeedback = new TextBox();
            SuspendLayout();
            // 
            // lblFacility
            // 
            lblFacility.AutoSize = true;
            lblFacility.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFacility.Location = new Point(169, 97);
            lblFacility.Name = "lblFacility";
            lblFacility.Size = new Size(142, 45);
            lblFacility.TabIndex = 0;
            lblFacility.Text = "Facility :";
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFeedback.Location = new Point(157, 211);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(179, 45);
            lblFeedback.TabIndex = 1;
            lblFeedback.Text = "Feedback :";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRating.Location = new Point(169, 391);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(136, 45);
            lblRating.TabIndex = 2;
            lblRating.Text = "Rating :";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(169, 575);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(150, 46);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(696, 575);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(269, 46);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "back to dashboard";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // cmbFacility
            // 
            cmbFacility.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFacility.FormattingEnabled = true;
            cmbFacility.Location = new Point(474, 97);
            cmbFacility.Name = "cmbFacility";
            cmbFacility.Size = new Size(242, 40);
            cmbFacility.TabIndex = 5;
            // 
            // cmbRating
            // 
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.FormattingEnabled = true;
            cmbRating.Location = new Point(485, 391);
            cmbRating.Name = "cmbRating";
            cmbRating.Size = new Size(242, 40);
            cmbRating.TabIndex = 6;
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(474, 208);
            txtFeedback.Multiline = true;
            txtFeedback.Name = "txtFeedback";
            txtFeedback.ScrollBars = ScrollBars.Vertical;
            txtFeedback.Size = new Size(292, 121);
            txtFeedback.TabIndex = 7;
            // 
            // Review
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(txtFeedback);
            Controls.Add(cmbRating);
            Controls.Add(cmbFacility);
            Controls.Add(btnCancel);
            Controls.Add(btnSubmit);
            Controls.Add(lblRating);
            Controls.Add(lblFeedback);
            Controls.Add(lblFacility);
            Name = "Review";
            // StartPosition = FormStartPosition.CenterScreen;
            Text = "Review";
            Load += Review_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFacility;
        private Label lblFeedback;
        private Label lblRating;
        private Button btnSubmit;
        private Button btnCancel;
        private ComboBox cmbFacility;
        private ComboBox cmbRating;
        private TextBox txtFeedback;
    }
}