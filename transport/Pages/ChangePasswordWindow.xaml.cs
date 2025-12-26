using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using transport.Classes;

namespace transport.Pages
{
    public partial class ChangePasswordWindow : Window
    {
        private Model.users _user;
        private int _failedAttempts = 0;

        public ChangePasswordWindow(Model.users user)
        {
            InitializeComponent();
            _user = user;
            this.Owner = Application.Current.MainWindow;
        }

        private bool ValidateFields()
        {
            bool isValid = true;

            // Сбрасываем цвета
            TxbCurrentPassword.Background = Brushes.White;
            TxbNewPassword.Background = Brushes.White;
            TxbConfirmPassword.Background = Brushes.White;
            TxbCurrentPassword.ToolTip = "";
            TxbNewPassword.ToolTip = "";
            TxbConfirmPassword.ToolTip = "";

            // Проверка текущего пароля
            if (string.IsNullOrWhiteSpace(TxbCurrentPassword.Text))
            {
                TxbCurrentPassword.Background = Brushes.LightPink;
                TxbCurrentPassword.ToolTip = "Текущий пароль обязателен для заполнения";
                isValid = false;
            }

            // Проверка нового пароля
            if (string.IsNullOrWhiteSpace(TxbNewPassword.Text))
            {
                TxbNewPassword.Background = Brushes.LightPink;
                TxbNewPassword.ToolTip = "Новый пароль обязателен для заполнения";
                isValid = false;
            }
            else if (TxbNewPassword.Text.Length < 6)
            {
                TxbNewPassword.Background = Brushes.LightPink;
                TxbNewPassword.ToolTip = "Пароль должен содержать минимум 6 символов";
                isValid = false;
            }

            // Проверка подтверждения пароля
            if (string.IsNullOrWhiteSpace(TxbConfirmPassword.Text))
            {
                TxbConfirmPassword.Background = Brushes.LightPink;
                TxbConfirmPassword.ToolTip = "Подтверждение пароля обязательно для заполнения";
                isValid = false;
            }

            return isValid;
        }

        private void BtnChange_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверяем, не заблокирован ли уже пользователь
                if (_user.is_blocked == true)
                {
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору",
                        "Блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.DialogResult = false;
                    this.Close();
                    return;
                }

                // Проверка заполнения полей
                if (!ValidateFields())
                {
                    MessageBox.Show("Заполните все обязательные поля!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка правильности текущего пароля
                if (TxbCurrentPassword.Text != _user.password_hash)
                {
                    _failedAttempts++;

                    // Проверяем, достигли ли 3 неудачных попыток
                    if (_failedAttempts >= 3)
                    {
                        // Блокируем пользователя в базе данных
                        var userInD = AppData.db.users.FirstOrDefault(u => u.user_id == _user.user_id);
                        if (userInD != null)
                        {
                            userInD.is_blocked = true;
                            AppData.db.SaveChanges();

                            MessageBox.Show("Вы ввели неверный текущий пароль 3 раза подряд. Аккаунт заблокирован. Обратитесь к администратору",
                                "Блокировка аккаунта", MessageBoxButton.OK, MessageBoxImage.Error);

                            this.DialogResult = false;
                            this.Close();
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Текущий пароль введен неверно. Осталось попыток: {3 - _failedAttempts}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        TxbCurrentPassword.Clear();
                        TxbCurrentPassword.Focus();
                        return;
                    }
                }

                // Проверка совпадения нового пароля и подтверждения
                if (TxbNewPassword.Text != TxbConfirmPassword.Text)
                {
                    MessageBox.Show("Новый пароль и подтверждение не совпадают",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    TxbConfirmPassword.Clear();
                    TxbConfirmPassword.Focus();
                    return;
                }

                // Проверка отличия нового пароля от текущего
                if (TxbNewPassword.Text == _user.password_hash)
                {
                    MessageBox.Show("Новый пароль должен отличаться от текущего",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    TxbNewPassword.Clear();
                    TxbConfirmPassword.Clear();
                    TxbNewPassword.Focus();
                    return;
                }

                // Обновление пароля в базе данных
                var userInDb = AppData.db.users.FirstOrDefault(u => u.user_id == _user.user_id);
                if (userInDb != null)
                {
                    userInDb.password_hash = TxbNewPassword.Text;
                    userInDb.is_first_login = false;
                    userInDb.last_password_change = DateTime.Now;

                    AppData.db.SaveChanges();

                    // Сообщение об УСПЕШНОЙ смене пароля
                    MessageBox.Show("Пароль успешно изменен!",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене пароля: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}