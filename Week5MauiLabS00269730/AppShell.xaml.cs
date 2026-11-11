using Week5MauiLabS00269730.Pages;

namespace Week5MauiLabS00269730;

public partial class AppShell : Shell
{
	public AppShell()
	{
		Routing.RegisterRoute(nameof(ListSuppliersPage), typeof(ListSuppliersPage));
		InitializeComponent();
	}
}
