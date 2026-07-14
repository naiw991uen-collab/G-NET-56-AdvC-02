namespace Assignmnt_Adbvanced_C__02
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }  // "Electronics", "Clothing", "Food", "Books"
        public string Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; }


        // Task 01 Method: Smart search method using Func Delegate
        public static List<Product> SearchProduct(List<Product> products , Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                    result.Add(product);
            }
            return result;
        }


        // Task 03.1 Method: Method for printing reports using Action Delegate
        public static void PrintReport(List<Product> products, Action<Product> reportAction)
        {
            foreach (var product in products) 
            {
                reportAction(product);
            }
        }

        // Task 03.2 Method: Data transformation method using Func Delegate
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
        {
            List<TResult> results = new List<TResult>();
            foreach (var product in products)
            {
                results.Add(transform(product));
            }
            return results;
        }

        // Task 03.3 Method: Data Filter method using Func Predicate
        public static List<Product> FilterProduct(List<Product> products , Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();
            foreach(var product in products)
            {
                if(predicate(product))
                    result.Add(product);
            }
            return result;
        }

    }
}
