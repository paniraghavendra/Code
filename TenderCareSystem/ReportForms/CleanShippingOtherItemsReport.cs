using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.BO;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.ReportForms
{
    public partial class CleanShippingOtherItemsReport : Form
    {
        #region Variables

        private DateTime fromDate;
        private DateTime toDate;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private int linenItemCategoryID = 0;
        private int linenItemID = 0;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        byte linenItemStatus = 0;
        private ReportNameEnum reportName;
        private decimal totalAvgCleanPcWt = 0;
        //private DateTime prevToDate;
        LinenItemBO boLinenItem = new LinenItemBO();
        private int linenTypeId = 0;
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
        public CleanShippingOtherItemsReport()
        {
            InitializeComponent();
        }

        public CleanShippingOtherItemsReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void CleanShippingOtherItemsReport_Load(object sender, EventArgs e)
        {
            formLoad();
        }

        private void formLoad()
        {
            // Set default dates
            string fromDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate), false);

            if (!string.IsNullOrEmpty(fromDate))
            {
                this.dtpFromDate.Value = Convert.ToDateTime(fromDate);
               
            }

            string toDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate), false);

            if (!string.IsNullOrEmpty(toDate))
            {
                this.dtpToDate.Value = Convert.ToDateTime(toDate);
            }

            BL.Customer.FillCustomerCombobox(
                        this.cboCustomer, true, Enums.SelectAllEnum.All);
            BL.CustomerDivision.FillDivisionCombobox(
            this.cboDivision, true, Enums.SelectAllEnum.All);

            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                       , true, Enums.SelectAllEnum.All
                       , Convert.ToInt32(this.cboDivision.SelectedValue));


            DataTable dtLinenType = BL.LinenType.GetLinenTypesForCartPacker();



            if ((dtLinenType != null) && (dtLinenType.Rows.Count > 0))
            {
                //Added Yogesh Gugale 18-June-2019 show the special linen types list (Hypoallergenic, Inventory, New Linen,
                //& Soil Counts) in alphabetical order
                //Added Yogesh Gugale 29-June-2019 apply the row filter to eliminate "Circulating" linen type
                dtLinenType.DefaultView.RowFilter = "Type <> '" + LinenTypeEnum.Circulating.ToString() + "'";
                dtLinenType.DefaultView.Sort = "Type asc";
                dtLinenType = dtLinenType.DefaultView.ToTable();

                this.cboLinenType.DataSource = dtLinenType;
                this.cboLinenType.DisplayMember = "Type";
                this.cboLinenType.ValueMember = "ID";
                this.cboLinenType.SelectedValue = Convert.ToInt32(LinenTypeEnum.NewLinen);
            }
        }

        private DataTable GetNewLinenReportData()
        {
            // Get manifests within daterange
            List<Entities.vwNewLinenReport> objNewlinen =
                new List<Entities.vwNewLinenReport>();

            objNewlinen = BL.SingleReports.vwNewLinenReportSelect(
                this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, int.Parse(Convert.ToInt32(this.linenItemStatus).ToString() +
                Convert.ToInt32(cboLinenType.SelectedValue.ToString())));

            DataTable dtNewlinens = Classes.Common.ListToDataTable(objNewlinen);

            return dtNewlinens;
        }

        /// <summary>
        /// Function adds columns to datatable to send it to report.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By : Ravi K        Date : 20th Nov 2013
        /// Mod Reason  : Added 2 new columns Linen Item and Linen Item Name
        ///               to display the Linen Item in the ACCI Report.
        /// </summary>
        /// <param name="dtDiscardsReportData">Datatable to add columns</param>
        /// <returns>DataTable</returns>
        private DataTable GenerateDatatableToSendItToReportForDiscards(DataTable dtDiscardsReportData)
        {
            dtDiscardsReportData.Columns.Add("ID");
            dtDiscardsReportData.Columns.Add("CustomerID");
            dtDiscardsReportData.Columns.Add("CustomerName");
            dtDiscardsReportData.Columns.Add("DivisionID");
            dtDiscardsReportData.Columns.Add("CustomerDivision");
            dtDiscardsReportData.Columns.Add("ManifestNumber");
            dtDiscardsReportData.Columns.Add("LinenCategoryID");
            dtDiscardsReportData.Columns.Add("LinenCategory");
            // dtManifestedReportData.Columns.Add("LinenItemID");
            dtDiscardsReportData.Columns.Add("Linen");
            dtDiscardsReportData.Columns.Add("DeliveryDateTime");
            dtDiscardsReportData.Columns.Add("CartID");
            dtDiscardsReportData.Columns.Add("LinenItemID");
            dtDiscardsReportData.Columns.Add("Name");
            dtDiscardsReportData.Columns.Add("NetWeight", typeof(System.String));
            dtDiscardsReportData.Columns.Add("Quantity");
            dtDiscardsReportData.Columns.Add("CalculatedNetWt");
            dtDiscardsReportData.Columns.Add("PercentDifference");
            //Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
            dtDiscardsReportData.Columns.Add("AvgCleanPCWeight");
            dtDiscardsReportData.Columns.Add("PhysicalCountEntryMode");
            return dtDiscardsReportData;
        }


        //private void OpenReportViewer(Enums.ReportNameEnum objRptName
        //    , DataSet dsReportDataset, double totalNetWt, double totalQty)
        //{

        //    //Added try catch block for testing

        //    //try
        //    //{
        //    Forms.ReportViewerForm objReportViewerForm = new Forms.ReportViewerForm(0);
        //    objReportViewerForm.ReportName = objRptName;
        //    //written by Ravi K on 3rd Jan 2014 to differentiate the functionality for 
        //    //the various reports.

        //    //Added by Umesh Waghmare on 25/01/2023 
        //    objReportViewerForm.CustomerID = this.customerID;
        //    objReportViewerForm.DivisionID = this.customerDivisionID;
        //    switch (this.reportName)
        //    {
               
        //            DataTable dtReportData = new DataTable();
        //            dtReportData = dsReportDataset.Tables[0];
        //            dtReportData.Columns.Add("Color");
        //            dtReportData.Columns.Add("ColorHexValue");
        //            dtReportData.Columns.Add("LinenItemTypeId");
        //            string colorvisual = string.Empty;
        //            foreach (DataRow dtRow in dtReportData.Rows)
        //            {

        //                dtRow["LinenItemTypeId"] = cboLinenType.SelectedValue;


        //                string color = getColorFromCartId(Convert.ToInt32(dtRow["CartId"].ToString()));
        //                if (color == "")
        //                {
        //                    colorvisual = "Black";
        //                    dtRow["Color"] = "White";
        //                    dtRow["ColorHexValue"] = "#FFFFFF";
        //                }
        //                else
        //                {
        //                    dtRow["Color"] = color;
        //                    colorvisual = getColorVisualFromCartId(Convert.ToInt32(dtRow["CartId"].ToString()));
        //                    var colorValues = colorvisual.Split(',');
        //                    Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
        //                    string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
        //                    dtRow["ColorHexValue"] = "#" + hex;
        //                }
        //            }

        //            dsReportDataset.Tables.Remove("Table1");

        //            dsReportDataset.Tables.Add(dtReportData);
        //            objReportViewerForm.DsReportData = dsReportDataset;
        //            break;

        //        case ReportNameEnum.TrackedItemsScanActivity:
        //            objReportViewerForm.DsReportData = dsReportDataset;
        //            break;

        //        case ReportNameEnum.TrackedItemsBatchStatus:
        //            objReportViewerForm.DsReportData = dsReportDataset;
        //            totalQty = dsReportDataset.Tables[0].Rows.Count;
        //            break;
        //        case ReportNameEnum.TrackedItemsHistory:
        //            objReportViewerForm.DsReportData = dsReportDataset;
        //            break;

        //        default:
        //            break;
        //    }
        //    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
        //    objReportViewerForm.ReportParameters = this.GetReportParameters(totalNetWt, totalQty);
        //    //objReportViewerForm.TopMost = true;
        //    objReportViewerForm.Show();
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    MessageBox.Show(ex.ToString());
        //    //    //Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    //}


        //}

        ///// <summary>
        ///// Function sets report parameters
        ///// Created By  : Suvarna S.    Date : 11-Jan-2012
        ///// Modified By :               Date :
        ///// Mod Reason  :
        ///// </summary>
        ///// <returns>Report parameter list</returns>
        //private List<ReportParameter> GetReportParameters(double totalNetWt, double totalQty)
        //{
        //    // Set report parameters
        //    this.objReportParameterList =
        //        new List<Microsoft.Reporting.WinForms.ReportParameter>();
        //    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "Customer", Convert.ToString(this.cboCustomer.Text.Trim())));
        //    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "Division", Convert.ToString(this.cboDivision.Text.Trim())));
        //    decimal avgCleanPcWt = 0;
        //    //changed by Ravi K on 6th Jan 2014 by implementing switch case to differentiate 
        //    //between the reports by assiging the parameters to be zero when the report is Key Items
        //    //Evaluator Report.
        //    switch (this.reportName)
        //    {

        //        case ReportNameEnum.ProductionbyLinenCategory:
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //       "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

        //            if (this.reportName == ReportNameEnum.NewLinenReport)
        //            {
        //                if (this.cboLinenItemCategory.Text.Trim() == "")
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString("<All>")));
        //                else
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                        "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }

        //            if (this.reportName == ReportNameEnum.WearOutDiscardsReport || this.reportName == ReportNameEnum.AbusedDiscardsReport)
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "PhysicalCountEntryMode", Convert.ToString(this.cmbDiscardsType.Text.Trim())));
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                   "Item", Convert.ToString("<All>")));
        //            }
        //            else
        //            {
        //                //added by yogesh gugale 29-June-2019 added the 3 new reports in to the if condition to work like as NewLinenReport
        //                if (this.reportName == ReportNameEnum.NewLinenReport || this.reportName == ReportNameEnum.InventoryReport
        //                    || this.reportName == ReportNameEnum.SoilCountsReport || this.reportName == ReportNameEnum.HypoallergenicReport)
        //                {
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                  "Item", Convert.ToString("<All>")));
        //                }
        //                else
        //                {
        //                    //Added by Umesh
        //                    if (this.reportName == ReportNameEnum.ProductionbyLinenCategory || this.reportName == ReportNameEnum.ProductionbyLinenItem)
        //                    {
        //                        if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
        //                        {
        //                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                         "Item", Convert.ToString("<All>")));
        //                        }
        //                        else
        //                        {
        //                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                                "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //                        }

        //                    }
        //                    //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    //    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //                }
        //            }




        //            avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(
        //            this.customerID, this.linenItemID);

        //            //written by Ravi K on 3rd Dec 2013 to display the total of the average clean pc wt.
        //            //Added Conversion related changes to display the avg. Clean pc wt. with 3 decimals in Linen Report
        //            //by ravi K on 30th Dec 2013.
        //            if (avgCleanPcWt != 0)
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(avgCleanPcWt), 3))));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(totalAvgCleanPcWt), 3))));
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalNetWt", Convert.ToString(totalNetWt)));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(totalQty)));
        //            string plantName = "";
        //            if (cboPlant.SelectedIndex == 0)
        //            {
        //                plantName = "<All>";
        //            }
        //            else if (cboPlant.SelectedIndex == 1)
        //            {
        //                plantName = "Plant 2";
        //            }
        //            else if (cboPlant.SelectedIndex == 2)
        //            {
        //                plantName = "Plant 3";
        //            }
        //            else
        //            {
        //                plantName = "<All>";
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //             "PlantName", plantName));
        //            break;
        //        case ReportNameEnum.ProductionbyLinenItem:
        //        //case ReportNameEnum.ProductionbyLinenCategory:
        //        case ReportNameEnum.AbusedDiscardsReport:
        //        case ReportNameEnum.WearOutDiscardsReport:
        //        case ReportNameEnum.NewLinenReport:
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

        //            if (this.reportName == ReportNameEnum.NewLinenReport)
        //            {
        //                if (this.cboLinenItemCategory.Text.Trim() == "")
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString("<All>")));
        //                else
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                        "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }

        //            if (this.reportName == ReportNameEnum.WearOutDiscardsReport || this.reportName == ReportNameEnum.AbusedDiscardsReport)
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "PhysicalCountEntryMode", Convert.ToString(this.cmbDiscardsType.Text.Trim())));
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                   "Item", Convert.ToString("<All>")));
        //            }
        //            else
        //            {
        //                //added by yogesh gugale 29-June-2019 added the 3 new reports in to the if condition to work like as NewLinenReport
        //                if (this.reportName == ReportNameEnum.NewLinenReport || this.reportName == ReportNameEnum.InventoryReport
        //                    || this.reportName == ReportNameEnum.SoilCountsReport || this.reportName == ReportNameEnum.HypoallergenicReport)
        //                {
        //                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                  "Item", Convert.ToString("<All>")));
        //                }
        //                else
        //                {
        //                    //Added by Umesh
        //                    if (this.reportName == ReportNameEnum.ProductionbyLinenCategory || this.reportName == ReportNameEnum.ProductionbyLinenItem)
        //                    {
        //                        if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
        //                        {
        //                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                         "Item", Convert.ToString("<All>")));
        //                        }
        //                        else
        //                        {
        //                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                                "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //                        }

        //                    }
        //                    //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    //    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //                }
        //            }




        //            avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(
        //            this.customerID, this.linenItemID);

        //            //written by Ravi K on 3rd Dec 2013 to display the total of the average clean pc wt.
        //            //Added Conversion related changes to display the avg. Clean pc wt. with 3 decimals in Linen Report
        //            //by ravi K on 30th Dec 2013.
        //            if (avgCleanPcWt != 0)
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(avgCleanPcWt), 3))));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(totalAvgCleanPcWt), 3))));
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalNetWt", Convert.ToString(totalNetWt)));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(totalQty)));

        //            break;

        //        case ReportNameEnum.KeyItemsEvaluator:
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "Category", Convert.ToString(0)));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "Item", Convert.ToString(0)));

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "AvgCleanPcWt", Convert.ToString(0)));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalNetWt", Convert.ToString(0)));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(0)));
        //            break;

        //        //Written by Ravi K on 31st Jan 2014 to generate the report for scan activity.
        //        case ReportNameEnum.TrackedItemsScanActivity:
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            //Added by Ravi K on 31st Jan 2014 to avoid the Error for the missing parameter.
        //            if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString("<ALL>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(totalQty)));

        //            //Added by Ravi K on 3rd Apr 2014 to display the Intention\Functional Screen from which the
        //            //Tracking item was scanned.
        //            if (Convert.ToInt32(this.cboIntention.SelectedValue) == 0)
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Intention", Convert.ToString("<ALL>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Intention", Convert.ToString(this.cboIntention.Text.Trim())));
        //            }
        //            break;

        //        //Added by Ravi K on 14th May 2014 to generate the report for Tracked Items Batch Status.
        //        case ReportNameEnum.TrackedItemsBatchStatus:
        //            //Added by Ravi K on 20th May 2014 to Display the From and To Dates along with Timing.
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy HH:mm"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy HH:mm"))));

        //            if (string.IsNullOrWhiteSpace(this.cboLinenItemCategory.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString("<All>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }

        //            if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString("<ALL>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(totalQty)));
        //            break;

        //        //Added by Ravi K on 22nd May 2014 to generate the report for Tracked Items History.
        //        case ReportNameEnum.TrackedItemsHistory:
        //            //Added by Ravi K on 20th May 2014 to Display the From and To Dates along with Timing.
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //        "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy HH:mm"))));
        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy HH:mm"))));

        //            if (string.IsNullOrWhiteSpace(this.cboLinenItemCategory.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString("<All>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
        //            }

        //            if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString("<ALL>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
        //            }

        //            if (string.IsNullOrWhiteSpace(this.cboTrackingNumber.Text))
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "TrackingNumber", Convert.ToString("<ALL>")));
        //            }
        //            else
        //            {
        //                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                    "TrackingNumber", Convert.ToString(this.cboTrackingNumber.Text.Trim().ToUpper())));
        //            }

        //            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
        //                "TotalQty", Convert.ToString(0)));
        //            break;

        //        default:
        //            break;
        //    }
        //    // Return report parametes list
        //    return this.objReportParameterList;
        //}

        //private void FetchNewLinenData(DataTable dtNewLinen)
        //{
        //    DataTable dtNewLinenReportData = new DataTable();
        //    DataSet dsNewLinens = new DataSet();

        //    try
        //    {
        //        //if (cboDivision.SelectedIndex > 0)
        //        //{
        //        //    if (cmbDiscardsType.SelectedIndex > 0)
        //        //    {
        //        double totalNetWt = 0;
        //        double totalQty = 0;
        //        this.totalAvgCleanPcWt = 0;
        //        //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
        //        //is selected in the linen items filter.
        //        //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

        //        this.GenerateDatatableToSendItToReportForDiscards(dtNewLinenReportData);

        //        foreach (DataRow dtRow in dtNewLinen.Rows)
        //        {
        //            // Check if selected item exists in outgoingclean linen items table
        //            // If exists add that item to datatable
        //            string amPm = Convert.ToString(dtRow["AmPm"]);
        //            string dateTime = Convert.ToString(dtRow["DateTime"]);
        //            string newDateTime = string.Empty;

        //            if (amPm == "PM")
        //            {
        //                int hrs = Convert.ToDateTime(dateTime).Hour;
        //                int mins = Convert.ToDateTime(dateTime).Minute;

        //                string minutes = "00";

        //                string newMins = string.Empty;

        //                if (mins == 0)
        //                {
        //                    newMins = minutes;
        //                }
        //                else
        //                {
        //                    newMins = Convert.ToString(mins);
        //                }

        //                if (hrs < 12)
        //                {
        //                    newDateTime = Convert.ToString(
        //                        Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd") + " " +
        //                        (hrs + 12) + ":" + newMins);
        //                }
        //                else
        //                {
        //                    newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
        //                }
        //            }
        //            else
        //            {
        //                newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
        //            }

        //            DataRow dRow = dtNewLinenReportData.NewRow();

        //            dRow["CustomerID"] = dtRow["CustomerID"];
        //            dRow["CustomerName"] = dtRow["DeliverToName"];
        //            dRow["DivisionID"] = dtRow["CustomerDivisionID"];
        //            dRow["CustomerDivision"] = dtRow["Division"];
        //            dRow["ManifestNumber"] = dtRow["ManifestNumber"];
        //            dRow["LinenCategoryID"] = dtRow["LinenItemCategoryID"];
        //            dRow["LinenCategory"] = dtRow["LinenItemCategory"];
        //            dRow["LinenItemID"] = dtRow["LinenItemID"];
        //            dRow["Linen"] = dtRow["Name"];
        //            dRow["DeliveryDateTime"] = Convert.ToString(Convert.ToDateTime(dateTime).ToString("MM/dd/yyyy"));
        //            dRow["CartID"] = dtRow["CartID"];
        //            dRow["PhysicalCountEntryMode"] = dtRow["PhysicalCountEntryMode"];

        //            //if (Convert.ToBoolean(dtRow["IsSingleItem"]))
        //            //{
        //            dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

        //            totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
        //            //}
        //            //else
        //            //{
        //            //    dRow["NetWeight"] = "Combined";
        //            //}

        //            int existingQty = 0;

        //            if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
        //            {
        //                existingQty = Convert.ToInt32(dRow["Quantity"]);
        //            }

        //            int qty = 0;

        //            if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Quanity"])))
        //            {
        //                qty = Convert.ToInt32(dtRow["Quanity"]);
        //            }

        //            dRow["Quantity"] = existingQty + qty;

        //            totalQty = totalQty + Convert.ToDouble(dtRow["Quanity"]);

        //            decimal avgClPcWt = 0;

        //            if (!string.IsNullOrEmpty(Convert.ToString(dtRow["AvgCleanPcWeight"])))
        //            {
        //                avgClPcWt = Convert.ToDecimal(dtRow["AvgCleanPcWeight"]);
        //                this.totalAvgCleanPcWt = this.totalAvgCleanPcWt + avgClPcWt;
        //            }

        //            //Modified by Ravi K on 19th Nov 2013 to Display zero for Calculated Net wt. and 
        //            //PercentDifference when the Billing method is by Weight.
        //            if (Convert.ToInt32(dtRow["BillingMethod"]) != 0)
        //            {

        //                dRow["CalculatedNetWt"] = Math.Round((qty * avgClPcWt), 1);
        //                decimal netWt = Convert.ToDecimal(dtRow["NetWeight"]);

        //                decimal percentage = 0;

        //                if (netWt != 0)
        //                {
        //                    //reversed the calculation formula as per the concern raised on the c
        //                    //concern of the percent difference in Line Item Report by ravi K on 
        //                    //8th Jan 2014.
        //                    percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
        //                }

        //                dRow["PercentDifference"] = Math.Round(percentage, 1);
        //            }
        //            else
        //            {
        //                dRow["CalculatedNetWt"] = 0;
        //                dRow["PercentDifference"] = 0;

        //            }
        //            dtNewLinenReportData.Rows.Add(dRow);
        //        }

        //        // Generate dataset to send to report
        //        DataView dvSort = dtNewLinenReportData.DefaultView;
        //        dvSort.Sort = "DeliveryDateTime DESC";
        //        dtNewLinenReportData = dvSort.ToTable();

        //        dsNewLinens.Tables.Add(dtNewLinenReportData);

        //        if (dtNewLinenReportData.Rows.Count > 0)
        //        {
        //            // Call report viewer form
        //            //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
        //            //Aslo need to include ProductionbyLinenCategory.
        //            this.OpenReportViewer((ReportNameEnum)Enum.Parse(typeof(ReportNameEnum), cboLinenType.GetItemText(cboLinenType.SelectedItem).ToString().Replace(" ", "") + "Report", true), dsNewLinens, totalNetWt, totalQty);

        //            // this.OpenReportViewer(this.reportName, dsNewLinens, totalNetWt, totalQty);
        //        }
        //        else
        //        {
        //            Classes.Common.ConfirmMessageOK("No records to display");
        //        }
        //        //    }
        //        //    else
        //        //    {
        //        //        Classes.Common.ConfirmMessageOK("Please Select Discards Type");
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    Classes.Common.ConfirmMessageOK("Please Select Linen Division");
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //    finally
        //    {
        //        dtNewLinenReportData.Dispose();
        //        dsNewLinens.Dispose();
        //    }
        //}

        private void btnOK_Click(object sender, EventArgs e)
        {

            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;
            this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);
            this.customerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);

            this.linenTypeId = (int)cboLinenType.SelectedValue +1; // Already the enum int value

            //Commented and modified by Umesh on 14/04/2025. we are getting the data without entity



            //DataTable dtNewLinen = this.GetNewLinenReportData();
            DataTable dtNewLinen = BL.OutgoingClean.vwCleanShippingOtherCategoriesReport(this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, int.Parse(Convert.ToInt32(this.linenItemStatus).ToString() +
                Convert.ToInt32(cboLinenType.SelectedValue.ToString())), this.linenTypeId);


            DataTable dtNewLinenReportData = new DataTable();
            this.GenerateDatatableToSendItToReportForDiscards(dtNewLinenReportData);
          
            if ((dtNewLinen != null) &&
               (dtNewLinen.Rows.Count > 0))
            {
                this.FetchNewLinenData(dtNewLinen);
                              
            }
            else
            {
                Classes.Common.ConfirmMessageOK("No records to display");
            }

        
        }

        private void FetchNewLinenData(DataTable dtNewLinen)
        {
            DataTable dtNewLinenReportData = new DataTable();
            DataSet dsNewLinens = new DataSet();

            try
            {
                double totalNetWt = 0;
                double totalQty = 0;
                this.totalAvgCleanPcWt = 0;

                this.GenerateDatatableToSendItToReportForDiscards(dtNewLinenReportData);

                foreach (DataRow dtRow in dtNewLinen.Rows)
                {
                    string amPm = Convert.ToString(dtRow["AmPm"]);
                    string dateTime = Convert.ToString(dtRow["DateTime"]);
                    string newDateTime = "";

                    DateTime parsedDate;
                    if (DateTime.TryParse(dateTime, out parsedDate))
                    {
                        if (amPm == "PM")
                        {
                            int hrs = parsedDate.Hour;
                            int mins = parsedDate.Minute;
                            string newMins = mins == 0 ? "00" : mins.ToString();

                            if (hrs < 12)
                            {
                                newDateTime = parsedDate.ToString("yyyy/MM/dd") + " " + (hrs + 12) + ":" + newMins;
                            }
                            else
                            {
                                newDateTime = parsedDate.ToString("yyyy/MM/dd HH:mm");
                            }
                        }
                        else
                        {
                            newDateTime = parsedDate.ToString("yyyy/MM/dd HH:mm");
                        }
                    }

                    DataRow dRow = dtNewLinenReportData.NewRow();

                    dRow["CustomerID"] = dtRow["CustomerID"];
                    dRow["CustomerName"] = dtRow["DeliverToName"];
                    dRow["DivisionID"] = dtRow["CustomerDivisionID"];
                    dRow["CustomerDivision"] = dtRow["Division"];
                    dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                    dRow["LinenCategoryID"] = dtRow["LinenItemCategoryID"];
                    dRow["LinenCategory"] = dtRow["LinenItemCategory"];
                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["Linen"] = dtRow["Name"];
                    dRow["DeliveryDateTime"] = parsedDate.ToString("MM/dd/yyyy");
                    dRow["CartID"] = dtRow["CartID"];
                    dRow["PhysicalCountEntryMode"] = dtRow["PhysicalCountEntryMode"];

                    decimal netWeight;
                    if (decimal.TryParse(Convert.ToString(dtRow["NetWeight"]), out netWeight))
                    {
                        dRow["NetWeight"] = Math.Round(netWeight, 0);
                        totalNetWt += Convert.ToDouble(netWeight);
                    }
                    else
                    {
                        dRow["NetWeight"] = 0;
                    }

                    int existingQty = 0;
                    int newQty = 0;
                    if (int.TryParse(Convert.ToString(dRow["Quantity"]), out existingQty) &&
                        int.TryParse(Convert.ToString(dtRow["Quanity"]), out newQty))
                    {
                        dRow["Quantity"] = existingQty + newQty;
                        totalQty += newQty;
                    }
                    else
                    {
                        dRow["Quantity"] = 0;
                    }

                    decimal avgClPcWt;
                    if (decimal.TryParse(Convert.ToString(dtRow["AvgCleanPcWeight"]), out avgClPcWt))
                    {
                        this.totalAvgCleanPcWt += avgClPcWt;
                    }

                    int billingMethod;
                    if (int.TryParse(Convert.ToString(dtRow["BillingMethod"]), out billingMethod) && billingMethod != 0)
                    {
                        dRow["CalculatedNetWt"] = Math.Round(newQty * avgClPcWt, 1);

                        decimal percentage = 0;
                        if (netWeight != 0 && (newQty * avgClPcWt) != 0)
                        {
                            percentage = Math.Round(((netWeight / (newQty * avgClPcWt)) - 1) * 100, 1);
                        }

                        dRow["PercentDifference"] = percentage;
                    }
                    else
                    {
                        dRow["CalculatedNetWt"] = 0;
                        dRow["PercentDifference"] = 0;
                    }

                    dtNewLinenReportData.Rows.Add(dRow);
                }

                // Sort DataTable
                DataView dvSort = dtNewLinenReportData.DefaultView;
                dvSort.Sort = "DeliveryDateTime DESC";
                dtNewLinenReportData = dvSort.ToTable();

                dsNewLinens.Tables.Add(dtNewLinenReportData);

                if (dtNewLinenReportData.Rows.Count > 0)
                {
                    string reportName = cboLinenType.GetItemText(cboLinenType.SelectedItem).ToString().Replace(" ", "") + "Report";
                    this.OpenReportViewer((ReportNameEnum)Enum.Parse(typeof(ReportNameEnum), reportName, true), dsNewLinens, totalNetWt, totalQty);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No records to display");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                dtNewLinenReportData.Dispose();
                dsNewLinens.Dispose();
            }
        }

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                            , true, Enums.SelectAllEnum.All
                            , Convert.ToInt32(this.cboDivision.SelectedValue));
        }


        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, double totalNetWt, double totalQty)
        {
            try
            {
                Forms.ReportViewerForm objReportViewerForm = new Forms.ReportViewerForm(0);
                objReportViewerForm.ReportName = ReportNameEnum.NewLinenReport;

                // Assign Customer and Division IDs
                objReportViewerForm.CustomerID = this.customerID;
                objReportViewerForm.DivisionID = this.customerDivisionID;

                if (dsReportDataset == null || dsReportDataset.Tables.Count == 0)
                {
                    MessageBox.Show("No data available for the report.");
                    return;
                }

                // Retrieve the first table
                DataTable dtReportData = dsReportDataset.Tables[0];

                // Ensure necessary columns exist
                if (!dtReportData.Columns.Contains("Color")) dtReportData.Columns.Add("Color");
                if (!dtReportData.Columns.Contains("ColorHexValue")) dtReportData.Columns.Add("ColorHexValue");
                if (!dtReportData.Columns.Contains("LinenItemTypeId")) dtReportData.Columns.Add("LinenItemTypeId");

                foreach (DataRow dtRow in dtReportData.Rows)
                {
                    dtRow["LinenItemTypeId"] = cboLinenType.SelectedValue;

                    int cartId;
                    if (int.TryParse(dtRow["CartId"].ToString(), out cartId))
                    {
                        string color = GetColorFromCartId(cartId);
                        if (string.IsNullOrEmpty(color))
                        {
                            dtRow["Color"] = "White";
                            dtRow["ColorHexValue"] = "#FFFFFF";
                        }
                        else
                        {
                            dtRow["Color"] = color;

                            string colorvisual = GetColorVisualFromCartId(cartId);
                            string[] colorValues = colorvisual.Split(',');

                            if (colorValues.Length == 3)
                            {
                                int r, g, b;
                                if (int.TryParse(colorValues[0], out r) &&
                                    int.TryParse(colorValues[1], out g) &&
                                    int.TryParse(colorValues[2], out b))
                                {
                                    Color myColor = Color.FromArgb(r, g, b);
                                    string hex = "#" + myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                                    dtRow["ColorHexValue"] = hex;
                                }
                                else
                                {
                                    dtRow["ColorHexValue"] = "#FFFFFF"; // Default fallback
                                }
                            }
                            else
                            {
                                dtRow["ColorHexValue"] = "#FFFFFF"; // Default fallback
                            }
                        }
                    }
                    else
                    {
                        dtRow["Color"] = "White";
                        dtRow["ColorHexValue"] = "#FFFFFF";
                    }
                }

                // Remove and replace the table safely
                if (dsReportDataset.Tables.Contains("Table1"))
                {
                    dsReportDataset.Tables.Remove("Table1");
                }
                dsReportDataset.Tables.Add(dtReportData);
                objReportViewerForm.DsReportData = dsReportDataset;

                // Set report parameters
                objReportViewerForm.ReportParameters = this.GetReportParameters(totalNetWt, totalQty);

                // Display the report viewer
                objReportViewerForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening report: " + ex.Message);
            }
        }

        internal static string GetColorByCartId(int cartId, bool isVisual)
        {
            string colorResult = "255,255,255"; // Default color if no data found

            try
            {
                ConnectionString objCon = new ConnectionString();

                using (SqlConnection con = new SqlConnection(objCon.GetConnectionString()))
                {
                    using (SqlCommand cmd = new SqlCommand("GetCartColorSelectSingleByCartId", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@CartId", SqlDbType.Int).Value = cartId; // Changed to Int since it's an ID

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Read first row only
                            {
                                colorResult = reader[isVisual ? "ColorVisual" : "Color"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                // Log the exception if needed
                colorResult = "255,255,255"; // Fallback default color
            }

            return colorResult;
        }

        // Separate methods for readability
        internal static string GetColorFromCartId(int cartId)
        {
            return GetColorByCartId(cartId, false);
        }

        internal static string GetColorVisualFromCartId(int cartId)
        {
            return GetColorByCartId(cartId, true);
        }
        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<Microsoft.Reporting.WinForms.ReportParameter> GetReportParameters(double totalNetWt, double totalQty)
        {
            // Initialize report parameters list
            this.objReportParameterList = new List<Microsoft.Reporting.WinForms.ReportParameter>();

            // Common parameters
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("Customer", this.cboCustomer.Text.Trim()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("Division", this.cboDivision.Text.Trim()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("FromDate", this.fromDate.ToString("MM/dd/yyyy")));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("ToDate", this.toDate.ToString("MM/dd/yyyy")));

            // Handle Category parameter (avoid using `string.IsNullOrWhiteSpace()`)
            string category = (this.cboLinenItemCategory.Text != null && this.cboLinenItemCategory.Text.Trim() != "")
                ? this.cboLinenItemCategory.Text.Trim()
                : "<All>";
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("Category", category));

            // Handle Item parameter for specific reports
            if (this.reportName == ReportNameEnum.NewLinenReport ||
                this.reportName == ReportNameEnum.InventoryReport ||
                this.reportName == ReportNameEnum.SoilCountsReport ||
                this.reportName == ReportNameEnum.HypoallergenicReport)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("Item", "<All>"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter("Item", " "));
            }

            // Get average clean piece weight
            decimal avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(this.customerID, this.linenItemID);

            // Ensure avgCleanPcWt has a value (fallback to totalAvgCleanPcWt if needed)
            if (avgCleanPcWt == 0)
            {
                avgCleanPcWt = totalAvgCleanPcWt;
            }

            // Add AvgCleanPcWt parameter with 3 decimal places
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "AvgCleanPcWt", Decimal.Round(avgCleanPcWt, 3).ToString()));

            // Add TotalNetWt and TotalQty parameters
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWt", totalNetWt.ToString()));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalQty", totalQty.ToString()));

            // Return the report parameters list
            return this.objReportParameterList;
        }
    }
}
