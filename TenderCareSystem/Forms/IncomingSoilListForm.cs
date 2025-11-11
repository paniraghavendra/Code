using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// IncomingSoilListForm.cs - File name : This class file is the code behind file 
    /// for IncomingSoilListForm, which is used to display top 5 entries of Incoming Soil tyytytytytytfgfg
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 09-August-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class IncomingSoilListForm : Form
    {
        #region Variables

        private string caption = string.Empty;
        private Enums.OperationEnum operation;
        private string incomingSoilNumber = string.Empty;
        private int selectedIndex = 0;
        private int callOption = 0;
        private string pCID = string.Empty;
        private bool isDirectTransferEntry = false;
        bool IsFormLoad = false;
        #endregion Variables

        #region Constructors

        public IncomingSoilListForm()
        {
            InitializeComponent();
        }

        public IncomingSoilListForm(string menuName, int callingOption)
        {
            InitializeComponent();
            this.caption = menuName;
            this.callOption = callingOption;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets grid column visibility
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvISList.Columns["ID"].Visible = false;
            this.dgvISList.Columns["PickupDate"].Visible = false;
            this.dgvISList.Columns["PickupTime"].Visible = false;
            this.dgvISList.Columns["PickupDetailsOrderBy"].Visible = false;
            this.dgvISList.Columns["DateTimeProcessed"].Visible = false;
            this.dgvISList.Columns["PickupDateTime"].Visible = false;
            this.dgvISList.Columns["PickupDateTimeHrs"].Visible = false;
            this.dgvISList.Columns["PickupDateTimeMins"].Visible = false;
            this.dgvISList.Columns["PickupDateTimeAmPm"].Visible = false;
            this.dgvISList.Columns["CustomerID"].Visible = false;
            this.dgvISList.Columns["DriverID"].Visible = false;
            this.dgvISList.Columns["WeighmasterID"].Visible = false;
            this.dgvISList.Columns["EntityKey"].Visible = false;
            this.dgvISList.Columns["EntityState"].Visible = false;
            //this.dgvISList.Columns["TotalNetWeight"].Visible = false;
            this.dgvISList.Columns["NWt"].Visible = false;
            this.dgvISList.Columns["LoadedCarts"].Visible = false;
        }

        /// <summary>
        /// Function sets grid column header text
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Added three more cols to display division wise total
        /// </summary>
        private void SetColumnHeaderText()
        {
            this.dgvISList.Columns["IncomingSoilNumber"].HeaderText = "Pick-up Number";
            this.dgvISList.Columns["PickupDetailsDisplay"].HeaderText = "Scheduled Pick-up Time";
            this.dgvISList.Columns["DeliverToName"].HeaderText = "Account";
            this.dgvISList.Columns["LoadedCarts"].HeaderText = "Loaded Carts";
            this.dgvISList.Columns["EmptyCarts"].HeaderText = "Empty Carts";
            this.dgvISList.Columns["TotalCarts"].HeaderText = "Total Carts";
            this.dgvISList.Columns["TotalNetWeight"].HeaderText = "Total Net Wt.";
            this.dgvISList.Columns["DriverName"].HeaderText = "Driver";
            this.dgvISList.Columns["WeighmasterName"].HeaderText = "Weighmaster";
            this.dgvISList.Columns["RoomC"].HeaderText = "Rooms Carts";
            this.dgvISList.Columns["FAndBC"].HeaderText = "F&B Carts";
            this.dgvISList.Columns["SpaC"].HeaderText = "Spa Carts";
            this.dgvISList.Columns["PickupCompleted"].HeaderText = "Pick-up Completed";
            this.dgvISList.Columns["EmailStatus"].HeaderText = "Email Status";
        }

        /// <summary>
        /// Function sets grid column defulat cell style
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDefaultCellStyle()
        {
            this.dgvISList.Columns["IncomingSoilNumber"].DefaultCellStyle.Alignment =
              DataGridViewContentAlignment.MiddleRight;           
            this.dgvISList.Columns["PickupDetailsDisplay"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["DeliverToName"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvISList.Columns["RoomC"].DefaultCellStyle.Alignment =
             DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["FAndBC"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["SpaC"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["LoadedCarts"].DefaultCellStyle.Alignment =
              DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["EmptyCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["TotalCarts"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["TotalNetWeight"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["DriverName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["WeighmasterName"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISList.Columns["HB Count"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function sets grid column header cell style
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetHeaderCellStyle()
        {
            this.dgvISList.Columns["IncomingSoilNumber"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["PickupDetailsDisplay"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["DeliverToName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["RoomC"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["FAndBC"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["SpaC"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["LoadedCarts"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["EmptyCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["TotalCarts"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["TotalNetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["DriverName"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["WeighmasterName"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;
            this.dgvISList.Columns["HB Count"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleCenter;

            //Make header Italic
            this.dgvISList.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Italic);
            //this.dgvISList.ColumnHeadersDefaultCellStyle.Alignment = new DataGridViewContentAlignment(DataGridViewContentAlignment.MiddleCenter);

        }

        /// <summary>
        /// Function sets grid column value type
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnValueType()
        {
            this.dgvISList.Columns["LoadedCarts"].ValueType = typeof(Int32);
            this.dgvISList.Columns["LoadedCarts"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["EmptyCarts"].ValueType = typeof(Int32);
            this.dgvISList.Columns["EmptyCarts"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["TotalCarts"].ValueType = typeof(Int32);
            this.dgvISList.Columns["TotalCarts"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["RoomC"].ValueType = typeof(Int32);
            this.dgvISList.Columns["RoomC"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["FAndBC"].ValueType = typeof(Int32);
            this.dgvISList.Columns["FAndBC"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["SpaC"].ValueType = typeof(Int32);
            this.dgvISList.Columns["SpaC"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["TotalNetWeight"].ValueType = typeof(Int32);
            this.dgvISList.Columns["TotalNetWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvISList.Columns["HB Count"].ValueType = typeof(Int32);
            this.dgvISList.Columns["HB Count"].DefaultCellStyle.Format = "#,#";

        }

        /// <summary>
        /// Function sets grid column width
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnWidth()
        {
            this.dgvISList.Columns["IncomingSoilNumber"].Width =
                ((this.dgvISList.Width * 12) / 100);
            this.dgvISList.Columns["PickupDetailsDisplay"].Width =
                ((this.dgvISList.Width * 12) / 100);
            this.dgvISList.Columns["DeliverToName"].Width =
               ((this.dgvISList.Width * 13) / 100);
            this.dgvISList.Columns["RoomC"].Width =
                ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["FAndBC"].Width =
                ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["SpaC"].Width =
               ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["LoadedCarts"].Width =
               ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["EmptyCarts"].Width =
               ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["TotalCarts"].Width =
               ((this.dgvISList.Width * 5) / 100);
            this.dgvISList.Columns["TotalNetWeight"].Width =
               ((this.dgvISList.Width * 7) / 100);
            this.dgvISList.Columns["DriverName"].Width =
               ((this.dgvISList.Width * 8) / 100);
            this.dgvISList.Columns["WeighmasterName"].Width =
               ((this.dgvISList.Width * 8) / 100);
            this.dgvISList.Columns["PickupCompleted"].Width =
                ((this.dgvISList.Width * 14) / 100);
            this.dgvISList.Columns["HB Count"].Width =
                 ((this.dgvISList.Width * 5) / 100);


            this.dgvISList.Columns["IncomingSoilNumber"].DisplayIndex = 0;
            this.dgvISList.Columns["PickupDetailsDisplay"].DisplayIndex = 1;
            this.dgvISList.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvISList.Columns["RoomC"].DisplayIndex = 3;
            this.dgvISList.Columns["FAndBC"].DisplayIndex = 4;
            this.dgvISList.Columns["SpaC"].DisplayIndex = 5;
            this.dgvISList.Columns["LoadedCarts"].DisplayIndex = 6;
            this.dgvISList.Columns["EmptyCarts"].DisplayIndex = 7;
            this.dgvISList.Columns["TotalCarts"].DisplayIndex = 8;
            this.dgvISList.Columns["TotalNetWeight"].DisplayIndex = 9;
            this.dgvISList.Columns["HB Count"].DisplayIndex = 10;
            this.dgvISList.Columns["DriverName"].DisplayIndex = 11;
            this.dgvISList.Columns["WeighmasterName"].DisplayIndex = 12;           
            this.dgvISList.Columns["EmailStatus"].DisplayIndex = 14;
            this.dgvISList.Columns["PickupCompleted"].DisplayIndex = 13;
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();
            this.SetColumnHeaderText();
            this.SetDefaultCellStyle();
            this.SetHeaderCellStyle();
            this.SetColumnValueType();
            this.SetColumnWidth();

            if (this.dgvISList.Rows.Count > 0)
            {
                this.dgvISList.Rows[this.selectedIndex].Selected = true;
                this.dgvISList.Rows[this.selectedIndex].Cells["IncomingSoilNumber"].Selected = true;
            }
        }

        /// <summary>
        /// Function will create filter string and return filtered datatable
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By : Ravi K        Date : 24th Apr 2013
        /// Mod Reason  : Added Filter For Division to Sort the Data 
        ///               on the Basis of the Selected Division
        /// </summary>
        /// <param name="dtActualData">Datatable to filter</param>
        /// <returns>Datatable</returns>
        private DataTable GetFilteredDataTable(DataTable dtActualData)
        {

            List<string> filters = new List<string>();

            if (this.cboWeighMaster.SelectedIndex != 0)
                filters.Add("WeighMasterID = " + VC.ToInt32(this.cboWeighMaster.SelectedValue));

            if (this.cboDriver.SelectedIndex != 0)
                filters.Add("DriverID = " + VC.ToInt32(this.cboDriver.SelectedValue));

            if (this.cboCustomer.SelectedIndex != 0)
                filters.Add("CustomerID = " + VC.ToInt32(this.cboCustomer.SelectedValue));

            if ((this.cboCustomerDivision.SelectedIndex != -1)
                && (this.cboCustomerDivision.SelectedIndex != 0))
            {
                switch (this.cboCustomerDivision.SelectedIndex)
                {
                    case 1:
                        filters.Add("FAndBC <> '-'");
                        break;
                    case 2:
                        filters.Add("RoomC <> '-'");
                        break;
                    case 3:
                        filters.Add("SpaC <> '-'");
                        break;
                }
            }

            // Combine filters
            string filter = string.Join(" AND ", filters);

            // Apply filter
            DataView dvFilter = dtActualData.DefaultView;
            dvFilter.RowFilter = filter;
            dtActualData = dvFilter.ToTable();

            return dtActualData;
        }


        private DataTable GetFilteredDataTableForDx(DataTable dtActualData)
        {
            string dtFromDateTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00";
            string dtToDateTime = cboToDateTimeHrs.Text + ":" + cboToDateTimeMins.Text + ":00";

            //commenetd and added by Umesh on 03/07/2023
            //string startDate =
            //    this.dtpDateFrom.Value.ToString("dd/MMM/yyyy") + " 00:00:00";
            //string endDate =
            //    this.dtpDateTo.Value.ToString("dd/MMM/yyyy") + " 23:59:59";

            DateTime test = this.dtpDateFrom.Value.AddDays(-1);

            string startDate =
                test.ToString("MM/dd/yyyy") + " " + dtFromDateTime;
            string endDate =
                this.dtpDateTo.Value.ToString("MM/dd/yyyy") + " " + dtToDateTime;

            string filter = string.Empty;

            if (string.IsNullOrEmpty(filter))
            {
                //commented and added by Umesh on 11/07/2023 ofr changing the filter
                filter = "PickupDateTime >= #" + startDate +
                        "# AND PickupDateTime <= #" + endDate + "#";
                //filter = "DateTimeProcessed >= #" + startDate +
                //    "# AND DateTimeProcessed <= #" + endDate + "#";
            }

            if (this.cboWeighMaster.SelectedIndex != 0)
            {
                filter = filter + " AND WeighMasterID = " +
                    VC.ToInt32(this.cboWeighMaster.SelectedValue);
            }

            if (this.cboDriver.SelectedIndex != 0)
            {
                filter = filter + " AND DriverID = " + VC.ToInt32(this.cboDriver.SelectedValue);
            }

            if (this.cboCustomer.SelectedIndex != 0)
            {
                filter = filter + " AND CustomerID = " + VC.ToInt32(this.cboCustomer.SelectedValue);
            }

            //Added by Ravi K on 24th Apr 2013 to Filter the Grid Data on the Basis of Selected Division.
            if ((this.cboCustomerDivision.SelectedIndex != -1)
                   && (this.cboCustomerDivision.SelectedIndex != 0))
            {
                switch (this.cboCustomerDivision.SelectedIndex)
                {
                    case 1:
                        filter = filter + " AND FAndBC <> '-'";
                        break;

                    case 2:
                        filter = filter + " AND RoomC <> '-'";
                        break;

                    case 3:
                        filter = filter + " AND SpaC <> '-'";
                        break;

                    default:
                        break;
                }
            }
            DataView dvFilter = dtActualData.DefaultView;
            dvFilter.RowFilter = filter;
            dtActualData = dvFilter.ToTable();

            return dtActualData;
        }

       


        /// <summary>
        /// Function will fill grid with top 50 entries of IS
        /// Created By  : Umesh W.    Date : 16-Nov-2022
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            this.Text = Classes.Common.FormCaption(this.caption);

            DateTime startDateTime = dtpDateFrom.Value.Date
                      .AddHours(Convert.ToDouble(cboFromDateTimeHrs.Text))
                      .AddMinutes(Convert.ToDouble(cboFromDateTimeMins.Text));

            DateTime endDateTime = dtpDateTo.Value.Date
                .AddHours(Convert.ToDouble(cboToDateTimeHrs.Text))
                .AddMinutes(Convert.ToDouble(cboToDateTimeMins.Text));

            DataTable dtIncomingSoil = new DataTable();

            string fromDate = this.dtpDateFrom.Value.ToShortDateString();
            if (IsFormLoad)
            {
                startDateTime = dtpDateFrom.Value.Date.AddDays(-1)
                     .AddHours(Convert.ToDouble(cboFromDateTimeHrs.Text))
                     .AddMinutes(Convert.ToDouble(cboFromDateTimeMins.Text));

                dtIncomingSoil = BL.IncomingSoil.IncomingSoilTop2DaysSelectOnLoad(startDateTime, endDateTime);
            }
            else
            {
                dtIncomingSoil = BL.IncomingSoil.IncomingSoilTop2DaysSelectOnLoad(startDateTime, endDateTime);
            }

            dtIncomingSoil.Columns.Add("NWt", typeof(string));
            dtIncomingSoil.Columns.Add("PickupCompleted");
            dtIncomingSoil.Columns.Add("HB Count");

            //Added by Umesh on 02/05/2024 
            //dtIncomingSoil.Columns.Add("EmailStatus");

            if ((dtIncomingSoil.Rows.Count > 0) && (dtIncomingSoil != null))
            {
                foreach (DataRow dtRow in dtIncomingSoil.Rows)
                {
                    if (VC.ToString(dtRow["EmailStatus"]) == "")
                    {
                        dtRow["EmailStatus"] = "Failed";
                    }

                    DataTable dtIncomingSoilDetail =
                           BL.IncomingSoil.vwIncomingSoilDetailSelect(VC.ToString(dtRow["IncomingSoilNumber"]));


                    if (dtIncomingSoilDetail.Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToDateTime(dtIncomingSoilDetail.Rows[0]["DateTimeProcessed"].ToString()).ToString("MM/dd/yyyy  HH:mm:ss")))
                        {
                            dtRow["PickupCompleted"] = Convert.ToDateTime(dtIncomingSoilDetail.Rows[0]["DateTimeProcessed"].ToString()).ToString("MM/dd/yyyy  HH:mm:ss");
                            dtRow["PickupDateTime"] = Convert.ToDateTime(dtIncomingSoil.Rows[0]["PickupDateTime"].ToString()).ToString("MM/dd/yyyy  HH:mm:ss");
                        }
                        
                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["TotalNetWeight"])))
                        {
                            dtRow["NWt"] = Convert.ToString(dtRow["TotalNetWeight"]);
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["TotalNetWeight"])))
                        {
                            //int netWt = VC.ToInt32(dtRow["TotalNetWeight"]);
                            dtRow["TotalNetWeight"] = string.Format("{0:#,###,###.##}", VC.ToString(dtRow["TotalNetWeight"]));
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["RoomC"])))
                            && (VC.ToInt32(dtRow["RoomC"]) == 0))
                        {
                            dtRow["RoomC"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["FAndBC"])))
                            && (VC.ToInt32(dtRow["FAndBC"]) == 0))
                        {
                            dtRow["FAndBC"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["SpaC"])))
                            && (VC.ToInt32(dtRow["SpaC"]) == 0))
                        {
                            dtRow["SpaC"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["LoadedCarts"])))
                            && (VC.ToInt32(dtRow["LoadedCarts"]) == 0))
                        {
                            dtRow["LoadedCarts"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["EmptyCarts"])))
                            && (VC.ToInt32(dtRow["EmptyCarts"]) == 0))
                        {
                            dtRow["EmptyCarts"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["TotalCarts"])))
                            && (VC.ToInt32(dtRow["TotalCarts"]) == 0))
                        {
                            dtRow["TotalCarts"] = "-";
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["NWt"])))
                        {
                            if (VC.ToDecimal(dtRow["NWt"]) == 0)
                            {
                                dtRow["TotalNetWeight"] = "-";
                            }
                        }
                        else
                        {
                            dtRow["TotalNetWeight"] = "-";
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(dtRow["NWt"])))
                            && (VC.ToDecimal(dtRow["NWt"]) == 0))
                        {
                            dtRow["NWt"] = "-";
                        }

                        //dtRow["EmailStatus"] = BL.IncomingSoil.GetLastEmailStatusByIncomingSoilNumber(VC.ToString(dtRow["IncomingSoilNumber"]).Replace(" ",""));
                        dtRow["HB Count"] = BL.IncomingSoil.GetHangerBarCountForIncomingSoilNumber(VC.ToString(dtRow["IncomingSoilNumber"]));
                    }
                    
                }
                DataTable dtDirectTransfers = new DataTable();
                if (IsFormLoad)
                {
                    startDateTime = dtpDateFrom.Value.Date.AddDays(-1)
                         .AddHours(Convert.ToDouble(cboFromDateTimeHrs.Text))
                         .AddMinutes(Convert.ToDouble(cboFromDateTimeMins.Text));

                    dtDirectTransfers = BL.CartLocation.GetDirectTransferPickupReceipts(startDateTime, endDateTime);
                }
                else
                {
                    dtDirectTransfers = BL.CartLocation.GetDirectTransferPickupReceipts(startDateTime, endDateTime);
                }
                

                dtDirectTransfers.Columns.Add("HB Count");
                foreach (DataRow dr in dtDirectTransfers.Rows)
                {
                    DataRow r = dtIncomingSoil.NewRow();
                    r["ID"] = dr["Id"];
                    r["IncomingSoilNumber"] = dr["IncomingSoilNumber"]+"_PU";
                    r["DateTimeProcessed"] = dr["PickUpDate"];
                    r["PickupDateTime"] = dr["PickUpDate"];
                    r["PickupDetailsOrderBy"] = dr["DateTimeOrderBy"];
                    r["PickupDetailsDisplay"] = dr["DateTimeDisplay"];
                    r["PickupDate"] = dr["PickUpDate"];
                    r["PickupDateTimeHrs"] = dr["PickUpTimeHH"];
                    r["PickupDateTimeMins"] = dr["PickUpTimeMM"];
                    r["PickupDateTimeAmPm"] = "";
                    r["PickupTime"] = dr["PickUpTimeHH"].ToString() + ":" + dr["PickUpTimeMM"].ToString();
                    r["CustomerID"] = dr["CustomerID"];
                    r["DeliverToName"] = dr["DeliverToName"];
                    r["RoomC"] = "-";
                    r["FAndBC"] = "-";
                    r["SpaC"] = "-";
                    r["LoadedCarts"] = "-";
                    r["EmptyCarts"] = dr["emptyCarts"];
                    r["TotalCarts"] = dr["emptyCarts"];
                    r["TotalNetWeight"] = "-";
                    r["DriverID"] = dr["DriverID"];
                    r["DriverName"] = dr["Driver"];
                    r["WeighmasterID"] = dr["WeighMasterID"];
                    r["WeighmasterName"] = dr["WeighMaster"];
                    r["EntityKey"] = 0;
                    r["EntityState"] = 0;
                    r["PickupCompleted"] = dr["PickUpDate"];
                    r["EmailStatus"] = "";
                    r["HB Count"] = 0;
                    dtIncomingSoil.Rows.Add(r);
                }





                int totalRowCount = dtIncomingSoil.Rows.Count;

                dtIncomingSoil = this.GetFilteredDataTable(dtIncomingSoil);

                //DataView dvsort = dtIncomingSoil.DefaultView;
                //dvsort.Sort = "DateTimeProcessed DESC";
                //dtIncomingSoil = dvsort.ToTable();

                int filteredRowCount = dtIncomingSoil.Rows.Count;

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

                if (dtIncomingSoil.Rows.Count > 0)
                {
                    this.dgvISList.DataSource = dtIncomingSoil;
                    this.SetGrid();
                }
                else
                {
                    this.dgvISList.DataSource = null;
                }
            }
            else
            {

                DataTable dtDirectTransfers = new DataTable();
                if (IsFormLoad)
                {
                    startDateTime = dtpDateFrom.Value.Date.AddDays(-1)
                         .AddHours(Convert.ToDouble(cboFromDateTimeHrs.Text))
                         .AddMinutes(Convert.ToDouble(cboFromDateTimeMins.Text));

                    dtDirectTransfers = BL.CartLocation.GetDirectTransferPickupReceipts(startDateTime, endDateTime);
                }
                else
                {
                    dtDirectTransfers = BL.CartLocation.GetDirectTransferPickupReceipts(startDateTime, endDateTime);
                }
                

                foreach (DataRow dr in dtDirectTransfers.Rows)
                {
                    DataRow r = dtIncomingSoil.NewRow();
                    r["ID"] = dr["Id"];
                    r["IncomingSoilNumber"] = dr["IncomingSoilNumber"] + "_PU";
                    r["DateTimeProcessed"] = dr["PickUpDate"];
                    r["PickupDateTime"] = dr["PickUpDate"];
                    r["PickupDetailsOrderBy"] = dr["DateTimeOrderBy"];
                    r["PickupDetailsDisplay"] = dr["DateTimeDisplay"];
                    r["PickupDate"] = dr["PickUpDate"];
                    r["PickupDateTimeHrs"] = dr["PickUpTimeHH"];
                    r["PickupDateTimeMins"] = dr["PickUpTimeMM"];
                    r["PickupDateTimeAmPm"] = "";
                    r["PickupTime"] = dr["PickUpTimeHH"].ToString() + ":" + dr["PickUpTimeMM"].ToString();
                    r["CustomerID"] = dr["CustomerID"];
                    r["DeliverToName"] = dr["DeliverToName"];
                    r["RoomC"] = "-";
                    r["FAndBC"] = "-";
                    r["SpaC"] = "-";
                    r["LoadedCarts"] = "-";
                    r["EmptyCarts"] = dr["emptyCarts"];
                    r["TotalCarts"] = dr["emptyCarts"];
                    r["TotalNetWeight"] = "-";
                    r["DriverID"] = dr["DriverID"];
                    r["DriverName"] = dr["Driver"];
                    r["WeighmasterID"] = dr["WeighMasterID"];
                    r["WeighmasterName"] = dr["WeighMaster"];
                    r["EntityKey"] = 0;
                    r["EntityState"] = 0;
                    r["PickupCompleted"] = dr["PickUpDate"];
                    dtIncomingSoil.Rows.Add(r);
                }


                int totalRowCount = dtIncomingSoil.Rows.Count;

                dtIncomingSoil = this.GetFilteredDataTable(dtIncomingSoil);

                DataView dvsort = dtIncomingSoil.DefaultView;
                dvsort.Sort = "DateTimeProcessed DESC";
                dtIncomingSoil = dvsort.ToTable();

                int filteredRowCount = dtIncomingSoil.Rows.Count;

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

                if (dtIncomingSoil.Rows.Count > 0)
                {
                    this.dgvISList.DataSource = dtIncomingSoil;
                    this.SetGrid();
                }
                else
                {
                    this.dgvISList.DataSource = null;
                }

            }

            this.SetTotalLabels();
        }



        /// <summary>
        /// Function counts for totals and displays in labels.
        /// Created By  : Suvarna S.    Date : 04-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetTotalLabels()
        {
            int roomsCartTotal = 0;
            int fAndBCartTotal = 0;
            int spaCartTotal = 0;
            int loadedCartTotal = 0;
            int emptyCartTotal = 0;
            int totalCartsTotal = 0;
            int totalNetWtTotal = 0;
            int totalHBCount = 0;

            if (this.dgvISList.Rows.Count > 0)
            {
                foreach (DataGridViewRow dgvRow in this.dgvISList.Rows)
                {
                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["RoomC"].Value)))
                        && (VC.ToString(dgvRow.Cells["RoomC"].Value) != "-"))
                    {
                        roomsCartTotal = roomsCartTotal + VC.ToInt32(dgvRow.Cells["RoomC"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["FAndBC"].Value)))
                        && (VC.ToString(dgvRow.Cells["FAndBC"].Value) != "-"))
                    {
                        fAndBCartTotal = fAndBCartTotal + VC.ToInt32(dgvRow.Cells["FAndBC"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["SpaC"].Value)))
                        && (VC.ToString(dgvRow.Cells["SpaC"].Value) != "-"))
                    {
                        spaCartTotal = spaCartTotal + VC.ToInt32(dgvRow.Cells["SpaC"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["LoadedCarts"].Value)))
                        && (VC.ToString(dgvRow.Cells["LoadedCarts"].Value) != "-"))
                    {
                        loadedCartTotal = loadedCartTotal + VC.ToInt32(dgvRow.Cells["LoadedCarts"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["EmptyCarts"].Value)))
                        && (VC.ToString(dgvRow.Cells["EmptyCarts"].Value) != "-"))
                    {
                        emptyCartTotal = emptyCartTotal + VC.ToInt32(dgvRow.Cells["EmptyCarts"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["TotalCarts"].Value)))
                        && (VC.ToString(dgvRow.Cells["TotalCarts"].Value) != "-"))
                    {
                        totalCartsTotal = totalCartsTotal + VC.ToInt32(dgvRow.Cells["TotalCarts"].Value);
                    }

                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NWt"].Value)))
                        && (VC.ToString(dgvRow.Cells["NWt"].Value) != "-"))
                    {
                        totalNetWtTotal = Convert.ToInt32(VC.ToDecimal(totalNetWtTotal) + VC.ToDecimal(dgvRow.Cells["NWt"].Value));
                    }
                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["HB Count"].Value)))
                        && (VC.ToString(dgvRow.Cells["HB Count"].Value) != "-"))
                    {
                        totalHBCount = totalHBCount + VC.ToInt32(dgvRow.Cells["HB Count"].Value);
                    }

                }
            }

           
            this.lblLoadedCarts.Text = string.Format("{0:#,#}", loadedCartTotal);

            this.lblEmptyCartTotal.Text = (emptyCartTotal > 999) ? string.Format("{0:#,#}", emptyCartTotal) : emptyCartTotal.ToString();  

            if (emptyCartTotal > 999)
            {
                this.lblEmptyCartTotal.Text = string.Format("{0:#,#}", emptyCartTotal);
            }
            else
            {
                this.lblEmptyCartTotal.Text = emptyCartTotal.ToString();
            }
            if (totalCartsTotal > 999)
            {
                this.lblTotalCartsTotal.Text = string.Format("{0:#,#}", totalCartsTotal);
            }
            else
            {
                this.lblTotalCartsTotal.Text = totalCartsTotal.ToString();
            }
            if (totalNetWtTotal > 999)
            {
                this.lblTotalNetWtTotal.Text = string.Format("{0:#,#}", totalNetWtTotal);
            }
            else
            {

                this.lblTotalNetWtTotal.Text = totalNetWtTotal.ToString();
            }

            if (roomsCartTotal > 999)
            {
                this.lblRoomCartTotal.Text = string.Format("{0:#,#}", roomsCartTotal);
            }
            else
            {
                this.lblRoomCartTotal.Text = roomsCartTotal.ToString();
            }
            if (fAndBCartTotal > 999)
            {
                this.lblFAndBCartTotal.Text = string.Format("{0:#,#}", fAndBCartTotal);
            }
            else
            {
                this.lblFAndBCartTotal.Text = fAndBCartTotal.ToString();
            }
            if (spaCartTotal > 999)
            {
            this.lblSpaCartTotal.Text = string.Format("{0:#,#}", spaCartTotal);
            }
            else
            {
                this.lblSpaCartTotal.Text =  spaCartTotal.ToString();
            }
            if (totalHBCount > 999)
            {
                this.lblTotalHBCount.Text = string.Format("{0:#,#}", totalHBCount);
            }
            else
            {
                this.lblTotalHBCount.Text = totalHBCount.ToString();
            }


        }

        /// <summary>
        /// Function will open Incoming soil form
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenISFrom()
        {
            string incomingSoilNumber = string.Empty;

            if (this.operation == OperationEnum.Edit)
            { 
                incomingSoilNumber = Convert.ToString(
                    this.dgvISList.SelectedRows[0].Cells["IncomingSoilNumber"].Value);
            }

            IncomingSoilNewForm objIncomingSoilForm = new IncomingSoilNewForm(
                this.Text, this.operation, incomingSoilNumber);
            //objIncomingSoilForm.DisableControls();
            objIncomingSoilForm.ShowDialog();
            objIncomingSoilForm.Dispose();
        }

        /// <summary>
        /// Function will open Incoming soil form
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenNewISForm()
        {
            string incomingSoilNumber = string.Empty;
            int custID = 0;
            int divID = 0;

            if (this.operation == OperationEnum.Edit)
            {
                incomingSoilNumber = Convert.ToString(
                    this.dgvISList.SelectedRows[0].Cells["IncomingSoilNumber"].Value);
                custID = Convert.ToInt32(
                    this.dgvISList.SelectedRows[0].Cells["CustomerID"].Value);
            }

            SoilInProcessCartsForm objSoilInProcessCartsForm =
                new SoilInProcessCartsForm(this.caption);
            objSoilInProcessCartsForm.IncomingSoilNumber = incomingSoilNumber;
            objSoilInProcessCartsForm.Operation = this.operation;
            objSoilInProcessCartsForm.CustomerID = custID;
            objSoilInProcessCartsForm.CustomerDivisionID = divID;
            objSoilInProcessCartsForm.ShowDialog();
            objSoilInProcessCartsForm.Dispose();
        }

        /// <summary>
        /// Function will open Incoming soil form
        /// Created By  : Suvarna S.    Date : 26-April-2012
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OpenNewISWithLinenTypeForm()
        {
            string incomingSoilNumber = string.Empty;
            int custID = 0;
            int divID = 0;

            if (this.operation == OperationEnum.Edit)
            {
                incomingSoilNumber = Convert.ToString(
                    this.dgvISList.SelectedRows[0].Cells["IncomingSoilNumber"].Value);
                custID = Convert.ToInt32(
                    this.dgvISList.SelectedRows[0].Cells["CustomerID"].Value);
            }

            SoilInProcessCartsNewForm objSoilInProcessCartsForm =
                new SoilInProcessCartsNewForm(this.caption);
            objSoilInProcessCartsForm.IncomingSoilNumber = incomingSoilNumber;
            objSoilInProcessCartsForm.Operation = this.operation;
            objSoilInProcessCartsForm.CustomerID = custID;
            objSoilInProcessCartsForm.CustomerDivisionID = divID;
            objSoilInProcessCartsForm.ShowDialog();
            objSoilInProcessCartsForm.Dispose();
        }


        /// <summary>
        /// Function will open a form to display details of selected incomingsoilnumber
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ViewClick()
        {
            this.isDirectTransferEntry =false;
            if (this.dgvISList.Rows.Count > 0)
            {
                if (this.dgvISList.SelectedRows.Count > 0)
                {
                    string incomingSoilNumber =
                                VC.ToString(
                                this.dgvISList.SelectedRows[0].Cells["IncomingSoilNumber"].Value);
                    string customerName =
                                VC.ToString(this.dgvISList.SelectedRows[0].Cells["DeliverToName"].Value);
                    string weighmasterName =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["WeighmasterName"].Value);
                    string driverName =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["DriverName"].Value);
                    string datetimeProcessed =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["DateTimeProcessed"].Value);
                    string datetimePickedup =
                               VC.ToString(
                               this.dgvISList.SelectedRows[0].Cells["PickupDetailsDisplay"].Value);
                    
                    if(incomingSoilNumber.Contains("DX")){
                        this.isDirectTransferEntry = true;

                        var test = incomingSoilNumber.Split('_');
                        incomingSoilNumber = test[0].ToString();

                    }

                    IncomingSoilDisplayForm objIncomingSoilDisplayForm =
                        new IncomingSoilDisplayForm(this.Text, incomingSoilNumber
                            , customerName, weighmasterName
                            , driverName, datetimeProcessed, datetimePickedup, this.isDirectTransferEntry);
                    objIncomingSoilDisplayForm.ShowDialog();
                }
            }
        }

        /// <summary>
        /// Function does form level settings.
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modifies By :Ravi K         Date : 21st Mar 2013
        /// Mod Reason  : Added Caption for the Form to be displayed as Title
        /// Modifies By :Ravi K         Date : 24th Apr 2013
        /// Mod Reason  : Added Code for Filling the Divisions Combo.
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = this.caption + " - " + this.Text;

            IsFormLoad = true;

            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, SelectAllEnum.All);
            BL.User.FillUserComboboxForWM(this.cboWeighMaster, true, SelectAllEnum.All);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, SelectAllEnum.All);

            //Added by Ravi on 24th Apr 2013 to Add the Division filter and fill the Division Combo.
            BL.CustomerDivision.FillDivisionCombobox(this.cboCustomerDivision, true, SelectAllEnum.All);


            this.dtpDateTo.Value = DateTime.Now.AddDays(+1);

            this.cboFromDateTimeHrs.SelectedIndex = 5;
            this.cboFromDateTimeMins.SelectedIndex = 0;
            this.cboToDateTimeHrs.SelectedIndex = 5;
            this.cboToDateTimeMins.SelectedIndex = 0;


            this.FillGrid();



            //this.FillGridOnLoad();

            this.btnCreate.Select();

            Cursor.Position = new Point(675, 570);

            if ((TenderCareInformationSystemForm.UserType == 1)
                || (TenderCareInformationSystemForm.UserType == 10) || (TenderCareInformationSystemForm.UserType == 2))
            {
                this.lblTotalNetWtTotal.Visible = true;
            }
            else
            {
                this.lblTotalNetWtTotal.Visible = false;
            }
        }

        /// <summary>
        /// Function will allow user to edit existing soil in
        /// Created By  : Suvarna S.    Date : 05-April-2012
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnAdditionalCartsClick()
        {
            if (this.dgvISList.Rows.Count > 0)
            {
                if (this.dgvISList.SelectedRows.Count > 0)
                {
                    this.selectedIndex = this.dgvISList.SelectedRows[0].Index;
                    this.operation = OperationEnum.Edit;

                    switch (this.callOption)
                    {
                        case 0:
                            this.OpenISFrom();
                            break;

                        case 1:
                            this.OpenNewISForm();
                            break;
                        
                        case 2:
                            this.OpenNewISWithLinenTypeForm();
                            break;
                        
                        default:
                            break;
                    }

                    this.FillGrid();
                }
            }
        }

        /// <summary>
        /// Function will open a form to edit details of selected incomingsoilnumber
        /// Created By  : Umesh W.    Date : 02-August-2022
        /// Modifies By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void EditClick()
        {
            if (this.dgvISList.Rows.Count > 0)
            {
                if (this.dgvISList.SelectedRows.Count > 0)
                {
                    string ID =
                                VC.ToString(
                                this.dgvISList.SelectedRows[0].Cells["ID"].Value);
                    string incomingSoilNumber =
                                VC.ToString(
                                this.dgvISList.SelectedRows[0].Cells["IncomingSoilNumber"].Value);
                    string customerName =
                                VC.ToString(this.dgvISList.SelectedRows[0].Cells["DeliverToName"].Value);
                    string weighmasterName =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["WeighmasterName"].Value);
                    string driverName =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["DriverName"].Value);
                    string datetimeProcessed =
                               VC.ToString(this.dgvISList.SelectedRows[0].Cells["DateTimeProcessed"].Value);
                    string datetimePickedup =
                               VC.ToString(
                               this.dgvISList.SelectedRows[0].Cells["PickupDetailsDisplay"].Value);
                    string customerId =
                               VC.ToString(
                               this.dgvISList.SelectedRows[0].Cells["CustomerID"].Value);

                    OutgoingCleanUpdateGrossWeight objIncomingSoilDisplayForm =
                        new OutgoingCleanUpdateGrossWeight(ID,incomingSoilNumber
                            , customerName, weighmasterName
                            , driverName, datetimeProcessed, datetimePickedup, customerId);
                    objIncomingSoilDisplayForm.ShowDialog();
                }
            }
        }

        #endregion Functions

        #region Events

        private void IncomingSoilListForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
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

        private void IncomingSoilListForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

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

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkSameAsDateFrom.Checked)
                {
                    this.dtpDateTo.Value = this.dtpDateFrom.Value;
                }
                //Yogesh 29-April-2019
                //This method is already called on OnFormLoad()
                //this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void dgvISList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.ViewClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                this.ViewClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                IsFormLoad = false;
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboWeighMaster_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                IsFormLoad = false;
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                IsFormLoad = false;
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date: 21st Oct 2013
        /// Remarks: Added variable to pass the PCID to be 
        ///          referred for the Avbl. Resources in SR 
        ///          Create Screen.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Create;
                //Added by Ravi K on 21st Oct 2013 to Pickup the machine ID from the database
                //on the basis of the machine.
                List<Entities.GetPCNameView> objGetPCIDbyName =
                BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

                if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
                {
                    this.pCID = VC.ToString(objGetPCIDbyName[0].PCID);
                }

                if (this.callOption == 0)
                {
                    this.OpenISFrom();
                }
                else if (this.callOption == 1)
                {
                    SoilInProcessCartsForm objSoilInProcessCartsForm =
                        new SoilInProcessCartsForm(this.caption);
                    objSoilInProcessCartsForm.Operation = this.operation;
                    objSoilInProcessCartsForm.MachineID = this.pCID;
                    objSoilInProcessCartsForm.ShowDialog();
                }
                else if (this.callOption == 2)
                {
                    SoilInProcessCartsNewForm objSoilInProcessCartsForm =
                        new SoilInProcessCartsNewForm(this.caption);
                    objSoilInProcessCartsForm.Operation = this.operation;
                    objSoilInProcessCartsForm.MachineID = this.pCID;
                    objSoilInProcessCartsForm.ShowDialog();
                }
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void chkSameAsDateFrom_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkSameAsDateFrom.Checked)
                {
                    this.dtpDateTo.Value = this.dtpDateFrom.Value;
                    this.dtpDateTo.Enabled = false;
                }
                else
                {
                    this.dtpDateTo.Value = DateTime.Now;
                    this.dtpDateTo.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnAdditionalCarts_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnAdditionalCartsClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
       
        private void cboCustomerDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                IsFormLoad = false;
                this.FillGrid();
                //this.FillGridOnLoad();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.EditClick();
                //string incomingSoilNumber = this.incomingSoilNumber;
                //string customerName = this.deliverToName;
                //string weighmasterName = this.weighmasterName;
                //string driverName = this.driverName;
                //string datetimeProcessed = this.dateTimeProcessed;
                //string datetimePickedup = this.pickupDateTime;

                //OutgoingCleanUpdateGrossWeight objOutgoingCleanUpdateGrossWeight =
                //    new OutgoingCleanUpdateGrossWeight(incomingSoilNumber
                //        , customerName, weighmasterName
                //        , driverName, datetimeProcessed, datetimePickedup);
                //objOutgoingCleanUpdateGrossWeight.ShowDialog();
            }
            catch (Exception ex)
            {
                
                Common.DisplayError(ex);
            }
        }

        
        #endregion Events
      
    }
}

