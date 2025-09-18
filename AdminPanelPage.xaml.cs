using MyMauiApp.ViewModels;

namespace MyMauiApp;

public partial class AdminPanelPage : ContentPage
{
    public AdminPanelPage(AdminPanelViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
