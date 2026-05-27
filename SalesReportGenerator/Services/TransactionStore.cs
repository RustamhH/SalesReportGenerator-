using SalesReportGenerator.Models;

namespace SalesReportGenerator.Services;

public class TransactionStore
{
    private readonly List<Transaction> _transactions;

    public TransactionStore()
    {
        _transactions = Seed();
    }

    public IReadOnlyList<Transaction> All => _transactions;

    public IEnumerable<Transaction> Query(DateTime? from, DateTime? to, string? product, string? region)
    {
        IEnumerable<Transaction> q = _transactions;
        if (from.HasValue) q = q.Where(t => t.Date >= from.Value);
        if (to.HasValue) q = q.Where(t => t.Date <= to.Value);
        if (!string.IsNullOrWhiteSpace(product))
            q = q.Where(t => t.Product.Equals(product, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(region))
            q = q.Where(t => t.Region.Equals(region, StringComparison.OrdinalIgnoreCase));
        return q;
    }

    private static List<Transaction> Seed()
    {
        var products = new[] { "Laptop", "Phone", "Tablet", "Headphones", "Monitor" };
        var prices = new Dictionary<string, decimal>
        {
            ["Laptop"] = 1200m,
            ["Phone"] = 800m,
            ["Tablet"] = 500m,
            ["Headphones"] = 150m,
            ["Monitor"] = 350m
        };
        var regions = new[] { "North", "South", "East", "West" };
        var rng = new Random(42);
        var list = new List<Transaction>();
        var start = new DateTime(DateTime.UtcNow.Year - 1, 1, 1);
        for (int i = 0; i < 600; i++)
        {
            var product = products[rng.Next(products.Length)];
            list.Add(new Transaction
            {
                Id = i + 1,
                Date = start.AddDays(rng.Next(0, 500)),
                Product = product,
                Region = regions[rng.Next(regions.Length)],
                Quantity = rng.Next(1, 10),
                UnitPrice = prices[product]
            });
        }
        return list.OrderBy(t => t.Date).ToList();
    }
}
