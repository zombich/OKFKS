using System.Security.Principal;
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

namespace LabWork11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool _isAdmin = false;
        bool _isUser = false;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new WindowsPrincipal(identity);

            AccountInfoTextBox.Text = identity.Name;
            AuthInfoTextBox.Text = $"Тип аутентификации: {identity.AuthenticationType}" + $"\nСтатус аутентификации: {identity.IsAuthenticated}";

            _isAdmin = principal.IsInRole(WindowsBuiltInRole.Administrator);
            _isUser = principal.IsInRole(WindowsBuiltInRole.User);
        }

        private void SecretInfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isAdmin) {
                MessageBox.Show("Тут очень секретная информация ПАРОЛЬ ОТ ВКОНТАКТЕ:123456", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                MemeImage.Visibility = Visibility.Visible;
            }
            else {
                MessageBox.Show("Недостаточно прав", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (_isUser)
            {
               MessageBox.Show("Ты крут", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Ты не крут", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}