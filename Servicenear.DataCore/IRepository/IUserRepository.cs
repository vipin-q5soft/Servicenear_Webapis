using Servicenear.ModelCore.Models;

using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface IUserRepository
    {
        Task<ResponseObj> ResetPassword(ResetPassword resetRequest);
    }
}