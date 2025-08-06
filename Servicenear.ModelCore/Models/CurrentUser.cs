using Business.Shared.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class CurrentUser : IUser
    {
        public string BranchID { get; set; }
        public int ParentBranchID { get; set; }
        public string BranchName { get; set; }
        public string BranchCode { get; set; }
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
        public int ShopId { get; set; }
        public bool IsPin { get; set; }
        public bool NewUser { get; set; }
        public string BranchType { get; set; }
        public DateTime RegisterdDate { get; set; }
        public IDictionary<UserFunctionality, bool> Functionalities { get; set; }
        public IDictionary<StatusFunctionality, bool> JobStatusPrivileges { get; set; }
        public string Configuration { get; set; }
        public string AuthKey { get; set; }
        public int EcomSellerID { get; set; }

        public int ParentEcomSellerID { get; set; }
        public bool CoreUser { get; set; }
        public bool WhatsappEnabled { get; set; }
        public int SalesPOSUserId { get; set; }

        public bool IsPOSConnected { get; set; } = false;
        public string TempAuthKey { get; set; } = "";
        public string FieldsToDisplay { get; set; }
        public string AccessoriesToDisplay { get; set; }

    }
}
