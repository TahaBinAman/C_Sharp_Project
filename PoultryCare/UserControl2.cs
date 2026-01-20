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
    public partial class UserControl2 : UserControl
    {
        private int _currentUserId;
        string connectionString = @"Data Source=DESKTOP-6JJSDDS\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        public UserControl2(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        }
        public UserControl2()
        {
            InitializeComponent();
            
        }
        private void UserControl2_Load(object sender, EventArgs e)
        {
            LoadActiveFlocks();
        }
        private void LoadActiveFlocks()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // শুধুমাত্র Active ফ্লকগুলো আসবে
                string query = "SELECT Id, FlockName FROM PoultryFlocks WHERE Status = 'Active' AND User_ID = @uID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uID", _currentUserId); // Form4 থেকে পাস করা ইউজার আইডি

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbFlock.DataSource = dt;
                cmbFlock.DisplayMember = "FlockName"; // ইউজার নাম দেখবে
                cmbFlock.ValueMember = "Id";         // ব্যাকএন্ডে আইডি নিয়ে কাজ করবে
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int flockId = Convert.ToInt32(cmbFlock.SelectedValue);
           

            if (cmbFlock.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please select a flock and enter the number of dead birds.");
                return; // খালি থাকলে কোড আর সামনে যাবে না
            }

            // ২. চেক করুন সংখ্যা ছাড়া অন্য কিছু লিখছে কি না
            if (!int.TryParse(txtQuantity.Text, out int deadCount))
            {
                MessageBox.Show("Please enter a valid number for quantity.");
                return;
            }

   
            // বাকি সেভ করার কোড এখানে থাকবে...

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction(); // ডাটা নিরাপদ রাখার জন্য

                try
                {
                    // ১. মর্টালিটি টেবিলে তথ্য যোগ করা
                    string insertMortality = "INSERT INTO PoultryMortality (FlockId, MortalityDate, Quantity, Reason, User_ID) VALUES (@fId, @date, @qty, @reason, @uId)";
                    SqlCommand cmd1 = new SqlCommand(insertMortality, conn, transaction);
                    cmd1.Parameters.AddWithValue("@fId", flockId);
                    cmd1.Parameters.AddWithValue("@date", dtpDate.Value);
                    cmd1.Parameters.AddWithValue("@qty", deadCount);
                    cmd1.Parameters.AddWithValue("@reason", txtReason.Text);
                    cmd1.Parameters.AddWithValue("@uId", _currentUserId);
                    cmd1.ExecuteNonQuery();

                    // ২. PoultryFlocks টেবিলের রিয়েল-টাইম আপডেট
                    string updateFlock = "UPDATE PoultryFlocks SET CurrentBirds = CurrentBirds - @qty, TotalMortality = TotalMortality + @qty WHERE Id = @fId";
                    SqlCommand cmd2 = new SqlCommand(updateFlock, conn, transaction);
                    cmd2.Parameters.AddWithValue("@qty", deadCount);
                    cmd2.Parameters.AddWithValue("@fId", flockId);
                    cmd2.ExecuteNonQuery();

                    transaction.Commit(); // দুটি কাজ সফল হলে ডাটাবেজে পার্মানেন্ট হবে
                    MessageBox.Show("Mortality recorded and flock updated successfully!");

                    // ইনপুট বক্স খালি করা
                    txtQuantity.Clear();
                    txtReason.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback(); // ভুল হলে আগের অবস্থায় ফিরে যাবে
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
