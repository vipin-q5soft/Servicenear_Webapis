using Dapper;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class UserRepository : ConnectionBase, IUserRepository
    {
        public UserRepository(string connection) :
            base(connection)
        {

        }
        public UserRepository(IDbConnection Connection) : base(Connection)
        {

        }
        public async Task<ResponseObj> ResetPassword(ResetPassword resetRequest)
        {
            resetRequest.Validate();

            using (var Connection = GetConnection())
            {
                string query = @"UPDATE StaffMaster SET Password=@Password where Username =@Username";
                var result = await Connection.ExecuteAsync(query, new
                {
                    Username = resetRequest.PhoneNumber,
                    Password = resetRequest.Password
                });

                if (result > 0)
                    return new ResponseObj { Result = GeneralDTO.SuccessMessage};

                return new ResponseObj { Result = GeneralDTO.FailedMessage};
            }
        }
    }
}
