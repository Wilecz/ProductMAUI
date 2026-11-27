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
        private void SortByListBoxChanged(object sender, SelectionChangedEventArgs e)
        {
            if(SortByListBox.SelectedItem != null)
            {
                switch (SortByListBox.SelectedItem.ToString())
                {
                    case "Name":
                        products = products.OrderBy(p => p.Name).ToList();
                        break;
                    case "Cost":
                        products = products.OrderBy(p => p.Cost).ToList();
                        break;
                    case "Category":
                        products = products.OrderBy(p => p.Category).ToList();
                        break;
                    case "Quantity":
                        products = products.OrderBy(p => p.Quantity).ToList();
                        break;
                    case "Producer":
                        products = products.OfType<Parts>().OrderBy(p => p.Producer).Cast<Products>().ToList();
                        break;
                }
            }
            LoadProducts();
        }
        private void LoadProducts()
        {
            ProductListBox.ItemsSource = products;
            NumberProductsTextBlock.Text = $"Number of Products: {products.Count}";
            ValueInventoryTextBlock.Text = $"Value of Inventory: {products.Sum(p => p.Cost * p.Quantity):F2}zł";
            WarehouseValueTextBlock.Text = $"Warehouse Value: {WarehouseValue:F2}zł";
        }
    }
}