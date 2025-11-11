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
    /// InstancesOfItemsBilledByQuantityReportForm.cs - File name : This class file is the code behind file 
    /// for InstancesOfItemsBilledByQuantityReportForm, 
    /// which is used to select report options for Instances Of Items Billed By Quantity Report
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Dec-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class InstancesOfItemsBilledByQuantityReportForm : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption = string.Empty;

        #endregion Variables

        #region Constructors

        public InstancesOfItemsBilledByQuantityReportForm()
        {
            InitializeComponent();
        }

        public InstancesOfItemsBilledByQuantityReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 01-June-2011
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
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerHorizontalForm objReportViewerForm = new ReportViewerHorizontalForm();
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters();
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function gets data from database and sends to report
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GenerateReportData()
        {
            List<Entities.vwInstancesOfItemsBilledByQuantityReport> 
                objInstancesOfItemsBilledByQuantityReport =
                new List<Entities.vwInstancesOfItemsBilledByQuantityReport>();

            objInstancesOfItemsBilledByQuantityReport = 
                BL.SingleReports.InstancesOfItemsBilledByQuantityReportSelect(
                this.fromDate, this.toDate);

            DataTable dtInstances = Classes.Common.ListToDataTable(
                objInstancesOfItemsBilledByQuantityReport);

            if ((dtInstances != null) &&
               (dtInstances.Rows.Count > 0))
            {
                DataSet dsInstances = new System.Data.DataSet();
                dsInstances.Tables.Add(dtInstances);

                this.OpenReportViewer(
                    Enums.ReportNameEnum.InstancesOfItemsBilledByQuantity, dsInstances);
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
                this.fromDate = this.dtpFromDate.Value;
                this.toDate = this.dtpToDate.Value;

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

        private void InstancesOfItemsBilledByQuantityReportForm_KeyDown(object sender, KeyEventArgs e)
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