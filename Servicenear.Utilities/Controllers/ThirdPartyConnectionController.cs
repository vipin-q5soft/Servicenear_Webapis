using Business.Shared.Security;
using Business.Shared.sms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.ModelCore.Models;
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

        public ThirdPartyConnectionController(IConfiguration config, IUtilitesFunctions utilitesFunctions, IWorkOrderB workOrderB) : base(config)
        {
            configuration = config;
            _utilitesFunctions = utilitesFunctions;
            _workOrderB = workOrderB;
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
            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
            JsonElement root = doc.RootElement;
            return root.GetProperty("ResponseData").GetRawText();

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
            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
            JsonElement root = doc.RootElement;
            string returnData = root.GetProperty("ResponseData").GetRawText();

            //   ThirdPartyOrderPaymentReferenceDetailsModel thirdPartyBillingPaymentDetailsParam = JsonConvert.DeserializeObject<ThirdPartyOrderPaymentReferenceDetailsModel>(returnData);
            return returnData;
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
            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
            JsonElement root = doc.RootElement;
            return root.GetProperty("ResponseData").GetRawText();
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
            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            JsonDocument doc = JsonDocument.Parse(responseObj.ToString());
            JsonElement root = doc.RootElement;
            return root.GetProperty("ResponseData").GetRawText();
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderForIntegration(ThirdPartyBillingBranchParam branchParamForThirdPartyBilling)
        {

            return await WrapSingleResult(() => createOrder(branchParamForThirdPartyBilling));
        }

        private async Task<string> createOrder(ThirdPartyBillingBranchParam branchParamForThirdPartyBilling)
        {
            AddOrderForIntegrationParam parm = new AddOrderForIntegrationParam();
            // OrderParamForThirdPartyBilling orderHeader = new OrderParamForThirdPartyBilling();
            //orderHeader.PaymentType = "PG";
            //orderHeader.UserID = branchParamForThirdPartyBilling.BranchId;
            //orderHeader.TotalAmount = 0;
            //orderHeader.CustomerPhone = branchParamForThirdPartyBilling.BranchContact;
            //orderHeader.CreatedBy = 0;
            //orderHeader.CustomerName = branchParamForThirdPartyBilling.BranchName;
            //orderHeader.PaymentPartnerID = "Razorpay";
            //parm.orderHeader = orderHeader;

            ThirdPartyBranchDetailsModel branchDetailsModel = await _utilitesFunctions.GetThirdPartyIdForPayment(branchParamForThirdPartyBilling.BranchId);
            parm.CreatedBy = branchParamForThirdPartyBilling.UserId;
            List<ThirdPartyBillingCartParam> orderDetails = new List<ThirdPartyBillingCartParam>();

            IEnumerable<ThirdPartyBillingUsageDetailsParm> usageDetailsParmForThirdPartyBillings = await _workOrderB.GetUsageDetailsBranchId(branchParamForThirdPartyBilling.BranchId, branchParamForThirdPartyBilling.BillForMonth);
            if (usageDetailsParmForThirdPartyBillings.Count() > 0)
            {
                foreach (var item in usageDetailsParmForThirdPartyBillings)
                {
                    ThirdPartyBillingCartParam cartParamThirdPartyBilling = new ThirdPartyBillingCartParam();
                    cartParamThirdPartyBilling.ProductID = item.ProductId;
                    cartParamThirdPartyBilling.Quantity = item.UsedCount;
                    cartParamThirdPartyBilling.UserID = branchDetailsModel.PaymentThirdPartyId;
                    orderDetails.Add(cartParamThirdPartyBilling);
                }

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
                string responseData = root.GetProperty("ResponseData").GetString();

                return responseData;
            }
            else
            {
                return "Usage Not Found";
            }
        }
    }
}
