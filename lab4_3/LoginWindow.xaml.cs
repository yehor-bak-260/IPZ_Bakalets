using System;
using System.Windows;
using System.Windows.Controls;
using lab4_3.Entity;
using lab4_3.Infrastructure;
using lab4_3.Request;

namespace lab4_3
{
    public partial class LoginWindow : Window
    {
        private readonly UserEntity _user = new();
        private readonly NetworkClient _networkClient;

        public LoginWindow() : this(new NetworkClient())
        {
        }

        public LoginWindow(NetworkClient networkClient)
        {
            InitializeComponent();
            _networkClient = networkClient;
            DataContext = _user;
        }

        private void PasswordBoxInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is PasswordBox pb)
                {
                    _user.Password = pb.Password;
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_user, ex, "Помилка під час введення пароля.");
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_user);
                _user.IsBusy = true;

                bool ok = await _networkClient.LoginAsync(_user.Login, _user.Password);
                if (ok)
                {
                    string displayUser = !string.IsNullOrWhiteSpace(_networkClient.CurrentLogin)
                        ? _networkClient.CurrentLogin!
                        : _user.Login.Trim();

                    MainWindow mainWindow = new(_networkClient, displayUser);
                    mainWindow.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_user, ex, "Не вдалося виконати вхід.");
            }
            finally
            {
                _user.IsBusy = false;
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_user);
                RegisterWindow registerWindow = new(_networkClient)
                {
                    Owner = this
                };

                bool? result = registerWindow.ShowDialog();
                if (result == true && !string.IsNullOrWhiteSpace(registerWindow.RegisteredLogin))
                {
                    _user.Login = registerWindow.RegisteredLogin;
                    _user.ErrorText = "Реєстрацію завершено. Введіть пароль для входу.";
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_user, ex, "Помилка відкриття вікна реєстрації.");
            }
        }
    }
}