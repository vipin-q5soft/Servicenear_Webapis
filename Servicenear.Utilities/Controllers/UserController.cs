using Business.Shared.Security;
using Framework.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;

using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Servicenear.BussinessCore.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Hosting;
using Servicenear.ModelCore.Models;
using System.ComponentModel.DataAnnotations;
using Servicenear.BussinessCore.Implementations;
using Business.Shared.sms;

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
        public UserController(IPasswordB password, IMemoryCache memoryCacher, IConfiguration config, INotificationService smsService, IStaffB staffBusiness, IWorkOrderB workB) : base(config)
        {
            _staffBusiness = staffBusiness;
            _passwordConfig = password;
            configuration = config;
            _smsService = smsService;
            _workB = workB;
            this.MemoryCacher = memoryCacher;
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

                    if (_smsService.NotifySMS(phoneNumber, OTPSMS, OTPTemplate, 1))
                    {
                        try
                        {
                            _workB.SaveSMSLog(0, phoneNumber, OTPSMS, true, "", "OTP Message");
                        }
                        catch (Exception ex) { }

                        response.Result = GeneralDTO.SuccessMessage;
                        response.ResponseData = "OTP SENT";
                    }
                    else
                    {
                        response.Result = GeneralDTO.FailedMessage;
                        response.ResponseData = "OTP NOT SENT";
                    }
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

    }
}
