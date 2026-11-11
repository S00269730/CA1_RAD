using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProductModel2026;
using System.Collections.ObjectModel;

namespace Week5MauiLabS00269730.ViewModels
{
    public partial class SupplierListViewModel : ObservableObject
    {
        public ISupplier<Supplier> SupplierDataService { get; }

        public SupplierListViewModel(ISupplier<Supplier> supplierDataService)
        {
            SupplierDataService = supplierDataService;
            Suppliers = new ObservableCollection<Supplier>(Task.Run(() => SupplierDataService.GetAll()).Result);
            Categories = Task.Run(() => SupplierDataService.GetCategories()).Result;
        }

        [ObservableProperty]
        ObservableCollection<Supplier> suppliers = new();

        [ObservableProperty]
        ObservableCollection<Product> supplierProducts = new();

        [ObservableProperty]
        Supplier? selectedSupplier;

        [ObservableProperty]
        List<Category> categories = new();

        // Add Supplier panel
        [ObservableProperty]
        bool addingSupplier = false;

        [ObservableProperty]
        Supplier newSupplier = new();

        // Add Product panel
        [ObservableProperty]
        bool addingProduct = false;

        [ObservableProperty]
        Product newProduct = new();

        [ObservableProperty]
        Category? newProductCategory;

        public void ShowSupplierProducts(Supplier supplier)
        {
            SelectedSupplier = supplier;
            SupplierProducts = new ObservableCollection<Product>(supplier.Products);
        }

        [RelayCommand]
        public void AddSupplier()
        {
            // empty strings because the database columns can not be null
            NewSupplier = new Supplier { SupplierName = "", SupplierAddressLine1 = "", SupplierAddressLine2 = "", Products = new List<Product>() };
            AddingProduct = false;
            AddingSupplier = true;
        }

        [RelayCommand]
        public async Task SaveSupplier()
        {
            await SupplierDataService.Add(NewSupplier);
            Suppliers.Add(NewSupplier);
            AddingSupplier = false;
        }

        [RelayCommand]
        public void CancelAddSupplier()
        {
            AddingSupplier = false;
        }

        [RelayCommand]
        public async Task AddProduct()
        {
            if (SelectedSupplier == null)
            {
                await Shell.Current.DisplayAlert("Add New Product", "Pick a supplier from the list first", "Ok");
                return;
            }

            NewProduct = new Product
            {
                Description = "",
                dateFirstIssued = DateTime.Today,
                Suppliers = new List<Supplier> { SelectedSupplier }
            };
            NewProductCategory = null;
            AddingSupplier = false;
            AddingProduct = true;
        }

        [RelayCommand]
        public async Task SaveProduct()
        {
            if (NewProductCategory == null)
            {
                await Shell.Current.DisplayAlert("Add New Product", "Pick a category for the product", "Ok");
                return;
            }

            NewProduct.CategoryID = NewProductCategory.CategoryID;
            await SupplierDataService.AddSupplierProduct(NewProduct);

            // EF put the new product into the supplier's Products when it saved, so just reload the list
            SupplierProducts = new ObservableCollection<Product>(SelectedSupplier!.Products);
            AddingProduct = false;
        }

        [RelayCommand]
        public void CancelAddProduct()
        {
            AddingProduct = false;
        }
    }
}
