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
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomersForm.cs - File name : This class file is the code behind file for 
    /// CustomersForm, which is used to display Customer list.
    /// This form will also allow user Create, Edit, Delete, View Customers.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/09/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerListForm : BaseForm
    {
        #region Private variables

        private CustomerCreateEditForm objCustomersCreateEditDeleteForm;
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;        
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag;
        private int id;
        private string menuName;

        private Byte CustomerStatus = 0;
        #endregion Private variables

        #region Constructors

        public CustomerListForm()
        {
            InitializeComponent();
        }

        public CustomerListForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors        

        #region Functions

        /// <summary>
        /// Functions calls CustomersCreateEditDeleteForm 
        /// for Create, update, view functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of CustomersCreateEditDeleteForm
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
                    objCustomersCreateEditDeleteForm =
                        new CustomerCreateEditForm(operation);
                    objCustomersCreateEditDeleteForm.DisableInViewMode();
                    objCustomersCreateEditDeleteForm.ShowDialog();
                    drResult = objCustomersCreateEditDeleteForm.DrResult;
                    id = objCustomersCreateEditDeleteForm.Id;
                                        
                    if (id != 0)
                    {
                        AddIntoGrid();
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvCustomersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Customer, this.id))
                        {
                            objCustomersCreateEditDeleteForm =
                                new CustomerCreateEditForm(operation,CustomerStatus);
                            objCustomersCreateEditDeleteForm.Id = id;
                            objCustomersCreateEditDeleteForm.ShowDialog();
                            drResult = objCustomersCreateEditDeleteForm.DrResult;

                            // Reset transaction flag
                            BL.Customer.CustomerUpdateLockedFlag(this.id, false);

                            UpdateGrid(objCustomersCreateEditDeleteForm);
                        }
                    }
                    break;

                case OperationEnum.Delete:
                    //1. Customer master
                    if (dgvCustomersList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Customer, this.id))
                        {

                            drResult = Classes.Common.ConfirmMessageYesNo
                                ("If you confirm, this account will be permanently deleted !!!  Are you sure?");
                            if (drResult == System.Windows.Forms.DialogResult.Yes)
                            {
                                objCustomersCreateEditDeleteForm =
                                    new CustomerCreateEditForm();
                                objCustomersCreateEditDeleteForm.Id = id;
                                objCustomersCreateEditDeleteForm.CustomerDelete();

                                ConnectionString objCon = new ConnectionString();

                                //Commented by Umesh on 13/12/2022 
                                //objCon.objTenderCareSystemContainer.CustomerPickupDeliveryDelete(id);
                                //objCon.objTenderCareSystemContainer.CustomerInvoiceInformationDelete(id);
                                //objCon.objTenderCareSystemContainer.LinenItemsExpectedDelete(id);
                                //objCon.objTenderCareSystemContainer.CustomerRefDocsDelete(id);
                               
                                // Delete row from datagridview
                                DeleteFromGrid();

                                // Refresh label for DataGridView showing number of records in DataGridView            
                                lblRowsOutOf.Text = "Displaying " + (dgvCustomersList.Rows.Count) + " rows out of " + (dgvCustomersList.Rows.Count);
                            }

                            // Reset transaction flag
                            BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        }
                    }
                    break;

                default:
                    if (dgvCustomersList.Rows.Count > 0)
                    {
                        objCustomersCreateEditDeleteForm =
                            new CustomerCreateEditForm(operation);
                        objCustomersCreateEditDeleteForm.DisableInViewMode();
                        objCustomersCreateEditDeleteForm.Id = id;
                        objCustomersCreateEditDeleteForm.ShowDialog();                        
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
        private void UpdateGrid(CustomerCreateEditForm objCustomerEdit)
        {
            if (objCustomerEdit.Customer != null)
            {
                DataGridViewRow dgvRow = dgvCustomersList.Rows[selectedIndex];
                dgvRow.Cells["DeliverToName"].Value = objCustomerEdit.Customer.DeliverToName;
                dgvRow.Cells["AddressLine1"].Value = objCustomerEdit.Customer.AddressLine1;
                dgvRow.Cells["AddressLine2"].Value = objCustomerEdit.Customer.AddressLine2;
                dgvRow.Cells["Abbreviation"].Value = objCustomerEdit.Customer.Abbreviation;
                dgvRow.Cells["City"].Value = objCustomerEdit.Customer.City;
                dgvRow.Cells["State"].Value = objCustomerEdit.Customer.State;
                dgvRow.Cells["ZipCode"].Value = objCustomerEdit.Customer.ZipCode;
                dgvRow.Cells["BillToName"].Value = objCustomerEdit.Customer.BillToName;
                dgvRow.Cells["AddLine1"].Value = objCustomerEdit.Customer.AddLine1;
                dgvRow.Cells["AddLine2"].Value = objCustomerEdit.Customer.AddLine2;
                dgvRow.Cells["City1"].Value = objCustomerEdit.Customer.City1;
                dgvRow.Cells["State1"].Value = objCustomerEdit.Customer.State1;
                dgvRow.Cells["ZipCode1"].Value = objCustomerEdit.Customer.ZipCode1;
                dgvRow.Cells["AttentionTo"].Value = objCustomerEdit.Customer.AttentionTo;
                dgvRow.Cells["Notes"].Value = objCustomerEdit.Customer.Notes;
                
                if (VC.ToString(objCustomerEdit.Customer.Status) != null)
                {
                    switch (Convert.ToInt32(objCustomerEdit.Customer.Status))
                    {
                        case 1:
                            dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                            break;

                        case 2:
                            dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Inactive);
                            break;

                        default:
                            break;
                    }
                }
                dgvRow.Cells["NoOfPickupDeliveries"].Value = objCustomerEdit.Customer.NoOfPickupDeliveries;

                int emailCount = 0;

                List<Entities.CustomerEmail> objCustomerEmail = new List<CustomerEmail>();
                objCustomerEmail = BL.Customer.CustomerEmailSelect(
                    Convert.ToInt32(dgvRow.Cells["ID"].Value), 1);
                emailCount = emailCount + objCustomerEmail.Count;

                objCustomerEmail = BL.Customer.CustomerEmailSelect(
                    Convert.ToInt32(dgvRow.Cells["ID"].Value), 2);
                emailCount = emailCount + objCustomerEmail.Count;

                objCustomerEmail = BL.Customer.CustomerEmailSelect(
                    Convert.ToInt32(dgvRow.Cells["ID"].Value), 3);
                emailCount = emailCount + objCustomerEmail.Count;

                dgvRow.Cells["EmailCount"].Value = emailCount;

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
            List<Customer> objCustomer = new List<Customer>();
            objCustomer = BL.Customer.CustomerListSelect(CustomerStatus);

            // Get Datatable
            DataTable dtCustomer = Classes.Common.ListToDataTable(objCustomer);

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtCustomer.Rows.Count;

            DataView dvFilter = dtCustomer.DefaultView;
            
            // Create filter string
            string filter = "DeliverToName LIKE '%" + txtDeliverToNameLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND BillToName LIKE '%" + txtBillToNameLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND AttentionTo LIKE '%" + txtContactPersonLookup.Text.Trim().Replace("'", "''") + "%'" +
                " AND City LIKE '%" + txtCity.Text.Trim().Replace("'", "''") + "%'"
                +" AND Abbreviation LIKE '%" + txtCodeLookUp.Text.Trim().Replace("'", "''") + "%'";          

            if (cmbStatus.SelectedIndex != 0)
            {
                filter = filter + " AND Status = " + cmbStatus.SelectedIndex;
            }

            dvFilter.RowFilter = filter;
            dtCustomer = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView            
            int filteredRowCount = dtCustomer.Rows.Count;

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
            int count = dtCustomer.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                dgvCustomersList.Rows.Add();
            }

            int j = 0;
            selectedIndex = 0;
            // Add Data into DataGridView

            //Added by Umesh on 09/01/2023 for adding the extra fields into the customer list

            //DataTable dtCustomerExtraFields = new DataTable();
            //dtCustomerExtraFields = GetCustomerExtraFieldsWithoutEntity();
            //dtCustomer.Columns.Add("ModifiedOn");


            //foreach (DataRow row in dtCustomer.Rows)
            //{


            //}

            foreach (DataRow row in dtCustomer.Rows)
            {
                if (VC.ToString(row["ID"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if (Convert.ToInt32(row["ID"]) == id)
                    {
                        selectedIndex = Convert.ToInt32(dgvCustomersList.Rows[j].Index);
                    }
                }

                if (VC.ToString(row["DeliverToName"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["DeliverToName"].Value = row["DeliverToName"];
                }

                if (VC.ToString(row["AddressLine1"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["AddressLine1"].Value = row["AddressLine1"];
                }

                if (VC.ToString(row["AddressLine2"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["AddressLine2"].Value = row["AddressLine2"];
                }
                if (VC.ToString(row["Abbreviation"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Abbreviation"].Value = row["Abbreviation"];
                }
                if (VC.ToString(row["City"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["City"].Value = row["City"];
                }

                if (VC.ToString(row["State"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["State"].Value = row["State"];
                }               

                if (VC.ToString(row["ZipCode"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["ZipCode"].Value = row["ZipCode"];
                }

                if (VC.ToString(row["BillToName"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["BillToName"].Value = row["BillToName"];
                }

                if (VC.ToString(row["AddLine1"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["AddLine1"].Value = row["AddLine1"];
                }

                if (VC.ToString(row["AddLine2"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["AddLine2"].Value = row["AddLine2"];
                }

                if (VC.ToString(row["City1"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["City1"].Value = row["City1"];
                }

                if (VC.ToString(row["State1"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["State1"].Value = row["State1"];
                }                

                if (VC.ToString(row["ZipCode1"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["ZipCode1"].Value = row["ZipCode1"];
                }

                if (VC.ToString(row["AttentionTo"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["AttentionTo"].Value = row["AttentionTo"];
                }

                if (VC.ToString(row["Notes"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["Notes"].Value = row["Notes"];
                }

                if (VC.ToString(row["Status"]) != null)
                {
                    switch (Convert.ToInt32(row["Status"]))
                    {
                        case 1:
                            dgvCustomersList.Rows[j].Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                            break;

                        case 2:
                            dgvCustomersList.Rows[j].Cells["Status"].Value = VC.ToString(StatusEnum.Inactive);
                            break;

                        default:
                            break;
                    }
                }

                if (VC.ToString(row["NoOfPickupDeliveries"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["NoOfPickupDeliveries"].Value = row["NoOfPickupDeliveries"];
                }

                if (VC.ToString(row["DateCreated"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["DateCreated"].Value = Convert.ToDateTime(row["DateCreated"]).ToShortDateString();
                }

                if (VC.ToString(row["IsDeleted"]) != null)
                {
                    dgvCustomersList.Rows[j].Cells["IsDeleted"].Value = row["IsDeleted"];
                }

                //string ModifiedDateTime = GetCustomerExtraFieldsWithoutEntity(VC.ToString(row["ID"]));

                //if (ModifiedDateTime != null)
                //{
                //    dgvCustomersList.Rows[j].Cells["ModifiedDateTime"].Value = Convert.ToDateTime(ModifiedDateTime);
                //}


                int emailCount = 0;

                List<Entities.CustomerEmail> objCustomerEmail = new List<CustomerEmail>();
                objCustomerEmail = BL.Customer.CustomerEmailSelect(VC.ToInt32(row["ID"])
                    , Convert.ToInt32(1));
                emailCount = emailCount + objCustomerEmail.Count;

                objCustomerEmail = BL.Customer.CustomerEmailSelect(VC.ToInt32(row["ID"])
                   , Convert.ToInt32(2));
                emailCount = emailCount + objCustomerEmail.Count;

                objCustomerEmail = BL.Customer.CustomerEmailSelect(VC.ToInt32(row["ID"])
                   , Convert.ToInt32(3));
                emailCount = emailCount + objCustomerEmail.Count;

                if (!string.IsNullOrEmpty(VC.ToString(emailCount)))
                {
                    dgvCustomersList.Rows[j].Cells["EmailCount"].Value = emailCount;
                }

                j++;
            }

            SetGrid();            
        }        

        /// <summary>
        ///  Function does the settings for DataGridView
        ///  Modified By    : Suvarna S.    Date : 01-Aug-2011
        ///  Mod Reason     : To hide Address Line 2, State, Zip Code, Bill to Name, and Attention To columns from the list
        /// </summary>
        private void SetGrid()
        {
            dgvCustomersList.Columns["ID"].Visible = false;
            dgvCustomersList.Columns["AddLine1"].Visible = false;
            dgvCustomersList.Columns["AddLine2"].Visible = false;
            dgvCustomersList.Columns["City1"].Visible = false;
            dgvCustomersList.Columns["State1"].Visible = false;
            dgvCustomersList.Columns["ZipCode1"].Visible = false;
            dgvCustomersList.Columns["Notes"].Visible = false;
            dgvCustomersList.Columns["NoOfPickupDeliveries"].Visible = false;
            dgvCustomersList.Columns["IsDeleted"].Visible = false;
            dgvCustomersList.Columns["Status"].Visible = false;

            dgvCustomersList.Columns["AddressLine2"].Visible = false;
            dgvCustomersList.Columns["State"].Visible = false;
            dgvCustomersList.Columns["ZipCode"].Visible = false;
            
            dgvCustomersList.Columns["AttentionTo"].Visible = false;

            //Enabled by Umesh on 09/01/2023 to show customer name
            //dgvCustomersList.Columns["BillToName"].Visible = true;



            dgvCustomersList.Columns["DeliverToName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["AddressLine1"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["Abbreviation"].DefaultCellStyle.Alignment =
                      DataGridViewContentAlignment.MiddleLeft;     
            dgvCustomersList.Columns["City"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCustomersList.Columns["DateCreated"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCustomersList.Columns["EmailCount"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleCenter;

            dgvCustomersList.Columns["DateCreated"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCustomersList.Columns["EmailCount"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            //dgvCustomersList.Columns["ModifiedDateTime"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleCenter;
            //dgvCustomersList.Columns["BillToName"].HeaderCell.Style.Alignment = 
            //    DataGridViewContentAlignment.MiddleCenter;



            dgvCustomersList.Columns["DeliverToName"].Width = ((dgvCustomersList.Width * 25) / 100);
            dgvCustomersList.Columns["AddressLine1"].Width = ((dgvCustomersList.Width * 25) / 100);
            dgvCustomersList.Columns["Abbreviation"].Width = ((dgvCustomersList.Width * 8) / 100);
            dgvCustomersList.Columns["City"].Width = ((dgvCustomersList.Width * 18) / 100);
            //dgvCustomersList.Columns["Status"].Width = ((dgvCustomersList.Width * 12) / 100);
            dgvCustomersList.Columns["DateCreated"].Width = ((dgvCustomersList.Width * 13) / 100);
            dgvCustomersList.Columns["EmailCount"].Width = ((dgvCustomersList.Width * 12) / 100);
            //dgvCustomersList.Columns["ModifiedDateTime"].Width = ((dgvCustomersList.Width * 12) / 100);
            //dgvCustomersList.Columns["BillToName"].Width = ((dgvCustomersList.Width * 14) / 100);

            if (dgvCustomersList.Rows.Count > 0)
            {
                switch (operation)
                {
                    case OperationEnum.Create:
                        dgvCustomersList.Rows[selectedIndex].Selected = true;
                        dgvCustomersList.Rows[selectedIndex].Cells["DeliverToName"].Selected = true;                        
                        break;

                    case OperationEnum.Delete:
                        if ((selectedIndex != 0) &&
                            ((drResult == DialogResult.Cancel || drResult == DialogResult.No)))
                        {
                            dgvCustomersList.Rows[selectedIndex].Selected = true;
                            dgvCustomersList.Rows[selectedIndex].Cells["DeliverToName"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && ((drResult == DialogResult.Cancel ||
                            drResult == DialogResult.No)))
                        {
                            dgvCustomersList.Rows[selectedIndex].Selected = true;
                            dgvCustomersList.Rows[selectedIndex].Cells["DeliverToName"].Selected = true;
                        }
                        else if ((selectedIndex != 0) && (drResult == DialogResult.Yes))
                        {
                            dgvCustomersList.Rows[selectedIndex - 1].Selected = true;
                            dgvCustomersList.Rows[selectedIndex - 1].Cells["DeliverToName"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && (drResult == DialogResult.Yes))
                        {
                            dgvCustomersList.Rows[selectedIndex].Selected = true;
                            dgvCustomersList.Rows[selectedIndex].Cells["DeliverToName"].Selected = true;
                        }
                        break;

                    default:
                        dgvCustomersList.Rows[selectedIndex].Selected = true;
                        dgvCustomersList.Rows[selectedIndex].Cells["DeliverToName"].Selected = true;
                        break;
                }
            }            
        }

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtDeliverToNameLookup.Text = string.Empty;
            txtBillToNameLookup.Text = string.Empty;
            txtContactPersonLookup.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtCodeLookUp.Text = string.Empty;
            cmbStatus.SelectedIndex = 0;
            FillGrid();
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(TenderCareInformationSystemForm.UserID, 2);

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

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill DataGridView
        /// Modified By: Ravi K
        /// Date: 13th Feb 2013
        /// Remarks: Added if condition to validate the data on the basis of
        ///          Customer Status adn Display the List of selected Status 
        ///          Customers.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>        
        private void OnFormLoad()

        {
            if (Text.Length > 10)
            {
            }
            else
            {
                this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
            }

            this.SetUserPermissions();

            operation = OperationEnum.View;
            //Added by Ravi K on 13th Feb 2013 for Hiding and Showing the Customers on the 
            //basis of their Status.
            if (this.cmbStatus.SelectedIndex == -1)
            {
                this.cmbStatus.SelectedIndex = 1;
                CustomerStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }
            else
            {
                CustomerStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }
            
            //Commented By Ravi on 27th Mar 2013
            //if (cboStatus.Items.Count > 0)
            //{
            //    cboStatus.SelectedIndex = 0;
            //}
            
            //Added by Ravi K on 13th Feb 2013 to check if the customer grid is empty
            if (dgvCustomersList.Rows.Count == 0)
            {
                dgvCustomersList.Columns.Add("ID", "ID");
                dgvCustomersList.Columns.Add("DeliverToName", "Deliver To Name");
                dgvCustomersList.Columns.Add("AddressLine1", "Address Line1");
                dgvCustomersList.Columns.Add("AddressLine2", "Address Line2");
                dgvCustomersList.Columns.Add("Abbreviation", "Code");
                dgvCustomersList.Columns.Add("City", "City");
                dgvCustomersList.Columns.Add("State", "State");
                dgvCustomersList.Columns.Add("ZipCode", "Zip Code");
                dgvCustomersList.Columns.Add("BillToName", "Bill To Name");
                dgvCustomersList.Columns.Add("AddLine1", "Address Line1");
                dgvCustomersList.Columns.Add("AddLine2", "Address Line2");
                dgvCustomersList.Columns.Add("City1", "City");
                dgvCustomersList.Columns.Add("State1", "State");
                dgvCustomersList.Columns.Add("ZipCode1", "ZipCode");
                dgvCustomersList.Columns.Add("AttentionTo", "Attention To");
                dgvCustomersList.Columns.Add("Notes", "Notes");
                dgvCustomersList.Columns.Add("Status", "Status");
                dgvCustomersList.Columns.Add("NoOfPickupDeliveries", "No. Of Pickup Deliveries");
                dgvCustomersList.Columns.Add("DateCreated", "Created");
                dgvCustomersList.Columns.Add("IsDeleted", "Is Deleted");
                //Added by Umesh on 09/01/2023 for showing the last modified datetime of customer
                //dgvCustomersList.Columns.Add("ModifiedDateTime", "Modified On");

                this.dgvCustomersList.Columns.Add("EmailCount", "Email ID Count");
            }
            FillGrid();
            dgvCustomersList.Focus();
        }

        /// <summary>
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 28-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                BL.Customer.CustomerUnlockAllTransactions();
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

        /// <summary>
        /// Modified by: Ravi K     Date:25th Oct 2013
        /// REmarks: it was identified that the customer grid 
        ///does not get refreshed unless until closed and 
        ///reopened to view the latest changes in the Customer
        ///status.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Edit;
                CallForm(operation);
                //Written by Ravi K on 25th Oct 2013
                //as it was identified that the customer grid 
                //does not get refreshed unless until closed and 
                //reopened to view the latest changes in the Customer
                //status.
                OnFormLoad();
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date:25th Oct 2013
        /// REmarks: it was identified that the customer grid 
        ///does not get refreshed unless until closed and 
        ///reopened to view the latest changes in the Customer
        ///status. Added Function Call OnFormLoad().
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Delete;
                CallForm(operation);
                OnFormLoad();
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }        
                
        private void ManageCustomersForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();
               dgvCustomersList.Focus();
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
       
        private void txtDeliverToNameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtDeliverToNameLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtDeliverToNameLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBillToNameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtBillToNameLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtBillToNameLookup.Focus();
                }
                FillGrid();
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
        private void CustomerListForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtDeliverToNameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtDeliverToNameLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtBillToNameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtBillToNameLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtContactPersonLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtContactPersonLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCity))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCity)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCodeLookUp))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCodeLookUp)).IsDropDownPopulated == false)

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
               
        private void txtContactPersonLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtContactPersonLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtContactPersonLookup.Focus();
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
                
        private void txtCity_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtCity.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCity.Focus();
                }
                FillGrid();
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

        private void txtDeliverToNameLookup_KeyPress(object sender, KeyPressEventArgs e)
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

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            CustomerStatus  = Convert.ToByte(this.cmbStatus.SelectedIndex);
            switch (CustomerStatus)
            {
                case 0:
                    CustomerStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                    OnFormLoad();
                    dgvCustomersList.Focus();
                    break;

                case 1:
                    CustomerStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                    OnFormLoad();
                    //dgvCustomersList.Focus();
                    break;

                case 2:
                    CustomerStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                    OnFormLoad();
                    dgvCustomersList.Focus();
                    break;

                default:
                    break;
            }
            dgvCustomersList.Focus();
        }

        private void txtCodeLookUp_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCustomersList.Focus();
                    txtCodeLookUp.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCodeLookUp.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }



        private string GetCustomerExtraFieldsWithoutEntity(string ID)
        {

            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCustomerExtraFields", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.VarChar).Value = ID;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt.Rows[0]["ModifiedOn"].ToString();
            }
        }
    }
}