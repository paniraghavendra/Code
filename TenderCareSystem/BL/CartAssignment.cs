using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class CartAssignment
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>      
        /// <returns>List entity</returns>
        public static List<Entities.CartAssignment> CartAssignmentSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CartAssignment> objResult = 
                objCon.objTenderCareSystemContainer.CartAssignmentSelect();
            return objResult.ToList<Entities.CartAssignment>();
        }

        /// <summary>
        /// Function gets data form EDM for selected customer and cart,
        /// to check whether the cart exists in cart assignment
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary> 
        /// <param name="whereCondition">To get filtered data from database</param>
        /// <returns>List entity</returns>        
        private static List<Entities.CartAssignment> IsCartAssigned(string whereCondition)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CartAssignment> objResult = 
                objCon.objTenderCareSystemContainer.CheckCartIsAssigned(whereCondition);
            return objResult.ToList<Entities.CartAssignment>();
        }

        /// <summary>
        /// Function gets data form EDM for selected customer and cart,
        /// to check whether the cart exists in cart assignment
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="whereCondition"> To get filtered data from database</param>
        /// <returns>bool</returns>
        public static bool CheckCartIsAssigned(string whereCondition)
        {
            List<Entities.CartAssignment> objCartAssignment = new List<Entities.CartAssignment>();
            objCartAssignment = IsCartAssigned(whereCondition);

            if ((objCartAssignment != null) && (objCartAssignment.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }            
        }

        #endregion Functions
    }
}