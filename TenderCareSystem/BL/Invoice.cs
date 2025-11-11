using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class Invoice
    {
        #region Functions

        /// <summary>
        /// Function gets data from vwInvoiceManifest during invoice generation.
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="customerID">for filtering data from database</param>
        /// <param name="fromDate">for filtering data from database</param>
        /// <param name="toDate">for filtering data from database</param>
        /// <param name="fromManifestNumber">for filtering data from database</param>
        /// <param name="toManifestNumber">for filtering data from database</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwInvoiceManifest> vwInvoiceManifestSelect(
            int customerID, DateTime fromDate, DateTime toDate, 
            string fromManifestNumber, string toManifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInvoiceManifest> objResult =
                objCon.objTenderCareSystemContainer.vwInvoiceManifestSelect
                (customerID, fromDate, toDate, fromManifestNumber, toManifestNumber);

            return objResult.ToList<Entities.vwInvoiceManifest>();
        }        

        /// <summary>
        /// Function gets vwInvoiceManifest info in a datatable
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="customerID">for filtering data from database</param>
        /// <param name="fromDate">for filtering data from database</param>
        /// <param name="toDate">for filtering data from database</param>
        /// <param name="fromManifestNumber">for filtering data from database</param>
        /// <param name="toManifestNumber">for filtering data from database</param>
        /// <returns>DataTable</returns>
        public static DataTable InvoiceManifestSelect(
            int customerID, DateTime fromDate, DateTime toDate,
            string fromManifestNumber, string toManifestNumber)
        {
            List<Entities.vwInvoiceManifest> objInvoiceManifest =
                new List<Entities.vwInvoiceManifest>();
            objInvoiceManifest = vwInvoiceManifestSelect(customerID,
                fromDate, toDate, fromManifestNumber, toManifestNumber);

            DataTable dtInvoiceManifest = new DataTable();

            if ((objInvoiceManifest != null) 
                && (objInvoiceManifest.Count > 0))
            {
                dtInvoiceManifest =
                    Classes.Common.ListToDataTable(objInvoiceManifest);
            }

            return dtInvoiceManifest;
        }

        /// <summary>
        /// Function gets data from vwInvoiceManifestDetail during invoice generation.
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="manifestNumbers">for filtering data from database</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwInvoiceManifestDetail> vwInvoiceManifestDetailSelect(
            string manifestNumbers)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInvoiceManifestDetail> objResult =
                objCon.objTenderCareSystemContainer.vwInvoiceManifestDetailSelect
                (manifestNumbers);

            return objResult.ToList<Entities.vwInvoiceManifestDetail>();
        }

        /// <summary>
        /// Function gets vwInvoiceManifestDetail info in a datatable
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="manifestNumbers">for filtering data from database</param>
        /// <returns>DataTable</returns>
        public static DataTable InvoiceManifestDetailSelect(
            string manifestNumbers)
        {
            List<Entities.vwInvoiceManifestDetail> objInvoiceManifestDetails =
                new List<Entities.vwInvoiceManifestDetail>();
            objInvoiceManifestDetails = vwInvoiceManifestDetailSelect(manifestNumbers);

            DataTable dtInvoiceManifestDetails = new DataTable();

            if ((objInvoiceManifestDetails != null) 
                && (objInvoiceManifestDetails.Count > 0))
            {
                dtInvoiceManifestDetails =
                    Classes.Common.ListToDataTable(objInvoiceManifestDetails);
            }

            return dtInvoiceManifestDetails;
        }

        /// <summary>
        /// Function gets data from vwInvoiceOutgoingCleanSelect during invoice generation.
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outgoingCleanNumbers">for filtering data from database</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwInvoiceOutgoingClean> vwInvoiceOutgoingCleanSelect(
            string outgoingCleanNumbers)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInvoiceOutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.vwInvoiceOutgoingCleanSelect
                (outgoingCleanNumbers);

            return objResult.ToList<Entities.vwInvoiceOutgoingClean>();
        }

        /// <summary>
        /// Function gets vwInvoiceOutgoingClean info in a datatable
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="outgoingCleanNumbers">for filtering data from database</param>  
        /// <returns>DataTable</returns>
        public static DataTable InvoiceOutgoingCleanSelect(
            string outgoingCleanNumbers)
        {
            List<Entities.vwInvoiceOutgoingClean> objInvoiceOutgoingClean =
                new List<Entities.vwInvoiceOutgoingClean>();
            objInvoiceOutgoingClean = vwInvoiceOutgoingCleanSelect(outgoingCleanNumbers);

            DataTable dtInvoiceManifestDetails = new DataTable();

            if ((objInvoiceOutgoingClean != null) 
                && (objInvoiceOutgoingClean.Count > 0))
            {
                dtInvoiceManifestDetails =
                    Classes.Common.ListToDataTable(objInvoiceOutgoingClean);
            }

            return dtInvoiceManifestDetails;
        }

        /// <summary>
        /// Function gets data from vwInvoiceOutgoingCleanLinenItemsSelect during invoice generation.
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outgoingCleanNumbers">for filtering data from database</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwInvoiceOutgoingCleanLinenItem> 
            vwInvoiceOutgoingCleanLinenItemsSelect(string outgoingCleanNumbers)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInvoiceOutgoingCleanLinenItem> objResult =
                objCon.objTenderCareSystemContainer.vwInvoiceOutgoingCleanLinenItemsSelect
                (outgoingCleanNumbers);

            return objResult.ToList<Entities.vwInvoiceOutgoingCleanLinenItem>();
        }

        /// <summary>
        /// Function gets vwInvoiceOutgoingCleanLinenItemsSelect info in a datatable
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="outgoingCleanNumbers">for filtering data from database</param>
        /// <returns>DataTable</returns>
        public static DataTable InvoiceOutgoingCleanLinenItemsSelect(
            string outgoingCleanNumbers)
        {
            List<Entities.vwInvoiceOutgoingCleanLinenItem> objInvoiceOutgoingCleanLinenItem =
                new List<Entities.vwInvoiceOutgoingCleanLinenItem>();
            objInvoiceOutgoingCleanLinenItem = 
                vwInvoiceOutgoingCleanLinenItemsSelect(outgoingCleanNumbers);

            DataTable dtInvoiceManifestDetails = new DataTable();

            if ((objInvoiceOutgoingCleanLinenItem != null) 
                && (objInvoiceOutgoingCleanLinenItem.Count > 0))
            {
                dtInvoiceManifestDetails =
                    Classes.Common.ListToDataTable(objInvoiceOutgoingCleanLinenItem);
            }

            return dtInvoiceManifestDetails;
        }

        /// <summary>
        /// Function gets data from vwInvoiceManifest during invoice generation.
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="customerID">for filtering data from database</param>
        /// <param name="fromDate">for filtering data from database</param>
        /// <param name="toDate">for filtering data from database</param>
        /// <param name="fromManifestNumber">for filtering data from database</param>
        /// <param name="toManifestNumber">for filtering data from database</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwInvoice> vwInvoiceSelect(
            int customerID, DateTime fromDate, DateTime toDate,
            string fromManifestNumber, string toManifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInvoice> objResult =
                objCon.objTenderCareSystemContainer.vwInvoiceSelect
                (customerID, fromDate, toDate, fromManifestNumber, toManifestNumber);

            return objResult.ToList<Entities.vwInvoice>();
        }

        /// <summary>
        /// Function gets vwInvoiceManifest info in a datatable
        /// Created By  : Suvarna S.    Date : 03-January-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="customerID">for filtering data from database</param>
        /// <param name="fromDate">for filtering data from database</param>
        /// <param name="toDate">for filtering data from database</param>
        /// <param name="fromManifestNumber">for filtering data from database</param>
        /// <param name="toManifestNumber">for filtering data from database</param>
        /// <returns>DataTable</returns>
        public static DataTable InvoiceSelect(
            int customerID, DateTime fromDate, DateTime toDate,
            string fromManifestNumber, string toManifestNumber)
        {
            List<Entities.vwInvoice> objInvoiceManifest =
                new List<Entities.vwInvoice>();
            objInvoiceManifest = vwInvoiceSelect(customerID,
                fromDate, toDate, fromManifestNumber, toManifestNumber);

            DataTable dtInvoiceManifest = new DataTable();

            if ((objInvoiceManifest != null) 
                && (objInvoiceManifest.Count > 0))
            {
                dtInvoiceManifest =
                    Classes.Common.ListToDataTable(objInvoiceManifest);
            }

            return dtInvoiceManifest;
        }

        public static DataTable GetBulkInvoicingByCustomerAndCostCenter(int custId, int custDiv, DateTime fromDate,DateTime toDate  )
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBulkInvoicingByCustomerAndCostCenter", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costcenterID", SqlDbType.VarChar).Value = custDiv;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }
        
        public static DataTable GetBillingSectonCByCustomerAndCostCenter(int custId, int custDiv, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBillingSectonCByCustomerAndCostCenter", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costcenterID", SqlDbType.VarChar).Value = custDiv;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }

        public static DataTable GetBillingDataForInvoiceGeneration(int custId, int custDiv, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBillingDataForInvoiceGeneration", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = custDiv;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;
        }
        public static DataTable BillingReportForSectionBAndC(int custId, int custDiv, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("BillingReportForSectionBAndC", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = custDiv;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }

        public static decimal GetUnitCostInDollarForBilling(int custId, int custDiv, int linenItemId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetUnitCostInDollarForBilling", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costcenterID", SqlDbType.VarChar).Value = custDiv;
                cmd.Parameters.Add("@linenItemId", SqlDbType.VarChar).Value = linenItemId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToDecimal(dt.Rows[0]["UnitCost"].ToString());
                    }
                    else
                    {
                        return 0;
                    }
                }

            }


        }

        public static void InvoiceHeaderInsert( int custId, int costCenterId,
            DateTime fromdate, DateTime todate, int invoiceNumber)
        {

            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InvoiceHeaderInsert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;
                cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@todate", SqlDbType.VarChar).Value = todate;
                cmd.Parameters.Add("@invoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }


        }


        public static int GetInvoiceNumberByCustomerAndCostCenter(int custId, int costCenterId, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceNumberByCustomerAndCostCenter", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;
                cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@todate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToInt32(dt.Rows[0]["InvoiceNumber"].ToString());
                    }
                    //else
                    //{
                    //    return 0;
                    //}
                    //else
                    //{
                    //    int invoiceNumber = GetInvoiceLastNumber() + 1;
                    //    //InvoiceHeaderInsert(custId, costCenterId, fromdate, toDate,invoiceNumber);
                    //    return invoiceNumber;

                    //}
                    return 0;
                }

            }
        }


        public static int GetInvoiceLastNumber()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceLastNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToInt32(dt.Rows[0]["InvoiceNumber"].ToString());
                    }
                    else
                    {
                        return 6000000;
                    }
                }

            }
        }

        public static DataTable GetNewBillingReport(DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetNewBillingReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@todate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    return dt;
                }

            }
        }

        public static void UpdateInvoiceValuesInHeader(string invoiceNumber,decimal totalNetWeight, decimal totalcost, DateTime Begindate, DateTime EndDate)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateInvoiceValuesInHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@InvoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                cmd.Parameters.Add("@totalNetWeight", SqlDbType.VarChar).Value = totalNetWeight;
                cmd.Parameters.Add("@totalCost", SqlDbType.VarChar).Value = totalcost;
                cmd.Parameters.Add("@beginDate", SqlDbType.VarChar).Value = Begindate;
                cmd.Parameters.Add("@endDate", SqlDbType.VarChar).Value = EndDate;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        public static void InsertValuesInInvoiceHeader(int invoiceNumber, decimal totalNetWeight, decimal totalcost, DateTime Begindate, DateTime EndDate,
                                                       string invoiceNumberString, DateTime invoiceDate, DateTime selectedFromDate, DateTime selectedToDate,
                                                       int custId, int DivId, int totalQty)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertValuesInInvoiceHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@invoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                cmd.Parameters.Add("@totalNetWeight", SqlDbType.VarChar).Value = totalNetWeight;
                cmd.Parameters.Add("@totalcost", SqlDbType.VarChar).Value = totalcost;
                cmd.Parameters.Add("@Begindate", SqlDbType.VarChar).Value = Begindate;
                cmd.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = EndDate;
                cmd.Parameters.Add("@invoiceNumberString", SqlDbType.VarChar).Value = invoiceNumberString;
                cmd.Parameters.Add("@invoiceDate", SqlDbType.VarChar).Value = invoiceDate;
                cmd.Parameters.Add("@selectedFromDate", SqlDbType.VarChar).Value = selectedFromDate;
                cmd.Parameters.Add("@selectedToDate", SqlDbType.VarChar).Value = selectedToDate;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@DivId", SqlDbType.VarChar).Value = DivId;
                cmd.Parameters.Add("@totalQty", SqlDbType.VarChar).Value = totalQty;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

        }


        public static void InsertInvoiceValuesInDetail(int invoiceNumber, DateTime deldate, string deltime, string day, int custId, int DivId, 
                                                        string manifestnumber, int cardId, int billingMethod, decimal netWt,
                                                        int qty, int linenItemId, decimal unitcostIndollar,string outgoingcleannumber)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertInvoiceValuesInDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@InvoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                cmd.Parameters.Add("@delDate", SqlDbType.VarChar).Value = deldate;
                cmd.Parameters.Add("@delTime", SqlDbType.VarChar).Value = deltime;
                cmd.Parameters.Add("@day", SqlDbType.VarChar).Value = day;
                cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@DivisionId", SqlDbType.VarChar).Value = DivId;
                cmd.Parameters.Add("@manifestNumber", SqlDbType.VarChar).Value = manifestnumber;
                cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cardId;
                cmd.Parameters.Add("@billingMethod", SqlDbType.VarChar).Value = billingMethod;
                cmd.Parameters.Add("@netWt", SqlDbType.VarChar).Value = netWt;
                cmd.Parameters.Add("@Qty", SqlDbType.VarChar).Value = qty;
                cmd.Parameters.Add("@linenItemId", SqlDbType.VarChar).Value = linenItemId;
                cmd.Parameters.Add("@unitcostInDollar", SqlDbType.VarChar).Value = unitcostIndollar;
                cmd.Parameters.Add("@outgoingcleanNumber", SqlDbType.VarChar).Value = outgoingcleannumber;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

        }


        public static DataTable GetBiilingSectionBReport(DateTime fromdate, DateTime toDate, int custId, int CostCenterId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBiilingSectionBReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@CostCenter", SqlDbType.VarChar).Value = CostCenterId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    return dt;
                }

            }
        }

        public static int GetDeliveryFeesByManifestNumber(string manifestnumber)
        {
            try
            {
                DataTable dt = new DataTable();
                ConnectionString objCon = new ConnectionString();
                using (SqlConnection con = new SqlConnection(objCon.GetConnectionString()))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDeliveryFeesByManifestNumber", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@manifestnumber", SqlDbType.VarChar).Value = manifestnumber;

                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                // Check if the value exists and is not NULL in the database
                                if (dt.Rows[0]["Deliveryfee"] != DBNull.Value)
                                {
                                    // Return the value directly without converting to string
                                    return Convert.ToInt32(dt.Rows[0]["Deliveryfee"]);
                                }
                                else
                                {
                                    return 0; // Return 0 if the delivery fee is NULL
                                }
                            }
                            else
                            {
                                return 0; // Return 0 if no rows are returned
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public static DataTable GetInvoiceHeaderData(int invoiceNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceHeaderData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@invoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    return dt;
                }

            }
        }

        public static DataTable GetInvoiceDetailData(int invoiceNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceDetailData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@invoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    return dt;
                }

            }
        }


        #endregion Functions
    }
}