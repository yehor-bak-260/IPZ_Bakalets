using System;

namespace lab4_3.Entity
{
    public class BusRouteEntity : BindableBase
    {
        private int _routeId;
        private string _routeNumber = string.Empty;
        private string _fromCity = string.Empty;
        private string _toCity = string.Empty;
        private DateTime _departureDate;
        private string _departureTime = string.Empty;
        private string _arrivalTime = string.Empty;
        private decimal _basePrice;
        private int _totalSeats;
        private int _freeSeats;

        public int RouteId
        {
            get => _routeId;
            set => Set(ref _routeId, value);
        }

        public string RouteNumber
        {
            get => _routeNumber;
            set => Set(ref _routeNumber, value);
        }

        public string FromCity
        {
            get => _fromCity;
            set => Set(ref _fromCity, value);
        }

        public string ToCity
        {
            get => _toCity;
            set => Set(ref _toCity, value);
        }

        public DateTime DepartureDate
        {
            get => _departureDate;
            set => Set(ref _departureDate, value);
        }

        public string DepartureTime
        {
            get => _departureTime;
            set => Set(ref _departureTime, value);
        }

        public string ArrivalTime
        {
            get => _arrivalTime;
            set => Set(ref _arrivalTime, value);
        }

        public decimal BasePrice
        {
            get => _basePrice;
            set => Set(ref _basePrice, value);
        }

        public int TotalSeats
        {
            get => _totalSeats;
            set => Set(ref _totalSeats, value);
        }

        public int FreeSeats
        {
            get => _freeSeats;
            set => Set(ref _freeSeats, value);
        }
    }
}