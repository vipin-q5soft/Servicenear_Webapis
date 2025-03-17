using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Business.Shared.sms;
using Framework.Shared;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.BussinessCore.UtilitiyFunctions;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

using Servicenear.UtilitesApi.App_Start;
using Servicenear.UtilitesApi.Controllers;


namespace Servicenear.UtilitesApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WorkOrderController : DomainBaseController
    {
        readonly IWorkOrderB _workOrderB;
        readonly INotificationService _smsService;
        //readonly ISmsRepository smsRepo;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        readonly IUtilitesFunctions _utilitesFunctions;
        public WorkOrderController(IWorkOrderB workOrderB, IMemoryCache memoryCacher, INotificationService smsService, IConfiguration config, IUtilitesFunctions utilitesFunctions) : base(config)
        {
            _workOrderB = workOrderB;
            _smsService = smsService;
            configuration = config;
            _utilitesFunctions = utilitesFunctions;
            //smsRepo = smsrepo;
            this.MemoryCacher = memoryCacher;
        }
        #region Job Related Methods

        [HttpPost]
        public async Task<ActionResult> InsertWorkOrderWithBranchType(WorkOrderParms Parms)
        {
            try
            {
                BranchParms bParam = new BranchParms();
                bParam.BranchID = Parms.BranchID;
                BranchValidationModel result = await _workOrderB.GetBranchCredentials(bParam);
                Parms.BranchName = result.BranchName;
                ResponseObj responseobj = new ResponseObj();
                bool DisableSMS = false;
                if (!result.PaidUser && result.MonthlyCreditLimit > 0 && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    DisableSMS = true;
                }
                if (!result.PaidUser && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    responseobj.ResponseData = "Usage Limit Exceeded";
                    //  responseobj.ResponseData = GeneralDTO.FailedMessage;
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                else
                if (!result.IsActive)
                {
                    responseobj.ResponseData = "Deactivated User";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }

                else
                {
                    string PassCode = result.MbillCode + _utilitesFunctions.CreateRandomPassword(4);
                    responseobj = await saveWorkOrderJob(Parms, result, PassCode, DisableSMS);

                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> SaveWorkOrder(WorkOrderParms Parms)
        {
            try
            {

                BranchParms bParam = new BranchParms();
                bParam.BranchID = Parms.BranchID;
                BranchValidationModel result = await _workOrderB.GetBranchCredentials(bParam);
                Parms.BranchName = result.BranchName;

                ResponseObj responseobj = new ResponseObj();
                bool DisableSMS = false;
                if (!result.PaidUser && result.MonthlyCreditLimit > 0 && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    DisableSMS = true;
                }
                if (!result.PaidUser && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    responseobj.ResponseData = "Usage Limit Exceeded";
                    //  responseobj.ResponseData = GeneralDTO.FailedMessage;
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                else
              if (!result.IsActive)
                {
                    responseobj.ResponseData = "Deactivated User";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }

                else
                {
                    string PassCode = result.MbillCode + _utilitesFunctions.CreateRandomPassword(4);
                    responseobj = await saveWorkOrderJob(Parms, result, PassCode, DisableSMS);
                    string JobNumber = responseobj.ResponseData.ToString();

                    string JobNum = JobNumber.Split(',')[0];


                    string WhatsappMessage = "";
                    if (Parms.IsWhatsappEnabled)
                    {
                        string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                        string longUrl = _utilitesFunctions.GetLongUrl(PassCode, ApplicationUrl);
                        string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted");
                        //BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));

                        WhatsappMessage = string.Format(SMSMessage,
                                               result.BranchName, JobNum,
                                               result.ContactNo, longUrl);

                    }
                    WorkOrderReturnModel returnObj = new WorkOrderReturnModel();
                    returnObj.CustomerContact = Parms.ContactNo;
                    returnObj.WorkCode = JobNumber.Split(',')[0];
                    returnObj.InternalWorkCode = JobNumber.Split(',')[1];
                    returnObj.WhatsappMessage = WhatsappMessage;

                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = returnObj;

                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetBranchWorkOrderCount(DateTime Today)
        {
            try
            {
                var result = await _workOrderB.GetBranchWorkOrderCount(Today, 0);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }






        [HttpGet]
        private async Task<object> GetSCList()
        {
            try
            {
                var result = await _workOrderB.GetSCList();
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }



        [HttpGet]
        public async Task<ActionResult> GetShopNames()
        {
            try
            {
                var result = await _workOrderB.GetShopNames();
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }


        }



        [HttpGet]
        public async Task<ActionResult> GetPhoneModelNames(string BranchType)
        {
            try
            {
                var result = await _workOrderB.GetPhoneModelNames(string.Empty);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }


        }


        [HttpPost]
        public async Task<ActionResult> UpdateWorkOrderStatusByBranchType(WorkOrderStatusParm Parms)
        {
            try
            {
                WorkDetailModelForSMS result = await _workOrderB.UpdateWorkOrderStatusByBranchType(Parms);
                ResponseObj responseobj = new ResponseObj();
                if (result == null)
                {
                    responseobj.Result = GeneralDTO.FailedMessage;
                    return Ok(responseobj);
                }
                else
                {
                    responseobj.Result = GeneralDTO.SuccessMessage;


                    //if (result.ShopName != null)
                    //{
                    //    responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    //    return Ok(responseobj);
                    //}

                    try
                    {
                        BranchParms bParam = new BranchParms();
                        bParam.BranchID = Parms.BranchID;
                        BranchValidationModel branchValidationModel = await _workOrderB.GetBranchCredentials(bParam);
                        SMSSettingsModel smsSettings = JsonConvert.DeserializeObject<SMSSettingsModel>(branchValidationModel.SMSSettings);
                        if ((Parms.WorkStatus == "Delivered" && smsSettings.Delivered) || (Parms.WorkStatus == "Completed" && smsSettings.Completed))
                        {

                            try
                            {
                                if (branchValidationModel.WhatsAppApiEnabled)
                                {
                                    CallWhatsAppApi(result.ContactPerson, result.ContactNo, result.JobNo,
                                        Parms.WorkStatus, result.ContactNo, result.PassCode, branchValidationModel.BranchName,
                                        Convert.ToInt32(Parms.CreatedBy), "servicenear_job_update");
                                }
                            }
                            catch (Exception)
                            {


                            }
                            if (Parms.ISSMS && (result.ContactNo != null ? result.ContactNo.Length : 0) == 10)
                            {

                                //NameValueCollection StatusMessages = ConfigurationManager.GetSection("StatusMessages")
                                //                       as NameValueCollection;

                                bool SMSQueueEnabled = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("SMSQueueEnabled"));
                                if (SMSQueueEnabled)
                                {
                                    #region For Messaging Using Messaging Queue
                                    var updated = new WorkOrderUpdatedQueue
                                    {
                                        BranchID = Convert.ToInt32(result.JobBranchID),
                                        BranchName = result.BranchName,
                                        Mobile = result.ContactNo,
                                        WorkStatus = Parms.WorkStatus,
                                        PassCode = result.PassCode,
                                        JobNumber = result.JobNo,
                                        BranchType = Parms.BranchType,


                                    };
                                    updated.Validate();
                                    MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderUpdated_Queue, updated);
                                    //string remoteConfigDataString = await getRemoteConfigData();
                                    //var RemoteConfigData = JObject.Parse(remoteConfigDataString);
                                    //string GReviewEnabled = Convert.ToString(RemoteConfigData["GReviewEnabled"]);
                                    //string r = GReviewEnabled.Replace(System.Environment.NewLine, string.Empty).Replace("[", "").Replace(" ", "").Replace("]", "");
                                    //string[] enabledBranches = r.Split(",");
                                    //if (enabledBranches.Contains(Parms.BranchID))
                                    if (branchValidationModel.GReviewEnabled && Parms.WorkStatus == "Delivered")
                                    {
                                        string ReviewMessage = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessage");
                                        var reviewParm = new GReviewParams
                                        {

                                            Address = branchValidationModel.BranchAddress,
                                            BranchId = Convert.ToInt32(Parms.BranchID),
                                            BranchName = branchValidationModel.BranchName,
                                            ContactNo = branchValidationModel.ContactNo,
                                            CustomerMobile = result.ContactNo,
                                            CustomerName = result.ContactPerson,
                                            JobNumber = result.JobNo,
                                            ReviewConfig = branchValidationModel.GReviewApi,


                                        };

                                        string GReviewMessageTemplate = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessageTemplate");
                                        GReviewParam ReviewParam = JsonConvert.DeserializeObject<GReviewParam>(branchValidationModel.GReviewApi);
                                        string CustomMessage = string.Format(ReviewMessage,
                                                                        result.ContactPerson, ReviewParam.BranchName,
                                                                        ReviewParam.GReviewApi, ReviewParam.BranchAddress, ReviewParam.BranchContact);
                                        responseobj.SpecialMessage = CustomMessage;

                                        MessageQueueConfig.Publish(MessageQueueConfig.GReviewMessage_Queue, reviewParm);



                                    }
                                    #endregion
                                }
                                else
                                {
                                    #region old code for messaging
                                    string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                                    string longUrl = _utilitesFunctions.GetLongUrl(result.PassCode, ApplicationUrl);
                                    string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>(Parms.WorkStatus);
                                    string TemplateId = configuration.GetSection("AppSettings").GetValue<string>(Parms.WorkStatus + "Template");
                                    string CustomMessage = "";
                                    BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(result.JobBranchID));
                                    CustomMessage = string.Format(SMSMessage,
                                                      result.BranchName, result.JobNo,
                                                      CustomerCare.ContactNo, result.PassCode);

                                    //CustomMessage = string.Format(SMSMessage,
                                    //               result.BranchName, result.JobNo,
                                    //               CustomerCare.ContactNo, longUrl);

                                    if (CustomerCare.IsSMS)
                                    {


                                        try
                                        {
                                            _smsService.NotifySMS(result.ContactNo, CustomMessage, TemplateId, 1);
                                            _workOrderB.SaveSMSLog(result.JobBranchID, result.ContactNo, CustomMessage, true, result.JobNo, "Update Order");
                                            UsageParam usageParam = new UsageParam();
                                            usageParam.BranchId = Convert.ToInt32(Parms.BranchID);
                                            usageParam.CreatedBy = Convert.ToInt32(Parms.CreatedBy);
                                            usageParam.SubscriptionName = Parms.WorkStatus + " SMS";
                                            await _workOrderB.UpdateUsageForSubscription(usageParam);



                                        }
                                        catch (Exception ex) { }
                                        // string remoteConfigDataString = await getRemoteConfigData();
                                        //var RemoteConfigData = JObject.Parse(remoteConfigDataString);
                                        //string GReviewEnabled = Convert.ToString(RemoteConfigData["GReviewEnabled"]);
                                        //string r = GReviewEnabled.Replace(System.Environment.NewLine, string.Empty).Replace("[", "").Replace(" ", "").Replace("]", "");
                                        //string[] enabledBranches = r.Split(",");
                                        //if (enabledBranches.Contains(Parms.BranchID))
                                        if (branchValidationModel.GReviewEnabled && Parms.WorkStatus == "Delivered")
                                        {
                                            string ReviewMessage = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessage");
                                            string GReviewMessageTemplate = configuration.GetSection("AppSettings").GetValue<string>("GReviewMessageTemplate");
                                            GReviewParam ReviewParam = JsonConvert.DeserializeObject<GReviewParam>(branchValidationModel.GReviewApi);
                                            CustomMessage = string.Format(ReviewMessage,
                                                                          result.ContactPerson, ReviewParam.BranchName,
                                                                          ReviewParam.GReviewApi, ReviewParam.BranchAddress, ReviewParam.BranchContact);
                                            responseobj.SpecialMessage = CustomMessage;


                                            try
                                            {
                                                _smsService.NotifySMS(result.ContactNo, CustomMessage, GReviewMessageTemplate, 2);
                                                _workOrderB.SaveSMSLog(result.JobBranchID, result.ContactNo, CustomMessage, true, result.JobNo, "Google Review");
                                                UsageParam usageParam = new UsageParam();
                                                usageParam.BranchId = Convert.ToInt32(Parms.BranchID);
                                                usageParam.CreatedBy = Convert.ToInt32(Parms.CreatedBy);
                                                usageParam.SubscriptionName = "Google Review";
                                                await _workOrderB.UpdateUsageForSubscription(usageParam);
                                            }
                                            catch (Exception ex) { }

                                        }
                                    }
                                    #endregion

                                }
                            }
                        }

                    }
                    catch (ArgumentException arEx)
                    {

                        responseobj.ResponseData = arEx;
                    }

                    return Ok(responseobj);
                }
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }


        }


        [HttpPost]

        public async Task<ActionResult> GetWorkOrderBYID(WorkOrderEditParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrderBYID(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }

            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                if (((ArgumentException)ex).ParamName == "Anonymous User")
                {
                    ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = "Anonymous User";
                    return Ok(responseobj);
                    //  return StatusCode(StatusCodes.Status401Unauthorized);
                }
                else
                    return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }


        [HttpPost]

        public async Task<ActionResult> GetWorkOrders(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrders(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpPost]

        public async Task<ActionResult> GetWorkOrdersWithPayment(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrdersWithPayment(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GetUserStatus(int UserID)
        {
            try
            {

                UserWiseVersionModel result = await _workOrderB.GetUserStatus(UserID);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                if (!result.UserActvieStatus)
                    responseobj.ResponseData = null;// "Anonymous User";
                else
                    responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpGet]

        public async Task<ActionResult> GetRemoteConfig()
        {
            try
            {


                string result = await getRemoteConfigData();
                //  string result = System.IO.File.ReadAllText(filePath);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }




        [HttpPost]

        public async Task<ActionResult> GetWorkOrdersForUpdate(CheckDateParam Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrdersForUpdate(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]
        public async Task<ActionResult> GetWorkOrderCount(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrderCount(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetTodayUpdates(TodayUpdatesParam Parms)
        {
            try
            {
                var result = await _workOrderB.GetTodayUpdates(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GetPhoneNamesByBranchType(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetPhoneNames(BranchType);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;

                ///MemoryCacher.Add(CachingMethodNames.GetPhoneNames, responseobj, DateTime.Now.AddHours(1));
                return Ok(responseobj);
                // }
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }

        [HttpGet]

        public async Task<ActionResult> GetPhoneModelNamesByBranchType(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetPhoneModelNames(BranchType);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;

                //    MemoryCacher.Add(CachingMethodNames.GetPhoneModelNames, responseobj, DateTime.UtcNow.AddHours(1));
                return Ok(responseobj);
                //}
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }

        [HttpPost]

        public async Task<ActionResult> GetWorkOrdersWithTotal(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrdersWithTotal(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }



        [HttpPost]

        public async Task<ActionResult> CheckAPI()
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.CheckAPI();
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetChangesOfWorkOrder(WorkOrderEditParms parms)
        {
            try
            {
                var result = await _workOrderB.GetChangesOfWorkOrder(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetStatusList(BranchParms parms)
        {
            try
            {
                var result = await _workOrderB.GetStatusList(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetBranchesUnderCompany(BranchParms parms)
        {
            try
            {
                var result = await _workOrderB.GetBranchesUnderCompany(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]

        public async Task<ActionResult> UpdateWorkOrderByBranchType(WorkEditDTO Parms)
        {
            try
            {
                var result = await _workOrderB.UpdateWorkOrderByBranchType(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpGet]
        public async Task<ActionResult> GetShops(int userId)
        {
            try
            {
                var result = await _workOrderB.GetAllShops(userId);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }


        }

        [HttpPost]

        public async Task<ActionResult> GetBranchUsers([FromBody] BranchModel parms)
        {

            try
            {
                var result = await _workOrderB.GetBranchUsers(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }

        [HttpPost]

        public async Task<ActionResult> GetSMSForWhatsappMessaging(long WorkId)
        {
            try
            {
                string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("CommonMessage");
                MessageParams param = await _workOrderB.GetPasscodeByWorkId(WorkId);
                ResponseObj responseobj = new ResponseObj();
                if (param != null)
                {
                    string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                    string longUrl = _utilitesFunctions.GetLongUrl(param.PassCode, ApplicationUrl);
                    string CustomMessage = string.Format(SMSMessage,
                                                          param.BranchName, param.WorkCode,
                                                           param.ContactNo, longUrl, param.WorkStatus);
                    responseobj.ResponseData = CustomMessage;
                    responseobj.Result = GeneralDTO.SuccessMessage;
                }
                else
                {
                    responseobj.ResponseData = "Missing Pass Code";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }


                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> GetDeviceTypesByBranchType(string BranchType)
        {
            try
            {
                var result = await _workOrderB.GetDeviceTypes(BranchType);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }

        }
        [HttpPost]
        public async Task<ActionResult> GetPrinterSettings(BranchParms parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.GetPrinterSettings(parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetShopVisibleStatusesAPI(BranchParms parms)
        {
            try
            {
                var result = await _workOrderB.GetShopVisibleStatusesAPI(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }



        /*--------------------------------------------------------------New APIS------------------------------------------------------------------------------------*/

        [HttpPost]
        public async Task<ActionResult> SaveExpressWorkOrder(ExpressJobDTO Parms)
        {
            try
            {
                string passCode = _utilitesFunctions.CreateRandomPassword(4);
                ExpressJobReturnModel result = await _workOrderB.SaveExpressWorkOrder(Parms, passCode);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result.JobNo;
                try
                {


                    bool SMSQueueEnabled = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("SMSQueueEnabled"));
                    if (SMSQueueEnabled)
                    {
                        #region For Messaging Using Messaging Queue
                        string BranchType = "Mobile";
                        //Remove once New API with branchtype is live
                        if (Convert.ToInt32(Parms.BranchID) == 594)
                        {
                            BranchType = "Computer";
                        }
                        var updated = new WorkOrderUpdatedQueue
                        {
                            BranchID = Convert.ToInt32(Parms.BranchID),
                            BranchName = result.BranchName,
                            Mobile = result.ContactNo,
                            WorkStatus = "Delivered",
                            PassCode = result.PassCode,
                            JobNumber = result.JobNo,
                            BranchType = BranchType,//Parms.BranchType
                        };
                        updated.Validate();
                        MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderUpdated_Queue, updated);
                        #endregion
                    }
                    else
                    {
                        #region old code for messaging
                        string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                        string longUrl = _utilitesFunctions.GetLongUrl(result.PassCode, ApplicationUrl);


                        BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                        string DeliveredTemplate = configuration.GetSection("AppSettings").GetValue<string>("DeliveredTemplate");
                        string CustomMessage = "";

                        //CustomMessage = string.Format(configuration.GetSection("AppSettings").GetValue<string>("Delivered"),
                        //                        result.BranchName, result.JobNo,
                        //                        CustomerCare.ContactNo, longUrl);

                        CustomMessage = string.Format(configuration.GetSection("AppSettings").GetValue<string>("Delivered"),
                                                result.BranchName, result.JobNo,
                                                CustomerCare.ContactNo, result.PassCode);


                        if (CustomerCare.IsSMS)
                        {

                            try
                            {
                                _smsService.NotifySMS(result.ContactNo, CustomMessage, DeliveredTemplate, 1);
                                _workOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), result.ContactNo, CustomMessage, true, result.JobNo, "Express Order");
                            }
                            catch (Exception ex) { }
                        }
                        #endregion

                    }


                }
                catch (ArgumentException arEx)
                {

                    responseobj.ResponseData = arEx;
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> SaveExpressWorkOrderByBranchType(ExpressJobDTO Parms)
        {
            try
            {

                BranchParms bParam = new BranchParms();
                bParam.BranchID = Parms.BranchID;
                BranchValidationModel branchStatus = await _workOrderB.GetBranchCredentials(bParam);
                //  Parms.BranchName = result.BranchName;
                ResponseObj responseobj = new ResponseObj();
                bool DisableSMS = false;
                if (!branchStatus.PaidUser && branchStatus.MonthlyCreditLimit > 0 && branchStatus.MonthlyCreditLimit < branchStatus.MonthlyUsage)
                {
                    DisableSMS = true;
                }
                if (!branchStatus.PaidUser && branchStatus.MonthlyCreditLimit < branchStatus.MonthlyUsage)
                {
                    responseobj.ResponseData = "Usage Limit Exceeded";
                    //  responseobj.ResponseData = GeneralDTO.FailedMessage;
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                else
                if (!branchStatus.IsActive)
                {
                    responseobj.ResponseData = "Deactivated User";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                else
                {
                    string passCode = _utilitesFunctions.CreateRandomPassword(4);
                    ExpressJobReturnModel result = await _workOrderB.SaveExpressWorkOrderByBranchType(Parms, passCode);
                    //  ResponseObj responseobj = new ResponseObj();
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = result.JobNo;
                    try
                    {

                        //  NameValueCollection StatusMessages = ConfigurationManager.GetSection("StatusMessages")
                        //     as NameValueCollection;
                        bool SMSQueueEnabled = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("SMSQueueEnabled"));
                        if (SMSQueueEnabled)
                        {
                            #region For Messaging Using Messaging Queue
                            var updated = new WorkOrderUpdatedQueue
                            {
                                BranchID = Convert.ToInt32(Parms.BranchID),
                                BranchName = result.BranchName,
                                Mobile = result.ContactNo,
                                WorkStatus = "Delivered",
                                PassCode = result.PassCode,
                                JobNumber = result.JobNo,

                            };
                            updated.Validate();
                            MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderUpdated_Queue, updated);
                            #endregion
                        }
                        else
                        {
                            #region old code for messaging
                            string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                            string longUrl = _utilitesFunctions.GetLongUrl(result.PassCode, ApplicationUrl);
                            //List<string> urlProviders = new List<string>
                            //        {
                            //        ConfigurationManager.AppSettings["ShortenAPI1"],
                            //        ConfigurationManager.AppSettings["ShortenAPI2"],
                            //        ConfigurationManager.AppSettings["ShortenAPI3"],

                            //        };
                            // ShortUrlService shortUrlService = new ShortUrlService(urlProviders);

                            BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                            string CustomMessage = "";
                            string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Delivered");
                            string DeliveredTemplate = configuration.GetSection("AppSettings").GetValue<string>("DeliveredTemplate");
                            //if (Parms.BranchType == "Computer")
                            //{
                            //    CustomMessage = string.Format(StatusMessages["Type2Delivered"],
                            //                           result.BranchName, result.JobNo,
                            //                           CustomerCare.ContactNo, longUrl);
                            //}
                            //else
                            //{
                            CustomMessage = string.Format(SMSMessage,
                                                      result.BranchName, result.JobNo,
                                                      CustomerCare.ContactNo, result.PassCode);
                            //CustomMessage = string.Format(SMSMessage,
                            //                            result.BranchName, result.JobNo,
                            //                            CustomerCare.ContactNo, longUrl);

                            // }
                            if (CustomerCare.IsSMS)
                            {

                                try
                                {
                                    _smsService.NotifySMS(result.ContactNo, CustomMessage, DeliveredTemplate, 1);
                                    _workOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), result.ContactNo, CustomMessage, true, result.JobNo, "Express Order");
                                }
                                catch (Exception ex) { }
                            }
                            #endregion

                        }


                    }
                    catch (ArgumentException arEx)
                    {

                        responseobj.ResponseData = arEx;
                    }

                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetClientsAnalysedData(AnalyserParams parm)
        {
            try
            {
                UserIDParam user = new UserIDParam();
                user.UserID = parm.UserID;
                int BranchID = await _workOrderB.GetBranchIdOfUser(user);
                int MarketingBranch = Convert.ToInt32(configuration.GetSection("AppSettings").GetValue<string>("MarketingUserID"));
                int AdminBranch = Convert.ToInt32(configuration.GetSection("AppSettings").GetValue<string>("AdminUserID"));
                ResponseObj responseobj = new ResponseObj();
                if (BranchID == MarketingBranch || BranchID == AdminBranch)
                {
                    int AuthResult = await _workOrderB.GetAuthResult(parm);
                    if (AuthResult > 0)
                    {


                        IEnumerable<BranchWorkCountModel> result = await _workOrderB.GetBranchWorkOrderCount(parm.ToDay, BranchID);
                        responseobj.Result = GeneralDTO.SuccessMessage;
                        responseobj.ResponseData = result;

                    }
                    else
                    {
                        responseobj.Result = GeneralDTO.FailedMessage;
                        responseobj.ResponseData = "Unauthorized";
                    }
                }
                else
                {
                    responseobj.Result = GeneralDTO.FailedMessage;
                    responseobj.ResponseData = "Unauthorized";
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetWorkOrderHistory(int workOrderId)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = await WrapSingleResult(() => _workOrderB.GetWorkOrderHistory(workOrderId)); ;
                return Ok(response);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> SendRemiderSMSForPollutionWithParams(PollutionParam Parms)
        {
            try
            {

                var result = await _workOrderB.GetWorkOrdersForPollutionSMS(Parms);
                int i = 0;
                foreach (PollutionSMSModel sms in result)
                {
                    //Send Reminder SMS using FastSMS API
                    string CustomMessage = "";
                    string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("PollutionReminder");
                    string PollutionReminderTemplate = configuration.GetSection("AppSettings").GetValue<string>("PollutionReminderTemplate");
                    BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                    CustomMessage = string.Format(SMSMessage, sms.VehicleNumber, sms.DueDate,
                                           CustomerCare.BranchName, CustomerCare.ContactNo);
                    //}

                    try
                    {
                        _smsService.NotifySMS(sms.PhoneNumber, CustomMessage, PollutionReminderTemplate, 1);
                        _workOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), sms.PhoneNumber, CustomMessage, true, sms.PollutionID.ToString(), "Pollution");
                    }
                    catch (Exception ex) { }
                    int UpdatedStatus = await _workOrderB.UpdateReminderStatus(sms.PollutionID);
                    i++;
                }

                ResponseObj responseobj = new ResponseObj();
                if (i == result.Count())
                {
                    responseobj.ResponseData = i + " Reminders Sent Succesfully";
                }
                else
                {
                    responseobj.ResponseData = "Some SMS are not sent";
                }
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpGet]

        public async Task<ActionResult> SendRemiderSMSForPollution()
        {
            try
            {
                PollutionParam Parms = new PollutionParam();
                Parms.BranchID = 794;
                Parms.ReminderDate = DateTime.Now.ToString("yyyy-MM-dd");
                var result = await _workOrderB.GetWorkOrdersForPollutionSMS(Parms);
                int i = 0;
                foreach (PollutionSMSModel sms in result)
                {
                    //Send Reminder SMS using FastSMS API
                    string CustomMessage = "";
                    string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("PollutionReminder");
                    string PollutionReminderTemplate = configuration.GetSection("AppSettings").GetValue<string>("PollutionReminderTemplate");
                    BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                    CustomMessage = string.Format(SMSMessage, sms.VehicleNumber, sms.DueDate,
                                           CustomerCare.BranchName, CustomerCare.ContactNo);
                    //}

                    try
                    {
                        _smsService.NotifySMS(sms.PhoneNumber, CustomMessage, PollutionReminderTemplate, 1);
                        _workOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), sms.PhoneNumber, CustomMessage, true, sms.PollutionID.ToString(), "Express Order");
                    }
                    catch (Exception ex) { }
                    int UpdatedStatus = await _workOrderB.UpdateReminderStatus(sms.PollutionID);
                    i++;
                }

                ResponseObj responseobj = new ResponseObj();
                if (i == result.Count())
                {
                    responseobj.ResponseData = i + " Reminders Sent Succesfully";
                }
                else
                {
                    responseobj.ResponseData = "Some SMS are not sent";
                }
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> DeleteAllWorksByBranch(DeleteOrderModel Parms)
        {
            try
            {
                string result = await _workOrderB.DeleteAllWorksByBranch(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;
                return Ok(responseobj); ;


            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpPost]

        public async Task<ActionResult> GetPaymentData(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetPaymentData(Parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);

            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }
        [HttpPost]
        public ActionResult GetApiVersion()
        {
            try
            {

                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = configuration.GetSection("AppSettings").GetValue<string>("AppMessage");
                responseobj.ResponseData = configuration.GetSection("AppSettings").GetValue<string>("ApiVersion");
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]
        public async Task<ActionResult> GeneratePDfForExport(PDFExportModel parms)
        {
            // string appRootDir = new DirectoryInfo(Environment.CurrentDirectory).Parent.Parent.FullName;
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                // byte[] ConvertedArray= Encoding.ASCII.GetBytes(parms.BranchID.ToString());
                UserModel userDetails = await _workOrderB.GetUserDetails(Convert.ToInt32(parms.BranchID));
                //string ConvertedBranchID = Encrypt(parms.BranchID.ToString(), "sblw-3hn8-sqoy19").ToString();
                string Filename = userDetails.BranchName.Replace(" ", "_");
                string PdfPath = configuration.GetSection("AppSettings").GetValue<string>("PdfFolderPath") + Filename + ".pdf";
                if (System.IO.File.Exists(PdfPath))
                    System.IO.File.Delete(PdfPath);
                // string watermarkText = "Servicenear";
                // Creating System.IO.FileStream object
                using (FileStream fs = new FileStream(PdfPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    // Creating iTextSharp.text.Document object
                    Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
                    // Creating iTextSharp.text.pdf.PdfWriter object
                    // It helps to write the Document to the Specified FileStream
                    PdfWriter writer = PdfWriter.GetInstance(doc, fs);

                    // string Password = userDetails.Username.Substring((userDetails.Username.Length - 4), 4);
                    // Setting Encryption properties
                    //  writer.SetEncryption(PdfWriter.STRENGTH40BITS, userDetails.Username, Password, PdfWriter.AllowCopy);

                    // Openning the Document
                    doc.Open();
                    PdfPTable tableLayout = new PdfPTable(11);

                    //doc.SetMargins(2f, 2f, 0f, 0f);

                    //Add Content to PDF   
                    doc.Add(await Add_Content_To_PDF(tableLayout, parms));
                    doc.SetPageSize(PageSize.A4.Rotate());

                    // Closing the Document
                    doc.Close();
                }

                responseobj.ResponseData = configuration.GetSection("AppSettings").GetValue<string>("PdfUrlPath") + Filename + ".pdf";
                return Ok(responseobj);
            }
            // Catching iTextSharp.text.DocumentException if any
            catch (DocumentException de)
            {
                throw de;
            }
            // Catching System.IO.IOException if any
            catch (IOException ioe)
            {
                throw ioe;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public async Task<ActionResult> GetReportForPdfGrid(PDFExportModel parms)
        {
            try
            {
                IEnumerable<WorkOrderModelPDF> WorkOrders = await _workOrderB.GetWorkOrdersForPdfExport(parms);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = WorkOrders;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> GetBranchWiseCustomerDetails(BranchParms Parms)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                var result = await _workOrderB.GetBranchWiseCustomerDetails(Parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }




        [HttpPost]

        public async Task<ActionResult> CorrectDataOfShopForAccounts(CorrectShopLedgerAccountsModel parms)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (parms.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.CorrectDataOfShopForAccounts(parms);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> CopyBranchStatus(BranchStatusChangeParam parm)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (parm.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.CopyBranchStatus(parm.FromBranch, parm.ToBranch);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpPost]

        public async Task<ActionResult> GetBranchDetailsByUsername(string Username, string SecurityKey)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.GetBranchIDByUsername(Username);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }


        [HttpPost]
        public async Task<ActionResult> GetBannerImages(BannerParams parms)
        {

            try
            {

                ResponseObj responseobj = new ResponseObj();


                var result = await _workOrderB.GetBannerImages(parms);
                responseobj.ResponseData = result;
                responseobj.Result = GeneralDTO.SuccessMessage;

                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

        [HttpPost]

        public async Task<ActionResult> UpdatePaymentStatus(UsageInvoicePaymentParam parm)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (parm.SecurityKey == Q5Pin)
                {

                    var result = await _workOrderB.UpdateUsageInvoicePaymentStatus(parm);
                    responseobj.ResponseData = result;
                    responseobj.Result = GeneralDTO.SuccessMessage;

                }
                else
                {
                    responseobj.ResponseData = "Unauthorized";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }



        #endregion

        #region Methods
        private async Task<ResponseObj> saveWorkOrderJob(WorkOrderParms Parms, BranchValidationModel branchParam,
             string PassCode, bool DisableSMS)
        {

            var jobNumber = await _workOrderB.InsertWorkOrderWithBranchType(Parms, PassCode);
            string jobNum = jobNumber.Split(',')[0];
            //if (jobNumber.Split(',').Length == 3)
            //{
            //    passCode = jobNumber.Split(',')[2];
            //}
            ResponseObj responseobj = new ResponseObj();

            UsageParam usageParam = new UsageParam();
            usageParam.BranchId = Convert.ToInt32(Parms.BranchID);
            usageParam.CreatedBy = Convert.ToInt32(Parms.CreatedBy);
            usageParam.SubscriptionName = "Platform Charge";
            await _workOrderB.UpdateUsageForSubscription(usageParam);

            try
            {
                if (branchParam.WhatsAppApiEnabled)
                {
                    CallWhatsAppApi(Parms.ContactPerson, Parms.ContactNo, jobNum, "Created"
                        , branchParam.ContactNo, PassCode, branchParam.BranchName,
                        Convert.ToInt32(Parms.CreatedBy), "servicenear_job_update");
                    usageParam = new UsageParam();
                    usageParam.BranchId = Convert.ToInt32(Parms.BranchID);
                    usageParam.CreatedBy = Convert.ToInt32(Parms.CreatedBy);
                    usageParam.SubscriptionName = "Whatsapp Message";
                    await _workOrderB.UpdateUsageForSubscription(usageParam);
                }
            }
            catch (Exception)
            {


            }

            if (Convert.ToBoolean(Parms.ISSMS) && !DisableSMS)
            {
                bool SMSQueueEnabled = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("SMSQueueEnabled"));
                if (SMSQueueEnabled)
                {
                    #region New Messagin using MessageQueue///

                    SMSSettingsModel smsSettings = JsonConvert.DeserializeObject<SMSSettingsModel>(branchParam.SMSSettings);
                    string AcceptedTemplate = configuration.GetSection("AppSettings").GetValue<string>("AcceptedTemplate");

                    if (branchParam.IsSMS && smsSettings.Created)
                    {
                        var workOrderCreatedMsg = new InsertWorkOrderQueue
                        {
                            JobNumber = jobNum,
                            PassCode = PassCode,
                            Mobile = Parms.ContactNo,
                            BranchID = Convert.ToInt32(Parms.BranchID),
                            BranchType = Parms.BranchType,
                        };

                        if (workOrderCreatedMsg.IsValid())
                        {
                            MessageQueueConfig.Publish(MessageQueueConfig.WorkOrderCreated_Queue, workOrderCreatedMsg);
                        }

                    }
                    #endregion
                }
                else
                {
                    try
                    {
                        #region old code for messaging
                        string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                        string longUrl = _utilitesFunctions.GetLongUrl(PassCode, ApplicationUrl);
                        string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted");
                        //BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                        string CustomMessage = "";
                        CustomMessage = string.Format(SMSMessage,
                                               Parms.BranchName, jobNum,
                                               branchParam.ContactNo, PassCode);
                        //CustomMessage = string.Format(SMSMessage,
                        //                    Parms.BranchName, jobNum,
                        //ContactNo, longUrl);
                        SMSSettingsModel smsSettings = JsonConvert.DeserializeObject<SMSSettingsModel>(branchParam.SMSSettings);
                        string AcceptedTemplate = configuration.GetSection("AppSettings").GetValue<string>("AcceptedTemplate");

                        if (branchParam.IsSMS && smsSettings.Created)
                        {

                            try
                            {
                                _smsService.NotifySMS(Parms.ContactNo, CustomMessage, AcceptedTemplate, 1);
                                _workOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), Parms.ContactNo, CustomMessage, true, jobNumber, "Create Order");
                                usageParam = new UsageParam();
                                usageParam.BranchId = Convert.ToInt32(Parms.BranchID);
                                usageParam.CreatedBy = Convert.ToInt32(Parms.CreatedBy);
                                usageParam.SubscriptionName = "Created SMS";
                                await _workOrderB.UpdateUsageForSubscription(usageParam);




                            }
                            catch (Exception ex) { }
                        }

                        #endregion
                    }
                    catch (Exception)
                    {


                    }
                }



            }

            responseobj.Result = GeneralDTO.SuccessMessage;
            responseobj.ResponseData = jobNumber;
            return responseobj;
        }
        private async Task<string> getRemoteConfigData()
        {
            string filePath = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigUrl");

            WebRequest request = HttpWebRequest.Create(filePath);

            WebResponse response = request.GetResponse();

            StreamReader reader = new StreamReader(response.GetResponseStream());

            string result = await reader.ReadToEndAsync();
            return result;
        }
        private async Task<object> CallWhatsAppApi(string customerName, string customerContact, string jobNumber
            , string jobStatus, string branchContact, string passCode, string shopName, int userID, string templateName)
        {
            string apiUrl = configuration.GetSection("WhatsappCredentials").GetValue<string>("BaseUrl");

            WhatsappMessageStatusPayloadParam whatsappMessageStatusPayloadParam = new WhatsappMessageStatusPayloadParam();
            whatsappMessageStatusPayloadParam.channelId = configuration.GetSection("WhatsappCredentials").GetValue<string>("ChannelId");
            whatsappMessageStatusPayloadParam.channelType = "whatsapp";
            WhatsappRecipient whatsappRecipient = new WhatsappRecipient();
            whatsappRecipient.name = customerName;
            whatsappRecipient.phone = "91" + customerContact;
            whatsappMessageStatusPayloadParam.recipient = whatsappRecipient;
            WhatsappMessageType whatsappMessageType = new WhatsappMessageType();
            whatsappMessageType.type = "template";
            WhatsappTemplate whatsappTemplate = new WhatsappTemplate();
            whatsappTemplate.templateName = templateName;
            WhatsappBodyValues whatsappBodyValues = new WhatsappBodyValues();
            whatsappBodyValues.name = customerName;
            whatsappBodyValues.variable_3 = jobNumber;
            whatsappBodyValues.variable_4 = jobStatus;
            whatsappBodyValues.phone = branchContact;
            whatsappBodyValues.variable_6 = passCode;
            whatsappBodyValues.shop_name = shopName;
            whatsappTemplate.bodyValues = whatsappBodyValues;
            whatsappMessageType.template = whatsappTemplate;
            whatsappMessageStatusPayloadParam.whatsapp = whatsappMessageType;
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();
            thirdPartyApiCallParam.RequestObject = whatsappMessageStatusPayloadParam;
            thirdPartyApiCallParam.ApiUrl = apiUrl;
            thirdPartyApiCallParam.MethodType = "Post";
            thirdPartyApiCallParam.requestCallFrom = "GetOrderPaymentList";
            thirdPartyApiCallParam.CreatedBy = userID;
            thirdPartyApiCallParam.auth = false;
            thirdPartyApiCallParam.token = "";
            thirdPartyApiCallParam.extraFormatStart = "";
            thirdPartyApiCallParam.extraFormatEnd = "";
            Dictionary<string, string> headers = new Dictionary<string, string>();

            // Adding key-value pairs
            headers["apiSecret"] = configuration.GetSection("WhatsappCredentials").GetValue<string>("ApiSecret");
            headers["apiKey"] = configuration.GetSection("WhatsappCredentials").GetValue<string>("ApiKey");
            thirdPartyApiCallParam.headers = headers;
            object responseObj = await _utilitesFunctions.CallThirdPartyApis(thirdPartyApiCallParam);
            return responseObj;
        }

        #endregion

        #region pdf Generation Methods
        protected async Task<PdfPTable> Add_Content_To_PDF(PdfPTable tableLayout, PDFExportModel Parms)
        {

            //  float[] headers = { 50, 24, 45, 35, 50 }; //Header Widths  
            //tableLayout.SetWidths(); //Set the pdf headers  
            tableLayout.WidthPercentage = 100; //Set the PDF File witdh percentage  
            tableLayout.HeaderRows = 1;
            //Add Title to the PDF file at the top  

            //  List<Employee> employees = _context.employees.ToList<Employee>();

            IEnumerable<WorkOrderModelPDF> WorkOrders = await _workOrderB.GetWorkOrdersForPdfExport(Parms);

            tableLayout.AddCell(new PdfPCell(new Phrase("Servicenear Order Report", new Font(Font.FontFamily.HELVETICA, 8, 1, new iTextSharp.text.BaseColor(0, 0, 0))))
            {
                Colspan = 12,
                Border = 0,
                PaddingBottom = 5,
                HorizontalAlignment = Element.ALIGN_CENTER
            });


            ////Add header  
            AddCellToHeader(tableLayout, "Manufacture");
            AddCellToHeader(tableLayout, "IMEI");
            AddCellToHeader(tableLayout, "ModelName");
            AddCellToHeader(tableLayout, "WorkDescription");
            AddCellToHeader(tableLayout, "WorkStatus");
            AddCellToHeader(tableLayout, "WorkCreated");
            AddCellToHeader(tableLayout, "DeliveryDate");
            AddCellToHeader(tableLayout, "ContactPerson");
            AddCellToHeader(tableLayout, "MaxServiceCost");
            AddCellToHeader(tableLayout, "ShopName");
            AddCellToHeader(tableLayout, "WorkCode");
            //AddCellToHeader(tableLayout, "PaymentStatus");
            //AddCellToHeader(tableLayout, "ExtraValues");
            //AddCellToHeader(tableLayout, "AssignedUser");
            //AddCellToHeader(tableLayout, "PartialPayment");
            ////Add body  

            foreach (var workOrder in WorkOrders)
            {

                AddCellToBody(tableLayout, workOrder.Manufacture != null ? workOrder.Manufacture.ToString() : "");
                AddCellToBody(tableLayout, workOrder.IMEI);
                AddCellToBody(tableLayout, workOrder.ModelName);
                AddCellToBody(tableLayout, workOrder.WorkDescription);
                AddCellToBody(tableLayout, workOrder.WorkStatus);
                AddCellToBody(tableLayout, workOrder.WorkCreated);
                AddCellToBody(tableLayout, workOrder.DeliveryDate);
                AddCellToBody(tableLayout, workOrder.ContactPerson);
                AddCellToBody(tableLayout, workOrder.MaxServiceCost);
                AddCellToBody(tableLayout, workOrder.ShopName);
                AddCellToBody(tableLayout, workOrder.WorkCode);
                //AddCellToBody(tableLayout, workOrder.PaymentStatus);
                //AddCellToBody(tableLayout, workOrder.ExtraValues);
                //AddCellToBody(tableLayout, workOrder.AssignedUser);
                //AddCellToBody(tableLayout, workOrder.PartialPayment.ToString());

            }

            return tableLayout;
        }
        // Method to add single cell to the Header  
        private static void AddCellToHeader(PdfPTable tableLayout, string cellText)
        {

            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.YELLOW)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 5,
                BackgroundColor = new iTextSharp.text.BaseColor(128, 0, 0)
            });
        }

        // Method to add single cell to the body  
        private static void AddCellToBody(PdfPTable tableLayout, string cellText)
        {
            tableLayout.AddCell(new PdfPCell(new Phrase(cellText, new Font(Font.FontFamily.HELVETICA, 8, 1, iTextSharp.text.BaseColor.BLACK)))
            {
                HorizontalAlignment = Element.ALIGN_LEFT,
                Padding = 2,
                BackgroundColor = new iTextSharp.text.BaseColor(255, 255, 255)
            });
        }
        #endregion


        [HttpPost]
        public async Task<ActionResult> GetSubscriptionData(BranchIdParam parm)
        {
            try
            {

                var result = await _workOrderB.GetSubscriptionDataByBranchId(parm.BranchId);

                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = result;
                return Ok(responseobj);
            }
            catch (ValidationException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (DomainException ex)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ex.Message;
                return Ok(response);
            }
            catch (ArgumentException ar)
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.FailedMessage;
                response.ResponseData = ar.Message;
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
            }
        }

    }
}
