using System.Windows;
using ViewModel;

namespace View_WPF
{
    /// <summary>
    /// Менеджер окон. Сопоставляет ViewModel с окном и управляет их жизненным циклом.
    /// </summary>
    public class ViewManager
    {
        private readonly Dictionary<ViewModelBase, ViewBase> _windows = new();

        /// <summary>
        /// Возникает, когда пользователь закрыл окно кнопкой закрытия.
        /// </summary>
        public event Action<ViewModelBase>? ViewClosedByUser;

        /// <summary>
        /// Создаёт окно для ViewModel, связывает их и показывает окно.
        /// </summary>
        /// <param name="viewModel">Уже инициализированная модель представления.</param>
        public void OnViewModelCreated(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (_windows.ContainsKey(viewModel))
                return;

            var (window, isDialog) = CreateWindow(viewModel);
            window.DataContext = viewModel;
            _windows[viewModel] = window;
            window.Closed += (_, _) => OnWindowClosed(viewModel);

            if (isDialog)
            {
                window.Owner = Application.Current.MainWindow;
                window.ShowDialog();
            }
            else
            {
                Application.Current.MainWindow = window;
                window.Show();
            }
        }

        /// <summary>
        /// Удаляет связь из словаря и закрывает окно по запросу ViewModel.
        /// </summary>
        /// <param name="viewModel">Модель представления, которую нужно закрыть.</param>
        public void OnViewModelClosed(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (!_windows.TryGetValue(viewModel, out ViewBase? window))
                return;

            _windows.Remove(viewModel);
            window.Close();
        }

        private void OnWindowClosed(ViewModelBase viewModel)
        {
            if (_windows.Remove(viewModel))
                ViewClosedByUser?.Invoke(viewModel);
        }

        private static (ViewBase window, bool isDialog) CreateWindow(ViewModelBase viewModel)
        {
            return viewModel switch
            {
                MainViewModel => (new MainWindow(), false),
                CharacterEditViewModel => (new CharacterEditWindow(), true),
                FilterViewModel => (new FilterWindow(), true),
                _ => throw new NotSupportedException("Для этой ViewModel не зарегистрировано окно.")
            };
        }
    }
}
