using MyMauiApp.ViewModels;

namespace MyMauiApp;

public partial class ManageCategoriesPage : ContentPage
{
    public ManageCategoriesPage(ManageCategoriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
