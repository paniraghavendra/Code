using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class CustomerInvoiceInformation
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>     
        public static List<Entities.CustomerInvoiceInformation> CustomerInvoiceInformationSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CustomerInvoiceInformation> objResult = 
                objCon.objTenderCareSystemContainer.CustomerInvoiceInformationSelect();
            return objResult.ToList<Entities.CustomerInvoiceInformation>();
        }

        #endregion Functions
    }
}