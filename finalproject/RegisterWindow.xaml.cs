using System;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace finalproject
{
    public partial class RegisterWindow : Window
    {
        private const string ConnectionString = "Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            var login = new MainWindow();
            login.Show();
            this.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();
            string email = string.Empty;
            string phone = string.Empty;

            if (this.FindName("txtEmail") is System.Windows.Controls.TextBox et)
                email = et.Text.Trim();
            if (this.FindName("txtPhone") is System.Windows.Controls.TextBox pt)
                phone = pt.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Please provide username, email, phone and password.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(1) FROM Users WHERE Username=@username OR Email=@email OR Phone=@phone";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        checkCmd.Parameters.AddWithValue("@email", email);
                        checkCmd.Parameters.AddWithValue("@phone", phone);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("Username, email or phone already exists. Choose another.", "Registration Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }

                    string insertSql = "INSERT INTO Users (Username, Password, Email, Phone, Balance) VALUES (@username, @password, @email, @phone, 0)";
                    using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@password", password);
                        insertCmd.Parameters.AddWithValue("@email", email);
                        insertCmd.Parameters.AddWithValue("@phone", phone);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registration successful. You can now login.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    var login = new MainWindow();
                    login.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during registration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}