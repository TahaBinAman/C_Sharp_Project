using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace PoultryCare
{
    public partial class UserControl1 : UserControl
    {
        // Use your actual connection string here
        string connectionString = @"Data Source=DESKTOP-6JJSDDS\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        private int _userId;
        public UserControl1()
        {

            InitializeComponent();
            
        }
        public UserControl1(int loggedInUserId)
        {

            InitializeComponent();
           this._userId = loggedInUserId;
            LoadData();
        }

        public void LoadData()
        {
            string query = "SELECT Id, StartDate, FlockName, BreedName, " +
                   "CurrentBirds as [Live Birds], TotalMortality as [Total Dead], " +
                   "ShedNumber as [Shed No], Status, StartAge " +
                   "FROM PoultryFlocks WHERE User_ID = @uID ORDER BY Id DESC";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uID", _userId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    guna2DataGridView1.DataSource = dt;

                    // যদি গ্রিডে 'Id' কলামটি দেখাতে না চান তবে এটি লুকানো যায়
                    //if (guna2DataGridView1.Columns["Id"] != null)
                      //  guna2DataGridView1.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            // 1. Initialize the Pop-up Form
            FrmAddFlock entryForm = new FrmAddFlock(_userId);

            // 2. Open the window as a Dialog (User must close it to return to the main screen)
            entryForm.ShowDialog();

            // 3. Refresh the DataGridView to show the newly added data
            LoadData();
        }
        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the clicked row is valid (not the header)
            if (e.RowIndex < 0) return;

            // 1. Edit Logic
            // Make sure you have a column named "Edit" in your DataGridView
            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Edit")
            {
                int id = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["Id"].Value);
                OpenEditForm(id);
            }

            // 2. Delete Logic
            // Make sure you have a column named "Delete" in your DataGridView
            if (guna2DataGridView1.Columns[e.ColumnIndex].Name == "Delete")
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells["Id"].Value);
                    DeleteData(id);
                }
            }
        }

        // --- Missing Functions that were causing Errors ---

        private void OpenEditForm(int id)
        {
            // Logic to open edit window (we can implement this later)
            MessageBox.Show("Edit form for ID: " + id);
        }

        private void DeleteData(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM PoultryFlocks WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the grid after deletion
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //Row select kora ache ki na check korbe
             if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                
                int id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["Id"].Value);

                
                FrmAddFlock editForm = new FrmAddFlock(_userId, id);
                editForm.ShowDialog();

               
                LoadData();
            }
            else
            {
                
                MessageBox.Show("at first select a row", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

            // ১. চেক করা হচ্ছে কোনো রো সিলেক্ট করা আছে কি না
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                // ২. কনফার্মেশন পপ-আপ দেখানো
                DialogResult result = MessageBox.Show("Are you sure you want to delete this record permanently?",
                                                    "Confirm Deletion",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // ৩. সিলেক্টেড রো থেকে আইডি নেওয়া
                        int id = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["Id"].Value);

                        // ৪. ডাটাবেজ থেকে ডিলিট করার লজিক
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "DELETE FROM PoultryFlocks WHERE Id = @id";
                            SqlCommand cmd = new SqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", id);

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // রো সিলেক্ট না করে ক্লিক করলে ওয়ার্নিং দিবে
                MessageBox.Show("Please select a row from the list first to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
    
}
