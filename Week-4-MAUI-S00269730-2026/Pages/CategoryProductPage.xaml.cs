using ProductModel2026;
using Sql_lite_EF9_Maui_sample_2026.ViewModels;

namespace Sql_lite_EF9_Maui_sample_2026.Pages;

public partial class CategoryProductPage : ContentPage
{
	public CategoryProductPage(ICategory<Category> categoryDataService)
	{
		BindingContext = new CategoryProductViewModel(categoryDataService);
		InitializeComponent();
	}
}
