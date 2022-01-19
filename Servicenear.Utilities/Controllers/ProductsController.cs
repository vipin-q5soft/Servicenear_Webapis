using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Servicenear.LoyalityModule.Controllers;
using Servicenear.LoyalityModule.Caching;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.ModelCore.Models;
using Framework.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;

namespace Servicenear.LoyalityModule.Controllers
{

    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ProductsController : DomainBaseController
    {
        readonly IProductB _product;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public ProductsController(IProductB product, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _product = product;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }
        #region Products

        [HttpPost]
        public async Task<ActionResult> AddCategory(CategoryInsertParam param)
        {
            try
            {
                var questionResult = await _product.AddCategory(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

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
        public async Task<ActionResult> UpdateCategory(CategoryUpdateParam param)
        {
            try
            {
                var questionResult = await _product.UpdateCategory(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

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
        public async Task<ActionResult> UpdatePriceOfBulkItems(List<ProductPriceUpdateParam> parm)
        {
            try
            {

                var result = await _product.UpdatePriceByItems(parm);
                ResponseObj promotionalCodeObj = new ResponseObj();
                promotionalCodeObj.Result = GeneralDTO.SuccessMessage;
                promotionalCodeObj.ResponseData = result;

                return Ok(promotionalCodeObj);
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
        public async Task<ActionResult> GetAllProducts(SellerIDParam parm)
        {
            ResponseObj response = new ResponseObj();
            response.Result = GeneralDTO.SuccessMessage;
            response.ResponseData = await GetAllProductsBySeller(parm);
            return Ok(response);
        }

        private async Task<object> GetAllProductsBySeller(SellerIDParam parm)
        {
            try
            {
                var questionResult = await _product.GetAllProducts(parm);
                return questionResult;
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
        public async Task<ActionResult> DeleteCategory(DeleteParam param)
        {
            try
            {
                var questionResult = await _product.DeleteCategory(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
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
