using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.SharedCore.JsonSerializer;

namespace Framework.SharedCore.FeatureFlag
{
    public interface IFeatureFlagManager
    {
        /// <summary>
        /// Check Is Feature Enabled for the User
        /// </summary>
        /// <param name="keyName">The key name</param>
        /// <param name="userId">The userid check is enabled</param>
        /// <returns></returns> <summary>
        /// 
        /// </summary>
        /// <param name="keyName">The key name</param>
        /// <param name="userId">The userid check is enabled</param>
        /// <returns></returns>
        bool IsFeatureEnabled(string keyName, int userId);

        bool IsFeatureEnabled(string keyName);

        IEnumerable<int> GetFeatureConfiguration(string keyName);
    }

    public class FeatureFlagManager : IFeatureFlagManager
    {
        

        public bool IsFeatureEnabled(string keyName, int userId)
        {
            var jsonValues = MyJsonSerializer.GetJsonArrayUsing(keyName);

            if (jsonValues == null && jsonValues.Count == 0)
                return false;

            if(jsonValues.Contains(userId))
                return true;
            else 
                return false;

        }

        public bool IsFeatureEnabled(string keyName)
        {
            var jsonValues = MyJsonSerializer.GetJsonArrayUsing(keyName);

            if (jsonValues == null && jsonValues.Count == 0)
                return false;
                
            return true;
        }


        /// <summary>
        /// assuming it alaways list
        /// </summary>
        /// <param name="keyName"></param>
        /// <returns></returns>
        public  IEnumerable<int> GetFeatureConfiguration(string keyName) 
        {
            var jsonValues = MyJsonSerializer.GetJsonArrayUsing(keyName);

            //var getType = jsonValues.FirstOrDefault().GetType()

            // if (jsonValues == null && jsonValues.Count == 0)
            //     return Array.Empty();
            return jsonValues.ToObject<List<int>>();
        }
    }


}
