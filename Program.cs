using System.Text;

namespace GN50_C_Advanced02;

// Shape required by the instructor's recording: one repository per assignment, each answer
// inside a #region Question N block with the task's own text from the sheet above it.
// The sheet is "Online Store Order Processing" and it numbers its tasks Task 01 and Task 03
// (with 3.1, 3.2, 3.3); there is no Task 02 in the PDF, so there are four regions here.
// The starter code (Product model and catalog) is copied exactly as the sheet gives it.
internal class Program
{
    static void Main(string[] args)
    {
        List<Product> catalog = BuildCatalog();

        #region Question 1
        // Task 01: Smart Product Search
        // Write a single method called SearchProducts that accepts two parameters:
        //   1. The product list (List<Product>)
        //   2. A delegate representing the filter condition (Func<Product, bool>)
        // The method returns a List containing only the products that satisfy the condition.
        // Then call it four times with different lambdas:
        //   1. All Electronics products
        //   2. Products cheaper than $50
        //   3. Products that are in stock (Stock > 0)
        //   4. Clothing products under $100
        // Delegate used: Func<Product, bool> - it takes a Product and returns true/false,
        // which is exactly a "filter condition", so the caller supplies the rule as a lambda
        // and SearchProducts never changes when a new search is added.
        {
            Console.WriteLine("--- Electronics ---");
            PrintRows(SearchProducts(catalog, p => p.Category == "Electronics"));

            Console.WriteLine();
            Console.WriteLine("--- Under $50 ---");
            PrintRows(SearchProducts(catalog, p => p.Price < 50));

            Console.WriteLine();
            Console.WriteLine("--- In Stock ---");
            PrintRows(SearchProducts(catalog, p => p.Stock > 0));

            Console.WriteLine();
            Console.WriteLine("--- Clothing Under $100 ---");
            PrintRows(SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));
            Console.WriteLine();
        }
        #endregion
        #region Question 2
        // Task 03.1: Print Reports
        // Write a method called PrintReport that accepts the product list and an Action.
        // The method loops through all products and calls the action on each one.
        // Scenario 1 Short Report:    print each product as "Name - $Price"
        // Scenario 2 Detailed Report: print each product as "[Category] Name | Price: $X | Stock: Y"
        // Delegate used: Action<Product> - it takes a product and returns nothing, which is
        // exactly "do something with this product". The printing format lives in the caller's
        // lambda, so a new report format needs no change to PrintReport.
        {
            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price:0.##}"));

            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price:0.##} | Stock: {p.Stock}"));
            Console.WriteLine();
        }
        #endregion
        #region Question 3
        // Task 03.2: Transform Products
        // Write a method called TransformProducts that accepts the product list and a Func.
        // The method returns a List by applying the function to each product.
        // Scenario 3 Summary List: transform each product into a string like "Laptop ($1200)".
        // Scenario 4 Price Label:  transform each product into "Expensive!" if Price > $100,
        //                          or "Affordable" otherwise, printed as "Name: Label".
        // Delegate used: Func<Product, string> - it takes a product and returns a new value,
        // so one method can project the catalog into any shape the caller asks for.
        {
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price:0.##})");
            foreach (string summary in summaries)
            {
                Console.WriteLine(summary);
            }

            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");
            List<string> labels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            foreach (string label in labels)
            {
                Console.WriteLine(label);
            }
            Console.WriteLine();
        }
        #endregion
        #region Question 4
        // Task 03.3: Filter Products
        // Write a method called FilterProducts that accepts the product list and a Predicate.
        // The method returns a List of products that match the condition.
        // Scenario 5 Low-Stock Alert: products with Stock < 20, printed as
        //                             "[LOW STOCK] Name: only X left!"
        // Delegate used: Predicate<Product> - the classic "test one item, answer true/false"
        // delegate. Func<Product, bool> would also work, but the sheet asks for a Predicate,
        // and it is the idiomatic type for a condition passed into a filter.
        {
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product product in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }
            Console.WriteLine();
        }
        #endregion
    }

    // The starter catalog from the sheet, copied as given.
    private static List<Product> BuildCatalog()
    {
        List<Product> catalog = new()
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
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };

        return catalog;
    }

    // Task 01: one search method that takes the filter as a delegate.
    private static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> results = new List<Product>();

        foreach (Product product in products)
        {
            if (filter(product))
            {
                results.Add(product);
            }
        }

        return results;
    }

    // Task 03.1: one reporting engine, the caller decides what to print.
    private static void PrintReport(List<Product> products, Action<Product> print)
    {
        foreach (Product product in products)
        {
            print(product);
        }
    }

    // Task 03.2: one transform method, the caller decides the output shape.
    private static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
    {
        List<TResult> results = new List<TResult>();

        foreach (Product product in products)
        {
            results.Add(transform(product));
        }

        return results;
    }

    // Task 03.3: one filter method built on Predicate<T>.
    private static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
    {
        List<Product> results = new List<Product>();

        foreach (Product product in products)
        {
            if (match(product))
            {
                results.Add(product);
            }
        }

        return results;
    }

    // Shared row format used by the four searches in Task 01: "Name - $Price (Stock: X)".
    private static void PrintRows(List<Product> products)
    {
        foreach (Product product in products)
        {
            Console.WriteLine($"{product.Name} - ${product.Price:0.##} (Stock: {product.Stock})");
        }
    }
}

// Starter code from the sheet: the product model.
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
    public double Price { get; set; }
    public int Stock { get; set; }
}
