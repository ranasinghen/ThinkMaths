using System;
using System.Windows.Input;

/// <summary>
///Generic ICommand Instance.
/// </summary>
namespace ThinkMaths.ViewModel
{
    public class DelegateCommand : ICommand
    {
        #region Private Members

        private Func<object, bool> _canExecute;
        private Action<object> _execute;

        #endregion

        #region Ctor

        public DelegateCommand(Action<object> execute, Func<object, bool> canExecute)
        {
            _canExecute = canExecute;
            _execute = execute;
        }

        public DelegateCommand(Action<object> execute) : this(execute, null)
        {

        }

        #endregion

        #region ICommand Members

        public event EventHandler CanExecuteChanged;

        /// <summary>
        /// Check whether CanExecute 
        /// </summary>
        /// <param name="parameter"></param>
        /// <returns></returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// Execute Action
        /// </summary>
        /// <param name="parameter"></param>
        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        #endregion
    }
}
