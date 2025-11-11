using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Microsoft.Reporting.WinForms;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// ReportViewerHorizontalForm.cs - File name : This class file is the code behind file 
    /// for ReportViewerForm, which is used to display reports
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 25-Nov-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>
   
    public partial class ReportViewerHorizontalForm : Form
    {
        #region Private variables

        private ReportNameEnum reportName;
        private DataSet dsReportData;
        private List<ReportParameter> objReportParameters;

        #endregion Private variables

        #region Public properties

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

        public DataSet DsReportData
        {
            set
            {
                this.dsReportData = value;
            }
            get
            {
                return this.dsReportData;
            }
        }

        public List<ReportParameter> ReportParameters
        {
            set
            {
                this.objReportParameters = value;
            }
            get
            {
                return this.objReportParameters;
            }
        }

        #endregion Public properties

        #region Constructors

        public ReportViewerHorizontalForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function calls percentile report
        /// Created By  : Suvarna S.    Date : 25-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallPercentileReport()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsPercentileData", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls percentile report
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallProductionLevelReportHourly()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsProductionLevel", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls percentile report
        /// Created By  : Suvarna S.    Date : 17-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallProductionLevelReport()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsProductionLevel", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls Instances Of Items Billed By Quantity report
        /// Created By  : Suvarna S.    Date : 01-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallInstancesOfItemsBilledByQuantity()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsInstances", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function resets reportviewer and calls appropriate report in it.
        /// Created By  : Suvarna S.    Date : 27-Apr-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void LoadReport()
        {
            int x = Screen.PrimaryScreen.Bounds.Width - this.Width;
            int y = Screen.PrimaryScreen.Bounds.Height - this.Height;

            this.Location = new Point(x / 2, (y / 2) - 18);

            // Reset the report viewer
            this.rptViewer.Reset();

            // Set processing to local mode
            this.rptViewer.ProcessingMode = ProcessingMode.Local;

            // Get report path            
            string reportPath = Application.StartupPath;
            this.rptViewer.LocalReport.ReportPath = reportPath +
                "\\Reports\\" + this.reportName + ".rdlc";

            // Clear datasources if any
            this.rptViewer.LocalReport.DataSources.Clear();

            // Assign datasources to report
            switch (this.reportName)
            { 
                case ReportNameEnum.PercentileReport:
                    this.CallPercentileReport();
                    break;

                case ReportNameEnum.ProductionLevel:
                    this.CallProductionLevelReport();
                    break;

                case ReportNameEnum.ProductionLevelHourly:
                    this.CallProductionLevelReportHourly();
                    break;
                    
                case ReportNameEnum.InstancesOfItemsBilledByQuantity:
                    this.CallInstancesOfItemsBilledByQuantity();
                    break;

                case ReportNameEnum.ProductionLevelGraph:
                    this.CallProductionLevelReport();
                    break;

                default:
                    break;
            }

            //refresh viewer with above settings
            this.rptViewer.RefreshReport();

            this.rptViewer.Size = new Size(1230, 676);
        }

        #endregion Functions

        #region Events

        private void ReportViewerHorizontalForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.LoadReport();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ReportViewerHorizontalForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Events
    }
}