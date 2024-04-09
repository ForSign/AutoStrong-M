using System;
using System.Windows.Input;

namespace Client.Command
{
    internal class RelayCommand : ICommand
    {
        public event EventHandler CanExecuteChanged = null!;

        private Action<object> _Execute { get; set; }
        private Predicate<object> _CanExecute { get; set; }

        public RelayCommand(Action<object> execute) : this(execute, null) { }
        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _Execute = execute;
            _CanExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (_CanExecute != null)
                return _CanExecute(parameter);

            return true;
        }

        public void Execute(object parameter)
        {
            _Execute(parameter);
        }
    }
}
