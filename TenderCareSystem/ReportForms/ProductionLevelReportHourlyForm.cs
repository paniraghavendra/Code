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
    /// ProductionLevelReportHourlyForm.cs - File name : This class file is the code behind file 
    /// for ProductionLevelReportHourlyForm, 
    /// which is used to select report options for production level report hourly.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 17-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProductionLevelReportHourlyForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;

        #endregion Variables

        #region Constructors

        public ProductionLevelReportHourlyForm()
        {
            InitializeComponent();
        }

        public ProductionLevelReportHourlyForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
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

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        /// <param name="totalWt">Data to display in report</param>
        /// <param name="wtIgnored">Data to display in report</param>
        /// <param name="perIgnored">Data to display in report</param>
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
        /// Function gets departments from department enum and stors into datatable
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetDepartments()
        {
            Array strEnumValues = Enum.GetValues(typeof(DepartmentEnum));

            DataTable dtDepartments = new DataTable();
            dtDepartments.Columns.Add("ID");
            dtDepartments.Columns.Add("Department");
            dtDepartments.Columns.Add("Hours");

            int i = 0;
            foreach (DepartmentEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtDepartments.NewRow();

                    dtRow["ID"] = i;

                    if (strSplitString == Convert.ToString(Enums.DepartmentEnum.Fulldry))
                    {
                        dtRow["Department"] = "Full-dry";
                    }
                    else
                    {
                        dtRow["Department"] = strSplitString;
                    }
                    dtDepartments.Rows.Add(dtRow);

                    i++;
                }
            }

            return dtDepartments;
        }

        /// <summary>
        /// Function gets data from database and 
        /// performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtManifestedReportData">Datatable to create its structure</param>
        /// <returns>DataTable</returns>
        private DataTable GetReportDatatableStructure(DataTable dtManifestedReportData)
        {
            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("SeqNo");
            dtManifestedReportData.Columns.Add("Date");
            dtManifestedReportData.Columns.Add("Hour");
            dtManifestedReportData.Columns.Add("Flatwork");
            dtManifestedReportData.Columns.Add("Fulldry");
            dtManifestedReportData.Columns.Add("Dryclean");
            dtManifestedReportData.Columns.Add("Combined");
            dtManifestedReportData.Columns.Add("Total");
            dtManifestedReportData.Columns.Add("RunningTotal");
            dtManifestedReportData.Columns.Add("Customer");
            dtManifestedReportData.Columns.Add("Division");
            dtManifestedReportData.Columns.Add("Category");
            dtManifestedReportData.Columns.Add("LinenItem");
            dtManifestedReportData.Columns.Add("LinenItemCode");
            dtManifestedReportData.Columns.Add("AvgCleanPcWeight");
            dtManifestedReportData.Columns.Add("PercentileByWeight", 
                typeof(System.Double));
            dtManifestedReportData.Columns.Add("TotalPercentage", typeof(System.Double));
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
            dtManifestedReportData.Columns.Add("OutgoingCleanNetWeight", typeof(System.Double));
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
        /// Function gets data from database and 
        /// performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GenerateReportData()
        {
            DataTable dtManifestedReportData = new DataTable();
            dtManifestedReportData = this.GetReportDatatableStructure(dtManifestedReportData);

            List<Entities.vwOutgoingCleanLinenItemsForProductionLevelDateRange> 
                objOutgoingCleanLinenItems =
                new List<Entities.vwOutgoingCleanLinenItemsForProductionLevelDateRange>();

            objOutgoingCleanLinenItems =
                BL.OutgoingClean.OutgoingCleanLinenItemsForProductionLevelDateRangeSelect(
                this.fromDate, this.toDate);

            DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
            {
                string outgoingCleanNumber = string.Empty;

                for (int rowCounter = 0; rowCounter <= dtLinenItems.Rows.Count - 1; rowCounter++)
                {
                    DataRow row = dtLinenItems.Rows[rowCounter];

                    DataRow prevRow = dtLinenItems.Rows[rowCounter];

                    if (rowCounter > 1)
                    {
                        prevRow = dtLinenItems.Rows[rowCounter - 1];
                    }

                    outgoingCleanNumber = Convert.ToString(row["OutgoingCleanNumber"]);

                    DataView dtView = dtLinenItems.DefaultView;
                    dtView.RowFilter = "OutgoingCleanNumber = '" + outgoingCleanNumber +
                        "' AND Department <> ''";
                    DataTable dtFilterd = dtView.ToTable();

                    DataView dtViewFiltered = dtFilterd.DefaultView;
                    DataTable uniquDept = dtViewFiltered.ToTable(true, "Department");

                    if (uniquDept.Rows.Count == 1)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(row["LinenItemID"])))
                        {
                            if (Convert.ToInt32(row["LinenItemID"]) != 0)
                            {
                                if (Convert.ToDouble(row["OutGoingCleanLinenItemsNetWeight"]) != 0)
                                {
                                    int linenItemID = VC.ToInt32(row["LinenItemID"]);

                                    DataRow[] existingItemID =
                                        dtManifestedReportData.Select(
                                        "LinenItemID = '" + linenItemID + "'");

                                    if (existingItemID.Length == 0)
                                    {
                                        DataRow dRow = dtManifestedReportData.NewRow();

                                        dRow["Date"] = row["DateTimeProcessed"];
                                        DateTime dtProcessed =
                                            Convert.ToDateTime(row["DateTimeProcessed"]);

                                        dRow["Hour"] =
                                            Convert.ToDateTime(
                                            Convert.ToString(row["DateTimeProcessed"])).
                                            ToString("HH") + ":00 - " +
                                            Convert.ToDateTime(
                                            Convert.ToString(row["DateTimeProcessed"])).
                                            ToString("HH") + ":59";

                                        int dept = Convert.ToInt32(row["Department"]);

                                        if (dept == 0)
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(
                                                row["OutGoingCleanLinenItemsNetWeight"])))
                                            {
                                                dRow["Flatwork"] =
                                                    row["OutGoingCleanLinenItemsNetWeight"];
                                                dRow["Fulldry"] = 0;
                                                dRow["Dryclean"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                            else
                                            {
                                                dRow["Flatwork"] = 0;
                                                dRow["Fulldry"] = 0;
                                                dRow["Dryclean"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                        }
                                        else if (dept == 1)
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(
                                                row["OutGoingCleanLinenItemsNetWeight"])))
                                            {
                                                dRow["Fulldry"] =
                                                    row["OutGoingCleanLinenItemsNetWeight"];
                                                dRow["Flatwork"] = 0;
                                                dRow["Dryclean"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                            else
                                            {
                                                dRow["Fulldry"] = 0;
                                                dRow["Flatwork"] = 0;
                                                dRow["Dryclean"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(
                                                row["OutGoingCleanLinenItemsNetWeight"])))
                                            {
                                                dRow["Dryclean"] =
                                                    row["OutGoingCleanLinenItemsNetWeight"];
                                                dRow["Fulldry"] = 0;
                                                dRow["Flatwork"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                            else
                                            {
                                                dRow["Dryclean"] = 0;
                                                dRow["Fulldry"] = 0;
                                                dRow["Flatwork"] = 0;
                                                dRow["Combined"] = 0;
                                            }
                                        }

                                        dRow["LinenItem"] = row["Name"];
                                        dRow["OutgoingCleanLinenItemsNetWeight"] =
                                            row["OutGoingCleanLinenItemsNetWeight"];
                                        dRow["SubtotalID"] = row["SubtotalID"];
                                        dRow["SubtotalAmount"] = row["SubtotalAmount"];
                                        dRow["IsSingleItem"] = row["IsSingleItem"];

                                        if (!string.IsNullOrEmpty(Convert.ToString(
                                            row["OutGoingCleanLinenItemsNetWeight"])))
                                        {
                                            dRow["OutgoingCleanNetWeight"] =
                                                Convert.ToDouble(
                                                row["OutGoingCleanLinenItemsNetWeight"]);
                                        }
                                        else
                                        {
                                            dRow["OutgoingCleanNetWeight"] = 0;
                                        }

                                        dtManifestedReportData.Rows.Add(dRow);
                                    }
                                    else
                                    {
                                        if ((!string.IsNullOrEmpty(VC.ToString(existingItemID[0]["Quanity"])))
                                            && (!string.IsNullOrEmpty(VC.ToString(row["Quanity"]))))
                                        {
                                            existingItemID[0]["Quanity"] =
                                                VC.ToInt32(existingItemID[0]["Quanity"]) +
                                                VC.ToInt32(row["Quanity"]);
                                        }

                                        if ((!string.IsNullOrEmpty(
                                            VC.ToString(existingItemID[0]["SubtotalAmount"])))
                                            && (!string.IsNullOrEmpty(VC.ToString(row["SubtotalAmount"]))))
                                        {
                                            existingItemID[0]["SubtotalAmount"] = VC.ToString(
                                                VC.ToDecimal(existingItemID[0]["SubtotalAmount"]) +
                                                VC.ToDecimal(row["SubtotalAmount"]));
                                        }

                                        if ((!string.IsNullOrEmpty(
                                            VC.ToString(existingItemID[0]["OutgoingCleanLinenItemsNetWeight"])))
                                            && (!string.IsNullOrEmpty(
                                            VC.ToString(row["OutgoingCleanLinenItemsNetWeight"]))))
                                        {
                                            existingItemID[0]["OutgoingCleanLinenItemsNetWeight"] = VC.ToString(
                                                VC.ToDecimal(existingItemID[0]["OutgoingCleanLinenItemsNetWeight"]) +
                                                VC.ToDecimal(row["OutgoingCleanLinenItemsNetWeight"]));
                                        }

                                        if ((!string.IsNullOrEmpty(
                                            VC.ToString(existingItemID[0]["OutgoingCleanNetWeight"])))
                                            && (!string.IsNullOrEmpty(VC.ToString(row["OutgoingCleanNetWeight"]))))
                                        {
                                            existingItemID[0]["OutgoingCleanNetWeight"] =
                                                    VC.ToDecimal(existingItemID[0]["OutgoingCleanNetWeight"]) +
                                                    VC.ToDecimal(row["OutgoingCleanLinenItemsNetWeight"]);
                                        }

                                        dtManifestedReportData.AcceptChanges();
                                    }
                                }
                            }
                            else
                            {
                                DataRow dRow = dtManifestedReportData.NewRow();
                                dRow["Date"] = prevRow["DateTimeProcessed"];
                                DateTime dtProcessed = Convert.ToDateTime(prevRow["DateTimeProcessed"]);

                                if (dtProcessed.Hour < 10)
                                {
                                    dRow["Hour"] = "0" +
                                        Convert.ToDateTime(prevRow["DateTimeProcessed"]).Hour + ":00";
                                }
                                else
                                {
                                    dRow["Hour"] = Convert.ToDateTime(prevRow["DateTimeProcessed"]).Hour + ":00";
                                }

                                dRow["Hour"] =
                                            Convert.ToDateTime(
                                            Convert.ToString(prevRow["DateTimeProcessed"])).
                                            ToString("HH") + ":00 - " +
                                            Convert.ToDateTime(
                                            Convert.ToString(prevRow["DateTimeProcessed"])).
                                            ToString("HH") + ":59";

                                int dept = Convert.ToInt32(prevRow["Department"]);

                                if (dept == 0)
                                {
                                    if (!string.IsNullOrEmpty(Convert.ToString(
                                        row["OutGoingCleanLinenItemsNetWeight"])))
                                    {
                                        dRow["Flatwork"] = row["OutGoingCleanLinenItemsNetWeight"];
                                        dRow["Fulldry"] = 0;
                                        dRow["Dryclean"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                    else
                                    {
                                        dRow["Flatwork"] = 0;
                                        dRow["Fulldry"] = 0;
                                        dRow["Dryclean"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                }
                                else if (dept == 1)
                                {
                                    if (!string.IsNullOrEmpty(Convert.ToString(
                                        row["OutGoingCleanLinenItemsNetWeight"])))
                                    {
                                        dRow["Fulldry"] = row["OutGoingCleanLinenItemsNetWeight"];
                                        dRow["Flatwork"] = 0;
                                        dRow["Dryclean"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                    else
                                    {
                                        dRow["Fulldry"] = 0;
                                        dRow["Flatwork"] = 0;
                                        dRow["Dryclean"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(Convert.ToString(
                                        row["OutGoingCleanLinenItemsNetWeight"])))
                                    {
                                        dRow["Dryclean"] = row["OutGoingCleanLinenItemsNetWeight"];
                                        dRow["Fulldry"] = 0;
                                        dRow["Flatwork"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                    else
                                    {
                                        dRow["Dryclean"] = 0;
                                        dRow["Fulldry"] = 0;
                                        dRow["Flatwork"] = 0;
                                        dRow["Combined"] = 0;
                                    }
                                }

                                dRow["LinenItem"] = row["Name"];
                                dRow["OutgoingCleanLinenItemsNetWeight"] =
                                    row["OutGoingCleanLinenItemsNetWeight"];
                                dRow["SubtotalID"] = row["SubtotalID"];
                                dRow["SubtotalAmount"] = row["SubtotalAmount"];
                                dRow["IsSingleItem"] = row["IsSingleItem"];

                                if (!string.IsNullOrEmpty(Convert.ToString(
                                    row["OutGoingCleanLinenItemsNetWeight"])))
                                {
                                    dRow["OutgoingCleanNetWeight"] =
                                        Convert.ToDouble(row["OutGoingCleanLinenItemsNetWeight"]);
                                }
                                else
                                {
                                    dRow["OutgoingCleanNetWeight"] = 0;
                                }

                                dtManifestedReportData.Rows.Add(dRow);
                            }
                        }
                    }
                    else
                    {
                        DataRow dRow = dtManifestedReportData.NewRow();
                        dRow["Date"] = row["DateTimeProcessed"];
                        DateTime dtProcessed = Convert.ToDateTime(row["DateTimeProcessed"]);

                        if (dtProcessed.Hour < 10)
                        {
                            dRow["Hour"] = "0" + Convert.ToDateTime(row["DateTimeProcessed"]).Hour + ":00";
                        }
                        else
                        {
                            dRow["Hour"] = Convert.ToDateTime(row["DateTimeProcessed"]).Hour + ":00";
                        }

                        dRow["Hour"] =
                                   Convert.ToDateTime(
                                   Convert.ToString(row["DateTimeProcessed"])).
                                   ToString("HH") + ":00 - " +
                                   Convert.ToDateTime(
                                   Convert.ToString(row["DateTimeProcessed"])).
                                   ToString("HH") + ":59";

                        dRow["Combined"] = row["OutGoingCleanLinenItemsNetWeight"];
                        dRow["Fulldry"] = 0;
                        dRow["Flatwork"] = 0;
                        dRow["Dryclean"] = 0;

                        dRow["LinenItem"] = row["Name"];
                        dRow["OutgoingCleanLinenItemsNetWeight"] =
                            row["OutGoingCleanLinenItemsNetWeight"];
                        dRow["SubtotalID"] = row["SubtotalID"];
                        dRow["SubtotalAmount"] = row["SubtotalAmount"];
                        dRow["IsSingleItem"] = row["IsSingleItem"];

                        if (!string.IsNullOrEmpty(Convert.ToString(
                            row["OutGoingCleanLinenItemsNetWeight"])))
                        {
                            dRow["OutgoingCleanNetWeight"] =
                                Convert.ToDouble(row["OutGoingCleanLinenItemsNetWeight"]);
                        }
                        else
                        {
                            dRow["OutgoingCleanNetWeight"] = 0;
                        }

                        dtManifestedReportData.Rows.Add(dRow);
                    }
                }

                int index = 1;
                foreach (DataRow row in dtManifestedReportData.Rows)
                {
                    row["SeqNo"] = index;
                    index++;
                }

                DataSet dsManifested = new DataSet();
                dsManifested.Tables.Add(dtManifestedReportData);

                this.OpenReportViewer(Enums.ReportNameEnum.ProductionLevelHourly, dsManifested);
            }
            else
            {
                MessageBox.Show("No records to display");
            }
        }

        #endregion Functions

        #region Events

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.fromDate = this.dtpFromDate.Value;
                this.toDate = this.dtpToDate.Value;

                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }

                this.GenerateReportData();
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

        private void ProductionLevelReportHourlyForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Events
    }
}