using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.ReportForms;
using Microsoft.Reporting.WinForms;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data.SqlClient;
using Entities;
using System.Threading;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SoilInProcessCartsNewForm.cs - File name : This class file is the code behind file 
    /// for SoilInProcessCartsNewForm, which is used to process IS cart using RFID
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

    public partial class SoilInProcessCartsNewForm : Form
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
        private string grossWeight = "0";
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
        private int linenTypeID = 1;
        private string linenType = string.Empty;
        private bool isWeightEnteredManually = false;
        private bool[] controlStates = new bool[12];
        private int intCntr = 0;
        private string newGrossWt = string.Empty;
        private string manualWt = "0";

        private string divisionName = string.Empty;
        private string transponderCode = string.Empty;
        private bool isTransponderKnown;
        private bool cartTenThousand = false;
        private bool hangerBar;
        private int swivelQuantity;
        private bool cartLeaveFlag = false;
        private bool cartNotExistingFlag = false;
        private bool pendingListflag = false;
        private bool isPickupCompleted = false;
        private int humanReadableCartID;
        private bool editCartContents = false;
        private bool nextCartFlag = false;

        private bool cartAlreadyProcessed = false;
        private DialogResult drWeightValidationResult;
        private bool isEmptyConfirmationCounter = false;
        private string cCTNumber = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private DataTable dtIncomingSoilCCTReportData;
        private bool cartValidated = false;
        OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight;
        private bool isPortConfigured = true;
        private bool isCartCreatingUserValid = false;
        private bool isProcessSoilInClicked = false;
        private int timeHrs;
        private DataTable dtTempNew = new DataTable();
        private Entities.IncomingSoilDetail objIncomingSoilDetail;
        private Entities.IncomingSoilHeader objIncomingSoilHeader;
        private DataTable dtIncomingSoil;
        private string customerName = string.Empty;
        private DataSet dsIncomingSoil;
        private string combinedDivs = string.Empty;
        private DateTime pickupDate;
        private string pickupTime = string.Empty;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objPickupReportParameterList;
        private string scannedCartBarcodeValue = string.Empty;
        private bool isBarcodeNotExisted = false;
        private int prevDriverID = 0;
        private int prevWeighMasterID = 0;
        private bool isCallCreateCart = false;
        private Enums.CartEntryModeEnum cartIdentificationMode;
        private string machineID = string.Empty;
        private DateTime dateTimeProcessed;
        private string sLogFilePath = string.Empty; //Yogesh Gugale 6-June-2019 to store the log file path
        private string sHangerBarLogFilePath = string.Empty;
        private string PlantName = string.Empty;
        public int _plantId = 0;
        private string truckNumber = string.Empty;

        private string LastCartActivity = string.Empty;

        private bool dateInvalid = false;
        int timeoutTimer = 300;
        private bool ignoreConfirmationAfterTimeout = false;

        private bool isHangerBarAttached = false;


        //added by Umesh on 27/12/2023
        //added by Umesh on 27/01/2024
        private BackgroundWorker bwReadRFID_HangerBarcode;  
        //private BackgroundWorker bwReadScaleWt_HangerBarcode;
        private bool isOpened_HangerBarcode = false;
        private bool readingRFID_HangerBarcode = false;
        private string rfidPort_HangerBarcode = string.Empty;
        //private bool readingWeight_HangerBarcode = false;
        //private string rfidPort_HangerBarcode = string.Empty;
        private string rfidData_HangerBarcode = string.Empty;
        private string preservedRfidData_HangerBarcode = string.Empty;
        private SerialPort serialPortRFID_HangerBarcode = new SerialPort();
        private bool isHangerBarManuanlyEntered = true;
        //private bool isHangerCheckboxChecked = false;
        private string transponderCode_HangerBarcode = string.Empty;

        private int iPortableHangerBarWeight = 0;
        private bool isHangerWeightAddedFromCreateForm = false;
        private string lastIncomingSoilNumberToPrint = string.Empty;

        private bool isMandatoryFieldFilled = false;
        private bool isHangerWeightAddedinCart = false;

        public DataTable OtherItemsDetail;
        private int OtherTypeId = 0;
        private decimal OtherTypeWt = 0;

        private string retiredCartId = "";

        private DataTable dtHangerBars;

        //private string slogPath = string.Empty;
        private string slogPath = string.Empty,  sdtmSelectCustomer, sdtmSelectCostCenter, sdtmCartID ;
        //sdtmFormOpen, sdtmProgNextItemClick, sdtmNextItemclick,sdtmReasonabilityFail, sdtmRowDelete, sDefaultCostCtr, sdtmLinenSelection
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

        public string CCTNumber
        {
            set
            {
                this.cCTNumber = value;
            }
            get
            {
                return this.cCTNumber;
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


        #region Delegates

        private delegate void InfoMessageDel(String info);

        #endregion Delegates

        #region Constructors

        public SoilInProcessCartsNewForm()
        {
            chkHangerBarcodeNew.CheckedChanged += chkHangerBarcodeNew_CheckedChanged;
            txtHangerBarcodeValue.Leave += txtBarcodeValue_Leave;
            InitializeComponent();

            this.KeyPress += SoilInProcessCartsNewForm_KeyPress;
        }

        public SoilInProcessCartsNewForm(string menuName)
        {
            InitializeComponent();
            this.mnuName = menuName;

            dtHangerBars = new DataTable();
            dtHangerBars.Columns.Add("Seq");
            dtHangerBars.Columns.Add("HangerBarcode");
            dtHangerBars.Columns.Add("Weight");
            //dtHangerBars.Rows.Add("Seq", "HangerBarcode", "Weight");
        }

        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if(this.pendingListflag || this.editCartContents || this.nextCartFlag || this.isCallCreateCart || this.dateInvalid ||
                this.isHangerBarAttached || this.OtherTypeId == 0 || this.OtherTypeWt > 0 || this.index >0) { }

        }

        //private bool CheckIsManualyCartEntered(string CartId)
        //{
        //    bool flag = true;

        //    try
        //    {
        //        if (((CartId != " ") || string.IsNullOrEmpty(CartId))
        //          && (!(CartId.Length < 5)))
        //        {
        //            Regex scanCode = new Regex(@"^([A-Z]{1}\s?(\d{4})\s?)$");

        //            if (scanCode.IsMatch(CartId))
        //            {
        //                flag = false;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
                
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //    return flag;
        //}


        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Ravi K        Date : 21st Oct 2013
        /// Mod Reason  : Added the functionality to identify the allotted 
        ///               resource by picking up the status from the DB as 
        ///               per the settings stored thru settings Form.
        /// </summary>  
        private void ReadRFID()
        {
            // Get port name
            this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                , true);
            this.InsertEventRFIDThreadlog("1293 - " + "Cart ID:" +
                       this.txtCartID.Text + "-" + this.grossWeight + " " + this.rfidData
                       + "Xponder Code: " + lblRFIDCode1.Text.Trim());

            //comment Umesh
            //this.rfidPort = "COM1";

            this.readingRFID = true;
            //this.rfidData = string.Empty;
            //this.isCartManuanlyEntered = true;

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData = "010???71B";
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

                        this.rfidData = string.Empty;
                        this.isCartManuanlyEntered = true;
                        //rfidData = "1300483462";
                        this.rfidData = this.serialPortRFID.ReadLine();

                        //UnCommented By Ravi on 27th Mar 2013 in a view that this could be 
                        //one of the chances for storing Gross weight 0 
                        this.InsertEventRFIDThreadlog("181" + "Cart ID:" +
                        this.txtCartID.Text + "-" + this.rfidData + "--->"
                        + "Xponder : " + lblRFIDCode1.Text.Trim());
                    }
                    else
                    {
                        this.serialPortRFID.Close();

                        this.serialPortRFID.Open();

                        this.rfidData = string.Empty;
                        this.isCartManuanlyEntered = true;

                        //Added by Umesh on 24/06/2022
                        //for updating the flag of is cart Manual entered
                        //this.isCartManuanlyEntered = false;


                        this.rfidData = this.serialPortRFID.ReadLine();

                        //UnCommented By Ravi on 27th Mar 2013 in a view that this could be 
                        //one of the chances for storing Gross weight 0 
                        this.InsertEventRFIDThreadlog("193" + "Cart ID:" +
                        this.txtCartID.Text + "-" + this.rfidData
                        + "Xponder : " + lblRFIDCode1.Text.Trim());
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, "200 " + this.readingRFID);
                }
                //Added by Ravi K to dispose of the SerialPortRFID after 
                //finalizing the utilization for picking up the Data thru scale.
                finally
                {
                    serialPortRFID.Close();
                    serialPortRFID.Dispose();
                    GC.Collect();
                }
            }
            else
            {
                //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
                //status for the system running TCIS.               
                bool isRFIDAvailable = false;

                List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
                BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

                if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
                {
                    isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
                }

                if (!isRFIDAvailable)
                {
                    this.isPortConfigured = false;
                }
            }

            if (!string.IsNullOrEmpty(this.rfidData))
            {
                this.rfidData = this.rfidData.TrimEnd('\r');
            }

            this.readingRFID = false;
        }

        bool isReadingWeight = false;

        /// <summary>
        /// Function will read scale wt
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Ravi K        Date : 03rd Jun 2013
        /// Mod Reason  : Implemented Validation for validating and displaying
        ///               a message when the cart's gr.wt. is less than or greater 
        ///               than or equal to 10+/- 10 lbs.
        /// Modified By : Ravi K        Date : 11th Jul 2013
        /// Remarks     : Changed the condition of - 10lbs to -13lbs as per the skype conv.
        ///               Also added additional Validtion to avoid the empty confirmation
        ///               to appear only once.
        /// </summary>
        private string GetScaleWeight()
        {
            this.isReadingWeight = true;
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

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

                    // Fire print of equipment
                    this.serialPortScale.Write("P");

                    // Read data
                    System.Threading.Thread.Sleep(50);

                    this.grossWeight = "0";
                    readData = this.serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {

                        // Check if number 
                        int number1;
                        bool isNumber;
                        isNumber = int.TryParse(readData.Substring(1, 8), out number1);

                        if (isNumber)
                        {
                            this.grossWeight = Convert.ToString(readData.Substring(1, 8));

                            // Trim data
                            string dataTrimed = readData.Substring(1, 8);

                            // Print data in textbox
                            if (Convert.ToInt32(dataTrimed) != 0)
                            {
                                //Check for Implementation of Valdiations for Gross wt. and Net Wt. 
                                //Calculations whne the cart is processed thru scale

                                this.lblGrossNumber.Text = dataTrimed.Trim();

                                if ((Convert.ToInt32(dataTrimed)) >
                                    (Convert.ToInt32(lblTareNumber.Text.Trim())))
                                {
                                    //Written By Ravi K on 31st May 2013 to validate the cart Details when Gross
                                    //is +/-10lbs of TareWt. 

                                    //Implemented By Ravi K on 3rd Jun 2013 to Valdiate when the cart's 
                                    //Gr.wt is less than or equal or greater than Net wt. by 10 lbs.
                                    //Modified By Ravi K on 11th Jun 2013 to Valdiate when the cart's 
                                    //Gr.wt is less than or equal or greater than Net wt. by 10 lbs as
                                    //per the requirement specified by Richard for the Gross weight validations.
                                    if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (!(VC.ToInt32(this.grossWeight) == VC.ToInt32(this.lblTareNumber.Text.Trim()))))
                                    {
                                        //Commented the Below Line by Ravi K on 06th Jun 2013 and 
                                        //added a new if Condition to cross check that the
                                        //confirmation window will not appear multpile times. 
                                        //AS well as displaying the confirmation Q when the cart gross 
                                        //weight <= tare + 10 lbs.
                                        //written By Ravi K 0n 14th June 2013 as the Confirmation Q. appears 
                                        //repeatedly when the Empty Button is pressed. To avoid the repetitive display, 
                                        //the below conditions are applied.
                                        //Added additional validation emptycounter to acoid the display of the 
                                        //confirmation Q more than once by Ravi K on 11th July 2013
                                        if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                            && (!isEmptyConfirmationCounter))
                                        {
                                            this.PerformInsertIfGrossWtIsGreaterOrLesserThanTareWtByTenLbs();
                                        }

                                        if (this.drWeightValidationResult == DialogResult.Cancel)
                                        {
                                            this.lblNetNumber.Text =
                                                Convert.ToString(Convert.ToInt32(dataTrimed) -
                                                Convert.ToInt32(lblTareNumber.Text.Trim()));
                                        }
                                        else
                                        {
                                            this.lblNetNumber.Text = "0";
                                            dataTrimed = lblTareNumber.Text.Trim();
                                            this.grossWeight = dataTrimed;
                                        }
                                    }
                                    //written by Ravi K on 14th June 2013 as the Empty Cart Message 
                                    //Pops up Repetitively.
                                    else if (VC.ToInt32(this.grossWeight) == VC.ToInt32(this.lblTareNumber.Text.Trim()))
                                    {
                                        this.lblNetNumber.Text = "0";
                                        dataTrimed = lblTareNumber.Text.Trim();
                                        this.grossWeight = dataTrimed;
                                    }
                                    else
                                    {
                                        this.lblNetNumber.Text =
                                            Convert.ToString(Convert.ToInt32(dataTrimed) -
                                            Convert.ToInt32(lblTareNumber.Text.Trim()));

                                        this.InsertEventRFIDThreadlog("304:Version 01.02.06.03 Entered gross is" +
                                            " more than Tare and might be greater than Tare + 10lbs"
                                            + "Cart ID:" + this.txtCartID.Text
                                 + "--- DataTrimed Gross Wt." + dataTrimed + "- ReadData:" + readData +
                                 "Traces of NetWt. Variables to Track :" + this.lblNetNumber.Text +
                                 "Xponder : " + lblRFIDCode1.Text.Trim() + " ---> " +
                                 "this.Grossweight:" + this.grossWeight + "Gross weight is more by 10+ lbs than tare wt."
                                 + "-- Customer ID: " + this.customerID);
                                    }

                                    //Added by Ravi K on 24th Jun 2013 for valdiating the Cart Weights 
                                    //on the formula provided by Richard
                                    //as stated to be 0.5(Half Cart Tare Weight)*tareweight* 0.9.
                                    if ((VC.ToInt32(this.grossWeight)) > (0.5 *
                                        (VC.ToInt32(this.lblTareNumber.Text.Trim())) * 0.9))
                                    {
                                        this.lblNetNumber.Text =
                                            Convert.ToString(Convert.ToInt32(dataTrimed) -
                                            Convert.ToInt32(lblTareNumber.Text.Trim()));
                                    }
                                    else
                                    {
                                        Classes.Common.ShowMessage("Attn: Weighmaster:  " + this.txtCartID.Text +
                        " Carts cannot have zero Gross weight when Cart is read thru Scale. Please reprocess Cart");
                                    }
                                }
                                //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                                else if (VC.ToInt32(this.grossWeight) <= (VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                                {
                                    //Commented the below code and provided the net wt. as zero and 
                                    //and gross weight as tare wt. as per this scenario
                                    //observed by Ravi K on 06th Jun 2013
                                    this.lblNetNumber.Text = "0";
                                    dataTrimed = lblTareNumber.Text.Trim();
                                    this.grossWeight = dataTrimed;
                                }
                                else if (VC.ToInt32(this.grossWeight) == VC.ToInt32(this.lblTareNumber.Text.Trim()))
                                {
                                    dataTrimed = lblTareNumber.Text.Trim();
                                    this.grossWeight = dataTrimed;
                                    this.lblNetNumber.Text = "0";
                                }

                            }
                            else
                            {
                                this.lblGrossNumber.Text = "0";
                                this.lblNetNumber.Text = "0";
                                this.grossWeight = "0";
                            }
                        }
                        else
                        {
                            this.lblGrossNumber.Text = "0";
                            this.lblNetNumber.Text = "0";
                            this.grossWeight = "0";
                            this.isTheScaleZero = true;
                            MessageBox.Show("Please 0 the scale.");
                        }
                    }
                    else
                    {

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

            this.isReadingWeight = false;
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
            this.txtCartID.Enabled = true;
            //this.txtBarcodeValue.Enabled = true;
            this.txtBarCode.Enabled = true;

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
        /// Modified By : Ravi K        Date : 29th May 2013
        /// Mod Reason  : Added else condition to validate if the 
        ///               Gross Weight entered is greater or less than tare weight 
        ///               by 10 Lbs to mark the Cart as Empty.
        /// Modified By : Ravi K        Date : 25th July 2013
        /// Mod Reason  : made the object declaration
        ///                Global as it is required to refer the dialog Result at multiple locations
        ///                while validating the manual weight entries.
        /// </summary>
        private void GetScaleWeightManually()
        {
            decimal MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerID));

            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    //Modified By Ravi K on 25th July 2013 by making the object declaration
                    //Global as it is required to refer the dialog Result at multiple locations
                    //while validating the manual weight entries.
                    objOutgoingCleanScaleWeight =
                         new OutgoingCleanScaleWeightForm(this.mnuName, false);
                    objOutgoingCleanScaleWeight.GrossWeight =
                        Convert.ToDecimal(this.lblGrossNumber.Text);
                    objOutgoingCleanScaleWeight.TareWeight =
                        Convert.ToDecimal(this.lblTareNumber.Text);
                    objOutgoingCleanScaleWeight.MaxCustCartwt =
                        MaxCartWt;
                    objOutgoingCleanScaleWeight.ShowDialog();
                    //Written by Ravi K on 25th July 2013 as the validation resulted is to be referred at other
                    //locations in the program while validating the weight manual entry for Empty and not Empty.
                    this.drWeightValidationResult = objOutgoingCleanScaleWeight.DrResult;

                    this.grossWeight = Convert.ToString(objOutgoingCleanScaleWeight.GrossWeight);
                    this.manualWt = this.grossWeight;

                    if (this.grossWeight == Convert.ToString(this.lblTareNumber.Text.Trim()))
                    {
                        this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                    }
                    //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                    else if ((VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                        || (VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                    {
                        this.PerformInsertIfGrossWtIsGreaterOrLesserThanTareWtByTenLbs();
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
                this.lblCartID.Text = "0";
                this.lblRFIDCode1.Text = string.Empty;
                this.lblCartColor.Text = string.Empty;
                this.txtCartID.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                //this.txtBarcodeValue.Enabled = true;
                this.txtBarCode.Enabled = true;
                this.btnScale.Enabled = false;
                this.btnManualWtEntry.Enabled = false;
                this.btnAddHangerBars.Enabled = false;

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
                this.btnPrintISCCT.Enabled = false;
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
                    objChangeDiv.CustomerID = Convert.ToInt32(
                        this.dgvPending.SelectedRows[0].Cells["CustomerID"].Value);

                    objChangeDiv.ShowDialog();

                    this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value =
                        objChangeDiv.CustomerDivision.Trim();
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
                             this.dgvPending.SelectedRows[0].Cells["SeqSave"].Value)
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
            this.dtPending.Columns.Add("Description");
            this.dtPending.Columns.Add("CCTNumber");


            this.dtPending.Columns.Add("HangerBarcode");

            //Added by Umesh 15/03/2024 for storing the Other type details
            //this.dtPending.Columns.Add("OtherTypeId");
            //this.dtPending.Columns.Add("OthersWeight");

            //this.dtPending.Columns.Add("DriverID");
            //this.dtPending.Columns.Add("DriverName");
            //this.dtPending.Columns.Add("WeighMasterID");
            //this.dtPending.Columns.Add("WeighMasterName");
            //this.dtPending.Columns.Add("PickupDate");
            //this.dtPending.Columns.Add("PickupTimeHrs");
            //this.dtPending.Columns.Add("PickTimeMins");
        }

        /// <summary>
        /// Function will perform form load settings in edit mode.
        /// It will start RFID thread after the settings are done.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Added if condition to display the column Name "Desc." when there exists an 
        /// .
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

                    //Added By Ravi K on 30th May 2013 to display the column Name when there exists an empty cart.
                    if (dtRow["NetWt"].ToString() == "0")
                    {
                        dtRow["Description"] = ">>>Empty Cart<<<";
                    }
                    else
                    {
                        dtRow["Description"] = "";
                    }

                    //Added by Ravi K on 11th Sep 2013 to convert the Date Time Processed to Military Format
                    //as per the task assigned thjru skype on 11th Sep 2013.
                    string processedTimeToMilitary = dtRow["DateTimeProcessed"].ToString();
                    dtRow["DateTimeProcessed"] = Common.ConvertToMilitary(processedTimeToMilitary);
                    dtRow.AcceptChanges();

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
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Added if condition to display the column Name "Desc." when there exists an empty cart. 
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

                    //Added By Ravi K on 30th May 2013 to display the column Name when there exists an empty cart.
                    if (dtRow["NetWt"].ToString() == "0")
                    {
                        dtRow["Description"] = ">>>Empty Cart<<<";
                    }
                    else
                    {
                        dtRow["Description"] = "";
                        //this.dgvPending.Columns["Description"].Visible = false;
                    }

                    this.dtPending.Rows.Add(dtRow);
                    //Added by Ravi K on 11th Sep 2013 to convert the Date Time Processed to Military Format
                    //as per the task assigned thjru skype on 11th Sep 2013.
                    string processedTimeToMilitary = dtRow["DateTimeProcessed"].ToString();
                    dtRow["DateTimeProcessed"] = Common.ConvertToMilitary(processedTimeToMilitary);
                    dtRow.AcceptChanges();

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

                this.btnOtherItems.Visible = false;
                this.EnableOrDisableControlsBasedOnMandatoryFields(this.isMandatoryFieldFilled);
                //lblTimeoutCountertext.Text = timeoutTimer.ToString();


                //Added function call by Umesh on 11/07/2022
                //for getting plant name

                GetPlantNameFromTextFile();
                FillComboTruckNumber();
                this.isOpened = true;

                // Add columns to datatable for pending carts
                this.AddColumnsToDataTable();
                //this.AddColumnsToDataGridView();

                if (this.customerID != 0)
                {
                    this.SetFormForEditMode(sender, e);
                }
                else
                {
                    this.SetFormForCreateMode();
                }

                this.SetGrid();

                //Added By Ravi K on 2nd Sep 2013 to enable the Functionality of WM and 
                //Driver Selection before finalizing the Cart.

                // Get IS number and fill into textbox
                if (string.IsNullOrEmpty(this.incomingSoilNumber))
                {
                    this.txtISNumber.Text =
                        Convert.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber());
                }
                else
                {
                    this.txtISNumber.Text = this.incomingSoilNumber;
                }

                //Added by Ravi k on 12th Sep 2013 as the wm and driver need to be defaulted to the 
                //current logged in user which were being considered as filter during the retrieval of 
                //Data for DM's and SR List.

                if (this.dgvPending.Rows.Count == 0)
                {
                    BL.User.GetActiveForm("SoilInProcessing");
                }
                // Fill comboboes programatically
                BL.User.FillUserComboboxForWM(this.cboWeighmaster, true, Enums.SelectAllEnum.Select);
                BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

                this.CboTruck.SelectedIndex = 0;


                //Added by Ravi K on 30th Sep 2013 to capture the Driver and Weighmaster ID's 
                //selected at the time of loading the form to use the values when user changes the
                //driver/wm.
                this.prevDriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                this.prevWeighMasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);

                //ResetTimeoutTimer();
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
                this.btnAddHangerBars.Enabled = visiblityFlag;
                this.btnScale.Enabled = visiblityFlag;
                this.btnNextCart.Enabled = visiblityFlag;
                this.btnCancel.Enabled = visiblityFlag;
                this.btnPrintISCCT.Enabled = visiblityFlag;

                //Added by Umesh on 15/03/2024
                //this.btnOtherItems.Enabled = visiblityFlag;
                //Added by Umesh on 07/07/2023
                //this.chkHangerBar.Visible = visiblityFlag;
                //this.chkHangerBarcodeNew.Visible = visiblityFlag;

                if (!visiblityFlag)
                {
                    //this.chkHangerBar.Checked = false;
                    
                    this.lblTareNumber.Text = "0";
                    this.lblRFIDCode1.Text = string.Empty;
                    this.txtCartID.Text = string.Empty;
                    this.txtBarCode.Text = string.Empty;
                    
                    //Added by Umesh on 15/03/2024
                    //this.OtherTypeId = 0;
                    //this.OtherTypeWt = 0;
                }
                else
                {
                    if (!this.isCartManuanlyEntered)
                    {
                        //again commented by Umesh on 25/06/2022
                        //if (this.lblRFIDCode1.Text.Trim() != "")
                        //{
                        //    this.txtCartID.Text = Convert.ToString(
                        //        BL.Cart.GetCartDetailsForMachineReadableCartID(
                        //        this.lblRFIDCode1.Text.Trim()));
                        //}
                        //if (this.txtBarCode.Text.Trim() != "")
                        //{
                        //    this.txtCartID.Text = Convert.ToString(
                        //        BL.Cart.GetCartDetailsForMachineReadableCartID(
                        //        this.txtBarCode.Text.Trim()));
                        //}

                        if (CartIdValid(this.txtCartID.Text))
                        {

                            this.isCartManuanlyEntered =true;
                        }
                        else{

                            Regex scanCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                            if (scanCode.IsMatch(this.txtBarCode.Text))
                            {
                                this.txtCartID.Text = Convert.ToString(BL.Cart.CheckBarcodeExists(VC.ToString
                                  (this.txtBarCode.Text.Trim())));
                            }
                        }
                                                               
                        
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

        private bool isCurrentCartValidated = false;

        /// <summary>
        /// Function will validate cart on cart id text box leave event.
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
        /// Modified By : Ravi K        Date : 07th May 2013
        /// Mod Reason  : Added If conditions and displaying message box and login screen
        ///               when WM selects a cart which does not actually belong to
        ///               the selected customer.
        /// </summary>
        private bool ValidateCartDetails()
        {
            bool isCartAlreadyProcessed = false;


            //Resolving code smell issue
            if(isCartAlreadyProcessed){}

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
                    //this.InsertEventRFIDThreadlog("1001 - " + "Cart ID:" +
                    //   this.txtCartID.Text + "-" + this.grossWeight + " " + this.rfidData
                    //   + "Xponder Code: " + lblRFIDCode1.Text.Trim());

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
                        this.lblCartID.Text = Convert.ToString(objCart[0].HumanRedableCartID);

                        this.txtCartID.Text = Convert.ToString(objCart[0].HumanRedableCartID);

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
                            this.txtCartID.Text = Convert.ToString(
                                BL.Cart.GetCartDetailsForMachineReadableCartID(
                                this.lblRFIDCode1.Text.Trim()));
                        }

                        #region Commented
                        //if (!isCartAlreadyProcessed)
                        //{
                        //    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                        //    {
                        //        int[] cartLocation = BL.CartLocation.GetCartLocation(
                        //                Convert.ToInt32(this.txtCartID.Text.Trim()));

                        //        if (this.customerID != cartLocation[1])
                        //        {
                        //            string[] cartColors = BL.Customer.GetCartColorsForCustomer(
                        //                this.customerID);

                        //            if (this.lblCartColor.Text.Trim() !=
                        //                "<" + Convert.ToString(Enums.SelectAllEnum.Unknown) + ">")
                        //            {

                        //if (!cartColors.Contains(this.lblCartColor.Text.Trim()))
                        //{
                        //    this.InsertEventRFIDThreadlog("100: Cart Color is Identified  " +
                        //    "and Entering to btnPause Valdiation"
                        //                + cartLocation[1].ToString() + "CartColor:" + this.lblCartColor.Text.Trim());
                        //    if (this.btnPause.Text == "II &Pause")
                        //    {
                        //        if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                        //        {
                        //            ActivateReportsForm objMessageForm =
                        //                new ActivateReportsForm(Enums.OperationEnum.Continue
                        //                , 375, 148, 106, 85, 187, 85, "Continue"
                        //                , "Cancel", 344, 37
                        //                , "Cart color has not been assigned " +
                        //                "to this customer."
                        //                , Enums.MessageFormEnum.
                        //                CartColorNotBeenAssignedToCustomer
                        //                , 75, 25, 75, 25);
                        //            objMessageForm.TopMost = true;

                        //            this.InsertEventRFIDThreadlog("101: Ready to Show the Cart Color Not assigned Message"
                        //                + cartLocation[1].ToString() + "CartColor:" + this.lblCartColor.Text.Trim());
                        //            objMessageForm.ShowDialog();

                        //            this.drResult = objMessageForm.DrResult;

                        //            if (this.drResult ==
                        //                System.Windows.Forms.DialogResult.Cancel)
                        //            {
                        //                this.txtCartID.Text = string.Empty;
                        //                this.txtCartID.ForeColor = Color.Black;

                        //                this.VisibleCart(false, 0, false);
                        //                this.SetBackcolorOfCartColor(
                        //                    false, "255,255,255");
                        //                return false;
                        //            }
                        //        }
                        //    }
                        //}
                        //}
                        //}
                        //           else
                        //           {
                        //               MessageBox.Show("Please assign cart color " +
                        //                   "by using edit cart button");
                        //               return false;
                        //           }
                        //        }
                        //    }
                        //}
                        #endregion Commented.

                        //Commented by Ravi K on 17th Jun 2013 as per Richard's Skype Request to remove the message

                        //this.InsertEventRFIDThreadlog("102: Entered the location to Halt TCIS as" +
                        //"the current customer Location:" + objCart[0].CurrentLocation.ToString() + "***CartID:  "
                        //+ this.txtCartID.Text + "Customer ID: " + this.CustomerID + "BtnPause: " + this.btnPause.Text + " ***");
                        if (objCart[0].CurrentLocation != 1)
                        {
                            //this.InsertEventRFIDThreadlog("103: Enterd this location as the cartLocation is not " +
                            //    "the current customer" + objCart[0].CurrentLocation.ToString());

                            if (this.customerID !=
                                Convert.ToInt32(objCart[0].CurrentCustomerID))
                            {
                                // this.InsertEventRFIDThreadlog("104: Ready to Proceed to Check if BtnPause  " +
                                //"the current customer" + objCart[0].CurrentLocation.ToString() + "Customer Name:  " +
                                //"CartID:" + this.txtCartID.Text.Trim());
                                if (this.btnPause.Text == "II &Pause")
                                {
                                    //    this.InsertEventRFIDThreadlog("105: Button Pause Text is same " +
                                    //"the current customer" + objCart[0].CurrentLocation.ToString() + "Customer Name:  " +
                                    //"CartID:" + this.txtCartID.Text.Trim());

                                    if (!string.IsNullOrEmpty(this.txtCartID.Text))
                                    {
                                        string customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);

                                        //        this.InsertEventRFIDThreadlog("106: Ready to Halt TCIS" +
                                        //"the current customer" + objCart[0].CurrentLocation.ToString() + "Customer Name: 
                                        //" + customerName +
                                        //"CartID:" + this.txtCartID.Text.Trim());

                                        //Written by Ravi K on 25th Sep 2013 as the repetive functionality was 
                                        //commonized.
                                        this.HaltTCIS(this.txtCartID.Text.Trim());
                                        this.isCurrentCartValidated = false;
                                        #region Commented temporarily on 25th Sep 2013
                                        //Written By Ravi K on 07th May 2013 for Displaying Message Window on the 
                                        //IL Processing Screen when the user enters a cart ID that does not belong
                                        //to the current selected customer.
                                        //ActivateReportsForm objMessageForm =
                                        //    new ActivateReportsForm(Enums.OperationEnum.Continue, 570, 258, 230, 175
                                        //        , 230, 175, "Continue", "Cancel", 540, 147
                                        //        , "TCIS has been HALTED! A major problem has been detected!\n\n " +
                                        //        "You are trying to process a cart through Incoming Soil,\n whose last known " +
                                        //        "location, " + "''" +this.customerName + "''" + ", does" +
                                        //        " not match the customer currently set up!\n\n " +
                                        //        "You cannot proceed without Owner-Level access credentials."
                                        //        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                                        //        , 85, 35, 0, 0);
                                        //objMessageForm.TopMost = true;
                                        //objMessageForm.ShowDialog();
                                        //this.drResult = objMessageForm.DrResult;

                                        //if (this.drResult == DialogResult.OK)
                                        //{
                                        //    LoginForm frmLogin = new LoginForm();
                                        //    frmLogin.TransactionType = TransactionTypeEnum.ILEnum;
                                        //    frmLogin.ShowDialog();

                                        //    if (frmLogin.ValidatedForIL)
                                        //    {
                                        //        frmLogin.Close();
                                        //    }
                                        //    else
                                        //    {
                                        //        frmLogin.Close();
                                        //        ActivateReportsForm objCancelMessageForm =
                                        //    new ActivateReportsForm(Enums.OperationEnum.Continue, 510, 198, 205, 125
                                        //        , 205, 125, "", "Cancel", 480, 97
                                        //        , "Cannot Proceed to use this Cart without Owner-Level access credentials.\n " +
                                        //        "As the Cart You are trying to process through Incoming Soil,\n belongs to " +
                                        //        " ''" + this.customerName + "''" + " \n"
                                        //        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                                        //        , 0, 0, 85, 35);
                                        //        objCancelMessageForm.ShowDialog();
                                        //        return false;
                                        //    }
                                        //}
                                        #endregion Commented temporarily on 25th Sep 2013
                                    }
                                }
                            }
                        }


                        if (Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                        {
                            if (this.btnPause.Text == "II &Pause")
                            {
                                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                                {
                                    string notes = "Call Maintenance \n" +
                                        Convert.ToString(objCart[0].Notes) + "\n" +
                                        "Call Maintenance";

                                    MessageBox.Show("This cart has maintenenace " +
                                        "hold set. \n\n" + notes);
                                }
                            }
                        }

                        //Added By Ravi on 10th Jun 2013 to validate if there were any entries with the
                        //CartID# being considered as Zero.
                        #region Validation when the CartID is Zero suspesion location

                        if ((string.IsNullOrEmpty(VC.ToString(objCart[0].HumanRedableCartID)))
                            || (VC.ToString(objCart[0].HumanRedableCartID) == "0"))
                        {
                            this.HaltTCIS(VC.ToString(objCart[0].HumanRedableCartID));
                            this.isCurrentCartValidated = false;
                            #region Commented temporarily on 25th Sep 2013
                            //ActivateReportsForm objMessageForm =
                            //                    new ActivateReportsForm(Enums.OperationEnum.Continue, 570, 258, 230, 175
                            //                        , 230, 175, "Continue", "Cancel", 540, 147
                            //                        , "TCIS has been HALTED! A major problem has been detected!\n\n " +
                            //                        "You are trying to process a cart through Incoming Soil,\n whose last known " +
                            //                        "location, " + "''" + objCart[0].HumanRedableCartID + "''" + ", does" +
                            //                        " not match the customer currently set up!\n\n " +
                            //                        "You cannot proceed without Owner-Level access credentials."
                            //                        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                            //                        , 85, 35, 0, 0);
                            //objMessageForm.TopMost = true;
                            //objMessageForm.ShowDialog();
                            //this.drResult = objMessageForm.DrResult;

                            //if (this.drResult == DialogResult.OK)
                            //{
                            //    LoginForm frmLogin = new LoginForm();
                            //    frmLogin.TransactionType = TransactionTypeEnum.ILEnum;
                            //    frmLogin.ShowDialog();

                            //    if (frmLogin.ValidatedForIL)
                            //    {
                            //        frmLogin.Close();
                            //    }
                            //    else
                            //    {
                            //        frmLogin.Close();
                            //        ActivateReportsForm objCancelMessageForm =
                            //    new ActivateReportsForm(Enums.OperationEnum.Continue, 510, 198, 205, 125
                            //        , 205, 125, "", "Cancel", 480, 97
                            //        , "Cannot Proceed to use this Cart without Owner-Level access credentials.\n " +
                            //        "As the Cart You are trying to process through Incoming Soil,\n belongs to " +
                            //        " ''" + objCart[0].HumanRedableCartID + "''" + " \n"
                            //        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                            //        , 0, 0, 85, 35);
                            //        objCancelMessageForm.ShowDialog();
                            //        return false;
                            //    }
                            //}
                            #endregion Commented temporarily on 25th Sep 2013
                        }
                        #endregion
                    }
                    else
                    {
                        this.txtCartID.Select();
                    }
                }
            }

            return this.isCurrentCartValidated;
        }

        private bool isCartValid = false;

        /// <summary>
        /// created By: Ravi K
        /// Date      : 07th May 2013
        /// Remarks   : Calls the cart Creation Functionality to allow the 
        /// user to create a new cart in the IL screen.
        /// </summary>
        private void CallCreateCart()
        {
            this.cartNotExistingFlag = false;

            //Changed by Ravi K on 26th Sep 2013 to check if the 
            //user to be allowed for adding the Barcode Asset Tag
            if (!this.isBarcodeNotExisted)
            {
                if (Classes.Common.ValidateCartCreatingUser())
                {
                    this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.Create);
                }
                else
                {
                    Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
                        "Please Consult the Owner!!!");
                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                    //of carts when the user is not permitted to create the cart.
                    this.EnableButtonsOnCartCreatingUserValidated();
                }
            }
            else
            {
                this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
                this.isBarcodeNotExisted = false;
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:26th Sep 2013
        /// Remarks: this function calls the carts editor when that
        /// </summary>
        private void CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum operation)
        {
            CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
            objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());

            //Added by Ravi K on 16th Oct 2013 to assign the xponder to the cart Identified 
            //thru manual entry and update in the cart editor screen.
            objCreateCartForm.TransactionTypeEnum = TransactionTypeEnum.SoilIn;
            objCreateCartForm.CartEntryModeEnum = this.cartIdentificationMode;

            if (!string.IsNullOrEmpty(this.transponderCode))
            {
                objCreateCartForm.MachineReadableCartID = this.transponderCode;
            }
            else
            {
                objCreateCartForm.MachineReadableCartID = this.lblRFIDCode1.Text.Trim();
            }
            objCreateCartForm.CartBarcodeAssetTag = this.txtHangerBarcodeValue.Text.Trim();

            objCreateCartForm.ShowDialog();
            this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
            this.drResult = objCreateCartForm.DrResult;
            this.transponderCode = string.Empty;

            if (this.drResult == System.Windows.Forms.DialogResult.OK)
            {
                this.isTransponderKnown = true;
                this.cartNotExistingFlag = false;
                this.OnCartIDLeave();

                if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                {
                    this.btnScale.Select();
                }
                else
                {
                    this.txtCartID.Select();
                }

            }
            else
            {
                this.EnableButtonsOnCartCreatingUserValidated();
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:13th Aug 2013
        /// Remarks: Functions set the Enable and Disabling the 
        ///          Form Controls and flags basing on the permission
        ///          Validated for creating the Cart.
        /// </summary>
        private void EnableButtonsOnCartCreatingUserValidated()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.txtCartID.Select();
            this.EnableButtons(false);
            this.isCartCreatingUserValid = false;
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date: 08th May 2013
        /// Remarks: to Check the Cart Details when the focus is brought 
        ///          from the CartID text to the Next Control.
        /// Modified By: Ravi K     Date: 13th Jun 2013
        /// Remarks: Added object and event args as the btnscale_click is not being called
        ///          and required to check further.
        /// </summary>
        /// <returns></returns>
        private bool OnCartIDLeave()
        {
            //Added by Ravi K on 06th May 2013 to Validate enetered CartID and Alert the user to create the new cart
            //with the specified cartID.

            this.cartAlreadyProcessed = false;
            string machID = string.Empty;
            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                this.isCartManuanlyEntered = true;
                //if (Convert.ToBoolean(this.isCartManuanlyEntered))
                //{
                //    string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

                //    if (!string.IsNullOrEmpty(machID))
                //    {
                //        this.txtCartID.ForeColor = Color.Red;
                //    }
                //    else
                //    {
                //        this.txtCartID.ForeColor = Color.Purple;
                //    }
                //}
                //else
                //{
                //    this.lblRFIDCode1.Text = this.rfidData;
                //    this.txtCartID.ForeColor = Color.Black;
                //}

                // Set color of cart id text. old code
                if (Convert.ToBoolean(this.isCartManuanlyEntered))
                {
                    this.txtCartID.ForeColor = Color.Red;
                }
                else
                {
                    this.txtCartID.ForeColor = Color.Purple;
                }


                //if (Convert.ToBoolean(this.isCartManuanlyEntered))
                //{
                //    machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

                //    if (!string.IsNullOrEmpty(machID))
                //    {
                //        this.txtCartID.ForeColor = Color.Red;
                //    }
                //    else
                //    {
                //        this.txtCartID.ForeColor = Color.Purple;
                //        this.isCartManuanlyEntered = false;
                //    }
                //}
                //else
                //{
                //    this.lblRFIDCode1.Text = this.rfidData;
                //    this.txtCartID.ForeColor = Color.Black;
                //}

                //Added by Ravi K on 26th Sep 2013
                //to check the existence of both Barcode and 
                //humanreadable cartID.
                bool isHumanReadableCartIDExists = false;
                isHumanReadableCartIDExists = BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim()));

                if ((isHumanReadableCartIDExists))
                //&& (BL.Cart.CheckBarcodeIDExists(this.txtBarcodeValue.Text.Trim())))
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if ((objCart != null) || (objCart.Count == 0))
                    {
                        if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                            {
                                this.PerformLeave();
                            }
                            else
                            {
                                this.CallCreateCartForm(OperationEnum.Edit);
                                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                //of carts when the user is not permitted to create the cart.
                                if (isCartCreatingUserValid)
                                {
                                    this.PerformLeave();
                                }
                            }
                        }
                        else
                        {
                            string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                            //commented and added by Umesh on 11/07/2023
                            //MessageBox.Show(note[0] + " Please call Richard immediately.");
                            MessageBox.Show(note[0] + " Please tape a repair tag on this cart. Thank you"); 
                            this.EnableButtons(false);
                            this.cartLeaveFlag = false;
                            this.RunRFIDThread();
                        }

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    if (dgvRow.Index != 0)
                                    {
                                        this.cartAlreadyProcessed = true;
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;

                                        break;
                                    }
                                    else
                                    {
                                        this.cartAlreadyProcessed = true;
                                        #region Commented
                                        //Commented and retained as this might be required in future
                                        //MessagePopup objMessagePopup = new MessagePopup();
                                        //objMessagePopup.MessageText =
                                        //    "This cart was the most recent one processed.";
                                        //objMessagePopup.WindowBackColor = Color.Cyan;
                                        //objMessagePopup.WindowForeColor = Color.Black;
                                        //objMessagePopup.TimerInterval = 5000;
                                        //objMessagePopup.TopMost = true;
                                        //objMessagePopup.ShowDialog();
                                        #endregion Commented

                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;
                                        this.isCartManuanlyEntered = true;
                                        this.rfidData = string.Empty;

                                        break;
                                    }
                                }
                                else if (Convert.ToBoolean(!this.isCartManuanlyEntered))
                                {
                                    //again commented by Umesh on 25/06/2022
                                    //if (this.lblRFIDCode1.Text.Trim() != "")
                                    //{
                                        if (this.lblRFIDCode1.Text.Trim() ==
                                        Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value))
                                        {
                                            if (dgvRow.Index != 0)
                                            {
                                                this.cartAlreadyProcessed = true;
                                                MessageBox.Show("This cart is already processed.");
                                                this.VisibleCart(false, 0, false);
                                                this.txtCartID.Text = string.Empty;
                                                this.txtCartID.ForeColor = Color.Black;
                                                this.lblRFIDCode1.Text = string.Empty;
                                                break;
                                            }
                                        }
 
                                    //}
                                }
                            }
                        }

                        #region Commented 14th Jun 2013
                        //if (!this.cartAlreadyProcessed)
                        //{
                        //    this.isCartValid = this.ValidateCartDetails();

                        //    if (this.isCartValid)
                        //    {
                        //        this.btnManualWtEntry.Enabled = true;
                        //        this.btnScale.Enabled = true;
                        //        this.btnNextCart.Enabled = true;
                        //        this.btnCancel.Enabled = true;
                        //        this.btnClose.Enabled = false;
                        //        //added the below of condition as it should read 
                        //        //the scale automatically when processing the carts 
                        //        //thru the scale

                        //        //commented the below if condition Temporarily on 13th Jun 2013
                        //        // as the object and eventargs are added to call the btnscale_click functionality

                        //        if (!isWeightEnteredManually)
                        //        {
                        //            this.RunScaleWtThread();
                        //        }
                        //        //Commented as this is leading to addition of the 
                        //        //the cart to the rt. pane before confirmation.
                        //        //this.OnScaleClick(sender, e);
                        //        //btnScale_Click(sender,e);
                        //    }
                        //}
                        //else
                        //{
                        //    this.RunRFIDThread();
                        //}
                        #endregion Commented 14th Jun 2013
                    }
                }
                else
                {
                    this.EnableButtons(false);
                    //Written By Ravi K on 26th Sep 2013 to validate and the cart 
                    //and display relevant message.
                    string cartMessage = string.Empty;
                    string buttonText = string.Empty;

                    if (!isHumanReadableCartIDExists)
                    {
                        cartMessage = "Cart does not exist.";
                        buttonText = "Create";
                    }
                    else
                    {
                        cartMessage = "Cart's Barcode Does Not Exist";
                        buttonText = "Add Barcode";
                        this.isBarcodeNotExisted = true;
                    }

                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, buttonText, "Cancel", 173, 37, cartMessage.Trim()
                   , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateCart();
                    }
                    else
                    {
                        this.CancelCreateCart();
                    }
                }
            }
            else
            {
                this.cartLeaveFlag = false;
                this.RunRFIDThread();
            }

            //using (TextWriter tw = new StreamWriter(slogPath, true))
            //{
            //    tw.WriteLine(GetCurrentDateTimeAndUser() + this.txtCartID.Text + " Cart ID " + "   Selected for customer " + this.btnSelectCustomer.Text);
            //    tw.WriteLine();
            //}

            return this.cartLeaveFlag;
        }


        /// <summary>
        /// Written By: Ravi K  Date: 14th Jun 2013
        /// Remarks: Implemented with arguments as the previous functionality 
        ///          without arguments does not suffice the required functionality
        ///          of calling the btn_scale function.
        /// </summary>
        /// <returns></returns>
        private bool OnCartIDLeave(object sender, EventArgs e)
        {
            string machID = string.Empty;

            //Added by Ravi K on 06th May 2013 to Validate enetered CartID and Alert the user to create the new cart
            //with the specified cartID.
            this.cartAlreadyProcessed = false;
            this.isCartManuanlyEntered = true;

            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                //Added by Ravi K on 12th Sep 2013 to default wm and Driver defaulted to
                //current logged in user.
                //this.cboDriver.SelectedValue = TenderCareInformationSystemForm.UserID;
                //this.cboWeighmaster.SelectedValue = TenderCareInformationSystemForm.UserID;

                if (Convert.ToBoolean(this.isCartManuanlyEntered))
                {
                    machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if (!string.IsNullOrEmpty(machID))
                    {
                        this.txtCartID.ForeColor = Color.Red;
                    }
                    else
                    {
                        this.txtCartID.ForeColor = Color.Purple;
                        this.isCartManuanlyEntered = false;
                    }
                }
                else
                {
                    this.lblRFIDCode1.Text = this.rfidData;
                    this.txtCartID.ForeColor = Color.Black;
                }

                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if ((objCart != null) || (objCart.Count == 0))
                    {
                        if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                        {
                            //Added by Ravi K on 16th Aug 2013 to validate and alert the user for unknown transponders
                            machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

                            if (string.IsNullOrEmpty(txtBarCode.Text.Trim()))
                            {
                                if (!string.IsNullOrEmpty(objCart[0].AssetTag))
                                    this.txtBarCode.Text = VC.ToString(objCart[0].AssetTag);
                                else
                                    this.txtBarCode.Text = VC.ToString(objCart[0].LinenMaster);
                            }

                            if ((machID == this.lblRFIDCode1.Text) && (!string.IsNullOrEmpty(machID)))
                            {

                                if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                                {
                                    this.PerformLeave();
                                }
                                else
                                {
                                    this.CallCreateCartForm(OperationEnum.Edit);

                                    if (isCartCreatingUserValid)
                                    {
                                        this.PerformLeave();
                                    }
                                }
                            }
                            else
                            {
                                if ((this.isTransponderKnown) && (!(string.IsNullOrEmpty(this.transponderCode))))
                                {
                                    this.PerformLeave();
                                }
                                else if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                                {
                                    this.PerformLeave();

                                }
                                else
                                {
                                    this.CallCreateCartForm(OperationEnum.View);

                                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                    //of carts when the user is not permitted to create the cart.
                                    if (isCartCreatingUserValid)
                                    {
                                        this.PerformLeave();
                                    }
                                }
                            }
                        }
                        else
                        {
                            //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
                            string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                            //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
                            //MessageBox.Show(note[0] + " Please call Richard immediately.");
                            MessageBox.Show(note[0] + " Please tape a repair tag on this cart. Thank you"); 
                            this.EnableButtons(false);
                            this.cartLeaveFlag = false;
                            this.RunRFIDThread();
                        }

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    if (dgvRow.Index != 0)
                                    {
                                        this.cartAlreadyProcessed = true;
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtBarCode.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;

                                        break;
                                    }
                                    else
                                    {
                                        this.cartAlreadyProcessed = true;
                                        #region Commented
                                        //Commented and retained as this might be required in future
                                        //MessagePopup objMessagePopup = new MessagePopup();
                                        //objMessagePopup.MessageText =
                                        //    "This cart was the most recent one processed.";
                                        //objMessagePopup.WindowBackColor = Color.Cyan;
                                        //objMessagePopup.WindowForeColor = Color.Black;
                                        //objMessagePopup.TimerInterval = 5000;
                                        //objMessagePopup.TopMost = true;
                                        //objMessagePopup.ShowDialog();
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtBarCode.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;
                                        this.isCartManuanlyEntered = true;
                                        this.rfidData = string.Empty;
                                        #endregion Commented
                                        break;
                                    }
                                }
                                else if (Convert.ToBoolean(!this.isCartManuanlyEntered))
                                {
                                    //if condition added by Umesh on 24/06/2022
                                    //again commented by Umesh on 25/06/2022
                                    //if (this.lblRFIDCode1.Text.Trim() != "")
                                    //{
                                        if (this.txtBarCode.Text.Trim() ==
                                         Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value))
                                        {
                                            if (dgvRow.Index != 0)
                                            {
                                                this.cartAlreadyProcessed = true;
                                                MessageBox.Show("This cart is already processed.");
                                                this.VisibleCart(false, 0, false);
                                                this.txtCartID.Text = string.Empty;
                                                this.txtCartID.ForeColor = Color.Black;
                                                this.lblRFIDCode1.Text = string.Empty;
                                                break;
                                            }
                                        }
                                    //}
                                  // Original code
                                        //if (this.lblRFIDCode1.Text.Trim() ==
                                        //     Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value))
                                        //{
                                        //    if (dgvRow.Index != 0)
                                        //    {
                                        //        this.cartAlreadyProcessed = true;
                                        //        MessageBox.Show("This cart is already processed.");
                                        //        this.VisibleCart(false, 0, false);
                                        //        this.txtCartID.Text = string.Empty;
                                        //        this.txtCartID.ForeColor = Color.Black;
                                        //        this.lblRFIDCode1.Text = string.Empty;
                                        //        break;
                                        //    }
                                        //}
                                }
                            }
                        }

                        if (!this.cartAlreadyProcessed)
                        {
                            this.isCartValid = this.ValidateCartDetails();

                            if (this.isCartValid)
                            {
                                this.btnManualWtEntry.Enabled = true;
                                this.btnScale.Enabled = true;
                                this.btnNextCart.Enabled = true;
                                this.btnCancel.Enabled = true;
                                this.btnClose.Enabled = false;
                                this.btnAddHangerBars.Enabled = true;
                                //added the below of condition as it should read 
                                //the scale automatically when processing the carts 
                                //thru the scale

                                //commented the below if condition Temporarily on 13th Jun 2013
                                // as the object and eventargs are added to call the btnscale_click functionality
                                if (!isWeightEnteredManually)
                                {
                                    this.RunScaleWtThread();
                                }
                                //Commented as this is leading to addition of the 
                                //the cart to the rt. pane before confirmation.
                                //this.OnScaleClick(sender, e);
                                //btnScale_Click(sender, e);
                            }
                        }
                        else
                        {
                            this.RunRFIDThread();
                        }
                    }
                }
                else
                {
                    this.EnableButtons(false);

                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
                   , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateCart();
                    }
                    else
                    {
                        this.CancelCreateCart();
                    }
                }
            }
            else
            {
                this.cartLeaveFlag = false;
                this.RunRFIDThread();
            }

            return this.cartLeaveFlag;
        }

        /// <summary>
        /// Writen By: Ravi K       Date: 04th Oct 2013
        /// remarks: if the barcode is identified to be existing in the 
        ///          database, the cart is further taken to be processed with 
        ///          the details acquired on recognition of the cart's barcode
        ///          by fetching the details of the cart required in processing 
        ///          the cart.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <returns></returns>
        private bool OnBarcodeCartIDLeave(object sender, EventArgs e)
        {
            //Added by Ravi K on 06th May 2013 to Validate enetered CartID and Alert the user to create the new cart
            //with the specified cartID.

            this.cartAlreadyProcessed = false;

            if (!string.IsNullOrEmpty(this.txtHangerBarcodeValue.Text.Trim()))
            {
                //Added by Ravi K on 12th Sep 2013 to default wm and Driver defaulted to
                //current logged in user.
                this.cboDriver.SelectedValue = TenderCareInformationSystemForm.UserID;
                this.cboWeighmaster.SelectedValue = TenderCareInformationSystemForm.UserID;

                if (Convert.ToBoolean(this.isCartManuanlyEntered))
                {
                    string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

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

                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
                {
                    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

                    if ((objCart != null) || (objCart.Count == 0))
                    {
                        if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                        {
                            if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                            {
                                this.PerformLeave();
                            }
                            else
                            {
                                this.CallCreateCartForm(OperationEnum.Edit);
                                //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                                //of carts when the user is not permitted to create the cart.
                                if (isCartCreatingUserValid)
                                {

                                    this.PerformLeave();
                                }
                            }
                        }
                        else
                        {
                            //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
                            string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

                            //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
                            //MessageBox.Show(note[0] + " Please call Richard immediately.");
                            MessageBox.Show(note[0] + " Please tape a repair tag on this cart. Thank you"); 
                            this.EnableButtons(false);
                            this.cartLeaveFlag = false;
                            this.RunRFIDThread();
                        }

                        if (this.dgvPending.Rows.Count > 0)
                        {
                            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                            {
                                if (this.txtCartID.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                                {
                                    if (dgvRow.Index != 0)
                                    {
                                        this.cartAlreadyProcessed = true;
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;

                                        break;
                                    }
                                    else
                                    {
                                        this.cartAlreadyProcessed = true;
                                        #region Commented
                                        //Commented and retained as this might be required in future
                                        //MessagePopup objMessagePopup = new MessagePopup();
                                        //objMessagePopup.MessageText =
                                        //    "This cart was the most recent one processed.";
                                        //objMessagePopup.WindowBackColor = Color.Cyan;
                                        //objMessagePopup.WindowForeColor = Color.Black;
                                        //objMessagePopup.TimerInterval = 5000;
                                        //objMessagePopup.TopMost = true;
                                        //objMessagePopup.ShowDialog();
                                        MessageBox.Show("This cart is already processed.");
                                        this.VisibleCart(false, 0, false);
                                        this.txtCartID.Text = string.Empty;
                                        this.txtCartID.ForeColor = Color.Black;
                                        this.lblRFIDCode1.Text = string.Empty;
                                        this.isCartManuanlyEntered = true;
                                        this.rfidData = string.Empty;
                                        #endregion Commented
                                        break;
                                    }
                                }
                                else if (Convert.ToBoolean(!this.isCartManuanlyEntered))
                                {
                                    if (this.lblRFIDCode1.Text.Trim() ==
                                    Convert.ToString(dgvRow.Cells["MachineReadableCartID"].Value))
                                    {
                                        if (dgvRow.Index != 0)
                                        {
                                            this.cartAlreadyProcessed = true;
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
                        }

                        if (!this.cartAlreadyProcessed)
                        {
                            this.isCartValid = this.ValidateCartDetails();

                            if (this.isCartValid)
                            {
                                this.btnManualWtEntry.Enabled = true;
                                this.btnScale.Enabled = true;
                                this.btnNextCart.Enabled = true;
                                this.btnCancel.Enabled = true;
                                this.btnClose.Enabled = false;
                                this.btnAddHangerBars.Enabled = true;
                                //added the below of condition as it should read 
                                //the scale automatically when processing the carts 
                                //thru the scale

                                //commented the below if condition Temporarily on 13th Jun 2013
                                // as the object and eventargs are added to call the btnscale_click functionality
                                if (!isWeightEnteredManually)
                                {
                                    this.RunScaleWtThread();
                                }
                                //Commented as this is leading to addition of the 
                                //the cart to the rt. pane before confirmation.
                                //this.OnScaleClick(sender, e);
                                //btnScale_Click(sender, e);
                            }
                        }
                        else
                        {
                            this.RunRFIDThread();
                        }
                    }
                }
                else
                {
                    this.EnableButtons(false);

                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
                   , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateCart();
                    }
                    else
                    {
                        this.CancelCreateCart();
                    }
                }
            }
            else
            {
                this.cartLeaveFlag = false;
                this.RunRFIDThread();
            }

            return this.cartLeaveFlag;
        }
        #region Commented
        /// <summary>
        /// Created By: Ravi K      Date      : 08th May 2013
        /// Remarks   : to Check the Cart Details when the focus is brought 
        ///             from the CartID text to the Next Control.
        /// Modified By:Ravi K      Date      : 05th Jun 2013
        /// Remarks   : Added code snippet with if condition to set the cart color
        ///             for the selected cart.
        /// </summary>
        /// <returns></returns>
        //private bool OnCartIDLeave()
        //{
        //    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
        //    {
        //        // Set color of cart id text.
        //        if (Convert.ToBoolean(this.isCartManuanlyEntered))
        //        {
        //            string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

        //            if (!string.IsNullOrEmpty(machID))
        //            {
        //                this.txtCartID.ForeColor = Color.Red;
        //            }
        //            else
        //            {
        //                this.txtCartID.ForeColor = Color.Purple;
        //            }
        //        }
        //        else
        //        {
        //            this.txtCartID.ForeColor = Color.Black;
        //        }

        //        if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
        //        {
        //            List<Entities.Cart> objCart = new List<Entities.Cart>();
        //            objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

        //            if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
        //            {
        //                if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        //                {
        //                    this.PerformLeave();
        //                }
        //                else
        //                {
        //                    this.CallCreateCartForm(OperationEnum.Edit);
        //                    this.PerformLeave();
        //                }
        //            }
        //            else
        //            {
        //                //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
        //                string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

        //                //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
        //                MessageBox.Show(note[0] + " Please call Richard immediately.");
        //                this.EnableButtons(false);
        //                this.cartLeaveFlag = false;
        //                this.RunRFIDThread();
        //            }
        //        }
        //        else
        //        {
        //            this.EnableButtons(false);

        //            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        //           , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
        //           , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
        //            objMessageForm.TopMost = true;
        //            objMessageForm.ShowDialog();

        //            this.drResult = objMessageForm.DrResult;

        //            if (this.drResult == System.Windows.Forms.DialogResult.OK)
        //            {
        //                this.CallCreateCart();
        //            }
        //            else
        //            {
        //                this.CancelCreateCart();
        //            }
        //        }
        //    }
        //    else
        //    {
        //        this.cartLeaveFlag = false;
        //    }

        //    return this.cartLeaveFlag;
        //}


        //Commented Temporarily on 06th Jun 2013 to check the CartIDLEave funcitonality without Parameters
        //private bool OnCartIDLeave(Object sender, EventArgs e)
        //{
        //    //Added by Ravi K on 06th May 2013 to Validate enetered CartID and Alert the user to create the new cart
        //    //with the specified cartID.
        //    bool cartAlreadyProcessed = false;

        //    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
        //    {

        //        //Added by Ravi K on 05th Jun 2013 to set the color for the selected cart.
        //        // Set color of cart id text.
        //        if (Convert.ToBoolean(this.isCartManuanlyEntered))
        //        {
        //            string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(this.txtCartID.Text.Trim()));

        //            if (!string.IsNullOrEmpty(machID))
        //            {
        //                this.txtCartID.ForeColor = Color.Red;
        //            }
        //            else
        //            {
        //                this.txtCartID.ForeColor = Color.Purple;
        //            }
        //        }
        //        else
        //        {
        //            this.lblRFIDCode1.Text = this.rfidData;
        //            this.txtCartID.ForeColor = Color.Black;
        //        }

        //        if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
        //        {

        //            List<Entities.Cart> objCart = new List<Entities.Cart>();
        //            objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));

        //            if ((objCart != null) && (objCart.Count > 0))
        //            {

        //                if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
        //                {
        //                    //Added by Ravi K on 08th May 2013
        //                    if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        //                    {
        //                        this.PerformLeave();
        //                    }
        //                    else
        //                    {
        //                        this.CallCreateCartForm(OperationEnum.Edit);
        //                        this.PerformLeave();
        //                    }

        //                }

        //                if (this.dgvPending.Rows.Count > 0)
        //                {
        //                    foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
        //                    {
        //                        if (this.txtCartID.Text.Trim() ==
        //                            Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
        //                        {
        //                            if (dgvRow.Index != 0)
        //                            {
        //                                cartAlreadyProcessed = true;
        //                                MessageBox.Show("This cart is already processed.");
        //                                this.VisibleCart(false, 0, false);
        //                                this.txtCartID.Text = string.Empty;
        //                                this.txtCartID.ForeColor = Color.Black;
        //                                this.lblRFIDCode1.Text = string.Empty;

        //                                break;
        //                            }
        //                            else
        //                            {
        //                                cartAlreadyProcessed = true;
        //                                #region Commented
        //                                //Commented and retained as this might be required in future
        //                                //MessagePopup objMessagePopup = new MessagePopup();
        //                                //objMessagePopup.MessageText =
        //                                //    "This cart was the most recent one processed.";
        //                                //objMessagePopup.WindowBackColor = Color.Cyan;
        //                                //objMessagePopup.WindowForeColor = Color.Black;
        //                                //objMessagePopup.TimerInterval = 5000;
        //                                //objMessagePopup.TopMost = true;
        //                                //objMessagePopup.ShowDialog();
        //                                //this.VisibleCart(false, 0, false);
        //                                //this.txtCartID.Text = string.Empty;
        //                                //this.txtCartID.ForeColor = Color.Black;
        //                                //this.lblRFIDCode1.Text = string.Empty;
        //                                //this.isCartManuanlyEntered = true;
        //                                //this.rfidData = string.Empty;
        //                                #endregion Commented
        //                                break;
        //                            }
        //                        }
        //                    }
        //                }

        //                if (!cartAlreadyProcessed)
        //                {
        //                    this.isCartValid = this.ValidateCartDetails();

        //                    if (this.isCartValid)
        //                    {
        //                        this.btnManualWtEntry.Enabled = true;
        //                        this.btnScale.Enabled = true;
        //                        this.btnNextCart.Enabled = true;
        //                        this.btnCancel.Enabled = true;
        //                        this.btnClose.Enabled = false;

        //                        btnScale_Click(sender, e);
        //                    }
        //                }
        //                else
        //                {
        //                    this.RunRFIDThread();
        //                }

        //            }

        //            else
        //            {
        //                //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
        //                string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

        //                //Changed the message as per Task #28 by Ravi K on 05th Dec 2012
        //                //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
        //                MessageBox.Show(note[0] + " Please call this to management's attention immediately.");
        //                this.RunRFIDThread();
        //            }

        //            #region Commented
        //            //if (!Convert.ToBoolean(objCart[0].IsMaintenanceHold))
        //            //{
        //            //    if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
        //            //    {
        //            //        this.PerformLeave();
        //            //    }
        //            //    else
        //            //    {
        //            //        this.CallCreateCartForm(OperationEnum.Edit);
        //            //        this.PerformLeave();
        //            //    }
        //            //}
        //            //else
        //            //{
        //            //    //string[] note = Convert.ToString(objCart[0].Notes).Split('<');
        //            //    string[] note = objCart[0].Notes.Split(new string[] { "<<<" }, StringSplitOptions.RemoveEmptyEntries);

        //            //    //MessageBox.Show("Cart has maintenace hold. Please call Richard immediately.");
        //            //    MessageBox.Show(note[0] + " Please call Richard immediately.");
        //            //    this.EnableButtons(false);
        //            //    this.cartLeaveFlag = false;
        //            //    this.RunRFIDThread();
        //            //}
        //            #endregion Commented
        //        }
        //        else
        //        {
        //            this.EnableButtons(false);

        //            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
        //           , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
        //           , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
        //            objMessageForm.TopMost = true;
        //            objMessageForm.ShowDialog();

        //            this.drResult = objMessageForm.DrResult;

        //            if (this.drResult == System.Windows.Forms.DialogResult.OK)
        //            {
        //                this.CallCreateCart();
        //            }
        //            else
        //            {
        //                this.CancelCreateCart();
        //            }
        //        }
        //    }
        //    else
        //    {
        //        this.cartLeaveFlag = false;
        //        this.RunRFIDThread();
        //    }

        //    return this.cartLeaveFlag;
        //}
        #endregion Commented

        /// <summary>
        /// Created By: Ravi K
        /// Date: 06th May 2013
        /// Remarks: this function checks if the focus was out of Cart ID TExt box or not.
        /// and if the focus is out, proceeds to the IL Processing. 
        /// </summary>
        private void PerformLeave()
        {
            bool colorflag = true;

            if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
            {
                if (!this.CartExists())
                {
                    colorflag = this.GetCartDetails();

                    if (colorflag)
                    {
                        this.EnableButtons(true);
                        pendingListflag = true;
                        this.btnScale.Select();
                    }
                    else
                    {
                        this.EnableButtons(false);
                    }
                }
                else
                {
                    this.SetValueToZero();
                    this.EnableButtons(false);

                    this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
                            " is currently pending manifest.", "", MessageBoxButtons.OKCancel);

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        pendingListflag = true;
                        //this.btnEditCartContents.PerformClick();
                        this.btnNextCart.Select();
                    }
                    else
                    {
                        this.RunRFIDThread();
                    }
                }

                this.cartNotExistingFlag = false;

                ////Added By Umesh on 24/06/2022 for setting the manual cart 
                //this.isCartManuanlyEntered = false;

            }
            else
            {
                this.EnableButtons(false);

                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                    , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
                    , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
                objMessageForm.TopMost = true;
                objMessageForm.ShowDialog();

                this.drResult = objMessageForm.DrResult;

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.CallCreateCartForm(Enums.OperationEnum.Create);

                    //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                    //of carts when the user is not permitted to create the cart.
                    if (isCartCreatingUserValid)
                    {
                        this.GetCartDetails();
                    }

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.cartNotExistingFlag = true;
                        this.OnCartIDLeave();
                        this.btnScale.Select();
                    }
                    else
                    {
                        this.cartNotExistingFlag = false;
                        this.txtCartID.Text = string.Empty;
                        this.txtCartID.ForeColor = Color.Black;
                        this.isCartManuanlyEntered = true;
                        this.txtCartID.Select();
                    }
                }
                else
                {
                    this.cartNotExistingFlag = false;
                    this.txtCartID.Select();
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date: 06th May 2013
        /// Remarks: Enables the buttons for Processing IL
        /// as per the existence of the CartID in the Database
        /// </summary>
        /// <param name="flag"></param>
        private void EnableButtons(bool flag)
        {
            this.btnScale.Enabled = flag;
            this.btnManualWtEntry.Enabled = flag;
            this.btnNextCart.Enabled = flag;
            this.btnCancel.Enabled = flag;
            this.btnPrintISCCT.Enabled = flag;
            this.btnAddHangerBars.Enabled = flag;
        }

        /// <summary>
        ///Created By: Ravi K
        ///Date      : 07th May 2013
        ///Remarks   : this function opens the cart creation form 
        ///            to facilitate the user to create the cart 
        ///            that does not exist in the system.
        /// Modified By : Ravi K        Date : 13th Aug 2013
        /// Mod Reason  : Added if condition to validate the user credentials for 
        ///               creating a cart.
        /// </summary>
        /// <param name="operation"></param>
        private void CallCreateCartForm(Enums.OperationEnum operation)
        {
            //Added by Ravi k on 26th Sep 2013
            //to validate the if the entered barcode exist's or not
            //and if not proceed the user activity to add the barcode 
            //Asset tag to the Cart.
            if (!this.isBarcodeNotExisted)
            {
                //Added by Ravi K on 16th Oct 2013 to allow the user to assign the transponder to a known cart 

                if (this.isTransponderKnown)
                {
                    if (Classes.Common.ValidateCartCreatingUser())
                    {
                        if (!cartTenThousand)
                        {
                            CartCreateForm objCreateCartForm = new CartCreateForm(operation, this.Text.Trim());
                            objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                            objCreateCartForm.MachineReadableCartID = this.transponderCode;
                            objCreateCartForm.ShowDialog();
                            this.transponderCode = string.Empty;

                            this.drResult = objCreateCartForm.DrResult;

                            if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
                            {
                                this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
                                this.lblCartColor.Text = objCreateCartForm.CartColor;
                                this.hangerBar = objCreateCartForm.HangerBar;
                                this.swivelQuantity = objCreateCartForm.SwivelQuantity;
                                this.isTransponderKnown = true;
                            }
                        }
                        this.isCartCreatingUserValid = true;
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK("You are Not Authorised to Create a New Cart.\n" +
                            "Please Consult the Owner!!!");
                        //Added by Ravi K on 13th Aug 2013 to avoid further processing 
                        //of carts when the user is not permitted to create the cart.
                        this.isCartCreatingUserValid = false;
                        this.txtCartID.Text = string.Empty;
                    }
                }
                else
                {
                    this.cartIdentificationMode = Enums.CartEntryModeEnum.RFID;
                    this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
                    this.isBarcodeNotExisted = false;
                }
            }
            else
            {
                this.cartIdentificationMode = Enums.CartEntryModeEnum.BARCODE;
                this.CallCartCreateAfterValidatedforBarcode(Enums.OperationEnum.View);
                this.isBarcodeNotExisted = false;
            }
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 08th May 2013
        /// Remarks   : When the Cart Creation is cancelled, the status of the buttons
        ///             and other controls need to be changed.
        /// </summary>
        private void CancelCreateCart()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            this.isCartManuanlyEntered = true;
            this.txtCartID.Select();
            this.EnableButtons(false);
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 08th May 2013
        /// Remarks   : Function validates if the entered cart Exists for the 
        ///             customer for the respective division
        /// </summary>
        /// <returns></returns>
        private bool CartExists()
        {
            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();
            objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelect(this.customerID
                , VC.ToInt32(this.txtCartID.Text.Trim()), this.CustomerDivisionID);

            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 08th May 2013
        /// Remarks   : Function gets the cart details for the 
        ///             customer for the respective division
        /// Created By: Ravi K
        /// Date      : 05th Jun 2013
        /// Remarks   : Uncommented Cart Location validation
        ///             to enable WM to check for the Cart's 
        ///             Previous location
        /// </summary>
        /// <returns></returns>
        private bool GetCartDetails()
        {
            
            bool validColorFlag = true;

            if (!this.isPickupCompleted)
            {
                this.humanReadableCartID = 0;

                if (this.txtCartID.Text.Trim().Length > 4)
                {
                    this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(
                        lblRFIDCode1.Text.Trim());

                    this.InsertEventRFIDThreadlog("1000::: Getting Xponder Code based on Human ReadableCartID:" + this.txtCartID.Text
                            + "Xponder : " + lblRFIDCode1.Text.Trim());
                }
                else
                {
                    this.humanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
                }

                List<Entities.Cart> objCart = new List<Entities.Cart>();
                objCart = BL.Cart.CartSelectSingle(VC.ToInt32(this.txtCartID.Text.Trim()));

                if ((objCart != null) && (objCart.Count > 0))
                {
                    this.lblTareNumber.Text = VC.ToString(objCart[0].TareWeight);
                    this.lblTareWt.Text = VC.ToString(objCart[0].TareWeight);
                    this.lblCartColor.Text = VC.ToString(objCart[0].Color);
                    this.lblCartID.Text = VC.ToString(objCart[0].HumanRedableCartID);

                    if (!string.IsNullOrEmpty(VC.ToString(objCart[0].ColorVisual)))
                    {
                        this.VisibleCart(true, Convert.ToInt32(objCart[0].SwivelQuantity)
                            , Convert.ToBoolean(objCart[0].HangerBar));
                        this.SetBackcolorOfCartColor(true, VC.ToString(objCart[0].ColorVisual));
                    }
                    else
                    {
                        this.VisibleCart(false, 0, false);
                        this.SetBackcolorOfCartColor(false, "255,255,255");
                    }

                    this.cartLeaveFlag = true;

                    string[] cartColors = BL.Customer.GetCartColorsForCustomer(this.customerID);

                    #region Commented

                    //#region Uncommented
                    //Commented By Ravi K on 17th Jun 2013 to eliminate the message for Cart Color Confirmation
                    //as per the discussion with Richard.
                    //if (this.lblCartColor.Text.Trim() != "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                    //{
                    //    if (!cartColors.Contains(this.lblCartColor.Text.Trim()))
                    //    {
                    //        if (!this.editCartContents)
                    //        {
                    //            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Continue, 375, 148, 106, 85
                    //            , 187, 85, "Continue", "Cancel", 344, 37, "Cart color has not been assigned to this customer."
                    //            , Enums.MessageFormEnum.CartColorNotBeenAssignedToCustomer, 75, 25, 75, 25);
                    //            objMessageForm.TopMost = true;
                    //            objMessageForm.ShowDialog();

                    //            this.drResult = objMessageForm.DrResult;

                    //            if (this.drResult == System.Windows.Forms.DialogResult.Cancel)
                    //            {
                    //                validColorFlag = false;
                    //                this.txtCartID.Text = string.Empty;
                    //                this.txtCartID.ForeColor = Color.Black;
                    //                this.isCartManuanlyEntered = true;

                    //                this.VisibleCart(false, 0, false);
                    //                this.SetBackcolorOfCartColor(false, "255,255,255");

                    //                return false;
                    //            }
                    //        }
                    //    }
                    //}
                    //#endregion Uncommented

                    //    if (objCart[0].CurrentLocation != 1)
                    //    {
                    //        string customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);

                    //        ActivateReportsForm objMessageForm = new ActivateReportsForm(
                    //            Enums.OperationEnum.Continue, 400, 148, 106, 85
                    //        , 187, 85, "Continue", "Cancel", 370, 37
                    //        , "Warning: The last known location for this cart is: " + customerName
                    //        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                    //        , 75, 25, 75, 25);
                    //        objMessageForm.TopMost = true;
                    //        objMessageForm.ShowDialog();

                    //        this.drResult = objMessageForm.DrResult;

                    //        if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
                    //        {
                    //            return true;
                    //        }
                    //        else
                    //        {
                    //            return false;
                    //        }
                    //    }
                    //}
                    #endregion commented
                }
                else
                {
                    this.txtCartID.Select();
                }
            }

            return validColorFlag;
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 08th May 2013
        /// Remarks   : 
        /// </summary>
        private void SetValueToZero()
        {
            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartID.Text = "0";
            this.lblCartColor.Text = string.Empty;
            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");
            //this.dgvItemsList.Rows.Clear();
        }

        /// <summary>
        /// Modified By: Ravi K
        /// Date:      : 24th May 2013
        /// Remarks    : added if cindition to check if the cartid textbox is empty or not.
        /// Modified By: Ravi K
        /// Date:      : 29th May 2013
        /// Remarks    : Changed the message 
        /// Modified By: Ravi K     Date: 03rd Jul 2013
        /// Remarks    : Implemented valdiation for the Cyan Message being displayed
        ///              when the cart is taken off the scale after processing a cart.
        /// </summary>
        /// <returns></returns>
        private bool ValidateCart()
        {
            bool validateCart = true;

            if (this.dgvPending.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    if (Convert.ToInt32(this.txtCartID.Text.Trim()) ==
                        Convert.ToInt32(this.dgvPending.Rows[0].Cells["HumanReadableCartID"].Value))
                    {
                        if (!validateCart)
                        {
                            MessagePopup objMessagePopup = new MessagePopup();
                            objMessagePopup.MessageText =
                                "This cart has already been processed.";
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

                            validateCart = false;
                            cartValidated = true;
                        }
                        else
                        {
                            validateCart = false;
                            cartValidated = validateCart;
                        }
                    }
                }
                else
                {
                    validateCart = false;
                    cartValidated = validateCart;
                }
                this.RunRFIDThread();
            }
            return validateCart;
        }

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : Ravi K        Date : 2nd Jul 2013
        /// Remarks: added validation for the validateCart Functions
        ///          as the function resulted in displaying the message
        ///          when the cart is being moved of the scale for the top most cart
        ///          in the grid on the rt. side.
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

                            this.InsertEventRFIDThreadlog("1293 - " + "Cart ID:" +
                            this.txtCartID.Text + "-" + this.grossWeight + " " + this.rfidData
                           + "Xponder Code: " + lblRFIDCode1.Text.Trim());

                            //Commented the function without Arguments and uncommented the 
                            //function with arguments by Ravi K on 14th Jun 2013 as per the code
                            //Analyzed and the newly included OnCartIDLeave(sender,e)
                            this.OnCartIDLeave(sender, e);
                        }
                        //Added by Ravi K on 16th Oct 2013 to prompt the user to enter the cart ID
                        //when an unknown xponder is identified.
                        else
                        {
                            Classes.Common.ConfirmMessageOK("Unknown RFID Code " + this.rfidData + "\n Please enter the cart ID#");
                            this.txtCartID.Select();
                        }
                    }
                    else
                    {
                        MessagePopup objMessagePopup = new MessagePopup();
                        objMessagePopup.MessageText = "Transponder code invalid. Try again.";
                        objMessagePopup.TimerInterval = 3000;
                        objMessagePopup.ShowDialog();
                        this.lblRFIDCode1.Text = string.Empty;

                        this.isCartManuanlyEntered = true;
                        this.rfidData = string.Empty;

                        this.RunRFIDThread();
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

                        if (!cartValidated)
                        {
                            this.ValidateCart();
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
        /// Modified By : Ravi K        Date : 03rd Jun 2013
        /// Mod Reason  : Removed the message line, "do you want to Reweigh it?"
        ///               as discussed with Richard. Added Transaction Screen to 
        ///               Hide the Cart Empty Button in the Message box that is
        ///               Displayed while processing Empty carts.
        /// Modified By : Ravi K        Date : 13th Jun 2013
        /// Mod Reason  : Added an if condition to validate the cart when the gr less than
        ///               tare wt +10 and also less than tare wt. the confirmation q.
        ///               must not be shown, where as it is being shown and to avoid this.
        /// </summary>
        private void PerformInsertIfGrossWtIsGreaterThanTareWt()
        {
            try
            {
                MessageFormWithThreeButtons objMessageForm = new MessageFormWithThreeButtons();
                objMessageForm.Message = "Please Confirm :";
                objMessageForm.TransactionScreen = "Incoming Soil";

                //below if condition is added by Ravi K on 11th Jun 2013 to display the message box only
                //in case of gr < tare +10 lbs
                if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                && (!(VC.ToInt32(this.grossWeight) == VC.ToInt32(this.lblTareNumber.Text.Trim()))))
                {
                    //Written the below If condition by Ravi K on 13th Jun 2013 as per the concern raised by Richard
                    //stating the confirmation q appears when the gross <=  tare and it should not appear
                    if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                        && (VC.ToInt32(this.grossWeight) < VC.ToInt32(this.lblTareNumber.Text.Trim())))
                    {
                        this.drWeightValidationResult = DialogResult.OK;
                    }
                    else if (VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                       && (!(isEmptyConfirmationCounter)))
                    {
                        objMessageForm.ShowDialog();
                        this.drWeightValidationResult = objMessageForm.DrResult;
                        this.isEmptyConfirmationCounter = true;
                    }
                }
                else
                {
                    this.drWeightValidationResult = DialogResult.OK;
                }

                if (this.drWeightValidationResult == DialogResult.OK)
                {
                    // this.btnScale.Select();
                    return;
                }
                else if (this.drWeightValidationResult == DialogResult.Cancel)
                {
                    this.FillGrid();
                    this.NextCartSettings();
                }
                #region start27thJun2013
                //Commented by Ravi K on 27th Jun 2013 as this button was removed
                //Programmatically for IS Module only.
                //else if (this.drWeightValidationResult == DialogResult.Yes)
                //{
                //    this.PerformScaleClick();

                //    this.btnProcessSoilIn.Select();
                //    this.btnNextCart.Enabled = true;
                //    this.btnClose.Enabled = true;
                //    this.btnNextCart.PerformClick();
                //}
                #endregion end27thJun2013

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 29th May 2013
        /// Remarks: Function Checks if the Gross weight entered is Lesser
        ///          or greater than tare weight by 10lbs to mark the cart as 
        ///          Empty Cart.
        /// Modified By : Ravi K        Date : 03rd Jun 2013
        /// Mod Reason  : Removed the message line, "do you want to Reweigh it?"
        ///               as discussed with Richard. Added Transaction Screen to 
        ///               Hide the Cart Empty Button in the Message box that is
        ///               Displayed while processing Empty carts.
        /// Modified By : Ravi K        Date : 11th Jun 2013
        /// Mod Reason  : Renamed the drResult to drWeightValidationResult as
        ///               there was a correlation with drResult being used at other 
        ///               locations in the Program and the usage of the same resulted 
        ///               in display of Messages Repetitively.
        /// Modified By : Ravi K        Date : 13th Jun 2013
        /// Mod Reason  : Added an if condition to validate the cart when the gr less than
        ///               tare wt +10 and also less than tare wt. the confirmation q.
        ///               must not be shown, where as it is being shown and to avoid this.
        /// </summary>
        private void PerformInsertIfGrossWtIsGreaterOrLesserThanTareWtByTenLbs()
        {
            try
            {
                MessageFormWithThreeButtons objMessageForm = new MessageFormWithThreeButtons();
                objMessageForm.Message = "Please Confirm :";
                objMessageForm.TransactionScreen = "Incoming Soil";
                //Commented by Ravi on 11th Jun 2013 to display the message box on the 
                // basis of the entered/captured gross weights.
                //objMessageForm.ShowDialog();
                //below if condition is added by Ravi K on 11th Jun 2013 to display the message box only
                //in case of gr < tare +10 lbs
                if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                && (!(VC.ToInt32(this.grossWeight) == VC.ToInt32(this.lblTareNumber.Text.Trim()))))
                {
                    //Written the below If condition by Ravi K on 13th Jun 2013 as per the concern raised by Richard
                    //stating the confirmation q appears when the gross <=  tare and it should not appear
                    if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                        && (VC.ToInt32(this.grossWeight) < VC.ToInt32(this.lblTareNumber.Text.Trim())))
                    {
                        this.drWeightValidationResult = DialogResult.OK;
                    }
                    else if (VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                        && (!(isEmptyConfirmationCounter)))
                    {
                        //Written by RaviK on 25th July 2013 to perform the necessary action depending on the 
                        //confirmation provided for the cart to be empty or not empty when the weights are entered 
                        //manually.
                        if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10)) &&
                                    (objOutgoingCleanScaleWeight.DrResult == DialogResult.OK))
                        {
                            this.drWeightValidationResult = objOutgoingCleanScaleWeight.DrResult;
                            this.isEmptyConfirmationCounter = true;
                        }
                        else if ((VC.ToDecimal(this.grossWeight) <= (VC.ToDecimal(this.lblTareNumber.Text) + 10)) &&
                                    (objOutgoingCleanScaleWeight.DrResult == DialogResult.Cancel))
                        {
                            this.drWeightValidationResult = objOutgoingCleanScaleWeight.DrResult;
                            this.isEmptyConfirmationCounter = false;
                        }
                        else
                        {
                            objMessageForm.ShowDialog();
                            this.drWeightValidationResult = objMessageForm.DrResult;
                            this.isEmptyConfirmationCounter = true;
                        }
                    }
                }
                else
                {
                    this.drWeightValidationResult = DialogResult.OK;
                }



                if (this.drWeightValidationResult == DialogResult.OK)
                {
                    return;
                }
                else if (this.drWeightValidationResult == DialogResult.Cancel)
                {
                    this.FillGrid();
                    this.NextCartSettings();
                }
                #region Start27thJun2013
                //Commented on 27th Jun 2013 as this button was removed for IS Module
                //by Ravi K.
                //else if (this.drWeightValidationResult == DialogResult.Yes)
                //{
                //    this.PerformScaleClick();

                //    this.btnProcessSoilIn.Select();
                //    this.btnNextCart.Enabled = true;
                //    this.btnClose.Enabled = true;
                //    this.btnNextCart.PerformClick();
                //}
                #endregion End27thJun2013
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function does necessary settings on scale click.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Ravi K        Date : 03rd Apr 2013
        /// Mod Reason  : Added a validation as Gross Weight
        ///               is still accepted when gross is 
        ///               less than Tare Weight. Also Added
        ///               Additional condition in the First
        ///               If condition to Check the gross weight 
        ///               to be greater than TareWeight
        /// </summary>   
        private void PerformScaleClick()
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.grossWeight))
                    && (this.grossWeight) != "0" && (Convert.ToDouble(this.grossWeight) > Convert.ToDouble(this.lblTareNumber.Text)))
                {
                    this.lblNetNumber.Text = Convert.ToString(
                        Convert.ToDecimal(this.grossWeight) -
                        Convert.ToDecimal(this.lblTareNumber.Text));
                    this.lblGrossNumber.Text = Convert.ToString(this.grossWeight.Trim());
                }
                else if (Convert.ToDouble(this.grossWeight) < Convert.ToDouble(this.lblTareNumber.Text))
                {
                    this.grossWeight = this.lblTareNumber.Text;
                }
                else
                {
                    this.lblNetNumber.Text = "0";
                    //this.lblGrossNumber.Text = "0";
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
        /// Modified By : Ravi K        Date : 29th May 2013
        /// Mod Reason  : Implemented functionality for validating the 
        ///               carts with Gross weight +/- 10 lbs to facilitate
        ///               empty Cart Processing in IS Module
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Implemented functionality for validating the 
        ///               carts ID Value as there were instances of Zero 
        ///               being stored as CartID at many scenarios.
        /// Modified By : Ravi K        Date : 05th Jun 2013
        /// Mod Reason  : Implemented functionality for validating the 
        ///               When Gross weight Value is greater than Tare Wt. 
        ///               And user clicks on "Not Empty" Button in the 
        ///               Confirmation Message window for Empty Cart 
        /// Modified By : Ravi K        Date : 03rd Jul 2013
        /// Remarks     : Added Valdiation for Customer Name as the customerID
        ///               being considered as 0 in few instances.
        /// Modified By : Ravi K        Date : 11th Jul 2013
        /// Remarks     : Changed the condition of - 10lbs to -13lbs as per the skype conv.
        /// </summary>
        private void FillGrid()
        {
            try
            {

                int incomingSoilCCTNumber = BL.IncomingSoil.GetMaxISCCTNumber();
                if (!string.IsNullOrEmpty(this.lblTareNumber.Text.Trim())
                    && (Convert.ToInt32(this.lblTareNumber.Text.Trim()) != 0))
                {
                    // Get temp table seq number
                    List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                    objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                    int seqNumber = 0;
                    string SRTNumber = string.Empty;
                    if ((objTemp != null) && (objTemp.Count > 0))
                    {
                        DataTable dtTemp = Classes.Common.ListToDataTable(objTemp);
                        seqNumber = Convert.ToInt32(dtTemp.Rows[0]["Seq"]);                
                    }

                    DataRow dtRow = this.dtPending.NewRow();
                    dtRow["Seq"] = this.dgvPending.Rows.Count + 1;
                    dtRow["LinenTypeID"] = this.linenTypeID;

                    if (this.linenTypeID != 1)
                    {
                        dtRow["LinenType"] = this.btnSelectLinenType.Text.Trim().Replace("&", "");
                    }
                    else
                    {
                        dtRow["LinenType"] = string.Empty;
                    }

                    //Added by Ravi K on 2nd Jul 2013 to validate the customer Selection
                    if (this.btnSelectCustomer.Text != "&Select Customer")
                    {
                        dtRow["Customer"] = this.btnSelectCustomer.Text.Trim();
                        dtRow["CustomerID"] = this.customerID;
                    }
                    else
                    {
                        Common.ShowMessage("Please Select Customer");
                        return;
                    }
                    dtRow["CustomerDivision"] =
                        this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&");
                    //Written By Ravi K on 30th May 2013 to Validate if the Human Readable CartID is not null, before
                    //sedning the data to the rt.pane while saving the IS.

                    if ((VC.ToString(dtRow["HumanReadableCartID"]) != null)
                        || (!(string.IsNullOrEmpty(VC.ToString(dtRow["HumanReadableCartID"])))))
                    {
                        dtRow["HumanReadableCartID"] = this.txtCartID.Text.Trim();
                    }
                    else
                    {
                        this.HaltTCIS(VC.ToString(dtRow["HumanReadableCartID"]));
                    }

                    dtRow["CartColor"] = this.lblCartColor.Text.Trim();
                    dtRow["TareWt"] = this.lblTareNumber.Text.Trim();

                    if (!isWeightEnteredManually)
                    {

                        if (!this.isReadingWeight)
                        {
                            this.grossWeight = this.GetScaleWeight();
                        }

                        //Commented temporarily as this might be required in future.
                        //this.ReadWeight();

                        //Added if condition by Ravi K on 29th Apr 2013 to avoid 
                        //acceptance of zero for gross weight during IL Porcess
                        if (Convert.ToDouble(this.grossWeight) != 0)
                        {
                            dtRow["GrossWt"] = this.grossWeight;
                        }
                        else
                        {
                            //Added by Ravi K on 27th Jun 2013 as there was an instance where 
                            //Carts Gross weight is identified to be zero.
                            #region start27jun2013
                            if (!this.isReadingWeight)
                            {
                                this.grossWeight = this.GetScaleWeight();
                            }
                            else
                            {
                                return;
                            }
                            //Commented Temporarily on 27th Jun 2013 to reread the cart gross thru scale
                            //    Classes.Common.ShowMessage("Attn: Weighmaster:  " + this.txtCartID.Text +
                            //" Carts cannot have zero Gross weight. Please reprocess Cart");
                            //    return;
                            #endregion end27Jun2013

                        }

                        if (!string.IsNullOrEmpty(this.grossWeight))
                        {
                            //Written By Ravi K on 30th May 2013 to Validate the Processing of Empty Carts in IS
                            //Module  as per the discussion with Richard on facilitating the Empty Cart Processing.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Changed this Valdiation By Ravi K on 13th Jun 2013 as the validation is expected
                                //validate gross weight >Tare weight but < than Tarewt +10
                                //Condition before changing on 13th June 2013 (VC.ToInt32(this.grossWeight) >
                                //(VC.ToInt32(this.lblTareNumber.Text.Trim())
                                if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    //Added by Ravi K on 15th Jun 2013 for validating the carts gross wt.
                                    //is less than tarewt - 10 
                                    //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                                    if (VC.ToInt32(this.grossWeight) > (VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                                    {
                                        dtRow["NetWt"] = 0;
                                        dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                        if (dtRow["NetWt"].ToString() == "0")
                                        {
                                            dtRow["Description"] = ">>>Empty Cart<<<";
                                        }
                                    }
                                    else
                                    {
                                        dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                       Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                    }

                                }
                                //Written By Ravi K on 13th Jun 2013 as the below valdiation is expected to facilitate the 
                                //user in the scenario when gross weight is 
                                else if (VC.ToInt32(this.grossWeight) > (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                {
                                    dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                   Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                                else
                                {
                                    dtRow["NetWt"] = 0;
                                    dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                    if (dtRow["NetWt"].ToString() == "0")
                                    {
                                        dtRow["Description"] = ">>>Empty Cart<<<";
                                    }
                                }
                            }
                            else
                            {
                                dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                    Convert.ToInt32(this.lblTareNumber.Text.Trim());
                            }
                        }
                        else
                        {
                            dtRow["NetWt"] = 0 -
                               Convert.ToInt32(this.lblTareNumber.Text.Trim());
                        }
                    }
                    else
                    {
                        dtRow["GrossWt"] = this.manualWt;

                        if (!string.IsNullOrEmpty(this.manualWt))
                        {
                            //Need to Cross check this in the firts hour of 30th May 2013 Morning by Ravi K
                            //as per the scrutiny done on 29th May 2013.                            

                            //Added if condition by Ravi K to show Net Wt. as Zero when the Tare wt. 
                            //= gross weight and the cart is to be considered as zero as on 29th May 2013
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Added if condition by Ravi K to Validate when the user Clicks on "Not Empty"  
                                //Button when gross weight is greater than the tare wt. by less than 10 lbs
                                //and the net wt. is not to be considered as zero as on 05th Jun 2013.
                                if (VC.ToInt32(this.manualWt) > VC.ToInt32(this.lblTareNumber.Text.Trim())
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    dtRow["NetWt"] = Convert.ToInt32(this.manualWt) -
                                   Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                                else
                                {

                                    dtRow["NetWt"] = 0;  // this.lblNetNumber.Text;
                                    dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                    if (dtRow["NetWt"].ToString() == "0")
                                    {
                                        dtRow["Description"] = ">>>Empty Cart<<<";
                                    }
                                }
                            }
                            else
                            {
                                dtRow["NetWt"] = Convert.ToInt32(this.manualWt) -
                                    Convert.ToInt32(this.lblTareNumber.Text.Trim());
                            }

                        }
                        else
                        {
                            dtRow["NetWt"] = 0 -
                               Convert.ToInt32(this.lblTareNumber.Text.Trim());
                        }
                    }

                    dtRow["CustomerDivisionID"] = this.customerDivisionID;
                    dateTimeProcessed = DateTime.Now;
                    dtRow["DateTimeProcessed"] = dateTimeProcessed.ToString("MM/dd/yyyy H:mm ss");
                    dtRow["SeqSave"] = seqNumber + 1;
                    dtRow["MachineReadableCartID"] = this.rfidData;
                    dtRow["IsCartManuallyEntered"] = this.isCartManuanlyEntered;


                    if (this.dtHangerBars.Rows.Count >0)
                    {
                        dtRow["HangerBarcode"] = "View";
                    }
                    else
                    {
                        dtRow["HangerBarcode"] = "";
                    }
                    dtRow["CCTNumber"] = incomingSoilCCTNumber;

                    //Added by Umesh on 15/03/2024 for other type items                  
                    //dtRow["OtherTypeId"] = this.OtherTypeId;
                    //dtRow["OthersWeight"] = this.OtherTypeWt;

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
                    objIncomingSoilTemp.LinenTypeID = this.linenTypeID;
                    objIncomingSoilTemp.CustomerID = this.customerID;
                    objIncomingSoilTemp.Customer = this.btnSelectCustomer.Text.Trim();
                    objIncomingSoilTemp.CustomerDivision = this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&");

                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        objIncomingSoilTemp.HumanReadableCartID =
                            Convert.ToInt32(this.txtCartID.Text.Trim());
                    }
                    else
                    {
                        //Need to Check and implement valdidation to avoid the cartID being sent as zero
                        //as on 29th May 2013
                        objIncomingSoilTemp.HumanReadableCartID = 0;
                        this.HaltTCIS(this.txtCartID.Text.Trim());
                        return;
                    }

                    objIncomingSoilTemp.CartColor = this.lblCartColor.Text.Trim();

                    if (!isWeightEnteredManually)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.grossWeight)))
                        {

                            objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.grossWeight);
                            //Written By Ravi K on 29th May 2013 for storing the Netwt as zero when the Manual weight is greater
                            //or lesser than tare weight by 10 lbs.

                            //Modified By Ravi K on 29th May 2013 as the previous condition has only one validation
                            // for Gross wt.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                 || (VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {

                                if ((VC.ToInt32(this.grossWeight) > VC.ToInt32(this.lblTareNumber.Text.Trim()))
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    objIncomingSoilTemp.NetWt =
                                    Convert.ToDecimal(Convert.ToDecimal(this.grossWeight) -
                                    Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                                }
                                else
                                {
                                    objIncomingSoilTemp.NetWt = 0;
                                    objIncomingSoilTemp.GrossWt = Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                                }
                            }
                            else
                            {
                                objIncomingSoilTemp.NetWt =
                            Convert.ToDecimal(Convert.ToDecimal(this.grossWeight) -
                            Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                            }
                        }
                        else
                        {
                            //Assigned the Tare Wt. as per the DB entries observed stored Gross weight = 0
                            objIncomingSoilTemp.GrossWt = Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.manualWt)))
                        {
                            objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.manualWt);

                            //Written By Ravi K on 29th May 2013 for storing the Netwt as zero when the Manual weight is greater
                            //or lesser than tare weight by 10 lbs.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Added by Ravi to calculate the Net wt. when the User Clicks on "Not Empty" Button 
                                //in the Empty Cart Confirmation Message Box. on 05th Jun 2013
                                if (VC.ToInt32(this.manualWt) > VC.ToInt32(this.lblTareNumber.Text.Trim())
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    objIncomingSoilTemp.NetWt =
                                    Convert.ToDecimal(Convert.ToDecimal(this.manualWt) -
                                    Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                                }
                                else
                                {
                                    objIncomingSoilTemp.NetWt = 0;
                                    objIncomingSoilTemp.GrossWt = VC.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                            }
                            else
                            {
                                objIncomingSoilTemp.NetWt =
                            Convert.ToDecimal(Convert.ToDecimal(this.manualWt) -
                            Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                            }
                        }
                        else
                        {
                            objIncomingSoilTemp.GrossWt = 0;
                        }
                    }

                    objIncomingSoilTemp.TareWt =
                           Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                    objIncomingSoilTemp.CustomerDivisionID = this.customerDivisionID;
                    objIncomingSoilTemp.DateTimeProcessed = this.dateTimeProcessed;
                    objIncomingSoilTemp.SeqSave = 0;
                    objIncomingSoilTemp.MachineReadableCartID = this.rfidData;
                    objIncomingSoilTemp.IsCartManuallyEntered = this.isCartManuanlyEntered;
                    //Written By Ravi K on 21st Jun 2013 for Generateing a CCT number for IncomingSoil
                    //CCT Print.
                    
                    objIncomingSoilTemp.SRTNumber = incomingSoilCCTNumber;
                    BL.IncomingSoil.IncomingSoilTempInsert(objIncomingSoilTemp);

                    //this.UpdateHangerBarIdIncomingSoilTemp(incomingSoilCCTNumber.ToString(), this.txtHangerBarcodeValue.Text.Trim(), this.txtCartID.Text.Trim(), this.customerID);

                   
                    foreach (DataRow dr in dtHangerBars.Rows)
                    {
                        this.SaveHangerBarEntries(incomingSoilCCTNumber.ToString(), this.txtCartID.Text.Trim(), this.customerID,dr["HangerBarcode"].ToString(),Convert.ToInt32(dr["Weight"].ToString()));
                    }


                    //foreach (DataRow dr in OtherItemsDetail.Rows)
                    //{
                    //    this.UpdateOtherItemForIncomingSoilNumber(this.CustomerID, this.humanReadableCartID, VC.ToInt32(dr["OtherItemTypeId"].ToString()), VC.ToDecimal(dr["GrossWeight"].ToString()));

                    //}

                    //Added by Umesh to  insert header detail in temp table

                    //BO.IncomingSoilTempHeaderNew objHeaderTemp = new BO.IncomingSoilTempHeaderNew();
                    //objHeaderTemp.ArchiveDate = "";
                    //objHeaderTemp.CartsLeftBehind = 0;
                    //objHeaderTemp.CustomerID = this.customerID;
                    //objHeaderTemp.DateTimeProcessed = DateTime.Now.ToShortDateString();
                    //objHeaderTemp.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue);
                    //objHeaderTemp.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue);
                    //objHeaderTemp.IncomingSoilNumber = "";
                    //objHeaderTemp.IsArchive = false;
                    //objHeaderTemp.IsDeleted = false;
                    //objHeaderTemp.IsSoiledIn = false;
                    //objHeaderTemp.PickupDateTime = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString()).ToString();
                    //objHeaderTemp.PickupDateTimeAmPm = "";
                    //objHeaderTemp.SRTNumber = "";
                    //objHeaderTemp.TruckId = this.CboTruck.SelectedItem.ToString();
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



                    //Yogesh Gugale 6-June-2018 To log the soil receving cart
                    Classes.Log.WriteLog(sLogFilePath, txtCartID.Text, btnSelectCustomer.Text, "<Plant>", "SR-" + incomingSoilCCTNumber, this.dateTimeProcessed);
                }

                this.SetGrid();
                this.isEmptyConfirmationCounter = false;
                //Added by Ravi K on 21st Jun 2013 for opening the CCT for Incoming Soil.
                this.PrintIncomingSoilCCT(0);


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date:25th Sep 2013
        /// Remarks: To make this functionality a common Functionality to be used 
        ///          in Soil Receiving form
        /// Modified By: Ravi K     Date: 10th Oct 2013
        /// Remarks: Added Validation and changes in the message to Halt TCIS and
        ///          and allow the user to Reprocess the Cart.
        /// </summary>
        private void HaltTCIS(string humanCartID)
        {
            //Added below code by Ravi K on 10th Oct 2013 
            //to display different messages at different instances of the 
            //Processing stage.
            StringBuilder haltMessage = new StringBuilder();

            if (!((String.IsNullOrEmpty(humanCartID))
                || (VC.ToString(humanCartID) == "0")))
            {
                haltMessage.Append("You are trying to process a cart through Soil Receiving,\n whose last known ");
                haltMessage.Append("location, " + "''" + this.txtCartID.Text + ", does");
                haltMessage.Append(" not match the customer currently set up!\n\n ");
                haltMessage.Append("You cannot proceed without Owner-Level access credentials.");
                haltMessage.Append("\n While Entering the Cart");
            }
            else
            {
                haltMessage.Append("You are trying to process a cart,\n\n whose Cart ID is Zero(0)");
                haltMessage.Append(" \nPlease REPROCESS the CART");
            }

            ActivateReportsForm objMessageForm =
                        new ActivateReportsForm(Enums.OperationEnum.Continue, 570, 258, 230, 175
                                                , 230, 175, "Continue", "Cancel", 540, 147
                                                , "TCIS has been HALTED! A major problem has been detected!\n\n " +
                                                haltMessage
                //dgvPending.SelectedRows[0].Cells["HumanReadableCartID"]                                                
                                                , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                                                , 85, 35, 0, 0);
            objMessageForm.TopMost = true;
            objMessageForm.ShowDialog();
            this.drResult = objMessageForm.DrResult;

            if (this.drResult == DialogResult.OK)
            {
                //Written by Ravi K on 10th Oct 2013 to Halt TCIS 
                //when a humanreadable CartID is expected to be 0(Zero).
                if (!VC.ToString(haltMessage).Contains("REPROCESS"))
                {
                    //Commented by Yogesh 28-May-2019 as per Richard inputs
                    //error is handled such that the user need only acknowledge the error by clicking [Ok].  After clicking [Ok], nothing else should need to be done regarding that error.
                    //LoginForm frmLogin = new LoginForm();
                    //frmLogin.TransactionType = TransactionTypeEnum.ILEnum;
                    //frmLogin.ShowDialog();

                    //if (frmLogin.ValidatedForIL)
                    //{
                    //    frmLogin.Close();
                    //}
                    //else
                    //{
                    //    frmLogin.Close();
                    //    ActivateReportsForm objCancelMessageForm =
                    //new ActivateReportsForm(Enums.OperationEnum.Continue, 510, 198, 205, 125
                    //    , 205, 125, "", "Cancel", 480, 97
                    //    , "Cannot Proceed to use this Cart without Owner-Level access credentials.\n " +
                    //    "As the Cart You are trying to process through Soil Receiving,\n belongs to " +
                    //    " ''" + this.txtCartID.Text +
                    //        //dgvPending.SelectedRows[0].Cells["HumanReadableCartID"] 
                    //    "''" + " \n"
                    //    , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                    //    , 0, 0, 85, 35);
                    //    objCancelMessageForm.ShowDialog();
                    //    //return false;
                    //}
                    //End Yogesh
                }
                else
                {
                    this.isCartValid = false;
                }
            }
        }

        /// <summary>
        /// Added By: Ravi k        Date 21st Jun 2013
        /// Remarks: Fetches the Data to the report on the basis of 
        ///          customerID, CustomerDivisionID, HumnaCartID.
        /// Added By: Ravi k        Date 26th Jun 2013
        /// Remarks: Added if condition to valdiate and avoid printing of the Ticket
        ///          when the cart is empty.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="customerDivisionID"></param>
        /// <param name="humanCartID"></param>
        private void PrintIncomingSoilCCT(int callingOption)
        {
            int custID = 0;
            int cartID = 0;
            int divID = 0;

            if (callingOption == 3)
            {
                DataTable dt = BL.IncomingSoil.GetIncomingSoilDataForReprint(this.lastIncomingSoilNumberToPrint);
                custID = Convert.ToInt32(dt.Rows[0]["CustomerID"].ToString());
                cartID = Convert.ToInt32(dt.Rows[0]["HumanReadableCartID"].ToString());
                divID = Convert.ToInt32(dt.Rows[0]["CustomerDivisionID"].ToString());
                this.GetIncomingCCTReportData(custID, divID, cartID, 3);
            }
            else
            {
                if (dgvPending.Rows.Count > 0)
                {
                    //Added if condition by Ravi K on 26th Jun 2013 to avoid Ticket Printing for Empty Carts
                    if (dgvPending.SelectedRows[0].Cells["Description"].Value.ToString() != ">>>Empty Cart<<<")
                    {
                        custID = Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["CustomerID"].Value);
                        cartID = Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value);
                        divID = Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                        this.GetIncomingCCTReportData(custID, divID, cartID, 2);
                    }
                }
                else
                {
                    if (dtPending.Rows[0]["Description"].ToString() != ">>>Empty Cart<<<")
                    {
                        custID = this.CustomerID;
                        cartID = this.humanReadableCartID;
                        divID = this.CustomerDivisionID;

                        this.GetIncomingCCTReportData(custID, divID, cartID, 2);
                    }
                }
            }

        }

        #region Commented
        /// <summary>
        /// written By: Ravi K      Date: 24th Jun 2013
        /// Remarks: PrintTicket Function Gets the Data for the 
        ///          latest Incoming Soil CCT to generate the Report.
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="cartID"></param>
        /// <param name="divID"></param>
        /// <param name="callingOption"></param>
        //private void OnPrintTicketClick(int custID, int cartID, int divID, int callingOption)
        //{
        //    // Get latest OC number
        //    //string OCNumber = BL.OutgoingClean.OutgoingCleanSelectID(custID, cartID, divID);
        //    string incomingSoilNumber =BL.IncomingSoil.IncomingSoilTempSelect()

        //    // Get manifests within daterange for cart selected
        //    List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItem =
        //        BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(OCNumber);

        //    DataTable dtOutgoingCleanLinenItem = Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

        //    // Generate datatable to send it to report
        //    DataTable dtOutgoingCleanLinens = new DataTable();
        //    dtOutgoingCleanLinens = this.GenerateDataTableStructure(dtOutgoingCleanLinens);

        //    decimal totalNetWt = 0;

        //    if ((dtOutgoingCleanLinenItem != null) &&
        //        (dtOutgoingCleanLinenItem.Rows.Count > 0))
        //    {
        //        foreach (DataRow dtRow in dtOutgoingCleanLinenItem.Rows)
        //        {
        //            DataRow dRow = dtOutgoingCleanLinens.NewRow();

        //            dRow["LinenItemID"] = dtRow["LinenItemID"];
        //            dRow["LinenItemName"] = dtRow["LinenItem"];
        //            dRow["NetWeight"] = dtRow["NetWeight"];
        //            dRow["Quantity"] = dtRow["Quanity"];
        //            totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
        //            dtOutgoingCleanLinens.Rows.Add(dRow);
        //        }

        //        // Generate dataset to send to report
        //        DataSet dsOutgoingCleanLinens = new DataSet();
        //        dsOutgoingCleanLinens.Tables.Add(dtOutgoingCleanLinens);

        //        List<Entities.OutgoingClean> objOC = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

        //        int userID = objOC[0].UserID;

        //        // Call report viewer form
        //        this.OpenReportViewer(Enums.ReportNameEnum.CartTicket, dsIncomingSoilCCT, Convert.ToInt32(totalNetWt), custID, cartID, divID, callingOption);
        //    }
        //    else
        //    {
        //        Classes.Common.ShowMessage("No records to print.");
        //    }
        //}
        #endregion Commented

        /// <summary>
        /// Created By: Ravi K      Date:24th Jun 2013
        /// Remarks: 
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="divID"></param>
        /// <param name="cartID"></param>
        /// <param name="callingOption"></param>
        private void GetIncomingCCTReportData(int custID, int divID, int cartID, int callingOption)
        {
            dtIncomingSoilCCTReportData = new DataTable();
            if (callingOption == 3)
            {
                dtIncomingSoilCCTReportData = BL.IncomingSoil.GetIncomingSoilCartDataforSelectedCartForReprint(this.lastIncomingSoilNumberToPrint, cartID, divID);
            }
            else
            {
                dtIncomingSoilCCTReportData = BL.IncomingSoil.GetIncomingSoilCartReport(custID, divID, cartID);

            }

            DateTime DateTimeProcessed = Convert.ToDateTime(dtIncomingSoilCCTReportData.Rows[0]["DateTimeProcessed"].ToString());
            string test = DateTimeProcessed.ToString("MM/dd/yyyy HH:mm");
            dtIncomingSoilCCTReportData.Rows[0]["DateTimeProcessed"] = test;

            DataSet dsIncomingSoilCCT = new DataSet();
            dsIncomingSoilCCT.Tables.Add(dtIncomingSoilCCTReportData);

            if ((dsIncomingSoilCCT.Tables[0].Rows.Count > 0) && (dsIncomingSoilCCT != null))
            {
                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.IncomingSoilCCT, dsIncomingSoilCCT, custID, cartID, divID, callingOption);
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 24th Jun 2013
        /// Remarks: 
        /// </summary>
        /// <param name="reportNameEnum"></param>
        /// <param name="dsIncomingSoilCCT"></param>
        /// <param name="custID"></param>
        /// <param name="cartID"></param>
        /// <param name="divID"></param>
        /// <param name="callingOption"></param>
        private void OpenReportViewer(ReportNameEnum objReportName, DataSet dsIncomingSoilCCT, int custID,
            int cartID, int divID, int callingOption)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objReportName;
            objReportViewerForm.DsReportData = dsIncomingSoilCCT;
            objReportViewerForm.CCTNumber = dtIncomingSoilCCTReportData.Rows[0]["SRTNumber"].ToString();
            objReportViewerForm.CustomerID = custID;
            objReportViewerForm.CartId = cartID;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsIncomingSoilCCT, custID,
                cartID, divID, callingOption);
            objReportViewerForm.Show();
            objReportViewerForm.Close();
        }


        /// <summary>
        /// Created By: Ravi K      Date: 24th Jun 2013
        /// Remarks: 
        /// Modified By: Ravi K      Date: 5th Jul 2013
        /// Remarks: Added the Parameter for generating the 
        ///          Barcode Image for the CCTNumber and passing 
        ///          the generated Barcode image to the CCT Report
        ///          for the Incoming Soil Ticket.
        /// Modified By: Ravi K      Date: 8th Jul 2013
        /// Remarks: Added Functionality to Pickup the Customer Name 
        ///          existed in the Shipping Address if specific
        ///          division for a specific customer is assigned
        ///          a different billing name.
        /// </summary>
        /// <param name="dsIncomingSoilCCT"></param>
        /// <param name="custID"></param>
        /// <param name="cartID"></param>
        /// <param name="divID"></param>
        /// <param name="callingOption"></param>
        /// <returns></returns>
        private List<Microsoft.Reporting.WinForms.ReportParameter> GetReportParameters(DataSet dsIncomingSoilCCT,
            int custID, int cartID, int divID, int callingOption)
        {
            int trWt = BL.Cart.GetCartTareWt(cartID);
           
            //Added by Umesh on 07/07/2023 tare wt we are modifying if hanger bar is attached
            trWt = Convert.ToInt32(dtIncomingSoilCCTReportData.Rows[0]["TareWt"]);            

            //string cust = BL.Customer.GetCustomerName(custID);
            string divName = BL.CustomerDivision.GetCustomerDivision(divID);

            //written by Ravi K on 08th Jul 2013 to get the Customer name if there exist's Billto Different Name
            //Value in the Database for the respective customer.
            string customerName = Classes.CustomerCommon.CustomerDifferentBillInfo(custID, divID);

            if ((string.IsNullOrEmpty(customerName)) || (customerName == null))
            {
                customerName = BL.Customer.GetCustomerName(custID);
            }

            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", Convert.ToString(cartID)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TareWeight", Convert.ToString(Convert.ToString(trWt))));
            string cartColor = BL.Cart.GetCartColor(cartID);
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Color", Convert.ToString(cartColor)));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", Convert.ToString(customerName.PadRight(15))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", Convert.ToString(divName)));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWeight", Convert.ToString(Convert.ToInt32(dtIncomingSoilCCTReportData.Rows[0]["NetWt"]))));

            this.cCTNumber = dtIncomingSoilCCTReportData.Rows[0]["SRTNumber"].ToString();


            if (string.IsNullOrEmpty(this.cCTNumber))
            {
                if (callingOption == 1)
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "SRTNumber", "000001"));

                    BL.SystemSettings.SystemSettingsInsertUpdate(
                       VC.ToString(Enums.SystemSettingsEnum.CCTNumber)
                       , "000001", true);
                }
                else
                {
                    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "SRTNumber", "000000"));
                }
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                     "SRTNumber", Convert.ToString(Convert.ToInt32(this.cCTNumber)).PadLeft(6, '0')));
            }



            //Added by Ravi K on 5th Jul 2013 to generate a barcode image for the CCTNumber and 
            //pass the barcode value as a parameter for the image control in Cart Ticket Report
            GenerateBarcode objBarCodeGenerator = new GenerateBarcode();
            objBarCodeGenerator.BarcodeText = "SRT" + this.cCTNumber.ToString();
            //the default path will be the application startup with the folder Barcode 
            //as the default storage path for the barcode image generated.
            objBarCodeGenerator.BarcodeFilePath = Application.StartupPath + "\\Barcode\\";
            byte[] arrPic = objBarCodeGenerator.GetBarcodeImage();
            string barCodeImageBase64 = Convert.ToBase64String(arrPic);

            if (!string.IsNullOrEmpty(barCodeImageBase64))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "BarcodeImage", barCodeImageBase64));
            }

            string dateTimeProcessed = Convert.ToString(Convert.ToDateTime(dtIncomingSoilCCTReportData.Rows[0]["DatetimeProcessed"]).ToString("MM/dd/yyyy H:mm ss"));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "DateTimeProcessed", Convert.ToString(dateTimeProcessed)));

            if (this.txtHangerBarcodeValue.Text.Trim().Length > 0)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "hangerbarcode", "Hanger bar -"+Convert.ToString(this.txtHangerBarcodeValue.Text.Trim())));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "hangerbarcode", ""));
            }



            //if (btnSelectLinenType.Text.TrimStart('&') == "Circulating")
            //{
            //    //Added by Umesh on 10/02/2025 for showing linen types in case of special
            //    this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            //        "LinenType", ""));
            //}
            //else
            //{ 
                //Added by Umesh on 10/02/2025 for showing linen types in case of special
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "LinenType", btnSelectLinenType.Text.TrimStart('&').ToUpper()));
            //}


            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Added By: Ravi k        Date: 21st Jun 2013
        /// Remarks: Fetches the data to the ReportViewer.
        /// </summary>
        /// <param name="customerID"></param>
        private void OpenReportViewer(int customerID)
        {
            DataTable dtIncomingSoilCCT = BL.IncomingSoil.FillManifestList(customerID);

        }

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Added Column Visibility status for Description 
        ///               column to Display when there is an empty cart.
        /// Modified By : Ravi K        Date : 24th Jun 2013
        /// Mod Reason  : Added Column Visibility status for CCTNumber 
        ///               column to avoid Displaying on the screen.
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["Delete"].Visible = true;
                    this.dgvPending.Columns["SeqSave"].Visible = false;
                    this.dgvPending.Columns["LinenTypeID"].Visible = false;
                    this.dgvPending.Columns["CartColorVisual"].Visible = false;
                    this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPending.Columns["CustomerID"].Visible = false;
                    this.dgvPending.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPending.Columns["MachineReadableCartID"].Visible = false;
                    this.dgvPending.Columns["Description"].Visible = false;
                    this.dgvPending.Columns["CCTNumber"].Visible = false;
                    //this.dgvPending.Columns["DriverID"].Visible = false;
                    //this.dgvPending.Columns["DriverName"].Visible = false;
                    //this.dgvPending.Columns["WeighMasterID"].Visible =false;
                    //this.dgvPending.Columns["WeighMasterName"].Visible=false;
                    //this.dgvPending.Columns["PickupDate"].Visible=false;
                    //this.dgvPending.Columns["PickupTimeHrs"].Visible=false;
                    //this.dgvPending.Columns["PickTimeMins"].Visible=false;

                    this.dgvPending.Columns["Seq"].HeaderText = "Seq.#";
                    this.dgvPending.Columns["LinenType"].HeaderText = "Type";
                    this.dgvPending.Columns["Customer"].HeaderText = "Customer";
                    this.dgvPending.Columns["CustomerDivision"].HeaderText = "Cost Center";
                    this.dgvPending.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
                    this.dgvPending.Columns["CartColor"].HeaderText = "Cart Color";
                    this.dgvPending.Columns["GrossWt"].HeaderText = "Gross Wt.";
                    this.dgvPending.Columns["TareWt"].HeaderText = "Tare Wt.";
                    this.dgvPending.Columns["NetWt"].HeaderText = "Net Wt.";
                    this.dgvPending.Columns["DateTimeProcessed"].HeaderText = "Datetime Processed";
                    this.dgvPending.Columns["Description"].HeaderText = "Desc.";
                    this.dgvPending.Columns["CCTNumber"].HeaderText = "CCT";

                    //Added by Umesh on 15/03/2024
                   
                    //this.dgvPending.Columns["OtherTypeId"].Visible = false;
                    //this.dgvPending.Columns["OthersWeight"].Visible = false;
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
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Added Display Index for Description Column to 
        ///               Display the Text Empty Column.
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
                    this.dgvPending.Columns["Description"].DisplayIndex = 5;
                    this.dgvPending.Columns["CartColor"].DisplayIndex = 6;
                    this.dgvPending.Columns["GrossWt"].DisplayIndex = 7;
                    this.dgvPending.Columns["TareWt"].DisplayIndex = 8;
                    this.dgvPending.Columns["NetWt"].DisplayIndex = 9;
                    this.dgvPending.Columns["DateTimeProcessed"].DisplayIndex = 10;
                    this.dgvPending.Columns["HangerBarcode"].DisplayIndex = 10;
                    this.dgvPending.Columns["Delete"].DisplayIndex = 11;
                    this.dgvPending.Columns["CustomerDivisionID"].DisplayIndex = 12;
                    this.dgvPending.Columns["CustomerID"].DisplayIndex = 13;
                    this.dgvPending.Columns["IsCartManuallyEntered"].DisplayIndex = 14;
                    this.dgvPending.Columns["CCTNumber"].DisplayIndex = 15;
                    ////Added by ravi K on 2nd Sep 2013 to Capture the DriverID, WeighMasterID,
                    ////Pickup Date and Time.
                    //this.dgvPending.Columns["DriverID"].DisplayIndex = 16;
                    //this.dgvPending.Columns["DriverName"].DisplayIndex = 17;
                    //this.dgvPending.Columns["WeighMasterID"].DisplayIndex = 18;
                    //this.dgvPending.Columns["WeighMasterName"].DisplayIndex = 19;
                    //this.dgvPending.Columns["PickupDate"].DisplayIndex = 20;
                    //this.dgvPending.Columns["PickupTimeHrs"].DisplayIndex = 21;
                    //this.dgvPending.Columns["PickTimeMins"].DisplayIndex = 22;

                    this.dgvPending.Columns["GrossWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["GrossWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["TareWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["TareWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPending.Columns["NetWt"].ValueType = typeof(Int32);
                    this.dgvPending.Columns["NetWt"].DefaultCellStyle.Format = "#,#";//string.Format("{0:D}");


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
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Added Column Width for the Description field
        ///               to display the Text for Empty Carts
        /// </summary>
        private void SetDataGridViewColumnWidth()
        {
            try
            {
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.dgvPending.Columns["LinenType"].Width =
                      ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["Customer"].Width =
                      ((this.dgvPending.Width * 18) / 100);
                    this.dgvPending.Columns["CustomerDivision"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    this.dgvPending.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 8) / 100);
                    //this.dgvPending.Columns["Description"].Width =
                    //   ((this.dgvPending.Width * 14) / 100);
                    this.dgvPending.Columns["Seq"].Width =
                        ((this.dgvPending.Width * 7) / 100);
                    this.dgvPending.Columns["DateTimeProcessed"].Width =
                        ((this.dgvPending.Width * 18) / 100);
                    this.dgvPending.Columns["CCTNumber"].Width =
                        ((this.dgvPending.Width * 7) / 100);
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
        /// Modified By : Ravi K        Date : 30th May 2013
        /// Mod Reason  : Setting Column Text Alignment for the 
        ///               Description field being added for Empty Cart Text.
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
                    dgvPending.Columns["Description"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                    dgvPending.Columns["CCTNumber"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                    //Added by ravi K on 2nd Sep 2013 to Capture the DriverID, WeighMasterID,
                    //Pickup Date and Time.
                    //dgvPending.Columns["DriverID"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["DriverName"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["WeighMasterID"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["WeighMasterName"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["PickupDate"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["PickupTimeHrs"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
                    //dgvPending.Columns["PickupTimeMins"].DefaultCellStyle.Alignment =
                    //    DataGridViewContentAlignment.MiddleLeft;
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
                        //string machID = BL.Cart.GetMachineReadableCartID(
                        //    Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                        //if (!string.IsNullOrEmpty(machID))
                        //{
                        //    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        //}
                        //else
                        //{
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        //}
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                    }
                }
                else
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                }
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
                if (this.dgvPending.Rows.Count > 0)
                {
                    this.SetDataGridViewColumnVisibility();
                    this.SetDataGridViewColumnDisplayIndex();
                    this.SetDataGridViewColumnWidth();
                    this.SetDataGridViewColumnTextAllignment();
                    this.SetDataGridViewCellBackgroundColor();
                }
                else
                {
                    this.dgvPending.DataSource = null;
                    this.dgvPending.Columns[0].Visible = false;
                }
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
                this.btnAddHangerBars.Enabled = true;
                this.btnClose.Enabled = true;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.ForeColor = Color.Black;
                this.lblCartColor.Text = string.Empty;
                //this.txtHangerBarcodeValue.Enabled = true;
                this.txtBarCode.Enabled = true;

                if (!isWeightEnteredManually)
                {
                    if (!this.isReadingWeight)
                    {
                        this.grossWeight = this.GetScaleWeight();
                    }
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
                this.preservedRfidData = this.rfidData;

                this.index = 0;
                this.btnClose.Enabled = true;

                this.chkHangerBarcodeNew.Checked = false;

                this.lblHangerWeight.Text = "";
                dtHangerBars = new DataTable();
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
        /// Modified By : Ravi K.    Date : 27th-Mar-2013
        /// Mod Reason  : Uncommented the RFID Event Log to analyze the Gross Weight Zero and CartID 0 instances.
        /// Modified By : Ravi K.    Date : 19th-Jun-2013
        /// Mod Reason  : Added Validation to compare the identical weights for the 3rd time.
        /// </summary>
        private void NextCartProcessed(object sender, EventArgs e)
        {
            try
            {
                string tempGrossWt = "0";
                string tempGorssWtNew = "0";
                string identicalTempGrossWt = "0";

                this.CreateLog();

                if (!this.isWeightEnteredManually)
                {
                    if (!this.isReadingWeight)
                    {
                        tempGrossWt = this.GetScaleWeight();
                    }

                    if (!this.isReadingWeight)
                    {
                        tempGorssWtNew = this.GetScaleWeight();
                    }

                    //Added by Ravi K on 19th Jun 2013 to compare the 
                    //identical weights for the 3rd time.
                    if (!this.isReadingWeight)
                    {
                        identicalTempGrossWt = this.GetScaleWeight();

                    }
                }
                else
                {
                    tempGrossWt = this.grossWeight;
                    tempGorssWtNew = this.grossWeight;
                }

                if (!((string.IsNullOrEmpty(tempGorssWtNew))
                        && (tempGorssWtNew == "0") && (string.IsNullOrEmpty(tempGrossWt))
                        && (tempGrossWt == "0") && (string.IsNullOrEmpty(identicalTempGrossWt)
                        && (identicalTempGrossWt == "0"))))
                {
                    if (tempGrossWt == tempGorssWtNew)
                    {
                        if (Convert.ToInt32(this.grossWeight) ==
                            Convert.ToInt32(this.lblTareNumber.Text.Trim()))
                        {
                            this.FillGrid();
                            //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                            //SR Screen.
                            this.InsertEventRFIDThreadlog("Added to Grid ID:" +
                                   this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                   + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                   + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                   "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);

                            this.NextCartSettings();
                            this.isEmptyConfirmationCounter = false;
                        }
                        //Added by Ravi K on 19th Jun 2013 to validate additionally for identical weights
                        else if ((tempGrossWt == identicalTempGrossWt) && (tempGrossWt == tempGorssWtNew))
                        {
                            this.grossWeight = identicalTempGrossWt;
                            this.FillGrid();
                            //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                            //SR Screen.
                            this.InsertEventRFIDThreadlog("Added to Grid ID:" +
                                   this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                   + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                   + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                   "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                            this.NextCartSettings();
                        }
                        else
                        {
                            this.FillGrid();
                            //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                            //SR Screen.
                            this.InsertEventRFIDThreadlog("Added to Grid ID:" +
                                   this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                   + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                   + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                   "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                            this.NextCartSettings();
                        }
                    }
                    else
                    {
                        this.NextCartProcessed(sender, e);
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
                    string tempGrossWt = "0";

                    if (!this.isReadingWeight)
                    {
                        tempGrossWt = this.GetScaleWeight();
                    }

                    string tempGorssWtNew = "0";

                    if (!this.isReadingWeight)
                    {
                        tempGorssWtNew = this.GetScaleWeight();
                    }

                    //Added by Ravi K on 19th Jun 2013 for valdiating 3 identical weights as 
                    //there was still a concern in reading the weights with correlation of 2 identical weights.
                    string identicalTempGrossWt = "0";

                    if (!this.isReadingWeight)
                    {
                        identicalTempGrossWt = this.GetScaleWeight();

                    }

                    if (!((string.IsNullOrEmpty(tempGorssWtNew))
                        && (tempGorssWtNew == "0") && (string.IsNullOrEmpty(tempGrossWt))
                        && (tempGrossWt == "0") && (string.IsNullOrEmpty(identicalTempGrossWt)
                        && (identicalTempGrossWt == "0"))))
                    {

                        if (tempGrossWt == tempGorssWtNew)
                        {
                            this.grossWeight = tempGorssWtNew;

                            this.NextCartProcessed(sender, e);
                        }
                        //Added by Ravi to check the Identical weights for 3 times on 19th Jun 2013.
                        else if ((tempGrossWt == identicalTempGrossWt) && (tempGrossWt == tempGorssWtNew))
                        {
                            this.grossWeight = identicalTempGrossWt;
                            this.NextCartProcessed(sender, e);
                        }
                        else
                        {
                            //Uncommented By Ravi on 27th Mar 2013 to check the Value of Gross Weight and CartID
                            this.NextCart(sender, e);
                        }
                    }
                    else
                    {
                        //Uncommented By Ravi on 27th Mar 2013 to check the Value of Gross Weight and CartID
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
                //Added by Ravi K to insert the log entry when the user deletes a cart from the 
                //SR Screen.
                this.InsertEventRFIDThreadlog("Deleted Cart ID:" +
                       this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                       + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                       "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);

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
        private bool ValidateCustomerAndDivisionAndDataGridView()
        {
            bool validateCustDivAndGridFlag = true;
            validateCustDivAndGridFlag = this.ValidateCustomerAndDivision();

            if (validateCustDivAndGridFlag)
            {
                if (this.dgvPending.Rows.Count == 0)
                {
                    Classes.Common.ShowMessage(
                        "There are no pending carts to process for selected customer.");
                    validateCustDivAndGridFlag = false;
                }
                else
                {
                    //Do nothing
                }
            }

            return validateCustDivAndGridFlag;
        }

        /// <summary>
        /// Modified By: Ravi K     Date: 27th Jun 2013
        /// Remarks: Removed the multiple references to ValidateFlag flag value.
        /// </summary>
        /// <returns></returns>
        private bool ValidateCustomerAndDivision()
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

                if (this.customerDivisionID == 0)
                {
                    Classes.Common.ShowMessage("Please select cost center.");
                    this.btnSelectCustomerDivision.Focus();
                    validateFlag = false;
                }

                //Added By Ravi K on 2nd Sep 2013 to Validate the Pickup Date Time,
                //Driver and WM.
                if (isProcessSoilInClicked)
                {
                    if (this.cboWeighmaster.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select Weigh Master.");
                        this.btnSelectCustomer.Focus();
                        validateFlag = false;
                    }

                    if (this.cboDriver.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select Driver.");
                        this.btnSelectCustomer.Focus();
                        validateFlag = false;
                    }

                    if (!this.ValidatePUTime())
                    {
                        Classes.Common.ShowMessage("Please select valid Pickup time.");
                        this.dtpPickupDate.Focus();
                        validateFlag = false;
                    }

                    //Added by Umesh on 10/10/2022
                    if (this.CboTruck.SelectedIndex == 0)
                    {
                        Classes.Common.ShowMessage("Please select Truck number.");
                        this.btnSelectCustomer.Focus();
                        validateFlag = false;
                    }
                }
            }
            return validateFlag;
        }

        /// <summary>
        /// Function will validate Pickup time.
        /// Created By  : Ravi K.    Date : 02nd-Sep-2013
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
                    DateTime dtForHrsBefore = DateTime.Now.AddHours(-48);
                    DateTime dtForHrsLater = DateTime.Now.AddHours(0);

                    string dtBefore = dtForHrsBefore.ToString("MM/dd/yyyy H:mm");
                    string dtAfter = dtForHrsLater.ToString("MM/dd/yyyy H:mm");

                    string pickupHrs = this.cboPickupTimeHrs.Text.Trim();
                    string pickupMins = this.cboPickupTimeMins.Text.Trim();

                    //Modified adn Added Validation by Ravi K on 11th Sep 2013 for validating the selected Pickup Time.
                    //string amPm = this.cboPickupTimeAmPm.Text.Trim();
                    if (!captureTimeDifference())
                    {
                        this.timeHrs = VC.ToInt32(this.cboPickupTimeHrs.Text.Trim());
                        pickupHrs = Convert.ToString(this.timeHrs);
                    }
                    else
                    {
                        MessageBox.Show("Please Rectify!!! The Delivery Time Selected is beyond 13 hrs.\n" +
                            "Cannot Proceed Until you Select the Correct Pickup Time!!!", "Pickup Time Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        validateFlag = false;
                        ResetTimeComboBox();
                    }

                    string dtPickupTime = string.Empty;

                    // Generate pickup time
                    if (!string.IsNullOrEmpty(pickupHrs))
                    {
                        dtPickupTime = Convert.ToString(
                            this.dtpPickupDate.Text + " " + this.cboPickupTimeHrs.Text.Trim() + ":");

                        if (!string.IsNullOrEmpty(pickupMins))
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime +
                                this.cboPickupTimeMins.Text.Trim() + " ");
                        }
                        else
                        {
                            dtPickupTime = Convert.ToString(dtPickupTime + "00 ");
                        }
                    }

                    dtPickupTime = Convert.ToDateTime(dtPickupTime).ToString("MM/dd/yyyy H:mm");

                    // Check time is greater than 48 hrs from past and not more than current time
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
        /// Created By: Ravi K  Date: 11th Sep 2013
        /// Remarks: To Pickup the Time in Hrs and pass the Hrs to the Hours Combo on the Screen. 
        ///          To Implement the functionality of addign 2 hrs ahead of the current time 
        ///          to delivery time.
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string PickupCurrentHour(string time)
        {
            string convertedHour = DateTime.Now.AddHours(0).ToString("HH:mm");
            string[] timeSplit = convertedHour.Split(':');
            time = timeSplit[0];
            return time;
        }

        /// <summary>
        /// Created By: Ravi k      Date: 11th Sep 2013
        /// Remarks: Added the function to Calculate the Time difference for the selected Delivery Time
        /// to implement the constraint of disabling the user from processing if the Selected Delivery Time is 
        /// < 6 
        /// 
        /// </summary>
        /// <returns></returns>
        private bool captureTimeDifference()
        {
            //Umesh  -  need to consider date also while calculating time difference

            //DateTime curDatetime = new DateTime();

            //Convert.ToDateTime(dtpDate.Text.Trim() + " " + cboDeliveryTimeHrs.Text.Trim() + ":" + cboDeliveryTimeMins.Text.Trim());
            DateTime selectedPickupDatetime = Convert.ToDateTime(this.dtpPickupDate.Text + " " +
                this.cboPickupTimeHrs.Text.Trim() + ":" + this.cboPickupTimeMins.Text.Trim());
            //Convert.ToDateTime(cboDeliveryTimeHrs.Text.Trim() + ":" + cboDeliveryTimeMins.Text.Trim());
            DateTime CurrentDateTime = Convert.ToDateTime(DateTime.Now.ToString());


            //curDatetime = DateTime.Now;
            //int Res = DateTime.Compare(selectedPickupDatetime, CurrentDateTime);


            bool timeByHrs = false;

            //DateTime testDate = new DateTime(2022, 09, 18, 23, 0, 0);
            TimeSpan span = selectedPickupDatetime - CurrentDateTime;
            int TimeDiffinHrs = Convert.ToInt32(span.Hours);

            int DateDiff = Convert.ToInt32(span.Days);

            if ((Convert.ToInt32(DateDiff) < 0) || (Convert.ToInt32(DateDiff) > 0))
            {
                dateInvalid = true;
                timeByHrs = true;
            }
            else
            {
                dateInvalid = false;
                if ((Convert.ToInt32(TimeDiffinHrs) <= -13) || (Convert.ToInt32(TimeDiffinHrs) >= 1))
                {
                    timeByHrs = true;
                    
                }
                else
                {
                    timeByHrs = false;
                }

            }
            return timeByHrs;
        }

        /// <summary>
        /// Function does setttings for time controls.
        /// Created By  : Suvarna S.    Date : 23-August-2011
        /// Modified By : Ravi K        Date : 11th Sep 2013
        /// Mod Reason  : Passed the Converted PickupCurrentHour 
        ///               value to cbodeliveryTimeHrs
        /// </summary>
        private void SetTimeComboBox()
        {
            string SelectedHour = PickupCurrentHour(DateTime.Now.ToShortTimeString() + DateTime.Now.AddHours(0).ToString()).ToString();
            this.cboPickupTimeHrs.Text = SelectedHour; //"1";
            this.cboPickupTimeMins.Text = "00";
        }

        /// <summary>
        /// Function does setttings for date controls.
        /// Created By  : Umesh W.      Date : 19-Sept-2022       
        /// </summary>
        private void SetDatePicker()
        {
            this.dtpPickupDate.Value = DateTime.Today;
        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Suvarna S.    Date : 25-Apr-2012
        /// Modified By : Ravi K        Date : 07th Dec 2012
        /// Mod Reason  : To change the back color of the button when the selected Linen Type is other than Regular
        /// </summary>
        private void OnSelectLinenTypeClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.LinenType
                , this.mnuName, 3);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.linenTypeID = objSelectForm.ValueMember;
                this.linenType = objSelectForm.DisplayMember.ToString();
                this.btnSelectLinenType.Text = this.linenType;

                //written by Ravi to change the back color of the button when the selected Linen Type is other than Regular
                if (this.linenTypeID != 1)
                {
                    btnSelectLinenType.BackColor = Color.Yellow;
                }
                else
                {
                    btnSelectLinenType.BackColor = SystemColors.Control;
                }
            }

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
                        objSelectForm.DisplayMember.ToString();

                    this.PerfromAfterCustomeSelect(sender, e);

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

                            if (dtRow["NetWt"].ToString() == "0")
                            {
                                dtRow["Description"] = ">>>Empty Cart<<<";
                            }
                            else
                            {
                                dtRow["Description"] = "";
                                this.dgvPending.Columns["Description"].Visible = false;
                            }
                            this.dtPending.Rows.Add(dtRow);

                            count = count - 1;
                        }

                        this.dgvPending.DataSource = this.dtPending;
                        this.SetGrid();


                        //resetting timer
                        //timerSREntryTimeout.Enabled = true;
                        //timerSREntryTimeout.Start();
                    }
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
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]).Trim().Replace("&", "&&");
                        this.btnSelectCustomerDivision.Text =
                            Convert.ToString(dtCustDiv.Rows[0]["Division"]).Trim().Replace("&", "&&");
                    }
                    else
                    {
                        this.btnSelectCustomerDivision.Text = "Select &Cost Center";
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

        /// <summary>
        /// Function will save control state before stopping RFID read
        /// and disable all controls in that mode.
        /// Created By  : Suvarna S.    Date : 09-May-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="disabilityFlag">whether to enable/disable controls.</param>
        private void SaveStateAndDisable(bool disabilityFlag)
        {
            this.controlStates[0] = this.btnSelectLinenType.Enabled;
            this.controlStates[1] = this.btnSelectCustomer.Enabled;
            this.controlStates[2] = this.btnSelectCustomerDivision.Enabled;
            this.controlStates[3] = this.txtCartID.Enabled;
            this.controlStates[4] = this.btnManualWtEntry.Enabled;
            this.controlStates[5] = this.btnScale.Enabled;
            this.controlStates[6] = this.btnNextCart.Enabled;
            this.controlStates[7] = this.btnClose.Enabled;
            this.controlStates[8] = this.btnCancel.Enabled;
            this.controlStates[9] = this.dgvPending.Enabled;
            this.controlStates[10] = this.btnProcessSoilIn.Enabled;
            this.controlStates[11] = this.btnChangeDivision.Enabled;
            this.controlStates[12] = this.btnDiagnosticTool.Enabled;
            this.controlStates[13] = this.txtHangerBarcodeValue.Enabled;
            this.controlStates[14] = this.txtBarCode.Enabled;

            this.btnSelectLinenType.Enabled = disabilityFlag;
            this.btnSelectCustomer.Enabled = disabilityFlag;
            this.btnSelectCustomerDivision.Enabled = disabilityFlag;
            this.txtCartID.Enabled = disabilityFlag;
            this.btnManualWtEntry.Enabled = disabilityFlag;
            this.btnScale.Enabled = disabilityFlag;
            this.btnNextCart.Enabled = disabilityFlag;
            this.btnClose.Enabled = disabilityFlag;
            this.btnCancel.Enabled = disabilityFlag;
            this.dgvPending.Enabled = disabilityFlag;
            this.btnProcessSoilIn.Enabled = disabilityFlag;
            this.btnChangeDivision.Enabled = disabilityFlag;
            this.btnDiagnosticTool.Enabled = disabilityFlag;
            this.btnPrintISCCT.Enabled = disabilityFlag;
            this.txtHangerBarcodeValue.Enabled = disabilityFlag;
            this.txtBarCode.Enabled = disabilityFlag;
        }

        /// <summary>
        /// Function will restore control state after resuming RFID read.
        /// Created By  : Suvarna S.    Date : 09-May-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void RestoreStateAndEnable()
        {
            this.btnSelectLinenType.Enabled = this.controlStates[0];
            this.btnSelectCustomer.Enabled = this.controlStates[1];
            this.btnSelectCustomerDivision.Enabled = this.controlStates[2];
            this.txtCartID.Enabled = this.controlStates[3];
            this.btnManualWtEntry.Enabled = this.controlStates[4];
            this.btnScale.Enabled = this.controlStates[5];
            this.btnNextCart.Enabled = this.controlStates[6];
            this.btnClose.Enabled = this.controlStates[7];
            this.btnCancel.Enabled = this.controlStates[8];
            this.dgvPending.Enabled = this.controlStates[9];
            this.btnProcessSoilIn.Enabled = this.controlStates[10];
            this.btnChangeDivision.Enabled = this.controlStates[11];
            this.btnDiagnosticTool.Enabled = this.controlStates[12];
            this.txtHangerBarcodeValue.Enabled = this.controlStates[13];
            this.txtBarCode.Enabled = this.controlStates[14];

        }

        /// <summary>
        /// Created By : Ravi K     Date: 05th Jun 2013
        /// Remarks    : Function Checks the Cart Details to validate the cart
        ///              and check if it is assinged to any other customer.
        /// </summary>
        /// <returns></returns>
        private bool CheckCartData()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                validFlag = false;
            }

            if (validFlag)
            {
                if (this.lblCartColor.Text == "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                {
                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Edit, 203, 148, 19, 85
                        , 100, 85, "Edit", "OK", 173, 37, "Cart data incomplete.", Enums.MessageFormEnum.CartDataIncomplete
                        , 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        validFlag = false;
                    }
                    else
                    {
                        validFlag = true;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Added By: Ravi K        Date: 18th Sep 2013
        /// Remarks : Fills the pending carts grid by fetching the cart 
        ///           data from the Temporary incoming soil table to complete the 
        ///           Pickup.
        /// </summary>
        private void FillPickupGrid()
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

                    dtTempNew.Columns.Add("HangerBarcode");

                   

                    // Filter data for single customer
                    DataView dvFilter = dtTempNew.DefaultView;

                    dvFilter.RowFilter = "CustomerID = " + this.customerID;

                    dtTempNew = dvFilter.ToTable();

                    int count = dtTempNew.Rows.Count;

                    // Fill data into grid.
                    foreach (DataRow dtRowTemp in dtTempNew.Rows)
                    {

                        string hangerBarcode = GetHangerBarcodeFromIncomingSoilTemp(dtRowTemp["SRTNumber"].ToString(), 
                            Convert.ToInt32(dtRowTemp["CustomerID"].ToString()), Convert.ToInt32(VC.ToString(dtRowTemp["HumanReadableCartID"])));

                        dtRowTemp["HangerBarcode"] = hangerBarcode;

                        this.dgvPendingPickupCarts.Rows.Add();
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["chkSelectCart"].Value =
                            true;
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["Seq"].Value =
                            count;
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenTypeID"].Value =
                            dtRowTemp["LinenTypeID"];

                        switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                        {
                            case 1:
                                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
                                    string.Empty;
                                //Convert.ToString(Enums.LinenTypeEnum.Regular);
                                break;

                            case 2:
                                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
                                    Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                                break;

                            case 3:
                                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
                                    Convert.ToString(Enums.LinenTypeEnum.Inventory);
                                break;
                            //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                            //confirmation to avoid Discards in the LinenType List.
                            //case 4:
                            //    this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
                            //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                            //    break;

                            default:
                                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
                                    string.Empty;
                                break;
                        }

                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["Customer"].Value =
                            dtRowTemp["Customer"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerID"].Value =
                            dtRowTemp["CustomerID"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerDivision"].Value =
                            dtRowTemp["CustomerDivision"];
                        //written the below condition by Ravi K on 11th OCT 2013 to validate the CartID 0 aspect and
                        //avoid the occurrence.
                        if (!String.IsNullOrEmpty(VC.ToString(dtRowTemp["HumanReadableCartID"]))
                            || (!(VC.ToString(dtRowTemp["HumanReadableCartID"]) == "0")))
                        {
                            this.dgvPendingPickupCarts.Rows[rowCounter].Cells["HumanReadableCartID"].Value =
                                dtRowTemp["HumanReadableCartID"];
                        }
                        else
                        {
                            this.HaltTCIS(VC.ToString(dtRowTemp["HumanReadableCartID"]));
                            return;
                        }
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CartColor"].Value =
                            dtRowTemp["CartColor"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["GrossWt"].Value =
                            Convert.ToDecimal(dtRowTemp["GrossWt"]);
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["TareWt"].Value =
                            Convert.ToDecimal(dtRowTemp["TareWt"]);
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["NetWt"].Value =
                            Convert.ToDecimal(dtRowTemp["NetWt"]);
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerDivisionID"].Value =
                            dtRowTemp["CustomerDivisionID"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["DateTimeProcessed"].Value =
                            dtRowTemp["DateTimeProcessed"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["SeqSave"].Value =
                            dtRowTemp["Seq"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["MachineReadableCartID"].Value =
                            dtRowTemp["MachineReadableCartID"];
                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["IsCartManuallyEntered"].Value =
                            dtRowTemp["IsCartManuallyEntered"];

                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["HangerBarcode"].Value =
                            dtRowTemp["HangerBarcode"];

                        //string hangerBarcode = this.GetHangerBarcodeFromIncomingSoilTemp(dtRowTemp["IsCartManuallyEntered"]);
                      

                        count = count - 1;
                        rowCounter++;
                    }

                    // Set grid
                    this.SetPickupGrid();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        ///// <summary>
        ///// Added By: Ravi K        Date: 18th Sep 2013
        ///// Remarks : Fills the pending carts grid by fetching the cart 
        /////           data from the Temporary incoming soil table to complete the 
        /////           Pickup.
        ///// </summary>
        //private void FillPickupGridWithAutoSave()
        //{
        //    try
        //    {
        //        // Add columns to datagridview
        //        this.AddColumnsToDataGridView();

        //        // Get temp data for list if any
        //        List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
        //        objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

        //        int rowCounter = 0;

        //        if ((objTemp != null) && (objTemp.Count > 0))
        //        {
        //            //Declared the Temp Table in the Properties Region at the top of th Form to 
        //            //refer in the rest of the program on 19th Apr 2013
        //            dtTempNew = Classes.Common.ListToDataTable(objTemp);

        //            // Filter data for single customer
        //            DataView dvFilter = dtTempNew.DefaultView;

        //            dvFilter.RowFilter = "CustomerID = " + this.customerID;

        //            dtTempNew = dvFilter.ToTable();

        //            int count = dtTempNew.Rows.Count;

        //            // Fill data into grid.
        //            foreach (DataRow dtRowTemp in dtTempNew.Rows)
        //            {
        //                this.dgvPendingPickupCarts.Rows.Add();
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["chkSelectCart"].Value =
        //                    true;
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["Seq"].Value =
        //                    count;
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenTypeID"].Value =
        //                    dtRowTemp["LinenTypeID"];

        //                switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
        //                {
        //                    case 1:
        //                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
        //                            string.Empty;
        //                        //Convert.ToString(Enums.LinenTypeEnum.Regular);
        //                        break;

        //                    case 2:
        //                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
        //                            Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
        //                        break;

        //                    case 3:
        //                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
        //                            Convert.ToString(Enums.LinenTypeEnum.Inventory);
        //                        break;
        //                    //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
        //                    //confirmation to avoid Discards in the LinenType List.
        //                    //case 4:
        //                    //    this.dgvPending.Rows[rowCounter].Cells["LinenType"].Value =
        //                    //        Convert.ToString(Enums.LinenTypeEnum.Discards);
        //                    //    break;

        //                    default:
        //                        this.dgvPendingPickupCarts.Rows[rowCounter].Cells["LinenType"].Value =
        //                            string.Empty;
        //                        break;
        //                }

        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["Customer"].Value =
        //                    dtRowTemp["Customer"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerID"].Value =
        //                    dtRowTemp["CustomerID"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerDivision"].Value =
        //                    dtRowTemp["CustomerDivision"];
        //                //written the below condition by Ravi K on 11th OCT 2013 to validate the CartID 0 aspect and
        //                //avoid the occurrence.
        //                if (!String.IsNullOrEmpty(VC.ToString(dtRowTemp["HumanReadableCartID"]))
        //                    || (!(VC.ToString(dtRowTemp["HumanReadableCartID"]) == "0")))
        //                {
        //                    this.dgvPendingPickupCarts.Rows[rowCounter].Cells["HumanReadableCartID"].Value =
        //                        dtRowTemp["HumanReadableCartID"];
        //                }
        //                else
        //                {
        //                    this.HaltTCIS(VC.ToString(dtRowTemp["HumanReadableCartID"]));
        //                    return;
        //                }
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CartColor"].Value =
        //                    dtRowTemp["CartColor"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["GrossWt"].Value =
        //                    Convert.ToDecimal(dtRowTemp["GrossWt"]);
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["TareWt"].Value =
        //                    Convert.ToDecimal(dtRowTemp["TareWt"]);
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["NetWt"].Value =
        //                    Convert.ToDecimal(dtRowTemp["NetWt"]);
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["CustomerDivisionID"].Value =
        //                    dtRowTemp["CustomerDivisionID"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["DateTimeProcessed"].Value =
        //                    dtRowTemp["DateTimeProcessed"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["SeqSave"].Value =
        //                    dtRowTemp["Seq"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["MachineReadableCartID"].Value =
        //                    dtRowTemp["MachineReadableCartID"];
        //                this.dgvPendingPickupCarts.Rows[rowCounter].Cells["IsCartManuallyEntered"].Value =
        //                    dtRowTemp["IsCartManuallyEntered"];

        //                count = count - 1;
        //                rowCounter++;
        //            }

        //            // Set grid
        //            this.SetPickupGrid();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}


        /// <summary>
        /// Function does grid settings.
        /// Created By  : Ravi K.    Date : 18-Sep-2013
        /// Modified By :            Date :
        /// Mod Reason  :
        /// </summary>
        private void SetPickupGrid()
        {
            try
            {
                this.SetPickupDataGridViewColumnVisibility();
                this.SetPickupDataGridViewColumnDisplayIndex();
                this.SetPickupDataGridViewColumnWidth();
                this.SetPickupDataGridViewColumnTextAllignment();
                this.SetPickupDataGridViewCellBackgroundColor();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By : Ravi K        Date : 23rd Apr 2013
        /// Mod Reason  : Added the IncomingSoilNumber column to be visible false.
        /// </summary>
        private void SetPickupDataGridViewColumnVisibility()
        {
            try
            {
                if (this.dgvPendingPickupCarts.Rows.Count > 0)
                {
                    if (this.dgvPendingPickupCarts.Columns.Contains("Delete"))
                    {
                        this.dgvPendingPickupCarts.Columns["Delete"].Visible = false;
                    }
                    //this.dgvPendingPickupCarts.Columns["Delete"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["IncomingSoilNumber"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["SeqSave"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["LinenTypeID"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["CartColorVisual"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["CustomerDivisionID"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["CustomerID"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["IsCartManuallyEntered"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["MachineReadableCartID"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["Seq"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["Customer"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["CustomerDivision"].Visible = false;
                    this.dgvPendingPickupCarts.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
                    this.dgvPendingPickupCarts.Columns["LinenType"].HeaderText = "Type";
                    this.dgvPendingPickupCarts.Columns["CartColor"].HeaderText = "Cart Color";
                    this.dgvPendingPickupCarts.Columns["GrossWt"].HeaderText = "Gross Wt.";
                    this.dgvPendingPickupCarts.Columns["TareWt"].HeaderText = "Tare Wt.";
                    this.dgvPendingPickupCarts.Columns["NetWt"].HeaderText = "Net Wt.";
                    this.dgvPendingPickupCarts.Columns["DateTimeProcessed"].HeaderText = "Datetime Processed";
                    this.dgvPendingPickupCarts.Columns["Customer"].HeaderText = "Customer";
                    this.dgvPendingPickupCarts.Columns["CustomerDivision"].HeaderText = "Cost Center";
                }
                else
                {
                    this.dgvPendingPickupCarts.Columns["Delete"].Visible = false;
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
        private void SetPickupDataGridViewColumnDisplayIndex()
        {
            try
            {
                if (this.dgvPendingPickupCarts.Rows.Count > 0)
                {
                    this.dgvPendingPickupCarts.Columns["chkSelectCart"].DisplayIndex = 0;
                    this.dgvPendingPickupCarts.Columns["LinenType"].DisplayIndex = 1;
                    this.dgvPendingPickupCarts.Columns["Customer"].DisplayIndex = 2;
                    this.dgvPendingPickupCarts.Columns["CustomerDivision"].DisplayIndex = 3;
                    this.dgvPendingPickupCarts.Columns["HumanReadableCartID"].DisplayIndex = 4;
                    this.dgvPendingPickupCarts.Columns["CartColor"].DisplayIndex = 5;
                    this.dgvPendingPickupCarts.Columns["GrossWt"].DisplayIndex = 6;
                    this.dgvPendingPickupCarts.Columns["TareWt"].DisplayIndex = 7;
                    this.dgvPendingPickupCarts.Columns["NetWt"].DisplayIndex = 8;
                    this.dgvPendingPickupCarts.Columns["DateTimeProcessed"].DisplayIndex = 9;
                    if (this.dgvPendingPickupCarts.Columns.Contains("Delete"))
                    {
                        this.dgvPendingPickupCarts.Columns["Delete"].DisplayIndex = 10;
                    }
                    this.dgvPendingPickupCarts.Columns["CustomerDivisionID"].DisplayIndex = 11;
                    this.dgvPendingPickupCarts.Columns["CustomerID"].DisplayIndex = 12;
                    this.dgvPendingPickupCarts.Columns["IsCartManuallyEntered"].DisplayIndex = 13;
                    this.dgvPendingPickupCarts.Columns["Seq"].DisplayIndex = 14;

                    this.dgvPendingPickupCarts.Columns["GrossWt"].ValueType = typeof(Int32);
                    this.dgvPendingPickupCarts.Columns["GrossWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPendingPickupCarts.Columns["TareWt"].ValueType = typeof(Int32);
                    this.dgvPendingPickupCarts.Columns["TareWt"].DefaultCellStyle.Format = "#,#";
                    this.dgvPendingPickupCarts.Columns["NetWt"].ValueType = typeof(Int32);
                    this.dgvPendingPickupCarts.Columns["NetWt"].DefaultCellStyle.Format = "#,#";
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
        private void SetPickupDataGridViewColumnWidth()
        {
            try
            {
                if (this.dgvPendingPickupCarts.Rows.Count > 0)
                {
                    this.dgvPendingPickupCarts.Columns["LinenType"].Width =
                      ((this.dgvPending.Width * 12) / 100);
                    this.dgvPendingPickupCarts.Columns["Customer"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["CustomerDivision"].Width =
                      ((this.dgvPending.Width * 10) / 100);
                    this.dgvPendingPickupCarts.Columns["chkSelectCart"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["HumanReadableCartID"].Width =
                      ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["GrossWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["TareWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["NetWt"].Width =
                        ((this.dgvPending.Width * 9) / 100);
                    this.dgvPendingPickupCarts.Columns["CartColor"].Width =
                        ((this.dgvPending.Width * 15) / 100);
                    this.dgvPendingPickupCarts.Columns["DateTimeProcessed"].Width =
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
        private void SetPickupDataGridViewColumnTextAllignment()
        {
            try
            {
                if (this.dgvPendingPickupCarts.Rows.Count > 0)
                {
                    dgvPendingPickupCarts.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["GrossWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["GrossWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["TareWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["TareWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["NetWt"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["NetWt"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                    dgvPendingPickupCarts.Columns["CartColor"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                    dgvPendingPickupCarts.Columns["CartColor"].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleLeft;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SetPickupDataGridViewCellBackgroundColor()
        {
            foreach (DataGridViewRow row in this.dgvPendingPickupCarts.Rows)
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
        /// Function will validate form input and insert data into database
        /// after inserting data into database it wil restart application.
        /// Created By  : Ravi K     Date : 18-Sep-2013
        /// Mod Reason  : Added Report Printing and Email functionality
        /// Modified By : Ravi K        Date : 11th July 2013
        /// Mod Reason  : Commented the restart Confirmation after
        ///               finalizing the cart in Soil In Complete form
        /// Remarks     : Added this functionality to change the Seq. of SR
        ///               allowing the user to complete the Pickup in a single 
        ///               form opposed to multiple forms currently being displayed.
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

                //using (TextWriter tw = new StreamWriter(slogPath, true))
                //{
                //    tw.WriteLine(GetCurrentDateTimeAndUser() + "Pickup Number "+ txtISNumber.Text  );
                //    tw.WriteLine(GetCurrentDateTimeAndUser() + "*******Pickup completed******** ");
                //    tw.WriteLine();
                //    tw.WriteLine();
                //    tw.WriteLine();
                //    tw.WriteLine();
                //}


                Application.Restart();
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
            if (this.dgvPendingPickupCarts.Rows.Count > 0)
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
                if (this.dgvPendingPickupCarts.Rows.Count > 0)
                {
                    this.PerformInsert();

                    // After completeing soil in, delete records from temp table.
                    foreach (DataGridViewRow dgvRow in this.dgvPendingPickupCarts.Rows)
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
                                this.SetPickupValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoil = new BL.IncomingSoil();
                                objBLIncomingSoil.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);
                                //Added by Ravi K to insert the log entry when the user Clicks Pickup Completed 
                                //for a cart from the SR Screen.

                                //this.truckNumber = this.CboTruck.SelectedValue.ToString();
                                UpdateTruckNumberForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.truckNumber);




                                this.InsertEventRFIDThreadlog("Inserted Pickup to IncomingSoil Table Cart ID:" +
                                       this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                       + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                       "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);

                                foreach (DataRow dtRoomsRow in drRooms)
                                {

                                    //int OtherItemId = 0;
                                    //decimal otherItemWt = 0;
                                    //DataTable dtOther = BL.IncomingSoil.GetOtherItemForIncomingSoilTemp(this.customerID, Convert.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"])));
                                    //if (dtOther.Rows.Count > 0)
                                    //{
                                    //    OtherItemId = Convert.ToInt32(dtOther.Rows[0]["OtherItemId"].ToString());
                                    //    otherItemWt = Convert.ToDecimal(dtOther.Rows[0]["OtherItemWeight"].ToString());
                                    //}

                                    //BL.IncomingSoil.InsertOtherItemWeightForIncomingSoilNumber(this.IncomingSoilNumber, Convert.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"])), OtherItemId, otherItemWt);

                                    dgvPendingPickupCarts.Rows[rowCounter].Cells["IncomingSoilNumber"].Value
                                        = this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    VC.ToString(dtRoomsRow["LinenTypeID"])))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            Convert.ToInt32(VC.ToString(dtRoomsRow["LinenTypeID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(VC.ToString(dtRoomsRow["CustomerDivisionID"]));
                                    this.customerDivisionID =
                                        Convert.ToInt32(VC.ToString(dtRoomsRow["CustomerDivisionID"]));

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtRoomsRow["HumanReadableCartID"])))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                        //Added by Ravi K to Halt TCIS when the human readable cartID is zero
                                        //on 10th Oct 2013
                                        this.HaltTCIS(VC.ToString(dtRoomsRow["HumanReadableCartID"]));
                                        return;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtRoomsRow["MachineReadableCartID"])))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            VC.ToString(dtRoomsRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtRoomsRow["CartColor"])))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            VC.ToString(dtRoomsRow["CartColor"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRoomsRow["GrossWt"])))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(VC.ToString(dtRoomsRow["GrossWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRoomsRow["TareWt"])))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(VC.ToString(dtRoomsRow["TareWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtRoomsRow["NetWt"])))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(VC.ToString(dtRoomsRow["NetWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.NetWeight = 0;
                                    }

                                    this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(VC.ToString(dtRoomsRow["IsCartManuallyEntered"]))))
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered =
                                            Convert.ToBoolean(VC.ToString(dtRoomsRow["IsCartManuallyEntered"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(VC.ToString(dtRoomsRow["DateTimeProcessed"]))))
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = Convert.ToDateTime(dtRoomsRow["DateTimeProcessed"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = null;
                                    }
                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                                    UpdateSRTNumberInIncomingSoilDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToString(dtRoomsRow["SRTNumber"]), VC.ToString(dtRoomsRow["HumanReadableCartID"]));

                                    UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.objIncomingSoilDetail.HumanReadableCartID.ToString(), VC.ToString(dtRoomsRow["HangerBarcode"]));

                                    InsertHangerBars(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToInt32(dtRoomsRow["SRTNumber"]), this.objIncomingSoilDetail.HumanReadableCartID.ToString(), this.customerID);

                                    
                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtRoomsRow["MachineReadableCartID"])))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            VC.ToString(dtRoomsRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtRoomsRow["HumanReadableCartID"])))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                        this.HaltTCIS(VC.ToString(dtRoomsRow["HumanReadableCartID"]));
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.cboPickupTimeHrs.Text.Trim();
                                    //Written if condition by Ravi K on 25th Sep 2013
                                    //as most of the pickups are observed to be capturing
                                    //blank for the time mins resulting in error in Cart History Report.
                                    if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text))
                                    {
                                        objCartLocation.TimeMins = this.cboPickupTimeMins.Text.Trim();
                                    }
                                    else
                                    {
                                        objCartLocation.TimeMins = "00";
                                    }
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.IncomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                                    objCartLocation.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);

                                    BL.CartLocation.CartLocationInsert(objCartLocation,
                                        VC.ToString(Classes.Common.SplitString(
                                        VC.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                                    // Update current cart location
                                    Entities.Cart objCart = new Entities.Cart();
                                    BL.Cart.CartCurrentLocationUpdate(
                                        VC.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"])), 1, 0);


                                    //Hanger bar location update
                                   



                                    // Update OC delete flag
                                    BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                                        , this.customerDivisionID
                                        , VC.ToInt32(VC.ToString(dtRoomsRow["HumanReadableCartID"])), true);

                                    // Entry in event log
                                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                                        VC.ToString(dtRoomsRow["HumanReadableCartID"]), ""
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
                                this.SetPickupValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoilFAndB = new BL.IncomingSoil();
                                objBLIncomingSoilFAndB.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);

                                //UpdateTruckNumberForIncomingSoilNumber(this.objIncomingSoilHeader,this.CboTruck.SelectedValue.ToString());

                                foreach (DataRow dtFAndBRow in drFAndB)
                                {

                                    //int OtherItemId = 0;
                                    //decimal otherItemWt = 0;
                                    //DataTable dtOther = BL.IncomingSoil.GetOtherItemForIncomingSoilTemp(this.customerID, Convert.ToInt32(VC.ToString(dtFAndBRow["HumanReadableCartID"])));
                                    //if (dtOther.Rows.Count > 0)
                                    //{
                                    //    OtherItemId = Convert.ToInt32(dtOther.Rows[0]["OtherItemId"].ToString());
                                    //    otherItemWt = Convert.ToInt32(dtOther.Rows[0]["OtherItemWeight"].ToString());
                                    //}

                                    //BL.IncomingSoil.InsertOtherItemWeightForIncomingSoilNumber(this.IncomingSoilNumber, Convert.ToInt32(VC.ToString(dtFAndBRow["HumanReadableCartID"])), OtherItemId, otherItemWt);


                                    dgvPendingPickupCarts.Rows[rowCounter].Cells["IncomingSoilNumber"].Value =
                                        this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    VC.ToString(dtFAndBRow["LinenTypeID"])))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            VC.ToInt32(VC.ToString(dtFAndBRow["LinenTypeID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(VC.ToString(dtFAndBRow["CustomerDivisionID"]));
                                    this.customerDivisionID = Convert.ToInt32(VC.ToString(dtFAndBRow["CustomerDivisionID"]));

                                    if (!string.IsNullOrEmpty(
                                        Convert.ToString(VC.ToString(dtFAndBRow["HumanReadableCartID"]))))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(VC.ToString(dtFAndBRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtFAndBRow["MachineReadableCartID"])))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            VC.ToString(dtFAndBRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtFAndBRow["CartColor"])))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            VC.ToString(dtFAndBRow["CartColor"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtFAndBRow["GrossWt"])))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(VC.ToString(dtFAndBRow["GrossWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtFAndBRow["TareWt"])))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(VC.ToString(dtFAndBRow["TareWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtFAndBRow["NetWt"])))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(VC.ToString(dtFAndBRow["NetWt"]));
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
                                            Convert.ToBoolean(VC.ToString(dtFAndBRow["IsCartManuallyEntered"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(VC.ToString(dtFAndBRow["DateTimeProcessed"]))))
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = Convert.ToDateTime(dtFAndBRow["DateTimeProcessed"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = null;
                                    }
                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);

                                    UpdateSRTNumberInIncomingSoilDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToString(dtFAndBRow["SRTNumber"]), VC.ToString(dtFAndBRow["HumanReadableCartID"]));

                                    //UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.objIncomingSoilDetail.HumanReadableCartID.ToString(), VC.ToString(dtFAndBRow["HangerBarcode"]));

                                    //InsertHangerBars(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToInt32(dtFAndBRow["SRTNumber"]), this.objIncomingSoilDetail.HumanReadableCartID.ToString(), this.customerID);

                                    UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.objIncomingSoilDetail.HumanReadableCartID.ToString(), VC.ToString(dtFAndBRow["HangerBarcode"]));

                                    InsertHangerBars(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToInt32(dtFAndBRow["SRTNumber"]), this.objIncomingSoilDetail.HumanReadableCartID.ToString(), this.customerID);


                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtFAndBRow["MachineReadableCartID"])))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            VC.ToString(dtFAndBRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtFAndBRow["HumanReadableCartID"])))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(VC.ToString(dtFAndBRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                        this.HaltTCIS(VC.ToString(dtFAndBRow["HumanReadableCartID"]));
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.cboPickupTimeHrs.Text.Trim();

                                    //Written if condition by Ravi K on 25th Sep 2013
                                    //as most of the pickups are observed to be capturing
                                    //blank for the time mins resulting in error in Cart History Report.
                                    if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text))
                                    {
                                        objCartLocation.TimeMins = this.cboPickupTimeMins.Text.Trim();
                                    }
                                    else
                                    {
                                        objCartLocation.TimeMins = "00";
                                    }
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.incomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                                    objCartLocation.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);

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
                                this.SetPickupValues();
                                this.objIncomingSoilDetail = new Entities.IncomingSoilDetail();
                                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilNumber;

                                BL.IncomingSoil objBLIncomingSoilSpa = new BL.IncomingSoil();
                                objBLIncomingSoilSpa.IncomingSoilHeaderInsert(
                                    this.objIncomingSoilHeader, this.customerID, this.customerDivisionID);
                                //UpdateTruckNumberForIncomingSoilNumber(this.objIncomingSoilHeader, this.CboTruck.SelectedValue.ToString());

                                foreach (DataRow dtSpaRow in drSpa)
                                {

                                    //int OtherItemId = 0;
                                    //decimal otherItemWt = 0;
                                    //DataTable dtOther = BL.IncomingSoil.GetOtherItemForIncomingSoilTemp(this.customerID, Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"])));
                                    //if (dtOther.Rows.Count > 0)
                                    //{
                                    //    OtherItemId = Convert.ToInt32(dtOther.Rows[0]["OtherItemId"].ToString());
                                    //    otherItemWt = Convert.ToInt32(dtOther.Rows[0]["OtherItemWeight"].ToString());
                                    //}

                                    //BL.IncomingSoil.InsertOtherItemWeightForIncomingSoilNumber(this.IncomingSoilNumber, Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"])), OtherItemId, otherItemWt);



                                    dgvPendingPickupCarts.Rows[rowCounter].Cells["IncomingSoilNumber"].Value =
                                        this.IncomingSoilNumber;

                                    if (!string.IsNullOrEmpty(
                                    VC.ToString(dtSpaRow["LinenTypeID"])))
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID =
                                            Convert.ToInt32(VC.ToString(dtSpaRow["LinenTypeID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.LinenTypeID = 0;
                                    }

                                    this.objIncomingSoilDetail.CustomerDivisionID =
                                        Convert.ToInt32(VC.ToString(dtSpaRow["CustomerDivisionID"]));
                                    this.customerDivisionID = Convert.ToInt32(VC.ToString(dtSpaRow["CustomerDivisionID"]));

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["HumanReadableCartID"])))
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID =
                                            Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.HumanReadableCartID = 0;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["MachineReadableCartID"])))
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID =
                                            VC.ToString(dtSpaRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["CartColor"])))
                                    {
                                        this.objIncomingSoilDetail.CartColor =
                                            VC.ToString(dtSpaRow["CartColor"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.CartColor = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtSpaRow["GrossWt"])))
                                    {
                                        this.objIncomingSoilDetail.GrossWeight =
                                            Convert.ToDecimal(VC.ToString(dtSpaRow["GrossWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.GrossWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(VC.ToString(dtSpaRow["TareWt"])))
                                    {
                                        this.objIncomingSoilDetail.TareWeight =
                                            Convert.ToDecimal(VC.ToString(dtSpaRow["TareWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.TareWeight = 0;
                                    }

                                    if (!string.IsNullOrEmpty(Convert.ToString(dtSpaRow["NetWt"].ToString())))
                                    {
                                        this.objIncomingSoilDetail.NetWeight =
                                            Convert.ToDecimal(VC.ToString(dtSpaRow["NetWt"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.NetWeight = 0;
                                    }

                                    this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["IsCartManuallyEntered"])))
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered =
                                            Convert.ToBoolean(VC.ToString(dtSpaRow["IsCartManuallyEntered"]));
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.IsCartManualyEntered = false;
                                    }
                                    if (!string.IsNullOrEmpty(Convert.ToString(VC.ToString(dtSpaRow["DateTimeProcessed"]))))
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = Convert.ToDateTime(dtSpaRow["DateTimeProcessed"]);
                                    }
                                    else
                                    {
                                        this.objIncomingSoilDetail.DateTimeProcessed = null;
                                    }
                                    BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                                    objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                                        this.objIncomingSoilDetail, this.customerID, this.customerDivisionID);


                                    UpdateSRTNumberInIncomingSoilDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToString(dtSpaRow["SRTNumber"]), VC.ToString(dtSpaRow["MachineReadableCartID"]));

                                    //UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.objIncomingSoilDetail.HumanReadableCartID.ToString(), VC.ToString(dtSpaRow["HangerBarcode"]));

                                    //InsertHangerBars(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToInt32(dtSpaRow["SRTNumber"]), this.objIncomingSoilDetail.HumanReadableCartID.ToString(), this.customerID);

                                    UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(this.objIncomingSoilHeader.IncomingSoilNumber, this.objIncomingSoilDetail.HumanReadableCartID.ToString(), VC.ToString(dtSpaRow["HangerBarcode"]));

                                    InsertHangerBars(this.objIncomingSoilHeader.IncomingSoilNumber, VC.ToInt32(dtSpaRow["SRTNumber"]), this.objIncomingSoilDetail.HumanReadableCartID.ToString(), this.customerID);


                                    // Set values and Insert record into cart location
                                    Entities.CartLocation objCartLocation = new Entities.CartLocation();

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["MachineReadableCartID"])))
                                    {
                                        objCartLocation.MachineRedableCartID =
                                            VC.ToString(dtSpaRow["MachineReadableCartID"]);
                                    }
                                    else
                                    {
                                        objCartLocation.MachineRedableCartID = string.Empty;
                                    }

                                    if (!string.IsNullOrEmpty(
                                        VC.ToString(dtSpaRow["HumanReadableCartID"])))
                                    {
                                        objCartLocation.HumanRedableCartID =
                                            Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"]));
                                    }
                                    else
                                    {
                                        objCartLocation.HumanRedableCartID = 0;
                                        this.HaltTCIS(VC.ToString(dtSpaRow["HumanReadableCartID"]));
                                    }

                                    objCartLocation.Location = 1;
                                    objCartLocation.CustomerIDTo = this.customerID;
                                    //Changed by Ravi K on 03rd Sep 2013
                                    objCartLocation.Date = this.dtpPickupDate.Value;
                                    objCartLocation.TimeHrs = this.cboPickupTimeHrs.Text.Trim();

                                    //Written if condition by Ravi K on 25th Sep 2013
                                    //as most of the pickups are observed to be capturing
                                    //blank for the time mins resulting in error in Cart History Report.
                                    if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text))
                                    {
                                        objCartLocation.TimeMins = this.cboPickupTimeMins.Text.Trim();
                                    }
                                    else
                                    {
                                        objCartLocation.TimeMins = "00";
                                    }
                                    objCartLocation.TimeAmPm = null;

                                    objCartLocation.TransferID = this.incomingSoilNumber.Trim();
                                    objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                    objCartLocation.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                                    objCartLocation.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);

                                    BL.CartLocation.CartLocationInsert(objCartLocation,
                                        Convert.ToString(Classes.Common.SplitString(
                                        Convert.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                                    // Update current cart location
                                    Entities.Cart objCart = new Entities.Cart();
                                    BL.Cart.CartCurrentLocationUpdate(
                                        Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"])), 1, 0);

                                    // Update OC delete flag
                                    BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                                        , this.customerDivisionID
                                        , Convert.ToInt32(VC.ToString(dtSpaRow["HumanReadableCartID"])), true);

                                    // Entry in event log
                                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                                        VC.ToString(dtSpaRow["HumanReadableCartID"]), ""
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
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void InsertHangerBars(string incomingSoilNumber, int srtNumber, string cartId, int custId)
        {
            try
            {
                DataTable dtSelectedHB = BL.IncomingSoil.GetAllHangerBarForSRTNumber(srtNumber);

                foreach (DataRow dr in dtSelectedHB.Rows)
                {
                    string hangerBarcode = dr["HangerBarcode"].ToString();
                    int weight = Convert.ToInt32(dr["Weight"]);

                    InsertHangerLocation(hangerBarcode, cartId, custId);
                    InsertMappingRecord(incomingSoilNumber, cartId, custId, hangerBarcode, weight);
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void InsertHangerLocation(string hangerBarcode, string cartId, int custId)
        {
            try
            {
                int location = 2;
                DateTime date = dtpPickupDate.Value;
                string timeHrs = cboPickupTimeHrs.Text.Trim();
                string timeMins = string.IsNullOrEmpty(cboPickupTimeMins.Text) ? "00" : cboPickupTimeMins.Text.Trim();
                string transferId = IncomingSoilNumber.Trim();
                int userId = TenderCareInformationSystemForm.UserID;
                int weighmasterId = VC.ToInt32(cboWeighmaster.SelectedValue);
                int driverId = VC.ToInt32(cboDriver.SelectedValue);

                HangerLocationInsert(hangerBarcode, "", Convert.ToInt32(cartId), location, custId, date, timeHrs, timeMins, "",
                    transferId, userId, weighmasterId, driverId);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void InsertMappingRecord(string incomingSoilNumber, string cartId, int custId, string hangerBarcode, int weight)
        {
            ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try{
                using (SqlCommand cmd = new SqlCommand("InsertHangerBarInMappingTableWithIncomingSoilNumber", con))
                {
                  
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@incomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                        cmd.Parameters.Add("@humanreadablecartId", SqlDbType.VarChar).Value = cartId;
                        cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
                        cmd.Parameters.Add("@hangerbarcode", SqlDbType.VarChar).Value = hangerBarcode;
                        cmd.Parameters.Add("@hangerWeight", SqlDbType.VarChar).Value = weight;

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                       Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                }
            
        }

        private void HangerLocationInsert(string hangerBarcode, string machineRedableCartID, int cartId, int location, int custId,
            DateTime date, string timeHrs, string timeMins, string timeAmPm, string transferID, int userID, int weighmasterID, int driverID)
        {
             ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try{
                using (SqlCommand cmd = new SqlCommand("HangerLocationInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = machineRedableCartID;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = 0;
                    cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = date;
                    cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = Convert.ToInt32(timeHrs);
                    cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = timeMins;
                    cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = timeAmPm;
                    cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = "Incoming Soil";
                    cmd.Parameters.Add("@TransferID", SqlDbType.VarChar).Value = transferID;
                    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userID;
                    cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = weighmasterID;
                    cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = driverID;
                    cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }  
            }
                
        
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
            
        }

       // private void InsertHangerBarInMappingTableWithIncomingSoilNumber(string incomingsoilnumber, int srtNumber, string cartId, int custId)
       // {
       //     try
       //     {

       //         DataTable dtSelectedHB = BL.IncomingSoil.GetAllHangerBarForSRTNumber(srtNumber);

       //         foreach (DataRow dr in dtSelectedHB.Rows)
       //         {
       //             string hangerBarcode = dr["HangerBarcode"].ToString();
       //             int weight = Convert.ToInt32(dr["Weight"].ToString());
       //             string MachineRedableCartID = "";
       //             //cartId
       //             int location = 2;
       //             int CustomerIDTo = custId;
       //             DateTime date = this.dtpPickupDate.Value;
       //             string TimeHrs = this.cboPickupTimeHrs.Text.Trim();
       //             string TimeMins = string.Empty;
       //             if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text))
       //             {
       //                 TimeMins = this.cboPickupTimeMins.Text.Trim();
       //             }
       //             else
       //             {
       //                 TimeMins = "00";
       //             }

       //             string TimeAmPm = null;

       //             string TransferID = this.IncomingSoilNumber.Trim();
       //             int UserID = TenderCareInformationSystemForm.UserID;
       //             int WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
       //             int DriverID = VC.ToInt32(this.cboDriver.SelectedValue);


       //             HangerLocationInsert(hangerBarcode, MachineRedableCartID, Convert.ToInt32(cartId), location, CustomerIDTo, date, timeHrs, TimeMins, TimeAmPm,
       //                 TransferID, UserID, WeighmasterID, DriverID);

       //             //BL.Cart.HangerCurrentLocationUpdate(this.txtHangerBarcodeValue.Text.Trim(), 1, 0);


       //             ConnectionString objCon = new ConnectionString();
       //             SqlConnection con = new SqlConnection(objCon.GetConnectionString());

       //             using (SqlCommand cmd = new SqlCommand("InsertHangerBarInMappingTableWithIncomingSoilNumber", con))
       //             {
       //                 cmd.CommandType = CommandType.StoredProcedure;
       //                 cmd.Parameters.Add("@incomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
       //                 cmd.Parameters.Add("@humanreadablecartId", SqlDbType.VarChar).Value = cartId;
       //                 cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;
       //                 cmd.Parameters.Add("@hangerbarcode", SqlDbType.VarChar).Value = hangerBarcode;
       //                 cmd.Parameters.Add("@hangerWeight", SqlDbType.VarChar).Value = weight;
       //                 con.Open();
       //                 cmd.ExecuteNonQuery();
       //                 con.Close();

       //             }
       //         }
       //     }


       //     catch (Exception ex)
       //     {

       //         Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
       //     }
       // }


       //private void HangerLocationInsert(string hangerBarcode,string MachineRedableCartID,int cartId,int location,int CustomerIDTo,DateTime date,
       //     int timeHrs,string TimeMins,string TimeAmPm,string  TransferID,int UserID,int WeighmasterID,int DriverID)
       // {
       //     try
       //     {
       //         ConnectionString objCon = new ConnectionString();
       //         SqlConnection con = new SqlConnection(objCon.GetConnectionString());

       //         using (SqlCommand cmd = new SqlCommand("HangerLocationInsert", con))
       //         {
       //             cmd.CommandType = CommandType.StoredProcedure;
       //             cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = MachineRedableCartID;
       //             cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = cartId;
       //             cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = 2;
       //             cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = CustomerIDTo;
       //             cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = 0;
       //             cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = date;
       //             cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = Convert.ToInt32(timeHrs);
       //             cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = TimeMins;
       //             cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = "";
       //             cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = "Incoming Soil";
       //             cmd.Parameters.Add("@TransferID", SqlDbType.VarChar).Value = TransferID;
       //             cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID;
       //             cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = WeighmasterID;
       //             cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = DriverID;
       //             cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;
       //             con.Open();
       //             cmd.ExecuteNonQuery();
       //             con.Close();
       //         }
       //     }
       //     catch (Exception ex)
       //     {
       //         Classes.Common.DisplayError(ex);
       //     }
       // }

        private void UpdateSRTNumberInIncomingSoilDetailForIncomingSoilNumber(string incomingSoilNumber, string SRTNumber,string cartId)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateSRTNumberInIncomingSoilDetailForIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = SRTNumber;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void UpdateTruckNumberForIncomingSoilNumber(string incomingSoilNumber, string truckNumber)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateTruckNumberForIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    cmd.Parameters.Add("@TruckNumber", SqlDbType.VarChar).Value = truckNumber;
                    con.Open();
                    cmd.ExecuteNonQuery();                   
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void UpdateHangerBarIdForIncomingSoilNumber(string incomingSoilNumber, string hangerId, string hangerBarcode)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateHangerBarIdForIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    cmd.Parameters.Add("@HangerId", SqlDbType.VarChar).Value = hangerId;
                    cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }



        private void UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber(string incomingSoilNumber, string humanreadableCartID, string hangerBarcode)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateHangerBarIdInHangerBarDetailForIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    cmd.Parameters.Add("@HumanReadableCartId", SqlDbType.VarChar).Value = humanreadableCartID;
                    cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void UpdateHangerBarIdIncomingSoilTemp(string srtNumber, string hangerId, string humanreadableCartID, int customerId)
        {
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateHangerBarIdIncomingSoilTemp", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = srtNumber;
                    cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerId;
                    cmd.Parameters.Add("@HumanReadableCartID", SqlDbType.VarChar).Value = humanreadableCartID;
                    cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SaveHangerBarEntries(string incoingSoilNumber, string cartId,  int customerId, string hangerbarcode, int weight)
        {//incomingSoilCCTNumber.ToString(), this.txtCartID.Text.Trim(), this.customerID,dr["HangerBarcode"].ToString(),dr["Weight"].ToString()
            try
            {
                //DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("InsertHangerBarIncomingSoilMappingTemp", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@incomingSoilNumber", SqlDbType.VarChar).Value = incoingSoilNumber;
                    cmd.Parameters.Add("@humanreadablecartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@hangerbarcode", SqlDbType.VarChar).Value = hangerbarcode;
                    cmd.Parameters.Add("@hangerWeight", SqlDbType.VarChar).Value = weight;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = customerId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        //private void UpdateOtherItemForIncomingSoilNumber(int  custid, int cartId, int OthertypeId ,decimal grossweight)
        //{
        //    try
        //    {
        //        //DataTable dt = new DataTable();

        //        ConnectionString objCon = new ConnectionString();
        //        SqlConnection con = new SqlConnection(objCon.GetConnectionString());

        //        using (SqlCommand cmd = new SqlCommand("UpdateOtherItemForIncomingSoilNumber", con))
        //        {
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custid;
        //            cmd.Parameters.Add("@OtherTypeId", SqlDbType.VarChar).Value = OthertypeId;
        //            cmd.Parameters.Add("@GrossWeight", SqlDbType.VarChar).Value = grossweight;
        //            cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartId;
        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //            con.Close();

        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}


        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 16-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetPickupValues()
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
                if (VC.ToInt32(this.cboWeighmaster.SelectedValue) > 0)
                {
                    this.objIncomingSoilHeader.WeighmasterID =
                        VC.ToInt32(this.cboWeighmaster.SelectedValue);
                }
                else
                {
                    this.objIncomingSoilHeader.WeighmasterID =
                        TenderCareInformationSystemForm.UserID;
                }

                if (VC.ToInt32(this.cboDriver.SelectedValue) > 0)
                {
                    this.objIncomingSoilHeader.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                }
                else
                {
                    this.objIncomingSoilHeader.DriverID =
                        TenderCareInformationSystemForm.UserID;
                }
                if (VC.ToInt32(this.CboTruck.SelectedIndex) > 0)
                {
                    this.truckNumber = this.CboTruck.SelectedItem.ToString() ;
                }
                else
                {
                    this.truckNumber =
                        "0";
                }


                this.objIncomingSoilHeader.DateTimeProcessed = DateTime.Now;
                this.objIncomingSoilHeader.PickupDateTime = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString());

                this.pickupDate = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString());

                if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs =
                        this.cboPickupTimeHrs.Text.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeHrs = "1";
                }
                if (!string.IsNullOrEmpty(this.cboPickupTimeMins.Text.Trim()))
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins =
                        this.cboPickupTimeMins.Text.Trim();
                }
                else
                {
                    this.objIncomingSoilHeader.PickupDateTimeMins = "1";
                }
                //Changed  by Ravi K on 3rd Sep 2013
                this.objIncomingSoilHeader.PickupDateTimeAmPm = " ";
                this.objIncomingSoilHeader.CartsLeftBehind =
                    Convert.ToInt32(this.txtCartsLeftBehind.Text.Trim());
                //Added by Ravi K on 31st Oct 2013 to assign the CCTNumber to the 
                //IncomingSoil Header.
                if (string.IsNullOrEmpty(this.CCTNumber))
                {
                    this.objIncomingSoilHeader.SRTNumber = BL.IncomingSoil.GetMaxISCCTNumber();
                }
                else
                {
                    this.objIncomingSoilHeader.SRTNumber = int.Parse(this.CCTNumber);
                }
                //added by Umesh on 11/07/2022 for storing the plant location

                this.objIncomingSoilHeader.PlantId = _plantId;

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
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
        /// Created By: Ravi K      Date: 09th Mar 2013
        /// Remarks: to display the DivisionId in the Incoming Soil Report Form
        ///          When there are multiple divisions for a Customer.
        /// Created By: Ravi K      Date: 25th Apr 2013
        /// Remarks: To generate the Report from the Incoming Soil Display Form to print to the 
        ///          ReportViewer and then print thru the printer
        /// </summary>
        public void OpenISReportForm()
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


                    //string color = dtIncomingSoil.Rows[incomingSoilRowCount]["Color"].ToString();
                    //string colorvisual = string.Empty;
                    //if (color == "")
                    //{
                    //    colorvisual = "Black";
                    //    dtIncomingSoil.Rows[incomingSoilRowCount]["Color"] = "White";
                    //    dtIncomingSoil.Rows[incomingSoilRowCount]["MachineReadableCartId"] = "#FFFFFF";
                    //}
                    //else
                    //{
                    //    colorvisual = getColorVisual(color);
                    //    var colorValues = colorvisual.Split(',');
                    //    Color myColor = Color.FromArgb(Convert.ToInt32(colorValues[0].ToString()), Convert.ToInt32(colorValues[1].ToString()), Convert.ToInt32(colorValues[2].ToString()));
                    //    string hex = myColor.R.ToString("X2") + myColor.G.ToString("X2") + myColor.B.ToString("X2");
                    //    dtIncomingSoil.Rows[incomingSoilRowCount]["MachineReadableCartId"] = "#" + hex;
                    //} 

                    dtIncomingSoil.AcceptChanges();

                    if (!string.IsNullOrEmpty(dtIncomingSoil.Rows[incomingSoilRowCount]["DeliverToName"].ToString()))
                    {
                        this.customerName = dtIncomingSoil.Rows[incomingSoilRowCount]["DeliverToName"].ToString();
                    }
                    else
                    {
                        this.customerName = "";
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



        internal static string GetHangerBarcodeFromIncomingSoilTemp(string srtNumber, int customerId, int humanreadableCartId)
        {
            DataTable dt = new DataTable();
            string HangerBarcode = string.Empty;
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetHangerBarcodeFromIncomingSoilTemp", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = srtNumber;
                    cmd.Parameters.Add("@customerId", SqlDbType.VarChar).Value = customerId;
                    cmd.Parameters.Add("@HumanReadableCartId", SqlDbType.VarChar).Value = humanreadableCartId;
                    //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    HangerBarcode = dt.Rows[0]["HangerBarcode"].ToString();
                }
                else
                {
                    HangerBarcode = "";
                }


                return HangerBarcode;
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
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
                    this.cboPickupTimeHrs.Text = VC.ToString(Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString()));
                    this.IncomingSoilNumber = dtRooms.Rows[0]["IncomingsoilNumber"].ToString();

                    //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form

                    if (Operation != OperationEnum.Print)
                    {
                        //this.pickupDate = this.pickupDate;
                    }
                    else
                    {
                        this.pickupDate = Convert.ToDateTime(dtRooms.Rows[0]["PickupDate"].ToString());
                    }   


                    if (dtRooms.Rows[0]["PickupTime"].ToString().Length == 4)
                    {
                        this.pickupTime = "0" + Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString());
                    }
                    else
                    {
                        this.pickupTime = Common.ConvertHours(dtRooms.Rows[0]["PickupTime"].ToString());
                    }

                    //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######
                    if (this.IncomingSoilNumber.Contains(" "))
                    {
                        this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                    }

                    objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                    objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                    this.DivisionName + " " + this.pickupTime
                                    + " " + this.pickupDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                    objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;

                    objReportViewerForm.CustomerID = this.customerID;
                    objReportViewerForm.DivisionID = this.customerDivisionID;
                    objReportViewerForm.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                    objReportViewerForm.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                    objReportViewerForm.CustomerName = this.customerName;
                    objReportViewerForm.PickUpDate = this.pickupDate;
                    objReportViewerForm.PickUpTime = this.pickupTime;
                    objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtRooms.Rows[0]["PickupDateTime"].ToString());
                    objReportViewerForm.LoadedCarts = loadedCount;
                    objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                    //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                    objReportViewerForm.Show();
                    objReportViewerForm.Hide();
                    objReportViewerForm.createPDFandSendEmail();
                    objReportViewerForm.Close();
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
                    this.pickupTime = Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                    this.IncomingSoilNumber = dtFAndB.Rows[0]["IncomingsoilNumber"].ToString();

                    //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form

                    if (Operation != OperationEnum.Print)
                    {
                        //this.pickupDate = this.pickupDate;
                    }
                    else
                    {
                        this.pickupDate = Convert.ToDateTime(dtFAndB.Rows[0]["PickupDate"].ToString());
                    }

                    if (dtFAndB.Rows[0]["PickupTime"].ToString().Length == 4)
                    {
                        this.pickupTime = "0" + Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                    }
                    else
                    {
                        this.pickupTime = Common.ConvertHours(dtFAndB.Rows[0]["PickupTime"].ToString());
                    }

                    //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######
                    if (this.IncomingSoilNumber.Contains(" "))
                    {
                        this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                    }
                    objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                    objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                    this.DivisionName + " " + this.pickupTime
                                    + " " + this.pickupDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                    objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                    objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;
                    objReportViewerForm.CustomerID = this.customerID;
                    objReportViewerForm.DivisionID = this.customerDivisionID;
                    objReportViewerForm.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                    objReportViewerForm.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                    objReportViewerForm.CustomerName = this.customerName;
                    objReportViewerForm.PickUpDate = this.pickupDate;
                    objReportViewerForm.PickUpTime = this.pickupTime;
                    objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtFAndB.Rows[0]["PickupDateTime"].ToString());
                    objReportViewerForm.LoadedCarts = loadedCount;
                    objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                    //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                    objReportViewerForm.Show();
                    objReportViewerForm.Hide();
                    objReportViewerForm.createPDFandSendEmail();
                    objReportViewerForm.Close();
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
                        this.pickupTime = "0" + Common.ConvertHours(dtSpa.Rows[0]["PickupTime"].ToString());
                    }
                    else
                    {
                        this.pickupTime = Common.ConvertHours(dtSpa.Rows[0]["PickupTime"].ToString());
                    }

                    this.IncomingSoilNumber = dtSpa.Rows[0]["IncomingsoilNumber"].ToString();

                    //Added by Ravi K on 24th Apr to Print the Report Directly from the Incoming Soil Dispaly Form

                    if (Operation != OperationEnum.Print)
                    {
                        //this.pickupDate = this.pickupDate;
                    }
                    else
                    {
                        this.pickupDate = Convert.ToDateTime(dtSpa.Rows[0]["PickupDate"].ToString());
                    }

                    //Added by Ravi K on 24th Apr
                    //To Remove space in the Incoming Soil Number between PU, Hypen and Number. Ex: Initial: PU - ######

                    if (this.IncomingSoilNumber.Contains(" "))
                    {
                        this.IncomingSoilNumber = this.IncomingSoilNumber.Replace(" ", "");
                    }
                    objReportViewerForm.ReportName = ReportNameEnum.ISPickupRecord;
                    objReportViewerForm.Text = objReportViewerForm.Text = this.customerName + " " + loadedCount + "-" +
                                    this.DivisionName + " " + this.pickupTime
                                    + " " + this.pickupDate.ToString("MM/dd") + " " + this.IncomingSoilNumber;
                    objReportViewerForm.IncomingSoilNumber = this.IncomingSoilNumber;
                    objReportViewerForm.CustomerID = this.customerID;
                    objReportViewerForm.DivisionID = this.customerDivisionID;
                    objReportViewerForm.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                    objReportViewerForm.DriverID = VC.ToInt32(this.cboDriver.SelectedValue);
                    objReportViewerForm.CustomerName = this.customerName;
                    objReportViewerForm.PickUpDate = this.pickupDate;
                    objReportViewerForm.PickUpTime = this.pickupTime;
                    objReportViewerForm.PickUpDateTime = Convert.ToDateTime(dtSpa.Rows[0]["PickupDateTime"].ToString());
                    objReportViewerForm.LoadedCarts = loadedCount;
                    objReportViewerForm.ReportParameters = this.GetReportParameters(loadedCount);
                    //Commented by Ravi K on 17th Jun 2013 as per the discussion with Richard
                    objReportViewerForm.Show();
                    objReportViewerForm.Hide();
                    objReportViewerForm.createPDFandSendEmail();
                    objReportViewerForm.Close();
                }
            }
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
            this.objPickupReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            if (!string.IsNullOrEmpty(this.IncomingSoilNumber))
            {
                this.objPickupReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "IncomingSoilNumber", VC.ToString(this.IncomingSoilNumber)));
            }
            else
            {
                this.objPickupReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "IncomingSoilNumber", " "));
            }

            objPickupReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "LoadedCount", loadedCount.ToString()));
            // Return report parametes list
            return this.objPickupReportParameterList;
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
        /// Written By: Ravi K      Date: 21st Apr 2013
        /// Remarks: to Fetch the Incoming Soil Numbers
        ///          for retrieving data for the respective incomign Soil Numbers.
        /// </summary>
        /// <returns></returns>
        private string GetIncomingSoilNumbers()
        {
            string incomingSoilIds = string.Empty;

            foreach (DataGridViewRow dgvRow in this.dgvPendingPickupCarts.Rows)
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
        /// Function will add columns to datagridview when form loads
        /// Created By  : Suvarna S.    Date : 16-Apr-2012
        /// Modified By : Ravi K        Date : 23rd Apr 2013
        /// Mod Reason  : Added the IncomingSoilNumber column.
        /// </summary>
        private void AddColumnsToDataGridView()
        {
            this.dgvPendingPickupCarts.Columns.Add("Seq", "Seq");
            this.dgvPendingPickupCarts.Columns.Add("IncomingSoilNumber", "IncomingSoilNumber");
            this.dgvPendingPickupCarts.Columns.Add("LinenTypeID", "TypeID");
            this.dgvPendingPickupCarts.Columns.Add("LinenType", "Type");
            this.dgvPendingPickupCarts.Columns.Add("Customer", "Customer");
            this.dgvPendingPickupCarts.Columns.Add("CustomerID", "CustomerID");
            this.dgvPendingPickupCarts.Columns.Add("CustomerDivision", "CustomerDivision");
            this.dgvPendingPickupCarts.Columns.Add("HumanReadableCartID", "HumanReadableCartID");
            this.dgvPendingPickupCarts.Columns.Add("CartColor", "CartColor");
            this.dgvPendingPickupCarts.Columns.Add("CartColorVisual", "CartColorVisual");
            this.dgvPendingPickupCarts.Columns.Add("GrossWt", "GrossWt");
            this.dgvPendingPickupCarts.Columns.Add("TareWt", "TareWt");
            this.dgvPendingPickupCarts.Columns.Add("NetWt", "NetWt");
            this.dgvPendingPickupCarts.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
            this.dgvPendingPickupCarts.Columns.Add("DateTimeProcessed", "DateTimeProcessed");
            this.dgvPendingPickupCarts.Columns.Add("SeqSave", "SeqSave");
            this.dgvPendingPickupCarts.Columns.Add("IsCartManuallyEntered", "IsCartManuallyEntered");
            this.dgvPendingPickupCarts.Columns.Add("MachineReadableCartID", "MachineReadableCartID");

            this.dgvPendingPickupCarts.Columns.Add("HangerBarcode", "HangerBarcode");

        }

        private void OnCloseClick()
        {
            try
            {
                this.isOpened = false;

                this.CancelRFIDThread();
                this.CancelScaleWtThread();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private List<Entities.Cart> IsMaintenanceHold()
        {
            //return isMaintenanceHold;
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = BL.Cart.CartSelectSingle(Convert.ToInt32(this.txtCartID.Text.Trim()));
            return objCart;
        }

        #endregion Functions

        #region Events

        #region BackgroundWorkerEvents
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

                    //this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        int messageCounter = 0;

        void bwReadRFID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Written By Ravi K on 09th aug 2013 to validate the Port Configured
                //flag to avoid the comm. failure with the Serial Port.
                if (this.isPortConfigured)
                {

                    do
                    {
                        if (!this.isFirstCart)
                        {
                            System.Threading.Thread.Sleep(150);

                            {

                                if (!this.isReadingWeight)
                                {
                                    this.grossWeight = this.GetScaleWeight();
                                }
                            }

                            if ((string.IsNullOrEmpty(this.grossWeight))
                                || (Convert.ToInt32(this.grossWeight) == 0))
                            {

                                if (!this.readingRFID)
                                {
                                    this.ReadRFID();
                                }
                            }
                            else
                            {

                                if (Convert.ToInt32(this.grossWeight) < 25)
                                {
                                    this.isTheScaleZero = true;

                                    if ((this.messageCounter == 0) && (Convert.ToInt32(this.grossWeight) != 0))
                                    {
                                        MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
                                        this.messageCounter++;
                                    }
                                    break;
                                }
                            }
                        }
                        else
                        {
                            if (!this.readingRFID)
                            {
                                this.ReadRFID();
                            }
                        }

                    } while
                        ((this.isOpened)
                        && (string.IsNullOrEmpty(this.rfidData))
                        && (!this.readingRFID)
                        && (!this.isWeightEnteredManually)
                        && (this.btnPause.Text == "II &Pause"));

                    this.isFirstCart = false;
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Modified By: Ravi K     Date: 13th Jun 2013
        /// Remarks: Commented the functionality implemented on 
        ///          11th Jun 2013 , as a concern was raised that 
        ///          the user is required to press Next Cart Button Manually.
        /// Modified By : Ravi K        Date : 11th Jul 2013
        /// Remarks     : Changed the condition of - 10lbs to -13lbs as per the skype conv.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (this.isReadingWeight)
            {
                this.grossWeight = this.GetScaleWeight();
            }

            if ((!string.IsNullOrEmpty(this.grossWeight))
                && (Convert.ToInt32(this.grossWeight) != 0))
            {
                //Temporarily commented by Ravi K on 13th June 2013 as there was concern stating
                //the Program must proceed automatically to the next cart after finishing the process 
                //of current cart.
                //Added by Ravi K on 11th Jun 2013 for validating the Cart Weights and
                //allow the cart to shift to rt.side grid only after Empty is clicked.
                //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                if ((VC.ToInt32(this.grossWeight) <= (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                || (VC.ToInt32(this.grossWeight) <= (VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13)))
                {
                    //Added by Ravi K on 27th Jun 2013 to avoid the processing of the Cart before the
                    //user clicks on Empty/Not Empty in the confirmation q message box.
                    if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                    {
                        #region start27thJun2013
                        //Added by Ravi K on 15th Jun 2013 for validating the carts gross wt.
                        //is less than tarewt - 10 
                        //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                        if (VC.ToInt32(this.grossWeight) > (VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                        {
                            this.btnNextCart.Focus();

                            this.btnNextCart_Click(sender, e);
                        }
                        else
                        {
                            this.btnNextCart.Focus();

                            this.btnNextCart_Click(sender, e);
                        }
                        #endregion end27thJun2013
                    }
                    else if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (this.drWeightValidationResult == DialogResult.None))
                    {
                        this.PerformInsertIfGrossWtIsGreaterOrLesserThanTareWtByTenLbs();
                    }
                    else if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (this.drWeightValidationResult == DialogResult.OK))
                    {
                        this.PerformInsertIfGrossWtIsGreaterOrLesserThanTareWtByTenLbs();
                        this.btnNextCart.Focus();

                        this.btnNextCart_Click(sender, e);
                    }

                }
                //Added By Ravi K on 14th Jun 2013 as the functionality expected 
                //to be performed is to be processign the next cart when the gross weighnt > than tare wt.
                //Changed the if condition to else if as there is a chance for cart being processed before it 
                //actually confirmed as empty or not by Ravi K opn 27th Jun 2013
                else if (VC.ToInt32(this.grossWeight) > VC.ToInt32(this.lblTareNumber.Text.Trim()))
                {
                    this.btnNextCart.Focus();

                    this.btnNextCart_Click(sender, e);
                }
            }

            this.RunRFIDThread();
        }

        bool isTheScaleZero = false;

        void bwReadScaleWt_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Written By Ravi K on 09th aug 2013 to validate the Port Configured
                //flag to avoid the comm. failure with the Serial Port.
                if (isPortConfigured)
                {
                    do
                    {
                        if (!this.isWeightEnteredManually)
                        {
                            if (!this.isReadingWeight)
                            {
                                this.grossWeight = this.GetScaleWeight();
                            }

                            if ((this.grossWeight == "0") && (this.isTheScaleZero))
                            {
                                this.isTheScaleZero = false;
                                break;
                            }
                        }

                    } while
                        ((this.isOpened)
                        && ((Convert.ToInt32(this.grossWeight) < 25)
                        || (string.IsNullOrEmpty(this.grossWeight))));
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion BackgroundWorkerEvents

        #region GridEvents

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
                    else if (e.ColumnIndex == 20)
                    {
                        this.OpenHangerBarSelectionList();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OpenHangerBarSelectionList()
        {
            int SrtNumber = Convert.ToInt32(this.dgvPending.SelectedRows[0].Cells["CCTNumber"].Value);
            DataTable dtViewSelectedHB = BL.IncomingSoil.GetAllHangerBarForSRTNumber(SrtNumber);

            if (this.dgvPending.SelectedRows[0].Cells["HangerBarcode"].Value.ToString() == "View")
            {
                HangerBarSelectForm objForm = new HangerBarSelectForm(dtViewSelectedHB, OperationEnum.View);
                objForm.ShowDialog();
            }
            //string macID = Convert.ToString(
            //    this.dgvPending.SelectedRows[0].Cells["MachineReadableCartID"].Value);

        }

        #endregion GridEvents

        #region FormEvents

        private void SoilInProcessCartsForm_Load(object sender, EventArgs e)
        {
            try
            {
                //Yogesh Gugale 6-June-2019 To store the lpg file path
                sLogFilePath = Log.CheckedAndCreateLogFile();
                //sHangerBarLogFilePath = Log.CheckedAndCreateSoilReceivingHangerBarLogFile();

                this.OnFormLoad(sender, e);

                


                this.OnCancelClick();

                if (this.customerID == 0)
                {
                    this.txtCartID.Enabled = false;
                    //this.txtHangerBarcodeValue.Enabled = false;
                    this.txtBarCode.Enabled = false;
                }

                //Added by Umesh for creating the customer wise folders every month

                this.CreateCustomerwiseFolders();

                //disabling the buttons on form load in codition of mandatory fields
                this.isMandatoryFiledsFilled();


                //if (OtherItemsDetail != null)
                //{
                //    OtherItemsDetail.Columns.Add("OtherItemTypeId");
                //    OtherItemsDetail.Columns.Add("GrossWeight");
                //    OtherItemsDetail.Columns.Add("CustID");
                //    OtherItemsDetail.Columns.Add("CartID");

                //}
                //else
                //{
                //    OtherItemsDetail = new DataTable();
                //    OtherItemsDetail.Columns.Add("OtherItemTypeId");
                //    OtherItemsDetail.Columns.Add("GrossWeight");
                //    OtherItemsDetail.Columns.Add("CustID");
                //    OtherItemsDetail.Columns.Add("CartID");
                //}

                string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs");
                }
                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs\\SoilReceiving_Data_" + TenderCareInformationSystemForm.UserName + "_" + CurrDate + ".txt";

                sHangerBarLogFilePath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs\\SoilReceiving_HangerBar"+"_" + CurrDate + ".txt";
                //sLogFilePath = Log.CheckedAndCreateLogFile();
                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine();

                    if (this.Operation == OperationEnum.Edit)
                    {
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Soil Receiving program opened for Item Edited (SR) +++++++++++++++++++++++++++++++++++++");
                    }
                    else
                        tw.WriteLine(GetCurrentDateTimeAndUser() + "Soil Receiving program opened +++++++++++++++++++++++++++++++++++++++++++++++++++++");
                }


            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private string GetCurrentDateTimeAndUser()
        {
            return DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " User: " + TenderCareInformationSystemForm.UserName + "  ";
        }

        private void CreateCustomerwiseFolders(){
            try 
	        {	        
	        	int daysInMonth = DateTime.DaysInMonth(year: DateTime.Now.Year, month: DateTime.Now.Month);
                DateTime lastDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, daysInMonth-1);

               if(lastDayOfMonth < DateTime.Now){

                    List<Customer> objCustomer = new List<Customer>();

                    objCustomer = BL.Customer.CustomerListSelect(1);

                    // Get Datatable
                    DataTable dtCustomer = Classes.Common.ListToDataTable(objCustomer);
                    foreach (DataRow dtRow in dtCustomer.Rows)
                    {
                        string customerName = dtRow["DeliverToName"].ToString();
                        string customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRow["ID"].ToString()));
                        this.CreateCustomerWiseFolders(customerName, customerCode);
                    }
                }
	        }
	        catch (Exception ex)
	        {
                Console.WriteLine(ex.Message);
	        }
        }

        private void CreateCustomerWiseFolders(string customerName, string customerCode)
        {
            try
            {
                string filePath = string.Empty;
                //filePath ="D:\\TCIS Major\\Customers\\"+ customerName;
                //string basePath = "D:\\TCIS Major\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                //string basePath = "E:\\Tender-Care\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string driveLetter = Path.GetPathRoot(appDirectory);
                //string basePath = "D:\\TCIS Major\\TCIS Reports\\CustomerWise";

                string basePath = appDirectory + ConfigurationManager.AppSettings["TCISReportFolderPath"].ToString();
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                this.CreateIfMissing(basePath + "\\" + MonthYear);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName);
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Deliveries");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Pick-ups");
                //this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Reports \\"+"Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports" + "\\" + "Cart Tracking");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - All Cost Centers");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Rooms");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - F&B");
                this.CreateIfMissing(basePath + "\\" + MonthYear + "\\All Customers - Spa");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Cart Tracking (CTR)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Clean Shipping (DM)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Misc");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Receiving (PU)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Clean Correlation (SCC)");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void CreateIfMissing(string path)
        {
            System.IO.Directory.CreateDirectory(path);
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

        private void SoilInProcessCartsForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion FormEvents

        #region ButtonEvents

        private void btnScale_Click(object sender, EventArgs e)
        {
            try
            {
                //written by Ravi K on 09th Aug 2013 to stop the RFID Thread which was assumed to be 
                //stopping the communication with the Comm Port.                
                this.CancelRFIDThread();

                this.OnScaleClick(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private int index = 1;

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            try
            {

                //if ((this.cboPickupTimeHrs.SelectedIndex != -1)
                //          && (this.cboPickupTimeMins.SelectedIndex != -1))
                //{
                //    MessageBox.Show("Please Select a Valid Pickup Time", "Pickup Time Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                //}
                //else
                //{
                //    if (captureTimeDifference())
                //    {
                //        MessageBox.Show("Please Rectify!!! The Delivery Time Selected is beyond 13 hrs.\n" +
                //            "Cannot Proceed Until you Select the Correct Pickup Time!!!", "Pickup Time Error",
                //            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //        ResetTimeComboBox();
                //        //SetTimeComboBox();
                //        //if (this.dateInvalid)
                //        //{
                //        //    //SetDatePicker();
                //        //}
                //    }
                //}

                if (this.ValidateCart())
                 {
                     if (txtBarCode.Text != "")
                     {
                         bool flag = IsValidBarcode(txtBarCode.Text);
                         if (flag)
                         {
                             this.isCartManuanlyEntered = false;
                         }
                         else
                         {
                             this.isCartManuanlyEntered = true;
                         }
                         
                     }
                    this.NextCart(sender, e);
                    this.editCartContents = false;
                    if (this.isWeightEnteredManually)
                    {
                        this.isWeightEnteredManually = false;
                        this.lblGrossNumber.Text = "0";
                        this.lblTareNumber.Text = "0";
                        this.lblNetNumber.Text = "0";
                    }

                    //this.RunRFIDThread();
                    if (this.isCartManuanlyEntered)
                        /*{
                            string CurrDate = DateTime.Now.ToString("yyyyMMMM");
                            string slogPath = string.Empty, sLogFilePath = string.Empty;
                            if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartLocation"))
                            {
                                Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartLocation");
                            }
                            slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\CartLocation\\CartLocation_Data_" + CurrDate + ".txt";
                        
                            sLogFilePath = Log.CheckedAndCreateLogFile();
                            if (!File.Exists(slogPath))
                            {
                                File.Create(slogPath).Dispose();
                            }
                            using (TextWriter tw = new StreamWriter(slogPath, true))
                            {
                                tw.WriteLine();
                            }
                        }*/

                        this.isCartManuanlyEntered = true;
                    this.messageCounter = 0;
                    this.isCurrentCartValidated = false;
                    this.btnClose.Enabled = true;
                    this.rfidData = string.Empty;
                    //this.txtCartID.Focus();
                    this.txtBarCode.Focus();

                    //Added by Umesh on 11/01/2023 for reseting the timer
                    this.ResetTimeoutTimer();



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
                if((this.CboTruck.SelectedIndex ==0))
                {
                    MessageBox.Show("Please select #Truck Number");
                }
                else
                {
                    //Added the below boolean value by Ravi K on 3rd Sep 2013
                    //to validate the selection only at the time of clicking 
                    //PickupCompleted Button.

                    if (this.ignoreConfirmationAfterTimeout)
                    {
                        this.ignoreConfirmationAfterTimeout = false;
                        this.timerSREntryTimeout.Enabled = false;
                        this.isProcessSoilInClicked = true;

                        //if (this.customerID == 0)
                        //{
                        //    DataTable dt = BL.IncomingSoil.IncomingSoilTempHeaderNewSelectCustomer();
                        //    if (dt.Rows.Count > 0)
                        //    {
                        //        this.cboWeighmaster.SelectedValue = Convert.ToInt32(dt.Rows[0]["WeighmasterID"].ToString());
                        //        this.cboDriver.SelectedValue = Convert.ToInt32(dt.Rows[0]["DriverID"].ToString());
                        //        this.CboTruck.SelectedValue = Convert.ToInt32(dt.Rows[0]["TruckNumber"].ToString());
                        //        this.cboPickupTimeHrs.SelectedValue = Convert.ToInt32(dt.Rows[0]["PickupDateTimeHrs"].ToString());
                        //        this.cboPickupTimeMins.SelectedValue = Convert.ToInt32(dt.Rows[0]["PickupDateTimeMins"].ToString());
                        //        this.customerID = Convert.ToInt32(dt.Rows[0]["CustomerID"].ToString());

                        //    }
                        //}

                        if (this.ValidateCustomerAndDivisionAndDataGridView())
                        {
                            //added by Umesh on 12/16/2022 


                            this.isPickupCompleted = true;
                            this.CancelRFIDThread();
                            this.CancelScaleWtThread();

                            //Added by Ravi K on 18th Sep 2013 for reducing the extra step in completing the Pickup
                            // Fill grid with carts pending for IS.
                            this.FillPickupGrid();
                            //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                            //SR Screen.
                            this.InsertEventRFIDThreadlog("Filled the Pickup Details to move forward to Soil In Complete ID:" +
                                   this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                   + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                   + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                   "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                            this.OnSoilInComplete();

                            this.PrintIncomingSoilCCT(0);

                            //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                            //SR Screen.
                            //this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                            //       this.dgvPendingPickupCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                            //       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                            //       + "for Customer: " + this.dgvPendingPickupCarts.SelectedRows[0].Cells["Customer"].Value +
                            //       "Division" + this.dgvPendingPickupCarts.SelectedRows[0].Cells["CustomerDivision"].Value);

                            this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                                   this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                   + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                   + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                   "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);

                            //BL.IncomingSoil.IncomingSoilTempHeaderNewDetailDeleteCustomer(this.customerID);





                            //SoilInCompleteForm objSoilInCompleteForm =
                            //    new SoilInCompleteForm(this.Text.Trim(),
                            //    this.customerID, this.customerDivisionID);
                            //objSoilInCompleteForm.IncomingSoilNumber = this.incomingSoilNumber;
                            //objSoilInCompleteForm.Operation = this.operation;
                            ////Added by Ravi K on 2nd Sep 2013
                            //objSoilInCompleteForm.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue.ToString());
                            //objSoilInCompleteForm.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue.ToString());
                            //objSoilInCompleteForm.PickUpDate = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString());
                            //objSoilInCompleteForm.PickUpTimeHrs = this.cboPickupTimeHrs.Text;
                            //objSoilInCompleteForm.PickUpTimeMins = this.cboPickupTimeMins.Text;
                            //objSoilInCompleteForm.IncomingSoilNumber = this.txtISNumber.Text;
                            //objSoilInCompleteForm.ShowDialog();

                            //if (objSoilInCompleteForm.DrResult == System.Windows.Forms.DialogResult.Cancel)
                            //{
                            //    this.RunRFIDThread();
                            //}
                        }

                        //Check if we have any pending pick up carts

                        // Get temp data for list if any
                        //List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
                        //objTemp = BL.IncomingSoil.IncomingSoilTempSelect();


                        //if ((objTemp != null) && (objTemp.Count > 0))
                        //{
                        //    //Declared the Temp Table in the Properties Region at the top of th Form to 
                        //    //refer in the rest of the program on 19th Apr 2013
                        //    dtTempNew = Classes.Common.ListToDataTable(objTemp);

                        //    this.customerID = Convert.ToInt32(dtTempNew.Rows[0]["CustomerID"].ToString());

                        //    this.ignoreConfirmationAfterTimeout = false;
                        //    this.btnProcessSoilIn.PerformClick();



                        //    //if (dt.Rows.Count > 0)
                        //    //{

                        //    //    this.cboWeighmaster.SelectedValue = Convert.ToInt32(dt.Rows[0]["WeighmasterID"].ToString());
                        //    //    this.cboDriver.SelectedValue = Convert.ToInt32(dt.Rows[0]["DriverID"].ToString());
                        //    //    this.CboTruck.SelectedValue = Convert.ToInt32(dt.Rows[0]["TruckNumber"].ToString());
                        //    //    this.cboPickupTimeHrs.SelectedValue = Convert.ToInt32(dt.Rows[0]["PickupDateTimeHrs"].ToString());
                        //    //    this.cboPickupTimeMins.SelectedValue = Convert.ToInt32(dt.Rows[0]["PickupDateTimeMins"].ToString());


                        //    //    this.ignoreConfirmationAfterTimeout = false;
                        //    //    this.btnProcessSoilIn.PerformClick();

                        //    //}
                        //}

                    }
                    else
                    {
                        if (Classes.Common.ConfirmMessageYesNo("Pick-Up Complete?") == DialogResult.Yes)
                        {
                            this.ignoreConfirmationAfterTimeout = false;
                            this.timerSREntryTimeout.Enabled = false;
                            this.isProcessSoilInClicked = true;

                            if (this.ValidateCustomerAndDivisionAndDataGridView())
                            {
                                //added by Umesh on 12/16/2022 


                                this.isPickupCompleted = true;
                                this.CancelRFIDThread();
                                this.CancelScaleWtThread();

                                //Added by Ravi K on 18th Sep 2013 for reducing the extra step in completing the Pickup
                                // Fill grid with carts pending for IS.
                                this.FillPickupGrid();
                                //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                                //SR Screen.
                                this.InsertEventRFIDThreadlog("Filled the Pickup Details to move forward to Soil In Complete ID:" +
                                       this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                       + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                       "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                                this.OnSoilInComplete();

                                this.PrintIncomingSoilCCT(0);

                                //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                                //SR Screen.
                                //this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                                //       this.dgvPendingPickupCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                //       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                //       + "for Customer: " + this.dgvPendingPickupCarts.SelectedRows[0].Cells["Customer"].Value +
                                //       "Division" + this.dgvPendingPickupCarts.SelectedRows[0].Cells["CustomerDivision"].Value);

                                this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                                       this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                                       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                                       + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                                       "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);



                                //SoilInCompleteForm objSoilInCompleteForm =
                                //    new SoilInCompleteForm(this.Text.Trim(),
                                //    this.customerID, this.customerDivisionID);
                                //objSoilInCompleteForm.IncomingSoilNumber = this.incomingSoilNumber;
                                //objSoilInCompleteForm.Operation = this.operation;
                                ////Added by Ravi K on 2nd Sep 2013
                                //objSoilInCompleteForm.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue.ToString());
                                //objSoilInCompleteForm.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue.ToString());
                                //objSoilInCompleteForm.PickUpDate = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString());
                                //objSoilInCompleteForm.PickUpTimeHrs = this.cboPickupTimeHrs.Text;
                                //objSoilInCompleteForm.PickUpTimeMins = this.cboPickupTimeMins.Text;
                                //objSoilInCompleteForm.IncomingSoilNumber = this.txtISNumber.Text;
                                //objSoilInCompleteForm.ShowDialog();

                                //if (objSoilInCompleteForm.DrResult == System.Windows.Forms.DialogResult.Cancel)
                                //{
                                //    this.RunRFIDThread();
                                //}
                            }

                        }
                        else
                        {
                            this.RunRFIDThread();
                        }
                    }
                    //if (Classes.Common.ConfirmMessageYesNo("Pick-Up Complete?") == DialogResult.Yes)
                    //{
                    //    this.ignoreConfirmationAfterTimeout = false;
                    //    this.timerSREntryTimeout.Enabled = false;
                    //    this.isProcessSoilInClicked = true;

                    //    if (this.ValidateCustomerAndDivisionAndDataGridView())
                    //    {
                    //        //added by Umesh on 12/16/2022 


                    //        this.isPickupCompleted = true;
                    //        this.CancelRFIDThread();
                    //        this.CancelScaleWtThread();

                    //        //Added by Ravi K on 18th Sep 2013 for reducing the extra step in completing the Pickup
                    //        // Fill grid with carts pending for IS.
                    //        this.FillPickupGrid();
                    //        //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                    //        //SR Screen.
                    //        this.InsertEventRFIDThreadlog("Filled the Pickup Details to move forward to Soil In Complete ID:" +
                    //               this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                    //               + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                    //               + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                    //               "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);
                    //        this.OnSoilInComplete();

                    //        this.PrintIncomingSoilCCT();

                    //        //Added by Ravi K to insert the log entry when the Adds the cart to the Grid from the 
                    //        //SR Screen.
                    //        //this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                    //        //       this.dgvPendingPickupCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                    //        //       + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                    //        //       + "for Customer: " + this.dgvPendingPickupCarts.SelectedRows[0].Cells["Customer"].Value +
                    //        //       "Division" + this.dgvPendingPickupCarts.SelectedRows[0].Cells["CustomerDivision"].Value);

                    //        this.InsertEventRFIDThreadlog("Insert to database as mark of completing  Soil In Complete ID:" +
                    //               this.dgvPending.SelectedRows[0].Cells["HumanReadableCartID"].Value + "by User"
                    //               + TenderCareInformationSystemForm.UserID + "At: " + Convert.ToString(DateTime.Now)
                    //               + "for Customer: " + this.dgvPending.SelectedRows[0].Cells["Customer"].Value +
                    //               "Division" + this.dgvPending.SelectedRows[0].Cells["CustomerDivision"].Value);



                    //        //SoilInCompleteForm objSoilInCompleteForm =
                    //        //    new SoilInCompleteForm(this.Text.Trim(),
                    //        //    this.customerID, this.customerDivisionID);
                    //        //objSoilInCompleteForm.IncomingSoilNumber = this.incomingSoilNumber;
                    //        //objSoilInCompleteForm.Operation = this.operation;
                    //        ////Added by Ravi K on 2nd Sep 2013
                    //        //objSoilInCompleteForm.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue.ToString());
                    //        //objSoilInCompleteForm.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue.ToString());
                    //        //objSoilInCompleteForm.PickUpDate = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString());
                    //        //objSoilInCompleteForm.PickUpTimeHrs = this.cboPickupTimeHrs.Text;
                    //        //objSoilInCompleteForm.PickUpTimeMins = this.cboPickupTimeMins.Text;
                    //        //objSoilInCompleteForm.IncomingSoilNumber = this.txtISNumber.Text;
                    //        //objSoilInCompleteForm.ShowDialog();

                    //        //if (objSoilInCompleteForm.DrResult == System.Windows.Forms.DialogResult.Cancel)
                    //        //{
                    //        //    this.RunRFIDThread();
                    //        //}
                    //    }
                    //}
                    //else
                    //{
                    //    this.RunRFIDThread();
                    //}


                }
                

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi K         Date: 02nd Jul 2013
        /// Remarks : Added if condition to validate Customer Selection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {

                //auto saving the in process carts

                if (this.dgvPending.RowCount > 0 )
                {
                    if ((this.btnSelectCustomer.Text != "&Select Customer")
                        && (this.btnSelectCustomerDivision.Text != "Select &Cost Center"))
                    {
                        this.ignoreConfirmationAfterTimeout = true;
                        this.btnProcessSoilIn.PerformClick();

                    }

                }




                this.OnSelectCustomerClick(sender, e);

                this.isWeightEnteredManually = false;

                if ((this.btnSelectCustomer.Text != "&Select Customer")
                    && (this.btnSelectCustomerDivision.Text != "Select &Cost Center"))
                {
                    this.RunRFIDThread();
                }
                btnPrintISCCT.Enabled = true;
                //this.txtCartID.Focus();
                this.txtBarCode.Focus();




                //resetting the timer if we change the customer selection
                this.startTimer();

                //disabling the buttons if mandatory fields not selected
                this.isMandatoryFiledsFilled();



            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi K         Date: 02nd Jul 2013
        /// Remarks : Added if condition to validate Customer Selection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSelectCustomerDivision_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerDivisionClick();

                this.isWeightEnteredManually = false;

                if ((this.btnSelectCustomer.Text != "&Select Customer")
                    && (this.btnSelectCustomerDivision.Text != "Select &Cost Center"))
                {
                    this.RunRFIDThread();
                }

                this.txtBarCode.Focus();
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCancelClick();

                this.CancelRFIDThread();
                this.CancelScaleWtThread();

                this.RunRFIDThread();

                this.messageCounter = 0;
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

                if ((this.cboPickupTimeHrs.SelectedIndex == -1)
                           && (this.cboPickupTimeMins.SelectedIndex == -1))
                {
                    MessageBox.Show("Please Select a Valid Pickup Time", "Pickup Time Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    if (captureTimeDifference())
                    {
                        MessageBox.Show("Please Rectify!!! The Delivery Time Selected is beyond 13 hrs.\n" +
                            "Cannot Proceed Until you Select the Correct Pickup Time!!!", "Pickup Time Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        ResetTimeComboBox();
                        //SetTimeComboBox();
                        //if (this.dateInvalid)
                        //{
                        //    //SetDatePicker();
                        //}
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                        {
                            //added the below if condition by Ravi K on 11th Sep 2013 to Avoid the cart to move to
                            //rt. pane without selecting the Pickup time hours and minutes.
                            if ((this.cboPickupTimeHrs.SelectedIndex != -1)
                                && (this.cboPickupTimeMins.SelectedIndex != -1))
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
                            //else
                            //{
                            //    MessageBox.Show("Please Select a Valid Pickup Time", "Pickup Time Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            //}

                        }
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

        private void btnSelectLinenType_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectLinenTypeClick();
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

                    this.CancelRFIDThread();

                    if (this.isOpened)
                    {
                        MessagePopup objMessagePopup = new MessagePopup();
                        objMessagePopup.MessageText =
                            "Incoming Soil is currently paused. [Resume] to continue.";
                        objMessagePopup.TimerInterval = 5000;
                        objMessagePopup.TopMost = true;
                        objMessagePopup.ShowDialog();
                        this.lblRFIDCode1.Text = string.Empty;
                        this.isCartManuanlyEntered = true;
                        this.rfidData = string.Empty;
                    }
                }
                else
                {
                    this.btnPause.Text = "II &Pause";

                    this.RestoreStateAndEnable();

                    this.timerBlinkingText.Enabled = false;

                    this.btnPause.ForeColor = Color.IndianRed;

                    this.readingRFID = false;

                    this.RunRFIDThread();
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

        private void btnDiagnosticTool_Click(object sender, EventArgs e)
        {
            try
            {
                SerialCommunicationFrom objSerialCommunicationFrom =
                    new SerialCommunicationFrom();
                objSerialCommunicationFrom.ShowInTaskbar = false;
                objSerialCommunicationFrom.ShowDialog();

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        private void btnPrintISCCT_Click(object sender, EventArgs e)
        {
            if ((dgvPending.Rows.Count > 0) && (this.dgvPending.SelectedRows[0].Selected))
            {
                this.PrintIncomingSoilCCT(0);
                this.txtBarCode.Select();
            }
        }

        #endregion ButtonEvents

        #region ComboEvents
        /// <summary>
        /// Modified By: Ravi K         Date: 11th Sep 2013
        /// Remarks: Added if condition to valdiate the customer selection
        ///          when the Pickup time is selected without customer selection.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboPickupTimeHrs_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.ValidatePickupDateTimeSelection();
                this.isMandatoryFieldFilled = isMandatoryFiledsFilled();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (this.cboDriver.SelectedIndex != 0)
            {
                int selectedID = VC.ToInt32(this.cboDriver.SelectedValue);

                if (VC.ToBoolean(BL.User.GetPrevSelectedID(prevDriverID, selectedID)))
                {
                    this.cboDriver.SelectedValue = selectedID;//this.cboDriver.SelectedValue;
                }
                this.isMandatoryFieldFilled = isMandatoryFiledsFilled();
            }
        }

        private void cboWeighmaster_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (this.cboWeighmaster.SelectedIndex != 0)
            {
                int selectedID = VC.ToInt32(this.cboWeighmaster.SelectedValue);

                if (VC.ToBoolean(BL.User.GetPrevSelectedID(prevWeighMasterID, selectedID)))
                {
                    prevWeighMasterID = selectedID;
                    this.cboWeighmaster.SelectedValue = selectedID;
                }

                this.isMandatoryFieldFilled = isMandatoryFiledsFilled();
            }

        }
        #endregion ComboEvents

        #region TextEvents
        /// <summary>
        /// Created By: Dipali Bhavsar
        /// Date: 4th March 2021
        /// Make it inconvenient to manually enter a cart ID# in Soil Receiving. (Similar to what Sandesh did for Cart Packer. )
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCartID_Enter(object sender, EventArgs e)
        {
            PasscodeVerify passcode = new PasscodeVerify();
            passcode.ShowDialog();
            if (passcode.isVerify)
                txtCartID.Focus();
            else
                txtBarCode.Focus();
        }

        /// <summary>
        /// Created By: Dipali Bhavsar
        /// Date: 4th March 2021
        /// Make it inconvenient to manually enter a cart ID# in Soil Receiving. (Similar to what Sandesh did for Cart Packer. )
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCartID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                    e.Handled = true;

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
                bool validateInput = this.ValidateCustomerAndDivision();

                if (validateInput)
                {
                    if (string.IsNullOrEmpty(this.txtCartID.Text))
                    {
                        this.lblCartID.Text = this.txtCartID.Text;

                        this.errorProvider.SetError(this.txtCartID, string.Empty);

                        if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                        {
                            this.txtCartID.ForeColor = Color.Black;
                        }
                    }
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
                        //if (!((txtCartID.Text.Length >= 1) && ((this.txtCartID.Text == "0")
                        //    || (this.txtCartID.Text == "00") ||
                        //   (this.txtCartID.Text == "000") || (this.txtCartID.Text == "0000"))))
                        if (CartIdValid(this.txtCartID.Text.Trim()))
                        {
                            if (!this.cartNotExistingFlag)
                            {
                                this.OnCartIDLeave();
                                //Added sender and eventargs test the functionality of calling the 
                                //scale button and nextcart button click events on 14th Jun 2013 by Ravi K
                                // this.OnCartIDLeave(sender, e);
                                //Added by Ravi K on 05th Jun 2013 as Richard wanted to display the 
                                // Weight entry screen after pressing Enter button in the Cart ID#
                                //Text box after entering the CartID#.
                                //Added validation as the weight entry screen appears when the cart is 
                                //processed thru scale.
                                //Commented by Ravi K on 24th Jun 2013 as per the concerns raised by Richard 
                                // displaying the MAnual weight Entry when the user press enter key after 
                                //entering the cartID manually.
                                //if ((this.isCartValid) && (this.isCartManuanlyEntered)
                                //    && (!this.cartAlreadyProcessed))
                                //{
                                //    btnManualWtEntry_Click(sender, e);
                                //}
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Cart ID.\n Please Retry to Enter a Valid Cart ID", "Error Cart",
                                MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                            this.txtCartID.Text = string.Empty;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi K     Date: 05th Jun 2013
        /// Remarks    : Added the functionality required
        ///              when the focus is taken away from
        ///              the txrCartID textbox to validate the
        ///              Cart Details.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtCartID_Leave(object sender, EventArgs e)
        {
            try
            {

                //CheckTheCartLocationError(this.txtCartID.Text.Trim());


                if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                {
                    if (IsCartIdRetired(this.txtCartID.Text.Trim()))
                    {
                        this.EnableButtons(false);
                        StringBuilder sb = new StringBuilder();
                        MessageBoxButtons buttons = MessageBoxButtons.OK;
                        string message = "TAG THIS CART !!!                 Please mark this cart Hold for Richard.                           *****Text Message**** Please call Richard immediately";
                        DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            //this.txtCartID.Select();
                            //this.txtCartID.Text = string.Empty;
                            //this.txtBarCode.Text = string.Empty;
                        }
                        else
                        {
                            //this.txtCartID.Select();
                            //this.txtCartID.Text = string.Empty;
                            //this.txtBarCode.Text = string.Empty;
                        }
                        //MessageBox.Show("This cart ID# has been RETIRED and must not be shipped!                           Please choose a different cart.            *****Text Message**** Please call Richard immediately");
                        //MessageBox.Show("This cart has been retired.  Please choose a different cart.                             *****Text Message**** Please call Richard immediately");

                        StringBuilder sblog = new StringBuilder();
                        sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Retired cart #" + this.txtCartID.Text.Trim() + " received from " + this.btnSelectCustomer.Text);
                        LogInErrorLoggingFile(sblog);


                        this.retiredCartId = this.txtCartID.Text.Trim();
                        this.sendRetiredCartWarningMail();
                        BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.txtCartID.Text.Trim(), "Soil Receiving", this.btnSelectCustomer.Text,"");
                        //this.EnableButtons(false);
                        //MessageBox.Show("Cart Id #"+this.txtCartID.Text.Trim() +" has been retired and can no longer be used.                             *****Text Message**** Please call Richard immediately");
                        //this.txtCartID.Select();
                        //this.txtCartID.Text = string.Empty;
                        //this.txtBarCode.Text = string.Empty;
                    }
                    else if (IsCartIdSold(this.txtCartID.Text.Trim()))
                    {
                        this.EnableButtons(false);
                        StringBuilder sb = new StringBuilder();
                        MessageBoxButtons buttons = MessageBoxButtons.OK;
                        string message = "Return the cart to the owning customer   *****Text Message**** Please call Richard immediately";
                        DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        if (result == DialogResult.OK)
                        {
                            //this.txtCartID.Select();
                            //this.txtCartID.Text = string.Empty;
                            //this.txtBarCode.Text = string.Empty;
                        }
                        else
                        {
                            //this.txtCartID.Select();
                            //this.txtCartID.Text = string.Empty;
                            //this.txtBarCode.Text = string.Empty;
                        }
                        //MessageBox.Show("This cart ID# has been RETIRED and must not be shipped!                           Please choose a different cart.            *****Text Message**** Please call Richard immediately");
                        //MessageBox.Show("This cart has been retired.  Please choose a different cart.                             *****Text Message**** Please call Richard immediately");

                        StringBuilder sblog = new StringBuilder();
                        sblog.Append(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " Sold cart #" + this.txtCartID.Text.Trim() + " received from " + this.btnSelectCustomer.Text);
                        //LogInErrorLoggingFile(sblog);


                        this.retiredCartId = this.txtCartID.Text.Trim();
                        //this.sendRetiredCartWarningMail();
                        //BL.Cart.InsertRetiredCartLog(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), this.txtCartID.Text.Trim(), "Soil Receiving", this.btnSelectCustomer.Text,"");
                        //this.EnableButtons(false);
                    }
                    else
                    {
                        if (CartIdValid(this.txtCartID.Text.Trim()))
                        {
                            if (CheckCartData())
                            {
                                if (!this.cartLeaveFlag)
                                {
                                    //this.isCartManuanlyEntered = false;
                                    this.OnCartIDLeave();
                                }
                            }
                        }
                        else
                        {
                            this.EnableButtons(false);
                            MessageBox.Show("Please enter 4 digit Cart ID#");
                            this.txtCartID.Select();
                            this.txtCartID.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void LogInErrorLoggingFile(StringBuilder sb)
        {
            try
            {
                string strLogFileName = ConfigurationManager.AppSettings["CartErrorLogFilePath"].ToString();
                strLogFileName = strLogFileName + "\\"  + " RetiredCartErrorLog"+ ".txt";
                if (File.Exists(strLogFileName))
                {
                    File.Delete(strLogFileName);
                }
                File.AppendAllText(strLogFileName, Convert.ToString(sb));
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private DataTable GetLastLocationsOfCart(string CartId)
        {
            try
            {

                //bool cartStatus = false;
                DataTable dt = new DataTable();

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("RptCartHistorySelectNew27Oct", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = CartId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        sda.Fill(dt);
                    }
                }
                if (dt.Rows.Count > 0)
                {
                    //string test = dt.Rows[0]["CartStatus"].ToString();
                    //if (test == "True")
                    //{
                    //    cartStatus = true;
                    //}

                }
                return dt;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }

        }
        private void CheckTheCartLocationError(string cartId)
        {

            DataTable dt = this.GetLastLocationsOfCart(cartId);
            int customerId = this.CustomerID;
            int lastCustomerId = 0;
            

            if (dt.Rows.Count > 0)
            {
                lastCustomerId = Convert.ToInt32(dt.Rows[0]["CustomerIDTo"].ToString());
                this.LastCartActivity = "Event :" + dt.Rows[0]["Event"].ToString() + " Date :-" + dt.Rows[0]["Date"].ToString() + " for Client :- " + dt.Rows[0]["CustomerNameTo"].ToString() + " With transfer ID - " + dt.Rows[0]["TransferID"].ToString();
            }

            if(lastCustomerId != customerId )
            {
                this.LogInErrorLoggingFile(cartId,btnSelectCustomer.Text);
                Classes.Common.ShowMessage("Cart Location Error");
            }
            else if (dt.Rows[0]["Event"].ToString() == "Incoming Soil")
            {
                this.LogInErrorLoggingFile(cartId, btnSelectCustomer.Text);
                Classes.Common.ShowMessage("Cart Location Error");
            }

        }

        private void LogInErrorLoggingFile(string cartId,string cusName)
        {
            try
            {
                StringBuilder strSummaryReport = new StringBuilder();
                
                strSummaryReport.Append("Current Activity :- Cart ID:" + cartId + " Entered for client: " + cusName + " By user : " + TenderCareInformationSystemForm.UserName + Environment.NewLine);
                strSummaryReport.Append("Last Activity :- " + this.LastCartActivity);
                string strLogFileName = "D:\\TCIS Staging\\Log files";
                strLogFileName = strLogFileName + "\\" + "ErrorLog " + DateTime.Now.ToString("yyyy-MM-dd") + " .txt";
                if (!File.Exists(strLogFileName))
                {
                    File.Create(strLogFileName);
                }
                File.AppendAllText(strLogFileName, Convert.ToString(strSummaryReport)+Environment.NewLine);   
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private bool IsCartIdRetired(string cartId)
        {
            bool IsValid = false;

            CartStatusEnum castStatusEnum = BL.Cart.GetCartStatusFromMappingWithCartID(Convert.ToInt32(cartId));

            if (castStatusEnum == CartStatusEnum.RETIRED)
            {
                IsValid = true;
            }
            return IsValid;

        }
        private bool IsCartIdSold(string cartId)
        {
            bool IsValid = false;

            CartStatusEnum castStatusEnum = BL.Cart.GetCartStatusFromMappingWithCartID(Convert.ToInt32(cartId));

            if (castStatusEnum == CartStatusEnum.SOLD)
            {
                IsValid = true;
            }
            return IsValid;

        }

        private void AcceptHangerBarcodeIfValid()
        {
            if (IsHangerBarIdValid())
            {
                if (this.CheckHangerBarExists())
                {

                    if (!IsHangerBarIdManifested())
                    {
                        if (!this.isHangerWeightAddedinCart)
                        {
                            //this.chkPortableHangerBar.Enabled = false;
                            this.txtHangerBarcodeValue.Enabled = false;
                            this.EnableButtons(true);
                            //umesh:  adding the logic to increase cart tare weight by hanger weight

                            if (!this.isHangerWeightAddedinCart)
                            {
                                iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                string ExistingTareWt = this.lblTareWt.Text;
                                if (this.chkHangerBarcodeNew.Checked)
                                {
                                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                }
                                else
                                {
                                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                }

                                this.isHangerWeightAddedinCart = true;

                            }
                        }
                    }
                }
            }

        }

        private void txtBarcodeValue_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.isHangerWeightAddedinCart = false;
                this.errorProvider.SetError(this.txtHangerBarcodeValue, string.Empty);

                if (!String.IsNullOrEmpty(this.txtHangerBarcodeValue.Text))
                {
                    if (this.txtHangerBarcodeValue.Text.Length > 4)
                    {
                        AcceptHangerBarcodeIfValid();
                    }
                }

                if (this.txtHangerBarcodeValue.Text.Length > 4)
                {
                    if (IsHangerBarIdValid())
                    {
                        if (this.CheckHangerBarExists())
                        {
                            if (!IsHangerBarIdManifested())
                            {

                            }
                            else
                            {
                                MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                                this.chkHangerBarcodeNew.Enabled = true;
                                this.txtHangerBarcodeValue.Enabled = true;

                                this.txtHangerBarcodeValue.Select();
                            }
                        }
                        else
                        {
                            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                       , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                       , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                            objMessageForm.TopMost = true;
                            objMessageForm.ShowDialog();

                            this.drResult = objMessageForm.DrResult;

                            if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            {
                                this.CallCreateHangerBarForm(OperationEnum.Create);
                                if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                                {
                                    //iPortableHangerBarWeight
                                    //    = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                    //lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                    if (!isHangerWeightAddedinCart)
                                    {
                                        this.txtHangerBarcodeValue.Enabled = false;
                                        this.EnableButtons(true);
                                        //umesh:  adding the logic to increase cart tare weight by hanger weight

                                        if (!this.isHangerWeightAddedinCart)
                                        {
                                            iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                            lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                            string ExistingTareWt = this.lblTareWt.Text;
                                            if (this.chkHangerBarcodeNew.Checked)
                                            {
                                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                            }
                                            else
                                            {
                                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                            }

                                            isHangerWeightAddedinCart = true;

                                        }

                                    }
                                }
                            }
                            else
                            {
                                this.txtHangerBarcodeValue.Text = string.Empty;
                                this.txtHangerBarcodeValue.ForeColor = Color.Black;
                                this.isHangerBarManuanlyEntered = true;
                                this.txtHangerBarcodeValue.Select();
                                this.EnableButtons(false);
                            }
                        }
                    }
                    else
                    {

                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                       MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                        this.txtHangerBarcodeValue.Text = string.Empty;
                        errorProvider.SetError(this.txtHangerBarcodeValue,
                   "Please enter a Valid Barcode Value");
                        //this.txtHangerBarcodeValue.Select();
                        chkHangerBarcodeNew.Focus();


                    }


                }

            }
            catch (Exception ex)
            {
                Classes.Common.ShowMessage(ex.Message);
            }
        }

        private void txtBarcodeValue_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtHangerBarcodeValue.Text))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {

                        if (IsHangerBarIdValid())
                        {
                            if (!this.CheckHangerBarExists())
                            {
                                ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                        , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                        , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                                objMessageForm.TopMost = true;
                                objMessageForm.ShowDialog();

                                this.drResult = objMessageForm.DrResult;

                                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                {
                                    this.CallCreateHangerBarForm(OperationEnum.Create);

                                    if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                                    {
                                        if (!isHangerWeightAddedinCart)
                                        {
                                            this.txtHangerBarcodeValue.Enabled = false;
                                            this.EnableButtons(true);
                                            //umesh:  adding the logic to increase cart tare weight by hanger weight

                                            iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                            lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                            string ExistingTareWt = this.lblTareWt.Text;
                                            if (this.chkHangerBarcodeNew.Checked)
                                            {
                                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                            }
                                            else
                                            {
                                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                            }

                                            isHangerWeightAddedinCart = true;

                                        }

                                    }

                                }
                                else
                                {
                                    this.txtHangerBarcodeValue.Text = string.Empty;
                                    this.txtHangerBarcodeValue.ForeColor = Color.Black;
                                    this.isHangerBarManuanlyEntered = true;
                                    this.txtHangerBarcodeValue.Select();
                                    this.EnableButtons(false);
                                }

                                Cursor.Position = new Point(635, 595);
                                this.txtHangerBarcodeValue.Select();

                            }

                            else if (IsHangerBarIdManifested())
                            {
                                //StringBuilder sb = new StringBuilder();
                                //MessageBoxButtons buttons = MessageBoxButtons.OK;
                                //string message = "This Hanger ID is pending for manifest!!";
                                DialogResult result = MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                                if (result == DialogResult.OK)
                                {
                                    this.txtHangerBarcodeValue.Focus();
                                    this.chkHangerBarcodeNew.Enabled = true;
                                    this.txtHangerBarcodeValue.Enabled = true;
                                }
                                else
                                {
                                    this.chkHangerBarcodeNew.Enabled = true;
                                    this.txtHangerBarcodeValue.Enabled = true;

                                }
                            }
                            else
                            {
                                if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                                {
                                    if (!isHangerWeightAddedinCart)
                                    {
                                        this.txtHangerBarcodeValue.Enabled = false;
                                        this.EnableButtons(true);
                                        //umesh:  adding the logic to increase cart tare weight by hanger weight

                                        iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                        lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                        string ExistingTareWt = this.lblTareWt.Text;
                                        if (this.chkHangerBarcodeNew.Checked)
                                        {
                                            this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                        }
                                        else
                                        {
                                            this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                        }

                                        isHangerWeightAddedinCart = true;

                                    }

                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                            this.txtHangerBarcodeValue.Text = string.Empty;
                            errorProvider.SetError(this.txtHangerBarcodeValue,
                       "Please enter a Valid Barcode Value");
                            this.txtHangerBarcodeValue.Select();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtBarcodeValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Control.ModifierKeys == Keys.None)
            {
                // No modifier keys were pressed, indicating keyboard input
                //MessageBox.Show("Filled with keyboard input.");
                this.isHangerBarManuanlyEntered = true;
            }
            else
            {
                // Modifier keys were pressed, indicating programmatic input
                //MessageBox.Show("Filled programmatically.");
                this.isHangerBarManuanlyEntered = false;
            }

            if (e.KeyChar == 13)
                e.Handled = true;
        }
        private bool IsHangerBarIdValid()
        {
            bool flag = false;
            if (((this.txtHangerBarcodeValue.Text != " ") || string.IsNullOrEmpty(this.txtHangerBarcodeValue.Text))
                 && (!(this.txtHangerBarcodeValue.Text.Length < 5)))
            {
                Regex scanCode = new Regex(@"^([B]{1}\s?(\d{4})\s?)$");
                if (scanCode.IsMatch(this.txtHangerBarcodeValue.Text))
                {
                    flag = true;
                }
                else
                {
                    //     MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                    //        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //     this.txtHangerBarcode.Text = string.Empty;
                    //     errorProvider.SetError(this.txtHangerBarcode,
                    //"Please enter a Valid Barcode Value");
                    //     this.txtHangerBarcode.Select();
                    flag = false;
                }
            }

            return flag;
        }
        private bool CheckHangerBarExists()
        {
            //bool flag = false;

            string hangerId = txtHangerBarcodeValue.Text.Trim();

            bool isHangerExists = BL.Cart.CheckHangerIdIdIsExists(hangerId);

            return isHangerExists;
        }

        private bool IsHangerBarIdManifested()
        {
            string hangerId = txtHangerBarcodeValue.Text.Trim();

            bool isHangerInPendingManifest = BL.Cart.CheckHangerIdIsPendingManifest(hangerId);

            return isHangerInPendingManifest;
        }

        private bool validateHangerBarId()
        {
            bool isValid = true;
            string hangerId = txtHangerBarcodeValue.Text.Trim();

            bool isHangerExists = BL.Cart.CheckHangerIdIdIsExists(hangerId);

            if (isHangerExists)
            {
                //this.chkPortableHangerBar.Enabled = false;
                //this.txtHangerBarcode.Enabled = false;
                bool isHangerInPendingManifest = BL.Cart.CheckHangerIdIsPendingManifest(hangerId);

                if (isHangerInPendingManifest)
                {
                    isValid = false;
                    MessageBox.Show("This hanger is pending for manifest");
                    //this.txtHangerBarcode.Text = "";
                }

            }
            else
            {

                isValid = false;
                MessageBox.Show("This hanger barcode is not available");
                //this.txtHangerBarcode.Text = "";
            }

            return isValid;

        }
        private void txtBarcodeValue_Leave(object sender, EventArgs e)
        {
            //isHangerWeightAddedFromCreateForm = false;
            lblHangerWeight.Text = "";
            if (!String.IsNullOrEmpty(txtHangerBarcodeValue.Text))
            {
                if (IsHangerBarIdValid())
                {
                    if (!this.CheckHangerBarExists())
                    {
                        ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                       , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                       , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.CallCreateHangerBarForm(OperationEnum.Create);
                            if (IsHangerBarIdValid() && this.CheckHangerBarExists())
                            {
                                //iPortableHangerBarWeight
                                //    = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                //lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                if (!isHangerWeightAddedFromCreateForm)
                                {
                                    this.txtHangerBarcodeValue.Enabled = false;
                                    this.EnableButtons(true);
                                    //umesh:  adding the logic to increase cart tare weight by hanger weight

                                    iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                    lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                    string ExistingTareWt = this.lblTareWt.Text;
                                    if (this.chkHangerBarcodeNew.Checked)
                                    {
                                        this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                        this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                    }
                                    else
                                    {
                                        this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                        this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                    }

                                    isHangerWeightAddedFromCreateForm = true;

                                }
                            }
                        }
                        else
                        {
                            this.txtHangerBarcodeValue.Text = string.Empty;
                            this.txtHangerBarcodeValue.ForeColor = Color.Black;
                            this.isHangerBarManuanlyEntered = true;
                            this.txtHangerBarcodeValue.Select();
                            this.EnableButtons(false);
                        }

                        Cursor.Position = new Point(635, 595);
                        this.txtHangerBarcodeValue.Select();


                        //StringBuilder sb = new StringBuilder();
                        //MessageBoxButtons buttons = MessageBoxButtons.OK;
                        //string message = "Hanger bar "+txtHangerBarcode.Text + " does not exist.";
                        //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                        //if (result == DialogResult.OK)
                        //{
                        //    this.chkPortableHangerBar.Enabled = true;
                        //    this.txtHangerBarcode.Enabled = true;
                        //}
                        //else
                        //{
                        //    this.chkPortableHangerBar.Enabled = true;
                        //    this.txtHangerBarcode.Enabled = true;

                        //}

                    }
                    else
                    {
                        if (IsHangerBarIdManifested())
                        {
                            //StringBuilder sb = new StringBuilder();
                            //MessageBoxButtons buttons = MessageBoxButtons.OK;
                            //string message = "This Hanger ID is pending for manifest!!";
                            //DialogResult result = MessageBox.Show(message, "", buttons, MessageBoxIcon.Error);
                            //if (result == DialogResult.OK)
                            //{
                            //    this.chkPortableHangerBar.Enabled = true;
                            //    this.txtHangerBarcode.Enabled = true;
                            //}
                            //else
                            //{
                            //    this.chkPortableHangerBar.Enabled = true;
                            //    this.txtHangerBarcode.Enabled = true;

                            //}

                            MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                            this.chkHangerBarcodeNew.Enabled = true;
                            this.txtHangerBarcodeValue.Enabled = true;

                            this.txtHangerBarcodeValue.Select();
                        }
                        else
                        {
                            if (!isHangerWeightAddedFromCreateForm)
                            {
                                //this.chkPortableHangerBar.Enabled = false;
                                this.txtHangerBarcodeValue.Enabled = false;
                                this.EnableButtons(true);
                                //umesh:  adding the logic to increase cart tare weight by hanger weight

                                iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                string ExistingTareWt = this.lblTareWt.Text;
                                if (this.chkHangerBarcodeNew.Checked)
                                {
                                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                }
                                else
                                {
                                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                }


                            }
                            //using (TextWriter tw = new StreamWriter(slogPath, true))
                            //{
                            //    if (chkPortableHangerBar.Checked)
                            //    {
                            //        //Added by Yogesh Gugale 11-June-2019 to added the 7lbs tare wt if the first item
                            //        if (this.dgvItemsList.RowCount == 1)
                            //        {
                            //            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                            //            lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //            lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //            tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Tare Wt. = " + this.tareWeight);
                            //        }
                            //        else
                            //        {
                            //            this.tareWeight = VC.ToInt32(lblTareNumber.Text) + iPortableHangerWt;
                            //            lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //            lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //            ////Added by Yogesh Gugale 11-June-2019 to added the 7lbs Gross wt if the beyond of first item
                            //            //this.iPrevGrossWt += iPortableHangerWt;
                            //            //this.preserveredGrossWt += iPortableHangerWt;
                            //            //this.grossWeight += iPortableHangerWt;
                            //            //lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //            //tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar added to cart - Gross Wt. = " + this.grossWeight);
                            //        }
                            //    }
                            //    else
                            //    {
                            //        if (this.dgvItemsList.RowCount == 0 || this.dgvItemsList.RowCount == 1)
                            //        {
                            //            if (VC.ToInt32(lblTareNumber.Text) != 0)
                            //            {
                            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs tare wt if the first item
                            //                this.tareWeight = VC.ToInt32(lblTareNumber.Text) - iPortableHangerWt;
                            //                lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //                lblTareWt.Text = Convert.ToString(this.tareWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //        }
                            //        else
                            //        {
                            //            if (bRowDelete)
                            //            {
                            //                this.iPrevGrossWt = Convert.ToInt32(this.dgvItemsList.Rows[dgvItemsList.RowCount - 2].Cells["GrossWt"].Value);
                            //                this.preserveredGrossWt = this.iPrevGrossWt;
                            //                this.grossWeight = this.iPrevGrossWt;
                            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //            else
                            //            {
                            //                //Added by Yogesh Gugale 11-June-2019 to substracted the 7lbs Gross wt if the beyond of first item
                            //                this.iPrevGrossWt -= iPortableHangerWt;
                            //                this.preserveredGrossWt -= iPortableHangerWt;
                            //                this.grossWeight -= iPortableHangerWt;
                            //                lblGrossNumber.Text = Convert.ToString(this.grossWeight);
                            //                tw.WriteLine(GetCurrentDateTimeAndUser() + " Hanger bar removed from cart");
                            //            }
                            //        }
                            //    }
                            //}

                            //this.lblTareNumber.Text = Convert.ToString(this.tareWeight);
                            //this.lblTareWt.Text = Convert.ToString(this.tareWeight);
                        }

                    }

                }
                else
                {
                    MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                    this.txtHangerBarcodeValue.Text = string.Empty;
                    errorProvider.SetError(this.txtHangerBarcodeValue,
               "Please enter a Valid Barcode Value");
                    //this.txtHangerBarcodeValue.Select();
                    chkHangerBarcodeNew.Focus();

                }

            }
        }

        #endregion TextEvents

        #endregion Events

        private void CreateLog()
        {
            string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
            try
            {
                slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs\\SoilReceiving_Data_" + TenderCareInformationSystemForm.UserName + "_" + CurrDate + ".txt";

                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }

                using (TextWriter tw = new StreamWriter(slogPath, true))
                {


                    if (String.IsNullOrEmpty(sdtmSelectCustomer))
                        this.sdtmSelectCustomer = GetCurrentDateTimeAndUser();

                    tw.WriteLine(this.sdtmSelectCustomer + "Customer selected> " + btnSelectCustomer.Text);


                    if (String.IsNullOrEmpty(sdtmSelectCostCenter))
                        this.sdtmSelectCostCenter = GetCurrentDateTimeAndUser();
                    if (btnSelectCustomerDivision.Text == "F&&B")
                        tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> F&B ");
                    else
                        tw.WriteLine(sdtmSelectCostCenter + "Cost center selected> " + btnSelectCustomerDivision.Text);


                    if (sdtmCartID == null)
                        this.sdtmCartID = GetCurrentDateTimeAndUser();
                    tw.Write(this.sdtmCartID + "Cart identified> #" + txtCartID.Text);
                    tw.Write("    Tare: " + lblTareNumber.Text + " lbs.");
                    tw.Write("    Total Hanger Weight: " + lblHangerWeight.Text);
                    tw.WriteLine();
                    if (dtHangerBars.Rows.Count > 0)
                    {
                        tw.WriteLine("    * Begin Hanger Bars *");
                        foreach (DataRow dr in dtHangerBars.Rows)
                        {
                            tw.WriteLine("    HB Scaled in " + dr["HangerBarcode"].ToString() + " HB Wt." + Convert.ToInt32(dr["Weight"].ToString()) + "Lbs.");
                        }
                        tw.WriteLine("    * End Hanger Bars *");
                    }
                    tw.WriteLine();
                    tw.WriteLine("     Record: " + this.txtISNumber.Text);
                    tw.WriteLine("     Pick-up date: " + dtpPickupDate.Text);
                    tw.WriteLine("     Weightmaster: " + this.cboWeighmaster.Text);
                    tw.WriteLine("     Driver: " + this.cboDriver.Text);
                    tw.WriteLine("     Truck: " + this.CboTruck.Text);

                    tw.WriteLine(GetCurrentDateTimeAndUser() + "[Next Item ] button clicked>");
                }
            }
            catch (Exception ex)
            {
                string ssPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\SoilReceivingLogs\\Exception_" + TenderCareInformationSystemForm.UserName + "_.txt";

                if (!File.Exists(ssPath))
                {
                    File.Create(ssPath).Dispose();
                }
                using (TextWriter tw1 = new StreamWriter(ssPath, true))
                {
                    tw1.WriteLine(DateTime.Now.ToString());
                    tw1.WriteLine("Message : " + ex.Message);
                    tw1.WriteLine("Inner Exception : " + ex.InnerException);
                    tw1.WriteLine("Stack Exception : " + ex.StackTrace);
                    tw1.WriteLine("Sources: " + ex.Source);
                    Classes.Common.DisplayError(ex);
                }
            }
        }

        private void txtBarCode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtBarCode.Text.Trim()))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {
                        if (IsValidBarcode(txtBarCode.Text.Trim()))
                        {
                            this.scannedCartBarcodeValue = this.txtBarCode.Text;
                            this.humanReadableCartID = BL.Cart.CheckBarcodeExists(VC.ToString
                                (this.scannedCartBarcodeValue.Trim()));

                            //Added by Umesh on 24/06/2022 for setting the manual cart entered flag
                            this.isCartManuanlyEntered = false;

                            if (this.humanReadableCartID != 0)
                            {
                                this.txtCartID.Text = this.humanReadableCartID.ToString();

                                //Added by Umesh on 24/06/2022 for setting the manual cart entered flag
                                this.isCartManuanlyEntered = false;
 
                                GetCartDetails();
                                this.isCartManuanlyEntered = false;

                                this.OnCartIDLeave(sender, e);
                            }
                            else
                            {
                                if (DialogResult.Yes == (MessageBox.Show("Unknown barcode. Assign to a cart?", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                                {
                                    ValidCartID objValidCartID = new ValidCartID(this.txtBarCode.Text.Trim());
                                    objValidCartID.ShowDialog();

                                    if (objValidCartID.CartID != 0)
                                    {
                                        CartCreateForm objCreateCartForm = new CartCreateForm(Enums.OperationEnum.View, this.Text.Trim());

                                        if (this.txtBarCode.Text.Trim().Length == 5)
                                            objCreateCartForm.CartBarcodeAssetTag = this.txtBarCode.Text.Trim();
                                        else
                                            objCreateCartForm.LinenMaster = this.txtBarCode.Text.Trim();

                                        objCreateCartForm.HumanReadableCartID = objValidCartID.CartID;

                                        objCreateCartForm.ShowDialog();

                                        this.drResult = objCreateCartForm.DrResult;

                                        if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
                                        {
                                            this.txtCartID.Text = objCreateCartForm.HumanReadableCartID.ToString();
                                            GetCartDetails();
                                            this.OnCartIDLeave(sender, e);
                                        }
                                        else
                                        {
                                            this.txtBarCode.Text = string.Empty;
                                            EnableButtons(false);
                                        }
                                    }
                                    /*else
                                    {
                                        MessageBox.Show("Cart does not exist", "TCIS", MessageBoxButtons.OK);
                                        this.txtBarcodeValue.Text = string.Empty;
                                        EnableButtons(false);
                                    }*/
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Barcode ID.\n Please Retry to Enter a Valid 12 digit barcode or Cnnnn barcode ID", "Error Cart",
                                MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                            this.txtBarCode.Text = string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private bool CartIdValid(string cartId)
        {
            bool IsValid = false;

            Regex scanCode = new Regex(@"^[0-9]{4}$");

            if (scanCode.IsMatch(cartId))
                IsValid = true;
            return IsValid;

        }

        private bool IsValidBarcode(string barcode)
        {
            bool IsValid = false;

            if (barcode.Length == 5)
            {
                Regex scanBarcodeCode = new Regex(@"^([C]{1}\s?(\d{4})\s?)$");

                if (scanBarcodeCode.IsMatch(barcode))
                    IsValid = true;
                return IsValid;
            }
            else if (barcode.Length == 12)
            {
                Regex scanCode = new Regex(@"^[0-9]{12}$");

                if (scanCode.IsMatch(barcode))
                {
                    string splitLinen = barcode.Substring(0, 2);

                    if (splitLinen == "12")
                    {
                        IsValid = true;
                    }
                }
                else
                    IsValid = false;
                return IsValid;
            }
            else
            {
                return IsValid;
            }
        }

        private void btnEmptyCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.lblTareNumber.Text.Trim())
                    && (Convert.ToInt32(this.lblTareNumber.Text.Trim()) != 0))
                {
                    // Get temp table seq number
                    List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();

                    //DataTable dtTempHeader = BL.IncomingSoil.IncomingSoilTempHeaderNewSelect();


                    objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

                    int seqNumber = 0;

                    if ((objTemp != null) && (objTemp.Count > 0))
                    {
                        DataTable dtTemp = Classes.Common.ListToDataTable(objTemp);
                        seqNumber = Convert.ToInt32(dtTemp.Rows[0]["Seq"]);
                    }

                    DataRow dtRow = this.dtPending.NewRow();
                    dtRow["Seq"] = this.dgvPending.Rows.Count + 1;
                    dtRow["LinenTypeID"] = this.linenTypeID;

                    if (this.linenTypeID != 1)
                    {
                        dtRow["LinenType"] = this.btnSelectLinenType.Text.Trim().Replace("&", "");
                    }
                    else
                    {
                        dtRow["LinenType"] = string.Empty;
                    }

                    //Added by Ravi K on 2nd Jul 2013 to validate the customer Selection
                    if (this.btnSelectCustomer.Text != "&Select Customer")
                    {
                        dtRow["Customer"] = this.btnSelectCustomer.Text.Trim();
                        dtRow["CustomerID"] = this.customerID;
                    }
                    else
                    {
                        Common.ShowMessage("Please Select Customer");
                        return;
                    }
                    dtRow["CustomerDivision"] =
                        this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&");
                    //Written By Ravi K on 30th May 2013 to Validate if the Human Readable CartID is not null, before
                    //sedning the data to the rt.pane while saving the IS.

                    if ((VC.ToString(dtRow["HumanReadableCartID"]) != null)
                        || (!(string.IsNullOrEmpty(VC.ToString(dtRow["HumanReadableCartID"])))))
                    {
                        dtRow["HumanReadableCartID"] = this.txtCartID.Text.Trim();
                    }
                    else
                    {
                        this.HaltTCIS(VC.ToString(dtRow["HumanReadableCartID"]));
                    }

                    dtRow["CartColor"] = this.lblCartColor.Text.Trim();
                    dtRow["TareWt"] = this.lblTareNumber.Text.Trim();

                    if (!isWeightEnteredManually)
                    {

                        if (!this.isReadingWeight)
                        {
                            this.grossWeight = this.GetScaleWeight();
                        }

                        //Commented temporarily as this might be required in future.
                        //this.ReadWeight();

                        //Added if condition by Ravi K on 29th Apr 2013 to avoid 
                        //acceptance of zero for gross weight during IL Porcess
                        if (Convert.ToDouble(this.grossWeight) != 0)
                        {
                            dtRow["GrossWt"] = this.grossWeight;
                        }
                        else
                        {
                            //Added by Ravi K on 27th Jun 2013 as there was an instance where 
                            //Carts Gross weight is identified to be zero.
                            #region start27jun2013
                            if (!this.isReadingWeight)
                            {
                                this.grossWeight = this.GetScaleWeight();
                            }
                            //else
                            //{
                            //    return;
                            //}
                            //Commented Temporarily on 27th Jun 2013 to reread the cart gross thru scale
                            //    Classes.Common.ShowMessage("Attn: Weighmaster:  " + this.txtCartID.Text +
                            //" Carts cannot have zero Gross weight. Please reprocess Cart");
                            //    return;
                            #endregion end27Jun2013

                        }

                        if (!string.IsNullOrEmpty(this.grossWeight))
                        {
                            //Written By Ravi K on 30th May 2013 to Validate the Processing of Empty Carts in IS
                            //Module  as per the discussion with Richard on facilitating the Empty Cart Processing.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Changed this Valdiation By Ravi K on 13th Jun 2013 as the validation is expected
                                //validate gross weight >Tare weight but < than Tarewt +10
                                //Condition before changing on 13th June 2013 (VC.ToInt32(this.grossWeight) >
                                //(VC.ToInt32(this.lblTareNumber.Text.Trim())
                                if ((VC.ToInt32(this.grossWeight) < (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    //Added by Ravi K on 15th Jun 2013 for validating the carts gross wt.
                                    //is less than tarewt - 10 
                                    //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                                    if (VC.ToInt32(this.grossWeight) > (VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                                    {
                                        dtRow["NetWt"] = 0;
                                        dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                        if (dtRow["NetWt"].ToString() == "0")
                                        {
                                            dtRow["Description"] = ">>>Empty Cart<<<";
                                        }
                                    }
                                    else
                                    {
                                        dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                       Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                    }

                                }
                                //Written By Ravi K on 13th Jun 2013 as the below valdiation is expected to facilitate the 
                                //user in the scenario when gross weight is 
                                else if (VC.ToInt32(this.grossWeight) > (VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10))
                                {
                                    dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                   Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                                else
                                {
                                    dtRow["NetWt"] = 0;
                                    dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                    if (dtRow["NetWt"].ToString() == "0")
                                    {
                                        dtRow["Description"] = ">>>Empty Cart<<<";
                                    }
                                }
                            }
                            else
                            {
                                dtRow["NetWt"] = Convert.ToInt32(this.grossWeight) -
                                    Convert.ToInt32(this.lblTareNumber.Text.Trim());
                            }
                        }
                        else
                        {
                            dtRow["NetWt"] = 0 -
                               Convert.ToInt32(this.lblTareNumber.Text.Trim());
                        }
                    }
                    else
                    {
                        dtRow["GrossWt"] = this.manualWt;

                        if (!string.IsNullOrEmpty(this.manualWt))
                        {
                            //Need to Cross check this in the firts hour of 30th May 2013 Morning by Ravi K
                            //as per the scrutiny done on 29th May 2013.                            

                            //Added if condition by Ravi K to show Net Wt. as Zero when the Tare wt. 
                            //= gross weight and the cart is to be considered as zero as on 29th May 2013
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Added if condition by Ravi K to Validate when the user Clicks on "Not Empty"  
                                //Button when gross weight is greater than the tare wt. by less than 10 lbs
                                //and the net wt. is not to be considered as zero as on 05th Jun 2013.
                                if (VC.ToInt32(this.manualWt) > VC.ToInt32(this.lblTareNumber.Text.Trim())
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    dtRow["NetWt"] = Convert.ToInt32(this.manualWt) -
                                   Convert.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                                else
                                {

                                    dtRow["NetWt"] = 0;  // this.lblNetNumber.Text;
                                    dtRow["GrossWt"] = this.lblTareNumber.Text.Trim();

                                    if (dtRow["NetWt"].ToString() == "0")
                                    {
                                        dtRow["Description"] = ">>>Empty Cart<<<";
                                    }
                                }
                            }
                            else
                            {
                                dtRow["NetWt"] = Convert.ToInt32(this.manualWt) -
                                    Convert.ToInt32(this.lblTareNumber.Text.Trim());
                            }

                        }
                        else
                        {
                            dtRow["NetWt"] = 0 -
                               Convert.ToInt32(this.lblTareNumber.Text.Trim());
                        }
                    }

                    dtRow["CustomerDivisionID"] = this.customerDivisionID;
                    dtRow["DateTimeProcessed"] = DateTime.Now.ToString("MM/dd/yyyy H:mm");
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
                    objIncomingSoilTemp.LinenTypeID = this.linenTypeID;
                    objIncomingSoilTemp.CustomerID = this.customerID;
                    objIncomingSoilTemp.Customer = this.btnSelectCustomer.Text.Trim();
                    objIncomingSoilTemp.CustomerDivision = this.btnSelectCustomerDivision.Text.Trim().Replace("&&", "&");

                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        objIncomingSoilTemp.HumanReadableCartID =
                            Convert.ToInt32(this.txtCartID.Text.Trim());
                    }
                    else
                    {
                        //Need to Check and implement valdidation to avoid the cartID being sent as zero
                        //as on 29th May 2013
                        objIncomingSoilTemp.HumanReadableCartID = 0;
                        this.HaltTCIS(this.txtCartID.Text.Trim());
                        return;
                    }

                    objIncomingSoilTemp.CartColor = this.lblCartColor.Text.Trim();

                    if (!isWeightEnteredManually)
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.grossWeight)))
                        {

                            objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.grossWeight);
                            //Written By Ravi K on 29th May 2013 for storing the Netwt as zero when the Manual weight is greater
                            //or lesser than tare weight by 10 lbs.

                            //Modified By Ravi K on 29th May 2013 as the previous condition has only one validation
                            // for Gross wt.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                 || (VC.ToInt32(this.grossWeight) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {

                                if ((VC.ToInt32(this.grossWeight) > VC.ToInt32(this.lblTareNumber.Text.Trim()))
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    objIncomingSoilTemp.NetWt =
                                    Convert.ToDecimal(Convert.ToDecimal(this.grossWeight) -
                                    Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                                }
                                else
                                {
                                    objIncomingSoilTemp.NetWt = 0;
                                    objIncomingSoilTemp.GrossWt = Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                                }
                            }
                            else
                            {
                                objIncomingSoilTemp.NetWt =
                            Convert.ToDecimal(Convert.ToDecimal(this.grossWeight) -
                            Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                            }
                        }
                        else
                        {
                            //Assigned the Tare Wt. as per the DB entries observed stored Gross weight = 0
                            objIncomingSoilTemp.GrossWt = Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(this.manualWt)))
                        {
                            objIncomingSoilTemp.GrossWt = Convert.ToInt32(this.manualWt);

                            //Written By Ravi K on 29th May 2013 for storing the Netwt as zero when the Manual weight is greater
                            //or lesser than tare weight by 10 lbs.
                            //Changed the below condition to -13 by Ravi K on 11th July 2013 as per the skype conv.
                            if ((VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) + 10)
                                || (VC.ToInt32(this.manualWt) <= VC.ToInt32(this.lblTareNumber.Text.Trim()) - 13))
                            {
                                //Added by Ravi to calculate the Net wt. when the User Clicks on "Not Empty" Button 
                                //in the Empty Cart Confirmation Message Box. on 05th Jun 2013
                                if (VC.ToInt32(this.manualWt) > VC.ToInt32(this.lblTareNumber.Text.Trim())
                                    && (this.drWeightValidationResult == DialogResult.Cancel))
                                {
                                    objIncomingSoilTemp.NetWt =
                                    Convert.ToDecimal(Convert.ToDecimal(this.manualWt) -
                                    Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                                }
                                else
                                {
                                    objIncomingSoilTemp.NetWt = 0;
                                    objIncomingSoilTemp.GrossWt = VC.ToInt32(this.lblTareNumber.Text.Trim());
                                }
                            }
                            else
                            {
                                objIncomingSoilTemp.NetWt =
                            Convert.ToDecimal(Convert.ToDecimal(this.manualWt) -
                            Convert.ToDecimal(this.lblTareNumber.Text.Trim()));
                            }
                        }
                        else
                        {
                            objIncomingSoilTemp.GrossWt = 0;
                        }
                    }

                    objIncomingSoilTemp.TareWt =
                           Convert.ToDecimal(this.lblTareNumber.Text.Trim());
                    objIncomingSoilTemp.CustomerDivisionID = this.customerDivisionID;
                    objIncomingSoilTemp.DateTimeProcessed = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy H:mm"));
                    objIncomingSoilTemp.SeqSave = 0;
                    objIncomingSoilTemp.MachineReadableCartID = this.rfidData;
                    objIncomingSoilTemp.IsCartManuallyEntered = this.isCartManuanlyEntered;
                    //Written By Ravi K on 21st Jun 2013 for Generateing a CCT number for IncomingSoil
                    //CCT Print.
                    int incomingSoilCCTNumber = BL.IncomingSoil.GetMaxISCCTNumber();
                    objIncomingSoilTemp.SRTNumber = incomingSoilCCTNumber;
                    BL.IncomingSoil.IncomingSoilTempInsert(objIncomingSoilTemp);


                    //inserting the header temp fileds in table

                    //BO.IncomingSoilTempHeaderNew objHeaderTemp = new BO.IncomingSoilTempHeaderNew();
                    //objHeaderTemp.ArchiveDate = "";
                    //objHeaderTemp.CartsLeftBehind = 0;
                    //objHeaderTemp.CustomerID = this.customerID;
                    //objHeaderTemp.DateTimeProcessed = DateTime.Now.ToShortDateString();
                    //objHeaderTemp.DriverID = Convert.ToInt32(this.cboDriver.SelectedValue);
                    //objHeaderTemp.WeighmasterID = Convert.ToInt32(this.cboWeighmaster.SelectedValue);
                    //objHeaderTemp.IncomingSoilNumber = "";
                    //objHeaderTemp.IsArchive = false;
                    //objHeaderTemp.IsDeleted = false;
                    //objHeaderTemp.IsSoiledIn = false;
                    //objHeaderTemp.PickupDateTime = Convert.ToDateTime(this.dtpPickupDate.Value.ToShortDateString()).ToString();
                    //objHeaderTemp.PickupDateTimeAmPm = "";
                    //objHeaderTemp.SRTNumber = "";
                    //objHeaderTemp.TruckId = this.CboTruck.SelectedItem.ToString();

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



                    //Yogesh Gugale 6-June-2018 To log the soil receving cart
                    Classes.Log.WriteLog(sLogFilePath, txtCartID.Text, btnSelectCustomer.Text, "<Plant>", "SR-" + incomingSoilCCTNumber);
                }

                this.SetGrid();
                this.isEmptyConfirmationCounter = false;
                //Added by Ravi K on 21st Jun 2013 for opening the CCT for Incoming Soil.
                this.PrintIncomingSoilCCT(0);
                this.NextCartSettings();

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        private void grpCarts_Enter(object sender, EventArgs e)
        {

            
        }
        private void GetPlantNameFromTextFile()
        {
            //commenetd and added below by Umesh to change the file name
            //if (System.IO.File.Exists("C:\\tcis\\PCName.txt"))
            //{
            //    PlantName = File.ReadLines("C:\\tcis\\PCName.txt").ElementAtOrDefault(1);
            //}
            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {
                PlantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
            }


            _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);

            //if (_plantId == 0)
            //{
            //    Common.ShowMessage("Please Check the ThisPc.txt file");
            //}
            //else
            //{
            //    _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);
            //}
            if (PlantName == "")
            {
                Classes.Common.ShowMessage("Please Check the ThisPc.txt file");
            }
            else
            {
                _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);
            }
            //lblPlantName.Text = PlantName;

            btnPlantName.Text = PlantName;
        }

        private void dtpPickupDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                ResetTimeComboBox();
                //SetTimeComboBox();
                //this.ValidatePickupDateTimeSelection();
            }
            catch (Exception ex)
            {
                
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void ValidatePickupDateTimeSelection()
        {
            if (this.cboPickupTimeHrs.SelectedIndex >= 0)
            {
                if ((this.CustomerID != 0) && (!(string.IsNullOrEmpty(Convert.ToString(this.CustomerID)))))
                {
                    this.cboPickupTimeMins.SelectedIndex = 0;
                    if (!captureTimeDifference())
                    {
                        this.timeHrs = VC.ToInt32(this.cboPickupTimeHrs.Text.Trim());
                    }
                    else
                    {
                        MessageBox.Show("Please Rectify!!! The Delivery Time Selected is beyond 13 hrs.\n" +
                            "Cannot Proceed Until you Select the Correct Pickup Time!!!", "Pickup Time Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        ResetTimeComboBox();
                    }
                }
                else
                {
                    MessageBox.Show("Please Select a Customer", "Customer Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    ResetTimeComboBox();


                }
            }

        }

        private void ResetTimeComboBox()
        {
            this.cboPickupTimeMins.SelectedIndex = -1;
            this.cboPickupTimeHrs.SelectedIndex = -1;
        }

        private void cboPickupTimeMins_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ValidatePickupDateTimeSelection();
        }

        private void customComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.isMandatoryFiledsFilled();
        }

        //Added by Yogesh Gugale 12-April-2019 As per Richard inputs, want to change the existing truck number
        //Create a note pad file so in future, he can changed the truck numbers.
        private void FillComboTruckNumber()
        {
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            using (StreamReader sr = File.OpenText(sApplicationPath + "\\Truck Numbers.txt"))
            {
                CboTruck.Items.Add("<Select>");
                string s = String.Empty;
                while ((s = sr.ReadLine()) != null)
                {
                    CboTruck.Items.Add(s);
                }
            }
            if (CboTruck.Items.Count > 0)
                CboTruck.SelectedIndex = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //if ((dgvPending.Rows.Count > 0) && (this.dgvPending.SelectedRows[0].Selected))
            //{
            //    this.PrintIncomingSoilCCT();
            //    this.txtBarCode.Select();
            //}
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //if ((dgvPending.Rows.Count > 0) && (this.dgvPending.SelectedRows[0].Selected))
            //{
            //    this.PrintIncomingSoilCCT();
            //    this.txtBarCode.Select();
            //}
        }

        private void timerSREntryTimeout_Tick(object sender, EventArgs e)
        {
            try
            {
                TimeSpan time = TimeSpan.FromSeconds(timeoutTimer--);
                DateTime dateTime = DateTime.Today.Add(time);
                string displayTime = dateTime.ToString("m:ss");
                lblTimeoutCountertext.Text = displayTime;
                if (timeoutTimer == 0)
                {
                    this.ignoreConfirmationAfterTimeout = true;
                    this.btnProcessSoilIn.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void ResetTimeoutTimer()
        {
            DataTable dt = BL.AutomationSettings.GetAutomationSettings();

            string ReportName = string.Empty;
            string ScheduledTime = string.Empty;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ReportName = dt.Rows[i]["ReportName"].ToString();
                ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();

                if (ReportName == "InactivityTimer")
                {
                    timeoutTimer = Convert.ToInt32(ScheduledTime);
                }
            }

            //timeoutTimer = 300;
            timerSREntryTimeout.Enabled = true;
            timerSREntryTimeout.Start();
        }

        private void SoilInProcessCartsNewForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void SoilInProcessCartsNewForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void chkHangerBar_CheckedChanged(object sender, EventArgs e)
        {
            //this.RunRFIDThreadForHangerBar();

            string ExistingTareWt = this.lblTareWt.Text;
            if (this.chkHangerBar.Checked)
            {
                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + 7).ToString();
                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + 7).ToString();
                
            }
            else
            {
                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - 7).ToString();
                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - 7).ToString();
            }

        }


        //private void RunRFIDThreadForHangerBar()
        //{
        //    if (!this.readingRFIDHangerBar)
        //    {
        //        //validation Added by Ravi K on 22nd July 2013 to Avoid the 
        //        //repetitive message due to unavailability of the port name
        //        //under settings.
        //        if (this.isPortConfigured)
        //        {
        //            // Get port name
        //            this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
        //                Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
        //                , true);

        //            //BackgroundWorker 
        //            if (bwReadRFIDHangerBar != null)
        //            {
        //                bwReadRFIDHangerBar.WorkerSupportsCancellation = true;
        //                bwReadRFIDHangerBar.CancelAsync();
        //                bwReadRFIDHangerBar.Dispose();
        //            }

        //            bwReadRFIDHangerBar = new BackgroundWorker();
        //            bwReadRFIDHangerBar.DoWork += new DoWorkEventHandler(bwReadRFIDHangerBar_DoWork);
        //            bwReadRFIDHangerBar.RunWorkerCompleted +=
        //                new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
        //            bwReadRFID.RunWorkerAsync();
        //        }
        //    }
        //}

        //void bwReadRFIDHangerBar_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        //Added by Ravi K on 08th Aug 2013 to stop the background Worker process when port is not configured.
        //        if (isPortConfigured)
        //        {
        //            rfidPortHangerBar = BL.SystemSettings.SystemSettingsSelectValue(
        //                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

        //            if (!string.IsNullOrEmpty(rfidPortHangerBar))
        //            {
        //                do
        //                {

        //                    this.rfidDataHangerBar = this.ReadRFIDHangerBar();
        //                    //this.txtHangerBarcode.Text = this.rfidDataHangerBar;


        //                } while
        //                    ((this.isOpenedHangerBar)
        //                    && (string.IsNullOrEmpty(this.rfidDataHangerBar))
        //                    && (!this.readingRFIDHangerBar)
        //                    && (this.btnPause.Text == "II &Pause"));
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        //void bwReadScaleWtHangerBar_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        this.RunRFIDThreadForHangerBar();
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}

        //private string ReadRFIDHangerBar()
        //{
        //    this.readingRFID = true;
        //    //this.isCartManuanlyEntered = true;
        //    rfidData = "";

        //    // Start - While providing new build comment following code
        //    //this.isCartManuanlyEntered = false;
        //    //rfidData = "0103C7EFAB";
        //    //rfidData = "0103C5D0E1";
        //    //rfidData = "0104DB9B25";
        //    //rfidData = "0103963578";
        //    //rfidData = "0103C5D58C";
        //    //rfidData = "0103C5DE02";
        //    //rfidData = "0104DB3F92";
        //    //rfidData = "0104DB9815";
        //    //rfidData = "0103C5D475";
        //    //rfidData = "0103C5E19F";
        //    //rfidData = "0104DB6CD1";
        //    //rfidData = "0103C5E19F";
        //    //rfidData = "0104DB6CD1";
        //    //rfidData = "0103951FFF";
        //    //rfidData = "0103951FFE";
        //    //rfidData = "1300483462";
        //    // End - While providing new build comment following code

        //    if (!string.IsNullOrEmpty(rfidPort))
        //    {
        //        try
        //        {
        //            if (serialPortRFID != null)
        //            {
        //                if (serialPortRFID.IsOpen)
        //                {
        //                    serialPortRFID.Close();
        //                }
        //            }

        //            serialPortRFID = new SerialPort(rfidPort, 9600, Parity.None, 8);

        //            if (!serialPortRFID.IsOpen)
        //            {
        //                serialPortRFID.Open();
        //                rfidDataHangerBar = serialPortRFID.ReadLine();
        //            }
        //            else
        //            {
        //                serialPortRFID.Close();
        //                serialPortRFID.Open();
        //                rfidDataHangerBar = serialPortRFID.ReadLine();
        //            }

        //            this.isCartManuanlyEntered = false;
        //        }
        //        catch (Exception ex)
        //        {
        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //        }
        //        finally
        //        {
        //            serialPortRFID.Close();
        //            serialPortRFID.Dispose();
        //        }
        //    }
        //    else
        //    {
        //        //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
        //        //status for the system running TCIS.               
        //        bool isRFIDAvailable = false;

        //        List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
        //        BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

        //        if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
        //        {
        //            isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
        //        }

        //        if (!isRFIDAvailable)
        //        {
        //            //if (MessageBox.Show("This PC Does NOT have a RFID Capability",
        //            //    "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        //            //{
        //            this.isPortConfigured = false;
        //            //}
        //        }
        //    }

        //    this.readingRFID = false;

        //    return rfidData;
        //}

        private void startTimer()
        {

            this.timerSREntryTimeout.Enabled = true;
            //Added by Umesh on 11/01/2023
            DataTable dt = BL.AutomationSettings.GetAutomationSettings();

            string ReportName = string.Empty;
            string ScheduledTime = string.Empty;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ReportName = dt.Rows[i]["ReportName"].ToString();
                ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();

                if (ReportName == "InactivityTimer")
                {
                    timeoutTimer = Convert.ToInt32(ScheduledTime);
                }
            }

            TimeSpan time = TimeSpan.FromSeconds(timeoutTimer);
            DateTime dateTime = DateTime.Today.Add(time);
            string displayTime = dateTime.ToString("m:ss");
            lblTimeoutCountertext.Text = displayTime;


        }

        private void chkHangerBarcodeNew_CheckedChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(this.txtHangerBarcodeValue,string.Empty);
            this.isHangerWeightAddedinCart = false;
            lblHangerWeight.Text = "";
            if (chkHangerBarcodeNew.Checked)
            {
                //commented by Umesh for testing
                this.RunRFIDThread_forHangerBarcode();
                this.txtHangerBarcodeValue.Enabled = true;
                this.txtHangerBarcodeValue.Focus();
            }
            else
            {
                this.lblHangerBarWeight.Text = "";
                this.lblHangerbarLine.Text = "";
                this.txtHangerBarcodeValue.Text = "";             
                this.txtHangerBarcodeValue.Enabled = false;
                string ExistingTareWt = this.lblTareWt.Text;
                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                this.iPortableHangerBarWeight = 0;                        
            }

            //Code - after selecting the hanger bar. add weight in Tare weight
            //string ExistingTareWt = this.lblTareWt.Text;
            //if (this.chkHangerBar.Checked)
            //{
            //    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + 7).ToString();
            //    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + 7).ToString();

            //}
            //else
            //{
            //    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - 7).ToString();
            //    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - 7).ToString();
            //}

            // 


        }
          /// <summary>
        /// Created By: Umesh W.     Date:27th Jan 2024
        /// Remarks: for scanning the hanger barcode.
        /// </summary>
        private void RunRFIDThread_forHangerBarcode()
        {
            
            if (!this.readingRFID_HangerBarcode)
            {
                //validation Added by Ravi K on 22nd July 2013 to Avoid the 
                //repetitive message due to unavailability of the port name
                //under settings.
                //if (this.isPortConfigured)
                //{
                    // Get port name
                    this.rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);


                    //BackgroundWorker 
                    if (bwReadRFID_HangerBarcode != null)
                    {
                        bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_HangerBarcode.CancelAsync();
                        bwReadRFID_HangerBarcode.Dispose();
                    }

                    bwReadRFID_HangerBarcode = new BackgroundWorker();
                    bwReadRFID_HangerBarcode.DoWork += new DoWorkEventHandler(bwReadRFID_HangerBarcode_DoWork);
                    bwReadRFID_HangerBarcode.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bwReadRFID_HangerBarcode_RunWorkerCompleted);
                    bwReadRFID_HangerBarcode.RunWorkerAsync();
                //}
            }
            else
            {
                this.rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                       Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                       , true);

                

                //BackgroundWorker 
                if (bwReadRFID_HangerBarcode != null)
                {
                    bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                    bwReadRFID_HangerBarcode.CancelAsync();
                    bwReadRFID_HangerBarcode.Dispose();
                }

                bwReadRFID_HangerBarcode = new BackgroundWorker();
                bwReadRFID_HangerBarcode.DoWork += new DoWorkEventHandler(bwReadRFID_HangerBarcode_DoWork);
                bwReadRFID_HangerBarcode.RunWorkerCompleted +=
                    new RunWorkerCompletedEventHandler(bwReadRFID_HangerBarcode_RunWorkerCompleted);
                bwReadRFID_HangerBarcode.RunWorkerAsync();
            }
        }

        /// <summary>
        /// Generated new event to start reading RFID of hanger bar
        /// Created By  : Umesh W.    Date : 28-Jan-24
        /// Remarks: Added if condition to Check the RFId Port Configured
        ///          and the if the RFID Port is not null.
        /// </summary>
        void bwReadRFID_HangerBarcode_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Added by Ravi K on 08th Aug 2013 tto stop the background Worker process when port is not configured.
                //if (isPortConfigured)
                //{
                    rfidPort_HangerBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);


                    if (!string.IsNullOrEmpty(rfidPort_HangerBarcode))
                    {
                        do
                        {

                            this.rfidData_HangerBarcode = this.ReadRFID_HangerBarcode();

                            //if (this.isHangerBarManuanlyEntered)
                            //{
                            //    //if (!isWeightManualyEntered)
                            //    //{
                            //        //if (!readingWeight_CartID)
                            //        //{
                            //        //    this.CancelRFIDThread();
                            //        //    this.grossWeight = this.GetScaleWeight();
                            //        //}
                            //    //}

                            //    //if (this.grossWeight == 0)
                            //    //{
                            //    //    this.rfidData_CartID = this.ReadRFID();
                            //    //}
                            //    //Written by Ravi K on 29th Aug 2013 to cancel RFID Thread
                            //    //as per the reflection of Comm. Failure when CP is Opened 
                            //    //through CS - New.
                            //    if (this.grossWeight == 0)
                            //    {
                            //        this.rfidData_CartID = this.ReadRFID();
                            //    }
                            //    //else
                            //    //{
                            //    //    this.CancelRFIDThread();
                            //    //    return;
                            //    //}
                            //}
                            //else
                            //{
                            //    this.rfidData_CartID = this.ReadRFID();
                            //}

                        } while
                            ((this.isOpened_HangerBarcode)
                            && (this.isHangerBarManuanlyEntered)
                            && (string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                            && (!this.readingRFID_HangerBarcode)
                            && (this.btnPause.Text == "II &Pause"));
                    }
                //}
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "bwReadRFID_HangerBarcode_DoWork");
            }
        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Ravi K        Date : 22nd July 2013
        /// Mod Reason  : Changed the Message Box to Confirmation Box 
        ///               to allow the user to confirm and avoid the 
        ///               repetitive display of the message box  requesting the 
        ///               port name configuration.
        /// </summary>  
        private string ReadRFID_HangerBarcode()
        {
            this.readingRFID_HangerBarcode = true;
            //this.isCartManuanlyEntered = true;
            rfidData_HangerBarcode = "";

            // Start - While providing new build comment following code
            //this.isCartManuanlyEntered = false;
            //rfidData_CartID = "0103C7EFAB";
            //rfidData_CartID = "0103C5D0E1";
            //rfidData_CartID = "0104DB9B25";
            //rfidData_CartID = "0103963578";
            //rfidData_CartID = "0103C5D58C";
            //rfidData_CartID = "0103C5DE02";
            //rfidData_CartID = "0104DB3F92";
            //rfidData_CartID = "0104DB9815";
            //rfidData_CartID = "0103C5D475";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103C5E19F";
            //rfidData_CartID = "0104DB6CD1";
            //rfidData_CartID = "0103951FFF";
            //rfidData_CartID = "0103951FFE";
            //rfidData_CartID = "1300483462";
            //rfidData_HangerBarcode = "B1234";
            // End - While providing new build comment following code

            if (!string.IsNullOrEmpty(rfidPort_HangerBarcode))
            {
                try
                {
                    if (serialPortRFID_HangerBarcode != null)
                    {
                        //commented by umesh for manual testing on 18/01/2024
                        if (serialPortRFID_HangerBarcode.IsOpen)
                        {
                            serialPortRFID_HangerBarcode.Close();
                        }
                    }


                    serialPortRFID_HangerBarcode = new SerialPort(rfidPort_HangerBarcode, 9600, Parity.None, 8);


                    //commented by umesh on 28/01/2024 for testing maually
                    if (!serialPortRFID_HangerBarcode.IsOpen)
                    {
                        serialPortRFID_HangerBarcode.Open();
                        rfidData_HangerBarcode = serialPortRFID_HangerBarcode.ReadLine();
                    }
                    else
                    {
                        serialPortRFID_HangerBarcode.Close();
                        serialPortRFID_HangerBarcode.Open();
                        rfidData_HangerBarcode = serialPortRFID_HangerBarcode.ReadLine();
                    }

                    this.isHangerBarManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, "ReadRFID_HangerBarcode");
                }
                finally
                {
                    //commented by umesh on 28/01/2024 for testing manually
                    serialPortRFID_HangerBarcode.Close();
                    serialPortRFID_HangerBarcode.Dispose();
                }
            }
            else
            {

                
                //written by Ravi K on 21st Oct 2013 to know the RFID Availability 
                //status for the system running TCIS.               
                bool isRFIDAvailable = false;

                List<Entities.GetAllAllottedResourcesView> objGetResourceStatus =
                BL.SystemSettings.GetResourceStatusbyResourceIDandPCID(VC.ToInt32(this.machineID), 2);

                if ((!(objGetResourceStatus != null) && (objGetResourceStatus.Count > 0)))
                {
                    isRFIDAvailable = VC.ToBoolean(objGetResourceStatus[0].isAvailable);
                }

                if (!isRFIDAvailable)
                {
                    //if (MessageBox.Show("This PC Does NOT have a RFID Capability",
                    //    "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    //{
                    this.isPortConfigured = false;
                    //}
                }
            }

            this.readingRFID_HangerBarcode = false;

            return rfidData_HangerBarcode;
        }

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Umesh W.    Date : 28-Jan-2024
        /// </summary>
        void bwReadRFID_HangerBarcode_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                
                this.CancelRFIDThread_HangerBarcode();
                this.PerformAfterGettingRFIDCode_HangerBarcode(sender, e, true);
            }
            catch (Exception ex) 
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CancelRFIDThread_HangerBarcode()
        {
            try
            {
                
                if (bwReadRFID_HangerBarcode != null)
                {
                    if (this.bwReadRFID_HangerBarcode.IsBusy)
                    {
                        bwReadRFID_HangerBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_HangerBarcode.CancelAsync();
                        bwReadRFID_HangerBarcode.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                //commented by umesh on 28/01/2024 for manual testing
                this.serialPortRFID_HangerBarcode.Close();
                this.serialPortRFID_HangerBarcode.Dispose();
                GC.Collect();
            }
        }

        public void InfoMessageHangerID(String info)
        {
            if (txtHangerBarcodeValue.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageHangerID);
                txtHangerBarcodeValue.Invoke(method, new object[] { info });
            }

            txtHangerBarcodeValue.Text = info;
            this.isHangerBarManuanlyEntered = false;

            this.txtHangerBarcodeValue.Select();
        }

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode_HangerBarcode(object sender, EventArgs e, bool flag)
        {
            try
            {
                
                if ((!string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                    && (this.rfidData_HangerBarcode != this.preservedRfidData_HangerBarcode))
                {

                    
                    //int humanReadableCartID = 0;
                    string hangerBrcodeValue = "";

                    string data = this.rfidData_HangerBarcode.TrimEnd('\r');

                    this.transponderCode_HangerBarcode = data;

                    this.txtHangerBarcodeValue.Text = data;


                    bool isCodeValid = Classes.Common.IsTransponderCode_HangerBarcodeValid(data);


                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckHangerIdIdIsExists(data))
                        {

                            hangerBrcodeValue = data;

                            this.InfoMessageHangerID(hangerBrcodeValue);

                            this.txtHangerBarcodeValue.Focus();

                        }

                        else
                        {
                            MessageBox.Show("Hanger bar "+txtHangerBarcodeValue.Text + " does not exist.");
                        }
                      

                       
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        //this.btnSelectCartID.Select();
                       
                        this.RunRFIDThread_forHangerBarcode();
                       
                    }
                }
                else
                {

                    
                    if (!string.IsNullOrEmpty(this.preservedRfidData_HangerBarcode))
                    {
                        if (!string.IsNullOrEmpty(this.rfidData_HangerBarcode))
                        {
                            this.txtHangerBarcodeValue.Text = this.rfidData_HangerBarcode;
                        }

                        //if (this.dgvPendingManifest.Rows.Count > 0)
                        //{
                        //    if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
                        //        == this.rfidData_HangerBarcode)
                        //    {
                        //        MessagePopup objMessagePopup = new MessagePopup();
                        //        objMessagePopup.MessageText = "This cart was the most recent one processed.";
                        //        objMessagePopup.TimerInterval = 7000;
                        //        objMessagePopup.ShowDialog();
                        //        this.VisibleCart(false, 0, false);
                        //        this.txtCartID.Text = string.Empty;
                        //        this.txtCartID.ForeColor = Color.Black;
                        //        this.lblRFIDCode1.Text = string.Empty;
                        //        this.isCartManuanlyEntered = true;
                        //        this.rfidData_HangerBarcode = string.Empty;
                        //    }

                        //    this.RunRFIDThread_forCartId();
                        //    //Added by Ravi K on 23rd Sep 2013
                        //    //this.RunBarcodeThread();
                        //}
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "PerformAfterGettingRFIDCode_HangerBarcode");
            }
        }

        /// <summary>
        /// Function calls create cart form if user want to create new cart 
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By : Ravi K        Date : 13th Aug 2013
        /// Mod Reason  : Added if condition to validate the user credentials for 
        ///               creating a cart.
        /// </summary>        
        /// <param name="operation">To pass it to create cart form for further opeation</param>
        private void CallCreateHangerBarForm(Enums.OperationEnum operation)
        {
            HangerBarEditorForm objHangerBarEditorForm = new HangerBarEditorForm();
            objHangerBarEditorForm.HangerBarcode = txtHangerBarcodeValue.Text;
            objHangerBarEditorForm.ShowDialog();

            this.drResult = objHangerBarEditorForm.DrResult;

            if (objHangerBarEditorForm.DrResult == System.Windows.Forms.DialogResult.OK)
            {
                this.txtHangerBarcodeValue.Text = VC.ToString(objHangerBarEditorForm.HangerBarcode);
                
            }
        }

        private bool OnHangerBarcodeLeave()
        {




            return true;
        }

        private void btnReprintLastCCT_Click(object sender, EventArgs e)
        {
            this.openSRTReprintScreen();
        }

        private void openSRTReprintScreen()
        {
            RePrintSRTForm objReprint = new RePrintSRTForm();
            objReprint.ShowDialog();

            this.lastIncomingSoilNumberToPrint = objReprint.IncomingSoilDtlID;

            if (!string.IsNullOrEmpty(lastIncomingSoilNumberToPrint))
            {
                this.PrintIncomingSoilCCT(3);
            }


        }

        private void EnableOrDisableControlsBasedOnMandatoryFields(bool flag)
        {
            //this.txtCartID.Enabled = flag;
            //this.txtBarCode.Enabled = flag;
            this.chkHangerBarcodeNew.Enabled = flag;
            //this.txtHangerBarcodeValue.Enabled = flag;
            this.btnManualWtEntry.Enabled =flag;
            this.btnScale.Enabled = flag;
            this.btnNextCart.Enabled = flag;
            this.btnClose.Enabled = flag;
            this.btnProcessSoilIn.Enabled = flag;
            this.btnChangeDivision.Enabled = flag;
            this.btnPrintISCCT.Enabled = flag;
            this.btnEmptyCart.Enabled = flag;
            //this.btnOtherItems.Enabled = flag;

        }

        private bool isMandatoryFiledsFilled()
        {
            bool flag=  true;
            if (this.cboPickupTimeHrs.SelectedIndex == 0)
            {
              flag= false;
            }
            else if(this.cboWeighmaster.SelectedIndex == 0)
            {
                flag = false ;
            }
            else if ((this.cboDriver.SelectedIndex == 0))
            {              flag= false;

            }
            else if((this.CboTruck.SelectedIndex ==0))
            {              flag= false;

            }

            EnableOrDisableControlsBasedOnMandatoryFields(flag);
            return flag;
        }

        private void txtHangerBarcodeValue_Leave(object sender, EventArgs e)
        {
            if (IsHangerBarIdValid())
            {
                if (!this.CheckHangerBarExists())
                {
                    ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
                   , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Hanger bar does not exist."
                   , Enums.MessageFormEnum.HangerBarDoesNotExists, 75, 25, 75, 25);
                    objMessageForm.TopMost = true;
                    objMessageForm.ShowDialog();

                    this.drResult = objMessageForm.DrResult;

                    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    {
                        this.CallCreateHangerBarForm(OperationEnum.Create);
                        this.AcceptHangerBarcodeIfValid();

                       
                    }
                    else
                    {
                        this.txtHangerBarcodeValue.Text = string.Empty;
                        this.txtHangerBarcodeValue.ForeColor = Color.Black;
                        this.isHangerBarManuanlyEntered = true;
                        this.txtHangerBarcodeValue.Select();
                        this.EnableButtons(false);
                    }

                    Cursor.Position = new Point(635, 595);
                    this.txtHangerBarcodeValue.Select();



                }
                else
                {
                    if (IsHangerBarIdManifested())
                    {


                        MessageBox.Show("This Hanger ID is pending for manifest!!", "Barcode Value Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                        this.chkHangerBarcodeNew.Enabled = true;
                        this.txtHangerBarcodeValue.Enabled = true;

                        this.txtHangerBarcodeValue.Select();
                    }
                    else
                    {
                        if (!this.isHangerWeightAddedinCart)
                        {
                            this.txtHangerBarcodeValue.Enabled = false;
                            this.EnableButtons(true);
                            //umesh:  adding the logic to increase cart tare weight by hanger weight

                            iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                            lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                            string ExistingTareWt = this.lblTareWt.Text;
                            if (this.chkHangerBarcodeNew.Checked)
                            {
                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                            }
                            else
                            {
                                this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                            }

                            this.isHangerWeightAddedinCart = true;

                        }

                    }
                }

            }
            else
            {
                if (this.txtHangerBarcodeValue.Text.Length > 0)
                {
                    MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                           MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                    this.txtHangerBarcodeValue.Text = string.Empty;
                    errorProvider.SetError(this.txtHangerBarcodeValue,
               "Please enter a Valid Barcode Value");
                    //this.txtHangerBarcodeValue.Select();
                    txtHangerBarcodeValue.Select();
                }
                else
                {
                    //MessageBox.Show("Please enter hanger Barcode", "Barcode Value Error",
                    //       MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    errorProvider.SetError(this.txtHangerBarcodeValue,
               "Please enter a Valid Barcode Value");
                    this.txtHangerBarcodeValue.Select();
                }
            }
        }

        private void SoilInProcessCartsNewForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.startTimer();
        }

        private void btnOtherItems_Click(object sender, EventArgs e)
        {

            OtherLinenDialogForm objDialog = new OtherLinenDialogForm();
            objDialog.Show();


            //IncomingSoilSelectOtherItem objIncomingSoilOtherItemsSelection = new IncomingSoilSelectOtherItem();
            //objIncomingSoilOtherItemsSelection.ShowDialog();

            //int typeId = objIncomingSoilOtherItemsSelection.OtherTypeId;
            //decimal weight = objIncomingSoilOtherItemsSelection.GrossWeight;

            //if (typeId != 0)
            //{
            //    DataRow dr = OtherItemsDetail.NewRow();
            //    dr["OtherItemTypeId"] = typeId;
            //    dr["GrossWeight"] = weight;
            //    dr["CustID"] = this.CustomerID;
            //    dr["CartID"] = this.humanReadableCartID;
            //    OtherItemsDetail.Rows.Add(dr);


            //    this.OtherTypeId = typeId;
            //    this.OtherTypeWt = weight;

            //    if (typeId == 1)
            //    {

            //        this.lblOtherItemDetails.Text = "+ DISCARD (" + weight + " Lbs.)";
            //    } m
            //    else if (typeId == 2)
            //    {
            //        this.lblOtherItemDetails.Text = "+ STAINS (" + weight + " Lbs.)";
            //    }
            //    else if (typeId == 3)
            //    {
            //        this.lblOtherItemDetails.Text = "+ TRASH (" + weight + " Lbs.)";
            //    }
            //    else if (typeId == 4)
            //    {
            //        this.lblOtherItemDetails.Text = "+ OTHER (" + weight + " Lbs.)";
            //    }

            //}

        }

        private void btnOtherItems_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnOtherItems.Enabled)
                {
                    this.btnOtherItems.BackColor = Color.PeachPuff;
                }
                else
                {
                    this.btnOtherItems.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void sendRetiredCartWarningMail()
        {
            try
            {
               

                DataSet dsProductionStatistics = new System.Data.DataSet();
                
                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.CustomerServiceRequest
                    , dsProductionStatistics, 0, 0, 0);


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
      , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.RetiredCartWarning;
                objReportViewerForm.CustomerID = this.customerID;
                objReportViewerForm.CustomerName = this.btnSelectCustomer.Text.Trim();
                objReportViewerForm.CreatedBy = TenderCareInformationSystemForm.UserName;
                objReportViewerForm.EventDescription = "Retired Cart Warning: #" + this.retiredCartId +" "+ DateTime.Now.ToString("yyyy/MM/dd HH:MM")+ "  Soil Receiving "+ this.txtISNumber.Text;
                objReportViewerForm.DeliveryDateTime = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters();
                objReportViewerForm.Show();
                objReportViewerForm.Hide();
                objReportViewerForm.createPDFandSendEmail();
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

                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();               

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }


        private void customButton1_Click(object sender, EventArgs e)
        {
           
        }

        private int GetTotalHangerBarWeight()
        {
            //int TotalWeight = 0;
            //foreach(DataRow dr in dtHangerBars.Rows){

            //    var cellValue = Convert.ToInt32(dr["Weight"].ToString());
            //    TotalWeight = TotalWeight + cellValue;

            //    string colorVisual =
            //        BL.Cart.GetRGBCartColor(Convert.ToInt32(this.txtCartID.Text.ToString()));

            //    colorVisual = BL.Cart.GetCartColor(Convert.ToInt32(this.txtCartID.Text.ToString()));
            //    using (TextWriter tw = new StreamWriter(sHangerBarLogFilePath, true))
            //    {
            //        tw.WriteLine(GetCurrentDateTimeAndUser() + " Driver - "+ this.cboDriver.SelectedText + " " + this.txtCartID.Text + " Cart ID " +  " Cart color - "+colorVisual  + "  Cost center -"+ this.btnSelectCustomerDivision.Text + " Customer - " + this.btnSelectCustomer.Text + " HB Scaled in " + dr["HangerBarcode"].ToString() + " HB Wt ." + Convert.ToInt32(dr["Weight"].ToString()));
            //        tw.WriteLine();
            //    }

            //    using (TextWriter tw = new StreamWriter(slogPath, true))
            //    {
            //        tw.WriteLine(GetCurrentDateTimeAndUser() + this.txtCartID.Text + " Cart ID " + "   HB Scaled in " + dr["HangerBarcode"].ToString() + " HB Wt ." + Convert.ToInt32(dr["Weight"].ToString()));
            //        tw.WriteLine();
            //    }

            //}

            //return TotalWeight;
            int TotalWeight = 0;
            foreach (DataRow dr in dtHangerBars.Rows)
            {
                var cellValue = Convert.ToInt32(dr["Weight"].ToString());
                TotalWeight = TotalWeight + cellValue;

                string colorVisual = BL.Cart.GetRGBCartColor(Convert.ToInt32(this.txtCartID.Text.ToString()));
                colorVisual = BL.Cart.GetCartColor(Convert.ToInt32(this.txtCartID.Text.ToString()));

                bool writeSuccessful = false;
                int retryAttempts = 3;
                while (!writeSuccessful && retryAttempts > 0)
                {
                    try
                    {
                        using (TextWriter tw = new StreamWriter(sHangerBarLogFilePath, true))
                        {
                            tw.WriteLine(GetCurrentDateTimeAndUser() + " Driver - " + this.cboDriver.SelectedText + " " + this.txtCartID.Text + " Cart ID " + " Cart color - " + colorVisual + " Cost center- " + this.btnSelectCustomerDivision.Text + ",Customer - " + this.btnSelectCustomer.Text + ",HB Scaled in " + dr["HangerBarcode"].ToString() + " HB Wt." + Convert.ToInt32(dr["Weight"].ToString()) + "Lbs.");
                            tw.WriteLine();
                        }

                        //using (TextWriter tw = new StreamWriter(slogPath, true))
                        //{
                        //    tw.WriteLine(GetCurrentDateTimeAndUser() + this.txtCartID.Text + " Cart ID " + "   HB Scaled in " + dr["HangerBarcode"].ToString() + " HB Wt ." + Convert.ToInt32(dr["Weight"].ToString()));
                        //    tw.WriteLine();
                        //}

                        writeSuccessful = true; // If no exception occurs, writing was successful
                    }
                    catch (IOException ex)
                    {
                        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                        // Log the exception or handle as necessary
                        // Optionally, you can wait for a short time before retrying
                        Thread.Sleep(1000); // Wait for 1 second before retrying
                        retryAttempts--;
                    }
                }

                if (!writeSuccessful)
                {
                    // Handle the case where retries are exhausted
                    throw new IOException("Failed to write to file after multiple attempts.");
                }



            }

            return TotalWeight;
        }
        private void AddHangerWeightIntoCartTareWeight()
        {

                iPortableHangerBarWeight = GetTotalHangerBarWeight();

                lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                List<Entities.Cart> objCart = new List<Entities.Cart>();
                objCart = BL.Cart.CartSelectSingle(VC.ToInt32(this.txtCartID.Text.Trim()));

                if ((objCart != null) && (objCart.Count > 0))
                {
                    this.lblTareNumber.Text = VC.ToString(objCart[0].TareWeight);
                    this.lblTareWt.Text = VC.ToString(objCart[0].TareWeight);

                }
                string ExistingTareWt = this.lblTareWt.Text;
                if (iPortableHangerBarWeight >0)
                {
                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                }
                else
                {
                    this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                    this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                }
            
        }
        private void btnAddHangerBars_Click(object sender, EventArgs e)
        {
            HangerBarSelectForm objForm = new HangerBarSelectForm(dtHangerBars,OperationEnum.Create);
            dtHangerBars = objForm.dtHangerBars;
            objForm.ShowDialog();

            AddHangerWeightIntoCartTareWeight();

           


        }

        private void btnAddHangerBars_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnAddHangerBars.Enabled)
                {
                    this.btnAddHangerBars.BackColor = Color.Cyan;
                }
                else
                {
                    this.btnAddHangerBars.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvPending_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 20)
            {
                //this.OpenHangerBarSelectionList();
            }
        }

        private void dgvPendingPickupCarts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnEmptyCart_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnEmptyCart.Enabled)
                {
                    this.btnEmptyCart.BackColor = Color.Tomato;
                }
                else
                {
                    this.btnEmptyCart.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void customButton1_Click_1(object sender, EventArgs e)
        {

        }


    }
}