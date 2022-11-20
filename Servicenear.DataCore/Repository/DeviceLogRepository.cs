using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;

namespace Servicenear.DataCore.Repository
{
    public class DeviceLogRepository : ConnectionBase, IDeviceLogRepository
    {
        public DeviceLogRepository(string connection) :
            base(connection)
        {

        }

        public DeviceLogRepository(IDbConnection Connection) : base(Connection)
        {
        }

        public async Task<string> CreateDeviceLog(DeviceLogParam deviceLog)
        {

            string query = @"INSERT INTO `user_deviceLog`
                            (`DeviceUUID`,
                            `UserId`,
                            `BranchId`,
                            `UserAgent`,
                            `CodeVersion`,
                            `Url`,
                            `OS`,
                            `CreatedOn`,
                            `AdditionalData`,
                            `AppName`)
                            VALUES
            (@DeviceUUID,@UserId,@BranchId,@UserAgent,@CodeVersion,@Url,@Os,@CreatedOn,@AdditionalData,@AppName);";

            var dp = new DynamicParameters();
            dp.Add("@DeviceUUID", deviceLog.UUID);
            dp.Add("@UserId", deviceLog.UserId);
            dp.Add("@BranchId", deviceLog.BranchId);
            dp.Add("@UserAgent", deviceLog.UserAgent);
            dp.Add("@CodeVersion", deviceLog.CodeVersion);
            dp.Add("@Url", deviceLog.Url);
            dp.Add("@Os", deviceLog.OperatingSystem);
            dp.Add("@CreatedOn", (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds);
            dp.Add("@AdditionalData", deviceLog.AdditionalData != null ? JsonConvert.DeserializeObject(deviceLog.AdditionalData) : null, DbType.String);
            dp.Add("@AppName", deviceLog.AppName);

            using var Connection = MySqlGetConnection();
            var result = await Connection.ExecuteAsync(query, dp);
            if (result == 0)
                throw new DataException("Data insert failed");

            return deviceLog.UUID;



        }



        public Task<DeviceLogParam> GetDeviceLogById(string uniqueId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UUID", uniqueId);
            string query = @"SELECT * FROM `user_deviceLog` where DeviceUUID=@UUID;";
            using var Connection = MySqlGetConnection();
            return Connection.QueryFirstOrDefaultAsync<DeviceLogParam>(query, param);
        }

        public async Task<string> UpdateDeviceLog(DeviceLogParam deviceLog)
        {
            DynamicParameters dp = new DynamicParameters();
            dp.Add("@UUID", deviceLog.UUID);
            dp.Add("@UserId", deviceLog.UserId);
            dp.Add("@BranchId", deviceLog.BranchId);
            dp.Add("@UserAgent", deviceLog.UserAgent);
            dp.Add("@CodeVersion", deviceLog.CodeVersion);
            dp.Add("@Url", deviceLog.Url);
            dp.Add("@Os", deviceLog.OperatingSystem);//UpdatedOn
            dp.Add("@UpdatedOn", (int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds);
            dp.Add("@AdditionalData", deviceLog.AdditionalData != null ? JsonConvert.DeserializeObject(deviceLog.AdditionalData) : null, DbType.String);
            string updateQuery = @"UPDATE `user_deviceLog`
                                SET
                `UserId`= @UserId,
                `BranchId` = @BranchId,
                `UserAgent` = @UserAgent,
                `CodeVersion` = @CodeVersion,
                `Url` = @Url,
                `OS` = @Os,
                `AdditionalData` = @AdditionalData,
                `UpdatedOn` =@UpdatedOn
                WHERE `DeviceUUID` = @UUID;";

            using var Connection = MySqlGetConnection();
            var result = await Connection.ExecuteAsync(updateQuery, dp);
            if (result == 0)
                throw new DataException("Data update failed");

            return deviceLog.UUID;
        }

        public async Task<IEnumerable<DeviceLogParam>> GetDeviceLog(DeviceLogSearchFilter filter)
        {

            DynamicParameters dp = new DynamicParameters();
            dp.Add("@from", filter.From.ToString("yyyyMMdd"));
            dp.Add("@to", filter.To.ToString("yyyyMMdd"));

            string query = @"SELECT * FROM DeviceLog.user_deviceLog
                           WHERE (CreatedOn >= UNIX_TIMESTAMP(@from) AND CreatedOn < UNIX_TIMESTAMP(@to)
                           OR (UpdatedOn  >= UNIX_TIMESTAMP(@from) AND CreatedOn < UNIX_TIMESTAMP(@to)))";

            if (!string.IsNullOrWhiteSpace(filter.AppName))
            {
                query += " AND AppName = @AppName";
                dp.Add("@AppName", filter.AppName);
            }

            if (!string.IsNullOrWhiteSpace(filter.UserId))
            {
                query += " AND UserId = @UserId";
                dp.Add("@UserId", filter.UserId);
            }

            if (!string.IsNullOrWhiteSpace(filter.BranchId))
            {
                query += " AND BranchId = @BranchId";
                dp.Add("@BranchId", filter.BranchId);
            }


            query += " LIMIT 100;";


            using var Connection = MySqlGetConnection();
            var result = await Connection.QueryAsync<DeviceLogParam>(query,dp);

            return result;

        }
    }
}