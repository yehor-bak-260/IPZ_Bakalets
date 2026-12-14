using System;
using System.Windows;
using System.Windows.Controls;
using lab4_3.Entity;
using lab4_3.Infrastructure;
using lab4_3.Request;

namespace lab4_3
{
    public partial class RegisterWindow : Window
    {
        private readonly UserEntity _regUser = new();
        private readonly NetworkClient _networkClient;

        public string RegisteredLogin { get; private set; } = string.Empty;

        public RegisterWindow(NetworkClient networkClient)
        {
            InitializeComponent();
            _networkClient = networkClient;
            DataContext = _regUser;
        }

        private void RegPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is PasswordBox pb)
                    _regUser.Password = pb.Password;
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_regUser, ex, "Помилка введення пароля.");
            }
        }

        private void RegConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is PasswordBox pb)
                    _regUser.ConfirmPassword = pb.Password;
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_regUser, ex, "Помилка підтвердження пароля.");
            }
        }

        private async void RegisterSubmitButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_regUser);
                _regUser.IsBusy = true;

                bool created = await _networkClient.RegisterAsync(
                    _regUser.Login,
                    _regUser.Password,
                    _regUser.ConfirmPassword,
                    _regUser.FullName);

                if (created)
                {
                    RegisteredLogin = _regUser.Login.Trim();
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_regUser, ex, "Не вдалося завершити реєстрацію.");
            }
            finally
            {
                _regUser.IsBusy = false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}