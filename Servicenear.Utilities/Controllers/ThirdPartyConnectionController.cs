using Business.Shared.Security;
using Business.Shared.sms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Servicenear.UtilitesApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ThirdPartyConnectionController : DomainBaseController
    {


        #region Ctor

        readonly IConfiguration configuration;
        readonly IUtilitesFunctions _utilitesFunctions;
        readonly IWorkOrderB _workOrderB;
        readonly IStaffB _staffB;
        public ThirdPartyConnectionController(IConfiguration config, IUtilitesFunctions utilitesFunctions, IWorkOrderB workOrderB, IStaffB staffB) : base(config)
        {
            configuration = config;
            _utilitesFunctions = utilitesFunctions;
            _workOrderB = workOrderB;
            _staffB = staffB;
        }
        #endregion

        //[HttpPost]
        //public async Task<IActionResult> RegisterUserForIntegration(UserParamForIntegration parm)
        //{
        //    UserParam userParam = UtilitesFunctions.CallThirdPartyApis();
        //    if (await _commonB.isSellerAuthenticated(parm))
        //        return await WrapSingleResult(() => _userB.AddUserWithReturn(userParam, "user"));
        //    else
        //        return Unauthorized();
        //}

        //[HttpPost]
        //public async Task<IActionResult> CreateOrderForIntegration(AddOrderForIntegrationParam parm)
        //{


        //    return await WrapSingleResult(() => CreateOrderForIntegrationMethod(parm));


        //}

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentReferenceDetails(ThirdPartyBillingPaymentDetailsParam parm)
        {

            return await WrapSingleResult(() => getOrderPaymentReferenceDetails(parm));
        }

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentList(ThirdPartyBillingPaymentSearchParam parm)
        {

            return await WrapSingleResult(() => getOrderPaymentList(parm));
        }

        [HttpPost]
        public async Task<IActionResult> GetOrderList(PaymentSearchParamForThirdPartyBilling parm)
        {
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderList");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderList";
            thirdPartyApiCallParam.CreatedBy = parm.UserID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));

        }




        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentDetails(ThirdPartyBillingPaymentSearchParam parm)
        {

            return await WrapSingleResult(() => getOrderPaymentDetails(parm));
        }

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentDetailsByID(ThirdPartyBillingIdParam parm)
        {
            return await WrapSingleResult(() => getOrderPaymentDetailsByID(parm));
        }

        [HttpPost]
        public async Task<IActionResult> GetThirdPartyTempKeyForLogin(BillPaymentParamForThirdPartyBilling parm)
        {


            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            parm.UserId = parm.UserId;
            parm.TempAuthKey = parm.TempAuthKey;


            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetThirdPartyTempKeyForLogin");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetThirdPartyTempKeyForLogin";
            thirdPartyApiCallParam.CreatedBy = parm.UserId;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));
        }

        [HttpPost]
        public async Task<IActionResult> GetBillDetailsByOrderId(BillPaymentParamForThirdPartyBilling parm)
        {
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");

            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderDetailsByOrderId");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderDetailsByOrderId";
            thirdPartyApiCallParam.CreatedBy = parm.UserId;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));
        }

        [HttpPost]
        public async Task<IActionResult> CreateBillBySubscriptionForBranch()
        {
            return await WrapSingleResult(() => CreateOrderForIntegration());
        }

        [HttpPost]
        public async Task<IActionResult> TobeonlineIntegrationForBranch(BranchIdParam branchData)
        {
            ThirdPartySellerRegistrationParam thirdPartySellerRegistrationParam = await _staffB.GetBranchDataForTobeOnlineIntegration(branchData.BranchId);
            thirdPartySellerRegistrationParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            thirdPartySellerRegistrationParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            thirdPartySellerRegistrationParam.StatusListJson = await _workOrderB.GetStatusListForiNtegration(branchData.BranchId);
            thirdPartySellerRegistrationParam.SellerUUID= configuration.GetSection("AppSettings").GetValue<string>("SellerUUID");
            string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("ServicenearSellerMigration");
            string result = await _utilitesFunctions.TobeonlineIntegrationForBranch(thirdPartySellerRegistrationParam, branchData.BranchId, appSalt, apiUrl);
            if (result != GeneralDTO.SuccessMessage && result !=GeneralDTO.FailedMessage)
            {
                bool UpdateRemoteConfig = configuration.GetSection("AppSettings").GetValue<bool>("UpdateRemoteConfig");
                if (UpdateRemoteConfig)
                {
                    await UpdateIdToRemoteConfigForPosActivation(branchData.BranchId.ToString());
                }
            }

            return WrapSingleResult(() => result);
        }



        [HttpPost]
        public async Task<IActionResult> RegisterSellerForIntegration(BranchDataForIntegrationParam branchData)
        {
            ThirdPartySellerRegistrationParam thirdPartySellerRegistrationParam = await _staffB.GetBranchAndUserDetailsForSellerRegistration(branchData.BranchId);
            string sellerUUID = "";
            string sellerResult;
            if (!branchData.SkipSellerRegistration)
            {
                thirdPartySellerRegistrationParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
                thirdPartySellerRegistrationParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
                thirdPartySellerRegistrationParam.StatusListJson = await _workOrderB.GetStatusListForiNtegration(branchData.BranchId);
                string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
                string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterSellerForIntegration");
                string result = await _utilitesFunctions.registerSellerForIntegration(thirdPartySellerRegistrationParam, branchData.BranchId, appSalt, apiUrl);

                if (result != GeneralDTO.FailedMessage)
                {
                    sellerUUID = result;
                }
            }
            else
            {
                sellerUUID = branchData.SellerUUID;
            }
            if (!branchData.SkipUserRegistration)
            {
                IEnumerable<UserIdIntegrationModel> userIDParams = await _staffB.GetBranchUsersForIntegration(branchData.BranchId);
                foreach (var user in userIDParams)
                {
                    //ThirdPartyUserRegisterParam thirdPartyUserRegisterParam = await _staffB.GetUserDetailsForUserRegistrationForSeller(user);
                    ThirdPartyUserRegisterParam thirdPartyUserRegisterParam = new ThirdPartyUserRegisterParam();
                    thirdPartyUserRegisterParam.SellerUUID = sellerUUID;
                    thirdPartyUserRegisterParam.UserType = "staff";
                    thirdPartyUserRegisterParam.FirstName = user.FirstName;
                    thirdPartyUserRegisterParam.MobileNo = user.MobileNo;
                    thirdPartyUserRegisterParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
                    thirdPartyUserRegisterParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
                    string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
                    string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
                    await _utilitesFunctions.registerUserForIntegration(thirdPartyUserRegisterParam, user.UserID, appSalt, apiUrl);
                }
            }
            if (!branchData.SkipShopRegistration)
            {
                IEnumerable<InsertShop> shopData = await _staffB.GetAllShopsOfBranch(branchData.BranchId);
                foreach (InsertShop shop in shopData)
                {
                    ThirdPartyUserRegisterParam thirdPartyUserRegisterParam = new ThirdPartyUserRegisterParam();
                    thirdPartyUserRegisterParam.SellerUUID = sellerUUID;
                    thirdPartyUserRegisterParam.UserType = "shop";
                    thirdPartyUserRegisterParam.FirstName = shop.ShopName;
                    thirdPartyUserRegisterParam.MobileNo = shop.PhoneNumber;
                    thirdPartyUserRegisterParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
                    thirdPartyUserRegisterParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
                    string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
                    string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
                    await _utilitesFunctions.registerUserForIntegration(thirdPartyUserRegisterParam, shop.ID, appSalt, apiUrl);
                }
            }
            if (sellerUUID != "")
            {
                bool UpdateRemoteConfig = configuration.GetSection("AppSettings").GetValue<bool>("UpdateRemoteConfig");
                if (UpdateRemoteConfig)
                {
                    await UpdateIdToRemoteConfigForPosActivation(branchData.BranchId.ToString());
                }
            }

            return WrapSingleResult(() => GeneralDTO.SuccessMessage);
        }
        private async Task<string> UpdateIdToRemoteConfigForPosActivation(string BranchId)
        {
            try
            {

                string fileUrl = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigUrl");

                WebRequest request = HttpWebRequest.Create(fileUrl);

                WebResponse response = request.GetResponse();

                StreamReader reader = new StreamReader(response.GetResponseStream());

                string result = await reader.ReadToEndAsync();

                string filePath = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigPath");
                string updatedResult = _utilitesFunctions.UpdateKeyInRemoteConfig(result, "tobeonline_users", BranchId);
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch
                {

                }
                System.IO.File.WriteAllText(filePath, updatedResult);
                return GeneralDTO.SuccessMessage;

            }
            catch (Exception)
            {
                return GeneralDTO.FailedMessage;
            }
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUserForIntegration(UserIDParam userIDParam)
        {
            ThirdPartyUserRegisterParam thirdPartyUserRegisterParam = await _staffB.GetUserDetailsForUserRegistrationForSeller(userIDParam);

            thirdPartyUserRegisterParam.UserType = "staff";
            thirdPartyUserRegisterParam.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            thirdPartyUserRegisterParam.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string appSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
            return await WrapSingleResult(() => _utilitesFunctions.registerUserForIntegration(thirdPartyUserRegisterParam, userIDParam.UserID, appSalt, apiUrl));
        }

        [HttpPost]
        public async Task<IActionResult> SaveIncomingAppsConnectedData(ConnectedDataParam parm, int BranchId)
        {
            SellerAuthParam sellerAuthParam = await _utilitesFunctions.GetSellerAuthDetails(BranchId);
            parm.SellerUnique = sellerAuthParam.SellerUnique;
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("SaveIncomingAppsConnectedData");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderList";
            thirdPartyApiCallParam.CreatedBy = Convert.ToInt32(parm.UserID);
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));

        }


        #region private methods

        private async Task<object> getOrderPaymentReferenceDetails(ThirdPartyBillingPaymentDetailsParam parm)
        {
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderPaymentReferenceDetails");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderPaymentReferenceDetails";
            thirdPartyApiCallParam.CreatedBy = parm.UserID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));
        }
        private async Task<object> getOrderPaymentList(ThirdPartyBillingPaymentSearchParam parm)
        {
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderPaymentList");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderPaymentList";
            thirdPartyApiCallParam.CreatedBy = parm.UserID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() => _utilitesFunctions.ConvertThirdPartyObject(result));
        }
        private async Task<object> getOrderPaymentDetails(ThirdPartyBillingPaymentSearchParam parm)
        {
            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderPaymentDetails");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderPaymentDetails";
            thirdPartyApiCallParam.CreatedBy = parm.UserID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);

            return await WrapSingleResult(() => UpdatePaymentStatus(result, parm.PaymentId));

        }
        private async Task<string> UpdatePaymentStatus(object responseObj, int PaymentId)

        {
            try
            {
                string returnMessage = GeneralDTO.FailedMessage;
                if (responseObj.ToString() != GeneralDTO.FailedMessage)
                {
                    JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
                    JsonElement root = doc.RootElement;
                    JsonElement responseData = root.GetProperty("ResponseData");
                    if (responseData.ValueKind != JsonValueKind.Null)
                    {
                        JsonElement orderPaymentReferenceDetailsModel = responseData.GetProperty("orderPaymentReferenceDetailsModel");
                        if (orderPaymentReferenceDetailsModel.ValueKind != JsonValueKind.Null)
                        {
                            JsonElement firstItem = orderPaymentReferenceDetailsModel[0]; // Get first element

                            object paymentStatus = (firstItem.GetProperty("PaymentStatus"));
                            if (paymentStatus.ToString().Equals(GeneralDTO.SuccessMessage))
                            {
                                await _staffB.UpdatePaymentStatusOfBill(PaymentId);
                            }
                            returnMessage = GeneralDTO.SuccessMessage;
                        }


                    }



                }

                return returnMessage;

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        private async Task<object> getOrderPaymentDetailsByID(ThirdPartyBillingIdParam parm)
        {

            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("GetOrderPaymentDetailsByID");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderPaymentDetailsByID";
            thirdPartyApiCallParam.CreatedBy = parm.UserID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return await WrapSingleResult(() =>
            _utilitesFunctions.ConvertThirdPartyObject(result));
        }
        private async Task<string> CreateOrderForIntegration()
        //BranchParamForThirdPartyBilling branchParamForThirdPartyBilling)
        {
            try
            {
                string billForMonth = DateTime.Now.ToString("MMMM") + DateTime.Now.ToString("yyyy");
                bool isBillGenerated = await _workOrderB.CheckIfBillGeneratedForCurrentMonth(billForMonth);
                if (isBillGenerated)
                {
                    return "Bill Already Generated For Current Month";
                }
                AddOrderForIntegrationParam parm = new AddOrderForIntegrationParam();

                IEnumerable<BranchIdParam> branchlist = await _staffB.GetBranchDetailsForBillGeneration();

                foreach (BranchIdParam branch in branchlist)
                {

                    ThirdPartyBranchDetailsModel branchDetailsModel = await _utilitesFunctions.GetThirdPartyIdForPayment(branch.BranchId);
                    if (!branchDetailsModel.IsShop)
                    {
                        UsageParam usageParam = new UsageParam();
                        usageParam.BranchId = branch.BranchId;
                        usageParam.SubscriptionForMonth = billForMonth;
                        usageParam.CreatedBy = 0;
                        await _workOrderB.UpdateMonthlyUsageForSubscripion(usageParam);
                        parm.CreatedBy = 0;
                        parm.CustomerContact = branchDetailsModel.ContactNo;
                        parm.CustomerName = branchDetailsModel.BranchName;
                        parm.UserId = branchDetailsModel.PaymentThirdPartyId;
                        List<CartParamThirdPartyBilling> orderDetails = new List<CartParamThirdPartyBilling>();

                        IEnumerable<ThirdPartyBillingUsageDetailsParm> usageDetailsParmForThirdPartyBillings = await _workOrderB.GetUsageDetailsBranchId(branch.BranchId, billForMonth);
                        foreach (var item in usageDetailsParmForThirdPartyBillings)
                        {
                            if (item.SubscriptionType == "Per Job" && (item.SubscriptionName == "Platform Charge" || usageDetailsParmForThirdPartyBillings.Count() == 1) && item.UsedCount <= 100)
                            {
                                CartParamThirdPartyBilling cartParamThirdPartyBilling = new CartParamThirdPartyBilling();
                                cartParamThirdPartyBilling.ProductID = Convert.ToInt32(configuration.GetSection("AppSettings").GetValue<string>("FixedPlatformChargeProductId"));
                                cartParamThirdPartyBilling.Quantity = 1;

                                cartParamThirdPartyBilling.UserID = branchDetailsModel.PaymentThirdPartyId;
                                orderDetails.Add(cartParamThirdPartyBilling);
                            }
                            else
                            {
                                CartParamThirdPartyBilling cartParamThirdPartyBilling = new CartParamThirdPartyBilling();
                                cartParamThirdPartyBilling.ProductID = item.ProductId;
                                cartParamThirdPartyBilling.Quantity = item.UsedCount;

                                cartParamThirdPartyBilling.UserID = branchDetailsModel.PaymentThirdPartyId;
                                orderDetails.Add(cartParamThirdPartyBilling);
                            }
                        }
                        if (orderDetails.Count > 0)
                        {


                            parm.orderDetails = orderDetails;
                            parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
                            parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
                            string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
                            parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
                            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("CreateOrderForIntegration");
                            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
                            thirdPartyApiCallParam.RequestObject = parm;
                            thirdPartyApiCallParam.ApiUrl = apiUrl;
                            thirdPartyApiCallParam.MethodType = "Post";
                            thirdPartyApiCallParam.requestCallFrom = "CreateOrderForIntegration";
                            thirdPartyApiCallParam.CreatedBy = parm.CreatedBy;
                            thirdPartyApiCallParam.auth = false;
                            thirdPartyApiCallParam.token = "";
                            thirdPartyApiCallParam.extraFormatStart = "";
                            thirdPartyApiCallParam.extraFormatEnd = "";
                            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
                            JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
                            JsonElement root = doc.RootElement;
                            string returnMessage = root.GetProperty("ResponseData").ToString();
                            if (returnMessage != GeneralDTO.FailedMessage)
                            {
                                ThirdPartyRegistrationModel thirdPartyRegistrationModel = JsonConvert.DeserializeObject<ThirdPartyRegistrationModel>(returnMessage);
                                ServicenearBillParam servicenearBillParam = new ServicenearBillParam();
                                servicenearBillParam.BranchId = branch.BranchId;
                                servicenearBillParam.ThirdPartyId = thirdPartyRegistrationModel.OrderID.ToString();
                                servicenearBillParam.BillForMonth = billForMonth;
                                servicenearBillParam.BillAmount = thirdPartyRegistrationModel.BillAmount;
                                servicenearBillParam.Discount = 0;
                                servicenearBillParam.CreatedBy = parm.CreatedBy;
                                servicenearBillParam.BillDetails = JsonConvert.SerializeObject(orderDetails);
                                await _staffB.InsertIntoServicenearBill(servicenearBillParam);
                            }
                        }
                    }
                }
                return GeneralDTO.SuccessMessage;
            }

            catch (Exception)
            {
                return GeneralDTO.FailedMessage;
            }
        }
        //private async Task<string> registerSellerForIntegration(ThirdPartySellerRegistrationParam parm, int branchId)
        //{

        //    parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
        //    parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
        //    string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
        //    parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
        //    string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterSellerForIntegration");
        //    ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
        //    thirdPartyApiCallParam.RequestObject = parm;
        //    thirdPartyApiCallParam.ApiUrl = apiUrl;
        //    thirdPartyApiCallParam.MethodType = "Post";
        //    thirdPartyApiCallParam.requestCallFrom = "RegisterSellerForIntegration";
        //    thirdPartyApiCallParam.CreatedBy = 0;
        //    thirdPartyApiCallParam.auth = false;
        //    thirdPartyApiCallParam.token = "";
        //    thirdPartyApiCallParam.extraFormatStart = "";
        //    thirdPartyApiCallParam.extraFormatEnd = "";

        //    object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
        //    object branchDetails = _utilitesFunctions.ConvertThirdPartyObject(result);
        //    var branchProfile = branchDetails.GetType().GetProperty("Result");
        //    if (branchDetails != null)
        //    {
        //        // Get the value of the Result property (it should be a string)
        //        var result2 = branchProfile.GetValue(branchDetails)?.ToString();
        //        // Parse the JSON
        //        //  JObject jsonObj = JObject.Parse(result2);

        //        // Get value by key
        //        //string sellerUUID = jsonObj["SellerUUid"]?.ToString();

        //        //string sellerUUID = result2.GetType().GetProperty("SellerUUid").ToString();
        //        // Safely convert the Result to an integer
        //        await _staffB.UpdateSalesPOSSettingsForBranch(result2, branchId);

        //        JObject obj = JObject.Parse(result2);

        //        string UserId = obj["AdminUserId"]?.ToString();
        //        int parsedUserId = 0;
        //        int.TryParse(UserId, out parsedUserId);
        //        await _staffB.UpdateSalesPOSUserIdForBranch(parsedUserId, parm.UserId);

        //        return obj["SellerUnique"]?.ToString();


        //    }
        //    else
        //        return GeneralDTO.FailedMessage;
        //}
        //private async Task<object> registerUserForIntegration(ThirdPartyUserRegisterParam parm, int idForUpate)
        //{

        //    parm.AppName = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppName");
        //    parm.AppUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppUnique");
        //    string AppSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("PosAppSalt");
        //    parm.AppGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.AppName, parm.AppUnique, "", AppSalt, false);
        //    string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
        //    ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
        //    thirdPartyApiCallParam.RequestObject = parm;
        //    thirdPartyApiCallParam.ApiUrl = apiUrl;
        //    thirdPartyApiCallParam.MethodType = "Post";
        //    thirdPartyApiCallParam.requestCallFrom = "RegisterUserForIntegration";
        //    thirdPartyApiCallParam.CreatedBy = 0;
        //    thirdPartyApiCallParam.auth = false;
        //    thirdPartyApiCallParam.token = "";
        //    thirdPartyApiCallParam.extraFormatStart = "";
        //    thirdPartyApiCallParam.extraFormatEnd = "";

        //    object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
        //    int parsedResult = 0;
        //    object userDetails = _utilitesFunctions.ConvertThirdPartyObject(result);
        //    var UserIdResult = userDetails.GetType().GetProperty("Result");
        //    if (UserIdResult != null)
        //    {
        //        // Get the value of the Result property (it should be a string)
        //        string result2 = UserIdResult.GetValue(userDetails)?.ToString();

        //        // Safely convert the Result to an integer
        //        int.TryParse(result2, out parsedResult);
        //        if (parm.UserType == "staff")
        //            await _staffB.UpdateSalesPOSUserIdForBranch(parsedResult, idForUpate);
        //        if (parm.UserType == "shop")
        //            await _staffB.UpdateSalesPOSUserIdForShop(parsedResult, idForUpate);
        //    }
        //    return result;
        //}
        #endregion

    }


}

