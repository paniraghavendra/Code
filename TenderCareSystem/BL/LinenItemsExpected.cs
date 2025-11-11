using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class LinenItemsExpected
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>        
        public static List<Entities.LinenItemsExpected> LinenItemsExpectedSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemsExpected> objResult = 
                objCon.objTenderCareSystemContainer.LinenItemsExpectedSelect();
            return objResult.ToList<Entities.LinenItemsExpected>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 29-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : For renaming the object
        /// </summary>
        /// <param name="custID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>       
        public static List<Entities.LinenItemsExpectedWithName> LinenItemsExpectedSelectForCustomer(
            int custID, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemsExpectedWithName> objResult =
                objCon.objTenderCareSystemContainer.LinenItemsExpectedSelectForCustomer(custID, divisionID);
            return objResult.ToList<Entities.LinenItemsExpectedWithName>();
        }




        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 31-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="custID">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.LinenItemsExpected> LinenItemsExpectedSelectSingle(int custID
            , int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemsExpected> objResult =
                objCon.objTenderCareSystemContainer.LinenItemsExpectedSelectSingle(custID, linenItemID);
            return objResult.ToList<Entities.LinenItemsExpected>();
        }

        /// <summary>
        /// Function gets billing method for provided customer and linen item
        /// Created By  : Suvarna S.    Date : 31-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="custID">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>int</returns> 
        public static int GetBillingMethod(int custID, int linenItemID)
        {
            List<Entities.LinenItemsExpected> objLinenItemsExpected = 
                new List<Entities.LinenItemsExpected>();
            objLinenItemsExpected = LinenItemsExpectedSelectSingle(custID, linenItemID);

            int billingMethod = 0;

            if ((objLinenItemsExpected != null) && (objLinenItemsExpected.Count > 0))
            {            
                billingMethod = objLinenItemsExpected[0].BillingMethod;
            }

            return billingMethod;
        }

        /// <summary>
        /// Function gets avg cl pc wt for provided customer and linen item
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="custID">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>decimal</returns>
        public static decimal GetAvgClPCWeight(int custID, int linenItemID)
        {
            List<Entities.LinenItemsExpected> objLinenItemsExpected = 
                new List<Entities.LinenItemsExpected>();
            objLinenItemsExpected = LinenItemsExpectedSelectSingle(custID, linenItemID);

            decimal weight = 0;

            if ((objLinenItemsExpected != null) && (objLinenItemsExpected.Count > 0))
            {
                weight = objLinenItemsExpected[0].AvgCleanPcWeight;
            }

            return weight;
        }

        /// <summary>
        /// Function gets per lb process charge for provided customer and linen item
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="custID">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>decimal</returns>
        public static decimal GetPerLBProcessCharge(int custID, int linenItemID)
        {
            List<Entities.LinenItemsExpected> objLinenItemsExpected = 
                new List<Entities.LinenItemsExpected>();
            objLinenItemsExpected = LinenItemsExpectedSelectSingle(custID, linenItemID);

            decimal processCharge = 0;

            if ((objLinenItemsExpected != null) && (objLinenItemsExpected.Count > 0))
            {
                processCharge = objLinenItemsExpected[0].CostPerPoundInDollar;
            }

            return processCharge;
        }

        /// <summary>
        /// Function gets Linen Items Expected data from EDM for provided customer id 
        /// Created By  : Suvarna S.    Date : 12-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>        
        public static List<Entities.vwLinenItemsExpected> 
            LinenItemsExpectedSelectForSingleCustomer(int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwLinenItemsExpected> objResult =
                objCon.objTenderCareSystemContainer.vwLinenItemsExpectedSelectForSingleCustomer(
                customerID);
            return objResult.ToList<Entities.vwLinenItemsExpected>();
        }

        /// <summary>
        /// Function gets data form EDM for single linen item expected
        /// Created By  : Suvarna S.    Date : 27-12-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.LinenItemsExpected> LinenItemsExpectedSelectSingleID(int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemsExpected> objResult =
                objCon.objTenderCareSystemContainer.LinenItemsExpectedSelectSingleID(linenItemID);
            return objResult.ToList<Entities.LinenItemsExpected>();
        }

        #endregion Functions
    }
}