using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace View_WPF
{
    /// <summary>
    /// 
    /// </summary>
    public interface IViewManager
    {
        void Show<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase;
        void Close<TViewModel>(TViewModel viewModel) where TViewModel : ViewModelBase;
    }
}
