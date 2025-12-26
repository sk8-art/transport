using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using transport.Classes;

namespace transport.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                DgUsers.ItemsSource = AppData.db.users.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var searchText = TxbSearch.Text.ToLower();
                var users = AppData.db.users.Where(u =>
                    u.email.ToLower().Contains(searchText) ||
                    u.full_name.ToLower().Contains(searchText)).ToList();
                DgUsers.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var addUserWindow = new AddUserWindow();
            addUserWindow.Owner = Window.GetWindow(this);
            bool? result = addUserWindow.ShowDialog();

            if (result == true)
            {
                LoadUsers(); // Обновить список
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgUsers.SelectedItem is Model.users selectedUser)
            {
                var editUserWindow = new EditUserWindow(selectedUser);
                editUserWindow.Owner = Window.GetWindow(this);
                bool? result = editUserWindow.ShowDialog();

                if (result == true)
                {
                    LoadUsers();
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для редактирования", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnBlock_Click(object sender, RoutedEventArgs e)
        {
            if (DgUsers.SelectedItem is Model.users selectedUser)
            {
                try
                {
                    var userInDb = AppData.db.users.FirstOrDefault(u => u.user_id == selectedUser.user_id);
                    if (userInDb != null)
                    {
                        userInDb.is_blocked = true;
                        AppData.db.SaveChanges();
                        MessageBox.Show($"Пользователь {userInDb.full_name} заблокирован", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadUsers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnUnblock_Click(object sender, RoutedEventArgs e)
        {
            if (DgUsers.SelectedItem is Model.users selectedUser)
            {
                try
                {
                    var userInDb = AppData.db.users.FirstOrDefault(u => u.user_id == selectedUser.user_id);
                    if (userInDb != null)
                    {
                        userInDb.is_blocked = false;
                        userInDb.failed_attempts = 0;
                        AppData.db.SaveChanges();
                        MessageBox.Show($"Пользователь {userInDb.full_name} разблокирован", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadUsers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnResetPassword_Click(object sender, RoutedEventArgs e)
        {
            if (DgUsers.SelectedItem is Model.users selectedUser)
            {
                try
                {
                    var userInDb = AppData.db.users.FirstOrDefault(u => u.user_id == selectedUser.user_id);
                    if (userInDb != null)
                    {
                        userInDb.password_hash = "Temp123";
                        userInDb.is_first_login = true;
                        AppData.db.SaveChanges();
                        MessageBox.Show($"Пароль сброшен для пользователя {userInDb.full_name}. Временный пароль: Temp123",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

    }
}
