using PasswordManager.Service;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace PasswordManager.ViewModel.Manager
{
    internal class ManagerCategoryAddViewModel : INotifyPropertyChanged
    {
        private string name = "";

        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ContinueCommand { get; }

        public ManagerCategoryAddViewModel()
        {
            ContinueCommand = new RelayCommand(parameter => AddCategory(Name, (Window)parameter!));
        }

        private void AddCategory(string name, Window window)
        {
            var (result, message) = ManagerAddService.AddCategory(name);
            MessageBox.Show(message);

            if (result == true)
            {
                window.DialogResult = true; // vraca prozoru koji radi refresh
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
