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
using System.Linq;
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
        private async Task<object> getOrderPaymentReferenceDetails(ThirdPartyBillingPaymentDetailsParam parm)
        {
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentList(ThirdPartyBillingPaymentSearchParam parm)
        {

            return await WrapSingleResult(() => getOrderPaymentList(parm));
        }
        private async Task<object> getOrderPaymentList(ThirdPartyBillingPaymentSearchParam parm)
        {
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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

        [HttpPost]
        public async Task<IActionResult> GetOrderList(PaymentSearchParamForThirdPartyBilling parm)
        {
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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
        private async Task<object> getOrderPaymentDetails(ThirdPartyBillingPaymentSearchParam parm)
        {
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentDetailsByID(ThirdPartyBillingIdParam parm)
        {
            return await WrapSingleResult(() => getOrderPaymentDetailsByID(parm));
        }
        private async Task<object> getOrderPaymentDetailsByID(ThirdPartyBillingIdParam parm)
        {

            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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

        [HttpPost]
        public async Task<IActionResult> GetThirdPartyTempKeyForLogin(BillPaymentParamForThirdPartyBilling parm)
        {

            if (parm.IsForSubscription && parm.IsForSubscription != null)
            {
                parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
                parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
                parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
                parm.SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
                parm.TempAuthKey = parm.TempAuthKey;

            }
            else
            {
                SellerAuthParam sellerAuthParam = await _utilitesFunctions.GetSellerAuthDetails(parm.BranchId);
                parm.SellerName = sellerAuthParam.SellerName;
                parm.SellerUnique = sellerAuthParam.SellerUnique;
                parm.SellerContact = sellerAuthParam.SellerContact;
                parm.SellerSalt = sellerAuthParam.SellerSalt;
                parm.UserId = parm.UserId;
                parm.TempAuthKey = parm.TempAuthKey;

            }
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, parm.SellerSalt);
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
            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");

            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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
                            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
                            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
                            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
                            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
                            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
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

        [HttpPost]
        public async Task<IActionResult> RegisterSellerForIntegration(BranchIdParam branchIdParam)
        {
            ThirdPartySellerRegistrationParam thirdPartySellerRegistrationParam = await _staffB.GetBranchAndUserDetailsForSellerRegistration(branchIdParam);
            return await WrapSingleResult(() => registerSellerForIntegration(thirdPartySellerRegistrationParam, branchIdParam.BranchId));
        }
        private async Task<object> registerSellerForIntegration(ThirdPartySellerRegistrationParam parm, int branchId)
        {

            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");
            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterSellerForIntegration");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterSellerForIntegration";
            thirdPartyApiCallParam.CreatedBy = 0;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            object branchDetails = _utilitesFunctions.ConvertThirdPartyObject(result);
            var branchProfile = branchDetails.GetType().GetProperty("Result");
            if (branchDetails != null)
            {
                // Get the value of the Result property (it should be a string)
                var result2 = branchProfile.GetValue(branchDetails)?.ToString();
                // Parse the JSON
                //  JObject jsonObj = JObject.Parse(result2);

                // Get value by key
                //string sellerUUID = jsonObj["SellerUUid"]?.ToString();

                //string sellerUUID = result2.GetType().GetProperty("SellerUUid").ToString();
                // Safely convert the Result to an integer
                await _staffB.UpdateSalesPOSSettingsForBranch(result2, branchId);

                JObject obj = JObject.Parse(result2);

                string UserId = obj["AdminUserId"]?.ToString();
                int parsedUserId = 0;
                int.TryParse(UserId, out parsedUserId);
                await _staffB.UpdateSalesPOSUserIdForBranch(parsedUserId, parm.UserId);



            }
            return result;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterUserForIntegration(UserIDParam userIDParam)
        {
            ThirdPartyUserRegisterParam thirdPartyUserRegisterParam = await _staffB.GetUserDetailsForUserRegistrationForSeller(userIDParam);

            thirdPartyUserRegisterParam.UserType = "staff";

            return await WrapSingleResult(() => registerUserForIntegration(thirdPartyUserRegisterParam, userIDParam.UserID));
        }

        private async Task<object> registerUserForIntegration(ThirdPartyUserRegisterParam parm, int userId)
        {

            parm.SellerName = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerName");
            parm.SellerUnique = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerUnique");
            parm.SellerContact = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerContact");

            string SellerSalt = configuration.GetSection("BillingSellerDetails").GetValue<string>("SellerSalt");
            parm.SellerGeneratedSha = _utilitesFunctions.GenerateAuthParams(parm.SellerName, parm.SellerUnique, parm.SellerContact, SellerSalt);
            string apiUrl = configuration.GetSection("BillingSellerDetails").GetValue<string>("RegisterUserForIntegration");
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = parm;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "RegisterUserForIntegration";
            thirdPartyApiCallParam.CreatedBy = 0;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";

            object result = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            int parsedResult = 0;
            object userDetails = _utilitesFunctions.ConvertThirdPartyObject(result);
            var UserIdResult = userDetails.GetType().GetProperty("Result");
            if (UserIdResult != null)
            {
                // Get the value of the Result property (it should be a string)
                string result2 = UserIdResult.GetValue(userDetails)?.ToString();

                // Safely convert the Result to an integer
                int.TryParse(result2, out parsedResult);
                await _staffB.UpdateSalesPOSUserIdForBranch(parsedResult, userId);
            }
            return result;
        }


    }


}

