
using Servicenear.ModelCore.Models;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface ISMSCampaignRepository
    {
        Task<IEnumerable<SMSCampaignModel>> GetSMSCampaigns(BranchParms BranchParms);
        Task<IEnumerable<SMSCampaignModel>> GetSMSCampaignsForAdmin();
        Task<string> SaveSMSCampaign(SMSCampaignParams CampaignModel, string CreatedDate);
        Task<string> ScheduleCampaign(ScheduleCampaignParms CampaignModel, string UpdatedDate);
        Task<string> UpdateSMSCampaign(CampaignUpdateParams CampaignModel, string UpdatedDate);
        Task<string> SaveSMSCampaignDetails(DataTable CampaignDetails);
        Task<string> UpdateSMSCampaignDetails(DataTable CampaignDetails, DataTable RemovedCustomersDT);
        Task<SMSCampaignHeaderEditModel> GetCampaignHeader(CampaignEditParam CampaignParms);
        Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomers(CampaignEditParam CampaignParms);
        Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomersForAdmin(CampaignEditParam CampaignParms);
        Task<CampaignModel> GetCustomersToSend(CampaignSendParam parm, int Scount);
        Task<int> GetAvailableSMSForBranch(CampaignSendParam parm);
        Task<string> GetCampaignMessageForTest(CampaignSendParam parm);
        Task<CampaignSMSCount> GetCampaignSMSCount(CampaignSendParam parm);
        Task<IEnumerable<CampIDModel>> GetDistictCampID();
        Task<string> UpdateDeliveryStatus(DataTable CampDetailsDT);

    }
}
