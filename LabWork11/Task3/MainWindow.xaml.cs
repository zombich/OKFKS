using Microsoft.Win32;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Task3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppDbContext.InitializeDatabase();
        }

        private void LocateKeyButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                KeyPathTextBox.Text = dialog.FileName;
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string keyPath = KeyPathTextBox.Text;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(keyPath) || !File.Exists(keyPath))
            {
                MessageBox.Show("Файл ключа не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Login == login);
            if (user == null)
            {
                MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                byte[] privateKey = File.ReadAllBytes(keyPath);
                byte[] token = RandomNumberGenerator.GetBytes(32);
                byte[] signature;
                bool isValid;

                using (var rsaSign = RSA.Create())
                {
                    rsaSign.ImportRSAPrivateKey(privateKey, out _);
                    signature = rsaSign.SignData(token, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);
                }


                using (var rsaVerify = RSA.Create())
                {
                    rsaVerify.ImportRSAPublicKey(user.PublicKey, out _);
                    isValid = rsaVerify.VerifyData(token, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pss);
                }

                if (!isValid)
                {
                    MessageBox.Show("Выбран неподходящий ключ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var window = new UserWindow(user);
                Hide();
                window.ShowDialog();
                Show();
            }
            catch
            {
                MessageBox.Show("Выбран неподходящий ключ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
        }
    }
}