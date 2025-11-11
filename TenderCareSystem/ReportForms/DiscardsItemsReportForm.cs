using Microsoft.Reporting.WinForms;
using System;
using System.Collections;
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
    public partial class DiscardsItemsReportForm : Form
    {

        private DateTime fromDate;
        private DateTime toDate;

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        public DiscardsItemsReportForm()
        {
            InitializeComponent();
        }

        public DiscardsItemsReportForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void DiscardsItemsReportForm_Load(object sender, EventArgs e)
        {
            formLoad();
        }

        private void formLoad()
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BindCostCenter();
            ReportTypeCombo.SelectedIndex = 0;

        }
        private void BindCostCenter()
        {
            try
            {
                DataSet CustDivision = Common.Inline_Process("select Id,Division from CustomerDivision");
                if (CustDivision != null)
                {
                    DataTable CustDivisionDt = CustDivision.Tables[0];
                    DataRow row = CustDivisionDt.NewRow();
                    row["Id"] = 0;
                    row["Division"] = "All";
                    CustDivisionDt.Rows.InsertAt(row, 0);
                    this.cboDivision.DataSource = CustDivisionDt;
                    this.cboDivision.DisplayMember = "Division";
                    this.cboDivision.ValueMember = "Id";
                    this.cboDivision.SelectedValue = 0;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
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
            else
            {
                DataTable dt = BL.DiscardLinen.GetDiscardItemInCustomerReportData_07032025(
                    VC.ToInt32(this.cboCustomer.SelectedValue),
                    VC.ToInt32(this.cboDivision.SelectedValue),
                    this.fromDate,
                    this.toDate
                );

                //decimal totalWeight = 0;

                // Sum up total weight
                //foreach (DataRow dr in dt.Rows)
                //{
                //    decimal weight;
                //    if (decimal.TryParse(dr["NetWeight"].ToString(), out weight))
                //    {
                //        totalWeight += weight;
                //    }
                //}

                //DataTable dtCleanShipping = BL.Common.GetCostCenterWiseCleanShippingData(
                //    VC.ToInt32(this.cboCustomer.SelectedValue),
                //    VC.ToInt32(this.cboDivision.SelectedValue),
                //    this.fromDate,
                //    this.toDate
                //);

                // Add new column for comparison
                //dtCleanShipping.Columns.Add("ComparisionColumn", typeof(decimal));

                //foreach (DataRow dr in dtCleanShipping.Rows)
                //{
                //    decimal netWeight;
                //    if (decimal.TryParse(dr["NetWt"].ToString(), out netWeight) && netWeight > 0)
                //    {
                //        if (dr["Division"].ToString().Trim() == this.cboDivision.Text.Trim())
                //        {
                //            decimal divisionWeight = totalWeight; // Extract weight
                //            decimal comparisionPercentage = Math.Round((divisionWeight / netWeight) * 100, 2);
                //            dr["ComparisionColumn"] = comparisionPercentage;
                //        }
                //        else
                //        {
                //            dr["ComparisionColumn"] = 0;
                //        }
                //    }
                //    else
                //    {
                //        dr["ComparisionColumn"] = 0; // Default to 0 if `NetWt` is invalid or zero
                //    }
                //}

                DataSet dsDiscardItemList = new System.Data.DataSet();
                dsDiscardItemList.Tables.Add(dt);
                DataTable dtCleanShipping = new DataTable();
                dsDiscardItemList.Tables.Add(dtCleanShipping);

                DataTable GetCostCenterWiseSummary = new DataTable();

                 var StrValues1 = new string[] { "@customerID", "@costCenterId", "@fromdate", "@toDate" };
                 var ObjValues1 = new object[] { Convert.ToInt32(this.cboCustomer.SelectedValue), Convert.ToInt32(this.cboDivision.SelectedValue), dtpFromDate.Value, dtpToDate.Value };
                 DataSet GetCostCenterWiseSummaryDs = Common.Executeproc("GetCostCenterWiseTotalDiscard", StrValues1, ObjValues1);
                 GetCostCenterWiseSummary = GetCostCenterWiseSummaryDs.Tables[0];
                 dsDiscardItemList.Tables.Add(GetCostCenterWiseSummary.Copy());
                

                var StrValues = new string[] { "@customerID", "@costCenterId", "@fromdate", "@toDate" };
                var ObjValues= new object[] { Convert.ToInt32(this.cboCustomer.SelectedValue), Convert.ToInt32(this.cboDivision.SelectedValue), dtpFromDate.Value, dtpToDate.Value };
                DataSet TotalCleanShippingByItemDs = Common.Executeproc("TotalCleanShippingByItem", StrValues, ObjValues);
                DataTable TotalCleanShippingByItemDt  =TotalCleanShippingByItemDs.Tables[0];
                DataTable copiedTable = TotalCleanShippingByItemDt.Copy();
                copiedTable.TableName = "TotalCleanShippingByItem";  // or give it a unique name
                dsDiscardItemList.Tables.Add(copiedTable);
               

                if (ReportTypeCombo.SelectedIndex == 1)
                {
                    this.OpenReportViewer(Enums.ReportNameEnum.DiscardItemsReportNewByGrouping
                        , dsDiscardItemList);
                }
                else
                {
                    this.OpenReportViewer(Enums.ReportNameEnum.DiscardItemsReportNew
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void customLabel1_Click(object sender, EventArgs e)
        {

        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
