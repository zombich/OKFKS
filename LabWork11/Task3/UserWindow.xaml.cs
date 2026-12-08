using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Task3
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
                MessageBox.Show("Ты крутой", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Ты не крут", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
