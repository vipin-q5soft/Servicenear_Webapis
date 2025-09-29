using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class AppAuthParam :DateFilter
    {
        public string AppName { get; set; }
        public string AppUnique { get; set; }
        public string AppGeneratedSha { get; set; }
    }
}
