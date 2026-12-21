using Advanced_02.Classes;

namespace Advanced_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> catalog = new()
            {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
            new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
            new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
            new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
            new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
            new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
            new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
            new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
            new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
            new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };



            #region Task1
            // Func here  returns true / false to filter products
            Func<Product, bool> isElectronics = p => p.Category == "Electronics";
            List<Product> electronics = CatalogHelper.SearchProducts(catalog, isElectronics);
            CatalogHelper.PrintProducts("Electronics", electronics);


            Func<Product, bool> cheaper = p => p.Price < 50;
            List<Product> cheaperPrice = CatalogHelper.SearchProducts(catalog, cheaper);
            CatalogHelper.PrintProducts("Under $50", cheaperPrice);


            Func<Product, bool> inStock = p => p.Stock > 0;
            List<Product> Stock = CatalogHelper.SearchProducts(catalog, inStock);
            CatalogHelper.PrintProducts("In Stock", Stock);


            Func<Product, bool> clothing = (Product p) =>
            {
                if (p.Price < 100 && p.Category == "Clothing")
                    return true;
                else
                    return false;
            };

            List<Product> clothList = CatalogHelper.SearchProducts(catalog, clothing);
            CatalogHelper.PrintProducts("Clothing Under $100", clothList);
            #endregion


            #region 3.1 print Reports
            Console.WriteLine("--Short Report--");
            // Action<Product> runs code with no return, used here to print.
            Action<Product> shortReport = p =>
            {
                Console.WriteLine($"{p.Name} - {p.Price:c0}");
            };
            CatalogHelper.PrintReport(catalog, shortReport);

            Console.WriteLine("\n");

            Console.WriteLine("-- Detailed Report--");
            Action<Product> detailedReport = p =>
            {
                Console.WriteLine($"[{p.Category}]{p.Name} | Price: {p.Price:c0} | Stock: {p.Stock}");

            };
            CatalogHelper.PrintReport(catalog, detailedReport);
            #endregion


            Console.WriteLine("\n");


            #region 3.2 Transform Products
            Console.WriteLine("---Summary List---");
            Func<Product, string> summary = p => $"{p.Name}({p.Price:c0})";
            List<string> summaryList = CatalogHelper.TransformProducts(catalog, summary);
            foreach (string product in summaryList)
            {
                Console.WriteLine(product);
            }

            Console.WriteLine("\n");

            Console.WriteLine("---Price Label---");
            Func<Product, string> priceLabel = p =>
            {
                if (p.Price > 100)
                    return $"{p.Name}:Expensive!";
                else
                    return $"{p.Name}:Affordable";
            };
            List<string> labelList = CatalogHelper.TransformProducts(catalog, priceLabel);
            foreach (string product in labelList)
            {
                Console.WriteLine(product);
            }

            #endregion

            Console.WriteLine("\n");


            #region 3.3 Filter Products
            Console.WriteLine("---Low Stock Alert---");
            Predicate<Product> lowStock = p => p.Stock < 20; // Use Predicate to returns true or false to filter products.
            List<Product> lowStockProducts = CatalogHelper.FilterProducts(catalog, lowStock);
            foreach (Product product in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            } 
            #endregion


        }
    }
}
