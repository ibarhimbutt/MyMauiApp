using MyMauiApp.ViewModels;

namespace MyMauiApp;

public partial class AddCategoryPage : ContentPage
{
    public AddCategoryPage(AddCategoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
