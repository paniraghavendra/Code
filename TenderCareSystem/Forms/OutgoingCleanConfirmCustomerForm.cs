using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// OutgoingCleanConfirmCustomerForm.cs - File name : This class file is the code behind 
    /// file for OutgoingCleanConfirmCustomerForm, 
    /// which is used to confirm customer selection during OC
    /// if the customer selected tries to attempt for the cart which is primary cart for
    /// other customer, this form prompts for the confirmation
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 20-Apr-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class OutgoingCleanConfirmCustomerForm : Form
    {
        #region Variables

        private int cartID;
        private string cartColor = string.Empty;
        private string primaryCustomer = string.Empty;
        private string sendToCustomer = string.Empty;
        private DialogResult drResult;

        #endregion Variables

        #region Public properties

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

        public OutgoingCleanConfirmCustomerForm()
        {
            InitializeComponent();
        }       

        public OutgoingCleanConfirmCustomerForm(int crtID, string color
            , string primaryCust, string sendToCust)
        {
            InitializeComponent();
            this.cartID = crtID;
            this.cartColor = color;
            this.primaryCustomer = primaryCust;
            this.sendToCustomer = sendToCust;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets label values when form loads.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.lblCartIDValue.Text = VC.ToString(this.cartID);
            this.lblCartColorValue.Text = this.cartColor;
            this.lblPrimaryCustomerValue.Text = this.primaryCustomer;
            this.lblSendToValue.Text = this.sendToCustomer;
        }

        #endregion Functions

        #region Events

        private void OutgoingCleanConfirmCustomerForm_Load(object sender, EventArgs e)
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

        private void OutgoingCleanConfirmCustomerForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.btnCancel.PerformClick();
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
                this.drResult = DialogResult.OK;
                this.Close();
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

        #endregion Events
    }
}