namespace reciption2
{
    partial class feedBack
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
            button2 = new Button();
            label3 = new Label();
            label2 = new Label();
            searchBox1 = new TextBox();
            comboBox1 = new ComboBox();
            listView1 = new ListView();
            idHeader = new ColumnHeader();
            feedbackHeader = new ColumnHeader();
            rateHeader = new ColumnHeader();
            studentNameHeader = new ColumnHeader();
            facilityNameHeader = new ColumnHeader();
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Location = new Point(524, 32);
            button2.Name = "button2";
            button2.Size = new Size(24, 22);
            button2.TabIndex = 19;
            button2.Text = "S";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(551, 35);
            label3.Name = "label3";
            label3.Size = new Size(64, 17);
            label3.TabIndex = 18;
            label3.Text = "order by:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(163, 35);
            label2.Name = "label2";
            label2.Size = new Size(235, 17);
            label2.TabIndex = 17;
            label2.Text = "search (student Name/facility Code):";
            // 
            // searchBox1
            // 
            searchBox1.Location = new Point(402, 32);
            searchBox1.Name = "searchBox1";
            searchBox1.Size = new Size(127, 23);
            searchBox1.TabIndex = 16;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "ID (DESC)", "ID (ASC)", "Rate (DESC)", "Rate (ASC) " });
            comboBox1.Location = new Point(621, 33);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(154, 21);
            comboBox1.TabIndex = 15;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // listView1
            // 
            listView1.AccessibleRole = AccessibleRole.ScrollBar;
            listView1.Columns.AddRange(new ColumnHeader[] { idHeader, feedbackHeader, rateHeader, studentNameHeader, facilityNameHeader });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView1.Location = new Point(93, 77);
            listView1.Name = "listView1";
            listView1.Size = new Size(682, 295);
            listView1.TabIndex = 14;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // idHeader
            // 
            idHeader.Text = "ID";
            idHeader.TextAlign = HorizontalAlignment.Center;
            idHeader.Width = 40;
            // 
            // feedbackHeader
            // 
            feedbackHeader.Text = "feedback";
            feedbackHeader.TextAlign = HorizontalAlignment.Center;
            feedbackHeader.Width = 285;
            // 
            // rateHeader
            // 
            rateHeader.Text = "Rate";
            rateHeader.TextAlign = HorizontalAlignment.Center;
            rateHeader.Width = 50;
            // 
            // studentNameHeader
            // 
            studentNameHeader.Text = "Student Name";
            studentNameHeader.TextAlign = HorizontalAlignment.Center;
            studentNameHeader.Width = 151;
            // 
            // facilityNameHeader
            // 
            facilityNameHeader.Text = "Facility Name";
            facilityNameHeader.TextAlign = HorizontalAlignment.Center;
            facilityNameHeader.Width = 151;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 31);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 13;
            label1.Text = "Booking";
            // 
            // button1
            // 
            button1.Location = new Point(397, 398);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 20;
            button1.Text = "Main Page";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // feedBack
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(searchBox1);
            Controls.Add(comboBox1);
            Controls.Add(listView1);
            Controls.Add(label1);
            Name = "feedBack";
            Size = new Size(816, 489);
            Load += feedBack_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Label label3;
        private Label label2;
        private TextBox searchBox1;
        private ComboBox comboBox1;
        private ListView listView1;
        private ColumnHeader idHeader;
        private ColumnHeader feedbackHeader;
        private ColumnHeader rateHeader;
        private ColumnHeader studentNameHeader;
        private ColumnHeader facilityNameHeader;
        private Label label1;
        private Button button1;
    }
}
