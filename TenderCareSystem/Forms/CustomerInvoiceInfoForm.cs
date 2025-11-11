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
    /// UpdateInvoiceInfoForm.cs - File name : This class file is the code behind file 
    /// for UpdateInvoiceInfoForm, 
    /// which is used to Update Invoice Information
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/10/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerInvoiceInfoForm : BaseForm
    {
        #region Private variables

        private int id;
        private OperationEnum operation;
        private DialogResult drResult;
        private CustomerInvoiceInformation customerInvoiceInformation;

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

        public CustomerInvoiceInformation CustomerInvoiceInformation
        {
            set
            {
                customerInvoiceInformation = value;
            }
            get
            {
                return customerInvoiceInformation;
            }
        }

        #endregion Public properties

        #region Constructors

        public CustomerInvoiceInfoForm()
        {
            InitializeComponent();
        }

        public CustomerInvoiceInfoForm(OperationEnum Mode)
        {
            InitializeComponent();
            operation = Mode;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables controls in view mode.
        /// </summary>
        /// <returns></returns>
        public void DisableInViewMode()
        {
            grpInvoiceDetails.Enabled = false;
        }

        /// <summary>
        /// Function validates form input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            errorProvider.Clear();

            return true;
        }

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
                        flagPerformInsert = InvoiceInformationInsert();                        
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagPerformInsert = InvoiceInformationUpdate();                       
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
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool InvoiceInformationInsert()
        {           
            bool splitBillingFlag = false;

            customerInvoiceInformation = new Entities.CustomerInvoiceInformation();
            customerInvoiceInformation.InvoiceFrequency = VC.ToByte(cboInvoiceFrequency.SelectedIndex);
            customerInvoiceInformation.StartDay = VC.ToByte(cboStartDay.SelectedIndex);

            if (chkSplitBilling.Checked)
            {
                splitBillingFlag = true;
            }
            else
            {
                splitBillingFlag = false;
            }
            customerInvoiceInformation.SplitBilling = splitBillingFlag;

            customerInvoiceInformation.NumberOfDays = VC.ToInt32(txtNumberofDays.Text);     

            return true;
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool InvoiceInformationUpdate()
        {
            bool splitBillingFlag = false;

            customerInvoiceInformation = new Entities.CustomerInvoiceInformation();
            customerInvoiceInformation.InvoiceFrequency = VC.ToByte(cboInvoiceFrequency.SelectedIndex);
            customerInvoiceInformation.StartDay = VC.ToByte(cboStartDay.SelectedIndex);

            if (chkSplitBilling.Checked)
            {
                splitBillingFlag = true;
            }
            else
            {
                splitBillingFlag = false;
            }
            customerInvoiceInformation.SplitBilling = splitBillingFlag;
            customerInvoiceInformation.NumberOfDays = VC.ToInt32(txtNumberofDays.Text);

            return true;
        }

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// </summary>
        public void FillControls(int invoiceFrequency, int startDay, bool flag, string numberofDays)
        {
            cboInvoiceFrequency.SelectedIndex = invoiceFrequency;
            cboStartDay.SelectedIndex = startDay;
            if (flag)
            {
                chkSplitBilling.Checked = true;
            }
            else
            {
                chkSplitBilling.Checked = false;
            }
            txtNumberofDays.Text = numberofDays;
        }        

        #endregion Functions

        #region Form Events
        
        private void UpdateInvoiceInfoForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(Text);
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

        private void CustomerInvoiceInfoForm_KeyDown(object sender, KeyEventArgs e)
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

        private void txtNumberofDays_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtNumberofDays, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}