using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class WorkOrderEditDTO
    {
        public string ID { get; set; }
        public string BranchID { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public string BranchPlace { get; set; }
        //public int CreatedBy { get; set; }
        public string Manufacture { get; set; }
        public string ModelName { get; set; }
        public string Accessories { get; set; }
        public string WorkDescription { get; set; }
        public string IMEI { get; set; }
        public string CustomerDescription { get; set; }
        public string WorkStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime DeliveryDate { get; set; }
        public DateTime TrackDate { get; set; }
        public string ContactNo { get; set; }
        public string ContactPerson { get; set; }
        public string ContactAddress { get; set; }
        public string WorkCode { get; set; }
        public string InternalWorkCode { get; set; }
        public string MobileStatus { get; set; }
        public string TrackStatus { get; set; }
        public string ServiceDescription { get; set; }
        public string StatusColour { get; set; }
        public string Pattern { get; set; }
        public string Username { get; set; }
        public string ShopName { get; set; }
        public string EmailID { get; set; }
        public string MinServiceCost { get; set; }
        public string MaxServiceCost { get; set; }
        public string AdvanceServiceCost { get; set; }
        public string ServiceCost { get; set; }
        public string AssignedUser { get; set; }
        public int AssignedUserID { get; set; }
        public string DeviceType { get; set; }
        public double PartsCost { get; set; }
        public string ShopContact { get; set; }
        public string DeviceImage { get; set; }
        public string WarrantyData { get; set; }
        public float ApprovedAmount { get; set; }
        public float PartialPayment { get; set; }
        public float Cost { get; set; }
        public float Payment { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
        public float AmountOnReopen { get; set; }
        public bool ISSMS { get; set; }
        public bool IsTransfered { get; set; }
        public string PaymentStatus { get; set; }
        public string Passcode { get; set; }
        public string SalesPOSUserID { get; set; }
        public string SalesPosSummary { get; set; }
        public string SalesPosOrderId { get; set; }
        public string DeliveredDate { get; set; }
        public string CompletedDate { get; set; }
        public int ForCompany {  get; set; }
        // public List<WorkOrderStatusModel> StatusDetails { get; set; }
    }
}
