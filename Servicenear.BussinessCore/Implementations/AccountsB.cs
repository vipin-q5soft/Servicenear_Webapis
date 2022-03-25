
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class AccountsB : IAccountsB
    {
        readonly IAccountRepositroy _accountsRepo;
        //   private static TimeZoneInfo Indian_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        //public AccountsB()
        //{


        //}
        public AccountsB(IAccountRepositroy accountsRepository)
        {
            _accountsRepo = accountsRepository;

        }
        public Task<IEnumerable<NotPaidWorkOrderModel>> GetNotPaidWorkOrders(int Param)
        {

            return _accountsRepo.GetNotPaidWorkOrders(Param);
        }
       
        public Task<IEnumerable<LedgerModel>> GetAccountsLedgersByBranch(BranchParms Param)
        {
            return _accountsRepo.GetAccountsLedgersByBranch(Param);
        }
        public Task<LedgerModel> GetAccountsLedgerByID(AccountsLedgerIDParam Param)
        {
            return _accountsRepo.GetAccountsLedgerByID(Param);
        }
        public Task<string> ManageAccountLedger(LedgerParams Param)
        {
            return _accountsRepo.ManageAccountLedger(Param);
        }
        public Task<string> ManageAccountsEntry(AccountsEntryParam Param)
        {
            return _accountsRepo.ManageAccountsEntry(Param);
        }
        public Task<IEnumerable<AccountsEntryModel>> GetAccountsEntries(BranchParms Param)
        {
            return _accountsRepo.GetAccountsEntries(Param);
        }
        public Task<AccountsEntryModel> GetAccountsEntriyByID(AccountEntryIDParam Param)
        {
            return _accountsRepo.GetAccountsEntriyByID(Param);
        }
        public Task<string> ManageInvoiceEntry(AccountsInvoiceParams Param)
        {
            return _accountsRepo.ManageInvoiceEntry(Param);
        }
        public Task<string> ManageRecieptEntry(AccountsRecieptParams Param)
        {
            return _accountsRepo.ManageRecieptEntry(Param);
        }
        public Task<OutStandingAndIncomeModel> GetOutStatdingAndIncome(SearchParms Param)
        {
            return _accountsRepo.GetOutStatdingAndIncome(Param);
        }
        public Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForShopReceived(int BranchID)
        {
            return _accountsRepo.GetWorkOrdersForShopReceived(BranchID);
        }
        public Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForReciept(int BranchID, int ParentBranchID)
        {
            return _accountsRepo.GetWorkOrdersForReciept(BranchID, ParentBranchID);
        }
        public Task<string> UpdateInvoiceOrders(string JobIDs, int UpdatedBy)
        {
            return _accountsRepo.UpdateInvoiceOrders(JobIDs, UpdatedBy);
        }
        public Task<string> UpdateRecieptOrders(List<JobDetailsModel> JobIDDetails, int UpdatedBy)
        {
            return _accountsRepo.UpdateRecieptOrders(JobIDDetails, UpdatedBy);
        }
        public Task<IEnumerable<IncomeListModel>> GetIncomeList(SearchParms Param)
        {
            return _accountsRepo.GetIncomeList(Param);
        }
        public Task<IEnumerable<OutStandingList>> GetOutStandingList(int BranchID)
        {
            return _accountsRepo.GetOutStandingList(BranchID);
        }
        public Task<IEnumerable<NotPaidWorkOrderModel>> GetIncomeJobsList(string JobIDs, int BranchID)
        {

            return _accountsRepo.GetIncomeJobsList(JobIDs, BranchID);
        }
        public async Task<List<ShopOutstandingList>> GetShopOutStandingJobsList(int ShopID)
        {
            var result = await _accountsRepo.GetShopOutStandingJobsList(ShopID);
            List<ShopOutstandingList> outstandingList = new List<ShopOutstandingList>();
            foreach (ShopOutstandingList outstanding in result)
            {
                ShopOutstandingList outstandingObj = new ShopOutstandingList();
                if (outstandingList.Where(e => e.WorkCode == outstanding.WorkCode).Count() == 0)
                {
                    outstandingObj.AdvanceServiceCost = outstanding.AdvanceServiceCost;
                    outstandingObj.ContactPerson = outstanding.ContactPerson;
                    outstandingObj.CreatedOn = outstanding.CreatedOn;
                    outstandingObj.IMEI = outstanding.IMEI;
                    outstandingObj.Manufacture = outstanding.Manufacture;
                    outstandingObj.MaxServiceCost = outstanding.MaxServiceCost;
                    outstandingObj.ModelName = outstanding.ModelName;
                    outstandingObj.PartialPayment = outstanding.PartialPayment;
                    outstandingObj.PaymentStatus = outstanding.PaymentStatus;
                    outstandingObj.ServiceCost = outstanding.ServiceCost;
                    outstandingObj.ShopName = outstanding.ShopName;
                    outstandingObj.ShopReceivedDate = outstanding.ShopReceivedDate;
                    outstandingObj.StatusColour = outstanding.StatusColour;
                    outstandingObj.WorkDescription = outstanding.WorkDescription;
                    outstandingObj.WorkStatus = outstanding.WorkStatus;
                    outstandingObj.WorkCode = outstanding.WorkCode;
                    outstandingList.Add(outstandingObj);
                }
            }


            return outstandingList;
        }
        public Task<IEnumerable<ShopPaymentModel>> GetPaymentDetailsForShop(SearchParms Params)
        {
            return _accountsRepo.GetPaymentDetailsForShop(Params);
        }
        public Task<OutStandingAndIncomeModel> GetShopOutstandingAndPaid( int shopId)
        {
            return _accountsRepo.GetShopOutstandingAndPaid( shopId);
        }

        public Task<IEnumerable<NotPaidWorkOrderModel>> GetShopOutstandingList( int shopId)
        {
            return _accountsRepo.GetShopOutstandingList( shopId);
        }

        public Task<IEnumerable<MonthlyOrderModel>> GetMonthlyOrderReport(int shopId)
        {
            return _accountsRepo.GetMonthlyOrderReport(shopId);
        }
    }
}
