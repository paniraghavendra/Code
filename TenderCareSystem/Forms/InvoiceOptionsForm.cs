using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// InvoiceOptionsForm.cs - File name : This class file is the code behind file 
    /// for InvoiceOptionsForm, which is used to display the options to generate invoices.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 03-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class InvoiceOptionsForm : Form
    {
        #region Variables

        private string caption = string.Empty;
        private int customerID = 0;
        private DateTime fromDate;
        private DateTime toDate;
        private string fromManifestNumber = string.Empty;
        private string toManifestNumber = string.Empty;
        private DataTable dtInvoice;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        #endregion Variables

        #region Constructors

        public InvoiceOptionsForm()
        {
            InitializeComponent();
        }

        public InvoiceOptionsForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does form load settings.
        /// Created By  : Suvarna S.    Date : 03-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
        }

        /// <summary>
        /// Function sets values to variable before getting data to generate invoices.
        /// Created By  : Suvarna S.    Date : 03-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.fromDate = this.dtpDateFrom.Value;
            this.toDate = this.dtpDateTo.Value;
            this.fromManifestNumber = this.txtManifestNumberFrom.Text.Trim();
            this.toManifestNumber = this.txtManifestNumberTo.Text.Trim();
        }

        /// <summary>
        /// Function returns comman separated values.
        /// Created By  : Suvarna S.    Date : 03-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtDetails">Datatablw with values</param>
        /// <param name="columnName">Column name to be comma separated values</param>
        /// <returns>string</returns>
        private string GetCommaSeperated(DataTable dtDetails, string columnName)
        {
            string ids = string.Empty;

            foreach (DataRow dtRow in dtDetails.Rows)
            {
                if (string.IsNullOrEmpty(ids))
                {
                    ids = Convert.ToString(dtRow[columnName]);
                }
                else
                {
                    ids = ids + "," + Convert.ToString(dtRow[columnName]);
                }
            }

            return ids;
        }

        /// <summary>
        /// Function sets values to variable, gets data from database 
        /// and passes all data to report viewer report 
        /// Created By  : Suvarna S.    Date : 03-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            this.SetValues();

            this.dtInvoice = new DataTable();
            this.dtInvoice = BL.Invoice.InvoiceSelect(this.customerID,
                this.fromDate, this.toDate, this.fromManifestNumber, this.toManifestNumber);

            DataSet dsInvoice = new DataSet();
            dsInvoice.Tables.Add(this.dtInvoice);

            this.OpenReportViewer(dsInvoice);
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 08-Feb-2012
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
                "FromDate", Convert.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", Convert.ToString(this.toDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "Customer", Convert.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "FromDM", Convert.ToString(this.txtManifestNumberFrom.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDM", Convert.ToString(this.txtManifestNumberTo.Text.Trim())));

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 03-January-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = Enums.ReportNameEnum.Invoice;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters();
            objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        #endregion Functions

        #region Events

        private void InvoiceOptionsForm_Load(object sender, EventArgs e)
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

        private void btnCancel_Click(object sender, EventArgs e)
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

        private void InvoiceOptionsForm_KeyDown(object sender, KeyEventArgs e)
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