using ClassLibrary;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace Product
{
    public partial class MainPage : ContentPage
    {
        private const string SearchPreferenceKey = "ProductSearchTerm";
        private readonly ProductRepository repository;
        private bool isInitialized;
        public ObservableCollection<ProductInterface> SeenProducts { get; } = new();

        public MainPage(ProductRepository repository)
        {
            InitializeComponent();
            this.repository = repository;
            BindingContext = this;
        }

        private async void ButtonSearch(object? sender, EventArgs e)
        {
            var rnd = new Random();
            int searchTextSize = 0;
            SearchText.TextColor = Color.FromRgb(rnd.Next(0, 256), rnd.Next(0, 256), rnd.Next(0, 256));
            while (searchTextSize <= 40)
            {
                searchTextSize++;
                SearchText.FontSize = searchTextSize;
                await Task.Delay(searchTextSize + 15);
            }
            Refresh();
        }

        private async void ButtonAdder(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProductNameEntry.Text) ||
                !double.TryParse(ProductPriceEntry.Text, out var newProductCost) ||
                newProductCost < 0 ||
                ProductCategoryPicker.SelectedItem is not string categoryText ||
                !char.TryParse(categoryText, out var newProductCategory) ||
                !uint.TryParse(ProductQuantityEntry.Text, out var newProductQuantity))
            {
                await DisplayAlertAsync("Error", "Enter a name, a valid non-negative price, a category and a whole-number quantity.", "OK");
                return;
            }

            var newProduct = new Products
            {
                Name = ProductNameEntry.Text.Trim(),
                Cost = newProductCost,
                Category = newProductCategory,
                Quantity = newProductQuantity
            };
            repository.Products.Add(newProduct);
            if (!await SaveProductsAsync())
            {
                repository.Products.Remove(newProduct);
                return;
            }

            ClearAddProductForm();
            Refresh();
        }

        private void ProductSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            Preferences.Default.Set(SearchPreferenceKey, e.NewTextValue ?? string.Empty);
            Refresh();
        }

        private void Refresh()
        {
            SeenProducts.Clear();
            if (!isInitialized)
            {
                return;
            }

            foreach (var product in ClassLibrary.Browser.Search(repository.Products, ProductSearchEntry.Text))
            {
                SeenProducts.Add(product);
            }
        }

        private async void DetailButtonClicked(object? sender, EventArgs e)
        {
            if (ProductCollectionView?.SelectedItem is Products selected)
            {
                await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
                {
                    ["Product"] = selected
                });
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (!isInitialized)
            {
                try
                {
                    await repository.LoadAsync(new[]
                    {
                        new Products { Name = "Jajko", Cost = 34.23, Category = 'B', Quantity = 2 },
                        new Products { Name = "Kalosz", Cost = 1.21, Category = 'C', Quantity = 6 },
                        new Products { Name = "Dźajko", Cost = 6767.99, Category = 'D', Quantity = 7 },
                        new Products { Name = "Dzalosz", Cost = 4.67, Category = 'A', Quantity = 2 }
                    });
                    isInitialized = true;
                    ProductSearchEntry.Text = Preferences.Default.Get(SearchPreferenceKey, string.Empty);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
                {
                    await DisplayAlertAsync("Storage error", $"Products could not be loaded or saved: {ex.Message}", "OK");
                    return;
                }
            }

            Refresh();
        }

        private async Task<bool> SaveProductsAsync()
        {
            try
            {
                await repository.SaveAsync();
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                await DisplayAlertAsync("Storage error", $"Products could not be saved: {ex.Message}", "OK");
                return false;
            }
        }

        private void ButtonShowAddProductStack(object? sender, EventArgs e)
        {
            AddProductStack.IsVisible = !AddProductStack.IsVisible;
        }

        private void ClearAddProductForm()
        {
            ProductNameEntry.Text = string.Empty;
            ProductPriceEntry.Text = string.Empty;
            ProductQuantityEntry.Text = string.Empty;
            ProductCategoryPicker.SelectedItem = null;
        }
    }
}
