namespace lab4_3.Entity
{
    public class SeatItemEntity : BindableBase
    {
        private int _seatNumber;
        private bool _isOccupied;
        private bool _isSelected;

        public int SeatNumber
        {
            get => _seatNumber;
            set => Set(ref _seatNumber, value);
        }

        public bool IsOccupied
        {
            get => _isOccupied;
            set
            {
                if (Set(ref _isOccupied, value))
                    OnPropertyChanged(nameof(IsAvailable));
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set => Set(ref _isSelected, value);
        }

        public bool IsAvailable => !_isOccupied;
    }
}