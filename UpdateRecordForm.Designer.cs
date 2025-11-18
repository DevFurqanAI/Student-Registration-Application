namespace VP_Lab_9
{
    partial class UpdateRecordForm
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
            txtInterGrade = new TextBox();
            label8 = new Label();
            txtMatricGrade = new TextBox();
            label7 = new Label();
            txtAddress = new TextBox();
            label4 = new Label();
            txtStudentName = new TextBox();
            label2 = new Label();
            txtRegID = new TextBox();
            label10 = new Label();
            btnCancel = new Button();
            btnUpdateStudentRecord = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(288, 31);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(510, 46);
            label1.TabIndex = 9;
            label1.Text = "Update Student's Record Panel";
            // 
            // txtInterGrade
            // 
            txtInterGrade.Anchor = AnchorStyles.None;
            txtInterGrade.Location = new Point(727, 272);
            txtInterGrade.Name = "txtInterGrade";
            txtInterGrade.Size = new Size(248, 28);
            txtInterGrade.TabIndex = 42;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.None;
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(581, 274);
            label8.Name = "label8";
            label8.Size = new Size(118, 26);
            label8.TabIndex = 41;
            label8.Text = "Inter Grade";
            // 
            // txtMatricGrade
            // 
            txtMatricGrade.Anchor = AnchorStyles.None;
            txtMatricGrade.Location = new Point(202, 272);
            txtMatricGrade.Name = "txtMatricGrade";
            txtMatricGrade.Size = new Size(248, 28);
            txtMatricGrade.TabIndex = 40;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.None;
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(41, 274);
            label7.Name = "label7";
            label7.Size = new Size(133, 26);
            label7.TabIndex = 39;
            label7.Text = "Matric Grade";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.None;
            txtAddress.Location = new Point(727, 189);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(248, 28);
            txtAddress.TabIndex = 34;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.None;
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(611, 191);
            label4.Name = "label4";
            label4.Size = new Size(88, 26);
            label4.TabIndex = 33;
            label4.Text = "Address";
            // 
            // txtStudentName
            // 
            txtStudentName.Anchor = AnchorStyles.None;
            txtStudentName.Location = new Point(202, 192);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(248, 28);
            txtStudentName.TabIndex = 30;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 194);
            label2.Name = "label2";
            label2.Size = new Size(156, 26);
            label2.TabIndex = 29;
            label2.Text = "Student's Name";
            // 
            // txtRegID
            // 
            txtRegID.Anchor = AnchorStyles.None;
            txtRegID.Location = new Point(450, 120);
            txtRegID.Name = "txtRegID";
            txtRegID.Size = new Size(248, 28);
            txtRegID.TabIndex = 28;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(356, 122);
            label10.Name = "label10";
            label10.Size = new Size(78, 26);
            label10.TabIndex = 27;
            label10.Text = "Reg ID";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.None;
            btnCancel.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(727, 374);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(168, 48);
            btnCancel.TabIndex = 44;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnUpdateStudentRecord
            // 
            btnUpdateStudentRecord.Anchor = AnchorStyles.None;
            btnUpdateStudentRecord.Font = new Font("Times New Roman", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateStudentRecord.Location = new Point(202, 374);
            btnUpdateStudentRecord.Name = "btnUpdateStudentRecord";
            btnUpdateStudentRecord.Size = new Size(168, 48);
            btnUpdateStudentRecord.TabIndex = 43;
            btnUpdateStudentRecord.Text = "Update";
            btnUpdateStudentRecord.UseVisualStyleBackColor = true;
            btnUpdateStudentRecord.Click += btnUpdateStudentRecord_Click;
            // 
            // UpdateRecordForm
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 519);
            Controls.Add(btnCancel);
            Controls.Add(btnUpdateStudentRecord);
            Controls.Add(txtInterGrade);
            Controls.Add(label8);
            Controls.Add(txtMatricGrade);
            Controls.Add(label7);
            Controls.Add(txtAddress);
            Controls.Add(label4);
            Controls.Add(txtStudentName);
            Controls.Add(label2);
            Controls.Add(txtRegID);
            Controls.Add(label10);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 3, 4, 3);
            Name = "UpdateRecordForm";
            Text = "Student Registration";
            Load += UpdateRecordForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtInterGrade;
        private Label label8;
        private TextBox txtMatricGrade;
        private Label label7;
        private TextBox txtAddress;
        private Label label4;
        private TextBox txtStudentName;
        private Label label2;
        private TextBox txtRegID;
        private Label label10;
        private Button btnCancel;
        private Button btnUpdateStudentRecord;
    }
}