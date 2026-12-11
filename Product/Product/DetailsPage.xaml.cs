using ClassLibrary;
using System.Text.Json;

namespace Product;

public partial class DetailsPage : ContentPage, IQueryAttributable
{
    private readonly ProductRepository repository;
    private Products? product;

    public DetailsPage(ProductRepository repository)
    {
        InitializeComponent();
        this.repository = repository;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Product", out var productValue) && productValue is Products selectedProduct)
        {
            product = selectedProduct;
            BindingContext = product;
            descriptionLabel.Text = product.Description();
            ProductNameEntry.Text = product.Name;
            ProductPriceEntry.Text = product.Cost.ToString("0.##");
            ProductQuantityEntry.Text = product.Quantity.ToString();
            ProductCategoryPicker.SelectedItem = product.Category.ToString();
        }
    }

    private async void ButtonChanger(object? sender, EventArgs e)
    {
        if (product is null)
        {
            await DisplayAlertAsync("Error", "The product could not be loaded.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ProductNameEntry.Text) ||
            !double.TryParse(ProductPriceEntry.Text, out var cost) ||
            cost < 0 ||
            ProductCategoryPicker.SelectedItem is not string categoryText ||
            !char.TryParse(categoryText, out var category) ||
            !uint.TryParse(ProductQuantityEntry.Text, out var quantity))
        {
            await DisplayAlertAsync("Error", "Enter a name, a valid non-negative price, a category and a whole-number quantity.", "OK");
            return;
        }

        var previousName = product.Name;
        var previousCost = product.Cost;
        var previousCategory = product.Category;
        var previousQuantity = product.Quantity;
        product.Name = ProductNameEntry.Text.Trim();
        product.Cost = cost;
        product.Category = category;
        product.Quantity = quantity;

        if (!await SaveProductsAsync())
        {
            product.Name = previousName;
            product.Cost = previousCost;
            product.Category = previousCategory;
            product.Quantity = previousQuantity;
            return;
        }

        descriptionLabel.Text = product.Description();
        await DisplayAlertAsync("Success", "Product details updated successfully.", "OK");
    }

    private async void ButtonRemover(object? sender, EventArgs e)
    {
        if (product is null)
        {
            await DisplayAlertAsync("Error", "The product could not be removed.", "OK");
            return;
        }

        var confirmed = await DisplayAlertAsync("Remove product", "Remove this product?", "Remove", "Cancel");
        if (!confirmed)
        {
            return;
        }

        var index = repository.Products.IndexOf(product);
        if (index < 0)
        {
            await DisplayAlertAsync("Error", "The product could not be found in the saved list.", "OK");
            return;
        }

        repository.Products.RemoveAt(index);
        if (!await SaveProductsAsync())
        {
            repository.Products.Insert(index, product);
            return;
        }

        await DisplayAlertAsync("Success", "Product removed successfully.", "OK");
        await Shell.Current.GoToAsync("..");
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

    private async void BackButtonClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
