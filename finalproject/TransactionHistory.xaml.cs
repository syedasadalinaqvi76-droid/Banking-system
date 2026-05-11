using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace finalproject
{
    public partial class TransactionHistory : Window
    {
        private const string ConnectionString =
"Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        public TransactionHistory()
        {
            InitializeComponent();
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT TransactionId, Type, Amount, Date FROM Transactions WHERE Username=@username ORDER BY Date DESC";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", Session.Username);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgTransactions.ItemsSource = dt.DefaultView;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading transactions: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}