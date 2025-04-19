using Dapper;
using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class SmsRepository : ConnectionBase, ISmsRepository
    {

        public SmsRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public SmsRepository(string connection) :
            base(connection)
        {

        }
        //public SmsRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        public async Task<IEnumerable<SentSms>> GetMessages(int branchId)
        {
            if (branchId < 1)
                throw new ArgumentNullException("BranchId");

            string query = @"SELECT TOP 20 * FROM Sms 
                             WHERE BranchId=@branchId and IsActive =1 and Sent =1
                             Order by CreatedOn DESC";
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<SentSms>(query, new { branchId = branchId });
                return result;
            }
        }

        public async Task<int> InsertSms(SmsModel sms)
        {
            sms.Validate();
            string query = @"INSERT INTO [dbo].[Sms]
                                    ([BranchId]
                                    ,[Mobile]
                                    ,[Message]
                                    ,[Sent] 
                                    ,[CreatedOn]
                                    ,[IsActive]
                                    ,[JobNumber]
                                    ,[MessageType])
                                 VALUES
                                     (@BranchId,
                                      @Mobile,    
                                      @Message,
                                      @Sent,
                                      @CreatedOn, 
                                      @IsActive,
                                      @JobNumber,
                                      @MessageType);
                            SELECT CAST(SCOPE_IDENTITY() as int)";

            using (var db = GetConnection())
            {
                var insertId = await db.QuerySingleOrDefaultAsync<int>(query, new
                {
                    sms.BranchId,
                    sms.Mobile,
                    sms.Message,
                    sms.Sent,
                    sms.CreatedOn,
                    sms.IsActive,
                    sms.JobNumber,
                    sms.MessageType
                });

                return insertId;
            }
        }

        public async Task<bool> IsSmsSentForJob(string jobNumber, int branchId)
        {
            if (string.IsNullOrEmpty(jobNumber))
                throw new ArgumentNullException("Job number required");

            string query = @"SELECT Sent FROM Sms 
                             WHERE BranchId=@branchId and JobNumber =@jobNumber and IsActive =1
                             Order by CreatedOn DESC";
            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<bool>(query, new
                {
                    branchId = branchId,
                    jobNumber = jobNumber
                });
                return result;
            }
        }

        public async Task<int> UpdateSmsSentStatus(long key, bool sentStatus)
        {
            string query = @"UPDATE SMS Set Sent=@sentStatus
                             WHERE Id=@key";

            using (var db = GetConnection())
            {
                return await db.ExecuteAsync(query, new { key, sentStatus });

            }
        }

    }
}
