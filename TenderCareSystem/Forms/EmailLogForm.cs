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
    /// EmailLogForm.cs - File name : This class file is the code behind file 
    /// for EmailLogForm. This form is used to display email log information in list
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12-Jan-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class EmailLogForm : Form
    {
        #region Private variables

        private string selectedTab = string.Empty;
        private bool enterFlag = false;
        private bool downFlag = false;
        private bool handleFlag = false;
        private string menuName = string.Empty;

        #endregion Private variables

        #region Constructors

        public EmailLogForm()
        {
            InitializeComponent();
        }

        public EmailLogForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will generate filter string and return
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// 
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetFilterString()
        {
            string filter = string.Empty;

            string startDate =
                    this.dtpDateFrom.Value.ToString("MM/dd/yyyy") + " 00:00:00";
            string endDate =
                this.dtpDateTo.Value.ToString("MM/dd/yyyy") + " 23:59:59";

            if (!string.IsNullOrEmpty(this.txtCustomerLookup.Text.Trim()))
            {
                filter = "DeliverToName LIKE '%" +
                this.txtCustomerLookup.Text.Trim().Replace("'", "''") + "%'";
            }

            if (this.selectedTab == "tabDxLog" || this.selectedTab == "tabCTRLog" || this.selectedTab == "tabRetiredCarts")
            {

            }
            else
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND Division LIKE '%" +
                    this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
                }
                else
                {
                    //filter = "Division LIKE '%" +
                    //this.txtCustomerDivisionLookup.Text.Trim().Replace("'", "''") + "%'";
                }

            }

            if (this.selectedTab == "tabCTRLog" || this.selectedTab == "tabCSR")
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND DeliveryDateTime >= #" + startDate +
                        "# AND DeliveryDateTime <= #" + endDate + "#";
                }
                else
                {
                    filter = "DeliveryDateTime >= #" + startDate + "#" +
                    " AND DeliveryDateTime <= #" + endDate + "#";
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND CreatedDate >= #" + startDate +
                        "# AND CreatedDate <= #" + endDate + "#";
                }
                else
                {
                    filter = "CreatedDate >= #" + startDate + "#";
                    //" AND CreatedDate <= #" + endDate + "#";
                }
            }

           

            //if (this.tabControlLogs.SelectedIndex != 1)
            //{

            if (this.selectedTab == "tabDxLog" || this.selectedTab == "tabCTRLog" || this.selectedTab == "tabCSR" || this.selectedTab == "tabRetiredCarts")
            {

            }
            else
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND ManifestNumber LIKE '%" +
                    this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
                }
                else
                {
                    filter = "ManifestNumber LIKE '%" +
                    this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
                }
            }

            //}
            //else
            //{
            //    if (!string.IsNullOrEmpty(filter))
            //    {
            //        filter = filter + " AND IncomingSoilNumber LIKE '%" +
            //        this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            //    }
            //    else
            //    {
            //        filter = "IncomingSoilNumber LIKE '%" +
            //        this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            //    }
            //}
            return filter;
        }

        private string GetFilterStringForDirectTransfer()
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

            //if (this.tabControlLogs.SelectedIndex != 1)
            //{
            if (!string.IsNullOrEmpty(filter))
            {
                filter = filter + " AND ManifestNumber LIKE '%" +
                this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            }
            else
            {
                filter = "ManifestNumber LIKE '%" +
                this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            }
            //}
            //else
            //{
            //    if (!string.IsNullOrEmpty(filter))
            //    {
            //        filter = filter + " AND IncomingSoilNumber LIKE '%" +
            //        this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            //    }
            //    else
            //    {
            //        filter = "IncomingSoilNumber LIKE '%" +
            //        this.txtDMNumber.Text.Trim().Replace("'", "''") + "%'";
            //    }
            //}
            return filter;
        }

        /// <summary>
        /// Function to fill grid.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 31st Jan 2013
        /// Mod Reason  : Added Validation for CCEmail ID
        /// Modified By : Ravi K        Date : 12th Feb 2013
        /// Mod Reason  : Added Validation for BCCEmail ID
        /// </summary>
        private void FillGrid()
        {
            // Get Cart data
            DataTable dtEmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtEmailLog = BL.EmailLog.EmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));            

            if ((dtEmailLog != null) && (dtEmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtEmailLog.Rows.Count;

                string filter = this.GetFilterString();

                //filter = "";

                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtEmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtEmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtEmailLog.Rows.Count;

                DataView dvSort = dtEmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtEmailLog = dvSort.ToTable();

                this.dgvEmailLog.Rows.Clear();

                if (dtEmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtEmailLog.Rows)
                    {
                        this.dgvEmailLog.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvEmailLog.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvEmailLog.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                    }

                    this.DisplayCount(filteredRowCount, totalRowCount);

                    this.SetGrid();
                }
                else
                {
                    this.dgvCTRLog.DataSource = null;
                }
            }
        }

        private void FillRetiredCartGrid()
        {
            // Get Cart data
            DataTable dtCTREmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtCTREmailLog = BL.EmailLog.RetiredCartEmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));

            if ((dtCTREmailLog != null) && (dtCTREmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtCTREmailLog.Rows.Count;

                string filter = this.GetFilterString();

                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtCTREmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtCTREmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtCTREmailLog.Rows.Count;

                DataView dvSort = dtCTREmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtCTREmailLog = dvSort.ToTable();

                this.dgvRetiredCarts.Rows.Clear();

                if (dtCTREmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtCTREmailLog.Rows)
                    {
                        this.dgvRetiredCarts.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvRetiredCarts.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvRetiredCarts.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                    }

                    this.DisplayCountForRetiredCarts(filteredRowCount, totalRowCount);

                    this.SetGridForRetiredCarts();
                }
                else
                {
                    this.dgvRetiredCarts.DataSource = null;
                }
            }
        }
        private void fillCSRGrid()
        {
            // Get Cart data
            DataTable dtCTREmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtCTREmailLog = BL.EmailLog.CSREmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));

            if ((dtCTREmailLog != null) && (dtCTREmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtCTREmailLog.Rows.Count;

                string filter = this.GetFilterString();

                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtCTREmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtCTREmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtCTREmailLog.Rows.Count;

                DataView dvSort = dtCTREmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtCTREmailLog = dvSort.ToTable();

                this.dgvCSRData.Rows.Clear();

                if (dtCTREmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtCTREmailLog.Rows)
                    {
                        this.dgvCSRData.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvCSRData.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvCSRData.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                    }

                    this.DisplayCountForCSR(filteredRowCount, totalRowCount);

                    this.SetGridForCSR();
                }
                else
                {
                    this.dgvCSRData.DataSource = null;
                }
            }
        }
        private void FillCTRGrid()
        {
            // Get Cart data
            DataTable dtCTREmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtCTREmailLog = BL.EmailLog.CTREmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));

            if ((dtCTREmailLog != null) && (dtCTREmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtCTREmailLog.Rows.Count;

                string filter = this.GetFilterString();

                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtCTREmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtCTREmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtCTREmailLog.Rows.Count;

                DataView dvSort = dtCTREmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtCTREmailLog = dvSort.ToTable();

                this.dgvCTRLog.Rows.Clear();

                if (dtCTREmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtCTREmailLog.Rows)
                    {
                        this.dgvCTRLog.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvCTRLog.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvCTRLog.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                    }

                    this.DisplayCountForCTR(filteredRowCount, totalRowCount);

                    this.SetGridForCTR();
                }
                else
                {
                    this.dgvCTRLog.DataSource = null;
                }
            }
        }

        private void FillDxGrid()
        {
            // Get Cart data



            DataTable dtEmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtEmailLog = BL.EmailLog.DxEmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));
           

            if ((dtEmailLog != null) && (dtEmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtEmailLog.Rows.Count;

                string filter = this.GetFilterString();


                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtEmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtEmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtEmailLog.Rows.Count;

                DataView dvSort = dtEmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtEmailLog = dvSort.ToTable();

                this.dgvDirectTransferLog.Rows.Clear();

                if (dtEmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtEmailLog.Rows)
                    {
                        this.dgvDirectTransferLog.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvDirectTransferLog.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yyyy H:mm"));

                        j++;
                    }

                    this.DisplayCountForDirectTransfer(filteredRowCount, totalRowCount);

                    this.SetGridForDirectTransfer();
                }
                else
                {
                    this.dgvDirectTransferLog.DataSource = null;
                }
            }
        }

        /// <summary>
        /// Function to fill Pickup Email Log grid.
        /// Created By : Ravi K        Date : 26th Mar 2013
        /// Modified By : Ravi K        Date : 26th Mar 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// </summary>
        //private void FillPickupLogGrid()
        //{
        //    // Get Cart data
        //    DataTable dtPickupEmailLog = new DataTable();
        //    dtPickupEmailLog = BL.PickUpEmailLog.PickupLogSelectAll();

        //    if ((dtPickupEmailLog != null) && (dtPickupEmailLog.Rows.Count > 0))
        //    {
        //        int totalRowCount = dtPickupEmailLog.Rows.Count;

        //        string filter = this.GetFilterString();

        //        if (tabControlLogs.SelectedIndex == 1)
        //        {
        //            DataView dvFilter = dtPickupEmailLog.DefaultView;
        //            dvFilter.RowFilter = filter;
        //            dtPickupEmailLog = dvFilter.ToTable();
        //        }
        //        int filteredRowCount = dtPickupEmailLog.Rows.Count;

        //        DataView dvSort = dtPickupEmailLog.DefaultView;
        //        dvSort.Sort = "ID DESC";
        //        dtPickupEmailLog = dvSort.ToTable();

        //        this.dgvPickupLog.Rows.Clear();

        //        if (dtPickupEmailLog.Rows.Count > 0)
        //        {
        //            int j = 0;

        //            foreach (DataRow dtRow in dtPickupEmailLog.Rows)
        //            {
        //                this.dgvPickupLog.Rows.Add();

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["DeliverToName"].Value =
        //                        Convert.ToString(dtRow["DeliverToName"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["Division"].Value =
        //                        Convert.ToString(dtRow["Division"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["EmailCount"].Value =
        //                        Convert.ToString(dtRow["EmailCount"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["ReceipientEmail"].Value =
        //                        Convert.ToString(dtRow["ReceipientEmail"]);
        //                }

        //                //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["CCEmailID"].Value =
        //                        Convert.ToString(dtRow["CCEmailID"]);
        //                }

        //                //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["BCCEmailID"].Value =
        //                        Convert.ToString(dtRow["BCCEmailID"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["IncomingSoilNumber"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["IncomingSoilNumber"].Value =
        //                        Convert.ToString(dtRow["IncomingSoilNumber"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DateTimeProcessed"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["DateTimeProcessed"].Value =
        //                        Convert.ToString(dtRow["DateTimeProcessed"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PickupDateTime"])))
        //                {
        //                    string hrs = "";
        //                    DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
        //                        Convert.ToDateTime(Convert.ToString(dtRow["PickupDateTime"])).
        //                        ToString("yyyy/MM/dd H:mm")));

        //                    if (Convert.ToString(dtRow["PickupDateTime"]) == "PM")
        //                    {
        //                        hrs = Convert.ToString(newDateTime.Hour + 12);
        //                    }
        //                    else
        //                    {
        //                        if (newDateTime.Hour < 10)
        //                        {
        //                            hrs = "0" + newDateTime.Hour;
        //                        }
        //                        else
        //                        {
        //                            hrs = Convert.ToString(newDateTime.Hour);
        //                        }
        //                    }

        //                    this.dgvPickupLog.Rows[j].Cells["PickupDateTime"].Value =
        //                    Convert.ToDateTime(Convert.ToString(dtRow["PickupDateTime"])).
        //                    ToShortDateString();// + hrs + ":mm");
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["PickupTime"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["PickupTime"].Value =
        //                        Convert.ToString(dtRow["PickupTime"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["CreatedByUser"].Value =
        //                        Convert.ToString(dtRow["CreatedByUser"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ModifiedByUser"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["ModifiedByUser"].Value =
        //                        Convert.ToString(dtRow["ModifiedByUser"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["Weighmaster"].Value =
        //                        Convert.ToString(dtRow["Weighmaster"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["Driver"].Value =
        //                        Convert.ToString(dtRow["Driver"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedBy"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["CreatedBy"].Value =
        //                        Convert.ToString(dtRow["CreatedBy"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["CreatedDate"].Value =
        //                    Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
        //                    ToString("yyyy/MM/dd HH:mm");
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["EmailSentScreen"].Value =
        //                        Convert.ToString(dtRow["EmailSentScreen"]);
        //                }

        //                //if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
        //                //{
        //                //    this.dgvPickupLog.Rows[j].Cells["EmailSentBy"].Value =
        //                //        Convert.ToString(dtRow["EmailSentBy"]);
        //                //}

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["EmailedBy"].Value =
        //                        Convert.ToString(dtRow["EmailedBy"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["DeliveryStatus"].Value =
        //                        Convert.ToString(dtRow["DeliveryStatus"]);
        //                }

        //                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
        //                {
        //                    this.dgvPickupLog.Rows[j].Cells["EmailFailureReason"].Value =
        //                        Convert.ToString(dtRow["EmailFailureReason"]);
        //                }
        //                DateTime createDate =
        //                    Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
        //                    ToString("yyyy/MM/dd HH:mm"));

        //                j++;
        //            }

        //            this.DisplayCount(filteredRowCount, totalRowCount);

        //            this.SetGrid();
        //        }
        //        else
        //        {
        //            this.dgvPickupLog.DataSource = null;
        //        }
        //    }
        //}

        /// <summary>
        /// Function will display row count out of total rows in the database.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayCount(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvEmailLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvEmailLog.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvEmailLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }

        private void DisplayCountForCTR(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCTRLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCTRLog.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCTRLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }

        private void DisplayCountForCSR(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCSRData.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCSRData.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvCSRData.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }
        private void DisplayCountForRetiredCarts(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvRetiredCarts.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvRetiredCarts.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvRetiredCarts.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }

        private void DisplayCountForDirectTransfer(int filteredRowCount, int totalRowCount)
        {
            if (filteredRowCount > 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvDirectTransferLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
            else if (filteredRowCount == 1)
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvDirectTransferLog.Rows.Count +
                    " row out of " + totalRowCount;
            }
            else
            {
                this.lblRowsOutOf.Text = "Displaying " + this.dgvDirectTransferLog.Rows.Count +
                    " rows out of " + totalRowCount;
            }
        }

        /// <summary>
        /// Function will set column visibity to false, for cols which are not required.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 14th Feb 2013
        /// Mod Reason  : Changed the Visible Property for the mentioned fields 
        ///               as mentioned in Task#103
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvEmailLog.Columns["ID"].Visible = false;
            this.dgvEmailLog.Columns["CustomerID"].Visible = false;
            this.dgvEmailLog.Columns["WeighmasterID"].Visible = false;
            this.dgvEmailLog.Columns["DriverID"].Visible = false;
            this.dgvEmailLog.Columns["CreatedBy"].Visible = false;
            this.dgvEmailLog.Columns["ModifiedBy"].Visible = false;
            this.dgvEmailLog.Columns["ModifiedByUser"].Visible = false;
            this.dgvEmailLog.Columns["ModifiedDate"].Visible = false;
            this.dgvEmailLog.Columns["IsLocked"].Visible = false;
            this.dgvEmailLog.Columns["IsDeleted"].Visible = false;
            this.dgvEmailLog.Columns["ManifestAmPm"].Visible = false;
            //Added by Ravi on 14th Feb 2013 as per the Task# 103
            this.dgvEmailLog.Columns["LoadedCarts"].Visible = false;
            this.dgvEmailLog.Columns["EmptyCarts"].Visible = false;
            this.dgvEmailLog.Columns["Weighmaster"].Visible = false;
            this.dgvEmailLog.Columns["Driver"].Visible = false;
            this.dgvEmailLog.Columns["EmailSentBy"].Visible = false;
            this.dgvEmailLog.Columns["EmailFailureReason"].Visible = false;

            ////////Hide the Columns for Pickup Email Log
            //this.dgvPickupLog.Columns["ID"].Visible = false;
            //this.dgvPickupLog.Columns["CustomerID"].Visible = false;
            //this.dgvPickupLog.Columns["WeighmasterID"].Visible = false;
            //this.dgvPickupLog.Columns["DriverID"].Visible = false;
            //this.dgvPickupLog.Columns["CreatedBy"].Visible = false;
            //this.dgvPickupLog.Columns["ModifiedBy"].Visible = false;
            //this.dgvPickupLog.Columns["ModifiedByUser"].Visible = false;
            //this.dgvPickupLog.Columns["ModifiedDate"].Visible = false;
            //this.dgvPickupLog.Columns["IsLocked"].Visible = false;
            //this.dgvPickupLog.Columns["IsDeleted"].Visible = false;
            ////this.dgvPickupLog.Columns["ManifestAmPm"].Visible = false;
            ////Added by Ravi on 14th Feb 2013 as per the Task# 103
            //this.dgvPickupLog.Columns["LoadedCarts"].Visible = false;
            //this.dgvPickupLog.Columns["EmptyCarts"].Visible = false;
            //this.dgvPickupLog.Columns["Weighmaster"].Visible = false;
            //this.dgvPickupLog.Columns["Driver"].Visible = false;
            //this.dgvPickupLog.Columns["EmailSentBy"].Visible = false;
            //this.dgvPickupLog.Columns["EmailFailureReason"].Visible = false;
            //this.dgvPickupLog.Columns["PickupDateTime"].Visible = false;
            //this.dgvPickupLog.Columns["PickupDate"].Visible = false;
            //this.dgvPickupLog.Columns["PickupTime"].Visible = false;
        }
        private void SetColumnVisibilityForDirectTransfer()
        {
            this.dgvDirectTransferLog.Columns["ID"].Visible = false;
            this.dgvDirectTransferLog.Columns["CustomerID"].Visible = false;
            this.dgvDirectTransferLog.Columns["WeighmasterID"].Visible = false;
            this.dgvDirectTransferLog.Columns["DriverID"].Visible = false;
            this.dgvDirectTransferLog.Columns["CreatedBy"].Visible = false;
            this.dgvDirectTransferLog.Columns["ModifiedBy"].Visible = false;
            this.dgvDirectTransferLog.Columns["ModifiedByUser"].Visible = false;
            this.dgvDirectTransferLog.Columns["ModifiedDate"].Visible = false;
            this.dgvDirectTransferLog.Columns["IsLocked"].Visible = false;
            this.dgvDirectTransferLog.Columns["IsDeleted"].Visible = false;
            this.dgvDirectTransferLog.Columns["ManifestAmPm"].Visible = false;
            //Added by Ravi on 14th Feb 2013 as per the Task# 103
            this.dgvDirectTransferLog.Columns["LoadedCarts"].Visible = false;
            this.dgvDirectTransferLog.Columns["EmptyCarts"].Visible = false;
            this.dgvDirectTransferLog.Columns["Weighmaster"].Visible = false;
            this.dgvDirectTransferLog.Columns["Driver"].Visible = false;
            this.dgvDirectTransferLog.Columns["EmailSentBy"].Visible = false;
            this.dgvDirectTransferLog.Columns["EmailFailureReason"].Visible = false;

        }

        private void SetColumnVisibilityForCTR()
        {
                        
            this.dgvCTRLog.Columns["ID"].Visible = false;
            this.dgvCTRLog.Columns["ManifestNumber"].Visible = false;
            this.dgvCTRLog.Columns["Division"].Visible = false;
            this.dgvCTRLog.Columns["CustomerID"].Visible = false;
            this.dgvCTRLog.Columns["WeighmasterID"].Visible = false;
            this.dgvCTRLog.Columns["DriverID"].Visible = false;
            this.dgvCTRLog.Columns["CreatedBy"].Visible = false;
            this.dgvCTRLog.Columns["ModifiedBy"].Visible = false;
            this.dgvCTRLog.Columns["ModifiedByUser"].Visible = false;
            this.dgvCTRLog.Columns["ModifiedDate"].Visible = false;

            this.dgvCTRLog.Columns["IsLocked"].Visible = false;
            this.dgvCTRLog.Columns["IsDeleted"].Visible = false;
            this.dgvCTRLog.Columns["ManifestAmPm"].Visible = false;
            //Added by Ravi on 14th Feb 2013 as per the Task# 103
            this.dgvCTRLog.Columns["LoadedCarts"].Visible = false;
            this.dgvCTRLog.Columns["EmptyCarts"].Visible = false;
            this.dgvCTRLog.Columns["Weighmaster"].Visible = false;
            this.dgvCTRLog.Columns["Driver"].Visible = false;
            this.dgvCTRLog.Columns["EmailSentBy"].Visible = false;
            this.dgvCTRLog.Columns["EmailFailureReason"].Visible = false;
        }

        private void SetColumnVisibilityForCSR()
        {

            this.dgvCSRData.Columns["ID"].Visible = false;
            this.dgvCSRData.Columns["ManifestNumber"].Visible = true;
            this.dgvCSRData.Columns["Division"].Visible = false;
            this.dgvCSRData.Columns["CustomerID"].Visible = false;
            this.dgvCSRData.Columns["WeighmasterID"].Visible = false;
            this.dgvCSRData.Columns["DriverID"].Visible = false;
            this.dgvCSRData.Columns["CreatedBy"].Visible = false;
            this.dgvCSRData.Columns["ModifiedBy"].Visible = false;
            this.dgvCSRData.Columns["ModifiedByUser"].Visible = false;
            this.dgvCSRData.Columns["ModifiedDate"].Visible = false;
            this.dgvCSRData.Columns["IsLocked"].Visible = false;
            this.dgvCSRData.Columns["IsDeleted"].Visible = false;
            this.dgvCSRData.Columns["ManifestAmPm"].Visible = false;
            //AdddgvCSRDatai on 14th Feb 2013 as per the Task# 103
            this.dgvCSRData.Columns["LoadedCarts"].Visible = false;
            this.dgvCSRData.Columns["EmptyCarts"].Visible = false;
            this.dgvCSRData.Columns["Weighmaster"].Visible = false;
            this.dgvCSRData.Columns["Driver"].Visible = false;
            this.dgvCSRData.Columns["EmailSentBy"].Visible = false;
            this.dgvCSRData.Columns["EmailFailureReason"].Visible = false;
        }

        private void SetColumnVisibilityForRetiredCarts()
        {

            this.dgvRetiredCarts.Columns["ID"].Visible = false;
            this.dgvRetiredCarts.Columns["ManifestNumber"].Visible = true;
            this.dgvRetiredCarts.Columns["Division"].Visible = false;
            this.dgvRetiredCarts.Columns["CustomerID"].Visible = false;
            this.dgvRetiredCarts.Columns["WeighmasterID"].Visible = false;
            this.dgvRetiredCarts.Columns["DriverID"].Visible = false;
            this.dgvRetiredCarts.Columns["CreatedBy"].Visible = false;
            this.dgvRetiredCarts.Columns["ModifiedBy"].Visible = false;
            this.dgvRetiredCarts.Columns["ModifiedByUser"].Visible = false;
            this.dgvRetiredCarts.Columns["ModifiedDate"].Visible = false;
            this.dgvRetiredCarts.Columns["IsLocked"].Visible = false;
            this.dgvRetiredCarts.Columns["IsDeleted"].Visible = false;
            this.dgvRetiredCarts.Columns["ManifestAmPm"].Visible = false;
            this.dgvRetiredCarts.Columns["LoadedCarts"].Visible = false;
            this.dgvRetiredCarts.Columns["EmptyCarts"].Visible = false;
            this.dgvRetiredCarts.Columns["Weighmaster"].Visible = false;
            this.dgvRetiredCarts.Columns["Driver"].Visible = false;
            this.dgvRetiredCarts.Columns["EmailSentBy"].Visible = false;
            this.dgvRetiredCarts.Columns["EmailFailureReason"].Visible = false;
        }


        /// <summary>
        /// Function will set column display index.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 14th Feb 2013
        /// Mod Reason  : Changed the Display index to display the order of the 
        ///               columns as mentioned in Task#103
        /// Modified By : Ravi K        Date : 26th Mar 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : UnCommented the Additions done for 
        ///               Pickup Email Log.
        /// </summary>
        private void SetColumnDisplayIndex()
        {
            this.dgvEmailLog.Columns["ManifestNumber"].DisplayIndex = 0;
            this.dgvEmailLog.Columns["DeliveryDateTime"].DisplayIndex = 1;
            this.dgvEmailLog.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvEmailLog.Columns["Division"].DisplayIndex = 3;
            this.dgvEmailLog.Columns["ReceipientEmail"].DisplayIndex = 4;
            this.dgvEmailLog.Columns["EmailCount"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            //this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["Weighmaster"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["Driver"].DisplayIndex = 9;
            this.dgvEmailLog.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvEmailLog.Columns["CreatedDate"].DisplayIndex = 6;
            //this.dgvEmailLog.Columns["DeliveryStatus"].DisplayIndex = 8;

            ////////Set the Index for Pickup Email Log
            //this.dgvPickupLog.Columns["IncomingSoilNumber"].DisplayIndex = 0;
            //this.dgvPickupLog.Columns["DateTimeProcessed"].DisplayIndex = 1;
            //this.dgvPickupLog.Columns["DeliverToName"].DisplayIndex = 2;
            //this.dgvPickupLog.Columns["Division"].DisplayIndex = 3;
            //this.dgvPickupLog.Columns["ReceipientEmail"].DisplayIndex = 4;
            //this.dgvPickupLog.Columns["EmailCount"].DisplayIndex = 5;
            ////this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            ////this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["Weighmaster"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["Driver"].DisplayIndex = 9;
            //this.dgvPickupLog.Columns["CreatedByUser"].DisplayIndex = 7;
            //this.dgvPickupLog.Columns["CreatedDate"].DisplayIndex = 6;
        }


        private void SetColumnDisplayIndexForCTR()
        {
            this.dgvCTRLog.Columns["ManifestNumber"].DisplayIndex = 0;
            this.dgvCTRLog.Columns["DeliveryDateTime"].DisplayIndex = 1;
            this.dgvCTRLog.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvCTRLog.Columns["Division"].DisplayIndex = 3;
            this.dgvCTRLog.Columns["ReceipientEmail"].DisplayIndex = 4;
            this.dgvCTRLog.Columns["EmailCount"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            //this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["Weighmaster"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["Driver"].DisplayIndex = 9;
            this.dgvCTRLog.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvCTRLog.Columns["CreatedDate"].DisplayIndex = 6;
            //this.dgvEmailLog.Columns["DeliveryStatus"].DisplayIndex = 8;
        }
        private void SetColumnDisplayIndexForCSR()
        {
            this.dgvCSRData.Columns["ManifestNumber"].DisplayIndex = 1;
            this.dgvCSRData.Columns["DeliveryDateTime"].DisplayIndex = 2;
            this.dgvCSRData.Columns["DeliverToName"].DisplayIndex = 3;
            this.dgvCSRData.Columns["Division"].DisplayIndex = 4;
            this.dgvCSRData.Columns["ReceipientEmail"].DisplayIndex = 5;
            this.dgvCSRData.Columns["EmailCount"].DisplayIndex = 6;
            this.dgvCSRData.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvCSRData.Columns["CreatedDate"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            //this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["Weighmaster"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["Driver"].DisplayIndex = 9;
           
            //this.dgvEmailLog.Columns["DeliveryStatus"].DisplayIndex = 8;
        }
        private void SetColumnDisplayIndexForRetiredCarts()
        {
            this.dgvRetiredCarts.Columns["ManifestNumber"].DisplayIndex = 1;
            this.dgvRetiredCarts.Columns["DeliveryDateTime"].DisplayIndex = 2;
            this.dgvRetiredCarts.Columns["DeliverToName"].DisplayIndex = 3;
            this.dgvRetiredCarts.Columns["Division"].DisplayIndex = 4;
            this.dgvRetiredCarts.Columns["ReceipientEmail"].DisplayIndex = 5;
            this.dgvRetiredCarts.Columns["EmailCount"].DisplayIndex = 6;
            this.dgvRetiredCarts.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvRetiredCarts.Columns["CreatedDate"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["LoadedCarts"].DisplayIndex = 4;
            //this.dgvEmailLog.Columns["EmptyCarts"].DisplayIndex = 5;
            //this.dgvEmailLog.Columns["Weighmaster"].DisplayIndex = 8;
            //this.dgvEmailLog.Columns["Driver"].DisplayIndex = 9;

            //this.dgvEmailLog.Columns["DeliveryStatus"].DisplayIndex = 8;
        }
        private void SetColumnDisplayIndexForDirectTransfer()
        {
            this.dgvDirectTransferLog.Columns["ManifestNumber"].DisplayIndex = 0;
            this.dgvDirectTransferLog.Columns["DeliveryDateTime"].DisplayIndex = 1;
            this.dgvDirectTransferLog.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvDirectTransferLog.Columns["Division"].DisplayIndex = 3;
            this.dgvDirectTransferLog.Columns["ReceipientEmail"].DisplayIndex = 4;
            this.dgvDirectTransferLog.Columns["EmailCount"].DisplayIndex = 5;
            
            this.dgvDirectTransferLog.Columns["CreatedByUser"].DisplayIndex = 7;
            this.dgvDirectTransferLog.Columns["CreatedDate"].DisplayIndex = 6;
            
        }

        /// <summary>
        /// Function will set column text alignment.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnAllignment()
        {
            this.dgvEmailLog.Columns["LoadedCarts"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvEmailLog.Columns["EmptyCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvEmailLog.Columns["LoadedCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEmailLog.Columns["EmptyCarts"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
        }

        private void SetColumnAllignmentForDirectTransfer()
        {
            this.dgvDirectTransferLog.Columns["LoadedCarts"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvDirectTransferLog.Columns["EmptyCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDirectTransferLog.Columns["LoadedCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDirectTransferLog.Columns["EmptyCarts"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function will set column width.
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 31st Jan 2013
        /// Mod Reason  : Added Column for CCEmailID
        /// Modified By : Ravi K        Date : 12th Feb 2013
        /// Mod Reason  : Added Column for CCEmailID
        /// Modified By : Ravi K        Date : 26th Mar 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : UnCommented the Additions done for 
        ///               Pickup Email Log.
        /// </summary>
        private void SetColumnWidth()
        {
            this.dgvEmailLog.Columns["DeliverToName"].Width =
                ((this.dgvEmailLog.Width * 9) / 100);
            this.dgvEmailLog.Columns["Division"].Width =
               ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["ManifestNumber"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["DeliveryDateTime"].Width =
                ((this.dgvEmailLog.Width * 9) / 100);
            this.dgvEmailLog.Columns["LoadedCarts"].Width =
                ((this.dgvEmailLog.Width * 7) / 100);
            this.dgvEmailLog.Columns["EmptyCarts"].Width =
                ((this.dgvEmailLog.Width * 7) / 100);
            this.dgvEmailLog.Columns["Weighmaster"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["Driver"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["CreatedByUser"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["CreatedDate"].Width =
                ((this.dgvEmailLog.Width * 9) / 100);
            this.dgvEmailLog.Columns["ReceipientEmail"].Width =
                ((this.dgvEmailLog.Width * 9) / 100);
            this.dgvEmailLog.Columns["CCEmailID"].Width =
                ((this.dgvEmailLog.Width * 9) / 100);
            this.dgvEmailLog.Columns["BCCEmailID"].Width =
                ((this.dgvEmailLog.Width * 11) / 100);
            this.dgvEmailLog.Columns["EmailCount"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["EmailSentScreen"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["EmailedBy"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
            this.dgvEmailLog.Columns["DeliveryStatus"].Width =
                ((this.dgvEmailLog.Width * 8) / 100);
        }

        private void SetColumnWidthForDirectTransfer()
        {
            this.dgvDirectTransferLog.Columns["DeliverToName"].Width =
                ((this.dgvDirectTransferLog.Width * 9) / 100);
            this.dgvDirectTransferLog.Columns["Division"].Width =
               ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["ManifestNumber"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["DeliveryDateTime"].Width =
                ((this.dgvDirectTransferLog.Width * 9) / 100);
            this.dgvDirectTransferLog.Columns["LoadedCarts"].Width =
                ((this.dgvDirectTransferLog.Width * 7) / 100);
            this.dgvDirectTransferLog.Columns["EmptyCarts"].Width =
                ((this.dgvDirectTransferLog.Width * 7) / 100);
            this.dgvDirectTransferLog.Columns["Weighmaster"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["Driver"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["CreatedByUser"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["CreatedDate"].Width =
                ((this.dgvDirectTransferLog.Width * 9) / 100);
            this.dgvDirectTransferLog.Columns["ReceipientEmail"].Width =
                ((this.dgvDirectTransferLog.Width * 9) / 100);
            this.dgvDirectTransferLog.Columns["CCEmailID"].Width =
                ((this.dgvDirectTransferLog.Width * 9) / 100);
            this.dgvDirectTransferLog.Columns["BCCEmailID"].Width =
                ((this.dgvDirectTransferLog.Width * 11) / 100);
            this.dgvDirectTransferLog.Columns["EmailCount"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["EmailSentScreen"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["EmailedBy"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
            this.dgvDirectTransferLog.Columns["DeliveryStatus"].Width =
                ((this.dgvDirectTransferLog.Width * 8) / 100);
        }
        /// <summary>
        /// Added By: Ravi K
        /// Date: 13th Feb 2013
        /// Remarks: To Set the Font in the Grid Columns to Italics
        /// </summary>
        private void SetColumnFont()
        {
            this.dgvEmailLog.ColumnHeadersDefaultCellStyle.Font = new Font(this.dgvEmailLog.ColumnHeadersDefaultCellStyle.Font, FontStyle.Italic);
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



        private void SetGridForCTR()
        {
            this.SetColumnVisibilityForCTR();
            this.SetColumnDisplayIndexForCTR();
        }

        private void SetGridForCSR()
        {
            this.SetColumnVisibilityForCSR();
            this.SetColumnDisplayIndexForCSR();
        }
        private void SetGridForRetiredCarts()
        {
            this.SetColumnVisibilityForRetiredCarts();
            this.SetColumnDisplayIndexForRetiredCarts();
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
            this.FillGrid();
            //this.FillPickupLogGrid();
        }

        /// <summary>
        /// Funtion does form load settings and adds columns to datagridview
        /// Sets grid and fills it
        /// Created By  : Suvarna S.    Date : 04-Feb-2011
        /// Modified By : Ravi K        Date : 31st Jan 2013
        /// Mod Reason  : Added Column for CCEmailID
        /// Modified By : Ravi K        Date : 12th Feb 2013
        /// Mod Reason  : Added Column for BCCEmailID
        /// Modified By : Ravi K        Date : 19th Feb 2013
        /// Mod Reason  : Added Column Delivery Status and Failure Reason
        /// Modified By : Ravi K        Date : 26th Mar 2013
        /// Mod Reason  : Commented the Additions done for 
        ///               Pickup Email Log.
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Added SetGrid Functionality to fill the 
        ///               PickupEmailLog Grid.
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            TabPage currentTab = tabControlLogs.SelectedTab;
            this.selectedTab = currentTab.Text;

            FillDgvEmailLogHeader();
            FillDgvDirectTransferLogHeader();
            FillCTRLogHeader();
            FillCSRLogHeader();
            FillRetiredCartLogHeader();

            //FillDgvPickupEmailLogHeader();

            //this.SetGrid();
            this.dtpDateFrom.Value = DateTime.Now.AddDays(-1);
            this.dtpDateTo.Value = DateTime.Now;

            this.FillGrid();
            //this.FillDirectTransferGrid();
            this.txtCustomerLookup.Select();
        }





        /// <summary>
        /// Funtion opens pdf file for dm selected
        /// Created By  : Suvarna S.    Date : 23-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenDMPdf()
        {
            if (this.dgvEmailLog.SelectedRows.Count > 0)
            {
                string customerName = Convert.ToString(
                    this.dgvEmailLog.SelectedRows[0].Cells["DeliverToName"].Value);
                string dmNumber = Convert.ToString(
                    this.dgvEmailLog.SelectedRows[0].Cells["ManifestNumber"].Value);

                string fileName = @"D:\TCIS\Customers\" + customerName + "\\" + dmNumber + ".pdf";

                if (System.IO.File.Exists(fileName))
                {
                    // open PDF file
                    System.Diagnostics.Process.Start(fileName);
                }
                else
                {
                    MessageBox.Show("File does not exists");
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date: 26th Mar 2013
        /// Remarks: Adds the Column Header s for Email Log Entries
        /// </summary>
        private void FillDgvEmailLogHeader()
        {
            if (dgvEmailLog.Rows.Count == 0)
            {
                this.dgvEmailLog.Columns.Add("ID", "ID");
                this.dgvEmailLog.Columns.Add("CustomerID", "Customer");
                this.dgvEmailLog.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvEmailLog.Columns.Add("DriverID", "Driver");
                this.dgvEmailLog.Columns.Add("CreatedBy", "Created By");
                this.dgvEmailLog.Columns.Add("ModifiedBy", "Modified By");
                this.dgvEmailLog.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvEmailLog.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvEmailLog.Columns.Add("IsLocked", "IsLocked");
                this.dgvEmailLog.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvEmailLog.Columns.Add("CreatedDate", "Email Sent");
                this.dgvEmailLog.Columns.Add("DeliverToName", "Customer");
                this.dgvEmailLog.Columns.Add("Division", "Division");
                this.dgvEmailLog.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvEmailLog.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvEmailLog.Columns.Add("ManifestNumber", "DM#");
                this.dgvEmailLog.Columns.Add("DeliveryDateTime", "Delivery Date Time");
                this.dgvEmailLog.Columns.Add("ManifestAmPm", "AmPm");
                this.dgvEmailLog.Columns.Add("LoadedCarts", "Loaded Carts");
                this.dgvEmailLog.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvEmailLog.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvEmailLog.Columns.Add("Driver", "Driver");
                this.dgvEmailLog.Columns.Add("CreatedByUser", "User");
                this.dgvEmailLog.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvEmailLog.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvEmailLog.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvEmailLog.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvEmailLog.Columns.Add("EmailedBy", "Emailed By");
                this.dgvEmailLog.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvEmailLog.Columns.Add("EmailFailureReason", "Failure Reason");

            }
        }

        private void FillCTRLogHeader()
        {
            if (dgvCTRLog.Rows.Count == 0)
            {
                this.dgvCTRLog.Columns.Add("ID", "ID");
                this.dgvCTRLog.Columns.Add("CustomerID", "Customer");
                this.dgvCTRLog.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvCTRLog.Columns.Add("DriverID", "Driver");
                this.dgvCTRLog.Columns.Add("CreatedBy", "Created By");
                this.dgvCTRLog.Columns.Add("ModifiedBy", "Modified By");
                this.dgvCTRLog.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvCTRLog.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvCTRLog.Columns.Add("IsLocked", "IsLocked");
                this.dgvCTRLog.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvCTRLog.Columns.Add("CreatedDate", "Email Sent");
                this.dgvCTRLog.Columns.Add("DeliverToName", "Customer");
                this.dgvCTRLog.Columns.Add("Division", "Division");
                this.dgvCTRLog.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvCTRLog.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvCTRLog.Columns.Add("ManifestNumber", "DM#");
                this.dgvCTRLog.Columns.Add("DeliveryDateTime", "Delivery Date Time");
                this.dgvCTRLog.Columns.Add("ManifestAmPm", "AmPm");
                this.dgvCTRLog.Columns.Add("LoadedCarts", "Loaded Carts");
                this.dgvCTRLog.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvCTRLog.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvCTRLog.Columns.Add("Driver", "Driver");
                this.dgvCTRLog.Columns.Add("CreatedByUser", "User");
                this.dgvCTRLog.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvCTRLog.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvCTRLog.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvCTRLog.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvCTRLog.Columns.Add("EmailedBy", "Emailed By");
                this.dgvCTRLog.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvCTRLog.Columns.Add("EmailFailureReason", "Failure Reason");

            }
        }

        private void FillRetiredCartLogHeader()
        {
            if (dgvRetiredCarts.Rows.Count == 0)
            {
                this.dgvRetiredCarts.Columns.Add("ID", "ID");
                this.dgvRetiredCarts.Columns.Add("CustomerID", "Customer");
                this.dgvRetiredCarts.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvRetiredCarts.Columns.Add("DriverID", "Driver");
                this.dgvRetiredCarts.Columns.Add("CreatedBy", "Created By");
                this.dgvRetiredCarts.Columns.Add("ModifiedBy", "Modified By");
                this.dgvRetiredCarts.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvRetiredCarts.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvRetiredCarts.Columns.Add("IsLocked", "IsLocked");
                this.dgvRetiredCarts.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvRetiredCarts.Columns.Add("CreatedDate", "Email Sent");
                this.dgvRetiredCarts.Columns.Add("DeliverToName", "Customer");
                this.dgvRetiredCarts.Columns.Add("Division", "Division");
                this.dgvRetiredCarts.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvRetiredCarts.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvRetiredCarts.Columns.Add("ManifestNumber", "CSR#");
                this.dgvRetiredCarts.Columns.Add("DeliveryDateTime", "Delivery Date Time");
                this.dgvRetiredCarts.Columns.Add("ManifestAmPm", "AmPm");
                this.dgvRetiredCarts.Columns.Add("LoadedCarts", "Loaded Carts");
                this.dgvRetiredCarts.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvRetiredCarts.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvRetiredCarts.Columns.Add("Driver", "Driver");
                this.dgvRetiredCarts.Columns.Add("CreatedByUser", "User");
                this.dgvRetiredCarts.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvRetiredCarts.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvRetiredCarts.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvRetiredCarts.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvRetiredCarts.Columns.Add("EmailedBy", "Emailed By");
                this.dgvRetiredCarts.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvRetiredCarts.Columns.Add("EmailFailureReason", "Failure Reason");

            }
        }
        private void FillCSRLogHeader()
        {
            if (dgvCSRData.Rows.Count == 0)
            {
                this.dgvCSRData.Columns.Add("ID", "ID");
                this.dgvCSRData.Columns.Add("CustomerID", "Customer");
                this.dgvCSRData.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvCSRData.Columns.Add("DriverID", "Driver");
                this.dgvCSRData.Columns.Add("CreatedBy", "Created By");
                this.dgvCSRData.Columns.Add("ModifiedBy", "Modified By");
                this.dgvCSRData.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvCSRData.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvCSRData.Columns.Add("IsLocked", "IsLocked");
                this.dgvCSRData.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvCSRData.Columns.Add("CreatedDate", "Email Sent");
                this.dgvCSRData.Columns.Add("DeliverToName", "Customer");
                this.dgvCSRData.Columns.Add("Division", "Division");
                this.dgvCSRData.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvCSRData.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvCSRData.Columns.Add("ManifestNumber", "CSR#");
                this.dgvCSRData.Columns.Add("DeliveryDateTime", "Delivery Date Time");
                this.dgvCSRData.Columns.Add("ManifestAmPm", "AmPm");
                this.dgvCSRData.Columns.Add("LoadedCarts", "Loaded Carts");
                this.dgvCSRData.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvCSRData.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvCSRData.Columns.Add("Driver", "Driver");
                this.dgvCSRData.Columns.Add("CreatedByUser", "User");
                this.dgvCSRData.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvCSRData.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvCSRData.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvCSRData.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvCSRData.Columns.Add("EmailedBy", "Emailed By");
                this.dgvCSRData.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvCSRData.Columns.Add("EmailFailureReason", "Failure Reason");

            }
        }

        private void FillDgvDirectTransferLogHeader()
        {
            if (dgvDirectTransferLog.Rows.Count == 0)
            {
                this.dgvDirectTransferLog.Columns.Add("ID", "ID");
                this.dgvDirectTransferLog.Columns.Add("CustomerID", "Customer");
                this.dgvDirectTransferLog.Columns.Add("WeighmasterID", "Weighmaster");
                this.dgvDirectTransferLog.Columns.Add("DriverID", "Driver");
                this.dgvDirectTransferLog.Columns.Add("CreatedBy", "Created By");
                this.dgvDirectTransferLog.Columns.Add("ModifiedBy", "Modified By");
                this.dgvDirectTransferLog.Columns.Add("ModifiedByUser", "Modified By User");
                this.dgvDirectTransferLog.Columns.Add("ModifiedDate", "Modified Date");
                this.dgvDirectTransferLog.Columns.Add("IsLocked", "IsLocked");
                this.dgvDirectTransferLog.Columns.Add("IsDeleted", "IsDeleted");
                this.dgvDirectTransferLog.Columns.Add("CreatedDate", "Email Sent");
                this.dgvDirectTransferLog.Columns.Add("DeliverToName", "Customer");
                this.dgvDirectTransferLog.Columns.Add("Division", "Division");
                this.dgvDirectTransferLog.Columns.Add("ReceipientEmail", "Email ID");
                this.dgvDirectTransferLog.Columns.Add("EmailCount", "No. Times Sent");
                this.dgvDirectTransferLog.Columns.Add("ManifestNumber", "DM#");
                this.dgvDirectTransferLog.Columns.Add("DeliveryDateTime", "Delivery Date Time");
                this.dgvDirectTransferLog.Columns.Add("ManifestAmPm", "AmPm");
                this.dgvDirectTransferLog.Columns.Add("LoadedCarts", "Loaded Carts");
                this.dgvDirectTransferLog.Columns.Add("EmptyCarts", "Empty Carts");
                this.dgvDirectTransferLog.Columns.Add("Weighmaster", "Weighmaster");
                this.dgvDirectTransferLog.Columns.Add("Driver", "Driver");
                this.dgvDirectTransferLog.Columns.Add("CreatedByUser", "User");
                this.dgvDirectTransferLog.Columns.Add("CCEmailID", "CC Email ID");
                this.dgvDirectTransferLog.Columns.Add("BCCEmailID", "BCC Email ID");
                this.dgvDirectTransferLog.Columns.Add("EmailSentScreen", "Emailed From");
                this.dgvDirectTransferLog.Columns.Add("EmailSentBy", "Email Sent By");
                this.dgvDirectTransferLog.Columns.Add("EmailedBy", "Emailed By");
                this.dgvDirectTransferLog.Columns.Add("DeliveryStatus", "Delivery Status");
                this.dgvDirectTransferLog.Columns.Add("EmailFailureReason", "Failure Reason");

            }
        }
        /// <summary>
        /// Created By: Ravi K
        /// Date: 26th Mar 2013
        /// Remarks: Adds the Column Header s for PickupEmail Log Entries
        /// Modified By : Ravi K        Date : 25th Apr 2013
        /// Mod Reason  : Adds the Columns for the PickupEmailLog Grid
        ///               
        /// </summary>
        //private void FillDgvPickupEmailLogHeader()
        //{
        //    if (dgvPickupLog.Rows.Count == 0)
        //    {
        //        this.dgvPickupLog.Columns.Add("ID", "ID");
        //        this.dgvPickupLog.Columns.Add("CustomerID", "Customer");
        //        this.dgvPickupLog.Columns.Add("WeighmasterID", "Weighmaster");
        //        this.dgvPickupLog.Columns.Add("DriverID", "Driver");
        //        this.dgvPickupLog.Columns.Add("CreatedBy", "Created By");
        //        this.dgvPickupLog.Columns.Add("ModifiedBy", "Modified By");
        //        this.dgvPickupLog.Columns.Add("ModifiedByUser", "Modified By User");
        //        this.dgvPickupLog.Columns.Add("ModifiedDate", "Modified Date");
        //        this.dgvPickupLog.Columns.Add("IsLocked", "IsLocked");
        //        this.dgvPickupLog.Columns.Add("IsDeleted", "IsDeleted");
        //        this.dgvPickupLog.Columns.Add("CreatedDate", "Email Sent");
        //        this.dgvPickupLog.Columns.Add("DeliverToName", "Customer");
        //        this.dgvPickupLog.Columns.Add("Division", "Division");
        //        this.dgvPickupLog.Columns.Add("ReceipientEmail", "Email ID");
        //        this.dgvPickupLog.Columns.Add("EmailCount", "No. Times Sent");
        //        this.dgvPickupLog.Columns.Add("IncomingSoilNumber", "Pick-Up#");
        //        this.dgvPickupLog.Columns.Add("DateTimeProcessed", "Processed Date Time");
        //        this.dgvPickupLog.Columns.Add("PickupDateTime", "Date Time Picked Up");
        //        this.dgvPickupLog.Columns.Add("PickupDate", "Pick Up Date");
        //        this.dgvPickupLog.Columns.Add("PickupTime", "Pick Up Time");
        //        this.dgvPickupLog.Columns.Add("LoadedCarts", "Loaded Carts");
        //        this.dgvPickupLog.Columns.Add("EmptyCarts", "Empty Carts");
        //        this.dgvPickupLog.Columns.Add("Weighmaster", "Weighmaster");
        //        this.dgvPickupLog.Columns.Add("Driver", "Driver");
        //        this.dgvPickupLog.Columns.Add("CreatedByUser", "User");
        //        this.dgvPickupLog.Columns.Add("CCEmailID", "CC Email ID");
        //        this.dgvPickupLog.Columns.Add("BCCEmailID", "BCC Email ID");
        //        this.dgvPickupLog.Columns.Add("EmailSentScreen", "Emailed From");
        //        this.dgvPickupLog.Columns.Add("EmailSentBy", "Email Sent By");
        //        this.dgvPickupLog.Columns.Add("EmailedBy", "Emailed By");
        //        this.dgvPickupLog.Columns.Add("DeliveryStatus", "Delivery Status");
        //        this.dgvPickupLog.Columns.Add("EmailFailureReason", "Failure Reason");
        //    }
        //}

        /// <summary>
        /// Created By: Ravi K      Date:30th Apr 2013
        /// Remarks   : To fill the Email and Pickup Log Grids on the 
        ///             basis of the selected Tab.
        /// </summary>
        //private void FillLogsGridBySelectedTabIndex()
        //{
        //int tabControlIndex = this.tabControlLogs.SelectedIndex;

        //switch (tabControlIndex)
        //{
        //    case 0:
        //        this.FillGrid();
        //        break;

        //    case 1:
        //        this.FillPickupLogGrid();
        //        break;

        //    default:
        //        break;
        //}
        // }

        #endregion Functions

        #region Events

        private void EmailLogForm_Load(object sender, EventArgs e)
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
            }
        }

        private void EmailLogForm_KeyDown(object sender, KeyEventArgs e)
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
                        //if (this.handleFlag)
                        //{
                        //    this.FillLogsGridBySelectedTabIndex();
                        //}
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

        private void txtCustomerLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvEmailLog.Focus();
                    this.txtCustomerLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerLookup.Focus();
                }

                if (this.selectedTab == "tabDxLog")
                {
                    this.FillDxGrid();
                }
                else if (this.selectedTab == "tabCTRLog")
                {
                    this.FillCTRGrid();

                }
                else if (this.selectedTab == "tabCSR")
                {
                    this.fillCSRGrid();

                }
                else if (this.selectedTab == "tabRetiredCarts")
                {
                    this.FillRetiredCartGrid();
                }
                else
                {
                    this.FillGrid();
                }
                //this.FillDirectTransferGrid();
                //this.FillCTRGrid();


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

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.selectedTab == "tabDxLog")
                {
                    this.FillDxGrid();
                }
                else if (this.selectedTab == "tabCTRLog")
                {
                    this.FillCTRGrid();

                }
                else if(this.selectedTab == "tabCSR")
                {
                    this.fillCSRGrid();

                }
                else if (this.selectedTab == "tabRetiredCarts")
                {
                    this.FillRetiredCartGrid();

                }
                else
                {
                    this.FillGrid();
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
                if (this.selectedTab == "tabDxLog")
                {
                    this.FillDxGrid();
                }
                else if (this.selectedTab == "tabCTRLog")
                {
                    this.FillCTRGrid();

                }
                else if (this.selectedTab == "tabCSR")
                {
                    this.fillCSRGrid();

                }
                else if (this.selectedTab == "tabRetiredCarts")
                {
                    this.FillRetiredCartGrid();

                }
                else
                {
                    this.FillGrid();
                }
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
                    if (this.selectedTab == "tabDxLog")
                    {
                        this.FillDxGrid();
                    }
                    else if (this.selectedTab == "tabCTRLog")
                    {
                        this.FillCTRGrid();

                    }
                    else if (this.selectedTab == "tabCSR")
                    {
                        this.fillCSRGrid();

                    }
                    else if (this.selectedTab == "tabRetiredCarts")
                    {
                        this.FillRetiredCartGrid();

                    }
                    else
                    {
                        this.FillGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCustomerDivisionLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((this.enterFlag) && (this.downFlag))
                {
                    this.dgvEmailLog.Focus();
                    this.txtCustomerDivisionLookup.Text = Convert.ToString(e.Row[1]);
                    this.enterFlag = false;
                    this.downFlag = false;
                    this.txtCustomerDivisionLookup.Focus();
                }

                if (this.selectedTab == "tabDxLog")
                {
                    this.FillDxGrid();
                }
                else if (this.selectedTab == "tabCTRLog")
                {
                    this.FillCTRGrid();

                }
                else if (this.selectedTab == "tabCSR")
                {
                    this.fillCSRGrid();
                }
                else if (this.selectedTab == "tabRetiredCarts")
                {
                    this.FillRetiredCartGrid();

                }
                else
                {
                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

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

        private void dgvEmailLog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.OpenDMPdf();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void FillDirectTransferGrid()
        {
            // Get Cart data
            DataTable dtEmailLog = new DataTable();
            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            dtEmailLog = BL.EmailLog.EmailLogSelectAllOnLoad(Convert.ToDateTime(fromDate));

            if ((dtEmailLog != null) && (dtEmailLog.Rows.Count > 0))
            {
                int totalRowCount = dtEmailLog.Rows.Count;

                string filter = string.Empty;

                //filter = this.GetFilterStringForDirectTransfer();

                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND ManifestNumber LIKE '%" +
                    "DX" + "%'";
                }
                else
                {
                    filter = "ManifestNumber LIKE '%" +
                    "DX" + "%'";
                }


                //if (!Convert.ToBoolean(this.tabPagePickupLog.Focus()))
                //{
                DataView dvFilter = dtEmailLog.DefaultView;
                dvFilter.RowFilter = filter;
                dtEmailLog = dvFilter.ToTable();
                //}
                int filteredRowCount = dtEmailLog.Rows.Count;

                DataView dvSort = dtEmailLog.DefaultView;
                dvSort.Sort = "ID DESC";
                dtEmailLog = dvSort.ToTable();

                this.dgvDirectTransferLog.Rows.Clear();

                if (dtEmailLog.Rows.Count > 0)
                {
                    int j = 0;

                    foreach (DataRow dtRow in dtEmailLog.Rows)
                    {
                        this.dgvDirectTransferLog.Rows.Add();

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliverToName"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["DeliverToName"].Value =
                                Convert.ToString(dtRow["DeliverToName"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Division"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Division"].Value =
                                Convert.ToString(dtRow["Division"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailCount"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailCount"].Value =
                                Convert.ToString(dtRow["EmailCount"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ReceipientEmail"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ReceipientEmail"].Value =
                                Convert.ToString(dtRow["ReceipientEmail"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 31st Jan 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CCEmailID"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CCEmailID"].Value =
                                Convert.ToString(dtRow["CCEmailID"]);
                        }

                        //Added by Ravi to Pickup and dispaly CCEmailID on 12th Feb 2013
                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["BCCEmailID"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["BCCEmailID"].Value =
                                Convert.ToString(dtRow["BCCEmailID"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestNumber"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ManifestNumber"].Value =
                                Convert.ToString(dtRow["ManifestNumber"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ManifestAmPm"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["ManifestAmPm"].Value =
                                Convert.ToString(dtRow["ManifestAmPm"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryDateTime"])))
                        {
                            string hrs = "";
                            DateTime newDateTime = Convert.ToDateTime(Convert.ToString(
                                Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                                ToString("MM/dd/yyyy H:mm")));

                            if (Convert.ToString(dtRow["ManifestAmPm"]) == "PM")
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

                            this.dgvDirectTransferLog.Rows[j].Cells["DeliveryDateTime"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["DeliveryDateTime"])).
                            ToString("MM/dd/yyyy " + hrs + ":mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["LoadedCarts"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["LoadedCarts"].Value =
                                Convert.ToString(dtRow["LoadedCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmptyCarts"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmptyCarts"].Value =
                                Convert.ToString(dtRow["EmptyCarts"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Weighmaster"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Weighmaster"].Value =
                                Convert.ToString(dtRow["Weighmaster"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Driver"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["Driver"].Value =
                                Convert.ToString(dtRow["Driver"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedByUser"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CreatedByUser"].Value =
                                Convert.ToString(dtRow["CreatedByUser"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["CreatedDate"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["CreatedDate"].Value =
                            Convert.ToDateTime(Convert.ToString(dtRow["CreatedDate"])).
                            ToString("MM/dd/yyyy H:mm");
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentScreen"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailSentScreen"].Value =
                                Convert.ToString(dtRow["EmailSentScreen"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailSentBy"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailSentBy"].Value =
                                Convert.ToString(dtRow["EmailSentBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailedBy"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailedBy"].Value =
                                Convert.ToString(dtRow["EmailedBy"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["DeliveryStatus"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["DeliveryStatus"].Value =
                                Convert.ToString(dtRow["DeliveryStatus"]);
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRow["EmailFailureReason"])))
                        {
                            this.dgvDirectTransferLog.Rows[j].Cells["EmailFailureReason"].Value =
                                Convert.ToString(dtRow["EmailFailureReason"]);
                        }
                        DateTime createDate =
                            Convert.ToDateTime(Convert.ToDateTime(dtRow["CreatedDate"]).
                            ToString("MM/dd/yzyyy H:mm"));

                        j++;
                    }

                    this.DisplayCountForDirectTransfer(filteredRowCount, totalRowCount);

                    this.SetGridForDirectTransfer();
                }
                else
                {
                    this.dgvDirectTransferLog.DataSource = null;
                }
            }
        }

        private void SetGridForDirectTransfer()
        {
            this.SetColumnVisibilityForDirectTransfer();
            this.SetColumnDisplayIndexForDirectTransfer();
            this.SetColumnAllignmentForDirectTransfer();
            this.SetColumnWidthForDirectTransfer();
            this.SetColumnFont();

        }

        private void tabControlLogs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlLogs.SelectedTab != null)
            {
                // Check the name of the selected tab page
                string selectedTabName = tabControlLogs.SelectedTab.Name;
                this.selectedTab = selectedTabName;
                // Now you can use the selectedTabName variable to perform actions based on the selected tab page
                if (selectedTabName == "tabCTRLog")
                {
                   	this.lblCustomerDivision.Visible =false;
	                this.txtCustomerDivisionLookup.Visible =false;
	                this.lblDMNumber.Visible =false;
                    this.txtDMNumber.Visible = false;

                    this.FillCTRGrid();

                }
                else if (selectedTabName == "tabDxLog")
                {
                    this.lblCustomerDivision.Visible = true;
                    this.txtCustomerDivisionLookup.Visible = true;
                    this.lblDMNumber.Visible = true;
                    this.txtDMNumber.Visible = true;
                    this.FillDxGrid();
                }
                else if (selectedTabName == "tabCSR")
                {
                    this.lblCustomerDivision.Visible = false;
                    this.txtCustomerDivisionLookup.Visible = false;
                    this.lblDMNumber.Visible = false;
                    this.txtDMNumber.Visible = false;
                    this.fillCSRGrid();
                }
                else
                {
                    this.lblCustomerDivision.Visible = false;
                    this.txtCustomerDivisionLookup.Visible = false;
                    this.lblDMNumber.Visible = true;
                    this.txtDMNumber.Visible = true;
                }
            }
        }

        private void tabControlLogs_TabIndexChanged(object sender, EventArgs e)
        {

        }

        //private void tabControlLogs_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //   //this.FillLogsGridBySelectedTabIndex();
        //}
        #endregion Events
    }
}