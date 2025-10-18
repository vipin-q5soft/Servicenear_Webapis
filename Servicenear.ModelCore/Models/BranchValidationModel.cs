using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.ModelCore.Models
{
    public class BranchValidationModel
    {
        public bool IsActive { get; set; }
        public string MbillCode { get; set; }
        public int MonthlyUsage { get; set; }
        public bool PaidUser { get; set; }
        public string ContactNo { get; set; }
        public bool IsSMS { get; set; }
        public string BranchName { get; set; }
        public int MonthlyCreditLimit { get; set; }
        public string SMSSettings { get; set; }
        public string BranchRegisteredStatus { get; set; }
        public string GReviewApi { get; set; }
        public string BranchAddress { get; set; }
        public bool GReviewEnabled { get; set; }
        public int PendingBillCount { get; set; }
        public bool WhatsAppApiEnabled { get; set; }
        public string Place { get; set; }

        /// <summary>
        /// To get the Seller UUID for third party API integration
        /// </summary>
        public string SalesPOSSettings { get; set; }

        public string WhatAppTemplateSettings { get; set; }
    }
}
