using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// ProductionLevelGraphReportForm.cs - File name : This class file is the code behind file 
    /// for ProductionLevelGraphReportForm, 
    /// which is used to select report options for production level report graph.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 28-Feb-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProductionLevelGraphReportForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private int startingDayOfTheWeek = 0;
        private int department = 0;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;
        private DateTime preserverdFromDate;
        //private DateTime currentFromDate;
        private DateTime preservedToDate;
        //private DateTime currentToDate;
        private int preservedCustomerID = 0;
        //private int currentCustomerID = 0;
        private int preservedCustomerDivisionID = 0;
        private int preservedStartingDayOfTheWeek = 0;
        private int preservedDepartment = 0;
        #endregion Variables

        #region Constructors

        public ProductionLevelGraphReportForm()
        {
            InitializeComponent();
        }

        public ProductionLevelGraphReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters()
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", VC.ToString(this.cboDivision.Text.Trim())));

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset)
        {
            ReportViewerHorizontalForm objReportViewerForm = new ReportViewerHorizontalForm();
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters();
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtManifestedReportData">Datatable to create its structure</param>
        /// <returns>DataTable</returns>
        private DataTable GetReportDatatableStructure(DataTable dtManifestedReportData)
        {
            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("SeqNo");
            dtManifestedReportData.Columns.Add("Customer");
            dtManifestedReportData.Columns.Add("Division");
            dtManifestedReportData.Columns.Add("Category");
            dtManifestedReportData.Columns.Add("LinenItem");
            dtManifestedReportData.Columns.Add("LinenItemCode");
            dtManifestedReportData.Columns.Add("AvgCleanPcWeight");
            dtManifestedReportData.Columns.Add("PercentileByWeight", typeof(System.Double));
            dtManifestedReportData.Columns.Add("TotalPercentage", typeof(System.Double));
            dtManifestedReportData.Columns.Add("Department");
            dtManifestedReportData.Columns.Add("OutgoingCleanNumber");
            dtManifestedReportData.Columns.Add("HumanReadableCartID");
            dtManifestedReportData.Columns.Add("MachineReadableCartID");
            dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedReportData.Columns.Add("Quanity");
            dtManifestedReportData.Columns.Add("OutgoingCleanLinenItemsNetWeight");
            dtManifestedReportData.Columns.Add("SubtotalID");
            dtManifestedReportData.Columns.Add("SubtotalAmount");
            dtManifestedReportData.Columns.Add("IsSingleItem");
            dtManifestedReportData.Columns.Add("OutgoingCleanLinenItemsIsDeleted");
            dtManifestedReportData.Columns.Add("CustomerID");
            dtManifestedReportData.Columns.Add("CustomerDivisionID");
            dtManifestedReportData.Columns.Add("LinenItemCategoryID");
            dtManifestedReportData.Columns.Add("GrossWeight");
            dtManifestedReportData.Columns.Add("TareWeight");
            dtManifestedReportData.Columns.Add("OutgoingCleanNetWeight", typeof(System.Int32));
            dtManifestedReportData.Columns.Add("Manifested");
            dtManifestedReportData.Columns.Add("OutgoingCleanIsDeleted");
            dtManifestedReportData.Columns.Add("UserID");
            dtManifestedReportData.Columns.Add("Name");
            dtManifestedReportData.Columns.Add("DateTimeProcessed");
            dtManifestedReportData.Columns.Add("CartColor");
            dtManifestedReportData.Columns.Add("AuditorWeight");
            dtManifestedReportData.Columns.Add("AuditorWeightName");
            dtManifestedReportData.Columns.Add("WeightAuditDate");
            dtManifestedReportData.Columns.Add("AuditorPrices");
            dtManifestedReportData.Columns.Add("AuditorPricesName");
            dtManifestedReportData.Columns.Add("PricesAuditDate");
            dtManifestedReportData.Columns.Add("SampleSize");

            return dtManifestedReportData;
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private DataTable GenerateReportData(DateTime fDate, DateTime tDate, int cID, int cDivID)
        {
            List<Entities.vwManifestedForPercentileReport> objManifested =
                new List<Entities.vwManifestedForPercentileReport>();

            if (this.cboCustomer.SelectedIndex == 0)
            {
                objManifested = BL.OutgoingClean.vwManifestedForPercentileReportSelect(
                    fDate, tDate);
            }
            else
            {
                if (this.cboDivision.SelectedIndex == 0)
                {
                    objManifested = BL.OutgoingClean.vwManifestedForPercentileReportCustomerwiseSelect(
                        fDate, tDate, cID);
                }
                else
                {
                    objManifested = BL.OutgoingClean.vwManifestedForPercentileReportCustomerDivisionwiseSelect(
                        fDate, tDate, cID, cDivID);
                }
            }

            DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

            DataTable dtManifestedReportData = new DataTable();
            dtManifestedReportData = this.GetReportDatatableStructure(dtManifestedReportData);

            DataTable dtGraphData = new DataTable();
            dtGraphData.Columns.Add("ID");
            dtGraphData.Columns.Add("Week");
            dtGraphData.Columns.Add("WeekNumber");
            dtGraphData.Columns.Add("Day");
            dtGraphData.Columns.Add("NetWeight", typeof(System.Int32));
            dtGraphData.Columns.Add("DateTimeProcessed");
            dtGraphData.Columns.Add("DateTimeProcessedForDB", typeof(System.DateTime));
            dtGraphData.Columns.Add("CustomerID");
            dtGraphData.Columns.Add("CustomerDivisionID");
            dtGraphData.Columns.Add("DayNumber");
            dtGraphData.Columns.Add("Department");

            DataSet dsManifested = new DataSet();
            
            int id = 1;

            if ((dtManifested != null) &&
               (dtManifested.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtManifested.Rows)
                {
                    string outgoingCleanNumber = VC.ToString(dtRow["OutgoingCleanNumber"]);

                    List<Entities.vwOutgoingCleanLinenItemsProductionLevel> objOutgoingCleanLinenItems =
                        new List<Entities.vwOutgoingCleanLinenItemsProductionLevel>();

                    objOutgoingCleanLinenItems =
                        BL.OutgoingClean.OutgoingCleanLinenItemsProductionLevelSelect(
                        outgoingCleanNumber);

                    DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);
                
                    foreach (DataRow row in dtLinenItems.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(row["LinenItemID"])))
                        {
                            if (Convert.ToInt32(row["LinenItemID"]) != 0)
                            {
                                if (Convert.ToDouble(row["NetWeight"]) != 0)
                                {
                                    int linenItemID = VC.ToInt32(row["LinenItemID"]);

                                    DataRow[] existingItemID =
                                        dtManifestedReportData.Select("LinenItemID = '" + linenItemID + "'");

                                    DataRow dRow = dtManifestedReportData.NewRow();

                                    dRow["ID"] = row["ID"];
                                    dRow["SeqNo"] = 0;
                                    dRow["Customer"] = dtRow["DeliverToName"];
                                    dRow["Division"] = dtRow["Division"];
                                    dRow["Category"] = row["LinenItemCategory"];
                                    dRow["LinenItem"] = row["Name"];
                                    dRow["LinenItemCode"] = row["LinenItemCode"];
                                    dRow["AvgCleanPcWeight"] = row["AvgCleanPcWeight"];
                                    dRow["PercentileByWeight"] = 0;
                                    dRow["TotalPercentage"] = 0;

                                    int dept = Convert.ToInt32(row["Department"]);

                                    if (dept == 0)
                                    {
                                        dRow["Department"] = "Flatwork";
                                    }
                                    else if (dept == 1)
                                    {
                                        dRow["Department"] = "Full-dry";
                                    }
                                    else
                                    {
                                        dRow["Department"] = "Dry Clean";
                                    }

                                    dRow["LinenItemID"] = row["LinenItemID"];
                                    dRow["Quanity"] = row["Quanity"];
                                    dRow["OutgoingCleanLinenItemsNetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);
                                    dRow["SubtotalID"] = row["SubtotalID"];
                                    dRow["SubtotalAmount"] = row["SubtotalAmount"];
                                    dRow["IsSingleItem"] = row["IsSingleItem"];
                                    dRow["CustomerID"] = dtRow["CustomerID"];
                                    dRow["CustomerDivisionID"] = dtRow["CustomerDivisionID"];
                                    dRow["LinenItemCategoryID"] = row["LinenItemCategoryID"];
                                    dRow["GrossWeight"] = dtRow["GrossWeight"];
                                    dRow["TareWeight"] = dtRow["TareWeight"];
                                    dRow["AuditorWeight"] = row["AuditorWeight"];
                                    dRow["AuditorWeightName"] = row["AuditorWeightName"];
                                    dRow["WeightAuditDate"] = row["WeightAuditDate"];
                                    dRow["AuditorPrices"] = row["AuditorPrices"];
                                    dRow["AuditorPricesName"] = row["AuditorPricesName"];
                                    dRow["PricesAuditDate"] = row["PricesAuditDate"];
                                    dRow["SampleSize"] = row["SampleSize"];

                                    if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                    {
                                        dRow["OutgoingCleanNetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);
                                    }
                                    else
                                    {
                                        dRow["OutgoingCleanNetWeight"] = 0;
                                    }

                                    dRow["DateTimeProcessed"] = dtRow["DateTime"];

                                    dtManifestedReportData.Rows.Add(dRow);
                                }
                            }
                            else
                            {
                                DataRow dRow = dtManifestedReportData.NewRow();
                                dRow["OutgoingCleanLinenItemsNetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);
                                dRow["IsSingleItem"] = row["IsSingleItem"];
                                dRow["CustomerID"] = dtRow["CustomerID"];
                                dRow["CustomerDivisionID"] = dtRow["CustomerDivisionID"];

                                if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                {
                                    dRow["OutgoingCleanNetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);
                                }
                                else
                                {
                                    dRow["OutgoingCleanNetWeight"] = 0;
                                }

                                dRow["Department"] = "Combined";
                                dRow["DateTimeProcessed"] = dtRow["DateTime"];

                                dtManifestedReportData.Rows.Add(dRow);
                            }
                        }
                    }
                }

                foreach (DataRow dRow in dtManifestedReportData.Rows)
                {
                    DataRow[] findRow = dtGraphData.Select("DateTimeProcessed = '" +
                        Convert.ToDateTime(dRow["DateTimeProcessed"]).ToString("dd/MM/yyyy") + "'");

                    if (findRow.Length == 0)
                    {
                        DataRow row = dtGraphData.NewRow();

                        row["ID"] = id;
                        row["Week"] = "Week " + Convert.ToString(Iso8601WeekNumber(Convert.ToDateTime(dRow["DateTimeProcessed"])) -
                            Iso8601WeekNumber(Convert.ToDateTime(dRow["DateTimeProcessed"]).AddDays(
                            1 - Convert.ToDateTime(dRow["DateTimeProcessed"]).Day)) + 1);

                        row["WeekNumber"] = Convert.ToString(Iso8601WeekNumber(Convert.ToDateTime(dRow["DateTimeProcessed"])) -
                            Iso8601WeekNumber(Convert.ToDateTime(dRow["DateTimeProcessed"]).AddDays(
                            1 - Convert.ToDateTime(dRow["DateTimeProcessed"]).Day)) + 1);

                        row["Day"] = Convert.ToDateTime(dRow["DateTimeProcessed"]).DayOfWeek;
                        row["DayNumber"] = this.GetDayNumber(Convert.ToString(row["Day"]));

                        decimal currentNetWt = Convert.ToDecimal(dRow["OutgoingCleanNetWeight"]);
                        row["NetWeight"] = currentNetWt;
                        row["DateTimeProcessed"] = Convert.ToString(Convert.ToDateTime(dRow["DateTimeProcessed"]).ToString("dd/MM/yyyy"));
                        row["DateTimeProcessedForDB"] = Convert.ToDateTime(Convert.ToDateTime(dRow["DateTimeProcessed"]).ToString("MM/dd/yyyy"));
                        row["CustomerID"] = dRow["CustomerID"];
                        row["CustomerDivisionID"] = dRow["CustomerDivisionID"];
                        row["Department"] = dRow["Department"];

                        dtGraphData.Rows.Add(row);

                        id++;
                    }
                    else
                    {
                        int existingNetWt = Convert.ToInt32(findRow[0]["NetWeight"]);
                        decimal currentNetWt = Convert.ToDecimal(dRow["OutgoingCleanNetWeight"]);

                        findRow[0]["NetWeight"] = existingNetWt + currentNetWt;

                        dtGraphData.AcceptChanges();
                    }
                }
            }

            return dtGraphData;
        }

        private int GetDayNumber(string dayOfWeek)
        {
            int dayNumber = 0;

            switch(this.cboDays.SelectedIndex)
            {
                case 0:
                    switch (dayOfWeek)
                    {
                        case "Sunday":
                            dayNumber = 1;
                            break;

                        case "Monday":
                            dayNumber = 2;
                            break;

                        case "Tuesday":
                            dayNumber = 3;
                            break;

                        case "Wednesday":
                            dayNumber = 4;
                            break;

                        case "Thursday":
                            dayNumber = 5;
                            break;

                        case "Friday":
                            dayNumber = 6;
                            break;

                        case "Saturday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 1:
                    switch (dayOfWeek)
                    {
                        case "Monday":
                            dayNumber = 1;
                            break;

                        case "Tuesday":
                            dayNumber = 2;
                            break;

                        case "Wednesday":
                            dayNumber = 3;
                            break;

                        case "Thursday":
                            dayNumber = 4;
                            break;

                        case "Friday":
                            dayNumber = 5;
                            break;

                        case "Saturday":
                            dayNumber = 6;
                            break;

                        case "Sunday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 2:
                    switch (dayOfWeek)
                    {
                        case "Tuesday":
                            dayNumber = 1;
                            break;

                        case "Wednesday":
                            dayNumber = 2;
                            break;

                        case "Thursday":
                            dayNumber = 3;
                            break;

                        case "Friday":
                            dayNumber = 4;
                            break;

                        case "Saturday":
                            dayNumber = 5;
                            break;

                        case "Sunday":
                            dayNumber = 6;
                            break;

                        case "Monday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 3:
                    switch (dayOfWeek)
                    {
                        case "Wednesday":
                            dayNumber = 1;
                            break;

                        case "Thursday":
                            dayNumber = 2;
                            break;

                        case "Friday":
                            dayNumber = 3;
                            break;

                        case "Saturday":
                            dayNumber = 4;
                            break;

                        case "Sunday":
                            dayNumber = 5;
                            break;

                        case "Monday":
                            dayNumber = 6;
                            break;

                        case "Tuesday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 4:
                    switch (dayOfWeek)
                    {
                        case "Thursday":
                            dayNumber = 1;
                            break;

                        case "Friday":
                            dayNumber = 2;
                            break;

                        case "Saturday":
                            dayNumber = 3;
                            break;

                        case "Sunday":
                            dayNumber = 4;
                            break;

                        case "Monday":
                            dayNumber = 5;
                            break;

                        case "Tuesday":
                            dayNumber = 6;
                            break;

                        case "Wednesday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 5:
                    switch (dayOfWeek)
                    {
                        case "Friday":
                            dayNumber = 1;
                            break;

                        case "Saturday":
                            dayNumber = 2;
                            break;

                        case "Sunday":
                            dayNumber = 3;
                            break;

                        case "Monday":
                            dayNumber = 4;
                            break;

                        case "Tuesday":
                            dayNumber = 5;
                            break;

                        case "Wednesday":
                            dayNumber = 6;
                            break;

                        case "Thursday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                case 6:
                    switch (dayOfWeek)
                    {
                        case "Saturday":
                            dayNumber = 1;
                            break;

                        case "Sunday":
                            dayNumber = 2;
                            break;

                        case "Monday":
                            dayNumber = 3;
                            break;

                        case "Tuesday":
                            dayNumber = 4;
                            break;

                        case "Wednesday":
                            dayNumber = 5;
                            break;

                        case "Thursday":
                            dayNumber = 6;
                            break;

                        case "Friday":
                            dayNumber = 7;
                            break;

                        default:
                            break;
                    }
                    break;

                default:
                    break;
            }

            return dayNumber;
        }

        /// <summary>
        /// Function will calculate the week number according to ISO 8601
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtForWeek">date to get the number of week</param>
        /// <returns>int</returns>
        public static int Iso8601WeekNumber(DateTime dtForWeek)
        {
            return System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                dtForWeek, System.Globalization.CalendarWeekRule.FirstFullWeek, DayOfWeek.Sunday);
        }

        /// <summary>
        /// Function will check whether the report parameters are changed
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValuesChanged()
        {
            bool valuesChanged = false;

            if (this.fromDate != this.preserverdFromDate)
            {
                valuesChanged = true;
            }

            if (!valuesChanged)
            {
                if (this.toDate != this.preservedToDate)
                {
                    valuesChanged = true;
                }
            }

            if (!valuesChanged)
            {
                if (this.customerID != this.preservedCustomerID)
                {
                    valuesChanged = true;
                }
            }

            if (!valuesChanged)
            {
                if (this.customerDivisionID != this.preservedCustomerDivisionID)
                {
                    valuesChanged = true;
                }
            }

            if (!valuesChanged)
            {
                if (this.department != this.preservedDepartment)
                {
                    valuesChanged = true;
                }
            }

            if (!valuesChanged)
            {
                if (this.startingDayOfTheWeek != this.preservedStartingDayOfTheWeek)
                {
                    valuesChanged = true;
                }
            }

            return valuesChanged;
        }

        /// <summary>
        /// Function will generate dataset for graph report
        /// Created By  : Suvarna S.    Date : 28-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            // Set values
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.startingDayOfTheWeek = this.cboDays.SelectedIndex;
            this.department = this.cboDepartment.SelectedIndex;

            DataTable dtFromDateReportData = new DataTable();
            DataTable dtCurrentReportData = new DataTable();
            DataTable dtToDateReportData = new DataTable();
            DataTable dtReportData = new DataTable();
            DataSet dsManifested = new DataSet();

            // Check for value changes
            //if (this.ValuesChanged())
            {
                // If from date date is changed get data from new from date to old from date
                if ((this.preserverdFromDate != DateTime.MinValue)
                    && (this.preserverdFromDate != this.fromDate))
                {
                    dtFromDateReportData = this.GenerateReportData(
                        this.fromDate, this.preserverdFromDate.AddDays(-1), this.customerID, this.customerDivisionID);
                }

                // If tp date is changed get data from old to date to new to date
                if ((this.preservedToDate != DateTime.MinValue)
                    && (this.preservedToDate != this.toDate))
                {
                    dtToDateReportData = this.GenerateReportData(
                        this.preservedToDate.AddDays(1), this.toDate, this.customerID, this.customerDivisionID);
                }

                // Get data from temp table in database
                List<Entities.ProductionLevelGraphTemp> objProdLevelExisting =
                    new List<Entities.ProductionLevelGraphTemp>();

                if (this.cboCustomer.SelectedIndex == 0)
                {
                    objProdLevelExisting = BL.SingleReports.ProductionLevelGraphTempDateRangeSelect(
                        this.fromDate, this.toDate);
                }
                else
                {
                    dtCurrentReportData = this.GenerateReportData(
                        this.fromDate, this.toDate, this.customerID, this.customerDivisionID);
                }

                if((dtCurrentReportData != null) && (dtCurrentReportData.Rows.Count > 0))
                {
                    dtCurrentReportData = dtCurrentReportData.Copy();
                }
                else
                {
                    dtCurrentReportData = Classes.Common.ListToDataTable(objProdLevelExisting);
                }

                // If there is no data in temp table in database then generate data for entire date range
                if ((dtCurrentReportData == null)
                    || (dtCurrentReportData.Rows.Count == 0))
                {
                    dtCurrentReportData = this.GenerateReportData(
                        this.fromDate, this.toDate, this.customerID, this.customerDivisionID);
                }

                // Generate final datatable by clupping all datatables in one for report 
                dtReportData = dtCurrentReportData.Copy();

                if (dtFromDateReportData.Rows.Count > 0)
                {
                    foreach (DataRow row in dtFromDateReportData.Rows)
                    {
                        DataRow newRow = dtReportData.NewRow();
                        newRow["ID"] = dtReportData.Rows.Count + 1;
                        newRow["Week"] = row["Week"];
                        newRow["WeekNumber"] = row["WeekNumber"];
                        newRow["Day"] = row["Day"];
                        newRow["DayNumber"] = row["DayNumber"];
                        newRow["NetWeight"] = row["NetWeight"];
                        newRow["DateTimeProcessed"] = row["DateTimeProcessed"];
                        newRow["DateTimeProcessedForDB"] = row["DateTimeProcessedForDB"];
                        newRow["CustomerID"] = row["CustomerID"];
                        newRow["CustomerDivisionID"] = row["CustomerDivisionID"];
                        newRow["DayNumber"] = row["DayNumber"];
                        newRow["Department"] = row["Department"];

                        dtReportData.Rows.Add(newRow);
                    }
                }

                if (dtToDateReportData.Rows.Count > 0)
                {
                    foreach (DataRow row in dtToDateReportData.Rows)
                    {
                        DataRow newRow = dtReportData.NewRow();
                        newRow["ID"] = dtReportData.Rows.Count + 1;
                        newRow["Week"] = row["Week"];
                        newRow["WeekNumber"] = row["WeekNumber"];
                        newRow["Day"] = row["Day"];
                        newRow["DayNumber"] = row["DayNumber"];
                        newRow["NetWeight"] = row["NetWeight"];
                        newRow["DateTimeProcessed"] = row["DateTimeProcessed"];
                        newRow["DateTimeProcessedForDB"] = row["DateTimeProcessedForDB"];
                        newRow["CustomerID"] = row["CustomerID"];
                        newRow["CustomerDivisionID"] = row["CustomerDivisionID"];
                        newRow["DayNumber"] = row["DayNumber"];
                        newRow["Department"] = row["Department"];

                        dtReportData.Rows.Add(newRow);
                    }
                }

                DataTable dtGraphData = dtReportData.Copy();

                if (this.cboDepartment.SelectedIndex > 0)
                {
                    DataView dvFillter = dtGraphData.DefaultView;
                    dvFillter.RowFilter = "Department = '" + this.cboDepartment.Text.Trim() + "'";
                    dtGraphData = dvFillter.ToTable();
                }

                DataView dvSort = dtGraphData.DefaultView;
                dvSort.Sort = "DayNumber, WeekNumber ASC";
                dtGraphData = dvSort.ToTable();

                dsManifested = new System.Data.DataSet();
                dsManifested.Tables.Add(dtGraphData);

                // Delete all data from temp table in database
                BL.SingleReports.ProductionLevelGraphTempDelete();

                // Save processed data into database
                foreach (DataRow dtRow in dtGraphData.Rows)
                {
                    Entities.ProductionLevelGraphTemp objProdLevel =
                        new Entities.ProductionLevelGraphTemp();
                    objProdLevel.Week = Convert.ToString(dtRow["Week"]);
                    objProdLevel.WeekNumber = Convert.ToInt32(dtRow["WeekNumber"]);
                    objProdLevel.Day = Convert.ToString(dtRow["Day"]);
                    objProdLevel.NetWeight = Convert.ToInt32(dtRow["NetWeight"]);
                    objProdLevel.DateTimeProcessed = Convert.ToString(dtRow["DateTimeProcessed"]);
                    objProdLevel.DateTimeProcessedForDB =
                        Convert.ToDateTime(dtRow["DateTimeProcessedForDB"]);
                    objProdLevel.CustomerID = Convert.ToInt32(dtRow["CustomerID"]);
                    objProdLevel.CustomerDivisionID = Convert.ToInt32(dtRow["CustomerDivisionID"]);
                    objProdLevel.DayNumber = Convert.ToInt32(dtRow["DayNumber"]);
                    objProdLevel.Department = Convert.ToString(dtRow["Department"]);

                    BL.SingleReports.ProductionLevelGraphTempInsert(objProdLevel);
                }
            }
            //else
            //{
            //    // If values are not changed fetch stored data from database and display
            //    List<Entities.ProductionLevelGraphTemp> objProdLevel =
            //        new List<Entities.ProductionLevelGraphTemp>();
                
            //    if (this.cboCustomer.SelectedIndex == 0)
            //    {
            //        objProdLevel = BL.SingleReports.ProductionLevelGraphTempDateRangeSelect(
            //            this.fromDate, this.toDate);
            //    }
            //    else
            //    {
            //        if (this.cboDivision.SelectedIndex == 0)
            //        {
            //            objProdLevel = BL.SingleReports.ProductionLevelGraphTempDateRangeCustomerSelect(
            //                this.fromDate, this.toDate, this.customerID);
            //        }
            //        else
            //        {
            //            objProdLevel = BL.SingleReports.ProductionLevelGraphTempDateRangeCustomerDivisionSelect(
            //                this.fromDate, this.toDate, this.customerID, this.customerDivisionID);
            //        }
            //    }

            //    DataTable dtProdLevel = Classes.Common.ListToDataTable(objProdLevel);

            //    foreach (DataRow dRow in dtProdLevel.Rows)
            //    {
            //        dRow["DayNumber"] = this.GetDayNumber(Convert.ToString(dRow["Day"]));
            //    }

            //    if(this.cboDepartment.SelectedIndex > 0)
            //    {
            //        DataView dvFillter = dtProdLevel.DefaultView;
            //        dvFillter.RowFilter = "Department = '" + this.cboDepartment.Text.Trim() + "'";
            //        dtProdLevel = dvFillter.ToTable();
            //    }

            //    DataView dvSort = dtProdLevel.DefaultView;
            //    dvSort.Sort = "WeekNumber, DayNumber ASC";
            //    dtProdLevel = dvSort.ToTable();

            //    dsManifested = new System.Data.DataSet();
            //    dsManifested.Tables.Add(dtProdLevel);

            //    // Delete all data from temp table in database
            //    BL.SingleReports.ProductionLevelGraphTempDelete();

            //    // Save processed data into database
            //    foreach (DataRow dtRow in dtProdLevel.Rows)
            //    {
            //        Entities.ProductionLevelGraphTemp objProdLevelNew =
            //            new Entities.ProductionLevelGraphTemp();
            //        objProdLevelNew.Week = Convert.ToString(dtRow["Week"]);
            //        objProdLevelNew.WeekNumber = Convert.ToInt32(dtRow["WeekNumber"]);
            //        objProdLevelNew.Day = Convert.ToString(dtRow["Day"]);
            //        objProdLevelNew.NetWeight = Convert.ToInt32(dtRow["NetWeight"]);
            //        objProdLevelNew.DateTimeProcessed = Convert.ToString(dtRow["DateTimeProcessed"]);
            //        objProdLevelNew.DateTimeProcessedForDB =
            //            Convert.ToDateTime(dtRow["DateTimeProcessedForDB"]);
            //        objProdLevelNew.CustomerID = Convert.ToInt32(dtRow["CustomerID"]);
            //        objProdLevelNew.CustomerDivisionID = Convert.ToInt32(dtRow["CustomerDivisionID"]);
            //        objProdLevelNew.DayNumber = Convert.ToInt32(dtRow["DayNumber"]);
            //        objProdLevelNew.Department = Convert.ToString(dtRow["Department"]);

            //        BL.SingleReports.ProductionLevelGraphTempInsert(objProdLevelNew);
            //    }
            //}

            if (dsManifested.Tables[0].Rows.Count > 0)
            {
                if (this.rdoGraph.Checked)
                {
                    this.OpenReportViewer(Enums.ReportNameEnum.ProductionLevelGraph, dsManifested);
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("No records to print.");
            }

            this.preserverdFromDate = this.fromDate;
            this.preservedToDate = this.toDate;
            this.preservedCustomerID = this.customerID;
            this.preservedCustomerDivisionID = this.customerDivisionID;
            this.preservedStartingDayOfTheWeek = this.startingDayOfTheWeek;
            this.preservedDepartment = this.department;
        }

        #endregion Functions

        #region Events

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
                BL.SingleReports.ProductionLevelGraphTempDelete();
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpFromDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dtpToDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void ProductionLevelGraphReportForm_KeyDown(object sender, KeyEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        private void ProductionLevelGraphReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
                BL.CustomerDivision.FillDivisionCombobox(this.cboDivision, true, SelectAllEnum.All);
                this.cboDays.SelectedIndex = 0;
                this.cboDepartment.SelectedIndex = 0;
                this.cboDivision.Enabled = false;
                this.cboDepartment.Enabled = false;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = VC.ToInt32(this.cboCustomer.SelectedValue);

                if (this.cboCustomer.Text.Trim() ==
                    "<" + VC.ToString(Enums.SelectAllEnum.All) + ">")
                {
                    BL.Customer.FillDivisionComboboxForSelectedCustomer(
                        this.cboDivision, true, SelectAllEnum.All, 0);
                    this.cboDivision.Enabled = false;
                }
                else
                {
                    BL.Customer.FillDivisionComboboxForSelectedCustomer(
                        this.cboDivision, true, SelectAllEnum.All, this.customerID);
                    this.cboDivision.Enabled = true;
                    this.cboDepartment.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerDivisionID = VC.ToInt32(this.cboDivision.SelectedValue);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dtpToDate_Validated(object sender, EventArgs e)
        {
            try
            {
                DateTime dtToDateLimit = (this.dtpFromDate.Value).AddDays(30);

                if(this.dtpToDate.Value > dtToDateLimit)
                {
                    MessageBox.Show("To date can not be greater than " + dtToDateLimit.ToShortDateString());
                    this.dtpToDate.Value = dtToDateLimit;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}