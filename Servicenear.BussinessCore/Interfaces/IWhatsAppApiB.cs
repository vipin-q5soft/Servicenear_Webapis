using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Interfaces
{
    public interface IWhatsAppApiB
    {
        Task<ThirdPartyApiCallParam> CallWhatsAppApiThirdParty(WhatsappApiCallOutgoingModel whatsappApiCallOutgoingModel,
          int BranchId, string templateFor, string baseUrl);
    }
}
