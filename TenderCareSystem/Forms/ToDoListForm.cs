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
    public partial class ToDoListForm : BaseForm
    {
        private string menuName;

        public ToDoListForm()
        {
            InitializeComponent();
        }

        public ToDoListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        /// <summary>
        /// On escape close the form        
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ToDoListForm_KeyPress(object sender, KeyPressEventArgs e)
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

        private void ToDoListForm_Load(object sender, EventArgs e)
        {
            // Set caption
            //this.Text = TenderCareSystem.Classes.Common.Caption + this.Text;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateSortingLabor_Click(object sender, EventArgs e)
        {
            UpdateSortingLaborForm objUpdateSortingLaborForm = new UpdateSortingLaborForm();
            objUpdateSortingLaborForm.ShowDialog();
        }

        private void btnUpdateDeliveryDelay_Click(object sender, EventArgs e)
        {
            UpdateDeliveryDelayForm objUpdateDeliveryDelayForm = new UpdateDeliveryDelayForm();
            objUpdateDeliveryDelayForm.ShowDialog();
        }        
    }
}
