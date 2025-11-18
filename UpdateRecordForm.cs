using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace VP_Lab_9
{
    public partial class UpdateRecordForm : Form
    {
        public string connectionString = "Data Source = FURQANARSHAD\\SQLEXPRESS; Initial Catalog = StudentDB; Integrated Security = True; TrustServerCertificate = True";
        public UpdateRecordForm()
        {
            InitializeComponent();
        }

        private void UpdateRecordForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool isValidName(string name, string boxName)
        {
            if (!isEmptyTextBox(name, boxName))
                return false;
            foreach (char c in name)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Please enter a valid name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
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
        public bool isValidGrade(string gradeStr, string boxName)
        {
            if (!isEmptyTextBox(gradeStr, boxName))
                return false;
            if (!double.TryParse(gradeStr, out double grade))
            {
                MessageBox.Show($"Please enter a numeric value for {boxName}.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (grade < 0 || grade > 100)
            {
                MessageBox.Show($"{boxName} must be between 0 and 100.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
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

        private void btnUpdateStudentRecord_Click(object sender, EventArgs e)
        {
            // Validate RegID
            if (!isValidRegID(txtRegID.Text))
                return;

            // Validate Student's Name
            string studentName = txtStudentName.Text;
            if (!isValidName(studentName, "Student Name"))
                return;

            // Validate Address
            string address = txtAddress.Text;
            if (!isEmptyTextBox(address, "Address"))
                return;

            // Validate Matric Grade
            if (!isValidGrade(txtMatricGrade.Text, "Matric Grade"))
                return;

            double matricGrade = double.Parse(txtMatricGrade.Text);

            // Validate Intermediate Grade
            if (!isValidGrade(txtInterGrade.Text, "Intermediate Grade"))
                return;

            double interGrade = double.Parse(txtInterGrade.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Students SET Name = @Name, Address = @Address, MatricGrade = @MatricGrade, InterGrade = @InterGrade WHERE RegID = @RegID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", studentName);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@MatricGrade", matricGrade);
                    cmd.Parameters.AddWithValue("@InterGrade", interGrade);
                    cmd.Parameters.AddWithValue("@RegID", txtRegID.Text);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student's Record updated successsfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearInputs();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add student record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        void ClearInputs()
        {
            txtRegID.Clear();
            txtStudentName.Clear();
            txtAddress.Clear();
            txtMatricGrade.Clear();
            txtInterGrade.Clear();
        }
    }
}
