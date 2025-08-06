using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.DataCore.Repository
{
    public class ReportsRepository : ConnectionBase, IReportsRepository
    {
        public ReportsRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public ReportsRepository(string connectionString) : base(connectionString)
        {

        }
        //public ReportsRepository(IDbConnection Connection) : base(Connection)
        //{

        //}


        public async Task<IEnumerable<TopWorkOrderModel>> TopcountWorkOrderReport(TopWorkOrderParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@startdate", parm.start_time);
            param.Add("@enddate", parm.end_time);

            using (var db = GetConnection())
            {
                IEnumerable<TopWorkOrderModel> Result = await db.QueryAsync<TopWorkOrderModel>("rpt_datewiseWorkOrderTableSearchHelper-unix", param, null, null, CommandType.StoredProcedure);

                return Result;
            }


        }

        public async Task<IEnumerable<DistinctIssuesCountModel>> DistinctIssuesCountReport()
        {
            using (var Connection = GetConnection())
            {

                IEnumerable<DistinctIssuesCountModel> Result = await Connection.QueryAsync<DistinctIssuesCountModel>("rpt_count_distinctIssues", null, null, null, CommandType.StoredProcedure);

                return Result;
            }
        }
        public async Task<IEnumerable<TopReOpenModel>> TopReopenissues()
        {
            using (var Connection = GetConnection())
            {

                IEnumerable<TopReOpenModel> Result = await Connection.QueryAsync<TopReOpenModel>("rpt_reopen_models", null, null, null, CommandType.StoredProcedure);

                return Result;
            }
        }

        public async Task<IEnumerable<TopModelforServicesModel>> TopModelforServicesReport(TopModelforServicesParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@startdate", parm.startdate);
            param.Add("@enddate", parm.enddate);

            using (var db = GetConnection())
            {
                IEnumerable<TopModelforServicesModel> Result = await db.QueryAsync<TopModelforServicesModel>("Rpt_topphonemodels_services", param, null, null, CommandType.StoredProcedure);

                return Result;
            }


        }

        public async Task<IEnumerable<ServicelistDataModel>> GetAllServicelistDataModels(ServiceListFilterParam parm, int BranchId)
        {


            string query = @"SELECT dbo.ServiceListData.ID,FORMAT(dbo.WorkOrderTable.CreatedOn, 'yyyy-MM-dd') as CreatedOn, 
            dbo.WorkOrderTable.ForCompany,dbo.WorkOrderTable.ContactPerson as CustomerName,dbo.WorkOrderTable.ShopName,
            dbo.WorkOrderTable.ModelName, dbo.WorkOrderTable.Manufacture,dbo.WorkOrderTable.WorkCode,
            dbo.WorkOrderTable.WorkCaption, dbo.WorkOrderTable.WorkDescription, dbo.WorkOrderTable.WorkStatus, 
            dbo.WorkOrderTable.ContactPerson, dbo.WorkOrderTable.ContactNo, dbo.WorkOrderTable.WorkCode, 
            dbo.ServiceListData.BranchId, dbo.ServiceListData.WorkId, dbo.ServiceListData.Advance, 
            dbo.ServiceListData.PartsQty, dbo.ServiceListData.ServiceCost, dbo.ServiceListData.PartsCost,
            dbo.ServiceListData.WorkCreatedDate,dbo.ServiceListData.WorkCompletedDate,dbo.ServiceListData.WorkDeliveredDate,
            dbo.ServiceListData.TotalAmount,dbo.ServiceListData.AssignedUserId,dbo.ServiceListData.AssignedUser, dbo.ServiceListData.Cash, dbo.ServiceListData.UPI, dbo.ServiceListData.Credit, 
            dbo.ServiceListData.ThirdPartyOrderId FROM   dbo.ServiceListData LEFT OUTER JOIN
            dbo.WorkOrderTable ON dbo.ServiceListData.WorkId = dbo.WorkOrderTable.ID WHERE  dbo.WorkOrderTable.IsActive=1 ";

            //if (BranchId > 0)
            // {
            query += " AND dbo.WorkOrderTable.BranchId = " + BranchId;
            //}
            if (parm.WorkId > 0)
            {
                query += " AND dbo.WorkOrderTable.Id = " + parm.WorkId;
            }

            if (parm.SearchKeyWord != "" && parm.SearchKeyWord != null)
            {
                query += " AND (dbo.WorkOrderTable.WorkStatus  LIKE '%' + @WorkStatus+ '%' " +
                    "OR dbo.WorkOrderTable.WorkDescription LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.WorkCode LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.ContactNo LIKE '%' + @SearchKeyWord + '%' " +

                    "OR dbo.WorkOrderTable.WorkCaption LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.ModelName LIKE '%' + @SearchKeyWord + '%')";
            }
            if (parm.IsCreditWise)
            {
                query += " AND dbo.ServiceListData.Credit > 0 ";
            }
            if (parm.IsShopWise)
            {
                query += " AND dbo.WorkOrderTable.ForCompany!=" + BranchId + " AND dbo.WorkOrderTable.BranchId=" + BranchId;
            }
            if (parm.IsCustomerWise)
            {
                query += " AND dbo.WorkOrderTable.ForCompany=" + BranchId + " AND dbo.WorkOrderTable.BranchId=" + BranchId;
            }
            if (parm.AssignedById > 0)
            {
                query += " AND dbo.WorkOrderTable.AssignedUserId=" + parm.AssignedById;
            }

            if (Convert.ToBoolean(parm.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parm.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parm.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            query += " ORDER BY dbo.WorkOrderTable.CreatedOn Desc";
            query += " OFFSET " + parm.Skip + "ROWS";
            query += " FETCH NEXT " + parm.Take + " ROWS ONLY;";



            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<ServicelistDataModel>(query);
                return result;
            }
        }

        public async Task<ServicelistSummaryModel> GetAllServiceSummaryDataModels(ServiceListFilterParam parm, int BranchId)
        {


            string query = @" ";

            // if (BranchId > 0)
            //  {
            query += " AND dbo.WorkOrderTable.BranchId = " + BranchId;
            // }
            if (parm.WorkId > 0)
            {
                query += " AND dbo.WorkOrderTable.Id = " + parm.WorkId;
            }

            if (parm.SearchKeyWord != "" && parm.SearchKeyWord != null)
            {
                query += " AND (dbo.WorkOrderTable.WorkStatus  LIKE '%' + @WorkStatus+ '%' " +
                    "OR dbo.WorkOrderTable.WorkDescription LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.WorkCode LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.ContactNo LIKE '%' + @SearchKeyWord + '%' " +

                    "OR dbo.WorkOrderTable.WorkCaption LIKE '%' + @SearchKeyWord + '%' " +
                    "OR dbo.WorkOrderTable.ModelName LIKE '%' + @SearchKeyWord + '%')";
            }
            if (parm.IsCreditWise)
            {
                query += " AND dbo.ServiceListData.Credit > 0 ";
            }
            if (parm.IsShopWise)
            {
                query += " AND dbo.WorkOrderTable.ForCompany!=" + BranchId + " AND dbo.WorkOrderTable.BranchId=" + BranchId;
            }
            if (parm.IsCustomerWise)
            {
                query += " AND dbo.WorkOrderTable.ForCompany=" + BranchId + " AND dbo.WorkOrderTable.BranchId=" + BranchId;
            }

            if (Convert.ToBoolean(parm.IsDateChecked))
            {
                query += " AND (CONVERT(DATE, dbo.WorkOrderTable.CreatedOn) between CONVERT(DATE, '" + Convert.ToDateTime(parm.FromDate).ToString("dd-MMM-yyyy hh:mm:ss") + "') AND CONVERT(DATE, '" + Convert.ToDateTime(parm.ToDate).AddDays(1).ToString("dd-MMM-yyyy hh:mm:ss") + "'))";
            }
            DynamicParameters param = new DynamicParameters();
            param.Add("@FilterQuery", query);


            using (var db = GetConnection())
            {
                ServicelistSummaryModel Result = await db.QueryFirstOrDefaultAsync<ServicelistSummaryModel>("GetServiceListSummary", param, null, null, CommandType.StoredProcedure);

                return Result;
            }




        }
    }
}
