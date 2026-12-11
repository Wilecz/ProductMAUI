using System;
using System.Collections.Generic;
using System.Text;

namespace Product
{
    public class Cloud(string name, double cost, char category, uint quantity, string search)
    {
        public string Name { get; set; } = name;
        public double Cost { get; set; } = cost;
        public char Category { get; set; } = category;
        public uint Quantity { get; set; } = quantity;
        public string Search { get; set; } = search;
        public List<Cloud> ProductsCloud = new List<Cloud>();
        public void AddProduct(Cloud product)
        {
            ProductsCloud.Add(product);
        }
        public void RemoveProduct(Cloud product)
        {
            ProductsCloud.Remove(product);
        }
        public void ChangeProduct(Cloud oldProduct, Cloud newProduct)
        {
            int index = ProductsCloud.IndexOf(oldProduct);
            if (index != -1)
            {
                ProductsCloud[index] = newProduct;
            }
        }
    }
}
