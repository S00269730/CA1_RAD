using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;
using ProductModel2026;
using Sql_lite_EF9_Maui_sample_2026;
using Sql_lite_EF9_Maui_sample_2026.DataLayer;
using Sql_lite_EF9_Maui_sample_2026.Pages;

namespace Week_4_MAUI_S00269730_2026;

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
			}).UseMauiCommunityToolkit()
			.UseMauiCommunityToolkitMediaElement();

		// Add Pages
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<CategoriesListPage>();
		builder.Services.AddTransient<CategoryPage>();
		builder.Services.AddTransient<CategoryProductPage>();

		// Add Data Services
		builder.Services.AddSingleton(AudioManager.Current);
		builder.Services.AddDbContext<MauiProductContext>(options
			=> options.UseSqlite($"Filename={Constants.DatabasePath}"));
		builder.Services.AddSingleton<ICategory<Category>, CategoryDataService>();
		builder.Services.AddSingleton<IProduct<Product>, ProductDataService>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
