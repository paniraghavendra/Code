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
using System.Data.Objects;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// OutgoingCleanNewWithLinenTypeForm.cs - File name : This class file is the code behind file 
    /// for OutgoingCleanNewWithLinenTypeForm, which is used to perform Outgoing Clean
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

    public partial class OutgoingCleanNewWithLinenTypeForm : Form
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
        private int primaryCustID = 0;
        private string primayCustName = string.Empty;
        private bool cartNotExistingFlag = false;
        private bool nextItemFlag = false;
        private int linenItemID;
        private string linenItemName;
        private bool hangerBar;
        private int swivelQuantity;
        private int humanReadableCartID;
        private int preserverdHumanReadableCartID = 0;
        private string machineReadableCartID = string.Empty;
        private string cartColor = string.Empty;
        private long idleCounter = 0;
        private bool messageFlag = false;
        private string transponderCode = string.Empty;
        private bool isTransponderKnown;
        private bool isCartManuanlyEntered = true;
        private int newBillingMethod = 0;
        private int perservedNewBillingMethod = 0;
        private int tempNetWeight = 0;
        private bool pendingListflag = false;
        private bool cartTenThousand = false;
        private int preserveredGrossWt = 0;
        private int grossWeightOfCartContentChange = 0;
        private bool editCartContents = false;
        private bool dmIsClicked = false;

        // Start Code - 11-April-2012
        private BackgroundWorker bwReadRFID;
        private BackgroundWorker bwReadScaleWt;
        private bool isOpened = false;
        private bool readingRFID = false;
        private bool readingWeight = false;
        private string rfidPort = string.Empty;
        private string rfidData = string.Empty;
        private string preservedRfidData = string.Empty;
        private SerialPort serialPortRFID = new SerialPort();
        private SerialPort serialPortScale = new SerialPort();

        private int intCntr = 0;
        private bool isWeightManualyEntered = false;
        // End Code - 11-April-2012 

        private int linenTypeID = 1;
        private string linenType = string.Empty;
        private bool isManifestedCartDeleted = false;
        private bool isOnFormLoad = false;
        private bool isCallCreateCart = false;
        OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight;
        private bool isPortConfigured = true;
        private bool isCartCreatingUserValid = false;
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

        #endregion Public Properties

        #region Constructors

        public OutgoingCleanNewWithLinenTypeForm()
        {
            InitializeComponent();
        }

        public OutgoingCleanNewWithLinenTypeForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;

            ////// Hook into the ApplicationIdle event 
            ////Classes.ApplicationIdleTimer.ApplicationIdle += new ApplicationIdleTimer.ApplicationIdleEventHandler(this.App_Idle);
            //////customLabel3.Text = count.ToString();
            ////// Also hook into the Application.Idle event, for comparison
            ////Application.Idle += new System.EventHandler(this.Idle_Count);
            ////// Start the timer
            ////this.timerApplicationTimeOut.Start();
        }

        //////private void Idle_Count(object sender, System.EventArgs e)
        //////{
        //////    idleCounter++;
        //////}

        //////private void App_Idle(ApplicationIdleTimer.ApplicationIdleEventArgs e)
        //////{
        //////    if (e.IdleDuration.TotalMinutes > 10)
        //////    {
        //////        if (!messageFlag)
        //////        {
        //////            messageFlag = true;
        //////            MessageBox.Show("New login required");

        //////            foreach (Process p in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
        //////            {
        //////                try
        //////                {
        //////                    p.Kill();
        //////                    //p.WaitForExit(); // possibly with a timeout
        //////                }
        //////                catch (Win32Exception winException)
        //////                {
        //////                    // process was terminating or can't be terminated - deal with it
        //////                }
        //////                catch (InvalidOperationException invalidException)
        //////                {
        //////                    // process has already exited - might be able to let this one go
        //////                }
        //////            }

        //////            Application.Restart();
        //////        }
        //////    }
        //////}

        #endregion Constructors

        #region General Functions

        public void ResolveCodeSmellIssue()
        {
            if(this.primaryCustID >0 || this.idleCounter >0 || this.messageFlag || this.perservedNewBillingMethod >0 ||
                this.isManifestedCartDeleted || this.isOnFormLoad) { }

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
            this.btnCancel.Enabled = enabilityFlag;
            this.btnNoCart.Enabled = enabilityFlag;
        }

        /// <summary>
        /// Function performs next item click action if billing method is count.
        /// Created By  : Suvarna S.    Date : 14-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objOutgoingCleanSelectItemsForm"></param>
        /// <param name="objQuantity"></param>
        private void PerformNextItemIfBillingMethodCount(OutgoingCleanSelectItemsForm
            objOutgoingCleanSelectItemsForm, OutgoingCleanItemQuantityForm objQuantity)
        {
            this.dgvItemsList.Rows.Add();
            DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;
            dgvRow.Cells["Qty"].Value = objOutgoingCleanSelectItemsForm.Quantity;

            if (this.billingMethod == 1)
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }

            dgvRow.Cells["NetWeight1"].Value = string.Empty;
            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

            this.quantity = objQuantity.Quantity;
            this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
                (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
            this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);

            DataGridViewRow dgvRow1 = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

            dgvRow1.Cells["Qty"].Value = this.quantity;
            dgvRow1.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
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

            dgvRow.Cells["Item"].Value = objOutgoingCleanSelectItemsForm.LinenItemName;
            dgvRow.Cells["Qty"].Value = string.Empty;

            if ((this.billingMethod == 1) && (objOutgoingCleanSelectItemsForm.Weight != 0))
            {
                dgvRow.Cells["txtCalculated"].Value = "C";
            }

            dgvRow.Cells["NetWeight1"].Value = string.Empty;
            dgvRow.Cells["ItemID"].Value = objOutgoingCleanSelectItemsForm.LinenItemID;
            dgvRow.Cells["AvgClPcWeight1"].Value = this.avgClPcWeight;
            dgvRow.Cells["BillMethod"].Value = this.billingMethod;
            dgvRow.Cells["ProcessCharge"].Value = this.perLBProcessCharge;

            this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;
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

            if (this.billingMethod == 1)
            {
                OutgoingCleanItemQuantityForm objQuantity = new OutgoingCleanItemQuantityForm();
                objQuantity.ItemName = objOutgoingCleanSelectItemsForm.LinenItemName;
                objQuantity.ShowDialog();

                if (objQuantity.DrResult == DialogResult.OK)
                {
                    this.PerformNextItemIfBillingMethodCount(objOutgoingCleanSelectItemsForm
                        , objQuantity);

                    Cursor.Position = new Point(350, 670);

                    validate = true;
                }
            }
            else
            {
                this.PerformNextItemIfBillingMethodWeigth(objOutgoingCleanSelectItemsForm);

                validate = true;
            }

            return validate;
        }

        /// <summary>
        /// Function returns items ids available in the datagridview.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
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
            this.btnNoCart.Enabled = enabilityFlag;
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
        }

        /// <summary>
        /// Function gets item ids presently exists in the grid,
        /// passes these ids to item selection form.
        /// New form opens for selecting items for outgoing,
        /// sets selected item into datagridview.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnNextItemClick()
        {
            bool scaled = false;

            //if ((Convert.ToInt32(this.txtCartID.Text.Trim()) != this.preserverdHumanReadableCartID)
            //    && (this.preserverdHumanReadableCartID != 0))
            //{
            //    this.preserverdHumanReadableCartID = 0;
            //    this.newBillingMethod = 0;
            //}

            //this.preservedBillingMethod = this.newBillingMethod;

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

            OutgoingCleanSelectItemsForm objOutgoingCleanSelectItemsForm =
                new OutgoingCleanSelectItemsForm(this.menuName
                , this.customerID, this.divisionID, itemIDs,true);

            if (this.dgvItemsList.Rows.Count > 0)
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.preservedBillingMethod;
            }
            else
            {
                objOutgoingCleanSelectItemsForm.BillingMethod = this.newBillingMethod;
            }

            //Commented by Ravi K as this function was added a parameter to distinguish between the 
            //Discards and Normal Items in the Item Selection form.
            //bool flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList();
            //bool flagShowForm = objOutgoingCleanSelectItemsForm.FillContractedItemList();
            bool flagShowForm = true;

            if (flagShowForm)
            {
                objOutgoingCleanSelectItemsForm.ShowDialog();

                this.drResult = objOutgoingCleanSelectItemsForm.DrResult;

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    pendingListflag = false;
                    this.linenItemID = objOutgoingCleanSelectItemsForm.LinenItemID;
                    this.linenItemName = objOutgoingCleanSelectItemsForm.LinenItemName;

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
                    this.btnNextCart.Enabled = true;
                    this.btnNextCart.Select();
                }

                if (objOutgoingCleanSelectItemsForm.DrResult ==
                    DialogResult.OK)
                {
                    if (objOutgoingCleanSelectItemsForm.LinenItemID != 0)
                    {
                        this.billingMethod = BL.LinenItemsExpected.GetBillingMethod
                            (this.customerID, objOutgoingCleanSelectItemsForm.LinenItemID);
                        this.avgClPcWeight = BL.LinenItemsExpected.GetAvgClPCWeight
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
                                    this.InsertEventlog("The selected item is billed " +
                                        "at a different rate. " +
                                        "Weigh the cart prior to changing to this item.");

                                    Classes.Common.ShowMessage("The selected item is billed " +
                                        "at a different rate. " +
                                        "Weigh the cart prior to changing to this item.");
                                }
                            }
                            else
                            {
                                this.InsertEventlog("The selected item uses a different " +
                                    "billing method. The cart must be weighed prior to " +
                                    "changing to this item");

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
                                this.InsertEventlog(
                                    "The selected item uses a different billing method. " +
                                "The cart must be weighed prior to changing to this item");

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

            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.EnableDisableControlsIfCountGreaterThanZero();
            }
            else
            {
                this.EnableDisableSelectButtons(true);
                this.btnClose.Enabled = true;
                this.btnNextCart.Enabled = true;
                this.btnNextCart.Select();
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
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By : Ravi K        Date : 30th Apr 2013
        /// Mod Reason  : Added Validation to warn the weighmaster to 
        ///               Re Process the cart when the Cart being 
        ///               Processed has a zero in gross.
        /// </summary>
        private void SetValues(bool netWtFlag)
        {
            this.objOutgoingClean = new Entities.OutgoingClean();
            this.objOutgoingClean.OutgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
            this.outgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber;
            this.objOutgoingClean.LinenTypeID = this.linenTypeID;
            this.objOutgoingClean.CustomerID = this.customerID;
            this.objOutgoingClean.CustomerDivisionID = this.divisionID;
            this.objOutgoingClean.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            this.objOutgoingClean.MachineReadableCartID = string.Empty;
            this.objOutgoingClean.CartsCompleted = VC.ToInt32(0);

            //Added Validation fro Grossweight Zero by Ravi K on 30th Apr 2013
            //Added a foreach Loop to Add up the Gross and Net Weights for Correction in 
            //Calculation discrepancy Identified as on 06th Aug 2013.
            //foreach (DataRow dgvItemsRow in dgvItemsList.Rows)
            //{
            //    if (Convert.ToDecimal(dgvItemsRow["wt"]) != 0)
            //    {
            //        this.objOutgoingClean.GrossWeight += VC.ToDecimal(dgvItemsRow["wt"]);
            //    }

            if (Convert.ToDecimal(this.lblGrossNumber.Text) != 0)
            {
                this.objOutgoingClean.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);
            }
            else
            {
                //Classes.Common.ShowMessage("Attn: Weighmaster:  " + this.linenItemName + "'s Gross Weight is Zero(0)" +
                //        ".\nItems cannot have zero Gross weight.\n Please Re-Process the Cart.  ");
                //written by Ravi K on 15th May 2013 to make the gross weight=tareweight to process empty carts
                this.objOutgoingClean.GrossWeight = VC.ToDecimal(this.lblTareNumber.Text);
                //this.lblGrossNumber.Text = VC.ToString(this.objOutgoingClean.GrossWeight);
                //return;
            }
            if (netWtFlag)
            {
                this.objOutgoingClean.NetWeight = VC.ToDecimal(this.lblNetNumber.Text);
            }
            else
            {
                this.objOutgoingClean.NetWeight = 0;
            }
            //}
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

            this.objOutgoingClean.CCTNumber = BL.OutgoingClean.GetNextCCTNumber();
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
        /// Modified By : Ravi K        Date : 15th Apr 2013
        /// Mod Reason  : Commented the AMPM Parameter to avoid future inserts for AMPM
        /// </summary>
        private void PerformInsert(bool netWtFlag)
        {
            tempNetWeight = 0;

            this.SetValues(netWtFlag);

            // Entry in Outgoing Clean
            if (Convert.ToDecimal(this.lblGrossNumber.Text) != 0)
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
                        if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                            && (this.txtCartID.Text.Trim() != "0"))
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
                                this.objOutgoingCleanLinenItem.Quanity = VC.ToInt32(dgvRow.Cells["Qty"].Value);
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
                                this.objOutgoingCleanLinenItem.NetWeight = 0;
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

                            this.objOutgoingCleanLinenItem.AmPm = string.Empty;
                            //if (DateTime.Now.Hour > 12)
                            //{
                            //    this.objOutgoingCleanLinenItem.AmPm = "PM";
                            //}
                            //else
                            //{
                            //    this.objOutgoingCleanLinenItem.AmPm = "AM";
                            //}

                            // Entry in Outgoing Clean Item  and Event log
                            BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                            this.outgoingCleanLinenItemID =
                                objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);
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
                                this.objOutgoingCleanLinenItem.NetWeight = VC.ToInt32(dgvRow.Cells["NetWeight1"].Value);// -tempNetWeight;
                                this.tempNetWeight = this.tempNetWeight + VC.ToInt32(this.objOutgoingCleanLinenItem.NetWeight - tempNetWeight);
                            }
                            else
                            {
                                this.objOutgoingCleanLinenItem.SubtotalAmount = 0;
                            }

                            this.objOutgoingCleanLinenItem.DatetimeProcessed = DateTime.Now;
                            this.objOutgoingCleanLinenItem.Date = DateTime.Now.Date;
                            this.objOutgoingCleanLinenItem.Hrs = DateTime.Now.Hour;
                            this.objOutgoingCleanLinenItem.Mins = DateTime.Now.Minute;

                            //Written by Ravi K on 15th May 2013
                            this.objOutgoingCleanLinenItem.AmPm = string.Empty;
                            //if (DateTime.Now.Hour > 12)
                            //{
                            //    this.objOutgoingCleanLinenItem.AmPm = "PM";
                            //}
                            //else
                            //{
                            //    this.objOutgoingCleanLinenItem.AmPm = "AM";
                            //}

                            // Entry in Outgoing Clean Item  and Event log
                            BL.OutgoingClean objBLOutgoingCleanItems = new BL.OutgoingClean();
                            this.outgoingCleanLinenItemID =
                                objBLOutgoingCleanItems.OutgoingCleanLinenItemsInsert
                                (this.objOutgoingCleanLinenItem, this.outgoingCleanNumber);

                            subItemID++;
                        }
                    }
                }

                //this.PrintCCT();
                // Next outgoing clean cart setting
                this.NextCartSettings();
                this.PrintCCT();
            }
            else
            {
                Classes.Common.ShowMessage("Attn: Weighmaster:  " + this.linenItemName + "'s Gross Weight is Zero(0)" +
                        ".\nItems cannot have zero Gross weight.\n Please Re-Process the Cart.  ");
                return;
            }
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
            this.btnCancel.Enabled = false;
            this.btnNoCart.Enabled = true;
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
                " Tare wt. - " + this.lblTareNumber.Text.Trim() + " " +
                " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color - " + this.lblCartColor.Text.Trim() + " " +
                " Item ID - " + this.linenItemID + " " +
                " Item Name - " + this.linenItemName;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function will perform insert if the gross wt is zero
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformInsertIfGrossWtIsZero()
        {
            this.drResult = MessageBox.Show(
                                          "        This cart is being shipped empty", string.Empty
                                          , MessageBoxButtons.OKCancel);

            if (this.drResult == DialogResult.OK)
            {
                this.PerformInsert(true);
                this.DisableButtons();

                Cursor.Position = new Point(635, 595);
            }
        }

        /// <summary>
        /// Written By: Ravi K  Date: 15th May 2013
        /// Remarks: Added the fucntionality to insert
        /// </summary>
        private void PerformInsertIfGrossWtIsMoreorLessbyTenLbs()
        {
            this.drResult = MessageBox.Show("Is the Cart Empty?", string.Empty
                                          , MessageBoxButtons.YesNo);

            if (this.drResult == DialogResult.No)
            {
                this.lblNetNumber.Text = "0.00";
                this.PerformInsert(true);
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
        private void PerformInsertIfGrossWtIsGreaterThanTareWt()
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
                this.PerformInsert(false);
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
        private void PerformScale()
        {
            this.PerformInsert(true);
            this.DisableButtons();
            this.btnNextItem.Enabled = false;

            this.scaleClickFlag = false;

            this.grossWeight = 0;
            this.lblGrossNumber.Text = "0";
            this.lblNetNumber.Text = "0";

            this.preserveredGrossWt = 0;
        }

        private void CancelScaleWtThread()
        {
            if (bwReadScaleWt != null)
            {
                if (this.bwReadScaleWt.IsBusy)
                {
                    bwReadScaleWt.WorkerSupportsCancellation = true;
                    bwReadScaleWt.CancelAsync();
                    bwReadScaleWt.Dispose();
                }
            }
        }

        private void CancelRFIDThread()
        {
            if (bwReadRFID != null)
            {
                if (this.bwReadRFID.IsBusy)
                {
                    bwReadRFID.WorkerSupportsCancellation = true;
                    bwReadRFID.CancelAsync();
                    bwReadRFID.Dispose();
                }
            }
        }
        private void RunRFIDThread()
        {
            if (!this.readingRFID)
            {
                // Get port name
                this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                    , true);

                //BackgroundWorker 
                if (bwReadRFID != null)
                {
                    bwReadRFID.WorkerSupportsCancellation = true;
                    bwReadRFID.CancelAsync();
                    bwReadRFID.Dispose();
                }

                bwReadRFID = new BackgroundWorker();
                bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                bwReadRFID.RunWorkerCompleted +=
                    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                bwReadRFID.RunWorkerAsync();
            }
        }

        int latestGrWt = 0;
        /// <summary>
        /// Function will perform next click action
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformNextCartClick()
        {
            if (this.dgvItemsList.Rows.Count > 0)
            {
                if (this.scaleClickFlag)
                {
                    //this.InsertEventRFIDThreadlog("1050 " + this.txtCartID.Text.Trim() + " " + this.rfidData);

                    this.PerformScale();

                    //this.InsertEventRFIDThreadlog("1054 " + this.txtCartID.Text.Trim() + " " + this.rfidData);

                    this.isWeightManualyEntered = false;

                    //if (!string.IsNullOrEmpty(this.rfidData))
                    // {
                    this.preservedRfidData = this.rfidData;
                    // }

                    //this.newBillingMethod = 0;
                    this.txtCartID.Text = string.Empty;
                    this.txtCartID.ForeColor = Color.Black;
                    this.isCartManuanlyEntered = true;
                    this.lblRFIDCode1.Text = string.Empty;
                    this.rfidData = string.Empty;

                    // Start Comment - 11-April-2012
                    //if (!this.chkFinalCart.Checked)
                    //{
                    //    this.btnSelectCartID.PerformClick();
                    //}
                    // End Comment - 11-April-2012

                    //// Start Code - 11-April-2012
                    ////BackgroundWorker 
                    //if (bwReadRFID != null)
                    //{
                    //    bwReadRFID.WorkerSupportsCancellation = true;
                    //    bwReadRFID.CancelAsync();
                    //    bwReadRFID.Dispose();
                    //}

                    //bwReadRFID = new BackgroundWorker();
                    //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                    //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                    //bwReadRFID.RunWorkerAsync();
                    //// End Code - 11-April-2012 

                    if (!this.readingWeight)
                    {
                        latestGrWt = this.GetScaleWeight();
                    }
                    else
                    {
                        latestGrWt = this.grossWeight;
                    }
                    //this.InsertEventlog("3031 - After Next Cart");

                    if ((!string.IsNullOrEmpty(Convert.ToString(latestGrWt)))
                        && (Convert.ToString(latestGrWt) != "0"))
                    {
                        ////latestGrossWt = Convert.ToInt32(latestGrWt);

                        //if (latestGrWt == 0)
                        //{
                        //    //this.InsertEventlog("3170 - After Next Cart");

                        //    this.lblGrossNumber.Text = "0";
                        //    this.lblTareNumber.Text = "0";
                        //    this.lblTareWt.Text = "0";
                        //    this.lblNetNumber.Text = "0";

                        //    //BackgroundWorker 
                        //    if (bwReadRFID != null)
                        //    {
                        //        bwReadRFID.WorkerSupportsCancellation = true;
                        //        bwReadRFID.CancelAsync();
                        //        bwReadRFID.Dispose();
                        //    }

                        //    bwReadRFID = new BackgroundWorker();
                        //    bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                        //    bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                        //    bwReadRFID.RunWorkerAsync();
                        //}
                        //else
                        {
                            //this.InsertEventlog("3241 - After Next Cart");

                            //BackgroundWorker 
                            //if (!this.isCartManuanlyEntered)
                            {
                                if (bwReadScaleWt != null)
                                {
                                    bwReadScaleWt.WorkerSupportsCancellation = true;
                                    bwReadScaleWt.CancelAsync();
                                    bwReadScaleWt.Dispose();
                                }

                                bwReadScaleWt = new BackgroundWorker();
                                bwReadScaleWt.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
                                bwReadScaleWt.RunWorkerCompleted +=
                                    new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
                                bwReadScaleWt.RunWorkerAsync();
                            }
                        }
                    }
                    else
                    {
                        this.RunRFIDThread();
                        ////BackgroundWorker 
                        //if (bwReadRFID != null)
                        //{
                        //    bwReadRFID.WorkerSupportsCancellation = true;
                        //    bwReadRFID.CancelAsync();
                        //    bwReadRFID.Dispose();
                        //}

                        //bwReadRFID = new BackgroundWorker();
                        //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                        //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                        //bwReadRFID.RunWorkerAsync();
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
                    this.PerformInsertIfGrossWtIsZero();
                }
                else if ((this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim()))
                    && (this.dgvItemsList.Rows.Count == 0))
                {
                    this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                }
                else if ((this.grossWeight <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                    || (this.grossWeight <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 10))
                {
                    this.PerformInsertIfGrossWtIsMoreorLessbyTenLbs();
                }
            }
        }

        void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.RunRFIDThread();
                ////BackgroundWorker 
                //if (bwReadRFID != null)
                //{
                //    bwReadRFID.WorkerSupportsCancellation = true;
                //    bwReadRFID.CancelAsync();
                //    bwReadRFID.Dispose();
                //}

                //bwReadRFID = new BackgroundWorker();
                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                //bwReadRFID.RunWorkerAsync();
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

                        if (!this.readingWeight)
                        {
                            wt = this.GetScaleWeight();
                        }
                        else
                        {
                            wt = this.grossWeight;
                        }

                        //this.InsertEventRFIDThreadlog("1179 - Wt = " + wt);

                        if ((!string.IsNullOrEmpty(Convert.ToString(wt)))
                            && (Convert.ToString(wt) != "0"))
                        {
                            //this.InsertEventRFIDThreadlog("4206 - Wt = " + wt);

                            if (Convert.ToInt32(wt) < 25)
                            {
                                //this.InsertEventRFIDThreadlog("4210 - Wt = " + wt);

                                MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);

                                //this.InsertEventRFIDThreadlog("4214 - Wt = " + wt);
                                break;
                            }
                            else
                            {
                                //this.InsertEventRFIDThreadlog("4219 - Wt = " + wt);

                                latestGrWt = Convert.ToInt32(wt);

                                //this.InsertEventRFIDThreadlog("4223 - Wt = " + wt);
                            }
                        }
                        else
                        {
                            Thread.Sleep(2000);

                            int wtNew = 0;

                            if (!readingWeight)
                            {
                                wtNew = this.GetScaleWeight();
                            }
                            else
                            {
                                wtNew = this.grossWeight;
                            }

                            if (!readingWeight)
                            {
                                wtNew = this.GetScaleWeight();
                            }
                            else
                            {
                                wtNew = this.grossWeight;
                            }

                            //this.InsertEventRFIDThreadlog("4233 - Wt = " + wtNew);

                            if ((!string.IsNullOrEmpty(Convert.ToString(wtNew)))
                                && (Convert.ToString(wtNew) != "0"))
                            {
                                //this.InsertEventRFIDThreadlog("4238 - Wt = " + wtNew);

                                if (Convert.ToInt32(wtNew) < 25)
                                {
                                    //this.InsertEventRFIDThreadlog("4242 - Wt = " + wtNew);

                                    MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);

                                    //this.InsertEventRFIDThreadlog("4246 - Wt = " + wtNew);
                                    break;
                                }
                                else
                                {
                                    //this.InsertEventRFIDThreadlog("4251 - Wt = " + wtNew);

                                    latestGrWt = Convert.ToInt32(wtNew);

                                    //this.InsertEventRFIDThreadlog("4255 - Wt = " + wtNew);
                                }
                            }
                            else
                            {
                                latestGrWt = -1;
                            }
                        }
                    } while ((latestGrWt != 0) && (latestGrWt != -1));

                    //this.InsertEventRFIDThreadlog("4265 - Wt = " + this.grossWeight);
                }

                //this.InsertEventRFIDThreadlog("4268 - Wt = " + this.grossWeight);
            }
            catch (Exception ex)
            {
                //Classes.Common.DisplayError(ex);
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
        /// Function inserts data into database for Outgoing Clean and Outgoing Clean Items.
        /// Then call next cart settings function inside it.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnNextCartClick()
        {
            this.PerformNextCartClick();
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
            this.btnNoCart.Enabled = true;
            this.txtCartID.Enabled = true;
            this.btnNextCart.Enabled = true;
            this.btnScale.Enabled = true;
            this.btnManualWtEntry.Enabled = true;
            this.btnClose.Enabled = true;
            this.preserverdHumanReadableCartID = Convert.ToInt32(this.txtCartID.Text.Trim());
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.lblCartColor.Text = string.Empty;
            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");

            this.lblGrossNumber.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.dgvItemsList.Rows.Clear();

            this.txtCartID.Select();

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
                    this.btnPrintTicket.Enabled = true;
                }
            }
            else
            {
                this.btnCreateDM.Enabled = false;
                this.btnRefresh.Enabled = false;
                this.btnEditCartContents.Enabled = false;
                this.btnPrintTicket.Enabled = false;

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
            this.dgvPendingManifest.Columns["IsProcessed"].Visible = false;
            this.dgvPendingManifest.Columns["CCTNumber"].Visible = false;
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
                        //Need to Write the details to a text file to identify the tangled Machine readable Cart ID 
                        //Comment written by Ravi K on 20th May 2013.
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
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);

            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartColor.Text = string.Empty;

            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");

            this.dgvItemsList.Rows.Clear();
            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.dgvPendingManifest.DataSource = null;
            this.btnCreateDM.Enabled = false;
            this.btnRefresh.Enabled = false;
            this.btnEditCartContents.Enabled = false;
            this.btnPrintTicket.Enabled = true;

            this.dgvPendingManifest.Columns["Delete"].Visible = false;

            //this.isOnFormLoad = true;
            this.GetPendingManifestCartsForCustomerAndDivision(true);

            this.VisibleCart(false, 0, false);

            this.outgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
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

                    if (this.lblCartColor.Text.Trim() != "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                    {
                        if (!cartColors.Contains(this.lblCartColor.Text.Trim()))
                        {
                            if (!this.editCartContents)
                            {
                                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Continue, 375, 148, 106, 85
                                , 187, 85, "Continue", "Cancel", 344, 37, "Cart color has not been assigned to this customer."
                                , Enums.MessageFormEnum.CartColorNotBeenAssignedToCustomer, 75, 25, 75, 25);
                                objMessageForm.TopMost = true;
                                objMessageForm.ShowDialog();

                                this.drResult = objMessageForm.DrResult;

                                if (this.drResult == System.Windows.Forms.DialogResult.Cancel)
                                {
                                    validColorFlag = false;
                                    this.txtCartID.Text = string.Empty;
                                    this.txtCartID.ForeColor = Color.Black;
                                    this.isCartManuanlyEntered = true;
                                    //written By Ravi K on 14th May 2013 to mark the cancellation of assigning 
                                    //the cart to another customer which was previously assigned to another customer
                                    this.lblTareNumber.Text = "0";
                                    this.lblRFIDCode1.Text = "RFID Code";

                                    this.VisibleCart(false, 0, false);
                                    this.SetBackcolorOfCartColor(false, "255,255,255");

                                    return false;
                                }
                            }
                        }

                        if (objCart[0].CurrentLocation != 1)
                        {
                            string customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);

                            ActivateReportsForm objMessageForm = new ActivateReportsForm(
                                Enums.OperationEnum.Continue, 400, 148, 106, 85
                            , 187, 85, "Continue", "Cancel", 370, 37
                            , "Warning: The last known location for this cart is: " + customerName
                            , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                            , 75, 25, 75, 25);
                            objMessageForm.TopMost = true;
                            objMessageForm.ShowDialog();

                            this.drResult = objMessageForm.DrResult;

                            if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    this.txtCartID.Select();
                }
            }

            return validColorFlag;
        }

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
            this.btnNoCart.Enabled = flag;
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
            if (this.dgvItemsList.SelectedRows.Count > 0)
            {
                int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                if (this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected)
                {
                    int itemID = VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                        Cells["ItemID"].Value);

                    switch (colIndex)
                    {
                        case 9:
                            if (itemID != 0)
                            {
                                this.lblGrossNumber.Text =
                                    VC.ToString(VC.ToInt32(this.lblGrossNumber.Text) -
                                    (VC.ToInt32(this.dgvItemsList.Rows[selectedIndex].
                                    Cells["Wt"].Value)));

                                this.dgvItemsList.Rows.RemoveAt(selectedIndex);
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
                                                if (string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.Rows[removeRowAt].Cells["NetWeight1"].Value)))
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
                        Classes.Common.ShowMessage("        Sub total can not be deleted.");
                    }

                    return;
                }
            }

            if (this.dgvItemsList.Rows.Count > 0)
            {
                this.EnableDisableControls(false);

                this.billingMethod = VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].
                       Cells["BillMethod"].Value);

                this.preservedBillingMethod = this.billingMethod;
            }
            else
            {
                this.EnableDisableControls(true);
                this.lblGrossNumber.Text = "0";
                this.lblNetNumber.Text = "0";
                this.btnCancel.Enabled = true;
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
                this.txtCartID.Enabled = true;
                this.btnSelectCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                this.isCartManuanlyEntered = true;
                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;
                this.btnNextItem.Enabled = false;
                this.btnNextCart.Enabled = false;
                this.btnCancel.Enabled = false;
                this.txtCartID.Select();
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.btnNoCart.Enabled = true;
                this.isWeightManualyEntered = false;

                this.RunRFIDThread();
                //// Get port name
                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                ////BackgroundWorker 
                //if (bwReadRFID != null)
                //{
                //    bwReadRFID.WorkerSupportsCancellation = true;
                //    bwReadRFID.CancelAsync();
                //    bwReadRFID.Dispose();
                //}

                //bwReadRFID = new BackgroundWorker();
                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                //bwReadRFID.RunWorkerAsync();
            }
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
            bool isReasonableFlag = true;

            if (this.CheckReasonability())
            {
                // Get reasonability test tolerance percentage from global settings.
                int reasonabilityPercentage = VC.ToInt32(
                BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

                decimal netItemWeight = 0;

                int scalledCount = 0;

                foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
                    {
                        if (dgvRow.Cells["Scaled"].Value.ToString() == "1")
                        {
                            scalledCount++;
                        }
                    }
                }

                if (this.dgvItemsList.SelectedRows.Count > 0)
                {
                    if (VC.ToDecimal(this.grossWeight) != 0)
                    {
                        netItemWeight = this.grossWeight - this.preserveredGrossWt;
                    }
                    else
                    {
                        netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                    }

                    decimal netItemWeightAc = 0;

                    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
                    {
                        if (string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
                        {
                            netItemWeightAc = netItemWeightAc + VC.ToDecimal(
                            this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);
                        }
                    }

                    decimal netItemWeightTemp = this.quantity * avgClPcWeight;

                    if (netItemWeight != netItemWeightTemp)
                    {
                        if (reasonabilityPercentage != 0)
                        {
                            decimal netWeightCriteria = ((netItemWeightTemp * reasonabilityPercentage) / 100);
                            decimal minNetWeight = netItemWeightTemp - netWeightCriteria;
                            decimal maxNetWeight = netItemWeightTemp + netWeightCriteria;

                            if ((minNetWeight <= netItemWeight) && (netItemWeight <= maxNetWeight))
                            {
                                isReasonableFlag = true;
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Weight is not reasonable");
                                this.btnScale.Select();
                                isReasonableFlag = false;
                            }
                        }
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
                    }
                    else
                    {
                        isReasonableFlag = true;
                    }
                }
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
                                netItemWeight = this.grossWeight -
                                    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                            }
                            else
                            {
                                //Written By Ravi K on 25th July 2013 to Validate the Scale Weight entered 
                                //Manually and must be acceptable for a weight less than Tare weight +10
                                if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10)) &&
                                    (objOutgoingCleanScaleWeight.DrResult == DialogResult.OK))
                                {
                                    netItemWeight = 0;
                                }
                                else
                                {
                                    netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                                }
                            }

                            decimal netItemWeightAc = VC.ToDecimal(
                            this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);

                            if (netItemWeight != netItemWeightAc)
                            {
                                if (this.avgClPcWeight != 0)
                                {
                                    this.quantity = VC.ToInt32(netItemWeight / this.avgClPcWeight);
                                }

                                DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];

                                dgvRow.Cells["Qty"].Value = this.quantity;
                                dgvRow.Cells["txtCalculated"].Value = "E";
                                dgvRow.Cells["NetWeight1"].Value = netItemWeight;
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
                                netItemWeight = this.grossWeight -
                                    VC.ToDecimal(this.lblGrossNumber.Text.Trim());
                            }
                            else
                            {
                                netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
                            }

                            DataGridViewRow dgvRow = this.dgvItemsList.SelectedRows[0];

                            dgvRow.Cells["NetWeight1"].Value = netItemWeight;
                            dgvRow.Cells["txtCalculated"].Value = "C";
                        }
                    }
                }
            }
        }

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
            this.btnNextItem.Enabled = flag;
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
            if (Classes.Common.ValidateCartCreatingUser())
            {
                if (!cartTenThousand)
                {
                    CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
                    objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                    objCreateCartForm.MachineReadableCartID = this.transponderCode;
                    objCreateCartForm.ShowDialog();
                    this.transponderCode = string.Empty;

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
                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                //of carts when the user is not permitted to create the cart.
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
                        this.btnNextCart.Select();
                    }
                    else
                    {
                        this.RunRFIDThread();
                        //// Get port name
                        //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                        ////BackgroundWorker 
                        //if (bwReadRFID != null)
                        //{
                        //    bwReadRFID.WorkerSupportsCancellation = true;
                        //    bwReadRFID.CancelAsync();
                        //    bwReadRFID.Dispose();
                        //}

                        //bwReadRFID = new BackgroundWorker();
                        //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                        //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                        //bwReadRFID.RunWorkerAsync();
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
        /// Modified By : Ravi K        Date : 09th July 2013
        /// Mod Reason  : Added Validation to recognize an unknown xponder
        ///               and open up the cart editor screen to update/insert the 
        ///               Cart data into the Database
        /// </summary>
        private bool OnCartIDLeave()
        {
            string machID = string.Empty;

            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                // Set color of cart id text.
                if (Convert.ToBoolean(this.isCartManuanlyEntered))
                {
                    machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if (!string.IsNullOrEmpty(machID))
                    {
                        this.txtCartID.ForeColor = Color.Red;
                    }
                    else
                    {
                        this.txtCartID.ForeColor = Color.Purple;
                    }
                }
                else
                {
                    this.txtCartID.ForeColor = Color.Black;
                }

                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                    {
                        #region Commented
                        //Commented on 09th July 2013 to add the new implementation done for 
                        //Validating the Unknown xponder concern.
                        //if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                        //{
                        //    this.PerformLeave();
                        //}
                        //else
                        //{
                        //    this.CallCreateCartForm(OperationEnum.Edit);
                        //    this.PerformLeave();
                        //}
                        #endregion Commented
                        #region ValidationnFunctionality for Unknown Xponder
                        //Added by Ravi K on 09th July 2013 to Validate the Cart xponder for an
                        //Unknown xponder
                        machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));
                        if ((machID == this.lblRFIDCode1.Text) && (!string.IsNullOrEmpty(machID)))
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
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
                        else if (isCallCreateCart)
                        {
                            this.CallCreateCartForm(OperationEnum.Edit);
                            //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                            //of carts when the user is not permitted to create the cart.
                            if (isCartCreatingUserValid)
                            {
                                this.isCartManuanlyEntered = false;
                                this.PerformLeave();
                            }
                        }
                        else
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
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
                        #endregion ValidationnFunctionality for Unknown Xponder
                    }
                    else
                    {
                        //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
                        string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                        //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
                        MessageBox.Show(note[0] + " Please call Richard immediately.");
                        this.EnableButtons(false);
                        this.cartLeaveFlag = false;
                        this.RunRFIDThread();
                    }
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
                        this.CallCreateCart();
                    }
                    else
                    {
                        this.CancelCreateCart();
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
        /// Modified By : Ravi K        Date : 13th aug 2013
        /// Mod Reason  : Added an if condition to Validate the user
        ///               to confirm if he has rights to Create New Cart
        /// </summary>
        private void CallCreateCart()
        {
            if (Classes.Common.ValidateCartCreatingUser())
            {
                this.cartNotExistingFlag = false;
                CartCreateForm objCreateCartForm = new CartCreateForm(Enums.OperationEnum.Create, this.Text.Trim());
                objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                objCreateCartForm.MachineReadableCartID = this.transponderCode;
                objCreateCartForm.ShowDialog();
                this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
                this.drResult = objCreateCartForm.DrResult;
                this.transponderCode = string.Empty;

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
                }
                else
                {
                    this.cartNotExistingFlag = false;
                    this.txtCartID.Text = string.Empty;
                    this.txtCartID.ForeColor = Color.Black;
                    this.isCartManuanlyEntered = true;
                    this.txtCartID.Select();
                    this.EnableButtons(false);
                }
            }
            else
            {
                Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
                    "Please Consult the Owner!!!");
                this.txtCartID.Text = string.Empty;
            }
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
                this.btnSelectCustomerDivision.Text = divisionName;

                this.txtCartID.Enabled = true;
                this.btnSelectCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.btnNoCart.Enabled = true;
                this.GetPendingManifestCartsForCustomerAndDivision(false);
                this.txtCartID.Select();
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
            this.btnSelectCartID.Enabled = true;
            this.btnEditCart.Enabled = true;
            this.GetPendingManifestCartsForCustomerAndDivision(false);
            this.txtCartID.Select();
            this.btnNoCart.Enabled = true;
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
            }
        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Suvarna S.    Date : 25-Apr-2012
        /// Modified By : Ravi K        Date : 1st Feb 2013
        /// Mod Reason  : Added condition to change the 
        ///               LinenType button Background if 
        ///               LinenType selected is other than
        ///               Regular
        /// </summary>
        private void OnSelectLinenTypeClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.LinenType
                , this.menuName, 3);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.linenTypeID = objSelectForm.ValueMember;
                this.linenType = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectLinenType.Text = this.linenType;
            }

            if (this.linenTypeID != 1)
            {
                btnSelectLinenType.BackColor = Color.Yellow;
            }
            else
            {
                btnSelectLinenType.BackColor = SystemColors.Control;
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
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                , this.menuName, 1);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.customerID = objSelectForm.ValueMember;
                this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectCustomerDivision.Enabled = true;

                this.btnSelectCustomerDivision.Select();

                this.GetCustomerDivision();

                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.btnCreateDM.Enabled = true;
                    this.btnRefresh.Enabled = true;
                    this.btnEditCartContents.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Function does necessary settings on scale click.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By : Ravi K        Date : 06th Aug 2013
        /// Mod Reason  : Added the Gross weight assignment to the Gross number label 
        ///               as it did not reflect Correctly.
        /// </summary>
        /// <param name="selectedIndex">To get previously selected row</param>
        private void PerformScaleClick(int selectedIndex)
        {
            if (this.grossWeight != 0)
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
                        if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10)) &&
                                    (objOutgoingCleanScaleWeight.DrResult == DialogResult.OK))
                        {
                            this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value = 0;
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
                            if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10)) &&
                                        (objOutgoingCleanScaleWeight.DrResult == DialogResult.OK))
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value = 0;
                                this.lblNetNumber.Text = "0";
                            }
                            else
                            {
                                this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                    this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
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
                        //Changed Grossnumber.Text to lblTareNumber.Text by Ravi K on 06th Aug 2013
                        //as per the errorneous calculation identified in the OutgoingClean
                        this.dgvItemsList.Rows[selectedIndex].Cells["Wt"].Value =
                                this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);

                        if (scaledCount == 1)
                        {
                            //Changed Grossnumber.Text to lblTareNumber.Text by Ravi K on 06th Aug 2013
                            //as per the errorneous calculation identified in the OutgoingClean
                            this.dgvItemsList.Rows[selectedIndex].Cells["NetWeight1"].Value =
                                this.grossWeight - VC.ToDecimal(this.lblGrossNumber.Text);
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
                        }
                        else
                        {
                            if ((row.Cells["Wt"].Value != null)
                                && (!string.IsNullOrEmpty(row.Cells["Wt"].Value.ToString())))
                            {
                                netWeight = Convert.ToInt32(row.Cells["Wt"].Value);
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

                    if ((!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
                        && ((Convert.ToDecimal(row.Cells["NetWeight1"].Value)) > 0))
                    {
                        row.Cells["CalculatedWt"].Value = Math.Round((qty * avgClPcWt), 1);
                        decimal percentage = Math.Round((((qty * avgClPcWt) / netWt) - 1) * 100, 1);

                        if (percentage < 0)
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
                }

                //Added by Ravi K on 25th July 2013 to show the netweight in the label for net
                //Weight Value when there is reasonable weight entered for the cart.
                this.lblNetNumber.Text = VC.ToString(VC.ToDecimal(this.grossWeight)
                    - VC.ToDecimal(this.lblTareNumber.Text));
                this.lblGrossNumber.Text = VC.ToString(this.grossWeight);
                this.btnNextItem.Select();
                this.btnNextCart.Enabled = true;
                this.btnClose.Enabled = true;

                this.scaleClickFlag = true;
            }
            else
            {
                MessageBox.Show("Gross Wt. is 0.");
            }

            this.lblGrossNumber.Text = VC.ToString(this.grossWeight);
        }

        /// <summary>
        /// Function opens enter scale form to enter scale wt manually.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By : Ravi K        Date : 25th July 2013
        /// Mod Reason  : made the object declaration
        //                Global as it is required to refer the dialog Result at multiple locations
        //                while validating the manual weight entries.
        /// </summary>
        private void GetScaleWeightManually()
        {
            objOutgoingCleanScaleWeight = new OutgoingCleanScaleWeightForm
                    (this.menuName, this.dgvItemsList.Rows.Count, true);
            objOutgoingCleanScaleWeight.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);
            objOutgoingCleanScaleWeight.TareWeight = VC.ToDecimal(this.lblTareNumber.Text);
            objOutgoingCleanScaleWeight.ShowDialog();

            this.grossWeight = VC.ToInt32(objOutgoingCleanScaleWeight.GrossWeight);

            this.isWeightManualyEntered = true;

            this.drResult = objOutgoingCleanScaleWeight.DrResult;
        }

        /// <summary>
        /// Function opens enter scale form
        /// Gets the gross wt entered and does necessary operations on this form
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnScaleClick(bool isManual)
        {
            this.lblReadWeight.Text = "0";

            if (!isManual)
            {
                for (int i = 1; i <= 130; i++)
                {
                    this.lblReadWeight.Text = VC.ToString(this.grossWeight);

                    if (!readingWeight)
                    {
                        this.grossWeight = this.GetScaleWeight();
                    }

                    if (this.grossWeight > 0)
                    {
                        break;
                    }
                }
            }


            if (this.grossWeight == 0)
            {
                this.GetScaleWeightManually();
            }

            if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
            {
                if (this.preserveredGrossWt == this.grossWeight)
                {
                    this.drResult = MessageBox.Show("Last item has zero net weight. Reweigh last item.", "", MessageBoxButtons.OK);
                }
                else
                {
                    if (this.grossWeight != 0)
                    {
                        if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                                && (this.dgvItemsList.Rows.Count == 0))
                        {
                            this.PerformInsertIfGrossWtIsGreaterThanTareWt();

                            this.scaleClickFlag = true;
                        }
                        else
                        {
                            if (this.dgvItemsList.Rows.Count >= 1)
                            {
                                int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                                int billM = 0;

                                if (!string.IsNullOrEmpty(VC.ToString(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value)))
                                {
                                    billM = VC.ToInt32(this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Cells["BillMethod"].Value);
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
                                        this.lblGrossNumber.Text = "0";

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
                }
            }
            else
            {
                this.scaleClickFlag = false;
            }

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
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        private void ManualWeightEntry()
        {
            if (this.grossWeight == 0)
            {
                this.GetScaleWeightManually();
            }

            //Commented By Ravi K on 25th July 2013 as per the functionality implemented
            //to rectify the concern of the weights confirmation q for Empty and non empty carts
            //if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
            //{
            if (this.preserveredGrossWt == this.grossWeight)
            {
                this.drResult = MessageBox.Show("Attn: Weighmaster:  " + this.linenItemName +
                    " Items cannot have zero weight. Please reprocess Cart", "", MessageBoxButtons.OK);

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.dgvItemsList.Rows.Clear();
                    this.grossWeight = 0;
                    this.preserveredGrossWt = 0;
                    this.lblGrossNumber.Text = "0";
                    this.lblNetNumber.Text = "0";
                }
            }
            else
            {
                if (this.grossWeight != 0)
                {
                    if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
                            && (this.dgvItemsList.Rows.Count == 0))
                    {
                        this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                    }
                    else
                    {
                        if (this.dgvItemsList.Rows.Count >= 1)
                        {
                            int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

                            if (this.billingMethod == 1)
                            {
                                if (this.IsWeightReasonable())
                                {
                                    this.CalculateQuantity();
                                    this.PerformScaleClick(selectedIndex);
                                }
                                else
                                {
                                    this.lblGrossNumber.Text = "0";
                                }
                            }
                            else
                            {
                                this.CalculateQuantity();
                                this.PerformScaleClick(selectedIndex);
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
            }

            this.scaleClickFlag = true;
            //}
            //else
            //{
            //    this.scaleClickFlag = false;
            //}

            this.preserveredGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());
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
                this.readingRFID = false;

                this.CancelRFIDThread();

            }
            else
            {
                timerBlinkingText.Enabled = false;
                this.btnPause.Text = "II &Pause";
                btnPause.ForeColor = Color.IndianRed;
                this.readingRFID = true;

                this.RunRFIDThread();
                //// Get port name
                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                ////BackgroundWorker 
                //if (bwReadRFID != null)
                //{
                //    bwReadRFID.WorkerSupportsCancellation = true;
                //    bwReadRFID.CancelAsync();
                //    bwReadRFID.Dispose();
                //}

                //bwReadRFID = new BackgroundWorker();
                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                //bwReadRFID.RunWorkerAsync();
            }
        }

        /// <summary>
        /// Written by: Ravi K      Date: 19th Jun 2013
        /// Remarks: PrintCCT function prints the CCT thru the Ticket Printer
        ///          at 2 instances. 1) when user clicks on NextCart and 
        ///          2) when user clicks on Print CCT button.
        ///          
        /// </summary>
        private void PrintCCT()
        {
            int custID = 0;
            int cartID = 0;
            int divID = 0;

            if (dgvPendingManifest.Rows.Count > 0)
            {

                custID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value);
                cartID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["HumanReadableCartID"].Value);
                divID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                OutgoingCleanNewWithLinenTypeNewForm objOutgoingcleanLinenTypeNew = new OutgoingCleanNewWithLinenTypeNewForm();
                objOutgoingcleanLinenTypeNew.OnPrintTicketClick(custID, cartID, divID, 2);
            }
            else
            {
                custID = this.CustomerID;
                cartID = this.humanReadableCartID;
                divID = this.DivisionID;
                OutgoingCleanNewWithLinenTypeNewForm objOutgoingcleanLinenTypeNew = new OutgoingCleanNewWithLinenTypeNewForm();
                objOutgoingcleanLinenTypeNew.OnPrintTicketClick(custID, cartID, divID, 2);
            }
        }
        #endregion General Functions

        #region Functions To Read Scale Data

        /// <summary>
        /// Function reads scale wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private int GetScaleWeight()
        {
            try
            {
                this.readingWeight = true;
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
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8);
                    serialPortScale.Open();

                    //Added by Ravi K on 09th Aug 2013 to check the Scale Communication aspect.
                    serialPortScale.Handshake = Handshake.None;

                    // Fire print of equipment
                    serialPortScale.Write("P");

                    // Read data
                    Thread.Sleep(50);

                    string readData = serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        this.InfoMessageCartWeight(dataTrimed);
                    }
                }
            }
            catch (Exception ex)
            {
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

            this.readingWeight = false;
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
        /// Modified By : Ravi K        Date : 09th July 2013
        /// Mod Reason  : Added Display Dialog to warn the user when the xponder
        ///               is unknown and redirect him to enter the cartID manually 
        ///               to insert/update the cart in the database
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
                    this.btnNoCart.Enabled = false;
                    this.btnEditCart.Enabled = false;
                    this.btnManualWtEntry.Enabled = false;
                    this.btnScale.Enabled = false;
                    this.btnNextItem.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    this.btnClose.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.btnCreateDM.Enabled = false;
                    this.btnRefresh.Enabled = false;
                    this.btnEditCartContents.Enabled = false;

                    Application.DoEvents();

                    if (serialPortRFID != null)
                    {
                        if (serialPortRFID.IsOpen)
                        {
                            serialPortRFID.Close();
                        }
                    }

                    serialPortRFID = new SerialPort(port, 9600, Parity.None, 8);

                    serialPortRFID.Open();

                    string data = serialPortRFID.ReadLine();

                    this.btnSelectCartID.Enabled = true;
                    this.btnNoCart.Enabled = true;
                    this.btnEditCart.Enabled = true;
                    this.btnManualWtEntry.Enabled = true;
                    this.btnScale.Enabled = true;
                    this.btnNextItem.Enabled = true;
                    this.btnNextCart.Enabled = true;
                    this.btnClose.Enabled = true;
                    this.btnCancel.Enabled = true;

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

                    this.transponderCode = data;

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
                            //Added by Ravi K on 09th Julo 2013 to display the Cart Editor Screen 
                            //when the xponder is unknown
                            this.DrResult = MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.", "Unknown Transponder",
                                MessageBoxButtons.OKCancel);
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.ForeColor = Color.Black;
                            this.isCartManuanlyEntered = true;
                            this.txtCartID.Select();
                            this.isTransponderKnown = false;

                            //Added by Ravi K on 09th Julo 2013 to display the Cart Editor Screen 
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
                serialPortRFID.Close();
                serialPortRFID.Dispose();
                GC.Collect();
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
                //string data = serialPortRFID.ReadLine();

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
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Modified By : Ravi K        Date : 09th July 2013
        /// Mod Reason  : Added Display Dialog to warn the user when the xponder
        ///               is unknown and redirect him to enter the cartID manually 
        ///               to insert/update the cart in the database
        /// </summary>
        private void PerformAfterGettingRFIDCode(object sender, EventArgs e, bool flag)
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.rfidData))
                    && (this.rfidData != this.preservedRfidData))
                {
                    int humanReadableCartID = 0;

                    string data = this.rfidData.TrimEnd('\r');

                    this.transponderCode = data;

                    this.lblRFIDCode1.Text = data;

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data);

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(data))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data);
                            //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + "Human readable = " + humanReadableCartID);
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
                            //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + " Human readable = " + humanReadableCartID);
                            this.cartTenThousand = false;
                            //Added by Ravi K on 09th Julo 2013 to display the Cart Editor Screen 
                            //when the xponder is unknown
                            this.DrResult = MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.",
                                "Unknown Transponder", MessageBoxButtons.OKCancel);
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.ForeColor = Color.Black;
                            this.isCartManuanlyEntered = true;
                            this.txtCartID.Select();
                            this.isTransponderKnown = false;
                            this.rfidData = string.Empty;

                            //Added by Ravi K on 09th July 2013 to display the Cart Editor Screen 
                            //when the xponder is unknown
                            if (this.DrResult == DialogResult.OK)
                            {
                                this.isCallCreateCart = true;
                                this.txtCartID.Focus();


                                //CallCreateCartForm(Enums.OperationEnum.Edit);
                            }
                            this.RunRFIDThread();
                            //// Get port name
                            //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                            //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                            //    , true);

                            ////BackgroundWorker 
                            //if (bwReadRFID != null)
                            //{
                            //    bwReadRFID.WorkerSupportsCancellation = true;
                            //    bwReadRFID.CancelAsync();
                            //    bwReadRFID.Dispose();
                            //}

                            //bwReadRFID = new BackgroundWorker();
                            //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                            //bwReadRFID.RunWorkerCompleted +=
                            //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                            //bwReadRFID.RunWorkerAsync();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnSelectCartID.Select();

                        this.RunRFIDThread();
                        //// Get port name
                        //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        //    , true);

                        ////BackgroundWorker 
                        //if (bwReadRFID != null)
                        //{
                        //    bwReadRFID.WorkerSupportsCancellation = true;
                        //    bwReadRFID.CancelAsync();
                        //    bwReadRFID.Dispose();
                        //}

                        //bwReadRFID = new BackgroundWorker();
                        //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                        //bwReadRFID.RunWorkerCompleted +=
                        //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                        //bwReadRFID.RunWorkerAsync();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(this.preservedRfidData))
                    {
                        //cartAlreadyProcessed = true;  
                        if (!string.IsNullOrEmpty(this.rfidData))
                        {
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData));
                        }

                        if (this.dgvPendingManifest.Rows.Count > 0)
                        {
                            if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
                                == this.rfidData)
                            {
                                MessagePopup objMessagePopup = new MessagePopup();
                                objMessagePopup.MessageText = "This cart was the most recent one processed.";
                                objMessagePopup.TimerInterval = 7000;
                                objMessagePopup.ShowDialog();
                                this.VisibleCart(false, 0, false);
                                this.txtCartID.Text = string.Empty;
                                this.txtCartID.ForeColor = Color.Black;
                                this.lblRFIDCode1.Text = string.Empty;
                                //this.rfidData = string.Empty;
                                //this.OnCartIDClick(sender, e);

                                this.isCartManuanlyEntered = true;
                                this.rfidData = string.Empty;
                            }

                            this.RunRFIDThread();
                            ////BackgroundWorker 
                            //if (bwReadRFID != null)
                            //{
                            //    bwReadRFID.WorkerSupportsCancellation = true;
                            //    bwReadRFID.CancelAsync();
                            //    bwReadRFID.Dispose();
                            //}

                            //bwReadRFID = new BackgroundWorker();
                            //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                            //bwReadRFID.RunWorkerCompleted +=
                            //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                            //bwReadRFID.RunWorkerAsync();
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
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private string ReadRFID()
        {
            this.readingRFID = true;
            this.isCartManuanlyEntered = true;
            rfidData = "";

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData = "0103C7EFAB";
            //rfidData = "0103C5D0E1";
            //rfidData = "0104DB9B25";
            //rfidData = "0103963578";
            //rfidData = "0103C5D58C";
            //rfidData = "0103C5DE02";
            //rfidData = "0104DB3F92";
            //rfidData = "0104DB9815";
            //rfidData = "0103C5D475";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103951FFF";
            //rfidData = "0103951FFE";
            //rfidData = "1300483462";
            // End - While providing new build comment following code

            if (!string.IsNullOrEmpty(rfidPort))
            {
                try
                {
                    if (serialPortRFID != null)
                    {
                        if (serialPortRFID.IsOpen)
                        {
                            serialPortRFID.Close();
                        }
                    }

                    serialPortRFID = new SerialPort(rfidPort, 9600, Parity.None, 8);

                    if (!serialPortRFID.IsOpen)
                    {
                        serialPortRFID.Open();

                        //this.InsertEventRFIDThreadlog("3838 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);

                        rfidData = serialPortRFID.ReadLine();

                        //this.InsertEventRFIDThreadlog("3842 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);
                    }
                    else
                    {
                        serialPortRFID.Close();

                        serialPortRFID.Open();

                        //this.InsertEventRFIDThreadlog("3850 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);

                        rfidData = serialPortRFID.ReadLine();

                        //this.InsertEventRFIDThreadlog("3854 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);
                    }


                    this.isCartManuanlyEntered = false;
                    //readingRFID = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID.Close();
                    serialPortRFID.Dispose();
                    GC.Collect();
                }
            }
            else
            {
                //written By Ravi K on 09th Aug 2013 to validate the RFId Port configured or not 
                //to avoid repetitive message of displaying the alert for RFID Port Configuration.
                if (this.isPortConfigured)
                {
                    if (MessageBox.Show("This PC Does NOT have a RFID Capability",
                        "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        this.isPortConfigured = false;
                    }
                }
            }

            this.readingRFID = false;

            return rfidData;//.TrimEnd('\r');
        }

        #endregion Functions To Read RFID Data

        #region Events

        private void btnNextItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnNextItemClick();

                this.InsertEventlog("btnNextItem_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    //this.InsertEventRFIDThreadlog("4060 " + this.txtCartID.Text.Trim()+ " " +  this.rfidData);

                    this.PerformNextCartClick();

                    //this.InsertEventRFIDThreadlog("4064 " + this.txtCartID.Text.Trim() + " " + this.rfidData);
                    this.editCartContents = false;
                    Cursor.Position = new Point(440, 665);
                }

                this.InsertEventlog("btnNextCart_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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

        private void OutgoingCleanNewForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.isOpened = true;

                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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

        private void txtCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    if (CheckCartData())
                    {
                        if (!this.cartLeaveFlag)
                        {
                            this.OnCartIDLeave();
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

                    this.InsertEventlog("txtCartID_Leave");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnCancel.Enabled = true;

                if (this.SaveDataBeforeClosingForm())
                {
                    this.Close();
                }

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
                //written by Ravi K on 09th Aug 2013 to stop the RFID Thread which was assumed to be 
                //stopping the communication with the Comm Port.                
                this.CancelRFIDThread();
                this.OnScaleClick(false);

                this.InsertEventlog("btnScale_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (Keys.Tab == keyData)
            {
                return true;
            }

            return base.IsInputKey(keyData);
        }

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

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerClick();

                // Start Comment - 11-April-2012
                //if (!this.chkFinalCart.Checked)
                //{
                //    this.btnSelectCartID.PerformClick();
                //}
                // End Comment - 11-April-2012

                // Start Code - 11-April-2012
                this.RunRFIDThread();
                ////BackgroundWorker 
                //if (bwReadRFID != null)
                //{
                //    bwReadRFID.WorkerSupportsCancellation = true;
                //    bwReadRFID.CancelAsync();
                //    bwReadRFID.Dispose();
                //}

                //bwReadRFID = new BackgroundWorker();
                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                //bwReadRFID.RunWorkerAsync();
                // End Code - 11-April-2012 

                this.InsertEventlog("btnSelectCustomer_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        void bwReadRFID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread();
                //if (bwReadRFID != null)
                //{
                //    bwReadRFID.WorkerSupportsCancellation = true;
                //    bwReadRFID.CancelAsync();
                //    bwReadRFID.Dispose();
                //}

                //if (!this.readingRFID)
                {
                    this.PerformAfterGettingRFIDCode(sender, e, true);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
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
                objEventLog.TransactionType = "RFIDNewOC";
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

        /// <summary>
        /// Generated new event to start reading RFID 
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        void bwReadRFID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Written By Ravi K on 09th aug 2013 to validate the Port Configured
                //flag to avoid the comm. failure with the Serial Port.
                if (isPortConfigured)
                {
                    rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    if (!string.IsNullOrEmpty(rfidPort))
                    {
                        do
                        {
                            if (this.isCartManuanlyEntered)
                            {
                                //this.InsertEventRFIDThreadlog("4185 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);

                                if (!isWeightManualyEntered)
                                {
                                    if (!readingWeight)
                                    {
                                        this.grossWeight = this.GetScaleWeight();
                                    }
                                }

                                if (this.grossWeight == 0)
                                {
                                    //this.InsertEventRFIDThreadlog("4191 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);

                                    this.rfidData = this.ReadRFID();

                                    //this.InsertEventRFIDThreadlog("4195 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);
                                }
                            }
                            else
                            {
                                //this.InsertEventRFIDThreadlog("4200 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);

                                this.rfidData = this.ReadRFID();

                                //this.InsertEventRFIDThreadlog("4204 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);
                            }

                        } while
                            ((this.isOpened)
                            && (this.isCartManuanlyEntered)
                            && (string.IsNullOrEmpty(this.rfidData))
                            && (!this.readingRFID)
                            && (this.btnPause.Text == "II &Pause"));

                        //this.InsertEventRFIDThreadlog("4214 - " + this.rfidData + " Wt - " + this.grossWeight + " " + this.isCartManuanlyEntered + " " + this.readingRFID);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnSelectCustomerDivision_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerDivisionClick();

                // Start Comment - 11-April-2012
                //if (!this.chkFinalCart.Checked)
                //{
                //    this.btnSelectCartID.PerformClick();
                //}
                // End Comment - 11-April-2012

                // Start Code - 11-April-2012
                //BackgroundWorker 
                if ((string.IsNullOrEmpty(this.rfidData))
                    && (!this.txtCartID.Text.Trim().Contains("-")))
                {
                    this.RunRFIDThread();
                    //if (bwReadRFID != null)
                    //{
                    //    bwReadRFID.WorkerSupportsCancellation = true;
                    //    bwReadRFID.CancelAsync();
                    //    bwReadRFID.Dispose();
                    //}

                    //bwReadRFID = new BackgroundWorker();
                    //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                    //bwReadRFID.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                    //bwReadRFID.RunWorkerAsync();
                    // End Code - 11-April-2012 
                }

                this.InsertEventlog("btnSelectCustomerDivision_Click");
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

        /// <summary>
        /// Modified By: Ravi K
        /// Date: 14th Fe 2013
        /// Remarks: Implemented validation for checking a single digit to 
        ///          4 digits of Zero should be checked and not accepted.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {
                        if (!((txtCartID.Text.Length >= 1) && ((this.txtCartID.Text == "0") || (this.txtCartID.Text == "00") ||
                            (this.txtCartID.Text == "000") || (this.txtCartID.Text == "0000"))))
                        {
                            if (!this.cartNotExistingFlag)
                            {
                                this.lblCartColor.Text = string.Empty;
                                this.VisibleCart(false, 0, false);
                                this.SetBackcolorOfCartColor(false, "255,255,255");

                                this.cartLeaveFlag = false;
                                this.OnCartIDLeave();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Cart ID.\n Please Retry to Enter a Valid Cart ID", "Error Cart",
                                MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCancelClick();

                this.InsertEventlog("btnCancel_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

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

                this.CancelRFIDThread();
                this.CancelScaleWtThread();

                // Start Code - 11-April-2012
                this.isOpened = false;
                // End Code - 11-April-2012 

                this.InsertEventlog("OutgoingCleanNewForm_FormClosing");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date: 17th July 2013
        /// Remarks: Added a confirmation message box
        ///          when the user selects a row for deleting
        ///          selected grid item.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvPendingManifest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        int index = this.dgvPendingManifest.SelectedRows[0].Index;
                        //Added by Ravi to Validate the selected row Deletion on the basis 
                        //of the Delete column clicked in the grid by the user.
                        if (MessageBox.Show("Are you sure to Delete this Cart?", "Delete Cart",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            this.OnPendingManifestCellClick(index);
                        }
                    }
                }

                this.InsertEventlog("dgvPendingManifest_CellClick");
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
                if (e.KeyChar == 13) e.Handled = true;

                this.InsertEventlog("txtCartID_KeyPress");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnNoCart_Click(object sender, EventArgs e)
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
                this.lblTareNumber.Text = "0";
                this.lblTareWt.Text = "0";
                this.lblCartColor.Text = "<Plastic Bag>";
                this.VisibleCart(false, 0, false);
                this.SetBackcolorOfCartColor(false, "255,255,255");

                this.btnNextItem.Enabled = true;
                this.btnNextCart.Enabled = true;

                this.InsertEventlog("btnNoCart_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi k.       Date: 05th Mar 2013
        /// Remarks: Temporarily provided a condition to avoid app. restart
        ///          after pressing Cancel in the message proceeding to Restart the Appl.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCreateDM_Click(object sender, EventArgs e)
        {
            try
            {
                this.dmIsClicked = true;

                this.CancelRFIDThread();

                this.CancelScaleWtThread();

                this.CallManifestForm();

                this.InsertEventlog("btnCreateDM_Click");

                this.dmIsClicked = false;


                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    if (Form.ActiveForm != null)
                    {
                        foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                        {
                            try
                            {
                                p.Kill();
                            }
                            catch (Win32Exception winException)
                            {
                                Console.WriteLine(winException);
                                // process was terminating or can't be terminated - deal with it
                            }
                            catch (InvalidOperationException invalidException)
                            {
                                Console.WriteLine(invalidException);
                                // process has already exited - might be able to let this one go
                            }
                        }

                        Application.Restart();
                    }
                }
                else
                {
                    this.RunRFIDThread();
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

        private void btnNoCart_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnNoCart.Enabled)
                {
                    this.btnNoCart.BackColor = Color.Purple;
                }
                else
                {
                    this.btnNoCart.BackColor = Color.LightGray;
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
                this.grossWeight = 0;

                this.ManualWeightEntry();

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
                                this.grossWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                                this.grossWeightOfCartContentChange = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
                                this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])))
                            {
                                this.tareWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])));
                                this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                                this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])))
                            {
                                this.netWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])));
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

                            List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItemsView = new List<vwOutgoingCleanLinenItem>();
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
                                        dgvRow.Cells["NetWeight1"].Value = VC.ToString(Math.Truncate(Convert.ToDecimal(dtRow["NetWeight"])));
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
                                    percentage = Math.Round((((qty * avgClPcWt) / netWt) - 1) * 100, 1);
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

        private void btnSelectLinenType_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectLinenTypeClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created By: Ravi K       Date: 17th Jun 2013
        /// Remarks: Print button facilitates the user to Print the 
        ///          CCT Ticket to the Ticket Printer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPrintTicket_Click(object sender, EventArgs e)
        {
            try
            {
                this.PrintCCT();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Events

        private void OutgoingCleanNewWithLinenTypeForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void OutgoingCleanNewWithLinenTypeForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
    }
}