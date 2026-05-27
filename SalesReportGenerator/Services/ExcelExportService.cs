using ClosedXML.Excel;
using SalesReportGenerator.Models;

namespace SalesReportGenerator.Services;

public class ExcelExportService
{
    public byte[] Export(ChartReport report)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Report");
        ws.Cell(1, 1).Value = $"Sales Report — grouped by {report.GroupBy}";
        ws.Cell(1, 1).Style.Font.Bold = true;

        ws.Cell(3, 1).Value = "Label";
        foreach (var (ds, i) in report.Datasets.Select((d, i) => (d, i)))
            ws.Cell(3, 2 + i).Value = ds.Label;

        ws.Range(3, 1, 3, 1 + report.Datasets.Count).Style.Font.Bold = true;

        for (int r = 0; r < report.Labels.Count; r++)
        {
            ws.Cell(4 + r, 1).Value = report.Labels[r];
            for (int c = 0; c < report.Datasets.Count; c++)
                ws.Cell(4 + r, 2 + c).Value = (double)report.Datasets[c].Data[r];
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
