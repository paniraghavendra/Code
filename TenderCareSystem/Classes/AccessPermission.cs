using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Enums;
using System.Reflection;

namespace TenderCareSystem.Classes
{
    public class AccessPermission
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM.
        /// Function will return a list of access permission for user provided
        /// Created By  : Suvarna S.    Date : 03-Apr-2011
        /// Modified By :               Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary> 
        /// <param name="userID">for filter</param>
        /// <param name="permissionID">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.UserPermission> UserPermissionSelectForSingleUser(int userID, int permissionID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.UserPermission> objResult = 
                objCon.objTenderCareSystemContainer.UserPermissionSelectForSingleUser(userID, permissionID);
            return objResult.ToList<Entities.UserPermission>();
        }        
       
        /// <summary>
        /// Function is created to implement user permissions. Function will return a list of access permission for user provided
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>       
        /// <param name="userID">For which the permissions need to be obtained</param>
        /// <param name="permissionID">Parmission ID for selected form ie. For User - 1</param>
        /// <returns>DataTable</returns>
        public static DataTable UserPermissions(int userID, int permissionID)
        {           
            List<Entities.UserPermission> objUserPermission = new List<Entities.UserPermission>();
            objUserPermission = UserPermissionSelectForSingleUser(userID, permissionID);

            DataTable dtPermissions = Common.ListToDataTable(objUserPermission);
            return dtPermissions;
        }

        #endregion Functions
    }
}