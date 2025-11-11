using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// AncillaryChargesListForm.cs - File name : This class file is the code behind file for 
    /// AncillaryChargesListForm, which is used to display Ancillary Charges list.
    /// This form will also allow user Create, Edit, Delete, View Ancillary Charges.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 13-Dec-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 14-Dec-2011
    /// Modified Reason : Continued working.
    /// </history>

    public partial class AncillaryChargesListForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private Enums.OperationEnum operation;
        private int id = 0;
        private int selectedIndex = 0;
        private DialogResult drResult;

        #endregion Private variables

        #region Constructors


        public AncillaryChargesListForm()
        {
            InitializeComponent();
        }

        public AncillaryChargesListForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets text alignment for datagridview.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridTextAlignment()
        {
            // Set header text allignment
            this.dgvAncillaryChargesList.Columns["Description"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["DecimalPlaces"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["MinValue"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["MaxValue"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Set text allignment
            this.dgvAncillaryChargesList.Columns["Description"].DefaultCellStyle.Alignment =
              DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["Unit"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvAncillaryChargesList.Columns["DecimalPlaces"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["MinValue"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["MaxValue"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function sets column width for datagridview.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnWidth()
        {
            this.dgvAncillaryChargesList.Columns["Description"].Width =
                ((this.dgvAncillaryChargesList.Width * 37) / 100);
            this.dgvAncillaryChargesList.Columns["Unit"].Width =
                ((this.dgvAncillaryChargesList.Width * 12) / 100);
            this.dgvAncillaryChargesList.Columns["DecimalPlaces"].Width =
                ((this.dgvAncillaryChargesList.Width * 15) / 100);
            this.dgvAncillaryChargesList.Columns["MinValue"].Width =
                ((this.dgvAncillaryChargesList.Width * 15) / 100);
            this.dgvAncillaryChargesList.Columns["MaxValue"].Width =
                ((this.dgvAncillaryChargesList.Width * 15) / 100);
        }

        /// <summary>
        /// Function sets datagridview selected index after performing any operation.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridSelectecIndex()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                switch (this.operation)
                {
                    case OperationEnum.Create:
                        if ((this.drResult == DialogResult.Cancel)
                            || (this.drResult == DialogResult.No))
                        {
                            if (this.selectedIndex > 1)
                            {
                                this.dgvAncillaryChargesList.Rows[this.selectedIndex - 1].
                                    Selected = true;
                                this.dgvAncillaryChargesList.Rows[this.selectedIndex - 1].
                                    Cells["Description"].Selected = true;
                            }
                            else
                            {
                                this.dgvAncillaryChargesList.Rows[this.selectedIndex].
                                    Selected = true;
                                this.dgvAncillaryChargesList.Rows[this.selectedIndex].
                                    Cells["Description"].Selected = true;
                            }
                        }
                        else
                        {
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex].
                                Selected = true;
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex].
                                Cells["Description"].Selected = true;
                        }
                        break;

                    default:
                        if (this.dgvAncillaryChargesList.Rows.Count > this.selectedIndex)
                        {
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex].Selected = true;
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex].
                                Cells["Description"].Selected = true;
                        }
                        else if (this.dgvAncillaryChargesList.Rows.Count == this.selectedIndex)
                        {
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex - 1].Selected = true;
                            this.dgvAncillaryChargesList.Rows[this.selectedIndex - 1].
                                Cells["Description"].Selected = true;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Function does the settings for DataGridView.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            // Set column visibility
            this.dgvAncillaryChargesList.Columns["ID"].Visible = false;

            // Set text allignment
            this.SetGridTextAlignment();

            // Set column width
            this.SetGridColumnWidth();

            // Set selected index after performing any operation
            this.SetGridSelectecIndex();
        }

        /// <summary>
        /// Function gets data from database and fills DataGridView.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // Get Ancillary Charges data.
            List<Entities.AncillaryCharge> objAncillaryCharge = new List<Entities.AncillaryCharge>();
            objAncillaryCharge = BL.AncillaryCharges.AncillaryChargesSelect();

            // Create datatable to fill grid by iterating through datatable.
            DataTable dtAncillaryCharge = Classes.Common.ListToDataTable(objAncillaryCharge);

            // Clear datagridview
            this.dgvAncillaryChargesList.Rows.Clear();

            int j = 0;

            if ((dtAncillaryCharge != null) 
                && (dtAncillaryCharge.Rows.Count > 0))
            {
                // Add Data into DataGridView
                foreach (DataRow row in dtAncillaryCharge.Rows)
                {
                    this.dgvAncillaryChargesList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(row["ID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["ID"].Value = 
                            row["ID"].ToString();

                        if (Convert.ToInt32(row["ID"]) == this.id)
                        {
                            this.selectedIndex = 
                                Convert.ToInt32(this.dgvAncillaryChargesList.Rows[j].Index);
                        }
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["Description"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Description"].Value = 
                            row["Description"].ToString();
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["Unit"])))                    
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Unit"].Value =
                            row["Unit"].ToString();
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["DecimalPlaces"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["DecimalPlaces"].Value =
                            row["DecimalPlaces"].ToString();
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["MinValue"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["MinValue"].Value =
                            row["MinValue"].ToString();
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["MaxValue"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["MaxValue"].Value =
                            row["MaxValue"].ToString();
                    }

                    j++;
                }
            }
            else
            {
                this.dgvAncillaryChargesList.DataSource = null;
            }

            this.SetGrid();
        }

        /// <summary>
        /// Function will set caption and fill datagridview on form load
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);

            this.dgvAncillaryChargesList.Columns.Add("ID", "ID");
            this.dgvAncillaryChargesList.Columns.Add("Description", "Description");
            this.dgvAncillaryChargesList.Columns.Add("Unit", "Unit");
            this.dgvAncillaryChargesList.Columns.Add("DecimalPlaces", "Decimal Places");
            this.dgvAncillaryChargesList.Columns.Add("MinValue", "Min Value");
            this.dgvAncillaryChargesList.Columns.Add("MaxValue", "Max Value");

            this.FillGrid(); 
        }

        /// <summary>
        /// Function opens Ancillary Charges editor in create mode.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            AncillaryChargesForm objAncillaryChargesForm = 
                new AncillaryChargesForm(OperationEnum.Create, this.caption);
            objAncillaryChargesForm.ShowDialog();

            this.drResult = objAncillaryChargesForm.DrResult;
            this.id = objAncillaryChargesForm.Id;

            if (this.id != 0)
            {
                this.FillGrid();
            }
        }

        /// <summary>
        /// Function opens Ancillary Charges editor in edit mode.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(
                    ConcurrencyEnum.AncillaryCharge, this.id))
                {
                    AncillaryChargesForm objAncillaryChargesForm =
                        new AncillaryChargesForm(OperationEnum.Edit, this.caption);
                    objAncillaryChargesForm.Id = this.id;
                    objAncillaryChargesForm.ShowDialog();
                    this.drResult = objAncillaryChargesForm.DrResult;

                    // Reset transaction flag
                    BL.Equipment.EquipmentUpdateLockedFlag(this.id, false);

                    this.FillGrid();
                }
            }
        }

        /// <summary>
        /// Function opens Ancillary Charges editor in view mode.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDefaultMode()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                AncillaryChargesForm objAncillaryChargesForm =
                        new AncillaryChargesForm(OperationEnum.View, this.caption);
                objAncillaryChargesForm.DisableInViewMode();
                objAncillaryChargesForm.Id = this.id;
                objAncillaryChargesForm.ShowDialog();
            }
        }

        /// <summary>
        /// Function deletes selected ancillary charge.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDeleteMode()
        {
            if (this.dgvAncillaryChargesList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(
                    ConcurrencyEnum.AncillaryCharge, this.id))
                {
                    this.drResult = Classes.Common.ConfirmMessageYesNo
                        (Properties.Resources.DeleteMessage);

                    if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                    {
                        BL.AncillaryCharges.AncillaryChargesDelete(this.id);

                        this.FillGrid();
                    }
                    else
                    {
                        // Reset transaction flag
                        BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                    }
                }
            }
        }

        /// <summary>
        /// Functions calls Ancillary Charges form
        /// for create, update, view functionality as per the operation provided.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallForm()
        {
            // Get id of selected record and set Id property of EquipmentListForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;

            if (this.dgvAncillaryChargesList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(
                    this.dgvAncillaryChargesList.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(
                    this.dgvAncillaryChargesList.SelectedRows[0].Index);
            }

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.InCreateMode();
                    break;

                case OperationEnum.Edit:
                    this.InEditMode();
                    break;

                case OperationEnum.Delete:
                    this.InDeleteMode();
                    break;

                default:
                    this.InDefaultMode();
                    break;
            }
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
                BL.AncillaryCharges.AncillaryChargesUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void AncillaryChargesListForm_Load(object sender, EventArgs e)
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

        private void AncillaryChargesListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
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
                this.CallForm();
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
                this.CallForm();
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
                this.CallForm();
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Equipment.EquipmentUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Delete;
                this.CallForm();
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Customer.CustomerUpdateLockedFlag(this.id, false);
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

        private void dgvAncillaryChargesList_CellMouseDoubleClick(
            object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    this.btnEdit.PerformClick();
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