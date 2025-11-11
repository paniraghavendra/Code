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
    /// UtilitiesAndSuppliesForm.cs - File name : This class file is the code behind file for 
    /// UtilitiesAndSuppliesForm, 
    /// which is used to display Utilities And Supplies used during dry cleaning process.
    /// This form will also allow user Create, Edit, Delete utilities and supplies item
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/04/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class SuppliesListForm : BaseForm
    {
        #region Private variables
                
        private ManageUtilitiesAndSuppliesAMDForm objManageUtilitiesAndSuppliesAMDForm;        
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;
        private int id;
        private string menuName;

        #endregion Private variables        
        
        #region Constructors
        
        public SuppliesListForm()
        {
            InitializeComponent();
        }

        public SuppliesListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }   

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls ManageUtilitiesAndSuppliesAMDForm 
        /// for Create, update, view functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of ManageUtilitiesAndSuppliesAMDForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (dgvUtilitiesAndSuppliesList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvUtilitiesAndSuppliesList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvUtilitiesAndSuppliesList.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    objManageUtilitiesAndSuppliesAMDForm =
                        new ManageUtilitiesAndSuppliesAMDForm(operation, this.Text);
                    objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                    drResult = objManageUtilitiesAndSuppliesAMDForm.DrResult;
                    id = objManageUtilitiesAndSuppliesAMDForm.Id;
                                        
                    if (id != 0)
                    {
                        AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.UtilityItem, this.id))
                        {
                            objManageUtilitiesAndSuppliesAMDForm =
                                new ManageUtilitiesAndSuppliesAMDForm(operation, this.Text);
                            objManageUtilitiesAndSuppliesAMDForm.Id = id;
                            objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                            drResult = objManageUtilitiesAndSuppliesAMDForm.DrResult;

                            // Reset transaction flag
                            BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);

                            UpdateGrid(objManageUtilitiesAndSuppliesAMDForm, id);
                        }
                    }
                    break;

                case OperationEnum.Delete:
                    if (dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.UtilityItem, this.id))
                        {

                            drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                            if (drResult == System.Windows.Forms.DialogResult.Yes)
                            {
                                objManageUtilitiesAndSuppliesAMDForm =
                                    new ManageUtilitiesAndSuppliesAMDForm();
                                objManageUtilitiesAndSuppliesAMDForm.Id = id;
                                objManageUtilitiesAndSuppliesAMDForm.UtilityItemDelete();

                                // Delete row from datagridview
                                DeleteFromGrid();
                            }

                            // Reset transaction flag
                            BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
                        }                       
                    }
                    break;

                default:
                    if (dgvUtilitiesAndSuppliesList.Rows.Count > 0)
                    {
                        objManageUtilitiesAndSuppliesAMDForm =
                            new ManageUtilitiesAndSuppliesAMDForm(operation, this.Text);
                        objManageUtilitiesAndSuppliesAMDForm.DisableInViewMode();
                        objManageUtilitiesAndSuppliesAMDForm.Id = id;
                        objManageUtilitiesAndSuppliesAMDForm.ShowDialog();
                    }
                    break;               
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void AddIntoGrid()
        {
            FillGrid();            
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid(ManageUtilitiesAndSuppliesAMDForm objUtilitiesEdit, int idCol)
        {
            if (objUtilitiesEdit.UtilityItem != null)
            {
                DataGridViewRow dgvRow = dgvUtilitiesAndSuppliesList.Rows[selectedIndex];
                dgvRow.Cells["Name"].Value = objUtilitiesEdit.UtilityItem.Name;
                dgvRow.Cells["UnitOfMeasurement"].Value = objUtilitiesEdit.UtilityItem.UnitOfMeasurement;

                dgvRow.Cells["CostPerUnit"].Value = objUtilitiesEdit.UtilityItem.CostPerUnit;
                dgvRow.Cells["QuantityOnHand"].Value = objUtilitiesEdit.UtilityItem.QuantityOnHand;
                dgvRow.Cells["QuantityOnOrder"].Value = objUtilitiesEdit.UtilityItem.QuantityOnOrder;
                dgvRow.Cells["DateExpected"].Value = Convert.ToDateTime(
                    objUtilitiesEdit.UtilityItem.DateExpected).ToShortDateString();
                dgvRow.Cells["ReorderLevel"].Value = objUtilitiesEdit.UtilityItem.ReorderLevel;
                dgvRow.Cells["LastPhysicalInventory"].Value = Convert.ToDateTime(
                    objUtilitiesEdit.UtilityItem.LastPhysicalInventory).ToShortDateString();
                dgvRow.Cells["NextInventory"].Value = Convert.ToDateTime(
                    objUtilitiesEdit.UtilityItem.NextInventory).ToShortDateString();
                dgvRow.Cells["DaysBetweenInventories"].Value = 
                    objUtilitiesEdit.UtilityItem.DaysBetweenInventories;
                dgvRow.Cells["Multiplier"].Value = objUtilitiesEdit.UtilityItem.Multiplier;
                dgvRow.Cells["RateFormat"].Value = objUtilitiesEdit.UtilityItem.RateFormat;
                dgvRow.Cells["IsDeleted"].Value = 0;  

                SetGrid();
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void DeleteFromGrid()
        {
            dgvUtilitiesAndSuppliesList.Rows.RemoveAt(selectedIndex);
            SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// </summary>
        private void FillGrid()
        {
            List<UtilityItem> objUtilityItem = new List<UtilityItem>();
            objUtilityItem = BL.UtilityItem.UtilityItemSelect(0);

            // Get Datatable and add one new column to it ie CustomerName
            DataTable dtUtilityItem = Classes.Common.ListToDataTable(objUtilityItem);

            dgvUtilitiesAndSuppliesList.Rows.Clear();
            int count = dtUtilityItem.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                dgvUtilitiesAndSuppliesList.Rows.Add();
            }
            
            int j = 0;
            selectedIndex = 0;
            foreach (DataRow row in dtUtilityItem.Rows)
            {
                if (Convert.ToBoolean(row["IsDeleted"]) == false)
                {
                    if (VC.ToString(row["ID"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                        if (Convert.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = Convert.ToInt32(dgvUtilitiesAndSuppliesList.Rows[j].Index);
                        }
                    }

                    if (VC.ToString(row["Name"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["Name"].Value = row["Name"];
                    }

                    if (VC.ToString(row["UnitOfMeasurement"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["UnitOfMeasurement"].Value = row["UnitOfMeasurement"];
                    }

                    //if (VC.ToString(row["UnitOfMeasurement"]) != null)
                    //{
                    //    switch (Convert.ToInt32(VC.ToString(row["UnitOfMeasurement"])))
                    //    {
                    //        case 1:
                    //            dgvUtilitiesAndSuppliesList.Rows[j].Cells["UnitOfMeasurement"].Value = VC.ToString(UnitOfMeasureEnum.KG);
                    //            break;

                    //        case 2:
                    //            dgvUtilitiesAndSuppliesList.Rows[j].Cells["UnitOfMeasurement"].Value = VC.ToString(UnitOfMeasureEnum.Pieces);
                    //            break;

                    //        default:
                    //            break;
                    //    }                        
                    //}

                    if (VC.ToString(row["CostPerUnit"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["CostPerUnit"].Value = row["CostPerUnit"];
                    }

                    if (VC.ToString(row["QuantityOnHand"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["QuantityOnHand"].Value = row["QuantityOnHand"];
                    }

                    if (VC.ToString(row["QuantityOnOrder"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["QuantityOnOrder"].Value = row["QuantityOnOrder"];
                    }

                    if (VC.ToString(row["DateExpected"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["DateExpected"].Value = 
                            Convert.ToDateTime(row["DateExpected"]).ToString("yyyy/MM/dd");
                    }

                    if (VC.ToString(row["ReorderLevel"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["ReorderLevel"].Value = row["ReorderLevel"];
                    }

                    if (VC.ToString(row["LastPhysicalInventory"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["LastPhysicalInventory"].Value = 
                            Convert.ToDateTime(row["LastPhysicalInventory"]).ToString("yyyy/MM/dd");
                    }

                    if (VC.ToString(row["NextInventory"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["NextInventory"].Value = 
                            Convert.ToDateTime(row["NextInventory"]).ToString("yyyy/MM/dd");
                    }

                    if (VC.ToString(row["DaysBetweenInventories"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["DaysBetweenInventories"].Value = row["DaysBetweenInventories"];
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

                    if (VC.ToString(row["IsDeleted"]) != null)
                    {
                        dgvUtilitiesAndSuppliesList.Rows[j].Cells["IsDeleted"].Value = row["IsDeleted"];
                    }

                    j++;
                }
            }

            SetGrid();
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
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnHand"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnOrder"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["DateExpected"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["ReorderLevel"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["LastPhysicalInventory"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["NextInventory"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["DaysBetweenInventories"].DefaultCellStyle.Alignment =
                 DataGridViewContentAlignment.MiddleRight;

            dgvUtilitiesAndSuppliesList.Columns["CostPerUnit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnHand"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnOrder"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["DateExpected"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["ReorderLevel"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["LastPhysicalInventory"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["NextInventory"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvUtilitiesAndSuppliesList.Columns["DaysBetweenInventories"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            dgvUtilitiesAndSuppliesList.Columns["Name"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 10) / 100);
            dgvUtilitiesAndSuppliesList.Columns["UnitOfMeasurement"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["CostPerUnit"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnHand"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["QuantityOnOrder"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["DateExpected"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["ReorderLevel"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["LastPhysicalInventory"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["NextInventory"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            dgvUtilitiesAndSuppliesList.Columns["DaysBetweenInventories"].Width = 
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["Multiplier"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);
            this.dgvUtilitiesAndSuppliesList.Columns["RateFormat"].Width =
                ((dgvUtilitiesAndSuppliesList.Width * 8) / 100);

            if (dgvUtilitiesAndSuppliesList.Rows.Count > 0)
            {
                switch (operation)
                {                    
                    case OperationEnum.Delete:
                        if ((selectedIndex != 0) &&
                            ((drResult == DialogResult.Cancel || drResult == DialogResult.No)))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && ((drResult == DialogResult.Cancel ||
                            drResult == DialogResult.No)))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex != 0) && (drResult == DialogResult.Yes))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex - 1].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex - 1].Cells["Name"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && (drResult == DialogResult.Yes))
                        {
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Selected = true;
                            dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Cells["Name"].Selected = true;
                        }
                        break;

                    default:
                        dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Selected = true;
                        dgvUtilitiesAndSuppliesList.Rows[selectedIndex].Cells["Name"].Selected = true;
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
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(TenderCareInformationSystemForm.UserID, 6);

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
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            this.SetUserPermissions();

            operation = OperationEnum.View;

            dgvUtilitiesAndSuppliesList.Columns.Add("ID", "ID");
            dgvUtilitiesAndSuppliesList.Columns.Add("Name", "Name");
            dgvUtilitiesAndSuppliesList.Columns.Add("UnitOfMeasurement", "UOM");
            dgvUtilitiesAndSuppliesList.Columns.Add("CostPerUnit", "Cost Per Item");
            dgvUtilitiesAndSuppliesList.Columns.Add("QuantityOnHand", "Quantity On Hand");
            dgvUtilitiesAndSuppliesList.Columns.Add("QuantityOnOrder", "Quantity On Order");
            dgvUtilitiesAndSuppliesList.Columns.Add("DateExpected", "Date Expected");
            dgvUtilitiesAndSuppliesList.Columns.Add("ReorderLevel", "Reorder Level");
            dgvUtilitiesAndSuppliesList.Columns.Add("LastPhysicalInventory", "Last Physical Inventory");
            dgvUtilitiesAndSuppliesList.Columns.Add("NextInventory", "Next Inventory");
            dgvUtilitiesAndSuppliesList.Columns.Add("DaysBetweenInventories", "Days Between Inventories");
            dgvUtilitiesAndSuppliesList.Columns.Add("Multiplier", "Multiplier");
            dgvUtilitiesAndSuppliesList.Columns.Add("RateFormat", "Rate Format");
            dgvUtilitiesAndSuppliesList.Columns.Add("IsDeleted", "Is Deleted");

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
                BL.UtilityItem.UtilityItemUnlockAllTransactions(false);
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
                BL.UtilityItem.UtilityItemUpdateLockedFlag(this.id, false);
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
        
        private void UtilitiesAndSuppliesListForm_KeyDown(object sender, KeyEventArgs e)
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