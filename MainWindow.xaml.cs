using System;
using System.Linq;
using System.Windows;

namespace Test
{
    public partial class MainWindow : Window
    {
        public static Пользователи CurrentUser { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            txtLogin.Focus();
        }

        private void Login(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    var user = db.Пользователи
                        .FirstOrDefault(u => u.логин == login && u.пароль == password);

                    if (user != null)
                    {
                        CurrentUser = user;
                        OpenWindowByRole(user.роль);
                    }
                    else
                    {
                        ShowError("Неверный логин или пароль");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к БД: {ex.Message}");
            }
        }

        private void GuestLogin()
        {
            CurrentUser = new Пользователи
            {
                роль = "Гость",
                фио = "Гостевой пользователь",
                логин = "guest"
            };

            OpenClientWindow();
        }

        private void OpenWindowByRole(string role)
        {
            switch (role)
            {
                case "Администратор":
                    OpenAdminWindow();
                    break;

                case "Менеджер":
                case "Клиент":
                case "Гость":
                    OpenClientWindow();
                    break;

                default:
                    ShowError($"Неизвестная роль: {role}");
                    break;
            }
        }

        private void OpenAdminWindow()
        {
            try
            {
                Admin adminWindow = new Admin();
                adminWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Не удалось открыть окно администратора: {ex.Message}");
            }
        }

        private void OpenClientWindow()
        {
            try
            {
                Client clientWindow = new Client();
                clientWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Не удалось открыть окно клиента: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            Login(txtLogin.Text, txtPassword.Password);
        }

        private void btnGuest_Click(object sender, RoutedEventArgs e)
        {
            GuestLogin();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void txtPassword_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                Login(txtLogin.Text, txtPassword.Password);
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            txtError.Text = message;
            txtError.Visibility = Visibility.Visible;
            txtLogin.Focus();
            txtLogin.SelectAll();
        }

        private void txtLogin_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            txtError.Visibility = Visibility.Collapsed;
        }
    }
}