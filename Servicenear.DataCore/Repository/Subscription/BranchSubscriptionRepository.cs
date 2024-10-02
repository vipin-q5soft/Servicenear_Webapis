using Dapper;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository.Subscription;
using Servicenear.ModelCore.Subscription;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository.Subscription
{
    public class BranchSubscriptionRepository : ConnectionBase, IBranchSubscriptionRepository
    {

        public BranchSubscriptionRepository(IDbConnection Connection) : base(Connection)
        {
        }

        public Task<bool> SaveBranchSubscription(IEnumerable<BranchSubscriptionDto> branchSubscriptions)
        {
            return BulkInsertBranchSubscriptionsAsync(branchSubscriptions);
        }

        private async Task<bool> BulkInsertBranchSubscriptionsAsync(IEnumerable<BranchSubscriptionDto> subscriptions)
        {
            var query = @"
            INSERT INTO [dbo].[BranchSubscription] 
            (BranchId, BzId, FeatureId, ValidityTill, CreatedDatetime, UpdatedDatetime, IsActive)
            VALUES (@BranchId, @BzId, @FeatureId, @ValidityTill, @CreatedDatetime, @UpdatedDatetime, @IsActive);";

            using var db = GetConnection();
            {

                try
                {
                    var result = await db.ExecuteAsync(query, subscriptions);
                    return result == subscriptions.Count();
                }
                catch
                {

                    throw;
                }
            }
        }

        public async Task<IEnumerable<BranchSubscriptionDto>> GetBranchSubscriptionsByBranchIdAsync(int branchId)
        {
            const string sql = @"
            SELECT ID, BranchID, BzID, FeatureID, ValidityTill, CreatedDatetime, UpdatedDatetime, IsActive
            FROM BranchSubscription
            WHERE BranchID = @BranchId";

            using var db = GetConnection();
            {
                var parameters = new { BranchId = branchId };
                return await db.QueryAsync<BranchSubscriptionDto>(sql, parameters);
            }
        }
    }
}