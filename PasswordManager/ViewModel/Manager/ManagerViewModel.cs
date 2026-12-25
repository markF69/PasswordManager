using PasswordManager.View;
using System.Windows.Input;
using PasswordManager.Model;
using PasswordManager.Service;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PasswordManager.ViewModel
{
    internal class ManagerViewModel : INotifyPropertyChanged
    {
        private readonly ManagerAddService _managerAddService;

        private int selectedCategoryIndex;

        public int SelectedCategoryIndex
        {
            get => selectedCategoryIndex;
            set
            {
                if (selectedCategoryIndex != value)
                {
                    selectedCategoryIndex = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<Category> CategoryCB { get; } = new();
        public ICommand ManageCategoriesCommand { get; }

        public ManagerViewModel()
        {
            _managerAddService = new ManagerAddService(App.GetContextFactory());
            ManageCategoriesCommand = new RelayCommand(ManageCategories);
            LoadCategories();
        }

        private void LoadCategories()
        {
            var categories = _managerAddService.GetCategories();

            CategoryCB.Clear();
            foreach (var category in categories)
            {
                CategoryCB.Add(category);
            }
        }

        private void ManageCategories()
        {
            var window = new ManagerCategoryWindow();
            window.InitializeComponent();
            window.ShowDialog();
            // nakon sto se izadje iz add window
            LoadCategories();
            SelectedCategoryIndex = 0;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
