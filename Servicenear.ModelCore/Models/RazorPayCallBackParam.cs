using System;
using System.Collections.Generic;
using System.Text;

namespace Servicenear.ModelCore.Models
{
    public class RazorPayCallBackParam
    {
        public string RazorpayPaymentId { get; set; }
        public string RazorpayPaymentLinkId { get; set; }
        public string RazorpayPaymentLinkReferenceId { get; set; }
        public string RazorpayPaymentLinkStatus { get; set; }
        public string RazorpaySignature { get; set; }
        public string BranchDetailsHash { get; set; }

    }
}
