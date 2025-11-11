using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderCareSystem.BL;

namespace TenderCareSystem.Classes
{
    public class MonthlyFoldersForClients
    {
        #region Create Monthly Folders Of Client

        public static void CreatMonthlyFoldersOfClient()
        {
            try
            {
                //MessageBox.Show("Start of program");
                List<Customer> objCustomer = new List<Customer>();

                DataTable dtCustomers = new DataTable();
                //objCustomer = Customer.CustomerListSelect(1);
                dtCustomers = GetCustomerListSelect();

                //MessageBox.Show("After database query");
                // Get Datatable
                //DataTable dtCustomer = Common.ListToDataTable(objCustomer);
                //MessageBox.Show("Count" + dtCustomers.Rows.Count);
                foreach (DataRow dtRow in dtCustomers.Rows)
                {
                    string customerName = dtRow["DeliverToName"].ToString();
                    string customerCode = Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRow["ID"].ToString()));

                    //MessageBox.Show(customerName + " " + customerCode);
                    CreateCustomerWiseFolders(customerName, customerCode);
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                //MessageBox.Show(ex.ToString());
            }

        }

        public static DataTable GetCustomerListSelect()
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

        public static void CreateCustomerWiseFolders(string customerName, string customerCode)
        {
            try
            {
                //MessageBox.Show("Creating folder for "+customerName);
                string filePath = string.Empty;
                //filePath ="D:\\TCIS Major\\Customers\\"+ customerName;
                //string basePath = "D:\\TCIS Major\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();

                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string driveLetter = Path.GetPathRoot(appDirectory);
                //string basePath = "D:\\TCIS Major\\TCIS Reports\\CustomerWise";

                string basePath = appDirectory + ConfigurationManager.AppSettings["TCISReportFolderPath"].ToString();

                //string basePath = "C:\\Users\\Umesh Waghmare\\Desktop\\20 Jun";
                //commented by Umesh on 29/11/2023

                //string testfilePath = BL.SystemSettings.SystemSettingsSelectValue(
                //         Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);

                //testfilePath = testfilePath.Remove(testfilePath.Length - 9);

                //string reportDirectoryPath = testfilePath + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString() ;

                //if (!Directory.Exists(basePath.Trim()))
                //{
                //    basePath = reportDirectoryPath;
                //}


                //string basePath = "E:\\Tender-Care\\Test folder for new structure";
                //basePath = "C:\\Users\\Umesh Waghmare\\Desktop\\20 Jun";
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                //MessageBox.Show(basePath + "\\" + MonthYear);
                CreateIfMissing(basePath + "\\" + MonthYear);
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName);
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Deliveries");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Pick-ups");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Reports \\" + "Cart Tracking");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Customer Service Issues");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Deliveries");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Pick-ups");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Customer Service Issues");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Deliveries");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Pick-ups");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Customer Service Issues");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Deliveries");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Pick-ups");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports" + "\\" + "Cart Tracking");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - All Cost Centers");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Rooms");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - F&B");
                CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Spa");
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

        public static void CreateIfMissing(string path)
        {
            System.IO.Directory.CreateDirectory(path);
        }

        #endregion

    }
}
