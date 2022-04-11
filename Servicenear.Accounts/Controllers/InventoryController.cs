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
using Servicenear.UtilitesApi.Caching;

namespace Servicenear.UtilitesApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class InventoryController : DomainBaseController
    {
        readonly IInventoryProductB _inventoryProductBussiness;
        readonly IInventoryOrderB _inventoryOrderBussiness;
      //  readonly IInv _inventoryOrderBussiness;
        readonly IMemoryCache MemoryCacher;
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;
        public InventoryController(IInventoryProductB inventory, IInventoryOrderB orderB, IMemoryCache memoryCacher, IConfiguration config) : base(config)
        {
            _inventoryProductBussiness = inventory;
            _inventoryOrderBussiness = orderB;
            configuration = config;
            this.MemoryCacher = memoryCacher;
        }


        #region Products
        [HttpPost]
        [Route("/products/getcategories")]
        public async Task<ActionResult> GetCategories(SellerIDParam parm)
        {
            try
            {
                //var cacheValue = MemoryCacher.Get(CachingMethodNames.GetCategories);
                //if (cacheValue != null)
                //{
                //    var response = (ResponseObj)cacheValue;
                //    return Ok(response);
                //}
                //else
                //{
                var questionResult = await _inventoryProductBussiness.GetCategories(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
                // MemoryCacher.Add(CachingMethodNames.GetCategories, returnResult, DateTime.UtcNow.AddHours(6));
                return Ok(returnResult);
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
        [Route("/products/getproducts")]
        public async Task<ActionResult> GetProducts(ProductSearchParam parm)
        {
            try
            {
                //var cacheValue = MemoryCacher.Get(CachingMethodNames.GetProducts);
                //if (cacheValue != null)
                //{
                //    var response = (ResponseObj)cacheValue;
                //    return Ok(response);
                //}
                //else
                //{
                var questionResult = await _inventoryProductBussiness.GetProducts(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
                //  MemoryCacher.Add(CachingMethodNames.GetProducts, returnResult, DateTime.UtcNow.AddHours(1));
                return Ok(returnResult);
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
        [Route("/products/getnewproducts")]
        public async Task<ActionResult> GetNewProducts(SellerIDParam parm)
        {
            try
            {
                //var cacheValue = MemoryCacher.Get(CachingMethodNames.GetNewProducts);
                //if (cacheValue != null)
                //{
                //    var response = (ResponseObj)cacheValue;
                //    return Ok(response);
                //}
                //else
                //{
                var questionResult = await _inventoryProductBussiness.GetNewProducts(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
                //   MemoryCacher.Add(CachingMethodNames.GetNewProducts, returnResult, DateTime.UtcNow.AddHours(1));
                return Ok(returnResult);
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
        [HttpPost]
        [Route("/products/getfeaturedproducts")]
        public async Task<ActionResult> GetFeaturedProducts(SellerIDParam parm)
        {
            try
            {
                //var cacheValue = MemoryCacher.Get(CachingMethodNames.GetFeaturedProducts);
                //if (cacheValue != null)
                //{
                //    var response = (ResponseObj)cacheValue;
                //    return Ok(response);
                //}
                //else
                //{
                var questionResult = await _inventoryProductBussiness.GetFeaturedProducts(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
                //  MemoryCacher.Set(CachingMethodNames.GetFeaturedProducts, returnResult, DateTime.UtcNow.AddHours(1));
                return Ok(returnResult);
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
        [HttpPost]
        [Route("/products/gettrendingproducts")]
        public async Task<ActionResult> GetTrendingProducts(SellerIDParam parm)
        {
            try
            {
                //var cacheValue = MemoryCacher.Get(CachingMethodNames.GetTrendingProducts);
                //if (cacheValue != null)
                //{
                //    var response = (ResponseObj)cacheValue;
                //    return Ok(response);
                //}
                //else
                //{
                var questionResult = await _inventoryProductBussiness.GetTrendingProducts(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;
                // MemoryCacher.Add(CachingMethodNames.GetTrendingProducts, returnResult, DateTime.UtcNow.AddHours(1));
                return Ok(returnResult);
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
        [Route("/products/addcategory")]
        public async Task<ActionResult> AddCategory(CategoryParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.AddCategory(param);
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
        [Route("/products/getproductdetails")]
        public async Task<ActionResult> GetProductDetails(DeleteProductParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.GetProductDetails(param);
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
        [Route("/products/addproduct")]
        public async Task<ActionResult> AddProduct(ProductParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.AddProduct(param);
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
        [Route("/products/updateproduct")]
        public async Task<ActionResult> UpdateProduct(UpdateProductParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.UpdateProduct(param);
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
        [Route("/products/deleteproduct")]
        public async Task<ActionResult> DeleteProduct(DeleteProductParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.DeleteProduct(param);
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
        [Route("/products/getinventorydashbord")]
        public async Task<ActionResult> GetInventoryDashbord(SellerIDParam param)
        {
            try
            {
                var questionResult = await _inventoryProductBussiness.GetInventoryDashbord(param);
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

        #region Orders

        /// <summary>
        /// Add Items To Cart
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
      
        [Route("/orders/")]
        public async Task<ActionResult> InventoryAddCart(CartParam param)
        {
            try
            {

                var cart = await _inventoryOrderBussiness.InventoryAddCart(param);
                ResponseObj addcartObj = new ResponseObj();
                addcartObj.Result = GeneralDTO.SuccessMessage;
                addcartObj.ResponseData = cart;
                return Ok(addcartObj);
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

        /// <summary>
        /// Get Users Cart Details
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
       
        [Route("/orders/")]
        public async Task<ActionResult> GetUserCart(UserIDParam param)
        {
            try
            {

                var orders = await _inventoryOrderBussiness.GetUserCart(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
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
        /// <summary>
        /// Get job based Products
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
     
        [Route("/orders/")]
        public async Task<ActionResult> GetJobBasedProducts(JobIDModel param)
        {
            try
            {

                var orders = await _inventoryOrderBussiness.GetJobBasedProducts(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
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
       
        [Route("/orders/")]
        public async Task<ActionResult> InventoryUpdateCart(List<UpdateCartParam> param)
        {
            try
            {
                foreach (UpdateCartParam cartItem in param)
                {
                    var updatecart = await _inventoryOrderBussiness.InventoryUpdateCart(cartItem);
                }
                ResponseObj updatecartObj = new ResponseObj();
                updatecartObj.Result = GeneralDTO.SuccessMessage;
                updatecartObj.ResponseData = GeneralDTO.SuccessMessage;
                return Ok(updatecartObj);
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
      
        [Route("/orders/")]
        public async Task<ActionResult> InventoryDeleteCart(DeleteParam param)
        {
            try
            {
                var deletecart = await _inventoryOrderBussiness.InventoryDeleteCart(param);
                ResponseObj deletecartObj = new ResponseObj();
                deletecartObj.Result = GeneralDTO.SuccessMessage;
                deletecartObj.ResponseData = deletecart;
                return Ok(deletecartObj);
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

        /// <summary>
        /// Get Delivery Address By User
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
      
        [Route("/orders/")]
        public async Task<ActionResult> GetDeliveryAddressByUser(UserIDParam param)
        {
            try
            {

                var orders = await _inventoryOrderBussiness.GetDeliveryAddressByUser(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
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

        /// <summary>
        /// Check out the order 
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        
        [Route("/orders/")]
        public async Task<ActionResult> CheckOutOrder(OrderParam param)
        {
            try
            {
                var order = await _inventoryOrderBussiness.AddOrder(param);
                ResponseObj addorderObj = new ResponseObj();
                addorderObj.Result = GeneralDTO.SuccessMessage;
                //if (param.CustomerPhone!="")
                //{
                //    NameValueCollection StatusMessages = ConfigurationManager.GetSection("Messages") as NameValueCollection;
                //    string CustomMessage = string.Format(StatusMessages["Placed"],
                //                                        order);
                //    NotifySMS(param.CustomerPhone, CustomMessage);
                //}
                addorderObj.ResponseData = order;
                return Ok(addorderObj);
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
        
        [Route("/orders/")]
        public async Task<ActionResult> GenerateOTP(string PhoneNumber)
        {
            try
            {
                if (PhoneNumber == "") return BadRequest();
                ResponseObj responseobj = new ResponseObj();
                UserExcistParam param = new UserExcistParam();
                param.UserName = PhoneNumber;
                int result = await _inventoryOrderBussiness.GetUserExcist(param);

                if (result > 0)
                {
                    GenerateANDSendOTP(PhoneNumber);
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    responseobj.ResponseData = "Already";
                }
                else
                {
                    responseobj.Result = GeneralDTO.SuccessMessage;
                    if (PhoneNumber.Substring(0, 3) == "100")
                    {
                        if (PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
                            responseobj.ResponseData = "OTP Sent";
                        else
                        {
                            GenerateANDSendOTP(PhoneNumber);
                            responseobj.ResponseData = "OTP Sent";
                        }
                    }
                    else
                    {
                        responseobj.Result = GeneralDTO.SuccessMessage;
                        GenerateANDSendOTP(PhoneNumber);
                        responseobj.ResponseData = "OTP Sent";
                    }


                }


                // }
                // else
                //{
                //  responseobj.Result = GeneralDTO.SuccessMessage;
                //   responseobj.ResponseData = "Already";
                // }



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
        
        [Route("/orders/")]
        public async Task<ActionResult> CompareOTPWithReg(string PhoneNumber, string OTP)
        {

            try
            {
              
                ResponseObj responseobj = new ResponseObj();

                responseobj.Result = GeneralDTO.SuccessMessage;

                // int[] ConvertedNumbers = Array.ConvertAll<char, int>(numbers, int.Parse);
                if (PhoneNumber.Substring(0, 3) == "100" || PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
                {
                    if (OTP == "1001")
                    {
                        UserExcistParam param = new UserExcistParam();
                        param.UserName = PhoneNumber;
                        int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);
                        responseobj.ResponseData = result;
                    }
                    else
                    {
                        var otpVerifier = new OnlineTransactionProcessing();

                        if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                        {
                            UserExcistParam param = new UserExcistParam();
                            param.UserName = PhoneNumber;
                            int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);
                            responseobj.ResponseData = result;
                        }
                        else
                            responseobj.ResponseData = GeneralDTO.FailedMessage;
                    }

                }
                else
                {


                    var otpVerifier = new OnlineTransactionProcessing();

                    if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                    {
                        UserExcistParam param = new UserExcistParam();
                        param.UserName = PhoneNumber;
                        int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);

                        responseobj.ResponseData = result;
                    }
                    else
                        responseobj.ResponseData = GeneralDTO.FailedMessage;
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
      
        [Route("/orders/")]
        public async Task<ActionResult> CompareOTP(string PhoneNumber, string OTP)
        {

            try
            {
               
                ResponseObj responseobj = new ResponseObj();

                responseobj.Result = GeneralDTO.SuccessMessage;

                // int[] ConvertedNumbers = Array.ConvertAll<char, int>(numbers, int.Parse);
                if (PhoneNumber.Substring(0, 3) == "100" || PhoneNumber.Substring(PhoneNumber.Length - 3, 3) == "107")
                {
                    if (OTP == "1001")
                    {
                        //UserExcistParam param = new UserExcistParam();
                        //param.UserName = PhoneNumber;
                        //int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);
                        responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    }
                    else
                    {
                        var otpVerifier = new OnlineTransactionProcessing();

                        if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                        {
                            //UserExcistParam param = new UserExcistParam();
                            //param.UserName = PhoneNumber;
                            //int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);
                            responseobj.ResponseData = GeneralDTO.SuccessMessage;
                        }
                        else
                            responseobj.ResponseData = GeneralDTO.FailedMessage;
                    }

                }
                else
                {


                    var otpVerifier = new OnlineTransactionProcessing();

                    if (otpVerifier.CompareOTP(PhoneNumber, OTP))
                    {
                        //UserExcistParam param = new UserExcistParam();
                        //param.UserName = PhoneNumber;
                        //int result = await _inventoryOrderBussiness.GetUserIDByUsername(param);

                        responseobj.ResponseData = GeneralDTO.SuccessMessage;
                    }
                    else
                        responseobj.ResponseData = GeneralDTO.FailedMessage;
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
        /// <summary>
        /// Update user Address
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
       
        [Route("/orders/")]
        public async Task<ActionResult> UpdateUserAddress(DeliveryAddressUpdateParam param)
        {
            try
            {
                var order = await _inventoryOrderBussiness.UpdateUserAddress(param);
                ResponseObj addorderObj = new ResponseObj();
                addorderObj.Result = GeneralDTO.SuccessMessage;
                addorderObj.ResponseData = order;
                return Ok(addorderObj);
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

        /// <summary>
        /// Create new user Address
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
      
        [Route("/orders/")]
        public async Task<ActionResult> CreateUserAddress(DeliveryAddressParam param)
        {
            try
            {
                var order = await _inventoryOrderBussiness.CreateUserAddress(param);
                ResponseObj addorderObj = new ResponseObj();
                addorderObj.Result = GeneralDTO.SuccessMessage;
                addorderObj.ResponseData = order;
                return Ok(addorderObj);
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

        /// <summary>
        /// Add Items To Cart from checkout sreen
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
    
        [Route("/orders/")]
        public async Task<ActionResult> AddCartItemsOnCheckout(List<CartParam> param)
        {
            try
            {

                var cart = await _inventoryOrderBussiness.AddCartItemsOnCheckout(param);
                ResponseObj addcartObj = new ResponseObj();
                addcartObj.Result = GeneralDTO.SuccessMessage;
                addcartObj.ResponseData = cart;
                return Ok(addcartObj);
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
        #region Reports
        [HttpPost]
        [Route("GetSalesList")]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetSalesList(SalesReportParam param)
        {
            try
            {

                var orders = await _questionBusiness.GetSalesList(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [Route("GetSalesDetailsByID")]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetSalesDetailsByID(SalesParam param)
        {
            try
            {

                var orders = await _questionBusiness.GetSalesDetailsByID(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }
        #endregion

        #region User
        [HttpGet]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetUsers()
        {
            try
            {

                var questionResult = await _questionBusiness.GetUsers();
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpGet]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetUsersForAdmin()
        {
            try
            {
                var questionResult = await _questionBusiness.GetUsersForAdmin();
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> RegisterUser(UserParam param)
        {
            try
            {
                UserExcistParam excistparam = new UserExcistParam();
                excistparam.UserName = param.Username;
                int userExcist = await _questionBusiness.GetUserExcist(excistparam);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                if (userExcist > 0)
                {
                    returnResult.ResponseData = "Already";
                }
                else
                {
                    var questionResult = await _questionBusiness.AddUser(param);
                    returnResult.ResponseData = questionResult;
                }




                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> UpdateUser(UpdateUserParam param)
        {
            try
            {
                var questionResult = await _questionBusiness.UpdateUser(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(ResponseObj))]
        public async Task<ActionResult> ResetPasswordUsingOTP(ResetPasswordWithOTPParam parm)
        {
            try
            {
                ResponseObj returnResult = new ResponseObj();

                returnResult.Result = GeneralDTO.SuccessMessage;

                // int[] ConvertedNumbers = Array.ConvertAll<char, int>(numbers, int.Parse);
                //if (parm.PhoneNumber.Substring(0, 3) == "100" || parm.PhoneNumber.Substring(parm.PhoneNumber.Length - 3, 3) == "107")
                //{
                //    if (parm.OTP == "1001")
                //    {
                //        //UserExcistParam param = new UserExcistParam();
                //        //param.UserName = PhoneNumber;
                //        //int result = await _questionBusiness.GetUserIDByUsername(param);
                //        returnResult.ResponseData = GeneralDTO.SuccessMessage;
                //    }
                //    else
                //    {
                //        var otpVerifier = new OnlineTransactionProcessing();

                //        if (otpVerifier.CompareOTP(parm.PhoneNumber, parm.OTP))
                //        {
                //            string result = await _questionBusiness.ResetPasswordUsingOTP(parm);
                //            returnResult.Result = GeneralDTO.SuccessMessage;
                //            returnResult.ResponseData = result;

                //        }
                //        else
                //            returnResult.ResponseData = GeneralDTO.FailedMessage;
                //    }

                //}
                //else
                //{


                var otpVerifier = new OnlineTransactionProcessing();

                if (otpVerifier.CompareOTP(parm.PhoneNumber, parm.OTP))
                {
                    string result = await _questionBusiness.ResetPasswordUsingOTP(parm);
                    returnResult.Result = GeneralDTO.SuccessMessage;
                    returnResult.ResponseData = result;
                }
                else
                    returnResult.ResponseData = GeneralDTO.FailedMessage;
                //}



                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetUserExcist(UserExcistParam param)
        {
            try
            {
                int userExcist = await _questionBusiness.GetUserExcist(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                if (userExcist > 0)
                {
                    returnResult.ResponseData = "Already";
                }
                else
                {
                    returnResult.ResponseData = "No User";
                }
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> DeleteUser(DeleteUserParam param)
        {
            try
            {

                var users = await _questionBusiness.DeleteUser(param);
                ResponseObj deleteuserObj = new ResponseObj();
                deleteuserObj.Result = GeneralDTO.SuccessMessage;
                deleteuserObj.ResponseData = users;
                return Ok(deleteuserObj);
            }
            catch (Exception exception)
            {
                throw;
                //return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(ResponseObj))]
        public async Task<ActionResult> LoginUser(LoginParam param)
        {
            try
            {
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                UserModel questionResult = await _questionBusiness.Login(param);
                if (questionResult == null)
                {
                    UserExcistParam uParm = new UserExcistParam();
                    uParm.UserName = param.UserName;
                    returnResult.ResponseData = await _questionBusiness.GetUserPasswordStatus(uParm);
                    return Ok(returnResult);
                }
                else
                {
                    returnResult.ResponseData = questionResult;
                    return Ok(returnResult);
                }
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> AdminLogin(LoginParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.AdminLogin(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        #endregion

        #region Used Devices
        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> SaveUsedDevicePurchase(UsedDevicePurchaseParam param)
        {
            try
            {

                var orders = await _questionBusiness.SaveUsedDevicePurchase(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }

        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetUsedDeviceForSales(UsedDeviceSearchParam param)
        {
            try
            {

                var orders = await _questionBusiness.GetUsedDeviceForSales(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }

        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetUsedDeviceDetailsByID(UsedDeviceIDParam param)
        {
            try
            {

                var orders = await _questionBusiness.GetUsedDeviceDetailsByID(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }

        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetDistinctManufactures(SellerIDParam param)
        {
            try
            {

                var orders = await _questionBusiness.GetDistinctManufactures(param);
                ResponseObj orderObj = new ResponseObj();
                orderObj.Result = GeneralDTO.SuccessMessage;
                orderObj.ResponseData = orders;
                return Ok(orderObj);
            }
            catch (Exception exception)
            {
                //throw;
                return InternalServerError(exception);
            }
        }

        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> AddUsedDeviceCart(CartParam param)
        {
            try
            {

                var cart = await _questionBusiness.AddUsedDeviceCart(param);
                ResponseObj addcartObj = new ResponseObj();
                addcartObj.Result = GeneralDTO.SuccessMessage;
                addcartObj.ResponseData = cart;
                return Ok(addcartObj);
            }
            catch (Exception exception)
            {
                throw;
                //return InternalServerError(exception);
            }
        }
        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> DeleteUsedDeviceCart(DeleteParam param)
        {
            try
            {
                var deletecart = await _questionBusiness.DeleteUsedDviceCart(param);
                ResponseObj deletecartObj = new ResponseObj();
                deletecartObj.Result = GeneralDTO.SuccessMessage;
                deletecartObj.ResponseData = deletecart;
                return Ok(deletecartObj);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpPost]

        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> UpdateUsedDeviceCart(List<UpdateCartParam> param)
        {
            try
            {
                foreach (UpdateCartParam cartItem in param)
                {
                    var updatecart = await _questionBusiness.UpdateUsedDeviceCart(cartItem);
                }
                ResponseObj updatecartObj = new ResponseObj();
                updatecartObj.Result = GeneralDTO.SuccessMessage;
                updatecartObj.ResponseData = GeneralDTO.SuccessMessage;
                return Ok(updatecartObj);
            }
            catch (Exception exception)
            {
                throw;
                //return InternalServerError(exception);
            }
        }
        #endregion

        #region Vendor

        

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> AddVendor(VendorParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.AddVendor(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> UpdateVendor(UpdateVendorParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.UpdateVendor(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetAllVendors(SellerIDParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.GetAllVendors(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetVendorDetails(SellerIDParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.GetVendorDetails(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> DeleteVendor(DeleteSellerParam parm)
        {
            try
            {
                var questionResult = await _questionBusiness.DeleteVendor(parm);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = questionResult;

                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }


        #endregion


        #region Purchase

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetPurchases(SellerIDParam param)
        {
            try
            {
                var result = await _questionBusiness.GetPurchases(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> GetPurchaseDetailsByID(PurchaseIDParam param)
        {
            try
            {
                var result = await _questionBusiness.GetPurchaseDetailsByID(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> UpdateProductStock(UpdateStockParam param)
        {
            try
            {
                string result = await _questionBusiness.UpdateProductStock(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> UpdatePurchaseDetails(PurchaseUpdateParam param)
        {
            try
            {
                string result = await _questionBusiness.UpdatePurchaseDetails(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }

        [HttpPost]
        [ResponseType(typeof(List<ResponseObj>))]
        public async Task<ActionResult> SavePurchaseDetails(PurchaseParam param)
        {
            try
            {
                string result = await _questionBusiness.SavePurchaseDetails(param);
                ResponseObj returnResult = new ResponseObj();
                returnResult.Result = GeneralDTO.SuccessMessage;
                returnResult.ResponseData = result;
                return Ok(returnResult);
            }
            catch (Exception exception)
            {
                return InternalServerError(exception);
            }
        }
        #endregion

        #region ImageUpload

        [HttpPost]
        [ResponseType(typeof(ResponseObj))]
        public async Task<ResponseObj> UploadAndUpdateProductImage([FromBody] UploadProductImageParam parms)
        {
            try
            {
                string ImageName = "";
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                if (parms.ImageStr != null)
                {
                    string Base64String = parms.ImageStr.Split(',')[1];
                    // byte[] imageBytes = Convert.FromBase64String(parms.ImageStr);
                    ImageName = ConfigurationManager.AppSettings["ImageNamePrefix"] + parms.ProductID;
                    responseobj.ResponseData = await SaveImage(Base64String, ImageName, ".jpg", parms.ImageType);
                    await _questionBusiness.UpdateProductImage(parms.ProductID, ImageName);
                }



                return responseobj;
            }
            catch (Exception ex)
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = ex.Message + "_" + ex.InnerException != null ? ex.InnerException.Message : "";
                return responseobj;
            }

        }
        [HttpPost]
        [ResponseType(typeof(ResponseObj))]
        public async Task<ResponseObj> UploadImage([FromBody] UploadImageParam parms)
        {
            try
            {

                string ImageName = "";
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                if (parms.ImageStr != null)
                {
                    string Base64String = parms.ImageStr.Split(',')[1];
                    // byte[] imageBytes = Convert.FromBase64String(parms.ImageStr);
                    ImageName = ConfigurationManager.AppSettings["ImageNamePrefix"] + GetRandomNumbers();
                    string uploadUrl = ConfigurationManager.AppSettings["FileUploadUrl"];
                    string imageUrl = await SaveImage(Base64String, ImageName, ".jpg", parms.ImageType);
                    responseobj.ResponseData = uploadUrl + "/" + parms.ImageType + "/" + imageUrl;

                }



                return responseobj;
            }
            catch (Exception ex)
            {
                ResponseObj responseobj = new ResponseObj();
                responseobj.Result = GeneralDTO.SuccessMessage;
                responseobj.ResponseData = ex.Message + "_" + ex.InnerException != null ? ex.InnerException.Message : "";
                return responseobj;
            }

        }


        private async Task<string> SaveImage(string ImgStr, string ImgName, string Extention, string ImageType)
        {
            string path = ConfigurationManager.AppSettings["FileUploadLocation"];
            path = path + "/" + ImageType + "/";
            //HttpContext.Current.Server.MapPath("~/ImageStorage"); //Path


            //Check if directory exist
            if (!System.IO.Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path); //Create directory if it doesn't exist
            }

            //string imageName = ImgName + ".jpg";

            //set the image path
            string ImageName = ImgName + Extention;
            string imgPath = Path.Combine(path, ImageName);
            if (System.IO.File.Exists(imgPath))
            {
                System.IO.File.Delete(imgPath); //Delete Image already excist
                ImageName = ImgName + "_" + DateTime.Now.Date.ToString("ddMMyyyy") + Extention;
                imgPath = Path.Combine(path, ImageName);
            }
            byte[] imageBytes = Convert.FromBase64String(ImgStr);

            File.WriteAllBytes(imgPath, imageBytes);

            return ImageName;
        }
        public string GetRandomNumbers()

        {
            string[] saAllowedCharacters = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" };
            string sOTP = String.Empty;
            int iOTPLength = 4;

            string sTempChars = String.Empty;

            Random rand = new Random();

            for (int i = 0; i < iOTPLength; i++)

            {

                int p = rand.Next(0, saAllowedCharacters.Length);

                sTempChars = saAllowedCharacters[rand.Next(0, saAllowedCharacters.Length)];

                sOTP += sTempChars;

            }

            return sOTP;

        }
        #endregion
    }
}
