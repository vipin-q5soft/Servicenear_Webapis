using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.BussinessCore.Implementations
{
    public class ReportsB : IReportB
    {
        readonly IReportsRepository _reportsRepo;
        readonly IUtilitesFunctions _utilitesFunctions;
        public ReportsB(IReportsRepository reportsRepository, IUtilitesFunctions utilitesFunctions)
        {
            _reportsRepo = reportsRepository;
            _utilitesFunctions = utilitesFunctions;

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

        public async Task<IEnumerable<ServicelistDataModel>> GetAllServicelistDataModels(ServiceListFilterParam parm)
        {
            int BranchId = 0;
            if (parm.SellerUnique != "") { BranchId = await _utilitesFunctions.GetBranchIdBySellerUnique(parm.SellerUnique); }
            IEnumerable<ServicelistDataModel> serviceList = await _reportsRepo.GetAllServicelistDataModels(parm, BranchId);
            return serviceList;
        }

        public async Task<ServicelistSummaryModel> GetAllServiceSummaryDataModels(ServiceListFilterParam parm)
        {
            int BranchId = 0;
            if (parm.SellerUnique != "") { BranchId = await _utilitesFunctions.GetBranchIdBySellerUnique(parm.SellerUnique); }
            ServicelistSummaryModel serviceSummary = await _reportsRepo.GetAllServiceSummaryDataModels(parm, BranchId);
            return serviceSummary;

        }
    }
}
