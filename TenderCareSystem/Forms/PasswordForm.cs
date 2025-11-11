using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// PasswordForm.cs - File name : This class file is the code behind file for 
    /// PasswordForm, which is used to accept password for any validation purpose.    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Feb-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason :
    /// </history>

    public partial class PasswordForm : BaseForm
    {
        #region Private Variables

        private string password;

        #endregion Private Variables

        #region Public Properties

        public string Password
        {
            get 
            {
                return this.password;
            }
            set
            {
                this.password = value;
            }
        }

        #endregion Public Properties

        #region Constructors

        public PasswordForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Form Events
        
        private void PasswordForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                this.password = this.txtPassword.Text;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void PasswordForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.password = this.txtPassword.Text;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}