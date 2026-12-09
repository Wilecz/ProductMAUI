using System.Text;
using ClassLibrary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProductWPF
{
    public partial class MainWindow : Window
    {
        public double WarehouseValue { get; }
        List<Products> products;
        public MainWindow()
        {
            InitializeComponent();
            products = new List<Products>
            {
                new Parts { Name = "Part", Cost = 10.99, Category = 'A', Quantity = 100, Producer = "Producer A"},
                new Service { Name = "Service", Cost = 49.99, Category = 'B', Quantity = 50},
                new Accessory { Name = "Accessory", Cost = 5.99, Category = 'C', Quantity = 200, Color = "#FF0000"}
            };
            LoadProducts();
        }
        private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }
        private void ChangeProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                products[ProductListBox.SelectedIndex].Name = NameTextBox.Text;
                products[ProductListBox.SelectedIndex].Cost = double.Parse(CostTextBox.Text);
                products[ProductListBox.SelectedIndex].Category = char.Parse(CategoryTextBox.Text);
                products[ProductListBox.SelectedIndex].Quantity = uint.Parse(QuantityTextBox.Text);
            }
            catch
            {
                MessageBox.Show("Invalid input. Please check the values and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            LoadProducts();
        }
        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TypeComboBox.SelectedItem is not ComboBoxItem selectedType)
                {
                    MessageBox.Show("Select a product type.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string type = selectedType.Content.ToString();

                if (type == "Product")
                {
                    products.Add(new Products
                    {
                        Name = NameAddTextBox.Text,
                        Cost = double.Parse(CostAddTextBox.Text),
                        Category = char.Parse(CategoryAddTextBox.Text),
                        Quantity = uint.Parse(QuantityAddTextBox.Text)
                    });
                }
                else if (type == "Parts")
                {
                    products.Add(new Parts
                    {
                        Name = NameAddTextBox.Text,
                        Cost = double.Parse(CostAddTextBox.Text),
                        Category = char.Parse(CategoryAddTextBox.Text),
                        Quantity = uint.Parse(QuantityAddTextBox.Text),
                        Producer = ProducerAddTextBox.Text
                    });
                }
                else if (type == "Service")
                {
                    products.Add(new Service
                    {
                        Name = NameAddTextBox.Text,
                        Cost = double.Parse(CostAddTextBox.Text),
                        Category = char.Parse(CategoryAddTextBox.Text),
                        Quantity = uint.Parse(QuantityAddTextBox.Text)
                    });
                }
                else if (type == "Accessory")
                {
                    products.Add(new Accessory
                    {
                        Name = NameAddTextBox.Text,
                        Cost = double.Parse(CostAddTextBox.Text),
                        Category = char.Parse(CategoryAddTextBox.Text),
                        Quantity = uint.Parse(QuantityAddTextBox.Text),
                        Color = ColorAddTextBox.Text
                    });
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input. Please check the values and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            NameAddTextBox.Text = "";
            CostAddTextBox.Text = "";
            CategoryAddTextBox.Text = "";
            QuantityAddTextBox.Text = "";
            ProducerAddTextBox.Text = "";
            ColorAddTextBox.Text = "";
            LoadProducts();
        }
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedIndex >= 0 && ProductListBox.SelectedIndex < products.Count)
            {
                products.RemoveAt(ProductListBox.SelectedIndex);
                LoadProducts();
            }
            else
            {
                MessageBox.Show("Select a product to delete.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void TypeComboBoxChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TypeComboBox.SelectedItem is not ComboBoxItem selectedType)
            {
                return;
            }

            string type = selectedType.Content?.ToString() ?? string.Empty;
            try
            {
                ProducerAddTextBox.Visibility = type == "Parts" ? Visibility.Visible : Visibility.Collapsed;
                ProducerAddTextBlock.Visibility = type == "Parts" ? Visibility.Visible : Visibility.Collapsed;
                ColorAddTextBox.Visibility = type == "Accessory" ? Visibility.Visible : Visibility.Collapsed;
                ColorAddTextBlock.Visibility = type == "Accessory" ? Visibility.Visible : Visibility.Collapsed;
            }
            catch
            {

            }
        }
        private void SortByComboBoxChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortByComboBox.SelectedItem is not ComboBoxItem selectedSort)
            {
                return;
            }

            string sortBy = selectedSort.Content.ToString();
            if (products != null)
            {
                products = sortBy switch
                {
                    "Name" => products.OrderBy(p => p.Name).ToList(),
                    "Cost" => products.OrderBy(p => p.Cost).ToList(),
                    "Category" => products.OrderBy(p => p.Category).ToList(),
                    "Quantity" => products.OrderBy(p => p.Quantity).ToList()
                };
                LoadProducts();
            }
        }
        private void LoadProducts()
        {
            ProductListBox.ItemsSource = null;
            ProductListBox.ItemsSource = products;
            NumberProductsTextBlock.Text = $"Number of Products: {products.Count}";
            ValueInventoryTextBlock.Text = $"Value of Inventory: {products.Sum(p => p.Cost * p.Quantity):F2}zł";
            WarehouseValueTextBlock.Text = $"Warehouse Value: {WarehouseValue:F2}zł";
        }
    }
}