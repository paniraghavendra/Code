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
    /// CustomerUsersCreateEditDeleteForm.cs - File name : This class file is the code behind file 
    /// for CustomerUsersCreateEditDeleteForm, 
    /// which is used to view, create, edit Customer Users
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/04/2010(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CustomerUsersCreateEditDeleteForm : BaseForm
    {
        #region Private variables

        private int id;
        private OperationEnum operation;
        private DialogResult drResult;
        private CustomerUser customerUser;
        private string emailId;
        private List<CustomerUser> objCustomerUser;
        private string menuName = string.Empty;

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

        public CustomerUser CustomerUser
        {
            set
            {
                customerUser = value;
            }
            get
            {
                return customerUser;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerUsersCreateEditDeleteForm()
        {
            InitializeComponent();
        }

        public CustomerUsersCreateEditDeleteForm(OperationEnum Mode, string mnuName)
        {
            InitializeComponent();
            operation = Mode;
            menuName = mnuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>        
        public void DisableInViewMode()
        {
            grpCustomerUserDetails.Enabled = false;
            btnOK.Enabled = false;
            btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            errorProvider.Clear();            

            if (string.IsNullOrEmpty(txtReenterPassword.Text.Trim()))
            {
                errorProvider.SetError(txtReenterPassword, "Please re-enter Confirm Password");
                txtReenterPassword.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                errorProvider.SetError(txtPassword, "Please enter Password");
                txtPassword.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtEmailAddress.Text.Trim()))
            {
                errorProvider.SetError(txtEmailAddress, "Please enter Email Address");
                txtEmailAddress.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtFirstName.Text.Trim()))
            {
                errorProvider.SetError(txtFirstName, "Please enter First Name");
                txtFirstName.Focus();
                validateFlag = false;
            }

            if (validateFlag)
            {
                validateFlag = Classes.Common.IsEmailValid(txtEmailAddress.Text.Trim());
                if (validateFlag == false)
                {
                    errorProvider.SetError(txtEmailAddress, "Please enter valid email id");
                    txtEmailAddress.Focus();
                }
            }

            if ((!string.IsNullOrEmpty(txtEmailAddress.Text.Trim()))
                && (objCustomerUser != null))
            {
                Entities.CustomerUser CustomerUser = objCustomerUser.Find(
                        delegate(Entities.CustomerUser c)
                        {
                            return c.LoginID == txtEmailAddress.Text.Trim();
                        }
                        );

                if (CustomerUser != null)
                {
                    if (CustomerUser.LoginID == txtEmailAddress.Text.Trim())
                    {
                        if (emailId == txtEmailAddress.Text.Trim())
                        {
                            if (operation != OperationEnum.Edit)
                            {
                                Classes.Common.ShowMessage("Email / Login already exists");
                                txtEmailAddress.Focus();
                                validateFlag = false;
                            }
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Email / Login already exists");
                            txtEmailAddress.Focus();
                            validateFlag = false;
                        }
                    }
                }
            }

            if (txtPassword.Text.Trim() != txtReenterPassword.Text.Trim())
            {                
                Classes.Common.ShowMessage("Password and confirm password are not matching");
                validateFlag = false;
            }

            return validateFlag;
        }

        private void SetValues()        
        {
            customerUser = new Entities.CustomerUser();
            customerUser.FirstName = txtFirstName.Text.Trim();
            customerUser.MiddleName = txtMiddleName.Text.Trim();
            customerUser.LastName = txtLastName.Text.Trim();
            customerUser.LoginID = txtEmailAddress.Text.Trim();
            customerUser.Password = txtPassword.Text.Trim();
            customerUser.Phone = txtPhone.Text.Trim();
            customerUser.Status = Convert.ToByte(cboStatus.SelectedValue);
            customerUser.CustomerID = Convert.ToInt32(cboCustomer.SelectedValue);
            customerUser.Notes = txtNotes.Text.Trim();
            customerUser.Designation = VC.ToByte(cboDesignation.SelectedValue);
            customerUser.CreatedDate = Convert.ToDateTime(Classes.Common.GetServerDate().ToShortDateString());
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool CustomerUserInsert()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerUserInsert_Result> objResult = objCon.objTenderCareSystemContainer.CustomerUserInsert
                (customerUser.FirstName, customerUser.MiddleName
                , customerUser.LastName, customerUser.LoginID, customerUser.Password
                , customerUser.Phone, customerUser.Cell, customerUser.Fax
                , customerUser.Email, customerUser.Status, customerUser.CustomerID
                , customerUser.Notes, customerUser.Designation
                , customerUser.CreatedDate, customerUser.LastLogin);
            customerUser.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = customerUser.ID;

            return true;
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool CustomerUserUpdate()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerUserUpdate(id
                , customerUser.FirstName, customerUser.MiddleName
                , customerUser.LastName, customerUser.LoginID
                , customerUser.Password, customerUser.Phone
                , customerUser.Cell, customerUser.Fax
                , customerUser.Email, customerUser.Status
                , customerUser.CustomerID, customerUser.Notes
                , customerUser.Designation, customerUser.LastLogin);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.CustomerUser, VC.ToString(customerUser.ID), "");

            return true;
        }        

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// </summary>
        private void FillControls()
        {
            objCustomerUser = new List<CustomerUser>();
            objCustomerUser = BL.CustomerUser.CustomerUserSelect();

            BL.Common.FillStatusComobBox(cboStatus, false, SelectAllEnum.Select, 0);
            BL.Common.FillDesignationComobBox(cboDesignation, false, SelectAllEnum.Select);
            BL.Customer.FillCustomerCombobox(cboCustomer, false, SelectAllEnum.Select);
            
            if (id > 0)
            {
                Entities.CustomerUser CustomerUser = objCustomerUser.Find(
                        delegate(Entities.CustomerUser c)
                        {
                            return c.ID == id;
                        }
                        );

                if (CustomerUser != null)
                {
                    txtFirstName.Text = CustomerUser.FirstName;
                    txtMiddleName.Text = CustomerUser.MiddleName;
                    txtLastName.Text = CustomerUser.LastName;
                    txtEmailAddress.Text = CustomerUser.LoginID;
                    emailId = CustomerUser.LoginID;
                    txtPassword.Text = CustomerUser.Password;
                    txtReenterPassword.Text = CustomerUser.Password;
                    txtPhone.Text = CustomerUser.Phone;
                    cboStatus.SelectedValue = CustomerUser.Status;
                    cboDesignation.SelectedValue = CustomerUser.Designation;
                    cboCustomer.SelectedValue = CustomerUser.CustomerID;
                    txtNotes.Text = CustomerUser.Notes;
                }
            }
        }        

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function performs insert, update operation.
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
                        flagPerformInsert = CustomerUserInsert();                        
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagPerformInsert = CustomerUserUpdate();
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
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnFormLoad()
        {           
            this.Text = Classes.Common.FormCaption(menuName + "\\" + this.Text) + " [" + operation + "]";
           
            FillControls();
        }

        #endregion Form Load and Button Click Functions
        
        #region Form Events
        
        private void ManageCustomerUsersAMDForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();               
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
       
        private void txtFirstName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtFirstName, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
       
        private void txtEmailAddress_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtEmailAddress, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void txtReenterPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtReenterPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void CustomerUsersCreateEditDeleteForm_KeyDown(object sender, KeyEventArgs e)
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

        private void cboStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboStatus, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDesignation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboDesignation, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}