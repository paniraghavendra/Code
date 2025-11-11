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
using System.Reflection;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UserCreateEditDeleteForm.cs - File name : This class file is the code behind file 
    /// for UserCreateEditDeleteForm, 
    /// which is used to view, create, edit and delete users
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/24/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class UserCreateEditDeleteForm : BaseForm
    {
        #region Private variables

        private int id;
        private string loginID;
        private OperationEnum operation;
        private DialogResult drResult;
        private User user;
        private UserPermission userPermission;
        private List<User> objUser;
        private string menuName = string.Empty;

        private int Status =1;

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

        public User User
        {
            set
            {
                user = value;
            }
            get
            {
                return user;
            }
        }

        public int status
        {
            set
            {
                Status = value;
            }
            get
            {
                return Status;
            }
        }
        #endregion Public properties

        #region Constructors

        public UserCreateEditDeleteForm()
        {
            InitializeComponent();
        }

        public UserCreateEditDeleteForm(OperationEnum Mode, string menu)
        {
            InitializeComponent();
            operation = Mode;
            this.menuName = menu;
        }

        #endregion Constructors

        #region General Functions

        /// <summary>
        /// Function enable/disable controls as per mode provided
        /// </summary>
        /// <param name="Option"></param>
        public void EnableDisableInViewMode(OperationEnum Option)
        {            
            switch (Option)
            {
                case OperationEnum.Create:
                    this.Text = Classes.Common.FormCaption(Text);
                    grpUserDetails.Enabled = true;
                    grpAccessRights.Enabled = true;
                    
                    if (TenderCareInformationSystemForm.UserID == 1)
                    {
                        txtName.Enabled = true;
                        txtLoginID.Enabled = true;
                        cboUserType.Enabled = true;
                        cboStatus.Enabled = true;
                        txtNotes.Enabled = true;
                        txtPassword.Enabled = true;
                        this.chkNotDriverNorWM.Enabled = true;
                    }
                    else
                    {
                        if (id == 1)
                        {
                            txtName.Enabled = false;
                            txtLoginID.Enabled = false;
                            cboUserType.Enabled = false;
                            cboStatus.Enabled = false;
                            txtNotes.Enabled = false;
                            txtPassword.Enabled = true;
                            this.chkNotDriverNorWM.Enabled = false;
                        }
                        else
                        {
                            txtName.Enabled = true;
                            txtLoginID.Enabled = true;
                            cboUserType.Enabled = true;
                            cboStatus.Enabled = true;
                            txtNotes.Enabled = true;
                            txtPassword.Enabled = true;
                            this.chkNotDriverNorWM.Enabled = true;
                        }
                    }
                    break;

                case OperationEnum.Edit:
                    this.Text = Classes.Common.FormCaption(Text);
                    grpUserDetails.Enabled = true;
                    grpAccessRights.Enabled = false;

                    if (TenderCareInformationSystemForm.UserID == 1)
                    {
                        if (id != 1)
                        {
                            txtName.Enabled = true;
                            txtLoginID.Enabled = true;
                            cboUserType.Enabled = true;
                            cboStatus.Enabled = true;
                            txtNotes.Enabled = true;
                            txtPassword.Enabled = true;
                            this.chkNotDriverNorWM.Enabled = true;
                        }
                        else
                        {
                            txtName.Enabled = false;
                            txtLoginID.Enabled = false;
                            cboUserType.Enabled = false;
                            cboStatus.Enabled = false;
                            txtNotes.Enabled = false;
                            txtPassword.Enabled = true;
                            this.chkNotDriverNorWM.Enabled = false;
                        }
                    }
                    else
                    {
                        if (id == 1)
                        {
                            txtName.Enabled = false;
                            txtLoginID.Enabled = false;
                            cboUserType.Enabled = false;
                            cboStatus.Enabled = false;
                            txtNotes.Enabled = false;
                            txtPassword.Enabled = false;
                            this.chkNotDriverNorWM.Enabled = false;
                        }                        
                    }
                    break;

                case OperationEnum.EditAccessPrivileges:
                    this.Text = Classes.Common.FormCaption(Text) + " - Edit Access Privileges";                    
                    grpUserDetails.Enabled = false;
                    grpAccessRights.Enabled = true;
                    break;

                case OperationEnum.View :
                    this.Text = Classes.Common.FormCaption(Text);
                    grpUserDetails.Enabled = false;
                    grpAccessRights.Enabled = false;
                    btnOK.Enabled = false;
                    btnCancel.Text = "Close";
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (cboStatus.SelectedIndex == 0)
            {
                errorProvider.SetError(cboStatus, "Please select Status");
                cboStatus.Select();
                validateFlag = false;
            }

            if (cboUserType.SelectedIndex == 0)
            {
                errorProvider.SetError(cboUserType, "Please select User Type");
                cboUserType.Select();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                errorProvider.SetError(txtPassword, "Please enter Password");
                txtPassword.Select();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtLoginID.Text.Trim()))
            {
                errorProvider.SetError(txtLoginID, "Please enter Login ID");
                txtLoginID.Select();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtName.Text.Trim()))
            {
                errorProvider.SetError(txtName, "Please enter Name");
                txtName.Select();
                validateFlag = false;
            }

            if (!IsValidEmail())
            {
                errorProvider.SetError(txtUserEmail, "Please enter valid email id");
                txtUserEmail.Select();
                validateFlag = false;

            }

            if (operation != OperationEnum.EditAccessPrivileges)
            {
                if ((!string.IsNullOrEmpty(txtLoginID.Text.Trim())) && (objUser != null))
                {
                    Entities.User User = objUser.Find(
                    delegate(Entities.User c)
                    {
                        return c.Username == txtLoginID.Text.Trim();
                    }
                    );

                    if (User != null)
                    {
                        if (User.Username == txtLoginID.Text.Trim())
                        {
                            string logID = txtLoginID.Text.Trim();
                            if (loginID == logID)
                            {
                                if (operation != OperationEnum.Edit)
                                {
                                    Classes.Common.ShowMessage("Username already exists");
                                    txtLoginID.Focus();
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Username already exists");
                                txtLoginID.Focus();
                                validateFlag = false;
                            }
                        }
                    }
                }
            }

            return validateFlag;
        }
       
        #endregion General Functions

        #region Insert Functions       

        /// <summary>
        /// Modified By: Ravi K     Date: 18th Dec 2012
        /// Reason     : Added Field for Short Name
        /// </summary>
        private void SetValues()
        {
            user = new Entities.User();
            user.Name = txtName.Text.Trim();
            user.Username = txtLoginID.Text.Trim();
            user.Password = txtPassword.Text;
            user.UserType = Convert.ToByte(cboUserType.SelectedValue);
            user.Status = Convert.ToByte(cboStatus.SelectedValue);
            user.Notes = txtNotes.Text.Trim();
            user.ShortName = txtShortName.Text.Trim();

            if (this.chkNotDriverNorWM.Checked)
            {
                user.NotDriverNorWM = true;
            }
            else
            {
                user.NotDriverNorWM = false;
            }
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool UserInsert()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<UserInsert_Result> objResult = objCon.objTenderCareSystemContainer.UserInsert(user.Name, user.Username,
                user.Password, user.UserType, user.Status,
                user.Notes, TenderCareInformationSystemForm.AppVersion,
                user.NotDriverNorWM,user.ShortName);
            user.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = user.ID;

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.User, VC.ToString(Id), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            UserPermissionInsert(user.ID);

            BL.User.UpdateUserEmailId(user.ID,this.txtUserEmail.Text.Trim());

            return true;
        }

        /// <summary>
        /// Function inserts data to database through form EDM        
        /// </summary>
        private void UserPermissionInsert(int userID)
        {            
            ObjectResult<UserPermissionInsert_Result> objResult;
            userPermission = new Entities.UserPermission();
            ConnectionString objCon = new ConnectionString();
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                1, Convert.ToByte(cboManageUsers.SelectedIndex));                
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                2, Convert.ToByte(cboManageCustomers.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                3, Convert.ToByte(cboManageCarts.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                4, Convert.ToByte(cboManageCustomerUsers.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                5, Convert.ToByte(cboManageLaundryItems.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                6, Convert.ToByte(cboManageUtilitiesAndSupplies.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                7, Convert.ToByte(cboSoiledIn.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                8, Convert.ToByte(cboCleanOut.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                9, Convert.ToByte(cboCleanCartAssignment.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                10, Convert.ToByte(cboManageSortingLabor.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                11, Convert.ToByte(cboCartMaintenance.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                12, Convert.ToByte(cboInventory.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                13, Convert.ToByte(cboManageInvoices.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                14, Convert.ToByte(cboRewashDiscardsProperty.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                15, Convert.ToByte(cboCartManifest.SelectedIndex));
            objResult = objCon.objTenderCareSystemContainer.UserPermissionInsert(userID,
                16, Convert.ToByte(cboViewReports.SelectedIndex));

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.UserPermission, VC.ToString(userID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        }

        #endregion Insert Functions

        #region Update Functions

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool UserUpdate()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserUpdate(id, user.Name, user.Username, user.Password,
                user.UserType, user.Status, user.Notes, TenderCareInformationSystemForm.AppVersion
                ,user.NotDriverNorWM,user.ShortName);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.User, VC.ToString(Id), "");

            BL.User.UpdateUserEmailId(id, this.txtUserEmail.Text.Trim());

            return true;
        }        

        /// <summary>
        /// Function deletes data to database through form EDM
        /// </summary>
        public void UserPermissionDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserPermissionDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.UserPermission, VC.ToString(Id), "");
        }
        
        #endregion Update Functions

        #region Delete Functions

        /// <summary>
        /// Function sets Isdelete flag to true into database through form EDM
        /// </summary>
        public void UserDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.User, VC.ToString(Id), "");
        }

        #endregion Delete Functions

        #region Fill Controls

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Modified By: Ravi K     Date:18th Dec 2012
        /// Reason     : Assigning the database value of Short Name to the Text box control.
        /// </summary>
        private void FillControls()
        {
            objUser = new List<User>();
            objUser = BL.User.UserSelect(Status);

            BL.User.FillUserTypeComboBox(cboUserType, true, SelectAllEnum.Select);
            BL.Common.FillStatusComobBox(cboStatus, true, SelectAllEnum.Select, 1);

            if (id > 0)
            {
                Entities.User User = objUser.Find(
                    delegate(Entities.User c)
                    {
                        return c.ID == id;
                    }
                    );

                if (User != null)
                {
                    txtName.Text = User.Name;
                    txtLoginID.Text = Convert.ToString(User.Username);
                    loginID = Convert.ToString(User.Username);
                    txtPassword.Text = User.Password;
                    cboUserType.SelectedValue = Convert.ToInt32(User.UserType);
                    cboStatus.SelectedValue = Convert.ToInt32(User.Status);
                    txtNotes.Text = User.Notes;
                    txtShortName.Text = User.ShortName;

                    //Added by Umesh on 25/07/2023
                    txtUserEmail.Text = BL.User.GetUserEmailId(User.ID);

                    if (User.NotDriverNorWM)
                    {
                        chkNotDriverNorWM.Checked = true;
                    }
                    else
                    {
                        chkNotDriverNorWM.Checked = false;
                    }

                    // If user is Admin user then full access
                    if (id == 1)
                    {
                        cboCartMaintenance.SelectedIndex = 3;
                        cboCartManifest.SelectedIndex = 3;
                        cboCleanCartAssignment.SelectedIndex = 3;
                        cboCleanOut.SelectedIndex = 3;
                        cboInventory.SelectedIndex = 3;
                        cboManageCarts.SelectedIndex = 3;
                        cboManageCustomers.SelectedIndex = 3;
                        cboManageCustomerUsers.SelectedIndex = 3;
                        cboManageInvoices.SelectedIndex = 3;
                        cboManageLaundryItems.SelectedIndex = 3;
                        cboManageSortingLabor.SelectedIndex = 3;
                        cboManageUsers.SelectedIndex = 3;
                        cboManageUtilitiesAndSupplies.SelectedIndex = 3;
                        cboRewashDiscardsProperty.SelectedIndex = 3;
                        cboSoiledIn.SelectedIndex = 3;
                        cboViewReports.SelectedIndex = 3;
                    }

                    List<UserPermission> objUserPermission = new List<UserPermission>();
                    objUserPermission = BL.User.UserPermissionSelect(this.id);

                    if ((objUserPermission != null) && (objUserPermission.Count > 0))
                    {
                        foreach (UserPermission permission in objUserPermission)
                        {
                            switch (permission.PermissionID)
                            {
                                case 1:
                                    cboManageUsers.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 2:
                                    cboManageCustomers.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 3:
                                    cboManageCarts.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 4:
                                    cboManageCustomerUsers.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 5:
                                    cboManageLaundryItems.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 6:
                                    cboManageUtilitiesAndSupplies.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 7:
                                    cboSoiledIn.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 8:
                                    cboCleanOut.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 9:
                                    cboCleanCartAssignment.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 10:
                                    cboManageSortingLabor.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 11:
                                    cboCartMaintenance.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 12:
                                    cboInventory.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 13:
                                    cboManageInvoices.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 14:
                                    cboRewashDiscardsProperty.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 15:
                                    cboCartManifest.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                case 16:
                                    cboViewReports.SelectedIndex = Convert.ToInt32(permission.RightID);
                                    break;

                                default:
                                    break;
                            }
                        }
                    }
                }
            }            
        }

        /// <summary>
        /// Set combo box selected indexes to 0
        /// </summary>
        private void SetComboboxSelectedIndex()
        {
            if (cboManageUsers.Items.Count > 0)
            {
                cboManageUsers.SelectedIndex = 0;
            }

            if (cboManageCarts.Items.Count > 0)
            {
                cboManageCarts.SelectedIndex = 0;
            }

            if (cboInventory.Items.Count > 0)
            {
                cboInventory.SelectedIndex = 0;
            }

            if (cboSoiledIn.Items.Count > 0)
            {
                cboSoiledIn.SelectedIndex = 0;
            }

            if (cboCleanOut.Items.Count > 0)
            {
                cboCleanOut.SelectedIndex = 0;
            }

            if (cboCartManifest.Items.Count > 0)
            {
                cboCartManifest.SelectedIndex = 0;
            }

            if (cboManageInvoices.Items.Count > 0)
            {
                cboManageInvoices.SelectedIndex = 0;
            }

            if (cboCartMaintenance.Items.Count > 0)
            {
                cboCartMaintenance.SelectedIndex = 0;
            }

            if (cboManageCustomers.Items.Count > 0)
            {
                cboManageCustomers.SelectedIndex = 0;
            }

            if (cboManageCustomerUsers.Items.Count > 0)
            {
                cboManageCustomerUsers.SelectedIndex = 0;
            }

            if (cboManageUtilitiesAndSupplies.Items.Count > 0)
            {
                cboManageUtilitiesAndSupplies.SelectedIndex = 0;
            }

            if (cboManageLaundryItems.Items.Count > 0)
            {
                cboManageLaundryItems.SelectedIndex = 0;
            }

            if (cboRewashDiscardsProperty.Items.Count > 0)
            {
                cboRewashDiscardsProperty.SelectedIndex = 0;
            }

            if (cboCleanCartAssignment.Items.Count > 0)
            {
                cboCleanCartAssignment.SelectedIndex = 0;
            }

            if (cboManageSortingLabor.Items.Count > 0)
            {
                cboManageSortingLabor.SelectedIndex = 0;
            }

            if (cboViewReports.Items.Count > 0)
            {
                cboViewReports.SelectedIndex = 0;
            }
        }
        
        #endregion Fill Controls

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
            bool okFlag = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        okFlag = UserInsert();
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                case OperationEnum.Edit:                    
                    if (ValidateForm())
                    {
                        okFlag = UserUpdate();
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                case OperationEnum.EditAccessPrivileges:                   
                    if (ValidateForm())
                    {
                        UserPermissionDelete();
                        UserPermissionInsert(id);
                        okFlag = true;
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                case OperationEnum.Delete:
                    drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                    if (drResult == DialogResult.Yes)
                    {
                        UserPermissionDelete();
                        UserDelete();
                        okFlag = true;
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                default:
                    okFlag = true;
                    break;
            }

            return okFlag;
        }

        /// <summary>
        /// Function will validate email id entered.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsValidEmail()
        {
            bool isValid = Classes.Common.IsEmailValid(this.txtUserEmail.Text.Trim());

            return isValid;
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
            this.Text = this.menuName + " [" + operation + "]";

            //Added by Umesh on 01/02/2025
            //this.Text = Classes.Common.getCurrentSystemInfoForScreenCaption() + this.menuName + " [" + operation + "]";

            SetComboboxSelectedIndex();

            FillControls();

            //if ((this.operation == OperationEnum.Edit) || (this.operation == OperationEnum.Create))
            //{
            //    this.chkNotDriverNorWM.Enabled = true;
            //}
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
       
        private void ManageUsersAMDForm_Load(object sender, EventArgs e)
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
                    MessageBox.Show("Saved successfully");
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
       
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtName, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void txtLoginID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtLoginID, string.Empty);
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
        
        private void cboUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboUserType, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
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
        
        private void UserCreateEditDeleteForm_KeyDown(object sender, KeyEventArgs e)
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
                // Becouse its will display message for every key down.        
            }
        }

        #endregion Form Events
    }
}