using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Enums;
using Entities;
using System.ComponentModel;

namespace TenderCareSystem.BO
{
    public class LinenItemBO
    {
        public LinenItemBO()
        {
            _boCustomer = new CustomerBO();
            _boCommon = new CommonBO();
            _boEnums = new EnumBO();
            _boDiscardtype = new DiscardTypeBO();
        }

        private string _linenItemName = string.Empty;
        private string _linenCategoryName = string.Empty;
        private string _trackedItemBarcodeValue = string.Empty;
        private DateTime _trackedDateTime;

        private int _trackedItemLocationID;
        private string _scannedTrackItemID;
        private ScannedTrackingItems _scannedLinenItem;
        private ScannedTrackingItemDetails _scannedLinenItemDetail;
        private int _linenCategoryID;
        private int _linenItemID;
        private Boolean _isItemSaved = false;
        private string _scannedTrackingReferenceNumber = string.Empty;
        private int _scannedItemTrackID = 0;
        
        private CommonBO _boCommon;
        private EnumBO _boEnums;
        private int _trackedItemFunctionalLocationID;
        private int _tempTrackingID;
        private DateTime _serviceInDate;
        //private bool _discardType;
        private bool _processStatus;

        public string linenItemName
        {
            set
            {
                this._linenItemName = value;
            }
            get
            {
                return this._linenItemName;
            }
        }

        public string linenCategoryName
        {
            set
            {
                this._linenCategoryName = value;
            }
            get
            {
                return this._linenCategoryName;
            }
        }
        public string trackedItemBarcodeValue
        {
            set
            {
                this._trackedItemBarcodeValue = value;
            }
            get
            {
                return this._trackedItemBarcodeValue;
            }
        }

        public DateTime trackedDateTime
        {
            set
            {
                this._trackedDateTime = value;
            }
            get
            {
                return this._trackedDateTime;
            }
        }

        public int trackedItemLocationID
        {
            set
            {
                this._trackedItemLocationID = value;
            }
            get
            {
                return this._trackedItemLocationID;
            }
        }
        public string scannedTrackItemID
        {
            set
            {
                this._scannedTrackItemID = value;
            }
            get
            {
                return this._scannedTrackItemID;
            }
        }
        public ScannedTrackingItems scannedLinenItem
        {
            set
            {
                this._scannedLinenItem = value;
            }
            get
            {
                return this._scannedLinenItem;
            }
        }
        public ScannedTrackingItemDetails scannedLinenItemDetail
        {
            set
            {
                this._scannedLinenItemDetail = value;
            }
            get
            {
                return this._scannedLinenItemDetail;
            }
        }
        public int linenCategoryID
        {
            set
            {
                this._linenCategoryID = value;
            }
            get
            {
                return this._linenCategoryID;
            }
        }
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
        public Boolean isItemSaved
        {
            set
            {
                this._isItemSaved = value;
            }
            get
            {
                return this._isItemSaved;
            }
        }
        public string scannedTrackingReferenceNumber
        {
            set
            {
                this._scannedTrackingReferenceNumber = value;
            }
            get
            {
                return this._scannedTrackingReferenceNumber;
            }
        }

        public int scannedItemTrackID
        {
            set
            {
                this._scannedItemTrackID = value;
            }
            get
            {
                return this._scannedItemTrackID;
            }
        }

        public CustomerBO boCustomer
        {
            set
            {
                this._boCustomer = value;
            }
            get
            {
                return this._boCustomer;
            }
        }

        private CustomerBO _boCustomer;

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

        public EnumBO boEnums
        {
            set
            {
                this._boEnums = value;
            }

            get
            {
                return this._boEnums;
            }
        }

        public int trackedItemFunctionalLocationID
        {
            set
            {
                this._trackedItemFunctionalLocationID = value;
            }
            get
            {
                return this._trackedItemFunctionalLocationID;
            }
        }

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

        public DateTime serviceInDate
        {
            set
            {
                this._serviceInDate = value;
            }
            get
            {
                return this._serviceInDate;
            }
        }

        private DiscardTypeBO _boDiscardtype;

        public DiscardTypeBO boDiscardtype
        {
            set
            {
                this._boDiscardtype = value;
            }

            get
            {
                return this._boDiscardtype;
            }
        }

        public bool processStatus
        {
            set
            {
                this._processStatus = value;
            }

            get
            {
                return this._processStatus;
            }
 
        }
    }
}
