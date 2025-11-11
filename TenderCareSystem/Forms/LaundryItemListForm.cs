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
    /// LaundryItem.cs - File name : This class file is the code behind file for 
    /// LaundryItemForm, 
    /// which is used to display Laundry Items.
    /// This form will also allow user Create, Edit, Delete Linen Item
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

    public partial class LaundryItemListForm : BaseForm
    {
        #region Private variables

        private LaundryItemCreateEditForm objLaundryItemsCreateEditDeleteForm;
        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag;
        private int id;
        private string menuName;
        private int customerID;
        private int divisionID;
        private int categoryID;
        byte linenItemStatus = 0;
        #endregion Private variables

        #region Constructors

        public LaundryItemListForm()
        {
            InitializeComponent();
        }

        public LaundryItemListForm(string menu)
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
            if (dgvItemsList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvItemsList.SelectedRows[0].Index);

                if (!string.IsNullOrEmpty(txtCustomerLookup.Text))
                {
                    customerID = Convert.ToInt32(txtCustomerLookup.SelectedValue);
                }
                else
                {
                    customerID = 0; //Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["CustomerID"].Value.ToString());
                }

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
                    objLaundryItemsCreateEditDeleteForm =
                        new LaundryItemCreateEditForm(menuName, operation, customerID, divisionID, categoryID);
                    objLaundryItemsCreateEditDeleteForm.ShowDialog();
                    drResult = objLaundryItemsCreateEditDeleteForm.DrResult;
                    id = objLaundryItemsCreateEditDeleteForm.Id;

                    if (id != 0)
                    {
                        AddIntoGrid(objLaundryItemsCreateEditDeleteForm);

                        this.FillLinenItemsListNotYetContracted();
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.LinenItem, this.id))
                        {
                            objLaundryItemsCreateEditDeleteForm =
                                new LaundryItemCreateEditForm(menuName, operation, customerID, divisionID, categoryID, linenItemStatus);
                            objLaundryItemsCreateEditDeleteForm.Id = id;
                            objLaundryItemsCreateEditDeleteForm.ShowDialog();
                            drResult = objLaundryItemsCreateEditDeleteForm.DrResult;
                            // Reset transaction flag
                            BL.LinenItem.LinenItemUpdateLockedFlag(this.id, false);

                            UpdateGrid(objLaundryItemsCreateEditDeleteForm, id);

                            this.FillLinenItemsListNotYetContracted();
                        }
                    }
                    break;

                case OperationEnum.Delete:
                    this.PerformDelete(this.id);
                    break;

                default:
                    if (dgvItemsList.Rows.Count > 0)
                    {
                        objLaundryItemsCreateEditDeleteForm =
                            new LaundryItemCreateEditForm(menuName, operation, customerID, divisionID, categoryID);
                        objLaundryItemsCreateEditDeleteForm.DisableInViewMode();
                        objLaundryItemsCreateEditDeleteForm.Id = id;
                        objLaundryItemsCreateEditDeleteForm.ShowDialog();
                    }
                    break;
            }
        }

        /// <summary>
        /// Function deletes selected linen item
        /// Created By  : Suvarna S.    Date : 29-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformDelete(int itemID)
        {
            if (dgvItemsList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.LinenItem, itemID))
                {
                    if (!this.CheckReferences(itemID))
                    {
                        drResult = Classes.Common.ConfirmMessageYesNo
                            (Properties.Resources.DeleteMessage);

                        if (drResult == System.Windows.Forms.DialogResult.Yes)
                        {
                            // Update item data tracking table
                            int category = 0;

                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["LinenItemCategoryID"].Value)))
                            {
                                category = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["LinenItemCategoryID"].Value);
                            }

                            int division = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["CustomerDivisionID"].Value)))
                            {
                                division = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                            }

                            int customerID = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["CustomerID"].Value)))
                            {
                                customerID = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["CustomerID"].Value);
                            }

                            int auditorWt = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["WeightAuditorID"].Value)))
                            {
                                auditorWt = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["WeightAuditorID"].Value);
                            }

                            int auditorPr = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["PriceAuditorID"].Value)))
                            {
                                auditorPr = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["PriceAuditorID"].Value);
                            }

                            decimal unitCost = 00;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["UnitCostInDollar"].Value)))
                            {
                                unitCost = Convert.ToDecimal(dgvItemsList.SelectedRows[0].Cells["UnitCostInDollar"].Value);
                            }

                            decimal avgCleanPcWt = 00;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["AvgCleanPcWeight"].Value)))
                            {
                                avgCleanPcWt = Convert.ToDecimal(dgvItemsList.SelectedRows[0].Cells["AvgCleanPcWeight"].Value);
                            }

                            decimal charge = 00;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["Charge"].Value)))
                            {
                                charge = Convert.ToDecimal(dgvItemsList.SelectedRows[0].Cells["Charge"].Value);
                            }

                            int sampleSize = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["SampleSize"].Value)))
                            {
                                sampleSize = Convert.ToInt32(dgvItemsList.SelectedRows[0].Cells["SampleSize"].Value);
                            }

                            int billingMethod = 0;
                            int trackedItem = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["BillingMethod"].Value)))
                            {
                                if (Convert.ToString(dgvItemsList.SelectedRows[0].Cells["BillingMethod"].Value)
                                    == Convert.ToString(Enums.BillingMethodEnum.Count))
                                {
                                    billingMethod = 1;
                                }

                                //Added below if condition by Ravi K on 23rd Apr 2014 to check if the column exists 
                                //or not.
                                if (this.dgvItemsList.Columns.Contains("IsTrackedItem"))
                                {
                                //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                                
                                    if (!string.IsNullOrEmpty(Convert.ToString(this.dgvItemsList.SelectedRows[0]
                                        .Cells["IsTrackedItem"].Value)))
                                    {
                                        trackedItem = Convert.ToInt32(this.dgvItemsList.SelectedRows[0]
                                            .Cells["IsTrackedItem"].Value);
                                    }
                                }
                            }

                            bool percentVarianceTest = false;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["PercentVarianceTest"].Value)))
                            {
                                if (Convert.ToString(dgvItemsList.SelectedRows[0].Cells["PercentVarianceTest"].Value) == "Enabled")
                                {
                                    percentVarianceTest = true;
                                }
                                else
                                {
                                    percentVarianceTest = false;
                                }
                            }

                            byte status = 0;
                            if (!string.IsNullOrEmpty(Convert.ToString(dgvItemsList.SelectedRows[0].Cells["Status"].Value)))
                            {
                                if (Convert.ToString(dgvItemsList.SelectedRows[0].Cells["Status"].Value) == "Active")
                                {
                                    status = 1;
                                }
                                else
                                {
                                    status = 0;
                                }
                            }
                            //Added parameter for identifying an item to be Tracked Item or not by Ravi K on 06th Feb 2014.
                            
                            ConnectionString objConNew = new ConnectionString();
                            ObjectResult<LinenItemUpdateHistoryInsert_Result> objResultNew =
                                objConNew.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(itemID
                                , Convert.ToString(dgvItemsList.SelectedRows[0].Cells["LinenItem"].Value)
                                , Convert.ToString(dgvItemsList.SelectedRows[0].Cells["ItemCode"].Value)
                                , category, division, customerID
                                , "User Deleted"
                                , avgCleanPcWt
                                , auditorWt
                                , sampleSize
                                , billingMethod
                                , auditorPr
                                , charge
                                , unitCost
                                , null, DateTime.Now, TenderCareInformationSystemForm.UserID
                                , status
                                , percentVarianceTest,trackedItem);

                            // Delete item from database
                            objLaundryItemsCreateEditDeleteForm =
                                new LaundryItemCreateEditForm();
                            objLaundryItemsCreateEditDeleteForm.Id = itemID;
                            objLaundryItemsCreateEditDeleteForm.LinenItemDelete();

                            // Delete row from datagridview
                            DeleteFromGrid();

                            this.FillLinenItemsListNotYetContracted();

                            // Refresh label for DataGridView showing number of records in DataGridView            
                            lblRowsOutOf.Text = "Displaying " + (dgvItemsList.Rows.Count) + " rows out of " + (dgvItemsList.Rows.Count);
                        }
                    }
                    else
                    {
                        MessageBox.Show("You can not delete selected linen item. The references are existing");
                    }

                    // Reset transaction flag
                    BL.LinenItem.LinenItemUpdateLockedFlag(itemID, false);
                }
            }
        }

        /// <summary>
        /// Function is created to check linen item references before deleting it
        /// Created By  : Suvarna S.    Date : 29-Nov-2011
        /// Modified By : Ravi K        Date : 31st July 2013
        /// Mod Reason  : Added a validation for the Linen Items not yet
        ///               contracted Datagrid to avoid the error raised while deleting the item from
        ///               contracted items list.
        /// </summary>
        private bool CheckReferences(int id)
        {
            bool checkReferenceFlag = false;

            int customerID = 0;
            if (this.dgvLinenItemsNotYetContracted.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["CustomerID"].Value)))
                {
                    customerID = Convert.ToInt32(dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["CustomerID"].Value);
                }
            }
            List<Entities.LinenItemsExpected> objLinenItemsExpected =
                BL.LinenItemsExpected.LinenItemsExpectedSelectSingle(customerID, id);

            if (objLinenItemsExpected.Count > 0)
            {
                //List<Entities.OutgoingCleanLinenItem> objOutgoingClean =
                //    BL.OutgoingClean.OutgoingCleanLinenItemsSelectLinenItem(id);

                //if (objOutgoingClean.Count > 0)
                {
                    checkReferenceFlag = true;
                }
            }
            else
            {
                //checkReferenceFlag = true;
            }

            return checkReferenceFlag;
        }
        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void AddIntoGrid(LaundryItemCreateEditForm objLaundryItemsCreateEditDeleteForm)
        {
            if (objLaundryItemsCreateEditDeleteForm.LinenItem != null)
            {
                dgvItemsList.Rows.Add();

                DataGridViewRow dgvRow = dgvItemsList.Rows[dgvItemsList.Rows.Count - 1];

                dgvRow.Cells["ID"].Value = objLaundryItemsCreateEditDeleteForm.LinenItem.ID;
                dgvRow.Cells["Created"].Value = objLaundryItemsCreateEditDeleteForm.LinenItem.CreatedDate;
                dgvRow.Cells["Customer"].Value = BL.Customer.GetCustomerName(
                        Convert.ToInt32(objLaundryItemsCreateEditDeleteForm.LinenItem.CustomerID));
                dgvRow.Cells["Division"].Value = BL.CustomerDivision.GetCustomerDivision(
                       Convert.ToInt32(objLaundryItemsCreateEditDeleteForm.LinenItem.CustomerDivisionID));
                dgvRow.Cells["Category"].Value =
                        BL.LinenItemCategory.GetLinenItemCategoryName(
                        Convert.ToInt32(objLaundryItemsCreateEditDeleteForm.LinenItem.LinenItemCategoryID));
                dgvRow.Cells["LinenItem"].Value = objLaundryItemsCreateEditDeleteForm.LinenItem.Name;
                dgvRow.Cells["ItemCode"].Value = objLaundryItemsCreateEditDeleteForm.LinenItem.Abbreviation;

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.Department == 0)
                {
                    dgvRow.Cells["Department"].Value = "Flatwork";
                }
                else if (objLaundryItemsCreateEditDeleteForm.LinenItem.Department == 1)
                {
                    dgvRow.Cells["Department"].Value = "Full-dry";
                }
                else
                {
                    dgvRow.Cells["Department"].Value = "Dry Clean";
                }

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.Status == 1)
                {
                    dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                }
                else if (objLaundryItemsCreateEditDeleteForm.LinenItem.Status == 2)
                {
                    dgvRow.Cells["Status"].Value =
                        Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                }

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.PercentVarianceTest)
                {
                    dgvRow.Cells["PercentVarianceTest"].Value = "Enabled";
                }
                else
                {
                    dgvRow.Cells["PercentVarianceTest"].Value = "Disabled";
                }

                SetGrid();
            }
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid(LaundryItemCreateEditForm objLaundryItemEdit, int idCol)
        {
            if (objLaundryItemEdit.LinenItem != null)
            {
                DataGridViewRow dgvRow = dgvItemsList.Rows[selectedIndex];
                dgvRow.Cells["ID"].Value = this.id;
                dgvRow.Cells["Created"].Value = objLaundryItemEdit.LinenItem.CreatedDate;
                dgvRow.Cells["Customer"].Value = BL.Customer.GetCustomerName(
                        Convert.ToInt32(objLaundryItemEdit.LinenItem.CustomerID));
                dgvRow.Cells["Division"].Value = BL.CustomerDivision.GetCustomerDivision(
                        Convert.ToInt32(objLaundryItemEdit.LinenItem.CustomerDivisionID));
                dgvRow.Cells["Category"].Value =
                        BL.LinenItemCategory.GetLinenItemCategoryName(
                        Convert.ToInt32(objLaundryItemEdit.LinenItem.LinenItemCategoryID));
                dgvRow.Cells["LinenItem"].Value = objLaundryItemEdit.LinenItem.Name;
                dgvRow.Cells["ItemCode"].Value = objLaundryItemEdit.LinenItem.Abbreviation;
                dgvRow.Cells["DateWeightAudited"].Value = objLaundryItemEdit.LinenItem.ModifiedDate;

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.Department == 0)
                {
                    dgvRow.Cells["Department"].Value = "Flatwork";
                }
                else if (objLaundryItemsCreateEditDeleteForm.LinenItem.Department == 1)
                {
                    dgvRow.Cells["Department"].Value = "Full-dry";
                }
                else
                {
                    dgvRow.Cells["Department"].Value = "Dry Clean";
                }

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.Status == 1)
                {
                    dgvRow.Cells["Status"].Value = VC.ToString(StatusEnum.Active);
                }
                else if (objLaundryItemsCreateEditDeleteForm.LinenItem.Status == 2)
                {
                    dgvRow.Cells["Status"].Value =
                        Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                }

                if (objLaundryItemsCreateEditDeleteForm.LinenItem.PercentVarianceTest)
                {
                    dgvRow.Cells["PercentVarianceTest"].Value = "Enabled";
                }
                else
                {
                    dgvRow.Cells["PercentVarianceTest"].Value = "Disabled";
                }

                SetGrid();
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// </summary>        
        private void DeleteFromGrid()
        {
            dgvItemsList.Rows.RemoveAt(selectedIndex);
            SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Modified by: Ravi K.
        /// Date: 13th Feb 2013
        /// Remarks: Added Code line to show the Inactive Item
        ///          in Red Color.
        /// </summary>
        private void FillGrid()
        {
            // Get LinenItem data
            List<vwLinenItem> objLinenItem = new List<vwLinenItem>();
            objLinenItem = BL.LinenItem.vwLinenItemSelect(linenItemStatus);

            // Get Datatable
            DataTable dtLinenItem = Classes.Common.ListToDataTable(objLinenItem);

            // Before filter get TotalRowCount to display on the label
            int totalRowCount = dtLinenItem.Rows.Count;

            DataView dvFilter = dtLinenItem.DefaultView;

            // Create filter string
            //Modified by Ravi K on 14th Aug 2013 as per the discussion on 13th Aug 2013 
            //for the concern raised on display Lagham Events as well when the Customer selected in the 
            //Customer Lookup Text Box is Langham. So, the filter for Customer is modified to Customer in
            //from customer like.
            StringBuilder filter = new StringBuilder();
            filter.Append("Category LIKE '%" + txtCategoryLookup.Text.Trim().Replace("'", "''") + "%'");
            filter.Append(" AND LinenItem LIKE '%" + txtItemNameLookup.Text.Trim().Replace("'", "''") + "%'");
            filter.Append(" AND Division LIKE '%" + txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'");

            if (this.customerID != 0)
            {
                filter.Append(" AND CustomerID in (" + this.customerID + ")");
            }
            //" AND Customer in ('" + txtCustomerLookup.Text.Trim().Replace("'", "''") + "')";
            dvFilter.RowFilter = filter.ToString();
            dtLinenItem = dvFilter.ToTable();

            // Display label for DataGridView showing number of records in DataGridView            
            int filteredRowCount = dtLinenItem.Rows.Count;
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
            int count = dtLinenItem.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                dgvItemsList.Rows.Add();
            }

            int j = 0;
            selectedIndex = 0;
            // Add Data into DataGridView
            foreach (DataRow row in dtLinenItem.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row["ID"])))
                {
                    dgvItemsList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                {
                    dgvItemsList.Rows[j].Cells["Created"].Value =
                            Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                }

                if (VC.ToString(row["Customer"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["Customer"].Value = row["Customer"];
                }

                if (VC.ToString(row["Division"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["Division"].Value = row["Division"];
                }

                if (VC.ToString(row["Category"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["Category"].Value = row["Category"];
                }

                if (VC.ToString(row["LinenItem"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["LinenItem"].Value = row["LinenItem"];
                }

                if (VC.ToString(row["ItemCode"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["ItemCode"].Value = row["ItemCode"];
                }

                if (VC.ToString(row["Department"]) != null)
                {
                    if (VC.ToInt32(row["Department"]) == 0)
                    {
                        dgvItemsList.Rows[j].Cells["Department"].Value = "Flatwork";
                    }
                    else if (VC.ToInt32(row["Department"]) == 1)
                    {
                        dgvItemsList.Rows[j].Cells["Department"].Value = "Full-dry";
                    }
                    else if (VC.ToInt32(row["Department"]) == 2)
                    {
                        dgvItemsList.Rows[j].Cells["Department"].Value = "Dry Clean";
                    }
                }

                if (VC.ToString(row["PercentVarianceTest"]) != null)
                {
                    if (Convert.ToBoolean(row["PercentVarianceTest"]))
                    {
                        dgvItemsList.Rows[j].Cells["PercentVarianceTest"].Value = "Enabled";
                    }
                    else
                    {
                        dgvItemsList.Rows[j].Cells["PercentVarianceTest"].Value = "Disabled";
                    }
                }

                if (VC.ToString(row["AvgCleanPcWeight"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["AvgCleanPcWeight"].Value = row["AvgCleanPcWeight"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["DateWeightAudited"])))
                {
                    dgvItemsList.Rows[j].Cells["DateWeightAudited"].Value =
                           Convert.ToDateTime(VC.ToString(row["DateWeightAudited"])).ToString("yyyy/MM/dd");
                }

                if (VC.ToString(row["WeightAuditor"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["WeightAuditor"].Value = row["WeightAuditor"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["SampleSize"])))
                {
                    dgvItemsList.Rows[j].Cells["SampleSize"].Value = row["SampleSize"];
                }

                if (VC.ToString(row["BillingMethod"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["BillingMethod"].Value = row["BillingMethod"];
                }

                if (VC.ToString(row["Charge"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["Charge"].Value = row["Charge"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["DatePriceAudited"])))
                {
                    dgvItemsList.Rows[j].Cells["DatePriceAudited"].Value =
                           Convert.ToDateTime(VC.ToString(row["DatePriceAudited"])).ToString("yyyy/MM/dd");
                }

                if (VC.ToString(row["PriceAuditor"]) != null)
                {
                    dgvItemsList.Rows[j].Cells["PriceAuditor"].Value = row["PriceAuditor"];
                }

                if (VC.ToString(row["Status"]) != null)
                {
                    switch (VC.ToString(row["Status"]))
                    {
                        case "1":
                            dgvItemsList.Rows[j].Cells["Status"].Value =
                                VC.ToString(StatusEnum.Active);
                            break;

                        case "2":
                            dgvItemsList.Rows[j].Cells["Status"].Value =
                                Classes.Common.SplitString(VC.ToString(StatusEnum.Inactive));
                            dgvItemsList.Rows[j].Cells["Status"].Style.ForeColor = Color.Red;
                            break;

                        default:
                            break;
                    }
                }

                j++;
            }

            SetGrid();

            this.FillLinenItemsListNotYetContracted();
        }

        /// <summary>
        /// Function gets data for linen items which are not yet been contracted
        /// and binds that to list.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By : Ravi K        Date : 03rd May 2013
        /// Mod Reason  : Implemented If Condition to check the Row count 
        ///               for the Linen Items Not Yet Contracted Grid.
        /// </summary> 
        private void FillLinenItemsListNotYetContracted()
        {
            this.dgvLinenItemsNotYetContracted.Rows.Clear();

            // Get LinenItem data
            List<vwLinenItem> objLinenItemsNotContractedYet = new List<vwLinenItem>();
            objLinenItemsNotContractedYet = BL.LinenItem.GetLinenItemsNotContractedYet();

            //this.dgvLinenItemsNotYetContracted.DataSource = objLinenItemsNotContractedYet;

            DataTable dtLinenItemsNotContractedYet = new DataTable();
            dtLinenItemsNotContractedYet = Classes.Common.ListToDataTable(objLinenItemsNotContractedYet);

            int count = dtLinenItemsNotContractedYet.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                this.dgvLinenItemsNotYetContracted.Rows.Add();
            }

            int j = 0;

            foreach (DataRow dtRow in dtLinenItemsNotContractedYet.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Created"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["Created"].Value =
                           Convert.ToDateTime(VC.ToString(dtRow["Created"])).ToString("yyyy/MM/dd");
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Customer"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["Customer"].Value = dtRow["Customer"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Division"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["Division"].Value = dtRow["Division"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Category"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["Category"].Value = dtRow["Category"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItem"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["LinenItem"].Value = dtRow["LinenItem"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["ItemCode"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["ItemCode"].Value = dtRow["ItemCode"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["CustomerID"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["CustomerID"].Value = dtRow["CustomerID"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["ID"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["ItemID"].Value = dtRow["ID"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["LinenItemCategoryID"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["CategoryID"].Value = dtRow["LinenItemCategoryID"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["CustomerDivisionID"])))
                {
                    this.dgvLinenItemsNotYetContracted.Rows[j].Cells["DivisionID"].Value = dtRow["CustomerDivisionID"];
                }

                j++;
            }

            this.SetGridLinenItemsNotYetContracted();

            if (this.operation == OperationEnum.Create)
            {
                //Written By Ravi K On 03rd May 2013 To Avoid the Index Out of Range Exception
                if (this.dgvLinenItemsNotYetContracted.Rows.Count > 0)
                {
                    this.dgvLinenItemsNotYetContracted.Rows
                        [this.dgvLinenItemsNotYetContracted.Rows.Count - 1].Cells["LinenItem"].Selected = true;
                }
            }

        }

        /// <summary>
        /// Function sets datagridview for Linen Items Not Yet Contracted
        /// and binds that to list.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        private void SetGridLinenItemsNotYetContracted()
        {
            this.dgvLinenItemsNotYetContracted.Columns["CustomerID"].Visible = false;
            this.dgvLinenItemsNotYetContracted.Columns["ItemID"].Visible = false;
            this.dgvLinenItemsNotYetContracted.Columns["CategoryID"].Visible = false;
            this.dgvLinenItemsNotYetContracted.Columns["DivisionID"].Visible = false;

            this.dgvLinenItemsNotYetContracted.Columns["Created"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvLinenItemsNotYetContracted.Columns["Customer"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvLinenItemsNotYetContracted.Columns["Division"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvLinenItemsNotYetContracted.Columns["Category"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvLinenItemsNotYetContracted.Columns["LinenItem"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvLinenItemsNotYetContracted.Columns["ItemCode"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;

            this.dgvLinenItemsNotYetContracted.Columns["btnDeleteItem"].DisplayIndex = 6;

            this.dgvLinenItemsNotYetContracted.Columns["Created"].Width = ((dgvItemsList.Width * 7) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["Customer"].Width = ((dgvItemsList.Width * 17) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["Division"].Width = ((dgvItemsList.Width * 17) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["Category"].Width = ((dgvItemsList.Width * 17) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["LinenItem"].Width = ((dgvItemsList.Width * 24) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["ItemCode"].Width = ((dgvItemsList.Width * 11) / 100);
            this.dgvLinenItemsNotYetContracted.Columns["btnDeleteItem"].Width = ((dgvItemsList.Width * 5) / 100);
        }

        /// <summary>
        ///  Function does the settings for DataGridView
        ///  Modified by: Ravi K        Date: 23rd Apr 2014
        ///  Remarks: Changed the Column width for Category, Item name and Item Code
        /// </summary>
        private void SetGrid()
        {
            dgvItemsList.Columns["ID"].Visible = false;
            dgvItemsList.Columns["LinenItemCategoryID"].Visible = false;
            dgvItemsList.Columns["IsDeleted"].Visible = false;
            dgvItemsList.Columns["CustomerDivisionID"].Visible = false;
            dgvItemsList.Columns["Owner"].Visible = false;
            dgvItemsList.Columns["CustomerID"].Visible = false;
            dgvItemsList.Columns["UnitCostInDollar"].Visible = false;
            dgvItemsList.Columns["Locked"].Visible = false;
            dgvItemsList.Columns["UpdatedDate"].Visible = false;
            dgvItemsList.Columns["ModifiedDate"].Visible = false;
            dgvItemsList.Columns["Notes"].Visible = false;
            dgvItemsList.Columns["WeightAuditorID"].Visible = false;
            dgvItemsList.Columns["PriceAuditorID"].Visible = false;

            dgvItemsList.Columns["Created"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["Customer"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["Division"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["Category"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["LinenItem"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["ItemCode"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["AvgCleanPcWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["DateWeightAudited"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["WeightAuditor"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["SampleSize"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["BillingMethod"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvItemsList.Columns["Charge"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["DatePriceAudited"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvItemsList.Columns["PriceAuditor"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvItemsList.Columns["Created"].Width = ((dgvItemsList.Width * 9) / 100);
            dgvItemsList.Columns["Customer"].Width = ((dgvItemsList.Width * 9) / 100);
            dgvItemsList.Columns["Division"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["Category"].Width = ((dgvItemsList.Width * 15) / 100);
            dgvItemsList.Columns["LinenItem"].Width = ((dgvItemsList.Width * 20) / 100);
            dgvItemsList.Columns["ItemCode"].Width = ((dgvItemsList.Width * 15) / 100);
            dgvItemsList.Columns["Department"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["AvgCleanPcWeight"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["DateWeightAudited"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["WeightAuditor"].Width = ((dgvItemsList.Width * 4) / 100);
            dgvItemsList.Columns["SampleSize"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["BillingMethod"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["Charge"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["DatePriceAudited"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["PriceAuditor"].Width = ((dgvItemsList.Width * 5) / 100);
            dgvItemsList.Columns["Status"].Width = ((dgvItemsList.Width * 4) / 100);
            this.dgvItemsList.Columns["PercentVarianceTest"].Width = ((dgvItemsList.Width * 4) / 100);

            if (dgvItemsList.Rows.Count > 0)
            {
                switch (operation)
                {
                    case OperationEnum.Delete:
                        if ((selectedIndex != 0) &&
                            ((drResult == DialogResult.Cancel || drResult == DialogResult.No)))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["Division"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && ((drResult == DialogResult.Cancel ||
                            drResult == DialogResult.No)))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["Division"].Selected = true;
                        }
                        else if ((selectedIndex != 0) && (drResult == DialogResult.Yes))
                        {
                            dgvItemsList.Rows[selectedIndex - 1].Selected = true;
                            dgvItemsList.Rows[selectedIndex - 1].Cells["Division"].Selected = true;
                        }
                        else if ((selectedIndex == 0) && (drResult == DialogResult.Yes))
                        {
                            dgvItemsList.Rows[selectedIndex].Selected = true;
                            dgvItemsList.Rows[selectedIndex].Cells["Division"].Selected = true;
                        }
                        break;

                    case OperationEnum.Create:
                        dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Selected = true;
                        dgvItemsList.Rows[dgvItemsList.Rows.Count - 1].Cells["Division"].Selected = true;
                        break;

                    default:
                        dgvItemsList.Rows[selectedIndex].Selected = true;
                        dgvItemsList.Rows[selectedIndex].Cells["Division"].Selected = true;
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
            txtItemNameLookup.Text = string.Empty;
            txtCustomerDivisionLookup.Text = string.Empty;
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
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(TenderCareInformationSystemForm.UserID, 5);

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
        /// Modified By: Ravi K     Date: 08th Jan 2013
        /// Remarks: Added if condition to avoid repeated addition of Columns.
        /// Modified By: Ravi K     Date: 26th Jun 2013
        /// Remarks: added the dgvItemsList selection to make it default after loading the 
        ///          data to the grid to be focused.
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

            //written By Ravi K on 08th Jan 2012
            if (this.cmbStatus.SelectedIndex == -1)
            {
                this.cmbStatus.SelectedIndex = 1;
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }
            else
            {
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }

            if (dgvItemsList.Columns.Count == 0)
            {
                dgvItemsList.Columns.Add("Created", "Created");
                dgvItemsList.Columns.Add("Customer", "Customer");
                dgvItemsList.Columns.Add("Division", "Cost Center");
                dgvItemsList.Columns.Add("Category", "Linen\nItem\nCategory");
                dgvItemsList.Columns.Add("LinenItem", "Linen Item");
                dgvItemsList.Columns.Add("ItemCode", "Item Code");
                dgvItemsList.Columns.Add("Department", "Dept.");
                dgvItemsList.Columns.Add("AvgCleanPcWeight", "Avg Clean Pc. Wt.");
                dgvItemsList.Columns.Add("DateWeightAudited", "Audited Date");
                dgvItemsList.Columns.Add("WeightAuditor", "Auditor");
                dgvItemsList.Columns.Add("SampleSize", "Sample Size");
                dgvItemsList.Columns.Add("BillingMethod", "Billing Method");
                dgvItemsList.Columns.Add("Charge", "Charge");
                dgvItemsList.Columns.Add("DatePriceAudited", "Audited Date");
                dgvItemsList.Columns.Add("PriceAuditor", "Auditor");
                dgvItemsList.Columns.Add("ID", "ID");
                dgvItemsList.Columns.Add("LinenItemCategoryID", "Category");
                dgvItemsList.Columns.Add("IsDeleted", "Is Deleted");
                dgvItemsList.Columns.Add("CustomerDivisionID", "Division");
                dgvItemsList.Columns.Add("Owner", "Owner");
                dgvItemsList.Columns.Add("CustomerID", "Customer ID");
                dgvItemsList.Columns.Add("UnitCostInDollar", "UnitCostInDollar");
                dgvItemsList.Columns.Add("Locked", "Locked");
                dgvItemsList.Columns.Add("UpdatedDate", "UpdatedDate");
                dgvItemsList.Columns.Add("ModifiedDate", "ModifiedDate");
                dgvItemsList.Columns.Add("Notes", "Notes");
                dgvItemsList.Columns.Add("WeightAuditorID", "WeightAuditorID");
                dgvItemsList.Columns.Add("PriceAuditorID", "PriceAuditorID");
                this.dgvItemsList.Columns.Add("Status", "Status");
                this.dgvItemsList.Columns.Add("PercentVarianceTest", "Key Item");

                this.dgvLinenItemsNotYetContracted.Columns.Add("Created", "Created");
                this.dgvLinenItemsNotYetContracted.Columns.Add("Customer", "Customer");
                this.dgvLinenItemsNotYetContracted.Columns.Add("Division", "Cost Center");
                this.dgvLinenItemsNotYetContracted.Columns.Add("Category", "Linen Item Category");
                this.dgvLinenItemsNotYetContracted.Columns.Add("LinenItem", "Linen Item");
                this.dgvLinenItemsNotYetContracted.Columns.Add("ItemCode", "Item Code");
                this.dgvLinenItemsNotYetContracted.Columns.Add("CustomerID", "CustomerID");
                this.dgvLinenItemsNotYetContracted.Columns.Add("ItemID", "ItemID");
                this.dgvLinenItemsNotYetContracted.Columns.Add("CategoryID", "CategoryID");
                this.dgvLinenItemsNotYetContracted.Columns.Add("DivisionID", "DivisionID");
            }
            FillGrid();
            this.dgvItemsList.Select();
        }

        /// <summary>
        /// Function will call customer form and add selected item to contracted items list.
        /// User can edit the item and save into database
        /// Created By  : Suvarna S.    Date : 04-January-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallCustomer()
        {
            if (this.dgvLinenItemsNotYetContracted.Rows.Count > 0)
            {
                if (this.dgvLinenItemsNotYetContracted.SelectedRows.Count > 0)
                {
                    // Parameters to customer editor
                    int customerID = Convert.ToInt32(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["CustomerID"].Value);
                    int itemID = Convert.ToInt32(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["ItemID"].Value);
                    int categoryID = Convert.ToInt32(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["CategoryID"].Value);
                    int divisionID = Convert.ToInt32(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["DivisionID"].Value);
                    string item = Convert.ToString(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["LinenItem"].Value);
                    string category = Convert.ToString(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["Category"].Value);
                    string division = Convert.ToString(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["Division"].Value);

                    // Preserve index of selected row, to set it later
                    int index = Convert.ToInt32(this.dgvLinenItemsNotYetContracted.SelectedRows[0].Index);

                    if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Customer, customerID))
                    {
                        // Call customer editor
                        CustomerCreateEditForm objCustomersCreateEditDeleteForm =
                            new CustomerCreateEditForm(Enums.OperationEnum.Edit);
                        objCustomersCreateEditDeleteForm.Id = customerID;
                        objCustomersCreateEditDeleteForm.CallFrom = 1;
                        objCustomersCreateEditDeleteForm.ItemID = itemID;
                        objCustomersCreateEditDeleteForm.ItemName = item;
                        objCustomersCreateEditDeleteForm.CategoryID = categoryID;
                        objCustomersCreateEditDeleteForm.CategoryName = category;
                        objCustomersCreateEditDeleteForm.DivisionID = divisionID;
                        objCustomersCreateEditDeleteForm.DivisionName = division;

                        objCustomersCreateEditDeleteForm.ShowDialog();
                        drResult = objCustomersCreateEditDeleteForm.DrResult;

                        // Reset transaction flag
                        BL.Customer.CustomerUpdateLockedFlag(customerID, false);

                        // Refresh data grid view
                        this.FillLinenItemsListNotYetContracted();

                        // Reset selected index of data grid view
                        if ((this.drResult == System.Windows.Forms.DialogResult.Cancel)
                            || (this.drResult == System.Windows.Forms.DialogResult.None))
                        {
                            if (this.dgvLinenItemsNotYetContracted.Rows.Count > 0)
                            {
                                this.dgvLinenItemsNotYetContracted.Rows[index].Cells["Division"].Selected = true;
                            }
                        }
                        else
                        {
                            if (this.dgvLinenItemsNotYetContracted.Rows.Count > 0)
                            {
                                if (index > 0)
                                {
                                    this.dgvLinenItemsNotYetContracted.Rows[index - 1].Cells["Division"].Selected = true;
                                }
                                else
                                {
                                    this.dgvLinenItemsNotYetContracted.Rows[0].Cells["Division"].Selected = true;
                                }
                            }
                        }
                    }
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
                BL.LinenItem.LinenItemUnlockAllTransactions();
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
                BL.LinenItem.LinenItemUpdateLockedFlag(this.id, false);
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
                BL.LinenItem.LinenItemUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void ManageLaundryItemsForm_Load(object sender, EventArgs e)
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
        private void LaundryItemListForm_KeyDown(object sender, KeyEventArgs e)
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
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtItemNameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtItemNameLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCategoryLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCategoryLookup)).IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(VC.ToString((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup)).IsDropDownPopulated == false)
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

        private void txtCategoryLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtCategoryLookup.Text))
                {
                    categoryID = VC.ToInt32(e.ID);
                    this.txtItemNameLookup.Category = this.txtCategoryLookup.Text.Trim();
                }
                else
                {
                    categoryID = 0;
                }

                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtCategoryLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCategoryLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtItemNameLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtItemNameLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtItemNameLookup.Focus();
                }
                FillGrid();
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

        private void txtCategoryLookup_KeyPress(object sender, KeyPressEventArgs e)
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
                if (!string.IsNullOrEmpty(txtCustomerDivisionLookup.Text))
                {
                    divisionID = VC.ToInt32(e.ID);
                    this.txtCategoryLookup.Division = this.txtCustomerDivisionLookup.Text.Trim();
                    this.txtItemNameLookup.Division = this.txtCustomerDivisionLookup.Text.Trim();
                }
                else
                {
                    divisionID = 0;
                }

                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtCustomerDivisionLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCustomerDivisionLookup.Focus();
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
                if (!string.IsNullOrEmpty(txtCustomerLookup.Text))
                {
                    customerID = VC.ToInt32(e.ID);
                    this.txtItemNameLookup.Customer = this.txtCustomerLookup.Text.Trim();
                }
                else
                {
                    customerID = 0;
                }

                if ((enterFlag) && (downFlag))
                {
                    dgvItemsList.Focus();
                    txtCustomerLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtCustomerLookup.Focus();
                }
                FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                e.ID = 0;
            }
        }

        private void dgvLinenItemsNotYetContracted_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.CallCustomer();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvLinenItemsNotYetContracted_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 0)
                {
                    if (this.dgvLinenItemsNotYetContracted.SelectedRows.Count > 0)
                    {
                        int itemID = Convert.ToInt32(
                        this.dgvLinenItemsNotYetContracted.SelectedRows[0].Cells["ItemID"].Value);
                        this.PerformDelete(itemID);
                    }
                }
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

        /// <summary>
        /// Created By: Ravi K      Date: 08th Jan 2013
        /// Remarks: Added a Combo Box to Provide the functionality 
        ///          for Displaying Active, Inactive and All Linen Items in 
        ///          the Linen Items Editor Screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                switch (linenItemStatus)
                {
                    case 0:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        OnFormLoad();
                        break;

                    case 1:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        OnFormLoad();
                        break;

                    case 2:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        OnFormLoad();
                        break;

                    default:
                        break;

                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            //dgvItemsList.Focus();
        }

        #endregion Form Events
    }
}