using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using System.IO.Ports;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CartsCreateForm.cs - File name : This class file is the code behind file 
    /// for CartsCreateForm, which is used to create, edit Carts
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 06-Dec-2010
    /// Modified By     : Suvarna S.
    /// Modified Date   : 07-Feb-2011
    /// Modified Reason : Combined create and edit cart funcationality on single form.
    /// </history>

    public partial class CartCreateForm : BaseForm
    {
        #region Private variables

        private int id;
        private OperationEnum operation;
        private DialogResult drResult;
        private Cart cart;
        private int humanReadableCartID;
        private int tareWeight;
        private string cartColor;
        private List<Cart> objCart;
        private string caption = string.Empty;
        private bool formLoadCompleteFlag;
        private int rColor = 0;
        private int gColor = 0;
        private int bColor = 0;
        private int existingLocation = 0;
        private int existingLocationID = 0;
        private delegate void InfoMessageDel(String info);
        private bool hangerBar;
        private int swivelQuantity;
        private string machineReadableCartID = string.Empty;
        private static SerialPort serialPort;
        private string scannedItemBarcode;
        private string cartBarcodeAssetTag = string.Empty;
        private string linenMaster;
        private TransactionTypeEnum transactionTypeEnum;
        private CartEntryModeEnum cartEntryModeEnum;
        private CartStatusEnum cartStatusEnum;
        private int cartStatus = 0;
        #endregion Private variables

        #region Public properties

        public int ID
        {
            set
            {
                this.id = value;
            }
            get
            {
                return this.id;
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

        public Cart Cart
        {
            set
            {
                this.cart = value;
            }
            get
            {
                return this.cart;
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

        public string CartColor
        {
            set
            {
                this.cartColor = value;
            }
            get
            {
                return this.cartColor;
            }
        }

        public bool HangerBar
        {
            set
            {
                this.hangerBar = value;
            }
            get
            {
                return this.hangerBar;
            }
        }

        public int SwivelQuantity
        {
            set
            {
                this.swivelQuantity = value;
            }
            get
            {
                return this.swivelQuantity;
            }
        }

        public string CartBarcodeAssetTag
        {
            set
            {
                this.cartBarcodeAssetTag = value;
            }
            get
            {
                return this.cartBarcodeAssetTag;
            }
        }

        public string LinenMaster
        {
            set
            {
                this.linenMaster = value;
            }
            get
            {
                return this.linenMaster;
            }
        }

        public TransactionTypeEnum TransactionTypeEnum
        {
            set
            {
                this.transactionTypeEnum = value;
            }

            get
            {
                return this.transactionTypeEnum;
            }
        }

        public CartEntryModeEnum CartEntryModeEnum
        {
            set
            {
                this.cartEntryModeEnum = value;
            }

            get
            {
                return this.cartEntryModeEnum;
            }
        }
        #endregion Public properties

        #region Constructors

        public CartCreateForm()
        {
            InitializeComponent();
        }

        public CartCreateForm(OperationEnum Mode, string menu)
        {
            InitializeComponent();
            this.operation = Mode;
            this.caption = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// Created By  : Suvarna S.    Date : 02-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public void DisableInViewMode()
        {
            this.txtHumanReadableCartID.Enabled = false;
            this.txtBarcodeAssetTag.Enabled = false;
            this.txtColor.Enabled = false;
            this.txtNotes.Enabled = false;
            this.txtTareWeightPounds.Enabled = false;
            this.txtModelNo.Enabled = false;
            this.txtBarcodeAssetTag.Enabled = false;
            this.txtLinenMaster.Enabled = false;
            this.txtReadRFIDTransponder.Enabled = false;
            this.cboColor.Enabled = false;
            this.cboManufacturer.Enabled = false;
            this.cboSize.Enabled = false;
            this.dtpDateInService.Enabled = false;
            this.dtpDateInspected.Enabled = false;
            this.dtpDateOutOfService.Enabled = false;
            this.dtpDateTareWeightVerified.Enabled = false;
            this.dtpModified.Enabled = false;
            this.dtpCreated.Enabled = false;
            this.cboLocation.Enabled = false;
            this.rdoHandgerBarYes.Enabled = false;
            this.rdoHandgerBarNo.Enabled = false;
            this.rdoBrandedYes.Enabled = false;
            this.rdoBrandedNo.Enabled = false;
            this.rdo2.Enabled = false;
            this.rdo3.Enabled = false;
            this.rdo4.Enabled = false;
            this.rdoYes.Enabled = false;
            this.rdoNo.Enabled = false;
            //grpCartDetails.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form for input.
        /// Created By  : Suvarna S.    Date : 07-Dec-2010
        /// Modified By : Suvarna S.    Date : 07-Feb-2011        
        /// Mod Reason  : Combined insert and update functionality on single form 
        /// Modified By : Ravi K.       Date : 04-sep-2013        
        /// Mod Reason  : Added additional validation for reasonable 
        ///               Tare weights.
        /// </summary>        
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            errorProvider.Clear();

            if (VC.ToInt32(this.txtTareWeightPounds.Text.Trim()) == 0)
            {
                errorProvider.SetError(this.txtTareWeightPounds,
                    "Please enter Tare Weight (Lbs.)");
                this.txtTareWeightPounds.Select();
                validateFlag = false;
            }

            if (((this.cboColor.SelectedIndex == 0) || (this.cboColor.SelectedIndex == -1))
                    && (((string.IsNullOrEmpty(this.cboColor.Text.Trim())))
                    || (this.cboColor.Text.Trim() ==
                    VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
            {
                errorProvider.SetError(this.cboColor, "Please select Color");
                this.cboColor.Select();
                validateFlag = false;
            }
            else if (this.cboColor.Text.Trim() ==
                VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim())
            {
                errorProvider.SetError(this.cboColor, "Please select Color");
                this.cboColor.Select();
                validateFlag = false;
            }

            if ((string.IsNullOrEmpty(this.txtHumanReadableCartID.Text.Trim()))
                        || (this.txtHumanReadableCartID.Text.Trim() == "0"))
            {
                errorProvider.SetError(this.txtHumanReadableCartID,
                    "Please enter valid Human Readable Cart ID #");
                this.txtHumanReadableCartID.Select();
                validateFlag = false;
            }

            if (((this.cboSize.SelectedIndex == 0) || (this.cboSize.SelectedIndex == -1))
               && (((string.IsNullOrEmpty(this.cboSize.Text.Trim())))
               || (this.cboSize.Text.Trim() ==
               VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
            {
                errorProvider.SetError(this.cboSize, "Please select Size");
                this.cboSize.Select();
                validateFlag = false;
            }

            /*if (string.IsNullOrEmpty(this.txtLinenMaster.Text.Trim()))
            {
                errorProvider.SetError(this.txtLinenMaster, "Please enter Linen Master Barcode");
                this.txtLinenMaster.Select();
                validateFlag = false;
            }*/

            if (validateFlag)
            {
                int result = Classes.Common.CompareDates(
                    this.dtpDateInService.Value.ToShortDateString()
                    , this.dtpDateOutOfService.Value.ToShortDateString());
                if (result == 1)
                {
                    Classes.Common.ShowMessage(
                        "Date in service can not be greater than date out of service.");
                    this.dtpDateInService.Select();
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                int result1 = Classes.Common.CompareDates(
                    this.dtpDateInspected.Value.ToShortDateString()
                    , DateTime.Now.ToShortDateString());

                if (result1 == 1)
                {
                    Classes.Common.ShowMessage(
                        "Date inspected can not be greater than current date.");
                    this.dtpDateInspected.Select();
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                // Check if barcode asset tag is already used to other human readable cart id exists
                if ((!string.IsNullOrEmpty(this.txtBarcodeAssetTag.Text.Trim())) && (this.objCart != null))
                {
                    Entities.Cart CartAsset = this.objCart.Find(delegate(Entities.Cart c)
                    {
                        return c.AssetTag == VC.ToString(this.txtBarcodeAssetTag.Text.Trim()) && c.HumanRedableCartID != this.humanReadableCartID;
                    });

                    if (CartAsset != null)
                    {
                        this.txtBarcodeAssetTag.Select();
                        Classes.Common.ShowMessage(
                        "Barcode Asset Tag already exists.");
                        validateFlag = false;
                    }
                }

                if ((!string.IsNullOrEmpty(this.txtLinenMaster.Text.Trim())) && (this.objCart != null))
                {
                    Entities.Cart CartLinen = this.objCart.Find(delegate(Entities.Cart c)
                    {
                        return c.LinenMaster == VC.ToString(this.txtLinenMaster.Text.Trim()) && c.HumanRedableCartID != this.humanReadableCartID;
                    });

                    if (CartLinen != null)
                    {
                        this.txtLinenMaster.Select();
                        Classes.Common.ShowMessage(
                        "Linen master barcode already exists.");
                        validateFlag = false;
                    }
                }
                if ((!string.IsNullOrEmpty(this.txtHumanReadableCartID.Text.Trim()))
                    && (this.objCart != null))
                {
                    Entities.Cart Cart = this.objCart.Find(
                    delegate(Entities.Cart c)
                    {
                        return c.HumanRedableCartID ==
                            VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());
                    });

                    if (Cart != null)
                    {
                        if (Cart.HumanRedableCartID ==
                            VC.ToInt32(this.txtHumanReadableCartID.Text.Trim()))
                        {
                            if (this.humanReadableCartID ==
                                VC.ToInt32(this.txtHumanReadableCartID.Text.Trim()))
                            {
                                if (this.operation != OperationEnum.Edit)
                                {
                                    //added by Ravi K on 16th Oct 2013 to allow the user to assign the xponder to the 
                                    //corresponding Cart.
                                    switch (this.cartEntryModeEnum)
                                    {
                                        case Enums.CartEntryModeEnum.BARCODE:
                                            //Added if condition by Ravi K on 26th Sep 2013
                                            //to validate and update the CartAssettag.
                                            if (this.CartBarcodeAssetTag != VC.ToString(this.txtBarcodeAssetTag.Text.Trim()))
                                            {
                                                Classes.Common.ShowMessage("Cart already exists");
                                                this.txtHumanReadableCartID.Select();
                                                validateFlag = false;
                                            }
                                            break;

                                        case Enums.CartEntryModeEnum.RFID:
                                            this.machineReadableCartID =
                                                BL.Cart.GetMachineReadableCartID(VC.ToInt32(this.txtHumanReadableCartID.Text.Trim()));

                                            if (!string.IsNullOrEmpty(this.machineReadableCartID)
                                                && (this.machineReadableCartID != VC.ToString(this.txtReadRFIDTransponder.Text.Trim())))
                                            {
                                                Classes.Common.ShowMessage("Xponder assigned to a different cart.");
                                                this.btnOK.Enabled = false;
                                                this.txtHumanReadableCartID.Select();
                                                validateFlag = false;
                                            }
                                            break;

                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Cart already exists");
                                this.txtHumanReadableCartID.Select();
                                validateFlag = false;
                            }
                        }
                    }
                }
            }

            if (validateFlag)
            {
                if (this.existingLocationID != VC.ToInt32(this.cboLocation.SelectedValue))
                {
                    if (string.IsNullOrEmpty(this.txtNotes.Text.Trim()))
                    {
                        this.lblStarNotes.Visible = true;

                        errorProvider.SetError(this.txtNotes,
                            "Please enter manual transfer reason.");
                        this.txtNotes.Select();
                        validateFlag = false;
                    }
                }
                else
                {
                    //commented by Umesh on 24/12/2024 as per the Mantis suggestion
                    //this.lblStarNotes.Visible = false;
                    errorProvider.SetError(this.txtNotes, string.Empty);
                }
            }

            if (validateFlag)
            {
                if (!string.IsNullOrEmpty(this.txtReadRFIDTransponder.Text.Trim()))
                {
                    bool machineReadableIDDoesExists = false;

                    machineReadableIDDoesExists = BL.Cart.CheckMachineRedableIDExists(
                            this.txtReadRFIDTransponder.Text.Trim());

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(
                        this.txtReadRFIDTransponder.Text.Trim());

                    if (!isCodeValid)
                    {
                        errorProvider.SetError(this.txtReadRFIDTransponder,
                                "Invalid transponder code.");
                        validateFlag = false;
                    }
                    else
                    {
                        if (machineReadableIDDoesExists)
                        {
                            string humanCartID = VC.ToString(
                                BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(
                                this.txtReadRFIDTransponder.Text.Trim()));

                            if (this.operation == OperationEnum.Edit)
                            {
                                if (this.txtHumanReadableCartID.Text.Trim() != humanCartID.Trim())
                                {
                                    MessageBox.Show("Transponder code already " +
                                        "assigned to another Cart ID#.");
                                    this.txtReadRFIDTransponder.Text = string.Empty;
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                //Written By Ravi K on 03rd Oct 2013
                                //to allow user to save the asset Tag for
                                //the intended cart.
                                if (this.operation == OperationEnum.View)
                                {
                                    if (this.txtHumanReadableCartID.Text.Trim() != humanCartID.Trim())
                                    {
                                        MessageBox.Show("Transponder code already " +
                                                                               "assigned to another Cart ID#.");
                                        this.txtReadRFIDTransponder.Text = string.Empty;
                                        validateFlag = false;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Transponder code already " +
                                        "assigned to another Cart ID#.");
                                    this.txtReadRFIDTransponder.Text = string.Empty;
                                    validateFlag = false;
                                }
                            }
                        }
                    }
                }
            }

            if (validateFlag)
            {
                if (!string.IsNullOrEmpty(this.txtReadRFIDTransponder.Text.Trim()))
                {
                    if (this.txtReadRFIDTransponder.Text.Trim().Length < 10)
                    {
                        MessageBox.Show("Warning:  Transponder codes less than 10 digits are invalid");
                        this.txtReadRFIDTransponder.Select();
                        validateFlag = false;
                    }
                }
            }

            if (validateFlag)
            {
                if (!string.IsNullOrEmpty(this.txtLinenMaster.Text.Trim()))
                {
                    if (this.txtLinenMaster.Text.Trim().Length == 12)
                    {
                        Regex scanCode = new Regex(@"^[0-9]{12}$");

                        if (!scanCode.IsMatch(this.txtLinenMaster.Text))
                        {
                            errorProvider.SetError(this.txtLinenMaster, "Please enter a 12 digit Linen Master valid Barcode Value");
                            this.txtLinenMaster.Select();
                            validateFlag = false;

                        }
                        else
                        {
                            string splitLinen = txtLinenMaster.Text.Trim().Substring(0, 2);

                            if (splitLinen != "12")
                            {
                                errorProvider.SetError(this.txtLinenMaster, "The Linen Master does not start with 12");
                                this.txtLinenMaster.Select();
                                validateFlag = false;
                            }
                        }
                    }
                    else
                    {
                        errorProvider.SetError(this.txtLinenMaster,
                       "Please enter a 12 digit Linen Master Barcode Value");
                        this.txtLinenMaster.Select();
                        validateFlag = false;
                    }
                }
            }
            //Added by Ravi K on 04th Aug 2013 to Validate the Min and Max 
            //Weights for Tare Wt.
            if ((VC.ToInt32(this.txtTareWeightPounds.Text.Trim()) <= 27)
                || (VC.ToInt32(this.txtTareWeightPounds.Text.Trim()) >= 175))
            {
                errorProvider.SetError(this.txtTareWeightPounds,
                    "Please enter a Valid Tare Weight (Lbs.)");
                this.txtTareWeightPounds.Select();
                validateFlag = false;
            }
            //Added by Ravi K on 04th Oct 2013 to Validate the barcode value assigned to the cart
            //before saving the barcode to the said cart.
            if (((this.txtBarcodeAssetTag.Text != " ") || string.IsNullOrEmpty(this.txtBarcodeAssetTag.Text))
                   && (!(this.txtBarcodeAssetTag.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                if (!scanCode.IsMatch(this.txtBarcodeAssetTag.Text))
                {
                    errorProvider.SetError(this.txtBarcodeAssetTag,
               "Please enter a Valid Barcode Value");
                    this.txtBarcodeAssetTag.Select();
                    validateFlag = false;
                }
            }

            //written by Ravi K on 07th Oct 2013 to validate the barcode entered to be 
            //unique to avoid duplication in the cart's barcode asset tags.
            if (!string.IsNullOrEmpty(this.txtBarcodeAssetTag.Text))
            {
                //Added by Ravi K on 16th Oct 2013 to avoid the validation when the
                //cart is being assigned a transponder.
                if (this.cartEntryModeEnum == Enums.CartEntryModeEnum.BARCODE)
                {
                    bool barcodeExists = false;

                    barcodeExists = BL.Cart.CheckBarcodeIDExists(
                            this.txtBarcodeAssetTag.Text.Trim());
                    //Added additional parameter for barcode enum to distinguish the validation between cart and tracked items.
                    bool isAssetTagValid = Classes.Common.IsBarCodeValid(this.txtBarcodeAssetTag.Text.Trim(), Enums.BarcodeEnum.CartBarcode);

                    if (!isAssetTagValid)
                    {
                        errorProvider.SetError(this.txtBarcodeAssetTag,
                                "Invalid Barcode.");
                        validateFlag = false;
                    }
                    else
                    {
                        if (barcodeExists)
                        {
                            string humanCartID = VC.ToString(
                                BL.Cart.GetHumanReadableCartIDByBarcode(
                                this.txtBarcodeAssetTag.Text.Trim()));

                            if (this.operation == OperationEnum.Edit)
                            {
                                if (this.txtHumanReadableCartID.Text.Trim() != humanCartID.Trim())
                                {
                                    MessageBox.Show("Barcode code already " +
                                        "assigned to another Cart ID#.");
                                    this.txtBarcodeAssetTag.Text = string.Empty;
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                //Written By Ravi K on 03rd Oct 2013
                                //to allow user to save the asset Tag for
                                //the intended cart.
                                if (this.operation == OperationEnum.View)
                                {
                                    if (this.txtHumanReadableCartID.Text.Trim() != humanCartID.Trim())
                                    {
                                        MessageBox.Show("Barcode code already " +
                                                                               "assigned to another Cart ID#.");
                                        this.txtBarcodeAssetTag.Text = string.Empty;
                                        validateFlag = false;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Barcode code already " +
                                        "assigned to another Cart ID#.");
                                    this.txtReadRFIDTransponder.Text = string.Empty;
                                    validateFlag = false;
                                }
                            }
                        }
                    }
                }
            }
            return validateFlag;
        }

        /// <summary>
        /// Function to set back color of control.
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : 
        /// </summary>
        private void SetBackColorEmpty(CustomControls.CustomComboBox cboColor,
            CustomControls.CustomTextbox txtColor)
        {
            txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
            txtColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(
                Classes.Common.ToHexColorContras(
                  Classes.Common.ToHexColor("255,255,255")));
        }

        /// <summary>
        /// Function to set values for cart entity in creat and edit mode.
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// </summary>
        private void SetValues()
        {
            this.cart = new Entities.Cart();
            this.cart.MachineRedableCartID = this.txtReadRFIDTransponder.Text.Trim();
            this.cart.HumanRedableCartID = VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());
            this.cart.DateInService = this.dtpDateInService.Value;

            if (this.dtpDateOutOfService.Checked)
            {
                this.cart.DateOutOfService = this.dtpDateOutOfService.Value;
            }
            else
            {
                this.cart.DateOutOfService = DateTime.MinValue;
            }

            if (VC.ToInt32(this.cboColor.SelectedValue) == 0)
            {
                this.cart.Color = "1";
            }
            else
            {
                this.cart.Color = VC.ToString(this.cboColor.SelectedValue);
            }

            if (VC.ToInt32(this.cboColor.SelectedValue) == 1)
            {
                this.cart.ColorVisual = "255,255,255";
            }
            else
            {
                this.cart.ColorVisual = this.rColor + "," + this.gColor + "," + this.bColor;
            }

            if (this.rdo2.Checked)
            {
                this.cart.SwivelQuantity = 2;
            }
            else
                if (this.rdo3.Checked)
                {
                    this.cart.SwivelQuantity = 3;
                }
                else
                {
                    this.cart.SwivelQuantity = 4;
                }

            this.cart.DateTareWeightVerified = this.dtpDateTareWeightVerified.Value;

            if (this.dtpDateInspected.Checked)
            {
                this.cart.DateInspected = this.dtpDateInspected.Value;
            }
            else
            {
                this.cart.DateInspected = DateTime.MinValue;
            }

            this.cart.TareWeight = VC.ToInt32(this.txtTareWeightPounds.Text.Trim());
            this.cart.Size = VC.ToInt32(this.cboSize.SelectedValue);

            if (this.rdoHandgerBarYes.Checked)
            {
                this.cart.HangerBar = true;
            }
            else
            {
                this.cart.HangerBar = false;
            }

            this.cart.CustomerID = VC.ToInt32(this.cboCustomer.SelectedValue);

            if (this.rdoYes.Checked)
            {
                this.cart.IsMaintenanceHold = true;
            }
            else
            {
                this.cart.IsMaintenanceHold = false;
            }

            this.cart.Notes = this.txtNotes.Text;

            if (this.cboManufacturer.Text.Trim() ==
                VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim())
            {
                this.cart.Manufacturer = string.Empty;
            }
            else
            {
                this.cart.Manufacturer = this.cboManufacturer.Text.Trim();
            }

            this.cart.ModelNo = this.txtModelNo.Text.Trim();

            if (this.cboLocation.SelectedIndex == 0)
            {
                this.cart.CurrentLocation = 1;
                this.cart.CurrentCustomerID = 0;
                this.cart.Location = 1;
            }
            else
            {
                this.cart.CurrentLocation = 2;
                this.cart.CurrentCustomerID = VC.ToInt32(this.cboLocation.SelectedValue);
                this.cart.Location = 2;
            }

            if (this.operation == OperationEnum.Create)
            {
                this.cart.CreatedDate = DateTime.Now;
            }
            else
            {
                this.cart.CreatedDate = this.dtpCreated.Value;
            }

            if (this.operation == OperationEnum.Edit)
            {
                this.cart.ModifiedDate = DateTime.Now;
            }
            else
            {
                this.cart.ModifiedDate = this.dtpModified.Value;
            }

            if (this.rdoBrandedYes.Checked)
            {
                this.cart.IsBranded = true;
            }
            else
            {
                this.cart.IsBranded = false;
            }

            if (!string.IsNullOrEmpty(this.txtBarcodeAssetTag.Text))
            {
                this.cart.AssetTag = this.txtBarcodeAssetTag.Text.Trim();
            }

            if (!string.IsNullOrEmpty(this.txtLinenMaster.Text))
            {
                this.cart.LinenMaster = this.txtLinenMaster.Text.Trim();
            }


            if (this.rdo_InService_CartStatus.Checked)
            {
                this.cartStatusEnum = CartStatusEnum.IN_SERVICE;
            }
            else if (this.rdo_Retired_CartStatus.Checked)
            {
                this.cartStatusEnum = CartStatusEnum.RETIRED;
            }
            else if (this.rdo_Sold_CartStatus.Checked)
            {
                this.cartStatusEnum = CartStatusEnum.SOLD;
            }
            else if (this.rdo_Interplant_CartStatus.Checked)
            {
                this.cartStatusEnum = CartStatusEnum.INTERPLANT;
            }
            else if (this.rdo_OnLoan_CartStatus.Checked)
            {
                this.cartStatusEnum = CartStatusEnum.ONLOAN;
            }


        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 04-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEntryEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Cart";
            objEventLog.OperationType = Convert.ToString(this.operation);
            objEventLog.TransactionID = Convert.ToString(this.id);
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " Machine Readable Cart ID - " + this.cart.MachineRedableCartID + " " +
            " Human Readable Cart ID - " + this.cart.HumanRedableCartID + " " +
            " Date In Service - " + this.cart.DateInService + " " +
            " Date Out Of Service - " + this.cart.DateOutOfService + " " +
            " Swivel Quantity - " + this.cart.SwivelQuantity + " " +
            " Color - " + this.cart.Color + " " +
            " Color Visual - " + this.cart.ColorVisual + " " +
            " Date Tare Weight Verified - " + this.cart.DateTareWeightVerified + " " +
            " Date Inspected - " + this.cart.DateInspected + " " +
            " Tare Weight - " + this.cart.TareWeight + " " +
            " Size - " + this.cart.Size + " " +
            " Hanger Bar - " + this.cart.HangerBar + " " +
            " Location - " + this.cart.Location + " " +
            " Customer ID - " + this.cart.CustomerID + " " +
            " Is Maintenance Hold - " + this.cart.IsMaintenanceHold + " " +
            " Notes - " + this.cart.Notes + " " +
            " Manufacturer - " + this.cart.Manufacturer + " " +
            " Model No - " + this.cart.ModelNo + " " +
            " Current Location - " + this.cart.CurrentLocation + " " +
            " Current CustomerID - " + this.cart.CurrentCustomerID + " " +
            " Created Date - " + this.cart.CreatedDate + " " +
            " Modified Date - " + this.cart.ModifiedDate + " " +
            " Is Branded - " + this.cart.IsBranded;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Inserting the cart status mapping
        /// Created By  : Umesh W.    Date : 17-Oct-2022
        /// </summary>
        /// <returns>bool</returns>
        private void InsertCartStatus(int cartId, int cartStatus,string humanReadableCartId)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("InsertCartMappingStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@CartStatus", SqlDbType.VarChar).Value = cartStatus;
                    cmd.Parameters.Add("@HumnaReadableCartId", SqlDbType.VarChar).Value = humanReadableCartId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Inserting the cart status mapping
        /// Created By  : Umesh W.    Date : 17-Oct-2022
        /// </summary>
        /// <returns>bool</returns>
        private void UpdateCartStatus(int cartId, int cartStatus, string humanReadableCartId)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateCartMappingStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@CartStatus", SqlDbType.VarChar).Value = cartStatus;
                    cmd.Parameters.Add("@HumnaReadableCartId", SqlDbType.VarChar).Value = humanReadableCartId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// </summary>
        /// <returns>bool</returns>
        private bool CartInsert()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<CartInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.CartInsert(this.cart.MachineRedableCartID
            , this.cart.HumanRedableCartID, this.cart.DateInService
            , this.cart.DateOutOfService, this.cart.SwivelQuantity
            , this.cart.Color, this.cart.ColorVisual
            , this.cart.DateTareWeightVerified, this.cart.DateInspected
            , this.cart.TareWeight
            , this.cart.Size, this.cart.HangerBar, this.cart.Location, this.cart.CustomerID
            , this.cart.IsMaintenanceHold, this.cart.Notes, this.cart.Manufacturer, cart.ModelNo
            , this.cart.CurrentLocation, this.cart.CurrentCustomerID
            , this.cart.CreatedDate, this.cart.ModifiedDate
            , this.cart.IsBranded, this.cart.AssetTag, this.cart.LinenMaster);
            cart.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
            ID = cart.ID;

            this.InsertEntryEventlog(Convert.ToString(this.id));
            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Cart
                , VC.ToString(this.cart.HumanRedableCartID)
                , string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            this.InsertEntryEventlog(Convert.ToString(this.id));
            //Added by Umesh to save the cart status
            this.InsertCartStatus(this.id,this.cartStatus,this.humanReadableCartID.ToString());
            return true;
        }

       

        /// <summary>
        /// Function updates data to database through form EDM
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// Modified By : Suvarna S.    Date : 27-Sept-2011
        /// Mod Reason  : Added entry in cart location table if location changed manualy.
        /// </summary>
        /// <returns>bool</returns>
        private bool CartUpdate()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<CartUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.CartUpdate(this.id
                 , this.cart.MachineRedableCartID
                 , this.cart.HumanRedableCartID, this.cart.TareWeight
                 , this.cart.Location
                 , this.cart.IsMaintenanceHold, this.cart.CustomerID
                 , this.cart.Notes, this.cart.Color, this.cart.ColorVisual
                 , this.cart.DateInService, this.cart.DateOutOfService
                 , this.cart.SwivelQuantity, this.cart.DateTareWeightVerified
                 , this.cart.DateInspected
                 , this.cart.Size, this.cart.HangerBar, this.cart.Manufacturer
                 , this.cart.ModelNo
                 , this.cart.CurrentLocation, this.cart.CurrentCustomerID
                 , this.cart.CreatedDate, this.cart.ModifiedDate
                 , this.cart.IsBranded, this.cart.AssetTag, this.cart.LinenMaster);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.Cart,
                VC.ToString(this.cart.HumanRedableCartID), "");

            this.InsertEventlog(Convert.ToString(this.id));

            // if location changed manually
            if (this.existingLocation != VC.ToInt32(this.cboLocation.SelectedValue))
            {
                Entities.CartLocation objCartLocation = new Entities.CartLocation();
                objCartLocation.MachineRedableCartID = string.Empty;
                objCartLocation.HumanRedableCartID = VC.ToInt32(this.cart.HumanRedableCartID);

                objCartLocation.Date = DateTime.Now;

                if (VC.ToInt32(DateTime.Now.Hour) < 10)
                {
                    objCartLocation.TimeHrs = "0" + VC.ToString(DateTime.Now.Hour);
                }
                else
                {
                    objCartLocation.TimeHrs = VC.ToString(DateTime.Now.Hour);
                }

                objCartLocation.TimeMins = VC.ToString(DateTime.Now.Minute);

                if (VC.ToInt32(objCartLocation.TimeHrs) > 12)
                {
                    objCartLocation.TimeAmPm = "PM";
                }
                else
                {
                    objCartLocation.TimeAmPm = "AM";
                }

                objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                objCartLocation.WeighmasterID = TenderCareInformationSystemForm.UserID;
                objCartLocation.DriverID = TenderCareInformationSystemForm.UserID;

                if (this.cboLocation.SelectedIndex == 0)
                {
                    objCartLocation.Location = 1;
                    objCartLocation.CustomerIDTo = existingLocation;
                    objCartLocation.CustomerIDFrom = 0;
                    objCartLocation.TransferID = BL.CartLocation.GetMaxManualTransferNumber();
                    BL.CartLocation.CartLocationInsert(objCartLocation,
                        VC.ToString(Classes.Common.SplitString(
                        VC.ToString(Enums.FixedValuesEnum.ManualTransfer))));
                }
                else
                {
                    objCartLocation.Location = 2;
                    objCartLocation.CustomerIDTo = VC.ToInt32(this.cboLocation.SelectedValue);
                    objCartLocation.TransferID = BL.CartLocation.GetMaxManualTransferNumber();
                    BL.CartLocation.CartLocationInsert(objCartLocation,
                        VC.ToString(Classes.Common.SplitString(
                        VC.ToString(Enums.FixedValuesEnum.ManualTransfer))));
                }
            }

            this.UpdateCartStatus(this.id, Convert.ToInt32(this.cartStatusEnum), this.humanReadableCartID.ToString());

            return true;
        }

        /// <summary>
        /// Function fill controls in view and edit mode
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objCart"></param>
        private void FillValues(Entities.Cart objCart)
        {
            if (objCart != null)
            {
                this.txtHumanReadableCartID.Text = VC.ToString(objCart.HumanRedableCartID);
                this.humanReadableCartID = VC.ToInt32(objCart.HumanRedableCartID);

                if (this.humanReadableCartID != 10000)
                {
                    if (!string.IsNullOrEmpty(objCart.MachineRedableCartID))
                    {
                        this.txtReadRFIDTransponder.Text = objCart.MachineRedableCartID;
                    }
                    else
                    {
                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
                    }
                }
                else
                {
                    this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
                }

                if (objCart.DateInService != DateTime.MinValue)
                {
                    this.dtpDateInService.Value = objCart.DateInService;
                }

                if ((objCart.Created != null) && (objCart.Created != DateTime.MinValue))
                {
                    this.dtpCreated.Value = Convert.ToDateTime(objCart.Created);
                }

                if ((objCart.Modified != null) && (objCart.Modified != DateTime.MinValue))
                {
                    //written by Ravi K on 07th to display the Modified Date to
                    // current date when barcode is assigned.
                    if ((this.operation == OperationEnum.View)
                        && (this.transactionTypeEnum == TransactionTypeEnum.CartPacker))
                    {
                        this.dtpModified.Value = DateTime.Today;
                    }
                    else
                    {
                        this.dtpModified.Value = Convert.ToDateTime(objCart.Modified);
                    }
                }
                else
                {
                    this.dtpModified.Value = DateTime.Today;
                }

                if (objCart.DateOutOfService.Value != DateTime.MinValue)
                {
                    this.dtpDateOutOfService.Value = objCart.DateOutOfService.Value;
                }
                this.cboColor.Text = VC.ToString(objCart.Color);

                System.Drawing.Color clr = new Color();
                System.Drawing.Color clrContras = new Color();

                if (!string.IsNullOrEmpty(VC.ToString(objCart.ColorVisual)))
                {
                    clr = System.Drawing.ColorTranslator.FromHtml(
                                Classes.Common.ToHexColor(VC.ToString(objCart.ColorVisual)));
                    clrContras = System.Drawing.ColorTranslator.FromHtml(
                        Classes.Common.ToHexColorContras(
                           Classes.Common.ToHexColor(VC.ToString(objCart.ColorVisual))));

                    string[] rgbColors = new string[3];
                    rgbColors = VC.ToString(objCart.ColorVisual).Split(',');

                    this.rColor = Convert.ToInt32(rgbColors[0]);
                    this.gColor = Convert.ToInt32(rgbColors[1]);
                    this.bColor = Convert.ToInt32(rgbColors[2]);
                }
                else
                {
                    clr = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                }

                this.txtColor.BackColor = clr;
                this.txtColor.ForeColor = clrContras;

                //Added by Yogesh G. on 16 Nov 2019
                if (VC.ToInt32(objCart.SwivelQuantity) == 2)
                {
                    this.rdo2.Checked = true;
                }
                else
                    if (VC.ToInt32(objCart.SwivelQuantity) == 3)
                    {
                        this.rdo3.Checked = true;
                    }
                    else
                    {
                        this.rdo4.Checked = true;
                    }

                if (objCart.DateTareWeightVerified.Value != DateTime.MinValue)
                {
                    this.dtpDateTareWeightVerified.Value = objCart.DateTareWeightVerified.Value;
                }

                if (objCart.DateInspected != DateTime.MinValue)
                {
                    this.dtpDateInspected.Value = objCart.DateInspected;
                    this.dtpDateInspected.Checked = true;
                }

                this.txtTareWeightPounds.Text = VC.ToString(objCart.TareWeight);
                this.cboSize.SelectedValue = VC.ToInt32(objCart.Size);

                bool hangerBar = VC.ToBoolean(objCart.HangerBar);
                if (hangerBar)
                {
                    this.rdoHandgerBarYes.Checked = true;
                }
                else
                {
                    this.rdoHandgerBarNo.Checked = true;
                }

                int location = VC.ToInt32(objCart.CurrentLocation);
                existingLocation = VC.ToInt32(objCart.CurrentCustomerID);

                if (location == 0)
                {
                    this.cboLocation.SelectedIndex = 0;
                    existingLocationID = 0;
                }
                else
                {
                    this.cboLocation.SelectedValue = objCart.CurrentCustomerID;
                    existingLocationID = VC.ToInt32(this.cboLocation.SelectedValue);
                }

                this.cboCustomer.SelectedValue = VC.ToInt32(objCart.CustomerID);

                bool maintenanceHold = VC.ToBoolean(objCart.IsMaintenanceHold);
                if (maintenanceHold)
                {
                    this.rdoYes.Checked = true;
                }
                else
                {
                    this.rdoNo.Checked = true;
                }

                this.txtNotes.Text = objCart.Notes;

                if (objCart.Manufacturer == string.Empty)
                {
                    this.cboManufacturer.Text = VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim();
                }
                else
                {
                    this.cboManufacturer.Text = VC.ToString(objCart.Manufacturer);
                }

                this.txtModelNo.Text = objCart.ModelNo;

                bool isBranded = VC.ToBoolean(objCart.IsBranded);

                if (isBranded)
                {
                    this.rdoBrandedYes.Checked = true;
                }
                else
                {
                    this.rdoBrandedNo.Checked = true;
                }

                if (string.IsNullOrEmpty(this.cartBarcodeAssetTag))
                {
                    //Modified by Ravi K on 22nd Oct 2013 to avoid the display of Barcode Asset Tag 
                    //as zero when the cart does not have a barcode assigned.
                    if (!((string.IsNullOrEmpty(objCart.AssetTag)) || (objCart.AssetTag == "0")))
                    {
                        this.txtBarcodeAssetTag.Text = objCart.AssetTag;
                    }
                }

                if (!string.IsNullOrEmpty(this.LinenMaster))
                {
                    this.txtLinenMaster.Text = this.LinenMaster;
                }
                else
                {
                    this.txtLinenMaster.Text = objCart.LinenMaster;
                }
            }
        }

        /// <summary>
        /// Function loads values into Date in service, Color, Hanger Bar, Swivel Qty. and Size
        /// as of last record inserted.
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// </summary>
        private void FillControls()
        {
            this.objCart = new List<Cart>();
            this.objCart = BL.Cart.CartSelect();

            if (this.id > 0)
            {
                Entities.Cart Cart = this.objCart.Find(
                   delegate(Entities.Cart c)
                   {
                       return c.ID == this.id;
                   }
                   );

                this.FillValues(Cart);
            }
            else if (this.humanReadableCartID > 0)
            {
                Entities.Cart Cart = this.objCart.Find(
                   delegate(Entities.Cart c)
                   {
                       return c.HumanRedableCartID == this.humanReadableCartID;
                   }
                   );

                this.FillValues(Cart);
            }
            else
            {
                this.txtTareWeightPounds.Text = "0";
                if (!string.IsNullOrEmpty(this.LinenMaster))
                {
                    this.txtLinenMaster.Text = this.LinenMaster;
                }
            }

            this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(this.id,this.humanReadableCartID.ToString());

            UpdateCartStatus(this.cartStatusEnum);


            //if (this.cartStatusEnum == CartStatusEnum.IN_SERVICE)
            //{
            //    rdo_Retired_CartStatus.Checked = false;
            //    rdo_Sold_CartStatus.Checked = false;
            //    rdo_InService_CartStatus.Checked = true;
            //    lbl_CartStatusWarning.Visible = false;
            //    rdo_Interplant_CartStatus.Checked = false;
            //    rdo_OnLoan_CartStatus.Checked = false;
            //}
            //else if(this.cartStatusEnum == CartStatusEnum.RETIRED)
            //{
            //    rdo_Retired_CartStatus.Checked = true;
            //    rdo_Sold_CartStatus.Checked = false;
            //    rdo_InService_CartStatus.Checked = false;
            //    lbl_CartStatusWarning.Visible = true;
            //    rdo_Interplant_CartStatus.Checked = false;
            //    rdo_OnLoan_CartStatus.Checked = false;
            //}
            //else if (this.cartStatusEnum == CartStatusEnum.SOLD)
            //{
            //    rdo_Retired_CartStatus.Checked = false;
            //    rdo_Sold_CartStatus.Checked = true;
            //    rdo_InService_CartStatus.Checked = false;
            //    lbl_CartStatusWarning.Visible = false;
            //    rdo_Interplant_CartStatus.Checked = false;
            //    rdo_OnLoan_CartStatus.Checked = false;
            //}
            //else if (this.cartStatusEnum == CartStatusEnum.INTERPLANT)
            //{
            //    rdo_Retired_CartStatus.Checked = false;
            //    rdo_Sold_CartStatus.Checked = false;
            //    rdo_InService_CartStatus.Checked = false;
            //    lbl_CartStatusWarning.Visible = false;
            //    rdo_Interplant_CartStatus.Checked = true;
            //    rdo_OnLoan_CartStatus.Checked = false;
            //}
            //else if (this.cartStatusEnum == CartStatusEnum.ONLOAN)
            //{
            //    rdo_Retired_CartStatus.Checked = false;
            //    rdo_Sold_CartStatus.Checked = false;
            //    rdo_InService_CartStatus.Checked = false;
            //    lbl_CartStatusWarning.Visible = false;
            //    rdo_Interplant_CartStatus.Checked = false;
            //    rdo_OnLoan_CartStatus.Checked = true;
            //}
        }

        void ResetCartStatus()
        {
            rdo_Retired_CartStatus.Checked = false;
            rdo_Sold_CartStatus.Checked = false;
            rdo_InService_CartStatus.Checked = false;
            rdo_Interplant_CartStatus.Checked = false;
            rdo_OnLoan_CartStatus.Checked = false;
            lbl_CartStatusWarning.Visible = false;
        }
        void UpdateCartStatus(CartStatusEnum status)
        {
            ResetCartStatus();

            switch (status)
            {
                case CartStatusEnum.IN_SERVICE:
                    rdo_InService_CartStatus.Checked = true;
                    break;
                case CartStatusEnum.RETIRED:
                    rdo_Retired_CartStatus.Checked = true;
                    lbl_CartStatusWarning.Visible = true;
                    break;
                case CartStatusEnum.SOLD:
                    rdo_Sold_CartStatus.Checked = true;
                    break;
                case CartStatusEnum.INTERPLANT:
                    rdo_Interplant_CartStatus.Checked = true;
                    break;
                case CartStatusEnum.ONLOAN:
                    rdo_OnLoan_CartStatus.Checked = true;
                    break;
            }
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>  
        private void OnFormLoad(object sender, EventArgs e)
        {
            this.Text = "TCIS - Carts\\Editor [" + this.operation + "]";

            switch (this.operation)
            {
                case OperationEnum.Create:
                    if (this.humanReadableCartID != 0)
                    {
                        this.txtHumanReadableCartID.Text = VC.ToString(this.humanReadableCartID);
                    }

                    if (!string.IsNullOrEmpty(this.machineReadableCartID))
                    {
                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
                    }
                    break;

                case OperationEnum.Edit:
                    this.txtHumanReadableCartID.Enabled = false;

                    if (this.humanReadableCartID != 0)
                    {
                        this.txtHumanReadableCartID.Text = VC.ToString(this.humanReadableCartID);
                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
                    }

                    this.dtpCreated.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
                    this.dtpModified.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
                    //Added by Ravi K on 07th Oct 2013 to display the Barcode Asset Tag in the 
                    //Barcode Text Box.
                    //this.txtBarcodeAssetTag.Text = this.CartBarcodeAssetTag.Trim();

                    SetUserPermissions();

                    break;
                //Added below case statement by Ravi K on 26th Sep 2013 to enable only 
                //save button and the barcode Asset Tag text box to allow the user
                //to add new barcode value.
                case OperationEnum.View:
                    this.DisableInViewMode();
                    this.txtBarcodeAssetTag.Enabled = true;
                    this.txtLinenMaster.Enabled = true;
                    //Written by Ravi K on 07th Oct 2013 to avoid the null exception
                    //when there exist no barcode value.
                    if (!string.IsNullOrEmpty(this.cartBarcodeAssetTag) && CartBarcodeAssetTag.Length == 5)
                    {
                        this.txtBarcodeAssetTag.Text = this.CartBarcodeAssetTag.Trim();
                    }
                    if (!string.IsNullOrEmpty(this.LinenMaster) && LinenMaster.Length == 12)
                    {
                        this.txtLinenMaster.Text = this.LinenMaster.Trim();
                    }

                    this.btnOK.Enabled = true;
                    break;

                default:
                    break;
            }

            BL.Cart.FillColorComboBox(this.cboColor, true, SelectAllEnum.Select);
            BL.Cart.FillManufacturerComboBox(this.cboManufacturer, true, SelectAllEnum.Unknown);
            BL.Size.FillSizeComboBox(this.cboSize, true, SelectAllEnum.Select);
            BL.Customer.FillCustomerComboboxWithUniversal(this.cboCustomer, true, SelectAllEnum.Select);
            BL.Customer.FillCustomerCombobox(this.cboLocation, true, SelectAllEnum.Plant);


            // Values are hard coded as client wanted them to be fixed
            this.cboSize.Text = "48x28x66";
            this.dtpDateInService.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
            this.dtpDateInspected.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
            this.dtpDateTareWeightVerified.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
            this.txtTareWeightPounds.Text = "0";

            this.dtpDateInspected.Checked = false;

            this.FillControls();

            

            this.cboColor_SelectionChangeCommitted(sender, e);
                           
            if (!string.IsNullOrEmpty(this.machineReadableCartID))
            {

            }
            else
            {
                this.btnRFIDTransponder.Select();
            }

            //commented by Umesh on 24/12/2024 as per the Mantis suggestion
            //this.lblStarNotes.Visible = false;
            this.lblWaiting.Visible = false;
        }

        /// <summary>
        /// Function performs insert
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 07-Feb-2011
        /// Mod Reason  : Combined insert and update functionality on single form
        /// </summary>
        /// <returns>bool</returns>
        private bool OnOkClick()
        {
            bool flagPerformInsert = false;

            switch (this.operation)
            {
                case OperationEnum.Create:
                    if (this.ValidateForm())
                    {
                        flagPerformInsert = this.CartInsert();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (this.ValidateForm())
                    {
                        flagPerformInsert = this.CartUpdate();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;
                //Added by Ravi K on 26th Sep 2013 
                //but need to recheck and implement the functionality to Save the
                //newly added barcode value.
                case OperationEnum.View:

                    if (this.ValidateForm())
                    {
                        flagPerformInsert = this.CartUpdate();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                default:
                    flagPerformInsert = true;
                    break;
            }

            return flagPerformInsert;
        }

        /// <summary>
        /// Function reads data from RFID
        /// Created By  : Suvarna S.    Date : 01-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="info"></param>
        public void InfoMessageCartID(String info)
        {
            if (txtReadRFIDTransponder.InvokeRequired)
            {
                string data = serialPort.ReadLine();

                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
                txtReadRFIDTransponder.Invoke(method, new object[] { info });
            }

            txtReadRFIDTransponder.Text = info;

            this.btnRFIDTransponder.Select();
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 01-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Cart";
            objEventLog.OperationType = Convert.ToString(this.operation);
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " Cart ID# - " + this.txtHumanReadableCartID.Text.Trim() + " " +
                " Machine readable Cart ID#" + this.machineReadableCartID + " " +
                " If, upon trying to save the record, and TCIS is complaining that " + this.machineReadableCartID +
                " is already assigned to some other cart.  Why couldn't it just find that cart a minute ago?";

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function will display message 
        /// if the transponder code is already assigned to another cart id #.
        /// Created By  : Suvarna S.    Date : 02-November-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private bool DisplayMessage()
        {
            this.InsertEventlog(VC.ToString(this.humanReadableCartID));

            bool overrideFlag = true;

            this.drResult = MessageBox.Show("Transponder code already assigned to another Cart ID#.");

            if (this.drResult == System.Windows.Forms.DialogResult.No)
            {
                this.txtReadRFIDTransponder.Text = string.Empty;
                this.btnRFIDTransponder.Select();
                this.txtLinenMaster.Focus();
            }

            this.InsertEventlog(VC.ToString(this.humanReadableCartID));

            return overrideFlag;
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void ManageCartsAForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad(sender, e);
                this.formLoadCompleteFlag = true;
                this.txtLinenMaster.Select();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.OnOkClick())
                {
                    this.drResult = System.Windows.Forms.DialogResult.OK;
                    this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());
                    this.tareWeight = VC.ToInt32(this.txtTareWeightPounds.Text.Trim());

                    if (this.rdoHandgerBarYes.Checked)
                    {
                        this.hangerBar = true;
                    }
                    else
                    {
                        this.hangerBar = false;
                    }

                    if (this.rdo2.Checked)
                    {
                        this.swivelQuantity = 2;
                    }
                    else if (this.rdo3.Checked)
                    {
                        this.swivelQuantity = 3;
                    }
                    else
                    {
                        this.swivelQuantity = 4;
                    }

                    this.cartColor = this.cboColor.Text.Trim();
                    this.Close();

                    MessageBox.Show("Cart updated successfully");
                }
                else
                {
                    this.drResult = DialogResult.Cancel;
                }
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
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtHumanReadableCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(this.txtHumanReadableCartID, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtTareWeightPounds_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(this.txtTareWeightPounds, string.Empty);

                if (this.formLoadCompleteFlag)
                {
                    dtpDateTareWeightVerified.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CartCreateForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboColor_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(this.cboColor, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboSize_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(this.cboSize, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //private void btnRFIDTransponder_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        // Get port name
        //        string port = BL.SystemSettings.SystemSettingsSelectValue(
        //            VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

        //        if (!string.IsNullOrEmpty(port))
        //        {
        //            serialPort = new SerialPort(port, 9600, Parity.None, 8);

        //            serialPort.Open();

        //            string data = serialPort.ReadLine();

        //            this.InsertEventlog(data);

        //            bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

        //            if (isCodeValid)
        //            {
        //                InfoMessageCartID(data);

        //                this.btnRFIDTransponder.Focus();
        //            }
        //            else
        //            {
        //                MessageBox.Show("Transponder code invalid. Try again.");
        //                this.btnRFIDTransponder.Select();
        //            }
        //            this.InsertEventlog(data);
        //        }
        //        else
        //        {
        //            MessageBox.Show("Please specify port name in System Settings.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Common.DisplayError(ex);
        //        this.txtReadRFIDTRansponder.Select();
        //    }
        //    finally
        //    {
        //        if (serialPort != null)
        //        {
        //            serialPort.Close();
        //        }
        //    }
        //}

        private void serialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            string data = string.Empty;

            InfoMessageCartID(data);

            serialPort.Close();
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            try
            {
                ColorDialog colorDlg = new ColorDialog();
                colorDlg.AllowFullOpen = false;
                colorDlg.AnyColor = true;
                colorDlg.SolidColorOnly = false;
                colorDlg.Color = Color.Red;

                if (colorDlg.ShowDialog() == DialogResult.OK)
                {
                    this.rColor = colorDlg.Color.R;
                    this.gColor = colorDlg.Color.G;
                    this.bColor = colorDlg.Color.B;

                    this.cboColor.BackColor = colorDlg.Color;

                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(
                        Classes.Common.ToHexColorContras(
                       Classes.Common.ToHexColor(this.rColor + "," + this.gColor + "," + this.bColor)));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                        Color.White : Color.Black);

                    this.cboColor.ForeColor = foreColor;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboColor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                txtColor.Text = this.cboColor.Text.Trim();

                DataTable dtColor = (DataTable)cboColor.DataSource;

                int id = Convert.ToInt32(cboColor.SelectedValue);
                DataRow[] dtRow = dtColor.Select("Id = '" + id + "'");

                if ((dtRow != null) && (dtRow.Length > 0))
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow[0]["ColorVisual"])))
                    {
                        txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(
                               Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"])));

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"]))));

                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                            Color.White : Color.Black);
                        txtColor.ForeColor = foreColor;

                        string[] rgbColors = new string[3];
                        rgbColors = VC.ToString(dtRow[0]["ColorVisual"]).Split(',');

                        this.rColor = Convert.ToInt32(rgbColors[0]);
                        this.gColor = Convert.ToInt32(rgbColors[1]);
                        this.bColor = Convert.ToInt32(rgbColors[2]);
                    }
                    else
                    {
                        this.SetBackColorEmpty(cboColor, txtColor);
                    }
                }
                else
                {
                    this.SetBackColorEmpty(cboColor, txtColor);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboLocation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.existingLocationID != VC.ToInt32(this.cboLocation.SelectedValue))
                {
                    if (string.IsNullOrEmpty(this.txtNotes.Text.Trim()))
                    {
                        this.lblStarNotes.Visible = true;
                        errorProvider.SetError(this.txtNotes, "Please enter manual transfer reason.");
                    }
                }
                else
                {
                    //commented by Umesh on 24/12/2024 as per Mantis suggestions
                    //this.lblStarNotes.Visible = false;
                    errorProvider.SetError(this.txtNotes, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtHumanReadableCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if ((e.KeyCode == Keys.Tab) || (e.KeyCode == Keys.Enter))
                {
                    FillControls();
                    this.btnRFIDTransponder.Select();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnRFIDTransponder_Click(object sender, EventArgs e)
        {
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    serialPort = new SerialPort(port, 9600, Parity.None, 8);

                    serialPort.Open();

                    string data = serialPort.ReadLine();

                    this.InsertEventlog(data);

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

                    if (isCodeValid)
                    {
                        InfoMessageCartID(data);

                        this.btnRFIDTransponder.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnRFIDTransponder.Select();
                    }
                    this.InsertEventlog(data);
                }
                else
                {
                    MessageBox.Show("Please specify port name in System Settings.");
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
                this.txtReadRFIDTransponder.Select();
            }
            finally
            {
                if (serialPort != null)
                {
                    serialPort.Close();
                }
            }
        }

        private void txtHumanReadableCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                //if (Keys.KeyCode == Keys.Enter)
                //{
                if (((this.txtHumanReadableCartID.Text.Length >= 1) && ((this.txtHumanReadableCartID.Text == "0") || (this.txtHumanReadableCartID.Text == "00") ||
                (this.txtHumanReadableCartID.Text == "000") || (this.txtHumanReadableCartID.Text == "0000"))))
                {
                    MessageBox.Show("Cart ID's with only ZERO's(0) are Invalid.\n Please Enter a Valid Cart ID to Proceed",
                "Invalid Cart", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    this.txtHumanReadableCartID.Text = string.Empty;
                    this.txtHumanReadableCartID.Focus();
                }
                //   errorProvider.SetError(this.txtHumanReadableCartID, "0");
                //}

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);

            }
        }



        #endregion Form Events

        #region TextEvents
        private void txtBarcodeAssetTag_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (((this.txtBarcodeAssetTag.Text != " ") || string.IsNullOrEmpty(this.txtBarcodeAssetTag.Text))
                   && (!(this.txtBarcodeAssetTag.Text.Length < 5)))
                {
                    Regex scanCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");
                    if (scanCode.IsMatch(this.txtBarcodeAssetTag.Text))
                    {
                        this.scannedItemBarcode = this.txtBarcodeAssetTag.Text;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Barcode. Only Format Cnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.txtBarcodeAssetTag.Text = string.Empty;
                        errorProvider.SetError(this.txtBarcodeAssetTag,
                   "Please enter a Valid Barcode Value");
                        this.txtBarcodeAssetTag.Select();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion TextEvents

        private void btnBarcodeAssetTag_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(
                TenderCareInformationSystemForm.UserID, 3);

            if ((dtUserPermissions != null) && (dtUserPermissions.Rows.Count > 0))
            {
                switch (Convert.ToInt32(dtUserPermissions.Rows[0]["RightID"]))
                {
                    case 1:
                        this.grpCartStatus.Enabled = false;
                        break;

                    case 2:
                        this.grpCartStatus.Enabled = true;

                        break;

                    case 3:
                        this.grpCartStatus.Enabled = true;

                        break;

                    default:
                        break;
                }
            }
            else
            {
                if (TenderCareInformationSystemForm.UserID != 1)
                {
                    this.grpCartStatus.Enabled = false;

                }
                else
                {
                    this.grpCartStatus.Enabled = true;

                }
            }
        }

        private void CartCreateForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void CartCreateForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
    }
}

#region Commented
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Windows.Forms;
//using System.Data.Objects;
//using System.IO.Ports;
//using Entities;
//using TenderCareSystem.Enums;
//using TenderCareSystem.Classes;

//namespace TenderCareSystem.Forms
//{
//    /// <summary>
//    /// CartsCreateForm.cs - File name : This class file is the code behind file 
//    /// for CartsCreateForm, which is used to create, edit Carts
//    /// </summary>
//    /// <remarkds>
//    /// </remarkds>
//    /// <history>
//    /// Created By      : Suvarna S.
//    /// Created Date    : 06-Dec-2010
//    /// Modified By     : Suvarna S.
//    /// Modified Date   : 07-Feb-2011
//    /// Modified Reason : Combined create and edit cart funcationality on single form.
//    /// </history>

//    public partial class CartCreateForm : BaseForm
//    {
//        #region Private variables

//        private int id;
//        private OperationEnum operation;
//        private DialogResult drResult;
//        private Cart cart;
//        private int humanReadableCartID;
//        private int tareWeight;
//        private string cartColor;
//        private List<Cart> objCart;
//        private string caption = string.Empty;
//        private bool formLoadCompleteFlag;
//        private int rColor = 0;
//        private int gColor = 0;
//        private int bColor = 0;
//        private int existingLocation = 0;
//        private int existingLocationID = 0;
//        private delegate void InfoMessageDel(String info);
//        private bool hangerBar;
//        private int swivelQuantity;
//        private string machineReadableCartID = string.Empty;
//        private static SerialPort serialPort;

//        private int barcodeAssetTag;

//        #endregion Private variables

//        #region Public properties

//        public int ID
//        {
//            set
//            {
//                this.id = value;
//            }
//            get
//            {
//                return this.id;
//            }
//        }

//        public DialogResult DrResult
//        {
//            set
//            {
//                this.drResult = value;
//            }
//            get
//            {
//                return this.drResult;
//            }
//        }

//        public Cart Cart
//        {
//            set
//            {
//                this.cart = value;
//            }
//            get
//            {
//                return this.cart;
//            }
//        }

//        public int HumanReadableCartID
//        {
//            set
//            {
//                this.humanReadableCartID = value;
//            }
//            get
//            {
//                return this.humanReadableCartID;
//            }
//        }

//        public string MachineReadableCartID
//        {
//            set
//            {
//                this.machineReadableCartID = value;
//            }
//            get
//            {
//                return this.machineReadableCartID;
//            }
//        }

//        public string CartColor
//        {
//            set
//            {
//                this.cartColor = value;
//            }
//            get
//            {
//                return this.cartColor;
//            }
//        }

//        public bool HangerBar
//        {
//            set
//            {
//                this.hangerBar = value;
//            }
//            get
//            {
//                return this.hangerBar;
//            }
//        }

//        public int SwivelQuantity
//        {
//            set
//            {
//                this.swivelQuantity = value;
//            }
//            get
//            {
//                return this.swivelQuantity;
//            }
//        }

//        public int BarcodeAssetTag
//        {
//            set
//            {
//                this.barcodeAssetTag = value;
//            }
//            get
//            {
//                return this.barcodeAssetTag;
//            }
//        }

//        #endregion Public properties

//        #region Constructors

//        public CartCreateForm()
//        {
//            InitializeComponent();
//        }

//        public CartCreateForm(OperationEnum Mode, string menu)
//        {
//            InitializeComponent();
//            this.operation = Mode;
//            this.caption = menu;
//        }

//        #endregion Constructors

//        #region Functions

//        /// <summary>
//        /// Function disables group boxes in view mode
//        /// Created By  : Suvarna S.    Date : 02-June-2011
//        /// Modified By :               Date : 
//        /// Mod Reason  : 
//        /// </summary>
//        public void DisableInViewMode()
//        {
//            grpCartDetails.Enabled = false;
//            btnOK.Enabled = false;
//            btnCancel.Text = "Close";
//        }

//        /// <summary>
//        /// Function validates form for input.
//        /// Created By  : Suvarna S.    Date : 07-Dec-2010
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011        
//        /// Mod Reason  : Combined insert and update functionality on single form        
//        /// </summary>        
//        /// <returns>bool</returns>
//        private bool ValidateForm()
//        {
//            bool validateFlag = true;

//            errorProvider.Clear();

//            if (VC.ToInt32(this.txtTareWeightPounds.Text.Trim()) == 0)
//            {
//                errorProvider.SetError(this.txtTareWeightPounds,
//                    "Please enter Tare Weight (Lbs.)");
//                this.txtTareWeightPounds.Select();
//                validateFlag = false;
//            }

//            if (((this.cboColor.SelectedIndex == 0) || (this.cboColor.SelectedIndex == -1))
//                    && (((string.IsNullOrEmpty(this.cboColor.Text.Trim())))
//                    || (this.cboColor.Text.Trim() ==
//                    VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
//            {
//                errorProvider.SetError(this.cboColor, "Please select Color");
//                this.cboColor.Select();
//                validateFlag = false;
//            }
//            else if (this.cboColor.Text.Trim() ==
//                VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim())
//            {
//                errorProvider.SetError(this.cboColor, "Please select Color");
//                this.cboColor.Select();
//                validateFlag = false;
//            }

//            if ((string.IsNullOrEmpty(this.txtHumanReadableCartID.Text.Trim()))
//                        || (this.txtHumanReadableCartID.Text.Trim() == "0"))
//            {
//                errorProvider.SetError(this.txtHumanReadableCartID,
//                    "Please enter valid Human Readable Cart ID #");
//                this.txtHumanReadableCartID.Select();
//                validateFlag = false;
//            }

//            if (((this.cboSize.SelectedIndex == 0) || (this.cboSize.SelectedIndex == -1))
//               && (((string.IsNullOrEmpty(this.cboSize.Text.Trim())))
//               || (this.cboSize.Text.Trim() ==
//               VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
//            {
//                errorProvider.SetError(this.cboSize, "Please select Size");
//                this.cboSize.Select();
//                validateFlag = false;
//            }

//            if (validateFlag)
//            {
//                int result = Classes.Common.CompareDates(
//                    this.dtpDateInService.Value.ToShortDateString()
//                    , this.dtpDateOutOfService.Value.ToShortDateString());
//                if (result == 1)
//                {
//                    Classes.Common.ShowMessage(
//                        "Date in service can not be greater than date out of service.");
//                    this.dtpDateInService.Select();
//                    validateFlag = false;
//                }
//            }

//            if (validateFlag)
//            {
//                int result1 = Classes.Common.CompareDates(
//                    this.dtpDateInspected.Value.ToShortDateString()
//                    , DateTime.Now.ToShortDateString());
//                if (result1 == 1)
//                {
//                    Classes.Common.ShowMessage(
//                        "Date inspected can not be greater than current date.");
//                    this.dtpDateInspected.Select();
//                    validateFlag = false;
//                }
//            }

//            if (validateFlag)
//            {
//                // Check if human readable id exists in database
//                if ((!string.IsNullOrEmpty(this.txtHumanReadableCartID.Text.Trim()))
//                    && (this.objCart != null))
//                {
//                    Entities.Cart Cart = this.objCart.Find(
//                    delegate(Entities.Cart c)
//                    {
//                        return c.HumanRedableCartID ==
//                            VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());
//                    }
//                    );

//                    if (Cart != null)
//                    {
//                        if (Cart.HumanRedableCartID ==
//                            VC.ToInt32(this.txtHumanReadableCartID.Text.Trim()))
//                        {
//                            if (this.humanReadableCartID ==
//                                VC.ToInt32(this.txtHumanReadableCartID.Text.Trim()))
//                            {
//                                if (this.operation != OperationEnum.Edit)
//                                {
//                                    Classes.Common.ShowMessage("Cart already exists");
//                                    this.txtHumanReadableCartID.Select();
//                                    validateFlag = false;
//                                }
//                            }
//                            else
//                            {
//                                Classes.Common.ShowMessage("Cart already exists");
//                                this.txtHumanReadableCartID.Select();
//                                validateFlag = false;
//                            }
//                        }
//                    }
//                }
//            }

//            if (validateFlag)
//            {
//                if (this.existingLocationID != VC.ToInt32(this.cboLocation.SelectedValue))
//                {
//                    if (string.IsNullOrEmpty(this.txtNotes.Text.Trim()))
//                    {
//                        this.lblStarNotes.Visible = true;

//                        errorProvider.SetError(this.txtNotes,
//                            "Please enter manual transfer reason.");
//                        this.txtNotes.Select();
//                        validateFlag = false;
//                    }
//                }
//                else
//                {
//                    this.lblStarNotes.Visible = false;
//                    errorProvider.SetError(this.txtNotes, string.Empty);
//                }
//            }

//            if (validateFlag)
//            {
//                if (!string.IsNullOrEmpty(this.txtReadRFIDTransponder.Text.Trim()))
//                {
//                    bool machineReadableIDDoesExists = false;

//                    machineReadableIDDoesExists = BL.Cart.CheckMachineRedableIDExists(
//                            this.txtReadRFIDTransponder.Text.Trim());

//                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(
//                        this.txtReadRFIDTransponder.Text.Trim());

//                    if (!isCodeValid)
//                    {
//                        errorProvider.SetError(this.txtReadRFIDTransponder,
//                                "Invalid transponder code.");
//                        validateFlag = false;
//                    }
//                    else
//                    {
//                        if (machineReadableIDDoesExists)
//                        {
//                            string humanCartID = VC.ToString(
//                                BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(
//                                this.txtReadRFIDTransponder.Text.Trim()));

//                            if (this.operation == OperationEnum.Edit)
//                            {
//                                if (this.txtHumanReadableCartID.Text.Trim() != humanCartID.Trim())
//                                {
//                                    MessageBox.Show("Transponder code already " +
//                                        "assigned to another Cart ID#.");
//                                    this.txtReadRFIDTransponder.Text = string.Empty;
//                                    validateFlag = false;
//                                }
//                            }
//                            else
//                            {
//                                MessageBox.Show("Transponder code already " +
//                                    "assigned to another Cart ID#.");
//                                this.txtReadRFIDTransponder.Text = string.Empty;
//                                validateFlag = false;
//                            }
//                        }
//                    }
//                }
//            }

//            if (validateFlag)
//            {
//                if (!string.IsNullOrEmpty(this.txtReadRFIDTransponder.Text.Trim()))
//                {
//                    if (this.txtReadRFIDTransponder.Text.Trim().Length < 10)
//                    {
//                        MessageBox.Show("Warning:  Transponder codes less than 10 digits are invalid");
//                        this.txtReadRFIDTransponder.Select();
//                        validateFlag = false;
//                    }
//                }
//            }

//            //if (validateFlag)
//            //{
//            //    if (((this.txtHumanReadableCartID.Text.Length >= 1) && ((this.txtHumanReadableCartID.Text == "0") || (this.txtHumanReadableCartID.Text == "00") ||
//            //        (this.txtHumanReadableCartID.Text == "000") || (this.txtHumanReadableCartID.Text == "0000"))))
//            //    {
//            //        MessageBox.Show("Error:  Cart ID's with only ZERO's(0) are Invalid.");
//            //        this.txtReadRFIDTransponder.Select();
//            //        validateFlag = false;
//            //    }
//            //}
//            return validateFlag;
//        }

//        /// <summary>
//        /// Function to set back color of control.
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : 
//        /// </summary>
//        private void SetBackColorEmpty(CustomControls.CustomComboBox cboColor,
//            CustomControls.CustomTextbox txtColor)
//        {
//            txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
//            txtColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(
//                Classes.Common.ToHexColorContras(
//                  Classes.Common.ToHexColor("255,255,255")));
//        }

//        /// <summary>
//        /// Function to set values for cart entity in creat and edit mode.
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// Modified By: Ravi K        Date: 14th Feb 2013
//        /// Remarks: Added a condition to check and Invalid Cart ID
//        ///          when user inputs only zero's for Cart ID
//        /// </summary>
//        private void SetValues()
//        {
//            this.cart = new Entities.Cart();
//            this.cart.MachineRedableCartID = this.txtReadRFIDTransponder.Text.Trim();

//            if (!((this.txtHumanReadableCartID.Text.Length >= 1) && ((this.txtHumanReadableCartID.Text == "0") || (this.txtHumanReadableCartID.Text == "00") ||
//                    (this.txtHumanReadableCartID.Text == "000") || (this.txtHumanReadableCartID.Text == "0000"))))
//            {
//                this.cart.HumanRedableCartID = VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());
//            }
//            else
//            {
//                MessageBox.Show("Cart ID's with only ZERO's(0) are Invalid.\n Please Enter a Valid Cart ID to Proceed",
//                    "Invalid Cart", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
//                this.txtHumanReadableCartID.Text = string.Empty;
//                this.txtHumanReadableCartID.Focus();
//                //errorProvider.SetError(this.txtHumanReadableCartID, "Invalid Cart ID");
//            }

//            this.cart.DateInService = this.dtpDateInService.Value;

//            if (this.dtpDateOutOfService.Checked)
//            {
//                this.cart.DateOutOfService = this.dtpDateOutOfService.Value;
//            }
//            else
//            {
//                this.cart.DateOutOfService = DateTime.MinValue;
//            }

//            if (VC.ToInt32(this.cboColor.SelectedValue) == 0)
//            {
//                this.cart.Color = "1";
//            }
//            else
//            {
//                this.cart.Color = VC.ToString(this.cboColor.SelectedValue);
//            }

//            if (VC.ToInt32(this.cboColor.SelectedValue) == 1)
//            {
//                this.cart.ColorVisual = "255,255,255";
//            }
//            else
//            {
//                this.cart.ColorVisual = this.rColor + "," + this.gColor + "," + this.bColor;
//            }

//            if (this.rdo2.Checked)
//            {
//                this.cart.SwivelQuantity = 2;
//            }
//            else
//            {
//                this.cart.SwivelQuantity = 4;
//            }

//            this.cart.DateTareWeightVerified = this.dtpDateTareWeightVerified.Value;

//            if (this.dtpDateInspected.Checked)
//            {
//                this.cart.DateInspected = this.dtpDateInspected.Value;
//            }
//            else
//            {
//                this.cart.DateInspected = DateTime.MinValue;
//            }

//            this.cart.TareWeight = VC.ToInt32(this.txtTareWeightPounds.Text.Trim());
//            this.cart.Size = VC.ToInt32(this.cboSize.SelectedValue);

//            if (this.rdoHandgerBarYes.Checked)
//            {
//                this.cart.HangerBar = true;
//            }
//            else
//            {
//                this.cart.HangerBar = false;
//            }

//            this.cart.CustomerID = VC.ToInt32(this.cboCustomer.SelectedValue);

//            if (this.rdoYes.Checked)
//            {
//                this.cart.IsMaintenanceHold = true;
//            }
//            else
//            {
//                this.cart.IsMaintenanceHold = false;
//            }

//            this.cart.Notes = this.txtNotes.Text;

//            if (this.cboManufacturer.Text.Trim() ==
//                VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim())
//            {
//                this.cart.Manufacturer = string.Empty;
//            }
//            else
//            {
//                this.cart.Manufacturer = this.cboManufacturer.Text.Trim();
//            }

//            this.cart.ModelNo = this.txtModelNo.Text.Trim();

//            if (this.cboLocation.SelectedIndex == 0)
//            {
//                this.cart.CurrentLocation = 1;
//                this.cart.CurrentCustomerID = 0;
//                this.cart.Location = 1;
//            }
//            else
//            {
//                this.cart.CurrentLocation = 2;
//                this.cart.CurrentCustomerID = VC.ToInt32(this.cboLocation.SelectedValue);
//                this.cart.Location = 2;
//            }

//            if (this.operation == OperationEnum.Create)
//            {
//                this.cart.CreatedDate = DateTime.Now;
//            }
//            else
//            {
//                this.cart.CreatedDate = this.dtpCreated.Value;
//            }

//            if (this.operation == OperationEnum.Edit)
//            {
//                this.cart.ModifiedDate = DateTime.Now;
//            }
//            else
//            {
//                this.cart.ModifiedDate = this.dtpModified.Value;
//            }

//            if (this.rdoBrandedYes.Checked)
//            {
//                this.cart.IsBranded = true;
//            }
//            else
//            {
//                this.cart.IsBranded = false;
//            }
//        }

//        /// <summary>
//        /// Function makes entry in event log.
//        /// Created By  : Suvarna S.    Date : 04-January-2012
//        /// Modified By :               Date : 
//        /// Mod Reason  : 
//        /// </summary>
//        private void InsertEntryEventlog(string id)
//        {
//            Entities.EventLog objEventLog = new Entities.EventLog();
//            objEventLog.TransactionType = "Cart";
//            objEventLog.OperationType = Convert.ToString(this.operation);
//            objEventLog.TransactionID = Convert.ToString(this.id);
//            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
//            objEventLog.Date = DateTime.Now;
//            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
//            objEventLog.LoggedOut = DateTime.Now;
//            objEventLog.Data = id + " " +
//                " Machine Readable Cart ID - " + this.cart.MachineRedableCartID + " " +
//            " Human Readable Cart ID - " + this.cart.HumanRedableCartID + " " +
//            " Date In Service - " + this.cart.DateInService + " " +
//            " Date Out Of Service - " + this.cart.DateOutOfService + " " +
//            " Swivel Quantity - " + this.cart.SwivelQuantity + " " +
//            " Color - " + this.cart.Color + " " +
//            " Color Visual - " + this.cart.ColorVisual + " " +
//            " Date Tare Weight Verified - " + this.cart.DateTareWeightVerified + " " +
//            " Date Inspected - " + this.cart.DateInspected + " " +
//            " Tare Weight - " + this.cart.TareWeight + " " +
//            " Size - " + this.cart.Size + " " +
//            " Hanger Bar - " + this.cart.HangerBar + " " +
//            " Location - " + this.cart.Location + " " +
//            " Customer ID - " + this.cart.CustomerID + " " +
//            " Is Maintenance Hold - " + this.cart.IsMaintenanceHold + " " +
//            " Notes - " + this.cart.Notes + " " +
//            " Manufacturer - " + this.cart.Manufacturer + " " +
//            " Model No - " + this.cart.ModelNo + " " +
//            " Current Location - " + this.cart.CurrentLocation + " " +
//            " Current CustomerID - " + this.cart.CurrentCustomerID + " " +
//            " Created Date - " + this.cart.CreatedDate + " " +
//            " Modified Date - " + this.cart.ModifiedDate + " " +
//            " Is Branded - " + this.cart.IsBranded +
//            " AssetTag - " + this.cart.AssetTag;

//            BL.EventLog.EventLogInsert(objEventLog);
//        }

//        /// <summary>
//        /// Function inserts data to database through form EDM
//        /// Check for duplicate values
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// </summary>
//        /// <returns>bool</returns>
//        private bool CartInsert()
//        {
//            this.SetValues();

//            ConnectionString objCon = new ConnectionString();
//            ObjectResult<CartInsert_Result> objResult =
//                objCon.objTenderCareSystemContainer.CartInsert(this.cart.MachineRedableCartID
//            , this.cart.HumanRedableCartID, this.cart.DateInService
//            , this.cart.DateOutOfService, this.cart.SwivelQuantity
//            , this.cart.Color, this.cart.ColorVisual
//            , this.cart.DateTareWeightVerified, this.cart.DateInspected
//            , this.cart.TareWeight
//            , this.cart.Size, this.cart.HangerBar, this.cart.Location, this.cart.CustomerID
//            , this.cart.IsMaintenanceHold, this.cart.Notes, this.cart.Manufacturer, cart.ModelNo
//            , this.cart.CurrentLocation, this.cart.CurrentCustomerID
//            , this.cart.CreatedDate, this.cart.ModifiedDate
//            , this.cart.IsBranded, this.cart.AssetTag);
//            cart.ID = VC.ToInt32(objResult.FirstOrDefault().ID);
//            ID = cart.ID;

//            this.InsertEntryEventlog(Convert.ToString(this.id));
//            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Cart
//                , VC.ToString(this.cart.HumanRedableCartID)
//                , string.Empty
//                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
//                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
//                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
//                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

//            this.InsertEntryEventlog(Convert.ToString(this.id));

//            return true;
//        }

//        /// <summary>
//        /// Function updates data to database through form EDM
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// Modified By : Suvarna S.    Date : 27-Sept-2011
//        /// Mod Reason  : Added entry in cart location table if location changed manualy.
//        /// </summary>
//        /// <returns>bool</returns>
//        private bool CartUpdate()
//        {
//            this.SetValues();

//            ConnectionString objCon = new ConnectionString();
//            ObjectResult<CartUpdate_Result> objResult =
//                objCon.objTenderCareSystemContainer.CartUpdate(this.id
//                 , this.cart.MachineRedableCartID
//                 , this.cart.HumanRedableCartID, this.cart.TareWeight
//                 , this.cart.Location
//                 , this.cart.IsMaintenanceHold, this.cart.CustomerID
//                 , this.cart.Notes, this.cart.Color, this.cart.ColorVisual
//                 , this.cart.DateInService, this.cart.DateOutOfService
//                 , this.cart.SwivelQuantity, this.cart.DateTareWeightVerified
//                 , this.cart.DateInspected
//                 , this.cart.Size, this.cart.HangerBar, this.cart.Manufacturer
//                 , this.cart.ModelNo
//                 , this.cart.CurrentLocation, this.cart.CurrentCustomerID
//                 , this.cart.CreatedDate, this.cart.ModifiedDate
//                 , this.cart.IsBranded, this.cart.AssetTag);

//            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.Cart,
//                VC.ToString(this.cart.HumanRedableCartID), "");

//            this.InsertEventlog(Convert.ToString(this.id));

//            // if location changed manually
//            if (this.existingLocation != VC.ToInt32(this.cboLocation.SelectedValue))
//            {
//                Entities.CartLocation objCartLocation = new Entities.CartLocation();
//                objCartLocation.MachineRedableCartID = string.Empty;
//                objCartLocation.HumanRedableCartID = VC.ToInt32(this.cart.HumanRedableCartID);

//                objCartLocation.Date = DateTime.Now;

//                if (VC.ToInt32(DateTime.Now.Hour) < 10)
//                {
//                    objCartLocation.TimeHrs = "0" + VC.ToString(DateTime.Now.Hour);
//                }
//                else
//                {
//                    objCartLocation.TimeHrs = VC.ToString(DateTime.Now.Hour);
//                }

//                objCartLocation.TimeMins = VC.ToString(DateTime.Now.Minute);

//                if (VC.ToInt32(objCartLocation.TimeHrs) > 12)
//                {
//                    objCartLocation.TimeAmPm = "PM";
//                }
//                else
//                {
//                    objCartLocation.TimeAmPm = "AM";
//                }

//                objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
//                objCartLocation.WeighmasterID = TenderCareInformationSystemForm.UserID;
//                objCartLocation.DriverID = TenderCareInformationSystemForm.UserID;

//                if (this.cboLocation.SelectedIndex == 0)
//                {
//                    objCartLocation.Location = 1;
//                    objCartLocation.CustomerIDTo = existingLocation;
//                    objCartLocation.CustomerIDFrom = 0;
//                    objCartLocation.TransferID = BL.CartLocation.GetMaxManualTransferNumber();
//                    BL.CartLocation.CartLocationInsert(objCartLocation,
//                        VC.ToString(Classes.Common.SplitString(
//                        VC.ToString(Enums.FixedValuesEnum.ManualTransfer))));
//                }
//                else
//                {
//                    objCartLocation.Location = 2;
//                    objCartLocation.CustomerIDTo = VC.ToInt32(this.cboLocation.SelectedValue);
//                    objCartLocation.TransferID = BL.CartLocation.GetMaxManualTransferNumber();
//                    BL.CartLocation.CartLocationInsert(objCartLocation,
//                        VC.ToString(Classes.Common.SplitString(
//                        VC.ToString(Enums.FixedValuesEnum.ManualTransfer))));
//                }
//            }

//            return true;
//        }

//        /// <summary>
//        /// Function fill controls in view and edit mode
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : 
//        /// </summary>
//        /// <param name="objCart"></param>
//        private void FillValues(Entities.Cart objCart)
//        {
//            if (objCart != null)
//            {
//                this.txtHumanReadableCartID.Text = VC.ToString(objCart.HumanRedableCartID);
//                this.humanReadableCartID = VC.ToInt32(objCart.HumanRedableCartID);

//                if (this.humanReadableCartID != 10000)
//                {
//                    if (!string.IsNullOrEmpty(objCart.MachineRedableCartID))
//                    {
//                        this.txtReadRFIDTransponder.Text = objCart.MachineRedableCartID;
//                    }
//                    else
//                    {
//                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
//                    }
//                }
//                else
//                {
//                    this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
//                }

//                if (objCart.DateInService != DateTime.MinValue)
//                {
//                    this.dtpDateInService.Value = objCart.DateInService;
//                }

//                if ((objCart.Created != null) && (objCart.Created != DateTime.MinValue))
//                {
//                    this.dtpCreated.Value = Convert.ToDateTime(objCart.Created);
//                }

//                if ((objCart.Modified != null) && (objCart.Modified != DateTime.MinValue))
//                {
//                    this.dtpModified.Value = Convert.ToDateTime(objCart.Modified);
//                }
//                else
//                {
//                    this.dtpModified.Value = DateTime.Today;
//                }

//                if (objCart.DateOutOfService.Value != DateTime.MinValue)
//                {
//                    this.dtpDateOutOfService.Value = objCart.DateOutOfService.Value;
//                }
//                this.cboColor.Text = VC.ToString(objCart.Color);

//                System.Drawing.Color clr = new Color();
//                System.Drawing.Color clrContras = new Color();

//                if (!string.IsNullOrEmpty(VC.ToString(objCart.ColorVisual)))
//                {
//                    clr = System.Drawing.ColorTranslator.FromHtml(
//                                Classes.Common.ToHexColor(VC.ToString(objCart.ColorVisual)));
//                    clrContras = System.Drawing.ColorTranslator.FromHtml(
//                        Classes.Common.ToHexColorContras(
//                           Classes.Common.ToHexColor(VC.ToString(objCart.ColorVisual))));

//                    string[] rgbColors = new string[3];
//                    rgbColors = VC.ToString(objCart.ColorVisual).Split(',');

//                    this.rColor = Convert.ToInt32(rgbColors[0]);
//                    this.gColor = Convert.ToInt32(rgbColors[1]);
//                    this.bColor = Convert.ToInt32(rgbColors[2]);
//                }
//                else
//                {
//                    clr = System.Drawing.ColorTranslator.FromHtml(string.Empty);
//                }

//                this.txtColor.BackColor = clr;
//                this.txtColor.ForeColor = clrContras;

//                if (VC.ToInt32(objCart.SwivelQuantity) == 2)
//                {
//                    this.rdo2.Checked = true;
//                }
//                else
//                {
//                    this.rdo4.Checked = true;
//                }

//                if (objCart.DateTareWeightVerified.Value != DateTime.MinValue)
//                {
//                    this.dtpDateTareWeightVerified.Value = objCart.DateTareWeightVerified.Value;
//                }

//                if (objCart.DateInspected != DateTime.MinValue)
//                {
//                    this.dtpDateInspected.Value = objCart.DateInspected;
//                    this.dtpDateInspected.Checked = true;
//                }

//                this.txtTareWeightPounds.Text = VC.ToString(objCart.TareWeight);
//                this.cboSize.SelectedValue = VC.ToInt32(objCart.Size);

//                bool hangerBar = VC.ToBoolean(objCart.HangerBar);
//                if (hangerBar)
//                {
//                    this.rdoHandgerBarYes.Checked = true;
//                }
//                else
//                {
//                    this.rdoHandgerBarNo.Checked = true;
//                }

//                int location = VC.ToInt32(objCart.CurrentLocation);
//                existingLocation = VC.ToInt32(objCart.CurrentCustomerID);

//                if (location == 0)
//                {
//                    this.cboLocation.SelectedIndex = 0;
//                    existingLocationID = 0;
//                }
//                else
//                {
//                    this.cboLocation.SelectedValue = objCart.CurrentCustomerID;
//                    existingLocationID = VC.ToInt32(this.cboLocation.SelectedValue);
//                }

//                this.cboCustomer.SelectedValue = VC.ToInt32(objCart.CustomerID);

//                bool maintenanceHold = VC.ToBoolean(objCart.IsMaintenanceHold);
//                if (maintenanceHold)
//                {
//                    this.rdoYes.Checked = true;
//                }
//                else
//                {
//                    this.rdoNo.Checked = true;
//                }

//                this.txtNotes.Text = objCart.Notes;

//                if (objCart.Manufacturer == string.Empty)
//                {
//                    this.cboManufacturer.Text = VC.ToString("<" + SelectAllEnum.Unknown + ">").Trim();
//                }
//                else
//                {
//                    this.cboManufacturer.Text = VC.ToString(objCart.Manufacturer);
//                }

//                this.txtModelNo.Text = objCart.ModelNo;

//                bool isBranded = VC.ToBoolean(objCart.IsBranded);
//                if (isBranded)
//                {
//                    this.rdoBrandedYes.Checked = true;
//                }
//                else
//                {
//                    this.rdoBrandedNo.Checked = true;
//                }
//            }
//        }

//        /// <summary>
//        /// Function loads values into Date in service, Color, Hanger Bar, Swivel Qty. and Size
//        /// as of last record inserted.
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// </summary>
//        private void FillControls()
//        {
//            this.objCart = new List<Cart>();
//            this.objCart = BL.Cart.CartSelect();

//            if (this.id > 0)
//            {
//                Entities.Cart Cart = this.objCart.Find(
//                   delegate(Entities.Cart c)
//                   {
//                       return c.ID == this.id;
//                   }
//                   );

//                this.FillValues(Cart);
//            }
//            else if (this.humanReadableCartID > 0)
//            {
//                Entities.Cart Cart = this.objCart.Find(
//                   delegate(Entities.Cart c)
//                   {
//                       return c.HumanRedableCartID == this.humanReadableCartID;
//                   }
//                   );

//                this.FillValues(Cart);
//            }
//            else
//            {
//                this.txtTareWeightPounds.Text = "0";
//            }
//        }

//        #endregion Functions

//        #region Form Load and Button Click Functions

//        /// <summary>
//        /// As soon as form loads set caption for the form
//        /// Also set combobox selected index to 0 if item count > 0
//        /// Fill controls in view and edit mode
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>  
//        private void OnFormLoad(object sender, EventArgs e)
//        {
//            this.Text = "TCIS - Carts\\Editor [" + this.operation + "]";

//            switch (this.operation)
//            {
//                case OperationEnum.Create:
//                    if (this.humanReadableCartID != 0)
//                    {
//                        this.txtHumanReadableCartID.Text = VC.ToString(this.humanReadableCartID);
//                    }

//                    if (!string.IsNullOrEmpty(this.machineReadableCartID))
//                    {
//                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
//                    }
//                    break;

//                case OperationEnum.Edit:
//                    this.txtReadRFIDTransponder.Enabled = false;
//                    if (this.humanReadableCartID != 0)
//                    {
//                        this.txtReadRFIDTransponder.Text = VC.ToString(this.humanReadableCartID);
//                        this.txtReadRFIDTransponder.Text = this.machineReadableCartID;
//                    }

//                    this.dtpCreated.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
//                    this.dtpModified.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
//                    break;

//                default:
//                    break;
//            }

//            BL.Cart.FillColorComboBox(this.cboColor, true, SelectAllEnum.Select);
//            BL.Cart.FillManufacturerComboBox(this.cboManufacturer, true, SelectAllEnum.Unknown);
//            BL.Size.FillSizeComboBox(this.cboSize, true, SelectAllEnum.Select);
//            BL.Customer.FillCustomerComboboxWithUniversal(this.cboCustomer, true, SelectAllEnum.Select);
//            BL.Customer.FillCustomerCombobox(this.cboLocation, true, SelectAllEnum.Plant);

//            // Values are hard coded as client wanted them to be fixed
//            this.cboSize.Text = "48x28x66";
//            this.dtpDateInService.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
//            this.dtpDateInspected.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));
//            this.dtpDateTareWeightVerified.Value = VC.ToDateTime(Convert.ToDateTime("1/1/2001"));

//            this.txtTareWeightPounds.Text = "0";

//            this.dtpDateInspected.Checked = false;

//            this.FillControls();

//            this.cboColor_SelectionChangeCommitted(sender, e);

//            if (!string.IsNullOrEmpty(this.machineReadableCartID))
//            {

//            }
//            else
//            {
//                this.btnRFIDTransponder.Select();
//            }

//            this.lblStarNotes.Visible = false;
//            this.lblWaiting.Visible = false;
//        }

//        /// <summary>
//        /// Function performs insert
//        /// It calls ValidateForm(). if Input is valid, 
//        /// It will check for necessary duplicate values and ask for user confirmation
//        /// If user confirms input then appropriate operation takes place.
//        /// Function returns true if operation is performed 
//        /// else returns false;
//        /// Created By  : Suvarna S.    Date : 
//        /// Modified By : Suvarna S.    Date : 07-Feb-2011
//        /// Mod Reason  : Combined insert and update functionality on single form
//        /// </summary>
//        /// <returns>bool</returns>
//        private bool OnOkClick()
//        {
//            bool flagPerformInsert = false;

//            switch (this.operation)
//            {
//                case OperationEnum.Create:
//                    if (this.ValidateForm())
//                    {
//                        flagPerformInsert = this.CartInsert();
//                    }
//                    else
//                    {
//                        flagPerformInsert = false;
//                    }
//                    break;

//                case OperationEnum.Edit:
//                    if (this.ValidateForm())
//                    {
//                        flagPerformInsert = this.CartUpdate();
//                    }
//                    else
//                    {
//                        flagPerformInsert = false;
//                    }
//                    break;

//                default:
//                    flagPerformInsert = true;
//                    break;
//            }

//            return flagPerformInsert;
//        }

//        /// <summary>
//        /// Function reads data from RFID
//        /// Created By  : Suvarna S.    Date : 01-Nov-2011
//        /// Modified By :               Date : 
//        /// Mod Reason  : 
//        /// </summary>
//        /// <param name="info"></param>
//        public void InfoMessageCartID(String info)
//        {
//            if (txtReadRFIDTransponder.InvokeRequired)
//            {
//                string data = serialPort.ReadLine();

//                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
//                txtReadRFIDTransponder.Invoke(method, new object[] { info });
//            }

//            txtReadRFIDTransponder.Text = info;

//            this.btnRFIDTransponder.Select();
//        }

//        /// <summary>
//        /// Function makes entry in event log.
//        /// Created By  : Suvarna S.    Date : 01-Nov-2011
//        /// Modified By :               Date : 
//        /// Mod Reason  : 
//        /// </summary>
//        private void InsertEventlog(string id)
//        {
//            Entities.EventLog objEventLog = new Entities.EventLog();
//            objEventLog.TransactionType = "Cart";
//            objEventLog.OperationType = Convert.ToString(this.operation);
//            objEventLog.TransactionID = "";
//            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
//            objEventLog.Date = DateTime.Now;
//            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
//            objEventLog.LoggedOut = DateTime.Now;
//            objEventLog.Data = id + " " +
//                " Cart ID# - " + this.txtReadRFIDTransponder.Text.Trim() + " " +
//                " Machine readable Cart ID#" + this.machineReadableCartID + " " +
//                " If, upon trying to save the record, and TCIS is complaining that " + this.machineReadableCartID +
//                " is already assigned to some other cart.  Why couldn't it just find that cart a minute ago?";

//            BL.EventLog.EventLogInsert(objEventLog);
//        }

//        /// <summary>
//        /// Function will display message 
//        /// if the transponder code is already assigned to another cart id #.
//        /// Created By  : Suvarna S.    Date : 02-November-2011
//        /// Modified By :               Date : 
//        /// Mod Reason  : 
//        /// </summary>
//        private bool DisplayMessage()
//        {
//            this.InsertEventlog(VC.ToString(this.humanReadableCartID));

//            bool overrideFlag = true;

//            this.drResult = MessageBox.Show("Transponder code already assigned to another Cart ID#.");

//            if (this.drResult == System.Windows.Forms.DialogResult.No)
//            {
//                this.txtReadRFIDTransponder.Text = string.Empty;
//                this.btnRFIDTransponder.Select();
//            }

//            this.InsertEventlog(VC.ToString(this.humanReadableCartID));

//            return overrideFlag;
//        }

//        #endregion Form Load and Button Click Functions

//        #region Form Events

//        private void ManageCartsAForm_Load(object sender, EventArgs e)
//        {
//            try
//            {
//                this.OnFormLoad(sender, e);
//                this.formLoadCompleteFlag = true;
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        /// <summary>
//        /// Modified By: Ravi K        Date: 21st Dec 2012
//        /// Remarks: Added the parameter for Barcode Asset Tag
//        /// </summary>
//        /// <param name="sender"></param>
//        /// <param name="e"></param>
//        private void btnOK_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                if (this.OnOkClick())
//                {
//                    this.drResult = System.Windows.Forms.DialogResult.OK;
//                    this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartID.Text.Trim());

//                    //Written by Ravi on 21st Dec 2012 for Barcode Asset Tag
//                    this.barcodeAssetTag = VC.ToInt32(this.txtBarcodeAssetTag.Text.Trim());

//                    this.tareWeight = VC.ToInt32(this.txtTareWeightPounds.Text.Trim());

//                    if (this.rdoHandgerBarYes.Checked)
//                    {
//                        this.hangerBar = true;
//                    }
//                    else
//                    {
//                        this.hangerBar = false;
//                    }

//                    if (this.rdo2.Checked)
//                    {
//                        this.swivelQuantity = 2;
//                    }
//                    else
//                    {
//                        this.swivelQuantity = 4;
//                    }

//                    this.cartColor = this.cboColor.Text.Trim();
//                    this.Close();
//                }
//                else
//                {
//                    this.drResult = DialogResult.Cancel;
//                }
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                this.drResult = DialogResult.Cancel;
//                this.Close();
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void txtHumanReadableCartID_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                errorProvider.SetError(this.txtHumanReadableCartID, string.Empty);
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void txtTareWeightPounds_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                errorProvider.SetError(this.txtTareWeightPounds, string.Empty);

//                if (this.formLoadCompleteFlag)
//                {
//                    dtpDateTareWeightVerified.Value = DateTime.Now;
//                }
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void CartCreateForm_KeyDown(object sender, KeyEventArgs e)
//        {
//            try
//            {
//                if (e.KeyCode == Keys.Escape)
//                {
//                    this.Close();
//                }
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void cboColor_TextChanged(object sender, EventArgs e)
//        {
//            try
//            {
//                errorProvider.SetError(this.cboColor, string.Empty);
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void cboSize_SelectionChangeCommitted(object sender, EventArgs e)
//        {
//            try
//            {
//                errorProvider.SetError(this.cboSize, string.Empty);
//            }
//            catch (Exception ex)
//            {
//                Classes.Common.DisplayError(ex);
//            }
//        }

//        private void serialPort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
//        {
//            string data = string.Empty;

//            InfoMessageCartID(data);

//            serialPort.Close();
//        }

//        private void btnColor_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                ColorDialog colorDlg = new ColorDialog();
//                colorDlg.AllowFullOpen = false;
//                colorDlg.AnyColor = true;
//                colorDlg.SolidColorOnly = false;
//                colorDlg.Color = Color.Red;

//                if (colorDlg.ShowDialog() == DialogResult.OK)
//                {
//                    this.rColor = colorDlg.Color.R;
//                    this.gColor = colorDlg.Color.G;
//                    this.bColor = colorDlg.Color.B;

//                    this.cboColor.BackColor = colorDlg.Color;

//                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(
//                        Classes.Common.ToHexColorContras(
//                       Classes.Common.ToHexColor(this.rColor + "," + this.gColor + "," + this.bColor)));

//                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
//                        Color.White : Color.Black);

//                    this.cboColor.ForeColor = foreColor;
//                }
//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);
//            }
//        }

//        private void cboColor_SelectionChangeCommitted(object sender, EventArgs e)
//        {
//            try
//            {
//                txtColor.Text = this.cboColor.Text.Trim();

//                DataTable dtColor = (DataTable)cboColor.DataSource;

//                int id = Convert.ToInt32(cboColor.SelectedValue);
//                DataRow[] dtRow = dtColor.Select("Id = '" + id + "'");

//                if ((dtRow != null) && (dtRow.Length > 0))
//                {
//                    if (!string.IsNullOrEmpty(VC.ToString(dtRow[0]["ColorVisual"])))
//                    {
//                        txtColor.BackColor = System.Drawing.ColorTranslator.FromHtml(
//                               Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"])));

//                        System.Drawing.Color clrContras =
//                            System.Drawing.ColorTranslator.FromHtml(
//                            Classes.Common.ToHexColorContras(
//                          Classes.Common.ToHexColor(VC.ToString(dtRow[0]["ColorVisual"]))));

//                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
//                            Color.White : Color.Black);
//                        txtColor.ForeColor = foreColor;

//                        string[] rgbColors = new string[3];
//                        rgbColors = VC.ToString(dtRow[0]["ColorVisual"]).Split(',');

//                        this.rColor = Convert.ToInt32(rgbColors[0]);
//                        this.gColor = Convert.ToInt32(rgbColors[1]);
//                        this.bColor = Convert.ToInt32(rgbColors[2]);
//                    }
//                    else
//                    {
//                        this.SetBackColorEmpty(cboColor, txtColor);
//                    }
//                }
//                else
//                {
//                    this.SetBackColorEmpty(cboColor, txtColor);
//                }
//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);
//            }
//        }

//        private void cboLocation_SelectionChangeCommitted(object sender, EventArgs e)
//        {
//            try
//            {
//                if (this.existingLocationID != VC.ToInt32(this.cboLocation.SelectedValue))
//                {
//                    if (string.IsNullOrEmpty(this.txtNotes.Text.Trim()))
//                    {
//                        this.lblStarNotes.Visible = true;
//                        errorProvider.SetError(this.txtNotes, "Please enter manual transfer reason.");
//                    }
//                }
//                else
//                {
//                    this.lblStarNotes.Visible = false;
//                    errorProvider.SetError(this.txtNotes, string.Empty);
//                }
//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);
//            }
//        }

//        private void txtHumanReadableCartID_KeyDown(object sender, KeyEventArgs e)
//        {
//            try
//            {
//                if (e.KeyCode == Keys.Tab)
//                {
//                    this.btnRFIDTransponder.Select();
//                }
//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);
//            }
//        }

//        private void btnRFIDTransponder_Click(object sender, EventArgs e)
//        {
//            try
//            {
//                // Get port name
//                string port = BL.SystemSettings.SystemSettingsSelectValue(
//                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

//                if (!string.IsNullOrEmpty(port))
//                {
//                    serialPort = new SerialPort(port, 9600, Parity.None, 8);

//                    serialPort.Open();

//                    string data = serialPort.ReadLine();

//                    this.InsertEventlog(data);

//                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

//                    if (isCodeValid)
//                    {
//                        InfoMessageCartID(data);

//                        this.btnRFIDTransponder.Focus();
//                    }
//                    else
//                    {
//                        MessageBox.Show("Transponder code invalid. Try again.");
//                        this.btnRFIDTransponder.Select();
//                    }
//                    this.InsertEventlog(data);
//                }
//                else
//                {
//                    MessageBox.Show("Please specify port name in System Settings.");
//                }
//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);
//                this.txtReadRFIDTransponder.Select();
//            }
//            finally
//            {
//                if (serialPort != null)
//                {
//                    serialPort.Close();
//                }
//            }
//        }


//        private void txtHumanReadableCartID_Leave(object sender, EventArgs e)
//        {
//            try
//            {
//                //if (Keys.KeyCode == Keys.Enter)
//                //{
//                if (((this.txtHumanReadableCartID.Text.Length >= 1) && ((this.txtHumanReadableCartID.Text == "0") || (this.txtHumanReadableCartID.Text == "00") ||
//                (this.txtHumanReadableCartID.Text == "000") || (this.txtHumanReadableCartID.Text == "0000"))))
//                {
//                    MessageBox.Show("Cart ID's with only ZERO's(0) are Invalid.\n Please Enter a Valid Cart ID to Proceed",
//                "Invalid Cart", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
//                    this.txtHumanReadableCartID.Text = string.Empty;
//                    this.txtHumanReadableCartID.Focus();
//                }
//                //   errorProvider.SetError(this.txtHumanReadableCartID, "0");
//                //}

//            }
//            catch (Exception ex)
//            {
//                Common.DisplayError(ex);

//            }
//        }
//        #endregion Form Events
//    }
//}
#endregion commented