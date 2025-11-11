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
    /// CustomerBillToDifferentForm.cs - File name : This class file is the code behind file 
    /// for CustomerBillToDifferentForm, 
    /// which is used to add differnt bill to information of selected customer and division
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 27-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerBillToDifferentForm : Form
    {
        #region Private variables

        private int customerID = 0;
        private int customerDivisionID = 0;

        #endregion Private variables

        #region Public properties

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

        public int CustomerDivisionID
        {
            set
            {
                this.customerDivisionID = value;
            }
            get
            {
                return this.customerDivisionID;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerBillToDifferentForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will perform form load settings.
        /// Created By  : Suvarna S.    Date : 27-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFromLoad()
        {
            DataTable dtDiffBillToInfo = new DataTable();
            dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.CustomerDifferentBillToInfoSelect(
                this.customerID, this.customerDivisionID);

            if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
            {
                this.txtBillToName.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"]);
                this.txtAddLine1.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["AddLine1"]);
                this.txtAddLine2.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["AddLine2"]);
                this.txtCity1.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["City1"]);
                this.cboState1.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["State1"]);
                this.txtZipCode1.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["ZipCode1"]);
                this.txtAttentionTo.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["AttentionTo"]);
                this.txtEmail.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["Email"]);
                this.txtContactThree.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["ContactNumber3"]);
                this.txtContactFour.Text = 
                    Convert.ToString(dtDiffBillToInfo.Rows[0]["ContactNumber4"]);
            }
        }

        /// <summary>
        /// Function will set values to the entity object
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objCustomerDifferentBillToInfo">To set values</param>
        /// <returns>returns Entities.CustomerDifferentBillToInfo object with values set</returns>
        private Entities.CustomerDifferentBillToInfo SetValues(
            Entities.CustomerDifferentBillToInfo objCustomerDifferentBillToInfo)
        {
            objCustomerDifferentBillToInfo.CustomerID = this.customerID;
            objCustomerDifferentBillToInfo.CustomerDivisionID = this.customerDivisionID;
            objCustomerDifferentBillToInfo.BillToName = this.txtBillToName.Text.Trim();
            objCustomerDifferentBillToInfo.AddLine1 = this.txtAddLine1.Text.Trim();
            objCustomerDifferentBillToInfo.AddLine2 = this.txtAddLine2.Text.Trim();
            objCustomerDifferentBillToInfo.City1 = this.txtCity1.Text.Trim();
            objCustomerDifferentBillToInfo.State1 = this.cboState1.Text.Trim();
            objCustomerDifferentBillToInfo.ZipCode1 = this.txtZipCode1.Text.Trim();
            objCustomerDifferentBillToInfo.AttentionTo = this.txtAttentionTo.Text.Trim();
            objCustomerDifferentBillToInfo.Email = this.txtEmail.Text.Trim();
            objCustomerDifferentBillToInfo.ContactNumber3 = this.txtContactThree.Text.Trim();
            objCustomerDifferentBillToInfo.ContactNumber4 = this.txtContactFour.Text.Trim();
            objCustomerDifferentBillToInfo.CreatedBy = TenderCareInformationSystemForm.UserID;
            objCustomerDifferentBillToInfo.CreatedDate = DateTime.Now;

            return objCustomerDifferentBillToInfo;
        }

        /// <summary>
        /// Function will validate form input
        /// if input is valid, it will store differnt bill to information in database
        /// Created By  : Suvarna S.    Date : 27-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            Entities.CustomerDifferentBillToInfo objCustomerDifferentBillToInfo =
                    new Entities.CustomerDifferentBillToInfo();

            objCustomerDifferentBillToInfo = this.SetValues(objCustomerDifferentBillToInfo);

            DataTable dtDiffBillToInfo = new DataTable();
            dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.CustomerDifferentBillToInfoSelect(
                this.customerID, this.customerDivisionID);

            if (dtDiffBillToInfo.Rows.Count > 0)
            {
                // Update info into database
                BL.CustomerDifferentBillToInfo.CustomerDifferentBillToInfoUpdate(
                    objCustomerDifferentBillToInfo);
            }
            else
            {
                // Add info into database
                BL.CustomerDifferentBillToInfo.CustomerDifferentBillToInfoInsert(
                    objCustomerDifferentBillToInfo);
            }

            this.Close();
        }

        /// <summary>
        /// Function validates form for input.
        /// Created By  : Suvarna S.    Date : 27-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            if (string.IsNullOrEmpty(this.txtAttentionTo.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtAttentionTo
                    , "Please enter Attention To");
                this.txtAttentionTo.Focus();
                validateFlag = false;
            }

            if (this.txtZipCode1.Text.Trim().Length < 5)
            {
                this.errorProvider.SetError(this.txtZipCode1
                    , "Zip Code should be minimum of 5 digits.");
                this.txtZipCode1.Focus();
                validateFlag = false;
            }
            else if (string.IsNullOrEmpty(this.txtZipCode1.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtZipCode1, "Please enter Zip Code");
                this.txtZipCode1.Focus();
                validateFlag = false;
            }

            if (this.cboState1.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboState1, "Please select State");
                this.cboState1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(this.txtCity1.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtCity1, "Please enter City");
                this.txtCity1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(this.txtAddLine1.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtAddLine1, "Please enter Address");
                this.txtAddLine1.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(this.txtBillToName.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtBillToName, "Please enter Bill To Name");
                this.txtBillToName.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        #endregion Functions

        #region Form Events

        private void CustomerBillToDifferentForm_Load(object sender, EventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOkClick();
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
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CustomerBillToDifferentForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Form Events
    }
}