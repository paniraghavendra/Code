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
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class AttemptReclaimVsReclaimedReportForm : Form
    {
        DateTime fromDate;
        DateTime toDate;
        int custId;
        int costCenterId;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;


        public AttemptReclaimVsReclaimedReportForm()
        {
            InitializeComponent();
        }

        public AttemptReclaimVsReclaimedReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void AttemptReclaimVsReclaimedReportForm_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            BL.Customer.FillCustomerCombobox(
                       this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.CustomerDivision.FillDivisionCombobox(
            this.cboDivision, true, Enums.SelectAllEnum.Select);
        }

        private void SetValues()
        {
            this.custId = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.costCenterId = VC.ToInt32(this.cboDivision.SelectedValue);
            this.fromDate = this.dtpFromDate.Value.Date;
            this.toDate = this.dtpToDate.Value.Date;

        }

        private bool validateData()
        {
            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return false;
            }


            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select customer");
                return false;
            }
            else if (this.cboDivision.SelectedIndex == 0)
            {
                MessageBox.Show("Please select cost center");
                return false;
            }


            return true;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (validateData())
            {
                this.SetValues();

                DataTable dtAttemptReclaimData = BL.OutgoingClean.GetAttemptReclaimDataForReport(this.custId,this.costCenterId,this.fromDate,this.toDate);

                DataTable dtReclaimedData = BL.OutgoingClean.GetCartPackerReclaimedDataForReport(this.custId, this.costCenterId, this.fromDate, this.toDate);


                // Add column only if it doesn't exist
                if (!dtAttemptReclaimData.Columns.Contains("NetWt"))
                    dtAttemptReclaimData.Columns.Add("NetWt", typeof(decimal));

                foreach (DataRow dr in dtAttemptReclaimData.Rows)
                {
                    // Ensure values are not DBNull before conversion
                    if (dr["LinenItemId"] == DBNull.Value || dr["Quantity"] == DBNull.Value)
                        continue;

                    int linenItemId = Convert.ToInt32(dr["LinenItemId"]);
                    int qty = Convert.ToInt32(dr["Quantity"]);

                    decimal acpwValue = BL.LinenItem.GetLinenItemACPWFromLinenId(linenItemId);
                    string linenCategory = BL.LinenItem.GetLinenItemCategoryFromLinenId(linenItemId);

                    decimal weight = this.CalculateWeight(acpwValue, qty);

                    dr["NetWt"] = weight;
                }

                DataSet dsReclaimDataReport = new System.Data.DataSet();
                dsReclaimDataReport.Tables.Add(dtAttemptReclaimData);
                dsReclaimDataReport.Tables.Add(dtReclaimedData);


                this.OpenReportViewer(Enums.ReportNameEnum.AttemptReclaimVsReclaimedReport
                , dsReclaimDataReport);


            }
        }

        private int CalculateWeight(decimal acpw, int qty)
        {
            return Convert.ToInt32(acpw * qty);
        }


        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.CustomerID = 0;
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
                "Customer", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate.Date.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate.Date.ToString("MM/dd/yyyy"))));


            // Return report parametes list
            return this.objReportParameterList;
        }
    }
}
