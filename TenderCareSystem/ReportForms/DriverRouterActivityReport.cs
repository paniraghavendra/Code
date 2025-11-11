using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class DriverRouterActivityReport : Form
    {
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        
        int driverId = 0;
        string driverName = string.Empty;
        DateTime FromDate;
        DateTime ToDate;
        int tripCount = 0;
        public DriverRouterActivityReport()
        {
            InitializeComponent();
        }

        public DriverRouterActivityReport(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);
        }

        // Method to get DateTime from row handling nulls and invalid formats
        private DateTime GetDateFromRow(DataRow row, string columnName)
        {
            DateTime result;
            string format = "MM/dd/yyyy HH:mm:ss"; // Assuming the DateTime format is "dd/MM/yyyy HH:mm:ss"
            if (row[columnName] != DBNull.Value && DateTime.TryParseExact(row[columnName].ToString(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }
            return DateTime.MinValue.Date; // or any default value that makes sense in your context
        }


        private bool validateSelection()
        {
            bool flag = true;
            string startTime = "05:00:00";
            TimeSpan timeToAdd = TimeSpan.Parse(startTime);

            // Adding time to FromDate
            this.FromDate = this.dtpFromDate.Value.Date.Add(timeToAdd);

            // Adding time to ToDate
            this.ToDate = this.dtpToDate.Value.Date.Add(timeToAdd);

            // Validate date range
           if (this.FromDate > this.ToDate)
            {
                MessageBox.Show("From date must be before or equal to To date.", "Date Range Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                flag = false;
            }
            if (!(this.cboDriver.SelectedIndex > 0))
            {
                Common.ShowMessage("Please select Driver");
                this.cboDriver.Select();
                flag = false;
            }

            return flag;

        }

        private void ProcessReport()
        {
            try
            {
                this.driverId = VC.ToInt32(this.cboDriver.SelectedValue);
                this.driverName = this.cboDriver.Text.Trim();
                DataTable dtSoilReceiving = BL.IncomingSoil.GetDriverRouteActivityReportFForSoilReceiving(this.driverId,this.FromDate,this.ToDate);
                DataTable dtManifest = BL.IncomingSoil.GetDriverRouteActivityReportForManifest(this.driverId, this.FromDate, this.ToDate);

                // Create a new DataTable to hold the merged data
                DataTable mergedDataTable = new DataTable();
                // Add columns to the merged DataTable
                mergedDataTable.Columns.Add("DriverID", typeof(int));
                mergedDataTable.Columns.Add("DriverName", typeof(string));
                mergedDataTable.Columns.Add("ManifestNumber", typeof(string));
                mergedDataTable.Columns.Add("AssignmentTime", typeof(DateTime));
                mergedDataTable.Columns.Add("ManifestedCarts", typeof(int));
                mergedDataTable.Columns.Add("ManifestedCartsWeight", typeof(decimal));
                mergedDataTable.Columns.Add("CustomerID", typeof(int));
                mergedDataTable.Columns.Add("Customer", typeof(string));
                mergedDataTable.Columns.Add("IncomingSoilNumber", typeof(string));
                mergedDataTable.Columns.Add("SoilReceivingTime", typeof(DateTime));
                mergedDataTable.Columns.Add("SoilReceivedCarts", typeof(int));
                mergedDataTable.Columns.Add("SoilReceivedCartsWeight", typeof(decimal));

                // Dictionary to store manifest data for each day, customer, and driver
                Dictionary<string, DataRow> manifestData = new Dictionary<string, DataRow>();

                // Merge data from the Manifest DataTable
                // Merge data from the Manifest DataTable
                foreach (DataRow manifestRow in dtManifest.Rows)
                {
                    string key = manifestRow["DriverID"] + "_" + manifestRow["CustomerID"] + "_" + GetDateFromRow(manifestRow, "AssignmentTime").ToString("yyyy-MM-dd"); //GetDateFromRow(manifestRow, "AssignmentTime");

                    // Check if manifest data for this day, customer, and driver already exists
                    if (manifestData.ContainsKey(key))
                    {
                        // Merge manifest data into the existing row
                        DataRow existingRow = manifestData[key];
                        existingRow["ManifestNumber"] = manifestRow["ManifestNumber"];
                        existingRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                        existingRow["CustomerID"] = manifestRow["CustomerID"];
                        existingRow["Customer"] = manifestRow["Customer"];
                        existingRow["ManifestedCarts"] = manifestRow["Carts"];
                        existingRow["ManifestedCartsWeight"] = manifestRow["Weight"];
                    }
                    else
                    {
                        // Create a new row for the manifest data
                        DataRow newRow = mergedDataTable.NewRow();
                        newRow["DriverID"] = manifestRow["DriverID"];
                        newRow["DriverName"] = manifestRow["DriverName"];
                        newRow["ManifestNumber"] = manifestRow["ManifestNumber"];
                        newRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                        newRow["CustomerID"] = manifestRow["CustomerID"];
                        newRow["Customer"] = manifestRow["Customer"];
                        newRow["ManifestedCarts"] = manifestRow["Carts"];
                        newRow["ManifestedCartsWeight"] = manifestRow["Weight"];
                        // Set null for Soil Receiving columns
                        newRow["IncomingSoilNumber"] = DBNull.Value;
                        newRow["SoilReceivingTime"] = DBNull.Value;

                        // Add the new row to the mergedDataTable
                        mergedDataTable.Rows.Add(newRow);

                        // Add the manifest data to the dictionary
                        manifestData.Add(key, newRow);
                    }
                }

                // Merge data from the SoilReceiving DataTable
                // Merge data from the SoilReceiving DataTable
                foreach (DataRow soilReceivingRow in dtSoilReceiving.Rows)
                {
                    string key = soilReceivingRow["DriverID"] + "_" + soilReceivingRow["CustomerID"] + "_" + GetDateFromRow(soilReceivingRow, "SoilReceivingTime").ToString("yyyy-MM-dd"); //GetDateFromRow(soilReceivingRow, "SoilReceivingTime");

                    // Check if manifest data for this day, customer, and driver already exists
                    if (manifestData.ContainsKey(key))
                    {
                        // Update the existing row with soil receiving data
                        DataRow existingRow = manifestData[key];
                        existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
                        existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                        existingRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
                        existingRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
                    }
                    else
                    {
                        // Create a new row for the soil receiving data
                        DataRow newRow = mergedDataTable.NewRow();
                        newRow["DriverID"] = soilReceivingRow["DriverID"];
                        newRow["DriverName"] = soilReceivingRow["DriverName"];
                        // Set null for Manifest columns
                        newRow["ManifestNumber"] = DBNull.Value;
                        newRow["AssignmentTime"] = DBNull.Value;
                        newRow["CustomerID"] = DBNull.Value;
                        newRow["Customer"] = DBNull.Value;
                        newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
                        newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                        newRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
                        newRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];

                        // Add the new row to the mergedDataTable
                        mergedDataTable.Rows.Add(newRow);

                        // Add the soil receiving data to the dictionary
                        manifestData.Add(key, newRow);
                    }
                }

                mergedDataTable.Columns.Add("TimeDifference");
                foreach (DataRow dr in mergedDataTable.Rows)
                {

                    if (!String.IsNullOrEmpty(dr["AssignmentTime"].ToString()) && !String.IsNullOrEmpty(dr["SoilReceivingTime"].ToString()))
                    {
                        DateTime assignmentTime = Convert.ToDateTime(dr["AssignmentTime"]);
                        DateTime soilReceivingTime = Convert.ToDateTime(dr["SoilReceivingTime"]);
                        TimeSpan timeDifference = soilReceivingTime - assignmentTime;
                        dr["TimeDifference"] = timeDifference;
                    }


                }


               


                int prevCustId = -1; // Initialize to a value that doesn't match any actual customer ID
                int totalManifestedCarts = 0; // Initialize total manifested carts
                int totalSoilReceivedCarts = 0; // Initialize total soil received carts
                int totalManifestedCartsWeight = 0; // Initialize total manifested carts
                int totalSoilReceivedCartsWeight = 0; // Initialize total soil received carts




                // Iterate over the rows in reverse order to avoid issues with indices changing
                for (int i = mergedDataTable.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = mergedDataTable.Rows[i];

                    // Check if the "CustomerID" column value is not DBNull
                    if (dr["CustomerID"] != DBNull.Value)
                    {
                        int curCustId = Convert.ToInt32(dr["CustomerID"]);

                        // Check if the "ManifestedCarts" column value is not DBNull
                        if (dr["ManifestedCarts"] != DBNull.Value)
                        {
                            int manifestedCarts = Convert.ToInt32(dr["ManifestedCarts"]);
                            int manifestedCartsWeight = Convert.ToInt32(dr["ManifestedCartsWeight"]);
                            totalManifestedCarts += manifestedCarts;
                            totalManifestedCartsWeight += manifestedCartsWeight;
                        }

                        // Check if the "SoilReceivedCarts" column value is not DBNull
                        if (dr["SoilReceivedCarts"] != DBNull.Value)
                        {
                            int soilReceivedCarts = Convert.ToInt32(dr["SoilReceivedCarts"]);
                            int soilReceivedCartsWeight = Convert.ToInt32(dr["SoilReceivedCartsWeight"]);

                            totalSoilReceivedCarts += soilReceivedCarts;
                            totalSoilReceivedCartsWeight += soilReceivedCartsWeight;
                        }

                        // Check if the current customer ID is different from the previous one
                        if (prevCustId != curCustId)
                        {
                            if (prevCustId != -1)
                            {
                                // Add a new row with the total manifested carts and total soil received carts for the previous group
                                DataRow drNew = mergedDataTable.NewRow();
                                drNew["Customer"] = "Total";// +totalManifestedCarts;
                                drNew["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";// +totalManifestedCarts;//
                                drNew["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";// +totalManifestedCarts;//

                                mergedDataTable.Rows.InsertAt(drNew, i + 1);
                            }

                            // Reset total manifested carts and total soil received carts for the new group
                            totalManifestedCarts = 0;
                            totalSoilReceivedCarts = 0;
                            totalManifestedCartsWeight = 0;
                            totalSoilReceivedCartsWeight = 0;
                            // Update the previous customer ID
                            prevCustId = curCustId;
                        }
                    }
                }

                // Add a new row for the last group of rows
                if (prevCustId != -1)
                {
                    DataRow drNew = mergedDataTable.NewRow();
                    drNew["Customer"] = "Total";// +totalManifestedCarts;
                    drNew["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";// +totalManifestedCarts;//
                    drNew["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";// +totalManifestedCarts;//

                    mergedDataTable.Rows.InsertAt(drNew, 0);
                }


                if (mergedDataTable.Rows.Count > 0)
                {
                    mergedDataTable.Rows.RemoveAt(0);
                }

                DataTable dtReportData = new DataTable();

                if (dtReportData != null)
                {
                    dtReportData.Columns.Add("ManifestNumber");
                    dtReportData.Columns.Add("ManifestCustomerID");
                    dtReportData.Columns.Add("ManifestDateTime");
                    dtReportData.Columns.Add("ManifestDriverID");
                    dtReportData.Columns.Add("ManifestDriverName");
                    dtReportData.Columns.Add("ManifestDeliverToName");
                    dtReportData.Columns.Add("IncomingSoilNumber");
                    dtReportData.Columns.Add("IncomingSoilCustomerID");
                    dtReportData.Columns.Add("IncomingSoilDateTimeProcessed");
                    dtReportData.Columns.Add("IncomingSoilDriverID");
                    dtReportData.Columns.Add("IncomingSoilDriverName");
                    dtReportData.Columns.Add("IncomingSoilDeliverToName");
                    dtReportData.Columns.Add("TimeTaken");
                    dtReportData.Columns.Add("ManifestedCarts");
                    dtReportData.Columns.Add("SoilReceivedCarts");
                    dtReportData.Columns.Add("ManifestedCartsWeight");
                    dtReportData.Columns.Add("SoilReceivedCartsWeight");


                }

                //DataTable dt = BL.IncomingSoil.GetDriverRouteActivityReportFForSoilReceiving();

                foreach (DataRow drDt in mergedDataTable.Rows)
                {

                    DataRow dr = dtReportData.NewRow();
                    dr["ManifestNumber"] = drDt["ManifestNumber"].ToString();
                    dr["ManifestCustomerID"] = drDt["CustomerID"].ToString();
                    dr["ManifestDateTime"] = drDt["AssignmentTime"].ToString();
                    dr["ManifestDriverID"] = drDt["DriverID"].ToString();
                    dr["ManifestDriverName"] = drDt["DriverName"].ToString();
                    dr["ManifestDeliverToName"] = drDt["Customer"].ToString();
                    dr["IncomingSoilNumber"] = drDt["IncomingSoilNumber"].ToString();
                    dr["IncomingSoilCustomerID"] = drDt["CustomerID"].ToString();
                    dr["IncomingSoilDateTimeProcessed"] = drDt["SoilReceivingTime"].ToString();
                    dr["IncomingSoilDriverID"] = drDt["DriverID"].ToString();
                    dr["IncomingSoilDriverName"] = drDt["DriverName"].ToString();
                    dr["IncomingSoilDeliverToName"] = drDt["Customer"].ToString();
                    dr["ManifestedCarts"] = drDt["ManifestedCarts"].ToString();
                    dr["SoilReceivedCarts"] = drDt["SoilReceivedCarts"].ToString();
                    dr["ManifestedCartsWeight"] = drDt["ManifestedCartsWeight"].ToString();
                    dr["SoilReceivedCartsWeight"] = drDt["SoilReceivedCartsWeight"].ToString();

                    

                    dr["TimeTaken"] = drDt["TimeDifference"].ToString();

                    dtReportData.Rows.Add(dr);

                }

                DataSet dsSoilReceivingOthersReport = new DataSet();
                dsSoilReceivingOthersReport.Tables.Add(dtReportData);
                this.OpenReportViewer(Enums.ReportNameEnum.DriverRouteActivityReport
                       , dsSoilReceivingOthersReport, 0, 0, 0);
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {

                if (this.validateSelection())
                {
                    this.ProcessReportRef();
                }               
               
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
                objReportViewerForm.ReportName = ReportNameEnum.DriverRouteActivityReport;
                objReportViewerForm.PickUpDate = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters(
                    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                objReportViewerForm.Show();

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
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

                //DateTime dt = new DateTime();
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DriverName", this.driverName));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "FromDate", VC.ToString(this.FromDate.ToString())));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "ToDate", VC.ToString(this.ToDate.ToString())));

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private void DriverRouterActivityReport_Load(object sender, EventArgs e)
        {
            this.formLoad();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void formLoad()
        {
            this.dtpFromDate.Value = DateTime.Now.AddDays(-1);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

        }

        private void cboDriver_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private DataTable GenerateReportData(DataTable mergedDataTable)
        {
            DataTable dtReportData = new DataTable();
            dtReportData.Columns.Add("ManifestNumber");
            dtReportData.Columns.Add("ManifestCustomerID");
            dtReportData.Columns.Add("ManifestDateTime");
            dtReportData.Columns.Add("ManifestDriverID");
            dtReportData.Columns.Add("ManifestDriverName");
            dtReportData.Columns.Add("ManifestDeliverToName");
            dtReportData.Columns.Add("IncomingSoilNumber");
            dtReportData.Columns.Add("IncomingSoilCustomerID");
            dtReportData.Columns.Add("IncomingSoilDateTimeProcessed");
            dtReportData.Columns.Add("IncomingSoilDriverID");
            dtReportData.Columns.Add("IncomingSoilDriverName");
            dtReportData.Columns.Add("IncomingSoilDeliverToName");
            dtReportData.Columns.Add("TimeTaken");
            dtReportData.Columns.Add("ManifestedCarts");
            dtReportData.Columns.Add("SoilReceivedCarts");
            dtReportData.Columns.Add("ManifestedCartsWeight");
            dtReportData.Columns.Add("SoilReceivedCartsWeight");
            dtReportData.Columns.Add("TripId",typeof(int));

            foreach (DataRow drDt in mergedDataTable.Rows)
            {
                DataRow dr = dtReportData.NewRow();
                dr["ManifestNumber"] = drDt["ManifestNumber"].ToString();
                dr["ManifestCustomerID"] = drDt["CustomerID"].ToString();
                dr["ManifestDateTime"] = drDt["AssignmentTime"].ToString();
                dr["ManifestDriverID"] = drDt["DriverID"].ToString();
                dr["ManifestDriverName"] = drDt["DriverName"].ToString();
                dr["ManifestDeliverToName"] = drDt["Customer"].ToString();
                dr["IncomingSoilNumber"] = drDt["IncomingSoilNumber"].ToString();
                dr["IncomingSoilCustomerID"] = drDt["CustomerID"].ToString();
                dr["IncomingSoilDateTimeProcessed"] = drDt["SoilReceivingTime"].ToString();
                dr["IncomingSoilDriverID"] = drDt["DriverID"].ToString();
                dr["IncomingSoilDriverName"] = drDt["DriverName"].ToString();
                dr["IncomingSoilDeliverToName"] = drDt["Customer"].ToString();
                dr["ManifestedCarts"] = drDt["ManifestedCarts"].ToString();
                dr["SoilReceivedCarts"] = drDt["SoilReceivedCarts"].ToString();
                dr["ManifestedCartsWeight"] = drDt["ManifestedCartsWeight"].ToString();
                dr["SoilReceivedCartsWeight"] = drDt["SoilReceivedCartsWeight"].ToString();
                dr["TimeTaken"] = drDt["TimeDifference"].ToString();
                dr["TripId"] = Convert.ToInt32(drDt["TripId"].ToString());
                dtReportData.Rows.Add(dr);
            }

            return dtReportData;
        }
        
        private void CalculateTimeDifference(DataTable mergedDataTable)
        {
            mergedDataTable.Columns.Add("TimeDifference");
            foreach (DataRow dr in mergedDataTable.Rows)
            {
                if (!String.IsNullOrEmpty(dr["AssignmentTime"].ToString()) && !String.IsNullOrEmpty(dr["SoilReceivingTime"].ToString()))
                {
                    DateTime assignmentTime = Convert.ToDateTime(dr["AssignmentTime"]);
                    DateTime soilReceivingTime = Convert.ToDateTime(dr["SoilReceivingTime"]);
                    TimeSpan timeDifference = soilReceivingTime - assignmentTime;
                    dr["TimeDifference"] = timeDifference;
                }
            }
        }

        private DataTable MergeData(DataTable dtManifest, DataTable dtSoilReceiving)
        {
            DataTable mergedDataTable = new DataTable();
            mergedDataTable.Columns.Add("DriverID", typeof(int));
            mergedDataTable.Columns.Add("DriverName", typeof(string));
            mergedDataTable.Columns.Add("ManifestNumber", typeof(string));
            mergedDataTable.Columns.Add("AssignmentTime", typeof(DateTime));
            mergedDataTable.Columns.Add("ManifestedCarts", typeof(int));
            mergedDataTable.Columns.Add("ManifestedCartsWeight", typeof(decimal));
            mergedDataTable.Columns.Add("CustomerID", typeof(int));
            mergedDataTable.Columns.Add("Customer", typeof(string));
            mergedDataTable.Columns.Add("IncomingSoilNumber", typeof(string));
            mergedDataTable.Columns.Add("SoilReceivingTime", typeof(DateTime));
            mergedDataTable.Columns.Add("SoilReceivedCarts", typeof(int));
            mergedDataTable.Columns.Add("SoilReceivedCartsWeight", typeof(decimal));

            Dictionary<string, DataRow> manifestData = new Dictionary<string, DataRow>();

            foreach (DataRow manifestRow in dtManifest.Rows)
            {
                string key = manifestRow["DriverID"] + "_" + manifestRow["CustomerID"] + "_" + GetDateFromRow(manifestRow, "AssignmentTime").ToString("yyyy-MM-dd");

                if (manifestData.ContainsKey(key))
                {
                    DataRow existingRow = manifestData[key];
                    existingRow["ManifestNumber"] = manifestRow["ManifestNumber"];
                    existingRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                    existingRow["CustomerID"] = manifestRow["CustomerID"];
                    existingRow["Customer"] = manifestRow["Customer"];
                    existingRow["ManifestedCarts"] = manifestRow["Carts"];
                    existingRow["ManifestedCartsWeight"] = manifestRow["Weight"];
                }
                else
                {
                    DataRow newRow = mergedDataTable.NewRow();
                    newRow["DriverID"] = manifestRow["DriverID"];
                    newRow["DriverName"] = manifestRow["DriverName"];
                    newRow["ManifestNumber"] = manifestRow["ManifestNumber"];
                    newRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                    newRow["CustomerID"] = manifestRow["CustomerID"];
                    newRow["Customer"] = manifestRow["Customer"];
                    newRow["ManifestedCarts"] = manifestRow["Carts"];
                    newRow["ManifestedCartsWeight"] = manifestRow["Weight"];
                    newRow["IncomingSoilNumber"] = DBNull.Value;
                    newRow["SoilReceivingTime"] = DBNull.Value;

                    mergedDataTable.Rows.Add(newRow);
                    manifestData.Add(key, newRow);
                }
            }

            foreach (DataRow soilReceivingRow in dtSoilReceiving.Rows)
            {
                string key = soilReceivingRow["DriverID"] + "_" + soilReceivingRow["CustomerID"] + "_" + GetDateFromRow(soilReceivingRow, "SoilReceivingTime").ToString("yyyy-MM-dd");

                if (manifestData.ContainsKey(key))
                {
                    DataRow existingRow = manifestData[key];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
                    existingRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
                }
                else
                {
                    DataRow newRow = mergedDataTable.NewRow();
                    newRow["DriverID"] = soilReceivingRow["DriverID"];
                    newRow["DriverName"] = soilReceivingRow["DriverName"];
                    newRow["ManifestNumber"] = DBNull.Value;
                    newRow["AssignmentTime"] = DBNull.Value;
                    newRow["CustomerID"] = DBNull.Value;
                    newRow["Customer"] = DBNull.Value;
                    newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
                    newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    newRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
                    newRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];

                    mergedDataTable.Rows.Add(newRow);
                    manifestData.Add(key, newRow);
                }
            }

            return mergedDataTable;
        }
        private DataTable AddTripIdInSoilReceiving(DataTable dt)
        {
            int trip = 1;
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                DateTime prevManifestTime = DateTime.MinValue;
                DateTime currManifestTime = DateTime.MinValue;

                if (!String.IsNullOrEmpty(dt.Rows[i - 1]["SoilReceivingTime"].ToString()) && !String.IsNullOrEmpty(dt.Rows[i]["SoilReceivingTime"].ToString()))
                {
                    prevManifestTime = Convert.ToDateTime(dt.Rows[i - 1]["SoilReceivingTime"]);
                    currManifestTime = Convert.ToDateTime(dt.Rows[i]["SoilReceivingTime"]);

                    TimeSpan timeDifference = currManifestTime - prevManifestTime;

                    if (timeDifference.Hours > 1)
                    {
                        trip++; // Increment trip for a new trip
                    }
                    dt.Rows[i]["tripId"] = trip;
                }
            }

            dt.Rows[0]["tripId"] = 1;

            return dt;
        }

        private DataTable AddTripIdInTruckingEvent(DataTable dt)
        {
            int trip = 1;
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                DateTime prevManifestTime = DateTime.MinValue;
                DateTime currManifestTime = DateTime.MinValue;

                if (!String.IsNullOrEmpty(dt.Rows[i - 1]["TruckingEventTime"].ToString()) && !String.IsNullOrEmpty(dt.Rows[i]["TruckingEventTime"].ToString()))
                {
                    prevManifestTime = Convert.ToDateTime(dt.Rows[i - 1]["TruckingEventTime"]);
                    currManifestTime = Convert.ToDateTime(dt.Rows[i]["TruckingEventTime"]);

                    TimeSpan timeDifference = currManifestTime - prevManifestTime;

                    if (timeDifference.Hours > 1)
                    {
                        trip++; // Increment trip for a new trip
                    }
                    dt.Rows[i]["tripId"] = trip;
                }
            }

            dt.Rows[0]["tripId"] = 1;

            return dt;

        }
        private DataTable AddTripIdInManifestDetail(DataTable dt)
        {
            int trip = 1;
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                DateTime prevManifestTime = DateTime.MinValue;
                DateTime currManifestTime = DateTime.MinValue;

                if (!String.IsNullOrEmpty(dt.Rows[i - 1]["AssignmentTime"].ToString()) && !String.IsNullOrEmpty(dt.Rows[i]["AssignmentTime"].ToString()))
                {
                    prevManifestTime = Convert.ToDateTime(dt.Rows[i - 1]["AssignmentTime"]);
                    currManifestTime = Convert.ToDateTime(dt.Rows[i]["AssignmentTime"]);

                    TimeSpan timeDifference = currManifestTime - prevManifestTime;

                    if (timeDifference.Hours > 1)
                    {
                        trip++; // Increment trip for a new trip
                    }
                    dt.Rows[i]["tripId"] = trip;
                }
            }

            dt.Rows[0]["tripId"] = 1;

            return dt;
        }

        private DataTable GenerateFinalizeDataWithTotalRow(DataTable dt)
        {
            int prevTripId = -1; // Initialize to a value that doesn't match any actual customer ID
            int totalManifestedCarts = 0; // Initialize total manifested carts
            int totalSoilReceivedCarts = 0; // Initialize total soil received carts
            int totalManifestedCartsWeight = 0; // Initialize total manifested carts
            int totalSoilReceivedCartsWeight = 0; // Initialize total soil received carts

            DateTime prevManifestTime = DateTime.MinValue;

            DateTime currSoilReceivingTime = DateTime.MinValue;


            dt.Columns.Add("TimeDifference");
            // Iterate over the rows in reverse order to avoid issues with indices changing
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dt.Rows[i];

                // Check if the "CustomerID" column value is not DBNull
                if (dr["TripId"] != DBNull.Value)
                {
                    int curTripId = Convert.ToInt32(dr["TripId"]);
                    //currSoilReceivingTime = Convert.ToDateTime(dr["SoilReceivingTime"]);




                    // Check if the current customer ID is different from the previous one
                    if (prevTripId != curTripId)
                    {
                        if (prevTripId != -1)
                        {
                            // Add a new row with the total manifested carts and total soil received carts for the previous group
                            DataRow drNew = dt.NewRow();
                            drNew["Customer"] = "Total";// +totalManifestedCarts;
                            drNew["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";// +totalManifestedCarts;//
                            drNew["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";// +totalManifestedCarts;//


                            //TimeSpan timeDifference = currSoilReceivingTime - prevManifestTime;
                            //drNew["TimeDifference"] = timeDifference;

                            dt.Rows.InsertAt(drNew, i + 1);


                            // Reset total manifested carts and total soil received carts for the new group
                            totalManifestedCarts = 0;
                            totalSoilReceivedCarts = 0;
                            totalManifestedCartsWeight = 0;
                            totalSoilReceivedCartsWeight = 0;
                            // Update the previous customer ID
                            prevTripId = curTripId;

                        }
                        else
                        {
                            // Check if the "ManifestedCarts" column value is not DBNull
                            if (dr["ManifestedCarts"] != DBNull.Value)
                            {
                                int manifestedCarts = Convert.ToInt32(dr["ManifestedCarts"]);
                                int manifestedCartsWeight = Convert.ToInt32(dr["ManifestedCartsWeight"]);
                                totalManifestedCarts += manifestedCarts;
                                totalManifestedCartsWeight += manifestedCartsWeight;
                            }

                            // Check if the "SoilReceivedCarts" column value is not DBNull
                            if (dr["SoilReceivedCarts"] != DBNull.Value)
                            {
                                int soilReceivedCarts = Convert.ToInt32(dr["SoilReceivedCarts"]);
                                int soilReceivedCartsWeight = Convert.ToInt32(dr["SoilReceivedCartsWeight"]);

                                totalSoilReceivedCarts += soilReceivedCarts;
                                totalSoilReceivedCartsWeight += soilReceivedCartsWeight;
                            }

                            prevTripId = curTripId;
                        }


                    }
                    else
                    {
                        // Check if the "ManifestedCarts" column value is not DBNull
                        if (dr["ManifestedCarts"] != DBNull.Value)
                        {
                            int manifestedCarts = Convert.ToInt32(dr["ManifestedCarts"]);
                            int manifestedCartsWeight = Convert.ToInt32(dr["ManifestedCartsWeight"]);
                            totalManifestedCarts += manifestedCarts;
                            totalManifestedCartsWeight += manifestedCartsWeight;
                        }

                        // Check if the "SoilReceivedCarts" column value is not DBNull
                        if (dr["SoilReceivedCarts"] != DBNull.Value)
                        {
                            int soilReceivedCarts = Convert.ToInt32(dr["SoilReceivedCarts"]);
                            int soilReceivedCartsWeight = Convert.ToInt32(dr["SoilReceivedCartsWeight"]);

                            totalSoilReceivedCarts += soilReceivedCarts;
                            totalSoilReceivedCartsWeight += soilReceivedCartsWeight;
                        }

                        prevTripId = curTripId;
                    }
                }
            }

            // Add a new row for the last group of rows
            if (prevTripId != -1)
            {
                DataRow drNew = dt.NewRow();
                drNew["Customer"] = "Total";// +totalManifestedCarts;
                drNew["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";// +totalManifestedCarts;//
                drNew["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";// +totalManifestedCarts;//

                dt.Rows.InsertAt(drNew, 0);
            }


            if (dt.Rows.Count > 0)
            {
                dt.Rows.RemoveAt(0);
            }

            return dt;
        }

        //private DataTable GenerateFinalizeDataWithTotalRow(DataTable dt)
        //{
        //    int prevTripId = -1; // Initialize to a value that doesn't match any actual trip ID
        //    int totalManifestedCarts = 0; // Initialize total manifested carts
        //    int totalSoilReceivedCarts = 0; // Initialize total soil received carts
        //    int totalManifestedCartsWeight = 0; // Initialize total manifested carts weight
        //    int totalSoilReceivedCartsWeight = 0; // Initialize total soil received carts weight

        //    dt.Columns.Add("TimeDifference");

        //    int totalRowIndex = -1; // Initialize the index for the total row

        //    // Iterate over the rows in reverse order to avoid issues with indices changing
        //    for (int i = dt.Rows.Count - 1; i >= 0; i--)
        //    {
        //        DataRow dr = dt.Rows[i];

        //        // Check if the "TripId" column value is not DBNull
        //        if (dr["TripId"] != DBNull.Value)
        //        {
        //            int curTripId = Convert.ToInt32(dr["TripId"]);

        //            // Check if the current trip ID is different from the previous one
        //            if (prevTripId != curTripId)
        //            {
        //                // If this is not the first group and it's not a single row, insert the total row
        //                if (prevTripId != -1 && totalRowIndex != i)
        //                {
        //                    DataRow drTotal = dt.NewRow();
        //                    drTotal["Customer"] = "Total";
        //                    drTotal["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";
        //                    drTotal["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";
        //                    //TimeSpan timeDifference = DateTime.Parse(dr["SoilReceivingTime"].ToString()) - DateTime.Parse(dt.Rows[totalRowIndex]["AssignmentTime"].ToString());
        //                    //drTotal["TimeDifference"] = timeDifference;
        //                    dt.Rows.InsertAt(drTotal, totalRowIndex + 1);
        //                }

        //                // Reset totals for the new group
        //                totalManifestedCarts = 0;
        //                totalSoilReceivedCarts = 0;
        //                totalManifestedCartsWeight = 0;
        //                totalSoilReceivedCartsWeight = 0;

        //                // Update the previous trip ID
        //                prevTripId = curTripId;

        //                // Store the index where the total row should be inserted
        //                totalRowIndex = i;
        //            }

        //            // Update totals for the current group
        //            if (dr["ManifestedCarts"] != DBNull.Value)
        //            {
        //                totalManifestedCarts += Convert.ToInt32(dr["ManifestedCarts"]);
        //                totalManifestedCartsWeight += Convert.ToInt32(dr["ManifestedCartsWeight"]);
        //            }
        //            if (dr["SoilReceivedCarts"] != DBNull.Value)
        //            {
        //                totalSoilReceivedCarts += Convert.ToInt32(dr["SoilReceivedCarts"]);
        //                totalSoilReceivedCartsWeight += Convert.ToInt32(dr["SoilReceivedCartsWeight"]);
        //            }
        //        }
        //    }

        //    // Insert the total row for the last group
        //    if (prevTripId != -1 && totalRowIndex != dt.Rows.Count - 1)
        //    {
        //        DataRow drTotal = dt.NewRow();
        //        drTotal["Customer"] = "Total";
        //        drTotal["ManifestNumber"] = "C-" + totalManifestedCarts + ", W-" + totalManifestedCartsWeight + " Lbs.";
        //        drTotal["IncomingSoilNumber"] = "C-" + totalSoilReceivedCarts + ", W-" + totalSoilReceivedCartsWeight + " Lbs.";
        //        //TimeSpan timeDifference = DateTime.Parse(dt.Rows[totalRowIndex]["SoilReceivingTime"].ToString()) - DateTime.Parse(dt.Rows[totalRowIndex]["AssignmentTime"].ToString());
        //        //drTotal["TimeDifference"] = timeDifference;
        //        dt.Rows.InsertAt(drTotal, totalRowIndex + 1);
        //    }

        //    // Remove the original total rows
        //    for (int i = dt.Rows.Count - 1; i >= 0; i--)
        //    {
        //        DataRow dr = dt.Rows[i];
        //        if (dr["Customer"].ToString() == "Total")
        //        {
        //            dt.Rows.RemoveAt(i);
        //        }
        //    }

        //    return dt;
        //}

        //private DataTable GenerateFinalizeDataWithTotalRow(DataTable dt)
        //{
        //    Dictionary<int, Tuple<int, int, int, int>> tripTotals = new Dictionary<int, Tuple<int, int, int, int>>();
        //    int lastTripId = -1;

        //    // Iterate over the rows to calculate totals for each trip ID
        //    for (int i = dt.Rows.Count - 1; i >= 0; i--)
        //    {
        //        DataRow dr = dt.Rows[i];
        //        int tripId = Convert.ToInt32(dr["TripId"]);
        //        int manifestedCarts = (dr["ManifestedCarts"] != DBNull.Value) ? Convert.ToInt32(dr["ManifestedCarts"]) : 0;
        //        int manifestedCartsWeight = (dr["ManifestedCartsWeight"] != DBNull.Value) ? Convert.ToInt32(dr["ManifestedCartsWeight"]) : 0;
        //        int soilReceivedCarts = (dr["SoilReceivedCarts"] != DBNull.Value) ? Convert.ToInt32(dr["SoilReceivedCarts"]) : 0;
        //        int soilReceivedCartsWeight = (dr["SoilReceivedCartsWeight"] != DBNull.Value) ? Convert.ToInt32(dr["SoilReceivedCartsWeight"]) : 0;

        //        // Check if the TripId has changed or if it's the last row
        //        if (lastTripId != tripId || i == 0)
        //        {
        //            if (lastTripId != -1)
        //            {
        //                if (i != 0) // If it's not the last row
        //                {
        //                    // Move to the next row if it's not the first row
        //                    DataRow nextRow = dt.Rows[i + 1];
        //                    int nextTripId = Convert.ToInt32(nextRow["TripId"]);
        //                    if (nextTripId == lastTripId)
        //                    {
        //                        i++;
        //                    }
        //                }

        //                // Add the total row for the previous TripId
        //                DataRow totalRow = dt.NewRow();
        //                totalRow["TripId"] = lastTripId;
        //                totalRow["Customer"] = "Total";
        //                totalRow["ManifestNumber"] = "C-" + tripTotals[lastTripId].Item1 + ", W-" + tripTotals[lastTripId].Item2 + " Lbs.";
        //                totalRow["IncomingSoilNumber"] = "C-" + tripTotals[lastTripId].Item3 + ", W-" + tripTotals[lastTripId].Item4 + " Lbs.";
        //                dt.Rows.InsertAt(totalRow, i + 1);
        //            }

        //            // Reset totals for the new TripId
        //            tripTotals[tripId] = Tuple.Create(0, 0, 0, 0);
        //            lastTripId = tripId;
        //        }

        //        // Update totals for the current TripId
        //        Tuple<int, int, int, int> total = tripTotals[tripId];
        //        tripTotals[tripId] = Tuple.Create(total.Item1 + manifestedCarts, total.Item2 + manifestedCartsWeight, total.Item3 + soilReceivedCarts, total.Item4 + soilReceivedCartsWeight);
        //    }

        //    return dt;
        //}


        //public static DataTable MergeDataTables(DataTable dt1, DataTable dt2, string commonColumnName)
        //{

        //    DataTable finalMerged = new DataTable();
        //    for (int i = 0; i < 100; i++)
        //    {




        //    }

        //        //var mergedData =
        //        //    from row1 in dt1.AsEnumerable()
        //        //    join row2 in dt2.AsEnumerable()
        //        //    on row1.Field<int>(commonColumnName) equals row2.Field<int>(commonColumnName)
        //        //    select row1.ItemArray.Concat(row2.ItemArray.Skip(1));

        //        //DataTable mergedDataTable = new DataTable();

        //        //// Add columns from dt1
        //        //foreach (DataColumn col in dt1.Columns)
        //        //{
        //        //    mergedDataTable.Columns.Add(col.ColumnName, col.DataType);
        //        //}

        //        //// Add columns from dt2 (except the common column)
        //        //foreach (DataColumn col in dt2.Columns)
        //        //{
        //        //    if (col.ColumnName != commonColumnName)
        //        //    {
        //        //        mergedDataTable.Columns.Add(col.ColumnName, col.DataType);
        //        //    }
        //        //}

        //        //foreach (var mergedRow in mergedData)
        //        //{
        //        //    object[] newRowArray = mergedRow.ToArray();jy
        //        //    DataRow newRow = mergedDataTable.NewRow();

        //        //    for (int i = 0; i < newRowArray.Length; i++)
        //        //    {
        //        //        // Convert the value to the appropriate data type before adding to the DataRow
        //        //        newRow[i] = newRowArray[i] != null ? Convert.ChangeType(newRowArray[i], mergedDataTable.Columns[i].DataType) : DBNull.Value;
        //        //    }

        //        //    mergedDataTable.Rows.Add(newRow);
        //        //}

        //        //// Add data to the merged DataTable
        //        //foreach (var mergedRow in mergedData)
        //        //{
        //        //    mergedDataTable.Rows.Add(mergedRow.ToArray());
        //        //}

        //        return mergedDataTable;
        //}

        private DataTable AddTimeDifferenceColumn(DataTable dt)
        {
            try
            {
                dt.Columns.Add("TripTime",typeof(TimeSpan));
                //Dictionary<int, DateTime> firstDateTime1Dict = new Dictionary<int, DateTime>();
                int count = dt.AsEnumerable().GroupBy(row => row.Field<int>("tripId")).Count();
                //int tripId = 10;

                for (int i = 0; i < this.tripCount; i++)
                {
                    var filteredRows = dt.AsEnumerable()
                                       .Where(row => row.Field<int>("tripId") == i)
                                       .ToList();

                    if (filteredRows.Any())
                    {
                        DateTime? dateTime1Nullable = filteredRows.First().Field<DateTime?>("AssignmentTime");
                        DateTime? dateTime2Nullable = null;
                        for (int j = 0; j < filteredRows.Count; j++)
                        {
                            DateTime? currentDateTimeNullable = filteredRows[j].Field<DateTime?>("SoilReceivingTime");

                            // Check if the currentDateTimeNullable is not null
                            if (currentDateTimeNullable.HasValue)
                            {
                                // Update dateTime2Nullable with the current non-null value
                                dateTime2Nullable = currentDateTimeNullable;
                            }
                             //dateTime2Nullable = filteredRows[j].Field<DateTime?>("SoilReceivingTime");

                        }

                        //DateTime? dateTime2Nullable = filteredRows.Last().Field<DateTime?>("SoilReceivingTime");

                        if (dateTime1Nullable.HasValue && dateTime2Nullable.HasValue)
                        {
                            DateTime dateTime1 = dateTime1Nullable.Value;
                            DateTime dateTime2 = dateTime2Nullable.Value;
                            TimeSpan timeDifference = dateTime2 - dateTime1;

                            foreach (DataRow row in dt.Rows)
                            {
                                if (Convert.ToInt32(row["tripId"]) == i)
                                {
                                    row["TripTime"] = timeDifference;
                                }
                            }
                        }
                        else
                        {
                            // Handle DBNull values, e.g., set default value for "TripTime"
                        }
                    }
                }


                    //for (int i = 0; i < dt.Rows.Count; i++)
                    //{
                    //    DateTime tripStartTime = Convert.ToDateTime(dt.Rows[i]["AssignmentTime"]);
                    //    DateTime tripEndTime = Convert.ToDateTime(dt.Rows[i]["SoilReceivingTime"]);
                    //    if (Convert.ToInt32(dt.Rows[i]["tripId"]) == tripId)
                    //    {



                    //    }

                    //}

                    //foreach (DataRow row in dt.Rows)
                    //{
                    //    int tripId = Convert.ToInt32(row["tripId"]);

                    //    DateTime dateTime1 = Convert.ToDateTime(row["AssignmentTime"]);
                    //    DateTime dateTime2 = Convert.ToDateTime(row["SoilReceivingTime"]);

                    //    // Update firstDateTime1Dict with the first DateTime1 value for each TripId
                    //    if (!firstDateTime1Dict.ContainsKey(tripId))
                    //    {
                    //        firstDateTime1Dict[tripId] = dateTime1;
                    //    }

                    //    // If this is the last row for the TripId, calculate the time difference
                    //    if (dateTime1 == firstDateTime1Dict[tripId])
                    //    {
                    //        TimeSpan timeDifference = dateTime2 - firstDateTime1Dict[tripId];
                    //        row["TimeDifference"] = timeDifference;
                    //    }
                    //}

                    //for (int i = 1; i < dt.Rows.Count; i++)
                    //{
                    //    DateTime prevManifestTime = DateTime.MinValue;
                    //    DateTime currManifestTime = DateTime.MinValue;

                    //    if (!String.IsNullOrEmpty(dt.Rows[i - 1]["SoilReceivingTime"].ToString()) && !String.IsNullOrEmpty(dt.Rows[i]["SoilReceivingTime"].ToString()))
                    //    {
                    //        prevManifestTime = Convert.ToDateTime(dt.Rows[i - 1]["SoilReceivingTime"]);
                    //        currManifestTime = Convert.ToDateTime(dt.Rows[i]["SoilReceivingTime"]);

                    //        TimeSpan timeDifference = currManifestTime - prevManifestTime;

                    //        if (timeDifference.Hours > 1)
                    //        {
                    //            trip++; // Increment trip for a new trip
                    //        }
                    //        dt.Rows[i]["tripId"] = trip;
                    //    }
                    //}


                    //var groups = dt.AsEnumerable().GroupBy(row => row.Field<int>("tripId"));

                    //foreach (var group in groups)
                    //{
                    //    DateTime firstDateTime1 = Convert.ToDateTime(group.First().Field<String>("AssignmentTime"));
                    //    DateTime lastDateTime2 = Convert.ToDateTime(group.Last().Field<String>("SoilReceivingTime"));
                    //    TimeSpan timeDifference = lastDateTime2 - firstDateTime1;

                    //    // Update TimeDifference column for each row in the group
                    //    foreach (DataRow row in group)
                    //    {
                    //        row.SetField("TimeDifference", timeDifference);
                    //    }
                    //}

                    return dt;
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private DataTable MergeCheckOutIntoSoilReceiving(DataTable dtSoilReceiving, DataTable dtTruckCheckOutEvent)
        {
            // Ensure both tables have the same structure
            foreach (DataColumn col in dtTruckCheckOutEvent.Columns)
            {
                if (!dtSoilReceiving.Columns.Contains(col.ColumnName))
                {
                    dtSoilReceiving.Columns.Add(col.ColumnName, col.DataType);
                }
            }

            // Append rows from dtTruckCheckOutEvent to dtSoilReceiving
            foreach (DataRow row in dtTruckCheckOutEvent.Rows)
            {
                dtSoilReceiving.ImportRow(row);
            }

            return dtSoilReceiving;
        }


        private DataTable MergeCheckInIntoManifest(DataTable dtManifest, DataTable dtTruckCheckInEvent)
        {
            // Ensure both tables have the same structure
            foreach (DataColumn col in dtTruckCheckInEvent.Columns)
            {
                if (!dtManifest.Columns.Contains(col.ColumnName))
                {
                    dtManifest.Columns.Add(col.ColumnName, col.DataType);
                }
            }

            // Append rows from dtTruckCheckOutEvent to dtSoilReceiving
            foreach (DataRow row in dtTruckCheckInEvent.Rows)
            {
                dtManifest.ImportRow(row);
            }

            return dtManifest;
        }

        private void ProcessReportRef()
        {
            try
            {
                this.driverId = VC.ToInt32(this.cboDriver.SelectedValue);
                this.driverName = this.cboDriver.Text.Trim();
                string[] StrParam={"@driverID","@fromdate","@toDate"};
                object[] ObjParam={driverId,this.FromDate,this.ToDate};
                DataSet DriverActivityReport = Common.Executeproc("GetFullDriverRouteActivityReportModified", StrParam, ObjParam);
                if(DriverActivityReport!=null)
                {
                    DataTable mergedDataTable = DriverActivityReport.Tables[0];
                    if(mergedDataTable.Rows.Count>0)
                    {
                        DataTable dtReportData = GenerateReportData(mergedDataTable);

                        DataSet dsSoilReceivingOthersReport = new DataSet();
                        dsSoilReceivingOthersReport.Tables.Add(dtReportData);
                        this.OpenReportViewer(Enums.ReportNameEnum.DriverRouteActivityReport, dsSoilReceivingOthersReport, 0, 0, 0);
                    }
                    else
                    {
                        MessageBox.Show("No data available for this dates!");
                    }
                } 
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private DataTable AddTripIdInCheckInEvent(DataTable dt)
        {
            int trip = 1;
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                DateTime prevCheckInTime = DateTime.MinValue;
                DateTime currCheckInTime = DateTime.MinValue;

                if (!string.IsNullOrEmpty(dt.Rows[i - 1]["CheckInTime"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["CheckInTime"].ToString()))
                {
                    prevCheckInTime = Convert.ToDateTime(dt.Rows[i - 1]["CheckInTime"]);
                    currCheckInTime = Convert.ToDateTime(dt.Rows[i]["CheckInTime"]);

                    TimeSpan timeDifference = currCheckInTime - prevCheckInTime;

                    if (timeDifference.TotalHours > 1)
                    {
                        trip++; // Increment trip for a new trip
                    }
                    dt.Rows[i]["TripId"] = trip;
                }
            }
            dt.Rows[0]["TripId"] = 1;
            return dt;
        }

        private DataTable AddTripIdInCheckOutEvent(DataTable dt)
        {
            int trip = 1;
            for (int i = 1; i < dt.Rows.Count; i++)
            {
                DateTime prevCheckOutTime = DateTime.MinValue;
                DateTime currCheckOutTime = DateTime.MinValue;

                if (!string.IsNullOrEmpty(dt.Rows[i - 1]["CheckOutTime"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["CheckOutTime"].ToString()))
                {
                    prevCheckOutTime = Convert.ToDateTime(dt.Rows[i - 1]["CheckOutTime"]);
                    currCheckOutTime = Convert.ToDateTime(dt.Rows[i]["CheckOutTime"]);

                    TimeSpan timeDifference = currCheckOutTime - prevCheckOutTime;

                    if (timeDifference.TotalHours > 1)
                    {
                        trip++; // Increment trip for a new trip
                    }
                    dt.Rows[i]["TripId"] = trip;
                }
            }
            dt.Rows[0]["TripId"] = 1;
            return dt;
        }

        private DataTable MergeDataNew(DataTable dtManifest, DataTable dtSoilReceiving)
        {
            DataTable mergedDataTable = new DataTable();
            mergedDataTable.Columns.Add("DriverID", typeof(int));
            mergedDataTable.Columns.Add("DriverName", typeof(string));
            mergedDataTable.Columns.Add("ManifestNumber", typeof(string));
            mergedDataTable.Columns.Add("AssignmentTime", typeof(DateTime));
            mergedDataTable.Columns.Add("ManifestedCarts", typeof(int));
            mergedDataTable.Columns.Add("ManifestedCartsWeight", typeof(decimal));
            mergedDataTable.Columns.Add("CustomerID", typeof(int));
            mergedDataTable.Columns.Add("Customer", typeof(string));
            mergedDataTable.Columns.Add("IncomingSoilNumber", typeof(string));
            mergedDataTable.Columns.Add("SoilReceivingTime", typeof(DateTime));
            mergedDataTable.Columns.Add("SoilReceivedCarts", typeof(int));
            mergedDataTable.Columns.Add("SoilReceivedCartsWeight", typeof(decimal));
            //mergedDataTable.Columns.Add("AdditionalColumn1", typeof(string)); // Example for new data
            //mergedDataTable.Columns.Add("AdditionalColumn2", typeof(int)); // Example for new data
            mergedDataTable.Columns.Add("TripId", typeof(int));

            Dictionary<string, DataRow> manifestData = new Dictionary<string, DataRow>();
            Dictionary<string, int> rowIndexByTripId = new Dictionary<string, int>();

            // Process Manifest Data
            foreach (DataRow manifestRow in dtManifest.Rows)
            {
                string key = string.Concat(manifestRow["DriverID"], "_", manifestRow["TripId"], "_", manifestRow["CustomerID"]);

                DataRow existingRow;
                if (manifestData.ContainsKey(key))
                {
                    existingRow = manifestData[key];
                    existingRow["ManifestNumber"] = manifestRow["ManifestNumber"];
                    existingRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                    existingRow["CustomerID"] = manifestRow["CustomerID"];
                    existingRow["Customer"] = manifestRow["Customer"];
                    existingRow["ManifestedCarts"] = Convert.ToInt32(manifestRow["Carts"]);
                    existingRow["ManifestedCartsWeight"] = Convert.ToDecimal(manifestRow["Weight"]);
                }
                else
                {
                    DataRow newRow = mergedDataTable.NewRow();
                    newRow["DriverID"] = Convert.ToInt32(manifestRow["DriverID"]);
                    newRow["DriverName"] = manifestRow["DriverName"].ToString();
                    newRow["ManifestNumber"] = manifestRow["ManifestNumber"].ToString();
                    newRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
                    newRow["CustomerID"] = Convert.ToInt32(manifestRow["CustomerID"]);
                    newRow["Customer"] = manifestRow["Customer"].ToString();
                    newRow["ManifestedCarts"] = Convert.ToInt32(manifestRow["Carts"]);
                    newRow["ManifestedCartsWeight"] = Convert.ToDecimal(manifestRow["Weight"]);
                    newRow["IncomingSoilNumber"] = DBNull.Value;
                    newRow["SoilReceivingTime"] = DBNull.Value;
                    newRow["SoilReceivedCarts"] = 0;
                    newRow["SoilReceivedCartsWeight"] = 0;
                    //newRow["AdditionalColumn1"] = DBNull.Value;
                    //newRow["AdditionalColumn2"] = DBNull.Value;
                    newRow["TripId"] = Convert.ToInt32(manifestRow["TripId"]);

                    int rowIndex = mergedDataTable.Rows.Count;
                    mergedDataTable.Rows.Add(newRow);
                    manifestData[key] = newRow;
                    rowIndexByTripId[newRow["TripId"].ToString()] = rowIndex;
                }
            }

            // Process Soil Receiving Data
            foreach (DataRow soilReceivingRow in dtSoilReceiving.Rows)
            {
                int TripId=Convert.ToInt32(soilReceivingRow["TripId"]);
                string key = string.Concat(soilReceivingRow["DriverID"], "_",TripId , "_", soilReceivingRow["CustomerID"]);
                string OneTripIdDecrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId - 1), "_", soilReceivingRow["CustomerID"]);
                string TwoTripIdDecrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId - 2), "_", soilReceivingRow["CustomerID"]);
                string ThreeTripIdDecrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId - 3), "_", soilReceivingRow["CustomerID"]);
                string FourTripIdDecrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId - 4), "_", soilReceivingRow["CustomerID"]);
                string FiveTripIdDecrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId - 5), "_", soilReceivingRow["CustomerID"]);
                string OneTripIdIncrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId + 1), "_", soilReceivingRow["CustomerID"]);
                string TwoTripIdIncrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId + 2), "_", soilReceivingRow["CustomerID"]);
                string ThreeTripIdIncrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId + 3), "_", soilReceivingRow["CustomerID"]);
                string FourTripIdIncrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId + 4), "_", soilReceivingRow["CustomerID"]);
                string FiveTripIdIncrementKey = string.Concat(soilReceivingRow["DriverID"], "_", (TripId + 5), "_", soilReceivingRow["CustomerID"]);
                DataRow existingRow;
                if (manifestData.ContainsKey(key))
                {

                    existingRow = manifestData[key];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(key);
                }
                else if (manifestData.ContainsKey(OneTripIdDecrementKey))
                {
                    existingRow = manifestData[OneTripIdDecrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(OneTripIdDecrementKey);
                }
                else if (manifestData.ContainsKey(TwoTripIdDecrementKey))
                {
                    existingRow = manifestData[TwoTripIdDecrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(TwoTripIdDecrementKey);
                }
                else if (manifestData.ContainsKey(ThreeTripIdDecrementKey))
                {
                    existingRow = manifestData[ThreeTripIdDecrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(ThreeTripIdDecrementKey);
                }
                else if (manifestData.ContainsKey(FourTripIdDecrementKey))
                {
                    existingRow = manifestData[FourTripIdDecrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(FourTripIdDecrementKey);
                }
                else if (manifestData.ContainsKey(FiveTripIdDecrementKey))
                {
                    existingRow = manifestData[FiveTripIdDecrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(FiveTripIdDecrementKey);
                }
                else if(manifestData.ContainsKey(OneTripIdIncrementKey))
                {
                    existingRow = manifestData[OneTripIdIncrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(OneTripIdIncrementKey);
                }
                else if (manifestData.ContainsKey(TwoTripIdIncrementKey))
                {
                    existingRow = manifestData[TwoTripIdIncrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(TwoTripIdIncrementKey);
                }
                else if (manifestData.ContainsKey(ThreeTripIdIncrementKey))
                {
                    existingRow = manifestData[ThreeTripIdIncrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(ThreeTripIdIncrementKey);
                }
                else if (manifestData.ContainsKey(FourTripIdIncrementKey))
                {
                    existingRow = manifestData[FourTripIdIncrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    manifestData.Remove(FourTripIdIncrementKey);
                }
                else if (manifestData.ContainsKey(FiveTripIdIncrementKey))
                {
                    existingRow = manifestData[FiveTripIdIncrementKey];
                    existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    existingRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    existingRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                }
                else
                {
                    DataRow newRow = mergedDataTable.NewRow();
                    newRow["DriverID"] = Convert.ToInt32(soilReceivingRow["DriverID"]);
                    newRow["DriverName"] = soilReceivingRow["DriverName"].ToString();
                    newRow["ManifestNumber"] = DBNull.Value;
                    newRow["AssignmentTime"] = DBNull.Value;
                    newRow["ManifestedCarts"] = 0;
                    newRow["ManifestedCartsWeight"] = 0;
                    newRow["CustomerID"] = Convert.ToInt32(soilReceivingRow["CustomerID"]);
                    newRow["Customer"] = soilReceivingRow["Customer"].ToString();
                    newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"].ToString();
                    newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
                    newRow["SoilReceivedCarts"] = Convert.ToInt32(soilReceivingRow["carts"]);
                    newRow["SoilReceivedCartsWeight"] = Convert.ToDecimal(soilReceivingRow["Weight"]);
                    //newRow["AdditionalColumn1"] = DBNull.Value;
                    //newRow["AdditionalColumn2"] = DBNull.Value;
                    newRow["TripId"] = Convert.ToInt32(soilReceivingRow["TripId"]);

                    int insertIndex = mergedDataTable.Rows.Count;
                    mergedDataTable.Rows.InsertAt(newRow, insertIndex);
                    manifestData[key] = newRow;
                }
            }

            

            return mergedDataTable;
        }


        //private DataTable MergeDataNew(DataTable dtManifest, DataTable dtSoilReceiving)
        //{
        //    DataTable mergedDataTable = new DataTable();
        //    mergedDataTable.Columns.Add("DriverID", typeof(int));
        //    mergedDataTable.Columns.Add("DriverName", typeof(string));
        //    mergedDataTable.Columns.Add("ManifestNumber", typeof(string));
        //    mergedDataTable.Columns.Add("AssignmentTime", typeof(DateTime));
        //    mergedDataTable.Columns.Add("ManifestedCarts", typeof(int));
        //    mergedDataTable.Columns.Add("ManifestedCartsWeight", typeof(decimal));
        //    mergedDataTable.Columns.Add("CustomerID", typeof(int));
        //    mergedDataTable.Columns.Add("Customer", typeof(string));
        //    mergedDataTable.Columns.Add("IncomingSoilNumber", typeof(string));
        //    mergedDataTable.Columns.Add("SoilReceivingTime", typeof(DateTime));
        //    mergedDataTable.Columns.Add("SoilReceivedCarts", typeof(int));
        //    mergedDataTable.Columns.Add("SoilReceivedCartsWeight", typeof(decimal));
        //    mergedDataTable.Columns.Add("tripId");

        //    Dictionary<string, DataRow> manifestData = new Dictionary<string, DataRow>();

        //    foreach (DataRow manifestRow in dtManifest.Rows)
        //    {
        //        string key = manifestRow["DriverID"] + "_" + manifestRow["TripId"] + "_" + manifestRow["CustomerID"];// +"_" + manifestRow["ManifestNumber"];

               
        //        DataRow existingRow = manifestData.ContainsKey(key) ? manifestData[key] : null;

        //        if (existingRow != null)
        //        {
        //            existingRow["ManifestNumber"] = manifestRow["ManifestNumber"];
        //            existingRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
        //            existingRow["CustomerID"] = manifestRow["CustomerID"];
        //            existingRow["Customer"] = manifestRow["Customer"];
        //            existingRow["ManifestedCarts"] = manifestRow["Carts"];
        //            existingRow["ManifestedCartsWeight"] = manifestRow["Weight"];

        //        }
        //        else
        //        {
        //            DataRow newRow = mergedDataTable.NewRow();
        //            newRow["DriverID"] = manifestRow["DriverID"];
        //            newRow["DriverName"] = manifestRow["DriverName"];
        //            newRow["ManifestNumber"] = manifestRow["ManifestNumber"];
        //            newRow["AssignmentTime"] = GetDateFromRow(manifestRow, "AssignmentTime");
        //            newRow["CustomerID"] = manifestRow["CustomerID"];
        //            newRow["Customer"] = manifestRow["Customer"];
        //            newRow["ManifestedCarts"] = manifestRow["Carts"];
        //            newRow["ManifestedCartsWeight"] = manifestRow["Weight"];
        //            newRow["IncomingSoilNumber"] = DBNull.Value;
        //            newRow["SoilReceivingTime"] = DBNull.Value;
        //            newRow["SoilReceivedCarts"] = 0;
        //            newRow["SoilReceivedCartsWeight"] = 0;
        //            newRow["TripId"] = manifestRow["TripId"];
        //            mergedDataTable.Rows.Add(newRow);
        //            manifestData.Add(key, newRow);
        //        }
               
        //        //}
        //    }
        //    foreach (DataRow soilReceivingRow in dtSoilReceiving.Rows)
        //    {
        //        string key = soilReceivingRow["DriverID"] + "_" + soilReceivingRow["TripID"] + "_" + soilReceivingRow["CustomerID"];

        //        DataRow existingRow = manifestData.ContainsKey(key) ? manifestData[key] : null;

        //        if (existingRow != null)
        //        {
        //            existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
        //            existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
        //            existingRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
        //            existingRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
        //        }
        //        else
        //        {
        //            // Find the index of the row with the same tripId as the current soilReceivingRow
        //            int index = -1;
        //            for (int i = 0; i < mergedDataTable.Rows.Count; i++)
        //            {
        //                if (mergedDataTable.Rows[i]["TripId"].ToString() == soilReceivingRow["TripId"].ToString())
        //                {
        //                    index = i;
        //                    break;
        //                }
        //            }

        //            // Insert the new row below the row with the same tripId, if found
        //            if (index != -1)
        //            {
        //                DataRow newRow = mergedDataTable.NewRow();
        //                newRow["DriverID"] = soilReceivingRow["DriverID"];
        //                newRow["DriverName"] = soilReceivingRow["DriverName"];
        //                newRow["ManifestNumber"] = DBNull.Value;
        //                newRow["AssignmentTime"] = DBNull.Value;
        //                newRow["ManifestedCarts"] = 0;
        //                newRow["ManifestedCartsWeight"] = 0;
        //                newRow["CustomerID"] = soilReceivingRow["CustomerID"];
        //                newRow["Customer"] = soilReceivingRow["Customer"];
        //                newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
        //                newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
        //                newRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
        //                newRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
        //                newRow["TripId"] = soilReceivingRow["TripId"];

        //                // Insert the new row at the appropriate position
        //                mergedDataTable.Rows.InsertAt(newRow, index + 1);
        //                manifestData.Add(key, newRow);
        //            }
        //            else
        //            {
        //                // If no row with the same tripId is found, add the new row at the bottom
        //                DataRow newRow = mergedDataTable.NewRow();
        //                newRow["DriverID"] = soilReceivingRow["DriverID"];
        //                newRow["DriverName"] = soilReceivingRow["DriverName"];
        //                newRow["ManifestNumber"] = DBNull.Value;
        //                newRow["AssignmentTime"] = DBNull.Value;
        //                newRow["ManifestedCarts"] = 0;
        //                newRow["ManifestedCartsWeight"] = 0;
        //                newRow["CustomerID"] = soilReceivingRow["CustomerID"];
        //                newRow["Customer"] = soilReceivingRow["Customer"];
        //                newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
        //                newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
        //                newRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
        //                newRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
        //                newRow["TripId"] = soilReceivingRow["TripId"];

        //                // Add the new row at the bottom
        //                mergedDataTable.Rows.Add(newRow);
        //                manifestData.Add(key, newRow);
        //            }
        //        }
        //    }

        //    this.tripCount = Convert.ToInt32(mergedDataTable.Rows[mergedDataTable.Rows.Count-1]["TripId"].ToString());

        //    return mergedDataTable;

        //    //foreach (DataRow soilReceivingRow in dtSoilReceiving.Rows)
        //    //{
        //    //    string key = soilReceivingRow["DriverID"] + "_" + soilReceivingRow["TripID"] + "_" + soilReceivingRow["CustomerID"];

        //    //    if (soilReceivingRow["TripID"].ToString() == "6")
        //    //    {

        //    //    }
        //    //    DataRow existingRow = manifestData.ContainsKey(key) ? manifestData[key] : null;

        //    //    if (existingRow != null)
        //    //    {                    
        //    //        existingRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
        //    //        existingRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
        //    //        existingRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
        //    //        existingRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
        //    //    }

               
        //    //    else
        //    //    {
        //    //        DataRow newRow = mergedDataTable.NewRow();
        //    //        newRow["DriverID"] = soilReceivingRow["DriverID"];
        //    //        newRow["DriverName"] = soilReceivingRow["DriverName"];
        //    //        newRow["ManifestNumber"] = DBNull.Value;
        //    //        newRow["AssignmentTime"] = DBNull.Value;
        //    //        newRow["ManifestedCarts"] = 0;
        //    //        newRow["ManifestedCartsWeight"] = 0;
        //    //        newRow["CustomerID"] = soilReceivingRow["CustomerID"];
        //    //        newRow["Customer"] = soilReceivingRow["Customer"];
        //    //        newRow["IncomingSoilNumber"] = soilReceivingRow["IncomingSoilNumber"];
        //    //        newRow["SoilReceivingTime"] = GetDateFromRow(soilReceivingRow, "SoilReceivingTime");
        //    //        newRow["SoilReceivedCarts"] = soilReceivingRow["carts"];
        //    //        newRow["SoilReceivedCartsWeight"] = soilReceivingRow["Weight"];
        //    //        newRow["TripId"] = soilReceivingRow["TripId"];
        //    //        mergedDataTable.Rows.Add(newRow);
        //    //        manifestData.Add(key, newRow);
        //    //    }
        //    //}

        //    //return mergedDataTable;
        //}
        
    }
}
