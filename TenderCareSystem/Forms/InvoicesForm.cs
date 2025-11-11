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
    public partial class InvoicesForm : BaseForm
    {
        TenderCareInformationSystemForm objMdi;
        private string menuName;

        /// <summary>
        ///  Note : Fill customer combobox with all customer names and 'All' as one record.
        /// </summary>

        public InvoicesForm()
        {
            InitializeComponent();
        }

        public InvoicesForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        private void ManageInvoicesForm_Load(object sender, EventArgs e)
        {
            // Set caption
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            // Check combobox item count. if count greater than 0 then set selected index
            if (cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }

            if (cboInvoicesFor.Items.Count > 0)
            {
                cboInvoicesFor.SelectedIndex = 0;
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            // Call to Create Edit Delete Invoices form
            InvoicesCreateEditDeleteForm objManageInvoicesAMDForm = new InvoicesCreateEditDeleteForm(objMdi, "View Invoice");
            objManageInvoicesAMDForm.DisableInViewMode();
            objManageInvoicesAMDForm.ShowDialog();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Call to Create Edit Delete Invoices form
            InvoicesCreateEditDeleteForm objManageInvoicesAMDForm = new InvoicesCreateEditDeleteForm(objMdi, "Create Invoice");
            objManageInvoicesAMDForm.ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Call to Create Edit Delete Invoices form
            InvoicesCreateEditDeleteForm objManageInvoicesAMDForm = new InvoicesCreateEditDeleteForm(objMdi, "Edit Invoice");
            objManageInvoicesAMDForm.ShowDialog();
        }

        /// <summary>
        /// On escape close the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ManageInvoicesForm_KeyPress(object sender, KeyPressEventArgs e)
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
    }
}
