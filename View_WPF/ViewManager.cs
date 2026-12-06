using System;
using ViewModel;

namespace View_WPF
{
    public class ViewManager : IViewManager
    {
        private readonly ViewModelManager _viewModelManager;

        public ViewManager(ViewModelManager viewModelManager)
        {
            _viewModelManager = viewModelManager;
        }

        public void Show<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            throw new NotImplementedException();
        }
        public void Close<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase
        {
            throw new NotImplementedException();
        }
    }
}
