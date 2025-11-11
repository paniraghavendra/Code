using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class UtilityItemDailyReading
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>  
        public static List<Entities.UtilityItemDailyReading> UtilityItemDailyReadingSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UtilityItemDailyReading> objResult = 
                objCon.objTenderCareSystemContainer.UtilityItemDailyReadingSelect();

            return objResult.ToList<Entities.UtilityItemDailyReading>();
        }

        /// <summary>
        /// Function gets data form EDM for daily reading
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <param name="supplyOrUtility"> For filter</param>
        /// <returns>List entity</returns>  
        public static List<Entities.vwUtilityItemDailyReading> 
            vwUtilityItemDailyReadingSelect(int supplyOrUtility)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwUtilityItemDailyReading> objResult =
                objCon.objTenderCareSystemContainer.vwUtilityItemDailyReadingSelect
                (supplyOrUtility);

            return objResult.ToList<Entities.vwUtilityItemDailyReading>();
        }

        /// <summary>
        /// Function gets data from utility list object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="supplyOrUtility">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable UtilityItemDailyReadingSelect(int supplyOrUtility)
        {
            DataTable dtDailyReadings = new DataTable();

            List<Entities.vwUtilityItemDailyReading> objUtilityItemDailyReading =
                new List<Entities.vwUtilityItemDailyReading>();
            objUtilityItemDailyReading = vwUtilityItemDailyReadingSelect(supplyOrUtility);

            if (objUtilityItemDailyReading != null)
            {
                dtDailyReadings = Classes.Common.ListToDataTable(objUtilityItemDailyReading);
            }

            return dtDailyReadings;
        }

        /// <summary>
        /// Function gets data form EDM for daily reading for single utility item
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="supplyOrUtility">For filter</param>
        /// <param name="itemID">For filter</param>
        /// <returns>List entity</returns>  
        public static List<Entities.vwUtilityItemDailyReading>
            vwUtilityItemDailyReadingSelectSingle(int supplyOrUtility, int itemID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwUtilityItemDailyReading> objResult =
                objCon.objTenderCareSystemContainer.vwUtilityItemDailyReadingSelectSingle
                (supplyOrUtility, itemID);

            return objResult.ToList<Entities.vwUtilityItemDailyReading>();
        }

        /// <summary>
        /// Function gets data from utility list object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="supplyOrUtility">For filter</param>
        /// <param name="itemID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable UtilityItemDailyReadingSelectSingle(
            int supplyOrUtility, int itemID)
        {
            DataTable dtDailyReadings = new DataTable();

            List<Entities.vwUtilityItemDailyReading> objUtilityItemDailyReading =
                new List<Entities.vwUtilityItemDailyReading>();
            objUtilityItemDailyReading = vwUtilityItemDailyReadingSelectSingle(
                supplyOrUtility, itemID);

            if (objUtilityItemDailyReading != null)
            {
                dtDailyReadings = Classes.Common.ListToDataTable(objUtilityItemDailyReading);
            }

            return dtDailyReadings;
        }

        /// <summary>
        /// Function gets data form EDM for daily reading
        /// Created By  : Suvarna S.    Date : 10-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>  
        public static List<Entities.vwUtilityItemDailyReading>
            vwUtilityItemDailyReadingSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwUtilityItemDailyReading> objResult =
                objCon.objTenderCareSystemContainer.vwUtilityItemDailyReadingSelectSingleID
                (id);

            return objResult.ToList<Entities.vwUtilityItemDailyReading>();
        }

        /// <summary>
        /// Function gets data from utility list object and adds it into datatable
        /// Created By  : Suvarna S.    Date : 10-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="id">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable UtilityItemDailyReadingSelectSingleID(int id)
        {
            DataTable dtDailyReadings = new DataTable();

            List<Entities.vwUtilityItemDailyReading> objUtilityItemDailyReading =
                new List<Entities.vwUtilityItemDailyReading>();
            objUtilityItemDailyReading = vwUtilityItemDailyReadingSelectSingleID(id);

            if (objUtilityItemDailyReading != null)
            {
                dtDailyReadings = Classes.Common.ListToDataTable(objUtilityItemDailyReading);
            }

            return dtDailyReadings;
        }
        
        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 12-Jan-2012
        /// Modified By :               Date :  
        /// Mod Reason  :   
        /// </summary>        
        /// <param name="utilityID">For filter</param>
        /// <returns>List entity</returns>  
        public static List<Entities.UtilityItemDailyReading>
            UtilityItemDailyReadingSelectTopOneForRecentDate(int utilityID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UtilityItemDailyReading> objResult =
                objCon.objTenderCareSystemContainer.
                UtilityItemDailyReadingSelectTopOneForRecentDate(utilityID);

            return objResult.ToList<Entities.UtilityItemDailyReading>();
        }

        #endregion Functions
    }
}