using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Servicenear.ModelCore.Models;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IReportB
    {
        Task<IEnumerable<TopWorkOrderModel>> TopcountWorkOrderReport(TopWorkOrderParam parm);
        Task<IEnumerable<DistinctIssuesCountModel>> DistinctIssuesCountReport();
        Task<IEnumerable<TopReOpenModel>> TopReopenissues();
        Task<IEnumerable<TopModelforServicesModel>> TopModelforServicesReport(TopModelforServicesParam parm);
        Task<IEnumerable<BranchReportModel>> BranchReport();
        Task<IEnumerable<JobReportModel>> JobReport(JobRepoertParam parm);
    }
}
