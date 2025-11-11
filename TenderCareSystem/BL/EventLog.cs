using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;

namespace TenderCareSystem.BL
{
    public static class EventLog
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>             
        public static List<Entities.EventLogView> EventLogViewSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.EventLogView> objResult = 
                objCon.objTenderCareSystemContainer.EventLogViewSelect();
            return objResult.ToList<Entities.EventLogView>();
        }        

        /// <summary>
        /// Function to log entry for view operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>        
        public static void LogEntryForView(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString()), OperationEnum.View.ToString()
                , transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for create operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForCreate(TransactionTypeEnum transactionType, string transactionID, string data
            , string dataField1, string dataField2, string dataField3, string dataField4, string dataField5
            , string dataField6, string dataField7, string dataField8, string dataField9, string dataField10
            , string dataField11, string dataField12, string dataField13, string dataField14, string dataField15
            , string dataField16, string dataField17, string dataField18, string dataField19, string dataField20)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , OperationEnum.Create.ToString(), transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , dataField1, dataField2, dataField3, dataField4, dataField5
                , dataField6, dataField7, dataField8, dataField9, dataField10
                , dataField11, dataField12, dataField13, dataField14, dataField15
                , dataField16, dataField17, dataField18, dataField19, dataField20
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for edit operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForEdit(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , OperationEnum.Edit.ToString(), transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for delete operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForDelete(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , OperationEnum.Delete.ToString(), transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for edit access operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForEditAccess(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , OperationEnum.EditAccessPrivileges.ToString(), transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for update operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForUpdate(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString()), "Edit", transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for print operation.
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        public static void LogEntryForPrint(TransactionTypeEnum transactionType, string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , OperationEnum.Print.ToString(), transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for create operation.
        /// Created By  : Suvarna S.    Date : 16-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>        
        public static void LogEntryForUserLogin(TransactionTypeEnum transactionType, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                "Login", "", null
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , null, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for create operation.
        /// Created By : Suvarna S. Date : 16-Mar-2011
        /// Modified By:            Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>       
        public static void LogEntryForUserLogout(TransactionTypeEnum transactionType, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.EventLogInsert(
                "Logout", "", null
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                ,Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd H:mm")), TenderCareSystem.Forms.TenderCareInformationSystemForm.LoggedInTime
                , Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd H:mm")), data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for login fail.
        /// Created By  : Suvarna S.    Date : 14-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>
        /// <param name="username">To insert into database</param>
        /// <param name="password">To insert into database</param>
        /// <param name="data">To insert into database</param>
        public static void LogEntryForLoginFail(TransactionTypeEnum transactionType
            , string transactionID, string username, string password, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , username + "," + password, transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, DateTime.Now
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function to log entry for login fail.
        /// Created By  : Suvarna S.    Date : 29-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="transactionType">To insert into database</param>
        /// <param name="transactionID">To insert into database</param>        
        /// <param name="data">To insert into database</param>
        public static void LogEntryForISCartOverride(TransactionTypeEnum transactionType
            , string transactionID, string data)
        {
            Entities.ErrorLog errorLog = new Entities.ErrorLog();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<EventLogInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EventLogInsert(
                Classes.Common.SplitString(transactionType.ToString())
                , "Override Cart Location", transactionID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, DateTime.Now
                , DateTime.Now, data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
            );

            errorLog.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function inserts record in event log
        /// Created By  : Suvarna S.    Date : 10-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        public static void EventLogInsert(Entities.EventLog objEventLog)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.EventLogInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EventLogInsert(objEventLog.TransactionType
                , objEventLog.OperationType, objEventLog.TransactionID, objEventLog.UserID
                , objEventLog.Date, objEventLog.LoggedIn, objEventLog.LoggedOut
                , objEventLog.Data
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        }

        #endregion Functions
    }
}