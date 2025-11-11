using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.Data;

namespace TenderCareSystem.BL
{
    public static class SingleReports
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM 
        /// to generate Instances Of Items Billed By Quantity Report
        /// Created By  : Suvarna S.    Date : 01-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwInstancesOfItemsBilledByQuantityReport> 
            InstancesOfItemsBilledByQuantityReportSelect(DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwInstancesOfItemsBilledByQuantityReport> objResult =
                objCon.objTenderCareSystemContainer.vwInstancesOfItemsBilledByQuantityReportSelect(
                fromDate, toDate);

            return objResult.ToList<Entities.vwInstancesOfItemsBilledByQuantityReport>();
        }

        /// <summary>
        /// Function gets data form EDM 
        /// to generate Instances Of Items Billed By Quantity Report
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwCartDMReference>
            CartDMReferencesSelect(DateTime fromDate, DateTime toDate, int cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCartDMReference> objResult =
                objCon.objTenderCareSystemContainer.vwCartDMReferencesSelect(
                fromDate, toDate, cartID);

            return objResult.ToList<Entities.vwCartDMReference>();
        }

        #endregion Functions

        #region Saving and deleting temp data for production level graph report

        /// <summary>
        /// Function Inserts record in production level graph temp table.
        /// Created By  : Suvarna S.    Date : 23-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objProdLevel">To insert into database</param>
        public static void ProductionLevelGraphTempInsert
            (Entities.ProductionLevelGraphTemp objProdLevel)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTempInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempInsert(
                  objProdLevel.Week, objProdLevel.WeekNumber, objProdLevel.Day
                , objProdLevel.NetWeight, objProdLevel.DateTimeProcessed
                , objProdLevel.DateTimeProcessedForDB
                , objProdLevel.CustomerID, objProdLevel.CustomerDivisionID
                , objProdLevel.DayNumber, objProdLevel.Department);
        }

        /// <summary>
        /// Function deletes record from production level graph temp table.
        /// Created By  : Suvarna S.    Date : 23-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        public static void ProductionLevelGraphTempDelete()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTempDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempDelete();
        }

         //Create by Yogesh Gugale 19 Sept 2019
        public static List<Entities.vwManifestedForVarianceReportSelect_new_SelectKey_Result>
            vwManifestedForVarianceReportSelect_new_SelectKey_Result(DateTime fromDate, DateTime toDate, int customerID, int divisionID, string linenItemCategoryID, int linenItemID, int linenItemStatus)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwManifestedForVarianceReportSelect_new_SelectKey_Result> objResult =
                objCon.objTenderCareSystemContainer.vwManifestedForVarianceReportSelect_new_SelectKey(
                fromDate, toDate, customerID, divisionID, linenItemCategoryID, linenItemID, linenItemStatus);
            return objResult.ToList<Entities.vwManifestedForVarianceReportSelect_new_SelectKey_Result>();
        }

        /// <summary>
        /// Function gets data from EDM for production level graph temp table
        /// Created By  : Suvarna S.    Date : 23-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>List entity</returns>
        public static List<Entities.ProductionLevelGraphTemp> ProductionLevelGraphTempSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTemp> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempSelect();

            return objResult.ToList<Entities.ProductionLevelGraphTemp>();
        }

        /// <summary>
        /// Function gets data from EDM for production level graph temp table
        /// Created By  : Suvarna S.    Date : 23-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>List entity</returns>
        public static List<Entities.ProductionLevelGraphTemp> ProductionLevelGraphTempDateRangeSelect(
            DateTime fromDate, DateTime ToDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTemp> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempDateRangeSelect(
                fromDate, ToDate);

            return objResult.ToList<Entities.ProductionLevelGraphTemp>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer 
        /// to generate variance report
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwManifestedForPercentileReport>
            vwManifestedForVarianceReportSelect(DateTime fromDate, DateTime toDate, int customerID, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestedForPercentileReport> objResult =
                objCon.objTenderCareSystemContainer.vwManifestedForVarianceReportSelect(
                fromDate, toDate, customerID, divisionID);

            return objResult.ToList<Entities.vwManifestedForPercentileReport>();
        }



        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer 
        /// to generate variance report
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwManifestedForPercentileReport_new>
            vwManifestedForVarianceReportSelect_new(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID,  int linenItemStatus)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestedForPercentileReport_new> objResult =
                objCon.objTenderCareSystemContainer.vwManifestedForVarianceReportSelect_new(
                fromDate, toDate, customerID, divisionID, linenItemCategoryID,linenItemID, linenItemStatus);

            return objResult.ToList<Entities.vwManifestedForPercentileReport_new>();
        }

      

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer 
        /// to generate variance report
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwNewLinenReport>
            vwNewLinenReportSelect(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemStatus)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwNewLinenReport> objResult =
                objCon.objTenderCareSystemContainer.vwNewLinenReportSelect(
                fromDate, toDate, customerID, divisionID, linenItemCategoryID, linenItemStatus);

            return objResult.ToList<Entities.vwNewLinenReport>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer 
        /// to generate variance report
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwDiscardsReport>
            vwDiscardsReportSelect(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemStatus)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwDiscardsReport> objResult =
                objCon.objTenderCareSystemContainer.vwDiscardsReportSelect(
                fromDate, toDate, customerID, divisionID, linenItemCategoryID, linenItemStatus);

            return objResult.ToList<Entities.vwDiscardsReport>();
        }

        /// <summary>
        /// Function gets data from EDM for production level graph temp table
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>List entity</returns>
        public static List<Entities.ProductionLevelGraphTemp> 
            ProductionLevelGraphTempDateRangeCustomerSelect(
            DateTime fromDate, DateTime ToDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTemp> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempDateRangeCustomerSelect(
                fromDate, ToDate, customerID);

            return objResult.ToList<Entities.ProductionLevelGraphTemp>();
        }

        /// <summary>
        /// Function gets data from EDM for production level graph temp table
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>List entity</returns>
        public static List<Entities.ProductionLevelGraphTemp> 
            ProductionLevelGraphTempDateRangeCustomerDivisionSelect(
            DateTime fromDate, DateTime ToDate, int customerID, int customerDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ProductionLevelGraphTemp> objResult =
                objCon.objTenderCareSystemContainer.ProductionLevelGraphTempDateRangeCustomerDivisionSelect(
                fromDate, ToDate, customerID, customerDivisionID);

            return objResult.ToList<Entities.ProductionLevelGraphTemp>();
        }



        

        #endregion Saving and deleting temp data for production level graph report
    }
}