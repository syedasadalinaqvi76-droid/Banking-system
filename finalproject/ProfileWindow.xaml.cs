using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace finalproject
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            txtUser.Text = Session.Username ?? "Unknown";
        }

        private void btnUpload_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp";
            if (dlg.ShowDialog() == true)
            {
                try
                {

                    // Load image from the chosen file into memory to avoid file locks
                    BitmapImage bmp = new BitmapImage();
                    using (var fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        bmp.BeginInit();
                        bmp.CacheOption = BitmapCacheOption.OnLoad;
                        bmp.StreamSource = fs;
                        bmp.EndInit();
                        bmp.Freeze();
                    }
                    imgProfile.Fill = new ImageBrush(bmp);
                    // Save path to a file per user. Delete any previous images for this user first so the newest is used.
                    var path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "finalproject");
                    Directory.CreateDirectory(path);
                    // remove existing files that match username.*
                    var existing = Directory.GetFiles(path, Session.Username + ".*");
                    foreach (var filePath in existing)
                    {
                        try { File.Delete(filePath); } catch { }
                    }
                    // Use a normalized destination filename (png) to avoid ambiguity
                    var dest = System.IO.Path.Combine(path, Session.Username + ".png");
                    // Save as PNG regardless of source extension by copying the file bytes
                    File.Copy(dlg.FileName, dest, true);

                    // notify owner (dashboard) to refresh its displayed avatar if possible
                    if (this.Owner is Dashboard d)
                    {
                        try { d.LoadProfileImagePublic(); } catch { }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}