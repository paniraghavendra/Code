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
    public partial class SortingLaborForm : BaseForm
    {
        private bool enterFlag = false;
        private bool downFlag = false;
        private string menuName;

        public SortingLaborForm()
        {
            InitializeComponent();
        }

        public SortingLaborForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        private void FillGrid()
        {
            SetGrid();
        }

        private void SetGrid()
        { }

        private void btnView_Click(object sender, EventArgs e)
        {
            SortingLaborCreateEditDeleteForm objManageSortingLaborAMDForm = new SortingLaborCreateEditDeleteForm();
            objManageSortingLaborAMDForm.DisableInViewMode();
            objManageSortingLaborAMDForm.ShowDialog();
        }       

        private void ManageSortingLaborForm_Load(object sender, EventArgs e)
        {
            // Set caption
            //this.Text = TenderCareSystem.Classes.Common.Caption + this.Text;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
            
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
        private void ManageSortingLaborForm_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnEdit_Click(object sender, EventArgs e)
        {
            UpdateSortingLaborForm objUpdateSortingLaborForm = new UpdateSortingLaborForm();
            objUpdateSortingLaborForm.ShowDialog();
        }

        private void btnUpdateSortingLabor_Click(object sender, EventArgs e)
        {
            UpdateSortingLaborForm objUpdateSortingLaborForm = new UpdateSortingLaborForm();
            objUpdateSortingLaborForm.ShowDialog();
        }

        private void txtCustomerLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {                
                if (enterFlag && downFlag)
                {
                    dgvSortingLabor.Focus();
                    txtCustomerLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCustomerLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
    }
}
