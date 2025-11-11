using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    /// <summary>
    /// Created by: Ravi K      Date:23rd Jan 2014
    /// Remarks: this class refers the functionality for the
    ///          Tracked Items Editor as well as Tracked Items 
    ///          Scanned thru the Cart Packer module.
    /// </summary>
    public static class TrackedLinenItem
    {

        internal static List<Entities.TrackingLinenItemsSelectAllView> TrackingItemsSelectAll()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsList =
               objCon.objTenderCareSystemContainer.TrackedLinenItemsSelectAll();

            return objTrackingLinenItemsList.ToList<Entities.TrackingLinenItemsSelectAllView>();
        }

        /// <summary>
        /// written By: Ravi K      Date: 23rd Jan 2014
        /// Remarks: Gets the Max of the Tracking Item Processing Reference number
        ///          for the items scanned during the Production Process.
        /// </summary>
        /// <returns></returns>
        internal static string GetMaxScannedTrackingNumber()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.GetMaxScannedTrackingReferenceView> objResult =
                objCon.objTenderCareSystemContainer.GetMaxScannedTrackingReferenceNumber();

            int ScannedTrackingReference = VC.ToInt32(objResult.FirstOrDefault().MaxScannedTrackingReference);

            ScannedTrackingReference = ScannedTrackingReference + 1;

            string NextScannedTrackingReference = "TIRef-" + ScannedTrackingReference.ToString();
            return NextScannedTrackingReference;
        }

        /// <summary>
        /// Written By: Ravi K      Date:23rd Jan 2014
        /// Remarks: gets the Items Details from the Main table
        ///          for the Items stored thru the Tracked Items Editor.
        /// </summary>
        /// <param name="barcodeValue"></param>
        /// <returns></returns>
        internal static int GetScanningItemIDByBarcodeValue(string barcodeValue)
        {
            int ScanningItemID = 0;
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.TrackingLinenItemsSelectAllView> objResult =
                objCon.objTenderCareSystemContainer.GetScannedItemDetailsByBarcodeValue(barcodeValue);

            DataTable dtScannedItemData = new DataTable();

            if (objResult != null)
            {
                Entities.TrackingLinenItemsSelectAllView objTrackingLinenItem =
                    objResult.ToList<Entities.TrackingLinenItemsSelectAllView>().Find(
                                           delegate(Entities.TrackingLinenItemsSelectAllView TrackingItemBarcode)
                                           {
                                               return TrackingItemBarcode.TrackingItemId == barcodeValue;
                                           }
                                           );

                if (objTrackingLinenItem != null)
                {
                    ScanningItemID = VC.ToInt32(objTrackingLinenItem.TrackingID);
                }
            }

            return ScanningItemID;

        }

        /// <summary>
        /// Created By: Ravi K      Date: 04th Jan 2014
        /// Remarks: retrieves the Data related to the item barcode value scanned 
        ///          in Tracked Items thru cart packer.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        /// <param name="scannedItemBarcode"></param>
        /// <returns></returns>
        internal static List<Entities.TrackingLinenItemsSelectAllView> TrackingItemsSelectByBarcode(string scannedItemBarcode, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsList =
               objCon.objTenderCareSystemContainer.TrackedLinenItemsBarcodeCheck(scannedItemBarcode,divisionID);

            return objTrackingLinenItemsList.ToList<Entities.TrackingLinenItemsSelectAllView>();
        }

        /// <summary>
        /// Created by: Ravi K      Date: 06th Mar 2014
        /// Remarks: gets the List of Tracked linenitems to fill the datatable.
        /// </summary>
        /// <param name="trackedLinenItemIDs"></param>
        /// <returns></returns>
        internal static DataTable GetLinenItemNamebyID(string trackedLinenItemIDs)
        {
            List<Entities.GetScannedTrackedItembyID> objTrackedItembyID =
                new List<Entities.GetScannedTrackedItembyID>();
            objTrackedItembyID = GetScannedTrackedItemListbyID(Convert.ToString(trackedLinenItemIDs));

            //List<Entities.GetScannedTrackedItembyID> objTrackedItemList = objTrackedItembyID.ToList<Entities.GetScannedTrackedItembyID>();
            DataTable dtTrackedItemList = new DataTable();

            if (objTrackedItembyID != null)
            {
                dtTrackedItemList = Classes.Common.ListToDataTable(objTrackedItembyID);
            }

            return dtTrackedItemList;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 06th Mar 2014
        /// Remarks: gets the List of Tracked linenitems by connecting to the database.
        /// </summary>
        /// <param name="trackedLinenItems"></param>
        /// <returns></returns>
        private static List<Entities.GetScannedTrackedItembyID> GetScannedTrackedItemListbyID(string trackedLinenItems)
        {
            ConnectionString objcon = new ConnectionString();
            ObjectResult<Entities.GetScannedTrackedItembyID> objTrackedItemsPicked =
                objcon.objTenderCareSystemContainer.GetScannedTrackedItembyID(trackedLinenItems);
            return objTrackedItemsPicked.ToList<Entities.GetScannedTrackedItembyID>();
        }

    }
}
