using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Services;

namespace MyMauiApp.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly FirebaseAuthService _firebaseAuthService;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _isLoading;
    private string _errorMessage = string.Empty;

    public LoginViewModel(FirebaseAuthService firebaseAuthService)
    {
        _firebaseAuthService = firebaseAuthService;
        LoginCommand = new Command(async () => await LoginAsync(), CanLogin);
        NavigateToRegisterCommand = new Command(async () => await NavigateToRegisterAsync());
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
                ((Command)LoginCommand).ChangeCanExecute();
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
                ((Command)LoginCommand).ChangeCanExecute();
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
                ((Command)LoginCommand).ChangeCanExecute();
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

    public ICommand LoginCommand { get; }
    public ICommand NavigateToRegisterCommand { get; }

    private bool CanLogin()
    {
        return !IsLoading && 
               !string.IsNullOrWhiteSpace(Email) && 
               !string.IsNullOrWhiteSpace(Password) &&
               IsValidEmail(Email);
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

    private async Task LoginAsync()
    {
        if (!CanLogin()) return;

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var result = await _firebaseAuthService.LoginAsync(Email, Password);

            if (result.Success)
            {
                // Check if user is admin (you can modify this logic based on your requirements)
                bool isAdmin = Email.ToLower().Contains("admin") || Email.ToLower().Contains("administrator");
                
                if (isAdmin)
                {
                    // Navigate to Admin Panel for admin users
                    await Shell.Current.GoToAsync("//AdminPanelPage");
                }
                else
                {
                    // Navigate to ProductsPage for regular users
                    await Shell.Current.GoToAsync("//ProductsPage");
                }
            }
            else
            {
                ErrorMessage = result.ErrorMessage ?? "Login failed";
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

    private async Task NavigateToRegisterAsync()
    {
        await Shell.Current.GoToAsync("//RegisterPage");
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}