
using Servicenear.ModelCore.Models;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IPasswordB
    {
        Task<string> GenerateOtpUser(string phoneNumber);
        Task<ResponseObj> ResetPassword(ResetPassword reset);
    }
}
