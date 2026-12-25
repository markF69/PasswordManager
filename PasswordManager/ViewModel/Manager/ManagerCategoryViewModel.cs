using PasswordManager.View;
using PasswordManager.Model;
using PasswordManager.Service;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace PasswordManager.ViewModel.Manager
{
    internal class ManagerCategoryViewModel
    {
        private readonly ManagerAddService _managerAddService;

        public ObservableCollection<Category> Categories { get; } = new();
        public ICommand AddCommand { get; }

        public ManagerCategoryViewModel()
        {
            _managerAddService = new ManagerAddService(App.GetContextFactory());
            AddCommand = new RelayCommand(Add);
            LoadCategories(); // puni listu pri otvaranju fajla, inace bi bila parzna
        }

        private void LoadCategories()
        {
            var categories = _managerAddService.GetCategories();

            Categories.Clear();
            foreach (var category in categories)
            {
                Categories.Add(category);
            }
        }

        private void Add()
        {
            var window = new ManagerCategoryAddWindow();
            window.InitializeComponent();
            if (window.ShowDialog() == true)
            {
                LoadCategories();
            }
        }
    }
}
