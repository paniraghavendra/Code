using Entities;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;
using System.Data.Objects;

namespace ReportAutomationScheduler
{
    public partial class CartTrackingReportExport : Form
    {
        #region global variable declarations
        private DataSet dsCartTracking;
        private DataTable dtCartTrackingInformation;
        //private DateTime fromDate;
        //private DateTime toDate;       
        private int customerID = 0;
        private string customerName = string.Empty;       
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        //private string caption;
        private ReportNameEnum reportNameEnum = ReportNameEnum.CartTrackingReportCTR;
        private string customerAbbreviation;
        public DataTable dt;
        private DateTime selectedDate = DateTime.Now;
        private string LastCartActivity;
        private string CurrentCartActivity;
        StringBuilder strSummaryReport = new StringBuilder();
        private string StartTimeCartLocationError = string.Empty;
        private string StartTimeManualCartENtry = string.Empty;
        //private static string plasticBagIds = "-1,-2,-3";
        static List<string> _plasticBagIds = new List<string>() { "-1","-2","-3"};

        #endregion

        public CartTrackingReportExport()
        {
            InitializeComponent();
        }

        private void CartTrackingReportExport_Load(object sender, EventArgs e)
        {
            InitializeComponent();

            //1. Cart location error report scheduler:
            //CreateCartLocationErrorReport();

            //2. Manual cart entry report
            //CreateManualCartEntryReport();

            //3. Delete stale report
            //DeleteStaleReports();

            //4. Cart tracking report
            //GetCartTrackingReportData();

            //5. Log internet connection
            //LogInternetConnectionCheck();

            //6. Monthly folders of client
            //CreatMonthlyFoldersOfClient();

            //7. Get cart packer errors
            //GetCartPackerErrors();

            //8. Insert the cart location data
            //InsertCartLocationDataForCartList();

            //9. Insert Invoice data by weekly
            InsertInvoiceDataOfLastWeek();

            this.Close();
        }
            

        #region Cart location error report
        private void CreateCartLocationErrorReport()
        {
            DataTable dtAllCartsId = new DataTable();
            DataTable dtResult = new DataTable();

            try
            {
                StartTimeCartLocationError = DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss");

                dtAllCartsId = GetAllCartsUsedToday();
                DataRow dr = dtResult.NewRow();

                foreach (DataRow dtRow in dtAllCartsId.Rows)
                {
                    if (!_plasticBagIds.Contains(dtRow["HumanRedableCartID"].ToString()))
                    {
                        DataTable dt = this.GetLastLocationsOfCart(dtRow["HumanRedableCartID"].ToString());
                        int currentCustomerId = 0;
                        int lastCustomerId = 0;
                        if (dt.Rows.Count > 1)
                        {
                            lastCustomerId = Convert.ToInt32(dt.Rows[1]["CustomerIDTo"].ToString());
                            currentCustomerId = Convert.ToInt32(dt.Rows[0]["CustomerIDTo"].ToString());
                            int currentcustomer = Convert.ToInt32(dt.Rows[0]["CustomerIDTo"].ToString());
                            int lastcustomer = Convert.ToInt32(dt.Rows[1]["CustomerIDTo"].ToString());

                            if (dt.Rows[1]["Event"].ToString() == "Incoming Soil")
                            {
                                dt.Rows[1]["Event"] = "Soil Receiving";
                            }
                            if (dt.Rows[1]["Event"].ToString() == "Outgoing Clean")
                            {
                                dt.Rows[1]["Event"] = "Clean Shipping";
                            }
                            if (dt.Rows[0]["Event"].ToString() == "Incoming Soil")
                            {
                                dt.Rows[0]["Event"] = "Soil Receiving";
                            }
                            if (dt.Rows[0]["Event"].ToString() == "Outgoing Clean")
                            {
                                dt.Rows[0]["Event"] = "Clean Shipping";
                            }

                            this.LastCartActivity = dt.Rows[1]["DateTime"].ToString() + " " + dt.Rows[1]["Event"].ToString() + " " + " Transfer ID: " + dt.Rows[1]["TransferID"].ToString() + " " + dt.Rows[1]["CustomerNameTo"].ToString();
                            this.CurrentCartActivity = dt.Rows[0]["DateTime"].ToString() + " " + dt.Rows[0]["Event"].ToString() + " " + " Transfer ID: " + dt.Rows[0]["TransferID"].ToString() + " " + dt.Rows[0]["CustomerNameTo"].ToString();
                        }
                        if (dt.Rows.Count > 1)
                        {
                            if (lastCustomerId != currentCustomerId && dt.Rows[0]["Event"].ToString() == dt.Rows[1]["Event"].ToString())
                            {
                                this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
                            }
                            else if (dt.Rows[0]["Event"].ToString() == dt.Rows[1]["Event"].ToString())
                            {
                                this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
                            }
                            if (dt.Rows[0]["Event"].ToString() == "Soil Receiving" && dt.Rows[1]["Event"].ToString() == "Clean Shipping")
                            {
                                if (currentCustomerId != lastCustomerId)
                                {
                                    this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
                                }
                            }
                        }
                    }
                }
                LogInErrorLoggingFile();
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            //commented code
            #region commented code

            //if (dtRow["HumanRedableCartID"].ToString() != "-1" && dtRow["HumanRedableCartID"].ToString() != "-2" && dtRow["HumanRedableCartID"].ToString() != "-3")
            //{
            //DataTable dt = this.GetLastLocationsOfCart(dtRow["HumanRedableCartID"].ToString());
            //int customerId = 0;
            //int lastCustomerId = 0;
            //if (dt.Rows.Count > 1)
            //{
            //    lastCustomerId = Convert.ToInt32(dt.Rows[1]["CustomerIDTo"].ToString());
            //    customerId = Convert.ToInt32(dt.Rows[0]["CustomerIDTo"].ToString());
            //    int currentcustomer = Convert.ToInt32(dt.Rows[0]["CustomerIDTo"].ToString());
            //    int lastcustomer = Convert.ToInt32(dt.Rows[1]["CustomerIDTo"].ToString());
            //    if (dt.Rows[1]["Event"].ToString() == "Incoming Soil")
            //    {
            //        dt.Rows[1]["Event"] = "Soil Receiving";
            //    }
            //    if (dt.Rows[1]["Event"].ToString() == "Outgoing Clean")
            //    {
            //        dt.Rows[1]["Event"] = "Clean Shipping";
            //    }
            //    if (dt.Rows[0]["Event"].ToString() == "Incoming Soil")
            //    {
            //        dt.Rows[0]["Event"] = "Soil Receiving";
            //    }
            //    if (dt.Rows[0]["Event"].ToString() == "Outgoing Clean")
            //    {
            //        dt.Rows[0]["Event"] = "Clean Shipping";
            //    }


            //    //this.LastCartActivity = dt.Rows[1]["Event"].ToString() + " " + dt.Rows[1]["DateTime"].ToString() + " Transfer ID: " + dt.Rows[1]["TransferID"].ToString() + " " + dt.Rows[1]["CustomerNameTo"].ToString();
            //    //this.CurrentCartActivity = dt.Rows[0]["Event"].ToString() + " " + dt.Rows[0]["DateTime"].ToString() + " Transfer ID: " + dt.Rows[0]["TransferID"].ToString() + " " + dt.Rows[0]["CustomerNameTo"].ToString();


            //    this.LastCartActivity = dt.Rows[1]["DateTime"].ToString() + " " + dt.Rows[1]["Event"].ToString() + " " + " Transfer ID: " + dt.Rows[1]["TransferID"].ToString() + " " + dt.Rows[1]["CustomerNameTo"].ToString();
            //    this.CurrentCartActivity = dt.Rows[0]["DateTime"].ToString() + " " + dt.Rows[0]["Event"].ToString() + " " + " Transfer ID: " + dt.Rows[0]["TransferID"].ToString() + " " + dt.Rows[0]["CustomerNameTo"].ToString();
            //}
            //if (dt.Rows.Count > 1)
            //{
            //    if (lastCustomerId != customerId && dt.Rows[0]["Event"].ToString() == dt.Rows[1]["Event"].ToString())
            //    {
            //        this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
            //    }
            //    else if (dt.Rows[0]["Event"].ToString() == dt.Rows[1]["Event"].ToString())
            //    {
            //        this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
            //    }
            //    if (dt.Rows[0]["Event"].ToString() == "Soil Receiving" && dt.Rows[1]["Event"].ToString() == "Clean Shipping")
            //    {
            //        if (customerId != lastCustomerId)
            //        {
            //            this.PrepareStringForLogInErrorLoggingFile(dtRow["HumanRedableCartID"].ToString());
            //        }
            //    }
            //}
            //}

            #endregion
        }




        private DataTable GetAllCartsUsedToday()
        {
            DataTable dt = new DataTable();
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("RptGetAllCartsUsedToday", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        private DataTable GetLastLocationsOfCart(string CartId)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetCartHistoryOfLast2Events", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = CartId;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        private void LogInErrorLoggingFile()
        {
            try
            {

                string strLogFileName = ConfigurationManager.AppSettings["CartErrorLogFilePath"].ToString();

                strLogFileName = strLogFileName + "\\" + StartTimeCartLocationError + " ErrorLog " + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss") + " .txt";

                if (File.Exists(strLogFileName))
                {
                    File.Delete(strLogFileName);
                }
                File.AppendAllText(strLogFileName, Convert.ToString(strSummaryReport));
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void PrepareStringForLogInErrorLoggingFile(string cartId)
        {
            try
            {
                this.strSummaryReport.Append("Cart ID : " + cartId + Environment.NewLine);
                this.strSummaryReport.Append("Current Event : " + this.CurrentCartActivity + Environment.NewLine);
                this.strSummaryReport.Append("Previous Event : " + this.LastCartActivity + Environment.NewLine);
                this.strSummaryReport.Append(Environment.NewLine);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        #endregion

        #region CreateManualCartEntryReport

        private void CreateManualCartEntryReport()
        {
            StartTimeManualCartENtry = DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss");
            DataTable dtManualCartsFromCleanShipping = GetAllManualCartsEntryToday();
            this.strSummaryReport = new StringBuilder();

            if (dtManualCartsFromCleanShipping.Rows.Count > 0)
            {

                this.strSummaryReport.Append("Clean Shipping : " + Environment.NewLine);
                foreach (DataRow dtRow1 in dtManualCartsFromCleanShipping.Rows)
                {

                    if (!_plasticBagIds.Contains(dtRow1["HumanRedableCartID"].ToString()))
                    {
                        //if (dtRow1["HumanReadableCartID"].ToString() != "-1" || dtRow1["HumanReadableCartID"].ToString() != "-2" || dtRow1["HumanReadableCartID"].ToString() != "-3")
                        //{
                        string DriverName = dtRow1["Driver"].ToString();
                        int customerId = Convert.ToInt32(dtRow1["CustomerID"].ToString());
                        string customerCode = GetCustomerCode(customerId);
                        DateTime DateTimeProcessed = Convert.ToDateTime(dtRow1["DateTimeProcessed"].ToString());
                        string DateTimeProcess = DateTimeProcessed.ToString("MM/dd/yyyy  HH:mm:ss");
                        //this.strSummaryReport.Append(dtRow1["DateTimeProcessed"].ToString() + "  " + "Manual entry Cart Id #" + dtRow1["HumanReadableCartID"].ToString() + Environment.NewLine);                                           
                        this.strSummaryReport.Append(DateTimeProcess + "  " + "Manual entry Cart Id #" + dtRow1["HumanReadableCartID"].ToString() + "  " + customerCode + "  " + DriverName + Environment.NewLine);
                    }

                }
                this.strSummaryReport.Append(Environment.NewLine);
            }

            DataTable dtManualCartsFromSoilReceiving = new DataTable();
            dtManualCartsFromSoilReceiving = GetAllManuallyEnteredCartTodaySoilReceiving();


            if (dtManualCartsFromSoilReceiving.Rows.Count > 0)
            {
                this.strSummaryReport.Append("Soil Receiving : " + Environment.NewLine);
                foreach (DataRow dtRow2 in dtManualCartsFromSoilReceiving.Rows)
                {
                    if (!_plasticBagIds.Contains(dtRow2["HumanRedableCartID"].ToString()))
                    {
                        string DriverName = dtRow2["DriverName"].ToString();
                        int customerId = Convert.ToInt32(dtRow2["CustomerID"].ToString());
                        string customerCode = GetCustomerCode(customerId);
                        DateTime DateTimeProcessed = Convert.ToDateTime(dtRow2["DateTimeProcessed"].ToString());
                        string DateTimeProcess = DateTimeProcessed.ToString("MM/dd/yyyy  HH:mm:ss");
                        //this.strSummaryReport.Append(dtRow2["DateTimeProcessed"].ToString() + "  " +  "Manual entry Cart Id #" + dtRow2["HumanReadableCartID"].ToString() + Environment.NewLine);
                        this.strSummaryReport.Append(DateTimeProcess + "  " + "Manual entry Cart Id #" + dtRow2["HumanReadableCartID"].ToString() + "  " + customerCode + "  " + DriverName + Environment.NewLine);
                        //this.strSummaryReport.Append("Current Event : " + this.CurrentCartActivity + Environment.NewLine);
                        //this.strSummaryReport.Append("Previous Event : " + this.LastCartActivity + Environment.NewLine);
                    }
                }
                this.strSummaryReport.Append(Environment.NewLine);
            }
            this.LogInManualCartLoggingIntoFile();
        }

        private DataTable GetAllManualCartsEntryToday()
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("GetAllManuallyEnteredCartToday", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        private DataTable GetAllManuallyEnteredCartTodaySoilReceiving()
        {
            DataTable dt = new DataTable();
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("GetAllManuallyEnteredCartTodaySoilReceiving", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        private void LogInManualCartLoggingIntoFile()
        {
            try
            {

                //strSummaryReport.Append("Current Activity :- Cart ID:" + cartId + " Entered for client: " + cusName + " By user : " + TenderCareInformationSystemForm.UserName + Environment.NewLine);
                //strSummaryReport.Append("Last Activity :- " + this.LastCartActivity);
                //string strLogFileName = "E:\\Tender-Care\\Customers";
                //string strLogFileName = "D:\\ReportScheduler\\CartErrorLogs";
                string strLogFileName = ConfigurationManager.AppSettings["ManualEntryLogFilePath"].ToString();

                strLogFileName = strLogFileName + "\\" + StartTimeManualCartENtry + " ManualEntry" + " .txt";

                if (File.Exists(strLogFileName))
                {
                    File.Delete(strLogFileName);
                }
                File.AppendAllText(strLogFileName, Convert.ToString(strSummaryReport));
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion

        #region Delete stale reports

        private void DeleteStaleReports()
        {
            try
            {

                DataTable dtReports = TenderCareSystem.BL.AutomationSettings.GetAutomationSettings();
                string ReportName = string.Empty;
                string ScheduledTime = string.Empty;
                string IsActive = string.Empty;
                int LastDateOfSTaleReports = 60;
                for (int i = 0; i < dtReports.Rows.Count; i++)
                {
                    ReportName = dtReports.Rows[i]["ReportName"].ToString();
                    ScheduledTime = dtReports.Rows[i]["ScheduledTime"].ToString();
                    IsActive = dtReports.Rows[i]["IsActive"].ToString();
                    if (ReportName == "CleanStaleReports")
                    {
                        var CountDownDays = ScheduledTime;
                        LastDateOfSTaleReports = Convert.ToInt32(CountDownDays.ToString());
                    }
                }
                //Get the list of all files order by date
                //filter the list which are older than 60 days
                //delete all the files
                string path = ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                //"E:\\Tender-Care\\Test folder for new structure";
                string bkpPath = ConfigurationManager.AppSettings["BackupFolder"].ToString();

                List<string> files = new List<string>();

                DirectoryInfo objDirectoryInfo = new DirectoryInfo(path);
                FileInfo[] allFiles = objDirectoryInfo.GetFiles("*.*", SearchOption.TopDirectoryOnly);
                FileInfo[] javascriptFiles = objDirectoryInfo.GetFiles("*.*", SearchOption.AllDirectories);

                DataTable dt = new DataTable();

                dt.Columns.Add("FileName");
                dt.Columns.Add("CreatedDateTime");
                dt.Columns.Add("ModifiedDateTime");
                dt.Columns.Add("FilePath");
                foreach (FileInfo file in javascriptFiles)
                {
                    DataRow dataRowNew = dt.NewRow();
                    dataRowNew["FileName"] = file.Name;
                    dataRowNew["CreatedDateTime"] = file.CreationTime;
                    dataRowNew["ModifiedDateTime"] = file.LastWriteTime;
                    dataRowNew["FilePath"] = file.DirectoryName + "\\" + file.Name;
                    dt.Rows.Add(dataRowNew);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    string createdDateTime = dr["CreatedDateTime"].ToString();
                    DateTime dtCurrentDate = DateTime.Parse(createdDateTime);
                    //string lastDate = GetTheLastDayOfStaleReports();
                    DateTime LastDate = DateTime.Now.AddDays(-LastDateOfSTaleReports);
                    //LastDate = Convert.ToDateTime(LastDate.AddDays(-60).ToString("MM/dd/yyyy  HH:mm:ss")); 
                    if (dtCurrentDate < LastDate)
                    {
                        string path1 = dr["FilePath"].ToString();
                        string path2 = bkpPath + "\\" + dr["FileName"].ToString();
                        if (!File.Exists(path1))
                        {
                            // This statement ensures that the file is created,
                            // but the handle is not kept.
                            using (FileStream fs = File.Create(path1)) { }
                        }

                        // Ensure that the target does not exist.
                        if (File.Exists(path2))
                            File.Delete(path2);

                        // Move the file.
                        File.Move(path1, path2);

                    }
                }


            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion

        #region Cart Tracking report

        private void GetCartTrackingReportData()
        {
            GetCartTrackingReportDataForAllCustomers();
        }
        /// <summary>
        /// Created by: Umesh W.      Date: 12th May 2022
        /// Remarks: Fetches the Summary for the CartTracking 
        ///          Report.
        /// </summary>
        public void GetCartTrackingReportDataForAllCustomers()
        {




            //MessageBox.Show("Function begin");
            DataTable dtCustomerWithPendingCarts = new DataTable();
            //dtCustomerWithPendingCarts.Columns.Add("Count");
            dtCustomerWithPendingCarts.Columns.Add("Value");
            DataTable dtCustomerWithMaxDays = new DataTable();
            dtCustomerWithMaxDays.Columns.Add("Value");
            dtCustomerWithMaxDays.Columns.Add("Count", typeof(int));
            bool isValid = false;
            int iterator = 0;
            String PendingCartsString = string.Empty;
            String MaxDaysCustomerString = string.Empty;
            int TotalNumberOfCartsOfAllCustomers = 0;
            bool isCustomerReportValid = false;
            try
            {
                try
                {
                    String ReportName = string.Empty;
                    String ReportScheduledTime = "";
                    //MessageBox.Show("Line no 859 Cart Tracking  - before checking report flag");
                    DataTable dtResult = Customer.GetReportExecutionTime("CartTrackingReport");
                    //MessageBox.Show("Line no 861 Cart Tracking  - after checking report flag" + dtResult.Rows[0]["ReportName"].ToString());
                    for (int i = 0; i < dtResult.Rows.Count; i++)
                    {
                        ReportName = dtResult.Rows[i]["ReportName"].ToString();

                        if (ReportName == "CartTrackingReport")
                        {
                            ReportScheduledTime = dtResult.Rows[i]["ScheduledTime"].ToString();
                        }
                    }
                    if (ReportScheduledTime != "")
                    {
                        DateTime ScheduleddateTime = DateTime.ParseExact(ReportScheduledTime, "HH:mm:ss",
                                            CultureInfo.InvariantCulture);
                        DateTime currentDateTime = DateTime.Now;
                        if (currentDateTime >= ScheduleddateTime)
                        {
                            isValid = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }

                //MessageBox.Show("isValid" + isValid);
                if (isValid)
                {
                    List<Entities.Customer> customers = new List<Entities.Customer>();
                    try
                    {
                        customers = Customer.CustomerSelect();
                    }
                    catch (Exception ex)
                    {
                        ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                    }
                    DateTime date1 = new DateTime(2021, 09, 13);
                    //DateTime date1 = new DateTime(2018, 09, 13);
                    foreach (Entities.Customer value in customers)
                    {
                        //if (value.ID == 57)
                        //{
                           
                            this.customerID = value.ID;
                            this.customerName = value.DeliverToName;
                            this.customerAbbreviation = Customer.GetCustomerAbbreviation(value.ID);

                            this.dtCartTrackingInformation =
                                CartTracking.GetCartTrackingWithAgingInformation(date1, DateTime.Now, value.ID);

                            if ((this.dtCartTrackingInformation != null) &&
                                (this.dtCartTrackingInformation.Rows.Count > 0))
                            {

                                string colorvisual = string.Empty;
                                foreach (DataRow dtRow in this.dtCartTrackingInformation.Rows)
                                {
                                    string color = String.Empty;
                                    if (dtRow["ColorVisual"].ToString() == "")
                                    {
                                        color = "255,255,255";
                                    }
                                    else
                                    {
                                        color = dtRow["ColorVisual"].ToString();
                                    }

                                    //if (color == "")
                                    //{
                                    //    colorvisual = "Black";
                                    //    dtRow["Color"] = "White";
                                    //    dtRow["MachineReadableCartId"] = "#FFFFFF";
                                    //}
                                    //else
                                    //{
                                    //colorvisual = getColorVisual(color);
                                    var colorValues = color.Split(',');
                                    Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                                    string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                                    dtRow["ColorVisual"] = "#" + hex;
                                    //}
                                }


                                this.dsCartTracking = new System.Data.DataSet();
                                this.dsCartTracking.Tables.Add(this.dtCartTrackingInformation);

                                if (this.dtCartTrackingInformation.Rows.Count > 0)
                                {
                                    this.OpenReportViewerForAllCustomers(TenderCareSystem.Enums.ReportNameEnum.CartTracking, this.dsCartTracking);
                                    //commented by Umsh on 07/07/2022 for ignoring the flag as per requested by Richard
                                    //isCustomerReportValid = CheckCustomerReportCondition(TenderCareSystem.Enums.ReportNameEnum.CartTracking, this.dsCartTracking);
                                    isCustomerReportValid = true;
                                    if (isCustomerReportValid)
                                    {
                                        PendingCartsString = GenerateCustomerWiseDataForSummaryReport(dsCartTracking.Tables[0]);
                                        DataRow dr = dtCustomerWithPendingCarts.NewRow();
                                        dr["Value"] = PendingCartsString;
                                        dtCustomerWithPendingCarts.Rows.Add(dr);

                                        MaxDaysCustomerString = GenerateCustomerMaxDaysString(dsCartTracking.Tables[0]);
                                        var resultarr = MaxDaysCustomerString.Split(' ');
                                        DataRow drNew = dtCustomerWithMaxDays.NewRow();
                                        drNew["Value"] = MaxDaysCustomerString;
                                        drNew["Count"] = resultarr[0];
                                        dtCustomerWithMaxDays.Rows.Add(drNew);
                                    }
                                }
                            }
                            iterator = iterator + 1;
                            TotalNumberOfCartsOfAllCustomers = TotalNumberOfCartsOfAllCustomers + dsCartTracking.Tables[0].Rows.Count;
                        }
                    //}

                    GenerateSummaryReportTextFormat(dtCustomerWithPendingCarts, dtCustomerWithMaxDays, TotalNumberOfCartsOfAllCustomers);
                    Customer.InsertReportAutomationLog("CartTrackingReport");
                }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            this.Close();

            //SendCTRReportAutomationMail();

        }

        private void GenerateSummaryReportTextFormat(DataTable dtPendingCartsString, DataTable dtMaxDaysCustomerString, int TotalNumberOfCartsOfAllCustomers)
        {
            string TotalNumberOfCartsOfAllCustomersFormatted = TotalNumberOfCartsOfAllCustomers.ToString();
            try
            {
                if (TotalNumberOfCartsOfAllCustomers > 999)
                {
                    TotalNumberOfCartsOfAllCustomersFormatted = TotalNumberOfCartsOfAllCustomers.ToString("N0");
                    //TotalNumberOfCartsOfAllCustomers = Int32.Parse(String.Format("{0:n0}", TotalNumberOfCartsOfAllCustomers.ToString()));
                }
                StringBuilder strSummaryReport = new StringBuilder();
                strSummaryReport.Append("CTR Summary " + DateTime.Now + "\t");
                strSummaryReport.AppendLine();
                strSummaryReport.AppendLine();
                strSummaryReport.Append(TotalNumberOfCartsOfAllCustomersFormatted + " Total");
                strSummaryReport.AppendLine();
                strSummaryReport.AppendLine();

                dtMaxDaysCustomerString.DefaultView.Sort = "Count DESC";
                dtMaxDaysCustomerString = dtMaxDaysCustomerString.DefaultView.ToTable();

                for (int i = 0; i < dtPendingCartsString.Rows.Count; i++)
                {
                    strSummaryReport.Append(dtPendingCartsString.Rows[i]["Value"]);
                    strSummaryReport.AppendLine();
                }
                strSummaryReport.AppendLine();
                for (int i = 0; i < dtMaxDaysCustomerString.Rows.Count; i++)
                {
                    strSummaryReport.Append(dtMaxDaysCustomerString.Rows[i]["Value"]);
                    strSummaryReport.AppendLine();
                }
                //07/08/2022
                //D:\TCIS Major\TCIS Reports\CTR Summaries
                string strLogFileName = "D:\\TCIS Major\\TCIS Reports\\CTR Summaries";
                //string strLogFileName = Application.StartupPath + "\\CTR PDFs\\" + this.customerAbbreviation + "\\";
                //this.autoReportFilePath = Application.StartupPath + "\\CTR PDFs\\" + this.customerAbbreviation + "\\";
                //Cart Tracking Summary 
                strLogFileName = strLogFileName + "\\" + "CTR Summary " + DateTime.Now.ToString("yyyy-MM-dd HH..mm") + " " + TotalNumberOfCartsOfAllCustomers + ".txt";
                if (File.Exists(strLogFileName))
                {
                    File.Delete(strLogFileName);
                }
                File.AppendAllText(strLogFileName, Convert.ToString(strSummaryReport));
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private string GenerateCustomerMaxDaysString(DataTable dtCustomerWiseCartTracking)
        {
            string pendingCarts = string.Empty;
            try
            {
                int currentValue = 0;
                int highestValue = 0;
                int count = 0;
                foreach (DataRow row in dtCustomerWiseCartTracking.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (currentValue > highestValue)
                    {
                        highestValue = currentValue;
                    }
                }
                foreach (DataRow row in dtCustomerWiseCartTracking.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (highestValue == currentValue)
                    {
                        count = count + 1;
                    }
                }
                pendingCarts = highestValue + " " + this.customerAbbreviation;
                return pendingCarts;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return pendingCarts;
        }


        /// <summary>
        /// Function opens report viewer and displays report into it
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewerForAllCustomers(TenderCareSystem.Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        {
            try
            {
                ReportViewer objReportViewerForm = new ReportViewer(0);
                objReportViewerForm.ReportName = objRptName;
                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportParameters =
                    this.GetReportParameters(dsReportDataset.Tables[0].Rows.Count);
                objReportViewerForm.CustomerID = this.customerID;
                objReportViewerForm.CustomerName = this.customerName;

                List<Entities.SelectSingleCustomersReports_Result> objReports = Customer.SelectSingleCustomersReports(customerID);
                var checkCTRReport = objReports.Where(x => x.ReportID == 6);

                var item = (from items in objReports
                            where items.ReportID == 6
                            select items).FirstOrDefault();

                bool isCTRReportEnabled = item.Rooms.Value;
                objReportViewerForm.IsCTRReportEnabledForCustomer = isCTRReportEnabled;
                objReportViewerForm.TopMost = true;
                objReportViewerForm.Show();
                objReportViewerForm.Close();
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private string GenerateCustomerWiseDataForSummaryReport(DataTable dtCustomerWiseCartTracking)
        {
            string pendingCarts = string.Empty;
            try
            {
                int currentValue = 0;
                int highestValue = 0;
                int count = 0;
                foreach (DataRow row in dtCustomerWiseCartTracking.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (currentValue > highestValue)
                    {
                        highestValue = currentValue;
                    }
                }
                foreach (DataRow row in dtCustomerWiseCartTracking.Rows)
                {
                    currentValue = Int32.Parse(row.Field<string>("NoOfDays"));
                    if (highestValue == currentValue)
                    {
                        count = count + 1;
                    }
                }
                pendingCarts = this.customerAbbreviation + " " + dtCustomerWiseCartTracking.Rows.Count + " " + count + "@" + highestValue;
                return pendingCarts;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return pendingCarts;
        }

        #endregion

        #region Log Internet connection

        private void LogInternetConnectionCheck()
        {

            try
            {
                StringBuilder strInternetConnectionReport = new StringBuilder();
                bool Isconnection = CheckNetworkConnection();

                if (Isconnection)
                {
                    strInternetConnectionReport.Append(DateTime.Now.ToString("dd/MM/yyyy  HH_mm_ss") + "  Internet connection : " + "Succeed" + Environment.NewLine);
                }
                if (!Isconnection)
                {
                    strInternetConnectionReport.Append(DateTime.Now.ToString("dd/MM/yyyy  HH_mm_ss") + "  Internet connection : " + "Failed" + Environment.NewLine);
                }

                string strLogFileName = ConfigurationManager.AppSettings["InternetLogFilePath"].ToString();

                strLogFileName = strLogFileName + "\\" + " InternetConnectionLog " + DateTime.Now.ToString("yyyy-MM-dd ") + " .txt";

                //if (File.Exists(strLogFileName))
                //{
                //    File.Delete(strLogFileName);
                //}
                File.AppendAllText(strLogFileName, Convert.ToString(strInternetConnectionReport));

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private bool CheckNetworkConnection()
        {
            try
            {
                Ping myPing = new Ping();
                String host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                return (reply.Status == IPStatus.Success);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return false;
            }
        }


        #endregion

        #region Creat Monthly Folders Of Client

        private void CreatMonthlyFoldersOfClient()
        {
            try
            {
                MessageBox.Show("Start of program");
                List<Customer> objCustomer = new List<Customer>();

                DataTable dtCustomers = new DataTable();
                //objCustomer = Customer.CustomerListSelect(1);
                dtCustomers = GetCustomerListSelect();

                MessageBox.Show("After database query");
                // Get Datatable
                //DataTable dtCustomer = Common.ListToDataTable(objCustomer);
                MessageBox.Show("Count" + dtCustomers.Rows.Count);
                foreach (DataRow dtRow in dtCustomers.Rows)
                {
                    string customerName = dtRow["DeliverToName"].ToString();
                    string customerCode = Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRow["ID"].ToString()));

                    MessageBox.Show(customerName + " " + customerCode);
                    this.CreateCustomerWiseFolders(customerName, customerCode);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
           
        }

        private DataTable GetCustomerListSelect()
        {
            DataTable dt = new DataTable();

            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("CustomerListSelect", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = 1;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;

        }

        private void CreateCustomerWiseFolders(string customerName, string customerCode)
        {
            try
            {
                //MessageBox.Show("Creating folder for "+customerName);
                string filePath = string.Empty;
                //filePath ="D:\\TCIS Major\\Customers\\"+ customerName;
                //string basePath = "D:\\TCIS Major\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                string basePath = "D:\\TCIS Major\\TCIS Reports\\CustomerWise";
                //string basePath = "E:\\Tender-Care\\Test folder for new structure";
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                //MessageBox.Show(basePath + "\\" + MonthYear);
                this.CreateIfMissing(basePath + "\\" + MonthYear);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Deliveries");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Pick-ups");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Reports \\" + "Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports" + "\\" + "Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - All Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Spa");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Cart Tracking (CTR)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Clean Shipping (DM)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Misc");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Receiving (PU)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Clean Correlation (SCC)");
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
        }

        private void CreateIfMissing(string path)
        {
            System.IO.Directory.CreateDirectory(path);
        }

        #endregion

        #region Cart packer error logging

        private void GetCartPackerErrors() 
        {
            DataTable dt = GetCartPackerErrorsinDataTable();

            string reportPath = Application.StartupPath+"/"+"CartPackerError";

            reportPath = reportPath + ".txt";

            if (File.Exists(reportPath))
            {
                File.Delete(reportPath);
            }
          
            foreach (DataRow dr in dt.Rows)
            {
                this.strSummaryReport.Append("OutgoingCleanNumber : " + dr["OutgoingCleanNumber"].ToString() + "   Cart count"+ dr["cartCount"].ToString() + Environment.NewLine);
            }

            File.AppendAllText(reportPath, Convert.ToString(strSummaryReport));
        }

        private DataTable GetCartPackerErrorsinDataTable()
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetCartPackerErrors", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }                
                }
            
                return dt;
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        
        }

        #endregion
        
        #region common code


        /// <summary>
        /// Created by: Ravi K      Date: 11th Dec 2013
        /// Remarks: Fetches the Summary for the CartTracking 
        ///          Report.a
        /// </summary>



        private string GetCustomerCode(int customerId)
        {
            DataTable dt = new DataTable();
            string customerCode = "";

            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("CustomerSelectSingleID", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ID", SqlDbType.VarChar).Value = customerId;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    customerCode = dt.Rows[0]["Abbreviation"].ToString();
                }

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return customerCode;
        }

        private void OpenReportViewer(TenderCareSystem.Enums.ReportNameEnum objRptName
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
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private List<ReportParameter> GetReportParameters(
            int cartCount, Double totalWt, double wtIgnored, double perIgnored)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            try
            {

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

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return this.objReportParameterList;
        }

        internal static DataTable GetDataForPPOHReport()
        {
            DataTable dt = new DataTable();

            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("RptPPOHReport", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 01-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="cartCount">Parameter to send to report.</param>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(int cartCount)
        {
            DateTime date1 = new DateTime(2021, 09, 13);
            //DateTime date1 = new DateTime(2018, 09, 13);  
            // Set report parameters+
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "FromDate", VC.ToString(date1.ToShortDateString())));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "ToDate", VC.ToString(DateTime.Now.ToShortDateString())));

            //Written the below if condition by Ravi K on 11th Dec 2013
            //to skip the parameters in CartLocationSummary report being 
            //considered for the cart tracking report.
            if (this.reportNameEnum != ReportNameEnum.CartTrackingByLocationSummary)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CartCount", VC.ToString(cartCount)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CustomerName", VC.ToString("<All>")));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        //private bool CheckCustomerReportCondition(TenderCareSystem.Enums.ReportNameEnum objRptName, DataSet dsReportDataset)
        //{
        //    bool isCTRReportEnabled = false;
        //    try
        //    {
        //        List<Entities.SelectSingleCustomersReports_Result> objReports = Customer.SelectSingleCustomersReports(customerID);
        //        var checkCTRReport = objReports.Where(x => x.ReportID == 6);

        //        var item = (from items in objReports
        //                    where items.ReportID == 6
        //                    select items).FirstOrDefault();

        //        isCTRReportEnabled = item.Rooms.Value;

        //        return isCTRReportEnabled;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //    return isCTRReportEnabled;

        //}
        #endregion


        #region Insert Cart Location Data For cart List

        public static List<Entities.vwCart> vwCartSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCart> objResult =
                objCon.objTenderCareSystemContainer.vwCartSelect();

            return objResult.ToList<Entities.vwCart>();
        }

        public static void UpdateInsertCartLocationData(int cartId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateInsertCartLocationData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
        }

        public void InsertCartLocationDataForCartList()
        {
            List<vwCart> objCart = new List<vwCart>();
            //commented by Umesh for testing
            objCart = vwCartSelect();
            // Get Datatable and add one new column to it ie CustomerName
            DataTable dtCart = Common.ListToDataTable(objCart);

            foreach (DataRow dr in dtCart.Rows)
            {                
                int cartId = Convert.ToInt32(dr["HumanRedableCartID"].ToString());
                UpdateInsertCartLocationData(cartId);

            }


        }

        #endregion

        #region Insert Invoice Data Of Last Week
        private void InsertInvoiceDataOfLastWeek()
        {

            DataTable SelectionDataTable = new DataTable();
            SelectionDataTable.Columns.Add("CustomerId",typeof(int));
            SelectionDataTable.Columns.Add("CustomerDivisionId", typeof(int));
            SelectionDataTable.Columns.Add("FromDateTime", typeof(DateTime));
            SelectionDataTable.Columns.Add("ToDateTime", typeof(DateTime));

            var BillingDates = GetLastAndCurrentMonday();

            DateTime fromdate = BillingDates.Item1;
            DateTime todate = BillingDates.Item2;

            //DateTime fromdate = DateTime.ParseExact("04/22/2024 05:00", "MM/dd/yyyy HH:mm", null);
            //DateTime todate = DateTime.ParseExact("04/28/2024 05:00", "MM/dd/yyyy HH:mm", null);

            DataTable dtCustomers = new DataTable();
            dtCustomers = GetCustomerListSelect();

            foreach (DataRow dtRow in dtCustomers.Rows)
            {
                // Adding rows for each division (1, 2, 3) for the current customer
                SelectionDataTable.Rows.Add(Convert.ToInt32(dtRow["ID"]), 1, fromdate, todate);
                SelectionDataTable.Rows.Add(Convert.ToInt32(dtRow["ID"]), 2, fromdate, todate);
                SelectionDataTable.Rows.Add(Convert.ToInt32(dtRow["ID"]), 3, fromdate, todate);
            }

            foreach (DataRow dr in SelectionDataTable.Rows)
            {

                GenerateAndSaveInvoices(fromdate, todate, Convert.ToInt32(dr["CustomerId"]), Convert.ToInt32(dr["CustomerDivisionId"]));

            }

            
            //GenerateAndSaveInvoices(fromdate, todate, 63, 1);

        }


        public static DataTable GetBillingDataForInvoiceGeneration(int custId, int custDiv, DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBillingDataForInvoiceGeneration", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate.ToString("MM/dd/yyyy HH:mm");
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate.ToString("MM/dd/yyyy HH:mm");
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@CustomerDivisionID", SqlDbType.VarChar).Value = custDiv;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;
        }

        private string GetCostCenterAbbreviation(int divisionId)
        {
            switch (divisionId)
            {
                case 1:
                    return "R";
                case 2:
                    return "F";
                case 3:
                    return "S";
                default:
                    return "Unknown";
            }
        }


        private Totals CalculateTotals(DataTable dataTable)
        {
            decimal totalNetWeight = 0;
            int totalQuantity = 0;
            decimal totalCost = 0;

            foreach (DataRow row in dataTable.Rows)
            {
                decimal netWeight = Convert.ToDecimal(row["NetWeight"]);
                int quantity = Convert.ToInt32(row["Quanity"]);
                byte billingMethod = Convert.ToByte(row["BillingMethod"]);
                int customerId = Convert.ToInt32(row["CustomerID"]);
                int divisionId = Convert.ToInt32(row["CustomerDivisionID"]);
                int linenItemId = Convert.ToInt32(row["LinenItemID"]);

                decimal unitCost = GetUnitCostInDollarForBilling(customerId, divisionId, linenItemId);
                decimal weightOrQuantity = (billingMethod == 0) ? netWeight : quantity;

                totalNetWeight += netWeight;
                totalQuantity += quantity;
                totalCost += unitCost * weightOrQuantity;
            }

            return new Totals
            {
                TotalNetWeight = totalNetWeight,
                TotalQuantity = totalQuantity,
                TotalCost = totalCost
            };
        }

        public static decimal GetUnitCostInDollarForBilling(int custId, int custDiv, int linenItemId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetUnitCostInDollarForBilling", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costcenterID", SqlDbType.VarChar).Value = custDiv;
                cmd.Parameters.Add("@linenItemId", SqlDbType.VarChar).Value = linenItemId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToDecimal(dt.Rows[0]["UnitCost"].ToString());
                    }
                    else
                    {
                        return 0;
                    }
                }

            }


        }

        private void InsertInvoiceDetail(int invoiceNumber, DataRow row, int customerId, int divisionId)
        {
            decimal unitCost = GetUnitCostInDollarForBilling(
                Convert.ToInt32(row["CustomerID"]),
                Convert.ToInt32(row["CustomerDivisionID"]),
                Convert.ToInt32(row["LinenItemID"])
            );

            InsertInvoiceValuesInDetail(invoiceNumber,
                                                   Convert.ToDateTime(row["DelDate"]),
                                                   row["DelTime"].ToString(),
                                                   row["Day"].ToString(),
                                                   customerId,
                                                   divisionId,
                                                   row["ManifestNumber"].ToString(),
                                                   Convert.ToInt32(row["CartID"]),
                                                   Convert.ToInt32(row["BillingMethod"]),
                                                   Convert.ToDecimal(row["NetWeight"]),
                                                   Convert.ToInt32(row["Quanity"]),
                                                   Convert.ToInt32(row["LinenItemID"]),
                                                   unitCost,
                                                   row["OutgoingCleanNumber"].ToString());
        }

        // Totals class to hold aggregated values
        private class Totals
        {
            public decimal TotalNetWeight { get; set; }
            public int TotalQuantity { get; set; }
            public decimal TotalCost { get; set; }
        }


        public static Tuple<DateTime, DateTime> GetUsageDates()
        {
            // Use the current date as the invoice date
            DateTime invoiceDate = DateTime.Now;

            // Get the last day of the current month
            DateTime lastDayOfMonth = new DateTime(invoiceDate.Year, invoiceDate.Month, DateTime.DaysInMonth(invoiceDate.Year, invoiceDate.Month));

            // Get the Monday and Sunday of the week containing the invoice date
            DateTime weekStart = invoiceDate.AddDays(-(int)invoiceDate.DayOfWeek + (int)DayOfWeek.Monday);
            DateTime weekEnd = weekStart.AddDays(6);

            // If the week spans the end of the month and it's not a Sunday
            if (lastDayOfMonth.DayOfWeek != DayOfWeek.Sunday && invoiceDate > lastDayOfMonth.AddDays(-6))
            {
                if (invoiceDate <= lastDayOfMonth)
                {
                    // Part of the week in the old month
                    return Tuple.Create(weekStart, lastDayOfMonth);
                }
                else
                {
                    // Part of the week in the new month
                    return Tuple.Create(lastDayOfMonth.AddDays(1), weekEnd);
                }
            }

            // Normal week
            return Tuple.Create(weekStart, weekEnd);
        }


        private void GenerateAndSaveInvoices(DateTime fromdate, DateTime todate, int custId, int custDivId)
        {
            try
            {

                DataTable billingData = GetBillingDataForInvoiceGeneration(custId, custDivId, fromdate, todate);

                if (billingData.Rows.Count> 0)
                {
                    // Generate invoice metadata
                    int invoiceNumber = GetInvoiceNumberByCustomerAndCostCenter(custId, custDivId, fromdate, todate);
                    string customerCode = Customer.GetCustomerAbbreviation(custId);
                    string costCenter = GetCostCenterAbbreviation(custDivId);
                    string invoiceNumberString = DateTime.Now.ToString("yyyyMMdd") + customerCode + "\\" + costCenter + invoiceNumber;

                    // Calculate totals
                    Totals totals = CalculateTotals(billingData);

                    // Insert header
                    var usageDates = GetUsageDates();
                    InsertValuesInInvoiceHeader(invoiceNumber, totals.TotalNetWeight, totals.TotalCost, usageDates.Item1, usageDates.Item2,
                                                           invoiceNumberString, DateTime.Now, fromdate, todate, custId, custDivId, totals.TotalQuantity);

                    // Insert details
                    foreach (DataRow row in billingData.Rows)
                    {
                        InsertInvoiceDetail(invoiceNumber, row, custId, custDivId);
                    }

                    //MessageBox.Show("Invoice generated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                // Log and handle exceptions
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static void InsertValuesInInvoiceHeader(int invoiceNumber, decimal totalNetWeight, decimal totalcost, DateTime Begindate, DateTime EndDate,
                                                      string invoiceNumberString, DateTime invoiceDate, DateTime selectedFromDate, DateTime selectedToDate,
                                                      int custId, int DivId, int totalQty)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertValuesInInvoiceHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@invoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                cmd.Parameters.Add("@totalNetWeight", SqlDbType.VarChar).Value = totalNetWeight;
                cmd.Parameters.Add("@totalcost", SqlDbType.VarChar).Value = totalcost;
                cmd.Parameters.Add("@Begindate", SqlDbType.VarChar).Value = Begindate;
                cmd.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = EndDate;
                cmd.Parameters.Add("@invoiceNumberString", SqlDbType.VarChar).Value = invoiceNumberString;
                cmd.Parameters.Add("@invoiceDate", SqlDbType.VarChar).Value = invoiceDate;
                cmd.Parameters.Add("@selectedFromDate", SqlDbType.VarChar).Value = selectedFromDate;
                cmd.Parameters.Add("@selectedToDate", SqlDbType.VarChar).Value = selectedToDate;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@DivId", SqlDbType.VarChar).Value = DivId;
                cmd.Parameters.Add("@totalQty", SqlDbType.VarChar).Value = totalQty;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

        }


        public static void InsertInvoiceValuesInDetail(int invoiceNumber, DateTime deldate, string deltime, string day, int custId, int DivId,
                                                        string manifestnumber, int cardId, int billingMethod, decimal netWt,
                                                        int qty, int linenItemId, decimal unitcostIndollar, string outgoingcleannumber)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertInvoiceValuesInDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@InvoiceNumber", SqlDbType.VarChar).Value = invoiceNumber;
                cmd.Parameters.Add("@delDate", SqlDbType.VarChar).Value = deldate;
                cmd.Parameters.Add("@delTime", SqlDbType.VarChar).Value = deltime;
                cmd.Parameters.Add("@day", SqlDbType.VarChar).Value = day;
                cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@DivisionId", SqlDbType.VarChar).Value = DivId;
                cmd.Parameters.Add("@manifestNumber", SqlDbType.VarChar).Value = manifestnumber;
                cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cardId;
                cmd.Parameters.Add("@billingMethod", SqlDbType.VarChar).Value = billingMethod;
                cmd.Parameters.Add("@netWt", SqlDbType.VarChar).Value = netWt;
                cmd.Parameters.Add("@Qty", SqlDbType.VarChar).Value = qty;
                cmd.Parameters.Add("@linenItemId", SqlDbType.VarChar).Value = linenItemId;
                cmd.Parameters.Add("@unitcostInDollar", SqlDbType.VarChar).Value = unitcostIndollar;
                cmd.Parameters.Add("@outgoingcleanNumber", SqlDbType.VarChar).Value = outgoingcleannumber;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

        }


        public static int GetInvoiceNumberByCustomerAndCostCenter(int custId, int costCenterId, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceNumberByCustomerAndCostCenter", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCenterId", SqlDbType.VarChar).Value = costCenterId;
                cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@todate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToInt32(dt.Rows[0]["InvoiceNumber"].ToString());
                    }
                    //else
                    //{
                    //    return 0;
                    //}
                    else
                    {
                        int invoiceNumber = GetInvoiceLastNumber() + 1;
                        //InvoiceHeaderInsert(custId, costCenterId, fromdate, toDate,invoiceNumber);
                        return invoiceNumber;

                    }
                }

            }
        }


        public static int GetInvoiceLastNumber()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetInvoiceLastNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToInt32(dt.Rows[0]["InvoiceNumber"].ToString());
                    }
                    else
                    {
                        return 6000000;
                    }
                }

            }
        }

        private Tuple<DateTime, DateTime> GetLastAndCurrentMonday()
        {
            // Get the current date
            DateTime today = DateTime.Today;

            // Calculate last week's Monday (5 AM to 5 AM)
            int daysToSubtractLastWeek = ((int)today.DayOfWeek - (int)DayOfWeek.Monday - 7) % 7;
            DateTime lastMonday = today.AddDays(daysToSubtractLastWeek).Date;

            // Calculate current week's Monday (5 AM to 5 AM)
            int daysToAddCurrentWeek = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
            DateTime currentMonday = today.AddDays(daysToAddCurrentWeek).Date;


            // Get today's date
            DateTime todayDate = DateTime.Today;

            // Find this week's Monday
            DateTime thisWeekMonday = today.AddDays(-(int)today.DayOfWeek + (int)DayOfWeek.Monday);

            // Calculate the previous week's Monday
            DateTime previousWeekMonday = thisWeekMonday.AddDays(-7);

            DateTime previousWeekSunday = previousWeekMonday.AddDays(6);

            return new Tuple<DateTime, DateTime>(previousWeekMonday.AddHours(5), previousWeekSunday.AddHours(5));
        }
        

        #endregion

    }

}

        



