using Business.Shared.Security;
using Business.Shared.Serialization;
using Dapper;
using Framework.Shared;
using Microsoft.Extensions.Configuration;
using Servicenear.Data.Infrastructure;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.DataCore.Repository
{
    public class SMSCampaignRepository : ConnectionBase, ISMSCampaignRepository
    {

        #region Ctor
        public SMSCampaignRepository(IConfiguration configuration) : base(configuration)
        {

        }
        public SMSCampaignRepository(string connectionstring) : base(connectionstring)
        {

        }
        //public SMSCampaignRepository(IDbConnection Connection) : base(Connection)
        //{

        //}
        #endregion

        public async Task<IEnumerable<SMSCampaignModel>> GetSMSCampaigns(BranchParms BranchParms)
        {
            using (var db = GetConnection())
            {
                string query = @"select ID,CampaignName,MessageDetails,CampaignDate,CampaignStatus,SentCount,DeliveredCount from SMSCampaignMaster Where  IsActive=1 And BranchID=" + BranchParms.BranchID;
                IEnumerable<SMSCampaignModel> customerDetails = await db.QueryAsync<SMSCampaignModel>(query);

                return customerDetails;
            }
        }
        public async Task<IEnumerable<SMSCampaignModel>> GetSMSCampaignsForAdmin()
        {
            using (var db = GetConnection())
            {
                string query = @"select ID,CampaignName,MessageDetails,CampaignDate,CampaignStatus,SentCount,DeliveredCount from SMSCampaignMaster Where IsActive=1";
                IEnumerable<SMSCampaignModel> customerDetails = await db.QueryAsync<SMSCampaignModel>(query);

                return customerDetails;
            }
        }
        public async Task<CampaignSMSCount> GetCampaignSMSCount(CampaignSendParam parm)
        {
            using (var db = GetConnection())
            {
                CampaignSMSCount SMScount = new CampaignSMSCount();
                string query = @"select top 1 TotalSMSCount from BranchWiseSMSDetails Where BranchID=" + parm.BranchID + " order by id desc";
                SMScount.SMSCredit = await db.QueryFirstOrDefaultAsync<int>(query);
                query = @"select count(ID) from SMSCampaignDetails where sent=1";
                if (parm.CampID > 0)
                {
                    query += " and CampaignID=" + parm.CampID;
                }
                if (parm.BranchID > 0)
                {
                    query += " and BranchID=" + parm.BranchID;
                }
                SMScount.TotalSent = await db.QueryFirstOrDefaultAsync<int>(query);
                query = @"select count(ID) from [dbo].[SMSCampaignDetails] where sent=0";
                if (parm.CampID > 0)
                {
                    query += " and CampaignID=" + parm.CampID;
                }
                if (parm.BranchID > 0)
                {
                    query += " and BranchID=" + parm.BranchID;
                }
                SMScount.Pending = await db.QueryFirstOrDefaultAsync<int>(query);
                return SMScount;
            }
        }
        public async Task<int> GetAvailableSMSForBranch(CampaignSendParam parm)
        {
            using (var db = GetConnection())
            {

                string query = @"select top 1 TotalSMSCount from BranchWiseSMSDetails Where BranchID=" + parm.BranchID + " order by id desc";
                int availableSMS = await db.QueryFirstOrDefaultAsync<int>(query);

                return availableSMS;
            }
        }
        public async Task<CampaignModel> GetCustomersToSend(CampaignSendParam parm, int Scount)
        {
            using (var db = GetConnection())
            {

                string query = @"SELECT ID as CampaignID,STUFF((SELECT top " + Scount + "',' + p1.MobileNumber FROM SMSCampaignDetails p1 WHERE p1.CampaignID = p.ID FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'),1,1,'') PhoneNumbers,STUFF((SELECT top 2   ',' + Convert(varchar(10),p1.ID) FROM SMSCampaignDetails p1 WHERE p1.CampaignID = p.ID FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'),1,1,'') CustomerIDs,MessageDetails FROM SMSCampaignMaster p Where ID=" + parm.CampID + ";";
                CampaignModel customerDetails = await db.QueryFirstOrDefaultAsync<CampaignModel>(query);

                return customerDetails;
            }
        }
        public async Task<string> GetCampaignMessageForTest(CampaignSendParam parm)
        {
            using (var db = GetConnection())
            {

                string query = @"SELECT top 1 MessageDetails FROM SMSCampaignMaster Where ID=" + parm.CampID + ";";
                string MessageDetails = await db.QueryFirstOrDefaultAsync<string>(query);

                return MessageDetails;
            }
        }
        public async Task<string> SaveSMSCampaign(SMSCampaignParams CampaignModel, string CreatedDate)
        {
            try
            {
                if (CampaignModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@CampaignName", CampaignModel.CampaignName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@MessageDetails", CampaignModel.MessageDetails, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CampaignDate", CampaignModel.CampaignDate, DbType.String, ParameterDirection.Input, -1);
                param.Add("@BranchID", CampaignModel.BranchID, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@BranchName", CampaignModel.BranchName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedBy", CampaignModel.CreatedBy, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@CreatedByName", CampaignModel.CreatedByName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CreatedDate", CreatedDate, DbType.String, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("SaveSMSCampaign", param, null, null, CommandType.StoredProcedure);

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
        public async Task<string> UpdateSMSCampaign(CampaignUpdateParams CampaignModel, string UpdatedDate)
        {
            try
            {
                if (CampaignModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", CampaignModel.ID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CampaignName", CampaignModel.CampaignName, DbType.String, ParameterDirection.Input, -1);

                param.Add("@MessageDetails", CampaignModel.MessageDetails, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CampaignDate", CampaignModel.CampaignDate, DbType.String, ParameterDirection.Input, -1);

                param.Add("@UpdatedBy", CampaignModel.UpdatedBy, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedByName", CampaignModel.UpdatedByName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdateDate", UpdatedDate, DbType.String, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("UpdateSMSCampaign", param, null, null, CommandType.StoredProcedure);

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
        public async Task<string> ScheduleCampaign(ScheduleCampaignParms CampaignModel, string UpdatedDate)
        {
            try
            {
                if (CampaignModel == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@ID", CampaignModel.ID, DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdatedBy", CampaignModel.UpdatedBy, DbType.Int32, ParameterDirection.Input, -1);
                param.Add("@UpdatedByName", CampaignModel.UpdatedByName, DbType.String, ParameterDirection.Input, -1);
                param.Add("@CampaignDate", UpdatedDate, DbType.String, ParameterDirection.Input, -1);
                param.Add("@UpdateDate", UpdatedDate, DbType.String, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("ScheduleCampaign", param, null, null, CommandType.StoredProcedure);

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
        public async Task<string> SaveSMSCampaignDetails(DataTable CampaignDetails)
        {
            try
            {
                if (CampaignDetails == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@SMSCampaignDetails", CampaignDetails, DbType.Object, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("SaveSMSCampaignDetails", param, null, null, CommandType.StoredProcedure);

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
        public async Task<string> UpdateSMSCampaignDetails(DataTable CampaignDetails, DataTable RemovedCustomersDT)
        {
            try
            {
                if (CampaignDetails == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@SMSCampaignDetails", CampaignDetails, DbType.Object, ParameterDirection.Input, -1);
                param.Add("@RemovedCustomerDetails", RemovedCustomersDT, DbType.Object, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("UpdateSMSCampaignDetails", param, null, null, CommandType.StoredProcedure);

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
        public async Task<SMSCampaignHeaderEditModel> GetCampaignHeader(CampaignEditParam CampaignParms)
        {
            using (var db = GetConnection())
            {
                string query = @"select ID as CampaignID,CampaignName,MessageDetails from SMSCampaignMaster Where ID=" + CampaignParms.CampaignID;

                SMSCampaignHeaderEditModel campaignHeader = await db.QueryFirstOrDefaultAsync<SMSCampaignHeaderEditModel>(query);

                return campaignHeader;
            }
        }
        public async Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomers(CampaignEditParam CampaignParms)
        {
            using (var db = GetConnection())
            {
                string query = @"select ID,MobileNumber,Sent,Delivered,CustomerName from SMSCampaignDetails Where BranchID=" + CampaignParms.BranchID + " AND IsActive=1 AND CampaignID=" + CampaignParms.CampaignID;
                IEnumerable<CustomerDetailsParams> customerDetails = await db.QueryAsync<CustomerDetailsParams>(query);

                return customerDetails;
            }
        }
        public async Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomersForAdmin(CampaignEditParam CampaignParms)
        {
            using (var db = GetConnection())
            {
                string query = @"select ID,MobileNumber,Sent,Delivered,CustomerName from SMSCampaignDetails Where IsActive=1 AND CampaignID=" + CampaignParms.CampaignID;
                IEnumerable<CustomerDetailsParams> customerDetails = await db.QueryAsync<CustomerDetailsParams>(query);

                return customerDetails;
            }
        }
        public async Task<IEnumerable<CampIDModel>> GetDistictCampID()
        {
            using (var db = GetConnection())
            {
                string query = @"select Distinct SMSQCampID from SMSCampaignDetails ";
                //Where CreatedDate between '" + DateTime.Now.AddDays(-3).ToString("yyyy/MM/dd")+"' AND '"+DateTime.Now.ToString("yyyy/MM/dd")+"'";
                IEnumerable<CampIDModel> campIDModel = await db.QueryAsync<CampIDModel>(query);

                return campIDModel;
            }


        }
        public async Task<string> UpdateDeliveryStatus(DataTable CampDetailsDT)
        {
            try
            {
                if (CampDetailsDT == null)
                    throw new ArgumentNullException("Input is null or empty");

                DynamicParameters param = new DynamicParameters();
                param.Add("@CampDetails", CampDetailsDT, DbType.Object, ParameterDirection.Input, -1);
                using (var db = GetConnection())
                {
                    var result = await db.ExecuteScalarAsync("UpdateDeliveryDetails", param, null, null, CommandType.StoredProcedure);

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

    }
}
