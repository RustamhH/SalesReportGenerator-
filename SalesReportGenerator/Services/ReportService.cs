using System.Globalization;
using SalesReportGenerator.Models;

namespace SalesReportGenerator.Services;

public enum GroupBy { Month, Product, Region }

public class ReportService
{
    private readonly TransactionStore _store;

    public ReportService(TransactionStore store) => _store = store;

    public ChartReport Build(GroupBy groupBy, DateTime? from, DateTime? to, string? product, string? region)
    {
        var data = _store.Query(from, to, product, region).ToList();
        return groupBy switch
        {
            GroupBy.Month => GroupByMonth(data),
            GroupBy.Product => GroupBySimple(data, t => t.Product, "product"),
            GroupBy.Region => GroupBySimple(data, t => t.Region, "region"),
            _ => throw new ArgumentOutOfRangeException(nameof(groupBy))
        };
    }

    public ComparisonReport BuildWithComparison(GroupBy groupBy, DateTime from, DateTime to, string? product, string? region)
    {
        var span = to - from;
        var prevFrom = from - span - TimeSpan.FromDays(1);
        var prevTo = from - TimeSpan.FromDays(1);

        var current = Build(groupBy, from, to, product, region);
        var previous = Build(groupBy, prevFrom, prevTo, product, region);

        var currentTotal = current.Datasets.FirstOrDefault()?.Data.Sum() ?? 0m;
        var previousTotal = previous.Datasets.FirstOrDefault()?.Data.Sum() ?? 0m;
        var pct = previousTotal == 0 ? 0 : Math.Round((currentTotal - previousTotal) / previousTotal * 100, 2);

        return new ComparisonReport
        {
            Current = current,
            Previous = previous,
            CurrentTotal = currentTotal,
            PreviousTotal = previousTotal,
            PercentChange = pct
        };
    }

    private static ChartReport GroupByMonth(List<Transaction> data)
    {
        var grouped = data
            .GroupBy(t => new { t.Date.Year, t.Date.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new
            {
                Label = $"{CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(g.Key.Month)} {g.Key.Year}",
                Total = g.Sum(t => t.Total)
            })
            .ToList();

        return new ChartReport
        {
            GroupBy = "month",
            Labels = grouped.Select(g => g.Label).ToList(),
            Datasets = new() { new ChartDataset { Label = "Total Sales", Data = grouped.Select(g => g.Total).ToList() } }
        };
    }

    private static ChartReport GroupBySimple(List<Transaction> data, Func<Transaction, string> keySelector, string groupName)
    {
        var grouped = data
            .GroupBy(keySelector)
            .OrderByDescending(g => g.Sum(t => t.Total))
            .Select(g => new { Label = g.Key, Total = g.Sum(t => t.Total) })
            .ToList();

        return new ChartReport
        {
            GroupBy = groupName,
            Labels = grouped.Select(g => g.Label).ToList(),
            Datasets = new() { new ChartDataset { Label = "Total Sales", Data = grouped.Select(g => g.Total).ToList() } }
        };
    }
}
