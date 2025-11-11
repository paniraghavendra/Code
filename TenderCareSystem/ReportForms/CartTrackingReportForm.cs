using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.IO;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml;
using System.Configuration;
using System.Diagnostics;
using Microsoft.Win32;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// CartTrackingReportForm.cs - File name : This class file is the code behind file 
    /// for CartTrackingReportForm, which is used to display reports
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 31-May-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 01-June-2011
    /// Modified Reason : To add cart history report
    /// </history>

    public partial class CartTrackingReportForm : Form
    {
        #region Private variables

        private DataSet dsCartTracking;
        private System.Data.DataTable dtCartTrackingInformation;

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private string customerName = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        //private string caption;
        private ReportNameEnum reportNameEnum;
        private string customerAbbreviation;
        #endregion Private variables

        #region Public Variables
        internal ReportNameEnum ReportNameEnum
        {
            set
            {
                this.reportNameEnum = value;
            }
            get
            {
                return this.reportNameEnum;
            }
        }
        #endregion Public Variables
        #region Constructors

        public CartTrackingReportForm()
        {
            InitializeComponent();
        }

        public CartTrackingReportForm(string menuName)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuName + "\\" + this.Text);

        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to variables
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="cartCount">Parameter to send to report.</param>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(int cartCount)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate.ToShortDateString())));

            //Written the below if condition by Ravi K on 11th Dec 2013
            //to skip the parameters in CartLocationSummary report being 
            //considered for the cart tracking report.
            if (this.reportNameEnum != ReportNameEnum.CartTrackingByLocationSummary)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CartCount", VC.ToString(cartCount)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", VC.ToString(this.cboCustomer.Text.Trim())));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            bool isCTRReportEnabled = false;
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters =
                this.GetReportParameters(dsReportDataset.Tables[0].Rows.Count);

            objReportViewerForm.CustomerID = this.customerID;
            objReportViewerForm.CustomerName = this.customerName;
            objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(this.customerID);

            if (objRptName == Enums.ReportNameEnum.CartTracking)
            {
                List<Entities.SelectSingleCustomersReports_Result> objReports = BL.Customer.SelectSingleCustomersReports(customerID);
                var checkCTRReport = objReports.Where(x => x.ReportID == 6);

                var item = (from items in objReports
                            where items.ReportID == 6
                            select items).FirstOrDefault();

                isCTRReportEnabled = item.Rooms.Value;

            }
            else
            {
                isCTRReportEnabled = false;
            }

            objReportViewerForm.IsCTRReportEnabledForCustomer = isCTRReportEnabled;
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();

        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewerForAllCustomers(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters =
                this.GetReportParameters(dsReportDataset.Tables[0].Rows.Count);


            objReportViewerForm.CustomerID = this.customerID;
            objReportViewerForm.CustomerName = this.customerName;


            List<Entities.SelectSingleCustomersReports_Result> objReports = BL.Customer.SelectSingleCustomersReports(customerID);
            var checkCTRReport = objReports.Where(x => x.ReportID == 6);

            var item = (from items in objReports
                        where items.ReportID == 6
                        select items).FirstOrDefault();

            bool isCTRReportEnabled = item.Rooms.Value;
            objReportViewerForm.IsCTRReportEnabledForCustomer = isCTRReportEnabled;
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
            //objReportViewerForm.PrintCartTrackingReportForAllCustomers();

            objReportViewerForm.Close();

        }


        /// <summary>
        /// Function displays message if there is no data to print
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
        }

        /// <summary>
        /// Function opens Cart Tracking Report
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            this.SetValues();

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            //Written by Ravi K on 11th Dec 2013
            //to Differntiate the Report Generation 
            //Functionality as per the Selected Report.
            switch (this.reportNameEnum)
            {
                case ReportNameEnum.CartTrackingByLocationSummary:
                    this.GetAgedCartsCountByLocationSummary();
                    break;

                case ReportNameEnum.CartTracking:
                    this.GetCartTrackingReportData();
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function will perform settings for the form when the form
        /// first time gets loaded. Also fills customer combo box.
        /// Created By  : Suvarna S.    Date : 04-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            //this.dtpFromDate.Value = DateTime.Now.Date.AddDays(-90);
            this.dtpFromDate.Value = new DateTime(2021, 09, 13);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);

            if (this.ReportNameEnum == ReportNameEnum.CartTrackingByLocationSummary)
            {
                //this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                this.cboCustomer.Visible = false;
                this.lblCustomer.Visible = false;
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 11th Dec 2013
        /// Remarks: Fetches the Summary for the Carts By Location 
        ///          Report.
        /// </summary>
        private void GetAgedCartsCountByLocationSummary()
        {
            try
            {
                this.dtCartTrackingInformation = null;
                this.dtCartTrackingInformation =
                    BL.CartTracking.GetCartLocationAgingSummary(this.fromDate, this.toDate);

                if ((this.dtCartTrackingInformation != null) &&
                    (this.dtCartTrackingInformation.Rows.Count > 0))
                {
                    System.Data.DataSet dsCartTrackingByLocation = new System.Data.DataSet();
                    dsCartTrackingByLocation.Tables.Add(dtCartTrackingInformation);

                    this.OpenReportViewer(Enums.ReportNameEnum.CartTrackingByLocationSummary, dsCartTrackingByLocation);
                }
                else
                {
                    this.DisplayMessage();
                }

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 11th Dec 2013
        /// Remarks: Fetches the Summary for the CartTracking 
        ///          Report.
        /// </summary>
        private void GetCartTrackingReportData()
        {

            if (this.cboCustomer.SelectedIndex == 0)
            {

                GetCartTrackingReportDataForAllCustomers();

                //this.dtCartTrackingInformation =
                //    BL.CartTracking.GetCartTrackingWithAgingInformation(this.fromDate, this.toDate, 0);
            }
            else
            {

                this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                this.dtCartTrackingInformation =
                    BL.CartTracking.GetCartTrackingWithAgingInformation(
                    this.fromDate, this.toDate, this.customerID);

                if ((this.dtCartTrackingInformation != null) &&
                (this.dtCartTrackingInformation.Rows.Count > 0))
                {
                    string colorvisual = string.Empty;
                    foreach (DataRow dtRow in this.dtCartTrackingInformation.Rows)
                    {
                        string color = dtRow["ColorVisual"].ToString();
                        int FormattedNoOfDays = Convert.ToInt32(dtRow["NoOfDays"]);
                        var colorValues = color.Split(',');
                        System.Drawing.Color myColor = System.Drawing.Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                        string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                        dtRow["ColorVisual"] = "#" + hex;
                        dtRow["NoOfDays"] = String.Format("{0:N0}", FormattedNoOfDays);
                    }



                    this.dsCartTracking = new System.Data.DataSet();
                    this.dsCartTracking.Tables.Add(this.dtCartTrackingInformation);

                    //this.Visible = false;               

                    this.OpenReportViewer(Enums.ReportNameEnum.CartTracking, this.dsCartTracking);

                    //this.OpenReportViewer(Enums.ReportNameEnum.CartTrackingReportCTR, this.dsCartTracking);

                    //this.Close();
                }
                else
                {
                    this.DisplayMessage();
                }

            }



        }



        /// <summary>
        /// Created by: Umesh W.      Date: 12th May 2022
        /// Remarks: Fetches the Summary for the CartTracking 
        ///          Report.
        /// </summary>
        public void GetCartTrackingReportDataForAllCustomers()
        {
            if (this.cboCustomer.SelectedIndex == 0)
            {
                List<Entities.Customer> customers = new List<Entities.Customer>();
                customers = BL.Customer.CustomerSelect();

                foreach (Entities.Customer value in customers)
                {

                    this.customerID = value.ID;
                    this.customerName = value.DeliverToName;
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(value.ID);

                    this.dtCartTrackingInformation =
                        BL.CartTracking.GetCartTrackingWithAgingInformation(this.fromDate, this.toDate, value.ID);

                    foreach (DataRow dtRow in this.dtCartTrackingInformation.Rows)
                    {
                        string color = dtRow["ColorVisual"].ToString();

                        var colorValues = color.Split(',');
                        System.Drawing.Color myColor = System.Drawing.Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                        string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                        dtRow["ColorVisual"] = "#" + hex;

                    }

                    if ((this.dtCartTrackingInformation != null) &&
                        (this.dtCartTrackingInformation.Rows.Count > 0))
                    {
                        this.dsCartTracking = new System.Data.DataSet();
                        this.dsCartTracking.Tables.Add(this.dtCartTrackingInformation);

                        if (this.dtCartTrackingInformation.Rows.Count > 0)
                        {
                            this.OpenReportViewerForAllCustomers(Enums.ReportNameEnum.CartTracking, this.dsCartTracking);
                        }
                    }
                }
            }
            //else
            //{
            //    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
            //    this.dtCartTrackingInformation =
            //        BL.CartTracking.GetCartTrackingWithAgingInformation(
            //        this.fromDate, this.toDate, this.customerID);
            //    if ((this.dtCartTrackingInformation != null) &&
            //          (this.dtCartTrackingInformation.Rows.Count > 0))
            //    {
            //        this.dsCartTracking = new System.Data.DataSet();
            //        this.dsCartTracking.Tables.Add(this.dtCartTrackingInformation);
            //        if (this.dtCartTrackingInformation.Rows.Count > 0)
            //        {
            //            this.OpenReportViewerForAllCustomers(Enums.ReportNameEnum.CartTracking, this.dsCartTracking);
            //        }
            //    }
            //    else
            //    {
            //        this.DisplayMessage();
            //    }
            //}
        }

        #endregion Functions

        #region Events


        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.OnOKClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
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

        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {
                //GetCartTrackingReportData();
                //savereport();
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }



        private void CartTrackingReportForm_KeyDown(object sender, KeyEventArgs e)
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

        private void CartTrackingReportForm_Load(object sender, EventArgs e)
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

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = VC.ToInt32(this.cboCustomer.SelectedValue);
                this.customerName = this.cboCustomer.Text.Trim();
                //this.btnOK.PerformClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                this.SetValues();

                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }

                GetCartTrackingReportDataForAllCustomers();


            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private DataTable CreateDataTableForCartTrackingExcelFormat(DataTable dt)
        {
            DataTable dtFinal = new DataTable();
            dtFinal.Columns.Add("Transfer ID");
            dtFinal.Columns.Add("Scheduled Delivery Time");
            dtFinal.Columns.Add("Day");
            dtFinal.Columns.Add("Cart ID#");
            dtFinal.Columns.Add("Cart Color");
            dtFinal.Columns.Add("Cart Size");
            dtFinal.Columns.Add("Items");
            dtFinal.Columns.Add("NoOfDays");

            foreach (DataRow dr in dt.Rows)
            {
                DataRow newRow = dtFinal.NewRow();


                newRow["Transfer ID"] = dr["TransferID"];
                newRow["Scheduled Delivery Time"] = dr["DateTime"];
                newRow["Day"] = Convert.ToDateTime(dr["DateTime"].ToString()).DayOfWeek.ToString();
                newRow["Cart ID#"] = dr["HumanReadableCartID"];
                newRow["Cart Color"] = dr["Color"];
                newRow["Cart Size"] = dr["SizeName"];
                newRow["Items"] = dr["Items"];
                newRow["NoOfDays"] = dr["NoOfDays"];
                dtFinal.Rows.Add(newRow);
                //newRow["ManifestedCartsWeight"] = manifestRow["Weight"];
                //newRow["IncomingSoilNumber"] = DBNull.Value;
                //newRow["SoilReceivingTime"] = DBNull.Value;
                //newRow["SoilReceivedCarts"] = 0;
                //newRow["SoilReceivedCartsWeight"] = 0;
                //newRow["TripId"] = manifestRow["TripId"];
                //mergedDataTable.Rows.Add(newRow);


            }

            return dtFinal;
        }

        //private string GetHexColorFromName(string colorName)
        //{
        //    Dictionary<string, string> colorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        //    {
        //        { "Red", "FFFF0000" },
        //        { "Yellow", "FFFFFF00" },
        //        // Add more color mappings as needed
        //    };

        //    if (colorMap.TryGetValue(colorName, out string hexColor))
        //    {
        //        return hexColor;
        //    }

        //    return null; // Return null if color name doesn't match any predefined color
        //}

        private double CalculateCellWidth(string cellContent)
        {
            // Adjust this factor based on your content and font settings
            const double defaultWidth = 9.0;

            // Calculate approximate width based on content length
            return (cellContent.Length + 2) * defaultWidth;
        }

        private void OpenInExcelViewer(string filePath)
        {
            try
            {
                string excelViewerPath = FindExcelViewerPath();

                if (excelViewerPath != null && File.Exists(filePath))
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = excelViewerPath;
                    startInfo.Arguments = string.Format("\"{0}\"", filePath);
                    Process.Start(startInfo);
                }
                else if (excelViewerPath == null)
                {
                    MessageBox.Show("Excel Viewer is not installed on this system.");
                }
                else
                {
                    MessageBox.Show("File not found: " + filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening file in Excel Viewer:" + ex.Message);
            }
        }

        private string FindExcelViewerPath()
        {
            string[] officeVersions = { "Excel.Viewer.16", "Excel.Viewer.15", "Excel.Viewer.14", "Excel.Viewer.12" }; // Office versions to check
            string regKeyFormat = @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\{0}.exe";

            foreach (var version in officeVersions)
            {
                string regKeyPath = string.Format(regKeyFormat, version);
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regKeyPath))
                {
                    if (key != null)
                    {
                        object pathObj = key.GetValue("");
                        if (pathObj != null)
                        {
                            string path = pathObj.ToString();
                            if (File.Exists(path))
                            {
                                return path;
                            }
                        }
                    }
                }
            }

            return null; // Return null if Excel Viewer is not found
        }

        private void OpenExcelExportViewer()
        {
            this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

            this.dtCartTrackingInformation =
                BL.CartTracking.GetCartTrackingWithAgingInformation(
                this.fromDate, this.toDate, this.customerID);

            DataTable dtCartTrackingExcel = this.dtCartTrackingInformation; // Replace with your actual data retrieval logic
            dtCartTrackingExcel = CreateDataTableForCartTrackingExcelFormat(dtCartTrackingExcel);


            // Check if DataTable has rows
            if (dtCartTrackingExcel.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }
            else
            {
                // Specify the file path where the Excel file will be saved
                //string fileName = "E:\\Umesh_WorkSpace\\Tender Care\\ExportedData.xlsx";
                this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");

                string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                   Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                //testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                string filePath = testfilePath + ConfigurationManager.AppSettings["TCISReportFolderPath"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Reports" + "\\Cart Tracking\\ ";


                int currentValue = 0;
                int highestValue = 0;
                //int nOfDays = 0;
                int count = 0;
                //int checkMoreThanSixtyDays = 0;
                foreach (DataRow row in dtCartTrackingExcel.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (currentValue > highestValue)
                    {
                        highestValue = currentValue;
                    }
                }
                foreach (DataRow row in dtCartTrackingExcel.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (highestValue == currentValue)
                    {
                        count = count + 1;
                    }
                    row["NoOfDays"] = String.Format("{0:N0}", currentValue);
                }

                dtCartTrackingExcel.Columns["NoOfDays"].ColumnName = "No Of Days";

                string pdfPath = filePath;

                if (!Directory.Exists(pdfPath))
                {
                    Directory.CreateDirectory(pdfPath);
                }

                //cctFileName = "CTR " + this.customerAbbreviation + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + this.dsReportData.Tables[0].Rows.Count + " " + count + "@" + highestValue + ".pdf";  //CTR T 2022-03-20 14..06 47 1@161.pdf
                string filePathName = "CTR " + this.customerAbbreviation + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + dtCartTrackingExcel.Rows.Count + " " + count + "@" + highestValue + ".xlsx";  //CTR T 2022-03-20 14..06 47 1@161.pdf

                // Create the Excel file
                CreateExcelFile(dtCartTrackingExcel, filePath + filePathName);


                MessageBox.Show("Export complete: " + filePath + filePathName);


            }

            //OpenInExcelViewer(filePath + filePathName);
        }
        private void btnExcelExport_Click(object sender, EventArgs e)
        {
            try
            {
                this.SetValues();

                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }

                this.OpenExcelExportViewer();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data to Excel: " + ex.Message);
            }


        }

        //    Excel.Application excelApp = new Excel.Application();
        //    excelApp.Visible = true;

        //    Excel.Workbook workbook = excelApp.Workbooks.Add();
        //    Excel.Worksheet worksheet = workbook.ActiveSheet;

        //    for (int i = 0; i < this.dtCartTrackingInformation.Columns.Count; i++)
        //    {
        //        worksheet.Cells[1, i + 1] = this.dtCartTrackingInformation.Columns[i].ColumnName;
        //    }

        //    // Write DataTable rows to Excel
        //    for (int i = 0; i < this.dtCartTrackingInformation.Rows.Count; i++)
        //    {
        //        for (int j = 0; j < this.dtCartTrackingInformation.Columns.Count; j++)
        //        {
        //            worksheet.Cells[i + 2, j + 1] = this.dtCartTrackingInformation.Rows[i][j];
        //        }
        //    }

        //    workbook.SaveAs("E:\\Umesh_WorkSpace\\ExportedData.xlsx");

        //    // Clean up Excel objects
        //    workbook.Close();
        //    excelApp.Quit();

        //    ReleaseObject(worksheet);
        //    ReleaseObject(workbook);
        //    ReleaseObject(excelApp);


        //}


        private void CreateExcelFile(DataTable dt, string fileName)
        {
            // Create a spreadsheet document
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(fileName, SpreadsheetDocumentType.Workbook))
            {
                // Add a WorkbookPart to the document
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                // Add a WorksheetPart to the WorkbookPart
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData());

                // Add Sheets to the Workbook
                Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };
                sheets.Append(sheet);

                // Get the SheetData
                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                // Add header row
                Row headerRow = new Row();
                foreach (DataColumn column in dt.Columns)
                {
                    Cell cell = new Cell();
                    cell.DataType = CellValues.String;
                    cell.CellValue = new CellValue(column.ColumnName);
                    headerRow.AppendChild(cell);
                }
                sheetData.AppendChild(headerRow);

                // Add data rows and calculate column widths
                double[] columnWidths = new double[dt.Columns.Count];
                foreach (DataRow row in dt.Rows)
                {
                    Row excelRow = new Row();
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        Cell cell = new Cell();
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(row[i].ToString());
                        excelRow.AppendChild(cell);

                        // Calculate the width of the cell content
                        double cellWidth = CalculateCellWidth(row[i].ToString());
                        if (cellWidth > columnWidths[i])
                        {
                            columnWidths[i] = cellWidth;
                        }
                    }
                    sheetData.AppendChild(excelRow);
                }

                // Set column widths based on calculated maximum widths
                for (int i = 0; i < columnWidths.Length; i++)
                {
                    Column column = new Column() { Min = (uint)(i + 1), Max = (uint)(i + 1), Width = columnWidths[i], CustomWidth = true };
                    worksheetPart.Worksheet.AppendChild(column);
                }
            }
        }


        private void ReleaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occurred while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }

        private void CreateCsvFile(DataTable dt, string fileName)
        {
            // Write the CSV file
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                // Write header
                writer.WriteLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(col => col.ColumnName)));

                // Write rows
                foreach (DataRow row in dt.Rows)
                {
                    writer.WriteLine(string.Join(",", row.ItemArray));
                }
            }
        }

    }
}