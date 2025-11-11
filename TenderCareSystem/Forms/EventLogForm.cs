using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// EventLogForm.cs - File name : This class file is the code behind file 
    /// for EventLogForm. This form is used to display event log information in list
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 04-Feb-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class EventLogForm : BaseForm
    {
        #region Private variables

        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag;
        private string menuName;

        #endregion Private variables

        #region Constructors

        public EventLogForm()
        {
            InitializeComponent();
        }

        public EventLogForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to FillGrid
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // Get Cart data
            List<EventLogView> objEventLogView = new List<EventLogView>();
            objEventLogView = BL.EventLog.EventLogViewSelect();

            if ((objEventLogView != null) && (objEventLogView.Count > 0))
            {
                DataTable dtEventLog = Classes.Common.ListToDataTable(objEventLogView);

                if ((dtEventLog != null) && (dtEventLog.Rows.Count > 0))
                {
                    int totalRowCount = dtEventLog.Rows.Count;                                       

                    string startDate =
                        this.dtpDateFrom.Value.ToString("dd/MMM/yyyy") + " 00:00:00";
                    string endDate =
                        this.dtpDateTo.Value.ToString("dd/MMM/yyyy") + " 23:59:59";                   

                    string filter = string.Empty;

                    if (!string.IsNullOrEmpty(this.txtUserLookup.Text.Trim()))
                    {
                        filter = "Name LIKE '%" +
                        this.txtUserLookup.Text.Trim().Replace("'", "''") + "%'";
                    }                    

                    if (!string.IsNullOrEmpty(filter))
                    {
                        filter = filter + " AND Date >= #" + startDate + "# AND Date <= #" + endDate + "#";
                    }
                    else
                    {
                        filter =  "Date >= #" + startDate + "# AND Date <= #" + endDate + "#";
                    }

                    if (!string.IsNullOrEmpty(filter))
                    {
                        filter = filter + " AND TransactionType LIKE '%" +
                        this.txtTransaction.Text.Trim().Replace("'", "''") + "%'";
                    }
                    else
                    {
                        filter = "TransactionType LIKE '%" +
                        this.txtTransaction.Text.Trim().Replace("'", "''") + "%'";
                    }

                    DataView dvFilter = dtEventLog.DefaultView;
                    dvFilter.RowFilter = filter;
                    dtEventLog = dvFilter.ToTable();

                    int filteredRowCount = dtEventLog.Rows.Count;

                    if (filteredRowCount > 1)
                    {
                        this.lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                            " rows out of " + totalRowCount;
                    }
                    else if (filteredRowCount == 1)
                    {
                        this.lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                            " row out of " + totalRowCount;
                    }
                    else
                    {
                        this.lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                            " rows out of " + totalRowCount;
                    }

                    DataView dvSort = dtEventLog.DefaultView;
                    dvSort.Sort = "ID DESC";
                    dtEventLog = dvSort.ToTable();

                    if (dtEventLog.Rows.Count > 0)
                    {
                        this.dgvEventLog.DataSource = dtEventLog;
                        this.SetGrid();
                    }
                    else
                    {
                        this.dgvEventLog.DataSource = null;
                    }
                }
            }
        }

        /// <summary>
        /// Function to set grid
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.dgvEventLog.Columns["ID"].HeaderText = "ID";
            this.dgvEventLog.Columns["Name"].HeaderText = "User Name";
            this.dgvEventLog.Columns["TransactionType"].HeaderText = "Transaction";
            this.dgvEventLog.Columns["OperationType"].HeaderText = "Operation";
            this.dgvEventLog.Columns["TransactionID"].HeaderText = "Transaction ID";
            this.dgvEventLog.Columns["UserID"].HeaderText = "User ID";
            this.dgvEventLog.Columns["Date"].HeaderText = "TimeStamp";            
            this.dgvEventLog.Columns["IsDeleted"].HeaderText = "Deleted";
            this.dgvEventLog.Columns["Data"].HeaderText = "Information";

            this.dgvEventLog.Columns["Date"].DisplayIndex = 0;
            this.dgvEventLog.Columns["Name"].DisplayIndex = 1;
            this.dgvEventLog.Columns["TransactionType"].DisplayIndex = 2;
            this.dgvEventLog.Columns["OperationType"].DisplayIndex = 3;
            this.dgvEventLog.Columns["TransactionID"].DisplayIndex = 4;            
            this.dgvEventLog.Columns["LoggedIn"].DisplayIndex = 5;
            this.dgvEventLog.Columns["LoggedOut"].DisplayIndex = 6;
            this.dgvEventLog.Columns["Data"].DisplayIndex = 7;

            this.dgvEventLog.Columns["Date"].ReadOnly = true;
            this.dgvEventLog.Columns["Name"].ReadOnly = true;
            this.dgvEventLog.Columns["TransactionType"].ReadOnly = true;
            this.dgvEventLog.Columns["OperationType"].ReadOnly = true;
            this.dgvEventLog.Columns["TransactionID"].ReadOnly = true;
            this.dgvEventLog.Columns["LoggedIn"].ReadOnly = true;
            this.dgvEventLog.Columns["LoggedOut"].ReadOnly = true;

            this.dgvEventLog.Columns["ID"].Visible = false;
            this.dgvEventLog.Columns["UserID"].Visible = false;
            this.dgvEventLog.Columns["IsDeleted"].Visible = false;
            this.dgvEventLog.Columns["EntityState"].Visible = false;
            this.dgvEventLog.Columns["EntityKey"].Visible = false;
            this.dgvEventLog.Columns["LoggedIn"].Visible = false;
            this.dgvEventLog.Columns["LoggedOut"].Visible = false;

            this.dgvEventLog.Columns["Name"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvEventLog.Columns["TransactionType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvEventLog.Columns["OperationType"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvEventLog.Columns["TransactionID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEventLog.Columns["Date"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEventLog.Columns["LoggedIn"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEventLog.Columns["LoggedOut"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEventLog.Columns["Data"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;

            this.dgvEventLog.Columns["TransactionID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvEventLog.Columns["Name"].Width = ((this.dgvEventLog.Width * 10) / 100);
            this.dgvEventLog.Columns["TransactionType"].Width = ((this.dgvEventLog.Width * 10) / 100);
            this.dgvEventLog.Columns["OperationType"].Width = ((this.dgvEventLog.Width * 10) / 100);
            this.dgvEventLog.Columns["TransactionID"].Width = ((this.dgvEventLog.Width * 11) / 100);
            this.dgvEventLog.Columns["Date"].Width = ((this.dgvEventLog.Width * 10) / 100);
            this.dgvEventLog.Columns["Data"].Width = ((this.dgvEventLog.Width * 47) / 100); 
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.txtUserLookup.Text = string.Empty;            
            this.FillGrid();
        }

        #endregion Functions

        #region Events

        private void EventLogForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(menuName + "\\" + this.Text);
                this.dtpDateFrom.Value = DateTime.Now.AddDays(-1);
                this.dtpDateTo.Value = DateTime.Now;

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void EventLogForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        this.ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(txtUserLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtUserLookup)).IsDropDownPopulated == false)                            
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        this.downFlag = true;
                        break;

                    case Keys.Enter:
                        this.enterFlag = true;
                        if (this.handleFlag)
                        {
                            this.FillGrid();
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtUserLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvEventLog.Focus();
                    this.txtUserLookup.Text = VC.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtUserLookup.Focus();
                }
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void dgvEventLog_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;                   
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void dgvEventLog_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    this.handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
       
        private void dtpDateTo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtTransaction_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}