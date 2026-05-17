using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class TobeOnlineUserParam
    {
        public int BranchId { get; set; }
        public string FirstName { get; set; }
        public string MobileNo { get; set; }
        public string UserType { get; set; }
        public int ConnectedId { get; set; }
        public string SalesPOSUserId { get; set; }

        public string Username { get; set; }
    }
}
