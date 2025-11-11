using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class OutgoingClean
    {
        #region Functions

        /// <summary>
        /// Function Inserts recored in Outgoing Clean table
        /// Created By  : Suvarna S.    Date : 31-Mar-2011
        /// Modified By : Ravi K        Date : 02nd Sep 2013
        /// Mod Reason  : Added IsProcessed Flag to make the 
        ///               the Cart Background Green to indicate 
        ///               the cart as ready for Manifesting.
        /// </summary>   
        /// <param name="objOutgoingClean">To insert into database</param>
        /// <param name="customerID">To insert into database</param>
        /// <param name="custDivisionID">To insert into database</param>
        /// <returns>Last inserted Outgoing Clean ID</returns>  
        /// </summary>
        public int OutgoingCleanInsert(Entities.OutgoingClean objOutgoingClean, int customerID
            , int custDivisionID)
        {
            ConnectionString objCon = new ConnectionString();    
        
            ObjectResult<OutgoingCleanInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.OutgoingCleanInsert(
                  objOutgoingClean.OutgoingCleanNumber
                , objOutgoingClean.LinenTypeID
                , customerID, custDivisionID, objOutgoingClean.HumanReadableCartID
                , objOutgoingClean.MachineReadableCartID
                , objOutgoingClean.CartsCompleted, objOutgoingClean.GrossWeight
                , objOutgoingClean.TareWeight, objOutgoingClean.NetWeight
                , false, TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now, objOutgoingClean.CartColor
                , objOutgoingClean.IsCartManualyEntered
                , objOutgoingClean.CCTNumber,objOutgoingClean.IsProcessed,objOutgoingClean.PlantId);

            objOutgoingClean.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CleanShipping, VC.ToString(objOutgoingClean.ID), ""
                , "Cart ID - " + objOutgoingClean.HumanReadableCartID
                , ", Outgoing Clean Number - " + objOutgoingClean.OutgoingCleanNumber
                , ", Customer - " + customerID, "Division - " + custDivisionID
                , ", Gross - " + objOutgoingClean.GrossWeight
                , ", Tare - " + objOutgoingClean.TareWeight
                , ", Net - " + objOutgoingClean.NetWeight
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objOutgoingClean.ID);           
        }

        /// <summary>
        /// Function Inserts recored in Customer table
        /// Created By  : Suvarna S.    Date : 31-Mar-2011
        /// Modified By : Ravi K        Date : 02nd Jan 2014
        /// Mod Reason  : Added Physical Countentry Mode parameter to identify the 
        ///               location from where the Physical count is acquired either 
        ///               from Cart Packer or WearOut\Abused buttons in Item Selection Form
        /// </summary>   
        /// <param name="objOutgoingCleanLinenItem">To insert into database</param>
        /// <param name="outgoingCleanID">To insert into database</param>
        /// <returns>Last inserted ID</returns>  
        /// </summary>
        public int OutgoingCleanLinenItemsInsert(
            Entities.OutgoingCleanLinenItem objOutgoingCleanLinenItem, string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<OutgoingCleanLinenItemsInsert_Result> objResult 
                = objCon.objTenderCareSystemContainer.OutgoingCleanLinenItemsInsert(
                  outgoingCleanNumber, objOutgoingCleanLinenItem.HumanReadableCartID
                  , objOutgoingCleanLinenItem.MachineReadableCartID
                  , objOutgoingCleanLinenItem.LinenItemID, objOutgoingCleanLinenItem.Quanity
                  , objOutgoingCleanLinenItem.NetWeight, objOutgoingCleanLinenItem.SubtotalID
                  , objOutgoingCleanLinenItem.SubtotalAmount, objOutgoingCleanLinenItem.IsSingleItem
                  , objOutgoingCleanLinenItem.DatetimeProcessed, objOutgoingCleanLinenItem.Date
                  , objOutgoingCleanLinenItem.Hrs, objOutgoingCleanLinenItem.Mins
                  , objOutgoingCleanLinenItem.AmPm
                  , objOutgoingCleanLinenItem.IsCartManualyEntered,objOutgoingCleanLinenItem.IsTinyWt,
                  objOutgoingCleanLinenItem.PhysicalCount,objOutgoingCleanLinenItem.PhysicalCountEntryMode);

            objOutgoingCleanLinenItem.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
           
            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CleanShippingItem
                , VC.ToString(objOutgoingCleanLinenItem.ID), ""
                , "Cart ID - " + objOutgoingCleanLinenItem.HumanReadableCartID
                , ", Outgoing Clean Number - " + objOutgoingCleanLinenItem.OutgoingCleanNumber
                , ", Linen Item - " + objOutgoingCleanLinenItem.LinenItemID
                , "Quantity - " + objOutgoingCleanLinenItem.Quanity
                , ", Net - " + objOutgoingCleanLinenItem.NetWeight
                , ", Single Item - " + objOutgoingCleanLinenItem.IsSingleItem
                , string.Empty                
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty);


            return VC.ToInt32(objOutgoingCleanLinenItem.ID);
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <param name="custDivID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingClean> OutgoingCleanSelect(int custID
            , int cartID, int custDivID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult = 
                objCon.objTenderCareSystemContainer.OutgoingCleanSelect(
                custID, cartID, custDivID);

            return objResult.ToList<Entities.OutgoingClean>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer 
        /// and cart id for manifested carts
        /// Created By  : Suvarna S.    Date : 05-July-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>       
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingClean> OutgoingCleanSelectForManifested(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectForManifested(
                outgoingCleanNumber);

            return objResult.ToList<Entities.OutgoingClean>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>       
        /// <returns>List entity</returns>        
        public static List<Entities.OutgoingCleanView> OutgoingCleanSelectAllForCustomer(
            int custID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanView> objResult 
                = objCon.objTenderCareSystemContainer.OutgoingCleanSelectAllForCustomer(
                custID);

            return objResult.ToList<Entities.OutgoingCleanView>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean linen item with name 
        /// for provided outgoing clean id
        /// Created By  : Suvarna S.    Date : 13-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingID">For filter</param>        
        /// <returns>List entity</returns>
        public static List<Entities.OutgoingCleanLinenItemsWithName> 
            OutgoingCleanLinenItemsWithNameSelect(string outgoingID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanLinenItemsWithName> objResult 
                = objCon.objTenderCareSystemContainer.OutgoingCleanLinenItemsWithNameSelect(
                outgoingID);

            return objResult.ToList<Entities.OutgoingCleanLinenItemsWithName>();
        }

        /// <summary>
        /// Function deletes record from outgoing clean for provided customer, 
        /// division and cart
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="custID">For filter in stored procedure</param>
        /// <param name="custDivID">For filter in stored procedure</param>
        /// <param name="cartID">For filter in stored procedure</param>
        /// <returns>Outgoing clean id</returns>
        public static int OutgoingCleanDelete(string outgoingCleanNumber)
        {
            int outgoingCleanID = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanDelete(
               outgoingCleanNumber);
            outgoingCleanID = VC.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.CleanShipping, VC.ToString(outgoingCleanID), "");

            return outgoingCleanID;
        }

        /// <summary>
        /// Function deletes record from outgoing clean linen item
        /// for provided outgoing clean id
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="outgoingCleanID">For filter in stored procedure</param>
        /// <returns>Outgoing clean linen item id</returns>
        public static int OutgoingCleanLinenItemDelete(string outgoingCleanNumber)
        {
            int outgoingCleanLinenItemID = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanLinenItemsDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanLinenItemsDelete(
                outgoingCleanNumber);

            outgoingCleanLinenItemID = VC.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.CleanShippingItem
                , VC.ToString(outgoingCleanLinenItemID), "");

            return outgoingCleanLinenItemID;
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <param name="custDivID">For filter</param>
        /// <returns>List entity</returns>         
        public static string OutgoingCleanSelectID(int custID, int cartID, int custDivID)
        {
            string outgoingCleanNumber = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelect(custID
                , cartID, custDivID);

            List<Entities.OutgoingClean> objOC = objResult.ToList<Entities.OutgoingClean>();
            if ((objOC != null) && objOC.Count > 0)
            {
                outgoingCleanNumber = VC.ToString(objOC[0].OutgoingCleanNumber);
            }

            return outgoingCleanNumber;
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer for manifested
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>       
        /// <returns>List entity</returns>        
        public static List<Entities.OutgoingCleanManifestedView> OutgoingCleanSelectAllForCustomerManifested(
            int custID, string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanManifestedView> objResult
                = objCon.objTenderCareSystemContainer.
                OutgoingCleanManifestedViewSelect(custID, manifestNumber);

            return objResult.ToList<Entities.OutgoingCleanManifestedView>();
        }

        /// <summary>
        /// Updates delete flag for carts during soil in process
        /// Created By  : Suvarna S.    Date : 26-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param> 
        /// <param name="custDivID">For filter</param>   
        /// <param name="cartID">For filter</param>   
        /// <returns>List entity</returns>        
        public static List<Entities.OutgoingCleanUpdateDeleteFlag_Result> 
            OutgoingCleanUpdateDeleteFlag(
            int custID, int custDivID, int cartID, bool deleteFlag)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanUpdateDeleteFlag_Result> objResult
                = objCon.objTenderCareSystemContainer.OutgoingCleanUpdateDeleteFlag(
                custID, custDivID, cartID, deleteFlag);

            return objResult.ToList<Entities.OutgoingCleanUpdateDeleteFlag_Result>();
        }

        /// <summary>
        /// Function gets max manifest number from EDM
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max Incoming Soil number</returns>  
        /// </summary>
        public static string GetNextOutgoingCleanNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.GetMaxOutgoingCleanNumber_Result> objResult =
                objCon.objTenderCareSystemContainer.GetMaxOutgoingCleanNumber();

            int ocNumber = Convert.ToInt32(objResult.FirstOrDefault().MaxOutgoingCleanNumber);

            ocNumber = ocNumber + 1;

            string ocNumberNew = "OC - " + ocNumber.ToString();
            return ocNumberNew;
        }

        /// <summary>
        /// Function gets max manifest number from EDM
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max Incoming Soil number</returns>  
        /// </summary>
        public static int OutgoingCleanSelectTopOneCustomer()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectTopOne();

            int customerID = 0;

            List<Entities.OutgoingClean> objOC = objResult.ToList<Entities.OutgoingClean>();

            if ((objOC != null) && objOC.Count > 0)
            {
                customerID = VC.ToInt32(objOC[0].CustomerID);
            }

            return customerID;
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 09-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingCleanView> OutgoingCleanViewSelectForOutgoingCleanNumber(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanView> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanViewSelectForOutgoingCleanNumber(
                outgoingCleanNumber);

            return objResult.ToList<Entities.OutgoingCleanView>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 09-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItem> 
            OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItem> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                outgoingCleanNumber);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItem>();
        }
       
        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range to generate percentile report
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="fromDate">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsForPercentileReport> 
            vwOutgoingCleanLinenItemsForPercentileReportSelect(DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsForPercentileReport> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsForPercentileReportSelect();

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsForPercentileReport>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range to generate percentile report
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="fromDate">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwManifestedForPercentileReport>
            vwManifestedForPercentileReportSelect(DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 160;
            ObjectResult<Entities.vwManifestedForPercentileReport> objResult =
                objCon.objTenderCareSystemContainer.vwManifestedForPercentileReportSelect(fromDate, toDate);

            // Ensure objResult is not null
            return objResult != null ? objResult.ToList() : new List<Entities.vwManifestedForPercentileReport>();
        }



        /// <summary>
        /// Gets data from EDM for outgoing clean linen item for provided id
        /// for provided outgoing clean id
        /// Created By  : Suvarna S.    Date : 29-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="id">For filter</param>        
        /// <returns>List entity</returns>
        public static List<Entities.OutgoingCleanLinenItem> OutgoingCleanLinenItemsSelectLinenItem(
            int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanLinenItem> objResult
                = objCon.objTenderCareSystemContainer.OutgoingCleanLinenItemsSelectLinenItem(
                id);

            return objResult.ToList<Entities.OutgoingCleanLinenItem>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsProductionLevel>
            OutgoingCleanLinenItemsProductionLevelSelect(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsProductionLevel> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsProductionLevelSelect(
                outgoingCleanNumber);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsProductionLevel>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 17-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsForProductionLevel>
            OutgoingCleanLinenItemsForProductionLevel(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsForProductionLevel> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsForProductionLevelSelect(
                outgoingCleanNumber);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsForProductionLevel>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 19-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsForProductionLevelDateRange>
            OutgoingCleanLinenItemsForProductionLevelDateRangeSelect(
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsForProductionLevelDateRange> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsForProductionLevelDateRangeSelect(
                fromDate, toDate);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsForProductionLevelDateRange>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer id
        /// to generate production level graph
        /// Created By  : Suvarna S.    Date : 23-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="fromDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwManifestedForPercentileReport>
            vwManifestedForPercentileReportCustomerwiseSelect(
            DateTime fromDate, DateTime toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestedForPercentileReport> objResult =
                objCon.objTenderCareSystemContainer.
                vwManifestedForPercentileReportCustomerwiseSelect(
                fromDate, toDate, customerID);

            return objResult.ToList<Entities.vwManifestedForPercentileReport>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided 
        /// outgoing clean number and linen item
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsProductionLevel>
            vwOutgoingCleanLinenItemsSelectSingle(
            string outgoingCleanNumber, int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsProductionLevel> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsSelectSingle(
                outgoingCleanNumber, linenItemID);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsProductionLevel>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided date range and customer id
        /// to generate production level graph
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="fromDate">For filter</param>
        /// <param name="fromDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="customerDivisionID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwManifestedForPercentileReport>
            vwManifestedForPercentileReportCustomerDivisionwiseSelect(
            DateTime fromDate, DateTime toDate, int customerID, int customerDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestedForPercentileReport> objResult =
                objCon.objTenderCareSystemContainer.
                vwManifestedForPercentileReportCustomerDivisionwiseSelect(
                fromDate, toDate, customerID, customerDivisionID);

            return objResult.ToList<Entities.vwManifestedForPercentileReport>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoing clean number
        /// Created By  : Suvarna S.    Date : 02-March-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwOutgoingCleanLinenItemsProductionLevel>
            vwOutgoingCleanLinenItemsSelect(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanLinenItemsProductionLevel> objResult =
                objCon.objTenderCareSystemContainer.vwOutgoingCleanLinenItemsSelect(
                outgoingCleanNumber);

            return objResult.ToList<Entities.vwOutgoingCleanLinenItemsProductionLevel>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer 
        /// and cart id for manifested carts
        /// Created By  : Suvarna S.    Date : 26-March-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>       
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingClean> OutgoingCleanSelectForNoYetManifested(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectForNoYetManifested(
                outgoingCleanNumber);

            return objResult.ToList<Entities.OutgoingClean>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer for manifested
        /// Created By  : Suvarna S.    Date : 27-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>       
        /// <returns>List entity</returns>        
        public static List<Entities.vwOutgoingCleanManifested> vwOutgoingCleanManifestedSelect(
            int custID, string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingCleanManifested> objResult
                = objCon.objTenderCareSystemContainer.
                vwOutgoingCleanManifestedSelect(custID, manifestNumber);

            return objResult.ToList<Entities.vwOutgoingCleanManifested>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer
        /// Created By  : Suvarna S.    Date : 27-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>       
        /// <returns>List entity</returns>        
        public static List<Entities.vwOutgoingClean>
            vwOutgoingCleanSelectAllForCustomer(int custID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwOutgoingClean> objResult
                = objCon.objTenderCareSystemContainer.
                vwOutgoingCleanSelectForCustomer(custID);

            return objResult.ToList<Entities.vwOutgoingClean>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided outgoingClean number.
        /// Created By  : Suvarna S.    Date : 06-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>       
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingClean> OutgoingCleanSelectSingle(
            string outgoingCleanNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectSingle(
                outgoingCleanNumber);

            return objResult.ToList<Entities.OutgoingClean>();
        }

        /// <summary>
        /// Function gets max CCT number from EDM
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max CCT number</returns>  
        /// </summary>
        public static string GetNextCCTNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwMaxCCTNumber> objResult =
                objCon.objTenderCareSystemContainer.GetMaxCCTNumber();

            string cctNumber = Convert.ToString(objResult.FirstOrDefault().CCTNumber).PadLeft(6, '0');

            return Convert.ToString(cctNumber);
        }

        /// <summary>
        /// Updates IsProcessed flag for carts during OC
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param> 
        /// <param name="updateFlag">To update into database</param>
        /// <returns>List entity</returns>        
        public static List<Entities.OutgoingCleanUpdateIsProcessedFlag_Result>
            OutgoingCleanUpdateIsProcessedFlag(string outgoingCleanNumber, bool updateFlag)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanUpdateIsProcessedFlag_Result> objResult
                = objCon.objTenderCareSystemContainer.OutgoingCleanUpdateIsProcessedFlag(
                outgoingCleanNumber, updateFlag);

            return objResult.ToList<Entities.OutgoingCleanUpdateIsProcessedFlag_Result>();
        }

        /// <summary>
        /// Updates IsProcessed flag for carts during OC
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param> 
        /// <param name="updateFlag">To update into database</param>
        /// <returns>List entity</returns>        
        public static List<Entities.OutgoingCleanGrossAndNetWeightUpdate_Result>
            OutgoingCleanUpdateGrossAndNetWeight(string outgoingCleanNumber, 
            int grossWeight, int netWeight)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanGrossAndNetWeightUpdate_Result> objResult
                = objCon.objTenderCareSystemContainer.OutgoingCleanGrossAndNetWeightUpdate(
                outgoingCleanNumber, grossWeight, netWeight);

            return objResult.ToList<Entities.OutgoingCleanGrossAndNetWeightUpdate_Result>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 16-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="custID">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <param name="custDivID">For filter</param>
        /// <returns>List entity</returns>         
        public static string OutgoingCleanSelectDatetimeProcessed(int custID, int cartID, int custDivID)
        {
            string outgoingCleanNumber = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelect(custID
                , cartID, custDivID);

            List<Entities.OutgoingClean> objOC = objResult.ToList<Entities.OutgoingClean>();
            if ((objOC != null) && objOC.Count > 0)
            {
                outgoingCleanNumber = VC.ToString(objOC[0].DateTimeProcessed);
            }

            return outgoingCleanNumber;
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 30-Nov-2012
        /// Modified By : Ravi K        Date : 09th Dec 2012
        /// Mod Reason  : For adding the parameter for OutgoingCleanNumber
        /// </summary> 
        /// <param name="custID">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <param name="custDivID">For filter</param>
        /// <returns>List entity</returns>         
        public static string OutgoingCleanSelectForManifestedDatetimeProcessed(int custID, int cartID, int custDivID, string OutGoingCleanNumber)
        {
            string outgoingCleanNumber = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectForManifestedDatetimeProcessed(custID
                , cartID, custDivID, OutGoingCleanNumber);

            List<Entities.OutgoingClean> objOC = objResult.ToList<Entities.OutgoingClean>();
            if ((objOC != null) && objOC.Count > 0)
            {
                outgoingCleanNumber = VC.ToString(objOC[0].DateTimeProcessed);
            }

            return outgoingCleanNumber;
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for provided 
        /// outgoing clean number and linen item
        /// Created By  : Suvarna S.    Date : 16-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="outgoingCleanNumber">For filter</param>
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.vwAllCartsContainingACertainItem>
            vwAllCartsContainingACertainItemSelect(
            string outgoingCleanNumber, int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwAllCartsContainingACertainItem> objResult =
                objCon.objTenderCareSystemContainer.vwAllCartsContainingACertainItemSelect(
                outgoingCleanNumber, linenItemID);

            return objResult.ToList<Entities.vwAllCartsContainingACertainItem>();
        }

        /// <summary>
        /// Gets data from EDM for outgoing clean for top one
        /// Created By  : Suvarna S.    Date : 21-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <returns>List entity</returns>         
        public static List<Entities.OutgoingClean> OutgoingCleanSelectTopOne()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectTopOne();

            return objResult.ToList<Entities.OutgoingClean>();
        }

        #endregion Functions

        internal static List<Entities.OutgoingClean> OutgoingCleanSelectSingleCustomerCurrentDate(int custID, DateTime fromDate, DateTime ToDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingClean> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanSelectSingleCustomerCurrentDate(
                custID, fromDate, ToDate);

            return objResult.ToList<Entities.OutgoingClean>();
        }

        internal static DataTable OutgoingCleanSelectTopFive()
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectTopFive", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }
        internal static DataTable vwProductionStatisticsReportSelect(DateTime dateTime)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPSR", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = dateTime;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                
                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectNew(DateTime dateTime)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPSR_Testing", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = dateTime;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwManifestedForVarianceReportSelectProductionStatisticsReport2(DateTime fromDate,DateTime toDate)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelectProductionStatisticsReport2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelect2(DateTime dateTime)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPSR_Testing2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = dateTime;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPSR06092022", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromdDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnPByLIC(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID, int linenItemStatus)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_new", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemID", SqlDbType.VarChar).Value = linenItemID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnPByLICNew(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID, int linenItemStatus)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_new_13092023", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemID", SqlDbType.VarChar).Value = linenItemID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }


        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActual(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID, int linenItemStatus)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPS220092022", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemID", SqlDbType.VarChar).Value = linenItemID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActualWithPlantId(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID, int linenItemStatus,int plantId)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPS220092022_27092023", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemID", SqlDbType.VarChar).Value = linenItemID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;
                cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = plantId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(string fromDate, string toDate, int plantId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwRptIncomingSoilSelect_28072023", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = plantId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(string fromDate, string toDate)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwRptIncomingSoilSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static string OutgoingCleanSelectTopOneForSelectedCustomer(int custId)
        {
            DataTable dt = new DataTable();

            string LastCCTNumber = string.Empty;
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectTopOneForSelectedCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    LastCCTNumber = dt.Rows[0]["CCTNumber"].ToString();

                }
            }
            return LastCCTNumber;
        }

        //internal static DataTable vwProductionStatisticsReportSelect2(DateTime dateTime)
        //{
        //    DataTable dt = new DataTable();


        //    string InitialCatalog = "Initial Catalog=" + ConfigurationManager.AppSettings["InitialCatalog"];
        //    string DataSource = "Data Source=" + ConfigurationManager.AppSettings["DataSource"];
        //    string UserID = "User ID=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
        //    string Password = "Password=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));

        //    string ClientConnectionString = DataSource + ";" + InitialCatalog + ";" + UserID + ";" + Password;

        //    SqlConnection con = new SqlConnection(ClientConnectionString);
        //    using (SqlCommand cmd = new SqlCommand("vwManifestedForVarianceReportSelect_newPSR_Testing2", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = dateTime;

        //        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
        //        {
        //            sda.Fill(dt);
        //        }

        //        return dt;
        //    }
        //}

        internal static DataTable OutgoingCleanSelectLinenCategoryFromOutgoingCleanNumber(string OutgoingCleanNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectLinenCategoryFromOutgoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = OutgoingCleanNumber;               

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable OutgoingCleanPendingManifests(DateTime currentDateTime)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectAllForCustomerTesting09092022", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = 0;
                cmd.Parameters.Add("@CurrentDate", SqlDbType.VarChar).Value = currentDateTime;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static string GetPlantIdFromOutgoingClean(string outgoingCleanNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetPlantIdFromOutgoingClean", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["PlantId"].ToString()))
                {
                    return dt.Rows[0]["PlantId"].ToString();
                }
                else
                {
                    return "0";
                }
            }
        }

        internal static string GetPlantIdFromOutgoingCleanByManifestNumber(string manifestnumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetPlantIdFromOutgoingCleanByManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@manifestnumber", SqlDbType.VarChar).Value = manifestnumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (!string.IsNullOrEmpty(dt.Rows[0]["PlantId"].ToString()))
                {
                    return dt.Rows[0]["PlantId"].ToString();
                }
                else
                {
                    return "0";
                }
            }
        }

        internal static DataTable OutgoingCleanSelectAllForCustomerWithoutEntity(int customerId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectAllForCustomerWithoutEntity", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static void UpdateDiscardDescriptionInOutgoingCleanLinenItems(int id, string discardDescription)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateDiscardDescriptionInOutgoingCleanLinenItems", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@id", SqlDbType.VarChar).Value = id;
                    cmd.Parameters.Add("@description", SqlDbType.VarChar).Value = discardDescription;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static void UpdateHangerBarInOutgoingClean(int id, string hangerBarId, bool isHangerBarManuanlyEntered)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateHangerBarInOutgoingClean", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@id", SqlDbType.VarChar).Value = id;
                    cmd.Parameters.Add("@hangerBarId", SqlDbType.VarChar).Value = hangerBarId;
                    cmd.Parameters.Add("@isHangerBarManuanlyEntered", SqlDbType.VarChar).Value = isHangerBarManuanlyEntered;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        ///// <summary>
        
        ///// Created By  : Umesh W.      05/05/2023
        ///// Modified By :               Date :
        ///// Mod Reason  : 
        ///// </summary>         
        ///// <returns>max Incoming Soil number</returns>  
        ///// </summary>
        //public static string OutgoingCleanCheckOutgoingCleanNumber(int custId, int cartId, string )
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.OutgoingClean> objResult =
        //        objCon.objTenderCareSystemContainer.OutgoingCleanSelectTopOne();

        //    int customerID = 0;

        //    List<Entities.OutgoingClean> objOC = objResult.ToList<Entities.OutgoingClean>();

        //    if ((objOC != null) && objOC.Count > 0)
        //    {
        //        customerID = VC.ToInt32(objOC[0].CustomerID);
        //    }

        //    return customerID;
        //}


        static DateTime SetTime(DateTime originalDateTime, int hour, int minute, int second)
        {

            return new DateTime(originalDateTime.Year, originalDateTime.Month, originalDateTime.Day, hour, minute, second);
        }

         internal static DataTable GetProductionReportForLinenItemCategory(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemID, int linenItemStatus)
        {
            string spName = string.Empty;
            DataTable dt = new DataTable();

            fromDate = SetTime(fromDate, 5, 0, 0);
            toDate = SetTime(toDate, 5, 0, 0);

            if (toDate < new DateTime(2024, 1, 1))
            {
                spName = "spManifestedForProductionByLICReport2023";
            }
            else
            {
                spName = "spManifestedForProductionByLICReport";
            }

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand(spName, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemID", SqlDbType.VarChar).Value = linenItemID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static string GetDiscardItemDescription(string outgoingcleanItemId)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetDiscardItemDescription", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@id", SqlDbType.VarChar).Value = outgoingcleanItemId;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    return result = dt.Rows[0]["DiscardDescription"].ToString();
                }
                else
                {
                    return result;
                }


            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return result;
        }

        internal static DataTable getOutgoingCleanLinenItemsForSelectedOCN(string OCN)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("getOutgoingCleanLinenItemsForSelectedOCN", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = OCN;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static void UpdateTinyWtNetWt(string OCN)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateTinyWtNetWt", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = OCN;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
              
            }
        }

        internal static bool IsOutgoingCleanManifetsed(string OCN)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("IsOutgoingCleanManifetsed", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoinCleanNumber", SqlDbType.VarChar).Value = OCN;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }


        public static int OutgoingCleanSelectTopOneCustomerByPlant(int plantId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            int customerID = 0;

            using (SqlCommand cmd = new SqlCommand("OutgoingCleanSelectTopOneByPlant", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@plantId", SqlDbType.VarChar).Value = plantId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["CustomerID"].ToString()))
                    {
                        customerID = 0;
                    }
                    else
                    {
                        customerID = Convert.ToInt32(dt.Rows[0]["CustomerID"].ToString());

                    }
                }
                return customerID;
            }


        }

        internal static string GetTinyWeightOfSelectedOCN(string OCN)
        {
            DataTable dt = new DataTable();

            string tinyWt = "0";
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetTinyWeightOfSelectedOCN", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = OCN;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    if (String.IsNullOrEmpty(dt.Rows[0]["TinyWt"].ToString()))
                    {
                        tinyWt = "0";
                    }
                    else
                    {
                        tinyWt = dt.Rows[0]["TinyWt"].ToString();

                    }
                }
                return tinyWt;
            }
        }

        internal static void InsertOtherLinenItemHeader(string OtherItemLinenNumber, int typeId, DateTime SelectedDate, int CustomerId, int CostCenterId, string note)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertOtherLinenItemHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = SelectedDate.Date;
                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = CustomerId;
                cmd.Parameters.Add("@CostCenterId", SqlDbType.Int).Value = CostCenterId;
                cmd.Parameters.Add("@NoteField", SqlDbType.VarChar).Value = note;//@NoteField
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        internal static void InsertOtherLinenItemDetail(string OtherItemLinenNumber, int LinenItemId, int Quantity, decimal Netweight)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertOtherLinenItemDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@LinenItemId", SqlDbType.Int).Value = LinenItemId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@Weight", SqlDbType.Int).Value = Netweight;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        /// <summary>
        /// Function gets max Other Item Linen number from EDM
        /// Created By  : Umesh W.    Date : 23-Jan-2025
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max Other Item number</returns>  
        /// </summary>
        public static string GetMaxOtherItemLinenNumber()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

           
            using (SqlCommand cmd = new SqlCommand("GetMaxOtherItemLinenNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    int LastNumber = Convert.ToInt32(dt.Rows[0]["MaxOtherItemLinenNumber"]);
                    LastNumber = LastNumber + 1;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;

                }
                else
                {
                    int LastNumber = 0;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;
                }
            }


        }


        /// <summary>
        /// Function gets max Other Item Linen number from EDM
        /// Created By  : Umesh W.    Date : 21-Feb-2025
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max Other Item number</returns>  
        /// </summary>
        public static string GetMaxStainedAdjudicatorNumber()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());


            using (SqlCommand cmd = new SqlCommand("GetMaxStainedAdjudicatorNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    int LastNumber = Convert.ToInt32(dt.Rows[0]["MaxStainedAdjudicatorNumber"]);
                    LastNumber = LastNumber + 1;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;

                }
                else
                {
                    int LastNumber = 0;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;
                }
            }


        }

        public static string GetMaxAttemptReclaimNumber()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            

            using (SqlCommand cmd = new SqlCommand("GetMaxAttemptReclaimNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    int LastNumber = Convert.ToInt32(dt.Rows[0]["MaxAttemptReclaimNumber"]);
                    LastNumber = LastNumber + 1;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;

                }
                else
                {
                    int LastNumber = 0;

                    string ocNumberNew = "OCLI - " + LastNumber.ToString();
                    return ocNumberNew;
                }
            }


        }


        internal static void InsertStainedAdjudicatorDetail(string OtherItemLinenNumber, int LinenItemId, int Quantity, decimal weight)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertStainedAdjudicatorDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@LinenItemId", SqlDbType.Int).Value = LinenItemId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@Weight", SqlDbType.Int).Value = weight;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        internal static void InsertAttemptReclaimDetail(string OtherItemLinenNumber, int LinenItemId, int Quantity, decimal weight)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertAttemptReclaimDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@LinenItemId", SqlDbType.Int).Value = LinenItemId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@Weight", SqlDbType.Int).Value = weight;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }

        internal static void InsertStainedAdjudicatorHeader(string OtherItemLinenNumber, int typeId, DateTime SelectedDate, int CustomerId, int CostCenterId, string note)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertStainedAdjudicatorHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = SelectedDate.Date;
                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = CustomerId;
                cmd.Parameters.Add("@CostCenterId", SqlDbType.Int).Value = CostCenterId;
                cmd.Parameters.Add("@NoteField", SqlDbType.VarChar).Value = note;//@NoteField
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }

        internal static void InsertAttemptReclaimHeader(string OtherItemLinenNumber, int typeId, DateTime SelectedDate, int CustomerId, int CostCenterId, string note)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertAttemptReclaimHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OtherItemLinenNumber", SqlDbType.VarChar).Value = OtherItemLinenNumber;
                cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                cmd.Parameters.Add("@SelectedDate", SqlDbType.VarChar).Value = SelectedDate.Date;
                cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = CustomerId;
                cmd.Parameters.Add("@CostCenterId", SqlDbType.Int).Value = CostCenterId;
                cmd.Parameters.Add("@NoteField", SqlDbType.VarChar).Value = note;//@NoteField
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        public static DataTable GetvwManifestedForPercentileReportSelectWithoutEntity(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwManifestedForPercentileReportSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }


        public static DataTable GetAttemptReclaimDataForReport(int custId, int costCenterId,DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAttemptReclaimDataForReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        public static DataTable GetCartPackerReclaimedDataForReport(int custId, int costCenterId, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartPackerReclaimedDataForReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }


        public static DataTable GetNewLinenReceivedDataForReport(int custId, int costCenterId, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetNewLinenReceivedDataForReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        public static DataTable GetCartPackerNewLinenDataForReport(int custId, int costCenterId, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartPackerNewLinenDataForReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }





        public static DataTable vwManifestedForPercentileReportCustomerwiseSelectWithoutEntity(DateTime fromDate, DateTime toDate, int customerID)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());


            using (SqlCommand cmd = new SqlCommand("vwManifestedForPercentileReportCustomerwiseSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        public static DataTable vwCleanShippingOtherCategoriesReport(DateTime fromDate, DateTime toDate, int customerID, int divisionID, int linenItemCategoryID, int linenItemStatus, int linenTypeId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());


            using (SqlCommand cmd = new SqlCommand("vwCleanShippingOtherCategoriesReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@LinenItemCategoryID", SqlDbType.VarChar).Value = linenItemCategoryID;
                cmd.Parameters.Add("@linenItemStatus", SqlDbType.VarChar).Value = linenItemStatus;
                cmd.Parameters.Add("@linenTypeId", SqlDbType.VarChar).Value = linenTypeId;
                

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        } 



    }
}