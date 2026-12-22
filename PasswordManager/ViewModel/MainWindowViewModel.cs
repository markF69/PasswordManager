using System.Windows;
using System.Windows.Input;
using PasswordManager.View;

namespace PasswordManager.ViewModel
{
    public class MainWindowViewModel
    {
        public ICommand RegisterCommand { get; }
        public ICommand LoginCommand { get; }
        public MainWindowViewModel()
        {
            RegisterCommand = new RelayCommand(Register);
            LoginCommand = new RelayCommand(Login);
        }
        private void Register()
        {
            var mainWindow = Application.Current.MainWindow;
            var window = new RegistrationWindow();
            mainWindow.Hide();
            window.ShowDialog();
            mainWindow.Show();
        }
        private void Login()
        {
            var mainWindow = Application.Current.MainWindow;
            var window = new LoginWindow();
            mainWindow.Hide();

            if (window.ShowDialog() == true)
            {
                var managerWindow = new ManagerWindow();
                Application.Current.MainWindow = managerWindow;
                managerWindow.Show();
                mainWindow.Close();
            }
            else
            {
                mainWindow.Show();
            }
        }
    }
}
