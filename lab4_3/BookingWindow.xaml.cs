using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using lab4_3.Entity;
using lab4_3.Infrastructure;
using lab4_3.Request;

namespace lab4_3
{
    public partial class BookingWindow : Window
    {
        private readonly BookingViewModel _vm = new();
        private readonly NetworkClient _networkClient;
        private readonly BusRouteEntity _route;
        private readonly string _passengerLogin;
        private readonly bool _isInitialized;

        public string BookingSummaryText { get; private set; } = string.Empty;

        public BookingWindow(NetworkClient networkClient, BusRouteEntity route, List<SeatItemEntity> seats, string passengerLogin)
        {
            InitializeComponent();
            _networkClient = networkClient;
            _route = route;
            _passengerLogin = passengerLogin;

            _vm.SelectedRoute = _route;
            foreach (var seat in seats)
            {
                _vm.Seats.Add(seat);
            }

            _vm.IsDiscountTicket = false;
            FullTicketRadioButton.IsChecked = true;
            _vm.RecalculatePrices();

            DataContext = _vm;
            _isInitialized = true;

            RouteHeaderText.Text = $"Рейс {_route.RouteNumber}: {_route.FromCity} — {_route.ToCity}";
            RouteDetailsText.Text = $"Дата: {_route.DepartureDate:dd.MM.yyyy} | Відправлення: {_route.DepartureTime} | Прибуття: {_route.ArrivalTime} | Вільних місць: {_route.FreeSeats}";
        }

        private void SeatCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized) return;

            try
            {
                ErrorHelper.ClearError(_vm);
                _vm.RecalculatePrices();
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_vm, ex, "Помилка під час вибору місця.");
            }
        }

        private void TicketType_Changed(object sender, RoutedEventArgs e)
        {
            if (!_isInitialized) return;

            try
            {
                ErrorHelper.ClearError(_vm);
                _vm.IsDiscountTicket = DiscountRadioButton.IsChecked == true;
                _vm.RecalculatePrices();
            }
            catch (Exception ex)
            {
                ErrorHelper.HandleError(_vm, ex, "Помилка під час зміни типу квитка.");
            }
        }

        private async void BookButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ErrorHelper.ClearError(_vm);

                var selectedSeatNumbers = _vm.Seats
                    .Where(s => s.IsSelected && !s.IsOccupied)
                    .Select(s => s.SeatNumber)
                    .OrderBy(n => n)
                    .ToList();

                if (selectedSeatNumbers.Count == 0)
                {
                    _vm.ErrorText = "Оберіть хоча б одне вільне місце перед бронюванням.";
                    return;
                }

                bool isDiscount = DiscountRadioButton.IsChecked == true;
                _vm.IsDiscountTicket = isDiscount;

                _vm.IsBusy = true;
                decimal totalAmount = await _networkClient.BookTicketsAsync(
                    _route,
                    selectedSeatNumbers,
                    isDiscount);

                string ticketTypeLabel = isDiscount ? "пільговий" : "повний";
                BookingSummaryText = $"Заброньовано для {_passengerLogin}: рейс {_route.RouteNumber}, місця [{string.Join(", ", selectedSeatNumbers)}], тип: {ticketTypeLabel}, сума: {totalAmount:0.00} грн.";

                MessageBox.Show(BookingSummaryText, "Бронювання підтверджено", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                if (ex is ApiException apiEx &&
                    string.Equals(apiEx.Code, "UNAUTHORIZED", StringComparison.OrdinalIgnoreCase))
                {
                    _networkClient.ClearSession();
                    MessageBox.Show(
                        "Сесія завершилася або є недійсною. Увійдіть у систему знову.",
                        "Авторизація",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    DialogResult = false;
                    Close();
                    return;
                }

                ErrorHelper.HandleError(_vm, ex, "Не вдалося оформити бронювання.");
            }
            finally
            {
                _vm.IsBusy = false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}