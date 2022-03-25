using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Framework.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Servicenear.BussinessCore.Interfaces;

using Servicenear.ModelCore.Models;

using Servicenear.StaffAPI.App_Start;
using Servicenear.StaffAPI.Controllers;
using Servicenear.StaffAPI.Utilities;

namespace Servicenear.StaffAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WorkOrderController : DomainBaseController
    {
        readonly IWorkOrderB _workOrderB;

        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public WorkOrderController(IWorkOrderB workOrderB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _workOrderB = workOrderB;
            configuration = config;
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
                ResponseObj responseobj = new ResponseObj();
                bool DisableSMS = false;
                if (!result.PaidUser && result.MonthlyCreditLimit > 0 && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    DisableSMS = true;
                }
                //else if (!result.PaidUser && result.MonthlyCreditLimit < result.MonthlyUsage)
                //{
                //    responseobj.ResponseData = "Usage Limit Exceeded";
                //    responseobj.Result = GeneralDTO.FailedMessage;
                //}
                //else 
                if (!result.IsActive)
                {
                    responseobj.ResponseData = "Deactivated User";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }

                else
                {
                    string PassCode = result.MbillCode + UtilitesFunctions.CreateRandomPassword(4);
                    responseobj = await saveWorkOrderJob(Parms, result.IsSMS, result.ContactNo, PassCode, result.SMSSettings, DisableSMS);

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


                ResponseObj responseobj = new ResponseObj();
                bool DisableSMS = false;
                if (!result.PaidUser && result.MonthlyCreditLimit > 0 && result.MonthlyCreditLimit < result.MonthlyUsage)
                {
                    DisableSMS = true;
                }
              
                if (!result.IsActive)
                {
                    responseobj.ResponseData = "Deactivated User";
                    responseobj.Result = GeneralDTO.FailedMessage;
                }
             
                else
                {
                    string PassCode = result.MbillCode + UtilitesFunctions.CreateRandomPassword(4);
                    responseobj = await saveWorkOrderJob(Parms, result.IsSMS, result.ContactNo, PassCode, result.SMSSettings, DisableSMS);
                    string JobNumber = responseobj.ResponseData.ToString();

                    string JobNum = JobNumber.Split(',')[0];


                    string WhatsappMessage = "";
                    if (Parms.IsWhatsappEnabled)
                    {
                        string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                        string longUrl =UtilitesFunctions.GetLongUrl(PassCode,ApplicationUrl);
                        string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted");
                        //BranchCustomerCareForSMS CustomerCare = await _WorkOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));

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
        public async Task<ActionResult> GetTotalCountAndTodaysTotal(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetTotalCountAndTodaysTotal(BranchType);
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
        public async Task<ActionResult> GetBranchWorkCountDetails(string BranchType)
        {
            try
            {

                var result = await _workOrderB.GetBranchWorkOrderCount(BranchType);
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
                    //    responseobj.ResponseData = GeneralDTO.SuccessStatus;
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
                                    #endregion
                                }
                                else
                                {
                                    #region old code for messaging
                                    string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                                    string longUrl = UtilitesFunctions.GetLongUrl(result.PassCode, ApplicationUrl);
                                    string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>(Parms.WorkStatus);
                                    //List<string> urlProviders = new List<string>
                                    //{
                                    //ConfigurationManager.AppSettings["ShortenAPI1"],
                                    //ConfigurationManager.AppSettings["ShortenAPI2"],
                                    //ConfigurationManager.AppSettings["ShortenAPI3"],

                                    //};
                                    //ShortUrlService shortUrlService = new ShortUrlService(urlProviders);


                                    string CustomMessage = "";
                                    //if (Parms.BranchType == "Computer")
                                    //{
                                    //    CustomMessage = string.Format(StatusMessages["Type2" + Parms.WorkStatus],
                                    //                      result.BranchName, result.JobNo,
                                    //                      CustomerCare.ContactNo, longUrl);

                                    //}
                                    //else
                                    //{
                                    BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(result.JobBranchID));
                                    CustomMessage = string.Format(SMSMessage,
                                                      result.BranchName, result.JobNo,
                                                      CustomerCare.ContactNo, longUrl);
                                    //}

                                    if (CustomerCare.IsSMS)
                                        NotifySMS(result.ContactNo, CustomMessage, Parms.WorkStatus);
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
                double CurrentdroidAppVersion = Convert.ToDouble(configuration.GetSection("AppSettings").GetValue<string>("AndroidVersion"));
                double CurrentIOSAppVersion = Convert.ToDouble(configuration.GetSection("AppSettings").GetValue<string>("IOSVersion"));
                UserWiseVersionModel result = await _workOrderB.GetUserStatus(UserID, CurrentdroidAppVersion, CurrentIOSAppVersion);
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                if (!result.UserActvieStatus)
                    responseobj.ResponseData = "Anonymous User";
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
                string filePath = configuration.GetSection("AppSettings").GetValue<string>("RemoteConfigPath")
                    ;
                string result = System.IO.File.ReadAllText(filePath);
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
    
        public async Task<ActionResult> GetWorkOrdersWithTotalForSuperAdmin(SearchParms Parms)
        {
            try
            {
                var result = await _workOrderB.GetWorkOrdersWithTotalForSuperAdmin(Parms);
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
                string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted");
                MessageParams param = await _workOrderB.GetPasscodeByWorkId(WorkId);
                ResponseObj responseobj = new ResponseObj();
                if (param != null)
                {
                    string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                    string longUrl = UtilitesFunctions.GetLongUrl(param.PassCode, ApplicationUrl);
                    string CustomMessage = string.Format(SMSMessage,
                                                          param.BranchName, param.WorkCode,
                                                           param.ContactNo, longUrl);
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
            try { 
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

        [HttpPost]
       
        public async Task<ActionResult> GetUsageInvoices(AnalysticsParam Parms)
        {

            try
            {
                string Q5Pin = configuration.GetSection("AppSettings").GetValue<string>("Q5Pin");
                ResponseObj responseobj = new ResponseObj();
                if (Parms.Q5Pin == Q5Pin)
                {

                    var result = await _workOrderB.GetUsageInvoices(Parms.FromDate, Parms.ToDate);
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
        private async Task<ResponseObj> saveWorkOrderJob(WorkOrderParms Parms, bool IsSMS, string ContactNo, string PassCode, string SMSSettings, bool DisableSMS)
        {

            var jobNumber = await _workOrderB.InsertWorkOrderWithBranchType(Parms, PassCode);
            string jobNum = jobNumber.Split(',')[0];
            //if (jobNumber.Split(',').Length == 3)
            //{
            //    passCode = jobNumber.Split(',')[2];
            //}
            ResponseObj responseobj = new ResponseObj();

            if (Convert.ToBoolean(Parms.ISSMS) && !DisableSMS)
            {
                bool SMSQueueEnabled = Convert.ToBoolean(configuration.GetSection("AppSettings").GetValue<string>("SMSQueueEnabled"));
                if (SMSQueueEnabled)
                {
                    #region New Messagin using MessageQueue///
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
                    #endregion
                }
                else
                {
                    try
                    {
                        #region old code for messaging
                        string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
                        string longUrl = UtilitesFunctions.GetLongUrl(PassCode, ApplicationUrl);
                        string SMSMessage = configuration.GetSection("AppSettings").GetValue<string>("Accepted");
                        //BranchCustomerCareForSMS CustomerCare = await _workOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                        string CustomMessage = "";
                        CustomMessage = string.Format(SMSMessage,
                                               Parms.BranchName, jobNum,
                                               ContactNo, longUrl);
                        SMSSettingsModel smsSettings = JsonConvert.DeserializeObject<SMSSettingsModel>(SMSSettings);

                        if (IsSMS && smsSettings.Created)
                            NotifySMS(Parms.ContactNo, CustomMessage, "Accepted");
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

        #endregion
    }
}
