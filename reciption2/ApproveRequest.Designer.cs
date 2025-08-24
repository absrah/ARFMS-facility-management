namespace Manager_assignment_
{
    partial class ApproveRequest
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
            txtListOfRequests = new RichTextBox();
            label1 = new Label();
            btnApprove = new Button();
            btnDecline = new Button();
            txtRepairID = new ComboBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtListOfRequests
            // 
            txtListOfRequests.Location = new Point(72, 87);
            txtListOfRequests.Name = "txtListOfRequests";
            txtListOfRequests.ReadOnly = true;
            txtListOfRequests.Size = new Size(271, 282);
            txtListOfRequests.TabIndex = 0;
            txtListOfRequests.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(303, 31);
            label1.Name = "label1";
            label1.Size = new Size(178, 30);
            label1.TabIndex = 1;
            label1.Text = "Repair Requests";
            // 
            // btnApprove
            // 
            btnApprove.Location = new Point(456, 198);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(75, 23);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnDecline
            // 
            btnDecline.Location = new Point(551, 198);
            btnDecline.Name = "btnDecline";
            btnDecline.Size = new Size(75, 23);
            btnDecline.TabIndex = 3;
            btnDecline.Text = "Decline";
            btnDecline.UseVisualStyleBackColor = true;
            btnDecline.Click += btnDecline_Click;
            // 
            // txtRepairID
            // 
            txtRepairID.FormattingEnabled = true;
            txtRepairID.Location = new Point(456, 129);
            txtRepairID.Name = "txtRepairID";
            txtRepairID.Size = new Size(121, 23);
            txtRepairID.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(456, 102);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 5;
            label2.Text = "RepairID";
            // 
            // ApproveRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(txtRepairID);
            Controls.Add(btnDecline);
            Controls.Add(btnApprove);
            Controls.Add(label1);
            Controls.Add(txtListOfRequests);
            Name = "ApproveRequest";
            Text = "ApproveRequest";
            Load += ApproveRequest_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtListOfRequests;
        private Label label1;
        private Button btnApprove;
        private Button btnDecline;
        private ComboBox txtRepairID;
        private Label label2;
    }
}