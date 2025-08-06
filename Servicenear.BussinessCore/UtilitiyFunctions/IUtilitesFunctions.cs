using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.UtilitiyFunctions
{
    public interface IUtilitesFunctions
    {
        #region UtilityMethods
        string GetLongUrl(string otp, string ApplicationUrl);
        string GenerateAuthParams(string sellerName, string sellerUnique, string sellerContact, string sellerSalt);
        string GenerateSHA256Hash(string input);
        string CreateRandomPassword(int passwordLength);
        Task<object> CallThirdPartyApis(ThirdPartyApiCallParam thirdPartyApiCallParam);
        Task<ThirdPartyBranchDetailsModel> GetThirdPartyIdForPayment(int branchId);
        Task<int> GetBranchIdBySellerUnique(string sellerUnique);
        Task<SellerAuthParam> GetSellerAuthDetails(int branchId);
        Task<object> ConvertThirdPartyObject(object responseObj);
        //Task<object> CallWhatsAppApi(string baseUrl, int BranchId, string templateFor, dynamic whatsAppApiParams,
        //  int userID, string customerName, string customerContact);


        #endregion
    }
}
