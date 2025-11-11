using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Reporting.WinForms;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.ReportForms
{
    public partial class InvoiceSummaryNewReportForm : Form
    {
                private DateTime fromDate;
        private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public InvoiceSummaryNewReportForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;

            if (Convert.ToDateTime(Convert.ToString(this.fromDate.ToShortDateString())) >
               Convert.ToDateTime(Convert.ToString(this.toDate.ToShortDateString())))
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            DataTable dt = BL.Invoice.GetNewBillingReport(this.fromDate, this.toDate);

            if (dt.Rows.Count > 0)
            {
                DataSet dsInvoiceDate = new DataSet();
                dsInvoiceDate.Tables.Add(dt);

                this.OpenReportViewer(Enums.ReportNameEnum.BillingAvendraNew, dsInvoiceDate);
            }

        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            //objReportViewerForm.TopMost = true;
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromDate", VC.ToString(this.fromDate.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.toDate.ToShortDateString())));
            // Return report parametes list
            return this.objReportParameterList;
        }

    }
}
