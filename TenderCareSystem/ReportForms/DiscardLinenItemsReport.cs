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
    public partial class DiscardLinenItemsReport : Form
    {
        private DateTime fromDate;
        private DateTime toDate;
        private Enums.OtherLinenTypeEnum reportEnum;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public DiscardLinenItemsReport()
        {
            InitializeComponent();
        }

        public DiscardLinenItemsReport(string menuname,Enums.OtherLinenTypeEnum reportName)
        {
            InitializeComponent();
            this.reportEnum = reportName;
            //this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

            if (reportName.ToString() == Enums.OtherLinenTypeEnum.Discards.ToString())
            {
                this.Text = Classes.Common.FormCaption(menuname + "\\" + "Discards Report");
            }
            else
            {
                this.Text = Classes.Common.FormCaption(menuname + "\\" + "Rewash Report");
            }
        }

        private void DiscardLinenItemsReport_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void formLoad()
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.Select, 0);

        }

        private void SetValues()
        {
            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SetValues();

            if (this.fromDate > this.toDate)
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }


            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select customer");
            }
            else if (this.cboDivision.SelectedIndex == 0)
            {
                MessageBox.Show("Please select cost center");
            }
            else
            {
                DataTable dt = new DataTable();
                if (reportEnum == OtherLinenTypeEnum.Discards)
                {
                    dt = BL.DiscardLinen.GetDiscardRewashItemsReportData(VC.ToInt32(this.cboCustomer.SelectedValue), VC.ToInt32(this.cboDivision.SelectedValue), this.fromDate, this.toDate, 1);
                }
                else
                {
                    dt = BL.DiscardLinen.GetDiscardRewashItemsReportData(VC.ToInt32(this.cboCustomer.SelectedValue), VC.ToInt32(this.cboDivision.SelectedValue), this.fromDate, this.toDate, 2);
                }

                dt.Columns.Add("RewashType");
                foreach (DataRow dr in dt.Rows)
                {
                    int rewashTypeValue;
                    if (int.TryParse(dr["RewashTypeId"].ToString(), out rewashTypeValue))
                    {
                        // Convert integer value to enum and then to string
                        if (Enum.IsDefined(typeof(OtherLinenTypeEnum), rewashTypeValue))
                        {
                            dr["RewashType"] = ((OtherLinenTypeEnum)rewashTypeValue).ToString();
                        }
                    }
                }

                DataTable dtCleanShipping = BL.Common.GetCostCenterWiseCleanShippingData(VC.ToInt32(this.cboCustomer.SelectedValue), VC.ToInt32(this.cboDivision.SelectedValue), this.fromDate, this.toDate);

                DataSet dsDiscardItemList = new System.Data.DataSet();
                dsDiscardItemList.Tables.Add(dt);
                dsDiscardItemList.Tables.Add(dtCleanShipping);

                if (reportEnum == OtherLinenTypeEnum.MissFold)
                {
                    this.OpenReportViewer(Enums.ReportNameEnum.RewashLinenItemsReport
                        , dsDiscardItemList);

                }
                else
                {
                    this.OpenReportViewer(Enums.ReportNameEnum.DiscardsLinenItemsReport
                        , dsDiscardItemList);

                }

            }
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
                "CustomerName", VC.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CostCenter", VC.ToString(this.cboDivision.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromdate", VC.ToString(this.fromDate.Date.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.toDate.Date.ToString("MM/dd/yyyy"))));


            // Return report parametes list
            return this.objReportParameterList;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
