using System;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace finalproject
{
    public partial class DepositWindow : Window
    {

        private const string ConnectionString = "Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        public event Action? TransactionCompleted;

        public DepositWindow()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnDeposit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAmount.Text.Trim()))
            {
                MessageBox.Show("Please enter amount.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid positive number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "UPDATE Users SET Balance = Balance + @amt WHERE Username=@username";
                        cmd.Parameters.AddWithValue("@amt", amount);
                        cmd.Parameters.AddWithValue("@username", Session.Username);
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            using (SqlCommand tcmd = conn.CreateCommand())
                            {
                                tcmd.CommandText = "INSERT INTO Transactions (Username, Type, Amount) VALUES (@username, @type, @amount)";
                                tcmd.Parameters.AddWithValue("@username", Session.Username);
                                tcmd.Parameters.AddWithValue("@type", "Deposit");
                                tcmd.Parameters.AddWithValue("@amount", amount);
                                tcmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Deposit successful.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            TransactionCompleted?.Invoke();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("User not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during deposit: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}