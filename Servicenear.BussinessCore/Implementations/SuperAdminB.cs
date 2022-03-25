
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class SuperAdminB : ISuperAdminB
    {
        readonly ISuperAdminRepository _superAdminRepo;

        public SuperAdminB(ISuperAdminRepository superRepository)
        {
            _superAdminRepo = superRepository;
        }
        public Task<CurrentUser> SuperAdminLoginAsync(LoginSearchParams parms, string LastUpdatedData)
        {
            return _superAdminRepo.SuperAdminLoginAsync(parms, LastUpdatedData);

        }
        public Task<IEnumerable<BranchUserModel>> GetUsersForSuperAdmin(BranchModel parm)
        {
            return _superAdminRepo.GetUsersForSuperAdmin(parm);
        }
        public Task<string> MakeSuperAdmin(SuperAdminModel StaffMasterModel)
        {
            return _superAdminRepo.MakeSuperAdmin(StaffMasterModel);
        }

    }
}
