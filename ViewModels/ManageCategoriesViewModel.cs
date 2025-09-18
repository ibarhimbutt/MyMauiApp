using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class ManageCategoriesViewModel : INotifyPropertyChanged
{
    private readonly CategoryService _categoryService;
    private ObservableCollection<Category> _categories = new();
    private bool _isLoading;
    private bool _isRefreshing;
    private string _errorMessage = string.Empty;
    private bool _hasError;
    private bool _isEmpty;

    public ManageCategoriesViewModel(CategoryService categoryService)
    {
        _categoryService = categoryService;
        
        RefreshCommand = new Command(async () => await LoadCategoriesAsync());
        AddCategoryCommand = new Command(async () => await AddCategoryAsync());
        EditCategoryCommand = new Command<Category>(async (category) => await EditCategoryAsync(category));
        DeleteCategoryCommand = new Command<Category>(async (category) => await DeleteCategoryAsync(category));
        
        // Load categories when page loads
        _ = Task.Run(async () => await LoadCategoriesAsync());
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

    public ICommand RefreshCommand { get; }
    public ICommand AddCategoryCommand { get; }
    public ICommand EditCategoryCommand { get; }
    public ICommand DeleteCategoryCommand { get; }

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

    private async Task AddCategoryAsync()
    {
        await Shell.Current.GoToAsync("AddCategoryPage");
    }

    private async Task EditCategoryAsync(Category category)
    {
        try
        {
            var newName = await Application.Current.MainPage.DisplayPromptAsync(
                "Edit Category", 
                "Enter new category name:", 
                "Update", 
                "Cancel", 
                category.Name);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            var newDescription = await Application.Current.MainPage.DisplayPromptAsync(
                "Edit Category", 
                "Enter new category description:", 
                "Update", 
                "Cancel", 
                category.Description);

            if (string.IsNullOrWhiteSpace(newDescription))
                return;

            category.Name = newName;
            category.Description = newDescription;
            category.UpdatedAt = DateTime.UtcNow;

            var success = await _categoryService.UpdateCategoryAsync(category);
            
            if (success)
            {
                await LoadCategoriesAsync();
                await Application.Current.MainPage.DisplayAlert("Success", "Category updated successfully!", "OK");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to update category", "OK");
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Failed to update category: {ex.Message}", "OK");
        }
    }

    private async Task DeleteCategoryAsync(Category category)
    {
        try
        {
            var confirm = await Application.Current.MainPage.DisplayAlert(
                "Delete Category", 
                $"Are you sure you want to delete '{category.Name}'?", 
                "Delete", 
                "Cancel");

            if (!confirm)
                return;

            var success = await _categoryService.HardDeleteCategoryAsync(category.Id);
            
            if (success)
            {
                await LoadCategoriesAsync();
                await Application.Current.MainPage.DisplayAlert("Success", "Category deleted successfully!", "OK");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to delete category", "OK");
            }
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Failed to delete category: {ex.Message}", "OK");
        }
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
