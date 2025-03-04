using Business.Shared.Security;
using Business.Shared.sms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Linq;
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
        public async Task<IActionResult> GetOrderPaymentReferenceDetails(PaymentDetailsParamForThirdPartyBilling parm)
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
            return await WrapSingleResult(() => _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam));
        }
        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentList(PaymentSearchParamForThirdPartyBilling parm)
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
            return await WrapSingleResult(() => _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam));
        }

        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentDetails(PaymentSearchParamForThirdPartyBilling parm)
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
            return await WrapSingleResult(() => _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam));
        }
        [HttpPost]
        public async Task<IActionResult> GetOrderPaymentDetailsByID(IdParamForThirdPartyBilling parm)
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
            return await WrapSingleResult(() => _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam));
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrderForIntegration(BranchParamForThirdPartyBilling branchParamForThirdPartyBilling)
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
            int paymentThirdPartyId = await _utilitesFunctions.GetThirdPartyIdForPayment(branchParamForThirdPartyBilling.BranchId);
            parm.CreatedBy = branchParamForThirdPartyBilling.UserId;
            List<CartParamThirdPartyBilling> orderDetails = new List<CartParamThirdPartyBilling>();

            IEnumerable<UsageDetailsParmForThirdPartyBilling> usageDetailsParmForThirdPartyBillings = await _workOrderB.GetUsageDetailsBranchId(branchParamForThirdPartyBilling.BranchId, branchParamForThirdPartyBilling.BillForMonth);
            foreach (var item in usageDetailsParmForThirdPartyBillings)
            {
                CartParamThirdPartyBilling cartParamThirdPartyBilling = new CartParamThirdPartyBilling();
                cartParamThirdPartyBilling.ProductID = item.ProductId;
                cartParamThirdPartyBilling.Quantity = item.UsedCount;
                cartParamThirdPartyBilling.UserID = paymentThirdPartyId;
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
            return await WrapSingleResult(() => _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam));
        }


    }
}
