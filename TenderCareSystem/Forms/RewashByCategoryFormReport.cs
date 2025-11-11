using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class RewashByCategoryFormReport : Form
    {
        #region variable declaration
        private string caption = string.Empty;
        private string HeaderText = string.Empty;
        #endregion
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        public RewashByCategoryFormReport()
        {
            InitializeComponent();
        }
        public RewashByCategoryFormReport(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }
        private void RewashByCategoryFormReport_Load(object sender, EventArgs e)
        {
            try
            {
                string FormName = this.Text;
                this.Text = Classes.Common.FormCaption(this.caption) + "\\" + FormName;
                BindCustomerComboBox();
                BindCategoryCombo();
                BindIronerCombo();
                BindTowelFolderCombo();
                BindRewashTypeCombo();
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
                    this.CustCombo.DataSource = CustDsDt;
                    this.CustCombo.DisplayMember = "DeliverToName";
                    this.CustCombo.ValueMember = "Id";
                    this.CustCombo.SelectedValue = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        private void BindCategoryCombo()
        {
            DataSet ds1 = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds1 != null)
            {
                DataTable dt1 = ds1.Tables[0];
                if (dt1.Rows.Count > 0)
                {
                    DataRow row = dt1.NewRow();
                    row["Id"] = -1;
                    row["CategoryName"] = "All";
                    dt1.Rows.InsertAt(row, 0);
                    CategoryCombo.DataSource = dt1;
                    CategoryCombo.DisplayMember = "CategoryName";
                    CategoryCombo.ValueMember = "Id";
                    CategoryCombo.SelectedValue = -1;
                }
            }
        }
        private void BindIronerCombo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("--select--", 0);
            dt.Rows.Add("All", -1);

            for (int i = 1; i <= 15; i++)
            {
                dt.Rows.Add(i.ToString(), i);
            }

            IronerCombo.DataSource = dt;
            IronerCombo.DisplayMember = "Text";
            IronerCombo.ValueMember = "Value";

        }
        private void BindTowelFolderCombo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("--select--", 0);
            dt.Rows.Add("All", -1);

            for (int i = 1; i <= 15; i++)
            {
                dt.Rows.Add(i.ToString(), i);
            }

            FolderCombo.DataSource = dt;
            FolderCombo.DisplayMember = "Text";
            FolderCombo.ValueMember = "Value";
        }
        private void BindRewashTypeCombo()
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("All", -1);

            dt.Rows.Add("Stains", 1);
            dt.Rows.Add("Misfolds-wrinkles", 2);

            RewashTypeCombo.DataSource = dt;
            RewashTypeCombo.DisplayMember = "Text";
            RewashTypeCombo.ValueMember = "Value";
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValid())
                {
                    HeaderText = IronerCombo.SelectedValue.ToString() == "0" ? "Towel Folder" : "Ironer";
                    var StrValues = new string[] { "@CustomerId", "@CategoryId", "@RewashTypeId", "@Ironer", "@TowelFolder", "@fromdate", "@toDate" };
                    var ObjValues = new object[] { CustCombo.SelectedValue, CategoryCombo.SelectedValue, Convert.ToInt32(RewashTypeCombo.SelectedValue), IronerCombo.SelectedValue.ToString() == "0" ? (object)DBNull.Value : Convert.ToInt32(IronerCombo.SelectedValue), FolderCombo.SelectedValue.ToString() == "0" ? (object)DBNull.Value : Convert.ToInt32(FolderCombo.SelectedValue), dtpFromDate.Value, dtpToDate.Value };
                    DataSet ds=Common.Executeproc("GetRewashByCategoryReport", StrValues, ObjValues);
                    DataTable RewashDataByCategory=ds.Tables[0];
                    RewashDataByCategory.TableName = "RewashDataByCategory";
                    Decimal TotalRewashDataWeight = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalRewashWt"]);
                    Decimal TotalPillowslips = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalPillowslips"]);
                    Decimal TotalWashcloths = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalWashcloths"]);
                    Decimal TotalFlatwork = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalFlatwork"]);
                    Decimal TotalTowels = Convert.ToDecimal(ds.Tables[1].Rows[0]["TotalTowels"]);

                    var StrValues1 = new string[] { "@custID", "@fromdate", "@toDate" };
                    var ObjValues1 = new object[] { CustCombo.SelectedValue, dtpFromDate.Value, dtpToDate.Value };
                    DataSet ds1 = Common.Executeproc("GetCleanShippingData", StrValues1, ObjValues1);
                    DataTable TotalCleanShippingData=ds1.Tables[0];
                    TotalCleanShippingData.TableName = "TotalCleanShippingData";

                    TotalCleanShippingData.Columns.Add("TotalRewashWt", typeof(decimal));
                    TotalCleanShippingData.Columns.Add("TotalPillowslipsPercent", typeof(decimal));
                    TotalCleanShippingData.Columns.Add("TotalWashclothsPercent", typeof(decimal));
                    TotalCleanShippingData.Columns.Add("TotalFlatworkPercent", typeof(decimal));
                    TotalCleanShippingData.Columns.Add("TotalTowelsPercent", typeof(decimal));

                    TotalCleanShippingData.Columns.Add("PercentageOfRewashByTotalCleanShippingWt", typeof(decimal));

                    foreach (DataRow dr in TotalCleanShippingData.Rows)
                    {
                        decimal TotalCleanShippingWt;
                        if (decimal.TryParse(dr["TotalCleanShippingWt"].ToString(), out TotalCleanShippingWt) && TotalCleanShippingWt > 0)
                        {
                                decimal comparisionPercentage = Math.Round((TotalRewashDataWeight / TotalCleanShippingWt) * 100, 2);
                                dr["PercentageOfRewashByTotalCleanShippingWt"] = comparisionPercentage;
                                dr["TotalRewashWt"] = TotalRewashDataWeight;
                                dr["TotalPillowslipsPercent"] = Math.Round((TotalPillowslips / TotalCleanShippingWt) * 100, 2);
                                dr["TotalWashclothsPercent"] = Math.Round((TotalWashcloths / TotalCleanShippingWt) * 100, 2);
                                dr["TotalFlatworkPercent"] = Math.Round((TotalFlatwork / TotalCleanShippingWt) * 100, 2);
                                dr["TotalTowelsPercent"] = Math.Round((TotalTowels / TotalCleanShippingWt) * 100, 2); 
                        }
                        else
                        {
                            dr["PercentageOfRewashByTotalCleanShippingWt"] = 0;
                            dr["TotalRewashWt"] = TotalRewashDataWeight;
                            dr["TotalPillowslipsPercent"] = 0;
                            dr["TotalWashclothsPercent"] = 0;
                            dr["TotalFlatworkPercent"] = 0;
                            dr["TotalTowelsPercent"] = 0;
                        }
                    }
                    DataSet RewashData = new System.Data.DataSet();
                    RewashData.Tables.Add(RewashDataByCategory.Copy());
                    RewashData.Tables.Add(TotalCleanShippingData.Copy());
                    this.OpenReportViewer(Enums.ReportNameEnum.RewashByCategoryReport
                        , RewashData);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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
            if (IronerCombo.SelectedValue == null || IronerCombo.SelectedValue.ToString() == "0" && FolderCombo.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Please select either Ironer/Towel Folder.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IronerCombo.Focus();
                isValid = false;
                return isValid;
            }
            if (FolderCombo.SelectedValue == null || FolderCombo.SelectedValue.ToString() == "0" && IronerCombo.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Please select either Ironer/Towel Folder.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FolderCombo.Focus();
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
                "CustomerName", VC.ToString(this.CustCombo.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Category", VC.ToString(this.CategoryCombo.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "fromdate", VC.ToString(this.dtpFromDate.Value.ToString("MM/dd/yyyy"))));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "toDate", VC.ToString(this.dtpToDate.Value.ToString("MM/dd/yyyy"))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
              "RewashTypeId", VC.ToString(RewashTypeCombo.SelectedValue)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
              "HeaderText", HeaderText));


            // Return report parametes list
            return this.objReportParameterList;
        }

        private void IronerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IronerCombo.SelectedIndex > 0)
            {
                FolderCombo.Enabled = false;
            }
            else
            {
                FolderCombo.Enabled = true;
            }
        }

        private void FolderCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FolderCombo.SelectedIndex > 0)
            {
                IronerCombo.Enabled = false;
            }
            else
            {
                IronerCombo.Enabled = true;
            }
        }

        private void BulkUploadBtn_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
