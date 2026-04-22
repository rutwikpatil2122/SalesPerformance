using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesPerformance.API.Data;
using System.Data;

namespace SalesPerformance.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly DbHelper _dbHelper;

        public DashboardController(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            string query = @"
                SELECT 
                    SUM(TotalAmount) AS TotalSales,
                    COUNT(*) AS TotalOrders
                FROM Sales";

            DataTable dt = _dbHelper.ExecuteQuery(query);
            return Ok(new
                {
                totalSales = dt.Rows[0]["TotalSales"],
                totalOrders = dt.Rows[0]["TotalOrders"]
            });
        }

        [HttpGet("sales-by-region")]
        public IActionResult SalesByRegion()
        {
            string query = @"
                SELECT Region, SUM(TotalAmount) AS SalesAmount
                FROM Sales
                GROUP BY Region";

            DataTable dt = _dbHelper.ExecuteQuery(query);

            var result = dt.AsEnumerable().Select(r => new
            {
                region = r["Region"],
                salesAmount = r["SalesAmount"]
            });

            return Ok(result);
        }

        [HttpGet("monthly-sales")]
        public IActionResult MonthlySales() 
        {
            string query = @"
                SELECT 
                    DATENAME(MONTH, SaleDate) AS Month,
                    MONTH(SaleDate) AS MonthNo,
                    SUM(TotalAmount) AS TotalSales
                FROM Sales
                GROUP BY DATENAME(MONTH, SaleDate), MONTH(SaleDate)
                ORDER BY MonthNo";

            DataTable dt = _dbHelper.ExecuteQuery(query);
            var result = dt.AsEnumerable().Select(r => new
            {
                month = r["Month"],
                totalSales = r["TotalSales"]
            });

            return Ok(result);
        }
    }
}
