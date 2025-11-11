using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using Entities;

namespace TenderCareSystem.BL
{
    public static class Password
    {
        #region Functions
        
        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>  
        /// </summary>        
        public static List<Entities.Password> PasswordSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.Password> objResult = 
                objCon.objTenderCareSystemContainer.PasswordSelect();
            return objResult.ToList<Entities.Password>();
        }

        #endregion Functions
    }
}