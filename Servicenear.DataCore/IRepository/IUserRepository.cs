using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IUserRepository
    {
        Task<ResponseObj> ResetPassword(ResetPassword resetRequest);
        Task<ResponseObj> ResetAdminUserPassword(ResetAdminUserParam resetRequest);
        Task<ServicenearUsageBillModel> GetBillDetailsByBranch(BranchParms parm);
        Task<string> InsertIncomingApiLog(string callBackUrl, string requestData, string responseData, string apiType, string methodName);

        Task<string> InsertSubscriptionPaymentRequest(SubscriptionPaymentRquestParam parm);
        Task<ResponseObj> UpdatePaymentVerifiedStatus(string RazorpayPaymentLinkId, int branchId);

        Task<IEnumerable<PaymentStatusCheckParam>> GetAllPaymentsNotVerifies();
        Task<ThirdPartyBranchDetailsModel> GetThirdPartyIdForPayment(int branchId);
        Task<int> GetBranchIdBySellerUnique(string sellerUnique);
        Task<SellerAuthParam> GetSellerAuthDetails(int branchId);
        Task<string> getSalesPosIdByUserId(int userId);
        Task<string> getStaffNameById(int userId);
    }
}