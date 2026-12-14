using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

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
            // treba da otvori novi prozor
            
        }
    }
}
