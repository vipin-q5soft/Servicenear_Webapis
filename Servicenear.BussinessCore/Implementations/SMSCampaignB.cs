
using Servicenear.BussinessCore.Interfaces;
using Servicenear.DataCore.IRepository;
using Servicenear.ModelCore.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Servicenear.BussinessCore.Implementations
{
    public class SMSCampaignB : ISMSCampaignB
    {
        readonly ISMSCampaignRepository _CampaignRepo;


      

        public SMSCampaignB(ISMSCampaignRepository smsCampaignRepository)
        {
            _CampaignRepo = smsCampaignRepository;

        }
        public Task<IEnumerable<SMSCampaignModel>> GetSMSCampaigns(BranchParms parms)
        {

            return _CampaignRepo.GetSMSCampaigns(parms);
        }
        public Task<IEnumerable<SMSCampaignModel>> GetSMSCampaignsForAdmin()
        {

            return _CampaignRepo.GetSMSCampaignsForAdmin();
        }
        public Task<string> SaveSMSCampaign(SMSCampaignParams parms)
        {
            
            string CreatedDate = DateTime.Now.ToString();
            return _CampaignRepo.SaveSMSCampaign(parms, CreatedDate);
        }
        public Task<string> ScheduleCampaign(ScheduleCampaignParms parms)
        {
            
            string UpdatedDate = DateTime.Now.ToString();
            return _CampaignRepo.ScheduleCampaign(parms, UpdatedDate);
        }
        public Task<string> UpdateSMSCampaign(CampaignUpdateParams parms)
        {
            
            string UpdatedDate = DateTime.Now.ToString();
            return _CampaignRepo.UpdateSMSCampaign(parms, UpdatedDate);
        }
        public Task<string> SaveSMSCampaignDetails(IEnumerable<CustomerDetailsParams> parms, SMSCampaignHeader header)
        {
            DataTable campaginDetails = getCampaignDetailsForInsertDT(parms, header);
            return _CampaignRepo.SaveSMSCampaignDetails(campaginDetails);
        }
        public Task<string> UpdateSMSCampaignDetails(IEnumerable<CustomerDetailsParams> parms, IEnumerable<CustomerDetailsParams> removedCustomers, SMSCampaignHeader header)
        {
            DataTable campaginDetails = getCampaignDetailsForInsertDT(parms, header);
            DataTable RemovedCustomerDT = getCampaignDetailsForInsertDT(removedCustomers, header);
            return _CampaignRepo.UpdateSMSCampaignDetails(campaginDetails, RemovedCustomerDT);
        }
        private DataTable getCampaignDetailsForInsertDT(IEnumerable<CustomerDetailsParams> parms, SMSCampaignHeader header)
        {
            DataTable CampaignDetailsDt = new DataTable();
            CampaignDetailsDt.TableName = "campaignDetails";
            CampaignDetailsDt.Columns.Add("ID");
            CampaignDetailsDt.Columns.Add("CampaignID");
            CampaignDetailsDt.Columns.Add("MobileNumber");
            CampaignDetailsDt.Columns.Add("CustomerName");
            CampaignDetailsDt.Columns.Add("Sent");
            CampaignDetailsDt.Columns.Add("Delivered");
            CampaignDetailsDt.Columns.Add("CreatedBy");
            CampaignDetailsDt.Columns.Add("CreatedByName");
            CampaignDetailsDt.Columns.Add("UpdatedBy");
            CampaignDetailsDt.Columns.Add("UpdatedByName");
            CampaignDetailsDt.Columns.Add("CreatedDate");
            CampaignDetailsDt.Columns.Add("UpdatedDate");
            CampaignDetailsDt.Columns.Add("IsActive");
            CampaignDetailsDt.Columns.Add("BranchID");
            CampaignDetailsDt.Columns.Add("BranchName");



            foreach (CustomerDetailsParams campaignDetails in parms)
            {
                DataRow CampaignDetailsDr = CampaignDetailsDt.NewRow();
                CampaignDetailsDr["ID"] = campaignDetails.ID;
                CampaignDetailsDr["CampaignID"] = header.CampaignID;
                CampaignDetailsDr["MobileNumber"] = campaignDetails.MobileNumber;
                CampaignDetailsDr["CustomerName"] = campaignDetails.CustomerName;
                CampaignDetailsDr["Sent"] = false;
                CampaignDetailsDr["Delivered"] = false;
                CampaignDetailsDr["CreatedBy"] = header.CreatedBy;
                CampaignDetailsDr["CreatedByName"] = header.CreatedByName;
                CampaignDetailsDr["UpdatedBy"] = header.CreatedBy;
                CampaignDetailsDr["UpdatedByName"] = header.CreatedByName;
                
                //string CreatedDate = DateTime.Now.ToString();
                CampaignDetailsDr["CreatedDate"] = DateTime.Now;
                CampaignDetailsDr["UpdatedDate"] = DateTime.Now;
                CampaignDetailsDr["IsActive"] = true;
                CampaignDetailsDr["BranchID"] = header.BranchID;
                CampaignDetailsDr["BranchName"] = header.BranchName;
                CampaignDetailsDt.Rows.Add(CampaignDetailsDr);
            }

            return CampaignDetailsDt;
        }

        public Task<IEnumerable<CustomerDetailsParams>> GetSelectedCustomers(CampaignEditParam parms)
        {

            return _CampaignRepo.GetSelectedCustomers(parms);
        }
        public async Task<CampaignEditParams> GetSelectedCampaign(CampaignEditParam parms)
        {
            CampaignEditParams campaignDetails = new CampaignEditParams();
            campaignDetails.details = await _CampaignRepo.GetSelectedCustomers(parms);
            campaignDetails.header = await _CampaignRepo.GetCampaignHeader(parms);
            return campaignDetails;
        }
        public async Task<CampaignEditParams> GetSelectedCampaignForAdmin(CampaignEditParam parms)
        {
            CampaignEditParams campaignDetails = new CampaignEditParams();
            campaignDetails.details = await _CampaignRepo.GetSelectedCustomersForAdmin(parms);
            campaignDetails.header = await _CampaignRepo.GetCampaignHeader(parms);
            return campaignDetails;
        }

        public async Task<CampaignModel> SendSMSCampaign(CampaignSendParam parms)
        {
            int availableSMS = await _CampaignRepo.GetAvailableSMSForBranch(parms);
            if (availableSMS > 0)
            {
                CampaignModel campaign = await _CampaignRepo.GetCustomersToSend(parms, availableSMS);
                return campaign;
            }
            else
            {
                return null;
            }
        }
        public async Task<string> GetCampaignMessageForTest(CampaignSendParam parms)
        {
            string messageDetails = await _CampaignRepo.GetCampaignMessageForTest(parms);
            return messageDetails;
        }
        public async Task<CampaignSMSCount> GetCampaignSMSCount(CampaignSendParam parms)
        {
            CampaignSMSCount messageDetails = await _CampaignRepo.GetCampaignSMSCount(parms);
            return messageDetails;
        }
        public async Task<IEnumerable<CampIDModel>> GetDistictCampID()
        {
            var campIDList = await _CampaignRepo.GetDistictCampID();
            return campIDList;
        }
        public async Task<string> UpdateDeliveryStatus(List<DeliveryReportCampReport> campDetails, string SMSQCampID)
        {
            DataTable campDetailsDT = getCampaignDetailsForInsertDT(campDetails, SMSQCampID);
            var campIDList = await _CampaignRepo.UpdateDeliveryStatus(campDetailsDT);
            return campIDList;
        }
        private DataTable getCampaignDetailsForInsertDT(List<DeliveryReportCampReport> parms, string SMSQCampID)
        {
            DataTable CampDetailsDt = new DataTable();
            CampDetailsDt.TableName = "CampDetails";
            CampDetailsDt.Columns.Add("ID");
            CampDetailsDt.Columns.Add("SMSQCampID");
            CampDetailsDt.Columns.Add("MobileNumber");
            CampDetailsDt.Columns.Add("Delivered");

            int i = 1;
            foreach (DeliveryReportCampReport campReport in parms)
            {
                DataRow attendanceDr = CampDetailsDt.NewRow();
                attendanceDr["ID"] = i;
                attendanceDr["SMSQCampID"] = SMSQCampID;
                attendanceDr["MobileNumber"] = campReport.mobile;
                attendanceDr["Delivered"] = campReport.dlr == "DELIVERED" ? true : false;

                i++;
                CampDetailsDt.Rows.Add(attendanceDr);
            }

            return CampDetailsDt;
        }
    }
}
