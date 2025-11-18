namespace VP_Lab_9
{
    partial class MainForm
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
            btnExit = new Button();
            btnDeleteRecord = new Button();
            btnUpdateRecord = new Button();
            btnViewAllRecord = new Button();
            btnAddRecord = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.Font = new Font("Times New Roman", 13.8F);
            btnExit.Location = new Point(440, 381);
            btnExit.Margin = new Padding(4, 3, 4, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(289, 53);
            btnExit.TabIndex = 12;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnDeleteRecord
            // 
            btnDeleteRecord.Anchor = AnchorStyles.None;
            btnDeleteRecord.Font = new Font("Times New Roman", 13.8F);
            btnDeleteRecord.Location = new Point(748, 284);
            btnDeleteRecord.Margin = new Padding(4, 3, 4, 3);
            btnDeleteRecord.Name = "btnDeleteRecord";
            btnDeleteRecord.Size = new Size(289, 53);
            btnDeleteRecord.TabIndex = 11;
            btnDeleteRecord.Text = "Delete Records";
            btnDeleteRecord.UseVisualStyleBackColor = true;
            btnDeleteRecord.Click += btnDeleteRecord_Click;
            // 
            // btnUpdateRecord
            // 
            btnUpdateRecord.Anchor = AnchorStyles.None;
            btnUpdateRecord.Font = new Font("Times New Roman", 13.8F);
            btnUpdateRecord.Location = new Point(125, 284);
            btnUpdateRecord.Margin = new Padding(4, 3, 4, 3);
            btnUpdateRecord.Name = "btnUpdateRecord";
            btnUpdateRecord.Size = new Size(289, 53);
            btnUpdateRecord.TabIndex = 10;
            btnUpdateRecord.Text = "Update Records";
            btnUpdateRecord.UseVisualStyleBackColor = true;
            btnUpdateRecord.Click += btnUpdateRecord_Click;
            // 
            // btnViewAllRecord
            // 
            btnViewAllRecord.Anchor = AnchorStyles.None;
            btnViewAllRecord.Font = new Font("Times New Roman", 13.8F);
            btnViewAllRecord.Location = new Point(748, 167);
            btnViewAllRecord.Margin = new Padding(4, 3, 4, 3);
            btnViewAllRecord.Name = "btnViewAllRecord";
            btnViewAllRecord.Size = new Size(289, 53);
            btnViewAllRecord.TabIndex = 9;
            btnViewAllRecord.Text = "View All Records";
            btnViewAllRecord.UseVisualStyleBackColor = true;
            btnViewAllRecord.Click += btnViewAllRecord_Click;
            // 
            // btnAddRecord
            // 
            btnAddRecord.Anchor = AnchorStyles.None;
            btnAddRecord.Font = new Font("Times New Roman", 13.8F);
            btnAddRecord.Location = new Point(125, 167);
            btnAddRecord.Margin = new Padding(4, 3, 4, 3);
            btnAddRecord.Name = "btnAddRecord";
            btnAddRecord.Size = new Size(289, 53);
            btnAddRecord.TabIndex = 8;
            btnAddRecord.Text = "Add Records";
            btnAddRecord.UseVisualStyleBackColor = true;
            btnAddRecord.Click += btnAddRecord_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(258, 50);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(640, 46);
            label1.TabIndex = 7;
            label1.Text = "Welcome to Student Registration Panel";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 519);
            Controls.Add(btnExit);
            Controls.Add(btnDeleteRecord);
            Controls.Add(btnUpdateRecord);
            Controls.Add(btnViewAllRecord);
            Controls.Add(btnAddRecord);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 3, 4, 3);
            Name = "MainForm";
            Text = "Student Registration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Button btnExit;
        private Button btnDeleteRecord;
        private Button btnUpdateRecord;
        private Button btnViewAllRecord;
        private Button btnAddRecord;
        private Label label1;
    }
}