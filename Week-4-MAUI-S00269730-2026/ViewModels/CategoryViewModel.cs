using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Plugin.Maui.Audio;
using ProductModel2026;
using Sql_lite_EF9_Maui_sample_2026.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sql_lite_EF9_Maui_sample_2026.ViewModels
{
    [QueryProperty("CurrentCategory", "CurrentCategory")]
    public partial class CategoryViewModel : ObservableObject
    {
        public ICategory<Category> CategoryDataService { get; }
        public CategoryViewModel(ICategory<Category> categoryDataService) {
            CategoryDataService = categoryDataService;
        }

        [ObservableProperty]
        Category currentCategory = new();

        [ObservableProperty]
        ObservableCollection<Product> categoryProducts = new();

        [RelayCommand]
        public async void Tap(Product product)
        {
            await Shell.Current.GoToAsync(nameof(CategoryProductPage),
                new Dictionary<string, object> { { "CurrentProduct", product} });
        }

        public void LoadProducts()
        {
            if (CategoryProducts != null)
            {
                CategoryProducts.Clear();
                CategoryProducts = new ObservableCollection<Product>(CurrentCategory.Products);
            }
        }



    }
}
