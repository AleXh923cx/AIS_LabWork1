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

        public ViewModelManager(IModel model)
        {
            _model = model;
        }

        public void ShowMainViewModel()
        {
            var mainViewModel = new MainViewModel(_model);
        }

        public void CloseViewModel<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            
        }
    }
}
