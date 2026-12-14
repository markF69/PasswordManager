using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using PasswordManager.View;

namespace PasswordManager.ViewModel
{
    class MainWindowViewModel
    {
        public ICommand RegistracijaCommand { get; }
        public MainWindowViewModel()
        {
            RegistracijaCommand = new RelayCommand(Registracija);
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
