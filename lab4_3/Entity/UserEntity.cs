namespace lab4_3.Entity
{
    public class UserEntity : BindableBase
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private string _errorText = string.Empty;
        private bool _isBusy;

        public string Login
        {
            get => _login;
            set => Set(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => Set(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => Set(ref _confirmPassword, value);
        }

        public string FullName
        {
            get => _fullName;
            set => Set(ref _fullName, value);
        }

        public string Email
        {
            get => _email;
            set => Set(ref _email, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        public string ErrorText
        {
            get => _errorText;
            set => Set(ref _errorText, value);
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
    }
}