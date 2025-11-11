using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entities;
using System.Data;
using TenderCareSystem.Classes;
using System.Data.Objects;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    /// <summary>
    /// Created By: Ravi K      Date: 16th Jan 2014
    /// Remarks: this class implements the functioanlity for
    ///          all the operations performed on Discard Linens 
    ///          being Discards processed thru CP.
    /// </summary>
    class DiscardLinen
    {
        /// <summary>
        /// Created By: Ravi K      Date:16th Jan 2014
        /// Remarks: Fetches the Most Recent Discard Ticket Number
        ///          from the db.
        /// </summary>
        /// <returns></returns>
        public static string GetMaxDiscardTicketNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwMaxDiscardTicketNumber> objResult =
                objCon.objTenderCareSystemContainer.GetMaxDiscardTicketNumber();

            int discardTicketNumber =VC.ToInt32(objResult.FirstOrDefault().MaxDiscardTicketNumber);

            discardTicketNumber = discardTicketNumber + 1;

            string NextdiscardTicket = "BCT-" + discardTicketNumber.ToString();
            return NextdiscardTicket;
        }

        /// <summary>
        /// Created By: Ravi K      Date:16th Jan 2014
        /// Remarks:    Inserts the Discard Items at each instance of addign a
        ///             a new Discard item for Processing in Cart Packer form.
        /// </summary>
        /// <param name="objDiscardLinenItems"></param>
        /// <returns></returns>
        internal static int InsertDiscardItems(DiscardLinenItems objDiscardLinenItems)
        {
            ConnectionString objcon = new ConnectionString();
            ObjectResult<Entities.DiscardsLinenItemsInsert> objResult =
                objcon.objTenderCareSystemContainer.DiscardsLinenItemsInsert(
                objDiscardLinenItems.DiscardLinenItemID,
                objDiscardLinenItems.CustomerID,
                objDiscardLinenItems.DivisionID,
                objDiscardLinenItems.DiscardLinenCategoryID,
                objDiscardLinenItems.DiscardLinenBillingMethod,
                objDiscardLinenItems.Discard_Quantity,
                objDiscardLinenItems.Disc_NetWeight,
                objDiscardLinenItems.Disc_GrossWeight,
                objDiscardLinenItems.DateTimeProcessed,
                objDiscardLinenItems.UserID, objDiscardLinenItems.isCartManuallyEntered,
                objDiscardLinenItems.DiscardType,
                objDiscardLinenItems.HumanReadableCartID,
                objDiscardLinenItems.DiscardTicketNumber);
            int discardID = Convert.ToInt32(objResult.FirstOrDefault().DiscardID);
            return discardID;            
        }

        /// <summary>
        /// Created By: Ravi K      Date:16th Jan 2014
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <returns></returns>
        internal static DataTable SelectRecentDiscardTicketNumber(int customerID, int divisionID, int linenItemID)
        {
            DataTable dtDiscardTicketData = new DataTable();

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.DiscardLinenItemSelectView> objResult =
                objCon.objTenderCareSystemContainer.DiscardTicketNumberSelectbyConditions(customerID, divisionID, linenItemID);

            List<Entities.DiscardLinenItemSelectView> objDiscardItemDetail = objResult.ToList<Entities.DiscardLinenItemSelectView>();

            if ((objDiscardItemDetail != null) && (objDiscardItemDetail.Count > 0))
            {
                dtDiscardTicketData = Classes.Common.ListToDataTable(objDiscardItemDetail);
            }

            return dtDiscardTicketData;
        }


        public static DataTable GetDiscardItemInCustomerReportData(int customerId,int costCenter,DateTime fromdate,DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDiscardItemInCustomerReportData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = customerId;
                cmd.Parameters.Add("@costCenter", SqlDbType.VarChar).Value = costCenter;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }


        public static DataTable GetDiscardItemInCustomerReportData_07032025(int customerId, int costCenter, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDiscardsItemsReport_07032025", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = customerId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenter;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }

        public static DataTable GetDiscardRewashItemsReportData(int customerId, int costCenter, DateTime fromdate, DateTime toDate, int reportType)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDiscardRewashItemsReportData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = customerId;
                cmd.Parameters.Add("@costCenter", SqlDbType.VarChar).Value = costCenter;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@reportType", SqlDbType.VarChar).Value = reportType;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }

        public static DataTable GetRewashItemsReportDataByType(int customerId, int costCenter, DateTime fromdate, DateTime toDate, int reportType)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetRewashItemsReportDataByType", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = customerId;
                cmd.Parameters.Add("@costCenter", SqlDbType.VarChar).Value = costCenter;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@reportType", SqlDbType.VarChar).Value = reportType;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;
        }

    }
}
