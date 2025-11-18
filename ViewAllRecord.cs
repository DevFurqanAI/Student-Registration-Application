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
    public partial class ViewAllRecord : Form
    {
        public ViewAllRecord()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FillDataGridView()
        {
            string connectionString = "Data Source = FURQANARSHAD\\SQLEXPRESS; Initial Catalog = StudentDB; Integrated Security = True; Trust Server Certificate = True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students";
                try
                {
                    conn.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dgvRecords.DataSource = dataTable;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"An error occurred while retrieving data: {ex.Message}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void ViewAllRecord_Load(object sender, EventArgs e)
        {
            FillDataGridView();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            FillDataGridView();
        }
    }
}
