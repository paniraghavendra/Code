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
    public partial class InvoiceNewAvendraForm : Form
    {
        DateTime dtFromDate;
        DateTime dtToDate;
        string invoiceNumber = string.Empty;
        string invoiceNumberStringReport = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;


        public InvoiceNewAvendraForm()
        {
            InitializeComponent();
        }

        public InvoiceNewAvendraForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);
            //this.Text = menuname;
        }

        private void InvoiceNewAvendraForm_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.All, 0);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DateTime fromMonthYear = dtpFromDate.Value;
            //DateTime toMonthYear = dtpToDate.Value;


            this.dtFromDate = new DateTime(fromMonthYear.Year, fromMonthYear.Month, 1, 5, 0, 0);

            // Handle December (Month = 12) correctly by adjusting year and month
            this.dtToDate = fromMonthYear.Month == 12
                ? new DateTime(fromMonthYear.Year + 1, 1, 1, 5, 0, 0) // Transition to January of the next year
                : new DateTime(fromMonthYear.Year, fromMonthYear.Month + 1, 1, 5, 0, 0); // Next month in the same year

            if (this.dtFromDate > this.dtToDate)
            {
                MessageBox.Show("From date cannot be greater than to date.");
                return;
            }

            //// Validate customer and division selection
            //if (this.cboCustomer.SelectedIndex == 0)
            //{
            //    MessageBox.Show("Please select a customer.");
            //    return;
            //}

            //if (this.cboDivision.SelectedIndex == 0)
            //{
            //    MessageBox.Show("Please select a cost center.");
            //    return;
            //}

            DataTable dt = GetReportData();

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

            // BL.Invoice.UpdateInvoiceValuesinHeader(invoiceNumber);

            if (dt != null)
            {
                DataSet dsInvoiceDate = new DataSet();
                dsInvoiceDate.Tables.Add(dt);

                this.OpenReportViewer(ReportNameEnum.BillingAvendra, dsInvoiceDate);
            }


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



        private DataTable GetReportData()
        {
            return GenerateAvendraReport();
            
        }

        private DataTable GenerateAvendraReport()
        {
            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
        VC.ToInt32(this.cboCustomer.SelectedValue),
        VC.ToInt32(this.cboDivision.SelectedValue),
        this.dtFromDate,
        this.dtToDate);

           if (dt == null || dt.Rows.Count == 0)
        return new DataTable();

    // Define the grouped table structure
    DataTable groupedTable = new DataTable();
    groupedTable.Columns.Add("SrNo", typeof(int));
    groupedTable.Columns.Add("LinenItemCategoryID", typeof(int));
    groupedTable.Columns.Add("LinenItemCategory", typeof(string));
    groupedTable.Columns.Add("TotalWeight", typeof(object)); // To handle "-" values
    groupedTable.Columns.Add("TotalCost", typeof(object)); // To handle "-" values

    // Group and aggregate data
    var groupedData = dt.AsEnumerable()
        .GroupBy(row => new
        {
            LinenItemCategoryID = row.Field<int>("LinenItemCategoryID"),
            LinenItemCategory = row.Field<string>("LinenItemCategory")
        })
        .Select(g => new
        {
            g.Key.LinenItemCategoryID,
            g.Key.LinenItemCategory,
            TotalWeight = g.Where(row => row.Field<byte>("BillingMethod") == 0)
                           .Sum(row => row.Field<decimal?>("NetWeight") ?? 0), // Handles nullable
            TotalCount = g.Where(row => row.Field<byte>("BillingMethod") == 1)
                          .Sum(row => row.Field<int?>("Quanity") ?? 0), // Handles nullable
            TotalCostForWeightBilled = g.Where(row => row.Field<byte>("BillingMethod") == 0)
                                        .Sum(row => 
                                        {
                                            decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                                                row.Field<int>("CustomerID"),
                                                row.Field<int>("CustomerDivisionID"),
                                                row.Field<int>("LinenItemID"));
                                            decimal weight = row.Field<decimal?>("NetWeight") ?? 0;
                                            return weight * unitCost; // Safe multiplication
                                        }),
            TotalCostForQtyBilled = g.Where(row => row.Field<byte>("BillingMethod") == 1)
                                     .Sum(row => 
                                     {
                                         decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                                             row.Field<int>("CustomerID"),
                                             row.Field<int>("CustomerDivisionID"),
                                             row.Field<int>("LinenItemID"));
                                         int quantity = row.Field<int?>("Quanity") ?? 0;
                                         return quantity * unitCost; // Safe multiplication
                                     })
        });

    // Populate the grouped table
    int serialNumber = 1;
    foreach (var item in groupedData)
    {
        // Debugging: Log intermediate values
        //Console.WriteLine("Category: {item.LinenItemCategory}, TotalWeight: {item.TotalWeight}, TotalCount: {item.TotalCount}");
        //Console.WriteLine("CostForWeight: {item.TotalCostForWeightBilled}, CostForQty: {item.TotalCostForQtyBilled}");

        // Calculate total weight plus count
        decimal totalWeightPlusCount = item.TotalWeight + item.TotalCount;
        object totalNetWeight = totalWeightPlusCount == 0 ? "-" : totalWeightPlusCount.ToString("N0");

        // Calculate total cost
        decimal totalCostValue = item.TotalCostForWeightBilled + item.TotalCostForQtyBilled;
        object totalCost = totalCostValue == 0 ? "-" : totalCostValue.ToString("N2");

        groupedTable.Rows.Add(
            serialNumber++,
            item.LinenItemCategoryID,
            item.LinenItemCategory,
            totalNetWeight,
            totalCost
        );
    }

    return groupedTable;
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

            //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            //    "InvoiceNumber", this.invoiceNumberStringReport));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerDivision", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromDate", VC.ToString(this.dtFromDate.ToString("MM/dd/yyyy HH:mm"))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.dtToDate.ToString("MM/dd/yyyy HH:mm"))));
            //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            //    "InvoiceDate", VC.ToString(DateTime.Now.ToString("MM/dd/yyyy HH:mm"))));
            // Return report parametes list
            return this.objReportParameterList;
        }

    }
}
