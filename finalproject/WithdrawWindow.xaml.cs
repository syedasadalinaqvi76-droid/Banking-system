using System;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace finalproject
{
    public partial class WithdrawWindow : Window
    {
        private const string ConnectionString =
"Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        public event Action? TransactionCompleted;

        public WithdrawWindow()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnWithdraw_Click(object sender, RoutedEventArgs e)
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
                    using (SqlCommand cmd = new SqlCommand("SELECT Balance FROM Users WHERE Username=@username", conn))
                    {
                        cmd.Parameters.AddWithValue("@username", Session.Username);
                        object val = cmd.ExecuteScalar();
                        decimal balance = 0;
                        if (val != null && decimal.TryParse(val.ToString(), out balance))
                        {
                            if (balance < amount)
                            {
                                MessageBox.Show("Insufficient balance.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("User not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    using (SqlCommand ucmd = conn.CreateCommand())
                    {
                        ucmd.CommandText = "UPDATE Users SET Balance = Balance - @amt WHERE Username=@username";
                        ucmd.Parameters.AddWithValue("@amt", amount);
                        ucmd.Parameters.AddWithValue("@username", Session.Username);
                        int rows = ucmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            using (SqlCommand tcmd = conn.CreateCommand())
                            {
                                tcmd.CommandText = "INSERT INTO Transactions (Username, Type, Amount) VALUES (@username, @type, @amount)";
                                tcmd.Parameters.AddWithValue("@username", Session.Username);
                                tcmd.Parameters.AddWithValue("@type", "Withdraw");
                                tcmd.Parameters.AddWithValue("@amount", amount);
                                tcmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Withdrawal successful.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            TransactionCompleted?.Invoke();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Failed to withdraw.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during withdrawal: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}