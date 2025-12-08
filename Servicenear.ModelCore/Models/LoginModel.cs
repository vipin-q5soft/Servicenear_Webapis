using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class LoginModel
    {

        /// <summary>
        /// Shop ID alias Company Id
        /// </summary>
        public int ShopId { get; set; }
        public string BranchID { get; set; }
        public int ParentBranchID { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
        public bool IsPin { get; set; }
        public string UserID { get; set; }
        public string ShopName { get; set; }
        public string Place { get; set; }
        public string Address { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Result { get; set; }
        public string UserType { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsShop { get; set; }
        public string DefaultPermissions { get; set; }
        public string UserPermissionsJson { get; set; }
        public string StatusPrivilegeJson { get; set; }
        public string ConfigurationJson { get; set; }
        public string BranchType { get; set; }
        public DateTime RegisteredDate { get; set; }
        public int EcomSellerID { get; set; }
        public int ParentEcomSellerID { get; set; }
        public bool CoreUser { get; set; }
        public bool WhatsappEnabled { get; set; }
        public int SalesPOSUserId { get; set; }
        public string FieldsToDisplay { get; set; } = "";
        public string AccessoriesToDisplay { get; set; } = "";
        public bool IsPosEnabled { get; set; }
    }


}
