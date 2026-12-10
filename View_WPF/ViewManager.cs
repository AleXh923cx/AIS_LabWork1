using System;
using System.Windows;
using ViewModel;

namespace View_WPF
{
    /// <summary>
    /// Менеджер окон. Сопоставляет ViewModel с окном и управляет
    /// жизненным циклом пар ViewModel - Window.
    /// </summary>
    public class ViewManager
    {
        /// <summary>
        /// Открытые пары ViewModel - Window.
        /// </summary>
        private readonly Dictionary<ViewModelBase, ViewBase> _factories = new();

        /// <summary>
        /// Обработчик события <see cref="ViewModelManager.ViewModelCreated"/>.
        /// Создаёт окно для ViewModel, устанавливает <see cref="DataContext"/>,
        /// сохраняет пару и показывает окно (главное - через Show, диалоговое - через ShowDialog).
        /// </summary>
        /// <param name="viewModel">Модель вьюхи.</param>
        public void OnViewModelCreated(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (_factories.ContainsKey(viewModel))
                return;

            var (window, isDialog) = CreateWindow(viewModel);

            window.DataContext = viewModel;
            _factories[viewModel] = window;

            if (isDialog)
            {
                window.ShowDialog();
            }
            else
            {
                Application.Current.MainWindow = window;
                window.Show();
            }
        }

        /// <summary>
        /// Обработчик события <see cref="ViewModelManager.ViewModelClosed"/>.
        /// Находит окно по ViewModel, удаляет пару из словаря и закрывает окно.
        /// Если окна нет - обработка завершается.
        /// </summary>
        /// <param name="viewModel">Закрываемая модель представления.</param>
        public void OnViewModelClosed(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            if (!_factories.TryGetValue(viewModel, out var factory))
                return;

            _factories.Remove(viewModel);

            factory.Close();
        }

        /// <summary>
        /// Сопоставляет ViewModel с окном через pattern matching.
        /// </summary>
        /// <param name="viewModel">Модель вьюхи</param>
        /// <returns>
        /// Созданное окно и признак того, что его нужно открывать как диалог.
        /// </returns>
        private static (ViewBase window, bool isDialog) CreateWindow(ViewModelBase viewModel)
        {
            return viewModel switch
            {
                MainViewModel => (new MainWindow(), false)
            };
        }
    }
}
