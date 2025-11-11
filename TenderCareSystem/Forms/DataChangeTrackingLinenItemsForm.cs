using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// DataChangeTrackingLinenItemsForm.cs - File name : This class file is the code behind file for 
    /// DataChangeTrackingLinenItemsForm, which is used to display Data Changed in tracking table.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 27-Dec-2011
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class DataChangeTrackingLinenItemsForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag = false;

        #endregion Private variables

        #region Constructors

        public DataChangeTrackingLinenItemsForm()
        {
            InitializeComponent();
        }

        public DataChangeTrackingLinenItemsForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets display index of datagridview columns.
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        private void SetColumnDisplayIndex()
        {
            this.dgvAncillaryChargesList.Columns["ModifiedDate"].DisplayIndex = 0;
            this.dgvAncillaryChargesList.Columns["Customer"].DisplayIndex = 1;
            this.dgvAncillaryChargesList.Columns["Division"].DisplayIndex = 2;
            this.dgvAncillaryChargesList.Columns["Category"].DisplayIndex = 3;
            this.dgvAncillaryChargesList.Columns["LinenItem"].DisplayIndex = 4;
            this.dgvAncillaryChargesList.Columns["Abbreviation"].DisplayIndex = 5;
            this.dgvAncillaryChargesList.Columns["BillingMethod"].DisplayIndex = 6;
            this.dgvAncillaryChargesList.Columns["AvgCleanPcWeight"].DisplayIndex = 7;
            this.dgvAncillaryChargesList.Columns["CostPerPoundInDollar"].DisplayIndex = 8;
            this.dgvAncillaryChargesList.Columns["UnitCostInDollar"].DisplayIndex = 9;
            this.dgvAncillaryChargesList.Columns["SampleSize"].DisplayIndex = 10;
            this.dgvAncillaryChargesList.Columns["Notes"].DisplayIndex = 11;
            this.dgvAncillaryChargesList.Columns["AuditorWtName"].DisplayIndex = 12;
            this.dgvAncillaryChargesList.Columns["AuditorWtPc"].DisplayIndex = 13;
            this.dgvAncillaryChargesList.Columns["UserName"].DisplayIndex = 14;
            this.dgvAncillaryChargesList.Columns["CreatedDate"].DisplayIndex = 15;
            this.dgvAncillaryChargesList.Columns["LinenItemCategoryID"].DisplayIndex = 16;
            this.dgvAncillaryChargesList.Columns["CustomerDivisionID"].DisplayIndex = 17;
            this.dgvAncillaryChargesList.Columns["CustomerID"].DisplayIndex = 18;
            this.dgvAncillaryChargesList.Columns["AuditorWeight"].DisplayIndex = 19;
            this.dgvAncillaryChargesList.Columns["AuditorPrices"].DisplayIndex = 20;
            this.dgvAncillaryChargesList.Columns["UserID"].DisplayIndex = 21;
            this.dgvAncillaryChargesList.Columns["ID"].DisplayIndex = 22;
            this.dgvAncillaryChargesList.Columns["LinenItemID"].DisplayIndex = 23;
        }

        /// <summary>
        /// Function does datagridview settings.
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void SetGrid()
        {
            this.dgvAncillaryChargesList.Columns["LinenItemCategoryID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["CustomerDivisionID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["CustomerID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["AuditorWeight"].Visible = false;
            this.dgvAncillaryChargesList.Columns["AuditorPrices"].Visible = false;
            this.dgvAncillaryChargesList.Columns["UserID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["ID"].Visible = false;
            this.dgvAncillaryChargesList.Columns["LinenItemID"].Visible = false;

            this.dgvAncillaryChargesList.Columns["AvgCleanPcWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["AvgCleanPcWeight"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["CostPerPoundInDollar"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["CostPerPoundInDollar"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["UnitCostInDollar"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["UnitCostInDollar"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["SampleSize"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvAncillaryChargesList.Columns["SampleSize"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.SetColumnDisplayIndex();
        }

        /// <summary>
        /// Function displays number of rows out of total number of rows from database
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary> 
        private void DisplayNumberOfRows(int filteredRowCount, int totalRowCount)
        {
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
        }

        /// <summary>
        /// Function gets data from database and fills the grid.
        /// This function is crossing its max line limit, but it can not be separated logically.
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary> 
        private void FillGrid()
        {
            this.dgvAncillaryChargesList.Rows.Clear();

            List<Entities.vwLinenItemUpdateHistory> objLinenItemUpdateHistory =
                new List<Entities.vwLinenItemUpdateHistory>();
            objLinenItemUpdateHistory = BL.LinenItem.vwLinenItemDataTrackingSelect();

            if ((objLinenItemUpdateHistory != null) && (objLinenItemUpdateHistory.Count > 0))
            {
                DataTable dtHistory = Classes.Common.ListToDataTable(objLinenItemUpdateHistory);

                // Before filter get TotalRowCount to display on the label
                int totalRowCount = dtHistory.Rows.Count;

                foreach (DataRow dtRow in dtHistory.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ModifiedDate"])))
                    {
                        if (Convert.ToInt32(Convert.ToDateTime(
                            Convert.ToString(dtRow["ModifiedDate"])).Hour) < 12)
                        {
                            int hrs = Convert.ToInt32(Convert.ToDateTime(
                                Convert.ToString(dtRow["ModifiedDate"])).Hour) + 12;
                            dtRow["ModifiedDate"] =
                            Convert.ToDateTime(Convert.ToString(dtRow["ModifiedDate"])).
                            ToString("yyyy/MM/dd " + hrs + ":mm:ss");
                        }
                        else
                        {
                            dtRow["ModifiedDate"] = Convert.ToDateTime(
                                Convert.ToString(dtRow["ModifiedDate"])).
                                ToString("yyyy/MM/dd hh:mm:ss");
                        }
                    }
                }

                DataView dvFilter = dtHistory.DefaultView;

                // Create filter string and filter datatable
                string filter = "Category LIKE '%" + 
                    this.txtCategoryLookup.Text.Trim().Replace("'", "''") + "%'" +
                    " AND LinenItem LIKE '%" + 
                    this.txtItemNameLookup.Text.Trim().Replace("'", "''") + "%'" +
                    " AND Division LIKE '%" + 
                    this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'" +
                    " AND Customer LIKE '%" + 
                    this.txtCustomerLookup.Text.Trim().Replace("'", "''") + "%'";
                dvFilter.RowFilter = filter;
                dtHistory = dvFilter.ToTable();

                // Sort datatable in desc order
                DataView dvSort = dtHistory.DefaultView;
                dvSort.Sort = "ModifiedDate DESC";
                dtHistory = dvSort.ToTable();

                // Display label for DataGridView showing number of records in DataGridView            
                int filteredRowCount = dtHistory.Rows.Count;

                this.DisplayNumberOfRows(filteredRowCount, totalRowCount);

                int j = 0;

                foreach (DataRow dtRow in dtHistory.Rows)
                {
                    this.dgvAncillaryChargesList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Customer"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Customer"].Value = 
                            Convert.ToString(dtRow["Customer"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Division"].Value = 
                            Convert.ToString(dtRow["Division"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Category"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Category"].Value = 
                            Convert.ToString(dtRow["Category"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LinenItem"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["LinenItem"].Value = 
                            Convert.ToString(dtRow["LinenItem"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Abbreviation"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Abbreviation"].Value = 
                            Convert.ToString(dtRow["Abbreviation"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BillingMethod"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["BillingMethod"].Value = 
                            Convert.ToString(dtRow["BillingMethod"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AvgCleanPcWeight"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["AvgCleanPcWeight"].Value = 
                            Convert.ToString(dtRow["AvgCleanPcWeight"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CostPerPoundInDollar"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["CostPerPoundInDollar"].Value = 
                            Convert.ToString(dtRow["CostPerPoundInDollar"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["UnitCostInDollar"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["UnitCostInDollar"].Value = 
                            Convert.ToString(dtRow["UnitCostInDollar"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["SampleSize"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["SampleSize"].Value = 
                            Convert.ToString(dtRow["SampleSize"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Notes"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["Notes"].Value = 
                            Convert.ToString(dtRow["Notes"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AuditorWtName"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["AuditorWtName"].Value = 
                            Convert.ToString(dtRow["AuditorWtName"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AuditorWtPc"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["AuditorWtPc"].Value = 
                            Convert.ToString(dtRow["AuditorWtPc"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["UserName"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["UserName"].Value = 
                            Convert.ToString(dtRow["UserName"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ModifiedDate"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["ModifiedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["ModifiedDate"])).
                            ToString("yyyy/MM/dd");
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LinenItemCategoryID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["LinenItemCategoryID"].Value = 
                            Convert.ToString(dtRow["LinenItemCategoryID"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CustomerDivisionID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["CustomerDivisionID"].Value = 
                            Convert.ToString(dtRow["CustomerDivisionID"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CustomerID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["CustomerID"].Value = 
                            Convert.ToString(dtRow["CustomerID"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AuditorWeight"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["AuditorWeight"].Value = 
                            Convert.ToString(dtRow["AuditorWeight"]);
                    }
                   
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AuditorPrices"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["AuditorPrices"].Value = 
                            Convert.ToString(dtRow["AuditorPrices"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["UserID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["UserID"].Value = 
                            Convert.ToString(dtRow["UserID"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["ID"].Value = 
                            Convert.ToString(dtRow["ID"]);
                    }
                    
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LinenItemID"])))
                    {
                        this.dgvAncillaryChargesList.Rows[j].Cells["LinenItemID"].Value = 
                            Convert.ToString(dtRow["LinenItemID"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Status"])))
                    {
                        switch (Convert.ToString(dtRow["Status"]))
                        {
                            case "1":
                                this.dgvAncillaryChargesList.Rows[j].Cells["Status"].Value =
                                    Convert.ToString(Enums.StatusEnum.Active);
                                break;

                            case "2":
                                this.dgvAncillaryChargesList.Rows[j].Cells["Status"].Value =
                                    Classes.Common.SplitString(Convert.ToString(Enums.StatusEnum.Inactive));
                                break;

                            default:
                                break;
                        }
                    }
                    
                    j++;                    
                }
                
                this.SetGrid();
            }
        }

        /// <summary>
        /// Function adds column to datagridview and fills grid when form loads
        /// Created By  : Suvarna S.    Date : 02-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary> 
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);

            this.dgvAncillaryChargesList.Columns.Add("Customer", "Customer");
            this.dgvAncillaryChargesList.Columns.Add("Division", "Division");
            this.dgvAncillaryChargesList.Columns.Add("Category", "Category");
            this.dgvAncillaryChargesList.Columns.Add("LinenItem", "Linen Item");
            this.dgvAncillaryChargesList.Columns.Add("Abbreviation", "Abbreviation");
            this.dgvAncillaryChargesList.Columns.Add("BillingMethod", "Billing Method");
            this.dgvAncillaryChargesList.Columns.Add("AvgCleanPcWeight", "Avg Clean Pc Weight");
            this.dgvAncillaryChargesList.Columns.Add("CostPerPoundInDollar", 
                "Cost Per Pound In Dollar");
            this.dgvAncillaryChargesList.Columns.Add("UnitCostInDollar", "Unit Cost In Dollar");
            this.dgvAncillaryChargesList.Columns.Add("SampleSize", "Sample Size");
            this.dgvAncillaryChargesList.Columns.Add("Notes", "Notes");
            this.dgvAncillaryChargesList.Columns.Add("AuditorWtName", "Auditor Wt.");
            this.dgvAncillaryChargesList.Columns.Add("AuditorWtPc", "Auditor Pc");
            this.dgvAncillaryChargesList.Columns.Add("UserName", "User Name");
            this.dgvAncillaryChargesList.Columns.Add("CreatedDate", "Created");
            this.dgvAncillaryChargesList.Columns.Add("ModifiedDate", "Modified");
            this.dgvAncillaryChargesList.Columns.Add("LinenItemCategoryID", "Linen Item Category ID");
            this.dgvAncillaryChargesList.Columns.Add("CustomerDivisionID", "Customer Division ID");
            this.dgvAncillaryChargesList.Columns.Add("CustomerID", "Customer ID");
            this.dgvAncillaryChargesList.Columns.Add("AuditorWeight", "Auditor Weight");
            this.dgvAncillaryChargesList.Columns.Add("AuditorPrices", "Auditor Prices");
            this.dgvAncillaryChargesList.Columns.Add("UserID", "User ID");
            this.dgvAncillaryChargesList.Columns.Add("ID", "ID");
            this.dgvAncillaryChargesList.Columns.Add("LinenItemID", "Linen Item ID");
            this.dgvAncillaryChargesList.Columns.Add("Status", "Status");

            this.FillGrid();
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 02-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.txtCategoryLookup.Text = string.Empty;
            this.txtItemNameLookup.Text = string.Empty;
            this.txtCustomerDivisionLookup.Text = string.Empty;

            this.FillGrid();
        }

        #endregion Functions

        #region Form Events

        private void DataChangeTrackingLinenItemsForm_Load(object sender, EventArgs e)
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

        private void btnCancel_Click(object sender, EventArgs e)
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

        private void DataChangeTrackingLinenItemsForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        this.ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(Convert.ToString((
                            CustomControls.CustomBaseLookupTextBox)(this.txtItemNameLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(this.txtItemNameLookup)).
                        IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(Convert.ToString((
                            CustomControls.CustomBaseLookupTextBox)(this.txtCategoryLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(this.txtCategoryLookup)).
                        IsDropDownPopulated == false)
                            &&
                            ((!string.IsNullOrEmpty(Convert.ToString((
                            CustomControls.CustomBaseLookupTextBox)(this.txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(this.txtCustomerDivisionLookup)).
                        IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        this.downFlag = true;
                        break;

                    case Keys.Enter:
                        this.enterFlag = true;
                        if (this.handleFlag)
                        {
                            this.FillGrid();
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

        private void txtCustomerLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtCustomerLookup.Text))
                {
                    this.txtCustomerLookup.Text = Convert.ToString(e.Row[1]);
                    this.txtItemNameLookup.Customer = this.txtCustomerLookup.Text.Trim();
                }

                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvAncillaryChargesList.Focus();
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtCustomerDivisionLookup.Text))
                {
                    this.txtCustomerDivisionLookup.Text = Convert.ToString(e.Row[1]);
                    this.txtCategoryLookup.Division = this.txtCustomerDivisionLookup.Text.Trim();
                    this.txtItemNameLookup.Division = this.txtCustomerDivisionLookup.Text.Trim();
                }

                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvAncillaryChargesList.Focus();
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerDivisionLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCategoryLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtCategoryLookup.Text))
                {
                    this.txtCategoryLookup.Text = Convert.ToString(e.Row[1]);
                    this.txtItemNameLookup.Category = this.txtCategoryLookup.Text.Trim();
                }

                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvAncillaryChargesList.Focus();
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCategoryLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtItemNameLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvAncillaryChargesList.Focus();
                    this.txtItemNameLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtItemNameLookup.Focus();
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvAncillaryChargesList_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvAncillaryChargesList_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}