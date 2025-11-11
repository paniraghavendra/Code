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
    public partial class RewashAndReturnForm : BaseForm
    {
        public string menuName;

        public RewashAndReturnForm()
        {
            InitializeComponent();
        }

        public RewashAndReturnForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        private void customButton2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPerformRewash_Click(object sender, EventArgs e)
        {
            RewashForm objPerformRewashForm = new RewashForm(menuName);
            objPerformRewashForm.ShowDialog();
        }

        private void btnPerformDiscard_Click(object sender, EventArgs e)
        {
            DiscardForm objPerformDiscardForm = new DiscardForm(menuName);
            objPerformDiscardForm.ShowDialog();
        }

        private void btnReturnProperty_Click(object sender, EventArgs e)
        {
            ReturnPropertyForm objReturnPropertyForm = new ReturnPropertyForm(menuName);
            objReturnPropertyForm.ShowDialog();
        }

        private void btnViewPendingDiscardDelivery_Click(object sender, EventArgs e)
        {
            ViewPendingDiscardDeliveryForm objViewPendingDiscardDeliveryForm = new ViewPendingDiscardDeliveryForm(menuName);
            objViewPendingDiscardDeliveryForm.ShowDialog();
        }

        private void btnViewPendingPropertyDelivery_Click(object sender, EventArgs e)
        {
            ViewPendingPropertyDeliveryForm objViewPendingPropertyDeliveryForm = new ViewPendingPropertyDeliveryForm(menuName);
            objViewPendingPropertyDeliveryForm.ShowDialog();
        }

        private void ManageRewashAndReturnForm_Load(object sender, EventArgs e)
        {
            // Set caption
            //this.Text = TenderCareSystem.Classes.Common.Caption + this.Text;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        /// <summary>
        /// On escape close the form        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ManageRewashAndReturnForm_KeyPress(object sender, KeyPressEventArgs e)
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
