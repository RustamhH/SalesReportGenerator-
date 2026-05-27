namespace SalesReportGenerator.Models;

public class ChartReport
{
    public string GroupBy { get; set; } = string.Empty;
    public List<string> Labels { get; set; } = new();
    public List<ChartDataset> Datasets { get; set; } = new();
}

public class ChartDataset
{
    public string Label { get; set; } = string.Empty;
    public List<decimal> Data { get; set; } = new();
}

public class ComparisonReport
{
    public ChartReport Current { get; set; } = new();
    public ChartReport Previous { get; set; } = new();
    public decimal CurrentTotal { get; set; }
    public decimal PreviousTotal { get; set; }
    public decimal PercentChange { get; set; }
}
