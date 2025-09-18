using MyMauiApp.ViewModels;

namespace MyMauiApp;

public partial class CategoryFormPage : ContentPage
{
    public CategoryFormPage(CategoryFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
