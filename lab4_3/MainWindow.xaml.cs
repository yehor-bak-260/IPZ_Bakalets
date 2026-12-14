using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using lab4_3.Entity;
using lab4_3.Infrastructure;
using lab4_3.Request;

namespace lab4_3
{
    public partial class MainWindow : Window
    {
        private readonly BookingViewModel _vm = new();
        private readonly NetworkClient _networkClient;
        private readonly string _currentUser;
        private bool _isRedirectingToLogin;

        public MainWindow() : this(new NetworkClient(), "passenger")
        {
        }

        public MainWindow(NetworkClient networkClient, string currentUser)
        {
            InitializeComponent();
            _networkClient = networkClient;
            _currentUser = currentUser;
            DataContext = _vm;

            UserGreetingText.Text = $"Користувач: {_currentUser}";
            LoadInitialCities();
        }

        private bool HandleUnauthorizedIfNeeded(Exception ex)
        {
            if (ex is ApiException apiEx &&
                string.Equals(apiEx.Code, "UNAUTHORIZED", StringComparison.OrdinalIgnoreCase))
            {
                if (_isRedirectingToLogin)
                    return true;

                _isRedirectingToLogin = true;
                _networkClient.ClearSession();

                MessageBox.Show(
                    "Сесія завершилася або є недійсною. Увійдіть у систему знову.",
                    "Авторизація",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                LoginWindow loginWindow = new(new NetworkClient());
                loginWindow.Show();
                Close();
                return true;
            }

            return false;
        }

        private void LoadInitialCities()
        {
            try
            {
                _vm.Cities.Clear();
                foreach (string city in _networkClient.GetCities())
                {
                    _vm.Cities.Add(city);
                }

                if (_vm.Cities.Count >= 2)
                {
                    _vm.FromCity = "Львів";
                    _vm.ToCity = "Київ";
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_vm, ex, "Не вдалося завантажити список міст.");
            }
        }

        private async void SearchRoutesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_vm);

                // Примусово фіксуємо значення з активного поля (наприклад, DatePicker)
                FocusManager.SetFocusedElement(this, this);

                if (string.IsNullOrWhiteSpace(_vm.FromCity) || string.IsNullOrWhiteSpace(_vm.ToCity))
                {
                    _vm.ErrorText = "Оберіть місце відправлення та місце прибуття.";
                    return;
                }

                _vm.IsBusy = true;
                var routes = await _networkClient.SearchRoutesAsync(_vm.FromCity, _vm.ToCity, _vm.DepartureDate);

                _vm.Routes.Clear();
                foreach (var route in routes)
                {
                    _vm.Routes.Add(route);
                }

                _vm.SelectedRoute = _vm.Routes.Count > 0 ? _vm.Routes[0] : null;

                if (_vm.Routes.Count == 0)
                {
                    _vm.ErrorText = "Рейсів за обраною датою та напрямком не знайдено.";
                }
            }
            catch (Exception ex)
            {
                if (!HandleUnauthorizedIfNeeded(ex))
                {
                    ErrorHelper.HandleError(_vm, ex, "Помилка під час пошуку рейсів.");
                }
            }
            finally
            {
                _vm.IsBusy = false;
            }
        }

        private async void SelectSeatButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_vm);

                if (_vm.SelectedRoute == null)
                {
                    _vm.ErrorText = "Спочатку оберіть автобусний рейс у таблиці.";
                    return;
                }

                if (_vm.SelectedRoute.FreeSeats <= 0)
                {
                    _vm.ErrorText = "На обраному рейсі немає вільних місць.";
                    return;
                }

                _vm.IsBusy = true;
                var seats = await _networkClient.GetSeatsForRouteAsync(_vm.SelectedRoute);
                _vm.IsBusy = false;

                BookingWindow bookingWindow = new(_networkClient, _vm.SelectedRoute, seats, _currentUser)
                {
                    Owner = this
                };

                bool? booked = bookingWindow.ShowDialog();
                if (booked == true)
                {
                    _vm.StatusText = bookingWindow.BookingSummaryText;
                    await RefreshRoutesAfterBookingAsync();
                }
            }
            catch (Exception ex)
            {
                _vm.IsBusy = false;
                if (!HandleUnauthorizedIfNeeded(ex))
                {
                    ErrorHelper.HandleError(_vm, ex, "Не вдалося відкрити вікно вибору місць.");
                }
            }
        }

        private async Task RefreshRoutesAfterBookingAsync()
        {
            if (string.IsNullOrWhiteSpace(_vm.FromCity) || string.IsNullOrWhiteSpace(_vm.ToCity))
                return;

            var updated = await _networkClient.SearchRoutesAsync(_vm.FromCity, _vm.ToCity, _vm.DepartureDate);
            _vm.Routes.Clear();
            foreach (var r in updated)
            {
                _vm.Routes.Add(r);
            }
        }

        private async void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _vm.IsBusy = true;
                await _networkClient.LogoutAsync();

                LoginWindow loginWindow = new(new NetworkClient());
                loginWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_vm, ex, "Помилка під час виходу із системи.");
            }
            finally
            {
                _vm.IsBusy = false;
            }
        }
    }
}