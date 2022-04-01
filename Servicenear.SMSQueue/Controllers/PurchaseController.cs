using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Ecommerse.API.Controllers;
using Ecommerse.BussinessCore.Interfaces;
using Ecommerse.Model.Models;
using Framework.Shared;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Ecommerse.APICore.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class PurchaseController : DomainBaseController
    {
        readonly IPurchaseB _purchaseBusiness;
        readonly IConfiguration configuration;
        public PurchaseController(IPurchaseB purchase, IConfiguration config) : base(config)
        {
            _purchaseBusiness = purchase;
            configuration = config;
        }

        #region Purchase

        [HttpPost]
      
        public async Task<ActionResult> GetPurchases(BranchIDParam param)
        {
            try
            {
                var result = await _purchaseBusiness.GetPurchases(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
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
       
        public async Task<ActionResult> GetPurchaseDetailsByID(PurchaseIDParam param)
        {
            try
            {
                var result = await _purchaseBusiness.GetPurchaseDetailsByID(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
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
      
        public async Task<ActionResult> UpdateProductStock(UpdateStockParam param)
        {
            try
            {
                string result = await _purchaseBusiness.UpdateProductStock(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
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
     
        public async Task<ActionResult> UpdatePurchaseDetails(PurchaseUpdateParam param)
        {
            try
            {
                string result = await _purchaseBusiness.UpdatePurchaseDetails(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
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
        
        public async Task<ActionResult> SavePurchaseDetails(PurchaseParam param)
        {
            try
            {
                string result = await _purchaseBusiness.SavePurchaseDetails(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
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
