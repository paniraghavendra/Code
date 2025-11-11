using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class ProductionStatisticsDailyReport : Form
    {

        #region Variables

        private DateTime selectedDate;
        //private DateTime toDate;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string caption;
        private ReportNameEnum reportName;
        private decimal totalAvgCleanPcWt = 0;

        #endregion Variables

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
        
        #region Constructors

        public ProductionStatisticsDailyReport()
        {
            InitializeComponent();
        }

        public ProductionStatisticsDailyReport(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.Text = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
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
                objReportViewerForm.ReportName = ReportNameEnum.ProductionStatisticsReport;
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

        /// <summary>
        /// Function will add seq no to datatable and calculate percentile
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private DataTable AddSeqNoAndCalculatePercentile(
            DataTable dtManifestedReportData, double totalWeight)
        {
            // Add sequence number
            int index = 1;
            foreach (DataRow row in dtManifestedReportData.Rows)
            {
                row["SeqNo"] = index;
                index++;
            }

            double totalRows = dtManifestedReportData.Rows.Count;

            DataTable dtManifestedReport = dtManifestedReportData.Copy();

            // Calculate percentile
            for (int seqNo = 0; seqNo <= dtManifestedReport.Rows.Count - 1; seqNo++)
            {
                DataRow dtRow = dtManifestedReport.Rows[seqNo];

                DataRow dtPreviouseRow = dtManifestedReport.Rows[seqNo];

                if (seqNo > 0)
                {
                    dtPreviouseRow = dtManifestedReport.Rows[seqNo - 1];
                }

                if (seqNo == 0)
                {
                    dtRow["PercentileByWeight"] = ((seqNo + 1) / totalRows) * 100;
                    dtRow["TotalPercentage"] =
                        (Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight;
                }
                else
                {
                    dtRow["PercentileByWeight"] =
                        (seqNo + 1) * Convert.ToDouble(dtManifestedReport.Rows[0]["PercentileByWeight"]);
                    dtRow["TotalPercentage"] = Convert.ToDouble(dtPreviouseRow["TotalPercentage"]) +
                        ((Convert.ToDouble(dtRow["OutgoingCleanNetWeight"]) * 100) / totalWeight);
                }
            }

            return dtManifestedReport;
        }

        /// <summary>
        /// Function gets data from database and performs calculations on it before sending it to report.
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GenerateReportData()
        {

            //Umesh

            double totalNetWt = 0;
            double totalQty = 0;
            double totalQty_FlatSheets = 0;
            double totalQty_FittedSheets = 0;
            double totalQty_pillowSlips = 0;
            double totalQty_DuvetCovers = 0;
            double totalQty_towels = 0;
            double totalQty_washClothes = 0;
            double totalNetWt_FlatSheets = 0;
            double totalNetWt_FittedSheets = 0;
            double totalNetWt_pillowSlips = 0;
            double totalNetWt_DuvetCovers = 0;
            double totalNetWt_towels = 0;
            double totalNetWt_washClothes = 0;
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

            DataTable dtProductionStatistics = new DataTable();
            dtProductionStatistics = BL.OutgoingClean.vwProductionStatisticsReportSelect(
                this.selectedDate.Date);

            if (dtProductionStatistics.Rows.Count >0)
            {

           
            //FetchLinenByCategoryData(dtProductionStatistics);

            //DataTable dtProductionStatisticsNew = new DataTable();
            //dtProductionStatisticsNew = BL.OutgoingClean.vwProductionStatisticsReportSelect(
            //    this.selectedDate.Date);

            //if((dtProductionStatistics != null) && (dtProductionStatistics.Rows.Count >0)){

                //this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                //   , dtProductionStatistics, totalWeight, wtIgnored, perIgnored);

            foreach (DataRow dtRow in dtProductionStatistics.Rows)
            {
                string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

                if (LinenCat == "Flat Sheets" || LinenCat == "Fitted Sheets" || LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths")
                {
                    ///Added By Umesh on 10/08/2022
                    ///
              
                    DataRow dRow = dtManifestedbyLinenCategoryReportData.NewRow();

                    if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                    {
                        dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                        totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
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
                        totalQty_FlatSheets = totalQty_FlatSheets + Convert.ToDouble(dtRow["Quanity"]);
                        totalNetWt_FlatSheets = totalNetWt_FlatSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    }
                    if (LinenCat == "Fitted Sheets")
                    {
                        totalQty_FittedSheets = totalQty_FittedSheets + Convert.ToDouble(dtRow["Quanity"]);
                        totalNetWt_FittedSheets = totalNetWt_FittedSheets + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    }
                    if (LinenCat == "Pillow Slips")
                    {
                        totalQty_pillowSlips = totalQty_pillowSlips + Convert.ToDouble(dtRow["Quanity"]); 
                        totalNetWt_pillowSlips = totalNetWt_pillowSlips + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    }
                    if (LinenCat == "Duvet Covers")
                    {
                        totalQty_DuvetCovers = totalQty_DuvetCovers + Convert.ToDouble(dtRow["Quanity"]);
                        totalNetWt_DuvetCovers = totalNetWt_DuvetCovers + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                    }
                    if (LinenCat == "Towels w/o wc")
                    {
                        totalQty_towels = totalQty_towels + Convert.ToDouble(dtRow["Quanity"]);
                        totalNetWt_towels = totalNetWt_towels + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                    }
                    if (LinenCat == "Wash cloths")
                    {
                        totalQty_washClothes = totalQty_washClothes + Convert.ToDouble(dtRow["Quanity"]);
                        totalNetWt_washClothes = totalNetWt_washClothes + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    }
                }
            }


            totalQty = totalQty_FlatSheets + totalQty_FittedSheets + totalQty_pillowSlips + totalQty_DuvetCovers + totalQty_towels + totalQty_washClothes;
            totalNetWt = totalNetWt_FlatSheets + totalNetWt_FittedSheets + totalNetWt_pillowSlips + totalNetWt_DuvetCovers + totalNetWt_towels + totalNetWt_washClothes;

            double PercentageByWt = Math.Round ((totalNetWt_FlatSheets / totalNetWt) * 100 ,1);
            double PercentageByQty = Math.Round((totalQty_FlatSheets / totalQty) * 100,1);
            DataRow dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 4;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_FlatSheets);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_FlatSheets);
            dataRow["LinenItemCategory"] = "Flat Sheets";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow);


            PercentageByWt = Math.Round ((totalNetWt_FittedSheets / totalNetWt) * 100,1);
            PercentageByQty = Math.Round ((totalQty_FittedSheets / totalQty) * 100,1);
            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 22;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_FittedSheets);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_FittedSheets);
            dataRow["LinenItemCategory"] = "Fitted Sheets";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow);


            PercentageByWt = Math.Round ((totalNetWt_pillowSlips / totalNetWt) * 100,1);
            PercentageByQty = Math.Round ((totalQty_pillowSlips / totalQty) * 100,1);
            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 44;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_pillowSlips);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_pillowSlips);
            dataRow["LinenItemCategory"] = "Pillow Slips";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow);


            PercentageByWt = Math.Round ((totalNetWt_DuvetCovers / totalNetWt) * 100,1);
            PercentageByQty = Math.Round ((totalQty_DuvetCovers / totalQty) * 100,1);
            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 32;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_DuvetCovers);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_DuvetCovers);
            dataRow["LinenItemCategory"] = "Duvet Covers";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow);


            PercentageByWt = Math.Round ((totalNetWt_towels / totalNetWt) * 100,1);
            PercentageByQty = Math.Round ((totalQty_towels / totalQty) * 100,1);
            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 5;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_towels);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_towels);
            dataRow["LinenItemCategory"] = "Towels w/o wc";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow);


            PercentageByWt = Math.Round ((totalNetWt_washClothes / totalNetWt) * 100,1);
            PercentageByQty = Math.Round ((totalQty_washClothes / totalQty) * 100,1);
            dataRow = dtFinalData.NewRow();
            dataRow["LinenItemCategoryID"] = 53;
            dataRow["TotalNetWt"] = Convert.ToDouble(totalNetWt_washClothes);
            dataRow["Quantity"] = Convert.ToDouble(totalQty_washClothes);
            dataRow["LinenItemCategory"] = "Wash cloths";
            dataRow["PercentageByQty"] = PercentageByQty;
            dataRow["PercentageByWt"] = PercentageByWt;
            dtFinalData.Rows.Add(dataRow); 



            //foreach (DataRow dtRow in dtProductionStatistics.Rows)
            //{
            //    string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

            //    if (LinenCat == "Flat Sheets") 
            //    {
            //        double PercentageByWt = 0;
            //        double PercentageByQty = 0;

            //        PercentageByWt = 
            //    }
            //    if(LinenCat == "Fitted Sheets"){

            //    }
            //    if(LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths"))
            //}

            //foreach (DataRow dtRow in dtProductionStatistics.Rows)
            //{
            //    string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

            //    if (LinenCat == "Flat Sheets" || LinenCat == "Fitted Sheets" || LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths")
            //    {
            //    //if (LinenCat == "Duvet Covers" )
            //    //{
            //        Decimal PercentageByWt = 0;
            //        Decimal PercentageByQty = 0;
            //        double totalQtyVal = 0;

            //        PercentageByWt = (Convert.ToDecimal(dtRow["TotalNetWt"]) / totalNetWt) * 100;
            //        PercentageByQty = (Convert.ToDecimal(dtRow["Quantity"]) / totalQty) * 100;
            //        DataRow dRow = dtFinalData.NewRow();
            //        dRow["LinenItemCategoryID"] = dtRow["LinenItemCategoryID"];
            //        dRow["TotalNetWt"] = Convert.ToDouble(dtRow["TotalNetWt"]);
            //        dRow["Quantity"] = Convert.ToDouble(dtRow["Quantity"]); 
            //        dRow["LinenItemCategory"] = dtRow["LinenItemCategory"];
            //        dRow["PercentageByQty"] = Convert.ToDouble(Decimal.Round(PercentageByQty,1));
            //        dRow["PercentageByWt"] = Convert.ToDouble(Decimal.Round(PercentageByWt,1));


            //        int existingQty = 0;

            //        if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
            //        {
            //            existingQty = Convert.ToInt32(dRow["Quantity"]);
            //        }

            //        int qty = 0;

            //        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quantity"])))
            //        {
            //            qty = Convert.ToInt32(dtRow["Quantity"]);
            //        }

            //        dRow["Quantity"] = existingQty + qty;

            //        totalQtyVal = totalQtyVal + Convert.ToDouble(dtRow["Quantity"]);

            //        dRow["TotalQuantity"] = totalQtyVal;
            //        dtFinalData.Rows.Add(dRow);                  

            //    }
            //}

                // Generate dataset to send to report
                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtFinalData);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                    , dsProductionStatistics, 0, 0, 0);

            }
            else
            {
                this.DisplayMessage();
            }
        }
        /// <summary>
        /// Function gets data from database for manifested records.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        //private DataTable GetManifestedData_new()
        //{
        //    // Get manifests within daterange 
        //    List<Entities.vwManifestedForPercentileReport_new> objManifested =
        //        new List<Entities.vwManifestedForPercentileReport_new>();

        //    objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect_new(
        //        this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, this.linenItemID, this.linenItemStatus);

        //    DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

        //    return dtManifested;
        //}

        private void FetchLinenByCategoryData(DataTable dtManifestedDetails)
        {
            DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
            DataSet dsManifested = new DataSet();

            try
            {
                //if (cboLinenItemCategory.SelectedIndex > 0)
                //{
                double totalNetWt = 0;
                double totalQty = 0;
                //double totalQty_FlatSheets = 0;
                //double totalQty_FittedSheets = 0;
                //double totalQty_pillowSlips = 0;
                //double totalQty_DuvetCovers = 0;
                //double totalQty_towels = 0;
                //double totalQty_washClothes = 0;

                this.totalAvgCleanPcWt = 0;
                //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                //is selected in the linen items filter.
                //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                this.GenerateDatatableToSendItToReport(dtManifestedbyLinenCategoryReportData);

                foreach (DataRow dtRow in dtManifestedDetails.Rows)
                {

                    string LinenCat = Convert.ToString(dtRow["LinenItemCategory"]);

                    if (LinenCat == "Flat Sheets" || LinenCat == "Fitted Sheets" || LinenCat == "Pillow Slips" || LinenCat == "Duvet Covers" || LinenCat == "Towels w/o wc" || LinenCat == "Wash cloths")
                    {


                    // Check if selected item exists in outgoingclean linen items table
                    // If exists add that item to datatable
                    string amPm = Convert.ToString(dtRow["AmPm"]);
                    string dateTime = Convert.ToString(dtRow["DateTime"]);
                    string newDateTime = string.Empty;

                    if (amPm == "PM")
                    {
                        int hrs = Convert.ToDateTime(dateTime).Hour;
                        int mins = Convert.ToDateTime(dateTime).Minute;

                        string minutes = "00";

                        string newMins = string.Empty;

                        if (mins == 0)
                        {
                            newMins = minutes;
                        }
                        else
                        {
                            newMins = Convert.ToString(mins);
                        }

                        if (hrs < 12)
                        {
                            newDateTime = Convert.ToString(
                                Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd") + " " +
                                (hrs + 12) + ":" + newMins);
                        }
                        else
                        {
                            newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
                        }
                    }
                    else
                    {
                        newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
                    }

                    DataRow dRow = dtManifestedbyLinenCategoryReportData.NewRow();

                    dRow["CustomerID"] = dtRow["CustomerID"];
                    dRow["CustomerName"] = dtRow["DeliverToName"];
                    dRow["DivisionID"] = dtRow["CustomerDivisionID"];
                    dRow["CustomerDivision"] = dtRow["Division"];
                    dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                    dRow["LinenCategoryID"] = dtRow["LinenItemCategoryID"];
                    dRow["LinenCategory"] = dtRow["LinenItemCategory"];
                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["Linen"] = dtRow["Name"];
                    dRow["DeliveryDateTime"] = newDateTime;
                    dRow["CartID"] = dtRow["CartID"];

                    if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                    {
                        dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                        totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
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

                    totalQty = totalQty + Convert.ToDouble(dtRow["Quanity"]);

                    decimal avgClPcWt = 0;

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AvgCleanPcWeight"])))
                    {
                        avgClPcWt = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
                        this.totalAvgCleanPcWt = this.totalAvgCleanPcWt + avgClPcWt;
                    }

                    //Modified by Ravi K on 19th Nov 2013 to Display zero for Calculated Net wt. and 
                    //PercentDifference when the Billing method is by Weight.
                    if (Convert.ToInt32(dtRow["BillingMethod"]) != 0)
                    {

                        dRow["CalculatedNetWt"] = Math.Round((qty * avgClPcWt), 1);
                        decimal netWt = Convert.ToDecimal(dtRow["NetWeight"]);

                        decimal percentage = 0;

                        if (netWt != 0)
                        {
                            //reversed the calculation formula as per the concern raised on the c
                            //concern of the percent difference in Line Item Report by ravi K on 
                            //8th Jan 2014.
                            percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
                        }

                        dRow["PercentDifference"] = Math.Round(percentage, 1);
                    }
                    else
                    {
                        dRow["CalculatedNetWt"] = 0;
                        dRow["PercentDifference"] = 0;

                    }
                    dtManifestedbyLinenCategoryReportData.Rows.Add(dRow);



                    }

                }






              
                // Generate dataset to send to report
                DataView dvSort = dtManifestedbyLinenCategoryReportData.DefaultView;
                dvSort.Sort = "DeliveryDateTime DESC";
                dtManifestedbyLinenCategoryReportData = dvSort.ToTable();

                //Added by Yogesh G. for threshhold weight 
                //start
                string thresholdweight = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.Threshholdweight), false);

                if (!string.IsNullOrEmpty(thresholdweight) && (thresholdweight != "0"))
                {
                    
                }
                else
                    //end
                    dsManifested.Tables.Add(dtManifestedbyLinenCategoryReportData);

                if (dtManifestedbyLinenCategoryReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include ProductionbyLinenCategory.
                    //this.OpenReportViewer(this.reportName, dsManifested, totalNetWt, totalQty);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No records to display");
                }
                //}
                //else
                //{
                //    Classes.Common.ConfirmMessageOK("Please Select Linen Category");
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                dtManifestedbyLinenCategoryReportData.Dispose();
                dsManifested.Dispose();
            }
        }


        #endregion Functions

        private DataTable GenerateDatatableToSendItToReport(DataTable dtManifestedReportData)
        {
            dtManifestedReportData.Columns.Add("ID");
            dtManifestedReportData.Columns.Add("CustomerID");
            dtManifestedReportData.Columns.Add("CustomerName");
            dtManifestedReportData.Columns.Add("DivisionID");
            dtManifestedReportData.Columns.Add("CustomerDivision");
            dtManifestedReportData.Columns.Add("ManifestNumber");
            dtManifestedReportData.Columns.Add("LinenCategoryID");
            dtManifestedReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedReportData.Columns.Add("Linen");
            dtManifestedReportData.Columns.Add("DeliveryDateTime");
            dtManifestedReportData.Columns.Add("CartID");
            dtManifestedReportData.Columns.Add("LinenItemID");
            dtManifestedReportData.Columns.Add("Name");
            dtManifestedReportData.Columns.Add("NetWeight", typeof(System.String));
            dtManifestedReportData.Columns.Add("Quantity");
            dtManifestedReportData.Columns.Add("CalculatedNetWt");
            dtManifestedReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtManifestedReportData.Columns.Add("AvgCleanPCWeight");
            return dtManifestedReportData;
        }

        //public ProductionStatisticsDailyReport()
        //{
        //    InitializeComponent();
        //}

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.selectedDate = this.dtpSelectDate.Value;

 
                this.GenerateReportData();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        private void ProductionStatisticsDailyReport_Load(object sender, EventArgs e)
        {
            this.dtpSelectDate.Value = DateTime.Now.AddDays(-1);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                
                Classes.Common.DisplayError(ex);
            }
        }
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
        }
    }
}
