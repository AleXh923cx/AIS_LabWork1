using System;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// Команда без параметра. Сигнатуры CanExecute/Execute(object) заданы
    /// интерфейсом System.Windows.Input.ICommand; параметр не используется
    /// и ни во что не приводится.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        /// <summary>
        /// Создаёт команду с действием и необязательной проверкой доступности.
        /// </summary>
        /// <param name="execute">Действие, которое выполняет команда.</param>
        /// <param name="canExecute">Проверка, можно ли выполнить команду.</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Возникает, когда доступность команды могла измениться.
        /// </summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Проверяет, разрешено ли выполнение команды.
        /// </summary>
        bool ICommand.CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        /// <summary>
        /// Выполняет действие команды.
        /// </summary>
        void ICommand.Execute(object? parameter) => _execute();

        /// <summary>
        /// Сообщает представлению, что доступность команды нужно проверить снова.
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}