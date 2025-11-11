using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{    
    public static class Common
    {
        /// <summary>
        /// Funcation fills user type drop down box   
        /// Created By  : Suvarna S.    Date : 26-Feb-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>
        /// <param name="selectedIndex">It is used to set the selected index of combobox after the datasource is provided</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillStatusComobBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val, int selectedIndex)
        {
            Array strEnumValues = Enum.GetValues(typeof(StatusEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtStatus = new DataTable();
            dtStatus.Columns.Add("ID");
            dtStatus.Columns.Add("Status");

            int i = 1;
            foreach (StatusEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString!= null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtStatus.NewRow();

                    dtRow["ID"] = i;
                    dtRow["Status"] = strSplitString;
                    dtStatus.Rows.Add(dtRow);

                    i++;
                }
            }

            DataView dtView = dtStatus.DefaultView;
            dtView.Sort = "Status";
            dtStatus = dtView.ToTable();

            if (needFirstRecord)
            {
                DataRow row = dtStatus.NewRow();

                row["ID"] = 0;
                row["Status"] = "<" + VC.ToString(val) + ">";

                dtStatus.Rows.InsertAt(row, 0);
            }

            if ((dtStatus != null) && (dtStatus.Rows.Count > 0))
            {
                cbox.DataSource = dtStatus;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "Status";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = selectedIndex;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation fills user type drop down box  
        /// Created By  : Suvarna S.    Date : 26-Feb-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>        
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDesignationComobBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            Array strEnumValues = Enum.GetValues(typeof(DesignationEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtDesignation = new DataTable();
            dtDesignation.Columns.Add("ID");
            dtDesignation.Columns.Add("Designation");

            int i = 1;
            foreach (DesignationEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtDesignation.NewRow();

                    dtRow["ID"] = i;
                    dtRow["Designation"] = strSplitString;
                    dtDesignation.Rows.Add(dtRow);

                    i++;
                }
            }

            DataView dtView = dtDesignation.DefaultView;
            dtView.Sort = "Designation";
            dtDesignation = dtView.ToTable();

            if (needFirstRecord)
            {
                DataRow row = dtDesignation.NewRow();

                row["ID"] = 0;
                row["Designation"] = "<" + VC.ToString(val) + ">";

                dtDesignation.Rows.InsertAt(row, 0);
            }

            if ((dtDesignation != null) && (dtDesignation.Rows.Count > 0))
            {
                cbox.DataSource = dtDesignation;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "Designation";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation fills yes no type drop down boxes     
        /// Created By  : Suvarna S.    Date : 27-Feb-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>        
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillYesNoComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            Array strEnumValues = Enum.GetValues(typeof(YesNoEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtYesNo = new DataTable();
            dtYesNo.Columns.Add("ID");
            dtYesNo.Columns.Add("Value");

            int i = 1;
            foreach (YesNoEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtYesNo.NewRow();

                    dtRow["ID"] = i;
                    dtRow["Value"] = strSplitString;
                    dtYesNo.Rows.Add(dtRow);

                    i++;
                }
            }

            DataView dtView = dtYesNo.DefaultView;
            dtView.Sort = "Value";
            dtYesNo = dtView.ToTable();

            if (needFirstRecord)
            {
                DataRow row = dtYesNo.NewRow();

                row["ID"] = 0;
                row["Value"] = "<" + VC.ToString(val) + ">";

                dtYesNo.Rows.InsertAt(row, 0);
            }

            if ((dtYesNo != null) && (dtYesNo.Rows.Count > 0))
            {
                cbox.DataSource = dtYesNo;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "Value";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation fills yes no type drop down boxes     
        /// Created By  : Suvarna S.    Date : 19-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>        
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillBillingMethodComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            Array strEnumValues = Enum.GetValues(typeof(BillingMethodEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtBillingMethod = new DataTable();
            dtBillingMethod.Columns.Add("ID");
            dtBillingMethod.Columns.Add("Value");

            int i = 1;
            foreach (BillingMethodEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtBillingMethod.NewRow();

                    dtRow["ID"] = i;
                    dtRow["Value"] = strSplitString;
                    dtBillingMethod.Rows.Add(dtRow);

                    i++;
                }
            }

            DataView dtView = dtBillingMethod.DefaultView;
            dtView.Sort = "Value";
            dtBillingMethod = dtView.ToTable();

            if (needFirstRecord)
            {
                DataRow row = dtBillingMethod.NewRow();

                row["ID"] = 0;
                row["Value"] = "<" + VC.ToString(val) + ">";

                dtBillingMethod.Rows.InsertAt(row, 0);
            }

            if ((dtBillingMethod != null) && (dtBillingMethod.Rows.Count > 0))
            {
                cbox.DataSource = dtBillingMethod;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "Value";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        public static void UpdateUserSessionLoggedInsert(string systemName,string ipAddress)
        {
            try
            {
                 ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateUserACtivitySessionLogInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@systemName", SqlDbType.VarChar).Value = systemName;
                    cmd.Parameters.Add("@ipAddress", SqlDbType.VarChar).Value = ipAddress;
                    //cmd.Parameters.Add("@loginName", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;
                    //cmd.Parameters.Add("@loginId", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }

            UpdateLoggedOutActivityAfterInactivity();

        }

        public static void UpdateLoggedOutActivityAfterInactivity()
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateLoggedOutActivityAfterInactivity", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }

        public static string GetLastUsedDateTimeInUserActivity(string systemName, string ipAddress)
        {
            DataTable dt = new DataTable();
          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetLastUsedDateTimeInUserActivity", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@systemName", SqlDbType.VarChar).Value = systemName;
                    cmd.Parameters.Add("@ipAddress", SqlDbType.VarChar).Value = ipAddress;
                    
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
                return dt.Rows[0]["LastUpdatedTime"].ToString();
          
        }


        public static void CheckIfOutgoingCleanIsDiscard(int physicalCountEntryMode)
        {
            try
            {
               


            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }


        public static string GetLinenItemNameFromDiscardType(int discardType)
        {
            string LinenItemName = string.Empty;
            try
            {
                switch (discardType)
                {
                    case 1:
                        LinenItemName = "<Wear-Out>";
                        break;

                    case 2:
                        LinenItemName = "<Abused>";
                        break;

                    case 4:
                        LinenItemName = "<Laundry-Damage>";
                        break;

                    case 5:
                        LinenItemName = "<Hotel-Damage>";
                        break;

                    case 6:
                        LinenItemName = "<Guest Property>";
                        break;

                    case 7:
                        LinenItemName = "<Hotel Property>";
                        break;

                    case 8:
                        LinenItemName = "<Trash>";
                        break;

                    case 9:
                        LinenItemName = "<Discards>";
                        break;

                    default:
                        break;
                }

            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }

            return LinenItemName;
        }


        public static void CustomerContactsMailFormInsertdataForSrManagement(int custId, int costcenter, int custcontId, bool report1, bool report2, bool report3, bool report4, bool report5, bool report6, bool report7)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("ReportEnabledCustomerContactWiseInsertUpdateForSrManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    //cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = costcenter;
                    cmd.Parameters.Add("@custContId", SqlDbType.VarChar).Value = custcontId;
                    cmd.Parameters.Add("@Report1", SqlDbType.VarChar).Value = report1;
                    cmd.Parameters.Add("@Report2", SqlDbType.VarChar).Value = report2;
                    cmd.Parameters.Add("@Report3", SqlDbType.VarChar).Value = report3;
                    cmd.Parameters.Add("@Report4", SqlDbType.VarChar).Value = report4;
                    cmd.Parameters.Add("@Report5", SqlDbType.VarChar).Value = report5;
                    cmd.Parameters.Add("@Report6", SqlDbType.VarChar).Value = report6;
                    cmd.Parameters.Add("@Report7", SqlDbType.VarChar).Value = report7;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }

        public static void CustomerContactsMailFormInsertdata(int custId,int costcenter,int custcontId,bool report1,bool report2,bool report3,bool report4,bool report5,bool report6,bool report7)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("ReportEnabledCustomerContactWiseInsertUpdate", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = costcenter;
                    cmd.Parameters.Add("@custContId", SqlDbType.VarChar).Value = custcontId;
                    cmd.Parameters.Add("@Report1", SqlDbType.VarChar).Value = report1;
                    cmd.Parameters.Add("@Report2", SqlDbType.VarChar).Value = report2;
                    cmd.Parameters.Add("@Report3", SqlDbType.VarChar).Value = report3;
                    cmd.Parameters.Add("@Report4", SqlDbType.VarChar).Value = report4;
                    cmd.Parameters.Add("@Report5", SqlDbType.VarChar).Value = report5;
                    cmd.Parameters.Add("@Report6", SqlDbType.VarChar).Value = report6;
                    cmd.Parameters.Add("@Report7", SqlDbType.VarChar).Value = report7;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }


        public static DataTable GetReportEnabledCustomerContactWise(int  custId, int costcenter)
        {
            DataTable dt = new DataTable();

          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerContactWise", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = costcenter;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt;
           
        }


        public static DataTable GetReportEnabledCustomerContactWiseForCSR(int custId, int costcenter)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerContactWiseForCSR", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = costcenter;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            return dt;

        }



        public static DataTable GetReportEnabledCustomerContactWiseNewContacts(int custId, int custDivId)
        {
            DataTable dt = new DataTable();

          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerContactWise", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = custDivId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt;
          
        }

        public static DataTable GetReportEnabledCustomerContactWiseSrManagemnt(int custId, int costcenter)
        {
            DataTable dt = new DataTable();

          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerContactWiseForSrManagement", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt;
           
        }

        public static DataTable GetEmailIdsWithFilterOut(int custId, int custDivId, string reportId)
        {
            DataTable dt = new DataTable();

            reportId = "report6";

          

                dt = GetReportEnabledCustomerContactWise_23April(custId, custDivId);

                DataView dvFilter = dt.DefaultView;
                dvFilter.RowFilter = reportId + " = 1";
                dt = dvFilter.ToTable();


                return dt;
           


        }


        public static DataTable GetReportEnabledCustomerContactWise_23April(int custId, int costcenter)
        {
            DataTable dt = new DataTable();

          

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerContactWise_23April", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCeter", SqlDbType.VarChar).Value = costcenter;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt;
         
        }

        public static string GetReportEnabledCustomerContactWise(int customerId, int custDivId, ReportNameEnum reportNameEnum)
        {
            //List<Entities.CustomerEmail> customerEmailsNew = new List<Entities.CustomerEmail>();

            //Added by Umesh for testing
            custDivId = 1;
            string emailIds = string.Empty;

            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerAndDivisionWise", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = customerId;
                cmd.Parameters.Add("@custDivId", SqlDbType.VarChar).Value = custDivId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            foreach (DataRow dr in dt.Rows)
            {

                //Umesh
                //Add logic to filter out the emails for selected report name


                emailIds = dr["EmailId"].ToString() + ",";
            }
            if (emailIds.Length > 1)
            {
                emailIds = emailIds.Remove(emailIds.Length - 1);
            }
            return emailIds;
        }

        public static string GetSoilFactorValue()
        {
            DataTable dt = new DataTable();

            
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetSoilFactorValue", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt.Rows[0]["Value"].ToString();
         
        }

        public static DataTable GetAppReleaseDetails()
        {
            DataTable dt = new DataTable();

           
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetAppReleaseDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                return dt;
           
        }

        public static DataTable GetDataForPPOHReport()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptPPOHReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        public static DataTable GetAllHangerBars()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("HangerBarSelectAll", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }


        internal static DataTable GetEmailidsFromCSR(string CSRNumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetEmailidsFromCSR", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }
        internal static DataTable GetEmailidsFromCSREvent(string CSRNumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetEmailidsFromCSREvent", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        internal static void InsertUpdateUserLoggedIn(int loginId, string systemName, string systemFileName)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("InsertUpdateUserLoggedIn", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@loginId", SqlDbType.VarChar).Value = loginId;
                    cmd.Parameters.Add("@systemName", SqlDbType.VarChar).Value = systemName;
                    cmd.Parameters.Add("@SystemNameFromFile", SqlDbType.VarChar).Value = systemFileName;
                    cmd.CommandTimeout = 120;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }


        internal static void InsertTruckingEventData( int custId, int custDivId, int driverId,int TruckNumber,int dtTimeHrs,
        int dtTimeMins,DateTime DepertureDate,int helperId,int missionTypeId,string note, int eventType)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("InsertTruckingEventData", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@custDivId", SqlDbType.VarChar).Value = custDivId;
                    cmd.Parameters.Add("@driverId", SqlDbType.VarChar).Value = driverId;
                    cmd.Parameters.Add("@TruckNumber", SqlDbType.VarChar).Value = TruckNumber;
                    cmd.Parameters.Add("@dtTimeHrs", SqlDbType.VarChar).Value = dtTimeHrs;
                    cmd.Parameters.Add("@dtTimeMins", SqlDbType.VarChar).Value = dtTimeMins;
                    cmd.Parameters.Add("@DepertureDate", SqlDbType.VarChar).Value = DepertureDate.ToString("yyyy-MM-dd");
                    cmd.Parameters.Add("@helperId", SqlDbType.VarChar).Value = helperId;
                    cmd.Parameters.Add("@missionTypeId", SqlDbType.VarChar).Value = missionTypeId;
                    cmd.Parameters.Add("@note", SqlDbType.VarChar).Value = note;
                    cmd.Parameters.Add("@eventType", SqlDbType.VarChar).Value = eventType;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }


        internal static DataTable GetCostCenterWiseCleanShippingData(int custId, int costCenterId, DateTime fromDate, DateTime toDate)
        {
             DataTable dt = new DataTable();
             try
            {
               
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetCostCenterWiseCleanShippingData", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCenter", SqlDbType.VarChar).Value = costCenterId;
                    cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromDate;
                    cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                    return dt;
                }
            }
        
             catch (Exception ex)
             {

                 Classes.Common.DisplayError(ex);
                 return dt; 
             }
        }

    }
}





