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
    /// UtilitiesListForm.cs - File name : This class file is the code behind file for 
    /// UtilitiesListForm, 
    /// which is used to display Utilities used during dry cleaning process.
    /// This form will also allow user Create, Edit, Delete utilities item
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 26-Dec-2011
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class UtilitiesListForm : BaseForm
    {
        #region Private variables
                
        private UtilitiesCreateEditForm objManageUtilitiesAndSuppliesAMDForm;
        private OperationEnum operation;
        private int selectedIndex = 0;
        private DialogResult drResult;
        private int id = 0;
        private string menuName = string.Empty;

        #endregion Private variables        
        
        #region Constructors
        
        public UtilitiesListForm()
        {
            InitializeComponent();
        }

        public UtilitiesListForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }   

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls UtilitiesCreateEditForm 
        /// for Create, update, view functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of ManageUtilitiesAndSuppliesAMDForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;
            if (this.dgvUtilitiesAndSuppliesList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(this.dgvUtilitiesAndSuppliesList.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvUtilitiesAndSuppliesList.SelectedRows[0].Index);
            }

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.objManageUtilitiesAndSuppliesAMDForm =
                        new UtilitiesCreateEditForm(this.operation, this.Text);
                    this.objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                    this.drResult = this.objManageUtilitiesAndSuppliesAMDForm.DrResult;
                    this.id = this.objManageUtilitiesAndSuppliesAMDForm.Id;

                    if (this.id != 0)
                    {
                        this.AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (this.dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(
                            ConcurrencyEnum.UtilityItem, this.id))
                        {

                            this.objManageUtilitiesAndSuppliesAMDForm =
                                new UtilitiesCreateEditForm(this.operation, this.Text);
                            this.objManageUtilitiesAndSuppliesAMDForm.Id = this.id;
                            this.objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                            this.drResult = this.objManageUtilitiesAndSuppliesAMDForm.DrResult;

                            this.UpdateGrid(this.objManageUtilitiesAndSuppliesAMDForm, this.id);
                        }

                        // Reset transaction flag
                        BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
                    }
                    break;

                case OperationEnum.Delete:
                    if (this.dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(
                            ConcurrencyEnum.UtilityItem, this.id))
                        {
                            this.drResult = Classes.Common.ConfirmMessageYesNo(
                                Properties.Resources.DeleteMessage);

                            if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                            {
                                this.objManageUtilitiesAndSuppliesAMDForm =
                                    new UtilitiesCreateEditForm();
                                this.objManageUtilitiesAndSuppliesAMDForm.Id = this.id;
                                this.objManageUtilitiesAndSuppliesAMDForm.UtilityItemDelete();

                                // Delete row from datagridview
                                this.DeleteFromGrid();
                            }
                        }

                        // Reset transaction flag
                        BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
                    }
                    break;

                default:
                    if (this.dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        this.objManageUtilitiesAndSuppliesAMDForm =
                            new UtilitiesCreateEditForm(this.operation, this.Text);
                        this.objManageUtilitiesAndSuppliesAMDForm.DisableInViewMode();
                        this.objManageUtilitiesAndSuppliesAMDForm.Id = this.id;
                        this.objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                    }
                    break;               
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AddIntoGrid()
        {
            FillGrid();            
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objUtilitiesEdit"></param>
        /// <param name="idCol"></param>
        private void UpdateGrid(UtilitiesCreateEditForm objUtilitiesEdit, int idCol)
        {
            if (objUtilitiesEdit.UtilityItem != null)
            {
                DataGridViewRow dgvRow = dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex];
                dgvRow.Cells["Name"].Value = objUtilitiesEdit.UtilityItem.Name;
                dgvRow.Cells["UnitOfMeasurement"].Value = objUtilitiesEdit.UtilityItem.UnitOfMeasurement;
                dgvRow.Cells["RateColumnHeading"].Value = objUtilitiesEdit.UtilityItem.RateColumnHeading;
                dgvRow.Cells["Multiplier"].Value = objUtilitiesEdit.UtilityItem.Multiplier;
                dgvRow.Cells["CostPerUnit"].Value = objUtilitiesEdit.UtilityItem.CostPerUnit;
                dgvRow.Cells["IsDeleted"].Value = 0;
                dgvRow.Cells["RateFormat"].Value = objUtilitiesEdit.UtilityItem.RateFormat;
                dgvRow.Cells["Unit"].Value = objUtilitiesEdit.UtilityItem.Unit;

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DeleteFromGrid()
        {
            this.dgvUtilitiesAndSuppliesList.Rows.RemoveAt(this.selectedIndex);
            this.SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// </summary>
        private void FillGrid()
        {
            List<UtilityItem> objUtilityItem = new List<UtilityItem>();
            objUtilityItem = BL.UtilityItem.UtilityItemSelect(1);

            // Get Datatable and add one new column to it ie CustomerName
            DataTable dtUtilityItem = Classes.Common.ListToDataTable(objUtilityItem);

            this.dgvUtilitiesAndSuppliesList.Rows.Clear();
            int count = dtUtilityItem.Rows.Count;

            for (int i = 0; i < count; i++)
            {
                dgvUtilitiesAndSuppliesList.Rows.Add();
            }
            
            int j = 0;
            this.selectedIndex = 0;

            foreach (DataRow row in dtUtilityItem.Rows)
            {
                if (Convert.ToBoolean(row["IsDeleted"]) == false)
                {
                    if (VC.ToString(row["ID"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["ID"].Value = 
                            VC.ToString(row["ID"]);
                        if (Convert.ToInt32(row["ID"]) == this.id)
                        {
                            this.selectedIndex = Convert.ToInt32(
                                this.dgvUtilitiesAndSuppliesList.Rows[j].Index);
                        }
                    }

                    if (VC.ToString(row["Name"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["Name"].Value = row["Name"];
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["RateColumnHeading"])))
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["RateColumnHeading"].Value = 
                            row["RateColumnHeading"];
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["RateFormat"])))
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["RateFormat"].Value = 
                            row["RateFormat"];
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Multiplier"])))
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["Multiplier"].Value = 
                            row["Multiplier"];
                    }

                    if (VC.ToString(row["UnitOfMeasurement"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["UnitOfMeasurement"].Value = 
                            row["UnitOfMeasurement"];
                    }

                    if (VC.ToString(row["MeterReading"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["MeterReading"].Value = 
                            row["MeterReading"];
                    }

                    if (VC.ToString(row["CostPerUnit"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["CostPerUnit"].Value = 
                            row["CostPerUnit"];
                    }

                    if (VC.ToString(row["IsDeleted"]) != null)
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["IsDeleted"].Value = 
                            row["IsDeleted"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["Unit"])))
                    {
                        this.dgvUtilitiesAndSuppliesList.Rows[j].Cells["Unit"].Value =
                            row["Unit"];
                    }

                    j++;
                }
            }

            this.SetGrid();
        }
        
        /// <summary>
        ///  Function does the settings for DataGridView
        /// </summary>
        private void SetGrid()
        {
            dgvUtilitiesAndSuppliesList.Columns["ID"].Visible = false;
            dgvUtilitiesAndSuppliesList.Columns["IsDeleted"].Visible = false;

            dgvUtilitiesAndSuppliesList.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUtilitiesAndSuppliesList.Columns["UnitOfMeasurement"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvUtilitiesAndSuppliesList.Columns["CostPerUnit"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvUtilitiesAndSuppliesList.Columns["CostPerUnit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvUtilitiesAndSuppliesList.Columns["Name"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 20) / 100);
            dgvUtilitiesAndSuppliesList.Columns["UnitOfMeasurement"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 11) / 100);
            dgvUtilitiesAndSuppliesList.Columns["CostPerUnit"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 11) / 100);
            dgvUtilitiesAndSuppliesList.Columns["MeterReading"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 11) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["RateColumnHeading"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 12) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["Multiplier"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 10) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["RateFormat"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 13) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["Unit"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 10) / 100);

            if (dgvUtilitiesAndSuppliesList.Rows.Count > 0)
            {
                switch (this.operation)
                {                    
                    case OperationEnum.Delete:
                        if ((this.selectedIndex != 0) &&
                            ((this.drResult == DialogResult.Cancel || this.drResult == DialogResult.No)))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((this.selectedIndex == 0) && ((this.drResult == DialogResult.Cancel ||
                            this.drResult == DialogResult.No)))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((this.selectedIndex != 0) && (this.drResult == DialogResult.Yes))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex - 1].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex - 1].Cells["Name"].Selected = true;
                        }
                        else if ((this.selectedIndex == 0) && (this.drResult == DialogResult.Yes))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Cells["Name"].Selected = true;
                        }
                        break;

                    default:
                        dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Selected = true;
                        dgvUtilitiesAndSuppliesList.Rows[this.selectedIndex].Cells["Name"].Selected = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(
                TenderCareInformationSystemForm.UserID, 6);

            if ((dtUserPermissions != null) && (dtUserPermissions.Rows.Count > 0))
            {
                switch (Convert.ToInt32(dtUserPermissions.Rows[0]["RightID"]))
                {
                    case 1:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = false;
                        this.btnEdit.Enabled = false;
                        this.btnDelete.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 2:
                        this.btnView.Enabled = false;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnDelete.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 3:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnDelete.Enabled = true;
                        this.btnClose.Enabled = true;
                        break;

                    default:
                        break;
                }
            }
            else
            {
                if (TenderCareInformationSystemForm.UserID != 1)
                {
                    this.btnView.Enabled = false;
                    this.btnCreate.Enabled = false;
                    this.btnEdit.Enabled = false;
                    this.btnDelete.Enabled = false;
                    this.btnClose.Enabled = true;
                }
                else
                {
                    this.btnView.Enabled = true;
                    this.btnCreate.Enabled = true;
                    this.btnEdit.Enabled = true;
                    this.btnDelete.Enabled = true;
                    this.btnClose.Enabled = true;
                }
            }
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form and fill DataGridView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + Text);

            this.SetUserPermissions();

            this.operation = OperationEnum.View;

            dgvUtilitiesAndSuppliesList.Columns.Add("ID", "ID");
            dgvUtilitiesAndSuppliesList.Columns.Add("Name", "Description");
            dgvUtilitiesAndSuppliesList.Columns.Add("UnitOfMeasurement", "UOM");
            dgvUtilitiesAndSuppliesList.Columns.Add("CostPerUnit", "Cost per Unit");
            dgvUtilitiesAndSuppliesList.Columns.Add("MeterReading", "Meter Reading");
            dgvUtilitiesAndSuppliesList.Columns.Add("RateColumnHeading", "Rate Column Heading");
            dgvUtilitiesAndSuppliesList.Columns.Add("Multiplier", "Multiplier");
            dgvUtilitiesAndSuppliesList.Columns.Add("RateFormat", "Rate Format");
            dgvUtilitiesAndSuppliesList.Columns.Add("IsDeleted", "Is Deleted");
            dgvUtilitiesAndSuppliesList.Columns.Add("Unit", "Unit");
            dgvUtilitiesAndSuppliesList.Columns.Add("Chemical", "Chemical");
            dgvUtilitiesAndSuppliesList.Columns.Add("ChemicalType", "ChemicalType");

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
                BL.UtilityItem.UtilityItemUnlockAllTransactions(true);
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
        
        private void ManageUtilitiesAndSuppliesForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.View;
                CallForm(this.operation);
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
                this.operation = OperationEnum.Create;
                CallForm(this.operation);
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
                this.operation = OperationEnum.Edit;
                CallForm(this.operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Delete;
                CallForm(this.operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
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
        
        private void UtilitiesAndUtilitiesListForm_KeyDown(object sender, KeyEventArgs e)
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
                // Becouse its will display message for every key press.        
            }
        }
        
        private void dgvUtilitiesAndSuppliesList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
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

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}