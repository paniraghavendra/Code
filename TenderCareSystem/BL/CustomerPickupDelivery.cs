using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class CustomerPickupDelivery
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>     
        public static List<Entities.CustomerPickupDelivery> CustomerPickupDeliverySelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerPickupDelivery> objResult = 
                objCon.objTenderCareSystemContainer.CustomerPickupDeliverySelect();

            return objResult.ToList<Entities.CustomerPickupDelivery>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 23-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>     
        public static List<Entities.CustomerPickupDelivery> 
            CustomerPickupDeliverySelectSingle(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerPickupDelivery> objResult =
                objCon.objTenderCareSystemContainer.CustomerPickupDeliverySelectForSingleCustomer(
                customerID);

            return objResult.ToList<Entities.CustomerPickupDelivery>();
        }

        /// <summary>
        /// Function gets customer pickup and delivery details 
        /// from CustomerPickupDeliverySelectSingle
        /// Created By  : Suvarna S.    Date : 23-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable CustomerPickupDeliverySelectForSingleCustomer(
            int customerID)
        {
            DataTable dtCustomerPickupDelivery = new DataTable();

            List<Entities.CustomerPickupDelivery> objCustomerPickupDelivery =
                new List<Entities.CustomerPickupDelivery>();
            objCustomerPickupDelivery = CustomerPickupDeliverySelectSingle(customerID);

            if (objCustomerPickupDelivery != null)
            {
                dtCustomerPickupDelivery = Classes.Common.ListToDataTable(
                    objCustomerPickupDelivery);
            }

            return dtCustomerPickupDelivery;
        }

        #endregion Functions
    }
}