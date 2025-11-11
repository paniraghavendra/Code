using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class CreateEventForm : Form
    {

        #region private variables
        //private OperationEnum operation;
        private string csrNumber = string.Empty;
        private DialogResult drResult;
        private string eventDescription = string.Empty;
        private int eventCreator;
        private int eventAssignedTo;
        private string eventDateTime = string.Empty;
        private int eventId = 0;
        public OperationEnum operationEnum;
        private int customerId = 0;
        private int custDivId = 0;
        private string custName = string.Empty;
        private string costCenter = string.Empty;
        private CSRTypeEnums csrTypeName;
        private StringBuilder sbEventDetails = new StringBuilder();

        public string requestedBy = string.Empty;
        public string requestTakenBy = string.Empty;
        public string timeInitiated = string.Empty;
        public int assignedTo = 0;
        public int status = 0;
        public string description;
        public string eventAutoDescription = string.Empty;

        //private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string csrAssignedTo;
        private string dtpTimeInitiated;
        private string csrRequestedBy;
        private string csrRequestTakenBy;
        private string csrDescription;
        private string mailSubject;
        
        #endregion


        #region public variables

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

        public DialogResult DrResult
        {
            set
            {
                drResult = value;
            }
            get
            {
                return drResult;
            }
        }

        public int EventId
        {
            set
            {
                eventId = value;
            }
            get
            {
                return this.eventId;
            }
        }
        public int CustomerId
        {
            set
            {
                this.customerId = value;
            }
            get
            {
                return this.customerId;
            }
        }
        public int CustDivId
        {
            set
            {
                this.custDivId = value;
            }
            get
            {
                return this.custDivId;
            }
        }
        public string CustomerName
        {
            set
            {
                this.custName = value;
            }
            get
            {
                return this.custName;
            }
        }
        public string CostCenterName
        {
            set
            {
                this.costCenter = value;
            }
            get
            {
                return this.costCenter;
            }
        }
        public CSRTypeEnums csrStatus
        {
            set
            {
                this.csrTypeName = value;
            }
            get
            {
                return this.csrTypeName;
            }
        }
        public int EventAssignedTo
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
        public string RequestTakenBy
        {
            set
            {
                this.requestTakenBy = value;
            }
            get
            {
                return this.requestTakenBy;
            }
        }
        public string TimeInitiated
        {
            set
            {
                this.timeInitiated = value;
            }
            get
            {
                return this.timeInitiated;
            }
        }
        public int AssignedTo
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
        public string Description
        {
            set
            {
                this.description = value;
            }
            get
            {
                return this.description;
            }
        }
         public int Status
        {
            set
            {
                this.status = value;
            }
            get
            {
                return this.status;
            }
        }

         public string EventAutoDescription
         {
             set
             {
                 this.eventAutoDescription = value;
             }
             get
             {
                 return this.eventAutoDescription;
             }
         }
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

        #endregion


         #region Events 
         private void CreateEventForm_Load(object sender, EventArgs e)
         {
             txtCSRNumber.Text = this.CSRNumber;

             // Fill comboboxes with user data
             BL.User.FillUserComboboxForAllUsers(this.cboEventCreator, true, Enums.SelectAllEnum.Select);
             BL.User.FillUserComboboxForAllUsers(this.cboAssignedTo, true, Enums.SelectAllEnum.Select);

             switch (operationEnum)
             {
                 case OperationEnum.Create:
                     SetupForCreate();
                     break;
                 case OperationEnum.View:
                     SetupForView();
                     break;
                 default:
                     SetupForDefault();
                     break;
             }
         }
         private void btnCancel_Click(object sender, EventArgs e)
         {
             this.Close();
         }

         private void btnEmail_Click(object sender, EventArgs e)
         {
             if (validateData())
             {
                 this.SaveValues();
                 sendCSRMail(dtpEventTime.Text, txtEventDescription.Text);
                 this.Close();
             }

         }

         private void customLabel4_Click(object sender, EventArgs e)
         {

         }

        #endregion

         #region Functions

         public CreateEventForm()
         {
             InitializeComponent();
         }

         public CreateEventForm(OperationEnum operationEnum)
         {
             InitializeComponent();

             // TODO: Complete member initialization
             this.operationEnum = operationEnum;

         }

         public CreateEventForm(OperationEnum operationEnum, string csrAssignedTo, string dtpTimeInitiated, string csrRequestedBy, string csrRequestTakenBy, string csrDescription)
         {
             // TODO: Complete member initialization
             this.operationEnum = operationEnum;
             this.csrAssignedTo = csrAssignedTo;
             this.dtpTimeInitiated = dtpTimeInitiated;
             this.csrRequestedBy = csrRequestedBy;
             this.csrRequestTakenBy = csrRequestTakenBy;
             this.csrDescription = csrDescription;
             this.sendCSRMailOnFirstSave();

         }


         private void sendCSRMailOnFirstSave()
         {
             try
             {
                 //#region DataTable definition
                 //DataTable dtFinalDataCSR = new DataTable();

                 //dtFinalDataCSR.Columns.Add("DateTime");
                 //dtFinalDataCSR.Columns.Add("Activity");
                 //dtFinalDataCSR.Columns.Add("Details");

                 //string ccEmailIds = string.Empty;


                 //#endregion
                 ////BL.User.GetUserEmailId();
                 //DataTable dt = BL.CustomerServiceRequest.GetCSRMailDetails(this.txtCSRNumber.Text);

                 //if (!string.IsNullOrEmpty(BL.User.GetUserEmailId(Convert.ToInt32(this.cboAssignedTo.SelectedValue))))
                 //{
                 //    ccEmailIds = BL.User.GetUserEmailId(Convert.ToInt32(this.cboAssignedTo.SelectedValue));
                 //}


                 //foreach (DataRow r in dt.Rows)
                 //{
                 //    if (!string.IsNullOrEmpty(BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()))))
                 //    {
                 //        if (!string.IsNullOrEmpty(ccEmailIds))
                 //        {
                 //            ccEmailIds = ccEmailIds + "," + BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()));
                 //        }
                 //        else
                 //        {
                 //            ccEmailIds = BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()));
                 //        }

                 //    }
                 //}

                 //DataRow row = dtFinalDataCSR.NewRow();
                 //row["DateTime"] = dtpTimeInitiated.Text;
                 //row["Activity"] = "CSR created";
                 //row["Details"] = "Request acknowledged";
                 //dtFinalDataCSR.Rows.Add(row);


                 //row = dtFinalDataCSR.NewRow();
                 //row["DateTime"] = dtpTimeInitiated.Text;
                 //row["Activity"] = "Requested by";
                 //row["Details"] = this.cboRequestedBy.Text;
                 //dtFinalDataCSR.Rows.Add(row);


                 //row = dtFinalDataCSR.NewRow();
                 //row["DateTime"] = dtpTimeInitiated.Text;
                 //row["Activity"] = "Request taken by";
                 //row["Details"] = this.cboRequestTakenBy.Text;
                 //dtFinalDataCSR.Rows.Add(row);


                 //row = dtFinalDataCSR.NewRow();
                 //row["DateTime"] = dtpTimeInitiated.Text;
                 //row["Activity"] = "Details";
                 //row["Details"] = this.txtDescription.Text;
                 //dtFinalDataCSR.Rows.Add(row);


                 //row = dtFinalDataCSR.NewRow();
                 //row["DateTime"] = dtpTimeInitiated.Text;
                 //row["Activity"] = "Assigned to";
                 //row["Details"] = this.cboAssignedTo.Text;
                 //dtFinalDataCSR.Rows.Add(row);

                 ////List<User> objUser = new List<User>();
                 ////objUser = BL.User.UserSelect(Status);

                 ////DataTable dtUser = Classes.Common.ListToDataTable(objUser);


                 //if (dt.Rows.Count > 0)
                 //{
                 //    foreach (DataRow r in dt.Rows)
                 //    {
                 //        row = dtFinalDataCSR.NewRow();
                 //        row["DateTime"] = r["EventDatetime"];
                 //        row["Activity"] = "Assigned to: " + r["AssignedTo"];
                 //        row["Details"] = r["EventDescription"];
                 //        dtFinalDataCSR.Rows.Add(row);

                 //    }

                 //}

                 ////row = dtFinalDataCSR.NewRow();
                 ////row["DateTime"] = "08/28/2023";
                 ////row["Activity"] = "CSR created";
                 ////row["Details"] = "Request acknowledged";
                 ////dtFinalDataCSR.Rows.Add(row);


                 ////row = dtFinalDataCSR.NewRow();
                 ////row["DateTime"] = "08/28/2023";
                 ////row["Activity"] = "CSR created";
                 ////row["Details"] = "Request acknowledged";
                 ////dtFinalDataCSR.Rows.Add(row);

                 //DataSet dsProductionStatistics = new System.Data.DataSet();
                 //dsProductionStatistics.Tables.Add(dtFinalDataCSR);

                 //// Call report viewer form
                 //this.OpenReportViewer(Enums.ReportNameEnum.CustomerServiceRequest
                 //    , dsProductionStatistics, 0, 0, ccEmailIds);

             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
             }
         }


         private void SetupForCreate()
         {
             // Set default values
             cboEventCreator.SelectedValue = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
             cboAssignedTo.SelectedValue = this.assignedTo;
             txtEventDescription.Text = this.eventAutoDescription;
             dtpEventTime.Value = DateTime.Now;

             // Validate and save data
             if (validateData())
             {
                 SaveValues();
                 sendCSRMail(DateTime.Now.ToString(), this.eventAutoDescription);
                 this.Close();
             }
             else
             {
                 MessageBox.Show("Activity data is missing");
             }
         }

         private void SetupForView()
         {
             // Set values for view mode
             cboEventCreator.SelectedValue = this.requestedBy;
             cboAssignedTo.SelectedValue = this.assignedTo;
             txtEventDescription.Text = this.description;
             dtpEventTime.Value = Convert.ToDateTime(this.timeInitiated);

             // Disable controls
             cboAssignedTo.Enabled = false;
             cboEventCreator.Enabled = false;
             txtCSRNumber.Enabled = false;
             txtEventDescription.Enabled = false;
             dtpEventTime.Enabled = false;
             btnEmail.Enabled = false;
             //btnOK.Enabled = false;
         }

         private void SetupForDefault()
         {
             // Set default values or load existing event details
             if (this.eventId != 0)
             {
                 //btnOK.Enabled = false;
                 cboEventCreator.Enabled = false;
                 dtpEventTime.Enabled = false;
                 txtEventDescription.Enabled = false;
                 btnEmail.Enabled = false;
                 cboAssignedTo.Enabled = false;

                 DataTable dt = BL.CustomerServiceRequest.GetCustomerServiceRequestEventSingle(this.eventId);
                 if (dt.Rows.Count > 0)
                 {
                     cboEventCreator.SelectedValue = VC.ToInt32(dt.Rows[0]["EventCreatedByID"].ToString());
                     cboAssignedTo.SelectedValue = VC.ToInt32(dt.Rows[0]["EventAssignedToID"].ToString());
                     txtEventDescription.Text = dt.Rows[0]["EventDescription"].ToString();
                     dtpEventTime.Value = Convert.ToDateTime(dt.Rows[0]["EventDatetime"].ToString());
                 }
             }
             else
             {
                 //btnOK.Enabled = true;
             }
         }

         private bool validateData()
         {
             try
             {
                 bool validFlag = true;
                 errorProvider.Clear(); // Clear any previous errors

                 // Validate cboEventCreator
                 if (string.IsNullOrEmpty(this.cboEventCreator.Text.Trim()) ||
                     this.cboEventCreator.SelectedIndex <= 0 ||
                     this.cboEventCreator.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                 {
                     errorProvider.SetError(this.cboEventCreator, "Please select Activity Creator");
                     this.cboEventCreator.Select();
                     validFlag = false;
                 }

                 // Validate cboAssignedTo
                 if (string.IsNullOrEmpty(this.cboAssignedTo.Text.Trim()) ||
                     this.cboAssignedTo.SelectedIndex <= 0 ||
                     this.cboAssignedTo.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                 {
                     errorProvider.SetError(this.cboAssignedTo, "Please select Activity Assigned To");
                     this.cboAssignedTo.Select();
                     validFlag = false;
                 }

                 // Validate txtEventDescription
                 if (string.IsNullOrEmpty(this.txtEventDescription.Text.Trim()))
                 {
                     errorProvider.SetError(this.txtEventDescription, "Please enter Activity details");
                     this.txtEventDescription.Select();
                     validFlag = false;
                 }

                 return validFlag;
             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                 return false;
             }
         }

         private void SaveValues()
         {
             try
             {
                

                 SetValues();
                 using (SqlConnection con = new SqlConnection(new ConnectionString().GetConnectionString()))
                 {
                     using (SqlCommand cmd = new SqlCommand("InsertCustomerServiceRequestEvent", con))
                     {
                         cmd.CommandType = CommandType.StoredProcedure;
                         cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar).Value = this.eventDescription;
                         cmd.Parameters.Add("@EventDatetime", SqlDbType.VarChar).Value = this.eventDateTime;
                         cmd.Parameters.Add("@EventCreatedBy", SqlDbType.VarChar).Value = this.eventCreator;
                         cmd.Parameters.Add("@EventAssignedTo", SqlDbType.VarChar).Value = this.eventAssignedTo;
                         cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = this.csrNumber;

                         con.Open();
                         cmd.ExecuteNonQuery();
                     }
                 }
                 // Optionally close the form or perform other actions after saving
                 // this.Close();
             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

             }
         }


         private void SetValues()
         {
             // Convert selected values to integers
             this.eventCreator = VC.ToInt32(this.cboEventCreator.SelectedValue);
             this.eventAssignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);

             // Assign text values directly
             this.eventDateTime = this.dtpEventTime.Text;
             this.eventDescription = this.txtEventDescription.Text;
             this.csrNumber = this.CSRNumber;

             // Initialize or clear StringBuilder for event details
             this.sbEventDetails.Clear(); // Clear existing content if needed

             // Append CSR Number
             this.sbEventDetails.AppendLine("CSR Number - " + this.csrNumber);

             // Append Activity Creator
             this.sbEventDetails.AppendLine("Activity created by - " + this.cboEventCreator.Text.Trim());

             // Append Activity Description
             this.sbEventDetails.AppendLine("Activity Description - " + this.txtEventDescription.Text.Trim());
         }

         private void sendCSRMail(string timeInitiated, string csrDescription)
         {
             try
             {
                 // Define DataTable for CSR mail details
                 DataTable dtFinalDataCSR = new DataTable();
                 dtFinalDataCSR.Columns.Add("DateTime");
                 dtFinalDataCSR.Columns.Add("Activity");
                 dtFinalDataCSR.Columns.Add("Details");

                 // Retrieve CSR details from BL.CustomerServiceRequest
                 DataTable dtHeader = BL.CustomerServiceRequest.GetCSRHeaderDetails(this.txtCSRNumber.Text);

                 // Add initial CSR creation details
                 AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "CSR created", "Request acknowledged");
                 AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "Requested by", dtHeader.Rows[0]["RequestedBy"].ToString());
                 AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "Request taken by", dtHeader.Rows[0]["RequestTakenBy"].ToString());

                 // Add CSR description based on CSR status
                 string details = (this.csrStatus == CSRTypeEnums.Open || this.csrStatus == CSRTypeEnums.Closed)
                                     ? csrDescription
                                     : dtHeader.Rows[0]["Description"].ToString();
                 AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "Details", dtHeader.Rows[0]["Description"].ToString());
                 //AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "Details", details);

                 // Add Assigned to details
                 AddDataRow(dtFinalDataCSR, dtHeader.Rows[0]["timeInitiated"].ToString(), "Assigned to", dtHeader.Rows[0]["AssignedTo"].ToString());

                 // Add event details from dt if present
                 foreach (DataRow r in BL.CustomerServiceRequest.GetCSRMailDetails(this.CSRNumber).Rows)
                 {
                     if (r["EventDescription"].ToString().Length <= 128)
                     {
                         AddDataRow(dtFinalDataCSR, Convert.ToDateTime(r["EventDatetime"]).ToString("MM/dd/yyyy HH:mm"),
                                    "Assigned to: " + r["AssignedTo"], r["EventDescription"].ToString());
                     }
                 }

                 // Create DataSet with the final DataTable
                 DataSet dsProductionStatistics = new DataSet();
                 dsProductionStatistics.Tables.Add(dtFinalDataCSR);

                 // Call report viewer form
                 this.OpenReportViewer(Enums.ReportNameEnum.CustomerServiceRequest, dsProductionStatistics, 0, 0, 0);
             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

             }
         }

         // Helper method to add a DataRow to the DataTable
         private void AddDataRow(DataTable dt, string dateTime, string activity, string details)
         {
             DataRow row = dt.NewRow();
             row["DateTime"] = dateTime;
             row["Activity"] = activity;
             row["Details"] = details;
             dt.Rows.Add(row);
         }

         private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, double totalWt, double wtIgnored, double perIgnored)
         {
             try
             {
                 ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                 // Determine CSR status based on 'status' field
                 switch (this.status)
                 {
                     case 1:
                         this.csrStatus = CSRTypeEnums.Open;
                         break;
                     case 2:
                         this.csrStatus = CSRTypeEnums.InProcess;
                         break;
                     default:
                         this.csrStatus = CSRTypeEnums.Closed;
                         break;
                 }

                 // Assign data and properties to the report viewer form
                 objReportViewerForm.DsReportData = dsReportDataset;
                 objReportViewerForm.ReportName = ReportNameEnum.CustomerServiceRequest;
                 objReportViewerForm.CSRNumber = this.CSRNumber;
                 objReportViewerForm.CustomerID = this.customerId;
                 objReportViewerForm.DivisionID = this.custDivId;
                 objReportViewerForm.CustomerName = this.custName;
                 objReportViewerForm.CSRTypeName = this.csrStatus;
                 objReportViewerForm.EventDetails = this.sbEventDetails;
                 objReportViewerForm.CreatedBy = this.cboEventCreator.Text.Trim();
                 objReportViewerForm.EventTime = this.dtpEventTime.Text;
                 objReportViewerForm.EventDescription = this.txtEventDescription.Text.Trim();
                 objReportViewerForm.RequestedBy = this.requestedBy;
                 objReportViewerForm.MailSubject = this.mailSubject;
                 objReportViewerForm.ReportParameters = this.GetReportParameters();

                 // Show the report viewer form
                 objReportViewerForm.Show();

                 // Optionally, perform additional operations on the report viewer form
                 objReportViewerForm.createPDFandSendEmail();

                 // Close the report viewer form
                 objReportViewerForm.Close();
             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

             }
         }

         private List<ReportParameter> GetReportParameters()
         {
             try
             {
                 List<ReportParameter> objReportParameterList = new List<ReportParameter>();

                 // Set HeadLine parameter based on status
                 string updateSuffix = "";
                 switch (this.status)
                 {
                     case 1:
                         updateSuffix = " Update #0";
                         break;
                     case 2:
                         updateSuffix = " Update #1";
                         break;
                     default:
                         updateSuffix = " Update #2";
                         break;
                 }
                 objReportParameterList.Add(new ReportParameter("HeadLine", this.txtCSRNumber.Text + updateSuffix));

                 // Add other parameters
                 objReportParameterList.Add(new ReportParameter("Subject", this.mailSubject));
                 objReportParameterList.Add(new ReportParameter("CustomerName", this.CustomerName));
                 objReportParameterList.Add(new ReportParameter("CostCenter", this.costCenter));

                 return objReportParameterList;
             }
             catch (Exception ex)
             {
                 Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                 return new List<ReportParameter>();
             }
         }


#endregion

    }
}
