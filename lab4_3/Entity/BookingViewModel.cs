using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace lab4_3.Entity
{
    public class BookingViewModel : BindableBase
    {
        private DateTime? _departureDate = DateTime.Today;
        private string? _fromCity;
        private string? _toCity;
        private BusRouteEntity? _selectedRoute;
        private bool _isDiscountTicket;
        private decimal _ticketPrice;
        private decimal _totalPrice;
        private string _selectedSeatsText = "Не вибрано";
        private string _errorText = string.Empty;
        private string _statusText = string.Empty;
        private bool _isBusy;

        public ObservableCollection<string> Cities { get; } = new();
        public ObservableCollection<BusRouteEntity> Routes { get; } = new();
        public ObservableCollection<SeatItemEntity> Seats { get; } = new();

        public DateTime? DepartureDate
        {
            get => _departureDate;
            set => Set(ref _departureDate, value);
        }

        public string? FromCity
        {
            get => _fromCity;
            set => Set(ref _fromCity, value);
        }

        public string? ToCity
        {
            get => _toCity;
            set => Set(ref _toCity, value);
        }

        public BusRouteEntity? SelectedRoute
        {
            get => _selectedRoute;
            set
            {
                if (Set(ref _selectedRoute, value))
                    RecalculatePrices();
            }
        }

        public bool IsDiscountTicket
        {
            get => _isDiscountTicket;
            set
            {
                if (Set(ref _isDiscountTicket, value))
                    RecalculatePrices();
            }
        }

        public decimal TicketPrice
        {
            get => _ticketPrice;
            set => Set(ref _ticketPrice, value);
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            set => Set(ref _totalPrice, value);
        }

        public string SelectedSeatsText
        {
            get => _selectedSeatsText;
            set => Set(ref _selectedSeatsText, value);
        }

        public string ErrorText
        {
            get => _errorText;
            set => Set(ref _errorText, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => Set(ref _statusText, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (Set(ref _isBusy, value))
                    OnPropertyChanged(nameof(IsIdle));
            }
        }

        public bool IsIdle => !_isBusy;

        public void RecalculatePrices()
        {
            decimal baseCost = SelectedRoute?.BasePrice ?? 0m;
            // Пільговий квиток — 50% від базової вартості
            TicketPrice = IsDiscountTicket ? Math.Round(baseCost * 0.5m, 2) : baseCost;

            var chosen = Seats.Where(s => s.IsSelected && !s.IsOccupied)
                              .Select(s => s.SeatNumber)
                              .OrderBy(n => n)
                              .ToList();

            SelectedSeatsText = chosen.Count > 0 ? string.Join(", ", chosen) : "Не вибрано";
            TotalPrice = Math.Round(TicketPrice * chosen.Count, 2);
        }
    }
}