using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary
{
    public class ProductValidation
    {
        public static string? Check(string name, string costText, string quantityText, string? category)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Type Name";
            if (!double.TryParse(costText, out double cost) || cost <= 0) return "Cost has to be a positive number.";
            if (!int.TryParse(quantityText, out int quantity) || quantity < 0) return "Quantity has to be a non-negative number.";
            if (string.IsNullOrEmpty(category)) return "Please select a category.";
            return null;
        }
    }
}
