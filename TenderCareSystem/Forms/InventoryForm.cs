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
    public partial class InventoryForm : BaseForm
    {
        private string menuName;
        public InventoryForm()
        {
            InitializeComponent();
        }

        public InventoryForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        private void btnPlaceNewlinenIntoInventory_Click(object sender, EventArgs e)
        {
            // Call to Place new linen into inventory form
            PlaceNewLinenIntoInventoryForm objInventoryPlaceNewLinenForm = new PlaceNewLinenIntoInventoryForm(menuName);
            objInventoryPlaceNewLinenForm.ShowDialog();
        }

        private void btnInjectNewLinenIntoCirculation_Click(object sender, EventArgs e)
        {
            // Call to Inject new linen into circulation form
            InjectNewLinenIntoCirculationForm objInventoryInjectNewLinenIntoCirculationForm = new InjectNewLinenIntoCirculationForm(menuName);
            objInventoryInjectNewLinenIntoCirculationForm.ShowDialog();
        }

        private void btnRemoveLinenFromCirculation_Click(object sender, EventArgs e)
        {
            // Call to Remove line from circulation form
            RemoveLinenFromCirculationForm objInventoryRemoveLinenFromCirculationForm = new RemoveLinenFromCirculationForm(menuName);
            objInventoryRemoveLinenFromCirculationForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            // Set caption            
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        /// <summary>
        /// On escape close the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InventoryForm_KeyPress(object sender, KeyPressEventArgs e)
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
