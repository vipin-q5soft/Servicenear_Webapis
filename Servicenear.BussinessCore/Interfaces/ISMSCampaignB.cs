using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Threading.Tasks;



namespace Servicenear.BussinessCore.Interfaces
{
    public interface ISMSCampaignB
    {
        Task<IEnumerable<SMSCampaignModel>> GetSMSCampaigns(BranchParms parms);
        Task<IEnumerable<SMSCampaignModel>> GetSMSCampaignsForAdmin();
        Task<string> SaveSMSCampaign(SMSCampaignParams parms);
        Task<string> ScheduleCampaign(ScheduleCampaignParms parms);
        Task<string> UpdateSMSCampaign(CampaignUpdateParams parms);
        Task<string> SaveSMSCampaignDetails(IEnumerable<CustomerDetailsParams> parms, SMSCampaignHeader header);
        Task<string> UpdateSMSCampaignDetails(IEnumerable<CustomerDetailsParams> selectedCustomers, IEnumerable<CustomerDetailsParams> removedCustomers, SMSCampaignHeader header);
        Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomers(CampaignEditParam parms);
        Task<CampaignEditParams> GetSelectedCampaign(CampaignEditParam parms);
        Task<CampaignEditParams> GetSelectedCampaignForAdmin(CampaignEditParam parms);
        Task<CampaignModel> SendSMSCampaign(CampaignSendParam parms);

        Task<string> GetCampaignMessageForTest(CampaignSendParam parms);
        Task<CampaignSMSCount> GetCampaignSMSCount(CampaignSendParam parms);
        Task<IEnumerable<CampIDModel>> GetDistictCampID();
        Task<string> UpdateDeliveryStatus(List<DeliveryReportCampReport> campDetails, string SMSQCampID);
    }
}
