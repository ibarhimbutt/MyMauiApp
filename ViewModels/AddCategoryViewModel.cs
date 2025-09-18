using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class AddCategoryViewModel : INotifyPropertyChanged
{
    private readonly CategoryService _categoryService;
    private string _categoryName = string.Empty;
    private string _categoryDescription = string.Empty;
    private string _selectedImageBase64 = string.Empty;
    private ImageSource? _selectedImageSource;
    private bool _hasImage;
    private bool _isLoading;
    private string _errorMessage = string.Empty;
    private bool _hasError;

    public AddCategoryViewModel(CategoryService categoryService)
    {
        _categoryService = categoryService;
        
        SelectImageCommand = new Command(async () => await SelectImageAsync());
        RemoveImageCommand = new Command(RemoveImage);
        SaveCategoryCommand = new Command(async () => await SaveCategoryAsync(), () => !IsLoading);
        CancelCommand = new Command(async () => await CancelAsync());
    }

    public string CategoryName
    {
        get => _categoryName;
        set
        {
            if (_categoryName != value)
            {
                _categoryName = value;
                OnPropertyChanged();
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
            }
        }
    }

    public ImageSource? SelectedImageSource
    {
        get => _selectedImageSource;
        set
        {
            if (_selectedImageSource != value)
            {
                _selectedImageSource = value;
                OnPropertyChanged();
            }
        }
    }

    public bool HasImage
    {
        get => _hasImage;
        set
        {
            if (_hasImage != value)
            {
                _hasImage = value;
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
                OnPropertyChanged(nameof(IsNotLoading));
                ((Command)SaveCategoryCommand).ChangeCanExecute();
            }
        }
    }

    public bool IsNotLoading => !IsLoading;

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

    public ICommand SelectImageCommand { get; }
    public ICommand RemoveImageCommand { get; }
    public ICommand SaveCategoryCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task SelectImageAsync()
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select Category Image",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                _selectedImageBase64 = await _categoryService.ConvertImageToBase64Async(result);
                SelectedImageSource = ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(_selectedImageBase64)));
                HasImage = true;
                ClearError();
            }
        }
        catch (Exception ex)
        {
            ShowError($"Error selecting image: {ex.Message}");
        }
    }

    private void RemoveImage()
    {
        _selectedImageBase64 = string.Empty;
        SelectedImageSource = null;
        HasImage = false;
        ClearError();
    }

    private async Task SaveCategoryAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                ShowError("Please enter a category name");
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryDescription))
            {
                ShowError("Please enter a category description");
                return;
            }

            IsLoading = true;
            ClearError();

            var category = new Category
            {
                Name = CategoryName.Trim(),
                Description = CategoryDescription.Trim(),
                ImageBase64 = _selectedImageBase64,
                IsActive = true
            };

            await _categoryService.CreateCategoryAsync(category);

            await Application.Current.MainPage.DisplayAlert("Success", "Category added successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ShowError($"Error saving category: {ex.Message}");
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
            "Are you sure you want to cancel? Any unsaved changes will be lost.", 
            "Yes", 
            "No");

        if (confirm)
        {
            await Shell.Current.GoToAsync("..");
        }
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }

    private void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
