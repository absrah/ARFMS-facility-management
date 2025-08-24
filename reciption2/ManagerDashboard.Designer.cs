namespace Manager_assignment_
{
    partial class ManagerDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnSchedule = new Button();
            btnEquipmentRequests = new Button();
            btnAddStaff = new Button();
            btnDeleteStaff = new Button();
            btnAddFacility = new Button();
            btnEditFacility = new Button();
            btnDeleteFacility = new Button();
            btnLogOut = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(280, 32);
            label1.Name = "label1";
            label1.Size = new Size(206, 30);
            label1.TabIndex = 0;
            label1.Text = "Admin Home Page";
            // 
            // btnSchedule
            // 
            btnSchedule.Location = new Point(392, 113);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(139, 23);
            btnSchedule.TabIndex = 3;
            btnSchedule.Text = "Assign Schedule";
            btnSchedule.UseVisualStyleBackColor = true;
            btnSchedule.Click += btnSchedule_Click;
            // 
            // btnEquipmentRequests
            // 
            btnEquipmentRequests.Location = new Point(537, 113);
            btnEquipmentRequests.Name = "btnEquipmentRequests";
            btnEquipmentRequests.Size = new Size(149, 23);
            btnEquipmentRequests.TabIndex = 4;
            btnEquipmentRequests.Text = "Equipment Request";
            btnEquipmentRequests.UseVisualStyleBackColor = true;
            btnEquipmentRequests.Click += btnEquipmentRequests_Click;
            // 
            // btnAddStaff
            // 
            btnAddStaff.Location = new Point(100, 113);
            btnAddStaff.Name = "btnAddStaff";
            btnAddStaff.Size = new Size(113, 23);
            btnAddStaff.TabIndex = 5;
            btnAddStaff.Text = "Add Staff";
            btnAddStaff.UseVisualStyleBackColor = true;
            btnAddStaff.Click += btnAddStaff_Click;
            // 
            // btnDeleteStaff
            // 
            btnDeleteStaff.Location = new Point(100, 153);
            btnDeleteStaff.Name = "btnDeleteStaff";
            btnDeleteStaff.Size = new Size(113, 23);
            btnDeleteStaff.TabIndex = 6;
            btnDeleteStaff.Text = "Delete Staff";
            btnDeleteStaff.UseVisualStyleBackColor = true;
            btnDeleteStaff.Click += btnDeleteStaff_Click;
            // 
            // btnAddFacility
            // 
            btnAddFacility.Location = new Point(247, 113);
            btnAddFacility.Name = "btnAddFacility";
            btnAddFacility.Size = new Size(90, 23);
            btnAddFacility.TabIndex = 7;
            btnAddFacility.Text = "Add Facility";
            btnAddFacility.UseVisualStyleBackColor = true;
            btnAddFacility.Click += btnAddFacility_Click;
            // 
            // btnEditFacility
            // 
            btnEditFacility.Location = new Point(247, 153);
            btnEditFacility.Name = "btnEditFacility";
            btnEditFacility.Size = new Size(90, 23);
            btnEditFacility.TabIndex = 8;
            btnEditFacility.Text = "Edit Facility";
            btnEditFacility.UseVisualStyleBackColor = true;
            btnEditFacility.Click += btnEditFacility_Click;
            // 
            // btnDeleteFacility
            // 
            btnDeleteFacility.Location = new Point(247, 192);
            btnDeleteFacility.Name = "btnDeleteFacility";
            btnDeleteFacility.Size = new Size(90, 23);
            btnDeleteFacility.TabIndex = 9;
            btnDeleteFacility.Text = "Delete Facility";
            btnDeleteFacility.UseVisualStyleBackColor = true;
            btnDeleteFacility.Click += btnDeleteFacility_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(411, 192);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(75, 23);
            btnLogOut.TabIndex = 10;
            btnLogOut.Text = "Log out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // ManagerDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnLogOut);
            Controls.Add(btnDeleteFacility);
            Controls.Add(btnEditFacility);
            Controls.Add(btnAddFacility);
            Controls.Add(btnDeleteStaff);
            Controls.Add(btnAddStaff);
            Controls.Add(btnEquipmentRequests);
            Controls.Add(btnSchedule);
            Controls.Add(label1);
            Name = "ManagerDashboard";
            Size = new Size(800, 287);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnSchedule;
        private Button btnEquipmentRequests;
        private Button btnAddStaff;
        private Button btnDeleteStaff;
        private Button btnAddFacility;
        private Button btnEditFacility;
        private Button btnDeleteFacility;
        private Button btnLogOut;
    }
}
