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
    public partial class UserControl4 : UserControl
    {
        private int _currentUserId;
        string connectionString = @"Data Source=DESKTOP-6JJSDDS\SQLEXPRESS;Initial Catalog=POULTRY;Integrated Security=True";
        public UserControl4(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        }

        private void UserControl4_Load(object sender, EventArgs e)
        {
            LoadFlocks();
            LoadIncomeHistory();
        }

        private void LoadFlocks()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // আইডি এবং নাম একসাথে দেখানোর জন্য কুয়েরি
                    string query = "SELECT Id, ('ID: ' + CAST(Id AS VARCHAR) + ' - ' + FlockName) AS DisplayName FROM PoultryFlocks WHERE User_ID = @uId";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uId", _currentUserId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        cmbFlock.DataSource = dt;
                        cmbFlock.DisplayMember = "DisplayName";
                        cmbFlock.ValueMember = "Id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading flocks: " + ex.Message);
            }

        }

        private void LoadIncomeHistory()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT i.SaleDate as [Date], f.FlockName as [Flock], i.SaleType as [Item], " +
                                   "i.Quantity, i.Rate, (i.Quantity * i.Rate) as [Total Income] " +
                                   "FROM PoultryIncome i JOIN PoultryFlocks f ON i.FlockId = f.Id " +
                                   "WHERE i.User_ID = @uId ORDER BY i.IncId DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@uId", _currentUserId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvIncome.DataSource = dt; // গ্রিডের নাম নিশ্চিত করুন
                    dgvIncome.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex) { MessageBox.Show("History Load Error: " + ex.Message); }
        }
      

        

        private void btnCaculate_Click(object sender, EventArgs e)
        {
            // ১. ভ্যালিডেশন (ইংরেজি পপআপ)
            if (cmbFlock.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text) || string.IsNullOrWhiteSpace(txtRate.Text))
            {
                MessageBox.Show("Please fill all fields before saving!", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ২. নাম্বার ফরম্যাট চেক
            if (!decimal.TryParse(txtQuantity.Text, out decimal qty) || !decimal.TryParse(txtRate.Text, out decimal rate))
            {
                MessageBox.Show("Please enter valid numeric values!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction(); // একসাথে দুটি টেবিল আপডেট

                try
                {
                    // ৩. ইনকাম সেভ করা
                    string incomeSql = "INSERT INTO PoultryIncome (FlockId, SaleType, Quantity, Rate, SaleDate, User_ID) " +
                                       "VALUES (@fId, @type, @qty, @rate, @date, @uId)";
                    SqlCommand cmd = new SqlCommand(incomeSql, conn, transaction);
                    cmd.Parameters.AddWithValue("@fId", cmbFlock.SelectedValue);
                    cmd.Parameters.AddWithValue("@type", cmbSaleType.Text);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@rate", rate);
                    cmd.Parameters.AddWithValue("@date", dtpSaleDate.Value);
                    cmd.Parameters.AddWithValue("@uId", _currentUserId);
                    cmd.ExecuteNonQuery();

                    // ৪. মুরগি বিক্রি হলে স্টক কমানো
                    if (cmbSaleType.Text == "Chicken")
                    {
                        string updateFlockSql = "UPDATE PoultryFlocks SET CurrentBirds = CurrentBirds - @qty WHERE Id = @fId";
                        SqlCommand updateCmd = new SqlCommand(updateFlockSql, conn, transaction);
                        updateCmd.Parameters.AddWithValue("@qty", qty);
                        updateCmd.Parameters.AddWithValue("@fId", cmbFlock.SelectedValue);
                        updateCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Sales recorded and stock updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // রিফ্রেশ
                    txtQuantity.Clear();
                    txtRate.Clear();
                    LoadIncomeHistory();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
