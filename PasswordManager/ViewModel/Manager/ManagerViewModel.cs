using PasswordManager.View;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    internal class ManagerViewModel
    {
        public ICommand ManageCategoriesCommand { get; }

        public ManagerViewModel()
        {
            ManageCategoriesCommand = new RelayCommand(ManageCategories);
        }

        private void ManageCategories()
        {
            var window = new ManagerCategoriesWindow();
            window.InitializeComponent();
            window.ShowDialog();
        }
    }
}
