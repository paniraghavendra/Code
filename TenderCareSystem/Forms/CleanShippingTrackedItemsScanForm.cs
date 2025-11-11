using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.BO;
using TenderCareSystem.Dal;
using Entities;
using TenderCareSystem.Enums;
using System.Data.Objects;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// Created by: Ravi K      Date: 14th Mar 2014
    /// Remarks: this class performs the activity of fetching the 
    ///          details of the scanned items and, store to a temporary location
    ///          and when the user performs the action of clicking done button , it 
    ///          stores the data to the actual tables in which the values are available for
    ///          reports.
    /// </summary>
    public partial class CleanShippingTrackedItemsScanForm : Form
    {

        #region Variables

        private ScannedTrackingItemsTemp ScannedTrackingTempValues;
        private ScannedTrackedItemBO boScannedTrackedItem = new ScannedTrackedItemBO();
        private ScannedTrackItemDal dalScannedTrackItem = new ScannedTrackItemDal();
        private ScannedTrackingItemsTemp boScannedTrackingItemsInspectionTemp;
        private CommonBO boCommon = new CommonBO();
        LinenItemBO boLinenItem = new LinenItemBO();
        DataTable dtScannedLinenItemDetail;
        private string driverShortName = string.Empty;
        private DialogResult _trackedDrResult;
        private string _trackedLinenItems;
        private TransactionTypeEnum _transactionEnum;
        private TrackedItemsEditor objTrackedItemsEditor;
        private DataTable dtDuplicateTrackingItemDetails;
        //private DiscardsEnum inspectionEnum;
        #endregion Variables

        #region Public Properties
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

        public string trackedLinenItems
        {
            get
            {
                return this._trackedLinenItems;
            }
            set
            {
                this._trackedLinenItems = value;
            }

        }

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
        #endregion Public Properties

        #region Constructors
        public CleanShippingTrackedItemsScanForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Created by: Ravi K      Date: 17th Mar 2014
        /// </summary>
        public CleanShippingTrackedItemsScanForm(string menu, string machineName)
        {
            InitializeComponent();
            this.boCommon.menuName = menu;
            this.boCommon.machineName = machineName;
        }
        #endregion Constructors

        #region Methods
        /// <summary>
        /// Created by: Ravi K      Date:17th Mar 2014
        /// </summary>
        /// <param name="boLinenItemCustomerData"></param>
        public void OnFormLoad(LinenItemBO boLinenItemCustomerData)
        {
            this.FormSettings(boLinenItemCustomerData);
        }

        /// <summary>
        /// Created By: Ravi K      Date: 14th Mar 2014
        /// Remarks: this function fetches the items details on the basis of the 
        /// 		 scanned barcode value and fills the item details allowing the 
        /// 		 user to cross view the complete details of each item scanned.
        /// </summary>
        private void FillScanItemDetails()
        {
            //Written by Ravi K on 1st April 2014 to assign the values of the existing scan item when
            //the item is scanned for the second time.
            if ((this.dtScannedLinenItemDetail != null) && (this.dtScannedLinenItemDetail.Rows.Count > 0))
            {
                this.boLinenItem.boCustomer.customerID = Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"].ToString());
                this.boLinenItem.boCustomer.customerName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["DeliverToName"]);
                this.boLinenItem.boCustomer.boDivision.divisionName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["Division"]);
                this.boLinenItem.boCustomer.boDivision.divisionID =
                    VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["CustomerDivisionID"]));
                this.boLinenItem.boCommon.driverName = this.GetUserName();
                this.boLinenItem.linenCategoryID = VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["LinenItemCategoryID"]));
                this.boLinenItem.linenCategoryName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["CategoryName"]);
                this.boLinenItem.linenItemID = VC.ToInt32(VC.ToString(dtScannedLinenItemDetail.Rows[0]["LinenItemID"]));
                this.boLinenItem.linenItemName = VC.ToString(dtScannedLinenItemDetail.Rows[0]["Name"]);
                this.boLinenItem.scannedTrackItemID = VC.ToString(dtScannedLinenItemDetail.Rows[0]["TrackingItemID"]);
                //Added by Ravi K on 12th May 2014 to fetch the Tracking Linen Item Id to refer to the TI items master list.
                this.boLinenItem.trackingItemBarcodeID = VC.ToInt32(dtScannedLinenItemDetail.Rows[0]["TrackingID"]);

                if (!(string.IsNullOrEmpty(this.boLinenItem.boCustomer.customerName)))
                {
                    this.lblCustomerName.Text = this.boLinenItem.boCustomer.customerName.Trim();
                }

                if ((!(string.IsNullOrEmpty(this.boLinenItem.boCustomer.boDivision.divisionName)))
                    && (string.IsNullOrEmpty(this.lblCustomerDivision.Text)))
                {
                    this.lblCustomerDivision.Text = this.boLinenItem.boCustomer.boDivision.divisionName.Trim();
                }

                if (!(string.IsNullOrEmpty(this.boLinenItem.linenItemName)))
                {
                    this.lblTrackedItem.Text = this.boLinenItem.linenItemName.Trim();
                    this.lblTrackedItem.ForeColor = Color.Yellow;
                }

                //Written the below if condition by Ravi K on 28th Apr 2014 to display the 
                //Duplicate Tracking Item Date.
                this.GetDuplicateTrackingDetails();

                if ((this.dtDuplicateTrackingItemDetails != null) && (this.dtDuplicateTrackingItemDetails.Rows.Count > 0))
                {
                    this.lblTrackedDated.Text =
                        Convert.ToDateTime(dtDuplicateTrackingItemDetails.Rows[0]["ItemReceivedDate"])
                        .ToString("MM/dd/yyyy  HH:mm:ss");
                    this.lblTrackedDated.ForeColor = Color.Yellow;

                }
                else
                {
                    if (this.boLinenItem.trackedDateTime != null)
                    {
                        this.lblTrackedDated.Text = DateTime.Now.ToString("yyyy/MM/dd  HH:mm:ss");
                        this.lblTrackedDated.ForeColor = Color.Yellow;
                    }
                }

                //Added by Ravi K on 21st Apr 2014 to Display the Tracking number on a label.
                if (!string.IsNullOrEmpty(this.txtItemBarcode.Text))
                {
                    this.lblTrackingNumber.Text = this.txtItemBarcode.Text.Trim();
                    this.lblTrackingNumber.ForeColor = Color.Yellow;
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:17th Mar 2014
        /// Remarks: Fetches the Scanned Item Details 
        ///          when the scanned item is identified
        ///          from the Database.
        /// Modified by: Ravi K     Date: 28th Apr 2014
        /// Remarks: Modified the ForeColor for Unknown Tracking # Text from White to RED.
        /// Modified by: Ravi K     Date: 29th Apr 2014
        /// Remarks: Added division ID to pickup the scanned tracking item when appropriate to the selected division.
        /// </summary>
        private void FetchScannedItemDetails()
        {
            //Added the below if condition by Ravi K on 04th Feb 2014 to validate the null value of the 
            //scanned barcode item tag.
            if (!((string.IsNullOrEmpty(this.boLinenItem.scannedTrackItemID)) 
                && (this.boLinenItem.scannedTrackItemID == " ")))
            {

                List<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsSelectAll =
                    new List<Entities.TrackingLinenItemsSelectAllView>();

                //written by Ravi K on 17th Mar 2014 to pass the scanned TrackItemID to the Text box 
                //to retrieve the details of the item being scanned.
                if (!string.IsNullOrEmpty(this.txtItemBarcode.Text))
                {
                    objTrackingLinenItemsSelectAll =
                                 BL.TrackedLinenItem.TrackingItemsSelectByBarcode(this.txtItemBarcode.Text,
                                 this.boLinenItem.boCustomer.boDivision.divisionID);
                }
                else
                {
                    objTrackingLinenItemsSelectAll =
                        BL.TrackedLinenItem.TrackingItemsSelectByBarcode(this.boLinenItem.scannedTrackItemID,
                        this.boLinenItem.boCustomer.boDivision.divisionID);
                }

                //Below if Condition Written by Ravi K on 28th Mar 2014 to capture the functional location Id
                //with respect to the menu locaton from which the scan acitvity form is invoked.
                if (this.boLinenItem.boEnums.customerCallSelectionEnum == CustomerSelectionCallEnum.CleanShipping)
                {
                    //Created by Ravi K on 17th Mar 2014 to validate and display the repetition of items scanned.
                    this.boLinenItem.trackedItemFunctionalLocationID = VC.ToInt32(Enums.CustomerSelectionCallEnum.CleanShipping);
                }
                else if (this.boLinenItem.boEnums.customerCallSelectionEnum == CustomerSelectionCallEnum.SoilReceiving)
                {
                    this.boLinenItem.trackedItemFunctionalLocationID = VC.ToInt32(Enums.CustomerSelectionCallEnum.SoilReceiving);
                }
                //Written by Ravi K on 9th May 2014 to Accomodate the functionallocation to be Inspection
                else if (this.boLinenItem.boEnums.customerCallSelectionEnum == CustomerSelectionCallEnum.Inspection)
                {
                    this.boLinenItem.trackedItemFunctionalLocationID = VC.ToInt32(Enums.CustomerSelectionCallEnum.Inspection);
                }

                this.boLinenItem.trackedItemLocationID = VC.ToInt32(Classes.Common.GetLocationIDbyPCName());
                
                bool isTempTrackedItemUnique = false;
                //Written by Ravi K on 18th Mar 2014 to check if the same barcode value is already scanned.
                isTempTrackedItemUnique =
                    Dal.ScannedTrackItemDal.SelectTrackedItembyLocationFromTemp(this.boLinenItem.trackedItemLocationID,
                   this.boLinenItem.trackedItemFunctionalLocationID, VC.ToString(this.txtItemBarcode.Text));

                if (!isTempTrackedItemUnique)
                {
                    dtScannedLinenItemDetail = new DataTable();

                    if ((this.GetScannedItemDetails(objTrackingLinenItemsSelectAll).Rows.Count > 0)
                        && (objTrackingLinenItemsSelectAll.Count > 0))
                    {
                        //Added by Ravi K on 29th apr 2014 to avoid picking up the item of another division 
                        //when the selected division is different to that of the item division.
                        if ((objTrackingLinenItemsSelectAll != null) && (objTrackingLinenItemsSelectAll.Count > 0))
                        {
                            switch (this.boLinenItem.boEnums.customerCallSelectionEnum)
                            {
                                case CustomerSelectionCallEnum.CleanShipping:
                                    //Added by Ravi K on 17th MAr 2014 to avoid the display of the item 
                                    //details scanned thru barcode.
                                    if (this.boLinenItem.boCustomer.customerID !=
                                        Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"]))
                                    {
                                        Classes.Common.ConfirmMessageOK("Scanned Item belongs to Customer ==> " +
                                       Convert.ToString(this.dtScannedLinenItemDetail.Rows[0]["DeliverToName"]) + "!!");
                                        return;
                                    }
                                    else
                                    {
                                        //Save the scanned Item rt. away after identifying the Scan Item's 
                                        //existence in the Database.
                                        this.FillScanItemDetails();
                                        this.boLinenItem.boEnums.operation = OperationEnum.Create;

                                        //Added if condition by ravi to fill the grid if the item is successfully inserted to
                                        //the temporary table in the Database.
                                        if (this.OnSaveScannedItem())
                                        {
                                            //Added by Ravi K on 21st Apr 2014 to display the tracking number text box empty 
                                            //and leave the focus in the textbox displaying the scanned item tracking number in the
                                            //left side and allow the user to scan new tracking number.
                                            this.lblTrackingNumber.Text = this.txtItemBarcode.Text;
                                            this.lblTrackedItem.ForeColor = Color.Yellow;
                                            this.lblTrackingNumber.Visible = true;
                                            this.txtItemBarcode.Text = string.Empty;
                                            this.txtItemBarcode.Focus();
                                            this.GetSavedTempTrackingItemDetails(boLinenItem);
                                        }
                                    }
                                    break;

                                case CustomerSelectionCallEnum.SoilReceiving:
                                    //Added by Ravi K on 4th Apr 2014 to display the message when a tracking item does not belong to the
                                    //Selected Customer.
                                    if ((this.boLinenItem.boCustomer.customerID != 0) && (this.boLinenItem.boCustomer.customerID !=
                                       Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"])))
                                    {
                                        Classes.Common.ConfirmMessageOK("Scanned Item belongs to Customer ==> " +
                                       Convert.ToString(this.dtScannedLinenItemDetail.Rows[0]["DeliverToName"]) + "!!");
                                        this.txtItemBarcode.Clear();
                                        return;
                                    }
                                    else
                                    {
                                        //Added by Ravi K on 21st Apr 2014 to display the tracking number text box empty 
                                        //and leave the focus in the textbox displaying the scanned item tracking number in the
                                        //left side and allow the user to scan new tracking number.
                                        this.lblTrackingNumber.Text = this.txtItemBarcode.Text;
                                        this.lblTrackingNumber.Visible = true;
                                        this.lblTrackingNumber.ForeColor = Color.Yellow;
                                        this.txtItemBarcode.Text = string.Empty;
                                        this.txtItemBarcode.Focus();
                                        this.lblTrackedDated.ForeColor = Color.Yellow;
                                        this.lblTrackedDated.Text = DateTime.Now.ToString("MM/dd/yyyy  HH:mm:ss");
                                        //Save the scanned Item rt. away after identifying the Scan Item's 
                                        //existence in the Database.
                                        this.FillScanItemDetails();
                                        this.boLinenItem.boEnums.operation = OperationEnum.Create;

                                        //Added if condition by ravi to fill the grid if the item is successfully inserted to
                                        //the temporary table in the Database.
                                        if (this.OnSaveScannedItem())
                                        {
                                            this.GetSavedTempTrackingItemDetails(boLinenItem);
                                        }
                                    }
                                    break;

                                //Added by Ravi K on 09th May 2014 to Fetch the details for Inspection.
                                case CustomerSelectionCallEnum.Inspection:
                                    if ((this.boLinenItem.boCustomer.customerID != 0) && (this.boLinenItem.boCustomer.customerID !=
                                       Convert.ToInt32(dtScannedLinenItemDetail.Rows[0]["CustomerID"])))
                                    {
                                        Classes.Common.ConfirmMessageOK("Scanned Item belongs to Customer ==> " +
                                       Convert.ToString(this.dtScannedLinenItemDetail.Rows[0]["DeliverToName"]) + "!!");
                                        this.txtItemBarcode.Clear();
                                        return;
                                    }
                                    else
                                    {
                                        //Added by Ravi K on 21st Apr 2014 to display the tracking number text box empty 
                                        //and leave the focus in the textbox displaying the scanned item tracking number in the
                                        //left side and allow the user to scan new tracking number.
                                        this.lblTrackingNumber.Text = this.txtItemBarcode.Text;
                                        this.lblTrackingNumber.Visible = true;
                                        this.lblTrackingNumber.ForeColor = Color.Yellow;
                                        this.txtItemBarcode.Text = string.Empty;
                                        this.txtItemBarcode.Focus();
                                        this.lblTrackedDated.ForeColor = Color.Yellow;
                                        this.lblTrackedDated.Text = DateTime.Now.ToString("MM/dd/yyyy  HH:mm:ss");
                                        //Save the scanned Item rt. away after identifying the Scan Item's 
                                        //existence in the Database.
                                        this.FillScanItemDetails();
                                        this.boLinenItem.boEnums.operation = OperationEnum.Create;

                                        //Added if condition by ravi to fill the grid if the item is successfully inserted to
                                        //the temporary table in the Database.
                                        if (this.OnSaveScannedItem())
                                        {
                                            this.GetSavedTempTrackingItemDetails(boLinenItem);
                                        }
                                    }
                                    break;

                                default:
                                    break;
                            }
                        }
                        else
                        {
                            Classes.Common.ConfirmMessageOK("No items for the Selected Division");
                            this.txtItemBarcode.Clear();
                            this.txtItemBarcode.Focus();
                        }
                    }
                    else
                    {
                        this.lblTrackingNumber.Text = this.txtItemBarcode.Text.Trim();
                        this.SetControlsVisibility();
                        this.lblTrackedItem.ForeColor = Color.Red;
                        this.lblTrackedItem.Text = "Unknown Tracking #";
                        this.lblTrackedDated.ForeColor = Color.Red;
                        this.lblTrackingNumber.ForeColor = Color.Red;
                        this.lblTrackedDated.Text = DateTime.Now.ToString("MM/dd/yyyy  HH:mm:ss");
                        this.lblTrackingNumber.Text = this.boLinenItem.scannedTrackItemID.Trim();

                        //Written by Ravi K on 07th May 2014 to display confirmation for an unknown Trackign Number
                        //Identified during scanning.
                        if (MessageBox.Show(this.boLinenItem.scannedTrackItemID.Trim() +
                            " is Unknown!!!\n Clicking OK will Open Editor", "Confirm Unknown Tracking #",
                            MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                        {
                            objTrackedItemsEditor = new TrackedItemsEditor(this.boCommon.menuName, OperationEnum.Create);
                            objTrackedItemsEditor.TrackingItemID = this.boLinenItem.scannedTrackItemID.Trim();
                            objTrackedItemsEditor.CustID = this.boLinenItem.boCustomer.customerID;
                            objTrackedItemsEditor.customerName = this.boLinenItem.boCustomer.customerName;
                            objTrackedItemsEditor.divisionID = this.boLinenItem.boCustomer.boDivision.divisionID;

                            if (objTrackedItemsEditor.ShowDialog() == DialogResult.OK)
                            {
                                this.txtItemBarcode.Text = this.boLinenItem.scannedTrackItemID;
                            }
                            else
                            {
                                //Added by Ravi K on 25th Apr 2014 to display the Unknown Tracking# text in White color.
                                this.lblTrackedItem.ForeColor = Color.Red;
                                this.lblTrackedItem.Text = "Unknown Tracking #";
                                this.lblCustomerDivision.Text = this.boLinenItem.boCustomer.boDivision.divisionName;
                                //Added the below if condition by Ravi k on 12th May 2014 to change the formatting
                                //for the Inspection grid data.
                                if (boLinenItem.boEnums.customerCallSelectionEnum != CustomerSelectionCallEnum.Inspection)
                                {
                                    //Added by Ravi K on 2nd May 2014 to avoid the display of the item fore color in yellow when unknown
                                    //trackign number appears on the interface.
                                    foreach (DataGridViewRow dgvTrackedItemRow in this.dgvTrackedItemsScanned.Rows)
                                    {
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["LinenItemName"].Style.Font
                                             = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["TrackedItemsCount"].Style.Font
                                         = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);

                                        dgvTrackedItemRow.DefaultCellStyle.ForeColor = Color.White;
                                        dgvTrackedItemRow.Selected = false;
                                    }
                                }
                                else
                                {
                                    foreach (DataGridViewRow dgvTrackedItemRow in this.dgvTrackedItemsScanned.Rows)
                                    {
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["LinenItemName"].Style.Font
                                             = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Rewash"].Style.Font
                                         = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Wearout"].Style.Font
                                             = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Abused"].Style.Font
                                         = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                        this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Maintenance"].Style.Font
                                             = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);                                        

                                        dgvTrackedItemRow.DefaultCellStyle.ForeColor = Color.White;
                                        dgvTrackedItemRow.Selected = false;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    //Written  by Ravi K on 1st5 April 2014 to fill the details of the previous scanned items in case of 
                    //existence of duplicate items.
                    if (this.GetScannedItemDetails(objTrackingLinenItemsSelectAll) != null)
                    {
                        this.FillScanItemDetails();
                        this.GetSavedTempTrackingItemDetails(boLinenItem);
                    }
                    //Added by Ravi K on 7th May 2014 to display the duplicate scanned item details in
                    //Green color.
                    this.lblTrackingNumber.ForeColor = Color.Green;
                    this.lblTrackedDated.ForeColor = Color.Green;
                    this.lblTrackedItem.ForeColor = Color.Green;
                    Classes.Common.ConfirmMessageOK("Duplicate Scan");
                    this.txtItemBarcode.Text = string.Empty;
                }
                this.Cursor = Cursors.Default;
            }

        }

        /// <summary>
        /// Created By: Ravi K      Date: 17th Mar 2014
        /// Remarks:
        /// </summary>
        private bool OnSaveScannedItem()
        {
            bool isSave = false;
            switch (this.boLinenItem.boEnums.operation)
            {
                case OperationEnum.Create:
                    //Insert the Item Details of Scanned Item.
                    isSave = this.ScannedItemTempInsert();
                    break;

                case OperationEnum.Update:
                    isSave = this.UpdateRecentScannedInspectionTrackedItem();
                    break;

                default:
                    break;
            }
            return isSave;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 17th Mar 2014
        /// Remarks: Insert the scanned Data against the respective customer
        /// Modified By: Ravi K     Date: 08th May 2014
        /// Remarks: Added additional fields for accepting the WearOut,Abused,
        ///          Rewash, Label Maintenance.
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
                (this.boLinenItem.linenItemID), this.boLinenItem.linenCategoryName,
                VC.ToString(this.boLinenItem.trackedDateTime.ToString("MM/dd/yyyy H:mm")),
                string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return true;
        }

        /// <summary>
        /// Created By: Ravi K      Date:18th Mar 2014
        /// Remarks: set the Scanned values to a temporary table.
        /// Modified by: Ravi K     Date: 04th Mar 2014
        /// Remarks: added the Functional Screen location ID to identify from 
        ///          which form the tracked item is scanned.
        /// </summary>
        private void SetScannedTempValues()
        {
            ScannedTrackingTempValues = new Entities.ScannedTrackingItemsTemp();
            ScannedTrackingTempValues.CustomerID = this.boLinenItem.boCustomer.customerID;
            ScannedTrackingTempValues.CustomerDivisionID = this.boLinenItem.boCustomer.boDivision.divisionID;
            int locationID = VC.ToInt32(Classes.Common.GetLocationIDbyPCName());
            ScannedTrackingTempValues.LocationID = this.boLinenItem.trackedItemLocationID;
            ScannedTrackingTempValues.LinenItemCategoryID = this.boLinenItem.linenCategoryID;
            ScannedTrackingTempValues.ItemReceivedDate = DateTime.Now;
            ScannedTrackingTempValues.UserID = TenderCareInformationSystemForm.UserID;
            ScannedTrackingTempValues.DriverID = TenderCareInformationSystemForm.UserID;

            if (!string.IsNullOrWhiteSpace(this.boLinenItem.boCustomer.boCart.machineReadableCartID)
                && (this.boLinenItem.boCustomer.boCart.machineReadableCartID != "RFID Code"))
            {
                ScannedTrackingTempValues.MachineReadableCartID = this.boLinenItem.boCustomer.boCart.machineReadableCartID;
            }
            else
            {
                ScannedTrackingTempValues.MachineReadableCartID = string.Empty;
            }
            ScannedTrackingTempValues.HumanReadableCartID = this.boLinenItem.boCustomer.boCart.humanReadableCartID;
            ScannedTrackingTempValues.LinenItemID = this.boLinenItem.linenItemID;

            //written below if condition by Ravi K on 18th Mar 2014 to save the tracked item 
            //barcode value to the temporary location in the database.
            if (!string.IsNullOrEmpty(this.txtItemBarcode.Text))
            {
                ScannedTrackingTempValues.TrackingItemBarcodeID =
                    BL.TrackedLinenItem.GetScanningItemIDByBarcodeValue(this.txtItemBarcode.Text.Trim());
            }
            else if (!string.IsNullOrEmpty(this.boLinenItem.scannedTrackItemID))
            {
                ScannedTrackingTempValues.TrackingItemBarcodeID =
                    BL.TrackedLinenItem.GetScanningItemIDByBarcodeValue(this.boLinenItem.scannedTrackItemID.Trim());
            }
            //Writted below switch case by Ravi K  on 28th Mar 2014 to assign the functionalLocationID
            //and store to the DB.
            switch (boLinenItem.boEnums.customerCallSelectionEnum)
            {
                case CustomerSelectionCallEnum.CleanShipping:
                    //Added by Ravi K to store the Functional Screen location for the Tracked items from which 
                    //the items are being scanned on 18th Mar 2014.
                    ScannedTrackingTempValues.FunctionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.CleanShipping);
                    break;

                case CustomerSelectionCallEnum.SoilReceiving:
                    ScannedTrackingTempValues.FunctionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.SoilReceiving);
                    break;

                case CustomerSelectionCallEnum.Inspection:
                    ScannedTrackingTempValues.FunctionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.Inspection);
                    break;

                default:
                    break;
            }
            //Added by ravi to fetch the scanned items details processstatus as boolean when the item is scanned
            // to reflect in the batch status report.
            ScannedTrackingTempValues.ProcessStatus = true;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 17th Mar 2014
        /// Remarks:Set the Display settings of the controls.
        /// Modified by: Ravi K     Date: 26th Mar 2014
        /// Remarks: Added if condition to validate the datagrid and clear the controls text.
        /// </summary>
        private void SetControlsVisibility()
        {
            if ((this.dgvTrackedItemsScanned != null) &&
                (this.dgvTrackedItemsScanned.Rows.Count > 0))
            {
                if (string.IsNullOrEmpty(this.lblCustomerName.Text))
                {
                    this.lblCustomerName.Text = string.Empty;
                    this.lblCustomerDivision.Text = string.Empty;
                }
                this.lblTrackedItem.Text = string.Empty;
                this.lblTrackedDated.Text = string.Empty;
                this.txtItemBarcode.Focus();
                this.txtItemBarcode.Text = string.Empty;
                this.lblTrackingNumber.Text = string.Empty;
            }
            else if (this.boLinenItem.boEnums.customerCallSelectionEnum != CustomerSelectionCallEnum.CleanShipping)
            {
                this.lblCustomerName.Text = string.Empty;
                this.lblCustomerDivision.Text = string.Empty;
                this.lblTrackedItem.Text = string.Empty;
                this.lblTrackedDated.Text = string.Empty;
                this.txtItemBarcode.Focus();
                this.txtItemBarcode.Text = string.Empty;
                this.lblTrackedItem.Visible = true;
                this.lblTrackedDated.Visible = true;
                this.lblTrackingNumber.Visible = true;
                //Added by Ravi K on 2nd May 2014 to avoid clearing the label with the 
                //recetn scanned trackign number.
                //if (string.IsNullOrEmpty(this.lblTrackingNumber.Text))
                //{
                //    this.lblTrackingNumber.Text = string.Empty;
                //}
            }
            else
            {
                this.lblTrackedItem.Text = string.Empty;
                this.lblTrackedDated.Text = string.Empty;
                this.txtItemBarcode.Focus();
                this.txtItemBarcode.Text = string.Empty;
                //this.lblTrackingNumber.Text = string.Empty;
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 17th Mar 2014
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
        /// created by: Ravi K      Date: 17th Mar 2014
        /// Remarks: Fetches the details stored in the temporary tables
        ///          to the Actual entries tables for persisting through out the
        ///          application.
        /// </summary>
        private void OnSaveScannedItemMain()
        {
            DataTable dtScannedTrackItemTemp = new DataTable();
            this.boLinenItem.boCustomer.customerID = this.boLinenItem.boCustomer.customerID;
            this.boLinenItem.boCustomer.boDivision.divisionID = this.boLinenItem.boCustomer.boDivision.divisionID;

            dalScannedTrackItem = new ScannedTrackItemDal();
            dtScannedTrackItemTemp = this.dalScannedTrackItem.
            SelectScannedItemTempDetailsbyLocationInfo(this.boLinenItem.boCustomer.customerID,
            this.boLinenItem.boCustomer.boDivision.divisionID,
            0, this.boLinenItem.trackedItemLocationID,
            this.boLinenItem.trackedItemFunctionalLocationID);

            if (dtScannedTrackItemTemp != null && dtScannedTrackItemTemp.Rows.Count > 0)
            {
                this.SetValuesforTrackedItemMain(dtScannedTrackItemTemp);
            }
        }

        /// <summary>
        /// created by: Ravi K      Date: 18th Mar 2014
        /// remarks: set the Values to the Main Table for the Scanned Track items
        /// Modified by: Ravi K     Date:04th Mar 2014
        /// Remarks: Added additional field store the form name 
        ///          from which the tracked item is being scanned.
        /// </summary>
        /// <param name="dtScannedTrackItemTemp"></param>
        private void SetValuesforTrackedItemMain(DataTable dtScannedTrackItemTemp)
        {
            dalScannedTrackItem = new ScannedTrackItemDal();

            this.boLinenItem.boCustomer.customerID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["CustomerID"]);
            this.boLinenItem.boCustomer.boDivision.divisionID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["CustomerDivisionID"]);
            this.boLinenItem.trackedItemLocationID = VC.ToInt32(Classes.Common.GetPCID());
            this.boLinenItem.scannedTrackingReferenceNumber = VC.ToString(BL.TrackedLinenItem.GetMaxScannedTrackingNumber());
            this.boLinenItem.trackedDateTime = DateTime.Now;
            this.boLinenItem.boCommon.userID = VC.ToInt32(TenderCareInformationSystemForm.UserID);
            this.boLinenItem.boCommon.driverID = VC.ToInt32(TenderCareInformationSystemForm.UserID);
            this.boLinenItem.boCustomer.boCart.machineReadableCartID = VC.ToString(dtScannedTrackItemTemp.Rows[0]["machineReadableCartID"]);
            this.boLinenItem.boCustomer.boCart.humanReadableCartID = VC.ToInt32(dtScannedTrackItemTemp.Rows[0]["humanReadableCartID"]);

            boScannedTrackedItem.trackingRefLinenItemIDs = new List<string>();

            if (boScannedTrackedItem != null)
            {
                dalScannedTrackItem.InsertTrackingItem(boLinenItem);
                int itemRowIndex = 0;
                foreach (DataRow dtScannedItemRow in dtScannedTrackItemTemp.Rows)
                {

                    this.boLinenItem.tempTrackingID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["TrackIDSeq"].ToString());
                    this.boLinenItem.linenItemID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["LinenItemID"].ToString());
                    this.boLinenItem.trackingItemBarcodeID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["TrackingItemBarcodeID"]);
                    this.boLinenItem.trackedDateTime = Convert.ToDateTime(dtScannedTrackItemTemp.Rows[itemRowIndex]["ItemReceivedDate"]);
                    //Added by Ravi K on 18th Mar 2014 to store the form name from which the tracked item is being scanned.
                    this.boLinenItem.trackedItemFunctionalLocationID =
                        VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["FunctionalLocationID"]);

                    this.boLinenItem.linenItemID = VC.ToInt32(dtScannedTrackItemTemp.Rows[itemRowIndex]["LinenItemID"]);
                    
                    //Added by Ravi K on 12th May 2014 to store the Discard Types in the db of Tracked Items Details.
                    if (this.boLinenItem.boEnums.customerCallSelectionEnum == CustomerSelectionCallEnum.Inspection)
                    {
                        if (VC.ToBoolean(dtScannedTrackItemTemp.Rows[itemRowIndex]["Abused"]))
                        {
                            this.boLinenItem.boDiscardtype.abused = true;
                        }
                        else
                        {
                            this.boLinenItem.boDiscardtype.abused = false;
                        }

                        if (VC.ToBoolean(dtScannedTrackItemTemp.Rows[itemRowIndex]["Rewash"]))
                        {
                            this.boLinenItem.boDiscardtype.rewash = true;
                        }
                        else
                        {
                            this.boLinenItem.boDiscardtype.rewash = false;
                        }

                        if (VC.ToBoolean(dtScannedTrackItemTemp.Rows[itemRowIndex]["Wear_Out"]))
                        {
                            this.boLinenItem.boDiscardtype.wearOut = true;
                        }
                        else
                        {
                            this.boLinenItem.boDiscardtype.wearOut = false;
                        }

                        if (VC.ToBoolean(dtScannedTrackItemTemp.Rows[itemRowIndex]["LabelMaintenance"]))
                        {
                            this.boLinenItem.boDiscardtype.labelMaintenance = true;
                        }
                        else
                        {
                            this.boLinenItem.boDiscardtype.labelMaintenance = false;
                        }

                        //Added by Ravi K on 13 th May to Insert the DiscardType Updated Datetime to the 
                        //Tracked Items main table.
                        this.boLinenItem.boDiscardtype.discardTypeUpdateDatetime = 
                            Convert.ToDateTime(dtScannedTrackItemTemp.Rows[itemRowIndex]["DiscardTypeDateTime"]);
                    }
                    //Added by Ravi K on 16th May 2014 to save the status of the recent scanned tracking item.
                    this.boLinenItem.processStatus = true;
                    //Added by Ravi K on 18th Mar 2014 to store the LinenItemID's to fill the Datagrid in CP.
                    string str = VC.ToString(this.boLinenItem.scannedTrackingReferenceNumber);

                    boScannedTrackedItem.trackingRefLinenItemIDs.Add(VC.ToString(this.boLinenItem.scannedTrackingReferenceNumber));

                    if (dalScannedTrackItem.SaveTrackedItemDetail(boLinenItem))
                    {                        
                        dalScannedTrackItem.DeleteTrackItemTempDetail(this.boLinenItem.tempTrackingID);
                    }


                    itemRowIndex++;
                }
                //to capture the dialog Result only after the Item is stored to the DB.
                //written by Ravi K on 18th Mar 2014.
                this.trackedDrResult = DialogResult.OK;
            }

        }

        /// <summary>
        /// written by:Ravi K       Date: 18th Mar 2014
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

        /// <summary>
        /// Created by: Ravi K      Date: 19th Mar 2014
        /// Remarks: Includes functionality to width and visibility for the grid columns.
        /// </summary>
        private void SetGrid()
        {
            this.SetdgvTrackedItemsScannedColumnWidth();
            this.SetdgvTrackedItemsScannedColumnVisibility();
        }

        /// <summary>
        /// Created by: Ravi K      Date:19th Mar 2014
        /// Remarks: Sets the Column Width of the Grid to display the items and the respective counts
        ///          of the scanned tracked items.
        /// </summary>
        private void SetdgvTrackedItemsScannedColumnWidth()
        {
            //Written the below switch statement by Ravi K on 09th May 2014
            //to alter the column width as per the different process selection 
            //have different columns fetched to the grid.
            switch (this.boLinenItem.boEnums.customerCallSelectionEnum)
            {
                case CustomerSelectionCallEnum.CleanShipping:
                case CustomerSelectionCallEnum.SoilReceiving:
                    this.dgvTrackedItemsScanned.Columns["TrackedItemsCount"].Width =
                                   ((this.dgvTrackedItemsScanned.Width * 10) / 100);
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].Width =
                        ((this.dgvTrackedItemsScanned.Width * 35) / 100);
                    break;

                case CustomerSelectionCallEnum.Inspection:
                    this.dgvTrackedItemsScanned.Columns["LinenItemName"].Width =
                       ((this.dgvTrackedItemsScanned.Width * 33) / 100);
                    this.dgvTrackedItemsScanned.Columns["Rewash"].Width =
                       ((this.dgvTrackedItemsScanned.Width * 13) / 100);
                    this.dgvTrackedItemsScanned.Columns["WearOut"].Width =
                       ((this.dgvTrackedItemsScanned.Width * 13) / 100);
                    this.dgvTrackedItemsScanned.Columns["Maintenance"].Width =
                       ((this.dgvTrackedItemsScanned.Width * 13) / 100);
                    this.dgvTrackedItemsScanned.Columns["Abused"].Width =
                       ((this.dgvTrackedItemsScanned.Width * 13) / 100);
                    this.dgvTrackedItemsScanned.Columns["Total"].Width =
                      ((this.dgvTrackedItemsScanned.Width * 13) / 100);
                    break;

                default:
                    break;

            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 19th Mar 2014
        /// REmarks:Sets the Column Visibility status for the columns being displayed 
        ///          for the scanned tracked items.
        /// Modified by: Ravi K     Date: 23rd Apr 2014
        /// Remarks: Increased the Column Width to display the item name to the full.
        /// </summary>
        private void SetdgvTrackedItemsScannedColumnVisibility()
        {
            try
            {
                //Written the below switch statement by Ravi K on 09th May 2014
                //to alter the column width as per the different process selection 
                //have different columns fetched to the grid.
                switch (this.boLinenItem.boEnums.customerCallSelectionEnum)
                {
                    case CustomerSelectionCallEnum.CleanShipping:
                    case CustomerSelectionCallEnum.SoilReceiving:
                        this.dgvTrackedItemsScanned.Columns["CustomerID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["DeliverToName"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["Division"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["LocationID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["LinenItemCategoryID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["ItemReceivedDate"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["UserID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["Name"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["DriverID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["DriverName"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["MachineReadableCartID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["HumanReadableCartID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["LinenItemID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["FunctionalLocationID"].Visible = false;

                        //Change the Display Index for the Displaying columns.
                        this.dgvTrackedItemsScanned.Columns["LinenItemID"].DisplayIndex = 0;
                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].DisplayIndex = 1;
                        this.dgvTrackedItemsScanned.Columns["TrackedItemsCount"].DisplayIndex = 2;
                        this.dgvTrackedItemsScanned.Columns["deleteImage"].DisplayIndex = 3;


                        //Column Header Text
                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].HeaderText = "Tracked Item";
                        this.dgvTrackedItemsScanned.Columns["TrackedItemsCount"].HeaderText = "Qty.";

                        //Display Alignment.
                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleLeft;
                        this.dgvTrackedItemsScanned.Columns["TrackedItemsCount"].DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;

                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].HeaderCell.Style.Alignment =
                            DataGridViewContentAlignment.MiddleLeft;
                        this.dgvTrackedItemsScanned.Columns["TrackedItemsCount"].HeaderCell.Style.Alignment =
                            DataGridViewContentAlignment.MiddleRight;

                        foreach (DataGridViewRow dgvTrackedItemRow in this.dgvTrackedItemsScanned.Rows)
                        {
                            //Added Additional If condition as there is a chance for repetition of Item Name
                            //while changing the forecolor for an item scanned recently. so considered Date Time as well
                            //by Ravi K on 22nd Apr 2014.
                            if ((VC.ToString(dgvTrackedItemRow.Cells["LinenItemName"].Value) == this.lblTrackedItem.Text))
                            {
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["LinenItemName"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["TrackedItemsCount"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                //Added by Ravi K on 21st Apr 2014 to show the item just scanned in yellow color.
                                dgvTrackedItemRow.DefaultCellStyle.ForeColor = Color.Yellow;
                                dgvTrackedItemRow.Selected = false;
                            }
                        }

                        break;

                    case CustomerSelectionCallEnum.Inspection:
                        this.dgvTrackedItemsScanned.Columns["LinenItemID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["LinenItemCategoryID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["LocationID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["FunctionalLocationID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["CustomerID"].Visible = false;
                        this.dgvTrackedItemsScanned.Columns["CustomerDivisionID"].Visible = false;

                        //Change the Display Index for the Displaying columns.
                        this.dgvTrackedItemsScanned.Columns["LinenItemID"].DisplayIndex = 0;
                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].DisplayIndex = 1;
                        this.dgvTrackedItemsScanned.Columns["Rewash"].DisplayIndex = 2;
                        this.dgvTrackedItemsScanned.Columns["WearOut"].DisplayIndex = 3;
                        this.dgvTrackedItemsScanned.Columns["Abused"].DisplayIndex = 4;
                        this.dgvTrackedItemsScanned.Columns["Maintenance"].DisplayIndex = 5;
                        this.dgvTrackedItemsScanned.Columns["Total"].DisplayIndex = 6;

                        this.dgvTrackedItemsScanned.ColumnHeadersVisible = false;
                        //Column Header Text
                        this.dgvTrackedItemsScanned.Columns["LinenItemName"].HeaderText = "Tracked Item";

                        foreach (DataGridViewRow dgvTrackedItemRow in this.dgvTrackedItemsScanned.Rows)
                        {                            
                            if ((VC.ToString(dgvTrackedItemRow.Cells["LinenItemName"].Value) == this.lblTrackedItem.Text))
                            {
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["LinenItemName"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Rewash"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["WearOut"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Abused"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Maintenance"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                this.dgvTrackedItemsScanned.Rows[dgvTrackedItemRow.Index].Cells["Total"].Style.Font
                                 = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
                                dgvTrackedItemRow.DefaultCellStyle.ForeColor = Color.Yellow;
                                dgvTrackedItemRow.Selected = false;
                            }
                        }
                        break;

                    default:
                        break;
                }
                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created: Ravi K         Date: 21st Mar 2014
        /// Remarks: Function gets the temp TRacking Item Details.
        /// </summary>
        /// <param name="boLinenItem"></param>
        private void GetSavedTempTrackingItemDetails(LinenItemBO boLinenItem)
        {
            try
            {
                //Added by Ravi K to fill the Grid with the Counts for each Linen item
                //scanned thru tracked Item scan activity form on 18th Mar 2014
                dalScannedTrackItem = new ScannedTrackItemDal();
                DataTable dtScannedTrackItemDetail = new DataTable();

                if ((boLinenItem.boCustomer.customerID != 0) &&
                    (boLinenItem.boCustomer.boDivision.divisionID != 0))
                {
                    //written switch case by Ravi K on 09th May 2014 to fetch the
                    //data fromt he db for Inspection, CleanShipping and SoilReceiving.
                    switch (boLinenItem.boEnums.customerCallSelectionEnum)
                    {
                        case CustomerSelectionCallEnum.CleanShipping:
                        case CustomerSelectionCallEnum.SoilReceiving:

                            dtScannedTrackItemDetail = this.dalScannedTrackItem.
                                SelectScannedItemDetailsforView(boLinenItem.boCustomer.customerID,
                                boLinenItem.boCustomer.boDivision.divisionID,
                                0, boLinenItem.trackedItemLocationID
                                , boLinenItem.trackedItemFunctionalLocationID);
                            break;

                        case CustomerSelectionCallEnum.Inspection:

                            dtScannedTrackItemDetail = this.dalScannedTrackItem.
                                SelectScannedItemInspectionDetailsforView(boLinenItem.boCustomer.customerID,
                                boLinenItem.boCustomer.boDivision.divisionID,
                                0, boLinenItem.trackedItemLocationID
                                , boLinenItem.trackedItemFunctionalLocationID);
                            break;

                        default:
                            break;
                    }

                    if ((dtScannedTrackItemDetail != null) && (dtScannedTrackItemDetail.Rows.Count > 0))
                    {
                        //written by Ravi K on 21st Mar 2014 to avoid appending of new linen after scanning 
                        // the second item tracking number.
                        if (this.dgvTrackedItemsScanned.DataSource == null)
                        {
                            this.dgvTrackedItemsScanned.DataSource = dtScannedTrackItemDetail;
                        }
                        else
                        {
                            this.dgvTrackedItemsScanned.DataSource = null;
                            this.dgvTrackedItemsScanned.DataSource = dtScannedTrackItemDetail;
                        }

                        if ((this.dgvTrackedItemsScanned.DataSource != null)
                            && (this.dgvTrackedItemsScanned.Rows.Count > 0))
                        {
                            foreach (DataRow dRowScannedItemDetail in dtScannedTrackItemDetail.Rows)
                            {
                                if (this.boLinenItem.linenItemID == VC.ToInt32(dRowScannedItemDetail["LinenItemID"]))
                                {
                                    //Added by Ravi K on 09th May 2014 to avoid refilling the customer Details for 
                                    //inspection as the details are already filled in the controls.
                                    switch (this.boLinenItem.boEnums.customerCallSelectionEnum)
                                    {
                                        case CustomerSelectionCallEnum.CleanShipping:
                                        case CustomerSelectionCallEnum.SoilReceiving:
                                            this.lblCustomerName.Text = VC.ToString(dRowScannedItemDetail["DeliverToName"]);
                                            this.lblTrackedItem.Text = VC.ToString(dRowScannedItemDetail["LinenItemName"]);
                                            this.lblCustomerDivision.Text = VC.ToString(dRowScannedItemDetail["Division"]).Replace("&", "&&");
                                            break;

                                        default:
                                            break;
                                    }
                                }

                                //changed by Ravi K on 22nd Apr 2014 to Display the Date Time for the Tracked Item Received Date.
                                if (string.IsNullOrEmpty(this.lblTrackedDated.Text))
                                {
                                    this.lblTrackedDated.Text =
                                        Convert.ToString(DateTime.Parse(Convert.ToString(
                                        dRowScannedItemDetail["ItemReceivedDate"])).ToString("MM/dd/yyyy HH:mm"));
                                }
                            }
                            this.SetGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Ravi K.    Date : 21st MAr 2014
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Tracked Items";
            objEventLog.OperationType = "Create for Process";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                //    " OutoingCleanNumber - " + this.outgoingCleanNumber + " " +
                //    " Customer - " + this.btnSelectCustomer.Text.Trim() + " " +
                //    " Division - " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                //    " Cart ID# - " + this.txtCartID.Text.Trim() + " " +
                //    " Gross wt. - " + this.lblGrossNumber.Text.Trim() + " " +
                //    " Tare wt. - " + this.lblTareNumber.Text.Trim() + " " +
                //    " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                //    " Cart color - " + this.lblCartColor.Text.Trim() + " " +
                //    " Item ID - " + this.linenItemID + " " +
                " Item Name - " + this.boLinenItem.linenItemName;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Written by: Ravi K          Date:21st Mar 2014
        /// Remarks: functionality removes the selected row from the grid 
        ///          for the scanned tracked items.
        /// </summary>
        /// <param name="p"></param>
        private void OnScannedTrackedItemsDataGridViewCellContentClick(int colIndex)
        {
            if (this.dgvTrackedItemsScanned.SelectedRows.Count > 0)
            {
                int selectedIndex = this.dgvTrackedItemsScanned.SelectedRows[0].Index;

                if (this.dgvTrackedItemsScanned.Rows[selectedIndex].Selected)
                {
                    //Written by RAvi K on 21st Mar 2014 to pickup the location and functional location
                    //values from the grid columns.
                    int itemID = VC.ToInt32(this.dgvTrackedItemsScanned.Rows[selectedIndex].
                        Cells["LinenItemID"].Value);
                    int locationID = VC.ToInt32(this.dgvTrackedItemsScanned.Rows[selectedIndex].
                        Cells["LocationID"].Value);
                    int functionalLocationID = VC.ToInt32(this.dgvTrackedItemsScanned.Rows[selectedIndex].
                        Cells["FunctionalLocationID"].Value);

                    //changed the colIndex value in the case statement ot 12 as per the new columns added int 
                    switch (colIndex)
                    {
                        case 0:
                            if (itemID != 0)
                            {
                                if (MessageBox.Show("Delete Tracked Item "
                                    + this.dgvTrackedItemsScanned.Rows[selectedIndex].Cells["LinenItemName"].Value + "?",
                                    "Delete Tracked Item",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                {
                                    dalScannedTrackItem.DeleteTrackItemTempDetailbyItemIDandLocation
                                        (itemID, locationID, functionalLocationID);
                                    this.dgvTrackedItemsScanned.Rows.RemoveAt(selectedIndex);

                                    //Added by Ravi K on 26th Mar 2014 to clear the control display when there 
                                    //exists no rows in the datagrid.
                                    if (this.dgvTrackedItemsScanned.Rows.Count == 0)
                                    {
                                        this.SetControlsVisibility();
                                    }
                                }
                            }
                            break;

                        default:
                            break;
                    }
                }

                //written by Ravi K on 13th Mar 2014 to display the Tracked Item details when the cell in the CP is 
                //clicked and it is a tracked Item
                if (this.dgvTrackedItemsScanned.Rows.Count > 0)
                {
                    this.CallTrackedItemsDisplayForm();
                }

                return;
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 25th Mar 2014
        /// Remarks: function retrieves the selected Items Tracked Item
        ///          Details and displays the in a addtional window.
        /// </summary>
        private void CallTrackedItemsDisplayForm()
        {
            if ((this.dgvTrackedItemsScanned != null) && (this.dgvTrackedItemsScanned.Rows.Count > 0))
            {
                BO.ScannedTrackedItemBO boScannedTrackedItem = new BO.ScannedTrackedItemBO();

                TrackedItemScanDetails objTrackedItemScanDetails = new TrackedItemScanDetails(boScannedTrackedItem);
                //Modified by Ravi K on 25th MAr 2014 to capture the item details to display the details of the scanned
                //linen items.
                boScannedTrackedItem.customerID = VC.ToInt32(this.dgvTrackedItemsScanned
                    .Rows[this.dgvTrackedItemsScanned.SelectedRows[0].Index].Cells["CustomerID"].Value);
                boScannedTrackedItem.divisionID = VC.ToInt32(this.dgvTrackedItemsScanned
                    .Rows[this.dgvTrackedItemsScanned.SelectedRows[0].Index].Cells["CustomerDivisionID"].Value);
                boScannedTrackedItem.linenItemID = VC.ToInt32(this.dgvTrackedItemsScanned
                    .Rows[this.dgvTrackedItemsScanned.SelectedRows[0].Index].Cells["LinenItemID"].Value);
                boScannedTrackedItem.functionalLocationID = VC.ToInt32(this.dgvTrackedItemsScanned
                    .Rows[this.dgvTrackedItemsScanned.SelectedRows[0].Index].Cells["FunctionalLocationID"].Value);
                //    Convert.ToString(this.dgvTrackedItemsScanned.Rows[this.dgvTrackedItemsScanned.SelectedRows[0].Index]
                //    .Cells["TrackedItemRefNumber"].Value);
                boScannedTrackedItem.locationID = VC.ToInt32(Classes.Common.GetPCID());
                //boScannedTrackedItem.transactionEnum = TransactionTypeEnum.CartPacker;

                objTrackedItemScanDetails.ShowDialog();
                //Added by Ravi K on 3rd Apr 2014 to bring the focus to the Textbox.
                this.txtItemBarcode.Focus();
                //Added by ravi K on 28th Apr 2014 to Set the Display of the 
                //Tracked item in the grid in yellow text after closing the tracking Item Details
                //Form.
                SetdgvTrackedItemsScannedColumnVisibility();
            }

        }

        /// <summary>
        /// written by: Ravi K  Date: 27th Mar 2014
        /// Remarks: Change the form properties 
        /// </summary>
        private void FormSettings(LinenItemBO boLinenItemCustomerData)
        {
            this.StartPosition = FormStartPosition.CenterParent;
            switch (boLinenItemCustomerData.boEnums.customerCallSelectionEnum)
            {
                case CustomerSelectionCallEnum.CleanShipping:
                    this.Text = Classes.Common.FormCaption(boLinenItemCustomerData.boCommon.titleText + "\\" + this.Text);

                    if (boLinenItemCustomerData != null)
                    {
                        if (!string.IsNullOrEmpty(VC.ToString(boLinenItemCustomerData.boCustomer.customerID)))
                        {
                            this.boLinenItem.boCustomer.customerID = boLinenItemCustomerData.boCustomer.customerID;
                            this.boLinenItem.boCustomer.customerName = boLinenItemCustomerData.boCustomer.customerName;
                            this.boLinenItem.boCustomer.boDivision.divisionID = boLinenItemCustomerData.boCustomer.boDivision.divisionID;
                            this.lblCustomerName.Text = boLinenItemCustomerData.boCustomer.customerName.Trim();
                            this.lblCustomerDivision.Text = boLinenItemCustomerData.boCustomer.boDivision.divisionName.Trim();
                            this.boLinenItem.boCustomer.boCart.humanReadableCartID =
                                boLinenItemCustomerData.boCustomer.boCart.humanReadableCartID;
                        }
                    }
                    //written by Ravi K on 07th Apr 2014 to avoid the display of customerSelectionbutton when the form is opened thru
                    //Clean Shipping.
                    this.btnSelectCustomer.Visible = false;
                    this.boLinenItem.boEnums.customerCallSelectionEnum = boLinenItemCustomerData.boEnums.customerCallSelectionEnum;
                    //Written by Ravi K on 08th May 2014 to resize the grid when there are no buttons being displayed 
                    //as displayed for the inspection.
                    this.dgvTrackedItemsScanned.Size = new System.Drawing.Size(780, 368);
                    break;

                case CustomerSelectionCallEnum.SoilReceiving:
                    this.Text = Classes.Common.FormCaption(boLinenItemCustomerData.boCommon.titleText + "\\" + "Soil Receiving Tracked Items");
                    this.grpBoxItemGrid.Text = "Soil Receiving";
                    this.boLinenItem.boEnums.customerCallSelectionEnum = boLinenItemCustomerData.boEnums.customerCallSelectionEnum;
                    this.txtItemBarcode.Enabled = false;
                    //written by Ravi K on 07th Apr 2014 to display of customerSelectionbutton when the form is opened thru
                    //Clean Shipping.
                    this.btnSelectCustomer.Visible = true;
                    //Written by Ravi K on 08th May 2014 to resize the grid when there are no buttons being displayed 
                    //as displayed for the inspection.
                    this.dgvTrackedItemsScanned.Size = new System.Drawing.Size(780, 368);
                    break;

                case CustomerSelectionCallEnum.Inspection:
                    this.Text = Classes.Common.FormCaption(boLinenItemCustomerData.boCommon.titleText + "\\" + "Inspection");
                    this.grpBoxItemGrid.Text = "Inspection";
                    this.boLinenItem.boEnums.customerCallSelectionEnum = boLinenItemCustomerData.boEnums.customerCallSelectionEnum;
                    //written by Ravi K on 07th Apr 2014 to avoid the display of customerSelectionbutton when the form is opened thru
                    //Clean Shipping.
                    // this.btnSelectCustomer.Visible = true;
                    //this.btnDone.Location = new Point(539, 3);
                    //Written by Ravi K on 08th May 2014 to resize the grid when there are no buttons being displayed 
                    //as displayed for the inspection.
                    //this.dgvTrackedItemsScanned.Size = new System.Drawing.Size(780, 330);
                    this.pnlInspection.Visible = true;
                    this.txtItemBarcode.Enabled = false;
                    this.Width = 865;
                    this.grpBoxItemGrid.Width = 835;
                    this.dgvTrackedItemsScanned.Width = 827;
                    this.pnlInspection.Width = 590;
                    this.lbltotal.Width = 75;
                    this.btnDone.Location = new Point(625, 117);
                    this.txtItemBarcode.Location = new Point(335,124);
                    break;
            }
        }

        /// <summary>
        /// Created By: Ravi K          Date:01st April 2014
        /// Remarks: Gets the Scanned TRacking Items when an item is scanned and validating the existing of duplicate
        ///          and in case of existence of duplicate, it will pickup the details and will display the same in the 
        ///          scanned activity grid. this also fills the item in case of non existence of previous scanned items.
        /// </summary>
        /// <param name="objTrackingLinenItemsSelectAll"></param>
        /// <returns></returns>
        private DataTable GetScannedItemDetails(List<Entities.TrackingLinenItemsSelectAllView> objTrackingLinenItemsSelectAll)
        {
            dtScannedLinenItemDetail = new DataTable();

            if ((objTrackingLinenItemsSelectAll != null) && (objTrackingLinenItemsSelectAll.Count > 0))
            {
                dtScannedLinenItemDetail = Classes.Common.ListToDataTable(objTrackingLinenItemsSelectAll);

                if ((dtScannedLinenItemDetail != null) && (dtScannedLinenItemDetail.Rows.Count > 0))
                {
                    //Added by Ravi K on 17th Mar 2014 for converting the Datetime to Military Format
                    int trackingLinenItemRowCount = 0;

                    foreach (DataRow dtTrackLinenItemRow in dtScannedLinenItemDetail.Rows)
                    {
                        string itemCreatedDate = dtTrackLinenItemRow["CreatedDate"].ToString();
                        dtScannedLinenItemDetail.Rows[trackingLinenItemRowCount]["CreatedDate"] =
                            Common.ConvertToMilitary(itemCreatedDate);
                        dtScannedLinenItemDetail.AcceptChanges();

                        trackingLinenItemRowCount++;
                    }
                }
            }

            return dtScannedLinenItemDetail;
        }

        /// <summary>
        /// Function opens select form to select division
        /// Created By : Ravi K        Date : 7th Apr 2014
        /// </summary>
        private void OnSelectCustomerClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                    , this.boLinenItem.boCommon.menuName, 1);

            if (this.btnSelectCustomer.Visible)
            {
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.boLinenItem.boCustomer.customerID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    //Added by RAvi K on 21st April 2014 to Display the Customer NAme in TI Editor when opened thru
                    //Scan activity Form.
                    this.boLinenItem.boCustomer.customerName = this.btnSelectCustomer.Text.Trim();
                    this.lblCustomerName.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    this.GetCustomerDivision();
                    this.txtItemBarcode.Enabled = true;
                    this.txtItemBarcode.Focus();
                }
            }

        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Ravi K.       Date : 21-Apr-2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
               this.boLinenItem.boCustomer.customerID);

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
                dtCustDiv.Columns.Add("Division");

                foreach (DataRow dtRow in dtCustDiv.Rows)
                {
                    dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(dtRow["CustomerDivisionID"]));
                }

                if (dtCustDiv.Rows.Count > 1)
                {
                    DataView dvFilter = dtCustDiv.DefaultView;
                    dvFilter.RowFilter = "Division = 'F&B'";
                    dtCustDiv = dvFilter.ToTable();
                }

                if (dtCustDiv.Rows.Count == 1)
                {
                    this.boLinenItem.boCustomer.boDivision.divisionID = VC.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                    this.lblCustomerDivision.Text = VC.ToString(dtCustDiv.Rows[0]["Division"]).
                        ToString().Replace("&", "&&");
                    this.boLinenItem.boCustomer.boDivision.divisionName =
                        VC.ToString(dtCustDiv.Rows[0]["Division"]).ToString().Replace("&", "&&");
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:28th Apr 2014
        /// Remarks: Function gets the duplicated item details to 
        ///          display the controls before displaying the Duplicate Scan Message.
        /// </summary>
        /// <returns></returns>
        private DataTable GetDuplicateTrackingDetails()
        {
            dtDuplicateTrackingItemDetails = new DataTable();
            dtDuplicateTrackingItemDetails =
            Dal.ScannedTrackItemDal.SelectDuplicateTrackedItembyLocationFromTemp(this.boLinenItem.trackedItemLocationID,
                   this.boLinenItem.trackedItemFunctionalLocationID, VC.ToString(this.txtItemBarcode.Text));
            return dtDuplicateTrackingItemDetails;
        }

        /// <summary>
        /// Written By: Ravi K          Date: 09th May 2014
        /// Remarks: Updates the Scanned Tracked Item as Rewash,Abused,WearOut,Label Maintenance.
        /// </summary>
        /// <returns></returns>
        private bool UpdateRecentScannedInspectionTrackedItem()
        {
            bool isTrackedItemUpdated = false;
            this.SetTrackedItemsInspectionValues();
            isTrackedItemUpdated = Dal.ScannedTrackItemDal.UpdateRecentScannedInspectionItem(boScannedTrackingItemsInspectionTemp);
            return isTrackedItemUpdated;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 09th May 2014
        /// Set Values to be updated for Rewash,Wearout,Abused, Label Maintenance.
        /// </summary>
        private void SetTrackedItemsInspectionValues()
        {
            boScannedTrackingItemsInspectionTemp = new Entities.ScannedTrackingItemsTemp();
            switch (this.boLinenItem.boEnums.discardsEnum)
            {
                case DiscardsEnum.Abused:
                    boScannedTrackingItemsInspectionTemp.Abused = true;
                    break;

                case DiscardsEnum.Rewash:
                    boScannedTrackingItemsInspectionTemp.Rewash = true;
                    break;
                
                case DiscardsEnum.WearOut:
                    boScannedTrackingItemsInspectionTemp.Wear_Out = true;
                    break;

                case DiscardsEnum.LabelMaintenance:
                    boScannedTrackingItemsInspectionTemp.LabelMaintenance = true;
                    break;

                default:
                    break;
            }
            
            boScannedTrackingItemsInspectionTemp.CustomerID = boLinenItem.boCustomer.customerID;
            boScannedTrackingItemsInspectionTemp.CustomerDivisionID = boLinenItem.boCustomer.boDivision.divisionID;
            boScannedTrackingItemsInspectionTemp.LocationID = boLinenItem.trackedItemLocationID;
            boScannedTrackingItemsInspectionTemp.FunctionalLocationID = boLinenItem.trackedItemFunctionalLocationID;
            //Added by Ravi K on 13th May 2014 to update the DiscardType Status updated Datetime.
            boScannedTrackingItemsInspectionTemp.DiscardTypeDateTime = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
            if (this.boLinenItem.trackingItemBarcodeID != 0)
            {
                boScannedTrackingItemsInspectionTemp.TrackingItemBarcodeID = boLinenItem.trackingItemBarcodeID;
            }
            else
            {
                this.InsertEventlog("No BarcodeId Identified to write the Inspection values to the DB.");
            }
        }
        #endregion Methods

        #region TextBox Events

        private void txtItemBarcode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (((this.txtItemBarcode.Text != " ") || (string.IsNullOrEmpty(this.txtItemBarcode.Text))))
                {
                    if (this.txtItemBarcode.Text.Length == 7)
                    {
                        if (Classes.Common.IsBarCodeValid(this.txtItemBarcode.Text, Enums.BarcodeEnum.TrackedItemBarcode))
                        {
                            this.boLinenItem.scannedTrackItemID = this.txtItemBarcode.Text;
                            this.FetchScannedItemDetails();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Scan Value.!!!\nSupported Format is Tnnnnnn",
                                "Invalid Barcode", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //added by Ravi K on 17th Mar 2014 to clear the wrong format entered for the scan item.
                            this.txtItemBarcode.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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
                                this.boLinenItem.scannedTrackItemID = this.txtItemBarcode.Text;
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

        #region FormEvents

        private void CleanShippingTrackedItemsScanForm_Load(object sender, EventArgs e)
        {
            //this.FormSettings();
            this.Location = new Point(220, 0);
            this.SetControlsVisibility();
            this.txtItemBarcode.Focus();
        }

        #endregion FormEvents

        #region Button Events

        private void btnDone_Click(object sender, EventArgs e)
        {
            try
            {
                //written by Ravi K to avoid the save functionality to occur 
                //when there is no item bein g scanned for processing thru TI.
                if ((!(string.IsNullOrEmpty(this.lblCustomerName.Text)))
                    && (this.dgvTrackedItemsScanned.Rows.Count > 0))
                {
                    OnSaveScannedItemMain();

                    //Written Switch Case by Ravi K on 28th Mar 2014 to avoid the focus to be taken to 
                    //Cart Packer when the Menu Option selected is Soil Receiving\Tracked Items.
                    switch (this.boLinenItem.boEnums.customerCallSelectionEnum)
                    {
                        case CustomerSelectionCallEnum.CleanShipping:
                            this.trackedLinenItems =
                        Convert.ToString(this.GetTrackedLinenItemIds(boScannedTrackedItem.trackingRefLinenItemIDs));
                            this.Text = this.Text.Replace("TCIS - Production\\Cart Packer[Create]\\Tracked Item",
                                                    "TCIS - Production\\Cart Packer[Create]");
                            this.transactionEnum = Enums.TransactionTypeEnum.TrackedItem;
                            this.Close();
                            break;

                        case CustomerSelectionCallEnum.SoilReceiving:
                        case CustomerSelectionCallEnum.Inspection:
                            this.Close();
                            break;

                        default:
                            break;
                    }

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

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {

                this.OnSelectCustomerClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnRewash_Click(object sender, EventArgs e)
        {
            try
            {
                this.boLinenItem.boEnums.operation = OperationEnum.Update;
                this.boLinenItem.boEnums.discardsEnum = DiscardsEnum.Rewash;
                this.OnSaveScannedItem();
                this.GetSavedTempTrackingItemDetails(boLinenItem);
                Classes.Common.ConfirmMessageOK("Tracked Item Updated successfully!!!");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.txtItemBarcode.Focus();
            }
        }
        
        private void btnWearOut_Click(object sender, EventArgs e)
        {
            try
            {
                this.boLinenItem.boEnums.operation = OperationEnum.Update;
                this.boLinenItem.boEnums.discardsEnum = DiscardsEnum.WearOut;
                this.OnSaveScannedItem();
                this.GetSavedTempTrackingItemDetails(boLinenItem);
                Classes.Common.ConfirmMessageOK("Tracked Item Updated successfully!!!");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.txtItemBarcode.Focus();
            }
        } 
        
        private void btnAbused_Click(object sender, EventArgs e)
        {
            try
            {
                this.boLinenItem.boEnums.operation = OperationEnum.Update;
                this.boLinenItem.boEnums.discardsEnum = DiscardsEnum.Abused;
                this.OnSaveScannedItem();
                this.GetSavedTempTrackingItemDetails(boLinenItem);
                Classes.Common.ConfirmMessageOK("Tracked Item Updated successfully!!!");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.txtItemBarcode.Focus();
            }
        }
        
        private void btnLabelMaintenance_Click(object sender, EventArgs e)
        {
            try
            {
                this.boLinenItem.boEnums.operation = OperationEnum.Update;
                this.boLinenItem.boEnums.discardsEnum = DiscardsEnum.LabelMaintenance;
                this.OnSaveScannedItem();
                this.GetSavedTempTrackingItemDetails(boLinenItem);
                Classes.Common.ConfirmMessageOK("Tracked Item Updated successfully!!!");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.txtItemBarcode.Focus();
            }
        }
        #endregion Button Events

        #region Grid Events
        private void dgvTrackedItemsScanned_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.OnScannedTrackedItemsDataGridViewCellContentClick(e.ColumnIndex);

                this.InsertEventlog("dgvItemsList_CellContentClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvTrackedItemsScanned_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if ((this.dgvTrackedItemsScanned != null) && (this.dgvTrackedItemsScanned.Rows.Count > 0))
                {
                    if (this.dgvTrackedItemsScanned.Columns[e.ColumnIndex].HeaderText == "Tracked Item")
                    {
                        if (e.RowIndex != -1)
                        {
                            DataGridViewTextBoxCell cell = (DataGridViewTextBoxCell)this.dgvTrackedItemsScanned
                                .Rows[e.RowIndex].Cells[e.ColumnIndex];
                            DataGridViewTextBoxColumn col = (DataGridViewTextBoxColumn)this.dgvTrackedItemsScanned
                                .Columns[cell.ColumnIndex];

                            cell.ToolTipText = "Click Item to View Scanned Tracking Numbers";

                            toolTipItemClick.ForeColor = Color.White;
                            toolTipItemClick.BackColor = Color.DeepPink;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }
        #endregion Grid Events
    }
}
