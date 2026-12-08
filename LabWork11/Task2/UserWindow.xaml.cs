using System.Windows;

namespace Task2
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        private readonly User _user;
        private readonly AppDbContext _context = new();
        public UserWindow(User user)
        {
            InitializeComponent();
            _user = user;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InfoTextBlock.Text = $"Добро пожаловать, {_user.Login}! Роль - {_user.Role}.";
        }

        private void RemoveUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_user.Role is "Admin")
            {
                var selectedUser = _context.Users.FirstOrDefault(u => u.Login == LoginTextBox.Text);
                if (selectedUser is not null)
                {
                    _context.Users.Remove(selectedUser);
                    _context.SaveChanges();
                }
                MessageBox.Show("Пользователь удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Недостаточно прав", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChangeRoleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_user.Role is "Admin" or "Manager")
            {
                var selectedUser = _context.Users.FirstOrDefault(u => u.Login == LoginTextBox.Text);
                if (selectedUser is not null)
                {
                    selectedUser.Role = RoleTextBox.Text;
                    _context.Users.Update(selectedUser);
                    _context.SaveChanges();
                }
                MessageBox.Show("Роль изменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Недостаточно прав", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateUserPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (_user.Role is "Admin" or "User")
            {
                var selectedUser = _context.Users.FirstOrDefault(u => u.Login == _user.Login);
                if (selectedUser is not null)
                {
                    selectedUser.Password = UserPasswordBox.Password;
                    _context.Users.Update(selectedUser);
                    _context.SaveChanges();
                }
                MessageBox.Show("Пароль изменен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Вы не можете менять свой пароль обратитесь к администатору", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
