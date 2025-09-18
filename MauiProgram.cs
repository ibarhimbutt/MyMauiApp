using Microsoft.Extensions.Logging;
using MyMauiApp.ViewModels;
using MyMauiApp.Services;

namespace MyMauiApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Register pages
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<RegisterPage>();
		builder.Services.AddTransient<ProductsPage>();
		builder.Services.AddTransient<AdminPanelPage>();
		builder.Services.AddTransient<AddCategoryPage>();
		builder.Services.AddTransient<ManageCategoriesPage>();
		
		// Register services
		builder.Services.AddSingleton<FirebaseAuthService>();
		builder.Services.AddSingleton<FirebaseDatabaseService>();
		builder.Services.AddSingleton<CategoryService>();
		
		// Register ViewModels
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<RegisterViewModel>();
		builder.Services.AddTransient<ProductsViewModel>();
		builder.Services.AddTransient<AdminPanelViewModel>();
		builder.Services.AddTransient<AddCategoryViewModel>();
		builder.Services.AddTransient<ManageCategoriesViewModel>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
