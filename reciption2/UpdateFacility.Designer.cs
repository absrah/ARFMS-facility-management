namespace Manager_assignment_
{
    partial class UpdateFacility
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
            groupBox1 = new GroupBox();
            txtFacilityID = new TextBox();
            label3 = new Label();
            btnEditFacility = new Button();
            groupBox2 = new GroupBox();
            label9 = new Label();
            txtUniversity = new TextBox();
            txtFacilityName = new TextBox();
            label4 = new Label();
            txtDetails = new TextBox();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            txtRate = new TextBox();
            txtLocation = new TextBox();
            txtType = new TextBox();
            label7 = new Label();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(346, 64);
            label1.Name = "label1";
            label1.Size = new Size(165, 37);
            label1.TabIndex = 0;
            label1.Text = "Edit Facility";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 151);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtFacilityID);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(509, 115);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(278, 72);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Which Facility do you want to edit?";
            // 
            // txtFacilityID
            // 
            txtFacilityID.Location = new Point(77, 29);
            txtFacilityID.Margin = new Padding(3, 4, 3, 4);
            txtFacilityID.Name = "txtFacilityID";
            txtFacilityID.Size = new Size(114, 27);
            txtFacilityID.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 33);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 0;
            label3.Text = "FacilityID";
            // 
            // btnEditFacility
            // 
            btnEditFacility.Location = new Point(606, 476);
            btnEditFacility.Margin = new Padding(3, 4, 3, 4);
            btnEditFacility.Name = "btnEditFacility";
            btnEditFacility.Size = new Size(86, 31);
            btnEditFacility.TabIndex = 4;
            btnEditFacility.Text = "Edit";
            btnEditFacility.UseVisualStyleBackColor = true;
            btnEditFacility.Click += btnEditFacility_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtUniversity);
            groupBox2.Controls.Add(txtFacilityName);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtDetails);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txtRate);
            groupBox2.Controls.Add(txtLocation);
            groupBox2.Controls.Add(txtType);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(515, 212);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(271, 256);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "What do you want to update?";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 67);
            label9.Name = "label9";
            label9.Size = new Size(73, 20);
            label9.TabIndex = 16;
            label9.Text = "University";
            // 
            // txtUniversity
            // 
            txtUniversity.Location = new Point(105, 63);
            txtUniversity.Margin = new Padding(3, 4, 3, 4);
            txtUniversity.Name = "txtUniversity";
            txtUniversity.Size = new Size(114, 27);
            txtUniversity.TabIndex = 15;
            // 
            // txtFacilityName
            // 
            txtFacilityName.Location = new Point(105, 24);
            txtFacilityName.Margin = new Padding(3, 4, 3, 4);
            txtFacilityName.Name = "txtFacilityName";
            txtFacilityName.Size = new Size(114, 27);
            txtFacilityName.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 28);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 13;
            label4.Text = "Facility Name";
            // 
            // txtDetails
            // 
            txtDetails.Location = new Point(105, 140);
            txtDetails.Margin = new Padding(3, 4, 3, 4);
            txtDetails.Name = "txtDetails";
            txtDetails.Size = new Size(114, 27);
            txtDetails.TabIndex = 12;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 140);
            label8.Name = "label8";
            label8.Size = new Size(55, 20);
            label8.TabIndex = 11;
            label8.Text = "Details";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(8, 219);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 6;
            label6.Text = "Rate";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 180);
            label5.Name = "label5";
            label5.Size = new Size(40, 20);
            label5.TabIndex = 0;
            label5.Text = "Type";
            // 
            // txtRate
            // 
            txtRate.Location = new Point(105, 215);
            txtRate.Margin = new Padding(3, 4, 3, 4);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(114, 27);
            txtRate.TabIndex = 9;
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(105, 101);
            txtLocation.Margin = new Padding(3, 4, 3, 4);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(114, 27);
            txtLocation.TabIndex = 10;
            // 
            // txtType
            // 
            txtType.Location = new Point(105, 176);
            txtType.Margin = new Padding(3, 4, 3, 4);
            txtType.Name = "txtType";
            txtType.Size = new Size(114, 27);
            txtType.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 105);
            label7.Name = "label7";
            label7.Size = new Size(66, 20);
            label7.TabIndex = 7;
            label7.Text = "Location";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(63, 128);
            richTextBox1.Margin = new Padding(3, 4, 3, 4);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(287, 377);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // UpdateFacility
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(groupBox2);
            Controls.Add(btnEditFacility);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UpdateFacility";
            Text = "UpdateFacility";
            Load += UpdateFacility_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnEditFacility;
        private GroupBox groupBox2;
        private TextBox txtLocation;
        private TextBox txtRate;
        private TextBox txtType;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox txtDetails;
        private Label label8;
        private TextBox txtFacilityID;
        private Label label3;
        private Label label9;
        private TextBox txtUniversity;
        private TextBox txtFacilityName;
        private Label label4;
        private RichTextBox richTextBox1;
    }
}