using ProductModel2026;
using Week5MauiLabS00269730.ViewModels;

namespace Week5MauiLabS00269730.Pages;

public partial class ListSuppliersPage : ContentPage
{
	SupplierListViewModel vm;

	public ListSuppliersPage(ISupplier<Supplier> supplierDataService)
	{
		vm = new SupplierListViewModel(supplierDataService);
		BindingContext = vm;
		InitializeComponent();
	}

	private void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Supplier? supplier = e.CurrentSelection.FirstOrDefault() as Supplier;
		if (supplier != null)
		{
			vm.ShowSupplierProducts(supplier);
		}
	}
}
