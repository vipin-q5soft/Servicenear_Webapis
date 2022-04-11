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

namespace Servicenear.UtilitesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class UserController : DomainBaseController
    {
        readonly IPasswordB _passwordConfig;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public UserController(IPasswordB password, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _passwordConfig = password;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }


        [HttpPost]
      
        public async Task<ActionResult> GetOtpForResetPassword([FromBody] ResetPasswordParam param)
        {
            try
            {
                var otp = await _passwordConfig.GenerateOtpUser(param.PhoneNumber);

                string OTPMessage = configuration.GetSection("AppSettings").GetValue<string>("OTPMessage");
                string OTPSMS = string.Format(OTPMessage, otp);
                var response = new ResponseObj();
                response.Result = NotifySMS(param.PhoneNumber, OTPSMS,"OTP");
                response.ResponseData = "OTP SENT";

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
                response.Result = GeneralDTO.FailedMessage;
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

       
    }
}
