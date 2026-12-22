using System.ComponentModel;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    internal class ManagerAddPasswordViewModel : INotifyPropertyChanged
    {
        private string entryName = "";
        private string url = "";
        private string username = "";
        private string password = "";
        private string category = "";
        private string note = "";

        public string EntryName
        {
            get => entryName;
            set
            {
                if (entryName != value)
                {
                    entryName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string URL
        {
            get => url;
            set
            {
                if (url != value)
                {
                    url = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public string Category
        {
            get => category;
            set
            {
                if (category != value)
                {
                    category = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Note
        {
            get => note;
            set
            {
                if (note != value)
                {
                    note = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand GenerateCommand { get; }

        public ManagerAddPasswordViewModel()
        {
            SaveCommand = new RelayCommand(Save);
            GenerateCommand = new RelayCommand(Generate);
        }

        private void Save()
        {
            // cuva pass u bazu
        }

        private void Generate()
        {
            // generise random pass koji zadovoljava neke standarde koje cu kasnije da vidim
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
