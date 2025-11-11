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

    public partial class IncomingSoilReportForm : Form
    {
        #region Public Properties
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
        #endregion Private variables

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

        public IncomingSoilReportForm()
        {
            InitializeComponent();
        }

        public IncomingSoilReportForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        public IncomingSoilReportForm(string menuName, int CustomerID, int CustomerDivisionID, string rptPickupDateTime)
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
            this.Text = Classes.Common.FormCaption(this.caption + "\\" + this.Text);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.All);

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
            this.cboDivision.Enabled = false;

            this.cboCustomer.SelectedValue = this.customerID;
            this.cboDivision.SelectedValue = this.customerDivisionID;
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
            //if ((this.cboFromTimeAmPm.Text.Trim() == "PM") && (hrs < 12))
            //{
            //    tempStartTime = Convert.ToString(hrs + 12);
            //}
            // Generate new starttime
            newStartTime = startHrs + ":" + this.cboFromTimeMins.Text.Trim();


            // If endtime is greater than 12 hrs then add 12 into it to make 24 hrs clock
            string endHrs = this.cboToTimeHrs.Text.Trim();
            //if ((this.cboToTimeAmPm.Text.Trim() == "PM") && (Convert.ToInt32(endHrs) < 12))
            //{
            //    tempEndTime = Convert.ToString(endHrs + 12);

            //    // Generate new endtime

            //}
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
            //}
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

            if (reportName == ReportNameEnum.ConsolidatedIncomingLinen)
            {
                objReportViewerForm.DsReportData = dsIncomingSoil;
                objReportViewerForm.ReportName = ReportNameEnum.ConsolidatedIncomingLinen;
                string incomingSoilNumber = dsIncomingSoil.Tables[0].Rows[0]["IncomingsoilNumber"].ToString();
                //written By Ravi k on 14th May 2013 to remove spaces in the Incoming Soil number 
                //when displayed in the Consolidated report.
                if (incomingSoilNumber.Contains(" "))
                {
                    incomingSoilNumber = incomingSoilNumber.Replace(" ", "");
                    objReportViewerForm.IncomingSoilNumber = incomingSoilNumber;
                }


                objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);

            }
            else if (reportName == ReportNameEnum.ConsolidatedCleanShipping)
            {
                objReportViewerForm.DsReportData = dsOutgoingClean;
                objReportViewerForm.ReportName = ReportNameEnum.ConsolidatedCleanShipping;
                objReportViewerForm.IncomingSoilNumber = dsOutgoingClean.Tables[0].Rows[0]["ManifestNumber"].ToString();
                objReportViewerForm.RoomsQtyForConsolidatedIL = VC.ToInt32(this.txtRoomsQty.Text);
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
        public void ISReport()
        {
            this.SetValues();

            if (Convert.ToDateTime(this.fromDate) > Convert.ToDateTime(this.toDate))
            {
                MessageBox.Show("From date can not be greater than to date.");
                return;
            }

            if (reportName == ReportNameEnum.ConsolidatedIncomingLinen)
            {
                if (this.cboCustomer.SelectedIndex == 0)
                {
                    this.dtIncomingSoil =
                        BL.IncomingSoil.ISReportData(this.fromDate, this.toDate);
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
                    //    string[] splitDriver = dtIncomingSoil.Rows[i]["DriverName"].ToString().Split(' ');

                    //    if (splitDriver.Length == 1)
                    //    {
                    //        DriverName = splitDriver[0];
                    //    }
                    //    else
                    //    {
                    //        if (!string.IsNullOrEmpty(splitDriver[1]))
                    //        {
                    //            DriverName = splitDriver[0] + " " + splitDriver[1].Substring(0, 1) + ".";
                    //        }
                    //        else
                    //        {
                    //            DriverName = splitDriver[0] + " " + splitDriver[2].Substring(0, 1) + ".";
                    //        }
                    //    }
                    //    dtIncomingSoil.Rows[i]["DriverName"] = DriverName;
                    //    dtIncomingSoil.AcceptChanges();

                    //    string[] splitWeighMaster = dtIncomingSoil.Rows[i]["WeighmasterName"].ToString().Split(' ');

                    //    if (splitWeighMaster.Length == 1)
                    //    {
                    //        WeighMasterName = splitWeighMaster[0];
                    //    }
                    //    else
                    //    {
                    //        if (!string.IsNullOrEmpty(splitWeighMaster[1]))
                    //        {
                    //            WeighMasterName = splitWeighMaster[0] + " " + splitWeighMaster[1].Substring(0, 1) + ".";
                    //        }
                    //        else
                    //        {
                    //            WeighMasterName = splitWeighMaster[0] + " " + splitWeighMaster[2].Substring(0, 1) + ".";
                    //        }
                    //    }
                    //    dtIncomingSoil.Rows[i]["WeighMasterName"] = WeighMasterName;
                    //    dtIncomingSoil.AcceptChanges();

                        string ConverttoHours = dtIncomingSoil.Rows[i]["PickupDate"].ToString() + " " + dtIncomingSoil.Rows[i]["PickupTime"].ToString();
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
            //Written by Ravi K on 24th Oct 2013 to Fetch and Display the 
            //the Consolidated Report for Clean Shipping.
            else if (reportName == ReportNameEnum.ConsolidatedCleanShipping)
            {
                if (this.cboCustomer.SelectedIndex == 0)
                {
                    this.dtOutgoingClean =
                        BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate), 
                        Convert.ToDateTime(this.toDate),0,0);
                }
                else
                {
                    if ((this.cboDivision.SelectedIndex == 0) || (this.cboDivision.SelectedIndex == -1))
                    {
                        this.dtOutgoingClean =
                        BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                        Convert.ToDateTime(this.toDate), 0, this.customerID);
                    }
                    else
                    {
                         this.dtOutgoingClean =
                        BL.Manifest.ConsolidatedCleanShippingReportData(Convert.ToDateTime(this.fromDate),
                        Convert.ToDateTime(this.toDate), this.customerDivisionID, this.customerID);
                    }
                }
                this.dsOutgoingClean = new System.Data.DataSet();
                this.dsOutgoingClean.Tables.Add(this.dtOutgoingClean);
                this.OpenReportViewer();
            }
            else
            {
                this.DisplayMessage();
            }
        }

        /// <summary>
        /// Function opens report viewer form and passes dataset to it
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOKClick()
        {
            this.ISReport();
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
                this.ISReport();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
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
                    this.cboDivision.Enabled = false;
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
    }
}