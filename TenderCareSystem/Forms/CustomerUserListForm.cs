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
    /// CustomerUsersForm.cs - File name : This class file is the code behind file for 
    /// CustomerUsersForm, which is used to display Customer Users.
    /// This form will also allow user Create, Edit Customer User
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/04/2011(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerUserListForm : BaseForm
    {
        #region Private variables

        private CustomerUsersCreateEditDeleteForm objCustomerUsersCreateEditDeleteForm;
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag;
        private int id;
        private bool filterFlag = false;
        private string menuName = string.Empty;

        //private Byte CustomerStatus;
        #endregion Private variables

        #region Constructors

        public CustomerUserListForm()
        {
            InitializeComponent();
        }

        public CustomerUserListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls LaundryItemsCreateEditDeleteForm 
        /// for Create, update, view functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of LaundryItemsCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (dgvCustomersList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvCustomersList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvCustomersList.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    objCustomerUsersCreateEditDeleteForm =
                        new CustomerUsersCreateEditDeleteForm(operation, menuName);
                    objCustomerUsersCreateEditDeleteForm.ShowDialog();
                    drResult = objCustomerUsersCreateEditDeleteForm.DrResult;
                    id = objCustomerUsersCreateEditDeleteForm.Id;
                                       
                    if (id != 0)
                    {
                        AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvCustomersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.CustomerUser, this.id))
                        {
                            objCustomerUsersCreateEditDeleteForm =
                                new CustomerUsersCreateEditDeleteForm(operation, menuName);
                            objCustomerUsersCreateEditDeleteForm.Id = id;
                            objCustomerUsersCreateEditDeleteForm.ShowDialog();
                            drResult = objCustomerUsersCreateEditDeleteForm.DrResult;

                            UpdateGrid(objCustomerUsersCreateEditDeleteForm, id);

                            // Reset transaction flag
                            BL.CustomerUser.CustomerUserUpdateLockedFlag(this.id, false);
                        }
                    }
                    break;
                    
                default:
                    if (dgvCustomersList.Rows.Count > 0)
                    {
                        objCustomerUsersCreateEditDeleteForm =
                            new CustomerUsersCreateEditDeleteForm(operation, menuName);
                        objCustomerUsersCreateEditDeleteForm.DisableInViewMode();
                        objCustomerUsersCreateEditDeleteForm.Id = id;
                        objCustomerUsersCreateEditDeleteForm.ShowDialog();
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
            ClearFilters();            
        }        

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid(CustomerUsersCreateEditDeleteForm objCustomerUsersCreateEditDelete, int idCol)
        {
            if (objCustomerUsersCreateEditDelete.CustomerUser != null)
            {
                DataGridViewRow dgvRow = dgvCustomersList.Rows[selectedIndex];

                dgvRow.Cells["FirstName"].Value = objCustomerUsersCreateEditDelete.CustomerUser.FirstName;
                dgvRow.Cells["MiddleName"].Value = objCustomerUsersCreateEditDelete.CustomerUser.MiddleName;
                dgvRow.Cells["LastName"].Value = objCustomerUsersCreateEditDelete.CustomerUser.LastName;
                dgvRow.Cells["LoginID"].Value = objCustomerUsersCreateEditDelete.CustomerUser.LoginID;
                dgvRow.Cells["Password"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Password;
                dgvRow.Cells["Phone"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Phone;
                dgvRow.Cells["Cell"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Cell;
                dgvRow.Cells["Fax"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Fax;
                dgvRow.Cells["Email"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Email;
               
                if (objCustomerUsersCreateEditDelete.CustomerUser.Status != 0)
                {
                    switch (Convert.ToInt32(objCustomerUsersCreateEditDelete.CustomerUser.Status))
                    {
                        case 1:
                            dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                            break;

                        case 2:
                            dgvRow.Cells["Status"].Value = Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                            break;

                        default:
                            break;
                    }
                }                

                dgvRow.Cells["CustomerID"].Value = objCustomerUsersCreateEditDelete.CustomerUser.CustomerID;
                dgvRow.Cells["CustomerName"].Value = 
                    BL.Customer.GetCustomerName(Convert.ToInt32(objCustomerUsersCreateEditDelete.CustomerUser.CustomerID));
                dgvRow.Cells["Notes"].Value = objCustomerUsersCreateEditDelete.CustomerUser.Notes;
               
                if (objCustomerUsersCreateEditDelete.CustomerUser.Designation != 0)
                {
                    switch (Convert.ToInt32(objCustomerUsersCreateEditDelete.CustomerUser.Designation))
                    {
                        case 1:
                            dgvRow.Cells["Designation"].Value =  Classes.Common.SplitString(VC.ToString(DesignationEnum.AssistantManager));
                            break;

                        case 2:
                            dgvRow.Cells["Designation"].Value = VC.ToString(DesignationEnum.Manager);
                            break;

                        case 3:
                            dgvRow.Cells["Designation"].Value = VC.ToString(DesignationEnum.Operator);
                            break;

                        default:
                            break;
                    }
                }
                
                SetGrid();
            }
        }        

        /// <summary>
        /// Function deletes row from DataGridView
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void DeleteFromGrid()
        {
            dgvCustomersList.Rows.RemoveAt(selectedIndex);
            SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// </summary>
        private void FillGrid()
        {
            // Get Customer data
            List<CustomerUser> objCustomerUser = new List<CustomerUser>();
            objCustomerUser = BL.CustomerUser.CustomerUserSelect();

            // Get Datatable and add one new column to it ie CustomerName
            DataTable dtCustomerUser = Classes.Common.ListToDataTable(objCustomerUser);
            dtCustomerUser.Columns.Add("CustomerName");

            foreach (DataRow dtRow in dtCustomerUser.Rows)
            {
                dtRow["CustomerName"] = BL.Customer.GetCustomerName(Convert.ToInt32(VC.ToString(dtRow["CustomerID"])));
            }

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtCustomerUser.Rows.Count;

            DataView dvFilter = dtCustomerUser.DefaultView;

            // Create filter string
            string filter = "FirstName LIKE '%" + txtNameLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND CustomerName LIKE '%" + txtCustomerLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND LoginID LIKE '%" + txtEmailLookup.Text.Trim().Replace("'", "''") + "%'";// +                

            if (cboStatus.SelectedIndex != 0)
            {
                filter = filter + " AND Status = " + (cboStatus.SelectedValue);
            }

            if (cboDesignation.SelectedIndex != 0)
            {
                filter = filter + " AND Designation = " + (cboDesignation.SelectedValue);
            }

            dvFilter.RowFilter = filter;
            dtCustomerUser = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView            
            int filteredRowCount = dtCustomerUser.Rows.Count;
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

            dgvCustomersList.Rows.Clear();
            int count = dtCustomerUser.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                dgvCustomersList.Rows.Add();
            }

            int j = 0;
            selectedIndex = 0;

            // Add Data into DataGridView
            foreach (DataRow row in dtCustomerUser.Rows)
            {
                if (VC.ToString(row["ID"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if (!filterFlag)
                    {
                        if (Convert.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = Convert.ToInt32(dgvCustomersList.Rows[j].Index);
                        }
                    }
                }

                if (VC.ToString(row["FirstName"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["FirstName"].Value = row["FirstName"];
                }

                if (VC.ToString(row["MiddleName"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["MiddleName"].Value = row["MiddleName"];
                }

                if (VC.ToString(row["LastName"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["LastName"].Value = row["LastName"];
                }

                if (VC.ToString(row["LoginID"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["LoginID"].Value = row["LoginID"];
                }

                if (VC.ToString(row["Password"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Password"].Value = row["Password"];
                }

                if (VC.ToString(row["Phone"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Phone"].Value = row["Phone"];
                }

                if (VC.ToString(row["Cell"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Cell"].Value = row["Cell"];
                }

                if (VC.ToString(row["Fax"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Fax"].Value = row["Fax"];
                }

                if (VC.ToString(row["Email"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Email"].Value = row["Email"];
                }                

                if (VC.ToString(row["Status"]) != null)
                {
                    switch (Convert.ToInt32(row["Status"]))
                    {
                        case 1:
                            dgvCustomersList.Rows[j].Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                            break;

                        case 2:
                            dgvCustomersList.Rows[j].Cells["Status"].Value = Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                            break;

                        default:
                            break;
                    }
                }

                List<Customer> objCustomer = new List<Customer>();
                objCustomer = BL.Customer.CustomerSelect();

                Entities.Customer Customer = objCustomer.Find(
                        delegate(Entities.Customer c)
                        {
                            return c.ID == Convert.ToInt32(row["CustomerID"]);
                        }
                        );

                if (Customer != null)
                {
                    dgvCustomersList.Rows[j].Cells["CustomerID"].Value = Customer.BillToName;
                    dgvCustomersList.Rows[j].Cells["CustomerName"].Value = BL.Customer.GetCustomerName(Convert.ToInt32(VC.ToString(row["CustomerID"])));
                }

                if (VC.ToString(row["Notes"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Notes"].Value = row["Notes"];
                }
                                
                if (VC.ToString(row["Designation"]) != null)
                {
                    switch (Convert.ToInt32(row["Designation"]))
                    {
                        case 1:
                            dgvCustomersList.Rows[j].Cells["Designation"].Value = Classes.Common.SplitString(VC.ToString(DesignationEnum.AssistantManager));
                            break;

                        case 2:
                            dgvCustomersList.Rows[j].Cells["Designation"].Value = VC.ToString(DesignationEnum.Manager);
                            break;

                        case 3:
                            dgvCustomersList.Rows[j].Cells["Designation"].Value = VC.ToString(DesignationEnum.Operator);
                            break;

                        default:
                            break;
                    }
                }

                if (VC.ToString(row["CreatedDate"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["CreatedDate"].Value = Convert.ToDateTime(row["CreatedDate"]).ToShortDateString();
                }

                if (VC.ToString(row["LastLogin"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["LastLogin"].Value = row["LastLogin"];
                }

                if (VC.ToString(row["IsDeleted"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["IsDeleted"].Value = row["IsDeleted"];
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
            dgvCustomersList.Columns["Password"].Visible = false;            
            dgvCustomersList.Columns["Cell"].Visible = false;
            dgvCustomersList.Columns["Fax"].Visible = false;
            dgvCustomersList.Columns["Email"].Visible = false;
            dgvCustomersList.Columns["CustomerID"].Visible = false;
            dgvCustomersList.Columns["IsDeleted"].Visible = false;
            dgvCustomersList.Columns["ID"].Visible = false;

            dgvCustomersList.Columns["FirstName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["MiddleName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["LastName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["LoginID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["Phone"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCustomersList.Columns["Status"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["Notes"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["Designation"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["CreatedDate"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCustomersList.Columns["LastLogin"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["CustomerName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvCustomersList.Columns["Phone"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCustomersList.Columns["CreatedDate"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;          

            dgvCustomersList.Columns["FirstName"].Width = ((dgvCustomersList.Width * 10) / 100);
            dgvCustomersList.Columns["MiddleName"].Width = ((dgvCustomersList.Width * 8) / 100);
            dgvCustomersList.Columns["LastName"].Width = ((dgvCustomersList.Width * 10) / 100);
            dgvCustomersList.Columns["LoginID"].Width = ((dgvCustomersList.Width * 8) / 100);
            dgvCustomersList.Columns["Phone"].Width = ((dgvCustomersList.Width * 7) / 100);
            dgvCustomersList.Columns["Status"].Width = ((dgvCustomersList.Width * 7) / 100);
            dgvCustomersList.Columns["Notes"].Width = ((dgvCustomersList.Width * 10) / 100);
            dgvCustomersList.Columns["Designation"].Width = ((dgvCustomersList.Width * 8) / 100);
            dgvCustomersList.Columns["CreatedDate"].Width = ((dgvCustomersList.Width * 8) / 100);
            dgvCustomersList.Columns["LastLogin"].Width = ((dgvCustomersList.Width * 7) / 100);
            dgvCustomersList.Columns["CustomerName"].Width = ((dgvCustomersList.Width * 14) / 100);
            
            if (dgvCustomersList.Rows.Count > 0)
            {
                dgvCustomersList.Rows[selectedIndex].Selected = true;
                dgvCustomersList.Rows[selectedIndex].Cells["FirstName"].Selected = true;                
            }
        }

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtNameLookup.Text = string.Empty;
            txtCustomerLookup.Text = string.Empty;
            txtEmailLookup.Text = string.Empty;
            cboStatus.SelectedIndex = 0;
            cboDesignation.SelectedIndex = 0;
            filterFlag = false;
            FillGrid();
        }       

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill DataGridView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>     
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            this.SetUserPermissions();

            operation = OperationEnum.View;

            BL.Common.FillStatusComobBox(cboStatus, true, SelectAllEnum.All, 0);
            BL.Common.FillDesignationComobBox(cboDesignation, true, SelectAllEnum.All);            

            dgvCustomersList.Columns.Add("ID", "ID");
            dgvCustomersList.Columns.Add("FirstName", "First Name");
            dgvCustomersList.Columns.Add("MiddleName", "Middle Name");
            dgvCustomersList.Columns.Add("LastName", "Last Name");
            dgvCustomersList.Columns.Add("LoginID", "Email / Login");
            dgvCustomersList.Columns.Add("Password", "Password");
            dgvCustomersList.Columns.Add("Phone", "Phone");
            dgvCustomersList.Columns.Add("Cell", "Cell");
            dgvCustomersList.Columns.Add("Fax", "Fax");
            dgvCustomersList.Columns.Add("Email", "Email");
            dgvCustomersList.Columns.Add("Status", "Status");
            dgvCustomersList.Columns.Add("CustomerID", "Customer");
            dgvCustomersList.Columns.Add("Notes", "Notes");
            dgvCustomersList.Columns.Add("Designation", "Designation");
            dgvCustomersList.Columns.Add("CreatedDate", "Created Date");
            dgvCustomersList.Columns.Add("LastLogin", "Last Login");
            dgvCustomersList.Columns.Add("IsDeleted", "Is Deleted");
            dgvCustomersList.Columns.Add("CustomerName", "Customer Name");

            FillGrid();
        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(TenderCareInformationSystemForm.UserID, 4);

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
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                BL.CustomerUser.CustomerUserUnlockAllTransactions();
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
                BL.CustomerUser.CustomerUserUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }        
           
        private void ManageCustomerUsersForm_Load(object sender, EventArgs e)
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
        
        /// <summary>
        /// Form keydown code. 
        /// F4 - Clear filters 
        /// Escape - Decide whether to close the form
        /// Enter - Refresh Grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CustomerUserListForm_KeyDown(object sender, KeyEventArgs e)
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
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtNameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtNameLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCustomerLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtEmailLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtEmailLookup)).IsDropDownPopulated == false)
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
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void txtNameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtNameLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    filterFlag = true;
                    txtNameLookup.Focus();
                }
                FillGrid();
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
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtCustomerLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false; 
                    filterFlag = true;
                    txtCustomerLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void txtEmailLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtEmailLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    filterFlag = true;
                    txtEmailLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
                
        private void cboStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
                
        private void dgvCustomersList_KeyPress(object sender, KeyPressEventArgs e)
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
                
        private void dgvCustomersList_KeyDown(object sender, KeyEventArgs e)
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

        private void txtNameLookup_KeyPress(object sender, KeyPressEventArgs e)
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

        private void dgvCustomersList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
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