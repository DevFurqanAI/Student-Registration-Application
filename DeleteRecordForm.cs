using Microsoft.Data.SqlClient;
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
    public partial class DeleteRecordForm : Form
    {
        public string connectionString = "Data Source = FURQANARSHAD\\SQLEXPRESS; Initial Catalog = StudentDB; Integrated Security = True; TrustServerCertificate = True";
        public DeleteRecordForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public bool isEmptyTextBox(string input, string boxName)
        {
            if (string.IsNullOrEmpty(input.Trim()))
            {
                MessageBox.Show($"{boxName} can not be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private bool doesRegIDExists(string RegID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Students WHERE RegID = @RegID;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RegID", RegID);
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    if (count > 0)
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Registration ID does not exist.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }
        public bool isValidRegID(string RegID)
        {
            if (!isEmptyTextBox(RegID, "RegID"))
                return false;
            if (!RegID.All(char.IsDigit))
            {
                MessageBox.Show("Registration ID must only contain numeric characters.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!doesRegIDExists(RegID))
                return false;
            return true;
        }
        private void btnDeleteRecord_Click(object sender, EventArgs e)
        {
            if (!isValidRegID(txtRegID.Text))
                return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE RegID = @RegID;";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RegID", txtRegID.Text);
                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtRegID.Clear();
                        }
                        else
                        {
                            MessageBox.Show("No record found to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("An error occurred while deleting the record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
