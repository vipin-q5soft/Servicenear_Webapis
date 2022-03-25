using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IAccountsB
    {
        Task<IEnumerable<NotPaidWorkOrderModel>> GetNotPaidWorkOrders(int Param);
        Task<IEnumerable<LedgerModel>> GetAccountsLedgersByBranch(BranchParms Param);
        Task<string> ManageAccountLedger(LedgerParams Param);
        Task<LedgerModel> GetAccountsLedgerByID(AccountsLedgerIDParam Param);
        Task<string> ManageAccountsEntry(AccountsEntryParam Param);
        Task<IEnumerable<AccountsEntryModel>> GetAccountsEntries(BranchParms Param);
        Task<AccountsEntryModel> GetAccountsEntriyByID(AccountEntryIDParam Param);
        Task<string> ManageInvoiceEntry(AccountsInvoiceParams Param);
        Task<string> ManageRecieptEntry(AccountsRecieptParams Param);
        Task<OutStandingAndIncomeModel> GetOutStatdingAndIncome(SearchParms Param);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForReciept(int BranchID, int ParentBranchID);
        Task<string> UpdateInvoiceOrders(string JobIDs, int UpdatedBy);
        Task<string> UpdateRecieptOrders(List<JobDetailsModel> JobIDDetails, int UpdatedBy);
        Task<IEnumerable<IncomeListModel>> GetIncomeList(SearchParms Param);
        Task<IEnumerable<OutStandingList>> GetOutStandingList(int BranchID);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetIncomeJobsList(string JobIDs, int BranchID);
        Task<List<ShopOutstandingList>> GetShopOutStandingJobsList(int ShopID);
        Task<IEnumerable<ShopPaymentModel>> GetPaymentDetailsForShop(SearchParms Params);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetWorkOrdersForShopReceived(int BranchID);
        Task<OutStandingAndIncomeModel> GetShopOutstandingAndPaid( int shopId);
        Task<IEnumerable<NotPaidWorkOrderModel>> GetShopOutstandingList( int shopId);
        Task<IEnumerable<MonthlyOrderModel>> GetMonthlyOrderReport(int shopId);
    }
}
