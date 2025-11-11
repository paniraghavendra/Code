using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// CartManualTransferForm.cs - File name : This class file is the code behind file 
    /// for CartManualTransferForm, which is used select options for manual transfer
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 29-Sept-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartManualTransferForm : Form
    {
        #region Private variables

        private DateTime fromDate;
        private DateTime toDate;
        private int weighmasterID = 0;        
        private DataTable dtCartInfo;
        private DataSet dsCartInfo;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        #endregion Private variables

        #region Constructors

        public CartManualTransferForm()
        {
            InitializeComponent();
        }

        public CartManualTransferForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }
        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to variables
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (this.cboWeighmaster.SelectedIndex != 0)
            {
                this.weighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
            }
            else
            {
                this.weighmasterID = 0;
            }            
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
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
                "Weighmaster", VC.ToString(this.cboWeighmaster.Text.Trim())));           

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = Enums.ReportNameEnum.CartManualTransfer;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters();
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function displays message if there is no data to print
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
        }

        /// <summary>
        /// Function sets report options and call report viewer to view report
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            this.SetValues();

            if (Convert.ToDateTime(Convert.ToString(this.fromDate.ToShortDateString())) >
                Convert.ToDateTime(Convert.ToString(this.toDate.ToShortDateString())))
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            if (this.cboWeighmaster.SelectedIndex != 0)
            {
                this.dtCartInfo = BL.CartTracking.GetCartLocationManualTransferInformation(
                    this.fromDate, this.toDate, this.weighmasterID);
            }
            else
            {
                this.dtCartInfo = BL.CartTracking.GetCartLocationManualTransferInformationForDate(
                    this.fromDate, this.toDate);
            }

            if ((this.dtCartInfo != null) &&
                (this.dtCartInfo.Rows.Count > 0))
            {
                this.dsCartInfo = new System.Data.DataSet();
                this.dsCartInfo.Tables.Add(this.dtCartInfo);

                this.OpenReportViewer(Enums.ReportNameEnum.CartHistory
                    , this.dsCartInfo);
            }
            else
            {
                this.DisplayMessage();
            }
        }

        #endregion Functions

        #region Events

        private void CartManualTransferForm_Load(object sender, EventArgs e)
        {
            try
            {
                BL.User.FillUserComboboxForWM(
                    this.cboWeighmaster, true, Enums.SelectAllEnum.All);                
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

        private void CartManualTransferForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.btnClose.PerformClick();
                        break;

                    default:
                        break;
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