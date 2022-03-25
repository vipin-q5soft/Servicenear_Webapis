using Servicenear.ModelCore.Models;

using System.Threading.Tasks;

namespace Servicenear.DataCore.IRepository
{
    public interface ICampaignRepository
    {
        Task<int> UpdateCampaignID(SMSReturnData response, string campaignID);
        Task<string> UpdateCampaignSendCount(int CampID, int SentCount);
    }
}