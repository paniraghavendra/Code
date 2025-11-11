using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.BO;

namespace TenderCareSystem.BO
{
    internal class ScannedTrackedItemBO
    {
        CommonBO _boCommon = new CommonBO();

        private int _customerID;

        public int customerID
        {
            set
            {
                this._customerID = value;
            }
            get
            {
                return this._customerID;
            }
        }
        private int _divisionID;

        public int divisionID
        {
            set
            {
                this._divisionID = value;
            }
            get
            {
                return this._divisionID;
            }
        }

        private int _linenItemID;

        public int linenItemID
        {
            set
            {
                this._linenItemID = value;
            }
            get
            {
                return this._linenItemID;
            }
        }

        public CommonBO boCommon
        {
            set
            {
                this._boCommon = value;
            }
            get
            {
                return this._boCommon;
            }
        }

        private int _locationID;

        public int locationID
        {
            set
            {
                this._locationID = value;
            }
            get
            {
                return this._locationID;
            }
        }

        private string _scannedTrackingReference;

        public string scannedTrackingReference
        {
            set
            {
                this._scannedTrackingReference = value;
            }
            get
            {
                return this._scannedTrackingReference;
            }
        }

        private int _userID;

        public int userID
        {
            set
            {
                this._userID = value;
            }
            get
            {
                return this._userID;
            }
        }

        private int _driverID;

        public int driverID
        {
            set
            {
                this._driverID = value;
            }
            get
            {
                return this._driverID;
            }
        }

        private DateTime _itemReceivedDate;

        public DateTime itemReceivedDate
        {
            set
            {
                this._itemReceivedDate = value;
            }
            get
            {
                return this._itemReceivedDate;
            }
        }

        private string _machineReadablecartID;

        public string machineReadablecartID
        {
            set
            {
                this._machineReadablecartID = value;
            }
            get
            {
                return this._machineReadablecartID;
            }
        }

        private int _humanReadablecartID;

        public int humanReadablecartID
        {
            set
            {
                this._humanReadablecartID = value;
            }
            get
            {
                return this._humanReadablecartID;
            }
        }

        private int _trackingItemBarcodeID;

        public int trackingItemBarcodeID
        {
            set
            {
                this._trackingItemBarcodeID = value;
            }
            get
            {
                return this._trackingItemBarcodeID;
            }
        }

        private int _tempTrackingID;

        public int tempTrackingID
        {
            set
            {
                this._tempTrackingID = value;
            }
            get
            {
                return this._tempTrackingID;
            }
        }

        public int functionalLocationID
        {
            set
            {
                this._functionalLocationID = value;
            }
            get
            {
                return this._functionalLocationID;
            }
        }

        private int _functionalLocationID;

        public List<string> trackingRefLinenItemIDs
        {
            set
            {
                this._trackingRefLinenItemIDs = value;
            }
            get
            {
                return this._trackingRefLinenItemIDs;
            }
        }

        private List<string> _trackingRefLinenItemIDs;

        private Enums.TransactionTypeEnum _transactionEnum;

        public Enums.TransactionTypeEnum transactionEnum
        {
            set
            {
                this._transactionEnum = value;
            }
            get
            {
                return this._transactionEnum;
            }
        }

        //private Enums.DiscardsEnum _discardsEnum;

        //public Enums.DiscardsEnum discardsEnum
        //{
        //    set
        //    {
        //        this._discardsEnum = value;
        //    }
        //    get
        //    {
        //        return this._discardsEnum;
        //    }
        //}
    }

    public class CustomerTrackItemDetail
    {
        public int? CustomerID { get; set; }
        public int? DivisionID { get; set; }
        public int? LineItemID { get; set; }
        public string CustomerName { get; set; }
        public string division { get; set; }
        public string LinenItemName { get; set; }
        public string LinenItemBarcode { get; set; }
        public int? TrackIDSeq{get; set;}
        public int? locationID { get; set;}
        public int? trackingItemBarcodeID { get; set;}
        public string machineReadableCartID { get; set;}
        public int? humanReadableCartID { get; set;}
    }
}
