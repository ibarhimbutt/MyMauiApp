namespace MyMauiApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Register routes for navigation
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
        Routing.RegisterRoute("ProductsPage", typeof(ProductsPage));
        Routing.RegisterRoute("AdminPanelPage", typeof(AdminPanelPage));
        Routing.RegisterRoute("AddCategoryPage", typeof(AddCategoryPage));
        Routing.RegisterRoute("ManageCategoriesPage", typeof(ManageCategoriesPage));
    }
}
