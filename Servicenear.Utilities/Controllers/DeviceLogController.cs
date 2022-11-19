using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.ModelCore.Models;

namespace Servicenear.UtilitesApi.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DeviceLogController : DomainBaseController
    {
        readonly IConfiguration configuration;
        readonly IWebHostEnvironment env;

        readonly IDeviceLogB deviceLogB;
        public DeviceLogController(IConfiguration config, IDeviceLogB deviceLog) : base(config)
        {

            configuration = config;
            deviceLogB = deviceLog;
        }

        /// <summary>
        /// Create / Update user device Log
        /// </summary>
        /// <param name="deviceLog"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UserDeviceLog([FromBody] DeviceLogParam deviceLog)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrWhiteSpace(deviceLog.UUID))
                return await WrapSingleResult(() => deviceLogB.CreateDeviceLog(deviceLog));
            else
                return await WrapSingleResult(() => deviceLogB.UpsertDeviceLog(deviceLog));

        }

        /// <summary>
        /// Admin
        /// </summary>
        /// <param name="deviceLog"></param>
        /// <returns></returns>
        //[Authorize]
        [HttpPost]
        public async Task<IActionResult> GetDeviceLog(DeviceLogSearchFilter filter)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            return await WrapSingleResult(() => deviceLogB.GetDeviceLog(filter));


        }
    }
}