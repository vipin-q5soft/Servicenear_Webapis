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
using Servicenear.BussinessCore.Interfaces;
using Servicenear.ModelCore.Models;

namespace Servicenear.UtilitesApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MbillController : DomainBaseController
    {
        readonly IMbillB _mbillB;

        //readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public MbillController(IMbillB mbillB, IConfiguration config) : base(config)
        {
            _mbillB = mbillB;
            configuration = config;
            //this.MemoryCacher = memoryCacher;
        }
        [HttpPost]
        public async Task<ActionResult> CheckCustomerPasscode(PasscodeParms Parms)
        {
            try
            {
                var result = await _mbillB.CheckCustomerPasscode(Parms);
                ResponseObj response = new ResponseObj();
                response.ResponseData = result;
                response.Result = GeneralDTO.SuccessMessage;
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
        [HttpGet]
        public async Task<ActionResult> GetShopNameByPasscode(string Passcode)
        {
            try
            {
                var result = await _mbillB.GetShopNameByPasscode(Passcode);
                ResponseObj response = new ResponseObj();
                response.ResponseData = result;
                response.Result = GeneralDTO.SuccessMessage;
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
