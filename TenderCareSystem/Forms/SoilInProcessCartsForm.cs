using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SoilInProcessCartsForm.cs - File name : This class file is the code behind file 
    /// for SoilInProcessCartsForm, which is used to process IS cart using RFID
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 17-April-2012
    /// Modified By     : 
    /// Modified Date   :
    /// Modified Reason : 
    /// </history>

    public partial class SoilInProcessCartsForm : Form
    {
        #region Variables

        private string mnuName = string.Empty;
        private string rfidPort = string.Empty;
        private BackgroundWorker bwReadRFID;
        private BackgroundWorker bwReadScaleWt;
        private bool isOpened = false;
        private string rfidData = string.Empty;
        private bool readingRFID = false;
        private SerialPort serialPortRFID;
        private SerialPort serialPortScale;
        private string grossWeight = string.Empty;
        private bool isCartManuanlyEntered = true;
        private DataTable dtPending;
        private DialogResult drResult;
        private bool isFirstCart = true;
        private int customerID = 0;
        private int customerDivisionID = 0;
        private string customerDivision = string.Empty;
        private string preservedRfidData = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private Enums.OperationEnum operation;
        private bool isWeightEnteredManually = false;
        private string machineID = string.Empty;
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

        public int CustomerDivisionID
        {
            set
            {
                this.customerDivisionID = value;
            }
            get
            {
                return this.customerDivisionID;
            }
        }

        public string MachineID
        {
            set
            {
                this.machineID = value;
            }
            get
            {
                return this.machineID;
            }
        }

        #endregion Public Properties

        #region Constructors

        public SoilInProcessCartsForm()
        {
            InitializeComponent();
        }

        public SoilInProcessCartsForm(string menuName)
        {
            InitializeComponent();
            this.mnuName = menuName;
        }

        #endregion Constructors

        #region Functions


        public void ResolveCodeSmellIssue()
        {
            if (this.index == 1) { }

        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private void ReadRFID()
        {
            this.readingRFID = true;
            this.rfidData = string.Empty;
            this.isCartManuanlyEntered = true;

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData = "01095DDEF2";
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

            if (!string.IsNullOrEmpty(this.rfidPort))
            {
                try
                {
                    if (this.serialPortRFID != null)
                    {
                        if (this.serialPortRFID.IsOpen)
                        {
                            this.serialPortRFID.Close();
                        }
                    }
                    
                    this.serialPortRFID = new SerialPort(this.rfidPort, 9600, Parity.None, 8);

                    if (!this.serialPortRFID.IsOpen)
                    {
                        this.serialPortRFID.Open();

                        this.InsertEventRFIDThreadlog("177" + this.rfidData);

                        this.rfidData = this.serialPortRFID.ReadLine();

                        this.InsertEventRFIDThreadlog("181" + this.rfidData);
                    }
                    else
                    {
                        this.serialPortRFID.Close();

                        this.serialPortRFID.Open();

                        this.InsertEventRFIDThreadlog("189" + this.rfidData);

                        this.rfidData = this.serialPortRFID.ReadLine();

                        this.InsertEventRFIDThreadlog("193" + this.rfidData);
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, "200 " + this.readingRFID);
                }
                finally
                {
                    this.serialPortRFID.Close();
                    this.serialPortRFID.Dispose();
                }
            }
            else
            {
                MessageBox.Show("Please provide port name to read RFID code");
            }

            if (!string.IsNullOrEmpty(this.rfidData))
            {
                this.rfidData = this.rfidData.TrimEnd('\r');
            }

            this.readingRFID = false;
        }

        /// <summary>
        /// Function will read scale wt
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                    if (this.serialPortScale != null)
                    {
                        if (this.serialPortScale.IsOpen)
                        {
                            this.serialPortScale.Close();
                        }
                    }
                    // Open port
                    this.serialPortScale = new SerialPort(port, 9600, Parity.None, 8);

                    string readData = string.Empty;

                    if (!this.serialPortScale.IsOpen)
                    {
                        this.serialPortScale.Open();
                    }
                    else
                    {
                        this.serialPortScale.Close();

                        this.serialPortScale.Open();
                    }

                    this.InsertEventRFIDThreadlog("263" + readData);

                    // Fire print of equipment
                    this.serialPortScale.Write("P");

                    // Read data
                    System.Threading.Thread.Sleep(100);

                    readData = this.serialPortScale.ReadExisting();

                    this.InsertEventRFIDThreadlog("273" + readData);

                    if (!string.IsNullOrEmpty(readData))
                    {
                        this.InsertEventRFIDThreadlog("277" + readData);

                        // Check if number 
                        int number1;
                        bool isNumber;
                        isNumber = int.TryParse(readData.Substring(1, 8), out number1);

                        if (isNumber)
                        {
                            this.InsertEventRFIDThreadlog("286" + readData);

                            this.grossWeight = Convert.ToString(readData.Substring(1, 8));

                            // Trim data
                            string dataTrimed = readData.Substring(1, 8);

                            // Print data in textbox
                            if (Convert.ToInt32(dataTrimed) != 0)
                            {
                                this.InsertEventRFIDThreadlog("296" + readData);

                                this.lblGrossNumber.Text = dataTrimed.Trim();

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
                                this.InsertEventRFIDThreadlog("310" + readData);

                                this.lblGrossNumber.Text = "0";
                                this.lblNetNumber.Text = "0";
                                this.grossWeight = "0";
                            }
                        }
                        else
                        {
                            this.InsertEventRFIDThreadlog("319" + readData);

                            this.lblGrossNumber.Text = "0";
                            this.lblNetNumber.Text = "0";
                            this.grossWeight = "0";
                            MessageBox.Show("Please 0 the scale.");
                        }
                    }
                    else
                    {
                        this.InsertEventRFIDThreadlog("329" + readData);

                        this.grossWeight = "0";
                        this.lblGrossNumber.Text = "0";
                        this.lblNetNumber.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "339 - " + this.grossWeight);
            }
            finally
            {
                // Close port
                if (this.serialPortScale != null)
                {
                    this.serialPortScale.Close();
                    this.serialPortScale.Dispose();
                }
            }

            return this.grossWeight;
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventRFIDThreadlog(string id)
        {
            try
            {
                Entities.EventLog objEventLog = new Entities.EventLog();
                objEventLog.TransactionType = "RFIDREADNEWIS";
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
        /// Function will run background thread to read RFID whenever required.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void RunRFIDThread()
        {
            if (!this.readingRFID)
            {
                // Get port name
                this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                    , true);

                //BackgroundWorker 
                if (this.bwReadRFID != null)
                {
                    this.bwReadRFID.WorkerSupportsCancellation = true;
                    this.bwReadRFID.CancelAsync();
                    this.bwReadRFID.Dispose();
                }

                this.bwReadRFID = new BackgroundWorker();
                this.bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                this.bwReadRFID.RunWorkerCompleted +=
                    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                this.bwReadRFID.RunWorkerAsync();
            }
        }

        private void RunScaleWtThread()
        {
            // Get port name
            this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.ReadCartWeight)
                , true);

            //BackgroundWorker 
            if (this.bwReadScaleWt != null)
            {
                this.bwReadScaleWt.WorkerSupportsCancellation = true;
                this.bwReadScaleWt.CancelAsync();
                this.bwReadScaleWt.Dispose();
            }

            this.bwReadScaleWt = new BackgroundWorker();
            this.bwReadScaleWt.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
            this.bwReadScaleWt.RunWorkerCompleted +=
                new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
            this.bwReadScaleWt.RunWorkerAsync();
        }

        private void CancelRFIDThread()
        {
            if (this.bwReadRFID != null)
            {
                if (this.bwReadRFID.IsBusy)
                {
                    this.bwReadRFID.WorkerSupportsCancellation = true;
                    this.bwReadRFID.CancelAsync();
                    this.bwReadRFID.Dispose();
                    this.bwReadRFID = null;
                }
            }
        }

        private void CancelScaleWtThread()
        {
            if (this.bwReadScaleWt != null)
            {
                if (this.bwReadScaleWt.IsBusy)
                {
                    this.bwReadScaleWt.WorkerSupportsCancellation = true;
                    this.bwReadScaleWt.CancelAsync();
                    this.bwReadScaleWt.Dispose();
                    this.bwReadScaleWt = null;
                }
            }
        }

        /// <summary>
        /// Function opens enter scale form to enter scale wt manually.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetScaleWeightManually()
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight =
                        new OutgoingCleanScaleWeightForm(this.mnuName, false);
                    objOutgoingCleanScaleWeight.GrossWeight =
                        Convert.ToDecimal(this.lblGrossNumber.Text);
                    objOutgoingCleanScaleWeight.TareWeight =
                        Convert.ToDecimal(this.lblTareNumber.Text);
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
        /// Function does settings on cancel click.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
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
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;

                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnProcessSoilIn.Enabled = true;
                    this.btnChangeDivision.Enabled = true;
                }
                else
                {
                    this.btnProcessSoilIn.Enabled = false;
                    this.btnChangeDivision.Enabled = false;
                }

                this.btnNextCart.Enabled = false;
                this.btnCancel.Enabled = false;
                this.btnSelectCustomer.Enabled = true;
                this.btnSelectCustomerDivision.Enabled = true;
                this.preservedRfidData = string.Empty;
                this.VisibleCart(false, 0, false);
                this.isWeightEnteredManually = false;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will allow user to change division for already processed carts.
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                        BL.IncomingSoil.IncomingSoilDetailUpdateDivision(
                            this.incomingSoilNumber
                            , Convert.ToInt32(
                            this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value));
                    }
                    else
                    {
                        BL.IncomingSoil.IncomingSoilTempUpdateDivision(
                             Convert.ToInt32(
                             this.dgvPending.SelectedRows[0].Cells["Seq"].Value)
                            , Convert.ToInt32(
                            this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value)
                            , Convert.ToString(
                            this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value));
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function opens select form to select division.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnSelectCustomerDivisionClick()
        {
            try
            {
                SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.CustomerDivision
                    , this.mnuName, 2);
                objSelectForm.CustomerID = this.customerID;
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.customerDivisionID = objSelectForm.ValueMember;
                    this.customerDivision = objSelectForm.DisplayMember;
                    this.btnSelectCustomerDivision.Text =
                        objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will add columns to datatable for pending list.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void AddColumnsToDataTable()
        {
            this.dtPending = new DataTable();
            this.dtPending.Columns.Add("Seq", typeof(System.Int32));
            this.dtPending.Columns.Add("LinenTypeID");
            this.dtPending.Columns.Add("LinenType");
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
        }

        /// <summary>
        /// Function will perform form load settings in edit mode.
        /// It will start RFID thread after the settings are done.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="e">To send it to next executing function</param>
        /// <param name="sender">To send it to next executing function</param>
        private void SetFormForEditMode(object sender, EventArgs e)
        {
            this.btnSelectCustomer.Text = BL.Customer.GetCustomerName(this.customerID);
            
            // Get temp data for list if any
            List<Entities.IncomingSoilTemp> objTempIS = new List<Entities.IncomingSoilTemp>();
            objTempIS = BL.IncomingSoil.IncomingSoilTempSelect();

            if ((objTempIS != null) && (objTempIS.Count > 0))
            {
                DataTable dtTemp = Classes.Common.ListToDataTable(objTempIS);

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
                    dtRow["LinenTypeID"] = dtRowTemp["LinenTypeID"];

                    switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                    {
                        case 1:
                            dtRow["LinenType"] = string.Empty;
                                //Convert.ToString(Enums.LinenTypeEnum.Regular);
                            break;

                        case 2:
                            dtRow["LinenType"] =
                                Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                            break;

                        case 3:
                            dtRow["LinenType"] =
                                Convert.ToString(Enums.LinenTypeEnum.Inventory);
                            break;
                        //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                        //confirmation to avoid Discards in the LinenType List.
                        //case 4:
                        //    dtRow["LinenType"] =
                        //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                        //    break;

                        default:
                            dtRow["LinenType"] = string.Empty;
                            break;
                    }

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
            }

            this.PerfromAfterCustomeSelect(sender, e);

            this.RunRFIDThread();
        }

        /// <summary>
        /// Function will perform form load settings in create mode.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetFormForCreateMode()
        {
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
                    dtRow["LinenTypeID"] = dtRowTemp["LinenTypeID"];

                    switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                    {
                        case 1:
                            dtRow["LinenType"] = string.Empty;
                                //Convert.ToString(Enums.LinenTypeEnum.Regular);
                            break;

                        case 2:
                            dtRow["LinenType"] =
                                Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                            break;

                        case 3:
                            dtRow["LinenType"] =
                                Convert.ToString(Enums.LinenTypeEnum.Inventory);
                            break;
                        //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                        //confirmation to avoid Discards in the LinenType List.
                        //case 4:
                        //    dtRow["LinenType"] =
                        //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                        //    break;

                        default:
                            dtRow["LinenType"] = string.Empty;
                            break;
                    }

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
            }
        }

        /// <summary>
        /// Function will perform form load settings.
        /// It will fill pending carts list from database,
        /// if there are already carts processed and stored in temp table.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnFormLoad(object sender, EventArgs e)
        {
            try
            {
                this.isOpened = true;

                // Add columns to datatable for pending carts
                this.AddColumnsToDataTable();

                if (this.customerID != 0)
                {
                    this.SetFormForEditMode(sender, e);
                }
                else
                {
                    this.SetFormForCreateMode();
                }

                this.SetGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function will set cart icon control visibility
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
        /// Function will set cart icon backcolor and fore color of labes on it
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetBackcolorOfCartColor(bool colorFlag, string colorRGB)
        {
            if (!colorFlag)
            {
                this.lblCartColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                this.lblTareWt.ForeColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                this.lblCartID.ForeColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);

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

                Color foreColor =
                    (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);
                this.lblCartColor.ForeColor = clrContras;
                this.lblTareWt.ForeColor = clrContras;
                this.lblCartID.ForeColor = clrContras;
            }
        }

        /// <summary>
        /// Function will perform action when cart id textbox loses the focus.
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                        }
                    }
                }

                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    if (!cartAlreadyProcessed)
                    {
                        //if (!this.isCurrentCartValidated)
                        //{
                        //    this.isCartValid = this.ValidateCart(sender, e);
                        //}

                        //if (this.isCartValid)
                        {
                            //this.EnableButtons(true);
                            //this.btnSoilInComplete.Enabled = false;
                            // Get cart info
                            List<Entities.Cart> objCart = new List<Entities.Cart>();

                            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim())
                                && (this.txtCartID.Text.Trim() != "0"))
                            {
                                objCart = BL.Cart.CartSelectSingle(
                                    Convert.ToInt32(this.txtCartID.Text.Trim()));
                            }
                            else
                            {
                                objCart = BL.Cart.CartSelectSingleForMachinReadableID(
                                    this.lblRFIDCode1.Text.Trim());
                            }

                            if ((objCart != null) && (objCart.Count > 0))
                            {
                                this.lblTareNumber.Text = Convert.ToString(objCart[0].TareWeight);
                                this.lblTareWt.Text = Convert.ToString(objCart[0].TareWeight);
                                this.lblCartColor.Text = Convert.ToString(objCart[0].Color);


                                if (!string.IsNullOrEmpty(Convert.ToString(objCart[0].ColorVisual)))
                                {
                                    this.VisibleCart(true
                                        , Convert.ToInt32(objCart[0].SwivelQuantity)
                                        , Convert.ToBoolean(objCart[0].HangerBar));
                                    this.SetBackcolorOfCartColor(true
                                        , Convert.ToString(objCart[0].ColorVisual));
                                }
                                else
                                {
                                    this.VisibleCart(false, 0, false);
                                    this.SetBackcolorOfCartColor(false, "255,255,255");
                                }
                            }

                            this.btnManualWtEntry.Enabled = true;
                            this.btnScale.Enabled = true;
                            this.btnNextCart.Enabled = true;
                            this.btnCancel.Enabled = true;
                            this.btnClose.Enabled = false;

                            this.btnScale_Click(sender, e);
                        }
                    }
                    else
                    {
                        this.RunRFIDThread();
                    }
                }
                else
                {
                    this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode(object sender, EventArgs e, bool flag)
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.rfidData))
                    && (this.rfidData != this.preservedRfidData))
                {
                    bool isCodeValid =
                        Classes.Common.IsTransponderCodeValid(this.rfidData);

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(this.rfidData))
                        {
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(
                                this.rfidData));

                            this.OnCartIDLeave(sender, e);
                        }
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(this.preservedRfidData))
                    {
                        if (!string.IsNullOrEmpty(this.rfidData))
                        {
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData));
                        }

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            if (Convert.ToString(
                                this.dgvPending.Rows[0].Cells["MachineReadableCartID"].Value)
                                == this.rfidData)
                            {
                                MessagePopup objMessagePopup = new MessagePopup();
                                objMessagePopup.MessageText =
                                    "This cart was the most recent one processed.";
                                objMessagePopup.TimerInterval = 7000;
                                objMessagePopup.ShowDialog();
                                this.VisibleCart(false, 0, false);
                                this.txtCartID.Text = string.Empty;
                                this.txtCartID.ForeColor = Color.Black;
                                this.lblRFIDCode1.Text = string.Empty;
                                this.isCartManuanlyEntered = true;
                                this.rfidData = string.Empty;
                            }

                            this.RunRFIDThread();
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
        /// Function will perform insert if the gross wt is greater than tare wt
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 17-April-2012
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

                    this.btnProcessSoilIn.Select();
                    this.btnNextCart.Enabled = true;
                    this.btnClose.Enabled = true;
                    this.btnNextCart.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings on scale click.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>   
        private void PerformScaleClick()
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.grossWeight))
                    && (this.grossWeight) != "0")
                {
                    this.lblNetNumber.Text = Convert.ToString(
                        Convert.ToDecimal(this.grossWeight) -
                        Convert.ToDecimal(this.lblTareNumber.Text));
                    this.lblGrossNumber.Text = Convert.ToString(this.grossWeight.Trim());
                }
                else
                {
                    this.lblNetNumber.Text = "0";
                    this.lblGrossNumber.Text = "0";
                }

                this.btnProcessSoilIn.Select();
                this.btnNextCart.Enabled = true;
                this.btnClose.Enabled = true;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        /// <summary>
        /// Function fills data grid view
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                    dtRow["LinenTypeID"] = 0;
                    dtRow["LinenType"] = string.Empty;
                    dtRow["Customer"] = this.btnSelectCustomer.Text.Trim();
                    dtRow["CustomerID"] = this.customerID;
                    dtRow["CustomerDivision"] =
                        this.btnSelectCustomerDivision.Text.Trim().Replace("&", "&&"); ;
                    dtRow["HumanReadableCartID"] = this.txtCartID.Text.Trim();
                    dtRow["CartColor"] = this.lblCartColor.Text.Trim();
                    dtRow["TareWt"] = this.lblTareNumber.Text.Trim();

                    if (!isWeightEnteredManually)
                    {
                        this.grossWeight = this.GetScaleWeight();
                    }

                    dtRow["GrossWt"] = this.grossWeight;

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

                    dtRow["CustomerDivisionID"] = this.customerDivisionID;
                    dtRow["DateTimeProcessed"] = DateTime.Now;
                    dtRow["SeqSave"] = seqNumber + 1;
                    dtRow["MachineReadableCartID"] = this.rfidData;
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
                    objIncomingSoilTemp.CustomerDivision = this.btnSelectCustomerDivision.Text.Trim();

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

                    if (!string.IsNullOrEmpty(Convert.ToString(this.grossWeight)))
                    {
                        objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.grossWeight);
                    }
                    else
                    {
                        objIncomingSoilTemp.GrossWt = 0;
                    }

                    objIncomingSoilTemp.TareWt =
                        Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                    objIncomingSoilTemp.NetWt =
                        Convert.ToDecimal(Convert.ToDecimal(this.grossWeight) -
                        Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                    objIncomingSoilTemp.CustomerDivisionID = this.customerDivisionID;
                    objIncomingSoilTemp.DateTimeProcessed = DateTime.Now;
                    objIncomingSoilTemp.SeqSave = 0;
                    objIncomingSoilTemp.MachineReadableCartID = this.rfidData;
                    objIncomingSoilTemp.IsCartManuallyEntered = this.isCartManuanlyEntered;

                    BL.IncomingSoil.IncomingSoilTempInsert(objIncomingSoilTemp);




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

                this.SetGrid();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Delete"].Visible = true;
                    this.dgvPending.Columns["SeqSave"].Visible = false;
                    this.dgvPending.Columns["LinenType"].Visible = false;
                    this.dgvPending.Columns["LinenTypeID"].Visible = false;
                    this.dgvPending.Columns["CartColorVisual"].Visible = false;
                    this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPending.Columns["CustomerID"].Visible = false;
                    this.dgvPending.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPending.Columns["MachineReadableCartID"].Visible = false;
                    this.dgvPending.Columns["Seq"].HeaderText = "Seq.#";
                    this.dgvPending.Columns["LinenType"].HeaderText = "Type";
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
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                      ((this.dgvPending.Width * 11) / 100);
                    this.dgvPending.Columns["CustomerDivision"].Width =
                        ((this.dgvPending.Width * 10) / 100);
                    this.dgvPending.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 11) / 100);
                    this.dgvPending.Columns["Seq"].Width =
                        ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["DateTimeProcessed"].Width =
                        ((this.dgvPending.Width * 19) / 100);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
        /// Function does necessary settings after inserting current data for outgoing clean.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void NextCartSettings()
        {
            try
            {
                this.txtCartID.Enabled = true;
                this.btnNextCart.Enabled = true;
                this.btnScale.Enabled = true;
                this.btnManualWtEntry.Enabled = true;
                this.btnClose.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                this.lblCartColor.Text = string.Empty;

                if (!isWeightEnteredManually)
                {
                    this.grossWeight = this.GetScaleWeight();
                }
                else
                {
                    this.grossWeight = "0";
                }

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnProcessSoilIn.Enabled = true;
                    this.btnChangeDivision.Enabled = true;
                }
                else
                {
                    this.btnProcessSoilIn.Enabled = false;
                    this.btnChangeDivision.Enabled = false;
                }

                this.VisibleCart(false, 0, false);
                this.lblRFIDCode1.Text = string.Empty;
                this.isFirstCart = false;
                this.preservedRfidData = this.rfidData;
                this.rfidData = string.Empty;
                this.index = 0;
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
                        }
                    }
                    else
                    {
                        this.FillGrid();

                        this.NextCartSettings();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function reads two identical gross wts.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void NextCart(object sender, EventArgs e)
        {
            try
            {
                if (!this.isWeightEnteredManually)
                {
                    string tempGrossWt = this.GetScaleWeight();

                    string tempGorssWtNew = this.GetScaleWeight();

                    this.InsertEventRFIDThreadlog("1584 - " + tempGrossWt + " " + tempGorssWtNew);

                    if ((!string.IsNullOrEmpty(tempGorssWtNew))
                        && (tempGorssWtNew != "0"))
                    {
                        this.InsertEventRFIDThreadlog("1589 - " + tempGrossWt + " " + tempGorssWtNew);

                        if (tempGrossWt == tempGorssWtNew)
                        {
                            this.InsertEventRFIDThreadlog("1593 - " + tempGrossWt + " " + tempGorssWtNew);

                            //this.ProcessNextCart(sender, e);
                            this.NextCartProcessed(sender, e);
                        }
                        else
                        {
                            this.InsertEventRFIDThreadlog("1599 - " + tempGrossWt + " " + tempGorssWtNew);

                            this.NextCart(sender, e);
                        }
                    }
                    else
                    {
                        this.InsertEventRFIDThreadlog("1606 - " + tempGrossWt + " " + tempGorssWtNew);

                        this.NextCart(sender, e);
                    }
                }
                else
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
        /// Function deletes data from OC and updates the datagridview.
        /// Created By  : Suvarna S.    Date : 17-April-2012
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

                if (index == 0)
                {
                    this.rfidData = string.Empty;
                    this.preservedRfidData = string.Empty;
                }

                this.dgvPending.Rows.RemoveAt(this.dgvPending.SelectedRows[0].Index);

                BL.IncomingSoil.IncomingSoilTempDeleteSingle(seqNo);

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnProcessSoilIn.Enabled = true;
                    this.btnChangeDivision.Enabled = true;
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

                    this.btnProcessSoilIn.Enabled = false;
                    this.btnChangeDivision.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will validate form input.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private bool ValidateInput()
        {
            bool validateFlag = true;

            if (validateFlag)
            {
                if (this.customerID == 0)
                {
                    Classes.Common.ShowMessage("Please select customer.");
                    this.btnSelectCustomer.Focus();
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                if (this.customerDivisionID == 0)
                {
                    Classes.Common.ShowMessage("Please select division.");
                    this.btnSelectCustomerDivision.Focus();
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                if (this.dgvPending.Rows.Count == 0)
                {
                    Classes.Common.ShowMessage(
                        "There are no pending carts to process for selected customer.");
                    validateFlag = false;
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function opens select form to select customer.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerClick(object sender, EventArgs e)
        {
            try
            {
                SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                    , this.mnuName, 1);
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.customerID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text =
                        objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    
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
                            dtRow["LinenTypeID"] = dtRowTemp["LinenTypeID"];

                            switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                            {
                                case 1:
                                    dtRow["LinenType"] = string.Empty;
                                        //Convert.ToString(Enums.LinenTypeEnum.Regular);
                                    break;

                                case 2:
                                    dtRow["LinenType"] =
                                        Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                                    break;

                                case 3:
                                    dtRow["LinenType"] =
                                        Convert.ToString(Enums.LinenTypeEnum.Inventory);
                                    break;

                                //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                                //confirmation to avoid Discards in the LinenType List.
                                //case 4:
                                //    dtRow["LinenType"] =
                                //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                                //    break;

                                default:
                                    dtRow["LinenType"] = string.Empty;
                                    break;
                            }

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
                        this.SetGrid();
                    }

                    this.PerfromAfterCustomeSelect(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Suvarna S.    Date : 17-April-2012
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
                        this.customerDivisionID =
                            Convert.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                        this.customerDivision =
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]);
                        this.btnSelectCustomerDivision.Text =
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]);
                    }
                    else
                    {
                        this.btnSelectCustomerDivision.Text = "Select &Customer Division";
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function opens enter scale form.
        /// Gets the gross wt entered and does necessary operations on this form.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnScaleClick(object sender, EventArgs e)
        {
            try
            {
                if (!isWeightEnteredManually)
                {
                    this.RunScaleWtThread();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion Functions

        #region Events

        void bwReadRFID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread();

                this.lblRFIDCode1.Text = this.rfidData;

                if (this.btnPause.Text == "II &Pause")
                {
                    this.PerformAfterGettingRFIDCode(sender, e, true);
                }
                else
                {
                    MessagePopup objMessagePopup = new MessagePopup();
                    objMessagePopup.MessageText = 
                        "Incoming Soil is currently paused. [Resume] to continue.";
                    objMessagePopup.TimerInterval = 5000;
                    objMessagePopup.ShowDialog();
                    this.lblRFIDCode1.Text = string.Empty;
                    this.isCartManuanlyEntered = true;
                    this.rfidData = string.Empty;

                    this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        void bwReadRFID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                do
                {
                    // Get port name
                    this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    if (!this.isFirstCart)
                    {
                        this.grossWeight = this.GetScaleWeight();

                        if ((string.IsNullOrEmpty(this.grossWeight))
                        || (Convert.ToString(this.grossWeight) == "0"))
                        {
                            this.ReadRFID();
                        }
                    }
                    else
                    {
                        this.ReadRFID();
                    }

                } while
                    ((this.isOpened)
                    //&& (this.isCartManuanlyEntered)
                    && (string.IsNullOrEmpty(this.rfidData))
                    && (!this.readingRFID)
                    && (!this.isWeightEnteredManually));
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SoilInProcessCartsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad(sender, e);

                this.btnCancel.PerformClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void SoilInProcessCartsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                this.OnCloseClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if ((!string.IsNullOrEmpty(this.grossWeight))
                && (Convert.ToInt32(this.grossWeight) != 0))
            {
                this.btnNextCart.Focus();

                this.btnNextCart_Click(sender, e);
            }
        }

        void bwReadScaleWt_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                do
                {
                    if (!this.isWeightEnteredManually)
                    {
                        if ((string.IsNullOrEmpty(this.grossWeight))
                            || (Convert.ToString(this.grossWeight) == "0"))
                        {
                            this.grossWeight = this.GetScaleWeight();
                        }
                    }

                } while
                    ((this.isOpened)
                    && ((this.grossWeight == "0")
                    || (string.IsNullOrEmpty(this.grossWeight))));
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void btnScale_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnScaleClick(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private int index = 1;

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
                if (!string.IsNullOrEmpty(this.rfidData))
                {
                    this.InsertEventRFIDThreadlog("2042 - " + this.grossWeight);

                    if (this.preservedRfidData != this.rfidData)
                    {
                        this.InsertEventRFIDThreadlog("2046 - " + this.grossWeight);

                        if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                            && (this.txtCartID.Text.Trim() != "0"))
                        {
                            this.InsertEventRFIDThreadlog("2051 - " + this.grossWeight);

                            this.NextCartProcessed(sender, e);
                        }
                    }
                }
                else if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    && (this.txtCartID.Text.Trim() != "0"))
                {
                    this.InsertEventRFIDThreadlog("2060 - " + this.grossWeight);

                    this.NextCartProcessed(sender, e);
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
                this.NextCart(sender, e);

                if (this.isWeightEnteredManually)
                {
                    this.isWeightEnteredManually = false;
                    this.lblGrossNumber.Text = "0";
                    this.lblTareNumber.Text = "0";
                    this.lblNetNumber.Text = "0";
                }

                this.RunRFIDThread();

                this.isCartManuanlyEntered = true;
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
                        this.OnCartIDLeave(sender, e);
                    }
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
                //this.OnCartIDLeave(sender, e);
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

                        this.RunRFIDThread();
                    }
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

        private void btnProcessSoilIn_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnProcessSoilIn.Enabled)
                {
                    this.btnProcessSoilIn.BackColor = Color.Lime;
                }
                else
                {
                    this.btnProcessSoilIn.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnProcessSoilIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateInput())
                {
                    this.CancelRFIDThread();
                    this.CancelScaleWtThread();

                    SoilInCompleteForm objSoilInCompleteForm =
                        new SoilInCompleteForm(this.Text.Trim(),
                        this.customerID, this.customerDivisionID);
                    objSoilInCompleteForm.IncomingSoilNumber = this.incomingSoilNumber;
                    objSoilInCompleteForm.Operation = this.operation;
                    objSoilInCompleteForm.ShowDialog();

                    if (objSoilInCompleteForm.DrResult == System.Windows.Forms.DialogResult.Cancel)
                    {
                        this.RunRFIDThread();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void SoilInProcessCartsForm_KeyDown(object sender, KeyEventArgs e)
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

        private void PerfromAfterCustomeSelect(object sender, EventArgs e)
        {
            try
            {
                this.btnSelectCustomerDivision.Select();

                this.GetCustomerDivision();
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
                this.OnSelectCustomerClick(sender, e);

                if (this.btnSelectCustomerDivision.Text != "Select &Customer Division")
                {
                    this.RunRFIDThread();
                }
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

                if (this.btnSelectCustomerDivision.Text != "Select &Customer Division")
                {
                    this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OnCloseClick()
        {
            try
            {
                this.CancelRFIDThread();

                this.CancelScaleWtThread();

                this.isOpened = false;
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
                this.OnCloseClick();

                this.Close();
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

                this.RunRFIDThread();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCancelClick();

                this.CancelRFIDThread();

                this.CancelScaleWtThread();

                this.RunRFIDThread();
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
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    this.isWeightEnteredManually = true;

                    this.CancelScaleWtThread();

                    this.GetScaleWeightManually();

                    if ((!string.IsNullOrEmpty(this.grossWeight))
                        && (Convert.ToInt32(this.grossWeight) != 0))
                    {
                        this.btnNextCart.Focus();

                        this.btnNextCart_Click(sender, e);
                    }
                }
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
                    this.btnChangeDivision.BackColor = Color.YellowGreen;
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
    }
}