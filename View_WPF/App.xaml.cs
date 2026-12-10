using BusinessLogic;
using Ninject;
using Shared;
using System.Windows;
using ViewModel;

namespace View_WPF
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IKernel? _kernel;
        private ViewModelManager? _viewModelManager;
        private ViewManager? _viewManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _kernel = new StandardKernel(new SimpleConfigModule());

            var model = _kernel.Get<IModel>();

            _viewModelManager = new ViewModelManager(model);

            _viewManager = new ViewManager();

            _viewModelManager.ViewModelCreated += _viewManager.OnViewModelCreated;
            _viewModelManager.ViewModelClosed += _viewManager.OnViewModelClosed;

            _viewModelManager.ShowMainViewModel();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _kernel?.Dispose();

            base.OnExit(e);
        }
    }
}
