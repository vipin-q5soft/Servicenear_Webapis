using Business.Shared.Security;
using Business.Shared.sms;
using Framework.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using Servicenear.BussinessCore.Implementations;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.ModelCore.Models;
using Servicenear.ModelCore.Models.WhatAppModels;
using Servicenear.UtilitesApi.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Servicenear.UtilitesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class UserController : DomainBaseController
    {
        readonly IPasswordB _passwordConfig;
        readonly INotificationService _smsService;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        readonly IStaffB _staffBusiness;
        readonly IWorkOrderB _workB;
        readonly WhatsAppThirdPartyService _whatsAppThirdPartyService;
        public UserController(IPasswordB password, IMemoryCache memoryCacher, IConfiguration config, INotificationService smsService, IStaffB staffBusiness, IWorkOrderB workB, WhatsAppThirdPartyService whatsAppThirdPartyService) : base(config)
        {
            _staffBusiness = staffBusiness;
            _passwordConfig = password;
            configuration = config;
            _smsService = smsService;
            _workB = workB;
            this.MemoryCacher = memoryCacher;
            _whatsAppThirdPartyService = whatsAppThirdPartyService;
        }


        private async void callWhatsAppThirdPartyApi(string contactNo, string otp, string otpFor)
        {

            int contactNoLength = 0;
            if (contactNo != null)
            {
                contactNoLength = contactNo.Length;
            }
            if (contactNoLength == 10)
            {
                var valuesDiction = new Dictionary<string, string>();
                valuesDiction.Add("code", otp);
                valuesDiction.Add("phone", "9633223355");
                string templateParams = JsonConvert.SerializeObject(valuesDiction);

                await _whatsAppThirdPartyService.SendWhatsAppMessageUsingThirdPartyAPI(new WhatApiRequestWithAppAuthParam
                {
                    PhoneNumber = contactNo,
                    OTP = otp,
                    TemplateId = configuration.GetSection("WhatAppSettings").GetValue<string>("OTPTemplateId"),
                    Placeholders = templateParams,
                    SellerGuid = configuration.GetSection("WhatAppSettings").GetValue<string>("UUID"),
                    ApiUrl= configuration.GetSection("WhatAppSettings").GetValue<string>("WhatAppOTPApiUrl")
                });
            }

        }



        [HttpGet]

        public async Task<ActionResult> GetOtpForResetPassword(string phoneNumber)
        {
            try
            {

                int firstNum = phoneNumber[0];
                string otp = _smsService.GenerateRandomNo().ToString();
                string exist = await SaveOTP(phoneNumber, otp);
                var response = new ResponseObj();
                if (exist != "Not Exist")
                {
                    string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                    string OTPTemplate = configuration.GetSection("AppSettings").GetValue<string>("OTPTemplate");
                    string OTPSMS = string.Format(OTPMessage, "Servicenear", otp);


                    try
                    {
                        //_workB.SaveSMSLog(0, phoneNumber, OTPSMS, true, "", "OTP Message");
                        callWhatsAppThirdPartyApi(phoneNumber, otp, "Forgot Password");
                        response.Result = GeneralDTO.SuccessMessage;
                        response.ResponseData = "OTP SENT";
                    }
                    catch (Exception)
                    {


                    }

                    //if (_smsService.NotifySMS(phoneNumber, OTPSMS, OTPTemplate, 1))
                    //{
                    //    try
                    //    {
                    //        _workB.SaveSMSLog(0, phoneNumber, OTPSMS, true, "", "OTP Message");
                    //    }
                    //    catch (Exception ex) { }

                    //    response.Result = GeneralDTO.SuccessMessage;
                    //    response.ResponseData = "OTP SENT";
                    //}
                    //else
                    //{
                    //    response.Result = GeneralDTO.FailedMessage;
                    //    response.ResponseData = "OTP NOT SENT";
                    //}
                }
                else
                {
                    response.Result = GeneralDTO.FailedMessage;
                    response.ResponseData = "OTP SENT";
                }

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

        public async Task<ActionResult> ResetPassword([FromBody] ResetPassword request)
        {
            try
            {
                var response = new ResponseObj();
                response.Result = GeneralDTO.SuccessMessage;
                response.ResponseData = await _passwordConfig.ResetPassword(request);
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

        #region User Defined Functions 

        private async Task<string> SaveOTP(string PhoneNumber, string OTP)
        {
            OTPParam parm = new OTPParam();
            parm.PhoneNumber = PhoneNumber;
            parm.OTP = OTP.ToString();
            return await _staffBusiness.SaveGeneratedOTP(parm);

        }
        #endregion

        #region Message to Send Whatsapp Message Fixed
        /// <summary>
        /// To sent Common WhatsApp Message for customers
        /// </summary>
        /// <param name="numbers">Phone Numbers to sent in Comma Seprated</param>
        /// <param name="templateId"> Template From Tobe Online</param>
        /// <returns></returns>
        [HttpPost]

        public async Task<ActionResult> SendServicenearWhatsAppMessage(WhatsappFixedMessageParam parm)
        {
            try
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = GeneralDTO.SuccessMessage;
                foreach (var number in parm.Numbers.Split(','))
                {
                    string validNumber=_smsService.NormalizeWhatsAppNumber(number);
                    if (_smsService.IsValidWhatsAppNumber(validNumber))
                    {
                        await _whatsAppThirdPartyService.SendWhatsAppMessageUsingThirdPartyAPI(new WhatApiRequestWithAppAuthParam
                        {
                            PhoneNumber = validNumber,
                            TemplateId =parm.TemplateId,
                            Placeholders = "{\"name\":\"servicenear \"}",
                            SellerGuid = "34aa0d46-3f80-11f0-b744-42b8ad2dfb03",
                            ApiUrl = configuration.GetSection("WhatAppSettings").GetValue<string>("WhatAppOTPApiUrl")

                        });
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



        #endregion

    }
}
