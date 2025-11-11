using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// VendorForm.cs - File name : This class file is the code behind file 
    /// for VendorForm, which is used to create, edit vendors
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 30-June-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class VendorForm : Form
    {
        #region Variables

        private int id;        
        private DialogResult drResult;
        private OperationEnum operation;
        private string menuName = string.Empty;
        private List<Entities.Vendor> objVendorList;
        private Entities.Vendor objVendor;
        private string vendorName = string.Empty;

        #endregion Variables

        #region Public properties

        public int Id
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

        #endregion Public properties

        #region Constructors

        public VendorForm()
        {
            InitializeComponent();
        }

        public VendorForm(OperationEnum mode, string mnuName)
        {
            InitializeComponent();
            this.operation = mode;
            this.menuName = mnuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to disable controls in view mode
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableInViewMode()
        {
            this.grpVendor.Enabled = false;
        }

        /// <summary>
        /// Function performs form load actions and settings.       
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :     
        /// </summary>
        private void OnFormLoad()
        {
            // Function fills controls in edit and view mode
            this.FillControls();

            this.Text = this.menuName + " [" + this.operation + "]";
        }

        /// <summary>
        /// Function fills controls in edit and view mode
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void FillControls()
        {
            if (this.id > 0)
            {
                // Get data from vendor
                this.objVendorList = new List<Entities.Vendor>();
                this.objVendorList = BL.Vendor.VendorSelectSingle(this.id);

                if ((this.objVendorList != null) && (this.objVendorList.Count > 0))
                {
                    this.txtName.Text = VC.ToString(this.objVendorList[0].Name);
                    this.vendorName = VC.ToString(this.objVendorList[0].Name);
                    this.txtStreetAddress.Text = VC.ToString(this.objVendorList[0].StreetAddress);
                    this.txtCity.Text = VC.ToString(this.objVendorList[0].City);
                    this.txtState.Text = VC.ToString(this.objVendorList[0].State);
                    this.txtPhoneNumber.Text = VC.ToString(this.objVendorList[0].PhoneNumber);
                    this.txtContact.Text = VC.ToString(this.objVendorList[0].Contact);
                }
            }
        }

        /// <summary>
        /// Function validates form input before saving into database
        /// It checks for duplicate values as well
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            if (string.IsNullOrEmpty(this.txtName.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtName, "Please enter vendor name");
                this.txtName.Select();
                validateFlag = false;
            }
            else
            {
                if (this.operation == OperationEnum.Create)
                {
                    string name = BL.Vendor.GetVendorName(this.txtName.Text.Trim());
                    if (!string.IsNullOrEmpty(name))
                    {
                        Common.ShowMessage("Duplicate vendor name");
                        this.txtName.Focus();
                        validateFlag = false;
                    }
                }
                else if (this.operation == OperationEnum.Edit)
                {
                    string name = BL.Vendor.GetVendorName(this.txtName.Text.Trim());
                    if (!string.IsNullOrEmpty(name))
                    {
                        if (name != this.vendorName)
                        {
                            Common.ShowMessage("Duplicate vendor name");
                            this.txtName.Focus();
                            validateFlag = false;
                        }
                    }
                }
            }

            if (validateFlag)
            {
                validateFlag = Classes.Common.IsPhoneNumberValid(this.txtContact.Text.Trim());
                if (validateFlag == false)
                {
                    errorProvider.SetError(this.txtContact, "Please enter valid phone number");
                    this.txtContact.Focus();
                }
            }

            if (validateFlag)
            {
                validateFlag = Classes.Common.IsPhoneNumberValid(this.txtPhoneNumber.Text.Trim());
                if (validateFlag == false)
                {
                    errorProvider.SetError(this.txtPhoneNumber, "Please enter valid phone number");
                    this.txtPhoneNumber.Focus();
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function sets values to entity objects before saving data into database
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>        
        private void SetValues()
        {
            this.objVendor = new Entities.Vendor();
            this.objVendor.ID = this.id;
            this.objVendor.Name = this.txtName.Text.Trim();
            this.objVendor.StreetAddress = this.txtStreetAddress.Text.Trim();
            this.objVendor.City = this.txtCity.Text.Trim();
            this.objVendor.State = this.txtState.Text.Trim();
            this.objVendor.PhoneNumber = this.txtPhoneNumber.Text.Trim();
            this.objVendor.Contact = this.txtContact.Text.Trim();            
        }

        /// <summary>
        /// Function performs necessary action based on operation
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnOKClick()
        {
            if (this.ValidateForm())
            {
                this.SetValues();

                switch (this.operation)
                {
                    case OperationEnum.Create:
                        this.id = BL.Vendor.VendorInsert(this.objVendor);
                        break;

                    case OperationEnum.Edit:
                        this.id = BL.Vendor.VendorUpdate(this.objVendor);
                        break;

                    default:
                        break;                
                }

                this.drResult = DialogResult.OK;
                this.Close();
            }
        }

        /// <summary>
        /// Function performs necessary on cancel click
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnCancelClick()
        {
            this.drResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion Functions

        #region Form Events

        private void VendorForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            } 
        }

        private void VendorForm_KeyDown(object sender, KeyEventArgs e)
        {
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOKClick();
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
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }  
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtName, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}