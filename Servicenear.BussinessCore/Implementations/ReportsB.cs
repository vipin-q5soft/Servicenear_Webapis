using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.BussinessCore.Implementations
{
    public class ReportsB : IReportB
    {
        readonly IReportsRepository _reportsRepo;
        public ReportsB(IReportsRepository reportsRepository)
        {
            _reportsRepo = reportsRepository;

        }
        public Task<IEnumerable<TopWorkOrderModel>> TopcountWorkOrderReport(TopWorkOrderParam parm)
        {

            return _reportsRepo.TopcountWorkOrderReport(parm);
        }
        public Task<IEnumerable<DistinctIssuesCountModel>> DistinctIssuesCountReport()
        {

            return _reportsRepo.DistinctIssuesCountReport();
        }
        public Task<IEnumerable<TopReOpenModel>> TopReopenissues()
        {

            return _reportsRepo.TopReopenissues();
        }
        public Task<IEnumerable<TopModelforServicesModel>> TopModelforServicesReport(TopModelforServicesParam parm)
        {

            return _reportsRepo.TopModelforServicesReport(parm);
        }
        public Task<IEnumerable<BranchReportModel>> BranchReport()
        {

            return _reportsRepo.BranchReport();
        }
      public   Task<IEnumerable<JobReportModel>> JobReport(JobRepoertParam parm)
        {

            return _reportsRepo.JobReport(parm);
        }
    }
}
