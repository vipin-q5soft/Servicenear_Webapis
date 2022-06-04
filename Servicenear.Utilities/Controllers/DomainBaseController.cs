using Framework.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Business.Shared.sms;
using Microsoft.Extensions.Configuration;
using Servicenear.ModelCore.Models;
using Servicenear.BussinessCore.Implementations;
using Servicenear.BussinessCore.Interfaces;

namespace Servicenear.UtilitesApi.Controllers
{
    public class DomainBaseController : ControllerBase
    {
        readonly IConfiguration configuration;
        
        public DomainBaseController(IConfiguration config)
        {
            this.configuration = config;
        }
        protected IActionResult WrapSingleResult<T>(Func<T> getResult)
        {
            try
            {
                var result = getResult();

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

        protected async Task<IActionResult> WrapSingleResult<T>(Func<Task<T>> getResult)
        {
            try
            {
                var result = await getResult();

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

        //#region SMS Notification
        //protected string NotifySMS(string ContactNo, string Message, string StatusType,string Type)
        //{
        //    if (ContactNo.Length >= 10 && !ContactNo.StartsWith("100"))
        //    {
        //        string templateId = configuration.GetSection("AppSettings").GetValue<string>(StatusType + "Template");
        //        string SMSAPI = configuration.GetSection("AppSettings").GetValue<string>("SMSAPI");
        //        if(Type=="promotional")
        //            SMSAPI= configuration.GetSection("AppSettings").GetValue<string>("PromotionalSMSAPI");
        //        string APIKEY = configuration.GetSection("AppSettings").GetValue<string>("APIKEY");
        //        var urlFactory = new SmsUrlFactory(SMSAPI);
        //        string actualApiUrl = urlFactory.ConstructSmsUrl(ContactNo, Message, templateId);
        //        INotificationService smsService = new SmsService(actualApiUrl, ContactNo);

        //        if (smsService.Notify(Message.ToString(), APIKEY))
        //            return GeneralDTO.SuccessMessage;
        //        else
        //            return GeneralDTO.FailedMessage;
        //    }
        //    else
        //        return GeneralDTO.FailedMessage;
        //}

        //private string GetLongUrl(string otp)
        //{

        //    string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
        //    string LongUrl = ApplicationUrl + "?K=" + otp;
        //    return LongUrl;

        //}
        //internal string GenerateANDSendOTP(string PhoneNumber, bool SendSMS, bool PickUp, string BranchName)
        //{
        //    string OTP = "";
        //    var otpGenerator = new OnlineTransactionProcessing();

        //    if (PhoneNumber.Substring(0, 3) == "100" || PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
        //    {
        //        OTP = "100001";
        //    }
        //    else
        //    {
        //        OTP = otpGenerator.GenerateRandomNo().ToString();
        //    }

        //    string OTPMessage = "";
        //    string OTPSMS = "";
        //   // if (PickUp)
        //   // {
        //        OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
        //        OTPSMS = string.Format(OTPMessage, BranchName, OTP);
        //  //  }
        // ////   else
        //  // // {
        //  //      OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
        //  //      OTPMessage = string.Format(OTPMessage, OTP);
        //   // }


           
        //    if (SendSMS)
        //        NotifySMS(PhoneNumber, OTPSMS, "OTP","transactional");
        //    return OTP;

        //}
       
        ////internal string GenerateOTPForViewOnly(string PhoneNumber)
        ////{
        ////    var otpGenerator = new OnlineTransactionProcessing();
        ////    string OTP = otpGenerator.GenerateOTP(PhoneNumber);
        ////    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
        ////    string OTPSMS = string.Format(OTPMessage, OTP);

        ////    return OTPSMS;
        ////}
        ////internal void GenerateANDSendOTPPickUp(string PhoneNumber, string BranchName)
        ////{
        ////    var otpGenerator = new OnlineTransactionProcessing();
        ////    int OTP = otpGenerator.GenerateRandomNo();
        ////    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("PickUpOTPMessage");

        ////    string OTPSMS = string.Format(OTPMessage, BranchName, OTP);
        ////    OTPParam parm = new OTPParam();
        ////    parm.PhoneNumber = PhoneNumber;
        ////    parm.OTP = OTP.ToString();
        ////    _staffBusiness.SaveGeneratedOTP(parm);

        ////    NotifySMS(PhoneNumber, OTPSMS, "PickUpMessage");

        ////}
        //#endregion
    }

    public class DomainErrorMessage : IActionResult
    {

        private HttpRequestMessage Request { get; }
        private HttpStatusCode statusCode;
        private string message;

        public DomainErrorMessage(HttpRequestMessage request, HttpStatusCode statusCode, string message)
        {
            this.Request = request;
            this.statusCode = statusCode;
            this.message = message;
        }


        public Task ExecuteResultAsync(ActionContext context)
        {
            throw new NotImplementedException();
        }
    }
}
