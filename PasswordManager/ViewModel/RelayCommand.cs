using System;
using System.Windows.Input;

namespace PasswordManager.ViewModel
{
    class RelayCommand : ICommand
    {
        private readonly Action<object?> execute;
        private readonly Func<bool>? canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            this.execute = _ => execute();
            this.canExecute = canExecute;
        }

        public RelayCommand(Action<object?> execute, Func<bool>? canExecute = null)
        {
            this.canExecute = canExecute;
            this.execute = execute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        public void Execute(object? parameter)
        {
            execute(parameter);
        }
    }
}
