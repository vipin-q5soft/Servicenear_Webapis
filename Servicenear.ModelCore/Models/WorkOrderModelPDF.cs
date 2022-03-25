using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
  public  class WorkOrderModelPDF
    {
        public string Manufacture { get; set; }
        public string IMEI { get; set; }
        public string ModelName { get; set; }
        public string WorkDescription { get; set; }
        public string WorkStatus { get; set; }
        public string WorkCreated { get; set; }
        public string DeliveryDate { get; set; }
        public string ContactPerson { get; set; }
        public string MaxServiceCost { get; set; }
        public string ShopName { get; set; }
        public string WorkCode { get; set; }
        //public string PaymentStatus { get; set; }
        //public string ExtraValues { get; set; }
        //public string AssignedUser { get; set; }
        //public decimal? PartialPayment { get; set; }
    }
}
