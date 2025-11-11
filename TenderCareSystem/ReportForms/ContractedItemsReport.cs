using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class ContractedItemsReport : Form
    {
        private DateTime selectedDate;
        private ReportNameEnum reportName;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private int customerId;

        #region Public Properties
        public ReportNameEnum ReportName
        {
            set
            {
                this.reportName = value;
            }
            get
            {
                return this.reportName;
            }
        }

        #endregion Public Properties

        public ContractedItemsReport()
        {
            InitializeComponent();
        }
        public ContractedItemsReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                this.selectedDate = this.dtpSelectDate.Value;
                this.GenerateReport();
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private DataTable getRptContractedLinenItemData (int customerId)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptContractedLinenItemData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = customerId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }


        private void GenerateReport()
        {
            try
            {

                this.customerId = Convert.ToInt32(this.cboCustomer.SelectedValue.ToString());
                DataTable dtFinalDataNewTable = new DataTable();


                dtFinalDataNewTable.Columns.Add("Customer");
                dtFinalDataNewTable.Columns.Add("Division");
                dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
                dtFinalDataNewTable.Columns.Add("LinenItemCategory");
                dtFinalDataNewTable.Columns.Add("ItemDescription");
                dtFinalDataNewTable.Columns.Add("ItemAbbreviation");
                dtFinalDataNewTable.Columns.Add("Department");
                dtFinalDataNewTable.Columns.Add("ACPW");
                dtFinalDataNewTable.Columns.Add("Created");
                dtFinalDataNewTable.Columns.Add("Modified");


                DataTable dt = getRptContractedLinenItemData(this.customerId);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //string Date = string.Empty;
                    double ACPWValue =0;
                    DataRow dataRowNew = dtFinalDataNewTable.NewRow();
                    dataRowNew["Customer"] = dt.Rows[i]["Customer"];
                    dataRowNew["Division"] = dt.Rows[i]["Division"];
                    dataRowNew["LinenItemCategoryID"] = dt.Rows[i]["LinenItemCategoryID"];
                    dataRowNew["LinenItemCategory"] = dt.Rows[i]["Category"];
                    dataRowNew["ItemDescription"] = dt.Rows[i]["LinenItem"];
                    dataRowNew["ItemAbbreviation"] = dt.Rows[i]["itemcode"];
                    dataRowNew["Department"] = dt.Rows[i]["Department"];
                    //double ACPWValue = Math.Round(Convert.ToDouble(dt.Rows[i]["ACPW"]),3);
                    //dataRowNew["ACPW"] = dt.Rows[i]["ACPW"];
                    try
                    {
                        ACPWValue = Math.Round(Convert.ToDouble(dt.Rows[i]["ACPW"]), 3);
                    }
                    catch (Exception ex)
                    {
                        ACPWValue = 0;
                        //the parseDouble failed and you need to handle it here
                        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                    }
                    //double ACPWValue = Double.Parse(dt.Rows[i]["ACPW"].ToString()); 
                    dataRowNew["ACPW"] = ACPWValue;
                    //Date = dt.Rows[i]["Created"].ToString(); 
                    dataRowNew["Created"] = dt.Rows[i]["Created"];
                    dataRowNew["Modified"] = dt.Rows[i]["ModifiedDate"];
                    dtFinalDataNewTable.Rows.Add(dataRowNew);
                }

                #region new table data

                #endregion

                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtFinalDataNewTable);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                    , dsProductionStatistics, 0, 0, 0);


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void GenerateReportNewTestingForQtyForNewTable()
        {
            try
            {

                DataTable dtFinalDataNewTable = new DataTable();

                #region new table data

                DataRow dataRowNew = dtFinalDataNewTable.NewRow();
                dataRowNew["LinenItemCategoryID"] = 32;
                dataRowNew["LinenItemCategory"] = "Linen Item Category";
                dataRowNew["ItemDescription"] = "Item Description";
                dataRowNew["ItemAbbreviation"] = "Item Abbreviation";
                dataRowNew["Department"] = "Department";
                dataRowNew["ACPW"] = 0;
                dataRowNew["Created"] = DateTime.Now;
                dataRowNew["Modified"] = DateTime.Now;
                dtFinalDataNewTable.Rows.Add(dataRowNew);

                #endregion

                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtFinalDataNewTable);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                    , dsProductionStatistics, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
       , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.CustomerID = this.customerId;
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.ContractedItemsReport;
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
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "FromDate", VC.ToString(this.selectedDate.ToShortDateString())));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "ToDate", VC.ToString(this.toDate.ToShortDateString())));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "TotalWeight", VC.ToString(totalWt)));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //   "WeightIgnored", VC.ToString(wtIgnored)));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //   "PercentageIgnored", VC.ToString(perIgnored)));
                //DateTime dt = new DateTime();

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "SelectedDate", VC.ToString(this.selectedDate.ToShortDateString())));

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private void ContractedItemsReport_Load(object sender, EventArgs e)
        {

            BL.Customer.FillCustomerCombobox(this.cboCustomer, false, Enums.SelectAllEnum.All);
            

        }


    }
}
