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
using transport.Model;

namespace transport.Pages
{
    /// <summary>
    /// Логика взаимодействия для SignPage.xaml
    /// </summary>

    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static string Email { get; set; }
    }

    public partial class SignPage : Page
    {
        public SignPage()
        {
            InitializeComponent();
        }

        private bool ValidateFields()
        {
            bool isValid = true;

            TxbLogin.Background = Brushes.White;
            TxbPassword.Background = Brushes.White;
            TxbLogin.ToolTip = "";
            TxbPassword.ToolTip = "";

            if (string.IsNullOrWhiteSpace(TxbLogin.Text))
            {
                TxbLogin.Background = Brushes.LightPink;
                TxbLogin.ToolTip = "Email обязателен для заполнения";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(TxbPassword.Text))
            {
                TxbPassword.Background = Brushes.LightPink;
                TxbPassword.ToolTip = "Пароль обязателен для заполнения";
                isValid = false;
            }

            return isValid;
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields())
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Проверяем существует ли пользователь
                var user = AppData.db.users.FirstOrDefault(u => u.email == TxbLogin.Text);

                if (user == null)
                {
                    MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные",
                        "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    TxbPassword.Clear();
                    TxbPassword.Focus();
                    return;
                }

                // Проверяем блокировку аккаунта
                if (user.is_blocked == true)
                {
                    MessageBox.Show("Вы заблокированы. Обратитесь к администратору",
                        "Блокировка аккаунта", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверяем временную блокировку
                if (user.blocked_until != null && user.blocked_until > DateTime.Now)
                {
                    MessageBox.Show($"Аккаунт временно заблокирован до {user.blocked_until.Value:dd.MM.yyyy HH:mm}. Обратитесь к администратору",
                        "Временная блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // ПРОВЕРКА НЕАКТИВНОСТИ 1 МЕСЯЦ
                if (user.last_login_date != null)
                {
                    TimeSpan inactivityPeriod = DateTime.Now - user.last_login_date.Value;
                    if (inactivityPeriod.TotalDays > 30) // Более 30 дней неактивности
                    {
                        user.is_blocked = true;
                        AppData.db.SaveChanges();
                        MessageBox.Show("Аккаунт заблокирован из-за неактивности (более 1 месяца). Обратитесь к администратору",
                            "Блокировка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                // Проверяем правильность пароля
                if (user.password_hash != TxbPassword.Text)
                {
                    // Увеличиваем счетчик неудачных попыток
                    user.failed_attempts = (user.failed_attempts ?? 0) + 1;

                    if (user.failed_attempts >= 3)
                    {
                        user.is_blocked = true;
                        user.blocked_until = DateTime.Now.AddHours(24); // Блокировка на 24 часа
                        MessageBox.Show("Вы ввели неверный логин или пароль 3 раза подряд. Аккаунт заблокирован на 24 часа.",
                            "Блокировка аккаунта", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Вы ввели неверный логин или пароль. Осталось попыток: {3 - user.failed_attempts}",
                            "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    AppData.db.SaveChanges();
                    TxbPassword.Clear();
                    TxbPassword.Focus();
                    return;
                }

                // ОБНОВЛЯЕМ ДАТУ ПОСЛЕДНЕГО ВХОДА
                user.last_login_date = DateTime.Now;

                // Сбрасываем счетчик неудачных попыток при успешном входе
                user.failed_attempts = 0;
                user.is_blocked = false;
                user.blocked_until = null;
                AppData.db.SaveChanges();

                // Сохраняем текущего пользователя
                AppData.CurrentUser = user;

                // Проверяем, первый ли это вход
                if (user.is_first_login == true)
                {
                    // Первый вход - открываем форму смены пароля
                    ChangePasswordWindow changePasswordWindow = new ChangePasswordWindow(user);
                    changePasswordWindow.ShowDialog();

                    // Если пользователь не сменил пароль, выход
                    if (user.is_first_login == true)
                    {
                        MessageBox.Show("Для продолжения работы необходимо сменить пароль",
                            "Требуется смена пароля", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Навигация в зависимости от роли
                NavigateByRole(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateByRole(users user)
        {
            switch (user.role.ToLower())
            {
                case "manager":
                    NavigationService.Navigate(new ManagerPage());
                    MessageBox.Show($"Добро пожаловать, руководитель {user.full_name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;

                case "logist":
                    NavigationService.Navigate(new LogistPage());
                    MessageBox.Show($"Добро пожаловать, логист {user.full_name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;

                case "mechanic":
                    NavigationService.Navigate(new MechanicPage());
                    MessageBox.Show($"Добро пожаловать, механик {user.full_name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;

                case "client":
                    NavigationService.Navigate(new ClientPage());
                    MessageBox.Show($"Добро пожаловать, клиент {user.full_name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;
                case "admin":
                    NavigationService.Navigate(new AdminPage());
                    MessageBox.Show($"Добро пожаловать, руководитель {user.full_name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                    break;

                default:
                    MessageBox.Show($"Роль '{user.role}' не поддерживается",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
        }

        private void BtnRegist_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void TxbPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnSignIn_Click(sender, e);
            }
        }
    }
}