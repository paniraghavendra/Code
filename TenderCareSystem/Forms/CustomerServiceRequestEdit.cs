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
using TenderCareSystem.BL;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;

namespace TenderCareSystem.Forms
{
    public partial class CustomerServiceRequestEdit : Form
    {
      
        #region private variables

        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private CreateEventForm objCreateEventForm;

        private string CSRNumber = string.Empty;
        private int custId = 0;
        private int costCentre = 0;
        private int requestedBy =0;
        private int requestTakenBy = 0;
        private int confirmedBy = 0;
        private int confirmedToWhom = 0;
        private string confirmedDatetime = string.Empty;
        private string timeInitiated = string.Empty;
        private string timeDue = string.Empty;
        private int requestTypeId;
        private int assignedTo = 0;
        private string Description =  string.Empty;
        private int status = 0;
        private string customerContact = string.Empty;
        private int id = 0;
        private OperationEnum operation;
        private DialogResult drResult;
        StringBuilder strEvents = new StringBuilder();
        DataTable dtCustomerServiceRequestEvents = new DataTable();
        private bool isBillable = false;
        private int eventId = 0;
        private int eventAssignedTo =0;
        private CSRTypeEnums csrStatus;
        StringBuilder sbEventDescription = new StringBuilder();
        private string mailSubject = string.Empty;
        private int prevEventStatus = 0;

        private int TimeDueHrs, TimeDueMins, TimeInitiatedHrs, TimeInitiatedMins;


        #endregion


        #region public variables

        public int Id
        {
            set
            {
                id = value;
            }
            get
            {
                return id;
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

        public int CustId
        {
            set
            {
                this.custId = value;
            }
            get
            {
                return this.custId;
            }
        }
        public int CostCentreId
        {
            set
            {
                this.costCentre = value;
            }
            get
            {
                return this.costCentre;
            }
        }

        #endregion


        #region Events

        public void ResolveCodeSmellIssue()
        {
            if (this.confirmedBy == 0 || this.confirmedToWhom == 0 || this.eventAssignedTo == 0) { }

        }

        private void lblNotes_Click(object sender, EventArgs e)
        {

        }

        private void CustomerServiceRequestEdit_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboCostCentre, true, SelectAllEnum.Select, 0);

            this.cboTimeInitiatedTimeHrs.SelectedIndex = 0;
            this.cboTimeInitiatedTimeMins.SelectedIndex = 0;
            this.cboTimeDueTimeHrs.SelectedIndex = 0;
            this.cboTimeDueTimeMins.SelectedIndex = 0;


            BL.User.FillUserComboboxForAllUsers(this.cboRequestTakenBy, true, Enums.SelectAllEnum.Select);

            BL.User.FillUserComboboxForAllUsers(this.cboAssignedTo, true, Enums.SelectAllEnum.Select);

            BL.Customer.FillCustomerContactComboboxForSelectedCustomerAndDivision(this.cboRequestedBy, true, Enums.SelectAllEnum.Select, this.custId, this.costCentre);

            BL.User.FillUserComboboxForAllUsers(this.cboConfirmedBy, true, Enums.SelectAllEnum.Select);

            BL.User.FillUserComboboxForAllUsers(this.cboConfirmedToWhom, true, Enums.SelectAllEnum.Select);

            if (operation == OperationEnum.Edit)
            {
                DataTable dt = BL.CustomerServiceRequest.GetCustomerServiceRequestsSingle(Id);
                if (dt.Rows.Count > 0)
                {
                    //string test = (dt.Rows[0]["DueTimeHrs"]).ToString("D2");
                    txtCSRNumber.Text = dt.Rows[0]["CSRNumber"].ToString();
                    cboCustomer.SelectedValue = VC.ToInt32(dt.Rows[0]["custId"].ToString());
                    cboCostCentre.SelectedValue = VC.ToInt32(dt.Rows[0]["costCentre"].ToString());
                    cboRequestType.SelectedIndex = VC.ToInt32(dt.Rows[0]["requestTypeId"].ToString());
                    cboStatus.SelectedIndex = VC.ToInt32(dt.Rows[0]["status"].ToString());

                    //changing the status of Opne CSR if user trying to update it
                    if (cboStatus.SelectedIndex == 1)
                    {
                        cboStatus.SelectedIndex = 2;
                    }

                    string dueTimeHrs = dt.Rows[0]["DueTimeHrs"].ToString().PadLeft(2, '0'); // "03" instead of "3"
                    if (cboTimeDueTimeHrs.Items.Contains(dueTimeHrs))
                    {
                        cboTimeDueTimeHrs.SelectedItem = dueTimeHrs;
                    }
                    else
                    {
                        // Handle case where dueTimeHrs value is not found in ComboBox items
                    }
                    //cboTimeDueTimeHrs.SelectedItem = dt.Rows[0]["DueTimeHrs"].ToString();
                    cboTimeDueTimeMins.SelectedItem = dt.Rows[0]["DueTimeMin"].ToString();
                    string dueInitiatedHrs = dt.Rows[0]["InitiatedTimeHrs"].ToString().PadLeft(2, '0'); // "03" instead of "3"
                    if (cboTimeInitiatedTimeHrs.Items.Contains(dueInitiatedHrs))
                    {
                        cboTimeInitiatedTimeHrs.SelectedItem = dueInitiatedHrs;
                    }
                    else
                    {
                        // Handle case where dueTimeHrs value is not found in ComboBox items
                    }
                    //cboTimeInitiatedTimeHrs.SelectedItem = VC.ToInt32(dt.Rows[0]["InitiatedTimeHrs"].ToString().PadLeft(2, '0'));
                    cboTimeInitiatedTimeMins.SelectedItem = dt.Rows[0]["InitiatedTimeMins"].ToString();
                    dtpTimeInitiated.Value = Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["timeInitiated"]).ToShortDateString()); //dt.Rows[0]["timeInitiated"].ToString();
                    DateTime timeInitiated = Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["timeInitiated"]).ToShortTimeString());
                    string hourInitiated = timeInitiated.Hour.ToString("D2"); // HH
                    int minuteIniated = timeInitiated.Minute; // MM

                    dtpTimeDue.Value = Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["timeDue"]).ToShortDateString()); //dt.Rows[0]["timeDue"].ToString();
                    DateTime timeDue = Convert.ToDateTime(Convert.ToDateTime(dt.Rows[0]["timeDue"]).ToShortTimeString());
                    string hourDue = timeDue.Hour.ToString("D2"); // HH
                    int minuteDue = timeDue.Minute; // MM
                    txtDescription.Text = dt.Rows[0]["Description"].ToString();
                    cboRequestedBy.SelectedValue = VC.ToInt32(dt.Rows[0]["requestedBy"].ToString());
                    cboRequestTakenBy.SelectedValue = VC.ToInt32(dt.Rows[0]["requestTakenBy"].ToString());
                    cboAssignedTo.SelectedValue = VC.ToInt32(dt.Rows[0]["assignedTo"].ToString());

                    this.txtMailSubject.Text = dt.Rows[0]["MailSubject"].ToString();
                    dtCustomerServiceRequestEvents = BL.CustomerServiceRequest.GetEventsList(txtCSRNumber.Text);
                    this.UpdateEventList(dtCustomerServiceRequestEvents);

                    var t = dt.Rows[0]["IsBillable"].ToString();

                    if (t == "True")
                    {
                        this.chkBillable.Checked = true;
                        this.isBillable = true;
                    }
                    else
                    {
                        this.chkBillable.Checked = false;
                        this.isBillable = false;
                    }

                  


                    this.prevEventStatus = VC.ToInt32(dt.Rows[0]["status"].ToString());
                }
                lblEventsWarning.Visible = false;
                btnCreateEvent.Enabled = true;
                this.cboRequestType.Enabled = false;
                this.cboCustomer.Enabled = false;
                this.cboCostCentre.Enabled = false;
                this.cboRequestedBy.Enabled = false;
                this.cboRequestTakenBy.Enabled = false;
                this.cboAssignedTo.Enabled = false;
            }
            else
            {
                txtCSRNumber.Text = "CSR # will be assigned upon saving";
                cboStatus.SelectedIndex = 1;
                cboStatus.Enabled = false;
                btnCreateEvent.Enabled = false;

                lblEventsWarning.Visible = true;
                //btnOK.Location = new Point(262, 444);
                //btnCancel.Location = new Point(374, 444);

            }

            if (dgvEventsList.Rows.Count == 0)
            {
                dgvEventsList.Columns.Add("EventId", "ActivityId");
                dgvEventsList.Columns.Add("EventDatetime", "Activity Time");
                dgvEventsList.Columns.Add("EventCreatedBy", "Creator");
                dgvEventsList.Columns.Add("EventDescription", "Activity Details");
                dgvEventsList.Columns.Add("EventAssignedTo", "assignedTo To");
                dgvEventsList.Columns["EventDatetime"].ValueType = typeof(DateTime);

            }

         

            fillEventsGrid();
        }


        private void fillEventsGrid()
        {
            dtCustomerServiceRequestEvents = BL.CustomerServiceRequest.GetEventsList(txtCSRNumber.Text);
            dgvEventsList.Rows.Clear();

            if ((dtCustomerServiceRequestEvents != null)
                   && (dtCustomerServiceRequestEvents.Rows.Count > 0))
            {
                int j = 0;
                foreach (DataRow dtRow in dtCustomerServiceRequestEvents.Rows)
                {
                    this.dgvEventsList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["id"])))
                    {
                        this.dgvEventsList.Rows[j].Cells["EventId"].Value = dtRow["id"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EventDatetime"])))
                    {
                        this.dgvEventsList.Rows[j].Cells["EventDatetime"].Value = dtRow["EventDatetime"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EventCreatedBy"])))
                    {
                        this.dgvEventsList.Rows[j].Cells["EventCreatedBy"].Value = dtRow["EventCreatedBy"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EventDescription"])))
                    {
                        this.dgvEventsList.Rows[j].Cells["EventDescription"].Value = dtRow["EventDescription"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EventAssignedTo"])))
                    {
                        this.dgvEventsList.Rows[j].Cells["EventAssignedTo"].Value = dtRow["EventAssignedTo"];
                    }
                    j++;
                }
            }

            this.setEventsGrid();
        }

        private void setEventsGrid()
        {
            dgvEventsList.Columns["EventId"].Visible = false;
            dgvEventsList.Columns["EventAssignedTo"].Visible = false;

            dgvEventsList.Columns["EventDescription"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvEventsList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvEventsList.Columns["EventDescription"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvEventsList.Columns["EventDatetime"].Width = ((dgvEventsList.Width * 17) / 100);
            dgvEventsList.Columns["EventCreatedBy"].Width = ((dgvEventsList.Width * 15) / 100);
            dgvEventsList.Columns["EventDescription"].Width = ((dgvEventsList.Width * 64) / 100);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                SaveData();
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.drResult = DialogResult.Cancel;
            this.Close();
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboCostCentre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.custId = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.costCentre = VC.ToInt32(this.cboCostCentre.SelectedValue);
            try
            {
                if (this.custId != 0 && this.costCentre != 0)
                {
                    BL.Customer.FillCustomerContactComboboxForSelectedCustomerAndDivision(this.cboRequestedBy, true, Enums.SelectAllEnum.Select, this.custId, this.costCentre);
                }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
        }

        private void cboCostCentre_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.custId = VC.ToInt32(this.cboCustomer.SelectedValue);
            this.costCentre = VC.ToInt32(this.cboCostCentre.SelectedValue);
            try
            {
                if (this.custId != 0 && this.costCentre != 0)
                {
                    BL.Customer.FillCustomerContactComboboxForSelectedCustomerAndDivision(this.cboRequestedBy, true, Enums.SelectAllEnum.Select, this.custId, this.costCentre);
                }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
        }

        private void btnCreateEvent_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.validateData())
                {
                    this.status = VC.ToInt32(this.cboStatus.SelectedIndex);
                    CreateEventForm objCreateEventForm = new CreateEventForm();
                    objCreateEventForm.CSRNumber = txtCSRNumber.Text;
                    objCreateEventForm.CustDivId = VC.ToInt32(this.cboCostCentre.SelectedValue);
                    objCreateEventForm.CustomerId = VC.ToInt32(this.cboCustomer.SelectedValue);
                    objCreateEventForm.CustomerName = this.cboCustomer.Text.Trim();
                    objCreateEventForm.CostCenterName = this.cboCostCentre.Text.Trim();
                    objCreateEventForm.csrStatus = this.csrStatus;
                    objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
                    objCreateEventForm.requestTakenBy = this.cboRequestTakenBy.Text;
                    objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
                    objCreateEventForm.timeInitiated = this.dtpTimeInitiated.Text;
                    objCreateEventForm.status = this.status;
                    objCreateEventForm.description = this.txtDescription.Text;
                    objCreateEventForm.MailSubject = this.txtMailSubject.Text;
                    objCreateEventForm.ShowDialog();
                    drResult = objCreateEventForm.DrResult;
                    //dtCustomerServiceRequestEvents = BL.CustomerServiceRequest.GetEventsList(txtCSRNumber.Text);
                    //this.UpdateEventList(dtCustomerServiceRequestEvents);
                    this.fillEventsGrid();             

                }

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void UpdateEventList(DataTable dtCustomerServiceRequestEvents)
        {

            //dgvEventsList.DataSource = dtCustomerServiceRequestEvents;
            UpdateEventString(dtCustomerServiceRequestEvents); 

        }

        #endregion


        #region Functions
        public CustomerServiceRequestEdit()
        {
            InitializeComponent();
        }

        public CustomerServiceRequestEdit(OperationEnum Mode)
        {
            InitializeComponent();
            operation = Mode;
        }

        private void SaveData()
        {
            try
            {
                if (this.validateData())
                {
                    this.setValues();

                    if (operation == OperationEnum.Edit)
                    {
                        //string CSRNumber = BL.CustomerServiceRequest.GetNextCSRNumber();

                        ConnectionString objCon = new ConnectionString();
                        SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                        using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestsUpdate", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@Id", SqlDbType.VarChar).Value = this.id;
                            cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                            cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                            cmd.Parameters.Add("@costCentre", SqlDbType.VarChar).Value = costCentre;
                            cmd.Parameters.Add("@requestedBy", SqlDbType.VarChar).Value = requestedBy;
                            cmd.Parameters.Add("@requestTakenBy", SqlDbType.VarChar).Value = requestTakenBy;
                            cmd.Parameters.Add("@assignedTo", SqlDbType.VarChar).Value = assignedTo;
                            cmd.Parameters.Add("@timeInitiated", SqlDbType.VarChar).Value = timeInitiated;
                            cmd.Parameters.Add("@timeDue", SqlDbType.VarChar).Value = timeDue;
                            cmd.Parameters.Add("@requestTypeId", SqlDbType.VarChar).Value = requestTypeId;
                            cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description;
                            cmd.Parameters.Add("@CustomerContact", SqlDbType.VarChar).Value = customerContact;
                            cmd.Parameters.Add("@status", SqlDbType.VarChar).Value = status;
                            cmd.Parameters.Add("@isBillable", SqlDbType.VarChar).Value = this.isBillable;                           
                            cmd.Parameters.Add("@TimeDueHrs", SqlDbType.VarChar).Value = this.TimeDueHrs;
                            cmd.Parameters.Add("@TimeDueMins", SqlDbType.VarChar).Value = this.TimeDueMins;
                            cmd.Parameters.Add("@TimeInitiatedHrs", SqlDbType.VarChar).Value = this.TimeInitiatedHrs;
                            cmd.Parameters.Add("@TimeInitiatedMins", SqlDbType.VarChar).Value = this.TimeInitiatedMins;
                            cmd.Parameters.Add("@MailSubject", SqlDbType.VarChar).Value = this.mailSubject;
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();

                            this.InsertEventlog(CSRNumber);
                        }

                        if (status == 3)
                        {
                            //Umesh:- uncomment if we want mail on closed
                            string custAbbre = BL.Customer.GetCustomerAbbreviation(VC.ToInt32(this.cboCustomer.SelectedValue));
                            CSRNumber = this.txtCSRNumber.Text;
                            string EventDescription = "CSR is Fulfilled";

                            OpenEventFormAndSaveEntry(EventDescription);


                        }


                    }
                    else if (operation == OperationEnum.Create)
                    {

                        SaveCSRDataWithAutoEventAndSendMail();


                    }
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SaveCSRDataWithAutoEventAndSendMail()
        {
            try
            {

                #region Save the CSR entry

                string CSRNumber = BL.CustomerServiceRequest.GetNextCSRNumber();
                this.txtCSRNumber.Text = CSRNumber;
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestsInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@costCentre", SqlDbType.VarChar).Value = costCentre;
                    cmd.Parameters.Add("@requestedBy", SqlDbType.VarChar).Value = requestedBy;
                    cmd.Parameters.Add("@requestTakenBy", SqlDbType.VarChar).Value = requestTakenBy;
                    cmd.Parameters.Add("@assignedTo", SqlDbType.VarChar).Value = assignedTo;
                    cmd.Parameters.Add("@timeInitiated", SqlDbType.VarChar).Value = timeInitiated;
                    cmd.Parameters.Add("@timeDue", SqlDbType.VarChar).Value = timeDue;
                    cmd.Parameters.Add("@requestTypeId", SqlDbType.VarChar).Value = requestTypeId;
                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description;
                    cmd.Parameters.Add("@CustomerContact", SqlDbType.VarChar).Value = customerContact;
                    cmd.Parameters.Add("@status", SqlDbType.VarChar).Value = status;
                    cmd.Parameters.Add("@isBillable", SqlDbType.VarChar).Value = this.isBillable;
                    cmd.Parameters.Add("@MailSubject", SqlDbType.VarChar).Value = this.mailSubject;
                    cmd.Parameters.Add("@TimeDueHrs", SqlDbType.VarChar).Value = this.TimeDueHrs;
                    cmd.Parameters.Add("@TimeDueMins", SqlDbType.VarChar).Value = this.TimeDueMins;
                    cmd.Parameters.Add("@TimeInitiatedHrs", SqlDbType.VarChar).Value = this.TimeInitiatedHrs;
                    cmd.Parameters.Add("@TimeInitiatedMins", SqlDbType.VarChar).Value = this.TimeInitiatedMins;
                    
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    this.InsertEventlog(CSRNumber);
                }
                #endregion

                string custAbbre = BL.Customer.GetCustomerAbbreviation(VC.ToInt32(this.cboCustomer.SelectedValue));
                CSRNumber = this.txtCSRNumber.Text;
                string EventDescription = CSRNumber + " is created, " + custAbbre + ", " + this.cboCostCentre.Text.Trim() + ", " + this.cboRequestType.Text.Trim();

                OpenEventFormAndSaveEntry(EventDescription);

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
        }



        private void OpenEventFormAndSaveEntry(string eventDescr)
        {
        
            if (eventDescr.Length > 128)
            {
                eventDescr = eventDescr.Substring(0, 128);
            }
        
            OperationEnum operation = OperationEnum.Create;
            this.status = VC.ToInt32(this.cboStatus.SelectedIndex);
            CreateEventForm objCreateEventForm = new CreateEventForm(operation);
            objCreateEventForm.operationEnum = OperationEnum.Create;
            objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
            objCreateEventForm.CustDivId = VC.ToInt32(this.cboCostCentre.SelectedValue);
            objCreateEventForm.CustomerId = VC.ToInt32(this.cboCustomer.SelectedValue);
            objCreateEventForm.CustomerName = this.cboCustomer.Text.Trim();
            objCreateEventForm.CostCenterName = this.cboCostCentre.Text.Trim();
            objCreateEventForm.csrStatus = this.csrStatus;
            objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
            objCreateEventForm.requestTakenBy = this.cboRequestTakenBy.Text;
            objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
            objCreateEventForm.timeInitiated = this.dtpTimeInitiated.Text;
            objCreateEventForm.status = this.status;
            objCreateEventForm.description = this.txtDescription.Text;
            objCreateEventForm.eventAutoDescription = eventDescr;
            objCreateEventForm.MailSubject = this.txtMailSubject.Text;
            objCreateEventForm.Show();
        }


        private bool validateData()
        {
            bool validFlag = true;
            errorProvider.Clear();
            try
            {
                if (((this.cboCustomer.SelectedIndex == 0) || (this.cboCustomer.SelectedIndex == -1))
                 && (((string.IsNullOrEmpty(this.cboCustomer.Text.Trim())))
                 || (this.cboCustomer.Text.Trim() ==
                 VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboCustomer, "Please select Customer");
                    this.cboCustomer.Select();
                    validFlag = false;
                }
                if (((this.cboCostCentre.SelectedIndex == 0) || (this.cboCostCentre.SelectedIndex == -1))
                && (((string.IsNullOrEmpty(this.cboCostCentre.Text.Trim())))
                || (this.cboCostCentre.Text.Trim() ==
                VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboCostCentre, "Please select Cost Centre");
                    this.cboCostCentre.Select();
                    validFlag = false;
                }
                if (((this.cboRequestType.SelectedIndex == 0) || (this.cboRequestType.SelectedIndex == -1)))
                {
                    errorProvider.SetError(this.cboRequestType, "Please select Request Type");
                    this.cboRequestType.Select();
                    validFlag = false;
                }
                if (((this.cboStatus.SelectedIndex == 0) || (this.cboStatus.SelectedIndex == -1))
                               && (((string.IsNullOrEmpty(this.cboStatus.Text.Trim())))
                               || (this.cboStatus.Text.Trim() ==
                               VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboStatus, "Please select Status");
                    this.cboStatus.Select();
                    validFlag = false;
                }
                if (((this.cboRequestedBy.SelectedIndex == 0) || (this.cboRequestedBy.SelectedIndex == -1))
                             && (((string.IsNullOrEmpty(this.cboRequestedBy.Text.Trim())))
                             || (this.cboRequestedBy.Text.Trim() ==
                             VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboRequestedBy, "Please select Requested By");
                    this.cboRequestedBy.Select();
                    validFlag = false;
                }
                if (((this.cboRequestTakenBy.SelectedIndex == 0) || (this.cboRequestTakenBy.SelectedIndex == -1))
                             && (((string.IsNullOrEmpty(this.cboRequestTakenBy.Text.Trim())))
                             || (this.cboRequestTakenBy.Text.Trim() ==
                             VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboRequestTakenBy, "Please select Request taken by");
                    this.cboRequestTakenBy.Select();
                    validFlag = false;
                }
                if (((this.cboAssignedTo.SelectedIndex == 0) || (this.cboAssignedTo.SelectedIndex == -1))
                             && (((string.IsNullOrEmpty(this.cboAssignedTo.Text.Trim())))
                             || (this.cboAssignedTo.Text.Trim() ==
                             VC.ToString("<" + SelectAllEnum.Select + ">").Trim())))
                {
                    errorProvider.SetError(this.cboAssignedTo, "Please select Assigned to");
                    this.cboAssignedTo.Select();
                    validFlag = false;
                }
                //if (this.cboTimeDueTimeHrs.SelectedIndex == 0)
                //{
                //    errorProvider.SetError(this.cboTimeDueTimeHrs, "Please select Time due Hrs");
                //    this.cboTimeDueTimeHrs.Select();
                //    validFlag = false;
                //}
                //if (this.cboTimeDueTimeMins.SelectedIndex == 0)
                //{
                //    errorProvider.SetError(this.cboTimeDueTimeMins, "Please select Time due Mins");
                //    this.cboTimeDueTimeMins.Select();
                //    validFlag = false;
                //}
                //if (this.cboTimeInitiatedTimeHrs.SelectedIndex == 0)
                //{
                //    errorProvider.SetError(this.cboTimeInitiatedTimeHrs, "Please select initiated Time Hrs");
                //    this.cboTimeInitiatedTimeHrs.Select();
                //    validFlag = false;
                //}
                //if (this.cboTimeInitiatedTimeMins.SelectedIndex == 0)
                //{
                //    errorProvider.SetError(this.cboTimeInitiatedTimeMins, "Please select initiated Time Mins");
                //    this.cboTimeInitiatedTimeMins.Select();
                //    validFlag = false;
                //}


                if (this.txtMailSubject.Text.Trim().Length < 5)
                {
                    errorProvider.SetError(this.txtMailSubject, "Please enter Mail subject");
                    this.txtMailSubject.Select();
                    validFlag = false;
                }
                if (this.txtDescription.Text.Trim().Length < 1)
                {
                    errorProvider.SetError(this.txtDescription, "Please enter Details");
                    this.txtDescription.Select();
                    validFlag = false;
                }
                //if (this.chkBillable.Checked == false && this.chkNonBillable.Checked == false)
                //{
                //    errorProvider.SetError(this.rdoGroupPriority, "Please select Priority");
                //    this.rdoGroupPriority.Select();
                //    validFlag = false;
                //}

                //if (string.IsNullOrEmpty(this.txtRequestedBy.Text.Trim()))
                //{
                //    errorProvider.SetError(this.txtRequestedBy, "Please enter Requested by");
                //    this.txtRequestedBy.Select();
                //    validFlag = false;
                //}
                //if (this.txtRequestedBy.Text.Length > 20)
                //{
                //    errorProvider.SetError(this.txtRequestedBy, "Please enter Requested by less than 20 characters");
                //    this.txtRequestedBy.Select();
                //    validFlag = false;
                //}
                //if (string.IsNullOrEmpty(this.txtRequestTakenBy.Text.Trim()))
                //{
                //    errorProvider.SetError(this.txtRequestTakenBy, "Please enter Request taken by");
                //    this.txtRequestTakenBy.Select();
                //    validFlag = false;
                //}
                //if (this.txtRequestTakenBy.Text.Length >20)
                //{
                //    errorProvider.SetError(this.txtRequestTakenBy, "Please enter Request taken by less than 20 characters");
                //    this.txtRequestTakenBy.Select();
                //    validFlag = false;
                //}
                //if (string.IsNullOrEmpty(this.txtCustomerContact.Text.Trim()))
                //{
                //    errorProvider.SetError(this.txtCustomerContact, "Please enter Customer contact");
                //    this.txtCustomerContact.Select();
                //    validFlag = false;
                //}
                //if (this.txtCustomerContact.Text.Length > 20)
                //{
                //    errorProvider.SetError(this.txtCustomerContact, "Please enter Customer contact less than 20 characters");
                //    this.txtCustomerContact.Select();
                //    validFlag = false;
                //}

                return validFlag;

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private void setValues()
        {
            try
            {

                this.TimeDueHrs = VC.ToInt32(this.cboTimeDueTimeHrs.Text.Trim());
                this.TimeDueMins = VC.ToInt32(this.cboTimeDueTimeMins.Text.Trim());
                this.TimeInitiatedHrs = VC.ToInt32(this.cboTimeInitiatedTimeHrs.Text.Trim());
                this.TimeInitiatedMins = VC.ToInt32(this.cboTimeInitiatedTimeMins .Text.Trim());

                this.custId = VC.ToInt32(this.cboCustomer.SelectedValue);
                this.costCentre = VC.ToInt32(this.cboCostCentre.SelectedValue);
                this.requestTypeId = VC.ToInt32(this.cboRequestType.SelectedIndex);
                this.status = VC.ToInt32(this.cboStatus.SelectedIndex);
                this.requestedBy = VC.ToInt32(this.cboRequestedBy.SelectedValue);
                this.requestTakenBy = VC.ToInt32(this.cboRequestTakenBy.SelectedValue);
                this.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
                //this.timeInitiated = this.dtpTimeInitiated.Text;
                this.timeInitiated = Convert.ToDateTime(this.dtpTimeInitiated.Text + " "  + this.cboTimeInitiatedTimeHrs.Text.ToString()+ ":" +
                               this.cboTimeInitiatedTimeMins.Text.Trim()).ToString("MM/dd/yyyy HH:MM");
                //this.timeDue = this.dtpTimeDue.Text; 
                this.timeDue = Convert.ToDateTime(this.dtpTimeDue.Text + " " + this.cboTimeDueTimeHrs.Text.ToString() + ":" +
                               this.cboTimeDueTimeMins.Text.Trim()).ToString("MM/dd/yyyy HH:MM");
                this.Description = this.txtDescription.Text;
                this.mailSubject = this.txtMailSubject.Text;
                if(this.chkBillable.Checked){
                    this.isBillable = true;
                }
                else{
                    this.isBillable = false;
                }

                if (this.status == 1)
                {
                    this.csrStatus = CSRTypeEnums.Open;
                }
                else if (this.status == 2)
                {
                    this.csrStatus = CSRTypeEnums.InProcess;
                }
                else
                {
                    this.csrStatus = CSRTypeEnums.Closed;
                }
               
                //this.confirmedBy = VC.ToInt32(this.cboConfirmedBy.SelectedValue);
                //this.confirmedToWhom = VC.ToInt32(this.cboConfirmedToWhom.SelectedValue);
                //this.confirmedDatetime = this.dtpConfirmedDateTime.Text;
                //this.customerContact = this.txtCustomerContact.Text;

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }



        /// <summary>
        /// Function makes entry in event log
        /// after saving the customer service requests
        /// Created By  : Umesh W.    Date : 16-Mar-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Customer Service Request";
            objEventLog.OperationType = "Create";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = " Request Created " + DateTime.Now +
                id + " ," +
                " Customer - " + this.cboCustomer.Text.Trim() + " " +
                " ,Cost center - " + this.cboCostCentre.Text.Trim() + " " +
                " ,Requested by - " + this.cboRequestedBy.Text.Trim() + " " +
                " ,Request taken by - " + this.cboRequestTakenBy.Text.Trim() + " " +
                " ,Request type - " + this.cboRequestType.Text.Trim() + " " +
                " ,Time Due - " + this.dtpTimeDue.Text + " " +
                " ,Details - " + this.txtDescription.Text.Trim() + " " +
                " ,Assigned To - " + this.cboAssignedTo.Text.Trim();

            BL.EventLog.EventLogInsert(objEventLog);
        }


        private void UpdateEventString(DataTable dtEventsList)
        {

            this.strEvents.Clear();
            foreach(DataRow dRow in dtEventsList.Rows){

                this.strEvents.Append(dRow["EventDatetime"].ToString() + " " +  dRow["EventCreatedBy"].ToString() + " - " + dRow["EventDescription"].ToString());
                this.strEvents.Append(Environment.NewLine);
            }

            this.lblEventsList.Text = this.strEvents.ToString();

        }

        #endregion

        private void cboCSRPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCSRPriority.SelectedIndex == 0)
            {
                this.cboCSRPriority.ForeColor = Color.Red;
            }
            else
            {
                this.cboCSRPriority.ForeColor = Color.Black;
            }
        }

        private void cboCSRPriority_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.State == DrawItemState.Selected)
            {
                e.Graphics.FillRectangle(Brushes.Red, e.Bounds);
                e.Graphics.DrawString(((ComboBox)sender).Items[e.Index].ToString(), Font, new SolidBrush(Color.White), e.Bounds);
            }
            else
            {
                e.Graphics.FillRectangle(Brushes.LightSteelBlue, e.Bounds);
                e.Graphics.DrawString(((ComboBox)sender).Items[e.Index].ToString(), Font, new SolidBrush(ForeColor), e.Bounds);
            }  
        }

        private void rdoBillable_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void dgvEventsList_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.eventId = Convert.ToInt32(dgvEventsList.SelectedRows[0].Cells["EventId"].Value);
                DataTable dt = BL.CustomerServiceRequest.GetEventDetails(this.eventId);
                //callForm();
                objCreateEventForm = new CreateEventForm(OperationEnum.View);
                objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
                objCreateEventForm.EventId = this.eventId;
                objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
                objCreateEventForm.MailSubject = this.txtMailSubject.Text;
                objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
                objCreateEventForm.description = this.txtDescription.Text;
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void callForm()
        {
            objCreateEventForm = new CreateEventForm(OperationEnum.View);
            objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
            objCreateEventForm.EventId = this.eventId;
            objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
            objCreateEventForm.MailSubject = this.txtMailSubject.Text;
            objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
            objCreateEventForm.description = this.txtDescription.Text;
            //objCreateEventForm.CSRNumber = txtCSRNumber.Text;
            //objCreateEventForm.CustDivId = VC.ToInt32(this.cboCostCentre.SelectedValue);
            //objCreateEventForm.CustomerId = VC.ToInt32(this.cboCustomer.SelectedValue);
            //objCreateEventForm.CustomerName = this.cboCustomer.Text.Trim();
            //objCreateEventForm.csrStatus = this.csrStatus;
            //objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
            //objCreateEventForm.requestTakenBy = this.cboRequestTakenBy.Text;
            //objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
            //objCreateEventForm.timeInitiated = this.dtpTimeInitiated.Text;
            //objCreateEventForm.status = this.status;
            //objCreateEventForm.description = this.txtDescription.Text;
            //objCreateEventForm.MailSubject = this.txtMailSubject.Text;
            objCreateEventForm.ShowDialog();
        }


        private void CreateAutoEvent()
        {
            try
            {
                 //ConnectionString objCon = new ConnectionString();
                 //   SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                 //   using (SqlCommand cmd = new SqlCommand("InsertCustomerServiceRequestEvent", con))
                 //   {
                 //       cmd.CommandType = CommandType.StoredProcedure;
                 //       cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar).Value = "Event status changed from "+prevStatus+ " to"+ newStatus ;
                 //       cmd.Parameters.Add("@EventDatetime", SqlDbType.VarChar).Value = this.eventDateTime;
                 //       cmd.Parameters.Add("@EventCreatedBy", SqlDbType.VarChar).Value = this.eventCreator;
                 //       cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = this.csrNumber;
                 //       con.Open();
                 //       cmd.ExecuteNonQuery();
                 //       con.Close();
                 //   }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void chkBillable_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkBillable.Checked == true)
            {
                this.chkBillable.BackColor = Color.Red;
                //this.chkNonBillable.Checked = false;
            }
            if (this.chkBillable.Checked == false)
            {
                this.chkBillable.BackColor = Control.DefaultBackColor;
                //this.chkNonBillable.Checked = true;
                //this.chkBillable.Checked = false;
            }
           
        }

        private void chkNonBillable_CheckedChanged(object sender, EventArgs e)
        {
            //if (this.chkNonBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Control.DefaultBackColor;
            //    //this.chkNonBillable.Checked = true;
            //    this.chkBillable.Checked = false;
            //}
            //if (this.chkBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Color.Red;
            //    this.chkNonBillable.Checked = false;
            //}
            
        }

        private void chkBillable_CheckStateChanged(object sender, EventArgs e)
        {
            //if (this.chkBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Color.Red;
            //    this.chkNonBillable.Checked = false;

            //}

            //if (this.chkNonBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Control.DefaultBackColor;
            //    this.chkNonBillable.Checked = true;
            //}
            
        }

        private void chkNonBillable_CheckStateChanged(object sender, EventArgs e)
        {
            //if (this.chkBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Color.Red;
            //    this.chkNonBillable.Checked = false;

            //}

            //if (this.chkNonBillable.Checked == true)
            //{
            //    this.chkBillable.BackColor = Control.DefaultBackColor;
            //    this.chkNonBillable.Checked = true;
            //}
        }

        //private void SaveCSRAutoEvent()
        //{
        //    objCreateEventForm = new CreateEventForm(OperationEnum.Create, this.cboAssignedTo.SelectedValue.ToString(), dtpTimeInitiated.Text, this.cboRequestedBy.Text, this.cboRequestTakenBy.Text, this.txtDescription.Text);
        //    objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
        //    objCreateEventForm.EventId = this.eventId;
        //    objCreateEventForm.EventAssignedTo = this.eventAssignedTo;
        //    objCreateEventForm.ShowDialog();
        //}

        //private void SaveCSRAutoEvent()
        //{
        //    try
        //    {

        //        ConnectionString objCon = new ConnectionString();
        //        SqlConnection con = new SqlConnection(objCon.GetConnectionString());
        //        using (SqlCommand cmd = new SqlCommand("InsertCustomerServiceRequestEvent", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar).Value = "CSR is Fulfilled";
        //            cmd.Parameters.Add("@EventDatetime", SqlDbType.VarChar).Value = DateTime.Now;
        //            cmd.Parameters.Add("@EventCreatedBy", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
        //            cmd.Parameters.Add("@EventAssignedTo", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
        //            cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = this.txtCSRNumber.Text;
        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //            con.Close();
        //        }
        //        //this.Close();

        //        this.SendCSRAutoMailOnOpenAndClosed();
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        private void SaveCSRAutoEventOnFirst()
        {
            try
            {
                    string custAbbre = BL.Customer.GetCustomerAbbreviation(VC.ToInt32(this.cboCustomer.SelectedValue));
                    string CSRNumber = this.txtCSRNumber.Text;
                    string EventDescription = CSRNumber + " is created, " + custAbbre + ", " + this.cboCostCentre.Text.Trim() + ", " + this.cboRequestType.Text.Trim();

                    if (EventDescription.Length > 128)
                    {
                        EventDescription = EventDescription.Substring(0, 128);
                    }
                    ConnectionString objCon = new ConnectionString();
                    SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                    using (SqlCommand cmd = new SqlCommand("InsertCustomerServiceRequestEvent", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@EventDescription", SqlDbType.VarChar).Value = EventDescription;
                        cmd.Parameters.Add("@EventDatetime", SqlDbType.VarChar).Value = DateTime.Now;
                        cmd.Parameters.Add("@EventCreatedBy", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                        cmd.Parameters.Add("@EventAssignedTo", SqlDbType.VarChar).Value = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                        cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    //if (this.prevEventStatus != VC.ToInt32(this.cboStatus.SelectedValue))
                    //{
                        this.SendCSRAutoMailOnOpenAndClosed();

                    //}
                    //this.Close();

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SaveCSREventOnOpenAndClosed()
        {
            try
            {

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SendCSRAutoMailOnOpenAndClosed()
        {


            //this.sbEventDescription.Append("CSR Number - "+this.txtCSRNumber.Text);
            //this.sbEventDescription.Append(Environment.NewLine);
            //this.sbEventDescription.Append(",  Cost Center - " + this.cboCostCentre.Text.Trim());
            //this.sbEventDescription.Append(Environment.NewLine);
            //this.sbEventDescription.Append(",  Requested by - " + this.cboRequestType.Text.Trim());
            //string custAbbre = BL.Customer.GetCustomerAbbreviation(VC.ToInt32(this.cboCustomer.SelectedValue));

            try
            {
                this.sendCSRMail();
                 //ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
                 //objReportViewerForm.ReportName = ReportNameEnum.CustomerServiceRequest;
                 //objReportViewerForm.CSRNumber = this.txtCSRNumber.Text;
                 //objReportViewerForm.CustomerID = this.custId;
                 //objReportViewerForm.DivisionID = this.costCentre;
                 //objReportViewerForm.CustomerName = this.cboCustomer.Text;
                 //objReportViewerForm.CSRTypeName = this.csrStatus;
                 //objReportViewerForm.EventDetails = this.sbEventDescription; //this.txtCSRNumber.Text + " is created, " + custAbbre + ", " + this.cboCostCentre.Text.Trim() + ", " + this.cboRequestType.Text.Trim();
                 //objReportViewerForm.Show();
                 //objReportViewerForm.Hide();
                 //objReportViewerForm.createPDFandSendEmail();
                 //objReportViewerForm.Close();
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void dgvEventsList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.eventId = Convert.ToInt32(dgvEventsList.SelectedRows[0].Cells["EventId"].Value);
            //callForm();
            DataTable dt = BL.CustomerServiceRequest.GetEventDetails(this.eventId);
            //callForm();
            if (dt.Rows.Count > 0)
            {
                objCreateEventForm = new CreateEventForm(OperationEnum.View);
                objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
                objCreateEventForm.EventId = this.eventId;
                objCreateEventForm.assignedTo = Convert.ToInt32(dt.Rows[0]["EventAssignedTo"].ToString());
                objCreateEventForm.MailSubject = this.txtMailSubject.Text;
                objCreateEventForm.requestedBy = dt.Rows[0]["EventCreatedBy"].ToString();
                objCreateEventForm.description = dt.Rows[0]["EventDescription"].ToString();
                objCreateEventForm.timeInitiated = dt.Rows[0]["EventDatetime"].ToString();
                objCreateEventForm.ShowDialog();
            }
            //objCreateEventForm = new CreateEventForm(OperationEnum.View);
            //objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
            //objCreateEventForm.EventId = this.eventId;
            //objCreateEventForm.assignedTo = VC.ToInt32(this.cboAssignedTo.SelectedValue);
            //objCreateEventForm.MailSubject = this.txtMailSubject.Text;
            //objCreateEventForm.requestedBy = this.cboRequestedBy.Text;
            //objCreateEventForm.description = this.txtDescription.Text;

            //objCreateEventForm = new CreateEventForm(OperationEnum.Create);
            //objCreateEventForm.CSRNumber = this.txtCSRNumber.Text;
            //objCreateEventForm.EventId = this.eventId;
            //objCreateEventForm.ShowDialog();
        }

        private void sendCSRMail()
        {
            try
            {
                #region DataTable definition
                DataTable dtFinalDataCSR = new DataTable();

                dtFinalDataCSR.Columns.Add("DateTime");
                dtFinalDataCSR.Columns.Add("Activity");
                dtFinalDataCSR.Columns.Add("Details");

                string ccEmailIds = string.Empty;

        
                #endregion
                //BL.User.GetUserEmailId();
                DataTable dt = BL.CustomerServiceRequest.GetCSRMailDetails(this.txtCSRNumber.Text);

                if (!string.IsNullOrEmpty(BL.User.GetUserEmailId(Convert.ToInt32(this.cboAssignedTo.SelectedValue))))
                {
                    ccEmailIds = BL.User.GetUserEmailId(Convert.ToInt32(this.cboAssignedTo.SelectedValue));
                }
                 

                foreach (DataRow r in dt.Rows)
                {
                    if(!string.IsNullOrEmpty(BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()))))
                    {
                        if (!string.IsNullOrEmpty(ccEmailIds))
                        {
                            ccEmailIds = ccEmailIds + "," + BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()));
                        }
                        else
                        {
                            ccEmailIds =  BL.User.GetUserEmailId(Convert.ToInt32(r["EventAssignedTo"].ToString()));
                        }

                    }
                }

                DataRow row = dtFinalDataCSR.NewRow();
                row["DateTime"] = dtpTimeInitiated.Text;
                row["Activity"] = "CSR created";
                row["Details"] = "Request acknowledged";
                dtFinalDataCSR.Rows.Add(row);


                row = dtFinalDataCSR.NewRow();
                row["DateTime"] = dtpTimeInitiated.Text;
                row["Activity"] = "Requested by";
                row["Details"] = this.cboRequestedBy.Text;
                dtFinalDataCSR.Rows.Add(row);


                row = dtFinalDataCSR.NewRow();
                row["DateTime"] = dtpTimeInitiated.Text;
                row["Activity"] = "Request taken by";
                row["Details"] = this.cboRequestTakenBy.Text;
                dtFinalDataCSR.Rows.Add(row);


                row = dtFinalDataCSR.NewRow();
                row["DateTime"] = dtpTimeInitiated.Text;
                row["Activity"] = "Details";
                row["Details"] = this.txtDescription.Text;
                dtFinalDataCSR.Rows.Add(row);


                row = dtFinalDataCSR.NewRow();
                row["DateTime"] = dtpTimeInitiated.Text;
                row["Activity"] = "Assigned to";
                row["Details"] = this.cboAssignedTo.Text;
                dtFinalDataCSR.Rows.Add(row);

                //List<User> objUser = new List<User>();
                //objUser = BL.User.UserSelect(Status);

                //DataTable dtUser = Classes.Common.ListToDataTable(objUser);


                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        row = dtFinalDataCSR.NewRow();
                        row["DateTime"] = r["EventDatetime"];
                        row["Activity"] = "Assigned to: "+ r["AssignedTo"];
                        row["Details"] = r["EventDescription"];
                        dtFinalDataCSR.Rows.Add(row);

                    }

                }

                //row = dtFinalDataCSR.NewRow();
                //row["DateTime"] = "08/28/2023";
                //row["Activity"] = "CSR created";
                //row["Details"] = "Request acknowledged";
                //dtFinalDataCSR.Rows.Add(row);


                //row = dtFinalDataCSR.NewRow();
                //row["DateTime"] = "08/28/2023";
                //row["Activity"] = "CSR created";
                //row["Details"] = "Request acknowledged";
                //dtFinalDataCSR.Rows.Add(row);

                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtFinalDataCSR);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.CustomerServiceRequest
                    , dsProductionStatistics, 0, 0, ccEmailIds);

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void OpenReportViewer(Enums.ReportNameEnum objRptName
      , DataSet dsReportDataset, Double totalWt, double wtIgnored, string ccEmailids)
        {
            try
            {

                this.sbEventDescription.Append("CSR Number - " + this.txtCSRNumber.Text);
                this.sbEventDescription.Append(Environment.NewLine);
                this.sbEventDescription.Append(",  Cost Center - " + this.cboCostCentre.Text.Trim());
                this.sbEventDescription.Append(Environment.NewLine);
                this.sbEventDescription.Append(",  Requested by - " + this.cboRequestType.Text.Trim());

                //objReportViewerForm.DsReportData = dsReportDataset;
                //objReportViewerForm.ReportName = ReportNameEnum.CustomerServiceRequest;
                //objReportViewerForm.CSRNumber = this.CSRNumber;
                //objReportViewerForm.CustomerID = this.customerId;
                //objReportViewerForm.DivisionID = this.custDivId;
                //objReportViewerForm.CustomerName = this.custName;
                //objReportViewerForm.CSRTypeName = this.csrTypeName;
                //objReportViewerForm.EventDetails = this.sbEventDetails;
                //objReportViewerForm.CreatedBy = this.cboEventCreator.Text.Trim();
                //objReportViewerForm.EventTime = this.dtpEventTime.Text;
                //objReportViewerForm.EventDescription = this.txtEventDescription.Text.Trim();
                //objReportViewerForm.ReportParameters = this.GetReportParameters();
                //objReportViewerForm.Show();
                //objReportViewerForm.Hide();
                //objReportViewerForm.createPDFandSendEmail();
                //objReportViewerForm.Close();
                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.CustomerServiceRequest;
                objReportViewerForm.CSRNumber = this.txtCSRNumber.Text;
                objReportViewerForm.CustomerID = this.custId;
                objReportViewerForm.DivisionID = this.costCentre;
                objReportViewerForm.CustomerName = this.cboCustomer.Text;
                objReportViewerForm.CsrCCEmailids = ccEmailids;
                objReportViewerForm.CSRTypeName = this.csrStatus;
                if (operation == OperationEnum.Create)
                {
                    objReportViewerForm.EventDetails = this.sbEventDescription;
                }    
                objReportViewerForm.ReportParameters = this.GetReportParameters();
                objReportViewerForm.Show();
                objReportViewerForm.createPDFandSendEmail();


            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private List<ReportParameter> GetReportParameters(
           )
        {
            try
            {
                this.status = VC.ToInt32(this.cboStatus.SelectedIndex);
                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();


                if (this.status == 1)
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "HeadLine", this.txtCSRNumber.Text + " Update #0"));
                }
                else if (this.status == 2)
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "HeadLine", this.txtCSRNumber.Text + " Update #1"));
                }
                else
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "HeadLine", this.txtCSRNumber.Text + " Update #2"));
                }

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

    }
}
