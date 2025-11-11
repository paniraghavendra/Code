using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Reflection;
using System.Globalization;
using System.Data.SqlClient;
using Entities;
using System.Data.Objects;
using TenderCareSystem.Forms;
using TenderCareSystem.Enums;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.IO;
//using TenderCareSystem.Forms;
using System.Net;
using System.Net.NetworkInformation;
using System.ComponentModel;

namespace TenderCareSystem.Classes
{
    /// <summary>
    /// Common.cs files is created to write all commonly used functions    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 11/25/2010(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>
    
    public class Common
    {
        #region Variables

        private const string strSqlException = "SqlException";
        public static bool ShowError = true;

        #endregion Variables

        #region Common Functions to set form caption and message boxes                
        
        /// <summary>
        /// Function sets captions for all forms
        /// Modified by: Ravi K     Date: 17th July 2013
        /// Remarks: Added if condition to capture the 
        ///          FormName without repetitions of "TCIS -"
        /// </summary>
        /// <param name="FormName"></param>
        /// <returns>string</returns>
        public static string FormCaption(string FormName)
        {
            string strFormCaption = string.Empty;

            if (FormName.Contains("TCIS - "))
            {
                strFormCaption = FormName;
            }
            else
            {
                strFormCaption = "TCIS - " + FormName;
            }
            return strFormCaption;
        }

        /// <summary>
        /// Function displays common confirm message dialog box
        /// Return : DialogResult
        /// </summary>
        /// <returns></returns>
        public static DialogResult ConfirmMessageYesNoCancel()
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(Properties.Resources.ConfirmMessage
                , Properties.Resources.Caption, MessageBoxButtons.YesNoCancel);
            return result;
        }

        /// <summary>
        /// Function displays common confirm message dialog box
        /// Return : DialogResult
        /// </summary>
        /// <returns></returns>
        public static DialogResult ConfirmMessageYesNoCancel(string message)
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(message, Properties.Resources.Caption
                , MessageBoxButtons.YesNoCancel);
            return result;
        }

        /// <summary>
        /// Function displays common confirm message dialog box
        /// Return : DialogResult
        /// </summary>
        /// <param name="Message"></param>
        /// <param name="Caption"></param>
        /// <returns></returns>
        public static DialogResult ConfirmMessageYesNo(string Message)
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(Message, Properties.Resources.Caption, MessageBoxButtons.YesNo);
            return result;
        }

        /// <summary>
        /// Function displays invalid input message
        /// Return : DialogResult
        /// </summary>
        /// <param name="Message"></param>
        /// <param name="Caption"></param>
        /// <returns></returns>
        public static DialogResult ConfirmMessageRetryCancel(string Message)
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(Message, Properties.Resources.Caption
                , MessageBoxButtons.RetryCancel);
            return result;
        }

        /// <summary>
        /// Function displays maximum attempts message
        /// Return : DialogResult
        /// </summary>
        /// <param name="Message"></param>
        /// <param name="Caption"></param>
        /// <returns></returns>
        public static DialogResult ConfirmMessageOK(string Message)
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(Message, Properties.Resources.Caption, MessageBoxButtons.OK);
            return result;
        }

        /// <summary>
        /// Function displays maximum attempts message
        /// Return : DialogResult
        /// </summary>
        /// <param name="Message"></param>
        /// <param name="Caption"></param>
        /// <returns></returns>
        public static DialogResult ConfirmMessageOKCancel(string Message)
        {
            DialogResult result = new DialogResult();
            result = MessageBox.Show(Message, Properties.Resources.Caption, MessageBoxButtons.OKCancel);
            return result;
        }

        /// <summary>
        /// Function will print if record already exists in the database
        /// Return : Nothing
        /// </summary>
        public static void DuplicateRecordMessage()
        {
            MessageBox.Show(Properties.Resources.DuplicateMessage, "");
        }

        #endregion Common Functions to set form caption and message boxes

        #region Common Functions

        /// <summary>
        /// Function will convert list to datatable
        /// Return : DataTable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable ListToDataTable<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            //try
            //{
                foreach (PropertyInfo info in typeof(T).GetProperties())
                {
                    Type propType = info.PropertyType;
                    if (propType.IsGenericType &&
                        propType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        propType = Nullable.GetUnderlyingType(propType);
                        dt.Columns.Add(new DataColumn(info.Name));
                    }
                    else
                    {
                        dt.Columns.Add(new DataColumn(info.Name, info.PropertyType));
                    }
                }
                foreach (T t in list)
                {
                    DataRow row = dt.NewRow();
                    foreach (PropertyInfo info in typeof(T).GetProperties())
                    {
                        row[info.Name] = info.GetValue(t, null);
                    }
                    dt.Rows.Add(row);
                }
                return dt;
            //}
            //catch (Exception ex)
            //{

            //}
           //return dt;
           
        }
        
        /// <summary>
        /// Function returns comma seperated string of checked listbox selected items
        /// </summary>
        /// <param name="lst"></param>
        /// <returns></returns>
        public static string ListToCSV(CheckedListBox.CheckedItemCollection lst)
        {
            string strIds = string.Empty;

            foreach (DataRowView obj in lst)
            {
                if (string.IsNullOrEmpty(strIds))
                {
                    strIds = obj["ID"].ToString();
                }
                else
                {
                    strIds = strIds + "," + obj["ID"].ToString();
                }
            }

            return strIds;
        }

        /// Returns -1 if StartDate less than EndDate,
        /// 0 if Equal.
        /// 1 if StartDate greater than EndDate 
        public static int CompareDates(string startDate, string endDate)
        {
            try
            {
                // Creates and initializes the CultureInfo which uses the international sort.
                // I have used English (United Kingdom) 
                // cultural inforamtion to convert data into dd/MM/yyyy format
                CultureInfo cultInfo = new CultureInfo("en-GB", true);
                DateTimeFormatInfo formatInfo = cultInfo.DateTimeFormat;

                formatInfo.ShortDatePattern = "MM/dd/yy";
                formatInfo.ShortDatePattern = "MM/dd/yyyy";
                formatInfo.LongDatePattern = "MMMM dd yyyy";
                formatInfo.FullDateTimePattern = "MMMM dd yyyy HH:mm:ss";

                DateTime newStartDate = new DateTime();
                DateTime newEndDate = new DateTime();

                //Convert strStartDate which is passed as string argument into date
                if (!string.IsNullOrEmpty(startDate))
                    newStartDate = System.Convert.ToDateTime(startDate, formatInfo);

                //Convert strEndDate which is passed as string argument into date
                if (!string.IsNullOrEmpty(endDate))
                    newEndDate = System.Convert.ToDateTime(endDate, formatInfo);

                return DateTime.Compare(newStartDate, newEndDate);                
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        /// <summary>
        /// Function returns number of days between two dates
        /// Modified By : Suvarna S.    Date : 30-Dec-2011
        /// Modified Res: Subtracted date from getting only date from enddate and startdate
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public static int DateDifference(DateTime startDate, DateTime endDate)
        {            
            TimeSpan ts = endDate.Date.Subtract(startDate.Date);
            return Convert.ToInt32(ts.Days);
        }

        /// <summary>
        /// Common function dispays the message provided
        /// </summary>
        /// <param name="message"></param>
        public static void ShowMessage(string message)
        {
            MessageBox.Show(message, Properties.Resources.Caption);
        }

        /// <summary>
        /// Function is used in catch block to handle error
        /// </summary>
        /// <param name="ex"></param>
        public static void DisplayError(Exception ex)
        {
            DisplayError(ex, false, "");
        }

        /// <summary>
        /// Function overload used in catch block to handle error
        /// </summary>
        /// <param name="ex"></param>
        public static void DisplayError(Exception ex, bool SkipErrorHandling)
        {
            DisplayError(ex, SkipErrorHandling, "");
        }

        /// <summary>
        /// Function overload used in catch block to handle error
        /// </summary>
        /// <param name="ex"></param>
        public static void DisplayError(Exception ex, string customMessage)
        {
            DisplayError(ex, false, customMessage);
        }

        /// <summary>
        /// Function actually displays the error message
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="SkipErrorHandling"></param>
        public static void DisplayError(Exception ex, bool SkipErrorHandling, string customMessage)
        {
            ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            if (SkipErrorHandling)
            {
                if (string.IsNullOrEmpty(customMessage))
                {
                    MessageBox.Show(ex.Message, Application.ProductName);
                }
                else
                {
                    MessageBox.Show(customMessage, Application.ProductName);
                }

                return;
            }

            if (ex.GetType().Name == strSqlException)
            {
                SqlException exsql = (SqlException)ex; // Connection error

                if (ShowError)
                {
                    //10054 is connection error number when we are in some middle of transaction
                    // -1 is number when we dont have connection to db and we run application

                    //if (exsql.Number == 10054 ||
                    //    exsql.Number == -1 ||
                    //    exsql.Number == 53)
                    if (exsql.Class == 11 || exsql.Class == 14)
                    {
                        // Check for correct number
                        // 2, 53: NetworkAddressNotFound
                        // 4060: Invalid Database (Class 11)
                        // 18456: Login Failed (Class 14)
                        // 18488: Password Expired

                        if (exsql.Number == 4060 || exsql.Number == 18456)
                        {
                            MessageBox.Show("Invalid database or login credentials were used" +
                            ".\n\nPlease retry with correct details.", Application.ProductName);
                            ShowError = false;
                            //ErrorHandler.LogExceptionToDataBase(ex);
                            ConnectionErrorForm frmConnectionError = new ConnectionErrorForm();
                            frmConnectionError.ShowDialog(ex);
                            frmConnectionError.Dispose();
                        }
                    }
                    else if (exsql.Class >= 20)
                    {
                        if (exsql.Number == 53)
                        {
                            MessageBox.Show("The server was not found or was not accessible.", 
                                Application.ProductName);
                        }                        
                        ShowError = false;

                        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                        
                        ConnectionErrorForm frmConnectionError = new ConnectionErrorForm();
                        frmConnectionError.ShowDialog(ex);
                        frmConnectionError.Dispose();
                    }
                    else
                    {
                        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                        if (string.IsNullOrEmpty(customMessage))
                        {
                            MessageBox.Show(ex.Message, Application.ProductName);
                        }
                        else
                        {
                            MessageBox.Show(customMessage, Application.ProductName);
                        }
                    }
                }
            }
            else
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                if (string.IsNullOrEmpty(customMessage))
                {
                    MessageBox.Show(ex.Message, Application.ProductName);
                }
                else
                {
                    MessageBox.Show(customMessage, Application.ProductName);
                }
            }
        }        
        
        /// <summary>
        /// Function Splits string into multiple parts after any capital letter
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="strSplit">String to split</param>
        /// <returns>string</returns>
        public static string SplitString(string strSplit)
        {
            Regex upperCaseRegex = new Regex(@"[A-Z]{1}[a-z]*");
            MatchCollection matches = upperCaseRegex.Matches(strSplit.ToString());

            string strWords = string.Empty;
            
            foreach (Match match in matches)
            {
                if (strWords.Length == 0)
                {
                    strWords = match.ToString();
                }
                else
                {
                    strWords = strWords + " " + match.ToString();
                }                
            }

            return strWords;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>   
        public static List<Entities.ServerDateTimeSelect> ServerDateTimeSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.ServerDateTimeSelect> objResult = 
                objCon.objTenderCareSystemContainer.GetServerDateTime();
            return objResult.ToList<Entities.ServerDateTimeSelect>();
        }

        /// <summary>
        /// Function to get server date from ServerDateTimeSelect()
        /// Created By  :               Date :  
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>        
        /// <returns>DateTime</returns>
        public static DateTime GetServerDate()
        {
            List<Entities.ServerDateTimeSelect> objServerDateTime = 
                new List<Entities.ServerDateTimeSelect>();
            objServerDateTime = ServerDateTimeSelect();

            DateTime serverDate = new DateTime();

            if ((objServerDateTime != null) && (objServerDateTime.Count > 0))
            {

                try
                {
                    var objServerDateTimeSingle = (from item in objServerDateTime
                                          select item).Single();

                    if (objServerDateTimeSingle != null)
                    {
                        serverDate = objServerDateTimeSingle.ServerDate;
                    }
                }
                catch (Exception ex)
                {
                    DisplayError(ex);
                }
            }

            return serverDate;
        }

        /// <summary>
        /// Function does email validation for provided string
        /// Created By  : Suvarna S.    Date :  18-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="strEmailInput">E-mail id to be validated</param>
        /// <returns>bool</returns>
        public static bool IsEmailValid(string strEmailInput)
        {
            string strRegEx = 
                "^([0-9a-zA-Z]([-.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
            Regex regEmail = new Regex(strRegEx, RegexOptions.IgnoreCase);

            if (regEmail.IsMatch(strEmailInput))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Function converts rgb color to hex color
        /// Created By  : Suvarna S.    Date :  20-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="rgbColor"></param>
        /// <returns>string</returns>
        public static string ToHexColor(string rgbColor)
        {
            string[] arrColor = rgbColor.Split(',');

            int rValue = Convert.ToInt32(arrColor[0]);
            int gValue = Convert.ToInt32(arrColor[1]);
            int bValue = Convert.ToInt32(arrColor[2]);

            //convert into hex
            string srValue = ((rValue != 0) ? rValue.ToString("x") : "00");
            string sgValue = ((gValue != 0) ? gValue.ToString("x") : "00");
            string sbValue = ((bValue != 0) ? bValue.ToString("x") : "00");

            //build hex color
            string hexColor = "#"
                        + srValue.PadLeft(2, '0')
                        + sgValue.PadLeft(2, '0')
                        + sbValue.PadLeft(2, '0');

            return hexColor;
        }

        /// <summary>
        /// Function converts rgb color to its hex color contrast
        /// Created By  : Suvarna S.    Date :  21-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="rgbColor"></param>
        /// <returns>string</returns>
        public static string ToHexColorContras(string rgbColor)
        {
            int r = Convert.ToInt32(rgbColor.Substring(1, 2), 16);
            int g = Convert.ToInt32(rgbColor.Substring(3, 2), 16);
            int b = Convert.ToInt32(rgbColor.Substring(5, 2), 16);

            var yiq = ((r * 299) + (g * 587) + (b * 114)) / 1000;
            return (yiq >= 128) ? "black" : "white";
        }

        /// <summary>
        /// Function checks rgb combination and decides whether to return white or black as combination
        /// Created By  : Suvarna S.    Date :  20-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="rgbColor"></param>
        /// <returns>string</returns>
        public static int PerceivedBrightness(System.Drawing.Color c)
        {
            return (int)Math.Sqrt(
            c.R * c.R * .241 +
            c.G * c.G * .691 +
            c.B * c.B * .068);
        }

        /// <summary>
        /// Function gets database version from database 
        /// and compares it with the current version of TCIs
        /// Created By  : Suvarna S.    Date :  04-October-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>       
        /// <returns>bool</returns>
        public static bool GetDatabaseVersion(Form objForm)
        {
            string assemblyVersion = GetVersionInfo(objForm);
                //System.Reflection.Assembly.GetAssembly(
                //objForm.GetType()).GetName().Version.ToString();


            string assemblyVersionDatabase = BL.User.GetDatabaseVersion(assemblyVersion);

            bool versionFlag = true;

            if (assemblyVersion != assemblyVersionDatabase)
            {

                //Meesage updated by Umesh on 26/02/2025 as per Richard's request

                Classes.Common.ShowMessage("Please keep TCIS closed for a few minutes while we deploy the new version!");


                //Classes.Common.ShowMessage("You are trying to connect with " + 
                //    assemblyVersion + " version of database. " +
                //    " Current version of TCIS is " + assemblyVersionDatabase + 
                //    " Please update database / TCIS for database compatability.");

                versionFlag = false;
            }

            return versionFlag;
        }

        /// <summary>
        /// Function does transponder code validation for provided code
        /// Created By  : Suvarna S.    Date :  25-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="strTransponderCode">transponder code to be validated</param>
        /// <returns>bool</returns>
        public static bool IsTransponderCodeValid(string strTransponderCode)
        {
            string strRegEx = "^([A-Fa-f0-9]{10})$";
            Regex regTransponder = new Regex(strRegEx, RegexOptions.IgnoreCase);

            if (regTransponder.IsMatch(strTransponderCode))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsSRTBarcodeValid(string strBarcode)
        {
            string strRegEx = "^SRT\\d{6}$";
            Regex regBarcode = new Regex(strRegEx);
            return regBarcode.IsMatch(strBarcode);
        }

        public static bool IsSRTAvailable(string strBarcode)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("IsSRTAvailable", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTBarcode", SqlDbType.VarChar).Value = strBarcode;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return false;
            }
        }

        /// <summary>
        /// Function does transponder code validation for provided code
        /// Created By  : Suvarna S.    Date :  25-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="strTransponderCode">transponder code to be validated</param>
        /// <returns>bool</returns>
        public static bool IsTransponderCode_HangerBarcodeValid(string strTransponderCode)
        {
            Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
            string strRegEx = "^([A-Fa-f0-9]{10})$";
            Regex regTransponder = new Regex(strRegEx, RegexOptions.IgnoreCase);

                if (scanCode.IsMatch(strTransponderCode))
                {
                    return true;
                }
                else
                {
                    return false;
                }
        }


        /// <summary>
        /// Function will restart application whenever required.
        /// Created By  : Suvarna S.    Date : 21-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="message">message to be display before restarting application</param>
        public static void RestartApplication(string message)
        {
            MessageBox.Show(message, "", MessageBoxButtons.OK);

            foreach (System.Diagnostics.Process p in 
                System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
            {
                try
                {
                    p.Kill();
                }
                catch (Exception ex)
                {
                    ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
            }

            Application.Restart();
        }

        /// <summary>
        /// Function does customer name validation for provided name
        /// Created By  : Suvarna S.    Date :  11-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerName">customer name to be validated</param>
        /// <returns>bool</returns>
        public static bool IsCustomerNameValid(string customerName)
        {
            //string strRegEx = "^([0-9a-zA-Z])$";
            string strRegEx = "^([0-9a-zA-Z]([-\\w]*[0-9a-zA-Z])*([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\)+[a-zA-Z]{2,9})$";
            Regex custName = new Regex(strRegEx, RegexOptions.IgnoreCase);

            if (custName.IsMatch(customerName))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Function checks whether the string parameter is valid number
        /// Created By  : Suvarna S.    Date :  19-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="number">String to be validated for number</param>
        /// <returns>bool</returns>
        public static bool IsNumber(string number)
        {
            Regex regex = new Regex(@"^[-+]?[0-9]*\.?[0-9]+$");
            return regex.IsMatch(number);
        }

        /// <summary>
        /// Function checks for valid phone number
        /// Created By  : Suvarna S.    Date :  27-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="number">String to be validated for number</param>
        /// <returns>bool</returns>
        public static bool IsPhoneNumberValid(string number)
        {
            Regex isnumber = new Regex("[^0-9]");
            return !isnumber.IsMatch(number);
        }

        /// <summary>
        /// Function checks for file is in use or not
        /// Created By  : Suvarna S.    Date :  02-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="path">file path and name</param>
        /// <returns>bool</returns>
        public static bool FileInUse(string path)
        {
            bool flag = true;

            try
            {
                //Just opening the file as open/create
                using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate))
                {
                    //If required we can check for read/write by using fs.CanRead or fs.CanWrite
                }
                flag = false;
            }
            catch (IOException ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                ////check if message is for a File IO
                //__message = ex.Message.ToString();
                //if (__message.Contains("The process cannot access the file"))
                //    return true;
                //else
                //    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return flag;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 06th Mar 2013
        /// Remarks: Added the function to convert the Version info to prefix with zero's
        /// </summary>
        /// <returns></returns>
        private static string GetVersionInfo(Form objForm)
        {
            string VersionInfo = string.Empty;
            int[] VersionCategories = new int[4];

            VersionCategories[0] = System.Reflection.Assembly.GetAssembly(objForm.GetType()).GetName().Version.Major;
            VersionCategories[1] = System.Reflection.Assembly.GetAssembly(objForm.GetType()).GetName().Version.Minor;
            VersionCategories[2] = System.Reflection.Assembly.GetAssembly(objForm.GetType()).GetName().Version.Build;
            VersionCategories[3] = System.Reflection.Assembly.GetAssembly(objForm.GetType()).GetName().Version.Revision;

            VersionInfo = Convert.ToString("0" + VersionCategories[0] + ".") + Convert.ToString( VersionCategories[1] + ".")
                + Convert.ToString( VersionCategories[2] + ".");

            if (VersionCategories[3].ToString().Length == 1)
            {
                VersionInfo = VersionInfo + Convert.ToString("0" + VersionCategories[3]);
            }
            else
            {
                VersionInfo = VersionInfo + Convert.ToString(VersionCategories[3]);
            }
            return VersionInfo;
        }

        /// <summary>
        /// Created By: Ravi K      Date:12th Mar 2013
        /// Remarks: Created to Convert the Processed Datetime to 24 hr format
        /// </summary>
        /// <param name="ConvertedHours"></param>
        /// <returns></returns>
        public static string ConvertHours(string ConvertedHours)
        {
            DateTime convertedTime;
            convertedTime = Convert.ToDateTime(ConvertedHours);
            ConvertedHours = convertedTime.ToString("H:mm");
            return ConvertedHours;

        }

        /// <summary>
        /// Created By: Ravi K      Date:12th Mar 2013
        /// Remarks: Created to Convert the Processed Datetime to 24 hr format
        /// </summary>
        /// <param name="ConvertedHours"></param>
        /// <returns></returns>
        public static string ConvertToMilitary(string ConvertedHours)
        {
            DateTime convertedTime;
            convertedTime = Convert.ToDateTime(ConvertedHours);
            ConvertedHours = convertedTime.ToString("MM/dd/yyyy H:mm");
            return ConvertedHours;

        }

        /// <summary>
        /// Created By: Ravi K      Date:12th Mar 2013
        /// Remarks: Created to Convert the Processed Datetime to 24 hr format
        /// </summary>
        /// <param name="ConvertedHours"></param>
        /// <returns></returns>
        public static string ConvertToMilitaryFull(string ConvertedHours)
        {
            DateTime convertedTime;
            convertedTime = Convert.ToDateTime(ConvertedHours);
            ConvertedHours = convertedTime.ToString("MM/dd/yyyy H:mm:ss");
            return ConvertedHours;

        }

        /// <summary>
        /// Created By: Ravi K      Date: 13th Aug 2013
        /// Remarks: this Function Valdiates the User to 
        ///          evaluate if the current logged in 
        ///          user can create a form or not.
        /// </summary>
        /// <returns></returns>
        public static bool ValidateCartCreatingUser()
        {
            bool userValidated = false;
            LoginForm objLoginForm = new LoginForm();
            objLoginForm.TransactionType = TransactionTypeEnum.Cart;
            objLoginForm.Name = TenderCareInformationSystemForm.UserName;

            if (objLoginForm.ValidateUsernamePassword())
            {
                userValidated = true;
            }
            else
            {
                userValidated = false;
            }

            return userValidated;
        }

        /// <summary>
        /// Written By: Ravi K      Date:07th Oct 2013
        /// Remarks: Added Regular Expression Valdiator
        ///          to validte the cart's Barcode Tag.
        /// Modified By: Ravi K      Date:22nd Oct 2013
        /// Remarks: Extended Reg expression
        ///          to validate the cart's Barcode Tag as well as Tracked Items
        ///          Barcode Tag.
        /// </summary>
        /// <param name="barcodeAssetTag"></param>
        /// <returns></returns>
        public static bool IsBarCodeValid(string barcodeAssetTag,Enums.BarcodeEnum barcodeEnum)
        {
            bool isBarcodeValid = false;
            Regex regBarcode;

            switch (barcodeEnum)
            {
                case Enums.BarcodeEnum.CartBarcode:
                    regBarcode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");
                    
                    if (regBarcode.IsMatch(barcodeAssetTag))
                    {
                        isBarcodeValid= true;
                    }
                    else
                    {
                        isBarcodeValid= false;
                    }

                    break;
                case Enums.BarcodeEnum.TrackedItemBarcode:
                    regBarcode = new Regex(@"^([T]{1})\s?(\d{6})\s?$");
                    
                    if (regBarcode.IsMatch(barcodeAssetTag))
                    {
                        isBarcodeValid= true;
                    }
                    else
                    {
                        isBarcodeValid= false;
                    }
                    break;

                default:
                    break;
            }

            return isBarcodeValid;           
        }

        /// <summary>
        /// Created By: Ravi K      Date: 28th Jan 2014
        /// remarks: this Function fetches the PCID stored in the Database
        ///          on the basis of the PCname from which the application 
        ///          is being run.
        /// </summary>
        /// <param name="machineID"></param>
        /// <returns></returns>
        public static int GetPCID()
        {
            int machineID = 0;

            List<Entities.GetPCNameView> objGetPCIDbyName =
                BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

            if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
            {
                machineID = VC.ToInt32(objGetPCIDbyName[0].PCID);
            }

            return machineID;
        }

        /// <summary>
        /// written: by: Ravi K      Date: 11th Mar 2014
        /// Remarks: Gets the locationId on the basis of the PC Name.
        /// </summary>
        /// <param name="pcName"></param>
        /// <returns></returns>
        public static int GetLocationIDbyPCName()
        {
            int locationID = 0;
            //Added by Ravi K on 04th Mar 2014 to Pickup the machine ID from the database
            //on the basis of the machine.
            List<Entities.GetPCNameView> objGetPCIDbyName =
            BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

            if(!((objGetPCIDbyName ==null) && (objGetPCIDbyName.Count >0)))
            {
                locationID = VC.ToInt32(objGetPCIDbyName[0].PCID);            
            }

            return locationID;
        }

        /// <summary>
        /// written: by: Umesh W.      Date: 16th May 2023
        /// Remarks: Gets the system name and ip address
        /// </summary>
        /// <param name="pcName"></param>
        /// <returns></returns>
        public static string GetSystemIpAddress()
        {
            string ipAddress = string.Empty;
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface iface in interfaces)
            {
                // Check if the interface is up and not a loopback or tunnel interface
                if (iface.OperationalStatus == OperationalStatus.Up && iface.NetworkInterfaceType != NetworkInterfaceType.Loopback && iface.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                {
                    IPInterfaceProperties ipProperties = iface.GetIPProperties();

                    // Get IPv4 addresses
                    foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            ipAddress = ip.Address.ToString();//Console.WriteLine("IPv4 Address: " + ip.Address.ToString());
                        }
                    }

                    //// Get IPv6 addresses
                    //foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                    //{
                    //    if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                    //    {
                    //        Console.WriteLine("IPv6 Address: " + ip.Address.ToString());
                    //    }
                    //}
                }
            }
            //string hostName = Dns.GetHostName();

            //string ipAddress = Dns.GetHostEntry(hostName).AddressList[0].ToString();


            return ipAddress;
        }

         ////<summary>
         ////written: by: Umesh W.      Date: 16th May 2023
         ////Remarks: Gets the system name 
         ////</summary>
         ////<param name="pcName"></param>
         ////<returns></returns>
        public static string GetSystemName()
        {
           
            string hostName = Dns.GetHostName();

            return hostName;
        }


        public static string GetSystemNameFromThisPCFile()
        {
            const string filePath = "C:\\tcis\\ThisPc.txt";

            // Check if file exists
            if (!System.IO.File.Exists(filePath))
            {
                return string.Empty;
            }

            // Read all lines from the file and return the second line
            string[] lines = System.IO.File.ReadAllLines(filePath);
            return lines.Length >= 2 ? lines[1] : string.Empty;
        }

        ////<summary>
        ////written: by: Umesh W.      Date: 22nd Jun 2023
        ////Remarks: Convert the datetime to universal datetime format
        ////</summary>
        public static string ToUniversalIso8601(DateTime dateTime)
        {
            return dateTime.ToUniversalTime().ToString("u").Replace(" ", "T");
        }
        

        public static string GetDIscardTypeFromPhysicalCountEntryMode(int discardTypeId)
        {
            string result = string.Empty;
            switch (discardTypeId)
            {
                case 1:
                    result = Enums.DiscardsEnum.WearOut.ToString();
                    //dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                    break;

                case 2:
                    result = Enums.DiscardsEnum.Abused.ToString();
                    //dRow["Name"] = BL.Common.GetLinenItemNameFromDiscardType(this.discardTypeID);
                    break;

                case 3:
                    result = "";
                    break;

                case 4:
                    result = Enums.DiscardsEnum.LaundryDamage.ToString();
                    break;

                case 5:
                    result = Enums.DiscardsEnum.HotelDamage.ToString();
                    break;

                case 6:

                    result = BL.Common.GetLinenItemNameFromDiscardType(discardTypeId);
                    break;

                case 7:
                    result = BL.Common.GetLinenItemNameFromDiscardType(discardTypeId);

                    break;

                case 8:
                    result = BL.Common.GetLinenItemNameFromDiscardType(discardTypeId);

                    break;

                case 9:
                    result = BL.Common.GetLinenItemNameFromDiscardType(discardTypeId);
                    break;

                default:
                    break;
            }

            return result;
        }


        #endregion Common Functions        

        #region Coomon functions for LogOut after DM/PU Prints
        public static void UpdateLogout(int userID,string lastLoggedIn, string appVersion)
        {
            List<Entities.User> objUser = BL.User.UserSelectSingleID(userID);

            DateTime dtLastLoggedInTime = new DateTime();

            if ((objUser != null) && objUser.Count > 0)
            {
                dtLastLoggedInTime = Convert.ToDateTime(objUser[0].LoggedOnSince);
            }

            lastLoggedIn = dtLastLoggedInTime.ToString("yyyy/MM/dd HH:mm:ss");

            // Update last logged on time
            BL.User.UserUpdateLoggedOnOutTime(userID, appVersion, Convert.ToDateTime(lastLoggedIn));

            // Set logged on since time to null
            //BL.User.UserUpdateLoggedOnOutTime(userID, TenderCareInformationSystemForm.AppVersion, false,
            //    Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));
            BL.User.UserUpdateLoggedOnOutTime(userID, TenderCareInformationSystemForm.AppVersion, false);

            // Update logged out time
            //BL.User.UserUpdateLoggedOutTime(userID, DateTime.Now);
            BL.User.UserUpdateLoggedOutTime(userID);
            
        }
        #endregion

        #region common functions to show warning message if new application version is available

        public static bool IsNewVersionAvailable(Form objForm)
        {
            string availAppVersion = string.Empty;
            string assemblyVersion = GetVersionInfo(objForm);

            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            if (System.IO.File.Exists(sApplicationPath + "\\AvailableAppVersion.txt"))
            {
                availAppVersion = File.ReadLines(sApplicationPath + "\\AvailableAppVersion.txt").ElementAtOrDefault(0);
            }

            if (assemblyVersion != availAppVersion)
            {
                return true;
            }


            return false;
        }

        public static bool checkIfDirectoryPathIsSet()
        {
            string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

            if (String.IsNullOrEmpty(testfilePath))
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public static string GetPlantNameFromTextFile()
        {
            string plantName = string.Empty;
            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {
                plantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
            }

            return plantName;
        }


        public static string getCurrentSystemInfoForScreenCaption()
        {
            return (GetPlantNameFromTextFile() + "\\ " + GetSystemNameFromThisPCFile() + "\\");

        }


        public static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            DescriptionAttribute attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));

            return attribute != null ? attribute.Description : value.ToString();
        }

        #endregion
        #region Common DB Functions
        public static DataSet Executeproc(string storedproc, string[] paraname, object[] paravalue)
        {
            DataSet ds = null;
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlDataAdapter da;
                SqlConnection cn = new SqlConnection(objCon.GetConnectionString());
                SqlCommand cmd = new SqlCommand(storedproc, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 1800;
                for (int i = 0; i < paraname.Length; i++)
                {
                    cmd.Parameters.AddWithValue(paraname[i], paravalue[i]);
                }
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                cn.Dispose();
                cn.Close();
            }
            catch (Exception ex)
            {
                DisplayError(ex);
            }
            return ds;
        }

        public static int ExecuteNonproc(string storedproc, string[] paraname, object[] paravalue)
        {
            int result = 0;
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection cn = new SqlConnection(objCon.GetConnectionString());
                SqlCommand cmd = new SqlCommand(storedproc, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                for (int i = 0; i < paraname.Length; i++)
                {
                    cmd.Parameters.AddWithValue(paraname[i], paravalue[i]);
                }
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
                cn.Open();
                result = cmd.ExecuteNonQuery();
                cn.Dispose();
                cn.Close();
            }
            catch (Exception ex)
            {
                DisplayError(ex);
            }
            return result;
        }
        public static DataSet Inline_Process(String Query)
        {
            DataSet ds = null;
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                SqlCommand cmd = new SqlCommand(Query, con);


                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                da.Dispose();
                con.Dispose();
            }
            catch (Exception ex)
            {
                DisplayError(ex);
            }
            return ds;
        }
        public static int Inline_ExecuteNonQry(String Query)
        {
            int result = 0;
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                SqlCommand cmd = new SqlCommand(Query, con);
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                con.Open();
                result = cmd.ExecuteNonQuery();
                con.Dispose();
                con.Close();
            }
            catch (Exception ex)
            {
                DisplayError(ex);
            }
            return result;
        }
        #endregion
    }
}