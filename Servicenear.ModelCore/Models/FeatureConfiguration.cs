using System;

namespace Servicenear.ModelCore.Models
{

    public class FeatureConfigRequest
    {
        public int UserId { get; set; }
        public string ConfigureJson { get; set; }
        

        public void Validate()
        {
            if (UserId < 1)
                throw new ArgumentNullException(nameof(UserId));

            if (string.IsNullOrWhiteSpace(ConfigureJson))
                throw new ArgumentNullException(nameof(ConfigureJson));

        }
    }
}
