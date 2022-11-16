using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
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
using Newtonsoft.Json;
using Servicenear.BussinessCore.Implementations;
using Servicenear.BussinessCore.Interfaces;

using Servicenear.ModelCore.Models;

using Servicenear.UtilitesApi.App_Start;
using Servicenear.UtilitesApi.Controllers;
using Servicenear.UtilitesApi.Utilities;

namespace Servicenear.UtilitesApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class WorkBookingController : DomainBaseController
    {
      

      

        #region Ctor
        readonly IBookingB _bookingB;
        readonly INotificationService _smsService;
        readonly IWorkOrderB _WorkOrderB;
        readonly IConfiguration configuration;



        public WorkBookingController(IBookingB bookingB, IWorkOrderB workOrderB ,INotificationService smsService,IConfiguration config) : base(config)
        {
            configuration = config;
            _bookingB = bookingB;
            _smsService = smsService;
            _WorkOrderB = workOrderB;
        }
        #endregion


        [HttpPost]
        
        public async Task<ActionResult> SaveWorkOrderBooking(WorkOrderBookingParam Parms)
        {
            string result = await _bookingB.SaveWorkOrderBooking(Parms);
            ResponseObj responseObj = new ResponseObj();
            responseObj.ResponseData = result;
            responseObj.Result = GeneralDTO.SuccessMessage;
            if (result == GeneralDTO.SuccessMessage)
            {

                try
                {
                    #region old code for messaging
                

                    // var ShortnUrl = await shortUrlService.ShortenUrl(longUrl);
                    BranchCustomerCareForSMS CustomerCare = await _WorkOrderB.GetBranchCustomerCare(Convert.ToInt32(Parms.BranchID));
                    string CustomMessage = "";
                    //Remove once New API with branchtype is live 
                    string Modelname = "";
                    if (Parms.Manufacture != "")
                    {
                        Modelname = Parms.Manufacture;
                    }
                    else
                    {
                        Modelname = Parms.PhoneModel;
                    }
                    string PickUpMessage = configuration.GetSection("AppSettings").GetValue<string>("PickUpMessage");
                    string PickUpMessageTemplate = configuration.GetSection("AppSettings").GetValue<string>("PickUpMessageTemplate");
                    CustomMessage = string.Format(PickUpMessage,
                                           Parms.BranchName, Modelname,
                                           CustomerCare.ContactNo);

                    _smsService.NotifySMS(Parms.PhoneNumber, CustomMessage, PickUpMessageTemplate, 1);
                    try
                    {
                        _WorkOrderB.SaveSMSLog(Convert.ToInt32(Parms.BranchID), Parms.PhoneNumber, CustomMessage, true, result, "Pick Up Order");
                    }
                    catch (Exception ex) { }
                    #endregion
                }
                catch (Exception)
                {
                    responseObj.ResponseData = result;
                    responseObj.Result = GeneralDTO.FailedMessage;

                }
                //}



            }
            return Ok(responseObj);

        }
        [HttpPost]
        
        public async Task<ActionResult> GetWorkBookings(BookingSearchParam Parms)
        {
            
            try
            {
                var result = await _bookingB.GetWorkBookings(Parms);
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
        
        public async Task<ActionResult> GetWorkBookingsByID(WorkBookingIDParam Parms)
        {
            

            try
            {
                var result = await _bookingB.GetWorkBookingsByID(Parms);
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
