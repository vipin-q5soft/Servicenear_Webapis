using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Shared.Serialization
{
    public static class StringHelpers
    {
        public static string ToRemoveWorkDescriptions(this string workDescription)
        {
            if (string.IsNullOrEmpty(workDescription))
                return string.Empty;


            var replaced = workDescription.Replace(@"""", "").Replace("[", "").Replace("]", "");
            return replaced;

        }
    }
}
