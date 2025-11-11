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

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// PercentileReportForm.cs - File name : This class file is the code behind file 
    /// for PercentileReportForm, which is used to select report options for percentile report
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 22-Nov-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>
    
    public partial class PercentileReportForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption;

        #endregion Variables

        #region Constructors

        public PercentileReportForm()
        {
            InitializeComponent();
        }

        public PercentileReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(
            int cartCount, Double totalWt, double wtIgnored, double perIgnored)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalWeight", VC.ToString(totalWt)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "WeightIgnored", VC.ToString(wtIgnored)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "PercentageIgnored", VC.ToString(perIgnored)));

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        /// <param name="totalWt">Data to display in report</param>
        /// <param name="wtIgnored">Data to display in report</param>
        /// <param name="perIgnored">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            ReportViewerHorizontalForm objReportViewerForm = new ReportViewerHorizontalForm();
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(
                dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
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
        /// Function will add seq no to datatable and calculate percentile
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private DataTable AddSeqNoAndCalculatePercentile(
            DataTable dtManifestedReportData, double totalWeight)
        {
            // Add sequence number
            int index = 1;
            foreach (DataRow row in dtManifestedReportData.Rows)
            {
                row["SeqNo"] = index;
                index++;
            }

            double totalRows = dtManifestedReportData.Rows.Count;

            DataTable dtManifestedReport = dtManifestedReportData.Copy();

            // Calculate percentile
            for (int seqNo = 0; seqNo <= dtManifestedReport.Rows.Count - 1; seqNo++)
            {
                DataRow dtRow = dtManifestedReport.Rows[seqNo];

                DataRow dtPreviouseRow = dtManifestedReport.Rows[seqNo];

                if (seqNo > 0)
                {
                    dtPreviouseRow = dtManifestedReport.Rows[seqNo - 1];
                }

                if (seqNo == 0)
                {
                    dtRow["PercentileByWeight"] = ((seqNo + 1) / totalRows) * 100;
                    dtRow["TotalPercentage"] =
                        (Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight;
                }
                else
                {
                    dtRow["PercentileByWeight"] =
                        (seqNo + 1) * Convert.ToDouble(dtManifestedReport.Rows[0]["PercentileByWeight"]);
                    dtRow["TotalPercentage"] = Convert.ToDouble(dtPreviouseRow["TotalPercentage"]) +
                        ((Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight);
                }
            }

            return dtManifestedReport;
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GenerateReportData()
        {

            //Changes Done by Umesh on 10/03/2025
            //Previously we were fetching the data with Entity
            //Due to issue we have shifted to ADO.Net


            // Get manifests within daterange
            //List<Entities.vwManifestedForPercentileReport> objManifested =
            //    new List<Entities.vwManifestedForPercentileReport>();

            //try
            //{
                

            //    objManifested = BL.OutgoingClean.vwManifestedForPercentileReportSelect(
            //        this.fromDate, this.toDate);

            //}
            //catch (Exception ex)
            //{

            //}

            //// Null check before proceeding
            //if (objManifested == null || !objManifested.Any())
            //{
            //    MessageBox.Show("No data found for the selected date range.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //commented by Umesh as we are facing issue with entity. i am testing it with ADO.Net
            //DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);
            DataTable dtManifested = BL.OutgoingClean.GetvwManifestedForPercentileReportSelectWithoutEntity(this.fromDate, this.toDate);

            // Generate datatable to send it to report
            DataTable dtManifestedReportData = new DataTable();
            dtManifestedReportData = this.GetReportDatatableStructure(dtManifestedReportData);

            DataSet dsManifested = new DataSet();

            double totalWeight = 0;

            if ((dtManifested != null) &&
               (dtManifested.Rows.Count > 0))
            {
                foreach(DataRow dtRow in dtManifested.Rows)
                {
                    // Get Outoing Clean number for manifest
                    string outgoingCleanNumber = VC.ToString(dtRow["OutgoingCleanNumber"]);

                    // Get  Outoing Clean items
                    List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItems =
                        new List<Entities.vwOutgoingCleanLinenItem>();

                    objOutgoingCleanLinenItems =
                        BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                        outgoingCleanNumber);

                    DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

                    foreach (DataRow row in dtLinenItems.Rows)
                    {
                        // Check if item is weighed individualy
                        if (Convert.ToBoolean(row["IsSingleItem"]))
                        {
                            int linenItemID = VC.ToInt32(row["LinenItemID"]);

                            DataRow[] existingItemID = 
                                dtManifestedReportData.Select("LinenItemID = '" + linenItemID + "'");

                            // If item not existing in datatable then add it
                            if (existingItemID.Length == 0)
                            {
                                DataRow dRow = dtManifestedReportData.NewRow();

                                dRow["ID"] = row["ID"];
                                dRow["SeqNo"] = 0;
                                dRow["Customer"] = dtRow["DeliverToName"];
                                dRow["Division"] = dtRow["Division"];
                                dRow["Category"] = row["LinenItemCategory"];
                                dRow["LinenItem"] = row["LinenItem"];
                                dRow["LinenItemCode"] = row["LinenItemCode"];
                                dRow["AvgCleanPcWeight"] = row["AvgCleanPcWeight"];
                                dRow["PercentileByWeight"] = 0;
                                dRow["TotalPercentage"] = 0;
                                dRow["LinenItemID"] = row["LinenItemID"];
                                dRow["Quanity"] = row["Quanity"];
                                dRow["OutgoingCleanLinenItemsNetWeight"] = row["NetWeight"];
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
                                    dRow["OutgoingCleanNetWeight"] = Convert.ToDouble(row["NetWeight"]);
                                }
                                else
                                {
                                    dRow["OutgoingCleanNetWeight"] = 0;
                                }

                                dRow["DateTimeProcessed"] = dtRow["DateTime"];

                                dtManifestedReportData.Rows.Add(dRow);
                            }
                            else
                            {
                                // Update quantiy and weight details.
                                if ((!string.IsNullOrEmpty(VC.ToString(existingItemID[0]["Quanity"])))
                                   && (!string.IsNullOrEmpty(VC.ToString(row["Quanity"]))))
                                {
                                    existingItemID[0]["Quanity"] =
                                        VC.ToInt32(existingItemID[0]["Quanity"]) + VC.ToInt32(row["Quanity"]);
                                }

                                if ((!string.IsNullOrEmpty(
                                    VC.ToString(existingItemID[0]["OutgoingCleanLinenItemsNetWeight"])))
                                    && (!string.IsNullOrEmpty(VC.ToString(row["NetWeight"]))))
                                {
                                    existingItemID[0]["OutgoingCleanLinenItemsNetWeight"] = VC.ToString(
                                        VC.ToDecimal(existingItemID[0]["OutgoingCleanLinenItemsNetWeight"]) + 
                                        VC.ToDecimal(row["NetWeight"]));
                                }

                                if ((!string.IsNullOrEmpty(
                                    VC.ToString(existingItemID[0]["OutgoingCleanNetWeight"])))
                                   && (!string.IsNullOrEmpty(VC.ToString(row["NetWeight"]))))
                                {
                                    existingItemID[0]["OutgoingCleanNetWeight"] =
                                         VC.ToDecimal(existingItemID[0]["OutgoingCleanNetWeight"]) +
                                         VC.ToDecimal(row["NetWeight"]);
                                }

                                dtManifestedReportData.AcceptChanges();
                            }
                        }

                        // Calculate total net wt.
                        totalWeight = totalWeight + Convert.ToDouble(row["NetWeight"]);
                    }
                }

                Double totalNetWeight = 
                    (Double)dtManifestedReportData.Compute("SUM([OutgoingCleanNetWeight])", "");

                // Order datatable in desc order as per net wt to see the highest at topmost
                DataView dvFilter = dtManifestedReportData.DefaultView;
                dvFilter.Sort = "OutgoingCleanNetWeight DESC";
                dtManifestedReportData = dvFilter.ToTable();

                DataTable dtManifestedReport = 
                    this.AddSeqNoAndCalculatePercentile(dtManifestedReportData, totalWeight);                

                // Now order by percedtManifestedReportntile in desc
                DataView dvSortTemp = dtManifestedReport.DefaultView;
                dvSortTemp.Sort = "PercentileByWeight DESC";
                dtManifestedReport = dvSortTemp.ToTable();

                // Calculate total percentage for running total               
                for(int seqNo = 0; seqNo <= dtManifestedReportData.Rows.Count - 1; seqNo++)
                {
                    dtManifestedReportData.Rows[seqNo]["PercentileByWeight"] =
                        dtManifestedReport.Rows[seqNo]["PercentileByWeight"];

                    DataRow dtRow = dtManifestedReportData.Rows[seqNo];

                    DataRow dtPreviouseRow = dtManifestedReportData.Rows[seqNo];

                    if (seqNo > 0)
                    {
                        dtPreviouseRow = dtManifestedReportData.Rows[seqNo - 1];
                    }

                    dtRow["TotalPercentage"] = 
                        (Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight;

                    if (seqNo == 0)
                    {
                        dtRow["CartColor"] = 
                            (Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight;
                    }
                    else
                    {
                        dtRow["CartColor"] = Convert.ToDouble(dtPreviouseRow["CartColor"]) +
                            ((Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight);
                    }
                }

                Double wtIgnored = totalWeight - totalNetWeight;

                double perIgnored = 100 - Convert.ToDouble(dtManifestedReport.Rows[0]["TotalPercentage"]);

                // Generate dataset to send to report
                dsManifested = new System.Data.DataSet();
                dsManifested.Tables.Add(dtManifestedReportData);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.PercentileReport
                    , dsManifested, totalWeight, wtIgnored, perIgnored);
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

                this.fromDate = Convert.ToDateTime(this.dtpFromDate.Value.ToShortDateString());
                this.toDate = Convert.ToDateTime(this.dtpToDate.Value.ToShortDateString());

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

        private void PercentileReportForm_KeyDown(object sender, KeyEventArgs e)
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