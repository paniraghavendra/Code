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

namespace TenderCareSystem.Forms
{
    public partial class BillingDeliveryFeeSelectionForm : Form
    {
        private DateTime fromDate;
        private DateTime toDate;
        private string caption = string.Empty;
        private ReportNameEnum reportName;
        DateTime dtFromDate;
        DateTime dtToDate;
        string invoiceNumber = string.Empty;
        string invoiceNumberStringReport = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public BillingDeliveryFeeSelectionForm()
        {
            InitializeComponent();
        }

        public BillingDeliveryFeeSelectionForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);
        }


        private void BillingDeliveryFeeSelectionForm_Load(object sender, EventArgs e)
        {

            this.cboFromDateTimeHrs.SelectedIndex = 5;
            this.cboFromDateTimeMins.SelectedIndex = 0;
            this.cboTodateHrs.SelectedIndex = 5;
            this.cboTodateMins.SelectedIndex = 0;
            this.dtpToDate.Value = DateTime.Now.AddDays(+1);

            this.dtpFromDate.Value = DateTime.Now;

            if (DateTime.Now.Hour < 5)
            {
                this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
                this.dtpToDate.Value = DateTime.Now;
            }

            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.All, 0);


            if (Properties.Settings.Default.FromDate >= dtpFromDate.MinDate &&
              Properties.Settings.Default.FromDate <= dtpFromDate.MaxDate)
            {
                dtpFromDate.Value = Properties.Settings.Default.FromDate;
            }
            else
            {
                dtpFromDate.Value = DateTime.Now; // Assign a fallback value
            }

            // Validate and assign ToDate
            if (Properties.Settings.Default.ToDate >= dtpToDate.MinDate &&
                Properties.Settings.Default.ToDate <= dtpToDate.MaxDate)
            {
                dtpToDate.Value = Properties.Settings.Default.ToDate;
            }
            else
            {
                dtpToDate.Value = DateTime.Now; // Assign a fallback value
            }

            if (Properties.Settings.Default.CustomerId > 0)
            {
                cboCustomer.SelectedIndex = Properties.Settings.Default.CustomerId;
            }
            if (Properties.Settings.Default.CostCenterId > 0)
            {
                cboDivision.SelectedIndex = Properties.Settings.Default.CostCenterId;
            }
           
        }

        private DataTable GenerateSectionBDeliveriesReport()
        {
            DataTable dt = BL.Invoice.GetBiilingSectionBReport(
                this.dtFromDate,
                this.dtToDate,
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue)
            );

            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Define the output table structure
            DataTable outputTable = new DataTable();
            outputTable.Columns.Add("DelDate", typeof(string));
            outputTable.Columns.Add("DelTime", typeof(string));
            outputTable.Columns.Add("Day", typeof(string));
            outputTable.Columns.Add("DeliveryManifest", typeof(string));
            outputTable.Columns.Add("CartQty", typeof(object)); // Supports "-" replacement
            outputTable.Columns.Add("BagQty", typeof(object)); // Supports "-" replacement
            outputTable.Columns.Add("DetailCPounds", typeof(decimal));
            outputTable.Columns.Add("DetailDQty", typeof(object)); // Supports "-" replacement
            outputTable.Columns.Add("DetailACost", typeof(decimal)); // TotalCost column
            outputTable.Columns.Add("DeliveryFee", typeof(decimal));
            outputTable.Columns.Add("Driver", typeof(string));
            outputTable.Columns.Add("Division", typeof(string));

            // Group data by date, time, day, and manifest number
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => new
                {
                    Date = row.Field<string>("DelDate"),
                    Time = row.Field<string>("DelTime"),
                    Day = row.Field<string>("Day"),
                    ManifestNumber = row.Field<string>("DeliveryManifest"),
                    DeliveryFee = row.Field<decimal?>("DeliveryFee") ?? 0, // Handle null values by replacing with 0
                    Driver = row.Field<string>("Driver"),
                    Divison = row.Field<string>("Division")
                });

            foreach (var group in groupedData)
            {
                // Calculate aggregated values
                int cartsQty = group.Count(row => row.Field<int>("CartID") > 0); // Count carts
                int bagsQty = group.Count(row => row.Field<int>("CartID") < 0); // Count bags
                decimal detailCPounds = group
                    .Where(row => row.Field<byte>("BillingMethod") == 0)
                    .Sum(row => row.Field<decimal>("NetWeight")); // Total weight
                int detailDQuantity = group
                    .Where(row => row.Field<byte>("BillingMethod") == 1)
                    .Sum(row => row.Field<int>("Quanity")); // Total quantity


                decimal totalCostWeight = group
                 .Where(row => row.Field<byte>("BillingMethod") == 0)
                 .Sum(row =>
                 {
                     decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                         row.Field<int>("CustomerID"),
                         row.Field<int>("CustomerDivisionID"),
                         row.Field<int>("LinenItemID"));
                     return row.Field<decimal>("NetWeight") * unitCost;
                 });

                decimal totalCostQty = group
                    .Where(row => row.Field<byte>("BillingMethod") == 1)
                    .Sum(row =>
                    {
                        decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                            row.Field<int>("CustomerID"),
                            row.Field<int>("CustomerDivisionID"),
                            row.Field<int>("LinenItemID"));
                        return row.Field<int>("Quanity") * unitCost;
                    });

                decimal totalCost = totalCostWeight + totalCostQty;


                // Replace 0 values with "-"
                object cartsQtyDisplay = cartsQty == 0 ? (object)"-" : cartsQty;
                object bagsQtyDisplay = bagsQty == 0 ? (object)"-" : bagsQty;
                object detailDQuantityDisplay = detailDQuantity == 0 ? (object)"-" : detailDQuantity;

                // Convert Day to uppercase
                string dayDisplay = group.Key.Day.ToUpper(); // Uppercase the day

                // Add row to the output table
                outputTable.Rows.Add(
                    group.Key.Date,
                    group.Key.Time,
                    dayDisplay, // Use the uppercase Day value
                    group.Key.ManifestNumber,
                    cartsQtyDisplay,
                    bagsQtyDisplay,
                    detailCPounds,
                    detailDQuantityDisplay,
                    totalCost,
                    group.Key.DeliveryFee,
                    group.Key.Driver,
                    group.Key.Divison
                );
            }

            return outputTable;
        }

        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;


        }

        private void btnShow_Click(object sender, EventArgs e)
        {

            this.SetValues();

            // Validate date range
            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date cannot be greater than to date.");
                return;
            }

            try
            {

                string dtFromDateTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00";
                string dtToDateTime = cboTodateHrs.Text + ":" + cboTodateMins.Text + ":00";

                this.dtFromDate = Convert.ToDateTime(this.dtpFromDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));
                this.dtToDate = Convert.ToDateTime(this.dtpToDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));

                this.dtFromDate = this.dtFromDate.Add(TimeSpan.Parse(dtFromDateTime));
                this.dtToDate = this.dtToDate.Add(TimeSpan.Parse(dtToDateTime));

                string reportname = this.reportName.ToString();
                this.reportName = ReportNameEnum.BillingSectionBDeliveries;
                DataTable dt = GenerateSectionBDeliveriesReport();

                SetGrid(dt);

                //this.dgvData.DataSource = dt;


                // DataTable dtCombinedData = GetCombinedDataForReport();
                // Fetch data and open report
                //DataTable dt = GetReportData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            //invoiceNumber = Convert.ToString(BL.Invoice.GetInvoiceNumberByCustomerAndCostCenter(
            //    VC.ToInt32(this.cboCustomer.SelectedValue),
            //    VC.ToInt32(this.cboDivision.SelectedValue),
            //    this.dtFromDate,
            //    this.dtToDate));

            //string customerCode = BL.Customer.GetCustomerAbbreviation(VC.ToInt32(this.cboCustomer.SelectedValue));
            //string CostCenter = string.Empty;

            //// CostCenter logic
            //switch (VC.ToInt32(this.cboDivision.SelectedValue))
            //{
            //    case 1: CostCenter = "R"; break;
            //    case 2: CostCenter = "F"; break;
            //    case 3: CostCenter = "S"; break;
            //    default: CostCenter = "Unknown"; break;
            //}

            //// Build the invoice number string (fixed the escape character issue)
            //this.invoiceNumberStringReport = DateTime.Now.ToString("yyyyMMdd") + customerCode + "\\" + CostCenter + invoiceNumber;

            //// Update invoice header values
            //UpdateInvoiceValuesinHeader(invoiceNumber);

            //// BL.Invoice.UpdateInvoiceValuesinHeader(invoiceNumber);

            //if (dt != null)
            //{
            //    DataSet dsInvoiceDate = new DataSet();
            //    dsInvoiceDate.Tables.Add(dt);

            //    this.OpenReportViewer(this.reportName, dsInvoiceDate);
            //}
        }


        private void SetGrid(DataTable dt)
        {

            dgvData.Rows.Clear();
                       
            foreach (DataRow dtRow in dt.Rows)
            {

                this.dgvData.Rows.Add();
                DataGridViewRow dgvRow = this.dgvData.Rows[this.dgvData.Rows.Count - 1];

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["DeliveryManifest"])))
                {
                    dgvRow.Cells["DeliveryManifest"].Value = dtRow["DeliveryManifest"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["DelDate"])))
                {
                    dgvRow.Cells["Date"].Value = dtRow["DelDate"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["DelTime"])))
                {
                    dgvRow.Cells["Time"].Value = dtRow["DelTime"];
                }

                string Day = dtRow["Day"].ToString();
                Day = Day.Substring(0, 3);

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Day"])))
                {
                    dgvRow.Cells["Day"].Value = Day;
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["Day"])))
                {
                    dgvRow.Cells["Day"].Value = Day;
                }
                if (!string.IsNullOrEmpty(VC.ToString(dtRow["CartQty"])))
                {
                    dgvRow.Cells["CartQty"].Value = dtRow["CartQty"];
                }
                if (!string.IsNullOrEmpty(VC.ToString(dtRow["BagQty"])))
                {
                    dgvRow.Cells["BagQty"].Value = dtRow["BagQty"];
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["DetailACost"])))
                {
                    decimal detailACost = Convert.ToDecimal(dtRow["DetailACost"]);
                    dgvRow.Cells["CostSummary"].Value = detailACost.ToString("N2"); // Format with thousand separator and 2 decimal places
                }
                else
                {
                    dgvRow.Cells["CostSummary"].Value = "0.00"; // Default value
                }

                if (!string.IsNullOrEmpty(VC.ToString(dtRow["DeliveryFee"])))
                {
                    decimal deliveryFee = Convert.ToDecimal(dtRow["DeliveryFee"].ToString());
                    if (deliveryFee > 0)
                    {
                        dgvRow.Cells["DeliveryFee"].Value = true;
                    }
                    else
                    {
                        dgvRow.Cells["DeliveryFee"].Value = false;
                    }

                }


                dgvRow.Cells["Driver"].Value = dtRow["Driver"].ToString();
                dgvRow.Cells["Division"].Value = dtRow["Division"].ToString();

            }


            dgvData.Columns["CartQty"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvData.Columns["BagQty"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvData.Columns["CostSummary"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;


            dgvData.Columns["CartQty"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvData.Columns["BagQty"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvData.Columns["CostSummary"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;


           


        }


        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            //objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "InvoiceNumber", this.invoiceNumberStringReport));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerDivision", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromDate", VC.ToString(this.dtFromDate.ToString("MM/dd/yyyy HH:mm"))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.dtToDate.ToString("MM/dd/yyyy HH:mm"))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "InvoiceDate", VC.ToString(DateTime.Now.ToString("MM/dd/yyyy HH:mm"))));
            // Return report parametes list
            return this.objReportParameterList;
        }

        private void UpdateInvoiceValuesinHeader(string invoiceNumber)
        {

            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
              VC.ToInt32(this.cboCustomer.SelectedValue),
              VC.ToInt32(this.cboDivision.SelectedValue),
              this.dtFromDate,
              this.dtToDate);


            // Calculate total net weight (no BillingMethod condition)
            decimal totalNetWeight = dt.AsEnumerable()
                .Sum(row => row.Field<decimal>("NetWeight"));

            // Calculate total cost considering BillingMethod
            decimal totalCost = dt.AsEnumerable()
                .Sum(row =>
                {
                    decimal unitCostInDollar = BL.Invoice.GetUnitCostInDollarForBilling(
                        row.Field<int>("CustomerID"),
                        row.Field<int>("CustomerDivisionID"),
                        row.Field<int>("LinenItemID"));

                    decimal weightOrQuantity = row.Field<byte>("BillingMethod") == 0 ?
                                               row.Field<decimal>("NetWeight") :
                                               Convert.ToDecimal(row.Field<int>("Quanity"));

                    return unitCostInDollar * weightOrQuantity;
                });

            // Create a DataTable to store these single aggregated values
            DataTable resultTable = new DataTable();
            resultTable.Columns.Add("TotalNetWeight", typeof(decimal));
            resultTable.Columns.Add("TotalCost", typeof(decimal));

            // Add a single row with the aggregated totals
            resultTable.Rows.Add(totalNetWeight, totalCost);

            var usageDates = GetUsageDates();

            BL.Invoice.UpdateInvoiceValuesInHeader(invoiceNumber, totalNetWeight, totalCost, usageDates.Item1, usageDates.Item2);


        }

        public static Tuple<DateTime, DateTime> GetUsageDates()
        {
            // Use the current date as the invoice date
            DateTime invoiceDate = DateTime.Now;

            // Get the last day of the current month
            DateTime lastDayOfMonth = new DateTime(invoiceDate.Year, invoiceDate.Month, DateTime.DaysInMonth(invoiceDate.Year, invoiceDate.Month));

            // Get the Monday and Sunday of the week containing the invoice date
            DateTime weekStart = invoiceDate.AddDays(-(int)invoiceDate.DayOfWeek + (int)DayOfWeek.Monday);
            DateTime weekEnd = weekStart.AddDays(6);

            // If the week spans the end of the month and it's not a Sunday
            if (lastDayOfMonth.DayOfWeek != DayOfWeek.Sunday && invoiceDate > lastDayOfMonth.AddDays(-6))
            {
                if (invoiceDate <= lastDayOfMonth)
                {
                    // Part of the week in the old month
                    return Tuple.Create(weekStart, lastDayOfMonth);
                }
                else
                {
                    // Part of the week in the new month
                    return Tuple.Create(lastDayOfMonth.AddDays(1), weekEnd);
                }
            }

            // Normal week
            return Tuple.Create(weekStart, weekEnd);
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            UpdateDeliveryFee();

            MessageBox.Show("Delivery updated successfully");

            this.dgvData.Rows.Clear();
        }

        private void UpdateDeliveryFee()
        {
            foreach (DataGridViewRow dr in dgvData.Rows)
            {
                // Skip the new row (commonly the last blank row in DataGridView)
                if (dr.IsNewRow) continue;

                // Get the ManifestNumber from the DeliveryManifest column
                object manifestValue = dr.Cells["DeliveryManifest"].Value;
                if (manifestValue == null || string.IsNullOrWhiteSpace(manifestValue.ToString()))
                {
                    continue; // Skip rows with no manifest number
                }
                string ManifestNumber = manifestValue.ToString();

                // Get the value of the DeliveryFee checkbox column
                bool isDeliveryFeeChecked = Convert.ToBoolean(dr.Cells["DeliveryFee"].Value);

                // If the checkbox is checked, update the delivery fee
                if (isDeliveryFeeChecked)
                {
                    decimal deliveryFee = 70; // Static delivery fee
                    BL.Manifest.UpdateDeliveryFeeByManifestNumber(ManifestNumber, deliveryFee);
                }
                else
                {
                    decimal deliveryFee = 0; // Static delivery fee
                    BL.Manifest.UpdateDeliveryFeeByManifestNumber(ManifestNumber, deliveryFee);
                }
            }

        }

        private void BillingDeliveryFeeSelectionForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.FromDate = dtpFromDate.Value;
            Properties.Settings.Default.ToDate = dtpToDate.Value;
            if (this.cboCustomer.SelectedIndex > 0)
            {
                Properties.Settings.Default.CustomerId = cboCustomer.SelectedIndex;
            }
            if (this.cboDivision.SelectedIndex > 0)
            {
                Properties.Settings.Default.CostCenterId = cboDivision.SelectedIndex;
            }

            // Save the settings
            Properties.Settings.Default.Save();
        }

        private void customLabel2_Click(object sender, EventArgs e)
        {

        }
    }
}
