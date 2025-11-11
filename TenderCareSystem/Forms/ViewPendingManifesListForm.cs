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
    public partial class ViewPendingManifesListForm : BaseForm
    {
        public ViewPendingManifesListForm()
        {
            InitializeComponent();
        }

        private void PendingManifesListForm_Load(object sender, EventArgs e)
        {
            // Set caption
            //this.Text = TenderCareSystem.Classes.Common.Caption + this.Text;
            this.Text = Classes.Common.FormCaption(Text);
        }

        /// <summary>
        /// On escape close the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PendingManifesListForm_KeyPress(object sender, KeyPressEventArgs e)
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
