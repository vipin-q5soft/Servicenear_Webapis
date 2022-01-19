using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Shared.sms
{
    public class SmsUrlFactory
    {
        string _apiUrl;
        public SmsUrlFactory(string url)
        {
            _apiUrl = url;
        }

        //public string ConstructSmsUrl(string mobileNumber,string message)
        //{
        //    _apiUrl = _apiUrl.Replace("*", "&");
        //    _apiUrl = _apiUrl.Replace("#mobile", mobileNumber);
        //    _apiUrl = _apiUrl.Replace("#message", message);

        //    return _apiUrl;

        //}
        public string ConstructSmsUrl(string mobileNumber, string message, string templateId)
        {
            _apiUrl = _apiUrl.Replace("*", "&");
            _apiUrl = _apiUrl.Replace("#mobile", mobileNumber);
            _apiUrl = _apiUrl.Replace("#templateId", templateId);
            _apiUrl = _apiUrl.Replace("#message", message);
            return _apiUrl;

        }
    }
}
