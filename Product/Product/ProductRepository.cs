using System.Text.Json;
using ClassLibrary;

namespace Product;

public sealed class ProductRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string filePath = Path.Combine(FileSystem.AppDataDirectory, "products.json");

    public List<Products> Products { get; private set; } = new();

    public async Task LoadAsync(IEnumerable<Products> initialProducts)
    {
        if (File.Exists(filePath))
        {
            var json = await File.ReadAllTextAsync(filePath);
            Products = JsonSerializer.Deserialize<List<Products>>(json, JsonOptions)
                ?? throw new JsonException("The saved products file does not contain a product list.");
            return;
        }

        Products = initialProducts.ToList();
        await SaveAsync();
    }

    public async Task SaveAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        var temporaryPath = filePath + ".tmp";
        var json = JsonSerializer.Serialize(Products, JsonOptions);
        await File.WriteAllTextAsync(temporaryPath, json);
        File.Move(temporaryPath, filePath, true);
    }
}
