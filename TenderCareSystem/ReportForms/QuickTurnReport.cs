using Microsoft.Reporting.WinForms;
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
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class QuickTurnReport : Form
    {
        private string customerName = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        DateTime FromDate;
        DateTime ToDate;
        int custID = 0;

        public QuickTurnReport()
        {
            InitializeComponent();
        }

        public QuickTurnReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void QuickTurnReport_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
            BindCustomerComboBox();
            //BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
        }
        private void BindCustomerComboBox()
        {
            try
            {
                DataSet CustDs = Common.Inline_Process("select Id,DeliverToName from Customer where ([Status] <> 2  and [IsDeleted] = 0) ORDER BY [DeliverToName]");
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
        private bool validateSelection()
        {
            bool flag = true;
            string startTime = "05:00:00";
            TimeSpan timeToAdd = TimeSpan.Parse(startTime);

            // Adding time to FromDate
            this.FromDate = this.dtpFromDate.Value.Date.Add(timeToAdd);

            // Adding time to ToDate
            this.ToDate = this.dtpToDate.Value.Date.Add(timeToAdd);


            // Validate date range
            if (this.FromDate > this.ToDate)
            {
                MessageBox.Show("From date must be before or equal to To date.", "Date Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                flag = false;
            }
           

            return flag;

        }

        private void ShowReportData()
        {
            DataTable dtReportData = new DataTable();

            if (dtReportData != null)
            {
                dtReportData.Columns.Add("ManifestNumber");
                dtReportData.Columns.Add("DateCreated");
                dtReportData.Columns.Add("CustomerName");
                dtReportData.Columns.Add("BillableCartCount");
                dtReportData.Columns.Add("BillablePoundage");
                dtReportData.Columns.Add("NonBillableCartCount");
                dtReportData.Columns.Add("NonBillablePoundage");
            }

            //DataTable dt = BL.IncomingSoil.GetAllSoilReceivingOtherItems(Convert.ToDateTime(this.dtpFromDate.ToString()),Convert.ToDateTime(this.dtpToDate.ToString()),Convert.ToInt32(this.cboCustomer.SelectedValue.ToString()));

            this.custID = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.customerName = this.cboCustomer.Text.Trim();

            DataTable dt = BL.IncomingSoil.GetQuickTurnReport(this.custID,this.FromDate,this.ToDate);

            foreach (DataRow drDt in dt.Rows)
            {

                DataRow dr = dtReportData.NewRow();
                dr["ManifestNumber"] = drDt["ManifestNumber"].ToString();
                dr["DateCreated"] = drDt["DateCreated"].ToString();
                dr["CustomerName"] = drDt["CustomerName"].ToString();
                dr["BillableCartCount"] = drDt["BillableCartCount"].ToString();
                dr["BillablePoundage"] = drDt["BillablePoundage"].ToString();
                dr["NonBillableCartCount"] = drDt["NonBillableCartCount"].ToString();
                dr["NonBillablePoundage"] = drDt["NonBillablePoundage"].ToString();

                dtReportData.Rows.Add(dr);

            }

            DataSet dsSoilReceivingOthersReport = new DataSet();
            dsSoilReceivingOthersReport.Tables.Add(dtReportData);
            this.OpenReportViewer(Enums.ReportNameEnum.SoilReceivingOtherItems
                   , dsSoilReceivingOthersReport, 0, 0, 0);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.customerName = cboCustomer.SelectedText;

                if (this.validateSelection())
                {
                    ShowReportData();
                }

            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
           
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
          , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.QuickTurnReport;
                objReportViewerForm.PickUpDate = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters(
                    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                objReportViewerForm.Show();

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private List<ReportParameter> GetReportParameters(
           int cartCount, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();

                //DateTime dt = new DateTime();
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "customerName", VC.ToString(this.customerName)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "FromDate", VC.ToString(this.FromDate.Date.ToString("dd/MM/yyyy"))));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "ToDate", VC.ToString(this.ToDate.Date.ToString("dd/MM/yyyy"))));

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }
    }
}
