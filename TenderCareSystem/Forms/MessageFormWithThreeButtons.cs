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
    /// MessageFormWithThreeButtons.cs - File name : This class file is the code behind file 
    /// for MessageFormWithThreeButtons, which is used display custom message with three buttons
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 29-Sept-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>
    
    public partial class MessageFormWithThreeButtons : Form
    {
        #region Private variables

        private DialogResult drResult;
        private string message;
        private string transactionScreen;
        #endregion Private variables

        #region Public properties

        public DialogResult DrResult
        {
            get
            {
                return this.drResult;
            }
            set
            {
                this.drResult = value;
            }
        }

        public string Message
        {
            get
            {
                return this.message;
            }
            set
            {
                this.message = value;
            }
        }

        public string TransactionScreen
        {
            get
            {
                return this.transactionScreen;
            }
            set
            {
                this.transactionScreen = value;
            }
        }

        #endregion Public properties

        #region Constructors

        public MessageFormWithThreeButtons()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets dialog result to OK and closes the form
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modifed By  :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Function sets dialog result to yes and closes the form
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modifed By  :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCartIsEmptyClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.Yes;
            this.Close();
        }

        /// <summary>
        /// Function set dialog result to cancel and closes the form
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modifed By  :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCancelClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Function sets message when form loads
        /// Created By  : Suvarna S.    Date : 10-Oct-2011
        /// Modifed By  : Ravi K        Date : 03rd Jun 2013
        /// Mod Reason  : Added if condition to hide the Cart Empty Button
        ///               in IS Module.
        /// </summary>
        private void OnFromLoad()
        {
            lblMessage.Text = this.message;
            
            if ((this.transactionScreen != null) || (!string.IsNullOrEmpty(this.TransactionScreen)))
            {
                if (this.TransactionScreen == "Incoming Soil")
                {
                    this.btnOK.Text = "Empty";
                    this.btnCancel.Text = "Not Empty";
                    this.btnCartIsEmtpy.Visible = false;
                    this.btnOK.Location = new Point(95, 75);
                    this.btnCancel.Location = new Point(185, 75);
                }
            }
            
        }

        #endregion Functions

        #region Events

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

        private void btnCartIsEmtpy_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCartIsEmptyClick();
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

        private void MessageFormWithThreeButtons_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.OnCancelClick();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
        
        private void MessageFormWithThreeButtons_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFromLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}