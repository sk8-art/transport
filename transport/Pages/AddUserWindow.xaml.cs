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

namespace transport.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUserWindow.xaml
    /// </summary>
    public partial class AddUserWindow : Window
    {
        public AddUserWindow()
        {
            InitializeComponent();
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

                // Проверка существования пользователя
                var existingUser = AppData.db.users.FirstOrDefault(u => u.email == TxbEmail.Text);
                if (existingUser != null)
                {
                    MessageBox.Show($"Пользователь с email {TxbEmail.Text} уже существует",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Добавление нового пользователя
                var newUser = new Model.users
                {
                    full_name = TxbFullName.Text,
                    email = TxbEmail.Text,
                    phone = TxbPhone.Text,
                    role = (CmbRole.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag?.ToString() ?? "client",
                    password_hash = "Temp123", // Временный пароль
                    is_first_login = true,
                    created_at = DateTime.Now,
                    is_blocked = false,
                    failed_attempts = 0
                };

                AppData.db.users.Add(newUser);
                AppData.db.SaveChanges();

                MessageBox.Show($"Пользователь {newUser.full_name} добавлен. Временный пароль: Temp123",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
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
