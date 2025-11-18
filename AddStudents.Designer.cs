namespace VP_Lab_9
{
    partial class AddStudents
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
            lblAddStudentPanel = new Label();
            label1 = new Label();
            txtName = new TextBox();
            txtFatherName = new TextBox();
            label2 = new Label();
            txtCNIC = new TextBox();
            label3 = new Label();
            txtAddress = new TextBox();
            label4 = new Label();
            label5 = new Label();
            cmbGender = new ComboBox();
            label6 = new Label();
            dtpDOB = new DateTimePicker();
            label7 = new Label();
            txtMatricGrade = new TextBox();
            txtInterGrade = new TextBox();
            label8 = new Label();
            cmbDegree = new ComboBox();
            label9 = new Label();
            btnAddStudent = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblAddStudentPanel
            // 
            lblAddStudentPanel.Anchor = AnchorStyles.None;
            lblAddStudentPanel.AutoSize = true;
            lblAddStudentPanel.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddStudentPanel.Location = new Point(422, 32);
            lblAddStudentPanel.Margin = new Padding(4, 0, 4, 0);
            lblAddStudentPanel.Name = "lblAddStudentPanel";
            lblAddStudentPanel.Size = new Size(318, 46);
            lblAddStudentPanel.TabIndex = 8;
            lblAddStudentPanel.Text = "Add Student Panel";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(143, 119);
            label1.Name = "label1";
            label1.Size = new Size(66, 26);
            label1.TabIndex = 9;
            label1.Text = "Name";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.None;
            txtName.Location = new Point(237, 117);
            txtName.Name = "txtName";
            txtName.Size = new Size(248, 28);
            txtName.TabIndex = 10;
            // 
            // txtFatherName
            // 
            txtFatherName.Anchor = AnchorStyles.None;
            txtFatherName.Location = new Point(822, 117);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(248, 28);
            txtFatherName.TabIndex = 12;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(650, 116);
            label2.Name = "label2";
            label2.Size = new Size(144, 26);
            label2.TabIndex = 11;
            label2.Text = "Father's Name";
            // 
            // txtCNIC
            // 
            txtCNIC.Anchor = AnchorStyles.None;
            txtCNIC.Location = new Point(237, 175);
            txtCNIC.Name = "txtCNIC";
            txtCNIC.Size = new Size(248, 28);
            txtCNIC.TabIndex = 14;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(143, 177);
            label3.Name = "label3";
            label3.Size = new Size(66, 26);
            label3.TabIndex = 13;
            label3.Text = "CNIC";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.None;
            txtAddress.Location = new Point(822, 175);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(248, 28);
            txtAddress.TabIndex = 16;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(706, 177);
            label4.Name = "label4";
            label4.Size = new Size(88, 26);
            label4.TabIndex = 15;
            label4.Text = "Address";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.None;
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(129, 235);
            label5.Name = "label5";
            label5.Size = new Size(80, 26);
            label5.TabIndex = 17;
            label5.Text = "Gender";
            // 
            // cmbGender
            // 
            cmbGender.Anchor = AnchorStyles.None;
            cmbGender.AutoCompleteMode = AutoCompleteMode.Suggest;
            cmbGender.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(237, 233);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(248, 28);
            cmbGender.TabIndex = 18;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.None;
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(662, 235);
            label6.Name = "label6";
            label6.Size = new Size(132, 26);
            label6.TabIndex = 19;
            label6.Text = "Date of Birth";
            // 
            // dtpDOB
            // 
            dtpDOB.Anchor = AnchorStyles.None;
            dtpDOB.Format = DateTimePickerFormat.Short;
            dtpDOB.Location = new Point(822, 233);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(248, 28);
            dtpDOB.TabIndex = 20;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(76, 295);
            label7.Name = "label7";
            label7.Size = new Size(133, 26);
            label7.TabIndex = 21;
            label7.Text = "Matric Grade";
            // 
            // txtMatricGrade
            // 
            txtMatricGrade.Anchor = AnchorStyles.None;
            txtMatricGrade.Location = new Point(237, 293);
            txtMatricGrade.Name = "txtMatricGrade";
            txtMatricGrade.Size = new Size(248, 28);
            txtMatricGrade.TabIndex = 22;
            // 
            // txtInterGrade
            // 
            txtInterGrade.Anchor = AnchorStyles.None;
            txtInterGrade.Location = new Point(822, 296);
            txtInterGrade.Name = "txtInterGrade";
            txtInterGrade.Size = new Size(248, 28);
            txtInterGrade.TabIndex = 24;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(676, 298);
            label8.Name = "label8";
            label8.Size = new Size(118, 26);
            label8.TabIndex = 23;
            label8.Text = "Inter Grade";
            // 
            // cmbDegree
            // 
            cmbDegree.Anchor = AnchorStyles.None;
            cmbDegree.AutoCompleteMode = AutoCompleteMode.Suggest;
            cmbDegree.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbDegree.FormattingEnabled = true;
            cmbDegree.Items.AddRange(new object[] { "BSCS", "BSCYS", "BBA", "BSSE" });
            cmbDegree.Location = new Point(535, 369);
            cmbDegree.Name = "cmbDegree";
            cmbDegree.Size = new Size(248, 28);
            cmbDegree.TabIndex = 26;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(342, 371);
            label9.Name = "label9";
            label9.Size = new Size(163, 26);
            label9.TabIndex = 25;
            label9.Text = "Degree Program";
            // 
            // btnAddStudent
            // 
            btnAddStudent.Anchor = AnchorStyles.None;
            btnAddStudent.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddStudent.Location = new Point(143, 439);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(168, 48);
            btnAddStudent.TabIndex = 27;
            btnAddStudent.Text = "Add";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.None;
            btnBack.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(868, 439);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(168, 48);
            btnBack.TabIndex = 28;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // AddStudents
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 519);
            Controls.Add(btnBack);
            Controls.Add(btnAddStudent);
            Controls.Add(cmbDegree);
            Controls.Add(label9);
            Controls.Add(txtInterGrade);
            Controls.Add(label8);
            Controls.Add(txtMatricGrade);
            Controls.Add(label7);
            Controls.Add(dtpDOB);
            Controls.Add(label6);
            Controls.Add(cmbGender);
            Controls.Add(label5);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(txtCNIC);
            Controls.Add(label3);
            Controls.Add(txtFatherName);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(lblAddStudentPanel);
            Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 3, 4, 3);
            Name = "AddStudents";
            Text = "Add Students";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAddStudentPanel;
        private Label label1;
        private TextBox txtName;
        private TextBox txtFatherName;
        private Label label2;
        private TextBox txtCNIC;
        private Label label3;
        private TextBox txtAddress;
        private Label label4;
        private Label label5;
        private ComboBox cmbGender;
        private Label label6;
        private DateTimePicker dtpDOB;
        private Label label7;
        private TextBox txtMatricGrade;
        private TextBox txtInterGrade;
        private Label label8;
        private ComboBox cmbDegree;
        private Label label9;
        private Button btnAddStudent;
        private Button btnBack;
    }
}