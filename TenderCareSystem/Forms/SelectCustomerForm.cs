using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SelectCustomerForm.cs - File name : This class file is the code behind file 
    /// for SelectCustomerForm, which is used to select customer.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 31-Jan-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class SelectCustomerForm : BaseForm
    {
        #region Private variables

        private CustomerSelectionCallEnum callFromOption;
        private string menuName = string.Empty;

        #endregion Private variables

        #region Constructors

        public SelectCustomerForm()
        {
            InitializeComponent();
        }       

        public SelectCustomerForm(CustomerSelectionCallEnum callFrom, string menu)
        {
            InitializeComponent();
            this.callFromOption = callFrom;
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does form load settings
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            BL.Customer.FillCustomerCombobox(
                this.cboCustomerName, false, Enums.SelectAllEnum.Select);           
        }

        /// <summary>
        /// Function performs ok click actions
        /// Created By : Suvarna S. Date : 31-Jan-2011
        /// Modified By:            Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            switch (this.callFromOption)
            { 
                case CustomerSelectionCallEnum.CleanShipping:
                    OutgoingCleanForm objCleanOutForm = new OutgoingCleanForm(this.menuName);
                    objCleanOutForm.CustomerID = Convert.ToInt32(this.cboCustomerName.SelectedValue);
                    objCleanOutForm.CustomerName = this.cboCustomerName.Text.Trim();
                    objCleanOutForm.DivisionID = Convert.ToInt32(this.cboCustomerDivision.SelectedValue);
                    objCleanOutForm.DivisionName = this.cboCustomerDivision.Text.Trim();
                    objCleanOutForm.ShowDialog();                    
                    break;

                default:
                    break;
            }           
        }

        #endregion Functions

        #region Form Events

        private void PerformSoilInSelectCustomerForm_Load(object sender, EventArgs e)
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

        private void SoilInSelectCustomerForm_KeyDown(object sender, KeyEventArgs e)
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

        private void cboCustomerName_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Customer.FillDivisionComboboxForSelectedCustomer(this.cboCustomerDivision
                    , false, SelectAllEnum.Select
                    , Classes.VC.ToInt32(this.cboCustomerName.SelectedValue));
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}