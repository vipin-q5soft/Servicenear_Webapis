using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class UserWiseVersionModel
    {
        public bool UserActvieStatus { get; set; }
        public string PaymentStatus { get; set; }
        public string AdvertisementStatus { get; set; }
        public long LastPaidDate { get; set; }
        public int MonthlyUsage { get; set; }
        public int MonthlyCredit { get; set; }
        public bool IsPaidUser { get; set; }
        public string SMSSettings { get; set; }
        public bool EnablePaymentBanner { get; set; }
        public float PendingBillAmount { get; set; }
        public bool WhatsappEnabled { get; set; }
        public bool CoreUser { get; set; }
        public int PendingBillCount { get; set; }
        public bool IsPOSConnected { get; set; } = false;
        public string TempAuthKey { get; set; } = "";
        public int BranchId { get; set; }
        public bool PrintEnabled { get; set; }
        public string SubsriptionSettings { get; set; }
        public string SalesPOSSettings { get; set; }
        public string WhatAppTemplateSettings { get; set; }

        public string BranchType { get; set; }

    }
}
