using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class CustomerServiceRequestForm : Form
    {
        #region private variables
        private CustomerServiceRequestEdit objCustomerServiceRequestsEdit;
        private OperationEnum operation;
        private int id;
        private int selectedIndex;
        private DialogResult drResult;  
        private int selectedCustId ;
        private int selectedCostCentreId ;
        private string selectedTab;
        #endregion


        public CustomerServiceRequestForm()
        {
            InitializeComponent();
        }

        public CustomerServiceRequestForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);


        }

        private void CustomerServiceRequestForm_Load(object sender, EventArgs e)
        {

            TabPage currentTab = tabControl.SelectedTab;
            this.selectedTab = currentTab.Text;
            this.selectedTab = "tabOpenCSR";


            BL.Customer.FillCustomerCombobox(this.cbo_Customer, true, Enums.SelectAllEnum.All);

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cbo_CostCenter, true, SelectAllEnum.All, 0);

            this.cbo_Customer.SelectedIndex = 0;
            this.cbo_CostCenter.SelectedIndex = 0;
            this.cboQuickTurn.SelectedIndex = 0;

            // Get the Name of HOST  
            //string hostName = Dns.GetHostName();
            //Console.WriteLine(hostName);

            // Get the IP from GetHostByName method of dns class.
            //string IP = Dns.GetHostByName(hostName).AddressList[0].ToString();
            //Console.WriteLine("IP Address is : " + IP);

            //BL.Common.UpdateUserSessionLoggedInsert(hostName, IP);

            //if (dgvCustomerServiceRequestsList.Rows.Count == 0)
            //{
            //    dgvCustomerServiceRequestsList.Columns.Add("ID", "ID");
            //    dgvCustomerServiceRequestsList.Columns.Add("CSRNumber", "CSR Number");
            //    dgvCustomerServiceRequestsList.Columns.Add("Customer", "Customer");
            //    dgvCustomerServiceRequestsList.Columns.Add("CostCentre", "Cost Center");
            //    dgvCustomerServiceRequestsList.Columns.Add("custId", "CustomerID");
            //    dgvCustomerServiceRequestsList.Columns.Add("costCentreId", "Cost CenterID");
            //    dgvCustomerServiceRequestsList.Columns.Add("RequestedBy", "Requested By");
            //    dgvCustomerServiceRequestsList.Columns.Add("RequestTakenBy", "Request Taken By");
            //    dgvCustomerServiceRequestsList.Columns.Add("RequestById", "RequestById");
            //    dgvCustomerServiceRequestsList.Columns.Add("RequestTakenByID", "RequestTakenByID");                
            //    dgvCustomerServiceRequestsList.Columns.Add("assignedToId", "assignedToId");
            //    dgvCustomerServiceRequestsList.Columns.Add("AssignedTo", "AssignedTo");
            //    dgvCustomerServiceRequestsList.Columns.Add("CustomerContact", "Customer Contact");
            //    dgvCustomerServiceRequestsList.Columns.Add("InitiatedTime", "Initiated Time");
            //    dgvCustomerServiceRequestsList.Columns.Add("DueTime", "Due Time");
            //    dgvCustomerServiceRequestsList.Columns.Add("Status", "Status");
            //    dgvCustomerServiceRequestsList.Columns.Add("IsBillable", "IsBillable");
            //    //dgvCustomerServiceRequestsList.Columns.Add("ConfirmedByID", "ConfirmedByID");
            //    //dgvCustomerServiceRequestsList.Columns.Add("ConfirmedDateTime", "ConfirmedDateTime");
            //    //dgvCustomerServiceRequestsList.Columns.Add("WhomConfirmedById", "WhomConfirmedById");
            //    //dgvCustomerServiceRequestsList.Columns.Add("ConfirmedBy", "ConfirmedBy");
            //    //dgvCustomerServiceRequestsList.Columns.Add("ToWhomConfirmedBy", "ToWhomConfirmedBy");
            //    dgvCustomerServiceRequestsList.Columns["InitiatedTime"].ValueType = typeof(DateTime);
            //    dgvCustomerServiceRequestsList.Columns["DueTime"].ValueType = typeof(DateTime);
                
            //}

            //AddHeaderRows();

            //FillGrid("HumanRedableCartID", false);
            //FillOpenCSRGrid("HumanRedableCartID", false);
            //FillInProcessCSRGrid("HumanRedableCartID", false);
            //FillClosedCSRGrid("HumanRedableCartID", false);

            FillOpenCSRGrid();
        }

        private void AddHeaderRows()
        {
            if (dgvOpenData.Rows.Count == 0)
            {
                dgvOpenData.Columns.Add("ID", "ID");
                dgvOpenData.Columns.Add("CSRNumber", "CSR Number");
                dgvOpenData.Columns.Add("Customer", "Customer");
                dgvOpenData.Columns.Add("CostCentre", "Cost Center");
                dgvOpenData.Columns.Add("custId", "CustomerID");
                dgvOpenData.Columns.Add("costCentreId", "Cost CenterID");
                dgvOpenData.Columns.Add("RequestedBy", "Requested By");
                dgvOpenData.Columns.Add("RequestTakenBy", "Request Taken By");
                dgvOpenData.Columns.Add("RequestById", "RequestById");
                dgvOpenData.Columns.Add("RequestTakenByID", "RequestTakenByID");
                dgvOpenData.Columns.Add("assignedToId", "assignedToId");
                dgvOpenData.Columns.Add("AssignedTo", "AssignedTo");
                dgvOpenData.Columns.Add("CustomerContact", "Customer Contact");
                dgvOpenData.Columns.Add("InitiatedTime", "Initiated Time");
                dgvOpenData.Columns.Add("DueTime", "Due Time");
                dgvOpenData.Columns.Add("Status", "Status");
                dgvOpenData.Columns.Add("IsBillable", "IsBillable");
                //dgvOpenDatast.Columns.Add("ConfirmedByID", "ConfirmedByID");
                //dgvOpenDatast.Columns.Add("ConfirmedDateTime", "ConfirmedDateTime");
                //dgvOpenDatast.Columns.Add("WhomConfirmedById", "WhomConfirmedById");
                //dgvOpenDatast.Columns.Add("ConfirmedBy", "ConfirmedBy");
                //dgvOpenDatast.Columns.Add("ToWhomConfirmedBy", "ToWhomConfirmedBy");
                dgvOpenData.Columns["InitiatedTime"].ValueType = typeof(DateTime);
                dgvOpenData.Columns["DueTime"].ValueType = typeof(DateTime);
            }

            if (dgvInProcessData.Rows.Count == 0)
            {
                dgvInProcessData.Columns.Add("ID", "ID");
                dgvInProcessData.Columns.Add("CSRNumber", "CSR Number");
                dgvInProcessData.Columns.Add("Customer", "Customer");
                dgvInProcessData.Columns.Add("CostCentre", "Cost Center");
                dgvInProcessData.Columns.Add("custId", "CustomerID");
                dgvInProcessData.Columns.Add("costCentreId", "Cost CenterID");
                dgvInProcessData.Columns.Add("RequestedBy", "Requested By");
                dgvInProcessData.Columns.Add("RequestTakenBy", "Request Taken By");
                dgvInProcessData.Columns.Add("RequestById", "RequestById");
                dgvInProcessData.Columns.Add("RequestTakenByID", "RequestTakenByID");
                dgvInProcessData.Columns.Add("assignedToId", "assignedToId");
                dgvInProcessData.Columns.Add("AssignedTo", "AssignedTo");
                dgvInProcessData.Columns.Add("CustomerContact", "Customer Contact");
                dgvInProcessData.Columns.Add("InitiatedTime", "Initiated Time");
                dgvInProcessData.Columns.Add("DueTime", "Due Time");
                dgvInProcessData.Columns.Add("Status", "Status");
                dgvInProcessData.Columns.Add("IsBillable", "IsBillable");
                //dgvInProcessDatatast.Columns.Add("ConfirmedByID", "ConfirmedByID");
                //dgvInProcessDatatast.Columns.Add("ConfirmedDateTime", "ConfirmedDateTime");
                //dgvInProcessDatatast.Columns.Add("WhomConfirmedById", "WhomConfirmedById");
                //dgvInProcessDatatast.Columns.Add("ConfirmedBy", "ConfirmedBy");
                //dgvInProcessDatatast.Columns.Add("ToWhomConfirmedBy", "ToWhomConfirmedBy");
                dgvInProcessData.Columns["InitiatedTime"].ValueType = typeof(DateTime);
                dgvInProcessData.Columns["DueTime"].ValueType = typeof(DateTime);
            }
            if (dgvClosedData.Rows.Count == 0)
            {
                dgvClosedData.Columns.Add("ID", "ID");
                dgvClosedData.Columns.Add("CSRNumber", "CSR Number");
                dgvClosedData.Columns.Add("Customer", "Customer");
                dgvClosedData.Columns.Add("CostCentre", "Cost Center");
                dgvClosedData.Columns.Add("custId", "CustomerID");
                dgvClosedData.Columns.Add("costCentreId", "Cost CenterID");
                dgvClosedData.Columns.Add("RequestedBy", "Requested By");
                dgvClosedData.Columns.Add("RequestTakenBy", "Request Taken By");
                dgvClosedData.Columns.Add("RequestById", "RequestById");
                dgvClosedData.Columns.Add("RequestTakenByID", "RequestTakenByID");
                dgvClosedData.Columns.Add("assignedToId", "assignedToId");
                dgvClosedData.Columns.Add("AssignedTo", "AssignedTo");
                dgvClosedData.Columns.Add("CustomerContact", "Customer Contact");
                dgvClosedData.Columns.Add("InitiatedTime", "Initiated Time");
                dgvClosedData.Columns.Add("DueTime", "Due Time");
                dgvClosedData.Columns.Add("Status", "Status");
                dgvClosedData.Columns.Add("IsBillable", "IsBillable");
                //dgvClosedDatatatast.Columns.Add("ConfirmedByID", "ConfirmedByID");
                //dgvClosedDatatatast.Columns.Add("ConfirmedDateTime", "ConfirmedDateTime");
                //dgvClosedDatatatast.Columns.Add("WhomConfirmedById", "WhomConfirmedById");
                //dgvClosedDatatatast.Columns.Add("ConfirmedBy", "ConfirmedBy");
                //dgvClosedDatatatast.Columns.Add("ToWhomConfirmedBy", "ToWhomConfirmedBy");
                dgvClosedData.Columns["InitiatedTime"].ValueType = typeof(DateTime);
                dgvClosedData.Columns["DueTime"].ValueType = typeof(DateTime);
            }
        }

        private void FillGridByTabs(string orderByColumnName, bool orderbySeq, DataTable dtCustomerServiceRequests)
        {
            dgvOpenData.Rows.Clear();
            dgvInProcessData.Rows.Clear();
            dgvClosedData.Rows.Clear();
            //dgvCustomerServiceRequestsList.DataSource = null;

            if ((dtCustomerServiceRequests != null)
                   && (dtCustomerServiceRequests.Rows.Count > 0))
            {
                int j = 0;

                // Iterate filtered datatable and fill datagridview.
                foreach (DataRow dtRow in dtCustomerServiceRequests.Rows)
                {
                    this.dgvCustomerServiceRequestsList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["ID"].Value = dtRow["ID"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CSRNumber"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["CSRNumber"].Value =
                            dtRow["CSRNumber"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["custId"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["custId"].Value =
                            dtRow["custId"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["costCentreId"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["costCentreId"].Value = dtRow["costCentreId"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["customer"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["customer"].Value =
                            dtRow["customer"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["costCentre"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["costCentre"].Value = dtRow["costCentre"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestById"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestById"].Value =
                            dtRow["RequestById"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestTakenByID"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestTakenByID"].Value =
                            dtRow["RequestTakenByID"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestedBy"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestedBy"].Value =
                            dtRow["RequestedBy"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestTakenBy"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestTakenBy"].Value =
                            dtRow["RequestTakenBy"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["assignedTo"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["assignedTo"].Value =
                            dtRow["assignedTo"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["assignedToId"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["assignedToId"].Value =
                            dtRow["assignedToId"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["timeInitiated"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["InitiatedTime"].Value = dtRow["timeInitiated"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["timeDue"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["DueTime"].Value = dtRow["timeDue"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["customercontact"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["CustomerContact"].Value = dtRow["customercontact"];
                    }
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedByID"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedByID"].Value = dtRow["ConfirmedByID"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedDateTime"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedDateTime"].Value = dtRow["ConfirmedDateTime"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["WhomConfirmedById"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["WhomConfirmedById"].Value = dtRow["WhomConfirmedById"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedBy"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedBy"].Value = dtRow["ConfirmedBy"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ToWhomConfirmedBy"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ToWhomConfirmedBy"].Value = dtRow["ToWhomConfirmedBy"];
                    //}


                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["status"])))
                    {
                        if (dtRow["status"].ToString() == "1")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "Open";
                        }
                        else if (dtRow["status"].ToString() == "2")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "In Process";
                        }
                        else if (dtRow["status"].ToString() == "3")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "Closed";
                        }
                        //this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = dtRow["status"];
                    }

                    j++;
                }
            }
        }

        private void FillOpenCSRGrid()
        {
            // Fetch data from the business layer
            DataTable dtCustomerServiceRequestsAll = BL.CustomerServiceRequest.GetCustomerServiceRequests();

            //// Apply filtering based on cboQuickTurn
            string filter = "status = 1";
            if (cboQuickTurn.SelectedIndex == 1)
            {
                filter += " AND IsBillable = True";
            }
            else if (cboQuickTurn.SelectedIndex == 2)
            {
                filter += " AND IsBillable = False";
            }

            if (cbo_Customer.SelectedIndex != 0)
            {
                filter += " AND custId = " + this.cbo_Customer.SelectedValue;
            }

            if (cbo_CostCenter.SelectedIndex > 0)
            {
                filter += " AND costCentreId = " + this.cbo_CostCenter.SelectedValue;
            }

            DataView dvFilter = new DataView(dtCustomerServiceRequestsAll)
            {
                RowFilter = filter
            };
        
            //// Convert filtered data to a DataTable
            DataTable dtCustomerServiceRequests = dvFilter.ToTable();
        
            // Check if data exists
            if (dtCustomerServiceRequests.Rows.Count == 0)
            {
                dgvOpenData.DataSource = null; // Safely unbind
                return;
            }
        
            // Map DataTable to DataGridView
            dgvOpenData.DataSource = dtCustomerServiceRequests;
        
            // Set DataGridView column properties
            dgvOpenData.Columns["timeInitiated"].DefaultCellStyle.Format = "g"; // General date/time
            dgvOpenData.Columns["timeDue"].DefaultCellStyle.Format = "g";
        
            // Call additional setup for the grid
            SetCSROpenGrid();
        }

        private void SetCSROpenGrid()
        {

            dgvOpenData.Columns["id"].Visible = false;
            dgvOpenData.Columns["custId"].Visible = false;
            dgvOpenData.Columns["costCentreId"].Visible = false;
            dgvOpenData.Columns["RequestById"].Visible = false;
            dgvOpenData.Columns["RequestTakenByID"].Visible = false;
            dgvOpenData.Columns["assignedToId"].Visible = false;
            dgvOpenData.Columns["requestTypeId"].Visible = false;
            dgvOpenData.Columns["customercontact"].Visible = false;
            dgvOpenData.Columns["ConfirmedByID"].Visible = false;
            dgvOpenData.Columns["ConfirmedDateTime"].Visible = false;
            dgvOpenData.Columns["WhomConfirmedById"].Visible = false;
            dgvOpenData.Columns["DueTimeHrs"].Visible = false;
            dgvOpenData.Columns["DueTimeMin"].Visible = false;
            dgvOpenData.Columns["InitiatedTimeHrs"].Visible = false;
            dgvOpenData.Columns["InitiatedTimeMins"].Visible = false;
            dgvOpenData.Columns["ConfirmedBy"].Visible = false;
            dgvOpenData.Columns["ToWhomConfirmedBy"].Visible = false;


            dgvOpenData.Columns["CSRNumber"].HeaderText = "CSR Number";
            dgvOpenData.Columns["customer"].HeaderText = "Customer";
            dgvOpenData.Columns["costCentre"].HeaderText = "Cost Center";
            dgvOpenData.Columns["RequestedBy"].HeaderText = "Requested By";
            dgvOpenData.Columns["RequestTakenBy"].HeaderText = "Request Taken By";
            dgvOpenData.Columns["AssignedTo"].HeaderText = "Assigned To";
            dgvOpenData.Columns["timeInitiated"].HeaderText = "Time Initiated";
            dgvOpenData.Columns["timeDue"].HeaderText = "Time Due";
            dgvOpenData.Columns["status"].HeaderText = "Status";
            dgvOpenData.Columns["MailSubject"].HeaderText = "Mail Subject";
            dgvOpenData.Columns["IsBillable"].HeaderText = "Is Billable";


            dgvOpenData.Columns["CSRNumber"].Width = ((dgvOpenData.Width * 8) / 100);
            dgvOpenData.Columns["customer"].Width = ((dgvOpenData.Width * 14) / 100);
            dgvOpenData.Columns["costCentre"].Width = ((dgvOpenData.Width * 5) / 100);
            dgvOpenData.Columns["RequestedBy"].Width = ((dgvOpenData.Width * 11) / 100);
            dgvOpenData.Columns["RequestTakenBy"].Width = ((dgvOpenData.Width * 11) / 100);
            dgvOpenData.Columns["AssignedTo"].Width = ((dgvOpenData.Width * 11) / 100);
            dgvOpenData.Columns["timeInitiated"].Width = ((dgvOpenData.Width * 10) / 100);
            dgvOpenData.Columns["timeDue"].Width = ((dgvOpenData.Width * 10) / 100);
            dgvOpenData.Columns["status"].Width = ((dgvOpenData.Width * 2) / 100);
            dgvOpenData.Columns["MailSubject"].Width = ((dgvOpenData.Width * 10) / 100);
            dgvOpenData.Columns["IsBillable"].Width = ((dgvOpenData.Width * 7) / 100);

            
            //if (dgvOpenData.Columns["ID"] != null) dgvOpenData.Columns["ID"].Visible = false;
            //if (dgvOpenData.Columns["custId"] != null) dgvOpenData.Columns["custId"].Visible = false;
            //if (dgvOpenData.Columns["costCentreId"] != null) dgvOpenData.Columns["costCentreId"].Visible = false;
            //if (dgvOpenData.Columns["RequestById"] != null) dgvOpenData.Columns["RequestById"].Visible = false;
            //if (dgvOpenData.Columns["RequestTakenByID"] != null) dgvOpenData.Columns["RequestTakenByID"].Visible = false;
            //if (dgvOpenData.Columns["CustomerContact"] != null) dgvOpenData.Columns["CustomerContact"].Visible = false;
            //if (dgvOpenData.Columns["assignedToId"] != null) dgvOpenData.Columns["assignedToId"].Visible = false;

            //if (dgvOpenData.Columns["CSRNumber"] != null) dgvOpenData.Columns["CSRNumber"].Width = ((dgvOpenData.Width * 10) / 100);
            //if (dgvOpenData.Columns["Customer"] != null) dgvOpenData.Columns["Customer"].Width = ((dgvOpenData.Width * 18) / 100);
            //if (dgvOpenData.Columns["CostCentre"] != null) dgvOpenData.Columns["CostCentre"].Width = ((dgvOpenData.Width * 10) / 100);
            //if (dgvOpenData.Columns["RequestedBy"] != null) dgvOpenData.Columns["RequestedBy"].Width = ((dgvOpenData.Width * 10) / 100);
            //if (dgvOpenData.Columns["RequestTakenBy"] != null) dgvOpenData.Columns["RequestTakenBy"].Width = ((dgvOpenData.Width * 11) / 100);
            //if (dgvOpenData.Columns["AssignedTo"] != null) dgvOpenData.Columns["AssignedTo"].Width = ((dgvOpenData.Width * 10) / 100);
            //if (dgvOpenData.Columns["InitiatedTime"] != null) dgvOpenData.Columns["InitiatedTime"].Width = ((dgvOpenData.Width * 12) / 100);
            //if (dgvOpenData.Columns["DueTime"] != null) dgvOpenData.Columns["DueTime"].Width = ((dgvOpenData.Width * 12) / 100);
            //if (dgvOpenData.Columns["Status"] != null) dgvOpenData.Columns["Status"].Width = ((dgvOpenData.Width * 7) / 100);
        }


        private void FillInProcessCSRGrid()
        {
            // Fetch data from the business layer
            DataTable dtCustomerServiceRequestsAll = BL.CustomerServiceRequest.GetCustomerServiceRequests();

            //// Apply filtering based on cboQuickTurn
            string filter = "status = 2";
            if (cboQuickTurn.SelectedIndex == 1)
            {
                filter += " AND IsBillable = True";
            }
            else if (cboQuickTurn.SelectedIndex == 2)
            {
                filter += " AND IsBillable = False";
            }

            if (cbo_Customer.SelectedIndex != 0)
            {
                filter += " AND custId = " + this.cbo_Customer.SelectedValue;
            }

            if (cbo_CostCenter.SelectedIndex > 0)
            {
                filter += " AND costCentreId = " + this.cbo_CostCenter.SelectedValue;
            }

            DataView dvFilter = new DataView(dtCustomerServiceRequestsAll)
            {
                RowFilter = filter
            };

            // Convert filtered data to a DataTable
            DataTable dtCustomerServiceRequests = dvFilter.ToTable();

            // Check if data exists
            if (dtCustomerServiceRequests.Rows.Count == 0)
            {
                dgvInProcessData.DataSource = null; // Safely unbind
                return;
            }

            // Map DataTable to DataGridView
            dgvInProcessData.DataSource = dtCustomerServiceRequests;

            // Set DataGridView column properties
            dgvInProcessData.Columns["timeInitiated"].DefaultCellStyle.Format = "g"; // General date/time
            dgvInProcessData.Columns["timeDue"].DefaultCellStyle.Format = "g";

            // Call additional setup for the grid
            SetCSRInProcessGrid();

        }

        private void SetCSRInProcessGrid()
        {

            dgvInProcessData.Columns["id"].Visible = false;
            dgvInProcessData.Columns["custId"].Visible = false;
            dgvInProcessData.Columns["costCentreId"].Visible = false;
            dgvInProcessData.Columns["RequestById"].Visible = false;
            dgvInProcessData.Columns["RequestTakenByID"].Visible = false;
            dgvInProcessData.Columns["assignedToId"].Visible = false;
            dgvInProcessData.Columns["requestTypeId"].Visible = false;
            dgvInProcessData.Columns["customercontact"].Visible = false;
            dgvInProcessData.Columns["ConfirmedByID"].Visible = false;
            dgvInProcessData.Columns["ConfirmedDateTime"].Visible = false;
            dgvInProcessData.Columns["WhomConfirmedById"].Visible = false;
            dgvInProcessData.Columns["DueTimeHrs"].Visible = false;
            dgvInProcessData.Columns["DueTimeMin"].Visible = false;
            dgvInProcessData.Columns["InitiatedTimeHrs"].Visible = false;
            dgvInProcessData.Columns["InitiatedTimeMins"].Visible = false;
            dgvInProcessData.Columns["ConfirmedBy"].Visible = false;
            dgvInProcessData.Columns["ToWhomConfirmedBy"].Visible = false;


            dgvInProcessData.Columns["CSRNumber"].HeaderText = "CSR Number";
            dgvInProcessData.Columns["customer"].HeaderText = "Customer";
            dgvInProcessData.Columns["costCentre"].HeaderText = "Cost Center";
            dgvInProcessData.Columns["RequestedBy"].HeaderText = "Requested By";
            dgvInProcessData.Columns["RequestTakenBy"].HeaderText = "Request Taken By";
            dgvInProcessData.Columns["AssignedTo"].HeaderText = "Assigned To";
            dgvInProcessData.Columns["timeInitiated"].HeaderText = "Time Initiated";
            dgvInProcessData.Columns["timeDue"].HeaderText = "Time Due";
            dgvInProcessData.Columns["status"].HeaderText = "Status";
            dgvInProcessData.Columns["MailSubject"].HeaderText = "Mail Subject";
            dgvInProcessData.Columns["IsBillable"].HeaderText = "Is Billable";
            //dgvInProcessData.Columns["ID"].Visible = false;
            //dgvInProcessData.Columns["custId"].Visible = false;
            //dgvInProcessData.Columns["costCentreId"].Visible = false;
            //dgvInProcessData.Columns["RequestById"].Visible = false;
            //dgvInProcessData.Columns["RequestTakenByID"].Visible = false;
            //dgvInProcessData.Columns["CustomerContact"].Visible = false;
            //dgvInProcessData.Columns["assignedToId"].Visible = false;
            //dgvInProcessData.Columns["CSRNumber"].Width = ((dgvInProcessData.Width * 10) / 100);
            //dgvInProcessData.Columns["Customer"].Width = ((dgvInProcessData.Width * 18) / 100);
            //dgvInProcessData.Columns["CostCentre"].Width = ((dgvInProcessData.Width * 10) / 100);
            //dgvInProcessData.Columns["RequestedBy"].Width = ((dgvInProcessData.Width * 10) / 100);
            //dgvInProcessData.Columns["RequestTakenBy"].Width = ((dgvInProcessData.Width * 11) / 100);
            //dgvInProcessData.Columns["AssignedTo"].Width = ((dgvInProcessData.Width * 10) / 100);
            //dgvInProcessData.Columns["InitiatedTime"].Width = ((dgvInProcessData.Width * 12) / 100);
            //dgvInProcessData.Columns["DueTime"].Width = ((dgvInProcessData.Width * 12) / 100);
            //dgvInProcessData.Columns["Status"].Width = ((dgvInProcessData.Width * 7) / 100);
        }

        private void FillClosedCSRGrid()
        {
            // Fetch data from the business layer
            DataTable dtCustomerServiceRequestsAll = BL.CustomerServiceRequest.GetCustomerServiceRequests();

            // Apply filtering based on cboQuickTurn
            string filter = "status = 3";
            if (cboQuickTurn.SelectedIndex == 1)
            {
                filter += " AND IsBillable = True";
            }
            else if (cboQuickTurn.SelectedIndex == 2)
            {
                filter += " AND IsBillable = False";
            }

            if (cbo_Customer.SelectedIndex != 0)
            {
                filter += " AND custId = " + this.cbo_Customer.SelectedValue;
            }

            if (cbo_CostCenter.SelectedIndex > 0)
            {
                filter += " AND costCentreId = " + this.cbo_CostCenter.SelectedValue;
            }

            DataView dvFilter = new DataView(dtCustomerServiceRequestsAll)
            {
                RowFilter = filter
            };

            // Convert filtered data to a DataTable
            DataTable dtCustomerServiceRequests = dvFilter.ToTable();

            // Check if data exists
            if (dtCustomerServiceRequests.Rows.Count == 0)
            {
                dgvClosedData.DataSource = null; // Safely unbind
                return;
            }

            // Map DataTable to DataGridView
            dgvClosedData.DataSource = dtCustomerServiceRequests;

            // Set DataGridView column properties
            dgvClosedData.Columns["timeInitiated"].DefaultCellStyle.Format = "g"; // General date/time
            dgvClosedData.Columns["timeDue"].DefaultCellStyle.Format = "g";

            // Call additional setup for the grid
            //SetCSROpenGrid();
            SetCSRClosedGrid();

        }

        private void SetCSRClosedGrid()
        {

            dgvClosedData.Columns["id"].Visible = false;
            dgvClosedData.Columns["custId"].Visible = false;
            dgvClosedData.Columns["costCentreId"].Visible = false;
            dgvClosedData.Columns["RequestById"].Visible = false;
            dgvClosedData.Columns["RequestTakenByID"].Visible = false;
            dgvClosedData.Columns["assignedToId"].Visible = false;
            dgvClosedData.Columns["requestTypeId"].Visible = false;
            dgvClosedData.Columns["customercontact"].Visible = false;
            dgvClosedData.Columns["ConfirmedByID"].Visible = false;
            dgvClosedData.Columns["ConfirmedDateTime"].Visible = false;
            dgvClosedData.Columns["WhomConfirmedById"].Visible = false;
            dgvClosedData.Columns["DueTimeHrs"].Visible = false;
            dgvClosedData.Columns["DueTimeMin"].Visible = false;
            dgvClosedData.Columns["InitiatedTimeHrs"].Visible = false;
            dgvClosedData.Columns["InitiatedTimeMins"].Visible = false;
            dgvClosedData.Columns["ConfirmedBy"].Visible = false;
            dgvClosedData.Columns["ToWhomConfirmedBy"].Visible = false;


            dgvClosedData.Columns["CSRNumber"].HeaderText = "CSR Number";
            dgvClosedData.Columns["customer"].HeaderText = "Customer";
            dgvClosedData.Columns["costCentre"].HeaderText = "Cost Center";
            dgvClosedData.Columns["RequestedBy"].HeaderText = "Requested By";
            dgvClosedData.Columns["RequestTakenBy"].HeaderText = "Request Taken By";
            dgvClosedData.Columns["AssignedTo"].HeaderText = "Assigned To";
            dgvClosedData.Columns["timeInitiated"].HeaderText = "Time Initiated";
            dgvClosedData.Columns["timeDue"].HeaderText = "Time Due";
            dgvClosedData.Columns["status"].HeaderText = "Status";
            dgvClosedData.Columns["MailSubject"].HeaderText = "Mail Subject";
            dgvClosedData.Columns["IsBillable"].HeaderText = "Is Billable";
            //dgvClosedData.Columns["ID"].Visible = false;
            //dgvClosedData.Columns["custId"].Visible = false;
            //dgvClosedData.Columns["costCentreId"].Visible = false;
            //dgvClosedData.Columns["RequestById"].Visible = false;
            //dgvClosedData.Columns["RequestTakenByID"].Visible = false;
            //dgvClosedData.Columns["CustomerContact"].Visible = false;
            //dgvClosedData.Columns["assignedToId"].Visible = false;
            //dgvClosedData.Columns["CSRNumber"].Width = ((dgvClosedData.Width * 10) / 100);
            //dgvClosedData.Columns["Customer"].Width = ((dgvClosedData.Width * 18) / 100);
            //dgvClosedData.Columns["CostCentre"].Width = ((dgvClosedData.Width * 10) / 100);
            //dgvClosedData.Columns["RequestedBy"].Width = ((dgvClosedData.Width * 10) / 100);
            //dgvClosedData.Columns["RequestTakenBy"].Width = ((dgvClosedData.Width * 11) / 100);
            //dgvClosedData.Columns["AssignedTo"].Width = ((dgvClosedData.Width * 10) / 100);
            //dgvClosedData.Columns["InitiatedTime"].Width = ((dgvClosedData.Width * 12) / 100);
            //dgvClosedData.Columns["DueTime"].Width = ((dgvClosedData.Width * 12) / 100);
            //dgvClosedData.Columns["Status"].Width = ((dgvClosedData.Width * 7) / 100);
        }


        private void FillGrid(string orderByColumnName, bool orderbySeq)
        {
            DataTable dtCustomerServiceRequests = BL.CustomerServiceRequest.GetCustomerServiceRequests();

            //FillGridByTabs( orderByColumnName,orderbySeq, dtCustomerServiceRequests);

            dgvCustomerServiceRequestsList.Rows.Clear();

            //dgvCustomerServiceRequestsList.DataSource = null;

            if ((dtCustomerServiceRequests != null)
                   && (dtCustomerServiceRequests.Rows.Count > 0))
            {
                int j = 0;

                // Iterate filtered datatable and fill datagridview.
                foreach (DataRow dtRow in dtCustomerServiceRequests.Rows)
                {
                    this.dgvCustomerServiceRequestsList.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["ID"].Value = dtRow["ID"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CSRNumber"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["CSRNumber"].Value =
                            dtRow["CSRNumber"];
                    }


                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["custId"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["custId"].Value =
                            dtRow["custId"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["costCentreId"])))

                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["costCentreId"].Value = dtRow["costCentreId"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["customer"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["customer"].Value =
                            dtRow["customer"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["costCentre"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["costCentre"].Value = dtRow["costCentre"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestById"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestById"].Value =
                            dtRow["RequestById"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestTakenByID"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestTakenByID"].Value =
                            dtRow["RequestTakenByID"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestedBy"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestedBy"].Value =
                            dtRow["RequestedBy"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["RequestTakenBy"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["RequestTakenBy"].Value =
                            dtRow["RequestTakenBy"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["assignedTo"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["assignedTo"].Value =
                            dtRow["assignedTo"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["assignedToId"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["assignedToId"].Value =
                            dtRow["assignedToId"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["timeInitiated"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["InitiatedTime"].Value = dtRow["timeInitiated"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["timeDue"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["DueTime"].Value = dtRow["timeDue"];
                    }
                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["customercontact"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["CustomerContact"].Value = dtRow["customercontact"];
                    }
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedByID"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedByID"].Value = dtRow["ConfirmedByID"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedDateTime"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedDateTime"].Value = dtRow["ConfirmedDateTime"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["WhomConfirmedById"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["WhomConfirmedById"].Value = dtRow["WhomConfirmedById"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ConfirmedBy"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ConfirmedBy"].Value = dtRow["ConfirmedBy"];
                    //}
                    //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ToWhomConfirmedBy"])))
                    //{
                    //    this.dgvCustomerServiceRequestsList.Rows[j].Cells["ToWhomConfirmedBy"].Value = dtRow["ToWhomConfirmedBy"];
                    //}


                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["status"])))
                    {
                        if (dtRow["status"].ToString() == "1")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "Open";
                        }
                        else if (dtRow["status"].ToString() == "2")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "In Process";
                        }
                        else if (dtRow["status"].ToString() == "3")
                        {
                            this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = "Closed";
                        }
                        //this.dgvCustomerServiceRequestsList.Rows[j].Cells["Status"].Value = dtRow["status"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["IsBillable"])))
                    {
                        this.dgvCustomerServiceRequestsList.Rows[j].Cells["IsBillable"].Value = dtRow["IsBillable"];
                    }

                    j++;
                }
            }

            this.SetGrid();

        }


      
        private void SetGrid()
        {
            dgvCustomerServiceRequestsList.Columns["ID"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["custId"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["costCentreId"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["RequestById"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["RequestTakenByID"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["CustomerContact"].Visible = false;
            dgvCustomerServiceRequestsList.Columns["assignedToId"].Visible = false;
            //dgvCustomerServiceRequestsList.Columns["ConfirmedByID"].Visible = false;
            //dgvCustomerServiceRequestsList.Columns["ConfirmedDateTime"].Visible = false;
            //dgvCustomerServiceRequestsList.Columns["WhomConfirmedById"].Visible = false;
            //dgvCustomerServiceRequestsList.Columns["ConfirmedBy"].Visible = false;
            //dgvCustomerServiceRequestsList.Columns["ToWhomConfirmedBy"].Visible = false;

            dgvCustomerServiceRequestsList.Columns["CSRNumber"].Width = ((dgvCustomerServiceRequestsList.Width * 10) / 100);
            dgvCustomerServiceRequestsList.Columns["Customer"].Width = ((dgvCustomerServiceRequestsList.Width * 18) / 100);
            dgvCustomerServiceRequestsList.Columns["CostCentre"].Width = ((dgvCustomerServiceRequestsList.Width * 10) / 100);
            dgvCustomerServiceRequestsList.Columns["RequestedBy"].Width = ((dgvCustomerServiceRequestsList.Width * 10) / 100);
            dgvCustomerServiceRequestsList.Columns["RequestTakenBy"].Width = ((dgvCustomerServiceRequestsList.Width * 11) / 100);
            dgvCustomerServiceRequestsList.Columns["AssignedTo"].Width = ((dgvCustomerServiceRequestsList.Width * 10) / 100);
            dgvCustomerServiceRequestsList.Columns["InitiatedTime"].Width = ((dgvCustomerServiceRequestsList.Width * 12) / 100);
            dgvCustomerServiceRequestsList.Columns["DueTime"].Width = ((dgvCustomerServiceRequestsList.Width * 12) / 100);
            dgvCustomerServiceRequestsList.Columns["Status"].Width = ((dgvCustomerServiceRequestsList.Width * 7) / 100);            

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            operation = OperationEnum.Create;
            CallForm(operation);
        }

        private void dgvCustomerServiceRequestsList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Edit;
                CallForm(operation);
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid()
        {
            //FillGrid("HumanRedableCartID", false);
            FillInProcessCSRGrid();
            FillOpenCSRGrid();
            FillClosedCSRGrid();
        }


        /// <summary>
        /// Functions calls CustomersServiceRequestsCreateEditDeleteForm 
        /// for Create, update, view functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {

            id = 0;
            if (this.selectedTab == "tabOpenCSR")
            {
                if (dgvOpenData.SelectedRows.Count > 0)
                {
                    id = Convert.ToInt32(dgvOpenData.SelectedRows[0].Cells["ID"].Value);
                    selectedIndex = Convert.ToInt32(dgvOpenData.SelectedRows[0].Index);
                    selectedCustId = Convert.ToInt32(dgvOpenData.SelectedRows[0].Cells["custId"].Value);
                    selectedCostCentreId = Convert.ToInt32(dgvOpenData.SelectedRows[0].Cells["costCentreId"].Value);

                }
            }
            else if (this.selectedTab == "tabInProcessCSR")
            {
                if (dgvInProcessData.SelectedRows.Count > 0)
                {
                    id = Convert.ToInt32(dgvInProcessData.SelectedRows[0].Cells["ID"].Value);
                    selectedIndex = Convert.ToInt32(dgvInProcessData.SelectedRows[0].Index);
                    selectedCustId = Convert.ToInt32(dgvInProcessData.SelectedRows[0].Cells["custId"].Value);
                    selectedCostCentreId = Convert.ToInt32(dgvInProcessData.SelectedRows[0].Cells["costCentreId"].Value);

                }
            }
            else if (this.selectedTab == "tabClosedCSR")
            {
                if (dgvClosedData.SelectedRows.Count > 0)
                {
                    id = Convert.ToInt32(dgvClosedData.SelectedRows[0].Cells["ID"].Value);
                    selectedIndex = Convert.ToInt32(dgvClosedData.SelectedRows[0].Index);
                    selectedCustId = Convert.ToInt32(dgvClosedData.SelectedRows[0].Cells["custId"].Value);
                    selectedCostCentreId = Convert.ToInt32(dgvClosedData.SelectedRows[0].Cells["costCentreId"].Value);

                }

            }
            
            // Get id of selected record and set Id property of CustomersCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            //id = 0;
            //selectedCustId = 0;
            //selectedCostCentreId = 0;
            //if (dgvCustomerServiceRequestsList.SelectedRows.Count > 0)
            //{
            //    id = Convert.ToInt32(dgvCustomerServiceRequestsList.SelectedRows[0].Cells["ID"].Value);
            //    selectedIndex = Convert.ToInt32(dgvCustomerServiceRequestsList.SelectedRows[0].Index);
            //    selectedCustId = Convert.ToInt32(dgvCustomerServiceRequestsList.SelectedRows[0].Cells["custId"].Value);
            //    selectedCostCentreId = Convert.ToInt32(dgvCustomerServiceRequestsList.SelectedRows[0].Cells["costCentreId"].Value);
            //}

            if (this.selectedTab.Trim() != string.Empty)
            {
                switch (operation)
                {
                    case OperationEnum.Create:
                        objCustomerServiceRequestsEdit =
                            new CustomerServiceRequestEdit(operation);
                        //objCustomerServiceRequestsEdit.DisableInViewMode();
                        objCustomerServiceRequestsEdit.ShowDialog();
                        drResult = objCustomerServiceRequestsEdit.DrResult;
                        id = objCustomerServiceRequestsEdit.Id;
                        this.UpdateGrid();
                        //if (id != 0)
                        //{
                        //    AddIntoGrid();
                        //}
                        break;

                    case OperationEnum.Edit:

                         objCustomerServiceRequestsEdit =
                                new CustomerServiceRequestEdit(operation);
                            objCustomerServiceRequestsEdit.Id = id;
                            objCustomerServiceRequestsEdit.CustId = selectedCustId;
                            objCustomerServiceRequestsEdit.CostCentreId = selectedCostCentreId;
                            objCustomerServiceRequestsEdit.ShowDialog();
                            drResult = objCustomerServiceRequestsEdit.DrResult;
                            // Reset transaction flag
                            //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                            this.UpdateGrid();

                        //if (this.selectedTab == "tabOpenCSR")
                        //{
                        //    objCustomerServiceRequestsEdit =
                        //        new CustomerServiceRequestEdit(operation);
                        //    objCustomerServiceRequestsEdit.Id = id;
                        //    objCustomerServiceRequestsEdit.CustId = selectedCustId;
                        //    objCustomerServiceRequestsEdit.CostCentreId = selectedCostCentreId;
                        //    objCustomerServiceRequestsEdit.ShowDialog();
                        //    drResult = objCustomerServiceRequestsEdit.DrResult;
                        //    // Reset transaction flag
                        //    //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        //    this.UpdateGrid();
                        //}
                        //if (this.selectedTab == "tabInProcessCSR")
                        //{
                        //    objCustomerServiceRequestsEdit =
                        //        new CustomerServiceRequestEdit(operation);
                        //    objCustomerServiceRequestsEdit.Id = id;
                        //    objCustomerServiceRequestsEdit.CustId = selectedCustId;
                        //    objCustomerServiceRequestsEdit.CostCentreId = selectedCostCentreId;
                        //    objCustomerServiceRequestsEdit.ShowDialog();
                        //    drResult = objCustomerServiceRequestsEdit.DrResult;
                        //    // Reset transaction flag
                        //    //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        //    this.UpdateGrid();
                        //}
                        //if (this.selectedTab == "tabClosedCSR")
                        //{
                        //    objCustomerServiceRequestsEdit =
                        //        new CustomerServiceRequestEdit(operation);
                        //    objCustomerServiceRequestsEdit.Id = id;
                        //    objCustomerServiceRequestsEdit.CustId = selectedCustId;
                        //    objCustomerServiceRequestsEdit.CostCentreId = selectedCostCentreId;
                        //    objCustomerServiceRequestsEdit.ShowDialog();
                        //    drResult = objCustomerServiceRequestsEdit.DrResult;
                        //    // Reset transaction flag
                        //    //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        //    this.UpdateGrid();
                        //}

                        //if (dgvCustomerServiceRequestsList.Rows.Count > 0)
                        //{
                        //    //if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Customer, this.id))
                        //    //{
                        //    objCustomerServiceRequestsEdit =
                        //        new CustomerServiceRequestEdit(operation);
                        //    objCustomerServiceRequestsEdit.Id = id;
                        //    objCustomerServiceRequestsEdit.CustId = selectedCustId;
                        //    objCustomerServiceRequestsEdit.CostCentreId = selectedCostCentreId;
                        //    objCustomerServiceRequestsEdit.ShowDialog();
                        //    drResult = objCustomerServiceRequestsEdit.DrResult;
                        //    // Reset transaction flag
                        //    //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        //    this.UpdateGrid();
                        //    //}
                        //}

                        break;

            }

                

                //default:
                //    if (dgvCustomersList.Rows.Count > 0)
                //    {
                //        objCustomersCreateEditDeleteForm =
                //            new CustomerCreateEditForm(operation);
                //        objCustomersCreateEditDeleteForm.DisableInViewMode();
                //        objCustomersCreateEditDeleteForm.Id = id;
                //        objCustomersCreateEditDeleteForm.ShowDialog();
                //    }
                //    break;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Current Datetime " + DateTime.Now);
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void customLabel1_Click(object sender, EventArgs e)
        {

        }

        private void cboCostCentre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvCustomerServiceRequestsList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCustomerServiceRequestsList_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cbo_Customer_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (tabControl.SelectedTab != null)
            //{
            //    // Check the name of the selected tab page
            //    string selectedTabName = tabControl.SelectedTab.Name;
            //    this.selectedTab = selectedTabName;
            //    // Now you can use the selectedTabName variable to perform actions based on the selected tab page
            //    if (selectedTabName == "tabOpenCSR")
            //    {
            //        this.FillOpenCSRGrid("HumanRedableCartID", false);

            //    }
            //    else if (selectedTabName == "tabInProcessCSR")
            //    {

            //        this.FillInProcessCSRGrid("HumanRedableCartID", false);
            //    }
            //    else if (selectedTabName == "tabClosedCSR")
            //    {

            //        this.FillClosedCSRGrid("HumanRedableCartID", false);
            //    }
            //    else
            //    {
            //        this.FillOpenCSRGrid("HumanRedableCartID", false);
            //    }
            //}
        }

        private void cbo_CostCenter_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void dgvOpenData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvInProcessData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvOpenData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboQuickTurn_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cbo_Customer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                // Check the name of the selected tab page
                string selectedTabName = tabControl.SelectedTab.Name;
                this.selectedTab = selectedTabName;
                // Now you can use the selectedTabName variable to perform actions based on the selected tab page
                if (selectedTabName == "tabOpenCSR")
                {
                    this.FillOpenCSRGrid();

                }
                else if (selectedTabName == "tabInProcessCSR")
                {

                    this.FillInProcessCSRGrid();
                }
                else if (selectedTabName == "tabClosedCSR")
                {

                    this.FillClosedCSRGrid();
                }
                else
                {
                    this.FillOpenCSRGrid();
                }
            }
        }

        private void cbo_CostCenter_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                // Check the name of the selected tab page
                string selectedTabName = tabControl.SelectedTab.Name;
                this.selectedTab = selectedTabName;
                // Now you can use the selectedTabName variable to perform actions based on the selected tab page
                if (selectedTabName == "tabOpenCSR")
                {
                    this.FillOpenCSRGrid();

                }
                else if (selectedTabName == "tabInProcessCSR")
                {

                    this.FillInProcessCSRGrid();
                }
                else if (selectedTabName == "tabClosedCSR")
                {

                    this.FillClosedCSRGrid();
                }
                else
                {
                    this.FillOpenCSRGrid();
                }
            }
        }

        private void cboQuickTurn_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                // Check the name of the selected tab page
                string selectedTabName = tabControl.SelectedTab.Name;
                this.selectedTab = selectedTabName;
                // Now you can use the selectedTabName variable to perform actions based on the selected tab page
                if (selectedTabName == "tabOpenCSR")
                {
                    this.FillOpenCSRGrid();

                }
                else if (selectedTabName == "tabInProcessCSR")
                {

                    this.FillInProcessCSRGrid();
                }
                else if (selectedTabName == "tabClosedCSR")
                {

                    this.FillClosedCSRGrid();
                }
                else
                {
                    this.FillOpenCSRGrid();
                }
            }
        }

        private void fillTabsGridBySelectedTab()
        {

        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl.SelectedIndex)
            {
                case 0:
                    FillOpenCSRGrid();
                    break;
                case 1:
                    FillInProcessCSRGrid();
                    break;

                case 2:
                    FillClosedCSRGrid();
                    break;
            }
        }

    }
}
