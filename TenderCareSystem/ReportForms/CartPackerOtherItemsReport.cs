using Microsoft.Reporting.WinForms;
using System;
using System.Collections;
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
    public partial class CartPackerOtherItemsReport : Form
    {
        private string customerName = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        DateTime FromDate;
        DateTime ToDate;
        int custID = 0;
        int categoryId = 0;
        int totalCartCount = 0;
        decimal totalCartsWeight = 0;

        public CartPackerOtherItemsReport()
        {
            InitializeComponent();
        }

        public CartPackerOtherItemsReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }
        private void CartPackerOtherItemsReport_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }
        private void formLoad()
        {
            this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            this.cboCategory.SelectedIndex = 0;
        }

        private bool ValidateSelection()
        {
            bool flag = true;

            this.FromDate = this.dtpFromDate.Value.Date;
            this.ToDate = this.dtpToDate.Value.Date;



            // Validate date range
            if (this.FromDate > this.ToDate)
            {
                MessageBox.Show("From date must be before or equal to To date.", "Date Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                flag = false;
            }
            if (!(this.cboCustomer.SelectedIndex > 0))
            {
                Common.ShowMessage("Please select Customer");
                this.cboCustomer.Select();
                flag = false;
            }
            if (!(this.cboCategory.SelectedIndex > 0))
            {
                Common.ShowMessage("Please select Category");
                this.cboCategory.Select();
                flag = false;
            }

            return flag;
        }

        private void ShowReportData()
        {
            this.totalCartCount = 0;
            this.totalCartsWeight = 0;
            DataTable dtReportData = new DataTable();

            if (dtReportData != null)
            {
                dtReportData.Columns.Add("CustomerId");
                dtReportData.Columns.Add("CustomerDivisionID");
                dtReportData.Columns.Add("Category");
                dtReportData.Columns.Add("Quantity");
                dtReportData.Columns.Add("Weight");
                dtReportData.Columns.Add("Details");
                dtReportData.Columns.Add("CustomerName");
                dtReportData.Columns.Add("CostCenter");
                dtReportData.Columns.Add("Date");
                dtReportData.Columns.Add("Item");
                dtReportData.Columns.Add("OutgoingCleanNumber");
                dtReportData.Columns.Add("HumanReadableCartID");
            }

            //DataTable dt = BL.IncomingSoil.GetAllSoilReceivingOtherItems(Convert.ToDateTime(this.dtpFromDate.ToString()),Convert.ToDateTime(this.dtpToDate.ToString()),Convert.ToInt32(this.cboCustomer.SelectedValue.ToString()));

            this.custID = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.customerName = this.cboCustomer.Text.Trim();


            if (VC.ToInt32(this.cboCategory.SelectedIndex) == 1)
            {
                this.categoryId = 6;
            }
            else if (VC.ToInt32(this.cboCategory.SelectedIndex) == 2)
            {
                this.categoryId = 7;
            }
            else if (VC.ToInt32(this.cboCategory.SelectedIndex) == 3)
            {
                this.categoryId = 8;
            }

            else if (VC.ToInt32(this.cboCategory.SelectedIndex) == 4)
            {
                this.categoryId = 9;
            }

            //this.categoryId = VC.ToInt32(this.cboCategory.SelectedValue);

            //DataTable dt = BL.IncomingSoil.GetCartPackerOtherItemsReport(this.custID, this.categoryId, this.FromDate, this.ToDate);

            //foreach (DataRow drDt in dt.Rows)
            //{

            //    DataRow dr = dtReportData.NewRow();
            //    dr["CustomerId"] = drDt["CustomerID"].ToString();
            //    dr["CustomerDivisionID"] = drDt["CustomerDivisionID"].ToString();
            //    dr["Category"] = drDt["Category"].ToString();
            //    dr["Quantity"] = drDt["Quanity"].ToString();
            //    dr["Weight"] = drDt["NetWeight"].ToString();
            //    dr["Details"] = drDt["DiscardDescription"].ToString();
            //    dr["CustomerName"] = drDt["DeliverToName"].ToString();
            //    dr["CostCenter"] = drDt["CostCenter"].ToString();
            //    dr["Date"] = Convert.ToDateTime(drDt["DatetimeProcessed"].ToString()).Date.ToShortDateString();
            //    dr["Item"] = drDt["LinenItem"].ToString();
            //    dr["OutgoingCleanNumber"] = drDt["OutgoingCleanNumber"].ToString();
            //    dr["HumanReadableCartID"] = drDt["HumanReadableCartID"].ToString();
            //    dtReportData.Rows.Add(dr);
            //    this.totalCartCount = this.totalCartCount + Convert.ToInt32(drDt["Quanity"].ToString());
            //    this.totalCartsWeight = this.totalCartsWeight + Convert.ToDecimal(drDt["NetWeight"].ToString());

            //}

            // Use Hashtable instead of Dictionary for older C# versions
            DataTable dt = BL.IncomingSoil.GetCartPackerOtherItemsReport(this.custID, this.categoryId, this.FromDate, this.ToDate);
            Hashtable costCenterTotals = new Hashtable();

            foreach (DataRow drDt in dt.Rows)
            {
                DataRow dr = dtReportData.NewRow();
                dr["CustomerId"] = drDt["CustomerID"].ToString();
                dr["CustomerDivisionID"] = drDt["CustomerDivisionID"].ToString();
                dr["Category"] = drDt["Category"].ToString();
                dr["Quantity"] = drDt["Quanity"].ToString();
                dr["Weight"] = drDt["NetWeight"].ToString();
                dr["Details"] = drDt["DiscardDescription"].ToString();
                dr["CustomerName"] = drDt["DeliverToName"].ToString();
                dr["CostCenter"] = drDt["CostCenter"].ToString();
                dr["Date"] = Convert.ToDateTime(drDt["DatetimeProcessed"].ToString()).Date.ToShortDateString();
                dr["Item"] = drDt["LinenItem"].ToString();
                dr["OutgoingCleanNumber"] = drDt["OutgoingCleanNumber"].ToString();
                dr["HumanReadableCartID"] = drDt["HumanReadableCartID"].ToString();
                dtReportData.Rows.Add(dr);

                int quantity = Convert.ToInt32(drDt["Quanity"]);
                decimal weight = Convert.ToDecimal(drDt["NetWeight"]);
                string costCenter = drDt["CostCenter"].ToString();

                // Update overall totals
                this.totalCartCount += quantity;
                this.totalCartsWeight += weight;

                // Check if cost center already exists in Hashtable
                if (costCenterTotals.ContainsKey(costCenter))
                {
                    object[] values = (object[])costCenterTotals[costCenter];
                    values[0] = (int)values[0] + quantity;
                    values[1] = (decimal)values[1] + weight;
                    costCenterTotals[costCenter] = values;
                }
                else
                {
                    costCenterTotals[costCenter] = new object[] { quantity, weight };
                }
            }

            // Display cost center-wise totals
            foreach (DictionaryEntry entry in costCenterTotals)
            {
                object[] values = (object[])entry.Value;
                Console.WriteLine("Cost Center: " + entry.Key + ", Total Quantity: " + values[0] + ", Total Weight: " + values[1]);
            }

            int costCenterId = 0;

            DataTable dtCleanShippingSummary = BL.Common.GetCostCenterWiseCleanShippingData(this.custID, costCenterId, this.FromDate, this.ToDate);

            string comparisionColumnName = "ComparisionColumn";
            dtCleanShippingSummary.Columns.Add(comparisionColumnName);

            foreach (DataRow dr in dtCleanShippingSummary.Rows)
            {
                string division = dr["Division"].ToString();
                decimal netWeight = Convert.ToDecimal(dr["NetWt"]);

                if (costCenterTotals.ContainsKey(division))  // Ensure the cost center exists
                {
                    object[] values = (object[])costCenterTotals[division];
                    decimal divisionWeight = (decimal)values[1]; // Extract weight

                    decimal comparisionPercentage = Math.Round((divisionWeight / netWeight) * 100,2);
                    dr[comparisionColumnName] = comparisionPercentage;
                }
            }

            DataSet dsSoilReceivingOthersReport = new DataSet();
            dsSoilReceivingOthersReport.Tables.Add(dtReportData);

            dsSoilReceivingOthersReport.Tables.Add(dtCleanShippingSummary);

            this.OpenReportViewer(Enums.ReportNameEnum.SoilReceivingOtherItems
                   , dsSoilReceivingOthersReport, 0, 0, 0);
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
      , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.CartPackerotherItemsReport;
                objReportViewerForm.PickUpDate = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters(
                    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                objReportViewerForm.Show();

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private List<ReportParameter> GetReportParameters(
           int cartCount, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();

                //DateTime dt = new DateTime();
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "customer", VC.ToString(this.customerName)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "FromDate", VC.ToString(this.FromDate.Date.ToString("dd/MM/yyyy"))));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "ToDate", VC.ToString(this.ToDate.Date.ToString("dd/MM/yyyy"))));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "totalCarts", VC.ToString(this.totalCartCount)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "totalCartsWeight", VC.ToString(this.totalCartsWeight)));

                //Report title should be based on the type selection

                string reportTitle = string.Empty;
                string comparisionColumn = string.Empty;
                if (this.categoryId == 6)
                {
                    reportTitle = "Cart Packer Guest Property Report";
                    comparisionColumn = "Guest Property vs total";
                }
                else if (this.categoryId == 7)
                {
                    reportTitle = "Cart Packer Hotel Property Report";
                    comparisionColumn = "Hotel Property vs total";
                }
                else if (this.categoryId == 8)
                {
                    reportTitle = "Cart Packer Trash Report";
                    comparisionColumn = "Trash vs total";
                }
                else if (this.categoryId == 9)
                {
                    reportTitle = "Cart Packer Discards Report";
                    comparisionColumn = "Discards vs total";

                }
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "reportTitle", VC.ToString(reportTitle)));

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                     "ComparisionColumnTitle", VC.ToString(comparisionColumn)));


                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateSelection())
                {
                    this.ShowReportData();
                }

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
    }
}
