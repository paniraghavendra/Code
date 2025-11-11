using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public static class EmailLog
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.vwEmailLog> vwEmailLogSelectAll()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwEmailLog> objResult =
                objCon.objTenderCareSystemContainer.EmailLogSelectAll();
            return objResult.ToList<Entities.vwEmailLog>();
        }

        /// <summary>
        /// Function gets data from email log object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary> 
        /// <returns>DataTable</returns>
        public static DataTable EmailLogSelectAll()
        {
            DataTable dtEmailLog = new DataTable();

            List<Entities.vwEmailLog> objEmailLog =
                new List<Entities.vwEmailLog>();
            objEmailLog = vwEmailLogSelectAll();

            if (objEmailLog != null)
            {
                dtEmailLog = Classes.Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }

        /// <summary>
        /// Function gets data form EDM for provided customer
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwEmailLog> vwEmailLogSelectSingle(int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwEmailLog> objResult =
                objCon.objTenderCareSystemContainer.EmailLogSelectSingle(customerID);
            return objResult.ToList<Entities.vwEmailLog>();
        }

        /// <summary>
        /// Function gets data from email log object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable EmailLogSelectSingle(int customerID)
        {
            DataTable dtEmailLog = new DataTable();

            List<Entities.vwEmailLog> objEmailLog =
                new List<Entities.vwEmailLog>();
            objEmailLog = vwEmailLogSelectSingle(customerID);

            if (objEmailLog != null)
            {
                dtEmailLog = Classes.Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }

        /// <summary>
        /// Function gets data form EDM for provided manifestNumber
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="manifestNumber">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwEmailLog> vwEmailLogSelectSingleManifest(string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwEmailLog> objResult =
                objCon.objTenderCareSystemContainer.EmailLogSelectSingleManifest(manifestNumber);
            return objResult.ToList<Entities.vwEmailLog>();
        }

        /// <summary>
        /// Function gets data from email log object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable EmailLogSelectSingleManifest(string manifestNumber)
        {
            DataTable dtEmailLog = new DataTable();

            List<Entities.vwEmailLog> objEmailLog =
                new List<Entities.vwEmailLog>();
            objEmailLog = vwEmailLogSelectSingleManifest(manifestNumber);

            if (objEmailLog != null)
            {
                dtEmailLog = Classes.Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }


        public static DataTable EmailLogSelectTopOneSinglePickUp(string pickupNumber)
        {
            DataTable dtEmailLog = new DataTable();

            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("EmailLogSelectTopOneSinglePickUp", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = pickupNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }          
        }

        /// <summary>
        /// Function inserts record in EmailLog
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By : Ravi K        Date : 31st Jan 2013
        /// Mod Reason  : Added Field for capturing CC Email ID 
        ///               in the Email Log insertion.
        /// Modified By : Ravi K        Date : 12th Feb 2013
        /// Mod Reason  : Added Field for capturing BCC Email ID 
        ///               in the Email Log insertion.
        /// Modified By : Ravi K        Date : 15th Feb 2013
        /// Mod Reason  : Added Field for capturing Email Sent Screen and UserID 
        ///               in the Email Log insertion.
        /// </summary>  
        /// <param name="objEmailLog">to insert values into database</param>
        public static void EmailLogInsert(Entities.EmailLog objEmailLog)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.EmailLogInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EmailLogInsert(objEmailLog.CustomerID
                , objEmailLog.ManifestNumber, objEmailLog.DeliveryDateTime
                , objEmailLog.ManifestAmPm
                , objEmailLog.LoadedCarts, objEmailLog.EmptyCarts
                , objEmailLog.WeighmasterID, objEmailLog.DriverID
                , objEmailLog.CreatedBy, objEmailLog.CreatedDate
                , objEmailLog.ReceipientEmail,objEmailLog.CCEmailID,objEmailLog.BCCEmailID
                ,objEmailLog.EmailCount,objEmailLog.EmailSentScreen,objEmailLog.EmailSentBy
                ,objEmailLog.DeliveryStatus,objEmailLog.EmailFailureReason);
        }

        /// <summary>
        /// Function gets data form EDM for provided manifestNumber  and email id
        /// Created By  : Suvarna S.    Date : 18-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="manifestNumber">For filter</param>
        /// <param name="emailID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwEmailLog> vwEmailLogSelectSingleManifestAndEmailReceipient(
            string manifestNumber, string emailID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwEmailLog> objResult =
                objCon.objTenderCareSystemContainer.
                EmailLogSelectSingleManifestAndEmailReceipient(manifestNumber, emailID);
            return objResult.ToList<Entities.vwEmailLog>();
        }

        /// <summary>
        /// Function gets data from email log object and adds it into datatable
        /// for provided manifestnumber and email id
        /// Created By  : Suvarna S.    Date : 18-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <param name="emailID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable EmailLogSelectSingleManifestAndEmailReceipient(
            string manifestNumber, string emailID)
        {
            DataTable dtEmailLog = new DataTable();

            List<Entities.vwEmailLog> objEmailLog =
                new List<Entities.vwEmailLog>();
            objEmailLog = vwEmailLogSelectSingleManifestAndEmailReceipient(
                manifestNumber, emailID);

            if (objEmailLog != null)
            {
                dtEmailLog = Classes.Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }

        /// <summary>
        /// Function gets data form EDM for provided manifestNumber
        /// Created By  : Suvarna S.    Date : 29-March-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="manifestNumber">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwEmailLog> 
            vwEmailLogSelectTopOneSingleManifest(string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwEmailLog> objResult =
                objCon.objTenderCareSystemContainer.EmailLogSelectTopOneSingleManifest(
                manifestNumber);
            
            return objResult.ToList<Entities.vwEmailLog>();
        }

        /// <summary>
        /// Function gets data from email log object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 29-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable EmailLogSelectTopOneSingleManifest(string manifestNumber)
        {
            DataTable dtEmailLog = new DataTable();

            List<Entities.vwEmailLog> objEmailLog =
                new List<Entities.vwEmailLog>();
            objEmailLog = vwEmailLogSelectTopOneSingleManifest(manifestNumber);

            if (objEmailLog != null)
            {
                dtEmailLog = Classes.Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }

        public static DataTable DxEmailLogSelectAllOnLoad(DateTime fromDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("ManifestNumber");
            dt.Columns.Add("DeliveryDateTime");
            dt.Columns.Add("ManifestAmPm");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("Weighmaster");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("Driver");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreatedByUser");
            dt.Columns.Add("CreatedDate");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("ModifiedByUser");
            dt.Columns.Add("ModifiedDate");
            dt.Columns.Add("IsLocked");
            dt.Columns.Add("IsDeleted");
            dt.Columns.Add("ReceipientEmail");
            dt.Columns.Add("CCEmailID");
            dt.Columns.Add("BCCEmailID");
            dt.Columns.Add("EmailCount");
            dt.Columns.Add("Division");
            dt.Columns.Add("CustomerDivisionID");
            dt.Columns.Add("EmailSentScreen");
            dt.Columns.Add("EmailSentBy");
            dt.Columns.Add("EmailedBy");
            dt.Columns.Add("DeliveryStatus");
            dt.Columns.Add("EmailFailureReason");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("DxEmailLogSelectAllOnLoad", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }
        public static DataTable EmailLogSelectAllOnLoad(DateTime fromDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("ManifestNumber");
            dt.Columns.Add("DeliveryDateTime");
            dt.Columns.Add("ManifestAmPm");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("Weighmaster");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("Driver");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreatedByUser");
            dt.Columns.Add("CreatedDate");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("ModifiedByUser");
            dt.Columns.Add("ModifiedDate");
            dt.Columns.Add("IsLocked");
            dt.Columns.Add("IsDeleted");
            dt.Columns.Add("ReceipientEmail");
            dt.Columns.Add("CCEmailID");
            dt.Columns.Add("BCCEmailID");
            dt.Columns.Add("EmailCount");
            dt.Columns.Add("Division");
            dt.Columns.Add("CustomerDivisionID");
            dt.Columns.Add("EmailSentScreen");
            dt.Columns.Add("EmailSentBy");
            dt.Columns.Add("EmailedBy");
            dt.Columns.Add("DeliveryStatus");
            dt.Columns.Add("EmailFailureReason");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("EmailLogSelectAllOnLoad", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        public static DataTable CTREmailLogSelectAllOnLoad(DateTime fromDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("ManifestNumber");
            dt.Columns.Add("DeliveryDateTime");
            dt.Columns.Add("ManifestAmPm");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("Weighmaster");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("Driver");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreatedByUser");
            dt.Columns.Add("CreatedDate");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("ModifiedByUser");
            dt.Columns.Add("ModifiedDate");
            dt.Columns.Add("IsLocked");
            dt.Columns.Add("IsDeleted");
            dt.Columns.Add("ReceipientEmail");
            dt.Columns.Add("CCEmailID");
            dt.Columns.Add("BCCEmailID");
            dt.Columns.Add("EmailCount");
            dt.Columns.Add("Division");
            dt.Columns.Add("CustomerDivisionID");
            dt.Columns.Add("EmailSentScreen");
            dt.Columns.Add("EmailSentBy");
            dt.Columns.Add("EmailedBy");
            dt.Columns.Add("DeliveryStatus");
            dt.Columns.Add("EmailFailureReason");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CTREmailLogSelectAllOnLoad", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        public static DataTable CSREmailLogSelectAllOnLoad(DateTime fromDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("ManifestNumber");
            dt.Columns.Add("DeliveryDateTime");
            dt.Columns.Add("ManifestAmPm");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("Weighmaster");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("Driver");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreatedByUser");
            dt.Columns.Add("CreatedDate");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("ModifiedByUser");
            dt.Columns.Add("ModifiedDate");
            dt.Columns.Add("IsLocked");
            dt.Columns.Add("IsDeleted");
            dt.Columns.Add("ReceipientEmail");
            dt.Columns.Add("CCEmailID");
            dt.Columns.Add("BCCEmailID");
            dt.Columns.Add("EmailCount");
            dt.Columns.Add("Division");
            dt.Columns.Add("CustomerDivisionID");
            dt.Columns.Add("EmailSentScreen");
            dt.Columns.Add("EmailSentBy");
            dt.Columns.Add("EmailedBy");
            dt.Columns.Add("DeliveryStatus");
            dt.Columns.Add("EmailFailureReason");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CSREmailLogSelectAllOnLoad", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        public static DataTable RetiredCartEmailLogSelectAllOnLoad(DateTime fromDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("ManifestNumber");
            dt.Columns.Add("DeliveryDateTime");
            dt.Columns.Add("ManifestAmPm");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("Weighmaster");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("Driver");
            dt.Columns.Add("CreatedBy");
            dt.Columns.Add("CreatedByUser");
            dt.Columns.Add("CreatedDate");
            dt.Columns.Add("ModifiedBy");
            dt.Columns.Add("ModifiedByUser");
            dt.Columns.Add("ModifiedDate");
            dt.Columns.Add("IsLocked");
            dt.Columns.Add("IsDeleted");
            dt.Columns.Add("ReceipientEmail");
            dt.Columns.Add("CCEmailID");
            dt.Columns.Add("BCCEmailID");
            dt.Columns.Add("EmailCount");
            dt.Columns.Add("Division");
            dt.Columns.Add("CustomerDivisionID");
            dt.Columns.Add("EmailSentScreen");
            dt.Columns.Add("EmailSentBy");
            dt.Columns.Add("EmailedBy");
            dt.Columns.Add("DeliveryStatus");
            dt.Columns.Add("EmailFailureReason");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RetiredCartsEmailLogSelectAllOnLoad", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        #endregion Functions
    }
}