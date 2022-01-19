using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class OrderParam
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public string BillNo { get; set; }
        public int TotalAmount { get; set; }
        public DateTime ExpDeliveryDate { get; set; }
        public string DeliveryType { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryPlace { get; set; }
        public string DeliveryLandMark { get; set; }
        public string DeliveryPincode { get; set; }
        public string OrderStatus { get; set; }
        public string OrderDetails { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int ItemsCount { get; set; }
        public int DirectBuyNo { get; set; }
        public int SellerID { get; set; }
        public int OrganisationID { get; set; }
        public string StudentName { get; set; }
        public string StudyingClass { get; set; }
        public string AppliedPromocode { get; set; }
        public float AppliedDiscount { get; set; }
        public string ReferencePhoneNumber { get; set; }

        public string Udf { get; set; }
        
    }
}
