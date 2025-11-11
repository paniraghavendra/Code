using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// VehicleListForm.cs - File name : This class file is the code behind file 
    /// for VehicleListForm, which is used to create, edit, delete Vehicle
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 09-April-2012
    /// Modified By     : Suvarna S.
    /// Modified Date   : 10-April-2012
    /// Modified Reason : Continued working.
    /// </history>

    public partial class VehicleListForm : Form
    {
        #region Variables

        private string mnuName = string.Empty;
        private OperationEnum operation;
        private int id = 0;
        private int selectedIndex = 0;
        private VehicleForm objVehicleForm;
        private DialogResult drResult;
        private bool handleFlag = false;

        #endregion Variables

        #region Constructors

        public VehicleListForm()
        {
            InitializeComponent();
        }

        public VehicleListForm(string menuName)
        {
            InitializeComponent();
            this.mnuName = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does form loading settings and fill datagridview
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            try
            {
                this.Text = Classes.Common.FormCaption(this.mnuName + "\\Vendor");
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs key down actions
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormKeyDown(KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.btnClose.PerformClick();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs create click action
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnCreateClick()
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

        /// <summary>
        /// Function performs edit click action
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnEditClick()
        {
            try
            {
                this.operation = OperationEnum.Edit;
                this.CallForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs delete click action
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnDeleteClick()
        {
            try
            {
                this.operation = OperationEnum.Delete;
                this.CallForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs close click action
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnCloseClick()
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

        /// <summary>
        /// Function fills DataGridView.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            try
            {
                DataTable dtVehicle = new DataTable();

                dtVehicle = BL.Vehicle.VehicleViewData();

                if ((dtVehicle != null) && (dtVehicle.Rows.Count > 0))
                {
                    this.dgvVehicleList.DataSource = dtVehicle;
                    this.SetGrid();
                }
                else
                {
                    this.dgvVehicleList.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function set grid view column visibility and header text.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGridColumnVisibilityAndHeaderText()
        {
            try
            {
                this.dgvVehicleList.Columns["ID"].Visible = false;
                this.dgvVehicleList.Columns["PhoneNumber2"].Visible = false;
                this.dgvVehicleList.Columns["PhoneNumber3"].Visible = false;
                this.dgvVehicleList.Columns["PhoneNumber4"].Visible = false;
                this.dgvVehicleList.Columns["PhoneNumber5"].Visible = false;
                this.dgvVehicleList.Columns["Driver"].Visible = false;
                this.dgvVehicleList.Columns["IsLocked"].Visible = false;
                this.dgvVehicleList.Columns["IsDeleted"].Visible = false;
                this.dgvVehicleList.Columns["CreatedBy"].Visible = false;
                this.dgvVehicleList.Columns["CreatedDate"].Visible = false;
                this.dgvVehicleList.Columns["ModifiedBy"].Visible = false;
                this.dgvVehicleList.Columns["ModifiedDate"].Visible = false;
                this.dgvVehicleList.Columns["AdditionalInfo1"].Visible = false;
                this.dgvVehicleList.Columns["AdditionalInfo2"].Visible = false;
                this.dgvVehicleList.Columns["AdditionalInfo3"].Visible = false;
                this.dgvVehicleList.Columns["AdditionalInfo4"].Visible = false;
                this.dgvVehicleList.Columns["AdditionalInfo5"].Visible = false;
                this.dgvVehicleList.Columns["EntityState"].Visible = false;
                this.dgvVehicleList.Columns["EntityKey"].Visible = false;

                this.dgvVehicleList.Columns["LicensePlate"].HeaderText = "License Plate";
                this.dgvVehicleList.Columns["PhoneNumber1"].HeaderText = "Phone Number";
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function set grid view column width
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGridColumnWidth()
        {
            try
            {
                this.dgvVehicleList.Columns["Make"].Width =
                    ((this.dgvVehicleList.Width * 10) / 100);
                this.dgvVehicleList.Columns["Model"].Width =
                    ((this.dgvVehicleList.Width * 17) / 100);
                this.dgvVehicleList.Columns["Style"].Width =
                    ((this.dgvVehicleList.Width * 9) / 100);
                this.dgvVehicleList.Columns["Color"].Width =
                    ((this.dgvVehicleList.Width * 13) / 100);
                this.dgvVehicleList.Columns["Doors"].Width =
                    ((this.dgvVehicleList.Width * 7) / 100);
                this.dgvVehicleList.Columns["LicensePlate"].Width =
                    ((this.dgvVehicleList.Width * 9) / 100);
                this.dgvVehicleList.Columns["State"].Width =
                    ((this.dgvVehicleList.Width * 7) / 100);
                this.dgvVehicleList.Columns["Name"].Width =
                    ((this.dgvVehicleList.Width * 13) / 100);
                this.dgvVehicleList.Columns["PhoneNumber1"].Width =
                    ((this.dgvVehicleList.Width * 13) / 100);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function set grid view select row index.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetSelectedRow()
        {
            try
            {
                if (this.dgvVehicleList.Rows.Count > 0)
                {
                    switch (this.operation)
                    {
                        case OperationEnum.Create:
                            if ((this.drResult == DialogResult.Cancel)
                                || (this.drResult == DialogResult.No))
                            {
                                if (this.selectedIndex > 1)
                                {
                                    this.dgvVehicleList.Rows[this.selectedIndex - 1].Selected = true;
                                    this.dgvVehicleList.Rows[this.selectedIndex - 1].Cells["Make"].
                                        Selected = true;
                                }
                                else
                                {
                                    this.dgvVehicleList.Rows[this.selectedIndex].Selected = true;
                                    this.dgvVehicleList.Rows[this.selectedIndex].Cells["Make"].
                                        Selected = true;
                                }
                            }
                            else
                            {
                                this.dgvVehicleList.Rows[this.dgvVehicleList.Rows.Count - 1].Selected = true;
                                this.dgvVehicleList.Rows[this.dgvVehicleList.Rows.Count - 1].
                                    Cells["Make"].Selected = true;
                            }
                            break;

                        case OperationEnum.Edit:
                            this.dgvVehicleList.Rows[this.selectedIndex].Selected = true;
                            this.dgvVehicleList.Rows[this.selectedIndex].Cells["Make"].Selected = true;
                            break;

                        default:
                            if (this.selectedIndex > 0)
                            {
                                this.dgvVehicleList.Rows[this.selectedIndex - 1].Selected = true;
                                this.dgvVehicleList.Rows[this.selectedIndex - 1].Cells["Make"].
                                    Selected = true;
                            }
                            else
                            {
                                this.dgvVehicleList.Rows[0].Selected = true;
                                this.dgvVehicleList.Rows[0].Cells["Make"].Selected = true;
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function does settings DataGridView.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            try
            {
                this.SetGridColumnVisibilityAndHeaderText();
                this.SetGridColumnWidth();
                this.SetSelectedRow();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            try
            {
                this.objVehicleForm = new VehicleForm(OperationEnum.Create, this.Text);
                this.objVehicleForm.ShowDialog();
                this.drResult = this.objVehicleForm.DrResult;
                this.id = this.objVehicleForm.Id;

                if (this.id != 0)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            try
            {
                if (this.dgvVehicleList.Rows.Count > 0)
                {
                    if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Vendor, this.id))
                    {
                        this.objVehicleForm = new VehicleForm(OperationEnum.Edit, this.Text);
                        this.objVehicleForm.Id = this.id;
                        this.objVehicleForm.ShowDialog();
                        this.drResult = this.objVehicleForm.DrResult;

                        // Reset transaction flag
                        BL.Vendor.VendorUpdateLockedFlag(this.id, false);

                        this.FillGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDeleteMode()
        {
            try
            {
                if (this.dgvVehicleList.Rows.Count > 0)
                {
                    if (!Classes.TransactionLock.CheckTransactionLock(
                        ConcurrencyEnum.Vehicle, this.id))
                    {
                        this.drResult = Classes.Common.ConfirmMessageYesNo
                            (Properties.Resources.DeleteMessage);

                        if (drResult == DialogResult.Yes)
                        {
                            BL.Vehicle.VehicleDelete(this.id);

                            this.DeleteFromGrid(this.selectedIndex);
                        }

                        // Reset transaction flag
                        BL.Vehicle.VehicleUpdateLockedFlag(this.id, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDefaultMode()
        {
            try
            {
                if (this.dgvVehicleList.Rows.Count > 0)
                {
                    this.objVehicleForm = new VehicleForm(OperationEnum.View, this.Text);
                    this.objVehicleForm.DisableInViewMode();
                    this.objVehicleForm.Id = this.id;
                    this.objVehicleForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Functions calls VenodrForm 
        /// for Create, update, delete functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallForm()
        {
            try
            {
                // Get id of selected record and set Id property of EquipmenHeadsForm
                // for view, edit and delete operation 
                // Also set selectedIndex of selected record so that when focus returns to datagridview
                // perticular record can be selected.
                this.id = 0;
                if (this.dgvVehicleList.SelectedRows.Count > 0)
                {
                    this.id = Convert.ToInt32(this.dgvVehicleList.SelectedRows[0].Cells["ID"].Value);
                    this.selectedIndex = Convert.ToInt32(this.dgvVehicleList.SelectedRows[0].Index);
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
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="index"></param>
        private void DeleteFromGrid(int index)
        {
            try
            {
                this.dgvVehicleList.Rows.RemoveAt(index);
                this.SetGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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
                BL.Vehicle.VehicleUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Events

        private void VehicleListForm_Load(object sender, EventArgs e)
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

        private void VehicleListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                this.OnFormKeyDown(e);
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
                this.OnCreateClick();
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
                this.OnEditClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnDeleteClick();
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
                this.OnCloseClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvVendorList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    this.handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvVendorList_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;
                    this.btnEdit.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvVehicleList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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

        #endregion Events
    }
}