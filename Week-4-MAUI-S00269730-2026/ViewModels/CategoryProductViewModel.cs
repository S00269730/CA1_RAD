using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProductModel2026;

namespace Sql_lite_EF9_Maui_sample_2026.ViewModels
{
    [QueryProperty("CurrentProduct", "CurrentProduct")]
    public partial class CategoryProductViewModel : ObservableObject
    {
        public ICategory<Category> CategoryDataService { get; }
        public CategoryProductViewModel(ICategory<Category> categoryDataService)
        {
            CategoryDataService = categoryDataService;
        }

        [ObservableProperty]
        Product currentProduct = new();

        [RelayCommand]
        public async Task Save()
        {
            await CategoryDataService.UpdateCurrentProduct();
            // ".." means go back to the page before, the Category Page
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task Cancel()
        {
            await CategoryDataService.CancelProductChanges(CurrentProduct);
            await Shell.Current.GoToAsync("..");
        }
    }
}
