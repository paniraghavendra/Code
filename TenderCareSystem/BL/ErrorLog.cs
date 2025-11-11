using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class ErrorLog
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 22-Aug-2011
        /// Modified By :               Date : 
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.ErrorLog> ErrorLogSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.ErrorLog> objResult = 
                objCon.objTenderCareSystemContainer.ErrorLogSelect();
            return objResult.ToList<Entities.ErrorLog>();
        }

        /// <summary>
        /// Function inserts record in error log
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        public static void ErrorLogInsert(Entities.ErrorLog objErrorLog)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.ErrorLogInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.ErrorLogInsert(objErrorLog.Date
                , objErrorLog.Message, objErrorLog.StackTrace, objErrorLog.InnerException
                , objErrorLog.MachineName, objErrorLog.MachineIPAddress
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.AppVersion);           
        }

        #endregion Functions
    }
}
