using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{

    public class WorkOrderModel
    {
        public string Manufacture { get; set; }
        public string ID { get; set; }
        public string BranchID { get; set; }
        public string IMEI { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastChangedDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string ContactPerson { get; set; }
        public string StatusColour { get; set; }
        public float MaxServiceCost { get; set; }
        public string ShopName { get; set; }
        public string WorkCode { get; set; }
        public string InternalWorkCode { get; set; }
        public string PaymentStatus { get; set; }
        public string ExtraValues { get; set; }
        public string AssignedUser { get; set; }
        public int? AssignedUserID { get; set; }
        public decimal? PartialPayment { get; set; }
        public string TransferBranch { get; set; }
        public int TransferBranchID { get; set; }
        public string BranchName { get; set; }
        public string  DeviceType { get; set; }
        public float ApprovedAmount { get; set; }
        public float Cost { get; set; }
        public float Payment { get; set; }
        public float Discount { get; set; }
        public float Balance { get; set; }
        public string EmitionBenchMark { get; set; }
        public string YearOfManufacture { get; set; }
        public DateTime ReminderDate { get; set; }
        public float ServiceCost { get; set; }
        public float PartsCost { get; set; }
        public string SalesPosOrderId { get; set; }
        public string DeliveredDate { get; set; }
        public string CompletedDate { get; set; }
        public int ForCompany {  get; set; }
        public override string ToString()
        {
            return ID + " " + Manufacture + " " + BranchID;
        }
    }
}
