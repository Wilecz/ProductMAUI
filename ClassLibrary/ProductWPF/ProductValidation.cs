using System;
using System.Collections.Generic;
using System.Text;

namespace ProductWPF
{
    internal class ProductValidation
    {
        public static string? Sprawdz(string nazwa, string cenaTekst, string iloscTekst, string? kategoria)
        {
            if (string.IsNullOrWhiteSpace(nazwa)) return "Type Name";
            if (!double.TryParse(cenaTekst, out double cena) || cena <= 0) return "Cost has to be a positive number.";
            if (!int.TryParse(iloscTekst, out int ilosc) || ilosc < 0) return "Quantity has to be a non-negative number.";
            if (string.IsNullOrEmpty(kategoria)) return "Please select a category.";
            return null;
        }
    }
}
