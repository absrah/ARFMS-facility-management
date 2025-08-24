namespace Manager_assignment_
{
    partial class AssignSchedule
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
            txtListOfStaff = new RichTextBox();
            txtFacilityID = new TextBox();
            txtStaffID = new TextBox();
            txtDateTime = new TextBox();
            label5 = new Label();
            btnAssign = new Button();
            txtListOfFacilities = new RichTextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(281, 47);
            label1.Name = "label1";
            label1.Size = new Size(180, 30);
            label1.TabIndex = 0;
            label1.Text = "AssignSchedule ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(390, 112);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "Facility ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(390, 155);
            label3.Name = "label3";
            label3.Size = new Size(193, 15);
            label3.TabIndex = 2;
            label3.Text = "Who do you want to assign(staffID)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(390, 203);
            label4.Name = "label4";
            label4.Size = new Size(179, 15);
            label4.TabIndex = 3;
            label4.Text = "DateTime e.g. (2025-08-13 09:00)";
            // 
            // txtListOfStaff
            // 
            txtListOfStaff.Location = new Point(41, 109);
            txtListOfStaff.Name = "txtListOfStaff";
            txtListOfStaff.ReadOnly = true;
            txtListOfStaff.Size = new Size(321, 87);
            txtListOfStaff.TabIndex = 5;
            txtListOfStaff.Text = "";
            // 
            // txtFacilityID
            // 
            txtFacilityID.Location = new Point(390, 130);
            txtFacilityID.Name = "txtFacilityID";
            txtFacilityID.Size = new Size(100, 23);
            txtFacilityID.TabIndex = 6;
            // 
            // txtStaffID
            // 
            txtStaffID.Location = new Point(390, 173);
            txtStaffID.Name = "txtStaffID";
            txtStaffID.Size = new Size(100, 23);
            txtStaffID.TabIndex = 7;
            // 
            // txtDateTime
            // 
            txtDateTime.Location = new Point(390, 221);
            txtDateTime.Name = "txtDateTime";
            txtDateTime.Size = new Size(100, 23);
            txtDateTime.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 91);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 9;
            label5.Text = "List of Staff";
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(483, 265);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(75, 23);
            btnAssign.TabIndex = 10;
            btnAssign.Text = "Assign";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // txtListOfFacilities
            // 
            txtListOfFacilities.Location = new Point(41, 234);
            txtListOfFacilities.Name = "txtListOfFacilities";
            txtListOfFacilities.ReadOnly = true;
            txtListOfFacilities.Size = new Size(321, 96);
            txtListOfFacilities.TabIndex = 11;
            txtListOfFacilities.Text = "";
            txtListOfFacilities.TextChanged += richTextBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 216);
            label6.Name = "label6";
            label6.Size = new Size(87, 15);
            label6.TabIndex = 12;
            label6.Text = "List of Facilities";
            // 
            // AssignSchedule
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(txtListOfFacilities);
            Controls.Add(btnAssign);
            Controls.Add(label5);
            Controls.Add(txtDateTime);
            Controls.Add(txtStaffID);
            Controls.Add(txtFacilityID);
            Controls.Add(txtListOfStaff);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AssignSchedule";
            Text = "AssignSchedule";
            Load += AssignSchedule_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private RichTextBox txtListOfStaff;
        private TextBox txtFacilityID;
        private TextBox txtStaffID;
        private TextBox txtDateTime;
        private Label label5;
        private Button btnAssign;
        private RichTextBox txtListOfFacilities;
        private Label label6;
    }
}