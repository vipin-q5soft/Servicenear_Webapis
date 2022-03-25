
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IAccountRepositroy
    {
        Task<IEnumerable<NotPaidWorkOrderModel>> GetNotPaidWorkOrders(int parm);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForReciept(int BranchID, int ParentBranchID);
        Task<IEnumerable<LedgerModel>> GetAccountsLedgersByBranch(BranchParms parm);
        Task<string> ManageAccountLedger(LedgerParams ledgerParms);
        Task<LedgerModel> GetAccountsLedgerByID(AccountsLedgerIDParam parm);
        Task<string> ManageAccountsEntry(AccountsEntryParam ledgerParms);
        Task<IEnumerable<AccountsEntryModel>> GetAccountsEntries(BranchParms parm);
        Task<AccountsEntryModel> GetAccountsEntriyByID(AccountEntryIDParam parm);
        Task<string> ManageInvoiceEntry(AccountsInvoiceParams invoiceParams);
        Task<string> ManageRecieptEntry(AccountsRecieptParams invoiceParams);
        Task<OutStandingAndIncomeModel> GetOutStatdingAndIncome(SearchParms Params);
        Task<string> UpdateInvoiceOrders(string JobIDs, int UpdatedBy);
        Task<string> UpdateRecieptOrders(List<JobDetailsModel> JobIDDetails, int UpdatedBy);
        Task<IEnumerable<IncomeListModel>> GetIncomeList(SearchParms parms);
        Task<IEnumerable<OutStandingList>> GetOutStandingList(int BranchID);
        Task<OutStandingAndIncomeModel> GetShopOutstandingAndPaid( int shopId);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetShopOutstandingList( int shopId);
        Task<string> GetWorkCodes(string workId);
        Task<string> GetOutStandingAmount(int BranchID, int ShopID);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetIncomeJobsList(string JobIds, int BranchID);
        Task<IEnumerable<ShopOutstandingList>> GetShopOutStandingJobsList(int ShopID);
        Task<IEnumerable<ShopPaymentModel>> GetPaymentDetailsForShop(SearchParms parms);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForShopReceived(int BranchID);
        Task<IEnumerable<MonthlyOrderModel>> GetMonthlyOrderReport(int BranchID);
    }
}
