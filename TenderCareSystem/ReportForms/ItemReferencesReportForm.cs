using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Enums;
using TenderCareSystem.BO;
using System.IO;
using System.Diagnostics;
using System.Configuration;
using System.Data.SqlClient;
using TenderCareSystem.Classes;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// ItemReferencesReportForm.cs - File name : This class file is the code behind file 
    /// for ItemReferencesReportForm, 
    /// which is used to select report options for finding Linen Item references on DM's.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 31-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ItemReferencesReportForm : Form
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
        byte DiscardType = 0;
        private string caption;
        private ReportNameEnum reportName;
        private decimal totalAvgCleanPcWt = 0;
        private int functionalLocationID = 0;
        //private DateTime prevToDate;
        LinenItemBO boLinenItem = new LinenItemBO();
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

        public ItemReferencesReportForm()
        {
            InitializeComponent();
        }

        public ItemReferencesReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }
        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function fills customer combo box when form loads
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {

            this.ReportFiltersScreenSettings(this.reportName);

            // Set default dates
            string fromDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate), false);

            if (!string.IsNullOrEmpty(fromDate))
            {
                this.dtpFromDate.Value = Convert.ToDateTime(fromDate);
                //Written by Ravi K on 19th May 2014 to make the Default Selected Value for Hours and mins of time
                //for From Date.
                if (this.reportName == ReportNameEnum.TrackedItemsBatchStatus)
                {
                    this.cboFromTimeHrs.SelectedIndex = 0;
                    this.cboFromTimeMins.SelectedIndex = 0;
                }
            }

            string toDate = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate), false);

            if (!string.IsNullOrEmpty(toDate))
            {
                this.dtpToDate.Value = Convert.ToDateTime(toDate);

                //Written by Ravi K on 19th May 2014 to make the Default Selected Value for Hours and mins of time
                //for To Date.
                if (this.reportName == ReportNameEnum.TrackedItemsBatchStatus)
                {
                    this.cboToTimeHrs.SelectedIndex = 0;
                    this.cboToTimeMins.SelectedIndex = 0;
                }
            }

            //Written the below if condition by Ravi K on 30th Dec 2013 to 
            //remove the display of All and display Select in customer and div drop downs when the
            //Key Items Evaluator report is being generated.
            if (this.reportName == ReportNameEnum.KeyItemsEvaluator)
            {
                BL.Customer.FillCustomerCombobox(
                this.cboCustomer, true, Enums.SelectAllEnum.Select);
                BL.CustomerDivision.FillDivisionCombobox(
                    this.cboDivision, true, Enums.SelectAllEnum.Select);
            }
            else
            {

                if (this.reportName == ReportNameEnum.AbusedDiscardsReport || this.reportName == ReportNameEnum.WearOutDiscardsReport)
                {
                    BL.Customer.FillCustomerCombobox(
                        this.cboCustomer, true, Enums.SelectAllEnum.Select);
                    BL.CustomerDivision.FillDivisionCombobox(
                        this.cboDivision, true, Enums.SelectAllEnum.Select);
                }
                else
                {
                    BL.Customer.FillCustomerCombobox(
                        this.cboCustomer, true, Enums.SelectAllEnum.All);
                    BL.CustomerDivision.FillDivisionCombobox(
                    this.cboDivision, true, Enums.SelectAllEnum.All);
                }
                //Added by Ravi K on 03rd Mar 2014 to default the selection of linen category to 
                //<All>
                if (this.reportName == ReportNameEnum.ProductionbyLinenCategory)
                    BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                           , true, Enums.SelectAllEnum.All  //Yogesh 20-05-2019 Change Select to All as per Richard Inputs for ProductionbyLinenCategory
                           , Convert.ToInt32(this.cboDivision.SelectedValue));
                else
                    BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                       , true, Enums.SelectAllEnum.All
                       , Convert.ToInt32(this.cboDivision.SelectedValue));

                //Added by Yogesh temp basis 19 Sept
                if (this.reportName == ReportNameEnum.SelectKeyProductionbyLinenCategory)
                    BL.LinenItemCategory.FillLinenItemCategoryList(customCheckedListBox1
                          , false, Enums.SelectAllEnum.All
                          , Convert.ToInt32(this.cboDivision.SelectedValue));

                if (this.reportName == ReportNameEnum.ProductionbyLinenItem)
                    BL.LinenItem.FillLinenItemComboboxForSelected(
                            this.cboLinenItem, true, Enums.SelectAllEnum.Select
                            , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);
                else
                    BL.LinenItem.FillLinenItemComboboxForSelected(
                        this.cboLinenItem, true, Enums.SelectAllEnum.All
                        , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);


                if (this.reportName == ReportNameEnum.WearOutDiscardsReport)
                {
                    DiscardType = Convert.ToByte(1);
                    this.cmbDiscardsType.SelectedIndex = 1;
                    this.cboLinenItem.SelectedIndex = 0;
                }
                else if (this.reportName == ReportNameEnum.AbusedDiscardsReport)
                {
                    DiscardType = Convert.ToByte(2);
                    this.cmbDiscardsType.SelectedIndex = 2;
                    this.cboLinenItem.SelectedIndex = 0;
                }
                else
                    this.cmbDiscardsType.SelectedIndex = 0;
            }

            //Added by Ravi K on 15th Nov 2013 to retain the Ok. button, 
            //Linen Category and Linen Item Disabled Until the data is avbl. 
            // in these combo's.
            if ((cboLinenItemCategory.Items.Count == 0) && (this.reportName != ReportNameEnum.KeyItemsEvaluator))
            {
                //this.cboLinenItemCategory.Enabled = false;
                //this.cboLinenItem.Enabled = false;
                this.btnOK.Enabled = false;
            }

            if (this.reportName == ReportNameEnum.TrackedItemsScanActivity)
            {
                this.btnOK.Enabled = true;
            }

            //Added by Ravi K on 11th Nov 2013 to show the item with Active status after loading the form
            if (this.cmbStatus.SelectedIndex == -1)
            {
                this.cmbStatus.SelectedIndex = 1;
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }
            else
            {
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
            }

            //Added by Yogesh Gugale 29-June-2019 To fill the Linen type
            if (this.reportName == ReportNameEnum.NewLinenReport)
            {
                lblLinenType.Visible = true;
                cboLinenType.Visible = true;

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

            this.cboPlant.SelectedIndex = 0;
            this.FillFunctionalLocation();
        }

        /// <summary>
        /// Function gets data from database for manifested records.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        /// 

        private DataTable GetManifestedData()
        {
            // Get manifests within daterange
            List<Entities.vwManifestedForPercentileReport> objManifested =
                new List<Entities.vwManifestedForPercentileReport>();

            objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect(
                this.fromDate, this.toDate, this.customerID, this.customerDivisionID);

            DataTable dtManifested = Classes.Common.ListToDataTable(objManifested);

            return dtManifested;
        }

        /// <summary>
        /// Function gets data from database for manifested records.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetManifestedData_new()
        {
            DataTable dtManifested = new DataTable();

            if (this.reportName == ReportNameEnum.ProductionbyLinenCategory)
            {

                dtManifested = BL.OutgoingClean.GetProductionReportForLinenItemCategory(
                    this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, this.linenItemID, this.linenItemStatus);


                string filterExpression = string.Empty;

                if (cboPlant.SelectedIndex == 0)
                {
                    //filterExpression = "IsTinyWt = 0 AND IsDeleted =0";
                }
                else if (cboPlant.SelectedIndex == 1)
                {
                    filterExpression = "PlantID IN (2) ";
                    //AND IsTinyWt = 0 AND IsDeleted =0
                }
                else if (cboPlant.SelectedIndex == 2)
                {
                    filterExpression = "PlantID IN (3) ";
                    //AND IsTinyWt = 0 AND IsDeleted =0
                }
                else
                {
                    //filterExpression = "IsTinyWt = 0 AND IsDeleted =0";
                    //filterExpression = "PlantID IN (2,3)";
                }
                //string[] filterValues = { "Item A", "Item B" };

                //// Create the filter expression
                //string filterExpression = "Name IN ('" + string.Join("','", filterValues) + "')";

                //// Filter the DataTable based on multiple values in the "Name" column
                //DataRow[] filteredRows = dataTable.Select(filterExpression);


                // Create a new DataTable with selected columns
                DataRow[] rowsAllData = dtManifested.Select(filterExpression);


                DataTable dtPPOHByLICAllData = dtManifested.Clone();

                foreach (DataRow row in rowsAllData)
                {
                    dtPPOHByLICAllData.ImportRow(row);
                }

                dtManifested = dtPPOHByLICAllData;
            }
            else
            {
                // Get manifests within daterange 
                List<Entities.vwManifestedForPercentileReport_new> objManifested =
                    new List<Entities.vwManifestedForPercentileReport_new>();

                objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect_new(
                    this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, this.linenItemID, this.linenItemStatus);

                dtManifested = Classes.Common.ListToDataTable(objManifested);


            }
            return dtManifested;
        }

        /// <summary>
        /// Create by Yogesh Gugale 19 Sept 2019
        /// To fetch the Quantiy of Linen Item Category for a particualr day.
        /// </summary>
        /// <returns></returns>
        private DataTable GetSelectedLineItemCategoryQuantity()
        {
            string LinenItemCategoryIds = "";

            foreach (DataRowView LinenCatIds in customCheckedListBox1.CheckedItems)
            {
                LinenItemCategoryIds += LinenCatIds.Row[0].ToString() + "-1";
            }

            if (string.IsNullOrEmpty(LinenItemCategoryIds))
                return null;

            LinenItemCategoryIds = LinenItemCategoryIds.Remove(LinenItemCategoryIds.Length - 2);

            List<Entities.vwManifestedForVarianceReportSelect_new_SelectKey_Result> objManifested =
            new List<Entities.vwManifestedForVarianceReportSelect_new_SelectKey_Result>();
            objManifested = BL.SingleReports.vwManifestedForVarianceReportSelect_new_SelectKey_Result(this.fromDate, this.toDate,
                this.customerID, this.customerDivisionID, LinenItemCategoryIds, this.linenItemID, this.linenItemStatus);

            return Classes.Common.ListToDataTable(objManifested);
        }

        /// <summary>
        /// Function gets data from database for manifested records.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetDiscardsData()
        {
            // Get manifests within daterange
            List<Entities.vwDiscardsReport> objDiscards =
                new List<Entities.vwDiscardsReport>();

            objDiscards = BL.SingleReports.vwDiscardsReportSelect(
                this.fromDate, this.toDate, this.customerID, this.customerDivisionID, this.linenItemCategoryID, this.DiscardType);

            DataTable dtDiscards = Classes.Common.ListToDataTable(objDiscards);

            return dtDiscards;
        }

        /// <summary>
        /// Function gets data from database for manifested records.
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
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
        /// <param name="dtManifestedReportData">Datatable to add columns</param>
        /// <returns>DataTable</returns>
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
        /// <summary>
        /// Function generates dataset for report and views it
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {

            //Added by Yogesh temp basis 19 Sept

            this.fromDate = this.dtpFromDate.Value;
            this.toDate = this.dtpToDate.Value;
            if (this.reportName != ReportNameEnum.SelectKeyProductionbyLinenCategory)
            {
                if (this.fromDate > this.toDate)
                {
                    MessageBox.Show("From date can not be greater than to date.");
                    return;
                }
            }

            //Written by Ravi K on 19th May 2014 to validate the Time Selection for Tracked Items Batch Status Report Date and times.
            if ((this.reportName == ReportNameEnum.TrackedItemsBatchStatus)
                || (this.reportName == ReportNameEnum.TrackedItemsHistory))
            {
                if (!(String.IsNullOrEmpty(this.cboFromTimeHrs.Text) || (string.IsNullOrEmpty(this.cboFromTimeMins.Text))))
                {
                    this.fromDate = Convert.ToDateTime(this.dtpFromDate.Value.ToShortDateString() + " "
                        + this.cboFromTimeHrs.Text + ":" + this.cboFromTimeMins.Text);
                }
                else
                {
                    this.fromDate = Convert.ToDateTime(this.dtpFromDate.Value.ToShortDateString() + " "
                        + "00:00");

                }


                if (!(String.IsNullOrEmpty(this.cboToTimeHrs.Text) || (string.IsNullOrEmpty(this.cboToTimeMins.Text))))
                {
                    this.toDate = Convert.ToDateTime(this.dtpToDate.Value.ToShortDateString() + " "
                        + this.cboToTimeHrs.Text + ":" + this.cboToTimeMins.Text);
                }
                else
                {
                    this.toDate = Convert.ToDateTime(this.dtpToDate.Value.ToShortDateString() + " "
                        + "00:00");
                }

            }




            switch (this.reportName)
            {
                case ReportNameEnum.NewLinenReport:
                    //if (cboCustomer.SelectedIndex > 0)
                    //{
                    //    if (cboDivision.SelectedIndex > 0)
                    //    {



                    DataTable dtNewLinen = this.GetNewLinenReportData();

                    // Generate datatable to send it to report
                    DataTable dtNewLinenReportData = new DataTable();
                    this.GenerateDatatableToSendItToReportForDiscards(dtNewLinenReportData);
                    //Changed the below functionality of generating the report by creating new functions
                    //to generate different reports for Linen Item and Linen Category by Ravi K on 21st Nov 2013.
                    if ((dtNewLinen != null) &&
                       (dtNewLinen.Rows.Count > 0))
                    {
                        this.FetchNewLinenData(dtNewLinen);

                        // Preserve last selected dates
                        BL.SystemSettings.SystemSettingsInsertUpdate(
                            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                            , Convert.ToString(this.dtpFromDate.Value), false);
                        BL.SystemSettings.SystemSettingsInsertUpdate(
                            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                            , Convert.ToString(this.dtpToDate.Value), false);
                        BL.SystemSettings.SystemSettingsInsertUpdate(
                            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsDivision)
                            , Convert.ToString(this.cboDivision.SelectedValue), false);
                        //Written by Ravi K on 30th Dec 2013 to avoid the exception raised
                        //to set the linen item selected index when the item visibility is hidden.
                        if (this.cboLinenItem.Visible)
                        {
                            this.cboLinenItem.SelectedIndex = 0;
                        }
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK("No records to display");
                    }
                    //    }
                    //    else
                    //    {
                    //        Classes.Common.ConfirmMessageOK("Please Select Linen Division");
                    //    }
                    //}
                    //else
                    //{
                    //    Classes.Common.ConfirmMessageOK("Please Select Customer");
                    //}
                    break;
                case ReportNameEnum.AbusedDiscardsReport:
                case ReportNameEnum.WearOutDiscardsReport:

                    if (cboCustomer.SelectedIndex > 0)
                    {
                        if (cboDivision.SelectedIndex > 0)
                        {
                            if (cmbDiscardsType.SelectedIndex > 0)
                            {
                                DataTable dtDiscards = this.GetDiscardsData();

                                // Generate datatable to send it to report
                                DataTable dtDiscardsReportData = new DataTable();
                                this.GenerateDatatableToSendItToReportForDiscards(dtDiscardsReportData);
                                //Changed the below functionality of generating the report by creating new functions
                                //to generate different reports for Linen Item and Linen Category by Ravi K on 21st Nov 2013.
                                if ((dtDiscards != null) &&
                                   (dtDiscards.Rows.Count > 0))
                                {
                                    this.FetchDiscardsData(dtDiscards);

                                    // Preserve last selected dates
                                    BL.SystemSettings.SystemSettingsInsertUpdate(
                                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                                        , Convert.ToString(this.dtpFromDate.Value), false);
                                    BL.SystemSettings.SystemSettingsInsertUpdate(
                                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                                        , Convert.ToString(this.dtpToDate.Value), false);
                                    BL.SystemSettings.SystemSettingsInsertUpdate(
                                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsDivision)
                                        , Convert.ToString(this.cboDivision.SelectedValue), false);
                                    //Written by Ravi K on 30th Dec 2013 to avoid the exception raised
                                    //to set the linen item selected index when the item visibility is hidden.
                                    if (this.cboLinenItem.Visible)
                                    {
                                        this.cboLinenItem.SelectedIndex = 0;
                                    }
                                }
                                else
                                {
                                    Classes.Common.ConfirmMessageOK("No records to display");
                                }
                            }
                            else
                            {
                                Classes.Common.ConfirmMessageOK("Please Select Discards Type");
                            }
                        }
                        else
                        {
                            Classes.Common.ConfirmMessageOK("Please Select Linen Division");
                        }
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK("Please Select Customer");
                    }
                    break;
                case ReportNameEnum.ProductionbyLinenItem:
                case ReportNameEnum.ProductionbyLinenCategory:

                    if ((Convert.ToInt32(this.cboLinenItem.SelectedValue) == 0 || Convert.ToInt32(this.cboLinenItem.SelectedValue) == -1) && this.reportName == ReportNameEnum.ProductionbyLinenItem)
                    {
                        Classes.Common.ConfirmMessageOK("Please Select Linen Item");
                    }
                    else if (((/*Convert.ToInt32(this.cboLinenItemCategory.SelectedIndex) == 0 ||*/ Convert.ToInt32(this.cboLinenItemCategory.SelectedIndex) == -1) && this.reportName == ReportNameEnum.ProductionbyLinenCategory))
                    {
                        Classes.Common.ConfirmMessageOK("Please Select Linen Category");   //Yogesh 20-05-2019 comment to the code 
                    }
                    else
                    {
                        // Get manifests within daterange
                        DataTable dtManifested_new = this.GetManifestedData_new();

                        // Generate datatable to send it to report
                        DataTable dtManifestedReportData_new = new DataTable();
                        this.GenerateDatatableToSendItToReport(dtManifestedReportData_new);
                        //Changed the below functionality of generating the report by creating new functions
                        //to generate different reports for Linen Item and Linen Category by Ravi K on 21st Nov 2013.
                        if ((dtManifested_new != null) &&
                           (dtManifested_new.Rows.Count > 0))
                        {
                            switch (this.reportName)
                            {
                                case ReportNameEnum.ProductionbyLinenItem:
                                    this.FetchProductionbyLinenData(dtManifested_new);
                                    break;

                                case ReportNameEnum.ProductionbyLinenCategory:
                                    this.FetchLinenByCategoryData(dtManifested_new);
                                    break;

                                default:
                                    break;

                            }

                            //this.FetchLinenByCategoryData(dtManifested_new);

                            // Preserve last selected dates
                            BL.SystemSettings.SystemSettingsInsertUpdate(
                                Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                                , Convert.ToString(this.dtpFromDate.Value), false);
                            BL.SystemSettings.SystemSettingsInsertUpdate(
                                Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                                , Convert.ToString(this.dtpToDate.Value), false);
                            BL.SystemSettings.SystemSettingsInsertUpdate(
                                Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsDivision)
                                , Convert.ToString(this.cboDivision.SelectedValue), false);
                            //Written by Ravi K on 30th Dec 2013 to avoid the exception raised
                            //to set the linen item selected index when the item visibility is hidden.
                            if (this.cboLinenItem.Visible)
                            {
                                this.cboLinenItem.SelectedIndex = 0;
                            }
                        }
                        else
                        {
                            Classes.Common.ConfirmMessageOK("No records to display");
                        }
                    }

                    //}
                    //else
                    //{
                    //    Classes.Common.ConfirmMessageOK("Please Select Linen Item");
                    //}
                    break;

                //Added by Yogesh temp basis 19 Sept
                case ReportNameEnum.SelectKeyProductionbyLinenCategory:

                    if (customCheckedListBox1.CheckedItems.Count == 0)
                    {
                        Classes.Common.ConfirmMessageOK("Please Select Linen Category");
                    }
                    else
                    {
                        DataTable dt = GetSelectedLineItemCategoryQuantity();
                        if ((dt != null) &&
                              (dt.Rows.Count > 0))
                        {
                            string slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\LinenCategoryReport\\"
                                + cboCustomer.GetItemText(this.cboCustomer.SelectedItem).Replace('<', ' ').Replace('>', ' ') + "_"
                                + cboDivision.GetItemText(this.cboDivision.SelectedItem).Replace('<', ' ').Replace('>', ' ') + "_" + DateTime.Now.ToString("yyyyMMMMdd") + ".txt";

                            if (!File.Exists(slogPath))
                            {
                                File.Create(slogPath).Dispose();
                            }
                            else
                            {
                                File.Delete(slogPath);
                                File.Create(slogPath).Dispose();
                            }

                            using (TextWriter tw = new StreamWriter(slogPath, true))
                            {
                                tw.WriteLine("    Production of Key Linen Items by Linen Item Category");
                                tw.WriteLine();
                                tw.WriteLine();
                                tw.Write("  Date : " + this.fromDate.Date.ToString("dd/MMM/yyyy"));
                                tw.WriteLine("      Generated : " + DateTime.Now.ToString());
                                tw.WriteLine();
                                tw.Write("  Customer : " + cboCustomer.GetItemText(this.cboCustomer.SelectedItem));
                                tw.WriteLine("        Cost Center : " + cboDivision.GetItemText(this.cboDivision.SelectedItem));
                                tw.WriteLine();
                                tw.Write("  Linen Item Category ");
                                tw.WriteLine("                     Quantity ");
                                tw.WriteLine("  --------------------                   ---------------");
                                tw.WriteLine();
                                foreach (DataRow row in dt.Rows)
                                {
                                    tw.WriteLine("  " + String.Format("{0,-40} {1,10}", row[0].ToString(), Convert.ToInt32(row[1]).ToString("#,##0")));
                                }
                                tw.WriteLine("                                          --------------");
                                tw.WriteLine();
                                tw.Write("  Total --->                    " + String.Format("{0, 21}", Convert.ToInt32(dt.Compute("SUM(Quantity)", string.Empty)).ToString("#,##0")));
                            }

                            Process.Start("notepad.exe", slogPath);
                        }
                        else
                        {
                            Classes.Common.ConfirmMessageOK("No records to display");
                        }
                    }
                    break;
                //case ReportNameEnum.ProductionbyLinenCategory:

                //    // Get manifests within daterange
                //    DataTable dtManifested_new = this.GetManifestedData_new();

                //    // Generate datatable to send it to report
                //    DataTable dtManifestedReportData_new = new DataTable();
                //    this.GenerateDatatableToSendItToReport(dtManifestedReportData_new);
                //    //Changed the below functionality of generating the report by creating new functions
                //    //to generate different reports for Linen Item and Linen Category by Ravi K on 21st Nov 2013.
                //    if ((dtManifested_new != null) &&
                //       (dtManifested_new.Rows.Count > 0))
                //    {
                //        switch (this.reportName)
                //        {
                //            case ReportNameEnum.ProductionbyLinenItem:
                //                this.FetchProductionbyLinenData(dtManifested_new);
                //                break;

                //            case ReportNameEnum.ProductionbyLinenCategory:
                //                this.FetchLinenByCategoryData(dtManifested_new);
                //                break;

                //            default:
                //                break;

                //        }

                //        //this.FetchLinenByCategoryData(dtManifested_new);

                //        // Preserve last selected dates
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                //            , Convert.ToString(this.dtpFromDate.Value), false);
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                //            , Convert.ToString(this.dtpToDate.Value), false);
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsDivision)
                //            , Convert.ToString(this.cboDivision.SelectedValue), false);
                //        //Written by Ravi K on 30th Dec 2013 to avoid the exception raised
                //        //to set the linen item selected index when the item visibility is hidden.
                //        if (this.cboLinenItem.Visible)
                //        {
                //            this.cboLinenItem.SelectedIndex = 0;
                //        }
                //    }
                //    break;
                //case ReportNameEnum.ProductionbyLinenItem:

                //    // Get manifests within daterange
                //    DataTable dtManifested = this.GetManifestedData();

                //    // Generate datatable to send it to report
                //    DataTable dtManifestedReportData = new DataTable();
                //    this.GenerateDatatableToSendItToReport(dtManifestedReportData);
                //    //Changed the below functionality of generating the report by creating new functions
                //    //to generate different reports for Linen Item and Linen Category by Ravi K on 21st Nov 2013.
                //    if ((dtManifested != null) &&
                //       (dtManifested.Rows.Count > 0))
                //    {
                //        switch (this.reportName)
                //        {
                //            case ReportNameEnum.ProductionbyLinenItem:
                //                this.FetchProductionbyLinenData(dtManifested);
                //                break;

                //            case ReportNameEnum.ProductionbyLinenCategory:
                //                this.FetchLinenByCategoryData(dtManifested);
                //                break;

                //            default:
                //                break;

                //        }

                //        // Preserve last selected dates
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                //            , Convert.ToString(this.dtpFromDate.Value), false);
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                //            , Convert.ToString(this.dtpToDate.Value), false);
                //        BL.SystemSettings.SystemSettingsInsertUpdate(
                //            Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsDivision)
                //            , Convert.ToString(this.cboDivision.SelectedValue), false);
                //        //Written by Ravi K on 30th Dec 2013 to avoid the exception raised
                //        //to set the linen item selected index when the item visibility is hidden.
                //        if (this.cboLinenItem.Visible)
                //        {
                //            this.cboLinenItem.SelectedIndex = 0;
                //        }
                //    }
                //    break;

                case ReportNameEnum.KeyItemsEvaluator:
                    this.FetchKeyItemsReportData();
                    break;

                case ReportNameEnum.TrackedItemsScanActivity:
                    this.FetchScanActivityReportData();
                    // written by Ravi K on 2nd May 2014 to Preserve last selected dates.
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                        , Convert.ToString(this.dtpFromDate.Value), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                        , Convert.ToString(this.dtpToDate.Value), false);
                    break;
                //Added by Ravi K on 14th May 2014 to fetch the Data for the Tracked Items Batch Status.
                case ReportNameEnum.TrackedItemsBatchStatus:
                    this.FetchTrackedItemBatchStatusReportData();
                    //Written by Ravi K on 19th May 2014 to validate the Time Selection for Tracked Items Batch Status Report Date and times.
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                       Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                       , Convert.ToString(this.dtpFromDate.Value.ToString("yyyy/MM/dd") + " "
                       + this.cboFromTimeHrs.Text + ":" + this.cboFromTimeMins.Text), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                        , Convert.ToString(this.dtpToDate.Value.ToString("yyyy/MM/dd") + " "
                        + this.cboToTimeHrs.Text + ":" + this.cboToTimeMins.Text), false);
                    break;

                //Added by Ravi K on 14th May 2014 to fetch the Data for the Tracked Items Batch Status.
                case ReportNameEnum.TrackedItemsHistory:
                    this.FetchTrackedItemHistoryReportData();
                    //Written by Ravi K on 19th May 2014 to validate the Time Selection for Tracked Items Batch Status Report Date and times.
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                       Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                       , Convert.ToString(this.dtpFromDate.Value.ToString("yyyy/MM/dd") + " "
                       + this.cboFromTimeHrs.Text + ":" + this.cboFromTimeMins.Text), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                        , Convert.ToString(this.dtpToDate.Value.ToString("yyyy/MM/dd") + " "
                        + this.cboToTimeHrs.Text + ":" + this.cboToTimeMins.Text), false);
                    break;

                default:
                    break;

            }
        }

        /// <summary>
        /// written by: Ravi K      Date: 21st Nov 2013
        /// Remarks: this functionality fetches the DM data pertaining to the 
        ///          Linen Items.
        /// </summary>
        /// <returns></returns>
        private void FetchProductionbyLinenData(DataTable dtManifestedbyLinenItem)
        {
            DataTable dtManifestedbyLinenItemReportData = new DataTable();
            DataSet dsManifested = new DataSet();

            try
            {
                this.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);

                //if (this.linenItemID > 0)
                //{
                double totalNetWt = 0;
                double totalQty = 0;
                this.totalAvgCleanPcWt = 0;
                //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                //is selected in the linen items filter.
                //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                this.GenerateDatatableToSendItToReport(dtManifestedbyLinenItemReportData);

                foreach (DataRow dtRow in dtManifestedbyLinenItem.Rows)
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

                    DataRow dRow = dtManifestedbyLinenItemReportData.NewRow();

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
                    dtManifestedbyLinenItemReportData.Rows.Add(dRow);
                }

                // Generate dataset to send to report
                DataView dvSort = dtManifestedbyLinenItemReportData.DefaultView;
                dvSort.Sort = "DeliveryDateTime DESC";
                dtManifestedbyLinenItemReportData = dvSort.ToTable();

                //Added by Yogesh G. for threshhold weight 
                //start
                string thresholdweight = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.Threshholdweight), false);

                if (!string.IsNullOrEmpty(thresholdweight) && (thresholdweight != "0"))
                {
                    DataView dvFilter = dtManifestedbyLinenItemReportData.DefaultView;
                    dvFilter.RowFilter = "NetWeight <> 'Combined'";
                    dtManifestedbyLinenItemReportData = dvFilter.ToTable();

                    totalNetWt = 0;
                    totalQty = 0;
                    int qty = 0;
                    DataTable dsTemp = dtManifestedbyLinenItemReportData;

                    //dsTemp.Select(" NetWeight <> 'Combined'");
                    //dsTemp.AcceptChanges();

                    for (int i = dsTemp.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = dsTemp.Rows[i];
                        if (Convert.ToInt32(dr["NetWeight"]) < Convert.ToInt32(thresholdweight.Trim()))
                            dr.Delete();
                        else
                        {

                            dr["NetWeight"] = Math.Round(Convert.ToDecimal(dr["NetWeight"]), 0);

                            totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dr["NetWeight"]));

                            if (!string.IsNullOrEmpty(Convert.ToString(dr["Quantity"])))
                            {
                                qty = Convert.ToInt32(dr["Quantity"]);
                            }

                            totalQty = totalQty + qty;
                        }
                    }

                    dsTemp.AcceptChanges();
                    dsManifested.Tables.Add(dsTemp);
                }
                else
                    //end
                    dsManifested.Tables.Add(dtManifestedbyLinenItemReportData);

                if (dtManifestedbyLinenItemReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include ProductionbyLinenCategory.
                    this.OpenReportViewer(this.reportName, dsManifested, totalNetWt, totalQty);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No records to display");
                }
                //}
                //else
                //{
                //    Classes.Common.ConfirmMessageOK("Please Select Linen Item");
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                dtManifestedbyLinenItemReportData.Dispose();
                dsManifested.Dispose();
            }

            //double totalNetWt = 0;
            //double totalQty = 0;

            //DataTable dtManifestedbyLinenItemReportData = new DataTable();
            //DataSet dsManifested = new DataSet();
            //try
            //{
            //    this.GenerateDatatableToSendItToReport(dtManifestedbyLinenItemReportData);

            //    this.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);

            //    if (this.linenItemID > 0)
            //    {
            //        foreach (DataRow dtRow in dtManifestedbyLinenItem.Rows)
            //        {
            //            // Get Outoing Clean number for manifest
            //            string outgoingCleanNumber = Convert.ToString(dtRow["OutgoingCleanNumber"]);

            //            List<Entities.vwAllCartsContainingACertainItem> objOutgoingCleanLinenItems =
            //                new List<Entities.vwAllCartsContainingACertainItem>();

            //            //}
            //            // Get  Outoing Clean items
            //            objOutgoingCleanLinenItems =
            //                BL.OutgoingClean.vwAllCartsContainingACertainItemSelect(
            //                outgoingCleanNumber, this.linenItemID);

            //            DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

            //            foreach (DataRow row in dtLinenItems.Rows)
            //            {
            //                // Check if selected item exists in outgoingclean linen items table
            //                // If exists add that item to datatable
            //                string amPm = Convert.ToString(dtRow["AmPm"]);
            //                string dateTime = Convert.ToString(dtRow["DateTime"]);
            //                string newDateTime = string.Empty;

            //                if (amPm == "PM")
            //                {
            //                    int hrs = Convert.ToDateTime(dateTime).Hour;
            //                    int mins = Convert.ToDateTime(dateTime).Minute;

            //                    string minutes = "00";

            //                    string newMins = string.Empty;

            //                    if (mins == 0)
            //                    {
            //                        newMins = minutes;
            //                    }
            //                    else
            //                    {
            //                        newMins = Convert.ToString(mins);
            //                    }

            //                    if (hrs < 12)
            //                    {
            //                        newDateTime = Convert.ToString(
            //                            Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd") + " " +
            //                            (hrs + 12) + ":" + newMins);
            //                    }
            //                    else
            //                    {
            //                        newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
            //                    }
            //                }
            //                else
            //                {
            //                    newDateTime = Convert.ToString(Convert.ToDateTime(dateTime).ToString("yyyy/MM/dd HH:mm"));
            //                }

            //                DataRow dRow = dtManifestedbyLinenItemReportData.NewRow();

            //                dRow["ManifestNumber"] = dtRow["ManifestNumber"];
            //                dRow["DeliveryDateTime"] = newDateTime;
            //                dRow["CartID"] = dtRow["CartID"];
            //                dRow["LinenItemID"] = row["LinenItemID"];
            //                dRow["Name"] = row["Name"];


            //                if (Convert.ToBoolean(row["IsSingleItem"]))
            //                {
            //                    dRow["NetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);

            //                    totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(row["NetWeight"]));
            //                }
            //                else
            //                {
            //                    dRow["NetWeight"] = "Combined";
            //                }

            //                int existingQty = 0;

            //                if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
            //                {
            //                    existingQty = Convert.ToInt32(dRow["Quantity"]);
            //                }

            //                int qty = 0;

            //                if (!string.IsNullOrEmpty(Convert.ToString(row["Quanity"])))
            //                {
            //                    qty = Convert.ToInt32(row["Quanity"]);
            //                }

            //                dRow["Quantity"] = existingQty + qty;

            //                totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

            //                decimal avgClPcWt = 0;

            //                if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
            //                {
            //                    avgClPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
            //                    dRow["AvgCleanPCWeight"] = avgClPcWt;
            //                }

            //                //Modified by Ravi K on 19th Nov 2013 to Display zero for Calculated Net wt. and 
            //                //PercentDifference when the Billing method is by Weight.
            //                if (Convert.ToInt32(row["BillingMethod"]) != 0)
            //                {

            //                    dRow["CalculatedNetWt"] = Math.Round((qty * avgClPcWt), 1);
            //                    decimal netWt = Convert.ToDecimal(row["NetWeight"]);

            //                    decimal percentage = 0;

            //                    if (netWt != 0)
            //                    {
            //                        //reversed the calculation formula as per the concern raised on the c
            //                        //concern of the percent difference in Line Item Report by ravi K on 
            //                        //8th Jan 2014.
            //                        percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
            //                    }

            //                    dRow["PercentDifference"] = Math.Round(percentage, 1);
            //                }
            //                else
            //                {
            //                    dRow["CalculatedNetWt"] = 0;
            //                    dRow["PercentDifference"] = 0;

            //                }
            //                dtManifestedbyLinenItemReportData.Rows.Add(dRow);

            //                break;
            //            }
            //        }


            //        // Generate dataset to send to report
            //        DataView dvSort = dtManifestedbyLinenItemReportData.DefaultView;
            //        dvSort.Sort = "DeliveryDateTime Desc";
            //        dtManifestedbyLinenItemReportData = dvSort.ToTable();

            //        dsManifested.Tables.Add(dtManifestedbyLinenItemReportData);

            //        if (dtManifestedbyLinenItemReportData.Rows.Count > 0)
            //        {
            //            // Call report viewer form
            //            //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013                
            //            this.OpenReportViewer(Enums.ReportNameEnum.ProductionbyLinenItem, dsManifested, totalNetWt, totalQty);
            //        }
            //        else
            //        {
            //            MessageBox.Show("No records to display");
            //        }
            //    }
            //    else
            //    {
            //        Classes.Common.ConfirmMessageOK("Please Select Linen Item");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
            //finally
            //{
            //    dtManifestedbyLinenItemReportData.Dispose();
            //    dsManifested.Dispose();
            //}

        }

        /// <summary>
        /// written by: Ravi K      Date: 21st Nov 2013
        /// Remarks: this functionality fetches the DM data pertaining to the 
        ///          Linen Item Category.
        /// </summary>
        /// <returns></returns>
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
                this.totalAvgCleanPcWt = 0;
                //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                //is selected in the linen items filter.
                //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                this.GenerateDatatableToSendItToReport(dtManifestedbyLinenCategoryReportData);

                foreach (DataRow dtRow in dtManifestedDetails.Rows)
                {

                    //string DateOfOperation = Convert.ToString(dtRow["DateTime"]);

                    //DateTime dtOfOperation = Convert.ToDateTime(DateOfOperation);

                    //if (dtOfOperation < new DateTime(2024, 1, 1) && Convert.ToBoolean(dtRow["IsTinyWt"]))
                    //{
                    //        dtRow.Delete();
                    //}
                    //else
                    //{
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




                        //if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                        //{
                        //if (Convert.ToString(dtRow["CartID"]) == "-1" || Convert.ToString(dtRow["CartID"]) == "-2" || Convert.ToString(dtRow["CartID"]) == "-3" || Convert.ToString(dtRow["CartID"]) == "-4" || Convert.ToString(dtRow["CartID"]) == "-5")
                        //{
                        //    if (Convert.ToBoolean(dtRow["IsTinyWt"]))
                        //    {

                        //    }
                        //    else
                        //    {
                        if (this.GetDecimalFromDataRow(dtRow, "NetWeight") <= 0)
                        {
                            if (this.GetStringFromDataRow(dtRow, "CartID") == "-1" || this.GetStringFromDataRow(dtRow, "CartID") == "-2" || this.GetStringFromDataRow(dtRow, "CartID") == "-3" || this.GetStringFromDataRow(dtRow, "CartID") == "-4" || this.GetStringFromDataRow(dtRow, "CartID") == "-5")
                            {
                                //dtRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["GrossWeight"]), 0);

                                //dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                                //totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                            }


                        }
                        else
                        {
                            if (this.GetbooleanFromDataRow(dtRow, "IsTinyWt"))
                            {
                                dRow["NetWeight"] = Math.Round(this.GetDecimalFromDataRow(dtRow, "NetWeight"), 0);

                                totalNetWt = totalNetWt + Convert.ToDouble(this.GetDecimalFromDataRow(dtRow, "NetWeight"));
                            }
                            else
                            {
                                dRow["NetWeight"] = Math.Round(this.GetDecimalFromDataRow(dtRow, "NetWeight"), 0);

                                totalNetWt = totalNetWt + Convert.ToDouble(this.GetDecimalFromDataRow(dtRow, "NetWeight"));


                            }
                        }

                        //        }

                        //    }
                        ////}
                        //else
                        //{

                        //    if (Convert.ToBoolean(dtRow["IsTinyWt"]))
                        //    {

                        //    }
                        //    else
                        //    {
                        //        dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                        //        totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));

                        //    }
                        //}



                        int existingQty = 0;

                        if (!string.IsNullOrEmpty(this.GetStringFromDataRow(dRow, "Quantity")))
                        {
                            existingQty = this.GetIntFromDataRow(dRow, "Quantity");
                        }

                        int qty = 0;

                        if (!string.IsNullOrEmpty(this.GetStringFromDataRow(dtRow, "Quanity")))
                        {
                            qty = this.GetIntFromDataRow(dtRow, "Quanity");
                        }

                        dRow["Quantity"] = existingQty + qty;

                        totalQty = totalQty + this.GetDoubleFromDataRow(dtRow, "Quanity");

                        decimal avgClPcWt = 0;

                        if (!string.IsNullOrEmpty(this.GetStringFromDataRow(dtRow, "AvgCleanPcWeight")))
                        {
                            avgClPcWt = this.GetDecimalFromDataRow(dtRow, "AvgCleanPcWeight");
                            this.totalAvgCleanPcWt = this.totalAvgCleanPcWt + avgClPcWt;
                        }

                        //Modified by Ravi K on 19th Nov 2013 to Display zero for Calculated Net wt. and 
                        //PercentDifference when the Billing method is by Weight.
                        if (this.GetIntFromDataRow(dtRow, "BillingMethod") != 0)
                        {

                            dRow["CalculatedNetWt"] = Math.Round((qty * avgClPcWt), 1);
                            decimal netWt = GetDecimalFromDataRow(dtRow, "NetWeight");

                            decimal percentage = 0;

                            if (netWt != 0)
                            {
                                //reversed the calculation formula as per the concern raised on the c
                                //concern of the percent difference in Line Item Report by ravi K on 
                                //8th Jan 2014.
                                if (qty == 0 || avgClPcWt == 0)
                                {
                                    percentage = 0;
                                }
                                else
                                {
                                    percentage = Math.Round(((netWt / (qty * avgClPcWt)) - 1) * 100, 1);
                                }

                            }

                            dRow["PercentDifference"] = Math.Round(percentage, 1);
                        }
                        else
                        {
                            dRow["CalculatedNetWt"] = 0;
                            dRow["PercentDifference"] = 0;

                        }
                        dtManifestedbyLinenCategoryReportData.Rows.Add(dRow);
                    //}
                   
                }


                //dtManifestedDetails.AcceptChanges();



                //double totalNetWt = 0;
                //double totalQty = 0;
                //this.totalAvgCleanPcWt = 0;
                ////Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                ////is selected in the linen items filter.
                ////Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                //this.GenerateDatatableToSendItToReport(dtManifestedbyLinenCategoryReportData);

                //List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
                //objLinenItem = BL.LinenItem.LinenItemSelectForCustomerDivisionCategory(
                //         customerID, this.customerDivisionID, this.linenItemCategoryID, this.linenItemStatus);

                //for (int comboIndex = 0; comboIndex < objLinenItem.Count; comboIndex++)
                //{

                //    //if (comboIndex > 0)
                //    //{

                //    this.linenItemID = Convert.ToInt32(objLinenItem[comboIndex].ID);

                //    foreach (DataRow dtRow in dtManifestedDetails.Rows)
                //    {
                //        // Get Outoing Clean number for manifest
                //        string outgoingCleanNumber = Convert.ToString(dtRow["OutgoingCleanNumber"]);

                //        List<Entities.vwAllCartsContainingACertainItem> objOutgoingCleanLinenItems =
                //            new List<Entities.vwAllCartsContainingACertainItem>();

                //        //}
                //        // Get  Outoing Clean items
                //        objOutgoingCleanLinenItems =
                //            BL.OutgoingClean.vwAllCartsContainingACertainItemSelect(
                //            outgoingCleanNumber, this.linenItemID);

                //        DataTable dtLinenItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItems);

                //        foreach (DataRow row in dtLinenItems.Rows)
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

                //            DataRow dRow = dtManifestedbyLinenCategoryReportData.NewRow();

                //            dRow["CustomerID"] = dtRow["CustomerID"];
                //            dRow["CustomerName"] = dtRow["DeliverToName"];
                //            dRow["DivisionID"] = dtRow["CustomerDivisionID"];
                //            dRow["CustomerDivision"] = dtRow["Division"];
                //            dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                //            dRow["LinenCategoryID"] = row["LinenItemCategoryID"];
                //            dRow["LinenCategory"] = row["LinenItemCategory"];
                //            dRow["LinenItemID"] = row["LinenItemID"];
                //            dRow["Linen"] = row["Name"];
                //            dRow["DeliveryDateTime"] = newDateTime;
                //            dRow["CartID"] = dtRow["CartID"];

                //            if (Convert.ToBoolean(row["IsSingleItem"]))
                //            {
                //                dRow["NetWeight"] = Math.Round(Convert.ToDecimal(row["NetWeight"]), 0);

                //                totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(row["NetWeight"]));
                //            }
                //            else
                //            {
                //                dRow["NetWeight"] = "Combined";
                //            }

                //            int existingQty = 0;

                //            if (!string.IsNullOrEmpty(Convert.ToString(dRow["Quantity"])))
                //            {
                //                existingQty = Convert.ToInt32(dRow["Quantity"]);
                //            }

                //            int qty = 0;

                //            if (!string.IsNullOrEmpty(Convert.ToString(row["Quanity"])))
                //            {
                //                qty = Convert.ToInt32(row["Quanity"]);
                //            }

                //            dRow["Quantity"] = existingQty + qty;

                //            totalQty = totalQty + Convert.ToDouble(row["Quanity"]);

                //            decimal avgClPcWt = 0;

                //            if (!string.IsNullOrEmpty(Convert.ToString(row["AvgCleanPcWeight"])))
                //            {
                //                avgClPcWt = Convert.ToDecimal(row["AvgCleanPcWeight"]);
                //                this.totalAvgCleanPcWt = this.totalAvgCleanPcWt + avgClPcWt;
                //            }

                //            //Modified by Ravi K on 19th Nov 2013 to Display zero for Calculated Net wt. and 
                //            //PercentDifference when the Billing method is by Weight.
                //            if (Convert.ToInt32(row["BillingMethod"]) != 0)
                //            {

                //                dRow["CalculatedNetWt"] = Math.Round((qty * avgClPcWt), 1);
                //                decimal netWt = Convert.ToDecimal(row["NetWeight"]);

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
                //            dtManifestedbyLinenCategoryReportData.Rows.Add(dRow);
                //            break;
                //        }
                //    }
                //    //}
                //}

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
                    DataView dvFilter = dtManifestedbyLinenCategoryReportData.DefaultView;
                    dvFilter.RowFilter = "NetWeight <> 'Combined'";
                    dtManifestedbyLinenCategoryReportData = dvFilter.ToTable();

                    totalNetWt = 0;
                    totalQty = 0;
                    int qty = 0;
                    DataTable dsTemp = dtManifestedbyLinenCategoryReportData;

                    //dsTemp.Select(" NetWeight <> 'Combined'");
                    //dsTemp.AcceptChanges();

                    for (int i = dsTemp.Rows.Count - 1; i >= 0; i--)
                    {
                        DataRow dr = dsTemp.Rows[i];
                        if (Convert.ToInt32(dr["NetWeight"]) < Convert.ToInt32(thresholdweight.Trim()))
                            dr.Delete();
                        else
                        {

                            dr["NetWeight"] = Math.Round(Convert.ToDecimal(dr["NetWeight"]), 0);

                            totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dr["NetWeight"]));

                            if (!string.IsNullOrEmpty(Convert.ToString(dr["Quantity"])))
                            {
                                qty = Convert.ToInt32(dr["Quantity"]);
                            }

                            totalQty = totalQty + qty;
                        }
                    }

                    dsTemp.AcceptChanges();
                    dsManifested.Tables.Add(dsTemp);
                }
                else
                    //end
                    dsManifested.Tables.Add(dtManifestedbyLinenCategoryReportData);

                if (dtManifestedbyLinenCategoryReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include ProductionbyLinenCategory.
                    this.OpenReportViewer(this.reportName, dsManifested, totalNetWt, totalQty);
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


        /// <summary>
        /// written by: Ravi K      Date: 21st Nov 2013
        /// Remarks: this functionality fetches the DM data pertaining to the 
        ///          Linen Item Category.
        /// </summary>
        /// <returns></returns>
        private void FetchNewLinenData(DataTable dtNewLinen)
        {
            DataTable dtNewLinenReportData = new DataTable();
            DataSet dsNewLinens = new DataSet();

            try
            {
                //if (cboDivision.SelectedIndex > 0)
                //{
                //    if (cmbDiscardsType.SelectedIndex > 0)
                //    {
                double totalNetWt = 0;
                double totalQty = 0;
                this.totalAvgCleanPcWt = 0;
                //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                //is selected in the linen items filter.
                //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                this.GenerateDatatableToSendItToReportForDiscards(dtNewLinenReportData);

                foreach (DataRow dtRow in dtNewLinen.Rows)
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
                    dRow["DeliveryDateTime"] = Convert.ToString(Convert.ToDateTime(dateTime).ToString("MM/dd/yyyy"));
                    dRow["CartID"] = dtRow["CartID"];
                    dRow["PhysicalCountEntryMode"] = dtRow["PhysicalCountEntryMode"];

                    //if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                    //{
                    dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                    totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    //}
                    //else
                    //{
                    //    dRow["NetWeight"] = "Combined";
                    //}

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
                    dtNewLinenReportData.Rows.Add(dRow);
                }

                // Generate dataset to send to report
                DataView dvSort = dtNewLinenReportData.DefaultView;
                dvSort.Sort = "DeliveryDateTime DESC";
                dtNewLinenReportData = dvSort.ToTable();

                dsNewLinens.Tables.Add(dtNewLinenReportData);

                if (dtNewLinenReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include ProductionbyLinenCategory.
                    this.OpenReportViewer((ReportNameEnum)Enum.Parse(typeof(ReportNameEnum), cboLinenType.GetItemText(cboLinenType.SelectedItem).ToString().Replace(" ", "") + "Report", true), dsNewLinens, totalNetWt, totalQty);

                    // this.OpenReportViewer(this.reportName, dsNewLinens, totalNetWt, totalQty);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No records to display");
                }
                //    }
                //    else
                //    {
                //        Classes.Common.ConfirmMessageOK("Please Select Discards Type");
                //    }
                //}
                //else
                //{
                //    Classes.Common.ConfirmMessageOK("Please Select Linen Division");
                //}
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
        /// <summary>
        /// written by: Ravi K      Date: 21st Nov 2013
        /// Remarks: this functionality fetches the DM data pertaining to the 
        ///          Linen Item Category.
        /// </summary>
        /// <returns></returns>
        private void FetchDiscardsData(DataTable dtDiscards)
        {
            DataTable dtDiscardReportData = new DataTable();
            DataSet dsDiscards = new DataSet();

            try
            {
                //if (cboDivision.SelectedIndex > 0)
                //{
                //    if (cmbDiscardsType.SelectedIndex > 0)
                //    {
                double totalNetWt = 0;
                double totalQty = 0;
                this.totalAvgCleanPcWt = 0;
                //Added by Ravi k on 19th Nov 2013 to Fetch the Report Data when all Linen items 
                //is selected in the linen items filter.
                //Implemented for loop for Linen Combo and an if for Capturing LinenItem Id

                this.GenerateDatatableToSendItToReportForDiscards(dtDiscardReportData);

                foreach (DataRow dtRow in dtDiscards.Rows)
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

                    DataRow dRow = dtDiscardReportData.NewRow();

                    dRow["CustomerID"] = dtRow["CustomerID"];
                    dRow["CustomerName"] = dtRow["DeliverToName"];
                    dRow["DivisionID"] = dtRow["CustomerDivisionID"];
                    dRow["CustomerDivision"] = dtRow["Division"];
                    dRow["ManifestNumber"] = dtRow["ManifestNumber"];
                    dRow["LinenCategoryID"] = dtRow["LinenItemCategoryID"];
                    dRow["LinenCategory"] = dtRow["LinenItemCategory"];
                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["Linen"] = dtRow["Name"];
                    dRow["DeliveryDateTime"] = Convert.ToString(Convert.ToDateTime(dateTime).ToString("MM/dd/yyyy"));
                    dRow["CartID"] = dtRow["CartID"];
                    dRow["PhysicalCountEntryMode"] = dtRow["PhysicalCountEntryMode"];

                    //if (Convert.ToBoolean(dtRow["IsSingleItem"]))
                    //{
                    dRow["NetWeight"] = Math.Round(Convert.ToDecimal(dtRow["NetWeight"]), 0);

                    totalNetWt = totalNetWt + Convert.ToDouble(Convert.ToDecimal(dtRow["NetWeight"]));
                    //}
                    //else
                    //{
                    //    dRow["NetWeight"] = "Combined";
                    //}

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
                    dtDiscardReportData.Rows.Add(dRow);
                }

                // Generate dataset to send to report
                DataView dvSort = dtDiscardReportData.DefaultView;
                dvSort.Sort = "DeliveryDateTime DESC";
                dtDiscardReportData = dvSort.ToTable();

                dsDiscards.Tables.Add(dtDiscardReportData);

                if (dtDiscardReportData.Rows.Count > 0)
                {
                    // Call report viewer form
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include ProductionbyLinenCategory.
                    this.OpenReportViewer(this.reportName, dsDiscards, totalNetWt, totalQty);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No records to display");
                }
                //    }
                //    else
                //    {
                //        Classes.Common.ConfirmMessageOK("Please Select Discards Type");
                //    }
                //}
                //else
                //{
                //    Classes.Common.ConfirmMessageOK("Please Select Linen Division");
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                dtDiscardReportData.Dispose();
                dsDiscards.Dispose();
            }
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By : Ravi K        Date : 14th May 2013
        /// Mod Reason  : Added a ReportName parameter to avoid application after 
        ///               Printing the Report.
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        /// <param name="totalNetWt">Data to display in report</param>
        /// <param name="totalQty">Data to display in report</param>      
        private void OpenReportViewer(Enums.ReportNameEnum objRptName
            , DataSet dsReportDataset, double totalNetWt, double totalQty)
        {

            //Added try catch block for testing

            //try
            //{
                Forms.ReportViewerForm objReportViewerForm = new Forms.ReportViewerForm(0);
                objReportViewerForm.ReportName = objRptName;
                //written by Ravi K on 3rd Jan 2014 to differentiate the functionality for 
                //the various reports.

                //Added by Umesh Waghmare on 25/01/2023 
                objReportViewerForm.CustomerID = this.customerID;
                objReportViewerForm.DivisionID = this.customerDivisionID;
                switch (this.reportName)
                {
                    case ReportNameEnum.KeyItemsEvaluator:
                        objReportViewerForm.DsReportData = dsReportDataset;
                        break;
                    case ReportNameEnum.AbusedDiscardsReport:
                    case ReportNameEnum.WearOutDiscardsReport:
                    case ReportNameEnum.NewLinenReport:
                    case ReportNameEnum.ProductionbyLinenCategory:
                    case ReportNameEnum.ProductionbyLinenItem:

                        //Added by Umesh for testing the reort summary data


                        DataTable dtReportData = new DataTable();
                        dtReportData = dsReportDataset.Tables[0];
                        dtReportData.Columns.Add("Color");
                        dtReportData.Columns.Add("ColorHexValue");
                        dtReportData.Columns.Add("LinenItemTypeId");
                        string colorvisual = string.Empty;
                        foreach (DataRow dtRow in dtReportData.Rows)
                        {
                            
                                dtRow["LinenItemTypeId"] = cboLinenType.SelectedValue;


                            string color = getColorFromCartId(Convert.ToInt32(dtRow["CartId"].ToString()));
                            if (color == "")
                            {
                                 colorvisual = "Black";
                                 dtRow["Color"] = "White";
                                 dtRow["ColorHexValue"] = "#FFFFFF";
                            }
                            else
                            {
                                dtRow["Color"] = color;
                                colorvisual = getColorVisualFromCartId(Convert.ToInt32(dtRow["CartId"].ToString()));
                                 var colorValues = colorvisual.Split(',');
                                 Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                                 string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                                 dtRow["ColorHexValue"] = "#" + hex;
                            }                   
                        }

                        dsReportDataset.Tables.Remove("Table1");

                        dsReportDataset.Tables.Add(dtReportData);
                        objReportViewerForm.DsReportData = dsReportDataset;
                        break;

                    case ReportNameEnum.TrackedItemsScanActivity:
                        objReportViewerForm.DsReportData = dsReportDataset;
                        break;

                    case ReportNameEnum.TrackedItemsBatchStatus:
                        objReportViewerForm.DsReportData = dsReportDataset;
                        totalQty = dsReportDataset.Tables[0].Rows.Count;
                        break;
                    case ReportNameEnum.TrackedItemsHistory:
                        objReportViewerForm.DsReportData = dsReportDataset;
                        break;

                    default:
                        break;
                }
                //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                objReportViewerForm.ReportParameters = this.GetReportParameters(totalNetWt, totalQty);
                //objReportViewerForm.TopMost = true;
                objReportViewerForm.Show();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //    //Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            //}

            
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(double totalNetWt, double totalQty)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", Convert.ToString(this.cboCustomer.Text.Trim())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", Convert.ToString(this.cboDivision.Text.Trim())));
            decimal avgCleanPcWt = 0;
            //changed by Ravi K on 6th Jan 2014 by implementing switch case to differentiate 
            //between the reports by assiging the parameters to be zero when the report is Key Items
            //Evaluator Report.
            switch (this.reportName)
            {

                case ReportNameEnum.ProductionbyLinenCategory:
                     this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

                    if (this.reportName == ReportNameEnum.NewLinenReport)
                    {
                        if (this.cboLinenItemCategory.Text.Trim() == "")
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString("<All>")));
                        else
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }

                    if (this.reportName == ReportNameEnum.WearOutDiscardsReport || this.reportName == ReportNameEnum.AbusedDiscardsReport)
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "PhysicalCountEntryMode", Convert.ToString(this.cmbDiscardsType.Text.Trim())));
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                           "Item", Convert.ToString("<All>")));
                    }
                    else
                    {
                        //added by yogesh gugale 29-June-2019 added the 3 new reports in to the if condition to work like as NewLinenReport
                        if (this.reportName == ReportNameEnum.NewLinenReport || this.reportName == ReportNameEnum.InventoryReport
                            || this.reportName == ReportNameEnum.SoilCountsReport || this.reportName == ReportNameEnum.HypoallergenicReport)
                        {
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                          "Item", Convert.ToString("<All>")));
                        }
                        else
                        {
                            //Added by Umesh
                            if (this.reportName == ReportNameEnum.ProductionbyLinenCategory || this.reportName == ReportNameEnum.ProductionbyLinenItem)
                            {
                                if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
                                {
                                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                 "Item", Convert.ToString("<All>")));
                                }
                                else
                                {
                                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                        "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                                }

                            }
                            //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            //    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                        }
                    }

                   


                    avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(
                    this.customerID, this.linenItemID);

                    //written by Ravi K on 3rd Dec 2013 to display the total of the average clean pc wt.
                    //Added Conversion related changes to display the avg. Clean pc wt. with 3 decimals in Linen Report
                    //by ravi K on 30th Dec 2013.
                    if (avgCleanPcWt != 0)
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(avgCleanPcWt), 3))));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(totalAvgCleanPcWt), 3))));
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalNetWt", Convert.ToString(totalNetWt)));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(totalQty)));
                    string plantName = "";
                    if (cboPlant.SelectedIndex == 0)
                    {
                        plantName = "<All>";
                    }
                    else if (cboPlant.SelectedIndex == 1)
                    {
                        plantName = "Plant 2";
                    }
                    else if (cboPlant.SelectedIndex == 2)
                    {
                        plantName = "Plant 3";
                    }
                    else
                    {
                        plantName = "<All>";
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                     "PlantName", plantName));
                    break;
                case ReportNameEnum.ProductionbyLinenItem:
                //case ReportNameEnum.ProductionbyLinenCategory:
                case ReportNameEnum.AbusedDiscardsReport:
                case ReportNameEnum.WearOutDiscardsReport:
                case ReportNameEnum.NewLinenReport:
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

                    if (this.reportName == ReportNameEnum.NewLinenReport)
                    {
                        if (this.cboLinenItemCategory.Text.Trim() == "")
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString("<All>")));
                        else
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }

                    if (this.reportName == ReportNameEnum.WearOutDiscardsReport || this.reportName == ReportNameEnum.AbusedDiscardsReport)
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "PhysicalCountEntryMode", Convert.ToString(this.cmbDiscardsType.Text.Trim())));
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                           "Item", Convert.ToString("<All>")));
                    }
                    else
                    {
                        //added by yogesh gugale 29-June-2019 added the 3 new reports in to the if condition to work like as NewLinenReport
                        if (this.reportName == ReportNameEnum.NewLinenReport || this.reportName == ReportNameEnum.InventoryReport
                            || this.reportName == ReportNameEnum.SoilCountsReport || this.reportName == ReportNameEnum.HypoallergenicReport)
                        {
                            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                          "Item", Convert.ToString("<All>")));
                        }
                        else
                        {
                            //Added by Umesh
                            if (this.reportName == ReportNameEnum.ProductionbyLinenCategory || this.reportName == ReportNameEnum.ProductionbyLinenItem)
                            {
                                if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
                                {
                                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                 "Item", Convert.ToString("<All>")));
                                }
                                else
                                {
                                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                        "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                                }

                            }
                            //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            //    "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                        }
                    }

                   


                    avgCleanPcWt = BL.LinenItemsExpected.GetAvgClPCWeight(
                    this.customerID, this.linenItemID);

                    //written by Ravi K on 3rd Dec 2013 to display the total of the average clean pc wt.
                    //Added Conversion related changes to display the avg. Clean pc wt. with 3 decimals in Linen Report
                    //by ravi K on 30th Dec 2013.
                    if (avgCleanPcWt != 0)
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(avgCleanPcWt), 3))));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "AvgCleanPcWt", Convert.ToString(Decimal.Round(Convert.ToDecimal(totalAvgCleanPcWt), 3))));
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalNetWt", Convert.ToString(totalNetWt)));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(totalQty)));

                    break;

                case ReportNameEnum.KeyItemsEvaluator:
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "Category", Convert.ToString(0)));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "Item", Convert.ToString(0)));

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "AvgCleanPcWt", Convert.ToString(0)));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalNetWt", Convert.ToString(0)));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(0)));
                    break;

                //Written by Ravi K on 31st Jan 2014 to generate the report for scan activity.
                case ReportNameEnum.TrackedItemsScanActivity:
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy"))));

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    //Added by Ravi K on 31st Jan 2014 to avoid the Error for the missing parameter.
                    if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString("<ALL>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(totalQty)));

                    //Added by Ravi K on 3rd Apr 2014 to display the Intention\Functional Screen from which the
                    //Tracking item was scanned.
                    if (Convert.ToInt32(this.cboIntention.SelectedValue) == 0)
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Intention", Convert.ToString("<ALL>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Intention", Convert.ToString(this.cboIntention.Text.Trim())));
                    }
                    break;

                //Added by Ravi K on 14th May 2014 to generate the report for Tracked Items Batch Status.
                case ReportNameEnum.TrackedItemsBatchStatus:
                    //Added by Ravi K on 20th May 2014 to Display the From and To Dates along with Timing.
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy HH:mm"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy HH:mm"))));

                    if (string.IsNullOrWhiteSpace(this.cboLinenItemCategory.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString("<All>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }

                    if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString("<ALL>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(totalQty)));
                    break;

                //Added by Ravi K on 22nd May 2014 to generate the report for Tracked Items History.
                case ReportNameEnum.TrackedItemsHistory:
                    //Added by Ravi K on 20th May 2014 to Display the From and To Dates along with Timing.
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", Convert.ToString(this.fromDate.ToString("MM/dd/yyyy HH:mm"))));
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "ToDate", Convert.ToString(this.toDate.ToString("MM/dd/yyyy HH:mm"))));

                    if (string.IsNullOrWhiteSpace(this.cboLinenItemCategory.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString("<All>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Category", Convert.ToString(this.cboLinenItemCategory.Text.Trim())));
                    }

                    if (string.IsNullOrWhiteSpace(this.cboLinenItem.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString("<ALL>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "Item", Convert.ToString(this.cboLinenItem.Text.Trim())));
                    }

                    if (string.IsNullOrWhiteSpace(this.cboTrackingNumber.Text))
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "TrackingNumber", Convert.ToString("<ALL>")));
                    }
                    else
                    {
                        this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                            "TrackingNumber", Convert.ToString(this.cboTrackingNumber.Text.Trim().ToUpper())));
                    }

                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TotalQty", Convert.ToString(0)));
                    break;

                default:
                    break;
            }
            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Created by: Ravi K          Date: 3rd Jan 2014
        /// Remarks: Fetches the data to the datatable for the Key Items Eavluator Report.
        /// </summary>
        private void FetchKeyItemsReportData()
        {
            DataTable dtKeyItemsData = this.GetKeyItemsData();
            DataSet dsKeyItems = new DataSet();

            //DataView dvKeyItemsSort = dtKeyItemsData.DefaultView;

            dsKeyItems.Tables.Add(dtKeyItemsData);

            if (dsKeyItems.Tables[0].Rows.Count > 0)
            {
                this.OpenReportViewer(ReportNameEnum.KeyItemsEvaluator, dsKeyItems, 0, 0);
            }
            else
            {
                Classes.Common.ConfirmMessageOK("No Records to Print");
            }
        }

        private DataTable GetKeyItemsData()
        {
            List<Entities.RptKeyItemsEvaluator> objKeyItems = new List<Entities.RptKeyItemsEvaluator>();

            objKeyItems = BL.LinenItem.GetKeyItemsReportData(this.customerID, this.customerDivisionID, this.fromDate, this.toDate);

            DataTable dtKeyItemsData = Classes.Common.ListToDataTable(objKeyItems);

            return dtKeyItemsData;
        }

        /// <summary>
        /// Created by: Ravi K      Date:30th Jan 2014
        /// remarks: fetches the scan activity report details for the
        ///          scan acvtivity report.
        /// Modified by: Ravi K     Date: 03rd Apr 2014
        /// Remarks: filter the Tracked ITems Data on the basis of the
        /// Intention selected in report settings Form.
        /// </summary>
        private void FetchScanActivityReportData()
        {
            DataTable dtScannedTrackingData = this.GetScannedTrackingItemsData();
            DataSet dsScannedTracking = new DataSet();
            //Written by Ravi K on 3rd Apr 2014 to filter the Tracked ITems Data on the basis of the
            //Intention selected in report settings Form.
            if (Convert.ToInt32(this.cboIntention.SelectedValue) > 0)
            {
                DataView dtView = dtScannedTrackingData.DefaultView;
                dtView.RowFilter = "FunctionalLocationID = (" + Convert.ToInt32(this.cboIntention.SelectedValue) + ")";
                dtView.Sort = "FunctionalLocationID";
                dtScannedTrackingData = dtView.ToTable();
            }
            dsScannedTracking.Tables.Add(dtScannedTrackingData);

            if (dsScannedTracking.Tables[0].Rows.Count > 0)
            {
                this.OpenReportViewer(ReportNameEnum.TrackedItemsScanActivity, dsScannedTracking, 0,
                    Convert.ToInt32(dsScannedTracking.Tables[0].Rows.Count));
            }
            else
            {
                Classes.Common.ConfirmMessageOK("No Records to Print");
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date:30th jan 2014
        /// Remarks: fetches the details fo the scanned Track Items and fills the datatable
        ///          for further references.
        /// </summary>
        /// <returns></returns>
        private DataTable GetScannedTrackingItemsData()
        {
            List<Entities.RptScanActivityTrackingItems> objScanActivityTrackingItems = new List<Entities.RptScanActivityTrackingItems>();

            objScanActivityTrackingItems = Dal.ScannedTrackItemDal.GetScanActivityItems(this.customerID,
                this.customerDivisionID, this.linenItemCategoryID, this.linenItemID, this.fromDate, this.toDate
                , this.functionalLocationID);
            //BL.LinenItem.GetKeyItemsReportData(this.customerID, this.customerDivisionID, this.fromDate, this.toDate);

            DataTable dtScannedTrackingItemsData = Classes.Common.ListToDataTable(objScanActivityTrackingItems);

            return dtScannedTrackingItemsData;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 30th Jan 2014
        /// Remarks: function to set the screen settings for the 
        ///          various reports on the basis of the reportname parameter.
        /// </summary>
        /// <param name="ActiveReportName"></param>
        private void ReportFiltersScreenSettings(ReportNameEnum ActiveReportName)
        {
            this.warninglabel.Visible = false;
            this.lblPlant.Visible = false;
            this.cboPlant.Visible = false;
            
            //Added below switch case by Ravi K on 21st Nov 2013 to differentiate the form Title for the 2 different reports.
            switch (this.reportName)
            {
                case ReportNameEnum.ProductionbyLinenItem:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    this.warninglabel.Visible = true;
                    break;
                case ReportNameEnum.TrackedItemsScanActivity:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    break;

                case ReportNameEnum.AbusedDiscardsReport:
                case ReportNameEnum.WearOutDiscardsReport:
                case ReportNameEnum.NewLinenReport:
                    this.Text = Classes.Common.FormCaption(this.caption + " Clean Shipping - Other Categories");
                    this.lblLinenItem.Visible = false;
                    this.cboLinenItem.Visible = false;
                    this.lblStatus.Visible = false;
                    this.cmbStatus.Visible = false;
                    this.lblIntention.Visible = false;
                    this.cboIntention.Visible = false;
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    break;

                //Added by Yogesh temp basis 19 Sept
                case ReportNameEnum.SelectKeyProductionbyLinenCategory:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");

                    this.lblIntention.Location = new Point(326, 140);
                    this.cboIntention.Location = new Point(399, 136);

                    this.lblStatus.Location = new Point(88, 205);
                    this.cmbStatus.Location = new Point(196, 199);

                    this.lblLinenItem.Visible = false;
                    this.cboLinenItem.Visible = false;
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    this.cboLinenItemCategory.Visible = false;
                    this.customCheckedListBox1.Height = 116;
                    this.customCheckedListBox1.Visible = true;
                    this.lblFromDate.Text = "Date : ";
                    this.lblToDate.Visible = false;
                    this.dtpToDate.Visible = false;

                  
                    break;

                case ReportNameEnum.ProductionbyLinenCategory:
                    this.Text = Classes.Common.FormCaption(this.caption + " Production by Linen Category");

                    //this.lblStatus.Location = new Point(88, 205);
                    //this.cmbStatus.Location = new Point(196, 199);
                    this.lblLinenItem.Visible = false;
                    this.cboLinenItem.Visible = false;
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;

                    this.lblPlant.Visible = true;
                    this.cboPlant.Visible = true;
                    break;
                //Added new case statement for Tracked Items Batch Status by Ravi K on
                //13th May 2014.
                case ReportNameEnum.KeyItemsEvaluator:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                    this.cboLinenItem.Visible = false;
                    this.cboLinenItemCategory.Visible = false;
                    this.cmbStatus.Visible = false;
                    this.lblLinenItem.Visible = false;
                    this.lblLinenItemCategory.Visible = false;
                    this.lblStatus.Visible = false;
                    this.grpOptions.Size = new Size(this.grpOptions.Width, 130);
                    this.grpButtons.Location = new Point(12, 140);
                    this.Size = new Size(590, 230);
                    this.dtpFromDate.Value = DateTime.Now.AddDays(-91);
                    this.btnOK.Enabled = false;
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    break;

                case ReportNameEnum.TrackedItemsBatchStatus:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                    this.cmbStatus.Visible = false;
                    this.lblStatus.Visible = false;
                    this.lblIntention.Visible = false;
                    this.cboIntention.Visible = false;
                    this.grpOptions.Size = new Size(this.grpOptions.Width, 205);
                    this.grpButtons.Location = new Point(12, 220);
                    this.Size = new Size(590, 310);
                    //Added by Ravi K on 19th May 2014 to provide the filters for Time in hours and mins for
                    //Tracked Items Batch Status Report.
                    this.dtpToDate.Location = new Point(146, 51);
                    this.lblToDate.Location = new Point(85, 54);
                    this.cboCustomer.Location = new Point(147, 80);
                    this.lblCustomer.Location = new Point(75, 85);
                    this.cboDivision.Location = new Point(147, 108);
                    this.lblCustomerDivision.Location = new Point(29, 113);
                    this.cboLinenItemCategory.Location = new Point(147, 135);
                    this.lblLinenItemCategory.Location = new Point(19, 141);
                    this.cboLinenItem.Location = new Point(147, 164);
                    this.lblLinenItem.Location = new Point(70, 169);
                    this.lblFromTime.Location = new Point(249, 25);
                    this.lblToTime.Location = new Point(249, 53);
                    this.cboFromTimeHrs.Location = new Point(296, 22);
                    this.cboFromTimeMins.Location = new Point(344, 22);
                    this.cboToTimeHrs.Location = new Point(296, 50);
                    this.cboToTimeMins.Location = new Point(344, 50);
                    this.lblToTime.Visible = true;
                    this.lblFromTime.Visible = true;
                    this.cboFromTimeHrs.Visible = true;
                    this.cboFromTimeMins.Visible = true;
                    this.cboToTimeHrs.Visible = true;
                    this.cboToTimeMins.Visible = true;
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    break;

                case ReportNameEnum.TrackedItemsHistory:
                    this.Text = Classes.Common.FormCaption(this.caption + " Report Settings");
                    this.lblTrackingNumber.Visible = true;
                    this.cboTrackingNumber.Visible = true;
                    this.lblStatus.Visible = false;
                    this.cmbStatus.Visible = false;
                    this.lblIntention.Visible = false;
                    this.cboIntention.Visible = false;
                    //Added by Ravi K on 23rd May 2014
                    this.grpOptions.Size = new Size(this.grpOptions.Width, 120);
                    this.grpButtons.Location = new Point(12, 135);
                    this.Size = new Size(590, 230);
                    //Added by Ravi K on 19th May 2014 to provide the filters for Time in hours and mins for
                    //Tracked Items Batch Status Report.
                    this.dtpToDate.Location = new Point(146, 51);
                    this.lblToDate.Location = new Point(85, 54);
                    //this.cboCustomer.Location = new Point(147, 80);
                    //this.lblCustomer.Location = new Point(75, 82);
                    //this.cboDivision.Location = new Point(147, 108);
                    //this.lblCustomerDivision.Location = new Point(29, 107);
                    //this.cboLinenItemCategory.Location = new Point(147, 135);
                    //this.lblLinenItemCategory.Location = new Point(19, 136);
                    //this.cboLinenItem.Location = new Point(147, 161);
                    //this.lblLinenItem.Location = new Point(70, 165);
                    this.cboCustomer.Visible = false;
                    this.lblCustomer.Visible = false;
                    this.cboDivision.Visible = false;
                    this.lblCustomerDivision.Visible = false;
                    this.cboLinenItemCategory.Visible = false;
                    this.lblLinenItemCategory.Visible = false;
                    this.cboLinenItem.Visible = false;
                    this.lblLinenItem.Visible = false;
                    this.lblFromTime.Location = new Point(249, 25);
                    this.lblToTime.Location = new Point(249, 53);
                    this.cboFromTimeHrs.Location = new Point(296, 22);
                    this.cboFromTimeMins.Location = new Point(344, 22);
                    this.cboToTimeHrs.Location = new Point(296, 50);
                    this.cboToTimeMins.Location = new Point(344, 50);
                    this.lblToTime.Visible = true;
                    this.lblFromTime.Visible = true;
                    this.cboFromTimeHrs.Visible = true;
                    this.cboFromTimeMins.Visible = true;
                    this.cboToTimeHrs.Visible = true;
                    this.cboToTimeMins.Visible = true;
                    this.lblTrackingNumber.Location = new Point(75, 82);
                    this.cboTrackingNumber.Location = new Point(147, 80);
                    this.cboFromTimeHrs.SelectedIndex = 0;
                    this.cboFromTimeMins.SelectedIndex = 0;
                    this.cboToTimeHrs.SelectedIndex = 0;
                    this.cboToTimeMins.SelectedIndex = 0;
                    BL.Customer.FillTrackingNumbers(this.cboTrackingNumber, true, Enums.SelectAllEnum.Select, boLinenItem);
                    this.btnOK.Focus();
                    this.lblDiscardsType.Visible = false;
                    this.cmbDiscardsType.Visible = false;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Written by: Ravi K  Date: 19th Nov 2013
        /// Remarks: Fills the Packing Type Drop down 
        ///          from the enumerator.
        /// </summary>
        private void FillFunctionalLocation()
        {
            BL.Customer.FillPackingTypeList(this.cboIntention,
                 true, SelectAllEnum.All, typeof(Enums.CustomerSelectionCallEnum));

            //for (int i = 0; i < this.cboIntention.Items.Count; i++)
            //{
            //    // Get the DataRowView object associated with the item
            //    DataRowView rowView = (DataRowView)this.cboIntention.Items[i];

            //    // Access the value of the "IncomingSoilNumber" column
            //    string originalText = rowView["FunctionalLocation"].ToString();

            //    if (originalText == "CleanShipping")
            //    {
            //        string modifiedText = "Clean Shipping";

            //        // Update the item with the modified text
            //        this.cboIntention.Items[i] = modifiedText;
            //    }
            //    else if (originalText == "SoilReceiving")
            //    {
            //        string modifiedText = "Soil Receiving";

            //        // Update the item with the modified text
            //        this.cboIntention.Items[i] = modifiedText;
            //    }
               
            //}

            //Added by Yogesh temp basis 19 Sept added the report enum
            if (this.reportName == ReportNameEnum.ProductionbyLinenItem || this.reportName == ReportNameEnum.ProductionbyLinenCategory || this.reportName == ReportNameEnum.SelectKeyProductionbyLinenCategory)
                cboIntention.SelectedIndex = 2;





            //            foreach (var item in cboIntention.Items)
            //{
            //    // Check if the item's value is "SoilReceiving"
            //    if (item.ToString() == "SoilReceiving")
            //    {
            //        // Update its displayed text
            //        int index = cboIntention.Items.IndexOf(item);
            //        cboIntention.Items[index] = new ListItem("Soil Receiving", "SoilReceiving");
            //        break; // If "SoilReceiving" is unique, you can break out of the loop after the update
            //    }
            //}


        }

        /// <summary>
        /// Created by: Ravi K      Date: 14th May 2014
        /// Remarks: Fetched the TI batch Status Data to fill the datatable and
        ///          pass it to the report viewer.
        /// </summary>
        private void FetchTrackedItemBatchStatusReportData()
        {
            DataTable dtScannedTrackedBatchData = this.GetScannedTrackedItemsBatchStatusData();
            DataSet dsScannedTrackedBatchData = new DataSet();

            dsScannedTrackedBatchData.Tables.Add(dtScannedTrackedBatchData);

            if (dsScannedTrackedBatchData.Tables[0].Rows.Count > 0)
            {
                this.OpenReportViewer(ReportNameEnum.TrackedItemsBatchStatus, dsScannedTrackedBatchData, 0,
                    Convert.ToInt32(dsScannedTrackedBatchData.Tables[0].Rows.Count));
            }
            else
            {
                Classes.Common.ConfirmMessageOK("No Records to Print");
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 14th May 2014
        /// Remarks: Fetches the TI batch Status Data.
        /// </summary>
        /// <returns></returns>
        private DataTable GetScannedTrackedItemsBatchStatusData()
        {
            List<Entities.TrackedItemsBatchStatusReport> objScannedTrackedItemsBatchReport = new List<Entities.TrackedItemsBatchStatusReport>();

            objScannedTrackedItemsBatchReport = Dal.ScannedTrackItemDal.GetScannedTrackedItemBatchStatusDetails(this.customerID,
                this.customerDivisionID, this.linenItemID, this.linenItemCategoryID, Convert.ToDateTime(this.fromDate), Convert.ToDateTime(this.toDate));

            DataTable dtScannedTrackedItemsBatchData = Classes.Common.ListToDataTable(objScannedTrackedItemsBatchReport);

            return dtScannedTrackedItemsBatchData;
        }

        /// <summary>
        /// Created by: Ravi K      Date: 22nd May 2014
        /// Remarks: To fetch the Report for Tracked Items History.
        /// </summary>
        private void FetchTrackedItemHistoryReportData()
        {
            if ((this.cboTrackingNumber.Text != "<Select>") && (!string.IsNullOrEmpty(this.cboTrackingNumber.Text)))
            {
                this.boLinenItem.scannedTrackItemID = this.cboTrackingNumber.Text.Trim().ToUpper();
                DataTable dtScannedTrackedItemsHistoryData = this.GetScannedTrackedItemsHistoryData();

                //DataView dvSort = dtScannedTrackedItemsHistoryData.DefaultView;
                //dvSort.Sort = "Scan_Date_Time ASC";
                //dtScannedTrackedItemsHistoryData = dvSort.ToTable();

                DataSet dsScannedTrackedItemsHistoryData = new DataSet();

                dsScannedTrackedItemsHistoryData.Tables.Add(dtScannedTrackedItemsHistoryData);

                if (dsScannedTrackedItemsHistoryData.Tables[0].Rows.Count > 0)
                {
                    this.OpenReportViewer(ReportNameEnum.TrackedItemsHistory, dsScannedTrackedItemsHistoryData, 0,
                        Convert.ToInt32(dsScannedTrackedItemsHistoryData.Tables[0].Rows.Count));
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("No Records to Print");
                }
            }
            else
            {
                Classes.Common.ConfirmMessageOK("Please Select a Tracked Number");
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:22nd May 2014
        /// Remarks: Connects to the Database with the selected Filters and generates
        ///          data for Tracked Items History Report.
        /// </summary>
        /// <returns></returns>
        private DataTable GetScannedTrackedItemsHistoryData()
        {
            List<Entities.RPTTrackedItemsHistory> objScannedTrackedItemsHistoryReport = new List<Entities.RPTTrackedItemsHistory>();

            objScannedTrackedItemsHistoryReport = Dal.ScannedTrackItemDal.GetScannedTrackedItemHistoryDetails(boLinenItem.scannedTrackItemID,
                Convert.ToDateTime(this.fromDate), Convert.ToDateTime(this.toDate));

            DataTable dtScannedTrackedItemsBatchData = Classes.Common.ListToDataTable(objScannedTrackedItemsHistoryReport);

            return dtScannedTrackedItemsBatchData;
        }
        #endregion Functions

        #region Events

        private string GetStringFromDataRow(DataRow row, string columnName)
        {
            object value = row[columnName];
            return value != DBNull.Value ? Convert.ToString(value) : string.Empty;
        }

        private int GetIntFromDataRow(DataRow row, string columnName)
        {
            object value = row[columnName];
            return value != DBNull.Value ? Convert.ToInt32(value) : 0;
        }

        private decimal GetDecimalFromDataRow(DataRow row, string columnName)
        {
            object value = row[columnName];
            return value != DBNull.Value ? Convert.ToDecimal(value) : 0;
        }

        private double GetDoubleFromDataRow(DataRow row, string columnName)
        {
            object value = row[columnName];
            return value != DBNull.Value ? Convert.ToDouble(value) : 0;
        }

        private Boolean GetbooleanFromDataRow(DataRow row, string columnName)
        {
            object value = row[columnName];
            return value != DBNull.Value ? Convert.ToBoolean(value) : false;
        }

        private void ItemReferencesReportForm_Load(object sender, EventArgs e)
        {
            try
            {
                //this.btnOK.Enabled = false;
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                //Added Yogesh Gugale 10-June-2019, As I was tried to debug this issue, but I was failed when the date got save wrongly.
                //So, as per Richard Inputs, He was also not able to know after what he did then he got bellow exception.
                // So I was bypassed the below exception.
                if (ex.Message == "String was not recognized as a valid DateTime.")
                {
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                       Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsFromDate)
                       , Convert.ToString(DateTime.Now.AddDays(-1)), false);
                    BL.SystemSettings.SystemSettingsInsertUpdate(
                        Convert.ToString(Enums.SystemSettingsEnum.AllCartContainingCertainItemsToDate)
                        , Convert.ToString(this.dtpToDate.Value), false);
                    this.OnFormLoad();
                }
                else
                    Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {

                //  this.Cursor = Cursors.WaitCursor;
                this.OnOkClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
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

        private void ItemReferencesReportForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = Convert.ToInt32(this.cboCustomer.SelectedValue);

                //Added by Ravi K on 21st May 2014 to fill the trackign numbers only when the 
                //report TI History is to be generated.
                if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                {
                    boLinenItem.boCustomer.customerID = this.customerID;
                    BL.Customer.FillTrackingNumbers(this.cboTrackingNumber, true, Enums.SelectAllEnum.Select, boLinenItem);
                }

                if (this.customerID != 0)
                {
                    this.cboDivision.Enabled = true;

                    if (this.customerDivisionID != 0)
                    {
                        //Added by Ravi K on 21st May 2014 to fill the tracking numbers only when the 
                        //report TI History is to be generated.
                        if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                        {
                            boLinenItem.boCustomer.boDivision.divisionID = Convert.ToInt32(this.cboDivision.SelectedValue);
                            BL.Customer.FillTrackingNumbers(this.cboTrackingNumber, true, Enums.SelectAllEnum.Select, boLinenItem);
                        }

                        if (this.reportName == ReportNameEnum.ProductionbyLinenCategory) //Yogesh 20-05-2019 added if condition
                        {
                            this.cboLinenItemCategory.Enabled = true;
                            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                                , true, Enums.SelectAllEnum.All
                                , Convert.ToInt32(this.cboDivision.SelectedValue));
                        }
                        else
                        {
                            this.cboLinenItemCategory.Enabled = true;
                            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                                , true, Enums.SelectAllEnum.Select
                                , Convert.ToInt32(this.cboDivision.SelectedValue));
                        }
                    }
                    else
                    {
                        if (this.reportName == ReportNameEnum.NewLinenReport)
                        {
                            this.cboLinenItemCategory.Enabled = true;
                            this.cboLinenItemCategory.SelectedIndex = 0;
                        }
                        else
                        {
                            this.cboLinenItemCategory.Enabled = false;
                            this.cboLinenItemCategory.SelectedIndex = -1;
                        }

                        this.cboLinenItem.Enabled = false;
                        this.cboLinenItem.SelectedIndex = -1;
                    }
                    //BL.CustomerDivision.FillDivisionCombobox(
                    //    this.cboDivision, true, Enums.SelectAllEnum.Select);
                }
                else
                {
                    //Commented the below code by Ravi K on 15th Nov 2013 as per
                    //the concern raised in setting the filters for generating the 
                    //report for all customers, all div's all category linen and all items
                    //this.cboDivision.Enabled = false;
                    this.cboDivision.SelectedIndex = -1;
                    //this.cboLinenItemCategory.Enabled = false;
                    this.cboLinenItemCategory.SelectedIndex = -1;
                    this.cboLinenItem.Enabled = false;
                    this.cboLinenItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerDivisionID = Convert.ToInt32(this.cboDivision.SelectedValue);

                if (this.customerDivisionID != 0)
                {
                    //Added by Yogesh temp basis 19 Sept
                    if (this.reportName == ReportNameEnum.SelectKeyProductionbyLinenCategory)
                        BL.LinenItemCategory.FillLinenItemCategoryList(customCheckedListBox1, false, Enums.SelectAllEnum.All, Convert.ToInt32(this.cboDivision.SelectedValue));
                    else //Added by Yogesh temp basis 19 Sept
                    {
                        this.cboLinenItemCategory.Enabled = true;
                        if (this.reportName == ReportNameEnum.ProductionbyLinenCategory)
                        {
                            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                                , true, Enums.SelectAllEnum.All   // Yogesh 20-05-2019 change select to All
                                , Convert.ToInt32(this.cboDivision.SelectedValue));
                        }
                        else
                            BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                            , true, Enums.SelectAllEnum.All
                            , Convert.ToInt32(this.cboDivision.SelectedValue));
                    }

                    //Added by Ravi K to enable the ok button only in the instance of Key Item Evaluator
                    //Report on 10th Jan 2014.
                    if (this.ReportName == ReportNameEnum.KeyItemsEvaluator)
                    {
                        this.btnOK.Enabled = true;
                    }
                    else if (this.ReportName == ReportNameEnum.TrackedItemsScanActivity)
                    {
                        this.cboLinenItem_SelectionChangeCommitted(sender, e);
                        this.cboLinenItem.Enabled = true;

                        if (this.cboLinenItem.Items.Count > 0)
                        {
                            this.cboLinenItem.SelectedIndex = 0;
                        }
                    }
                    //Added by Ravi K on 21st May 2014 to fill the tracking numbers only when the 
                    //report TI History is to be generated.
                    else if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                    {
                        boLinenItem.boCustomer.boDivision.divisionID = Convert.ToInt32(this.cboDivision.SelectedValue);
                        BL.Customer.FillTrackingNumbers(this.cboTrackingNumber, true, Enums.SelectAllEnum.Select, boLinenItem);
                    }
                }
                else
                {
                    //Added by Ravi K on 15th Nov 2013 as per
                    //the concern raised in setting the filters for generating the 
                    //report for all customers, all div's all category linen and all items
                    if (this.reportName == ReportNameEnum.ProductionbyLinenCategory)
                        BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                            , true, Enums.SelectAllEnum.All     //Yogesh 20-05-2019 change select to All
                            , Convert.ToInt32(this.cboDivision.SelectedValue));
                    else
                        BL.LinenItemCategory.FillCategoryCombobox(this.cboLinenItemCategory
                        , true, Enums.SelectAllEnum.All
                        , Convert.ToInt32(this.cboDivision.SelectedValue));

                    if (cboLinenItemCategory.Items.Count == 0)
                    {
                        this.cboLinenItemCategory.Enabled = false;
                        this.cboLinenItemCategory.SelectedIndex = 0;
                        //this.cboLinenItem.Enabled = false;
                        this.cboLinenItem.SelectedIndex = 0;
                    }
                    else
                    {
                        this.cboLinenItem.Enabled = true;

                        if (this.cboLinenItem.Items.Count > 0)
                        {
                            this.cboLinenItem.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by : Ravi K    Date:28th Aug 2013
        /// Remarks: Added selection changeCommitted event to enable the Ok button only
        //          if the linen category has associated linen Items to be displayed in the Linen
        //          items combo box.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboItemCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.linenItemCategoryID = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);

                if (this.linenItemCategoryID != 0)
                {
                    this.cboLinenItem.Enabled = true;

                    if (this.reportName == ReportNameEnum.ProductionbyLinenItem)
                        BL.LinenItem.FillLinenItemComboboxForSelected(
                            this.cboLinenItem, true, Enums.SelectAllEnum.Select
                            , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);
                    else
                        BL.LinenItem.FillLinenItemComboboxForSelected(
        this.cboLinenItem, true, Enums.SelectAllEnum.All
        , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);
                    //Added the below selection changeCommitted event to enable the Ok button only
                    //if the linen category has associated linen Items to be displayed in the Linen
                    //items combo box by Ravi K on 28th aug 2013.
                    this.cboLinenItem_SelectionChangeCommitted(sender, e);
                    //Added by Ravi K on 21st May 2014 to fill the tracking numbers only when the 
                    //report TI History is to be generated.
                    if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                    {
                        boLinenItem.linenCategoryID = Convert.ToInt32(this.cboLinenItemCategory.SelectedValue);
                        BL.Customer.FillTrackingNumbers(this.cboTrackingNumber, true, Enums.SelectAllEnum.Select, boLinenItem);
                    }
                    this.btnOK.Enabled = true;
                }
                else
                {
                    //Added by Ravi K on 15th Nov 2013 as per
                    //the concern raised in setting the filters for generating the 
                    //report for all customers, all div's all category linen and all items
                    if (this.reportName == ReportNameEnum.ProductionbyLinenItem)
                        BL.LinenItem.FillLinenItemComboboxForSelected(
                            this.cboLinenItem, true, Enums.SelectAllEnum.Select
                            , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);
                    //Added the below selection changeCommitted event to enable the Ok button only
                    else
                        BL.LinenItem.FillLinenItemComboboxForSelected(
        this.cboLinenItem, true, Enums.SelectAllEnum.All
        , this.customerID, this.customerDivisionID, this.linenItemCategoryID, linenItemStatus);
                    this.cboLinenItem.Enabled = true;
                    this.btnOK.Enabled = true;

                    if (this.cboLinenItem.Items.Count == 0)
                    {
                        this.cboLinenItem.Enabled = false;
                        this.cboLinenItem.SelectedIndex = 0;
                        this.btnOK.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi K     Date: 28th Aug 2013
        /// Remarks: Added if Condition to keep the ok button disabled 
        ///          in case of linen Item combo box having only 1 item 
        //           which could ideally be <Select>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboLinenItem_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                //Added the below if Condition to keep the ok button disabled in case of linen Item combo box having only 1 item 
                //which could ideally be <Select> by Ravi K on 28th Aug 2013
                if (this.cboLinenItem.Items.Count > 1)
                {
                    this.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);

                    int status = BL.LinenItem.GetLinenItemStatusFromID(this.linenItemID);
                    //Changed if condition to Case statement by Ravi K on 30th Oct 2013
                    //to improve the condition iteration speed.
                    switch (status)
                    {
                        case 1:
                            this.lblStatusValue.Text = "Active";
                            this.lblStatusValue.ForeColor = Color.Black;
                            this.lblStatusValue.BackColor = SystemColors.Control;
                            break;

                        case 2:
                            this.lblStatusValue.Text = "Inactive";
                            this.lblStatusValue.ForeColor = Color.White;
                            this.lblStatusValue.BackColor = Color.Red;
                            break;


                        default:
                            this.lblStatusValue.Text = string.Empty;
                            this.lblStatusValue.ForeColor = Color.White;
                            this.lblStatusValue.BackColor = SystemColors.Control;
                            break;
                    }
                }

                //Added by Ravi K on 21st May 2014 to fill the tracking numbers only when the 
                //report TI History is to be generated.
                if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                {
                    boLinenItem.linenItemID = Convert.ToInt32(this.cboLinenItem.SelectedValue);
                }
                //Added 2nd Condition to keep the ok button disabled in case of linen Item combo box having only 1 item 
                //which could ideally be <Select> by Ravi K on 28th Aug 2013
                //if ((this.cboLinenItem.SelectedIndex > 0) && (this.cboLinenItem.Items.Count > 1))
                //{
                //    this.btnOK.Enabled = true;
                //}
                //else
                //{
                //    this.btnOK.Enabled = false;
                //}                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboLinenItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if ((cboLinenItem.SelectedIndex == 0) || (cboLinenItem.SelectedIndex == -1))
                {
                    this.lblStatusValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void cmbStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                switch (linenItemStatus)
                {
                    case 0:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        break;

                    case 1:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        break;

                    case 2:
                        linenItemStatus = Convert.ToByte(this.cmbStatus.SelectedIndex);
                        break;

                    default:
                        break;

                }
                cboItemCategory_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                TenderCareSystem.Classes.Common.DisplayError(ex);
            }
        }

        private void cboTrackingNumber_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                //Added by Ravi K on 23rd May 2014 to fill the tracking numbers only when the 
                //report TI History is to be generated.
                if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                {
                    if (this.cboTrackingNumber.SelectedIndex != 0)
                    {
                        boLinenItem.scannedTrackItemID = Convert.ToString(this.cboTrackingNumber.Text);
                        this.btnOK.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Events

        private void cboTrackingNumber_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //Added by Ravi K on 3rd June 2014 to fill the tracking numbers only when the 
                //report TI History is to be generated.
                if (this.reportName == ReportNameEnum.TrackedItemsHistory)
                {
                    if ((this.cboTrackingNumber.Text != "<Select>") && (this.cboTrackingNumber.Text.Length == 7))
                    {
                        boLinenItem.scannedTrackItemID = Convert.ToString(this.cboTrackingNumber.Text);
                        this.btnOK.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cmbDiscardsType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                DiscardType = Convert.ToByte(this.cmbDiscardsType.SelectedIndex);
                switch (DiscardType)
                {
                    case 0:
                        DiscardType = Convert.ToByte(this.cmbDiscardsType.SelectedIndex);
                        break;

                    case 1:
                        DiscardType = Convert.ToByte(this.cmbDiscardsType.SelectedIndex);
                        break;

                    case 2:
                        DiscardType = Convert.ToByte(this.cmbDiscardsType.SelectedIndex);
                        break;

                    default:
                        break;

                }
                cboItemCategory_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                TenderCareSystem.Classes.Common.DisplayError(ex);
            }
        }


        internal static string getColorFromCartId(int cartId)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartColorSelectSingleByCartId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                colorvisual = dt.Rows[0]["Color"].ToString();
            }
            else
            {
                colorvisual = "255,255,255";
            }


            return colorvisual;
        }

        internal static string getColorVisualFromCartId(int cartId)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartColorSelectSingleByCartId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                colorvisual = dt.Rows[0]["ColorVisual"].ToString();
            }
            else
            {
                colorvisual = "255,255,255";
            }


            return colorvisual;
        }


        private void customCheckedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //bool isSelectAll = false;
            //if (customCheckedListBox1.CheckedItems.Contains("<All>"))
            //{
            //    isSelectAll = true;
            //}
            //else
            //{
            //    isSelectAll = false;
            //}
            //for (int i = 0; i < customCheckedListBox1.Items.Count; i++)
            //{
            //    if (customCheckedListBox1.Items[i].ToString() != "All")
            //        customCheckedListBox1.SetItemChecked(i, isSelectAll);
            //}
        }
    }
}