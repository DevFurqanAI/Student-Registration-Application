using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VP_Lab_9
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAddRecord_Click(object sender, EventArgs e)
        {
            AddStudents addStudentsForm = new AddStudents();
            this.Hide();
            addStudentsForm.ShowDialog();
            this.Show();
        }

        private void btnViewAllRecord_Click(object sender, EventArgs e)
        {
            ViewAllRecord ViewRecordForm = new ViewAllRecord();
            this.Hide();
            ViewRecordForm.ShowDialog();
            this.Show();
        }

        private void btnUpdateRecord_Click(object sender, EventArgs e)
        {
            UpdateRecordForm updateRecordForm = new UpdateRecordForm();
            this.Hide();
            updateRecordForm.ShowDialog();
            this.Show();
        }

        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            DeleteRecordForm deleteRecordForm = new DeleteRecordForm();
            this.Hide();
            deleteRecordForm.ShowDialog();
            this.Show();
        }
    }
}
