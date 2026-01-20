using Guna.UI2.WinForms;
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

namespace PoultryCare
{
    public partial class UserControl3 : UserControl
    {

        string connectionString = @"Data Source=DESKTOP-6JJSDDS\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        private int _currentUserId;
        public UserControl3()
        {
            InitializeComponent();
        }
        public UserControl3(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        }

        private void UserControl3_Load(object sender, EventArgs e)
        {
            LoadFlocks();
            LoadExpenseHistory();

        }

        private void LoadExpenseHistory()
        {

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Flock ID এবং Name দুটোই গ্রিডে দেখাবে
                    string query = "SELECT f.Id as [Flock ID], f.FlockName, e.ExpenseType as [Category], e.Amount, e.ExpenseDate as [Date] " +
                                   "FROM PoultryExpenses e JOIN PoultryFlocks f ON e.FlockId = f.Id " +
                                   "WHERE e.User_ID = @uId ORDER BY e.ExpId DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uId", _currentUserId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                
                    dgvExpenses.DataSource = dt; // আপনার গ্রিডভিউ-এর নাম
                   // dgvExpenses.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("History Load Error: " + ex.Message);
            }
        }

        private void LoadFlocks()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // আইডি এবং নাম একসাথে দেখানোর কুয়েরি
                    string query = "SELECT Id, ('ID: ' + CAST(Id AS VARCHAR) + ' - ' + FlockName) AS DisplayName FROM PoultryFlocks WHERE Status = 'Active' AND User_ID = @uId";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uId", _currentUserId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbFlock.DataSource = dt;
                    cmbFlock.DisplayMember = "DisplayName"; // ইউজার আইডি ও নাম দেখবে
                    cmbFlock.ValueMember = "Id"; // ডাটাবেজে আইডি সেভ হবে
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Flock load error: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            // ১. চেক করুন ঘরগুলো খালি কি না (এরর বন্ধ হবে)
            if (cmbFlock.SelectedValue == null || string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please Select a flovk and enter the Amount");
                return;
            }

            // ২. চেক করুন সংখ্যা ছাড়া অন্য কিছু লিখেছে কি না
            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please Enter  a valid numberic amount!!!!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "INSERT INTO PoultryExpenses (FlockId, ExpenseType, Amount, ExpenseDate, User_ID) VALUES (@fId, @type, @amt, @date, @uId)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@fId", cmbFlock.SelectedValue);
                    cmd.Parameters.AddWithValue("@type", cmbType.Text);
                    cmd.Parameters.AddWithValue("@amt", amount); // ডেসিমাল মান পাঠানো হচ্ছে
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                    cmd.Parameters.AddWithValue("@uId", _currentUserId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Expense Recorded Successfully!");

                    txtAmount.Clear();
                    LoadExpenseHistory(); // এখানে গ্রিড আপডেট হবে
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // ২. নিচের গ্রিডে ইতিহাস দেখানো (View)
       
        private void dgvExpenses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
