using PasswordManager.Service;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    internal class LoginViewModel : INotifyPropertyChanged
    {
        private readonly LoginService _loginService;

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

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _loginService = new LoginService(App.GetContextFactory());
            LoginCommand = new RelayCommand(parameter => Login(Username, (PasswordBox)parameter));
        }

        private void Login(string username, PasswordBox passwordBox)
        {
            var (result, message) = _loginService.Login(username, passwordBox.Password);
            MessageBox.Show(message);

            if (result == false)
            {
                Username = "";
                passwordBox.Clear();
            }
            else
            {
                Window.GetWindow(passwordBox).DialogResult = true;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
