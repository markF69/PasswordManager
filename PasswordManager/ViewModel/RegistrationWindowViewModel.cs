using System.ComponentModel;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    public class RegistrationWindowViewModel : INotifyPropertyChanged
    {
        private string username = string.Empty;
        private string password = string.Empty;

        public string Username
        {
            get => username;
            set
            {
                if (username != value)
                {
                    username = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (password != value)
                {
                    password = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand RegisterCommand { get; }

        public RegistrationWindowViewModel()
        {
            RegisterCommand = new RelayCommand(() => { }); // trenutno ne radi nista. treba da prebaci nekoj funkciji koja prebacuje servisu
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}