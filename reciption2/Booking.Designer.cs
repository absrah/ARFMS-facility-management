namespace reciption2
{
    partial class Booking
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
            listView1 = new ListView();
            idHeader = new ColumnHeader();
            studentNameHeader = new ColumnHeader();
            facHeader = new ColumnHeader();
            acceptBookingHeader = new ColumnHeader();
            acceptPaymentHeader = new ColumnHeader();
            button1 = new Button();
            paymentComboBox = new ComboBox();
            acceptionComboBox = new ComboBox();
            receiptsButton = new Button();
            comboBox1 = new ComboBox();
            searchBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 31);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 1;
            label1.Text = "Booking";
            // label1.Click += label1_Click;
            // 
            // listView1
            // 
            listView1.AccessibleRole = AccessibleRole.ScrollBar;
            listView1.Columns.AddRange(new ColumnHeader[] { idHeader, studentNameHeader, facHeader, acceptBookingHeader, acceptPaymentHeader });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            listView1.Location = new Point(92, 71);
            listView1.Name = "listView1";
            listView1.Size = new Size(684, 296);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // idHeader
            // 
            idHeader.Text = "ID";
            idHeader.TextAlign = HorizontalAlignment.Center;
            idHeader.Width = 40;
            // 
            // studentNameHeader
            // 
            studentNameHeader.Text = "student name";
            studentNameHeader.TextAlign = HorizontalAlignment.Center;
            studentNameHeader.Width = 202;
            // 
            // facHeader
            // 
            facHeader.Text = "facility name";
            facHeader.TextAlign = HorizontalAlignment.Center;
            facHeader.Width = 200;
            // 
            // acceptBookingHeader
            // 
            acceptBookingHeader.Text = "accept status";
            acceptBookingHeader.TextAlign = HorizontalAlignment.Center;
            acceptBookingHeader.Width = 101;
            // 
            // acceptPaymentHeader
            // 
            acceptPaymentHeader.Text = "Payment Status";
            acceptPaymentHeader.TextAlign = HorizontalAlignment.Center;
            acceptPaymentHeader.Width = 101;
            // 
            // button1
            // 
            button1.Location = new Point(524, 412);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 4;
            button1.Text = "Main Page";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // paymentComboBox
            // 
            paymentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            paymentComboBox.Enabled = false;
            paymentComboBox.FormattingEnabled = true;
            paymentComboBox.Items.AddRange(new object[] { "Paid", "none Paid" });
            paymentComboBox.Location = new Point(397, 412);
            paymentComboBox.Name = "paymentComboBox";
            paymentComboBox.Size = new Size(121, 23);
            paymentComboBox.TabIndex = 5;
            paymentComboBox.SelectedIndexChanged += paymentComboBox_SelectedIndexChanged;
            // 
            // acceptionComboBox
            // 
            acceptionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            acceptionComboBox.Enabled = false;
            acceptionComboBox.FormattingEnabled = true;
            acceptionComboBox.Items.AddRange(new object[] { "accept", "waiting", "denied" });
            acceptionComboBox.Location = new Point(270, 412);
            acceptionComboBox.Name = "acceptionComboBox";
            acceptionComboBox.Size = new Size(121, 23);
            acceptionComboBox.TabIndex = 6;
            acceptionComboBox.SelectedIndexChanged += acceptionComboBox_SelectedIndexChanged;
            // 
            // receiptsButton
            // 
            receiptsButton.BackColor = SystemColors.Control;
            receiptsButton.Enabled = false;
            receiptsButton.Location = new Point(397, 383);
            receiptsButton.Name = "receiptsButton";
            receiptsButton.Size = new Size(121, 23);
            receiptsButton.TabIndex = 7;
            receiptsButton.Text = "receipts Generator";
            receiptsButton.UseVisualStyleBackColor = false;
            receiptsButton.Click += receiptsButton_Click_1;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "ID (DESC)", "ID (ASC)", "accept status (DESC)", "accept status (ASC) ", "payment status (DESC)", "payment status (ASC)" });
            comboBox1.Location = new Point(620, 32);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(154, 21);
            comboBox1.TabIndex = 8;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // searchBox1
            // 
            searchBox1.Location = new Point(401, 32);
            searchBox1.Name = "searchBox1";
            searchBox1.Size = new Size(127, 23);
            searchBox1.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(162, 35);
            label2.Name = "label2";
            label2.Size = new Size(235, 17);
            label2.TabIndex = 10;
            label2.Text = "search (student Name/facility Code):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(550, 33);
            label3.Name = "label3";
            label3.Size = new Size(64, 17);
            label3.TabIndex = 11;
            label3.Text = "order by:";
            // 
            // button2
            // 
            button2.Location = new Point(523, 32);
            button2.Name = "button2";
            button2.Size = new Size(24, 23);
            button2.TabIndex = 12;
            button2.Text = "S";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Booking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(searchBox1);
            Controls.Add(comboBox1);
            Controls.Add(receiptsButton);
            Controls.Add(acceptionComboBox);
            Controls.Add(paymentComboBox);
            Controls.Add(button1);
            Controls.Add(listView1);
            Controls.Add(label1);
            Name = "Booking";
            Size = new Size(816, 489);
            Load += Booking_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView listView1;
        private ColumnHeader idHeader;
        private ColumnHeader studentNameHeader;
        private ColumnHeader facHeader;
        private ColumnHeader acceptBookingHeader;
        private ColumnHeader acceptPaymentHeader;
        private Button button1;
        private ComboBox paymentComboBox;
        private ComboBox acceptionComboBox;
        private Button receiptsButton;
        private ComboBox comboBox1;
        private TextBox searchBox1;
        private Label label2;
        private Label label3;
        private Button button2;
    }
}
