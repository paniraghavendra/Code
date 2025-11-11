using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// IncomingSoilNewForm.cs - File name : fThis class file is the code behind file for 
    /// IncomingSoilNewForm, which is used to perform Incoming Soil.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 13-Dec-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : Testing of this transaction file is in process. So modifing it very frequently.
    /// </history>

    public partial class IncomingSoilNewForm : Form
    {
        #region Variables

        private string menuName = string.Empty;
        private string machineReadableCartID = string.Empty;
        private int customerID = 0;
        private int divisionID = 0;
        private string division = string.Empty;
        private SerialPort serialPortRFID = new SerialPort();
        private SerialPort serialPortScale = new SerialPort();
        private int humanReadableCartID = 0;
        private bool isManchineReadableIDAssigned = false;
        private int humanRead = 0;
        private string grossWeight = string.Empty;
        private DialogResult drResult;
        private int preservedGrossWt = 0;
        private string preservedMachineReadableID = string.Empty;
        private int index = 1;
        private string incomingSoilHeaderNumber = string.Empty;
        private Entities.IncomingSoilHeader objIncomingSoilHeader;
        private Entities.IncomingSoilDetail objIncomingSoilDetail;
        private int weightmasterID = 0;
        private int driverID = 0;
        private bool cartIDLeaveFlag = false;
        private bool dropdownValuesAssinged = false;
        private DataTable dtPending;
        private int nextCartCounter = 0;
        private int preservedCartID = 0;
        private bool isCartManuanlyEntered = true;
        private string rfidData = string.Empty;
        private int latestGrossWt = 0;
        private BackgroundWorker bw;
        private BackgroundWorker bw1;
        private string cartID = string.Empty;
        private string rfidPort = string.Empty;
        private int preserverdWt = 0;
        private bool isOpened = false;
        private Enums.OperationEnum operation;

        private int wtReadCounter = 0;
        private bool isCurrentCartValidated = false;
        private bool readingRFID = false;
        private bool isCartValid = false;
        private string preservedRFIDData = string.Empty;
        private bool[] controlStates = new bool[25];
        private bool isResourceInUse = false;
        private int intCntr = 0;

        #endregion Variables

        #region Constructors

        public IncomingSoilNewForm()
        {
            InitializeComponent();
        }

        public IncomingSoilNewForm(string menu, Enums.OperationEnum mode, string isNumber)
        {
            InitializeComponent();
            this.menuName = menu;
            this.operation = mode;
            this.incomingSoilHeaderNumber = isNumber;
        }

        #endregion Constructors

        #region General Functions


        public void ResolveCodeSmellIssue()
        {
            if (this.dropdownValuesAssinged || this.isResourceInUse) { }

        }

        /// <summary>
        /// Function disable controls initally when the form is loaded into memory.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableControls()
        {
            try
            {
                this.dtpPickupDate.Enabled = false;
                this.btnSelectCustomerDivision.Enabled = false;
                this.rdoPickupTimeCustom.Checked = true;
                this.rdoPickupTimeCustom.Enabled = false;
                this.rdoPickupTime1.Visible = false;
                this.rdoPickupTime2.Visible = false;
                this.rdoPickupTime3.Visible = false;
                this.cboPickupTimeHrs.Enabled = false;
                this.cboPickupTimeMins.Enabled = false;
                this.cboPickupTimeAmPm.Enabled = false;
                this.cboWeighmaster.Enabled = false;
                this.cboDriver.Enabled = false;
                this.txtCartsLeftBehind.Enabled = false;
                this.btnSelectCartID.Enabled = false;
                this.txtCartID.Enabled = false;
                this.btnManualCartID.Enabled = false;
                this.btnEditCart.Enabled = false;

                if (this.dgvPending.Rows.Count > 0)
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                }

                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;
                this.btnNextCart.Enabled = false;
                this.btnCancel.Enabled = false;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : Set visibility for newly added columns for pickup time
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Delete"].Visible = true;
                    this.dgvPending.Columns["SeqSave"].Visible = false;
                    this.dgvPending.Columns["CartColorVisual"].Visible = false;
                    this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPending.Columns["CustomerID"].Visible = false;
                    this.dgvPending.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPending.Columns["MachineReadableCartID"].Visible = false;
                    this.dgvPending.Columns["Seq"].HeaderText = "Seq.#";
                    this.dgvPending.Columns["Customer"].HeaderText = "Customer";
                    this.dgvPending.Columns["CustomerDivision"].HeaderText = "Division";
                    this.dgvPending.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
                    this.dgvPending.Columns["CartColor"].HeaderText = "Cart Color";
                    this.dgvPending.Columns["GrossWt"].HeaderText = "Gross Wt.";
                    this.dgvPending.Columns["TareWt"].HeaderText = "Tare Wt.";
                    this.dgvPending.Columns["NetWt"].HeaderText = "Net Wt.";
                    this.dgvPending.Columns["DateTimeProcessed"].HeaderText = "Datetime Processed";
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
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnDisplayIndex()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Seq"].DisplayIndex = 0;
                    this.dgvPending.Columns["Customer"].DisplayIndex = 1;
                    this.dgvPending.Columns["CustomerDivision"].DisplayIndex = 2;
                    this.dgvPending.Columns["HumanReadableCartID"].DisplayIndex = 3;
                    this.dgvPending.Columns["CartColor"].DisplayIndex = 4;
                    this.dgvPending.Columns["GrossWt"].DisplayIndex = 5;
                    this.dgvPending.Columns["TareWt"].DisplayIndex = 6;
                    this.dgvPending.Columns["NetWt"].DisplayIndex = 7;
                    this.dgvPending.Columns["DateTimeProcessed"].DisplayIndex = 8;
                    this.dgvPending.Columns["Delete"].DisplayIndex = 9;
                    this.dgvPending.Columns["CustomerDivisionID"].DisplayIndex = 10;
                    this.dgvPending.Columns["CustomerID"].DisplayIndex = 11;
                    this.dgvPending.Columns["IsCartManuallyEntered"].DisplayIndex = 12;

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
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnWidth()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Customer"].Width =
                     ((this.dgvPending.Width * 12) / 100);
                    this.dgvPending.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 10) / 100);
                    this.dgvPending.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 12) / 100);
                    this.dgvPending.Columns["Seq"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["CustomerDivision"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["DateTimeProcessed"].Width =
                        ((this.dgvPending.Width * 15) / 100);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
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
                    dgvPending.Columns["Seq"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["Seq"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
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
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does grid settings in view mode.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private void SetGridInView()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Delete"].Visible = true;
                    this.dgvPending.Columns["SeqSave"].Visible = false;
                    this.dgvPending.Columns["CustomerID"].Visible = false;
                    this.dgvPending.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPending.Columns["MachineReadableCartID"].Visible = false;

                    this.dgvPending.Columns["Seq"].HeaderText = "Seq.#";
                    this.dgvPending.Columns["Customer"].HeaderText = "Customer";
                    this.dgvPending.Columns["CustomerDivision"].HeaderText = "Division";
                    this.dgvPending.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
                    this.dgvPending.Columns["CartColor"].HeaderText = "Cart Color";
                    this.dgvPending.Columns["GrossWt"].HeaderText = "Gross Wt.";
                    this.dgvPending.Columns["TareWt"].HeaderText = "Tare Wt.";
                    this.dgvPending.Columns["NetWt"].HeaderText = "Net Wt.";
                    this.dgvPending.Columns["DateTimeProcessed"].HeaderText = "Datetime Processed";

                    this.dgvPending.Columns["Seq"].DisplayIndex = 0;
                    this.dgvPending.Columns["Customer"].DisplayIndex = 1;
                    this.dgvPending.Columns["CustomerDivision"].DisplayIndex = 2;
                    this.dgvPending.Columns["HumanReadableCartID"].DisplayIndex = 3;
                    this.dgvPending.Columns["CartColor"].DisplayIndex = 4;
                    this.dgvPending.Columns["GrossWt"].DisplayIndex = 5;
                    this.dgvPending.Columns["TareWt"].DisplayIndex = 6;
                    this.dgvPending.Columns["NetWt"].DisplayIndex = 7;
                    this.dgvPending.Columns["DateTimeProcessed"].DisplayIndex = 8;
                    this.dgvPending.Columns["Delete"].DisplayIndex = 9;
                    this.dgvPending.Columns["CustomerDivisionID"].DisplayIndex = 10;
                    this.dgvPending.Columns["CustomerID"].DisplayIndex = 11;

                    this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPending.Columns["CartColorVisual"].Visible = false;

                    this.dgvPending.Columns["GrossWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["GrossWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["TareWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["TareWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["NetWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["NetWt"].DefaultCellStyle.Format = "#,#";

                    this.dgvPending.Columns["Customer"].Width =
                     ((this.dgvPending.Width * 12) / 100);
                    this.dgvPending.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 10) / 100);
                    this.dgvPending.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 12) / 100);
                    this.dgvPending.Columns["Seq"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["CustomerDivision"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPending.Columns["DateTimeProcessed"].Width =
                        ((this.dgvPending.Width * 15) / 100);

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
                    dgvPending.Columns["Seq"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPending.Columns["Seq"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                    foreach (DataGridViewRow row in this.dgvPending.Rows)
                    {
                        string colorVisual = BL.Cart.GetRGBCartColor(
                            Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                        if (!string.IsNullOrEmpty(colorVisual))
                        {
                            row.Cells["CartColor"].Style.BackColor =
                                System.Drawing.ColorTranslator.FromHtml(
                                Classes.Common.ToHexColor(colorVisual));

                            System.Drawing.Color clrContras =
                                System.Drawing.ColorTranslator.FromHtml(
                                Classes.Common.ToHexColorContras(
                                Classes.Common.ToHexColor(colorVisual)));

                            Color foreColor = (Classes.Common.PerceivedBrightness(clrContras)
                                > 130 ? Color.White : Color.Black);

                            row.Cells["CartColor"].Style.ForeColor = foreColor;
                        }

                        if (!string.IsNullOrEmpty(
                            Convert.ToString(row.Cells["IsCartManuallyEntered"].Value)))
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
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings when the form is loaded in create mode.
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetFormInCreateMode(object sender, EventArgs e)
        {
            try
            {
                // Disable all controls
                this.DisableControls();

                // Set form caption
                this.Text = this.menuName + "\\Create";

                // Set default values to controls
                this.lblGrossNumber.Text = "0";
                this.lblTareNumber.Text = "0";
                this.lblTareWt.Text = "0";
                this.lblNetNumber.Text = "0";
                this.lblCartColor.Text = string.Empty;
                this.btnSelectCustomer.Text = "&Select Customer";
                this.btnSelectCustomerDivision.Text = "Select &Customer Division";

                // Set Grid When Form Loads            
                this.SetGrid();

                // Fill comboboes programatically
                BL.User.FillUserComboboxForWM(this.cboWeighmaster, true, Enums.SelectAllEnum.Select);
                BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

                this.txtISNumber.Text = Convert.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber());

                // Datatable for pending carts
                this.dtPending = new DataTable();
                this.dtPending.Columns.Add("Seq", typeof(System.Int32));
                this.dtPending.Columns.Add("Customer");
                this.dtPending.Columns.Add("CustomerID");
                this.dtPending.Columns.Add("CustomerDivision");
                this.dtPending.Columns.Add("HumanReadableCartID");
                this.dtPending.Columns.Add("CartColor");
                this.dtPending.Columns.Add("CartColorVisual");
                this.dtPending.Columns.Add("GrossWt", typeof(System.Int32));
                this.dtPending.Columns.Add("TareWt", typeof(System.Int32));
                this.dtPending.Columns.Add("NetWt", typeof(System.Int32));
                this.dtPending.Columns.Add("CustomerDivisionID");
                this.dtPending.Columns.Add("DateTimeProcessed");
                this.dtPending.Columns.Add("SeqSave", typeof(System.Int32));
                this.dtPending.Columns.Add("IsCartManuallyEntered", typeof(System.Boolean));
                this.dtPending.Columns.Add("MachineReadableCartID");

                this.VisibleCart(false, 0, false);

                // Get temp data for list if any
                List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                if ((objTemp != null) && (objTemp.Count > 0))
                {
                    DataTable dtTemp = Classes.Common.ListToDataTable(objTemp);

                    int count = dtTemp.Rows.Count;

                    foreach (DataRow dtRowTemp in dtTemp.Rows)
                    {
                        DataRow dtRow = this.dtPending.NewRow();
                        dtRow["Seq"] = count;
                        dtRow["Customer"] = dtRowTemp["Customer"];
                        dtRow["CustomerID"] = dtRowTemp["CustomerID"];
                        dtRow["CustomerDivision"] = dtRowTemp["CustomerDivision"];
                        dtRow["HumanReadableCartID"] = dtRowTemp["HumanReadableCartID"];
                        dtRow["CartColor"] = dtRowTemp["CartColor"];
                        dtRow["GrossWt"] = Convert.ToDecimal(dtRowTemp["GrossWt"]);
                        dtRow["TareWt"] = Convert.ToDecimal(dtRowTemp["TareWt"]);
                        dtRow["NetWt"] = Convert.ToDecimal(dtRowTemp["NetWt"]);
                        dtRow["CustomerDivisionID"] = dtRowTemp["CustomerDivisionID"];
                        dtRow["DateTimeProcessed"] = dtRowTemp["DateTimeProcessed"];
                        dtRow["SeqSave"] = dtRowTemp["Seq"];
                        dtRow["MachineReadableCartID"] = dtRowTemp["MachineReadableCartID"];
                        dtRow["IsCartManuallyEntered"] = dtRowTemp["IsCartManuallyEntered"];
                        this.dtPending.Rows.Add(dtRow);

                        count = count - 1;
                    }

                    this.dgvPending.DataSource = this.dtPending;
                    this.SetGridInView();
                }

                this.btnSetup.Enabled = false;
                this.chkFinalCart.Enabled = false;

                if (this.dgvPending.Rows.Count == 0)
                {
                    this.btnSoilInComplete.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        int startingRowCountInEdit = 0;

        /// <summary>
        /// Function does necessary settings when the form is loaded in edit mode.
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetFormInEditMode(object sender, EventArgs e)
        {
            try
            {
                // Set form caption
                this.Text = this.menuName + "\\Edit";

                // Get IS header details
                DataTable dtISHeader = BL.IncomingSoil.IncomingSoilHeaderData(
                    this.incomingSoilHeaderNumber);

                if ((dtISHeader != null) && (dtISHeader.Rows.Count > 0))
                {
                    // Set default values to controls
                    this.lblGrossNumber.Text = "0";
                    this.lblTareNumber.Text = "0";
                    this.lblTareWt.Text = "0";
                    this.lblNetNumber.Text = "0";
                    this.lblCartColor.Text = string.Empty;
                    this.customerID = Convert.ToInt32(dtISHeader.Rows[0]["CustomerID"]);
                    this.btnSelectCustomer.Text = BL.Customer.GetCustomerName(
                        Convert.ToInt32(dtISHeader.Rows[0]["CustomerID"]));
                    this.txtISNumber.Text = Convert.ToString(dtISHeader.Rows[0]["IncomingSoilNumber"]);
                    this.dtpPickupDate.Value = Convert.ToDateTime(dtISHeader.Rows[0]["PickupDateTime"]);

                    //this.FillComboes();

                    //string hrs = Convert.ToString(dtISHeader.Rows[0]["PickupDateTimeHrs"]);
                    this.cboPickupTimeHrs.SelectedItem =
                        Convert.ToString(dtISHeader.Rows[0]["PickupDateTimeHrs"]);
                    this.cboPickupTimeMins.SelectedItem =
                        Convert.ToString(dtISHeader.Rows[0]["PickupDateTimeMins"]);
                    this.cboPickupTimeAmPm.SelectedItem =
                        Convert.ToString(dtISHeader.Rows[0]["PickupDateTimeAmPm"]);
                    this.txtCartsLeftBehind.Text =
                        Convert.ToString(dtISHeader.Rows[0]["CartsLeftBehind"]);

                    this.AssignValuesToDropdowns();

                    // Fill comboboes programatically
                    BL.User.FillUserComboboxForWM(
                        this.cboWeighmaster, true, Enums.SelectAllEnum.Select);
                    BL.User.FillUserComboboxForDriver(
                        this.cboDriver, true, Enums.SelectAllEnum.Select);

                    this.cboWeighmaster.SelectedValue =
                        Convert.ToInt32(dtISHeader.Rows[0]["WeighmasterID"]);
                    this.cboDriver.SelectedValue =
                        Convert.ToInt32(dtISHeader.Rows[0]["DriverID"]);

                    DataTable dtISDetail =
                        BL.IncomingSoil.IncomingSoilDetailData(this.incomingSoilHeaderNumber);

                    if ((dtISDetail != null) && (dtISDetail.Rows.Count > 0))
                    {
                        this.divisionID = Convert.ToInt32(dtISDetail.Rows[0]["CustomerDivisionID"]);
                        this.btnSelectCustomerDivision.Text = BL.CustomerDivision.GetCustomerDivision(
                            Convert.ToInt32(dtISDetail.Rows[0]["CustomerDivisionID"]));

                        // Set Grid When Form Loads            
                        this.SetGrid();

                        // Datatable for pending carts
                        this.dtPending = new DataTable();
                        this.dtPending.Columns.Add("Seq", typeof(System.Int32));
                        this.dtPending.Columns.Add("Customer");
                        this.dtPending.Columns.Add("CustomerID");
                        this.dtPending.Columns.Add("CustomerDivision");
                        this.dtPending.Columns.Add("HumanReadableCartID");
                        this.dtPending.Columns.Add("CartColor");
                        this.dtPending.Columns.Add("CartColorVisual");
                        this.dtPending.Columns.Add("GrossWt", typeof(System.Int32));
                        this.dtPending.Columns.Add("TareWt", typeof(System.Int32));
                        this.dtPending.Columns.Add("NetWt", typeof(System.Int32));
                        this.dtPending.Columns.Add("CustomerDivisionID");
                        this.dtPending.Columns.Add("DateTimeProcessed");
                        this.dtPending.Columns.Add("SeqSave", typeof(System.Int32));
                        this.dtPending.Columns.Add("IsCartManuallyEntered", typeof(System.Boolean));
                        this.dtPending.Columns.Add("MachineReadableCartID");

                        this.VisibleCart(false, 0, false);

                        // Get data for list if any
                        int count = dtISDetail.Rows.Count;
                        int saveSeq = 1;

                        foreach (DataRow dtRowTemp in dtISDetail.Rows)
                        {
                            DataRow dtRow = this.dtPending.NewRow();
                            dtRow["Seq"] = count;
                            dtRow["Customer"] = this.btnSelectCustomer.Text.Trim();
                            dtRow["CustomerID"] = this.customerID;
                            dtRow["CustomerDivision"] = BL.CustomerDivision.GetCustomerDivision(
                                Convert.ToInt32(dtRowTemp["CustomerDivisionID"]));
                            dtRow["HumanReadableCartID"] = dtRowTemp["HumanReadableCartID"];
                            dtRow["CartColor"] = dtRowTemp["CartColor"];
                            dtRow["GrossWt"] = Convert.ToDecimal(dtRowTemp["GrossWeight"]);
                            dtRow["TareWt"] = Convert.ToDecimal(dtRowTemp["TareWeight"]);
                            dtRow["NetWt"] = Convert.ToDecimal(dtRowTemp["NetWeight"]);
                            dtRow["CustomerDivisionID"] = dtRowTemp["CustomerDivisionID"];
                            dtRow["DateTimeProcessed"] = dtISHeader.Rows[0]["DateTimeProcessed"];
                            dtRow["SeqSave"] = saveSeq;
                            dtRow["MachineReadableCartID"] = dtRowTemp["MachineReadableCartID"];
                            dtRow["IsCartManuallyEntered"] = dtRowTemp["IsCartManualyEntered"];
                            this.dtPending.Rows.Add(dtRow);

                            count = count - 1;
                            saveSeq++;
                        }

                        this.dgvPending.DataSource = this.dtPending;
                        this.SetGridInView();

                        //// Get max seq no from IS temp table
                        //int seqNo = BL.IncomingSoil.IncomingSoilTempSelectTopOne();

                        //// Insert data into temp table
                        //// Add record in to temp table detail in database
                        //foreach (DataGridViewRow row in this.dgvPending.Rows)
                        //{
                        //    Entities.IncomingSoilTemp objIncomingSoilTemp = new Entities.IncomingSoilTemp();

                        //    objIncomingSoilTemp.Seq = seqNo + 1;
                        //    objIncomingSoilTemp.CustomerID = Convert.ToInt32(row.Cells["CustomerID"].Value);
                        //    objIncomingSoilTemp.Customer = Convert.ToString(row.Cells["Customer"].Value);
                        //    objIncomingSoilTemp.CustomerDivision = Convert.ToString(row.Cells["CustomerDivision"].Value);
                        //    objIncomingSoilTemp.HumanReadableCartID = Convert.ToInt32(row.Cells["HumanReadableCartID"].Value);
                        //    objIncomingSoilTemp.CartColor = Convert.ToString(row.Cells["CartColor"].Value);
                        //    objIncomingSoilTemp.GrossWt = Convert.ToInt32(row.Cells["GrossWt"].Value);
                        //    objIncomingSoilTemp.TareWt = Convert.ToInt32(row.Cells["TareWt"].Value);
                        //    objIncomingSoilTemp.NetWt = Convert.ToInt32(row.Cells["NetWt"].Value);
                        //    objIncomingSoilTemp.CustomerDivisionID = Convert.ToInt32(row.Cells["CustomerDivisionID"].Value);
                        //    objIncomingSoilTemp.DateTimeProcessed = Convert.ToDateTime(row.Cells["DateTimeProcessed"].Value);
                        //    objIncomingSoilTemp.SeqSave = Convert.ToInt32(row.Cells["SeqSave"].Value);
                        //    objIncomingSoilTemp.MachineReadableCartID = Convert.ToString(row.Cells["MachineReadableCartID"].Value);
                        //    objIncomingSoilTemp.IsCartManuallyEntered = Convert.ToBoolean(row.Cells["IsCartManuallyEntered"].Value);

                        //    BL.IncomingSoil.IncomingSoilTempInsert(objIncomingSoilTemp);

                        //    seqNo = seqNo + 1;
                        //}

                        //// Delete soil in from soil in header and detail
                        //BL.IncomingSoil.IncomingSoilHeaderDetailDelete(this.txtISNumber.Text.Trim());

                        this.btnSetup.Enabled = false;
                        this.chkFinalCart.Enabled = false;

                        if (this.dgvPending.Rows.Count == 0)
                        {
                            this.btnSoilInComplete.Enabled = false;
                        }

                        this.cboDriver_SelectionChangeCommitted(sender, e);

                        //this.txtCartID.Select();
                        this.btnSoilInComplete.Select();
                    }
                    else
                    {
                        MessageBox.Show("Incoming Soil detail information not found.");
                    }
                }
                else
                {
                    MessageBox.Show("Incoming Soil not found.");
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad(object sender, EventArgs e)
        {
            try
            {
                if (this.operation == Enums.OperationEnum.Create)
                {
                    this.SetFormInCreateMode(sender, e);

                    this.isSoilInSaved = true;
                }
                else
                {
                    this.SetFormInEditMode(sender, e);

                    this.isSoilInSaved = false;
                }

                this.startingRowCountInEdit = this.dgvPending.Rows.Count;

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnChangeDivision.Enabled = true;
                }
                else
                {
                    this.btnChangeDivision.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            try
            {
                Entities.EventLog objEventLog = new Entities.EventLog();
                objEventLog.TransactionType = "Incoming Soil";
                objEventLog.OperationType = "Create";
                objEventLog.TransactionID = "";
                objEventLog.UserID = TenderCareInformationSystemForm.UserID;
                objEventLog.Date = DateTime.Now;
                objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
                objEventLog.LoggedOut = DateTime.Now;
                objEventLog.Data = id + " " +
                    " Pickup Number - " + this.txtISNumber.Text.Trim() + " " +
                    " Pickup Date - " + this.dtpPickupDate.Text.Trim() + " " +
                    " Customer - " + this.btnSelectCustomer.Text.Trim() + " " +
                    " Division - " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                    " Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":" +
                        this.cboPickupTimeMins.Text.Trim() + " " + this.cboPickupTimeAmPm.Text.Trim() +
                    " Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim() + " " +
                    " Weighmaster - " + this.cboWeighmaster.SelectedValue + " " +
                    " Driver - " + this.cboDriver.SelectedValue + " " +
                    " Cart ID# from textbox - " + this.txtCartID.Text.Trim() + " " +
                    " Cart ID# achieved from database - " + this.humanRead + " " +
                    " Machine readable Cart ID# = " + this.machineReadableCartID + " " +
                    " Machine readable RFID - " + this.rfidData + " " +
                    " Gross wt. - " + this.lblGrossNumber.Text.Trim() + " " +
                    " Tare wt. - " + this.lblTareNumber.Text.Trim() + " " +
                    " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                    " Cart color - " + this.lblCartColor.Text.Trim() + " " +
                    " Is Cart entered manually - " + this.isCartManuanlyEntered;

                BL.EventLog.EventLogInsert(objEventLog);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function updates the total summary for current cart.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CalculateSums()
        {
            try
            {
                int totalWeight = 0;

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.lblCurrentTotalCartsValue.Text = Convert.ToString(this.dgvPending.Rows.Count);

                    foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWt"])))
                        {
                            totalWeight = totalWeight + Convert.ToInt32(dgvRow.Cells["NetWt"].Value);

                            this.lblCurrentTotalNetWtValue.Text = (totalWeight > 999) ? string.Format("{0:#,#}", totalWeight) : totalWeight.ToString();
                            //this.lblCurrentTotalNetWtValue.Text =
                            //string.Format("{0:#,#}", totalWeight);
                        }
                    }
                }
                else
                {
                    this.lblCurrentTotalCartsValue.Text = "0";
                    this.lblCurrentTotalNetWtValue.Text = "0";
                }

                if (this.dgvPending.Rows.Count == 0)
                {
                    this.btnSoilInComplete.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will does setting after the division is set
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AfterDivisionSettings()
        {
            try
            {
                this.btnSelectCartID.Enabled = false;
                this.txtCartID.Enabled = false;
                this.btnManualCartID.Enabled = false;
                this.btnEditCart.Enabled = false;

                this.dtpPickupDate.Enabled = true;
                this.cboPickupTimeHrs.Enabled = true;
                this.cboPickupTimeMins.Enabled = true;
                this.cboPickupTimeAmPm.Enabled = true;
                this.rdoPickupTimeCustom.Enabled = true;
                this.rdoPickupTime1.Visible = true;
                this.rdoPickupTime2.Visible = true;
                this.rdoPickupTime3.Visible = true;
                this.cboWeighmaster.Enabled = true;
                this.txtCartsLeftBehind.Enabled = true;
                this.cboDriver.Enabled = true;

                this.CalculateSums();
                this.cboDriver.Focus();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            try
            {
                List<Entities.CustomerwiseDivision> objCustomerDivision =
                    new List<Entities.CustomerwiseDivision>();
                objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                    this.customerID);

                if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
                {
                    DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
                    dtCustDiv.Columns.Add("Division");

                    foreach (DataRow dtRow in dtCustDiv.Rows)
                    {
                        dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                            Convert.ToInt32(dtRow["CustomerDivisionID"]));
                    }

                    DataView dvFilter = dtCustDiv.DefaultView;
                    dvFilter.RowFilter = "Division = 'Rooms'";
                    dtCustDiv = dvFilter.ToTable();

                    if ((dtCustDiv != null) && (dtCustDiv.Rows.Count > 0))
                    {
                        this.divisionID =
                            Convert.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                        this.division =
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]);
                        this.btnSelectCustomerDivision.Text =
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]);
                    }
                    else
                    {
                        this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                    }

                    this.AfterDivisionSettings();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function gets customer pickup and delivery times assigns values to dropdowns.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>   
        private void AssignValuesToDropdowns()
        {
            try
            {
                //if (!this.dropdownValuesAssinged)
                {
                    this.dropdownValuesAssinged = true;

                    DataTable dtPickupDetails =
                        BL.CustomerPickupDelivery.CustomerPickupDeliverySelectForSingleCustomer(
                        this.customerID);

                    if (dtPickupDetails.Rows.Count > 0)
                    {
                        this.rdoPickupTime1.Checked = true;

                        switch (dtPickupDetails.Rows.Count)
                        {
                            case 1:
                                this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[0]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[0]["PickupTimeAmPm"];
                                this.rdoPickupTime2.Text = "1:00 AM";
                                this.rdoPickupTime3.Text = "1:00 AM";
                                this.rdoPickupTime2.Visible = false;
                                this.rdoPickupTime3.Visible = false;
                                break;

                            case 2:
                                this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[0]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[0]["PickupTimeAmPm"];
                                this.rdoPickupTime2.Text = dtPickupDetails.Rows[1]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[1]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[1]["PickupTimeAmPm"];
                                this.rdoPickupTime3.Text = "1:00 AM";
                                this.rdoPickupTime3.Visible = false;
                                break;

                            case 3:
                                this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[0]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[0]["PickupTimeAmPm"];
                                this.rdoPickupTime2.Text = dtPickupDetails.Rows[1]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[1]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[1]["PickupTimeAmPm"];
                                this.rdoPickupTime3.Text = dtPickupDetails.Rows[2]["PickupTimeHrs"]
                                + ":" + dtPickupDetails.Rows[2]["PickupTimeMins"]
                                + " " + dtPickupDetails.Rows[2]["PickupTimeAmPm"];
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function opens select form to select customer.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerClick(object sender, EventArgs e)
        {
            try
            {
                SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                    , this.menuName, 1);
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.customerID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text =
                        objSelectForm.DisplayMember.ToString().Replace("&", "&&");

                    // Start Date : 14-March-2012
                    // Reason : Filter list for selected customer
                    // Get temp data for list if any
                    List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                    objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                    if ((objTemp != null) && (objTemp.Count > 0))
                    {
                        DataTable dtTemp = Classes.Common.ListToDataTable(objTemp);

                        DataTable dtTempNew = dtTemp.Copy();

                        DataView dvFilter = dtTempNew.DefaultView;
                        dvFilter.RowFilter = "CustomerID = " + this.customerID;
                        dtTempNew = dvFilter.ToTable();

                        int count = dtTempNew.Rows.Count;

                        this.dtPending.Clear();

                        foreach (DataRow dtRowTemp in dtTempNew.Rows)
                        {
                            DataRow dtRow = this.dtPending.NewRow();
                            dtRow["Seq"] = count;
                            dtRow["Customer"] = dtRowTemp["Customer"];
                            dtRow["CustomerID"] = dtRowTemp["CustomerID"];
                            dtRow["CustomerDivision"] = dtRowTemp["CustomerDivision"];
                            dtRow["HumanReadableCartID"] = dtRowTemp["HumanReadableCartID"];
                            dtRow["CartColor"] = dtRowTemp["CartColor"];
                            dtRow["GrossWt"] = Convert.ToDecimal(dtRowTemp["GrossWt"]);
                            dtRow["TareWt"] = Convert.ToDecimal(dtRowTemp["TareWt"]);
                            dtRow["NetWt"] = Convert.ToDecimal(dtRowTemp["NetWt"]);
                            dtRow["CustomerDivisionID"] = dtRowTemp["CustomerDivisionID"];
                            dtRow["DateTimeProcessed"] = dtRowTemp["DateTimeProcessed"];
                            dtRow["SeqSave"] = dtRowTemp["Seq"];
                            dtRow["IsCartManuallyEntered"] = dtRowTemp["IsCartManuallyEntered"];
                            dtRow["MachineReadableCartID"] = dtRowTemp["MachineReadableCartID"];
                            this.dtPending.Rows.Add(dtRow);

                            count = count - 1;
                        }

                        this.dgvPending.DataSource = this.dtPending;
                        this.SetGridInView();
                    }
                    // End Date : 14-March-2012

                    this.PerfromAfterCustomeSelect(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function opens select form to select division.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnSelectCustomerDivisionClick()
        {
            try
            {
                SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.CustomerDivision
                    , this.menuName, 2);
                objSelectForm.CustomerID = this.customerID;
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.divisionID = objSelectForm.ValueMember;
                    this.division = objSelectForm.DisplayMember;
                    this.btnSelectCustomerDivision.Text =
                        objSelectForm.DisplayMember.ToString().Replace("&", "&&");

                    this.btnSelectCartID.Enabled = true;
                    this.dtpPickupDate.Enabled = true;
                    this.cboPickupTimeHrs.Enabled = true;
                    this.cboPickupTimeMins.Enabled = true;
                    this.cboPickupTimeAmPm.Enabled = true;
                    this.rdoPickupTimeCustom.Checked = true;
                    this.rdoPickupTimeCustom.Enabled = true;
                    this.rdoPickupTime1.Visible = true;
                    this.rdoPickupTime2.Visible = true;
                    this.rdoPickupTime3.Visible = true;
                    this.txtCartsLeftBehind.Enabled = true;

                    this.btnManualWtEntry.Enabled = false;
                    this.btnScale.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    this.btnCancel.Enabled = false;

                    this.CalculateSums();
                    this.cboDriver.Select();
                    this.cboDriver.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function validates pickup information entered before reading RFID for first time.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private bool ValidatePickupInfo()
        {
            bool validateFlag = true;

            try
            {
                if ((this.customerID == 0)
                    && (string.IsNullOrEmpty(Convert.ToString(this.customerID))))
                {
                    validateFlag = false;
                }

                if (validateFlag)
                {
                    if ((this.divisionID == 0)
                        && (string.IsNullOrEmpty(Convert.ToString(this.divisionID))))
                    {
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if ((this.weightmasterID == 0)
                        && (string.IsNullOrEmpty(Convert.ToString(this.weightmasterID))))
                    {
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if ((this.driverID == 0)
                        && (string.IsNullOrEmpty(Convert.ToString(this.driverID))))
                    {
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if (string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim())
                        || (string.IsNullOrEmpty(this.cboPickupTimeMins.Text.Trim())))
                    {
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if (Convert.ToString(this.cboPickupTimeHrs.Text.Trim()) == "00")
                    {
                        validateFlag = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return validateFlag;
        }

        /// <summary>
        /// Function validates pickup information entered before reading RFID for first time.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private bool ValidatePUInfo()
        {
            bool validateFlag = true;

            try
            {
                if (validateFlag)
                {
                    if (this.cboWeighmaster.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select weighmaster.");
                        this.cboWeighmaster.Focus();
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if (this.cboDriver.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select driver.");
                        this.cboDriver.Focus();
                        validateFlag = false;
                    }
                }

                if (validateFlag)
                {
                    if (!this.ValidatePUTime())
                    {
                        validateFlag = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return validateFlag;
        }

        /// <summary>
        /// Function calls create cart form if user want to create new cart 
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <param name="operation">To pass it to create cart form for further opeation</param>
        private DialogResult CallCreateCartForm(Enums.OperationEnum operation)
        {
            DialogResult result = System.Windows.Forms.DialogResult.OK;

            try
            {
                bool validCartFlag = false;

                foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                {
                    if (this.txtCartID.Text.Trim() ==
                        Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                    {
                        validCartFlag = true;
                    }
                }

                if (!validCartFlag)
                {
                    if (this.humanReadableCartID != 10000)
                    {
                        CartCreateForm objCreateCartForm =
                            new CartCreateForm(operation, this.Text.Trim());
                        objCreateCartForm.HumanReadableCartID =
                            Convert.ToInt32(this.txtCartID.Text.Trim());
                        objCreateCartForm.MachineReadableCartID =
                            this.machineReadableCartID;
                        objCreateCartForm.ShowDialog();
                        result = objCreateCartForm.DrResult;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return result;
        }

        /// <summary>
        /// Function makes entry in error log if user tries to perform OC 
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 07-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertErrorlog()
        {
            try
            {
                Entities.ErrorLog objErrorLog = new Entities.ErrorLog();
                objErrorLog.Date = DateTime.Now;
                objErrorLog.Message = this.txtISNumber +
                    " - Empty cart processed, when the gross wt. was greater than tare wt.";
                objErrorLog.StackTrace = string.Empty;
                objErrorLog.InnerException = string.Empty;
                objErrorLog.MachineName = string.Empty;
                objErrorLog.MachineIPAddress = string.Empty;

                BL.ErrorLog.ErrorLogInsert(objErrorLog);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will perform insert if the gross wt is greater than tare wt
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 07-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerformInsertIfGrossWtIsGreaterThanTareWt()
        {
            try
            {
                MessageFormWithThreeButtons objMessageForm = new MessageFormWithThreeButtons();
                objMessageForm.Message = "Cart is empty. Do you want to reweigh it?";
                objMessageForm.ShowDialog();

                this.drResult = objMessageForm.DrResult;

                if ((this.drResult == DialogResult.OK)
                    || (this.drResult == DialogResult.Cancel))
                {
                    this.btnScale.Select();
                    return;
                }
                else if (this.drResult == DialogResult.Yes)
                {
                    this.PerformScaleClick();

                    this.btnSoilInComplete.Select();
                    this.btnNextCart.Enabled = true;
                    this.btnClose.Enabled = true;
                    this.btnNextCart.PerformClick();
                    this.InsertErrorlog();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings on scale click.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <param name="objOutgoingCleanScaleWeight">To get value of result</param>        
        private void PerformScaleClick()
        {
            try
            {
                string tempGrWt = this.GetScaleWeight();

                if ((!string.IsNullOrEmpty(tempGrWt))
                    && (tempGrWt) != "0")
                {
                    this.lblNetNumber.Text = Convert.ToString(
                        Convert.ToDecimal(tempGrWt) - Convert.ToDecimal(this.lblTareNumber.Text));
                    this.lblGrossNumber.Text = Convert.ToString(tempGrWt);
                }
                else
                {
                    this.lblNetNumber.Text = "0";
                    this.lblGrossNumber.Text = "0";
                }

                this.btnSoilInComplete.Select();
                this.btnNextCart.Enabled = true;
                this.btnClose.Enabled = true;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function opens enter scale form to enter scale wt manually.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetScaleWeightManually()
        {
            decimal MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerID));

            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight =
                        new OutgoingCleanScaleWeightForm(this.menuName, false);
                    objOutgoingCleanScaleWeight.GrossWeight =
                        Convert.ToDecimal(this.lblGrossNumber.Text);
                    objOutgoingCleanScaleWeight.TareWeight =
                        Convert.ToDecimal(this.lblTareNumber.Text);
                    objOutgoingCleanScaleWeight.MaxCustCartwt =
                        MaxCartWt;
                    objOutgoingCleanScaleWeight.ShowDialog();

                    this.grossWeight = Convert.ToString(objOutgoingCleanScaleWeight.GrossWeight);

                    if (this.grossWeight == Convert.ToString(this.lblTareNumber.Text.Trim()))
                    {
                        this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                    }
                    else
                    {
                        if (objOutgoingCleanScaleWeight.DrResult !=
                            System.Windows.Forms.DialogResult.Cancel)
                        {
                            this.PerformScaleClick();
                        }
                    }
                }
                else
                {
                    this.txtCartID.Select();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will read scale wt in recursive till it gets two identical wts.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private string ReadWtTenTimesInARow()
        {
            try
            {
                string tempGrossWt = this.GetScaleWeight();

                System.Threading.Thread.Sleep(50);

                string tempGorssWtNew = this.GetScaleWeight();

                this.wtReadCounter++;

                if (this.wtReadCounter < 10)
                {
                    if (!string.IsNullOrEmpty(tempGorssWtNew))
                    {
                        if (Convert.ToInt32(tempGorssWtNew) == 0)
                        {
                            this.ReadWtTenTimesInARow();
                        }
                        else
                        {
                            if (tempGrossWt != tempGorssWtNew)
                            {
                                this.ReadWtTenTimesInARow();
                            }
                        }
                    }
                    else
                    {
                        this.ReadWtTenTimesInARow();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return this.grossWeight;
        }

        /// <summary>
        /// Function opens enter scale form.
        /// Gets the gross wt entered and does necessary operations on this form.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnScaleClick(bool isManual, object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.grossWeight = this.GetScaleWeight();

                    if ((string.IsNullOrEmpty(this.grossWeight))
                        || (this.grossWeight == "0"))
                    {
                        this.grossWeight = this.ReadWtTenTimesInARow();
                    }

                    if (!string.IsNullOrEmpty(this.grossWeight))
                    {
                        if (Convert.ToInt32(this.grossWeight) != 0)
                        {
                            if (this.grossWeight == Convert.ToString(this.lblTareNumber.Text.Trim()))
                            {
                                this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                            }
                            else
                            {
                                this.PerformScaleClick();
                            }
                        }
                    }

                    this.btnNextCart.Focus();

                    this.btnNextCart_Click(sender, e);

                    this.preservedGrossWt = Convert.ToInt32(this.lblGrossNumber.Text.Trim());
                }
                else
                {
                    this.txtCartID.Select();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function performs necessary validations before inserting data into database.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            try
            {
                if (validateFlag)
                {
                    if (this.dgvPending.Rows.Count > 18)
                    {
                        Classes.Common.ShowMessage("You are trying to exceed the maximum " +
                            "limit of incoming soiled carts. " +
                            "Please perform soil in for current carts and then try again.");
                        validateFlag = false;
                        this.btnSoilInComplete.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        Classes.Common.ShowMessage("Please enter Cart ID#.");
                        validateFlag = false;
                        this.txtCartID.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (this.cboWeighmaster.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select weighmaster.");
                        validateFlag = false;
                        this.cboWeighmaster.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (this.cboDriver.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select driver.");
                        validateFlag = false;
                        this.cboDriver.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (string.IsNullOrEmpty(this.txtCartsLeftBehind.Text.Trim()))
                    {
                        Classes.Common.ShowMessage("Please enter carts left behind.");
                        validateFlag = false;
                        this.txtCartsLeftBehind.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (this.customerID == 0)
                    {
                        Classes.Common.ShowMessage("Please select customer.");
                        validateFlag = false;
                        this.btnSelectCustomer.Focus();
                    }
                }

                if (validateFlag)
                {
                    if (this.divisionID == 0)
                    {
                        Classes.Common.ShowMessage("Please select customer division.");
                        validateFlag = false;
                        this.btnSelectCustomerDivision.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return validateFlag;
        }

        /// <summary>
        /// Function will validate Pickup time.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidatePUTime()
        {
            bool validateFlag = true;

            try
            {
                if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
                {
                    DateTime dtForHrsBefore = DateTime.Now.AddHours(-24);
                    DateTime dtForHrsLater = DateTime.Now.AddHours(0);

                    string dtBefore = dtForHrsBefore.ToString("MM/dd/yyyy H:mm");
                    string dtAfter = dtForHrsLater.ToString("MM/dd/yyyy H:mm");

                    string pickupHrs = this.cboPickupTimeHrs.Text.Trim();
                    string pickupMins = this.cboPickupTimeMins.Text.Trim();
                    string amPm = this.cboPickupTimeAmPm.Text.Trim();

                    string dtPickupTime = string.Empty;

                    if (!string.IsNullOrEmpty(pickupHrs))
                    {
                        //dtPickupTime = Convert.ToDateTime(
                        //    this.dtpPickupDate.Text + " " + this.cboPickupTimeHrs.Text.Trim() + ":" +
                        //    this.cboPickupTimeMins.Text.Trim() + " " +
                        //    this.cboPickupTimeAmPm.Text.Trim()).ToString("MM/dd/yyyy H:mm");

                        dtPickupTime = Convert.ToString(this.dtpPickupDate.Text + " " + this.cboPickupTimeHrs.Text.Trim() + ":");

                        if (!string.IsNullOrEmpty(pickupMins))
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime + this.cboPickupTimeMins.Text.Trim() + " ");
                        }
                        else
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime + "00 ");
                        }

                        if (!string.IsNullOrEmpty(amPm))
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime + this.cboPickupTimeAmPm.Text.Trim());
                        }
                        else
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime + "AM");
                        }
                    }

                    dtPickupTime = Convert.ToDateTime(dtPickupTime).ToString("MM/dd/yyyy H:mm");

                    if (!((Convert.ToDateTime(dtBefore) <= Convert.ToDateTime(dtPickupTime))
                       && (Convert.ToDateTime(dtPickupTime) <= Convert.ToDateTime(dtAfter))))
                    {
                        validateFlag = false;
                    }
                }
                else
                {
                    validateFlag = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

            return validateFlag;
        }

        /// <summary>
        /// Function fills data grid view
        /// Created By  : Suvarna S.    Date : 25-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            try
            {
                if (!string.IsNullOrEmpty(this.lblTareNumber.Text.Trim())
                    && (Convert.ToInt32(this.lblTareNumber.Text.Trim()) != 0))
                {
                    Application.DoEvents();

                    // Get temp table seq number
                    List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                    objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                    int seqNumber = 0;

                    if ((objTemp != null) && (objTemp.Count > 0))
                    {
                        DataTable dtTemp = Classes.Common.ListToDataTable(objTemp);
                        seqNumber = Convert.ToInt32(dtTemp.Rows[0]["Seq"]);
                    }

                    DataRow dtRow = this.dtPending.NewRow();
                    dtRow["Seq"] = this.dgvPending.Rows.Count + 1;
                    dtRow["Customer"] = this.btnSelectCustomer.Text.Trim();
                    dtRow["CustomerID"] = this.customerID;
                    dtRow["CustomerDivision"] = this.btnSelectCustomerDivision.Text.Trim(); ;
                    dtRow["HumanReadableCartID"] = this.txtCartID.Text.Trim();
                    dtRow["CartColor"] = this.lblCartColor.Text.Trim();
                    dtRow["GrossWt"] = this.grossWeight;
                    dtRow["TareWt"] = this.lblTareNumber.Text.Trim();

                    if (!string.IsNullOrEmpty(this.grossWeight))
                    {
                        dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                            Convert.ToInt32(this.lblTareNumber.Text.Trim());
                    }
                    else
                    {
                        dtRow["NetWt"] = 0 -
                           Convert.ToInt32(this.lblTareNumber.Text.Trim());
                    }

                    dtRow["CustomerDivisionID"] = this.divisionID;
                    dtRow["DateTimeProcessed"] = DateTime.Now;
                    dtRow["SeqSave"] = seqNumber + 1;
                    dtRow["MachineReadableCartID"] = this.machineReadableCartID;
                    dtRow["IsCartManuallyEntered"] = this.isCartManuanlyEntered;

                    this.dtPending.Rows.Add(dtRow);

                    DataView dvSort = this.dtPending.DefaultView;
                    dvSort.Sort = "Seq DESC";
                    this.dtPending = dvSort.ToTable();

                    int count = this.dtPending.Rows.Count;

                    foreach (DataRow row in this.dtPending.Rows)
                    {
                        row["Seq"] = count;
                        count = count - 1;
                    }

                    this.dgvPending.DataSource = this.dtPending;

                    // Add record in to temp table detail in database
                    Entities.IncomingSoilTemp objIncomingSoilTemp = new Entities.IncomingSoilTemp();
                    objIncomingSoilTemp.Seq = seqNumber + 1;
                    objIncomingSoilTemp.LinenTypeID = 0;
                    objIncomingSoilTemp.CustomerID = this.customerID;
                    objIncomingSoilTemp.Customer = this.btnSelectCustomer.Text.Trim();
                    objIncomingSoilTemp.CustomerDivision = this.division;

                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        objIncomingSoilTemp.HumanReadableCartID =
                            Convert.ToInt32(this.txtCartID.Text.Trim());
                    }
                    else
                    {
                        objIncomingSoilTemp.HumanReadableCartID = 0;
                    }

                    objIncomingSoilTemp.CartColor = this.lblCartColor.Text.Trim();

                    this.grossWeight = this.GetScaleWeight();

                    if (!string.IsNullOrEmpty(Convert.ToString(this.grossWeight)))
                    {
                        objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.grossWeight);
                    }
                    else
                    {
                        objIncomingSoilTemp.GrossWt = 0;
                    }

                    objIncomingSoilTemp.TareWt = Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                    objIncomingSoilTemp.NetWt = Convert.ToDecimal(this.lblNetNumber.Text.Trim());
                    objIncomingSoilTemp.CustomerDivisionID = this.divisionID;
                    objIncomingSoilTemp.DateTimeProcessed = DateTime.Now;
                    objIncomingSoilTemp.SeqSave = 0;
                    objIncomingSoilTemp.MachineReadableCartID = this.machineReadableCartID;
                    objIncomingSoilTemp.IsCartManuallyEntered = this.isCartManuanlyEntered;

                    BL.IncomingSoil.IncomingSoilTempInsert(objIncomingSoilTemp);

                    ////Added by Umesh on 09/08/2023 for adding temp header values
                    //BO.IncomingSoilTempHeaderNew objHeaderTemp = new BO.IncomingSoilTempHeaderNew();
                    //objHeaderTemp.ArchiveDate = "";
                    //objHeaderTemp.CartsLeftBehind = 0;
                    //objHeaderTemp.CustomerID = this.customerID;
                    //objHeaderTemp.DateTimeProcessed = DateTime.Now.ToShortDateString();
                    //objHeaderTemp.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue);
                    //objHeaderTemp.IncomingSoilNumber = "";
                    //objHeaderTemp.IsArchive = false;
                    //objHeaderTemp.IsDeleted = false;
                    //objHeaderTemp.IsSoiledIn = false;
                    //objHeaderTemp.PickupDateTime = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString()).ToString();
                    //objHeaderTemp.PickupDateTimeAmPm = "";
                    //if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
                    //{
                    //    objHeaderTemp.PickupDateTimeHrs =
                    //        this.cboPickupTimeHrs.Text.Trim();
                    //}
                    //else
                    //{
                    //    objHeaderTemp.PickupDateTimeHrs = "1";
                    //}
                    //if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text.Trim()))
                    //{
                    //    objHeaderTemp.PickupDateTimeMins =
                    //        Convert.ToInt32(this.cboPickupTimeMins.Text.Trim());
                    //}
                    //else
                    //{
                    //    objHeaderTemp.PickupDateTimeMins = 1;
                    //}

                    //objHeaderTemp.PlantId = _plantId;

                    //BL.IncomingSoil.IncomingSoilTempHeaderNewInsert(objHeaderTemp);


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
                                System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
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

                    if (this.dgvPending.Rows.Count > 0)
                    {
                        this.btnChangeDivision.Enabled = true;
                    }
                    else
                    {
                        this.btnChangeDivision.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings after inserting current data for outgoing clean.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Set enability for newly added pickup time comboboxes
        /// </summary>
        private void NextCartSettings()
        {
            try
            {
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.btnManualCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.txtCartID.Enabled = true;
                this.dtpPickupDate.Enabled = true;
                this.cboPickupTimeHrs.Enabled = true;
                this.cboPickupTimeMins.Enabled = true;
                this.cboPickupTimeAmPm.Enabled = true;
                this.rdoPickupTimeCustom.Enabled = true;
                this.txtCartsLeftBehind.Enabled = true;
                this.rdoPickupTime1.Visible = true;
                this.rdoPickupTime2.Visible = true;
                this.rdoPickupTime3.Visible = true;
                this.cboWeighmaster.Enabled = true;
                this.cboDriver.Enabled = true;
                this.btnNextCart.Enabled = true;
                this.btnScale.Enabled = true;
                this.btnManualWtEntry.Enabled = true;
                this.btnClose.Enabled = true;
                this.txtCartsLeftBehind.Text = string.Empty;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                this.lblCartColor.Text = string.Empty;
                this.txtCartsLeftBehind.Text = "0";
                this.grossWeight = this.GetScaleWeight();

                if (this.dgvPending.Rows.Count > 0)
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                }

                this.VisibleCart(false, 0, false);

                this.lblRFIDCode1.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function enable or disables the buttons provided at the bottom of the form
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>    
        private void EnableButtons(bool enableFlag)
        {
            try
            {
                this.btnScale.Enabled = enableFlag;
                this.btnManualWtEntry.Enabled = enableFlag;
                this.btnNextCart.Enabled = enableFlag;
                this.btnCancel.Enabled = enableFlag;

                if (this.dgvPending.Rows.Count > 0)
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }

                    this.dgvPending.Enabled = true;
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                    this.dgvPending.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will get two identical gross wts and add cart into grid
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : 
        /// </summary>
        private void NextCartProcessed(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.grossWeight))
                {
                    if (Convert.ToInt32(this.grossWeight) ==
                        Convert.ToInt32(this.lblTareNumber.Text.Trim()))
                    {
                        this.drResult = MessageBox.Show("                    " +
                            "This cart is empty", "", MessageBoxButtons.OKCancel);

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.FillGrid();

                            this.NextCartSettings();

                            this.CalculateSums();

                            Cursor.Position = new Point(280, 560);

                            this.EnableButtons(false);
                        }
                    }
                    else
                    {
                        this.FillGrid();

                        this.NextCartSettings();

                        this.CalculateSums();

                        Cursor.Position = new Point(280, 560);

                        this.EnableButtons(false);
                    }

                    this.SetGrid();

                    this.txtCartID.Enabled = true;
                    this.btnManualCartID.Enabled = true;
                    this.btnEditCart.Enabled = true;

                    this.lblRFIDCode1.Text = string.Empty;
                    this.btnSelectCartID.Select();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will call NextCartProcessed() function if IS has valid cart id
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : 
        /// </summary>
        private void ProcessNextCart(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.machineReadableCartID))
                {
                    if (this.preservedMachineReadableID != this.machineReadableCartID)
                    {
                        if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                            && (this.txtCartID.Text.Trim() != "0"))
                        {
                            this.NextCartProcessed(sender, e);
                        }
                    }
                }
                else if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    && (this.txtCartID.Text.Trim() != "0"))
                {
                    this.NextCartProcessed(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will try to get two identical gross wt before processing the cart.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void NextCart(object sender, EventArgs e)
        {
            try
            {
                string tempGrossWt = this.GetScaleWeight();

                string tempGorssWtNew = this.GetScaleWeight();

                if ((!string.IsNullOrEmpty(tempGorssWtNew))
                    && (tempGorssWtNew != "0"))
                {
                    if (tempGrossWt == tempGorssWtNew)
                    {
                        if (Convert.ToInt32(tempGorssWtNew) == 0)
                        {
                            if (this.index < 10)
                            {
                                this.index++;

                                this.NextCart(sender, e);
                            }
                            else
                            {
                                this.ProcessNextCart(sender, e);
                            }
                        }
                        else
                        {
                            this.ProcessNextCart(sender, e);
                        }
                    }
                    else
                    {
                        this.NextCart(sender, e);
                    }
                }
                else
                {
                    this.NextCart(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function updates soiled in flag to true.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCloseClick()
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will set cart icon control visibility
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void VisibleCart(bool visiblityFlag, int swivelQty, bool hangerBar)
        {
            try
            {
                this.lblCartID.Visible = visiblityFlag;
                this.lblTareWt.Visible = visiblityFlag;
                this.lblCartColor.Visible = visiblityFlag;
                this.shpWheelOne.Visible = visiblityFlag;
                this.shpWheelTwo.Visible = visiblityFlag;

                this.btnManualWtEntry.Enabled = visiblityFlag;
                this.btnScale.Enabled = visiblityFlag;
                this.btnNextCart.Enabled = visiblityFlag;
                this.btnCancel.Enabled = visiblityFlag;

                if (!visiblityFlag)
                {
                    this.lblTareNumber.Text = "0";
                    this.lblRFIDCode1.Text = string.Empty;
                    this.txtCartID.Text = string.Empty;
                }
                else
                {
                    if (!this.isCartManuanlyEntered)
                    {
                        //this.txtCartID.Text = this.cartID;
                        this.txtCartID.Text = Convert.ToString(
                            BL.Cart.GetCartDetailsForMachineReadableCartID(
                            this.lblRFIDCode1.Text.Trim()));
                    }
                }

                if (hangerBar)
                {
                    lblHangerbarLine.Visible = true;
                }
                else
                {
                    lblHangerbarLine.Visible = false;
                }

                System.Drawing.Font fontStyleOriginal =
                    new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Regular);
                System.Drawing.Font fontStyle =
                    new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Italic);

                if (swivelQty == 2)
                {
                    this.shpWheelOne.Font = fontStyleOriginal;
                    this.shpWheelTwo.Font = fontStyle;
                }
                else if (swivelQty == 4)
                {
                    this.shpWheelOne.Font = fontStyle;
                    this.shpWheelTwo.Font = fontStyle;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does settings on cancel click.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Set enability for newly added controls for pickup time
        /// </summary>
        private void OnCancelClick()
        {
            try
            {
                this.btnClose.Enabled = true;
                this.lblGrossNumber.Text = "0";
                this.lblTareNumber.Text = "0";
                this.lblTareWt.Text = "0";
                this.lblNetNumber.Text = "0";
                this.lblRFIDCode1.Text = string.Empty;
                this.lblCartColor.Text = string.Empty;
                this.txtCartID.Enabled = true;
                this.btnManualCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.dtpPickupDate.Enabled = true;
                this.cboPickupTimeHrs.Enabled = true;
                this.cboPickupTimeMins.Enabled = true;
                this.cboPickupTimeAmPm.Enabled = true;
                this.rdoPickupTimeCustom.Checked = true;
                this.rdoPickupTimeCustom.Enabled = true;
                this.rdoPickupTime1.Visible = true;
                this.rdoPickupTime2.Visible = true;
                this.rdoPickupTime3.Visible = true;
                this.txtCartsLeftBehind.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                //this.isCartManuanlyEntered = true;

                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;

                if (this.dgvPending.Rows.Count > 0)
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                }

                this.btnNextCart.Enabled = false;
                this.btnCancel.Enabled = false;

                this.btnSelectCartID.Select();
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;

                this.VisibleCart(false, 0, false);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            try
            {
                // Set values for IS header
                this.objIncomingSoilHeader = new Entities.IncomingSoilHeader();

                if (this.operation == Enums.OperationEnum.Create)
                {
                    this.incomingSoilHeaderNumber = BL.IncomingSoil.GetNextIncomingSoilNumber();
                }

                this.objIncomingSoilHeader.IncomingSoilNumber = this.incomingSoilHeaderNumber;
                this.objIncomingSoilHeader.CustomerID = this.customerID;

                if (Convert.ToInt32(this.cboWeighmaster.SelectedValue) > 0)
                {
                    this.objIncomingSoilHeader.WeighmasterID =
                        Convert.ToInt32(this.cboWeighmaster.SelectedValue);
                }
                else
                {
                    this.objIncomingSoilHeader.WeighmasterID = TenderCareInformationSystemForm.UserID;
                }

                this.objIncomingSoilHeader.DriverID = this.driverID;
                this.objIncomingSoilHeader.DateTimeProcessed = DateTime.Now;
                this.objIncomingSoilHeader.PickupDateTime = this.dtpPickupDate.Value;

                if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs = this.cboPickupTimeHrs.Text.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs = "1";
                }

                if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins = this.cboPickupTimeMins.Text.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins = "1";
                }

                this.objIncomingSoilHeader.PickupDateTimeAmPm = this.cboPickupTimeAmPm.Text.Trim();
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
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Added new functionality to insert cart location while IS
        /// Modified By : Suvarna S.    Date : 20-Sept-2011
        /// Mod Reason  : Added few more parameters in cart location insert 
        /// ie. UserID, WeighmasterID, DriverID
        /// </summary>
        private void PerformInsert()
        {
            try
            {
                this.SetValues();

                // Entery in Incoming Soil and Event log
                BL.IncomingSoil objBLIncomingSoil = new BL.IncomingSoil();
                objBLIncomingSoil.IncomingSoilHeaderInsert(
                    this.objIncomingSoilHeader, this.customerID, this.divisionID);

                foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                {
                    if (Convert.ToInt32(dgvRow.Cells["CustomerID"].Value) == this.customerID)
                    {
                        this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                        this.objIncomingSoilDetail.IncomingSoilNumber = this.txtISNumber.Text.Trim();
                        this.objIncomingSoilDetail.LinenTypeID = 0;

                        if (!string.IsNullOrEmpty(
                            Convert.ToString(dgvRow.Cells["CustomerDivisionID"].Value)))
                        {
                            this.objIncomingSoilDetail.CustomerDivisionID =
                                Convert.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.CustomerDivisionID = 0;
                        }

                        if (!string.IsNullOrEmpty(
                            Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value)))
                        {
                            this.objIncomingSoilDetail.HumanReadableCartID =
                                Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.HumanReadableCartID = 0;
                        }

                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;

                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["CartColor"].Value)))
                        {
                            this.objIncomingSoilDetail.CartColor =
                                Convert.ToString(dgvRow.Cells["CartColor"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.CartColor = string.Empty;
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["GrossWt"].Value)))
                        {
                            this.objIncomingSoilDetail.GrossWeight =
                                Convert.ToInt32(dgvRow.Cells["GrossWt"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.GrossWeight = 0;
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["TareWt"].Value)))
                        {
                            this.objIncomingSoilDetail.TareWeight =
                                Convert.ToInt32(dgvRow.Cells["TareWt"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.TareWeight = 0;
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dgvRow.Cells["NetWt"].Value)))
                        {
                            this.objIncomingSoilDetail.NetWeight =
                                Convert.ToInt32(dgvRow.Cells["NetWt"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.NetWeight = 0;
                        }

                        this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                        if (!string.IsNullOrEmpty(
                            Convert.ToString(dgvRow.Cells["IsCartManuallyEntered"].Value)))
                        {
                            this.objIncomingSoilDetail.IsCartManualyEntered =
                                Convert.ToBoolean(dgvRow.Cells["IsCartManuallyEntered"].Value);
                        }
                        else
                        {
                            this.objIncomingSoilDetail.IsCartManualyEntered = false;
                        }

                        BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                        objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                            this.objIncomingSoilDetail, this.customerID, this.divisionID);

                        // Set values and Insert record into cart location
                        Entities.CartLocation objCartLocation = new Entities.CartLocation();
                        objCartLocation.MachineRedableCartID = string.Empty;
                        objCartLocation.HumanRedableCartID =
                            Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                        objCartLocation.Location = 1;
                        objCartLocation.CustomerIDTo = this.customerID;

                        objCartLocation.Date = DateTime.Now;

                        if (Convert.ToInt32(DateTime.Now.Hour) < 10)
                        {
                            objCartLocation.TimeHrs = "0" + Convert.ToString(DateTime.Now.Hour);
                        }
                        else
                        {
                            objCartLocation.TimeHrs = Convert.ToString(DateTime.Now.Hour);
                        }

                        objCartLocation.TimeMins = Convert.ToString(DateTime.Now.Minute);

                        if (Convert.ToInt32(objCartLocation.TimeHrs) > 12)
                        {
                            objCartLocation.TimeAmPm = "PM";
                        }
                        else
                        {
                            objCartLocation.TimeAmPm = "AM";
                        }

                        //objCartLocation.Date = this.dtpPickupDate.Value;
                        //objCartLocation.TimeHrs = this.cboPickupTimeHrs.Text.Trim();
                        //objCartLocation.TimeMins = this.cboPickupTimeMins.Text.Trim();
                        //objCartLocation.TimeAmPm = this.cboPickupTimeAmPm.Text.Trim();

                        objCartLocation.TransferID = this.txtISNumber.Text.Trim();
                        objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                        objCartLocation.WeighmasterID = this.weightmasterID;
                        objCartLocation.DriverID = this.driverID;

                        BL.CartLocation.CartLocationInsert(objCartLocation,
                            Convert.ToString(Classes.Common.SplitString(
                            Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                        // Update current cart location
                        Entities.Cart objCart = new Entities.Cart();
                        BL.Cart.CartCurrentLocationUpdate(
                            Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), 1, 0);

                        // Update OC delete flag
                        BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                            , this.divisionID
                            , Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), true);

                        // Entry in event log
                        BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                            Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value), ""
                            , "Incoming Soil Number - " + this.txtISNumber.Text.Trim()
                            , "Date - " + this.dtpPickupDate.Value
                            , "Customer - " + this.customerID
                            , "Division - " + this.divisionID
                            , "Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":"
                            + this.cboPickupTimeMins.Text.Trim() + " "
                            + this.cboPickupTimeAmPm.Text.Trim()
                            , "Weighmaster - " + this.cboWeighmaster.SelectedValue
                            , "Driver - " + this.cboDriver.SelectedValue
                            , "Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim()
                            , "Cart - " + this.txtCartID.Text.Trim()
                            , "Gross Weight - " + this.lblGrossNumber.Text.Trim()
                            , "Tare Weight - " + this.lblTareNumber.Text.Trim()
                            , "Net Weight - " + this.lblNetNumber.Text.Trim()
                            , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                            , string.Empty, string.Empty, string.Empty);
                    }
                }

                this.dtPending.Clear();

                // Next outgoing clean cart setting
                this.NextCartSettings();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function performs necessary validations before inserting data into database.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void OnSoilInCompleteClick()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    BL.IncomingSoil.IncomingSoilHeaderDetailDelete(this.incomingSoilHeaderNumber);

                    this.PerformInsert();

                    // After completeing soil in, delete records from temp table header.
                    BL.IncomingSoil.IncomingSoilTempHeaderDeleteCustomer(this.customerID);

                    // After completeing soil in, delete records from temp table.
                    BL.IncomingSoil.IncomingSoilTempDeleteCustomer(this.customerID);

                    this.btnScale.Enabled = false;
                    this.btnManualWtEntry.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    this.btnCancel.Enabled = false;

                    this.lblGrossNumber.Text = "0";
                    this.lblTareNumber.Text = "0";
                    this.lblTareWt.Text = "0";
                    this.lblNetNumber.Text = "0";
                    this.lblCartColor.Text = string.Empty;
                    this.txtCartID.Text = string.Empty;
                    this.txtCartID.ForeColor = Color.Black;
                    //this.isCartManuanlyEntered = true;


                    if (this.dgvPending.Rows.Count > 0)
                    {
                        bool isPUInfoValid = true;

                        if (this.operation == Enums.OperationEnum.Create)
                        {
                            isPUInfoValid = this.ValidatePUInfo();
                        }

                        if (isPUInfoValid)
                        {
                            this.btnSoilInComplete.Enabled = true;
                        }
                    }
                    else
                    {
                        this.btnSoilInComplete.Enabled = false;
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
        /// Function sets time combobox text
        /// Created By  : Suvarna S.    Date : 15-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="arrayValues">Values to assign to comboboxes</param>
        private void SetComboIndex(string[] arrayValues)
        {
            try
            {
                if (arrayValues[0] != "*")
                {
                    this.cboPickupTimeHrs.Text = arrayValues[0];
                    this.cboPickupTimeMins.Text = arrayValues[1];
                    this.cboPickupTimeAmPm.Text = arrayValues[2];
                }
                else
                {
                    this.cboPickupTimeHrs.SelectedIndex = -1;
                    this.cboPickupTimeMins.SelectedIndex = -1;
                    this.cboPickupTimeAmPm.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will set cart icon backcolor and fore color of labes on it
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetBackcolorOfCartColor(bool colorFlag, string colorRGB)
        {
            try
            {
                if (!colorFlag)
                {
                    this.lblCartColor.BackColor =
                        System.Drawing.ColorTranslator.FromHtml(string.Empty);
                    this.lblTareWt.ForeColor =
                        System.Drawing.ColorTranslator.FromHtml(string.Empty);
                    this.lblCartID.ForeColor =
                        System.Drawing.ColorTranslator.FromHtml(string.Empty);

                    this.lblCartColor.ForeColor =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                        Classes.Common.ToHexColor(colorRGB)));
                    this.lblTareWt.ForeColor =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                        Classes.Common.ToHexColor(colorRGB)));
                    this.lblCartID.ForeColor =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(colorRGB)));
                }
                else
                {
                    this.lblCartColor.BackColor = System.Drawing.ColorTranslator.FromHtml(
                           Classes.Common.ToHexColor(colorRGB));

                    this.lblTareWt.BackColor = System.Drawing.ColorTranslator.FromHtml(
                           Classes.Common.ToHexColor(colorRGB));

                    this.lblCartID.BackColor = System.Drawing.ColorTranslator.FromHtml(
                           Classes.Common.ToHexColor(colorRGB));

                    System.Drawing.Color clrContras =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras)
                        > 130 ? Color.White : Color.Black);
                    this.lblCartColor.ForeColor = clrContras;
                    this.lblTareWt.ForeColor = clrContras;
                    this.lblCartID.ForeColor = clrContras;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function deletes data from OC and updates the datagridview.
        /// Created By  : Suvarna S.    Date : 25-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCartsProcessedCellClick()
        {
            try
            {
                int seqNo = Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["SeqSave"].Value);
                string macID = Convert.ToString(
                    this.dgvPending.SelectedRows[0].Cells["MachineReadableCartID"].Value);

                int index = this.dgvPending.SelectedRows[0].Index;

                //if (macID == this.rfidData)
                if (index == 0)
                {
                    this.rfidData = string.Empty;
                    this.preservedRFIDData = string.Empty;
                }

                this.dgvPending.Rows.RemoveAt(this.dgvPending.SelectedRows[0].Index);

                BL.IncomingSoil.IncomingSoilTempDeleteSingle(seqNo);

                if (this.dgvPending.Rows.Count > 0)
                {
                    //if (this.ValidatePUInfo())
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }

                    int count = this.dgvPending.Rows.Count;

                    foreach (DataGridViewRow row in this.dgvPending.Rows)
                    {
                        row.Cells["Seq"].Value = count;
                        count = count - 1;
                    }

                    this.dgvPending.Rows[0].Selected = true;
                }
                else
                {
                    // After completeing soil in, delete records from temp table header.
                    BL.IncomingSoil.IncomingSoilTempHeaderDelete();

                    this.btnSoilInComplete.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventRFIDThreadlog(string id)
        {
            try
            {
                Entities.EventLog objEventLog = new Entities.EventLog();
                objEventLog.TransactionType = "Wts";
                objEventLog.OperationType = "Read";
                objEventLog.TransactionID = "";
                objEventLog.UserID = TenderCareInformationSystemForm.UserID;
                objEventLog.Date = DateTime.Now;
                objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
                objEventLog.LoggedOut = DateTime.Now;
                objEventLog.Data = id;

                BL.EventLog.EventLogInsert(objEventLog);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will validate cart on cart id text box leave event.
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private bool ValidateCart(object sender, EventArgs e)
        {
            bool isCartAlreadyProcessed = false;

            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                this.isCurrentCartValidated = true;

                bool doesCartExists = true;

                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim())
                    && (this.txtCartID.Text.Trim() != "0"))
                {
                    doesCartExists = BL.Cart.CheckHumanRedableIDExists(Convert.ToInt32(this.txtCartID.Text.Trim()));
                }
                else
                {
                    doesCartExists = BL.Cart.CheckMachineRedableIDExists(this.lblRFIDCode1.Text.Trim());
                }

                if (doesCartExists)
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();

                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim())
                        && (this.txtCartID.Text.Trim() != "0"))
                    {
                        objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));
                    }
                    else
                    {
                        objCart = BL.Cart.CartSelectSingleForMachinReadableID(this.lblRFIDCode1.Text.Trim());
                    }

                    if ((objCart != null) && (objCart.Count > 0))
                    {
                        this.lblTareNumber.Text = Convert.ToString(objCart[0].TareWeight);
                        this.lblTareWt.Text = Convert.ToString(objCart[0].TareWeight);
                        this.lblCartColor.Text = Convert.ToString(objCart[0].Color);

                        this.txtCartID.Text = Convert.ToString(objCart[0].HumanRedableCartID);

                        //this.lblRFIDCode1.Text = Convert.ToString(objCart[0].MachineRedableCartID);

                        if (!string.IsNullOrEmpty(Convert.ToString(objCart[0].ColorVisual)))
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    this.VisibleCart(false, 0, false);
                                    isCartAlreadyProcessed = true;
                                    break;
                                }
                                else
                                {
                                    this.VisibleCart(true
                                        , Convert.ToInt32(objCart[0].SwivelQuantity)
                                        , Convert.ToBoolean(objCart[0].HangerBar));
                                    this.SetBackcolorOfCartColor(
                                        true, Convert.ToString(objCart[0].ColorVisual));
                                }
                            }

                            this.VisibleCart(true, Convert.ToInt32(objCart[0].SwivelQuantity)
                                        , Convert.ToBoolean(objCart[0].HangerBar));

                            this.SetBackcolorOfCartColor(
                                true, Convert.ToString(objCart[0].ColorVisual));
                        }
                        else
                        {
                            this.VisibleCart(false, 0, false);
                            this.SetBackcolorOfCartColor(false, "255,255,255");
                        }

                        if (!string.IsNullOrEmpty(this.lblRFIDCode1.Text.Trim()))
                        {
                            this.isManchineReadableIDAssigned = true;
                        }
                        else
                        {
                            this.isManchineReadableIDAssigned = false;
                        }

                        if (!string.IsNullOrEmpty(this.lblRFIDCode1.Text.Trim()))
                        {
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(
                                this.lblRFIDCode1.Text.Trim()));
                        }

                        if (!isCartAlreadyProcessed)
                        {
                            //if (!this.isManchineReadableIDAssigned)
                            //{
                            //    int humanID = BL.Cart.GetCartDetailsForMachineReadableCartID(
                            //        this.machineReadableCartID);

                            //    if (humanID == 0)
                            //    {
                            //        if (!string.IsNullOrEmpty(this.machineReadableCartID))
                            //        {
                            //            this.drResult = 
                            //                this.CallCreateCartForm(Enums.OperationEnum.Edit);

                            //            if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
                            //            {
                            //                this.isManchineReadableIDAssigned = true;
                            //            }
                            //            else
                            //            {
                            //                this.isManchineReadableIDAssigned = false;
                            //                this.EnableButtons(false);
                            //            }
                            //        }
                            //    }
                            //    else
                            //    {
                            //        this.machineReadableCartID = string.Empty;
                            //    }
                            //}

                            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                            {
                                if ((this.isManchineReadableIDAssigned)
                                    || (string.IsNullOrEmpty(this.machineReadableCartID))
                                    || this.humanReadableCartID > 0)
                                {
                                    int[] cartLocation = BL.CartLocation.GetCartLocation(
                                        Convert.ToInt32(this.txtCartID.Text.Trim()));

                                    if (this.customerID != cartLocation[1])
                                    {
                                        string[] cartColors = BL.Customer.GetCartColorsForCustomer(
                                            this.customerID);

                                        if (this.lblCartColor.Text.Trim() !=
                                            "<" + Convert.ToString(Enums.SelectAllEnum.Unknown) + ">")
                                        {
                                            if (!cartColors.Contains(this.lblCartColor.Text.Trim()))
                                            {
                                                if (this.btnPause.Text == "II &Pause")
                                                {
                                                    ActivateReportsForm objMessageForm =
                                                        new ActivateReportsForm(Enums.OperationEnum.Continue
                                                        , 375, 148, 106, 85, 187, 85, "Continue"
                                                        , "Cancel", 344, 37
                                                        , "Cart color has not been assigned " +
                                                        "to this customer."
                                                        , Enums.MessageFormEnum.
                                                        CartColorNotBeenAssignedToCustomer
                                                        , 75, 25, 75, 25);
                                                    objMessageForm.TopMost = true;
                                                    objMessageForm.ShowDialog();

                                                    this.drResult = objMessageForm.DrResult;

                                                    if (this.drResult ==
                                                        System.Windows.Forms.DialogResult.Cancel)
                                                    {
                                                        this.txtCartID.Text = string.Empty;
                                                        this.txtCartID.ForeColor = Color.Black;

                                                        this.VisibleCart(false, 0, false);
                                                        this.SetBackcolorOfCartColor(
                                                            false, "255,255,255");
                                                        return false;
                                                    }
                                                }
                                            }

                                            if (objCart[0].CurrentLocation != 1)
                                            {
                                                if (this.customerID !=
                                                    Convert.ToInt32(objCart[0].CurrentCustomerID))
                                                {
                                                    if (this.btnPause.Text == "II &Pause")
                                                    {
                                                        string customerName =
                                                            BL.Customer.GetCustomerName(
                                                            objCart[0].CurrentCustomerID);

                                                        this.drResult = MessageBox.Show(
                                                            "Cart's current location is " +
                                                            customerName +
                                                            ", other than the customer selected."
                                                            , "", MessageBoxButtons.OK);
                                                    }
                                                }
                                            }

                                            if (Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                                            {
                                                if (this.btnPause.Text == "II &Pause")
                                                {
                                                    string notes = "Call Maintenance \n" +
                                                        Convert.ToString(objCart[0].Notes) + "\n" +
                                                        "Call Maintenance";

                                                    MessageBox.Show("This cart has maintenenace " +
                                                        "hold set. \n\n" + notes);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            MessageBox.Show("Please assign cart color " +
                                                "by using edit cart button");
                                            this.btnEditCart.Select();
                                            return false;
                                        }
                                    }
                                }
                                else
                                {
                                    this.EnableButtons(false);
                                    return false;
                                }
                            }
                        }
                    }
                    else
                    {
                        this.txtCartID.Select();
                    }
                }
                else
                {
                    this.EnableButtons(false);

                    ActivateReportsForm objMessageForm = new ActivateReportsForm(
                        Enums.OperationEnum.Create, 203, 148
                        , 19, 85, 100, 85, "Create", "Cancel", 173, 37
                        , "Cart does not exist."
                        , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.drResult = this.CallCreateCartForm(Enums.OperationEnum.Create);

                        if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
                        {
                            this.ValidateCart(sender, e);
                            this.EnableButtons(false);
                            return false;
                        }
                        else
                        {
                            this.EnableButtons(false);
                            return false;
                        }
                    }
                    else
                    {
                        this.txtCartID.Select();
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Function will read RFID code on button click and perform action after that
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void OnCartIDClick(object sender, EventArgs e)
        {
            try
            {
                // Get port name
                rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                    , true);

                if (!string.IsNullOrEmpty(rfidPort))
                {
                    this.lblMode.Text = "Mode : C";

                    this.btnSelectCartID.Select();
                    this.btnSelectCartID.Enabled = false;
                    this.btnManualWtEntry.Enabled = false;
                    this.btnScale.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    this.btnClose.Enabled = false;
                    this.btnCancel.Enabled = false;

                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }

                    this.btnSoilInComplete.Enabled = false;
                    this.dgvPending.Enabled = false;
                    this.btnSelectCustomer.Enabled = false;
                    this.btnSelectCustomerDivision.Enabled = false;
                    this.btnManualCartID.Enabled = false;
                    this.btnEditCart.Enabled = false;

                    Application.DoEvents();

                    this.PerformAfterGettingRFIDCode(sender, e, false);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                this.machineReadableCartID = string.Empty;
                this.lblRFIDCode1.Text = string.Empty;
                this.txtCartID.Select();
                this.txtCartID.Enabled = true;
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.btnManualCartID.Enabled = true;
                this.btnEditCart.Enabled = true;
                this.btnClose.Enabled = true;
                this.btnSelectCartID.Enabled = true;

                if (this.dgvPending.Rows.Count > 0)
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }

                    this.dgvPending.Enabled = true;
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                    this.dgvPending.Enabled = false;
                }
            }
            finally
            {
                //serialPortRFID.Close();
            }
        }

        /// <summary>
        /// Function will perform action when cart id textbox loses the focus.
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCartIDLeave(object sender, EventArgs e)
        {
            try
            {
                bool cartAlreadyProcessed = false;

                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    // Set color of cart id text.
                    if (Convert.ToBoolean(this.isCartManuanlyEntered))
                    {
                        string machID = BL.Cart.GetMachineReadableCartID(
                            Convert.ToInt32(this.txtCartID.Text.Trim()));

                        if (!string.IsNullOrEmpty(machID))
                        {
                            this.txtCartID.ForeColor = Color.Red;
                        }
                        else
                        {
                            this.txtCartID.ForeColor = Color.Purple;
                        }
                    }
                    else
                    {
                        this.lblRFIDCode1.Text = this.rfidData;
                        this.txtCartID.ForeColor = Color.Black;
                    }

                    //this.grossWeight = this.GetScaleWeight();

                    //if (!string.IsNullOrEmpty(this.grossWeight))
                    {
                        if (this.dgvPending.Rows.Count > 0)
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    if (dgvRow.Index != 0)
                                    {
                                        cartAlreadyProcessed = true;
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;

                                        break;
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(this.txtCartID.Text.Trim()) ==
                                                Convert.ToInt32(
                                                this.dgvPending.Rows[0].Cells["HumanReadableCartID"].Value))
                                        {
                                            MessagePopup objMessagePopup = new MessagePopup();
                                            objMessagePopup.MessageText =
                                                "This cart was the most recent one processed.";
                                            objMessagePopup.WindowBackColor = Color.Cyan;
                                            objMessagePopup.WindowForeColor = Color.Black;
                                            objMessagePopup.TimerInterval = 5000;
                                            objMessagePopup.TopMost = true;
                                            objMessagePopup.ShowDialog();
                                            this.VisibleCart(false, 0, false);
                                            this.txtCartID.Text = string.Empty;
                                            this.txtCartID.ForeColor = Color.Black;
                                            this.lblRFIDCode1.Text = string.Empty;
                                            this.isCartManuanlyEntered = true;
                                            this.rfidData = string.Empty;

                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    if (!cartAlreadyProcessed)
                    {
                        if (!this.isCurrentCartValidated)
                        {
                            this.isCartValid = this.ValidateCart(sender, e);
                        }

                        if (this.isCartValid)
                        {
                            this.EnableButtons(true);
                            this.btnSoilInComplete.Enabled = false;

                            Application.DoEvents();

                            this.btnManualWtEntry.Enabled = true;
                            this.btnScale.Enabled = true;
                            this.btnNextCart.Enabled = true;
                            this.btnCancel.Enabled = true;
                            this.btnClose.Enabled = false;
                            this.btnSelectCustomer.Enabled = true;
                            this.btnSelectCustomerDivision.Enabled = true;
                            this.btnManualCartID.Enabled = true;
                            this.btnEditCart.Enabled = true;

                            this.btnScale_Click(sender, e);
                        }
                    }
                    else
                    {
                        //this.rfidData = string.Empty;

                        // Get port name
                        rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                            , true);

                        //BackgroundWorker 
                        if (bw != null)
                        {
                            bw.WorkerSupportsCancellation = true;
                            bw.CancelAsync();
                            bw.Dispose();
                        }

                        bw = new BackgroundWorker();
                        bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                        bw.RunWorkerCompleted +=
                            new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                        bw.RunWorkerAsync();
                    }
                }
                else
                {
                    //this.rfidData = string.Empty;

                    // Get port name
                    rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    //BackgroundWorker 
                    if (bw != null)
                    {
                        bw.WorkerSupportsCancellation = true;
                        bw.CancelAsync();
                        bw.Dispose();
                    }

                    bw = new BackgroundWorker();
                    bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                    bw.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will save control state before stopping RFID read
        /// and disable all controls in that mode.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="disabilityFlag">whether to enable/disable controls.</param>
        private void SaveStateAndDisable(bool disabilityFlag)
        {
            this.controlStates[0] = this.txtISNumber.Enabled;
            this.controlStates[1] = this.dtpPickupDate.Enabled;
            this.controlStates[2] = this.btnSelectCustomer.Enabled;
            this.controlStates[3] = this.btnSelectCustomerDivision.Enabled;
            this.controlStates[4] = this.rdoPickupTimeCustom.Enabled;
            this.controlStates[5] = this.rdoPickupTime1.Enabled;
            this.controlStates[6] = this.rdoPickupTime2.Enabled;
            this.controlStates[7] = this.rdoPickupTime3.Enabled;
            this.controlStates[8] = this.cboPickupTimeHrs.Enabled;
            this.controlStates[9] = this.cboPickupTimeMins.Enabled;
            this.controlStates[10] = this.cboPickupTimeAmPm.Enabled;
            this.controlStates[11] = this.cboWeighmaster.Enabled;
            this.controlStates[12] = this.cboDriver.Enabled;
            this.controlStates[13] = this.txtCartsLeftBehind.Enabled;
            this.controlStates[14] = this.txtCartID.Enabled;
            this.controlStates[15] = this.btnManualWtEntry.Enabled;
            this.controlStates[16] = this.btnSetup.Enabled;
            this.controlStates[17] = this.btnNextCart.Enabled;
            this.controlStates[18] = this.btnCancel.Enabled;
            this.controlStates[19] = this.dgvPending.Enabled;
            this.controlStates[20] = this.btnSetup.Enabled;
            this.controlStates[21] = this.btnManualCartID.Enabled;
            this.controlStates[22] = this.btnEditCart.Enabled;
            this.controlStates[23] = this.btnClose.Enabled;
            this.controlStates[24] = this.btnSoilInComplete.Enabled;

            this.txtISNumber.Enabled = disabilityFlag;
            this.dtpPickupDate.Enabled = disabilityFlag;
            this.btnSelectCustomer.Enabled = disabilityFlag;
            this.btnSelectCustomerDivision.Enabled = disabilityFlag;
            this.rdoPickupTimeCustom.Enabled = disabilityFlag;
            this.rdoPickupTime1.Enabled = disabilityFlag;
            this.rdoPickupTime2.Enabled = disabilityFlag;
            this.rdoPickupTime3.Enabled = disabilityFlag;
            this.cboPickupTimeHrs.Enabled = disabilityFlag;
            this.cboPickupTimeMins.Enabled = disabilityFlag;
            this.cboPickupTimeAmPm.Enabled = disabilityFlag;
            this.cboWeighmaster.Enabled = disabilityFlag;
            this.cboDriver.Enabled = disabilityFlag;
            this.txtCartsLeftBehind.Enabled = disabilityFlag;
            this.txtCartID.Enabled = disabilityFlag;
            this.btnManualWtEntry.Enabled = disabilityFlag;
            this.btnSetup.Enabled = disabilityFlag;
            this.btnNextCart.Enabled = disabilityFlag;
            this.btnCancel.Enabled = disabilityFlag;
            this.dgvPending.Enabled = disabilityFlag;
            this.btnSetup.Enabled = disabilityFlag;
            this.btnManualCartID.Enabled = disabilityFlag;
            this.btnEditCart.Enabled = disabilityFlag;
            this.btnClose.Enabled = disabilityFlag;
            this.btnSoilInComplete.Enabled = disabilityFlag;
        }

        /// <summary>
        /// Function will restore control state after resuming RFID read.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void RestoreStateAndEnable()
        {
            this.txtISNumber.Enabled = this.controlStates[0];
            this.dtpPickupDate.Enabled = this.controlStates[1];
            this.btnSelectCustomer.Enabled = this.controlStates[2];
            this.btnSelectCustomerDivision.Enabled = this.controlStates[3];
            this.rdoPickupTimeCustom.Enabled = this.controlStates[4];
            this.rdoPickupTime1.Enabled = this.controlStates[5];
            this.rdoPickupTime2.Enabled = this.controlStates[6];
            this.rdoPickupTime3.Enabled = this.controlStates[7];
            this.cboPickupTimeHrs.Enabled = this.controlStates[8];
            this.cboPickupTimeMins.Enabled = this.controlStates[9];
            this.cboPickupTimeAmPm.Enabled = this.controlStates[10];
            this.cboWeighmaster.Enabled = this.controlStates[11];
            this.cboDriver.Enabled = this.controlStates[12];
            this.txtCartsLeftBehind.Enabled = this.controlStates[13];
            this.txtCartID.Enabled = this.controlStates[14];
            this.btnManualWtEntry.Enabled = this.controlStates[15];
            this.btnSetup.Enabled = this.controlStates[16];
            this.btnNextCart.Enabled = this.controlStates[17];
            this.btnCancel.Enabled = this.controlStates[18];
            this.dgvPending.Enabled = this.controlStates[19];
            this.btnSetup.Enabled = this.controlStates[20];
            this.btnManualCartID.Enabled = this.controlStates[21];
            this.btnEditCart.Enabled = this.controlStates[22];
            this.btnClose.Enabled = this.controlStates[23];
            this.btnSoilInComplete.Enabled = this.controlStates[24];
        }

        /// <summary>
        /// Function will allow user to change division for already processed carts.
        /// Created By  : Suvarna S.    Date : 12-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnChangeDivisionClick()
        {
            try
            {
                if (this.dgvPending.SelectedRows.Count > 0)
                {
                    IncomingSoilChangeDivisionForm objChangeDiv = new IncomingSoilChangeDivisionForm();
                    objChangeDiv.CustomerDivision = Convert.ToString(
                        this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                    objChangeDiv.CustomerDivisionID = Convert.ToInt32(
                        this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value);

                    objChangeDiv.ShowDialog();

                    this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value =
                        objChangeDiv.CustomerDivision;
                    this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value =
                        objChangeDiv.CustomerDivisionID;

                    objChangeDiv.Dispose();

                    if (this.operation == Enums.OperationEnum.Edit)
                    {
                        BL.IncomingSoil.IncomingSoilDetailUpdateDivision(this.txtISNumber.Text.Trim()
                            , Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value));
                    }
                    else
                    {
                        BL.IncomingSoil.IncomingSoilTempUpdateDivision(
                             Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["Seq"].Value)
                            , Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value)
                            , Convert.ToString(this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value));
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion General Functions

        #region Communication Functions

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 13-Dec-2011
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode(object sender, EventArgs e, bool flag)
        {
            try
            {
                string data = string.Empty;

                if (!flag)
                {
                    data = this.ReadRFID();
                }
                else
                {
                    data = this.rfidData;
                }

                lblRFIDCode1.Text = data;

                if (!string.IsNullOrEmpty(data))
                {
                    if ((data == this.preservedRFIDData)
                        && (this.isCartManuanlyEntered)//)
                        || ((data != this.preservedRFIDData)))
                    {
                        this.machineReadableCartID = data;

                        int humanReadble = 0;

                        if (!string.IsNullOrEmpty(data))
                        {
                            bool isCodeValid =
                                Classes.Common.IsTransponderCodeValid(data);

                            if (isCodeValid)
                            {
                                this.lblMode.Text = "Mode : KM";

                                if (BL.Cart.CheckMachineRedableIDExists(data))
                                {
                                    this.humanRead =
                                        BL.Cart.GetCartDetailsForMachineReadableCartID(
                                        data);
                                    this.humanReadableCartID = this.humanRead;

                                    this.cartID = Convert.ToString(
                                        BL.Cart.GetCartDetailsForMachineReadableCartID(
                                        data));
                                    this.txtCartID.Text = Convert.ToString(
                                        BL.Cart.GetCartDetailsForMachineReadableCartID(
                                        data));
                                    humanReadble = this.humanRead;
                                }
                                else
                                {
                                    humanReadble = 0;
                                }

                                if ((data != string.Empty)
                                    || (humanReadble != 0))
                                {
                                    this.btnSoilInComplete.Enabled = false;
                                }
                                else
                                {
                                    bool isPUInfoValid = true;

                                    if (this.operation == Enums.OperationEnum.Create)
                                    {
                                        isPUInfoValid = this.ValidatePUInfo();
                                    }

                                    if (isPUInfoValid)
                                    {
                                        this.btnSoilInComplete.Enabled = true;
                                    }
                                }

                                if (humanReadble != 10000)
                                {
                                    if (this.preservedMachineReadableID != this.machineReadableCartID)
                                    {
                                        if (humanReadble != 0)
                                        {
                                            this.isManchineReadableIDAssigned = true;

                                            this.txtCartID.Text = Convert.ToString(
                                                BL.Cart.GetCartDetailsForMachineReadableCartID(
                                                data));
                                            //this.isCartManuanlyEntered = false;


                                            this.txtCartID.Select();

                                            this.cartIDLeaveFlag = true;

                                            this.OnCartIDLeave(sender, e);
                                        }
                                        else
                                        {
                                            if (this.ValidateForm())
                                            {
                                                if (!string.IsNullOrEmpty(this.machineReadableCartID))
                                                {
                                                    this.VisibleCart(false, 0, false);
                                                    this.isManchineReadableIDAssigned = false;
                                                    MessageBox.Show("Unknown transponder code. " +
                                                        "Please enter Cart ID# manually.");
                                                    this.txtCartID.Text = string.Empty;
                                                    this.txtCartID.ForeColor = Color.Black;
                                                    //this.isCartManuanlyEntered = true;

                                                    this.txtCartID.Select();
                                                }
                                            }
                                            else
                                            {
                                                this.VisibleCart(false, 0, false);
                                                this.isManchineReadableIDAssigned = false;
                                                MessageBox.Show("Setup must be complete prior " +
                                                    "to processing carts.");
                                                this.txtCartID.Text = string.Empty;
                                                this.txtCartID.ForeColor = Color.Black;
                                                //this.isCartManuanlyEntered = true;

                                                this.txtCartID.Select();
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (humanReadble != 0)
                                        {
                                            this.isManchineReadableIDAssigned = true;

                                            this.txtCartID.Text = Convert.ToString(
                                                BL.Cart.GetCartDetailsForMachineReadableCartID(
                                                data));
                                            //this.isCartManuanlyEntered = false;



                                            this.txtCartID.Select();

                                            this.cartIDLeaveFlag = true;
                                            this.OnCartIDLeave(sender, e);
                                        }
                                    }
                                }
                                else
                                {
                                    this.isManchineReadableIDAssigned = true;
                                    txtCartID.Text = string.Empty;
                                    //this.isCartManuanlyEntered = true;

                                    this.txtCartID.Select();

                                    this.cartIDLeaveFlag = true;

                                    this.EnableButtons(true);

                                    Application.DoEvents();

                                    this.btnManualWtEntry.Enabled = false;
                                    this.btnScale.Enabled = false;
                                    this.btnNextCart.Enabled = false;
                                    this.btnCancel.Enabled = false;
                                    this.btnClose.Enabled = true;
                                }
                            }
                            else
                            {
                                this.InsertEventlog("RFID Data - " + this.rfidData +
                                    " Lable text - " + this.lblRFIDCode1.Text);

                                // Start Comment - 11-April-2012
                                //MessageBox.Show("Transponder code invalid. Try again.");
                                //this.lblRFIDCode1.Text = string.Empty;
                                ////this.OnCartIDClick(sender, e);
                                // End Comment - 11-April-2012

                                // Start Code - 11-April-2012
                                //cartAlreadyProcessed = true;
                                MessagePopup objMessagePopup = new MessagePopup();
                                objMessagePopup.MessageText = "Transponder code invalid. Try again.";
                                objMessagePopup.TimerInterval = 3000;
                                objMessagePopup.ShowDialog();
                                this.lblRFIDCode1.Text = string.Empty;
                                // End Code - 11-April-2012 

                                this.isCartManuanlyEntered = true;
                                this.rfidData = string.Empty;

                                //BackgroundWorker 
                                if (bw != null)
                                {
                                    bw.WorkerSupportsCancellation = true;
                                    bw.CancelAsync();
                                    bw.Dispose();
                                }

                                bw = new BackgroundWorker();
                                bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                                bw.RunWorkerCompleted +=
                                    new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                                bw.RunWorkerAsync();
                            }
                        }
                        else
                        {
                            //this.OnCartIDClick(sender, e);
                            this.isCartManuanlyEntered = true;
                            this.rfidData = string.Empty;

                            //BackgroundWorker 
                            if (bw != null)
                            {
                                bw.WorkerSupportsCancellation = true;
                                bw.CancelAsync();
                                bw.Dispose();
                            }

                            bw = new BackgroundWorker();
                            bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                            bw.RunWorkerCompleted +=
                                new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                            bw.RunWorkerAsync();
                        }
                    }
                    else
                    {
                        //cartAlreadyProcessed = true;  
                        this.txtCartID.Text = Convert.ToString(
                            BL.Cart.GetCartDetailsForMachineReadableCartID(data));

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            if (Convert.ToString(this.dgvPending.Rows[0].Cells["MachineReadableCartID"].Value) == data)
                            {
                                MessagePopup objMessagePopup = new MessagePopup();
                                objMessagePopup.MessageText = "This cart was the most recent one processed.";
                                objMessagePopup.TimerInterval = 7000;
                                objMessagePopup.ShowDialog();
                                this.VisibleCart(false, 0, false);
                                this.txtCartID.Text = string.Empty;
                                this.txtCartID.ForeColor = Color.Black;
                                this.lblRFIDCode1.Text = string.Empty;
                                //this.rfidData = string.Empty;
                                //this.OnCartIDClick(sender, e);

                                this.isCartManuanlyEntered = true;
                                this.rfidData = string.Empty;
                            }
                        }

                        //BackgroundWorker 
                        if (bw != null)
                        {
                            bw.WorkerSupportsCancellation = true;
                            bw.CancelAsync();
                            bw.Dispose();
                        }

                        bw = new BackgroundWorker();
                        bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                        bw.RunWorkerCompleted +=
                            new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                        bw.RunWorkerAsync();
                    }
                }
                else
                {
                    this.txtCartID.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will read scale wt
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private string GetScaleWeight()
        {
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                this.grossWeight = "0";

                if (!string.IsNullOrEmpty(port))
                {
                    // Check if port is not null and not opened
                    if (serialPortScale != null)
                    {
                        if (serialPortScale.IsOpen)
                        {
                            serialPortScale.Close();
                        }
                    }

                    // Open port
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8);

                    string readData = string.Empty;

                    //if (!isResourceInUse)
                    {
                        //isResourceInUse = true;

                        InsertEventRFIDThreadlog("3647" + readData);

                        if (!serialPortScale.IsOpen)
                        {
                            serialPortScale.Open();
                        }
                        else
                        {
                            InsertEventRFIDThreadlog("3655" + readData);

                            serialPortScale.Close();

                            InsertEventRFIDThreadlog("3659" + readData);

                            serialPortScale.Open();
                        }

                        InsertEventRFIDThreadlog("3664" + readData);

                        // Fire print of equipment
                        serialPortScale.Write("P");

                        // Read data
                        System.Threading.Thread.Sleep(100);

                        readData = serialPortScale.ReadExisting();

                        InsertEventRFIDThreadlog("3674" + readData);

                        if (!string.IsNullOrEmpty(readData))
                        {
                            InsertEventRFIDThreadlog("3681" + readData);

                            // Check if number 
                            int number1;
                            bool isNumber;
                            isNumber = int.TryParse(readData.Substring(1, 8), out number1);

                            if (isNumber)
                            {
                                InsertEventRFIDThreadlog("3690" + readData);

                                this.grossWeight = Convert.ToString(readData.Substring(1, 8));

                                // Trim data
                                string dataTrimed = readData.Substring(1, 8);

                                // Print data in textbox
                                if (Convert.ToInt32(dataTrimed) != 0)
                                {
                                    InsertEventRFIDThreadlog("3700" + readData);

                                    this.lblGrossNumber.Text = dataTrimed;

                                    if ((Convert.ToInt32(dataTrimed)) >
                                        (Convert.ToInt32(lblTareNumber.Text.Trim())))
                                    {
                                        this.lblNetNumber.Text =
                                            Convert.ToString(Convert.ToInt32(dataTrimed) -
                                            Convert.ToInt32(lblTareNumber.Text.Trim()));
                                    }
                                }
                                else
                                {
                                    InsertEventRFIDThreadlog("3714" + readData);

                                    this.lblGrossNumber.Text = "0";
                                    this.lblNetNumber.Text = "0";
                                    this.grossWeight = "0";

                                    InsertEventRFIDThreadlog("3720" + readData);
                                }
                            }
                            else
                            {
                                InsertEventRFIDThreadlog("3725" + readData);

                                this.lblGrossNumber.Text = "0";
                                this.lblNetNumber.Text = "0";
                                this.grossWeight = "0";
                                MessageBox.Show("Please 0 the scale.");
                            }

                            this.preserverdWt = Convert.ToInt32(this.grossWeight);
                        }
                        else
                        {
                            InsertEventRFIDThreadlog("3737" + readData);

                            this.grossWeight = "0";
                            this.lblGrossNumber.Text = "0";
                            this.lblNetNumber.Text = "0";
                        }

                        //isResourceInUse = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "3870 - " + this.grossWeight);
            }
            finally
            {
                // Close port
                if (serialPortScale != null)
                {
                    serialPortScale.Close();
                    serialPortScale.Dispose();
                }
            }

            return this.grossWeight;
        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private string ReadRFID()
        {
            this.readingRFID = true;
            this.isCartManuanlyEntered = true;
            rfidData = "";

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData = "0103C5B487";
            //rfidData = "0104DB939E";
            //rfidData = "0103C5D7B8";
            //rfidData = "0104DB6FFB";
            //rfidData = "0103C7EF19";
            //rfidData = "0103C5D0E1";
            //rfidData = "0104DB9B25";
            //rfidData = "0103963578";
            //rfidData = "0103C5D58C";
            //rfidData = "0103C5DE02";
            //rfidData = "0104DB3F92";
            //rfidData = "0104DB9815";
            //rfidData = "0103C5D475";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103C5E19F";
            //rfidData = "0104DB6CD1";
            //rfidData = "0103951FFF";
            //rfidData = "0103951FFE";
            //rfidData = "1300483462";
            // End - While providing new build comment following code


            if (!string.IsNullOrEmpty(rfidPort))
            {
                try
                {
                    //if (this.btnPause.Text == "II &Pause")
                    {
                        if (serialPortRFID != null)
                        {
                            if (serialPortRFID.IsOpen)
                            {
                                //InsertEventRFIDThreadlog("2913");

                                serialPortRFID.Close();
                            }
                        }

                        serialPortRFID = new SerialPort(rfidPort, 9600, Parity.None, 8);

                        if (!serialPortRFID.IsOpen)
                        {
                            InsertEventRFIDThreadlog("3798" + this.rfidData);

                            //if (!isResourceInUse)
                            {
                                //isResourceInUse = true;

                                InsertEventRFIDThreadlog("3804" + this.rfidData);

                                serialPortRFID.Open();

                                InsertEventRFIDThreadlog("3808" + this.rfidData);

                                //if (this.btnPause.Text == "II &Pause")
                                {
                                    rfidData = serialPortRFID.ReadLine();

                                    InsertEventRFIDThreadlog("3834" + this.rfidData);

                                    this.isCartManuanlyEntered = false;
                                    readingRFID = false;
                                }



                                //isResourceInUse = false;


                            }
                        }
                        else
                        {
                            //if (!isResourceInUse)
                            {
                                InsertEventRFIDThreadlog("3824" + this.rfidData);

                                serialPortRFID.Close();

                                //isResourceInUse = true;

                                serialPortRFID.Open();

                                InsertEventRFIDThreadlog("3832" + this.rfidData);

                                //if (this.btnPause.Text == "II &Pause")
                                {

                                    rfidData = serialPortRFID.ReadLine();

                                    InsertEventRFIDThreadlog("3836" + this.rfidData);

                                    //isResourceInUse = false;

                                    this.isCartManuanlyEntered = false;
                                    readingRFID = false;
                                }

                                InsertEventRFIDThreadlog("3843" + this.rfidData);
                            }

                            InsertEventRFIDThreadlog("3846" + this.rfidData);
                        }

                        InsertEventRFIDThreadlog("3849" + this.rfidData);
                    }
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID.Close();
                    serialPortRFID.Dispose();
                }
            }
            else
            {
                MessageBox.Show("Please provide port name to read RFID code");
            }

            this.readingRFID = false;

            //return rfidData;
            return rfidData.TrimEnd('\r');
        }

        void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                if (bw != null)
                {
                    bw.WorkerSupportsCancellation = true;
                    bw.CancelAsync();
                    bw.Dispose();
                }

                this.lblRFIDCode1.Text = this.rfidData;

                if (this.btnPause.Text == "II &Pause")
                {
                    this.PerformAfterGettingRFIDCode(sender, e, true);
                }
                else
                {
                    MessagePopup objMessagePopup = new MessagePopup();
                    objMessagePopup.MessageText = "Incoming Soil is currently paused. [Resume] to continue.";
                    objMessagePopup.TimerInterval = 5000;
                    objMessagePopup.ShowDialog();
                    this.lblRFIDCode1.Text = string.Empty;

                    this.isCartManuanlyEntered = true;
                    this.rfidData = string.Empty;

                    //BackgroundWorker 
                    if (bw != null)
                    {
                        bw.WorkerSupportsCancellation = true;
                        bw.CancelAsync();
                        bw.Dispose();
                    }

                    bw = new BackgroundWorker();
                    bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                    bw.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                //InsertEventRFIDThreadlog("3541" + " " + rfidPort);

                //if (this.btnPause.Text == "II &Pause")
                {
                    do
                    {
                        if (!this.readingRFID)
                        {
                            InsertEventRFIDThreadlog("3701" + " " + this.isOpened + " " +
                                this.isCartManuanlyEntered + " " + this.rfidData + " " +
                                this.readingRFID + " " + this.btnPause.Text + " " + rfidPort);

                            if (this.isCartManuanlyEntered)
                            {
                                this.grossWeight = this.GetScaleWeight();

                                if ((string.IsNullOrEmpty(this.grossWeight))
                                    || (Convert.ToString(this.grossWeight) == "0"))
                                {
                                    InsertEventRFIDThreadlog("3709" + " " + this.isOpened + " " +
                                        this.isCartManuanlyEntered + " " + this.rfidData + " " +
                                        this.readingRFID + " " + this.btnPause.Text + " " + rfidPort);

                                    this.rfidData = this.ReadRFID();

                                    InsertEventRFIDThreadlog("3713" + " " + this.isOpened + " " +
                                        this.isCartManuanlyEntered + " " + this.rfidData + " " +
                                        this.readingRFID + " " + this.btnPause.Text + " " + rfidPort);
                                }
                            }
                            else
                            {
                                InsertEventRFIDThreadlog("3718" + " " + this.isOpened + " " +
                                    this.isCartManuanlyEntered + " " + this.rfidData + " " +
                                    this.readingRFID + " " + this.btnPause.Text + " " + rfidPort);

                                this.rfidData = this.ReadRFID();

                                InsertEventRFIDThreadlog("3722" + " " + this.isOpened + " " +
                                    this.isCartManuanlyEntered + " " + this.rfidData + " " +
                                    this.readingRFID + " " + this.btnPause.Text + " " + rfidPort);
                            }
                        }

                    } while
                        ((this.isOpened)
                        && (this.isCartManuanlyEntered)
                        && (string.IsNullOrEmpty(this.rfidData))
                        && (!this.readingRFID));
                    //&& (this.btnPause.Text == "II &Pause"));
                }
                //else
                //{
                //    this.blinkingFlag = false;
                //    //this.btnPause.ForeColor = Color.IndianRed;

                //    do
                //    {
                //        if (this.isCartManuanlyEntered)
                //        {
                //            this.grossWeight = this.GetScaleWeight();

                //            if (string.IsNullOrEmpty(this.grossWeight))
                //            {
                //                this.rfidData = this.ReadRFID();
                //            }
                //        }
                //        else
                //        {
                //            this.rfidData = this.ReadRFID();
                //        }

                //    } while ((this.btnPause.ForeColor == Color.IndianRed)
                //        //(this.blinkingFlag)
                //        && (this.isOpened)
                //        && (!this.readingRFID)
                //        && (string.IsNullOrEmpty(this.rfidData)));

                //    InsertEventRFIDThreadlog("3473 - " + this.isCartManuanlyEntered + 
                //    this.isOpened + 
                //    "," + this.btnPause.ForeColor + "," + this.readingRFID);
                //}
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                //Classes.Common.DisplayError(ex);
            }
        }

        void bw1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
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
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void PerformZeroScale()
        {
        }
        void bw1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (latestGrossWt != 0)
                {
                    do
                    {
                        string wt = this.GetScaleWeight();

                        this.InsertEventRFIDThreadlog("4201 - Wt = " + wt);

                        if ((!string.IsNullOrEmpty(wt))
                            && (wt != "0"))
                        {
                            this.InsertEventRFIDThreadlog("4206 - Wt = " + wt);

                            if (Convert.ToInt32(wt) < 25)
                            {
                                this.InsertEventRFIDThreadlog("4210 - Wt = " + wt);

                                MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);

                                this.InsertEventRFIDThreadlog("4214 - Wt = " + wt);
                                break;
                            }
                            else
                            {
                                this.InsertEventRFIDThreadlog("4219 - Wt = " + wt);

                                latestGrossWt = Convert.ToInt32(wt);

                                this.InsertEventRFIDThreadlog("4223 - Wt = " + wt);
                            }
                        }
                        else
                        {
                            Thread.Sleep(2000);

                            string wtNew = this.GetScaleWeight();
                            wtNew = this.GetScaleWeight();

                            this.InsertEventRFIDThreadlog("4233 - Wt = " + wtNew);

                            if ((!string.IsNullOrEmpty(wtNew))
                                && (wtNew != "0"))
                            {
                                this.InsertEventRFIDThreadlog("4238 - Wt = " + wtNew);

                                if (Convert.ToInt32(wtNew) < 25)
                                {
                                    this.InsertEventRFIDThreadlog("4242 - Wt = " + wtNew);

                                    MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);

                                    this.InsertEventRFIDThreadlog("4246 - Wt = " + wtNew);
                                    break;
                                }
                                else
                                {
                                    this.InsertEventRFIDThreadlog("4251 - Wt = " + wtNew);

                                    latestGrossWt = Convert.ToInt32(wtNew);

                                    this.InsertEventRFIDThreadlog("4255 - Wt = " + wtNew);
                                }
                            }
                            else
                            {
                                latestGrossWt = -1;
                            }
                        }
                    } while ((latestGrossWt != 0) && (latestGrossWt != -1));

                    this.InsertEventRFIDThreadlog("4265 - Wt = " + this.grossWeight);
                }

                this.InsertEventRFIDThreadlog("4268 - Wt = " + this.grossWeight);
            }
            catch (Exception ex)
            {
                //Classes.Common.DisplayError(ex);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion Communication Functions

        #region Events

        bool isSoilInSaved = false;

        private void IncomingSoilNewForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.isOpened = true;

                this.OnFormLoad(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void IncomingSoilNewForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.btnClose.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void PerfromAfterCustomeSelect(object sender, EventArgs e)
        {
            try
            {
                this.btnSelectCustomerDivision.Enabled = true;

                this.btnSelectCustomerDivision.Select();

                this.GetCustomerDivision();

                this.AssignValuesToDropdowns();

                this.rdoPickupTime1_CheckedChanged(sender, e);

                if (Convert.ToInt32(this.cboWeighmaster.SelectedValue) == 0)
                {
                    this.cboWeighmaster.SelectedValue = TenderCareInformationSystemForm.UserID;
                }

                this.cboDriver.SelectedIndex = 0;

                this.cboDriver.Select();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                //BackgroundWorker 
                if (bw != null)
                {
                    bw.WorkerSupportsCancellation = true;
                    bw.CancelAsync();
                    bw.Dispose();
                }

                serialPortRFID.Close();
                serialPortRFID.Dispose();

                //this.isResourceInUse = false;

                this.OnSelectCustomerClick(sender, e);

                //// Get port name
                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                //    , true);

                //InsertEventRFIDThreadlog("4321");

                ////BackgroundWorker 
                //if (bw != null)
                //{
                //    bw.WorkerSupportsCancellation = true;
                //    bw.CancelAsync();
                //    bw.Dispose();
                //}

                //InsertEventRFIDThreadlog("4331");

                //bw = new BackgroundWorker();
                //bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                //bw.RunWorkerCompleted +=
                //    new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                //bw.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCustomerDivision_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerDivisionClick();

                //// Get port name
                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                //    , true);

                //InsertEventRFIDThreadlog("4321");

                ////BackgroundWorker 
                //if (bw != null)
                //{
                //    bw.WorkerSupportsCancellation = true;
                //    bw.CancelAsync();
                //    bw.Dispose();
                //}

                //InsertEventRFIDThreadlog("4331");

                //bw = new BackgroundWorker();
                //bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                //bw.RunWorkerCompleted +=
                //    new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                //bw.RunWorkerAsync();
                ////this.InsertEventlog("btnSelectCustomerDivision_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCartID_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePickupInfo())
                {
                    this.OnCartIDClick(sender, e);

                    //this.InsertEventlog("btnSelectCartID_Click");
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnManualCartID_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtCartID.Select();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.CallCreateCartForm(Enums.OperationEnum.Edit);

                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if ((objCart != null) && (objCart.Count > 0))
                    {
                        this.lblTareNumber.Text = Convert.ToString(objCart[0].TareWeight);
                        this.lblTareWt.Text = Convert.ToString(objCart[0].TareWeight);
                        this.txtCartID.Text = Convert.ToString(objCart[0].HumanRedableCartID);
                        this.lblCartColor.Text = Convert.ToString(objCart[0].Color);

                        if (!string.IsNullOrEmpty(Convert.ToString(objCart[0].ColorVisual)))
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    this.VisibleCart(false, 0, false);
                                    break;
                                }
                                else
                                {
                                    this.VisibleCart(true, Convert.ToInt32(objCart[0].SwivelQuantity)
                                        , Convert.ToBoolean(objCart[0].HangerBar));
                                    this.SetBackcolorOfCartColor(
                                        true, Convert.ToString(objCart[0].ColorVisual));
                                    this.txtCartID.Select();
                                }
                            }
                        }
                        else
                        {
                            this.VisibleCart(false, 0, false);
                            this.SetBackcolorOfCartColor(false, "255,255,255");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please enter cart ID#");
                    this.txtCartID.Focus();
                }

                this.InsertEventlog("btnEditCart_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnManualWtEntry_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cartIDLeaveFlag)
                {
                    this.GetScaleWeightManually();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnScale_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cartIDLeaveFlag)
                {
                    this.OnScaleClick(false, sender, e);

                    this.InsertEventlog("btnScale_Click");
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    bool isPUTimeValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUTimeValid = ValidatePUTime();
                    }

                    if (isPUTimeValid)
                    {
                        this.NextCart(sender, e);

                        this.txtCartID.Text = string.Empty;
                        this.nextCartCounter++;
                        this.index = 0;
                        this.preservedCartID = humanRead;
                        this.humanReadableCartID = 0;
                        this.isCurrentCartValidated = false;
                        this.wtReadCounter = 0;

                        if (this.humanRead != 10000)
                        {
                            this.preservedMachineReadableID = this.machineReadableCartID;
                            this.preservedRFIDData = this.rfidData;
                        }

                        this.machineReadableCartID = string.Empty;




                        bool isPUInfoValid = true;

                        if (this.operation == Enums.OperationEnum.Create)
                        {
                            isPUInfoValid = this.ValidatePUInfo();
                        }

                        if (isPUInfoValid)
                        {
                            this.btnSoilInComplete.Enabled = true;
                        }

                        //this.humanRead = 0;
                        this.txtCartID.Text = string.Empty;
                        this.txtCartID.ForeColor = Color.Black;
                        this.txtCartID.Select();

                        //this.isCartManuanlyEntered = true;

                        string latestGrWt = this.GetScaleWeight();

                        //this.InsertEventlog("3031 - After Next Cart");

                        if ((!string.IsNullOrEmpty(latestGrWt))
                            && (latestGrWt != "0"))
                        {
                            latestGrossWt = Convert.ToInt32(latestGrWt);

                            if (latestGrossWt == 0)
                            {
                                //this.InsertEventlog("3170 - After Next Cart");

                                this.lblGrossNumber.Text = "0";
                                this.lblTareNumber.Text = "0";
                                this.lblTareWt.Text = "0";
                                this.lblNetNumber.Text = "0";

                                //BackgroundWorker 
                                if (bw != null)
                                {
                                    bw.WorkerSupportsCancellation = true;
                                    bw.CancelAsync();
                                    bw.Dispose();
                                }

                                bw = new BackgroundWorker();
                                bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                                bw.RunWorkerCompleted +=
                                    new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                                bw.RunWorkerAsync();
                            }
                            else
                            {
                                //this.InsertEventlog("3241 - After Next Cart");

                                //BackgroundWorker 
                                //if (!this.isCartManuanlyEntered)
                                {
                                    if (bw1 != null)
                                    {
                                        bw1.WorkerSupportsCancellation = true;
                                        bw1.CancelAsync();
                                        bw1.Dispose();
                                    }

                                    bw1 = new BackgroundWorker();
                                    bw1.DoWork += new DoWorkEventHandler(bw1_DoWork);
                                    bw1.RunWorkerCompleted +=
                                        new RunWorkerCompletedEventHandler(bw1_RunWorkerCompleted);
                                    bw1.RunWorkerAsync();
                                }
                            }
                        }
                        else
                        {
                            //BackgroundWorker 
                            if (bw != null)
                            {
                                bw.WorkerSupportsCancellation = true;
                                bw.CancelAsync();
                                bw.Dispose();
                            }

                            bw = new BackgroundWorker();
                            bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                            bw.RunWorkerCompleted +=
                                new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                            bw.RunWorkerAsync();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please check pickup date and time");
                        this.cboPickupTimeHrs.Select();
                    }
                }
                else
                {
                    // Get port name
                    rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    //this.InsertEventlog("3364 - After Next Cart");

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

                    //this.InsertEventlog("3354 - After Next Cart");
                }
            }
            catch (Exception ex)
            {
                // After completeing soil in, delete records from temp table header.
                BL.IncomingSoil.IncomingSoilTempHeaderDelete();

                // After completeing soil in, delete records from temp table.
                BL.IncomingSoil.IncomingSoilTempDelete();

                Classes.Common.DisplayError(ex);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                //this.DisposeBothThreads();
                if (bw != null)
                {
                    bw.WorkerSupportsCancellation = true;
                    bw.CancelAsync();
                    bw.Dispose();
                }

                if (bw1 != null)
                {
                    bw1.WorkerSupportsCancellation = true;
                    bw1.CancelAsync();
                    bw1.Dispose();
                }

                serialPortRFID.Dispose();
                serialPortScale.Dispose();

                this.OnCloseClick();

                //this.InsertEventlog("btnClose_Click");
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
                this.OnCancelClick();

                // Get port name
                rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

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

                //this.InsertEventlog("btnCancel_Click");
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
                //this.DisposeBothThreads();
                if (bw != null)
                {
                    bw.WorkerSupportsCancellation = true;
                    bw.CancelAsync();
                    bw.Dispose();
                }

                if (bw1 != null)
                {
                    bw1.WorkerSupportsCancellation = true;
                    bw1.CancelAsync();
                    bw1.Dispose();
                }

                bool isPUInfoValid = true;

                if (this.operation == Enums.OperationEnum.Create)
                {
                    isPUInfoValid = this.ValidatePUInfo();
                }

                if (isPUInfoValid)
                {
                    this.OnSoilInCompleteClick();
                    this.nextCartCounter = 0;
                    this.InsertEventlog("btnSoilInComplete_Click");

                    serialPortRFID.Dispose();
                    serialPortScale.Dispose();

                    MessageBox.Show("Soil in is complete. " +
                        "The application will get restart in few moments.",
                        "", MessageBoxButtons.OK);

                    this.isSoilInSaved = true;

                    foreach (System.Diagnostics.Process p
                            in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                    {
                        try
                        {
                            p.Kill();
                        }
                        catch (Win32Exception winException)
                        {
                            Classes.ErrorHandler.LogExceptionToDataBase(winException, string.Empty);
                            // process was terminating or can't be terminated - deal with it
                        }
                        catch (InvalidOperationException invalidException)
                        {
                            Classes.ErrorHandler.LogExceptionToDataBase(invalidException, string.Empty);
                            // process has already exited - might be able to let this one go
                        }
                    }

                    Application.Restart();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboPickupTimeHrs_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePUTime())
                {
                    this.cboDriver.Enabled = true;

                    this.rdoPickupTimeCustom.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboPickupTimeMins_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePUTime())
                {
                    this.cboDriver.Enabled = true;

                    this.rdoPickupTimeCustom.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboPickupTimeAmPm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePUTime())
                {
                    this.cboDriver.Enabled = true;

                    this.rdoPickupTimeCustom.Checked = true;
                }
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

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                bool isPUTimeValid = true;

                if (this.operation == Enums.OperationEnum.Create)
                {
                    isPUTimeValid = this.ValidatePUTime();
                }

                if (isPUTimeValid)
                {
                    Application.DoEvents();

                    this.btnSelectCartID.Enabled = true;
                    this.btnSelectCartID.Select();
                    this.rdoPickupTime1.Enabled = false;
                    this.rdoPickupTime2.Enabled = false;
                    this.rdoPickupTime3.Enabled = false;
                    this.rdoPickupTimeCustom.Enabled = false;
                    this.cboDriver.Enabled = false;
                    this.txtCartID.Enabled = true;
                    this.btnManualCartID.Enabled = true;
                    this.btnEditCart.Enabled = true;
                    this.chkFinalCart.Enabled = true;

                    this.txtISNumber.Enabled = false;
                    this.dtpPickupDate.Enabled = false;
                    this.btnSelectCustomer.Enabled = false;
                    this.btnSelectCustomerDivision.Enabled = false;
                    this.rdoPickupTimeCustom.Enabled = false;
                    this.rdoPickupTime1.Enabled = false;
                    this.rdoPickupTime2.Enabled = false;
                    this.rdoPickupTime3.Enabled = false;
                    this.cboPickupTimeHrs.Enabled = false;
                    this.cboPickupTimeMins.Enabled = false;
                    this.cboPickupTimeAmPm.Enabled = false;
                    this.cboWeighmaster.Enabled = false;
                    this.cboDriver.Enabled = false;
                    this.txtCartsLeftBehind.Enabled = false;

                    this.btnSetup.Enabled = true;

                    if (this.dgvPending.Rows.Count > 0)
                    {
                        bool isPUInfoValid = true;

                        if (this.operation == Enums.OperationEnum.Create)
                        {
                            isPUInfoValid = this.ValidatePUInfo();
                        }

                        if (isPUInfoValid)
                        {
                            this.btnSoilInComplete.Enabled = true;
                        }
                    }
                    else
                    {
                        this.btnSoilInComplete.Enabled = false;
                    }

                    if (this.cboDriver.Items.Count > 0)
                    {
                        this.driverID = Convert.ToInt32(this.cboDriver.SelectedValue);
                    }
                    else
                    {
                        this.driverID = TenderCareInformationSystemForm.UserID;
                    }

                    Application.DoEvents();

                    InsertEventRFIDThreadlog("4166 - Driver selection done");

                    // Get port name
                    rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    InsertEventRFIDThreadlog("4321");

                    //BackgroundWorker 
                    if (bw != null)
                    {
                        bw.WorkerSupportsCancellation = true;
                        bw.CancelAsync();
                        bw.Dispose();
                    }

                    InsertEventRFIDThreadlog("4331");

                    bw = new BackgroundWorker();
                    bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                    bw.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                    bw.RunWorkerAsync();
                }
                else
                {
                    this.cboDriver.Enabled = false;
                    this.cboDriver.SelectedIndex = 0;
                    MessageBox.Show("Please check pickup date and time");
                    this.cboPickupTimeHrs.Select();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rdoPickupTime1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdoPickupTime1.Checked)
                {
                    string[] strArray = rdoPickupTime1.Text.Split(':', ' ');
                    this.SetComboIndex(strArray);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rdoPickupTime2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdoPickupTime2.Checked)
                {
                    string[] strArray = rdoPickupTime2.Text.Split(':', ' ');
                    this.SetComboIndex(strArray);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rdoPickupTime3_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rdoPickupTime3.Checked)
                {
                    string[] strArray = rdoPickupTime3.Text.Split(':', ' ');
                    this.SetComboIndex(strArray);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCartID_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnSelectCartID.Enabled)
                {
                    this.btnSelectCartID.BackColor = Color.Magenta;
                }
                else
                {
                    this.btnSelectCartID.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnManualWtEntry_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnManualWtEntry.Enabled)
                {
                    this.btnManualWtEntry.BackColor = Color.Aqua;
                }
                else
                {
                    this.btnManualWtEntry.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnScale_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnScale.Enabled)
                {
                    this.btnScale.BackColor = Color.Aqua;
                }
                else
                {
                    this.btnScale.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnNextCart_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnNextCart.Enabled)
                {
                    this.btnNextCart.BackColor = Color.Yellow;
                }
                else
                {
                    this.btnNextCart.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnClose.Enabled)
                {
                    this.btnClose.BackColor = Color.Red;
                }
                else
                {
                    this.btnClose.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnCancel.Enabled)
                {
                    this.btnCancel.BackColor = Color.DarkOrange;
                }
                else
                {
                    this.btnCancel.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSoilInComplete_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnSoilInComplete.Enabled)
                {
                    this.btnSoilInComplete.BackColor = Color.Lime;
                }
                else
                {
                    this.btnSoilInComplete.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!this.cartIDLeaveFlag)
                {
                    this.cartIDLeaveFlag = true;

                    this.OnCartIDLeave(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txtCartID.Text != "")
                {
                    this.btnSoilInComplete.Enabled = false;
                }
                else
                {
                    bool isPUInfoValid = true;

                    if (this.operation == Enums.OperationEnum.Create)
                    {
                        isPUInfoValid = this.ValidatePUInfo();
                    }

                    if (isPUInfoValid)
                    {
                        this.btnSoilInComplete.Enabled = true;
                    }
                }

                this.lblCartID.Text = this.txtCartID.Text;

                this.errorProvider.SetError(this.txtCartID, string.Empty);

                if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.txtCartID.ForeColor = Color.Black;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {
                        this.cartIDLeaveFlag = true;
                        this.OnCartIDLeave(sender, e);
                    }
                }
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
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        this.OnCartsProcessedCellClick();

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            this.btnChangeDivision.Enabled = true;
                        }
                        else
                        {
                            this.btnChangeDivision.Enabled = false;
                        }

                        if (bw != null)
                        {
                            bw.WorkerSupportsCancellation = true;
                            bw.CancelAsync();
                            bw.Dispose();
                        }

                        bw = new BackgroundWorker();
                        bw.DoWork += new DoWorkEventHandler(bw_DoWork);
                        bw.RunWorkerCompleted +=
                            new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
                        bw.RunWorkerAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnSetup.Text == "&Setup")
                {
                    this.btnSetup.Text = "&Done";
                    this.txtISNumber.Enabled = true;
                    this.dtpPickupDate.Enabled = true;
                    this.btnSelectCustomer.Enabled = true;
                    this.btnSelectCustomerDivision.Enabled = true;
                    this.rdoPickupTimeCustom.Enabled = true;
                    this.rdoPickupTime1.Enabled = true;
                    this.rdoPickupTime2.Enabled = true;
                    this.rdoPickupTime3.Enabled = true;
                    this.cboPickupTimeHrs.Enabled = true;
                    this.cboPickupTimeMins.Enabled = true;
                    this.cboPickupTimeAmPm.Enabled = true;
                    this.cboWeighmaster.Enabled = true;
                    this.cboDriver.Enabled = true;
                    this.txtCartsLeftBehind.Enabled = true;

                    this.btnSelectCartID.Enabled = false;
                    this.txtCartID.Enabled = false;
                    this.btnManualCartID.Enabled = false;
                    this.btnEditCart.Enabled = false;
                    this.chkFinalCart.Enabled = false;
                    this.btnManualWtEntry.Enabled = false;
                    this.btnScale.Enabled = false;
                    this.btnNextCart.Enabled = false;
                    this.btnClose.Enabled = false;
                    this.btnCancel.Enabled = false;
                    this.dgvPending.Enabled = false;
                    this.btnSoilInComplete.Enabled = false;
                }
                else
                {
                    this.btnSetup.Text = "&Setup";
                    this.txtISNumber.Enabled = false;
                    this.dtpPickupDate.Enabled = false;
                    this.btnSelectCustomer.Enabled = false;
                    this.btnSelectCustomerDivision.Enabled = false;
                    this.rdoPickupTimeCustom.Enabled = false;
                    this.rdoPickupTime1.Enabled = false;
                    this.rdoPickupTime2.Enabled = false;
                    this.rdoPickupTime3.Enabled = false;
                    this.cboPickupTimeHrs.Enabled = false;
                    this.cboPickupTimeMins.Enabled = false;
                    this.cboPickupTimeAmPm.Enabled = false;
                    this.cboWeighmaster.Enabled = false;
                    this.cboDriver.Enabled = false;
                    this.txtCartsLeftBehind.Enabled = false;

                    this.btnSelectCartID.Enabled = true;
                    this.btnSelectCartID.Select();
                    this.txtCartID.Enabled = true;
                    this.btnManualCartID.Enabled = true;
                    this.btnEditCart.Enabled = true;
                    this.chkFinalCart.Enabled = true;
                    this.btnClose.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnSetup_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnSetup.Enabled)
                {
                    this.btnSetup.BackColor = Color.RoyalBlue;
                }
                else
                {
                    this.btnSetup.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dtpPickupDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (ValidatePUTime())
                {
                    this.cboDriver.Enabled = true;

                    this.rdoPickupTimeCustom.Checked = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void IncomingSoilNewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.startingRowCountInEdit != this.dgvPending.Rows.Count)
                {
                    if (!isSoilInSaved)
                    {
                        MessageBox.Show("Please save this Soil In.");
                        e.Cancel = true;
                    }
                }

                if (bw != null)
                {
                    if (bw.IsBusy)
                    {
                        bw.WorkerSupportsCancellation = true;
                        bw.CancelAsync();
                        bw.Dispose();
                        bw = null;
                    }
                }

                if (bw1 != null)
                {
                    if (bw1.IsBusy)
                    {
                        bw1.WorkerSupportsCancellation = true;
                        bw1.CancelAsync();
                        bw1.Dispose();
                        bw1 = null;
                    }
                }

                this.isOpened = false;
                this.humanRead = 0;

                serialPortRFID.Dispose();
                serialPortScale.Dispose();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.btnPause.Text == "II &Pause")
                {
                    this.btnPause.Text = "&Resume";

                    this.SaveStateAndDisable(false);

                    this.timerBlinkingText.Enabled = true;

                    this.btnPause.ForeColor = Color.Black;
                    //this.readingRFID = true;

                    //if (this.bw != null)
                    //{
                    //    this.bw.WorkerSupportsCancellation = true;
                    //    this.bw.CancelAsync();
                    //    this.bw.Dispose();
                    //}
                }
                else
                {
                    this.btnPause.Text = "II &Pause";

                    this.RestoreStateAndEnable();

                    this.timerBlinkingText.Enabled = false;

                    this.btnPause.ForeColor = Color.IndianRed;
                    this.readingRFID = false;

                    // Get port name
                    this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    //BackgroundWorker 
                    if (this.bw != null)
                    {
                        this.bw.WorkerSupportsCancellation = true;
                        this.bw.CancelAsync();
                        this.bw.Dispose();
                    }

                    this.bw = new BackgroundWorker();
                    this.bw.DoWork += new DoWorkEventHandler(this.bw_DoWork);
                    this.bw.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(this.bw_RunWorkerCompleted);
                    this.bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void timerBlinkingText_Tick(object sender, EventArgs e)
        {
            try
            {
                this.intCntr = this.intCntr + 1;

                if (intCntr % 2 == 0)
                {
                    this.btnPause.ForeColor = Color.IndianRed;
                }
                else
                {
                    this.btnPause.ForeColor = Color.Black;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnChangeDivision_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnChangeDivisionClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnChangeDivision_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnChangeDivision.Enabled)
                {
                    this.btnChangeDivision.BackColor = Color.GreenYellow;
                }
                else
                {
                    this.btnChangeDivision.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events

        private void IncomingSoilNewForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void IncomingSoilNewForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }


    }
}