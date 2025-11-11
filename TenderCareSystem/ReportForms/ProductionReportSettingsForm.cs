using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Classes;
using TenderCareSystem.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.ReportForms
{
    /// <summary>
    /// IncomingSoilReportForm.cs - File name : This class file is the code behind file 
    /// for IncomingSoilReportForm, which is used to select incoming soil report options
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 03-August-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ProductionReportSettingsForm : Form
    {

        #region Private variables

        private DataSet dsIncomingSoil;
        private DataTable dtIncomingSoil;
        private string fromDate = string.Empty;
        private string toDate = string.Empty;
        private string startTime = string.Empty;
        private string endTime = string.Empty;
        private string customerName = string.Empty;
        private string customerDivisionName = string.Empty;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private string caption = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        //private int roomsQty;
        private int driverID = 0;
        private int weightmasterID = 0;
        private ReportNameEnum reportName;

        private DataSet dsOutgoingClean;
        private DataTable dtOutgoingClean;
        private DataSet dsSoilCleanCorrelation;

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

        #region Constructors

        public ProductionReportSettingsForm()
        {
            InitializeComponent();
        }

        public ProductionReportSettingsForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        public ProductionReportSettingsForm(string menuName, int CustomerID, int CustomerDivisionID, string rptPickupDateTime)
        {
            InitializeComponent();
            this.customerID = CustomerID;
            this.caption = menuName;
            this.customerDivisionID = CustomerDivisionID;
            this.fromDate = Convert.ToDateTime(rptPickupDateTime).ToShortDateString();
            this.startTime = Common.ConvertHours(rptPickupDateTime.ToString());
            this.toDate = Convert.ToDateTime(rptPickupDateTime).AddDays(1).ToShortDateString();
            this.endTime = Common.ConvertHours(rptPickupDateTime.ToString());
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will perform form load action and fill customer combobox
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            //written by Ravi K on 31st Oct 2013 to display the Report Title relevant to the 
            //Report Menu.caption.Contains("Clean Shipping"))
            //Modified by Ravi K on 13th Nov 2013 to change the title as per the selected Report
            //under Production.
            switch (this.ReportName)
            {
                case ReportNameEnum.ConsolidatedCleanShipping:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\Clean Shipping Report Settings");
                    BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
                    break;
                case ReportNameEnum.ConsolidatedIncomingLinen:
                case ReportNameEnum.ConsolidatedIncomingLinen_31_03:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);
                    BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);
                    break;
                case ReportNameEnum.SoilCleanCorrelation:
                    this.Text = Classes.Common.FormCaption(this.caption + "\\SoilCleanCorrelation Report Settings");
                    this.txtRoomsQty.Visible = false;
                    this.lblRoomsQty.Visible = false;
                    BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
                    break;
                default:
                    break;
            }



            this.dtpFromDate.Value = DateTime.Now.AddDays(-1);

            this.cboFromTimeHrs.SelectedIndex = 0;
            this.cboFromTimeMins.SelectedIndex = 0;
            this.cboFromTimeAmPm.SelectedIndex = 0;
            this.cboToTimeHrs.SelectedIndex = 0;
            this.cboToTimeMins.SelectedIndex = 0;
            this.cboToTimeAmPm.SelectedIndex = 0;
            this.txtRoomsQty.Text = "0";

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.All, 0);
            //this.cboDivision.Enabled = false;

            int CusDivisionIndex = cboDivision.Items.IndexOf("Rooms");
            this.cboCustomer.SelectedValue = this.customerID;
            this.cboDivision.SelectedValue = this.customerDivisionID;

            if (this.ReportName == ReportNameEnum.SoilCleanCorrelation)
            {
                this.customerDivisionID = 1;
                this.customerDivisionName = "Rooms";
                this.cboDivision.SelectedValue = this.customerDivisionID;
                //this.cboDivision.SelectedIndex = 2;
            }

            int fromHourIndex = cboFromTimeHrs.Items.IndexOf("05");
            int toHourIndex = cboToTimeHrs.Items.IndexOf("05");

            cboFromTimeHrs.SelectedIndex = fromHourIndex;
            cboToTimeHrs.SelectedIndex = toHourIndex;

        }

        /// <summary>
        /// Function sets values to variables
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            //if (this.caption != "SoilInComplete")
            //{
            this.startTime = this.cboFromTimeHrs.Text.Trim() + ":" +
                this.cboFromTimeMins.Text.Trim();
            this.endTime = this.cboToTimeHrs.Text.Trim() + ":" +
                this.cboToTimeMins.Text.Trim();

            string tempStartTime = string.Empty;
            string tempEndTime = string.Empty;

            string newStartTime = string.Empty;
            string newEndTime = string.Empty;

            // If starttime is greater than 12 hrs then add 12 into it to make 24 hrs clock
            string startHrs = this.cboFromTimeHrs.Text.Trim();
           
            // Generate new starttime
            newStartTime = startHrs + ":" + this.cboFromTimeMins.Text.Trim();


            // If endtime is greater than 12 hrs then add 12 into it to make 24 hrs clock
            string endHrs = this.cboToTimeHrs.Text.Trim();
            
            newEndTime = endHrs + ":" + this.cboToTimeMins.Text.Trim();

            // Assign value to from date variable
            if (!string.IsNullOrEmpty(newStartTime))
            {
                this.fromDate = this.dtpFromDate.Value.ToShortDateString() + " " + newStartTime;
                string[] fDate = this.fromDate.Split('/');
                if (fDate[0].Length == 1)
                {
                    this.fromDate = "0" + this.fromDate;
                }
            }
            else
            {
                this.fromDate = this.dtpFromDate.Value.ToShortDateString() + " " + this.startTime;
                string[] fDate = this.fromDate.Split('/');
                if (fDate[0].Length == 1)
                {
                    this.fromDate = "0" + this.fromDate;
                }
            }

            // Assign value to to date variable
            if (!string.IsNullOrEmpty(newEndTime))
            {
                this.toDate = this.dtpToDate.Value.ToShortDateString() + " " + newEndTime;
                string[] tDate = this.toDate.Split('/');

                if (tDate[0].Length == 1)
                {
                    this.toDate = "0" + this.toDate;
                }
            }
            else
            {
                this.toDate = this.dtpToDate.Value.ToShortDateString() + " " + this.endTime;
                string[] tDate = this.toDate.Split('/');

                if (tDate[0].Length == 1)
                {
                    this.toDate = "0" + this.toDate;
                }
            }            
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters()
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(this.fromDate)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(this.toDate)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromTime", VC.ToString(this.startTime)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToTime", VC.ToString(this.endTime)));

            if (this.cboCustomer.SelectedIndex != 0)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "CustomerName", VC.ToString(this.customerName)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "CustomerName", "<All>"));
            }

            if (this.cboDivision.SelectedIndex != 0)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "DivisionName", VC.ToString(this.customerDivisionName)));
            }
            else
            {
                this.objReportParameterList.Add(
                    new Microsoft.Reporting.WinForms.ReportParameter("DivisionName", "<All>"));
            }

            if (!string.IsNullOrEmpty(this.txtRoomsQty.Text) || (txtRoomsQty.Text != "0"))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "RoomsQty", VC.ToString(this.txtRoomsQty.Text)));
            }
            else
            {
                this.objReportParameterList.Add(
                    new Microsoft.Reporting.WinForms.ReportParameter("RoomsQty", "0"));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By : Ravi K        Date : 11th Mar 2013
        /// Remarks     : Added additional fields for the
        ///               Incoming Soil Reports.
        /// Modified By : Ravi K        Date : 14th May 2013
        /// Remarks     : Added if condition to remove space in the Incoming soil Number 
        ///               being displayed in the consolidated Incoming Soil Reports.
        /// Mod Reason  :
        /// </summary>        
        private void OpenReportViewer()
        {

            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

            if (reportName == ReportNameEnum.ConsolidatedIncomingLinen || reportName == ReportNameEnum.ConsolidatedIncomingLinen_31_03 || reportName == ReportNameEnum.SoilReceivingDetails)
            {
                objReportViewerForm.DsReportData = dsIncomingSoil;
                objReportViewerForm.ReportName = ReportNameEnum.SoilReceivingDetails; // ReportNameEnum.ConsolidatedIncomingLinen;
                string incomingSoilNumber = dsIncomingSoil.Tables[0].Rows[0]["IncomingsoilNumber"].ToString();
                //written By Ravi k on 14th May 2013 to remove spaces in the Incoming Soil number 
                //when displayed in the Consolidated report.
                if (incomingSoilNumber.Contains(" "))
                {
                    incomingSoilNumber = incomingSoilNumber.Replace(" ", "");
                    objReportViewerForm.IncomingSoilNumber = incomingSoilNumber;
                }


                objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);
                objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dsIncomingSoil.Tables[0].Rows[0]["CustomerId"].ToString()));
            }
            else if (reportName == ReportNameEnum.ConsolidatedCleanShipping)
            {
                objReportViewerForm.DsReportData = dsOutgoingClean;
                objReportViewerForm.ReportName = ReportNameEnum.ConsolidatedCleanShipping;
                objReportViewerForm.IncomingSoilNumber = dsOutgoingClean.Tables[0].Rows[0]["ManifestNumber"].ToString();
                objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);
                objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dsOutgoingClean.Tables[0].Rows[0]["CustomerId"].ToString()));
            }
            else if (this.ReportName == ReportNameEnum.SoilCleanCorrelation)
            {
                objReportViewerForm.DsReportData = dsSoilCleanCorrelation;
                objReportViewerForm.ReportName = ReportNameEnum.SoilCleanCorrelation;                
                objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);
                objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dsSoilCleanCorrelation.Tables[0].Rows[0]["CustomerId"].ToString()));
            }
            this.customerName = this.cboCustomer.Text.Trim();
            
            objReportViewerForm.CustomerID = this.customerID;
            objReportViewerForm.CustomerName = this.cboCustomer.Text.Trim();
            objReportViewerForm.DivisionID = this.customerDivisionID;
            objReportViewerForm.WeighmasterID = this.weightmasterID;
            objReportViewerForm.DriverID = this.driverID;
            objReportViewerForm.ReportParameters = this.GetReportParameters();
            objReportViewerForm.Show();
        }

        /// <summary>
        /// Function displays message if there is no data to print
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
        }

        /// <summary>
        /// Function opens Cart Tracking Report
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By : Ravi K        Date : 11th Mar 2013
        /// Mod Reason  : Changed the Acces modifier from private to public.
        ///               Also implemented functionality to spilt and display the names of the 
        ///               Driver and the Weigh Master in Short Forms.
        /// Modified By : Ravi K        Date : 10th May 2013
        /// Mod Reason  : Implemented if condition to switch between Consolidated Incoming Linen 
        ///               and Consolidated Outgoing Clean Reports
        /// </summary>
        public void Report()
        {
            this.SetValues();

            if (Convert.ToDateTime(this.fromDate) > Convert.ToDateTime(this.toDate))
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }
            if (!Classes.Common.checkIfDirectoryPathIsSet())
            {
                MessageBox.Show("Please select Directory path in Setting page");
                return;
            }
            switch (this.ReportName)
            {
               
                case ReportNameEnum.ConsolidatedIncomingLinen:
                case ReportNameEnum.SoilReceivingDetails:
                    this.GetSoilRecevingDetails();
                    break;

                case ReportNameEnum.ConsolidatedCleanShipping:
                    //this.GenerateCleanShippingReport();
                    GetCleanShippingDetails();
                    break;

                case ReportNameEnum.SoilCleanCorrelation:
                    this.GenerateSoilCleanCorrelationReport();
                    break;

                default:
                    break;
            }
            //if (this.ReportName == ReportNameEnum.ConsolidatedIncomingLinen)
            //{

            //}
            ////Written by Ravi K on 24th Oct 2013 to Fetch and Display the 
            ////the Consolidated Report for Clean Shipping.
            //else if (reportName == ReportNameEnum.ConsolidatedCleanShipping)
            //{

        }

        /// <summary>
        /// Function opens report viewer form and passes dataset to it
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            this.Report();
        }

        /// <summary>
        /// Written by: Ravi K
        /// Date      : 13th Naov 2013
        /// Remarks: Function Generates the Consolidated Soil Receiving Report
        /// </summary>
        private void GenerateSoilReceivingReport()
        {
            if (this.cboCustomer.SelectedIndex == 0)
            {
                if ((this.cboDivision.SelectedIndex == 0) || (this.cboDivision.SelectedIndex == -1))
                {
                    this.dtIncomingSoil =
                        BL.IncomingSoil.ISReportData(this.fromDate, this.toDate);
                }
                else
                {
                    this.dtIncomingSoil =
                        BL.IncomingSoil.RptIncomingSoilSelectForAllCustomerAndSingleDivision(this.fromDate, this.toDate, this.customerDivisionID);
                }

            }
            else
            {
                if ((this.cboDivision.SelectedIndex == 0) || (this.cboDivision.SelectedIndex == -1))
                {
                    this.dtIncomingSoil =
                        BL.IncomingSoil.ISReportDataForSingleCustomer(
                        this.fromDate, this.toDate, this.customerID);
                }
                else
                {
                    this.dtIncomingSoil =
                        BL.IncomingSoil.ISReportDataForSingleCustomerAndSingleDivision(
                        this.fromDate, this.toDate, this.customerID, this.customerDivisionID);
                }
            }

            if ((this.dtIncomingSoil != null) &&
                (this.dtIncomingSoil.Rows.Count > 0))
            {
                //Commented by Ravi K on 24th Oct 2013 as the Split functionality was implemented
                //in the SQL View.
                ////Below Code Written By Ravi to split and display the Driver name and WeighMaster Name in short Form
                ////as requested by Richard on 11th Mar 2013
                //string DriverName = string.Empty;
                //string WeighMasterName = string.Empty;

                int i = 0;
                foreach (DataRow dr in dtIncomingSoil.Rows)
                {
                    string ConverttoHours = dtIncomingSoil.Rows[i]["PickupDate"].ToString() + " "
                        + dtIncomingSoil.Rows[i]["PickupTime"].ToString();
                    dtIncomingSoil.Rows[i]["PickupTime"] = Common.ConvertHours(ConverttoHours);

                    string ProcessedTimeToMilitary = dtIncomingSoil.Rows[i]["DateTimeProcessed"].ToString();
                    dtIncomingSoil.Rows[i]["DateTimeProcessed"] = Common.ConvertToMilitary(ProcessedTimeToMilitary);
                    dtIncomingSoil.AcceptChanges();
                    i++;

                }

                this.dsIncomingSoil = new System.Data.DataSet();
                this.dsIncomingSoil.Tables.Add(this.dtIncomingSoil);
                this.OpenReportViewer();
            }
            else
            {
                this.DisplayMessage();
            }
        }

        /// <summary>
        /// Written by: Ravi K
        /// Date      : 13th Naov 2013
        /// Remarks: Function Generates the Consolidated Cleanshipping Report
        /// </summary>
        private void GenerateCleanShippingReport()
        {
            if (this.cboCustomer.SelectedIndex == 0)
            {

                if ((this.cboDivision.SelectedIndex == 0) || (this.cboDivision.SelectedIndex == -1))
                {
                    this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                    Convert.ToDateTime(this.toDate), 0, 0);

                }
                else
                {
                    this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                    Convert.ToDateTime(this.toDate), this.customerDivisionID, 0);

                }
                

                //this.dtOutgoingClean =
                //    BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                //    Convert.ToDateTime(this.toDate), 0, 0);
            }
            else
            {
                if ((this.cboDivision.SelectedIndex == 0) || (this.cboDivision.SelectedIndex == -1))
                {
                    this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                    Convert.ToDateTime(this.toDate), 0, this.customerID);

                    //this.dtOutgoingClean =
                    //BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                    //Convert.ToDateTime(this.toDate), 0, this.customerID);
                }
                else
                {

                    this.dtOutgoingClean = BL.Manifest.GetDataFromSimpleCode(Convert.ToDateTime(this.fromDate),
                   Convert.ToDateTime(this.toDate), this.customerDivisionID, this.customerID);

                   // this.dtOutgoingClean =
                   //BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                   //Convert.ToDateTime(this.toDate), this.customerDivisionID, this.customerID);
                }
            }

            this.dtOutgoingClean = this.FilterOtherPropertyItems(this.dtOutgoingClean);
            if (this.dtOutgoingClean.Rows.Count>0)
            {
            this.dsOutgoingClean = new System.Data.DataSet();
            this.dsOutgoingClean.Tables.Add(this.dtOutgoingClean);
            this.OpenReportViewer();
            }
            else
            {
                MessageBox.Show("No data found for above dates !");
            }
        }

        private void GetCleanShippingDetails()
        {
            var StrValues = new string[] { "@FromDate", "@ToDate", "@CustomerID", "@DivisionID", };
            var ObjValues = new object[] { this.fromDate, this.toDate, this.customerID, this.customerDivisionID };
            DataSet ds = Common.Executeproc("[dbo].[RptConsolidateCleanShippingSelectModified]", StrValues, ObjValues);
            if (ds != null && ds.Tables[0].Rows.Count>0)
            {
                this.dsOutgoingClean = new System.Data.DataSet();
                this.dsOutgoingClean.Tables.Add(ds.Tables[0].Copy());
                this.OpenReportViewer();
            }
            else
            {
                MessageBox.Show("No Data Found.");
            }
        }

        private DataTable FilterOtherPropertyItems(DataTable dt)
        {
            DataTable dtResult = dt.Clone(); // Clone the structure of the original DataTable

            foreach (DataRow dr in dt.Rows)
            {
                bool isOtherProperty = BL.Manifest.IsOtherPropertyCheckForPhysicalCountEntryMode(dr["OutgoingCleanNumber"].ToString());

                // If the condition is not satisfied (isOtherProperty is false), add the row to the result DataTable
                if (!isOtherProperty)
                {
                    dtResult.ImportRow(dr);
                }
            }

            return dtResult;
        }

        /// <summary>
        /// Written by: Ravi K
        /// Date      : 13th Naov 2013
        /// Remarks: Function Generates the SoilReceiving Cleanshipping Correlation Report
        /// </summary>
        private void GenerateSoilCleanCorrelationReport()
        {
            if (this.cboCustomer.SelectedIndex == 0)
            {
                MessageBox.Show("Please select Customer");

            }
            else
            {

                var StrValues = new string[] { "@FromDate", "@ToDate", "@CustomerID", "@DivisionID", };
                var ObjValues = new object[] { this.fromDate, this.toDate, this.customerID, this.cboDivision.SelectedValue };
                DataSet ds = Common.Executeproc("[dbo].[RptSoilCleanCorrelationData]", StrValues, ObjValues);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    this.dsSoilCleanCorrelation = new System.Data.DataSet();
                    this.dsSoilCleanCorrelation.Tables.Add(ds.Tables[0].Copy());
                    this.OpenReportViewer();
                }
                else
                {
                    MessageBox.Show("No Data Found.");
                }               
            }
        }
        #endregion Functions

        #region Events

        private void IncomingSoilReportForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.Report();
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

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.customerID = VC.ToInt32(this.cboCustomer.SelectedValue);
                this.customerName = this.cboCustomer.Text.Trim();

                if (this.cboCustomer.Text.Trim() ==
                    "<" + VC.ToString(Enums.SelectAllEnum.All) + ">")
                {
                    BL.Customer.FillDivisionComboboxForSelectedCustomer(
                        this.cboDivision, true, SelectAllEnum.All, 0);
                    this.cboDivision.Enabled = true;
                    //this.cboDivision.Enabled = false;
                }
                else
                {
                    BL.Customer.FillDivisionComboboxForSelectedCustomer(
                        this.cboDivision, true, SelectAllEnum.All, this.customerID);
                    this.cboDivision.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void IncomingSoilReportForm_Load(object sender, EventArgs e)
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

        private void cboDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboDivision.Text.Trim() !=
                    "<" + VC.ToString(Enums.SelectAllEnum.All) + ">")
                {
                    this.customerDivisionID = VC.ToInt32(this.cboDivision.SelectedValue);
                    this.customerDivisionName = this.cboDivision.Text.Trim();
                }
                else
                {
                    this.customerDivisionID = 0;
                    this.customerDivisionName = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events

        private void btn_TempOk_Click(object sender, EventArgs e)
        {
            //reportName = ReportNameEnum.SoilReceivingDetails;
            //this.btnOK.PerformClick();
        }
        private void GetSoilRecevingDetails()
        {
            var StrValues = new string[] { "@FromDate", "@ToDate", "@customerID", "@customerDivisionID", };
            var ObjValues = new object[] { this.fromDate, this.toDate, this.customerID, this.customerDivisionID };
            DataSet ds = Common.Executeproc("[dbo].[IncomingSoilDetails]", StrValues, ObjValues);
            if (ds != null && ds.Tables[0].Rows.Count>0)
            {
                this.dsIncomingSoil = new System.Data.DataSet();
                this.dsIncomingSoil.Tables.Add(ds.Tables[0].Copy());
                this.OpenReportViewer();
            }
            else
            {
                MessageBox.Show("No Data Found.");
            }
        }
        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {

                //BL.Customer.GetDataFromSimpleCode();

                //BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                //  Convert.ToDateTime(this.toDate), this.customerDivisionID, this.customerID);
            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        
    }
}