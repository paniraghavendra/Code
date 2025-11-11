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
    public partial class OtherItemsReport : Form
    {
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        public OtherItemsReport()
        {
            InitializeComponent();
        }

        public OtherItemsReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void SoilReceivingOtherItemsReport_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DataTable dtReportData = new DataTable();

            if (dtReportData != null)
            {
                dtReportData.Columns.Add("CustomerId");
                dtReportData.Columns.Add("CustomerDivisionID");
                dtReportData.Columns.Add("PickupNumber");
                dtReportData.Columns.Add("ItemTypeId");
                dtReportData.Columns.Add("ItemType");
                dtReportData.Columns.Add("CartId");
                dtReportData.Columns.Add("GrossWeight");
                dtReportData.Columns.Add("CustomerName");
            }

            //DataTable dt = BL.IncomingSoil.GetAllSoilReceivingOtherItems(Convert.ToDateTime(this.dtpFromDate.ToString()),Convert.ToDateTime(this.dtpToDate.ToString()),Convert.ToInt32(this.cboCustomer.SelectedValue.ToString()));

            DataTable dt = BL.IncomingSoil.GetAllSoilReceivingOtherItems();

            foreach (DataRow drDt in dt.Rows)
            {

                DataRow dr = dtReportData.NewRow();
                dr["CustomerId"] = drDt["CustomerID"].ToString();
                dr["CustomerDivisionID"] = drDt["CustomerID"].ToString();
                dr["PickupNumber"] = drDt["IncomingSoilNumber"].ToString();
                dr["ItemTypeId"] = drDt["TypeID"].ToString();
                

                if (drDt["TypeID"].ToString() == "1")
                {

                    dr["ItemType"] = "DISCARD";
                }
                else if (drDt["TypeID"].ToString() == "2")
                {
                    dr["ItemType"] = "STAINS";
                }
                else if (drDt["TypeID"].ToString() == "3")
                {
                    dr["ItemType"] = "TRASH";
                }
                else if (drDt["TypeID"].ToString() == "4")
                {
                    dr["ItemType"] = "OTHER";
                }


                dr["CartId"] = drDt["CartID"].ToString();
                dr["GrossWeight"] = drDt["GrossWeight"].ToString();
                dr["CustomerName"] = drDt["CustomerName"].ToString();

                dtReportData.Rows.Add(dr);

            }

            DataSet dsSoilReceivingOthersReport = new DataSet();
            dsSoilReceivingOthersReport.Tables.Add(dtReportData);
            this.OpenReportViewer(Enums.ReportNameEnum.SoilReceivingOtherItems
                   , dsSoilReceivingOthersReport, 0, 0, 0);
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.SoilReceivingOtherItems;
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
                    "FromDate", VC.ToString(this.dtpFromDate.ToString())));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "ToDate", VC.ToString(this.dtpToDate.ToString())));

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
