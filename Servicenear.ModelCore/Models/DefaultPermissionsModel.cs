using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
   public class DefaultPermissionsModel
    {
        public bool dashboard { get; set; } = false;
        public bool addservice { get; set; } = false;
        public bool payments { get; set; } = false;
        public bool settings { get; set; } = false;

        //private bool _dashboard;
        //public bool dashboard
        //{
        //    get
        //    {
        //        return dashboard;
        //    }
        //    set
        //    {
        //        dashboard = false;
        //    }
        //}
        //private bool _addservice;
        //public bool addservice
        //{
        //    get
        //    {
        //        return _addservice;
        //    }
        //    set
        //    {
        //        _addservice = false;
        //    }
        //}
        //private bool _payments;
        //public bool payments
        //{
        //    get
        //    {
        //        return _payments;
        //    }
        //    set
        //    {
        //        _payments = false;
        //    }
        //}
        //private bool _settings;
        //public bool settings
        //{
        //    get
        //    {
        //        return _settings;
        //    }
        //    set
        //    {
        //        _settings = false;
        //    }
        //}

    }
}
