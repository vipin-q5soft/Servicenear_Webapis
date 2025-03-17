using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class ThirdPartyOrderPaymentReferenceDetailsModel
    {
        public int Id { get; set; }
        public string PGOrderID { get; set; }
        public int Amount { get; set; }
        public string PaymentType { get; set; }
        public string PaymentPartnerID { get; set; }
        public string PGRefrenceID { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentStatus { get; set; }
        public string UpdateMode { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public string OrderNumber { get; set; }
    }
}
