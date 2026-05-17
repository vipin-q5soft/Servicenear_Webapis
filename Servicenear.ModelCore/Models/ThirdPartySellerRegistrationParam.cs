using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartySellerRegistrationParam : AppAuthParam
    {
        
        public string FirstName { get; set; }
        public string MobileNo { get; set; }
        public string SellerUUID { get; set; } 
        public string ShopName { get; set; }
        public string CompanyName { get; set; } = "Servicenear";
        public string Email { get; set; }
        public int UserId { get; set; }
        public string RegisteredSellerData { get; set; }
        public int ConnectedId { get; set; }

        public string StatusListJson { get; set; }
        public IEnumerable<TobeOnlineUserParam> UserList { get; set; }
        public IEnumerable<TobeOnlineUserParam> ShopListForIntegration { get; set; }


    }
}
