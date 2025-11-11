using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class RewashReportForm : Form
    {

        private DateTime fromDate;
        private DateTime toDate;
        private OtherLinenTypeEnum rewashEnum = OtherLinenTypeEnum.Stain;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public RewashReportForm()
        {
            InitializeComponent();
        }


        public RewashReportForm(string menuname)
        {
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
            InitializeComponent();
        }

        private void RewashReportForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.All, 0);

            this.rdoStains.Checked = true;

        }

        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.rdoStains.Checked)
            {
                this.rewashEnum = OtherLinenTypeEnum.Stain;
            }
            else
            {
                this.rewashEnum = OtherLinenTypeEnum.MissFold;
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.SetValues();


            if (!validateData())
                return;

            
            // Get rewash report data
            DataTable dtRewashItems = GetRewashItemsReportData();
            AddRewashTypeColumn(dtRewashItems);
            AddNetWeightColumn(dtRewashItems);

            // Calculate total weight
            decimal totalWeight = CalculateTotalWeight(dtRewashItems);

            //calculate total weight by cost center
            DataTable dtTotalWeightByCostCenter = CalculateTotalWeightPerCostCenter(dtRewashItems);


            // Get clean shipping data
            DataTable dtCleanShipping = GetCleanShippingData();
            AddComparisonColumn(dtCleanShipping, dtTotalWeightByCostCenter);

            // Prepare dataset for the report
            DataSet dsDiscardItemList = new DataSet();
            dsDiscardItemList.Tables.Add(dtRewashItems);
            dsDiscardItemList.Tables.Add(dtCleanShipping);

            // Open report viewer
            this.OpenReportViewer(Enums.ReportNameEnum.RewashLinenItemsReport, dsDiscardItemList);
        }

        private DataTable GetRewashItemsReportData()
        {
            return BL.DiscardLinen.GetRewashItemsReportDataByType(
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue),
                this.fromDate.Date,
                this.toDate.Date,
                (int)this.rewashEnum);
        }

        private void AddRewashTypeColumn(DataTable dt)
        {
            if (dt == null || !dt.Columns.Contains("RewashTypeId"))
                return;

            dt.Columns.Add("RewashType");

            foreach (DataRow dr in dt.Rows)
            {
                int rewashTypeValue;
                if (int.TryParse(dr["RewashTypeId"].ToString(), out rewashTypeValue) &&
                    Enum.IsDefined(typeof(OtherLinenTypeEnum), rewashTypeValue))
                {
                    dr["RewashType"] = ((OtherLinenTypeEnum)rewashTypeValue).ToString();
                }
            }
        }


        private void AddNetWeightColumn(DataTable dt)
        {
            if (dt == null)
                return;

            // Add column only if it doesn't exist
            if (!dt.Columns.Contains("NetWeight"))
                dt.Columns.Add("NetWeight", typeof(decimal));

            foreach (DataRow dr in dt.Rows)
            {
                // Ensure values are not DBNull before conversion
                if (dr["LinenItemId"] == DBNull.Value || dr["Quantity"] == DBNull.Value)
                    continue;

                int linenItemId = Convert.ToInt32(dr["LinenItemId"]);
                int qty = Convert.ToInt32(dr["Quantity"]);

                decimal acpwValue = BL.LinenItem.GetLinenItemACPWFromLinenId(linenItemId);
                string linenCategory = BL.LinenItem.GetLinenItemCategoryFromLinenId(linenItemId);

                decimal weight = this.CalculateWeight(acpwValue, qty);

                dr["NetWeight"] = weight;
            }
        }

        private DataTable CalculateTotalWeightPerCostCenter(DataTable dt)
        {
            if (dt == null || !dt.Columns.Contains("NetWeight") || !dt.Columns.Contains("Division"))
                return null;

            // Create a dictionary to store total weight per CostCenter
            Dictionary<string, decimal> costCenterTotals = new Dictionary<string, decimal>();

            // Loop through each row in the DataTable
            foreach (DataRow dr in dt.Rows)
            {
                string costCenter = dr["Division"].ToString();
                decimal weight = 0;

                if (!string.IsNullOrEmpty(costCenter) && decimal.TryParse(dr["NetWeight"].ToString(), out weight))
                {
                    if (costCenterTotals.ContainsKey(costCenter))
                        costCenterTotals[costCenter] += weight;
                    else
                        costCenterTotals[costCenter] = weight;
                }
            }

            // Create a new DataTable to store the pivoted result
            DataTable pivotTable = new DataTable();
            pivotTable.Columns.Add("Total Weight");

            // Add CostCenter columns dynamically
            foreach (string costCenter in costCenterTotals.Keys)
            {
                pivotTable.Columns.Add(costCenter, typeof(decimal));
            }

            // Add a single row with total weights
            DataRow row = pivotTable.NewRow();
            row["Total Weight"] = "Total"; // Label for row
            foreach (KeyValuePair<string, decimal> costCenter in costCenterTotals)
            {
                row[costCenter.Key] = costCenter.Value;
            }
            pivotTable.Rows.Add(row);

            return pivotTable;
        }

        private decimal CalculateTotalWeight(DataTable dt)
        {
            decimal totalWeight = 0;

            if (dt == null || !dt.Columns.Contains("NetWeight"))
                return totalWeight;

            foreach (DataRow dr in dt.Rows)
            {
                decimal weight;
                if (decimal.TryParse(dr["NetWeight"].ToString(), out weight))
                {
                    totalWeight += weight;
                }
            }
            return totalWeight;
        }

        private DataTable GetCleanShippingData()
        {
            DataTable dt = BL.Common.GetCostCenterWiseCleanShippingData(
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue),
                this.fromDate.Date,
                this.toDate.Date);

            //dt.Columns.Add("ComparisionColumn", typeof(decimal));

            return dt;
        }

        private void AddComparisonColumn(DataTable dtCleanShipping, DataTable dtWeightByCostCenter)
        {
            if (dtCleanShipping == null || dtWeightByCostCenter == null)
                return;

            // Ensure Comparison Column Exists
            if (!dtCleanShipping.Columns.Contains("ComparisonColumn"))
            {
                dtCleanShipping.Columns.Add("ComparisonColumn", typeof(decimal));
            }

            // Create a dictionary for quick lookup of total weight per cost center
            Dictionary<string, decimal> weightByCostCenter = new Dictionary<string, decimal>();

            foreach (DataColumn col in dtWeightByCostCenter.Columns)
            {
                if (col.ColumnName != "Total Weight") // Avoid the label column
                {
                    decimal weight;
                    if (decimal.TryParse(dtWeightByCostCenter.Rows[0][col].ToString(), out weight))
                    {
                        weightByCostCenter[col.ColumnName] = weight;
                    }
                }
            }

            // Update Comparison Column in dtCleanShipping
            foreach (DataRow dr in dtCleanShipping.Rows)
            {
                decimal netWeight;
                string division = dr["Division"].ToString().Trim();

                if (!decimal.TryParse(dr["NetWt"].ToString(), out netWeight) || netWeight <= 0)
                {
                    dr["ComparisonColumn"] = 0;
                    continue;
                }

                if (weightByCostCenter.ContainsKey(division))
                {
                    decimal totalWeight = weightByCostCenter[division];
                    dr["ComparisonColumn"] = Math.Round((totalWeight / netWeight) * 100, 2);
                }
                else
                {
                    dr["ComparisonColumn"] = 0;
                }
            }
        }

        //private void btnOK_Click(object sender, EventArgs e)
        //{
        //    if (validateData())
        //    {
        //        this.SetValues();


        //        DataTable dt = new DataTable();
               
        //        dt = BL.DiscardLinen.GetRewashItemsReportDataByType(VC.ToInt32(this.cboCustomer.SelectedValue), VC.ToInt32(this.cboDivision.SelectedValue), this.fromDate, this.toDate, (int)this.rewashEnum);

        //        dt.Columns.Add("RewashType");
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            int rewashTypeValue;
        //            if (int.TryParse(dr["RewashTypeId"].ToString(), out rewashTypeValue))
        //            {
        //                // Convert integer value to enum and then to string
        //                if (Enum.IsDefined(typeof(OtherLinenTypeEnum), rewashTypeValue))
        //                {
        //                    dr["RewashType"] = ((OtherLinenTypeEnum)rewashTypeValue).ToString();
        //                }
        //            }
        //        }

        //        decimal totalWeight = 0;
        //        // Sum up total weight
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            decimal weight;
        //            if (decimal.TryParse(dr["NetWeight"].ToString(), out weight))
        //            {
        //                totalWeight += weight;
        //            }
        //        }

        //        DataTable dtCleanShipping = BL.Common.GetCostCenterWiseCleanShippingData(VC.ToInt32(this.cboCustomer.SelectedValue), VC.ToInt32(this.cboDivision.SelectedValue), this.fromDate, this.toDate);

        //        // Add new column for comparison
        //        dtCleanShipping.Columns.Add("NetWt");
        //        dtCleanShipping.Columns.Add("ComparisionColumn", typeof(decimal));

        //        foreach (DataRow dr in dtCleanShipping.Rows)
        //        {
        //            decimal netWeight;
        //            int linenItemId = Convert.ToInt32(dr["LinenItemId"]);
        //            int qty = Convert.ToInt32(dr["Quantity"]);

        //            decimal acpwValue = BL.LinenItem.GetLinenItemACPWFromLinenId(linenItemId);
        //            string linenCategory = BL.LinenItem.GetLinenItemCategoryFromLinenId(linenItemId);

        //            // Calculate weight
        //            int weight = this.CalculateWeight(acpwValue, qty);

        //            if (decimal.TryParse(dr["NetWt"].ToString(), out netWeight) && netWeight > 0)
        //            {
        //                if (dr["Division"].ToString().Trim() == this.cboDivision.Text.Trim())
        //                {



        //                    decimal divisionWeight = totalWeight; // Extract weight
        //                    decimal comparisionPercentage = Math.Round((divisionWeight / netWeight) * 100, 2);
        //                    dr["ComparisionColumn"] = comparisionPercentage;
        //                }
        //                else
        //                {
        //                    dr["ComparisionColumn"] = 0;
        //                }
        //            }
        //            else
        //            {
        //                dr["ComparisionColumn"] = 0; // Default to 0 if `NetWt` is invalid or zero
        //            }
        //        }

        //        DataSet dsDiscardItemList = new System.Data.DataSet();
        //        dsDiscardItemList.Tables.Add(dt);
        //        dsDiscardItemList.Tables.Add(dtCleanShipping);

               
        //        this.OpenReportViewer(Enums.ReportNameEnum.RewashLinenItemsReport
        //                , dsDiscardItemList);

        //    }
        //}

        private int CalculateWeight(decimal acpw, int qty)
        {
            return Convert.ToInt32(acpw * qty);
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.CustomerID = 0;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            //objReportViewerForm.TopMost = true;          gb m
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CostCenter", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromdate", VC.ToString(this.fromDate.Date.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.toDate.Date.ToString("MM/dd/yyyy"))));

            string reportTitle =string.Empty;
            if (this.rewashEnum == OtherLinenTypeEnum.MissFold)
            {
                reportTitle = "Rewash-Misfolds/Wrinkles Linen Items Report";
            }
            else
            {
                reportTitle = "Rewash-Stain Linen Items Report";
            }

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "reportTitle", VC.ToString(reportTitle)));

            // Return report parametes list
            return this.objReportParameterList;
        }


        private bool validateData()
        {

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return false;
            }


            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select customer");
                return false;
            }

            return true;
        }

        private void rdoMisfolds_CheckedChanged(object sender, EventArgs e)
        {

        }

    }
}
