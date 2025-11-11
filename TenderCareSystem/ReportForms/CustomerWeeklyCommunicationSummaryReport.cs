using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.ReportForms
{
    public partial class CustomerWeeklyCommunicationSummaryReport : Form
    {
        #region variable declaration
        private string caption = string.Empty;
        private string HeaderText = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        #endregion

        public CustomerWeeklyCommunicationSummaryReport()
        {
            InitializeComponent();
        }

        public CustomerWeeklyCommunicationSummaryReport(object sender, EventArgs e)
        {
            string FormName = this.Text;
            this.Text = Classes.Common.FormCaption(this.caption) + "\\" + FormName;
            BindCustomerComboBox();
        }

        private void BindCustomerComboBox()
        {
            try
            {
                DataSet CustDs = Common.Inline_Process("select Id,DeliverToName from Customer where ([Status] <> 2  and [IsDeleted] = 0) order by DeliverToName asc");
                if (CustDs != null)
                {
                    DataTable CustDsDt = CustDs.Tables[0];
                    DataRow row = CustDsDt.NewRow();
                    row["Id"] = -1;
                    row["DeliverToName"] = "--Select--";
                    CustDsDt.Rows.InsertAt(row, 0);
                    this.cboCustomer.DataSource = CustDsDt;
                    this.cboCustomer.DisplayMember = "DeliverToName";
                    this.cboCustomer.ValueMember = "Id";
                    this.cboCustomer.SelectedValue = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool IsValid()
        {
            bool isValid = true;
            if (this.dtpFromDate.Value > this.dtpToDate.Value)
            {
                MessageBox.Show("From date can not be greater than to date.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return isValid;
            }
            if (Convert.ToInt32(this.cboCustomer.SelectedValue)==-1)
            {
                MessageBox.Show("Please select a customer.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return isValid;
            }
            TimeSpan span = dtpToDate.Value.Date - dtpFromDate.Value.Date;
            if (span.Days != 6)
            {
                MessageBox.Show("Please select exactly 7 days (weekly range).", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isValid = false;
                return isValid;
            }
            return isValid;
        }

        private void CustomerWeeklyCommunicationSummaryReport_Load(object sender, EventArgs e)
        {

        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.CustomerID = 0;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset);
            objReportViewerForm.Show();
        }

        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", VC.ToString(this.cboCustomer.Text.Trim())));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.dtpFromDate.Value.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.dtpToDate.Value.ToString("MM/dd/yyyy"))));

            // Return report parametes list
            return this.objReportParameterList;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }
    }
}
