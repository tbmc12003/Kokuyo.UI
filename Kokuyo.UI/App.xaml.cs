using Kokuyo.UI.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Kokuyo.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void ConfigureViewModelLocator()
    {
        base.ConfigureViewModelLocator();
        ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();
    }
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        
    }
}

