using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class CategoryFormViewModel : INotifyPropertyChanged
{
    private readonly FirebaseDatabaseService _databaseService;
    private Category? _category;
    private string _categoryName = string.Empty;
    private string _categoryDescription = string.Empty;
    private string _imageUrl = string.Empty;
    private bool _isActive = true;
    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private bool _hasError;
    private bool _isEditMode;

    public CategoryFormViewModel(FirebaseDatabaseService databaseService, Category? category = null)
    {
        _databaseService = databaseService;
        _category = category;
        _isEditMode = category != null;

        if (_isEditMode && _category != null)
        {
            _categoryName = _category.Name;
            _categoryDescription = _category.Description;
            _imageUrl = _category.ImageUrl;
            _isActive = _category.IsActive;
        }

        SaveCommand = new Command(async () => await SaveAsync(), CanSave);
        CancelCommand = new Command(async () => await CancelAsync());
    }

    public string PageTitle => _isEditMode ? "Edit Category" : "Add Category";
    public string PageSubtitle => _isEditMode ? "Update category information" : "Create a new category";
    public string SaveButtonText => _isEditMode ? "Update" : "Save";

    public string CategoryName
    {
        get => _categoryName;
        set
        {
            if (_categoryName != value)
            {
                _categoryName = value;
                OnPropertyChanged();
                ((Command)SaveCommand).ChangeCanExecute();
            }
        }
    }

    public string CategoryDescription
    {
        get => _categoryDescription;
        set
        {
            if (_categoryDescription != value)
            {
                _categoryDescription = value;
                OnPropertyChanged();
                ((Command)SaveCommand).ChangeCanExecute();
            }
        }
    }

    public string ImageUrl
    {
        get => _imageUrl;
        set
        {
            if (_imageUrl != value)
            {
                _imageUrl = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive != value)
            {
                _isActive = value;
                OnPropertyChanged();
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
                ((Command)SaveCommand).ChangeCanExecute();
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

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    private bool CanSave()
    {
        return !IsLoading && 
               !string.IsNullOrWhiteSpace(CategoryName) && 
               !string.IsNullOrWhiteSpace(CategoryDescription);
    }

    private async Task SaveAsync()
    {
        if (!CanSave()) return;

        IsLoading = true;
        HasError = false;
        ErrorMessage = string.Empty;

        try
        {
            if (_isEditMode && _category != null)
            {
                // Update existing category
                _category.Name = CategoryName.Trim();
                _category.Description = CategoryDescription.Trim();
                _category.ImageUrl = ImageUrl.Trim();
                _category.IsActive = IsActive;
                _category.UpdatedAt = DateTime.UtcNow;

                var success = await _databaseService.UpdateCategoryAsync(_category);
                
                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", "Category updated successfully!", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    ErrorMessage = "Failed to update category";
                    HasError = true;
                }
            }
            else
            {
                // Create new category
                var category = new Category
                {
                    Name = CategoryName.Trim(),
                    Description = CategoryDescription.Trim(),
                    ImageUrl = ImageUrl.Trim(),
                    IsActive = IsActive
                };

                await _databaseService.CreateCategoryAsync(category);
                await Application.Current.MainPage.DisplayAlert("Success", "Category created successfully!", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
            HasError = true;
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task CancelAsync()
    {
        var confirm = await Application.Current.MainPage.DisplayAlert(
            "Cancel", 
            "Are you sure you want to cancel? Your changes will be lost.", 
            "Yes", 
            "No");

        if (confirm)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
