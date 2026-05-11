using System;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace finalproject
{
    public partial class Dashboard : Window
    {
        private const string ConnectionString = "Server=DESKTOP-737O265\\SQLEXPRESS03;Database=BankingDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        public Dashboard()
        {
            InitializeComponent();
            LoadUserData();
            LoadProfileImage();
        }

        // made public for callers (ProfileWindow) to request a refresh
        public void LoadProfileImagePublic() => LoadProfileImage();

        private void LoadProfileImage()
        {
            try
            {
                if (string.IsNullOrEmpty(Session.Username)) return;
                var pathDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "finalproject");
                if (!System.IO.Directory.Exists(pathDir)) return;
                // prefer a .png filename we save as during upload
                var preferred = System.IO.Path.Combine(pathDir, Session.Username + ".png");
                if (System.IO.File.Exists(preferred))
                {
                    var bmp = new System.Windows.Media.Imaging.BitmapImage();
                    using (var fs = System.IO.File.Open(preferred, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
                    {
                        bmp.BeginInit();
                        bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bmp.StreamSource = fs;
                        bmp.EndInit();
                        bmp.Freeze();
                    }
                    profileEllipse.Fill = new System.Windows.Media.ImageBrush(bmp);
                }
            }
            catch { }
        }

        private void LoadUserData()
        {
            if (string.IsNullOrEmpty(Session.Username)) return;

            txtWelcome.Text = $"Welcome, {Session.Username}";

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT Balance FROM Users WHERE Username=@username";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", Session.Username);
                        object val = cmd.ExecuteScalar();
                        decimal balance = 0;
                        if (val != null && decimal.TryParse(val.ToString(), out balance))
                        {
                            txtBalance.Text = $"Balance: {balance:C2}";
                        }
                        else
                        {
                            txtBalance.Text = "Balance: 0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeposit_Click(object sender, RoutedEventArgs e)
        {
            var w = new DepositWindow();
            w.Owner = this;
            w.TransactionCompleted += () => LoadUserData();
            w.ShowDialog();
        }

        private void btnWithdraw_Click(object sender, RoutedEventArgs e)
        {
            var w = new WithdrawWindow();
            w.Owner = this;
            w.TransactionCompleted += () => LoadUserData();
            w.ShowDialog();
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            var w = new TransactionHistory();
            w.Owner = this;
            w.ShowDialog();
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            var w = new ProfileWindow();
            w.Owner = this;
            w.ShowDialog();
            // try reload profile image after closing
            LoadProfileImage();
        }

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            var w = new SendMoneyWindow();
            w.Owner = this;
            w.ShowDialog();
            LoadUserData();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                Session.Username = null;
                var login = new MainWindow();
                login.Show();
                this.Close();
            }
        }
    }
}