using System;
using System.ComponentModel.DataAnnotations;

namespace Servicenear.ModelCore.Models
{

    public class DeviceLogParam
    {
        [Required]
        public string CodeVersion { get; set; }

        public string OperatingSystem { get; set; }

        [Required]
        public string UserAgent { get; set; }

        public string UserId { get; set; }

        public string BranchId { get; set; }

        public string UUID { get; set; }

        public string Url { get; set; }

        public string AdditionalData { get; set; }

        [Required]
        public string AppName { get; set; }
    }

    public class DeviceLogSearchFilter
    {
        public DateTime From { get; set; }

        public DateTime To { get; set; }

        public string AppName { get; set; }

        public string UserId { get; set; }

        public string BranchId { get; set; }
    }


}