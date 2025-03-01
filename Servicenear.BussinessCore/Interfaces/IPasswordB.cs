
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IPasswordB
    {
        Task<string> GenerateOtpUser(string phoneNumber);
        Task<ResponseObj> ResetPassword(ResetPassword reset);
        Task<ResponseObj> ResetAdminUserPassword(ResetAdminUserParam resetRequest);
        Task<ServicenearUsageBillModel> GetBillDetailsByBranch(BranchParms parm);
        Task<string> InsertIncomingApiLog(string callBackUrl, string requestData, string responseData, string apiType, string methodName);
        Task<string> InsertSubscriptionPaymentRequest(SubscriptionPaymentRquestParam parm);
        Task<ResponseObj> UpdatePaymentVerifiedStatus(string RazorpayPaymentLinkId, int branchId);
        Task<IEnumerable<PaymentStatusCheckParam>> GetAllPaymentsNotVerifies();
    }
}
