using System.Threading.Tasks;
using Servicenear.ModelCore.Models;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IDeviceLogB
    {
         Task<string> CreateDeviceLog(DeviceLogParam deviceLog);

         Task<string> UpsertDeviceLog(DeviceLogParam deviceLog);
    }
}