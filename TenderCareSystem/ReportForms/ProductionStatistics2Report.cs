using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class ProductionStatistics2Report : Form
    {
        #region Private variables
        private DateTime selectedDate;
        private DateTime previousDate;
        private DateTime lastMonthDate;
        private DateTime lastMonthLastDate;
        private DateTime lastMonthFirstDate;
        private DateTime currentDateTime;
        private DateTime ActualDate;
        //private DataSet dsIncomingSoil;
        //private DataTable dtIncomingSoil;
        private string fromDate = string.Empty;
        private string toDate = string.Empty;
        private string startTime = string.Empty;
        private string endTime = string.Empty;
        private string customerName = string.Empty;
        private string customerDivisionName = string.Empty;
        //private int customerID = 0;
        //private int customerDivisionID = 0;
        private string caption = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        //private int roomsQty;
        //private int driverID = 0;
        //private int weightmasterID = 0;
        private ReportNameEnum reportName;

        //private DataSet dsOutgoingClean;
        //private DataTable dtOutgoingClean;
        //private DataSet dsSoilCleanCorrelation;
        //private DataTable dtSoilCleanCorrelation;
        private double totalNetWt = 0;
        private double totalQty = 0;
        private double totalQty_FlatSheets = 0;
        private double totalQty_FittedSheets = 0;
        private double totalQty_pillowSlips = 0;
        private double totalQty_DuvetCovers = 0;
        private double totalQty_towels = 0;
        private double totalQty_washClothes = 0;
        private double totalQty_towels_spa = 0;
        private double totalQty_washClothes_spa = 0;

        private double totalNetWt_FlatSheets = 0;
        private double totalNetWt_FittedSheets = 0;
        private double totalNetWt_pillowSlips = 0;
        private double totalNetWt_DuvetCovers = 0;
        private double totalNetWt_towels = 0;
        private double totalNetWt_washClothes = 0;
        private double totalNetWt_towels_spa = 0;
        private double totalNetWt_washClothes_spa = 0;
        private double totalNetWtForAllLIC = 0;
        private double totalQtyForAllLIC = 0;


        #endregion Private variables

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

        public ProductionStatistics2Report()
        {
            InitializeComponent();
        }
        public ProductionStatistics2Report(string menuName)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }
        private void ProductionStatistics2Report_Load(object sender, EventArgs e)
        {
            try
            {
                  this.OnFormLoad();
            }
            catch (Exception ex)
            {                
                  Common.DisplayError(ex);
            }
        }

        private void OnFormLoad()
        {

            txtSoilFactor.Text = BL.Common.GetSoilFactorValue();
            
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);

            //this.dtpSelectDate.Value = DateTime.Now.AddDays(-1);
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                //Umesh - uncomment the below line
                //this.previousDate = DateTime.Now.AddDays(-1);
                this.previousDate = DateTime.Now.AddDays(-1);
                this.selectedDate = this.dtpSelectDate.Value;
                //this.GenerateReportNewTesting();
                //this.GenerateReportNewTestingForQty();
                this.GenerateReportNewTestingForQtyForNewTable();
            }
            catch (Exception ex)
            {                
                  Common.DisplayError(ex);
            }
        }

        
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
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

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        /// <param name="totalWt">Data to display in report</param>
        /// <param name="wtIgnored">Data to display in report</param>
        /// <param name="perIgnored">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                //ReportViewerHorizontalForm objReportViewerForm = new ReportViewerHorizontalForm();
                //objReportViewerForm.ReportName = objRptName;
                //objReportViewerForm.DsReportData = dsReportDataset;
                //objReportViewerForm.ReportParameters = this.GetReportParameters(
                //    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                //objReportViewerForm.TopMost = true;
                //objReportViewerForm.Show();

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.ProductionStatisticsReport2;
                objReportViewerForm.PickUpDate = DateTime.Now;
                //objReportViewerForm.IncomingSoilNumber = dsOutgoingClean.Tables[0].Rows[0]["ManifestNumber"].ToString();
                //objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);

                //this.customerName = this.cboCustomer.Text.Trim();
                //objReportViewerForm.CustomerID = this.customerID;
                //objReportViewerForm.CustomerName = this.cboCustomer.Text.Trim();
                //objReportViewerForm.DivisionID = this.customerDivisionID;
                //objReportViewerForm.WeighmasterID = this.weightmasterID;
                //objReportViewerForm.DriverID = this.driverID;
                objReportViewerForm.ReportParameters = this.GetReportParameters(
                    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                objReportViewerForm.Show();



            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtManifestedReportData">Datatable to create its structure</param>
        /// <returns>DataTable</returns>
        private DataTable GetReportDatatableStructure(DataTable dtManifestedReportData)
        {
            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("SeqNo");
            dtManifestedReportData.Columns.Add("Customer");
            dtManifestedReportData.Columns.Add("Division");
            dtManifestedReportData.Columns.Add("Category");
            dtManifestedReportData.Columns.Add("LinenItem");
            dtManifestedReportData.Columns.Add("LinenItemCode");
            dtManifestedReportData.Columns.Add("AvgCleanPcWeight");
            dtManifestedReportData.Columns.Add("PercentileByWeight", typeof(System.Double));
            dtManifestedReportData.Columns.Add("TotalPercentage", typeof(System.Double));
            dtManifestedReportData.Columns.Add("OutgoingCleanNumber");
            dtManifestedReportData.Columns.Add("HumanReadableCartID");
            dtManifestedReportData.Columns.Add("MachineReadableCartID");
            dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedReportData.Columns.Add("Quanity");
            dtManifestedReportData.Columns.Add("OutgoingCleanLinenItemsNetWeight");
            dtManifestedReportData.Columns.Add("SubtotalID");
            dtManifestedReportData.Columns.Add("SubtotalAmount");
            dtManifestedReportData.Columns.Add("IsSingleItem");
            dtManifestedReportData.Columns.Add("OutgoingCleanLinenItemsIsDeleted");
            dtManifestedReportData.Columns.Add("CustomerID");
            dtManifestedReportData.Columns.Add("CustomerDivisionID");
            dtManifestedReportData.Columns.Add("LinenItemCategoryID");
            dtManifestedReportData.Columns.Add("GrossWeight");
            dtManifestedReportData.Columns.Add("TareWeight");
            dtManifestedReportData.Columns.Add("OutgoingCleanNetWeight", typeof(System.Double));
            dtManifestedReportData.Columns.Add("Manifested");
            dtManifestedReportData.Columns.Add("OutgoingCleanIsDeleted");
            dtManifestedReportData.Columns.Add("UserID");
            dtManifestedReportData.Columns.Add("Name");
            dtManifestedReportData.Columns.Add("DateTimeProcessed");
            dtManifestedReportData.Columns.Add("CartColor");
            dtManifestedReportData.Columns.Add("AuditorWeight");
            dtManifestedReportData.Columns.Add("AuditorWeightName");
            dtManifestedReportData.Columns.Add("WeightAuditDate");
            dtManifestedReportData.Columns.Add("AuditorPrices");
            dtManifestedReportData.Columns.Add("AuditorPricesName");
            dtManifestedReportData.Columns.Add("PricesAuditDate");
            dtManifestedReportData.Columns.Add("SampleSize");

            return dtManifestedReportData;
        }
        private void GenerateReportNew()
        {
            #region declaration

            TimeSpan newTime = new TimeSpan(5, 0, 0);
            this.lastMonthDate = DateTime.Now.AddDays(-30);
            this.lastMonthDate = this.lastMonthDate.Date + newTime;
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();

            #endregion
 
            #region DataTable definition
            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            #endregion

            #region Get production statistics for last 30 days
            //getting the all data for last 30 days

            dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
                this.lastMonthDate, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsForLast30Days);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double PercentageByWtFlatSheets = Math.Round((totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            double PercentageByWtFittedSheets = Math.Round((totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            double PercentageByWtPillowSlips = Math.Round((totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            double PercentageByWtDuvetCovers = Math.Round((totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            double PercentageByWtTowelsWo = Math.Round((totalNetWt_towels / totalNetWt) * 100, 1);
            double PercentageByWtWashClothes = Math.Round((totalNetWt_washClothes / totalNetWt) * 100, 1);

            double PercentageByQtyFlatSheets = Math.Round((totalQty_FlatSheets / totalQty) * 100, 1);
            double PercentageByQtyFittedSheets = Math.Round((totalQty_FittedSheets / totalQty) * 100, 1);
            double PercentageByQtyPillowSlips = Math.Round((totalQty_pillowSlips / totalQty) * 100, 1);
            double PercentageByQtyDuvetCovers = Math.Round((totalQty_DuvetCovers / totalQty) * 100, 1);
            double PercentageByQtyTowelsWo = Math.Round((totalQty_towels / totalQty) * 100, 1);
            double PercentageByQtyWashClothes = Math.Round((totalQty_washClothes / totalQty) * 100, 1);

            #endregion

            #region Get production statistics for yesterday
            //getting data of yesterday to calculate target values
            //dtProductionStatisticsYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectNew(
            //    this.previousDate.Date);

            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
                this.previousDate.Date, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            double totalNetWt_towels1 = this.totalNetWt_towels;
            double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            double totalNetQty_towels1 = this.totalQty_towels;
            double totalNetQty_washClothes1 = this.totalQty_washClothes;

            #endregion

            #region Calculating target value

            double FlatSheetsWtTargetValue = Math.Round((PercentageByWtFlatSheets / 100) * totalNetWt);
            double FittedSheetsWtTargetValue = Math.Round((PercentageByWtFittedSheets / 100) * totalNetWt);
            double PillowSlipsWtTargetValue = Math.Round((PercentageByWtPillowSlips / 100) * totalNetWt);
            double DuvetCoversWtTargetValue = Math.Round((PercentageByWtDuvetCovers / 100) * totalNetWt);
            double TowelWoWtTargetValue = Math.Round((PercentageByWtTowelsWo / 100) * totalNetWt);
            double WashClothesWtTargetValue = Math.Round((PercentageByWtWashClothes / 100) * totalNetWt);


            double FlatSheetsQtyTargetValue = Math.Round((PercentageByQtyFlatSheets / 100) * totalQty);
            double FittedSheetsQtyTargetValue = Math.Round((PercentageByQtyFittedSheets / 100) * totalQty);
            double PillowSlipsQtyTargetValue = Math.Round((PercentageByQtyPillowSlips / 100) * totalQty);
            double DuvetCoversQtyTargetValue = Math.Round((PercentageByQtyDuvetCovers / 100) * totalQty);
            double TowelWoQtyTargetValue = Math.Round((PercentageByQtyTowelsWo / 100) * totalQty);
            double WashClothesQtyTargetValue = Math.Round((PercentageByQtyWashClothes / 100) * totalQty);

            #endregion

            #region Get production statistics for selected date

            dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            this.selectedDate.Date + newTime, DateTime.Now);

            GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double FlatSheetsWtActual = Math.Round((this.totalNetWt_FlatSheets / totalNetWt_FlatSheets1) * 100);
            double FittedSheetsWtActual = Math.Round((this.totalNetWt_FittedSheets / totalNetWt_FittedSheets1) * 100);
            double PillowSlipsWtActual = Math.Round((this.totalNetWt_pillowSlips / totalNetWt_pillowSlips1) * 100);
            double DuvetCoversWtActual = Math.Round((this.totalNetWt_DuvetCovers / totalNetWt_DuvetCovers1) * 100);
            double TowelWoWtActual = Math.Round((this.totalNetWt_towels / totalNetWt_towels1) * 100);
            double WashClothesWtActual = Math.Round((this.totalNetWt_washClothes / totalNetWt_washClothes1) * 100);


            double FlatSheetsQtyActual = Math.Round((this.totalQty_FlatSheets / totalNetWt_FlatSheets1) * 100);
            double FittedSheetsQtyActual = Math.Round((this.totalQty_FittedSheets / totalNetWt_FittedSheets1) * 100);
            double PillowSlipsQtyActual = Math.Round((this.totalQty_pillowSlips / totalNetWt_pillowSlips1) * 100);
            double DuvetCoversQtyActual = Math.Round((this.totalQty_DuvetCovers / totalNetWt_DuvetCovers1) * 100);
            double TowelWoQtyActual = Math.Round((this.totalQty_towels / totalNetWt_towels1) * 100);
            double WashClothesQtyActual = Math.Round((this.totalQty_washClothes / totalNetWt_washClothes1) * 100);

            #endregion

            #region preparing data for report

            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_DuvetCovers);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);





            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_towels);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_pillowSlips);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_FlatSheets);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(FittedSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_FittedSheets);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(WashClothesWtActual);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_washClothes);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = 100;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);




            #endregion

            // Generate dataset to send to report
            DataSet dsProductionStatistics = new System.Data.DataSet();
            dsProductionStatistics.Tables.Add(dtFinalData);

            // Call report viewer form
            this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                , dsProductionStatistics, 0, 0, 0);

        }

        private void GenerateReportNewTesting()
        {
            #region declaration

            TimeSpan newTime = new TimeSpan(5, 0, 0);
            this.lastMonthDate = this.dtpSelectDate.Value;

            this.lastMonthDate = this.lastMonthDate.AddDays(-29);
            this.lastMonthDate = this.lastMonthDate.Date + newTime;
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();

            #endregion

            #region DataTable definition
            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            #endregion

            #region Get production statistics for last 30 days
            //getting the all data for last 30 days

            dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
                this.lastMonthDate, this.selectedDate.Date + newTime);


            DataTable dtProductionStatisticsFromCleanShipping = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.lastMonthDate), Convert.ToDateTime(this.selectedDate), 0, 0);

            double TotalNetWt = 0;
            double TotalQty = 0;
            foreach (DataRow dtRow in dtProductionStatisticsFromCleanShipping.Rows)
            {
                double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
                double CartQty = Convert.ToDouble(dtRow["CartCount"]);
                TotalNetWt = TotalNetWt + NetWt;
                TotalQty = TotalQty + CartQty;
            }

            double AvgTotalNetWt = TotalNetWt / 30;
            double AvgTotalQty = TotalQty / 30;
            //this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
            //        Convert.ToDateTime(this.toDate), 0, 0);


            GetDataFromDataTable(dtProductionStatisticsForLast30Days);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double PercentageByWtFlatSheets = Math.Round((totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            double PercentageByWtFittedSheets = Math.Round((totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            double PercentageByWtPillowSlips = Math.Round((totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            double PercentageByWtDuvetCovers = Math.Round((totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            double PercentageByWtTowelsWo = Math.Round((totalNetWt_towels / totalNetWt) * 100, 1);
            double PercentageByWtWashClothes = Math.Round((totalNetWt_washClothes / totalNetWt) * 100, 1);

            double PercentageByQtyFlatSheets = Math.Round((totalQty_FlatSheets / totalQty) * 100, 1);
            double PercentageByQtyFittedSheets = Math.Round((totalQty_FittedSheets / totalQty) * 100, 1);
            double PercentageByQtyPillowSlips = Math.Round((totalQty_pillowSlips / totalQty) * 100, 1);
            double PercentageByQtyDuvetCovers = Math.Round((totalQty_DuvetCovers / totalQty) * 100, 1);
            double PercentageByQtyTowelsWo = Math.Round((totalQty_towels / totalQty) * 100, 1);
            double PercentageByQtyWashClothes = Math.Round((totalQty_washClothes / totalQty) * 100, 1);


            double AvgWtFlatSheets = Math.Round(totalNetWt_FlatSheets / 30);
            double AvgWtFittedSheets = Math.Round(totalNetWt_FittedSheets / 30);
            double AvgWtPillowSlips = Math.Round(totalNetWt_pillowSlips / 30);
            double AvgWtDuvetCovers = Math.Round(totalNetWt_DuvetCovers / 30);
            double AvgWtTowelwo = Math.Round(totalNetWt_towels / 30);
            double AvgWtWashClothes = Math.Round(totalNetWt_washClothes / 30);


            double AvgQtyFlatSheets = Math.Round(totalQty_FlatSheets / 30);
            double AvgQtyFittedSheets = Math.Round(totalQty_FittedSheets / 30);
            double AvgQtyPillowSlips = Math.Round(totalQty_pillowSlips / 30);
            double AvgQtyDuvetCovers = Math.Round(totalQty_DuvetCovers / 30);
            double AvgQtyTowelwo = Math.Round(totalQty_towels / 30);
            double AvgQtyWashClothes = Math.Round(totalQty_washClothes / 30);


            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
              this.previousDate.Date, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double PercentageByWtFlatSheetsCleanShipping = Math.Round((this.totalNetWt_FlatSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtFittedSheetsCleanShipping = Math.Round((this.totalNetWt_FittedSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtPillowSlipsCleanShipping = Math.Round((this.totalNetWt_pillowSlips / AvgTotalNetWt) * 100, 1);
            double PercentageByWtDuvetCoversCleanShipping = Math.Round((this.totalNetWt_DuvetCovers / AvgTotalNetWt) * 100, 1);
            double PercentageByWtTowelsCleanShipping = Math.Round((this.totalNetWt_towels / AvgTotalNetWt) * 100, 1);
            double PercentageByWtWashClothesCleanShipping = Math.Round((this.totalNetWt_washClothes / AvgTotalNetWt) * 100, 1);

            double PercentageByQtyFlatSheetsCleanShipping = Math.Round((this.totalQty_FlatSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyFittedSheetsCleanShipping = Math.Round((this.totalQty_FittedSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyPillowSlipsCleanShipping = Math.Round((this.totalQty_pillowSlips / AvgTotalQty) * 100, 1);
            double PercentageByQtyDuvetCoversCleanShipping = Math.Round((this.totalQty_DuvetCovers / AvgTotalQty) * 100, 1);
            double PercentageByQtyTowelsCleanShipping = Math.Round((this.totalQty_towels / AvgTotalQty) * 100, 1);
            double PercentageByQtyWashClothesCleanShipping = Math.Round((this.totalQty_washClothes / AvgTotalQty) * 100, 1);


            double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            double totalNetWt_towels1 = this.totalNetWt_towels;
            double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            double totalNetQty_towels1 = this.totalQty_towels;
            double totalNetQty_washClothes1 = this.totalQty_washClothes;


            #endregion

            #region Get production statistics for yesterday
            //getting data of yesterday to calculate target values
            //dtProductionStatisticsYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectNew(
            //    this.previousDate.Date);

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.previousDate.Date, this.selectedDate.Date + newTime);

            //GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            //double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towels1 = this.totalNetWt_towels;
            //double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            //double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            //double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            //double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            //double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            //double totalNetQty_towels1 = this.totalQty_towels;
            //double totalNetQty_washClothes1 = this.totalQty_washClothes;

            #endregion

            #region Calculating target value

            double FlatSheetsWtTargetValue = Math.Round((PercentageByWtFlatSheets / 100) * totalNetWt);
            double FittedSheetsWtTargetValue = Math.Round((PercentageByWtFittedSheets / 100) * totalNetWt);
            double PillowSlipsWtTargetValue = Math.Round((PercentageByWtPillowSlips / 100) * totalNetWt);
            double DuvetCoversWtTargetValue = Math.Round((PercentageByWtDuvetCovers / 100) * totalNetWt);
            double TowelWoWtTargetValue = Math.Round((PercentageByWtTowelsWo / 100) * totalNetWt);
            double WashClothesWtTargetValue = Math.Round((PercentageByWtWashClothes / 100) * totalNetWt);


            double FlatSheetsQtyTargetValue = Math.Round((PercentageByQtyFlatSheets / 100) * totalQty);
            double FittedSheetsQtyTargetValue = Math.Round((PercentageByQtyFittedSheets / 100) * totalQty);
            double PillowSlipsQtyTargetValue = Math.Round((PercentageByQtyPillowSlips / 100) * totalQty);
            double DuvetCoversQtyTargetValue = Math.Round((PercentageByQtyDuvetCovers / 100) * totalQty);
            double TowelWoQtyTargetValue = Math.Round((PercentageByQtyTowelsWo / 100) * totalQty);
            double WashClothesQtyTargetValue = Math.Round((PercentageByQtyWashClothes / 100) * totalQty);

            #endregion

            #region Get production statistics for selected date

            dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            this.selectedDate.Date + newTime, DateTime.Now);

            GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double FlatSheetsWtActual = Math.Round((this.totalNetWt_FlatSheets / AvgWtFlatSheets) * 100);
            double FittedSheetsWtActual = Math.Round((this.totalNetWt_FittedSheets / AvgWtFittedSheets) * 100);
            double PillowSlipsWtActual = Math.Round((this.totalNetWt_pillowSlips / AvgWtPillowSlips) * 100);
            double DuvetCoversWtActual = Math.Round((this.totalNetWt_DuvetCovers / AvgWtDuvetCovers) * 100);
            double TowelWoWtActual = Math.Round((this.totalNetWt_towels / AvgWtTowelwo) * 100);
            double WashClothesWtActual = Math.Round((this.totalNetWt_washClothes / AvgWtWashClothes) * 100);


            double FlatSheetsQtyActual = Math.Round((this.totalQty_FlatSheets / AvgQtyFlatSheets) * 100);
            double FittedSheetsQtyActual = Math.Round((this.totalQty_FittedSheets / AvgQtyFittedSheets) * 100);
            double PillowSlipsQtyActual = Math.Round((this.totalQty_pillowSlips / AvgQtyPillowSlips) * 100);
            double DuvetCoversQtyActual = Math.Round((this.totalQty_DuvetCovers / AvgQtyDuvetCovers) * 100);
            double TowelWoQtyActual = Math.Round((this.totalQty_towels / AvgQtyTowelwo) * 100);
            double WashClothesQtyActual = Math.Round((this.totalQty_washClothes / AvgQtyWashClothes) * 100);

            #endregion

            #region preparing data for report

            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_DuvetCovers);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            dataRow["PercentageByQty"] = totalNetWt_DuvetCovers1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);





            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_towels);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            dataRow["PercentageByQty"] = totalNetWt_towels1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_pillowSlips);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            dataRow["PercentageByQty"] = totalNetWt_pillowSlips1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_FlatSheets);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = totalNetWt_FlatSheets1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(FittedSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_FittedSheets);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = totalNetWt_FittedSheets1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(WashClothesWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_washClothes);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = totalNetWt_washClothes1;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);




            #endregion

            // Generate dataset to send to report
            DataSet dsProductionStatistics = new System.Data.DataSet();
            dsProductionStatistics.Tables.Add(dtFinalData);

            // Call report viewer form
            this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                , dsProductionStatistics, 0, 0, 0);

        }

        private void GetDataFromDataTable(DataTable dt)
        {
            this.totalNetWt = 0;
            this.totalQty = 0;
            this.totalQty_FlatSheets = 0;
            this.totalQty_FittedSheets = 0;
            this.totalQty_pillowSlips = 0;
            this.totalQty_DuvetCovers = 0;
            this.totalQty_towels = 0;
            this.totalQty_washClothes = 0;
            this.totalQty_towels_spa = 0;
            this.totalQty_washClothes_spa = 0;
            this.totalNetWt_FlatSheets = 0;
            this.totalNetWt_FittedSheets = 0;
            this.totalNetWt_pillowSlips = 0;
            this.totalNetWt_DuvetCovers = 0;
            this.totalNetWt_towels = 0;
            this.totalNetWt_washClothes = 0;
            this.totalNetWt_washClothes_spa = 0;
            this.totalNetWt_towels_spa = 0;


            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            try
            {

                foreach (DataRow dtRow in dt.Rows)
                {
                    string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

                    if (LinenCat == "Flat Sheets" || LinenCat == "Fitted Sheets" || LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths" || LinenCat == "Spa Towels w/o wc" || LinenCat == "Spa Wash Cloths")
                    {
                        ///Added By Umesh on 10/08/2022
                        ///

                        DataRow dRow = dtManifestedbyLinenCategoryReportData.NewRow();

                        if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                        {
                            dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                            this.totalNetWt = this.totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        else
                        {
                            dRow["NetWeight"] = "Combined";
                        }

                        int existingQty = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
                        {
                            existingQty = Convert.ToInt32(dRow["Quantity"]);
                        }

                        int qty = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quanity"])))
                        {
                            qty = Convert.ToInt32(dtRow["Quanity"]);
                        }

                        dRow["Quantity"] = existingQty + qty;

                        //totalQty = totalQty + Convert.ToDouble(dtRow["Quanity"]);
                        if (LinenCat == "Flat Sheets")
                        {
                            this.totalQty_FlatSheets = this.totalQty_FlatSheets + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        if (LinenCat == "Fitted Sheets")
                        {
                            this.totalQty_FittedSheets = this.totalQty_FittedSheets + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        if (LinenCat == "Pillow Slips")
                        {
                            this.totalQty_pillowSlips = this.totalQty_pillowSlips + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        if (LinenCat == "Duvet Covers")
                        {
                            this.totalQty_DuvetCovers = this.totalQty_DuvetCovers + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                        }
                        if (LinenCat == "Towels w/o wc")
                        {
                            this.totalQty_towels = this.totalQty_towels + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                        }
                        if (LinenCat == "Wash cloths")
                        {
                            this.totalQty_washClothes = this.totalQty_washClothes + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        if (LinenCat == "Spa Towels w/o wc")
                        {
                            this.totalQty_towels_spa = this.totalQty_towels_spa + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_towels_spa = this.totalNetWt_towels_spa + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                        }
                        if (LinenCat == "Spa Wash Cloths")
                        {
                            this.totalQty_washClothes_spa = this.totalQty_washClothes_spa + Convert.ToDouble(dtRow["Quanity"]);
                            this.totalNetWt_washClothes_spa = this.totalNetWt_washClothes_spa + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }



        private void GenerateReportNewTesting2()
        {
            #region declaration

            TimeSpan newTime = new TimeSpan(5, 0, 0);
            TimeSpan lastTime = new TimeSpan(23, 0, 0);
            this.lastMonthDate = this.dtpSelectDate.Value;

            this.lastMonthDate = this.lastMonthDate.AddDays(-29);
            this.lastMonthDate = this.lastMonthDate.Date + newTime;

            this.previousDate = this.dtpSelectDate.Value;
            this.previousDate = this.previousDate.AddDays(-1);
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();

            #endregion

            #region DataTable definition
            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            #endregion

            #region Get production statistics for last 30 days
            //getting the all data for last 30 days

            dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
                this.lastMonthDate, this.selectedDate.Date + newTime);


            DataTable dtProductionStatisticsFromCleanShipping = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.lastMonthDate), Convert.ToDateTime(this.selectedDate), 0, 0);

            double TotalNetWt = 0;
            double TotalQty = 0;
            foreach (DataRow dtRow in dtProductionStatisticsFromCleanShipping.Rows)
            {
                double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
                double CartQty = Convert.ToDouble(dtRow["CartCount"]);
                TotalNetWt = TotalNetWt + NetWt;
                TotalQty = TotalQty + CartQty;
            }

            double AvgTotalNetWt = TotalNetWt / 30;
            double AvgTotalQty = TotalQty / 30;
            //this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
            //        Convert.ToDateTime(this.toDate), 0, 0);


            //GetDataFromDataTable(dtProductionStatisticsForLast30Days);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            //double PercentageByWtFlatSheets = Math.Round((totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            //double PercentageByWtFittedSheets = Math.Round((totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            //double PercentageByWtPillowSlips = Math.Round((totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            //double PercentageByWtDuvetCovers = Math.Round((totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            //double PercentageByWtTowelsWo = Math.Round((totalNetWt_towels / totalNetWt) * 100, 1);
            //double PercentageByWtWashClothes = Math.Round((totalNetWt_washClothes / totalNetWt) * 100, 1);

            //double PercentageByQtyFlatSheets = Math.Round((totalQty_FlatSheets / totalQty) * 100, 1);
            //double PercentageByQtyFittedSheets = Math.Round((totalQty_FittedSheets / totalQty) * 100, 1);
            //double PercentageByQtyPillowSlips = Math.Round((totalQty_pillowSlips / totalQty) * 100, 1);
            //double PercentageByQtyDuvetCovers = Math.Round((totalQty_DuvetCovers / totalQty) * 100, 1);
            //double PercentageByQtyTowelsWo = Math.Round((totalQty_towels / totalQty) * 100, 1);
            //double PercentageByQtyWashClothes = Math.Round((totalQty_washClothes / totalQty) * 100, 1);


            //double AvgWtFlatSheets = Math.Round(totalNetWt_FlatSheets / 30);
            //double AvgWtFittedSheets = Math.Round(totalNetWt_FittedSheets / 30);
            //double AvgWtPillowSlips = Math.Round(totalNetWt_pillowSlips / 30);
            //double AvgWtDuvetCovers = Math.Round(totalNetWt_DuvetCovers / 30);
            //double AvgWtTowelwo = Math.Round(totalNetWt_towels / 30);
            //double AvgWtWashClothes = Math.Round(totalNetWt_washClothes / 30);


            //double AvgQtyFlatSheets = Math.Round(totalQty_FlatSheets / 30);
            //double AvgQtyFittedSheets = Math.Round(totalQty_FittedSheets / 30);
            //double AvgQtyPillowSlips = Math.Round(totalQty_pillowSlips / 30);
            //double AvgQtyDuvetCovers = Math.Round(totalQty_DuvetCovers / 30);
            //double AvgQtyTowelwo = Math.Round(totalQty_towels / 30);
            //double AvgQtyWashClothes = Math.Round(totalQty_washClothes / 30);


            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
              this.previousDate.Date, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double PercentageByWtFlatSheetsCleanShipping = Math.Round((this.totalNetWt_FlatSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtFittedSheetsCleanShipping = Math.Round((this.totalNetWt_FittedSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtPillowSlipsCleanShipping = Math.Round((this.totalNetWt_pillowSlips / AvgTotalNetWt) * 100, 1);
            double PercentageByWtDuvetCoversCleanShipping = Math.Round((this.totalNetWt_DuvetCovers / AvgTotalNetWt) * 100, 1);
            double PercentageByWtTowelsCleanShipping = Math.Round((this.totalNetWt_towels / AvgTotalNetWt) * 100, 1);
            double PercentageByWtWashClothesCleanShipping = Math.Round((this.totalNetWt_washClothes / AvgTotalNetWt) * 100, 1);

            double PercentageByQtyFlatSheetsCleanShipping = Math.Round((this.totalQty_FlatSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyFittedSheetsCleanShipping = Math.Round((this.totalQty_FittedSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyPillowSlipsCleanShipping = Math.Round((this.totalQty_pillowSlips / AvgTotalQty) * 100, 1);
            double PercentageByQtyDuvetCoversCleanShipping = Math.Round((this.totalQty_DuvetCovers / AvgTotalQty) * 100, 1);
            double PercentageByQtyTowelsCleanShipping = Math.Round((this.totalQty_towels / AvgTotalQty) * 100, 1);
            double PercentageByQtyWashClothesCleanShipping = Math.Round((this.totalQty_washClothes / AvgTotalQty) * 100, 1);


            double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            double totalNetQty_FlatSheetsYesterDay = this.totalQty_FlatSheets;
            double totalNetQty_FittedSheetsYesterDay = this.totalQty_FittedSheets;
            double totalNetQty_pillowSlipsYesterDay = this.totalQty_pillowSlips;
            double totalNetQty_DuvetCoversYesterDay = this.totalQty_DuvetCovers;
            double totalNetQty_towelsYesterDay = this.totalQty_towels;
            double totalNetQty_washClothesYesterDay = this.totalQty_washClothes;


            #endregion

            #region Get production statistics for yesterday
            //getting data of yesterday to calculate target values
            //dtProductionStatisticsYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectNew(
            //    this.previousDate.Date);

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.previousDate.Date, this.selectedDate.Date + newTime);

            //GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            //double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towels1 = this.totalNetWt_towels;
            //double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            //double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            //double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            //double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            //double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            //double totalNetQty_towels1 = this.totalQty_towels;
            //double totalNetQty_washClothes1 = this.totalQty_washClothes;

            #endregion

            #region Calculating target value

            //double FlatSheetsWtTargetValue = Math.Round((PercentageByWtFlatSheets / 100) * totalNetWt);
            //double FittedSheetsWtTargetValue = Math.Round((PercentageByWtFittedSheets / 100) * totalNetWt);
            //double PillowSlipsWtTargetValue = Math.Round((PercentageByWtPillowSlips / 100) * totalNetWt);
            //double DuvetCoversWtTargetValue = Math.Round((PercentageByWtDuvetCovers / 100) * totalNetWt);
            //double TowelWoWtTargetValue = Math.Round((PercentageByWtTowelsWo / 100) * totalNetWt);
            //double WashClothesWtTargetValue = Math.Round((PercentageByWtWashClothes / 100) * totalNetWt);


            //double FlatSheetsQtyTargetValue = Math.Round((PercentageByQtyFlatSheets / 100) * totalQty);
            //double FittedSheetsQtyTargetValue = Math.Round((PercentageByQtyFittedSheets / 100) * totalQty);
            //double PillowSlipsQtyTargetValue = Math.Round((PercentageByQtyPillowSlips / 100) * totalQty);
            //double DuvetCoversQtyTargetValue = Math.Round((PercentageByQtyDuvetCovers / 100) * totalQty);
            //double TowelWoQtyTargetValue = Math.Round((PercentageByQtyTowelsWo / 100) * totalQty);
            //double WashClothesQtyTargetValue = Math.Round((PercentageByQtyWashClothes / 100) * totalQty);

            #endregion

            #region Get production statistics for selected date

            //dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //this.selectedDate.Date + newTime, DateTime.Now);

            dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.selectedDate.Date + newTime, DateTime.Now, 0, 0);
            //dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.previousDate.Date + newTime, DateTime.Now.Date + lastTime, 0, 0);
            this.totalQty_FlatSheets = 0;
            double TotalNetWtToday = 0;
            double TotalQtyToday = 0;
            this.totalNetWt = 0;
            this.totalQty = 0;
            this.totalQty_FlatSheets = 0;
            this.totalQty_FittedSheets = 0;
            this.totalQty_pillowSlips = 0;
            this.totalQty_DuvetCovers = 0;
            this.totalQty_towels = 0;
            this.totalQty_washClothes = 0;
            this.totalNetWt_FlatSheets = 0;
            this.totalNetWt_FittedSheets = 0;
            this.totalNetWt_pillowSlips = 0;
            this.totalNetWt_DuvetCovers = 0;
            this.totalNetWt_towels = 0;
            this.totalNetWt_washClothes = 0;
            foreach (DataRow dtRow in dtProductionStatisticsForSelectedDay.Rows)
            {
                string LinenCat = "";

                //4	Flat Sheets
                //    5	Towels w/o wc
                //        53	Wash cloths
                //            22	Fitted Sheets
                //                44	Pillow Slips
                //                    32	Duvet Covers
                if (dtRow["LinenItemCategoryID"].ToString() == "4")
                {
                    LinenCat = "Flat Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "5")
                {
                    LinenCat = "Towels w/o wc";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "53")
                {
                    LinenCat = "Wash cloths";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "22")
                {
                    LinenCat = "Fitted Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "44")
                {
                    LinenCat = "Pillow Slips";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "32")
                {
                    LinenCat = "Duvet Covers";
                }

          

                if (LinenCat == "Flat Sheets")
                {
                    this.totalQty_FlatSheets = this.totalQty_FlatSheets + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Fitted Sheets")
                {
                    this.totalQty_FittedSheets = this.totalQty_FittedSheets + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Pillow Slips")
                {
                    this.totalQty_pillowSlips = this.totalQty_pillowSlips + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Duvet Covers")
                {
                    this.totalQty_DuvetCovers = this.totalQty_DuvetCovers + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Towels w/o wc")
                {
                    this.totalQty_towels = this.totalQty_towels + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Wash cloths")
                {
                    this.totalQty_washClothes = this.totalQty_washClothes + Convert.ToDouble(dtRow["CartCount"]);
                    this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }

                double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
                double CartQty = Convert.ToDouble(dtRow["CartCount"]);
                TotalNetWtToday = TotalNetWtToday + NetWt;
                TotalQtyToday = TotalQtyToday + CartQty;
            }



             //GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double FlatSheetsWtActual = Math.Round((this.totalNetWt_FlatSheets / totalNetWt_FlatSheetsYesterDay) * 100);
            double FittedSheetsWtActual = Math.Round((this.totalNetWt_FittedSheets / totalNetWt_FittedSheetsYesterDay) * 100);
            double PillowSlipsWtActual = Math.Round((this.totalNetWt_pillowSlips / totalNetWt_pillowSlipsYesterDay) * 100);
            double DuvetCoversWtActual = Math.Round((this.totalNetWt_DuvetCovers / totalNetWt_DuvetCoversYesterDay) * 100);
            double TowelWoWtActual = Math.Round((this.totalNetWt_towels / totalNetWt_towelsYesterDay) * 100);
            double WashClothesWtActual = Math.Round((this.totalNetWt_washClothes / totalNetWt_washClothesYesterDay) * 100);


            double FlatSheetsQtyActual = Math.Round((this.totalQty_FlatSheets / PercentageByQtyFlatSheetsCleanShipping) * 100);
            double FittedSheetsQtyActual = Math.Round((this.totalQty_FittedSheets / PercentageByQtyFittedSheetsCleanShipping) * 100);
            double PillowSlipsQtyActual = Math.Round((this.totalQty_pillowSlips / PercentageByQtyPillowSlipsCleanShipping) * 100);
            double DuvetCoversQtyActual = Math.Round((this.totalQty_DuvetCovers / PercentageByQtyDuvetCoversCleanShipping) * 100);
            double TowelWoQtyActual = Math.Round((this.totalQty_towels / PercentageByQtyTowelsCleanShipping) * 100);
            double WashClothesQtyActual = Math.Round((this.totalQty_washClothes / PercentageByQtyWashClothesCleanShipping) * 100);

            #endregion

            #region preparing data for report


            //double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            //double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_DuvetCovers);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            dataRow["PercentageByQty"] = totalNetWt_DuvetCoversYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);





            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_towels);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            dataRow["PercentageByQty"] = totalNetWt_towelsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_pillowSlips);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            dataRow["PercentageByQty"] = totalNetWt_pillowSlipsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_FlatSheets);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = totalNetWt_FlatSheetsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(FittedSheetsWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_FittedSheets);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = totalNetWt_FittedSheetsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(WashClothesWtActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_washClothes);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = totalNetWt_washClothesYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);




            #endregion

            // Generate dataset to send to report
            DataSet dsProductionStatistics = new System.Data.DataSet();
            dsProductionStatistics.Tables.Add(dtFinalData);

            // Call report viewer form
            this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                , dsProductionStatistics, 0, 0, 0);

        }


        private void GenerateReportNewTestingForQty()
        {
            #region declaration

            TimeSpan newTime = new TimeSpan(5, 0, 0);
            TimeSpan lastTime = new TimeSpan(23, 0, 0);
            this.lastMonthDate = this.dtpSelectDate.Value;

            this.lastMonthDate = this.lastMonthDate.AddDays(-30);
            this.lastMonthDate = this.lastMonthDate.Date + newTime;

            this.previousDate = this.dtpSelectDate.Value;
            this.previousDate = this.previousDate.AddDays(-1);
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();

            #endregion

            #region DataTable definition
            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            #endregion

            #region Get production statistics for last 30 days
            //getting the all data for last 30 days

            dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
                this.lastMonthDate, this.selectedDate.Date + newTime);


            DataTable dtProductionStatisticsFromCleanShipping = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.lastMonthDate, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsFromCleanShipping);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            //double TotalNetWt = 0;
            //double TotalQty = 0;
            //foreach (DataRow dtRow in dtProductionStatisticsFromCleanShipping.Rows)
            //{
            //    double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
            //    double CartQty = Convert.ToDouble(dtRow["CartCount"]);
            //    TotalNetWt = TotalNetWt + NetWt;
            //    TotalQty = TotalQty + CartQty;
            //}

            double AvgTotalNetWt = totalNetWt / 30;
            double AvgTotalQty = totalQty / 30;
            //this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
            //        Convert.ToDateTime(this.toDate), 0, 0);


            //GetDataFromDataTable(dtProductionStatisticsForLast30Days);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            //double PercentageByWtFlatSheets = Math.Round((totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            //double PercentageByWtFittedSheets = Math.Round((totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            //double PercentageByWtPillowSlips = Math.Round((totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            //double PercentageByWtDuvetCovers = Math.Round((totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            //double PercentageByWtTowelsWo = Math.Round((totalNetWt_towels / totalNetWt) * 100, 1);
            //double PercentageByWtWashClothes = Math.Round((totalNetWt_washClothes / totalNetWt) * 100, 1);

            //double PercentageByQtyFlatSheets = Math.Round((totalQty_FlatSheets / totalQty) * 100, 1);
            //double PercentageByQtyFittedSheets = Math.Round((totalQty_FittedSheets / totalQty) * 100, 1);
            //double PercentageByQtyPillowSlips = Math.Round((totalQty_pillowSlips / totalQty) * 100, 1);
            //double PercentageByQtyDuvetCovers = Math.Round((totalQty_DuvetCovers / totalQty) * 100, 1);
            //double PercentageByQtyTowelsWo = Math.Round((totalQty_towels / totalQty) * 100, 1);
            //double PercentageByQtyWashClothes = Math.Round((totalQty_washClothes / totalQty) * 100, 1);


            //double AvgWtFlatSheets = Math.Round(totalNetWt_FlatSheets / 30);
            //double AvgWtFittedSheets = Math.Round(totalNetWt_FittedSheets / 30);
            //double AvgWtPillowSlips = Math.Round(totalNetWt_pillowSlips / 30);
            //double AvgWtDuvetCovers = Math.Round(totalNetWt_DuvetCovers / 30);
            //double AvgWtTowelwo = Math.Round(totalNetWt_towels / 30);
            //double AvgWtWashClothes = Math.Round(totalNetWt_washClothes / 30);


            //double AvgQtyFlatSheets = Math.Round(totalQty_FlatSheets / 30);
            //double AvgQtyFittedSheets = Math.Round(totalQty_FittedSheets / 30);
            //double AvgQtyPillowSlips = Math.Round(totalQty_pillowSlips / 30);
            //double AvgQtyDuvetCovers = Math.Round(totalQty_DuvetCovers / 30);
            //double AvgQtyTowelwo = Math.Round(totalQty_towels / 30);
            //double AvgQtyWashClothes = Math.Round(totalQty_washClothes / 30);


            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //  this.previousDate.Date, this.selectedDate.Date + newTime);


            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.previousDate.Date + newTime, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double PercentageByWtFlatSheetsCleanShipping = Math.Round((this.totalNetWt_FlatSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtFittedSheetsCleanShipping = Math.Round((this.totalNetWt_FittedSheets / AvgTotalNetWt) * 100, 1);
            double PercentageByWtPillowSlipsCleanShipping = Math.Round((this.totalNetWt_pillowSlips / AvgTotalNetWt) * 100, 1);
            double PercentageByWtDuvetCoversCleanShipping = Math.Round((this.totalNetWt_DuvetCovers / AvgTotalNetWt) * 100, 1);
            double PercentageByWtTowelsCleanShipping = Math.Round((this.totalNetWt_towels / AvgTotalNetWt) * 100, 1);
            double PercentageByWtWashClothesCleanShipping = Math.Round((this.totalNetWt_washClothes / AvgTotalNetWt) * 100, 1);

            double PercentageByQtyFlatSheetsCleanShipping = Math.Round((this.totalQty_FlatSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyFittedSheetsCleanShipping = Math.Round((this.totalQty_FittedSheets / AvgTotalQty) * 100, 1);
            double PercentageByQtyPillowSlipsCleanShipping = Math.Round((this.totalQty_pillowSlips / AvgTotalQty) * 100, 1);
            double PercentageByQtyDuvetCoversCleanShipping = Math.Round((this.totalQty_DuvetCovers / AvgTotalQty) * 100, 1);
            double PercentageByQtyTowelsCleanShipping = Math.Round((this.totalQty_towels / AvgTotalQty) * 100, 1);
            double PercentageByQtyWashClothesCleanShipping = Math.Round((this.totalQty_washClothes / AvgTotalQty) * 100, 1);


            double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            double totalNetQty_FlatSheetsYesterDay = this.totalQty_FlatSheets;
            double totalNetQty_FittedSheetsYesterDay = this.totalQty_FittedSheets;
            double totalNetQty_pillowSlipsYesterDay = this.totalQty_pillowSlips;
            double totalNetQty_DuvetCoversYesterDay = this.totalQty_DuvetCovers;
            double totalNetQty_towelsYesterDay = this.totalQty_towels;
            double totalNetQty_washClothesYesterDay = this.totalQty_washClothes;


            #endregion

            #region Get production statistics for yesterday
            //getting data of yesterday to calculate target values
            //dtProductionStatisticsYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectNew(
            //    this.previousDate.Date);

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.previousDate.Date, this.selectedDate.Date + newTime);

            //GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            //double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towels1 = this.totalNetWt_towels;
            //double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            //double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            //double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            //double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            //double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            //double totalNetQty_towels1 = this.totalQty_towels;
            //double totalNetQty_washClothes1 = this.totalQty_washClothes;

            #endregion

            #region Calculating target value

            //double FlatSheetsWtTargetValue = Math.Round((PercentageByWtFlatSheets / 100) * totalNetWt);
            //double FittedSheetsWtTargetValue = Math.Round((PercentageByWtFittedSheets / 100) * totalNetWt);
            //double PillowSlipsWtTargetValue = Math.Round((PercentageByWtPillowSlips / 100) * totalNetWt);
            //double DuvetCoversWtTargetValue = Math.Round((PercentageByWtDuvetCovers / 100) * totalNetWt);
            //double TowelWoWtTargetValue = Math.Round((PercentageByWtTowelsWo / 100) * totalNetWt);
            //double WashClothesWtTargetValue = Math.Round((PercentageByWtWashClothes / 100) * totalNetWt);


            //double FlatSheetsQtyTargetValue = Math.Round((PercentageByQtyFlatSheets / 100) * totalQty);
            //double FittedSheetsQtyTargetValue = Math.Round((PercentageByQtyFittedSheets / 100) * totalQty);
            //double PillowSlipsQtyTargetValue = Math.Round((PercentageByQtyPillowSlips / 100) * totalQty);
            //double DuvetCoversQtyTargetValue = Math.Round((PercentageByQtyDuvetCovers / 100) * totalQty);
            //double TowelWoQtyTargetValue = Math.Round((PercentageByQtyTowelsWo / 100) * totalQty);
            //double WashClothesQtyTargetValue = Math.Round((PercentageByQtyWashClothes / 100) * totalQty);

            #endregion

            #region Get production statistics for selected date

            //dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //this.selectedDate.Date + newTime, DateTime.Now);

            //dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.selectedDate.Date + newTime, DateTime.Now, 0, 0);
            //dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.previousDate.Date + newTime, DateTime.Now.Date + lastTime, 0, 0);
            dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.selectedDate.Date + newTime, DateTime.Now);
            GetDataFromDataTable(dtProductionStatisticsForSelectedDay);
            //this.totalQty_FlatSheets = 0;
            //double TotalNetWtToday = 0;
            //double TotalQtyToday = 0;
            //this.totalNetWt = 0;
            //this.totalQty = 0;
            //this.totalQty_FlatSheets = 0;
            //this.totalQty_FittedSheets = 0;
            //this.totalQty_pillowSlips = 0;
            //this.totalQty_DuvetCovers = 0;
            //this.totalQty_towels = 0;
            //this.totalQty_washClothes = 0;
            //this.totalNetWt_FlatSheets = 0;
            //this.totalNetWt_FittedSheets = 0;
            //this.totalNetWt_pillowSlips = 0;
            //this.totalNetWt_DuvetCovers = 0;
            //this.totalNetWt_towels = 0;
            //this.totalNetWt_washClothes = 0;
            //foreach (DataRow dtRow in dtProductionStatisticsForSelectedDay.Rows)
            //{
            //    string LinenCat = "";

            //    //4	Flat Sheets
            //    //    5	Towels w/o wc
            //    //        53	Wash cloths
            //    //            22	Fitted Sheets
            //    //                44	Pillow Slips
            //    //                    32	Duvet Covers
            //    if (dtRow["LinenItemCategoryID"].ToString() == "4")
            //    {
            //        LinenCat = "Flat Sheets";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "5")
            //    {
            //        LinenCat = "Towels w/o wc";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "53")
            //    {
            //        LinenCat = "Wash cloths";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "22")
            //    {
            //        LinenCat = "Fitted Sheets";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "44")
            //    {
            //        LinenCat = "Pillow Slips";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "32")
            //    {
            //        LinenCat = "Duvet Covers";
            //    }



            //    if (LinenCat == "Flat Sheets")
            //    {
            //        this.totalQty_FlatSheets = this.totalQty_FlatSheets + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Fitted Sheets")
            //    {
            //        this.totalQty_FittedSheets = this.totalQty_FittedSheets + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Pillow Slips")
            //    {
            //        this.totalQty_pillowSlips = this.totalQty_pillowSlips + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Duvet Covers")
            //    {
            //        this.totalQty_DuvetCovers = this.totalQty_DuvetCovers + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

            //    }
            //    if (LinenCat == "Towels w/o wc")
            //    {
            //        this.totalQty_towels = this.totalQty_towels + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

            //    }
            //    if (LinenCat == "Wash cloths")
            //    {
            //        this.totalQty_washClothes = this.totalQty_washClothes + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }

            //    double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
            //    double CartQty = Convert.ToDouble(dtRow["CartCount"]);
            //    TotalNetWtToday = TotalNetWtToday + NetWt;
            //    TotalQtyToday = TotalQtyToday + CartQty;
            //}



            //GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double FlatSheetsWtActual = Math.Round((this.totalNetWt_FlatSheets / totalNetWt_FlatSheetsYesterDay) * 100);
            double FittedSheetsWtActual = Math.Round((this.totalNetWt_FittedSheets / totalNetWt_FittedSheetsYesterDay) * 100);
            double PillowSlipsWtActual = Math.Round((this.totalNetWt_pillowSlips / totalNetWt_pillowSlipsYesterDay) * 100);
            double DuvetCoversWtActual = Math.Round((this.totalNetWt_DuvetCovers / totalNetWt_DuvetCoversYesterDay) * 100);
            double TowelWoWtActual = Math.Round((this.totalNetWt_towels / totalNetWt_towelsYesterDay) * 100);
            double WashClothesWtActual = Math.Round((this.totalNetWt_washClothes / totalNetWt_washClothesYesterDay) * 100);


            double FlatSheetsQtyActual = Math.Round((this.totalQty_FlatSheets / totalNetQty_FlatSheetsYesterDay) * 100);
            double FittedSheetsQtyActual = Math.Round((this.totalQty_FittedSheets / totalNetQty_FittedSheetsYesterDay) * 100);
            double PillowSlipsQtyActual = Math.Round((this.totalQty_pillowSlips / totalNetQty_pillowSlipsYesterDay) * 100);
            double DuvetCoversQtyActual = Math.Round((this.totalQty_DuvetCovers / totalNetQty_DuvetCoversYesterDay) * 100);
            double TowelWoQtyActual = Math.Round((this.totalQty_towels / totalNetQty_towelsYesterDay) * 100);
            double WashClothesQtyActual = Math.Round((this.totalQty_washClothes / totalNetQty_washClothesYesterDay) * 100);

            #endregion

            #region preparing data for report


            //double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            //double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            //dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversQtyActual);
            //dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_DuvetCovers);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_DuvetCovers);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            //dataRow["PercentageByQty"] = totalNetWt_DuvetCoversYesterDay;
            dataRow["PercentageByQty"] = totalNetQty_DuvetCoversYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);





            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            //dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoQtyActual);
            //dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_towels);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_towels);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            //dataRow["PercentageByQty"] = totalNetWt_towelsYesterDay;
            dataRow["PercentageByQty"] = totalNetQty_towelsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            //dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsQtyActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_pillowSlips);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            //dataRow["PercentageByQty"] = totalNetWt_pillowSlipsYesterDay;
            dataRow["PercentageByQty"] = totalNetQty_pillowSlipsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            //dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsQtyActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_FlatSheets);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = totalNetQty_FlatSheetsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(FittedSheetsQtyActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_FittedSheets);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = totalNetQty_FittedSheetsYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(WashClothesQtyActual);
            dataRow["Quantity"] = Convert.ToDouble(this.totalQty_washClothes);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = totalNetQty_washClothesYesterDay;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);




            #endregion

            // Generate dataset to send to report
            DataSet dsProductionStatistics = new System.Data.DataSet();
            dsProductionStatistics.Tables.Add(dtFinalData);

            // Call report viewer form
            this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                , dsProductionStatistics, 0, 0, 0);

        }

        private void GenerateReportNewTestingForQtyForTesting2()
        {
            #region declaration

            TimeSpan newTime = new TimeSpan(5, 0, 0);
            TimeSpan lastTime = new TimeSpan(23, 0, 0);

            this.currentDateTime = DateTime.Now.Date + newTime;
            this.lastMonthFirstDate = this.dtpSelectDate.Value;
            this.lastMonthFirstDate = this.lastMonthFirstDate.AddDays(-2);
            this.lastMonthLastDate = this.lastMonthFirstDate;
            this.lastMonthLastDate = this.lastMonthLastDate.AddDays(-29);
            this.lastMonthLastDate = this.lastMonthLastDate.Date + newTime;

            this.previousDate = this.dtpSelectDate.Value;
            this.previousDate = this.previousDate.AddDays(-1);
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();

            #endregion

            #region DataTable definition
            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            #endregion

            #region Get production statistics for last 30 days
            //getting the all data for last 30 days

            //dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.lastMonthDate, this.selectedDate.Date + newTime);


            DataTable dtProductionStatisticsFromCleanShipping = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.lastMonthLastDate, this.lastMonthFirstDate.Date);

            GetDataFromDataTableForAll(dtProductionStatisticsFromCleanShipping);
            GetDataFromDataTable(dtProductionStatisticsFromCleanShipping);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;
                

            double AvgQtyForLast30Days = Math.Round((totalQty / this.totalQtyForAllLIC) * 100, 1);
            double AvgNetWtForLast30Days = Math.Round((totalNetWt / this.totalNetWtForAllLIC) * 100, 1);


            double AvgQtyPercentageForFlatSheetLast30Days = Math.Round((this.totalQty_FlatSheets / totalQty) *100 ,1);
            double AvgQtyPercentageForFittedSheetsLast30Days = Math.Round((this.totalQty_FittedSheets / totalQty) * 100, 1);
            double AvgQtyPercentageForpillowSlipsLast30Days = Math.Round((this.totalQty_pillowSlips / totalQty) * 100, 1);
            double AvgQtyPercentageForDuvetCoversLast30Days = Math.Round((this.totalQty_DuvetCovers / totalQty) * 100, 1);
            double AvgQtyPercentageFortowelsLast30Days = Math.Round((this.totalQty_towels / totalQty) * 100, 1);
            double AvgQtyPercentageForwashClothesLast30Days = Math.Round((this.totalQty_washClothes / totalQty) * 100, 1);


            double AvgQtyForFlatSheetLast30Days = Math.Round(this.totalQty_FlatSheets / 30);
            double AvgQtyForFittedSheetsLast30Days = Math.Round(this.totalQty_FittedSheets / 30);
            double AvgQtyForpillowSlipsLast30Days = Math.Round(this.totalQty_pillowSlips / 30);
            double AvgQtyForDuvetCoversLast30Days = Math.Round(this.totalQty_DuvetCovers / 30);
            double AvgQtyFortowelsLast30Days = Math.Round(this.totalQty_towels / 30);
            double AvgQtyForwashClothesLast30Days = Math.Round(this.totalQty_washClothes / 30);


            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.previousDate.Date + newTime, this.selectedDate.Date + newTime);

            GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            double ratioOfYesterdaySrToAverageSrFlatSheets = Math.Round((this.totalQty_FlatSheets / AvgQtyForFlatSheetLast30Days),1);
            double ratioOfYesterdaySrToAverageSrFittedSheets = Math.Round((this.totalQty_FittedSheets / AvgQtyForFittedSheetsLast30Days),1);
            double ratioOfYesterdaySrToAverageSrpillowSlips = Math.Round((this.totalQty_pillowSlips / AvgQtyForpillowSlipsLast30Days),1);
            double ratioOfYesterdaySrToAverageSrDuvetCovers = Math.Round((this.totalQty_DuvetCovers / AvgQtyForDuvetCoversLast30Days),1);
            double ratioOfYesterdaySrToAverageSrtowels = Math.Round((this.totalQty_towels / AvgQtyFortowelsLast30Days),1);
            double ratioOfYesterdaySrToAverageSrwashClothes = Math.Round((this.totalQty_washClothes / AvgQtyForwashClothesLast30Days),1);


            double graphTargetFlatSheetsResultValue = Math.Round(ratioOfYesterdaySrToAverageSrFlatSheets * AvgQtyForFlatSheetLast30Days);
            double graphTargetFittedSheetsResultValue = Math.Round(ratioOfYesterdaySrToAverageSrFittedSheets * AvgQtyForFittedSheetsLast30Days);
            double graphTargetPillowSlipsResultValue = Math.Round(ratioOfYesterdaySrToAverageSrpillowSlips * AvgQtyForpillowSlipsLast30Days);
            double graphTargetDuvetCoversResultValue = Math.Round(ratioOfYesterdaySrToAverageSrDuvetCovers * AvgQtyForDuvetCoversLast30Days);
            double graphTargettowelsResultValue = Math.Round(ratioOfYesterdaySrToAverageSrtowels * AvgQtyFortowelsLast30Days);
            double graphTargetwashClothesResultValue = Math.Round(ratioOfYesterdaySrToAverageSrwashClothes * AvgQtyForwashClothesLast30Days);


            dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.selectedDate.Date + newTime, DateTime.Now);
            GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            double pendingDMFlatSheets = 0;
            double pendingDMFittedSheets = 0;
            double pendingDMPillowSlips = 0;
            double pendingDMDuvetCovers = 0;
            double pendingDMTowels = 0;
            double pendingDMWashClothes = 0;
            
            DataTable dtPendingManifests = BL.OutgoingClean.OutgoingCleanPendingManifests(this.currentDateTime);

            #region getting pending values
            foreach (DataRow dtRow in dtPendingManifests.Rows)
            {
                string LinenCat = "";

                //4	Flat Sheets
                //    5	Towels w/o wc
                //        53	Wash cloths
                //            22	Fitted Sheets
                //                44	Pillow Slips
                //                    32	Duvet Covers
                if (dtRow["LinenItemCategoryID"].ToString() == "4")
                {
                    LinenCat = "Flat Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "5")
                {
                    LinenCat = "Towels w/o wc";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "53")
                {
                    LinenCat = "Wash cloths";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "22")
                {
                    LinenCat = "Fitted Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "44")
                {
                    LinenCat = "Pillow Slips";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "32")
                {
                    LinenCat = "Duvet Covers";
                }



                if (LinenCat == "Flat Sheets")
                {
                    pendingDMFlatSheets = pendingDMFlatSheets + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Fitted Sheets")
                {
                    pendingDMFittedSheets = pendingDMFittedSheets + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Pillow Slips")
                {
                    pendingDMPillowSlips = pendingDMPillowSlips + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Duvet Covers")
                {
                    pendingDMDuvetCovers = pendingDMDuvetCovers + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Towels w/o wc")
                {
                    pendingDMTowels = pendingDMTowels + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Wash cloths")
                {
                    pendingDMWashClothes = pendingDMWashClothes + Convert.ToDouble(dtRow["Quanity"]);
                    //this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }

                //double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
                //double CartQty = Convert.ToDouble(dtRow["CartCount"]);
                //TotalNetWtToday = TotalNetWtToday + NetWt;
                //TotalQtyToday = TotalQtyToday + CartQty;
            }

            #endregion

            double graphActualQtyFlatSheetsValue = this.totalQty_FlatSheets + pendingDMFlatSheets;
            double graphActualQtyFittedSheetsValue = this.totalQty_FittedSheets + pendingDMFittedSheets;
            double graphActualQtyPillowSlipsValue = this.totalQty_pillowSlips + pendingDMPillowSlips;
            double graphActualQtyDuvetCoversValue = this.totalQty_DuvetCovers + pendingDMDuvetCovers;
            double graphActualQtyTowelsValue = this.totalQty_towels + pendingDMTowels;
            double graphActualQtyWashClothesValue = this.totalQty_washClothes + pendingDMWashClothes;



            double graphActualQtyFlatSheetsPercentage = Math.Round((graphActualQtyFlatSheetsValue / graphTargetFlatSheetsResultValue) * 100, 1);
            double graphActualQtyFittedSheetsPercentage = Math.Round((graphActualQtyFittedSheetsValue / graphTargetFittedSheetsResultValue) * 100, 1);
            double graphActualQtyPillowSlipssPercentage = Math.Round((graphActualQtyPillowSlipsValue / graphTargetPillowSlipsResultValue) * 100, 1);
            double graphActualQtyDuvetCoversPercentage = Math.Round((graphActualQtyDuvetCoversValue / graphTargetDuvetCoversResultValue) * 100, 1);
            double graphActualQtyTowelsPercentage = Math.Round((graphActualQtyTowelsValue / graphTargettowelsResultValue) * 100, 1);
            double graphActualQtyWashClothesPercentage = Math.Round((graphActualQtyWashClothesValue / graphTargetwashClothesResultValue) * 100, 1);

            //this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
            //        Convert.ToDateTime(this.toDate), 0, 0);


            //GetDataFromDataTable(dtProductionStatisticsForLast30Days);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            //double PercentageByWtFlatSheets = Math.Round((totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            //double PercentageByWtFittedSheets = Math.Round((totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            //double PercentageByWtPillowSlips = Math.Round((totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            //double PercentageByWtDuvetCovers = Math.Round((totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            //double PercentageByWtTowelsWo = Math.Round((totalNetWt_towels / totalNetWt) * 100, 1);
            //double PercentageByWtWashClothes = Math.Round((totalNetWt_washClothes / totalNetWt) * 100, 1);

            //double PercentageByQtyFlatSheets = Math.Round((totalQty_FlatSheets / totalQty) * 100, 1);
            //double PercentageByQtyFittedSheets = Math.Round((totalQty_FittedSheets / totalQty) * 100, 1);
            //double PercentageByQtyPillowSlips = Math.Round((totalQty_pillowSlips / totalQty) * 100, 1);
            //double PercentageByQtyDuvetCovers = Math.Round((totalQty_DuvetCovers / totalQty) * 100, 1);
            //double PercentageByQtyTowelsWo = Math.Round((totalQty_towels / totalQty) * 100, 1);
            //double PercentageByQtyWashClothes = Math.Round((totalQty_washClothes / totalQty) * 100, 1);


            //double AvgWtFlatSheets = Math.Round(totalNetWt_FlatSheets / 30);
            //double AvgWtFittedSheets = Math.Round(totalNetWt_FittedSheets / 30);
            //double AvgWtPillowSlips = Math.Round(totalNetWt_pillowSlips / 30);
            //double AvgWtDuvetCovers = Math.Round(totalNetWt_DuvetCovers / 30);
            //double AvgWtTowelwo = Math.Round(totalNetWt_towels / 30);
            //double AvgWtWashClothes = Math.Round(totalNetWt_washClothes / 30);


            //double AvgQtyFlatSheets = Math.Round(totalQty_FlatSheets / 30);
            //double AvgQtyFittedSheets = Math.Round(totalQty_FittedSheets / 30);
            //double AvgQtyPillowSlips = Math.Round(totalQty_pillowSlips / 30);
            //double AvgQtyDuvetCovers = Math.Round(totalQty_DuvetCovers / 30);
            //double AvgQtyTowelwo = Math.Round(totalQty_towels / 30);
            //double AvgQtyWashClothes = Math.Round(totalQty_washClothes / 30);


            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //  this.previousDate.Date, this.selectedDate.Date + newTime);

            //double AvgTotalNetWt = 0;
            //double AvgTotalQty = 0;

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.previousDate.Date + newTime, this.selectedDate.Date + newTime);

            //GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            //double PercentageByWtFlatSheetsCleanShipping = Math.Round((this.totalNetWt_FlatSheets / AvgTotalNetWt) * 100, 1);
            //double PercentageByWtFittedSheetsCleanShipping = Math.Round((this.totalNetWt_FittedSheets / AvgTotalNetWt) * 100, 1);
            //double PercentageByWtPillowSlipsCleanShipping = Math.Round((this.totalNetWt_pillowSlips / AvgTotalNetWt) * 100, 1);
            //double PercentageByWtDuvetCoversCleanShipping = Math.Round((this.totalNetWt_DuvetCovers / AvgTotalNetWt) * 100, 1);
            //double PercentageByWtTowelsCleanShipping = Math.Round((this.totalNetWt_towels / AvgTotalNetWt) * 100, 1);
            //double PercentageByWtWashClothesCleanShipping = Math.Round((this.totalNetWt_washClothes / AvgTotalNetWt) * 100, 1);

            //double PercentageByQtyFlatSheetsCleanShipping = Math.Round((this.totalQty_FlatSheets / AvgTotalQty) * 100, 1);
            //double PercentageByQtyFittedSheetsCleanShipping = Math.Round((this.totalQty_FittedSheets / AvgTotalQty) * 100, 1);
            //double PercentageByQtyPillowSlipsCleanShipping = Math.Round((this.totalQty_pillowSlips / AvgTotalQty) * 100, 1);
            //double PercentageByQtyDuvetCoversCleanShipping = Math.Round((this.totalQty_DuvetCovers / AvgTotalQty) * 100, 1);
            //double PercentageByQtyTowelsCleanShipping = Math.Round((this.totalQty_towels / AvgTotalQty) * 100, 1);
            //double PercentageByQtyWashClothesCleanShipping = Math.Round((this.totalQty_washClothes / AvgTotalQty) * 100, 1);


            //double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            //double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            //double totalNetQty_FlatSheetsYesterDay = this.totalQty_FlatSheets;
            //double totalNetQty_FittedSheetsYesterDay = this.totalQty_FittedSheets;
            //double totalNetQty_pillowSlipsYesterDay = this.totalQty_pillowSlips;
            //double totalNetQty_DuvetCoversYesterDay = this.totalQty_DuvetCovers;
            //double totalNetQty_towelsYesterDay = this.totalQty_towels;
            //double totalNetQty_washClothesYesterDay = this.totalQty_washClothes;


            //double percentageByWtFlatSheetsYesterday = Math.Round((this.totalNetWt_FlatSheets / totalNetWt) * 100, 1);
            //double percentageByWtFittedSheetsYesterday = Math.Round((this.totalNetWt_FittedSheets / totalNetWt) * 100, 1);
            //double percentageByWtpillowSlipsYesterday = Math.Round((this.totalNetWt_pillowSlips / totalNetWt) * 100, 1);
            //double percentageByWtDuvetCoversYesterday = Math.Round((this.totalNetWt_DuvetCovers / totalNetWt) * 100, 1);
            //double percentageByWttowelsYesterday = Math.Round((this.totalNetWt_towels / totalNetWt) * 100, 1);
            //double percentageByWtwashClothesYesterday = Math.Round((this.totalNetWt_washClothes / totalNetWt) * 100, 1);

            //double percentageByQtyFlatSheetsYesterday = Math.Round((this.totalQty_FlatSheets / totalQty) * 100, 1);
            //double percentageByQtyFittedSheetsYesterday = Math.Round((this.totalQty_FittedSheets / totalQty) * 100, 1);
            //double percentageByQtypillowSlipsYesterday = Math.Round((this.totalQty_pillowSlips / totalQty) * 100, 1);
            //double percentageByQtyDuvetCoversYesterday = Math.Round((this.totalQty_DuvetCovers / totalQty) * 100, 1);
            //double percentageByQtytowelsYesterday = Math.Round((this.totalQty_towels / totalQty) * 100, 1);
            //double percentageByQtywashClothesYesterday = Math.Round((this.totalQty_washClothes / totalQty) * 100, 1);



            //double targetvalueForGraphWtFlatSheets = Math.Round((percentageByWtFlatSheetsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphWtFittedSheets = Math.Round((percentageByWtFittedSheetsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphWtpillowSlips = Math.Round((percentageByWtpillowSlipsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphWtDuvetCovers = Math.Round((percentageByWtDuvetCoversYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphWttowels = Math.Round((percentageByWttowelsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphWtwashClothes = Math.Round((percentageByWtwashClothesYesterday / 100) * AvgTotalNetWt);

            //double targetvalueForGraphQtyFlatSheets = Math.Round((percentageByQtyFlatSheetsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphQtyFittedSheets = Math.Round((percentageByQtyFittedSheetsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphQtypillowSlips = Math.Round((percentageByQtypillowSlipsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphQtyDuvetCovers = Math.Round((percentageByQtyDuvetCoversYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphQtytowels = Math.Round((percentageByQtytowelsYesterday / 100) * AvgTotalNetWt);
            //double targetvalueForGraphQtywashClothes = Math.Round((percentageByQtywashClothesYesterday / 100) * AvgTotalNetWt);


            #endregion

            #region Get production statistics for yesterday
            //getting data of yesterday to calculate target values
            //dtProductionStatisticsYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectNew(
            //    this.previousDate.Date);

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.previousDate.Date, this.selectedDate.Date + newTime);

            //GetDataFromDataTable(dtProductionStatisticsOfYesterDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;


            //double totalNetWt_FlatSheets1 = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheets1 = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlips1 = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCovers1 = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towels1 = this.totalNetWt_towels;
            //double totalNetWt_washClothes1 = this.totalNetWt_washClothes;

            //double totalNetQty_FlatSheets1 = this.totalQty_FlatSheets;
            //double totalNetQty_FittedSheets1 = this.totalQty_FittedSheets;
            //double totalNetQty_pillowSlips1 = this.totalQty_pillowSlips;
            //double totalNetQty_DuvetCovers1 = this.totalQty_DuvetCovers;
            //double totalNetQty_towels1 = this.totalQty_towels;
            //double totalNetQty_washClothes1 = this.totalQty_washClothes;

            #endregion

            #region Calculating target value

            //double FlatSheetsWtTargetValue = Math.Round((PercentageByWtFlatSheets / 100) * totalNetWt);
            //double FittedSheetsWtTargetValue = Math.Round((PercentageByWtFittedSheets / 100) * totalNetWt);
            //double PillowSlipsWtTargetValue = Math.Round((PercentageByWtPillowSlips / 100) * totalNetWt);
            //double DuvetCoversWtTargetValue = Math.Round((PercentageByWtDuvetCovers / 100) * totalNetWt);
            //double TowelWoWtTargetValue = Math.Round((PercentageByWtTowelsWo / 100) * totalNetWt);
            //double WashClothesWtTargetValue = Math.Round((PercentageByWtWashClothes / 100) * totalNetWt);


            //double FlatSheetsQtyTargetValue = Math.Round((PercentageByQtyFlatSheets / 100) * totalQty);
            //double FittedSheetsQtyTargetValue = Math.Round((PercentageByQtyFittedSheets / 100) * totalQty);
            //double PillowSlipsQtyTargetValue = Math.Round((PercentageByQtyPillowSlips / 100) * totalQty);
            //double DuvetCoversQtyTargetValue = Math.Round((PercentageByQtyDuvetCovers / 100) * totalQty);
            //double TowelWoQtyTargetValue = Math.Round((PercentageByQtyTowelsWo / 100) * totalQty);
            //double WashClothesQtyTargetValue = Math.Round((PercentageByQtyWashClothes / 100) * totalQty);

            #endregion

            #region Get production statistics for selected date

            //dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //this.selectedDate.Date + newTime, DateTime.Now);

            //dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.selectedDate.Date + newTime, DateTime.Now, 0, 0);
            //dtProductionStatisticsForSelectedDay = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.previousDate.Date + newTime, DateTime.Now.Date + lastTime, 0, 0);
            //dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.selectedDate.Date + newTime, DateTime.Now);
            //GetDataFromDataTable(dtProductionStatisticsForSelectedDay);
            //this.totalQty_FlatSheets = 0;
            //double TotalNetWtToday = 0;
            //double TotalQtyToday = 0;
            //this.totalNetWt = 0;
            //this.totalQty = 0;
            //this.totalQty_FlatSheets = 0;
            //this.totalQty_FittedSheets = 0;
            //this.totalQty_pillowSlips = 0;
            //this.totalQty_DuvetCovers = 0;
            //this.totalQty_towels = 0;
            //this.totalQty_washClothes = 0;
            //this.totalNetWt_FlatSheets = 0;
            //this.totalNetWt_FittedSheets = 0;
            //this.totalNetWt_pillowSlips = 0;
            //this.totalNetWt_DuvetCovers = 0;
            //this.totalNetWt_towels = 0;
            //this.totalNetWt_washClothes = 0;
            //foreach (DataRow dtRow in dtProductionStatisticsForSelectedDay.Rows)
            //{
            //    string LinenCat = "";

            //    //4	Flat Sheets
            //    //    5	Towels w/o wc
            //    //        53	Wash cloths
            //    //            22	Fitted Sheets
            //    //                44	Pillow Slips
            //    //                    32	Duvet Covers
            //    if (dtRow["LinenItemCategoryID"].ToString() == "4")
            //    {
            //        LinenCat = "Flat Sheets";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "5")
            //    {
            //        LinenCat = "Towels w/o wc";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "53")
            //    {
            //        LinenCat = "Wash cloths";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "22")
            //    {
            //        LinenCat = "Fitted Sheets";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "44")
            //    {
            //        LinenCat = "Pillow Slips";
            //    }
            //    if (dtRow["LinenItemCategoryID"].ToString() == "32")
            //    {
            //        LinenCat = "Duvet Covers";
            //    }



            //    if (LinenCat == "Flat Sheets")
            //    {
            //        this.totalQty_FlatSheets = this.totalQty_FlatSheets + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Fitted Sheets")
            //    {
            //        this.totalQty_FittedSheets = this.totalQty_FittedSheets + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Pillow Slips")
            //    {
            //        this.totalQty_pillowSlips = this.totalQty_pillowSlips + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }
            //    if (LinenCat == "Duvet Covers")
            //    {
            //        this.totalQty_DuvetCovers = this.totalQty_DuvetCovers + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

            //    }
            //    if (LinenCat == "Towels w/o wc")
            //    {
            //        this.totalQty_towels = this.totalQty_towels + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

            //    }
            //    if (LinenCat == "Wash cloths")
            //    {
            //        this.totalQty_washClothes = this.totalQty_washClothes + Convert.ToDouble(dtRow["CartCount"]);
            //        this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
            //    }

            //    double NetWt = Convert.ToDouble(dtRow["NetWeight"]);
            //    double CartQty = Convert.ToDouble(dtRow["CartCount"]);
            //    TotalNetWtToday = TotalNetWtToday + NetWt;
            //    TotalQtyToday = TotalQtyToday + CartQty;
            //}



            //GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            //totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes;
            //totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes;

            //double FlatSheetsWtActual = Math.Round((this.totalNetWt_FlatSheets / targetvalueForGraphWtFlatSheets) * 100);
            //double FittedSheetsWtActual = Math.Round((this.totalNetWt_FittedSheets / targetvalueForGraphWtFittedSheets) * 100);
            //double PillowSlipsWtActual = Math.Round((this.totalNetWt_pillowSlips / targetvalueForGraphWtpillowSlips) * 100);
            //double DuvetCoversWtActual = Math.Round((this.totalNetWt_DuvetCovers / targetvalueForGraphWtDuvetCovers) * 100);
            //double TowelWoWtActual = Math.Round((this.totalNetWt_towels / targetvalueForGraphWttowels) * 100);
            //double WashClothesWtActual = Math.Round((this.totalNetWt_washClothes / targetvalueForGraphWtwashClothes) * 100);


            //double FlatSheetsQtyActual = Math.Round((this.totalQty_FlatSheets / targetvalueForGraphQtyFlatSheets) * 100);
            //double FittedSheetsQtyActual = Math.Round((this.totalQty_FittedSheets / targetvalueForGraphQtyFittedSheets) * 100);
            //double PillowSlipsQtyActual = Math.Round((this.totalQty_pillowSlips / targetvalueForGraphQtypillowSlips) * 100);
            //double DuvetCoversQtyActual = Math.Round((this.totalQty_DuvetCovers / targetvalueForGraphQtyDuvetCovers) * 100);
            //double TowelWoQtyActual = Math.Round((this.totalQty_towels / targetvalueForGraphQtytowels) * 100);
            //double WashClothesQtyActual = Math.Round((this.totalQty_washClothes / targetvalueForGraphQtywashClothes) * 100);

            #endregion

            #region preparing data for report


            //double totalNetWt_FlatSheetsYesterDay = this.totalNetWt_FlatSheets;
            //double totalNetWt_FittedSheetsYesterDay = this.totalNetWt_FittedSheets;
            //double totalNetWt_pillowSlipsYesterDay = this.totalNetWt_pillowSlips;
            //double totalNetWt_DuvetCoversYesterDay = this.totalNetWt_DuvetCovers;
            //double totalNetWt_towelsYesterDay = this.totalNetWt_towels;
            //double totalNetWt_washClothesYesterDay = this.totalNetWt_washClothes;

            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            //dataRow["TotalNetWt"] = Convert.ToDouble(DuvetCoversWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyDuvetCoversPercentage);
            //dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_DuvetCovers);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyDuvetCoversValue);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            //dataRow["PercentageByQty"] = totalNetWt_DuvetCoversYesterDay;
            dataRow["PercentageByQty"] = graphTargetDuvetCoversResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);





            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            //dataRow["TotalNetWt"] = Convert.ToDouble(TowelWoWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyTowelsPercentage);
            //dataRow["Quantity"] = Convert.ToDouble(this.totalNetWt_towels);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyTowelsValue);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            //dataRow["PercentageByQty"] = totalNetWt_towelsYesterDay;
            dataRow["PercentageByQty"] = graphTargettowelsResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            //dataRow["TotalNetWt"] = Convert.ToDouble(PillowSlipsWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyPillowSlipssPercentage);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyPillowSlipsValue);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            //dataRow["PercentageByQty"] = totalNetWt_pillowSlipsYesterDay;
            dataRow["PercentageByQty"] = graphTargetPillowSlipsResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            //dataRow["TotalNetWt"] = Convert.ToDouble(FlatSheetsWtActual);
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyFlatSheetsPercentage);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyFlatSheetsValue);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = graphTargetFlatSheetsResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyFittedSheetsPercentage);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyFittedSheetsValue);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = graphTargetFittedSheetsResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);


            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(graphActualQtyWashClothesPercentage);
            dataRow["Quantity"] = Convert.ToDouble(graphActualQtyWashClothesValue);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = graphTargetwashClothesResultValue;
            dataRow["PercentageByWt"] = 100;
            dtFinalData.Rows.Add(dataRow);




            #endregion

            // Generate dataset to send to report
            DataSet dsProductionStatistics = new System.Data.DataSet();
            dsProductionStatistics.Tables.Add(dtFinalData);

            // Call report viewer form
            this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                , dsProductionStatistics, 0, 0, 0);

        }


        private void GetDataFromDataTableForAll(DataTable dt)
        {
            this.totalNetWtForAllLIC = 0;
            this.totalQtyForAllLIC = 0;
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            try
            {

                foreach (DataRow dtRow in dt.Rows)
                {
                    string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

                    //if (LinenCat == "Flat Sheets" || LinenCat == "Fitted Sheets" || LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths")
                    //{
                        ///Added By Umesh on 10/08/2022
                        ///

                        DataRow dRow = dtManifestedbyLinenCategoryReportData.NewRow();

                        if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                        {
                            dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                            this.totalNetWt = this.totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                        else
                        {
                            dRow["NetWeight"] = "Combined";
                        }

                        int existingQty = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
                        {
                            existingQty = Convert.ToInt32(dRow["Quantity"]);
                        }

                        int qty = 0;

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quanity"])))
                        {
                            qty = Convert.ToInt32(dtRow["Quanity"]);
                        }

                        dRow["Quantity"] = existingQty + qty;


                        this.totalQtyForAllLIC = this.totalQtyForAllLIC + Convert.ToDouble(dtRow["Quanity"]);
                        this.totalNetWtForAllLIC = this.totalNetWtForAllLIC + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                        
                    }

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
            #region declaration

            TimeSpan newTime = new TimeSpan(05, 0, 0);
            TimeSpan lastTime = new TimeSpan(23, 0, 0);            
            this.currentDateTime = DateTime.Now.Date + newTime;
            this.lastMonthFirstDate = this.dtpSelectDate.Value;
            //Umesh : -remove the comment
            //this.lastMonthFirstDate = this.currentDateTime.AddDays(-2);
            this.lastMonthFirstDate = this.lastMonthFirstDate.AddDays(-2);
            this.lastMonthFirstDate =  this.lastMonthFirstDate.Date + newTime;
            this.lastMonthLastDate = this.lastMonthFirstDate;
            this.lastMonthLastDate = this.lastMonthLastDate.AddDays(-29);
            this.lastMonthLastDate = this.lastMonthLastDate.Date + newTime;
            this.previousDate = this.dtpSelectDate.Value;
            this.previousDate = this.previousDate.AddDays(-1);
            this.previousDate = this.previousDate.Date + newTime;            
            DataTable dtProductionStatisticsForLast30Days = new DataTable();
            DataTable dtProductionStatisticsOfYesterDay = new DataTable();
            DataTable dtProductionStatisticsForSelectedDay = new DataTable();


            double pendingDMFlatSheets = 0;
            double pendingDMFittedSheets = 0;
            double pendingDMPillowSlips = 0;
            double pendingDMDuvetCovers = 0;
            double pendingDMTowels = 0;
            double pendingDMWashClothes = 0;
            double pendingDMTowelsSpa = 0;
            double pendingDMWashClothesSpa = 0;
            double pendingDMFlatSheetsWt = 0;
            double pendingDMFittedSheetsWt = 0;
            double pendingDMPillowSlipsWt = 0;
            double pendingDMDuvetCoversWt = 0;
            double pendingDMTowelsWt = 0;
            double pendingDMWashClothesWt = 0;
            double pendingDMTowelsSpaWt = 0;
            double pendingDMWashClothesSpaWt = 0;

            #endregion
            
            #region DataTable definition

            DataTable dtFinalData = new DataTable();
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            DataTable dtFinalDataNewTable = new DataTable();
            dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
            dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
            dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
            dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
            dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
            dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
            dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

            dtFinalData.Columns.Add("LinenItemCategoryID");
            dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalData.Columns.Add("Quantity", typeof(System.Double));
            dtFinalData.Columns.Add("LinenItemCategory");
            dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
            dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

            dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
            dtFinalDataNewTable.Columns.Add("LinenItemCategory");
            dtFinalDataNewTable.Columns.Add("ACPW", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("Weight", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("PercentByWt", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("Quantity", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("PercentageByQty", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("WeightDistribution", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("ActualValue", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("ActualPercentage", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("TargetValue", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("TotalNetWt", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("DailyAverage", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("soilFactor", typeof(System.Double));
            dtFinalDataNewTable.Columns.Add("TodaysCS");
            dtFinalDataNewTable.Columns.Add("SoilFactorValue", typeof(System.Double));

            #endregion

            #region Calculations of Target Value

            #region Last 30 Days Calculation

            //Step 1 - 1. 30 days's weight & quantity , ACPW
            //verify that values are from report are matching or not - Done
            //check the formula for getting exact values - Done
            //Note - 24,55,125 value wrong in worksheet
            //Note - weight is wrong
            //weight , Qty and ACPW matched - DONE
            //getting the all data for last 30 days
            //dtProductionStatisticsForLast30Days = BL.OutgoingClean.vwManifestedForVarianceReportSelectProductionStatisticsReport2(
            //    this.lastMonthDate, this.selectedDate.Date + newTime);
            //DataTable dtProductionStatisticsFromCleanShipping = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2(this.lastMonthLastDate, this.lastMonthFirstDate.Date);


            DataTable dtProductionStatisticsFromCleanShipping = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLIC(this.lastMonthLastDate.Date, this.lastMonthFirstDate.Date, 0, 0, 0, 0, 1);
            GetDataFromDataTableForAll(dtProductionStatisticsFromCleanShipping);

            GetDataFromDataTable(dtProductionStatisticsFromCleanShipping);

            totalQty = 0;
            totalNetWt = 0;
            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes + this.totalQty_washClothes_spa + this.totalQty_towels_spa;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes + this.totalNetWt_towels_spa + this.totalNetWt_washClothes_spa;

            double ACPWValueFlatSheets = Math.Round((this.totalNetWt_FlatSheets / this.totalQty_FlatSheets), 3);
            double ACPWValueFittedSheets = Math.Round((this.totalNetWt_FittedSheets / this.totalQty_FittedSheets), 3);
            double ACPWValuepillowSlips = Math.Round((this.totalNetWt_pillowSlips / this.totalQty_pillowSlips), 3);
            double ACPWValueDuvetCovers = Math.Round((this.totalNetWt_DuvetCovers / this.totalQty_DuvetCovers), 3);
            double ACPWValuetowels = Math.Round(((this.totalNetWt_towels + this.totalNetWt_towels_spa) / (this.totalQty_towels + this.totalQty_towels_spa)), 3);
            double ACPWValuewashClothes = Math.Round(((this.totalNetWt_washClothes + this.totalNetWt_washClothes_spa) / (this.totalQty_washClothes + this.totalQty_washClothes_spa)), 3);


            double weightLast30DaysFlatSheets = this.totalNetWt_FlatSheets;
            double weightLast30DaysFittedSheets = this.totalNetWt_FittedSheets;
            double weightLast30DayspillowSlips = this.totalNetWt_pillowSlips;
            double weightLast30DaysDuvetCovers = this.totalNetWt_DuvetCovers;
            double weightLast30Daystowels = this.totalNetWt_towels + this.totalNetWt_towels_spa;
            double weightLast30DayswashClothes = this.totalNetWt_washClothes + this.totalNetWt_washClothes_spa;


            double QuantityLast30DaysFlatSheets = this.totalQty_FlatSheets;
            double QuantityLast30DaysFittedSheets = this.totalQty_FittedSheets;
            double QuantityLast30DayspillowSlips = this.totalQty_pillowSlips;
            double QuantityLast30DaysDuvetCovers = this.totalQty_DuvetCovers;
            double QuantityLast30Daystowels = this.totalQty_towels + this.totalQty_towels_spa;
            double QuantityLast30DayswashClothes = this.totalQty_washClothes + this.totalQty_washClothes_spa;


            double DailyAverage = (weightLast30DaysFlatSheets + weightLast30DaysFittedSheets + weightLast30DayspillowSlips + weightLast30DaysDuvetCovers + weightLast30Daystowels + weightLast30DayswashClothes) / 30;
            double Last30DaysAverage = this.totalNetWtForAllLIC / 30;

            //Setp 2 --- % by Wt & % by Qty
            //calculate % by weight - DONE

            #endregion


            #region Percentage distribution calculations

            double PerceByWeightFlatSheets = Math.Round(((this.totalNetWt_FlatSheets / totalNetWt) * 100), 3);
            double PerceByWeightFittedSheets = Math.Round(((this.totalNetWt_FittedSheets / totalNetWt) * 100), 3);
            double PerceByWeightpillowSlips = Math.Round(((this.totalNetWt_pillowSlips / totalNetWt) * 100), 3);
            double PerceByWeightDuvetCovers = Math.Round(((this.totalNetWt_DuvetCovers / totalNetWt) * 100), 3);
            double PerceByWeighttowels = Math.Round((((this.totalNetWt_towels + this.totalNetWt_towels_spa) / totalNetWt) * 100), 3);
            double PerceByWeightwashClothes = Math.Round((((this.totalNetWt_washClothes + this.totalNetWt_washClothes_spa) / totalNetWt) * 100), 3);


            double PerceByQuantityFlatSheets = Math.Round((this.totalQty_FlatSheets / totalQty) * 100);
            double PerceByQuantityFittedSheets = Math.Round((this.totalQty_FittedSheets / totalQty) * 100);
            double PerceByQuantitypillowSlips = Math.Round((this.totalQty_pillowSlips / totalQty) * 100);
            double PerceByQuantityDuvetCovers = Math.Round((this.totalQty_DuvetCovers / totalQty) * 100);
            double PerceByQuantitytowels = Math.Round(((this.totalQty_towels + this.totalQty_towels_spa) / totalQty) * 100);
            double PerceByQuantitywashClothes = Math.Round(((this.totalQty_washClothes + this.totalQty_washClothes_spa) / totalQty) * 100);



            #endregion

            #region Yesterdays Value Calculations

            //step 3 --- yesterdays pick up and distribution
            //yesterday's total qty match - in process
            //need to get data from soil receiving report - DONE
            //DateTime dt1 = DateTime.ParseExact((this.previousDate.Date + newTime).ToString(), format, CultureInfo.InvariantCulture);
            //DateTime dt2 = DateTime.ParseExact((this.selectedDate.Date + newTime).ToString(), format, CultureInfo.InvariantCulture);

            this.previousDate = this.dtpSelectDate.Value;
            this.previousDate = this.previousDate.AddDays(-1);
            this.previousDate = this.previousDate.Date + newTime;

            //string datetime1 = this.previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
            //string datetime2 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

            string datetime1 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");
            string datetime2 = this.previousDate.AddDays(1).ToString("MM/dd/yyyy  HH:mm:ss");

            dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(datetime1, datetime2);

            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(this.previousDate.Date + newTime, this.selectedDate.Date + newTime);
            //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(dt1, dt2);            
            //MessageBox.Show("dtProductionStatisticsOfYesterDay");

            double YesterdaysTotalWeight = 0;
            if (dtProductionStatisticsOfYesterDay.Rows.Count > 0)
            {
                foreach (DataRow dtRow in dtProductionStatisticsOfYesterDay.Rows)
                {
                    YesterdaysTotalWeight = YesterdaysTotalWeight + Convert.ToDouble(dtRow["NetWeight"]);
                }
            }


            //step 4 - target qty based on wt distribution
            //weight distribution -  DONE
            //target Qty - DONE

            double titleSoilFactor = Convert.ToDouble(this.txtSoilFactor.Text);
            double titleSoilFactorValue = Math.Round(YesterdaysTotalWeight - (titleSoilFactor * (YesterdaysTotalWeight / 100)));

            double WeightDistributionOnYesterdaysPickupFlatSheets = Math.Round(titleSoilFactorValue * (PerceByWeightFlatSheets / 100));
            double WeightDistributionOnYesterdaysPickupFittedSheets = Math.Round(titleSoilFactorValue * (PerceByWeightFittedSheets / 100));
            double WeightDistributionOnYesterdaysPickuppillowSlips = Math.Round(titleSoilFactorValue * (PerceByWeightpillowSlips / 100));
            double WeightDistributionOnYesterdaysPickupDuvetCovers = Math.Round(titleSoilFactorValue * (PerceByWeightDuvetCovers / 100));
            double WeightDistributionOnYesterdaysPickuptowels = Math.Round(titleSoilFactorValue * (PerceByWeighttowels / 100));
            double WeightDistributionOnYesterdaysPickupwashClothes = Math.Round(titleSoilFactorValue * (PerceByWeightwashClothes / 100));

            double TargetQtyBasedOnWtDistributionFlatSheets = Math.Round(WeightDistributionOnYesterdaysPickupFlatSheets / ACPWValueFlatSheets);
            double TargetQtyBasedOnWtDistributionFittedSheets = Math.Round(WeightDistributionOnYesterdaysPickupFittedSheets / ACPWValueFittedSheets);
            double TargetQtyBasedOnWtDistributionpillowSlips = Math.Round(WeightDistributionOnYesterdaysPickuppillowSlips / ACPWValuepillowSlips);
            double TargetQtyBasedOnWtDistributionDuvetCovers = Math.Round(WeightDistributionOnYesterdaysPickupDuvetCovers / ACPWValueDuvetCovers);
            double TargetQtyBasedOnWtDistributiontowels = Math.Round(WeightDistributionOnYesterdaysPickuptowels / ACPWValuetowels);
            double TargetQtyBasedOnWtDistributionwashClothes = Math.Round(WeightDistributionOnYesterdaysPickupwashClothes / ACPWValuewashClothes);


            //double WeightDistributionOnYesterdaysPickupFlatSheets = Math.Round(YesterdaysTotalWeight * (PerceByWeightFlatSheets / 100));
            //double WeightDistributionOnYesterdaysPickupFittedSheets = Math.Round(YesterdaysTotalWeight * (PerceByWeightFittedSheets / 100));
            //double WeightDistributionOnYesterdaysPickuppillowSlips = Math.Round(YesterdaysTotalWeight * (PerceByWeightpillowSlips / 100));
            //double WeightDistributionOnYesterdaysPickupDuvetCovers = Math.Round(YesterdaysTotalWeight * (PerceByWeightDuvetCovers / 100));
            //double WeightDistributionOnYesterdaysPickuptowels = Math.Round(YesterdaysTotalWeight * (PerceByWeighttowels / 100));
            //double WeightDistributionOnYesterdaysPickupwashClothes = Math.Round(YesterdaysTotalWeight * (PerceByWeightwashClothes / 100));

            //double TargetQtyBasedOnWtDistributionFlatSheets = Math.Round(WeightDistributionOnYesterdaysPickupFlatSheets / ACPWValueFlatSheets);
            //double TargetQtyBasedOnWtDistributionFittedSheets = Math.Round(WeightDistributionOnYesterdaysPickupFittedSheets / ACPWValueFittedSheets);
            //double TargetQtyBasedOnWtDistributionpillowSlips = Math.Round(WeightDistributionOnYesterdaysPickuppillowSlips / ACPWValuepillowSlips);
            //double TargetQtyBasedOnWtDistributionDuvetCovers = Math.Round(WeightDistributionOnYesterdaysPickupDuvetCovers / ACPWValueDuvetCovers);
            //double TargetQtyBasedOnWtDistributiontowels = Math.Round(WeightDistributionOnYesterdaysPickuptowels / ACPWValuetowels);
            //double TargetQtyBasedOnWtDistributionwashClothes = Math.Round(WeightDistributionOnYesterdaysPickupwashClothes / ACPWValuewashClothes);

            #endregion
            
            #endregion
            
            #region Calculation of Actual values 
            //STEP 5 - 5. actual value 
            //get from production by LIC - DONE
            //get pending from clean shipping - In process

            this.ActualDate = this.selectedDate.AddDays(1);

            dtProductionStatisticsForSelectedDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActual(this.selectedDate.Date + newTime, this.selectedDate, 0, 0, 0, 0, 1);
            //DataTable dtProductionStatisticsForSelectedDay1 = BL.Manifest.GetDataFromSimpleCodeForPS2Report(this.selectedDate.Date + newTime, DateTime.Now, 0, 0);
            //MessageBox.Show("dtProductionStatisticsOfYesterDay");    
           
            GetDataFromDataTable(dtProductionStatisticsForSelectedDay);

            totalQty = 0;
            totalNetWt = 0;

            totalQty = this.totalQty_FlatSheets + this.totalQty_FittedSheets + this.totalQty_pillowSlips + this.totalQty_DuvetCovers + this.totalQty_towels + this.totalQty_washClothes + this.totalQty_washClothes_spa + this.totalQty_towels_spa;
            totalNetWt = this.totalNetWt_FlatSheets + this.totalNetWt_FittedSheets + this.totalNetWt_pillowSlips + this.totalNetWt_DuvetCovers + this.totalNetWt_towels + this.totalNetWt_washClothes + this.totalNetWt_towels_spa + this.totalNetWt_washClothes_spa;

            //pending DM values - Need to verify

            DataTable dtPendingManifests = BL.OutgoingClean.OutgoingCleanPendingManifests(this.selectedDate.Date + newTime );
     
 
            #region getting pending values
            foreach (DataRow dtRow in dtPendingManifests.Rows)
            {
                string LinenCat = "";

                //4	Flat Sheets
                //    5	Towels w/o wc
                //        53	Wash cloths
                //            22	Fitted Sheets
                //                44	Pillow Slips
                //                    32	Duvet Covers
                if (dtRow["LinenItemCategoryID"].ToString() == "4")
                {
                    LinenCat = "Flat Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "5")
                {
                    LinenCat = "Towels w/o wc";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "53")
                {
                    LinenCat = "Wash cloths";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "22")
                {
                    LinenCat = "Fitted Sheets";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "44")
                {
                    LinenCat = "Pillow Slips";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "32")
                {
                    LinenCat = "Duvet Covers";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "12")
                {
                    LinenCat = "Spa Towels w/o wc";
                }
                if (dtRow["LinenItemCategoryID"].ToString() == "54")
                {
                    LinenCat = "Spa Wash Cloths";
                }



                if (LinenCat == "Flat Sheets")
                {
                    pendingDMFlatSheets = pendingDMFlatSheets + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMFlatSheetsWt = pendingDMFlatSheetsWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_FlatSheets = this.totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Fitted Sheets")
                {
                    pendingDMFittedSheets = pendingDMFittedSheets + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMFittedSheetsWt = pendingDMFittedSheetsWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_FittedSheets = this.totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Pillow Slips")
                {
                    pendingDMPillowSlips = pendingDMPillowSlips + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMPillowSlipsWt = pendingDMPillowSlipsWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_pillowSlips = this.totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Duvet Covers")
                {
                    pendingDMDuvetCovers = pendingDMDuvetCovers + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMDuvetCoversWt = pendingDMDuvetCoversWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_DuvetCovers = this.totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Towels w/o wc")
                {
                    pendingDMTowels = pendingDMTowels + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMTowelsWt = pendingDMTowelsWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
                if (LinenCat == "Wash cloths")
                {
                    pendingDMWashClothes = pendingDMWashClothes + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMWashClothesWt = pendingDMWashClothesWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }

                if (LinenCat == "Spa Towels w/o wc")
                {
                    pendingDMTowelsSpa = pendingDMTowelsSpa + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMTowelsSpaWt = pendingDMTowelsSpaWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_towels = this.totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                }
                if (LinenCat == "Spa Wash Cloths")
                {
                    pendingDMWashClothesSpa = pendingDMWashClothesSpa + Convert.ToDouble(dtRow["Quanity"]);
                    pendingDMWashClothesSpaWt = pendingDMWashClothesSpaWt + Convert.ToDouble(dtRow["NetWeight"]);
                    //this.totalNetWt_washClothes = this.totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                }
               
            }

            #endregion


            double graphActualQtyFlatSheetsValue = this.totalQty_FlatSheets + pendingDMFlatSheets;
            double graphActualQtyFittedSheetsValue = this.totalQty_FittedSheets + pendingDMFittedSheets;
            double graphActualQtyPillowSlipsValue = this.totalQty_pillowSlips + pendingDMPillowSlips;
            double graphActualQtyDuvetCoversValue = this.totalQty_DuvetCovers + pendingDMDuvetCovers;
            double graphActualQtyTowelsValue = this.totalQty_towels + pendingDMTowels + this.totalQty_towels_spa + pendingDMTowelsSpa;
            double graphActualQtyWashClothesValue = this.totalQty_washClothes + pendingDMWashClothes + this.totalQty_washClothes_spa + pendingDMWashClothesSpa;
           
            //double actualTotalWt = 0;
            //if (dtProductionStatisticsForSelectedDay.Rows.Count > 0)
            //{
            //    foreach (DataRow dtRow in dtProductionStatisticsForSelectedDay.Rows)
            //    {
            //        actualTotalWt = actualTotalWt + Convert.ToDouble(dtRow["NetWeight"]);
            //    }
            //}

            //actualTotalWt = 0;
            //if (dtProductionStatisticsForSelectedDay1.Rows.Count > 0)
            //{
            //    foreach (DataRow dtRow in dtProductionStatisticsForSelectedDay1.Rows)
            //    {
            //        actualTotalWt = actualTotalWt + Convert.ToDouble(dtRow["NetWeight"]);
            //    }
            //}
            //datetime1 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");
            //datetime2 = this.previousDate.AddDays(1).ToString("MM/dd/yyyy  HH:mm:ss");
            //DataTable dtProductionStatisticsOfYesterDay1 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(datetime1, datetime2);
            ////MessageBox.Show("dtProductionStatisticsOfYesterDay");
            //double totalQtyYest = 0;
            //if (dtProductionStatisticsOfYesterDay1.Rows.Count > 0)
            //{
            //    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDay1.Rows)
            //    {
            //        totalQtyYest = totalQtyYest + Convert.ToDouble(dtRow["NetWeight"]);
            //    }
            //}

            #endregion    

            #region preparing data for report


            double graphActualQtyPercentageWithTargetFlatSheets = Math.Round((graphActualQtyFlatSheetsValue / TargetQtyBasedOnWtDistributionFlatSheets) * 100);
            double graphActualQtyPercentageWithTargetFittedSheets = Math.Round((graphActualQtyFittedSheetsValue / TargetQtyBasedOnWtDistributionFittedSheets) * 100);
            double graphActualQtyPercentageWithTargetPillowSlips = Math.Round((graphActualQtyPillowSlipsValue / TargetQtyBasedOnWtDistributionpillowSlips) * 100);
            double graphActualQtyPercentageWithTargetDuvetCovers = Math.Round((graphActualQtyDuvetCoversValue / TargetQtyBasedOnWtDistributionDuvetCovers) * 100);
            double graphActualQtyPercentageWithTargetTowels = Math.Round((graphActualQtyTowelsValue / TargetQtyBasedOnWtDistributiontowels) * 100);
            double graphActualQtyPercentageWithTargetWashClothes = Math.Round((graphActualQtyWashClothesValue / TargetQtyBasedOnWtDistributionwashClothes) * 100);



            double graphRemainingQtyPercentageWithTargetFlatSheets = 0;
            double graphRemainingQtyPercentageWithTargetFittedSheets = 0;
            double graphRemainingQtyPercentageWithTargetPillowSlips = 0;
            double graphRemainingQtyPercentageWithTargetTowels = 0;
            double graphRemainingQtyPercentageWithTargetDuvetCovers = 0;
            double graphRemainingQtyPercentageWithTargetWashClothes = 0;


            if (graphActualQtyPercentageWithTargetFlatSheets < 100)
            {
                graphRemainingQtyPercentageWithTargetFlatSheets = 100 - graphActualQtyPercentageWithTargetFlatSheets;

            }
            if (graphActualQtyPercentageWithTargetFittedSheets < 100)
            {
                graphRemainingQtyPercentageWithTargetFittedSheets = 100 - graphActualQtyPercentageWithTargetFittedSheets;

            }
            if (graphActualQtyPercentageWithTargetPillowSlips < 100)
            {
                graphRemainingQtyPercentageWithTargetPillowSlips = 100 - graphActualQtyPercentageWithTargetPillowSlips;

            }
            if (graphActualQtyPercentageWithTargetTowels < 100)
            {
                graphRemainingQtyPercentageWithTargetTowels = 100 - graphActualQtyPercentageWithTargetTowels;

            }
            if (graphActualQtyPercentageWithTargetDuvetCovers < 100)
            {
                graphRemainingQtyPercentageWithTargetDuvetCovers = 100 - graphActualQtyPercentageWithTargetDuvetCovers;

            }
            if (graphActualQtyPercentageWithTargetWashClothes < 100)
            {
                graphRemainingQtyPercentageWithTargetWashClothes = 100 - graphActualQtyPercentageWithTargetWashClothes;
            }

            #region new table data 
            
            DataRow dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 32;
            dataRowNew["LinenItemCategory"] = "Duvet Covers";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValueDuvetCovers);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30DaysDuvetCovers);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeightDuvetCovers);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30DaysDuvetCovers);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantityDuvetCovers);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickupDuvetCovers);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyDuvetCoversValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetDuvetCovers);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributionDuvetCovers);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetDuvetCovers;
            dataRowNew["YesterdaysTotalWeight"] = YesterdaysTotalWeight;
            dataRowNew["DailyAverage"] = DailyAverage;
            dataRowNew["soilFactor"] = titleSoilFactor;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = Convert.ToDouble(titleSoilFactorValue);                 
            dtFinalDataNewTable.Rows.Add(dataRowNew);



            dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 44;
            dataRowNew["LinenItemCategory"] = "Pillow Slips";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValuepillowSlips);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30DayspillowSlips);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeightpillowSlips);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30DayspillowSlips);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantitypillowSlips);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickuppillowSlips);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyPillowSlipsValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetPillowSlips);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributionpillowSlips);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetPillowSlips;
            dataRowNew["YesterdaysTotalWeight"] = 0;
            dataRowNew["DailyAverage"]= 0;
            dataRowNew["soilFactor"] = 0;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = 0;
            dtFinalDataNewTable.Rows.Add(dataRowNew);


            dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 22;
            dataRowNew["LinenItemCategory"] = "Fitted Sheets";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValueFittedSheets);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30DaysFittedSheets);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeightFittedSheets);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30DaysFittedSheets);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantityFittedSheets);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickupFittedSheets);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyFittedSheetsValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetFittedSheets);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributionFittedSheets);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetFittedSheets;
            dataRowNew["YesterdaysTotalWeight"] = 0;
            dataRowNew["DailyAverage"] = 0;
            dataRowNew["soilFactor"] = 0;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = 0;
            dtFinalDataNewTable.Rows.Add(dataRowNew);



            dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 53;
            dataRowNew["LinenItemCategory"] = "Wash cloths";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValuewashClothes);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30DayswashClothes);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeightwashClothes);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30DayswashClothes);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantitywashClothes);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickupwashClothes);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyWashClothesValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetWashClothes);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributionwashClothes);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetWashClothes;
            dataRowNew["YesterdaysTotalWeight"] = 0;
            dataRowNew["DailyAverage"] = 0;
            dataRowNew["soilFactor"] = 0;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = 0;
            dtFinalDataNewTable.Rows.Add(dataRowNew);




            dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 5;
            dataRowNew["LinenItemCategory"] = "Towels w/o wc";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValuetowels);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30Daystowels);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeighttowels);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30Daystowels);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantitytowels);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickuptowels);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyTowelsValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetTowels);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributiontowels);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetTowels;
            dataRowNew["YesterdaysTotalWeight"] = 0;
            dataRowNew["DailyAverage"] = 0;
            dataRowNew["soilFactor"] = 0;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = 0;
            dtFinalDataNewTable.Rows.Add(dataRowNew);



            dataRowNew = dtFinalDataNewTable.NewRow();
            dataRowNew["LinenItemCategoryID"] = 4;
            dataRowNew["LinenItemCategory"] = "Flat Sheets";
            dataRowNew["ACPW"] = Convert.ToDouble(ACPWValueFlatSheets);
            dataRowNew["Weight"] = Convert.ToDouble(weightLast30DaysFlatSheets);
            dataRowNew["PercentByWt"] = Convert.ToDouble(PerceByWeightFlatSheets);
            dataRowNew["Quantity"] = Convert.ToDouble(QuantityLast30DaysFlatSheets);
            dataRowNew["PercentageByQty"] = Convert.ToDouble(PerceByQuantityFlatSheets);
            dataRowNew["WeightDistribution"] = Convert.ToDouble(WeightDistributionOnYesterdaysPickupFlatSheets);
            dataRowNew["ActualValue"] = Convert.ToDouble(graphActualQtyFlatSheetsValue);
            dataRowNew["ActualPercentage"] = Convert.ToDouble(graphActualQtyPercentageWithTargetFlatSheets);
            dataRowNew["TargetValue"] = Convert.ToDouble(TargetQtyBasedOnWtDistributionFlatSheets);
            dataRowNew["TotalNetWt"] = graphRemainingQtyPercentageWithTargetFlatSheets;
            dataRowNew["YesterdaysTotalWeight"] = 0;
            dataRowNew["DailyAverage"] = 0;
            dataRowNew["soilFactor"] =0;
            dataRowNew["TodaysCS"] = 0;
            dataRowNew["SoilFactorValue"] = 0;
            dtFinalDataNewTable.Rows.Add(dataRowNew);




            #endregion
           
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

        private void customLabel1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }      
    }
}

