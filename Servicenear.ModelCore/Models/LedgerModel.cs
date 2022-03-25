using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class LedgerModel
    {
        public int ID { get; set; }
        public int LedgerGroupID { get; set; }
        public string LedgerGroup { get; set; }
        public string Ledger { get; set; }
    }
}
