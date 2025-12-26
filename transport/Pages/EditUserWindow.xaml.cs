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
using System.Windows.Shapes;
using transport.Classes;
using transport.Model;

namespace transport.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditUserWindow.xaml
    /// </summary>
    public partial class EditUserWindow : Window
    {
        private Model.users _user;
        public EditUserWindow(Model.users user)
        {
            InitializeComponent();
            _user = user;
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                // Загружаем данные пользователя в форму
                TxbFullName.Text = _user.full_name;
                TxbEmail.Text = _user.email;
                TxbPhone.Text = _user.phone ?? "";

                // Устанавливаем роль в ComboBox
                foreach (ComboBoxItem item in CmbRole.Items)
                {
                    if (item.Tag.ToString() == _user.role)
                    {
                        CmbRole.SelectedItem = item;
                        break;
                    }
                }

                ChkIsBlocked.IsChecked = _user.is_blocked;
                ChkIsFirstLogin.IsChecked = _user.is_first_login;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка заполнения полей
                if (string.IsNullOrWhiteSpace(TxbFullName.Text) ||
                    string.IsNullOrWhiteSpace(TxbEmail.Text))
                {
                    MessageBox.Show("Заполните обязательные поля", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка уникальности email (если изменили)
                if (TxbEmail.Text != _user.email)
                {
                    var existingUser = AppData.db.users.FirstOrDefault(u => u.email == TxbEmail.Text);
                    if (existingUser != null)
                    {
                        MessageBox.Show($"Пользователь с email {TxbEmail.Text} уже существует",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                // Обновляем пользователя в базе данных
                var userInDb = AppData.db.users.FirstOrDefault(u => u.user_id == _user.user_id);
                if (userInDb != null)
                {
                    userInDb.full_name = TxbFullName.Text;
                    userInDb.email = TxbEmail.Text;
                    userInDb.phone = TxbPhone.Text;
                    userInDb.role = (CmbRole.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "client";
                    userInDb.is_blocked = ChkIsBlocked.IsChecked ?? false;
                    userInDb.is_first_login = ChkIsFirstLogin.IsChecked ?? false;

                    AppData.db.SaveChanges();

                    MessageBox.Show($"Данные пользователя {userInDb.full_name} обновлены",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
