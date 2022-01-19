using Ecommerse.Model.Models;
using System.Threading.Tasks;

namespace Ecommerse.Bussiness.Interfaces
{
    public interface IPassword
    {
        Task<string> GenerateOtpUser(string phoneNumber);
        Task<ResponseObj> ResetPassword(ResetPassword reset);
    }
}
