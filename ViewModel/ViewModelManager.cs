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
        private readonly IViewManager _viewManager;
        private readonly IModel _model;

        public ViewModelManager(IViewManager viewManager, IModel model)
        {
            _viewManager = viewManager;
            _model = model;
        }

        public void ShowMainViewModel()
        {
            var mainViewModel = new MainViewModel(_model);
            _viewManager?.Show(mainViewModel);
        }

        public void CloseViewModel<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            _viewManager?.Close(viewModel);
        }
    }
}
