using System.Threading.Tasks;
using Servicenear.ModelCore.Models;

namespace Servicenear.DataCore.IRepository
{
    public interface IDeviceLogRepository
    {
        Task<string> CreateDeviceLog(DeviceLogParam deviceLog);

        Task<DeviceLogParam> GetDeviceLogById(string uniqueId);

        Task<string> UpdateDeviceLog(DeviceLogParam deviceLog);
    }
}
