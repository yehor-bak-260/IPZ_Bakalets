using System;
using System.IO;
using System.Windows;
using lab4_3.Entity;

namespace lab4_3.Infrastructure
{
    public static class ErrorHelper
    {
        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "client.log");

        public static void ClearError(UserEntity user)
        {
            user.ErrorText = string.Empty;
        }

        public static void ClearError(BookingViewModel vm)
        {
            vm.ErrorText = string.Empty;
            vm.StatusText = string.Empty;
        }

        public static void LogException(Exception ex)
        {
            try
            {
                string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}";
                File.AppendAllText(LogPath, line);
            }
            catch
            {
                // Ігноруємо помилки запису логу, щоб не зламати UI
            }
        }

        public static void HandleError(UserEntity user, Exception ex, string fallbackMessage)
        {
            LogException(ex);
            user.ErrorText = ex is ApiException ? ex.Message : fallbackMessage;
        }

        public static void HandleError(BookingViewModel vm, Exception ex, string fallbackMessage)
        {
            LogException(ex);
            vm.ErrorText = ex is ApiException ? ex.Message : fallbackMessage;

            if (ex is not ApiException)
            {
                MessageBox.Show($"{fallbackMessage}\nДеталі записано у client.log.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}