using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_02.Classes
{
    internal class CatalogHelper
    {

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();
            if (products is not null && products.Count > 0 && filter is not null)
            {
                foreach (Product product in products)
                {
                    if (filter(product))
                        result.Add(product);
                }
            }
            return result;

        }

        public static void PrintProducts(string title, List<Product> products)
        {
            if (products is not null && products.Count > 0 && !string.IsNullOrEmpty(title))
            {
                Console.WriteLine($"--{title}--");
                foreach (Product product in products)
                {
                    Console.WriteLine($"{product.Name} - {product.Price:c0} (Stock:{product.Stock})");
                }
                Console.WriteLine("\n");
            }
        }

        public static void PrintReport(List<Product> products, Action<Product> PrintAction)
        {
            if (products is not null && products.Count > 0)
            {
                foreach (Product product in products)
                {
                    PrintAction(product);

                }
            }
        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {

            List<string> result = new();
            if (products is not null && products.Count > 0 && transform is not null)
            {
                foreach (Product product in products)
                {  
                    result.Add(transform(product));
                }
            }
            return result;

        }

        public static List<Product>FilterProducts(List<Product>products ,Predicate<Product> filter)
        {
            List<Product> result = new();
            if (products is not null && products.Count > 0 && filter is not null)
            {
                foreach (Product product in products)
                {
                    if (filter(product))
                        result.Add(product);
                }

            }
            return result;

        }
    }
}
