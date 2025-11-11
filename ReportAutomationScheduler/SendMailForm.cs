using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace ReportAutomationScheduler
{
    public class SendMailForm
    {
        #region Private variablrs
        private string[] receipientEmailIDs;
        private string ccEmailID;
        private string bccEmailID;
        private string filePath = string.Empty;
        private string deliveryStatus;
        private OperationEnum operation;
        private string innerException;
        List<Entities.CustomerEmail> customerEmailsNew = new List<Entities.CustomerEmail>();
        #endregion

        #region public properties
        public string CCEmailID
        {
            set
            {
                this.ccEmailID = value;
            }
            get
            {
                return this.ccEmailID;
            }
        }

        public string BCCEmailID
        {
            set
            {
                this.bccEmailID = value;
            }
            get
            {
                return this.bccEmailID;
            }
        }

        public string DeliveryStatus
        {
            set
            {
                this.deliveryStatus = value;
            }
            get
            {
                return this.deliveryStatus;
            }
        }
        public string InnerException
        {
            set
            {
                this.innerException = value;
            }
            get
            {
                return this.innerException;
            }
        }

        #endregion

        #region Constructors

        public SendMailForm()
        {
           
        }

        #endregion Constructors

        public void ResolveCodesmellIssue()
        {
            if (this.operation == OperationEnum.Create)
            {

            }
        }

        public void SendMail(string filepath, int customerId, int divisionId, string fileName, ReportNameEnum reportName)
        {
            string strLogFileName = "C:\\tcis\\" + " ReportEmailFailedLog" + " .txt";

            StringBuilder sb = new StringBuilder();
           

            //if (File.Exists(strLogFileName))
            //{
            //    File.Delete(strLogFileName);
            //}


            bool IsEmailSendingStatus = true;
            try
            {         
                //Added by Umesh for testing purpose
                //this.filePath = "E:\\Tender-Care\\TCIS-Dev\\Other documents\\TCIS Info.txt";

                this.filePath = filepath;

                // Get mail server
                string mailServer = SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(SystemSettingsEnum_.EmailMailServer), false);

                // Get from eamil address
                string fromAddress = SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(SystemSettingsEnum_.EmailFromAddress), false);

                // Get username
                string username = SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(SystemSettingsEnum_.EmailUserName), false);

                string password = SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(SystemSettingsEnum_.EmailPassword), false);
                string emailIDs = string.Empty;

                // Get email ids to send email
                //emailIDs = this.GetToEmailIDs();

                //Umesh - To Mail ids

                List<Entities.CustomerEmail> customerEmails =  new List<Entities.CustomerEmail>();
                customerEmails = Customer.CustomerEmailSelect(customerId, 1);
               
                //Umesh : 17 April 2023
                // Need to get the specific contacts enabled for selected customer and cost center

                string specificEmailIdsFor = GetCustomerEmailsForSelectedCustomerAndDivisionFromReportEnabledCustomerContactWise(customerId, divisionId, reportName);

                //"rpena@21cchicago.com"
                //Added by Umesh 

                if (reportName == ReportNameEnum.CartTracking)
                {
                    //Added by Umesh on 18/04/2023
                    emailIDs = specificEmailIdsFor;
                }
                else
                {
                    string tempStringEmails = string.Empty;
                    foreach (var item in customerEmails)
                    {
                        if (tempStringEmails != "")
                        {
                            tempStringEmails = tempStringEmails + ',' + item.EmailID;
                        }
                        else
                        {
                            tempStringEmails = item.EmailID;
                        }

                    }
                    emailIDs = tempStringEmails;
                    //emailIDs = "umesh.waghmare@clariontech.com";
                }
                

             
                
                //Umesh - not adding any mail ids for cc,bcc
                string ccEmailIDs = string.Empty;
                string bccEmailIDs = string.Empty;
                //this.BCCEmailID = "umesh.waghmare@clariontech.com";
                //string ccEmailIDs = "umesh.waghmare@clariontech.com";
                //this.CCEmailID = "umesh.waghmare@clariontech.com";

                // Get BCC email ids
                //string bccEmailIDs = this.GetBCCEmailIDs();
                
                //Added by Ravi K on 1th Feb 2013 to insert and show CC Recipient in the Email Log
                //this.BCCEmailID = bccEmailIDs;
               
                // Get CC email ids
               

                //Added by Ravi K on 31st Jan 2013 to insert and show CC Recipient in the Email Log
                

                //if (string.IsNullOrEmpty(emailIDs))
                //{
                //    //emailIDs = this.GetCCEmailIDs();
                //    //commented by Umesh
                //    //emailIDs = "umesh.waghmare@clariontech.com";
                //    string[] recID = emailIDs.Split(',');
                //    this.receipientEmailIDs = new string[recID.Length];
                //    int i = 0;
                //    foreach (string strID in recID)
                //    {
                //        this.receipientEmailIDs[i] = Convert.ToString(strID);
                //        i++;
                //    }
                //}

               


                // Get BCC email ids
                bccEmailIDs = this.GetBCCEmailIDs();

                //Added by Ravi K on 1th Feb 2013 to insert and show CC Recipient in the Email Log
                this.BCCEmailID = bccEmailIDs;

                // Get CC email ids
                ccEmailIDs = this.GetCCEmailIDs();

                //Added by Ravi K on 31st Jan 2013 to insert and show CC Recipient in the Email Log
                this.CCEmailID = ccEmailIDs;


                if (!string.IsNullOrEmpty(emailIDs))
                {
                    //emailIDs = this.GetCCEmailIDs();
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }
                }

                if (!string.IsNullOrEmpty(emailIDs))
                {
                    // Perform mail settings
                    string toAddress = emailIDs; //"richard.spielman@tendercarelaundry.com"
                    string ccAddress = ccEmailIDs; //""
                    string bccAddress = bccEmailIDs; //"theresa.cederoth@tendercarelaundry.com,umesh.waghmare121@gmail.com,spielman.richard1@gmail.com"

                    System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                    string displayName = SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(SystemSettingsEnum_.EmailDisplayNameProductionCartTracking), false);

                    //displayName = "Tender Care Cart Tracking";
                    //displayName = "Tender Care CTR";

                    if (!string.IsNullOrEmpty(displayName))
                    {
                        if (!string.IsNullOrEmpty(fromAddress))
                        {
                            if (!string.IsNullOrEmpty(username))
                            {
                                System.Net.Mail.MailAddress FromEmail =
                                    new System.Net.Mail.MailAddress(fromAddress.Trim(), displayName);
                                message.From = FromEmail;

                                if (emailIDs != bccEmailIDs)
                                {
                                    message.To.Add(toAddress);
                                }
                                else
                                {                        
                                    message.To.Add(bccAddress);
                                }

                                if (!string.IsNullOrEmpty(ccAddress))
                                {
                                    message.CC.Add(ccAddress.Trim());
                                }

                                if (!string.IsNullOrEmpty(bccAddress))
                                {
                                    //message.Headers.Add("UndisclosedRecipients", bccEmailIDs.Trim());
                                    message.Bcc.Add(bccAddress.Trim());
                                }
                                // 

                                //message.Subject = "Subject - The LaSalle Chicago 3-Rooms 00:00 06/27 PU-183336";
                                message.Subject = "TCL Cart Tracking - " + fileName;
                                
                                System.Net.Mail.Attachment attachment;

                                attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                message.Attachments.Add(attachment);

                                string port = SystemSettings.SystemSettingsSelectValue(
                                    Convert.ToString(SystemSettingsEnum_.EmailPort), false);

                                if (!string.IsNullOrEmpty(port))
                                {
                                    if (!string.IsNullOrEmpty(mailServer))
                                    {
                                        System.Net.Mail.SmtpClient smtpClient =
                                            new System.Net.Mail.SmtpClient(mailServer, Convert.ToInt32(port));

                                        int enalbeSsl = Convert.ToInt32(
                                            SystemSettings.SystemSettingsSelectValue(
                                            Convert.ToString(SystemSettingsEnum_.EmailConnectionType)
                                            , false));

                                        if (enalbeSsl == 0)
                                        {
                                            smtpClient.EnableSsl = true;
                                        }
                                        else
                                        {
                                            smtpClient.EnableSsl = false;
                                        }

                                        smtpClient.UseDefaultCredentials = true;
                                        smtpClient.Credentials = new System.Net.NetworkCredential(
                                            username.Trim(), password.Trim());

                                        try
                                        {

                                            if (IsEmailSendingStatus)
                                            {
                                                smtpClient.Send(message);
                                                DeliveryStatus = "Delivered";
                                                this.operation = OperationEnum.EmailSent;
                                            }
                                            else
                                            {
                                                DeliveryStatus = "Cancelled";
                                                this.operation = OperationEnum.Cancelled;
                                            }
                                        }
                                        catch (SmtpFailedRecipientsException smtpex)
                                        {
                                            sb.Append(smtpex.Message);
                                            File.AppendAllText(strLogFileName, Convert.ToString(sb));
                                            //MessageBox.Show(smtpex.Message);
                                            
                                            this.operation = OperationEnum.SendingFailed;
                                        }                                        
                                    }
                                    else
                                    {
                                        sb.Append("Please specify outgoing email " +
                                            "server in System -> Settings.");
                                        File.AppendAllText(strLogFileName, Convert.ToString(sb));
                                        //MessageBox.Show("Please specify outgoing email " +
                                        //    "server in System -> Settings.");
                                    }
                                    //LogEmail(DeliveryStatus, message.Subject,message.To,message.From);
                                }
                                else
                                {
                                    sb.Append("Please specify outgoing email " +
                                        "server port number in System -> Settings.");
                                    File.AppendAllText(strLogFileName, Convert.ToString(sb));

                                    //MessageBox.Show("Please specify outgoing email " +
                                    //    "server port number in System -> Settings.");
                                }
                            }
                            else
                            {
                                sb.Append("Please specify UserName in System -> Settings.");
                                File.AppendAllText(strLogFileName, Convert.ToString(sb));

                                //MessageBox.Show("Please specify UserName in System -> Settings.");
                            }
                        }
                        else
                        {
                            sb.Append("Please specify from email id in System -> Settings.");
                            File.AppendAllText(strLogFileName, Convert.ToString(sb));

                            //MessageBox.Show("Please specify from email id in System -> Settings.");
                        }
                    }
                    else
                    {
                        sb.Append("Please specify display name in System -> Settings.");
                        File.AppendAllText(strLogFileName, Convert.ToString(sb));
                        //MessageBox.Show("Please specify display name in System -> Settings.");
                    }
                }
                else
                {
                    sb.Append("Please select email id.");
                    File.AppendAllText(strLogFileName, Convert.ToString(sb));
                    //MessageBox.Show("Please select email id.");
                }

                CTRLogEmail(customerId);
            }
            catch (SmtpException ex)
            {
                if (ex.ToString().Contains("The operation has timed out."))
                {
                    sb.Append("Can not send email using the port " +
                        "mentioned in System -> Settings.");
                    File.AppendAllText(strLogFileName, Convert.ToString(sb));
                    //MessageBox.Show("Can not send email using the port " +
                    //    "mentioned in System -> Settings.");
                }
                else if (ex.ToString().Contains("The SMTP server requires a secure connection " +
                    "or the client was not authenticated"))
                {
                    sb.Append("The SMTP server requires a secure " +
                        "connection or the client was not authenticated. " +
                        "Please check settings in System -> Settings.");
                    File.AppendAllText(strLogFileName, Convert.ToString(sb));

                    //MessageBox.Show("The SMTP server requires a secure " +
                    //    "connection or the client was not authenticated. " +
                    //    "Please check settings in System -> Settings.");
                }
                else if (ex.ToString().Contains("Server does not support secure connections"))
                {
                    sb.Append("The SMTP server does not supports a secure connection. " +
                                           "Please check settings in System -> Settings.");
                    File.AppendAllText(strLogFileName, Convert.ToString(sb));

                    //MessageBox.Show("The SMTP server does not supports a secure connection. " +
                    //                       "Please check settings in System -> Settings.");
                }
                else
                {
                    sb.Append("Email needs authentication. Please confrim username " +
                        "and password in System -> Settings.");
                    File.AppendAllText(strLogFileName, Convert.ToString(sb));

                    //MessageBox.Show("Email needs authentication. Please confrim username " +
                    //    "and password in System -> Settings.");
                }
                DeliveryStatus = "Failed";
                InnerException = "SMTP Failure:" + ex.InnerException.ToString();
                // log entry to email log
                this.operation = OperationEnum.SendingFailed;
            }
            catch (Exception ex)
            {                
                // log entry to email log
                DeliveryStatus = "Failed";
                InnerException = "General:" + ex.InnerException.ToString();
                this.operation = OperationEnum.SendingFailed;              
            }
        }

        public void CTRLogEmail(int customerId)
        {
            foreach (string emailID in this.receipientEmailIDs)
            {
                if (!string.IsNullOrEmpty(emailID))
                {

                        Entities.EmailLog objEmailLog = new Entities.EmailLog();
                        objEmailLog.CustomerID = customerId;
                        objEmailLog.ManifestNumber = "";
                        objEmailLog.DeliveryDateTime = Convert.ToDateTime(DateTime.Now.ToString());
                        objEmailLog.ManifestAmPm = "AM";
                        objEmailLog.LoadedCarts = 0;
                        objEmailLog.EmptyCarts = 0;
                        objEmailLog.WeighmasterID = 0;
                        objEmailLog.DriverID = 0;
                        objEmailLog.CreatedBy = 1;
                        objEmailLog.CreatedDate = Convert.ToDateTime(
                            DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
                        objEmailLog.ReceipientEmail = emailID;
                        objEmailLog.CCEmailID = ccEmailID;
                        objEmailLog.BCCEmailID = BCCEmailID;
                        objEmailLog.EmailSentScreen = "CTR";
                        objEmailLog.EmailSentBy = 1;
                        objEmailLog.ModifiedBy = 1;

                        objEmailLog.DeliveryStatus = DeliveryStatus;
                        if (InnerException == null)
                        {
                            objEmailLog.EmailFailureReason = "";
                        }
                        else
                        {
                            objEmailLog.EmailFailureReason = InnerException;

                        }

                        objEmailLog.EmailCount =1;
                        // Log in to email log
                        CTREmailLogInsert(objEmailLog);
                    
                }
            }
        }


        public static void CTREmailLogInsert(Entities.EmailLog objEmailLog)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CTREmailLogInsert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = objEmailLog.CustomerID;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = objEmailLog.ManifestNumber;
                cmd.Parameters.Add("@DeliveryDateTime", SqlDbType.VarChar).Value = objEmailLog.DeliveryDateTime;
                cmd.Parameters.Add("@ManifestAmPm", SqlDbType.VarChar).Value = objEmailLog.ManifestAmPm;
                cmd.Parameters.Add("@LoadedCarts", SqlDbType.VarChar).Value = objEmailLog.LoadedCarts;
                cmd.Parameters.Add("@EmptyCarts", SqlDbType.VarChar).Value = objEmailLog.EmptyCarts;
                cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = objEmailLog.WeighmasterID;
                cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = objEmailLog.DriverID;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.VarChar).Value = objEmailLog.CreatedBy;
                cmd.Parameters.Add("@CreatedDate", SqlDbType.VarChar).Value = objEmailLog.CreatedDate;
                cmd.Parameters.Add("@ReceipientEmail", SqlDbType.VarChar).Value = objEmailLog.ReceipientEmail;
                cmd.Parameters.Add("@CCEmailID", SqlDbType.VarChar).Value = objEmailLog.CCEmailID;
                cmd.Parameters.Add("@BCCEmailID", SqlDbType.VarChar).Value = objEmailLog.BCCEmailID;
                cmd.Parameters.Add("@EmailCount", SqlDbType.VarChar).Value = objEmailLog.EmailCount;
                cmd.Parameters.Add("@EmailSentScreen", SqlDbType.VarChar).Value = objEmailLog.EmailSentScreen;
                cmd.Parameters.Add("@EmailSentBy", SqlDbType.VarChar).Value = objEmailLog.EmailSentBy;
                cmd.Parameters.Add("@DeliveryStatus", SqlDbType.VarChar).Value = objEmailLog.DeliveryStatus;
                cmd.Parameters.Add("@EmailFailureReason", SqlDbType.VarChar).Value = objEmailLog.EmailFailureReason;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }

        internal static void UpdateTinyWtNetWt(string OCN)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateTinyWtNetWt", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = OCN;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        private void LogEmail(string DeliveryStatus, string p, MailAddressCollection mailAddressCollection, MailAddress mailAddress)
        {
            //MessageBox.Show("Log - Mail sent " + DeliveryStatus + p + mailAddressCollection.ToString() + mailAddress.ToString());
            
        }

        /// <summary>
        /// Function email ids for bcc field
        /// Created By  : Suvarna S.    Date : 29-Feb-2012
        /// Modified By : Ravi          Date : 27th & 28th Feb 2013
        /// Mod Reason  : Added a operation enum to capture the operation mode
        ///               for displaying the email status on the basis of progress in the process.
        /// </summary>
        /// <returns>string</returns>
        private string GetBCCEmailIDs()
        {
            string bccEmailIDs = string.Empty;
            string bccEmailID1 = string.Empty;
            string bccEmailID2 = string.Empty;
            string bccEmailID3 = string.Empty;
            string bccEmailID4 = string.Empty;
            string bccEmailID5 = string.Empty;



                bccEmailID1 = SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(SystemSettingsEnum_.BccRecipient1Production), false);
                bccEmailID2 = SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(SystemSettingsEnum_.BccRecipient2Production), false);
                bccEmailID3 = SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(SystemSettingsEnum_.BccRecipient3Production), false);
                bccEmailID4 = SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(SystemSettingsEnum_.BccRecipient4Production), false);
                bccEmailID5 = SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(SystemSettingsEnum_.BccRecipient5Production), false);

                if (!string.IsNullOrEmpty(bccEmailID1))
                {
                    bccEmailIDs =  bccEmailID1;
                }
                if (!string.IsNullOrEmpty(bccEmailID2))
                {
                    if (!string.IsNullOrEmpty(bccEmailIDs))
                    {
                        bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
                    }
                    else
                    {
                        bccEmailIDs = bccEmailID2; 
                    }

                }
                if (!string.IsNullOrEmpty(bccEmailID3))
                {
                    if (!string.IsNullOrEmpty(bccEmailIDs))
                    {
                        bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
                    }
                    else
                    {
                        bccEmailIDs = bccEmailID3;
                    }
                   
                }
                if (!string.IsNullOrEmpty(bccEmailID4))
                {
                    if (!string.IsNullOrEmpty(bccEmailIDs))
                    {
                        bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
                    }
                    else
                    {
                        bccEmailIDs = bccEmailID4;
                    }
                }
                if (!string.IsNullOrEmpty(bccEmailID5))
                {
                    if (!string.IsNullOrEmpty(bccEmailIDs))
                    {
                        bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
                    }
                    else
                    {
                        bccEmailIDs = bccEmailID5;
                    }
                }
                return bccEmailIDs;
        }

        private string GetCCEmailIDs()
        {
            string ccEmailIDs = string.Empty;
            string ccEmailID1 = string.Empty;
            string ccEmailID2 = string.Empty;
            string ccEmailID3 = string.Empty;
            string ccEmailID4 = string.Empty;
            string ccEmailID5 = string.Empty;



            ccEmailID1 = SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(SystemSettingsEnum_.UniversalEmailRecipient1Production), false);
            ccEmailID2 = SystemSettings.SystemSettingsSelectValue(
             Convert.ToString(SystemSettingsEnum_.UniversalEmailRecipient2Production), false);
            ccEmailID3 = SystemSettings.SystemSettingsSelectValue(
             Convert.ToString(SystemSettingsEnum_.UniversalEmailRecipient3Production), false);
            ccEmailID4 = SystemSettings.SystemSettingsSelectValue(
             Convert.ToString(SystemSettingsEnum_.UniversalEmailRecipient4Production), false);
            ccEmailID5 = SystemSettings.SystemSettingsSelectValue(
             Convert.ToString(SystemSettingsEnum_.UniversalEmailRecipient5Production), false);

            if (!string.IsNullOrEmpty(ccEmailID1))
            {
                ccEmailIDs =  ccEmailID1;
            }
            if (!string.IsNullOrEmpty(ccEmailID2))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID2;
                }
                else
                {
                    ccEmailIDs = ccEmailID2;
                }

            }
            if (!string.IsNullOrEmpty(ccEmailID3))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID3;
                }
                else
                {
                    ccEmailIDs = ccEmailID3;
                }
            }
            if (!string.IsNullOrEmpty(ccEmailID4))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID4;
                }
                else
                {
                    ccEmailIDs = ccEmailID4;
                }

            }
            if (!string.IsNullOrEmpty(ccEmailID5))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
                }
                else
                {
                    ccEmailIDs = ccEmailID5;
                }
                
            }
            return ccEmailIDs;
        }

        private void LogEmail(string a, string b, string c, string d)
        {

            MessageBox.Show("Log - Mail sent "+ a + b+c +d);
            //string InitialCatalog = "Initial Catalog=" + ConfigurationManager.AppSettings["InitialCatalog"];
            //string DataSource = "Data Source=" + ConfigurationManager.AppSettings["DataSource"];
            //string UserID = "User ID=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
            //string Password = "Password=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));

            //string ClientConnectionString = DataSource + ";" + InitialCatalog + ";" + UserID + ";" + Password;
            //SqlConnection con = new SqlConnection(ClientConnectionString);
            //using (SqlCommand cmd = new SqlCommand("RptCartHistorySelectNew05Dec", con))
            //{
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = dateTime1;
            //    cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = dateTime2;
            //    cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = p;
               

            //}


            //foreach (string emailID in this.receipientEmailIDs)
            //{
            //    if (!string.IsNullOrEmpty(emailID))
            //    {

            //        if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
            //        {
            //            Entities.PickupEmailLog objPickupEmailLog = new Entities.PickupEmailLog();
            //            objPickupEmailLog.CustomerID = this.customerID;
            //            objPickupEmailLog.IncomingSoilNumber = this.isPickupNumber;
            //            objPickupEmailLog.DateTimeProcessed = this.PickUpDate;
            //            objPickupEmailLog.PickupDateTime = Convert.ToDateTime(this.PickUpDateTime.ToString("yyyy/MM/dd H:mm:ss"));
            //            objPickupEmailLog.PickupTime = this.PickUpTime;
            //            objPickupEmailLog.WeighmasterID = this.weighmasterID;
            //            objPickupEmailLog.DriverID = this.driverID;
            //            objPickupEmailLog.CreatedBy = TenderCareInformationSystemForm.UserID;
            //            objPickupEmailLog.CreatedDate = Convert.ToDateTime(
            //                DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
            //            objPickupEmailLog.ReceipientEmail = emailID;
            //            objPickupEmailLog.CCEmailID = ccEmailID;
            //            objPickupEmailLog.BCCEmailID = BCCEmailID;
            //            objPickupEmailLog.EmailSentScreen = emailSentScreen;
            //            objPickupEmailLog.EmailSentBy = TenderCareInformationSystemForm.UserID;
            //            objPickupEmailLog.ModifiedBy = TenderCareInformationSystemForm.UserID;

            //            objPickupEmailLog.DeliveryStatus = DeliveryStatus;
            //            objPickupEmailLog.EmailFailureReason = InnerException;

            //            DataTable dtEmailCount = BL.PickUpEmailLog.PickupEmailLogSelectSinglePickUpAndEmailReceipient(
            //                this.ISPickupNumber, emailID);
            //            objPickupEmailLog.EmailCount = dtEmailCount.Rows.Count + 1;
            //            // Log in to email log
            //            BL.PickUpEmailLog.PickupEmailLogInsert(objPickupEmailLog);
            //        }
            //        else
            //        {
            //            Entities.EmailLog objEmailLog = new Entities.EmailLog();
            //            objEmailLog.CustomerID = this.customerID;
            //            objEmailLog.ManifestNumber = this.dMNumber;
            //            objEmailLog.DeliveryDateTime = this.deliveryDateTime;
            //            objEmailLog.ManifestAmPm = this.amPm;
            //            objEmailLog.LoadedCarts = this.loadedCarts;
            //            objEmailLog.EmptyCarts = this.emptyCarts;
            //            objEmailLog.WeighmasterID = this.weighmasterID;
            //            objEmailLog.DriverID = this.driverID;
            //            objEmailLog.CreatedBy = TenderCareInformationSystemForm.UserID;
            //            objEmailLog.CreatedDate = Convert.ToDateTime(
            //                DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
            //            objEmailLog.ReceipientEmail = emailID;
            //            objEmailLog.CCEmailID = ccEmailID;
            //            objEmailLog.BCCEmailID = BCCEmailID;
            //            objEmailLog.EmailSentScreen = emailSentScreen;
            //            objEmailLog.EmailSentBy = TenderCareInformationSystemForm.UserID;
            //            objEmailLog.ModifiedBy = TenderCareInformationSystemForm.UserID;

            //            objEmailLog.DeliveryStatus = DeliveryStatus;
            //            objEmailLog.EmailFailureReason = InnerException;

            //            DataTable dtEmailCount = BL.EmailLog.EmailLogSelectSingleManifestAndEmailReceipient(
            //                this.dMNumber, emailID);
            //            objEmailLog.EmailCount = dtEmailCount.Rows.Count + 1;
            //            // Log in to email log
            //            BL.EmailLog.EmailLogInsert(objEmailLog);
            //        }
            //    }
            //}
        }

        private string GetCustomerEmailsForSelectedCustomerAndDivisionFromReportEnabledCustomerContactWise(int customerId, int custDivId, ReportNameEnum reportNameEnum)
        {
            //List<Entities.CustomerEmail> customerEmailsNew = new List<Entities.CustomerEmail>();

            //Added by Umesh for testing
            custDivId = 1;
            string emailIds = string.Empty;

            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetReportEnabledCustomerAndDivisionWiseForCTR", con))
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


                emailIds = emailIds + dr["EmailId"].ToString() + ",";
            }
            if (emailIds.Length > 1)
            {
                emailIds = emailIds.Remove(emailIds.Length - 1);
            }
            return emailIds;
        }

        //private string GetToEmailIds()
        //{
        //    if (!string.IsNullOrEmpty(BCCEmailID))
        //    {
        //        string emailIDs = string.Empty;
        //        emailIDs = this.BCCEmailID;
        //        string[] recID = emailIDs.Split(',');
        //        this.receipientEmailIDs = new string[recID.Length];
        //        //int i = 0;
        //        foreach (string strID in recID)
        //        {
        //            this.receipientEmailIDs[i] = Convert.ToString(strID);
        //            i++;
        //        }
        //    }
        //}


        //private string GetToEmailIDs()
        //{
        //    string emailIDs = string.Empty;
        //    //this.receipientEmailIDs = new string[this.dgvDivisions.Rows.Count];

        //    //int i = 0;
        //    ////to Check if the Report is to be emailed to Customer.
        //    //if (CheckReportEmailingStatus())
        //    //{
        //    //    foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
        //    //    {
        //    //        if (dgvRow.Cells[0].Value != null)
        //    //        {
        //    //            if (Convert.ToBoolean(dgvRow.Cells[0].Value.ToString()))
        //    //            {
        //    //                if (string.IsNullOrEmpty(emailIDs))
        //    //                {
        //    //                    //if (dgvRow.Cells[1].Value == "CC Email")
        //    //                    //{
        //    //                    if (!(CheckEmailforBCC_CC(dgvRow.Cells["txtEmailID"].Value.ToString())))
        //    //                    {
        //    //                        emailIDs = Convert.ToString(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value);

        //    //                        this.receipientEmailIDs[i] = Convert.ToString(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value);
        //    //                    }
        //    //                    //}

        //    //                }
        //    //                else
        //    //                {
        //    //                    if (!(CheckEmailforBCC_CC(dgvRow.Cells["txtEmailID"].Value.ToString())))
        //    //                    {
        //    //                        if (!((dgvRow.Cells["txtEmailID"].Value == "BCC Email") || (dgvRow.Cells["txtEmailID"].Value == "CC Email")))
        //    //                        {
        //    //                            emailIDs = emailIDs + "," +
        //    //                                Convert.ToString(dgvRow.Cells["txtEmailID"].Value);
        //    //                            this.receipientEmailIDs[i] = Convert.ToString(dgvRow.Cells["txtEmailID"].Value);

        //    //                            //if (this.operation == OperationEnum.SendEmail)
        //    //                            //{
        //    //                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //    //                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //    //                            //}
        //    //                        }
        //    //                    }
        //    //                }
        //    //            }
        //    //            //else
        //    //            //{
        //    //            //    if ((dgvRow.Cells[1].Value == "CC Email") && (String.IsNullOrEmpty(emailIDs)))
        //    //            //    {
        //    //            //        emailIDs = Convert.ToString(this.dgvDivisions.Rows[i + 1].Cells["txtEmailID"].Value);

        //    //            //        this.receipientEmailIDs[i] = Convert.ToString(this.dgvDivisions.Rows[i + 1].Cells["txtEmailID"].Value);
        //    //            //    }
        //    //            //}
        //    //            //changed by Ravi K on 21st Nov 2013 to change the Status Column Value to Sending irrespective of 
        //    //            //of the selected emailid's.
        //    //            if (this.operation == OperationEnum.SendEmail)
        //    //            {
        //    //                this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //    //                this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //    //                //dgvRow.Cells["txtEmailStatus"].Value = "Sending";
        //    //            }
        //    //            i++;
        //    //        }
        //    //    }
        //    //}
        //    //else
        //    //{
        //    //    if (!string.IsNullOrEmpty(BCCEmailID))
        //    //    {
        //    //        //string emailIDs = string.Empty;
        //    //        emailIDs = this.BCCEmailID;
        //    //        string[] recID = emailIDs.Split(',');
        //    //        this.receipientEmailIDs = new string[recID.Length];
        //    //        //int i = 0;
        //    //        foreach (string strID in recID)
        //    //        {
        //    //            this.receipientEmailIDs[i] = Convert.ToString(strID);
        //    //            i++;
        //    //        }
        //    //    }
        //    //}
        //    return emailIDs;
        //}
        ///// <summary>
        ///// Function email ids for cc field
        ///// Created By  : Suvarna S.    Date : 13-Jan-2012
        ///// Modified By : Ravi          Date : 27th & 28th Feb 2013
        ///// Mod Reason  : Added a operation enum to capture the operation mode
        /////               for displaying the email status on the basis of progress in the process.
        ///// </summary>
        ///// <returns>string</returns>
        //private string GetCCEmailIDs()
        //{
        //    int i = 0;

        //    //i = this.dgvDivisions.Rows.Count;

        //    string ccEmailIDs = string.Empty;

        //    string ccEmailID1 = SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(SystemSettingsEnum.UniversalEmailRecipient1), false);
        //    string ccEmailID2 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.UniversalEmailRecipient2), false);
        //    string ccEmailID3 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.UniversalEmailRecipient3), false);
        //    string ccEmailID4 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.UniversalEmailRecipient4), false);
        //    string ccEmailID5 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.UniversalEmailRecipient5), false);

        //    // Append all CC email ids in one string with comma seperated
        //    if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent)
        //        || (this.operation == OperationEnum.SendingFailed)))
        //    {
        //        if (!string.IsNullOrEmpty(ccEmailID1))
        //        {
        //            ccEmailIDs = ccEmailID1;

        //            //this.dgvDivisions.Rows.Add();
        //            //this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //            //this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

        //            //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //            //{
        //            //    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //            //    //if the Email was already sent.
        //            //    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            //    }
        //            //    else
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //            //    }
        //            //}
        //        }
        //        i++;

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

        //            //this.dgvDivisions.Rows.Add();
        //            //this.dgvDivisions.Rows[i].
        //            //    Cells["chkChecked"].Value = true;
        //            //this.dgvDivisions.Rows[i].
        //            //    Cells["txtEmailID"].Value = ccEmailID2.ToString();

        //            //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //            //{
        //            //    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //            //    //if the Email was already sent.
        //            //    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            //    }
        //            //    else
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //            //    }
        //            //}
        //        }
        //        i++;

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

        //            //this.dgvDivisions.Rows.Add();
        //            //this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //            //this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();

        //            //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //            //{
        //            //    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //            //    //if the Email was already sent.
        //            //    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            //    }
        //            //    else
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //            //    }
        //            //}
        //        }
        //        i++;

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

        //            //this.dgvDivisions.Rows.Add();
        //            //this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //            //this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();

        //            //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //            //{
        //            //    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //            //    //if the Email was already sent.
        //            //    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            //    }
        //            //    else
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //            //    }
        //            //}
        //        }
        //        i++;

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

        //            //this.dgvDivisions.Rows.Add();
        //            //this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //            //this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

        //            //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
        //            //{
        //            //    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //            //    //if the Email was already sent.
        //            //    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            //    }
        //            //    else
        //            //    {
        //            //        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //            //    }
        //            //}
        //        }
        //        i++;
        //    }
        //    else if (this.operation == OperationEnum.SendEmail)
        //    {
        //        if (this.dgvDivisions.Rows.Count <= 0)
        //        {
        //            //AddCCRowHeader();

        //            if (!string.IsNullOrEmpty(ccEmailID1))
        //            {
        //                ccEmailIDs = ccEmailID1;

        //                //this.dgvDivisions.Rows.Add();
        //                //this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //                //this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

        //                //if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //                //{
        //                //    //if (!(this.operation == OperationEnum.SendEmail))
        //                //    //{
        //                //    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                //    //    i++;
        //                //    //}
        //                //    //else
        //                //    //{
        //                //    //
        //                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                //    //    i--;
        //                //    //}
        //                //}
        //            }
        //            i++;


        //            if (!string.IsNullOrEmpty(ccEmailID2))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID2;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID2;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[i].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[i].
        //                    Cells["txtEmailID"].Value = ccEmailID2.ToString();

        //                if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //    i++;
        //                    //}
        //                    //else
        //                    //{
        //                    //    
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                    //}
        //                }
        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID3))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID3;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID3;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();

        //                if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //    i++;
        //                    //}
        //                    //else
        //                    //{
        //                    //    
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                    //}
        //                }
        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID4))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID4;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID4;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();

        //                if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //    i++;
        //                    //}
        //                    //else
        //                    //{
        //                    //    
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                    //}
        //                }
        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID5))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID5;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

        //                if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //    i++;
        //                    //}
        //                    //else
        //                    //{
        //                    //    
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
        //                    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                    // }
        //                }
        //            }
        //            i++;
        //        }
        //        else
        //        {
        //            //written by Ravi K on 21st Nov 2013 to pickup only the BCC Email List that are
        //            //checked.
        //            foreach (DataGridViewRow dgvBCCRow in this.dgvDivisions.Rows)
        //            {
        //                if (Convert.ToBoolean(dgvBCCRow.Cells[0].Value))
        //                {
        //                    //Modified by Ravi K on 24th Nov 2013 as the BCC Email Id's are being picked for CC Email Id's.
        //                    //To allow the program to pickup only the CC emailId's an additional for loop along with
        //                    //and if condition to validate the value as per the current row position of the grid.
        //                    //start
        //                    for (; i > 0; i--)
        //                    {
        //                        if (this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].Value == "CC Email")
        //                        {
        //                            return ccEmailIDs;
        //                        }
        //                        else
        //                        {
        //                            int dgvRow = this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].RowIndex;

        //                            if (!string.IsNullOrEmpty(ccEmailIDs))
        //                            {
        //                                ccEmailIDs = ccEmailIDs + "," + this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value;
        //                                //dgvBCCRow.Cells[1].Value;
        //                            }
        //                            else
        //                            {
        //                                ccEmailIDs = Convert.ToString(this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value);
        //                            }
        //                        }
        //                    }
        //                    //End
        //                }
        //            }
        //        }

        //    }
        //    else if (this.operation == OperationEnum.EmailSent)
        //    {
        //        //if (this.dgvDivisions.Rows.Count == 0)
        //        //{
        //            if (!string.IsNullOrEmpty(ccEmailID1))
        //            {
        //                ccEmailIDs = ccEmailID1;

        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID2))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID2;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID2;
        //                }
                      
        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID3))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID3;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID3;
        //                }

        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID4))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID4;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID4;
        //                }

        //            }
        //            i++;

        //            if (!string.IsNullOrEmpty(ccEmailID5))
        //            {
        //                if (!string.IsNullOrEmpty(ccEmailIDs))
        //                {
        //                    ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
        //                }
        //                else
        //                {
        //                    ccEmailIDs = ccEmailID5;
        //                }
                      
        //            }
        //            i++;
        //        //}
        //        else
        //        {

        //        }
        //    }
        //    else if (this.operation == OperationEnum.SendingFailed)
        //    {
        //        if (!string.IsNullOrEmpty(ccEmailID1))
        //        {
        //            ccEmailIDs = ccEmailID1;
                   
        //        }
        //        i++;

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
        //        i++;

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
        //        i++;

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
        //        i++;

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
        //        i++;
        //    }
        //    return ccEmailIDs;
        //}

        ///// <summary>
        ///// Function email ids for bcc field
        ///// Created By  : Suvarna S.    Date : 29-Feb-2012
        ///// Modified By : Ravi          Date : 27th & 28th Feb 2013
        ///// Mod Reason  : Added a operation enum to capture the operation mode
        /////               for displaying the email status on the basis of progress in the process.
        ///// </summary>
        ///// <returns>string</returns>
        //private string GetBCCEmailIDs()
        //{
        //    int dgvRowCount = this.dgvDivisions.Rows.Count;
        //    string bccEmailIDs = string.Empty;

        //    string bccEmailID1 = SystemSettings.SystemSettingsSelectValue(
        //            Convert.ToString(SystemSettingsEnum.BccRecipient1), false);
        //    string bccEmailID2 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.BccRecipient2), false);
        //    string bccEmailID3 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.BccRecipient3), false);
        //    string bccEmailID4 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.BccRecipient4), false);
        //    string bccEmailID5 = SystemSettings.SystemSettingsSelectValue(
        //       Convert.ToString(SystemSettingsEnum.BccRecipient5), false);
        //    try
        //    {
        //        if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent)
        //            || (this.operation == OperationEnum.SendingFailed)))
        //        {
        //            // Append all CC email ids in one string with comma seperated
        //            if (!string.IsNullOrEmpty(bccEmailID1))
        //            {
        //                bccEmailIDs = bccEmailID1;

        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID2))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID2;
        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID3))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID3;
        //                }

        //                dgvRowCount++;
        //            }


        //            if (!string.IsNullOrEmpty(bccEmailID4))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID4;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = bccEmailID4.ToString();

        //                if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //                    //if the Email was already sent.
        //                    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //                    {
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                    }
        //                    else
        //                    {
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                    }
        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID5))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID5;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = bccEmailID5.ToString();
        //                //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
        //                //if the Email was already sent.
        //                if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //                {
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                }
        //                else
        //                {
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                }
        //                dgvRowCount++;
        //            }
        //        }
        //        else if (this.operation == OperationEnum.SendEmail)
        //        {
        //            // Append all CC email ids in one string with comma seperated
        //            if (this.dgvDivisions.Rows.Count == 0)
        //            {
        //                FillList();
        //                GetToEmailIDs();
        //                AddBCCRowHeader();
        //                if (!string.IsNullOrEmpty(bccEmailID1))
        //                {
        //                    bccEmailIDs = bccEmailID1;
        //                    dgvRowCount = this.dgvDivisions.Rows.Count;
        //                    int dgvRowIndex = this.dgvDivisions.CurrentRow.Index;
        //                    if (dgvRowCount == 0)
        //                    {
        //                        this.dgvDivisions.Rows.Add();
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value =
        //                            bccEmailID1.ToString();
        //                    }
        //                    if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                        //}
        //                    }
        //                    dgvRowCount--;
        //                }
        //                if (!string.IsNullOrEmpty(bccEmailID2))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID2;
        //                    }
        //                    if (dgvRowCount == 0)
        //                    {
        //                        this.dgvDivisions.Rows.Add();
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value =
        //                            bccEmailID2.ToString();
        //                    }
        //                    if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                        //}
        //                    }
        //                    dgvRowCount--;
        //                }
        //                if (!string.IsNullOrEmpty(bccEmailID3))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID3;
        //                    }
        //                    if (dgvRowCount == 0)
        //                    {
        //                        this.dgvDivisions.Rows.Add();
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["chkChecked"].Value = true;
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["txtEmailID"].Value = bccEmailID3.ToString();
        //                    }
        //                    if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                        //}
        //                    }
        //                    dgvRowCount--;
        //                }
        //                if (!string.IsNullOrEmpty(bccEmailID4))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID4;
        //                    }
        //                    if (dgvRowCount == 0)
        //                    {
        //                        this.dgvDivisions.Rows.Add();
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["chkChecked"].Value = true;
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["txtEmailID"].Value = bccEmailID4.ToString();
        //                    }

        //                    if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
        //                        this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                        //}
        //                    }
        //                    dgvRowCount--;
        //                }

        //                if (!string.IsNullOrEmpty(bccEmailID5))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID5;
        //                    }

        //                    if (dgvRowCount == 0)
        //                    {
        //                        this.dgvDivisions.Rows.Add();
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["chkChecked"].Value = true;
        //                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                            Cells["txtEmailID"].Value = bccEmailID5.ToString();
        //                    }
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //}
        //                    //else
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
        //                    this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //                    //}
        //                    dgvRowCount--;
        //                }
        //            }
        //            else
        //            {
        //                //written by Ravi K on 21st Nov 2013 to pickup only the BCC Email List that are
        //                //checked.
        //                foreach (DataGridViewRow dgvBCCRow in this.dgvDivisions.Rows)
        //                {
        //                    //int dgvBCCRowCount = dgvBCCRow.Index;
        //                    //for (; dgvBCCRowCount <= this.dgvDivisions.Rows.Count - dgvBCCRowCount; dgvBCCRowCount++)
        //                    //{
        //                    if (dgvBCCRow.Cells["txtEmailID"].Value == "BCC Email")
        //                    {
        //                        int dgvBccRowIndex = dgvBCCRow.Index;

        //                        for (; ((dgvBccRowIndex >= 0) && (dgvBccRowIndex <= this.dgvDivisions.Rows.Count)); dgvBccRowIndex++)
        //                        {
        //                            if (Convert.ToBoolean(this.dgvDivisions.Rows[dgvBccRowIndex].Cells[0].Value))
        //                            {

        //                                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                                {
        //                                    bccEmailIDs = bccEmailIDs + "," + this.dgvDivisions.Rows[dgvBccRowIndex]
        //                                        .Cells["txtEmailID"].Value;
        //                                }
        //                                else
        //                                {
        //                                    bccEmailIDs = Convert.ToString(this.dgvDivisions.Rows[dgvBccRowIndex].Cells["txtEmailID"].Value);
        //                                }

        //                            }
        //                            else if (this.dgvDivisions.Rows[dgvBccRowIndex].Cells["txtEmailID"].Value == "CC Email")
        //                            {
        //                                return bccEmailIDs;
        //                            }
        //                        }
        //                    }
        //                    //}
        //                }
        //            }

        //        }
        //        else if (this.operation == OperationEnum.EmailSent)
        //        {
        //            //Changed te location of this function call from
        //            //the if condition to outside as the emailId's are not being capture
        //            //while writing the email ID's to the log. by Ravi K on 28th Nov 2013.
        //            //GetToEmailIDs();

        //            if (this.dgvDivisions.Rows.Count == 0)
        //            {
        //                FillList();

        //                AddBCCRowHeader();

        //                if (!string.IsNullOrEmpty(bccEmailID1))
        //                {
        //                    bccEmailIDs = bccEmailID1;
        //                    dgvRowCount = this.dgvDivisions.Rows.Count;
        //                    this.dgvDivisions.Rows.Add();
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID1.ToString();

        //                    if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                        //}
        //                    }
        //                    dgvRowCount++;
        //                }

        //                if (!string.IsNullOrEmpty(bccEmailID2))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID2;
        //                    }
        //                    this.dgvDivisions.Rows.Add();
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID2.ToString();

        //                    if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                        //}
        //                    }
        //                    dgvRowCount++;
        //                }

        //                if (!string.IsNullOrEmpty(bccEmailID3))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID3;
        //                    }

        //                    this.dgvDivisions.Rows.Add();
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["chkChecked"].Value = true;
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["txtEmailID"].Value = bccEmailID3.ToString();

        //                    if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                        //}
        //                    }
        //                    dgvRowCount++;
        //                }

        //                if (!string.IsNullOrEmpty(bccEmailID4))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID4;
        //                    }

        //                    this.dgvDivisions.Rows.Add();
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["chkChecked"].Value = true;
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["txtEmailID"].Value = bccEmailID4.ToString();

        //                    if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                    {
        //                        //if (!(this.operation == OperationEnum.SendEmail))
        //                        //{
        //                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                        //}
        //                        //else
        //                        //{
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                        //}
        //                    }
        //                    dgvRowCount++;
        //                }

        //                if (!string.IsNullOrEmpty(bccEmailID5))
        //                {
        //                    if (!string.IsNullOrEmpty(bccEmailIDs))
        //                    {
        //                        bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
        //                    }
        //                    else
        //                    {
        //                        bccEmailIDs = bccEmailID5;
        //                    }

        //                    this.dgvDivisions.Rows.Add();
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["chkChecked"].Value = true;
        //                    this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                        Cells["txtEmailID"].Value = bccEmailID5.ToString();

        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
        //                    //}
        //                    //else
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                    //}
        //                    dgvRowCount++;
        //                }
        //            }
        //        }
        //        else if (this.operation == OperationEnum.SendingFailed)
        //        {
        //            FillList();

        //            GetToEmailIDs();

        //            AddBCCRowHeader();

        //            if (!string.IsNullOrEmpty(bccEmailID1))
        //            {
        //                bccEmailIDs = bccEmailID1;
        //                dgvRowCount = this.dgvDivisions.Rows.Count;
        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID1.ToString();

        //                if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                    //}
        //                    //else
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;

        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID2))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID2;
        //                }
        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID2.ToString();

        //                if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID3))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID3;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = bccEmailID3.ToString();

        //                if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                    //}
        //                    //else
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID4))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID4;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = bccEmailID4.ToString();

        //                if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
        //                {
        //                    //if (!(this.operation == OperationEnum.SendEmail))
        //                    //{
        //                    //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                    //}
        //                    //else
        //                    //{
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
        //                    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
        //                }
        //                dgvRowCount++;
        //            }

        //            if (!string.IsNullOrEmpty(bccEmailID5))
        //            {
        //                if (!string.IsNullOrEmpty(bccEmailIDs))
        //                {
        //                    bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
        //                }
        //                else
        //                {
        //                    bccEmailIDs = bccEmailID5;
        //                }

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = bccEmailID5.ToString();

        //                //if (!(this.operation == OperationEnum.SendEmail))
        //                //{
        //                //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
        //                //}
        //                //else
        //                //{
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
        //                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
        //                dgvRowCount++;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ArgumentException(ex.Message);
        //    }
        //    return bccEmailIDs;
        //}

    }
}
