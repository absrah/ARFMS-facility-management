namespace StudentRole
{
    partial class EditBooking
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
            lblBookingID = new Label();
            lblFacility = new Label();
            lblDate = new Label();
            lblNotes = new Label();
            txtBookingID = new TextBox();
            comboFacility = new ComboBox();
            dateTimePicker = new DateTimePicker();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblBookingID
            // 
            lblBookingID.AutoSize = true;
            lblBookingID.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookingID.ForeColor = SystemColors.ActiveCaptionText;
            lblBookingID.Location = new Point(60, 46);
            lblBookingID.Name = "lblBookingID";
            lblBookingID.Size = new Size(164, 40);
            lblBookingID.TabIndex = 0;
            lblBookingID.Text = "Booking ID:";
            // 
            // lblFacility
            // 
            lblFacility.AutoSize = true;
            lblFacility.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFacility.Location = new Point(60, 115);
            lblFacility.Name = "lblFacility";
            lblFacility.Size = new Size(109, 40);
            lblFacility.TabIndex = 1;
            lblFacility.Text = "Facility:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(60, 198);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(83, 40);
            lblDate.TabIndex = 2;
            lblDate.Text = "Date:";
            // 
            // lblNotes
            // 
            lblNotes.AutoSize = true;
            lblNotes.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNotes.Location = new Point(60, 275);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(99, 40);
            lblNotes.TabIndex = 3;
            lblNotes.Text = "Notes:";
            // 
            // txtBookingID
            // 
            txtBookingID.BackColor = SystemColors.ActiveBorder;
            txtBookingID.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBookingID.Location = new Point(333, 43);
            txtBookingID.Name = "txtBookingID";
            txtBookingID.ReadOnly = true;
            txtBookingID.Size = new Size(200, 46);
            txtBookingID.TabIndex = 4;
            // 
            // comboFacility
            // 
            comboFacility.DropDownStyle = ComboBoxStyle.DropDownList;
            comboFacility.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboFacility.FormattingEnabled = true;
            comboFacility.Location = new Point(333, 115);
            comboFacility.Name = "comboFacility";
            comboFacility.Size = new Size(242, 48);
            comboFacility.TabIndex = 5;
         

            // 
            // dateTimePicker
            // 
            dateTimePicker.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker.Format = DateTimePickerFormat.Custom;
            dateTimePicker.Location = new Point(333, 198);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(400, 46);
            dateTimePicker.TabIndex = 6;
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNotes.Location = new Point(333, 296);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(200, 78);
            txtNotes.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.HotTrack;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.ButtonFace;
            btnSave.Location = new Point(108, 435);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.AppWorkspace;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = SystemColors.ButtonHighlight;
            btnCancel.Location = new Point(583, 435);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // EditBooking
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 520);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtNotes);
            Controls.Add(dateTimePicker);
            Controls.Add(comboFacility);
            Controls.Add(txtBookingID);
            Controls.Add(lblNotes);
            Controls.Add(lblDate);
            Controls.Add(lblFacility);
            Controls.Add(lblBookingID);
            Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditBooking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Booking";
            Load += EditBooking_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label lblBookingID;
        private Label lblFacility;
        private Label lblDate;
        private Label lblNotes;
        private TextBox txtBookingID;
        private ComboBox comboFacility;
        private DateTimePicker dateTimePicker;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}