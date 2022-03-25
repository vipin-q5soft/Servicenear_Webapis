using Servicenear.ModelCore.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface ISuperAdminB
    {
        Task<CurrentUser> SuperAdminLoginAsync(LoginSearchParams parms,string LastUpdatedData);
        Task<IEnumerable<BranchUserModel>> GetUsersForSuperAdmin(BranchModel parm);
        Task<string> MakeSuperAdmin(SuperAdminModel StaffMasterModel);
    }
}
