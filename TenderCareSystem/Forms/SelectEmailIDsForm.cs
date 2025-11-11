using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net.Mail;
using System.IO;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SelectEmailIDsForm.cs - File name : This class file is the code behind file 
    /// for SelectEmailIDsForm, which is used to select customer email ids 
    /// before sending dm via email
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 13-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason :
    /// </history>

    public partial class SelectEmailIDsForm : Form
    {
        #region Private Variables

        private string dMNumber = string.Empty;
        private string isPickupNumber = string.Empty;
        private DateTime pickupDate;
        private DateTime pickUpDateTime;
        private string pickupTime = string.Empty;
        private string filePath = string.Empty;
        private int customerID = 0;
        private int divisionID = 0;
        //private string divisionName;
        private string customerName = string.Empty;
        private string[] receipientEmailIDs;
        private DateTime deliveryDateTime;
        private string hrs = string.Empty;
        private string mins = string.Empty;
        private string amPm = string.Empty;
        private int loadedCarts = 0;
        private int emptyCarts = 0;
        private int weighmasterID = 0;
        private int driverID = 0;
        private string ccEmailID;
        private string bccEmailID;

        private OperationEnum operation;
        private string emailSentScreen = string.Empty;
        private DateTime ModifiedDate;

        private ReportNameEnum reportName;
        private string deliveryStatus;
        private string innerException;

        private string CCEmailforMailing = string.Empty;
        private string BCCEmailforMailing = string.Empty;
        private bool suppressCustomerEmail;
        DataTable dtReportEmailingStatus;

        private bool isCSREmail;

        private string cSRNumber = string.Empty;
        private CSRTypeEnums csrStatus;
        private StringBuilder mailBody = new StringBuilder();
        private StringBuilder eventDetails = new StringBuilder();

        private string createdBy = string.Empty;
        private string eventTime = string.Empty;
        private string eventDescription = string.Empty;
        private EmailTypesEnum emailTypeEnum;
        private string eventAssignedTo = string.Empty;

        private string csrCCEmailids = string.Empty;

        private string directTransferNumber = string.Empty;

        private string mailSubject = string.Empty;
        //SMTP cred
        private string SMTPmailServer = string.Empty;
        private string SMTPfromAddress = string.Empty;
        private string SMTPusername = string.Empty;
        private string SMTPpassword = string.Empty;

        #endregion Private Variables


        #region Public Properties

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
                this.eventDescription = value;
            }
            get
            {
                return this.eventDescription;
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

        public string[] ReceipientEmailIDs
        {
            set
            {
                this.receipientEmailIDs = value;
            }
            get
            {
                return this.receipientEmailIDs;
            }
        }

        public string FilePath
        {
            set
            {
                this.filePath = value;
            }
            get
            {
                return this.filePath;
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

        public string DivisionName
        {
            get;
            //{
            //    return this.DivisionName;
            //}
            set;
            //{
            //    this.DivisionName = value;
            //}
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

        public string ManifestAmPm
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

        public string EmailSentScreen
        {
            set
            {
                this.emailSentScreen = value;
            }
            get
            {
                return this.emailSentScreen;
            }
        }

        public DateTime modifiedDate
        {
            set
            {
                this.ModifiedDate = value;
            }
            get
            {
                return this.ModifiedDate;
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

        public string ISPickupNumber
        {
            set
            {
                this.isPickupNumber = value;
            }
            get
            {
                return this.isPickupNumber;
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

        public bool SuppressCustomerEmail
        {
            set
            {
                this.suppressCustomerEmail = value;
            }
            get
            {
                return this.suppressCustomerEmail;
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
        public bool isCSRMail
        {
            set
            {
                this.isCSREmail = value;
            }
            get
            {
                return this.isCSREmail;
            }
        }

        public string CSRNumber
        {
            set
            {
                this.cSRNumber = value;
            }
            get
            {
                return this.cSRNumber;
            }
        }
        public CSRTypeEnums CSRStatus
        {
            set
            {
                this.csrStatus = value;
            }
            get
            {
                return this.csrStatus;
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
        public EmailTypesEnum EmailTypeEnum
        {
            set
            {
                this.emailTypeEnum = value;
            }
            get
            {
                return this.emailTypeEnum;
            }
        }
        public string EventAssignedTo
        {
            set
            {
                this.eventAssignedTo = value;
            }
            get
            {
                return this.eventAssignedTo;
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

        #endregion Public Properties

        #region Constructors

        public SelectEmailIDsForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function email ids for to field
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi          Date : 27th & 28th Feb 2013
        /// Mod Reason  : Added a operation enum to capture the operation mode
        ///               for displaying the email status on the basis of progress in the process.
        /// </summary>
        /// <returns>string</returns>
        private string GetToEmailIDs()
        {
            string emailIDs = string.Empty;
            this.receipientEmailIDs = new string[this.dgvDivisions.Rows.Count];

            int i = 0;
            //to Check if the Report is to be emailed to Customer.
            if (CheckReportEmailingStatus())
            {
                foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                {
                    if (dgvRow.Cells[0].Value != null)
                    {
                        if (Convert.ToBoolean(dgvRow.Cells[0].Value.ToString()))
                        {
                            if (string.IsNullOrEmpty(emailIDs))
                            {
                                //if (dgvRow.Cells[1].Value == "CC Email")
                                //{
                                if (!(CheckEmailforBCC_CC(dgvRow.Cells["txtEmailID"].Value.ToString())))
                                {
                                    emailIDs = Convert.ToString(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value);

                                    this.receipientEmailIDs[i] = Convert.ToString(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value);
                                }
                                //}

                            }
                            else
                            {
                                if (!(CheckEmailforBCC_CC(dgvRow.Cells["txtEmailID"].Value.ToString())))
                                {
                                    if (!((dgvRow.Cells["txtEmailID"].Value == "BCC Email") || (dgvRow.Cells["txtEmailID"].Value == "CC Email")))
                                    {
                                        emailIDs = emailIDs + "," +
                                            Convert.ToString(dgvRow.Cells["txtEmailID"].Value);
                                        this.receipientEmailIDs[i] = Convert.ToString(dgvRow.Cells["txtEmailID"].Value);

                                        //if (this.operation == OperationEnum.SendEmail)
                                        //{
                                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                                        //}
                                    }
                                }
                            }
                        }
                        //else
                        //{
                        //    if ((dgvRow.Cells[1].Value == "CC Email") && (String.IsNullOrEmpty(emailIDs)))
                        //    {
                        //        emailIDs = Convert.ToString(this.dgvDivisions.Rows[i + 1].Cells["txtEmailID"].Value);

                        //        this.receipientEmailIDs[i] = Convert.ToString(this.dgvDivisions.Rows[i + 1].Cells["txtEmailID"].Value);
                        //    }
                        //}
                        //changed by Ravi K on 21st Nov 2013 to change the Status Column Value to Sending irrespective of 
                        //of the selected emailid's.
                        if (this.operation == OperationEnum.SendEmail)
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //dgvRow.Cells["txtEmailStatus"].Value = "Sending";
                        }
                        i++;
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(BCCEmailID))
                {
                    //string emailIDs = string.Empty;
                    emailIDs = this.BCCEmailID;
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    //int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }
                }
                //if (!string.IsNullOrEmpty(this.csrCCEmailids))
                //{
                //    emailIDs = this.csrCCEmailids;
                //    string[] recID = emailIDs.Split(',');
                //    this.receipientEmailIDs = new string[recID.Length];
                //    foreach (string strID in recID)
                //    {
                //        this.receipientEmailIDs[i] = Convert.ToString(strID);
                //        i++;
                //    }
                //}
            }
            return emailIDs;
        }

        /// <summary>
        /// Function email ids for cc field
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi          Date : 27th & 28th Feb 2013
        /// Mod Reason  : Added a operation enum to capture the operation mode
        ///               for displaying the email status on the basis of progress in the process.
        /// </summary>
        /// <returns>string</returns>
        private string GetCCEmailIDs()
        {
            int i = 0;

            i = this.dgvDivisions.Rows.Count;

            string ccEmailIDs = string.Empty;
            string ccEmailID1 = string.Empty;
            string ccEmailID2 = string.Empty;
            string ccEmailID3 = string.Empty;
            string ccEmailID4 = string.Empty;
            string ccEmailID5 = string.Empty;


            if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
            {
                string[] csrCCEmailidsList = this.csrCCEmailids.Split(',');

                ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1CustomerService), false);
                ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2CustomerService), false);
                ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3CustomerService), false);
                ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4CustomerService), false);
                ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5CustomerService), false);

            }
            else if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord) || (this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew) || (this.reportName == ReportNameEnum.DirectTransferDM) || (this.reportName == ReportNameEnum.DirectTransferPU))
            {
                ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Production), false);
                ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Production), false);
                ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Production), false);
                ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Production), false);
                ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Production), false);

            }
            else
            {
                ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                 Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
                ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
                ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
                ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
                ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);

            }
             //ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
             //       Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
             //ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
             //  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
             //ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
             //  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
             //ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
             //  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
             //ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
             //  Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);

            // Append all CC email ids in one string with comma seperated
            if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent)
                || (this.operation == OperationEnum.SendingFailed)))
            {
                if (!string.IsNullOrEmpty(ccEmailID1))
                {
                    ccEmailIDs = ccEmailID1;

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].
                        Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].
                        Cells["txtEmailID"].Value = ccEmailID2.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();
                    
                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                    {
                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                }
                i++;

                //if (!string.IsNullOrEmpty(this.csrCCEmailids))
                //{
                //    string[] csrCCEmailidsList = this.csrCCEmailids.Split(',');
                //    if (!string.IsNullOrEmpty(ccEmailIDs))
                //    {
                //        ccEmailIDs = ccEmailIDs + "," + csrCCEmailidsList[0].ToString();
                //    }
                //    else
                //    {
                //        ccEmailIDs = csrCCEmailidsList[0].ToString();
                //    }

                //    this.dgvDivisions.Rows.Add();
                //    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                //    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = csrCCEmailidsList[0].ToString();

                //    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                //    {
                //        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                //        //if the Email was already sent.
                //        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                //        {
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus-"].Style.ForeColor = Color.Green;/lj
                //        }
                //        else
                //        {
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                //        }
                //    }
                //}
                //i++;

                //if (!string.IsNullOrEmpty(ccEmailID5))
                //{
                //    if (!string.IsNullOrEmpty(ccEmailIDs))
                //    {
                //        ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
                //    }
                //    else
                //    {
                //        ccEmailIDs = ccEmailID5;
                //    }

                //    this.dgvDivisions.Rows.Add();
                //    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                //    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

                //    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                //    {
                //        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                //        //if the Email was already sent.
                //        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                //        {
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus-"].Style.ForeColor = Color.Green;
                //        }
                //        else
                //        {
                //            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                //        }
                //    }
                //}

            }
            else if (this.operation == OperationEnum.SendEmail)
            {

                if (this.dgvDivisions.Rows.Count <= 0)
                {
                    AddCCRowHeader();

                    if (!string.IsNullOrEmpty(ccEmailID1))
                    {                        
                        ccEmailIDs = ccEmailID1;

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //    i++;
                            //}
                            //else
                            //{
                            //
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //    i--;
                            //}
                        }
                    }
                    i++;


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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].
                            Cells["txtEmailID"].Value = ccEmailID2.ToString();


                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {

                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {

                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();


                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {

                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();


                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                        {

                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            // }
                        }
                    }
                    i++;


                    //Adding csr cc email ids

                    //if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                    //{
                    //    if (!string.IsNullOrEmpty(this.csrCCEmailids))
                    //    {

                    //        string[] csrCCEmailidsList = this.csrCCEmailids.Split(',');

                    //        for (int q = 0; q < csrCCEmailidsList.Length; q++)
                    //        {
                    //            if (!string.IsNullOrEmpty(csrCCEmailidsList[q].ToString()))
                    //            {
                    //                if (!string.IsNullOrEmpty(ccEmailIDs))
                    //                {
                    //                    ccEmailIDs = ccEmailIDs + "," + csrCCEmailidsList[q].ToString();
                    //                }
                    //                else
                    //                {
                    //                    ccEmailIDs = csrCCEmailidsList[q].ToString();
                    //                }

                    //                this.dgvDivisions.Rows.Add();
                    //                this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    //                this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = csrCCEmailidsList[q].ToString();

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
                    //    }
                    //}



                   

                }
                else
                {
                    //written by Ravi K on 21st Nov 2013 to pickup only the BCC Email List that are
                    //checked.
                    foreach (DataGridViewRow dgvBCCRow in this.dgvDivisions.Rows)
                    {
                        if (Convert.ToBoolean(dgvBCCRow.Cells[0].Value))
                        {
                            //Modified by Ravi K on 24th Nov 2013 as the BCC Email Id's are being picked for CC Email Id's.
                            //To allow the program to pickup only the CC emailId's an additional for loop along with
                            //and if condition to validate the value as per the current row position of the grid.
                            //start
                            for (; i > 0; i--)
                            {
                                if (this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].Value == "CC Email")
                                {
                                    return ccEmailIDs;
                                }
                                else
                                {
                                    int dgvRow = this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].RowIndex;

                                    if (!string.IsNullOrEmpty(ccEmailIDs))
                                    {
                                        ccEmailIDs = ccEmailIDs + "," + this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value;
                                        //dgvBCCRow.Cells[1].Value;
                                    }
                                    else
                                    {
                                        ccEmailIDs = Convert.ToString(this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value);
                                    }
                                }
                            }
                            //End
                        }
                    }
                }

            }
            else if (this.operation == OperationEnum.EmailSent)
            {
                if (this.dgvDivisions.Rows.Count == 0)
                {
                    if (!string.IsNullOrEmpty(ccEmailID1))
                    {
                        ccEmailIDs = ccEmailID1;

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //    
                            //}
                            //else
                            //{
                            //    //i++;
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            //    i--;
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].
                            Cells["txtEmailID"].Value = ccEmailID2.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            //this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //    i++;
                            //}
                            //else
                            //{
                            //    
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //    
                            //}
                            //else
                            //{
                            //    i++;
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            //}
                        }
                    }
                    i++;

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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

                        if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //    
                            //}
                            //else
                            //{
                            //    i++;
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                            //}
                        }
                    }
                    i++;
                }
                else
                {
                    //written by Ravi K on 26th Dec 2013 to pickup only the BCC Email List that are
                    //checked.
                    foreach (DataGridViewRow dgvBCCRow in this.dgvDivisions.Rows)
                    {
                        if (Convert.ToBoolean(dgvBCCRow.Cells[0].Value))
                        {
                            //Modified by Ravi K on 24th Nov 2013 as the BCC Email Id's are being picked for CC Email Id's.
                            //To allow the program to pickup only the CC emailId's an additional for loop along with
                            //and if condition to validate the value as per the current row position of the grid.
                            //start
                            for (; i > 0; i--)
                            {
                                if (this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].Value != "CC Email")
                                {
                                    int dgvRow = this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].RowIndex;

                                    if (!string.IsNullOrEmpty(ccEmailIDs))
                                    {
                                        ccEmailIDs = ccEmailIDs + "," + this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value;
                                        //dgvBCCRow.Cells[1].Value;
                                    }
                                    else
                                    {
                                        ccEmailIDs = Convert.ToString(this.dgvDivisions.Rows[dgvRow].Cells["txtEmailID"].Value);
                                    }
                                }
                                else
                                {
                                    if (this.dgvDivisions.Rows[i - 1].Cells["txtEmailID"].Value != "CC Email")
                                    {
                                        this.dgvDivisions.Rows[i - 1].Cells["txtEmailStatus"].Value = "Delivered";
                                    }
                                    else
                                    {
                                        this.dgvDivisions.Rows[i - 1].Cells["txtEmailStatus"].Value = string.Empty;
                                        return ccEmailIDs;
                                    }
                                }
                            }
                            //End
                        }
                    }
                }
            }
            else if (this.operation == OperationEnum.SendingFailed)
            {
                if (!string.IsNullOrEmpty(ccEmailID1))
                {
                    ccEmailIDs = ccEmailID1;

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID1.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        //    
                        //}
                        //else
                        //{
                        //    //i++;
                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                        //    i--;
                        //}
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].
                        Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].
                        Cells["txtEmailID"].Value = ccEmailID2.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        //    i++;
                        //}
                        //else
                        //{
                        //    
                        //this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                        //}
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID3.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        //    i++;
                        //}
                        //else
                        //{
                        //    
                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                        //}
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID4.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "CC Email"))
                    {
                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        //    
                        //}
                        //else
                        //{
                        //    i++;
                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                        //}
                    }
                }
                i++;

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

                    this.dgvDivisions.Rows.Add();
                    this.dgvDivisions.Rows[i].Cells["chkChecked"].Value = true;
                    this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value = ccEmailID5.ToString();

                    if (!(this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value == "BCC Email"))
                    {
                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        //    
                        //}
                        //else
                        //{
                        //    i++;
                        //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Sending";
                        //}
                    }
                }
                i++;
            }
            return ccEmailIDs;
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
            int dgvRowCount = this.dgvDivisions.Rows.Count;
            string bccEmailIDs = string.Empty;
            string bccEmailID1 = string.Empty;
            string bccEmailID2 = string.Empty;
            string bccEmailID3 = string.Empty;
            string bccEmailID4 = string.Empty;
            string bccEmailID5 = string.Empty;



            if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
            {
                bccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1CustomerService), false);
                bccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2CustomerService), false);
                bccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3CustomerService), false);
                bccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4CustomerService), false);
                bccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5CustomerService), false);
            }
            else if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord) || (this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew) || (this.ReportName == ReportNameEnum.DirectTransferDM) || (this.ReportName == ReportNameEnum.DirectTransferPU) || (this.ReportName == ReportNameEnum.DirectTransferReceipt))
            {
                bccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1Production), false);
                bccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2Production), false);
                bccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3Production), false);
                bccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4Production), false);
                bccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5Production), false);

            }
            else
            {
                bccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1), false);
                bccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2), false);
                bccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3), false);
                bccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4), false);
                bccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
                  Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5), false);

                
            }

            try
            {
                if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent)
                    || (this.operation == OperationEnum.SendingFailed)))
                {
                    // Append all CC email ids in one string with comma seperated
                    if (!string.IsNullOrEmpty(bccEmailID1))
                    {
                        bccEmailIDs = bccEmailID1;
                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value = bccEmailID1.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                            //if the Email was already sent.
                            if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            }
                            else
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            }
                        }
                        dgvRowCount++;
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
                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value = bccEmailID2.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                            //if the Email was already sent.
                            if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            }
                            else
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            }
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID3.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                            //if the Email was already sent.
                            if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            }
                            else
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            }
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID4.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                            //if the Email was already sent.
                            if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            }
                            else
                            {
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            }
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID5.ToString();

                        //Written by Ravi K on 21st Nov 2013 to Show the status as Delivered 
                        //if the Email was already sent.
                        if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                        {
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                        else
                        {
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                        }

                        dgvRowCount++;
                    }

                }
                else if (this.operation == OperationEnum.SendEmail)
                {
                    // Append all CC email ids in one string with comma seperated

                    if (this.dgvDivisions.Rows.Count == 0)
                    {
                        if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                        {
                            FillListForCSR();
                        }
                        else
                        {
                            FillList();

                        }

                        GetToEmailIDs();

                        AddBCCRowHeader();


                        if (!string.IsNullOrEmpty(bccEmailID1))
                        {

                            bccEmailIDs = bccEmailID1;
                            dgvRowCount = this.dgvDivisions.Rows.Count;
                            int dgvRowIndex = this.dgvDivisions.CurrentRow.Index;

                            if (dgvRowCount == 0)
                            {
                                this.dgvDivisions.Rows.Add();
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value =
                                    bccEmailID1.ToString();
                            }

                            if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                                //}
                            }
                            dgvRowCount--;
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

                            if (dgvRowCount == 0)
                            {
                                this.dgvDivisions.Rows.Add();
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = true;
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value =
                                    bccEmailID2.ToString();
                            }

                            if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                                //}
                            }
                            dgvRowCount--;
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

                            if (dgvRowCount == 0)
                            {
                                this.dgvDivisions.Rows.Add();
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                    Cells["chkChecked"].Value = true;
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                    Cells["txtEmailID"].Value = bccEmailID3.ToString();
                            }

                            if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                                //}
                            }
                            dgvRowCount--;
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

                            if (dgvRowCount == 0)
                            {
                                this.dgvDivisions.Rows.Add();
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].


                                    Cells["chkChecked"].Value = true;
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                    Cells["txtEmailID"].Value = bccEmailID4.ToString();
                            }

                            if (!(this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
                                this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                                //}
                            }
                            dgvRowCount--;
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

                            if (dgvRowCount == 0)
                            {
                                this.dgvDivisions.Rows.Add();
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                    Cells["chkChecked"].Value = true;
                                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                    Cells["txtEmailID"].Value = bccEmailID5.ToString();
                            }
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //}
                            //else
                            //{
                            this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Value = "Sending";
                            this.dgvDivisions.Rows[dgvRowCount - 1].Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                            //}
                            dgvRowCount--;
                        }
                    }
                    else
                    {
                        //written by Ravi K on 21st Nov 2013 to pickup only the BCC Email List that are
                        //checked.
                        foreach (DataGridViewRow dgvBCCRow in this.dgvDivisions.Rows)
                        {
                            //int dgvBCCRowCount = dgvBCCRow.Index;
                            //for (; dgvBCCRowCount <= this.dgvDivisions.Rows.Count - dgvBCCRowCount; dgvBCCRowCount++)
                            //{
                            if (dgvBCCRow.Cells["txtEmailID"].Value == "BCC Email")
                            {
                                int dgvBccRowIndex = dgvBCCRow.Index;

                                for (; ((dgvBccRowIndex >= 0) && (dgvBccRowIndex <= this.dgvDivisions.Rows.Count)); dgvBccRowIndex++)
                                {
                                    if (Convert.ToBoolean(this.dgvDivisions.Rows[dgvBccRowIndex].Cells[0].Value))
                                    {

                                        if (!string.IsNullOrEmpty(bccEmailIDs))
                                        {
                                            bccEmailIDs = bccEmailIDs + "," + this.dgvDivisions.Rows[dgvBccRowIndex]
                                                .Cells["txtEmailID"].Value;
                                        }
                                        else
                                        {
                                            bccEmailIDs = Convert.ToString(this.dgvDivisions.Rows[dgvBccRowIndex].Cells["txtEmailID"].Value);
                                        }

                                    }
                                    else if (this.dgvDivisions.Rows[dgvBccRowIndex].Cells["txtEmailID"].Value == "CC Email")
                                    {
                                        return bccEmailIDs;
                                    }
                                }
                            }
                            //}
                        }
                    }

                }
                else if (this.operation == OperationEnum.EmailSent)
                {
                    //Changed te location of this function call from
                    //the if condition to outside as the emailId's are not being capture
                    //while writing the email ID's to the log. by Ravi K on 28th Nov 2013.
                    //GetToEmailIDs();

                    if (this.dgvDivisions.Rows.Count == 0)
                    {
                        if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                        {
                            FillListForCSR();
                        }
                        else
                        {
                            FillList();

                        }

                        AddBCCRowHeader();

                        if (!string.IsNullOrEmpty(bccEmailID1))
                        {
                            bccEmailIDs = bccEmailID1;
                            dgvRowCount = this.dgvDivisions.Rows.Count;
                            this.dgvDivisions.Rows.Add();
                            this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID1.ToString();

                            if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                                //}
                            }
                            dgvRowCount++;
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
                            this.dgvDivisions.Rows.Add();
                            this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID2.ToString();

                            if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                                //}
                            }
                            dgvRowCount++;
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

                            this.dgvDivisions.Rows.Add();
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["chkChecked"].Value = true;
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["txtEmailID"].Value = bccEmailID3.ToString();

                            if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                                //}
                            }
                            dgvRowCount++;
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

                            this.dgvDivisions.Rows.Add();
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["chkChecked"].Value = true;
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["txtEmailID"].Value = bccEmailID4.ToString();

                            if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                            {
                                //if (!(this.operation == OperationEnum.SendEmail))
                                //{
                                //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                                //}
                                //else
                                //{
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                                this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                                //}
                            }
                            dgvRowCount++;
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

                            this.dgvDivisions.Rows.Add();
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["chkChecked"].Value = true;
                            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                                Cells["txtEmailID"].Value = bccEmailID5.ToString();

                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[i].Cells["txtEmailStatus"].Value = "Pending";
                            //}
                            //else
                            //{
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Delivered";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                            //}
                            dgvRowCount++;
                        }
                    }
                }
                else if (this.operation == OperationEnum.SendingFailed)
                {
                    if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                    {
                        FillListForCSR();
                    }
                    else
                    {
                        FillList();

                    }

                    GetToEmailIDs();

                    AddBCCRowHeader();

                    if (!string.IsNullOrEmpty(bccEmailID1))
                    {
                        bccEmailIDs = bccEmailID1;
                        dgvRowCount = this.dgvDivisions.Rows.Count;
                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID1.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            //}
                            //else
                            //{
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;

                        }
                        dgvRowCount++;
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
                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[dgvRowCount].Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value = bccEmailID2.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID3.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            //}
                            //else
                            //{
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID4.ToString();

                        if (!(this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailID"].Value == "BCC Email"))
                        {
                            //if (!(this.operation == OperationEnum.SendEmail))
                            //{
                            //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                            //}
                            //else
                            //{
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
                            this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        }
                        dgvRowCount++;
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

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = bccEmailID5.ToString();

                        //if (!(this.operation == OperationEnum.SendEmail))
                        //{
                        //    this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Pending";
                        //}
                        //else
                        //{
                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Value = "Failed";
                        this.dgvDivisions.Rows[dgvRowCount].Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                        dgvRowCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return bccEmailIDs;
        }

        /// <summary>
        /// Added By : Ravi          Date : 27th Feb 2013
        /// Remarks  : Below function Check's if the BCC ID's are being considered as the Main Recipeints
        ///            in case of absence of the actual To EmailID's
        /// </summary>
        /// <param name="EmailID"></param>
        /// <returns></returns>
        private bool CheckEmailforBCC_CC(string EmailID)
        {
            bool EmailIDExists = false;
            //To get and check EmailID's of BCC
            DataTable dtBCC_CCEmail = new DataTable();
            dtBCC_CCEmail.Columns.Add("EmailID");
            DataRow dr = dtBCC_CCEmail.NewRow();

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1), false)))
            {
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue
                    (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }
            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if (!string.IsNullOrEmpty(BL.SystemSettings.SystemSettingsSelectValue
                (Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false)))
            {
                dr = dtBCC_CCEmail.NewRow();
                dr["EmailID"] = BL.SystemSettings.SystemSettingsSelectValue(
                           Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);
                dtBCC_CCEmail.Rows.Add(dr);
            }

            if ((dtBCC_CCEmail != null) || (dtBCC_CCEmail.Rows.Count > 0))
            {
                foreach (DataRow drEmailrow in dtBCC_CCEmail.Rows)
                {
                    if (drEmailrow["EmailID"].ToString() == EmailID.ToString())
                    {
                        EmailIDExists = true;
                        break;
                    }
                    else
                    {
                        EmailIDExists = false;
                    }
                }
            }
            return EmailIDExists;
        }

        /// <summary>
        /// Function will log entry for email in email log table
        /// and performs email sending action
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi K        Date : 31st Jan 2013
        /// Mod Reason  : Added CCEmailID to insert into Database
        ///               to display in the Email Log.
        /// Modified By : Ravi K        Date : 12th Feb 2013
        /// Mod Reason  : Added Field for capturing BCC Email ID 
        ///               in the Email Log.
        /// Modified By: Ravi K        Date: 19th Feb 2013
        /// Remarks : Added EmailLog call to log Email Sent Status if succeeded
        ///           else Innerexception if Failed.
        /// Modified By: Ravi K        Date: 16th Mar 2013
        /// Remarks : Added EmailLog call to log Email Sent Status 
        ///           for Incoming Soil
        /// </summary>
        public void LogEmail()
        {
            foreach (string emailID in this.receipientEmailIDs)
            {
                if (!string.IsNullOrEmpty(emailID))
                {

                    if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
                    {
                        Entities.PickupEmailLog objPickupEmailLog = new Entities.PickupEmailLog();
                        objPickupEmailLog.CustomerID = this.customerID;
                        objPickupEmailLog.IncomingSoilNumber = this.isPickupNumber;
                        objPickupEmailLog.DateTimeProcessed = this.PickUpDate;
                        objPickupEmailLog.PickupDateTime = Convert.ToDateTime(this.PickUpDateTime.ToString("yyyy/MM/dd H:mm:ss"));
                        objPickupEmailLog.PickupTime = this.PickUpTime;
                        objPickupEmailLog.WeighmasterID = this.weighmasterID;
                        objPickupEmailLog.DriverID = this.driverID;
                        objPickupEmailLog.CreatedBy = TenderCareInformationSystemForm.UserID;
                        objPickupEmailLog.CreatedDate = Convert.ToDateTime(
                            DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
                        objPickupEmailLog.ReceipientEmail = emailID;
                        objPickupEmailLog.CCEmailID = ccEmailID;
                        objPickupEmailLog.BCCEmailID = BCCEmailID;
                        objPickupEmailLog.EmailSentScreen = emailSentScreen;
                        objPickupEmailLog.EmailSentBy = TenderCareInformationSystemForm.UserID;
                        objPickupEmailLog.ModifiedBy = TenderCareInformationSystemForm.UserID;

                        objPickupEmailLog.DeliveryStatus = DeliveryStatus;
                        objPickupEmailLog.EmailFailureReason = InnerException;

                        DataTable dtEmailCount = BL.PickUpEmailLog.PickupEmailLogSelectSinglePickUpAndEmailReceipient(
                            this.ISPickupNumber, emailID);
                        objPickupEmailLog.EmailCount = dtEmailCount.Rows.Count + 1;
                        // Log in to email log
                        BL.PickUpEmailLog.PickupEmailLogInsert(objPickupEmailLog);
                    }
                    //else if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                    //{ss

                    //}
                    else
                    {
                        Entities.EmailLog objEmailLog = new Entities.EmailLog();
                        objEmailLog.CustomerID = this.customerID;
                        objEmailLog.ManifestNumber = this.dMNumber;

                        if (this.reportName == ReportNameEnum.DirectTransferDM)
                        {
                            objEmailLog.ManifestNumber = this.directTransferNumber + "_DM";
                        }
                        else if (this.reportName == ReportNameEnum.DirectTransferPU)
                        {
                            objEmailLog.ManifestNumber = this.directTransferNumber + "_PU";
                        }
                        if (this.ReportName == ReportNameEnum.CustomerServiceRequest || this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU)
                        {
                            objEmailLog.DeliveryDateTime = Convert.ToDateTime(
                            DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
                            objEmailLog.ManifestNumber = this.CSRNumber;
                        }
                        else
                        {
                            objEmailLog.DeliveryDateTime = this.deliveryDateTime;
                        }
                        objEmailLog.ManifestAmPm = this.amPm;
                        objEmailLog.LoadedCarts = this.loadedCarts;
                        objEmailLog.EmptyCarts = this.emptyCarts;
                        objEmailLog.WeighmasterID = this.weighmasterID;
                        objEmailLog.DriverID = this.driverID;
                        objEmailLog.CreatedBy = TenderCareInformationSystemForm.UserID;
                        objEmailLog.CreatedDate = Convert.ToDateTime(
                            DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
                        objEmailLog.ReceipientEmail = emailID;
                        objEmailLog.CCEmailID = ccEmailID;
                        objEmailLog.BCCEmailID = BCCEmailID;
                        if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                        {
                            objEmailLog.EmailSentScreen = "Retired cart Warning!!";

                        }
                        else
                        {
                            objEmailLog.EmailSentScreen = emailSentScreen;

                        }
                        objEmailLog.EmailSentBy = TenderCareInformationSystemForm.UserID;
                        objEmailLog.ModifiedBy = TenderCareInformationSystemForm.UserID;

                        objEmailLog.DeliveryStatus = DeliveryStatus;
                        objEmailLog.EmailFailureReason = InnerException;

                        DataTable dtEmailCount = BL.EmailLog.EmailLogSelectSingleManifestAndEmailReceipient(
                            this.dMNumber, emailID);
                        objEmailLog.EmailCount = dtEmailCount.Rows.Count + 1;
                        // Log in to email log
                        BL.EmailLog.EmailLogInsert(objEmailLog);
                    }
                }
            }
        }

      
        BackgroundWorker bw;

        /// <summary>
        /// Function gets required details from database to send email
        /// and performs email sending action
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi k        Date : 20th Dec 2012
        /// Mod Reason  : Added message box for Email Sent confirmation and added a function 
        ///               to request the user for ReLogin after sending the email.
        /// Modified By : Ravi k        Date : 31st Jan 2013
        /// Mod Reason  : Added Property to assign CCEmailID for displaying in the Email Log 
        /// Modified By : Ravi k        Date : 06th Feb 2013
        /// Mod Reason  : Added Message to Display a warning to the user if the user Wish to send an Email.
        /// Modified By : Ravi k        Date : 12th Feb 2013
        /// Mod Reason  : Added Property to assign BCCEmailID for displaying in the Email Log.
        /// Modified By : Ravi K        Date: 19th Feb 2013
        /// Remarks     : Added EmailLog call to log Email Sent Status if succeeded
        ///               else Innerexception if Failed.
        /// Modified By : Ravi K        Date: 25th Feb 2013
        /// Remarks     : Added if condition to change the display of the EmailID's of BCC 
        ///               in To List when the actual To EmailID's are blank.
        /// Modified By : Ravi K        Date: 29th Mar 2013
        /// Remarks     : removed Division in the subject line for pickup.
        /// Modified By : Ravi K        Date: 17th Apr 2013
        /// Remarks     : Modified the Subject Line for IL PickUp Report
        ///               to make it consistent with that of the DM Report
        ///               Subject Line
        /// </summary>
        public void SendEmail()
        {
            bool IsEmailSendingStatus = false;
            try
            {
                //Implemented by Ravi K on 26th Dec 2013 to avoid the status of Sending before sending confirmation.
                if (this.lblEmailSentAtValue.Text != "Email never sent")
                {
                    if (MessageBox.Show("This email was Sent for the 1st Time at "
                                                + lblEmailSentAtValue.Text + " \nSend this email AGAIN? ", "Email Status Check"
                                                , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        IsEmailSendingStatus = true;
                        this.operation = OperationEnum.SendEmail;
                    }
                }
                else
                {
                    IsEmailSendingStatus = true;
                    this.operation = OperationEnum.SendEmail;
                }

                // Get mail server
                string mailServer = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);

                // Get from eamil address
                string fromAddress = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);

                // Get username
                string username = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailUserName), false);

                string password = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailPassword), false);
                string emailIDs = string.Empty;

                // Get email ids to send email
                emailIDs = this.GetToEmailIDs();

                // Get BCC email ids
                string bccEmailIDs = this.GetBCCEmailIDs();

                //Added by Ravi K on 1th Feb 2013 to insert and show CC Recipient in the Email Log
                this.BCCEmailID = bccEmailIDs;

                // Get CC email ids
                string ccEmailIDs = this.GetCCEmailIDs();

                //Added by Ravi K on 31st Jan 2013 to insert and show CC Recipient in the Email Log
                this.CCEmailID = ccEmailIDs;


                if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                {
                    emailIDs = "umesh.waghmare121@gmail.com,spielman.richard1@gmail.com";
                    ccEmailIDs = "umesh.waghmare121@gmail.com,spielman.richard1@gmail.com";
                    bccEmailIDs = "umesh.waghmare121@gmail.com,spielman.richard1@gmail.com";
                    //emailIDs = "umesh.waghmare121@gmail.com";
                    //ccEmailIDs = "umesh.waghmare121@gmail.com";
                    //bccEmailIDs = "umesh.waghmare121@gmail.com";

                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }

                }

                if (string.IsNullOrEmpty(emailIDs))
                {
                    emailIDs = this.GetCCEmailIDs();
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }
                }

               

                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                {

                    //ccEmailIDs = AddCSRCustomerContactCCEmailIds(ccEmailIDs);

                    this.FetchSelectedEmailIdsFromlist();

                }


                if (!string.IsNullOrEmpty(emailIDs))
                {
                    // Perform mail settings
                    string toAddress = emailIDs;
                    string ccAddress = ccEmailIDs;
                    string bccAddress = bccEmailIDs;


                    if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
                    {
                        string tempEmailIds = string.Empty;
                        DataTable dtEmailIDs = BL.Customer.GetEmailIdsForSelectedCustomerAndReport(this.customerID, ReportNameEnum.DirectTransferReceipt);

                        foreach (DataRow dRow in dtEmailIDs.Rows)
                        {
                            if (string.IsNullOrEmpty(tempEmailIds))
                            {
                                tempEmailIds = dRow["EmailID"].ToString();
                            }
                            else
                            {
                                tempEmailIds = tempEmailIds + "," + dRow["EmailID"].ToString();
                            }

                        }

                        toAddress = tempEmailIds;

                    }

                    //bccAddress = "umesh.waghmare121@gmail.com";

                    System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                    string displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);

                    if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord) || (this.ReportName == ReportNameEnum.DirectTransferPU))
                    {
                        displayName = "Tender Care Pick-up";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup), false);

                    }
                    if ((this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew )  || (this.ReportName == ReportNameEnum.DirectTransferDM))
                    {
                        displayName = "Tender Care Delivery";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest), false);
                    }
                    if ((this.ReportName == ReportNameEnum.CartTracking) || (this.ReportName == ReportNameEnum.CartTrackingReportCTR))
                    {
                        //displayName = "Tender Care Cart Tracking";
                        displayName = "Tender Care CTR";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup), false);
                    }

                    if ((this.ReportName == ReportNameEnum.CustomerServiceRequest))
                    {
                        displayName = "TCL Customer Service";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService), false);
                    }
                    if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                    {
                        displayName = "RETIRED Cart warning";
                        //displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        //Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService), false);
                    }

                    if (!string.IsNullOrEmpty(displayName))
                    {
                        if (!string.IsNullOrEmpty(fromAddress))
                        {
                            if (!string.IsNullOrEmpty(username))
                            {
                                System.Net.Mail.MailAddress FromEmail =
                                    new System.Net.Mail.MailAddress(fromAddress.Trim(), displayName);
                                message.From = FromEmail;

                                //emailIDs = "";
                                if (emailIDs != bccEmailIDs)
                                {
                                    if (!string.IsNullOrEmpty(emailIDs))
                                    {
                                        message.To.Add(toAddress);
                                    }

                                }
                                else
                                {
                                    //Temporarily Commented on 11th Mar 2013 as there is an exception raised 
                                    //for the implementation of IS Report.
                                    ////if (this.receipientEmailIDs[0] != "")
                                    ////{
                                    ////    System.Net.Mail.MailAddress ToEmail =
                                    ////    new System.Net.Mail.MailAddress(this.receipientEmailIDs[0].Trim(), "Undisclosed-Recipients");
                                    ////    message.To.Add(ToEmail);
                                    ////}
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
                                //commmented this on 10 april 2013 by Ravi
                                //string divisionName = BL.CustomerDivision.GetCustomerDivision(this.divisionID);

                                //int newHrs = 0;

                                //if (this.amPm != "")
                                //{
                                //    if (this.amPm == "PM")
                                //    {
                                //        if (Convert.ToInt32(this.hrs) != 12)
                                //        {
                                //            newHrs = Convert.ToInt32(this.hrs) + 12;
                                //        }
                                //        else
                                //        {
                                //            newHrs = Convert.ToInt32(this.hrs);
                                //        }
                                //    }
                                //    else
                                //    {
                                //        newHrs = Convert.ToInt32(this.hrs);
                                //    }
                                //}
                                //string displayHrs = "00";

                                if (this.hrs.Length == 1)
                                {
                                    this.Hrs = "0" + Convert.ToString(this.hrs);
                                }
                                else
                                {
                                    this.Hrs = Convert.ToString(this.hrs);
                                }

                                //Written by Ravi K on 26th Dec 2013 to avoid the missing 0 for minutes
                                //when length of the mins value is 1.
                                if (this.mins.Length == 1)
                                {
                                    this.mins = "0" + Convert.ToString(this.mins);
                                }
                                else
                                {
                                    this.mins = Convert.ToString(this.mins);
                                }
                                //Written a new if Condition to Check if the Report is for Incoming Soil Pickup Record
                                //to change the subject as desired.
                                if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord) )
                                {
                                    //written the below line by Ravi K on 01st April 2013 to Remove spaces in 
                                    //the Pickup Number before and After "-"
                                    this.isPickupNumber = this.isPickupNumber.Replace(" ", "");
                                    message.Subject = this.customerName + " " + this.LoadedCarts + "-" +
                                        this.DivisionName + " " + this.PickUpTime
                                        + " " + this.PickUpDate.ToString("MM/dd") + " " + this.ISPickupNumber;
                                }
                                else if (this.ReportName == ReportNameEnum.DirectTransferDM)
                                {
                                    message.Subject = this.customerName + " " + this.DirectTransferNumber + "_DM";
                                }
                                else if (this.ReportName == ReportNameEnum.DirectTransferPU)
                                {
                                    message.Subject = this.customerName + " " + this.DirectTransferNumber + "_PU";
                                }
                                else if ((this.ReportName
                                    
                                    == ReportNameEnum.CustomerServiceRequest))
                                {
                                    message.Subject = "TCL CSR : " + this.mailSubject;
                                    //message.Subject = this.customerName + "- Customer Service Request : " + this.CSRNumber;
                                    //"Test Customer 1- Customer Service Request :-CSR-100006"

                                }

                                else if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                                {
                                    message.Subject = this.EventDescription;
                                }
                                else
                                {
                                    message.Subject = this.customerName + " " +
                                        (this.loadedCarts + this.emptyCarts) + "-" +
                                        this.DivisionName + " " +
                                        this.Hrs + ":" + this.mins + " " +
                                        this.deliveryDateTime.ToString("MM/dd") + " " +
                                        this.dMNumber;
                                }
                                System.Net.Mail.Attachment attachment;

                                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                                {

                                    //string Body = System.IO.File.ReadAllText(System.IO.Path.Combine(webRoot, $"EmailTemplates/Customer.html");
                                    //HttpContext.Current.Server.MapPath("EmailTemplates/Customer.htm"));
                                 
                                    //string testbody = System.IO.File.ReadAllText(System.Web.HttpContext.Current.Server.MapPath("~/Templates/QuoteActionMail.html"));
                                    message.Body = "";
                                    if (this.csrStatus == CSRTypeEnums.Open)
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_Open.html";

                                        //string path = "E:\\Tender Care GITLAB\\TCIS\\Code\\TenderCareSystem\\MailTemplates\\CSR_Open.html";
                                        string vartest = File.ReadAllText(path, Encoding.Default);

                                        //vartest = vartest.Replace("@@eventDetails", this.eventDetails.ToString());
                                        //this.mailBody.Append("This email shall serve to ensure we properly understood the nature of your CSR.");
                                        ////this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("This program serves as a means to efficiently communicate your request to others who we may need to involve.");
                                        ////this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Additionally, this program is our conscious effort to prevent any CSR from falling through the cracks.");
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("If, at anytime along this process you feel we've misunderstood your request, please bring that to our attention without delay.");
                                        ////this.mailBody.Append(Environment.NewLine);
                                        ////this.mailBody.Append("please do not hesitate to bring that to our attention.");
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Event Detail :-" + this.eventDetails);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Thank you.");
                                        //message.Body = this.mailBody.ToString();
                                        //message.Body = "This email shall serve to ensure we properly understood "+
                                        //               "the nature of this CSR.  This can serve as a means to efficiently "+
                                        //               "communicate your request to others who may need to become involved."+
                                        //               "This program is a conscious effort to prevent any CSR from falling through the cracks "+
                                        //               "If, at anytime along this process you feel we've misunderstood your request, "+
                                        //               "please do not hesitate to bring that to our attention.  Thank you.";


                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                    }
                                    else if (this.csrStatus == CSRTypeEnums.InProcess)
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_InProcess.html";

                                        //string path = "E:\\Tender Care GITLAB\\TCIS\\Code\\TenderCareSystem\\MailTemplates\\CSR_InProcess.html";
                                        string vartest = File.ReadAllText(path, Encoding.Default);
                                        //vartest = vartest.Replace("@@eventDetails", this.eventDetails.ToString());
                                        vartest = vartest.Replace("@@csrnumber", this.cSRNumber);
                                        vartest = vartest.Replace("@@createdby", this.createdBy);
                                        vartest = vartest.Replace("@@eventdatetime", this.eventTime);
                                        vartest = vartest.Replace("@@eventdescription", this.eventDescription);
                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                        //this.mailBody.Append("The purpose of this email is to inform you a significant development has occurred while fulfilling this CSR.");
                                        //this.mailBody.Append("has occurred toward fulfilling this CSR.");
                                        //this.mailBody.Append(Environment.NewLine);                                        
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("If, at anytime along this process you feel we've misunderstood your request, please bring that to our attention without delay.");
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Event Detail :-" + this.eventDetails);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Thank you.");
                                        //message.Body = this.mailBody.ToString();

                                        //message.Body = "The purpose of this email is to inform you a significant development " +
                                        //               "has occurred toward fulfilling this CSR." +
                                        //               "If, at anytime along this process you feel we've misunderstood your request," +
                                        //               "please do not hesitate to bring that to our attention." +
                                        //               "Thank you.";
                                    }
                                    else
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_Closed.html";
                                        //string path = "E:\\Tender Care GITLAB\\TCIS\\Code\\TenderCareSystem\\MailTemplates\\CSR_Closed.html";
                                        string vartest = File.ReadAllText(path, Encoding.Default);
                                        vartest = vartest.Replace("@@eventDetails", this.eventDetails.ToString());
                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                        //this.mailBody.Append("The purpose of this email is to inform you we believe we have fulfilled this CSR to your satisfaction.");
                                        ////this.mailBody.Append("to your satisfaction.");
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("If you will kindly confirm, we will consider this CSR fulfilled.");
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Event Detail :-" + this.eventDetails);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append(Environment.NewLine);
                                        //this.mailBody.Append("Thank you.");
                                        //message.Body = this.mailBody.ToString();
                                        ////message.Body = "The purpose of this email is to inform you we believe we have fulfilled this CSR "+
                                        //               "to your satisfaction.  If you will kindly confirm this is the case, "+
                                        //               "we will consider this CSR fulfilled.";
                                    }

                                }
                                else if (((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord)))
                                {
                                    message.Body = " Valued customer:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Attached, please find a pick-up record from our Soil Receiving Dept. which details the carts that just arrived from your hotel.  This email was generated by an automated information system within minutes of the final cart being scaled-in.  This email account is not monitored.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Key Account Manager & Vice President jake.spielman@tendercarelaundry.com (847) 809-2428 cellular  \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Production Manager reyes.chavez @tendercarelaundry.com (773) 650-6777 cellular  \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular ";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew))
                                {
                                    message.Body = " Valued customer:" +
                                                    "\n"+
                                                    "\n" +
                                                    "\n" +
                                                    "Attached, please find a delivery manifest from our Clean Shipping Dept. which details the carts and the items contained on your next delivery.  This email was generated by an automated information system just prior to your shipment departing our plant.  Depending on distance, traffic, and dock conditions, this email will arrive some amount of time ahead of your linens.  This email account is not monitored.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                     "Key Account Manager & Vice President jake.spielman@tendercarelaundry.com (847) 809-2428 cellular  \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Production Manager reyes.chavez @tendercarelaundry.com (773) 650-6777 cellular  \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular ";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.CartTracking) || (this.ReportName == ReportNameEnum.CartTrackingReportCTR))
                                {
                                    message.Body = " Valued customer:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Attached, please find a cart tracking report which details the exchange carts that are currently at your hotel.  This email was generated by an automated information system commencing daily at 05:00:00 CST.  This email account is not monitored.  If you ever need extra carts, or need us to pick up unnecessary carts, please just ask.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Key Account Manager & Vice President jake.spielman@tendercarelaundry.com (847) 809-2428 cellular  \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Production Manager reyes.chavez @tendercarelaundry.com (773) 650-6777 cellular  \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular ";

                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.DirectTransferPU) || (this.ReportName == ReportNameEnum.DirectTransferDM))
                                {
                                    message.Body = "Valued customer:" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "Tender Care carts are not assigned to any particular hotel meaning any cart can go to any hotel at any time.  We do track the current location of every cart at all times."+
                                                    "\n" +
                                                    "The vast majority of carts picked up contain soiled linen. They are scaled-in as soon as they arrive at our plant."+
                                                    "\n" +
                                                    "Similarly, the vast majority of carts we deliver are filled with clean linen.  They are scaled-out as they leave our plant."+
                                                    "\n" +
                                                    "Every day customers request additional empty carts.  Every day customers request we remove empty carts."+
                                                    "\n"+
                                                    "It is always our pleasure to fulfill all such requests."+
                                                    "\n"+
                                                    "Please consider the attached email your receipt for the small minority of carts our drivers picked up from one hotel for direct transfer to another hotel. "+
                                                    "\n"+
                                                    "If you have any questions with respect to the foregoing, please do not hesitate to contact us at any time."+
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                     "Key Account Manager & Vice President jake.spielman@tendercarelaundry.com (847) 809-2428 cellular  \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Production Manager reyes.chavez @tendercarelaundry.com (773) 650-6777 cellular  \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular ";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);

                                }
                                else if (this.ReportName == ReportNameEnum.RetiredCartWarning)
                                {
                                    //attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    //message.Attachments.Add(attachment);
                                }
                                else
                                {
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);

                                }

                                string port = BL.SystemSettings.SystemSettingsSelectValue(
                                    Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);


                                //Added by Umesh for testing the mail body
                                ////message.Body = "This is test body";

                                if (!string.IsNullOrEmpty(port))
                                {
                                    if (!string.IsNullOrEmpty(mailServer))
                                    {
                                        System.Net.Mail.SmtpClient smtpClient =
                                            new System.Net.Mail.SmtpClient(mailServer, Convert.ToInt32(port));

                                        int enalbeSsl = Convert.ToInt32(
                                            BL.SystemSettings.SystemSettingsSelectValue(
                                            Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType)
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
                                        ////written by Ravi K on 15th Feb 2013 to check the Log Reflection 
                                        ////for multiple emails.
                                        //bool EmailSentStatus = false;
                                        try
                                        {
                                            //Commented by Ravi K on 26th Dec 2013 as per the concern raised by richard
                                            //in displaying "sending" before confirming the email sending message and
                                            //This functionality might be required to be uncommented in future.
                                            //if (lblEmailSentAtValue.Text != "Email never sent")
                                            //{                                            
                                            //    if (MessageBox.Show("This email was Sent for the 1st Time at "
                                            //        + lblEmailSentAtValue.Text + " \nSend this email AGAIN? ", "Email Status Check"
                                            //        , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                                            //    {
                                            //        smtpClient.Send(message);
                                            //        DeliveryStatus = "Delivered";
                                            //    }
                                            //    else 
                                            //    {
                                            //        this.operation = OperationEnum.Cancelled;
                                            //    }
                                            //}
                                            //else
                                            //{
                                            //Implemented the below if condition as per the concern rasied by 
                                            //Richard on the display of Sending before confirming the email sent status
                                            //by ravi k on 26th Dec 2013.
                                            if (IsEmailSendingStatus)
                                            {
                                                //Added by Umesh on 23/01/2023
                                                var test = message.Subject.Split(' ');
                                                var testDMNumberFrom = test[test.Length-1].ToString() + ".pdf";
                                                var testfilePath = this.filePath.Split('\\');
                                                var testDMFileName = testfilePath[testfilePath.Length - 1].ToString();
                                                var testDMFileNameWithCustCode = testDMFileName.Split(' ');
                                                testDMFileName = testDMFileNameWithCustCode[0].ToString() + ".pdf";
                                                var test2 = testDMFileName.Split('_');
                                                testDMFileName = test2[0].ToString() + ".pdf";
                                                string strLogFileName = "C:\\tcis\\" + " EmailFailedLog" + " .txt";

                                                StringBuilder sb = new StringBuilder();
                                                sb.Append("DM Number from Subject " + testDMNumberFrom + " , DM number from file" + testDMFileName + DateTime.Now);

                                                //if (File.Exists(strLogFileName))
                                                //{
                                                //    File.Delete(strLogFileName);
                                                //}
                                                File.AppendAllText(strLogFileName, Convert.ToString(sb));
                                                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                                                {
                                                    smtpClient.Send(message);
                                                    DeliveryStatus = "Delivered";
                                                    this.operation = OperationEnum.EmailSent;

                                                }
                                                //else
                                                //{
                                                //    DeliveryStatus = "Cancelled";
                                                //    this.operation = OperationEnum.Cancelled;
                                                //}

                                                else if (this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU || this.ReportName == ReportNameEnum.RetiredCartWarning)
                                                {
                                                    smtpClient.Send(message);
                                                    DeliveryStatus = "Delivered";
                                                    this.operation = OperationEnum.EmailSent;

                                                }
                                                else
                                                {
                                                    if (testDMNumberFrom == testDMFileName)
                                                    {
                                                        smtpClient.Send(message);
                                                        DeliveryStatus = "Delivered";
                                                        this.operation = OperationEnum.EmailSent;

                                                    }
                                                    else
                                                    {
                                                        DeliveryStatus = "Cancelled";
                                                        this.operation = OperationEnum.Cancelled;
                                                        //Added  by Umesh on 25/02/2025
                                                        this.reportName = ReportNameEnum.DMErroWarning;
                                                        SendWarningMail();

                                                    }
                                                }


                                            }
                                            else
                                            {
                                                DeliveryStatus = "Cancelled";
                                                this.operation = OperationEnum.Cancelled;
                                            }
                                            //}
                                            if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                                            {
                                                FillListForCSR();
                                            }
                                            else if(this.reportName == ReportNameEnum.RetiredCartWarning){

                                            }
                                            else
                                            {
                                                FillList();
                                                FillBCCList();
                                            }

                                        }
                                        catch (SmtpFailedRecipientsException smtpex)
                                        {
                                            MessageBox.Show(smtpex.Message);
                                            //for (int i = 0; i < smtpex.InnerExceptions.Length; i++)
                                            //{
                                            //    SmtpStatusCode status = smtpex.InnerExceptions[i].StatusCode;
                                            //    if (status == SmtpStatusCode.MailboxBusy ||
                                            //        status == SmtpStatusCode.MailboxUnavailable)
                                            //    {
                                            //        Console.WriteLine("Delivery failed - retrying in 5 seconds.");
                                            //        System.Threading.Thread.Sleep(5000);
                                            //        smtpClient.Send(message);
                                            //    }
                                            //    else
                                            //    {
                                            //        Console.WriteLine("Failed to deliver message to {0}",
                                            //            smtpex.InnerExceptions[i].FailedRecipient);
                                            //    }
                                            //}
                                            this.operation = OperationEnum.SendingFailed;
                                            if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                                            {
                                                FillListForCSR();
                                            }
                                            else
                                            {
                                                FillList();

                                            }
                                            FillBCCList();
                                        }

                                        // log entry to email log
                                        this.LogEmail();

                                        //BackgroundWorker 
                                        if (bw != null)
                                        {
                                            bw.WorkerSupportsCancellation = true;
                                            bw.CancelAsync();
                                            bw.Dispose();
                                        }

                                        bw = new BackgroundWorker();
                                        bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                                        bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                                        bw.RunWorkerAsync();
                                        //written by Ravi K on 19th Dec 2012 to display a confirmation for the Email sent.
                                        //Commented By Ravi on 28th Dec 2012 to Avoid Application Restart after sending Email.
                                        //As the user is also required to print the DM Report.
                                        //if (MessageBox.Show("Email sent successfully.","Email Sent Status",
                                        //MessageBoxButtons.OK,MessageBoxIcon.Information) == DialogResult.OK)
                                        //{
                                        //    appRestartOnEmailSentStatus();
                                        //}
                                    }
                                    else
                                    {
                                        MessageBox.Show("Please specify outgoing email " +
                                            "server in System -> Settings.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Please specify outgoing email " +
                                        "server port number in System -> Settings.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please specify UserName in System -> Settings.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please specify from email id in System -> Settings.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please specify display name in System -> Settings.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select email id.");
                }
            }
            catch (SmtpException ex)
            {
                if (ex.ToString().Contains("The operation has timed out."))
                {
                    MessageBox.Show("Can not send email using the port " +
                        "mentioned in System -> Settings.");
                }
                else if (ex.ToString().Contains("The SMTP server requires a secure connection " +
                    "or the client was not authenticated"))
                {
                    MessageBox.Show("The SMTP server requires a secure " +
                        "connection or the client was not authenticated. " +
                        "Please check settings in System -> Settings.");
                }
                else if (ex.ToString().Contains("Server does not support secure connections"))
                {
                    MessageBox.Show("The SMTP server does not supports a secure connection. " +
                                           "Please check settings in System -> Settings.");
                }
                else
                {
                    MessageBox.Show("Email needs authentication. Please confrim username " +
                        "and password in System -> Settings.");
                }
                DeliveryStatus = "Failed";
                InnerException = "SMTP Failure:" + ex.InnerException.ToString();
                // log entry to email log
                this.LogEmail();
                this.operation = OperationEnum.SendingFailed;
                if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                {
                    FillListForCSR();
                }
                else
                {
                    FillList();

                }
                FillBCCList();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);

                // log entry to email log
                DeliveryStatus = "Failed";
                InnerException = "General:" + ex.InnerException.ToString();
                this.LogEmail();
                this.operation = OperationEnum.SendingFailed;
                if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                {
                    FillListForCSR();
                }
                else
                {
                    FillList();

                }
                FillBCCList();
            }
        }

        private void FetchSelectedEmailIdsFromlist()
        {

        }

        /// <summary>
        /// Modified By: Ravi K     Date: 14th Feb 2013
        /// Remarks: Added Conversion for Date time being displayed 
        ///          for the Email sent value as it reflected the seconds as well.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if ((dtEmailDate != null) && (dtEmailDate.Rows.Count > 0))
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dtEmailDate.Rows[0]["CreatedDate"])))
                {
                    if(dtEmailDate.Rows[0]["DeliveryStatus"].ToString() == "Delivered"){
                        lblEmailSentAtValue.Text = Convert.ToString(Convert.ToDateTime(dtEmailDate.Rows[0]["CreatedDate"])
                            .ToString("MM/dd/yyyy H:mm"));

                    }
                    else
                    {
                        lblEmailSentAtValue.Text = "Email never sent";
                    }
                }
                else
                {
                    lblEmailSentAtValue.Text = "Email never sent";
                }
            }
            else
            {
                lblEmailSentAtValue.Text = "Email never sent";
            }
        }

        void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSingleManifest(this.dMNumber);
        }

        /// <summary>
        /// Function will check if current email is already logged.
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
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
        /// Function will fill list with email ids.
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi          Date : 27th & 28th Feb 2013
        /// Mod Reason  : Added a Column to for displaying the email 
        ///               status on the basis of progress in the process
        ///               of Email Sending.
        /// Modified By : Ravi          Date : 21st Nov 2013
        /// Remarks: Added foreeach loop to set the status with respect to
        ///          Delivery status of the email and validation for Grid Count.
        /// </summary>
        private void FillList()
        {
            DataTable dtEmailIDs = new DataTable();

            //if (this.dgvDivisions.Rows.Count == 0)
            //{
            dtEmailIDs = BL.Customer.GetEmailIDsInDatatable(this.customerID);


            //Added by Umesh on 22/09/2023
            dtEmailIDs = BL.Customer.GetEmailIdsForSelectedCustomerAndReport(this.customerID, this.reportName);

            //Added by Umesh on 23/04/2023 for getting mail ids from report enabled form
            //Get the reportName from parent form for filtering 
            //filterout the records with below row filter for reportid =1 and 
            //Get the data in same format as customerEmail

            //dtEmailIDs = BL.Common.GetEmailIdsWithFilterOut(this.customerID, this.divisionID,"report1");

            DataView dvFilter = dtEmailIDs.DefaultView;
            if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
            {
                dtEmailIDs = dvFilter.ToTable();
            }
            else
            {
                dvFilter.RowFilter = "CustomerDivisionID in (" + this.divisionID + ")";
                dtEmailIDs = dvFilter.ToTable();
            }

            //this.dgvDivisions.Rows.Clear();
            //}
            //Written By Ravi on 10th April 2013 as per the changes done for Checking Report Emailing Status
            this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.divisionID);
            //to Check if the Report is to be emailed to Customer.

            if (CheckReportEmailingStatus())
            {
                if (this.dgvDivisions.Rows.Count == 0)
                {
                    foreach (DataRow dtRow in dtEmailIDs.Rows)
                    {

                        this.dgvDivisions.Rows.Add();
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["chkChecked"].Value = true;
                        this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                            Cells["txtEmailID"].Value = dtRow["EmailID"];
                    }

                }

                if (this.operation == OperationEnum.SendEmail)
                {
                    foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                    {
                        dgvEmailListRow.Cells["txtEmailStatus"].Value = "Sending";
                        dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
                    }
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                    //    Cells["txtEmailStatus"].Value = "Sending";
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
                    //Color.Blue;
                }
                else if (this.operation == OperationEnum.EmailSent)
                {
                    foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                    {
                        dgvEmailListRow.Cells["txtEmailStatus"].Value = "Delivered";
                        dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                    }
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                    //    Cells["txtEmailStatus"].Value = "Delivered";
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
                    //Color.Green;
                }
                else if (this.operation == OperationEnum.SendingFailed)
                {
                    foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                    {
                        dgvEmailListRow.Cells["txtEmailStatus"].Value = "Failed";
                        dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
                    }
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                    //    Cells["txtEmailStatus"].Value = "Failed";
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
                    //Color.Red;
                }
                else
                {
                    //written by Ravi K to display the status if the email is already delivered
                    //previously.
                    if (this.lblEmailSentAtValue.Text != "Email Never Sent")
                    {
                        foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                        {
                            dgvEmailListRow.Cells["txtEmailStatus"].Value = "Delivered";
                            dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
                        }
                    }
                    else
                    {
                        foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                        {
                            dgvEmailListRow.Cells["txtEmailStatus"].Value = "Pending";
                        }
                    }
                    //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                    //    Cells["txtEmailStatus"].Value = "Pending";
                }
                //}
            }
            else
            {
                if (!string.IsNullOrEmpty(BCCEmailID))
                {
                    string emailIDs = string.Empty;
                    emailIDs = this.BCCEmailID;
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }
                }
                else if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
                {

                }
            }

            if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent) ||
                (this.operation == OperationEnum.SendingFailed)))
            {
                FillBCCList();
            }
        }


        private void FillListForCSR()
        {
            DataTable dtEmailIDs = new DataTable();

            // Retrieve email IDs based on conditions
            if (CheckIfTheReportIsEnabledForCustomer())
            {
                if (CheckIfCSRMailEnabledForCustomer())
                {
                    dtEmailIDs = BL.Customer.GetCustomerEmailSelectForCustomerAndDivision(this.customerID, this.divisionID);
                }
                else
                {

                }
                //commented by Umesh on 26th Nov for disabling the CSR mails
                //dtEmailIDs = BL.Customer.GetCustomerEmailSelectForCustomerAndDivision(this.customerID, this.divisionID);
            }
            else if (!string.IsNullOrEmpty(BCCEmailID))
            {
                string emailIDs = this.BCCEmailID;
                string[] recID = emailIDs.Split(',');
                this.receipientEmailIDs = recID.Select(strID => Convert.ToString(strID)).ToArray();
                return; // Exit early if BCC email IDs are set
            }
            else if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
            {
                return; // Exit early if specific report names are matched
            }
            else
            {
                // Handle other cases or return if no data needs to be processed
                return;
            }

            // Populate DataGridView
            if (this.dgvDivisions.Rows.Count == 0)
            {
                foreach (DataRow dtRow in dtEmailIDs.Rows)
                {
                    int rowIndex = this.dgvDivisions.Rows.Add();
                    DataGridViewRow dgvRow = this.dgvDivisions.Rows[rowIndex];
                    dgvRow.Cells["chkChecked"].Value = false;
                    dgvRow.Cells["txtEmailID"].Value = dtRow["EmailID"];
                }
            }

            // Set email status based on operation
            string statusText = "Pending"; // Default status text
            Color statusColor = Color.Black; // Default status color

            switch (this.operation)
            {
                case OperationEnum.SendEmail:
                    statusText = "Sending";
                    statusColor = Color.Blue;
                    break;
                case OperationEnum.EmailSent:
                    statusText = "Delivered";
                    statusColor = Color.Green;
                    break;
                case OperationEnum.SendingFailed:
                    statusText = "Failed";
                    statusColor = Color.Red;
                    break;
                default:
                    // Set status to "Delivered" if email was sent previously
                    if (this.lblEmailSentAtValue.Text != "Email never sent")
                    {
                        statusText = "Delivered";
                        statusColor = Color.Green;
                    }
                    break;
            }

            // Apply status to all rows
            foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
            {
                dgvEmailListRow.Cells["txtEmailStatus"].Value = statusText;
                dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = statusColor;
                dgvEmailListRow.Cells["chkChecked"].Value = false;

            }

            //foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
            //{
            //    dgvEmailListRow.Cells["chkChecked"].Value = false;
            //}

            // Fill BCC list if not in specific operations
            if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent) ||
                  (this.operation == OperationEnum.SendingFailed)))
            {
                //foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
                //{
                //    dgvEmailListRow.Cells["chkChecked"].Value = false;
                //}
                FillBCCList();


            }
        }


        //private void FillListForCSR()
        //{
        //    DataTable dtEmailIDs = new DataTable();

        //    //if (this.dgvDivisions.Rows.Count == 0)
        //    //{
        //    //dtEmailIDs = BL.Customer.GetEmailIDsInDatatable(this.customerID);

        //    dtEmailIDs = BL.Customer.GetCustomerEmailSelectForCustomerAndDivision(this.customerID,this.divisionID);

        //    //Added by Umesh on 22/09/2023
        //    //Enable this if they are ok with matrix setting
        //    //dtEmailIDs = BL.Customer.GetEmailIdsForSelectedCustomerAndReportForCSR(this.customerID, this.reportName, this.divisionID);

        //    //Added by Umesh on 23/04/2023 for getting mail ids from report enabled form
        //    //Get the reportName from parent form for filtering 
        //    //filterout the records with below row filter for reportid =1 and 
        //    //Get the data in same format as customerEmail

        //    //dtEmailIDs = BL.Common.GetEmailIdsWithFilterOut(this.customerID, this.divisionID,"report1");

        //    //DataView dvFilter = dtEmailIDs.DefaultView;
        //    //if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
        //    //{
        //    //    dtEmailIDs = dvFilter.ToTable();
        //    //}
        //    //else
        //    //{
        //    //    dvFilter.RowFilter = "CustomerDivisionID in (" + this.divisionID + ")";
        //    //    dtEmailIDs = dvFilter.ToTable();
        //    //}

        //    //this.dgvDivisions.Rows.Clear();
        //    //}
        //    //Written By Ravi on 10th April 2013 as per the changes done for Checking Report Emailing Status
        //    this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.divisionID);
        //    //to Check if the Report is to be emailed to Customer.

        //    //by default now its return true
        //    if (CheckIfTheReportIsEnabledForCustomer())
        //    {
        //        if (this.dgvDivisions.Rows.Count == 0)
        //        {
        //            foreach (DataRow dtRow in dtEmailIDs.Rows)
        //            {

        //                this.dgvDivisions.Rows.Add();
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["chkChecked"].Value = true;
        //                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //                    Cells["txtEmailID"].Value = dtRow["EmailID"];
        //            }

        //        }

        //        if (this.operation == OperationEnum.SendEmail)
        //        {
        //            foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
        //            {
        //                dgvEmailListRow.Cells["txtEmailStatus"].Value = "Sending";
        //                dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Blue;
        //            }
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //            //    Cells["txtEmailStatus"].Value = "Sending";
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
        //            //Color.Blue;
        //        }
        //        else if (this.operation == OperationEnum.EmailSent)
        //        {
        //            foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
        //            {
        //                dgvEmailListRow.Cells["txtEmailStatus"].Value = "Delivered";
        //                dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //            }
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //            //    Cells["txtEmailStatus"].Value = "Delivered";
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
        //            //Color.Green;
        //        }
        //        else if (this.operation == OperationEnum.SendingFailed)
        //        {
        //            foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
        //            {
        //                dgvEmailListRow.Cells["txtEmailStatus"].Value = "Failed";
        //                dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Red;
        //            }
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //            //    Cells["txtEmailStatus"].Value = "Failed";
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailStatus"].Style.ForeColor =
        //            //Color.Red;
        //        }
        //        else
        //        {
        //            //written by Ravi K to display the status if the email is already delivered
        //            //previously.
        //            if (this.lblEmailSentAtValue.Text != "Email Never Sent")
        //            {
        //                foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
        //                {
        //                    dgvEmailListRow.Cells["txtEmailStatus"].Value = "Delivered";
        //                    dgvEmailListRow.Cells["txtEmailStatus"].Style.ForeColor = Color.Green;
        //                }
        //            }
        //            else
        //            {
        //                foreach (DataGridViewRow dgvEmailListRow in this.dgvDivisions.Rows)
        //                {
        //                    dgvEmailListRow.Cells["txtEmailStatus"].Value = "Pending";
        //                }
        //            }
        //            //this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
        //            //    Cells["txtEmailStatus"].Value = "Pending";
        //        }
        //        //}
        //    }
        //    else
        //    {
        //        if (!string.IsNullOrEmpty(BCCEmailID))
        //        {
        //            string emailIDs = string.Empty;
        //            emailIDs = this.BCCEmailID;
        //            string[] recID = emailIDs.Split(',');
        //            this.receipientEmailIDs = new string[recID.Length];
        //            int i = 0;
        //            foreach (string strID in recID)
        //            {
        //                this.receipientEmailIDs[i] = Convert.ToString(strID);
        //                i++;
        //            }
        //        }
        //        else if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
        //        {

        //        }
        //    }

        //    if (!((this.operation == OperationEnum.SendEmail) || (this.operation == OperationEnum.EmailSent) ||
        //        (this.operation == OperationEnum.SendingFailed)))
        //    {
        //        FillBCCList();
        //    }
        //}


        //private string GetEMailIdsForSelectedCustomerAndReport()
        //{
        //    string EmailIds = string.Empty;
        //    dtReportEmailingStatus = BL.Customer.GetEmailIdsForSelectedCustomerAndReport(this.CustomerID,
        //        this.ReportName);
        //    return EmailIds;
        //} 


        private bool CheckIfTheReportIsEnabledForCustomer()
        {
            bool reportStatus = true;

            //commented by Umesh on 04/12/2024 for disabling it all customers
            dtReportEmailingStatus = BL.Customer.SelectSingleCustomersToEmailByReportNameNew(this.CustomerID,
                this.ReportName.ToString(), this.DivisionID);


            return reportStatus;
        }

        private bool CheckIfCSRMailEnabledForCustomer()
        {
            string val = BL.SystemSettings.SystemSettingsSelectValue(
          VC.ToString(Enums.SystemSettingsEnum.CSRClientMails), false);

            if (val == "0")
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Created By: Ravi    Date: 15th Mar 2013
        /// Remarks: Method returns a boolean value to check if the particular report is 
        ///          allowed to be emailed to the customer.
        /// </summary>
        /// <returns></returns>
        private bool CheckReportEmailingStatus()
        {

            //dtReportEmailingStatus = BL.Customer.SelectSingleCustomer(this.CustomerID);
            dtReportEmailingStatus = BL.Customer.SelectSingleCustomerToEmailByReportName(this.CustomerID,
                this.ReportName.ToString(), this.DivisionID);
            bool EmailReport = false;
            int i = 0;
            try
            {
                if (dtReportEmailingStatus.Rows.Count > 0 && dtReportEmailingStatus.Rows != null)
                {
                    if (Convert.ToString(dtReportEmailingStatus.Rows[i]["ReportName"]) == this.ReportName.ToString())
                    {

                        foreach (DataRow dr in dtReportEmailingStatus.Rows)
                        {


                        }


                        foreach (DataColumn dtColumn in dtReportEmailingStatus.Columns)
                        {
                            string divisionColumnName = string.Empty;
                            if (dtColumn.ColumnName.Contains("FAndB"))
                            {
                                divisionColumnName = dtColumn.ColumnName.Replace("FAndB", "F&B");
                            }
                            else 
                            {
                                divisionColumnName = dtColumn.ColumnName.ToString();
                            }
                            

                            if ((divisionColumnName == this.DivisionName)
                                && (Convert.ToBoolean((dtReportEmailingStatus.Rows[i][dtColumn.ColumnName].ToString()))))
                            {

                                EmailReport = true;
                                break;
                            }
                            else
                            {
                                EmailReport = false;
                            }
                        }
                    }
                    i++;
                }
                else
                {
                    if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
                    {
                        BL.EventLog.LogEntryForView(TransactionTypeEnum.Reports, this.isPickupNumber, "ReportName : " + ReportName);
                    }
                    else
                    {
                        BL.EventLog.LogEntryForView(TransactionTypeEnum.Reports, this.DMNumber, "ReportName : " + ReportName);
                    }
                }
                //Added by Umesh on 
                if (this.reportName == ReportNameEnum.DirectTransferPU || this.reportName == ReportNameEnum.DirectTransferDM)
                {
                    EmailReport = true;
                }

                if (this.reportName == ReportNameEnum.CustomerServiceRequest )
                {
                    EmailReport = true;
                }

            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return EmailReport;
        }

        DataTable dtEmailDate;

        public void UpdateDateLabel()
        {
            if (this.ReportName == ReportNameEnum.ISPickupRecord)
            {
                dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSinglePickUp(this.isPickupNumber);
            }
            else if (this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU || this.ReportName == ReportNameEnum.RetiredCartWarning)
            {

            }
            else if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
            {
                //dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSingleManifest(this.CSRNumber);
            }
            else
            {
                dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSingleManifest(this.dMNumber);
            }

            if ((dtEmailDate != null) && (dtEmailDate.Rows.Count > 0))
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dtEmailDate.Rows[0]["CreatedDate"])))
                {
                    lblEmailSentAtValue.Text =
                        Convert.ToString(Convert.ToDateTime(dtEmailDate.Rows[0]["CreatedDate"]).ToString("MM/dd/yyyy H:mm"));
                }
                else
                {
                    lblEmailSentAtValue.Text = "Email never sent";
                }
            }
            else
            {
                lblEmailSentAtValue.Text = "Email never sent";
            }
        }

        /// <summary>
        /// Written By: Ravi K      Date:19th Dec 2012
        /// Comments: to Restart the application after sending the Email to the respective receipents.
        /// Modified By: Ravi K      Date:04th Mar 2013
        /// Comments: To provide user the choice of Restarting the application
        /// </summary>
        private void appRestartOnEmailSentStatus()
        {
            try
            {
                if (!(this.lblEmailSentAtValue.Text == "Email never sent"))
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
                                // process was terminating or can't be terminated - deal with it
                            }
                            catch (InvalidOperationException invalidException)
                            {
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

        /// Created By : Ravi          Date : 28th Feb 2013
        /// Remarks  : created a function to add and display the BCC Email Header 
        ///            as a row Header in the Email List
        private void AddBCCRowHeader()
        {
            if (this.operation != OperationEnum.EmailSent)
            {
                dgvDivisions.Rows.Add();
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                        Cells["chkChecked"].Value = false;
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                        Cells["chkChecked"].ReadOnly = true;
                dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value = "BCC Email";
            }
            int i = 0;
            foreach (DataGridViewRow dgvDivRow in dgvDivisions.Rows)
            {
                if (dgvDivisions.Rows[i].Cells["txtEmailID"].Value.ToString() == "BCC Email")
                {
                    DataGridViewCellStyle style = new DataGridViewCellStyle();
                    style.Font = new Font(dgvDivisions.Font, FontStyle.Bold);
                    dgvDivRow.DefaultCellStyle = style; // sets Row Style to Bold
                }
                i++;
            }

            this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                    Cells["txtEmailStatus"].Value = string.Empty;
        }

        /// Created By : Ravi          Date : 28th Feb 2013
        /// Remarks  : created a function to add and display the CC Email Header 
        ///            as a row Header in the Email List
        private void AddCCRowHeader()
        {
            //Added below if condition by Ravi K on 28th Nov 2013 to Avoid the CC Email 
            //row getting added at the botom of the list
            if (this.operation != OperationEnum.EmailSent)
            {
                this.dgvDivisions.Rows.Add();
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["chkChecked"].Value = false;
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                        Cells["chkChecked"].ReadOnly = false;
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].Cells["txtEmailID"].Value = "CC Email";
                this.dgvDivisions.Rows[this.dgvDivisions.Rows.Count - 1].
                        Cells["txtEmailStatus"].Value = "Delivered";
            }

            int i = 0;
            foreach (DataGridViewRow dgvCC in dgvDivisions.Rows)
            {
                if (this.dgvDivisions.Rows[i].Cells["txtEmailID"].Value.ToString() == "CC Email")
                {
                    DataGridViewCellStyle style = new DataGridViewCellStyle();
                    style.Font = new Font(dgvDivisions.Font, FontStyle.Bold);
                    dgvCC.DefaultCellStyle = style; // sets Row Style to Bold                   
                }
                i++;
            }
        }

        /// Created By : Ravi          Date : 28th Feb 2013
        /// Remarks  : created a function to call the functions which are tentative to be reused
        ///            in other operations of the email sending process
        private void FillBCCList()
        {

            AddBCCRowHeader();
            GetBCCEmailIDs();

            AddCCRowHeader();
            FillCCList();
        }

        /// Created By : Ravi          Date : 28th Feb 2013
        /// Remarks  : created a function to add and display the CCC Email 
        ///            after the CC Email Header
        private void FillCCList()
        {
            GetCCEmailIDs();
        }
        #endregion Functions

        #region Events

        private void SelectEmailIDsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.UpdateDateLabel();
                if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                {
                    this.FillListForCSR();
                }
                else
                {
                    this.FillList();

                }

                if (this.dgvDivisions.Rows.Count > 0)
                {
                    this.chkCheckUncheck.Checked = true;

                    if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                    {
                        this.chkCloseOpen.Checked = false;
                    }
                    foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                    {
                        if (!((dgvRow.Cells[1].Value == "BCC Email") || (dgvRow.Cells[1].Value == "CC Email")))
                        {
                            dgvRow.Cells["chkChecked"].Value = true;
                        }
                        else
                        {
                            dgvRow.Cells["chkChecked"].ReadOnly = false;
                            dgvRow.Cells["chkChecked"].Value = false;
                            dgvRow.Cells["chkChecked"].ReadOnly = true;
                        }
                    }
                }
                this.btnClose.Enabled = false;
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
                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                {
                    this.SendEmail();
                }
                else
                {
                    this.SendEmail_Refactor();
                }


                if (!this.chkCloseOpen.Checked)
                {
                    this.Close();
                }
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

        private void SelectEmailIDsForm_KeyDown(object sender, KeyEventArgs e)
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

        /// <summary>
        /// Modified By: Ravi K     Date: 14th Feb 2013
        /// Remarks: Added an if condition to validate the selection when the Check All 
        ///          and Uncheck All if checked.
        private void chkCheckUncheck_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int bccRowIndex = 0;
                int ccRowIndex = 0;

                if (!this.manualChange)
                {
                    int i = dgvDivisions.Rows.Count;
                    if (this.chkCheckUncheck.Checked)
                    {

                        foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                        {
                            if (bccRowIndex > 0)
                            {
                                if (dgvRow.Cells["txtEmailID"].Value == "BCC Email")
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;
                                    bccRowIndex = dgvRow.Index;
                                    //i++;
                                    //dgvRow.Cells["chkChecked"].Value = true;
                                }
                                else if (dgvRow.Cells["txtEmailID"].Value == "CC Email")
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;
                                    bccRowIndex = 0;
                                    ccRowIndex = dgvRow.Index;
                                    //i++;
                                    //dgvRow.Cells["chkChecked"].Value = true;
                                }
                                else
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;
                                    bccRowIndex++;
                                }
                            }
                            else if (ccRowIndex > 0)
                            {
                                if (dgvRow.Cells["txtEmailID"].Value == "CC Email")
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;
                                    //ccRowIndex = dgvRow.Index;
                                    //i++;
                                    //dgvRow.Cells["chkChecked"].Value = true;
                                }
                                else
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;

                                }
                                ccRowIndex++;
                            }
                            else
                            {
                                if (!((dgvRow.Cells["txtEmailID"].Value == "BCC Email") ||
                                    (dgvRow.Cells["txtEmailID"].Value == "CC Email")))
                                {
                                    dgvRow.Cells["chkChecked"].Value = true;
                                    // i++;
                                }

                            }
                        }

                        this.chkCheckUncheck.Text = "Uncheck All";
                    }
                    else
                    {
                        foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                        {
                            if (!((dgvRow.Cells["txtEmailID"].Value == "BCC Email") ||
                                (dgvRow.Cells["txtEmailID"].Value == "CC Email")))
                            {
                                dgvRow.Cells["chkChecked"].Value = false;
                                //i++;
                            }
                            else if (dgvRow.Cells["txtEmailID"].Value == "BCC Email")
                            {
                                dgvRow.Cells["chkChecked"].Value = false;
                                //i++;
                                //dgvRow.Cells["chkChecked"].Value = false;
                            }
                            else if (dgvRow.Cells["txtEmailID"].Value == "CC Email")
                            {
                                dgvRow.Cells["chkChecked"].Value = false;
                                //i++;
                                //dgvRow.Cells["chkChecked"].Value = false;
                            }
                        }

                        this.chkCheckUncheck.Text = "Check All";
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvDivisions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
            //    this.dgvDivisions.CommitEdit(context);

            //    if (e.ColumnIndex == 0)
            //    {
            //        if (dgvDivisions.CurrentCell is System.Windows.Forms.DataGridViewCheckBoxCell)
            //        {
            //            foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
            //            {
            //                if (Convert.ToBoolean(dgvRow.Cells["chkChecked"].Value) != true)
            //                {
            //                    this.chkCheckUncheck.Checked = false;
            //                    break;
            //                }
            //                else
            //                {
            //                    //this.chkCheckUncheck.Checked = true;
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        #endregion Events
        bool manualChange = false;

        private void dgvDivisions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int bccRowIndex = 0;
                int ccRowIndex = 0;

                DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
                this.dgvDivisions.CommitEdit(context);

                if (e.ColumnIndex == 0)
                {
                    if (dgvDivisions.CurrentCell is System.Windows.Forms.DataGridViewCheckBoxCell)
                    {
                        foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                        {
                            if (Convert.ToBoolean(dgvRow.Cells["chkChecked"].Value) != true)
                            {
                                this.manualChange = true;
                                this.chkCheckUncheck.Text = "Check All";
                                this.chkCheckUncheck.Checked = false;

                                if (dgvRow.Cells["txtEmailID"].Value == "BCC Email")
                                {
                                    bccRowIndex = dgvRow.Index;
                                }

                                if (dgvRow.Cells["txtEmailID"].Value == "CC Email")
                                {
                                    ccRowIndex = dgvRow.Index;
                                }
                                //break;
                            }
                            else
                            {
                                this.manualChange = false;
                                this.chkCheckUncheck.Text = "Check All";
                                //this.chkCheckUncheck.Checked = true;
                            }
                        }

                        //int rowIncrement =0;
                        //int i = dgvDivisions.Rows.Count;

                        foreach (DataGridViewRow dgvRow in this.dgvDivisions.Rows)
                        {
                            //int currentRowindex = dgvDivisions.CurrentRow.Index;

                            if (Convert.ToBoolean(dgvRow.Cells["chkChecked"].Value) != true)
                            {
                                if (dgvRow.Cells["txtEmailID"].Value == "BCC Email")
                                {
                                    bccRowIndex = dgvRow.Index;
                                    for (; bccRowIndex > 0; bccRowIndex++)
                                    {
                                        if (dgvDivisions.Rows[bccRowIndex].Cells["txtEmailID"].Value == "CC Email")
                                        {
                                            ccRowIndex = dgvRow.Index;
                                            break;
                                        }
                                        else
                                        {
                                            dgvRow.Cells["chkChecked"].Value = false;
                                            this.manualChange = true;
                                        }
                                    }
                                }
                                ////if (bccRowIndex > 0)
                                ////{
                                this.manualChange = false;
                                //}
                                //bccRowIndex++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void chkCheckUncheck_Click(object sender, EventArgs e)
        {
            try
            {
                //this.manualChange = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Written By: Ravi k      Date:20th Dec 2012
        /// Comments: To Call the common functions that are required to validate and send an Auto Email 
        /// at the first instance of generating a DM for by checking the Email Sent status. The email will 
        ///be sent from the ReportViewerForm itself when it is the First the DM the is being generated.
        /// </summary>
        public bool sendAutoEmail()
        {
            bool EmailSentStatus = false;
            this.UpdateDateLabel();

            if (lblEmailSentAtValue.Text == "Email never sent")
            {
                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                {
                    FillListForCSR();
                    EmailSentStatus = true;
                }
                else
                {
                    FillList();
                    SendEmail();
                    EmailSentStatus = true;
                }

               
            }
            return EmailSentStatus;

        }

        private void chkCloseOpen_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCloseOpen.Checked)
            {
                btnClose.Enabled = false;
            }
            else
            {
                btnClose.Enabled = true;
            }
        }

        private void getSMTPCredentials()
        {
            // Get mail server
             this.SMTPmailServer = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);

            // Get from eamil address
             this.SMTPfromAddress = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);

            // Get username
             this.SMTPusername = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.EmailUserName), false);

             this.SMTPpassword = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.EmailPassword), false);
            


        }
        //public void SendEmailNew()
        //{
        //    string emailIDs = string.Empty;
        //    string bccEmailIDs = string.Empty;
        //    string ccEmailIDs = string.Empty;
        //    bool IsEmailSendingStatus = false;

        //    try
        //    {
        //        //Implemented by Ravi K on 26th Dec 2013 to avoid the status of Sending before sending confirmation.
        //        if (this.lblEmailSentAtValue.Text != "Email never sent")
        //        {
        //            if (MessageBox.Show("This email was Sent for the 1st Time at "
        //                                        + lblEmailSentAtValue.Text + " \nSend this email AGAIN? ", "Email Status Check"
        //                                        , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        //            {
        //                IsEmailSendingStatus = true;
        //                this.operation = OperationEnum.SendEmail;
        //            }
        //        }
        //        else
        //        {
        //            IsEmailSendingStatus = true;
        //            this.operation = OperationEnum.SendEmail;
        //        }

        //        getSMTPCredentials();

        //        // Get email ids to send email
        //        emailIDs = this.GetToEmailIDs();

        //        // Get BCC email ids
        //        bccEmailIDs = this.GetBCCEmailIDs();

        //        //Added by Ravi K on 1th Feb 2013 to insert and show CC Recipient in the Email Log
        //        this.BCCEmailID = bccEmailIDs;

        //        // Get CC email ids
        //        ccEmailIDs = this.GetCCEmailIDs();

        //        //Added by Ravi K on 31st Jan 2013 to insert and show CC Recipient in the Email Log
        //        this.CCEmailID = ccEmailIDs;

        //        if (string.IsNullOrEmpty(emailIDs))
        //        {
        //            emailIDs = this.GetCCEmailIDs();
        //            string[] recID = emailIDs.Split(',');
        //            this.receipientEmailIDs = new string[recID.Length];
        //            int i = 0;
        //            foreach (string strID in recID)
        //            {
        //                this.receipientEmailIDs[i] = Convert.ToString(strID);
        //                i++;
        //            }
        //        }

        //        if (!string.IsNullOrEmpty(emailIDs))
        //        {
        //            // Perform mail settings
        //            string toAddress = emailIDs;
        //            string ccAddress = ccEmailIDs;
        //            string bccAddress = bccEmailIDs;


        //            if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
        //            {
        //                DataTable dtEmailIDs = BL.Customer.GetEmailIdsForSelectedCustomerAndReport(this.customerID, ReportNameEnum.DirectTransferReceipt);

        //                // Collect email addresses into a list
        //                List<string> emailAddresses = new List<string>();
        //                foreach (DataRow dRow in dtEmailIDs.Rows)
        //                {
        //                    emailAddresses.Add(dRow["EmailID"].ToString());
        //                }

        //                // Concatenate email addresses using comma as separator
        //                toAddress = string.Join(",", emailAddresses);
        //            }

        //            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

        //            string displayName = string.Empty;

        //            switch (this.ReportName)
        //            {
        //                case ReportNameEnum.ISNew:
        //                case ReportNameEnum.ISPickupRecord:
        //                case ReportNameEnum.DirectTransferPU:
        //                    displayName = BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup.ToString(), false);
        //                    break;

        //                case ReportNameEnum.DM:
        //                case ReportNameEnum.DMNew:
        //                case ReportNameEnum.DirectTransferDM:
        //                    displayName = BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest.ToString(), false);
        //                    break;

        //                case ReportNameEnum.CartTracking:
        //                case ReportNameEnum.CartTrackingReportCTR:
        //                    displayName = BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup.ToString(), false);
        //                    break;

        //                case ReportNameEnum.CustomerServiceRequest:
        //                    displayName = BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService.ToString(), false);
        //                    break;
        //            }

        //            // Default display name if none of the cases match
        //            if (string.IsNullOrEmpty(displayName))
        //            {
        //                displayName = BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayName.ToString(), false);
        //            } 
                    
        //            if (!string.IsNullOrEmpty(displayName))
        //            {
        //                if (!string.IsNullOrEmpty(this.SMTPfromAddress))
        //                {
        //                    if (!string.IsNullOrEmpty(this.SMTPusername))
        //                    {
        //                        System.Net.Mail.MailAddress FromEmail =
        //                            new System.Net.Mail.MailAddress(this.SMTPfromAddress.Trim(), displayName);
        //                        message.From = FromEmail;

        //                        //emailIDs = "";
        //                        if (emailIDs != bccEmailIDs)
        //                        {
        //                            if (!string.IsNullOrEmpty(emailIDs))
        //                            {
        //                                message.To.Add(toAddress);
        //                            }

        //                        }
        //                        else
        //                        {
        //                            //Temporarily Commented on 11th Mar 2013 as there is an exception raised 
        //                            //for the implementation of IS Report.
        //                            ////if (this.receipientEmailIDs[0] != "")
        //                            ////{
        //                            ////    System.Net.Mail.MailAddress ToEmail =
        //                            ////    new System.Net.Mail.MailAddress(this.receipientEmailIDs[0].Trim(), "Undisclosed-Recipients");
        //                            ////    message.To.Add(ToEmail);
        //                            ////}
        //                            message.To.Add(bccAddress);
        //                        }

        //                        if (!string.IsNullOrEmpty(ccAddress))
        //                        {
        //                            message.CC.Add(ccAddress.Trim());
        //                        }

        //                        if (!string.IsNullOrEmpty(bccAddress))
        //                        {
        //                            //message.Headers.Add("UndisclosedRecipients", bccEmailIDs.Trim());
        //                            message.Bcc.Add(bccAddress.Trim());
        //                        }
        //                        // 
        //                        //commmented this on 10 april 2013 by Ravi
        //                        //string divisionName = BL.CustomerDivision.GetCustomerDivision(this.divisionID);

        //                        //int newHrs = 0;

        //                        //if (this.amPm != "")
        //                        //{
        //                        //    if (this.amPm == "PM")
        //                        //    {
        //                        //        if (Convert.ToInt32(this.hrs) != 12)
        //                        //        {
        //                        //            newHrs = Convert.ToInt32(this.hrs) + 12;
        //                        //        }
        //                        //        else
        //                        //        {
        //                        //            newHrs = Convert.ToInt32(this.hrs);
        //                        //        }
        //                        //    }
        //                        //    else
        //                        //    {
        //                        //        newHrs = Convert.ToInt32(this.hrs);
        //                        //    }
        //                        //}
        //                        //string displayHrs = "00";

        //                        if (this.hrs.Length == 1)
        //                        {
        //                            this.Hrs = "0" + Convert.ToString(this.hrs);
        //                        }
        //                        else
        //                        {
        //                            this.Hrs = Convert.ToString(this.hrs);
        //                        }

        //                        //Written by Ravi K on 26th Dec 2013 to avoid the missing 0 for minutes
        //                        //when length of the mins value is 1.
        //                        if (this.mins.Length == 1)
        //                        {
        //                            this.mins = "0" + Convert.ToString(this.mins);
        //                        }
        //                        else
        //                        {
        //                            this.mins = Convert.ToString(this.mins);
        //                        }
        //                        //Written a new if Condition to Check if the Report is for Incoming Soil Pickup Record
        //                        //to change the subject as desired.
        //                        if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord))
        //                        {
        //                            //written the below line by Ravi K on 01st April 2013 to Remove spaces in 
        //                            //the Pickup Number before and After "-"
        //                            this.isPickupNumber = this.isPickupNumber.Replace(" ", "");
        //                            message.Subject = this.customerName + " " + this.LoadedCarts + "-" +
        //                                this.DivisionName + " " + this.PickUpTime
        //                                + " " + this.PickUpDate.ToString("MM/dd") + " " + this.ISPickupNumber;
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.DirectTransferDM)
        //                        {
        //                            message.Subject = this.customerName + " " + this.DirectTransferNumber + "_DM";
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.DirectTransferPU)
        //                        {
        //                            message.Subject = this.customerName + " " + this.DirectTransferNumber + "_PU";
        //                        }
        //                        else if ((this.ReportName

        //                            == ReportNameEnum.CustomerServiceRequest))
        //                        {
        //                            message.Subject = this.customerName + "- Customer Service Request : " + this.CSRNumber;
        //                            //"Test Customer 1- Customer Service Request :-CSR-100006"

        //                        }
        //                        else
        //                        {
        //                            message.Subject = this.customerName + " " +
        //                                (this.loadedCarts + this.emptyCarts) + "-" +
        //                                this.DivisionName + " " +
        //                                this.Hrs + ":" + this.mins + " " +
        //                                this.deliveryDateTime.ToString("MM/dd") + " " +
        //                                this.dMNumber;
        //                        }
        //                        System.Net.Mail.Attachment attachment;

        //                        //System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

        //                        if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
        //                        {
        //                            SetCustomerServiceRequestEmail(message);
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.ISNew || this.ReportName == ReportNameEnum.ISPickupRecord)
        //                        {
        //                            SetISNewOrPickupRecordEmail(message);
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.DM || this.ReportName == ReportNameEnum.DMNew)
        //                        {
        //                            SetDMEmail(message);
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.CartTracking || this.ReportName == ReportNameEnum.CartTrackingReportCTR)
        //                        {
        //                            SetCartTrackingEmail(message);
        //                        }
        //                        else if (this.ReportName == ReportNameEnum.DirectTransferPU || this.ReportName == ReportNameEnum.DirectTransferDM)
        //                        {
        //                            SetDirectTransferEmail(message);
        //                        }
        //                        else
        //                        {
        //                            SetDefaultEmail(message);
        //                        }

        //                        string port = BL.SystemSettings.SystemSettingsSelectValue(
        //                            Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);


        //                        //Added by Umesh for testing the mail body
        //                        ////message.Body = "This is test body";

        //                        if (!string.IsNullOrEmpty(port))
        //                        {
        //                            if (!string.IsNullOrEmpty(mailServer))
        //                            {
        //                                System.Net.Mail.SmtpClient smtpClient =
        //                                    new System.Net.Mail.SmtpClient(mailServer, Convert.ToInt32(port));

        //                                int enalbeSsl = Convert.ToInt32(
        //                                    BL.SystemSettings.SystemSettingsSelectValue(
        //                                    Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType)
        //                                    , false));

        //                                if (enalbeSsl == 0)
        //                                {
        //                                    smtpClient.EnableSsl = true;
        //                                }
        //                                else
        //                                {
        //                                    smtpClient.EnableSsl = false;
        //                                }

        //                                smtpClient.UseDefaultCredentials = true;
        //                                smtpClient.Credentials = new System.Net.NetworkCredential(
        //                                    username.Trim(), password.Trim());
        //                                ////written by Ravi K on 15th Feb 2013 to check the Log Reflection 
        //                                ////for multiple emails.
        //                                //bool EmailSentStatus = false;
        //                                try
        //                                {
        //                                    //Commented by Ravi K on 26th Dec 2013 as per the concern raised by richard
        //                                    //in displaying "sending" before confirming the email sending message and
        //                                    //This functionality might be required to be uncommented in future.
        //                                    //if (lblEmailSentAtValue.Text != "Email never sent")
        //                                    //{                                            
        //                                    //    if (MessageBox.Show("This email was Sent for the 1st Time at "
        //                                    //        + lblEmailSentAtValue.Text + " \nSend this email AGAIN? ", "Email Status Check"
        //                                    //        , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        //                                    //    {
        //                                    //        smtpClient.Send(message);
        //                                    //        DeliveryStatus = "Delivered";
        //                                    //    }
        //                                    //    else 
        //                                    //    {
        //                                    //        this.operation = OperationEnum.Cancelled;
        //                                    //    }
        //                                    //}
        //                                    //else
        //                                    //{
        //                                    //Implemented the below if condition as per the concern rasied by 
        //                                    //Richard on the display of Sending before confirming the email sent status
        //                                    //by ravi k on 26th Dec 2013.
        //                                    if (IsEmailSendingStatus)
        //                                    {
        //                                        //Added by Umesh on 23/01/2023
        //                                        var test = message.Subject.Split(' ');
        //                                        var testDMNumberFrom = test[test.Length - 1].ToString() + ".pdf";
        //                                        var testfilePath = this.filePath.Split('\\');
        //                                        var testDMFileName = testfilePath[testfilePath.Length - 1].ToString();
        //                                        var testDMFileNameWithCustCode = testDMFileName.Split(' ');
        //                                        testDMFileName = testDMFileNameWithCustCode[0].ToString() + ".pdf";
        //                                        var test2 = testDMFileName.Split('_');
        //                                        testDMFileName = test2[0].ToString() + ".pdf";
        //                                        string strLogFileName = "C:\\tcis\\" + " EmailFailedLog" + " .txt";

        //                                        StringBuilder sb = new StringBuilder();
        //                                        sb.Append("DM Number from Subject " + testDMNumberFrom + " , DM number from file" + testDMFileName + DateTime.Now);

        //                                        //if (File.Exists(strLogFileName))
        //                                        //{
        //                                        //    File.Delete(strLogFileName);
        //                                        //}
        //                                        File.AppendAllText(strLogFileName, Convert.ToString(sb));
        //                                        if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
        //                                        {
        //                                            smtpClient.Send(message);
        //                                            DeliveryStatus = "Delivered";
        //                                            this.operation = OperationEnum.EmailSent;

        //                                        }
        //                                        //else
        //                                        //{
        //                                        //    DeliveryStatus = "Cancelled";
        //                                        //    this.operation = OperationEnum.Cancelled;
        //                                        //}

        //                                        if (this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU)
        //                                        {
        //                                            smtpClient.Send(message);
        //                                            DeliveryStatus = "Delivered";
        //                                            this.operation = OperationEnum.EmailSent;

        //                                        }
        //                                        else
        //                                        {
        //                                            if (testDMNumberFrom == testDMFileName)
        //                                            {
        //                                                smtpClient.Send(message);
        //                                                DeliveryStatus = "Delivered";
        //                                                this.operation = OperationEnum.EmailSent;

        //                                            }
        //                                            else
        //                                            {
        //                                                DeliveryStatus = "Cancelled";
        //                                                this.operation = OperationEnum.Cancelled;
        //                                            }
        //                                        }


        //                                    }
        //                                    else
        //                                    {
        //                                        DeliveryStatus = "Cancelled";
        //                                        this.operation = OperationEnum.Cancelled;
        //                                    }
        //                                    //}

        //                                    FillList();
        //                                    FillBCCList();
        //                                }
        //                                catch (SmtpFailedRecipientsException smtpex)
        //                                {
        //                                    MessageBox.Show(smtpex.Message);
        //                                    //for (int i = 0; i < smtpex.InnerExceptions.Length; i++)
        //                                    //{
        //                                    //    SmtpStatusCode status = smtpex.InnerExceptions[i].StatusCode;
        //                                    //    if (status == SmtpStatusCode.MailboxBusy ||
        //                                    //        status == SmtpStatusCode.MailboxUnavailable)
        //                                    //    {
        //                                    //        Console.WriteLine("Delivery failed - retrying in 5 seconds.");
        //                                    //        System.Threading.Thread.Sleep(5000);
        //                                    //        smtpClient.Send(message);
        //                                    //    }
        //                                    //    else
        //                                    //    {
        //                                    //        Console.WriteLine("Failed to deliver message to {0}",
        //                                    //            smtpex.InnerExceptions[i].FailedRecipient);
        //                                    //    }
        //                                    //}
        //                                    this.operation = OperationEnum.SendingFailed;
        //                                    FillList();
        //                                    FillBCCList();
        //                                }

        //                                // log entry to email log
        //                                this.LogEmail();

        //                                //BackgroundWorker 
        //                                if (bw != null)
        //                                {
        //                                    bw.WorkerSupportsCancellation = true;
        //                                    bw.CancelAsync();
        //                                    bw.Dispose();
        //                                }

        //                                bw = new BackgroundWorker();
        //                                bw.DoWork += new DoWorkEventHandler(bw_DoWork);
        //                                bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
        //                                bw.RunWorkerAsync();
        //                                //written by Ravi K on 19th Dec 2012 to display a confirmation for the Email sent.
        //                                //Commented By Ravi on 28th Dec 2012 to Avoid Application Restart after sending Email.
        //                                //As the user is also required to print the DM Report.
        //                                //if (MessageBox.Show("Email sent successfully.","Email Sent Status",
        //                                //MessageBoxButtons.OK,MessageBoxIcon.Information) == DialogResult.OK)
        //                                //{
        //                                //    appRestartOnEmailSentStatus();
        //                                //}
        //                            }
        //                            else
        //                            {
        //                                MessageBox.Show("Please specify outgoing email " +
        //                                    "server in System -> Settings.");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            MessageBox.Show("Please specify outgoing email " +
        //                                "server port number in System -> Settings.");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        MessageBox.Show("Please specify UserName in System -> Settings.");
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
        //            MessageBox.Show("Please select email id.");
        //        }
        //    }
        //    catch (SmtpException ex)
        //    {
        //        if (ex.ToString().Contains("The operation has timed out."))
        //        {
        //            MessageBox.Show("Can not send email using the port " +
        //                "mentioned in System -> Settings.");
        //        }
        //        else if (ex.ToString().Contains("The SMTP server requires a secure connection " +
        //            "or the client was not authenticated"))
        //        {
        //            MessageBox.Show("The SMTP server requires a secure " +
        //                "connection or the client was not authenticated. " +
        //                "Please check settings in System -> Settings.");
        //        }
        //        else if (ex.ToString().Contains("Server does not support secure connections"))
        //        {
        //            MessageBox.Show("The SMTP server does not supports a secure connection. " +
        //                                   "Please check settings in System -> Settings.");
        //        }
        //        else
        //        {
        //            MessageBox.Show("Email needs authentication. Please confrim username " +
        //                "and password in System -> Settings.");
        //        }
        //        DeliveryStatus = "Failed";
        //        InnerException = "SMTP Failure:" + ex.InnerException.ToString();
        //        // log entry to email log
        //        this.LogEmail();
        //        this.operation = OperationEnum.SendingFailed;
        //        FillList();
        //        FillBCCList();
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);

        //        // log entry to email log
        //        DeliveryStatus = "Failed";
        //        InnerException = "General:" + ex.InnerException.ToString();
        //        this.LogEmail();
        //        this.operation = OperationEnum.SendingFailed;
        //        FillList();
        //        FillBCCList();
        //    }
        //}


        // private void SetISNewOrPickupRecordEmail(System.Net.Mail.MailMessage message)
        // {
        //      message.Body = " Valued customer:" +
        //                                             "\n" +
        //                                             "\n" +
        //                                             "\n" +
        //                                             "Attached, please find a pick-up record from our Soil Receiving Dept. which details the carts that just arrived from your hotel.  This email was generated by an automated information system within minutes of the final cart being scaled-in.  This email account is not monitored.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
        //                                             "\n" +
        //                                             "\n" +
        //                                             "\n" +
        //                                             "\n" +
        //                                             "Key Account Manager jake.spielman@tendercarelaundry.com (847) 809-2428 cellular \n" +
        //                                             "Plant Manager miguel.once@@tendercarelaundry.com (773) 418-4606 cellular \n" +
        //                                             "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
        //                                             "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular";
        //    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
        //    message.Attachments.Add(attachment);

        // }
        //private void SetCustomerServiceRequestEmail(System.Net.Mail.MailMessage message)
        //{
        //    string path = GetEmailTemplatePath("CSR_Open.html");
        //    string emailTemplate = File.ReadAllText(path, Encoding.Default);
        
        //    if (this.csrStatus == CSRTypeEnums.InProcess)
        //    {
        //        emailTemplate = emailTemplate.Replace("@@csrnumber", this.cSRNumber);
        //        emailTemplate = emailTemplate.Replace("@@createdby", this.createdBy);
        //        emailTemplate = emailTemplate.Replace("@@eventdatetime", this.eventTime);
        //        emailTemplate = emailTemplate.Replace("@@eventdescription", this.eventDescription);
        //    }
        
        //    message.Body = emailTemplate;
        //    message.IsBodyHtml = true;
        //}

        //private string GetEmailTemplatePath(string fileName)
        //{
        //    return Application.StartupPath + "\\MailTemplates\\" + fileName;
        //}

//                private System.Net.Mail.MailMessage CreateEmailMessage()
//        {
//            System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

//            string displayName = GetDisplayName();

//            System.Net.Mail.MailAddress FromEmail =
//                new System.Net.Mail.MailAddress(this.SMTPfromAddress.Trim(), displayName);
//            message.From = FromEmail;

//            AddRecipientsToMessage(message);

//            SetEmailSubject(message);

//            return message;
//        }
//        private void AddRecipientsToMessage(System.Net.Mail.MailMessage message)
//        {
//            if (emailIDs != bccEmailIDs && !string.IsNullOrEmpty(emailIDs))
//            {
//                message.To.Add(toAddress);
//            }
//            else
//            {
//                message.To.Add(bccAddress);
//            }

//            if (!string.IsNullOrEmpty(ccAddress))
//            {
//                message.CC.Add(ccAddress.Trim());
//            }

//            if (!string.IsNullOrEmpty(bccAddress))
//            {
//                message.Bcc.Add(bccAddress.Trim());
//            }
//        }

       
//        private void SetEmailSubject(System.Net.Mail.MailMessage message)
//       {
//    StringBuilder subjectBuilder = new StringBuilder();

//    if (this.ReportName == ReportNameEnum.ISNew || this.ReportName == ReportNameEnum.ISPickupRecord)
//    {
//        this.isPickupNumber = this.isPickupNumber.Replace(" ", "");
//        subjectBuilder.Append($"{this.customerName} {this.LoadedCarts}-{this.DivisionName} {this.PickUpTime} ");
//        subjectBuilder.Append($"{this.PickUpDate.ToString("MM/dd")} {this.ISPickupNumber}");
//    }
//    else if (this.ReportName == ReportNameEnum.DirectTransferDM)
//    {
//        subjectBuilder.Append($"{this.customerName} {this.DirectTransferNumber}_DM");
//    }
//    else if (this.ReportName == ReportNameEnum.DirectTransferPU)
//    {
//        subjectBuilder.Append($"{this.customerName} {this.DirectTransferNumber}_PU");
//    }
//    else if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
//    {
//        subjectBuilder.Append($"{this.customerName}- Customer Service Request : {this.CSRNumber}");
//    }
//    else
//    {
//        subjectBuilder.Append($"{this.customerName} {(this.loadedCarts + this.emptyCarts)}-{this.DivisionName} ");
//        subjectBuilder.Append($"{this.Hrs}:{this.mins} {this.deliveryDateTime.ToString("MM/dd")} {this.dMNumber}");
//    }

//    message.Subject = subjectBuilder.ToString();
//}
//        private string GetDisplayName()
//        {
//            switch (this.ReportName)
//            {
//                case ReportNameEnum.ISNew:
//                case ReportNameEnum.ISPickupRecord:
//                case ReportNameEnum.DirectTransferPU:
//                    return BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup.ToString(), false);

//                case ReportNameEnum.DM:
//                case ReportNameEnum.DMNew:
//                case ReportNameEnum.DirectTransferDM:
//                    return BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest.ToString(), false);

//                case ReportNameEnum.CartTracking:
//                case ReportNameEnum.CartTrackingReportCTR:
//                    return BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup.ToString(), false);

//                case ReportNameEnum.CustomerServiceRequest:
//                    return BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService.ToString(), false);

//                default:
//                    return BL.SystemSettings.SystemSettingsSelectValue(Enums.SystemSettingsEnum.EmailDisplayName.ToString(), false);
//            }
//        }


        public void SendEmail_Refactor()
        {

            #region variable declaration


            bool IsEmailSendingStatus = false;
            string emailIDs = string.Empty;
            string bccEmailIDs = string.Empty;
            string ccEmailIDs = string.Empty;

            #endregion

            try
            {
                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
                System.Net.Mail.Attachment attachment;

                #region show warning in label if mail already sent
                //Implemented by Ravi K on 26th Dec 2013 to avoid the status of Sending before sending confirmation.
                if (this.lblEmailSentAtValue.Text != "Email never sent")
                {
                    if (MessageBox.Show("This email was Sent for the 1st Time at "
                                                + lblEmailSentAtValue.Text + " \nSend this email AGAIN? ", "Email Status Check"
                                                , MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        IsEmailSendingStatus = true;
                        this.operation = OperationEnum.SendEmail;
                    }
                }
                else
                {
                    IsEmailSendingStatus = true;
                    this.operation = OperationEnum.SendEmail;
                }

                #endregion

                #region get credentials and get to cc and bcc email ids

                this.getSMTPCredentials();

                // Get email ids to send email
                emailIDs = this.GetToEmailIDs();

                // Get BCC email ids
                bccEmailIDs = this.GetBCCEmailIDs();

                //Added by Ravi K on 1th Feb 2013 to insert and show CC Recipient in the Email Log
                this.BCCEmailID = bccEmailIDs;

                // Get CC email ids
                ccEmailIDs = this.GetCCEmailIDs();

                //Added by Ravi K on 31st Jan 2013 to insert and show CC Recipient in the Email Log
                this.CCEmailID = ccEmailIDs;


                if (string.IsNullOrEmpty(emailIDs))
                {
                    emailIDs = this.GetCCEmailIDs();
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    int i = 0;
                    foreach (string strID in recID)
                    {
                        this.receipientEmailIDs[i] = Convert.ToString(strID);
                        i++;
                    }
                }


                #endregion

                if (!string.IsNullOrEmpty(emailIDs))
                {
                    #region set email addresses
                    // Perform mail settings
                    string toAddress = emailIDs;
                    string ccAddress = ccEmailIDs;
                    string bccAddress = bccEmailIDs;

                    #endregion

                    #region if it is Dx entry then fetch email ids 
                    if (this.reportName == ReportNameEnum.DirectTransferDM || this.reportName == ReportNameEnum.DirectTransferPU)
                    {
                        string tempEmailIds = string.Empty;
                        DataTable dtEmailIDs = BL.Customer.GetEmailIdsForSelectedCustomerAndReport(this.customerID, ReportNameEnum.DirectTransferReceipt);

                        foreach (DataRow dRow in dtEmailIDs.Rows)
                        {
                            if (string.IsNullOrEmpty(tempEmailIds))
                            {
                                tempEmailIds = dRow["EmailID"].ToString();
                            }
                            else
                            {
                                tempEmailIds = tempEmailIds + "," + dRow["EmailID"].ToString();
                            }

                        }

                        toAddress = tempEmailIds;

                    }

                    #endregion                    

                    #region set display name as per report type

                    string displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);

                    if ((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord) || (this.ReportName == ReportNameEnum.DirectTransferPU))
                    {
                        displayName = "Tender Care Pick-up";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup), false);

                    }
                    if ((this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew) || (this.ReportName == ReportNameEnum.DirectTransferDM))
                    {
                        displayName = "Tender Care Delivery";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest), false);
                    }
                    if ((this.ReportName == ReportNameEnum.CartTracking) || (this.ReportName == ReportNameEnum.CartTrackingReportCTR))
                    {
                        //displayName = "Tender Care Cart Tracking";
                        displayName = "Tender Care CTR";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup), false);
                    }

                    if ((this.ReportName == ReportNameEnum.CustomerServiceRequest))
                    {
                        displayName = "TCL Customer Service";
                        displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService), false);
                    }

                    #endregion


                    if (!string.IsNullOrEmpty(displayName))
                    {
                        if (!string.IsNullOrEmpty(SMTPfromAddress))
                        {
                            if (!string.IsNullOrEmpty(SMTPusername))
                            {
                                System.Net.Mail.MailAddress FromEmail = new System.Net.Mail.MailAddress(SMTPfromAddress.Trim(), displayName);
                                string port = BL.SystemSettings.SystemSettingsSelectValue(
                                Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);

                                message.From = FromEmail;

                                #region checking the email ids

                               //emailIDs = "";
                                if (emailIDs != bccEmailIDs)
                                {
                                    if (!string.IsNullOrEmpty(emailIDs))
                                    {
                                        message.To.Add(toAddress);
                                    }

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

                                #endregion

                                #region checking time Hrs and Mins

                                if (this.hrs.Length == 1)
                                {
                                    this.Hrs = "0" + Convert.ToString(this.hrs);
                                }
                                else
                                {
                                    this.Hrs = Convert.ToString(this.hrs);
                                }

                                //Written by Ravi K on 26th Dec 2013 to avoid the missing 0 for minutes
                                //when length of the mins value is 1.
                                if (this.mins.Length == 1)
                                {
                                    this.mins = "0" + Convert.ToString(this.mins);
                                }
                                else
                                {
                                    this.mins = Convert.ToString(this.mins);
                                }

                                #endregion

                                #region setting mail subject
                                //Written a new if Condition to Check if the Report is for Incoming Soil Pickup Record
                                //to change the subject as desired.

                                string subject;
                                switch (this.ReportName)
                                {
                                    case ReportNameEnum.ISNew:
                                    case ReportNameEnum.ISPickupRecord:

                                        // Remove spaces in the Pickup Number before and after "-"
                                        this.isPickupNumber = this.isPickupNumber.Replace(" ", "");
                                        subject = this.customerName + " " + this.LoadedCarts + "-" + this.DivisionName + " " + this.PickUpTime
                                                  + " " + this.PickUpDate.ToString("MM/dd") + " " + this.ISPickupNumber;
                                        break;

                                    case ReportNameEnum.DirectTransferDM:
                                        subject = this.customerName + " " + this.DirectTransferNumber + "_DM";
                                        break;

                                    case ReportNameEnum.DirectTransferPU:
                                        subject = this.customerName + " " + this.DirectTransferNumber + "_PU";
                                        break;

                                    case ReportNameEnum.CustomerServiceRequest:
                                        subject = this.customerName + "- Customer Service Request : " + this.CSRNumber;
                                        // Example: "Test Customer 1- Customer Service Request :-CSR-100006"
                                        break;

                                    default:
                                        subject = this.customerName + " " + (this.loadedCarts + this.emptyCarts) + "-" + this.DivisionName
                                                  + " " + this.Hrs + ":" + this.mins + " " + this.deliveryDateTime.ToString("MM/dd") + " " + this.dMNumber;
                                        break;
                                }

                                message.Subject = subject;

                                #endregion

                                #region setting mail body
                                if (this.ReportName == ReportNameEnum.CustomerServiceRequest)
                                {
                                    message.Body = "";
                                    if (this.csrStatus == CSRTypeEnums.Open)
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_Open.html";
                                        string vartest = File.ReadAllText(path, Encoding.Default);
                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                    }
                                    else if (this.csrStatus == CSRTypeEnums.InProcess)
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_InProcess.html";
                                        string vartest = File.ReadAllText(path, Encoding.Default);
                                        vartest = vartest.Replace("@@csrnumber", this.cSRNumber);
                                        vartest = vartest.Replace("@@createdby", this.createdBy);
                                        vartest = vartest.Replace("@@eventdatetime", this.eventTime);
                                        vartest = vartest.Replace("@@eventdescription", this.eventDescription);
                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                    }
                                    else
                                    {
                                        string path = Application.StartupPath + "\\MailTemplates\\CSR_Closed.html";                                        
                                        string vartest = File.ReadAllText(path, Encoding.Default);
                                        vartest = vartest.Replace("@@eventDetails", this.eventDetails.ToString());
                                        message.Body = vartest;
                                        message.IsBodyHtml = true;
                                        attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                        message.Attachments.Add(attachment);
                                    }
                                }
                                else if (((this.ReportName == ReportNameEnum.ISNew) || (this.ReportName == ReportNameEnum.ISPickupRecord)))
                                {
                                    message.Body = " Valued customer:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Attached, please find a pick-up record from our Soil Receiving Dept. which details the carts that just arrived from your hotel.  This email was generated by an automated information system within minutes of the final cart being scaled-in.  This email account is not monitored.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Key Account Manager jake.spielman@tendercarelaundry.com (847) 809-2428 cellular \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.DM) || (this.ReportName == ReportNameEnum.DMNew))
                                {
                                    message.Body = " Valued customer:" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "Attached, please find a delivery manifest from our Clean Shipping Dept. which details the carts and the items contained on your next delivery.  This email was generated by an automated information system just prior to your shipment departing our plant.  Depending on distance, traffic, and dock conditions, this email will arrive some amount of time ahead of your linens.  This email account is not monitored.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "Key Account Manager jake.spielman@tendercarelaundry.com (847) 809-2428 cellular \n" +
                                                    "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                    "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                    "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.CartTracking) || (this.ReportName == ReportNameEnum.CartTrackingReportCTR))
                                {
                                    message.Body = " Valued customer:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Attached, please find a cart tracking report which details the exchange carts that are currently at your hotel.  This email was generated by an automated information system commencing daily at 05:00:00 CST.  This email account is not monitored.  If you ever need extra carts, or need us to pick up unnecessary carts, please just ask.  For your convenience, if you have any questions or comments, please direct them to the following personnel:" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "\n" +
                                                     "Key Account Manager jake.spielman@tendercarelaundry.com (847) 809-2428 cellular \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular";

                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else if ((this.ReportName == ReportNameEnum.DirectTransferPU) || (this.ReportName == ReportNameEnum.DirectTransferDM))
                                {
                                    message.Body = "Valued customer:" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "Tender Care carts are not assigned to any particular hotel meaning any cart can go to any hotel at any time.  We do track the current location of every cart at all times." +
                                                    "\n" +
                                                    "The vast majority of carts picked up contain soiled linen. They are scaled-in as soon as they arrive at our plant." +
                                                    "\n" +
                                                    "Similarly, the vast majority of carts we deliver are filled with clean linen.  They are scaled-out as they leave our plant." +
                                                    "\n" +
                                                    "Every day customers request additional empty carts.  Every day customers request we remove empty carts." +
                                                    "\n" +
                                                    "It is always our pleasure to fulfill all such requests." +
                                                    "\n" +
                                                    "Please consider the attached email your receipt for the small minority of carts our drivers picked up from one hotel for direct transfer to another hotel. " +
                                                    "\n" +
                                                    "If you have any questions with respect to the foregoing, please do not hesitate to contact us at any time." +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                    "\n" +
                                                     "Key Account Manager jake.spielman@tendercarelaundry.com (847) 809-2428 cellular \n" +
                                                     "Plant Manager miguel.once@tendercarelaundry.com (773) 418-4606 cellular \n" +
                                                     "Director of Operations beth.spielman@tendercarelaundry.com (815) 341-1028 cellular \n" +
                                                     "President richard.spielman@tendercarelaundry.com (773) 406-9527 cellular";
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }
                                else
                                {
                                    attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                                    message.Attachments.Add(attachment);
                                }

                                #endregion

                                if (!string.IsNullOrEmpty(port))
                                {
                                    if (!string.IsNullOrEmpty(SMTPmailServer))
                                    {

                                        #region setting SMTP credentials

                                        SmtpClient smtpClient = new SmtpClient(SMTPmailServer, Convert.ToInt32(port))
                                        {
                                            EnableSsl = Convert.ToInt32(BL.SystemSettings.SystemSettingsSelectValue(
                                                             Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType), false)) == 0,
                                            UseDefaultCredentials = true,
                                            Credentials = new System.Net.NetworkCredential(SMTPusername.Trim(), SMTPpassword.Trim())
                                        };

                                        #endregion

                                        try
                                        {

                                            #region verifying the Subject DM and file name if ok then sending mail

                                            if (IsEmailSendingStatus)
                                            {
                                                // Extracting DM numbers and file paths more efficiently
                                                var dmNumberFromSubject = message.Subject.Split(' ').Last() + ".pdf";
                                                var filePathParts = this.filePath.Split('\\');
                                                var dmFileName = filePathParts.Last().Split(' ')[0] + ".pdf";

                                                if (dmFileName != dmNumberFromSubject)
                                                {
                                                    dmFileName = dmFileName.Split('_')[0] + ".pdf";
                                                }
                                                // Creating log file path using Path.Combine for better cross-platform compatibility
                                                string logFileName = Path.Combine("C:\\tcis", "EmailFailedLog.txt");
                                            
                                                // Using string interpolation for logging
                                                string logContent = String.Format("DM Number from Subject: {0}, DM number from file: {1} {2}", dmNumberFromSubject, dmFileName, DateTime.Now);
                                            
                                                // Logging to the file using File.AppendAllText
                                                File.AppendAllText(logFileName, logContent);
                                            
                                                if (this.ReportName == ReportNameEnum.CustomerServiceRequest ||
                                                    (this.ReportName == ReportNameEnum.DirectTransferDM || this.ReportName == ReportNameEnum.DirectTransferPU))
                                                {
                                                    // Sending email for specific report types
                                                    smtpClient.Send(message);
                                                    DeliveryStatus = "Delivered";
                                                    this.operation = OperationEnum.EmailSent;
                                                }
                                                else
                                                {
                                                    if (dmNumberFromSubject == dmFileName)
                                                    {
                                                        // Sending email if DM numbers match
                                                        smtpClient.Send(message);
                                                        DeliveryStatus = "Delivered";
                                                        this.operation = OperationEnum.EmailSent;
                                                    }
                                                    else
                                                    {
                                                        // Handling the case where DM numbers don't match
                                                        DeliveryStatus = "Cancelled";
                                                        this.operation = OperationEnum.Cancelled;
                                                        this.SendWarningMail();
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                // Handling the case where email sending status is false
                                                DeliveryStatus = "Cancelled";
                                                this.operation = OperationEnum.Cancelled;
                                            }
                                            #endregion

                                            if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                                            {
                                                FillListForCSR();
                                            }
                                            else
                                            {
                                                FillList();

                                            }
                                            FillBCCList();
                                        }
                                        catch (SmtpFailedRecipientsException smtpex)
                                        {
                                            MessageBox.Show(smtpex.Message);
                                            
                                            this.operation = OperationEnum.SendingFailed;
                                            if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                                            {
                                                FillListForCSR();
                                            }
                                            else
                                            {
                                                FillList();

                                            }
                                            FillBCCList();
                                        }

                                        // log entry to email log
                                        this.LogEmail();

                                        //BackgroundWorker 
                                        if (bw != null)
                                        {
                                            bw.WorkerSupportsCancellation = true;
                                            bw.CancelAsync();
                                            bw.Dispose();
                                        }

                                        bw = new BackgroundWorker();
                                        bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                                        bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                                        bw.RunWorkerAsync();
                                    }
                                    else
                                    {
                                        MessageBox.Show("Please specify outgoing email " +
                                            "server in System -> Settings.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Please specify outgoing email " +
                                        "server port number in System -> Settings.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please specify UserName in System -> Settings.");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please specify from email id in System -> Settings.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please specify display name in System -> Settings.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select email id.");
                }
            }
            catch (SmtpException ex)
            {
                if (ex.ToString().Contains("The operation has timed out."))
                {
                    MessageBox.Show("Can not send email using the port " +
                        "mentioned in System -> Settings.");
                }
                else if (ex.ToString().Contains("The SMTP server requires a secure connection " +
                    "or the client was not authenticated"))
                {
                    MessageBox.Show("The SMTP server requires a secure " +
                        "connection or the client was not authenticated. " +
                        "Please check settings in System -> Settings.");
                }
                else if (ex.ToString().Contains("Server does not support secure connections"))
                {
                    MessageBox.Show("The SMTP server does not supports a secure connection. " +
                                           "Please check settings in System -> Settings.");
                }
                else
                {
                    MessageBox.Show("Email needs authentication. Please confirm username " +
                        "and password in System -> Settings.");
                }
                DeliveryStatus = "Failed";
                InnerException = "SMTP Failure:" + ex.InnerException.ToString();
                // log entry to email log
                this.LogEmail();
                this.operation = OperationEnum.SendingFailed;
                if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                {
                    FillListForCSR();
                }
                else
                {
                    FillList();

                }
                FillBCCList();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);

                // log entry to email log
                DeliveryStatus = "Failed";
                InnerException = "General:" + ex.InnerException.ToString();
                this.LogEmail();
                this.operation = OperationEnum.SendingFailed;
                if (this.reportName == ReportNameEnum.CustomerServiceRequest)
                {
                    FillListForCSR();
                }
                else
                {
                    FillList();

                }
                FillBCCList();
            }
        }


        public void SendWarningMail()
        {
            bool isEmailSendingStatus = true; // Set to true to enable sending
            this.ReportName = ReportNameEnum.DMErroWarning;
            try
            {
                // Fetch email configuration
                string mailServer = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);
                string fromAddress = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);
                string username = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailUserName), false);
                string password = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailPassword), false);
                string portString = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);

                if (string.IsNullOrEmpty(mailServer) || string.IsNullOrEmpty(fromAddress) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(portString))
                {
                    // Missing required settings
                    return;
                }

                int port = Convert.ToInt32(portString);

                // Prepare recipient emails
                string emailIDs = this.GetToEmailIDs();
                string bccEmailIDs = this.GetBCCEmailIDs();
                string ccEmailIDs = this.GetCCEmailIDs();

                // Handle special case for DM Error Warning
                if (this.ReportName == ReportNameEnum.DMErroWarning)
                {
                    emailIDs = "umesh.waghmare@clariontech.com,spielman.richard1@gmail.com";
                    ccEmailIDs = emailIDs;
                    bccEmailIDs = emailIDs;

                    // Store recipient IDs
                    string[] recID = emailIDs.Split(',');
                    this.receipientEmailIDs = new string[recID.Length];
                    for (int i = 0; i < recID.Length; i++)
                    {
                        this.receipientEmailIDs[i] = recID[i].Trim();
                    }
                }

                // If no recipient, exit
                if (string.IsNullOrEmpty(emailIDs))
                {
                    return;
                }

                // Prepare MailMessage
                System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();
                string displayName = BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);

                if (this.ReportName == ReportNameEnum.DMErroWarning)
                {
                    displayName = "DM Mail Error Warning";
                }

                System.Net.Mail.MailAddress fromEmail = new System.Net.Mail.MailAddress(fromAddress.Trim(), displayName);
                message.From = fromEmail;

                // Add To recipients
                foreach (string to in emailIDs.Split(','))
                {
                    if (!string.IsNullOrEmpty(to.Trim()))
                    {
                        message.To.Add(to.Trim());
                    }
                }

                // Add CC recipients
                foreach (string cc in ccEmailIDs.Split(','))
                {
                    if (!string.IsNullOrEmpty(cc.Trim()))
                    {
                        message.CC.Add(cc.Trim());
                    }
                }

                // Add BCC recipients
                foreach (string bcc in bccEmailIDs.Split(','))
                {
                    if (!string.IsNullOrEmpty(bcc.Trim()))
                    {
                        message.Bcc.Add(bcc.Trim());
                    }
                }

                // Email Subject & Body
                message.Subject = (this.ReportName == ReportNameEnum.DMErroWarning) ? "TCL DM Error: Mail Not Sent" : "Warning Notification";
                message.Body = "Please find the attached report.";

                // Attachments (if any)
                if (this.ReportName == ReportNameEnum.DMErroWarning && !string.IsNullOrEmpty(this.filePath))
                {
                    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(this.filePath.Trim());
                    message.Attachments.Add(attachment);
                }

                // Configure SMTP client
                System.Net.Mail.SmtpClient smtpClient = new System.Net.Mail.SmtpClient(mailServer, port);

                int enableSsl = Convert.ToInt32(BL.SystemSettings.SystemSettingsSelectValue(Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType), false));
                smtpClient.EnableSsl = (enableSsl == 0);
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new System.Net.NetworkCredential(username.Trim(), password.Trim());

                // Send Email
                if (isEmailSendingStatus)
                {
                    smtpClient.Send(message);
                    DeliveryStatus = "Delivered";
                    this.operation = OperationEnum.EmailSent;
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions properly
                System.Diagnostics.Debug.WriteLine("Error sending email: " + ex.Message);
                // Optionally, log or display the error
            }
        }


        private string AddCSRCustomerContactCCEmailIds(string ccEmailIds)
        {
            // HashSet to track added email IDs
            HashSet<string> addedEmails = new HashSet<string>();

            // Retrieve enabled email list for the customer and report
            DataTable dtEnabledEmailList = BL.Customer.SelectSingleCustomerToEmailByReportName(this.CustomerID,
                this.ReportName.ToString(), this.DivisionID);

            // Retrieve report enabled customer contact wise data for CSR
            DataTable dtReportEnabledEmails = BL.Common.GetReportEnabledCustomerContactWiseForCSR(this.CustomerID, this.DivisionID);

            // Append report enabled emails to ccEmailIds
            foreach (DataRow dr in dtReportEnabledEmails.Rows)
            {
                string emailId = dr["EmailId"].ToString();
                AppendEmailId(ccEmailIds, emailId, addedEmails);
            }

            // Retrieve email IDs from CSR data
            DataTable dtCSREmailIds = BL.Common.GetEmailidsFromCSR(this.CSRNumber);

            // Append CSR email IDs to ccEmailIds
            foreach (DataRow dr in dtCSREmailIds.Rows)
            {
                AppendEmailId(ccEmailIds, dr["requestTakenBy"], addedEmails);
                AppendEmailId(ccEmailIds, dr["assignedTo"], addedEmails);
            }

            // Retrieve email IDs from CSR event data
            DataTable dtCSREventEmailIds = BL.Common.GetEmailidsFromCSREvent(this.CSRNumber);

            // Append CSR event email IDs to ccEmailIds
            foreach (DataRow dr in dtCSREventEmailIds.Rows)
            {
                AppendEmailId(ccEmailIds, dr["requestTakenBy"], addedEmails);
                AppendEmailId(ccEmailIds, dr["assignedTo"], addedEmails);
            }

            return ccEmailIds;
        }

        // Helper method to append email ID to comma-separated string if not empty and not already added
        private void AppendEmailId(string existingEmails, object emailId, HashSet<string> addedEmails)
        {
            string email = (emailId != null && emailId != DBNull.Value) ? emailId.ToString().Trim() : null;
            if (!string.IsNullOrEmpty(email) && !addedEmails.Contains(email))
            {
                if (!string.IsNullOrEmpty(existingEmails))
                {
                    existingEmails += ",";
                }
                existingEmails += email;

                // Add email to HashSet to track added emails
                addedEmails.Add(email);
            }
        }
        //private string AddCSRCustomerContactCCEmailIds(string ccEmailIds)
        //{
        //    DataTable dtEnabledEmailList = BL.Customer.SelectSingleCustomerToEmailByReportName(this.CustomerID,
        //       this.ReportName.ToString(), this.DivisionID);
        //    DataTable dt = BL.Common.GetReportEnabledCustomerContactWiseForCSR(this.CustomerID, this.DivisionID);

        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        //if (dr["Report3"].ToString() == "True")
        //        //{
        //        if (ccEmailIds.Length > 0)
        //        {
        //            ccEmailIds = ccEmailIds + "," + dr["EmailId"].ToString();
        //        }
        //        else
        //        {
        //            ccEmailIds = dr["EmailId"].ToString();
        //        }
        //        //}
        //    }

        //    DataTable dtCSREMailIds = BL.Common.GetEmailidsFromCSR(this.CSRNumber);

          
        //        foreach (DataRow dr in dtCSREMailIds.Rows)
        //        {
        //            ccEmailIds = ccEmailIds + "," + dr["requestTakenBy"].ToString();
        //            ccEmailIds = ccEmailIds + "," + dr["assignedTo"].ToString();
        //        }
           

        //    DataTable dtCSREMailIdsEvent = BL.Common.GetEmailidsFromCSREvent(this.CSRNumber);

        //    foreach (DataRow dr in dtCSREMailIdsEvent.Rows)
        //    {
        //        ccEmailIds = ccEmailIds + "," + dr["requestTakenBy"].ToString();
        //        ccEmailIds = ccEmailIds + "," + dr["assignedTo"].ToString();
        //    }

        //    return ccEmailIds;
        //}

    }
}
