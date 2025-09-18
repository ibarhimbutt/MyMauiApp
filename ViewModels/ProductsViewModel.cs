using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class ProductsViewModel : INotifyPropertyChanged
{
    private readonly CategoryService _categoryService;
    private ObservableCollection<Product> _products = new();
    private ObservableCollection<Category> _categories = new();
    private bool _isLoading;
    private bool _isRefreshing;
    private string _errorMessage = string.Empty;
    private bool _hasError;
    private bool _isEmpty;

    public ProductsViewModel(CategoryService categoryService)
    {
        _categoryService = categoryService;
        
        Products = new ObservableCollection<Product>();
        Categories = new ObservableCollection<Category>();
        
        LogoutCommand = new Command(async () => await LogoutAsync());
        NavigateToAdminCommand = new Command(async () => await NavigateToAdminAsync());
        RefreshCommand = new Command(async () => await LoadCategoriesAsync());
        
        _ = Task.Run(async () => await LoadCategoriesAsync());
    }

    public ObservableCollection<Product> Products
    {
        get => _products;
        set
        {
            if (_products != value)
            {
                _products = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<Category> Categories
    {
        get => _categories;
        set
        {
            if (_categories != value)
            {
                _categories = value;
                OnPropertyChanged();
                UpdateEmptyState();
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading != value)
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set
        {
            if (_isRefreshing != value)
            {
                _isRefreshing = value;
                OnPropertyChanged();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasError
    {
        get => _hasError;
        set
        {
            if (_hasError != value)
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsEmpty
    {
        get => _isEmpty;
        set
        {
            if (_isEmpty != value)
            {
                _isEmpty = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand LogoutCommand { get; }
    public ICommand NavigateToAdminCommand { get; }
    public ICommand RefreshCommand { get; }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            var categories = await _categoryService.GetCategoriesAsync();
            
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Categories.Clear();
                foreach (var category in categories)
                {
                    Categories.Add(category);
                }
            });
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                ErrorMessage = $"Error loading categories: {ex.Message}";
                HasError = true;
            });
        }
        finally
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                IsLoading = false;
                IsRefreshing = false;
            });
        }
    }


    private async Task NavigateToAdminAsync()
    {
        await Shell.Current.GoToAsync("//AdminPanelPage");
    }

    private async Task LogoutAsync()
    {
        // Navigate back to login page
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private void UpdateEmptyState()
    {
        IsEmpty = Categories.Count == 0 && !IsLoading;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

