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
    public partial class RemoveLinenFromCirculationForm : BaseForm
    {
        private string menuName;

        public RemoveLinenFromCirculationForm()
        {
            InitializeComponent();
        }

        public RemoveLinenFromCirculationForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        private void InventoryRemoveLinenFromCirculationForm_Load(object sender, EventArgs e)
        {
            // Set caption
            //this.Text = TenderCareSystem.Classes.Common.Caption + this.Text;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            if (cboCustomer.Items.Count > 0)
            {
                cboCustomer.SelectedIndex = 0;
            }                      
        }

        /// <summary>
        /// On escape close the form        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InventoryRemoveLinenFromCirculationForm_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            Classes.Common.ConfirmMessageYesNoCancel();
        }

        private void btnSelectItems_Click(object sender, EventArgs e)
        {
            SelectLinenItems objSelectLinenItems = new SelectLinenItems();
            objSelectLinenItems.ShowDialog();
        }
    }
}
