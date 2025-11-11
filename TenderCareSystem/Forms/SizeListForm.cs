using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SizeListForm.cs - File name : This class file is the code behind file 
    /// for SizeListForm, 
    /// which is used to display the list of available sizes
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 31-Jan-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class SizeListForm : BaseForm
    {
        #region Private variables

        private SizeForm objSizeForm;
        private int id;
        private int selectedIndex;
        private DialogResult drResult;
        private OperationEnum operation;
        private bool handleFlag = false;
        private string menuName;        

        #endregion Private variables

        #region Constructors

        public SizeListForm()
        {
            InitializeComponent();
        }

        public SizeListForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls UserCreateEditDeleteForm 
        /// for Create, update, view and delete functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="operation">Mode of the form to be opened</param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of UserCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;
            if (this.dgvSize.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(this.dgvSize.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvSize.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    this.objSizeForm = new SizeForm(operation, this.Text);                    
                    this.objSizeForm.ShowDialog();
                    this.drResult = this.objSizeForm.DrResult;
                    this.id = this.objSizeForm.Id;
                                        
                    if (this.id != 0)
                    {                        
                        AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (this.dgvSize.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Size, this.id))
                        {
                            this.objSizeForm = new SizeForm(operation, this.Text);
                            this.objSizeForm.Id = this.id;
                            this.objSizeForm.ShowDialog();
                            this.drResult = this.objSizeForm.DrResult;

                            // Reset transaction flag
                            BL.Size.SizeUpdateLockedFlag(this.id, false);

                            if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            {
                                UpdateGrid(this.objSizeForm, this.id);
                            }
                        }
                    }                    
                    break;    
            
                case OperationEnum.View:
                    if (this.dgvSize.Rows.Count > 0)
                    {
                        this.objSizeForm = new SizeForm(operation, this.Text);
                        this.objSizeForm.DisableInViewMode();
                        this.objSizeForm.Id = this.id;
                        this.objSizeForm.ShowDialog();
                    }
                    break;      
          
                default:
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>       
        private void AddIntoGrid()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objSizeForm">Object received from create edit form</param>
        /// <param name="idCol">Id of record to be updated</param>
        private void UpdateGrid(SizeForm objSizeForm, int idCol)
        {
            if (objSizeForm.Size != null)
            {
                DataGridViewRow dgvRow = this.dgvSize.Rows[this.selectedIndex];

                dgvRow.Cells["ID"].Value = idCol;
                dgvRow.Cells["Size"].Value = objSizeForm.SizeDesc.Size1;

                this.SetGrid();
            }
        }
        
        /// <summary>
        /// Function fills DataGridView.
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            List<Entities.Size> objSize = new List<Entities.Size>();
            objSize = BL.Size.SizeSelect();

            if ((objSize != null) && (objSize.Count > 0))
            {
                DataTable dtSize = Classes.Common.ListToDataTable(objSize);

                if ((dtSize != null) && (dtSize.Rows.Count > 0))
                {
                    this.dgvSize.Rows.Clear();

                    int count = dtSize.Rows.Count;
                    for (int i = 0; i < count; i++)
                    {
                        this.dgvSize.Rows.Add();
                    }

                    int j = 0;

                    foreach (DataRow row in dtSize.Rows)
                    {
                        if (VC.ToString(row["ID"]) != null)
                        {
                            this.dgvSize.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                            if (Convert.ToInt32(row["ID"]) == this.id)
                            {
                                this.selectedIndex = Convert.ToInt32(this.dgvSize.Rows[j].Index);
                            }
                        }
                        if (VC.ToString(row["Size1"]) != null)
                        {
                            this.dgvSize.Rows[j].Cells["Size"].Value = VC.ToString(row["Size1"]);
                        }

                        j++;
                    }

                    this.SetGrid();
                }
            }
        }

        /// <summary>
        /// Function does the settings for DataGridView
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.dgvSize.Columns["ID"].Visible = false;
            
            this.dgvSize.Columns["Size"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvSize.Columns["Size"].Width = ((this.dgvSize.Width * 93) / 100);
            
            if (this.dgvSize.Rows.Count > 0)
            {
                this.dgvSize.Rows[this.selectedIndex].Selected = true;
                this.dgvSize.Rows[this.selectedIndex].Cells["Size"].Selected = true;
            }
        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetUserPermissions()
        {            
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions
                (TenderCareInformationSystemForm.UserID, 3);

            if ((dtUserPermissions != null) && (dtUserPermissions.Rows.Count > 0))
            {
                switch (Convert.ToInt32(dtUserPermissions.Rows[0]["RightID"]))
                {
                    case 1:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = false;
                        this.btnEdit.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 2:
                        this.btnView.Enabled = false;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnClose.Enabled = true;
                        break;

                    case 3:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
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
                    this.btnClose.Enabled = true;
                }
                else
                {
                    this.btnView.Enabled = true;
                    this.btnCreate.Enabled = true;
                    this.btnEdit.Enabled = true;
                    this.btnClose.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Function performs form load settings.
        /// Created By  : Suvarna S.    Date : 31-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            this.operation = OperationEnum.View;
            this.dgvSize.Columns.Add("ID", "ID");
            this.dgvSize.Columns.Add("Size", "Size");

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
                BL.Size.SizeUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void SizeListForm_Load(object sender, EventArgs e)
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
                this.CallForm(this.operation);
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
                this.CallForm(this.operation);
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
                this.CallForm(this.operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Size.SizeUpdateLockedFlag(this.id, false);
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

        private void dgvSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;
                    this.btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvSize_KeyDown(object sender, KeyEventArgs e)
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

        private void SizeListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.Close();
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

        private void dgvSize_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}