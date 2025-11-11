using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// This class fetches the details of the Pickup Email logs
    /// for all customers as well as with the filters specified by
    /// the user at the time of checking for the logs.
    /// </summary>
    public partial class PickupEmailLogForm : Form
    {
        #region variables
        private string menuName = string.Empty;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag = false;
        private bool isFormLoadComplete = false;
        #endregion variables

        public PickupEmailLogForm()
        {
            InitializeComponent();
        }

        public PickupEmailLogForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Functions
        /// <summary>
        /// Function will generate filter string and return
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetFilterString()
        {
            string filter = string.Empty;

            string startDate =
                    this.dtpDateFrom.Value.ToString("dd/MMM/yyyy") + " 00:00:00";
            string endDate =
                this.dtpDateTo.Value.ToString("dd/MMM/yyyy") + " 23:59:59";

            if (!string.IsNullOrEmpty(this.txtCustomerLookup.Text.Trim()))
            {
                filter = "DeliverToName LIKE '%" +
                this.txtCustomerLookup.Text.Trim().Replace("'", "''") + "%'";
            }

            if (!string.IsNullOrEmpty(filter))
            {
                filter = filter + " AND Division LIKE '%" +
                this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
            }
            else
            {
                filter = "Division LIKE '%" +
                this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
            }

            if (!string.IsNullOrEmpty(filter))
            {
                filter = filter + " AND CreatedDate >= #" + startDate +
                    "# AND CreatedDate <= #" + endDate + "#";
            }
            else
            {
                filter = "CreatedDate >= #" + startDate +
                    "# AND CreatedDate <= #" + endDate + "#";
            }

            if (!string.IsNullOrEmpty(filter))
            {
                filter = filter + " AND IncomingSoilNumber LIKE '%" +
                this.txtPickupNumber.Text.Trim().Replace("'", "''") + "%'";
            }
            else
            {
                filter = "IncomingSoilNumber LIKE '%" +
                this.txtPickupNumber.Text.Trim().Replace("'", "''") + "%'";
            }

            return filter;
        }

        /// <summary>
        /// Function to fill Pickup Email Log grid.
        /// Created By : Ravi K        Date : 26th Mar 2013
        /// Modified By : Ravi K        Date : 26th Mar 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// </summary>
        private void FillPickupLogGrid()
        {
            // Get Cart data
            DataTable dtPickupEmailLog = new DataTable();

            if (this.isFormLoadComplete)
            {
                dtPickupEmailLog = BL.PickUpEmailLog.PickupLogSelectbyFilters(this.txtCustomerLookup.Text,
                    this.txtCustomerDivisionLookup.Text,this.txtPickupNumber.Text,this.dtpDateFrom.Value,
                    this.dtpDateTo.Value);
            }
            else
            {
                dtPickupEmailLog = BL.PickUpEmailLog.PickupLogSelectTop1Days();
            }

            if ((dtPickupEmailLog != null) && (dtPickupEmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtPickupEmailLog.Rows.Count;

                //string filter = this.GetFilterString();

                //DataView dvFilter = dtPickupEmailLog.DefaultView;
                //dvFilter.RowFilter = filter;
                //dtPickupEmailLog = dvFilter.ToTable();

                int filteredRowCount = dtPickupEmailLog.Rows.Count;

                //DataView dvSort = dtPickupEmailLog.DefaultView;
                //dvSort.Sort = "ID DESC";
                //dtPickupEmailLog = dvSort.ToTable();

                this.dgvPickupLog.Rows.Clear();

                //if (dtPickupEmailLog.Rows.Count > 0)
                //{
                    int j = 0;

                    foreach (DataRow dtRow in dtPickupEmailLog.Rows)
                    {
                        this.dgvPickupLog.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["IncomingSoilNumber"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["IncomingSoilNumber"].Value =
                                Convert.ToString(dtRow["IncomingSoilNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DateTimeProcessed"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["DateTimeProcessed"].Value =
                                Convert.ToDateTime(dtRow["DateTimeProcessed"]).ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PickupDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["PickupDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["PickupDateTime"]) == "PM")
                            {
                                hrs = Convert.ToString(newDateTime.Hour + 12);
                            }
                            else
                            {
                                if (newDateTime.Hour < 10)
                                {
                                    hrs = "0" + newDateTime.Hour;
                                }
                                else
                                {
                                    hrs = Convert.ToString(newDateTime.Hour);
                                }
                            }

                            this.dgvPickupLog.Rows[j].Cells["PickupDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["PickupDateTime"])).
                            ToShortDateString();// + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PickupTime"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["PickupTime"].Value =
                                Convert.ToString(dtRow["PickupTime"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ModifiedByUser"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["ModifiedByUser"].Value =
                                Convert.ToString(dtRow["ModifiedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedBy"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["CreatedBy"].Value =
                                Convert.ToString(dtRow["CreatedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        //{
                        //    this.dgvPickupLog.Rows[j].Cells["EmailSentBy"].Value =
                        //        Convert.ToString(dtRow["EmailSentBy"]);
                        //}

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvPickupLog.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                        
                    }
                    
                    this.DisplayCount(filteredRowCount, totalRowCount);

                    //this.SetGrid();
                }
                else
                {
                    this.dgvPickupLog.DataSource = null;
                }
            //}
        }

        /// <summary>
        /// Function will display row count out of total rows in the database.
        /// Created By  : Ravi K    Date : 29th-Nov-2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayCount(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvPickupLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvPickupLog.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvPickupLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }

        /// <summary>
        /// Function will set column visibity to false, for cols which are not required.
        /// Created By  : Ravi K    Date : 14th Feb 2013
        /// Modified By : Ravi K        Date : 14th Feb 2013
        /// Mod Reason  : Changed the Visible Property for the mentioned fields 
        ///               as mentioned in Task#103
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// Modified By : Ravi K        Date : 29th Nov 2013
        /// Mod Reason  : Shifted the functionality to new form due to Timeout Errors
        /// </summary>
        private void SetColumnVisibility()
        {
            //////Hide the Columns for Pickup Email Log
            this.dgvPickupLog.Columns["ID"].Visible = false;
            this.dgvPickupLog.Columns["CustomerID"].Visible = false;
            this.dgvPickupLog.Columns["WeighmasterID"].Visible = false;
            this.dgvPickupLog.Columns["DriverID"].Visible = false;
            this.dgvPickupLog.Columns["CreatedBy"].Visible = false;
            this.dgvPickupLog.Columns["ModifiedBy"].Visible = false;
            this.dgvPickupLog.Columns["ModifiedByUser"].Visible = false;
            this.dgvPickupLog.Columns["ModifiedDate"].Visible = false;
            this.dgvPickupLog.Columns["IsLocked"].Visible = false;
            this.dgvPickupLog.Columns["IsDeleted"].Visible = false;
            //Added by Ravi on 14th Feb 2013 as per the Task# 103
            //this.dgvPickupLog.Columns["LoadedCarts"].Visible = false;
            //this.dgvPickupLog.Columns["EmptyCarts"].Visible = false;
            this.dgvPickupLog.Columns["Weighmaster"].Visible = false;
            this.dgvPickupLog.Columns["Driver"].Visible = false;
            this.dgvPickupLog.Columns["EmailSentBy"].Visible = false;
            this.dgvPickupLog.Columns["EmailFailureReason"].Visible = false;
            this.dgvPickupLog.Columns["PickupDateTime"].Visible = false;
            this.dgvPickupLog.Columns["PickupDate"].Visible = false;
            this.dgvPickupLog.Columns["PickupTime"].Visible = false;
        }

        /// <summary>
        /// Function will set column display index.
        /// Created By : Ravi K        Date : 29th Nov 2013
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnDisplayIndex()
        {
            //////Set the Index for Pickup Email Log
            this.dgvPickupLog.Columns["IncomingSoilNumber"].DisplayIndex = 0;
            this.dgvPickupLog.Columns["DateTimeProcessed"].DisplayIndex = 1;
            this.dgvPickupLog.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvPickupLog.Columns["Division"].DisplayIndex = 3;
            this.dgvPickupLog.Columns["ReceipientEmail"].DisplayIndex = 4;
            this.dgvPickupLog.Columns["EmailCount"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            //this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            this.dgvPickupLog.Columns["Weighmaster"].DisplayIndex = 8;
            this.dgvPickupLog.Columns["Driver"].DisplayIndex = 9;
            this.dgvPickupLog.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvPickupLog.Columns["CreatedDate"].DisplayIndex = 6;
        }

        /// <summary>
        /// Function will set column text alignment.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnAllignment()
        {
            //this.dgvPickupLog.Columns["LoadedCarts"].DefaultCellStyle.Alignment =
            //   DataGridViewContentAlignment.MiddleRight;
            //this.dgvPickupLog.Columns["EmptyCarts"].DefaultCellStyle.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;

            //this.dgvPickupLog.Columns["LoadedCarts"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;
            //this.dgvPickupLog.Columns["EmptyCarts"].HeaderCell.Style.Alignment =
            //   DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function will set column width.
        /// Created By : Ravi K        Date : 29th Nov 2013
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnWidth()
        {
            //Set the Column width for Pickup Email Log
            this.dgvPickupLog.Columns["DeliverToName"].Width =
                ((this.dgvPickupLog.Width * 9) / 100);
            this.dgvPickupLog.Columns["Division"].Width =
               ((this.dgvPickupLog.Width * 8) / 100);
            
            this.dgvPickupLog.Columns["IncomingSoilNumber"].Width =
                ((this.dgvPickupLog.Width * 9) / 100);
            this.dgvPickupLog.Columns["DateTimeProcessed"].Width =
                ((this.dgvPickupLog.Width * 7) / 100);
            this.dgvPickupLog.Columns["ReceipientEmail"].Width =
                ((this.dgvPickupLog.Width * 7) / 100);
            this.dgvPickupLog.Columns["Weighmaster"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["Driver"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["CreatedByUser"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["CreatedDate"].Width =
                ((this.dgvPickupLog.Width * 9) / 100);
            this.dgvPickupLog.Columns["ReceipientEmail"].Width =
                ((this.dgvPickupLog.Width * 9) / 100);
            this.dgvPickupLog.Columns["CCEmailID"].Width =
                ((this.dgvPickupLog.Width * 9) / 100);
            this.dgvPickupLog.Columns["BCCEmailID"].Width =
                ((this.dgvPickupLog.Width * 11) / 100);
            this.dgvPickupLog.Columns["EmailCount"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["EmailSentScreen"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["EmailedBy"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
            this.dgvPickupLog.Columns["DeliveryStatus"].Width =
                ((this.dgvPickupLog.Width * 8) / 100);
        }

        /// <summary>
        /// Added By: Ravi K
        /// Date: 13th Feb 2013
        /// Remarks: To Set the Font in the Grid Columns to Italics
        /// </summary>
        private void SetColumnFont()
        {
            this.dgvPickupLog.ColumnHeadersDefaultCellStyle.Font = 
                new Font(this.dgvPickupLog.ColumnHeadersDefaultCellStyle.Font, FontStyle.Italic);
        }
        /// <summary>
        /// Function to set grid
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 13th Feb 2013
        /// Mod Reason  : Added the functionality for Changing
        ///               Grid Font to Italics.
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();
            this.SetColumnDisplayIndex();
            this.SetColumnAllignment();
            this.SetColumnWidth();
            this.SetColumnFont();
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Added Fillgrid Functionality to fill the 
        ///               PickupEmailLog
        /// </summary>
        private void ClearFilters()
        {
            this.txtCustomerLookup.Text = string.Empty;
            this.FillPickupLogGrid();
        }

        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);

            FillDgvPickupEmailLogHeader();

            this.SetGrid();
            //this.dtpDateFrom.Value = DateTime.Now.AddDays(-1);
            //this.dtpDateTo.Value = DateTime.Now;
            this.FillPickupLogGrid();
            this.txtCustomerLookup.Select();
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date: 26th Mar 2013
        /// Remarks: Adds the Column Header s for PickupEmail Log Entries
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Adds the Columns for the PickupEmailLog Grid
        ///               
        /// </summary>
        private void FillDgvPickupEmailLogHeader()
        {
            if (dgvPickupLog.Rows.Count == 0)
            {
                this.dgvPickupLog.Columns.Add("ID", "ID");
                this.dgvPickupLog.Columns.Add("CustomerID", "Customer");
                this.dgvPickupLog.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvPickupLog.Columns.Add("DriverID", "Driver");
                this.dgvPickupLog.Columns.Add("CreatedBy", "Created By");
                this.dgvPickupLog.Columns.Add("ModifiedBy", "Modified By");
                this.dgvPickupLog.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvPickupLog.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvPickupLog.Columns.Add("IsLocked", "IsLocked");
                this.dgvPickupLog.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvPickupLog.Columns.Add("CreatedDate", "Email Sent");
                this.dgvPickupLog.Columns.Add("DeliverToName", "Customer");
                this.dgvPickupLog.Columns.Add("Division", "Division");
                this.dgvPickupLog.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvPickupLog.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvPickupLog.Columns.Add("IncomingSoilNumber", "Pick-Up#");
                this.dgvPickupLog.Columns.Add("DateTimeProcessed", "Processed Date Time");
                this.dgvPickupLog.Columns.Add("PickupDateTime", "Date Time Picked Up");
                this.dgvPickupLog.Columns.Add("PickupDate", "Pick Up Date");
                this.dgvPickupLog.Columns.Add("PickupTime", "Pick Up Time");
                //this.dgvPickupLog.Columns.Add("LoadedCarts", "Loaded Carts");
                //this.dgvPickupLog.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvPickupLog.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvPickupLog.Columns.Add("Driver", "Driver");
                this.dgvPickupLog.Columns.Add("CreatedByUser", "User");
                this.dgvPickupLog.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvPickupLog.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvPickupLog.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvPickupLog.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvPickupLog.Columns.Add("EmailedBy", "Emailed By");
                this.dgvPickupLog.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvPickupLog.Columns.Add("EmailFailureReason", "Failure Reason");
            }
        }
        #endregion Functions

        private void txtCustomerLookup_Leave(object sender, EventArgs e)
        {
            try
            {
                this.txtCustomerDivisionLookup.Select();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvPickupLog.Focus();
                    this.txtCustomerLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerLookup.Focus();
                }

                this.FillPickupLogGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_LookupRecordSelected(CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvPickupLog.Focus();
                    this.txtCustomerDivisionLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerDivisionLookup.Focus();
                }

                this.FillPickupLogGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtPickupNumber_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.FillPickupLogGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void PickupEmailLogForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                this.isFormLoadComplete = true;
            }
        }

        private void PickupEmailLogForm_KeyDown(object sender, KeyEventArgs e)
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
                            ((!string.IsNullOrEmpty(Convert.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(this.txtCustomerLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(this.txtCustomerLookup)).
                        IsDropDownPopulated == false)
                        &&
                            ((!string.IsNullOrEmpty(Convert.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)(txtCustomerDivisionLookup)).
                        IsDropDownPopulated == false)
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
                        this.FillPickupLogGrid();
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

        private void dgvPickupLog_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvPickupLog_KeyPress(object sender, KeyPressEventArgs e)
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

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                this.FillPickupLogGrid();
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
                this.FillPickupLogGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

    }
}
