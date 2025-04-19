using Dapper;
using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class CampaignRepository : ConnectionBase, ICampaignRepository
    {
        public CampaignRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public CampaignRepository(string connection) :
            base(connection)
        {

        }
        //public CampaignRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        public async Task<int> UpdateCampaignID(SMSReturnData responseData, string Ids)
        {
            try
            {
                if (Ids != "0")
                {
                    string query = @"UPDATE SMSCampaignDetails Set Status='sent',Sent=1,SMSQCampID='" + responseData.campid + "',UpdatedDate='" + responseData.date + "' WHERE Id in (" + Ids + ")";

                    using (var db = GetConnection())
                    {
                        int result = await db.ExecuteAsync(query);


                        return result;

                    }
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<string> UpdateCampaignSendCount(int CampID, int SentCount)
        {
            try
            {
                using (var db = GetConnection())
                {
                    DynamicParameters param = new DynamicParameters();

                    param.Add("@CampaignID", CampID);
                    param.Add("@SendCount", SentCount);
                    var result = await db.QueryFirstOrDefaultAsync<string>("UpdateCampaignSendCount", param, null, null, CommandType.StoredProcedure);

                    return result;
                }
                //string SentQuery = @"select count(ID) from [dbo].[SMSCampaignDetails] where sent=1 and CampaignID=" + CampID;
                //string DeliverdQuery = @"select count(ID) from [dbo].[SMSCampaignDetails] where Delivered=1 and CampaignID=" + CampID;

                //using (var db = GetConnection())
                //{
                //    int sentCount = await db.ExecuteScalarAsync<int>(SentQuery);
                //    int deliveredCount = await db.ExecuteScalarAsync<int>(DeliverdQuery);
                //    string query = "update SMSCampaignMaster set CampaignStatus='Sent',SentCount=" + sentCount + ",DeliveredCount=" + deliveredCount + " where ID=" + CampID;
                //    int result = await db.ExecuteAsync(query);
                //    string CreditSMSQuery = "update BranchWiseSMSDetails set TotalSMSCount=TotalSMSCount-" + sentCount + "where BranchID=" + BranchID;
                //    result = await db.ExecuteAsync(CreditSMSQuery);
                //    return result;


                //}

            }
            catch (Exception)
            {

                throw;
            }
        }
        public async Task<int> UpdateCampaignDeliveryStatus(SMSReturnData responseData, string Ids)
        {
            try
            {
                string query = @"UPDATE SMSCampaignDetails Set Status='sent',Sent=1,SMSQCampID='" + responseData.campid + "',UpdatedDate='" + responseData.date + "' WHERE Id in (" + Ids + ")";

                using (var db = GetConnection())
                {
                    int result = await db.ExecuteAsync(query);
                    return result;

                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
