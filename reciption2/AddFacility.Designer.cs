namespace Manager_assignment_
{
    partial class AddFacility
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtFacilityName = new TextBox();
            txtDetails = new TextBox();
            txtType = new TextBox();
            txtRate = new TextBox();
            txtLocation = new TextBox();
            txtUniversity = new TextBox();
            btnAddFacility = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(304, 51);
            label1.Name = "label1";
            label1.Size = new Size(134, 30);
            label1.TabIndex = 0;
            label1.Text = "Add Facility";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 125);
            label2.Name = "label2";
            label2.Size = new Size(79, 15);
            label2.TabIndex = 1;
            label2.Text = "Facility Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(218, 153);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Details";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(218, 184);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 3;
            label4.Text = "Type";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(218, 215);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 4;
            label5.Text = "Rate";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(218, 274);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 5;
            label6.Text = "University";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(218, 245);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 6;
            label7.Text = "Location";
            // 
            // txtFacilityName
            // 
            txtFacilityName.Location = new Point(304, 122);
            txtFacilityName.Name = "txtFacilityName";
            txtFacilityName.Size = new Size(100, 23);
            txtFacilityName.TabIndex = 7;
            // 
            // txtDetails
            // 
            txtDetails.Location = new Point(304, 151);
            txtDetails.Name = "txtDetails";
            txtDetails.Size = new Size(100, 23);
            txtDetails.TabIndex = 8;
            // 
            // txtType
            // 
            txtType.Location = new Point(304, 184);
            txtType.Name = "txtType";
            txtType.Size = new Size(100, 23);
            txtType.TabIndex = 9;
            // 
            // txtRate
            // 
            txtRate.Location = new Point(304, 215);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(100, 23);
            txtRate.TabIndex = 10;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(304, 245);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(100, 23);
            txtLocation.TabIndex = 11;
            // 
            // txtUniversity
            // 
            txtUniversity.Location = new Point(304, 274);
            txtUniversity.Name = "txtUniversity";
            txtUniversity.Size = new Size(100, 23);
            txtUniversity.TabIndex = 12;
            // 
            // btnAddFacility
            // 
            btnAddFacility.Location = new Point(329, 319);
            btnAddFacility.Name = "btnAddFacility";
            btnAddFacility.Size = new Size(75, 23);
            btnAddFacility.TabIndex = 13;
            btnAddFacility.Text = "Add";
            btnAddFacility.UseVisualStyleBackColor = true;
            btnAddFacility.Click += btnAddFacility_Click;
            // 
            // AddFacility
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddFacility);
            Controls.Add(txtUniversity);
            Controls.Add(txtLocation);
            Controls.Add(txtRate);
            Controls.Add(txtType);
            Controls.Add(txtDetails);
            Controls.Add(txtFacilityName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddFacility";
            Text = "AddFacility";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtFacilityName;
        private TextBox txtDetails;
        private TextBox txtType;
        private TextBox txtRate;
        private TextBox txtLocation;
        private TextBox txtUniversity;
        private Button btnAddFacility;
    }
}