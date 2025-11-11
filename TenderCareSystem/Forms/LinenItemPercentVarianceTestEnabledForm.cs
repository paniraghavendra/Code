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
    /// LinenItemPercentVarianceTestEnabledForm.cs - File name : This class file is the code 
    /// behind file for LinenItemPercentVarianceTestEnabledForm, 
    /// which is used to display item list which has percent variance test enabled.
    /// </summary>
    /// <remarks>
    /// </remarks>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 02-March-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class LinenItemPercentVarianceTestEnabledForm : Form
    {
        #region Variables

        private DataTable dtLinenItems;
        private DialogResult drResult;
        private string manifestNumber = string.Empty;
        private string divisions = string.Empty;
        //private DateTime manifestDate;
        private DateTime fromDate;
        private DateTime toDate;
        private decimal dmTotalNetWt = 0;
        private int callingOption = 0;
        private string outgoingCleanNumbers = string.Empty;
        private int customerID = 0;
        private string customerName = string.Empty;
        //private TransactionTypeEnum transactionTypeEnum;
        private DataTable dtDMsForSelectedDate;
        #endregion Variables

        #region Constructors

        public LinenItemPercentVarianceTestEnabledForm()
        {
            InitializeComponent();
        }

        public LinenItemPercentVarianceTestEnabledForm(DataTable dtDatasource
            , string dmNumber, decimal totalNetWt, int callOption
            , string ocNumbers, DateTime fromDate, DateTime toDate, string divs, int custID
            , string custName)
        {
            InitializeComponent();
            this.dtLinenItems = dtDatasource;
            this.manifestNumber = dmNumber;
            this.dmTotalNetWt = totalNetWt;
            this.callingOption = callOption;
            this.outgoingCleanNumbers = ocNumbers;
            this.fromDate = fromDate;
            this.toDate = toDate;
            this.divisions = divs;
            this.customerID = custID;
            this.customerName = custName;
        }
        #endregion Constructors

        #region Public Properties

        public DialogResult DrResult
        {
            set
            {
                this.drResult = value;
            }
            get
            {
                return this.drResult;
            }
        }

        #endregion Public Properties

        #region Functions

        /// <summary>
        /// Function will set header text and text alignments for DM list grid.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGRidHeaderTextAndAlignments()
        {
            this.dgvDMList.Columns["ManifestNumber"].HeaderText = "DM#";
            this.dgvDMList.Columns["DateTime"].HeaderText = "DM Datetime";
            this.dgvDMList.Columns["TotalCarts"].HeaderText = "# of Carts";
            this.dgvDMList.Columns["NetWeight"].HeaderText = "Net Wt.";

            this.dgvDMList.Columns["TotalCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDMList.Columns["TotalCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function will set column width for DM list grid.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGridColumnWidth()
        {
            this.dgvDMList.Columns["ManifestNumber"].Width =
                ((this.dgvDMList.Width * 27) / 100);
            this.dgvDMList.Columns["DateTime"].Width =
                ((this.dgvDMList.Width * 27) / 100);
            this.dgvDMList.Columns["TotalCarts"].Width =
                ((this.dgvDMList.Width * 21) / 100);
            this.dgvDMList.Columns["NetWeight"].Width =
               ((this.dgvDMList.Width * 20) / 100);
        }

        /// <summary>
        /// Function does datagridview settings for DM list grid
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGrid()
        {
            this.SetDMGRidHeaderTextAndAlignments();
            this.SetDMGridColumnWidth();
        }

        public DataTable ReturnDMList()
        {
            // Get DMs for selected date and div
            DataTable dtDMsForSelectedDate =
                BL.Manifest.ManifestViewSelectForSingleDate(this.fromDate, this.toDate);
            return dtDMsForSelectedDate;
        }
        /// <summary>
        /// Function will get all DM's for selected date and fill DM list.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// </summary>
        private void FillDMList()
        {
            // Get DMs for selected date and div
            this.dtDMsForSelectedDate =
                BL.Manifest.ManifestViewSelectForSingleDate(this.fromDate, this.toDate);

            if (this.dtDMsForSelectedDate != null)
            {

                // Filter for division
                DataView dvFilter = dtDMsForSelectedDate.DefaultView;

                string divName = string.Empty;
                string[] divIds = this.divisions.Split(',').Distinct().ToArray();

                switch (divIds[0])
                {
                    case "1":
                        dvFilter.RowFilter = "RoomC <> 0 AND CustomerID = " + this.customerID;
                        break;

                    case "2":
                        dvFilter.RowFilter = "FAndBC <> 0 AND CustomerID = " + this.customerID;
                        break;

                    case "3":
                        dvFilter.RowFilter = "SpaC <> 0 AND CustomerID = " + this.customerID;
                        break;

                    default:
                        break;
                }

                dtDMsForSelectedDate = dvFilter.ToTable();

                // Set datasource to datagridview.
                if ((dtDMsForSelectedDate != null) && (dtDMsForSelectedDate.Rows.Count > 0))
                {
                    this.dgvDMList.Columns.Add("ManifestNumber", "ManifestNumber");
                    this.dgvDMList.Columns.Add("DateTime", "DateTime");
                    this.dgvDMList.Columns.Add("TotalCarts", "TotalCarts");
                    this.dgvDMList.Columns.Add("NetWeight", "NetWeight");

                    int dgvDMListRowIndex = 0;
                    foreach (DataRow dtRow in dtDMsForSelectedDate.Rows)
                    {
                        this.dgvDMList.Rows.Add();
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["ManifestNumber"].Value = dtRow["ManifestNumber"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["DateTime"].Value = dtRow["DateTimeDisplay"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["TotalCarts"].Value = dtRow["TotalCarts"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["NetWeight"].Value = string.Format("{0:#,###,###.##}",
                            Convert.ToInt32(dtRow["NetWeight"]));
                        dgvDMListRowIndex++;
                    }

                    this.SetDMGrid();
                }
            }
        }

        /// <summary>
        /// Function will get all items which are set for variance test enabled
        /// and fill item list.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillItemList()
        {
            // Add new columns to datatable
            this.dtLinenItems.Columns.Add("BasePercentVariance", typeof(System.Decimal));
            this.dtLinenItems.Columns.Add("PercentInCurrntDM", typeof(System.Decimal));
            this.dtLinenItems.Columns.Add("PercentVariance");

            string outgoingCleanNumber = string.Empty;

            // Get manifest details for selected manifest number.
            //this.manifestNumber = "DM-108733, DM-108723, DM-108724";
            this.manifestNumber = string.Empty;
            this.dmTotalNetWt = 0;
            foreach (DataGridViewRow dgvRow in this.dgvDMList.Rows)
            {
                if (string.IsNullOrEmpty(this.manifestNumber))
                {
                    this.manifestNumber = Convert.ToString(dgvRow.Cells["ManifestNumber"].Value);

                    //Added by Ravi K on 13th Dec 2013 to avoid the error of Input String not 
                    //in correct format when the net weight value is zero for the DM's which were
                    //considered while filling the DMlist in the Percent Variance form.
                    if (String.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWeight"].Value)))
                    {
                        this.dmTotalNetWt = 0;
                    }
                    else
                    {
                        this.dmTotalNetWt = Convert.ToDecimal(dgvRow.Cells["NetWeight"].Value);
                    }
                }
                else
                {
                    this.manifestNumber = this.manifestNumber + "," +
                        Convert.ToString(dgvRow.Cells["ManifestNumber"].Value);
                    this.dmTotalNetWt = this.dmTotalNetWt + Convert.ToDecimal(dgvRow.Cells["NetWeight"].Value);
                }
            }

            DataTable dtManifestDetails =
                BL.Manifest.ManifestDetailSelectToDisplayDetails(this.manifestNumber);

            foreach (DataRow dRow in dtManifestDetails.Rows)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dRow["OutgoingCleanNumber"])))
                {
                    if (string.IsNullOrEmpty(this.outgoingCleanNumbers))
                    {
                        this.outgoingCleanNumbers = Convert.ToString(dRow["OutgoingCleanNumber"]);
                    }
                    else
                    {
                        this.outgoingCleanNumbers = this.outgoingCleanNumbers + "," +
                            Convert.ToString(dRow["OutgoingCleanNumber"]);
                    }
                }
            }

            foreach (DataRow dtRow in this.dtLinenItems.Rows)
            {
                int id = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                {
                    id = Convert.ToInt32(dtRow["ID"]);
                }

                // Get variance value from database for item.
                dtRow["BasePercentVariance"] =
                    BL.ProcessedAvgRepresentationData.GetLinenItemPercentVarianceValue(id);

                decimal itemWt = 0;

                if (this.callingOption == 1)
                {
                    // In case of manifest edit OC numbers are available.
                    foreach (DataRow dRow in dtManifestDetails.Rows)
                    {
                        // Process each OC
                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["OutgoingCleanNumber"])))
                        {
                            outgoingCleanNumber = Convert.ToString(dRow["OutgoingCleanNumber"]);
                        }

                        // Get OC items
                        List<Entities.vwOutgoingCleanLinenItem> objOutgoingClean =
                            BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                            Convert.ToString(dRow["OutgoingCleanNumber"]));

                        DataTable dtOcItems = Classes.Common.ListToDataTable(objOutgoingClean);

                        // If selected item found in OC, get total net wt of that item
                        foreach (DataRow row in dtOcItems.Rows)
                        {
                            if (Convert.ToInt32(row["LinenItemID"]) == Convert.ToInt32(dtRow["ID"]))
                            {
                                if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                {
                                    itemWt = itemWt + Convert.ToDecimal(row["NetWeight"]);
                                }
                            }
                        }
                    }
                }
                else
                {
                    //this.dmTotalNetWt = 0;
                    //this.outgoingCleanNumbers = string.Empty;

                    // In case of manifest create OC numbers are not available, 
                    // so get them from previous from
                    string[] outgoingCleanNumbers = this.outgoingCleanNumbers.Split(',');

                    this.dmTotalNetWt = 0;
                    // Process each OC
                    foreach (string ocNumber in outgoingCleanNumbers)
                    {
                        outgoingCleanNumber = ocNumber;

                        List<Entities.OutgoingClean> objOutgoingCleanNetWt =
                            BL.OutgoingClean.OutgoingCleanSelectSingle(outgoingCleanNumber);

                        if ((objOutgoingCleanNetWt != null) && (objOutgoingCleanNetWt.Count > 0))
                        {
                            this.dmTotalNetWt = this.dmTotalNetWt +
                                Convert.ToDecimal(objOutgoingCleanNetWt[0].NetWeight);
                        }
                    }

                    foreach (string ocNumber in outgoingCleanNumbers)
                    {
                        outgoingCleanNumber = ocNumber;
                        // Get OC items
                        List<Entities.vwOutgoingCleanLinenItem> objOutgoingClean =
                            BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                            outgoingCleanNumber);

                        DataTable dtOcItems = Classes.Common.ListToDataTable(objOutgoingClean);

                        // If selected item found in OC, get total net wt of that item
                        foreach (DataRow row in dtOcItems.Rows)
                        {
                            if (Convert.ToInt32(row["LinenItemID"]) == Convert.ToInt32(dtRow["ID"]))
                            {
                                if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                {
                                    itemWt = itemWt + Convert.ToDecimal(row["NetWeight"]);
                                }
                            }
                        }
                    }
                }

                // Get percent of item in current DM
                decimal PercentInThisDM = Math.Round(
                    Convert.ToDecimal(dtRow["BasePercentVariance"]), 1);

                // Calculate average percentage
                decimal agvPer = 0;

                if (this.dmTotalNetWt > 0)
                {
                    agvPer = Math.Round((Convert.ToDecimal(itemWt) * 100) / this.dmTotalNetWt, 1);
                }

                if (itemWt > 0)
                {
                    dtRow["PercentInCurrntDM"] = agvPer;
                }
                else
                {
                    //dtRow["PercentInCurrntDM"] = "-100";
                    dtRow["PercentInCurrntDM"] = "0";
                }

                // Calcuate variance value.
                decimal calcualtedValue = 0;

                if (PercentInThisDM != 0)
                {
                    calcualtedValue = ((agvPer / PercentInThisDM) - 1) * 100;
                }

                if (itemWt > 0)
                {
                    if (calcualtedValue >= 0)
                    {
                        dtRow["PercentVariance"] = "+" +
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                    else
                    {
                        dtRow["PercentVariance"] =
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                }
                else
                {
                    //dtRow["PercentVariance"] = "??????????";
                    dtRow["PercentVariance"] = "-100";
                }
            }

            // Set summary lables and data source to grid view
            this.SetLablesAndDataSourceToDataGridView();
        }

        /// <summary>
        /// Function will set summary lables and data source to grid view
        /// and fill item list.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetLablesAndDataSourceToDataGridView()
        {
            // Set label values for sum.
            this.lblBasePercentVarianceTotal.Text =
                Convert.ToString(this.dtLinenItems.Compute("SUM(BasePercentVariance)", string.Empty));
            this.lblCurrentDMTotal.Text =
                Convert.ToString(this.dtLinenItems.Compute("SUM(PercentInCurrntDM)", string.Empty));

            // Set datasource to grid and do grid settings.
            if ((this.dtLinenItems != null) && (this.dtLinenItems.Rows.Count > 0))
            {
                this.dgvLinenItems.DataSource = this.dtLinenItems;
                this.SetGrid();
            }
        }

        /// <summary>
        /// Function does settings at the time when form loads
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By : Ravi K        Date : 23rd Oct 2013
        /// Mod Reason  : Added code to Change the Cursor to Default
        ///               Cursor after loading the form.
        /// </summary>
        private void OnFormLoad()
        {
            string divName = string.Empty;
            string[] divIds = this.divisions.Split(',').Distinct().ToArray();

            foreach (string divID in divIds)
            {
                if (string.IsNullOrEmpty(divName))
                {
                    divName = BL.CustomerDivision.GetCustomerDivision(Convert.ToInt32(divID));
                }
                else
                {
                    divName = divName + ", " + BL.CustomerDivision.GetCustomerDivision(Convert.ToInt32(divID));
                }
            }

            this.grpDMList.Text = this.customerName + " - " + divName;

            if (this.callingOption == 1)
            {
                this.btnOK.Text = "OK";
                this.btnClose.Enabled = false;
                this.btnClose.Text = "Cancel";
            }

            this.FillDMList();

            this.FillItemList();
            this.Cursor = Cursors.Default;
        }

        /// <summary>
        /// Function will set volumn visibility for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvLinenItems.Columns["ID"].Visible = false;
            this.dgvLinenItems.Columns["LinenItemCategoryID"].Visible = false;
            this.dgvLinenItems.Columns["Abbreviation"].Visible = false;
            this.dgvLinenItems.Columns["IsDeleted"].Visible = false;
            this.dgvLinenItems.Columns["CustomerDivisionID"].Visible = false;
            this.dgvLinenItems.Columns["Owner"].Visible = false;
            this.dgvLinenItems.Columns["CustomerID"].Visible = false;
            this.dgvLinenItems.Columns["UnitCostInDollar"].Visible = false;
            this.dgvLinenItems.Columns["Locked"].Visible = false;
            this.dgvLinenItems.Columns["CreatedDate"].Visible = false;
            this.dgvLinenItems.Columns["UpdatedDate"].Visible = false;
            this.dgvLinenItems.Columns["ModifiedDate"].Visible = false;
            this.dgvLinenItems.Columns["Notes"].Visible = false;
            this.dgvLinenItems.Columns["Department"].Visible = false;
            this.dgvLinenItems.Columns["Status"].Visible = false;
            this.dgvLinenItems.Columns["PercentVarianceTest"].Visible = false;
            this.dgvLinenItems.Columns["EntityState"].Visible = false;
            this.dgvLinenItems.Columns["EntityKey"].Visible = false;
        }

        /// <summary>
        /// Function will set header text and text alignments for Item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetHeaderTextAndDisplayIndexAndTextAlignment()
        {
            this.dgvLinenItems.Columns["Name"].HeaderText = "Item";
            this.dgvLinenItems.Columns["BasePercentVariance"].HeaderText = "Baseline %";
            this.dgvLinenItems.Columns["PercentInCurrntDM"].HeaderText = "% Rep. Today's DM's";
            this.dgvLinenItems.Columns["PercentVariance"].HeaderText = "% Variance from Baseline";

            this.dgvLinenItems.Columns["BasePercentVariance"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvLinenItems.Columns["PercentInCurrntDM"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvLinenItems.Columns["PercentVariance"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvLinenItems.Columns["BasePercentVariance"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvLinenItems.Columns["PercentInCurrntDM"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvLinenItems.Columns["PercentVariance"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvLinenItems.Columns["Name"].DisplayIndex = 0;
            this.dgvLinenItems.Columns["PercentInCurrntDM"].DisplayIndex = 2;
            this.dgvLinenItems.Columns["BasePercentVariance"].DisplayIndex = 1;
        }

        /// <summary>
        /// Function will set column width for Item list grid.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnWidth()
        {
            this.dgvLinenItems.Columns["Name"].Width =
                ((this.dgvLinenItems.Width * 30) / 100);
            this.dgvLinenItems.Columns["BasePercentVariance"].Width =
                ((this.dgvLinenItems.Width * 21) / 100);
            this.dgvLinenItems.Columns["PercentInCurrntDM"].Width =
                ((this.dgvLinenItems.Width * 24) / 100);
            this.dgvLinenItems.Columns["PercentVariance"].Width =
               ((this.dgvLinenItems.Width * 20) / 100);
        }

        /// <summary>
        /// Function sets text color for variance value in item list grid based on value range.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetTextColour()
        {
            foreach (DataGridViewRow row in this.dgvLinenItems.Rows)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["PercentVariance"].Value)))
                {
                    if (Convert.ToString(row.Cells["PercentVariance"].Value) != "??????????")
                    {
                        if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Green;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > 33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 66))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -66)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= -33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Red;
                            row.Cells["BasePercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["Name"].Style.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Function does datagridview settings for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();
            this.SetHeaderTextAndDisplayIndexAndTextAlignment();
            this.SetColumnWidth();
            this.SetTextColour();
        }

        /// <summary>
        /// Function will set dialog result value and close the form on OK click
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            this.drResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Function will display baseline period for selected cust and div.
        /// Created By  : Suvarna S.    Date : 21-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetBaseLineDetailsForCustAndDiv()
        {
            string[] divIds = this.divisions.Split(',').Distinct().ToArray();
            int div = Convert.ToInt32(divIds[0]);

            List<Entities.ProcessedAvgRepresentationData> objProcAvgRepData = new List<Entities.ProcessedAvgRepresentationData>();
            objProcAvgRepData = BL.ProcessedAvgRepresentationData.ProcessedAvgRepresentationDataSelectTopOneDesc(
                this.customerID, div);

            if ((objProcAvgRepData != null) && (objProcAvgRepData.Count > 0))
            {
                this.lblBaselineFromDateValue.Text = Convert.ToString(Convert.ToDateTime(objProcAvgRepData[0].FromDate).ToShortDateString());
                this.lblBaselineToDateValue.Text = Convert.ToString(Convert.ToDateTime(objProcAvgRepData[0].ToDate).ToShortDateString());
            }
            else
            {
                MessageBox.Show("Baseline is not calculated for selected customer and division.");
            }
        }

        #endregion Functions

        #region Events

        private void LinenItemPercentVarianceTestEnabledForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
                this.GetBaseLineDetailsForCustAndDiv();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOKClick();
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
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void LinenItemPercentVarianceTestEnabledForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Events
    }
}