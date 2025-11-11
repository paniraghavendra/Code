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
    public partial class CartDumpingReportForm : Form
    {
        string selectedDate = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        DateTime dtFromDate;
        DateTime dtToDate;

        public CartDumpingReportForm()
        {
            InitializeComponent();
        }

        public CartDumpingReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }
        private void AMToPMConversionForHrs()
        {
            for (int i = 1; i <= 12; i++)
            {
                cboFromDateTimeHrs.Items.Add(i.ToString("00"));
                cboTodateHrs.Items.Add(i.ToString("00"));
            }
            // AM/PM
            cmbFromAmPm.Items.Add("AM");
            cmbFromAmPm.Items.Add("PM");
            cmbToAmPm.Items.Add("AM");
            cmbToAmPm.Items.Add("PM");

            
        }

        private void CartDumpingReportForm_Load(object sender, EventArgs e)
        {
            AMToPMConversionForHrs();
            this.cboFromDateTimeHrs.SelectedIndex = 5;
            this.cboFromDateTimeMins.SelectedIndex = 0;
            this.cboTodateHrs.SelectedIndex = 5;
            this.cboTodateMins.SelectedIndex = 0;
            cmbFromAmPm.SelectedItem = "PM";
            cmbToAmPm.SelectedItem = "AM";
            this.dtpToDate.Value = DateTime.Now.AddDays(+1);

            if (DateTime.Now.Hour < 5)
            {
                this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
                this.dtpToDate.Value = DateTime.Now;
            }
        }

        private void btnGenerateNewReport_Click(object sender, EventArgs e)
        {


            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            int fromHour = int.Parse(cboFromDateTimeHrs.SelectedItem.ToString());
            int toHour = int.Parse(cboTodateHrs.SelectedItem.ToString());

            string fromAmPm = cmbFromAmPm.SelectedItem.ToString();
            string toAmPm = cmbToAmPm.SelectedItem.ToString();

            if (fromAmPm == "PM" && fromHour != 12) fromHour += 12;
            if (fromAmPm == "AM" && fromHour == 12) fromHour = 0;

            if (toAmPm == "PM" && toHour != 12) toHour += 12;
            if (toAmPm == "AM" && toHour == 12) toHour = 0;

            int fromMinute = int.Parse(cboFromDateTimeMins.SelectedItem.ToString());
            int toMinute = int.Parse(cboTodateMins.SelectedItem.ToString());


            DateTime fromDateTime = fromDate.AddHours(fromHour).AddMinutes(fromMinute);
            DateTime toDateTime = toDate.AddHours(toHour).AddMinutes(toMinute);

            this.dtFromDate=fromDateTime;
            this.dtToDate = toDateTime;
            //when user click on generate button. it will get the data in datatable.
            //this.selectedDate = this.dtpFromDate.Value.ToShortDateString();
            DataSet ds = BL.Cart.GetCartDumpingReportHourlyUpdated(fromDateTime, toDateTime);

            //DataSet dsCartHistoryInformation = new System.Data.DataSet();
            //dsCartHistoryInformation.Tables.Add(dt);

            this.OpenReportViewer(Enums.ReportNameEnum.CartDumpingReport
                , ds);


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
                "fromDate", VC.ToString(this.dtFromDate.ToString("MM/dd/yyyy hh:mm:ss tt"))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.dtToDate.ToString("MM/dd/yyyy hh:mm:ss tt"))));
            return this.objReportParameterList;
        }
    }
}
