
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface ISuperAdminRepository
    {
        Task<CurrentUser> SuperAdminLoginAsync(LoginSearchParams parms, string LastUpdateDate);
        Task<IEnumerable<BranchUserModel>> GetUsersForSuperAdmin(BranchModel branch);
        Task<string> MakeSuperAdmin(SuperAdminModel StaffMasterModel);

    }
}
