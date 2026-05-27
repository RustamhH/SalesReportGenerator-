using Microsoft.AspNetCore.Mvc;
using SalesReportGenerator.Models;
using SalesReportGenerator.Services;

namespace SalesReportGenerator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _reports;
    private readonly ExcelExportService _excel;
    private readonly TransactionStore _store;

    public ReportsController(ReportService reports, ExcelExportService excel, TransactionStore store)
    {
        _reports = reports;
        _excel = excel;
        _store = store;
    }

    [HttpGet("transactions")]
    public ActionResult<IEnumerable<Transaction>> GetTransactions(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? product, [FromQuery] string? region)
        => Ok(_store.Query(from, to, product, region));

    [HttpGet("monthly")]
    public ActionResult<ChartReport> Monthly(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? product, [FromQuery] string? region)
        => Ok(_reports.Build(GroupBy.Month, from, to, product, region));

    [HttpGet("by-product")]
    public ActionResult<ChartReport> ByProduct(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? region)
        => Ok(_reports.Build(GroupBy.Product, from, to, null, region));

    [HttpGet("by-region")]
    public ActionResult<ChartReport> ByRegion(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? product)
        => Ok(_reports.Build(GroupBy.Region, from, to, product, null));

    [HttpGet("group/{groupBy}")]
    public ActionResult<ChartReport> Group(string groupBy,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] string? product, [FromQuery] string? region)
    {
        if (!Enum.TryParse<GroupBy>(groupBy, true, out var g))
            return BadRequest($"Invalid groupBy '{groupBy}'. Use: month, product, region.");
        return Ok(_reports.Build(g, from, to, product, region));
    }

    [HttpGet("compare")]
    public ActionResult<ComparisonReport> Compare(
        [FromQuery] DateTime from, [FromQuery] DateTime to,
        [FromQuery] string groupBy = "month",
        [FromQuery] string? product = null, [FromQuery] string? region = null)
    {
        if (!Enum.TryParse<GroupBy>(groupBy, true, out var g))
            return BadRequest($"Invalid groupBy '{groupBy}'.");
        return Ok(_reports.BuildWithComparison(g, from, to, product, region));
    }

    [HttpGet("export/excel")]
    public IActionResult ExportExcel(
        [FromQuery] string groupBy = "month",
        [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null,
        [FromQuery] string? product = null, [FromQuery] string? region = null)
    {
        if (!Enum.TryParse<GroupBy>(groupBy, true, out var g))
            return BadRequest($"Invalid groupBy '{groupBy}'.");
        var report = _reports.Build(g, from, to, product, region);
        var bytes = _excel.Export(report);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"sales-report-{groupBy}-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }
}
