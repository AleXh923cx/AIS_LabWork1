using System;
using ViewModel;

namespace View_WPF
{
    public class ViewManager : IViewManager
    {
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
