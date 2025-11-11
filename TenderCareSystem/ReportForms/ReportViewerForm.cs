using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Xml.Linq;
using System.Text;
using System.IO;
using System.Net.Mail;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Enums;
using System.Drawing.Printing;
using System.Security.Principal;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.Configuration;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// ReportViewerForm.cs - File name : This class file is the code behind file 
    /// for ReportViewerForm, which is used to display reports
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 27-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 
    /// Modified Reason : To add cases for reports
    /// </history>

    public partial class ReportViewerForm : Form
    {
        #region Private variables

        private ReportNameEnum reportName;
        private DataSet dsReportData;
        private List<ReportParameter> objReportParameters;
        private string dMNumber = string.Empty;

        private string incomingSoilNumber = string.Empty;
        private string customerName = string.Empty;
        private int customerID;
        private int divisionID;
        private int callOption;
        private string filePath = string.Empty;
        private string dirPath = string.Empty;
        private int loadedCarts = 0;
        private int emptyCarts = 0;
        private int weighmasterID = 0;
        private int driverID = 0;
        private DateTime deliveryDateTime;
        private string deliveryDateTimeDMPrint;
        private string hrs = string.Empty;
        private string mins = string.Empty;
        private string amPm = string.Empty;
        private string cctFileName = string.Empty;

        private string cctNumber = string.Empty;
        private bool printStatus = false;
        private bool isCTRReportEnabledForCustomer = false;
        private string operationMode = string.Empty;
        private int roomsQtyForConsolidatedIL;

        private DateTime pickUpDateTime;
        private string pickupTime = string.Empty;
        private DateTime pickupDate;
        private string humanCart = string.Empty;
        private string customerAbbreviation = string.Empty;
        private string autoReportFilePath = string.Empty;
        private string reportDirectoryPath = string.Empty;

        private string csrNumber = string.Empty;
        private CSRTypeEnums cSRTypeName;
        private StringBuilder eventDetails = new StringBuilder();
        //private string plantName = string.Empty;

        private string createdBy = string.Empty;
        private string eventTime = string.Empty;
        private string eventdescription = string.Empty;
        private string assignedTo = string.Empty;
        private string requestedBy = string.Empty;


        //Added by Umesh to show separate carts and bags count on DM
        private int cartsCount = 0;
        private int bagCount = 0;


        //DM file name structure change
        private int totalNetWt = 0;

        private string dMPartialFileName = string.Empty;

        private string csrCCEmailids = string.Empty;

        //Added by Umesh on 19/10/2023
        private string directTransferNumber = string.Empty;

        private string mailSubject = string.Empty;

        #endregion Private variables

        #region Public properties


        public int CartId { get; set; }
        public string MailSubject
        {
            set
            {
                this.mailSubject = value;
            }
            get
            {
                return this.mailSubject;
            }
        }

        public string CreatedBy
        {
            set
            {
                this.createdBy = value;
            }
            get
            {
                return this.createdBy;
            }
        }

        public string RequestedBy
        {
            set
            {
                this.requestedBy = value;
            }
            get
            {
                return this.requestedBy;
            }
        }

        public string EventTime
        {
            set
            {
                this.eventTime = value;
            }
            get
            {
                return this.eventTime;
            }
        }

        public string EventDescription
        {
            set
            {
                this.eventdescription = value;
            }
            get
            {
                return this.eventdescription;
            }
        }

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

        public DataSet DsReportData
        {
            set
            {
                this.dsReportData = value;
            }
            get
            {
                return this.dsReportData;
            }
        }

        public List<ReportParameter> ReportParameters
        {
            set
            {
                this.objReportParameters = value;
            }
            get
            {
                return this.objReportParameters;
            }
        }

        public string DMNumber
        {
            set
            {
                this.dMNumber = value;
            }
            get
            {
                return this.dMNumber;
            }
        }

        public string IncomingSoilNumber
        {
            set
            {
                this.incomingSoilNumber = value;
            }
            get
            {
                return this.incomingSoilNumber;
            }
        }

        public string CustomerName
        {
            set
            {
                this.customerName = value;
            }
            get
            {
                return this.customerName;
            }
        }

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

        public int DivisionID
        {
            set
            {
                this.divisionID = value;
            }
            get
            {
                return this.divisionID;
            }
        }

        public int WeighmasterID
        {
            set
            {
                this.weighmasterID = value;
            }
            get
            {
                return this.weighmasterID;
            }
        }

        public int DriverID
        {
            set
            {
                this.driverID = value;
            }
            get
            {
                return this.driverID;
            }
        }

        public int LoadedCarts
        {
            set
            {
                this.loadedCarts = value;
            }
            get
            {
                return this.loadedCarts;
            }
        }

        public int EmptyCarts
        {
            set
            {
                this.emptyCarts = value;
            }
            get
            {
                return this.emptyCarts;
            }
        }

        public DateTime DeliveryDateTime
        {
            set
            {
                this.deliveryDateTime = value;
            }
            get
            {
                return this.deliveryDateTime;
            }
        }

        public string DeliveryDateTimeDMPrint
        {
            set
            {
                this.deliveryDateTimeDMPrint = value;
            }
            get
            {
                return this.deliveryDateTimeDMPrint;
            }
        }

        public string Hrs
        {
            set
            {
                this.hrs = value;
            }
            get
            {
                return this.hrs;
            }
        }

        public string Mins
        {
            set
            {
                this.mins = value;
            }
            get
            {
                return this.mins;
            }
        }

        public string AmPm
        {
            set
            {
                this.amPm = value;
            }
            get
            {
                return this.amPm;
            }
        }

        public string CctFileName
        {
            set
            {
                this.cctFileName = value;
            }
            get
            {
                return this.cctFileName;
            }
        }

        public string CCTNumber
        {
            set
            {
                this.cctNumber = value;
            }
            get
            {
                return this.cctNumber;
            }
        }

        public bool PrintStatus
        {
            set
            {
                this.printStatus = value;
            }
            get
            {
                return this.printStatus;
            }
        }

        public int RoomsQtyForConsolidatedIL
        {
            set
            {
                this.roomsQtyForConsolidatedIL = value;
            }
            get
            {
                return this.roomsQtyForConsolidatedIL;
            }
        }

        public string OperationMode
        {
            set
            {
                this.operationMode = value;
            }
            get
            {
                return this.operationMode;
            }
        }

        public DateTime PickUpDateTime
        {
            set
            {
                this.pickUpDateTime = value;
            }
            get
            {
                return this.pickUpDateTime;
            }
        }

        public string PickUpTime
        {
            set
            {
                this.pickupTime = value;
            }
            get
            {
                return this.pickupTime;
            }
        }

        public DateTime PickUpDate
        {
            set
            {
                this.pickupDate = value;
            }
            get
            {
                return this.pickupDate;
            }
        }

        public string Humancart
        {
            set
            {
                this.humanCart = value;
            }
            get
            {
                return this.humanCart;
            }
        }
        public int TotalNumberOfCarts
        {
            set
            {
                this.TotalNumberOfCarts = value;
            }
            get
            {
                return this.TotalNumberOfCarts;
            }
        }        
        public bool IsCTRReportEnabledForCustomer
        {
            set
            {
                this.isCTRReportEnabledForCustomer = value;
            }
            get
            {
                return this.isCTRReportEnabledForCustomer;
            }
        }

        public string customerCode
        {
            set
            {
                this.customerAbbreviation = value;
            }
            get
            {
                return this.customerAbbreviation;
            }
        }

        public string CSRNumber
        {
            set
            {
                this.csrNumber = value;
            }
            get
            {
                return this.csrNumber;
            }
        }

        public CSRTypeEnums CSRTypeName
        {
            set
            {
                this.cSRTypeName = value;
            }
            get
            {
                return this.cSRTypeName;
            }
        }
        public StringBuilder EventDetails
        {
            set
            {
                this.eventDetails = value;
            }
            get
            {
                return this.eventDetails;
            }
        }

        public string EventAssignedTo
        {
            set
            {
                this.assignedTo = value;
            }
            get
            {
                return this.assignedTo;
            }
        }
        public int CartsCount
        {
            set
            {
                this.cartsCount = value;
            }
            get
            {
                return this.cartsCount;
            }
        }

        public int BagsCount
        {
            set
            {
                this.bagCount = value;
            }
            get
            {
                return this.bagCount;
            }
        }

        public int TotalNetWt
        {
            set
            {
                this.totalNetWt = value;
            }
            get
            {
                return this.totalNetWt;
            }
        }

        public string DMPartialFileName
        {
            set
            {
                this.dMPartialFileName = value;
            }
            get
            {
                return this.dMPartialFileName;
            }
        }
        public string CsrCCEmailids
        {
            set
            {
                this.csrCCEmailids = value;
            }
            get
            {
                return this.csrCCEmailids;
            }
        }

        public string DirectTransferNumber
        {
            set
            {
                this.directTransferNumber = value;
            }
            get
            {
                return this.directTransferNumber;
            }
        }
        public int PrintCallingOpt { get; set; }
        //public string PlantName
        //{
        //    set
        //    {
        //        this.plantName = value;
        //    }
        //    get
        //    {
        //        return this.plantName;
        //    }
        //}

        #endregion Public properties

        #region Constructors

        public ReportViewerForm(int callOpt)
        {
            InitializeComponent();
            this.callOption = callOpt;
        }

        #endregion Constructors


        #region Functions

        private bool CheckIfLogged()
        {
            bool isLogged = false;

            DataTable dtEmailed = BL.EmailLog.EmailLogSelectSingleManifest(this.dMNumber);

            if ((dtEmailed != null) && (dtEmailed.Rows.Count > 0))
            {
                isLogged = true;
            }

            return isLogged;
        }

        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallDMReport()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsRoomItemsByWeight", this.dsReportData.Tables[0]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsRoomItemsByQty", this.dsReportData.Tables[1]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsSpaItemsByWeight", this.dsReportData.Tables[2]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsSpaItemsByQty", this.dsReportData.Tables[3]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsFAndBItemsByWeight", this.dsReportData.Tables[4]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsFAndBItemsByQty", this.dsReportData.Tables[5]));
            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsLinenItems", this.dsReportData.Tables[6]));
        }

        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallCartTracking()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsCartTracking", this.dsReportData.Tables[0]));

            this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

            //if customer is select All or single customer
            //

            if (!string.IsNullOrEmpty(this.customerAbbreviation) && this.isCTRReportEnabledForCustomer)
            {

                if (this.customerID != 0)
                {
                    //Added by Umesh on 9-May 2022 for getting the CTR Report Path
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                    if (this.ReportName == ReportNameEnum.CartTracking)
                    {
                        //Umesh : customerwise path change
                        //this.autoReportFilePath = Application.StartupPath + "\\PDF\\" + this.customerAbbreviation + "\\";
                        //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.CustomerName + "\\" + this.customerAbbreviation + " Cart Tracking (CTR)";
                        //Get the month and Year Name
                        string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");      
                        //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.CustomerName + "\\" + this.customerAbbreviation + " Cart Tracking (CTR)";

                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);
                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);
                        this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Miscellaneous" + "\\Reports" + "\\Cart Tracking\\ ";
                    }

                    DataTable dt = this.dsReportData.Tables[0];
                    int currentValue = 0;
                    int highestValue = 0;
                    //int nOfDays = 0;
                    int count = 0;
                    //int checkMoreThanSixtyDays = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                        if (currentValue > highestValue)
                        {
                            highestValue = currentValue;    
                        }
                    }
                    foreach (DataRow row in dt.Rows)
                    {
                        currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                        if (highestValue == currentValue)
                        {
                            count = count + 1;
                        }
                    }
                    string pdfPath = this.autoReportFilePath;

                    if (!Directory.Exists(pdfPath))
                    {
                        Directory.CreateDirectory(pdfPath);
                    }

                    byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                    cctFileName = "CTR " + this.customerAbbreviation + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + this.dsReportData.Tables[0].Rows.Count + " " + count + "@" + highestValue + ".pdf";  //CTR T 2022-03-20 14..06 47 1@161.pdf

                    FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Close();
                    fs.Dispose();
                }
            }
        }

        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public void PrintCartTrackingReportForAllCustomers()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            }
            catch (Exception ex)
            {

                var test = ex.Message;
            }
            // Pass parameters to report


            try
            {
                this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsCartTracking", this.dsReportData.Tables[0]));

                this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                if (!string.IsNullOrEmpty(this.customerAbbreviation) && this.isCTRReportEnabledForCustomer)
                {

                    if (this.customerID != 0)
                    {
                        //Added by Umesh on 9-May 2022 for getting the CTR Report Path
                        this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                        if (this.ReportName == ReportNameEnum.CartTracking)
                        {
                            //Umesh : customerwise path change
                            //this.autoReportFilePath = Application.StartupPath + "\\PDF\\" + this.customerAbbreviation + "\\";
                            //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerAbbreviation + " Cart Tracking (CTR)" + "\\";
                           
                            //commented on 17/11/2022
                            string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");


                            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                               Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                            if (testfilePath.Length > 10)
                            {
                                testfilePath = testfilePath.Remove(testfilePath.Length - 9);
                            }

                            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Reports" + "\\Cart Tracking\\ ";

                            //string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                            //   Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true) + "\\" + customerName + "\\" + this.IncomingSoilNumber;

                        }

                        DataTable dt = this.dsReportData.Tables[0];
                        int currentValue = 0;
                        int highestValue = 0;
                        //int nOfDays = 0;
                        int count = 0;
                        //int checkMoreThanSixtyDays = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                            if (currentValue > highestValue)
                            {
                                highestValue = currentValue;
                            }
                        }
                        foreach (DataRow row in dt.Rows)
                        {
                            currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                            if (highestValue == currentValue)
                            {
                                count = count + 1;
                            }
                        }
                        string pdfPath = this.autoReportFilePath;

                        if (!Directory.Exists(pdfPath))
                        {
                            Directory.CreateDirectory(pdfPath);
                        }

                        byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                        cctFileName = "CTR " + this.customerAbbreviation + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + this.dsReportData.Tables[0].Rows.Count + " " + count + "@" + highestValue + ".pdf";  //CTR T 2022-03-20 14..06 47 1@161.pdf

                        FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();
                        fs.Dispose();
                    }
                }
                else
                {
                    if (this.customerID != 0)
                    {
                        //Added by Umesh on 9-May 2022 for getting the CTR Report Path
                        this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);

                        if (this.ReportName == ReportNameEnum.CartTracking)
                        {
                            //Umesh : customerwise path change
                            //this.autoReportFilePath = Application.StartupPath + "\\PDF\\" + this.customerAbbreviation + "\\";
                            //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerAbbreviation + " Cart Tracking (CTR)" + "\\";
                            string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");

                            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                               Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                            testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                            //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Miscellaneous" + "\\Reports" + "\\Cart Tracking\\ ";
                            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Reports" + "\\Cart Tracking\\ ";

                        }

                        DataTable dt = this.dsReportData.Tables[0];
                        int currentValue = 0;
                        int highestValue = 0;
                        //int nOfDays = 0;
                        int count = 0;
                        //int checkMoreThanSixtyDays = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                            if (currentValue > highestValue)
                            {
                                highestValue = currentValue;
                            }
                        }
                        foreach (DataRow row in dt.Rows)
                        {
                            currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                            if (highestValue == currentValue)
                            {
                                count = count + 1;
                            }
                        }
                        string pdfPath = this.autoReportFilePath;

                        if (!Directory.Exists(pdfPath))
                        {
                            Directory.CreateDirectory(pdfPath);
                        }

                        byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                        cctFileName = "CTR " + this.customerAbbreviation + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + this.dsReportData.Tables[0].Rows.Count + " " + count + "@" + highestValue + ".pdf";  //CTR T 2022-03-20 14..06 47 1@161.pdf

                        FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Close();
                        fs.Dispose();
                    }
                    }
                }
            catch(Exception ex)
            {
                this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsCartTracking", this.dsReportData.Tables[0]));

                var test = ex.Message;
            }
            
            
        }


        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public void PrintHangerTrackingReportForAllCustomers()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            }
            catch (Exception ex)
            {

                var test = ex.Message;
            }
            // Pass parameters to report


            try
            {
                this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsHangerTracking", this.dsReportData.Tables[0]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }


        }


        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallCartHistory()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "DataSet1", this.dsReportData.Tables[0]));
        }

        private void CallHangerHistory()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "DataSet1", this.dsReportData.Tables[0]));
        }
        private void CallLinenItemListReport()
        {
            try
            {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                    new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dsCartTracking", this.dsReportData.Tables[0]));

            }
            catch(Exception ex){
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void GetRewashLinenItemsReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsCartTracking", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "dsCleanShippingData", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void GetReclaimComparisonReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsAttemptReclaimData", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "dsCartPackerReclaimedData", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void GetNewLinenComparisonReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsAttemptReclaimData", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "dsCartPackerReclaimedData", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallDiscardItemListReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsCartTracking", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dtCleanShippingData", this.dsReportData.Tables[1]));

                //dtCleanShippingSummary


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallDiscardForAllCustomersReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "DiscardForAllCustomers", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "DataSet1", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void CallCustomerWeeklyCommunicationSummaryReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "CustomerWeeklyCommunicationSummary", this.dsReportData.Tables[0]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallDiscardItemListReportNew()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsCartTracking", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dtCleanShippingData", this.dsReportData.Tables[1]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dtCleanShippingCostCenterWise", this.dsReportData.Tables[2]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dtTotalCleanShippingByItem", this.dsReportData.Tables[3]));
                
                //dtCleanShippingSummary


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallRewashByCategoryReport()
        {
            try
            {
                // Pass parameters to report
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsRewashByCategory", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                        new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dsCleanShippingData", this.dsReportData.Tables[1]));


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        /// <summary>
        /// Created to split LoadReport() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallDMNew()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "RptDMViewSelect", this.dsReportData.Tables[0]));

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dtItemSummary", this.dsReportData.Tables[1]));

        }

        /// <summary>
        /// Created By: Ravi k      Date:19th Dec 2012
        /// Remarks: Functions creates and sends an email if it the first to generate a
        ///          DM without asking the user to manually select email ID's.
        /// Modified By: Ravi K     Date: 09th Mar 2013
        /// Remarks: Added an if condition to accomodate the Incoming soil Pickup Details
        ///          for the Incoming Soil Report.
        /// Modified By : Ravi K        Date: 17th Apr 2013
        /// Remarks     : Added Variables for Division Wise Cart Count and the Pcikup Time
        ///               to display in the Subject Line for IL PickUp Report
        ///               to make it consistent with that of the DM Report
        /// </summary>
        public void createPDFandSendEmail()
        {
            try
            {
                bool isPDFCreated = false;

                if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                {
                    isPDFCreated = true;
                }
                else
                {
                    isPDFCreated = this.CreatePDF();
                }

                if (isPDFCreated)
                {
                    SelectEmailIDsForm objSelectEmailIDsForm = new SelectEmailIDsForm();
                    if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
                    {
                        objSelectEmailIDsForm.ReportName = this.ReportName;
                        objSelectEmailIDsForm.ISPickupNumber = this.IncomingSoilNumber;
                        objSelectEmailIDsForm.FilePath = this.filePath;
                        objSelectEmailIDsForm.CustomerID = this.customerID;
                        objSelectEmailIDsForm.DivisionID = this.divisionID;
                        objSelectEmailIDsForm.CustomerName = this.customerName;
                        objSelectEmailIDsForm.WeighmasterID = this.weighmasterID;
                        objSelectEmailIDsForm.DriverID = this.driverID;
                        objSelectEmailIDsForm.PickUpDate = Convert.ToDateTime(this.PickUpDate);
                        objSelectEmailIDsForm.PickUpTime = this.PickUpTime;
                        objSelectEmailIDsForm.PickUpDateTime = this.PickUpDateTime;
                        objSelectEmailIDsForm.LoadedCarts = this.LoadedCarts;
                        objSelectEmailIDsForm.EmailSentScreen = "Incoming Soil";
                    }
                    else if (this.ReportName == ReportNameEnum.CustomerServiceRequest )
                    {
                        objSelectEmailIDsForm.ReportName = this.ReportName;
                        objSelectEmailIDsForm.CustomerID = this.customerID;
                        objSelectEmailIDsForm.DivisionID = this.divisionID;
                        objSelectEmailIDsForm.CustomerName = this.customerName;
                        objSelectEmailIDsForm.isCSRMail = true;
                        objSelectEmailIDsForm.FilePath = this.filePath;
                        objSelectEmailIDsForm.CSRNumber = this.csrNumber;
                        objSelectEmailIDsForm.CSRStatus = this.cSRTypeName;
                        objSelectEmailIDsForm.EventDetails = this.eventDetails;
                        objSelectEmailIDsForm.CreatedBy = this.createdBy;
                        objSelectEmailIDsForm.EventTime = this.eventTime;
                        objSelectEmailIDsForm.EventDescription = this.EventDescription;
                        objSelectEmailIDsForm.EmailTypeEnum = EmailTypesEnum.customerService;
                        objSelectEmailIDsForm.EventAssignedTo = this.assignedTo;
                        objSelectEmailIDsForm.CsrCCEmailids = this.csrCCEmailids;
                        objSelectEmailIDsForm.MailSubject = this.mailSubject;
                    }
                    else if (this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU)
                    {
                        objSelectEmailIDsForm.DirectTransferNumber = this.directTransferNumber;
                        objSelectEmailIDsForm.FilePath = this.filePath;
                        objSelectEmailIDsForm.CustomerID = this.customerID;
                        objSelectEmailIDsForm.DivisionID = this.divisionID;
                        objSelectEmailIDsForm.CustomerName = this.customerName;
                        objSelectEmailIDsForm.DeliveryDateTime = this.deliveryDateTime;
                        objSelectEmailIDsForm.Hrs = this.hrs;
                        objSelectEmailIDsForm.Mins = this.mins;
                        objSelectEmailIDsForm.ManifestAmPm = this.amPm;
                        objSelectEmailIDsForm.LoadedCarts = this.loadedCarts;
                        objSelectEmailIDsForm.EmptyCarts = this.emptyCarts;
                        objSelectEmailIDsForm.WeighmasterID = this.weighmasterID;
                        objSelectEmailIDsForm.DriverID = this.driverID;
                        objSelectEmailIDsForm.EmailSentScreen = this.Text;
                        objSelectEmailIDsForm.ReportName = this.ReportName;
                    }
                    else if(this.ReportName == ReportNameEnum.RetiredCartWarning)
                    {
                        objSelectEmailIDsForm.DMNumber = this.dMNumber;
                        objSelectEmailIDsForm.FilePath = this.filePath;
                        objSelectEmailIDsForm.CustomerID = this.customerID;
                        objSelectEmailIDsForm.DivisionID = this.divisionID;
                        objSelectEmailIDsForm.CustomerName = this.customerName;
                        objSelectEmailIDsForm.DeliveryDateTime = this.deliveryDateTime;
                        objSelectEmailIDsForm.Hrs = this.hrs;
                        objSelectEmailIDsForm.Mins = this.mins;
                        objSelectEmailIDsForm.ManifestAmPm = this.amPm;
                        objSelectEmailIDsForm.LoadedCarts = this.loadedCarts;
                        objSelectEmailIDsForm.EmptyCarts = this.emptyCarts;
                        objSelectEmailIDsForm.WeighmasterID = this.weighmasterID;
                        objSelectEmailIDsForm.DriverID = this.driverID;
                        objSelectEmailIDsForm.EmailSentScreen = this.Text;
                        objSelectEmailIDsForm.ReportName = this.ReportName;
                        objSelectEmailIDsForm.EventDescription = this.EventDescription;
                    }
                    else
                    {
                        objSelectEmailIDsForm.DMNumber = this.dMNumber;
                        objSelectEmailIDsForm.FilePath = this.filePath;
                        objSelectEmailIDsForm.CustomerID = this.customerID;
                        objSelectEmailIDsForm.DivisionID = this.divisionID;
                        objSelectEmailIDsForm.CustomerName = this.customerName;
                        objSelectEmailIDsForm.DeliveryDateTime = this.deliveryDateTime;
                        objSelectEmailIDsForm.Hrs = this.hrs;
                        objSelectEmailIDsForm.Mins = this.mins;
                        objSelectEmailIDsForm.ManifestAmPm = this.amPm;
                        objSelectEmailIDsForm.LoadedCarts = this.loadedCarts;
                        objSelectEmailIDsForm.EmptyCarts = this.emptyCarts;
                        objSelectEmailIDsForm.WeighmasterID = this.weighmasterID;
                        objSelectEmailIDsForm.DriverID = this.driverID;
                        objSelectEmailIDsForm.EmailSentScreen = this.Text;
                        objSelectEmailIDsForm.ReportName = this.ReportName;
                    }

                    if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                    {
                        objSelectEmailIDsForm.ShowDialog();
                    }
                    else
                    {
                        if (!objSelectEmailIDsForm.sendAutoEmail())
                        {
                            objSelectEmailIDsForm.ShowDialog();
                        }

                        objSelectEmailIDsForm.Dispose();

                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function calls IS report
        /// Created By  : Suvarna S.    Date : 03-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        //private void CallISReport()
        //{
        //    // Pass parameters to report
        //    this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

        //    this.rptViewer.LocalReport.DataSources.Add(
        //           new Microsoft.Reporting.WinForms.ReportDataSource(
        //               "IS", this.dsReportData.Tables[0]));

        //    if (this.customerName != "<All>")
        //    {
        //        //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Receiving (PU)" + "\\";
        //        string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");      
        //        if (this.divisionID != 0)
        //        {
        //            string divisionName = "";
        //            if (this.divisionID == 1)
        //                divisionName = "Rooms";
        //            if (this.divisionID == 2)
        //                divisionName = "F&B";
        //            if (this.divisionID == 3)
        //                divisionName = "Spa";

        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //                  Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

        //            testfilePath = testfilePath.Remove(testfilePath.Length - 9);


        //            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Pick-ups\\ ";

        //        }
        //        else
        //        {
        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //         Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

        //            testfilePath = testfilePath.Remove(testfilePath.Length - 9);

        //            //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers" + "\\Reports" + "\\Pick-ups\\ ";
        //            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers\\ ";
        //        }

        //        if (!Directory.Exists(this.autoReportFilePath.Trim()))
        //        {
        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //                      Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

        //            this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

        //        }

        //        byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

        //        cctFileName = "SR " + this.customerCode + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

        //        FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
        //        fs.Write(bytes, 0, bytes.Length);
        //        fs.Close();
        //        fs.Dispose();
        //    }
        //    else
        //    {

        //        //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Receiving (PU)" + "\\";
        //        string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
        //        if (this.divisionID != 0)
        //        {
        //            string divisionName = "";
        //            if (this.divisionID == 1)
        //                divisionName = "Rooms";
        //            if (this.divisionID == 2)
        //                divisionName = "F&B";
        //            if (this.divisionID == 3)
        //                divisionName = "Spa";

        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //                  Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    
        //            testfilePath = testfilePath.Remove(testfilePath.Length - 9);


        //            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - " + divisionName + "\\ ";
        //        }
        //        else
        //        {
        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //                                      Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

        //            testfilePath = testfilePath.Remove(testfilePath.Length - 9);

        //            this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - All Cost Centers\\ ";
        //            //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Miscellaneous" + "\\Reports" + "\\";
        //        }


        //        if (!Directory.Exists(this.autoReportFilePath.Trim()))
        //        {
        //            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
        //                      Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

        //            this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

        //        }


        //        byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

        //        cctFileName = "SR " + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

        //        FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
        //        fs.Write(bytes, 0, bytes.Length);
        //        fs.Close();
        //        fs.Dispose();
        //    }
        //}


        private void CallISReport()
        {
            // Set report parameters
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            // Set data source
            this.rptViewer.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("IS", this.dsReportData.Tables[0]));

            // Determine file path
            string monthYear = DateTime.Now.ToString("yyyyMMM");
            string divisionName = GetDivisionName(this.divisionID);
            string basePath = GetBaseFilePath();

            if (string.IsNullOrEmpty(basePath))
            {
                // Handle the case where basePath is blank or invalid
                throw new InvalidOperationException("Base file path is not configured correctly.");
            }

            if (this.divisionID == 0)
            {
                divisionName = "All Cost Centers";
            }

            if (this.customerName != "<All>")
            {
                this.autoReportFilePath = Path.Combine(basePath, ConfigurationManager.AppSettings["CustomerWiseFolder"], monthYear, this.customerName, "Cost Centers", divisionName, "Reports", "Pick-ups");
                if (this.divisionID == 0)
                {
                    this.autoReportFilePath = Path.Combine(basePath , ConfigurationManager.AppSettings["CustomerWiseFolder"], monthYear, this.customerName, divisionName);
                }

                cctFileName = "SR " + this.customerCode + " " + DateTime.Now.ToString("yyyy-MM-dd HH.mm") + ".pdf";
            }
            else
            {
                string customerFolder = string.IsNullOrEmpty(divisionName) ? "All Customers - All Cost Centers" : "All Customers - " + divisionName;
                this.autoReportFilePath = Path.Combine(basePath , ConfigurationManager.AppSettings["CustomerWiseFolder"], monthYear, customerFolder);
                cctFileName = "SR " + DateTime.Now.ToString("yyyy-MM-dd HH.mm") + ".pdf";
            }

            // Ensure directory exists or set a fallback path
            if (!Directory.Exists(this.autoReportFilePath))
            {
                Directory.CreateDirectory(this.autoReportFilePath);
            }

            // Render report to PDF and save to file
            //byte[] bytes = this.rptViewer.LocalReport.Render("PDF");
           // SaveReportToFile(bytes, this.autoReportFilePath, cctFileName);
            //MessageBox.Show("File Saved at -" + Path.Combine(this.autoReportFilePath, cctFileName));
        }

        private string GetDivisionName(int divisionID)
        {
            switch (divisionID)
            {
                case 1: return "Rooms";
                case 2: return "F&B";
                case 3: return "Spa";
                case 0: return "All";
                default: return "";
            }
        }

        private string GetBaseFilePath()
        {
            string testFilePath = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

            // Check if the length of testFilePath is sufficient
            if (string.IsNullOrEmpty(testFilePath) || testFilePath.Length < 9)
            {
                // Handle the invalid testFilePath case
                return string.Empty; // or throw an exception, return a default path, etc.
            }

            return testFilePath.Remove(testFilePath.Length - 9);
        }

        private void SaveReportToFile(byte[] bytes, string path, string fileName)
        {
            string fullPath = Path.Combine(path, fileName);
            using (FileStream fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                fs.Write(bytes, 0, bytes.Length);
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 24th Jun 2013
        /// Remarks: CallConsolidateCleanShipping function  generates
        ///          report for Consolidate Clean Shipping  
        /// </summary>
        private void CallConsolidateCleanShipping()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "RptConsolidatedCleanShipping", this.dsReportData.Tables[0]));

            if (this.customerName != "<All>")
            {

                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                if (this.divisionID != 0)
                {
                    string divisionName = "";
                    if (this.divisionID == 1)
                        divisionName = "Rooms";
                    if (this.divisionID == 2)
                        divisionName = "F&B";
                    if (this.divisionID == 3)
                        divisionName = "Spa";

                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Deliveries\\ ";
                }
                else
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                    //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers" + "\\Reports" + "\\Deliveries\\ ";
                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers\\ ";
                }

                //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Clean Shipping (DM)" + "\\";

                if (!Directory.Exists(this.autoReportFilePath.Trim()))
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                }


                byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                cctFileName = "CS " + this.customerCode + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
                fs.Dispose();
            }
            else
            {
                if (this.customerName != "<All>")
                {

                    string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                    if (this.divisionID != 0)
                    {
                        string divisionName = "";
                        if (this.divisionID == 1)
                            divisionName = "Rooms";
                        if (this.divisionID == 2)
                            divisionName = "F&B";
                        if (this.divisionID == 3)
                            divisionName = "Spa";

                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                        this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - " + divisionName + "\\ ";
                    }
                    else
                    {
                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                        this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - All Cost Centers\\ ";
                        //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Miscellaneous" + "\\Reports" + "\\";
                    }


                    //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Clean Shipping (DM)" + "\\";

                    if (!Directory.Exists(this.autoReportFilePath.Trim()))
                    {
                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                                  Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                    }


                    byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                    cctFileName = "CS " + this.customerCode + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                    FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Close();
                    fs.Dispose();
                }
            }
        }

        /// <summary>
        /// Function calls Cart Manual transfer report
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallCartManualTransfer()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "DataSet1", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls Instances Of DM item references report
        /// by Linen Item.
        /// Created By  : Ravi K.    Date : 21st Nov 2013
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallProductionbyLinenItem()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsDmItemReferences", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls Instances Of DM item references report
        /// by Linen Category
        /// Created By  : Ravi K.    Date : 21st Nov 2013
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallProductionbyLinenCategory()
        {
            //Added try catch block for debugging the error
            try
            {
                // Pass parameters to report


                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "dsDmItemReferences", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
           
        }

        /// <summary>
        /// Function calls report having cart references on DM
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallCartDMReferences()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsCartReferences", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls report having cart references having combined dept items
        /// Created By  : Suvarna S.    Date : 02-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallCartsWithCombinedDepts()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsCartReferences", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Function calls variance representation of an item by weight report
        /// Created By  : Suvarna S.    Date : 24-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallVarianceRepresentationOfAnItemByWeight()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsVarianceRepresentation", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Written By: Ravi K      Date: 08th Mar 2013
        /// Remarks: written to call the Report for the Incoming Soil
        /// </summary>
        private void CallISSinglePickUpRecord()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource("ISSinglePickUpByIS", this.dsReportData.Tables[0]));
        }

        private void CallDirectTransferPUReceipt()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource("ISSinglePickUpByIS", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Written by: Ravi K      Date: 14th Nov 2013
        /// Remarks: Calls the ReportViewer to Display the Report 
        ///          Data for the Soil Clean Correlation Report.
        /// </summary>
        private void CallSoilCleanCorrelation()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);
            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "SoilCleanCorrelationReport", this.dsReportData.Tables[0]));
            if (this.customerName != "<All>")
            {
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                if (this.divisionID != 0)
                {
                    string divisionName = "";
                    if (this.divisionID == 1)
                        divisionName = "Rooms";
                    if (this.divisionID == 2)
                        divisionName = "F&B";
                    if (this.divisionID == 3)
                        divisionName = "Spa";

                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Soil-Clean Correlation\\ ";
                }
                else
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                    //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers" + "\\Reports" + "\\Soil-Clean Correlation\\ ";
                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\All Cost Centers\\ ";
                }


                if (!Directory.Exists(this.autoReportFilePath.Trim()))
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                }

                //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Clean Correlation (SCC)" + "\\";
                //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Clean Correlation (SCC)" + "\\";
                byte[] bytes = this.rptViewer.LocalReport.Render("PDF");
                cctFileName = "SCR " + this.customerCode + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";
                FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
                fs.Dispose();
            }
            else
            {
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                if (this.divisionID != 0)
                {
                    string divisionName = "";
                    if (this.divisionID == 1)
                        divisionName = "Rooms";
                    if (this.divisionID == 2)
                        divisionName = "F&B";
                    if (this.divisionID == 3)
                        divisionName = "Spa";

                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - " + divisionName + "\\ ";
                }
                else
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    testfilePath = testfilePath.Remove(testfilePath.Length - 9);


                    this.autoReportFilePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + "All Customers - All Cost Centers\\ ";
                    //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + this.customerName + "\\Miscellaneous" + "\\Reports" + "\\";
                }


                if (!Directory.Exists(this.autoReportFilePath.Trim()))
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    this.autoReportFilePath = testfilePath + "//" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";

                }

                //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Clean Correlation (SCC)" + "\\";
                //this.autoReportFilePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Clean Correlation (SCC)" + "\\";
                byte[] bytes = this.rptViewer.LocalReport.Render("PDF");
                cctFileName = "SCR " + " " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";
                FileStream fs = new FileStream(this.autoReportFilePath + cctFileName, FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
                fs.Dispose();
            }

        }

        /// <summary>
        /// Written by: Ravi K      Date: 11th Dec 2013
        /// Remarks: Calls the ReportViewer to Display the Report 
        ///          Data for the CartLocationSummary Report.
        /// </summary>
        private void CallGetCartLocationSummary()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "dsCartTrackingByLocationSummary", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Created by: Ravi K      Date: 06th Jan 2014
        /// Remarks: Passes the dataset for generating the Key Items
        ///          Evaluator Report.
        /// </summary>
        private void CallKeyItemsEvaluator()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "KeyItemsReport", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Created by: Ravi K      Date: 17th Jan 2014
        /// Remarks: Passes the dataset for generating the Discard Ticket.        
        /// </summary>
        private void CallDiscardTicket()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "DiscardLinenItemRpt", this.dsReportData.Tables[0]));

            //string pdfPath = Application.StartupPath + "\\Cart Tickets\\";

            string pdfPath = Application.StartupPath + "\\Cart Tickets\\Cart Contents\\";


            //Added by Umesh on 21/03/2023
            if (Convert.ToInt32(this.humanCart) < 0)
            {
                pdfPath = Application.StartupPath + "\\Cart Tickets\\Bag Contents\\";
            }
            else
            {
                pdfPath = Application.StartupPath + "\\Cart Tickets\\Cart Contents\\";
            }

            if (!Directory.Exists(pdfPath))
            {
                Directory.CreateDirectory(pdfPath);
            }

            byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

            //Modified By Ravi K as per the Task assigned over skype on 10th Dec 2012
            //Modified ByRavi K on 24th Jun 2013 by adding an if condition to bifercate the 
            //file naming pattern for Soil Receiving Ticket.
            if (this.reportName == ReportNameEnum.DiscardLinenTicket)
            {
               //Added by Umesh on 02/07/2023
                //As per requirement from Richard, to add customer code in CCT file name
                if ( this.customerID != 0)
                {
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                    cctFileName = this.CCTNumber + " " + this.customerAbbreviation + " #" + this.CartId + " " + ".pdf";
                }
                else
                {
                    cctFileName = this.CCTNumber + " #" + this.CartId + " " + ".pdf";
                }

            }
            FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
            fs.Dispose();
            // Print PDF
            this.PrintCCT(pdfPath + cctFileName, this.dsReportData.Tables[0]);
        }

        /// <summary>
        /// Created By: Ravi K      Date: 31st Jan 2014
        /// Remarks: function call to fetch the dataa for the scan activity report data 
        ///          for the scanne Track Items.
        /// </summary>
        private void CallScanActivity()
        {
            // Pass parameters to report
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "ScanActivityReportData", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Created By: Ravi K      Date:14th May 2014
        /// Remarks: Pass the report Dataset to the Report for the
        ///          TI Batch Status.
        /// </summary>
        private void CallScannedTrackedItemsBatchStatus()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "TrackedItemsBatchStatusReport", this.dsReportData.Tables[0]));
        }

        /// <summary>
        /// Created By: Ravi K      Date: 22nd May 2014
        /// Remarks: Function Passes the parameters to the TI History Report.
        /// </summary>
        private void CallScannedTrackedItemsHistory()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "TrackedItemsHistoryReport", this.dsReportData.Tables[0]));
        }



        private void ConfigureA4CenteredReport(ReportViewer reportViewer)
        {
            PrinterSettings printerSettings = new PrinterSettings();
            PageSettings pageSettings = new PageSettings(printerSettings);

            // A4 = 8.27 x 11.69 inches (100th of an inch)
            pageSettings.PaperSize = new PaperSize("custom", 900, 1165);

            // Set small margins
            pageSettings.Margins = new Margins(90, 0, 10, 10); // 0.1 inch margins

            // Apply to report
            reportViewer.SetPageSettings(pageSettings);

            // Optional: refresh report after setting page size
            reportViewer.RefreshReport();
        }



        
 

        /// <summary>
        /// Function resets reportviewer and calls appropriate report in it.
        /// Created By  : Suvarna S.    Date : 27-Apr-2011
        /// Modified By : Ravi k        Date : 28th Dec 2012
        /// Mod Reason  : Added a Button for Print DM
        /// </summary>
        private void LoadReport()
        {
            if (this.callOption == 1)
            {
                this.pnlEmail.Visible = true;
                //this.pnlPrintDM.Visible = false;
                this.Size = new Size(865, 713);

            }
            else
            {
                //Included Scan activity Report to Display the report in
                //landscape mode.
                switch (reportName)
                {
                    case ReportNameEnum.CartTracking:
                    case ReportNameEnum.ProductionbyLinenCategory:
                    case ReportNameEnum.AbusedDiscardsReport:
                    case ReportNameEnum.WearOutDiscardsReport:
                    case ReportNameEnum.NewLinenReport:
                    //added by Yogesh Gugale 29-June-2019 added the new 3 reports which work as NewLinenReport
                    case ReportNameEnum.HypoallergenicReport:
                    case ReportNameEnum.InventoryReport:
                    case ReportNameEnum.SoilCountsReport:
                    case ReportNameEnum.TrackedItemsScanActivity:
                        this.pnlEmail.Visible = false;
                        this.pnlViewer.Size = new Size(956, 653);
                        this.Size = new Size(956, 713);
                        break;

                    default:
                        this.pnlEmail.Visible = false;
                        this.pnlViewer.Size = new Size(806, 690);
                        this.Size = new Size(826, 733);
                        break;
                }
            }

            int x = Screen.PrimaryScreen.Bounds.Width - this.Width;
            int y = Screen.PrimaryScreen.Bounds.Height - this.Height;

            this.Location = new Point(x / 2, (y / 2) - 18);

            this.dirPath = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

           

            //Added a new condition for CCT Print Path to Print the Report thru Cart Packer Screen by Ravi K on 13th Jun 2013
            if (!string.IsNullOrEmpty(this.dirPath))
            {
                if (this.ReportName == ReportNameEnum.ISPickupRecord || this.ReportName == ReportNameEnum.ISNew)
                {
                    this.filePath = this.dirPath + this.customerName + "\\" + this.IncomingSoilNumber + ".pdf";
                }
                else if ((this.ReportName == ReportNameEnum.CartTicket) || (this.ReportName == ReportNameEnum.IncomingSoilCCT))
                {
                    this.filePath = this.dirPath + this.customerName + "\\" + this.CCTNumber.Trim() + ".pdf";
                }
                else
                {
                    this.filePath = this.dirPath + this.customerName + "\\" + this.dMNumber + ".pdf";
                }
            }




            this.rptViewer.LocalReport.ReleaseSandboxAppDomain();
            // Reset the report viewer
            this.rptViewer.Reset();

            // Set processing to local mode
            this.rptViewer.ProcessingMode = ProcessingMode.Local;

            // Get report path            
            string reportPath = Application.StartupPath;
            string FullPath = reportPath +
                "\\Reports\\" + this.reportName + ".rdlc";


            this.rptViewer.LocalReport.ReportPath = FullPath;
            //if (this.reportName==ReportNameEnum.SoilCleanCorrelation)
            //{
            //    ConfigureA4CenteredReport(this.rptViewer);
            //}
            // Clear datasources if any

            this.rptViewer.LocalReport.DataSources.Clear();

            // Assign datasources to report
            switch (this.reportName)
            {
                case ReportNameEnum.DM:
                    this.CallDMReport();
                    break;

                case ReportNameEnum.CartTracking:
                    //commented by Umesh on 12/5/2022
                    this.PrintCartTrackingReportForAllCustomers();
                    break;

                case ReportNameEnum.CartHistory:
                    this.CallCartHistory();
                    break;

                case ReportNameEnum.DMNew:
                case ReportNameEnum.DMNew_31_03:
                    this.CallDMNew();
                    break;

                case ReportNameEnum.IS:
                    this.CallISReport();
                    break;

                case ReportNameEnum.ISNew:
                    this.CallISReport();
                    break;

                case ReportNameEnum.DMNewQuantity:
                    this.CallDMNew();
                    break;

                case ReportNameEnum.CartManualTransfer:
                    this.CallCartManualTransfer();
                    break;

                case ReportNameEnum.Invoice:
                    // Pass parameters to report
                    this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                    this.rptViewer.LocalReport.DataSources.Add(
                            new Microsoft.Reporting.WinForms.ReportDataSource(
                                "dsInvoice", this.dsReportData.Tables[0]));
                    break;
                //Added by Ravi K on 21st Nov 2013 to generate the DM Item Report
                //by Linen Item Category.
                case ReportNameEnum.ProductionbyLinenCategory:
                case ReportNameEnum.WearOutDiscardsReport:
                case ReportNameEnum.AbusedDiscardsReport:
                case ReportNameEnum.NewLinenReport:
                //added by Yogesh Gugale 29-June-2019 added the new 3 reports which work as NewLinenReport
                case ReportNameEnum.InventoryReport:
                case ReportNameEnum.SoilCountsReport:
                case ReportNameEnum.HypoallergenicReport:
                    this.CallProductionbyLinenCategory();
                    break;
                //Added by Ravi K on 21st Nov 2013 to generate the DM Item Report
                //by Linen Item.
                case ReportNameEnum.ProductionbyLinenItem:
                    this.CallProductionbyLinenItem();
                    break;

                case ReportNameEnum.CardDMReferences:
                    this.CallCartDMReferences();
                    break;

                case ReportNameEnum.CartsWithCombinedDepts:
                    this.CallCartsWithCombinedDepts();
                    break;

                case ReportNameEnum.VarianceRepresentationOfAnItemByWeight:
                    this.CallVarianceRepresentationOfAnItemByWeight();
                    break;

                case ReportNameEnum.CartTicket:
                    this.CallCCT();
                    break;

                case ReportNameEnum.ISPickupRecord:
                    this.CallISSinglePickUpRecord();
                    break;

                case ReportNameEnum.ConsolidatedIncomingLinen:
                case ReportNameEnum.SoilReceivingDetails:
                    this.CallISReport();
                    break;
                //written By Ravi K on 10th May 2013 for generating report for Consolidated Outgoing Clean
                case ReportNameEnum.ConsolidatedCleanShipping:
                    this.CallConsolidateCleanShipping();
                    break;

                //Written by Ravi K on 24th Jun 2013 to Generate the Report for 
                //Incoming Soil CCT.
                case ReportNameEnum.IncomingSoilCCT:
                    this.CallCCT();
                    break;

                case ReportNameEnum.SoilCleanCorrelation:
                    this.CallSoilCleanCorrelation();
                    break;

                //Added by Ravi K on 11th Dec 2013 to Generate the CartsbyLocationSummary
                //Report.
                case ReportNameEnum.CartTrackingByLocationSummary:
                    this.CallGetCartLocationSummary();
                    break;

                //Added by Ravi K on 6th Jan 2014 to generate Key Items Evaluator Report
                case ReportNameEnum.KeyItemsEvaluator:
                    this.CallKeyItemsEvaluator();
                    break;

                //Added by Ravi K on 6th Jan 2014 to generate Discard Ticket Report
                case ReportNameEnum.DiscardLinenTicket:
                    this.CallDiscardTicket();
                    break;

                //Added by Ravi K on 31st Jan 2014 to generate the ScanActivityReport.
                case ReportNameEnum.TrackedItemsScanActivity:
                    this.CallScanActivity();
                    break;

                //Added by Ravi K on 14th May 2014 to generate the TRacked Items Batch Status Report.
                case ReportNameEnum.TrackedItemsBatchStatus:
                    this.CallScannedTrackedItemsBatchStatus();
                    break;

                //Added by Ravi K on 14th May 2014 to generate the Tracked Items History Report.
                case ReportNameEnum.TrackedItemsHistory:
                    this.CallScannedTrackedItemsHistory();
                    break;

                //Written by Umesh W on 9th May 2022 to Generate the Report for 
                //Cart Tracking .
                case ReportNameEnum.CartTrackingReportCTR:
                    this.CallCRT();
                    break;

                case ReportNameEnum.ProductionStatisticsReport:
                    this.CallProductionStatisticsReportForSelectedDate();
                    break;


                case ReportNameEnum.ProductionStatisticsReport2:
                    this.CallProductionStatisticsReport2ForSelectedDate();
                    break;

                case ReportNameEnum.PPOHReport:
                case ReportNameEnum.LaborProjectionReport2:
                    this.CallPPOHReport();
                    break;

                case ReportNameEnum.ContractedItemsReport:
                    this.CallContractLinenReport();
                    break;

                case ReportNameEnum.PPOHByLIC:
                    this.CallPPOHByLICReport();
                    break;

                case ReportNameEnum.CustomerServiceRequest:
                    this.CallCSRMail();
                    break;
      
                case ReportNameEnum.DirectTransferDM:
                    this.CallDirectTransferReceiptDM();

                    break;

                case ReportNameEnum.DirectTransferPU:
                    this.CallDirectTransferPUReceipt();
                    break;

                case ReportNameEnum.SoilReceivingOtherItems:
                    this.CallSoilReceivingOtherItemsReport();
                    break;

                case ReportNameEnum.DriverRouteActivityReport:
                    this.CallDriverRouteActivityReport();
                    break;


                case ReportNameEnum.QuickTurnReport:
                    this.CallQuickTurnReport();
                    break;

                case ReportNameEnum.HangerTracking:
                    //commented by Umesh on 12/5/2022
                    this.PrintHangerTrackingReportForAllCustomers();
                    break;

                case ReportNameEnum.CartPackerotherItemsReport:
                    this.CallCartPackerOtherItemsReport();
                    break;

                case ReportNameEnum.RetiredCartWarning:
                    break;

                case ReportNameEnum.HangerHistory:
                    this.CallHangerHistory();
                    break;

                case ReportNameEnum.LinenItemList:
                    this.CallLinenItemListReport();
                    break;

                case ReportNameEnum.DiscardItemsReport:
                    this.CallDiscardItemListReport();
                    break;

                case ReportNameEnum.DiscardForAllCustomers:
                    this.CallDiscardForAllCustomersReport();
                    break;

                case ReportNameEnum.CustomerWeeklyCommunicationSummaryReport:
                    this.CallCustomerWeeklyCommunicationSummaryReport();
                    break;
                case ReportNameEnum.DiscardItemsReportNew:
                    this.CallDiscardItemListReportNew();
                    break;
                case ReportNameEnum.DiscardItemsReportNewByGrouping:
                    this.CallDiscardItemListReportNew();
                    break;

                case ReportNameEnum.RewashByCategoryReport:
                    this.CallRewashByCategoryReport();
                    break;

                case ReportNameEnum.CartDumpingReport:
                    this.CallCartDumpingReport();
                    break;

                case ReportNameEnum.BillingSectionB:
                    this.CallBulkInvoiceReport();
                    break;

                case ReportNameEnum.BillingSectionC:
                    this.CallBillingSectionC();
                    break;

                case ReportNameEnum.BillingAvendra:
                    this.CallBillingAvendra();
                    break;

                case ReportNameEnum.BillingSectionA:
                    this.CallBillingSectionA();
                    break;

                case ReportNameEnum.BillingAvendraNew:
                    this.BillingSummaryNewReport();
                    break;

                case ReportNameEnum.BillingSectionBDeliveries:
                    this.BillingSectionBDeliverieReport();
                    break;

                case ReportNameEnum.CustomerCharacteristics:
                    this.GetCustomerCharacteristicsData();
                    break;

                case ReportNameEnum.RewashLinenItemsReport:
                case ReportNameEnum.DiscardsLinenItemsReport:
                    this.GetRewashLinenItemsReport();
                    break;

                case ReportNameEnum.AttemptReclaimVsReclaimedReport:
                    this.GetReclaimComparisonReport();
                    break;

                case ReportNameEnum.NewLinenComparisonReport:
                    this.GetNewLinenComparisonReport();
                    break;


                default:

                    break;
            }

            this.rptViewer.LocalReport.Refresh();
            //refresh viewer with above settings
            this.rptViewer.RefreshReport();

            switch (this.reportName)
            {
                case ReportNameEnum.ProductionbyLinenCategory:
                    this.rptViewer.Size = new Size(956, 713);
                    //this.rptViewer.AutoScroll = true;
                    break;

                default:
                    this.rptViewer.Size = new Size(826, 733);
                    break;
            }

        }

        private void CallBillingAvendra()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void BillingSummaryNewReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void GetCustomerCharacteristicsData()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }
        private void BillingSectionBDeliverieReport()
        {

            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void CallBillingSectionA()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void CallBillingSectionC()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void CallBulkInvoiceReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        private void CallCartDumpingReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "DataSet1", this.dsReportData.Tables[0]));
                this.rptViewer.LocalReport.DataSources.Add(
                      new Microsoft.Reporting.WinForms.ReportDataSource(
                          "DataSet2", this.dsReportData.Tables[1]));
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallPPOHReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "RptProductionStatisticsReport", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                            "dtClientSummary", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        private void CallPPOHByLICReport()
        {
            this.rptViewer.LocalReport.DataSources.Add(
        new Microsoft.Reporting.WinForms.ReportDataSource(
            "dtRooms", this.dsReportData.Tables[0]));

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                        "dtFandB", this.dsReportData.Tables[1]));

            this.rptViewer.LocalReport.DataSources.Add(
       new Microsoft.Reporting.WinForms.ReportDataSource(
            "dtSpa", this.dsReportData.Tables[2]));

        }


        private void CallDirectTransferReceiptDM()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource("ISSinglePickUpByIS", this.dsReportData.Tables[0]));


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
            //// Pass parameters to report
            //this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            //this.rptViewer.LocalReport.DataSources.Add(
            //       new Microsoft.Reporting.WinForms.ReportDataSource(
            //           "RptDMViewSelect", this.dsReportData.Tables[0]));

            //this.rptViewer.LocalReport.DataSources.Add(
            //       new Microsoft.Reporting.WinForms.ReportDataSource(
            //           "dtItemSummary", this.dsReportData.Tables[1]));
        }

        private void CallCSRMail()
        {

            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                 new Microsoft.Reporting.WinForms.ReportDataSource(
                     "dSCSRMail", this.dsReportData.Tables[0]));

        }

        private void CallSoilReceivingOtherItemsReport()
        {

            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                 new Microsoft.Reporting.WinForms.ReportDataSource(
                     "dtItemSummary", this.dsReportData.Tables[0]));

        }

        private void CallDriverRouteActivityReport()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                 new Microsoft.Reporting.WinForms.ReportDataSource(
                     "dtItemSummary", this.dsReportData.Tables[0]));
        }

        private void CallQuickTurnReport()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                 new Microsoft.Reporting.WinForms.ReportDataSource(
                     "dtItemSummary", this.dsReportData.Tables[0]));
        }

        private void CallCartPackerOtherItemsReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                     new Microsoft.Reporting.WinForms.ReportDataSource(
                         "dtItemSummary", this.dsReportData.Tables[0]));

                this.rptViewer.LocalReport.DataSources.Add(
                     new Microsoft.Reporting.WinForms.ReportDataSource(
                         "dtCleanShippingData", this.dsReportData.Tables[1]));

            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void CallContractLinenReport()
        {
            try
            {
                this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                this.rptViewer.LocalReport.DataSources.Add(
                       new Microsoft.Reporting.WinForms.ReportDataSource(
                           "dsContractLinenItemData", this.dsReportData.Tables[0]));
            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            

        }

        private void CallProductionStatisticsReportForSelectedDate()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "RptProductionStatisticsReport", this.dsReportData.Tables[0]));
        }

        private void CallProductionStatisticsReport2ForSelectedDate()
        {
            this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

            this.rptViewer.LocalReport.DataSources.Add(
                   new Microsoft.Reporting.WinForms.ReportDataSource(
                       "RptProductionStatisticsReport", this.dsReportData.Tables[0]));
        }

        public static bool IsPaperSizeSupported(System.Drawing.Printing.PrinterSettings printSetting, string strPaperSize)
        {
            bool blReturnValue = false;

            foreach (System.Drawing.Printing.PaperSize paperSize in printSetting.PaperSizes)
            {
                //if (paperSize.PaperName == strPaperSize)
                {
                    blReturnValue = true;
                }
            }
            return blReturnValue;
        }

        /// <summary>
        /// Function prints CCT on Epson ReadyPrint T-20.
        /// Created By  : Suvarna S.    Date : 05-Nov-2012
        /// Modified By : Ravi K        Date : 09th Dec 2012
        /// Mod Reason  : //as per the Task assigned over skype, CCT FileName need to be changed to the pattern CCT100001
        /// </summary>
        private void CallCCT()
        {
            try
            {
                //  writing to disk
                string pdfPath = Application.StartupPath + "\\Cart Tickets\\";
                if (this.reportName == ReportNameEnum.CartTicket)
                {

                    // Pass parameters to report
                    this.rptViewer.LocalReport.EnableExternalImages = true;
                    this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                    this.rptViewer.LocalReport.DataSources.Add(
                           new Microsoft.Reporting.WinForms.ReportDataSource(
                               "DataSet1", this.dsReportData.Tables[0]));
                    this.rptViewer.ZoomPercent = 50;
                }
                else if (this.ReportName == ReportNameEnum.IncomingSoilCCT)
                {

                    this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                    this.rptViewer.LocalReport.DataSources.Add(
                           new Microsoft.Reporting.WinForms.ReportDataSource(
                               "IncomingSoilCCT", this.dsReportData.Tables[0]));
                    this.rptViewer.ZoomPercent = 50;
                }

                if (this.reportName == ReportNameEnum.IncomingSoilCCT)
                {
                    pdfPath = Application.StartupPath + "\\Cart Tickets\\Soil Receiving\\";
                }
                else
                {

                    if (Convert.ToInt32(this.humanCart) < 0)
                    {
                        pdfPath = Application.StartupPath + "\\Cart Tickets\\Bag Contents\\";
                    }
                    else
                    {
                        pdfPath = Application.StartupPath + "\\Cart Tickets\\Cart Contents\\";
                    }
                }

                //MessageBox.Show("Before saving the file - " + pdfPath);
                if (!Directory.Exists(pdfPath))
                {
                    Directory.CreateDirectory(pdfPath);
                }

                byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                //Modified By Ravi K as per the Task assigned over skype on 10th Dec 2012
                //Modified ByRavi K on 24th Jun 2013 by adding an if condition to bifercate the 
                //file naming pattern for Soil Receiving Ticket.
                if (this.reportName == ReportNameEnum.IncomingSoilCCT)
                {

                    //Added by Umesh to get the SRT number post string

                    string SRtDetails = string.Empty;

                    SRtDetails = BL.Cart.GetSRTDetailsBySRtNumber(this.cctNumber);
                    //Added by Umesh on 02/07/2023 for adding customer code in the file name
                    if (this.customerID != 0)
                    {
                        if (!String.IsNullOrEmpty(SRtDetails))
                        {
                            this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                            cctFileName = "SRT-" + this.CCTNumber + " " + SRtDetails +" #"+this.CartId+" "+".pdf";

                        }
                        else
                        {
                            this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                            cctFileName = "SRT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.CartId + " " + ".pdf";

                        }
                    }
                    else
                    {
                        this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                        cctFileName = "SRT-" + this.CCTNumber + " " + SRtDetails + " #" + this.CartId + " " + ".pdf";

                    }
                    
                }

                else
                {
                    string ReprintStr = "";
                    if(this.PrintCallingOpt==3)
                    {
                        ReprintStr = "Reprint";
                    }
                    //Written by Ravi K on 23rd Oct 2013 to save the pdf with the name BCT
                    //when the CCT is for Bags.
                    if (Convert.ToInt32(this.humanCart) < 0)
                    {
                        this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                        cctFileName = "BCT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.humanCart + " " + ReprintStr + ".pdf";
                    }
                    else
                    {
                        this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                        cctFileName = "CCT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.humanCart + " " + ReprintStr + ".pdf";
                    }
                }
                FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(true);
                fs.Close();
                fs.Dispose();

                //delaying
                if (this.reportName == ReportNameEnum.CartTicket)
                {
                    System.Threading.Thread.Sleep(550);
                }
               
                // Print PDF
                this.PrintCCT(pdfPath + cctFileName, this.dsReportData.Tables[0]);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, "Ticket printer");
            }
        }
        private void LogDataForCartTickets(string data,string CCTNumber,string IsDataFound)
        {
            string Qry = String.Format("insert into EventLog values('{0}','{1}','{2}','{3}','{4}','{5}','{6}',{7},'{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}')"
                   , TransactionTypeEnum.CartPacker, "CartTicketLog", CCTNumber, this.customerID, DateTime.Now, DateTime.Now, DateTime.Now, 0, data.Replace("'", "''"), IsDataFound, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "");
            Common.Inline_ExecuteNonQry(Qry);

        }
        /// <summary>
        /// Function prints CCT on Epson ReadyPrint T-20.
        /// Created By  : Umesh W.    Date : 05-Nov-2012
        /// Modified By : Ravi K        Date : 09th Dec 2012
        /// Mod Reason  : //as per the Task assigned over skype, CCT FileName need to be changed to the pattern CCT100001
        /// </summary>
        private void CallCRT()
        {

            try
            {
                if (this.customerID != 0)
                {
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                }

                if (this.reportName == ReportNameEnum.CartTrackingReportCTR)
                {
                    // Pass parameters to report
                    // Pass parameters to report
                    this.rptViewer.LocalReport.SetParameters(this.objReportParameters);

                    this.rptViewer.LocalReport.DataSources.Add(
                            new Microsoft.Reporting.WinForms.ReportDataSource(
                                "dsCartTracking", this.dsReportData.Tables[0]));
                }


                //  writing to disk
                string pdfPath = Application.StartupPath + "\\Cart Tickets\\";


                if (this.reportName == ReportNameEnum.IncomingSoilCCT)
                {
                    pdfPath = Application.StartupPath + "\\Cart Tickets\\Soil Receiving\\";
                }
                else
                {

                    if (Convert.ToInt32(this.humanCart) < 0)
                    {
                        pdfPath = Application.StartupPath + "\\Cart Tickets\\Bag Contents\\";
                    }
                    else
                    {
                        pdfPath = Application.StartupPath + "\\Cart Tickets\\Cart Contents\\";
                    }
                }

                if (!Directory.Exists(pdfPath))
                {
                    Directory.CreateDirectory(pdfPath);
                }

                byte[] bytes = this.rptViewer.LocalReport.Render("PDF");

                //Modified By Ravi K as per the Task assigned over skype on 10th Dec 2012
                //Modified ByRavi K on 24th Jun 2013 by adding an if condition to bifercate the 
                //file naming pattern for Soil Receiving Ticket.
                if (this.reportName == ReportNameEnum.IncomingSoilCCT)
                {
                    cctFileName = "SRT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.CartId + " " + ".pdf";
                }
                else
                {
                    //Written by Ravi K on 23rd Oct 2013 to save the pdf with the name BCT
                    //when the CCT is for Bags.
                    if (Convert.ToInt32(this.humanCart) < 0)
                    {
                        cctFileName = "BCT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.humanCart + " " + ".pdf";
                    }
                    else
                    {
                        cctFileName = "CCT-" + this.CCTNumber + " " + this.customerAbbreviation + " #" + this.humanCart + " " + ".pdf";
                    }
                }
                FileStream fs = new FileStream(pdfPath + cctFileName, FileMode.Create);
                fs.Write(bytes, 0, bytes.Length);
                fs.Close();
                fs.Dispose();
                // Print PDF
                this.PrintCCT(pdfPath + cctFileName, this.dsReportData.Tables[0]);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, "Ticket printer");                  
            }

         
        }

        public string ParsePdfText(string sourcePDF, int fromPageNum, int toPageNum)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            try
            {
                PdfReader reader = new PdfReader(sourcePDF);
                byte[] pageBytes = null;
                PRTokeniser token = null;
                int tknType = -1;
                string tknValue = string.Empty;
                for (int i = fromPageNum; i <= toPageNum; i += 1)
                {
                    pageBytes = reader.GetPageContent(i);
                    if ((pageBytes != null))
                    {
                        token = new PRTokeniser(pageBytes);
                        while (token.NextToken())
                        {
                            tknType = token.TokenType;
                            tknValue = token.StringValue;
                            if (tknType == PRTokeniser.TK_STRING)
                            {
                                sb.Append(token.StringValue);
                            }

                            else if (tknType == 1 && tknValue == "-600")
                            {
                                sb.Append(" ");
                            }
                            else if (tknType == 10 && tknValue == "TJ")
                            {
                                sb.Append(" ");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception occured. " + ex.Message);
                return string.Empty;
            }
            return sb.ToString();
        }

        //FileStream fs;
        string pdfFileName;

        //private void PrintCCT(string fileName, DataTable dtSource)
        //{
        //    try
        //    {
        //        pdfFileName = fileName;

        //        //Get the printer from the settings
        //        string printerName = BL.SystemSettings.SystemSettingsSelectValue(
        //    Convert.ToString(Enums.SystemSettingsEnum.TicketPrinter), true);

        //        //Print the pdf file
        //        PrintPDF(pdfFileName,printerName);

        //    }
        //    catch (Exception ex)
        //    {                
        //        ErrorHandler.LogExceptionToDataBase(ex, "Ticket printer");                  
        //    }
        //}



        //private void PrintPDF(string filePath, string printerName)
        //{
        //    if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(printerName))
        //    {
        //        throw new ArgumentException("File path or printer name cannot be empty.");
        //    }

        //    // Directly send PDF to printer
        //    RawPrinterHelper.SendFileToPrinter(printerName, filePath);
        //}

        //private void CloseAcrobatProcesses()
        //{
        //    Process[] acrobatProcesses = Process.GetProcessesByName("Acrobat");

        //    foreach (Process p in acrobatProcesses)
        //    {
        //        try
        //        {
        //            // Try to close the Acrobat window gracefully
        //            p.CloseMainWindow();
        //            Thread.Sleep(2000); // Give it time to close

        //            // If still running, force kill
        //            if (!p.HasExited)
        //            {
        //                p.Kill();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            ErrorHandler.LogExceptionToDataBase(ex, "Ticket printer");
        //        }
        //    }
        //}

        private void PrintCCT(string fileName, DataTable dtSource)
        {
            pdfFileName = fileName;
            //fileToPrint = new System.IO.StreamReader(fileName);

            //printFont = new System.Drawing.Font("Arial", 10);

            //string CCTPrinterName =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    Convert.ToString(Enums.SystemSettingsEnum.CCTPrinterName), false);
            ////printDocument1.PrinterSettings.PrinterName = "EPSON TM-T20 Receipt";
            ////printDocument1.PrinterSettings.PrinterName = "Microsoft XPS Document Writer";
            //printDocument1.PrinterSettings.PrinterName = CCTPrinterName;
            //printDocument1.DefaultPageSettings.Margins.Top = 1;
            //printDocument1.DefaultPageSettings.Margins.Left = 1;
            //printDocument1.DefaultPageSettings.Margins.Right = 1;
            //printDocument1.DefaultPageSettings.Margins.Bottom = 1;
            //printDocument1.Print();
            //fileToPrint.Close();

            //  Allow the user to select a file. Option 1 to try
            //RawPrinterHelper.SendFileToPrinter(printDocument1.PrinterSettings.PrinterName, pdfFileName);

            // Allow the user to select a file. Option 2 to try
            //Added the Printer Name parameter to print the PDF for CCT's to Ticket Printer.

            this.Print(pdfFileName, BL.SystemSettings.SystemSettingsSelectValue(
            Convert.ToString(Enums.SystemSettingsEnum.TicketPrinter), true), dtSource);

            Thread.Sleep(5000);
            //foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("AcroRD32"))
            foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("Acrobat"))
            {
                //MessageBox.Show(p.ProcessName);
                //p.Kill();
                p.CloseMainWindow();
            }

            // Allow the user to select a file. Option 3 to try
            //this.Print1(pdfFileName, printDocument1.PrinterSettings.PrinterName);
        }


        private void PrintCTR(string fileName, DataTable dtSource) 
        {
            pdfFileName = fileName;
            //fileToPrint = new System.IO.StreamReader(fileName);

            //printFont = new System.Drawing.Font("Arial", 10);

            //string CCTPrinterName =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    Convert.ToString(Enums.SystemSettingsEnum.CCTPrinterName), false);
            ////printDocument1.PrinterSettings.PrinterName = "EPSON TM-T20 Receipt";
            ////printDocument1.PrinterSettings.PrinterName = "Microsoft XPS Document Writer";
            //printDocument1.PrinterSettings.PrinterName = CCTPrinterName;
            //printDocument1.DefaultPageSettings.Margins.Top = 1;
            //printDocument1.DefaultPageSettings.Margins.Left = 1;
            //printDocument1.DefaultPageSettings.Margins.Right = 1;
            //printDocument1.DefaultPageSettings.Margins.Bottom = 1;
            //printDocument1.Print();
            //fileToPrint.Close();

            //  Allow the user to select a file. Option 1 to try
            //RawPrinterHelper.SendFileToPrinter(printDocument1.PrinterSettings.PrinterName, pdfFileName);

            // Allow the user to select a file. Option 2 to try
            //Added the Printer Name parameter to print the PDF for CCT's to Ticket Printer.

            this.Print(pdfFileName, BL.SystemSettings.SystemSettingsSelectValue(
            Convert.ToString(Enums.SystemSettingsEnum.TicketPrinter), true), dtSource);

            Thread.Sleep(5000);
            //foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("AcroRD32"))
            foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("Acrobat"))
            {
                //MessageBox.Show(p.ProcessName);
                //p.Kill();
                p.CloseMainWindow();
            }

            // Allow the user to select a file. Option 3 to try
            //this.Print1(pdfFileName, printDocument1.PrinterSettings.PrinterName);
        }

        //private void SetDefaultPrinters()
        //{
        //    if (btnReceiptPrinter.Text.Trim() != String.Empty && Properties.Settings.Default.PrinterReceipt == String.Empty)
        //    {
        //        Properties.Settings.Default.PrinterReceipt = VC.ToString(btnReceiptPrinter.Text);
        //    }
        //    Properties.Settings.Default.Save();
        //}

        [DllImport("Winspool.drv")]
        private static extern bool SetDefaultPrinter(string printerName);

        public bool Print(string file, string printer, DataTable dtSource)
        {
            try
            {
                System.Drawing.Printing.PrinterSettings ps = new System.Drawing.Printing.PrinterSettings();
                ps.PrinterName = printer;
                rptViewer.PrinterSettings.DefaultPageSettings.Margins.Top = 0;
                rptViewer.PrinterSettings = ps;
                rptViewer.ZoomPercent = 50;
                //PrinterSettings ps = new System.Drawing.Printing.PrinterSettings();
                //ps.PrinterName = printer;
                //printDocument1.PrinterSettings.PrinterName = printer;
                //SetDefaultPrinter(printer);

                Process.Start(
                   Registry.LocalMachine.OpenSubKey(
                        @"SOFTWARE\Microsoft\Windows\CurrentVersion" +
                        @"\App Paths\Acrobat.exe").GetValue("").ToString(),
                   string.Format("/h /t \"{0}\" \"{1}\"", file, printer));
                
                return true;
                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            return false;
        }

        private void Print1(string file, string printer)
        {
            System.Diagnostics.Process P = new Process();
            P.StartInfo.FileName = file;
            P.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            P.StartInfo.Verb = "Print";
            P.StartInfo.Arguments = printer;
            P.StartInfo.CreateNoWindow = true;
            //P.StartInfo.RedirectStandardOutput = true;
            P.StartInfo.UseShellExecute = true;
            P.Start();
            P.WaitForExit(10000);
            P.CloseMainWindow();
        }
        StreamReader fileToPrint = null;
        System.Drawing.Font printFont = new System.Drawing.Font("Arial", 12);


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float yPos = 0f;
            int count = 0;
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            string line = null;
            float linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics);
            while (count < linesPerPage)
            {
                line = fileToPrint.ReadLine();
                if (line == null)
                {
                    break;
                }
                yPos = topMargin + count * printFont.GetHeight(e.Graphics);
                e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
                count++;
            }
            if (line != null) 
            {
                e.HasMorePages = true;
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date:28th Dec 2012
        /// Comments: to Restart the application after sending the Email to the respective receipents.
        /// Modified By: Ravi K      Date:04th Mar 2013
        /// Comments: To provide user the choice of Restarting the application
        /// </summary>
        private void appRestartOnDMPrintStatus()
        {
            try
            {
                if ((this.PrintStatus))
                {
                    if (MessageBox.Show("Printing DM Succeeded. " +
                         "Proceeding for Application restart in few moments.\n" +
                         "If this is not Desired, Please Click Cancel.", "DM Report",
                         MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    {

                        foreach (System.Diagnostics.Process p
                            in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                        {
                            try
                            {
                                p.Kill();
                            }
                            catch (Win32Exception winException)
                            {
                                Classes.Common.DisplayError(winException);

                                // process was terminating or can't be terminated - deal with it
                            }
                            catch (InvalidOperationException invalidException)
                            {
                                Classes.Common.DisplayError(invalidException);

                                // process has already exited - might be able to let this one go
                            }
                        }

                        Application.Restart();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        #endregion Functions

        #region PDF And Email

        /// <summary>
        /// Function will validate inputs during mail sending
        /// Created By  : Suvarna S.    Date : 20-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFalg = true;

            return validateFalg;
        }

        #region Commented
        //Below Code Commented by Ravi K on 13th 2013 and retained as this functionality
        //might be required in future

        /// <summary>
        /// Written By Ravi K   Date:28th Dec 2012
        /// Remarks: Call received for printing and Email from View/Edit DM
        /// </summary>
        //public void callPrintandEmail()
        //{
        //    this.createPDFandSendEmail();
        //}

        //Commented the below snippet by Ravi K on 28th Dec 2012 instead of deleting as 
        //this might be required in future
        /////// <summary>
        /////// Written By: Ravi K  Date:26th Dec 2012
        /////// Remarks: Displays Print Dialog nto allow user to select
        ///////          a printer from the printer Dialog box.
        /////// </summary>
        ////private void OpenPrintDialog()
        ////{
        ////    PrintDialog printDlgDM = new PrintDialog();
        ////    PrintDocument printDocDM = new PrintDocument();
        ////    //printDocDM.DocumentName = "";
        ////    printDlgDM.Document = printDocDM;
        ////    printDlgDM.AllowSelection = true;
        ////    printDlgDM.AllowSomePages = true;
        ////    printDlgDM.AllowCurrentPage = true;
        ////    printDlgDM.AllowPrintToFile = true;
        ////    //Call ShowDialog
        ////    if (printDlgDM.ShowDialog() == DialogResult.OK)
        ////    {
        ////        printDocDM.Print();
        ////    }
        ////}

        /// <summary>
        /// Function will send email
        /// Created By  : Suvarna S.    Date : 19-Sept-2011
        /// Modified By : Ravi k        Date : 15th Feb 2013
        /// Mod Reason  : Commented to check the calls being made to this function
        /// </summary>
        //private void SendEmail()
        //{
        //    try
        //    {
        //        string mailServer = BL.SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);
        //        string fromAddress = BL.SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);
        //        string password = BL.SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(Enums.SystemSettingsEnum.EmailPassword), false);

        //        string emailIDs = BL.Customer.GetEmailIDs(this.customerID);
        //        string ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
        //        string ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
        //           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
        //        string ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
        //           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
        //        string ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
        //           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
        //        string ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
        //           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);

        //        string ccEmailIDs = string.Empty;

        //        if (!string.IsNullOrEmpty(ccEmailID1))
        //        {
        //            ccEmailIDs = ccEmailID1;
        //        }

        //        if (!string.IsNullOrEmpty(ccEmailID2))
        //        {
        //            if (!string.IsNullOrEmpty(ccEmailIDs))
        //            {
        //                ccEmailIDs = ccEmailIDs + "," + ccEmailID2;
        //            }
        //            else
        //            {
        //                ccEmailIDs = ccEmailID2;
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(ccEmailID3))
        //        {
        //            if (!string.IsNullOrEmpty(ccEmailIDs))
        //            {
        //                ccEmailIDs = ccEmailIDs + "," + ccEmailID3;
        //            }
        //            else
        //            {
        //                ccEmailIDs = ccEmailID3;
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(ccEmailID4))
        //        {
        //            if (!string.IsNullOrEmpty(ccEmailIDs))
        //            {
        //                ccEmailIDs = ccEmailIDs + "," + ccEmailID4;
        //            }
        //            else
        //            {
        //                ccEmailIDs = ccEmailID4;
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(ccEmailID5))
        //        {
        //            if (!string.IsNullOrEmpty(ccEmailIDs))
        //            {
        //                ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
        //            }
        //            else
        //            {
        //                ccEmailIDs = ccEmailID5;
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(emailIDs))
        //        {
        //            string toAddress = emailIDs;
        //            string ccAddress = ccEmailIDs;
        //            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
        //            string displayName = BL.SystemSettings.SystemSettingsSelectValue(
        //                Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);
        //            if (!string.IsNullOrEmpty(displayName))
        //            {
        //                if (!string.IsNullOrEmpty(fromAddress))
        //                {
        //                    System.Net.Mail.MailAddress FromEmail = new MailAddress(fromAddress.Trim(), displayName);
        //                    message.From = FromEmail;
        //                    message.To.Add(toAddress.Trim());
        //                    message.CC.Add(ccAddress.Trim());
        //                    message.Subject = "TCS " + this.dMNumber;
        //                    System.Net.Mail.Attachment attachment;
        //                    attachment = new System.Net.Mail.Attachment(filePath.Trim());
        //                    message.Attachments.Add(attachment);
        //                    string port = BL.SystemSettings.SystemSettingsSelectValue(
        //                        Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);
        //                    if (!string.IsNullOrEmpty(port))
        //                    {
        //                        if (!string.IsNullOrEmpty(mailServer))
        //                        {
        //                            System.Net.Mail.SmtpClient smtpClient = new SmtpClient(mailServer, Convert.ToInt32(port));
        //                            int enalbeSsl = Convert.ToInt32(BL.SystemSettings.SystemSettingsSelectValue(
        //                                Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType), false));
        //                            if (enalbeSsl == 0)
        //                            {
        //                                smtpClient.EnableSsl = true;
        //                            }
        //                            else
        //                            {
        //                                smtpClient.EnableSsl = false;
        //                            }
        //                            smtpClient.UseDefaultCredentials = true;
        //                            smtpClient.Credentials = new System.Net.NetworkCredential(fromAddress.Trim(), password.Trim());
        //                            smtpClient.Send(message);
        //                            MessageBox.Show("Email sent successfully.");
        //                        }
        //                        else
        //                        {
        //                            MessageBox.Show("Please specify outgoin email server in System -> Settings.");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        MessageBox.Show("Please specify outgoing email server port number in System -> Settings.");
        //                    }
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Please specify from email id in System -> Settings.");
        //                }
        //            }
        //            else
        //            {
        //                MessageBox.Show("Please specify display name in System -> Settings.");
        //            }
        //        }
        //        else
        //        {
        //            MessageBox.Show("Email ids not defined for the customer selected.");
        //        }
        //    }
        //    catch (SmtpException ex)
        //    {
        //        if (ex.ToString().Contains("The operation has timed out."))
        //        {
        //            MessageBox.Show("Can not send email using the port mentioned in System -> Settings.");
        //        }
        //        else if (ex.ToString().Contains("The SMTP server requires a secure connection or the client was not authenticated"))
        //        {
        //            MessageBox.Show("The SMTP server requires a secure connection or the client was not authenticated. " +
        //                "Please check settings in System -> Settings.");
        //        }
        //        else if (ex.ToString().Contains("Server does not support secure connections"))
        //        {
        //            MessageBox.Show("The SMTP server does not supports a secure connection. " +
        //                                   "Please check settings in System -> Settings.");
        //        }
        //        else
        //        {
        //            MessageBox.Show("Email needs authetication. Please confrim usename and password in System -> Settings.");
        //        }
        //    }
        //}
        #endregion Commented

        /// <summary>
        /// Function will create PDF
        /// Created By  : Suvarna S.    Date : 19-Sept-2011
        /// Modified By : Ravi K        Date : 09th Mar 2013
        /// Mod Reason  : Added an if condition to save the pdf on the name of the 
        ///               Pickup number
        /// </summary>
        private bool CreatePDF()
        {
            bool validFlag = true;

            Warning[] warnings;
            string[] streamids;
            string mimeType;
            string encoding;
            string filenameExtension;
            string newDirPath = string.Empty;

            byte[] bytes = this.rptViewer.LocalReport.Render(
                "PDF", null, out mimeType, out encoding, out filenameExtension,
                out streamids, out warnings);

            if (!string.IsNullOrEmpty(dirPath))
            {
                if (!System.IO.Directory.Exists(dirPath))
                {
                    System.IO.Directory.CreateDirectory(dirPath);
                }
                
                //written By Ravi on 08th Mar 2013 to create the a separate directory when the PDF is 
                //created for All Customers.
                if (this.CustomerName == "<All>")
                {
                    this.customerName = "All";
                    newDirPath = dirPath + "\\" + customerName;
                }
                else
                {
                    newDirPath = dirPath + "\\" + customerName;
                }

                if (!System.IO.Directory.Exists(newDirPath))
                {
                    System.IO.Directory.CreateDirectory(newDirPath);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(this.filePath))
                {
                    string[] temp = filePath.Trim().Split('\\');

                    for (int i = 0; i < temp.Length - 1; i++)
                    {
                        if (string.IsNullOrEmpty(dirPath))
                        {
                            dirPath = temp[i];
                        }
                        else
                        {
                            dirPath = dirPath + "\\" + temp[i];
                        }
                    }

                    System.IO.Directory.CreateDirectory(dirPath);
                }
                else
                {
                    MessageBox.Show("Please select directory path in System->Settings.");
                    validFlag = false;
                }
            }

            if (validFlag)
            {
                //written By Ravi k on 09th Mar 2013 to create the PDf on the name of the Pickup Number
                if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
                {

                    //Umesh : customerwise path change
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                    //filePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.customerName + "\\" + this.customerCode + " Soil Receiving (PU)" + "\\" + this.IncomingSoilNumber;

                    var PickUpDateTimeForFileName = this.pickupDate + this.pickupTime;

                    //commented by Umesh on 18/11/2022

                    //filePath = BL.SystemSettings.SystemSettingsSelectValue(
                    //    Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true) + "\\" + customerName + "\\" + this.IncomingSoilNumber;


                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                    string custName = BL.Customer.GetCustomerDetailsById(this.customerID);
                    string MonthYear = this.pickupDate.Year.ToString() + this.pickupDate.ToString("MMM");


                    if (this.divisionID != 0)
                    {
                        string divisionName = "";
                        if (this.divisionID == 1)
                            divisionName = "Rooms";
                        if (this.divisionID == 2)
                            divisionName = "F&B";
                        if (this.divisionID == 3)
                            divisionName = "Spa";

                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                        this.reportDirectoryPath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Pick-ups";
                        //commented and added by Umesh on 02/07/2023
                        //filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Pick-ups\\" + this.IncomingSoilNumber;

                        if (!string.IsNullOrEmpty(this.customerAbbreviation))
                        {
                            filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Pick-ups\\" + this.IncomingSoilNumber + "_" + this.PickUpDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation;
                        }

                        //filePath = "E:\\Tender-Care\\Test folder for new structure\\"+ this.IncomingSoilNumber;

                        //filePath = "E:\\Tender-Care\\Test folder for new structure\\2023Jan\\Test Customer 1\\Cost Centers\\Rooms\\Reports\\Pick-ups\\PU-190909";
                       
                    }
                    else
                    {
                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                        this.reportDirectoryPath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers";

                        //commented and added by Umesh on 02/07/2023
                        //filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers" + "\\" + this.IncomingSoilNumber;

                        if (!string.IsNullOrEmpty(this.customerAbbreviation))
                        {
                            filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers" + "\\" + this.IncomingSoilNumber + "_" + this.PickUpDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation;
                        }

                    }
                }
                else if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                {

                    this.reportDirectoryPath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.csrNumber + "_" + DateTime.Now.ToString("yyyy-MM-dd HHmmss");

                    //commented and added by Umesh on 02/07/2023
                    //filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers" + "\\" + this.dMNumber;

                    //if (!string.IsNullOrEmpty(this.customerAbbreviation))
                    //{
                    filePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.csrNumber + "_" + DateTime.Now.ToString("yyyy-MM-dd HHmmss");
                    //}
                }
                else if (this.ReportName == ReportNameEnum.DirectTransferPU) 
                {
                    this.reportDirectoryPath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.directTransferNumber;
                    filePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.directTransferNumber+ "_PU";
                }
                else if (this.ReportName == ReportNameEnum.DirectTransferDM)
                {
                    this.reportDirectoryPath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.directTransferNumber;
                    filePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + this.directTransferNumber + "_DM";
                }
                else
                {
                   //Umesh : -customer wise path change
                    this.customerAbbreviation = BL.Customer.GetCustomerAbbreviation(this.customerID);
                    string custName = BL.Customer.GetCustomerDetailsById(this.customerID);
                    //filePath = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + custName + "\\" + this.customerCode + " Clean Shipping (DM)" + "\\" + this.dMNumber;


                    string MonthYear = this.deliveryDateTime.Year.ToString() + this.deliveryDateTime.ToString("MMM");
                    if (this.divisionID != 0)
                    {
                        string divisionName = "";
                        if (this.divisionID == 1)
                            divisionName = "Rooms";
                        if (this.divisionID == 2)
                            divisionName = "F&B";
                        if (this.divisionID == 3)
                            divisionName = "Spa";

                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                        this.reportDirectoryPath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Deliveries";

                        //commenetd and added by Umesh on 02/07/2023
                        //filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Deliveries\\" + this.dMNumber;

                        if (!string.IsNullOrEmpty(this.customerAbbreviation))
                        {
                            filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\Cost Centers" + "\\" + divisionName + "\\Reports" + "\\Deliveries\\" + this.dMNumber + "_" + this.deliveryDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation + " " + this.dMPartialFileName;
                        }


                        //filePath = "E:\\Tender-Care\\Test folder for new structure\\" + this.IncomingSoilNumber;
                    }
                    else
                    {
                        string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                        testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                        this.reportDirectoryPath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers";

                        //commented and added by Umesh on 02/07/2023
                        //filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers" + "\\" + this.dMNumber;

                        if (!string.IsNullOrEmpty(this.customerAbbreviation))
                        {
                            filePath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() + "\\" + MonthYear + "\\" + custName + "\\All Cost Centers" + "\\" + this.dMNumber + "_" + this.deliveryDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation + " " + this.dMPartialFileName;
                        }

                    }
                    //filePath = BL.SystemSettings.SystemSettingsSelectValue(
                    //    Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true) + "\\" + customerName + "\\" + this.dMNumber;
                }

                filePath = filePath + ".pdf";
                //filePath = "E:\\Tender-Care\\Test folder for new structure\\" + this.dMNumber + ".pdf";
                if (!Directory.Exists(this.reportDirectoryPath.Trim()))
                {
                    string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                              Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                    if (!string.IsNullOrEmpty(this.incomingSoilNumber))
                    {

                        filePath = testfilePath + "\\" + this.incomingSoilNumber + "_" + this.PickUpDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation + ".pdf";

                    }
                    else if (!string.IsNullOrEmpty(this.dMNumber))
                    {
                        filePath = testfilePath + "\\" + this.dMNumber + "_" + this.deliveryDateTime.ToString("yyyy-MM-dd HH_mm") + " " + this.customerAbbreviation + " " + this.dMPartialFileName + ".pdf";
                    }
                    else if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                    {
                        filePath = testfilePath + "\\" + this.csrNumber + "_" + DateTime.Now.ToString("yyyy-MM-dd HHmmss") +".pdf";
                    }
                    else if (this.ReportName == ReportNameEnum.DirectTransferDM )
                    {
                        filePath = testfilePath + "\\" + this.directTransferNumber + "_DM"+ ".pdf";
                    }
                    else if (this.ReportName == ReportNameEnum.DirectTransferPU)
                    {
                        filePath = testfilePath + "\\" + this.directTransferNumber + "_PU"+ ".pdf";
                    }
                    else
                    {
                        filePath = testfilePath + "\\" + this.ReportName + "_" + this.customerID + "_" + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + ".pdf";
                    }
                    

                }                

                if (System.IO.File.Exists(filePath.Trim()))
                {
                    bool isInUse = Classes.Common.FileInUse(filePath.Trim());

                    if (!isInUse)
                    {
                        System.IO.File.Delete(filePath.Trim());


                        using (FileStream fs = new FileStream(filePath.Trim(), FileMode.Create))
                        {
                            fs.Write(bytes, 0, bytes.Length);
                            //Written By Ravi K on 09th aug 2013 to dispose the unused objects.                            
                            fs.Flush();
                            fs.Dispose();
                        }

                        //////string pdfpath = this.filePath.Substring(this.filePath.Length - 4, 4);

                        //////if (pdfpath == ".pdf")
                        //////{
                        //////    string extension = this.filePath.Substring(this.filePath.IndexOf(".pdf", 0), this.filePath.Length - (this.filePath.IndexOf(".pdf", 0)));
                        //////}

                        //////string pdfFilepath = string.Empty;
                        //////if (this.filePath.Contains(".pdf"))
                        //////{
                        //////    pdfFilepath = this.filePath.ToString();
                        //////    //pdfFilepath = pdfFilepath.Replace(".pdf", "");
                        //////}
                        //////string filePathTiff = convertToTiff(pdfFilepath, System.Drawing.Imaging.ImageFormat.Tiff);

                    }
                    //else
                    //{
                    //    //string[] strFilePath = filePath.Split('.');
                    //    //filePath = strFilePath[0] + ".pdf";

                    //    //using (FileStream fs = new FileStream(filePath, FileMode.CreateNew))
                    //    //{
                    //    //    fs.Write(bytes, 0, bytes.Length);
                    //    //}
                    //}
                }
                else
                {
                    using (FileStream fs = new FileStream(filePath.Trim(), FileMode.Create))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                        //Written By Ravi K on 09th aug 2013 to dispose the unused objects.
                        fs.Flush();
                        fs.Dispose();
                    }

                }
            }

            return validFlag;
        }

        private string convertToTiff(string filePath, System.Drawing.Imaging.ImageFormat imgFormat)
        {
            //////string newFileName = string.Empty;
            //////Bitmap bmp = new Bitmap(filePath);
            //////newFileName = this.filePath.ToString();
            //////bmp.Save(newFileName, imgFormat);
            //////string convertedToTiff = newFileName;
            return null;
        }

        #endregion PDF And Email

        #region Events

        private void ReportViewerForm_Load(object sender, EventArgs e)
        {
            
            try
            {
                this.LoadReport();

                if ((this.reportName == ReportNameEnum.DMNew || this.reportName == ReportNameEnum.DMNew_31_03) || (this.reportName == ReportNameEnum.DMNewQuantity))
                {
                    string noOfCopies = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.NumberOfCopiesOfDM), true);

                    short numberOfCopies = 1;

                    if (!string.IsNullOrEmpty(noOfCopies))      
                    {
                        numberOfCopies = Convert.ToInt16(noOfCopies);
                    }

                    System.Drawing.Printing.PrinterSettings ps = new System.Drawing.Printing.PrinterSettings();
                    ps.Copies = numberOfCopies;
                    ps.PrinterName = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.ReceiptPrinter), true);
                    rptViewer.PrinterSettings = ps;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ReportViewerForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnCreatePDF_Click(object sender, EventArgs e)
        {
            try
            {
                this.CreatePDF();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void btnSendEmail_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    //this.SendEmail();
                }
                else
                {
                    MessageBox.Show("Please provide required information to send email.");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi K     Date: 25th Dec 2012
        /// Modified By: Ravi K     Date:28th Dec 2012
        /// Remarks: Added if condition for checking File printing by the user 
        /// Also implemented another if condition for checking the email sent status 
        /// to show the user the 
        /// 2nd Remarks. as per the concern raised by Richard, need to redirect the Print and Email Functoinality
        /// from the Edit DM Screen itself.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCreateAndEmailPDF_Click(object sender, EventArgs e)
        {
            try
            {
                this.createPDFandSendEmail();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Written By: Ravi k  Date: 28th Dec 2012
        /// Comments: To Open a PrintDialog and when the User confirms about printing the Document, 
        /// the application gets restarted as per the conversation on 28th Dec 2012.
        /// Modified By : Ravi K
        /// Date: 22nd Feb 2013
        /// Remarks: as specified by Richard, commented the Message Line "DM Printed Successfully?"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPrintDM_Click(object sender, EventArgs e)
        {
            bool isPDFCreated = this.CreatePDF();
            if (isPDFCreated)
            {
                this.OpenPrintDialog(this.filePath, this.dMNumber);
                if (printStatus)
                {
                    //if (MessageBox.Show("DM Printed Successfully ?", "Print Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    //{
                    appRestartOnDMPrintStatus();
                    //}
                }
                else
                {
                    MessageBox.Show("Please Reprint the Document");
                }
            }
        }

        #endregion Events
        /// <summary>
        /// 
        /// 
        /// 
        /// 
        /// Written By: Ravi       Date: 27th Dec 2012
        /// Remarks: to show up PrintDialog for selecting a printer
        /// Remarks Commented By Ravi as per the concern mentioned by Richard that 
        /// this is a wrong spot to implement.
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="dmNumber"></param>
        private void OpenPrintDialog(string filePath, string dmNumber)
        {
            try
            {

                prnDlgDM.AllowSelection = true;
                prnDlgDM.AllowSomePages = true;
                prnDlgDM.AllowCurrentPage = true;
                prnDlgDM.AllowPrintToFile = true;
                prnDlgDM.PrinterSettings.FromPage = prnDlgDM.PrinterSettings.FromPage;
                prnDlgDM.PrinterSettings.ToPage = prnDlgDM.PrinterSettings.FromPage;
                prnDlgDM.PrinterSettings.PrintFileName = dmNumber;
                //prnDlgDM.PrinterSettings.PrintToFile = false;
                prnDlgDM.ShowNetwork = true;
                //Call ShowDialog
                if (prnDlgDM.ShowDialog() == DialogResult.OK)
                {
                    printStatus = true;
                    RawPrinterHelper.SendStringToPrinter(prnDlgDM.PrinterSettings.PrinterName, filePath);
                    //RawPrinterHelper.SendBytesToPrinter(prnDlgDM.PrinterSettings.PrinterName,filePath;

                    prnDlgDM.Dispose();
                }
                else
                {
                    printStatus = false;
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        /// <summary>
        /// Written By: Ravi    Date:11th Jan 2013
        /// Remarsk: to enable print button and capture the Printing Status of the 
        /// DM Print for the View Printable DM screen.
        /// Written By: Ravi    Date:22nd Feb 2013
        /// Remarks: Commented the Message "DM Printed Successfully"
        /// Written By: Ravi    Date:14th May 2013
        /// Remarks: Implemented Validation to check the report type and avoid app. Restart
        ///          after printing each report.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void rptViewer_Print(object sender, ReportPrintEventArgs e)
        {
            bool isPDFCreated = this.CreatePDF();
            if (isPDFCreated)
            {
                //Added the below code by Ravi K on 17th Jun 2013 to set the Selected Printer in the System settings 
                //as default printer.
                rptViewer.PrinterSettings.PrinterName = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.ReceiptPrinter), true);
                rptViewer.PrinterSettings.IsDefaultPrinter.Equals(true);

                if (rptViewer.PrintDialog() == DialogResult.OK)
                {
                    printStatus = true;
                }

                if (printStatus)
                {
                    //Changed the ReportName to ProductionbyLinenItem by Ravi K on 21st Nov 2013 
                    //Aslo need to include Productionby LinenCategory.
                    if (this.ReportName != ReportNameEnum.ProductionbyLinenItem)
                    {
                        this.Hide();
                        //appRestartOnDMPrintStatus();
                        //written by Ravi K on 17th May 2013 to force the user to logoff after printing the DM 
                        //replace restart fucntionality after printing the DM.
                        List<Entities.User> objUser = BL.User.UserSelectSingleID(TenderCareInformationSystemForm.UserID);

                        DateTime dtLastLoggedInTime = new DateTime();

                        if ((objUser != null) && objUser.Count > 0)
                        {
                            dtLastLoggedInTime = Convert.ToDateTime(objUser[0].LoggedOnSince);
                        }

                        string lastLoggedIn = dtLastLoggedInTime.ToString("yyyy/MM/dd H:mm");
                        Classes.Common.UpdateLogout(TenderCareInformationSystemForm.UserID, lastLoggedIn, TenderCareInformationSystemForm.AppVersion);

                        LoginForm frmlogin = new LoginForm();
                        frmlogin.TopMost = true;
                        frmlogin.TransactionType = TransactionTypeEnum.ReportPrint;
                        frmlogin.Activate();
                        frmlogin.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("Please Reprint the Document");
                }
            }
        }
    }

    public class RawPrinterHelper
    {
        // Structure and API declarions:
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDataType;
        }
        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        // SendBytesToPrinter()
        // When the function is given a printer name and an unmanaged array
        // of bytes, the function sends those bytes to the print queue.
        // Returns true on success, false on failure.
        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
        {
            Int32 dwError = 0, dwWritten = 0;
            IntPtr hPrinter = new IntPtr(0);
            DOCINFOA di = new DOCINFOA();
            bool bSuccess = false; // Assume failure unless you specifically succeed.

            di.pDocName = "My C#.NET RAW Document";
            di.pDataType = "RAW";

            // Open the printer.
            if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
            {
                // Start a document.
                if (StartDocPrinter(hPrinter, 1, di))
                {
                    // Start a page.
                    if (StartPagePrinter(hPrinter))
                    {
                        // Write your bytes.
                        bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                        EndPagePrinter(hPrinter);
                    }
                    EndDocPrinter(hPrinter);
                }
                ClosePrinter(hPrinter);
            }
            // If you did not succeed, GetLastError may give more information
            // about why not.
            if (bSuccess == false)
            {
                dwError = Marshal.GetLastWin32Error();
            }
            return bSuccess;
        }

        public static bool SendFileToPrinter(string szPrinterName, string szFileName)
        {
            // Open the file.
            FileStream fs = new FileStream(szFileName, FileMode.Open);
            // Create a BinaryReader on the file.
            BinaryReader br = new BinaryReader(fs);
            // Dim an array of bytes big enough to hold the file's contents.
            Byte[] bytes = new Byte[fs.Length];
            bool bSuccess = false;
            // Your unmanaged pointer.
            IntPtr pUnmanagedBytes = new IntPtr(0);
            int nLength;

            nLength = Convert.ToInt32(fs.Length);
            // Read the contents of the file into the array.
            bytes = br.ReadBytes(nLength);
            // Allocate some unmanaged memory for those bytes.
            pUnmanagedBytes = Marshal.AllocCoTaskMem(nLength);
            // Copy the managed byte array into the unmanaged array.
            Marshal.Copy(bytes, 0, pUnmanagedBytes, nLength);
            // Send the unmanaged bytes to the printer.
            bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, nLength);
            // Free the unmanaged memory that you allocated earlier.
            Marshal.FreeCoTaskMem(pUnmanagedBytes);
            return bSuccess;
        }
        public static bool SendStringToPrinter(string szPrinterName, string szString)
        {
            IntPtr pBytes;
            Int32 dwCount;
            // How many characters are in the string?
            dwCount = szString.Length;
            // Assume that the printer is expecting ANSI text, and then convert
            // the string to ANSI text.
            pBytes = Marshal.StringToCoTaskMemAnsi(szString);
            // Send the converted ANSI string to the printer.
            SendBytesToPrinter(szPrinterName, pBytes, dwCount);
            Marshal.FreeCoTaskMem(pBytes);
            return true;
        }

      
    }
}