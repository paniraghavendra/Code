using System;
using System.Collections.Generic;
using TenderCareSystem.BO;
using System.Data;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Classes;
using System.Linq;

namespace TenderCareSystem.Dal
{
    /// <summary>
    /// This Class performs the functions of retrieving, storing and updating the
    /// tracking items and their details.
    /// </summary>
    class ScannedTrackItemDal
    {
        #region Variables
        ScannedTrackedItemBO boScannedTrackedItem = new ScannedTrackedItemBO();
        #endregion Variables

        #region Methods
        /// <summary>
        /// Created by: Ravi K  Date: 24th Jan 2014
        /// Remarks: Fetches the Details of the Scanned Track Item stored in the 
        ///          temporary table.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        public DataTable SelectScannedItemDetailsforView(int customerID, int divisionID,
            int linenItemID, int locationID, int functionalLocationID)
        {
            List<Entities.SelectScannedTrackItemTempDetail> objScannedTrackingItemTempView =
                new List<Entities.SelectScannedTrackItemTempDetail>();
            objScannedTrackingItemTempView = GetScannedTrackItemTempDetail(customerID, divisionID
                                               , linenItemID, locationID, functionalLocationID);

            DataTable dtScannedTrackingTempDetails = new DataTable();

            if ((objScannedTrackingItemTempView != null) && (objScannedTrackingItemTempView.Count > 0))
            {
                dtScannedTrackingTempDetails = Classes.Common.ListToDataTable(objScannedTrackingItemTempView);
            }

            return dtScannedTrackingTempDetails;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 15th Mar 2014
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        private static List<SelectScannedTrackItemTempDetail> GetScannedTrackItemTempDetail(int customerID,
            int divisionID, int linenItemID, int locationID, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectScannedTrackItemTempDetail> objResult =
                objCon.objTenderCareSystemContainer.SelectScannedTrackItemTempDetail(
                customerID, divisionID, linenItemID, locationID, functionalLocationID);

            return objResult.ToList<Entities.SelectScannedTrackItemTempDetail>();
        }

        /// <summary>
        /// created by: Ravi K          Date: 28th Jan 2014s
        /// remarks: Inserts the Tracking Item scan information to the db.
        /// Modified by: Ravi K         Date: 05th Mar 2014
        /// Remarks: Added additional field to maintain the flag value until the 
        ///          item finish's processing in CP.
        /// Modified by: Ravi K         Date: 20th Mar 2014
        /// Remarks: Changed the Properties references from ScannedTrackedItemBO to LinenItemBO
        /// </summary>
        /// <param name="boLinenItem"></param>
        internal void InsertTrackingItem(LinenItemBO boLinenItem)
        {

            ConnectionString objCon = new ConnectionString();

            ObjectResult<ScannedTrackingItemsInsert> objResult =
                objCon.objTenderCareSystemContainer.ScannedTrackingItemsInsert(boLinenItem.scannedTrackingReferenceNumber,
                boLinenItem.boCustomer.customerID, boLinenItem.boCustomer.boDivision.divisionID,
                boLinenItem.trackedItemLocationID, boLinenItem.trackedDateTime, boLinenItem.boCommon.userID,
                boLinenItem.boCommon.driverID, Convert.ToString(boLinenItem.boCustomer.boCart.machineReadableCartID)
                , boLinenItem.boCustomer.boCart.humanReadableCartID);

            BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.TrackedItem, VC.ToString
                (boLinenItem.boCustomer.customerID), Convert.ToString(boLinenItem.boCustomer.boDivision.divisionID),
                VC.ToString(boLinenItem.trackedDateTime.ToString("MM/dd/yyyy H:mm")),
                string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty,
                string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty,
                string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        }

        /// <summary>
        /// created by: Ravi K          Date: 28th Jan 2014
        /// remarks: Inserts the Tracking Item details to the db.
        /// Modified by: Ravi K         Date: 04th Mar 2014
        /// Remarks: Added new field to store the Discard type Details
        /// Modified by: Ravi K         Date: 04th Mar 2014
        /// Remarks: Added new field to store the discardtype update 
        ///          status Datettime for Discards
        /// </summary>
        /// <param name="boLinenItem"></param>
        internal bool SaveTrackedItemDetail(LinenItemBO boLinenItem)
        {
            bool isItemDetailSaved = false;
            try
            {
                ConnectionString objCon = new ConnectionString();
                //Below if condition added by ravi K on 12th May 2014 to insert the Inspection item details to the TI Details
                //table in the DB.
                if (boLinenItem.boEnums.customerCallSelectionEnum == Enums.CustomerSelectionCallEnum.Inspection)
                {
                    ObjectResult<ScannedTrackingItemInspectionDetailsInsert> objResult =
                        objCon.objTenderCareSystemContainer.ScannedTrackingItemInspectionDetailsInsert
                        (boLinenItem.scannedTrackingReferenceNumber, boLinenItem.linenItemID, boLinenItem.trackedDateTime,
                        boLinenItem.trackingItemBarcodeID,
                        null, boLinenItem.trackedItemFunctionalLocationID, 0, boLinenItem.boDiscardtype.abused
                        , boLinenItem.boDiscardtype.rewash, boLinenItem.boDiscardtype.wearOut,
                        boLinenItem.boDiscardtype.labelMaintenance,boLinenItem.boDiscardtype.discardTypeUpdateDatetime,
                        boLinenItem.processStatus);
                }
                else
                {
                    ObjectResult<ScannedTrackingItemDetailsInsert> objResult =
                        objCon.objTenderCareSystemContainer
                        .ScannedTrackingItemDetailsInsert(boLinenItem.scannedTrackingReferenceNumber,
                        boLinenItem.linenItemID, boLinenItem.trackedDateTime,
                        boLinenItem.trackingItemBarcodeID,
                        null, boLinenItem.trackedItemFunctionalLocationID, 1,boLinenItem.processStatus);
                }

                isItemDetailSaved = true;

                BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.TrackedItem, VC.ToString
                    (boLinenItem.boCustomer.customerID), Convert.ToString(boLinenItem.boCustomer.boDivision.divisionID),
                    VC.ToString(boLinenItem.trackedDateTime.ToString("MM/dd/yyyy H:mm")),
                    VC.ToString(boLinenItem.trackingItemBarcodeID), string.Empty, string.Empty, string.Empty,
                    string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty,
                    string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            }
            catch (Exception ex)
            {
                isItemDetailSaved = false;
                Classes.Common.DisplayError(ex);
            }
            return isItemDetailSaved;
        }

        /// <summary>
        /// created By: Ravi K      Date: 28th Jan 2014
        /// Remarks: Deletes the Item Details added to the main tables of 
        ///          Tracking Items from the temp tracking table. 
        /// </summary>
        /// <param name="trackIDSeq"></param>
        internal void DeleteTrackItemTempDetail(int trackIDSeq)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.DeleteTempTrackingItemByTrackIDSeq_Result> objResult =
            objCon.objTenderCareSystemContainer.DeleteTempTrackingItemByTrackIDSeq(trackIDSeq);
        }

        /// <summary>
        /// created by: Ravi K      Date: 28th Jan 2014
        /// remarks: validates the existence of the item to be added to the db.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="LinenCategoryID"></param>
        /// <param name="LinenItemID"></param>
        /// <returns></returns>
        internal static bool ValidateTrackingLinenItemExists
            (int customerID, int divisionID, int linenCategoryID, int linenItemID)
        {
            List<Entities.TrackingLinenItemsSelectAllView> objScannedItem =
                new List<TrackingLinenItemsSelectAllView>();
            objScannedItem = IsScannedItemExist(customerID, divisionID,
                linenCategoryID, linenItemID);

            if ((objScannedItem != null) && (objScannedItem.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// created By: Ravi K      Date: 29th Jan 2014
        /// remarks: Queries the database thru edm to validate the scanned item does not exist
        ///          in the database.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenCategoryID"></param>
        /// <param name="linenItemID"></param>
        /// <returns></returns>
        private static List<TrackingLinenItemsSelectAllView> IsScannedItemExist(int customerID, int divisionID,
            int linenCategoryID, int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.TrackingLinenItemsSelectAllView> objResult =
                 objCon.objTenderCareSystemContainer.TrackedLinenItemsSelectbyCondition
                 (customerID, divisionID, linenCategoryID, linenItemID);

            return objResult.ToList<Entities.TrackingLinenItemsSelectAllView>();
        }

        /// <summary>
        /// created by: Ravi K  Date: 29th Jan 2014
        /// remarks: validates the Barcode item scanned to confirm if it exists in the 
        ///          database or not.
        /// </summary>
        /// <param name="barcodeValue"></param>
        /// <returns></returns>
        internal static bool ValidateTrackingLinenItemBarcodeExists(string barcodeValue, int divisionID)
        {
            List<Entities.TrackingLinenItemsSelectAllView> objScannedItemBarcode =
                new List<TrackingLinenItemsSelectAllView>();
            objScannedItemBarcode = IsScannedItemBarcodeExist(barcodeValue, divisionID);

            if ((objScannedItemBarcode != null) && (objScannedItemBarcode.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// created by: Ravi K      Datee: 29th Jan 2014
        /// remarks: queries the EDM for checking the existence of the scanned barcode value.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        /// <param name="barcodeValue"></param>
        /// <returns></returns>
        private static List<TrackingLinenItemsSelectAllView> IsScannedItemBarcodeExist(string barcodeValue, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.TrackingLinenItemsSelectAllView> objResult =
                 objCon.objTenderCareSystemContainer.TrackedLinenItemsBarcodeCheck(barcodeValue, divisionID);

            return objResult.ToList<Entities.TrackingLinenItemsSelectAllView>();
        }

        /// <summary>
        /// Created By: Ravi K      Date: 30th Jan 2014
        /// remarks: Fetches the ScanActivity Report Items to the ScanActivity Report.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="categoryID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        internal static List<RptScanActivityTrackingItems> GetScanActivityItems
            (int customerID, int divisionID, int categoryID, int linenItemID, DateTime fromDate,
            DateTime toDate, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.RptScanActivityTrackingItems> objResult =
                objCon.objTenderCareSystemContainer.RptScanActivityTrackingItems(customerID, divisionID,
                categoryID, linenItemID, fromDate, toDate, functionalLocationID);

            return objResult.ToList<Entities.RptScanActivityTrackingItems>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:10th Mar 2014
        /// Remarks: Functionality updates the ToProcess Flag in the db 
        ///          avoid picking up of the items relevant to the Item ID
        ///          being processed.
        /// </summary>
        /// <param name="dtTrackedLinensScannedToProcess"></param>
        internal static void UpdateToProcessStatus(DataTable dtTrackedLinensScannedToProcess)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.UpdateToProcessFlagforTrackedItems> objResult =
            objCon.objTenderCareSystemContainer
            .UpdateToProcessFlagforTrackedItems(Convert.ToString(dtTrackedLinensScannedToProcess.Rows[0]["ScannedTrackingReference"])
            , Convert.ToInt32(dtTrackedLinensScannedToProcess.Rows[0]["LinenItemID"]));
        }

        /// <summary>
        /// Created by: Ravi        Date: 11th Mar 2014
        /// Remarks: fetches the temporary item details
        /// </summary>
        /// <param name="locationID"></param>
        /// <param name="functionalID"></param>
        /// <param name="linenItemID"></param>
        internal static bool SelectTrackedItembyLocationFromTemp(int locationID, int functionalID, string linenItemID)
        {
            List<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp> objScannedItemExistsinTemp =
                new List<SelectScannedTrackedItemsbyLocationandItemIDTemp>();
            objScannedItemExistsinTemp = IsScannedItemExistsinTemp(locationID, functionalID, linenItemID);

            if ((objScannedItemExistsinTemp != null) && (objScannedItemExistsinTemp.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 11th Mar 2014
        /// Remarks: fetch the scanned item id if it already exists in the temporary
        ///          location.
        /// </summary>
        /// <param name="locationID"></param>
        /// <param name="functionalID"></param>
        /// <param name="linenItemID"></param>
        /// <returns></returns>
        private static List<SelectScannedTrackedItemsbyLocationandItemIDTemp>
            IsScannedItemExistsinTemp(int locationID, int functionalID, string linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp> objResult =
                 objCon.objTenderCareSystemContainer.SelectScannedTrackedItemsbyLocationandItemIDTemp
                 (locationID, functionalID, linenItemID);

            return objResult.ToList<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp>();
        }

        /// <summary>
        /// Created by: Ravi K      Date: 13th Mar 2014
        /// Remarks: fetches the details of the scanned tracked items to display when user
        ///          tries to access by clicking on items grid view in cart Packer.
        /// </summary>
        /// <param name="boScannedTrackedItem"></param>
        /// <returns></returns>
        internal DataTable SelectScannedItemDetailsforCPDisplay(ScannedTrackedItemBO boScannedTrackedItem)
        {
            List<Entities.SelectScannedTrackItemDetails> objScannedTrackingItemDetailView =
                new List<Entities.SelectScannedTrackItemDetails>();
            objScannedTrackingItemDetailView = GetScannedTrackItemDetailforCP(boScannedTrackedItem);

            DataTable dtScannedTrackingTempDetails = new DataTable();

            if ((objScannedTrackingItemDetailView != null) && (objScannedTrackingItemDetailView.Count > 0))
            {
                dtScannedTrackingTempDetails = Classes.Common.ListToDataTable(objScannedTrackingItemDetailView);
            }

            return dtScannedTrackingTempDetails;
        }

        /// <summary>
        /// Created by: Ravi K      Date:13th Mar 2014
        /// Remarks: fetches the scanned tracked item details as per the 
        ///          parameters passed thru bo by connecting to the database.
        /// </summary>
        /// <param name="boScannedTrackedItem"></param>
        /// <returns></returns>
        private List<SelectScannedTrackItemDetails> GetScannedTrackItemDetailforCP(ScannedTrackedItemBO boScannedTrackedItem)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectScannedTrackItemDetails> objResult =
                objCon.objTenderCareSystemContainer.SelectScannedTrackItemDetails(boScannedTrackedItem.customerID,
                boScannedTrackedItem.divisionID, boScannedTrackedItem.linenItemID, boScannedTrackedItem.functionalLocationID,
                boScannedTrackedItem.locationID, boScannedTrackedItem.scannedTrackingReference);

            return objResult.ToList<Entities.SelectScannedTrackItemDetails>();
        }

        /// <summary>
        /// written by: Ravi K      Date: 19th Mar 2014
        /// Remarks: fetches the Data from the temp table to insert into the actual tables 
        ///          for tracked Items scanned thru CS.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        internal DataTable SelectScannedItemTempDetailsbyLocationInfo(int customerID, int divisionID,
            int linenItemID, int locationID, int functionalLocationID)
        {
            List<Entities.SelectScannedTrackItemTempDetailbyLocationsInfo> objScannedTrackingItemTempView =
               new List<Entities.SelectScannedTrackItemTempDetailbyLocationsInfo>();
            objScannedTrackingItemTempView = GetScannedTrackItemTempDetailbyLocationInfo(customerID, divisionID
                                               , linenItemID, locationID, functionalLocationID);

            DataTable dtScannedTrackingTempDetails = new DataTable();

            if ((objScannedTrackingItemTempView != null) && (objScannedTrackingItemTempView.Count > 0))
            {
                dtScannedTrackingTempDetails = Classes.Common.ListToDataTable(objScannedTrackingItemTempView);
            }

            return dtScannedTrackingTempDetails;
        }

        /// <summary>
        /// written By: Ravi K          Date:19th Mar 2014
        /// Remarks: Connects to the database fetches the data of the tracked items 
        ///          from temporary location to insert the data to the actual tables of tracked items
        ///          being processed.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        private List<SelectScannedTrackItemTempDetailbyLocationsInfo> GetScannedTrackItemTempDetailbyLocationInfo
            (int customerID, int divisionID, int linenItemID, int locationID, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectScannedTrackItemTempDetailbyLocationsInfo> objResult =
                objCon.objTenderCareSystemContainer.SelectScannedTrackItemTempDetailbyLocationsInfo(
                customerID, divisionID, linenItemID, locationID, functionalLocationID);

            return objResult.ToList<Entities.SelectScannedTrackItemTempDetailbyLocationsInfo>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:21st Mar 2014
        /// Remarks: Deletes the tracked items on the basis of tracked item ID, locationID
        ///          and functionallocationID.
        /// </summary>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        internal void DeleteTrackItemTempDetailbyItemIDandLocation(int linenItemID, int locationID, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.DeleteTempTrackingItemByTrackedItemAndLocation> objResult =
            objCon.objTenderCareSystemContainer.DeleteTempTrackingItemByTrackedItemAndLocation(linenItemID,
            locationID, functionalLocationID);
        }

        /// <summary>
        /// Created by: Ravi K      Date: 26th Mar 2014
        /// Remarks:
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        public DataTable SelectScannedItemDetailsforTrackingNumbersTemp(int customerID, int divisionID,
            int linenItemID, int locationID, int functionalLocationID)
        {
            List<Entities.SelectScannedTrackingItemNumbersTemp> objScannedTrackingItemTempView =
                new List<Entities.SelectScannedTrackingItemNumbersTemp>();
            objScannedTrackingItemTempView = GetScannedTrackItemTempTrackingNumbers(customerID, divisionID
                                               , linenItemID, locationID, functionalLocationID);

            DataTable dtScannedTrackingTempDetails = new DataTable();

            if ((objScannedTrackingItemTempView != null) && (objScannedTrackingItemTempView.Count > 0))
            {
                dtScannedTrackingTempDetails = Classes.Common.ListToDataTable(objScannedTrackingItemTempView);
            }

            return dtScannedTrackingTempDetails;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 26th Mar 2014
        /// Remarks:
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        private static List<SelectScannedTrackingItemNumbersTemp> GetScannedTrackItemTempTrackingNumbers(int customerID,
            int divisionID, int linenItemID, int locationID, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectScannedTrackingItemNumbersTemp> objResult =
                objCon.objTenderCareSystemContainer.SelectScannedTrackingItemNumbersTemp(
                customerID, divisionID, linenItemID, locationID, functionalLocationID);

            return objResult.ToList<Entities.SelectScannedTrackingItemNumbersTemp>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:04th Apr 2014
        /// Remarks: Connects to DB and fetch the details of the scanned 
        ///          existing tracking number.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        /// <param name="scannedTrackingNumber"></param>
        /// <returns></returns>
        internal static DataTable GetExistingTrackingNumberDetails(string scannedTrackingNumber, int divisionID)
        {
            List<Entities.TrackingLinenItemsSelectAllView> objScannedItemBarcode =
                 new List<TrackingLinenItemsSelectAllView>();
            objScannedItemBarcode = IsScannedItemBarcodeExist(scannedTrackingNumber, divisionID);

            DataTable dtExistedTrackingItemDetails = new DataTable();

            if ((objScannedItemBarcode != null) && (objScannedItemBarcode.Count > 0))
            {
                dtExistedTrackingItemDetails = Classes.Common.ListToDataTable(objScannedItemBarcode);
            }

            return dtExistedTrackingItemDetails;
        }

        /// <summary>
        /// Created by:Ravi K       Date:08th Apr 2014
        /// Remarks: updates the Tracking Linen Item changes to the db.
        /// Modified by: Ravi K     Date: 24th Apr 2014
        /// Remarks: Added TrackedDateTime Value to avoid the null exception raised during update.
        /// </summary>
        /// <param name="boLinenItem"></param>
        internal static void UpdateTrackingItemDetail(LinenItemBO boLinenItem)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UpdateTrackingLinenItem> objResult =
                objCon.objTenderCareSystemContainer.UpdateTrackingLinenItem(boLinenItem.scannedTrackItemID, boLinenItem.linenItemID
                , boLinenItem.linenCategoryID, boLinenItem.serviceInDate, boLinenItem.scannedTrackItemID, boLinenItem.boCustomer.boDivision.divisionID,
                boLinenItem.boCustomer.customerID, false, VC.ToBoolean(boLinenItem.boCommon.status), boLinenItem.trackedDateTime, DateTime.Now, false, null);

            BL.EventLog.LogEntryForEdit(Enums.TransactionTypeEnum.TrackedItem
                , VC.ToString(boLinenItem.scannedTrackItemID), "");
        }

        /// <summary>
        /// Created by: Ravi K      Date:28th Apr 2014
        /// Remarks: Gets the Details of the Duplicate Tracking Items.
        /// </summary>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <param name="barcode"></param>
        /// <returns></returns>
        internal static DataTable SelectDuplicateTrackedItembyLocationFromTemp(int locationID, int functionalLocationID, string trackingNumber)
        {
            DataTable dtDuplicateItemScanDetails = new DataTable();

            List<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp> objScannedItemExistsinTemp =
                new List<SelectScannedTrackedItemsbyLocationandItemIDTemp>();
            objScannedItemExistsinTemp = DuplicateTrackedItemDetailsinTemp(locationID, functionalLocationID, trackingNumber);

            if ((objScannedItemExistsinTemp != null) && (objScannedItemExistsinTemp.Count > 0))
            {
                dtDuplicateItemScanDetails = Common.ListToDataTable(objScannedItemExistsinTemp);
            }
            return dtDuplicateItemScanDetails;
        }

        /// <summary>
        /// Created by: Ravi K          Date:28th Apr 2014
        /// Remarks:
        /// </summary>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <param name="barcode"></param>
        /// <returns></returns>
        private static List<SelectScannedTrackedItemsbyLocationandItemIDTemp>
            DuplicateTrackedItemDetailsinTemp(int locationID, int functionalLocationID, string trackingNumber)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp> objResult =
                 objCon.objTenderCareSystemContainer.SelectScannedTrackedItemsbyLocationandItemIDTemp
                 (locationID, functionalLocationID, trackingNumber);

            return objResult.ToList<Entities.SelectScannedTrackedItemsbyLocationandItemIDTemp>();
        }

        /// <summary>
        /// Created by: Ravi K  Date: 09th May 2014
        /// Remarks: Fetches the details and fills to a datatable to amke it accessible 
        ///          in filling the Data Grid in Scan Activity.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        public DataTable SelectScannedItemInspectionDetailsforView(int customerID, int divisionID,
           int linenItemID, int locationID, int functionalLocationID)
        {
            List<Entities.SelectScannedTrackItemTempInspectionDetails> objScannedTrackingItemTempView =
                new List<Entities.SelectScannedTrackItemTempInspectionDetails>();
            objScannedTrackingItemTempView = GetScannedTrackItemTempInspectionDetail(customerID, divisionID
                                               , linenItemID, locationID, functionalLocationID);

            DataTable dtScannedTrackingTempDetails = new DataTable();

            if ((objScannedTrackingItemTempView != null) && (objScannedTrackingItemTempView.Count > 0))
            {
                dtScannedTrackingTempDetails = Classes.Common.ListToDataTable(objScannedTrackingItemTempView);
                //Written by Ravi K on 12th May 2014 to display the Total for the Inspection Items.
                foreach (DataRow dtRow in dtScannedTrackingTempDetails.Rows)
                {
                    dtRow["Total"] = VC.ToInt32(VC.ToInt32(dtRow["Abused"]) + VC.ToInt32(dtRow["WearOut"]) +
                        VC.ToInt32(dtRow["Maintenance"]) + VC.ToInt32(dtRow["Rewash"]));
                }
            }

            return dtScannedTrackingTempDetails;
        }

        /// <summary>
        /// Created: Ravi K     Date: 09th May 2014
        /// Remarks: Fetches the data and returns the data in an object Result for the Inspection 
        ///          module in Scan activity form.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="locationID"></param>
        /// <param name="functionalLocationID"></param>
        /// <returns></returns>
        private List<SelectScannedTrackItemTempInspectionDetails> GetScannedTrackItemTempInspectionDetail
            (int customerID, int divisionID, int linenItemID, int locationID, int functionalLocationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectScannedTrackItemTempInspectionDetails> objResult =
                objCon.objTenderCareSystemContainer.SelectScannedTrackItemTempInspectionDetails(
                customerID, divisionID, linenItemID, locationID, functionalLocationID);

            return objResult.ToList<Entities.SelectScannedTrackItemTempInspectionDetails>();
        }

        /// <summary>
        /// Written by: Ravi K      Date: 12th May 2014
        /// Remarks: Updates the Discard type WearOut,rewash, Abused status
        /// Modified By: Ravi K     Date: 13th May 2014
        /// Remarks: added DiscardType DateTime to capture the discard type updated status date Time.
        /// </summary>
        /// <param name="boScannedTrackingItemsInspectionTemp"></param>
        /// <returns></returns>
        internal static bool UpdateRecentScannedInspectionItem(ScannedTrackingItemsTemp boScannedTrackingItemsInspectionTemp)
        {
            bool isUpdateSucceeded = false;
            try
            {

                ConnectionString objCon = new ConnectionString();
                ObjectResult<Entities.UpdateTrackedItemInspectionStatus> objResult =
                    objCon.objTenderCareSystemContainer.UpdateTrackedItemInspectionStatus(boScannedTrackingItemsInspectionTemp.Abused,
                    boScannedTrackingItemsInspectionTemp.Wear_Out, boScannedTrackingItemsInspectionTemp.LabelMaintenance,
                    boScannedTrackingItemsInspectionTemp.Rewash, boScannedTrackingItemsInspectionTemp.TrackingItemBarcodeID,
                    boScannedTrackingItemsInspectionTemp.FunctionalLocationID, boScannedTrackingItemsInspectionTemp.CustomerID,
                    boScannedTrackingItemsInspectionTemp.CustomerDivisionID, boScannedTrackingItemsInspectionTemp.LocationID,
                    boScannedTrackingItemsInspectionTemp.DiscardTypeDateTime);
                
                isUpdateSucceeded = true;

                BL.EventLog.LogEntryForEdit(Enums.TransactionTypeEnum.TrackedItem
                    ,"Tracking Item Serial: " + VC.ToString(boScannedTrackingItemsInspectionTemp.TrackingItemBarcodeID) +
                "Tracking Item Serial: " + VC.ToString(boScannedTrackingItemsInspectionTemp.TrackingItemBarcodeID) 
                    + " Abused: " + Convert.ToBoolean(boScannedTrackingItemsInspectionTemp.Abused) + " WearOut: " +
                        Convert.ToBoolean(boScannedTrackingItemsInspectionTemp.Wear_Out) + " Rewash:  " +
                Convert.ToBoolean(boScannedTrackingItemsInspectionTemp.Rewash) + " Label Maintenance :  " +
                Convert.ToBoolean(boScannedTrackingItemsInspectionTemp.LabelMaintenance), "");
            }
            catch (Exception ex)
            {
                isUpdateSucceeded = false;
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return isUpdateSucceeded;
        }
        
        /// <summary>
        /// Created By:Ravi K       Date:14th May 2014
        /// Remarks: Connects to the db to fetch the TI batch Status.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="categoryID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        internal static List<TrackedItemsBatchStatusReport> GetScannedTrackedItemBatchStatusDetails(int customerID
            , int divisionID,  int linenItemID,int categoryID, DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.TrackedItemsBatchStatusReport> objResult =
                objCon.objTenderCareSystemContainer.TrackedItemsBatchStatusReport(customerID, divisionID,
                linenItemID, categoryID, fromDate, toDate);

            return objResult.ToList<Entities.TrackedItemsBatchStatusReport>();
        }
        
        /// <summary>
        /// Created By: Ravi K          Date: 22nd May 2014
        /// REmarks: 
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="categoryID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="TrackedItemNumber"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>        
        /// <returns></returns>
        internal static List<RPTTrackedItemsHistory> GetScannedTrackedItemHistoryDetails(string trackedItemNumber, 
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.RPTTrackedItemsHistory> objResult =
                objCon.objTenderCareSystemContainer.RPTTrackedItemsHistory(trackedItemNumber, fromDate, toDate);

            return objResult.ToList<Entities.RPTTrackedItemsHistory>();
        }
        #endregion Methods
    }

}
