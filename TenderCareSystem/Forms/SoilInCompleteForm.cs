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
using Microsoft.Reporting.WinForms;
using TenderCareSystem.ReportForms;
using System.Globalization;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SoilInCompleteForm.cs - File name : This class file is the code behind file 
    /// for SoilInCompleteForm, which is used to complete IS process after all carts are processed.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 16-Apr-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class SoilInCompleteForm : Form
    {
        #region Variables

        private string mnuName = string.Empty;
        private int customerID;
        private DataTable dtIncomingSoil;
        private string customerName = string.Empty;
        private int customerDivisionID = 0;
        private Entities.IncomingSoilHeader objIncomingSoilHeader;
        private Entities.IncomingSoilDetail objIncomingSoilDetail;
        private int driverID = 0;
        private string weighmasterName = string.Empty;
        private int weightmasterID = 0;
        private string driverName = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private Enums.OperationEnum operation;
        private int selectedCartCount = 0;
        private DialogResult drResult;
        private string combinedDivs = string.Empty;
        private DataSet dsIncomingSoil;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;

        private DataTable dtTempNew = new DataTable();
        private DateTime pickUpDateTime;
        private string pickupTime = string.Empty;
        private DateTime pickupDate;
        private string divisionName = string.Empty;
        private string pickupTimeMins = string.Empty;
        private string pickupTimeHrs = string.Empty;

        #endregion Variables

        #region Public Properties

        public string IncomingSoilNumber
        {
            set
            {
                this.incomingSoilNumber = value;
            }
            get
            {
                return this.incomingSoilNumber;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                this.drResult = value;
            }
            get
            {
                return this.drResult;
            }
        }

        public Enums.OperationEnum Operation
        {
            set
            {
                this.operation = value;
            }
            get
            {
                return this.operation;
            }
        }

        public string WeighmasterName
        {
            set
            {
                this.weighmasterName = value;
            }
            get
            {
                return this.weighmasterName;
            }
        }

        public string DriverName
        {
            set
            {
                this.driverName = value;
            }
            get
            {
                return this.driverName;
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

        public int WeighmasterID
        {
            set
            {
                this.weightmasterID = value;
            }
            get
            {
                return this.weightmasterID;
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

        public string CombinedDivs
        {
            set
            {
                this.combinedDivs = value;
            }
            get
            {
                return this.combinedDivs;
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

        public string DivisionName
        {
            set
            {
                this.divisionName = value;
            }
            get
            {
                return this.divisionName;
            }
        }
        
        public string PickUpTimeHrs
        {
            set
            {
                this.pickupTimeHrs = value;
            }
            get
            {
                return this.pickupTimeHrs;
            }
        }

        public string PickUpTimeMins
        {
            set
            {
                this.pickupTimeMins = value;
            }
            get
            {
                return this.pickupTimeMins;
            }
        }
        #endregion Public Properties

        #region Constructors

        public SoilInCompleteForm()
        {
            InitializeComponent();
        }

        public SoilInCompleteForm(string menuName, int custID, int custDivID)
        {
            InitializeComponent();
            this.mnuName = menuName;
            this.customerID = custID;
            this.customerDivisionID = custDivID;
        }

        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.selectedCartCount == 0) { }

        }

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By : Ravi K        Date : 23rd Apr 2013
        /// Mod Reason  : Added the IncomingSoilNumber column to be visible false.
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Delete"].Visible = false;
                    this.dgvPending.Columns["IncomingSoilNumber"].Visible = false;
                    this.dgvPending.Columns["SeqSave"].Visible = false;
                    this.dgvPending.Columns["LinenTypeID"].Visible = false;
                    this.dgvPending.Columns["CartColorVisual"].Visible = false;
                    this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPending.Columns["CustomerID"].Visible = false;
                    this.dgvPending.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPending.Columns["MachineReadableCartID"].Visible = false;
                    this.dgvPending.Columns["Seq"].Visible = false;
                    this.dgvPending.Columns["Customer"].Visible = false;
                    this.dgvPending.Columns["CustomerDivision"].Visible = false;
                    this.dgvPending.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
                    this.dgvPending.Columns["LinenType"].HeaderText = "Type";
                    this.dgvPending.Columns["CartColor"].HeaderText = "Cart Color";
                    this.dgvPending.Columns["GrossWt"].HeaderText = "Gross Wt.";
                    this.dgvPending.Columns["TareWt"].HeaderText = "Tare Wt.";
                    this.dgvPending.Columns["NetWt"].HeaderText = "Net Wt.";
                    this.dgvPending.Columns["DateTimeProcessed"].HeaderText = "Datetime Processed";
                    this.dgvPending.Columns["Customer"].HeaderText = "Customer";
                    this.dgvPending.Columns["CustomerDivision"].HeaderText = "Division";
                }
                else
                {
                    this.dgvPending.Columns["Delete"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column display index.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnDisplayIndex()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["chkSelectCart"].DisplayIndex = 0;
                    this.dgvPending.Columns["LinenType"].DisplayIndex = 1;
                    this.dgvPending.Columns["Customer"].DisplayIndex = 2;
                    this.dgvPending.Columns["CustomerDivision"].DisplayIndex = 3;
                    this.dgvPending.Columns["HumanReadableCartID"].DisplayIndex = 4;
                    this.dgvPending.Columns["CartColor"].DisplayIndex = 5;
                    this.dgvPending.Columns["GrossWt"].DisplayIndex = 6;
                    this.dgvPending.Columns["TareWt"].DisplayIndex = 7;
                    this.dgvPending.Columns["NetWt"].DisplayIndex = 8;
                    this.dgvPending.Columns["DateTimeProcessed"].DisplayIndex = 9;
                    this.dgvPending.Columns["Delete"].DisplayIndex = 10;
                    this.dgvPending.Columns["CustomerDivisionID"].DisplayIndex = 11;
                    this.dgvPending.Columns["CustomerID"].DisplayIndex = 12;
                    this.dgvPending.Columns["IsCartManuallyEntered"].DisplayIndex = 13;
                    this.dgvPending.Columns["Seq"].DisplayIndex = 14;

                    this.dgvPending.Columns["GrossWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["GrossWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["TareWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["TareWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["NetWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["NetWt"].DefaultCellStyle.Format = "#,#";
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column width.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnWidth()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["LinenType"].Width =
                      ((this.dgvPending.Width * 12) / 100);
                    this.dgvPending.Columns["Customer"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["CustomerDivision"].Width =
                      ((this.dgvPending.Width * 10) / 100);
                    this.dgvPending.Columns["chkSelectCart"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 15) / 100);
                    this.dgvPending.Columns["DateTimeProcessed"].Width =
                        ((this.dgvPending.Width * 22) / 100);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column text allignment.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void SetDataGridViewColumnTextAllignment()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    dgvPending.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["GrossWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["GrossWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["TareWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["TareWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["NetWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["NetWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["CartColor"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                    dgvPending.Columns["CartColor"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SetDataGridViewCellBackgroundColor()
        {
            foreach (DataGridViewRow row in this.dgvPending.Rows)
            {
                string colorVisual =
                    BL.Cart.GetRGBCartColor(
                    Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                if (!string.IsNullOrEmpty(colorVisual))
                {
                    row.Cells["CartColor"].Style.BackColor =
                        System.Drawing.ColorTranslator.FromHtml(
                        Classes.Common.ToHexColor(colorVisual));

                    System.Drawing.Color clrContras =
                        System.Drawing.ColorTranslator.
                        FromHtml(Classes.Common.ToHexColorContras(
                        Classes.Common.ToHexColor(colorVisual)));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras)
                        > 130 ? Color.White : Color.Black);

                    row.Cells["CartColor"].Style.ForeColor = foreColor;
                }

                if (!string.IsNullOrEmpty(Convert.ToString(
                    row.Cells["IsCartManuallyEntered"].Value)))
                {
                    if (Convert.ToBoolean(row.Cells["IsCartManuallyEntered"].Value))
                    {
                        string machID = BL.Cart.GetMachineReadableCartID(
                            Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                        if (!string.IsNullOrEmpty(machID))
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        }
                        else
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            try
            {
                this.SetDataGridViewColumnVisibility();
                this.SetDataGridViewColumnDisplayIndex();
                this.SetDataGridViewColumnWidth();
                this.SetDataGridViewColumnTextAllignment();
                this.SetDataGridViewCellBackgroundColor();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will add columns to datagridview when form loads
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By : Ravi K        Date : 23rd Apr 2013
        /// Mod Reason  : Added the IncomingSoilNumber column.
        /// </summary>
        private void AddColumnsToDataGridView()
        {
            this.dgvPending.Columns.Add("Seq", "Seq");
            this.dgvPending.Columns.Add("IncomingSoilNumber", "IncomingSoilNumber");
            this.dgvPending.Columns.Add("LinenTypeID", "TypeID");
            this.dgvPending.Columns.Add("LinenType", "Type");
            this.dgvPending.Columns.Add("Customer", "Customer");
            this.dgvPending.Columns.Add("CustomerID", "CustomerID");
            this.dgvPending.Columns.Add("CustomerDivision", "CustomerDivision");
            this.dgvPending.Columns.Add("HumanReadableCartID", "HumanReadableCartID");
            this.dgvPending.Columns.Add("CartColor", "CartColor");
            this.dgvPending.Columns.Add("CartColorVisual", "CartColorVisual");
            this.dgvPending.Columns.Add("GrossWt", "GrossWt");
            this.dgvPending.Columns.Add("TareWt", "TareWt");
            this.dgvPending.Columns.Add("NetWt", "NetWt");
            this.dgvPending.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
            this.dgvPending.Columns.Add("DateTimeProcessed", "DateTimeProcessed");
            this.dgvPending.Columns.Add("SeqSave", "SeqSave");
            this.dgvPending.Columns.Add("IsCartManuallyEntered", "IsCartManuallyEntered");
            this.dgvPending.Columns.Add("MachineReadableCartID", "MachineReadableCartID");
        }

        /// <summary>
        /// Function gets data from database and fills into datagridview
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            try
            {
                // Add columns to datagridview
                this.AddColumnsToDataGridView();

                // Get temp data for list if any
                List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                int rowCounter = 0;

                if ((objTemp != null) && (objTemp.Count > 0))
                {
                    //Declared the Temp Table in the Properties Region at the top of th Form to 
                    //refer in the rest of the program on 19th Apr 2013
                    dtTempNew = Classes.Common.ListToDataTable(objTemp);

                    // Filter data for single customer
                    DataView dvFilter = dtTempNew.DefaultView;

                    dvFilter.RowFilter = "CustomerID = " + this.customerID;

                    dtTempNew = dvFilter.ToTable();

                    int count = dtTempNew.Rows.Count;

                    // Fill data into grid.
                    foreach (DataRow dtRowTemp in dtTempNew.Rows)
                    {
                        this.dgvPending.Rows.Add();
                        this.dgvPending.Rows[rowCounter].Cells["chkSelectCart"].Value =
                            true;
                        this.dgvPending.Rows[rowCounter].Cells["Seq"].Value =
                            count;
                        this.dgvPending.Rows[rowCounter].Cells["LinenTypeID"].Value =
                            dtRowTemp["LinenTypeID"];

                        switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                        {
                            case 1:
                                this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                                    string.Empty;
                                //Convert.ToString(Enums.LinenTypeEnum.Regular);
                                break;

                            case 2:
                                this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                                    Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                                break;

                            case 3:
                                this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                                    Convert.ToString(Enums.LinenTypeEnum.Inventory);
                                break;
                            //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                            //confirmation to avoid Discards in the LinenType List.
                            //case 4:
                            //    this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                            //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                            //    break;

                            default:
                                this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                                    string.Empty;
                                break;
                        }

                        this.dgvPending.Rows[rowCounter].Cells["Customer"].Value =
                            dtRowTemp["Customer"];
                        this.dgvPending.Rows[rowCounter].Cells["CustomerID"].Value =
                            dtRowTemp["CustomerID"];
                        this.dgvPending.Rows[rowCounter].Cells["CustomerDivision"].Value =
                            dtRowTemp["CustomerDivision"];
                        this.dgvPending.Rows[rowCounter].Cells["HumanReadableCartID"].Value =
                            dtRowTemp["HumanReadableCartID"];
                        this.dgvPending.Rows[rowCounter].Cells["CartColor"].Value =
                            dtRowTemp["CartColor"];
                        this.dgvPending.Rows[rowCounter].Cells["GrossWt"].Value =
                            Convert.ToDecimal(dtRowTemp["GrossWt"]);
                        this.dgvPending.Rows[rowCounter].Cells["TareWt"].Value =
                            Convert.ToDecimal(dtRowTemp["TareWt"]);
                        this.dgvPending.Rows[rowCounter].Cells["NetWt"].Value =
                            Convert.ToDecimal(dtRowTemp["NetWt"]);
                        this.dgvPending.Rows[rowCounter].Cells["CustomerDivisionID"].Value =
                            dtRowTemp["CustomerDivisionID"];
                        this.dgvPending.Rows[rowCounter].Cells["DateTimeProcessed"].Value =
                            dtRowTemp["DateTimeProcessed"];
                        this.dgvPending.Rows[rowCounter].Cells["SeqSave"].Value =
                            dtRowTemp["Seq"];
                        this.dgvPending.Rows[rowCounter].Cells["MachineReadableCartID"].Value =
                            dtRowTemp["MachineReadableCartID"];
                        this.dgvPending.Rows[rowCounter].Cells["IsCartManuallyEntered"].Value =
                            dtRowTemp["IsCartManuallyEntered"];

                        count = count - 1;
                        rowCounter++;
                    }

                    // Set grid
                    this.SetGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function sets datagridview column visibility for mainfest most recent list.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetManifestListVisibility()
        {
            this.dgvRecentDMList.Columns["RowNumber"].Visible = false;
            this.dgvRecentDMList.Columns["DateTime"].Visible = false;
            this.dgvRecentDMList.Columns["DateTimeOrderBy"].Visible = false;
            this.dgvRecentDMList.Columns["Date"].Visible = false;
            this.dgvRecentDMList.Columns["Time"].Visible = false;
            this.dgvRecentDMList.Columns["AmPm"].Visible = false;
            this.dgvRecentDMList.Columns["DriverID"].Visible = false;
            this.dgvRecentDMList.Columns["CustomerID"].Visible = false;
            this.dgvRecentDMList.Columns["EntityKey"].Visible = false;
            this.dgvRecentDMList.Columns["EntityState"].Visible = false;
        }

        /// <summary>
        /// Function sets datagridview column width for mainfest most recent list.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetManifestListColumnWidth()
        {
            if (this.dgvRecentDMList.Rows.Count > 0)
            {
                this.dgvRecentDMList.Columns["DateTimeDisplay"].HeaderText = "DateTime";
                this.dgvRecentDMList.Columns["Driver"].HeaderText = "Driver";

                this.dgvRecentDMList.Columns["DateTimeDisplay"].Width =
                  ((this.dgvRecentDMList.Width * 35) / 100);
                this.dgvRecentDMList.Columns["Driver"].Width =
                  ((this.dgvRecentDMList.Width * 60) / 100);
            }
        }

        /// <summary>
        /// Function sets grid for mainfest most recent list.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetManifestList()
        {
            try
            {
                this.SetManifestListVisibility();
                this.SetManifestListColumnWidth();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function gets most recent delivery details from database
        /// and fills delivery list.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>


        /// <summary>
        /// Function sets PU information from DM list.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetPUInformation(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.incomingSoilNumber))
            {
                // If operation is create set info from DM list
                this.dgvRecentDMList_SelectionChanged(sender, e);
            }
            else
            {
                // If operation is edit set info from IS header table
                List<Entities.IncomingSoilHeader> objISHeader =
                    BL.IncomingSoil.IncomingSoilHeaderSelect(this.incomingSoilNumber);

                if ((objISHeader != null) && (objISHeader.Count > 0))
                {
                    this.dtpPickupDate.Value =
                       Convert.ToDateTime(objISHeader[0].DateTimeProcessed);
                    this.cboPickupTimeHrs.SelectedItem =
                        Convert.ToString(objISHeader[0].PickupDateTimeHrs);
                    this.cboPickupTimeMins.SelectedItem =
                        Convert.ToString(objISHeader[0].PickupDateTimeMins);
                    this.cboPickupTimeAmPm.SelectedItem =
                        Convert.ToString(objISHeader[0].PickupDateTimeAmPm);
                    this.cboWeighmaster.SelectedValue =
                        TenderCareInformationSystemForm.UserID;
                    this.cboDriver.SelectedValue =
                        Convert.ToInt32(objISHeader[0].DriverID);
                }
                else
                {
                    this.dgvRecentDMList_SelectionChanged(sender, e);
                }
            }
        }
        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad(object sender, EventArgs e)
        {
            try
            {
                // Get most recent 2 DMs and fill DM list.
                //Written by Ravi K on 21st Jun 2013 to reuse the functionality at different
                if (BL.IncomingSoil.FillManifestList(this.customerID) != null)
                {
                    this.dgvRecentDMList.DataSource = BL.IncomingSoil.FillManifestList(this.customerID);
                    this.SetManifestList();
                }
                //commented by Ravi K on 21st Jun 2013 as there is a need for reusing the same function
                //FillManifestList();

                // Get IS number and fill into textbox
                //if (string.IsNullOrEmpty(this.incomingSoilNumber))
                //{
                //    this.txtISNumber.Text =
                //        Convert.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber());
                //}
                //else
                //{
                //    this.txtISNumber.Text = this.incomingSoilNumber;
                //}

                // Fill comboboes programatically
                //BL.User.FillUserComboboxForWM(this.cboWeighmaster, true, Enums.SelectAllEnum.Select);
                //BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

                // Fill grid with carts pending for IS.
                this.FillGrid();

                // Set PU info
                this.SetPUInformation(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #region Commented
        //Commented by Ravi K on 3rd Aug 2013 as per the Seq. of steps
        //shifted to previous process screen
        /// <summary>
        /// Function will validate Pickup time.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        //private bool ValidatePUTime()
        //{
        //    bool validateFlag = true;

        //    try
        //    {
        //        if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
        //        {
        //            DateTime dtForHrsBefore = DateTime.Now.AddHours(-48);
        //            DateTime dtForHrsLater = DateTime.Now.AddHours(0);

        //            string dtBefore = dtForHrsBefore.ToString("MM/dd/yyyy H:mm");
        //            string dtAfter = dtForHrsLater.ToString("MM/dd/yyyy H:mm");

        //            string pickupHrs = this.cboPickupTimeHrs.Text.Trim();
        //            string pickupMins = this.cboPickupTimeMins.Text.Trim();
        //            string amPm = this.cboPickupTimeAmPm.Text.Trim();

        //            string dtPickupTime = string.Empty;

        //            // Generate pickup time
        //            if (!string.IsNullOrEmpty(pickupHrs))
        //            {
        //                dtPickupTime = Convert.ToString(
        //                    this.dtpPickupDate.Text + " " + this.cboPickupTimeHrs.Text.Trim() + ":");

        //                if (!string.IsNullOrEmpty(pickupMins))
        //                {
        //                    dtPickupTime = Convert.ToString(dtPickupTime +
        //                        this.cboPickupTimeMins.Text.Trim() + " ");
        //                }
        //                else
        //                {
        //                    dtPickupTime = Convert.ToString(dtPickupTime + "00 ");
        //                }

        //                if (!string.IsNullOrEmpty(amPm))
        //                {
        //                    dtPickupTime = Convert.ToString(dtPickupTime +
        //                        this.cboPickupTimeAmPm.Text.Trim());
        //                }
        //                else
        //                {
        //                    dtPickupTime = Convert.ToString(dtPickupTime + "AM");
        //                }
        //            }

        //            dtPickupTime = Convert.ToDateTime(dtPickupTime).ToString("MM/dd/yyyy H:mm");

        //            // Check time is greater than 48 hrs from past and not more than current time
        //            if (!((Convert.ToDateTime(dtBefore) <= Convert.ToDateTime(dtPickupTime))
        //               && (Convert.ToDateTime(dtPickupTime) <= Convert.ToDateTime(dtAfter))))
        //            {
        //                validateFlag = false;
        //            }
        //        }
        //        else
        //        {
        //            validateFlag = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }

        //    return validateFlag;
        //}

        /// <summary>
        /// Function validates pickup information entered 
        /// before reading RFID for first time.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        //private bool ValidatePUInfo()
        //{
        //    bool validateFlag = true;
        //    this.selectedCartCount = 0;

        //    try
        //    {
        //        if (validateFlag)
        //        {
        //            if (!this.ValidatePUTime())
        //            {
        //                Classes.Common.ShowMessage("Please select valid Pickup time.");
        //                this.dtpPickupDate.Focus();
        //                validateFlag = false;
        //            }
        //            //}

        //            //if (validateFlag)
        //            //{
        //            if (this.cboDriver.SelectedIndex == 0)
        //            {
        //                Classes.Common.ShowMessage("Please select driver.");
        //                this.cboDriver.Focus();
        //                validateFlag = false;
        //            }
        //            //}

        //            //if (validateFlag)
        //            //{
        //            if (this.cboWeighmaster.SelectedIndex == 0)
        //            {
        //                Classes.Common.ShowMessage("Please select weighmaster.");
        //                this.cboWeighmaster.Focus();
        //                validateFlag = false;
        //            }
        //            //}

        //            //if (validateFlag)
        //            //{
        //            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
        //            {
        //                if (dgvRow.Cells[0].Value != null)
        //                {
        //                    if (dgvRow.Cells[0].Value.ToString() == "True")
        //                    {
        //                        this.selectedCartCount = this.selectedCartCount + 1;
        //                    }
        //                }
        //            }

        //            if (this.selectedCartCount == 0)
        //            {
        //                Classes.Common.ShowMessage("Please select carts to process.");
        //                this.dgvPending.Focus();
        //                validateFlag = false;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }

        //    return validateFlag;
        //}
        #endregion Commented
        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            try
            {
                // Set values for IS header
                this.objIncomingSoilHeader = new Entities.IncomingSoilHeader();

                this.incomingSoilNumber = Convert.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber());
                this.objIncomingSoilHeader.IncomingSoilNumber = this.incomingSoilNumber;

                this.objIncomingSoilHeader.CustomerID = this.customerID;
                //Changed by Ravi K on 3rd Aug 2013, Passed the Parameter
                //value for Weighmaster and driver and PickupDateTime.
                if (Convert.ToInt32(this.weightmasterID) > 0)
                {
                    this.objIncomingSoilHeader.WeighmasterID =
                        Convert.ToInt32(this.weightmasterID);
                }
                else
                {
                    this.objIncomingSoilHeader.WeighmasterID =
                        TenderCareInformationSystemForm.UserID;
                }

                if (Convert.ToInt32(this.driverID) > 0)
                {
                    this.objIncomingSoilHeader.DriverID = this.driverID;
                }
                else
                {
                    this.objIncomingSoilHeader.DriverID =
                        TenderCareInformationSystemForm.UserID;
                }
                this.objIncomingSoilHeader.DateTimeProcessed = DateTime.Now;
                this.objIncomingSoilHeader.PickupDateTime = this.PickUpDate;

                if (!string.IsNullOrEmpty(this.pickupTimeHrs.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs =
                        this.pickupTimeHrs.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs = "1";
                }

                if (!string.IsNullOrEmpty(this.pickupTimeMins.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins =
                        this.pickupTimeMins.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins = "1";
                }
                //Changed  by Ravi K on 3rd Sep 2013
                this.objIncomingSoilHeader.PickupDateTimeAmPm = " ";
                //this.cboPickupTimeAmPm.Text.Trim();
                this.objIncomingSoilHeader.CartsLeftBehind =
                    Convert.ToInt32(this.txtCartsLeftBehind.Text.Trim());
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function inserts data into database.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By : Ravi K        Date : 19th Apr 2013
        /// Remarks     : Implemented New functionality by Commnenting 
        ///               the old code as Richard wanted to generate a 
        ///               new Pickup Number for each Division.
        /// Mod Reason  :
        /// </summary>
        private void PerformInsert()
        {
            try
            {
                if (this.operation == Enums.OperationEnum.Create)
                {

                    if (!this.CheckRecordIsSaved())
                    {

                        if ((dtTempNew != null) && (dtTempNew.Rows.Count > 0))
                        {
                            DataRow[] drRooms = dtTempNew.Select("CustomerDivisionID = 1");
                            DataRow[] drFAndB = dtTempNew.Select("CustomerDivisionID = 2");
                            DataRow[] drSpa = dtTempNew.Select("CustomerDivisionID = 3");
                            int rowCounter = 0;

                            if (drRooms.Length > 0)
                            {
                                this.SetValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoil = new BL.IncomingSoil();
                                objBLIncomingSoil.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);

                                foreach (DataRow dtRoomsRow in drRooms)
                                {

                                    dgvPending.Rows[rowCounter].Cells["IncomingSoilNumber"].Value = this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    Convert.ToString(dtRoomsRow["LinenTypeID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            Convert.ToInt32(dtRoomsRow["LinenTypeID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(dtRoomsRow["CustomerDivisionID"].ToString());
                                    this.customerDivisionID = Convert.ToInt32(dtRoomsRow["CustomerDivisionID"].ToString());

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["HumanReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(dtRoomsRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["MachineReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            Convert.ToString(dtRoomsRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["CartColor"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            Convert.ToString(dtRoomsRow["CartColor"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtRoomsRow["GrossWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(dtRoomsRow["GrossWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtRoomsRow["TareWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(dtRoomsRow["TareWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtRoomsRow["NetWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(dtRoomsRow["NetWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.NetWeight = 0;
                                    }

                                    this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["IsCartManuallyEntered"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered =
                                            Convert.ToBoolean(dtRoomsRow["IsCartManuallyEntered"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }

                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["MachineReadableCartID"].ToString())))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            Convert.ToString(dtRoomsRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtRoomsRow["HumanReadableCartID"].ToString())))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(dtRoomsRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.PickUpDate;//this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.pickupTimeHrs.Trim();
                                    objCartLocation.TimeMins = this.pickupTimeMins.Trim();
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.IncomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = this.weightmasterID;
                                    objCartLocation.DriverID = this.driverID;

                                    BL.CartLocation.CartLocationInsert(objCartLocation,
                                        Convert.ToString(Classes.Common.SplitString(
                                        Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                                    // Update current cart location
                                    Entities.Cart objCart = new Entities.Cart();
                                    BL.Cart.CartCurrentLocationUpdate(
                                        Convert.ToInt32(dtRoomsRow["HumanReadableCartID"].ToString()), 1, 0);

                                    // Update OC delete flag
                                    BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                                        , this.customerDivisionID
                                        , Convert.ToInt32(dtRoomsRow["HumanReadableCartID"].ToString()), true);

                                    // Entry in event log
                                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                                        Convert.ToString(dtRoomsRow["HumanReadableCartID"].ToString()), ""
                                        , "Incoming Soil Number - " + this.txtISNumber.Text.Trim()
                                        , "Date - " + this.dtpPickupDate.Value
                                        , "Customer - " + this.customerID
                                        , "Division - " + this.customerDivisionID
                                        , "Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":"
                                        + this.cboPickupTimeMins.Text.Trim() + " "
                                        + this.cboPickupTimeAmPm.Text.Trim()
                                        , "Weighmaster - " + this.cboWeighmaster.SelectedValue
                                        , "Driver - " + this.cboDriver.SelectedValue
                                        , "Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim()
                                        , string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty);

                                    rowCounter = rowCounter + 1;
                                }

                            }

                            if (drFAndB.Length > 0)
                            {
                                this.SetValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoilFAndB = new BL.IncomingSoil();
                                objBLIncomingSoilFAndB.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);

                                foreach (DataRow dtFAndBRow in drFAndB)
                                {
                                    dgvPending.Rows[rowCounter].Cells["IncomingSoilNumber"].Value = this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    Convert.ToString(dtFAndBRow["LinenTypeID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            Convert.ToInt32(dtFAndBRow["LinenTypeID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(dtFAndBRow["CustomerDivisionID"].ToString());
                                    this.customerDivisionID = Convert.ToInt32(dtFAndBRow["CustomerDivisionID"].ToString());

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["HumanReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(dtFAndBRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["MachineReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            Convert.ToString(dtFAndBRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["CartColor"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            Convert.ToString(dtFAndBRow["CartColor"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtFAndBRow["GrossWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(dtFAndBRow["GrossWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtFAndBRow["TareWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(dtFAndBRow["TareWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtFAndBRow["NetWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(dtFAndBRow["NetWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.NetWeight = 0;
                                    }

                                    this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["IsCartManuallyEntered"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered =
                                            Convert.ToBoolean(dtFAndBRow["IsCartManuallyEntered"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }

                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["MachineReadableCartID"].ToString())))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            Convert.ToString(dtFAndBRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtFAndBRow["HumanReadableCartID"].ToString())))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(dtFAndBRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.PickUpDate;//this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.pickupTimeHrs.Trim();
                                    objCartLocation.TimeMins = this.pickupTimeMins.Trim();
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.incomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = this.weightmasterID;
                                    objCartLocation.DriverID = this.driverID;

                                    BL.CartLocation.CartLocationInsert(objCartLocation,
                                        Convert.ToString(Classes.Common.SplitString(
                                        Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                                    // Update current cart location
                                    Entities.Cart objCart = new Entities.Cart();
                                    BL.Cart.CartCurrentLocationUpdate(
                                        Convert.ToInt32(dtFAndBRow["HumanReadableCartID"].ToString()), 1, 0);

                                    // Update OC delete flag
                                    BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                                        , this.customerDivisionID
                                        , Convert.ToInt32(dtFAndBRow["HumanReadableCartID"].ToString()), true);

                                    // Entry in event log
                                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                                        Convert.ToString(dtFAndBRow["HumanReadableCartID"].ToString()), ""
                                        , "Incoming Soil Number - " + this.txtISNumber.Text.Trim()
                                        , "Date - " + this.dtpPickupDate.Value
                                        , "Customer - " + this.customerID
                                        , "Division - " + this.customerDivisionID
                                        , "Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":"
                                        + this.cboPickupTimeMins.Text.Trim() + " "
                                        + this.cboPickupTimeAmPm.Text.Trim()
                                        , "Weighmaster - " + this.cboWeighmaster.SelectedValue
                                        , "Driver - " + this.cboDriver.SelectedValue
                                        , "Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim()
                                        , string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty);

                                    rowCounter = rowCounter + 1;
                                }
                            }

                            if (drSpa.Length > 0)
                            {
                                this.SetValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoilSpa = new BL.IncomingSoil();
                                objBLIncomingSoilSpa.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);

                                foreach (DataRow dtSpaRow in drSpa)
                                {
                                    dgvPending.Rows[rowCounter].Cells["IncomingSoilNumber"].Value = this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    Convert.ToString(dtSpaRow["LinenTypeID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            Convert.ToInt32(dtSpaRow["LinenTypeID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(dtSpaRow["CustomerDivisionID"].ToString());
                                    this.customerDivisionID = Convert.ToInt32(dtSpaRow["CustomerDivisionID"].ToString());

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["HumanReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(dtSpaRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["MachineReadableCartID"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            Convert.ToString(dtSpaRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["CartColor"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            Convert.ToString(dtSpaRow["CartColor"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtSpaRow["GrossWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(dtSpaRow["GrossWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtSpaRow["TareWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(dtSpaRow["TareWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtSpaRow["NetWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(dtSpaRow["NetWt"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.NetWeight = 0;
                                    }

                                    this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["IsCartManuallyEntered"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered =
                                            Convert.ToBoolean(dtSpaRow["IsCartManuallyEntered"].ToString());
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }

                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["MachineReadableCartID"].ToString())))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            Convert.ToString(dtSpaRow["MachineReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(dtSpaRow["HumanReadableCartID"].ToString())))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(dtSpaRow["HumanReadableCartID"].ToString());
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.PickUpDate;//this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.pickupTimeHrs.Trim();
                                    objCartLocation.TimeMins = this.pickupTimeMins.Trim();
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.incomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = this.weightmasterID;
                                    objCartLocation.DriverID = this.driverID;

                                    BL.CartLocation.CartLocationInsert(objCartLocation,
                                        Convert.ToString(Classes.Common.SplitString(
                                        Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                                    // Update current cart location
                                    Entities.Cart objCart = new Entities.Cart();
                                    BL.Cart.CartCurrentLocationUpdate(
                                        Convert.ToInt32(dtSpaRow["HumanReadableCartID"].ToString()), 1, 0);

                                    // Update OC delete flag
                                    BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                                        , this.customerDivisionID
                                        , Convert.ToInt32(dtSpaRow["HumanReadableCartID"].ToString()), true);

                                    // Entry in event log
                                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                                        Convert.ToString(dtSpaRow["HumanReadableCartID"].ToString()), ""
                                        , "Incoming Soil Number - " + this.txtISNumber.Text.Trim()
                                        , "Date - " + this.dtpPickupDate.Value
                                        , "Customer - " + this.customerID
                                        , "Division - " + this.customerDivisionID
                                        , "Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":"
                                        + this.cboPickupTimeMins.Text.Trim() + " "
                                        + this.cboPickupTimeAmPm.Text.Trim()
                                        , "Weighmaster - " + this.cboWeighmaster.SelectedValue
                                        , "Driver - " + this.cboDriver.SelectedValue
                                        , "Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim()
                                        , string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                                        , string.Empty, string.Empty, string.Empty);

                                    rowCounter = rowCounter + 1;
                                }
                            }
                        }
                    }
                }
                #region Commented
                //this.SetValues();

                // Entery in Incoming Soil.
                //BL.IncomingSoil objBLIncomingSoil = new BL.IncomingSoil();
                //objBLIncomingSoil.IncomingSoilHeaderInsert(
                //    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);
                //}
                //}

                //foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                //{
                //    if (dgvRow.Cells[0].Value != null)
                //    {
                //        //DataRow[] drRooms = .Select("CustomerDivisionID = 1");
                //        //DataRow[] drFAndB = dtSave.Select("CustomerDivisionID = 2");
                //        //DataRow[] drSpa = dtSave.Select("CustomerDivisionID = 3");

                //        if (dgvRow.Cells[0].Value.ToString() == "True")
                //        {
                //            this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                //            this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["LinenTypeID"].Value)))
                //            {
                //                this.objIncomingSoilDetail.LinenTypeID =
                //                    Convert.ToInt32(dgvRow.Cells["LinenTypeID"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.LinenTypeID = 0;
                //            }

                //            this.objIncomingSoilDetail.CustomerDivisionID =
                //                Convert.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value);

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value)))
                //            {
                //                this.objIncomingSoilDetail.HumanReadableCartID =
                //                    Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.HumanReadableCartID = 0;
                //            }

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value)))
                //            {
                //                this.objIncomingSoilDetail.MachineReadableCartID =
                //                    Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                //            }

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["CartColor"].Value)))
                //            {
                //                this.objIncomingSoilDetail.CartColor =
                //                    Convert.ToString(dgvRow.Cells["CartColor"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.CartColor = string.Empty;
                //            }

                //            if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["GrossWt"].Value)))
                //            {
                //                this.objIncomingSoilDetail.GrossWeight =
                //                    Convert.ToInt32(dgvRow.Cells["GrossWt"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.GrossWeight = 0;
                //            }

                //            if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["TareWt"].Value)))
                //            {
                //                this.objIncomingSoilDetail.TareWeight =
                //                    Convert.ToInt32(dgvRow.Cells["TareWt"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.TareWeight = 0;
                //            }

                //            if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWt"].Value)))
                //            {
                //                this.objIncomingSoilDetail.NetWeight =
                //                    Convert.ToInt32(dgvRow.Cells["NetWt"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.NetWeight = 0;
                //            }

                //            this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["IsCartManuallyEntered"].Value)))
                //            {
                //                this.objIncomingSoilDetail.IsCartManualyEntered =
                //                    Convert.ToBoolean(dgvRow.Cells["IsCartManuallyEntered"].Value);
                //            }
                //            else
                //            {
                //                this.objIncomingSoilDetail.IsCartManualyEntered = false;
                //            }

                //            BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                //            objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                //                this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                //            // Set values and Insert record into cart location
                //            Entities.CartLocation objCartLocation = new Entities.CartLocation();

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value)))
                //            {
                //                objCartLocation.MachineRedableCartID =
                //                    Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value);
                //            }
                //            else
                //            {
                //                objCartLocation.MachineRedableCartID = string.Empty;
                //            }

                //            if (!string.IsNullOrEmpty(
                //                Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value)))
                //            {
                //                objCartLocation.HumanRedableCartID =
                //                    Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                //            }
                //            else
                //            {
                //                objCartLocation.HumanRedableCartID = 0;
                //            }

                //            objCartLocation.Location = 1;
                //            objCartLocation.CustomerIDTo = this.customerID;
                //            objCartLocation.Date = this.dtpPickupDate.Value;
                //            objCartLocation.TimeHrs = this.cboPickupTimeHrs.Text.Trim();
                //            objCartLocation.TimeMins = this.cboPickupTimeMins.Text.Trim();
                //            objCartLocation.TimeAmPm = this.cboPickupTimeAmPm.Text.Trim();

                //            objCartLocation.TransferID = this.txtISNumber.Text.Trim();
                //            objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                //            objCartLocation.WeighmasterID = this.weightmasterID;
                //            objCartLocation.DriverID = this.driverID;

                //            BL.CartLocation.CartLocationInsert(objCartLocation,
                //                Convert.ToString(Classes.Common.SplitString(
                //                Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                //            // Update current cart location
                //            Entities.Cart objCart = new Entities.Cart();
                //            BL.Cart.CartCurrentLocationUpdate(
                //                Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), 1, 0);

                //            // Update OC delete flag
                //            BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                //                , this.customerDivisionID
                //                , Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), true);

                //            // Entry in event log
                //            BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                //                Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value), ""
                //                , "Incoming Soil Number - " + this.txtISNumber.Text.Trim()
                //                , "Date - " + this.dtpPickupDate.Value
                //                , "Customer - " + this.customerID
                //                , "Division - " + this.customerDivisionID
                //                , "Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":"
                //                + this.cboPickupTimeMins.Text.Trim() + " "
                //                + this.cboPickupTimeAmPm.Text.Trim()
                //                , "Weighmaster - " + this.cboWeighmaster.SelectedValue
                //                , "Driver - " + this.cboDriver.SelectedValue
                //                , "Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim()
                //                , string.Empty, string.Empty, string.Empty, string.Empty
                //                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                //                , string.Empty, string.Empty, string.Empty);
                //        }
                //    }
                //}
                #endregion Commented
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will insert data into database,
        /// and delete selected carts from database temp table.
        /// after inserting data into database it wil restart application.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void ProcessSoilIn()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.PerformInsert();

                    // After completeing soil in, delete records from temp table.
                    foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                    {
                        if (dgvRow.Cells[0].Value != null)
                        {
                            if (dgvRow.Cells[0].Value.ToString() == "True")
                            {
                                BL.IncomingSoil.IncomingSoilTempDeleteCustomerDiv(
                                    this.customerID, Convert.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value),
                                    Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value));
                            }
                        }
                    }
                }
                else
                {
                    Classes.Common.ShowMessage("No pending carts for soil in.");
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will validate form input and insert data into database
        /// after inserting data into database it wil restart application.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By : Ravi K        Date : 17th Mar 2013
        /// Mod Reason  : Added Report Printing and Email functionality
        /// Modified By : Ravi K        Date : 11th July 2013
        /// Mod Reason  : Commented the restart Confirmation after
        ///               finalizing the cart in Soil In Complete form
        /// </summary>
        private void OnSoilInComplete()
        {
            try
            {
                this.ProcessSoilIn();

                this.OnPrintClick();

                foreach (System.Diagnostics.Process p
                    in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                {
                    try
                    {
                        p.Kill();
                    }
                    catch (Win32Exception winException)
                    {
                        Console.WriteLine(winException);
                        // process was terminating or can't be terminated - deal with it
                    }
                    catch (InvalidOperationException invalidException)
                    {
                        Console.WriteLine(invalidException);
                        // process has already exited - might be able to let this one go
                    }
                }

                Application.Restart();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will set values for date, time and driver 
        /// after selecting record from datagridview.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformRecentDMListSelectionChanged()
        {
            try
            {
                if (this.dgvRecentDMList.Rows.Count > 0)
                {
                    if (this.dgvRecentDMList.SelectedRows.Count > 0)
                    {
                        //this.PickUpDate = Convert.ToDateTime(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["Date"].Value);
                        //this.pickupTimeHrs = Convert.ToString(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["DateTimeDisplay"].Value).
                        //    Substring(11, 2);
                        //this.PickUpTimeMins = Convert.ToString(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["DateTimeDisplay"].Value).
                        //    Substring(14, 2);
                        //this.dtpPickupDate.Value =
                        //    Convert.ToDateTime(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["Date"].Value);

                        //this.cboPickupTimeHrs.SelectedItem =
                        //    Convert.ToString(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["DateTimeDisplay"].Value).
                        //    Substring(11, 2);
                        //this.cboPickupTimeMins.SelectedItem =
                        //Convert.ToString(
                        //this.dgvRecentDMList.SelectedRows[0].Cells["DateTimeDisplay"].Value).
                        //Substring(14, 2);
                        //this.cboPickupTimeAmPm.SelectedItem =
                        //    Convert.ToString(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["AmPm"].Value);
                        //this.cboWeighmaster.SelectedValue =
                        //    TenderCareInformationSystemForm.UserID;
                        //this.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue);
                        //this.cboDriver.SelectedValue =
                        //    Convert.ToInt32(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["DriverID"].Value);
                        //this.driverID = Convert.ToInt32(
                        //    this.dgvRecentDMList.SelectedRows[0].Cells["DriverID"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will commit the changes made to datagridview checkbox
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="e">This will require to check the rowindex</param>
        private void PerformCellClick(DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        DataGridViewCheckBoxCell chkBox =
                            (DataGridViewCheckBoxCell)this.dgvPending.CurrentCell;
                        chkBox.TrueValue = true;
                        DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
                        this.dgvPending.CommitEdit(context);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will set value for driver once the selection is committed.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformDriverSelectionChangeCommit()
        {
            try
            {
                if (this.cboDriver.Items.Count > 0)
                {
                    this.driverID = Convert.ToInt32(this.cboDriver.SelectedValue);
                }
                else
                {
                    this.driverID = TenderCareInformationSystemForm.UserID;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will set value for weighmaster once the selection is committed.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformWeighmasterSelectionChangeCommit()
        {
            try
            {
                if (this.cboWeighmaster.Items.Count > 0)
                {
                    this.weightmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue);
                }
                else
                {
                    this.weightmasterID = TenderCareInformationSystemForm.UserID;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function gets final datatable for printing and calls report view 
        /// and sends datatables and parameters to it
        /// Created By  : Ravi K.    Date : 07th Mar 2013
        /// Reason  : To Validate the Date and Print the Report
        /// </summary>
        private void OnPrintClick()
        {
            if (this.dgvPending.Rows.Count > 0)
            {
                // Check record is saved,
                // if yes then allow to print else ask user to save it before printing
                if (this.CheckRecordIsSaved())
                {
                    this.OpenISReportForm();
                }
                else
                {
                    Common.ShowMessage("Please select carts to be manifested.");
                    return;
                }
            }
            else
            {
                Common.ShowMessage("Please select carts to be manifested.");
                return;
            }
        }

        /// <summary>
        /// Function checks whether the record is saved into database        
        /// Created By  : Ravi K.    Date : 07th Mar 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckRecordIsSaved()
        {
            return BL.IncomingSoil.CheckIncomingSoilNumberExists(this.IncomingSoilNumber.Trim());
        }

        /// <summary>
        /// Written By: Ravi K      Date: 21st Apr 2013
        /// Remarks: to Fetch the Incoming Soil Numbers
        ///          for retrieving data for the respective incomign Soil Numbers.
        /// </summary>
        /// <returns></returns>
        private string GetIncomingSoilNumbers()
        {
            string incomingSoilIds = string.Empty;

            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
            {
                bool nowChecked = (bool)(dgvRow.Cells[0].Value);

                if (nowChecked)
                {
                    if (string.IsNullOrEmpty(incomingSoilIds))
                    {
                        incomingSoilIds = VC.ToString(dgvRow.Cells["IncomingSoilNumber"].Value);
                    }
                    else
                    {
                        incomingSoilIds = incomingSoilIds + "," + VC.ToString(dgvRow.Cells["IncomingSoilNumber"].Value);
                    }
                }
            }

            return incomingSoilIds;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 09th Mar 2013
        /// Remarks: to display the DivisionId in the Incoming Soil Report Form
        ///          When there are multiple divisions for a Customer.
        /// Created By: Ravi K      Date: 25th Apr 2013
        /// Remarks: To generate the Report from the Incoming Soil Display Form to print to the 
        ///          ReportViewer and then print thru the printer
        /// </summary>
        public void OpenISReportForm()
        {
            try
            {
                string incomingSoilIDs = string.Empty;
                //Added By Ravi to Display the Report when the user wants to print the Report once again after saving, printing and emailing

                if (Operation != OperationEnum.Print)
                {
                    incomingSoilIDs = this.GetIncomingSoilNumbers();
                }
                else
                {
                    incomingSoilIDs = this.IncomingSoilNumber;
                }

                this.dtIncomingSoil = BL.IncomingSoil.ISSingleRecordReportData(incomingSoilIDs);

                this.dtIncomingSoil.Columns.Add("TruckNumber");
                string colorvisual = string.Empty;
                foreach (DataRow dtRow in this.dtIncomingSoil.Rows)
                {
                    string color = dtRow["color"].ToString();
                    if (color == "")
                    {
                        colorvisual = "Black";
                        dtRow["Color"] = "White";
                        dtRow["MachineReadableCartId"] = "#FFFFFF";
                    }
                    else
                    {
                        colorvisual = getColorVisual(color);
                        var colorValues = colorvisual.Split(',');
                        Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                        string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                        dtRow["MachineReadableCartId"] = "#" + hex;
                    }

                    string truckNumber = getTruckNumberFromIncomingSoilNumber(dtRow["IncomingSoilNumber"].ToString());
                    dtRow["TruckNumber"] = truckNumber;
                }

                if ((this.dtIncomingSoil != null) &&
                    (this.dtIncomingSoil.Rows.Count > 0))
                {
                    //Below Code Written By Ravi K to split and display the Driver name and WeighMaster Name in short Form
                    //as requested by Richard on 11th Mar 2013
                    string DriverName = string.Empty;
                    string WeighMasterName = string.Empty;

                    int incomingSoilRowCount = 0;
                    foreach (DataRow dr in dtIncomingSoil.Rows)
                    {
                        string[] splitDriver = dtIncomingSoil.Rows[incomingSoilRowCount]["DriverName"].ToString().Split(' ');

                        if (splitDriver.Length == 1)
                        {
                            DriverName = splitDriver[0];
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(splitDriver[1]))
                            {
                                DriverName = splitDriver[0] + " " + splitDriver[1].Substring(0, 1) + ".";
                            }
                            else
                            {
                                DriverName = splitDriver[0] + " " + splitDriver[2].Substring(0, 1) + ".";
                            }
                        }
                        dtIncomingSoil.Rows[incomingSoilRowCount]["DriverName"] = DriverName;
                        dtIncomingSoil.AcceptChanges();

                        string[] splitWeighMaster = dtIncomingSoil.Rows[incomingSoilRowCount]["WeighmasterName"].ToString().Split(' ');

                        if (splitWeighMaster.Length == 1)
                        {
                            WeighMasterName = splitWeighMaster[0];
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(splitWeighMaster[1]))
                            {
                                WeighMasterName = splitWeighMaster[0] + " " + splitWeighMaster[1].Substring(0, 1) + ".";
                            }
                            else
                            {
                                WeighMasterName = splitWeighMaster[0] + " " + splitWeighMaster[2].Substring(0, 1) + ".";
                            }
                        }
                        dtIncomingSoil.Rows[incomingSoilRowCount]["WeighMasterName"] = WeighMasterName;
                        dtIncomingSoil.AcceptChanges();

                        string ConverttoHours = dtIncomingSoil.Rows[incomingSoilRowCount]["PickupDate"].ToString() + " " + dtIncomingSoil.Rows[0]["PickupTime"].ToString();
                        dtIncomingSoil.Rows[incomingSoilRowCount]["PickupTime"] = Common.ConvertHours(ConverttoHours);

                        string ProcessedTimeToMilitary = dtIncomingSoil.Rows[incomingSoilRowCount]["DateTimeProcessed"].ToString();
                        dtIncomingSoil.Rows[incomingSoilRowCount]["DateTimeProcessed"] = Common.ConvertToMilitaryFull(ProcessedTimeToMilitary);

                        dtIncomingSoil.AcceptChanges();

                        if (!string.IsNullOrEmpty(dtIncomingSoil.Rows[incomingSoilRowCount]["DeliverToName"].ToString()))
                        {
                            this.CustomerName = dtIncomingSoil.Rows[incomingSoilRowCount]["DeliverToName"].ToString();
                        }
                        else
                        {
                            this.CustomerName = "";
                        }
                        incomingSoilRowCount++;
                    }

                    this.dsIncomingSoil = new System.Data.DataSet();
                    this.dsIncomingSoil.Tables.Add(this.dtIncomingSoil);

                    this.OpenReportViewer(this.dtIncomingSoil);
                }
                else
                {
                    this.DisplayMessage();
                }

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        internal static string getColorVisual(string color)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CartColorSelectSingleByName", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Color", SqlDbType.VarChar).Value = color;
                //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                colorvisual = dt.Rows[0]["ColorVisual"].ToString();
            }
            else
            {
                colorvisual = "255,255,255";
            }


            return colorvisual;
        }

        internal static string getTruckNumberFromIncomingSoilNumber(string incomingSoilNumber)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetTruckNumberFromIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    colorvisual = dt.Rows[0]["TruckNumber"].ToString();
                }
                else
                {
                    colorvisual = "";
                }


                return colorvisual;                
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        /// Function opens report viewer and displays report into it
        /// Created By  : Ravi K.    Date : 17th Mar 2013
        /// Modified By : Ravi K        Date: 17th Apr 2013
        /// Remarks     : Added Variables for Division Wise Cart Count and the Pcikup Time
        ///               to display in the Subject Line for IL PickUp Report
        ///               to make it consistent with that of the DM Report
        /// Modified By : Ravi k.       Date : 09th Mar 2013
        /// Mod Reason  : Added the functionality to find the divisions involved in each Pickup.
        /// Modified By : Ravi k.       Date : 18th Apr 2013
        /// Mod Reason  : Added the variables and and formatting functionalities for 
        ///               dispalying the Title for the Report viewer for each division while 
        ///               generating DM. The title is supposed to be in the Format of the Email 
        ///               subject Line.
        /// </summary>        
        private void OpenReportViewer(DataTable dtIncomingsoil)
        {
            try
            {
                if ((dtIncomingsoil.Rows.Count > 0) || (dtIncomingsoil != null))
                {
                    //Written By Ravi K Dated 09th Mar 2013 for getting the Multiple Divisions
                    combinedDivs = this.GetDivs(dtIncomingsoil);

                    DataTable dtPickupReportData = dtIncomingsoil;
                    DataView dvDivsNotIn = dtPickupReportData.DefaultView;
                    DataTable dtDivsNotIn = dvDivsNotIn.ToTable();

                    DataView dvRoomFilter = dtDivsNotIn.DefaultView;
                    dvRoomFilter.RowFilter = "CustomerDivisionID = 1";
                    DataTable dtRooms = dvRoomFilter.ToTable();

                    DataView dvFAndBFilter = dtDivsNotIn.DefaultView;
                    dvFAndBFilter.RowFilter = "CustomerDivisionID = 2";
                    DataTable dtFAndB = dvFAndBFilter.ToTable();

                    DataView dvSpaFilter = dtDivsNotIn.DefaultView;
                    dvSpaFilter.RowFilter = "CustomerDivisionID = 3";
                    DataTable dtSpa = dvSpaFilter.ToTable();

                    if (dtRooms.Rows.Count > 0)
                    {
                        ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                        // Add datatables in dataset
                        DataSet dsPickupReport = new DataSet();
                        dsPickupReport.Tables.Add(dtRooms);

                        DataView view = new DataView(dtRooms);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        foreach (DataRow dtRow in dtRooms.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if (dtRow["CustomerDivisionID"].ToString() == "1")
                                {
                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);
                        }
                        objReportViewerForm.DsReportData = dsPickupReport;

                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);
                        this.PickUpTime = Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString());
                        this.IncomingSoilNumber = dtRooms.Rows[0]["IncomingsoilNumber"].ToString();

                        //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form


                        if (Operation != OperationEnum.Print)
                        {
                            this.PickUpDate = this.pickupDate;
                        }
                        else
                        {
                            this.PickUpDate = Convert.ToDateTime(dtRooms.Rows[0]["PickupDate"].ToString());
                        }


                        if (dtRooms.Rows[0]["PickupTime"].ToString().Length == 4)
                        {
                            this.PickUpTime = "0" + Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString());
                        }
                        else
                        {
                            this.PickUpTime = Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString());
                        }

                        //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######
                        if (this.IncomingSoilNumber.Contains(" "))
                        {
                            this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                        }

                        objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                        objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                        this.DivisionName + " " + this.PickUpTime
                                        + " " + this.PickUpDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                        objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;

                        //added by Umesh on 01/11/2022 for code
                        objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRooms.Rows[0]["CustomerId"].ToString()));
                        objReportViewerForm.CustomerID = Convert.ToInt32(dtRooms.Rows[0]["CustomerId"].ToString());
                        objReportViewerForm.DivisionID = this.customerDivisionID;
                        objReportViewerForm.WeighmasterID = this.weightmasterID;
                        objReportViewerForm.DriverID = this.driverID;
                        objReportViewerForm.CustomerName = this.CustomerName;
                        objReportViewerForm.PickUpDate = this.PickUpDate;
                        objReportViewerForm.PickUpTime = this.PickUpTime;
                        objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtRooms.Rows[0]["PickupDateTime"].ToString());
                        objReportViewerForm.LoadedCarts = loadedCount;
                        objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                        //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                        objReportViewerForm.Show();
                        //objReportViewerForm.Hide();
                        objReportViewerForm.createPDFandSendEmail();
                        //objReportViewerForm.Close();
                    }

                    if (dtFAndB.Rows.Count > 0)
                    {
                        ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                        // Add datatables in dataset
                        DataSet dsPickupReport = new DataSet();
                        dsPickupReport.Tables.Add(dtFAndB);

                        DataView view = new DataView(dtFAndB);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        foreach (DataRow dtRow in dtFAndB.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if (dtRow["CustomerDivisionID"].ToString() == "2")
                                {
                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);
                        }
                        objReportViewerForm.DsReportData = dsPickupReport;

                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);
                        this.PickUpTime = Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                        this.IncomingSoilNumber = dtFAndB.Rows[0]["IncomingsoilNumber"].ToString();

                        //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form

                        if (Operation != OperationEnum.Print)
                        {
                            this.PickUpDate = this.pickupDate;
                        }
                        else
                        {
                            this.PickUpDate = Convert.ToDateTime(dtFAndB.Rows[0]["PickupDate"].ToString());
                        }

                        if (dtFAndB.Rows[0]["PickupTime"].ToString().Length == 4)
                        {
                            this.PickUpTime = "0" + Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                        }
                        else
                        {
                            this.PickUpTime = Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                        }

                        //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######
                        if (this.IncomingSoilNumber.Contains(" "))
                        {
                            this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                        }
                        objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                        objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                        this.DivisionName + " " + this.PickUpTime
                                        + " " + this.PickUpDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                        //Added by Umesh on 01/11/2022 for code
                        objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtFAndB.Rows[0]["CustomerId"].ToString()));
                        objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                        objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;
                        objReportViewerForm.CustomerID = Convert.ToInt32(dtFAndB.Rows[0]["CustomerId"].ToString());
                        objReportViewerForm.DivisionID = this.customerDivisionID;
                        objReportViewerForm.WeighmasterID = this.weightmasterID;
                        objReportViewerForm.DriverID = this.driverID;
                        objReportViewerForm.CustomerName = this.CustomerName;
                        objReportViewerForm.PickUpDate = this.PickUpDate;
                        objReportViewerForm.PickUpTime = this.PickUpTime;
                        objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtFAndB.Rows[0]["PickupDateTime"].ToString());
                        objReportViewerForm.LoadedCarts = loadedCount;
                        objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                        //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                        objReportViewerForm.Show();
                        //objReportViewerForm.Hide();
                        objReportViewerForm.createPDFandSendEmail();
                        //objReportViewerForm.Close();
                    }

                    if (dtSpa.Rows.Count > 0)
                    {
                        ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                        // Add datatables in dataset
                        DataSet dsPickupReport = new DataSet();
                        dsPickupReport.Tables.Add(dtSpa);

                        DataView view = new DataView(dtSpa);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        //int emptyCount = 0;
                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        foreach (DataRow dtRow in dtSpa.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if (dtRow["CustomerDivisionID"].ToString() == "3")
                                {
                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);
                        }
                        objReportViewerForm.DsReportData = dsPickupReport;

                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);

                        if (dtSpa.Rows[0]["PickupTime"].ToString().Length == 4)
                        {
                            this.PickUpTime = "0" + Common.ConvertHours(dtSpa.Rows[0]["PickupTime"].ToString());
                        }
                        else
                        {
                            this.PickUpTime = Common.ConvertHours(dtSpa.Rows[0]["PickupTime"].ToString());
                        }

                        this.IncomingSoilNumber = dtSpa.Rows[0]["IncomingsoilNumber"].ToString();

                        //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form

                        if (Operation != OperationEnum.Print)
                        {
                            this.PickUpDate = this.pickupDate;
                        }
                        else
                        {
                            this.PickUpDate = Convert.ToDateTime(dtSpa.Rows[0]["PickupDate"].ToString());
                        }

                        //Added by Ravi K on 24th Apr
                        //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######

                        if (this.IncomingSoilNumber.Contains(" "))
                        {
                            this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                        }
                        objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                        objReportViewerForm.Text = objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                        this.DivisionName + " " + this.PickUpTime
                                        + " " + this.PickUpDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                        //Added by Umesh for code
                        objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtSpa.Rows[0]["CustomerId"].ToString()));
                        objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;
                        objReportViewerForm.CustomerID = Convert.ToInt32(dtSpa.Rows[0]["CustomerId"].ToString());
                        objReportViewerForm.DivisionID = this.customerDivisionID;
                        objReportViewerForm.WeighmasterID = this.weightmasterID;
                        objReportViewerForm.DriverID = this.driverID;
                        objReportViewerForm.CustomerName = this.CustomerName;
                        objReportViewerForm.PickUpDate = this.PickUpDate;
                        objReportViewerForm.PickUpTime = this.PickUpTime;
                        objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtSpa.Rows[0]["PickupDateTime"].ToString());
                        objReportViewerForm.LoadedCarts = loadedCount;
                        objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                        //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                        objReportViewerForm.Show();
                        //objReportViewerForm.Hide();
                        objReportViewerForm.createPDFandSendEmail();
                        //objReportViewerForm.Close();
                    }
                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            
        }

        /// <summary>
        /// Function displays message if there is no data to print
        /// Created By  : Ravi K    Date : 14th March 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayMessage()
        {
            Classes.Common.ShowMessage("No records to print.");
        }

        /// <summary>
        /// Function to set report parameters
        /// Created By  : Ravi K    Date : 14th March 2013
        /// Modified By : Ravi K    Date : 23rd Apr 2013
        /// Mod Reason  : Added a parameter to fetch the Loaded Carts Count
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(int loadedCount)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            if (!string.IsNullOrEmpty(this.txtISNumber.Text))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "IncomingSoilNumber", VC.ToString(this.txtISNumber.Text)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "IncomingSoilNumber", " "));
            }

            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "LoadedCount", loadedCount.ToString()));
            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 07th Mar 2013
        /// Remarks: GetDivs function Pick's up all the relevant 
        ///          Divisions Avbl. for a customer.
        /// </summary>
        /// <param name="dtDivs"></param>
        /// <returns></returns>
        private string GetDivs(DataTable dtDivs)
        {
            string divIds = string.Empty;

            foreach (DataRow dtRow in dtDivs.Rows)
            {
                if (string.IsNullOrEmpty(divIds))
                {
                    divIds = VC.ToString(dtRow["CustomerDivisionID"]);
                }
                else
                {
                    divIds = divIds + "','" + VC.ToString(dtRow["CustomerDivisionID"]);
                }
            }
            return divIds;
        }
        #endregion Functions

        #region Events

        private void SoilInCompleteForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSoilInComplete_Click(object sender, EventArgs e)
        {
            try
            {
                //Added Hour Glass to Cursor as per Richard's request in Task 163.
                //by Ravi K on 20th Jun 2013.
                this.Cursor = Cursors.WaitCursor;
                this.DrResult = System.Windows.Forms.DialogResult.OK;
                this.OnSoilInComplete();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.DrResult = System.Windows.Forms.DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboWeighmaster_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.PerformWeighmasterSelectionChangeCommit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.PerformDriverSelectionChangeCommit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvPending_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.PerformCellClick(e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void SoilInCompleteForm_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvRecentDMList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                this.PerformRecentDMListSelectionChanged();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}