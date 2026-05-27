# Sales Report Generator

ASP.NET Core Web API that aggregates transaction data into chart-ready JSON for dashboards and analytics.

## Features

- Monthly, per-product, and per-region aggregation via LINQ `GroupBy`
- Chart.js-compatible response shape: `{ labels, datasets: [{ label, data }] }`
- Date-range, product, and region filters on every endpoint
- Period-over-period comparison with `percentChange`
- Excel (`.xlsx`) export via ClosedXML
- Swagger UI in Development

## Running

```bash
cd SalesReportGenerator
dotnet run
```

Then open `http://localhost:5272/swagger`.

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/reports/transactions` | Raw, filterable transaction list |
| GET | `/api/reports/monthly` | Sales grouped by month |
| GET | `/api/reports/by-product` | Sales grouped by product |
| GET | `/api/reports/by-region` | Sales grouped by region |
| GET | `/api/reports/group/{month\|product\|region}` | Generic grouping |
| GET | `/api/reports/compare?from=&to=&groupBy=` | Current vs previous period |
| GET | `/api/reports/export/excel?groupBy=` | Download `.xlsx` |

All endpoints accept the query filters `from`, `to`, `product`, `region`.

### Example

```http
GET /api/reports/monthly?product=Laptop&from=2025-01-01&to=2025-06-30
```

```json
{
  "groupBy": "month",
  "labels": ["Jan 2025", "Feb 2025", "Mar 2025", "Apr 2025", "May 2025", "Jun 2025"],
  "datasets": [
    { "label": "Total Sales", "data": [48000, 48000, 57600, 60000, 56400, 49200] }
  ]
}
```

## Tech

- .NET 8 / ASP.NET Core Web API
- ClosedXML for Excel export
- In-memory seeded transaction store (600 records, deterministic)

## Project structure

```
SalesReportGenerator/
├── Controllers/ReportsController.cs
├── Models/        Transaction, ChartReport, ComparisonReport
├── Services/      TransactionStore, ReportService, ExcelExportService
└── Program.cs
```
