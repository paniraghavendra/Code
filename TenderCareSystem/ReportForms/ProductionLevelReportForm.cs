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
    /// ProductionLevelReportForm.cs - File name : This class file is the code behind file 
    /// for ProductionLevelReportForm, 
    /// which is used to select report options for production level report.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 11-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProductionLevelReportForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;

        #endregion Variables

        #region Constructors

        public ProductionLevelReportForm()
        {
            InitializeComponent();
        }

        public ProductionLevelReportForm(string menuName)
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
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                 "Customer", VC.ToString(this.cboCustomer.Text.Trim())));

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
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private DataTable GenerateReportData(DateTime fDate, DateTime tDate, int cID)
        {
            List<Entities.vwManifestedForPercentileReport> objManifested =
                new List<Entities.vwManifestedForPercentileReport>();

            DataTable dtManifested = new DataTable();

            if (this.cboCustomer.SelectedIndex == 0)
            {
                //objManifested = BL.OutgoingClean.vwManifestedForPercentileReportSelect(
                //    fDate, tDate);

                //dtManifested = Classes.Common.ListToDataTable(objManifested);

                dtManifested = BL.OutgoingClean.GetvwManifestedForPercentileReportSelectWithoutEntity(fDate, tDate);
            }
            else
            {
                //objManifested = BL.OutgoingClean.vwManifestedForPercentileReportCustomerwiseSelect(
                //    fDate, tDate, cID);

                //dtManifested = Classes.Common.ListToDataTable(objManifested);

                dtManifested = BL.OutgoingClean.vwManifestedForPercentileReportCustomerwiseSelectWithoutEntity(fDate, tDate, cID);
            }

            

            DataTable dtManifestedReportData = new DataTable();
            dtManifestedReportData = this.GetReportDatatableStructure(dtManifestedReportData);

            DataSet dsManifested = new DataSet();            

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

                                    if (existingItemID.Length == 0)
                                    {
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
                                    else
                                    {
                                        if ((!string.IsNullOrEmpty(VC.ToString(existingItemID[0]["Quanity"])))
                                           && (!string.IsNullOrEmpty(VC.ToString(row["Quanity"]))))
                                        {
                                            existingItemID[0]["Quanity"] =
                                                VC.ToInt32(existingItemID[0]["Quanity"]) + VC.ToInt32(row["Quanity"]);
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
                                            && (!string.IsNullOrEmpty(VC.ToString(row["NetWeight"]))))
                                        {
                                            existingItemID[0]["OutgoingCleanLinenItemsNetWeight"] = Math.Round(
                                                (VC.ToDecimal(existingItemID[0]["OutgoingCleanLinenItemsNetWeight"]) +
                                                VC.ToDecimal(row["NetWeight"])), 0);
                                        }

                                        if ((!string.IsNullOrEmpty(
                                            VC.ToString(existingItemID[0]["OutgoingCleanNetWeight"])))
                                           && (!string.IsNullOrEmpty(VC.ToString(row["NetWeight"]))))
                                        {
                                            existingItemID[0]["OutgoingCleanNetWeight"] = Math.Round(
                                                 (VC.ToDecimal(existingItemID[0]["OutgoingCleanNetWeight"]) +
                                                 VC.ToDecimal(row["NetWeight"])), 0);
                                        }

                                        dtManifestedReportData.AcceptChanges();
                                    }
                                }
                            }
                            else
                            {
                                DataRow dRow = dtManifestedReportData.NewRow();

                                dRow["LinenItem"] = row["Name"];
                                dRow["Customer"] = dtRow["DeliverToName"];
                                dRow["Division"] = dtRow["Division"];
                                dRow["OutgoingCleanLinenItemsNetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);
                                dRow["SubtotalID"] = row["SubtotalID"];
                                dRow["SubtotalAmount"] = row["SubtotalAmount"];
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
            }

            return dtManifestedReportData;
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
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

            DataTable dtReportData = this.GenerateReportData(
                this.fromDate, this.toDate, this.customerID);

            int index = 1;
            foreach (DataRow row in dtReportData.Rows)
            {
                row["SeqNo"] = index;
                index++;
            }

            if ((dtReportData != null) && (dtReportData.Rows.Count > 0))
            {
                DataSet dsManifested = new System.Data.DataSet();
                dsManifested.Tables.Add(dtReportData);

                this.OpenReportViewer(Enums.ReportNameEnum.ProductionLevel, dsManifested);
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

        private void ProductionLevelReportForm_KeyDown(object sender, KeyEventArgs e)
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

        private void ProductionLevelReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}