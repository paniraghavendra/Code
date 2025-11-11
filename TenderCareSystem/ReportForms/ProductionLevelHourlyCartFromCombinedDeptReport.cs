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
using TenderCareSystem.Enums;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// ProductionLevelHourlyCartFromCombinedDeptReport.cs - File name : 
    /// This class file is the code behind file 
    /// for ProductionLevelHourlyCartFromCombinedDeptReport, 
    /// which is used to select report options for 
    /// gettings carts in DM having combined depts within provided daterange 
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 02-Feb-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProductionLevelHourlyCartFromCombinedDeptReport : Form
    {
        #region Private variables

        private DateTime fromDate;
        private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;

        #endregion Private variables

        #region Constructors

        public ProductionLevelHourlyCartFromCombinedDeptReport()
        {
            InitializeComponent();
        }

        public ProductionLevelHourlyCartFromCombinedDeptReport(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to variables
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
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
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
        /// Modified By :               Date :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", Convert.ToString(this.toDate.ToShortDateString())));

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function genereates datatable structure as per report requirement
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable structure to send it to report</returns>
        private DataTable GenerateDataTableStructure(DataTable dtCartReferences)
        {
            dtCartReferences.Columns.Add("ID");
            dtCartReferences.Columns.Add("ManifestNumber");
            dtCartReferences.Columns.Add("DateTime");
            dtCartReferences.Columns.Add("AmPm");
            dtCartReferences.Columns.Add("CustomerID");
            dtCartReferences.Columns.Add("Customer");
            dtCartReferences.Columns.Add("WeighMasterID");
            dtCartReferences.Columns.Add("WeighMaster");
            dtCartReferences.Columns.Add("DriverID");
            dtCartReferences.Columns.Add("Driver");
            dtCartReferences.Columns.Add("Notes");
            dtCartReferences.Columns.Add("CustomerDivisionID");
            dtCartReferences.Columns.Add("Division");
            dtCartReferences.Columns.Add("CartID");
            dtCartReferences.Columns.Add("GrossWeight");
            dtCartReferences.Columns.Add("TareWeight");
            dtCartReferences.Columns.Add("NetWeight");
            dtCartReferences.Columns.Add("OutgoingCleanNumber");
            dtCartReferences.Columns.Add("Items");
            dtCartReferences.Columns.Add("Depts");

            return dtCartReferences;
        }

        /// <summary>
        /// Function opens Cart History Report
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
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

            // Get Manifest records within daterange
            List<Entities.vwManifestedForPercentileReport> objManifested =
                new List<Entities.vwManifestedForPercentileReport>();

            objManifested = BL.OutgoingClean.vwManifestedForPercentileReportSelect(
                this.fromDate, this.toDate);

            DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

            // Generate datatable to send it to report
            DataTable dtCartReferences = new DataTable();
            dtCartReferences = this.GenerateDataTableStructure(dtCartReferences);

            if ((dtManifested != null) &&
               (dtManifested.Rows.Count > 0))
            {
                foreach (DataRow dRow in dtManifested.Rows)
                {
                    // Get Outgoing Clean records for mainfest record
                    string outgoingCleanNumber = Convert.ToString(dRow["OutgoingCleanNumber"]);

                    List<Entities.vwOutgoingCleanLinenItemsProductionLevel> objOutgoingCleanLinenItems =
                        new List<Entities.vwOutgoingCleanLinenItemsProductionLevel>();

                    objOutgoingCleanLinenItems =
                        BL.OutgoingClean.OutgoingCleanLinenItemsProductionLevelSelect(
                        outgoingCleanNumber);

                    DataTable dtCartDMReference = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

                    if ((dtCartDMReference != null) &&
                        (dtCartDMReference.Rows.Count > 0))
                    {
                        foreach (DataRow dtRow in dtCartDMReference.Rows)
                        {
                            DataView dtView = dtCartDMReference.DefaultView;
                            dtView.RowFilter = "OutgoingCleanNumber = '" + outgoingCleanNumber +
                                "' AND Department <> ''";
                            DataTable dtFilterd = dtView.ToTable();

                            DataView dtViewFiltered = dtFilterd.DefaultView;
                            DataTable uniquDept = dtViewFiltered.ToTable(true, "Department");

                            if (uniquDept.Rows.Count > 1)
                            {
                                string depts = string.Empty;

                                foreach (DataRow uRow in uniquDept.Rows)
                                {
                                    switch (Convert.ToString(uRow["Department"]))
                                    { 
                                        case "0":
                                            if(string.IsNullOrEmpty(depts))
                                            {
                                                depts = "Flatwork";
                                            }
                                            else
                                            {
                                                depts = depts + ", Flatwork";
                                            }
                                            break;

                                        case "1":
                                            if (string.IsNullOrEmpty(depts))
                                            {
                                                depts = "Full-dry";
                                            }
                                            else
                                            {
                                                depts = depts + ", Full-dry";
                                            }
                                            break;

                                        case "2":
                                            if (string.IsNullOrEmpty(depts))
                                            {
                                                depts = "Dry Clean";
                                            }
                                            else
                                            {
                                                depts = depts + ", Dry Clean";
                                            }
                                            break;

                                        default:
                                            break;
                                    }
                                }

                                if (!Convert.ToBoolean(dtRow["IsSingleItem"]))
                                {
                                    DataRow row = dtCartReferences.NewRow();

                                    row["ID"] = dRow["ID"];
                                    row["ManifestNumber"] = dRow["ManifestNumber"];

                                    if (Convert.ToString(dRow["AmPm"]) == "PM")
                                    {
                                        int hrs = Convert.ToInt32(Convert.ToDateTime(dRow["DateTime"]).ToString("HH"));

                                        if (hrs < 12)
                                        {
                                            hrs = hrs + 12;
                                        }

                                        int mins = Convert.ToInt32(Convert.ToDateTime(dRow["DateTime"]).ToString("mm"));

                                        string minutes = "00";

                                        if (mins < 10)
                                        {
                                            minutes = "0" + Convert.ToString(mins);
                                        }

                                        row["DateTime"] = Convert.ToDateTime(dRow["DateTime"]).ToString("MM/dd/yyyy") + " " +
                                            hrs + ":" + minutes;
                                    }
                                    else
                                    {
                                        row["DateTime"] = dRow["DateTime"];
                                    }

                                    row["AmPm"] = dRow["AmPm"];
                                    row["CustomerID"] = dRow["CustomerID"];
                                    row["Customer"] = dRow["DeliverToName"];
                                    row["WeighMasterID"] = dRow["WeighMasterID"];
                                    row["WeighMaster"] = dRow["WeighMaster"];
                                    row["DriverID"] = dRow["DriverID"];
                                    row["Driver"] = dRow["Driver"];
                                    row["Notes"] = dRow["Notes"];
                                    row["CustomerDivisionID"] = dRow["CustomerDivisionID"];
                                    row["Division"] = dRow["Division"];
                                    row["CartID"] = dtRow["HumanReadableCartID"];
                                    row["GrossWeight"] = dRow["GrossWeight"];
                                    row["TareWeight"] = dRow["TareWeight"];
                                    row["NetWeight"] = dRow["NetWeight"];
                                    row["OutgoingCleanNumber"] = dRow["OutgoingCleanNumber"];
                                    row["Items"] = dRow["Items"];
                                    row["Depts"] = depts;

                                    dtCartReferences.Rows.Add(row);
                                }
                            }

                            break;
                        }
                    }
                }

                if ((dtCartReferences != null) && (dtCartReferences.Rows.Count > 0))
                {
                    // Generate dataset to send to report
                    DataSet dsCartReferences = new DataSet();
                    dsCartReferences.Tables.Add(dtCartReferences);

                    // Call report viewer form
                    this.OpenReportViewer(Enums.ReportNameEnum.CartsWithCombinedDepts, dsCartReferences);
                }
                else
                {
                    Classes.Common.ShowMessage("No records to print.");
                }
            }
            else
            {
                Classes.Common.ShowMessage("No records to print.");
            }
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
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ProductionLevelHourlyCartFromCombinedDeptReport_KeyDown(object sender, KeyEventArgs e)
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
                Classes.Common.DisplayError(ex);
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
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}