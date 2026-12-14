using System;
using System.Windows;
using System.Windows.Threading;
using lab4_3.Infrastructure;

namespace lab4_3;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        ErrorHelper.LogException(e.Exception);
        MessageBox.Show(
            "Виникла непередбачена помилка. Деталі записано у client.log.",
            "Помилка",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }
}