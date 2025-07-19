using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Servicenear.ModelCore.Models
{
    public class SellerAuthParam : DateFilter
    {
        [JsonIgnore]
        public string SellerName { get; set; }
        [JsonIgnore]
        public string SellerUnique { get; set; }
        [JsonIgnore]
        public string SellerContact { get; set; }
        [JsonIgnore]
        public string SellerSalt { get; set; }
        [JsonIgnore]
        public string SellerGeneratedSha { get; set; }
        public int AdminUserId { get; set; }
    }
}
