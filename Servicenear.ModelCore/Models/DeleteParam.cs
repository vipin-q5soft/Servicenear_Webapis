using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class DeleteParam
    {
        public int ID { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int ProductID { get; set; }
        public string HistoryData { get; set; }
    }
}
