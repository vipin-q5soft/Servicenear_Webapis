using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.BussinessCore.Implementations
{
    public class DeviceLogB : IDeviceLogB
    {
        readonly IDeviceLogRepository deviceLogRepository;

        public DeviceLogB(IDeviceLogRepository devicerepository)
        {
            deviceLogRepository = devicerepository;
        }
        public async Task<string> CreateDeviceLog(DeviceLogParam deviceLog)
        {
            deviceLog.UUID = GenerateUniqueClientId(deviceLog);
            var uuid = await deviceLogRepository.CreateDeviceLog(deviceLog);
            return uuid;
        }

        public Task<IEnumerable<DeviceLogParam>> GetDeviceLog(DeviceLogSearchFilter filter)
        {
            return deviceLogRepository.GetDeviceLog(filter);
        }

        public async Task<string> UpsertDeviceLog(DeviceLogParam deviceLog)
        {
           
            var existingDeviceLog = await deviceLogRepository.GetDeviceLogById(deviceLog.UUID);
            if (existingDeviceLog == null)
            {
                //Create new device log with all the info
                await CreateDeviceLog(deviceLog);
            }
            else
            {
                //Upsert
                await deviceLogRepository.UpdateDeviceLog(deviceLog);
            }
            return deviceLog.UUID;
        }

        private string GenerateUniqueClientId(DeviceLogParam deviceLog)
        {
            return Guid.NewGuid().ToString();
        }

    }




}