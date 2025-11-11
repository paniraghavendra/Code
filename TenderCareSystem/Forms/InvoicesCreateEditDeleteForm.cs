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
    public partial class InvoicesCreateEditDeleteForm : BaseForm
    {
        TenderCareInformationSystemForm objMdi;

        public InvoicesCreateEditDeleteForm()
        {
            InitializeComponent();
        }

        public InvoicesCreateEditDeleteForm(TenderCareInformationSystemForm Obj, string Mode)
        {
            InitializeComponent();
            objMdi = Obj;
            this.Text = Mode;
        }

        // Function disables group boxes in view mode
        public void DisableInViewMode()
        {
            grpInvoiceDetails.Enabled = false;
        }

        private void ManageInvoicesAMDForm_Load(object sender, EventArgs e)
        {
            // Set caption            
            this.Text = Classes.Common.FormCaption(Text);

            // Check combobox item count. if count greater than 0 then set selected index
            if (cboCustomerName.Items.Count > 0)
            {
                cboCustomerName.SelectedIndex = 0;
            }

            if (cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }                        
        }

        /// <summary>
        /// On escape close the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ManageInvoicesAMDForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 27) this.Close();
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }

        private void btnDisplayInvoiceInformation_Click(object sender, EventArgs e)
        {
            // Call to Update invoice info form
            CustomerInvoiceInfoForm objUpdateInvoiceInfoForm = new CustomerInvoiceInfoForm();
            objUpdateInvoiceInfoForm.DisableInViewMode();            
            objUpdateInvoiceInfoForm.ShowDialog();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // Display confirm message
            Classes.Common.ConfirmMessageYesNoCancel();
        }
    }
}
