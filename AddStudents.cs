using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;

namespace VP_Lab_9
{
    public partial class AddStudents : Form
    {
        public AddStudents()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public bool isValidName(string name, string boxName)
        {
            if (!isEmptyTextBox(name, boxName))
                return false;
            foreach(char c in name)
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

        private bool isValidDOB(DateTime dob)
        {
            if( dob >= DateTime.Today)
            {
                MessageBox.Show("Please enter a valid Date of Birth.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private bool isValidCNIC(string CNIC)
        {
            if (!isEmptyTextBox(CNIC, "CNIC"))
                return false;
            if (CNIC.Length != 13 || !CNIC.All(char.IsDigit))
            {
                MessageBox.Show("Please enter a valid 13-digit (no dashes) CNIC number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            // Validate Student's Name
            string name = txtName.Text;
            if (!isValidName(name, "Name"))
                return;

            // Validate Father's Name
            string fatherName = txtFatherName.Text;
            if (!isValidName(fatherName, "Father's Name"))
                return;

            // Validate CNIC
            string CNIC = txtCNIC.Text;
            if (!isValidCNIC(CNIC))
                return;

            // Validate Address
            string address = txtAddress.Text;
            if (!isEmptyTextBox(address, "Address"))
                return;

            // Validate Gender Selection
            if (cmbGender.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a valid Gender.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string gender = cmbGender.SelectedItem.ToString();

            // Validate Date of Birth
            DateTime dob = dtpDOB.Value;
            if (!isValidDOB(dob))
                return;

            // Validate Matric Grade
            if (!isValidGrade(txtMatricGrade.Text, "Matric Grade"))
                return;

            double matricGrade = double.Parse(txtMatricGrade.Text);

            // Validate Intermediate Grade
            if (!isValidGrade(txtInterGrade.Text, "Intermediate Grade"))
                return;

            double interGrade = double.Parse(txtInterGrade.Text);

            //Validate Degree Program Selection
            if (cmbDegree.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a valid Degree Program.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string degreeProgram = cmbDegree.SelectedItem.ToString();

            string connectionString = "Data Source = FURQANARSHAD\\SQLEXPRESS; Initial Catalog = StudentDB; Integrated Security = True; TrustServerCertificate = True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string insertQuery = @"INSERT INTO Students 
            (Name, FatherName, CNIC, Gender, DOB, Address, DegreeProgram, MatricGrade, InterGrade)
            VALUES (@Name, @FatherName, @CNIC, @Gender, @DOB, @Address, @DegreeProgram, @MatricGrade, @InterGrade)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@FatherName", fatherName);
                    cmd.Parameters.AddWithValue("@CNIC", CNIC);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@DOB", dob);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@DegreeProgram", degreeProgram);
                    cmd.Parameters.AddWithValue("@MatricGrade", matricGrade);
                    cmd.Parameters.AddWithValue("@InterGrade", interGrade);

                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            ClearFields();
                            MessageBox.Show("Student record added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void ClearFields()
        {
                       txtName.Clear();
            txtFatherName.Clear();
            txtCNIC.Clear();
            txtAddress.Clear();
            cmbGender.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Today;
            txtMatricGrade.Clear();
            txtInterGrade.Clear();
            cmbDegree.SelectedIndex = -1;   
        }
    }
}
