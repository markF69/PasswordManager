using PasswordManager.Service;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private readonly RegistrationService _registrationService;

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

        public RegistrationViewModel()
        {
            _registrationService = new RegistrationService(App.GetContextFactory());
            RegisterCommand = new RelayCommand(parameter => Registration(Username, (PasswordBox)parameter));
        }

        private void Registration(string username, PasswordBox passwordBox)
        {
            var (result, message) = _registrationService.Register(username, passwordBox.Password);
            if (result == true) {
                System.Windows.MessageBox.Show("Registration successful");
                System.Windows.Window.GetWindow(passwordBox)?.Close(); 
            }
            else if (result == false)
            {
                if (message == null)
                {
                    System.Windows.MessageBox.Show("Registration failed"); // default poruka ako iz nekog razloga ne spada u moje case-ove
                }
                else
                {
                    System.Windows.MessageBox.Show(message);
                }

                Username = "";
                passwordBox.Clear();
            }
        }



        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
