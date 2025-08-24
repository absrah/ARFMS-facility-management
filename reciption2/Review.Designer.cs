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
            cmbFacility = new ComboBox();
            cmbRating = new ComboBox();
            txtFeedback = new TextBox();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblFacility
            // 
            lblFacility.AutoSize = true;
            lblFacility.Location = new Point(91, 45);
            lblFacility.Margin = new Padding(2, 0, 2, 0);
            lblFacility.Name = "lblFacility";
            lblFacility.Size = new Size(44, 15);
            lblFacility.TabIndex = 0;
            lblFacility.Text = "Facility";
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(85, 99);
            lblFeedback.Margin = new Padding(2, 0, 2, 0);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(57, 15);
            lblFeedback.TabIndex = 1;
            lblFeedback.Text = "Feedback";
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.Location = new Point(91, 183);
            lblRating.Margin = new Padding(2, 0, 2, 0);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(41, 15);
            lblRating.TabIndex = 2;
            lblRating.Text = "Rating";
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(208, 276);
            btnSubmit.Margin = new Padding(2, 1, 2, 1);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(81, 22);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            // 
            // cmbFacility
            // 
            cmbFacility.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFacility.FormattingEnabled = true;
            cmbFacility.Location = new Point(255, 45);
            cmbFacility.Margin = new Padding(2, 1, 2, 1);
            cmbFacility.Name = "cmbFacility";
            cmbFacility.Size = new Size(132, 23);
            cmbFacility.TabIndex = 5;
            // 
            // cmbRating
            // 
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.FormattingEnabled = true;
            cmbRating.Location = new Point(261, 183);
            cmbRating.Margin = new Padding(2, 1, 2, 1);
            cmbRating.Name = "cmbRating";
            cmbRating.Size = new Size(132, 23);
            cmbRating.TabIndex = 6;
            // 
            // txtFeedback
            // 
            txtFeedback.Location = new Point(255, 98);
            txtFeedback.Margin = new Padding(2, 1, 2, 1);
            txtFeedback.Multiline = true;
            txtFeedback.Name = "txtFeedback";
            txtFeedback.ScrollBars = ScrollBars.Vertical;
            txtFeedback.Size = new Size(159, 59);
            txtFeedback.TabIndex = 7;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(355, 276);
            btnCancel.Margin = new Padding(2, 1, 2, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 22);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "back to dashboard";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // Review
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 342);
            Controls.Add(btnCancel);
            Controls.Add(txtFeedback);
            Controls.Add(cmbRating);
            Controls.Add(cmbFacility);
            Controls.Add(btnSubmit);
            Controls.Add(lblRating);
            Controls.Add(lblFeedback);
            Controls.Add(lblFacility);
            Margin = new Padding(2, 1, 2, 1);
            Name = "Review";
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
        private ComboBox cmbFacility;
        private ComboBox cmbRating;
        private TextBox txtFeedback;
        private Button btnCancel;
    }
}