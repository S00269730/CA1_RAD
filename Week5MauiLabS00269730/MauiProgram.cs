using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductModel2026;
using Week5MauiLabS00269730.DataLayer;
using Week5MauiLabS00269730.Pages;

namespace Week5MauiLabS00269730;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// Add Pages
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<ListSuppliersPage>();

		// Add Data Services
		builder.Services.AddDbContext<MauiProductContext>(options
			=> options.UseSqlite($"Filename={Constants.DatabasePath}"));
		builder.Services.AddSingleton<ISupplier<Supplier>, SupplierDataService>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
