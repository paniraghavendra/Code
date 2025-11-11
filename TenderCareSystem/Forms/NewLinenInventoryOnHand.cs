using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using TenderCareSystem.BL;

namespace TenderCareSystem.Forms
{
    public partial class NewLinenInventoryOnHand : Form
    {
        #region Variables
        private string caption = string.Empty;
        private StringBuilder filter;
        byte linenItemStatus = 1;
        private bool cartNotExistingFlag = false;
        private bool isReadytoAssignBarcode = false;
        private bool isCartManuanlyEntered = true;
        private string titleText = string.Empty;
        private string menuName = string.Empty;
        #endregion Variables

        #region Constructors
        public NewLinenInventoryOnHand()
        {
            InitializeComponent();
        }

        public NewLinenInventoryOnHand(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.menuName = menuName;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Top = (Screen.PrimaryScreen.Bounds.Height - this.Height) / 2;
            this.Left = (Screen.PrimaryScreen.Bounds.Width - this.Width) / 2;
        }

        #endregion Constructors
        #region Form Events
        private void NewLinenInventoryOnHand_Load(object sender, EventArgs e)
        {
            this.OnFormLoad();
        }
        #endregion Form Events

        #region ComboBox Events

        #endregion ComboBox Events
        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.cartNotExistingFlag || this.isReadytoAssignBarcode || this.isCartManuanlyEntered) { }

        }

        /// <summary>
        /// Written by: Ravi K      Date:19th Nov 2013
        /// Remarks: Loads all the controls with the respective details 
        ///          to be displayed to the user.
        /// </summary>
        private void OnFormLoad()
        {
            this.FillLinenCategory();
            this.FillLinenItems();
            this.FillPackingType();

            this.titleText = this.Text;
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
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.titleText + "[Create]");
                this.titleText = string.Empty;
            }
            //Added by Ravi K on 25th July 2013 as Richard requested to alternate the back color when the Cart Packer screen 
            ////is opened from the Production menu only
            ////Changed the name from Clean Shipping New to Clean Shipping as per the name changes done 
            ////to the title of the Form by Ravi K on 04th Aug 2013
            //if (!(this.Text.Contains("Clean Shipping")))
            //{
            //    System.Windows.Forms.Timer myTimer = new System.Windows.Forms.Timer();
            //    myTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
            //    myTimer.Interval = 500;
            //    myTimer.Start();
            //}

            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            //////this.lblTareWt.Text = "0";
            //////this.lblNetNumber.Text = "0";
            //////this.lblCartColor.Text = string.Empty;

            //////this.VisibleCart(false, 0, false);
            //////this.SetBackcolorOfCartColor(false, "255,255,255");
            //////this.txtCartID.Enabled = false;

            //////this.dgvItemsList.Rows.Clear();

            ////////Added by Ravi K on 17th July 2013
            ////////to valdiate the selected customer and set the 
            ////////customer as the active customer when Cart Packer Form is opened
            ////////from the CS-New Screen.
            //////if (this.customerID != 0)
            //////{
            //////    OnSelectCustomerClick();
            //////    this.RunRFIDThread();
            //////}
            //////else
            //////{
            //////    this.btnSelectCustomer.Text = "&Select Customer";
            //////    this.btnSelectCustomerDivision.Text = "Select &Customer Division";
            //////    this.txtCartID.Enabled = false;
            //////}
            //////this.txtCartID.Text = string.Empty;
            //////this.txtCartID.ForeColor = Color.Black;
            //////this.isCartManuanlyEntered = true;
            //////this.dgvPendingManifest.DataSource = null;
            //////this.btnCreateDM.Enabled = false;
            //////this.btnRefresh.Enabled = false;
            //////this.btnEditCartContents.Enabled = false;
            //////this.btnTrackedItems.Enabled = false;

            //////this.dgvPendingManifest.Columns["Delete"].Visible = false;

            //////this.GetPendingManifestCartsForCustomerAndDivision(true);

            //////this.VisibleCart(false, 0, false);

            //////if (string.IsNullOrEmpty(this.outgoingCleanNumber))
            //////{
            //////    this.outgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
            //////}
            //////else
            //////{
            //////    this.ModifyCartContents();
            //////}

            ////////Added by Ravi K on 19tbh Aug 2013 to disable the Controls on the basis 
            ////////of the operation either Edit/Create that will be performed by the user.
            //////if (this.Operation == OperationEnum.Edit)
            //////{
            //////    this.btnSelectCustomer.Enabled = false;
            //////    this.btnSelectCustomerDivision.Enabled = false;
            //////    this.txtCartID.Enabled = false;
            //////}
            //////else
            //////{
            //////    this.btnSelectCustomer.Enabled = true;
            //////    this.btnSelectCustomerDivision.Enabled = true;
            //////    //this.txtCartID.Enabled = true;
            //////}

            ////////Written by Ravi K on 04th Oct 2013 
            ////////to change the focus to the relevant textbox on the
            ////////basis of the PCName that appeared in the text file.
            //////if ((this.machineName == "CP1") || (this.machineName == "Cp1")
            //////    || (this.machineName == "cp1") || (this.machineName == "cP1"))
            //////{
            //////    this.txtBarcodeValue.Focus();
            //////}
            //////else
            //////{
            //////    this.txtCartID.Focus();
            //////}
        }

        /// <summary>
        /// Written By: Ravi K      Date: 19th Nov 2013
        /// Remarks: FillLinenItems Function fills the LinenItems 
        ///          Whose Status is not Deleted.
        /// </summary>
        private void FillLinenItems()
        {
            filter = new StringBuilder();
            // Get LinenItem data
            List<vwLinenItem> objLinenItem = new List<vwLinenItem>();
            objLinenItem = BL.LinenItem.vwLinenItemSelect(linenItemStatus);

            // Get Datatable
            DataTable dtLinenItem = Classes.Common.ListToDataTable(objLinenItem);

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtLinenItem.Rows.Count;

            DataView dvFilter = dtLinenItem.DefaultView;

            // Create filter string
            if ((this.cmbLinenType.Enabled) && (this.cmbLinenType.SelectedIndex != 0))
            {
                filter.Append("LinenItemCategoryID in (" + cmbLinenType.SelectedValue.ToString().Trim().Replace("'", "''") + ")");
                //added Validation by Ravi K on 1st Aug 2013 as there is chance of first level exception
                //in filtering the data as there is no data avbl. in the linen items combo.
                if ((this.cmbLinenItems.DataSource != null) && (this.cmbLinenItems.SelectedIndex > 0))
                {
                    filter.Append(" AND LinenItem LIKE '%" + cmbLinenItems.SelectedValue.ToString().Trim().Replace("'", "''") + "%'");
                }
                filter.Append(" AND Division LIKE '%" + btnSelectCustomerDivision.Text.Trim().Replace("'", "''").Replace("&&", "&") + "%'");
                filter.Append(" AND Customer LIKE '%" + btnSelectCustomer.Text.Trim().Replace("'", "''") + "%'");
            }
            dvFilter.RowFilter = Convert.ToString(filter);
            dtLinenItem = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView            
            if ((dtLinenItem.Rows.Count > 0) && (dtLinenItem != null))
            {
                this.cmbLinenItems.DataSource = null;
                //this.cmbLinenItems.Enabled = true;
                this.cmbLinenItems.DataSource = dtLinenItem;
                this.cmbLinenItems.DisplayMember = "LinenItem";
                this.cmbLinenItems.ValueMember = "ID";

                DataRow LinenItemRow = dtLinenItem.NewRow();
                LinenItemRow[0] = -1;
                LinenItemRow[4] = "<select Linen Item>";
                dtLinenItem.Rows.InsertAt(LinenItemRow, 0);
                this.cmbLinenItems.SelectedIndex = 0;
            }
            else
            {
                this.cmbLinenItems.DataSource = null;
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date: 19th Nov 2013
        /// Remarks: FillLinenCategory function fills the Linen Items
        ///          Category on the basis of the Selected Customer and
        ///          Selected Division.
        /// </summary>
        private void FillLinenCategory()
        {
            filter = new StringBuilder();

            List<Entities.LinenItemCategory> objLinenItemCategory = new List<Entities.LinenItemCategory>();
            objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelect();

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
            {
                // Get Datatable and add one new column to it ie CustomerDivisionName
                DataTable dtLinenItemCategory = Classes.Common.ListToDataTable(objLinenItemCategory);

                dtLinenItemCategory.Columns.Add("CustomerDivision");

                foreach (DataRow dtRow in dtLinenItemCategory.Rows)
                {
                    dtRow["CustomerDivision"] = BL.CustomerDivision.GetCustomerDivision(Convert.ToInt32(VC.ToString(dtRow["CustomerDivisionID"])));
                }

                // Before filter get TotalRowCount to display on the label
                int totalRowCount = dtLinenItemCategory.Rows.Count;

                DataView dvFilter = dtLinenItemCategory.DefaultView;

                //// Create filter string
                if (this.btnSelectCustomerDivision.Text != "Select &Customer Division")
                {
                    filter.Append("CustomerDivision LIKE '%" + this.btnSelectCustomerDivision.Text.Trim().Replace("'", "''").Replace("&&", "&") + "%'");
                }
                dvFilter.RowFilter = Convert.ToString(filter);
                dtLinenItemCategory = dvFilter.ToTable();

                if ((dtLinenItemCategory != null) && (dtLinenItemCategory.Rows.Count > 0))
                {
                    this.cmbLinenType.DataSource = null;
                    this.cmbLinenType.DataSource = dtLinenItemCategory;
                    this.cmbLinenType.DisplayMember = "Name";
                    this.cmbLinenType.ValueMember = "ID";
                    DataRow categoryRow = dtLinenItemCategory.NewRow();
                    categoryRow[0] = -1;
                    categoryRow[1] = "<select Linen Item Category>";
                    dtLinenItemCategory.Rows.InsertAt(categoryRow, 0);
                    this.cmbLinenType.SelectedIndex = 0;
                    this.cmbLinenType.Enabled = false;

                }
            }
        }

        /// <summary>
        /// Written by: Ravi K  Date: 19th Nov 2013
        /// Remarks: Fills the Packing Type Drop down 
        ///          from the enumerator.
        /// </summary>
        private void FillPackingType()
        {
            BL.Customer.FillPackingTypeList(this.cboPackingTypeSelect,
                false, SelectAllEnum.All, typeof(Enums.PackingTypeEnum));
        }

        /// <summary>
        /// Created By: Ravi K      Date:16th Dec 2013
        /// Remarks: Functions set the Enable and Disabling the 
        ///          Form Controls and flags basing on the permission
        ///          Validated for creating the Cart.
        /// </summary>
        ////private void EnableButtonsOnCartCreatingUserValidated()
        ////{
        ////    this.cartNotExistingFlag = false;
        ////    this.txtCartID.Text = string.Empty;
        ////    this.txtCartID.ForeColor = Color.Black;
        ////    this.isCartManuanlyEntered = true;
        ////    this.txtCartID.Select();
        ////    ////this.EnableButtons(false);
        ////    ////this.isCartCreatingUserValid = false;
        ////    this.txtBarcodeValue.Text = string.Empty;
        ////}

        /////// <summary>
        /////// Function does settings on cancel click.
        /////// Created By  : Ravi K.    Date : 16th-Dec-2013
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>
        ////private void OnCancelClick()
        ////{
        ////    ////if (this.dgvInventoryOnHand.Rows.Count > 0)
        ////    ////{
        ////    ////    this.drResult = MessageBox.Show("Any items must be deleted first", string.Empty
        ////    ////        , MessageBoxButtons.OK);
        ////    ////    return;
        ////    ////}
        ////    ////else
        ////    ////{
        ////    ////    this.btnClose.Enabled = true;
        ////    ////    this.lblGrossNumber.Text = "0";
        ////    ////    this.lblTareNumber.Text = "0";
        ////    ////    this.lblTareWt.Text = "0";
        ////    ////    this.lblNetNumber.Text = "0";
        ////    ////    this.lblCartColor.Text = string.Empty;
        ////    ////    this.VisibleCart(false, 0, false);
        ////    ////    this.SetBackcolorOfCartColor(false, "255,255,255");
        ////    ////    this.dgvItemsList.Rows.Clear();
        ////    ////    this.dgvItemsList.Refresh();
        ////    ////    this.txtCartID.Enabled = true;
        ////    ////    this.btnSelectCartID.Enabled = true;
        ////    ////    this.btnEditCart.Enabled = true;
        ////    ////    this.txtCartID.Text = string.Empty;
        ////    ////    this.txtCartID.ForeColor = Color.Black;
        ////    ////    this.isCartManuanlyEntered = true;
        ////    ////    this.btnScale.Enabled = false;
        ////    ////    this.btnManualWtEntry.Enabled = false;
        ////    ////    this.btnNextItem.Enabled = false;
        ////    ////    this.btnNextCart.Enabled = false;
        ////    ////    this.btnCancel.Enabled = false;
        ////    ////    this.txtCartID.Select();
        ////    ////    this.btnSelectCustomer.Enabled = true;
        ////    ////    this.btnSelectCustomerDivision.Enabled = true;
        ////    ////    this.btnBag.Enabled = true;
        ////    ////    this.isWeightManualyEntered = false;
        ////    ////    this.lblRFIDCode1.Text = string.Empty;
        ////    ////    this.preservedBillingMethod = 0;

        ////    ////    if ((this.rfidData == null) && (string.IsNullOrEmpty(this.rfidData)))
        ////    ////    {
        ////    ////        this.RunRFIDThread();
        ////    ////    }
        ////    ////    else
        ////    ////    {
        ////    ////        this.CancelRFIDThread();
        ////    ////    }

        ////    ////    this.txtBarcodeValue.Text = string.Empty;
        ////    ////    this.isReadytoAssignBarcode = false;
        ////    ////    this.isBarcodeExisted = false;
        ////    ////    this.txtCartID.Text = string.Empty;
        ////    ////}
        ////    ////this.isWeightEntered = false;
        ////}

        /////// <summary>
        /////// Function calls perform action when cart textbox leave event occures.
        /////// which is not existing.
        /////// Created By  : Ravi K.    Date : 16th Dec 2013
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>
        ////private void PerformLeave()
        ////{
        ////    ////bool colorflag = true;

        ////    ////if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
        ////    ////{
        ////    ////    if (!this.CartExists())
        ////    ////    {
        ////    ////        colorflag = this.GetCartDetails();

        ////    ////        if (colorflag)
        ////    ////        {
        ////    ////            this.EnableButtons(true);
        ////    ////            pendingListflag = true;
        ////    ////            this.btnNextItem.Select();
        ////    ////        }
        ////    ////        else
        ////    ////        {
        ////    ////            this.EnableButtons(false);
        ////    ////        }
        ////    ////    }
        ////    ////    else
        ////    ////    {
        ////    ////        this.SetValueToZero();
        ////    ////        this.EnableButtons(false);

        ////    ////        this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
        ////    ////                " is currently pending manifest.", "", MessageBoxButtons.OKCancel);

        ////    ////        if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////    ////        {
        ////    ////            pendingListflag = true;
        ////    ////            this.btnEditCartContents.PerformClick();
        ////    ////            this.btnNextCart.Focus();
        ////    ////        }
        ////    ////        else
        ////    ////        {
        ////    ////            this.RunRFIDThread();
        ////    ////        }
        ////    ////    }

        ////    ////    this.cartNotExistingFlag = false;
        ////    ////}
        ////    ////else
        ////    ////{
        ////    ////    this.EnableButtons(false);

        ////    ////    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        ////    ////        , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
        ////    ////        , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
        ////    ////    objMessageForm.TopMost = true;
        ////    ////    objMessageForm.ShowDialog();

        ////    ////    this.drResult = objMessageForm.DrResult;

        ////    ////    if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////    ////    {
        ////    ////        this.CallCreateCartForm(Enums.OperationEnum.Create);

        ////    ////        if (isCartCreatingUserValid)
        ////    ////        {
        ////    ////            this.GetCartDetails();
        ////    ////        }

        ////    ////        if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////    ////        {
        ////    ////            this.cartNotExistingFlag = true;
        ////    ////            this.OnCartIDLeave();
        ////    ////            this.btnNextItem.Select();
        ////    ////        }
        ////    ////        else
        ////    ////        {
        ////    ////            this.cartNotExistingFlag = false;
        ////    ////            this.txtCartID.Text = string.Empty;
        ////    ////            this.txtCartID.ForeColor = Color.Black;
        ////    ////            this.isCartManuanlyEntered = true;
        ////    ////            this.txtCartID.Select();
        ////    ////        }
        ////    ////    }
        ////    ////    else
        ////    ////    {
        ////    ////        this.cartNotExistingFlag = false;
        ////    ////        this.txtCartID.Select();
        ////    ////    }
        ////    ////}
        ////}

        /////// <summary>
        /////// Created By: Ravi K      Date:16th Dec 2013
        /////// Remarks: this function calls the carts editor when that
        /////// </summary>
        //////private bool CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum operation)
        //////{
        ////    //bool isAssetTagAssigned = false;

        ////    //if (!string.IsNullOrEmpty(this.txtCartID.Text))
        ////    //{
        ////    //    bool ishumanCartExists = VC.ToBoolean(BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())));

        ////    //    if (VC.ToBoolean(ishumanCartExists))
        ////    //    {
        ////    //        CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
        ////    //        objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());

        ////    //        if (!string.IsNullOrEmpty(this.transponderCode))
        ////    //        {
        ////    //            objCreateCartForm.MachineReadableCartID = this.transponderCode;
        ////    //        }
        ////    //        else
        ////    //        {
        ////    //            if (this.lblRFIDCode1.Text != "RFID Code")
        ////    //            {
        ////    //                objCreateCartForm.MachineReadableCartID = this.lblRFIDCode1.Text;
        ////    //            }
        ////    //            else
        ////    //            {
        ////    //                objCreateCartForm.MachineReadableCartID = string.Empty;
        ////    //            }
        ////    //        }
        ////    //        objCreateCartForm.CartEntryModeEnum = this.cartIdentificationMode;
        ////    //        objCreateCartForm.CartBarcodeAssetTag = this.txtBarcodeValue.Text.Trim();
        ////    //        objCreateCartForm.TransactionTypeEnum = TransactionTypeEnum.CartPacker;

        ////    //        objCreateCartForm.ShowDialog();
        ////    //        this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
        ////    //        this.drResult = objCreateCartForm.DrResult;
        ////    //        this.transponderCode = string.Empty;

        ////    //        if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////    //        {
        ////    //            this.isTransponderKnown = true;
        ////    //            this.cartNotExistingFlag = false;
        ////    //            this.OnCartIDLeave();

        ////    //            if (this.drResult == System.Windows.Forms.DialogResult.Yes)
        ////    //            {
        ////    //                this.btnScale.Select();
        ////    //            }
        ////    //            else
        ////    //            {
        ////    //                this.txtCartID.Select();
        ////    //            }
        ////    //            isAssetTagAssigned = true;
        ////    //        }
        ////    //        else
        ////    //        {
        ////    //            this.EnableButtonsOnCartCreatingUserValidated();
        ////    //        }
        ////    //    }
        ////    //}
        ////    //else
        ////    //{
        ////    //    //Classes.Common.ConfirmMessageOK("Please enter Cart ID");
        ////    //    isAssetTagAssigned = false;
        ////    //    this.txtCartID.Select();
        ////    //}
        ////    //return isAssetTagAssigned;
        //////}

        /////// <summary>
        /////// Function checks for serial port object if its open first it closes it
        /////// then creates event handler for data received event of serial port
        /////// and finally opens serial port
        /////// Created By  : Suvarna S.    Date : 10-June-2011
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>        
        //////private void OnCartIDClick()
        //////{
        //////    try
        //////    {
        //////        // Get port name
        //////        string port = BL.SystemSettings.SystemSettingsSelectValue(
        //////            VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

        //////        if (!string.IsNullOrEmpty(port))
        //////        {
        //////            this.btnSelectCartID.Enabled = false;
        //////            this.btnBag.Enabled = false;
        //////            this.btnEditCart.Enabled = false;
        //////            this.btnManualWtEntry.Enabled = false;
        //////            this.btnScale.Enabled = false;
        //////            this.btnNextItem.Enabled = false;
        //////            this.btnNextCart.Enabled = false;
        //////            //this.btnPrintTicket.Enabled = false;
        //////            this.btnClose.Enabled = false;
        //////            this.btnCancel.Enabled = false;
        //////            this.btnCreateDM.Enabled = false;
        //////            this.btnRefresh.Enabled = false;
        //////            this.btnEditCartContents.Enabled = false;

        //////            Application.DoEvents();

        //////            if (serialPortRFID != null)
        //////            {
        //////                if (serialPortRFID.IsOpen)
        //////                {
        //////                    serialPortRFID.Close();
        //////                }
        //////            }

        //////            serialPortRFID = new SerialPort(port, 9600, Parity.None, 8);

        //////            serialPortRFID.Open();

        //////            string data = serialPortRFID.ReadLine();

        //////            this.btnSelectCartID.Enabled = true;
        //////            this.btnBag.Enabled = true;
        //////            this.btnEditCart.Enabled = true;
        //////            this.btnManualWtEntry.Enabled = true;
        //////            this.btnScale.Enabled = true;
        //////            this.btnNextItem.Enabled = true;
        //////            this.btnNextCart.Enabled = true;
        //////            //this.btnPrintTicket.Enabled = true;
        //////            this.btnClose.Enabled = true;
        //////            this.btnCancel.Enabled = true;

        //////            if (this.dgvPendingManifest.Rows.Count > 0)
        //////            {
        //////                this.btnCreateDM.Enabled = true;
        //////                this.btnRefresh.Enabled = true;
        //////                this.btnEditCartContents.Enabled = true;
        //////            }
        //////            else
        //////            {
        //////                this.btnCreateDM.Enabled = false;
        //////                this.btnRefresh.Enabled = false;
        //////                this.btnEditCartContents.Enabled = false;
        //////            }

        //////            int humanReadableCartID = 0;

        //////            this.transponderCode = data;

        //////            this.lblRFIDCode1.Text = (data.TrimEnd('\r'));

        //////            bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

        //////            if (isCodeValid)
        //////            {
        //////                if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
        //////                {
        //////                    humanReadableCartID =
        //////                        BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
        //////                }

        //////                this.InfoMessageCartID(VC.ToString(humanReadableCartID));

        //////                this.txtCartID.Focus();

        //////                if ((humanReadableCartID != 0)
        //////                   && (humanReadableCartID != 10000))
        //////                {
        //////                    this.cartTenThousand = false;
        //////                    this.isTransponderKnown = true;
        //////                    this.OnCartIDLeave();
        //////                }
        //////                else if (humanReadableCartID == 10000)
        //////                {
        //////                    this.cartTenThousand = true;
        //////                    this.txtCartID.Focus();
        //////                    this.txtCartID.Select();
        //////                }
        //////                else
        //////                {
        //////                    this.cartTenThousand = false;
        //////                    MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
        //////                    this.txtCartID.Text = string.Empty;
        //////                    this.txtCartID.ForeColor = Color.Black;
        //////                    this.isCartManuanlyEntered = true;
        //////                    this.txtCartID.Select();
        //////                    this.isTransponderKnown = false;

        //////                    //Added by Ravi K on 16th Oct 2013 to display the Cart Editor Screen 
        //////                    //when the xponder is unknown
        //////                    if (this.DrResult == DialogResult.OK)
        //////                    {
        //////                        this.isCallCreateCart = true;
        //////                        this.txtCartID.Focus();

        //////                        //this.CallCreateCartForm(Enums.OperationEnum.Edit);
        //////                    }
        //////                }
        //////            }
        //////            else
        //////            {
        //////                MessageBox.Show("Transponder code invalid. Try again.");
        //////                this.btnSelectCartID.Select();
        //////            }
        //////        }
        //////    }
        //////    catch (Exception ex)
        //////    {
        //////        Classes.Common.DisplayError(ex);
        //////        this.txtCartID.Select();

        //////        if (this.dgvPendingManifest.Rows.Count > 0)
        //////        {
        //////            this.btnCreateDM.Enabled = true;
        //////            this.btnRefresh.Enabled = true;
        //////            this.btnEditCartContents.Enabled = true;
        //////        }
        //////        else
        //////        {
        //////            this.btnCreateDM.Enabled = false;
        //////            this.btnRefresh.Enabled = false;
        //////            this.btnEditCartContents.Enabled = false;
        //////        }
        //////    }
        //////    finally
        //////    {
        //////        serialPortRFID.Close();
        //////    }
        //////}

        /////// <summary>
        /////// Function will cancle create cart window if cart does not exists.
        /////// Created By  : Suvarna S.    Date : 09-Apr-2011
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>
        ////private void CancelCreateCart()
        ////{
        ////    this.cartNotExistingFlag = false;
        ////    this.txtCartID.Text = string.Empty;
        ////    this.txtCartID.ForeColor = Color.Black;
        ////    this.isCartManuanlyEntered = true;
        ////    this.txtCartID.Select();
        ////    //this.EnableButtons(false);
        ////}

        /////// <summary>
        /////// Function will call create cart window if cart does not exists.
        /////// Created By  : Ravi K.    Date : 16-Dec-2013
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>
        ////////private void CallCreateCart()
        ////////{
        ////////    this.cartNotExistingFlag = false;

        ////////    if (this.isBarcodeExisted)
        ////////    {
        ////////        if (Classes.Common.ValidateCartCreatingUser())
        ////////        {
        ////////            if (this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.Create))
        ////////            {
        ////////                this.isBarcodeExisted = true;
        ////////            }
        ////////            else
        ////////            {
        ////////                this.isBarcodeExisted = false;
        ////////            }
        ////////        }
        ////////        else
        ////////        {
        ////////            Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
        ////////                "Please Consult the Owner!!!");
        ////////            this.EnableButtonsOnCartCreatingUserValidated();
        ////////        }
        ////////    }
        ////////    else
        ////////    {
        ////////        if (this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View))
        ////////        {
        ////////            this.isBarcodeExisted = true;
        ////////        }
        ////////        else
        ////////        {
        ////////            this.isBarcodeExisted = false;
        ////////            this.isReadytoAssignBarcode = false;
        ////////        }
        ////////    }
        ////////}

        /////// <summary>
        /////// Added by : Ravi K       Date: 27th Sep 2013
        /////// Remarks: Function is called when the barcode is identified in the 
        ///////          db and retrieved the details relevant to the scanned barcode
        ///////          tag.
        /////// </summary>
        /////// <returns></returns>
        ////////private bool OnBarcodeCartIDLeave()
        ////////{
        ////////    if (!string.IsNullOrEmpty(this.txtBarcodeValue.Text))
        ////////    {
        ////////        this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDByBarcode(this.txtBarcodeValue.Text.Trim());

        ////////        if (this.humanReadableCartID != 0)
        ////////        {
        ////////            // Set color of cart id text.
        ////////            if (Convert.ToBoolean(this.isCartManuanlyEntered))
        ////////            {
        ////////                string machReadableCart = BL.Cart.GetMachineReadableCartIDByBarcode(this.txtCartID.Text.Trim());

        ////////                if (!string.IsNullOrEmpty(machReadableCart))
        ////////                {
        ////////                    this.txtCartID.ForeColor = Color.Red;
        ////////                }
        ////////                else
        ////////                {
        ////////                    this.txtCartID.ForeColor = Color.Purple;
        ////////                }
        ////////            }
        ////////            else
        ////////            {
        ////////                this.txtCartID.ForeColor = Color.Black;
        ////////            }


        ////////            this.isBarcodeExisted = VC.ToBoolean(BL.Cart.CheckHumanRedableIDExists(VC.ToString(this.txtBarcodeValue.Text.Trim())));

        ////////            if (this.isBarcodeExisted)
        ////////            //|| (BL.Cart.CheckBarcodeIDExists(this.txtBarcodeValue.Text.Trim())))
        ////////            {
        ////////                List<Entities.Cart> objCart = new List<Entities.Cart>();
        ////////                objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

        ////////                if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
        ////////                {
        ////////                    if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        ////////                    {
        ////////                        this.PerformLeave();
        ////////                    }
        ////////                    else
        ////////                    {
        ////////                        this.CallCreateCartForm(OperationEnum.Edit);
        ////////                        //Added by Ravi K on 13th Aug 2013 to avoid further processing 
        ////////                        //of carts when the user is not permitted to create the cart.
        ////////                        if (isCartCreatingUserValid)
        ////////                        {
        ////////                            this.PerformLeave();
        ////////                        }
        ////////                    }
        ////////                }
        ////////                else
        ////////                {
        ////////                    //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
        ////////                    string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

        ////////                    //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
        ////////                    MessageBox.Show(note[0] + " Please call Richard immediately.");
        ////////                    this.EnableButtons(false);
        ////////                    this.cartLeaveFlag = false;
        ////////                    this.RunRFIDThread();
        ////////                }
        ////////            }
        ////////        }
        ////////        else
        ////////        {
        ////////            if (!this.isReadytoAssignBarcode)
        ////////            {

        ////////                this.EnableButtons(false);
        ////////                //Written By Ravi K on 26th Sep 2013 to validate and the cart 
        ////////                //and display relevant message.
        ////////                string cartMessage = string.Empty;
        ////////                string buttonText = string.Empty;

        ////////                if (!isHumanReadableCartIDExists)
        ////////                {
        ////////                    cartMessage = "Cart does not exist.";
        ////////                    buttonText = "Create";
        ////////                }
        ////////                else
        ////////                {
        ////////                    cartMessage = "Cart's Barcode Does Not Exist";
        ////////                    buttonText = "Add Barcode";
        ////////                    this.isBarcodeExisted = false;
        ////////                }

        ////////                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        ////////               , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
        ////////               , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
        ////////                objMessageForm.TopMost = true;
        ////////                objMessageForm.ShowDialog();

        ////////                this.drResult = objMessageForm.DrResult;

        ////////                if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////////                {
        ////////                    this.isReadytoAssignBarcode = true;
        ////////                    this.txtCartID.Select();
        ////////                    this.CallCreateCart();
        ////////                }
        ////////                else
        ////////                {
        ////////                    this.txtBarcodeValue.Text = string.Empty;
        ////////                    this.CancelCreateCart();
        ////////                    this.isReadytoAssignBarcode = false;
        ////////                }
        ////////            }
        ////////        }
        ////////    }
        ////////    else
        ////////    {
        ////////        this.cartLeaveFlag = false;
        ////////    }
        ////////    return this.cartLeaveFlag;
        ////////}


        /////// <summary>
        /////// Function sets value to entity object.
        /////// Created By  : Ravi K  Date : 16-Dec-2013
        ///////Remarks:  
        /////// </summary>
        ////////private void SetValues(bool netWtFlag)
        ////////{
        ////////    this.objOutgoingClean = new Entities.OutgoingClean();

        ////////    if (!this.btnEditLastCartClicked)
        ////////    {
        ////////        this.objOutgoingClean.OutgoingCleanNumber = BL.OutgoingClean.GetNextOutgoingCleanNumber();
        ////////    }
        ////////    else
        ////////    {
        ////////        this.objOutgoingClean.OutgoingCleanNumber = this.OutgoingCleanNumber;
        ////////    }
        ////////    this.outgoingCleanNumber = this.objOutgoingClean.OutgoingCleanNumber;
        ////////    this.objOutgoingClean.LinenTypeID = this.linenTypeID;
        ////////    this.objOutgoingClean.CustomerID = this.customerID;
        ////////    this.objOutgoingClean.CustomerDivisionID = this.divisionID;
        ////////    this.objOutgoingClean.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            
        ////////    this.humanReadableCartID = this.objOutgoingClean.HumanReadableCartID;
        ////////    this.objOutgoingClean.MachineReadableCartID = string.Empty;
        ////////    this.objOutgoingClean.CartsCompleted = VC.ToInt32(0);
        ////////    this.objOutgoingClean.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);

        ////////    if (netWtFlag)
        ////////    {
        ////////        this.objOutgoingClean.NetWeight = VC.ToDecimal(this.lblNetNumber.Text);
        ////////    }
        ////////    else
        ////////    {
        ////////        this.objOutgoingClean.NetWeight = 0;
        ////////    }

        ////////    if (this.txtCartID.Text != "-1")
        ////////    {
        ////////        this.objOutgoingClean.TareWeight = VC.ToDecimal(this.lblTareNumber.Text);
        ////////    }
        ////////    else
        ////////    {
        ////////        this.objOutgoingClean.TareWeight = 0;
        ////////    }

        ////////    this.objOutgoingClean.CartColor = this.lblCartColor.Text.Trim();

        ////////    this.objOutgoingClean.IsCartManualyEntered = this.isCartManuanlyEntered;

        ////////    if (!this.btnEditLastCartClicked)
        ////////    {
        ////////        this.objOutgoingClean.CCTNumber = BL.OutgoingClean.GetNextCCTNumber();
        ////////    }
        ////////    else
        ////////    {
        ////////        this.objOutgoingClean.CCTNumber = this.cctNumber;
        ////////    }

        ////////    //changed by Ravi K on 29th Oct 2013 to retain the back color of the 
        ////////    //carts processed thru CP to be Pink in CS.
        ////////    if ((this.machineName == "CP1") || (this.machineName == "cp1")
        ////////        || (this.machineName == "Cp1") || (this.machineName == "cP1"))
        ////////    {
        ////////        this.objOutgoingClean.IsProcessed = false;
        ////////    }
        ////////    else
        ////////    {
        ////////        this.objOutgoingClean.IsProcessed = true;
        ////////    }
        ////////}

        ////int latestGrWt = 0;
        /////// <summary>
        /////// Function will perform next click action
        /////// when the gross wt is greater that tare wt.
        /////// Created By  : Suvarna S.    Date : 20-Apr-2011
        /////// Modified By : Ravi K        Date : 08th Oct 2013
        /////// Mod Reason  : Added line to make barcode textbox empty
        ///////               after completing the cart processing.
        /////// </summary>
        ////////private void PerformNextCartClick(object sender, EventArgs e)
        ////////{
        ////////    if (this.dgvItemsList.Rows.Count > 0)
        ////////    {
        ////////        if (this.scaleClickFlag)
        ////////        {
        ////////            this.PerformScale(sender, e);

        ////////            this.isWeightManualyEntered = false;

        ////////            this.preservedRfidData = this.rfidData;

        ////////            this.txtCartID.Text = string.Empty;
        ////////            this.txtCartID.ForeColor = Color.Black;
        ////////            this.isCartManuanlyEntered = true;
        ////////            this.lblRFIDCode1.Text = string.Empty;
        ////////            this.rfidData = string.Empty;
        ////////            this.txtBarcodeValue.Text = string.Empty;

        ////////            if (!this.readingWeight)
        ////////            {
        ////////                latestGrWt = this.GetScaleWeight();
        ////////            }
        ////////            else
        ////////            {
        ////////                latestGrWt = this.grossWeight;
        ////////            }

        ////////            if ((!string.IsNullOrEmpty(Convert.ToString(latestGrWt)))
        ////////                && (Convert.ToString(latestGrWt) != "0"))
        ////////            {
        ////////                if (bwReadScaleWt != null)
        ////////                {
        ////////                    bwReadScaleWt.WorkerSupportsCancellation = true;
        ////////                    bwReadScaleWt.CancelAsync();
        ////////                    bwReadScaleWt.Dispose();
        ////////                }

        ////////                bwReadScaleWt = new BackgroundWorker();
        ////////                bwReadScaleWt.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
        ////////                bwReadScaleWt.RunWorkerCompleted +=
        ////////                    new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
        ////////                bwReadScaleWt.RunWorkerAsync();
        ////////            }
        ////////            else
        ////////            {
        ////////                this.RunRFIDThread();
        ////////            }
        ////////        }
        ////////        else
        ////////        {
        ////////            Classes.Common.ShowMessage(
        ////////            "Weigh cart to prior to removing from scale.");
        ////////            this.btnScale.Select();
        ////////        }
        ////////    }
        ////////    else
        ////////    {
        ////////        if ((this.grossWeight == VC.ToInt32(this.lblTareNumber.Text.Trim()))
        ////////            || (this.grossWeight == 0))
        ////////        {
        ////////            this.PerformInsertIfGrossWtIsZero(sender, e);
        ////////        }
        ////////        else if ((this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim()))
        ////////            && (this.dgvItemsList.Rows.Count == 0))
        ////////        {
        ////////            this.PerformInsertIfGrossWtIsGreaterThanTareWt(sender, e);
        ////////        }
        ////////    }
        ////////}

        /////// <summary>
        /////// Function does necessary settings after inserting current data for outgoing clean.
        /////// Created By  : Ravi K.    Date : 16-Dec-2013
        /////// Modified By :               Date :
        /////// Mod Reason  :
        /////// </summary>
        ////private void NextCartSettings()
        ////{
        ////    //this.btnSelectCustomer.Enabled = true;
        ////    //this.btnSelectCustomerDivision.Enabled = true;
        ////    //this.btnSelectCartID.Enabled = true;
        ////    //this.btnEditCart.Enabled = true;
        ////    //this.btnBag.Enabled = true;
        ////    //this.txtCartID.Enabled = true;
        ////    //this.btnNextCart.Enabled = true;
        ////    //this.btnPrintTicket.Enabled = true;
        ////    //this.btnScale.Enabled = true;
        ////    //this.btnManualWtEntry.Enabled = true;
        ////    //this.btnClose.Enabled = true;
        ////    //this.preserverdHumanReadableCartID = Convert.ToInt32(this.txtCartID.Text.Trim());
        ////    //this.txtCartID.Text = string.Empty;
        ////    //this.txtCartID.ForeColor = Color.Black;
        ////    //this.isCartManuanlyEntered = true;
        ////    //this.lblCartColor.Text = string.Empty;
        ////    //this.VisibleCart(false, 0, false);
        ////    //this.SetBackcolorOfCartColor(false, "255,255,255");            
        ////    //this.btnEditLastCart.Enabled = true;

        ////    //this.lblGrossNumber.Text = "0";
        ////    //this.lblNetNumber.Text = "0";
        ////    //this.lblTareNumber.Text = "0";
        ////    //this.lblTareWt.Text = "0";
        ////    //this.dgvItemsList.Rows.Clear();

        ////    //this.txtCartID.Select();

        ////    //this.GetPendingManifestCartsForCustomerAndDivision(false);
        ////}

        ////private void ModifyCartContents()
        ////{
        ////    this.editCartContents = true;
        ////    this.scaleClickFlag = true;

        ////    this.EnableDisableControls(true);
        ////    this.EnableButtons(true);

        ////    List<Entities.OutgoingCleanView> objOutgoingCleanView = new List<OutgoingCleanView>();
        ////    objOutgoingCleanView = BL.OutgoingClean.OutgoingCleanViewSelectForOutgoingCleanNumber(
        ////        this.outgoingCleanNumber);

        ////    DataTable dtOutgoingCleanHeaderInfo = Classes.Common.ListToDataTable(objOutgoingCleanView);

        ////    if ((dtOutgoingCleanHeaderInfo != null) && (dtOutgoingCleanHeaderInfo.Rows.Count > 0))
        ////    {
        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"])))
        ////        {
        ////            this.customerID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerID"]);
        ////            this.btnSelectCustomer.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["DeliverToName"]);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"])))
        ////        {
        ////            this.divisionID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["CustomerDivisionID"]);
        ////            this.btnSelectCustomerDivision.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["Division"]);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"])))
        ////        {
        ////            this.isCartManuanlyEntered = Convert.ToBoolean(dtOutgoingCleanHeaderInfo.Rows[0]["IsCartManualyEntered"]);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"])))
        ////        {
        ////            this.humanReadableCartID = Convert.ToInt32(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);
        ////            this.txtCartID.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["HumanReadableCartID"]);

        ////            if (this.isCartManuanlyEntered)
        ////            {
        ////                string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text));

        ////                if (!string.IsNullOrEmpty(machID))
        ////                {
        ////                    this.txtCartID.ForeColor = Color.Red;
        ////                }
        ////                else
        ////                {
        ////                    this.txtCartID.ForeColor = Color.Purple;
        ////                }
        ////            }
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"])))
        ////        {
        ////            this.machineReadableCartID = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["MachineReadableCartID"]);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])))
        ////        {
        ////            this.grossWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
        ////                                dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
        ////            this.grossWeightOfCartContentChange = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
        ////                                                    dtOutgoingCleanHeaderInfo.Rows[0]["GrossWeight"])));
        ////            this.lblGrossNumber.Text = Convert.ToString(this.grossWeight);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])))
        ////        {
        ////            this.tareWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
        ////                dtOutgoingCleanHeaderInfo.Rows[0]["TareWeight"])));
        ////            this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
        ////            this.lblTareWt.Text = Convert.ToString(this.tareWeight);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])))
        ////        {
        ////            this.netWeight = Convert.ToInt32(Math.Truncate(Convert.ToDecimal(
        ////                dtOutgoingCleanHeaderInfo.Rows[0]["NetWeight"])));
        ////            this.lblNetNumber.Text = Convert.ToString(this.netWeight);
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"])))
        ////        {
        ////            this.lblCartColor.Text = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["CartColor"]);

        ////            this.cartColor = Convert.ToString(dtOutgoingCleanHeaderInfo.Rows[0]["ColorVisual"]);
        ////            this.VisibleCart(true, 0, false);
        ////            this.SetBackcolorOfCartColor(true, this.cartColor);
        ////        }

        ////        this.dgvItemsList.Rows.Clear();

        ////        List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItemsView =
        ////            new List<vwOutgoingCleanLinenItem>();
        ////        objOutgoingCleanLinenItemsView = BL.OutgoingClean.
        ////            OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(this.outgoingCleanNumber);

        ////        DataTable dtOutgoingCleanDetailInfo = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsView);

        ////        if ((dtOutgoingCleanDetailInfo != null) && (dtOutgoingCleanDetailInfo.Rows.Count > 0))
        ////        {
        ////            int preservedBillMethod = 0;

        ////            foreach (DataRow dtRow in dtOutgoingCleanDetailInfo.Rows)
        ////            {
        ////                this.dgvItemsList.Rows.Add();
        ////                DataGridViewRow dgvRow = this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1];

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItem"])))
        ////                {
        ////                    dgvRow.Cells["Item"].Value = dtRow["LinenItem"];
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["Item"].Value = "Sub Total";
        ////                    dgvRow.Cells["Item"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        ////                    Font fnt = new System.Drawing.Font("Sans Serif", 9, FontStyle.Bold);
        ////                    dgvRow.Cells["Item"].Style.Font = fnt;
        ////                    dgvRow.Cells["NetWeight1"].Style.Font = fnt;
        ////                }

        ////                if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
        ////                    && (VC.ToString(dtRow["Quanity"]) != "0"))
        ////                {
        ////                    dgvRow.Cells["Qty"].Value = dtRow["Quanity"];
        ////                    this.quantity = Convert.ToInt32(dtRow["Quanity"]);
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["Qty"].Value = string.Empty;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
        ////                {
        ////                    if (Convert.ToInt32(dtRow["BillingMethod"]) == 1)
        ////                    {
        ////                        dgvRow.Cells["txtCalculated"].Value = "C";
        ////                    }
        ////                    else
        ////                    {
        ////                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["Quanity"])))
        ////                        && (VC.ToString(dtRow["Quanity"]) != "0"))
        ////                        {
        ////                            dgvRow.Cells["txtCalculated"].Value = "E";
        ////                        }
        ////                        else
        ////                        {
        ////                            dgvRow.Cells["txtCalculated"].Value = string.Empty;
        ////                        }
        ////                    }
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["txtCalculated"].Value = string.Empty;
        ////                }

        ////                if ((!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
        ////                    && (VC.ToString(dtRow["NetWeight"]) != "0")
        ////                    && (VC.ToString(dtRow["NetWeight"]) != "0.00"))
        ////                {
        ////                    dgvRow.Cells["NetWeight1"].Value = VC.ToString(Math.Truncate(Convert.
        ////                                                        ToDecimal(dtRow["NetWeight"])));
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["NetWeight1"].Value = string.Empty;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItemID"])))
        ////                {
        ////                    dgvRow.Cells["ItemID"].Value = dtRow["LinenItemID"];
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["ItemID"].Value = string.Empty;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["AvgCleanPcWeight"])))
        ////                {
        ////                    dgvRow.Cells["AvgClPcWeight1"].Value = dtRow["AvgCleanPcWeight"];
        ////                    this.avgClPcWeight = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["AvgClPcWeight1"].Value = string.Empty;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["BillingMethod"])))
        ////                {
        ////                    dgvRow.Cells["BillMethod"].Value = dtRow["BillingMethod"];
        ////                    preservedBillMethod = Convert.ToInt32(dtRow["BillingMethod"]);
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["BillMethod"].Value = preservedBillMethod;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["CostPerPoundInDollar"])))
        ////                {
        ////                    dgvRow.Cells["ProcessCharge"].Value = dtRow["CostPerPoundInDollar"];
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["ProcessCharge"].Value = string.Empty;
        ////                }

        ////                if (!string.IsNullOrEmpty(VC.ToString(dtRow["IsSingleItem"])))
        ////                {
        ////                    dgvRow.Cells["IsSingleItem"].Value = dtRow["IsSingleItem"];
        ////                }
        ////                else
        ////                {
        ////                    dgvRow.Cells["IsSingleItem"].Value = string.Empty;
        ////                }

        ////                dgvRow.Cells["Scaled"].Value = "1";
        ////                //Added by Ravi K on 23rd Aug 2013 to mark tinywt's.
        ////                dgvRow.Cells["IsTinyWt"].Value = "0";

        ////                this.dgvItemsList.Rows[this.dgvItemsList.Rows.Count - 1].Selected = true;

        ////                this.weight = VC.ToInt32(this.quantity * this.avgClPcWeight);
        ////            }
        ////        }
        ////    }

        ////    decimal totNetWt = 0;

        ////    foreach (DataGridViewRow row in this.dgvItemsList.Rows)
        ////    {
        ////        // Reason   : To add data for calculated wt and percentage in item list
        ////        int qty = 0;
        ////        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["Qty"].Value)))
        ////        {
        ////            qty = Convert.ToInt32(row.Cells["Qty"].Value);
        ////        }

        ////        decimal avgClPcWt = 0;

        ////        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["AvgClPcWeight1"].Value)))
        ////        {
        ////            avgClPcWt = Convert.ToDecimal(row.Cells["AvgClPcWeight1"].Value);
        ////        }

        ////        decimal netWt = 0;

        ////        if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["NetWeight1"].Value)))
        ////        {
        ////            netWt = Convert.ToDecimal(row.Cells["NetWeight1"].Value);
        ////        }

        ////        if (qty > 0)
        ////        {
        ////            row.Cells["CalculatedWt"].Value = Math.Round((qty * avgClPcWt), 1);
        ////            decimal percentage = 0;

        ////            if (netWt > 0)
        ////            {
        ////                percentage = Math.Round((((qty * avgClPcWt) / netWt) - 1) * 100, 1);
        ////            }
        ////            else
        ////            {
        ////                percentage = Math.Round((Convert.ToDecimal(0) * 100), 1);
        ////                totNetWt = totNetWt + (qty * avgClPcWt);
        ////            }

        ////            if (percentage < 0)
        ////            {
        ////                row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
        ////                row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
        ////            }
        ////            else
        ////            {
        ////                if (netWt > 0)
        ////                {
        ////                    row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
        ////                    row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

        ////                    if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
        ////                    {
        ////                        row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
        ////                    }
        ////                }
        ////            }
        ////        }
        ////        else
        ////        {
        ////            row.Cells["CalculatedWt"].Value = Math.Round(totNetWt, 1);

        ////            decimal percentage = 0;
        ////            decimal netWt1 = Convert.ToDecimal(row.Cells["NetWeight1"].Value);

        ////            percentage = Math.Round((((totNetWt) / netWt1) - 1) * 100, 1);

        ////            if (percentage < 0)
        ////            {
        ////                row.Cells["Percentage"].Value = Convert.ToString(percentage) + "%";
        ////                row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);
        ////            }
        ////            else
        ////            {
        ////                row.Cells["Percentage"].Value = "+" + Convert.ToString(percentage) + "%";
        ////                row.Cells["PercentageCalculation"].Value = Convert.ToString(percentage);

        ////                if (!Convert.ToString(row.Cells["Percentage"].Value).Contains('.'))
        ////                {
        ////                    row.Cells["Percentage"].Value = "+0." + Convert.ToString(percentage) + "%";
        ////                }
        ////            }
        ////        }

        ////        if (!string.IsNullOrEmpty(VC.ToString(row.Cells["PercentageCalculation"].Value)))
        ////        {
        ////            double percentageCalculation = Convert.ToDouble(row.Cells["PercentageCalculation"].Value);

        ////            if (percentageCalculation < 0)
        ////            {
        ////                percentageCalculation = percentageCalculation * -1;
        ////            }

        ////            if ((Convert.ToDouble(percentageCalculation) >= 0)
        ////                && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(2.5)))
        ////            {
        ////                row.Cells["Percentage"].Style.ForeColor = Color.DarkGreen;
        ////                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
        ////                row.Cells["Percentage"].Style.Font = style;
        ////            }
        ////            else if ((Convert.ToDouble(percentageCalculation) > Convert.ToDouble(2.5))
        ////                && (Convert.ToDouble(percentageCalculation) <= Convert.ToDouble(5)))
        ////            {
        ////                row.Cells["Percentage"].Style.ForeColor = Color.Blue;
        ////                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
        ////                row.Cells["Percentage"].Style.Font = style;
        ////            }
        ////            else if (Convert.ToDouble(percentageCalculation) > Convert.ToDouble(5))
        ////            {
        ////                row.Cells["Percentage"].Style.ForeColor = Color.DarkRed;
        ////                Font style = new System.Drawing.Font("Arial", 10, FontStyle.Bold);
        ////                row.Cells["Percentage"].Style.Font = style;
        ////            }
        ////        }
        ////    }
        ////}

        /////// <summary>
        /////// Created By: Ravi K      Date: 30th Sep 2013
        /////// Remarks: this function is called when the Cart ID text Box
        ///////          event is called in the case where the Human Redable CartID
        ///////          is existed in database.
        /////// </summary>
        /////// <returns></returns>
        ////private bool OnCartLeaveEvent()
        ////{
        ////    string machReadableCart = string.Empty;

        ////    if (!string.IsNullOrEmpty(this.txtCartID.Text))
        ////    {
        ////        // Set color of cart id text.
        ////        if (Convert.ToBoolean(this.isCartManuanlyEntered))
        ////        {
        ////            machReadableCart = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

        ////            if (!string.IsNullOrEmpty(machReadableCart))
        ////            {
        ////                this.txtCartID.ForeColor = Color.Red;
        ////            }
        ////            else
        ////            {
        ////                this.txtCartID.ForeColor = Color.Purple;
        ////            }
        ////        }
        ////        else
        ////        {
        ////            this.txtCartID.ForeColor = Color.Black;
        ////        }

        ////        bool isHumanReadableCartIDExists = false;
        ////        isHumanReadableCartIDExists = BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim()));

        ////        if (isHumanReadableCartIDExists)
        ////        //|| (BL.Cart.CheckBarcodeIDExists(this.txtBarcodeValue.Text.Trim())))
        ////        {
        ////            List<Entities.Cart> objCart = new List<Entities.Cart>();
        ////            objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

        ////            if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
        ////            {
        ////                //Added by Ravi K on 16th Oct 2013 to validate the xponder and if not identified then alert
        ////                //user to assign the xponder to the cart.
        ////                #region Validation for Unknown Xponder

        ////                if ((machReadableCart == this.lblRFIDCode1.Text) && (!string.IsNullOrEmpty(machReadableCart)))
        ////                {
        ////                    if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        ////                    {
        ////                        this.PerformLeave();
        ////                    }
        ////                    else
        ////                    {
        ////                        this.CallCreateCartForm(OperationEnum.Edit);
                                
        ////                        if (isCartCreatingUserValid)
        ////                        {
        ////                            this.PerformLeave();
        ////                        }
        ////                    }
        ////                }
                       
        ////                else
        ////                {
        ////                    //as required to open Cart Editor screen when an unknown xponder appears.
        ////                    if ((this.isTransponderKnown) && (!(string.IsNullOrEmpty(this.transponderCode))))
        ////                    {
        ////                        this.PerformLeave();
        ////                    }
        ////                    else if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        ////                    {
        ////                        this.PerformLeave();
        ////                    }
        ////                    else
        ////                    {
        ////                        this.CallCreateCartForm(OperationEnum.View);

        ////                        if (isCartCreatingUserValid)
        ////                        {
        ////                            this.PerformLeave();
        ////                        }
        ////                    }
        ////                }
        ////                #endregion Validation for Unknown Xponder
        ////            }
        ////            else
        ////            {
        ////                string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

        ////                MessageBox.Show(note[0] + " Please call Richard immediately.");
        ////                this.EnableButtons(false);
        ////                this.cartLeaveFlag = false;
        ////                this.RunRFIDThread();
        ////            }
        ////        }
        ////        else
        ////        {
        ////            this.EnableButtons(false);
        ////            string cartMessage = string.Empty;
        ////            string buttonText = string.Empty;

        ////            if (!isHumanReadableCartIDExists)
        ////            {
        ////                cartMessage = "Cart does not exist.";
        ////                buttonText = "Create";
        ////            }
        ////            else
        ////            {
        ////                cartMessage = "Cart's Barcode Does Not Exist";
        ////                buttonText = "Add Barcode";
        ////                this.isBarcodeExisted = false;
        ////            }

        ////            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        ////           , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
        ////           , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
        ////            objMessageForm.TopMost = true;
        ////            objMessageForm.ShowDialog();

        ////            this.drResult = objMessageForm.DrResult;

        ////            if (this.drResult == System.Windows.Forms.DialogResult.OK)
        ////            {
        ////                this.CallCreateCart();
        ////            }
        ////            else
        ////            {
        ////                this.CancelCreateCart();
        ////            }
        ////        }
        ////    }
        ////    else
        ////    {
        ////        this.cartLeaveFlag = false;
        ////    }
        ////    return cartLeaveFlag;
        ////}

        #endregion Functions
        #region Text Events
        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            ////try
            ////{
            ////    if (!string.IsNullOrEmpty(this.txtCartID.Text))
            ////    {
            ////        if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
            ////        {
            ////            if (!this.cartNotExistingFlag)
            ////            {

            ////                if (!isReadytoAssignBarcode)
            ////                {
            ////                    if (!String.IsNullOrEmpty(txtBarcodeValue.Text))
            ////                    {
            ////                        this.CallCartCreateAfterValidatedforBarcode(OperationEnum.View);
            ////                    }
            ////                    else
            ////                    {
            ////                        this.lblCartColor.Text = string.Empty;
            ////                        this.VisibleCart(false, 0, false);
            ////                        this.SetBackcolorOfCartColor(false, "255,255,255");

            ////                        this.cartLeaveFlag = false;
            ////                        this.OnCartIDLeave();
            ////                    }
            ////                }
            ////                else
            ////                {
            ////                    this.lblCartColor.Text = string.Empty;
            ////                    this.VisibleCart(false, 0, false);
            ////                    this.SetBackcolorOfCartColor(false, "255,255,255");

            ////                    this.cartLeaveFlag = false;
            ////                    this.OnCartIDLeave();
            ////                }
            ////            }
            ////        }
            ////    }
            ////    else
            ////    {
            ////        //if (e.KeyCode != Keys.Tab)
            ////        //{
            ////        //    if (e.KeyCode == Keys.Enter)
            ////        //    {
            ////        //        this.EnableButtons(false);
            ////        //        MessageBox.Show("Please enter Cart ID#");
            ////        //    }
            ////        //}
            ////    }

            ////    //this.InsertEventlog("txtCartID_KeyDown");
            ////}
            ////catch (Exception ex)
            ////{
            ////    Classes.Common.DisplayError(ex);
            ////}
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                //this.OnCancelClick();

                //this.InsertEventlog("btnCancel_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Text Events

        #region buttons
        /// <summary>
        /// Created By : Ravi K        Date: 16th Dec 2013
        /// Remarks: 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    this.btnCancel.Enabled = true;

            //    if (this.SaveDataBeforeClosingForm())
            //    {
            //        //if (this.Text.Contains("Clean Shipping"))
            //        //{
            //        //    this.Close();
            //        //    //Added by Ravi K on 31st Aug 2013 as there was chance for the RFID to 
            //        //    //Keep trying to read the RFID. So, to avoid future references to RFID Comm.
            //        //    // when once the form is closed, this was implemented.
            //        //    this.CancelRFIDThread();
            //        //    NewOCForm objNewOCForm = new NewOCForm(this.Text.Replace("\\Clean Shipping\\Cart Packer[Create]", ""));
            //        //    objNewOCForm.CustomerID = this.CustomerID;
            //        //    objNewOCForm.CustomerName = this.CustomerName;
            //        //    objNewOCForm.ScreenOpenedFrom = this.Text;
            //        //    objNewOCForm.IsOpenedFromCP = true;
            //        //}
            //        //else
            //        //{
            //            this.Close();
            //        //}
            //    }
            //    this.isReadytoAssignBarcode = false;
            //    this.isBarcodeExisted = false;
            //    this.InsertEventlog("btnClose_Click");
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}

        }
        

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (this.ValidateForm())
            //    {
            //        this.PerformNextCartClick(sender, e);
            //        this.editCartContents = false;
            //        Cursor.Position = new Point(440, 665);
            //        this.isWeightEntered = false;
            //        this.isReadytoAssignBarcode = false;
            //    }

            //    this.InsertEventlog("btnNextCart_Click");
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
            //finally
            //{                
            //    this.btnSelectCustomer.Enabled = true;
            //    this.btnSelectCustomerDivision.Enabled = true;
            //    this.txtCartID.Enabled = true;
            //}
        }
        #endregion buttons
    }
}
