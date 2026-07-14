namespace Assignmnt_Adbvanced_C__02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock= 15}
            };

            // ==========================================
            // RUNNING TASK 01: Smart Product Search
            // ==========================================

            // 1. All Electronics products
            Console.WriteLine("--- Electronics  ---");
            var electronics = Product.SearchProduct(catalog, p => p.Category == "Electronics");
            electronics.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            Console.WriteLine();

            // 2. Products cheaper than $50
            Console.WriteLine("--- Under $50 ---");
            var CheapProducts = Product.SearchProduct(catalog, p => p.Price < 50);
            CheapProducts.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            Console.WriteLine();

            // 3. Products that are in stock (Stock > 0)
            Console.WriteLine("--- In Stock ---");
            var InStockProduct = Product.SearchProduct(catalog, p => p.Stock > 0);
            InStockProduct.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            Console.WriteLine();

            // 4. Clothing products under $100
            Console.WriteLine("--- Clothing Under $100 ---");
            var CheapClothing = Product.SearchProduct(catalog, p => p.Category == "Clothing" && p.Price < 100);
            CheapClothing.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            Console.WriteLine();

            // ==========================================
            // RUNNING TASK 03: Custom Report Generator
            // ==========================================

            // 3.1 Print Reports
            Console.WriteLine("--- Short Report ---");
            Product.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();


            Console.WriteLine("--- Detailed Report ---");
            Product.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();

            // 3.2 Transform Products
            Console.WriteLine("--- Summary List ---");
            var summaryList = Product.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            summaryList.ForEach(p => Console.WriteLine(p));
            Console.WriteLine();

            Console.WriteLine("--- Price Labels");
            var PriceLabels = Product.TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            PriceLabels.ForEach(p => Console.WriteLine(p));
            Console.WriteLine();

            Console.WriteLine("--- Low-Stock Alert ---");
            var lowStockAlert = Product.FilterProduct(catalog, p => p.Stock < 20);
            lowStockAlert.ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));


        }
    }
}
