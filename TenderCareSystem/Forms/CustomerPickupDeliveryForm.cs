using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomersPickupDeliveryForm.cs - File name : This class file is the code behind file 
    /// for CustomersPickupDeliveryForm, 
    /// which is used to view, create, edit Customers Pickup Delivery
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12/09/2010(MM/dd/yyyy)
    /// Modified By     : --
    /// Modified Date   : 05-August-2011
    /// Modified Reason : Changes in database table, added new feilds, changes in code accordingly
    /// </history>

    public partial class CustomerPickupDeliveryForm : BaseForm
    {
        #region Private variables

        private int id;
        private OperationEnum operation;
        private DialogResult drResult;
        private CustomerPickupDelivery customerPickupDelivery;
        private DataTable dtDeliveryDetails;

        #endregion Private variables

        #region Public properties

        public int Id
        {
            set
            {
                id = value;
            }
            get
            {
                return id;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                drResult = value;
            }
            get
            {
                return drResult;
            }
        }

        public CustomerPickupDelivery CustomerPickupDelivery
        {
            set
            {
                customerPickupDelivery = value;
            }
            get
            {
                return customerPickupDelivery;
            }
        }

        public DataTable DeliveryDetails
        {
            set
            {
                dtDeliveryDetails = value;
            }
            get
            {
                return dtDeliveryDetails;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerPickupDeliveryForm()
        {
            InitializeComponent();
        }

        public CustomerPickupDeliveryForm(OperationEnum Mode)
        {
            InitializeComponent();
            operation = Mode;            
        }

        public CustomerPickupDeliveryForm(OperationEnum Mode, DataTable dtDetails)
        {
            InitializeComponent();
            operation = Mode;
            dtDeliveryDetails = dtDetails;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtDeliveryNumber.Text.Trim()))
            {
                errorProvider.SetError(txtDeliveryNumber, "Please enter Delivery Number");
                txtDeliveryNumber.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtPickupNumber.Text.Trim()))
            {
                errorProvider.SetError(txtPickupNumber, "Please enter Pickup Number");
                txtPickupNumber.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }       

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// Modified By : Suvarna S.    Date : 05-August-2011
        /// Mod Reason  : Modified table structure in database, 
        /// accordingly set values from combobox instead of datetimepicker
        /// </summary>
        private bool PickupDeliveryInsert()
        {
            customerPickupDelivery = new Entities.CustomerPickupDelivery();
            customerPickupDelivery.PickupNumber = txtPickupNumber.Text.Trim();
            customerPickupDelivery.PickupTimeHrs = this.cboPickupTimeHrs.Text.Trim();
            customerPickupDelivery.PickupTimeMins = this.cboPickupTimeMins.Text.Trim();
            customerPickupDelivery.PickupTimeAmPm = this.cboPickupTimeAmPm.Text.Trim();
            customerPickupDelivery.DeliveryNumber = txtDeliveryNumber.Text.Trim();
            customerPickupDelivery.DeliveryTimeHrs = this.cboDeliveryTimeHrs.Text.Trim();
            customerPickupDelivery.DeliveryTimeMins = this.cboDeliveryTimeMins.Text.Trim();
            customerPickupDelivery.DeliveryTimeAmPm = this.cboDeliveryTimeAmPm.Text.Trim();

            return true;
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// Modified By : Suvarna S.    Date : 05-August-2011
        /// Mod Reason  : Modified table structure in database, 
        /// accordingly set values from combobox instead of datetimepicker
        /// </summary>
        private bool PickupDeliveryUpdate()
        {
            customerPickupDelivery = new Entities.CustomerPickupDelivery();
            customerPickupDelivery.PickupNumber = txtPickupNumber.Text.Trim();
            customerPickupDelivery.PickupTimeHrs = this.cboPickupTimeHrs.Text.Trim();
            customerPickupDelivery.PickupTimeMins = this.cboPickupTimeMins.Text.Trim();
            customerPickupDelivery.PickupTimeAmPm = this.cboPickupTimeAmPm.Text.Trim();
            customerPickupDelivery.DeliveryNumber = txtDeliveryNumber.Text.Trim();
            customerPickupDelivery.DeliveryTimeHrs = this.cboDeliveryTimeHrs.Text.Trim();
            customerPickupDelivery.DeliveryTimeMins = this.cboDeliveryTimeMins.Text.Trim();
            customerPickupDelivery.DeliveryTimeAmPm = this.cboDeliveryTimeAmPm.Text.Trim();

            return true;
        }        

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Modified By : Suvarna S.    Date : 05-August-2011
        /// Mod Reason  : Replaced datetimepicker controls 
        /// with combobox to set proper time and minute interval
        /// </summary>
        internal void FillControls(int id, string pickupNumber
            , string pickupHrs, string pickupMins, string pickupAmPm
            , string deliveryNumber
            , string deliveryHrs, string deliveryMins, string deliveryAmPm)
        {
            if (id > 0)
            {
                txtPickupNumber.Text = pickupNumber;
                this.cboPickupTimeHrs.Text = pickupHrs;
                this.cboPickupTimeMins.Text = pickupMins;
                this.cboPickupTimeAmPm.Text = pickupAmPm;                
                txtDeliveryNumber.Text = deliveryNumber;
                this.cboDeliveryTimeHrs.Text = deliveryHrs;
                this.cboDeliveryTimeMins.Text = deliveryMins;
                this.cboDeliveryTimeAmPm.Text = deliveryAmPm;
            }            
        }        

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function performs insert, update and delete operation.
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            bool flagPerformInsert = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        flagPerformInsert = PickupDeliveryInsert();                        
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagPerformInsert = PickupDeliveryUpdate();                       
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                default:                    
                    break;
            }
            return flagPerformInsert;
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
        
        private void ManageCustomersPickupDeliveryForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(Text);

                /// Modified By : Suvarna S.    Date : 05-August-2011
                /// Mod Reason  : Set new added combobox selected index
                if (this.operation == OperationEnum.Create)
                {
                    this.cboPickupTimeHrs.SelectedIndex = 0;
                    this.cboPickupTimeMins.SelectedIndex = 0;
                    this.cboPickupTimeAmPm.SelectedIndex = 0;
                    this.cboDeliveryTimeHrs.SelectedIndex = 0;
                    this.cboDeliveryTimeMins.SelectedIndex = 0;
                    this.cboDeliveryTimeAmPm.SelectedIndex = 0;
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
                if (OnOkClick())
                {
                    Close();
                }
                else
                {
                    drResult = DialogResult.Cancel;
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
                drResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtPickupNumber_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtPickupNumber, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDeliveryNumber_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtDeliveryNumber, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void CustomerPickupDeliveryForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }

        #endregion Form Events
    }
}