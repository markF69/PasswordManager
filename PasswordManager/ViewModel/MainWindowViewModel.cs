using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using PasswordManager.View;

namespace PasswordManager.ViewModel
{
    public class MainWindowViewModel
    {
        public ICommand RegisterCommand { get; }
        public MainWindowViewModel()
        {
            RegisterCommand = new RelayCommand(Registracija);
        }
        private void Registracija()
        {
            var window = new RegistrationWindow
            {
                DataContext = new RegistrationWindowViewModel()
            };
            window.ShowDialog();
        }
    }
}
