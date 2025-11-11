using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using TenderCareSystem.Classes;
using System.Data.Objects;

namespace TenderCareSystem.BL
{
    /// <summary>
    /// 
    /// </summary>
    class PickUpEmailLog
    {
        /// <summary>
        /// Created By: Ravi K 
        /// Date: 17th Mar 2013
        /// Remarks: Picks up SinglePickupEmail Recipient
        /// </summary>
        /// <param name="IncomingSoilNumber"></param>
        /// <param name="emailID"></param>
        /// <returns></returns>
        public static DataTable PickupEmailLogSelectSinglePickUpAndEmailReceipient(string incomingSoilNumber, string emailID)
        {
            DataTable dtPickupEmailLog = new DataTable();

            List<Entities.vwPickupEmailLog> objPickupEmailLog =
                new List<Entities.vwPickupEmailLog>();
            objPickupEmailLog = vwPickupEmailLogSelectSinglePickUpAndEmailReceipient(incomingSoilNumber, emailID);

            if (objPickupEmailLog != null)
            {
                dtPickupEmailLog = Classes.Common.ListToDataTable(objPickupEmailLog);
            }

            return dtPickupEmailLog;
            
        }

        /// <summary>
        /// Created By: Ravi K 
        /// Date: 17th Mar 2013
        /// Remarks: Picks up SinglePickupEmail Recipient
        /// </summary>
        /// <param name="IncomingSoilNumber"></param>
        /// <param name="emailID"></param>
        /// <returns></returns>
        public static List<Entities.vwPickupEmailLog> vwPickupEmailLogSelectSinglePickUpAndEmailReceipient(string incomingSoilNumber, string emailID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwPickupEmailLog> objResult =
                objCon.objTenderCareSystemContainer.PickupEmailLogSelectSinglePickUpAndEmailReceipient(incomingSoilNumber, emailID);
            return objResult.ToList<Entities.vwPickupEmailLog>();
        }

        /// <summary>
        /// Created By: Ravi K 
        /// Date: 17th Mar 2013
        /// Remarks: Picks up SinglePickupEmail Recipient
        /// </summary>
        /// <param name="objPickupEmailLog"></param>
        public static void PickupEmailLogInsert(Entities.PickupEmailLog objPickupEmailLog)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.PickupEmailLogInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.PickupEmailLogInsert(objPickupEmailLog.CustomerID
                , objPickupEmailLog.IncomingSoilNumber,objPickupEmailLog.DateTimeProcessed
                , objPickupEmailLog.PickupDateTime,objPickupEmailLog.PickupDate
                , objPickupEmailLog.PickupTime 
                , objPickupEmailLog.WeighmasterID, objPickupEmailLog.DriverID
                , objPickupEmailLog.CreatedBy, objPickupEmailLog.CreatedDate,objPickupEmailLog.ModifiedBy
                ,objPickupEmailLog.ModifiedDate,objPickupEmailLog.IsLocked,objPickupEmailLog.IsDeleted 
                , objPickupEmailLog.ReceipientEmail,objPickupEmailLog.EmailCount, objPickupEmailLog.CCEmailID
                , objPickupEmailLog.BCCEmailID
                , objPickupEmailLog.EmailSentScreen, objPickupEmailLog.EmailSentBy
                , objPickupEmailLog.DeliveryStatus, objPickupEmailLog.EmailFailureReason);
        }

        /// <summary>
        /// Created By: Ravi K 
        /// Date: 18th Mar 2013
        /// Remarks: Picks up Pickup Email Log
        /// </summary>
        /// <returns></returns>
        public static DataTable PickupLogSelectbyFilters(string customerName,string divisionName,string pickupNumber,DateTime FromDate,DateTime ToDate)
        {
            DataTable dtPickupEmailLog = new DataTable();

            List<Entities.vwPickupEmailLog> objPickupEmailLog =
                new List<Entities.vwPickupEmailLog>();
            objPickupEmailLog = vwPickupEmailLogSelectByFilters(customerName, divisionName, pickupNumber, FromDate, ToDate);

            if (objPickupEmailLog != null)
            {
                dtPickupEmailLog = Classes.Common.ListToDataTable(objPickupEmailLog);
            }

            return dtPickupEmailLog;
        }

        /// <summary>
        /// Created By: Ravi K 
        /// Date: 18th Mar 2013
        /// Remarks: Picks up Pickup Email Log
        /// </summary>
        /// <returns></returns>
        private static List<Entities.vwPickupEmailLog> vwPickupEmailLogSelectByFilters(string customerName, string divisionName, 
            string pickupNumber, DateTime FromDate, DateTime ToDate)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 60;
            ObjectResult<Entities.vwPickupEmailLog> objResult =
                objCon.objTenderCareSystemContainer.PickupEmailLogSelectbyFilters(customerName, divisionName, 
                pickupNumber, FromDate, ToDate);
            return objResult.ToList<Entities.vwPickupEmailLog>();
        }

        /// <summary>
        /// Created By: Ravi K      Date:29th Nov 2013
        /// Remarks: Function stores the retrived Pickup email log to
        ///          a datatable.
        /// </summary>
        /// <returns></returns>
        public static DataTable PickupLogSelectTop1Days()
        {
            DataTable dtPickupEmailLog = new DataTable();

            List<Entities.vwPickupEmailLog> objPickupEmailLogTop1Date =
                new List<Entities.vwPickupEmailLog>();
            objPickupEmailLogTop1Date = vwPickupEmailLogSelectfor1Day();

            if (objPickupEmailLogTop1Date != null)
            {
                dtPickupEmailLog = Classes.Common.ListToDataTable(objPickupEmailLogTop1Date);
            }

            return dtPickupEmailLog;
        }

        /// <summary>
        /// Created By: Ravi K 
        /// Date: 18th Mar 2013
        /// Remarks: Picks up Pickup Email Log
        /// </summary>
        /// <returns></returns>
        private static List<Entities.vwPickupEmailLog> vwPickupEmailLogSelectfor1Day()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwPickupEmailLog> objResult =
                objCon.objTenderCareSystemContainer.PickupEmailLogSelectTop1Day();
            return objResult.ToList<Entities.vwPickupEmailLog>();
        }
    }
}
