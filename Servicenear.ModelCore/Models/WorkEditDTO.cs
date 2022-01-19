using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkEditDTO
    {
        public string ID { get; set; }
        public string BranchID { get; set; }
        public string UpdatedBy { get; set; }
        public string ShopName { get; set; }
        public string Manufacture { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string Pattern { get; set; }
        public string CreatedOn { get; set; }
        public string DeliveryDate { get; set; }
        public string UpdatedOn { get; set; }
        public string IMEI { get; set; }
        public string Accessories { get; set; }
        public string ContactPerson { get; set; }
        public string ContactNo { get; set; }
        public string EmailID { get; set; }
        public string ContactAddress { get; set; }
        public string MinServiceCost { get; set; }
        public string MaxServiceCost { get; set; }
        public string AdvanceServiceCost { get; set; }
        public string ServiceCost { get; set; }

        public int AssignedUserID { get; set; }
        public string AssignedUser { get; set; }
        public string DeviceType { get; set; }
        public string AssignedUserName { get; set; }
        public string BranchType { get; set; }
        public string DeviceImage { get; set; }
        public float ApprovedAmount { get; set; }
        public float Cost { get; set; }
        public float Payment { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
        public string ChangeOnly { get; set; }

    }
}

