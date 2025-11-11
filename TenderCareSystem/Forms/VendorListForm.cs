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
    /// VendorListForm.cs - File name : This class file is the code behind file 
    /// for VendorListForm, which is used to create, edit and delete vendor
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 29-June-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 30-June-2011 
    /// Modified Reason : Continued working
    /// </history>
    
    public partial class VendorListForm : Form
    {
        #region Variables

        private string mnuName  = string.Empty;
        private OperationEnum operation;
        private int id;
        private int selectedIndex;
        private VendorForm objVendorForm;
        private DialogResult drResult;
        private bool handleFlag = false;

        #endregion Variables

        #region Constructors
       
        public VendorListForm()
        {
            InitializeComponent();
        }

        public VendorListForm(string menuName)
        {
            InitializeComponent();
            this.mnuName = menuName;            
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does form loading settings and fill datagridview
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.mnuName + "\\Vendor");
            this.FillGrid();
        }

        /// <summary>
        /// Function performs key down actions
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormKeyDown(KeyEventArgs e)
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

        /// <summary>
        /// Function performs create click action
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnCreateClick()
        {
            this.operation = OperationEnum.Create;
            this.CallForm();
        }

        /// <summary>
        /// Function performs edit click action
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnEditClick()
        {
            this.operation = OperationEnum.Edit;
            this.CallForm();
        }

        /// <summary>
        /// Function performs delete click action
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnDeleteClick()
        {
            this.operation = OperationEnum.Delete;
            this.CallForm();
        }

        /// <summary>
        /// Function performs close click action
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnCloseClick()
        {
            this.Close();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            DataTable dtVendor = new DataTable();

            List<Vendor> objVendor = new List<Vendor>();
            objVendor = BL.Vendor.VendorSelect();

            if ((objVendor != null) && (objVendor.Count > 0))
            {
                dtVendor = Classes.Common.ListToDataTable(objVendor);
            }

            if ((dtVendor != null) && (dtVendor.Rows.Count > 0))
            {
                this.dgvVendorList.DataSource = dtVendor;
                this.SetGrid();
            }
            else
            {
                this.dgvVendorList.DataSource = null;
            }
        }

        /// <summary>
        /// Created to split SetGrid() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetVisibilityAndWidth()
        {
            this.dgvVendorList.Columns["ID"].Visible = false;
            this.dgvVendorList.Columns["IsDeleted"].Visible = false;
            this.dgvVendorList.Columns["IsLocked"].Visible = false;
            this.dgvVendorList.Columns["EntityState"].Visible = false;
            this.dgvVendorList.Columns["EntityKey"].Visible = false;

            this.dgvVendorList.Columns["StreetAddress"].HeaderText = "Street Address";
            this.dgvVendorList.Columns["PhoneNumber"].HeaderText = "Phone Number";

            this.dgvVendorList.Columns["Name"].Width =
                ((this.dgvVendorList.Width * 15) / 100);
            this.dgvVendorList.Columns["StreetAddress"].Width =
                ((this.dgvVendorList.Width * 22) / 100);
            this.dgvVendorList.Columns["City"].Width =
                ((this.dgvVendorList.Width * 15) / 100);
            this.dgvVendorList.Columns["State"].Width =
                ((this.dgvVendorList.Width * 15) / 100);
            this.dgvVendorList.Columns["PhoneNumber"].Width =
                ((this.dgvVendorList.Width * 15) / 100);
            this.dgvVendorList.Columns["Contact"].Width =
                ((this.dgvVendorList.Width * 15) / 100);
        }

        /// <summary>
        /// Function does settings DataGridView.
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetVisibilityAndWidth();           

            if (this.dgvVendorList.Rows.Count > 0)
            {
                switch (this.operation)
                {
                    case OperationEnum.Create:
                        if ((this.drResult == DialogResult.Cancel)
                            || (this.drResult == DialogResult.No))
                        {
                            if (this.selectedIndex > 1)
                            {
                                this.dgvVendorList.Rows[this.selectedIndex - 1].Selected = true;
                                this.dgvVendorList.Rows[this.selectedIndex - 1].Cells["Name"].
                                    Selected = true;
                            }
                            else
                            {
                                this.dgvVendorList.Rows[this.selectedIndex].Selected = true;
                                this.dgvVendorList.Rows[this.selectedIndex].Cells["Name"].
                                    Selected = true;
                            }
                        }
                        else
                        {
                            this.dgvVendorList.Rows[this.dgvVendorList.Rows.Count - 1].Selected = true;
                            this.dgvVendorList.Rows[this.dgvVendorList.Rows.Count - 1].
                                Cells["Name"].Selected = true;
                        }
                        break;

                    case OperationEnum.Edit:
                        this.dgvVendorList.Rows[this.selectedIndex].Selected = true;
                        this.dgvVendorList.Rows[this.selectedIndex].Cells["Name"].Selected = true;
                        break;

                    default:
                        if (this.selectedIndex > 0)
                        {
                            this.dgvVendorList.Rows[this.selectedIndex - 1].Selected = true;
                            this.dgvVendorList.Rows[this.selectedIndex - 1].Cells["Name"].
                                Selected = true;
                        }
                        else
                        {
                            this.dgvVendorList.Rows[0].Selected = true;
                            this.dgvVendorList.Rows[0].Cells["Name"].Selected = true;
                        }
                        break;
                }
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            this.objVendorForm = new VendorForm(OperationEnum.Create, this.Text);
            this.objVendorForm.ShowDialog();
            this.drResult = this.objVendorForm.DrResult;
            this.id = this.objVendorForm.Id;

            if (this.id != 0)
            {
                this.AddIntoGrid();
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            if (this.dgvVendorList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Vendor, this.id))
                {
                    this.objVendorForm = new VendorForm(OperationEnum.Edit, this.Text);
                    this.objVendorForm.Id = this.id;
                    this.objVendorForm.ShowDialog();
                    this.drResult = this.objVendorForm.DrResult;

                    // Reset transaction flag
                    BL.Vendor.VendorUpdateLockedFlag(this.id, false);

                    this.UpdateGrid();
                }
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDeleteMode()
        {
            if (this.dgvVendorList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Vendor, this.id))
                {
                    this.drResult = Classes.Common.ConfirmMessageYesNo
                        (Properties.Resources.DeleteMessage);
                    if (drResult == DialogResult.Yes)
                    {
                        BL.Vendor.VendorDelete(this.id);

                        this.DeleteFromGrid(this.selectedIndex);
                    }

                    // Reset transaction flag
                    BL.Vendor.VendorUpdateLockedFlag(this.id, false);
                }
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDefaultMode()
        {
            if (this.dgvVendorList.Rows.Count > 0)
            {
                this.objVendorForm = new VendorForm(OperationEnum.View, this.Text);
                this.objVendorForm.DisableInViewMode();
                this.objVendorForm.Id = this.id;
                this.objVendorForm.ShowDialog();
            }
        }

        /// <summary>
        /// Functions calls VenodrForm 
        /// for Create, update, delete functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallForm()
        {            
            // Get id of selected record and set Id property of EquipmenHeadsForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;
            if (this.dgvVendorList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(this.dgvVendorList.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvVendorList.SelectedRows[0].Index);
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
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void AddIntoGrid()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary> 
        private void UpdateGrid()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="index"></param>
        private void DeleteFromGrid(int index)
        {
            this.dgvVendorList.Rows.RemoveAt(index);
            this.SetGrid();
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.FillGrid();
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
                BL.Vendor.VendorUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void VendorListForm_Load(object sender, EventArgs e)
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

        private void VendorListForm_KeyDown(object sender, KeyEventArgs e)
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
                // Reset transaction flag
                BL.Vendor.VendorUpdateLockedFlag(this.id, false);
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
                // Reset transaction flag
                BL.Vendor.VendorUpdateLockedFlag(this.id, false);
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

        private void dgvVendorList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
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