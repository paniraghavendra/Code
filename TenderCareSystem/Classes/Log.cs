using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TenderCareSystem.BL;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;
namespace TenderCareSystem.Classes
{
    //Created by Yogesh Gugale 6-June-2019 A
    //Class file was created to log the cart location detail into log file
    //All function was added by Yogesh Gugale on 6-June-2019
    class Log
    {
        private static string CurrDate = string.Empty, slogPath = string.Empty;
        private const int iDays = 30;

        //As per Richard inputs create a log file on monthy basis.
        //This function is used to checked the datetime of last log file was created
        //Checked the time span if it was > 30 days create a new file.
        public static string CheckedAndCreateLogFile()
        {
            try
            {
                CurrDate = DateTime.Now.ToString("yyyyMMM");

                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location");
                }

                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location\\CartLocation_Data_" + CurrDate + ".txt";
                if (CheckedFileExist(Path.GetDirectoryName(slogPath)))
                {
                    FileInfo newestFile = GetNewestFile(new DirectoryInfo(Path.GetDirectoryName(slogPath)));
                    DateTime dt = newestFile.LastWriteTime;
                    if (dt.Month != DateTime.Now.Month)
                    {

                        File.Create(slogPath).Dispose();
                        newestFile = GetNewestFile(new DirectoryInfo(Path.GetDirectoryName(slogPath)));
                    }
                    //if ((DateTime.Now.Subtract(newestFile.LastWriteTime).Days) == iDays)
                    //{
                    //    File.Create(slogPath).Dispose();
                    //}
                    return Path.GetDirectoryName(slogPath) + "\\" + newestFile.Name;
                }
                else
                    File.Create(slogPath).Dispose();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            return slogPath;
        }

        public static string CheckedAndCreateSoilReceivingHangerBarLogFile()
        {
            try
            {
                CurrDate = DateTime.Now.ToString("yyyyMMMDD");

                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location");
                }

                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Cart Location\\CartLocation_Data_" + CurrDate + ".txt";
                if (CheckedFileExist(Path.GetDirectoryName(slogPath)))
                {
                    FileInfo newestFile = GetNewestFile(new DirectoryInfo(Path.GetDirectoryName(slogPath)));
                    DateTime dt = newestFile.LastWriteTime;
                    if (dt.Month != DateTime.Now.Month)
                    {
                        File.Create(slogPath).Dispose();
                        newestFile = GetNewestFile(new DirectoryInfo(Path.GetDirectoryName(slogPath)));
                    }
                    //if ((DateTime.Now.Subtract(newestFile.LastWriteTime).Days) == iDays)
                    //{
                    //    File.Create(slogPath).Dispose();
                    //}
                    return Path.GetDirectoryName(slogPath) + "\\" + newestFile.Name;
                }
                else
                    File.Create(slogPath).Dispose();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            return slogPath;
        }

        //Function is used to get a user name and current date time
        //this function is used tlog the time details of user
        private static string GetCurrentDateTimeAndUser()
        {
            return DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " User: " + TenderCareInformationSystemForm.UserName + "  ";
        }

        //Function is used to log the cart location details into log file
        public static void WriteLog(string LogFilePath, string CartID, string FromLocation, string ToLocation, string DM_SR_MX, DateTime? datetimeProcessed= null)
        {
            try
            {
                using (TextWriter tw = new StreamWriter(LogFilePath, true))
                {
                    string currentUserAndProcesingDT = "";
                    if (datetimeProcessed != null)
                    {
                        currentUserAndProcesingDT = Convert.ToDateTime(datetimeProcessed).ToString("yyyy/MM/dd HH:mm:ss") + " User: " + TenderCareInformationSystemForm.UserName + "  ";
                    }
                    else
                    {
                        currentUserAndProcesingDT = GetCurrentDateTimeAndUser();
                    }
                    tw.WriteLine(currentUserAndProcesingDT + "Cart ID#" + CartID + " From " + FromLocation + " To " +
                                                         ToLocation + " " + DM_SR_MX.Replace(" ", ""));
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //this function is used to check there is any file is found or not.
        private static bool CheckedFileExist(string Path)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(Path);
                FileInfo[] TXTFiles = dir.GetFiles("*.txt");
                if (TXTFiles.Count() > 0)
                    return true;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

            return false;
        }

        //This function is used to get recent file creation date time
        private static FileInfo GetNewestFile(DirectoryInfo directory)
        {
            try
            {
                return directory.GetFiles()
                    .Union(directory.GetDirectories().Select(d => GetNewestFile(d)))
                    .OrderByDescending(f => (f == null ? DateTime.MinValue : f.LastWriteTime))
                    .FirstOrDefault();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            return null;
        }

        public static void CreateMenuLogFile(string menuname)
        {
            try
            {
                CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Program Execution Log"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Program Execution Log");
                }
                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\Program Execution Log\\Track_Data_" + TenderCareInformationSystemForm.UserName + "_" + CurrDate + ".txt";
                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine(DateTime.Now.ToString() + "  User : " + TenderCareInformationSystemForm.UserName + "  " + menuname);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
    }
}
