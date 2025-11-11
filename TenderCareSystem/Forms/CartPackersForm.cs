using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using TenderCareSystem.BL;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Microsoft.Reporting.WinForms;
using Entities;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Text.RegularExpressions;
using System.Configuration;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CartPackersForm.cs - File name : This class file is the code behind file 
    /// for CartPackersForm, which is used to perform Outgoing Clean
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 11-Apr-2012
    /// Modified Reason : To implement threading to read RFID data and scale wt data
    /// </history>

    public partial class CartPackersForm : Form
    {
        #region Variables

        private int customerID;
        private string customerName = string.Empty;
        private int divisionID;
        private string divisionName = string.Empty;
        private DialogResult drResult;
        //private DialogResult drResultItemData;
        private string menuName = string.Empty;
        private int outgoingCleanID = 0;
        private int outgoingCleanLinenItemID = 0;
        private int grossWeight = 0;
        private int tareWeight = 0;
        private int netWeight = 0;
        private int billingMethod;
        private int preservedBillingMethod;
        private decimal avgClPcWeight;
        private decimal perLBProcessCharge;
        private decimal preservedProcessCharge;
        private int quantity;
        private int weight;
        private bool scaleClickFlag = false;
        private Entities.OutgoingClean objOutgoingClean;
        private Entities.OutgoingCleanLinenItem objOutgoingCleanLinenItem;
        private bool cartLeaveFlag = false;
        private int emptyCarts;
        private int loadedCarts;
        private int preservedCustomerID;
        private string outgoingCleanNumber;
        //private int primaryCustID = 0;
        private string primayCustName = string.Empty;
        private bool cartNotExistingFlag = false;
        private bool nextItemFlag = false;
        private int linenItemID;
        private string linenItemName;
        private bool hangerBar;
        private int swivelQuantity;
        private int humanReadableCartID = 0;
        private int preserverdHumanReadableCartID = 0;
        private string machineReadableCartID = string.Empty;
        private string cartColor = string.Empty;
        //private long idleCounter = 0;
        //private bool messageFlag = false;
        private string transponderCode_CartID = string.Empty;
        private bool isTransponderKnown;
        private bool isCartManuanlyEntered = true;
        private int newBillingMethod = 0;
        private int tempNetWeight = 0;
        private bool pendingListflag = false;
        private bool cartTenThousand = false;
        private int preserveredGrossWt = 0;
        private int grossWeightOfCartContentChange = 0;
        private bool editCartContents = false;
        private bool dmIsClicked = false;

        // Start Code - 11-April-2012
        private BackgroundWorker bwReadRFID_CartID;
        private BackgroundWorker bwReadScaleWt_CartID;
        private bool isOpened_CartID= false;
        private bool readingRFID_CartID = false;
        private bool readingWeight_CartID = false;
        private string rfidPort_CartID = string.Empty;
        private string rfidData_CartID = string.Empty;
        private string preservedRfidData_CartID = string.Empty;
        private SerialPort serialPortRFID_CartID = new SerialPort();
        private string transponderCode_HangerBarcode = string.Empty;
        //private SerialPort serialPortScale = new SerialPort();
        private int intCntr = 0;
        private bool isWeightManualyEntered = false;
        // End Code - 11-April-2012 


        //added by Umesh on 27/01/2024
        private BackgroundWorker bwReadRFID_HangerBarcode;
        //private BackgroundWorker bwReadScaleWt_HangerBarcode;
        private bool isOpened_HangerBarcode = false;
        private bool readingRFID_HangerBarcode = false;
        private string rfidPort_HangerBarcode = string.Empty;
        //private bool readingWeight_HangerBarcode = false;
        //private string rfidPort_HangerBarcode = string.Empty;
        private string rfidData_HangerBarcode = string.Empty;
        private string preservedRfidData_HangerBarcode = string.Empty;
        private SerialPort serialPortRFID_HangerBarcode = new SerialPort();
        private bool isHangerBarManuanlyEntered = true;
        private bool isHangerCheckboxChecked = false;



        private int linenTypeID = 1;
        private string linenType = string.Empty;
        private string _titleText = string.Empty;
        string cctNumber = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private bool isPortConfigured = true;
        OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight;
        private bool isCartCreatingUserValid = false;
        private DataTable dtOutgoingCleanLinenItem;
        DataSet dsOutgoingCleanLinens;
        private decimal totalNetWt = 0;
        private int userID;
        private OperationEnum operation;

        private bool btnEditLastCartClicked = false;
        private bool isTinyWtAdded = false;
        private bool isWeightEntered = false;
        //private BackgroundWorker bwReadBarcodeAssetTag;
        private bool readingBarcode = false;
        private string scannedCartBarcodeValue;
        private bool isCartBarcodeScanned = true;
        private int prevNetWeight = 0;
        private bool isBarcodeExisted = false;
        private bool isHumanReadableCartIDExists = true;
        //private PCNameEnum pcName;
        private string machineName = string.Empty;
        private bool isReadytoAssignBarcode = false;
        private bool isCallCreateCart = false;
        private Enums.CartEntryModeEnum cartIdentificationMode;
        private string machineID = string.Empty;
        private string reportTitle = string.Empty;
        private int physicalCountValue = 0;
        private int physicalCountEntryMode = 0;
        private bool isDiscardItem = false;
        private Entities.DiscardLinenItems objDiscardLinenItems;
        string ticketFile = string.Empty;
        private string _trackedLinenItemID;
        private TransactionTypeEnum _transactionEnum;
        private DataTable dtTrackedLinenItemDetail;
        //BO.LinenItemBO boLinenItem = new BO.LinenItemBO();
        //Yogesh 13-May-2019 if any user delete the records it has to maintain pervious gross and Net wt, so change from false to true
        private bool isTcisNotHalted = true; //Previus was false change to true

        //Yogesh  start 25-April-2019
        private bool browEnter = false, bRowDelete = false, bNextCartClick = false, bSelectCostCenter = false, bSelectCustomer = false, isReasonableFlag = true, bNoLogCustDataOnDelete = false, bLinenSelected = false;
        private string slogPath = string.Empty, sdtmFormOpen, sdtmProgNextItemClick, sdtmNextItemclick, sdtmSelectCustomer, sdtmSelectCostCenter, sdtmCartID, sdtmReasonabilityFail, sdtmRowDelete, sDefaultCostCtr, sdtmLinenSelection;
        private string dtmPhysicalCountEntered, dtmGrossWtEntered;
        private decimal dActualNetWtItem = 0, dCalculatedNetWt = 0, dDifferenceInPer, dCustomerCartMaxWt = 0;
        int iPrevGrossWt = 0, iPortableHangerWt = 7; // as per Richard inputs on 3-June-2019 set the hanger weight
        Byte CustomerStatus = 0;
        private const string sNewLinen = "New Linen", sInventory = "Inventory", sSoilCounts = "Soil Counts", sHypoallergenic = "Hypoallergenic";  // Added by Yogesh Gugale 7-June-2019 and 17-June-2019
        bool bDiscardClick = false, bLessGrossWt = false; //Added by Yogesh Gugale 11-June-2019
        private string sLogFilePath = string.Empty;
        public string _plantName = string.Empty;
        public int _plantId = 0;

        //Added by Umesh on 21/03/2023
        private bool isBagButtonClicked = false;

        private string discardItemDescription = string.Empty;

        private string outGoingCleanNumberFromReprint = string.Empty;

        private bool isHangerWeightAddedinCart = false;
        private string retiredCartId = string.Empty;

        #endregion Variables

        #region Delegates

        private delegate void InfoMessageDel(String info);

        #endregion Delegates

        #region Public Properties

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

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

        public string DivisionName
        {
            set
            {
                this.divisionName = value;
            }
            get
            {
                return this.divisionName;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                this.drResult = value;
            }
            get
            {
                return this.drResult;
            }
        }

        public string OutgoingCleanNumber
        {
            set
            {
                this.outgoingCleanNumber = value;
            }
            get
            {
                return this.outgoingCleanNumber;
            }
        }

        public OperationEnum Operation
        {
            set
            {
                this.operation = value;
            }
            get
            {
                return this.operation;
            }
        }

        public string MachineName
        {
            set
            {
                this.machineName = value;
            }
            get
            {
                return this.machineName;
            }
        }

        public string MachineID
        {
            set
            {
                this.machineID = value;
            }
            get
            {
                return this.machineID;
            }
        }

        public string trackedLinenItemID
        {
            set
            {
                this._trackedLinenItemID = value;
            }
            get
            {
                return this._trackedLinenItemID;
            }
        }

        public string titleText
        {
            set
            {
                this._titleText = value;
            }
            get
            {
                return this._titleText;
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
        public string PlantName
        {
            set
            {
                this._plantName = value;
            }
            get
            {
                return this._plantName;
            }
        }
        #endregion Public Properties

        #region Constructors

        public CartPackersForm()
        {
            InitializeComponent();
            chkPortableHangerBar.CheckedChanged += chkPortableHangerBar_CheckedChanged;
            txtHangerBarcode.Leave += txtHangerBarcode_Leave;

        }

        /// <summary>
        /// Commented By Ravi K     Date: 19th Dec 2012
        /// Comments: to remov New Login Required Functionality as this is aggravating the 
        /// user from using the system due to repetitive login requests whenever the application is 
        /// idle for more than 10 mins.
        ///        Retained the functionality as it might be required in future
        /// </summary>
        /// <param name="e"></param>
        public CartPackersForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
            txtHangerBarcode.KeyPress += txtHangerBarcode_KeyPress;
        }

        #endregion Constructors

        #region General Functions

       public void ResolveCodeSmellIssue(){
           if (this.editCartContents)
            {
            }
           if (this.isTinyWtAdded)
           {

           }
           if (this.readingBarcode)
           {

           }
           if (this.isCartBarcodeScanned)
           {

           }
           if (this.isCallCreateCart)
           {

           }



       }


        /// <summary>
        /// Function disable controls initally when the form is loaded into memory.
        /// Created By  : Suvarna S.    Date : 05-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void EnableDisableButtonControls(bool enabilityFlag)
        {
            this.btnSelectCustomerDivision.Enabled = enabilityFlag;
            this.btnSelectCartID.Enabled = enabilityFlag;
            this.btnEditCart.Enabled = enabilityFlag;
            this.txtCartID.Enabled = enabilityFlag;
            this.dgvItemsList.Enabled = enabilityFlag;
            this.btnNextItem.Enabled = enabilityFlag;
            this.btnScale.Enabled = enabilityFlag;
            this.btnManualWtEntry.Enabled = enabilityFlag;
            this.btnNextCart.Enabled = enabilityFlag;
            this.btnPrintTicket.Enabled = enabilityFlag;
            this.btnCancel.Enabled = enabilityFlag;
            this.btnBag.Enabled = enabilityFlag;
            this.btnEditLastCart.Enabled = enabilityFlag;
            this.btnDiscards.Enabled = enabilityFlag;

            //if (!enabilityFlag)
            //{
                if (dgvItemsList.Rows.Count > 0)
                {
                    this.btnCancel.Enabled = false;
                }
            //}


        }

        /// <summary>
        /// Function performs next item click action if billing method is count.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By : Ravi K        Date : 13th Mar 2014
        /// Mod Reason  : implemented additional column to accomodate the 
        ///               identity of the item to confirm whether the item 
        ///               is tracked item or not.
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>
        /// <param name="objQuantity"></param>
        private void PerformNextItemIfBillingMethodCount(OutgoingCleanSelectItemsForm
            objOutgoingCleanSelectItemsForm, OutgoingCleanItemQuantityForm objQuantity)
        {
            this.dgvItemsList.Rows.Add();
            DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;



            dgvRow.Cells["Qty"].Value = string.Empty;//objOutgoingCleanSelectItemsForm.Quantity;            

            if (this.billingMethod == 1)
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }

            //Added by Ravi K on 6th Jan 2014 to Display WearOut and Abused in the Type Column as per Task #285
            switch (this.physicalCountEntryMode)
            {
                case 1:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Wear-Out";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 2:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Abused";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Pink;
                    break;
                case 4:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Laundry-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Red;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Laundry-Damage";
                    break;
                case 5:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Violet;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Hotel-Damage";
                    break;
                case 6:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Green;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 7:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Yellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Hotel Property";
                    break;
                case 8:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Trash";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Blue;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Trash";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 9:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Discard";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Blue;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Discard";
                    break;           

                default:
                    break;
            }

            dgvRow.Cells["NetWeight1"].Value = string.Empty;
            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

            if (objQuantity.Quantity != 0)
            {
                this.quantity = objQuantity.Quantity;
            }
            else
            {
                this.quantity = 0;
            }

            if (physicalCountEntryMode == 6 || physicalCountEntryMode == 7 || physicalCountEntryMode == 8)
            {
                //this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt/objOutgoingCleanSelectItemsForm.PhysicalCount;
                this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt ;
            }
            else
            {
                this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
             (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
            }
         
            this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);

            DataGridViewRow dgvRow1 = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            // Added by Ravi K on 10th Jan 2014 to avoid the display of zero
            //when the estimated qty is zero and display empty cell.
            if (this.quantity == 0)
            {
                dgvRow1.Cells["Qty"].Value = string.Empty;
            }
            else
            {
                dgvRow1.Cells["Qty"].Value = this.quantity;
            }
            dgvRow1.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
            //Added by Ravi K on 19th Dec 2013 to Fill the Physical Count in the 
            //ItemList Grid.
            dgvRow.Cells["PhysicalCount"].Value = this.physicalCountValue;
            this.dgvItemsList.Columns["PhysicalCount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItemsList.Columns["PhysicalCount"].DefaultCellStyle.Format = "#,#";
            dgvRow.Cells["PhysicalCount"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRow.Cells["PhysicalCount"].Style.ForeColor = Color.Blue;

            //Added by Ravi K on 2nd Jan 2014 to assign the value of the PhysicalCountEntry Mode
            //like Cart Packer\WearOut\Abused.
            dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;
            //Added by Ravi K on 13th Mar 2014 to accomodate the Tracked Item identity to open the 
            //tracked item details form.

            //Added by Yogesh Gugale 12-June-2019 show calculated net wt immediately when you display linen item for 1st time
            //As per Richard Inputs because, many times he was  summoned by a weighmaster to the truck dock.  While he was trying to help them, often, 
            //i have to initiate a reasonability test failure just to be able to see an ACPW
            // if(dgvItemsList.RowCount == 1)
            dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));

            ////Added by Umesh : 15/02/2023

            if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
            {
                dgvRow.Cells["CalculatedWt"].Value = string.Empty;
                dgvRow.Cells["NetWeight1"].Value = Convert.ToString(Math.Round(this.avgClPcWeight - 100, 1));
                dgvRow.Cells["GrossWt"].Value = Convert.ToString(Math.Round(this.avgClPcWeight , 1));
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.avgClPcWeight - 100, 1));
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.GrossWt));
                dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;
            }

            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["IsTrackedItem"].Value = 1;
                //written by Ravi K on 13th Mar 2014 to display the reference number for the tracked item
                //when the item displayed in the cart packer grid belongs to tracked items.
                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(this.dtTrackedLinenItemDetail.Rows[0]["ScannedTrackingReference"])))
                    {
                        dgvRow.Cells["TrackedItemRefNumber"].Value =
                            Convert.ToString(dtTrackedLinenItemDetail.Rows[0]["ScannedTrackingReference"]);
                    }
                }
            }

            //Added by Umesh on 14/09/2023
            dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;
        }

        /// <summary>
        /// Function performs next item click action if billing method is count.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By : Ravi K        Date : 13th Mar 2014
        /// Mod Reason  : implemented additional column to accomodate the 
        ///               identity of the item to confirm whether the item 
        ///               is tracked item or not.
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>
        /// <param name="objQuantity"></param>
        private void PerformNextItemIfBillingMethodCount_Discard(OutgoingCleanDiscardSelectedItemsForm
            objOutgoingCleanSelectItemsForm, OutgoingCleanItemQuantityForm objQuantity)
        {
            decimal tempWeightForcalculation = 0;
            this.dgvItemsList.Rows.Add();
            DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];
            dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;
            dgvRow.Cells["Qty"].Value = string.Empty;//objOutgoingCleanSelectItemsForm.Quantity;            
            if (this.billingMethod == 1)
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }
            //Added by Ravi K on 6th Jan 2014 to Display WearOut and Abused in the Type Column as per Task #285
            switch (this.physicalCountEntryMode)
            {
                case 1:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Wear-Out";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 2:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Abused";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Pink;
                    break;
                case 4:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Laundry-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Red;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Laundry-Damage";
                    break;
                case 5:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Violet;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Hotel-Damage";
                    break;
                case 6:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Green;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 7:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Yellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Hotel Property";
                    break;
                case 8:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Trash";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Blue;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Trash";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;

                case 9:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Discard";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Blue;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Item"].Value = "Discard";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;

                default:
                    break;
            }

            dgvRow.Cells["NetWeight1"].Value = string.Empty;
            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

            if (objQuantity.Quantity != 0)
            {
                this.quantity = objQuantity.Quantity;
            }
            else
            {
                this.quantity = 0;
            }

            if (physicalCountEntryMode == 6 || physicalCountEntryMode == 7 || physicalCountEntryMode == 8)
            {
                //this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt/objOutgoingCleanSelectItemsForm.PhysicalCount;
                this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                //750 entered
                //

                if (dgvItemsList.Rows.Count > 1)
                {
                    //var test = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].Cells["GrossWt"].Value;

                    tempWeightForcalculation = this.avgClPcWeight - VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].Cells["GrossWt"].Value);
                }

            }
            else
            {
                this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
             (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
            }

            this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);

            DataGridViewRow dgvRow1 = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            // Added by Ravi K on 10th Jan 2014 to avoid the display of zero
            //when the estimated qty is zero and display empty cell.
            if (this.quantity == 0)
            {
                dgvRow1.Cells["Qty"].Value = string.Empty;
            }
            else
            {
                dgvRow1.Cells["Qty"].Value = this.quantity;
            }
            dgvRow1.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
            //Added by Ravi K on 19th Dec 2013 to Fill the Physical Count in the 
            //ItemList Grid.
            dgvRow.Cells["PhysicalCount"].Value = this.physicalCountValue;
            this.dgvItemsList.Columns["PhysicalCount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItemsList.Columns["PhysicalCount"].DefaultCellStyle.Format = "#,#";
            dgvRow.Cells["PhysicalCount"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRow.Cells["PhysicalCount"].Style.ForeColor = Color.Blue;

            //Added by Ravi K on 2nd Jan 2014 to assign the value of the PhysicalCountEntry Mode
            //like Cart Packer\WearOut\Abused.
            dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;
            //Added by Ravi K on 13th Mar 2014 to accomodate the Tracked Item identity to open the 
            //tracked item details form.

            //Added by Yogesh Gugale 12-June-2019 show calculated net wt immediately when you display linen item for 1st time
            //As per Richard Inputs because, many times he was  summoned by a weighmaster to the truck dock.  While he was trying to help them, often, 
            //i have to initiate a reasonability test failure just to be able to see an ACPW
            // if(dgvItemsList.RowCount == 1)
            dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));


            ////Added by Umesh : 15/02/2023

            if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
            {
                dgvRow.Cells["CalculatedWt"].Value = string.Empty;
                if (dgvItemsList.Rows.Count > 1)
                {
                    dgvRow.Cells["NetWeight1"].Value = Convert.ToString(Math.Round(tempWeightForcalculation, 1));
                }
                else
                {
                    dgvRow.Cells["NetWeight1"].Value = this.grossWeight;
                }

                dgvRow.Cells["GrossWt"].Value = Convert.ToString(Math.Round(this.avgClPcWeight, 1));

                //this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.avgClPcWeight - 100, 1));
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));
                //dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.GrossWt));
            }

            this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);

            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["IsTrackedItem"].Value = 1;
                //written by Ravi K on 13th Mar 2014 to display the reference number for the tracked item
                //when the item displayed in the cart packer grid belongs to tracked items.
                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(this.dtTrackedLinenItemDetail.Rows[0]["ScannedTrackingReference"])))
                    {
                        dgvRow.Cells["TrackedItemRefNumber"].Value =
                            Convert.ToString(dtTrackedLinenItemDetail.Rows[0]["ScannedTrackingReference"]);
                    }
                }
            }

            //Added by Umesh on 14/09/2023
            dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;
        }


        /// <summary>
        /// Function performs next item click action if billing method is weight.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>        
        private void PerformNextItemIfBillingMethodWeigth(OutgoingCleanSelectItemsForm
            objOutgoingCleanSelectItemsForm)
        {
            this.dgvItemsList.Rows.Add();
            DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            //Below if condition written by Ravi K on 06th Mar 2014 to fill the Item name in 
            //the grid with the name of the Tracked Items scanned.
            if (this.transactionEnum == Enums.TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["Item"].Value = this.linenItemName;
            }
            else
            {
                dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;
            }

            dgvRow.Cells["Qty"].Value = string.Empty;

            if ((this.billingMethod == 1) && (objOutgoingCleanSelectItemsForm.Weight != 0))
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }

            //Added by Ravi K on 6th Jan 2014 to Display WearOut and Abused in the Type Column as per Task #285
            switch (this.physicalCountEntryMode)
            {
                case 1:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Wear-Out";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 2:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Abused";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Pink;
                    break;
                case 4:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Laundry-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 5:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 6:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 7:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;

                    break;
                case 8:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Trash";;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;

                case 9:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Discard"; 
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;

                default:
                    break;
            }

            dgvRow.Cells["NetWeight1"].Value = string.Empty;
            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            //Added by Ravi K on 19th Dec 2013 to Fill the Physical Count in the 
            //ItemList Grid.
            dgvRow.Cells["PhysicalCount"].Value = this.physicalCountValue;
            this.dgvItemsList.Columns["PhysicalCount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItemsList.Columns["PhysicalCount"].DefaultCellStyle.Format = "#,#";
            dgvRow.Cells["PhysicalCount"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRow.Cells["PhysicalCount"].Style.ForeColor = Color.Blue;

            //Added by Ravi K on 20th Dec 2013 to Hide the Physical Count Column when the LinenType is Regular
            this.dgvItemsList.Columns["PhysicalCount"].Visible = true;
            //Added by Ravi K on 2nd Jan 2014 to assign the value of the PhysicalCountEntry Mode
            //like Cart Packer\WearOut\Abused.
            dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;

            if (this.physicalCountValue == 0)
            {
                dgvRow.Cells["PhysicalCount"].Value = string.Empty;
            }

            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

            //Added by Ravi K on 13th Mar 2014 to accomodate the Tracked Item identity to open the 
            //tracked item details form.
            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["IsTrackedItem"].Value = 1;
            }

            //Added by Yogesh Gugale 19-June-2019 show calculated net wt immediately when you display linen item for 1st time
            //As per Richard Inputs because, many times he was  summoned by a weighmaster to the truck dock.  While he was trying to help them, often, 
            //i have to initiate a reasonability test failure just to be able to see an ACPW
            // if(dgvItemsList.RowCount == 1)
            if (btnSelectLinenType.Text != LinenTypeEnum.Circulating.ToString())
                dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));

            //Added by Umesh on 14/09/2023
            dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;

        }

        /// <summary>
        /// Function performs next item click action if billing method is weight.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>        
        private void PerformNextItemIfBillingMethodWeigth_Discard(OutgoingCleanDiscardSelectedItemsForm
            objOutgoingCleanSelectItemsForm)
        {
            this.dgvItemsList.Rows.Add();
            DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            //Below if condition written by Ravi K on 06th Mar 2014 to fill the Item name in 
            //the grid with the name of the Tracked Items scanned.
            if (this.transactionEnum == Enums.TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["Item"].Value = this.linenItemName;
            }
            else
            {
                dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;
            }

            dgvRow.Cells["Qty"].Value = string.Empty;

            if ((this.billingMethod == 1) && (objOutgoingCleanSelectItemsForm.Weight != 0))
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }

            //Added by Ravi K on 6th Jan 2014 to Display WearOut and Abused in the Type Column as per Task #285
            switch (this.physicalCountEntryMode)
            {
                case 1:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Wear-Out";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 2:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Abused";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                        Color.Pink;
                    break;
                case 4:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Laundry-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 5:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel-Damage";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 6:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Guest Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 7:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Hotel Property";
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                case 8:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Trash"; 
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.ForeColor = Color.White;
                    break;
                case 9:
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Value = "Discard"; 
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["Type"].Style.BackColor =
                           Color.LightYellow;
                    break;
                default:
                    break;
            }

            //Added by Umesh on 29/03/2024

            if (dgvRow.Cells["NetWeight1"].Value != null && !String.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
            {
                
            }
            else
            {
                dgvRow.Cells["NetWeight1"].Value = string.Empty;
            }
            //if(String.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
            //{

            //}
            //else
            //{
            //    dgvRow.Cells["NetWeight1"].Value = string.Empty;
            //}

            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            //Added by Ravi K on 19th Dec 2013 to Fill the Physical Count in the 
            //ItemList Grid.
            dgvRow.Cells["PhysicalCount"].Value = this.physicalCountValue;
            this.dgvItemsList.Columns["PhysicalCount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgvItemsList.Columns["PhysicalCount"].DefaultCellStyle.Format = "#,#";
            dgvRow.Cells["PhysicalCount"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRow.Cells["PhysicalCount"].Style.ForeColor = Color.Blue;

            //Added by Ravi K on 20th Dec 2013 to Hide the Physical Count Column when the LinenType is Regular
            this.dgvItemsList.Columns["PhysicalCount"].Visible = true;
            //Added by Ravi K on 2nd Jan 2014 to assign the value of the PhysicalCountEntry Mode
            //like Cart Packer\WearOut\Abused.
            dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;

            if (this.physicalCountValue == 0)
            {
                dgvRow.Cells["PhysicalCount"].Value = string.Empty;
            }
            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

            //Added by Ravi K on 13th Mar 2014 to accomodate the Tracked Item identity to open the 
            //tracked item details form.
            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                dgvRow.Cells["IsTrackedItem"].Value = 1;
            }

            //Added by Umesh on 27/02/2023 for updating the gross weight from grid to top label
            if (this.physicalCountEntryMode == 9 && Convert.ToInt32(this.lblGrossNumber.Text) >0)
            {
                this.grossWeight = Convert.ToInt32(this.lblGrossNumber.Text);
                
            }
            if (this.grossWeight > 0)
            {
                this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            }

            //Added by Yogesh Gugale 19-June-2019 show calculated net wt immediately when you display linen item for 1st time
            //As per Richard Inputs because, many times he was  summoned by a weighmaster to the truck dock.  While he was trying to help them, often, 
            //i have to initiate a reasonability test failure just to be able to see an ACPW
            // if(dgvItemsList.RowCount == 1)
            if (btnSelectLinenType.Text != LinenTypeEnum.Circulating.ToString())
            {
                if (!this.isDiscardItem)
                {
                    dgvRow.Cells["CalculatedWt"].Value = Convert.ToString(Math.Round(this.physicalCountValue * this.avgClPcWeight, 1));

                }
            }

            //Added by Umesh on 14/09/2023
            dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;

        }

        /// <summary>
        /// Function performs the action on next item click button.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>
        private bool NextItem(OutgoingCleanSelectItemsForm objOutgoingCleanSelectItemsForm)
        {
            bool validate = false;

            if (this.linenTypeID != 1)
            {
                if (CapturePhysicalCount(objOutgoingCleanSelectItemsForm))
                {

                    if (this.billingMethod == 1)
                    {
                        //Written by Ravi K on 19th Dec 2013 to call the form to capture the physical count

                        OutgoingCleanItemQuantityForm objQuantity = new OutgoingCleanItemQuantityForm();
                        objQuantity.OperationEnum = OperationEnum.ObtainQuantity;
                        //objQuantity.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                        //objQuantity.ShowDialog();

                        //if (objQuantity.DrResult == DialogResult.OK)
                        //{
                        this.PerformNextItemIfBillingMethodCount(objOutgoingCleanSelectItemsForm
                            , objQuantity);

                        Cursor.Position = new Point(350, 670);

                        validate = true;
                        //}

                    }
                    else
                    {
                        this.PerformNextItemIfBillingMethodWeigth(objOutgoingCleanSelectItemsForm);

                        validate = true;
                    }
                }
            }
            else
            {
                if (this.billingMethod == 1)
                {
                    //Written by Ravi K on 19th Dec 2013 to call the form to capture the physical count
                    if (CapturePhysicalCount(objOutgoingCleanSelectItemsForm))
                    {
                        OutgoingCleanItemQuantityForm objQuantity = new OutgoingCleanItemQuantityForm();
                        objQuantity.OperationEnum = OperationEnum.ObtainQuantity;
                        //objQuantity.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                        //objQuantity.ShowDialog();
                        //this.dgvItemsList.Columns["PhysicalCount"].Visible = true;

                        //if (objQuantity.DrResult == DialogResult.OK)
                        //{
                        this.PerformNextItemIfBillingMethodCount(objOutgoingCleanSelectItemsForm
                            , objQuantity);

                        Cursor.Position = new Point(350, 670);

                        validate = true;
                        //}
                    }

                }
                else
                {
                    this.PerformNextItemIfBillingMethodWeigth(objOutgoingCleanSelectItemsForm);

                    validate = true;
                }
            }
            return validate;
        }


        /// <summary>
        /// Function performs the action on next item click button.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>
        private bool NextDiscardItem(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            bool validate = false;

            if (this.linenTypeID != 1)
            {
                if (CapturePhysicalCount_Discard(objOutgoingCleanSelectItemsForm))
                {

                    if (this.billingMethod == 1)
                    {
                        //Written by Ravi K on 19th Dec 2013 to call the form to capture the physical count

                        OutgoingCleanItemQuantityForm objQuantity = new OutgoingCleanItemQuantityForm();
                        objQuantity.OperationEnum = OperationEnum.ObtainQuantity;
                        objQuantity.IsDiscardItem = this.isDiscardItem;
                        //objQuantity.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                        //objQuantity.ShowDialog();

                        //if (objQuantity.DrResult == DialogResult.OK)
                        //{
                        this.PerformNextItemIfBillingMethodCount_Discard(objOutgoingCleanSelectItemsForm
                            , objQuantity);

                        Cursor.Position = new Point(350, 670);

                        validate = true;
                        //}

                    }
                    else
                    {
                        this.PerformNextItemIfBillingMethodWeigth_Discard(objOutgoingCleanSelectItemsForm);

                        validate = true;
                    }
                }
            }
            else
            {
                if (this.billingMethod == 1)
                {
                    //Written by Ravi K on 19th Dec 2013 to call the form to capture the physical count
                    if (CapturePhysicalCount_Discard(objOutgoingCleanSelectItemsForm))
                    {
                        OutgoingCleanItemQuantityForm objQuantity = new OutgoingCleanItemQuantityForm();
                        objQuantity.OperationEnum = OperationEnum.ObtainQuantity;
                        objQuantity.IsDiscardItem = this.isDiscardItem;
                        //objQuantity.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                        //objQuantity.ShowDialog();
                        //this.dgvItemsList.Columns["PhysicalCount"].Visible = true;

                        //if (objQuantity.DrResult == DialogResult.OK)
                        //{
                        this.PerformNextItemIfBillingMethodCount_Discard(objOutgoingCleanSelectItemsForm
                            , objQuantity);

                        Cursor.Position = new Point(350, 670);

                        validate = true;
                        //}
                    }

                }
                else
                {
                    this.PerformNextItemIfBillingMethodWeigth_Discard(objOutgoingCleanSelectItemsForm);

                    validate = true;
                }
            }
            return validate;
        }



        /// <summary>
        /// Function returns items ids available in the datagridview.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By : Ravi K        Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetItemIDs()
        {
            string itemIDs = string.Empty;

            if (this.dgvItemsList.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in this.dgvItemsList.Rows)
                {
                    if (row.Cells["ItemID"].Value != null)
                    {
                        //Added if Condition to avoid Pickingup of the Item ID for which the
                        //Item processed belongs to Discards by Ravi K on 09th Jan 2014.
                        if (row.Cells["Type"].Value == null)
                        {
                            if (string.IsNullOrEmpty(itemIDs))
                            {
                                itemIDs = Convert.ToString(row.Cells["ItemID"].Value);
                            }
                            else
                            {
                                itemIDs = itemIDs + "','" + Convert.ToString(row.Cells["ItemID"].Value);
                            }
                        }
                    }
                }
            }

            return itemIDs;
        }

        /// <summary>
        /// Function enables / disables buttons and cart id textbox.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="enabilityFlag"></param>
        private void EnableDisableSelectButtons(bool enabilityFlag)
        {
            this.btnSelectCustomer.Enabled = enabilityFlag;
            this.btnSelectCustomerDivision.Enabled = enabilityFlag;
            this.btnSelectCartID.Enabled = enabilityFlag;
            this.btnEditCart.Enabled = enabilityFlag;
            this.txtCartID.Enabled = enabilityFlag;
            this.btnNextCart.Enabled = true;
            //this.btnPrintTicket.Enabled = true;
            this.btnBag.Enabled = enabilityFlag;
        }

        /// <summary>
        /// Funcation enables / disables control if the item count in datagridview in greater than 0.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void EnableDisableControlsIfCountGreaterThanZero()
        {
            this.EnableDisableSelectButtons(false);

            this.btnClose.Enabled = false;
            this.dgvItemsList.Enabled = true;
            this.btnScale.Enabled = true;
            this.btnManualWtEntry.Enabled = true;
            this.btnScale.Select();
            
            //if (this.isDiscardItem)
            //{
            //    this.btnManualWtEntry.Enabled = false;
            //}
        }

        //private void DeterminePreservedBillingMethod_Rafactor()
        //{
        //    if (this.dgvItemsList.Rows.Count > 0)
        //    {
        //        this.preservedBillingMethod = Convert.ToInt32(
        //            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
        //    }
        //    else
        //    {
        //        if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID)
        //            && (this.preserverdHumanReadableCartID != 0))
        //        {
        //            this.preserverdHumanReadableCartID = 0;
        //            this.newBillingMethod = 0;
        //        }

        //        this.preservedBillingMethod = this.newBillingMethod;
        //    }
        //}

        //private string GetItemIDs_Refactor()
        //{
        //    string itemIDs = dgvItemsList.Rows.Count > 0 ? "AV" : GetItemIDs();
        //    return itemIDs;
        //}

        //private OutgoingCleanDiscardSelectedItemsForm CreateDiscardSelectedItemsForm(string itemIDs)
        //{
        //    return new OutgoingCleanDiscardSelectedItemsForm(menuName, customerID, divisionID, itemIDs, isBagButtonClicked);
        //}



        //private void HandleDiscardItemLogic(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm, ref bool scaled)
        //{
        //    // Handle discard item logic
        //    // Logic from the original function...
        //}

        ///// <summary>
        ///// Function call the discard button types list .
        ///// Created By  : Umesh W.    Date : 18-Feb-2023
        ///// Modified By : Umesh W.    Date : 30-Mar-2024
        ///// </summary>

        //private void CallDiscardItemSelectedForm_Refactor()
        //{
        //    try
        //    {
        //        bool scaled = false;

        //        DeterminePreservedBillingMethod_Rafactor();

        //        string itemIDs = GetItemIDs();

        //        // Create OutgoingCleanDiscardSelectedItemsForm instance
        //        OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm = CreateDiscardSelectedItemsForm(itemIDs);

        //        // Handle isBagButtonClicked property
        //        HandleIsBagButtonClicked(objOutgoingCleanSelectItemsForm);

        //        // Set form properties related to weight validation
        //        SetFormPropertiesForWeightValidation(objOutgoingCleanSelectItemsForm);


        //        // Handle discard item logic
        //        HandleDiscardItemLogic(objOutgoingCleanSelectItemsForm, ref scaled);

        //    }
        //    catch (Exception ex)
        //    {

        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}


        //private void HandleIsBagButtonClicked(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        //{
        //    if (Convert.ToInt32(humanReadableCartID) > 0)
        //    {
        //        isBagButtonClicked = false;
        //    }

        //    objOutgoingCleanSelectItemsForm.IsBagButtonClicked = isBagButtonClicked;
        //}


        //private void SetFormPropertiesForWeightValidation(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        //{
        //    objOutgoingCleanSelectItemsForm.GrossWeight_GrossWtValidation = VC.ToDecimal(lblGrossNumber.Text);
        //    objOutgoingCleanSelectItemsForm.TareWeight_GrossWtValidation = VC.ToDecimal(lblTareNumber.Text);
        //    objOutgoingCleanSelectItemsForm.MaxCartwt_GrossWtValidation = dCustomerCartMaxWt;
        //}

        /// <summary>
        /// Function call the discard button types list .
        /// Created By  : Umesh W.    Date : 18-Feb-2023
        /// </summary>
        private void CallDiscardItemSelectedForm()
        {
            //this.btnManualWtEntry.Enabled = false;
            bool scaled = false;

            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.preservedBillingMethod = Convert.ToInt32(
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
            }
            else
            {
                if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID)
                    && (this.preserverdHumanReadableCartID != 0))
                {
                    this.preserverdHumanReadableCartID = 0;
                    this.newBillingMethod = 0;
                }

                this.preservedBillingMethod = this.newBillingMethod;
            }

            string itemIDs = GetItemIDs();

            //Added by umesh on 16/02/2023

            //OutgoingCleanDiscardSelectedItems objOutgoingCleanSelectItemsForm =
            //   new OutgoingCleanDiscardSelectedItems(this.menuName
            //   , this.customerID, this.divisionID, itemIDs);

            //Added by Umesh for handling Empty cart button
            if (dgvItemsList.Rows.Count > 0)
            {
                itemIDs = "AV";
            }

            OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm = new OutgoingCleanDiscardSelectedItemsForm(this.menuName,
              this.customerID, this.divisionID, itemIDs,this.isBagButtonClicked);


            if (Convert.ToInt32(this.humanReadableCartID) > 0)
            {
                this.isBagButtonClicked = false;
            }

            objOutgoingCleanSelectItemsForm.IsBagButtonClicked = this.isBagButtonClicked;
            //Added by umesh for validating the gross weight input entry by user as like normal linen items
            //block copied from manual weight button click event

            objOutgoingCleanSelectItemsForm.GrossWeight_GrossWtValidation = VC.ToDecimal(this.lblGrossNumber.Text);
            objOutgoingCleanSelectItemsForm.TareWeight_GrossWtValidation = VC.ToDecimal(this.lblTareNumber.Text);
            //Yogesh 29-May-2019 to get the max gross wt of a customer
            objOutgoingCleanSelectItemsForm.MaxCartwt_GrossWtValidation = this.dCustomerCartMaxWt;
            //Added by Ravi K on 20th Sep 2013 to validate the gross weight not to be less than
            //previous gross weight of the items added previously.
            this.prevNetWeight = 0;

            if (this.dgvItemsList.Rows.Count > 0)
            {
                foreach (DataGridViewRow dgvItemListRowWeight in this.dgvItemsList.Rows)
                {
                    if (!dgvItemListRowWeight.Selected)
                    {
                        //Added by Ravi K on 03rd Oct 2013 to avoid the exception raised when multiple Items 
                        //are added and onyl 1 wt for all the items is to be considered.
                        if (!string.IsNullOrEmpty(VC.ToString(dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value)))
                        {
                            if (!String.IsNullOrEmpty(VC.ToString(dgvItemListRowWeight.Cells["NetWeight1"].Value)))
                            {
                                objOutgoingCleanSelectItemsForm.PrevNetWeight_GrossWtValidation += VC.ToInt32(dgvItemListRowWeight.Cells["NetWeight1"].Value);
                            }
                        }
                        else
                        {
                            objOutgoingCleanScaleWeight.PrevNetWeight = 0;
                        }
                    }
                }
                objOutgoingCleanSelectItemsForm.PrevNetWeight_GrossWtValidation = VC.ToInt32(objOutgoingCleanSelectItemsForm.PrevNetWeight_GrossWtValidation)
                    + VC.ToInt32(this.lblTareNumber.Text);
            }

            //Added by Ravi K on 22nd Aug 2013 to capture the no.of items added to the grid
            //to avoid unnecessary confirmation for the Empty Cart.
            objOutgoingCleanSelectItemsForm.DgvItemListCounter_GrossWtValidation = this.dgvItemsList.Rows.Count;
         


            if (this.dgvItemsList.Rows.Count > 0)
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.preservedBillingMethod;
            }
            else
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.newBillingMethod;
            }

            //Start by Ravi K on 06th Mar 2014.
            //below if conditionis included by Ravi K on 06th Mar 2014 to accomodate the 
            //Tracked Items Item Id's, Item Name and physical counts in the grid.
            bool flagShowForm = false;

            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                //Added validation by ravi k on 06th Mar 2014 to avoid the functionality to 
                //execute when the trackedLinenItem List is empty.
                if (!string.IsNullOrEmpty(trackedLinenItemID))
                {
                    this.GetTrackedItemDetails(this.trackedLinenItemID.Replace("','", "/"));

                    if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                    {
                        objOutgoingCleanSelectItemsForm.LinenItemID = VC.ToInt32(this.dtTrackedLinenItemDetail.Rows[0]["LinenItemID"]);
                        objOutgoingCleanSelectItemsForm.LinenItemName = VC.ToString(this.dtTrackedLinenItemDetail.Rows[0]["Name"]);
                        flagShowForm = true;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                //Modified by Ravi K on 09th Jan 2014 to fill the ContractedItems on the basis of 
                //the Discards or Normal categories.
                flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList(this.isDiscardItem);
            }

            if (flagShowForm)
            {

                this.physicalCountEntryMode = 0;

                //Added by Ravi K on 07th Mar 2014 to avoid the display of the Item selection
                //form in case of the item being processed is Tracked Item.
                if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
                {
                    //Added by Ravi K on 09th Jan 2014 to Identify if the Processed Item is a Discard Item.
                    this.physicalCountValue = 0;
                    objOutgoingCleanSelectItemsForm.isDiscards = this.isDiscardItem;
                    objOutgoingCleanSelectItemsForm.ShowDialog();

                    this.drResult = objOutgoingCleanSelectItemsForm.DrResult;
                }
                //Written by Ravi K on 07th Mar 2014 to assign the drResult value to the 
                //objOutgoingCleanSelectItemsForm dialog result to allow the execution to 
                //forward to filling the dbview in CP form by Ravi K on 07th Mar 2014.
                else
                {
                    objOutgoingCleanSelectItemsForm.DrResult = this.drResult;
                }

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.isWeightEntered = false;
                    pendingListflag = false;
                    //Added by Ravi K on 07th Mar 2014 to avoid the considering the ItemID 
                    //from outgoingclean item selection form in case the item being processed is Tracked Item.


                    if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
                    {
                        this.linenItemID = objOutgoingCleanSelectItemsForm.LinenItemID;
                        this.linenItemName = objOutgoingCleanSelectItemsForm.LinenItemName;

                        //Added by Ravi K on 2nd Jan 2014 to capture the physical Entry Mode from the Item Selection Form.
                        this.physicalCountValue = objOutgoingCleanSelectItemsForm.PhysicalCount;
                        //this.GrossWt = objOutgoingCleanSelectItemsForm.GrossWt;

                        this.discardItemDescription = objOutgoingCleanSelectItemsForm.DiscardItemDescription;

                        //Added by yogesh to get the date and time of selected item
                        this.sdtmNextItemclick = GetCurrentDateTimeAndUser();
                        if (objOutgoingCleanSelectItemsForm.GrossWt != 0)
                        {
                            this.grossWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                        }

                    }


                    if (objOutgoingCleanSelectItemsForm.DiscardMode == "WearOut")
                    {
                        this.physicalCountEntryMode = 1;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Abused")
                    {
                        this.physicalCountEntryMode = 2;
                    }
                    else if ((objOutgoingCleanSelectItemsForm.DiscardMode == "CartPacker")
                        || (String.IsNullOrEmpty(objOutgoingCleanSelectItemsForm.DiscardMode)))
                    {
                        this.physicalCountEntryMode = 3;
                    }

                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "EmptyCart")
                    {
                        this.PerformInsert(true);
                        this.DisableButtons();

                        //Added by Umesh on 08/05/2023 for clearing the fields
                        //this.txtCartID.Text = string.Empty;
                        //this.txtCartID.ForeColor = Color.Black;
                        //this.lblRFIDCode1.Text = string.Empty;
                        //this.rfidData_CartID = string.Empty;
                        //this.txtBarcodeValue.Text = string.Empty;
                        //this.ResetValues();

                        this.NextCartSettings();


                        Cursor.Position = new Point(635, 595);
                        return;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelDamage")
                    {
                        this.physicalCountEntryMode = 5;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "LaundryDamage")
                    {
                        this.physicalCountEntryMode = 4;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelProperty")
                    {
                        this.physicalCountEntryMode = 7;
                        //objOutgoingCleanSelectItemsForm.LinenItemID = 0;
                        this.btnManualWtEntry.Enabled = false;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "GuestProperty")
                    {
                        this.physicalCountEntryMode = 6;
                        //objOutgoingCleanSelectItemsForm.LinenItemID = 0;
                        this.btnManualWtEntry.Enabled = false;

                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Trash")
                    {
                        this.physicalCountEntryMode = 8;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Discard")
                    {
                        this.physicalCountEntryMode = 9;
                    }

                    if (this.dgvItemsList.Rows.Count > 0)
                    {
                        if (VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                            Cells["Scaled"].Value) == 0)
                        {
                            this.preservedBillingMethod =
                                Convert.ToInt32(
                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                                Cells["BillMethod"].Value);

                            this.preservedProcessCharge =
                                Convert.ToDecimal(
                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                                Cells["ProcessCharge"].Value);
                        }
                        else
                        {
                            scaled = true;

                            if (this.dgvItemsList.Rows.Count > 1)
                            {
                                if ((VC.ToInt32(this.dgvItemsList.Rows
                                    [this.dgvItemsList.Rows.Count - 2].Cells["ItemID"].Value) != 0))
                                {
                                    if (VC.ToInt32(this.dgvItemsList.Rows
                                        [this.dgvItemsList.Rows.Count - 2].Cells["Scaled"].Value) == 0)
                                    {
                                        this.preservedBillingMethod =
                                           Convert.ToInt32(
                                           this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
                                           Cells["BillMethod"].Value);

                                        this.preservedProcessCharge =
                                            Convert.ToDecimal(
                                            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
                                            Cells["ProcessCharge"].Value);
                                    }
                                    else
                                    {
                                        scaled = true;
                                    }
                                }
                                else
                                {
                                    this.scaleClickFlag = true;
                                }
                            }
                            else
                            {
                                this.preservedBillingMethod = 0;
                                this.preservedProcessCharge = 0;
                            }
                        }
                    }
                    else
                    {
                        this.preservedBillingMethod = 0;
                        this.preservedProcessCharge = 0;
                    }
                }
                else
                {
                    this.preservedBillingMethod = 0;
                    this.preservedProcessCharge = 0;
                    this.EnableButtons(false);
                    this.btnNextItem.Enabled = true;
                    this.btnCancel.Enabled = true;
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        this.btnCancel.Enabled = false;
                    }
                    this.btnNextCart.Enabled = true;
                    this.btnDiscards.Enabled = true;
                    this.btnTrackedItems.Enabled = true;
                    //tracked button disabled by Umesh as per Richard
                    this.btnTrackedItems.Enabled = false;
                    //commented by Umesh while doing hanger bar enhancement
                    //this.chkPortableHangerBar.Enabled = false; //Added by Yogesh Gugale 12-June-2019 to validate to add the hanger bar wt
                    if (this.btnDiscards.BackColor == Color.LightGray)
                    {
                        this.btnDiscards.BackColor = Color.Black;
                        this.btnDiscards.ForeColor = Color.LightYellow;
                    }

                    this.btnNextCart.Select();

                }

                if (objOutgoingCleanSelectItemsForm.DrResult ==
                    DialogResult.OK)
                {
                    if (objOutgoingCleanSelectItemsForm.LinenItemID != 0)
                    {
                        if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
                        {

                            //this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt / objOutgoingCleanSelectItemsForm.PhysicalCount;
                            this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                        }
                        else
                        {
                            this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
                           (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
                        }
                        this.discardItemDescription = objOutgoingCleanSelectItemsForm.DiscardItemDescription;
                        this.billingMethod = BL.LinenItemsExpected.GetBillingMethod
                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
                        // condition added for Other discards
                        if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode==8)
                        {
                            this.billingMethod = 1;
                        }
                        //
                        this.perLBProcessCharge = BL.LinenItemsExpected.GetPerLBProcessCharge
                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);

                        if (this.dgvItemsList.Rows.Count == 0)
                        {
                            if (this.NextDiscardItem(objOutgoingCleanSelectItemsForm))
                            {
                                this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                            }
                        }
                        else if (this.billingMethod == 0)
                        {
                            if ((this.billingMethod == this.preservedBillingMethod)
                                || (this.scaleClickFlag) || (scaled))
                            {
                                if ((this.perLBProcessCharge == this.preservedProcessCharge)
                                    || (this.scaleClickFlag) || (scaled))
                                {
                                    this.scaleClickFlag = false;

                                    if (this.NextDiscardItem(objOutgoingCleanSelectItemsForm))
                                    {
                                        this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                                    }

                                    this.preservedProcessCharge = this.perLBProcessCharge;
                                    this.preservedBillingMethod = this.billingMethod;
                                }
                                else
                                {
                                    //Commented by Ravi K on 16th Apr 2014
                                    //this.InsertEventlog("The selected item is billed " +
                                    //    "at a different rate. " +
                                    //    "Weigh the cart prior to changing to this item.");

                                    Classes.Common.ShowMessage("The selected item is billed " +
                                        "at a different rate. " +
                                        "Weigh the cart prior to changing to this item.");
                                }
                            }
                            else
                            {
                                //Commented by Ravi K on 16th Apr 2014
                                //this.InsertEventlog("The selected item uses a different " +
                                //    "billing method. The cart must be weighed prior to " +
                                //    "changing to this item");

                                Classes.Common.ShowMessage("The selected item uses a different " +
                                    "billing method. The cart must be weighed prior to " +
                                    "changing to this item");
                            }

                        }
                        else
                        {
                            if ((this.billingMethod == this.preservedBillingMethod)
                                || (this.scaleClickFlag) || (scaled))
                            {
                                this.scaleClickFlag = false;

                                if (this.NextDiscardItem(objOutgoingCleanSelectItemsForm))
                                {
                                    this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                                }
                            }
                            else
                            {
                                //Commented by Ravi K on 16th Apr 2014
                                //this.InsertEventlog(
                                //    "The selected item uses a different billing method. " +
                                //"The cart must be weighed prior to changing to this item");

                                Classes.Common.ShowMessage(
                                    "The selected item uses a different billing method. " +
                                "The cart must be weighed prior to changing to this item");
                            }
                        }
                    }
                }
                else
                {
                    if (this.dgvItemsList.Rows.Count > 0)
                    {
                        if (((VC.ToInt32(this.dgvItemsList.
                            Rows[this.dgvItemsList.Rows.Count - 1].Cells["ItemID"].Value) != 0))
                            && (!this.scaleClickFlag))
                        {
                            this.scaleClickFlag = false;
                        }
                        else
                        {
                            this.scaleClickFlag = true;
                        }
                    }
                }
            }
            else
            {
                Classes.Common.ShowMessage("No Linen Items to select");
            }

            //Added by yogesh To get the physical count entered time 
            dtmPhysicalCountEntered = GetCurrentDateTimeAndUser();

            //End by Ravi K on 06th Mar 2014
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.EnableDisableControlsIfCountGreaterThanZero();

                if (this.btnManualWtEntry.Enabled)
                {
                    if (this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8 || this.physicalCountEntryMode == 6)
                    {
                    this.btnNextCart.Enabled = true;

                    }
                    else{
                        this.btnNextCart.Enabled = false;
                    }
                }
            }
            else
            {
                this.EnableDisableSelectButtons(true);
                this.btnClose.Enabled = true;
                this.btnNextCart.Enabled = true;
                this.btnDiscards.Enabled = true;
                //this.btnPrintTicket.Enabled = true;
                this.btnNextCart.Select();
            }

            //Written By Ravi K on 19th Aug 2013 to Avoid the Display of the Percentage 
            //Difference and Calculated Weight 
            //columns when the Billing Method is by Weight
            this.DisplayItemGridColumnsbyBillingMethod();

            //Added by Ravi K on 07th Mar 2014 to Pickup the TrackedItem Reference number
            //to update the status of the Toprocess flag to avoid the repetitive Pickup's of the 
            //items from the db due to the fields like LinenItemid's being common for the items
            //being processed.
            if (objOutgoingCleanSelectItemsForm.DrResult == DialogResult.OK)
            {
                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    this.UpdateTrackedItemsToProcessStatus(this.dtTrackedLinenItemDetail);
                    this.OnNextItemClick();
                }
            }


            if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
            {
                this.grossWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                this.CallManualWeightCalculationFromDiscardTypes();
            }


        }


        /// <summary>
        /// Function call the next item button types list .
        /// Created By  : Umesh W.    Date : 18-Feb-2023
        /// </summary>
        private void CallNextItemSelectedForm()
        {
            //Added by Umesh for understanding the logic
            //scaled flaf is set to false on first
            bool scaled = false;

            //Added by Umesh for understanding the logic
            //if the grid is having the items then we are preserving the bill method
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.preservedBillingMethod = Convert.ToInt32(
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
            }
            else
            {
                //Added by Umesh for understanding the logic
                //checking that current cart and previous cart is same or not
                if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID)
                    && (this.preserverdHumanReadableCartID != 0))
                {

                    //Added by Umesh for understanding the logic
                    //if its not the same then setting preservedId to 0 and new billing method set to 0
                    this.preserverdHumanReadableCartID = 0;
                    this.newBillingMethod = 0;
                }

                //Added by Umesh for understanding the logic
                //prev. billing method reset to the new billing method
                this.preservedBillingMethod = this.newBillingMethod;
            }

            //Added by Umesh for understanding the logic
            //getting the all available item ids from grid view and check for the required length

            string itemIDs = GetItemIDs();

            //Added by umesh on 16/02/2023

            //OutgoingCleanDiscardSelectedItems objOutgoingCleanSelectItemsForm =
            //   new OutgoingCleanDiscardSelectedItems(this.menuName
            //   , this.customerID, this.divisionID, itemIDs);


            //Added by Umesh for understanding the logic
            //calling the OutgoingCleanItems Selected form with custId,divId and itemIds

            OutgoingCleanSelectItemsForm objOutgoingCleanSelectItemsForm = new OutgoingCleanSelectItemsForm(this.menuName,
              this.customerID, this.divisionID, itemIDs,this.isHangerWeightAddedinCart);

            //Added by Umesh for understanding the logic
            //if there is an row available in grid then set billing method to old one else keep it as new
            if (this.dgvItemsList.Rows.Count > 0)
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.preservedBillingMethod;
            }
            else
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.newBillingMethod;
            }

            //Start by Ravi K on 06th Mar 2014.
            //below if conditionis included by Ravi K on 06th Mar 2014 to accomodate the 
            //Tracked Items Item Id's, Item Name and physical counts in the grid.

            //Added by Umesh for understanding the logic
            // flag show form set to flag

            bool flagShowForm = false;

            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
            {
                //Added validation by ravi k on 06th Mar 2014 to avoid the functionality to 
                //execute when the trackedLinenItem List is empty.
                if (!string.IsNullOrEmpty(trackedLinenItemID))
                {
                    this.GetTrackedItemDetails(this.trackedLinenItemID.Replace("','", "/"));

                    if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                    {
                        objOutgoingCleanSelectItemsForm.LinenItemID = VC.ToInt32(this.dtTrackedLinenItemDetail.Rows[0]["LinenItemID"]);
                        objOutgoingCleanSelectItemsForm.LinenItemName = VC.ToString(this.dtTrackedLinenItemDetail.Rows[0]["Name"]);
                        flagShowForm = true;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                //Modified by Ravi K on 09th Jan 2014 to fill the ContractedItems on the basis of 
                //the Discards or Normal categories.
                flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList(this.isDiscardItem);
            }

            if (flagShowForm)
            {

                this.physicalCountEntryMode = 0;

                //Added by Ravi K on 07th Mar 2014 to avoid the display of the Item selection
                //form in case of the item being processed is Tracked Item.
                if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
                {
                    //Added by Ravi K on 09th Jan 2014 to Identify if the Processed Item is a Discard Item.
                    this.physicalCountValue = 0;
                    objOutgoingCleanSelectItemsForm.isDiscards = this.isDiscardItem;
                    objOutgoingCleanSelectItemsForm.ShowDialog();

                    this.drResult = objOutgoingCleanSelectItemsForm.DrResult;
                }
                //Written by Ravi K on 07th Mar 2014 to assign the drResult value to the 
                //objOutgoingCleanSelectItemsForm dialog result to allow the execution to 
                //forward to filling the dbview in CP form by Ravi K on 07th Mar 2014.
                else
                {
                    objOutgoingCleanSelectItemsForm.DrResult = this.drResult;
                }

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.isWeightEntered = false;
                    pendingListflag = false;
                    //Added by Ravi K on 07th Mar 2014 to avoid the considering the ItemID 
                    //from outgoingclean item selection form in case the item being processed is Tracked Item.


                    if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
                    {
                        this.linenItemID = objOutgoingCleanSelectItemsForm.LinenItemID;
                        this.linenItemName = objOutgoingCleanSelectItemsForm.LinenItemName;

                        //Added by Ravi K on 2nd Jan 2014 to capture the physical Entry Mode from the Item Selection Form.
                        this.physicalCountValue = objOutgoingCleanSelectItemsForm.PhysicalCount;
                        //this.GrossWt = objOutgoingCleanSelectItemsForm.GrossWt;

                        //Added by yogesh to get the date and time of selected item
                        this.sdtmNextItemclick = GetCurrentDateTimeAndUser();
                    }


                    if (objOutgoingCleanSelectItemsForm.DiscardMode == "WearOut")
                    {
                        this.physicalCountEntryMode = 1;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Abused")
                    {
                        this.physicalCountEntryMode = 2;
                    }
                    else if ((objOutgoingCleanSelectItemsForm.DiscardMode == "CartPacker")
                        || (String.IsNullOrEmpty(objOutgoingCleanSelectItemsForm.DiscardMode)))
                    {
                        if (String.IsNullOrEmpty(objOutgoingCleanSelectItemsForm.DiscardMode))
                        {
                            //commented by Umesh on 28/01/2024
                            //this.chkPortableHangerBar.Checked = true ;
                        }
                        else 
                        this.physicalCountEntryMode = 3;
                    }

                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "EmptyCart")
                    {
                        this.PerformInsert(true);
                        this.DisableButtons();

                        //Added by Umesh on 08/05/2023 clear out the data
                        this.NextCartSettings();

                        Cursor.Position = new Point(635, 595);
                        return;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HangerBar")
                    {
                        this.chkPortableHangerBar.Checked = true;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelDamage")
                    {
                        this.physicalCountEntryMode = 5;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "LaundryDamage")
                    {
                        this.physicalCountEntryMode = 4;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelProperty")
                    {
                        this.physicalCountEntryMode = 7;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "GuestProperty")
                    {
                        this.physicalCountEntryMode = 6;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Trash")
                    {
                        this.physicalCountEntryMode = 8;
                    }
                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Discard")
                    {
                        this.physicalCountEntryMode = 9;
                    }

                    if (this.dgvItemsList.Rows.Count > 0)
                    {
                        if (VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                            Cells["Scaled"].Value) == 0)
                        {
                            this.preservedBillingMethod =
                                Convert.ToInt32(
                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                                Cells["BillMethod"].Value);

                            this.preservedProcessCharge =
                                Convert.ToDecimal(
                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                                Cells["ProcessCharge"].Value);
                        }
                        else
                        {
                            scaled = true;

                            if (this.dgvItemsList.Rows.Count > 1)
                            {
                                if ((VC.ToInt32(this.dgvItemsList.Rows
                                    [this.dgvItemsList.Rows.Count - 2].Cells["ItemID"].Value) != 0))
                                {
                                    if (VC.ToInt32(this.dgvItemsList.Rows
                                        [this.dgvItemsList.Rows.Count - 2].Cells["Scaled"].Value) == 0)
                                    {
                                        this.preservedBillingMethod =
                                           Convert.ToInt32(
                                           this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
                                           Cells["BillMethod"].Value);

                                        this.preservedProcessCharge =
                                            Convert.ToDecimal(
                                            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
                                            Cells["ProcessCharge"].Value);
                                    }
                                    else
                                    {
                                        scaled = true;
                                    }
                                }
                                else
                                {
                                    this.scaleClickFlag = true;
                                }
                            }
                            else
                            {
                                this.preservedBillingMethod = 0;
                                this.preservedProcessCharge = 0;
                            }
                        }
                    }
                    else
                    {
                        this.preservedBillingMethod = 0;
                        this.preservedProcessCharge = 0;
                    }
                }
                else
                {
                    this.preservedBillingMethod = 0;
                    this.preservedProcessCharge = 0;
                    this.EnableButtons(false);
                    this.btnNextItem.Enabled = true;
                    this.btnCancel.Enabled = true;
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        this.btnCancel.Enabled = false;
                    }
                    this.btnNextCart.Enabled = true;
                    this.btnDiscards.Enabled = true;
                    this.btnTrackedItems.Enabled = true;
                    //tracked button disabled by Umesh as per Richard
                    this.btnTrackedItems.Enabled = false;
                    //commented by Umesh while doing hanger bar enhancement
                    //this.chkPortableHangerBar.Enabled = false; //Added by Yogesh Gugale 12-June-2019 to validate to add the hanger bar wt
                    if (this.btnDiscards.BackColor == Color.LightGray)
                    {
                        this.btnDiscards.BackColor = Color.Black;
                        this.btnDiscards.ForeColor = Color.LightYellow;
                    }

                    this.btnNextCart.Select();

                }

                if (objOutgoingCleanSelectItemsForm.DrResult ==
                    DialogResult.OK)
                {
                    if (objOutgoingCleanSelectItemsForm.LinenItemID != 0)
                    {
                        if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
                        {

                            //this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt / objOutgoingCleanSelectItemsForm.PhysicalCount;
                            this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                        }
                        else
                        {
                            this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
                           (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
                        }
                        this.billingMethod = BL.LinenItemsExpected.GetBillingMethod
                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);

                        this.perLBProcessCharge = BL.LinenItemsExpected.GetPerLBProcessCharge
                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);

                        if (this.dgvItemsList.Rows.Count == 0)
                        {
                            if (this.NextItem(objOutgoingCleanSelectItemsForm))
                            {
                                this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                            }
                        }
                        else if (this.billingMethod == 0)
                        {
                            if ((this.billingMethod == this.preservedBillingMethod)
                                || (this.scaleClickFlag) || (scaled))
                            {
                                if ((this.perLBProcessCharge == this.preservedProcessCharge)
                                    || (this.scaleClickFlag) || (scaled))
                                {
                                    this.scaleClickFlag = false;

                                    if (this.NextItem(objOutgoingCleanSelectItemsForm))
                                    {
                                        this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                                    }

                                    this.preservedProcessCharge = this.perLBProcessCharge;
                                    this.preservedBillingMethod = this.billingMethod;
                                }
                                else
                                {
                                    //Commented by Ravi K on 16th Apr 2014
                                    //this.InsertEventlog("The selected item is billed " +
                                    //    "at a different rate. " +
                                    //    "Weigh the cart prior to changing to this item.");

                                    Classes.Common.ShowMessage("The selected item is billed " +
                                        "at a different rate. " +
                                        "Weigh the cart prior to changing to this item.");
                                }
                            }
                            else
                            {
                                //Commented by Ravi K on 16th Apr 2014
                                //this.InsertEventlog("The selected item uses a different " +
                                //    "billing method. The cart must be weighed prior to " +
                                //    "changing to this item");

                                Classes.Common.ShowMessage("The selected item uses a different " +
                                    "billing method. The cart must be weighed prior to " +
                                    "changing to this item");
                            }
                        }
                        else
                        {
                            if ((this.billingMethod == this.preservedBillingMethod)
                                || (this.scaleClickFlag) || (scaled))
                            {
                                this.scaleClickFlag = false;

                                if (this.NextItem(objOutgoingCleanSelectItemsForm))
                                {
                                    this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
                                }
                            }
                            else
                            {
                                //Commented by Ravi K on 16th Apr 2014
                                //this.InsertEventlog(
                                //    "The selected item uses a different billing method. " +
                                //"The cart must be weighed prior to changing to this item");

                                Classes.Common.ShowMessage(
                                    "The selected item uses a different billing method. " +
                                "The cart must be weighed prior to changing to this item");
                            }
                        }
                    }
                }
                else
                {
                    if (this.dgvItemsList.Rows.Count > 0)
                    {
                        if (((VC.ToInt32(this.dgvItemsList.
                            Rows[this.dgvItemsList.Rows.Count - 1].Cells["ItemID"].Value) != 0))
                            && (!this.scaleClickFlag))
                        {
                            this.scaleClickFlag = false;
                        }
                        else
                        {
                            this.scaleClickFlag = true;
                        }
                    }
                }
            }
            else
            {
                Classes.Common.ShowMessage("No Linen Items to select");
            }

            //Added by yogesh To get the physical count entered time 
            dtmPhysicalCountEntered = GetCurrentDateTimeAndUser();

            //End by Ravi K on 06th Mar 2014
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.EnableDisableControlsIfCountGreaterThanZero();
            }
            else
            {
                this.EnableDisableSelectButtons(true);
                this.btnClose.Enabled = true;
                this.btnNextCart.Enabled = true;
                //this.btnPrintTicket.Enabled = true;
                this.btnNextCart.Select();
            }

            //Written By Ravi K on 19th Aug 2013 to Avoid the Display of the Percentage 
            //Difference and Calculated Weight 
            //columns when the Billing Method is by Weight
            this.DisplayItemGridColumnsbyBillingMethod();

            //Added by Ravi K on 07th Mar 2014 to Pickup the TrackedItem Reference number
            //to update the status of the Toprocess flag to avoid the repetitive Pickup's of the 
            //items from the db due to the fields like LinenItemid's being common for the items
            //being processed.
            if (objOutgoingCleanSelectItemsForm.DrResult == DialogResult.OK)
            {
                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    this.UpdateTrackedItemsToProcessStatus(this.dtTrackedLinenItemDetail);
                    this.OnNextItemClick();
                }
            }

            if (dgvItemsList.Rows.Count > 0)
            {
                this.btnCancel.Enabled = false;
            }
        }
        /// <summary>
        /// Function gets item ids presently exists in the grid,
        /// passes these ids to item selection form.
        /// New form opens for selecting items for outgoing,
        /// sets selected item into datagridview.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By : Ravi K        Date : 07th Mar 2014
        /// Mod Reason  : Added the functional implementations required 
        ///               for Tracked items to be processed thru CP after scanning in the 
        ///               Tracked Items Scan Activity Form.
        /// </summary>
        private void OnNextItemClick()
        {

            //bool scaled = false;
            if (this.isDiscardItem)
            {
                this.CallDiscardItemSelectedForm();
            }
            else
            {
                this.CallNextItemSelectedForm();
            }

            if (dgvItemsList.Rows.Count > 0)
            {
                this.btnCancel.Enabled = false;
            }
        }
        /// <summary>
        /// Function performs necessary validations before inserting data into database.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            if (string.IsNullOrEmpty(this.txtCartID.Text))
            {
                this.errorProvider.SetError(this.txtCartID, "Please enter Cart ID #.");
                this.txtCartID.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        /// <summary>
        /// Function to call the manual weight entry from discard types
        /// Create By : Umesh Waghmare  Date : 27-Feb-2023
        /// 
        /// </summary>

        private void CallManualWeightCalculationFromDiscardTypes()
        {
          

            //if (this.objOutgoingCleanScaleWeight.DrResult != System.Windows.Forms.DialogResult.Cancel)
            //{
                if ((this.preserveredGrossWt == this.grossWeight) && (this.grossWeight < (this.preserveredGrossWt + 1)))
                {
                    //Changed by Ravi K on 22nd Aug 2013 to point the user to re-enter Gross weight
                    //where as initially this snippet cleared the whole grid.                    
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 1;
                }
                else
                {
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 0;
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Scaled"].Value = null;
                }

                if (this.grossWeight != 0)
                {
                    if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                            && (this.dgvItemsList.Rows.Count == 0))
                    {
                        //this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);
                    }
                    else
                    {
                        if (this.dgvItemsList.Rows.Count >= 1)
                        {
                            int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;
                            if (isDiscardItem || (btnSelectLinenType.Text == sNewLinen) || (btnSelectLinenType.Text == sInventory)
                                || (btnSelectLinenType.Text == sSoilCounts) || (btnSelectLinenType.Text == sHypoallergenic)) //Added by Yogesh 6-June-2019 YDiscard and 17-June-2019
                            {
                                this.billingMethod = 1;
                            }

                            if (this.billingMethod == 1)
                            {
                                //if (this.IsWeightReasonable())
                                //{
                                    //this.CalculateQuantity();
                                    //this.PerformScaleClick(selectedIndex);
                                    this.lblNetNumber.Text = VC.ToString(this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text));
                                    this.lblGrossNumber.Text = VC.ToString(this.grossWeight);
                                    //bLessGrossWt = true;
                                    if (bLessGrossWt)
                                    {
                                        OnDataGridViewCellContentClick(13);
                                        bLessGrossWt = false;
                                    }
                                //}
                                //else
                                //{

                                //    //Commented by Yogesh 13-May-2019 to preserve the pervious gross and Net wt if weight is not reasonable
                                //    //this.lblGrossNumber.Text = "0";
                                //    // Temporary : Added by yogesh 14-May-2019 to delete the entry of unresonable wt
                                //    OnDataGridViewCellContentClick(13);
                                //}
                            }
                            else
                            {
                                this.CalculateQuantity();
                                this.PerformScaleClick(selectedIndex);

                                if (bLessGrossWt)
                                {
                                    OnDataGridViewCellContentClick(13);
                                    bLessGrossWt = false;
                                }
                            }

                            // condition added 9/16/2025
                            //if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
                            //{
                            //    int TotalnetWt = 0;
                            //    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                            //    {
                            //        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWeight1"].Value)))
                            //        {
                            //            TotalnetWt = TotalnetWt + Convert.ToInt32(dgvRow.Cells["NetWeight1"].Value);
                            //        }
                            //    }

                            //    this.lblNetNumber.Text = Convert.ToString(TotalnetWt);
                            //    this.lblGrossNumber.Text = Convert.ToString(TotalnetWt + this.tareWeight);
                            //}

                            foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                            {
                                dgvRow.Cells["Scaled"].Value = "1";
                            }

                        }

                        else
                        {
                            if (this.IsWeightReasonable())
                            {
                                this.PerformScaleClick(0);
                            }
                        }
                    }

                    this.scaleClickFlag = true;
                }
            //}
            //else
            //{
            //    this.scaleClickFlag = false;
            //}

            this.preserveredGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());

            //Written by Ravi K on 28th May 2014 to avoid the Index out of Range error 
            //occurred after implementing the functionality for Reasonability Test.
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
                //Written by Ravi K on 17th Jan 2014 to provide the functionality for 
                //generating the Discard Ticket.
                if (!string.IsNullOrWhiteSpace(VC.ToString(
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Type"].Value)))
                {
                    this.InsertDiscardLinenItems();
                }
            }

            this.btnNextItem.Enabled = true;
            this.btnDiscards.Enabled = true;
            //this.btnManualWtEntry.Enabled = false;
        }


        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By : Ravi K        Date : 22nd Aug 2013
        /// Mod Reason  : Added if Condition to Update the OutgoingClean
        ///               Table when the Cart Contents are edited.
        ///Modified By : Ravi K        Date : 02nd Sep 2013                
        ///Remarks:  Added IsProcessed Flag to mark Carts as manifested by default
        ///          and show them in green background.
        /// </summary>
        private void SetValues(bool netWtFlag)
        {
            this.objOutgoingClean = new Entities.OutgoingClean();

            if (!this.btnEditLastCartClicked)  //!this.btnEditLastCartClicked
            {
                this.objOutgoingClean.OutgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
            }
            else
            {
                this.objOutgoingClean.OutgoingCleanNumber = this.OutgoingCleanNumber;
            }
            this.outgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber;
            this.objOutgoingClean.LinenTypeID = this.linenTypeID;
            this.objOutgoingClean.CustomerID = this.customerID;
            this.objOutgoingClean.CustomerDivisionID = this.divisionID;
            this.objOutgoingClean.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            //written by Ravi K on 23rd Oct 2013 as the humanreadable cart ID value reflected 
            //to be null while retrieving the recent cart Data.
            this.humanReadableCartID = this.objOutgoingClean.HumanReadableCartID;
            this.objOutgoingClean.MachineReadableCartID = string.Empty;
            this.objOutgoingClean.CartsCompleted = VC.ToInt32(0);
            this.objOutgoingClean.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);

            if (netWtFlag)
            {
                this.objOutgoingClean.NetWeight = VC.ToDecimal(this.lblNetNumber.Text);
            }
            else
            {
                this.objOutgoingClean.NetWeight = 0;
            }

            //changed by Umesh to consider all bags id
            if (this.txtCartID.Text != "-1")
            {
                this.objOutgoingClean.TareWeight = VC.ToDecimal(this.lblTareNumber.Text);
            }
            else
            {
                this.objOutgoingClean.TareWeight = 0;
            }

            this.objOutgoingClean.CartColor = this.lblCartColor.Text.Trim();

            this.objOutgoingClean.IsCartManualyEntered = this.isCartManuanlyEntered;

            if (!this.btnEditLastCartClicked)
            {
                this.objOutgoingClean.CCTNumber = BL.OutgoingClean.GetNextCCTNumber();
            }
            else
            {
                this.objOutgoingClean.CCTNumber = this.cctNumber;
            }

            //changed by Ravi K on 29th Oct 2013 to retain the back color of the 
            //carts processed thru CP to be Pink in CS.
            if ((this.machineName == "CP1") || (this.machineName == "cp1")
                || (this.machineName == "Cp1") || (this.machineName == "cP1"))
            {
                this.objOutgoingClean.IsProcessed = false;
            }
            else
            {
                this.objOutgoingClean.IsProcessed = true;
            }

            //added by Umesh on 11/07/2022 for storing plant id

            this.objOutgoingClean.PlantId = this._plantId;

           

        }

        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 01-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private Entities.CartLocation SetValuesForCartLocation(Entities.CartLocation objCartLocation)
        {
            objCartLocation.MachineRedableCartID = string.Empty;
            objCartLocation.HumanRedableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            objCartLocation.Location = 2;
            objCartLocation.CustomerIDTo = this.customerID;

            return objCartLocation;
        }

        /// <summary>
        /// Function inserts data into database.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 21-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void PerformInsert(bool netWtFlag, object sender, EventArgs e)
        {
            try
            {
                tempNetWeight = 0;

                this.SetValues(netWtFlag);

                // Entry in Outgoing Clean
                if (this.objOutgoingClean.OutgoingCleanNumber.Contains("OC-"))
                {
                    this.objOutgoingClean.OutgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber.Replace("OC-", "OC - ");
                    string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                    if (!File.Exists(ssPath))
                    {
                        File.Create(ssPath).Dispose();
                    }
                    using (TextWriter tw1 = new StreamWriter(ssPath, true))
                    {
                        tw1.WriteLine(DateTime.Now.ToString());
                        tw1.WriteLine("Perform Insert In Block");
                        tw1.WriteLine(this.objOutgoingClean.OutgoingCleanNumber);
                        tw1.WriteLine(this.objOutgoingClean.CustomerID);
                        tw1.WriteLine(this.objOutgoingClean.UserID);
                        tw1.WriteLine(this.objOutgoingClean.CCTNumber);
                    }
                }

                BL.OutgoingClean objBLOutgoingClean = new BL.OutgoingClean();

                //Added by Umesh to check whether the OutgoingCleanNumber is assigned to other client or not
                //Added on 05/05/2023


                //Added for logic testing remove after testing//

                //OC - 848384
                //this.objOutgoingClean.OutgoingCleanNumber = "OC - 848384";
                //this.outgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber;
                ////////

                Decimal? nullableWeight = this.objOutgoingClean.NetWeight;
                Decimal TotalNetWeightFromHeader = nullableWeight ?? 0;
                Decimal TotalNetWeightFromDetailGrid = 0;

                foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                {
                    TotalNetWeightFromDetailGrid = TotalNetWeightFromDetailGrid + VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                }

                if (TotalNetWeightFromHeader != TotalNetWeightFromDetailGrid)
                {
                    MessageBox.Show("Total net weight is not matching");
                }
                else
                {
                // Added by Umesh on 04/03/2024 for cross verifying the Netweight of header and detail
           
                    List<Entities.OutgoingClean> objOutgoingCleanCheck = new List<Entities.OutgoingClean>();
                    objOutgoingCleanCheck = BL.OutgoingClean.OutgoingCleanSelectSingle(this.objOutgoingClean.OutgoingCleanNumber);

                    if ((objOutgoingCleanCheck != null) && (objOutgoingCleanCheck.Count > 0))
                    {
                        if (this.customerID == objOutgoingCleanCheck[0].CustomerID && this.objOutgoingClean.HumanReadableCartID == objOutgoingCleanCheck[0].HumanReadableCartID)
                        {

                        }
                        else
                        {
                            this.objOutgoingClean.OutgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
                            this.objOutgoingClean.CCTNumber = BL.OutgoingClean.GetNextCCTNumber();
                            this.outgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber;
                        }
                        //OCNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);

                    }

                    ///// Above block Added by Umesh on 05/05/2023 ///
                    this.outgoingCleanID = objBLOutgoingClean.OutgoingCleanInsert(
                        this.objOutgoingClean, this.customerID, this.divisionID);
                    //commented by umesh for disabling the changes
                    if (this.txtHangerBarcode.Text.ToString() != "" && this.chkPortableHangerBar.Checked)
                    {
                        BL.OutgoingClean.UpdateHangerBarInOutgoingClean(this.objOutgoingClean.ID, this.txtHangerBarcode.Text.ToString(), this.isHangerBarManuanlyEntered);
                        BL.Cart.HangerLocationInsert(this.txtHangerBarcode.Text.ToString(), "", this.objOutgoingClean.HumanReadableCartID, this.customerID, this.customerID
                            , Convert.ToDateTime(DateTime.Now), "00", "00", "AM", this.objOutgoingClean.CCTNumber, TenderCareInformationSystemForm.UserID, 0, 0, "HB Processed");
                    }

                    this.objOutgoingCleanLinenItem = new Entities.OutgoingCleanLinenItem();
                    this.objOutgoingCleanLinenItem.MachineReadableCartID = string.Empty;
                    this.objOutgoingCleanLinenItem.OutgoingCleanNumber = this.outgoingCleanNumber;

                    int subItemID = 1;



                    //            Decimal NetweightSumOfAllItems = 0;
                    //            Decimal NetWtFromLabel = VC.ToDecimal(this.lblNetNumber.Text.ToString());
                    //            foreach (DataGridViewRow dgvRowNetWt in this.dgvItemsList.Rows)
                    //            {
                    //                NetweightSumOfAllItems = NetweightSumOfAllItems + VC.ToDecimal(dgvRowNetWt.Cells["NetWeight1"].Value);
                    //            }

                    //            if (NetweightSumOfAllItems != NetWtFromLabel){

                    //                this.InsertErrorlog(this.objOutgoingCleanLinenItem.OutgoingCleanNumber
                    //, " Netweight value missmatch, Neight wt from sum"+NetweightSumOfAllItems + "Net weight from label"+NetWtFromLabel);

                    //            }

                    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                    {
                        if (dgvRow.Cells["ItemID"].Value != null)
                        {
                            if ((!string.IsNullOrEmpty(this.txtCartID.Text))
                                && (this.txtCartID.Text != "0"))
                            {
                                this.objOutgoingCleanLinenItem.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());

                                if (!string.IsNullOrEmpty(dgvRow.Cells["ItemID"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.LinenItemID =
                                        VC.ToInt32(dgvRow.Cells["ItemID"].Value);
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.LinenItemID = 0;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["Qty"].Value.ToString()))
                                {
                                    //added "Replace" to replace ,(comma) by Ravi K on 26th Sep 2013 to avoid the input string error 
                                    //due to the presence of comma for thousands separator in qty, while saving 
                                    //to the database.

                                    // Add physical count as qty for new linen and inverntory items 
                                    //Added by Yogesh Gugale 17-June-2019 : added the condition linenTypeID = or 5
                                    if (this.linenTypeID == 2 || this.linenTypeID == 3 || this.linenTypeID == 4 || this.linenTypeID == 4)
                                    {
                                        this.objOutgoingCleanLinenItem.Quanity = VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));
                                    }
                                    else
                                    {
                                        this.objOutgoingCleanLinenItem.Quanity = VC.ToInt32(VC.ToString(dgvRow.Cells["Qty"].Value)
                                            .Replace(",", ""));
                                    }
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.Quanity = 0;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.NetWeight =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                                }
                                else
                                {
                                    //Written By Ravi K on 10th Oct 2013 to display the Net weight as 1
                                    //when the items are aggregrate weight is calculated.
                                    if (!(VC.ToInt32(dgvRow.Cells["IsSingleItem"].Value) == 1))
                                    {
                                        this.objOutgoingCleanLinenItem.NetWeight = 1;
                                    }
                                    else
                                    {
                                        this.objOutgoingCleanLinenItem.NetWeight = 0;
                                        Classes.Common.ConfirmMessageOK("Net Weight is 0(Zero) for Item:"
                                        + VC.ToString(dgvRow.Cells["Item"].Value) + "Please Re-Weigh the Item");
                                    }
                                    //Added by Ravi K on 24th Sep 2013 as there was a chance for the netweights of the 
                                    //OutgoingClean Items was appearing to be zero.
                                    //Commented by Ravi K on 16th Apr 2014.
                                    //this.InsertEventlog("Netweight is Considered as Zero for CartID:" + this.txtCartID.Text.Trim()
                                    //    + "Quantity: " + this.objOutgoingCleanLinenItem.Quanity + "NetWeight1 Column Value:"
                                    //    + VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value));

                                }

                                this.objOutgoingCleanLinenItem.SubtotalID = subItemID;
                                this.objOutgoingCleanLinenItem.SubtotalAmount =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);

                                if (VC.ToInt32(dgvRow.Cells["IsSingleItem"].Value) == 1)
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = true;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = false;
                                }

                                this.objOutgoingCleanLinenItem.DatetimeProcessed = DateTime.Now;
                                this.objOutgoingCleanLinenItem.Date = DateTime.Now.Date;
                                this.objOutgoingCleanLinenItem.Hrs = DateTime.Now.Hour;
                                this.objOutgoingCleanLinenItem.Mins = DateTime.Now.Minute;
                                this.objOutgoingCleanLinenItem.AmPm = " ";

                                if (VC.ToInt32(dgvRow.Cells["IsTinyWt"].Value) == 0)
                                {
                                    this.objOutgoingCleanLinenItem.IsTinyWt = false;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsTinyWt = true;
                                }
                                //written by Ravi K on 19th Dec 2013 to Insert teh Physical Count Value to the Database
                                this.objOutgoingCleanLinenItem.PhysicalCount =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));

                                //Added by Ravi K on 2nd Jan 2014 to Insert the Physical Entry Mode to identify if the 
                                //Physical Count is entered thru the Cart Packer Form or the Abused\WearOut Buttons in 
                                //Item Selection Form.
                                this.objOutgoingCleanLinenItem.PhysicalCountEntryMode =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCountEntry"].Value));
                                if (this.objOutgoingCleanLinenItem.PhysicalCountEntryMode == 6 || this.objOutgoingCleanLinenItem.PhysicalCountEntryMode == 7)
                                {
                                    this.objOutgoingCleanLinenItem.LinenItemID = 2844;
                                }
                                
                                // Entry in Outgoing Clean Item  and Event log
                                BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                                this.outgoingCleanLinenItemID =
                                    objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                    (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);
                                BL.OutgoingClean.UpdateDiscardDescriptionInOutgoingCleanLinenItems(this.outgoingCleanLinenItemID, VC.ToString(dgvRow.Cells["DiscardDescription"].Value));

                            }
                            else
                            {
                                this.objOutgoingCleanLinenItem.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                                int index = dgvRow.Index;
                                this.objOutgoingCleanLinenItem.LinenItemID = 0;
                                this.objOutgoingCleanLinenItem.Quanity = 0;
                                this.objOutgoingCleanLinenItem.NetWeight = 0;
                                this.objOutgoingCleanLinenItem.SubtotalID = subItemID;

                                if (this.dgvItemsList.Rows.Count == 1)
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = true;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = false;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.SubtotalAmount =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                                    this.objOutgoingCleanLinenItem.NetWeight =
                                        VC.ToInt32(dgvRow.Cells["NetWeight1"].Value);// -tempNetWeight;
                                    this.tempNetWeight = this.tempNetWeight +
                                        VC.ToInt32(this.objOutgoingCleanLinenItem.NetWeight - tempNetWeight);
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.SubtotalAmount = 0;
                                }

                                this.objOutgoingCleanLinenItem.DatetimeProcessed = DateTime.Now;
                                this.objOutgoingCleanLinenItem.Date = DateTime.Now.Date;
                                this.objOutgoingCleanLinenItem.Hrs = DateTime.Now.Hour;
                                this.objOutgoingCleanLinenItem.Mins = DateTime.Now.Minute;

                                //below code commented by Ravi K on 21st Aug 2013 
                                //to avoid the AM/PM as he time Formats are changed to 
                                //Military Format.
                                //if (DateTime.Now.Hour > 12)
                                //{
                                this.objOutgoingCleanLinenItem.AmPm = " ";
                                //}
                                //else
                                //{
                                //    this.objOutgoingCleanLinenItem.AmPm = "AM";
                                //}

                                //written by Ravi K on 19th Dec 2013 to Insert teh Physical Count Value to the Database
                                this.objOutgoingCleanLinenItem.PhysicalCount = VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));

                                //Added by Ravi K on 2nd Jan 2014 to Insert the Physical Entry Mode to identify if the 
                                //Physical Count is entered thru the Cart Packer Form or the Abused\WearOut Buttons in 
                                //Item Selection Form.
                                this.objOutgoingCleanLinenItem.PhysicalCountEntryMode =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCountEntry"].Value));

                                // Entry in Outgoing Clean Item  and Event log
                                BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                                this.outgoingCleanLinenItemID =
                                    objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                    (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);

                                BL.OutgoingClean.UpdateDiscardDescriptionInOutgoingCleanLinenItems(this.outgoingCleanLinenItemID, VC.ToString(dgvRow.Cells["DiscardDescription"].Value));

                                subItemID++;
                            }
                        }
                    }

                    //this.btnPrintTicket_Click(sender, e);
                    this.OnPrintTicketClick(1);
                    //this.PrintCCT();

                    // Next outgoing clean cart setting
                    this.NextCartSettings();
                }


                //


                
            }
            catch (Exception ex)
            {
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                if (!File.Exists(ssPath))
                {
                    File.Create(ssPath).Dispose();
                }
                using (TextWriter tw1 = new StreamWriter(ssPath, true))
                {
                    tw1.WriteLine(DateTime.Now.ToString());
                    tw1.WriteLine("Perform Insert ");
                    tw1.WriteLine("Message Next Cart : " + ex.Message);
                    tw1.WriteLine("Inner Exception Next cart : " + ex.InnerException);
                    tw1.WriteLine("Sources Next cart: " + ex.Source);
                    tw1.WriteLine("Stack Trace: " + ex.StackTrace);
                }
            }
        }

        private void PrintCCT()
        {
            PrinterSettings ps = new PrinterSettings();
            ps.PrinterName = "EPSON ReadyPrint T-20";
            string pdfPath = Application.StartupPath + "\\Cart Tickets\\" + this.cctFile;
            ps.PrintFileName = pdfPath;
            PrintDocument pdCCT = new PrintDocument();
            pdCCT.DocumentName = "CCT";
            pdCCT.PrinterSettings = ps;

            StandardPrintController silentController = new StandardPrintController();
            pdCCT.PrintController = silentController;

            pdCCT.DefaultPageSettings.Margins.Top = 1;
            pdCCT.DefaultPageSettings.Margins.Left = 1;
            pdCCT.DefaultPageSettings.Margins.Right = 1;
            pdCCT.DefaultPageSettings.Margins.Bottom = 1;

            pdCCT.Print();

            ////Sets up the document to be printed
            //PrintDocument pdCCT = new PrintDocument();
            //pdCCT.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            //pdCCT.PrinterSettings.PrinterName = "EPSON ReadyPrint T-20";
            //pdCCT.Print();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //This part sets up the data to be printed
            Graphics g = e.Graphics;
            SolidBrush Brush = new SolidBrush(Color.Black);

            //gets the text from the textbox
            string printText = Application.StartupPath + "\\Cart Tickets\\" + this.cctFile;

            //Makes the file to print and sets the look of it
            g.DrawString(printText, new Font("arial", 12), Brush, 10, 10);
        }

        /// <summary>
        /// Function disables buttons at botton panel.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void DisableButtons()
        {
            this.btnScale.Enabled = false;
            this.btnManualWtEntry.Enabled = false;
            this.btnNextItem.Enabled = false;
            this.btnNextCart.Enabled = false;
            //this.btnPrintTicket.Enabled = false;
            this.btnCancel.Enabled = false;
            this.btnBag.Enabled = true;
            //written by Ravi K on 09th Jan 2014.
            this.btnDiscards.Enabled = false;
            this.btnDiscards.BackColor = Color.LightGray;
            this.btnDiscards.ForeColor = Color.Black;
        }

        /// <summary>
        /// Function makes entry in error log if user tries to perform OC 
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertErrorlog(string id, string message)
        {
            Entities.ErrorLog objErrorLog = new Entities.ErrorLog();
            objErrorLog.Date = DateTime.Now;
            objErrorLog.Message = id + message;
            objErrorLog.StackTrace = string.Empty;
            objErrorLog.InnerException = string.Empty;
            objErrorLog.MachineName = string.Empty;
            objErrorLog.MachineIPAddress = string.Empty;

            BL.ErrorLog.ErrorLogInsert(objErrorLog);
        }

       

        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 10-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Outgoing Clean New";
            objEventLog.OperationType = "Create";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " OutoingCleanNumber - " + this.outgoingCleanNumber + " " +
                " Customer - " + this.btnSelectCustomer.Text.Trim() + " " +
                " Division - " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                " Cart ID# - " + this.txtCartID.Text.Trim() + " " +
                " Gross wt. - " + this.lblGrossNumber.Text.Trim() + " " +
                " Tare wt. - " + this.lblTareNumber.Text.
                Trim() + " " +
                " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color - " + this.lblCartColor.Text.Trim() + " " +
                " Item ID - " + this.linenItemID + " " +
                " Item Name - " + this.linenItemName;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Vijay P.    Date : 06-Jan-2017
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertNetWeightEventlog(double calcWeight, decimal netWt)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Net Weight parameters";
            objEventLog.OperationType = "Warning";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = " OutoingCleanNumber : " + this.outgoingCleanNumber + " " +
                " Customer : " + this.btnSelectCustomer.Text.Trim() + " " +
                " Division : " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                " Cart ID# : " + this.txtCartID.Text.Trim() + " " +
                " Gross wt. : " + this.lblGrossNumber.Text.Trim() + " " +
                " Tare wt. : " + this.lblTareNumber.Text.Trim() + " " +
                " Net wt. : " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color : " + this.lblCartColor.Text.Trim() + " " +
                " Item ID : " + this.linenItemID + " " +
                " Item Name : " + this.linenItemName + " " +
                " calcWeight : " + Convert.ToString(calcWeight) + " " +
                " netWt : " + Convert.ToString(netWt);

            BL.EventLog.EventLogInsert(objEventLog);
        }
        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Vijay P.    Date : 06-Jan-2017
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertHoldScreenEventlog(double assumedReasonableWeight, double calcWeight, double percentReasonableweight, int systemEnabledReasonabilityWt, decimal netWt)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Reasonability parameters";
            objEventLog.OperationType = "Warning";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = " OutoingCleanNumber : " + this.outgoingCleanNumber + " " +
                " Customer : " + this.btnSelectCustomer.Text.Trim() + " " +
                " Division : " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                " Cart ID# : " + this.txtCartID.Text.Trim() + " " +
                " Gross wt. : " + this.lblGrossNumber.Text.Trim() + " " +
                " Tare wt. : " + this.lblTareNumber.Text.Trim() + " " +
                " Net wt. : " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color : " + this.lblCartColor.Text.Trim() + " " +
                " Item ID : " + this.linenItemID + " " +
                " Item Name : " + this.linenItemName + " " +
                " assumedReasonableWeight : " + Convert.ToString(assumedReasonableWeight) + " " +
                " calcWeight : " + Convert.ToString(calcWeight) + " " +
                " percentReasonableweight : " + Convert.ToString(percentReasonableweight) + " " +
                " systemEnabledReasonabilityWt : " + Convert.ToString(systemEnabledReasonabilityWt) + " " +
                " netWt : " + Convert.ToString(netWt);

            BL.EventLog.EventLogInsert(objEventLog);
        }
        /// <summary>
        /// Function will perform insert if the gross wt is zero
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformInsertIfGrossWtIsZero(object sender, EventArgs e)
        {
            this.drResult = MessageBox.Show(
                                          "        This cart is being shipped empty", string.Empty
                                          , MessageBoxButtons.OKCancel);

            if (this.drResult == DialogResult.OK)
            {
                this.PerformInsert(true, sender, e);
                this.DisableButtons();

                Cursor.Position = new Point(635, 595);
            }
        }

        /// <summary>
        /// Function will perform insert if the gross wt is greater than tare wt
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformInsertIfGrossWtIsGreaterThanTareWt(object sender, EventArgs e)
        {
            MessageFormWithThreeButtons objMessageForm = new MessageFormWithThreeButtons();
            objMessageForm.Message = "Please select an item before weighing a loaded cart.";
            objMessageForm.ShowDialog();

            this.drResult = objMessageForm.DrResult;

            if ((this.drResult == DialogResult.OK)
                || (this.drResult == DialogResult.Cancel))
            {
                this.btnNextItem.Select();
                return;
            }
            else if (this.drResult == DialogResult.Yes)
            {
                this.PerformInsert(false, sender, e);
                this.DisableButtons();

                this.InsertErrorlog(this.objOutgoingCleanLinenItem.OutgoingCleanNumber
                    , " - Empty cart processed, when the gross wt. was greater than tare wt.");
            }
        }

        /// <summary>
        /// Function will perform scale click action
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 25-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformScale(object sender, EventArgs e)
        {
            this.PerformInsert(true, sender, e);

            this.DisableButtons();
            this.btnNextItem.Enabled = false;
            this.btnDiscards.Enabled = false;
            this.scaleClickFlag = false;

            this.grossWeight = 0;
            this.lblGrossNumber.Text = "0";
            this.lblNetNumber.Text = "0";

            this.preserveredGrossWt = 0;
        }

        private void CancelScaleWtThread()
        {
            if (bwReadScaleWt_CartID != null)
            {
                if (this.bwReadScaleWt_CartID.IsBusy)
                {
                    bwReadScaleWt_CartID.WorkerSupportsCancellation = true;
                    bwReadScaleWt_CartID.CancelAsync();
                    bwReadScaleWt_CartID.Dispose();
                }
            }
        }

        private void CancelRFIDThread_CartID()
        {
            try
            {
                if (bwReadRFID_CartID != null)
                {
                    if (this.bwReadRFID_CartID.IsBusy)
                    {
                        bwReadRFID_CartID.WorkerSupportsCancellation = true;
                        bwReadRFID_CartID.CancelAsync();
                        bwReadRFID_CartID.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                this.serialPortRFID_CartID.Close();
                this.serialPortRFID_CartID.Dispose();
                GC.Collect();
            }
        }

        /// <summary>
        /// Modified By: Ravi K     Date:22nd July 2013
        /// Remarks: validation Added to Avoid the 
        ///repetitive message due to unavailability of the port name
        ///under settings.
        /// </summary>
        private void RunRFIDThread_forCartId()
        {
            if (!this.readingRFID_CartID)
            {
                //validation Added by Ravi K on 22nd July 2013 to Avoid the 
                //repetitive message due to unavailability of the port name
                //under settings.
                if (this.isPortConfigured)
                {

                    InsertEventlog("this.rfidPort_CartID before" + this.rfidPort_CartID);
                    // Get port name
                    this.rfidPort_CartID = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);
                    InsertEventlog("this.rfidPort_CartID after" + this.rfidPort_CartID);
                    //BackgroundWorker 
                    if (bwReadRFID_CartID != null)
                    {
                        bwReadRFID_CartID.WorkerSupportsCancellation = true;
                        bwReadRFID_CartID.CancelAsync();
                        bwReadRFID_CartID.Dispose();
                    }

                    bwReadRFID_CartID = new BackgroundWorker();
                    bwReadRFID_CartID.DoWork += new DoWorkEventHandler(bwReadRFID_CartID_DoWork);
                    bwReadRFID_CartID.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bwReadRFID_CartID_RunWorkerCompleted);
                    bwReadRFID_CartID.RunWorkerAsync();
                }
            }
        }

        int latestGrWt = 0;
        /// <summary>
        /// Function will perform next click action
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By : Ravi K        Date : 08th Oct 2013
        /// Mod Reason  : Added line to make barcode textbox empty
        ///               after completing the cart processing.
        /// </summary>
        private void PerformNextCartClick(object sender, EventArgs e)
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                if (this.scaleClickFlag)
                {
                    this.PerformScale(sender, e);

                    this.isWeightManualyEntered = false;

                    this.preservedRfidData_CartID = this.rfidData_CartID;

                    this.txtCartID.Text = string.Empty;
                    this.txtCartID.ForeColor = Color.Black;
                    this.isCartManuanlyEntered = true;
                    this.lblRFIDCode1.Text = string.Empty;
                    this.rfidData_CartID = string.Empty;
                    this.txtBarcodeValue.Text = string.Empty;

                    if (!this.readingWeight_CartID)
                    {
                        latestGrWt = this.GetScaleWeight();
                    }
                    else
                    {
                        latestGrWt = this.grossWeight;
                    }

                    if ((!string.IsNullOrEmpty(Convert.ToString(latestGrWt)))
                        && (Convert.ToString(latestGrWt) != "0"))
                    {
                        if (bwReadScaleWt_CartID != null)
                        {
                            bwReadScaleWt_CartID.WorkerSupportsCancellation = true;
                            bwReadScaleWt_CartID.CancelAsync();
                            bwReadScaleWt_CartID.Dispose();
                        }

                        bwReadScaleWt_CartID = new BackgroundWorker();
                        bwReadScaleWt_CartID.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
                        bwReadScaleWt_CartID.RunWorkerCompleted +=
                            new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
                        bwReadScaleWt_CartID.RunWorkerAsync();
                    }
                    else
                    {
                        this.RunRFIDThread_forCartId();
                    }
                }
                else
                {
                    Classes.Common.ShowMessage(
                    "Weigh cart to prior to removing from scale.");
                    this.btnScale.Select();
                }
            }
            else
            {
                if ((this.grossWeight == VC.ToInt32(this.lblTareNumber.Text.Trim()))
                    || (this.grossWeight == 0))
                {
                    this.PerformInsertIfGrossWtIsZero(sender, e);
                }
                else if ((this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim()))
                    && (this.dgvItemsList.Rows.Count == 0))
                {
                    this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);
                }
            }
        }

        void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.RunRFIDThread_forCartId();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        void bwReadScaleWt_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (latestGrWt != 0)
                {
                    do
                    {
                        int wt = 0;

                        if (!this.readingWeight_CartID)
                        {
                            wt = this.GetScaleWeight();
                        }
                        else
                        {
                            wt = this.grossWeight;
                        }

                        if ((!string.IsNullOrEmpty(Convert.ToString(wt)))
                            && (Convert.ToString(wt) != "0"))
                        {
                            if (Convert.ToInt32(wt) < 25)
                            {
                                MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
                                break;
                            }
                            else
                            {
                                latestGrWt = Convert.ToInt32(wt);
                            }
                        }
                        else
                        {
                            Thread.Sleep(2000);

                            int wtNew = 0;

                            if (!readingWeight_CartID)
                            {
                                wtNew = this.GetScaleWeight();
                            }
                            else
                            {
                                wtNew = this.grossWeight;
                            }

                            if (!readingWeight_CartID)
                            {
                                wtNew = this.GetScaleWeight();
                            }
                            else
                            {
                                wtNew = this.grossWeight;
                            }

                            if ((!string.IsNullOrEmpty(Convert.ToString(wtNew)))
                                && (Convert.ToString(wtNew) != "0"))
                            {
                                if (Convert.ToInt32(wtNew) < 25)
                                {
                                    MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
                                    break;
                                }
                                else
                                {
                                    latestGrWt = Convert.ToInt32(wtNew);
                                }
                            }
                            else
                            {
                                latestGrWt = -1;
                            }
                        }
                    } while ((latestGrWt != 0) && (latestGrWt != -1));
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will check whehter cart data is complete.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckCartData()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                validFlag = false;
            }

            //Added by Ravi K on 26th Sep 2013
            //to check the barcode value existence in the DB.
            if ((string.IsNullOrEmpty(this.txtBarcodeValue.Text)) && (this.MachineName == "CP1"))
            {
                validFlag = false;
            }
            else if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text))
            {
                validFlag = true;
            }

            if (validFlag)
            {
                if (this.lblCartColor.Text == "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                {
                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Edit, 203, 148, 19, 85
                        , 100, 85, "Edit", "OK", 173, 37, "Cart data incomplete.", Enums.MessageFormEnum.CartDataIncomplete
                        , 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        validFlag = false;
                    }
                    else
                    {
                        validFlag = true;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function does necessary settings after inserting current data for outgoing clean.
        /// Created By  : Suvarna S.    Date : 06-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void NextCartSettings()
        {
            this.btnSelectCustomer.Enabled = true;
            this.btnSelectCustomerDivision.Enabled = true;
            this.btnSelectCartID.Enabled = true;
            this.btnEditCart.Enabled = true;
            this.btnBag.Enabled = true;
            this.txtCartID.Enabled = true;
            this.btnNextCart.Enabled = true;
            this.btnPrintTicket.Enabled = true;
            this.btnScale.Enabled = true;
            this.btnManualWtEntry.Enabled = true;
            this.btnClose.Enabled = true;
            if (!String.IsNullOrEmpty(this.txtCartID.Text))
            {
                this.preserverdHumanReadableCartID = Convert.ToInt32(this.txtCartID.Text.Trim());
            }
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.lblCartColor.Text = string.Empty;
            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");
            //Added by Ravi K on 21st Aug 2013 for enabling the button when the customer is 
            //Selected and had a last cart processed.
            this.btnEditLastCart.Enabled = true;

            this.lblGrossNumber.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";

            this.chkPortableHangerBar.Checked = false;

            //this.dgvItemsList.Rows.Clear();

            //this.txtCartID.Select();
            this.txtBarcodeValue.Text = string.Empty;
            this.txtBarcodeValue.Select();

            //this.lblHangerWeight.Text = "";
            //this.chkPortableHangerBar.Checked = false;

            //added by umesh on 29/01/2024
            this.discardItemDescription = "";

            //this.resetHangerBarcodeControls();

            this.GetPendingManifestCartsForCustomerAndDivision(false);
        }

        /// <summary>
        /// Function gets outgoing clean details from the database for selected customer.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 29-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns> Function makes changes in datatable as per client requirement 
        /// and returns datatable modified
        /// </returns>
        private DataTable DeliveryManifest(bool allCustomers)
        {
            this.emptyCarts = 0;
            this.loadedCarts = 0;

            List<Entities.OutgoingCleanView> objOutgoingClean = new List<Entities.OutgoingCleanView>();

            if (!allCustomers)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(this.customerID);
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(0);
            }

            DataTable dtOC = new DataTable();

            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                dtOC = Classes.Common.ListToDataTable(objOutgoingClean);
                dtOC.Columns.Add("No", typeof(System.Int32));
                dtOC.Columns.Add("Items");
                dtOC.Columns.Add("BillingMethod");
                dtOC.Columns.Add("Qty");

                int number = 1;
                if ((dtOC != null) && (dtOC.Rows.Count > 0))
                {
                    foreach (DataRow dtRowOC in dtOC.Rows)
                    {
                        if (string.IsNullOrEmpty((dtRowOC["CartColor"]).ToString()))
                        {
                            dtRowOC["CartColor"] =
                                BL.Cart.GetCartColor(VC.ToInt32(dtRowOC["HumanReadableCartID"]));
                        }

                        if (string.IsNullOrEmpty((dtRowOC["BillingMethod"]).ToString()))
                        {
                            dtRowOC["BillingMethod"] = BL.LinenItemsExpected.GetBillingMethod(
                                this.customerID, VC.ToInt32(dtRowOC["OutgoingCleanID"]));
                        }

                        dtRowOC["No"] = number;
                        List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem
                            = new List<Entities.OutgoingCleanLinenItemsWithName>();
                        objOutgoingCleanLinenItem =
                            BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                            VC.ToString(dtRowOC["OutgoingCleanNumber"]));

                        if (objOutgoingCleanLinenItem != null)
                        {
                            DataTable dtItems =
                                Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                            DataView dvFilter = dtItems.DefaultView;
                            dvFilter.RowFilter = "LinenItemID <> 0";
                            dtItems = dvFilter.ToTable();

                            dtItems.DefaultView.ToTable(true, "LinenItemID");

                            if ((dtItems != null) && (dtItems.Rows.Count > 0))
                            {
                                foreach (DataRow dtRowItem in dtItems.Rows)
                                {
                                    string[] itemCodes = VC.ToString(dtRowOC["Items"]).Trim().Split(' ');

                                    if (!itemCodes.Contains(VC.ToString(dtRowItem["Abbreviation"])))
                                    {
                                        dtRowOC["Items"] = dtRowOC["Items"] + " " + dtRowItem["Abbreviation"];
                                        dtRowOC["Qty"] = dtRowItem["Quanity"];
                                    }
                                }

                                this.loadedCarts = this.loadedCarts + 1;
                            }
                            else
                            {
                                dtRowOC["Items"] = ">>>Empty Cart<<<";
                                this.emptyCarts = this.emptyCarts + 1;
                            }
                        }

                        number++;
                    }
                }
            }

            return dtOC;
        }

        /// <summary>
        /// Function will get data from outgoing clean cart table
        /// for which manifest is pending.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetPendingManifestCartsForCustomerAndDivision(bool allCustomers)
        {
            DataTable dtOC = this.DeliveryManifest(allCustomers);
            dtOC.Columns.Add("NWt", typeof(decimal));
            dtOC.Columns.Add("GWt", typeof(decimal));
            dtOC.Columns.Add("TWt", typeof(decimal));

            if ((dtOC != null) && (dtOC.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtOC.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                    {
                        dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                    {
                        dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                    }
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                    {
                        dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                    }
                }

                DataView dvSort = dtOC.DefaultView;
                dvSort.Sort = "No DESC";
                dtOC = dvSort.ToTable();

                this.dgvPendingManifest.DataSource = null;
                this.dgvPendingManifest.DataSource = dtOC;
                this.SetPendingManifestGrid();

                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.btnCreateDM.Enabled = true;
                    this.btnRefresh.Enabled = true;
                    this.btnEditCartContents.Enabled = true;
                }
            }
            else
            {
                this.btnCreateDM.Enabled = false;
                this.btnRefresh.Enabled = false;
                this.btnEditCartContents.Enabled = false;
                this.dgvPendingManifest.DataSource = null;
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
            }
        }

        /// <summary>
        /// Function sets visibility and header text of datagridview.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetVisibilityAndHeaderText()
        {
            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = true;
            }
            else
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
            }

            this.dgvPendingManifest.Columns["ColorVisual"].Visible = false;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].Visible = false;
            this.dgvPendingManifest.Columns["CustomerID"].Visible = false;
            this.dgvPendingManifest.Columns["IsCartManualyEntered"].Visible = false;
            this.dgvPendingManifest.Columns["DeliverToName"].HeaderText = "Customer";
            this.dgvPendingManifest.Columns["CustomerDivisionID"].Visible = false;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvPendingManifest.Columns["MachineReadableCartID"].Visible = false;
            this.dgvPendingManifest.Columns["CartsCompleted"].Visible = false;
            this.dgvPendingManifest.Columns["GrossWeight"].Visible = false;
            this.dgvPendingManifest.Columns["TareWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NetWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NWt"].HeaderText = "Net Wt.";
            this.dgvPendingManifest.Columns["GWt"].HeaderText = "Gross Wt.";
            this.dgvPendingManifest.Columns["TWt"].HeaderText = "Tare Wt.";
            this.dgvPendingManifest.Columns["Manifested"].Visible = false;
            this.dgvPendingManifest.Columns["IsDeleted"].Visible = false;
            this.dgvPendingManifest.Columns["UserID"].Visible = false;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].Visible = false;
            this.dgvPendingManifest.Columns["EntityState"].Visible = false;
            this.dgvPendingManifest.Columns["EntityKey"].Visible = false;
            this.dgvPendingManifest.Columns["Items"].HeaderText = "Linen Item Code(s)";
            this.dgvPendingManifest.Columns["No"].HeaderText = "Seq.";
            this.dgvPendingManifest.Columns["BillingMethod"].Visible = false;
            this.dgvPendingManifest.Columns["Qty"].Visible = false;
            this.dgvPendingManifest.Columns["CartColor"].HeaderText = "Cart Color";
            this.dgvPendingManifest.Columns["OutgoingCleanNumber"].Visible = false;
        }

        /// <summary>
        /// Function set display index of datagridview columns.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDisplayIndex()
        {
            this.dgvPendingManifest.Columns["No"].DisplayIndex = 0;
            this.dgvPendingManifest.Columns["DeliverToName"].DisplayIndex = 1;
            this.dgvPendingManifest.Columns["Division"].DisplayIndex = 2;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].DisplayIndex = 3;
            this.dgvPendingManifest.Columns["CartColor"].DisplayIndex = 4;
            this.dgvPendingManifest.Columns["Items"].DisplayIndex = 5;
            this.dgvPendingManifest.Columns["NWt"].DisplayIndex = 6;
            this.dgvPendingManifest.Columns["GWt"].DisplayIndex = 7;
            this.dgvPendingManifest.Columns["TWt"].DisplayIndex = 8;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].DisplayIndex = 9;
            this.dgvPendingManifest.Columns["CustomerID"].DisplayIndex = 10;
            this.dgvPendingManifest.Columns["CustomerDivisionID"].DisplayIndex = 11;
            this.dgvPendingManifest.Columns["MachineReadableCartID"].DisplayIndex = 12;
            this.dgvPendingManifest.Columns["CartsCompleted"].DisplayIndex = 13;
            this.dgvPendingManifest.Columns["GrossWeight"].DisplayIndex = 14;
            this.dgvPendingManifest.Columns["TareWeight"].DisplayIndex = 15;
            this.dgvPendingManifest.Columns["NetWeight"].DisplayIndex = 16;
            this.dgvPendingManifest.Columns["Manifested"].DisplayIndex = 17;
            this.dgvPendingManifest.Columns["IsDeleted"].DisplayIndex = 18;
            this.dgvPendingManifest.Columns["UserID"].DisplayIndex = 19;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].DisplayIndex = 20;
            this.dgvPendingManifest.Columns["EntityState"].DisplayIndex = 21;
            this.dgvPendingManifest.Columns["EntityKey"].DisplayIndex = 22;
        }

        /// <summary>
        /// Function sets width of datagridview columns.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetWidth()
        {
            this.dgvPendingManifest.Columns["DeliverToName"].Width =
                ((this.dgvPendingManifest.Width * 15) / 100);
            this.dgvPendingManifest.Columns["HumanReadableCartID"].Width =
                ((this.dgvPendingManifest.Width * 8) / 100);
            this.dgvPendingManifest.Columns["Division"].Width =
               ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["Items"].Width =
                ((this.dgvPendingManifest.Width * 14) / 100);
            this.dgvPendingManifest.Columns["No"].Width =
                ((this.dgvPendingManifest.Width * 8) / 100);
            this.dgvPendingManifest.Columns["CartColor"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["NWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["GWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
            this.dgvPendingManifest.Columns["TWt"].Width =
                ((this.dgvPendingManifest.Width * 9) / 100);
        }

        /// <summary>
        /// Function does necessary grid settings.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// Mod Reason  :
        /// </summary>
        private void SetPendingManifestGrid()
        {
            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    row.Cells["CartColor"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                               Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                    row.Cells["CartColor"].Style.ForeColor = foreColor;
                }

                if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                    if (!string.IsNullOrEmpty(machID))
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                    }
                }
            }

            this.SetVisibilityAndHeaderText();
            this.SetDisplayIndex();
            this.SetWidth();

            this.dgvPendingManifest.Columns["No"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["No"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvPendingManifest.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
                if (row.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                {
                    row.Cells["Items"].Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    Font fnt = new System.Drawing.Font("Sans Serif", 9);

                    row.Cells["Items"].Style.Font = fnt;
                }
            }

            this.dgvPendingManifest.Columns["NWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["GWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["TWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Format = "#,#";

            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["NWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["GWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["TWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By : Ravi K        Date : 25th July 2013
        /// Mod Reason  : Added the Menu Text Changes as the Cart Packer will be accessed
        ///               from CS-New as well as from the production Menu.
        ///               Also included Timer functionality to alternate the
        ///               customer button back color.
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
            GetPlantNameFromTextFile();


            //Written the below case statement by Ravi K on 05th Mar 2014 to 
            //implement the functionality of fetching and displaying the 
            //tracked items name and item count for physical quantities.

            //Added by Umesh : 15/02/2023 -- As per transaction enum switch case will execute
            switch (transactionEnum)
            {
                //Added by Umesh : 15/02/2023 --- for tracked items
                case Enums.TransactionTypeEnum.TrackedItem:

                    this.GetTrackedItemDetails(this.trackedLinenItemID);
                    break;

                default:
                    //Changed the name from Clean Shipping New to Clean Shipping as per the name changes done 
                    //to the title of the Form by Ravi K on 04th Aug 2013
                    if (this.menuName.Contains("Clean Shipping"))
                    {
                        this.Text = string.Empty;
                        this.Text = Classes.Common.FormCaption(this.menuName.Replace("[Create]", "\\" + this.titleText + " [Create]"));
                        this.titleText = string.Empty;
                    }
                    else
                    {
                        this.Text = string.Empty;
                        this.Text = Classes.Common.FormCaption(menuName + "\\" + Text + "[Create]");
                        this.titleText = string.Empty;
                    }
                    break;
            }
            //Added by Ravi K on 25th July 2013 as Richard requested to alternate the back color when the Cart Packer screen 
            //is opened from the Production menu only
            //Changed the name from Clean Shipping New to Clean Shipping as per the name changes done 
            //to the title of the Form by Ravi K on 04th Aug 2013
            if (!(this.Text.Contains("Clean Shipping")))
            {
                System.Windows.Forms.Timer myTimer = new System.Windows.Forms.Timer();
                myTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
                myTimer.Interval = 500;
                myTimer.Start();
            }

            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartColor.Text = string.Empty;

            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");
            this.txtCartID.Enabled = false;
            this.txtBarcodeValue.Enabled = false;
            this.dgvItemsList.Rows.Clear();

            //Added by Ravi K on 17th July 2013
            //to valdiate the selected customer and set the 
            //customer as the active customer when Cart Packer Form is opened
            //from the CS-New Screen.
            if (this.customerID != 0)
            {
                OnSelectCustomerClick();
                this.RunRFIDThread_forCartId();
            }
            else
            {
                this.btnSelectCustomer.Text = "&Select Customer";
                this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                this.txtCartID.Enabled = false;
            }
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.isHangerBarManuanlyEntered = true;
            this.dgvPendingManifest.DataSource = null;
            this.btnCreateDM.Enabled = false;
            this.btnRefresh.Enabled = false;
            this.btnEditCartContents.Enabled = false;
            this.btnTrackedItems.Enabled = false;

            this.dgvPendingManifest.Columns["Delete"].Visible = false;

            this.GetPendingManifestCartsForCustomerAndDivision(true);

            this.VisibleCart(false, 0, false);

            if (string.IsNullOrEmpty(this.outgoingCleanNumber))
            {
                this.outgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
            }
            else
            {
                this.ModifyCartContents();
            }

            //Added by Ravi K on 19tbh Aug 2013 to disable the Controls on the basis 
            //of the operation either Edit/Create that will be performed by the user.
            if (this.Operation == OperationEnum.Edit)
            {
                this.btnSelectCustomer.Enabled = false;
                this.btnSelectCustomerDivision.Enabled = false;
                this.txtCartID.Enabled = false;
            }
            else
            {
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                //this.txtCartID.Enabled = true;
            }

            //Written by Ravi K on 04th Oct 2013 
            //to change the focus to the relevant textbox on the
            //basis of the PCName that appeared in the text file.
            if ((this.machineName == "CP1") || (this.machineName == "Cp1")
                || (this.machineName == "cp1") || (this.machineName == "cP1"))
            {
                this.txtBarcodeValue.Focus();
            }
            else
            {
                this.txtCartID.Focus();
            }

            //Added by Ravi K to change the alignment of Linen Item Header to Left on 6th Jan 2014
            this.dgvItemsList.Columns["Item"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleLeft;
            this.dgvItemsList.Columns["GrossWt"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleRight;
            //Added by Ravi K on 09th Jan 2014
            if (!this.btnDiscards.Enabled)
            {
                this.btnDiscards.BackColor = Color.LightGray;
                this.btnDiscards.ForeColor = Color.Black;

            }
        }

        private void ModifyCartContents()
        {

            if (this.editCartContents)  // Reading it here
            {

            }
            this.editCartContents = true;
            


            this.scaleClickFlag = true;

            this.EnableDisableControls(true);
            this.EnableButtons(true);

            List<Entities.OutgoingCleanView> objOutgoingCleanView = new List<OutgoingCleanView>();
            objOutgoingCleanView = BL.OutgoingClean.OutgoingCleanViewSelectForOutgoingCleanNumber(
                this.outgoingCleanNumber);

            DataTable dtOutgoingCleanHeaderInfo = Classes.Common.ListToDataTable(objOutgoingCleanView);

            if ((dtOutgoingCleanHeaderInfo != null) && (dtOutgoingCleanHeaderInfo.Rows.Count > 0))
            {
                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"])))
                {
                    this.customerID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"]);
                    this.btnSelectCustomer.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["DeliverToName"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"])))
                {
                    this.divisionID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"]);
                    this.btnSelectCustomerDivision.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["Division"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"])))
                {
                    this.isCartManuanlyEntered = Convert.ToBoolean(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"])))
                {
                    this.humanReadableCartID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);
                    this.txtCartID.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);

                    if (this.isCartManuanlyEntered)
                    {
                        string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text));

                        if (!string.IsNullOrEmpty(machID))
                        {
                            this.txtCartID.ForeColor = Color.Red;
                        }
                        else
                        {
                            this.txtCartID.ForeColor = Color.Purple;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"])))
                {
                    this.machineReadableCartID = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])))
                {
                    this.grossWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                                        dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                    this.grossWeightOfCartContentChange = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                                                            dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                    this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])))
                {
                    this.tareWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                        dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])));
                    this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                    this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])))
                {
                    this.netWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                        dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])));
                    this.lblNetNumber.Text = Convert.ToString(this.netWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"])))
                {
                    this.lblCartColor.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CartColor"]);

                    this.cartColor = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"]);
                    this.VisibleCart(true, 0, false);
                    this.SetBackcolorOfCartColor(true, this.cartColor);
                }

                this.dgvItemsList.Rows.Clear();

                List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItemsView =
                    new List<vwOutgoingCleanLinenItem>();
                objOutgoingCleanLinenItemsView = BL.OutgoingClean.
                    OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(this.outgoingCleanNumber);

                DataTable dtOutgoingCleanDetailInfo = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsView);

                if ((dtOutgoingCleanDetailInfo != null) && (dtOutgoingCleanDetailInfo.Rows.Count > 0))
                {
                    int preservedBillMethod = 0;

                    foreach (DataRow dtRow in dtOutgoingCleanDetailInfo.Rows)
                    {
                        this.dgvItemsList.Rows.Add();
                        DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItem"])))
                        {
                            dgvRow.Cells["Item"].Value = dtRow["LinenItem"];
                        }
                        else
                        {
                            dgvRow.Cells["Item"].Value = "Sub Total";
                            dgvRow.Cells["Item"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            Font fnt = new System.Drawing.Font("Sans Serif", 9, FontStyle.Bold);
                            dgvRow.Cells["Item"].Style.Font = fnt;
                            dgvRow.Cells["NetWeight1"].Style.Font = fnt;
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                            && (VC.ToString(dtRow["Quanity"]) != "0"))
                        {
                            dgvRow.Cells["Qty"].Value = dtRow["Quanity"];
                            this.quantity = Convert.ToInt32(dtRow["Quanity"]);
                        }
                        else
                        {
                            dgvRow.Cells["Qty"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                        {
                            if (Convert.ToInt32(dtRow["BillingMethod"]) == 1)
                            {
                                dgvRow.Cells["txtCalculated"].Value = "C";
                            }
                            else
                            {
                                if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                                && (VC.ToString(dtRow["Quanity"]) != "0"))
                                {
                                    dgvRow.Cells["txtCalculated"].Value = "E";
                                }
                                else
                                {
                                    dgvRow.Cells["txtCalculated"].Value = string.Empty;
                                }
                            }
                        }
                        else
                        {
                            dgvRow.Cells["txtCalculated"].Value = string.Empty;
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                            && (VC.ToString(dtRow["NetWeight"]) != "0")
                            && (VC.ToString(dtRow["NetWeight"]) != "0.00"))
                        {
                            dgvRow.Cells["NetWeight1"].Value = VC.ToString(Math.Truncate(Convert.
                                                                ToDecimal(dtRow["NetWeight"])));
                        }
                        else
                        {
                            dgvRow.Cells["NetWeight1"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItemID"])))
                        {
                            dgvRow.Cells["ItemID"].Value = dtRow["LinenItemID"];
                        }
                        else
                        {
                            dgvRow.Cells["ItemID"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["AvgCleanPcWeight"])))
                        {
                            dgvRow.Cells["AvgClPcWeight1"].Value = dtRow["AvgCleanPcWeight"];
                            this.avgClPcWeight = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
                        }
                        else
                        {
                            dgvRow.Cells["AvgClPcWeight1"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                        {
                            dgvRow.Cells["BillMethod"].Value = dtRow["BillingMethod"];
                            preservedBillMethod = Convert.ToInt32(dtRow["BillingMethod"]);
                        }
                        else
                        {
                            dgvRow.Cells["BillMethod"].Value = preservedBillMethod;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["CostPerPoundInDollar"])))
                        {
                            dgvRow.Cells["ProcessCharge"].Value = dtRow["CostPerPoundInDollar"];
                        }
                        else
                        {
                            dgvRow.Cells["ProcessCharge"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["IsSingleItem"])))
                        {
                            dgvRow.Cells["IsSingleItem"].Value = dtRow["IsSingleItem"];
                        }
                        else
                        {
                            dgvRow.Cells["IsSingleItem"].Value = string.Empty;
                        }

                        dgvRow.Cells["Scaled"].Value = "1";
                        //Added by Ravi K on 23rd Aug 2013 to mark tinywt's.
                        dgvRow.Cells["IsTinyWt"].Value = "0";

                        this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

                        this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);
                    }
                }
            }

            decimal totNetWt = 0;

            foreach (DataGridViewRow row in this.dgvItemsList.Rows)
            {
                // Added by : Suvarna S.    Date : 22-Feb-2012
                // Reason   : To add data for calculated wt and percentage in item list
                int qty = 0;
                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["Qty"].Value)))
                {
                    qty = Convert.ToInt32(row.Cells["Qty"].Value);
                }

                decimal avgClPcWt = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["AvgClPcWeight1"].Value)))
                {
                    avgClPcWt = Convert.ToDecimal(row.Cells["AvgClPcWeight1"].Value);
                }

                decimal netWt = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                {
                    netWt = Convert.ToDecimal(row.Cells["NetWeight1"].Value);
                }

                if (qty > 0)
                {
                    row.Cells["CalculatedWt"].Value = Math.Round((qty * avgClPcWt), 1);
                    decimal percentage = 0;

                    if (netWt > 0)
                    {
                        //changed the calculation fromulae to netwt/Caclulated Net wt(qty *
                        //avg Cl.PCWt) by Ravi K on 6th Jan 2014 as per task 284
                        percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
                    }
                    else
                    {
                        percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                        totNetWt = totNetWt + (qty * avgClPcWt);
                    }

                    if (percentage < 0)
                    {
                        row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                    }
                    else
                    {
                        if (netWt > 0)
                        {
                            row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                            row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                            if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                            {
                                row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                            }
                        }
                    }
                }
                else
                {
                    row.Cells["CalculatedWt"].Value = Math.Round(totNetWt, 1);

                    decimal percentage = 0;
                    decimal netWt1 = Convert.ToDecimal(row.Cells["NetWeight1"].Value);

                    percentage = Math.Round((((totNetWt) / netWt1) - 1) * 100, 1);

                    if (percentage < 0)
                    {
                        row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                    }
                    else
                    {
                        row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                        if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                        {
                            row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                        }
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
                {
                    double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

                    if (percentageCalculation < 0)
                    {
                        percentageCalculation = percentageCalculation * -1;
                    }

                    if ((Convert.ToDouble(percentageCalculation) >= 0)
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.Blue;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                }
            }
        }

        /// <summary>
        /// Function will set cart icon control visibility
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void VisibleCart(bool visiblityFlag, int swivelQty, bool hangerBar)
        {
            this.lblCartID.Visible = visiblityFlag;
            this.lblTareWt.Visible = visiblityFlag;
            this.lblCartColor.Visible = visiblityFlag;
            this.shpWheelOne.Visible = visiblityFlag;
            this.shpWheelTwo.Visible = visiblityFlag;

            if (hangerBar)
            {
                lblHangerbarLine.Visible = true;
            }
            else
            {
                lblHangerbarLine.Visible = false;
            }

            System.Drawing.Font fontStyleOriginal = new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Regular);
            System.Drawing.Font fontStyle = new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Italic);

            if (swivelQty == 2)
            {
                this.shpWheelOne.Font = fontStyleOriginal;
                this.shpWheelTwo.Font = fontStyle;
            }
            else if (swivelQty == 4)
            {
                this.shpWheelOne.Font = fontStyle;
                this.shpWheelTwo.Font = fontStyle;
            }
        }

        /// <summary>
        /// Function will set cart icon backcolor and fore color of labes on it
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetBackcolorOfCartColor(bool colorFlag, string colorRGB)
        {
            if (!colorFlag)
            {
                this.lblCartColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                this.lblTareWt.ForeColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                this.lblCartID.ForeColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);

                this.lblCartColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));
                this.lblTareWt.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));
                this.lblCartID.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));
            }
            else
            {
                this.lblCartColor.BackColor = System.Drawing.ColorTranslator.FromHtml(
                       Classes.Common.ToHexColor(colorRGB));

                this.lblTareWt.BackColor = System.Drawing.ColorTranslator.FromHtml(
                       Classes.Common.ToHexColor(colorRGB));

                this.lblCartID.BackColor = System.Drawing.ColorTranslator.FromHtml(
                       Classes.Common.ToHexColor(colorRGB));

                System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                  Classes.Common.ToHexColor(colorRGB)));

                Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);
                this.lblCartColor.ForeColor = clrContras;
                this.lblTareWt.ForeColor = clrContras;
                this.lblCartID.ForeColor = clrContras;
            }
        }

        /// <summary>
        /// Function checks whether cart entered for outgoing clean is already cleaned out.
        /// Created By  : Suvarna S.    Date : 06-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>If it is already cleaned out then it returs false else returns true</returns>
        private bool CartExists()
        {
            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();
            objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelect(this.customerID
                , VC.ToInt32(this.txtCartID.Text.Trim()), this.divisionID);

            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Function gets cart details for cart entered like its tare wt and color 
        /// and sets to appropriate controls.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private bool GetCartDetails()
        {
            bool validColorFlag = true;

            if (!this.dmIsClicked)
            {
                this.humanReadableCartID = 0;

                if (this.txtCartID.Text.Trim().Length > 4)
                {
                    this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(
                        this.txtCartID.Text.Trim());
                }
                else
                {
                    this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                }

                List<Entities.Cart> objCart = new List<Entities.Cart>();
                objCart = BL.Cart.CartSelectSingle(VC.ToInt32(this.txtCartID.Text.Trim()));

                if ((objCart != null) && (objCart.Count > 0))
                {
                    //Added barcodevalue assignment by Ravi K on 30th Sep 2013
                    //to show the barcode avbl. for the entered Cart ID.
                    if (!string.IsNullOrEmpty(objCart[0].AssetTag))
                        this.txtBarcodeValue.Text = VC.ToString(objCart[0].AssetTag);
                    else
                        this.txtBarcodeValue.Text = VC.ToString(objCart[0].LinenMaster);
                    this.lblTareNumber.Text = VC.ToString(objCart[0].TareWeight);
                    this.lblTareWt.Text = VC.ToString(objCart[0].TareWeight);
                    this.lblCartColor.Text = VC.ToString(objCart[0].Color);

                    if (!string.IsNullOrEmpty(VC.ToString(objCart[0].ColorVisual)))
                    {
                        this.VisibleCart(true, Convert.ToInt32(objCart[0].SwivelQuantity)
                            , Convert.ToBoolean(objCart[0].HangerBar));
                        this.SetBackcolorOfCartColor(true, VC.ToString(objCart[0].ColorVisual));
                    }
                    else
                    {
                        this.VisibleCart(false, 0, false);
                        this.SetBackcolorOfCartColor(false, "255,255,255");
                    }

                    this.cartLeaveFlag = true;

                    string[] cartColors = BL.Customer.GetCartColorsForCustomer(this.customerID);

                    if (objCart[0].CurrentLocation != 1)
                    {
                        this.customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);
                        //Commented by Ravi K on 16th Apr 2014
                        //this.InsertEventlog("Warning: The last known location for this cart " + objCart[0].HumanRedableCartID +
                        //    "is: " + customerName);
                        //Commented by Ravi K as per the concern mentioned to stop 
                        //displayign the warnign when the current location is not plant as per task 
                        //#131.
                        //ActivateReportsForm objMessageForm = new ActivateReportsForm(
                        //    Enums.OperationEnum.Continue, 400, 148, 106, 85
                        //, 187, 85, "Continue", "Cancel", 370, 37
                        //, "Warning: The last known location for this cart is: " + customerName
                        //, Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                        //, 75, 25, 75, 25);
                        //objMessageForm.TopMost = true;
                        //objMessageForm.ShowDialog();

                        //this.drResult = objMessageForm.DrResult;

                        //if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
                        //{
                        //    return true;
                        //}
                        //else
                        //{
                        //    return false;
                        //}
                    }
                }
                else
                {
                    this.txtCartID.Select();
                }
            }

            return validColorFlag;
        }

        #region Commented
        //commented vy Ravi K on 26th Sep 2013 as per the skype
        //Convo. with Richard to remove the red halt message in CP.
        /// <summary>
        /// Created By: Ravi K      Date:25th Sep 2013
        /// Remarks: To make this functionality a common Functionality to be used 
        ///          in Cart Packer form
        /// </summary>
        //private bool HaltTCIS()
        //{
        //    bool isCartColorValid = false;

        //    ActivateReportsForm objMessageForm =
        //                new ActivateReportsForm(Enums.OperationEnum.Continue, 570, 258, 230, 175
        //                                    , 230, 175, "Continue", "Cancel", 540, 147
        //                                    , "TCIS has been HALTED! A major problem has been detected!\n\n " +
        //                                    "You are trying to process a cart through Cart Packer,\n whose last known " +
        //                                    "location, " + "''" + this.customerName.Trim() + "''" + ", does" +
        //                                    " not match the customer currently set up!\n\n " +
        //                                    "You cannot proceed without Owner-Level access credentials." +
        //                                    "\n While Entering the Cart"
        //                                    , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
        //                                    , 85, 35, 0, 0);
        //    objMessageForm.TopMost = true;
        //    objMessageForm.ShowDialog();
        //    this.drResult = objMessageForm.DrResult;

        //    if (this.drResult == DialogResult.OK)
        //    {
        //        LoginForm frmLogin = new LoginForm();
        //        frmLogin.TransactionType = TransactionTypeEnum.ILEnum;
        //        frmLogin.ShowDialog();

        //        if (frmLogin.ValidatedForIL)
        //        {
        //            frmLogin.Close();
        //            isCartColorValid = true;
        //        }
        //        else
        //        {
        //            frmLogin.Close();
        //            ActivateReportsForm objCancelMessageForm =
        //        new ActivateReportsForm(Enums.OperationEnum.Continue, 510, 198, 205, 125
        //            , 205, 125, "", "Cancel", 480, 97
        //            , "Cannot Proceed to use this Cart without Owner-Level access credentials.\n " +
        //            "As the Cart You are trying to process through Cart Packer,\n belongs to " +
        //            " ''" + this.customerName.Trim() + "''" + " \n"
        //            , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
        //            , 0, 0, 85, 35);
        //            objCancelMessageForm.ShowDialog();
        //            isCartColorValid = false;
        //        }
        //    }
        //    return isCartColorValid;
        //}
        #endregion Commented

        /// <summary>
        /// Function enables / disables buttons and cart id textbox based on boolean value provided.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void EnableDisableControls(bool flag)
        {
            this.txtCartID.Enabled = flag;
            this.btnSelectCartID.Enabled = flag;
            this.btnEditCart.Enabled = flag;
            this.btnBag.Enabled = flag;
            this.btnSelectCustomer.Enabled = flag;
            this.btnSelectCustomerDivision.Enabled = flag;
        }

        /// <summary>
        /// Function performs delete and edit operations for grid.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 06-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="colIndex">Checks which column is clicked</param>
        private void OnDataGridViewCellContentClick(int colIndex)
        {
            browEnter = false; //Added by Yogesh 5-June-2019 if user cancel to entered maunal/scale wt in that case Gross wt = 0 to avoid that we 
            // bRowenter set to false
            //bRowDelete condition added by Yogesh 3-may-2019 to log the deleted data
            //   if (isReasonableFlag) //added a condition if reasonability test fails,then add log entry of that item into log file
            //  WriteLog_CartPacker();

            bool isDeleted = bRowDelete = false;
            if (this.dgvItemsList.SelectedRows.Count > 0)
            {

                int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                if (this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected)
                {
                    int itemID = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                        Cells["ItemID"].Value);
                    //changed the colIndex value in the case statement ot 12 as per the new columns added int 
                    switch (colIndex)
                    {
                        case 13:
                            if (itemID != 0)
                            {
                                //Changed Column Name Weight to NetWeight1 as "WT" column refleted 
                                //zero/Null and Added the calucaltion for Net Weight number as well
                                //by Ravi K on 19th Aug 2013
                                if (!((string.IsNullOrEmpty(this.lblGrossNumber.Text))
                                    || (this.lblGrossNumber.Text == "0")))
                                {
                                    //Added by Ravi K on 22nd Aug 2013 to avoid the error that reflected 
                                    //while deleting an item with null value for
                                    //netweight.
                                    if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemsList.Rows[selectedIndex].
                                        Cells["NetWeight1"].Value)))
                                    {
                                        //Added by Ravi K on 28th May 2014 to avoid deduction in the existing 
                                        //Gross weights and net weights.
                                        if (this.isTcisNotHalted)
                                        {
                                            //Added by Ravi K on 23rd Aug 2013 to avoid the Calculation when Item 
                                            //with Tiny weights is deleted.
                                            //Modified by Ravi K on 26th Aug 2013 as the deleted row is updating 
                                            //the gross and net weights on the Top.

                                            if (VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].
                                               Cells["IstinyWt"].Value) == 0)
                                            {

                                                this.lblGrossNumber.Text =
                                                    VC.ToString(VC.ToInt32(this.lblGrossNumber.Text) -
                                                    (VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                                                    Cells["NetWeight1"].Value)));

                                                this.lblNetNumber.Text = VC.ToString(VC.ToInt32(this.lblNetNumber.Text) -
                                                    (VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                                                    Cells["NetWeight1"].Value)));
                                                //Added by yogesh 13-May-2019 to preserve the pervious gross wt
                                                // this.preserveredGrossWt = Convert.ToInt32(lblNetNumber.Text); I think wrong false
                                                this.preserveredGrossWt = Convert.ToInt32(this.lblGrossNumber.Text); //I think correct
                                                this.iPrevGrossWt = Convert.ToInt32(this.lblGrossNumber.Text); //Added Yogesh Gugale on 11-June-2019
                                            }
                                        }
                                    }
                                }


                                //bRowDelete condition added by Yogesh 3-may-2019 to log the deleted data
                                isDeleted = bRowDelete = bNoLogCustDataOnDelete = true;
                                sdtmRowDelete = GetCurrentDateTimeAndUser();
                                // if (isReasonableFlag == false) //To make a entry of 
                                //      bRowDelete = false; Yogesh Gugale 11-June-2019 comment the code to logged the deleted data
                                WriteLog_CartPacker();
                                //Added by Yogesh Gugale 12-June-2019 to restict to user to select the hanger bar invalid way
                                if (chkPortableHangerBar.Checked)
                                {
                                    //commented by Umesh while doing hanger bar enhancement
                                    //chkPortableHangerBar.Checked = false;
                                }
                                //commented by Umesh while doing hanger bar enhancement
                                //chkPortableHangerBar.Enabled = false;
                                this.dgvItemsList.Rows.RemoveAt(selectedIndex);
                                bRowDelete = false;
                                btnNextCart.Enabled = true;
                                isDeleted = true;


                            }
                            else
                            {
                                this.drResult = MessageBox.Show("      " +
                                "All items in current subtotal will be deleted."
                                , string.Empty, MessageBoxButtons.OKCancel);

                                if (this.drResult == DialogResult.OK)
                                {
                                    int rowCount = selectedIndex;
                                    bool isfirstSubtotal = true;

                                    for (int removeRowAt = rowCount; removeRowAt <= rowCount; removeRowAt--)
                                    {
                                        if (removeRowAt >= 0)
                                        {
                                            if (this.dgvItemsList.Rows[removeRowAt].Cells["Item"].Value == "Sub Total")
                                            {
                                                if (isfirstSubtotal)
                                                {
                                                    isfirstSubtotal = false;
                                                }
                                                else
                                                {
                                                    isfirstSubtotal = true;
                                                }
                                            }
                                            else
                                            {
                                                if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.
                                                    Rows[removeRowAt].Cells["NetWeight1"].Value)))
                                                {
                                                    isfirstSubtotal = false;
                                                }
                                                else
                                                {
                                                    isfirstSubtotal = true;
                                                }
                                            }

                                            if (!isfirstSubtotal)
                                            {
                                                this.dgvItemsList.Rows.RemoveAt(removeRowAt);
                                                rowCount--;
                                            }
                                            else
                                            {
                                                break;
                                            }
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }

                                    int netWt = 0;
                                    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                                    {
                                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWeight1"].Value)))
                                        {
                                            netWt = netWt + Convert.ToInt32(dgvRow.Cells["NetWeight1"].Value);
                                        }
                                    }

                                    this.lblNetNumber.Text = Convert.ToString(netWt);
                                    this.lblGrossNumber.Text = Convert.ToString(netWt + this.tareWeight);
                                }
                                else
                                {
                                    return;
                                }
                            }
                            break;

                        default:
                            break;
                    }

                    this.scaleClickFlag = false;
                }
                else
                {
                    if (this.dgvItemsList.Rows[selectedIndex].Cells["ItemID"].Value != null)
                    {
                        int itemID = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                            Cells["ItemID"].Value);

                        if (Convert.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["IsTrackedItem"].Value) != 1)
                        {
                            if (itemID != 0)
                            {
                                Classes.Common.ShowMessage("        " +
                                    "You can not delete this item.");
                            }
                            else if (Convert.ToString(this.dgvItemsList.Rows[selectedIndex].
                                Cells["Item"].Value) == "Sub Total")
                            {
                                Classes.Common.ShowMessage("        Sub total can not be deleted.");
                            }
                        }
                        else
                        {
                            this.CallTrackedItemsDisplayForm();
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("        Sub total can not be deleted.");
                    }

                    //written by Ravi K on 13th Mar 2014 to display the Tracked Item details when the cell in the CP is 
                    //clicked and it is a tracked Item
                    //if (this.dgvItemsList.Rows.Count > 0)
                    //{
                    //    if (this.dgvItemsList.Columns.Contains("IsTrackedItem"))
                    //    {
                    //        if (Convert.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["IsTrackedItem"].Value) == 1)
                    //        {
                    //            this.CallTrackedItemsDisplayForm();
                    //        }
                    //    }
                    //}
                    return;
                }
            }

            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.EnableDisableControls(false);

                this.billingMethod = VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                       Cells["BillMethod"].Value);

                this.preservedBillingMethod = this.billingMethod;

                //written by Ravi K on 25th Mar 2014 to display the Tracked Item details when the cell in the CP is 
                //clicked and it is a tracked Item
                if (this.dgvItemsList.Columns.Contains("IsTrackedItem") && (!isDeleted))
                {
                    if (Convert.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTrackedItem"].Value) == 1)
                    {
                        this.CallTrackedItemsDisplayForm();
                    }
                }
            }
            else
            {
                this.EnableDisableControls(true);
                this.lblGrossNumber.Text = "0";
                this.lblNetNumber.Text = "0";
                this.btnCancel.Enabled = true;
                if (dgvItemsList.Rows.Count > 0)
                {
                    this.btnCancel.Enabled = false;
                }
                this.preserveredGrossWt = 0;
            }
        }

        /// <summary>
        /// Function does settings on cancel click.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCancelClick()
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.drResult = MessageBox.Show("Any items must be deleted first", string.Empty
                    , MessageBoxButtons.OK);
                return;
            }
            else
            {
                this.btnClose.Enabled = true;
                this.lblGrossNumber.Text = "0";
                this.lblTareNumber.Text = "0";
                this.lblTareWt.Text = "0";
                this.lblNetNumber.Text = "0";
                this.lblCartColor.Text = string.Empty;
                this.VisibleCart(false, 0, false);
                this.SetBackcolorOfCartColor(false, "255,255,255");
                this.dgvItemsList.Rows.Clear();
                this.dgvItemsList.Refresh();
                this.txtCartID.Enabled = true;
                this.btnSelectCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                this.isCartManuanlyEntered = true;
                this.isHangerBarManuanlyEntered = true;
                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;
                this.btnNextItem.Enabled = false;
                this.btnNextCart.Enabled = false;
                this.btnCancel.Enabled = false;
                this.txtCartID.Select();
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.btnBag.Enabled = true;
                this.isWeightManualyEntered = false;
                this.lblRFIDCode1.Text = string.Empty;
                //Added by Ravi K on 13th Sep 2013 to default the billing method to 
                //allow the user to select any division after cancelling the current cart.
                this.preservedBillingMethod = 0;
                //Added by Ravi K on 09th Jan 2014
                this.btnDiscards.Enabled = false;

                if ((this.rfidData_CartID == null) && (string.IsNullOrEmpty(this.rfidData_CartID)))
                {
                    this.RunRFIDThread_forCartId();
                }
                else
                {
                    this.CancelRFIDThread_CartID();
                }

                //commented by Umesh on 25/11/2022
                //this.txtBarcodeValue.Text = string.Empty;
                
                this.txtBarcodeValue.Select();
                this.txtBarcodeValue.Text = "";
                this.chkPortableHangerBar.Checked = false;
                this.chkPortableHangerBar.Enabled = false;
                //if (this.txtBarcodeValue.Text != "")
                //{
                //    txtBarcodeValue.Select();
                //}
                //else
                //{
                //    txtBarcodeValue.Focus();
                //}

                //Added by Ravi K on 03rd Oct 2013
                this.isReadytoAssignBarcode = false;
                //Addedby Ravi K on 4th Oct 2013
                this.isBarcodeExisted = false;
                //Added by Ravi K on 25th Oct 2013 as per the 
                //concern raised as carts editor being displayed
                //after clicking cancel and then close buttons.
                this.txtCartID.Text = string.Empty;

                //Added by Umesh on 09/01/2024
                //this.chkPortableHangerBar.Enabled = true;
                
            }
            this.isWeightEntered = false;
        }

        /// <summary>
        /// Function will check whether the needs reasonability test or not.
        /// Created By  : Suvarna S.    Date : 18-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckReasonability()
        {
            bool requireReasonabilityTest = BL.Customer.DoesRequireReasonabilityTest(this.customerID);
            return requireReasonabilityTest;
        }

        /// <summary>
        /// Function checks whether the wt is reasonable if selected items billing method is count.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsWeightReasonable()
        {

            //Start Commented by yogesh 10-May-2019
            //As per Richard Inputs, he provide the document, that how to calculate the Reasonability test
            //After compare his steps with the below (existing steps) it was not match 
            //So I have commented the below things and implement the new fucntionality to calculate the Reasonability test

            //bool isReasonableFlag = true;   

            //if (this.CheckReasonability())
            //{
            //    // Get reasonability test tolerance percentage from global settings.
            //    int reasonabilityPercentage = VC.ToInt32(
            //    BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

            //    decimal netItemWeight = 0;

            //    int scalledCount = 0;

            //    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //    {
            //        if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //        {
            //            if (dgvRow.Cells["Scaled"].Value.ToString() == "1")
            //            {
            //               scalledCount++;
            //            }
            //        }
            //    }

            //    if (this.dgvItemsList.SelectedRows.Count > 0)
            //    {
            //        if (VC.ToDecimal(this.grossWeight) != 0)
            //        {
            //            netItemWeight = this.grossWeight - this.preserveredGrossWt;
            //        }
            //        else
            //        {
            //            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
            //        }

            //        decimal netItemWeightAc = 0;

            //        foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //        {
            //            if (string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //            {
            //                netItemWeightAc = netItemWeightAc + VC.ToDecimal(
            //                this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);
            //            }
            //        }
            //        decimal itemPhysicalCount = VC.ToDecimal(this.physicalCountValue);
            //        decimal netItemWeightTemp = 0;
            //        if (this.billingMethod == 1)
            //        {
            //            netItemWeightTemp = itemPhysicalCount * avgClPcWeight;
            //        }
            //        else
            //        {
            //            netItemWeightTemp = this.quantity * avgClPcWeight;
            //        }
            //        //decimal netItemWeightTemp = this.quantity * avgClPcWeight;

            //        if (netItemWeight != netItemWeightTemp)
            //        {
            //            if (reasonabilityPercentage != 0)
            //            {
            //                decimal netWeightCriteria = ((netItemWeightTemp * reasonabilityPercentage) / 100);
            //                decimal minNetWeight = netItemWeightTemp - netWeightCriteria;
            //                decimal maxNetWeight = netItemWeightTemp + netWeightCriteria;

            //                if ((minNetWeight <= netItemWeight) && (netItemWeight <= maxNetWeight))
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    Classes.Common.ShowMessage("Weight is not reasonable");
            //                    this.btnScale.Select();
            //                    isReasonableFlag = false;
            //                }
            //            }
            //            else
            //            {
            //                this.drResult = MessageBox.Show("Selected customer has reasonability test enabled" +
            //                    " and Reasonability percentage are not defined in system settings for selected." +
            //                    " Do you want to continue?", "", MessageBoxButtons.YesNo);

            //                if (this.drResult == System.Windows.Forms.DialogResult.Yes)
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    isReasonableFlag = false;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            isReasonableFlag = true;
            //        }
            //    }
            //    else
            //    {
            //        this.drResult = MessageBox.Show(
            //            "           This cart is being shipped empty", string.Empty
            //            , MessageBoxButtons.OKCancel);
            //        if (this.drResult == DialogResult.OK)
            //        {
            //            isReasonableFlag = true;
            //        }
            //        else
            //        {
            //            isReasonableFlag = false;
            //        }
            //    }
            //}

            //return isReasonableFlag;
            //Comment End Yogesh 

            isReasonableFlag = true;
            dActualNetWtItem = 0;
            dCalculatedNetWt = 0;
            dDifferenceInPer = 0;

            // Get reasonability test tolerance percentage from global settings.
            int reasonabilityPercentage = VC.ToInt32(
            BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

            if (this.dgvItemsList.SelectedRows.Count > 0)
            {
                //Step 1 : Calculate the Cal. Net Wt of an Item
                dCalculatedNetWt = Math.Round(this.physicalCountValue * avgClPcWeight, 1);

                //Added by Yogesh 30-May-2019 From CS if user wants to add item first he select the user and click on [Edit Cart Contents]
                //In that case prev gross wt was 0, so to get the last saved gross wt added the below condition
                if (this.Operation == OperationEnum.Edit)
                {
                    if (VC.ToDecimal(this.preserveredGrossWt) == 0)
                        this.preserveredGrossWt = Convert.ToInt32(lblGrossNumber.Text);
                }

                //Step 2 : Calculate the actual net wt
                if (VC.ToDecimal(this.preserveredGrossWt) == 0)
                {
                    //For the 1st item in a cart, take gross - tare
                    dActualNetWtItem = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                }
                else
                {
                    //For subsequent items, take gross - the previous gross
                    dActualNetWtItem = this.grossWeight - this.preserveredGrossWt;
                }

                //Step 3 : compare Actual net wt. to Calc. net wt. by following formula:  % Difference =  (Actual net wt. / calc. net wt. -1) * 100
                dDifferenceInPer = (((dActualNetWtItem / dCalculatedNetWt) - 1) * 100);

                //As per Richard inputs 13 May 2019 if ACPW <5 lbs, don't test reasonability
                //So check following condition
                if (dCalculatedNetWt < 5)
                    return isReasonableFlag;

                if (dActualNetWtItem != dCalculatedNetWt)
                {
                    if (reasonabilityPercentage != 0)
                    {

                        //step 4: test result against tolerance limit (currently set to 50%)  result must not be < -50% nor > +50%
                        if (dDifferenceInPer < reasonabilityPercentage)
                        {
                            if (dDifferenceInPer < (reasonabilityPercentage * -1))
                            {
                                //Classes.Common.ShowMessage("Selected item: " + this.linenItemName 
                                //                     + "\r\n       Quantity: " + this.physicalCountValue 
                                //                     + "\r\n           ACPW: " + this.avgClPcWeight 
                                //                     + "\r\n Calc. Net Wt: " + CalculatedNetWt 
                                //                     + "\r\n      Gross Wt: " + this.grossWeight 
                                //                     + "\r\n\r\n     Weight is not reasonable");
                                MessageBox.Show("Selected item : " + this.linenItemName
                                                       + "\r\n        Quantity : " + this.physicalCountValue
                                                       + "\r\n             ACPW : " + this.avgClPcWeight
                                                       + "\r\n   Calc.Net Wt : " + dCalculatedNetWt + "\r\n"
                                                       + "\r\nCurr.Gross Wt : " + this.grossWeight
                                                       + "\r\nPrev.Gross Wt : " + this.preserveredGrossWt
                                                       + "\r\nActual Net Wt : " + Math.Round(dActualNetWtItem, 2) + "\r\n"
                                                       + "\r\n             % Diff : " + Math.Round(dDifferenceInPer, 2) + " %" + "\r\n" + "\r\n"
                                                       + "\r\n* Re-enter the correct quantity"
                                                       + "\r\n* Re-enter the correct gross weight"
                                                       + "\r\n* Change to the correct item"
                                                       + "\r\n* Summon your supervisor"
                                                       , "Weight is not reasonable", MessageBoxButtons.OK, MessageBoxIcon.Error);

                                this.btnScale.Select();
                                isReasonableFlag = false;
                                //Added by Yogesh Gugale 12-June-2019 as per the richard inputs to det the reail time of reasonability test fails
                                sdtmReasonabilityFail = GetCurrentDateTimeAndUser();
                                //Added by Yogesh Gugale 12-June-2019 to restict to user to select the hanger bar invalid way
                                //commented by Umesh while doing hanger bar enhancement
                                //chkPortableHangerBar.Enabled = false;
                            }
                        }
                        else
                        {
                            //string str = "Selected item: " + this.linenItemName + " Quantity: " + this.physicalCountValue + " ACPW: " + this.avgClPcWeight + " Calc. Net Wt: " + CalculatedNetWt + " Gross Wt: " + this.grossWeight;
                            //  Classes.Common.ShowMessage("Selected item: " + this.linenItemName + " Quantity: " + this.physicalCountValue + " ACPW: " + this.avgClPcWeight + " Calc. Net Wt: " + CalculatedNetWt + " Gross Wt: " + this.grossWeight + "\t     Weight is not reasonable");
                            MessageBox.Show("Selected item : " + this.linenItemName
                                                       + "\r\n        Quantity : " + this.physicalCountValue
                                                       + "\r\n             ACPW : " + Math.Round(this.avgClPcWeight, 2)
                                                       + "\r\n   Calc.Net Wt : " + dCalculatedNetWt + "\r\n"
                                                       + "\r\nCurr.Gross Wt : " + this.grossWeight
                                                       + "\r\nPrev.Gross Wt : " + this.preserveredGrossWt
                                                       + "\r\nActual Net Wt : " + dActualNetWtItem + "\r\n"
                                                       + "\r\n             % Diff : " + Math.Round(dDifferenceInPer, 2) + " %" + "\r\n" + "\r\n"
                                                       + "\r\n* Re-enter the correct quantity"
                                                       + "\r\n* Re-enter the correct gross weight"
                                                       + "\r\n* Change to the correct item"
                                                       + "\r\n* Summon your supervisor"
                                                       , "Weight is not reasonable", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            this.btnScale.Select();
                            isReasonableFlag = false;
                            //Added by Yogesh Gugale 12-June-2019 as per the richard inputs to det the reail time of reasonability test fails
                            sdtmReasonabilityFail = GetCurrentDateTimeAndUser();
                            //Added by Yogesh Gugale 12-June-2019 to restict to user to select the hanger bar invalid way
                            //commented by Umesh while doing hanger bar enhancement
                            //chkPortableHangerBar.Enabled = false;
                        }

                    } //if (reasonabilityPercentage != 0)
                    else
                    {
                        this.drResult = MessageBox.Show("Selected customer has reasonability test enabled" +
                            " and Reasonability percentage are not defined in system settings for selected." +
                            " Do you want to continue?", "", MessageBoxButtons.YesNo);

                        if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                        {
                            isReasonableFlag = true;
                        }
                        else
                        {
                            isReasonableFlag = false;
                        }
                    }
                } // if (ActualNetWt_Item != CalculatedNetWt)
                else
                {
                    isReasonableFlag = true;
                }
            } // if (this.dgvItemsList.SelectedRows.Count > 0)
            else
            {
                this.drResult = MessageBox.Show(
                    "           This cart is being shipped empty", string.Empty
                    , MessageBoxButtons.OKCancel);
                if (this.drResult == DialogResult.OK)
                {
                    isReasonableFlag = true;
                }
                else
                {
                    isReasonableFlag = false;
                }
            }
            return isReasonableFlag;
        }

        /// <summary>
        /// Function calculates quantity if billing method is weight.
        /// When user clicks on scale to get weight, the function internally calls this function.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// to calculate quantity
        /// </summary>
        private void CalculateQuantity()
        {
            try
            {
                int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                this.avgClPcWeight = VC.ToDecimal(this.dgvItemsList.Rows[selectedIndex].
                    Cells["AvgClPcWeight1"].Value);
                this.preservedBillingMethod = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                    Cells["BillMethod"].Value);

                int scaledCount = 0;

                for (int count = 0; count <= this.dgvItemsList.Rows.Count - 1; count++)
                {
                    if (this.dgvItemsList.Rows[count].Cells["Scaled"].Value == null)
                    {
                        scaledCount++;
                    }
                }

                if (this.grossWeight != 0)
                {
                    if (scaledCount == 1)
                    {
                        if (this.billingMethod == 0)
                        {
                            decimal netItemWeight = 0;

                            if (this.dgvItemsList.SelectedRows.Count > 0)
                            {
                                if (VC.ToDecimal(this.lblGrossNumber.Text.Trim()) != 0)
                                {
                                    //Added by Ravi K on 23rd
                                    //Modified the Code to calculate the net weight by adding the validation
                                    //for tinyweight when the tinywt. is false.
                                    if (VC.ToInt32(this.dgvItemsList.
                                        Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IstinyWt"].Value) == 0)
                                    {
                                        //Commented by Ravi K on 13th Sep 2013
                                        //netItemWeight = this.grossWeight -
                                        //    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                        //Added by Ravi K on 20th Sep 2013 to restrict the user from 
                                        //allowing the program to proceed with gross less than the 
                                        //previous gross weights.
                                        if (!(VC.ToInt32(this.grossWeight) < this.prevNetWeight))
                                        {
                                            //Added by Ravi K on 13th Sep 2013 for allowing user to change the Item
                                            //Net wt's any no. of times.
                                            //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
                                            //Net Weight value for the item when there is a change in the current net weight
                                            //for the selected item that is being weighed.
                                            if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.Rows[selectedIndex]
                                                .Cells["NetWeight1"].Value))))
                                            && (this.grossWeight != 0) && (!(this.isWeightEntered)))
                                            {
                                                //Added by Ravi K on sep 2013 to avoid negative weights when the Tare wt. is equal to gross
                                                //when user intends to reprocess the cart for the correct weights.
                                                if ((this.grossWeight == VC.ToInt32(this.lblTareNumber.Text))
                                                    && (VC.ToInt32(dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value) == 0))
                                                {
                                                    netItemWeight = 1;
                                                }
                                                else
                                                {
                                                    netItemWeight = this.grossWeight -
                                                        VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                                    this.isWeightEntered = true;
                                                }

                                                this.InsertEventRFIDThreadlog("Calculate Quantity Tiny Wt=0 Condition: Case 0:"
                                                + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight
                                                + "     Tare Wt.:" + this.lblTareNumber.Text);
                                            }
                                            else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.Rows[selectedIndex]
                                                .Cells["NetWeight1"].Value))))
                                                && (this.isWeightEntered))
                                            {
                                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                                netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.Rows[selectedIndex]
                                                    .Cells["NetWeight1"].Value));
                                                this.isWeightEntered = true;
                                                //Commented by Ravi K on 16th Dec 2013 to avoid the Display of 1 as net weight
                                                //as this needs to be confirmed from Richard.
                                                ////Added by Ravi K on 16th Dec 2013 to Display 1 as net weight when the gross weight is
                                                ////Same as previous gross and Tiny Wt. is not true.
                                                //if (netItemWeight == 0)
                                                //{
                                                //    isTinyWtAdded = true;
                                                //    netItemWeight = 1;
                                                //}
                                                this.InsertEventRFIDThreadlog("Calculate Quantity Tiny Wt=0 Condition: Case 1:  " +
                                                "Cart ID:  " + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight
                                                + "     Tare Wt.:" + this.lblTareNumber.Text);
                                            }
                                            else if ((String.IsNullOrEmpty(VC.ToString(dgvItemsList.Rows[selectedIndex]
                                                .Cells["NetWeight1"].Value)))
                                                && (!(this.isWeightEntered)))
                                            {
                                                netItemWeight = this.grossWeight -
                                                    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                                //Added by Ravi K on 16th Oct 2013 to validate and alert the 
                                                //user if the netweights are tend to be considered negative.
                                                if (netItemWeight < 0)
                                                {
                                                    Classes.Common.ConfirmMessageOK("Current Gross Wt. (" + this.grossWeight + ") \nmust be " +
                                                        "greater than previous Gross Wt. (" + this.lblGrossNumber.Text.Trim() + ")");
                                                    bLessGrossWt = true;
                                                    bRowDelete = true;
                                                }
                                                else
                                                {
                                                    this.isWeightEntered = true;
                                                }
                                                this.InsertEventRFIDThreadlog("Calculate Quantity Tiny Wt=0 Condition: Case 2:    " +
                                                "   Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight
                                                + "     Tare Wt.:" + this.lblTareNumber.Text);
                                            }
                                            else
                                            {
                                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                                this.isWeightEntered = true;
                                                this.InsertEventRFIDThreadlog("Calculate Quantity Tiny Wt=0 Condition: Case 4:     " +
                                                "     Cart ID:"
                                                + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight
                                                + "     Tare Wt.:" + this.lblTareNumber.Text);
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Current Gross Wt.(" + this.grossWeight + ")\ncannot be Less than " +
                                                "the Gross Wt.(" + this.lblGrossNumber.Text.Trim() + ") of Previous Items",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        netItemWeight = VC.ToDecimal(this.lblNetNumber.Text);
                                    }
                                }
                                else
                                {

                                    //Written By Ravi K on 25th July 2013 to Validate the Scale Weight entered 
                                    //Manually and must be acceptable for a weight less than Tare weight +10
                                    //Added drResult to validate the Confirmation Q for Empty carts by Ravi K on 23rd Aug 2013
                                    if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 13)))
                                    {
                                        //changed by Ravi k on 20th Sep 2013 as an exception was raised for Object reference
                                        //during wt. entry thru scale.
                                        if (!isWeightManualyEntered)
                                        {
                                            netItemWeight = 0;
                                        }
                                        else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.OK)
                                            && (isWeightManualyEntered))
                                        {
                                            netItemWeight = 0;
                                        }
                                        else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.Cancel)
                                            && (isWeightManualyEntered))
                                        {
                                            netItemWeight = Convert.ToInt32(this.grossWeight) - Convert.ToInt32(this.lblTareNumber.Text);

                                        }
                                    }
                                    else
                                    {
                                        //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
                                        //Net Weight value for the item when there is a change in the current net weight
                                        //for the selected item that is being weighed.

                                        //netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                        if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
                                            Rows[selectedIndex].Cells["NetWeight1"].Value))))
                                    && (this.grossWeight != 0) && (!(this.isWeightEntered)))
                                        {
                                            netItemWeight = this.grossWeight -
                                                VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                            this.isWeightEntered = true;

                                            this.InsertEventRFIDThreadlog("Calculate Quantity Gross Wt label=0, Case 1: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                        }
                                        else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
                                            Rows[selectedIndex].Cells["NetWeight1"].Value))))
                                            && (this.isWeightEntered))
                                        {
                                            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                            netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
                                                Rows[selectedIndex].Cells["NetWeight1"].Value));
                                            this.isWeightEntered = true;
                                            this.InsertEventRFIDThreadlog("Calculate Quantity Gross Wt label=0, Case 2: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                        }
                                        else
                                        {
                                            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                            this.isWeightEntered = true;
                                            this.InsertEventRFIDThreadlog("Calculate Quantity Gross Wt label=0, Case 3: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                        }
                                    }
                                }

                                decimal netItemWeightAc = VC.ToDecimal(
                                this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);

                                if (netItemWeight != netItemWeightAc)
                                {
                                    if (this.avgClPcWeight != 0)
                                    {
                                        //Added by Ravi K on 26th Aug 2013 to make the calculation of quantity with 
                                        //Respect to the Net wt. in case of Items
                                        //whose gross weight was mentioned same as the prev. gross weight.
                                        if (VC.ToInt32(this.dgvItemsList.Rows
                                            [this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value) == 0)
                                        {
                                            this.quantity = VC.ToInt32(netItemWeight / this.avgClPcWeight);
                                        }
                                        else
                                        {
                                            netItemWeight = 1;
                                            this.quantity = VC.ToInt32(netItemWeight / this.avgClPcWeight);

                                        }
                                    }

                                    DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];
                                    //written by Ravi K on 10th Jan 2014 to display Quantity a "-"
                                    //when it is zero.
                                    if (quantity != 0)
                                    {
                                        if (isDiscardItem)  //Added Yogesh 6-June-2019 YDiscard
                                        {
                                            quantity = 0;
                                            dgvRow.Cells["Qty"].Value = string.Empty;
                                        }
                                        else
                                            dgvRow.Cells["Qty"].Value = String.Format("{0:#,###0}", this.quantity);
                                    }
                                    else
                                    {
                                        dgvRow.Cells["Qty"].Value = string.Empty;
                                    }

                                    dgvRow.Cells["txtCalculated"].Value = "E";
                                    dgvRow.Cells["NetWeight1"].Value = netItemWeight;
                                    //Added by Ravi K on 2nd Jan 2014 to remember the Physical Count Entry Mode
                                    //for each instance of the Item.
                                    dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;
                                    dgvRow.Cells["DiscardDescription"].Value = this.discardItemDescription;
                                }
                            }
                        }
                        else
                        {
                            decimal netItemWeight = 0;

                            if (this.dgvItemsList.SelectedRows.Count > 0)
                            {
                                if (VC.ToDecimal(this.lblGrossNumber.Text.Trim()) != 0)
                                {
                                    //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
                                    //Net Weight value for the item when there is a change in the current net weight
                                    //for the selected item that is being weighed.
                                    if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value))))
                                    && (this.grossWeight != 0) && (!(this.isWeightEntered)))
                                    {
                                        netItemWeight = this.grossWeight -
                                            VC.ToDecimal(this.lblGrossNumber.Text.Trim());

                                        if (this.dgvItemsList.Rows.Count == 1)
                                        {
                                            if (this.physicalCountEntryMode == 7)
                                            {
                                                netItemWeight = VC.ToDecimal(this.lblNetNumber.Text.Trim());
                                                //netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
                                                //    Rows[selectedIndex].Cells["NetWeight1"].Value));
                                            }
                                        }

                                        this.isWeightEntered = true;

                                        this.InsertEventRFIDThreadlog("Calculate Quantity Billing Method=1, Case 1: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                    }
                                    else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value))))
                                        && (this.isWeightEntered))
                                    {

                                        if (this.dgvItemsList.Rows.Count == 1)
                                        {
                                            if (this.physicalCountEntryMode == 7)
                                            {
                                                netItemWeight = VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                                netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
                                                    Rows[selectedIndex].Cells["NetWeight1"].Value));
                                            }
                                            else
                                            {
                                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                                                netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
                                                    Rows[selectedIndex].Cells["NetWeight1"].Value));

                                            }
                                        }
                                        this.isWeightEntered = true;

                                        this.InsertEventRFIDThreadlog("Calculate Quantity Billing Method=1, Case 2: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                    }
                                    else if ((String.IsNullOrEmpty(VC.ToString(dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value)))
                                        && (!this.isWeightEntered))
                                    {
                                        netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());

                                        //Added by Ravi K on 23rd Oct 2013 to validate and alert the 
                                        //user if the netweights are tend to be considered negative.
                                        if (netItemWeight < 0)
                                        {
                                            Classes.Common.ConfirmMessageOK("Current Gross Wt. (" + this.grossWeight + ") \nmust be " +
                                                "greater than previous Gross Wt. (" + this.lblGrossNumber.Text.Trim() + ")");
                                        }
                                        else
                                        {
                                            this.isWeightEntered = true;
                                        }
                                        this.InsertEventRFIDThreadlog("Calculate Quantity Billing Method=1, Case 3: " +
                                            "Condition: Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                                VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                                "  Net Weight:" + netItemWeight + "   Gross Weight:" + this.grossWeight +
                                                "     Tare Wt.:" + this.lblTareNumber.Text + ".");
                                    }
                                    else
                                    {
                                        netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                        this.isWeightEntered = true;
                                    }
                                }
                                else
                                {
                                    netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                    this.isWeightEntered = true;
                                }

                                DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];

                                dgvRow.Cells["NetWeight1"].Value = netItemWeight;
                                dgvRow.Cells["txtCalculated"].Value = "C";
                                //Added by Ravi K on 2nd Jan 2014 to remember the Physical Count Entry Mode
                                //for each instance of the Item.
                                dgvRow.Cells["PhysicalCountEntry"].Value = this.physicalCountEntryMode;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #region Commented on 23rd Sep 2013
        //private void CalculateQuantity()
        //{
        //    try
        //    {
        //        int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

        //        this.avgClPcWeight = VC.ToDecimal(this.dgvItemsList.Rows[selectedIndex].
        //            Cells["AvgClPcWeight1"].Value);
        //        this.preservedBillingMethod = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
        //            Cells["BillMethod"].Value);

        //        int scaledCount = 0;

        //        for (int count = 0; count <= this.dgvItemsList.Rows.Count - 1; count++)
        //        {
        //            if (this.dgvItemsList.Rows[count].Cells["Scaled"].Value == null)
        //            {
        //                scaledCount++;
        //            }
        //        }

        //        if (this.grossWeight != 0)
        //        {
        //            if (scaledCount == 1)
        //            {
        //                if (this.billingMethod == 0)
        //                {
        //                    decimal netItemWeight = 0;

        //                    if (this.dgvItemsList.SelectedRows.Count > 0)
        //                    {
        //                        if (VC.ToDecimal(this.lblGrossNumber.Text.Trim()) != 0)
        //                        {
        //                            //Added by Ravi K on 23rd
        //                            //Modified the Code to calculate the net weight by adding the validation
        //                            //for tinyweight when the tinywt. is false.
        //                            if (VC.ToInt32(this.dgvItemsList.
        //                              Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IstinyWt"].Value) == 0)
        //                            {
        //                                //Commented by Ravi K on 13th Sep 2013
        //                                //netItemWeight = this.grossWeight -
        //                                //    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                //Added by Ravi K on 20th Sep 2013 to restrict the user from 
        //                                //allowing the program to proceed with gross less than the 
        //                                //previous gross weights.
        //                                if (!(VC.ToInt32(this.grossWeight) < this.prevNetWeight))
        //                                {
        //                                    //Added by Ravi K on 13th Sep 2013 for allowing user to change the Item
        //                                    //Net wt's any no. of times.
        //                                    //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
        //                                    //Net Weight value for the item when there is a change in the current net weight
        //                                    //for the selected item that is being weighed.
        //                                    if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                      Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                                    && (this.grossWeight != 0) && (!(this.isWeightEntered)))
        //                                    {
        //                                        netItemWeight = this.grossWeight -
        //                                            VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                        this.isWeightEntered = true;
        //                                    }
        //                                    else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                      Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                                        && (this.isWeightEntered))
        //                                    {
        //                                        netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                        netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
        //                                          Rows[selectedIndex].Cells["NetWeight1"].Value));
        //                                        this.isWeightEntered = true;
        //                                    }
        //                                    else if ((String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                      Rows[selectedIndex].Cells["NetWeight1"].Value)))
        //                                        && (!(this.isWeightEntered)))
        //                                    {
        //                                        netItemWeight = this.grossWeight -
        //                                            VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                        this.isWeightEntered = true;
        //                                    }
        //                                    else
        //                                    {
        //                                        netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
        //                                        this.isWeightEntered = true;
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    MessageBox.Show("Gross Weight cannot be Less than the Gross weight of Previous Items", "Error"
        //                                        , MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                                    return;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                netItemWeight = VC.ToDecimal(this.lblNetNumber.Text);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            //Written By Ravi K on 25th July 2013 to Validate the Scale Weight entered 
        //                            //Manually and must be acceptable for a weight less than Tare weight +10
        //                            //Added drResult to validate the Confirmation Q for Empty carts by Ravi K on 23rd Aug 2013
        //                            if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10))
        //                                && (this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.OK))
        //                            {
        //                                //changed by Ravi k on 20th Sep 2013 as an exception was raised for Object reference
        //                                //during wt. entry thru scale.
        //                                if (!isWeightManualyEntered)
        //                                {
        //                                    netItemWeight = 0;
        //                                }
        //                                else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.OK)
        //                                    && (isWeightManualyEntered))
        //                                {
        //                                    netItemWeight = 0;
        //                                }
        //                            }
        //                            else
        //                            {
        //                                //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
        //                                //Net Weight value for the item when there is a change in the current net weight
        //                                //for the selected item that is being weighed.

        //                                //netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
        //                                if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                   Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                            && (this.grossWeight != 0) && (!(this.isWeightEntered)))
        //                                {
        //                                    netItemWeight = this.grossWeight -
        //                                        VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                    this.isWeightEntered = true;
        //                                }
        //                                else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                  Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                                    && (this.isWeightEntered))
        //                                {
        //                                    netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                    netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
        //                                      Rows[selectedIndex].Cells["NetWeight1"].Value));
        //                                    this.isWeightEntered = true;
        //                                }
        //                                else
        //                                {
        //                                    netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
        //                                    this.isWeightEntered = true;
        //                                }
        //                            }
        //                        }

        //                        decimal netItemWeightAc = VC.ToDecimal(
        //                        this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);

        //                        if (netItemWeight != netItemWeightAc)
        //                        {
        //                            if (this.avgClPcWeight != 0)
        //                            {
        //                                //Added by Ravi K on 26th Aug 2013 to make the calculation of quantity with 
        //                                //Respect to the Net wt. in case of Items
        //                                //whose gross weight was mentioned same as the prev. gross weight.
        //                                if (VC.ToInt32(this.dgvItemsList.Rows
        //                                    [this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value) == 0)
        //                                {
        //                                    this.quantity = VC.ToInt32(netItemWeight / this.avgClPcWeight);
        //                                }
        //                                else
        //                                {
        //                                    netItemWeight = 1;
        //                                    this.quantity = VC.ToInt32(netItemWeight / this.avgClPcWeight);

        //                                }
        //                            }

        //                            DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];

        //                            dgvRow.Cells["Qty"].Value = this.quantity;
        //                            dgvRow.Cells["txtCalculated"].Value = "E";
        //                            dgvRow.Cells["NetWeight1"].Value = netItemWeight;
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    decimal netItemWeight = 0;

        //                    if (this.dgvItemsList.SelectedRows.Count > 0)
        //                    {
        //                        if (VC.ToDecimal(this.lblGrossNumber.Text.Trim()) != 0)
        //                        {
        //                            //Added by Ravi K on 13th Sep 2013 as per the concern raised for Calculating the 
        //                            //Net Weight value for the item when there is a change in the current net weight
        //                            //for the selected item that is being weighed.
        //                            if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                                      Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                            && (this.grossWeight != 0) && (!(this.isWeightEntered)))
        //                            {
        //                                netItemWeight = this.grossWeight -
        //                                    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                this.isWeightEntered = true;
        //                            }
        //                            else if ((!(String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                              Rows[selectedIndex].Cells["NetWeight1"].Value))))
        //                                && (this.isWeightEntered))
        //                            {
        //                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                netItemWeight = netItemWeight + VC.ToInt32((dgvItemsList.
        //                                                  Rows[selectedIndex].Cells["NetWeight1"].Value));
        //                                this.isWeightEntered = true;
        //                            }
        //                            else if ((String.IsNullOrEmpty(VC.ToString(dgvItemsList.
        //                                  Rows[selectedIndex].Cells["NetWeight1"].Value)))
        //                                && (!this.isWeightEntered))
        //                            {
        //                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text.Trim());
        //                                this.isWeightEntered = true;
        //                            }
        //                            else
        //                            {
        //                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
        //                                this.isWeightEntered = true;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
        //                            this.isWeightEntered = true;
        //                        }

        //                        DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];

        //                        dgvRow.Cells["NetWeight1"].Value = netItemWeight;
        //                        dgvRow.Cells["txtCalculated"].Value = "C";
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}
        #endregion Commented on 23rd Sep 2013

        /// <summary>
        /// Function enables / disables button in botton panel based on boolean value provided.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void EnableButtons(bool flag)
        {
            this.dgvItemsList.Enabled = flag;
            this.btnScale.Enabled = flag;
            this.btnManualWtEntry.Enabled = flag;
            this.btnNextCart.Enabled = flag;
            this.btnCancel.Enabled = flag;
            if (dgvItemsList.Rows.Count > 0)
            {
                this.btnCancel.Enabled = false;
            }
            this.btnNextItem.Enabled = flag;
            this.btnDiscards.Enabled = flag;
            //Added by Ravi K on 3rd Feb 2014 to enable the tracked items button 
            //when CP opened thru CS.
            this.btnTrackedItems.Enabled = flag;
            //Added by Ravi K on 09th Jan 2014 to Change the backcolor for
            //discards button after enabling the button.

            //tracked button disabled by Umesh as per Richard
            this.btnTrackedItems.Enabled = false;

            if (this.btnDiscards.Enabled)
            {
                this.btnDiscards.BackColor = Color.Black;
                this.btnDiscards.ForeColor = Color.LightYellow;
            }
            else
            {
                this.btnDiscards.BackColor = Color.LightGray;
                this.btnDiscards.ForeColor = Color.Black;
            }

        }

        /// <summary>
        /// Function sets default values to labels and datagridview.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetValueToZero()
        {
            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartColor.Text = string.Empty;
            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");
            this.dgvItemsList.Rows.Clear();
        }

        /// <summary>
        /// Function calls create cart form if user want to create new cart 
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By : Ravi K        Date : 13th Aug 2013
        /// Mod Reason  : Added if condition to validate the user credentials for 
        ///               creating a cart.
        /// </summary>        
        /// <param name="operation">To pass it to create cart form for further opeation</param>
        private void CallCreateCartForm(Enums.OperationEnum operation)
        {
            //Added by Ravi k on 26th Sep 2013
            //to validate the if the entered barcode exist's or not
            //and if not proceed the user activity to add the barcode 
            //Asset tag to the Cart.
            if (!((this.isBarcodeExisted)) && (!(this.isTransponderKnown)))
            {
                //Added by Ravi K on 17th Oct 2013 to pass the value that is 
                //required and not abl. to the cart being processed.
                if (this.isTransponderKnown)
                {
                    if (Classes.Common.ValidateCartCreatingUser())
                    {
                        if (!cartTenThousand)
                        {
                            CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
                            objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                            objCreateCartForm.MachineReadableCartID = this.transponderCode_CartID;
                            objCreateCartForm.ShowDialog();
                            this.transponderCode_CartID = string.Empty;

                            this.drResult = objCreateCartForm.DrResult;

                            if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
                            {
                                this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
                                this.lblCartColor.Text = objCreateCartForm.CartColor;
                                this.hangerBar = objCreateCartForm.HangerBar;
                                this.swivelQuantity = objCreateCartForm.SwivelQuantity;
                                this.isTransponderKnown = true;
                            }
                        }
                        this.isCartCreatingUserValid = true;
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
                            "Please Consult the Owner!!!");
                        //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                        //of carts when the user is not permitted to create the cart.
                        this.isCartCreatingUserValid = false;
                        this.txtCartID.Text = string.Empty;
                    }
                }
                //Added by Ravi K on 17th Oct 2013 to pass the value that is 
                //required and not abl. to the cart being processed.
                else
                {
                    this.cartIdentificationMode = Enums.CartEntryModeEnum.RFID;
                    this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
                    this.isBarcodeExisted = false;
                }
            }
            else if (!this.isBarcodeExisted)
            {
                this.cartIdentificationMode = Enums.CartEntryModeEnum.BARCODE;
                this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
                this.isBarcodeExisted = false;
            }
        }

        /// <summary>
        /// Function calls perform action when cart textbox leave event occures.
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void PerformLeave()
        {
            bool colorflag = true;

            if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
            {
                if (!this.CartExists())
                {
                    colorflag = this.GetCartDetails();

                    if (colorflag)
                    {
                        this.EnableButtons(true);
                        pendingListflag = true;
                        this.btnNextItem.Select();
                    }
                    else
                    {
                        this.EnableButtons(false);
                    }
                }
                else
                {
                    this.SetValueToZero();
                    this.EnableButtons(false);

                    this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
                            " is currently pending manifest.", "", MessageBoxButtons.OKCancel);

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        pendingListflag = true;
                        this.btnEditCartContents.PerformClick();
                        this.btnNextCart.Focus();
                        this.txtBarcodeValue.Text = string.Empty;
                        this.txtCartID.Text = string.Empty;
                    }
                    else
                    {
                        this.txtBarcodeValue.Text = string.Empty;
                        this.txtCartID.Text = string.Empty;
                        this.RunRFIDThread_forCartId();
                    }
                }

                this.cartNotExistingFlag = false;
            }
            else
            {
                this.EnableButtons(false);

                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                    , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
                    , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                objMessageForm.TopMost = true;
                objMessageForm.ShowDialog();

                this.drResult = objMessageForm.DrResult;

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.CallCreateCartForm(Enums.OperationEnum.Create);
                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                    //of carts when the user is not permitted to create the cart.
                    if (isCartCreatingUserValid)
                    {
                        this.GetCartDetails();
                    }

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.cartNotExistingFlag = true;
                        this.OnCartIDLeave();
                        this.btnNextItem.Select();
                    }
                    else
                    {
                        this.cartNotExistingFlag = false;
                        this.txtCartID.Text = string.Empty;
                        this.txtCartID.ForeColor = Color.Black;
                        this.isCartManuanlyEntered = true;
                        this.txtCartID.Select();
                    }
                }
                else
                {
                    this.cartNotExistingFlag = false;
                    this.txtCartID.Select();
                }
            }
        }

        /// <summary>
        /// Function gets cart data from database for entered cart
        /// and sets into the labels.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By : Ravi K        Date :10th Oct 2013
        /// Mod Reason  : Added additional case statement and an if condition
        ///               to make the cart ID work for both HR CartID as well 
        ///               as Barcode.
        /// </summary>
        private bool OnCartIDLeave()
        {
            machineName = "SR2";

            if (!string.IsNullOrEmpty(machineName))
            {
                switch (machineName)
                {
                    case "CP1":
                    case "cp1":
                    case "Cp1":
                    case "cP1":
                        machineName = Convert.ToString(PCNameEnum.CP1);

                        if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text))
                        {
                            this.OnBarcodeCartIDLeave();
                        }
                        else
                        {
                            this.OnCartLeaveEvent();
                        }
                        break;

                    case "CS1":
                    case "CS2":
                    case "SR1":
                    case "SR2":
                        this.OnCartLeaveEvent();
                        break;

                    default:
                        break;
                }
            }


            return this.cartLeaveFlag;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 30th Sep 2013
        /// Remarks: this function is called when the Cart ID text Box
        ///          event is called in the case where the Human Redable CartID
        ///          is existed in database.
        /// </summary>
        /// <returns></returns>
        private bool OnCartLeaveEvent()
        {
            string machReadableCart = string.Empty;

            if (!string.IsNullOrEmpty(this.txtCartID.Text))
            {
                // Set color of cart id text. old code
                if (Convert.ToBoolean(this.isCartManuanlyEntered))
                {
                    this.txtCartID.ForeColor = Color.Red;
                }
                else
                {
                    this.txtCartID.ForeColor = Color.Purple;
                }

                bool isHumanReadableCartIDExists = false;
                isHumanReadableCartIDExists = BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim()));

                if (isHumanReadableCartIDExists)
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                    {
                        //Added by Ravi K on 16th Oct 2013 to validate the xponder and if not identified then alert
                        //user to assign the xponder to the cart.
                        #region Validation for Unknown Xponder

                        if ((machReadableCart == this.lblRFIDCode1.Text) && (!string.IsNullOrEmpty(machReadableCart)))
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode_CartID)))
                            {
                                this.PerformLeave();
                            }
                            else
                            {
                                this.CallCreateCartForm(OperationEnum.Edit);
                                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                //of carts when the user is not permitted to create the cart.
                                if (isCartCreatingUserValid)
                                {
                                    this.PerformLeave();
                                }
                            }
                        }
                        //else if (isCallCreateCart)
                        //{
                        //  this.CallCreateCartForm(OperationEnum.View);

                            //if (isCartCreatingUserValid)
                        //{
                        //    this.isCartManuanlyEntered = false;
                        //    this.PerformLeave();
                        //}
                        //}
                        else
                        {
                            //Added by Ravi K on 17th Oct 2013 as per the changes required to open Cart Editor 
                            //screen when an unknown xponder appears.
                            if ((this.isTransponderKnown) && (!(string.IsNullOrEmpty(this.transponderCode_CartID))))
                            {
                                this.PerformLeave();
                            }
                            else if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode_CartID)))
                            {
                                this.PerformLeave();
                            }
                            else
                            {
                                this.CallCreateCartForm(OperationEnum.View);

                                if (isCartCreatingUserValid)
                                {
                                    this.PerformLeave();
                                }
                            }
                        }
                        #endregion Validation for Unknown Xponder
                    }
                    else
                    {
                        //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
                        string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                        //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
                        MessageBox.Show(note[0] + " Please call Richard immediately.");
                        this.EnableButtons(false);
                        this.cartLeaveFlag = false;
                        this.RunRFIDThread_forCartId();
                    }
                }
                else
                {
                    this.EnableButtons(false);
                    //Written By Ravi K on 26th Sep 2013 to validate and the cart 
                    //and display relevant message.
                    string cartMessage = string.Empty;
                    string buttonText = string.Empty;

                    if (!isHumanReadableCartIDExists)
                    {
                        cartMessage = "Cart does not exist.";
                        buttonText = "Create";
                        ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                   , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.CallCreateCart();
                        }
                        else
                        {
                            this.CancelCreateCart();
                        }
                    }
                    else
                    {
                        cartMessage = "Cart's Barcode Does Not Exist";
                        buttonText = "Add Barcode";
                        this.isBarcodeExisted = false;
                    }

                    /* old code comment by sandesh
                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                   , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateCart();
                    }
                    else
                    {
                        this.CancelCreateCart();
                    }*/
                }
            }
            else
            {
                this.cartLeaveFlag = false;
            }
            return cartLeaveFlag;
        }

        /// <summary>
        /// Added by : Ravi K       Date: 27th Sep 2013
        /// Remarks: Function is called when the barcode is identified in the 
        ///          db and retrieved the details relevant to the scanned barcode
        ///          tag.
        /// </summary>
        /// <returns></returns>
        private bool OnBarcodeCartIDLeave()
        {
            if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text))
            {
                this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDByBarcode(this.txtBarcodeValue.Text.Trim());

                if (this.humanReadableCartID != 0)
                {
                    // Set color of cart id text.
                    if (Convert.ToBoolean(this.isCartManuanlyEntered))
                    {
                        this.txtCartID.ForeColor = Color.Red;
                        //old code comment by sandesh date 19 dec 2020
                        /*string machReadableCart = BL.Cart.GetMachineReadableCartIDByBarcode(this.txtCartID.Text.Trim());

                        if (!string.IsNullOrEmpty(machReadableCart))
                        {
                            this.txtCartID.ForeColor = Color.Red;
                        }
                        else
                        {
                            this.txtCartID.ForeColor = Color.Purple;
                        }*/
                    }
                    else
                    {
                        this.txtCartID.ForeColor = Color.Purple;
                    }


                    this.isBarcodeExisted = VC.ToBoolean(BL.Cart.CheckHumanRedableIDExists(VC.ToString(this.txtBarcodeValue.Text.Trim())));

                    if (this.isBarcodeExisted)
                    //|| (BL.Cart.CheckBarcodeIDExists(this.txtBarcodeValue.Text.Trim())))
                    {
                        List<Entities.Cart> objCart = new List<Entities.Cart>();
                        objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                        if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode_CartID)))
                            {
                                this.PerformLeave();
                            }
                            else
                            {
                                this.CallCreateCartForm(OperationEnum.Edit);
                                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                //of carts when the user is not permitted to create the cart.
                                if (isCartCreatingUserValid)
                                {
                                    this.PerformLeave();
                                }
                            }
                        }
                        else
                        {
                            //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
                            string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                            //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
                            MessageBox.Show(note[0] + " Please call Richard immediately.");
                            this.EnableButtons(false);
                            this.cartLeaveFlag = false;
                            this.RunRFIDThread_forCartId();
                        }
                    }
                }
                else
                {
                    this.scannedCartBarcodeValue = this.txtBarcodeValue.Text;
                    this.humanReadableCartID = BL.Cart.CheckBarcodeExists(VC.ToString
                        (this.scannedCartBarcodeValue.Trim()));
                    /*if (humanReadableCartID == 0)
                    {
                        this.isReadytoAssignBarcode = false;
                    }
                    else
                    {
                        this.isReadytoAssignBarcode = true;
                    }*/

                    if (!this.isReadytoAssignBarcode)
                    {

                        this.EnableButtons(false);
                        //Written By Ravi K on 26th Sep 2013 to validate and the cart 
                        //and display relevant message.
                        string cartMessage = string.Empty;
                        string buttonText = string.Empty;

                        if (!isHumanReadableCartIDExists)
                        {
                            cartMessage = "Cart does not exist.";
                            buttonText = "Create";
                            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                       , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                       , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                            objMessageForm.TopMost = true;
                            objMessageForm.ShowDialog();

                            this.drResult = objMessageForm.DrResult;

                            if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            {
                                this.isReadytoAssignBarcode = true;
                                this.txtCartID.Select();
                                this.CallCreateCart();
                            }
                            else
                            {
                                this.txtBarcodeValue.Text = string.Empty;
                                this.CancelCreateCart();
                                this.isReadytoAssignBarcode = false;
                            }
                        }
                        else
                        {
                            cartMessage = "Cart's Barcode Does Not Exist";
                            buttonText = "Add Barcode";
                            this.isBarcodeExisted = false;
                        }

                        /*ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                       , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                       , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.isReadytoAssignBarcode = true;
                            this.txtCartID.Select();
                            this.CallCreateCart();
                        }
                        else
                        {
                            this.txtBarcodeValue.Text = string.Empty;
                            this.CancelCreateCart();
                            this.isReadytoAssignBarcode = false;
                        }*/
                    }
                }
            }
            else
            {
                this.cartLeaveFlag = false;
            }
            return this.cartLeaveFlag;
        }

        /// <summary>
        /// Function will perform action if the primary customer does not matches to the customer selected.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void PerformIfPrimaryCustomerDoesNotMatchesToCustomerSelected()
        {
            preservedCustomerID = this.customerID;
            OutgoingCleanConfirmCustomerForm objOutgoingCleanConfirmCustomerForm =
                new OutgoingCleanConfirmCustomerForm(VC.ToInt32(this.txtCartID.Text.Trim())
                , this.lblCartColor.Text, primayCustName
                , this.btnSelectCustomer.Text.Trim());
            objOutgoingCleanConfirmCustomerForm.ShowDialog();

            drResult = objOutgoingCleanConfirmCustomerForm.DrResult;

            if (drResult != DialogResult.OK)
            {
                this.cartLeaveFlag = true;
                this.EnableButtons(false);
            }
            else
            {
                this.PerformLeave();
            }
        }

        /// <summary>
        /// Function will cancle create cart window if cart does not exists.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CancelCreateCart()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            
            this.txtCartID.Select();
            this.EnableButtons(false);
        }

        /// <summary>
        /// Function will call create cart window if cart does not exists.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallCreateCart()
        {
            this.cartNotExistingFlag = false;
            //Changed by Ravi K on 26th Sep 2013 to check if the 
            //user to be allowed for adding the Barcode Asset Tag
            if (this.isBarcodeExisted)
            {
                if (Classes.Common.ValidateCartCreatingUser())
                {
                    if (this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.Create))
                    {
                        this.isBarcodeExisted = true;
                    }
                    else
                    {
                        this.isBarcodeExisted = false;
                    }
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
                        "Please Consult the Owner!!!");
                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                    //of carts when the user is not permitted to create the cart.
                    this.EnableButtonsOnCartCreatingUserValidated();
                }
            }
            else
            {
                if (this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View))
                {
                    this.isBarcodeExisted = true;
                }
                else
                {
                    this.isBarcodeExisted = false;
                    //Added by Ravi K on 03rd Oct as per the changes observed with the 
                    //local implementation.
                    this.isReadytoAssignBarcode = false;
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:26th Sep 2013
        /// Remarks: this function calls the carts editor when that
        /// </summary>
        private bool CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum operation)
        {
            bool isAssetTagAssigned = false;

            if (!string.IsNullOrEmpty(this.txtCartID.Text))
            {
                //written by Ravi K on 07th Oct 2013 to Validate if the cart Exists
                //and restrict the user from creating a new cart if the Cart does not Exist.
                bool ishumanCartExists = VC.ToBoolean(BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())));

                if (VC.ToBoolean(ishumanCartExists))
                {
                    CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
                    objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());

                    //Written by Ravi K on 16th Oct 2013 to pass the xponder value to the cart Editor Screen for assigning the 
                    //transponder to the corresponding cartID.
                    if (!string.IsNullOrEmpty(this.transponderCode_CartID))
                    {
                        objCreateCartForm.MachineReadableCartID = this.transponderCode_CartID;
                    }
                    else
                    {
                        //added by Ravi K to avoid the string Value RFID Code to be stored in the Database
                        //on 29th Oct 2013
                        if (this.lblRFIDCode1.Text != "RFID Code")
                        {
                            objCreateCartForm.MachineReadableCartID = this.lblRFIDCode1.Text;
                        }
                        else
                        {
                            objCreateCartForm.MachineReadableCartID = string.Empty;
                        }
                    }
                    objCreateCartForm.CartEntryModeEnum = this.cartIdentificationMode;

                    if (this.txtBarcodeValue.Text.Trim().Length == 5)
                        objCreateCartForm.CartBarcodeAssetTag = this.txtBarcodeValue.Text.Trim();
                    else
                        objCreateCartForm.LinenMaster = this.txtBarcodeValue.Text.Trim();

                    objCreateCartForm.TransactionTypeEnum = TransactionTypeEnum.CartPacker;

                    objCreateCartForm.ShowDialog();
                    this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
                    this.drResult = objCreateCartForm.DrResult;
                    this.transponderCode_CartID = string.Empty;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.isTransponderKnown = true;
                        this.cartNotExistingFlag = false;
                        this.OnCartIDLeave();

                        if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                        {
                            this.btnScale.Select();
                        }
                        else
                        {
                            this.txtCartID.Select();
                        }
                        isAssetTagAssigned = true;
                    }
                    else
                    {
                        this.EnableButtonsOnCartCreatingUserValidated();
                    }
                }
            }
            else
            {
                //Classes.Common.ConfirmMessageOK("Please enter Cart ID");
                isAssetTagAssigned = false;
                this.txtCartID.Select();
            }
            return isAssetTagAssigned;
        }

        /// <summary>
        /// Created By: Ravi K      Date:13th Aug 2013
        /// Remarks: Functions set the Enable and Disabling the 
        ///          Form Controls and flags basing on the permission
        ///          Validated for creating the Cart.
        /// </summary>
        private void EnableButtonsOnCartCreatingUserValidated()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.txtCartID.Select();
            this.EnableButtons(false);
            this.isCartCreatingUserValid = false;
            this.txtBarcodeValue.Text = string.Empty;
        }

        /// <summary>
        /// Function will call out going clean information display form
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallOutgoingCleanDisplayForm()
        {
            OutgoingCleanDisplayForm objOutgoingCleanDisplayForm = new OutgoingCleanDisplayForm(
                  VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value)
                , VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["HumanReadableCartID"].Value)
                , VC.ToString(this.dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value)
                , VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerDivisionID"].Value)
                , this.Text, true, 0);
            objOutgoingCleanDisplayForm.ShowDialog();
        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerDivisionClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.CustomerDivision
                , this.menuName, 2);
            objSelectForm.CustomerID = this.customerID;
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.divisionID = objSelectForm.ValueMember;
                this.divisionName = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectCustomerDivision.Text = this.divisionName;

                this.txtCartID.Enabled = true;
                this.txtBarcodeValue.Enabled = true;
                this.btnSelectCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.btnBag.Enabled = true;
                this.GetPendingManifestCartsForCustomerAndDivision(false);
                //this.txtCartID.Select();
                this.txtBarcodeValue.Select();
            }
        }

        /// <summary>
        /// Function will does setting after the division is set
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AfterDivisionSettings()
        {
            this.txtCartID.Enabled = true;
            this.txtBarcodeValue.Enabled = true;
            this.btnSelectCartID.Enabled = true;
            this.btnEditCart.Enabled = true;
            this.GetPendingManifestCartsForCustomerAndDivision(false);
            //this.txtCartID.Select();
            this.txtBarcodeValue.Select();
            this.btnBag.Enabled = true;
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                this.customerID);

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
                    dvFilter.RowFilter = "Division = 'Rooms'";
                    dtCustDiv = dvFilter.ToTable();
                }

                if ((dtCustDiv != null) && (dtCustDiv.Rows.Count > 0))
                {
                    this.divisionID = VC.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                    this.btnSelectCustomerDivision.Text = VC.ToString(dtCustDiv.Rows[0]["Division"]).
                        ToString().Replace("&", "&&");
                }

                this.AfterDivisionSettings();

                //Added by Ravi K on 21st Oct 2013 to Pickup the machine ID from the database
                //on the basis of the machine.
                List<Entities.GetPCNameView> objGetPCIDbyName =
                BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

                if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
                {
                    this.machineID = VC.ToString(objGetPCIDbyName[0].PCID);
                }
            }
        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Suvarna S.    Date : 25-Apr-2012
        /// Modified By : Ravi K        Date : 07th Dec 2012
        /// Mod Reason  : To Change the button Background color when the Linentype selected is not Regular.
        /// </summary>
        private void OnSelectLinenTypeClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.LinenType
                , this.menuName, 3, true);
            objSelectForm.ShowDialog();

            //Added by Yogesh Gugale 17-June-2019 , As per Richard's mail, Once user select the linen type disabled it and enabled on  [Next Cart] click
            if (objSelectForm.DialogResult == System.Windows.Forms.DialogResult.Cancel)
                btnSelectLinenType.Enabled = true;
            else
                btnSelectLinenType.Enabled = false;

            if (objSelectForm.ValueMember != 0)
            {
                this.linenTypeID = objSelectForm.ValueMember;
                this.linenType = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectLinenType.Text = this.linenType;

                //Written By Ravi K
                if (this.linenTypeID != 1)
                {
                    btnSelectLinenType.BackColor = Color.Yellow;
                }
                else
                {
                    btnSelectLinenType.BackColor = SystemColors.Control;
                }
            }

        }

        /// <summary>
        /// Function opens select form to select division
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerClick()
        {
            //Added Yogesh Gugale 21-June-2019 to  when the first cart was processed, after that user want the customer button 
            //to allow selecting a different customer without closing the CP
            this.customerID = 0;
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                , this.menuName, 1);
            //Changed the name from Clean Shipping New to Clean Shipping as per the name changes done 
            //to the title of the Form by Ravi K on 04th Aug 2013
            if ((this.customerID != 0) && (this.menuName.Contains("Clean Shipping")))
            {
                objSelectForm.ValueMember = this.CustomerID;
                this.btnSelectCustomer.Text = this.CustomerName;
            }
            //Added by Ravi K on 06th Mar 2014 to avoid the display of the customer selection window
            //when the customer Id's are already available.
            else if (this.customerID != 0)
            {
                objSelectForm.ValueMember = this.CustomerID;
                this.btnSelectCustomer.Text = this.CustomerName;
            }
            else
            {
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.customerID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                }
            }
            this.btnSelectCustomerDivision.Enabled = true;
            this.btnTrackedItems.Enabled = true;

            //tracked button disabled by Umesh as per Richard
            this.btnTrackedItems.Enabled = false;

            this.btnSelectCustomerDivision.Select();

            this.GetCustomerDivision();

            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                this.btnCreateDM.Enabled = true;
                this.btnRefresh.Enabled = true;
                this.btnEditCartContents.Enabled = true;
            }
        }

        /// <summary>
        /// Function does necessary settings on scale click.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By : Ravi K        Date : 25th July 2013
        /// Mod Reason  : Implemented validations to validate the Cart Weights
        ///               thru the manual weight entry screen as per the confirmation
        ///               provided by the user to consider the cart to be empty/non empty
        ///               
        /// </summary>
        /// <param name="selectedIndex">To get previously selected row</param>
        private void PerformScaleClick(int selectedIndex)
        {
            if (this.grossWeight != 0)
            {
                ////Added by Ravi K on 20th Sep 2013 to restrict the user from 
                //            //proccedign with unreasonable weights.
                if (!(VC.ToInt32(this.grossWeight) < this.prevNetWeight))
                {
                    int scaledCount = 0;

                    for (int count = 0; count <= this.dgvItemsList.Rows.Count - 1; count++)
                    {
                        if (this.dgvItemsList.Rows[count].Cells["Scaled"].Value == null)
                        {
                            scaledCount++;
                        }
                    }

                    if (this.dgvItemsList.Rows.Count > 0)
                    {
                        if (VC.ToDecimal(this.lblGrossNumber.Text) == 0)
                        {
                            //written by Ravi K on 25th July 2013 as per the concern raised for the empty Confirmation
                            //When the cart weight manually entered and the gross weight is less than tare weight + 10
                            if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 13)))
                            {
                                //changed by Ravi k on 20th Sep 2013 as an exception was raised for Object reference
                                //during wt. entry thru scale.
                                if (!isWeightManualyEntered)
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value = 1;
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Qty"].Value = 1;
                                }
                                else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.OK)
                                    && (isWeightManualyEntered))
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value = 1;
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Qty"].Value = 1;
                                }
                                //Written by Ravi K on 3rd Jan 2014 to avoid the zero display for 
                                //Net wt when the gross weight is less than Tare +13 lbs
                                else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.Cancel)
                                            && (isWeightManualyEntered))
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                        this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                }

                            }
                            else
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                   this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                            }

                            if (scaledCount == 1)
                            {
                                //written by Ravi K on 25th July 2013 as per the concern raised for the empty Confirmation
                                //When the cart weight manually entered and the gross weight is less than tare weight + 10
                                if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 13)))
                                {
                                    //changed by Ravi k on 20th Sep 2013 as an exception was raised for Object reference
                                    //during wt. entry thru scale.
                                    if (!isWeightManualyEntered)
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = 0;
                                        this.lblNetNumber.Text = "0";
                                    }
                                    else if ((this.objOutgoingCleanScaleWeight.DialogResult == DialogResult.OK)
                                        && (isWeightManualyEntered))
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = 0;
                                        this.lblNetNumber.Text = "0";
                                    }
                                }
                                else
                                {
                                    //Commented by Ravi K on 13th Sep 2013 to allow the user to 
                                    //change the item net weight multiple times. This is beign retained commented
                                    //as this might require in future.
                                    //this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                    //    this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                    //Added by Ravi K on 13th Sep 2013 to allow user to change the 
                                    //item netwt's any number of times.

                                    if ((!(String.IsNullOrEmpty((VC.ToString(this.dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value)))))
                                       && (this.grossWeight != 0) && (!(this.isWeightEntered)))
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                            this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                        this.isWeightEntered = true;

                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: gross > Tare:  Scaled Count =0" +
                                        //    "Case 0:" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                        //        VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);
                                    }
                                    else if ((!(String.IsNullOrEmpty((VC.ToString(this.dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value)))))
                                        && (this.grossWeight != 0) && (this.isWeightEntered))
                                    {
                                        int prevNetWeight = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value);
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = prevNetWeight;

                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross > tare  Scaled Count =0" +
                                        //    "Case 1:   " + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                        //        VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);
                                    }
                                    else
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                            this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);

                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross > Tare Case 3:" +
                                        //    "Scaled Count =0" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                        //        VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);
                                    }

                                    //Added by Ravi K on 25th July 2013 to show the netweight in the label for net
                                    //Weight Value when there is reasonable weight entered for the cart.
                                    this.lblNetNumber.Text = VC.ToString(VC.ToDecimal(this.grossWeight)
                                        - VC.ToDecimal(this.lblTareNumber.Text));
                                }
                                this.dgvItemsList.Rows[selectedIndex].Cells["IsSingleItem"].Value = 1;
                            }
                            else
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["IsSingleItem"].Value = 0;
                            }
                        }
                        else
                        {

                            //Added by Ravi K on 23rd Aug 2013 by applying a validation for TinyWt's.
                            //Modified by Ravi K on 26th Aug 2013 to reflect the gross weight when the gross weight is 
                            //modified for the same Item.
                            if (!(VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.
                                SelectedRows[0].Index].Cells["IstinyWt"].Value) == 0))
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value = "1";
                            }
                            else
                            {
                                //Added by Ravi K on 13th Sep 2013 to calculate the netweight when there is a change in the
                                //exisiting net weight of the current item and the user clicks the wt. entry button repetitively.
                                if ((!(String.IsNullOrEmpty(VC.ToString(this.dgvItemsList.
                                    Rows[selectedIndex].Cells["Wt"].Value))))
                                    && (!(this.isWeightEntered)))
                                {
                                    //Added by Ravi K on 20th sep 2013 to avoid negative weights when the Tare wt. is equal to gross
                                    //when user intends to reprocess the cart for the correct weights.
                                    if ((this.grossWeight == VC.ToInt32(this.lblTareNumber.Text))
                                                   && (VC.ToInt32(dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value) <= 0))
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value = 1;
                                    }
                                    else
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                                this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);
                                        this.isWeightEntered = true;
                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 0:" +
                                        //    "Scaled Count =0" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                        //        VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);
                                    }
                                }
                                else if ((!(String.IsNullOrEmpty(VC.ToString(this.dgvItemsList.
                                    Rows[selectedIndex].Cells["Wt"].Value))))
                                    && (this.isWeightEntered))
                                {
                                    int prevNetWeight = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value);
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                        (this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text)) + prevNetWeight;
                                    this.isWeightEntered = true;
                                    //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 1:" +
                                    //        "Scaled Count =0" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                    //            VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                    //            "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                    //            + "   Gross Weight:" + this.grossWeight
                                    //            + "     Tare Wt.:" + this.lblTareNumber.Text);
                                }
                                else if ((String.IsNullOrEmpty(VC.ToString(this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value)))
                                    && (this.isWeightEntered))
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                        this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);
                                    this.isWeightEntered = true;
                                    //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 2:" +
                                    //        "Scaled Count =0" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                    //            VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                    //            "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                    //            + "   Gross Weight:" + this.grossWeight
                                    //            + "     Tare Wt.:" + this.lblTareNumber.Text);
                                }
                                //Added by Ravi K on 16th Oct 2013 to validate when the item weight entered for the 1st time is less than 
                                //the current gross weight.
                                else if ((String.IsNullOrEmpty(VC.ToString(this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value)))
                                && (!(this.isWeightEntered)))
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                        this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);
                                    //Added by Ravi K on Oct 16th 2013 to alert the user when the net weight acquired is 
                                    //Negative.

                                    if (VC.ToDecimal(this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value) < 0)
                                    {
                                        Classes.Common.ConfirmMessageOK("Current Gross Wt. (" + this.grossWeight + ") \nmust be " +
                                            "greater than previous Gross Wt. (" + this.lblGrossNumber.Text.Trim() + ")");
                                    }
                                    else
                                    {
                                        this.isWeightEntered = true;
                                    }

                                }
                                else
                                {
                                    this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                        this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                    this.isWeightEntered = true;


                                    //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 3:" +
                                    //        "Scaled Count =0" + "Cart ID:" + this.txtCartID.Text + "   LinenItem:" +
                                    //            VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                    //            "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                    //            + "   Gross Weight:" + this.grossWeight

                                    //            + "     Tare Wt.:" + this.lblTareNumber.Text);
                                }
                            }

                            if (scaledCount == 1)
                            {
                                //Written by Ravi K on 23rd Aug 2013
                                if (!(VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.
                                    SelectedRows[0].Index].Cells["IstinyWt"].Value) == 0))
                                {
                                    var CheckCalculatedNetWeight = Decimal.Round(VC.ToDecimal(this.dgvItemsList.Rows[selectedIndex].Cells["CalculatedWt"].Value));

                                    this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = CheckCalculatedNetWeight;
                                        //this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = "0";

                                }
                                else
                                {
                                    //Added by Ravi K on 13th Sep 2013 to calculate the netweight when there is a change in the
                                    //exisiting net weight of the current item and the user clicks the wt. entry button repetitively.
                                    if ((!(String.IsNullOrEmpty((VC.ToString(this.dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value)))))
                                        && (this.grossWeight != 0) && (!(this.isWeightEntered)))
                                    {
                                        //Added by Ravi K on 20th sep 2013 to avoid negative weights when the Tare wt. is equal to gross
                                        //when user intends to reprocess the cart for the correct weights.
                                        if ((this.grossWeight == VC.ToInt32(this.lblTareNumber.Text))
                                                   && ((VC.ToInt32(dgvItemsList.Rows[selectedIndex].
                                                   Cells["NetWeight1"].Value) <= 0)
                                                   || (VC.ToInt32(dgvItemsList.Rows[selectedIndex].
                                                   Cells["NetWeight1"].Value) == 1)))
                                        {
                                            this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = 1;
                                        }
                                        else
                                        {
                                            this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                                this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);
                                            this.isWeightEntered = true;
                                            //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 0:" +
                                            //"2nd instance of Scaled Count =1" + "Cart ID:" + this.txtCartID.Text + "Not Tiny Wt.     " +
                                            //"    LinenItem:" + VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                            //    "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                            //    + "   Gross Weight:" + this.grossWeight
                                            //    + "     Tare Wt.:" + this.lblTareNumber.Text);
                                        }
                                    }
                                    else if ((!(String.IsNullOrEmpty((VC.ToString(this.dgvItemsList.
                                        Rows[selectedIndex].Cells["NetWeight1"].Value)))))
                                        && (this.grossWeight != 0) && (this.isWeightEntered))
                                    {
                                        int prevNetWeight = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value);
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = prevNetWeight;
                                        //Added by Ravi K on 23rd Oct 2013 to validate and alert the 
                                        //user if the netweights are tend to be considered negative.
                                        if (VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value) < 0)
                                        {
                                            Classes.Common.ConfirmMessageOK("Current Gross Wt. (" + this.grossWeight + ") \nmust be " +
                                                "greater than previous Gross Wt. (" + this.lblGrossNumber.Text.Trim() + ")");
                                        }
                                        else
                                        {
                                            this.isWeightEntered = true; 
                                        }
                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 1:" +
                                        //    "2nd instance of Scaled Count =1" + "Cart ID:" + this.txtCartID.Text + "Not Tiny Wt.     " +
                                        //    "    LinenItem:" + VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);

                                    }
                                    else
                                    {
                                        this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                            this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                        //Added by Ravi K on 23rd Oct 2013 to validate and alert the 
                                        //user if the netweights are tend to be considered negative.
                                        if (VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value) < 0)
                                        {
                                            Classes.Common.ConfirmMessageOK("Current Gross Wt. (" + this.grossWeight + ") \nmust be " +
                                                "greater than previous Gross Wt. (" + this.lblGrossNumber.Text.Trim() + ")");
                                        }
                                        else
                                        {
                                            this.isWeightEntered = true;
                                        }

                                        //this.InsertEventRFIDThreadlog("PerformScaleClick Condition: Gross not equal to 0  Case 2:" +
                                        //    "2nd instance of Scaled Count =1" + "Cart ID:" + this.txtCartID.Text + "Not Tiny Wt.     " +
                                        //    "    LinenItem:" + VC.ToString(dgvItemsList.SelectedRows[0].Cells["Item"]) +
                                        //        "  Net Weight:" + this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value
                                        //        + "   Gross Weight:" + this.grossWeight
                                        //        + "     Tare Wt.:" + this.lblTareNumber.Text);
                                    }
                                }
                                this.dgvItemsList.Rows[selectedIndex].Cells["IsSingleItem"].Value = 1;
                            }
                            else
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["IsSingleItem"].Value = 0;
                            }
                        }
                    }

                    if (scaledCount > 1)
                    {
                        this.dgvItemsList.Rows.Add();
                        this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                            Cells["Item"].Value = "Sub Total";

                        int netWeight = 0;

                        foreach (DataGridViewRow row in this.dgvItemsList.Rows)
                        {
                            if (row.Cells["Item"].Value.ToString() == "Sub Total")
                            {
                                row.Cells["Item"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                                Font fnt = new System.Drawing.Font("Sans Serif", 9, FontStyle.Bold);
                                row.Cells["Item"].Style.Font = fnt;
                                row.Cells["NetWeight1"].Style.Font = fnt;

                                if (string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                                {
                                    row.Cells["NetWeight1"].Value = netWeight;
                                }
                                else if (VC.ToDecimal(row.Cells["NetWeight1"].Value) < 0)
                                {
                                    Classes.Common.ConfirmMessageRetryCancel("Negative Net Weight appeared. \n " +
                                        "Please Recheck the Item Weight!!!");
                                }
                            }
                            else
                            {
                                if ((row.Cells["Wt"].Value != null)
                                    && (!string.IsNullOrEmpty(row.Cells["Wt"].Value.ToString()))
                                    && (!(VC.ToDecimal(row.Cells["Wt"].Value) < 0)))
                                {
                                    netWeight = Convert.ToInt32(row.Cells["Wt"].Value);
                                }
                                //Written by Ravi K on 01st Oct 2013 to warn the user if
                                //the wt is being considered to be in negative.
                                else if (VC.ToDecimal(row.Cells["Wt"].Value) < 0)
                                {
                                    Classes.Common.ConfirmMessageRetryCancel("Negative Weight appeared. \n" +
                                        " Please Recheck the Item Weight!!!");
                                }
                            }
                        }
                    }

                    foreach (DataGridViewRow row in this.dgvItemsList.Rows)
                    {
                        // Added by : Suvarna S.    Date : 22-Feb-2012
                        // Reason   : To add data for calculated wt and percentage in item list
                        int qty = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["Qty"].Value)))
                        {
                            qty = Convert.ToInt32(VC.ToString(row.Cells["Qty"].Value).Replace(",", ""));
                        }

                        decimal avgClPcWt = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["AvgClPcWeight1"].Value)))
                        {
                            avgClPcWt = Convert.ToDecimal(row.Cells["AvgClPcWeight1"].Value);
                        }

                        decimal netWt = 0;
                        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                        {
                            netWt = Convert.ToDecimal(row.Cells["NetWeight1"].Value);
                        }

                        if ((!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                            && ((Convert.ToDecimal(row.Cells["NetWeight1"].Value)) > 0))
                        {
                            decimal percentage = 0;
                            //written by Ravi K on 24th Dec 2013 to avoid the calculation when the 
                            //billing method is billed by wt and linen type is regular.
                            //start
                            if (row.Cells["txtCalculated"].Value == "C")
                            {
                                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["PhysicalCount"].Value)))
                                {
                                    if (row.Cells["PhysicalCountEntry"].Value.ToString() == "7")
                                    {
                                        row.Cells["CalculatedWt"].Value =
                                            Math.Round(avgClPcWt, 1);

                                    }
                                    else
                                    {
                                        row.Cells["CalculatedWt"].Value =
                                            Math.Round((Convert.ToInt32(row.Cells["PhysicalCount"].Value) * avgClPcWt), 1);

                                    }

                                    //modified by Umesh for testing
                                    if ( Convert.ToInt32(row.Cells["PhysicalCount"].Value) == 0)
                                    {                                      
                                        percentage = Math.Round(((netWt / (1 * avgClPcWt) - 1)) * 100, 1);                                                                       
                                    }
                                    else
                                    {
                                        percentage = Math.Round(((netWt
                                           / (Convert.ToInt32(row.Cells["PhysicalCount"].Value) * avgClPcWt) - 1)) * 100, 1);
                                    }
                                   


                                    //double calcWeight = (Convert.ToDouble(row.Cells["NetWeight1"].Value) /
                                    //        Convert.ToDouble(row.Cells["CalculatedWt"].Value));

                                    //percentage = Math.Round(((Convert.ToInt32(calcWeight)
                                    //        / Convert.ToInt32(this.grossWeight) - 1)) * 100, 1);

                                    //var  FirstItemPercentage = ((Convert.ToDecimal(calcWeight) / this.grossWeight) - 1) * 100;

                                    //Implemented by Ravi K on 27th May 2014 to Calculate the percentage for Resonability Test.
                                    if (Convert.ToInt32(row.Cells["IsSingleItem"].Value) == 1)
                                    {
                                        double calcWeight = (Convert.ToDouble(row.Cells["NetWeight1"].Value) /
                                             Convert.ToDouble(row.Cells["CalculatedWt"].Value));

                                        //Added condition to skip halt screen for low scale - Calculated wgt < 5 lbs - No reasonability test - Vijay Parmar - 27/03/2017
                                        if (Convert.ToDouble(row.Cells["CalculatedWt"].Value) > 5)
                                        {
                                            //percentage = Math.Round(((Convert.ToInt32(calcWeight)
                                            //    / (Convert.ToInt32(row.Cells["PhysicalCount"].Value) * avgClPcWt) - 1)) * 100, 1);

                                            double assumedReasonableWeight = calcWeight - 1;
                                            double percentReasonableweight = Convert.ToDouble(assumedReasonableWeight) * 100;
                                            int systemEnabledReasonabilityWt = VC.ToInt32(BL.SystemSettings.SystemSettingsSelectValue(
                                                VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

                                            InsertHoldScreenEventlog(assumedReasonableWeight, calcWeight, percentReasonableweight, systemEnabledReasonabilityWt, netWt);

                                            if ((percentReasonableweight < systemEnabledReasonabilityWt)
                                                && (percentReasonableweight <= ((-1) * systemEnabledReasonabilityWt))
                                                && (Convert.ToInt32(row.Cells["isTcisHalt"].Value) != 1))
                                            {
                                                if (!this.HaltTCIS())
                                                {
                                                    this.OnDataGridViewCellContentClick(13);
                                                    this.isTcisNotHalted = true;

                                                    return;
                                                }
                                                else
                                                {
                                                    if (dgvItemsList.Columns.Contains("isTcisHalt"))
                                                    {
                                                        row.Cells["isTcisHalt"].Value = 1;
                                                    }
                                                }
                                            }
                                            else if ((percentReasonableweight < ((-1) * systemEnabledReasonabilityWt))
                                                && (Convert.ToInt32(row.Cells["isTcisHalt"].Value) != 1))
                                            {
                                                if (!this.HaltTCIS())
                                                {
                                                    this.OnDataGridViewCellContentClick(13);
                                                    this.isTcisNotHalted = true;
                                                    return;
                                                }
                                                else
                                                {
                                                    if (dgvItemsList.Columns.Contains("isTcisHalt"))
                                                    {
                                                        row.Cells["isTcisHalt"].Value = 1;
                                                    }
                                                }
                                            }
                                            else if ((percentage > 150)
                                                && (Convert.ToInt32(row.Cells["isTcisHalt"].Value) != 1))
                                            {
                                                if (!this.HaltTCIS())
                                                {
                                                    this.OnDataGridViewCellContentClick(13);
                                                    this.isTcisNotHalted = true;
                                                    return;
                                                }
                                                else
                                                {
                                                    if (dgvItemsList.Columns.Contains("isTcisHalt"))
                                                    {
                                                        row.Cells["isTcisHalt"].Value = 1;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                //changed the PhysicalCount Value Validation to String and checkign for null
                                //by Ravi K on 3rd Jan 2014.
                                //Added by Ravi K on 2nd Jan 2014 to Calculate the Calculatted Net Wt. and 
                                //%difference when the Physical Count Entry is thru wearout or Abused.
                                if ((Convert.ToInt32(row.Cells["PhysicalCountEntry"].Value) == 3)
                                    && (string.IsNullOrEmpty(Convert.ToString(row.Cells["PhysicalCount"].Value)))
                                    && (this.billingMethod == 0))
                                {
                                    row.Cells["CalculatedWt"].Value = string.Empty;
                                    percentage = 0;
                                }
                                else
                                {

                                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["PhysicalCount"].Value)))
                                    {
                                        row.Cells["CalculatedWt"].Value =
                                            Math.Round((Convert.ToInt32(row.Cells["PhysicalCount"].Value) * avgClPcWt), 1);
                                        //Changed the formula from Physicalcount * avgcl.pc.wt / net wt. to 
                                        //(net wt./(Physicalcount *avgclpcwt)) on 7th Jan 2014 by Ravi K.
                                        percentage =
                                            Math.Round(((netWt / (Convert.ToInt32(row.Cells["PhysicalCount"].Value)
                                            * avgClPcWt)) - 1) * 100, 1);
                                    }
                                }
                            }
                            //End
                            //Added by Ravi K on 3rd Jan 2014 to Avoid the Display of Zero 
                            //when percentage is zero.
                            if (percentage == 0)
                            {
                                row.Cells["Percentage"].Value = String.Empty;
                            }
                            else if (percentage < 0)
                            {
                                row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                                row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                            }
                            else
                            {
                                row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                                row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                            }
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
                        {
                            double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

                            if (percentageCalculation < 0)
                            {
                                percentageCalculation = percentageCalculation * -1;
                            }

                            if ((Convert.ToDouble(percentageCalculation) >= 0)
                                && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
                            {
                                row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
                                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                row.Cells["Percentage"].Style.Font = style;
                            }
                            else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
                                && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
                            {
                                row.Cells["Percentage"].Style.ForeColor = Color.Blue;
                                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                row.Cells["Percentage"].Style.Font = style;
                            }
                            else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
                            {
                                row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
                                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                row.Cells["Percentage"].Style.Font = style;
                            }
                        }

                        if ((!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                            && ((Convert.ToDecimal(row.Cells["NetWeight1"].Value)) > 0))
                        {
                            if ((!string.IsNullOrEmpty(Convert.ToString(row.Cells["CalculatedWt"].Value)))
                            && ((Convert.ToDecimal(row.Cells["CalculatedWt"].Value)) > 0))
                            {
                                double calcWeight1 = (Convert.ToDouble(row.Cells["NetWeight1"].Value) /
                                            Convert.ToDouble(row.Cells["CalculatedWt"].Value));
                                InsertNetWeightEventlog(calcWeight1, netWeight);
                            }
                        }
                    }


                    this.lblNetNumber.Text = VC.ToString(this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text));
                    this.btnNextItem.Select();
                    this.btnNextCart.Enabled = true;
                    this.btnClose.Enabled = true;
                    this.scaleClickFlag = true;
                }
                else
                {
                    //Modified by Ravi K 16th Oct 2013 to make the message meaningfull when the wt's are not reasonable
                    MessageBox.Show("Current Gross Wt.(" + this.grossWeight + ")\ncannot be Less than " +
                                                "the Gross Wt.(" + this.lblGrossNumber.Text.Trim() + ") of Previous Items",
                                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.lblGrossNumber.Text = VC.ToString(this.grossWeight);

            }
            else
            {
                MessageBox.Show("Gross Wt. is 0.");
            }

        }

        /// <summary>
        /// Function opens enter scale form to enter scale wt manually.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By : Ravi K        Date : 25th July 2013
        /// Mod Reason  : made the object declaration
        ///                Global as it is required to refer the dialog Result at multiple locations
        ///                while validating the manual weight entries.
        /// </summary>
        private void GetScaleWeightManually()
        {
            //Added by Umesh for understanding the logic on 26/02/2023  
            //create the object of form and open it 
            //sending the current gross wt, tare wt and max cart wt
            //prev net wt set to 0


            //Modified By Ravi K on 25th July 2013 by making the object declaration
            //Global as it is required to refer the dialog Result at multiple locations
            //while validating the manual weight entries.
            objOutgoingCleanScaleWeight =
                    new OutgoingCleanScaleWeightForm
                    (this.menuName, this.dgvItemsList.Rows.Count, true);
            objOutgoingCleanScaleWeight.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);
            objOutgoingCleanScaleWeight.TareWeight = VC.ToDecimal(this.lblTareNumber.Text);
            //Yogesh 29-May-2019 to get the max gross wt of a customer
            objOutgoingCleanScaleWeight.MaxCartwt = this.dCustomerCartMaxWt;
            //Added by Umesh on 27/03/2023
            objOutgoingCleanScaleWeight.IsBagButtonClicked = this.isBagButtonClicked;
            //Added by Ravi K on 20th Sep 2013 to validate the gross weight not to be less than
            //previous gross weight of the items added previously.
            this.prevNetWeight = 0;

            if (this.dgvItemsList.Rows.Count > 0)
            {

                foreach (DataGridViewRow dgvItemListRowWeight in this.dgvItemsList.Rows)
                {
                    if (!dgvItemListRowWeight.Selected)
                    {
                        //Added by Ravi K on 03rd Oct 2013 to avoid the exception raised when multiple Items 
                        //are added and onyl 1 wt for all the items is to be considered.
                        if (!string.IsNullOrEmpty(VC.ToString(dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value)))
                        {
                            if (!String.IsNullOrEmpty(VC.ToString(dgvItemListRowWeight.Cells["NetWeight1"].Value)))
                            {
                                objOutgoingCleanScaleWeight.PrevNetWeight += VC.ToInt32(dgvItemListRowWeight.Cells["NetWeight1"].Value);
                            }
                        }
                        else
                        {
                            objOutgoingCleanScaleWeight.PrevNetWeight = 0;
                        }
                    }
                }
                objOutgoingCleanScaleWeight.PrevNetWeight = VC.ToInt32(objOutgoingCleanScaleWeight.PrevNetWeight)
                    + VC.ToInt32(this.lblTareNumber.Text);
            }

            //Added by Ravi K on 22nd Aug 2013 to capture the no.of items added to the grid
            //to avoid unnecessary confirmation for the Empty Cart.
            objOutgoingCleanScaleWeight.DgvItemListCounter = this.dgvItemsList.Rows.Count;

            objOutgoingCleanScaleWeight.ShowDialog();


            this.grossWeight = VC.ToInt32(objOutgoingCleanScaleWeight.GrossWeight);

            //Temporary added by Yogesh 14-May-2019 if user cancel to enter the wt, set the grosswt to 0 
            // and disabled [Next Item] and [Next Cart] else enable and set the grosswt


            if (objOutgoingCleanScaleWeight.DrResult == System.Windows.Forms.DialogResult.Cancel) //&& Convert.ToBoolean(this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["BillMethod"].Value)
            {
                if (this.grossWeight == 0)
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["GrossWt"].Value = "0";
                if (browEnter)
                {
                    btnNextItem.Enabled = false;
                    btnNextCart.Enabled = false;
                    btnDiscards.Enabled = false;
                    chkPortableHangerBar.Enabled = true; //Added by Yogesh Gugale 11-June-2019
                }
            } //if condition added by yogesh
            else
            {
                //Added by Yoges Gugale 20-June-2019 If user re enter the scale wt for 1st item in that case preserved gross wt will
                // be set zero and added the newly gross wt
                if (this.dgvItemsList.RowCount == 1)
                {
                    this.preserveredGrossWt = 0;
                }
                //Added by Ravi K on 16th Dec 2013 to Display the Gross weight
                //in the item grid for display purpose.

                this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["GrossWt"].Value = this.grossWeight;
                //Added by Yogesh 29-April-2019
                //Ricahrd Suggestion : To avoid WITHOUT taking a weight, select a any next item
                btnNextItem.Enabled = true;
                btnDiscards.Enabled = true;
                btnNextCart.Enabled = true;
                //commented by Umesh while doing hanger bar enhancement
                //chkPortableHangerBar.Enabled = false; //Added by Yogesh Gugale 11-June-2019
            }

            this.isWeightManualyEntered = true;

            this.objOutgoingCleanScaleWeight.DrResult = objOutgoingCleanScaleWeight.DrResult;





        }

        /// <summary>
        /// Function opens enter scale form
        /// Gets the gross wt entered and does necessary operations on this form
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnScaleClick(bool isManual, object sender, EventArgs e)
        {
            this.lblReadWeight.Text = "0";
            this.readingWeight_CartID = false;

            if (!isManual)
            {
                for (int i = 1; i <= 130; i++)
                {
                    this.lblReadWeight.Text = VC.ToString(this.grossWeight);

                    if (!readingWeight_CartID)
                    {
                        this.grossWeight = this.GetScaleWeight();
                    }

                    if (this.grossWeight > 0)
                    {
                        this.readingWeight_CartID = true;
                        break;
                    }
                }
            }

            if (this.grossWeight == 0)
            {
                this.GetScaleWeightManually();
            }

            //if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
            //{

            //Commented by Ravi K on 31st Aug 2013 for implementation of Tiny Weight Functionality
            //when carts are read thru scale.
            //if (this.preserveredGrossWt == this.grossWeight)
            //{
            //    this.drResult = MessageBox.Show("Last item has zero net weight. Reweigh last item.", "", MessageBoxButtons.OK);
            //}
            //Added by Ravi K on 31st Aug 2013 to Accept and calculate the cart weights for Tiny Weights.
            if (this.dgvItemsList.Rows.Count > 0)
            {
                if ((this.preserveredGrossWt == this.grossWeight) && (this.grossWeight < (this.preserveredGrossWt + 1)))
                {
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 1;
                }
                else
                {
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 0;
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Scaled"].Value = null;
                }
            }

            if (this.grossWeight != 0)
            {
                if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                        && (this.dgvItemsList.Rows.Count == 0))
                {
                    this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);

                    this.scaleClickFlag = true;
                }
                else
                {
                    if (this.dgvItemsList.Rows.Count >= 1)
                    {
                        int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                        int billM = 0;

                        if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemsList.
                            Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value)))
                        {
                            billM = VC.ToInt32(this.dgvItemsList.Rows
                                [this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
                        }

                        //Added by Ravi K on 20th Sep 2013 to validate the gross weight not to be less than
                        //previous gross weight of the items added previously.
                        if (!isWeightManualyEntered)
                        {
                            this.prevNetWeight = 0;
                            if (this.dgvItemsList.Rows.Count > 0)
                            {
                                //Added by Ravi K on 03rd Oct 2013 to avoid the exception raised when multiple Items 
                                //are added and onyl 1 wt for all the items is to be considered.
                                if (!string.IsNullOrEmpty(VC.ToString(dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value)))
                                {
                                    foreach (DataGridViewRow dgvItemListRowWeight in this.dgvItemsList.Rows)
                                    {
                                        if (!dgvItemListRowWeight.Selected)
                                        {
                                            this.prevNetWeight += VC.ToInt32(dgvItemListRowWeight.Cells["NetWeight1"].Value);
                                        }
                                    }
                                    this.prevNetWeight = VC.ToInt32(this.prevNetWeight) + VC.ToInt32(this.lblTareNumber.Text);
                                }
                            }
                        }

                        if (billM == 1)
                        {
                            if (this.IsWeightReasonable())
                            {
                                this.CalculateQuantity();
                                this.PerformScaleClick(selectedIndex);

                                foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                                {
                                    dgvRow.Cells["Scaled"].Value = "1";
                                }

                                this.scaleClickFlag = true;
                            }
                            else
                            {

                                //Commented by Yogesh 13-May-2019 to preserve the pervious gross and Net wt if weight is not reasonable
                                // this.lblGrossNumber.Text = "0";
                                //Temporary added by Yogesh 14-May-2019 to delete the entry on unresonable wt
                                OnDataGridViewCellContentClick(13);
                                this.scaleClickFlag = false;
                            }
                        }
                        else
                        {
                            this.CalculateQuantity();
                            this.PerformScaleClick(selectedIndex);

                            foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                            {
                                dgvRow.Cells["Scaled"].Value = "1";
                            }

                            this.scaleClickFlag = true;
                        }
                    }
                    else
                    {
                        if (this.IsWeightReasonable())
                        {
                            this.PerformScaleClick(0);

                            this.scaleClickFlag = true;
                        }
                    }
                }
            }

            //}
            //else
            //{
            //    this.scaleClickFlag = false;
            //}

            this.preserveredGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());
        }

        /// <summary>
        /// Function will ask for the confirmation before closing the form
        /// Created By  : Suvarna S.    Date : 18-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <return>bool</return>
        private bool SaveDataBeforeClosingForm()
        {
            bool saveFlag = true;

            if (this.dgvItemsList.Rows.Count != 0)
            {
                Classes.Common.ShowMessage("Next Cart must be clicked prior to closing Outgoing Clean" +
                    " or else no information for the current cart will be saved.");
                this.btnNextCart.Select();
                saveFlag = false;
            }

            if (saveFlag)
            {
                if (this.txtCartID.Text.Trim() != string.Empty)
                {
                    Classes.Common.ShowMessage("Cancel must be clicked prior " +
                        "to closing Outgoing Clean.");
                    this.btnCancel.Select();
                    saveFlag = false;
                }
            }

            return saveFlag;
        }

        /// <summary>
        /// Function deletes data from OC and updates the datagridview
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnPendingManifestCellClick(int index)
        {
            if (!string.IsNullOrEmpty(VC.ToString(
                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value)))
            {
                int cartID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value);

                int custID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerID"].Value);

                int divID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerDivisionID"].Value);

                this.outgoingCleanNumber = BL.OutgoingClean.OutgoingCleanSelectID(
                    custID, cartID, divID);

                if (!string.IsNullOrEmpty(this.outgoingCleanNumber))
                {
                    BL.OutgoingClean.OutgoingCleanDelete(this.outgoingCleanNumber);
                    BL.OutgoingClean.OutgoingCleanLinenItemDelete(this.outgoingCleanNumber);

                    this.GetPendingManifestCartsForCustomerAndDivision(false);
                }
                else
                {
                    if (index != 0)
                    {
                        if (this.dgvPendingManifest.Rows.Count > 0)
                        {
                            this.dgvPendingManifest.Rows.RemoveAt(index);
                        }
                    }
                }

                if (index != 0)
                {
                    if (this.dgvPendingManifest.Rows.Count > index)
                    {
                        this.dgvPendingManifest.Rows[index - 1].Selected = true;
                    }
                    else if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[this.dgvPendingManifest.Rows.Count - 1].Selected = true;
                    }
                }
                else
                {
                    if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[0].Selected = true;
                    }
                }
            }
        }

        /// <summary>
        /// Functions calls ManifestForm for create functionality
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallManifestForm()
        {
            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                if (this.dgvPendingManifest.SelectedRows.Count > 0)
                {
                    this.customerID = VC.ToInt32(
                        this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value);

                    ManifestForm objManifestFormCreate = new ManifestForm(
                                OperationEnum.Create, this.Text, 1);
                    objManifestFormCreate.CustomerID = this.customerID;
                    objManifestFormCreate.ShowDialog();
                    this.drResult = objManifestFormCreate.DrResult;

                    this.GetPendingManifestCartsForCustomerAndDivision(false);
                }
            }
        }

        /// <summary>
        /// Functions allows user to enter wt manually.
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By : Ravi K        Date : 23rd Aug 2013
        /// Mod Reason  : Removed the message Attn: Weighmaster..
        ///               and removed the elese condition to calculate the gross 
        ///               and net weigths.
        /// </summary>      
        private void ManualWeightEntry(object sender, EventArgs e)
        {
            //Added by Umesh for understanding the logic on 26/02/2023  
            //if global gross wt value is 0 and it has rows available in gridview
            //then it will call the form for getting the manual weight from user
            //if the grid is not having ay rows then warning message will come

            if (this.grossWeight == 0)
            {
                //Added by Ravi K on 25th Sep 2013 as there was a possibility for the user trying to 
                //enter the wt's without add an item in case the first item is added 
                //and deleted
                if (dgvItemsList.Rows.Count > 0)
                {
                    this.GetScaleWeightManually();
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("Cannot Accept the Gross Weight without an Item.\n" +
                                                    "Please Add an Item");
                    return;
                }
            }

            if (this.objOutgoingCleanScaleWeight.DrResult != System.Windows.Forms.DialogResult.Cancel)
            {
                if ((this.preserveredGrossWt == this.grossWeight) && (this.grossWeight < (this.preserveredGrossWt + 1)))
                {
                    //Changed by Ravi K on 22nd Aug 2013 to point the user to re-enter Gross weight
                    //where as initially this snippet cleared the whole grid.                    
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 1;
                }
                else
                {
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 0;
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Scaled"].Value = null;
                }

                if (this.grossWeight != 0)
                {
                    if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                            && (this.dgvItemsList.Rows.Count == 0))
                    {
                        this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);
                    }
                    else
                    {
                        if (this.dgvItemsList.Rows.Count >= 1)
                        {
                            int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;
                            if (isDiscardItem || (btnSelectLinenType.Text == sNewLinen) || (btnSelectLinenType.Text == sInventory)
                                || (btnSelectLinenType.Text == sSoilCounts) || (btnSelectLinenType.Text == sHypoallergenic)) //Added by Yogesh 6-June-2019 YDiscard and 17-June-2019
                            {
                                this.billingMethod = 1;
                            }

                            if (this.billingMethod == 1)
                            {
                                if (this.IsWeightReasonable())
                                {
                                   
                                        this.CalculateQuantity();
                                        this.PerformScaleClick(selectedIndex);

                                        //if (IsItemsNetWeightMatchingWithLabel())
                                        //{
                                            if (bLessGrossWt)
                                            {
                                                OnDataGridViewCellContentClick(13);
                                                bLessGrossWt = false;
                                            }
                                        //}
                                        //else
                                        //{
    
                                        //}

                                   
                                }
                                else
                                {

                                    //Commented by Yogesh 13-May-2019 to preserve the pervious gross and Net wt if weight is not reasonable
                                    //this.lblGrossNumber.Text = "0";
                                    // Temporary : Added by yogesh 14-May-2019 to delete the entry of unresonable wt
                                    OnDataGridViewCellContentClick(13);
                                }
                            }
                            else
                            {
                                this.CalculateQuantity();
                                this.PerformScaleClick(selectedIndex);

                                if (bLessGrossWt)
                                {
                                    OnDataGridViewCellContentClick(13);
                                    bLessGrossWt = false;
                                }
                            }

                            foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                            {
                                dgvRow.Cells["Scaled"].Value = "1";
                            }

                        }
                        else
                        {
                            if (this.IsWeightReasonable())
                            {
                                this.PerformScaleClick(0);
                            }
                        }
                    }

                    this.scaleClickFlag = true;
                }
                else
                {
                    if (this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value.ToString() == "1")
                    {
                        this.scaleClickFlag = true;
                    }
                }

               
            }
            else
            {
                this.scaleClickFlag = false;
            }

            this.preserveredGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());


            //IsItemsNetWeightMatchingWithLabel();

            //Written by Ravi K on 28th May 2014 to avoid the Index out of Range error 
            //occurred after implementing the functionality for Reasonability Test.
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
                //Written by Ravi K on 17th Jan 2014 to provide the functionality for 
                //generating the Discard Ticket.
                if (!string.IsNullOrWhiteSpace(VC.ToString(
                    this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Type"].Value)))
                {
                    this.InsertDiscardLinenItems();
                }
            }
        }

        /// <summary>
        /// Temp. function created for calling manual weight button
        /// Created By  : Umesh W.    Date : 22-Feb-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>

        private void CallManulaWeightButtonFromDiscards(decimal grosswtFromDiscard)
        {
         
            this.dtmGrossWtEntered = GetCurrentDateTimeAndUser();
            this.grossWeight = Classes.VC.ToInt32(grosswtFromDiscard);


            if ((this.preserveredGrossWt == this.grossWeight) && (this.grossWeight < (this.preserveredGrossWt + 1)))
            {
                //Changed by Ravi K on 22nd Aug 2013 to point the user to re-enter Gross weight
                //where as initially this snippet cleared the whole grid.                    
                this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 1;
            }
            else
            {
                this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTinyWt"].Value = 0;
                this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["Scaled"].Value = null;
            }

            if (this.grossWeight != 0)
            {
                //if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                //        && (this.dgvItemsList.Rows.Count == 0))
                //{
                //    this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);
                //}
                //else
                //{
                    if (this.dgvItemsList.Rows.Count >= 1)
                    {
                        int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;
                        if (isDiscardItem || (btnSelectLinenType.Text == sNewLinen) || (btnSelectLinenType.Text == sInventory)
                            || (btnSelectLinenType.Text == sSoilCounts) || (btnSelectLinenType.Text == sHypoallergenic)) //Added by Yogesh 6-June-2019 YDiscard and 17-June-2019
                        {
                            this.billingMethod = 1;
                        }

                        if (this.billingMethod == 1)
                        {
                            //if (this.IsWeightReasonable())
                            //{
                                this.CalculateQuantity();
                                this.PerformScaleClick(selectedIndex);
                                if (bLessGrossWt)
                                {
                                    OnDataGridViewCellContentClick(13);
                                    bLessGrossWt = false;
                                }
                            //}
                            else
                            {

                                //Commented by Yogesh 13-May-2019 to preserve the pervious gross and Net wt if weight is not reasonable
                                //this.lblGrossNumber.Text = "0";
                                // Temporary : Added by yogesh 14-May-2019 to delete the entry of unresonable wt
                                OnDataGridViewCellContentClick(13);
                            }
                        }
                        else
                        {
                            this.CalculateQuantity();
                            this.PerformScaleClick(selectedIndex);

                            if (bLessGrossWt)
                            {
                                OnDataGridViewCellContentClick(13);
                                bLessGrossWt = false;
                            }
                        }

                        foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                        {
                            dgvRow.Cells["Scaled"].Value = "1";
                        }

                    }
                    else
                    {
                        if (this.IsWeightReasonable())
                        {
                            this.PerformScaleClick(0);
                        }
                    }
                //}

                this.scaleClickFlag = true;
            }


            this.InsertEventlog("btnManualWtEntry_Click");

        }
        

        /// <summary>
        /// Function will allow user to start/stop reading RFID data on button click
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnPauseClick()
        {
            if (this.btnPause.Text == "II &Pause")
            {
                timerBlinkingText.Enabled = true;
                this.btnPause.Text = "&Resume";
                btnPause.ForeColor = Color.Black;
                this.readingRFID_CartID = false;

                this.CancelRFIDThread_CartID();

            }
            else
            {
                timerBlinkingText.Enabled = false;
                this.btnPause.Text = "II &Pause";
                btnPause.ForeColor = Color.IndianRed;
                this.readingRFID_CartID = true;

                this.RunRFIDThread_forCartId();
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date:25th July 2013
        /// Remarks: this function enables the Timer  
        ///          to provide a blinking effect for the Customer Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ChangeSelectCustomerBackColor(object sender, EventArgs e)
        {
            if ((this.CustomerID == 0) && (!(this.Text.Contains("Outgoing Clean"))))
            {
                timerButtonColorChange.Interval = 50000;
                timerButtonColorChange.Enabled = true;
                timerButtonColorChange.Start();

                if (this.btnSelectCustomer.BackColor != Color.DarkBlue)
                {
                    this.timerButtonColorChange.Stop();
                    this.btnSelectCustomer.BackColor = Color.DarkBlue;
                    this.btnSelectCustomer.ForeColor = Color.White;
                }
                else
                {
                    this.btnSelectCustomer.BackColor = DefaultBackColor;
                    this.btnSelectCustomer.ForeColor = DefaultForeColor;
                }
            }
            else
            {
                this.timerButtonColorChange.Stop();
                this.timerButtonColorChange.Enabled = false;
                this.btnSelectCustomer.BackColor = DefaultBackColor;
                this.btnSelectCustomer.ForeColor = DefaultForeColor;
                this.btnSelectCustomer.FlatStyle = FlatStyle.Standard;
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date:19th Aug 2013
        /// remarks: function verifies and displays the Columns
        ///          depending on the billing method.
        /// </summary>
        /// <returns></returns>
        private bool DisplayItemGridColumnsbyBillingMethod()
        {
            bool isDisplayItemGridColumns = false;
            //Added by Ravi K on 3rd Jan 2014 to avoid the Exception
            //of Index out of range.
            if (this.dgvItemsList.Rows.Count > 0)
            {
                //Added additional Condition by Ravi K on 2nd Jan 2014 to avoid the column hiding 
                // for the calculated wt and % difference for Items Whose physical count
                //is input through WearOut or Abused buttons click in Item selection Screen.

                if ((this.newBillingMethod == 0) && (this.physicalCountEntryMode == 3)
                    && (!(this.dgvItemsList.SelectedRows[0].Cells["CalculatedWt"].Visible)))
                {
                    this.dgvItemsList.Columns["CalculatedWt"].Visible = false;
                    this.dgvItemsList.Columns["Percentage"].Visible = false;
                    isDisplayItemGridColumns = false;
                }
                //Written by Ravi K on 25th Mar 2014 to avoid the display of the
                //calculated wt. as the tracked items are displayed as group items.
                else if (VC.ToInt32(this.dgvItemsList.
                    Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["IsTrackedItem"].Value) == 1)
                {
                    this.dgvItemsList.Columns["CalculatedWt"].Visible = false;
                }
                else
                {
                    this.dgvItemsList.Columns["CalculatedWt"].Visible = true;
                    this.dgvItemsList.Columns["Percentage"].Visible = true;
                    isDisplayItemGridColumns = true;
                }
            }
            return isDisplayItemGridColumns;
        }

        /// <summary>
        /// Created By: Ravi K      Date:19th Dec 2013
        /// Remarks: Captures the Physical Count entered by the User.
        /// </summary>
        /// <returns></returns>
        private bool CapturePhysicalCount(OutgoingCleanSelectItemsForm objOutgoingCleanSelectItemsForm)
        {
             try
                    {

            bool isPhysicalCount = false;
            //Written by Ravi K on 2nd Jan 2014 to Avoid repetitive Display of
            //Physical Count Input screen.

            if (objOutgoingCleanSelectItemsForm.DiscardMode == "Trash")
            {
                isPhysicalCount = true;
            }
            else
            {
                if (this.physicalCountValue == 0)
                {
                    ////Added by Ravi K on 20th Dec 2013 to avoid the PhysicalCount capture when the Linen Type is Regular
                    //if (this.linenTypeID != 1)
                    //{
                   

                   
                    OutgoingCleanItemQuantityForm objPhysicalCount = new OutgoingCleanItemQuantityForm();
                    objPhysicalCount.OperationEnum = OperationEnum.ObtainPhysicalCount;
                    objPhysicalCount.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                    objPhysicalCount.IsDiscardItem = this.isDiscardItem;
                    objPhysicalCount.ShowDialog();

                    if (objPhysicalCount.DrResult == DialogResult.OK)
                    {
                        this.dgvItemsList.Columns["PhysicalCount"].Visible = true;
                        this.physicalCountValue = objPhysicalCount.PhysicalCount;
                        isPhysicalCount = true;
                    }
                    else
                    {
                        isPhysicalCount = false;
                    }
                }
                else
                {
                    isPhysicalCount = true;
                }

            }
            return isPhysicalCount;
                    }
             catch (Exception ex)
             {

                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                 throw;
             }
        
        }


        /// <summary>
        /// Created By: Ravi K      Date:19th Dec 2013
        /// Remarks: Captures the Physical Count entered by the User.
        /// </summary>
        /// <returns></returns>
        private bool CapturePhysicalCount_Discard(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            bool isPhysicalCount = false;
            //Written by Ravi K on 2nd Jan 2014 to Avoid repetitive Display of
            //Physical Count Input screen.

            if (objOutgoingCleanSelectItemsForm.DiscardMode == "Trash")
            {
                isPhysicalCount = true;
            }
            else
            {
                if (this.physicalCountValue == 0)
                {
                    ////Added by Ravi K on 20th Dec 2013 to avoid the PhysicalCount capture when the Linen Type is Regular
                    //if (this.linenTypeID != 1)
                    //{
                    OutgoingCleanItemQuantityForm objPhysicalCount = new OutgoingCleanItemQuantityForm();
                    objPhysicalCount.OperationEnum = OperationEnum.ObtainPhysicalCount;
                    objPhysicalCount.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                    objPhysicalCount.ShowDialog();

                    if (objPhysicalCount.DrResult == DialogResult.OK)
                    {
                        this.dgvItemsList.Columns["PhysicalCount"].Visible = true;
                        this.physicalCountValue = objPhysicalCount.PhysicalCount;
                        isPhysicalCount = true;
                    }
                    else
                    {
                        isPhysicalCount = false;
                    }
                }
                else
                {
                    isPhysicalCount = true;
                }

            }

            return isPhysicalCount;
        }

        /// <summary>
        /// Added By: Ravi K        Date: 23rd Sep 2013
        /// Remarks:  Function Calls Event handlers for barcode
        ///           asset tag background worker.
        /// </summary>
        //private void ActivateBarcodeAssetBackGroundWorker()
        //{
        //    bwReadBarcodeAssetTag = new BackgroundWorker();
        //    bwReadBarcodeAssetTag.DoWork += new DoWorkEventHandler(bwReadBarcodeAssetTag_DoWork);
        //    bwReadBarcodeAssetTag.RunWorkerCompleted +=
        //        new RunWorkerCompletedEventHandler(bwReadBarcodeAssetTag_RunWorkerCompleted);
        //    bwReadBarcodeAssetTag.RunWorkerAsync();

        //}

        /// <summary>
        /// Added By: Ravi K    Date: 23rd Sep 2013
        /// Remarks: Below Function runs the Barcode Asset Tag Thread
        ///          to read the barcode value from the Barcode Scanner.
        /// </summary>
        //private void RunBarcodeThread()
        //{
        //    if (!this.readingBarcode)
        //    {
        //        //BackgroundWorker 
        //        if (bwReadBarcodeAssetTag != null)
        //        {
        //            bwReadBarcodeAssetTag.WorkerSupportsCancellation = true;
        //            bwReadBarcodeAssetTag.CancelAsync();
        //            bwReadBarcodeAssetTag.Dispose();
        //        }

        //        bwReadBarcodeAssetTag = new BackgroundWorker();
        //        bwReadBarcodeAssetTag.DoWork += new DoWorkEventHandler(bwReadBarcodeAssetTag_DoWork);
        //        bwReadBarcodeAssetTag.RunWorkerCompleted +=
        //            new RunWorkerCompletedEventHandler(bwReadBarcodeAssetTag_RunWorkerCompleted);
        //        bwReadBarcodeAssetTag.RunWorkerAsync();
        //    }
        //}

        /// <summary>
        /// Created by: Ravi K      Date:05th Mar 2014
        /// Remarks: fetches the Item Name on the basis of the ID's 
        ///          pickedup from the Tracked Items Scan Activity Form.
        /// Modified By: Ravi K     Date: 24th Mar 2014
        /// Remarks: changed the return value from Void functionality to DataTable
        ///          to capture the details of the sxcanned tracked items for further 
        ///          processing the items as a group.
        /// </summary>
        /// <param name="trackedLinenItemIDs"></param>
        private DataTable GetTrackedItemDetails(string trackedLinenItemIDs)
        {
            if (!string.IsNullOrEmpty(trackedLinenItemIDs))
            {
                this.dtTrackedLinenItemDetail = new DataTable();

                this.dtTrackedLinenItemDetail = BL.TrackedLinenItem.GetLinenItemNamebyID(trackedLinenItemIDs);

                if (this.dtTrackedLinenItemDetail.Rows.Count > 0)
                {
                    ////Added by Ravi K on 24th Mar 2014 to fill the datagrid with tracked item scanned in scan activity form.
                    //foreach (DataRow drTrackedItemDetail in this.dtTrackedLinenItemDetail.Rows)
                    //{
                    this.linenItemID = VC.ToInt32(dtTrackedLinenItemDetail.Rows[0]["LinenItemID"]);
                    this.linenItemName = VC.ToString(dtTrackedLinenItemDetail.Rows[0]["Name"]);
                    this.physicalCountValue = VC.ToInt32(dtTrackedLinenItemDetail.Rows[0]["LinenItemCount"]);

                    //    if (this.dgvItemsList == null && this.dgvItemsList.Rows.Count > 0)
                    //    {

                    //    }
                }

                //}
                //else
                //{
                //    return null;
                //}
            }
            return this.dtTrackedLinenItemDetail;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 07th Mar 2014
        /// Remarks: to update the Process status for the Tracked Linenitems 
        ///          scanned and ready to be processes thru CP to avoid the 
        ///          duplication of the items counts while processing each of the 
        ///          tracked items.
        /// </summary>
        /// <param name="dtTrackedLinensScannedToProcess"></param>
        private void UpdateTrackedItemsToProcessStatus(DataTable dtTrackedLinensScannedToProcess)
        {
            if ((dtTrackedLinensScannedToProcess != null) && (dtTrackedLinensScannedToProcess.Rows.Count > 0))
            {
                Dal.ScannedTrackItemDal.UpdateToProcessStatus(dtTrackedLinensScannedToProcess);
            }
        }

        #region Functions to Read Barcode Asset Tag

        //void bwReadBarcodeAssetTag_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    do
        //    {
        //        if (this.isCartManuanlyEntered)
        //        {
        //            if (!isWeightManualyEntered)
        //            {
        //                if (!readingWeight_CartID)
        //                {
        //                    this.CancelRFIDThread();
        //                    this.grossWeight = this.GetScaleWeight();
        //                }
        //            }

        //            //if (this.grossWeight == 0)
        //            //{
        //            //    this.rfidData_CartID = this.ReadRFID();
        //            //}
        //            //Written by Ravi K on 29th Aug 2013 to cancel RFID Thread
        //            //as per the reflection of Comm. Failure when CP is Opened 
        //            //through CS - New.
        //            if (this.grossWeight == 0)
        //            {
        //                this.rfidData_CartID = this.ReadRFID();
        //            }
        //            //else
        //            //{
        //            //    this.CancelRFIDThread();
        //            //    return;
        //            //}
        //        }
        //        else
        //        {
        //            this.rfidData_CartID = this.ReadRFID();
        //        }

        //    } while
        //    ((this.isOpened)
        //    && (this.isCartManuanlyEntered)
        //    && (string.IsNullOrEmpty(this.rfidData_CartID))
        //    && (!this.readingRFID)
        //    && (this.btnPause.Text == "II &Pause"));
        //}

        //void bwReadBarcodeAssetTag_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        this.CancelRFIDThread();
        //        this.PerformAfterGettingRFIDCode(sender, e, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}

        #endregion Functions to Read Barcode Asset Tag

        #region Functions To Read Scale Data

        /// <summary>
        /// Function reads scale wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private int GetScaleWeight()
        {
            SerialPort serialPortScale = new SerialPort();
            try
            {
                this.readingWeight_CartID = true;
                this.grossWeight = 0;

                // Check if port is not null and not opened
                if (serialPortScale != null)
                {
                    if (serialPortScale.IsOpen)
                    {
                        serialPortScale.Close();
                    }
                }

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(port))
                {
                    // Open port
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8, StopBits.One);

                    if (!serialPortScale.IsOpen)
                    {
                        //Thread.Sleep(500);
                        serialPortScale.Open();
                    }

                    //Thread.Sleep(50);

                    //Added by Ravi K on 07th Aug 2013 to check the Scale Communication aspect.
                    serialPortScale.Handshake = Handshake.None;

                    // Fire print of equipment
                    //if (VC.ToBoolean(System.IO.Ports.SerialPinChange.DsrChanged))
                    //{
                    // Fire print of equipment
                    serialPortScale.Write("P");

                    // Read data
                    Thread.Sleep(100);

                    string readData = serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        this.InfoMessageCartWeight(dataTrimed);
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                this.readingWeight_CartID = false;
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            finally
            {
                // Close port
                if (serialPortScale != null)
                {
                    serialPortScale.Close();
                    serialPortScale.Dispose();
                    GC.Collect();
                }
            }

            this.readingWeight_CartID = false;
            return this.grossWeight;
        }

        /// <summary>
        /// Call to delegate after receiving cart wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        public void InfoMessageCartWeight(String info)
        {
            if (this.lblGrossNumber.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartWeight);
                this.lblGrossNumber.Invoke(method, new object[] { info });
            }

            if (!string.IsNullOrEmpty(Convert.ToString(info)))
            {
                // Check if number 
                int number1;
                bool isNumber;
                isNumber = int.TryParse(info, out number1);

                if (isNumber)
                {
                    this.grossWeight = VC.ToInt32(info);

                    //Added by Ravi K on 16th Dec 2013 to Display the Gross weight
                    //in the item grid for display purpose.
                    if (this.grossWeight > 0)
                    {
                        this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index]
                            .Cells["GrossWt"].Value = this.grossWeight;
                    }
                }

                else
                {
                    this.grossWeight = 0;
                    MessageBox.Show("Please 0 the scale");
                }
            }
        }

        #endregion Functions To Read Scale Data

        #region Functions To Read RFID Data

        /// <summary>
        /// Function checks for serial port object if its open first it closes it
        /// then creates event handler for data received event of serial port
        /// and finally opens serial port
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void OnCartIDClick()
        {
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    this.btnSelectCartID.Enabled = false;
                    this.btnBag.Enabled = false;
                    this.btnEditCart.Enabled = false;
                    this.btnManualWtEntry.Enabled = false;
                    this.btnScale.Enabled = false;
                    this.btnNextItem.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    //this.btnPrintTicket.Enabled = false;
                    this.btnClose.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnCreateDM.Enabled = false;
                    this.btnRefresh.Enabled = false;
                    this.btnEditCartContents.Enabled = false;
                    this.btnDiscards.Enabled = false;

                    Application.DoEvents();

                    if (serialPortRFID_CartID != null)
                    {
                        if (serialPortRFID_CartID.IsOpen)
                        {
                            serialPortRFID_CartID.Close();
                        }
                    }

                    serialPortRFID_CartID = new SerialPort(port, 9600, Parity.None, 8);

                    serialPortRFID_CartID.Open();

                    string data = serialPortRFID_CartID.ReadLine();

                    this.btnSelectCartID.Enabled = true;
                    this.btnBag.Enabled = true;
                    this.btnEditCart.Enabled = true;
                    this.btnManualWtEntry.Enabled = true;
                    this.btnScale.Enabled = true;
                    this.btnNextItem.Enabled = true;
                    this.btnNextCart.Enabled = true;
                    this.btnClose.Enabled = true;
                    this.btnCancel.Enabled = true;
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        this.btnCancel.Enabled = false;
                    }
                    this.btnDiscards.Enabled = true;

                    if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.btnCreateDM.Enabled = true;
                        this.btnRefresh.Enabled = true;
                        this.btnEditCartContents.Enabled = true;
                    }
                    else
                    {
                        this.btnCreateDM.Enabled = false;
                        this.btnRefresh.Enabled = false;
                        this.btnEditCartContents.Enabled = false;
                    }

                    int humanReadableCartID = 0;

                    this.transponderCode_CartID = data;

                    this.lblRFIDCode1.Text = (data.TrimEnd('\r'));

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
                        }

                        this.InfoMessageCartID(VC.ToString(humanReadableCartID));

                        this.txtCartID.Focus();

                        if ((humanReadableCartID != 0)
                           && (humanReadableCartID != 10000))
                        {
                            this.cartTenThousand = false;
                            this.isTransponderKnown = true;
                            this.OnCartIDLeave();
                        }
                        else if (humanReadableCartID == 10000)
                        {
                            this.cartTenThousand = true;
                            this.txtCartID.Focus();
                            this.txtCartID.Select();
                        }
                        else
                        {
                            this.cartTenThousand = false;
                            MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.ForeColor = Color.Black;
                            this.isCartManuanlyEntered = true;
                            this.txtCartID.Select();
                            this.isTransponderKnown = false;

                            //Added by Ravi K on 16th Oct 2013 to display the Cart Editor Screen 
                            //when the xponder is unknown
                            if (this.DrResult == DialogResult.OK)
                            {
                                this.isCallCreateCart = true;
                                this.txtCartID.Focus();

                                //this.CallCreateCartForm(Enums.OperationEnum.Edit);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnSelectCartID.Select();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                this.txtCartID.Select();

                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.btnCreateDM.Enabled = true;
                    this.btnRefresh.Enabled = true;
                    this.btnEditCartContents.Enabled = true;
                }
                else
                {
                    this.btnCreateDM.Enabled = false;
                    this.btnRefresh.Enabled = false;
                    this.btnEditCartContents.Enabled = false;
                }
            }
            finally
            {
                serialPortRFID_CartID.Close();
            }
        }

        /// <summary>
        /// This is done to avoid cross threading exception
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        public void InfoMessageCartID(String info)
        {
            if (txtCartID.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
                txtCartID.Invoke(method, new object[] { info });
            }

            if ((info != "0") && (VC.ToInt32(info) != 10000))
            {
                txtCartID.Text = info;
                this.isCartManuanlyEntered = false;
            }
            else
            {
                txtCartID.Text = string.Empty;
                this.isCartManuanlyEntered = true;
            }

            this.txtCartID.Select();
        }

        /// <summary>
        /// This is done to avoid cross threading exception
        /// Created By  : Umesh W.    Date : 28-Jan-2024
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        public void InfoMessageHangerID(String info)
        {
            if (txtHangerBarcode.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
                txtHangerBarcode.Invoke(method, new object[] { info });
            }

                txtHangerBarcode.Text = info;
                this.isHangerBarManuanlyEntered = false;

            this.txtHangerBarcode.Select();
        }


        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode_CartID(object sender, EventArgs e, bool flag)
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.rfidData_CartID))
                    && (this.rfidData_CartID != this.preservedRfidData_CartID))
                {
                    int humanReadableCartID = 0;

                    string data = this.rfidData_CartID.TrimEnd('\r');

                    this.transponderCode_CartID = data;

                    this.lblRFIDCode1.Text = data;

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data);

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(data))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data);
                        }

                        this.InfoMessageCartID(VC.ToString(humanReadableCartID));

                        this.txtCartID.Focus();

                        if ((humanReadableCartID != 0)
                           && (humanReadableCartID != 10000))
                        {
                            this.cartTenThousand = false;
                            this.isTransponderKnown = true;
                            this.OnCartIDLeave();
                        }
                        else if (humanReadableCartID == 10000)
                        {
                            this.cartTenThousand = true;
                            this.txtCartID.Focus();
                            this.txtCartID.Select();
                        }
                        else
                        {
                            this.cartTenThousand = false;
                            this.DrResult = MessageBox.Show("Unknown RFID code " + this.rfidData_CartID.Trim()
                                + ".\nPlease enter Cart ID# manually.");
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.ForeColor = Color.Black;
                            this.isCartManuanlyEntered = true;
                            this.txtCartID.Select();
                            this.isTransponderKnown = false;
                            this.rfidData_CartID = string.Empty;

                            //Added by Ravi K on 16th July 2013 to display the Cart Editor Screen 
                            //when the xponder is unknown
                            if (this.DrResult == DialogResult.OK)
                            {
                                this.isCallCreateCart = true;
                                this.txtCartID.Focus();
                                //CallCreateCartForm(Enums.OperationEnum.Edit);
                            }
                            this.RunRFIDThread_forCartId();
                            //Added by Ravi K on 23rd Sep 2013
                            //this.RunBarcodeThread();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnSelectCartID.Select();

                        this.RunRFIDThread_forCartId();
                        //Added by Ravi K on 23rd Sep 2013
                        //this.RunBarcodeThread();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(this.preservedRfidData_CartID))
                    {
                        if (!string.IsNullOrEmpty(this.rfidData_CartID))
                        {
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData_CartID));
                        }

                        if (this.dgvPendingManifest.Rows.Count > 0)
                        {
                            if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
                                == this.rfidData_CartID)
                            {
                                MessagePopup objMessagePopup = new MessagePopup();
                                objMessagePopup.MessageText = "This cart was the most recent one processed.";
                                objMessagePopup.TimerInterval = 7000;
                                objMessagePopup.ShowDialog();
                                this.VisibleCart(false, 0, false);
                                this.txtCartID.Text = string.Empty;
                                this.txtCartID.ForeColor = Color.Black;
                                this.lblRFIDCode1.Text = string.Empty;
                                this.isCartManuanlyEntered = true;
                                this.rfidData_CartID = string.Empty;
                            }

                            this.RunRFIDThread_forCartId();
                            //Added by Ravi K on 23rd Sep 2013
                            //this.RunBarcodeThread();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Ravi K        Date : 22nd July 2013
        /// Mod Reason  : Changed the Message Box to Confirmation Box 
        ///               to allow the user to confirm and avoid the 
        ///               repetitive display of the message box  requesting the 
        ///               port name configuration.
        /// </summary>  
        private string ReadRFID_CartID()
        {
            this.readingRFID_CartID = true;
            //this.isCartManuanlyEntered = true;
            rfidData_CartID = "";

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData_CartID = "0103C7EFAB";
            //rfidData_CartID = "0103C5D0E1";
            //rfidData_CartID = "0104DB9B25";
            //rfidData_CartID = "0103963578";
            //rfidData_CartID = "0103C5D58C";
            //rfidData_CartID = "0103C5DE02";
            //rfidData_CartID = "0104DB3F92";
            //rfidData_CartID = "0104DB9815";
            //rfidData_CartID = "0103C5D475";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103951FFF";
            //rfidData_CartID = "0103951FFE";
            //rfidData_CartID = "1300483462";
            // End - While providing new build comment following code

            if (!string.IsNullOrEmpty(rfidPort_CartID))
            {
                try
                {
                    if (serialPortRFID_CartID != null)
                    {
                        if (serialPortRFID_CartID.IsOpen)
                        {
                            serialPortRFID_CartID.Close();
                        }
                    }

                    serialPortRFID_CartID = new SerialPort(rfidPort_CartID, 9600, Parity.None, 8);

                    if (!serialPortRFID_CartID.IsOpen)
                    {
                        serialPortRFID_CartID.Open();
                        rfidData_CartID = serialPortRFID_CartID.ReadLine();
                    }
                    else
                    {
                        serialPortRFID_CartID.Close();
                        serialPortRFID_CartID.Open();
                        rfidData_CartID = serialPortRFID_CartID.ReadLine();
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID_CartID.Close();
                    serialPortRFID_CartID.Dispose();
                }
            }
            else
            {
                //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
                //status for the system running TCIS.               
                bool isRFIDAvailable = false;

                List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
                BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

                if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
                {
                    isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
                }

                if (!isRFIDAvailable)
                {
                    //if (MessageBox.Show("This PC Does NOT have a RFID Capability",
                    //    "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    //{
                    this.isPortConfigured = false;
                    //}
                }
            }

            this.readingRFID_CartID = false;

            return rfidData_CartID;
        }

        #endregion Functions To Read RFID Data

        #region Functions To Print Cart Ticket

        /// <summary>
        /// Modified By: Ravi K     Date: 08th Jan 2013
        /// Remarks: Removed the extra pound for Tare Weight that appeared in the CCT Print generated for
        ///          the CCT Print generated from Cart Packer screen
        /// </summary>
        /// <param name="callingOption"></param>
        private void OnPrintTicketClick(int callingOption)
        {
            //List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();
            //objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectTopOne();

            //if (this.customerID != VC.ToInt32(objOutgoingClean[0].CustomerID))
            //{
            //    //CCTNumberOfIssue = BL.OutgoingClean.OutgoingCleanSelectTopOneForSelectedCustomer(this.customerID);
            //    MessageBox.Show("Please print the ticket again");
            //    //this.Close();
            //}
            //else
            //{
                this.GetRecentCartData(callingOption);

                //dsOutgoingCleanLinens.Tables[0].Columns.Add(new DataColumn("LinenType"));
                //for (int i = 0; i <= dsOutgoingCleanLinens.Tables[0].Rows.Count - 1; i++)
                //{
                //    dsOutgoingCleanLinens.Tables[0].Rows[i]["LinenType"] = btnSelectLinenType.Text.Replace("&", "");
                //}
                string sRepLinenType = "";

                if (LinenTypeEnum.Circulating.ToString() != btnSelectLinenType.Text.Replace("&", ""))
                    sRepLinenType = "(" + btnSelectLinenType.Text.Replace("&", "") + ")" + Environment.NewLine;
                if (dsOutgoingCleanLinens != null && dsOutgoingCleanLinens.Tables.Count > 0 && dsOutgoingCleanLinens.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dsOutgoingCleanLinens.Tables[0].Rows)
                    {
                           DataSet ds  = TenderCareSystem.Classes.Common.Inline_Process(String.Format("select DiscardDescription from OutgoingCleanLinenItems where Id={0}",Convert.ToInt32(dr["ID"])));
                           string DiscardDescription = string.Empty;

                           if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                            {
                            DiscardDescription = ds.Tables[0].Rows[0]["DiscardDescription"].ToString();
                            }
                           dr["DiscardDescription"] = DiscardDescription;
                        string ItemId = dr["LinenItemID"].ToString();
                        if (dr["LinenItemName"].ToString() == ".")
                        {
                            if (dr["DiscardTypeId"].ToString() == "6")
                            {
                                dr["LinenItemName"] = "Guest Property";
                            }
                            if (dr["DiscardTypeId"].ToString() == "7")
                            {
                                dr["LinenItemName"] = "Hotel Property";
                            }
                            if (dr["DiscardTypeId"].ToString() == "8")
                            {
                                dr["LinenItemName"] = "Trash";
                            }
                        }
                        else
                        {
                            if (dr["DiscardTypeId"].ToString() == "6")
                            {
                                dr["LinenItemName"] = "Guest Property";
                            }
                            if (dr["DiscardTypeId"].ToString() == "7")
                            {
                                dr["LinenItemName"] = "Hotel Property";
                            }
                            if (dr["DiscardTypeId"].ToString() == "8")
                            {
                                dr["LinenItemName"] = "Trash";
                            }
                        }

                        //foreach (DataGridViewRow row in dgvItemsList.Rows)
                        //{
                        //    if (ItemId == row.Cells["ItemID"].Value.ToString() || row.Cells[0].Value.ToString() == "Guest Property" || row.Cells[0].Value.ToString() == "Hotel Property")
                        //    {
                        //        dr["DiscardDescription"] = row.Cells["DiscardDescription"].Value.ToString();
                        //    }

                        //}

                    }
                }

              if (!string.IsNullOrWhiteSpace(this.CustomerName)) // Ensures no null or whitespace
                {
                    try
                    {
                        // Call report viewer form
                        this.OpenReportViewer(
                            Enums.ReportNameEnum.CartTicket,
                            dsOutgoingCleanLinens,
                            Convert.ToInt32(totalNetWt),
                            VC.ToString(this.humanReadableCartID),
                            VC.ToString(this.tareWeight),
                            this.cartColor,
                            sRepLinenType + " " + this.CustomerName, // Add a space between concatenated strings
                            this.DivisionName,
                            callingOption,
                            this.userID,
                            this.reportTitle);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while generating the report: " +ex.Message, 
                            "Cart Ticket", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Client name is missing. Please ensure all details are provided before generating the ticket.",
                        "Cart Ticket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

        }

        /// <summary>
        /// Created By: Umesh W.      Date: 28th Mar 2023
        /// Remarks: Get the data for scanned cart, customer and division to edit
        /// </summary>
        public void GetCartDataForScannedCart(string OCNumber)
        {

            this.outgoingCleanNumber = OCNumber;
            // Get latest OC number
            //string OCNumber = string.Empty;
            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

          
            //Umesh - hard coded values
            //custId = 30;
            //humanReadableId = 2334;
            //divisionId = 1;


                //OCNumber = BL.OutgoingClean.OutgoingCleanSelectID(custId, humanReadableId, divisionId);

                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

                if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
                {
                    OCNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);

                    ////Added by Ravi K on 21st Aug 2013 to pickup the Gross, Tare and net weights
                    ////when the edit Last cart button is clicked.
                    //if (this.btnEditLastCartClicked)
                    //{
                        this.lblTareNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].TareWeight));
                        this.lblGrossNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].GrossWeight));
                        this.lblNetNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].NetWeight));
                        this.txtCartID.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].HumanReadableCartID));
                        //Added by Ravi K on 22nd Aug 2013 to pickup the OutGoingClean Number and the CCTNumber in
                        //the case of Edit Last Cart Button Click.
                        this.OutgoingCleanNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);
                        this.cctNumber = VC.ToString(VC.ToInt32(objOutgoingClean[0].CCTNumber));

                        if (!string.IsNullOrEmpty(objOutgoingClean[0].MachineReadableCartID))
                        {
                            this.lblRFIDCode1.Text = Convert.ToString(objOutgoingClean[0].MachineReadableCartID);
                        }
                    //}
                }
            

            // Get manifests within daterange for cart selected
            List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItem =
                BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(OCNumber);

            dtOutgoingCleanLinenItem = Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

            // Generate datatable to send it to report
            DataTable dtOutgoingCleanLinens = new DataTable();
            dtOutgoingCleanLinens = this.GenerateDataTableStructure(dtOutgoingCleanLinens);

            if ((dtOutgoingCleanLinenItem != null) &&
                (dtOutgoingCleanLinenItem.Rows.Count > 0))
            {
                //Added by Ravi K on 22nd Aug 2013 as the Totlnetweight is getting 
                //added up to the previous total net weight resulting in discrepancy in Report Totals
                this.totalNetWt = 0;

                foreach (DataRow dtRow in dtOutgoingCleanLinenItem.Rows)
                {
                    DataRow dRow = dtOutgoingCleanLinens.NewRow();

                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["LinenItemName"] = dtRow["LinenItem"];

                    if (!(Convert.ToString(dtRow["BillingMethod"]) == "1"))
                    {
                        dRow["NetWeight"] = dtRow["NetWeight"];
                        //Added by Ravi K on 15th Jan 2014 to fix the discrepancy in Net wt. Calculation
                        //in CCT.
                        if (!VC.ToBoolean(dtRow["IsTinyWt"]))
                        {
                            totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
                        }
                    }
                    else
                    {
                        //Added by Umesh on 24/03/2023
                        if (dtRow["DiscardTypeID"].ToString() == "0")
                        {
                            dRow["NetWeight"] = 0;
                        }
                        else
                        {
                            if (!VC.ToBoolean(dtRow["IsTinyWt"]))
                            {
                                dRow["NetWeight"] = this.lblNetNumber.Text;
                                totalNetWt = totalNetWt + Convert.ToDecimal(dRow["NetWeight"]);
                            }

                        }


                    }
                    dRow["Quantity"] = dtRow["Quanity"];
                    //Added by Ravi K to avoid calculation of Net wt.
                    //for items which are not single Items and considered by Quantity
                    //for measuring in CP.
                    if ((VC.ToInt32(dtRow["SubtotalAmount"]) == 0)
                        && (!(VC.ToBoolean(dtRow["IsSingleItem"]))))
                    {
                        //Added by Umesh on 24/03/2023
                        if (dtRow["DiscardTypeID"].ToString() == "0")
                        {
                            dtRow["NetWeight"] = 0;
                        }
                        else
                        {
                            dtRow["NetWeight"] = this.lblNetNumber.Text;
                        }

                    }

                    if (dtRow["NetWeight"].ToString() == "" || dtRow["NetWeight"].ToString() == " ")
                    {

                    }
                    //Added by Ravi K on 23rd Aug 2013
                    //if (!VC.ToBoolean(dtRow["IsTinyWt"]))
                    //{
                    //    //Added by Ravi K on 13th JAn 2014 to Avoid calculation of Total Net Weight
                    //    //when items are billed by Qty.
                    //    if (!(Convert.ToString(dtRow["BillingMethod"]) == "1"))
                    //    {
                    //        totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
                    //    }
                    //}
                    //added by Ravi K on 10th JAn 2014 to pass the DiscardType value to the 
                    //CCT Report.
                    dRow["DiscardTypeID"] = dtRow["DiscardTypeID"];
                    dtOutgoingCleanLinens.Rows.Add(dRow);
                }

                // Generate dataset to send to report
                this.dsOutgoingCleanLinens = new DataSet();
                this.dsOutgoingCleanLinens.Tables.Add(dtOutgoingCleanLinens);

                //if (callingOption == 1)
                //{
                //    this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                //    this.tareWeight = VC.ToInt32((this.lblTareNumber.Text.Trim()));
                //    this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(humanReadableCartID));
                //    this.CustomerName = Convert.ToString(this.btnSelectCustomer.Text.Trim().PadRight(15));
                //    this.DivisionName = Convert.ToString(this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&"));
                //}
                //else
                //{
                    this.humanReadableCartID = VC.ToInt32(objOutgoingClean[0].HumanReadableCartID);
                    //Removed  # as this character prints twice in the report by Ravi K on 17th Jun 2013
                    this.tareWeight = VC.ToInt32(objOutgoingClean[0].TareWeight);
                    this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(this.humanReadableCartID));
                    int cust = Convert.ToInt32(objOutgoingClean[0].CustomerID);
                    string custm = BL.Customer.GetCustomerName(cust);
                    this.CustomerName = Convert.ToString(custm.Trim().PadRight(15));
                    int div = Convert.ToInt32(objOutgoingClean[0].CustomerDivisionID);
                    string divs = BL.CustomerDivision.GetCustomerDivision(div);
                    this.DivisionName = Convert.ToString(divs.Trim().Replace("&&", "&"));
                //}

                    this.btnSelectLinenType.Text = this.linenType;

                List<Entities.OutgoingClean> objOC = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

                //Commented Temporarily to check the Discrepancies to in CCT to be reported on Commenting
                //the below code.
                //Written by Ravi K on 10th Oct 2013 to avoid the Discrepancy in 
                //the total net weights displayed for Items by Qty.
                //if (objOC[0].NetWeight != totalNetWt)
                //{
                //    totalNetWt = VC.ToDecimal(objOC[0].NetWeight);
                //}

                userID = objOC[0].UserID;

                //Added by Ravi K on 25th Oct 2013 to display the report title
                //if bags are processed "Bag Contents" and if carts "Carts Content"
                //if (this.humanReadableCartID < 0)
                //{
                //    this.reportTitle = "Bag Contents";
                //}
                //else
                //{
                //    this.reportTitle = "Cart Contents";
                //}



                //Added by Umesh on 29/03/2023

                LoadAllCartContentsData();

                this.GetCartDetails();

                this.disableImportantControls();

            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 13th Aug 2013
        /// Remarks: GetRecentCartData functions retrieves the 
        ///          very recently processed cart Data for CCT
        ///          as well as for allowing the user to Edit the 
        ///          Cart content.
        /// Modified By: Ravi K         Date:21st Aug 2013
        /// Remarks: Added an if condition to pickup the Gross, Tare and Net weight
        ///          and assign to the respective labels and assigning the values to
        ///          the labels.
        /// Modified By: Ravi K         Date:05th Sep 2013
        /// Remarks: Implemented Changes to the DivisionName value to remove extra "&" beign Displayed in the CCT.
        /// </summary>
        private void GetRecentCartData(int callingOption)
        {
            // Get latest OC number
            string OCNumber = string.Empty;
            string CCTNumberOfIssue = string.Empty;
            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

            if (callingOption == 1)
            {
                OCNumber = BL.OutgoingClean.OutgoingCleanSelectID(this.customerID, this.humanReadableCartID, this.divisionID);
            }
            else if (callingOption == 3)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectSingle(this.outGoingCleanNumberFromReprint);

                if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
                {
                    OCNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);

                    //Added by Ravi K on 21st Aug 2013 to pickup the Gross, Tare and net weights
                    //when the edit Last cart button is clicked.
                    if (this.btnEditLastCartClicked)
                    {
                        this.lblTareNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].TareWeight));
                        this.lblGrossNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].GrossWeight));
                        this.lblNetNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].NetWeight));
                        this.txtCartID.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].HumanReadableCartID));
                        //Added by Ravi K on 22nd Aug 2013 to pickup the OutGoingClean Number and the CCTNumber in
                        //the case of Edit Last Cart Button Click.
                        this.OutgoingCleanNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);
                        this.cctNumber = VC.ToString(VC.ToInt32(objOutgoingClean[0].CCTNumber));

                        if (!string.IsNullOrEmpty(objOutgoingClean[0].MachineReadableCartID))
                        {
                            this.lblRFIDCode1.Text = Convert.ToString(objOutgoingClean[0].MachineReadableCartID);
                        }
                    }
                }
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectTopOne();

                //Umesh : 26/04/2023

               


                //Umesh :25/04/2023
                if (this.customerID != VC.ToInt32(objOutgoingClean[0].CustomerID))
                {
                    //CCTNumberOfIssue = BL.OutgoingClean.OutgoingCleanSelectTopOneForSelectedCustomer(this.customerID);
                    MessageBox.Show("Wrong customer !!!!");
                    //this.Close();
                }


                if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
                {
                    OCNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);

                    //Added by Ravi K on 21st Aug 2013 to pickup the Gross, Tare and net weights
                    //when the edit Last cart button is clicked.
                    if (this.btnEditLastCartClicked)
                    {
                        this.lblTareNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].TareWeight));
                        this.lblGrossNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].GrossWeight));
                        this.lblNetNumber.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].NetWeight));
                        this.txtCartID.Text = Convert.ToString(VC.ToInt32(objOutgoingClean[0].HumanReadableCartID));
                        //Added by Ravi K on 22nd Aug 2013 to pickup the OutGoingClean Number and the CCTNumber in
                        //the case of Edit Last Cart Button Click.
                        this.OutgoingCleanNumber = Convert.ToString(objOutgoingClean[0].OutgoingCleanNumber);
                        this.cctNumber = VC.ToString(VC.ToInt32(objOutgoingClean[0].CCTNumber));

                        if (!string.IsNullOrEmpty(objOutgoingClean[0].MachineReadableCartID))
                        {
                            this.lblRFIDCode1.Text = Convert.ToString(objOutgoingClean[0].MachineReadableCartID);
                        }
                    }
                }
            }

            // Get manifests within daterange for cart selected
            List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItem =
                BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(OCNumber);

            dtOutgoingCleanLinenItem = Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

            // Generate datatable to send it to report
            DataTable dtOutgoingCleanLinens = new DataTable();
            dtOutgoingCleanLinens = this.GenerateDataTableStructure(dtOutgoingCleanLinens);

            if ((dtOutgoingCleanLinenItem != null) &&
                (dtOutgoingCleanLinenItem.Rows.Count > 0))
            {
                //Added by Ravi K on 22nd Aug 2013 as the Totlnetweight is getting 
                //added up to the previous total net weight resulting in discrepancy in Report Totals
                this.totalNetWt = 0;

                foreach (DataRow dtRow in dtOutgoingCleanLinenItem.Rows)
                {
                    DataRow dRow = dtOutgoingCleanLinens.NewRow();

                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["LinenItemName"] = dtRow["LinenItem"];
                    dRow["ID"] = dtRow["ID"];
                    if (!(Convert.ToString(dtRow["BillingMethod"]) == "1"))
                    {
                        dRow["NetWeight"] = dtRow["NetWeight"];
                        //Added by Ravi K on 15th Jan 2014 to fix the discrepancy in Net wt. Calculation
                        //in CCT.
                        if (!VC.ToBoolean(dtRow["IsTinyWt"]))
                        {
                            totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
                        }
                    }
                    else
                    {    // commented as Net wet comming as 0 while creating tickets
                        //Added by Umesh on 24/03/2023
                        //if (dtRow["DiscardTypeID"].ToString() == "0")
                        //{
                        //    dRow["NetWeight"] = 0;
                        //}
                        //else
                        //{
                            if (!VC.ToBoolean(dtRow["IsTinyWt"]))
                            {
                                dRow["NetWeight"] = dtRow["NetWeight"];
                                totalNetWt = totalNetWt + Convert.ToDecimal(dRow["NetWeight"]);
                            }
                            else
                            {
                                dRow["NetWeight"] = this.lblNetNumber.Text;
                                totalNetWt = totalNetWt + Convert.ToDecimal(dRow["NetWeight"]);
                            } 
                            
                        //}


                    }
                    dRow["Quantity"] = dtRow["Quanity"];
                    //Added by Ravi K to avoid calculation of Net wt.
                    //for items which are not single Items and considered by Quantity
                    //for measuring in CP.
                    if ((VC.ToInt32(dtRow["SubtotalAmount"]) == 0)
                        && (!(VC.ToBoolean(dtRow["IsSingleItem"]))))
                    {
                        //Added by Umesh on 24/03/2023
                        if (dtRow["DiscardTypeID"].ToString() == "0")
                        {
                            dtRow["NetWeight"] = 0;
                        }
                        else
                        {
                            dtRow["NetWeight"] = this.lblNetNumber.Text;
                        }
                       
                    }

                    //Added by Umesh on 30/03/2023
                    if (dtRow["NetWeight"].ToString() == "" || dtRow["NetWeight"].ToString() == " ")
                    {
                        dtRow["NetWeight"] = 0;
                    }

                    
                    dRow["DiscardTypeID"] = dtRow["DiscardTypeID"];
                    dtOutgoingCleanLinens.Rows.Add(dRow);
                }

               // dtOutgoingCleanLinens.Columns.Add("DiscardDescription");
                // Generate dataset to send to report
                this.dsOutgoingCleanLinens = new DataSet();
                this.dsOutgoingCleanLinens.Tables.Add(dtOutgoingCleanLinens);

                if (callingOption == 1)
                {
                    this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                    this.tareWeight = VC.ToInt32((this.lblTareNumber.Text.Trim()));
                    this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(humanReadableCartID));
                    this.CustomerName = Convert.ToString(this.btnSelectCustomer.Text.Trim().PadRight(15));
                    this.DivisionName = Convert.ToString(this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&"));
                }
                else if (callingOption == 3)
                {
                    this.humanReadableCartID = VC.ToInt32(objOutgoingClean[0].HumanReadableCartID);
                    //Removed  # as this character prints twice in the report by Ravi K on 17th Jun 2013
                    this.tareWeight = VC.ToInt32(objOutgoingClean[0].TareWeight);
                    this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(this.humanReadableCartID));
                    int cust = Convert.ToInt32(objOutgoingClean[0].CustomerID);
                    string custm = BL.Customer.GetCustomerName(cust);
                    this.CustomerName = Convert.ToString(custm.Trim().PadRight(15));
                    int div = Convert.ToInt32(objOutgoingClean[0].CustomerDivisionID);
                    string divs = BL.CustomerDivision.GetCustomerDivision(div);
                    this.DivisionName = Convert.ToString(divs.Trim().Replace("&&", "&"));
                    this.CustomerID = cust;
                }
                else
                {
                    this.humanReadableCartID = VC.ToInt32(objOutgoingClean[0].HumanReadableCartID);
                    //Removed  # as this character prints twice in the report by Ravi K on 17th Jun 2013
                    this.tareWeight = VC.ToInt32(objOutgoingClean[0].TareWeight);
                    this.cartColor = BL.Cart.GetCartColor(Convert.ToInt32(this.humanReadableCartID));
                    int cust = Convert.ToInt32(objOutgoingClean[0].CustomerID);
                    string custm = BL.Customer.GetCustomerName(cust);
                    this.CustomerName = Convert.ToString(custm.Trim().PadRight(15));
                    int div = Convert.ToInt32(objOutgoingClean[0].CustomerDivisionID);
                    string divs = BL.CustomerDivision.GetCustomerDivision(div);
                    this.DivisionName = Convert.ToString(divs.Trim().Replace("&&", "&"));
                }

                List<Entities.OutgoingClean> objOC = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

                //Commented Temporarily to check the Discrepancies to in CCT to be reported on Commenting
                //the below code.
                //Written by Ravi K on 10th Oct 2013 to avoid the Discrepancy in 
                //the total net weights displayed for Items by Qty.
                //if (objOC[0].NetWeight != totalNetWt)
                //{
                //    totalNetWt = VC.ToDecimal(objOC[0].NetWeight);
                //}

                userID = objOC[0].UserID;

                //Added by Ravi K on 25th Oct 2013 to display the report title
                //if bags are processed "Bag Contents" and if carts "Carts Content"
                if (this.humanReadableCartID < 0)
                {
                    this.reportTitle = "Bag Contents";
                }
                else
                {
                    this.reportTitle = "Cart Contents";
                }
            }
        }

        /// <summary>
        /// Function genereates datatable structure as per report requirement
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By : Ravi K        Date : 10th Jan 2014
        /// Mod Reason  : Added additional column for the DiscardType ID to display
        ///               in the CCT Report.
        /// </summary>
        /// <param name="dtCartReferences">Datatable to add columns</param>
        /// <returns>DataTable structure to send it to report</returns>
        private DataTable GenerateDataTableStructure(DataTable dtOutoingCleanLinens)
        {
            dtOutoingCleanLinens.Columns.Add("ID");
            dtOutoingCleanLinens.Columns.Add("LinenItemID");
            dtOutoingCleanLinens.Columns.Add("LinenItemName");
            dtOutoingCleanLinens.Columns.Add("NetWeight");
            dtOutoingCleanLinens.Columns.Add("Quantity");
            dtOutoingCleanLinens.Columns.Add("DiscardTypeID");
            dtOutoingCleanLinens.Columns.Add("DiscardDescription");

            return dtOutoingCleanLinens;
        }

        string cctFile = string.Empty;

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By : Ravi K        Date : 14th Dec 2012
        /// Mod Reason  : Add the Report Parameter for picking CCT Number
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, int totalNetWeight,
             string cartID, string tareWt, string color, string customer, string division, int callingOption,
            int ocUserID, string reportTitle)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;

            objReportViewerForm.PrintCallingOpt = callingOption;
            //Added by Umesh on 29/03/2023          
            //Added by Ravi K on 23rd Aug 2013 to avoid the display of Index out of Range Exception
            //when an Empty cart is being shipped.
            if ((dsReportDataset != null) && (dsReportDataset.Tables[0].Rows.Count > 0))
            {
                objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset, totalNetWeight,
                     cartID, tareWt, color, customer, division, callingOption, ocUserID, reportTitle);
                objReportViewerForm.CCTNumber = Convert.ToString(this.PickupCCTNumber());
                objReportViewerForm.Humancart = cartID;
                cctFile = objReportViewerForm.CctFileName;
                objReportViewerForm.CustomerID = this.customerID;
                //objReportViewerForm.PlantName = this.PlantName;
                //var test = PlantName;
                objReportViewerForm.Show();
                objReportViewerForm.Close();
                this.Focus();
            }
        }

        /// <summary>
        /// Created By: Ravi K       Date: 14th Dec 2012
        /// Reason: Picks Up the CCT Number for filename Convention during CartPacker.
        /// </summary>
        private string PickupCCTNumber()
        {
            string cctNumberforCartPacker;
            cctNumberforCartPacker = Convert.ToString(this.cctNumber);
            return cctNumberforCartPacker;
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, int totalNetWeight,
             string cartID, string tareWt, string color, string customer, string division, int callingOption,
            int ocUserID, string reportTitle)
        {
            int HangerWeight = 0;
            if (!string.IsNullOrEmpty(txtHangerBarcode.Text))
            {
                HangerWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);
            }

            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", Convert.ToString(cartID.Trim())));

            //Added by Ravi K on 25th Oct 2013 to avoid the error reflected when bags are processed.
            if (this.reportTitle == "Bag Contents")
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TareWeight", "NA"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TareWeight", Convert.ToString((Convert.ToInt32(tareWt)-HangerWeight) + "#")));
            }
            //Written by Ravi K on 23rd Oct 2013 to avoid the exception raised 
            //when color is not avbl. when the items are processed thru bag.
            if (!string.IsNullOrEmpty(color))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", Convert.ToString(color)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", "NA"));
            }

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", string.IsNullOrEmpty(customer) ? string.Empty : customer.Trim().PadRight(15)));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", Convert.ToString(division.Trim())));

            List<Entities.User> objUser =
                BL.User.UserSelectSingleID(ocUserID);
            string[] userN = objUser[0].Name.ToString().Split(' ');

            string userName = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;

            if (userN.Length == 1)
            {
                userName = userN[0];
            }
            else
            {
                userName = userN[0] + " " + userN[1].Substring(0, 1) + ".";
            }

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Username", Convert.ToString(userName)));

            

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWeight", Convert.ToString(totalNetWeight)));

            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

            if (callingOption == 3)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectSingle(this.outGoingCleanNumberFromReprint);

            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectTopOne();

            }

            //Umesh "  Added on 25/04/2023

            //if (this.customerID != VC.ToInt32(objOutgoingClean[0].CustomerID))
            //{

            //    MessageBox.Show("Wrong Customer !!!");
            //    //string CCTNumberInIssue = BL.OutgoingClean.OutgoingCleanSelectTopOneForSelectedCustomer(this.customerID);
            //    //cctNumber = CCTNumberInIssue;
            //}
            //else
            //{
                cctNumber = Convert.ToString(objOutgoingClean[0].CCTNumber);

            //}
            
            if (string.IsNullOrEmpty(cctNumber))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CCTNumber", "000001"));

                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.CCTNumber)
                   , "000001", true);
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                         "CCTNumber", Convert.ToString(Convert.ToInt32(cctNumber)).PadLeft(6, '0')));

            }

            //Added by Ravi K on 15th Jul 2013 to generate a barcode image for the CCTNumber and 
            //pass the barcode value as a parameter for the image control in Cart Ticket Report
            GenerateBarcode objBarCodeGenerator = new GenerateBarcode();
            objBarCodeGenerator.BarcodeText = "S" + this.cctNumber.ToString();
            //the default path will be the application startup with the folder Barcode 
            //as the default storage path for the barcode image generated.

            //Added by Umesh on 27/03/2023 added the suffix to identify is it from bag from cart


            if (this.isBagButtonClicked)
            {
                objBarCodeGenerator.BarcodeText = "B" + objBarCodeGenerator.BarcodeText;

            }
            else
            {
                objBarCodeGenerator.BarcodeText = "C" + objBarCodeGenerator.BarcodeText;

            }




            objBarCodeGenerator.BarcodeFilePath = Application.StartupPath + "\\Barcode\\";
            byte[] arrPic = objBarCodeGenerator.GetBarcodeImage();
            string sImageBase64 = Convert.ToBase64String(arrPic);

            if (!string.IsNullOrEmpty(sImageBase64))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "BarcodePath", sImageBase64));
            }

            if (callingOption == 3)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DateTimeProcessed", Convert.ToString(objOutgoingClean[0].DateTimeProcessed)));

            }
            else
            {
                string dateTimeProcessed = BL.OutgoingClean.OutgoingCleanSelectDatetimeProcessed(
    this.customerID, this.humanReadableCartID, this.divisionID);

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DateTimeProcessed", Convert.ToString(dateTimeProcessed)));


            }
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
           "ReportTitle", Convert.ToString(reportTitle.Trim())));

                 this.PlantName = this.PlantName == "Plant1" ? "Plant 1" :
                                  this.PlantName == "Plant2" ? "Plant 2" :
                                  this.PlantName == "Plant3" ? "Plant 3" :
                                  this.PlantName; 

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            "PlantName", this.PlantName));

            if (!String.IsNullOrEmpty(this.txtHangerBarcode.Text))
            {

                

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            "HangerBarcode", "Hanger bar #" + this.txtHangerBarcode.Text +" +"+ HangerWeight + " Lbs. Adj. Tare " +Convert.ToString(tareWt + "#")));

            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            "HangerBarcode", ""));

            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventRFIDThreadlog(string id)
        {
            try
            {
                Entities.EventLog objEventLog = new Entities.EventLog();
                objEventLog.TransactionType = "CP";
                objEventLog.OperationType = "Read";
                objEventLog.TransactionID = "";
                objEventLog.UserID = TenderCareInformationSystemForm.UserID;
                objEventLog.Date = DateTime.Now;
                objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
                objEventLog.LoggedOut = DateTime.Now;
                objEventLog.Data = id;

                BL.EventLog.EventLogInsert(objEventLog);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (Keys.Tab == keyData)
            {
                return true;
            }
            //Added by Ravi K on 08th Oct 2013
            //to open the Items Selection window
            //when enter is pressed after entering the 
            //barcode in the barcode textbox.
            if (this.txtBarcodeValue.Focus())
            {
                if (Keys.Enter == keyData)
                {
                    return true;
                }
            }
            return base.IsInputKey(keyData);
        }
        #endregion Functions To Print Cart Ticket

        #region Discard Tickets
        /// <summary>
        /// Created By: Ravi K         Date: 16th Jan 2014
        /// Remarks: Inserts the Discard Items to the Database and
        ///          Proceeds to Generating the Discard Ticket which 
        ///          will be exclusive to Discard Items and similar to 
        ///          CCT.
        /// </summary>
        private void InsertDiscardLinenItems()
        {
            int selectedItemIndex = 0;
            selectedItemIndex = this.dgvItemsList.SelectedRows[0].Index;

            this.objDiscardLinenItems = new Entities.DiscardLinenItems();
            objDiscardLinenItems.DiscardTicketNumber = BL.DiscardLinen.GetMaxDiscardTicketNumber();
            objDiscardLinenItems.CustomerID = this.CustomerID;
            objDiscardLinenItems.DivisionID = this.DivisionID;
            objDiscardLinenItems.DiscardLinenItemID = this.linenItemID;
            objDiscardLinenItems.DiscardLinenCategoryID = this.linenTypeID;
            objDiscardLinenItems.DiscardLinenBillingMethod = this.billingMethod;

            //if (this.billingMethod == 1)
            //{
            //    if (!string.IsNullOrWhiteSpace(VC.ToString(this.dgvItemsList.Rows[selectedItemIndex].Cells["Qty"].Value)))
            //    {
            //        objDiscardLinenItems.Discard_Quantity = VC.ToInt32(this.dgvItemsList.Rows[selectedItemIndex].Cells["Qty"].Value);
            //    }
            //    else
            //    {
            //        objDiscardLinenItems.Discard_Quantity = 0;
            //    }
            //}
            //else
            //{
            objDiscardLinenItems.Discard_Quantity = VC.ToInt32(this.dgvItemsList.Rows[selectedItemIndex].Cells["PhysicalCount"].Value);
            //}

            if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8 || this.physicalCountEntryMode == 9)
            {
                if (!this.isBagButtonClicked)
                {
                    
                }
                else
                {
                    //this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value = this.grossWeight.ToString();
                }
            }
            else
            {
                this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value = this.grossWeight.ToString();
            }
            
           
            if (this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value.ToString() == "")
            {
                //if(this.CustomerID==60)
                //{
                    this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value = this.grossWeight.ToString();
                    this.dgvItemsList.Rows[selectedItemIndex].Cells["GrossWt"].Value = this.grossWeight.ToString();
                //}
                //else
                //{
                //    this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value = 0;
                //}                  
                
            }
            objDiscardLinenItems.Disc_NetWeight = VC.ToInt32(this.dgvItemsList.Rows[selectedItemIndex].Cells["NetWeight1"].Value);
            objDiscardLinenItems.Disc_GrossWeight = VC.ToInt32(this.dgvItemsList.Rows[selectedItemIndex].Cells["GrossWt"].Value);
            objDiscardLinenItems.DateTimeProcessed = VC.ToDateTime(DateTime.Now);
            objDiscardLinenItems.UserID = TenderCareInformationSystemForm.UserID;
            objDiscardLinenItems.isCartManuallyEntered = this.isCartManuanlyEntered;
            objDiscardLinenItems.DiscardType = VC.ToInt32(this.dgvItemsList.Rows[selectedItemIndex].Cells["PhysicalCountEntry"].Value);
            objDiscardLinenItems.HumanReadableCartID = this.humanReadableCartID;
            objDiscardLinenItems.CreatedDate = DateTime.Now;

            int insertedDiscardID = BL.DiscardLinen.InsertDiscardItems(objDiscardLinenItems);


            //Added by Umesh on 21/03/2023
            this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            objDiscardLinenItems.HumanReadableCartID = this.humanReadableCartID;

            //if (this.callingOption == 1)
            //{
            //    this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            //}
            //else
            //{
            //    this.humanReadableCartID = VC.ToInt32(objOutgoingClean[0].HumanReadableCartID);
            //}



            if (insertedDiscardID != 0)
            {
                this.GenerateDiscardTicket();
            }
        }

        /// <summary>
        /// Created By: Ravi K         Date: 16th Jan 2014
        /// Remarks: Retrieves the Discard Tickt Details and generates DiscardTicket
        /// </summary>
        private void GenerateDiscardTicket()
        {
            string discardTicketNumber = string.Empty;
            List<Entities.DiscardLinenItems> objDiscardTicketLinenItem = new List<DiscardLinenItems>();
            DataTable dtdiscardTicketData = BL.DiscardLinen.SelectRecentDiscardTicketNumber(this.customerID,
                this.divisionID, this.linenItemID);

            //Added by Umesh on 22/03/2023 for showing the discard types in pdf files

            foreach (DataRow dr in dtdiscardTicketData.Rows)
            {
                if (dr["Name"].ToString() == ".")
                {
                    if (dr["DiscardType"].ToString() == "6")
                    {
                        dr["Name"] = "Guest Property";
                    }
                    if (dr["DiscardType"].ToString() == "7")
                    {
                        dr["Name"] = "Hotel Property";
                    }
                    if (dr["DiscardType"].ToString() == "8")
                    {
                        dr["Name"] = "Trash";
                    }
                }
            }


            DataSet dsDiscardReportDataset = new DataSet();
            dsDiscardReportDataset.Tables.Add(dtdiscardTicketData);
            string discardTicket = Convert.ToString(dsDiscardReportDataset.Tables[0].Rows[0]["DiscardTicketNumber"]);
            this.OpenDiscardsReportViewer(Enums.ReportNameEnum.DiscardLinenTicket, dsDiscardReportDataset, VC.ToString(this.humanReadableCartID),           
                this.customerID, this.divisionID, this.linenItemID, discardTicket, TenderCareInformationSystemForm.UserID);

        }

        /// <summary>
        /// written By: Ravi K  Date:17th Jan 2014
        /// </summary>
        /// <param name="objRptName"></param>
        /// <param name="dsReportDataset"></param>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="discardTicket"></param>
        /// <param name="userID"></param>
        private void OpenDiscardsReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset,string humnCartId,
            Int32 customerID, Int32 divisionID, Int32 linenItemID, string discardTicket, int userID)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            //Added by Ravi K on 23rd Aug 2013 to avoid the display of Index out of Range Exception
            //when an Empty cart is being shipped.

            //Commented by Umesh on 27/03/2023
            //As per Richard's instruction we are showing discard items in BCT / CCT so don't need the DT separate for Discard
            //so i ma commenting this pdf file generation
            //if ((dsReportDataset != null) && (dsReportDataset.Tables[0].Rows.Count > 0))
            //{
            //    objReportViewerForm.ReportParameters = this.GetDiscardsReportParameters(dsReportDataset,
            //        VC.ToString(customerID), VC.ToString(divisionID), VC.ToString(linenItemID), discardTicket, userID);
            //    objReportViewerForm.CCTNumber = discardTicket;
            //    objReportViewerForm.Humancart = humnCartId;
            //    objReportViewerForm.Show();
            //    this.ticketFile = objReportViewerForm.CctFileName;
            //    objReportViewerForm.Close();
            //    this.Focus();
            //}
        }

        /// <summary>
        /// written By: Ravi K  Date:17th Jan 2014
        /// Remarsk: Passing the Parameters requried for the report to generate
        ///          Discard Tickets.
        /// </summary>
        /// <param name="dsReportDataset"></param>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="linenItemID"></param>
        /// <param name="discardTicket"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private List<ReportParameter> GetDiscardsReportParameters(DataSet dsReportDataset, string customerID,
            string divisionID, string linenItemID, string discardTicket, int userID)
        {
            this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();
            try
            {
                // Set report parameters

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CustomerID", Convert.ToString(customerID.Trim().PadRight(15))));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DivisionID", Convert.ToString(divisionID.Trim())));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "LinenItemID", Convert.ToString(linenItemID.Trim())));

                List<Entities.User> objUser =
                    BL.User.UserSelectSingleID(userID);
                string[] userN = objUser[0].Name.ToString().Split(' ');

                string userName = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;

                if (userN.Length == 1)
                {
                    userName = userN[0];
                }
                else
                {
                    userName = userN[0] + " " + userN[1].Substring(0, 1) + ".";
                }

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Username", Convert.ToString(userName)));

                if (string.IsNullOrEmpty(discardTicket))
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DiscardTicketNumber", "000001"));

                    BL.SystemSettings.SystemSettingsInsertUpdate(
                       VC.ToString(Enums.SystemSettingsEnum.CCTNumber)
                       , "000001", true);
                }
                else
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                             "DiscardTicketNumber", Convert.ToString(discardTicket)));

                }

                GenerateBarcode objBarCodeGenerator = new GenerateBarcode();
                objBarCodeGenerator.BarcodeText = discardTicket.ToString();
                //the default path will be the application startup with the folder Barcode 
                //as the default storage path for the barcode image generated.
                objBarCodeGenerator.BarcodeFilePath = Application.StartupPath + "\\Barcode\\Discards\\";
                byte[] arrPic = objBarCodeGenerator.GetBarcodeImage();
                string sImageBase64 = Convert.ToBase64String(arrPic);

                if (!string.IsNullOrEmpty(sImageBase64))
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "BarcodePath", sImageBase64));
                }

                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "DateTimeProcessed", Convert.ToString(dsReportDataset.Tables[0].Rows[0]["DateTimeProcessed"])));

                //// Return report parametes list
                //return this.objReportParameterList;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            // Return report parametes list
            return this.objReportParameterList;
        }


        #endregion Discard Tickets

        #region  Tracked Items Display Info
        /// <summary>
        /// Created by: Ravi K      Date: 13th Mar 2014
        /// Remarks: function retrieves the selected Items Tracked Item
        ///          Details and displays the in a addtional window.
        /// </summary>
        private void CallTrackedItemsDisplayForm()
        {
            if ((this.dgvItemsList != null) && (this.dgvItemsList.Rows.Count > 0))
            {
                BO.ScannedTrackedItemBO boScannedTrackedItem = new BO.ScannedTrackedItemBO();

                TrackedItemScanDetails objTrackedItemScanDetails = new TrackedItemScanDetails(boScannedTrackedItem);
                //boCommon.titleText = this.Text + "\\Tracked Item Scan Details";
                boScannedTrackedItem.customerID = this.customerID;
                boScannedTrackedItem.divisionID = this.divisionID;
                boScannedTrackedItem.linenItemID = VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].
                            Cells["ItemID"].Value);
                boScannedTrackedItem.functionalLocationID = VC.ToInt32(CustomerSelectionCallEnum.CleanShipping);
                boScannedTrackedItem.scannedTrackingReference =
                    Convert.ToString(this.dgvItemsList.Rows[this.dgvItemsList.SelectedRows[0].Index].Cells["TrackedItemRefNumber"].Value);
                boScannedTrackedItem.locationID = VC.ToInt32(Classes.Common.GetPCID());
                boScannedTrackedItem.transactionEnum = TransactionTypeEnum.CartPacker;

                objTrackedItemScanDetails.ShowDialog();
            }

        }
        #endregion Tracked Items Display Info

        #region TCIS Halt
        /// <summary>
        /// Created By: Ravi K      Date:27th May 2014
        /// Remarks: To make this functionality a common Functionality to be used 
        ///          in Soil Receiving form
        /// </summary>
        private bool HaltTCIS()
        {
            StringBuilder haltMessage = new StringBuilder();

            haltMessage.Append("You are trying to process an Item through Cart Packer,\n ");
            haltMessage.Append("with unreasonable weights..!!! \n");
            haltMessage.Append("You cannot proceed without Owner-Level access credentials.");
            haltMessage.Append("\n Call Richard immediately...");

            ActivateReportsForm objMessageForm =
                        new ActivateReportsForm(Enums.OperationEnum.Continue, 570, 258, 230, 175
                                                , 230, 175, "Continue", "Cancel", 540, 147
                                                , "TCIS has been HALTED! A major problem of Unreasonable Weights has been detected!\n\n " +
                                                haltMessage
                                                , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                                                , 85, 35, 0, 0);
            objMessageForm.TopMost = true;
            objMessageForm.ShowDialog();
            this.drResult = objMessageForm.DrResult;

            if (this.drResult == DialogResult.OK)
            {
                LoginForm frmLogin = new LoginForm();
                frmLogin.TransactionType = TransactionTypeEnum.ReasonableWeight;
                frmLogin.ShowDialog();

                if (frmLogin.ValidatedForIL)
                {
                    frmLogin.Close();
                    isTcisNotHalted = true;
                }
                else
                {
                    frmLogin.Close();
                    ActivateReportsForm objCancelMessageForm =
                new ActivateReportsForm(Enums.OperationEnum.Continue, 510, 198, 205, 125
                    , 205, 125, "", "Cancel", 480, 97
                    , "Cannot Proceed to Process this Item without Owner-Level access credentials.\n " +
                    "As the item you are trying to process is having Unreasonable Weights,\n " //+
                        //" ''" + this.txtCartID.Text +
                        //    //dgvPending.SelectedRows[0].Cells["HumanReadableCartID"] 
                        //"''" + " \n"
                    , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                    , 0, 0, 85, 35);
                    objCancelMessageForm.ShowDialog();
                    isTcisNotHalted = false;
                }

            }
            else
            {
                isTcisNotHalted = true;
            }

            return isTcisNotHalted;
        }

        #endregion TCIS Halt

        //Created by Yogesh Gugale 
        // As per prevoius changes the code was written in this fucntion, but later on as per richard inputd there was changes in the event log
        //So this fucntion kept at it is.
        private void WriteLog_CartPacker()
        {
            if (!string.IsNullOrEmpty(txtCartID.Text))
                CreateLog(browEnter);
        }

        //Created by Yogesh Gugale 8-May-2019
        //To reset the variable 
        private void ResetValues()
        {
            sdtmCartID = null;
            sdtmFormOpen = null;
            dtmGrossWtEntered = null;
            sdtmNextItemclick = null;
            dtmPhysicalCountEntered = null;
            sdtmProgNextItemClick = null;
            sdtmSelectCostCenter = null;
            sdtmSelectCustomer = null;
            btnSelectLinenType.Enabled = true;
            dActualNetWtItem = 0;
            dDifferenceInPer = 0;
            iPrevGrossWt = 0;
            preserveredGrossWt = 0;
            this.grossWeight = 0;
            bSelectCustomer = false;
            iPortableHangerWt = 0;
            this.isBagButtonClicked = false;
        }

        //Created by Yogesh Gugale 7-May-2019
        //To Get the curent user name and date time 
        private string GetCurrentDateTimeAndUser()
        {
            return DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " User: " + TenderCareInformationSystemForm.UserName + "  ";
        }

        //Created by Yogesh Gugale 25-April-2019
        //To write cart details into log file
        private void CreateLog(bool bRowEnter)
        {
            string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
            try
            {
                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\CartPacker_Data_" + TenderCareInformationSystemForm.UserName + "_" + CurrDate + ".txt";

                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }

                //  bool fopen = FileIsLocked(slogPath);
                if (dgvItemsList.Rows.Count > 0)
                {
                    if (bRowEnter || bRowDelete || (!isReasonableFlag))
                    {
                        using (TextWriter tw = new StreamWriter(slogPath, true))
                        {
                            int rowCount = this.dgvItemsList.Rows.Count - 1;
                            if (bRowEnter || bRowDelete)
                            {
                                // tw.WriteLine();
                                tw.Write(this.sdtmNextItemclick + "Item selected> " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Item"].Value));
                                tw.Write("    ACPW: " + Math.Round(Convert.ToDecimal(this.dgvItemsList.Rows[rowCount].Cells["AvgClPcWeight1"].Value), 2) + " lbs.");
                                if (Convert.ToBoolean(Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["BillMethod"].Value)) || isDiscardItem
                                    || (btnSelectLinenType.Text == sNewLinen) || (btnSelectLinenType.Text == sInventory) || (btnSelectLinenType.Text == sSoilCounts) || (btnSelectLinenType.Text == sHypoallergenic))
                                {
                                    tw.Write("    Bill by: " + "Quantity");
                                    tw.WriteLine("    Linen stage: " + btnSelectLinenType.Text.Replace("&", ""));
                                    tw.Write(this.dtmPhysicalCountEntered + "Quantity (Physical count): " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["PhysicalCount"].Value));
                                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["CalculatedWt"].Value)))
                                        tw.WriteLine("    Calc. net: " + Math.Round((this.physicalCountValue * this.avgClPcWeight), 1) + " lbs."); //tw.WriteLine("  Calc. net: 0.0 lbs.");
                                    else
                                        tw.WriteLine("    Calc. net: " + Math.Round(Convert.ToDecimal(this.dgvItemsList.Rows[rowCount].Cells["CalculatedWt"].Value), 1) + " lbs.");

                                    //IF gross wt was not selected then to to log the date time
                                    if (string.IsNullOrEmpty(dtmGrossWtEntered))
                                        tw.Write(GetCurrentDateTimeAndUser() + "Cart weighed> ");
                                    else
                                        tw.Write(this.dtmGrossWtEntered + "Cart weighed> ");

                                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value)) ||
                                       (Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value) == "0"))
                                    {
                                        if (bRowDelete)
                                        {
                                            if (this.dgvItemsList.Rows.Count != 1)
                                                tw.Write("Gross: " + iPrevGrossWt.ToString("#,##0.###") + " lbs.");
                                        }
                                        else
                                            tw.Write("Gross: " + Convert.ToInt32(lblGrossNumber.Text).ToString("#,##0.###") + " lbs.");
                                    }
                                    else
                                        //{
                                        //    if (bRowDelete)
                                        //    {
                                        //        if (this.dgvItemsList.Rows.Count != 1)
                                        //            tw.Write("Gross: " + Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value).ToString("#,##0.###") + " lbs.");
                                        //    }
                                        //    else
                                        tw.Write("Gross: " + Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value).ToString("#,##0.###") + " lbs.");
                                    //}


                                }
                                else
                                {
                                    tw.Write("    Bill by: " + "Weight");
                                    tw.WriteLine("    Linen stage: " + btnSelectLinenType.Text.Replace("&", ""));

                                    if (string.IsNullOrEmpty(dtmGrossWtEntered))
                                        tw.Write(GetCurrentDateTimeAndUser() + "Cart weighed> ");
                                    else
                                        tw.Write(this.dtmGrossWtEntered + "Cart weighed> ");


                                    if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value)) ||
                                        (Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value) == "0"))
                                    {
                                        if (bRowDelete)
                                        {
                                            if (this.dgvItemsList.Rows.Count != 1)
                                                tw.Write("Gross: " + iPrevGrossWt.ToString("#,##0.###") + " lbs.");
                                        }
                                        else
                                            tw.Write("Gross: " + Convert.ToInt32(lblGrossNumber.Text).ToString("#,##0.###") + " lbs.");
                                    }
                                    else
                                        //{
                                        //    if (bRowDelete)
                                        //    {
                                        //        if(this.dgvItemsList.Rows.Count != 1)
                                        //        tw.Write("Gross: " + Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value).ToString("#,##0.###") + " lbs.");
                                        //    }
                                        //    else
                                        tw.Write("Gross: " + Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value).ToString("#,##0.###") + " lbs.");
                                    //}


                                    // tw.Write("    Quantity (Estimated): " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Qty"].Value));
                                }
                                //Added by Yogesh for 1st Item tare wt will be shown instead of prev gross wt
                                if (this.dgvItemsList.Rows.Count == 1)
                                {
                                    if (bRowDelete)
                                        tw.Write(" Tare: " + lblTareNumber.Text + " lbs.");
                                    else
                                        tw.Write("  Tare: " + lblTareNumber.Text + " lbs.");
                                    iPrevGrossWt = Convert.ToInt32(lblGrossNumber.Text);
                                }
                                else
                                {
                                    // tw.Write("    Prev.Gross: " + this.prevNetWeight.ToString("#,##0.###") + " lbs.");
                                    //Added by Yogesh 30-May-2019 to retain the preserve gross wt if item was edited from CS
                                    if (this.Operation == OperationEnum.Edit)
                                    {
                                        if (VC.ToDecimal(this.iPrevGrossWt) == 0)
                                            this.iPrevGrossWt = Convert.ToInt32(lblGrossNumber.Text);
                                    }

                                    if (!bRowDelete || !isReasonableFlag)
                                    {
                                        // tw.Write("    Prev. Gross: " + iPrevGrossWt.ToString("#,##0.###") + " lbs.");
                                        //tw.Write("  Yogesh Prev. Gross: : " + Convert.ToString(this.dgvItemsList.Rows[rowCount - 1].Cells["GrossWt"].Value));
                                        tw.Write("  Prev. Gross: " + Convert.ToString(this.dgvItemsList.Rows[rowCount - 1].Cells["GrossWt"].Value));
                                    }
                                    iPrevGrossWt = Convert.ToInt32(lblGrossNumber.Text);
                                }

                                if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["NetWeight1"].Value).Trim()) ||
                                        (Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["NetWeight1"].Value) == "0"))
                                {
                                    if (!bRowDelete || !isReasonableFlag)
                                    {
                                        if (VC.ToDecimal(this.preserveredGrossWt) == 0)
                                            tw.Write("    Actual net: " + Convert.ToString(this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text)));
                                        else
                                            tw.Write("    Actual net: " + Convert.ToString(this.grossWeight - this.preserveredGrossWt));
                                    }
                                    else
                                        tw.Write("    Actual net: 0 lbs.");

                                }
                                else
                                    tw.Write("    Actual net: " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["NetWeight1"].Value).Trim() + " lbs.");


                                if (Convert.ToBoolean(Convert.ToInt32(this.dgvItemsList.Rows[rowCount].Cells["BillMethod"].Value)) || isDiscardItem
                                    || (btnSelectLinenType.Text == sNewLinen) || (btnSelectLinenType.Text == sInventory) || (btnSelectLinenType.Text == sSoilCounts) || (btnSelectLinenType.Text == sHypoallergenic))
                                {
                                    if (bRowDelete && !isReasonableFlag)
                                    {
                                        if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value).Trim()))
                                            tw.WriteLine("    % Diff: " + Math.Round(dDifferenceInPer) + " %");
                                        else
                                            tw.WriteLine("    % Diff: 0 %");
                                    }
                                    else
                                        if (bRowDelete)
                                        {
                                            if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value).Trim()))
                                                tw.WriteLine("    % Diff: 0 %");
                                            else
                                                //tw.WriteLine("    % Diff: " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value).Trim());
                                                tw.WriteLine("    % Diff: " + Math.Round(Convert.ToDecimal(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value.ToString().Replace("%", "0"))) + " %");
                                        }
                                        else
                                            if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value).Trim()))
                                                tw.WriteLine("    % Diff: 0 %");
                                            else
                                                tw.WriteLine("    % Diff: " + Math.Round(Convert.ToDecimal(this.dgvItemsList.Rows[rowCount].Cells["Percentage"].Value.ToString().Replace("%", "0"))) + " %");
                                }
                                else
                                {
                                    //tw.WriteLine();
                                    tw.WriteLine("    Quantity (Estimated): " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Qty"].Value));
                                    // tw.WriteLine("    % Diff: 0 %"); // + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["PercentageCalculation"].Value) + " %"
                                }

                                //tw.Write("Item : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Item"].Value));
                                //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Type"].Value)))
                                //    tw.Write("  Type :  No ");
                                //else
                                //    tw.Write("  Type : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Type"].Value));

                                //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Qty"].Value)))
                                //    tw.Write("  Est. Qty : 0 ");
                                //else
                                //    tw.Write("  Est. Qty : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Qty"].Value));


                                //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["PhysicalCount"].Value)))
                                //    tw.Write("  Physical Cnt : 0 ");
                                //else
                                //    tw.Write("  Physical Cnt : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["PhysicalCount"].Value));

                                //tw.Write("  Gross Wt : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["GrossWt"].Value));

                                //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["CalculatedWt"].Value).Trim()))
                                //    tw.Write("  Calc Net Wt : 0 ");
                                //else
                                //    tw.Write("  Calc Net Wt : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["CalculatedWt"].Value));

                                //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["NetWeight1"].Value).Trim()))
                                //{
                                //        tw.Write("  Actual Net Wt : 1 ");
                                //}
                                //else
                                //    tw.Write("  Actual Net Wt : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["NetWeight1"].Value).Trim());

                                //tw.WriteLine("  % Diff : " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["PercentageCalculation"].Value));
                            }
                            if (!isReasonableFlag)
                            {

                                tw.WriteLine(sdtmReasonabilityFail + "REASONABILITY TEST FAILED!!! " + Math.Round(dDifferenceInPer) + "% Diff. exceeds +/- " +
                                    BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false) + "% limit");
                                tw.Write("                                 Selected item: " + this.linenItemName);
                                tw.Write("    Quantity: " + this.physicalCountValue);
                                tw.Write("    ACPW: " + Math.Round(this.avgClPcWeight, 2));
                                tw.WriteLine("    Calc. Net Wt: " + dCalculatedNetWt);
                                tw.Write("                                 Curr. Gross Wt: " + this.grossWeight);
                                if (this.dgvItemsList.Rows.Count == 1)
                                    tw.Write("  Tare: " + lblTareNumber.Text + " lbs.");
                                else
                                {
                                    tw.Write("    Prev. Gross Wt: " + this.preserveredGrossWt);
                                    tw.Write("  Yogesh Prev. Gross: : " + Convert.ToString(this.dgvItemsList.Rows[rowCount - 1].Cells["GrossWt"].Value));
                                }

                                tw.Write("    Actual Net Wt: " + dActualNetWtItem);
                                tw.WriteLine("    % Diff: " + Math.Round(dDifferenceInPer) + " %");
                                tw.WriteLine(GetCurrentDateTimeAndUser() + "Item: " + this.linenItemName + " programmatically deleted");
                                isReasonableFlag = true;
                            }
                            else
                                if (bRowDelete)
                                {
                                    // tw.WriteLine();
                                    if (Convert.ToInt32(lblGrossNumber.Text) == 0)
                                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Item Deleted: " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Item"].Value));
                                    else
                                        if (bLessGrossWt)
                                            tw.WriteLine(sdtmRowDelete + "Wrong Gross Wt. above Item: " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Item"].Value) + " programmatically deleted");
                                        else
                                            tw.WriteLine(sdtmRowDelete + "Item Deleted: " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Item"].Value));
                                    iPrevGrossWt = Convert.ToInt32(lblGrossNumber.Text);
                                }
                                else if (!bNextCartClick)
                                {
                                    if (bDiscardClick)
                                        tw.WriteLine(GetCurrentDateTimeAndUser() + "[Discard Item ] button clicked> ");
                                    else
                                        tw.WriteLine(GetCurrentDateTimeAndUser() + "[Next Item ] button clicked> ");
                                }
                                else
                                    bNextCartClick = false;
                        }
                        browEnter = false;
                    }
                    // Added by Yogesh 30-may-2019 to log the customer details while adding or editing item or items from CS
                    else
                        if (this.Operation == OperationEnum.Edit && (bNextCartClick == false))
                        {
                            using (TextWriter tw = new StreamWriter(slogPath, true))
                            {
                                //Added Yogesh Gugale 21-June-2019 to log the linen type user selected
                                if (bLinenSelected)
                                    tw.WriteLine(this.sdtmLinenSelection + "Linen type selected> " + btnSelectLinenType.Text);

                                if (String.IsNullOrEmpty(sdtmSelectCustomer))
                                    this.sdtmSelectCustomer = GetCurrentDateTimeAndUser();

                                tw.WriteLine(this.sdtmSelectCustomer + "Customer selected> " + btnSelectCustomer.Text);


                                if (String.IsNullOrEmpty(sdtmSelectCostCenter))
                                    this.sdtmSelectCostCenter = GetCurrentDateTimeAndUser();
                                if (btnSelectCustomerDivision.Text == "F&&B")
                                    tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> F&B ");
                                else
                                    tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> " + btnSelectCustomerDivision.Text);


                                if (sdtmCartID == null)
                                    this.sdtmCartID = GetCurrentDateTimeAndUser();
                                tw.Write(this.sdtmCartID + "Cart identified> #" + txtCartID.Text);
                                tw.Write("    Tare: " + lblTareNumber.Text + " lbs.");
                                this.outgoingCleanNumber = this.outgoingCleanNumber.Replace(" ", ""); //Remove white spaces
                                tw.WriteLine("    Record: " + this.outgoingCleanNumber.Replace("OC", "CS"));

                                if (this.dgvItemsList.RowCount == 0)
                                    tw.WriteLine(GetCurrentDateTimeAndUser() + "[Next Item] button programatically clicked");
                                else
                                    tw.WriteLine(GetCurrentDateTimeAndUser() + "[Next Item ] button clicked>");
                            }
                        }
                }
                else
                {
                    using (TextWriter tw = new StreamWriter(slogPath, true))
                    {
                        if (bSelectCustomer)
                        {
                            //Added Yogesh Gugale 21-June-2019 to log the linen type user selected
                            if (bLinenSelected)
                                tw.WriteLine(this.sdtmLinenSelection + "Linen type selected> " + btnSelectLinenType.Text);
                            tw.Write(this.sdtmSelectCustomer + "Customer selected> " + btnSelectCustomer.Text);
                            tw.Write("    Default cost center: " + this.sDefaultCostCtr);
                            tw.WriteLine("    Default linen stage: Circulating");
                        }

                        if (bSelectCostCenter)
                        {
                            if (btnSelectCustomerDivision.Text == "F&&B")
                                tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> F&B ");
                            else
                                tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> " + btnSelectCustomerDivision.Text);
                        }

                        //if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Type"].Value)))
                        //    tw.WriteLine("Linen stage selected> Discard ");
                        //else
                        //    tw.WriteLine("Linen stage selected> " + Convert.ToString(this.dgvItemsList.Rows[rowCount].Cells["Type"].Value))
                        if (bSelectCustomer == false)
                        {
                            if (!bNoLogCustDataOnDelete)
                            {
                                //Added Yogesh Gugale 21-June-2019 to log the linen type user selected
                                if (bLinenSelected)
                                    tw.WriteLine(this.sdtmLinenSelection + "Linen type selected> " + btnSelectLinenType.Text);

                                if (String.IsNullOrEmpty(sdtmSelectCustomer))
                                    this.sdtmSelectCustomer = GetCurrentDateTimeAndUser();

                                tw.WriteLine(this.sdtmSelectCustomer + "Customer selected> " + btnSelectCustomer.Text);

                                if (String.IsNullOrEmpty(sdtmSelectCostCenter))
                                    this.sdtmSelectCostCenter = GetCurrentDateTimeAndUser();
                                if (btnSelectCustomerDivision.Text == "F&&B")
                                    tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> F&B ");
                                else
                                    tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> " + btnSelectCustomerDivision.Text);
                            }
                        }

                        // bSelectCustomer = false;
                        bSelectCostCenter = false;
                        this.sdtmSelectCustomer = null;
                        this.sdtmSelectCostCenter = null;

                        bLinenSelected = false;
                        if (!bNoLogCustDataOnDelete)
                        {
                            if (sdtmCartID == null)
                                this.sdtmCartID = GetCurrentDateTimeAndUser();
                            tw.Write(this.sdtmCartID + "Cart identified> #" + txtCartID.Text);
                            tw.Write("  Tare: " + lblTareNumber.Text + " lbs.");
                            this.outgoingCleanNumber = this.outgoingCleanNumber.Replace(" ", ""); //Remove white spaces
                            tw.WriteLine("  Record: " + this.outgoingCleanNumber.Replace("OC", "CS"));
                        }
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "[Next Item] button programatically clicked");
                        this.sdtmCartID = null;
                    }
                }
            }
            catch (Exception ex)
            {
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                if (!File.Exists(ssPath))
                {
                    File.Create(ssPath).Dispose();
                }
                using (TextWriter tw1 = new StreamWriter(ssPath, true))
                {
                    tw1.WriteLine(DateTime.Now.ToString());
                    tw1.WriteLine("Message : " + ex.Message);
                    tw1.WriteLine("Inner Exception : " + ex.InnerException);
                    tw1.WriteLine("Stack Exception : " + ex.StackTrace);
                    tw1.WriteLine("Sources: " + ex.Source);
                    Classes.Common.DisplayError(ex);
                }
            }
        }


        private bool IsCartIdRetired(string cartId)
        {
            bool IsValid = false;

            CartStatusEnum castStatusEnum = BL.Cart.GetCartStatusFromMappingWithCartID(Convert.ToInt32(cartId));

            if (castStatusEnum == CartStatusEnum.RETIRED)
            {
                IsValid = true;
            }

            return IsValid;

        }

        private bool IsCartIdSold(string cartId)
        {
            bool IsValid = false;

            CartStatusEnum castStatusEnum = BL.Cart.GetCartStatusFromMappingWithCartID(Convert.ToInt32(cartId));

            if (castStatusEnum == CartStatusEnum.SOLD)
            {
                IsValid = true;
            }

            return IsValid;

        }

        private bool CartIdValid(string cartId)               
        {
            bool IsValid = false;

            //if (this.isCartManuanlyEntered)
            //{
            //    if (cartId != "")
            //    {
            //        IsValid = true;
                   
            //    }
            //}
            //else
            //{
                Regex scanCode = new Regex(@"^[0-9]{4}$");

                if (scanCode.IsMatch(cartId))
                    IsValid = true;
                //return IsValid;
            //}

            return IsValid;            
        }


        private bool IsValidBarcode(string barcode)
        {
            bool IsValid = false;

            if (barcode.Length == 5)
            {
                Regex scanBarcodeCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                if (scanBarcodeCode.IsMatch(barcode))
                    IsValid = true;
                return IsValid;
            }
            else if (barcode.Length == 12)
            {
                Regex scanCode = new Regex(@"^[0-9]{12}$");

                if (scanCode.IsMatch(barcode))
                {
                    string splitLinen = barcode.Substring(0, 2);

                    if (splitLinen == "12")
                    {
                        IsValid = true;
                    }
                }
                else
                    IsValid = false;
                return IsValid;
            }
            else
            {
                return IsValid;
            }
        }

        private void PerformInsert(bool netWtFlag)
        {
            try
            {
                tempNetWeight = 0;

                this.SetValues(netWtFlag);

                // Entry in Outgoing Clean
                if (this.objOutgoingClean.OutgoingCleanNumber.Contains("OC-"))
                {
                    this.objOutgoingClean.OutgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber.Replace("OC-", "OC - ");
                    string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                    if (!File.Exists(ssPath))
                    {
                        File.Create(ssPath).Dispose();
                    }
                    using (TextWriter tw1 = new StreamWriter(ssPath, true))
                    {
                        tw1.WriteLine(DateTime.Now.ToString());
                        tw1.WriteLine("Perform Insert In Block");
                        tw1.WriteLine(this.objOutgoingClean.OutgoingCleanNumber);
                        tw1.WriteLine(this.objOutgoingClean.CustomerID);
                        tw1.WriteLine(this.objOutgoingClean.UserID);
                        tw1.WriteLine(this.objOutgoingClean.CCTNumber);
                    }
                }


                Decimal? nullableWeight = this.objOutgoingClean.NetWeight;
                Decimal TotalNetWeightFromHeader = nullableWeight ?? 0;
                Decimal TotalNetWeightFromDetailGrid = 0;

                foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                {
                    TotalNetWeightFromDetailGrid = TotalNetWeightFromDetailGrid + VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                }

                if (TotalNetWeightFromHeader != TotalNetWeightFromDetailGrid)
                {
                    MessageBox.Show("Total net weight is not matching");
                }
                else
                {


                    BL.OutgoingClean objBLOutgoingClean = new BL.OutgoingClean();
                    this.outgoingCleanID = objBLOutgoingClean.OutgoingCleanInsert(
                        this.objOutgoingClean, this.customerID, this.divisionID);

                    this.objOutgoingCleanLinenItem = new Entities.OutgoingCleanLinenItem();
                    this.objOutgoingCleanLinenItem.MachineReadableCartID = string.Empty;
                    this.objOutgoingCleanLinenItem.OutgoingCleanNumber = this.outgoingCleanNumber;

                    int subItemID = 1;

                    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                    {
                        if (dgvRow.Cells["ItemID"].Value != null)
                        {
                            if ((!string.IsNullOrEmpty(this.txtCartID.Text))
                                && (this.txtCartID.Text != "0"))
                            {
                                this.objOutgoingCleanLinenItem.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());

                                if (!string.IsNullOrEmpty(dgvRow.Cells["ItemID"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.LinenItemID =
                                        VC.ToInt32(dgvRow.Cells["ItemID"].Value);
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.LinenItemID = 0;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["Qty"].Value.ToString()))
                                {
                                    //added "Replace" to replace ,(comma) by Ravi K on 26th Sep 2013 to avoid the input string error 
                                    //due to the presence of comma for thousands separator in qty, while saving 
                                    //to the database.

                                    // Add physical count as qty for new linen and inverntory items 
                                    //Added by Yogesh Gugale 17-June-2019 : added the condition linenTypeID = or 5
                                    if (this.linenTypeID == 2 || this.linenTypeID == 3 || this.linenTypeID == 4 || this.linenTypeID == 4)
                                    {
                                        this.objOutgoingCleanLinenItem.Quanity = VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));
                                    }
                                    else
                                    {
                                        this.objOutgoingCleanLinenItem.Quanity = VC.ToInt32(VC.ToString(dgvRow.Cells["Qty"].Value)
                                            .Replace(",", ""));
                                    }
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.Quanity = 0;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.NetWeight =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                                }
                                else
                                {
                                    //Written By Ravi K on 10th Oct 2013 to display the Net weight as 1
                                    //when the items are aggregrate weight is calculated.
                                    if (!(VC.ToInt32(dgvRow.Cells["IsSingleItem"].Value) == 1))
                                    {
                                        this.objOutgoingCleanLinenItem.NetWeight = 1;
                                    }
                                    else
                                    {
                                        this.objOutgoingCleanLinenItem.NetWeight = 0;
                                        Classes.Common.ConfirmMessageOK("Net Weight is 0(Zero) for Item:"
                                        + VC.ToString(dgvRow.Cells["Item"].Value) + "Please Re-Weigh the Item");
                                    }
                                    //Added by Ravi K on 24th Sep 2013 as there was a chance for the netweights of the 
                                    //OutgoingClean Items was appearing to be zero.
                                    //Commented by Ravi K on 16th Apr 2014.
                                    //this.InsertEventlog("Netweight is Considered as Zero for CartID:" + this.txtCartID.Text.Trim()
                                    //    + "Quantity: " + this.objOutgoingCleanLinenItem.Quanity + "NetWeight1 Column Value:"
                                    //    + VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value));

                                }

                                this.objOutgoingCleanLinenItem.SubtotalID = subItemID;
                                this.objOutgoingCleanLinenItem.SubtotalAmount =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);

                                if (VC.ToInt32(dgvRow.Cells["IsSingleItem"].Value) == 1)
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = true;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = false;
                                }

                                this.objOutgoingCleanLinenItem.DatetimeProcessed = DateTime.Now;
                                this.objOutgoingCleanLinenItem.Date = DateTime.Now.Date;
                                this.objOutgoingCleanLinenItem.Hrs = DateTime.Now.Hour;
                                this.objOutgoingCleanLinenItem.Mins = DateTime.Now.Minute;
                                this.objOutgoingCleanLinenItem.AmPm = " ";

                                if (VC.ToInt32(dgvRow.Cells["IsTinyWt"].Value) == 0)
                                {
                                    this.objOutgoingCleanLinenItem.IsTinyWt = false;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsTinyWt = true;
                                }
                                //written by Ravi K on 19th Dec 2013 to Insert teh Physical Count Value to the Database
                                this.objOutgoingCleanLinenItem.PhysicalCount =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));

                                //Added by Ravi K on 2nd Jan 2014 to Insert the Physical Entry Mode to identify if the 
                                //Physical Count is entered thru the Cart Packer Form or the Abused\WearOut Buttons in 
                                //Item Selection Form.
                                this.objOutgoingCleanLinenItem.PhysicalCountEntryMode =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCountEntry"].Value));
                                // Entry in Outgoing Clean Item  and Event log
                                BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                                this.outgoingCleanLinenItemID =
                                    objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                    (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);

                                BL.OutgoingClean.UpdateDiscardDescriptionInOutgoingCleanLinenItems(this.outgoingCleanLinenItemID, VC.ToString(dgvRow.Cells["DiscardDescription"].Value));
                            }
                            else
                            {
                                this.objOutgoingCleanLinenItem.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                                int index = dgvRow.Index;
                                this.objOutgoingCleanLinenItem.LinenItemID = 0;
                                this.objOutgoingCleanLinenItem.Quanity = 0;
                                this.objOutgoingCleanLinenItem.NetWeight = 0;
                                this.objOutgoingCleanLinenItem.SubtotalID = subItemID;

                                if (this.dgvItemsList.Rows.Count == 1)
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = true;
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.IsSingleItem = false;
                                }

                                if (!string.IsNullOrEmpty(dgvRow.Cells["NetWeight1"].Value.ToString()))
                                {
                                    this.objOutgoingCleanLinenItem.SubtotalAmount =
                                        VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                                    this.objOutgoingCleanLinenItem.NetWeight =
                                        VC.ToInt32(dgvRow.Cells["NetWeight1"].Value);// -tempNetWeight;
                                    this.tempNetWeight = this.tempNetWeight +
                                        VC.ToInt32(this.objOutgoingCleanLinenItem.NetWeight - tempNetWeight);
                                }
                                else
                                {
                                    this.objOutgoingCleanLinenItem.SubtotalAmount = 0;
                                }

                                this.objOutgoingCleanLinenItem.DatetimeProcessed = DateTime.Now;
                                this.objOutgoingCleanLinenItem.Date = DateTime.Now.Date;
                                this.objOutgoingCleanLinenItem.Hrs = DateTime.Now.Hour;
                                this.objOutgoingCleanLinenItem.Mins = DateTime.Now.Minute;

                                //below code commented by Ravi K on 21st Aug 2013 
                                //to avoid the AM/PM as he time Formats are changed to 
                                //Military Format.
                                //if (DateTime.Now.Hour > 12)
                                //{
                                this.objOutgoingCleanLinenItem.AmPm = " ";
                                //}
                                //else
                                //{
                                //    this.objOutgoingCleanLinenItem.AmPm = "AM";
                                //}

                                //written by Ravi K on 19th Dec 2013 to Insert teh Physical Count Value to the Database
                                this.objOutgoingCleanLinenItem.PhysicalCount = VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCount"].Value));

                                //Added by Ravi K on 2nd Jan 2014 to Insert the Physical Entry Mode to identify if the 
                                //Physical Count is entered thru the Cart Packer Form or the Abused\WearOut Buttons in 
                                //Item Selection Form.
                                this.objOutgoingCleanLinenItem.PhysicalCountEntryMode =
                                    VC.ToInt32(VC.ToString(dgvRow.Cells["PhysicalCountEntry"].Value));

                                // Entry in Outgoing Clean Item  and Event log
                                BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                                this.outgoingCleanLinenItemID =
                                    objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                    (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);

                                BL.OutgoingClean.UpdateDiscardDescriptionInOutgoingCleanLinenItems(this.outgoingCleanLinenItemID, VC.ToString(dgvRow.Cells["DiscardDescription"].Value));

                                subItemID++;
                            }
                        }
                    }

                    //this.btnPrintTicket_Click(sender, e);
                    this.OnPrintTicketClick(1);
                    //this.PrintCCT();

                    // Next outgoing clean cart setting
                    this.NextCartSettings();
                }
            }
            catch (Exception ex)
            {
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                if (!File.Exists(ssPath))
                {
                    File.Create(ssPath).Dispose();
                }
                using (TextWriter tw1 = new StreamWriter(ssPath, true))
                {
                    tw1.WriteLine(DateTime.Now.ToString());
                    tw1.WriteLine("Perform Insert ");
                    tw1.WriteLine("Message Next Cart : " + ex.Message);
                    tw1.WriteLine("Inner Exception Next cart : " + ex.InnerException);
                    tw1.WriteLine("Sources Next cart: " + ex.Source);
                    tw1.WriteLine("Stack Trace: " + ex.StackTrace);
                }
            }
        }


        private void GetPlantNameFromTextFile()
        {
            //commenetd and added below by Umesh to change the file name
            //if (System.IO.File.Exists("C:\\tcis\\PCName.txt"))
            //{
            //    PlantName = File.ReadLines("C:\\tcis\\PCName.txt").ElementAtOrDefault(1);
            //}
            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {
                PlantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
            }

            if (PlantName == "")
            {
                Classes.Common.ShowMessage("Please Check the ThisPc.txt file");
            }
            else
            {
                _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);
            }




            //lblPlantName.Text = PlantName;
            btnPlantSelection.Text = PlantName;
        }


        #endregion General Functions

        #region Events

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        void bwReadRFID_CartID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread_CartID();
                this.PerformAfterGettingRFIDCode_CartID(sender, e, true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Generated new event to start reading RFID 
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : Ravi K        Date: 08th aug 2013
        /// Remarks: Added if condition to Check the RFId Port Configured
        ///          and the if the RFID Port is not null.
        /// </summary>
        void bwReadRFID_CartID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Added by Ravi K on 08th Aug 2013 tto stop the background Worker process when port is not configured.
                if (isPortConfigured)
                {
                    rfidPort_CartID = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    if (!string.IsNullOrEmpty(rfidPort_CartID))
                    {
                        do
                        {
                            if (this.isCartManuanlyEntered)
                            {
                                if (!isWeightManualyEntered)
                                {
                                    if (!readingWeight_CartID)
                                    {
                                        this.CancelRFIDThread_CartID();
                                        this.grossWeight = this.GetScaleWeight();
                                    }
                                }

                                //if (this.grossWeight == 0)
                                //{
                                //    this.rfidData_CartID = this.ReadRFID();
                                //}
                                //Written by Ravi K on 29th Aug 2013 to cancel RFID Thread
                                //as per the reflection of Comm. Failure when CP is Opened 
                                //through CS - New.
                                if (this.grossWeight == 0)
                                {
                                    this.rfidData_CartID = this.ReadRFID_CartID();
                                }
                                //else
                                //{
                                //    this.CancelRFIDThread();
                                //    return;
                                //}
                            }
                            else
                            {
                                this.rfidData_CartID = this.ReadRFID_CartID();
                            }

                        } while
                            ((this.isOpened_CartID)
                            && (this.isCartManuanlyEntered)
                            && (string.IsNullOrEmpty(this.rfidData_CartID))
                            && (!this.readingRFID_CartID)
                            && (this.btnPause.Text == "II &Pause"));
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private bool IsMaintenanceHold()
        {
            bool isMaintenanceHold = false;

            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));
            isMaintenanceHold = objCart[0].IsMaintenanceHold;

            return isMaintenanceHold;
        }

        #region Form Events
        private void OutgoingCleanNewForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.Close();
                        break;

                    default:
                        break;
                }

                this.InsertEventlog("OutgoingCleanNewForm_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OutgoingCleanNewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.dgvItemsList.Rows.Count > 0)
                {
                    if (!this.SaveDataBeforeClosingForm())
                    {
                        e.Cancel = true;
                    }
                }

                this.CancelRFIDThread_CartID();
                this.CancelScaleWtThread();

                // Start Code - 11-April-2012
                this.isOpened_CartID= false;
                // End Code - 11-April-2012 

                this.InsertEventlog("OutgoingCleanNewForm_FormClosing");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OutgoingCleanNewForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.isOpened_CartID= true;

                
                this.OnFormLoad();

                //Added by Umesh on 20/03/2023
                this.enableImportantControls(); 


                //Added by Yogesh 3-June-2019 to set the enable or disable of check box
                //disable by umesh on 27/12/2023
                //this.chkPortableHangerBar.Enabled = false;
                //this.dtmFormOpen = GetCurrentDateTimeAndUser();
                //Addded by Yogesh 25-May-2019 As per Richard Input when CP open log the message into log file.
                string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs");
                }
                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\CartPacker_Data_" + TenderCareInformationSystemForm.UserName + "_" + CurrDate + ".txt";
                sLogFilePath = Log.CheckedAndCreateLogFile();
                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine();

                    //Added by Yogesh Gugale 17-June-2019 when user want to process the cart from clean shipping at tht , time we want to get
                    // Max weight par cart
                    if (this.customerID != 0)
                        this.dCustomerCartMaxWt = GetMaxWeightPerCart(this.customerID);
                    // Added by Yogesh 29-May-2019 to edit the item from CS ie.e clean shipping
                    if (this.Operation == OperationEnum.Edit)
                    {
                        browEnter = false;
                        btnNextItem.Enabled = true;
                        btnDiscards.Enabled = true;
                        //Added yogesh 3-June-2019 while editing the item or itmes set the hangerbar enabled
                        this.chkPortableHangerBar.Enabled = true;
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Cart Packer program opened for Item Edited (CS) +++++++++++++++++++++++++++++++++++++");
                    }
                    else
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Cart Packer program opened +++++++++++++++++++++++++++++++++++++++++++++++++++++");
                }
                //Added by Umesh for disabling the tracked items button
                btnTrackedItems.BackColor = Color.LightGray;

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events

        #region Grid Events
        private void dgvPendingManifest_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if ((e.RowIndex != -1) && (e.ColumnIndex != -1))
                {
                    this.CallOutgoingCleanDisplayForm();
                }

                this.InsertEventlog("dgvPendingManifest_CellDoubleClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvPendingManifest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        int index = this.dgvPendingManifest.SelectedRows[0].Index;

                        this.OnPendingManifestCellClick(index);
                    }
                }

                this.InsertEventlog("dgvPendingManifest_CellClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvItemsList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.OnDataGridViewCellContentClick(e.ColumnIndex);

                this.InsertEventlog("dgvItemsList_CellContentClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvItemsList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvItemsList.Rows.Count > 0)
                {
                    if (this.dgvItemsList.SelectedRows.Count > 0)
                    {
                        if (this.dgvItemsList.Rows.Count - 1 != this.dgvItemsList.SelectedRows[0].Index)
                        {
                            this.btnManualWtEntry.Enabled = false;
                            this.btnScale.Enabled = false;
                        }
                        else if (this.dgvItemsList.Rows.Count - 1 == this.dgvItemsList.SelectedRows[0].Index)
                        {
                            this.btnManualWtEntry.Enabled = true;
                            this.btnScale.Enabled = true;

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.ConfirmMessageOK("db View Error" + ex.Message);
            }
        }
        #endregion Grid Events

        #region Button Events

        /// <summary>
        /// Modified By : Ravi K        Date: 17th July 2013
        /// Remarks: Added an if condition to Capture the Customer Details
        ///          and display in the CS - New screen the Customer name and 
        ///          customer Division selected in the Cart Packer screen and 
        ///          when the user closes Cart packer and opts to 
        ///          reopens the screen the CS - New screen from Cart Packer
        /// Modified By : Ravi K        Date: 26th July 2013
        /// Remarks: Changed the Name from Outgoing Clean to Clean shipping - New to reflect the 
        ///          Title back to Clean Shipping in the Clean shipping  - New screen
        /// Modified By : Ravi K        Date: 05th Sep 2013
        /// Remarks: Changed the implementation to avoid display of Multiple Instances  
        ///          of NewOCForm.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnCancel.Enabled = true;
                if (dgvItemsList.Rows.Count > 0)
                {
                    this.btnCancel.Enabled = false;
                }

                if (this.SaveDataBeforeClosingForm())
                {
                    //Written by Ravi K on 17th July 2013
                    //To capture the details like title, customerID etc.
                    //while invoking the CS-New after closing CartPacker Window
                    if (this.Text.Contains("Clean Shipping"))
                    {
                        this.Close();
                        //Added by Ravi K on 31st Aug 2013 as there was chance for the RFID to 
                        //Keep trying to read the RFID. So, to avoid future references to RFID Comm.
                        // when once the form is closed, this was implemented.
                        this.CancelRFIDThread_CartID();
                        NewOCForm objNewOCForm = new NewOCForm(this.Text.Replace("\\Clean Shipping\\Cart Packer[Create]", ""));
                        objNewOCForm.CustomerID = this.CustomerID;
                        objNewOCForm.CustomerName = this.CustomerName;
                        objNewOCForm.ScreenOpenedFrom = this.Text;
                        objNewOCForm.IsOpenedFromCP = true;
                    }
                    else
                    {
                        this.Close();
                    }
                }
                this.isReadytoAssignBarcode = false;
                this.isBarcodeExisted = false;
                this.InsertEventlog("btnClose_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnScale_Click(object sender, EventArgs e)
        {
            try
            {
                //written by Ravi K on 08th Aug 2013 to stop the RFID Thread which was assumed to be 
                //stopping the communication with the Comm Port.                
                this.CancelRFIDThread_CartID();
                this.OnScaleClick(false, sender, e);

                this.InsertEventlog("btnScale_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCustomerDivision_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerDivisionClick();

                //BackgroundWorker 
                if ((string.IsNullOrEmpty(this.rfidData_CartID))
                    && (!this.txtCartID.Text.Trim().Contains("-")))
                {
                    this.RunRFIDThread_forCartId();
                    //Added by Ravi K on 23rd Sep 2013
                    //this.RunBarcodeThread();
                }
                //Added by Yoges 7-May-2019 to get date and time for cost division selection
                bSelectCostCenter = true;
                this.sdtmSelectCostCenter = GetCurrentDateTimeAndUser();
                this.InsertEventlog("btnSelectCustomerDivision_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K         Date:10th Mar 2014
        /// Remarks: Added finally block to notify the status of
        ///          transaction enum to the execution point that 
        ///          the tracked items is no longer valid once the 
        ///          Item is added to the Grid in CP.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnNextItem_Click(object sender, EventArgs e)
        
        {

            this.txtHangerBarcode.Enabled = false;
            this.discardItemDescription = "";
            try
            {

                //Added by Umesh for understanding the logic
                //portable hangerbar flag set to true
                chkPortableHangerBar.Enabled = true;

                //Added by Yogesh Gugale 3-June-2019 To not allow to add the next item without entering  the gross weight
                //  this.chkPortableHangerBar.Enabled = false; //Added by Yoges Gugale 11-June-2019 to not add hanger wt in between adding the item wt
                if (dgvItemsList.Rows.Count == 1)
                {
                    if (dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Cells["GrossWt"].Value == null)
                    {
                        btnNextItem.Enabled = false;
                        btnDiscards.Enabled = false;
                        Classes.Common.ShowMessage("Please enter the gross weight for an item " + this.linenItemName);
                    }
                    else
                    {
                        //Added by Yogesh 29-May-2019 to get the datetime of a user.
                        if (this.Operation == OperationEnum.Edit)
                            this.sdtmNextItemclick = GetCurrentDateTimeAndUser();
                        WriteLog_CartPacker();
                        // End Yogesh
                        this.isDiscardItem = false;
                        this.OnNextItemClick();

                        this.InsertEventlog("btnNextItem_Click");
                    }
                }
                else
                {
                    if (this.Operation == OperationEnum.Edit)
                        this.sdtmNextItemclick = GetCurrentDateTimeAndUser();
                    WriteLog_CartPacker();
                    // End Yogesh
                    this.isDiscardItem = false;

                    this.OnNextItemClick();

                    this.InsertEventlog("btnNextItem_Click");
                }

                //Added by Yoges Gugale 11-June-2019 If no item was added hanger bar should be enable
                //  if (dgvItemsList.Rows.Count == 0)
                //  this.chkPortableHangerBar.Enabled = true;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                if (this.dtTrackedLinenItemDetail != null)
                {
                    this.dtTrackedLinenItemDetail.Dispose();
                }
                this.transactionEnum = 0;
                this.trackedLinenItemID = null;
            }
        }

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            try
            {
                //get the total Netweight from grid and header label
                //if there any difference then show warning message to user

                      Decimal? nullableWeight = Convert.ToDecimal(this.lblNetNumber.Text);
                      Decimal TotalNetWeightFromHeader = nullableWeight ?? 0;
                      Decimal TotalNetWeightFromDetailGrid = 0;

                foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                {
                    TotalNetWeightFromDetailGrid = TotalNetWeightFromDetailGrid + VC.ToDecimal(dgvRow.Cells["NetWeight1"].Value);
                }


                if ((dgvItemsList.RowCount > 0) && (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[dgvItemsList.RowCount - 1].Cells["GrossWt"].Value)) ||
          (Convert.ToString(this.dgvItemsList.Rows[dgvItemsList.RowCount - 1].Cells["GrossWt"].Value) == "0")) && Convert.ToString(this.dgvItemsList.Rows[dgvItemsList.RowCount - 1].Cells["IsTinyWt"].Value) == "0")
                {
                        MessageBox.Show("Please enter the gross wt", "Tender Care System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        btnNextCart.Enabled = false;                    
                }

                else if (TotalNetWeightFromHeader != TotalNetWeightFromDetailGrid)
                {
                    MessageBox.Show("Total net weight is not matching", "Tender Care System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnNextCart.Enabled = false;
                }
                
                else
                {
                    if (dgvItemsList.CurrentRow == null)
                    {
                        MessageBox.Show("Please select the Item", "Tender Care System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        btnNextCart.Enabled = false;
                    }
                    // else
                    //  {
                    //Added By Yogesh to know if the user clicks on Next cart
                    bNextCartClick = true;

                    //Added by Yogesh to log the last item details into log file
                    WriteLog_CartPacker();

                    //Added by Yogesh to log the cart gross, net and ID on Next cart click event 
                    using (TextWriter tw = new StreamWriter(slogPath, true))
                    {
                        // tw.Write("Yogesh Test :    TestCart Gross: " + Convert.ToInt32(lblGrossNumber.Text).ToString("#,##0.###") + " lbs."); //lblGrossNumber.Text
                        // tw.WriteLine("    TestCart Net: " + Convert.ToInt32(lblNetNumber.Text).ToString("#,##0.###") + " lbs.");  //lblNetNumber.Text
                        tw.Write(GetCurrentDateTimeAndUser() + "[Next Cart] button clicked> ");
                        tw.Write("Cart ID#" + txtCartID.Text);
                        // tw.Write("    Cart Gross: " + Convert.ToInt32(this.grossWeight).ToString("#,##0.###") + " lbs."); //lblGrossNumber.Text
                        //  tw.Write("    Cart Net: " + Convert.ToInt32(this.grossWeight - Convert.ToInt32(lblTareNumber.Text)).ToString("#,##0.###") + " lbs.");  //lblNetNumber.Text
                        tw.Write("    Cart Gross: " + Convert.ToInt32(lblGrossNumber.Text).ToString("#,##0.###") + " lbs."); //lblGrossNumber.Text
                        tw.Write("    Cart Net: " + Convert.ToInt32(lblNetNumber.Text).ToString("#,##0.###") + " lbs.");  //lblNetNumber.Text

                        int iCartid = Convert.ToInt32(txtCartID.Text);
                        string CCTprint = string.Empty;
                        bool islogCartManual = true;
                        if (this.ValidateForm())
                        {
                            islogCartManual = isCartManuanlyEntered;
                            this.PerformNextCartClick(sender, e);
                            this.editCartContents = false;
                            Cursor.Position = new Point(440, 665);
                            this.isWeightEntered = false;
                            this.isReadytoAssignBarcode = false;
                        }

                        //Added by Yogesh to log the CCT number into the log file
                        if (iCartid < 0)
                        {
                            tw.WriteLine("    BCT Printed: " + this.cctNumber);
                            CCTprint = "    BCT Printed: " + this.cctNumber;
                        }
                        else
                        {
                            tw.WriteLine("    CCT Printed: " + this.cctNumber);
                            CCTprint = "    CCT Printed: " + this.cctNumber;
                        }

                        //Added by sandesh to log for the entering cart ID by keyboard 25 dec 2020
                        string cartID = string.Empty;

                        // When linen is being shipped in a plastic bag (cart ID# -1, -2, -3, etc.) "kbd" should not be written to the cart location log. 
                        //Added by Dipali in if (iCartid >0 )
                        if (islogCartManual && iCartid > 0)
                            cartID = "Cart ID kbd#" + iCartid;
                        else
                            cartID = "Cart ID#" + iCartid;
                        tw.WriteLine();
                        tw.WriteLine(GetCurrentDateTimeAndUser() + this.btnSelectCustomer.Text + "  " + cartID + CCTprint + "   From <Plant> To " + this.btnSelectCustomer.Text);
                        tw.WriteLine();
                        string sCustDiv = "";
                        if (btnSelectCustomerDivision.Text == "F&&B")
                            sCustDiv = "F&B";
                        else
                            sCustDiv = btnSelectCustomerDivision.Text;
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Cart Packer program continued~~~~~~Customer: " + btnSelectCustomer.Text + "~~~~~~Cost Center: "
                            + sCustDiv + "~~~~~~Linen Stage: " + btnSelectLinenType.Text.Replace("&", "") + "~~~~~~");

                        //Classes.Log.WriteLog(sLogFilePath, iCartid + CCTprint, "<Plant>", this.btnSelectCustomer.Text, string.Empty);
                        string cartLocations = GetCurrentDateTimeAndUser() + this.btnSelectCustomer.Text + "  Cart ID#" + iCartid + CCTprint + "  From <Plant> To Pending Manifest for " + this.btnSelectCustomer.Text;
                        using (TextWriter twnew = new StreamWriter(sLogFilePath, true))
                        {
                            twnew.WriteLine(cartLocations);
                        }
                    }



                    this.dgvItemsList.Rows.Clear();
                    //Addded by Yogesh to reset the values
                    ResetValues();
                    //Added by yogesh to get the fresh date time for new cart
                    sdtmFormOpen = GetCurrentDateTimeAndUser();
                    this.txtBarcodeValue.Select();
                    bNoLogCustDataOnDelete = false;
                    this.InsertEventlog("btnNextCart_Click");

                }
                // }
            }
            catch (Exception ex)
            {
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                if (!File.Exists(ssPath))
                {
                    File.Create(ssPath).Dispose();
                }
                using (TextWriter tw1 = new StreamWriter(ssPath, true))
                {
                    tw1.WriteLine(DateTime.Now.ToString());
                    tw1.WriteLine("Message Next Cart : " + ex.Message);
                    tw1.WriteLine("Inner Exception Next cart : " + ex.InnerException);
                    tw1.WriteLine("Sources Next cart: " + ex.Source);
                    tw1.WriteLine("Stack Trace: " + ex.StackTrace);
                    Classes.Common.DisplayError(ex);
                }
            }
            finally
            {
                //Finally block Added by Ravi K on 19th Aug 2013 to enable the 
                //customer and division buttons after clicking on the Next Cart Button'
                // in the case of editing the cart. and the below buttons are disabled
                //under the Edit Cartcontents button click event to restrict the user from 
                //altering the customer and division.
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.txtCartID.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                //Added yogesh 23-May-2019 on cancelled the cart it should log into the log file
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Cart #" + this.txtCartID.Text + " cancelled");
                }

                this.OnCancelClick();

                this.InsertEventlog("btnCancel_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCartID_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.chkFinalCart.Checked)
                {
                    this.OnCartIDClick();

                    this.InsertEventlog("btnSelectCartID_Click");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                bSelectCustomer = true;
                this.sdtmSelectCustomer = GetCurrentDateTimeAndUser();
                this.OnSelectCustomerClick();
                this.RunRFIDThread_forCartId();
                //Added by Yoges 7-May-2019 to get default cost division and customer selection date and time
                this.sDefaultCostCtr = btnSelectCustomerDivision.Text;

                //Added by Ravi K on 23rd Sep 2013
                //this.RunBarcodeThread();
                this.InsertEventlog("btnSelectCustomer_Click");
                this.sdtmSelectCostCenter = GetCurrentDateTimeAndUser();

                //Added by Yogesh to get max of wt of cart for that customer
                if (customerID != 0)
                    this.dCustomerCartMaxWt = GetMaxWeightPerCart(this.customerID);

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //Added by Yogesh 30-May-2019 to get max of wt of cart for that customer
        private decimal GetMaxWeightPerCart(int custid)
        {
            try
            {
                List<Entities.Customer> objCustomer = new List<Entities.Customer>();
                objCustomer = TenderCareSystem.BL.Customer.CustomerListSelect(CustomerStatus);


                Entities.Customer Customer = objCustomer.Find(
                            delegate(Entities.Customer c)
                            {
                                return c.ID == custid;
                            }
                            );
                return Customer.MaxWeightPerCartInPounds;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            return 0;
        }

        private void btnCreateDM_Click(object sender, EventArgs e)
        {
            try
            {
                this.dmIsClicked = true;

                this.CancelRFIDThread_CartID();

                this.CancelScaleWtThread();

                this.CallManifestForm();

                this.InsertEventlog("btnCreateDM_Click");

                this.dmIsClicked = false;

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                    {
                        try
                        {
                            p.Kill();
                        }
                        catch (Win32Exception winException)
                        {
                            // process was terminating or can't be terminated - deal with it
                            Classes.Common.DisplayError(winException);
                        }
                        catch (InvalidOperationException invalidException)
                        {
                            Classes.Common.DisplayError(invalidException);
                            // process has already exited - might be able to let this one go
                        }
                    }

                    Application.Restart();
                }
                else
                {
                    this.RunRFIDThread_forCartId();
                    //Added by Ravi K on 23rd Sep 2013
                    //this.RunBarcodeThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCartID_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnSelectCartID.Enabled)
                {
                    this.btnSelectCartID.BackColor = Color.Magenta;
                }
                else
                {
                    this.btnSelectCartID.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnScale_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnScale.Enabled)
                {
                    this.btnScale.BackColor = Color.Aqua;
                }
                else
                {
                    this.btnScale.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnNextItem_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnNextItem.Enabled)
                {
                    this.btnNextItem.BackColor = Color.Yellow;
                    this.enableDisableButtonsBasedOnContainer(!this.isBagButtonClicked);
                }
                else
                {
                    this.btnNextItem.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnNextCart_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnNextCart.Enabled)
                {
                    this.btnNextCart.BackColor = Color.Lime;
                }
                else
                {
                    this.btnNextCart.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnClose.Enabled)
                {
                    this.btnClose.BackColor = Color.Red;
                }
                else
                {
                    this.btnClose.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnCancel.Enabled)
                {
                    this.btnCancel.BackColor = Color.DarkOrange;
                }
                else
                {
                    this.btnCancel.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCreateDM_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnCreateDM.Enabled)
                {
                    this.btnCreateDM.BackColor = Color.SkyBlue;
                }
                else
                {
                    this.btnCreateDM.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.CallCreateCartForm(Enums.OperationEnum.Edit);
                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                    //of carts when the user is not permitted to create the cart.
                    if (isCartCreatingUserValid)
                    {
                        this.GetCartDetails();
                    }
                }
                else
                {
                    MessageBox.Show("Please enter cart ID#");
                    this.txtCartID.Focus();
                }

                this.InsertEventlog("btnEditCart_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnManualWtEntry_Click(object sender, EventArgs e)
        {
            try
            {

                //Added by Umesh for understanding the logic on 26/02/2023  
                //grosswt is set to 0 in global variable
                //saved the log of activity done by user and datetime stamp
                //called the manual weight entry event 
                //after button event insertd the log

                this.grossWeight = 0;
                this.dtmGrossWtEntered = GetCurrentDateTimeAndUser();
                this.ManualWeightEntry(sender, e);
                this.InsertEventlog("btnManualWtEntry_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnManualWtEntry_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnManualWtEntry.Enabled)
                {
                    this.btnManualWtEntry.BackColor = Color.LightCoral;
                }
                else
                {
                    this.btnManualWtEntry.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.GetPendingManifestCartsForCustomerAndDivision(false);

                this.InsertEventlog("btnRefresh_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnRefresh_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnRefresh.Enabled)
                {
                    this.btnRefresh.BackColor = Color.Olive;
                }
                else
                {
                    this.btnRefresh.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditCartContents_Click(object sender, EventArgs e)
        {
            try
            {
                this.CancelScaleWtThread();

                int index = 0;

                if (this.dgvPendingManifest.SelectedRows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                        {
                            if (this.txtCartID.Text.Trim() == Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                            {
                                index = dgvRow.Index;
                                break;
                            }
                        }
                    }
                    else
                    {
                        index = this.dgvPendingManifest.SelectedRows[0].Index;
                    }

                    {
                        this.editCartContents = true;
                        this.scaleClickFlag = true;

                        this.EnableDisableControls(true);
                        this.EnableButtons(true);

                        string outgoingCleanNo = VC.ToString(
                            this.dgvPendingManifest.Rows[index].Cells["OutgoingCleanNumber"].Value);

                        List<Entities.OutgoingCleanView> objOutgoingCleanView = new List<OutgoingCleanView>();
                        objOutgoingCleanView = BL.OutgoingClean.OutgoingCleanViewSelectForOutgoingCleanNumber(
                            outgoingCleanNo);

                        DataTable dtOutgoingCleanHeaderInfo = Classes.Common.ListToDataTable(objOutgoingCleanView);

                        if ((dtOutgoingCleanHeaderInfo != null) && (dtOutgoingCleanHeaderInfo.Rows.Count > 0))
                        {
                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"])))
                            {
                                this.customerID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"]);
                                this.btnSelectCustomer.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["DeliverToName"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"])))
                            {
                                this.divisionID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"]);
                                this.btnSelectCustomerDivision.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["Division"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"])))
                            {
                                this.isCartManuanlyEntered = Convert.ToBoolean(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"])))
                            {
                                this.humanReadableCartID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);
                                this.txtCartID.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);

                                if (this.isCartManuanlyEntered)
                                {
                                    string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text));

                                    if (!string.IsNullOrEmpty(machID))
                                    {
                                        this.txtCartID.ForeColor = Color.Red;
                                    }
                                    else
                                    {
                                        this.txtCartID.ForeColor = Color.Purple;
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"])))
                            {
                                this.machineReadableCartID = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])))
                            {
                                this.grossWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal
                                    (dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                                this.grossWeightOfCartContentChange = Convert.ToInt32(Math.Truncate
                                    (Convert.ToDecimal(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                                this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])))
                            {
                                this.tareWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal
                                    (dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])));
                                this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                                this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])))
                            {
                                this.netWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal
                                    (dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])));
                                this.lblNetNumber.Text = Convert.ToString(this.netWeight);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"])))
                            {
                                this.lblCartColor.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CartColor"]);

                                this.cartColor = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"]);
                                this.VisibleCart(true, 0, false);
                                this.SetBackcolorOfCartColor(true, this.cartColor);
                            }

                            this.dgvItemsList.Rows.Clear();

                            List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItemsView =
                                new List<vwOutgoingCleanLinenItem>();
                            objOutgoingCleanLinenItemsView = BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                                outgoingCleanNo);

                            DataTable dtOutgoingCleanDetailInfo = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsView);

                            if ((dtOutgoingCleanDetailInfo != null) && (dtOutgoingCleanDetailInfo.Rows.Count > 0))
                            {
                                int preservedBillMethod = 0;

                                foreach (DataRow dtRow in dtOutgoingCleanDetailInfo.Rows)
                                {
                                    this.dgvItemsList.Rows.Add();
                                    DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItem"])))
                                    {
                                        dgvRow.Cells["Item"].Value = dtRow["LinenItem"];
                                    }
                                    else
                                    {
                                        dgvRow.Cells["Item"].Value = "Sub Total";
                                        dgvRow.Cells["Item"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                                        Font fnt = new System.Drawing.Font("Sans Serif", 9, FontStyle.Bold);
                                        dgvRow.Cells["Item"].Style.Font = fnt;
                                        dgvRow.Cells["NetWeight1"].Style.Font = fnt;
                                    }

                                    if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                                        && (VC.ToString(dtRow["Quanity"]) != "0"))
                                    {
                                        dgvRow.Cells["Qty"].Value = dtRow["Quanity"];
                                        this.quantity = Convert.ToInt32(dtRow["Quanity"]);
                                    }
                                    else
                                    {
                                        dgvRow.Cells["Qty"].Value = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                                    {
                                        if (Convert.ToInt32(dtRow["BillingMethod"]) == 1)
                                        {
                                            dgvRow.Cells["txtCalculated"].Value = "C";
                                        }
                                        else
                                        {
                                            if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                                            && (VC.ToString(dtRow["Quanity"]) != "0"))
                                            {
                                                dgvRow.Cells["txtCalculated"].Value = "E";
                                            }
                                            else
                                            {
                                                dgvRow.Cells["txtCalculated"].Value = string.Empty;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        dgvRow.Cells["txtCalculated"].Value = string.Empty;
                                    }

                                    if ((!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                                        && (VC.ToString(dtRow["NetWeight"]) != "0")
                                        && (VC.ToString(dtRow["NetWeight"]) != "0.00"))
                                    {
                                        dgvRow.Cells["NetWeight1"].Value = VC.ToString(Math.Truncate
                                            (Convert.ToDecimal(dtRow["NetWeight"])));
                                    }
                                    else
                                    {
                                        dgvRow.Cells["NetWeight1"].Value = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItemID"])))
                                    {
                                        dgvRow.Cells["ItemID"].Value = dtRow["LinenItemID"];
                                    }
                                    else
                                    {
                                        dgvRow.Cells["ItemID"].Value = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["AvgCleanPcWeight"])))
                                    {
                                        dgvRow.Cells["AvgClPcWeight1"].Value = dtRow["AvgCleanPcWeight"];
                                        this.avgClPcWeight = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
                                    }
                                    else
                                    {
                                        dgvRow.Cells["AvgClPcWeight1"].Value = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                                    {
                                        dgvRow.Cells["BillMethod"].Value = dtRow["BillingMethod"];
                                        preservedBillMethod = Convert.ToInt32(dtRow["BillingMethod"]);
                                    }
                                    else
                                    {
                                        dgvRow.Cells["BillMethod"].Value = preservedBillMethod;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["CostPerPoundInDollar"])))
                                    {
                                        dgvRow.Cells["ProcessCharge"].Value = dtRow["CostPerPoundInDollar"];
                                    }
                                    else
                                    {
                                        dgvRow.Cells["ProcessCharge"].Value = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["IsSingleItem"])))
                                    {
                                        dgvRow.Cells["IsSingleItem"].Value = dtRow["IsSingleItem"];
                                    }
                                    else
                                    {
                                        dgvRow.Cells["IsSingleItem"].Value = string.Empty;
                                    }

                                    dgvRow.Cells["Scaled"].Value = "1";

                                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

                                    this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);
                                }
                            }
                        }

                        this.OnPendingManifestCellClick(index);

                        decimal totNetWt = 0;

                        foreach (DataGridViewRow row in this.dgvItemsList.Rows)
                        {
                            // Added by : Suvarna S.    Date : 22-Feb-2012
                            // Reason   : To add data for calculated wt and percentage in item list
                            int qty = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["Qty"].Value)))
                            {
                                qty = Convert.ToInt32(row.Cells["Qty"].Value);
                            }

                            decimal avgClPcWt = 0;

                            if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["AvgClPcWeight1"].Value)))
                            {
                                avgClPcWt = Convert.ToDecimal(row.Cells["AvgClPcWeight1"].Value);
                            }

                            decimal netWt = 0;

                            if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                            {
                                netWt = Convert.ToDecimal(row.Cells["NetWeight1"].Value);
                            }

                            if (qty > 0)
                            {
                                row.Cells["CalculatedWt"].Value = Math.Round((qty * avgClPcWt), 1);
                                decimal percentage = 0;

                                if (netWt > 0)
                                {
                                    //changed the calculation fromulae to netwt/Caclulated Net wt(qty *
                                    //avg Cl.PCWt) by Ravi K on 6th Jan 2014 as per task 284
                                    percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
                                }
                                else
                                {
                                    percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                                    totNetWt = totNetWt + (qty * avgClPcWt);
                                }

                                if (percentage < 0)
                                {
                                    row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                                    row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                                }
                                else
                                {
                                    if (netWt > 0)
                                    {
                                        row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                                        if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                                        {
                                            row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                                        }
                                    }
                                }
                            }
                            else
                            {
                                row.Cells["CalculatedWt"].Value = Math.Round(totNetWt, 1);

                                decimal percentage = 0;
                                decimal netWt1 = Convert.ToDecimal(row.Cells["NetWeight1"].Value);

                                percentage = Math.Round((((totNetWt) / netWt1) - 1) * 100, 1);

                                if (percentage < 0)
                                {
                                    row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                                    row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                                }
                                else
                                {
                                    row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                                    row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                                    if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                                    {
                                        row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
                            {
                                double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

                                if (percentageCalculation < 0)
                                {
                                    percentageCalculation = percentageCalculation * -1;
                                }

                                if ((Convert.ToDouble(percentageCalculation) >= 0)
                                    && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
                                {
                                    row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
                                    Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                    row.Cells["Percentage"].Style.Font = style;
                                }
                                else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
                                    && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
                                {
                                    row.Cells["Percentage"].Style.ForeColor = Color.Blue;
                                    Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                    row.Cells["Percentage"].Style.Font = style;
                                }
                                else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
                                {
                                    row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
                                    Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                                    row.Cells["Percentage"].Style.Font = style;
                                }
                            }
                        }

                        this.InsertEventlog("btnEditCartContents_Click");
                    }
                }

                //Written by Ravi K on 19th Aug 2013 to avoid the user to select the division while 
                //editing the cart contents.
                this.btnSelectCustomer.Enabled = false;
                this.btnSelectCustomerDivision.Enabled = false;
                this.txtCartID.Enabled = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditCartContents_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnEditCartContents.Enabled)
                {
                    this.btnEditCartContents.BackColor = Color.YellowGreen;
                }
                else
                {
                    this.btnEditCartContents.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnPauseClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectLinenType_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectLinenTypeClick();
                //Added yogesh Gugale 21-June-2019 to log the linen stage
                sdtmLinenSelection = GetCurrentDateTimeAndUser();
                bLinenSelected = true;

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPrintTicket_Click(object sender, EventArgs e)
        {
            try
            {
                //this.OnPrintTicketClick(2);
                this.openReprintScreen();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPrintTicket_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnPrintTicket.Enabled)
                {
                    this.btnPrintTicket.BackColor = Color.Chocolate;
                }
                else
                {
                    this.btnPrintTicket.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnIDCart_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Modified by: Ravi K     Date:17th Mar 2014
        /// Remarks: Modified the functional call to invoke the 
        ///          the new form CleanShippingTrackedItemsScanForm to be used for Scan activity
        ///          Feature for Tracked Items.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTrackedItems_Click(object sender, EventArgs e)
        {
            //TrackedItemScanForm objTrackedLinenItems = new TrackedItemScanForm(this.Text);
            //Changed by Ravi K on 17th  Mar 2014 to open the new design of the Tracked Items Scan Acitivity Form.
            CleanShippingTrackedItemsScanForm objCleanShippingTrackedLinenItems =
                new CleanShippingTrackedItemsScanForm(this.Text, this.machineName);
            try
            {
                BO.LinenItemBO boLinenItem = new BO.LinenItemBO();

                boLinenItem.boCustomer.customerID = this.customerID;
                boLinenItem.boCustomer.customerName = this.btnSelectCustomer.Text.Trim();
                boLinenItem.boCustomer.boDivision.divisionID = this.divisionID;
                boLinenItem.boCustomer.boDivision.divisionName = this.btnSelectCustomerDivision.Text.Trim();
                boLinenItem.boCustomer.boCart.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                boLinenItem.boCustomer.boCart.machineReadableCartID = this.lblRFIDCode1.Text.Trim();
                boLinenItem.boEnums.customerCallSelectionEnum = CustomerSelectionCallEnum.CleanShipping;
                objCleanShippingTrackedLinenItems.OnFormLoad(boLinenItem);
                //objCleanShippingTrackedLinenItems.Parent = this;
                objCleanShippingTrackedLinenItems.ShowDialog(this);

                this.transactionEnum = objCleanShippingTrackedLinenItems.transactionEnum;
                this.trackedLinenItemID = objCleanShippingTrackedLinenItems.trackedLinenItems;
                //objTrackedLinenItems.ShowDialog();
                //this.transactionEnum = objTrackedLinenItems.transactionEnum;
                //this.trackedLinenItemID = objTrackedLinenItems.trackedLinenItems;

                //Written by Ravi K on 07th Mar 2014 to capture the dialog result 
                //while filling the Item in the DBview.
                if (objCleanShippingTrackedLinenItems.trackedDrResult == DialogResult.OK)
                {
                    this.drResult = objCleanShippingTrackedLinenItems.trackedDrResult;

                    btnNextItem.PerformClick();
                }
                //}
                else
                {
                    //to avoid the captured transaction enum status when the dialog result 
                    //when the tracked item is not processed thru Done button Click in
                    //Tracked Items Scan Activity Form. Written by Ravi K on 07th Mar 2014.
                    this.transactionEnum = 0;
                    this.trackedLinenItemID = null;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                objCleanShippingTrackedLinenItems.Dispose();

            }

        }

        /// <summary>
        /// Modified by: Ravi K     Date:21st Aug 2013
        /// Remarks: added flag for btneditlastclicked as per the functionality
        ///          required to show the Gross and Tare weights in the form while editing 
        ///          the last cart contents.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditLastCart_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnEditLastCartClicked = true;

                this.GetRecentCartData(2);

                if (this.dtOutgoingCleanLinenItem.Rows.Count > 0)
                {
                    dgvItemsList.DataSource = null;

                    foreach (DataRow dtLinenItemListRow in dtOutgoingCleanLinenItem.Rows)
                    {
                        this.dgvItemsList.Rows.Add();
                        DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];
                        dgvRow.Cells["Item"].Value = VC.ToString(dtLinenItemListRow["LinenItem"]);
                        dgvRow.Cells["Qty"].Value = String.Format("{0:#,###0}", VC.ToInt32(dtLinenItemListRow["Quanity"]));

                        if ((this.billingMethod == 1) && (VC.ToInt32(dtLinenItemListRow["Weight"].ToString()) != 0))
                        {
                            dgvRow.Cells["txtCalculated"].Value = "C";
                        }
                        else
                        {
                            dgvRow.Cells["txtCalculated"].Value = "E";
                        }

                        dgvRow.Cells["NetWeight1"].Value = Convert.ToDecimal(dtLinenItemListRow["NetWeight"].ToString());
                        dgvRow.Cells["ItemID"].Value = dtLinenItemListRow["LinenItemID"].ToString();
                        dgvRow.Cells["AvgClPcWeight1"].Value = dtLinenItemListRow["AvgCleanPcWeight"].ToString();
                        dgvRow.Cells["BillMethod"].Value = dtLinenItemListRow["BillingMethod"].ToString();
                        dgvRow.Cells["ProcessCharge"].Value = dtLinenItemListRow["CostPerPoundInDollar"].ToString();
                        dgvRow.Cells["Scaled"].Value = 1;
                    }
                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

                    this.EnableButtons(true);
                    this.scaleClickFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnBag_Click(object sender, EventArgs e)
        {
            try
            {
                int index = 1;

                foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                {
                    if (VC.ToString(dgvRow.Cells["HumanReadableCartID"].Value).StartsWith("-"))
                    {
                        index++;
                    }
                }

                this.txtCartID.Text = "-" + VC.ToString(index);

                //Added by Umesh on 05/04/2023 for updating the humanreadablecartId on click of Bag
                this.humanReadableCartID = VC.ToInt32("-" + VC.ToString(index));

                //Added by Umesh on 20/03/2023
                this.txtBarcodeValue.Text = "";
                this.disableImportantControls();
                this.isBagButtonClicked = true;

                this.lblTareNumber.Text = "0";
                this.lblTareWt.Text = "0";
                this.lblCartColor.Text = "<Plastic Bag>";
                this.VisibleCart(false, 0, false);
                this.SetBackcolorOfCartColor(false, "255,255,255");

                this.btnNextItem.Enabled = true;
                this.btnNextCart.Enabled = true;
                this.btnDiscards.Enabled = true;

                //Added by Umesh on 09/01/2024
                this.chkPortableHangerBar.Enabled = false;

                this.enableDisableButtonsBasedOnContainer(!this.isBagButtonClicked);

                this.InsertEventlog("btnNoCart_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnBag_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnBag.Enabled)
                {
                    this.btnBag.BackColor = Color.Purple;
                }
                else
                {
                    this.btnBag.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDiscards_Click(object sender, EventArgs e)
        {
            try
            {
                this.discardItemDescription = "";
                //Added by Umesh on 1 March 2023 - we are considering the weight of discard so if current item don't have weight enetered we need to show warning message

                if (dgvItemsList.Rows.Count >= 1)
                {
                    if (dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Cells["GrossWt"].Value == null)
                    {
                        btnNextItem.Enabled = false;
                        btnDiscards.Enabled = false;
                        Classes.Common.ShowMessage("Please enter the gross weight for an item " + this.linenItemName);
                    }
                    else
                    {
                        this.bDiscardClick = true; //Added 11-June-2019 to log the discarded item into log file
                        //Added 10-June-2019 by Yogesh Gugale when the Item discard, first entered item should got logged
                        if (browEnter)
                            WriteLog_CartPacker();
                        this.isDiscardItem = true;
                        OnNextItemClick();
                        this.bDiscardClick = false;

                    }
                }
                else{
                    this.bDiscardClick = true; //Added 11-June-2019 to log the discarded item into log file
                    //Added 10-June-2019 by Yogesh Gugale when the Item discard, first entered item should got logged
                    if (browEnter)
                        WriteLog_CartPacker();
                    this.isDiscardItem = true;
                    OnNextItemClick();
                    this.bDiscardClick = false;
                }
               
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Button Events

        #region Timer Tick Events
        private void timerButtonColorChange_Tick(object sender, EventArgs e)
        {
            ChangeSelectCustomerBackColor(sender, e);
        }

        private void timerBlinkingText_Tick(object sender, EventArgs e)
        {
            // Start Code - 11-April-2012
            // Reason : To display bliking text when the RFID reading is paused
            try
            {
                intCntr = intCntr + 1;

                if (intCntr % 2 == 0)
                {
                    btnPause.ForeColor = Color.IndianRed;
                }
                else
                {
                    btnPause.ForeColor = Color.Black;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            // End Code - 11-April-2012 
        }

        #endregion Timer Tick Events

        #region TextEvents

        private void txtCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    //this.EnableButtons(false);
                    //MessageBox.Show("Please enter 4 digit Cart ID#");
                    //this.txtCartID.Select();
                    //this.txtCartID.Text = string.Empty;
                }
                else
                {
                    if (IsCartIdRetired(this.txtCartID.Text.Trim()))
                    {
                        this.retiredCartId = this.txtCartID.Text.Trim();
                        this.EnableButtons(false);
                        StringBuilder sb = new StringBuilder();
                        MessageBoxButtons buttons = MessageBoxButtons.OK;
                        string message = "TAG THIS CART !!!                 Please mark this cart Hold for Richard.                           *****Text Message**** Please call Richard immediately";
                        DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                            this.txtBarcodeValue.Text = string.Empty;
                        }
                        else{
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                            this.txtBarcodeValue.Text = string.Empty;
                        }

                        StringBuilder sblog = new StringBuilder();
                        sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Retired cart #" + this.retiredCartId + " outgoing from " + this.btnSelectCustomer.Text);
                        LogInErrorLoggingFile(sblog);



                        this.sendRetiredCartWarningMail();

                        BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.retiredCartId, "Outgoing Clean", this.btnSelectCustomer.Text, "");

                        //MessageBox.Show("This cart ID# has been RETIRED and must not be shipped!                           Please choose a different cart.            *****Text Message**** Please call Richard immediately");
                        //MessageBox.Show("This cart has been retired.  Please choose a different cart.                             *****Text Message**** Please call Richard immediately");
                    }
                    else if (IsCartIdSold(this.txtCartID.Text.Trim()))
                    {
                        this.EnableButtons(false);
                        StringBuilder sb = new StringBuilder();
                        MessageBoxButtons buttons = MessageBoxButtons.OK;
                        string message = "Return the cart to the owning customer.  *****Text Message**** Please call Richard immediately";
                        DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                            this.txtBarcodeValue.Text = string.Empty;
                        }
                        else
                        {
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                            this.txtBarcodeValue.Text = string.Empty;
                        }

                        StringBuilder sblog = new StringBuilder();
                        sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Sold cart #" + this.txtCartID.Text.Trim() + " outgoing from " + this.btnSelectCustomer.Text);
                        LogInErrorLoggingFile(sblog);


                        this.retiredCartId = this.txtCartID.Text.Trim();
                        //this.sendRetiredCartWarningMail();

                        //BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.txtCartID.Text.Trim(), "Outgoing Clean", this.btnSelectCustomer.Text, "");

                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                        {
                            if (CartIdValid(this.txtCartID.Text.Trim()))
                            {
                                if (CheckCartData())
                                {
                                    if (!this.cartLeaveFlag)
                                    {
                                        //this.isCartManuanlyEntered = false;
                                        this.OnCartIDLeave();
                                        this.chkPortableHangerBar.Enabled = true;
                                    }

                                    if (this.btnNextCart.Enabled)
                                    {
                                        Cursor.Position = new Point(440, 665);

                                        if (!nextItemFlag)
                                        {
                                            nextItemFlag = true;

                                            if (pendingListflag)
                                            {
                                                //Added by Yogesh 7-May-2019 to get [Next Item] button programatically clicked
                                                sdtmProgNextItemClick = GetCurrentDateTimeAndUser();
                                                this.btnNextItem.PerformClick();
                                                pendingListflag = false;

                                            }

                                            nextItemFlag = false;
                                        }
                                        else
                                        {
                                            if (this.dgvItemsList.Rows.Count < 1)
                                            {
                                                nextItemFlag = true;

                                                if (pendingListflag)
                                                {
                                                    //Added by Yogesh 7-May-2019 to get [Next Item] button programatically clicked
                                                    sdtmProgNextItemClick = GetCurrentDateTimeAndUser();
                                                    this.btnNextItem.PerformClick();
                                                    pendingListflag = false;

                                                }

                                                nextItemFlag = false;
                                            }
                                        }
                                    }

                                }
                                else
                                {
                                    this.CallCreateCartForm(Enums.OperationEnum.Edit);
                                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                    //of carts when the user is not permitted to create the cart.
                                    if (isCartCreatingUserValid)
                                    {
                                        this.GetCartDetails();
                                    }

                                    Cursor.Position = new Point(635, 595);
                                    this.txtCartID.Select();

                                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                    {
                                        if (this.lblCartColor.Text != "<Unknown>")
                                        {
                                            this.EnableButtons(true);
                                        }
                                        else
                                        {
                                            this.EnableButtons(false);
                                        }
                                    }
                                    else
                                    {
                                        this.EnableButtons(false);
                                    }
                                }
                            }
                            else
                            {
                                if (this.isCartManuanlyEntered)
                                {

                                }
                                else
                                {
                                    this.EnableButtons(false);
                                    MessageBox.Show("Please enter 4 digit Cart ID#");
                                    this.txtCartID.Select();
                                    this.txtCartID.Text = string.Empty;

                                }
                            }

                            this.InsertEventlog("txtCartID_Leave");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void LogInErrorLoggingFile(StringBuilder sb)
        {
            try
            {
                string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartPackerLogs\\RetiredCartErrorLog_" + CurrDate + "_.txt";
                string strLogFileName = ConfigurationManager.AppSettings["CartErrorLogFilePath"].ToString();
                //strLogFileName = strLogFileName + "\\" + " RetiredCartErrorLog" + ".txt";
                if (File.Exists(ssPath))
                {
                    File.Delete(ssPath);
                }
                File.AppendAllText(ssPath, Convert.ToString(sb));
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void InsertRetiredCartLog(string p1, string p2, string p3, string p4)
        {
            throw new NotImplementedException();
        }

        private void sendRetiredCartWarningMail()
        {
            try
            {


                DataSet dsProductionStatistics = new System.Data.DataSet();

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.CustomerServiceRequest
                    , dsProductionStatistics, 0, 0, 0);


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
      , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.RetiredCartWarning;
                objReportViewerForm.CustomerID = this.customerID;
                objReportViewerForm.CustomerName = this.btnSelectCustomer.Text.Trim();
                objReportViewerForm.CreatedBy = TenderCareInformationSystemForm.UserName;
                objReportViewerForm.EventDescription = "Retired Cart Warning: #" + this.retiredCartId + " " + DateTime.Now.ToString("yyyy/MM/dd HH:MM") + "  Clean Shipping ";
                objReportViewerForm.DeliveryDateTime = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters();
                objReportViewerForm.Show();
                objReportViewerForm.Hide();
                objReportViewerForm.createPDFandSendEmail();
                objReportViewerForm.Close();


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private List<ReportParameter> GetReportParameters()
        {
            try
            {

                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }


        private void txtCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.lblCartID.Text = this.txtCartID.Text;

                this.errorProvider.SetError(this.txtCartID, string.Empty);

                if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.txtCartID.ForeColor = Color.Black;
                }
                //Added by Yogesh 7-May-2019 to get the datetime of when cart ID entered
                sdtmCartID = GetCurrentDateTimeAndUser();

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                    e.Handled = true;


                this.InsertEventlog("txtCartID_KeyPress");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {

                        if (CartIdValid(this.txtCartID.Text.Trim()))
                        {
                            if (IsCartIdRetired(this.txtCartID.Text.Trim()))
                            {
                                this.retiredCartId = this.txtCartID.Text.Trim();
                                this.EnableButtons(false);
                                StringBuilder sb = new StringBuilder();
                                MessageBoxButtons buttons = MessageBoxButtons.OK;
                                string message = "TAG THIS CART !!!                 Please mark this cart Hold for Richard.                           *****Text Message**** Please call Richard immediately";
                                DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                                if (result == DialogResult.OK)
                                {
                                    this.txtCartID.Select();
                                    this.txtCartID.Text = string.Empty;
                                    this.txtBarcodeValue.Text = string.Empty;
                                }
                                else
                                {
                                    this.txtCartID.Select();
                                    this.txtCartID.Text = string.Empty;
                                    this.txtBarcodeValue.Text = string.Empty;
                                }

                                StringBuilder sblog = new StringBuilder();
                                sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Retired cart #" + this.retiredCartId + " outgoing from " + this.btnSelectCustomer.Text);
                                LogInErrorLoggingFile(sblog);


                                
                                this.sendRetiredCartWarningMail();

                                BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.retiredCartId, "Outgoing Clean", this.btnSelectCustomer.Text, "");

                                //MessageBox.Show("This cart ID# has been RETIRED and must not be shipped!                           Please choose a different cart.            *****Text Message**** Please call Richard immediately");
                                //MessageBox.Show("This cart has been retired.  Please choose a different cart.                             *****Text Message**** Please call Richard immediately");
                            }
                            else if (IsCartIdSold(this.txtCartID.Text.Trim()))
                            {
                                this.EnableButtons(false);
                                StringBuilder sb = new StringBuilder();
                                MessageBoxButtons buttons = MessageBoxButtons.OK;
                                string message = "Return the cart to the owning customer                       *****Text Message**** Please call Richard immediately";
                                DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                                if (result == DialogResult.OK)
                                {
                                    this.txtCartID.Select();
                                    this.txtCartID.Text = string.Empty;
                                    this.txtBarcodeValue.Text = string.Empty;
                                }
                                else
                                {
                                    this.txtCartID.Select();
                                    this.txtCartID.Text = string.Empty;
                                    this.txtBarcodeValue.Text = string.Empty;
                                }

                                //StringBuilder sblog = new StringBuilder();
                                //sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Retired cart #" + this.txtCartID.Text.Trim() + " outgoing from " + this.btnSelectCustomer.Text);
                                //LogInErrorLoggingFile(sblog);


                                //this.retiredCartId = this.txtCartID.Text.Trim();
                                //this.sendRetiredCartWarningMail();

                                //BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.txtCartID.Text.Trim(), "Outgoing Clean", this.btnSelectCustomer.Text, "");

                                //MessageBox.Show("This cart ID# has been RETIRED and must not be shipped!                           Please choose a different cart.            *****Text Message**** Please call Richard immediately");
                                //MessageBox.Show("This cart has been retired.  Please choose a different cart.                             *****Text Message**** Please call Richard immediately");
                            }
                            else
                            {


                                if (!this.cartNotExistingFlag)
                                {
                                    //Added by Ravi K on 03rd Oct 2013 to validate and allow the user 
                                    //to assign the barcode.
                                    if (!isReadytoAssignBarcode)
                                    {
                                        if (!String.IsNullOrEmpty(txtBarcodeValue.Text))
                                        {
                                            this.CallCartCreateAfterValidatedforBarcode(OperationEnum.View);
                                        }
                                        else
                                        {
                                            this.lblCartColor.Text = string.Empty;
                                            this.VisibleCart(false, 0, false);
                                            this.SetBackcolorOfCartColor(false, "255,255,255");

                                            this.cartLeaveFlag = false;
                                            //this.isCartManuanlyEntered = false;
                                            this.OnCartIDLeave();
                                        }
                                    }
                                    else
                                    {
                                        this.lblCartColor.Text = string.Empty;
                                        this.VisibleCart(false, 0, false);
                                        this.SetBackcolorOfCartColor(false, "255,255,255");

                                        this.cartLeaveFlag = false;
                                        //this.isCartManuanlyEntered = false;
                                        this.OnCartIDLeave();
                                    }
                                }
                            }
                        }
                        else
                        {
                            this.EnableButtons(false);
                            MessageBox.Show("Please enter 4 digit Cart ID#");
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                        }
                    }
                }
                else
                {
                    if (e.KeyCode != Keys.Tab)
                    {
                        if (e.KeyCode == Keys.Enter)
                        {
                            this.EnableButtons(false);
                            MessageBox.Show("Please enter Cart ID#");
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                        }
                    }
                }

                this.InsertEventlog("txtCartID_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBarcodeValue_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //old code
                /* if (((this.txtBarcodeValue.Text != " ") || string.IsNullOrEmpty(this.txtBarcodeValue.Text))
                    && (!(this.txtBarcodeValue.Text.Length < 5)))
                 {
                     Regex scanCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                     if (scanCode.IsMatch(this.txtBarcodeValue.Text))
                     {
                         this.scannedCartBarcodeValue = this.txtBarcodeValue.Text;
                         this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDByBarcode(VC.ToString
                             (this.scannedCartBarcodeValue.Trim()));

                         if (this.humanReadableCartID != 0)
                         {
                             this.IsInputKey(Keys.Enter);
                             this.txtCartID.Text = VC.ToString(this.humanReadableCartID);
                             this.OnCartIDLeave();
                         }
                         //written by Ravi K on 04th Oct 2013 
                         //to accept the next coming cart barcode
                         else
                         {
                             this.isBarcodeExisted = false;
                             this.IsInputKey(Keys.Enter);
                             this.OnBarcodeCartIDLeave();
                         }
                     }
                     else
                     {
                         Classes.Common.ShowMessage("Invalid Barcode");
                         this.txtCartID.Focus();
                     }
                 }*/
            }
            catch (Exception ex)
            {
                Classes.Common.ShowMessage(ex.Message);
            }
        }

        private void txtBarcodeValue_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text.Trim()))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {
                        if (IsValidBarcode(txtBarcodeValue.Text.Trim()))
                        {
                            this.scannedCartBarcodeValue = this.txtBarcodeValue.Text;
                            this.humanReadableCartID = BL.Cart.CheckBarcodeExists(VC.ToString
                                (this.scannedCartBarcodeValue.Trim()));
                            if (this.humanReadableCartID != 0)
                            {
                                this.isCartManuanlyEntered = false;
                                this.txtCartID.Text = this.humanReadableCartID.ToString();
                                if (!this.isBarcodeExisted)
                                {
                                    this.lblCartColor.Text = string.Empty;
                                    this.VisibleCart(false, 0, false);
                                    this.SetBackcolorOfCartColor(false, "255,255,255");
                                    this.OnCartIDLeave();
                                    this.cartLeaveFlag = true;
                                    //Added by Ravi K on 04th Oct 2013
                                    //to read the cart details thru the 
                                    //execution of OnBarcodeCartIDLEave function
                                    //call.
                                    switch (machineName)
                                    {
                                        case "CP1":
                                        case "cp1":
                                        case "Cp1":
                                        case "cP1":

                                            this.OnBarcodeCartIDLeave();
                                            break;

                                        case "SR1":
                                        case "CS1":
                                            this.OnCartIDLeave();
                                            break;

                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                if (DialogResult.Yes == (MessageBox.Show("Unknown barcode. Assign to a cart?", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                                {
                                    ValidCartID objValidCartID = new ValidCartID(this.txtBarcodeValue.Text.Trim());
                                    objValidCartID.ShowDialog();

                                    if (objValidCartID.CartID != 0)
                                    {
                                        CartCreateForm objCreateCartForm = new CartCreateForm(Enums.OperationEnum.View, this.Text.Trim());

                                        if (this.txtBarcodeValue.Text.Trim().Length == 5)
                                            objCreateCartForm.CartBarcodeAssetTag = this.txtBarcodeValue.Text.Trim();
                                        else
                                            objCreateCartForm.LinenMaster = this.txtBarcodeValue.Text.Trim();

                                        objCreateCartForm.HumanReadableCartID = objValidCartID.CartID;

                                        objCreateCartForm.ShowDialog();

                                        this.drResult = objCreateCartForm.DrResult;

                                        if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
                                        {
                                            this.txtCartID.Text = objCreateCartForm.HumanReadableCartID.ToString();
                                            this.isReadytoAssignBarcode = true;
                                            GetCartDetails();
                                            //this.cartLeaveFlag = true;
                                            this.EnableButtons(true);
                                            //pendingListflag = true;
                                            this.btnNextItem.Select();
                                            this.OnNextItemClick();
                                        }
                                        else
                                        {
                                            this.txtBarcodeValue.Text = string.Empty;
                                            EnableButtons(false);
                                        }
                                    }
                                    /*else
                                    {
                                        MessageBox.Show("Cart does not exist", "TCIS", MessageBoxButtons.OK);
                                        this.txtBarcodeValue.Text = string.Empty;
                                        EnableButtons(false);
                                    }*/
                                }
                                else
                                {
                                    this.txtBarcodeValue.Text = string.Empty;
                                    EnableButtons(false);
                                }
                            }
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Invalid Barcode");
                            this.txtBarcodeValue.Text = string.Empty;
                            this.txtBarcodeValue.Focus();
                            EnableButtons(false);
                        }
                    }
                    //old code
                    /*if ((!string.IsNullOrEmpty(this.txtBarcodeValue.Text) && (!(this.txtBarcodeValue.Text.Length < 5))))
                    {

                        Regex scanCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                        if (scanCode.IsMatch(this.txtBarcodeValue.Text))
                        {
                            if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                            {
                                if (!this.isBarcodeExisted)
                                {
                                    this.lblCartColor.Text = string.Empty;
                                    this.VisibleCart(false, 0, false);
                                    this.SetBackcolorOfCartColor(false, "255,255,255");

                                    this.cartLeaveFlag = false;
                                    //Added by Ravi K on 04th Oct 2013
                                    //to read the cart details thru the 
                                    //execution of OnBarcodeCartIDLEave function
                                    //call.
                                    switch (machineName)
                                    {
                                        case "CP1":
                                        case "cp1":
                                        case "Cp1":
                                        case "cP1":

                                            this.OnBarcodeCartIDLeave();
                                            break;

                                        case "SR1":
                                        case "CS1":
                                            this.OnCartIDLeave();
                                            break;

                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (e.KeyCode != Keys.Tab)
                            {
                                if (e.KeyCode == Keys.Enter)
                                {
                                    this.EnableButtons(false);
                                    MessageBox.Show("Please enter Barcode Tag#");
                                }
                            }
                        }
                    }*/
                }
                this.InsertEventlog("txtBarcodeCartID_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBarcodeValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                /* if (e.KeyChar == 13)
                 {
                     e.Handled = true;

                     if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text.Trim()))
                     {
                         if (IsValidBarcode(this.txtBarcodeValue.Text.Trim()))
                         {
                             this.scannedCartBarcodeValue = this.txtBarcodeValue.Text;
                             this.humanReadableCartID = BL.Cart.CheckBarcodeExists(VC.ToString
                                 (this.scannedCartBarcodeValue.Trim()));

                             if (this.humanReadableCartID != 0)
                             {
                                 this.IsInputKey(Keys.Enter);
                                 this.txtCartID.Text = VC.ToString(this.humanReadableCartID);
                                 this.OnCartIDLeave();
                             }
                             //written by Ravi K on 04th Oct 2013 
                             //to accept the next coming cart barcode
                             else
                             {
                                 this.isBarcodeExisted = false;
                                 this.IsInputKey(Keys.Enter);
                                 this.OnBarcodeCartIDLeave();
                             }
                         }
                         else
                         {
                             Classes.Common.ShowMessage("Invalid Barcode");
                             this.txtBarcodeValue.Focus();
                         }
                     }
                 }

                 this.InsertEventlog("txtBarcodeValue_KeyPress");*/
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBarcodeValue_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text))
                {
                    if (IsValidBarcode(this.txtBarcodeValue.Text.Trim()))
                    {
                        this.scannedCartBarcodeValue = this.txtBarcodeValue.Text;
                        this.humanReadableCartID = BL.Cart.CheckBarcodeExists(VC.ToString
                            (this.scannedCartBarcodeValue.Trim()));
                        if (this.humanReadableCartID != 0)
                        {
                            this.isCartManuanlyEntered = false;
                            if (CheckCartData())
                            {
                                if (!this.cartLeaveFlag)
                                {
                                    this.OnBarcodeCartIDLeave();
                                }

                                if (this.btnNextCart.Enabled)
                                {
                                    Cursor.Position = new Point(440, 665);

                                    if (!nextItemFlag)
                                    {
                                        nextItemFlag = true;

                                        if (pendingListflag)
                                        {
                                            this.btnNextItem.PerformClick();
                                            pendingListflag = false;
                                        }

                                        nextItemFlag = false;
                                    }
                                }
                            }
                            else
                            {
                                string cartMessage = string.Empty;
                                string buttonText = string.Empty;

                                if (!isHumanReadableCartIDExists)
                                {
                                    cartMessage = "Cart does not exist.";
                                    buttonText = "Create";

                                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                                , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                                , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                                    objMessageForm.TopMost = true;
                                    objMessageForm.ShowDialog();

                                    this.drResult = objMessageForm.DrResult;

                                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                    {
                                        this.CallCreateCart();
                                    }
                                    else
                                    {
                                        this.CancelCreateCart();
                                        this.txtBarcodeValue.Text = string.Empty;
                                    }
                                    //this.CallCreateCartForm(Enums.OperationEnum.Edit);
                                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                    //of carts when the user is not permitted to create the cart.
                                    if (isCartCreatingUserValid)
                                    {
                                        this.GetCartDetails();
                                    }

                                    Cursor.Position = new Point(635, 595);
                                    this.txtBarcodeValue.Select();

                                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                    {
                                        if (this.lblCartColor.Text != "<Unknown>")
                                        {
                                            this.EnableButtons(true);
                                        }
                                        else
                                        {
                                            this.EnableButtons(false);
                                        }
                                    }
                                    else
                                    {
                                        this.EnableButtons(false);
                                    }
                                }
                                else
                                {
                                    cartMessage = "Cart's Barcode Does Not Exist";
                                    buttonText = "Add Barcode";
                                    this.isBarcodeExisted = false;
                                }

                                /*
                                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                                , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                                , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                                objMessageForm.TopMost = true;
                                objMessageForm.ShowDialog();

                                this.drResult = objMessageForm.DrResult;

                                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                {
                                    this.CallCreateCart();
                                }
                                else
                                {
                                    this.CancelCreateCart();
                                    this.txtBarcodeValue.Text = string.Empty;
                                }
                                //this.CallCreateCartForm(Enums.OperationEnum.Edit);
                                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                //of carts when the user is not permitted to create the cart.
                                if (isCartCreatingUserValid)
                                {
                                    this.GetCartDetails();
                                }

                                Cursor.Position = new Point(635, 595);
                                this.txtBarcodeValue.Select();

                                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                {
                                    if (this.lblCartColor.Text != "<Unknown>")
                                    {
                                        this.EnableButtons(true);
                                    }
                                    else
                                    {
                                        this.EnableButtons(false);
                                    }
                                }
                                else
                                {
                                    this.EnableButtons(false);
                                }*/
                            }
                        }
                        else
                        {
                            if (DialogResult.Yes == (MessageBox.Show("Unknown barcode. Assign to a cart?", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                            {
                                ValidCartID objValidCartID = new ValidCartID(this.txtBarcodeValue.Text.Trim());
                                objValidCartID.ShowDialog();

                                if (objValidCartID.CartID != 0)
                                {
                                    CartCreateForm objCreateCartForm = new CartCreateForm(Enums.OperationEnum.View, this.Text.Trim());

                                    if (this.txtBarcodeValue.Text.Trim().Length == 5)
                                        objCreateCartForm.CartBarcodeAssetTag = this.txtBarcodeValue.Text.Trim();
                                    else
                                        objCreateCartForm.LinenMaster = this.txtBarcodeValue.Text.Trim();

                                    objCreateCartForm.HumanReadableCartID = objValidCartID.CartID;
                                    objCreateCartForm.ShowDialog();

                                    this.drResult = objCreateCartForm.DrResult;

                                    if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
                                    {
                                        this.txtCartID.Text = objCreateCartForm.HumanReadableCartID.ToString();
                                        this.isReadytoAssignBarcode = true;
                                        GetCartDetails();
                                        //this.cartLeaveFlag = true;
                                        this.EnableButtons(true);
                                        //pendingListflag = true;
                                        this.btnNextItem.Select();
                                        this.OnNextItemClick();
                                    }
                                    else
                                    {
                                        this.txtBarcodeValue.Text = string.Empty;
                                        EnableButtons(false);
                                    }
                                }
                                /*else
                                {
                                    MessageBox.Show("Cart does not exist", "TCIS", MessageBoxButtons.OK);
                                    this.txtBarcodeValue.Text = string.Empty;
                                    EnableButtons(false);
                                }*/
                            }
                            else
                            {
                                this.txtBarcodeValue.Text = string.Empty;
                                EnableButtons(false);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter valid barcode");
                        txtBarcodeValue.Text = string.Empty;
                        txtBarcodeValue.Focus();
                        EnableButtons(false);
                    }
                    this.InsertEventlog("txtBarcodeValue_Leave");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion TextEvents

        private void dgvItemsList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            browEnter = true;
            //Added by Yogesh to set the enable of chkportablehanger vheck box
            chkPortableHangerBar.Enabled = true;
            if (dgvItemsList.Rows.Count > 0)
            {
                if (dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Cells["GrossWt"].Value == null)
                {
                    btnNextItem.Enabled = false;
                    btnDiscards.Enabled = false;
                }
                else
                {
                    btnNextItem.Enabled = true;
                    btnDiscards.Enabled = true;
                }
            }
        }

        private void dgvItemsList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dgvItemsList.Rows.Count > 0)
            {
                btnNextItem.Enabled = true;
                btnDiscards.Enabled = true;

            }

            //Added by Yogesh 3-june-2019 to disable the chkprtablehangerbar as well as to substratct the hanger weight
            if (dgvItemsList.Rows.Count == 0)
            {
                if (chkPortableHangerBar.Checked)
                {
                    //this.tareWeight = VC.ToInt32(lblTareNumber.Text) - 7;
                    //lblTareNumber.Text = Convert.ToString(this.tareWeight);
                    //chkPortableHangerBar.Checked = false;
                    //commented by Umesh while doing hanger bar enhancement
                    //chkPortableHangerBar.Enabled = false;
                }
            }

        }

        //Added by Yogesh 23-May-2019 on form close then only log cart packer program was closed
        private void CartPackersForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine();
                    tw.WriteLine(GetCurrentDateTimeAndUser() + "Cart Packer program closed------------------------------------------------------");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //Added by Yogesh 3-June-2019 As per richard inputs if chkPortableHangerBar is checked the bar weighs 7 lbs should be added in tare wt
        private void chkPortableHangerBar_CheckedChanged(object sender, EventArgs e)
        {
            this.isHangerWeightAddedinCart = false;
            isHangerCheckboxChecked = chkPortableHangerBar.Checked;            

            InsertEventlog("hanger bar checkbox" + isHangerCheckboxChecked);
            //Commented by Umesh for disbaling the changes
            if (chkPortableHangerBar.Checked)
            {
                this.chkPortableHangerBar.Visible = true;
                InsertEventlog("before running  RunRFIDThread_forHangerBarcode");
                //commented by Umesh for testing
                this.RunRFIDThread_forHangerBarcode();
               
                this.lblHangerId.Enabled = true;
                this.lblMandHangerId.Enabled = true;
                this.txtHangerBarcode.Enabled = true;
                this.txtHangerBarcode.Focus();
            }
            else
            {
                this.txtHangerBarcode.Text = "";
                this.lblHangerId.Enabled = false;
                this.lblMandHangerId.Enabled = false;
                this.txtHangerBarcode.Enabled = false;
                this.chkPortableHangerBar.Visible = false;
                this.errorProvider.SetError(this.txtHangerBarcode, string.Empty);
                resetHangerBarcodeControls();
            }


            //using (TextWriter tw = new StreamWriter(slogPath, true))
            //{
            //    if (chkPortableHangerBar.Checked)
            //    {
            //        //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
            //        if (this.dgvItemsList.RowCount == 1)
            //        {
            //            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
            //            lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //            lblTareWt.Text = Convert.ToString(this.tareWeight);
            //            tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
            //        }
            //        else
            //        {
            //            //Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
            //            this.iPrevGrossWt += iPortableHangerWt;
            //            this.preserveredGrossWt += iPortableHangerWt;
            //            this.grossWeight += iPortableHangerWt;
            //            lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //            tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
            //        }
            //    }
            //    else
            //    {
            //        if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
            //        {
            //            if (VC.ToInt32(lblTareNumber.Text) != 0)
            //            {
            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
            //                this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
            //                lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //                lblTareWt.Text = Convert.ToString(this.tareWeight);
            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //            }
            //        }
            //        else
            //        {
            //            if (bRowDelete)
            //            {
            //                this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
            //                this.preserveredGrossWt = this.iPrevGrossWt;
            //                this.grossWeight = this.iPrevGrossWt;
            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //            }
            //            else
            //            {
            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
            //                this.iPrevGrossWt -= iPortableHangerWt;
            //                this.preserveredGrossWt -= iPortableHangerWt;
            //                this.grossWeight -= iPortableHangerWt;
            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //            }
            //        }
            //    }
            //}
        }

        private void txtCartID_Enter(object sender, EventArgs e)
        {
            //Added by Umesh on 21/03/2023

            if (Convert.ToInt32(this.humanReadableCartID) > 0)
            {
                this.isBagButtonClicked = false;
            }
            if (this.isBagButtonClicked)
            {

            }
            else
            {
                if (Convert.ToInt32(this.humanReadableCartID) <= 0)
                {
                    PasscodeVerify passcode = new PasscodeVerify();
                    passcode.ShowDialog();
                    if (passcode.isVerify)
                        txtCartID.Focus();
                    else
                        txtBarcodeValue.Focus();

                }
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        #endregion Event

        private void btnDiscards_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnDiscards.Enabled)
                {
                    this.btnDiscards.BackColor = Color.Black;
                    this.btnDiscards.ForeColor = Color.Yellow;
                }
                else

                {
                    this.btnDiscards.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void disableImportantControls()
        {
            try
            {
                this.btnSelectCustomer.Enabled = false;
                this.btnSelectCustomerDivision.Enabled = false;
                this.txtBarcodeValue.Enabled = false;
                this.btnSelectLinenType.Enabled = false;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void enableImportantControls()
        {
            try
            {
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.txtBarcodeValue.Enabled = true;
                this.btnSelectLinenType.Enabled = true;

                this.btnPrintTicket.Enabled = true;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {

                GetCartDataForScannedCart("OC - 848253");
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void LoadAllCartContentsData()
        {
            this.editCartContents = true;
            this.scaleClickFlag = true;

            this.EnableDisableControls(true);
            this.EnableButtons(true);

            List<Entities.OutgoingCleanView> objOutgoingCleanView = new List<OutgoingCleanView>();
            objOutgoingCleanView = BL.OutgoingClean.OutgoingCleanViewSelectForOutgoingCleanNumber(
                this.outgoingCleanNumber);

            DataTable dtOutgoingCleanHeaderInfo = Classes.Common.ListToDataTable(objOutgoingCleanView);

            if ((dtOutgoingCleanHeaderInfo != null) && (dtOutgoingCleanHeaderInfo.Rows.Count > 0))
            {
                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"])))
                {
                    this.customerID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"]);
                    this.btnSelectCustomer.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["DeliverToName"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"])))
                {
                    this.divisionID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"]);
                    this.btnSelectCustomerDivision.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["Division"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"])))
                {
                    this.isCartManuanlyEntered = Convert.ToBoolean(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"])))
                {
                    this.humanReadableCartID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);
                    this.txtCartID.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);

                    if (this.isCartManuanlyEntered)
                    {
                        string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text));

                        if (!string.IsNullOrEmpty(machID))
                        {
                            this.txtCartID.ForeColor = Color.Red;
                        }
                        else
                        {
                            this.txtCartID.ForeColor = Color.Purple;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"])))
                {
                    this.machineReadableCartID = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])))
                {
                    this.grossWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                                        dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                    this.grossWeightOfCartContentChange = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                                                            dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                    this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])))
                {
                    this.tareWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                        dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])));
                    this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                    this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])))
                {
                    this.netWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
                        dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])));
                    this.lblNetNumber.Text = Convert.ToString(this.netWeight);
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"])))
                {
                    this.lblCartColor.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CartColor"]);

                    this.cartColor = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"]);
                    this.VisibleCart(true, 0, false);
                    this.SetBackcolorOfCartColor(true, this.cartColor);
                }

                this.dgvItemsList.Rows.Clear();

                List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItemsView =
                    new List<vwOutgoingCleanLinenItem>();
                objOutgoingCleanLinenItemsView = BL.OutgoingClean.
                    OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(this.outgoingCleanNumber);

                DataTable dtOutgoingCleanDetailInfo = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsView);

                if ((dtOutgoingCleanDetailInfo != null) && (dtOutgoingCleanDetailInfo.Rows.Count > 0))
                {
                    int preservedBillMethod = 0;

                    foreach (DataRow dtRow in dtOutgoingCleanDetailInfo.Rows)
                    {
                        this.dgvItemsList.Rows.Add();
                        DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItem"])))
                        {
                            dgvRow.Cells["Item"].Value = dtRow["LinenItem"];
                        }
                        else
                        {
                            dgvRow.Cells["Item"].Value = "Sub Total";
                            dgvRow.Cells["Item"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            Font fnt = new System.Drawing.Font("Sans Serif", 9, FontStyle.Bold);
                            dgvRow.Cells["Item"].Style.Font = fnt;
                            dgvRow.Cells["NetWeight1"].Style.Font = fnt;
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                            && (VC.ToString(dtRow["Quanity"]) != "0"))
                        {
                            dgvRow.Cells["Qty"].Value = dtRow["Quanity"];
                            this.quantity = Convert.ToInt32(dtRow["Quanity"]);
                        }
                        else
                        {
                            dgvRow.Cells["Qty"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                        {
                            if (Convert.ToInt32(dtRow["BillingMethod"]) == 1)
                            {
                                dgvRow.Cells["txtCalculated"].Value = "C";
                            }
                            else
                            {
                                if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
                                && (VC.ToString(dtRow["Quanity"]) != "0"))
                                {
                                    dgvRow.Cells["txtCalculated"].Value = "E";
                                }
                                else
                                {
                                    dgvRow.Cells["txtCalculated"].Value = string.Empty;
                                }
                            }
                        }
                        else
                        {
                            dgvRow.Cells["txtCalculated"].Value = string.Empty;
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                            && (VC.ToString(dtRow["NetWeight"]) != "0")
                            && (VC.ToString(dtRow["NetWeight"]) != "0.00"))
                        {
                            dgvRow.Cells["NetWeight1"].Value = VC.ToString(Math.Truncate(Convert.
                                                                ToDecimal(dtRow["NetWeight"])));
                        }
                        else
                        {
                            dgvRow.Cells["NetWeight1"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItemID"])))
                        {
                            dgvRow.Cells["ItemID"].Value = dtRow["LinenItemID"];
                        }
                        else
                        {
                            dgvRow.Cells["ItemID"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["AvgCleanPcWeight"])))
                        {
                            dgvRow.Cells["AvgClPcWeight1"].Value = dtRow["AvgCleanPcWeight"];
                            this.avgClPcWeight = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
                        }
                        else
                        {
                            dgvRow.Cells["AvgClPcWeight1"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
                        {
                            dgvRow.Cells["BillMethod"].Value = dtRow["BillingMethod"];
                            preservedBillMethod = Convert.ToInt32(dtRow["BillingMethod"]);
                        }
                        else
                        {
                            dgvRow.Cells["BillMethod"].Value = preservedBillMethod;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["CostPerPoundInDollar"])))
                        {
                            dgvRow.Cells["ProcessCharge"].Value = dtRow["CostPerPoundInDollar"];
                        }
                        else
                        {
                            dgvRow.Cells["ProcessCharge"].Value = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["IsSingleItem"])))
                        {
                            dgvRow.Cells["IsSingleItem"].Value = dtRow["IsSingleItem"];
                        }
                        else
                        {
                            dgvRow.Cells["IsSingleItem"].Value = string.Empty;
                        }

                        dgvRow.Cells["Scaled"].Value = "1";
                        //Added by Ravi K on 23rd Aug 2013 to mark tinywt's.
                        dgvRow.Cells["IsTinyWt"].Value = "0";

                        this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

                        this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);
                    }
                }
            }

            decimal totNetWt = 0;

            foreach (DataGridViewRow row in this.dgvItemsList.Rows)
            {
                // Added by : Suvarna S.    Date : 22-Feb-2012
                // Reason   : To add data for calculated wt and percentage in item list
                int qty = 0;
                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["Qty"].Value)))
                {
                    qty = Convert.ToInt32(row.Cells["Qty"].Value);
                }

                decimal  avgClPcWt = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["AvgClPcWeight1"].Value)))
                {
                    avgClPcWt = Convert.ToDecimal(row.Cells["AvgClPcWeight1"].Value);
                }

                decimal netWt = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                {
                    netWt = Convert.ToDecimal(row.Cells["NetWeight1"].Value);
                }

                if (qty > 0)
                {
                    row.Cells["CalculatedWt"].Value = Math.Round((qty * avgClPcWt), 1);
                    decimal percentage = 0;

                    if (netWt > 0)
                    {
                        //changed the calculation fromulae to netwt/Caclulated Net wt(qty *
                        //avg Cl.PCWt) by Ravi K on 6th Jan 2014 as per task 284
                        percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
                    }
                    else
                    {
                        percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
                        totNetWt = totNetWt + (qty * avgClPcWt);
                    }

                    if (percentage < 0)
                    {
                        row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                    }
                    else
                    {
                        if (netWt > 0)
                        {
                            row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                            row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                            if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                            {
                                row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                            }
                        }
                    }
                }
                else
                {
                    row.Cells["CalculatedWt"].Value = Math.Round(totNetWt, 1);

                    decimal percentage = 0;
                    decimal netWt1 = Convert.ToDecimal(row.Cells["NetWeight1"].Value);

                    percentage = Math.Round((((totNetWt) / netWt1) - 1) * 100, 1);

                    if (percentage < 0)
                    {
                        row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
                    }
                    else
                    {
                        row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
                        row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

                        if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
                        {
                            row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
                        }
                    }
                }

                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
                {
                    double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

                    if (percentageCalculation < 0)
                    {
                        percentageCalculation = percentageCalculation * -1;
                    }

                    if ((Convert.ToDouble(percentageCalculation) >= 0)
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
                        && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.Blue;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                    else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
                    {
                        row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
                        Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
                        row.Cells["Percentage"].Style.Font = style;
                    }
                }
            }
        }

        private void customLabel1_Click(object sender, EventArgs e)
        {

        }

        private void CartPackersForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
        
        private void CartPackersForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        //private void RunRFIDThreadForHangerBar()
        //{
        //    if (!this.readingRFIDHangerBar)
        //    {
        //        //validation Added by Ravi K on 22nd July 2013 to Avoid the 
        //        //repetitive message due to unavailability of the port name
        //        //under settings.
        //        if (this.isPortConfigured)
        //        {
        //            // Get port name
        //            this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
        //                Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
        //                , true);

        //            //BackgroundWorker 
        //            if (bwReadRFID_CartIDHangerBar != null)
        //            {
        //                bwReadRFID_CartIDHangerBar.WorkerSupportsCancellation = true;
        //                bwReadRFID_CartIDHangerBar.CancelAsync();
        //                bwReadRFID_CartIDHangerBar.Dispose();
        //            }

        //            bwReadRFID_CartIDHangerBar = new BackgroundWorker();
        //            bwReadRFID_CartIDHangerBar.DoWork += new DoWorkEventHandler(bwReadRFID_CartIDHangerBar_DoWork);
        //            bwReadRFID_CartIDHangerBar.RunWorkerCompleted +=
        //                new RunWorkerCompletedEventHandler(bwReadRFID_CartID_RunWorkerCompleted);
        //            bwReadRFID_CartID.RunWorkerAsync();
        //        }
        //    }
        //}

        //void bwReadRFID_CartIDHangerBar_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        //Added by Ravi K on 08th Aug 2013 to stop the background Worker process when port is not configured.
        //        if (isPortConfigured)
        //        {
        //            rfidPortHangerBar = BL.SystemSettings.SystemSettingsSelectValue(
        //                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

        //            if (!string.IsNullOrEmpty(rfidPortHangerBar))
        //            {
        //                do
        //                {
                            
        //                        this.rfidData_CartIDHangerBar = this.ReadRFIDHangerBar();
        //                        this.txtHangerBarcode.Text = this.rfidData_CartIDHangerBar;
                            
                            
        //                } while
        //                    ((this.isOpenedHangerBar)
        //                    && (string.IsNullOrEmpty(this.rfidData_CartIDHangerBar))
        //                    && (!this.readingRFIDHangerBar)
        //                    && (this.btnPause.Text == "II &Pause"));
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        //void bwReadScaleWtHangerBar_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        this.RunRFIDThreadForHangerBar();
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}

        //private string ReadRFIDHangerBar()
        //{
        //    this.readingRFID = true;
        //    //this.isCartManuanlyEntered = true;
        //    rfidData_CartID = "";

        //    // Start - While providing new build comment following code
        //    //this.isCartManuanlyEntered = false;
        //    //rfidData_CartID = "0103C7EFAB";
        //    //rfidData_CartID = "0103C5D0E1";
        //    //rfidData_CartID = "0104DB9B25";
        //    //rfidData_CartID = "0103963578";
        //    //rfidData_CartID = "0103C5D58C";
        //    //rfidData_CartID = "0103C5DE02";
        //    //rfidData_CartID = "0104DB3F92";
        //    //rfidData_CartID = "0104DB9815";
        //    //rfidData_CartID = "0103C5D475";
        //    //rfidData_CartID = "0103C5E19F";
        //    //rfidData_CartID = "0104DB6CD1";
        //    //rfidData_CartID = "0103C5E19F";
        //    //rfidData_CartID = "0104DB6CD1";
        //    //rfidData_CartID = "0103951FFF";
        //    //rfidData_CartID = "0103951FFE";
        //    //rfidData_CartID = "1300483462";
        //    // End - While providing new build comment following code

        //    if (!string.IsNullOrEmpty(rfidPort))
        //    {
        //        try
        //        {
        //            if (serialPortRFID_CartID != null)
        //            {
        //                if (serialPortRFID_CartID.IsOpen)
        //                {
        //                    serialPortRFID_CartID.Close();
        //                }
        //            }

        //            serialPortRFID_CartID = new SerialPort(rfidPort, 9600, Parity.None, 8);

        //            if (!serialPortRFID_CartID.IsOpen)
        //            {
        //                serialPortRFID_CartID.Open();
        //                rfidData_CartIDHangerBar = serialPortRFID_CartID.ReadLine();
        //            }
        //            else
        //            {
        //                serialPortRFID_CartID.Close();
        //                serialPortRFID_CartID.Open();
        //                rfidData_CartIDHangerBar = serialPortRFID_CartID.ReadLine();
        //            }

        //            this.isCartManuanlyEntered = false;
        //        }
        //        catch (Exception ex)
        //        {
        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //        }
        //        finally
        //        {
        //            serialPortRFID_CartID.Close();
        //            serialPortRFID_CartID.Dispose();
        //        }
        //    }
        //    else
        //    {
        //        //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
        //        //status for the system running TCIS.               
        //        bool isRFIDAvailable = false;

        //        List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
        //        BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

        //        if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
        //        {
        //            isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
        //        }

        //        if (!isRFIDAvailable)
        //        {
        //            //if (MessageBox.Show("This PC Does NOT have a RFID Capability",
        //            //    "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        //            //{
        //            this.isPortConfigured = false;
        //            //}
        //        }
        //    }

        //    this.readingRFID = false;

        //    return rfidData_CartID;
        //}

        private void customButton1_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdSelectHangerBar_Click(object sender, EventArgs e)
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.HangerBar
                , this.menuName, 1);

            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.txtHangerBarcode.Text = objSelectForm.DisplayMember.ToString();
                this.txtHangerId.Text = objSelectForm.ValueMember.ToString();
            }

        }


        //void bwReadRFID_CartIDHangerBar_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        this.CancelRFIDThreadHangerBar();
        //        this.PerformAfterGettingRFIDCodeHangerBar(sender, e, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}

        //private void CancelRFIDThreadHangerBar()
        //{
        //    try
        //    {
        //        if (bwReadRFID_CartIDHangerBar != null)
        //        {
        //            if (this.bwReadRFID_CartIDHangerBar.IsBusy)
        //            {
        //                bwReadRFID_CartIDHangerBar.WorkerSupportsCancellation = true;
        //                bwReadRFID_CartIDHangerBar.CancelAsync();
        //                bwReadRFID_CartIDHangerBar.Dispose();
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    finally
        //    {
        //        this.serialPortRFID_CartID.Close();
        //        this.serialPortRFID_CartID.Dispose();
        //        GC.Collect();
        //    }
        //}


        //private void PerformAfterGettingRFIDCodeHangerBar(object sender, EventArgs e, bool flag)
        //{
        //    try
        //    {
        //        if ((!string.IsNullOrEmpty(this.rfidData_CartID))
        //            && (this.rfidData_CartIDHangerBar != this.preservedRfidDataHangerBar))
        //        {

        //            string data = this.rfidData_CartIDHangerBar.TrimEnd('\r');

        //            txtHangerId.Text = data; 

        //            //this.transponderCode = data;

        //            //this.lblRFIDCode1.Text = data;


        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        private void txtHangerId_TextChanged(object sender, EventArgs e)
        {
            
        }

        private bool CheckHangerBarExists()
        {
            //bool flag = false;

            string hangerId = txtHangerBarcode.Text.Trim();

            bool isHangerExists = BL.Cart.CheckHangerIdIdIsExists(hangerId);

            return isHangerExists;
        }

        private bool IsHangerBarIdManifested()
        {
            string hangerId = txtHangerBarcode.Text.Trim();

            bool isHangerInPendingManifest = BL.Cart.CheckHangerIdIsPendingManifest(hangerId);

            return isHangerInPendingManifest;
        }

        private bool validateHangerBarId()
        {
            bool isValid = true;
            string hangerId = txtHangerBarcode.Text.Trim();

            bool isHangerExists = BL.Cart.CheckHangerIdIdIsExists(hangerId);

            if (isHangerExists)
            {
                //this.chkPortableHangerBar.Enabled = false;
                //this.txtHangerBarcode.Enabled = false;
                bool isHangerInPendingManifest = BL.Cart.CheckHangerIdIsPendingManifest(hangerId);

                if (isHangerInPendingManifest)
                {
                    isValid = false;
                    MessageBox.Show("This hanger is pending for manifest");
                    //this.txtHangerBarcode.Text = "";
                }

            }
            else{

                isValid = false;
                MessageBox.Show("This hanger barcode is not available");
                //this.txtHangerBarcode.Text = "";
            }

            return isValid;

        }

        private bool IsHangerBarIdValid()
        {
            bool flag = false;
            if (((this.txtHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.txtHangerBarcode.Text))
                 && (!(this.txtHangerBarcode.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
                if (scanCode.IsMatch(this.txtHangerBarcode.Text))
                {
                    flag = true;
                }
                else
                {
               //     MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
               //        MessageBoxButtons.OK, MessageBoxIcon.Error);
               //     this.txtHangerBarcode.Text = string.Empty;
               //     errorProvider.SetError(this.txtHangerBarcode,
               //"Please enter a Valid Barcode Value");
               //     this.txtHangerBarcode.Select();
                    flag = false;
                }
            }

            return flag;
        }


            

        private void txtHangerBarcode_Leave(object sender, EventArgs e)
        {
            //lblHangerWeight.Text = "";

            if (IsHangerBarIdValid())
            {
                if (!this.CheckHangerBarExists())
                {
                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 180
                   , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                   , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateHangerBarForm(OperationEnum.Create);
                        this.AcceptHangerBarcodeIfValid();
                    }
                    else
                    {
                        this.txtHangerBarcode.Text = string.Empty;
                        this.txtHangerBarcode.ForeColor = Color.Black;
                        this.isHangerBarManuanlyEntered = true;
                        this.txtHangerBarcode.Select();
                        this.EnableButtons(false);
                    }

                    Cursor.Position = new Point(635, 595);
                    this.txtHangerBarcode.Select();

                    //StringBuilder sb = new StringBuilder();
                    //MessageBoxButtons buttons = MessageBoxButtons.OK;
                    //string message = "Hanger bar "+txtHangerBarcode.Text + " does not exist.";
                    //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                    //if (result == DialogResult.OK)
                    //{
                    //    this.chkPortableHangerBar.Enabled = true;
                    //    this.txtHangerBarcode.Enabled = true;
                    //}
                    //else
                    //{
                    //    this.chkPortableHangerBar.Enabled = true;
                    //    this.txtHangerBarcode.Enabled = true;

                    //}

                }
                else
                {
                    if (IsHangerBarIdManifested())
                    {
                        //StringBuilder sb = new StringBuilder();
                        //MessageBoxButtons buttons = MessageBoxButtons.OK;
                        //string message = "This Hanger ID is pending for manifest!!";
                        //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        //if (result == DialogResult.OK)
                        //{
                        //    this.chkPortableHangerBar.Enabled = true;
                        //    this.txtHangerBarcode.Enabled = true;
                        //}
                        //else
                        //{
                        //    this.chkPortableHangerBar.Enabled = true;
                        //    this.txtHangerBarcode.Enabled = true;

                        //}

                        MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel,MessageBoxIcon.Warning);
                        this.chkPortableHangerBar.Enabled = true;
                        this.txtHangerBarcode.Enabled = true;
                        this.txtHangerBarcode.Select();
                    }
                    else
                    {
                        if (!this.isHangerWeightAddedinCart)
                        {

                            this.AcceptHangerBarcodeIfValid();
                            ////this.chkPortableHangerBar.Enabled = false;
                            //this.txtHangerBarcode.Enabled = false;
                            //this.EnableButtons(true);
                            ////umesh:  adding the logic to increase cart tare weight by hanger weight

                            //iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

                            //lblHangerWeight.Text = "(+ " + iPortableHangerWt + " lbs. hanger bar)";

                            //this.isHangerWeightAddedinCart = true;
                            //using (TextWriter tw = new StreamWriter(slogPath, true))
                            //{
                            //    if (chkPortableHangerBar.Checked)
                            //    {
                            //        //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
                            //        if (this.dgvItemsList.RowCount == 1)
                            //        {
                            //            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                            //            lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //            lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //            tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
                            //        }
                            //        else
                            //        {
                            //            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                            //            lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //            lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //            ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
                            //            //this.iPrevGrossWt += iPortableHangerWt;
                            //            //this.preserveredGrossWt += iPortableHangerWt;
                            //            //this.grossWeight += iPortableHangerWt;
                            //            //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //            //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
                            //        }
                            //    }
                            //    else
                            //    {
                            //        if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
                            //        {
                            //            if (VC.ToInt32(lblTareNumber.Text) != 0)
                            //            {
                            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
                            //                this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
                            //                lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //                lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //        }
                            //        else
                            //        {
                            //            if (bRowDelete)
                            //            {
                            //                this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
                            //                this.preserveredGrossWt = this.iPrevGrossWt;
                            //                this.grossWeight = this.iPrevGrossWt;
                            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //            else
                            //            {
                            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
                            //                this.iPrevGrossWt -= iPortableHangerWt;
                            //                this.preserveredGrossWt -= iPortableHangerWt;
                            //                this.grossWeight -= iPortableHangerWt;
                            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //        }
                            //    }
                            //}

                           
                        }
                      

                        //this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                        //this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                    }

                }

            }
            else
            {
                if (String.IsNullOrEmpty(txtHangerBarcode.Text))
                {
                    errorProvider.SetError(this.txtHangerBarcode,
                "Please enter a Valid Barcode Value");
                    this.txtHangerBarcode.Select();
                }
                else
                {
                    MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                    this.txtHangerBarcode.Text = string.Empty;
                    errorProvider.SetError(this.txtHangerBarcode,
               "Please enter a Valid Barcode Value");
                    this.txtHangerBarcode.Select();

                }

            }

            //if (isHangerCheckboxChecked)
            //{
            //    CheckAllValidationsOfHangerBarcode();
            //}

           // if (IsHangerBarIdValid())
           // {
           //     if (!this.CheckHangerBarExists())
           //     {
           //         ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
           //        , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
           //        , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
           //         objMessageForm.TopMost = true;
           //         objMessageForm.ShowDialog();

           //         this.drResult = objMessageForm.DrResult;

           //         if (this.drResult == System.Windows.Forms.DialogResult.OK)
           //         {
           //             this.CallCreateHangerBarForm(OperationEnum.Create);
           //         }
           //         else
           //         {
           //             this.txtHangerBarcode.Text = string.Empty;
           //             this.txtHangerBarcode.ForeColor = Color.Black;
           //             this.isHangerBarManuanlyEntered = true;
           //             this.txtHangerBarcode.Select();
           //             this.EnableButtons(false);
           //         }

           //         Cursor.Position = new Point(635, 595);
           //         this.txtHangerBarcode.Select();

           //         //StringBuilder sb = new StringBuilder();
           //         //MessageBoxButtons buttons = MessageBoxButtons.OK;
           //         //string message = "Hanger bar "+txtHangerBarcode.Text + " does not exist.";
           //         //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
           //         //if (result == DialogResult.OK)
           //         //{
           //         //    this.chkPortableHangerBar.Enabled = true;
           //         //    this.txtHangerBarcode.Enabled = true;
           //         //}
           //         //else
           //         //{
           //         //    this.chkPortableHangerBar.Enabled = true;
           //         //    this.txtHangerBarcode.Enabled = true;

           //         //}

           //     }
           //     else
           //     {
           //         if (IsHangerBarIdManifested())
           //         {
           //             StringBuilder sb = new StringBuilder();
           //             MessageBoxButtons buttons = MessageBoxButtons.OK;
           //             string message = "This Hanger ID is pending for manifest!!";
           //             DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
           //             if (result == DialogResult.OK)
           //             {
           //                 this.chkPortableHangerBar.Enabled = true;
           //                 this.txtHangerBarcode.Enabled = true;
           //             }
           //             else
           //             {
           //                 this.chkPortableHangerBar.Enabled = true;
           //                 this.txtHangerBarcode.Enabled = true;

           //             }
           //             this.txtHangerBarcode.Select();

           //         }
           //         else
           //         {
           //             //this.chkPortableHangerBar.Enabled = false;
           //             this.txtHangerBarcode.Enabled = false;
           //             this.EnableButtons(true);
           //             //umesh:  adding the logic to increase cart tare weight by hanger weight

           //             iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

           //             lblHangerWeight.Text = "(+ "+iPortableHangerWt+" lbs. hanger bar)";

           //             using (TextWriter tw = new StreamWriter(slogPath, true))
           //             {
           //                 if (chkPortableHangerBar.Checked)
           //                 {
           //                     //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
           //                     if (this.dgvItemsList.RowCount == 1)
           //                     {
           //                         this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
           //                         lblTareNumber.Text = Convert.ToString(this.tareWeight);
           //                         lblTareWt.Text = Convert.ToString(this.tareWeight);
           //                         tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
           //                     }
           //                     else
           //                     {
           //                         this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
           //                         lblTareNumber.Text = Convert.ToString(this.tareWeight);
           //                         lblTareWt.Text = Convert.ToString(this.tareWeight);
           //                         ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
           //                         //this.iPrevGrossWt += iPortableHangerWt;
           //                         //this.preserveredGrossWt += iPortableHangerWt;
           //                         //this.grossWeight += iPortableHangerWt;
           //                         //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
           //                         //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
           //                     }
           //                 }
           //                 else
           //                 {
           //                     if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
           //                     {
           //                         if (VC.ToInt32(lblTareNumber.Text) != 0)
           //                         {
           //                             //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
           //                             this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
           //                             lblTareNumber.Text = Convert.ToString(this.tareWeight);
           //                             lblTareWt.Text = Convert.ToString(this.tareWeight);
           //                             tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
           //                         }
           //                     }
           //                     else
           //                     {
           //                         if (bRowDelete)
           //                         {
           //                             this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
           //                             this.preserveredGrossWt = this.iPrevGrossWt;
           //                             this.grossWeight = this.iPrevGrossWt;
           //                             lblGrossNumber.Text = Convert.ToString(this.grossWeight);
           //                             tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
           //                         }
           //                         else
           //                         {
           //                             //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
           //                             this.iPrevGrossWt -= iPortableHangerWt;
           //                             this.preserveredGrossWt -= iPortableHangerWt;
           //                             this.grossWeight -= iPortableHangerWt;
           //                             lblGrossNumber.Text = Convert.ToString(this.grossWeight);
           //                             tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
           //                         }
           //                     }
           //                 }
           //             }

           //             //this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
           //             //this.lblTareWt.Text = Convert.ToString(this.tareWeight);
           //         }

           //     }

           // }
           // else
           // {
           //     MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
           //            MessageBoxButtons.OK, MessageBoxIcon.Error);
           //     this.txtHangerBarcode.Text = string.Empty;
           //     errorProvider.SetError(this.txtHangerBarcode,
           //"Please enter a Valid Barcode Value");
           //     this.txtHangerBarcode.Select();
           // }

            //Added by Umesh on 29/01/2024 for handling validation

        }

        //private bool CheckAllValidationsOfHangerBarcode()
        //{
        //    bool isValid = false;
        //    lblHangerWeight.Text = "";

        //    if (IsHangerBarIdValid())
        //    {
        //        if (!this.CheckHangerBarExists())
        //        {
        //            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        //           , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
        //           , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
        //            objMessageForm.TopMost = true;
        //            objMessageForm.ShowDialog();

        //            this.drResult = objMessageForm.DrResult;

        //            if (this.drResult == System.Windows.Forms.DialogResult.OK)
        //            {
        //                this.CallCreateHangerBarForm(OperationEnum.Create);
        //            }
        //            else
        //            {
        //                this.txtHangerBarcode.Text = string.Empty;
        //                this.txtHangerBarcode.ForeColor = Color.Black;
        //                this.isHangerBarManuanlyEntered = true;
        //                this.txtHangerBarcode.Select();
        //                this.EnableButtons(false);
        //            }

        //            Cursor.Position = new Point(635, 595);
        //            this.txtHangerBarcode.Select();

        //            //StringBuilder sb = new StringBuilder();
        //            //MessageBoxButtons buttons = MessageBoxButtons.OK;
        //            //string message = "Hanger bar "+txtHangerBarcode.Text + " does not exist.";
        //            //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
        //            //if (result == DialogResult.OK)
        //            //{
        //            //    this.chkPortableHangerBar.Enabled = true;
        //            //    this.txtHangerBarcode.Enabled = true;
        //            //}
        //            //else
        //            //{
        //            //    this.chkPortableHangerBar.Enabled = true;
        //            //    this.txtHangerBarcode.Enabled = true;

        //            //}

        //        }
        //        else
        //        {
        //            if (IsHangerBarIdManifested())
        //            {
        //                StringBuilder sb = new StringBuilder();
        //                MessageBoxButtons buttons = MessageBoxButtons.OK;
        //                string message = "This Hanger ID is pending for manifest!!";
        //                DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
        //                if (result == DialogResult.OK)
        //                {
        //                    this.chkPortableHangerBar.Enabled = true;
        //                    this.txtHangerBarcode.Enabled = true;
        //                }
        //                else
        //                {
        //                    this.chkPortableHangerBar.Enabled = true;
        //                    this.txtHangerBarcode.Enabled = true;

        //                }
        //                this.txtHangerBarcode.Select();
        //            }
        //            else
        //            {
        //                //this.chkPortableHangerBar.Enabled = false;
        //                this.txtHangerBarcode.Enabled = false;
        //                this.EnableButtons(true);
        //                //umesh:  adding the logic to increase cart tare weight by hanger weight

        //                iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

        //                lblHangerWeight.Text = "(+ " + iPortableHangerWt + " lbs. hanger bar)";

        //                using (TextWriter tw = new StreamWriter(slogPath, true))
        //                {
        //                    if (chkPortableHangerBar.Checked)
        //                    {
        //                        //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
        //                        if (this.dgvItemsList.RowCount == 1)
        //                        {
        //                            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
        //                            lblTareNumber.Text = Convert.ToString(this.tareWeight);
        //                            lblTareWt.Text = Convert.ToString(this.tareWeight);
        //                            tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
        //                        }
        //                        else
        //                        {
        //                            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
        //                            lblTareNumber.Text = Convert.ToString(this.tareWeight);
        //                            lblTareWt.Text = Convert.ToString(this.tareWeight);
        //                            ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
        //                            //this.iPrevGrossWt += iPortableHangerWt;
        //                            //this.preserveredGrossWt += iPortableHangerWt;
        //                            //this.grossWeight += iPortableHangerWt;
        //                            //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
        //                            //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
        //                        {
        //                            if (VC.ToInt32(lblTareNumber.Text) != 0)
        //                            {
        //                                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
        //                                this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
        //                                lblTareNumber.Text = Convert.ToString(this.tareWeight);
        //                                lblTareWt.Text = Convert.ToString(this.tareWeight);
        //                                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (bRowDelete)
        //                            {
        //                                this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
        //                                this.preserveredGrossWt = this.iPrevGrossWt;
        //                                this.grossWeight = this.iPrevGrossWt;
        //                                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
        //                                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
        //                            }
        //                            else
        //                            {
        //                                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
        //                                this.iPrevGrossWt -= iPortableHangerWt;
        //                                this.preserveredGrossWt -= iPortableHangerWt;
        //                                this.grossWeight -= iPortableHangerWt;
        //                                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
        //                                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
        //                            }
        //                        }
        //                    }
        //                }

        //                //this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
        //                //this.lblTareWt.Text = Convert.ToString(this.tareWeight);
        //                isValid =  true;
        //            }

        //        }

        //    }
        //    else
        //    {
        //        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
        //               MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        this.txtHangerBarcode.Text = string.Empty;
        //        errorProvider.SetError(this.txtHangerBarcode,
        //   "Please enter a Valid Barcode Value");
        //        this.txtHangerBarcode.Select();
                
        //    }
        //    return isValid;
        //}


        private bool IsItemsNetWeightMatchingWithLabel()
        {
            bool flag = false;

            Decimal NetweightSumOfAllItems = 0;
            Decimal NetWtFromLabel = VC.ToDecimal(this.lblNetNumber.Text.ToString());
            foreach (DataGridViewRow dgvRowNetWt in this.dgvItemsList.Rows)
            {
                NetweightSumOfAllItems = NetweightSumOfAllItems + VC.ToDecimal(dgvRowNetWt.Cells["NetWeight1"].Value);
            }

            if (NetweightSumOfAllItems != NetWtFromLabel)
            {
                this.InsertErrorlog(this.objOutgoingCleanLinenItem.OutgoingCleanNumber
, " Netweight value missmatch, Neight wt from sum-" + NetweightSumOfAllItems + " and Net weight from label-" + NetWtFromLabel);

            }


            return flag;
        }
        private void txtHangerBarcode_Enter(object sender, EventArgs e)
        {
            //if (!this.validateHangerBarId())
            //{
            //    this.chkPortableHangerBar.Enabled = true;
            //    this.txtHangerBarcode.Enabled = true;
            //}
            //else
            //{
            //    this.chkPortableHangerBar.Enabled = false;
            //    this.txtHangerBarcode.Enabled = false;

            //    //umesh:  adding the logic to increase cart tare weight by hanger weight

            //    using (TextWriter tw = new StreamWriter(slogPath, true))
            //    {
            //        if (chkPortableHangerBar.Checked)
            //        {
            //            //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
            //            if (this.dgvItemsList.RowCount == 1)
            //            {
            //                this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
            //                lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //                lblTareWt.Text = Convert.ToString(this.tareWeight);
            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
            //            }
            //            else
            //            {
            //                this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
            //                lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //                lblTareWt.Text = Convert.ToString(this.tareWeight);
            //                ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
            //                //this.iPrevGrossWt += iPortableHangerWt;
            //                //this.preserveredGrossWt += iPortableHangerWt;
            //                //this.grossWeight += iPortableHangerWt;
            //                //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //                //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
            //            }
            //        }
            //        else
            //        {
            //            if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
            //            {
            //                if (VC.ToInt32(lblTareNumber.Text) != 0)
            //                {
            //                    //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
            //                    this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
            //                    lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //                    lblTareWt.Text = Convert.ToString(this.tareWeight);
            //                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //                }
            //            }
            //            else
            //            {
            //                if (bRowDelete)
            //                {
            //                    this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
            //                    this.preserveredGrossWt = this.iPrevGrossWt;
            //                    this.grossWeight = this.iPrevGrossWt;
            //                    lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //                }
            //                else
            //                {
            //                    //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
            //                    this.iPrevGrossWt -= iPortableHangerWt;
            //                    this.preserveredGrossWt -= iPortableHangerWt;
            //                    this.grossWeight -= iPortableHangerWt;
            //                    lblGrossNumber.Text = Convert.ToString(this.grossWeight);
            //                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            //                }
            //            }
            //        }
            //    }

            //    //this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
            //    //this.lblTareWt.Text = Convert.ToString(this.tareWeight);
            //}
        }

        private void txtHangerBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(this.txtHangerBarcode.Text))
            {
                if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                {

                    if (IsHangerBarIdValid())
                    {
                        if (!this.CheckHangerBarExists())
                        {
                            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                    , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                    , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                            objMessageForm.TopMost = true;
                            objMessageForm.ShowDialog();

                            this.drResult = objMessageForm.DrResult;

                            if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            {
                                this.CallCreateHangerBarForm(OperationEnum.Create);

                                //if (!this.isHangerWeightAddedinCart)
                                //{
                                    AcceptHangerBarcodeIfValid();
                                //}
                                //if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                                //{
                                //    iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

                                //    lblHangerWeight.Text = "(+ " + iPortableHangerWt + " lbs. hanger bar)";

                                //}

                            }
                            else
                            {
                                this.txtHangerBarcode.Text = string.Empty;
                                this.txtHangerBarcode.ForeColor = Color.Black;
                                this.isHangerBarManuanlyEntered = true;
                                this.txtHangerBarcode.Select();
                                this.EnableButtons(false);
                            }

                            Cursor.Position = new Point(635, 595);
                            this.txtHangerBarcode.Select();

                        }

                        else if (IsHangerBarIdManifested())
                        {
                            //StringBuilder sb = new StringBuilder();
                            //MessageBoxButtons buttons = MessageBoxButtons.OK;
                            //string message = "This Hanger ID is pending for manifest!!";
                            DialogResult result = MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                            if (result == DialogResult.OK)
                            {
                                this.txtHangerBarcode.Focus();
                                this.chkPortableHangerBar.Enabled = true;
                                this.txtHangerBarcode.Enabled = true;
                            }
                            else
                            {
                                this.chkPortableHangerBar.Enabled = true;
                                this.txtHangerBarcode.Enabled = true;

                            }
                        }
                        else
                        {

                            if (!this.isHangerWeightAddedinCart)
                            {
                                AcceptHangerBarcodeIfValid();
                            }

                            //if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                            //{
                            //    iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

                            //    lblHangerWeight.Text = "(+ " + iPortableHangerWt + " lbs. hanger bar)";

                            //}
                        }


                    }
                    else
                    {
                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                       MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        this.txtHangerBarcode.Text = string.Empty;
                        errorProvider.SetError(this.txtHangerBarcode,
                   "Please enter a Valid Barcode Value");
                        this.txtHangerBarcode.Select();
                    }

                 //   if (((this.txtHangerBarcode.Text != " ") || string.IsNullOrEmpty(this.txtHangerBarcode.Text))
                 //&& (!(this.txtHangerBarcode.Text.Length < 5)))
                 //   {
                 //       Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
                 //       if (scanCode.IsMatch(this.txtHangerBarcode.Text))
                 //       {
                           
                 //       }
                 //       else
                 //       {
                 //           MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                 //              MessageBoxButtons.OK, MessageBoxIcon.Error);
                 //           this.txtHangerBarcode.Text = string.Empty;
                 //           errorProvider.SetError(this.txtHangerBarcode,
                 //      "Please enter a Valid Barcode Value");
                 //           this.txtHangerBarcode.Select();
                 //       }
                 //   }

                    
                     //validateHangerBarId();
                   //  barcodeExists = BL.Cart.CheckHangerIdIdIsExists(
                   //this.txtBarcode.Text.Trim());
                    //if (CartIdValid(this.txtCartID.Text.Trim()))
                    //{

                    //}
                }
                else
                {

                }
            }
        }

        private void txtHangerBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Control.ModifierKeys == Keys.None)
            {
                // No modifier keys were pressed, indicating keyboard input
                //MessageBox.Show("Filled with keyboard input.");
                this.isHangerBarManuanlyEntered = true;
            }
            else
            {
                // Modifier keys were pressed, indicating programmatic input
                //MessageBox.Show("Filled programmatically.");
                this.isHangerBarManuanlyEntered = false;
            }

            if (e.KeyChar == 13)
                e.Handled = true;
        }

        private void txtHangerBarcode_TextChanged(object sender, EventArgs e)
        {
            this.isHangerWeightAddedinCart = false;
            this.errorProvider.SetError(this.txtHangerBarcode, string.Empty);

            if (!String.IsNullOrEmpty(this.txtHangerBarcode.Text))
            {
                AcceptHangerBarcodeIfValid();
            }

            if (this.txtHangerBarcode.Text.Length > 4)
            {
                if (IsHangerBarIdValid())
                {
                    if (this.CheckHangerBarExists())
                    {
                        if (!IsHangerBarIdManifested())
                        {

                        }
                        else
                        {
                            MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                            this.chkPortableHangerBar.Enabled = true;
                            this.txtHangerBarcode.Enabled = true;
                            this.txtHangerBarcode.Select();
                        }
                    }
                    else
                    {
                        ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 152
                  , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                  , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.CallCreateHangerBarForm(OperationEnum.Create);
                            this.AcceptHangerBarcodeIfValid();
                        }
                        else
                        {
                            this.txtHangerBarcode.Text = string.Empty;
                            this.txtHangerBarcode.ForeColor = Color.Black;
                            this.isHangerBarManuanlyEntered = true;
                            this.txtHangerBarcode.Select();
                            this.EnableButtons(false);
                        }

                        Cursor.Position = new Point(635, 595);
                        this.txtHangerBarcode.Select();
                    }
                }
                else
                {
                   
                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                               MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        this.txtHangerBarcode.Text = string.Empty;
                        errorProvider.SetError(this.txtHangerBarcode,
                   "Please enter a Valid Barcode Value");
                        this.txtHangerBarcode.Select();

                   
                }


            }


        }

        #region functions for scanning the hanger barcode

        /// <summary>
        /// Created By: Umesh W.     Date:27th Jan 2024
        /// Remarks: for scanning the hanger barcode.
        /// </summary>
        private void RunRFIDThread_forHangerBarcode()
        {
            InsertEventlog("readingRFID_HangerBarcode value" + readingRFID_HangerBarcode);
            if (!this.readingRFID_HangerBarcode)
            {
                //validation Added by Ravi K on 22nd July 2013 to Avoid the 
                //repetitive message due to unavailability of the port name
                //under settings.
                //if (this.isPortConfigured)
                //{
                    // Get port name
                    this.rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    InsertEventlog("this.rfidPort_HangerBarcode" + this.rfidPort_HangerBarcode);
                    //BackgroundWorker 
                    if (bwReadRFID_HangerBarcode != null)
                    {
                        bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_HangerBarcode.CancelAsync();
                        bwReadRFID_HangerBarcode.Dispose();
                    }

                    bwReadRFID_HangerBarcode = new BackgroundWorker();
                    bwReadRFID_HangerBarcode.DoWork += new DoWorkEventHandler(bwReadRFID_HangerBarcode_DoWork);
                    bwReadRFID_HangerBarcode.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bwReadRFID_HangerBarcode_RunWorkerCompleted);
                    bwReadRFID_HangerBarcode.RunWorkerAsync();
                //}
            }
            else
            {
                this.rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                       , true);

                InsertEventlog("this.rfidPort_HangerBarcode" + this.rfidPort_HangerBarcode);

                //BackgroundWorker 
                if (bwReadRFID_HangerBarcode != null)
                {
                    bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                    bwReadRFID_HangerBarcode.CancelAsync();
                    bwReadRFID_HangerBarcode.Dispose();
                }

                bwReadRFID_HangerBarcode = new BackgroundWorker();
                bwReadRFID_HangerBarcode.DoWork += new DoWorkEventHandler(bwReadRFID_HangerBarcode_DoWork);
                bwReadRFID_HangerBarcode.RunWorkerCompleted +=
                    new RunWorkerCompletedEventHandler(bwReadRFID_HangerBarcode_RunWorkerCompleted);
                bwReadRFID_HangerBarcode.RunWorkerAsync();
            }
        }

        /// <summary>
        /// Generated new event to start reading RFID of hanger bar
        /// Created By  : Umesh W.    Date : 28-Jan-24
        /// Remarks: Added if condition to Check the RFId Port Configured
        ///          and the if the RFID Port is not null.
        /// </summary>
        void bwReadRFID_HangerBarcode_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Added by Ravi K on 08th Aug 2013 tto stop the background Worker process when port is not configured.
                //if (isPortConfigured)
                //{
                    rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    InsertEventlog("rfidPort_HangerBarcode" + rfidPort_HangerBarcode);

                    if (!string.IsNullOrEmpty(rfidPort_HangerBarcode))
                    {
                        do
                        {

                            this.rfidData_HangerBarcode = this.ReadRFID_HangerBarcode();

                            InsertEventlog("this.rfidData_HangerBarcode" + this.rfidData_HangerBarcode);
                            //if (this.isHangerBarManuanlyEntered)
                            //{
                            //    //if (!isWeightManualyEntered)
                            //    //{
                            //        //if (!readingWeight_CartID)
                            //        //{
                            //        //    this.CancelRFIDThread();
                            //        //    this.grossWeight = this.GetScaleWeight();
                            //        //}
                            //    //}

                            //    //if (this.grossWeight == 0)
                            //    //{
                            //    //    this.rfidData_CartID = this.ReadRFID();
                            //    //}
                            //    //Written by Ravi K on 29th Aug 2013 to cancel RFID Thread
                            //    //as per the reflection of Comm. Failure when CP is Opened 
                            //    //through CS - New.
                            //    if (this.grossWeight == 0)
                            //    {
                            //        this.rfidData_CartID = this.ReadRFID();
                            //    }
                            //    //else
                            //    //{
                            //    //    this.CancelRFIDThread();
                            //    //    return;
                            //    //}
                            //}
                            //else
                            //{
                            //    this.rfidData_CartID = this.ReadRFID();
                            //}

                        } while
                            ((this.isOpened_HangerBarcode)
                            && (this.isHangerBarManuanlyEntered)
                            && (string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                            && (!this.readingRFID_HangerBarcode)
                            && (this.btnPause.Text == "II &Pause"));
                    }
                //}
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "bwReadRFID_HangerBarcode_DoWork");
            }
        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Ravi K        Date : 22nd July 2013
        /// Mod Reason  : Changed the Message Box to Confirmation Box 
        ///               to allow the user to confirm and avoid the 
        ///               repetitive display of the message box  requesting the 
        ///               port name configuration.
        /// </summary>  
        private string ReadRFID_HangerBarcode()
        {
            this.readingRFID_HangerBarcode = true;
            //this.isCartManuanlyEntered = true;
            rfidData_HangerBarcode = "";

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData_CartID = "0103C7EFAB";
            //rfidData_CartID = "0103C5D0E1";
            //rfidData_CartID = "0104DB9B25";
            //rfidData_CartID = "0103963578";
            //rfidData_CartID = "0103C5D58C";
            //rfidData_CartID = "0103C5DE02";
            //rfidData_CartID = "0104DB3F92";
            //rfidData_CartID = "0104DB9815";
            //rfidData_CartID = "0103C5D475";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103951FFF";
            //rfidData_CartID = "0103951FFE";
            //rfidData_CartID = "1300483462";
            //rfidData_HangerBarcode = "B1234";
            // End - While providing new build comment following code

            InsertEventlog("rfidPort_HangerBarcode" + rfidPort_HangerBarcode);
            if (!string.IsNullOrEmpty(rfidPort_HangerBarcode))
            {
                try
                {
                    if (serialPortRFID_HangerBarcode != null)
                    {
                        //commented by umesh for manual testing on 18/01/2024
                        if (serialPortRFID_HangerBarcode.IsOpen)
                        {
                            serialPortRFID_HangerBarcode.Close();
                        }
                    }

                    serialPortRFID_HangerBarcode = new SerialPort(rfidPort_HangerBarcode, 9600, Parity.None, 8);

                    InsertEventlog("serialPortRFID_HangerBarcode" + serialPortRFID_HangerBarcode);

                    //commented by umesh on 28/01/2024 for testing maually
                    if (!serialPortRFID_HangerBarcode.IsOpen)
                    {
                        InsertEventlog("if (!serialPortRFID_HangerBarcode.IsOpen)");
                        serialPortRFID_HangerBarcode.Open();
                        rfidData_HangerBarcode = serialPortRFID_HangerBarcode.ReadLine();
                    }
                    else
                    {
                        serialPortRFID_HangerBarcode.Close();
                        serialPortRFID_HangerBarcode.Open();
                        rfidData_HangerBarcode = serialPortRFID_HangerBarcode.ReadLine();
                        InsertEventlog("rfidData_HangerBarcode" + rfidData_HangerBarcode);
                    }

                    this.isHangerBarManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, "ReadRFID_HangerBarcode");
                }
                finally
                {
                    //commented by umesh on 28/01/2024 for testing manually
                    InsertEventlog("finally block");
                    serialPortRFID_HangerBarcode.Close();
                    serialPortRFID_HangerBarcode.Dispose();
                }
            }
            else
            {

                InsertEventlog("else condition  GetAllAllottedResourcesView");
                //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
                //status for the system running TCIS.               
                bool isRFIDAvailable = false;

                List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
                BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

                if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
                {
                    isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
                }

                if (!isRFIDAvailable)
                {
                    //if (MessageBox.Show("This PC Does NOT have a RFID Capability",
                    //    "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    //{
                    this.isPortConfigured = false;
                    //}
                }
            }

            this.readingRFID_HangerBarcode = false;

            return rfidData_HangerBarcode;
        }

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Umesh W.    Date : 28-Jan-2024
        /// </summary>
        void bwReadRFID_HangerBarcode_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                InsertEventlog("bwReadRFID_HangerBarcode_RunWorkerCompleted");
                this.CancelRFIDThread_HangerBarcode();
                this.PerformAfterGettingRFIDCode_HangerBarcode(sender, e, true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CancelRFIDThread_HangerBarcode()
        {
            try
            {
                InsertEventlog("bwReadRFID_HangerBarcode" + bwReadRFID_HangerBarcode);
                if (bwReadRFID_HangerBarcode != null)
                {
                    if (this.bwReadRFID_HangerBarcode.IsBusy)
                    {
                        bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_HangerBarcode.CancelAsync();
                        bwReadRFID_HangerBarcode.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                InsertEventlog("finally " + serialPortRFID_HangerBarcode);
                //commented by umesh on 28/01/2024 for manual testing
                this.serialPortRFID_HangerBarcode.Close();
                this.serialPortRFID_HangerBarcode.Dispose();
                GC.Collect();
            }
        }

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode_HangerBarcode(object sender, EventArgs e, bool flag)
        {
            try
            {
                InsertEventlog("PerformAfterGettingRFIDCode_HangerBarcode" + this.rfidData_HangerBarcode);
                if ((!string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                    && (this.rfidData_HangerBarcode != this.preservedRfidData_HangerBarcode))
                {

                    InsertEventlog("if condition");
                    //int humanReadableCartID = 0;
                    string hangerBrcodeValue = "";

                    string data = this.rfidData_HangerBarcode.TrimEnd('\r');

                    this.transponderCode_HangerBarcode = data;

                    this.lblHangerBarcodeText.Text = data;

                    InsertEventlog("data" + data);

                    bool isCodeValid = Classes.Common.IsTransponderCode_HangerBarcodeValid(data);

                    InsertEventlog("isCodeValid" + isCodeValid);

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckHangerIdIdIsExists(data))
                        {

                            AcceptHangerBarcodeIfValid();

                            InsertEventlog("if true CheckHangerIdIdIsExists");

                            hangerBrcodeValue = data;

                            this.InfoMessageHangerID(hangerBrcodeValue);

                            this.txtHangerBarcode.Focus();

                        }

                        else
                        {
                            MessageBox.Show("Hanger bar "+lblHangerBarcodeText.Text + " does not exist.");
                        }
                      

                       
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        //this.btnSelectCartID.Select();
                       
                        this.RunRFIDThread_forHangerBarcode();
                       
                    }
                }
                else
                {

                    InsertEventlog("else block preservedRfidData_HangerBarcode" + preservedRfidData_HangerBarcode);
                    if (!string.IsNullOrEmpty(this.preservedRfidData_HangerBarcode))
                    {
                        if (!string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                        {
                            this.txtHangerBarcode.Text = this.rfidData_HangerBarcode;
                        }

                        //if (this.dgvPendingManifest.Rows.Count > 0)
                        //{
                        //    if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
                        //        == this.rfidData_HangerBarcode)
                        //    {
                        //        MessagePopup objMessagePopup = new MessagePopup();
                        //        objMessagePopup.MessageText = "This cart was the most recent one processed.";
                        //        objMessagePopup.TimerInterval = 7000;
                        //        objMessagePopup.ShowDialog();
                        //        this.VisibleCart(false, 0, false);
                        //        this.txtCartID.Text = string.Empty;
                        //        this.txtCartID.ForeColor = Color.B0000000000000000000000000000000000000000000lack;
                        //        this.lblRFIDCode1.Text = string.Empty;
                        //        this.isCartManuanlyEntered = true;
                        //        this.rfidData_HangerBarcode = string.Empty;
                        //    }

                        //    this.RunRFIDThread_forCartId();
                        //    //Added by Ravi K on 23rd Sep 2013
                        //    //this.RunBarcodeThread();
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "PerformAfterGettingRFIDCode_HangerBarcode");
            }
        }

        /// <summary>
        /// Function calls create cart form if user want to create new cart 
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By : Ravi K        Date : 13th Aug 2013
        /// Mod Reason  : Added if condition to validate the user credentials for 
        ///               creating a cart.
        /// </summary>        
        /// <param name="operation">To pass it to create cart form for further opeation</param>
        private void CallCreateHangerBarForm(Enums.OperationEnum operation)
        {
            HangerBarEditorForm objHangerBarEditorForm = new HangerBarEditorForm();
            objHangerBarEditorForm.HangerBarcode = txtHangerBarcode.Text;
            objHangerBarEditorForm.ShowDialog();

            this.drResult = objHangerBarEditorForm.DrResult;

            if (objHangerBarEditorForm.DrResult == System.Windows.Forms.DialogResult.OK)
             {
                 this.txtHangerBarcode.Text = VC.ToString(objHangerBarEditorForm.HangerBarcode);
                 lblHangerBarcodeText.Text = VC.ToString(objHangerBarEditorForm.HangerBarcode);
             }


            //Added by Ravi k on 26th Sep 2013
            //to validate the if the entered barcode exist's or not
            //and if not proceed the user activity to add the barcode 
            //Asset tag to the Cart.
            //if (!((this.isBarcodeExisted)) && (!(this.isTransponderKnown)))
            //{
            //    //Added by Ravi K on 17th Oct 2013 to pass the value that is 
            //    //required and not abl. to the cart being processed.
            //    if (this.isTransponderKnown)
            //    {
            //        if (Classes.Common.ValidateCartCreatingUser())
            //        {
            //            if (!cartTenThousand)
            //            {
            //                CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
            //                objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            //                objCreateCartForm.MachineReadableCartID = this.transponderCode_CartID;
            //                objCreateCartForm.ShowDialog();
            //                this.transponderCode_CartID = string.Empty;

            //                this.drResult = objCreateCartForm.DrResult;

            //                if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
            //                {
            //                    this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
            //                    this.lblCartColor.Text = objCreateCartForm.CartColor;
            //                    this.hangerBar = objCreateCartForm.HangerBar;
            //                    this.swivelQuantity = objCreateCartForm.SwivelQuantity;
            //                    this.isTransponderKnown = true;
            //                }
            //            }
            //            this.isCartCreatingUserValid = true;
            //        }
            //        else
            //        {
            //            Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
            //                "Please Consult the Owner!!!");
            //            //Added by Ravi K on 13th Aug 2013 to avoid further processing 
            //            //of carts when the user is not permitted to create the cart.
            //            this.isCartCreatingUserValid = false;
            //            this.txtCartID.Text = string.Empty;
            //        }
            //    }
            //    //Added by Ravi K on 17th Oct 2013 to pass the value that is 
            //    //required and not abl. to the cart being processed.
            //    else
            //    {
            //        this.cartIdentificationMode = Enums.CartEntryModeEnum.RFID;
            //        this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
            //        this.isBarcodeExisted = false;
            //    }
            //}
            //else if (!this.isBarcodeExisted)
            //{
            //    this.cartIdentificationMode = Enums.CartEntryModeEnum.BARCODE;
            //    this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
            //    this.isBarcodeExisted = false;
            //}
        }

        private void btnPrintLast5Ticket_Click(object sender, EventArgs e)
        {

            //ReprintForm objReprint = new ReprintForm();
            //objReprint.ShowDialog();

            ////DialogResult drResult = objReprint.DialogResult;
            ////if (this.drResult == System.Windows.Forms.DialogResult.OK)
            ////{
            //    this.outGoingCleanNumberFromReprint = objReprint.OutgoingCleanNumber;
            ////}

            //    if (!string.IsNullOrEmpty(outGoingCleanNumberFromReprint))
            //    {
            //        this.OnPrintTicketClick(3);
            //    }


        }

        private void openReprintScreen()
        {
            ReprintForm objReprint = new ReprintForm();
            objReprint.ShowDialog();

            //DialogResult drResult = objReprint.DialogResult;
            //if (this.drResult == System.Windows.Forms.DialogResult.OK)
            //{
            this.outGoingCleanNumberFromReprint = objReprint.OutgoingCleanNumber;
            //}

            if (!string.IsNullOrEmpty(outGoingCleanNumberFromReprint))
            {
                this.OnPrintTicketClick(3);
            }


        }

        private void resetHangerBarcodeControls()
        {
            lblHangerWeight.Text = "";
            //this.chkPortableHangerBar.Checked = false;
            if (VC.ToInt32(lblTareNumber.Text) > 0)
            {
                this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
                lblTareNumber.Text = Convert.ToString(this.tareWeight);
                lblTareWt.Text = Convert.ToString(this.tareWeight);

            }
            using (TextWriter tw = new StreamWriter(slogPath, true))
            {
                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
            }
        }


        private void AcceptHangerBarcodeIfValid()
        {
            if (!string.IsNullOrEmpty(txtHangerBarcode.Text))
            {
                if (IsHangerBarIdValid())
                {
                    if (this.CheckHangerBarExists())
                    {
                        if (!IsHangerBarIdManifested())
                        {

                            if(!this.isHangerWeightAddedinCart)
                            {

                                //this.chkPortableHangerBar.Enabled = false;
                                this.txtHangerBarcode.Enabled = false;
                                this.EnableButtons(true);
                                //umesh:  adding the logic to increase cart tare weight by hanger weight

                                if (!this.isHangerWeightAddedinCart)
                                {
                                    iPortableHangerWt = BL.Cart.GetSelectedHangersWeight(txtHangerBarcode.Text);

                                    lblHangerWeight.Text = "(+ " + iPortableHangerWt + " lbs. hanger bar)";


                                    this.isHangerWeightAddedinCart = true;

                                    using (TextWriter tw = new StreamWriter(slogPath, true))
                                    {
                                        if (chkPortableHangerBar.Checked)
                                        {
                                            //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
                                            if (this.dgvItemsList.RowCount == 1)
                                            {
                                                this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                                                lblTareNumber.Text = Convert.ToString(this.tareWeight);
                                                lblTareWt.Text = Convert.ToString(this.tareWeight);
                                                tw.WriteLine(GetCurrentDateTimeAndUser()  + txtHangerBarcode.Text +" " + "Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
                                            }
                                            else
                                            {
                                                this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                                                lblTareNumber.Text = Convert.ToString(this.tareWeight);
                                                lblTareWt.Text = Convert.ToString(this.tareWeight);
                                                tw.WriteLine(GetCurrentDateTimeAndUser() + txtHangerBarcode.Text + " " + "Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
                                                ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
                                                //this.iPrevGrossWt += iPortableHangerWt;
                                                //this.preserveredGrossWt += iPortableHangerWt;
                                                //this.grossWeight += iPortableHangerWt;
                                                //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                                                //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
                                            }
                                        }
                                        else
                                        {
                                            if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
                                            {
                                                if (VC.ToInt32(lblTareNumber.Text) != 0)
                                                {
                                                    //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
                                                    this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
                                                    lblTareNumber.Text = Convert.ToString(this.tareWeight);
                                                    lblTareWt.Text = Convert.ToString(this.tareWeight);
                                                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                                                }
                                            }
                                            else
                                            {
                                                if (bRowDelete)
                                                {
                                                    this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
                                                    this.preserveredGrossWt = this.iPrevGrossWt;
                                                    this.grossWeight = this.iPrevGrossWt;
                                                    lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                                                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                                                }
                                                else
                                                {
                                                    //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
                                                    this.iPrevGrossWt -= iPortableHangerWt;
                                                    this.preserveredGrossWt -= iPortableHangerWt;
                                                    this.grossWeight -= iPortableHangerWt;
                                                    lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                                                    tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                                                }
                                            }
                                        }
                                    }
                                }
                               
                            }
                           

                        }
                    }
                }

            }
            if (this.isHangerWeightAddedinCart)
            {
                if (!nextItemFlag)
                {
                    nextItemFlag = true;

                        //Added by Yogesh 7-May-2019 to get [Next Item] button programatically clicked
                        sdtmProgNextItemClick = GetCurrentDateTimeAndUser();
                        this.btnNextItem.PerformClick();
                        pendingListflag = false;                    

                }
            }

        }


        private void enableDisableButtonsBasedOnContainer(bool flag)
        {
            //this.btnNextItem.Enabled = flag;
            this.btnManualWtEntry.Enabled = flag;
        }




        private void CallDiscardItemSelectedForm_Ref()
        {
            bool scaled = false;

            UpdatePreservedBillingMethod();

            string itemIDs = GetItemIDs();

            OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm = new OutgoingCleanDiscardSelectedItemsForm(
                this.menuName, this.customerID, this.divisionID, itemIDs, this.isBagButtonClicked);

            HandleBagButtonClicked();

            SetValidationParameters(objOutgoingCleanSelectItemsForm);

            objOutgoingCleanSelectItemsForm.DgvItemListCounter_GrossWtValidation = this.dgvItemsList.Rows.Count;

            SetBillingMethod(objOutgoingCleanSelectItemsForm);

            bool flagShowForm = SetFlagAndValidateTrackedItems(objOutgoingCleanSelectItemsForm);

            if (!flagShowForm)
            {
                ShowNoLinenItemsMessage();
                return;
            }

            ProcessSelectedItemForm(objOutgoingCleanSelectItemsForm, ref scaled);

            SetPhysicalCountEnteredTime();

            UpdateControlsStateBasedOnItemCount();

            DisplayItemGridColumnsByBillingMethod();

            UpdateTrackedItemsAndProcessStatus(objOutgoingCleanSelectItemsForm);

            HandlePhysicalCountEntryMode(ref scaled, objOutgoingCleanSelectItemsForm);
        }

        private void UpdatePreservedBillingMethod()
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.preservedBillingMethod = Convert.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
            }
            else
            {
                UpdatePreservedBillingMethodWhenNoItems();
            }
        }

        private void UpdatePreservedBillingMethodWhenNoItems()
        {
            if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID) && (this.preserverdHumanReadableCartID != 0))
            {
                this.preserverdHumanReadableCartID = 0;
                this.newBillingMethod = 0;
            }

            this.preservedBillingMethod = this.newBillingMethod;
        }

        private void HandleBagButtonClicked()
        {
            if (Convert.ToInt32(this.humanReadableCartID) > 0)
            {
                this.isBagButtonClicked = false;
            }
        }

        private void SetValidationParameters(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            objOutgoingCleanSelectItemsForm.GrossWeight_GrossWtValidation = VC.ToDecimal(this.lblGrossNumber.Text);
            objOutgoingCleanSelectItemsForm.TareWeight_GrossWtValidation = VC.ToDecimal(this.lblTareNumber.Text);
            objOutgoingCleanSelectItemsForm.MaxCartwt_GrossWtValidation = this.dCustomerCartMaxWt;
            this.prevNetWeight = CalculatePrevNetWeight();
        }

        private int CalculatePrevNetWeight()
        {
            int prevNetWeight = 0;
            foreach (DataGridViewRow dgvItemListRowWeight in this.dgvItemsList.Rows)
            {
                if (!dgvItemListRowWeight.Selected && !string.IsNullOrEmpty(VC.ToString(dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value)))
                {
                    if (!String.IsNullOrEmpty(VC.ToString(dgvItemListRowWeight.Cells["NetWeight1"].Value)))
                    {
                        prevNetWeight += VC.ToInt32(dgvItemListRowWeight.Cells["NetWeight1"].Value);
                    }
                }
            }
            return prevNetWeight + VC.ToInt32(this.lblTareNumber.Text);
        }

        private void SetBillingMethod(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.preservedBillingMethod;
            }
            else
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.newBillingMethod;
            }
        }

        private bool SetFlagAndValidateTrackedItems(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            bool flagShowForm = false;
            if (this.transactionEnum == TransactionTypeEnum.TrackedItem && !string.IsNullOrEmpty(trackedLinenItemID))
            {
                this.GetTrackedItemDetails(this.trackedLinenItemID.Replace("','", "/"));

                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    objOutgoingCleanSelectItemsForm.LinenItemID = VC.ToInt32(this.dtTrackedLinenItemDetail.Rows[0]["LinenItemID"]);
                    objOutgoingCleanSelectItemsForm.LinenItemName = VC.ToString(this.dtTrackedLinenItemDetail.Rows[0]["Name"]);
                    flagShowForm = true;
                }
            }
            else
            {
                flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList(this.isDiscardItem);
            }
            return flagShowForm;
        }

        private void ProcessSelectedItemForm(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm, ref bool scaled)
        {
            if (objOutgoingCleanSelectItemsForm.ShowDialog() == DialogResult.OK)
            {
                // Logic for processing selected item
                // ...
            }
            else
            {
                // Logic when dialog result is not OK
                // ...
            }
        }

        private void ShowNoLinenItemsMessage()
        {
            Classes.Common.ShowMessage("No Linen Items to select");
        }

        private void SetPhysicalCountEnteredTime()
        {
            dtmPhysicalCountEntered = GetCurrentDateTimeAndUser();
        }

        private void UpdateControlsStateBasedOnItemCount()
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                // Logic for updating controls state when items count > 0
                // ...
            }
            else
            {
                // Logic for updating controls state when items count == 0
                // ...
            }
        }

        private void DisplayItemGridColumnsByBillingMethod()
        {
            // Logic for displaying item grid columns based on billing method
            // ...
        }

        private void UpdateTrackedItemsAndProcessStatus(OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            if (objOutgoingCleanSelectItemsForm.DrResult == DialogResult.OK)
            {
                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
                {
                    this.UpdateTrackedItemsToProcessStatus(this.dtTrackedLinenItemDetail);
                    this.OnNextItemClick();
                }
            }
        }

        private void HandlePhysicalCountEntryMode(ref bool scaled, OutgoingCleanDiscardSelectedItemsForm objOutgoingCleanSelectItemsForm)
        {
            if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
            {
                this.grossWeight = objOutgoingCleanSelectItemsForm.GrossWt;
                this.CallManualWeightCalculationFromDiscardTypes();
            }
        }




        #endregion

        private void timerApplicationTimeOut_Tick(object sender, EventArgs e)
        {

        }

      

    }
}

#region commented code
///// <summary>
//        /// Function gets item ids presently exists in the grid,
//        /// passes these ids to item selection form.
//        /// New form opens for selecting items for outgoing,
//        /// sets selected item into datagridview.
//        /// This function can not splitted in multiple parts, as logically it is not possible.
//        /// Created By  : Suvarna S.    Date : 01-Apr-2012
//        /// Modified By : Ravi K        Date : 07th Mar 2014
//        /// Mod Reason  : Added the functional implementations required 
//        ///               for Tracked items to be processed thru CP after scanning in the 
//        ///               Tracked Items Scan Activity Form.
//        /// </summary>
//        private void OnNextItemClick()
//        {
//            bool scaled = false;


//            if (this.isDiscardItem)
//            {

//            }
//            else
//            {

//            }
//            if (this.dgvItemsList.Rows.Count > 0)
//            {
//                this.preservedBillingMethod = Convert.ToInt32(
//                    this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
//            }
//            else
//            {
//                if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID)
//                    && (this.preserverdHumanReadableCartID != 0))
//                {
//                    this.preserverdHumanReadableCartID = 0;
//                    this.newBillingMethod = 0;
//                }

//                this.preservedBillingMethod = this.newBillingMethod;
//            }

//            string itemIDs = GetItemIDs();

//            //Added by umesh on 16/02/2023

//            //OutgoingCleanDiscardSelectedItems objOutgoingCleanSelectItemsForm =
//            //   new OutgoingCleanDiscardSelectedItems(this.menuName
//            //   , this.customerID, this.divisionID, itemIDs);


//            OutgoingCleanSelectItemsForm objOutgoingCleanSelectItemsForm = new OutgoingCleanSelectItemsForm(this.menuName, this.customerID, this.divisionID, itemIDs);         

//            if (this.dgvItemsList.Rows.Count > 0)
//            {
//                objOutgoingCleanSelectItemsForm.BillingMethod = this.preservedBillingMethod;
//            }
//            else
//            {
//                objOutgoingCleanSelectItemsForm.BillingMethod = this.newBillingMethod;
//            } 

//            //Start by Ravi K on 06th Mar 2014.
//            //below if conditionis included by Ravi K on 06th Mar 2014 to accomodate the 
//            //Tracked Items Item Id's, Item Name and physical counts in the grid.
//            bool flagShowForm = false;

//            if (this.transactionEnum == TransactionTypeEnum.TrackedItem)
//            {
//                //Added validation by ravi k on 06th Mar 2014 to avoid the functionality to 
//                //execute when the trackedLinenItem List is empty.
//                if (!string.IsNullOrEmpty(trackedLinenItemID))
//                {
//                    this.GetTrackedItemDetails(this.trackedLinenItemID.Replace("','", "/"));

//                    if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
//                    {
//                        objOutgoingCleanSelectItemsForm.LinenItemID = VC.ToInt32(this.dtTrackedLinenItemDetail.Rows[0]["LinenItemID"]);
//                        objOutgoingCleanSelectItemsForm.LinenItemName = VC.ToString(this.dtTrackedLinenItemDetail.Rows[0]["Name"]);
//                        flagShowForm = true;
//                    }
//                    else
//                    {
//                        return;
//                    }
//                }
//                else
//                {
//                    return;
//                }
//            }
//            else
//            {
//                //Modified by Ravi K on 09th Jan 2014 to fill the ContractedItems on the basis of 
//                //the Discards or Normal categories.
//                flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList(this.isDiscardItem);
//            }

//            if (flagShowForm)
//            {

//                this.physicalCountEntryMode = 0;

//                //Added by Ravi K on 07th Mar 2014 to avoid the display of the Item selection
//                //form in case of the item being processed is Tracked Item.
//                if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
//                {
//                    //Added by Ravi K on 09th Jan 2014 to Identify if the Processed Item is a Discard Item.
//                    this.physicalCountValue = 0;
//                    objOutgoingCleanSelectItemsForm.isDiscards = this.isDiscardItem;
//                    objOutgoingCleanSelectItemsForm.ShowDialog();

//                    this.drResult = objOutgoingCleanSelectItemsForm.DrResult;
//                }
//                //Written by Ravi K on 07th Mar 2014 to assign the drResult value to the 
//                //objOutgoingCleanSelectItemsForm dialog result to allow the execution to 
//                //forward to filling the dbview in CP form by Ravi K on 07th Mar 2014.
//                else
//                {
//                    objOutgoingCleanSelectItemsForm.DrResult = this.drResult;
//                }

//                if (this.drResult == System.Windows.Forms.DialogResult.OK)
//                {
//                    this.isWeightEntered = false;
//                    pendingListflag = false;
//                    //Added by Ravi K on 07th Mar 2014 to avoid the considering the ItemID 
//                    //from outgoingclean item selection form in case the item being processed is Tracked Item.


//                    if (this.transactionEnum != TransactionTypeEnum.TrackedItem)
//                    {
//                        this.linenItemID = objOutgoingCleanSelectItemsForm.LinenItemID;
//                        this.linenItemName = objOutgoingCleanSelectItemsForm.LinenItemName;

//                        //Added by Ravi K on 2nd Jan 2014 to capture the physical Entry Mode from the Item Selection Form.
//                        this.physicalCountValue = objOutgoingCleanSelectItemsForm.PhysicalCount;
//                        //this.GrossWt = objOutgoingCleanSelectItemsForm.GrossWt;
                        
//                        //Added by yogesh to get the date and time of selected item
//                        this.sdtmNextItemclick = GetCurrentDateTimeAndUser();
//                    }


//                    if (objOutgoingCleanSelectItemsForm.DiscardMode == "WearOut")
//                    {
//                        this.physicalCountEntryMode = 1;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Abused")
//                    {
//                        this.physicalCountEntryMode = 2;
//                    }
//                    else if ((objOutgoingCleanSelectItemsForm.DiscardMode == "CartPacker")
//                        || (String.IsNullOrEmpty(objOutgoingCleanSelectItemsForm.DiscardMode)))
//                    {
//                        this.physicalCountEntryMode = 3;
//                    }

//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "EmptyCart")
//                    {
//                        this.PerformInsert(true);
//                        this.DisableButtons();

//                        Cursor.Position = new Point(635, 595);
//                        return;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelDamage")
//                    {
//                        this.physicalCountEntryMode = 5;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "LaundryDamage")
//                    {
//                        this.physicalCountEntryMode = 4;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "HotelProperty")
//                    {
//                        this.physicalCountEntryMode = 7;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "GuestProperty")
//                    {
//                        this.physicalCountEntryMode = 6;
//                    }
//                    else if (objOutgoingCleanSelectItemsForm.DiscardMode == "Trash")
//                    {
//                        this.physicalCountEntryMode = 8;
//                    }

//                    if (this.dgvItemsList.Rows.Count > 0)
//                    {
//                        if (VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
//                            Cells["Scaled"].Value) == 0)
//                        {
//                            this.preservedBillingMethod =
//                                Convert.ToInt32(
//                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
//                                Cells["BillMethod"].Value);

//                            this.preservedProcessCharge =
//                                Convert.ToDecimal(
//                                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
//                                Cells["ProcessCharge"].Value);
//                        }
//                        else
//                        {
//                            scaled = true;

//                            if (this.dgvItemsList.Rows.Count > 1)
//                            {
//                                if ((VC.ToInt32(this.dgvItemsList.Rows
//                                    [this.dgvItemsList.Rows.Count - 2].Cells["ItemID"].Value) != 0))
//                                {
//                                    if (VC.ToInt32(this.dgvItemsList.Rows
//                                        [this.dgvItemsList.Rows.Count - 2].Cells["Scaled"].Value) == 0)
//                                    {
//                                        this.preservedBillingMethod =
//                                           Convert.ToInt32(
//                                           this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
//                                           Cells["BillMethod"].Value);

//                                        this.preservedProcessCharge =
//                                            Convert.ToDecimal(
//                                            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 2].
//                                            Cells["ProcessCharge"].Value);
//                                    }
//                                    else
//                                    {
//                                        scaled = true;
//                                    }
//                                }
//                                else
//                                {
//                                    this.scaleClickFlag = true;
//                                }
//                            }
//                            else
//                            {
//                                this.preservedBillingMethod = 0;
//                                this.preservedProcessCharge = 0;
//                            }
//                        }
//                    }
//                    else
//                    {
//                        this.preservedBillingMethod = 0;
//                        this.preservedProcessCharge = 0;
//                    }
//                }
//                else
//                {
//                    this.preservedBillingMethod = 0;
//                    this.preservedProcessCharge = 0;
//                    this.EnableButtons(false);
//                    this.btnNextItem.Enabled = true;
//                    this.btnCancel.Enabled = true;
//                    this.btnNextCart.Enabled = true;
//                    this.btnDiscards.Enabled = true;
//                    this.btnTrackedItems.Enabled = true;
//                    this.chkPortableHangerBar.Enabled = false; //Added by Yogesh Gugale 12-June-2019 to validate to add the hanger bar wt
//                    if (this.btnDiscards.BackColor == Color.LightGray)
//                    {
//                        this.btnDiscards.BackColor = Color.Black;
//                        this.btnDiscards.ForeColor = Color.LightYellow;
//                    }

//                    this.btnNextCart.Select();

//                }

//                if (objOutgoingCleanSelectItemsForm.DrResult ==
//                    DialogResult.OK)
//                {
//                    if (objOutgoingCleanSelectItemsForm.LinenItemID != 0)
//                    {
//                        if (this.physicalCountEntryMode == 6 || this.physicalCountEntryMode == 7 || this.physicalCountEntryMode == 8)
//                        {

//                            //this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt / objOutgoingCleanSelectItemsForm.PhysicalCount;
//                            this.avgClPcWeight = objOutgoingCleanSelectItemsForm.GrossWt;
//                        }
//                        else
//                        {
//                            this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
//                           (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
//                        }
//                        this.billingMethod = BL.LinenItemsExpected.GetBillingMethod
//                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
                       
//                        this.perLBProcessCharge = BL.LinenItemsExpected.GetPerLBProcessCharge
//                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);

//                        if (this.dgvItemsList.Rows.Count == 0)
//                        {
//                            if (this.NextItem(objOutgoingCleanSelectItemsForm))
//                            {
//                                this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
//                            }
//                        }
//                        else if (this.billingMethod == 0)
//                        {
//                            if ((this.billingMethod == this.preservedBillingMethod)
//                                || (this.scaleClickFlag) || (scaled))
//                            {
//                                if ((this.perLBProcessCharge == this.preservedProcessCharge)
//                                    || (this.scaleClickFlag) || (scaled))
//                                {
//                                    this.scaleClickFlag = false;

//                                    if (this.NextItem(objOutgoingCleanSelectItemsForm))
//                                    {
//                                        this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
//                                    }

//                                    this.preservedProcessCharge = this.perLBProcessCharge;
//                                    this.preservedBillingMethod = this.billingMethod;
//                                }
//                                else
//                                {
//                                    //Commented by Ravi K on 16th Apr 2014
//                                    //this.InsertEventlog("The selected item is billed " +
//                                    //    "at a different rate. " +
//                                    //    "Weigh the cart prior to changing to this item.");

//                                    Classes.Common.ShowMessage("The selected item is billed " +
//                                        "at a different rate. " +
//                                        "Weigh the cart prior to changing to this item.");
//                                }
//                            }
//                            else
//                            {
//                                //Commented by Ravi K on 16th Apr 2014
//                                //this.InsertEventlog("The selected item uses a different " +
//                                //    "billing method. The cart must be weighed prior to " +
//                                //    "changing to this item");

//                                Classes.Common.ShowMessage("The selected item uses a different " +
//                                    "billing method. The cart must be weighed prior to " +
//                                    "changing to this item");
//                            }
//                        }
//                        else
//                        {
//                            if ((this.billingMethod == this.preservedBillingMethod)
//                                || (this.scaleClickFlag) || (scaled))
//                            {
//                                this.scaleClickFlag = false;

//                                if (this.NextItem(objOutgoingCleanSelectItemsForm))
//                                {
//                                    this.newBillingMethod = BL.LinenItemsExpected.GetBillingMethod(this.customerID, this.linenItemID);
//                                }
//                            }
//                            else
//                            {
//                                //Commented by Ravi K on 16th Apr 2014
//                                //this.InsertEventlog(
//                                //    "The selected item uses a different billing method. " +
//                                //"The cart must be weighed prior to changing to this item");

//                                Classes.Common.ShowMessage(
//                                    "The selected item uses a different billing method. " +
//                                "The cart must be weighed prior to changing to this item");
//                            }
//                        }
//                    }
//                }
//                else
//                {
//                    if (this.dgvItemsList.Rows.Count > 0)
//                    {
//                        if (((VC.ToInt32(this.dgvItemsList.
//                            Rows[this.dgvItemsList.Rows.Count - 1].Cells["ItemID"].Value) != 0))
//                            && (!this.scaleClickFlag))
//                        {
//                            this.scaleClickFlag = false;
//                        }
//                        else
//                        {
//                            this.scaleClickFlag = true;
//                        }
//                    }
//                }
//            }
//            else
//            {
//                Classes.Common.ShowMessage("No Linen Items to select");
//            }

//            //Added by yogesh To get the physical count entered time 
//            dtmPhysicalCountEntered = GetCurrentDateTimeAndUser();

//            //End by Ravi K on 06th Mar 2014
//            if (this.dgvItemsList.Rows.Count > 0)
//            {
//                this.EnableDisableControlsIfCountGreaterThanZero();
//            }
//            else
//            {
//                this.EnableDisableSelectButtons(true);
//                this.btnClose.Enabled = true;
//                this.btnNextCart.Enabled = true;
//                //this.btnPrintTicket.Enabled = true;
//                this.btnNextCart.Select();
//            }

//            //Written By Ravi K on 19th Aug 2013 to Avoid the Display of the Percentage 
//            //Difference and Calculated Weight 
//            //columns when the Billing Method is by Weight
//            this.DisplayItemGridColumnsbyBillingMethod();

//            //Added by Ravi K on 07th Mar 2014 to Pickup the TrackedItem Reference number
//            //to update the status of the Toprocess flag to avoid the repetitive Pickup's of the 
//            //items from the db due to the fields like LinenItemid's being common for the items
//            //being processed.
//            if (objOutgoingCleanSelectItemsForm.DrResult == DialogResult.OK)
//            {
//                if ((this.dtTrackedLinenItemDetail != null) && (this.dtTrackedLinenItemDetail.Rows.Count > 0))
//                {
//                    this.UpdateTrackedItemsToProcessStatus(this.dtTrackedLinenItemDetail);
//                    this.OnNextItemClick();
//                }
//            }
//        }

//

//




#endregion



//1. HB checkbox in item list - Done. need to test for hanger barcode scan
//2.  programmatically press enter to move along as soon as the format is proper
//3) change (+5 lbs. hanger bar) to (+5 lbs. hanger bar)
//4) As soon as the HB has been identified, programmatically reopen the item pick list
//5) As soon as i clicked [Next Cart], this error appeared.
//6) In SR\Carts, don't allow users to identify a cart until they've set up the particulars of the pick-up.  The obvious benefit is when the timer expires, the pick-up can be saved properly
//7) don't start the timer until all the particulars have been set up and the user has been cleared to process carts










