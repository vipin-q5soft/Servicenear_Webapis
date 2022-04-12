using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.DataCore.Repository
{
   public  class ReportsRepository : ConnectionBase, IReportsRepository
    {
        public ReportsRepository(string connectionString) : base(connectionString)
        {

        }
        public ReportsRepository(IDbConnection Connection) : base(Connection)
        {

        }

       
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
        public async Task<IEnumerable<BranchReportModel>> BranchReport()
        {
            using (var Connection = GetConnection())
            {

                IEnumerable<BranchReportModel> Result = await Connection.QueryAsync<BranchReportModel>("rpt_branchreport_optimized", null, null, null, CommandType.StoredProcedure);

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

        public async Task<IEnumerable<JobReportModel>> JobReport(JobRepoertParam parm)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@startdate", parm.startdate);
            param.Add("@enddate", parm.enddate);
            param.Add("@CreatedBy", parm.CreatedBy);
            param.Add("@Assignedto", parm.Assignedto);
            param.Add("@WorkStatus", parm.WorkStatus);
           
            using (var db = GetConnection())
            {
                IEnumerable<JobReportModel> Result = await db.QueryAsync<JobReportModel>("rpt_jobfilter", param, null, null, CommandType.StoredProcedure);

                return Result;
            }


        }

    }
}
