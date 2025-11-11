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
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// ChangePasswordForm.cs - File name : This class file is the code behind file for 
    /// ChangePasswordForm, which is used to change the password for logged in user.    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/27/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class ChangePasswordForm : BaseForm
    {
        #region Private variables

        private DialogResult drResult;
        private string menuName;
        private int Status = 1;

        #endregion Private variables

        #region Constructors

        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        public ChangePasswordForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function updates the password through EDM to database
        /// </summary>
        private void UpdatePassword()
        {            
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserPasswordUpdate
                (TenderCareInformationSystemForm.UserID, txtConfirmPassword.Text);

             BL.EventLog.LogEntryForEdit(TransactionTypeEnum.ChangePassword,
                VC.ToString(TenderCareInformationSystemForm.UserID), "");

            Classes.Common.ShowMessage("Password updated successfully");
        }

        /// <summary>
        /// Function validates form input
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtConfirmPassword.Text.Trim()))
            {
                errorProvider.SetError(txtConfirmPassword, "Please enter Confirm Password");
                txtConfirmPassword.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtNewPassword.Text.Trim()))
            {
                errorProvider.SetError(txtNewPassword, "Please enter New Password");
                txtNewPassword.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtOldPassword.Text.Trim()))
            {
                errorProvider.SetError(txtOldPassword, "Please enter Current Password");
                txtOldPassword.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        /// <summary>
        /// Function gets data form EDM to match the password for currently logged 
        /// in users password
        /// </summary>
        private bool GetPassword()
        {
            bool validateFlag = false;

            List<User> objUser = new List<User>();
            objUser = BL.User.UserSelect(Status);

            Entities.User User = objUser.Find(
                        delegate(Entities.User c)
                        {
                            return c.ID == TenderCareInformationSystemForm.UserID;
                        }
                        );

            if (User != null)
            {
                if (User.Password == txtOldPassword.Text.Trim())
                {
                    validateFlag = true;
                }
                else
                {
                    validateFlag = false;
                }
            }

            return validateFlag;
        }

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function further calls ValidateForm(), GetPassword() 
        /// And Updates the password into database
        /// </summary>
        private void OnOkClick()
        {
            if (ValidateForm())
            {
                if (GetPassword())
                {
                    if (txtNewPassword.Text.Trim() == txtConfirmPassword.Text.Trim())
                    {
                        drResult = Classes.Common.ConfirmMessageYesNoCancel();
                        if (drResult == DialogResult.Yes)
                        {
                            UpdatePassword();
                            Close();
                        }
                        else if (drResult == DialogResult.No)
                        {
                            Close();
                        }
                    }
                    else
                    {
                        txtNewPassword.Focus();
                        Classes.Common.ShowMessage(
                            "New password and confirm new password are not matching.");
                    }
                }
                else
                {
                    txtOldPassword.Focus();
                    Classes.Common.ShowMessage("Please enter valid current password.");
                }
            }            
        }

        #endregion Form Load and Button Click Functions

        #endregion Functions

        #region Events

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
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
                OnOkClick();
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
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void txtOldPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtOldPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
            errorProvider.SetError(txtNewPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtConfirmPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void ChangePasswordForm_KeyDown(object sender, KeyEventArgs e)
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
                //Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}