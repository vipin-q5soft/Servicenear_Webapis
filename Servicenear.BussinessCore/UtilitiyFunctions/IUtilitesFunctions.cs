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
        string GenerateAuthParams(string sellerName, string sellerUnique, string sellerContact, string sellerSalt,bool checkWithContact);
        string GenerateSHA256Hash(string input);
        string CreateRandomPassword(int passwordLength);
        Task<object> CallThirdPartyApis(ThirdPartyApiCallParam thirdPartyApiCallParam);
        Task<ThirdPartyBranchDetailsModel> GetThirdPartyIdForPayment(int branchId);
        Task<int> GetBranchIdBySellerUnique(string sellerUnique);
        Task<SellerAuthParam> GetSellerAuthDetails(int branchId);
        Task<object> ConvertThirdPartyObject(object responseObj);
        string GenerateBase64String(string input);
        string DecodeBase64String(string base64EncodedData);
        Task<string> getSalesPosIdByUserId(int userId);
        Task<string> getStaffNameById(int userId);
        //Task<object> CallWhatsAppApi(string baseUrl, int BranchId, string templateFor, dynamic whatsAppApiParams,
        //  int userID, string customerName, string customerContact);
        Task<object> registerUserForIntegration(ThirdPartyUserRegisterParam parm, int idForUpate, string AppSalt, string apiUrl);
        Task<string> registerSellerForIntegration(ThirdPartySellerRegistrationParam parm, int branchId, string AppSalt, string apiUrl);
        Task<string> TobeonlineIntegrationForBranch(ThirdPartySellerRegistrationParam parm, int branchId, string AppSalt, string apiUrl);
        string UpdateKeyInRemoteConfig(string originalJson, string key, string valueToAdd);

        #endregion
    }
}
