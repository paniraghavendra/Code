using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using TenderCareSystem.BL;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Forms;

namespace CommonReportExportProject
{
    internal class ErrorHandler
    {
        #region Variables

        private static Entities.ErrorLog objErrorLog;
        
        #endregion Variables

        #region Functions

        /// <summary>
        /// This function will return the machine IP on which the exe is running
        /// </summary>
        /// <returns></returns>
        public static string GetMachineIPAddress()
        {
            string strHost;
            string strIPAddress = String.Empty;

            strHost = System.Net.Dns.GetHostName();
            System.Net.IPHostEntry ipHostEntry = System.Net.Dns.GetHostEntry(strHost);

            if (ipHostEntry.AddressList.GetLength(0) > 0)
            {
                System.Net.IPAddress ipAddress = ipHostEntry.AddressList[0];
                if (ipAddress != null)
                {
                    strIPAddress = Convert.ToString(ipHostEntry.AddressList[0].ToString());
                }
            }

            return strIPAddress;
        }
                
        /// <summary>
        /// This function will return the application version
        /// </summary>
        /// <returns></returns>
        public static string GetApplicationVersion()
        {
            string strVersion;

            Assembly assembly = Assembly.GetExecutingAssembly();
            strVersion = Convert.ToString(assembly.GetName().Version);

            return strVersion;
        }

        /// <summary>
        /// This function will enter the error log into database
        /// </summary>
        /// <param name="ex"></param>
        public static void LogExceptionToDataBase(Exception ex, string message)
        {   
            try
            {
                try
                {
                    objErrorLog = new Entities.ErrorLog();
                    objErrorLog.Date = Common.GetServerDate();
                    objErrorLog.Message = ex.Message + " Additional Message - " + message;
                    objErrorLog.StackTrace = ex.StackTrace;
                    if (ex.InnerException != null)
                    {
                        objErrorLog.InnerException = ex.InnerException.ToString();
                    }
                    objErrorLog.MachineName = Environment.MachineName;
                    objErrorLog.MachineIPAddress = GetMachineIPAddress();
                    objErrorLog.UserID = TenderCareInformationSystemForm.UserID;
                    objErrorLog.ApplicationVersion = GetApplicationVersion();                    

                    InsertErrorLog();
                }
                catch (Exception ex1)
                {
                     Common.DisplayError(ex1);
                }                
            }
            catch
            {
                //LogExceptionToLocalFile(ex);
            }
        }

        /// <summary>
        /// This function will enter the error log into the file on local disk
        /// </summary>
        /// <param name="ex"></param>
        //public static void LogExceptionToLocalFile(Exception ex)
        //{
        //    try
        //    {
        //        StringBuilder strbLogDetails = new StringBuilder();
        //        //this \t (Tab) will be seperator for each value read.
        //        strbLogDetails.Append(Convert.ToString(Common.GetServerDate()) + "\t");
        //        strbLogDetails.Append(ex.Message.Replace("\r\n", " ") + "\t");
        //        strbLogDetails.Append(ex.StackTrace.Replace("\r\n", " ") + "\t");
        //        strbLogDetails.Append(Convert.ToString(ex.InnerException).Replace("\r\n", " ") + "\t");
        //        strbLogDetails.Append(Environment.MachineName + "\t");
        //        strbLogDetails.Append(GetMachineIPAddress()+ "\t");
        //        strbLogDetails.Append(Forms.TenderCareInformationSystemForm.UserID + "\t");
        //        strbLogDetails.Append(GetApplicationVersion());
        //        strbLogDetails.AppendLine();
        //        string strStartUpPath = Application.StartupPath;
        //        string strLogFileName;
        //        strLogFileName = strStartUpPath + "\\TCISLog.txt";
        //        File.AppendAllText(strLogFileName, Convert.ToString(strbLogDetails));
        //    }
        //    catch(Exception ex1)
        //    {
        //        Common.DisplayError(ex1);
        //    }
        //}

        /// <summary>
        /// This function will insert the record of error log file from local disk to database
        /// </summary>
        public static void LogExceptionLocalFileToDataBase()
        {
            string strStartUpPath = Application.StartupPath;
            string strLogFileName;
            string strLine;
            strLogFileName = strStartUpPath + "\\TCISLog.txt";
            if (File.Exists(strLogFileName))
            {
                StreamReader srFile;
                char[] archrDelimiters = { '\t' };
                string[] arstrLine = new string[8];
                srFile = new StreamReader(strLogFileName);
                while (srFile.EndOfStream == false)
                {
                    try
                    {
                        strLine = srFile.ReadLine();
                        arstrLine = strLine.Split(archrDelimiters);

                        if (arstrLine != null && arstrLine.GetUpperBound(0) < 8)
                        {                            
                            objErrorLog = new Entities.ErrorLog();
                            objErrorLog.Date = Convert.ToDateTime(Convert.ToString(arstrLine[0]));
                            objErrorLog.Message = Convert.ToString(arstrLine[1]);
                            objErrorLog.StackTrace = Convert.ToString(arstrLine[2]);
                            objErrorLog.InnerException = Convert.ToString(arstrLine[3]);
                            objErrorLog.MachineName = Convert.ToString(arstrLine[4]);
                            objErrorLog.MachineIPAddress = Convert.ToString(arstrLine[5]);
                            objErrorLog.UserID = Convert.ToInt32(arstrLine[6]);
                            objErrorLog.ApplicationVersion = Convert.ToString(arstrLine[7]);

                            InsertErrorLog();
                        }
                    }
                    catch (Exception ex)
                    {
                        Common.DisplayError(ex);                        
                    }
                }
                srFile.Close();
                // delete file after reading 
                if (File.Exists(strLogFileName))
                {
                    File.Delete(strLogFileName);
                }
            }
        }

        /// <summary>
        /// This funcation will actually perform the insert operation for error log
        /// </summary>
        private static void InsertErrorLog()
        {            
            ConnectionString objCon = new ConnectionString();
            ObjectResult<ErrorLogInsert_Result> objResult = objCon.objTenderCareSystemContainer.ErrorLogInsert(objErrorLog.Date
                , objErrorLog.Message, objErrorLog.StackTrace, objErrorLog.InnerException
                , objErrorLog.MachineName, objErrorLog.MachineIPAddress
                , objErrorLog.UserID, objErrorLog.ApplicationVersion);
        }

        #endregion Functions
    }
}