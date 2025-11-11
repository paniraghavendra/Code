using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class ProcessedAvgRepresentationData
    {
        #region Functions

        /// <summary>
        /// Function Inserts record in ProcessedAvgRepresentationData table
        /// Created By  :               Date : 02-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="objProcessedAvgRepresentationData">To insert into database</param>
        /// <returns>Last inserted ProcessedAvgRepresentationData ID</returns>
        public static int ProcessedAvgRepresentationDataInsert(
            Entities.ProcessedAvgRepresentationData objProcessedAvgRepresentationData)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProcessedAvgRepresentationDataInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.ProcessedAvgRepresentationDataInsert(
                  objProcessedAvgRepresentationData.ManifestNumber
                , objProcessedAvgRepresentationData.DeliveryDateTime
                , objProcessedAvgRepresentationData.CartID
                , objProcessedAvgRepresentationData.NetWeight
                , objProcessedAvgRepresentationData.Quantity
                , objProcessedAvgRepresentationData.PercentWtThisDM
                , objProcessedAvgRepresentationData.AvgPercentWt
                , objProcessedAvgRepresentationData.PercentVariance
                , objProcessedAvgRepresentationData.DNTotalNetWt
                , objProcessedAvgRepresentationData.DelDate
                , objProcessedAvgRepresentationData.FromDate
                , objProcessedAvgRepresentationData.ToDate
                , objProcessedAvgRepresentationData.CustomerID
                , objProcessedAvgRepresentationData.CustomerDivisionID
                , objProcessedAvgRepresentationData.LinenItemCategoryID
                ,objProcessedAvgRepresentationData.UserID);

            objProcessedAvgRepresentationData.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objProcessedAvgRepresentationData.ID);
        }

        /// <summary>
        /// Function updates record in ProcessedAvgRepresentationData table
        /// Created By  : Suvarna S.    Date : 02-March-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objProcessedAvgRepresentationData">To update into database</param>
        public static void ProcessedAvgRepresentationDataUpdate(
            Entities.ProcessedAvgRepresentationData objProcessedAvgRepresentationData)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProcessedAvgRepresentationDataUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.ProcessedAvgRepresentationDataUpdate(
                  objProcessedAvgRepresentationData.ID
                , objProcessedAvgRepresentationData.ManifestNumber
                , objProcessedAvgRepresentationData.DeliveryDateTime
                , objProcessedAvgRepresentationData.CartID
                , objProcessedAvgRepresentationData.NetWeight
                , objProcessedAvgRepresentationData.Quantity
                , objProcessedAvgRepresentationData.PercentWtThisDM
                , objProcessedAvgRepresentationData.AvgPercentWt
                , objProcessedAvgRepresentationData.PercentVariance
                , objProcessedAvgRepresentationData.DNTotalNetWt
                , objProcessedAvgRepresentationData.DelDate
                , objProcessedAvgRepresentationData.FromDate
                , objProcessedAvgRepresentationData.ToDate
                , objProcessedAvgRepresentationData.CustomerID
                , objProcessedAvgRepresentationData.CustomerDivisionID
                , objProcessedAvgRepresentationData.LinenItemCategoryID
                ,objProcessedAvgRepresentationData.UserID);
        }

        /// <summary>
        /// Function gets data form EDM for ProcessedAvgRepresentationData for single item
        /// Created By  : Suvarna S.    Date : 02-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="linenItemID"> For filtering single record from database</param>
        /// <returns>List entity</returns>         
        public static List<Entities.ProcessedAvgRepresentationData>
            ProcessedAvgRepresentationDataSelect(int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProcessedAvgRepresentationData> objResult =
                objCon.objTenderCareSystemContainer.ProcessedAvgRepresentationDataSelect(
                linenItemID);

            return objResult.ToList<Entities.ProcessedAvgRepresentationData>();
        }

        /// <summary>
        /// Function will return percent variance value for provided item code
        /// Created By  : Suvarna S.    Date : 05-March-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="itemCode">For filter</param>            
        /// <returns>decimal</returns>
        public static decimal GetLinenItemPercentVarianceValue(int itemCode)
        {
            List<Entities.ProcessedAvgRepresentationData> objLinenItem =
                new List<Entities.ProcessedAvgRepresentationData>();
            objLinenItem = ProcessedAvgRepresentationDataSelect(itemCode);

            decimal percentVariance = 0;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.ProcessedAvgRepresentationData objLinenItemSingle = 
                    objLinenItem.Find(
                        delegate(Entities.ProcessedAvgRepresentationData item)
                        {
                            return item.CartID == itemCode;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    percentVariance = objLinenItemSingle.AvgPercentWt;
                }
            }

            return percentVariance;
        }

        /// <summary>
        /// Function gets data from EDM for ProcessedAvgRepresentationData for provided cust and div
        /// Created By  : Suvarna S.    Date : 20-November-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>      
        /// <param name="customerID"> For filtering record from database</param>
        /// <param name="divisionID"> For filtering record from database</param>
        /// <returns>List entity</returns>         
        public static List<Entities.ProcessedAvgRepresentationData>
            ProcessedAvgRepresentationDataSelectTopOneDesc(int customerID, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProcessedAvgRepresentationData> objResult =
                objCon.objTenderCareSystemContainer.ProcessedAvgRepresentationDataSelectTopOneDesc(
                customerID, divisionID);

            return objResult.ToList<Entities.ProcessedAvgRepresentationData>();
        }

        

        #endregion Functions
    }
}