using Sql_lite_EF9_Maui_sample_2026.Pages;

namespace Week_4_MAUI_S00269730_2026;

public partial class AppShell : Shell
{
	public AppShell()
	{
		Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
		Routing.RegisterRoute(nameof(CategoriesListPage), typeof(CategoriesListPage));
		Routing.RegisterRoute(nameof(CategoryPage), typeof(CategoryPage));
		Routing.RegisterRoute(nameof(CategoryProductPage), typeof(CategoryProductPage));
		InitializeComponent();
	}
}
