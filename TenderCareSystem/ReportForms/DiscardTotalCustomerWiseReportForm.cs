using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Forms;


namespace TenderCareSystem.ReportForms
{
    public partial class DiscardTotalCustomerWiseReportForm: Form
    {
        #region variable declaration
        private string caption = string.Empty;
        private string HeaderText = string.Empty;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        #endregion

        public DiscardTotalCustomerWiseReportForm()
        {
            InitializeComponent();
        }
        public DiscardTotalCustomerWiseReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        private void DiscardTotalCustomerWiseReportForm_Load(object sender, EventArgs e)
        {
            string FormName = this.Text;
            this.Text = Classes.Common.FormCaption(this.caption) + "\\" + FormName;
            BindCustomerComboBox();
            BindCostCenter();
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
                    row["DeliverToName"] = "All";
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
        private void BindCostCenter()
        {
            try
            {
                DataSet CustDivision = Common.Inline_Process("select Id,Division from CustomerDivision");
                if (CustDivision != null)
                {
                    DataTable CustDivisionDt = CustDivision.Tables[0];
                    this.cboDivision.DataSource = CustDivisionDt;
                    this.cboDivision.DisplayMember = "Division";
                    this.cboDivision.ValueMember = "Id";
                    this.cboDivision.SelectedValue = 1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (IsValid())
            {
                var StrValues1 = new string[] { "@customerID", "@costCenterId", "@fromdate", "@toDate" };
                var ObjValues1 = new object[] { Convert.ToInt32(this.cboCustomer.SelectedValue), Convert.ToInt32(this.cboDivision.SelectedValue), dtpFromDate.Value, dtpToDate.Value };
                DataSet ds1 = Common.Executeproc("GetDiscardsItemsReportCustomerWise", StrValues1, ObjValues1);
                this.OpenReportViewer(Enums.ReportNameEnum.DiscardForAllCustomers
                        , ds1);
            }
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
            return isValid;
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
                "CostCenter", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.dtpFromDate.Value.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.dtpToDate.Value.ToString("MM/dd/yyyy"))));


            // Return report parametes list
            return this.objReportParameterList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
