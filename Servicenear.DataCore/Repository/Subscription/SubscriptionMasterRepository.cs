using Dapper;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository.Subscription;
using Servicenear.ModelCore.Subscription;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository.Subscription
{
    public class SubscriptionMasterRepository : ConnectionBase, ISubscriptionMasterRepository
    {

        public SubscriptionMasterRepository(IDbConnection Connection) : base(Connection)
        {
        }

        /// <summary>
        /// Get Feature in the Subscription Master Like Create Sms job, whatsapp share, reports
        /// </summary>
        /// <returns></returns> <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<SubscriptionMasterDto>> GetActiveFeatures()
        {

            string query = @"
            SELECT [ID]
                  ,[BzID]
                  ,[FeatureName]
                  ,[Conditions]
                  ,[IsActive]
                  ,[Costing]
            FROM [dbo].[SubscriptionMaster]";

            using var db = GetConnection();
            var result = await db.QueryAsync<SubscriptionMasterDto>(query);
            return result;

        }

        public async Task<IEnumerable<SubscriptionMasterDto>> GetNewUserSubscription(IEnumerable<int> ids)
        {
            string query = @"
            SELECT [ID]
                  ,[BzID]
                  ,[FeatureName]
                  ,[Conditions]
                  ,[IsActive]
                  ,[Costing]
            FROM [dbo].[SubscriptionMaster]
            WHERE [ID] IN @Ids";

            var db = GetConnection();
            return await db.QueryAsync<SubscriptionMasterDto>(query, new { Ids = ids });
        }
    }
}
