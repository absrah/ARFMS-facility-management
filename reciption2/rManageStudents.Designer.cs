namespace reciption2
{
    partial class rManageStudents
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button1 = new Button();
            listView1 = new ListView();
            idHeader = new ColumnHeader();
            studentNameHeader = new ColumnHeader();
            phoneHeader = new ColumnHeader();
            emailHeader = new ColumnHeader();
            addButton = new Button();
            deleteButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 31);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 0;
            label1.Text = "Students";
            // 
            // button1
            // 
            button1.Location = new Point(464, 409);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "Main Page";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listView1
            // 
            listView1.AccessibleRole = AccessibleRole.ScrollBar;
            listView1.Columns.AddRange(new ColumnHeader[] { idHeader, studentNameHeader, phoneHeader, emailHeader });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView1.Location = new Point(92, 71);
            listView1.Name = "listView1";
            listView1.Size = new Size(651, 296);
            listView1.TabIndex = 2;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // idHeader
            // 
            idHeader.Text = "ID";
            idHeader.TextAlign = HorizontalAlignment.Center;
            idHeader.Width = 40;
            // 
            // studentNameHeader
            // 
            studentNameHeader.Text = "Name";
            studentNameHeader.TextAlign = HorizontalAlignment.Center;
            studentNameHeader.Width = 202;
            // 
            // phoneHeader
            // 
            phoneHeader.Text = "Phone";
            phoneHeader.TextAlign = HorizontalAlignment.Center;
            phoneHeader.Width = 200;
            // 
            // emailHeader
            // 
            emailHeader.Text = "Email";
            emailHeader.TextAlign = HorizontalAlignment.Center;
            emailHeader.Width = 202;
            // 
            // addButton
            // 
            addButton.BackColor = Color.DarkGreen;
            addButton.FlatStyle = FlatStyle.Popup;
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(383, 409);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 3;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Red;
            deleteButton.FlatStyle = FlatStyle.Popup;
            deleteButton.ForeColor = SystemColors.ButtonHighlight;
            deleteButton.Location = new Point(302, 409);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(75, 23);
            deleteButton.TabIndex = 4;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // rManageStudents
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(deleteButton);
            Controls.Add(addButton);
            Controls.Add(listView1);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "rManageStudents";
            Size = new Size(816, 489);
            Load += Page1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private ListView listView1;
        private Button addButton;
        private Button deleteButton;
        private ColumnHeader phoneHeader;
        private ColumnHeader emailHeader;
        private ColumnHeader idHeader;
        private ColumnHeader studentNameHeader;
    }
}
