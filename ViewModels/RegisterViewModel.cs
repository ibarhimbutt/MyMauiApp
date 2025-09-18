using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class RegisterViewModel : INotifyPropertyChanged
{
    private readonly FirebaseAuthService _firebaseAuthService;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private bool _isLoading;
    private string _errorMessage = string.Empty;

    public RegisterViewModel(FirebaseAuthService firebaseAuthService)
    {
        _firebaseAuthService = firebaseAuthService;
        RegisterCommand = new Command(async () => await RegisterAsync(), CanRegister);
        NavigateToLoginCommand = new Command(async () => await NavigateToLoginAsync());
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword != value)
            {
                _confirmPassword = value;
                OnPropertyChanged();
                ((Command)RegisterCommand).ChangeCanExecute();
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
                ((Command)RegisterCommand).ChangeCanExecute();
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

    public ICommand RegisterCommand { get; }
    public ICommand NavigateToLoginCommand { get; }

    private bool CanRegister()
    {
        return !IsLoading && 
               !string.IsNullOrWhiteSpace(Email) && 
               !string.IsNullOrWhiteSpace(Password) &&
               !string.IsNullOrWhiteSpace(ConfirmPassword) &&
               IsValidEmail(Email) &&
               Password.Length >= 6 &&
               Password == ConfirmPassword;
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private async Task RegisterAsync()
    {
        if (!CanRegister()) return;

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var result = await _firebaseAuthService.RegisterAsync(Email, Password);

            if (result.Success)
            {
                // Navigate to ProductsPage after successful registration
                await Shell.Current.GoToAsync("//ProductsPage");
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Registration failed";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"An error occurred: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task NavigateToLoginAsync()
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
