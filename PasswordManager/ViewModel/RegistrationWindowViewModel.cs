using PasswordManager.Service;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    public class RegistrationWindowViewModel : INotifyPropertyChanged
    {
        private string username = "";
        private string password = "";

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
            RegisterCommand = new RelayCommand(parameter => Registration(Username, ((PasswordBox)parameter).Password));
        }

        private void Registration(string username, string password)
        {
            (bool, string?) res = RegistrationService.Register(username, password);
        }



        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
