using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IWorkOrderRepository
    {
        #region Job Related Methods
        Task<string> InsertWorkOrderWithBranchType(WorkOrderParms workOrderModel, string PassCode);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(DateTime Today, int BranchID);
        Task<BranchWorkTotalCountModel> GetTotalCountAndTodaysTotal(string BranchNatureType);
        Task<IEnumerable<BranchWorkCountModel>> GetBranchWorkOrderCount(string BranchType);
        Task<IEnumerable<BranchWorkCountModel>> GetSCList();
        Task<IEnumerable<ShopMaster>> GetShopNames();
        Task<IEnumerable<ModelMaster>> GetPhoneModelNames(string BranchType);
        Task<BranchValidationModel> GetBranchCredentials(BranchParms Params);
        Task<WorkDetailModelForSMS> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm workOrderModel);
        Task<BranchCustomerCareForSMS> GetBranchCustomerCare(int branchParam);
        Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderBYID(WorkOrderEditParms parms);
        Task<WorkOrderEditDTO> GetWorkOrderWithoutTrackBYID(int workId);
        Task<UserWiseVersionModel> GetUserStatus(int UserID);
        Task<string> GetServicePayment(WorkOrderEditParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrders(SearchParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrders(CheckDateParam parms);
        Task<IEnumerable<WorkOrderPaymentModel>> GetWorkOrdersWithPayment(SearchParms parms);
        Task<int> GetWorkOrdersTotalCountWithPayment(SearchParms parms);
        Task<DeviceTypeModel> GetUserWiseAppVersion(int UserID);
        Task<int> GetWorkOrdersTotalCount(SearchParms parms);
        Task<int> GetWorkOrdersTotalCount(CheckDateParam parms);
        Task<bool> GetOfflineStatus(int UserID);
        Task<PrintEnabledSettings> GetPrinterSettings(BranchParms parms);
        Task<string> UpdatePrintSettings(PrintSettingUpdateModel parms);
        Task<IEnumerable<StatusCountModel>> GetWorkOrderCount(SearchParms parms);
        Task<IEnumerable<StatusCountModel>> GetWorkOrderCountByUser(SearchParms parms);
        Task<IEnumerable<TodayUpdatesModel>> GetTodayUpdates(TodayUpdatesParam parms);
        Task<string> GetPreviousStatus(string workCode);
        Task<IEnumerable<ManufactureMaster>> GetPhoneNames(string BranchType);
        Task<int> GetWorkOrdersTotalCountForSuperAdmin(SearchParms parms);
        Task<IEnumerable<WorkOrderModel>> GetWorkOrdersForSuperAdmin(SearchParms parms);
        Task<int> CheckAPI();
        Task<IEnumerable<ChangesOnlyModel>> GetChangesOfWorkOrder(WorkOrderEditParms workorderModel);
        Task<IEnumerable<StatusModel>> GetStatusList(int branchId,string userType);
        Task<string> GetStatusListForiNtegration(int branchId);
        Task<IEnumerable<BranchDTO>> GetBranchesUnderCompany(BranchParms parm);
        Task<string> UpdateWorkOrderByBranchType(WorkEditDTO workOrderModel);
        Task<IEnumerable<InsertShop>> GetAllUserShops(int userId);
        Task<IEnumerable<BranchUserModel>> GetBranchUsers(BranchModel branch);
        Task<MessageParams> GetPasscodeByWorkId(long WorkId);
        Task<IEnumerable<DeviceTypeMaster>> GetDeviceTypes(string BranchType);
        Task<IEnumerable<StatusModel>> GetShopVisibleStatusesAPI(BranchParms parms);
        Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoices(string FromDate, string ToDate);
        Task<IEnumerable<BranchPdfModel>> GetBillableBranchesByBillDate(string FromDate, string ToDate);
        Task<string> GenerateBillBasedOnSubscriptionForInvoice(string FromDate, string ToDate, int BranchId);
        Task<ExpressJobReturnModel> SaveExpressWorkOrder(ExpressJobDTO workOrderModel, string PassCode);
        Task<ExpressJobReturnModel> SaveExpressWorkOrderByBranchType(ExpressJobDTO workOrderModel, string PassCode);
        Task<int> GetBranchIdOfUser(UserIDParam parms);
        Task<int> GetAuthResult(AnalyserParams Params);
        Task<WorkOrderHistory> GetWorkOrderHistory(int workOrderId);
        Task<IEnumerable<PollutionSMSModel>> GetWorkOrdersForPollutionSMS(PollutionParam parms);
        Task<int> UpdateReminderStatus(int PollutionID);
        Task<string> DeleteAllWorksByBranch(DeleteOrderModel parm);
        Task<IEnumerable<ServicePaymentModel>> GetPaymentData(SearchParms parms);
        Task<IEnumerable<WorkOrderModelPDF>> GetWorkOrdersForPdfExport(PDFExportModel parms, DateTime FromDate, DateTime ToDate);
        Task<UserModel> GetUserDetails(int BranchID);
        Task<IEnumerable<CustomerMobileDetails>> GetBranchWiseCustomerDetails(BranchParms BranchParms);
        Task<IEnumerable<AnalysticsModel>> AnalyticsForInvoice(AnalysticsParam parm);
        Task<IEnumerable<ShopOutstandingAmountModel>> GetShopOutstandingAmount(int BranchId);
        Task<int> CorrectDataOfShopForAccounts(CorrectShopLedgerAccountsModel parm);
        Task<string> CopyBranchStatus(int FromBranch, int ToBranch);
        Task<BranchDTO> GetBranchIDByUsername(string userName);
        Task<IEnumerable<UsageInvoiceModel>> GetUsageInvoicesByBranch(int BranchId);
        Task<IEnumerable<InvoicePaymentModel>> GetInvoicePayments(int BranchId);
        Task<string> UpdatePaymentStatus(InvoicePaymentParam parm);
        Task<string> UpdateMonthlyCreditLimit(int branchId, int MonthlyCreditLimit);
        Task<string> DeleteInvoicePayment(StaffDeleteModel parm);
        Task<PaymentDetailsModel> GetPaymentDetailsByBranch(BranchModel parm);
        Task<IEnumerable<PaymentDetailsModel>> GetPaymentDetailsForAllBranch();
        Task<string> GetShopOutStandingAmountForUpdatingDifferenceAmount(int BranchID);
        Task<IEnumerable<ShopOutstandingCheckModel>> GetShopOutStandingAmountForCheck(int BranchID);
        Task<string> SaveSMSLog(int BranchId, string Mobile, string Message, bool Sent, string JobNumber, string MessageType);
        Task<string> ChangePaymentBanner(PaymentBannerModel parm);
        Task<string> UpdateDifferentStatusesByType(UpdatingStatusTypeParam parm);
        Task<UserWiseVersionModel> GetBranchStatus(int BranchId);
        Task<string> InsertOrUpdateServicelistDataFromSalesPOS(ServicelistDataParam parm);
        Task<int> GetBranchIdUsingSellerUUID(string UUId);
        Task<string> UpdateSalesPosOrderId(int WorkOrderId, string SalesPosOrderId);
        Task<string> UpdatePaymentStatusByIdForPos(int workOrderId, string paymentStatus, int updatedBy);
        #endregion

        #region Usermanagement 
        Task<string> InsertUserWiseJobCost(UserJobCostParams parm);
        Task<string> UpdateUserWiseJobCost(UserJobCostParams parm);
        Task<IEnumerable<UserWiseJobModel>> GetUserWiseJobList(UserIDParam parm);
        Task<IEnumerable<UserWiseTotalJobCostModel>> GetUserWiseJobCost(BranchDateParam Parm);
        Task<string> UpdateUserJobCost(UserJobCostParams parm);
        Task<IEnumerable<BannerImagesModel>> GetBannerImages(BannerParams Params);
        Task<string> UpdateUsageInvoicePaymentStatus(UsageInvoicePaymentParam parm);


        #endregion
        #region Subscription Related
        Task<IEnumerable<SubscribedFeaturesModel>> GetSubscriptionDataByBranchId(int branchId);
        Task<string> UpdateUsageForSubscription(UsageParam usageParm);
        Task<IEnumerable<ThirdPartyBillingUsageDetailsParm>> GetUsageDetailsBranchId(int branchId, string subscriptionForMonth);
        Task<string> UpdateMonthlyUsageForSubscripion(UsageParam usageParm);
        Task<bool> CheckIfBillGeneratedForCurrentMonth(string billForMonth);
        Task<IEnumerable<ServicenearBillModel>> GetBillsByBranchId(int branchId);

        Task<IEnumerable<WorkOrderEditDTO>> GetWorkOrderIDsForBulkUpdate(string fromWorkStatus, int branchId);
        //Task<IEnumerable<UsageDetailsParmForThirdPartyBilling>> GetUsageDetailsBranchId(int branchId, string subscriptionForMonth);
        #endregion region

        #region Whatsapp Api Integration
        Task<WhatsAppApiTemplateParams> GetWhatsAppSettings(int BranchId);
        #endregion



    }
}
