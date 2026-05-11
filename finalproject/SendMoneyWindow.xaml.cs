using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace finalproject
{
    public partial class SendMoneyWindow : Window
    {
        private const string ConnectionString = "Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";
        private string? lookedUpRecipientUsername;
        public SendMoneyWindow()
        {
            InitializeComponent();
        }
        private ImageBrush? GetProfileImageBrush(string username)
        {
            try
            {
                var pathDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "finalproject");
                if (!Directory.Exists(pathDir)) return null;
                var preferred = System.IO.Path.Combine(pathDir, username + ".png");
                if (File.Exists(preferred))
                {
                    var bmp = new BitmapImage();
                    using (var fs = System.IO.File.Open(preferred, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
                    {
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = fs;
                        bmp.EndInit();
                        bmp.Freeze();
                    }
                    return new ImageBrush(bmp);
                }
            }
            catch { }
            return null;
        }
        private void btnLookup_Click(object sender, RoutedEventArgs e)
        {
            string phone = txtRecipient.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Please enter a phone number to lookup.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT Username FROM Users WHERE Phone=@p", conn))
                    {
                        cmd.Parameters.AddWithValue("@p", phone);
                        var res = cmd.ExecuteScalar();
                        if (res == null)
                        {
                            MessageBox.Show("No user found with that phone number.", "Not found", MessageBoxButton.OK, MessageBoxImage.Information);
                            txtRecipientName.Text = "(unknown)";
                            imgRecipient.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0F0F0F"));
                            lookedUpRecipientUsername = null;
                            return;
                        }

                        lookedUpRecipientUsername = res.ToString();
                        txtRecipientName.Text = lookedUpRecipientUsername;

                        var brush = GetProfileImageBrush(lookedUpRecipientUsername);
                        if (brush != null)
                            imgRecipient.Fill = brush;
                        else
                            imgRecipient.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0F0F0F"));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lookup error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtRecipient.Text.Trim()))
            {
                MessageBox.Show("Please enter recipient phone number (then click Lookup).", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrEmpty(lookedUpRecipientUsername))
            {
                MessageBox.Show("Please perform Lookup to select the recipient before sending.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Enter a valid positive number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    // recipient already resolved by lookup
                    var recipient = lookedUpRecipientUsername;

                    if (string.IsNullOrEmpty(recipient))
                    {
                        MessageBox.Show("Recipient not selected.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // check sender balance
                    decimal balance = 0;
                    using (var cmd = new SqlCommand("SELECT Balance FROM Users WHERE Username=@u", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", Session.Username);
                        var val = cmd.ExecuteScalar();
                        if (val == null || !decimal.TryParse(val.ToString(), out balance))
                        {
                            MessageBox.Show("Sender balance not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    if (balance < amount)
                    {
                        MessageBox.Show("Insufficient balance.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tran;
                                cmd.CommandText = "UPDATE Users SET Balance = Balance - @amt WHERE Username=@u";
                                cmd.Parameters.AddWithValue("@amt", amount);
                                cmd.Parameters.AddWithValue("@u", Session.Username);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tran;
                                cmd.CommandText = "UPDATE Users SET Balance = Balance + @amt WHERE Username=@r";
                                cmd.Parameters.AddWithValue("@amt", amount);
                                cmd.Parameters.AddWithValue("@r", recipient);
                                cmd.ExecuteNonQuery();
                            }
                            using (var cmd = conn.CreateCommand())
                            {
                                cmd.Transaction = tran;
                                cmd.CommandText = "INSERT INTO Transactions (Username, Type, Amount) VALUES (@u, @t, @a)";
                                cmd.Parameters.AddWithValue("@u", Session.Username);
                                cmd.Parameters.AddWithValue("@t", "Send");
                                cmd.Parameters.AddWithValue("@a", amount);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            MessageBox.Show("Sent successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            this.Close();
                        }
                        catch
                        {
                            tran.Rollback();
                            MessageBox.Show("Failed to send.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}