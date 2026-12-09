using System;
using System.Collections.Generic;
using Shared;

namespace ViewModel
{
    /// <summary>
    /// Менеджер модели представления
    /// </summary>
    public class ViewModelManager
    {
        private readonly IModel _model;

        /// <summary>
        /// Возникает после создания и инициализации ViewModel.
        /// </summary>
        public event EventHandler<ViewModelBase>? ViewModelCreated;

        /// <summary>
        /// Возникает после закрытия ViewModel.
        /// </summary>
        public event EventHandler<ViewModelBase>? ViewModelClosed;

        public ViewModelManager(IModel model)
        {
            _model = model;
        }

        /// <summary>
        /// Показывает главный модель представления
        /// </summary>
        public void ShowMainViewModel()
        {
            OpenViewModel(new MainViewModel(_model));
        }

        private void OpenViewModel(ViewModelBase viewModel)
        {
            if (viewModel is null)
                throw new ArgumentNullException(nameof(viewModel));

            viewModel.OpenRequested += OnOpenRequested;
            viewModel.CloseRequested += OnCloseRequested;

            viewModel.Initialize();

            ViewModelCreated?.Invoke(this, viewModel);
        }

        private void OnOpenRequested(ViewModelBase viewModel)
        {
            OpenViewModel(viewModel);
        }

        private void OnCloseRequested(ViewModelBase viewModel)
        {
            CloseViewModel(viewModel);
        }

        public void CloseViewModel<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            if (viewModel is null)
                return;

            viewModel.OpenRequested -= OnOpenRequested;
            viewModel.CloseRequested -= OnCloseRequested;

            viewModel.Close();

            ViewModelClosed?.Invoke(this, viewModel);
        }
    }
}
