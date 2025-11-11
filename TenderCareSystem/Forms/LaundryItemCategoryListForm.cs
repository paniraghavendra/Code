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
    /// LaundryItemCategory.cs - File name : This class file is the code behind file for 
    /// LaundryItemCategoryForm, 
    /// which is used to display Laundry Item Categories.
    /// This form will also allow user Create, Edit, Delete Linen Item Categories
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/03/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class LaundryItemCategoryListForm : BaseForm
    {
        #region Private variables
               
        private LaundryItemCategoryCreateEditForm objLaundryItemCategoryCreateEditDeleteForm;
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;
        private bool handleFlag; 
        private int id;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool filterFlag = false;
        private string menuName;
        private int divisionID;
        private int categoryID;

        #endregion Private variables

        #region Constructors

        public LaundryItemCategoryListForm()
        {
            InitializeComponent();
        }

        public LaundryItemCategoryListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }     

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls LaundryItemCategoryCreateEditDeleteForm 
        /// for Create, update, view functionality as per the operation provided
        /// Modified By : Suvarna S.    Date : 27-June-2011
        /// Mod Reasone : Added new check in edit mode for changes in transaction since it was taken from database
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {            
            // Get id of selected record and set Id property of LaundryItemCategoryCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (dgvItemsList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvItemsList.SelectedRows[0].Index);

                if (!string.IsNullOrEmpty(txtCustomerDivisionLookup.Text))
                {
                    divisionID = Convert.ToInt32(txtCustomerDivisionLookup.SelectedValue);
                }
                else
                {
                    divisionID = 0;
                }

                if (!string.IsNullOrEmpty(txtCategoryLookup.Text))
                {
                    categoryID = Convert.ToInt32(txtCategoryLookup.SelectedValue);
                }
                else
                {
                    categoryID = 0;
                }
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    objLaundryItemCategoryCreateEditDeleteForm =
                        new LaundryItemCategoryCreateEditForm(operation, divisionID, this.Text);
                    objLaundryItemCategoryCreateEditDeleteForm.ShowDialog();
                    drResult = objLaundryItemCategoryCreateEditDeleteForm.DrResult;
                    id = objLaundryItemCategoryCreateEditDeleteForm.Id;
                                        
                    if (id != 0)
                    {
                        AddIntoGrid(objLaundryItemCategoryCreateEditDeleteForm);
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.LinenItemCategoy, this.id))
                        {
                            objLaundryItemCategoryCreateEditDeleteForm =
                                new LaundryItemCategoryCreateEditForm(operation, this.Text);
                            objLaundryItemCategoryCreateEditDeleteForm.Id = id;
                            objLaundryItemCategoryCreateEditDeleteForm.ShowDialog();
                            drResult = objLaundryItemCategoryCreateEditDeleteForm.DrResult;

                            UpdateGrid(objLaundryItemCategoryCreateEditDeleteForm, id);

                            // Reset transaction flag
                            BL.LinenItemCategory.LinenItemCategoryUpdateLockedFlag(this.id, false);
                        }
                    }
                    break;

                case OperationEnum.Delete:
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.LinenItemCategoy, this.id))
                        {
                            drResult = Classes.Common.ConfirmMessageYesNo
                                (Properties.Resources.DeleteMessage);
                            if (drResult == DialogResult.Yes)
                            {
                                objLaundryItemCategoryCreateEditDeleteForm =
                                    new LaundryItemCategoryCreateEditForm();
                                objLaundryItemCategoryCreateEditDeleteForm.Id = id;
                                objLaundryItemCategoryCreateEditDeleteForm.LinenItemCategoryDelete();

                                // Delete row from datagridview
                                DeleteFromGrid();

                                // Refresh label for DataGridView showing number of records in DataGridView            
                                lblRowsOutOf.Text = "Displaying " + (dgvItemsList.Rows.Count) + " rows out of " + (dgvItemsList.Rows.Count);
                            }

                            // Reset transaction flag
                            BL.LinenItemCategory.LinenItemCategoryUpdateLockedFlag(this.id, false);
                        }
                    }
                    break;

                default:
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        objLaundryItemCategoryCreateEditDeleteForm =
                            new LaundryItemCategoryCreateEditForm(operation, this.Text);
                        objLaundryItemCategoryCreateEditDeleteForm.DisableInViewMode();
                        objLaundryItemCategoryCreateEditDeleteForm.Id = id;
                        objLaundryItemCategoryCreateEditDeleteForm.ShowDialog();
                    }
                    break;                
            }            
        }

        ///// <summary>
        ///// Function will check whether there is any change in the trasaction
        ///// if it is, then return true else return false
        ///// Created By  : Suvarna S.    Date : 27-June-2011
        ///// Modified By :               Date :
        ///// </summary>
        ///// <returns>bool</returns>
        //private bool CheckTransactionChanges()
        //{
        //    bool changeFlag = true;

        //    List<LinenItemCategory> objLinenItemCategory = new List<LinenItemCategory>();
        //    objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelectSingleID(this.id);

        //    if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
        //    {
        //        if (objLinenItemCategory[0].CustomerDivisionID != 
        //            VC.ToInt32(dgvItemsList.SelectedRows[0].Cells["CustomerDivisionID"].Value))
        //        {                    
        //            changeFlag = false;
        //        }

        //        if (objLinenItemCategory[0].Name != VC.ToString(dgvItemsList.SelectedRows[0].Cells["Name"].Value))
        //        {                    
        //            changeFlag = false;
        //        }
        //    }            

        //    return changeFlag;
        //}

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void AddIntoGrid(LaundryItemCategoryCreateEditForm objLaundryItemCategoryEdit)
        {            
            //ClearFilters();
            if (objLaundryItemCategoryEdit.LinenItemCategory != null)
            {
                dgvItemsList.Rows.Add();

                DataGridViewRow dgvRow = dgvItemsList.Rows[dgvItemsList.Rows.Count - 1];

                dgvRow.Cells["ID"].Value = objLaundryItemCategoryEdit.LinenItemCategory.ID;
                dgvRow.Cells["Name"].Value = objLaundryItemCategoryEdit.LinenItemCategory.Name;
                dgvRow.Cells["CustomerDivision"].Value =
                        BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(objLaundryItemCategoryEdit.LinenItemCategory.CustomerDivisionID));               

                SetGrid();
            }
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid(LaundryItemCategoryCreateEditForm objLaundryItemCategoryEdit, int idCol)
        {
            if (objLaundryItemCategoryEdit.LinenItemCategory != null)
            {
                DataGridViewRow dgvRow = dgvItemsList.Rows[selectedIndex];
                dgvRow.Cells["Name"].Value = objLaundryItemCategoryEdit.LinenItemCategory.Name;
                dgvRow.Cells["CustomerDivision"].Value = BL.CustomerDivision.GetCustomerDivision(
                    VC.ToInt32(objLaundryItemCategoryEdit.LinenItemCategory.CustomerDivisionID));

                SetGrid();
            }            
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void DeleteFromGrid()
        {
            dgvItemsList.Rows.RemoveAt(selectedIndex);
            SetGrid();
        }

        /// <summary>
        /// Function get data from EDM and fills DataGridView manually.
        /// </summary>
        private void FillGrid()
        {
            List<LinenItemCategory> objLinenItemCategory = new List<LinenItemCategory>();
            objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelect();

            // Get Datatable and add one new column to it ie CustomerDivisionName
            DataTable dtLinenItemCategory = Classes.Common.ListToDataTable(objLinenItemCategory);

            dtLinenItemCategory.Columns.Add("CustomerDivision");

            foreach (DataRow dtRow in dtLinenItemCategory.Rows)
            {
                dtRow["CustomerDivision"] = BL.CustomerDivision.GetCustomerDivision(Convert.ToInt32(VC.ToString(dtRow["CustomerDivisionID"])));
            }

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtLinenItemCategory.Rows.Count;

            DataView dvFilter = dtLinenItemCategory.DefaultView;

            // Create filter string
            string filter = "CustomerDivision LIKE '%" + txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND Name LIKE '%" + txtCategoryLookup.Text.Trim().Replace("'", "''") + "%'";

            dvFilter.RowFilter = filter;
            dtLinenItemCategory = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView            
            int filteredRowCount = dtLinenItemCategory.Rows.Count;
            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " + totalRowCount;
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }

            dgvItemsList.Rows.Clear();
            int count = dtLinenItemCategory.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                dgvItemsList.Rows.Add();
            }

            int j = 0;
            selectedIndex = 0;
            foreach (DataRow row in dtLinenItemCategory.Rows)            
            {
                if (VC.ToString(row["ID"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if (!filterFlag)
                    {
                        if (Convert.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = Convert.ToInt32(dgvItemsList.Rows[j].Index);
                        }
                    }
                }

                if (VC.ToString(row["CustomerDivision"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["CustomerDivision"].Value = row["CustomerDivision"];                        
                }

                if (VC.ToString(row["Name"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["Name"].Value = row["Name"];
                }                 

                if(row["CustomerDivisionID"] != null)
                {
                    dgvItemsList.Rows[j].Cells["CustomerDivisionID"].Value = row["CustomerDivisionID"];
                }
                j++;
            }

            SetGrid();
        }        

        /// <summary>
        ///  Function does the settings for DataGridView
        /// </summary>
        private void SetGrid()
        {
            dgvItemsList.Columns["ID"].Visible = false;
            dgvItemsList.Columns["CustomerDivisionID"].Visible = false;

            dgvItemsList.Columns["CustomerDivision"].DefaultCellStyle.Alignment = 
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvItemsList.Columns["CustomerDivision"].Width = ((dgvItemsList.Width * 50) / 100);
            dgvItemsList.Columns["Name"].Width = ((dgvItemsList.Width * 43) / 100);           

            if (dgvItemsList.Rows.Count > 0)
            {
                switch (operation)
                {                    
                    case OperationEnum.Delete:
                        if ((selectedIndex != 0) &&
                            ((drResult == DialogResult.Cancel || drResult == DialogResult.No)))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["CustomerDivision"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && ((drResult == DialogResult.Cancel ||
                            drResult == DialogResult.No)))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["CustomerDivision"].Selected = true;
                        }
                        else if ((selectedIndex != 0) && (drResult == DialogResult.Yes))
                        {
                            dgvItemsList.Rows[selectedIndex - 1].Selected = true;
                            dgvItemsList.Rows[selectedIndex - 1].Cells["CustomerDivision"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && (drResult == DialogResult.Yes))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["CustomerDivision"].Selected = true;
                        }
                        break;

                    case OperationEnum.Create:
                        dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Selected = true;
                        dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Cells["CustomerDivision"].Selected = true;
                        break;

                    default:
                        dgvItemsList.Rows[selectedIndex].Selected = true;
                        dgvItemsList.Rows[selectedIndex].Cells["CustomerDivision"].Selected = true;
                        break;
                }
            }            
        }

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtCategoryLookup.Text = string.Empty;
            txtCustomerDivisionLookup.Text = string.Empty;
            filterFlag = false;
            FillGrid();
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form and set default operation mode
        /// Add columns to DataGridView and fill it
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
            operation = OperationEnum.View;

            dgvItemsList.Columns.Add("ID", "ID");
            dgvItemsList.Columns.Add("CustomerDivision", "Customer Division");
            dgvItemsList.Columns.Add("Name", "Linen Item Category");
            dgvItemsList.Columns.Add("CustomerDivisionID", "Customer Division ID");

            FillGrid();
        }

        /// <summary>
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                BL.LinenItemCategory.LinenItemCategoryUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.View;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Create;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Edit;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.LinenItemCategory.LinenItemCategoryUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Delete;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.LinenItemCategory.LinenItemCategoryUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void ManageItemCategoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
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
                
        private void dgvItemsList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void dgvItemsList_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (handleFlag)
                {
                    handleFlag = false;
                    btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void LaundryItemCategoryListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCategoryLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCategoryLookup)).IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        downFlag = true;
                        break;

                    case Keys.Enter:
                        enterFlag = true;
                        if (handleFlag)
                        {
                            FillGrid();
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }       

        private void dgvItemsList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtCustomerDivisionLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtCustomerDivisionLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    filterFlag = true;
                    txtCustomerDivisionLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCategoryLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtCategoryLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    filterFlag = true;
                    txtCategoryLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    this.FillGrid();
            //}
            //catch (Exception ex)
            //{
            //    Common.DisplayError(ex);
            //}
        }

        private void txtCustomerDivisionLookup_Leave(object sender, EventArgs e)
        {
            try
            {
                this.txtCategoryLookup.Select();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}