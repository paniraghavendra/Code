using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
            
    public partial class PPOHReportForm : Form
    {
        private DateTime selectedDate;
        private ReportNameEnum reportName;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;


        //Define Variables
        double YesterdaysTotalWeightForPlant2 = 0;
        double YesterdaysTotalWeightForPlant3 = 0;
        double soilFactorForPlant2 = 0;
        double PPoHValueForPlant2 = 0;
        double totalAssociatesForPlant2 = 0;
        double PercentageWeightDistributionForPlant2 = 0;
        double soilFactorForPlant3 = 0;
        double PPoHValueForPlant3 = 0;
        double totalAssociatesForPlant3 = 0;
        double PercentageWeightDistributionForPlant3 = 0;
        string ProductionStartTimePlant2 = string.Empty;
        string ProductionStartTimePlant3 = string.Empty;
        string ProductionEndTimePlant2 = string.Empty;
        string ProductionEndTimePlant3 = string.Empty;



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


        public PPOHReportForm()
        {
            InitializeComponent();
        }

        public PPOHReportForm(string menuName)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

        }
        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                this.selectedDate = this.dtpSelectDate.Value;
                this.GenerateReportNewTestingForQtyForNewTable();
            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void GenerateReportNewTestingForQtyForNewTable2()
        {
            try
            {
                #region declaration


                DataTable dtProductionStatisticsForLast30Days = new DataTable();
                DataTable dtProductionStatisticsOfYesterDayForPlant2 = new DataTable();
                DataTable dtProductionStatisticsOfYesterDayForPlant3 = new DataTable();
                DataTable dtProductionStatisticsForSelectedDay = new DataTable();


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
                dtFinalData.Columns.Add("LinenItemCategory", typeof(System.Double));
                dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
                dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
                dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

                dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
                dtFinalDataNewTable.Columns.Add("LinenItemCategory", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ACPW", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ACPWForPlant3");
                dtFinalDataNewTable.Columns.Add("Weight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentByWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentByWtForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("Quantity", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("QuantityForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentageByQty", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightDistribution", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentageByQtyForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightDistributionForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualPercentage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TargetValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TotalNetWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("DailyAverage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("soilFactor", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TodaysCS");
                dtFinalDataNewTable.Columns.Add("SoilFactorValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentWeightDistributionPlant2", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentWeightDistributionPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("LinenItemCategoryForPlant3");
                dtFinalDataNewTable.Columns.Add("TargetWeightForPlant2", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant2");
                dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant3");
                dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant2");
                dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant3");
                dtFinalDataNewTable.Columns.Add("TargetWeightForPlant3");
                dtFinalDataNewTable.Columns.Add("PoundsCompletedPlant2");
                dtFinalDataNewTable.Columns.Add("PoundsCompletedPlant3");


                #endregion

                #region preparing data for report

                TimeSpan newTime = new TimeSpan(05, 0, 0);
                DateTime previousDate = this.selectedDate.Date + newTime;
                //currentDateTime = currentDateTime.Date + newTime;

                //string datetime1 = this.previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                //string datetime2 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

                string datetime1 = previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                string datetime2 = previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

                dtProductionStatisticsOfYesterDayForPlant2 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2, 2);

                dtProductionStatisticsOfYesterDayForPlant3 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2, 3);



                // Added by Umesh on 28/07/2023 for plant 2

                double YesterdaysTotalWeightForPlant2 = 0;
                if (dtProductionStatisticsOfYesterDayForPlant2.Rows.Count > 0)
                {
                    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDayForPlant2.Rows)
                    {
                        YesterdaysTotalWeightForPlant2 = YesterdaysTotalWeightForPlant2 + Convert.ToDouble(dtRow["NetWeight"]);
                    }
                }


                // Added by Umesh on 28/07/2023 for plant 3
                double YesterdaysTotalWeightForPlant3 = 0;
                if (dtProductionStatisticsOfYesterDayForPlant3.Rows.Count > 0)
                {
                    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDayForPlant3.Rows)
                    {
                        YesterdaysTotalWeightForPlant3 = YesterdaysTotalWeightForPlant3 + Convert.ToDouble(dtRow["NetWeight"]);
                    }
                }

                double soilFactorForPlant2 = 0;
                double PPoHValueForPlant2 = 0;
                double totalAssociatesForPlant2 = 0;
                double PercentageWeightDistributionForPlant2 = 0;

                double soilFactorForPlant3 = 0;
                double PPoHValueForPlant3 = 0;
                double totalAssociatesForPlant3 = 0;
                double PercentageWeightDistributionForPlant3 = 0;

                string DayOfWeek = previousDate.DayOfWeek.ToString();

                string ProductionStartTimePlant2 = string.Empty;
                string ProductionStartTimePlant3 = string.Empty;
                string ProductionEndTimePlant2 = string.Empty;
                string ProductionEndTimePlant3 = string.Empty;

                DataTable dt = BL.Common.GetDataForPPOHReport();
                foreach (DataRow dtRow in dt.Rows)
                {
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        totalAssociatesForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        PPoHValueForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "SoilFactor")
                    {
                        soilFactorForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        PercentageWeightDistributionForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "StartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        ProductionStartTimePlant2 = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        ProductionEndTimePlant2 = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == DayOfWeek && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        totalAssociatesForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        PPoHValueForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "SoilFactor")
                    {
                        soilFactorForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        PercentageWeightDistributionForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "StartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        ProductionStartTimePlant3 = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        ProductionEndTimePlant3 = VC.ToString(dtRow["Value"]);
                    }
                }

                double lessSoilFactorValueForPlant2 = Math.Round(YesterdaysTotalWeightForPlant2 - (YesterdaysTotalWeightForPlant2 * (soilFactorForPlant2 / 100)), 0);

                double weightsame = lessSoilFactorValueForPlant2;

                lessSoilFactorValueForPlant2 = lessSoilFactorValueForPlant2 * (PercentageWeightDistributionForPlant2 / 100);

                double lessSoilFactorValueForPlant3 = Math.Round(YesterdaysTotalWeightForPlant3 - (YesterdaysTotalWeightForPlant3 * (soilFactorForPlant3 / 100)), 0);

                double TargetWeightForPlant3 = lessSoilFactorValueForPlant3;

                lessSoilFactorValueForPlant3 = weightsame * (PercentageWeightDistributionForPlant3 / 100);

                double totalHoursForPlant2 = Math.Round(lessSoilFactorValueForPlant2 / PPoHValueForPlant2, 1);

                double totalHoursForPlant3 = Math.Round(lessSoilFactorValueForPlant3 / PPoHValueForPlant3, 1);



                double requiredHoursForPlant2 = totalHoursForPlant2 / totalAssociatesForPlant2;

                double requiredHoursForPlant3 = totalHoursForPlant3 / totalAssociatesForPlant3;


                //Calculation of Production End Target
                //1) Start w/ Production Start Time

                string[] cTimePlant2 = ProductionStartTimePlant2.Split(':');
                TimeSpan tSpanPlant2 = new TimeSpan(Convert.ToInt32(cTimePlant2[0].ToString()), Convert.ToInt32(cTimePlant2[1].ToString()), 0);

                string[] cTimePlant3 = ProductionStartTimePlant3.Split(':');
                TimeSpan tSpanPlant3 = new TimeSpan(Convert.ToInt32(cTimePlant3[0].ToString()), Convert.ToInt32(cTimePlant3[1].ToString()), 0);


                //TimeSpan timeSpan = ParseTimeString(ProductionStartTimePlant2);

                //var productionEndTragetPlant2 = ProductionStartTimePlant2;

                //2) Add Projected Hours/Associate

                TimeSpan hoursToAddTimeSpanPlant2 = TimeSpan.FromHours(Convert.ToInt32(Math.Round(requiredHoursForPlant2, 0)));
                TimeSpan updatedTimeSpanPlant2 = tSpanPlant2.Add(hoursToAddTimeSpanPlant2);

                TimeSpan hoursToAddTimeSpanPlant3 = TimeSpan.FromHours(Convert.ToInt32(Math.Round(requiredHoursForPlant3, 0)));
                TimeSpan updatedTimeSpanPlant3 = tSpanPlant2.Add(hoursToAddTimeSpanPlant3);


                //productionEndTragetPlant2 = productionEndTragetPlant2 + Convert.ToDouble(requiredHoursForPlant2);

                //3) Add 1 hour (15 minute break, 1/2 hour lunch break, 15 minute break)

                hoursToAddTimeSpanPlant2 = TimeSpan.FromHours(1);
                updatedTimeSpanPlant2 = updatedTimeSpanPlant2.Add(hoursToAddTimeSpanPlant2);

                hoursToAddTimeSpanPlant3 = TimeSpan.FromHours(1);
                updatedTimeSpanPlant3 = updatedTimeSpanPlant3.Add(hoursToAddTimeSpanPlant3);


                //productionEndTragetPlant2 = productionEndTragetPlant2 + 1;

                //4) Round to nearest 15 minute time

                // Input time as a TimeSpan
                //TimeSpan inputTime = new TimeSpan(12, 37, 0); // Example time: 12:37:00

                // Round to the nearest 15 minutes
                TimeSpan roundedTimePlant2 = RoundTimeToNearest15Minutes(updatedTimeSpanPlant2);

                TimeSpan roundedTimePlant3 = RoundTimeToNearest15Minutes(updatedTimeSpanPlant3);

                ProductionEndTimePlant2 = roundedTimePlant2.ToString();
                ProductionEndTimePlant3 = roundedTimePlant3.ToString();


                DataTable dtProductionStatisticsForSelectedDayPlant2 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActualWithPlantId(this.selectedDate.Date + newTime, this.selectedDate, 0, 0, 0, 0, 1,2);

                DataTable dtProductionStatisticsForSelectedDayPlant3 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActualWithPlantId(this.selectedDate.Date + newTime, this.selectedDate, 0, 0, 0, 0, 1,3);

                double poundCompletedPlant2 = 0;
                double poundCompletedPlant3 = 0;

                foreach (DataRow dtRow in dtProductionStatisticsForSelectedDayPlant2.Rows)
                {
                        if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                        {
                            poundCompletedPlant2 = poundCompletedPlant2 + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                        }
                }


                foreach (DataRow dtRow in dtProductionStatisticsForSelectedDayPlant3.Rows)
                {
                    if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                    {
                        poundCompletedPlant3 = poundCompletedPlant3 + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    }
                }

                #region new table data

                DataRow dataRowNew = dtFinalDataNewTable.NewRow();
                dataRowNew["LinenItemCategoryID"] = 32;
                dataRowNew["LinenItemCategory"] = Convert.ToDouble(YesterdaysTotalWeightForPlant2);
                if (Convert.ToDouble(YesterdaysTotalWeightForPlant3) < 1)
                {
                    dataRowNew["LinenItemCategoryForPlant3"] = 0;
                }
                else
                {
                    dataRowNew["LinenItemCategoryForPlant3"] = Convert.ToDouble(YesterdaysTotalWeightForPlant3);
                }
                dataRowNew["ACPW"] = Convert.ToDouble(soilFactorForPlant2);
                dataRowNew["ACPWForPlant3"] = "n/a";
                dataRowNew["Weight"] = Convert.ToDouble(lessSoilFactorValueForPlant2);
                dataRowNew["WeightForPlant3"] = Convert.ToDouble(lessSoilFactorValueForPlant3);
                dataRowNew["PercentByWt"] = Convert.ToDouble(PPoHValueForPlant2);
                dataRowNew["PercentByWtForPlant3"] = Convert.ToDouble(PPoHValueForPlant3);
                dataRowNew["Quantity"] = Convert.ToDouble(totalHoursForPlant2);
                dataRowNew["QuantityForPlant3"] = Convert.ToDouble(totalHoursForPlant3);
                dataRowNew["PercentageByQty"] = Convert.ToDouble(totalAssociatesForPlant2);
                dataRowNew["PercentageByQtyForPlant3"] = Convert.ToDouble(totalAssociatesForPlant3);
                dataRowNew["WeightDistribution"] = CalculateWeightDistribution(totalHoursForPlant2, totalAssociatesForPlant2);
                dataRowNew["WeightDistributionForPlant3"] = CalculateWeightDistribution(totalHoursForPlant3, totalAssociatesForPlant3);
                //dataRowNew["WeightDistribution"] = Convert.ToDouble(totalHoursForPlant2) / Convert.ToDouble(totalAssociatesForPlant2);// Convert.ToDouble(requiredHoursForPlant2);
                //dataRowNew["WeightDistributionForPlant3"] = Convert.ToDouble(totalHoursForPlant3) / Convert.ToDouble(totalAssociatesForPlant3);// Convert.ToDouble(requiredHoursForPlant3);
                dataRowNew["ActualValue"] = Convert.ToDouble(0);
                dataRowNew["ActualPercentage"] = Convert.ToDouble(0);
                dataRowNew["TargetValue"] = Convert.ToDouble(0);
                dataRowNew["TotalNetWt"] = 0;
                dataRowNew["YesterdaysTotalWeight"] = 0;
                dataRowNew["DailyAverage"] = 0;
                dataRowNew["soilFactor"] = 0;
                dataRowNew["TodaysCS"] = 0;
                dataRowNew["SoilFactorValue"] = Convert.ToDouble(0);
                dataRowNew["PercentWeightDistributionPlant2"] = Convert.ToDouble(PercentageWeightDistributionForPlant2);
                dataRowNew["PercentWeightDistributionPlant3"] = Convert.ToDouble(PercentageWeightDistributionForPlant3);
                dataRowNew["ProductionStartTimePlant2"] = ProductionStartTimePlant2;
                dataRowNew["ProductionStartTimePlant3"] = ProductionStartTimePlant3;
                dataRowNew["TargetWeightForPlant2"] = Convert.ToDouble(weightsame);
                dataRowNew["TargetWeightForPlant3"] = Convert.ToDouble(TargetWeightForPlant3);
                dataRowNew["ProductionEndTimePlant2"] = ProductionEndTimePlant2;
                dataRowNew["ProductionEndTimePlant3"] = ProductionEndTimePlant3;
                dataRowNew["PoundsCompletedPlant2"] = poundCompletedPlant2;
                dataRowNew["PoundsCompletedPlant3"] = poundCompletedPlant3;
                

                //dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant2");
                //dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant3");
                //dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant2");
                //dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant3");
                dtFinalDataNewTable.Rows.Add(dataRowNew);

                DataTable dtClientSummary = BL.Manifest.GetManifestViewForClientWiseSummaryWithoutEntity();

                #endregion

                #endregion

                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtFinalDataNewTable);
                dsProductionStatistics.Tables.Add(dtClientSummary);

                // Call report viewer form
                this.OpenReportViewer2(Enums.ReportNameEnum.LaborProjectionReport2
                    , dsProductionStatistics, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        
        double CalculateWeightDistribution(object totalHours, object totalAssociates)
        {
            if (totalHours == null || totalAssociates == null || Convert.ToDouble(totalAssociates) == 0)
                return 0;
        
            return Convert.ToDouble(totalHours) / Convert.ToDouble(totalAssociates);
        }

        
        private void GenerateReportNewTestingForQtyForNewTable()
        {
            try
            {
                #region declaration


                DataTable dtProductionStatisticsForLast30Days = new DataTable();
                DataTable dtProductionStatisticsOfYesterDayForPlant2 = new DataTable();
                DataTable dtProductionStatisticsOfYesterDayForPlant3 = new DataTable();
                DataTable dtProductionStatisticsForSelectedDay = new DataTable();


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
                dtFinalData.Columns.Add("LinenItemCategory", typeof(System.Double));
                dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
                dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
                dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

                dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
                dtFinalDataNewTable.Columns.Add("LinenItemCategory", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ACPW", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ACPWForPlant3");
                dtFinalDataNewTable.Columns.Add("Weight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentByWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentByWtForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("Quantity", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("QuantityForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentageByQty", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightDistribution", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentageByQtyForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightDistributionForPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualPercentage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TargetValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TotalNetWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("DailyAverage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("soilFactor", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TodaysCS");
                dtFinalDataNewTable.Columns.Add("SoilFactorValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentWeightDistributionPlant2", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentWeightDistributionPlant3", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("LinenItemCategoryForPlant3");
                dtFinalDataNewTable.Columns.Add("TargetWeightForPlant2", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant2");
                dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant3");
                dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant2");
                dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant3");
                dtFinalDataNewTable.Columns.Add("TargetWeightForPlant3");
                
                
                #endregion

                #region preparing data for report

                TimeSpan newTime = new TimeSpan(05, 0, 0);
                DateTime previousDate = this.selectedDate.Date + newTime;
                //currentDateTime = currentDateTime.Date + newTime;

                //string datetime1 = this.previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                //string datetime2 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

                string datetime1 = previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                string datetime2 = previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

                dtProductionStatisticsOfYesterDayForPlant2 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2,2);

                dtProductionStatisticsOfYesterDayForPlant3 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2, 3);


                
                // Added by Umesh on 28/07/2023 for plant 2

                double YesterdaysTotalWeightForPlant2 = 0;
                if (dtProductionStatisticsOfYesterDayForPlant2.Rows.Count > 0)
                {
                    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDayForPlant2.Rows)
                    {
                        YesterdaysTotalWeightForPlant2 = YesterdaysTotalWeightForPlant2 + Convert.ToDouble(dtRow["NetWeight"]);
                    }
                }


                // Added by Umesh on 28/07/2023 for plant 3
                double YesterdaysTotalWeightForPlant3 = 0;
                if (dtProductionStatisticsOfYesterDayForPlant3.Rows.Count > 0)
                {
                    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDayForPlant3.Rows)
                    {
                        YesterdaysTotalWeightForPlant3 = YesterdaysTotalWeightForPlant3 + Convert.ToDouble(dtRow["NetWeight"]);
                    }
                }

                    double soilFactorForPlant2 =0;
                    double PPoHValueForPlant2 = 0;
                    double totalAssociatesForPlant2 = 0;
                    double PercentageWeightDistributionForPlant2 = 0;

                    double soilFactorForPlant3 = 0;
                    double PPoHValueForPlant3 = 0;
                    double totalAssociatesForPlant3 = 0;
                    double PercentageWeightDistributionForPlant3 = 0;

                    string DayOfWeek = previousDate.DayOfWeek.ToString();

                    string ProductionStartTimePlant2 = string.Empty;
                    string ProductionStartTimePlant3 = string.Empty;
                    string ProductionEndTimePlant2 = string.Empty;
                    string ProductionEndTimePlant3 = string.Empty;

                    DataTable dt = BL.Common.GetDataForPPOHReport();
                 foreach (DataRow dtRow in dt.Rows)
                 {
                     if (VC.ToString(dtRow["Name"]) == DayOfWeek && VC.ToString(dtRow["Plant_Id"]) == "2")
                     {
                         totalAssociatesForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "2")
                     {
                         PPoHValueForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "SoilFactor")
                     {
                         soilFactorForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "2")
                     {
                         PercentageWeightDistributionForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == DayOfWeek+"StartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                     {
                         ProductionStartTimePlant2 = VC.ToString(dtRow["Value"]);
                     }
                     if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                     {
                         ProductionEndTimePlant2 = VC.ToString(dtRow["Value"]);
                     }

                     if (VC.ToString(dtRow["Name"]) == DayOfWeek && VC.ToString(dtRow["Plant_Id"]) == "3")
                     {
                         totalAssociatesForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "3")
                     {
                         PPoHValueForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "SoilFactor" )
                     {
                         soilFactorForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "3")
                     {
                         PercentageWeightDistributionForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                     }
                     if (VC.ToString(dtRow["Name"]) == DayOfWeek + "StartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                     {
                         ProductionStartTimePlant3 = VC.ToString(dtRow["Value"]);
                     }
                     if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                     {
                         ProductionEndTimePlant3 = VC.ToString(dtRow["Value"]);
                     }
                 }

                 double lessSoilFactorValueForPlant2 = Math.Round(YesterdaysTotalWeightForPlant2 - (YesterdaysTotalWeightForPlant2 * (soilFactorForPlant2 / 100)), 0);

                 double weightsame = lessSoilFactorValueForPlant2;

                 lessSoilFactorValueForPlant2 = lessSoilFactorValueForPlant2 * (PercentageWeightDistributionForPlant2 / 100);

                 double lessSoilFactorValueForPlant3 = Math.Round(YesterdaysTotalWeightForPlant3 - (YesterdaysTotalWeightForPlant3 * (soilFactorForPlant3 / 100)), 0);

                 lessSoilFactorValueForPlant3 = weightsame * (PercentageWeightDistributionForPlant3 / 100);

                double totalHoursForPlant2 = Math.Round(lessSoilFactorValueForPlant2 / PPoHValueForPlant2, 1);

                double totalHoursForPlant3 = Math.Round(lessSoilFactorValueForPlant3 / PPoHValueForPlant3, 1);

                

                double requiredHoursForPlant2 = totalHoursForPlant2 / totalAssociatesForPlant2;

                double requiredHoursForPlant3 = totalHoursForPlant3 / totalAssociatesForPlant3;


                //Calculation of Production End Target
                //1) Start w/ Production Start Time

                string[] cTimePlant2 = ProductionStartTimePlant2.Split(':');
                TimeSpan tSpanPlant2 = new TimeSpan(Convert.ToInt32(cTimePlant2[0].ToString()), Convert.ToInt32(cTimePlant2[1].ToString()), 0);

                string[] cTimePlant3 = ProductionStartTimePlant3.Split(':');
                TimeSpan tSpanPlant3 = new TimeSpan(Convert.ToInt32(cTimePlant3[0].ToString()), Convert.ToInt32(cTimePlant3[1].ToString()), 0);


                //TimeSpan timeSpan = ParseTimeString(ProductionStartTimePlant2);

                //var productionEndTragetPlant2 = ProductionStartTimePlant2;

                //2) Add Projected Hours/Associate

                TimeSpan hoursToAddTimeSpanPlant2 = TimeSpan.FromHours(Convert.ToInt32(Math.Round(requiredHoursForPlant2, 0)));
                TimeSpan updatedTimeSpanPlant2 = tSpanPlant2.Add(hoursToAddTimeSpanPlant2);

                TimeSpan hoursToAddTimeSpanPlant3 = TimeSpan.FromHours(Convert.ToInt32(Math.Round(requiredHoursForPlant3, 0)));
                TimeSpan updatedTimeSpanPlant3 = tSpanPlant2.Add(hoursToAddTimeSpanPlant3);


                //productionEndTragetPlant2 = productionEndTragetPlant2 + Convert.ToDouble(requiredHoursForPlant2);

                //3) Add 1 hour (15 minute break, 1/2 hour lunch break, 15 minute break)

                hoursToAddTimeSpanPlant2 = TimeSpan.FromHours(1);
                updatedTimeSpanPlant2 = updatedTimeSpanPlant2.Add(hoursToAddTimeSpanPlant2);

                hoursToAddTimeSpanPlant3 = TimeSpan.FromHours(1);
                updatedTimeSpanPlant3 = updatedTimeSpanPlant3.Add(hoursToAddTimeSpanPlant3);


                //productionEndTragetPlant2 = productionEndTragetPlant2 + 1;

                //4) Round to nearest 15 minute time

                // Input time as a TimeSpan
                //TimeSpan inputTime = new TimeSpan(12, 37, 0); // Example time: 12:37:00

                // Round to the nearest 15 minutes
                TimeSpan roundedTimePlant2 = RoundTimeToNearest15Minutes(updatedTimeSpanPlant2);

                TimeSpan roundedTimePlant3 = RoundTimeToNearest15Minutes(updatedTimeSpanPlant3);

                ProductionEndTimePlant2 = roundedTimePlant2.ToString();
                ProductionEndTimePlant3 = roundedTimePlant3.ToString();


                #region new table data

                DataRow dataRowNew = dtFinalDataNewTable.NewRow();
                dataRowNew["LinenItemCategoryID"] = 32;
                dataRowNew["LinenItemCategory"] = Convert.ToDouble(YesterdaysTotalWeightForPlant2);
                if (Convert.ToDouble(YesterdaysTotalWeightForPlant3) < 1)
                {
                    dataRowNew["LinenItemCategoryForPlant3"] = "n/a";
                }
                else
                {
                    dataRowNew["LinenItemCategoryForPlant3"] = Convert.ToDouble(YesterdaysTotalWeightForPlant3);
                }
                dataRowNew["ACPW"] = Convert.ToDouble(soilFactorForPlant2);
                dataRowNew["ACPWForPlant3"] = "n/a";                
                dataRowNew["Weight"] = Convert.ToDouble(lessSoilFactorValueForPlant2);
                dataRowNew["WeightForPlant3"] = Convert.ToDouble(lessSoilFactorValueForPlant3);
                dataRowNew["PercentByWt"] = Convert.ToDouble(PPoHValueForPlant2);
                dataRowNew["PercentByWtForPlant3"] = Convert.ToDouble(PPoHValueForPlant3);
                dataRowNew["Quantity"] = Convert.ToDouble(totalHoursForPlant2);
                dataRowNew["QuantityForPlant3"] = Convert.ToDouble(totalHoursForPlant3);
                dataRowNew["PercentageByQty"] = Convert.ToDouble(totalAssociatesForPlant2);
                dataRowNew["PercentageByQtyForPlant3"] = Convert.ToDouble(totalAssociatesForPlant3);
                dataRowNew["WeightDistribution"] = Convert.ToDouble(requiredHoursForPlant2);
                dataRowNew["WeightDistributionForPlant3"] = Convert.ToDouble(requiredHoursForPlant3);
                dataRowNew["ActualValue"] = Convert.ToDouble(0);
                dataRowNew["ActualPercentage"] = Convert.ToDouble(0);
                dataRowNew["TargetValue"] = Convert.ToDouble(0);
                dataRowNew["TotalNetWt"] = 0;
                dataRowNew["YesterdaysTotalWeight"] = 0;
                dataRowNew["DailyAverage"] = 0;
                dataRowNew["soilFactor"] = 0;
                dataRowNew["TodaysCS"] = 0;
                dataRowNew["SoilFactorValue"] = Convert.ToDouble(0);
                dataRowNew["PercentWeightDistributionPlant2"] = Convert.ToDouble(PercentageWeightDistributionForPlant2);
                dataRowNew["PercentWeightDistributionPlant3"] = Convert.ToDouble(PercentageWeightDistributionForPlant3);
                dataRowNew["ProductionStartTimePlant2"] = ProductionStartTimePlant2;
                dataRowNew["ProductionStartTimePlant3"] = ProductionStartTimePlant3;
                dataRowNew["TargetWeightForPlant2"] = Convert.ToDouble(weightsame);
                dataRowNew["TargetWeightForPlant3"] = "n/a";
                dataRowNew["ProductionEndTimePlant2"] = ProductionEndTimePlant2;
                dataRowNew["ProductionEndTimePlant3"] = ProductionEndTimePlant3;


                //dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant2");
                //dtFinalDataNewTable.Columns.Add("ProductionStartTimePlant3");
                //dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant2");
                //dtFinalDataNewTable.Columns.Add("ProductionEndTimePlant3");
                dtFinalDataNewTable.Rows.Add(dataRowNew);

                DataTable dtClientSummary = BL.Manifest.GetManifestViewForClientWiseSummaryWithoutEntity();

                #endregion

                #endregion

                    DataSet dsProductionStatistics = new System.Data.DataSet();
                    dsProductionStatistics.Tables.Add(dtFinalDataNewTable);
                    dsProductionStatistics.Tables.Add(dtClientSummary);

                    // Call report viewer form
                    this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                        , dsProductionStatistics, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private DataTable AddColumnsToReportDetailDataTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("LinenItemCategoryID");
            dt.Columns.Add("LinenItemCategory", typeof(System.Double));
            dt.Columns.Add("ACPW", typeof(System.Double));
            dt.Columns.Add("ACPWForPlant3");
            dt.Columns.Add("Weight", typeof(System.Double));
            dt.Columns.Add("WeightForPlant3", typeof(System.Double));
            dt.Columns.Add("PercentByWt", typeof(System.Double));
            dt.Columns.Add("PercentByWtForPlant3", typeof(System.Double));
            dt.Columns.Add("Quantity", typeof(System.Double));
            dt.Columns.Add("QuantityForPlant3", typeof(System.Double));
            dt.Columns.Add("PercentageByQty", typeof(System.Double));
            dt.Columns.Add("WeightDistribution", typeof(System.Double));
            dt.Columns.Add("PercentageByQtyForPlant3", typeof(System.Double));
            dt.Columns.Add("WeightDistributionForPlant3", typeof(System.Double));
            dt.Columns.Add("ActualValue", typeof(System.Double));
            dt.Columns.Add("ActualPercentage", typeof(System.Double));
            dt.Columns.Add("TargetValue", typeof(System.Double));
            dt.Columns.Add("TotalNetWt", typeof(System.Double));
            dt.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
            dt.Columns.Add("DailyAverage", typeof(System.Double));
            dt.Columns.Add("soilFactor", typeof(System.Double));
            dt.Columns.Add("TodaysCS");
            dt.Columns.Add("SoilFactorValue", typeof(System.Double));
            dt.Columns.Add("PercentWeightDistributionPlant2", typeof(System.Double));
            dt.Columns.Add("PercentWeightDistributionPlant3", typeof(System.Double));
            dt.Columns.Add("LinenItemCategoryForPlant3");
            dt.Columns.Add("TargetWeightForPlant2", typeof(System.Double));
            dt.Columns.Add("ProductionStartTimePlant2");
            dt.Columns.Add("ProductionStartTimePlant3");
            dt.Columns.Add("ProductionEndTimePlant2");
            dt.Columns.Add("ProductionEndTimePlant3");
            dt.Columns.Add("TargetWeightForPlant3");
            dt.Columns.Add("PoundsCompletedPlant2");
            dt.Columns.Add("PoundsCompletedPlant3");

            return dt;

        }

        private double CalculateTotalWeight(DataTable dt)
        {
            double TotalWeight = 0;
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dtRow in dt.Rows)
                {
                    TotalWeight = TotalWeight + Convert.ToDouble(dtRow["NetWeight"]);
                }
            }
            return TotalWeight;
        }

        private double CalculateSoilFactorForPlant(double totalWeight, int plantId)
        {

           

            double soilFactor = 0.0;

            if (plantId == 2)
            {
                soilFactor = totalWeight * 0.1;
            }
            else if (plantId == 3)
            {

                soilFactor = totalWeight * 0.2;
            }

            return soilFactor;
        }

        private void SetPPOHReportDataForCalculation()
        {
            TimeSpan newTime = new TimeSpan(05, 0, 0);
            DateTime previousDate = this.selectedDate.Date + newTime;

            string DayOfWeek = previousDate.DayOfWeek.ToString();

            DataTable dt = BL.Common.GetDataForPPOHReport();
            foreach (DataRow dtRow in dt.Rows)
            {
                if (VC.ToString(dtRow["Plant_Id"]) == "2")
                {
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek)
                    {
                        totalAssociatesForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH")
                    {
                        PPoHValueForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio")
                    {
                        PercentageWeightDistributionForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "StartTime")
                    {
                        ProductionStartTimePlant2 = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime")
                    {
                        ProductionEndTimePlant2 = VC.ToString(dtRow["Value"]);
                    }

                }
                if (VC.ToString(dtRow["Plant_Id"]) == "3")
                {
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek)
                    {
                        totalAssociatesForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH")
                    {
                        PPoHValueForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio")
                    {
                        PercentageWeightDistributionForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "StartTime")
                    {
                        ProductionStartTimePlant3 = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == DayOfWeek + "EndTime")
                    {
                        ProductionEndTimePlant3 = VC.ToString(dtRow["Value"]);
                    }
                }

                if (VC.ToString(dtRow["Name"]) == "SoilFactor")
                {
                    soilFactorForPlant2 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                    soilFactorForPlant3 = Convert.ToDouble(VC.ToString(dtRow["Value"]));
                }

            }
        }

        private double CalculateLessSoilFactorValue(double totalWeight, double soilFactor, double percentageWeightDistribution)
        {
            return Math.Round(totalWeight - (totalWeight * (soilFactor / 100)) * (percentageWeightDistribution / 100), 0);
        }

        private double CalculateTotalHours(double lessSoilFactorValue, double PPoHValue)
        {
            return Math.Round(lessSoilFactorValue / PPoHValue, 1);
        }

        private double CalculateRequiredHours(double totalHours, double totalAssociates)
        {
            return totalHours / totalAssociates;
        }

        private void GenerateDataForReport(ReportNameEnum reportName)
        {
            // Define DataTables
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            DataTable dtFinalDataNewTable = new DataTable();
            DataTable dtFinalData = new DataTable();
            DataTable dtProductionStatisticsForSelectedDayPlant2 = new DataTable();
            DataTable dtProductionStatisticsForSelectedDayPlant3 = new DataTable();
            DataTable dtProductionStatisticsOfYesterDayForPlant2 = new DataTable();
            DataTable dtProductionStatisticsOfYesterDayForPlant3 = new DataTable();

            // ... (Define columns for DataTables)

            dtFinalDataNewTable = AddColumnsToReportDetailDataTable();

            //Get the PPOH settings for calculation
            SetPPOHReportDataForCalculation();


            // Get date and time
            DateTime selectedDateTime = this.selectedDate.Date.Add(new TimeSpan(05, 0, 0));

            // Calculate the date range
            DateTime previousDate = selectedDateTime.AddDays(-1);
            string datetime1 = previousDate.ToString("MM/dd/yyyy  HH:mm:ss");
            string datetime2 = selectedDateTime.ToString("MM/dd/yyyy  HH:mm:ss");


            // Fetch data for Plant 2 and Plant 3
            dtProductionStatisticsOfYesterDayForPlant2 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2, 2);
            dtProductionStatisticsOfYesterDayForPlant3 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceivingWithPlantId(datetime1, datetime2, 3);

            // Calculate YesterdaysTotalWeight for both plants
            YesterdaysTotalWeightForPlant2 = CalculateTotalWeight(dtProductionStatisticsOfYesterDayForPlant2);
            YesterdaysTotalWeightForPlant3 = CalculateTotalWeight(dtProductionStatisticsOfYesterDayForPlant3);

            // Calculate other values for both plants
            soilFactorForPlant2 = CalculateSoilFactorForPlant(YesterdaysTotalWeightForPlant2, 2);
            soilFactorForPlant3 = CalculateSoilFactorForPlant(YesterdaysTotalWeightForPlant3, 3);

            // Calculate Soil factor for both plants
            double lessSoilFactorValueForPlant2 = CalculateLessSoilFactorValue(YesterdaysTotalWeightForPlant2, soilFactorForPlant2, PercentageWeightDistributionForPlant2);
            double lessSoilFactorValueForPlant3 = CalculateLessSoilFactorValue(YesterdaysTotalWeightForPlant3, soilFactorForPlant3, PercentageWeightDistributionForPlant3);

            // Calculate total hours for both plants
            double totalHoursForPlant2 = CalculateTotalHours(lessSoilFactorValueForPlant2, PPoHValueForPlant2);
            double totalHoursForPlant3 = CalculateTotalHours(lessSoilFactorValueForPlant3, PPoHValueForPlant3);

            // Calculate Required hours for both plants
            double requiredHoursForPlant2 = CalculateRequiredHours(totalHoursForPlant2, totalAssociatesForPlant2);
            double requiredHoursForPlant3 = CalculateRequiredHours(totalHoursForPlant3, totalAssociatesForPlant3);

            // Calculate Production End Time for both plants
            //string ProductionEndTimePlant2 = CalculateProductionEndTime(2, requiredHoursForPlant2);
            //string ProductionEndTimePlant3 = CalculateProductionEndTime(3, requiredHoursForPlant3);

            //// Fetch data for selected day for both plants
            //dtProductionStatisticsForSelectedDayPlant2 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActualWithPlantId(selectedDateTime, this.selectedDate, 0, 0, 0, 0, 1, 2);
            //dtProductionStatisticsForSelectedDayPlant3 = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnPByLICForActualWithPlantId(selectedDateTime, this.selectedDate, 0, 0, 0, 0, 1, 3);

            //// Calculate poundCompleted for both plants
            //double poundCompletedPlant2 = CalculatePoundCompleted(dtProductionStatisticsForSelectedDayPlant2);
            //double poundCompletedPlant3 = CalculatePoundCompleted(dtProductionStatisticsForSelectedDayPlant3);



        }


        public static TimeSpan ParseTimeString(string timeString)
        {
            // Define the format for the input time string
            string format = "HH:mm";

            // Parse the string into a TimeSpan
            TimeSpan timeSpan = TimeSpan.ParseExact(timeString, format, CultureInfo.InvariantCulture);

           

            return timeSpan;
        }


        public static TimeSpan RoundTimeToNearest15Minutes(TimeSpan time)
        {
            int totalMinutes = (int)Math.Round((double)time.TotalMinutes / 15) * 15;
            return new TimeSpan(0, totalMinutes, 0);
        }

        private void OpenReportViewer2(Enums.ReportNameEnum objRptName
       , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.LaborProjectionReport2;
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

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.PPOHReport;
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


        private void SetPPOHReportData()
        {
            try
            {

                DataTable dt = BL.Common.GetDataForPPOHReport();
                foreach (DataRow dtRow in dt.Rows)
                {

                    


                }



            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }



        private void PPOHReportForm_Load(object sender, EventArgs e)
        {

            //Added by Umesh on 07/08/2023 to set from date as previous if its early than 5 AM
            if (DateTime.Now.Hour > 17)
            {
                this.dtpSelectDate.Value = DateTime.Now.AddDays(+1);
                //this.dtpSelectDate.Value = DateTime.Now;
            }
        }

        private void grpButtons_Enter(object sender, EventArgs e)
        {

        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            this.selectedDate = this.dtpSelectDate.Value;
            this.GenerateReportNewTestingForQtyForNewTable2();
        }


    }
}
