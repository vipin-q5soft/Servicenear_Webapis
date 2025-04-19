using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class WhatsAppApiB : IWhatsAppApiB
    {


        readonly IWorkOrderRepository _workOrderRepository;

        public WhatsAppApiB(IWorkOrderRepository workOrderRepository)
        {
            _workOrderRepository = workOrderRepository;
        }
        public async Task<ThirdPartyApiCallParam> CallWhatsAppApiThirdParty(WhatsappApiCallOutgoingModel whatsappApiCallOutgoingModel,
        int BranchId, string templateFor, string baseUrl)
        {
            ThirdPartyApiCallParam thirdPartyApiCallParam = new ThirdPartyApiCallParam();


            WhatsAppApiTemplateParams whatsAppApiTemplateParams = await _workOrderRepository.GetWhatsAppSettings(BranchId);
            WhatsAppApiTemplate whatsAppApiTemplate = whatsAppApiTemplateParams.templates.Where(e => e.templateFor == templateFor).FirstOrDefault();
            if (whatsAppApiTemplate != null)
            {
                whatsappApiCallOutgoingModel.accountId = whatsAppApiTemplateParams.accountId;
                whatsappApiCallOutgoingModel.channelId = whatsAppApiTemplateParams.channelId;
                whatsappApiCallOutgoingModel.apiKey = whatsAppApiTemplateParams.apiKey;
                whatsappApiCallOutgoingModel.apiSecret = whatsAppApiTemplateParams.apiSecret;

                whatsappApiCallOutgoingModel.templateName = whatsAppApiTemplate.templateName;
                whatsappApiCallOutgoingModel.templateBodyParams = whatsAppApiTemplate.bodyParams;
                whatsappApiCallOutgoingModel.callToActionEnabled = whatsAppApiTemplate.isButtons;

                if (whatsAppApiTemplate.isButtons)
                {
                    string[] buttonParams = whatsAppApiTemplate.buttonParams.Split(',');
                    string callToActionValues = "";
                    var dict = (IDictionary<string, object>)whatsappApiCallOutgoingModel.bodyParameterValuesDynamicObject;
                    foreach (string buttonParam in buttonParams)
                    {
                        callToActionValues += dict[buttonParam] + ",";
                    }
                    whatsappApiCallOutgoingModel.callToActionValues = callToActionValues;
                }
                thirdPartyApiCallParam.RequestObject = whatsappApiCallOutgoingModel;
                thirdPartyApiCallParam.headers = null;
                thirdPartyApiCallParam.ApiUrl = baseUrl;
                thirdPartyApiCallParam.MethodType = "Post";
                thirdPartyApiCallParam.requestCallFrom = "CallWhatsAppApi-" + templateFor;
                thirdPartyApiCallParam.CreatedBy = whatsappApiCallOutgoingModel.userID;
                thirdPartyApiCallParam.auth = false;
                thirdPartyApiCallParam.token = "";
                thirdPartyApiCallParam.extraFormatStart = "";
                thirdPartyApiCallParam.extraFormatEnd = "";




                return thirdPartyApiCallParam;
            }
            return null;
        }

    }
}
