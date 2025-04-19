using Dapper;
using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class BookingRepository : ConnectionBase, IBookingRepository
    {

        public BookingRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public BookingRepository(string connectionString) : base(connectionString)
        {

        }

        //public BookingRepository(IDbConnection Connection) : base(Connection)
        //{

        //}

        public async Task<string> SaveWorkOrderBooking(WorkOrderBookingParam Param)
        {
            try
            {
                if (Param == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@Name", Param.Name, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PhoneNumber", Param.PhoneNumber, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Email", Param.Email, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Location", Param.Location, DbType.String, ParameterDirection.Input, -1);
                param.Add("@DeviceType", Param.DeviceType, DbType.String, ParameterDirection.Input, -1);
                param.Add("@Manufacture", Param.Manufacture, DbType.String, ParameterDirection.Input, -1);
                param.Add("@PhoneModel", Param.PhoneModel, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkingConditions", Param.WorkingConditions, DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkCaption", (Param.WorkCaption), DbType.String, ParameterDirection.Input, -1);
                param.Add("@WorkDescription", Param.WorkDescription, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedOn", DateTime.Now, DbType.DateTime, ParameterDirection.Input, -1);
                param.Add("@BranchID", Param.BranchID, DbType.Int32, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("SaveWorkOrderBooking", param, null, null, CommandType.StoredProcedure);

                    return result.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                //   return ex.Message;
                throw;
            }
        }

        public async Task<IEnumerable<WorkOrderBookingModel>> GetWorkBookings(BookingSearchParam parm)
        {
            string query = @"SELECT [ID],[Name],[PhoneNumber],[Email],[Location],[DeviceType],[Manufacture],[PhoneModel],[WorkingConditions]
      ,[WorkCaption],[WorkDescription],[WorkStaus],[CreatedBy],[CreatedOn],[IsActive]  FROM [dbo].[WorkOrderBooking] Where [BranchID]=" + parm.BranchID;
            if (parm.WorkStatus != "")
            {
                query += " AND[WorkStaus] = '" + parm.WorkStatus + "'";
            }
            using (var db = GetConnection())
            {
                var result = await db.QueryAsync<WorkOrderBookingModel>(query);

                return result;
            }


        }

        public async Task<WorkOrderBookingModel> GetWorkBookingsByID(WorkBookingIDParam parm)
        {
            string query = @"SELECT [ID],[Name],[PhoneNumber],[Email],[Location],[DeviceType],[Manufacture],[PhoneModel],[WorkingConditions]
      ,[WorkCaption],[WorkDescription],[WorkStaus],[CreatedBy],[CreatedOn],[IsActive]  FROM [dbo].[WorkOrderBooking] Where [ID]=" + parm.ID;

            using (var db = GetConnection())
            {
                var result = await db.QueryFirstOrDefaultAsync<WorkOrderBookingModel>(query);

                return result;
            }


        }
    }
}
