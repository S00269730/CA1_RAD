using ProductModel2026;
using Sql_lite_EF9_Maui_sample_2026.ViewModels;

namespace Sql_lite_EF9_Maui_sample_2026.Pages;

public partial class CategoryPage : ContentPage
{
	public CategoryPage(ICategory<Category> categoryDataService)
	{
        BindingContext = new CategoryViewModel(categoryDataService);
		InitializeComponent();
	}

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        // runs when we come to this page and also when we come back from the product page,
        // so the list shows any changes that were saved
        if (BindingContext != null)
        {
            CategoryViewModel vm = (CategoryViewModel)this.BindingContext;
            vm.LoadProducts();
        }

        base.OnNavigatedTo(args);
    }

    private void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BindingContext != null)
        {
            var selection = e.CurrentSelection.FirstOrDefault();
            if (selection != null)
            {
                Product product = (Product)selection;
                CategoryViewModel vm = (CategoryViewModel)this.BindingContext;
                vm.Tap(product);
                // clear the selection so the same product can be picked again later
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}
