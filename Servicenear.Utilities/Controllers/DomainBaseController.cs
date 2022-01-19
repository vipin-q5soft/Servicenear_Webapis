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

        #region SMS Notification
        protected string NotifySMS(string ContactNo, string Message, string StatusType)
        {
            if (ContactNo.Length >= 10 && !ContactNo.StartsWith("100"))
            {
                string templateId = configuration.GetSection("AppSettings").GetValue<string>(StatusType + "Template");
                string SMSAPI = configuration.GetSection("AppSettings").GetValue<string>("SMSAPI");
                string APIKEY = configuration.GetSection("AppSettings").GetValue<string>("APIKEY");
                var urlFactory = new SmsUrlFactory(SMSAPI);
                string actualApiUrl = urlFactory.ConstructSmsUrl(ContactNo, Message, templateId);
                INotificationService smsService = new SmsService(actualApiUrl, ContactNo);

                if (smsService.Notify(Message.ToString(), APIKEY))
                    return GeneralDTO.SuccessMessage;
                else
                    return GeneralDTO.FailedMessage;
            }
            else
                return GeneralDTO.FailedMessage;
        }

        private string GetLongUrl(string otp)
        {

            string ApplicationUrl = configuration.GetSection("AppSettings").GetValue<string>("ApplicationUrl");
            string LongUrl = ApplicationUrl + "?K=" + otp;
            return LongUrl;

        }
        #endregion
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
