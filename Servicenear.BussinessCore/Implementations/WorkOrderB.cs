using Dapper;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg.Sig;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{

    public class WorkOrderB : IWorkOrderB
    {
        readonly IWorkOrderRepository _workOrderRepo;
        public WorkOrderB(IWorkOrderRepository workOrderRepo)
        {

            _workOrderRepo = workOrderRepo;
        }
        #region Job Related Methods

        public async Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode)
        {
            return await _workOrderRepo.InsertWorkOrderWithBranchType(workOrderModel, PassCode);
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID)
        {
            return await _workOrderRepo.GetBranchWorkOrderCount(Today, BranchID);
        }

        public async Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType)
        {
            return await _workOrderRepo.GetTotalCountAndTodaysTotal(BranchNatureType);
        }

        public async Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType)
        {
            return await _workOrderRepo.GetBranchWorkOrderCount(BranchType);
        }
        public async Task<IEnumerable<BranchWorkCountModel>> GetSCList()
        {
            return await _workOrderRepo.GetSCList();
        }

        public async Task<IEnumerable<ShopMaster>> GetShopNames()
        {
            return await _workOrderRepo.GetShopNames();

        }
        public async Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType)
        {
            return await _workOrderRepo.GetPhoneModelNames(BranchType);
        }
        public Task<BranchValidationModel> GetBranchCredentials(BranchParms parms)
        {

            return _workOrderRepo.GetBranchCredentials(parms);

        }
        public Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderStatusModel)
        {

            return _workOrderRepo.UpdateWorkOrderStatusByBranchType(workOrderStatusModel);
        }

        public Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int branchParam)
        {
            return _workOrderRepo.GetBranchCustomerCare(branchParam);
        }
        public async Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms)
        {
            IEnumerable<WorkOrderEditDTO> workOrder = await _workOrderRepo.GetWorkOrderBYID(parms);
            string cost = await _workOrderRepo.GetServicePayment(parms);

            if (workOrder != null && workOrder.Any() && !string.IsNullOrEmpty(cost))
                workOrder.ToList()[0].ServiceCost = cost;

            return workOrder.OrderByDescending(e => e.TrackDate);
        }
        public async Task<WorkOrderEditDTO> GetWorkOrderWithoutTrackBYID(int workId)
        {
            return await _workOrderRepo.GetWorkOrderWithoutTrackBYID(workId);
        }
        public Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms)
        {
            return _workOrderRepo.GetWorkOrders(parms);
        }

        public async Task<WorkOrderPaymentWithTotal> GetWorkOrdersWithPayment(SearchParms parms)
        {
            IEnumerable<WorkOrderPaymentModel> orders = await _workOrderRepo.GetWorkOrdersWithPayment(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCountWithPayment(parms);
            WorkOrderPaymentWithTotal workOrder = new WorkOrderPaymentWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }

        public async Task<UserWiseVersionModel> GetUserStatus(int UserID)
        {
            UserWiseVersionModel versionModel = new UserWiseVersionModel();
            versionModel = await _workOrderRepo.GetUserStatus(UserID);
            return versionModel;

            //Task<string> GetUserWiseAppVersion(int UserID)
        }

        public async Task<WorkOrderModelWithTotal> GetWorkOrdersForUpdate(CheckDateParam parms)
        {
            bool OfflineStatus = await _workOrderRepo.GetOfflineStatus(parms.UserID);
            if (!OfflineStatus)
            {
                return null;
            }
            else
            {
                IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrders(parms);
                int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCount(parms);
                WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
                workOrder.WorkOrders = orders.ToList();
                workOrder.TotalOrderCount = ordersTotalCount;
                return workOrder;
            }
        }

        public async Task<PrintEnabledModel> GetPrinterSettings(BranchParms parms)
        {
            PrintEnabledSettings PrintersettingsJson = await _workOrderRepo.GetPrinterSettings(parms);

            PrinterSettings printSettings = JsonConvert.DeserializeObject<PrinterSettings>(PrintersettingsJson.PrintSettings);
            PrintEnabledModel ReturnData = new PrintEnabledModel();
            ReturnData.PrintSettings = printSettings;
            ReturnData.PrintEnabled = PrintersettingsJson.PrintEnabled;
            ReturnData.PrintSettingsJson = PrintersettingsJson.PrintSettings;
            return ReturnData;

        }
        public Task<string> UpdatePrintSettings(PrintSettingUpdateModel parms)
        {
            return _workOrderRepo.UpdatePrintSettings(parms);
        }

        public Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms)
        {
            return _workOrderRepo.GetWorkOrderCount(parms);
        }
        public Task<IEnumerable<StatusCountModel>> GetWorkOrderCountByUser(SearchParms parms)
        {
            return _workOrderRepo.GetWorkOrderCountByUser(parms);
        }
        public async Task<IEnumerable<TodayUpdateReurnModel>> GetTodayUpdates(TodayUpdatesParam parms)
        {
            IEnumerable<TodayUpdatesModel> todayUpdates = await _workOrderRepo.GetTodayUpdates(parms);
            List<TodayUpdateReurnModel> todayUpdatesList = new List<TodayUpdateReurnModel>();
            var distinctWorkCodes = todayUpdates
                        .Select(m => m.WorkCode)
                        .Distinct()
                        .ToList();
            // var olist = todayUpdates.GroupBy(e => e.WorkCode).Select(m => new { m.Key }).ToList();
            foreach (string workCode in distinctWorkCodes)
            {
                var orders = todayUpdates.Where(e => e.WorkCode == workCode).ToList();
                for (int i = 0; i < orders.Count(); i++)
                {
                    if (i != orders.Count() - 1)
                    {

                        TodayUpdateReurnModel todayUpdate = new TodayUpdateReurnModel();
                        todayUpdate.ID = orders[i].ID;
                        todayUpdate.WorkName = orders[i].Manufacture + " - " + orders[i].ModelName + " - " + orders[i].WorkCode;
                        todayUpdate.CurrentStatus = orders[i].WorkStatus;
                        todayUpdate.ServiceDescription = orders[i].ServiceDescription;
                        if (orders.Count() < 2)
                        {
                            todayUpdate.PreviousStatus = await _workOrderRepo.GetPreviousStatus(orders[i].WorkCode);
                        }
                        else
                        {
                            todayUpdate.PreviousStatus = orders[i + 1].WorkStatus;
                            if (orders.Count() == 2)
                            { i = orders.Count(); }
                        }

                        todayUpdatesList.Add(todayUpdate);
                    }
                }
            }
            return todayUpdatesList.OrderByDescending(e => e.ID);
        }

        public Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType)
        {
            return _workOrderRepo.GetPhoneNames(BranchType);
        }
        public async Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotal(SearchParms parms)
        {
            IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrders(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCount(parms);
            WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }
        public async Task<WorkOrderModelWithTotal> GetWorkOrdersWithTotalForSuperAdmin(SearchParms parms)
        {
            IEnumerable<WorkOrderModel> orders = await _workOrderRepo.GetWorkOrdersForSuperAdmin(parms);
            int ordersTotalCount = await _workOrderRepo.GetWorkOrdersTotalCountForSuperAdmin(parms);
            WorkOrderModelWithTotal workOrder = new WorkOrderModelWithTotal();
            workOrder.WorkOrders = orders.ToList();
            workOrder.TotalOrderCount = ordersTotalCount;
            return workOrder;
        }

        public Task<int> CheckAPI()
        {
            return _workOrderRepo.CheckAPI();
        }

        public Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms parm)
        {
            return _workOrderRepo.GetChangesOfWorkOrder(parm);
        }
        public Task<IEnumerable<StatusModel>> GetStatusList(int branchId, string userType)
        {
            return _workOrderRepo.GetStatusList(branchId, userType);
        }
        public Task<string> GetStatusListForiNtegration(int branchId)
        {
            return _workOrderRepo.GetStatusListForiNtegration(branchId);
        }
        public Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm)
        {
            return _workOrderRepo.GetBranchesUnderCompany(parm);
        }
        public Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel)
        {
            return _workOrderRepo.UpdateWorkOrderByBranchType(workOrderModel);
        }
        public Task<IEnumerable<InsertShop>> GetAllShops(int userId)
        {
            return _workOrderRepo.GetAllUserShops(userId);
        }
        public Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch)
        {
            return _workOrderRepo.GetBranchUsers(branch);

        }
        public Task<MessageParams> GetPasscodeByWorkId(long WorkId)
        {
            return _workOrderRepo.GetPasscodeByWorkId(WorkId);
        }
        public Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType)
        {
            return _workOrderRepo.GetDeviceTypes(BranchType);
        }
        public Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms)
        {
            return _workOrderRepo.GetShopVisibleStatusesAPI(parms);
        }

        public Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoices(string FromDate, string ToDate)
        {
            return _workOrderRepo.GetUsageInvoices(FromDate, ToDate);
        }
        public async Task<IEnumerable<BranchPdfModel>> GetBillableBranchesByBillDate(string FromDate, string ToDate)
        {
            return await _workOrderRepo.GetBillableBranchesByBillDate(FromDate, ToDate);
        }
        public Task<string> GenerateBillBasedOnSubscriptionForInvoice(string FromDate, string ToDate, int BranchId)
        {
            return _workOrderRepo.GenerateBillBasedOnSubscriptionForInvoice(FromDate, ToDate, BranchId);
        }
        public Task<ExpressJobReturnModel> SaveExpressWorkOrder(ExpressJobDTO workOrderModel, string Passcode)
        {
            return _workOrderRepo.SaveExpressWorkOrder(workOrderModel, Passcode);

        }

        public Task<ExpressJobReturnModel> SaveExpressWorkOrderByBranchType(ExpressJobDTO workOrderModel, string Passcode)
        {
            return _workOrderRepo.SaveExpressWorkOrderByBranchType(workOrderModel, Passcode);

        }

        public Task<int> GetBranchIdOfUser(UserIDParam parms)
        {
            return _workOrderRepo.GetBranchIdOfUser(parms);
        }

        public Task<int> GetAuthResult(AnalyserParams param)
        {
            return _workOrderRepo.GetAuthResult(param);
        }
        public Task<WorkOrderHistory> GetWorkOrderHistory(int workOrderId)
        {
            if (workOrderId < 1)
                throw new ArgumentException(nameof(workOrderId));

            return _workOrderRepo.GetWorkOrderHistory(workOrderId);
        }
        public Task<IEnumerable<PollutionSMSModel>> GetWorkOrdersForPollutionSMS(PollutionParam parm)
        {
            return _workOrderRepo.GetWorkOrdersForPollutionSMS(parm);
        }
        public Task<int> UpdateReminderStatus(int PollutionID)
        {
            return _workOrderRepo.UpdateReminderStatus(PollutionID);
        }
        public Task<string> DeleteAllWorksByBranch(DeleteOrderModel branchParam)
        {
            return _workOrderRepo.DeleteAllWorksByBranch(branchParam);
        }
        public Task<IEnumerable<ServicePaymentModel>> GetPaymentData(SearchParms parms)
        {
            return _workOrderRepo.GetPaymentData(parms);
        }

        public Task<IEnumerable<WorkOrderModelPDF>> GetWorkOrdersForPdfExport(PDFExportModel parms)
        {

            DateTime IndianZoneDate = DateTime.Now;
            DateTime FromDate = new DateTime();
            DateTime ToDate = new DateTime();
            if (Convert.ToBoolean(parms.ReportType == "Today"))
            {
                FromDate = IndianZoneDate;


            }

            else if (Convert.ToBoolean(parms.ReportType == "This Week"))
            {
                //this week start date
                DayOfWeek startOfWeek = DayOfWeek.Monday;
                int diff = (7 + (IndianZoneDate.DayOfWeek - startOfWeek)) % 7;
                FromDate = IndianZoneDate.AddDays(-1 * diff).Date;

                ToDate = IndianZoneDate;
            }
            else if (Convert.ToBoolean(parms.ReportType == "This Month"))
            {
                FromDate = new DateTime(IndianZoneDate.Year, IndianZoneDate.Month, 1);
                ToDate = IndianZoneDate;
            }
            else if (Convert.ToBoolean(parms.ReportType == "This Year"))
            {
                FromDate = new DateTime(IndianZoneDate.Year, 1, 1);
                ToDate = IndianZoneDate;
            }
            else if (Convert.ToBoolean(parms.ReportType == "Custom"))
            {
                FromDate = parms.FromDate;
                ToDate = parms.ToDate;
            }

            return _workOrderRepo.GetWorkOrdersForPdfExport(parms, FromDate, ToDate);
        }

        public Task<UserModel> GetUserDetails(int BranchID)
        {
            return _workOrderRepo.GetUserDetails(BranchID);
        }

        public async Task<IEnumerable<CustomerMobileDetails>> GetBranchWiseCustomerDetails(BranchParms parms)
        {
            IEnumerable<CustomerMobileDetails> customerDetails = await _workOrderRepo.GetBranchWiseCustomerDetails(parms);
            List<CustomerMobileDetails> FilteredCustomers = new List<CustomerMobileDetails>();

            foreach (CustomerMobileDetails cus in customerDetails)
            {
                if (cus.MobileNumber != null)
                {
                    if (cus.MobileNumber.Length == 13)
                    {
                        cus.MobileNumber = cus.MobileNumber.Substring(3, 10);
                    }
                    if (cus.MobileNumber.Length == 12)
                    {
                        cus.MobileNumber = cus.MobileNumber.Substring(2, 10);
                    }
                    if (cus.MobileNumber.Length == 11)
                    {
                        cus.MobileNumber = cus.MobileNumber.Substring(1, 10);
                    }
                    if (FilteredCustomers.Where(e => e.MobileNumber == cus.MobileNumber).Count() == 0)
                    {
                        FilteredCustomers.Add(cus);
                    }
                }
            }
            //            List<CustomerMobileDetails> branchWiseCustomers = customerDetails.GroupBy(p => new { p.MobileNumber })
            //.Select(g => g.FirstOrDefault())
            //.ToList();
            //            return branchWiseCustomers;
            return FilteredCustomers;
        }
        public Task<IEnumerable<AnalysticsModel>> AnalyticsForInvoice(AnalysticsParam parm)
        {

            return _workOrderRepo.AnalyticsForInvoice(parm);
        }

        public Task<IEnumerable<ShopOutstandingAmountModel>> GetShopOutstandingAmount(int BranchId)
        {
            return _workOrderRepo.GetShopOutstandingAmount(BranchId);
        }
        public Task<int> CorrectDataOfShopForAccounts(CorrectShopLedgerAccountsModel parm)
        {
            return _workOrderRepo.CorrectDataOfShopForAccounts(parm);
        }

        public Task<string> CopyBranchStatus(int FromBranch, int ToBranch)
        {
            return _workOrderRepo.CopyBranchStatus(FromBranch, ToBranch);
        }
        public Task<BranchDTO> GetBranchIDByUsername(string userName)
        {
            return _workOrderRepo.GetBranchIDByUsername(userName);
        }
        public Task<string> UpdateUsageInvoicePaymentStatus(UsageInvoicePaymentParam parms)
        {

            return _workOrderRepo.UpdateUsageInvoicePaymentStatus(parms);

        }
        public Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoicesByBranch(int BranchId)
        {
            return _workOrderRepo.GetUsageInvoicesByBranch(BranchId);
        }
        public Task<IEnumerable<InvoicePaymentModel>> GetInvoicePayments(int BranchId)
        {
            return _workOrderRepo.GetInvoicePayments(BranchId);
        }
        public Task<string> UpdatePaymentStatus(InvoicePaymentParam parm)
        {
            return _workOrderRepo.UpdatePaymentStatus(parm);
        }
        public Task<string> UpdateMonthlyCreditLimit(int branchId, int MonthlyCreditLimit)
        {
            return _workOrderRepo.UpdateMonthlyCreditLimit(branchId, MonthlyCreditLimit);
        }
        public Task<string> DeleteInvoicePayment(StaffDeleteModel parm)
        {
            return _workOrderRepo.DeleteInvoicePayment(parm);
        }

        public Task<PaymentDetailsModel> GetPaymentDetailsByBranch(BranchModel parm)
        {
            return _workOrderRepo.GetPaymentDetailsByBranch(parm);
        }
        public Task<IEnumerable<PaymentDetailsModel>> GetPaymentDetailsForAllBranch()
        {
            return _workOrderRepo.GetPaymentDetailsForAllBranch();
        }
        public Task<string> GetShopOutStandingAmountForUpdatingDifferenceAmount(int BranchId)
        {
            return _workOrderRepo.GetShopOutStandingAmountForUpdatingDifferenceAmount(BranchId);
        }
        public Task<IEnumerable<ShopOutstandingCheckModel>> GetShopOutStandingAmountForCheck(int BranchId)
        {
            return _workOrderRepo.GetShopOutStandingAmountForCheck(BranchId);
        }
        public Task<string> SaveSMSLog(int BranchId, string Mobile, string Message, bool Sent, string JobNumber, string MessageType)
        {
            return _workOrderRepo.SaveSMSLog(BranchId, Mobile, Message, Sent, JobNumber, MessageType);
        }
        public Task<string> ChangePaymentBanner(PaymentBannerModel parm)
        {
            return _workOrderRepo.ChangePaymentBanner(parm);
        }
        public Task<string> UpdateDifferentStatusesByType(UpdatingStatusTypeParam parm)
        {
            return _workOrderRepo.UpdateDifferentStatusesByType(parm);
        }
        public async Task<UserWiseVersionModel> GetBranchStatus(int BranchId)
        {
            UserWiseVersionModel versionModel = new UserWiseVersionModel();
            versionModel = await _workOrderRepo.GetBranchStatus(BranchId);
            return versionModel;

            //Task<string> GetUserWiseAppVersion(int UserID)
        }

        public Task<string> InsertOrUpdateServicelistDataFromSalesPOS(ServicelistDataParam parm)
        {
            return _workOrderRepo.InsertOrUpdateServicelistDataFromSalesPOS(parm);
        }

        public Task<int> GetBranchIdUsingSellerUUID(string UUId)
        {
            return _workOrderRepo.GetBranchIdUsingSellerUUID(UUId);
        }
        public Task<string> UpdateSalesPosOrderId(int WorkOrderId, string SalesPosOrderId)
        {
            return _workOrderRepo.UpdateSalesPosOrderId(WorkOrderId, SalesPosOrderId);
        }
        public Task<string> UpdatePaymentStatusByIdForPos(int workOrderId, string paymentStatus, int updatedBy)
        {
            return _workOrderRepo.UpdatePaymentStatusByIdForPos(workOrderId, paymentStatus, updatedBy);
        }
        #endregion

        #region Usermanagement
        public Task<string> InsertUserWiseJobCost(JobCostParams parms)
        {
            UserJobCostParams costParam = GetUserWiseJobCost(parms);
            return _workOrderRepo.InsertUserWiseJobCost(costParam);
        }
        public Task<string> UpdateUserWiseJobCost(List<UserJobParamsForUpdate> parms)
        {
            UserJobCostParams costParam = GetUserWiseJobCostForUpdate(parms);
            return _workOrderRepo.UpdateUserWiseJobCost(costParam);
        }

        public Task<string> UpdateUserJobCost(List<UserJobParamsForUpdate> parms)
        {
            UserJobCostParams costParam = GetUserJobCost(parms);
            return _workOrderRepo.UpdateUserJobCost(costParam);
        }
        public async Task<IEnumerable<UserWiseTotalJobCostModel>> GetUserWiseJobCost(BranchDateParam parms)
        {
            IEnumerable<UserWiseTotalJobCostModel> jobModelList = await _workOrderRepo.GetUserWiseJobCost(parms);
            return jobModelList;

        }
        private UserJobCostParams GetUserWiseJobCost(JobCostParams parms)
        {
            UserJobCostParams returnObj = new UserJobCostParams();
            List<JobCostModel> costList = new List<JobCostModel>();
            DataTable JobCostDt = new DataTable();
            DateTime indianTime = DateTime.Now;
            JobCostDt.TableName = "jobCost";
            JobCostDt.Columns.Add("ID");
            JobCostDt.Columns.Add("UserID");
            JobCostDt.Columns.Add("JobID");
            JobCostDt.Columns.Add("JobCost");
            JobCostDt.Columns.Add("CreatedBy");
            JobCostDt.Columns.Add("CreatedOn");
            JobCostDt.Columns.Add("BranchID");
            int i = 1;
            foreach (UserWiseJobParams job in parms.userJobCost)
            {
                JobCostModel cost = new JobCostModel();
                cost.JobCost = job.JobCost;
                cost.JobID = parms.JobID;
                cost.UserID = job.UserID;
                DataRow JobCostDr = JobCostDt.NewRow();
                JobCostDr["ID"] = i;
                JobCostDr["UserID"] = job.UserID;
                JobCostDr["JobID"] = parms.JobID;
                JobCostDr["JobCost"] = job.JobCost;
                JobCostDr["CreatedBy"] = parms.BranchID;

                JobCostDr["CreatedOn"] = indianTime;
                JobCostDr["BranchID"] = parms.BranchID;
                i++;
                JobCostDt.Rows.Add(JobCostDr);
                costList.Add(cost);
            }
            returnObj.jobsList = JobCostDt;
            returnObj.JobsListJson = JsonConvert.SerializeObject(costList);
            returnObj.WorkDescription = parms.WorkDescription;
            returnObj.CustomerDescription = parms.CustomerDescription;
            returnObj.ServiceCost = parms.ServiceCost;
            returnObj.UpdatedBy = parms.UpdatedBy;
            returnObj.UpdatedOn = indianTime;
            return returnObj;
        }

        private UserJobCostParams GetUserJobCost(List<UserJobParamsForUpdate> parms)
        {
            UserJobCostParams returnObj = new UserJobCostParams();
            List<JobCostModel> costList = new List<JobCostModel>();
            DataTable JobCostDt = new DataTable();
            JobCostDt.TableName = "jobCost";
            JobCostDt.Columns.Add("ID");
            JobCostDt.Columns.Add("UserID");
            JobCostDt.Columns.Add("JobID");
            JobCostDt.Columns.Add("JobCost");
            JobCostDt.Columns.Add("UpdatedBy");
            JobCostDt.Columns.Add("UpdatedOn");

            int i = 1;
            foreach (UserJobParamsForUpdate job in parms)
            {
                JobCostModel cost = new JobCostModel();
                cost.JobCost = job.JobCost;
                cost.JobID = job.JobID;
                cost.UserID = job.UserID;
                DataRow JobCostDr = JobCostDt.NewRow();
                JobCostDr["ID"] = i;
                JobCostDr["UserID"] = job.UserID;
                JobCostDr["JobID"] = job.JobID;
                JobCostDr["JobCost"] = job.JobCost;
                JobCostDr["UpdatedBy"] = job.UpdatedBy;
                DateTime indianTime = DateTime.Now;
                JobCostDr["UpdatedOn"] = indianTime;

                i++;
                JobCostDt.Rows.Add(JobCostDr);
                costList.Add(cost);
            }
            returnObj.jobsList = JobCostDt;
            returnObj.JobsListJson = JsonConvert.SerializeObject(costList);
            return returnObj;
        }
        private UserJobCostParams GetUserWiseJobCostForUpdate(List<UserJobParamsForUpdate> parms)
        {
            UserJobCostParams returnObj = new UserJobCostParams();
            List<JobCostModel> costList = new List<JobCostModel>();
            DataTable JobCostDt = new DataTable();
            JobCostDt.TableName = "jobCost";
            JobCostDt.Columns.Add("ID");
            JobCostDt.Columns.Add("UserID");
            JobCostDt.Columns.Add("JobID");
            JobCostDt.Columns.Add("JobCost");
            JobCostDt.Columns.Add("UpdatedBy");
            JobCostDt.Columns.Add("JobType");

            JobCostDt.Columns.Add("UpdatedOn");
            JobCostDt.Columns.Add("BranchID");
            int i = 1;
            foreach (UserJobParamsForUpdate job in parms)
            {
                JobCostModel cost = new JobCostModel();
                cost.JobCost = job.JobCost;
                cost.JobID = job.JobID;
                cost.UserID = job.UserID;
                DataRow JobCostDr = JobCostDt.NewRow();
                JobCostDr["ID"] = i;
                JobCostDr["UserID"] = job.UserID;
                JobCostDr["JobID"] = job.JobID;
                JobCostDr["JobCost"] = job.JobCost;
                JobCostDr["UpdatedBy"] = job.UpdatedBy;
                JobCostDr["JobType"] = job.JobType;
                DateTime indianTime = DateTime.Now;
                JobCostDr["UpdatedOn"] = indianTime;
                JobCostDr["BranchID"] = job.BranchID;
                i++;
                JobCostDt.Rows.Add(JobCostDr);
                if (job.JobType != "Deleted")
                {
                    costList.Add(cost);
                }
            }
            returnObj.jobsList = JobCostDt;
            returnObj.JobsListJson = JsonConvert.SerializeObject(costList);
            return returnObj;
        }
        public async Task<IEnumerable<UserWiseJobModel>> GetUserWiseJobList(UserIDParam parms)
        {
            IEnumerable<UserWiseJobModel> jobModelList = await _workOrderRepo.GetUserWiseJobList(parms);
            return jobModelList;

        }
        public Task<IEnumerable<BannerImagesModel>> GetBannerImages(BannerParams parms)
        {

            return _workOrderRepo.GetBannerImages(parms);

        }


        #endregion

        #region Subscription Related
        public async Task<IEnumerable<SubscribedFeaturesModel>> GetSubscriptionDataByBranchId(int branchId)
        {
            return await _workOrderRepo.GetSubscriptionDataByBranchId(branchId);
        }
        public async Task<string> UpdateUsageForSubscription(UsageParam usageParm)
        {

            IEnumerable<SubscribedFeaturesModel> subscribedFeaturesModels = await _workOrderRepo.GetSubscriptionDataByBranchId(usageParm.BranchId);
            SubscribedFeaturesModel subscribedFeaturesModel = subscribedFeaturesModels.Where(e => e.feature == usageParm.SubscriptionName).FirstOrDefault();
            if (subscribedFeaturesModel.value != null && subscribedFeaturesModel.value)
            {
                return await _workOrderRepo.UpdateUsageForSubscription(usageParm);
            }
            else
            {
                return GeneralDTO.FailedMessage;
            }
        }
        public async Task<IEnumerable<ThirdPartyBillingUsageDetailsParm>> GetUsageDetailsBranchId(int branchId, string subscriptionForMonth)
        {
            return await _workOrderRepo.GetUsageDetailsBranchId(branchId, subscriptionForMonth);
        }

        public async Task<string> UpdateMonthlyUsageForSubscripion(UsageParam usageParm)
        {
            return await _workOrderRepo.UpdateMonthlyUsageForSubscripion(usageParm);
        }

        public async Task<bool> CheckIfBillGeneratedForCurrentMonth(string billForMonth)
        {
            return await _workOrderRepo.CheckIfBillGeneratedForCurrentMonth(billForMonth);
        }

        public async Task<IEnumerable<ServicenearBillModel>> GetBillsByBranchId(int branchId)
        {
            return await _workOrderRepo.GetBillsByBranchId(branchId);
        }
        public async Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderIDsForBulkUpdate(string fromWorkStatus, int branchId)
        {
            return await _workOrderRepo.GetWorkOrderIDsForBulkUpdate(fromWorkStatus, branchId);
        }
        #endregion region

        #region Whatsapp Api Integration
        public async Task<WhatsAppApiTemplateParams> GetWhatsAppSettings(int BranchId)
        {
            return await _workOrderRepo.GetWhatsAppSettings(BranchId);
        }


        #endregion


    }
}
