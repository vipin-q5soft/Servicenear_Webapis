using System;
using System.Collections.Generic;
using System.Linq;

namespace Servicenear.BussinessCore.Implementations.AI_Queries
{
    public class StaticReportQueries
    {
        public IEnumerable<SqlQueryReports> ReportQueries { get; set; }

        public IEnumerable<SqlQueryReports> BuildStaticQueries(int branchId)
        {
            ReportQueries = new List<SqlQueryReports>
            {
                new SqlQueryReports
                {
                    Description = "Jobs which are Service Completed not Delivered in last 3 months",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.WorkStatus IN ('Service Completed' ,'Completed') AND w.DeliveredDate IS NULL AND W.IsActive = 1 AND W.CreatedOn >= DATEADD(MONTH, -3, GETDATE()) AND W.BranchID = {branchId} ORDER BY W.CreatedOn DESC"
                },
                new SqlQueryReports
                {
                    Description = "Jobs orders still in progress",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.WorkStatus IN ('In Progress', 'Job Started', 'Spare Waiting', 'WAITING FOR PARTS', 'Waiting For Approval') AND W.IsActive = 1 AND W.BranchID = {branchId} ORDER BY W.CreatedOn DESC"
                },
                new SqlQueryReports
                {
                    Description = "Idle work orders (no update for over 10 days) and created within last 3 months",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.WorkStatus NOT IN  ('Service Completed', 'Completed','Delivered','Return') AND DATEDIFF(DAY, W.UpdatedOn, GETDATE()) > 10 AND w.CreatedOn >= DATEADD(MONTH, -3, GETDATE()) AND W.IsActive = 1 AND W.BranchID = {branchId} ORDER BY W.UpdatedOn ASC"
                },
                new SqlQueryReports
                {
                    Description = "High-value jobs (MaxServiceCost > ₹5000)",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.MaxServiceCost > 5000 AND W.IsActive = 1 AND W.BranchID = {branchId} AND w.CreatedOn >= DATEADD(MONTH, -3, GETDATE()) ORDER BY W.MaxServiceCost DESC"
                },
                new SqlQueryReports
                {
                    Description = "Reopened work orders",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.AmountOnReopen > 0 AND W.IsActive = 1 AND W.BranchID = {branchId} ORDER BY W.UpdatedOn DESC"
                },
                
                new SqlQueryReports
                {
                    Description = "Work orders waiting for spare parts",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE W.WorkStatus IN ('Spare Waiting', 'WAITING FOR PARTS') AND W.IsActive = 1 AND W.BranchID = {branchId} ORDER BY W.UpdatedOn DESC"
                },
                new SqlQueryReports
                {
                    Description = "Work orders with pending payment",
                    Query = $"SELECT TOP 100 * FROM WorkOrderTable W WHERE (W.PaymentStatus IS NULL OR W.PaymentStatus NOT IN ('Paid')) AND W.WorkStatus IN ('Completed', 'Service Completed', 'Delivered') AND w.CreatedOn >= DATEADD(MONTH, -1, GETDATE()) AND W.IsActive = 1 AND W.BranchID = {branchId} ORDER BY W.CreatedOn DESC"
                },
                new SqlQueryReports
                {
                    Description = "Most frequently serviced models",
                    Query = $"SELECT TOP 100 W.ModelName, COUNT(*) AS TotalJobs FROM WorkOrderTable W WHERE W.IsActive = 1 AND W.BranchID = {branchId} GROUP BY W.ModelName ORDER BY TotalJobs DESC"
                }
            };

            return ReportQueries;
        }
    }

    public class SqlQueryReports
    {
        public string Description { get; set; }
        public string Query { get; set; }
    }
}