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
    public partial class LinenItemReportForm : Form
    {

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public LinenItemReportForm()
        {
            InitializeComponent();
        }

        public LinenItemReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void LinenItemReportForm_Load(object sender, EventArgs e)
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

        private void OnFormLoad()
        {
            //this.dtpFromDate.Value = DateTime.Now.Date.AddDays(-90);
          
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(this.cboCustomer.SelectedIndex >0){
                DataTable dt = BL.LinenItem.GetLinenItemInCustomerContractList(VC.ToInt32(this.cboCustomer.SelectedValue));

                DataSet dsLinenItemList = new System.Data.DataSet();
                dsLinenItemList.Tables.Add(dt);

                this.OpenReportViewer(Enums.ReportNameEnum.LinenItemList
                    , dsLinenItemList);
            }
            else{
                MessageBox.Show("Please select customer");
            }
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            //Added by Umesh on 25/01/2023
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
           
            // Return report parametes list
            return this.objReportParameterList;
        }

    }
}
