using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportAutomationScheduler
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
                dtEmailLog = Common.ListToDataTable(objEmailLog);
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
                dtEmailLog = Common.ListToDataTable(objEmailLog);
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
                dtEmailLog = Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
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
                , objEmailLog.ReceipientEmail, objEmailLog.CCEmailID, objEmailLog.BCCEmailID
                , objEmailLog.EmailCount, objEmailLog.EmailSentScreen, objEmailLog.EmailSentBy
                , objEmailLog.DeliveryStatus, objEmailLog.EmailFailureReason);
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
                dtEmailLog = Common.ListToDataTable(objEmailLog);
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
                dtEmailLog = Common.ListToDataTable(objEmailLog);
            }

            return dtEmailLog;
        }

        #endregion Functions
    }
}
