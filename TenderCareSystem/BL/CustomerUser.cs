using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class CustomerUser
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>        
        public static List<Entities.CustomerUser> CustomerUserSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerUser> objResult = 
                objCon.objTenderCareSystemContainer.CustomerUserSelect();

            return objResult.ToList<Entities.CustomerUser>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 22-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>        
        /// <param name="customerUserID">For filter</param>
        /// <param name="flag">For filter</param>
        public static void CustomerUserUpdateLockedFlag(int customerUserID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerUserUpdateLockedFlag(
                customerUserID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 27-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>    
        public static List<Entities.CustomerUser> CustomerUserSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerUser> objResult =
                objCon.objTenderCareSystemContainer.CustomerUserSelectSingleID(id);

            return objResult.ToList<Entities.CustomerUser>();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void CustomerUserUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerUserUnlockAllTransactions();
        }

        #endregion Functions
    }
}