using System;
using System.Collections.Generic;
using Microsoft.Reporting.WinForms;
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
    public partial class InvoicingNewForm : Form
    {
        #region Global variables declared to store values
        //Global variables declared to store values
        private DateTime fromDate;
        private DateTime toDate;
        private string caption = string.Empty;
        private ReportNameEnum reportName;
        DateTime dtFromDate;
        DateTime dtToDate;
        string invoiceNumber = string.Empty;
        string invoiceNumberStringReport = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        #endregion

        public InvoicingNewForm()
        {
            InitializeComponent();
        }

        public ReportNameEnum ReportName
        {
            set
            {
                this.reportName = value;
            }
            get
            {
                return this.reportName;
            }
        }

        public InvoicingNewForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void InvoicingNewForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            //Loading the cmbobox values
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.Select, 0);

            //By default selection of date and time filter as per Richard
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




            //As per the Menu form name will be set
            switch (this.ReportName)
            {
                case ReportNameEnum.BillingSectionB:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Invoice Detail-C Weight-billed Items");
                    break;
                case ReportNameEnum.BillingSectionC:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Invoice Detail-D Unit-billed Items");
                    break;
                    
                case ReportNameEnum.BillingAvendra:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Avendra Report");
                    break;

                case ReportNameEnum.BillingSectionBDeliveries:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Invoice Detail -B Deliveries");
                    break;

                case ReportNameEnum.BillingSectionA:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Invoice Detail -A Summary");
                    break;

                default:
                    break;
            }

            #region Code to load default values from settings.config file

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

            if (Properties.Settings.Default.CustomerId >0)
            {
                cboCustomer.SelectedIndex = Properties.Settings.Default.CustomerId;
            }
            if (Properties.Settings.Default.CostCenterId > 0)
            {
                cboDivision.SelectedIndex = Properties.Settings.Default.CostCenterId;
            }

            #endregion
        }

        /// <summary>
        /// Validates the user selection for date range, customer, and cost center.
        /// </summary>
        /// <returns>True if all validations pass, otherwise false.</returns>
        private bool ValidateSelection()
        {
            // Validate date range
            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date cannot be greater than to date.");
                return false;
            }

            // Validate customer selection
            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a customer.");
                return false;
            }

            // Validate cost center selection
            if (this.cboDivision.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a cost center.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Sets global date values from the DateTimePicker controls.
        /// </summary>
        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;
        }

        /// <summary>
        /// Handled the Ok button click and opening the report viewer
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {

            DataTable dtInvoiceHeader = new DataTable();
            DataTable dtInvoiceDetail = new DataTable();

            // Ensure validation passes
            if (!ValidateSelection())
            {
                return;
            }

            //Sets the global variables
            SetValues();


            try
            {
                // Combine date and time from inputs
                string fromTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00";
                string toTime = cboTodateHrs.Text + ":" + cboTodateMins.Text + ":00";

                // Parse and combine the date and time
                this.dtFromDate = this.dtpFromDate.Value.Date.Add(TimeSpan.Parse(fromTime));
                this.dtToDate = this.dtpToDate.Value.Date.Add(TimeSpan.Parse(toTime));

                // Retrieve the invoice number for the given customer and cost center within the date range
                int invoiceNo = BL.Invoice.GetInvoiceNumberByCustomerAndCostCenter(
                    VC.ToInt32(this.cboCustomer.SelectedValue),
                    VC.ToInt32(this.cboDivision.SelectedValue),
                    this.dtFromDate,
                    this.dtToDate);

                // Handle case where no invoice is generated
                if (invoiceNo == 0)
                {
                    MessageBox.Show("Invoice is not generated for the specified date range.");
                }
                else
                {
                    // Fetch the invoice header and detail data
                    dtInvoiceHeader = BL.Invoice.GetInvoiceHeaderData(invoiceNo);
                    dtInvoiceDetail = PrepareDataForInvoice(invoiceNo);

                    // Validate and prepare the report if details exist
                    if (dtInvoiceDetail != null)
                    {
                        DataSet dsInvoiceData = new DataSet();
                        dsInvoiceData.Tables.Add(dtInvoiceDetail);

                        // Open the report viewer with the fetched data
                        OpenReportViewer(this.reportName, dsInvoiceData, dtInvoiceHeader);
                    }
                }

                #region Old logic code commented by Umesh

                //Commeneted by Umesh on 3-01-2025
                // DataTable dtCombinedData = GetCombinedDataForReport();
                // Fetch data and open report
                //DataTable dt = GetReportData();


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
                #endregion

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        /// <summary>
        /// Preparing the data for invoice section as per the report name
        /// </summary>
        private DataTable PrepareDataForInvoice(int invoiceNo)
        {

            DataTable dt = BL.Invoice.GetInvoiceDetailData(invoiceNo);

            DataTable dtByReportType = FetchInvoiceData(this.reportName, dt);

            return dtByReportType;
        }

        private DataTable FetchInvoiceData(ReportNameEnum reportType, DataTable dt)
        {
            if (reportType == ReportNameEnum.BillingSectionBDeliveries)
            {
                return PrepareDataForSectionB(dt);
            }
            else if (reportType == ReportNameEnum.BillingSectionA)
            {
                return PrepareDataForSectionA(dt);
            }
            else // Covers both ReportNameEnum.BillingSectionB and ReportNameEnum.BillingSectionC
            {
                return PrepareDataForSectionCAndD(dt);
            }
        }


        private DataTable PrepareDataForSectionCAndD(DataTable dt)
        {
            // Handle empty data scenario
            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Determine the billing method filter (0 for Section B, 1 for Section C)
            int billingMethodFilter = (this.reportName == ReportNameEnum.BillingSectionB) ? 0 : 1;

            // Filter rows based on the billing method
            var filteredData = dt.AsEnumerable()
                .Where(row => row.Field<int>("BillingMethod") == billingMethodFilter);

            // Define the output table structure
            DataTable groupedTable = new DataTable();
            groupedTable.Columns.Add("Customer", typeof(string));
            groupedTable.Columns.Add("Division", typeof(string));
            groupedTable.Columns.Add("CustomerID", typeof(int));
            groupedTable.Columns.Add("CustomerDivisionID", typeof(int));
            groupedTable.Columns.Add("LinenItemID", typeof(int));
            groupedTable.Columns.Add("LinenItemName", typeof(string));
            groupedTable.Columns.Add("UnitCostInDollar", typeof(decimal));
            groupedTable.Columns.Add("TotalNetWeight", typeof(object)); // To allow "-" replacement
            groupedTable.Columns.Add("TotalQuantity", typeof(object)); // To allow "-" replacement
            groupedTable.Columns.Add("TotalCost", typeof(decimal));

            // Group and aggregate data
            var groupedData = filteredData
                .GroupBy(row => new
                {
                    CustomerID = row.Field<int>("CustomerID"),
                    DivisionID = row.Field<int>("DivisionId"),
                    LinenItemId = row.Field<int>("LinenItemID"),
                    LinenItemName = row.Field<string>("Name"),
                    DeliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(row.Field<string>("ManifestNumber")),
                    UnitCostInDollar = BL.Invoice.GetUnitCostInDollarForBilling(
                        row.Field<int>("CustomerID"),
                        row.Field<int>("DivisionId"),
                        row.Field<int>("LinenItemID")),
                })
                .Select(g => new
                {
                    g.Key.CustomerID,
                    g.Key.DivisionID,
                    g.Key.LinenItemId,
                    g.Key.LinenItemName,
                    g.Key.UnitCostInDollar,
                    TotalNetWeight = billingMethodFilter == 0 ? g.Sum(x => x.Field<decimal>("NetWeight")) : (decimal?)null,
                    TotalQuantity = billingMethodFilter == 1 ? g.Sum(x => x.Field<int>("Quantity")) : (int?)null,
                    TotalCost = g.Key.UnitCostInDollar * ((billingMethodFilter == 0 ? g.Sum(x => x.Field<decimal>("NetWeight")) : g.Sum(x => x.Field<int>("Quantity"))))
                });

            // Populate the grouped table
            foreach (var item in groupedData)
            {
                groupedTable.Rows.Add(
                    item.CustomerID,
                    "Division Name", // Replace with actual division name if available
                    item.CustomerID,
                    item.DivisionID,
                    item.LinenItemId,
                    item.LinenItemName,
                    item.UnitCostInDollar,
                    item.TotalNetWeight.HasValue ? (object)item.TotalNetWeight : "-", // Replace 0 with "-"
                    item.TotalQuantity.HasValue ? (object)item.TotalQuantity : "-",   // Replace 0 with "-"
                    item.TotalCost
                );
            }

            return groupedTable;
        }

        private DataTable PrepareDataForSectionA(DataTable dt)
        {
            //// Fetch data
            //DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
            //    VC.ToInt32(this.cboCustomer.SelectedValue),
            //    VC.ToInt32(this.cboDivision.SelectedValue),
            //    this.dtFromDate,
            //    this.dtToDate);

            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Define the grouped table structure
            DataTable resultTable = new DataTable();
            resultTable.Columns.Add("SectionC_Cost", typeof(object));
            resultTable.Columns.Add("SectionD_Cost", typeof(object));
            resultTable.Columns.Add("SectionE_Cost", typeof(object));
            resultTable.Columns.Add("TotalCost", typeof(object));

            // Initialize totals
            decimal totalSectionC = 0;
            decimal totalSectionD = 0;
            decimal totalSectionE = 0;

            // HashSet to keep track of processed manifest numbers
            HashSet<string> processedManifests = new HashSet<string>();

            // Iterate through all rows to calculate costs
            foreach (DataRow row in dt.Rows)
            {
                int customerID = row.Field<int>("CustomerID");
                int divisionID = row.Field<int>("DivisionId");
                int linenItemID = row.Field<int>("LinenItemID");
                decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(customerID, divisionID, linenItemID);

                string manifestNumber = row.Field<string>("ManifestNumber");

                // Fetch the delivery fee for the current manifest
                decimal deliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(manifestNumber);
                if (deliveryFee == null) // Check for null
                {
                    deliveryFee = 0; // Assign default value if null
                }
                // Fetch values
                decimal netWeight = row.Field<decimal>("NetWeight");
                int quantity = row.Field<int>("Quantity");

                // Section C calculation (NetWeight)
                if (row.Field<int>("BillingMethod") == 0) // BillingMethod 0 for Section C
                {
                    totalSectionC += unitCost * netWeight;
                }

                // Section D calculation (Quantity)
                if (row.Field<int>("BillingMethod") == 1) // BillingMethod 1 for Section D
                {
                    totalSectionD += unitCost * quantity;
                }

                // Section E - Add delivery fee only once per manifest number
                if (!processedManifests.Contains(manifestNumber))
                {
                    totalSectionE += deliveryFee; // Add deliveryFee for SectionE only once per manifest
                    processedManifests.Add(manifestNumber); // Mark this manifest as processed
                }
            }

            // Calculate the total cost
            decimal totalCost = totalSectionC + totalSectionD + totalSectionE;

            object TotalCostC = totalSectionC == 0 ? (object)"-" : totalSectionC.ToString("N2");
            object TotalCostD = totalSectionD == 0 ? (object)"-" : totalSectionD.ToString("N2");
            object TotalCostE = totalSectionE == 0 ? (object)"-" : totalSectionE.ToString("N2");
            object TotalCost = totalCost == 0 ? (object)"-" : totalCost.ToString("N2");

            // Add a single row with totals
            resultTable.Rows.Add(TotalCostC, TotalCostD, TotalCostE, TotalCost);

            return resultTable;

        }

        private DataTable PrepareDataForSectionB(DataTable dt)
        {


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
            //outputTable.Columns.Add("DetailEAccilary", typeof(decimal));

            // Group data by date, time, day, and manifest number
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => new
                {
                    Date = row.Field<string>("DelDate"),
                    Time = row.Field<string>("DelTime"),
                    Day = row.Field<string>("DayOfWeek"),
                    ManifestNumber = row.Field<string>("ManifestNumber")
                });

            foreach (var group in groupedData)
            {
                // Calculate aggregated values
                int cartsQty = group.Count(row => row.Field<int>("HumanReadableCartId") > 0); // Count carts
                int bagsQty = group.Count(row => row.Field<int>("HumanReadableCartId") < 0); // Count bags
                decimal detailCPounds = group
                    .Where(row => row.Field<int>("BillingMethod") == 0)
                    .Sum(row => row.Field<decimal>("NetWeight")); // Total weight
                int detailDQuantity = group
                    .Where(row => row.Field<int>("BillingMethod") == 1)
                    .Sum(row => row.Field<int>("Quantity")); // Total quantity


                decimal totalCostWeight = group
                 .Where(row => row.Field<int>("BillingMethod") == 0)
                 .Sum(row =>
                 {
                     decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                         row.Field<int>("CustomerID"),
                         row.Field<int>("DivisionId"),
                         row.Field<int>("LinenItemID"));
                     return row.Field<decimal>("NetWeight") * unitCost;
                 });

                decimal totalCostQty = group
                    .Where(row => row.Field<int>("BillingMethod") == 1)
                    .Sum(row =>
                    {
                        decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                            row.Field<int>("CustomerID"),
                            row.Field<int>("DivisionId"),
                            row.Field<int>("LinenItemID"));
                        return row.Field<int>("Quantity") * unitCost;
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
                    totalCost
                );
            }


            outputTable.Columns.Add("DetailEAccilary", typeof(object));

            foreach (DataRow dr in outputTable.Rows)
            {
                string manifestNumber = dr["DeliveryManifest"].ToString();
                int deliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(manifestNumber);
                if (deliveryFee > 0)
                {

                    dr["DetailEAccilary"] = deliveryFee;

                    dr["DetailACost"] = Convert.ToDecimal(dr["DetailACost"]) + Convert.ToDecimal(dr["DetailEAccilary"]);

                }
                else
                {
                    dr["DetailEAccilary"] = "-";
                }
            }


            return outputTable;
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
       
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, DataTable invoiceHeader)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset,invoiceHeader);
            //objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParametersForSectionA(DataSet dsReportDataset)
        {
            DataTable dt = dsReportDataset.Tables[0];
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
            if (reportName == ReportNameEnum.BillingSectionA)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionC_Cost", dt.Rows[0]["SectionC_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionD_Cost", dt.Rows[0]["SectionD_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionE_Cost", dt.Rows[0]["SectionE_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalCost", dt.Rows[0]["TotalCost"].ToString()));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, DataTable dtHeader)
        {
            DataTable dt = dsReportDataset.Tables[0];
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "InvoiceNumber", dtHeader.Rows[0]["InvoiceNumberString"].ToString()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", dtHeader.Rows[0]["Customer"].ToString()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerDivision", dtHeader.Rows[0]["CustomerDivision"].ToString()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromDate", VC.ToString(dtHeader.Rows[0]["FromDate"])));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(dtHeader.Rows[0]["ToDate"])));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "InvoiceDate", VC.ToString(dtHeader.Rows[0]["InvoiceDate"])));
            if (reportName == ReportNameEnum.BillingSectionA)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionC_Cost", dt.Rows[0]["SectionC_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionD_Cost", dt.Rows[0]["SectionD_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "SectionE_Cost", dt.Rows[0]["SectionE_Cost"].ToString()));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalCost", dt.Rows[0]["TotalCost"].ToString()));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNewFormat_Click(object sender, EventArgs e)
        {
            SetValues();

            // Validate date range
            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date cannot be greater than to date.");
                return;
            }

            // Validate customer and division selection
            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (this.cboDivision.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a cost center.");
                return;
            }


            string dtFromDateTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00";
            string dtToDateTime = cboTodateHrs.Text + ":" + cboTodateMins.Text + ":00";

            this.dtFromDate = Convert.ToDateTime(this.dtpFromDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));
            this.dtToDate = Convert.ToDateTime(this.dtpToDate.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));

            this.dtFromDate = dtFromDate.Add(TimeSpan.Parse(dtFromDateTime));
            this.dtToDate = dtToDate.Add(TimeSpan.Parse(dtToDateTime));

            DataTable dt = GetBillingNewFormatData();

            DataTable dtNew = BL.Invoice.GetNewBillingReport(this.fromDate,this.toDate);


        }

        private void InvoicingNewForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            //Saving the selections of control in settings.config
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

        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Set initial values
                this.SetValues();

                // Parse dates and times
                DateTime fromDate = CombineDateAndTime(dtpFromDate.Value, cboFromDateTimeHrs.Text, cboFromDateTimeMins.Text);
                DateTime toDate = CombineDateAndTime(dtpToDate.Value, cboTodateHrs.Text, cboTodateMins.Text);

                // Retrieve data
                int customerId = VC.ToInt32(cboCustomer.SelectedValue);
                int divisionId = VC.ToInt32(cboDivision.SelectedValue);
                DataTable billingData = BL.Invoice.GetBillingDataForInvoiceGeneration(customerId, divisionId, fromDate, toDate);

                // Generate invoice metadata
                int invoiceNumber = BL.Invoice.GetInvoiceNumberByCustomerAndCostCenter(customerId, divisionId, fromDate, toDate);
                string customerCode = BL.Customer.GetCustomerAbbreviation(customerId);
                string costCenter = GetCostCenterAbbreviation(divisionId);
                string invoiceNumberString = DateTime.Now.ToString("yyyyMMdd") + customerCode + "\\" + costCenter + invoiceNumber;

                // Calculate totals
                Totals totals = CalculateTotals(billingData);

                // Insert header
                var usageDates = GetUsageDates();
                BL.Invoice.InsertValuesInInvoiceHeader(invoiceNumber, totals.TotalNetWeight, totals.TotalCost, usageDates.Item1, usageDates.Item2,
                                                       invoiceNumberString, DateTime.Now, fromDate, toDate, customerId, divisionId, totals.TotalQuantity);

                // Insert details
                foreach (DataRow row in billingData.Rows)
                {
                    InsertInvoiceDetail(invoiceNumber, row, customerId, divisionId);
                }

                MessageBox.Show("Invoice generated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Log and handle exceptions
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DateTime CombineDateAndTime(DateTime date, string hours, string minutes)
        {
            return date.Date.Add(TimeSpan.Parse(hours + ":" + minutes + ":00"));
        }

        private string GetCostCenterAbbreviation(int divisionId)
        {
            switch (divisionId)
            {
                case 1:
                    return "R";
                case 2:
                    return "F";
                case 3:
                    return "S";
                default:
                    return "Unknown";
            }
        }

        private Totals CalculateTotals(DataTable dataTable)
        {
            decimal totalNetWeight = 0;
            int totalQuantity = 0;
            decimal totalCost = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                decimal netWeight = Convert.ToDecimal(row["NetWeight"]);
                int quantity = Convert.ToInt32(row["Quanity"]);
                byte billingMethod = Convert.ToByte(row["BillingMethod"]);
                int customerId = Convert.ToInt32(row["CustomerID"]);
                int divisionId = Convert.ToInt32(row["CustomerDivisionID"]);
                int linenItemId = Convert.ToInt32(row["LinenItemID"]);

                decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(customerId, divisionId, linenItemId);
                decimal weightOrQuantity = (billingMethod == 0) ? netWeight : quantity;

                totalNetWeight += netWeight;
                totalQuantity += quantity;
                totalCost += unitCost * weightOrQuantity;
            }

            return new Totals
            {
                TotalNetWeight = totalNetWeight,
                TotalQuantity = totalQuantity,
                TotalCost = totalCost
            };
        }

        private void InsertInvoiceDetail(int invoiceNumber, DataRow row, int customerId, int divisionId)
        {
            decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(
                Convert.ToInt32(row["CustomerID"]),
                Convert.ToInt32(row["CustomerDivisionID"]),
                Convert.ToInt32(row["LinenItemID"])
            );

            BL.Invoice.InsertInvoiceValuesInDetail(invoiceNumber,
                                                   Convert.ToDateTime(row["DelDate"]),
                                                   row["DelTime"].ToString(),
                                                   row["Day"].ToString(),
                                                   customerId,
                                                   divisionId,
                                                   row["ManifestNumber"].ToString(),
                                                   Convert.ToInt32(row["CartID"]),
                                                   Convert.ToInt32(row["BillingMethod"]),
                                                   Convert.ToDecimal(row["NetWeight"]),
                                                   Convert.ToInt32(row["Quanity"]),
                                                   Convert.ToInt32(row["LinenItemID"]),
                                                   unitCost,
                                                   row["OutgoingCleanNumber"].ToString());
        }

        // Totals class to hold aggregated values
        private class Totals
        {
            public decimal TotalNetWeight { get; set; }
            public int TotalQuantity { get; set; }
            public decimal TotalCost { get; set; }
        }



        #region Old methods of invoice generation

        //private DataTable GetReportData()
        //{
        //    if (reportName == ReportNameEnum.BillingAvendra)
        //    {
        //        // Fetch the original data
        //        DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
        //            VC.ToInt32(this.cboCustomer.SelectedValue),
        //            VC.ToInt32(this.cboDivision.SelectedValue),
        //            this.dtFromDate,
        //            this.dtToDate);

        //        // Ensure data is not null or empty
        //        if (dt == null || dt.Rows.Count == 0)
        //            return new DataTable();

        //        // Create a new DataTable to store grouped data
        //        DataTable groupedTable = new DataTable();
        //        groupedTable.Columns.Add("SrNo", typeof(int)); // Add SrNo column
        //        groupedTable.Columns.Add("LinenItemCategoryID", typeof(int));
        //        groupedTable.Columns.Add("LinenItemCategory", typeof(string));
        //        groupedTable.Columns.Add("TotalWeight", typeof(decimal));
        //        groupedTable.Columns.Add("TotalCount", typeof(int));

        //        // Loop through the filtered data and fetch UnitCostInDollar for each record
        //        var groupedData = from row in dt.AsEnumerable()
        //                          group row by new
        //                          {
        //                              LinenItemCategoryID = row.Field<int>("LinenItemCategoryID"),
        //                              LinenItemCategory = row.Field<string>("LinenItemCategory"),                                     
        //                          } into g
        //                          select new
        //                          {
        //                              g.Key.LinenItemCategoryID,
        //                              g.Key.LinenItemCategory,
        //                              TotalCount = g.Sum(x => x.Field<int>("Quanity")), // Aggregated column
        //                              TotalWeight = g.Sum(x => x.Field<decimal>("NetWeight")) // Calculated column

        //                          };

        //        int serialNumber = 1; // Initialize the serial number

        //        foreach (var item in groupedData)
        //        {
        //            groupedTable.Rows.Add(
        //                serialNumber++, // Increment SrNo for each record
        //                item.LinenItemCategoryID,
        //                item.LinenItemCategory,
        //                item.TotalWeight,
        //                item.TotalCount
        //                // Add TotalCost value
        //            );
        //        }

        //        return groupedTable;

        //    }
        //    else if (reportName == ReportNameEnum.BillingSectionBDeliveries)
        //    {
        //        DataTable dt = BL.Invoice.GetBiilingSectionBReport(
        //            this.dtFromDate,
        //            this.dtToDate,
        //            VC.ToInt32(this.cboCustomer.SelectedValue),
        //            VC.ToInt32(this.cboDivision.SelectedValue)
        //        );

        //        // Ensure data is not null or empty
        //        if (dt == null || dt.Rows.Count == 0)
        //            return new DataTable();

        //        // Create the output DataTable
        //        DataTable outputTable = new DataTable();
        //        outputTable.Columns.Add("DelDate", typeof(string));
        //        outputTable.Columns.Add("DelTime", typeof(string));
        //        outputTable.Columns.Add("Day", typeof(string));
        //        outputTable.Columns.Add("DeliveryManifest", typeof(string));
        //        outputTable.Columns.Add("CartQty", typeof(int));
        //        outputTable.Columns.Add("BagQty", typeof(int));
        //        outputTable.Columns.Add("DetailCPounds", typeof(decimal));
        //        outputTable.Columns.Add("DetailDQty", typeof(int));
        //        outputTable.Columns.Add("DetailACost", typeof(decimal)); // Add TotalCost column

        //        // Group by Date, Time, Day, and Manifest Number
        //        var groupedData = dt.AsEnumerable()
        //            .GroupBy(row => new
        //            {
        //                Date = row.Field<string>("DelDate"),
        //                Time = row.Field<string>("DelTime"),
        //                Day = row.Field<string>("Day"),
        //                ManifestNumber = row.Field<string>("DeliveryManifest")
        //            });

        //        // Process each group
        //        foreach (var group in groupedData)
        //        {
        //            string date = group.Key.Date;
        //            string time = group.Key.Time;
        //            string day = group.Key.Day;
        //            string manifestNumber = group.Key.ManifestNumber;

        //            int cartsQty = group.Count(row => row.Field<int>("CartID") > 0);
        //            int bagsQty = group.Count(row => row.Field<int>("CartID") < 0);

        //            decimal detailCPounds = group.Where(row => row.Field<byte>("BillingMethod") == 0)
        //                                        .Sum(row => row.Field<decimal>("NetWeight"));
        //            int detailDQuantity = group.Where(row => row.Field<byte>("BillingMethod") == 1)
        //                                        .Sum(row => row.Field<int>("Quanity"));

        //            // Calculate TotalCost
        //            decimal totalCost = group.Sum(row =>
        //            {
        //                decimal unitCost = row.Field<decimal>("UnitCostInDollar");
        //                byte billingMethod = row.Field<byte>("BillingMethod");

        //                return (billingMethod == 0)
        //                    ? row.Field<int>("Quanity") * unitCost // For BillingMethod = 0
        //                    : row.Field<decimal>("NetWeight") * unitCost; // For BillingMethod = 1
        //            });

        //            // Add to the output table
        //            outputTable.Rows.Add(date, time, day, manifestNumber, cartsQty, bagsQty, detailCPounds, detailDQuantity, totalCost);
        //        }

        //        return outputTable;

        //        //foreach (var item in groupedData)
        //        //{
        //        //    groupedTable.Rows.Add(
        //        //        item.DelDate,
        //        //        item.DelTime,
        //        //        item.Day
        //        //        // Add TotalCost value
        //        //    );
        //        //}

        //        //return groupedTable;

        //    }
        //    else
        //    {
        //        // Fetch the original data
        //        DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
        //            VC.ToInt32(this.cboCustomer.SelectedValue),
        //            VC.ToInt32(this.cboDivision.SelectedValue),
        //            this.dtFromDate,
        //            this.dtToDate);

        //        // Ensure data is not null or empty
        //        if (dt == null || dt.Rows.Count == 0)
        //            return new DataTable();

        //        // Determine the filter criteria based on the report name
        //        byte billingMethodFilter = (this.reportName == ReportNameEnum.BillingSectionB) ? (byte)0 : (byte)1;

        //        // Filter rows based on the BillingMethod
        //        var filteredData = dt.AsEnumerable()
        //            .Where(row => row.Field<byte>("BillingMethod") == billingMethodFilter);

        //        // Create a new DataTable to store grouped data
        //        DataTable groupedTable = new DataTable();
        //        groupedTable.Columns.Add("Customer", typeof(string));
        //        groupedTable.Columns.Add("Division", typeof(string));
        //        groupedTable.Columns.Add("CustomerID", typeof(int));
        //        groupedTable.Columns.Add("CustomerDivisionID", typeof(int));
        //        groupedTable.Columns.Add("LinenItemID", typeof(int));
        //        groupedTable.Columns.Add("LinenItemName", typeof(string));
        //        groupedTable.Columns.Add("UnitCostInDollar", typeof(decimal));
        //        groupedTable.Columns.Add("TotalNetWeight", typeof(decimal)); // Flexible to handle both int and decimal
        //        groupedTable.Columns.Add("TotalCost", typeof(decimal)); // New column for TotalCost

        //        // Loop through the filtered data and fetch UnitCostInDollar for each record
        //        var groupedData = from row in filteredData
        //                          let unitCostInDollar = BL.Invoice.GetUnitCostInDollarForBilling(
        //                              row.Field<int>("CustomerID"),
        //                              row.Field<int>("CustomerDivisionID"),
        //                              row.Field<int>("LinenItemID"))
        //                          group row by new
        //                          {
        //                              CustomerID = row.Field<int>("CustomerID"),
        //                              DeliverToName = row.Field<string>("DeliverToName"),
        //                              DivisionID = row.Field<int>("CustomerDivisionID"),
        //                              Division = row.Field<string>("Division"),
        //                              LinenItemId = row.Field<int>("LinenItemID"),
        //                              Name = row.Field<string>("Name"),
        //                              UnitCostInDollar = unitCostInDollar // Include UnitCostInDollar here
        //                          } into g
        //                          select new
        //                          {
        //                              g.Key.CustomerID,
        //                              g.Key.DeliverToName,
        //                              g.Key.Division,
        //                              g.Key.DivisionID,
        //                              g.Key.LinenItemId,
        //                              g.Key.Name,
        //                              g.Key.UnitCostInDollar,
        //                              TotalValue = (billingMethodFilter == 0) ?
        //                                           g.Sum(x => x.Field<decimal>("NetWeight")) :
        //                                           g.Sum(x => x.Field<int>("Quanity")), // Aggregated column
        //                              TotalCost = g.Key.UnitCostInDollar *
        //                                          ((billingMethodFilter == 0) ?
        //                                           g.Sum(x => x.Field<decimal>("NetWeight")) :
        //                                           g.Sum(x => x.Field<int>("Quanity"))) // Calculated cost
        //                          };

        //        // Populate the new DataTable with grouped data
        //        foreach (var item in groupedData)
        //        {
        //            groupedTable.Rows.Add(
        //                item.DeliverToName,
        //                item.Division,
        //                item.CustomerID,
        //                item.DivisionID,
        //                item.LinenItemId,
        //                item.Name,
        //                item.UnitCostInDollar,
        //                item.TotalValue,
        //                item.TotalCost // Add TotalCost value
        //            );
        //        }

        //        return groupedTable;
        //    }

        //}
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


        private DataTable GetCombinedDataForReport()
        {

            // Fetch the original data
            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue),
                this.dtFromDate,
                this.dtToDate);

            // Filter rows based on a specific column value
            var filteredData = dt.AsEnumerable()
        .Where(row => row.Field<byte>("BillingMethod") == 1); // 


            // Specify the columns to group by and the resulting aggregated columns
            var groupedData = from row in filteredData
                              group row by new
                              {
                                  CustomerID = row.Field<int>("CustomerID"),
                                  DeliverToName = row.Field<string>("DeliverToName"),
                                  DivisionID = row.Field<int>("CustomerDivisionID"),
                                  Division = row.Field<string>("Division"),
                                  LinenItemId = row.Field<int>("LinenItemID"),
                                  Name = row.Field<string>("Name"),
                                  UnitCostInDollar = row.Field<decimal>("UnitCostInDollar")
                              } into g
                              select new
                              {
                                  g.Key.CustomerID,
                                  g.Key.DeliverToName,
                                  g.Key.Division,
                                  g.Key.DivisionID,
                                  g.Key.LinenItemId,
                                  g.Key.Name,
                                  g.Key.UnitCostInDollar,
                                  TotalCount = g.Sum(x => x.Field<int>("Quanity")), // Aggregated column
                                  TotalCost = g.Key.UnitCostInDollar * g.Sum(x => x.Field<int>("Quanity")) // Calculated column

                              };

            // Create a new DataTable to store grouped data
            DataTable groupedTable = new DataTable();
            groupedTable.Columns.Add("Customer", typeof(string));
            groupedTable.Columns.Add("Division", typeof(string));
            groupedTable.Columns.Add("CustomerID", typeof(int));
            groupedTable.Columns.Add("CustomerDivisionID", typeof(int));
            groupedTable.Columns.Add("LinenItemID", typeof(int));
            groupedTable.Columns.Add("LinenItemName", typeof(string));
            groupedTable.Columns.Add("UnitCostInDollar", typeof(decimal));
            groupedTable.Columns.Add("TotalNetWeight", typeof(int));
            groupedTable.Columns.Add("TotalCost", typeof(decimal)); // New column for TotalCost


            // Populate the new DataTable with grouped data
            foreach (var item in groupedData)
            {
                groupedTable.Rows.Add(
                    item.DeliverToName,
                    item.Division,
                    item.CustomerID,
                    item.DivisionID,
                    item.LinenItemId,
                    item.Name,
                    item.UnitCostInDollar,
                    item.TotalCount,
                    item.TotalCost // Add TotalCost value
                );
            }

            return groupedTable;
            //return dt;
        }

        private DataTable GetBillingNewFormatData()
        {
            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue),
                this.dtFromDate,
                this.dtToDate);

            // Ensure data is not null or empty
            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Create a new DataTable to store grouped data
            DataTable groupedTable = new DataTable();
            groupedTable.Columns.Add("CustomerID", typeof(int));
            groupedTable.Columns.Add("CustomerDivisionID", typeof(int));
            groupedTable.Columns.Add("UnitCostInDollar", typeof(decimal));
            groupedTable.Columns.Add("TotalNetWeight", typeof(decimal)); // Flexible to handle both int and decimal
            groupedTable.Columns.Add("TotalCost", typeof(decimal)); // New column for TotalCost

            // Loop through the data and fetch UnitCostInDollar for each record
            var groupedData = from row in dt.AsEnumerable()
                              let unitCostInDollar = BL.Invoice.GetUnitCostInDollarForBilling(
                                  row.Field<int>("CustomerID"),
                                  row.Field<int>("CustomerDivisionID"),
                                  row.Field<int>("LinenItemID"))
                              group row by new
                              {
                                  CustomerID = row.Field<int>("CustomerID"),
                                  DeliverToName = row.Field<string>("DeliverToName"),
                                  DivisionID = row.Field<int>("CustomerDivisionID"),
                                  Division = row.Field<string>("Division"),
                                  UnitCostInDollar = unitCostInDollar // Include UnitCostInDollar here
                              } into g
                              select new
                              {
                                  g.Key.CustomerID,
                                  g.Key.DeliverToName,
                                  g.Key.Division,
                                  g.Key.DivisionID,
                                  g.Key.UnitCostInDollar,
                                  TotalValue = g.Sum(x => x.Field<decimal>("NetWeight")), // Aggregate NetWeight
                                  TotalCost = g.Key.UnitCostInDollar * g.Sum(x => x.Field<decimal>("NetWeight")) // Calculated cost
                              };

            // Populate the new DataTable with grouped data
            foreach (var item in groupedData)
            {
                groupedTable.Rows.Add(
                    item.CustomerID,
                    item.DivisionID,
                    item.UnitCostInDollar,
                    item.TotalValue,
                    item.TotalCost // Add TotalCost value
                );
            }

            return groupedTable;
        }

        private DataTable GenerateDataForSectionB()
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
            //outputTable.Columns.Add("DetailEAccilary", typeof(decimal));

            // Group data by date, time, day, and manifest number
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => new
                {
                    Date = row.Field<string>("DelDate"),
                    Time = row.Field<string>("DelTime"),
                    Day = row.Field<string>("Day"),
                    ManifestNumber = row.Field<string>("DeliveryManifest")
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
                    group.Key.Day, // Use the uppercase Day value
                    group.Key.ManifestNumber,
                    cartsQtyDisplay,
                    bagsQtyDisplay,
                    detailCPounds,
                    detailDQuantityDisplay,
                    totalCost
                );
            }


            outputTable.Columns.Add("DetailEAccilary", typeof(object));

            foreach (DataRow dr in outputTable.Rows)
            {
                string manifestNumber = dr["DeliveryManifest"].ToString();
                int deliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(manifestNumber);
                if (deliveryFee > 0)
                {

                    dr["DetailEAccilary"] = deliveryFee;

                    dr["DetailACost"] = Convert.ToDecimal(dr["DetailACost"]) + Convert.ToDecimal(dr["DetailEAccilary"]);

                }
                else
                {
                    dr["DetailEAccilary"] = "-";
                }
            }


            return outputTable;
        }

        private DataTable GetReportData()
        {
            if (reportName == ReportNameEnum.BillingAvendra)
            {
                return GenerateAvendraReport();
            }
            else if (reportName == ReportNameEnum.BillingSectionBDeliveries)
            {
                return GenerateSectionBDeliveriesReport();
            }
            else if (reportName == ReportNameEnum.BillingSectionA)
            {
                return GenerateSectionAReport();
            }
            else
            {
                return GenerateSectionBOrCReport();
            }
        }

        private DataTable GenerateSectionAReport()
        {
            // Fetch data
            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
                VC.ToInt32(this.cboCustomer.SelectedValue),
                VC.ToInt32(this.cboDivision.SelectedValue),
                this.dtFromDate,
                this.dtToDate);

            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Define the grouped table structure
            DataTable resultTable = new DataTable();
            resultTable.Columns.Add("SectionC_Cost", typeof(object));
            resultTable.Columns.Add("SectionD_Cost", typeof(object));
            resultTable.Columns.Add("SectionE_Cost", typeof(object));
            resultTable.Columns.Add("TotalCost", typeof(object));

            // Initialize totals
            decimal totalSectionC = 0;
            decimal totalSectionD = 0;
            decimal totalSectionE = 0;

            // HashSet to keep track of processed manifest numbers
            HashSet<string> processedManifests = new HashSet<string>();

            // Iterate through all rows to calculate costs
            foreach (DataRow row in dt.Rows)
            {
                int customerID = row.Field<int>("CustomerID");
                int divisionID = row.Field<int>("CustomerDivisionID");
                int linenItemID = row.Field<int>("LinenItemID");
                decimal unitCost = BL.Invoice.GetUnitCostInDollarForBilling(customerID, divisionID, linenItemID);

                string manifestNumber = row.Field<string>("ManifestNumber");

                // Fetch the delivery fee for the current manifest
                decimal deliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(manifestNumber);
                if (deliveryFee == null) // Check for null
                {
                    deliveryFee = 0; // Assign default value if null
                }
                // Fetch values
                decimal netWeight = row.Field<decimal>("NetWeight");
                int quantity = row.Field<int>("Quanity");

                // Section C calculation (NetWeight)
                if (row.Field<byte>("BillingMethod") == 0) // BillingMethod 0 for Section C
                {
                    totalSectionC += unitCost * netWeight;
                }

                // Section D calculation (Quantity)
                if (row.Field<byte>("BillingMethod") == 1) // BillingMethod 1 for Section D
                {
                    totalSectionD += unitCost * quantity;
                }

                // Section E - Add delivery fee only once per manifest number
                if (!processedManifests.Contains(manifestNumber))
                {
                    totalSectionE += deliveryFee; // Add deliveryFee for SectionE only once per manifest
                    processedManifests.Add(manifestNumber); // Mark this manifest as processed
                }
            }

            // Calculate the total cost
            decimal totalCost = totalSectionC + totalSectionD + totalSectionE;

            object TotalCostC = totalSectionC == 0 ? (object)"-" : totalSectionC.ToString("N2");
            object TotalCostD = totalSectionD == 0 ? (object)"-" : totalSectionD.ToString("N2");
            object TotalCostE = totalSectionE == 0 ? (object)"-" : totalSectionE.ToString("N2");
            object TotalCost = totalCost == 0 ? (object)"-" : totalCost.ToString("N2");

            // Add a single row with totals
            resultTable.Rows.Add(TotalCostC, TotalCostD, TotalCostE, TotalCost);

            return resultTable;


        }

        // Helper Method for Avendra Report
        private DataTable GenerateAvendraReport()
        {
            // Fetch data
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
            groupedTable.Columns.Add("TotalWeight", typeof(decimal));
            groupedTable.Columns.Add("TotalCost", typeof(decimal));
            groupedTable.Columns.Add("TotalCount", typeof(int));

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
                                   .Sum(row => row.Field<decimal>("NetWeight")),
                    TotalCount = g.Where(row => row.Field<byte>("BillingMethod") == 1)
                                  .Sum(row => row.Field<int>("Quanity")),
                    TotalCost = g.Sum(row =>
                    {
                        byte billingMethod = row.Field<byte>("BillingMethod");
                        decimal unitCost = row.Field<decimal>("UnitCostInDollar");
                        return (billingMethod == 0)
                            ? row.Field<decimal>("NetWeight") * unitCost
                            : row.Field<int>("Quanity") * unitCost;
                    }),

                    BillingMethod = g.First().Field<byte>("BillingMethod") // Assuming consistent billing method
                });

            // Populate the grouped table
            int serialNumber = 1;
            foreach (var item in groupedData)
            {
                groupedTable.Rows.Add(
                    serialNumber++,
                    item.LinenItemCategoryID,
                    item.LinenItemCategory,
                    item.TotalWeight,
                    item.TotalCost,
                    item.TotalCount);
            }

            return groupedTable;
        }

        // Helper Method for Section B Deliveries Report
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
            //outputTable.Columns.Add("DetailEAccilary", typeof(decimal));

            // Group data by date, time, day, and manifest number
            var groupedData = dt.AsEnumerable()
                .GroupBy(row => new
                {
                    Date = row.Field<string>("DelDate"),
                    Time = row.Field<string>("DelTime"),
                    Day = row.Field<string>("Day"),
                    ManifestNumber = row.Field<string>("DeliveryManifest")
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
                    totalCost
                );
            }


            outputTable.Columns.Add("DetailEAccilary", typeof(object));

            foreach (DataRow dr in outputTable.Rows)
            {
                string manifestNumber = dr["DeliveryManifest"].ToString();
                int deliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(manifestNumber);
                if (deliveryFee > 0)
                {

                    dr["DetailEAccilary"] = deliveryFee;

                    dr["DetailACost"] = Convert.ToDecimal(dr["DetailACost"]) + Convert.ToDecimal(dr["DetailEAccilary"]);

                }
                else
                {
                    dr["DetailEAccilary"] = "-";
                }
            }


            return outputTable;
        }

        // Helper Method for Section B or C Report
        private DataTable GenerateSectionBOrCReport()
        {
            DataTable dt = BL.Invoice.BillingReportForSectionBAndC(
            VC.ToInt32(this.cboCustomer.SelectedValue),
            VC.ToInt32(this.cboDivision.SelectedValue),
            this.dtFromDate,
            this.dtToDate);

            // Handle empty data scenario
            if (dt == null || dt.Rows.Count == 0)
                return new DataTable();

            // Determine the billing method filter (0 for Section B, 1 for Section C)
            byte billingMethodFilter = (this.reportName == ReportNameEnum.BillingSectionB) ? (byte)0 : (byte)1;

            // Filter rows based on the billing method
            var filteredData = dt.AsEnumerable()
                .Where(row => row.Field<byte>("BillingMethod") == billingMethodFilter);



            // Define the output table structure
            DataTable groupedTable = new DataTable();
            groupedTable.Columns.Add("Customer", typeof(string));
            groupedTable.Columns.Add("Division", typeof(string));
            groupedTable.Columns.Add("CustomerID", typeof(int));
            groupedTable.Columns.Add("CustomerDivisionID", typeof(int));
            groupedTable.Columns.Add("LinenItemID", typeof(int));
            groupedTable.Columns.Add("LinenItemName", typeof(string));
            groupedTable.Columns.Add("UnitCostInDollar", typeof(decimal));
            groupedTable.Columns.Add("TotalNetWeight", typeof(object)); // To allow "-" replacement
            groupedTable.Columns.Add("TotalQuantity", typeof(object)); // To allow "-" replacement
            groupedTable.Columns.Add("TotalCost", typeof(decimal));

            // Group and aggregate data
            var groupedData = filteredData
                .GroupBy(row => new
                {
                    CustomerID = row.Field<int>("CustomerID"),
                    DivisionID = row.Field<int>("CustomerDivisionID"),
                    LinenItemId = row.Field<int>("LinenItemID"),
                    LinenItemName = row.Field<string>("Name"),
                    DeliveryFee = BL.Invoice.GetDeliveryFeesByManifestNumber(row.Field<string>("ManifestNumber")),
                    UnitCostInDollar = BL.Invoice.GetUnitCostInDollarForBilling(
                        row.Field<int>("CustomerID"),
                        row.Field<int>("CustomerDivisionID"),
                        row.Field<int>("LinenItemID")),

                })
                .Select(g => new
                {
                    g.Key.CustomerID,
                    g.Key.DivisionID,
                    g.Key.LinenItemId,
                    g.Key.LinenItemName,
                    g.Key.UnitCostInDollar,
                    TotalNetWeight = billingMethodFilter == 0 ? g.Sum(x => x.Field<decimal>("NetWeight")) : (decimal?)null,
                    TotalQuantity = billingMethodFilter == 1 ? g.Sum(x => x.Field<int>("Quanity")) : (int?)null,
                    TotalCost = g.Key.UnitCostInDollar * ((billingMethodFilter == 0 ? g.Sum(x => x.Field<decimal>("NetWeight")) : g.Sum(x => x.Field<int>("Quanity"))))
                });



            if (reportName == ReportNameEnum.BillingSectionB)
            {
                // Populate the grouped table
                foreach (var item in groupedData)
                {
                    groupedTable.Rows.Add(
                        item.CustomerID,
                        "Division Name", // Replace with actual division name if available
                        item.CustomerID,
                        item.DivisionID,
                        item.LinenItemId,
                        item.LinenItemName,
                        item.UnitCostInDollar,
                        item.TotalNetWeight.HasValue ? (object)item.TotalNetWeight : "-", // Replace 0 with "-"
                        item.TotalQuantity.HasValue ? (object)item.TotalQuantity : "-",   // Replace 0 with "-"
                        item.TotalCost
                    );
                }

            }
            else
            {
                // Populate the grouped table
                foreach (var item in groupedData)
                {
                    groupedTable.Rows.Add(
                        item.CustomerID,
                        "Division Name", // Replace with actual division name if available
                        item.CustomerID,
                        item.DivisionID,
                        item.LinenItemId,
                        item.LinenItemName,
                        item.UnitCostInDollar,
                        item.TotalQuantity.HasValue ? (object)item.TotalQuantity : "-",   // Replace 0 with "-"
                        //item.TotalNetWeight.HasValue ? (object)item.TotalNetWeight : "-", // Replace 0 with "-"
                        item.TotalQuantity.HasValue ? (object)item.TotalQuantity : "-",   // Replace 0 with "-"
                        item.TotalCost
                    );
                }

            }

            return groupedTable;
        }

        #endregion



    }
}