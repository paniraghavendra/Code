using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// VarianceRepresentationOfAnItemByWeightForm.cs - File name : This class file is 
    /// the code behind file for VarianceRepresentationOfAnItemByWeightForm, 
    /// which is used to select report options for finding Variance 
    /// Representation Of An Item By Weight.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 24-Feb-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class VarianceRepresentationOfAnItemByWeightForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private int linenItemCategoryID = 0;
        private int linenItemID = 0;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;

        #endregion Variables

        #region Constructors

        public VarianceRepresentationOfAnItemByWeightForm()
        {
            InitializeComponent();
        }

        public VarianceRepresentationOfAnItemByWeightForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function fills customer combo box when form loads
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            BL.Customer.FillCustomerCombobox(
                this.cboCustomer, true, Enums.SelectAllEnum.Select);

            this.cboDivision.Enabled = false;
            this.cboLinenItemCategory.Enabled = false;
            this.cboLinenItem.Enabled = false;
            this.btnOK.Enabled = false;

            DateTime todayDate = DateTime.Now;

            DateTime firstDate = todayDate.PreviousMonthFirstDay();
            DateTime lastDate = todayDate.PreviousMonthLastDay();
            this.dtpFromDate.Value = firstDate;
            this.dtpToDate.Value = lastDate;
        }

        /// <summary>
        /// Function generates dataset for report and views it
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            // Get manifests within daterange
            List<Entities.vwManifestedForPercentileReport> objManifested =
                new List<Entities.vwManifestedForPercentileReport>();

            objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect(
                this.fromDate, this.toDate, this.customerID, this.customerDivisionID);

            DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

            // Generate datatable to send it to report
            DataTable dtManifestedReportData = new DataTable();
            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("ManifestNumber");
            dtManifestedReportData.Columns.Add("DeliveryDateTime");
            dtManifestedReportData.Columns.Add("CartID");
            dtManifestedReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedReportData.Columns.Add("Quantity");
            dtManifestedReportData.Columns.Add("PercentWtThisDM");
            dtManifestedReportData.Columns.Add("AvgPercentWt");
            dtManifestedReportData.Columns.Add("PercentVariance");
            dtManifestedReportData.Columns.Add("DMTotalNetWt");
            dtManifestedReportData.Columns.Add("DelDate");

            decimal totalNetWtOfItem = 0;
            decimal totalNetWtOfDM = 0;
            double totalQty = 0;
            string preservedDMNumber = string.Empty;

            if ((dtManifested != null) &&
               (dtManifested.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtManifested.Rows)
                {
                    string dmNumber = Convert.ToString(dtRow["ManifestNumber"]);

                    if (preservedDMNumber != dmNumber)
                    {
                        DataRow[] dtDMs = dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                        foreach (DataRow dR in dtDMs)
                        {
                            // Get Outoing Clean number for manifest
                            string outgoingCleanNumber = Convert.ToString(dR["OutgoingCleanNumber"]);

                            List<Entities.vwOutgoingCleanLinenItemsProductionLevel> objOutgoingCleanLinenItems =
                                new List<Entities.vwOutgoingCleanLinenItemsProductionLevel>();

                            // Get  Outoing Clean items
                            objOutgoingCleanLinenItems =
                                BL.OutgoingClean.vwOutgoingCleanLinenItemsSelectSingle(
                                outgoingCleanNumber, this.linenItemID);

                            DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

                            // If item exists in DM
                            if (dtLinenItems.Rows.Count > 0)
                            {
                                foreach (DataRow row in dtLinenItems.Rows)
                                {
                                    DataRow[] drFindDM = dtManifestedReportData.Select("ManifestNumber = '" + dmNumber + "'");

                                    if (drFindDM.Length == 0)
                                    {
                                        DataRow dRow = dtManifestedReportData.NewRow();

                                        dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                                        dRow["DeliveryDateTime"] = Convert.ToDateTime(dtRow["DateTime"]).ToString("yyyy/MM/dd");
                                        dRow["DelDate"] = Convert.ToDateTime(dtRow["DateTime"]).ToString("yyyy/MM/dd");
                                        dRow["CartID"] = dtRow["CartID"];

                                        decimal netWet = Convert.ToDecimal(row["NetWeight"]);
                                        dRow["NetWeight"] = Convert.ToDecimal(row["NetWeight"]);
                                        totalNetWtOfItem = totalNetWtOfItem + Convert.ToDecimal(row["NetWeight"]);

                                        decimal netWt = 0;

                                        if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                        {
                                            netWt = Convert.ToDecimal(row["NetWeight"]);
                                        }

                                        decimal avgCleanPcWt = 0;

                                        if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
                                        {
                                            avgCleanPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
                                        }

                                        int qty = 0;

                                        if (avgCleanPcWt != 0)
                                        {
                                            qty = Convert.ToInt32(netWt / avgCleanPcWt);
                                        }

                                        dRow["Quantity"] = qty;

                                        totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

                                        DataRow[] drSelectedDMRecords = dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                                        decimal totNetWt = 0;
                                        decimal itemNetWt = Convert.ToDecimal(row["NetWeight"]);

                                        foreach (DataRow dr in drSelectedDMRecords)
                                        {
                                            decimal wt = Convert.ToDecimal(dr["NetWeight"]);
                                            totalNetWtOfDM = totalNetWtOfDM + wt;
                                            totNetWt = totNetWt + wt;
                                        }

                                        if (totNetWt != 0)
                                        {
                                            dRow["PercentWtThisDM"] = Math.Round((100 * itemNetWt) / totNetWt, 1);
                                        }
                                        else
                                        {
                                            dRow["PercentWtThisDM"] = 0;
                                        }
                                        dRow["DMTotalNetWt"] = Math.Round(totNetWt, 0);

                                        dtManifestedReportData.Rows.Add(dRow);
                                    }
                                    else
                                    {
                                        drFindDM[0]["NetWeight"] = Convert.ToDecimal(drFindDM[0]["NetWeight"]) + Convert.ToDecimal(row["NetWeight"]);
                                        totalNetWtOfItem = totalNetWtOfItem + Convert.ToDecimal(row["NetWeight"]);

                                        decimal netWt = 0;

                                        if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                        {
                                            netWt = Convert.ToDecimal(row["NetWeight"]);
                                        }

                                        decimal avgCleanPcWt = 0;

                                        if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
                                        {
                                            avgCleanPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
                                        }

                                        int qty = 0;

                                        if (avgCleanPcWt != 0)
                                        {
                                            qty = Convert.ToInt32(netWt / avgCleanPcWt);
                                        }

                                        if (!string.IsNullOrEmpty(Convert.ToString(drFindDM[0]["Quantity"])))
                                        {
                                            drFindDM[0]["Quantity"] = Convert.ToInt32(drFindDM[0]["Quantity"]) + qty;
                                        }
                                        else
                                        {
                                            drFindDM[0]["Quantity"] = qty;
                                        }

                                        totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

                                        DataRow[] drSelectedDMRecords = dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                                        decimal totNetWt = 0;
                                        decimal itemNetWt = Convert.ToDecimal(row["NetWeight"]);

                                        foreach (DataRow dr in drSelectedDMRecords)
                                        {
                                            decimal wt = Convert.ToDecimal(dr["NetWeight"]);
                                            totalNetWtOfDM = totalNetWtOfDM + wt;
                                            totNetWt = totNetWt + wt;
                                        }

                                        if (totNetWt != 0)
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(drFindDM[0]["PercentWtThisDM"])))
                                            {
                                                drFindDM[0]["PercentWtThisDM"] = Convert.ToDecimal(drFindDM[0]["PercentWtThisDM"]) +
                                                    Math.Round((100 * itemNetWt) / totNetWt, 1);
                                            }
                                            else
                                            {
                                                drFindDM[0]["PercentWtThisDM"] = Math.Round((100 * itemNetWt) / totNetWt, 1);
                                            }
                                        }
                                        else
                                        {
                                            drFindDM[0]["PercentWtThisDM"] = 0;
                                        }
                                        drFindDM[0]["DMTotalNetWt"] = Math.Round(totNetWt, 0);
                                    }
                                }
                            }

                            // If item does not exists in DM then place holder line with 0 wt
                            else
                            {
                                DataRow[] drFindDM = dtManifestedReportData.Select("ManifestNumber = '" + dmNumber + "'");

                                if (drFindDM.Length == 0)
                                {
                                    DataRow dRow = dtManifestedReportData.NewRow();

                                    dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                                    dRow["DeliveryDateTime"] = Convert.ToDateTime(dtRow["DateTime"]).ToString("yyyy/MM/dd");
                                    dRow["DelDate"] = Convert.ToDateTime(dtRow["DateTime"]).ToString("yyyy/MM/dd");
                                    dRow["CartID"] = dtRow["CartID"];
                                    dRow["NetWeight"] = 0;
                                    dRow["Quantity"] = 0;
                                    dRow["PercentWtThisDM"] = "0";

                                    DataRow[] drSelectedDMRecords = dtManifested.Select("ManifestNumber = '" + dmNumber + "'");

                                    decimal totNetWt = 0;
                                    decimal itemNetWt = Convert.ToDecimal(dtRow["NetWeight"]);

                                    foreach (DataRow dr in drSelectedDMRecords)
                                    {
                                        decimal wt = Convert.ToDecimal(dr["NetWeight"]);
                                        totalNetWtOfDM = totalNetWtOfDM + wt;
                                        totNetWt = totNetWt + wt;
                                    }
                                    dRow["DMTotalNetWt"] = Math.Round(totNetWt, 0);

                                    dtManifestedReportData.Rows.Add(dRow);
                                }
                            }
                        }
                    }

                    preservedDMNumber = dmNumber;
                }

                decimal totalNetWtForAllItems = Convert.ToDecimal(dtManifested.Compute("SUM(NetWeight)", ""));

                foreach (DataRow dtRow in dtManifestedReportData.Rows)
                {
                    string dtDelTime = Convert.ToString(dtRow["DelDate"]);
                    DataRow[] dtDateTimeCount = dtManifestedReportData.Select("DelDate = '" + dtDelTime + "'");

                    if (dtDateTimeCount.Length == 1)
                    {
                        dtRow["PercentWtThisDM"] = dtRow["PercentWtThisDM"];
                    }

                    decimal agvPer = Math.Round((Convert.ToDecimal(totalNetWtOfItem) * 100) / totalNetWtForAllItems, 1);

                    if (totalNetWtOfDM != 0)
                    {
                        dtRow["AvgPercentWt"] = agvPer;
                    }
                    else
                    {
                        dtRow["AvgPercentWt"] = 0;
                    }

                    decimal wtInThisDM = Convert.ToDecimal(dtRow["PercentWtThisDM"]);

                    decimal calcualtedValue = 0;

                    if (agvPer != 0)
                    {
                        calcualtedValue = ((wtInThisDM /
                           agvPer) - 1) * 100;
                    }

                    if ((!string.IsNullOrEmpty(Convert.ToString(dtRow["NetWeight"])))
                        && (Convert.ToDecimal(dtRow["NetWeight"]) != 0))
                    {
                        if (calcualtedValue >= 0)
                        {
                            dtRow["PercentVariance"] = "+" + String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                        }
                        else
                        {
                            dtRow["PercentVariance"] = String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                        }
                    }
                    else
                    {
                        dtRow["PercentVariance"] = "??????????";
                    }
                }

                DataTable dtReport = new DataTable();
                dtReport.Columns.Add("ID");
                dtReport.Columns.Add("ManifestNumber");
                dtReport.Columns.Add("DeliveryDateTime");
                dtReport.Columns.Add("CartID");
                dtReport.Columns.Add("NetWeight", typeof(System.String));
                dtReport.Columns.Add("Quantity");
                dtReport.Columns.Add("PercentWtThisDM");
                dtReport.Columns.Add("AvgPercentWt");
                dtReport.Columns.Add("PercentVariance");
                dtReport.Columns.Add("DMTotalNetWt");
                dtReport.Columns.Add("DelDate");

                string dtPreserverDelTime = string.Empty;

                bool lastRow = false;

                int count = dtManifestedReportData.Rows.Count;
                int index = 0;
                foreach (DataRow dtRow in dtManifestedReportData.Rows)
                {
                    if (count != index)
                    {
                        string dtDelTime = string.Empty;

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DelDate"])))
                        {
                            dtDelTime = Convert.ToString(dtRow["DelDate"]);

                            if (dtReport.Rows.Count > 1)
                            {
                                if (dtDelTime != dtPreserverDelTime)
                                {
                                    DataRow[] dtDateTimeCount = dtReport.Select("DelDate = '" + dtPreserverDelTime + "'");

                                    if (dtDateTimeCount.Length > 1)
                                    {
                                        DataRow row = dtReport.NewRow();
                                        row["ManifestNumber"] = "Subtotal for Day";
                                        row["DelDate"] = dtPreserverDelTime;

                                        decimal totNetWtDM = 0;
                                        decimal totNetWtItem = 0;

                                        foreach (DataRow rw in dtDateTimeCount)
                                        {
                                            if (!string.IsNullOrEmpty(Convert.ToString(rw["DMTotalNetWt"])))
                                            {
                                                totNetWtDM = totNetWtDM + Convert.ToDecimal(rw["DMTotalNetWt"]);
                                            }
                                            if (!string.IsNullOrEmpty(Convert.ToString(rw["NetWeight"])))
                                            {
                                                totNetWtItem = totNetWtItem + Convert.ToDecimal(rw["NetWeight"]);
                                            }
                                        }

                                        decimal calcValue = 0;

                                        if (totNetWtDM != 0)
                                        {
                                            decimal percent = Math.Round((100 * totNetWtItem) / totNetWtDM, 2);
                                            decimal avgPer = Convert.ToDecimal(dtRow["AvgPercentWt"]);
                                            decimal calcPer = 0;

                                            if (percent != 0)
                                            {
                                                calcPer = Math.Round(Math.Round(percent, 1) / Math.Round(avgPer, 1), 2);
                                            }

                                            calcValue = (calcPer - 1) * 100;
                                        }

                                        if (calcValue >= 0)
                                        {
                                            row["PercentVariance"] = "+" + String.Format("{0:F0}", Math.Round(calcValue, 0));
                                        }
                                        else
                                        {
                                            row["PercentVariance"] = String.Format("{0:F0}", Math.Round(calcValue, 0));
                                        }

                                        row["DMTotalNetWt"] = totNetWtDM;
                                        row["NetWeight"] = totNetWtItem;
                                        row["PercentWtThisDM"] = Math.Round((totNetWtItem / totNetWtDM) * 100, 1);

                                        dtReport.Rows.Add(row);
                                    }
                                }
                            }

                            DataRow dtR = dtReport.NewRow();
                            dtR["ID"] = dtRow["ID"];
                            dtR["ManifestNumber"] = dtRow["ManifestNumber"];
                            dtR["DeliveryDateTime"] = dtRow["DeliveryDateTime"];
                            dtR["CartID"] = dtRow["CartID"];
                            dtR["NetWeight"] = dtRow["NetWeight"];
                            dtR["Quantity"] = dtRow["Quantity"];
                            dtR["PercentWtThisDM"] = dtRow["PercentWtThisDM"];
                            dtR["AvgPercentWt"] = dtRow["AvgPercentWt"];
                            dtR["PercentVariance"] = dtRow["PercentVariance"];
                            dtR["DMTotalNetWt"] = dtRow["DMTotalNetWt"];
                            dtR["DelDate"] = dtRow["DelDate"];
                            dtReport.Rows.Add(dtR);
                        }

                        dtPreserverDelTime = dtDelTime;
                        index++;

                        if(count == index)
                        {
                            lastRow = true;
                        }
                    }

                    if (lastRow)
                    {
                        DataRow[] dtDateTimeCount = dtReport.Select("DelDate = '" + dtPreserverDelTime + "'");

                        if (dtDateTimeCount.Length > 1)
                        {
                            DataRow row = dtReport.NewRow();
                            row["ManifestNumber"] = "Subtotal for Day";
                            row["DelDate"] = dtPreserverDelTime;

                            decimal totNetWtDM = 0;
                            decimal totNetWtItem = 0;

                            foreach (DataRow rw in dtDateTimeCount)
                            {
                                if (!string.IsNullOrEmpty(Convert.ToString(rw["DMTotalNetWt"])))
                                {
                                    totNetWtDM = totNetWtDM + Convert.ToDecimal(rw["DMTotalNetWt"]);
                                }
                                if (!string.IsNullOrEmpty(Convert.ToString(rw["NetWeight"])))
                                {
                                    totNetWtItem = totNetWtItem + Convert.ToDecimal(rw["NetWeight"]);
                                }
                            }

                            decimal calcValue = 0;

                            if (totNetWtDM != 0)
                            {
                                decimal percent = Math.Round((100 * totNetWtItem) / totNetWtDM, 2);
                                decimal avgPer = Convert.ToDecimal(dtRow["AvgPercentWt"]);
                                decimal calcPer = 0;

                                if (percent != 0)
                                {
                                    calcPer = Math.Round(Math.Round(percent, 1) / Math.Round(avgPer, 1), 2);
                                }

                                calcValue = (calcPer - 1) * 100;
                            }

                            if (calcValue >= 0)
                            {
                                row["PercentVariance"] = "+" + String.Format("{0:F0}", Math.Round(calcValue, 0));
                            }
                            else
                            {
                                row["PercentVariance"] = String.Format("{0:F0}", Math.Round(calcValue, 0));
                            }

                            row["DMTotalNetWt"] = totNetWtDM;
                            row["NetWeight"] = totNetWtItem;
                            row["PercentWtThisDM"] = Math.Round((totNetWtItem / totNetWtDM) * 100, 1);

                            dtReport.Rows.Add(row);
                        }
                    }
                }

                foreach (DataRow row in dtReport.Rows)
                {
                    string delDate = Convert.ToString(row["DelDate"]);

                    DataRow[] dtRows = dtReport.Select("DelDate = '" + delDate + "'");

                    if (dtRows.Length > 1)
                    {
                        if (Convert.ToString(row["ManifestNumber"]) != "Subtotal for Day")
                        {
                            row["PercentVariance"] = "0";
                            row["PercentWtThisDM"] = "0";
                        }
                    }
                }

                decimal agvPerRepresentation =
                    Math.Round((Convert.ToDecimal(totalNetWtOfItem) * 100) / totalNetWtForAllItems, 1); 

                // Generate dataset to send to report
                DataSet dsManifested = new DataSet();
                dsManifested.Tables.Add(dtReport);

                if (dtManifestedReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    this.OpenReportViewer(Enums.ReportNameEnum.VarianceRepresentationOfAnItemByWeight
                        , dsManifested, Convert.ToDouble(totalNetWtOfItem), totalQty
                        , totalNetWtForAllItems, agvPerRepresentation);
                }
                else
                {
                    MessageBox.Show("No records to display");
                }
            }
            else
            {
                MessageBox.Show("No records to display");
            }
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>   
        /// <param name="totalNetWt">Data to display in report</param>
        /// <param name="totalQty">Data to display in report</param>  
        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, double totalNetWt, double totalQty
            , decimal totalNetWtAllItem, decimal agvPerRepresentation)
        {
            Forms.ReportViewerForm objReportViewerForm = new Forms.ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(
                totalNetWt, totalQty, totalNetWtAllItem, agvPerRepresentation);
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(double totalNetWt, double totalQty
            , decimal totalNetWtAllItems, decimal agvPerRepresentation)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", Convert.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", Convert.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", Convert.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));

            decimal avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(
                this.customerID, this.linenItemID);
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "AvgCleanPcWt", Convert.ToString(avgCleanPcWt)));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWt", Convert.ToString(totalNetWt)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalQty", Convert.ToString(totalQty)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWtAllItems", Convert.ToString(totalNetWtAllItems)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "AgvPerRepresentation", Convert.ToString(agvPerRepresentation)));

            // Return report parametes list
            return this.objReportParameterList;
        }

        #endregion Functions

        #region Events

        private void VarianceRepresentationOfAnItemByWeightForm_Load(object sender, EventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOkClick();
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

        private void VarianceRepresentationOfAnItemByWeightForm_KeyDown(object sender, KeyEventArgs e)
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

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);

                if (this.customerID != 0)
                {
                    this.cboDivision.Enabled = true;
                    BL.CustomerDivision.FillDivisionCombobox(
                        this.cboDivision, true, Enums.SelectAllEnum.Select);

                    if (this.cboDivision.Items.Count > 0)
                    {
                        cboDivision.SelectedValue = 1;
                        this.cboDivision_SelectionChangeCommitted(sender, e);
                    }
                }
                else
                {
                    this.cboDivision.Enabled = false;
                    this.cboDivision.SelectedIndex = -1;
                    this.cboLinenItemCategory.Enabled = false;
                    this.cboLinenItemCategory.SelectedIndex = -1;
                    this.cboLinenItem.Enabled = false;
                    this.cboLinenItem.SelectedIndex = -1;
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
                this.customerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);

                if (this.customerDivisionID != 0)
                {
                    this.cboLinenItemCategory.Enabled = true;
                    BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                        , true, Enums.SelectAllEnum.Select
                        , Convert.ToInt32(this.cboDivision.SelectedValue));
                }
                else
                {
                    this.cboLinenItemCategory.Enabled = false;
                    this.cboLinenItemCategory.SelectedIndex = -1;
                    this.cboLinenItem.Enabled = false;
                    this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboLinenItemCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.linenItemCategoryID = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);

                if (this.linenItemCategoryID != 0)
                {
                    this.cboLinenItem.Enabled = true;
                    BL.LinenItem.FillLinenItemComboboxForSelected(
                        this.cboLinenItem, true, Enums.SelectAllEnum.Select
                        , this.customerID, this.customerDivisionID, this.linenItemCategoryID);
                }
                else
                {
                    this.cboLinenItem.Enabled = false;
                    this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboLinenItem_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);

                if (this.linenItemID != 0)
                {
                    this.btnOK.Enabled = true;
                }
                else
                {
                    this.btnOK.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

         #endregion Events
    }

    public static class Helpers
    {
        public static DateTime PreviousMonthFirstDay(this DateTime currentDate)
        {
            DateTime d = currentDate.PreviousMonthLastDay();

            return new DateTime(d.Year, d.Month, 1);
        }

        public static DateTime PreviousMonthLastDay(this DateTime currentDate)
        {
            return new DateTime(currentDate.Year, currentDate.Month, 1).AddDays(-1);
        }
    }
}