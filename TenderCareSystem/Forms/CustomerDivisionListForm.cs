using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomerDivisionListForm.cs - File name : This class file is the code behind file 
    /// for CustomerDivisionListForm, 
    /// which is used to list Customer Division
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 11-Feb-2011
    /// Modified By     :
    /// Modified Date   :
    /// Modified Reason :
    /// </history>
    
    public partial class CustomerDivisionListForm : BaseForm
    {
        #region Variables

        private OperationEnum operation;
        private int id;
        private int selectedIndex;
        private DialogResult drResult;
        private CustomerDivisionForm objCustomerDivisionForm;
        private bool handleFlag = false;
        private string menuName;

        #endregion Variables

        #region Constructors

        public CustomerDivisionListForm()
        {
            InitializeComponent();
        }

        public CustomerDivisionListForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }
        
        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls UserCreateEditDeleteForm 
        /// for Create, update, view and delete functionality as per the operation provided
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="operation">Mode of the form to be opened</param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of UserCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (this.dgvCustomerDivision.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(this.dgvCustomerDivision.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(this.dgvCustomerDivision.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    this.objCustomerDivisionForm = new CustomerDivisionForm(this.operation);
                    this.objCustomerDivisionForm.ShowDialog();
                    this.drResult = this.objCustomerDivisionForm.DrResult;
                    this.id = this.objCustomerDivisionForm.Id;

                    if (this.id != 0)
                    {
                        this.AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (this.dgvCustomerDivision.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.CustomerDivision, this.id))
                        {
                            this.objCustomerDivisionForm = new CustomerDivisionForm(this.operation);
                            this.objCustomerDivisionForm.Id = id;
                            this.objCustomerDivisionForm.ShowDialog();
                            this.drResult = this.objCustomerDivisionForm.DrResult;

                            // Reset transaction flag
                            BL.CustomerDivision.CustomerDivisionUpdateLockedFlag(this.id, false);

                            this.UpdateGrid(this.objCustomerDivisionForm, id);
                        }
                    }
                    break;

                case OperationEnum.View:
                    if (this.dgvCustomerDivision.Rows.Count > 0)
                    {
                        this.objCustomerDivisionForm = new CustomerDivisionForm(this.operation);
                        this.objCustomerDivisionForm.DisableInViewMode();
                        this.objCustomerDivisionForm.Id = this.id;
                        this.objCustomerDivisionForm.ShowDialog();
                    }
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>        
        private void AddIntoGrid()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="objCustomerDivision">Object received from create edit form</param>
        /// <param name="idCol">Id of record to be updated</param>
        private void UpdateGrid(CustomerDivisionForm objCustomerDivision, int idCol)
        {
            if (objCustomerDivision.CustomerDivision != null)
            {
                DataGridViewRow dgvRow = this.dgvCustomerDivision.Rows[this.selectedIndex];

                dgvRow.Cells["ID"].Value = idCol;
                dgvRow.Cells["Division"].Value = objCustomerDivision.CustomerDivision.Division;

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            List<Entities.CustomerDivision> objCustomerDivision = new List<Entities.CustomerDivision>();
            objCustomerDivision = BL.CustomerDivision.CustomerDivisionSelect();

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);

                if ((dtCustDiv != null) && (dtCustDiv.Rows.Count > 0))
                {
                    this.dgvCustomerDivision.Rows.Clear();

                    int count = dtCustDiv.Rows.Count;
                    for (int i = 0; i < count; i++)
                    {
                        this.dgvCustomerDivision.Rows.Add();
                    }

                    int j = 0;

                    foreach (DataRow row in dtCustDiv.Rows)
                    {
                        if (VC.ToString(row["ID"]) != null)
                        {
                            this.dgvCustomerDivision.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                            if (Convert.ToInt32(row["ID"]) == id)
                            {
                                this.selectedIndex = 
                                    Convert.ToInt32(this.dgvCustomerDivision.Rows[j].Index);
                            }
                        }
                        if (VC.ToString(row["Division"]) != null)
                        {
                            this.dgvCustomerDivision.Rows[j].Cells["Division"].Value = 
                                VC.ToString(row["Division"]);
                        }

                        j++;
                    }
                }

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function does the settings for DataGridView
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.dgvCustomerDivision.Columns["ID"].Visible = false;

            this.dgvCustomerDivision.Columns["Division"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvCustomerDivision.Columns[1].Width = ((this.dgvCustomerDivision.Width * 93) / 100);

            if (this.dgvCustomerDivision.Rows.Count > 0)
            {
                this.dgvCustomerDivision.Rows[selectedIndex].Selected = true;
                this.dgvCustomerDivision.Rows[selectedIndex].Cells["Division"].Selected = true;
            }
        }

        /// <summary>
        /// Form load settings
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            this.operation = OperationEnum.View;

            this.dgvCustomerDivision.Columns.Add("ID", "ID");
            this.dgvCustomerDivision.Columns.Add("Division", "Cost Centers");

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
                BL.CustomerDivision.CustomerDivisionUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void CustomerDivisionListForm_Load(object sender, EventArgs e)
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

        private void CustomerDivisionListForm_KeyDown(object sender, KeyEventArgs e)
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
                BL.CustomerDivision.CustomerDivisionUpdateLockedFlag(this.id, false);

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

        private void dgvCustomerDivision_KeyPress(object sender, KeyPressEventArgs e)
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

        private void dgvCustomerDivision_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvCustomerDivision_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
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