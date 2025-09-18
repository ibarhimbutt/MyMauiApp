using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class AdminPanelViewModel : INotifyPropertyChanged
{
    private readonly FirebaseAuthService _authService;

    public AdminPanelViewModel(FirebaseAuthService authService)
    {
        _authService = authService;
        
        AddCategoryCommand = new Command(async () => await AddCategoryAsync());
        ManageCategoriesCommand = new Command(async () => await ManageCategoriesAsync());
        BackToProductsCommand = new Command(async () => await BackToProductsAsync());
    }

    public ICommand AddCategoryCommand { get; }
    public ICommand ManageCategoriesCommand { get; }
    public ICommand BackToProductsCommand { get; }

    private async Task AddCategoryAsync()
    {
        await Shell.Current.GoToAsync("AddCategoryPage");
    }

    private async Task ManageCategoriesAsync()
    {
        await Shell.Current.GoToAsync("ManageCategoriesPage");
    }

    private async Task BackToProductsAsync()
    {
        await Shell.Current.GoToAsync("//ProductsPage");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
