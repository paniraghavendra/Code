using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using System.Text.RegularExpressions;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.BO;
using TenderCareSystem.Dal;

namespace TenderCareSystem
{
    public partial class TrackedItemScanForm : Form
    {
        /// <summary>
        /// 
        /// </summary>
        /// 
        #region Private Variables
        private string menuName;
        private string customerName = string.Empty;
        private string customerDivisionName = string.Empty;
        private string trackedLinenItemName = string.Empty;
        private string linenCategory = string.Empty;
        private string trackedItemBarcodeValue = string.Empty;
        private string driverName = string.Empty;
        private DateTime trackedDateTime;
        //private TrackedItemLocationEnum enumtrackedItemLocation;
        private string trackedItemLocation;
        private string scannedTrackItemID;
        private int trackedCustomerID = 0;
        private OperationEnum operation;
        DataTable dtScannedLinenItemDetail;

        //private ScannedTrackingItems ScannedLinenItem;
        //private ScannedTrackingItemDetails ScannedLinenItemDetail;
        private int divisionID;
        private int linenCategoryID;
        private int linenItemID;
        private int driverID;
        private string driverShortName = string.Empty;
        private int humanReadableCartID;
        private string machineReadableCartID = string.Empty;
        //private Boolean isItemSaved = false;
        private string ScannedTrackingReferenceNumber = string.Empty;
        //private int scannedItemTrackID = 0;
        private ScannedTrackingItemsTemp ScannedTrackingTempValues;
        private ScannedTrackedItemBO boScannedTrackedItem = new ScannedTrackedItemBO();
        private ScannedTrackItemDal dalScannedTrackItem = new ScannedTrackItemDal();
        private CommonBO boCommon = new CommonBO();

        #endregion Private Variables

        #region Public Properties
        public string CustomerName
        {
            set
            {
                this.customerName = value;
            }
            get
            {
                return this.customerName;
            }
        }

        public string CustomerDivisionName
        {
            set
            {
                this.customerDivisionName = value;
            }
            get
            {
                return this.customerDivisionName;
            }
        }

        public string TrackedLinenItemName
        {
            set
            {
                this.trackedLinenItemName = value;
            }
            get
            {
                return this.trackedLinenItemName;
            }
        }

        public string LinenCategory
        {
            set
            {
                this.linenCategory = value;
            }
            get
            {
                return this.linenCategory;
            }
        }

        public string DriverName
        {
            set
            {
                this.driverName = value;
            }
            get
            {
                return this.driverName;
            }
        }

        public DateTime TrackedDateTime
        {
            set
            {
                this.trackedDateTime = value;
            }
            get
            {
                return this.trackedDateTime;
            }
        }

        public string TrackedItemBarcodeValue
        {
            set
            {
                this.trackedItemBarcodeValue = value;
            }
            get
            {
                return this.trackedItemBarcodeValue;
            }
        }

        public string TrackedItemLocation
        {
            set
            {
                this.trackedItemLocation = value;
            }
            get
            {
                return this.trackedItemLocation;
            }
        }

        public int TrackedCustomerID
        {
            set
            {
                this.trackedCustomerID = value;
            }
            get
            {
                return this.trackedCustomerID;
            }
        }

        public int DivisionID
        {
            set
            {
                this.divisionID = value;
            }
            get
            {
                return this.divisionID;
            }
        }

        public int LinenCategoryID
        {
            set
            {
                this.linenCategoryID = value;
            }
            get
            {
                return this.linenCategoryID;
            }
        }

        public int LinenItemID
        {
            set
            {
                this.linenItemID = value;
            }
            get
            {
                return this.linenItemID;
            }
        }

        public int DriverID
        {
            set
            {
                this.driverID = value;
            }
            get
            {
                return this.driverID;
            }
        }

        public int HumanReadableCartID
        {
            set
            {
                this.humanReadableCartID = value;
            }
            get
            {
                return this.humanReadableCartID;
            }
        }

        public string MachineReadableCartID
        {
            set
            {
                this.machineReadableCartID = value;
            }
            get
            {
                return this.machineReadableCartID;
            }
        }

        private string _trackedLinenItems;

        public string trackedLinenItems
        {
            set
            {
                this._trackedLinenItems = value;
            }
            get
            {
                return this._trackedLinenItems;
            }
        }

        private TransactionTypeEnum _transactionEnum;

        public TransactionTypeEnum transactionEnum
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

        private DialogResult _trackedDrResult;

        public DialogResult trackedDrResult
        {
            set
            {
                this._trackedDrResult = value;
            }
            get
            {
                return this._trackedDrResult;
            }
        }
        #endregion Public Properties

        #region Constructors
        public TrackedItemScanForm()
        {
            InitializeComponent();
        }

        public TrackedItemScanForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Button Events

        private void btnDone_Click(object sender, EventArgs e)
        {
            try
            {
                //written by Ravi K to avoid the save functionality to occur 
                //when there is no item bein g scanned for processing thru TI.
                if (!string.IsNullOrWhiteSpace(this.lblCustomerName.Text))
                {
                    OnSaveScannedItemMain();
                    //CartPackersForm objCPforTrackedItems = new CartPackersForm(this.Text);

                    this.trackedLinenItems = Convert.ToString(this.GetTrackedLinenItemIds(boScannedTrackedItem.trackingRefLinenItemIDs));

                    //objCPforTrackedItems.trackedLinenItemID = boScannedTrackedItem.trackingLinenItemIDs;
                    this.Text = this.Text.Replace("TCIS - Production\\Cart Packer[Create]\\Tracked Item",
                        "TCIS - Production\\Cart Packer[Create]");
                    this.transactionEnum = Enums.TransactionTypeEnum.TrackedItem;
                    this.Close();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnViewItems_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnViewClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }
        #endregion Button Events

        #region FormEvents
        private void ScannedTrackeItemDetailsForm_Load(object sender, EventArgs e)
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            this.StartPosition = FormStartPosition.CenterParent;
            this.SetControlsVisibility();
            this.txtItemBarcode.Focus();
        }

        #endregion FormEvents

        #region Methods
        /// <summary>
        /// Created By: Ravi K      Date: 02nd aug 2013
        /// Remarks: this function fetches the items details on the basis of the 
        /// 		 scanned barcode value and fills the item details allowing the 
        /// 		 user to cross view the complete details of each item scanned.
        /// </summary>
        private void FillScanItemDetails()
        {
            this.trackedCustomerID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"].ToString());
            this.CustomerName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["DeliverToName"]);
            this.CustomerDivisionName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["Division"]);
            this.DivisionID = VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["CustomerDivisionID"]));
            this.DriverName = this.GetUserName();
            this.LinenCategoryID = VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["LinenItemCategoryID"]));
            this.LinenCategory = VC.ToString(dtScannedLinenItemDetail.Rows[0]["CategoryName"]);
            this.LinenItemID = VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["LinenItemID"]));
            this.TrackedLinenItemName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["Name"]);
            this.scannedTrackItemID = VC.ToString(dtScannedLinenItemDetail.Rows[0]["TrackingITemID"]);

            if (!(string.IsNullOrEmpty(this.CustomerName)))
            {
                this.lblCustomerName.Text = this.customerName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.CustomerDivisionName)))
            {
                this.lblCustomerDivision.Text = this.CustomerDivisionName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.trackedLinenItemName)))
            {
                this.lblTrackedItem.Text = this.trackedLinenItemName.Trim();
            }

            if (!(string.IsNullOrEmpty(this.LinenCategory)))
            {
                this.lblLinenTrackedItemCategory.Text = this.LinenCategory.Trim();
            }

            if (!(string.IsNullOrEmpty(this.scannedTrackItemID)))
            {
                this.lblBarcodeValue.Text = this.scannedTrackItemID.Trim();
            }

            if (!(string.IsNullOrEmpty(this.DriverName)))
            {
                this.lblDriverName.Text = this.DriverName.Trim().ToUpper();
            }
            else
            {
                this.lblDriverName.Text = string.Empty;
            }

            if (this.TrackedDateTime != null)
            {
                this.lblTrackedDated.Text = DateTime.Now.ToString("yyyy/MM/dd H:mm");
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:31st July 2013
        /// Remarks: Fetches the Scanned Item Details 
        ///          when the scanned item is identified
        ///          from the Database.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        private void FetchScannedItemDetails()
        {
            //Added the below if condition by Ravi K on 04th Feb 2014 to validate the null value of the 
            //scanned barcode item tag.
            if (!((string.IsNullOrEmpty(this.scannedTrackItemID)) && (this.scannedTrackItemID == " ")))
            {

                List<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsSelectAll =
                    new List<Entities.TrackingLinenItemsSelectAllView>();
                //written by Ravi K on 12th Mar 2014 to pass the scanned TrackItemID to the Text box 
                //to retrieve the details of the item being scanned.
                if (!string.IsNullOrEmpty(this.txtItemBarcode.Text))
                {
                    objTrackingLinenItemsSelectAll = BL.TrackedLinenItem.TrackingItemsSelectByBarcode(this.txtItemBarcode.Text,
                        this.DivisionID);
                }
                else
                {
                    objTrackingLinenItemsSelectAll = BL.TrackedLinenItem.TrackingItemsSelectByBarcode(this.scannedTrackItemID,
                        this.DivisionID);
                }
                //Created by Ravi K on 11th Mar 2014 to validate and display the repetition of items scanned.
                this.boScannedTrackedItem.functionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.CleanShipping);
                this.boScannedTrackedItem.locationID = VC.ToInt32(Classes.Common.GetLocationIDbyPCName());

                bool isTempTrackedItemUnique = false;
                isTempTrackedItemUnique = Dal.ScannedTrackItemDal.SelectTrackedItembyLocationFromTemp(this.boScannedTrackedItem.locationID,
                   this.boScannedTrackedItem.functionalLocationID, VC.ToString(this.txtItemBarcode.Text));

                if (!isTempTrackedItemUnique)
                {
                    dtScannedLinenItemDetail = new DataTable();

                    if ((objTrackingLinenItemsSelectAll != null) && (objTrackingLinenItemsSelectAll.Count > 0))
                    {
                        dtScannedLinenItemDetail = Classes.Common.ListToDataTable(objTrackingLinenItemsSelectAll);

                        //Added by Ravi K on 4th Feb 2014 to avoid the display of the item details scanned thru barcode.
                        if (this.TrackedCustomerID == Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"]))
                        {
                            //Added by Ravi K on 26th July 2013 for converting the Datetime to Military Format
                            int trackingLinenItemRowCount = 0;

                            if ((dtScannedLinenItemDetail.Rows.Count > 0) && (dtScannedLinenItemDetail != null))
                            {
                                foreach (DataRow dtTrackLinenItemRow in dtScannedLinenItemDetail.Rows)
                                {
                                    string itemCreatedDate = dtTrackLinenItemRow["CreatedDate"].ToString();
                                    dtScannedLinenItemDetail.Rows[trackingLinenItemRowCount]["CreatedDate"] =
                                        Common.ConvertToMilitary(itemCreatedDate);
                                    dtScannedLinenItemDetail.AcceptChanges();

                                    trackingLinenItemRowCount++;
                                }
                                //Save the scanned Item rt. away after identifying the Scan Item's 
                                //existence in the Database.
                                this.FillScanItemDetails();
                                this.operation = OperationEnum.Create;
                                this.OnSaveScannedItem();
                            }
                        }
                        else
                        {
                            Classes.Common.ConfirmMessageOK("Scanned Item belongs to Customer ==> " +
                                Convert.ToString(this.dtScannedLinenItemDetail.Rows[0]["DeliverToName"]) + "!!");
                        }
                    }
                    else
                    {

                        TrackedItemsEditor objTrackedItemsEditor = new TrackedItemsEditor(this.menuName, OperationEnum.Create);
                        objTrackedItemsEditor.TrackingItemID = this.txtItemBarcode.Text.Trim();
                        objTrackedItemsEditor.CustID = this.TrackedCustomerID;
                        objTrackedItemsEditor.customerName = this.customerName;
                        objTrackedItemsEditor.divisionID = this.divisionID;
                        this.SetControlsVisibility();
                        objTrackedItemsEditor.ShowDialog();                       
                        this.txtItemBarcode.Text = this.scannedTrackItemID;
                    }
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("Duplicate Scan");
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// Remarks:
        /// </summary>
        private bool OnSaveScannedItem()
        {
            bool isSave = false;
            switch (operation)
            {
                case OperationEnum.Create:
                    //Insert the Item Details of Scanned Item.
                    isSave = this.ScannedItemTempInsert();
                    break;

                case OperationEnum.Update:
                    //isSave = ScannedItemUpdate();
                    break;

                default:
                    break;
            }
            return isSave;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st July 2013
        /// Remarks: Insert the scanned Data against the respective customer
        /// Modified By: Ravi K     Date: 16th May 2014
        /// Remarks: Added additional field for accepting and validating processstatus
        ///          to retrieve the data for batch status report.
        /// </summary>
        /// <returns></returns>
        private bool ScannedItemTempInsert()
        {
            this.SetScannedTempValues();
            ConnectionString objCon = new ConnectionString();
            ObjectResult<ScannedTrackingItemsTempInsert> objResult =
                objCon.objTenderCareSystemContainer.ScannedTrackingItemsTempInsert(
                ScannedTrackingTempValues.CustomerID, ScannedTrackingTempValues.CustomerDivisionID,
                ScannedTrackingTempValues.LocationID, ScannedTrackingTempValues.LinenItemCategoryID,
                ScannedTrackingTempValues.ItemReceivedDate, ScannedTrackingTempValues.UserID
                , ScannedTrackingTempValues.DriverID, ScannedTrackingTempValues.MachineReadableCartID,
                ScannedTrackingTempValues.HumanReadableCartID, ScannedTrackingTempValues.LinenItemID,
                ScannedTrackingTempValues.TrackingItemBarcodeID, ScannedTrackingTempValues.FunctionalLocationID
                , false, false, false, false, ScannedTrackingTempValues.ProcessStatus);


            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.TrackedItem, VC.ToString
                (this.LinenItemID), this.LinenCategory, VC.ToString(this.TrackedDateTime.ToString("MM/dd/yyyy H:mm")),
                string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return true;
        }

        /// <summary>
        /// Created By: Ravi K      Date:23rd Jan 2014
        /// Remarks: set the Scanned values to a temporary table.
        /// Modified by: Ravi K     Date: 04th Mar 2014
        /// Remarks: added the Functional Screen location ID to identify from 
        ///          which form the tracked item is scanned.
        /// </summary>
        private void SetScannedTempValues()
        {
            ScannedTrackingTempValues = new Entities.ScannedTrackingItemsTemp();
            ScannedTrackingTempValues.CustomerID = this.trackedCustomerID;
            ScannedTrackingTempValues.CustomerDivisionID = this.DivisionID;
            //Added by Ravi K on 04th Mar 2014 to Pickup the machine ID from the database
            //on the basis of the machine.
            //List<Entities.GetPCNameView> objGetPCIDbyName =
            //BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

            int locationID = VC.ToInt32(Classes.Common.GetLocationIDbyPCName());

            //if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
            //{
            //    locationID = VC.ToInt32(objGetPCIDbyName[0].PCID);
            //}

            ScannedTrackingTempValues.LocationID = locationID;
            ScannedTrackingTempValues.LinenItemCategoryID = this.LinenCategoryID;
            ScannedTrackingTempValues.ItemReceivedDate = DateTime.Now;
            ScannedTrackingTempValues.UserID = TenderCareInformationSystemForm.UserID;
            ScannedTrackingTempValues.DriverID = TenderCareInformationSystemForm.UserID;

            if (!string.IsNullOrWhiteSpace(this.MachineReadableCartID) && (this.MachineReadableCartID != "RFID Code"))
            {
                ScannedTrackingTempValues.MachineReadableCartID = this.MachineReadableCartID;
            }
            else
            {
                ScannedTrackingTempValues.MachineReadableCartID = string.Empty;
            }
            ScannedTrackingTempValues.HumanReadableCartID = this.humanReadableCartID;
            ScannedTrackingTempValues.LinenItemID = this.LinenItemID;

            //written below if condition by Ravi K on 12th Mar 2014 to save the tracked item 
            //barcode value to the temporary location in the database.
            if (!string.IsNullOrEmpty(this.txtItemBarcode.Text))
            {
                ScannedTrackingTempValues.TrackingItemBarcodeID =
                    BL.TrackedLinenItem.GetScanningItemIDByBarcodeValue(this.txtItemBarcode.Text.Trim());
            }
            else if(!string.IsNullOrEmpty(this.scannedTrackItemID))
            {
                ScannedTrackingTempValues.TrackingItemBarcodeID =
                    BL.TrackedLinenItem.GetScanningItemIDByBarcodeValue(this.scannedTrackItemID.Trim());
            }

            //Added by Ravi K to store the Functional Screen location for the Tracked items from which 
            //the items are being scanned on 04th Mar 2014.
            ScannedTrackingTempValues.FunctionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.CleanShipping);
            ScannedTrackingTempValues.ProcessStatus = true;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 2nd Aug 2013
        /// Remarks:Set the Display settings of the controls.
        /// </summary>
        private void SetControlsVisibility()
        {
            this.lblCustomerName.Text = string.Empty;
            this.lblCustomerDivision.Text = string.Empty;
            this.lblTrackedItem.Text = string.Empty;
            this.lblLinenTrackedItemCategory.Text = string.Empty;
            this.lblTrackedItem.Text = string.Empty;
            this.lblBarcodeValue.Text = string.Empty;
            this.lblDriverName.Text = string.Empty;
            this.lblTrackedDated.Text = string.Empty;
            this.txtItemBarcode.Focus();
            this.txtItemBarcode.Text = string.Empty;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 1st Aug 2013
        /// </summary>
        /// <returns></returns>
        private string GetUserName()
        {
            List<User> objUser = new List<User>();
            objUser = BL.User.UserSelect(1);
            try
            {
                DataTable dtUser = Common.ListToDataTable(objUser);
                DataView dvUserFilter = dtUser.DefaultView;
                dvUserFilter.RowFilter = "ID in (" + Convert.ToInt32(TenderCareInformationSystemForm.UserID.ToString()) + ")";
                dtUser = dvUserFilter.ToTable();

                if ((dtUser.Rows.Count > 0) && (dtUser != null))
                {
                    this.driverShortName = dtUser.Rows[0]["Name"].ToString();

                    if (!string.IsNullOrEmpty(this.driverShortName))
                    {
                        string[] splitDriverName = this.driverShortName.Split(' ');

                        if (splitDriverName.Length == 1)
                        {
                            this.driverShortName = splitDriverName[0];
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(splitDriverName[1]))
                            {
                                this.driverShortName = splitDriverName[0] + " " + splitDriverName[1].Substring(0, 1) + ".";
                            }
                            else
                            {
                                this.driverShortName = splitDriverName[0] + " " + splitDriverName[2].Substring(0, 1) + ".";
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {
                objUser.Clear();
            }
            return this.driverShortName;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 23rd Jan 2014
        /// Remarks: 
        /// </summary>
        private void OnViewClick()
        {
            TrackedItemScanDetails objTrackedItemScanDetails = new TrackedItemScanDetails(boScannedTrackedItem);
            boCommon.titleText = this.Text + "\\Tracked Item Scan Details";
            boScannedTrackedItem.customerID = this.trackedCustomerID;
            boScannedTrackedItem.divisionID = this.DivisionID;
            boScannedTrackedItem.linenItemID = this.LinenItemID;
            objTrackedItemScanDetails.ShowDialog();
        }

        /// <summary>
        /// created by: Ravi K      Date: 28th Jan 2014
        /// Remarks: Fetches the details stored in the temporary tables
        ///          to the Actual entries tables for persisting through out the
        ///          application.
        /// </summary>
        private void OnSaveScannedItemMain()
        {
            DataTable dtScannedTrackItemTemp = new DataTable();
            boScannedTrackedItem.customerID = this.TrackedCustomerID;
            boScannedTrackedItem.divisionID = this.DivisionID;
            boScannedTrackedItem.linenItemID = this.LinenItemID;

            //List<CustomerTrackItemDetail> objCustomerTrackedItemTempDetails =
            //   this.dalScannedTrackItem.AddScannedItemTempCollection(boScannedTrackedItem);
            dalScannedTrackItem = new ScannedTrackItemDal();
            dtScannedTrackItemTemp = this.dalScannedTrackItem.
            SelectScannedItemDetailsforView(boScannedTrackedItem.customerID, boScannedTrackedItem.divisionID,
            boScannedTrackedItem.linenItemID, boScannedTrackedItem.locationID, boScannedTrackedItem.functionalLocationID);
            //dtScannedTrackItemTemp = //Classes.Common.ListToDataTable(objCustomerTrackedItemTempDetails);

            if (dtScannedTrackItemTemp != null && dtScannedTrackItemTemp.Rows.Count > 0)
            {
                this.SetValuesforTrackedItemMain(dtScannedTrackItemTemp);
            }
        }

        /// <summary>
        /// created by: Ravi K      Date: 28th Jan 2014
        /// remarks: set the Values to the Main Table for the Scanned Track items
        /// Modified by: Ravi K     Date:04th Mar 2014
        /// Remarks: Added additional field store the form name 
        ///          from which the tracked item is being scanned.
        /// </summary>
        /// <param name="dtScannedTrackItemTemp"></param>
        private void SetValuesforTrackedItemMain(DataTable dtScannedTrackItemTemp)
        {
            dalScannedTrackItem = new ScannedTrackItemDal();

            boScannedTrackedItem.customerID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["CustomerID"]);
            boScannedTrackedItem.divisionID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["CustomerDivisionID"]);
            boScannedTrackedItem.locationID = VC.ToInt32(Classes.Common.GetPCID());
            boScannedTrackedItem.scannedTrackingReference = VC.ToString(BL.TrackedLinenItem.GetMaxScannedTrackingNumber());
            boScannedTrackedItem.itemReceivedDate = DateTime.Now;
            boScannedTrackedItem.userID = VC.ToInt32(TenderCareInformationSystemForm.UserID);
            boScannedTrackedItem.driverID = VC.ToInt32(TenderCareInformationSystemForm.UserID);
            boScannedTrackedItem.machineReadablecartID = VC.ToString(dtScannedTrackItemTemp.Rows[0]["machineReadableCartID"]);
            boScannedTrackedItem.humanReadablecartID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["humanReadableCartID"]);

            boScannedTrackedItem.trackingRefLinenItemIDs = new List<string>();

            if (boScannedTrackedItem != null)
            {
                //Commented as the parameters were changed to LinenItemBO in CleanshippingTRackedItemsScanForm.
                //dalScannedTrackItem.InsertTrackingItem(boScannedTrackedItem);
                int itemRowIndex = 0;
                foreach (DataRow dtScannedItemRow in dtScannedTrackItemTemp.Rows)
                {

                    boScannedTrackedItem.tempTrackingID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["TrackIDSeq"].ToString());
                    boScannedTrackedItem.linenItemID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["LinenItemID"].ToString());
                    boScannedTrackedItem.trackingItemBarcodeID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["TrackingItemBarcodeID"]);
                    boScannedTrackedItem.itemReceivedDate = DateTime.Now;
                    //Added by Ravi K on 04th Mar 2014 to store the form name from which the tracked item is being scanned.
                    boScannedTrackedItem.functionalLocationID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["FunctionalLocationID"]);

                    //Added by Ravi K on 05th Mar 2014 to store the LinenItemID's to fill the Datagrid in CP.
                    string str = VC.ToString(boScannedTrackedItem.scannedTrackingReference);

                    boScannedTrackedItem.trackingRefLinenItemIDs.Add(VC.ToString(boScannedTrackedItem.scannedTrackingReference));
                    //Commented as the parameters were changed to LinenItemBO in CleanshippingTRackedItemsScanForm.
                
                    //if (dalScannedTrackItem.SaveTrackedItemDetail(boScannedTrackedItem))
                    //{
                    //    dalScannedTrackItem.DeleteTrackItemTempDetail(boScannedTrackedItem.tempTrackingID);
                    //}
                    itemRowIndex++;
                }
                //to capture the dialog Result only after the Item is stored to the DB.
                //written by Ravi K on 07th Mar 2014.
                this.trackedDrResult = DialogResult.OK;
            }

        }

        /// <summary>
        /// written by:Ravi K       Date: 07th Mar 2014
        /// Remarks: to get the Items to a string variable to fetch the picked up id's to
        ///          Cart Packer Screen for further processing.
        /// </summary>
        /// <param name="trackedLinenItemsList"></param>
        /// <returns></returns>
        private string GetTrackedLinenItemIds(List<string> trackedLinenItemsList)
        {
            string pickupTrackedIDs = string.Empty;

            if ((trackedLinenItemsList != null) && (trackedLinenItemsList.Count > 0))
            {
                for (int i = 0; i < trackedLinenItemsList.Count; i++)
                {
                    if (string.IsNullOrEmpty(pickupTrackedIDs))
                    {
                        pickupTrackedIDs = Convert.ToString(trackedLinenItemsList[i]);
                    }
                    else
                    {
                        pickupTrackedIDs = pickupTrackedIDs + "','" + Convert.ToString(trackedLinenItemsList[i]);

                    }
                }
            }
            return pickupTrackedIDs;

        }
        #endregion Methods

        #region TextBox Events

        private void txtItemBarcode_TextChanged(object sender, EventArgs e)
        {
            if (((this.txtItemBarcode.Text != " ") || (string.IsNullOrEmpty(this.txtItemBarcode.Text))))
            {
                if (this.txtItemBarcode.Text.Length == 7)
                {
                    if (Classes.Common.IsBarCodeValid(this.txtItemBarcode.Text, Enums.BarcodeEnum.TrackedItemBarcode))
                    {
                        this.scannedTrackItemID = this.txtItemBarcode.Text;
                        this.FetchScannedItemDetails();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Scan Value.!!!\nSupported Fromat is Tnnnnnn",
                            "Invalid Barcode", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //added by Ravi K on 06th Feb 2014 to clear the wrong fromat entered for the scan item.
                        this.txtItemBarcode.Text = string.Empty;
                    }
                }
            }
        }

        private void txtItemBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if ((!((txtItemBarcode.Text == " ") && (!(string.IsNullOrEmpty(this.txtItemBarcode.Text))))))
                {
                    if (txtItemBarcode.Text.Length == 7)
                    {
                        if (e.KeyCode == Keys.Enter)
                        {
                            if (!Classes.Common.IsBarCodeValid(this.txtItemBarcode.Text.Trim(), Enums.BarcodeEnum.TrackedItemBarcode))
                            {
                                Classes.Common.ConfirmMessageOK("Invalid Linen Item Scan Code");
                                this.txtItemBarcode.Text = string.Empty;
                                this.txtItemBarcode.Focus();
                            }
                            else
                            {
                                this.scannedTrackItemID = this.txtItemBarcode.Text;
                                this.FetchScannedItemDetails();
                            }
                        }
                    }
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("Please Enter a Valid Barcode Value");
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        #endregion TextBox Events
    }
}
