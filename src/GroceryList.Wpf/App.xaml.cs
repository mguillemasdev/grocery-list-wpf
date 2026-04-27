using System.Windows;
using GroceryList.Application.Services;
using GroceryList.Infrastructure.Persistence;
using GroceryList.Wpf.ViewModels;
using GroceryList.Wpf.Views;
using Path = System.IO.Path;

namespace GroceryList.Wpf;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var appDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GroceryList");
        var storageFile = Path.Combine(appDataFolder, "grocery-items.json");

        var repository = new JsonGroceryRepository(storageFile);
        var service = new GroceryService(repository);
        var mainViewModel = new MainViewModel(service);

        var window = new MainWindow(mainViewModel);
        window.Show();
    }
}
