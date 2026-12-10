using System;
using System.Collections.Generic;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Менеджер модели вьюхи.
    /// Хранит <see cref="IModel"/>, создаёт ViewModel, подписывается на её запросы
    /// открытия/закрытия, вызывает инициализацию и оповещает подписчиков
    /// (<see cref="ViewModelCreated"/> / <see cref="ViewModelClosed"/>).
    /// </summary>
    public class ViewModelManager
    {
        private readonly IModel _model;

        /// <summary>
        /// Возникает после создания и инициализации ViewModel.
        /// </summary>
        public event Action<ViewModelBase>? ViewModelCreated;

        /// <summary>
        /// Возникает после закрытия ViewModel.
        /// </summary>
        public event Action<ViewModelBase>? ViewModelClosed;

        /// <summary>
        /// Создаёт менеджер, работающий с указанной моделью.
        /// </summary>
        /// <param name="model">Модель предметной области.</param>
        public ViewModelManager(IModel model)
        {
            _model = model;
        }

        /// <summary>
        /// Создаёт и открывает главную модель вьюхи.
        /// </summary>
        public void ShowMainViewModel()
        {
            OpenViewModel(new MainViewModel(_model));
        }

        /// <summary>
        /// Открывает указанную ViewModel: подписывается на её запросы,
        /// инициализирует его и только после
        /// этого поднимает <see cref="ViewModelCreated"/>.
        /// </summary>
        /// <param name="viewModel">Открываемая модель вьюхи.</param>
        private void OpenViewModel(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            viewModel.OpenRequested += OnOpenRequested;
            viewModel.CloseRequested += OnCloseRequested;

            viewModel.Initialize();

            ViewModelCreated?.Invoke(viewModel);
        }

        /// <summary>
        /// Обработчик запроса на открытие другой ViewModel.
        /// </summary>
        /// <param name="viewModel">Запрошенная модель вьюхи.</param>
        private void OnOpenRequested(ViewModelBase viewModel)
        {
            OpenViewModel(viewModel);
        }

        /// <summary>
        /// Обработчик запроса на закрытие ViewModel.
        /// </summary>
        /// <param name="viewModel">Закрываемая модель вьюхи</param>
        private void OnCloseRequested(ViewModelBase viewModel)
        {
            CloseViewModel(viewModel);
        }

        /// <summary>
        /// Закрывает ViewModel: отписывается от её запросов, вызывает
        /// <see cref="ViewModelBase.Close"/> для освобождения ресурсов
        /// и поднимает <see cref="ViewModelClosed"/>.
        /// </summary>
        /// <typeparam name="TViewModel">Тип модели вьюхи.</typeparam>
        /// <param name="viewModel">Закрываемая модель вьюхи.</param>
        public void CloseViewModel<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            if (viewModel is null)
                return;

            viewModel.OpenRequested -= OnOpenRequested;
            viewModel.CloseRequested -= OnCloseRequested;

            viewModel.Close();

            ViewModelClosed?.Invoke(viewModel);
        }
    }
}
