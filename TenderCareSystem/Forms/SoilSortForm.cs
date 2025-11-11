using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
 
namespace TenderCareSystem.Forms
{
    public partial class SoilSortForm : Form
    {
        private CartDumpingOperationEnum operationMode; // Current operation mode for cart dumping
        private CartDumpingDialogForm objDialog; // Dialog form for cart dumping operations
        private int prevCustomer=0;
        private int custId;
        private string prevPickupNumber = string.Empty;
        private string currentPickupNumber = string.Empty;
        #region Variables
        private string machineID = string.Empty; // Machine identifier
        private string rfidPort = string.Empty; // RFID port configuration
        //private BackgroundWorker bwReadRFID; // Background worker for RFID reading
        private bool readingRFID = false; // Indicates if RFID is currently being read
        //private SerialPort serialPortRFID; // Serial port for RFID communication
        private string rfidData = string.Empty; // Data received from RFID

        // Variables for SRT Barcode reading
        private BackgroundWorker bwReadRFID_SRTBarcode;
        //private BackgroundWorker bwReadScaleWt_SRTBarcode;
        private bool readingRFID_SRTBarcode = false; // RFID reading flag for SRT
        //private bool readingWeight_SRTBarcode = false; // Weight reading flag for SRT
        private bool isCartManuanlyEntered = false; // Manual entry flag for cart
        private string rfidPort_SRTBarcode = string.Empty; // SRT RFID port
        private string rfidData_SRTBarcode = string.Empty; // SRT RFID data
        private string preservedRfidData_SRTBarcode = string.Empty; // Preserved SRT RFID data
        private SerialPort serialPortRFID_SRTBarcode = new SerialPort(); // SRT Serial port
        private int intCntr = 0; // Counter for operations
        private bool isPortConfigured = true; // Port configuration status
        private bool isWeightManualyEntered = false; // Manual weight entry flag
        private string transponderCode_SRTBarcode = string.Empty; // SRT transponder code

        // Variables for Cart ID reading
        private BackgroundWorker bwReadRFID_CartID;
        //private BackgroundWorker bwReadScaleWt_CartID;
        private bool isOpened_CartID = false; // Indicates if Cart ID reader is opened
        private bool readingRFID_CartID = false; // RFID reading flag for Cart ID
        private bool readingWeight_CartID = false; // Weight reading flag for Cart ID
        private string rfidPort_CartID = string.Empty; // Cart ID RFID port
        private string rfidData_CartID = string.Empty; // Cart ID RFID data
        private string preservedRfidData_CartID = string.Empty; // Preserved Cart ID RFID data
        private SerialPort serialPortRFID_CartID = new SerialPort(); // Cart ID Serial port
        private string transponderCode_HangerBarcode = string.Empty; // Hanger barcode transponder code
        #endregion

        public static bool IsManuallyEntered = false;

        public SoilSortForm()
        {
            InitializeComponent();
        }

        public SoilSortForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void SoilSortForm_Load(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboDivision, true, SelectAllEnum.Select, 0);
            this.InitializeDataGridView();
            this.clearPickUpLogGrid();
            //this.btnScan.PerformClick();
        }

        #region SRT methods


        public void ResolveCodeSmellIssue()
        {
            if (this.isCartManuanlyEntered || this.readingRFID || this.readingRFID || this.intCntr > 0 || this.isWeightManualyEntered
                ||  this.isOpened_CartID || this.readingWeight_CartID) { }

        }

        private string ReadRFID_SRTBarcode()
        {
            this.readingRFID_SRTBarcode = true;
            //this.isCartManuanlyEntered = true;
            //rfidData_SRTBarcode = "SRT248682";


            //commenting for the developement
            if (!string.IsNullOrEmpty(rfidPort_SRTBarcode))
            {
                try
                {
                    if (serialPortRFID_SRTBarcode != null)
                    {
                        if (serialPortRFID_SRTBarcode.IsOpen)
                        {
                            serialPortRFID_SRTBarcode.Close();
                        }
                    }

                    serialPortRFID_SRTBarcode = new SerialPort(rfidPort_SRTBarcode, 9600, Parity.None, 8);

                    if (!serialPortRFID_SRTBarcode.IsOpen)
                    {
                        serialPortRFID_SRTBarcode.Open();
                        rfidData_SRTBarcode = serialPortRFID_SRTBarcode.ReadLine();
                    }
                    else
                    {
                        serialPortRFID_SRTBarcode.Close();
                        serialPortRFID_SRTBarcode.Open();
                        rfidData_SRTBarcode = serialPortRFID_SRTBarcode.ReadLine();
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID_SRTBarcode.Close();
                    serialPortRFID_SRTBarcode.Dispose();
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

            this.readingRFID_SRTBarcode = false;

            return rfidData_SRTBarcode;
        }

        private string ReadRFID_CartID()
        {
            this.readingRFID_CartID = true;
            //this.isCartManuanlyEntered = true;
            rfidData_CartID = "";



            if (!string.IsNullOrEmpty(rfidPort_CartID))
            {
                try
                {
                    if (serialPortRFID_CartID != null)
                    {
                        if (serialPortRFID_CartID.IsOpen)
                        {
                            serialPortRFID_CartID.Close();
                        }
                    }

                    serialPortRFID_CartID = new SerialPort(rfidPort_CartID, 9600, Parity.None, 8);

                    if (!serialPortRFID_CartID.IsOpen)
                    {
                        serialPortRFID_CartID.Open();
                        rfidData_CartID = serialPortRFID_CartID.ReadLine();
                    }
                    else
                    {
                        serialPortRFID_CartID.Close();
                        serialPortRFID_CartID.Open();
                        rfidData_CartID = serialPortRFID_CartID.ReadLine();
                    }

                    this.isCartManuanlyEntered = false;
                }
                catch (Exception ex)
                {
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                }
                finally
                {
                    serialPortRFID_CartID.Close();
                    serialPortRFID_CartID.Dispose();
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

            this.readingRFID_CartID = false;

            return rfidData_CartID;
        }

        private void CancelRFIDThread_SRTBarcode()
        {
            try
            {
                if (bwReadRFID_SRTBarcode != null)
                {
                    if (this.bwReadRFID_SRTBarcode.IsBusy)
                    {
                        bwReadRFID_SRTBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_SRTBarcode.CancelAsync();
                        bwReadRFID_SRTBarcode.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "cart dumping issue");
            }
            finally
            {
                this.serialPortRFID_SRTBarcode.Close();
                this.serialPortRFID_SRTBarcode.Dispose();
                GC.Collect();
            }
        }

        private void PerformAfterGettingRFIDCode_SRTBarcode(object sender, EventArgs e, bool flag)
        {
            //lblScannedValue.Text = this.rfidData_SRTBarcode;

            try
            {
                if ((!string.IsNullOrEmpty(this.rfidData_SRTBarcode)))
                {

                    string data = this.rfidData_SRTBarcode.TrimEnd('\r');

                    bool isCodeValid = Classes.Common.IsSRTBarcodeValid(data);



                    if (isCodeValid)
                    {
                        string SRTNumber = data.Substring(data.Length - 6);

                        bool isSRTAvailable = Classes.Common.IsSRTAvailable(SRTNumber);

                        if (isSRTAvailable)
                        {

                            DataTable DtisSRTAlreadyDumped = BL.Cart.IsSRTAlreadyDumped(SRTNumber);

                            if (DtisSRTAlreadyDumped.Rows.Count > 0)
                            {

                                MessageBox.Show("Given Cart has been already dumped at " + DtisSRTAlreadyDumped.Rows[0]["UpdatedOn"].ToString());
                            }
                            else
                            {
                                this.textSRTBarcode.Text = "SRT-" + SRTNumber;

                                //this.textSRTBarcode.Enabled = false;

                                this.LoadSRTDetails(SRTNumber);

                                this.SetCurrentVariableValues();

                                bool checkFlag = checkIftheCustomerIsChanged();

                                if (checkFlag)
                                {
                                    // Show a message box with Ok and Cancel options
                                    DialogResult result = MessageBox.Show("All carts received have not been sorted.  Ok to change Customer?", "Confirmation", MessageBoxButtons.OKCancel);

                                    if (result == DialogResult.OK)
                                    {
                                        //this.btnUpdate.PerformClick();
                                        //this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);

                                        this.btnUpdate.PerformClick();
                                        this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);
                                        this.timer_autosave.Start();
                                    }
                                    else
                                    {
                                        // Handle Cancel action if needed
                                    }
                                }
                                else
                                {
                                    this.btnUpdate.PerformClick();
                                    this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);
                                    this.timer_autosave.Start();
                                    // Handle the case when the customer has not changed
                                }


                            }


                        }
                        else
                        {
                            MessageBox.Show("SRT-" + SRTNumber + " SRT Barcode is not available");
                        }


                    }
                    else
                    {
                        MessageBox.Show("SRT Barcode invalid. Try again.");
                        this.btnScan.Select();

                        this.RunRFIDThread_forSRTBarcode();
                        //Added by Ravi K on 23rd Sep 2013
                        //this.RunBarcodeThread();
                    }
                }

            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "cart dumping issue");
            }
        }


        public void LoadSRTDetails(string SRTNumber)
        {


            DataTable dt = BL.Cart.GetDetailsForGivenSRT(SRTNumber);

            if (dt.Rows.Count > 0)
            {
                SetDetailsFromDataRow(dt.Rows[0]);
            }
            else
            {
                MessageBox.Show(string.Format("SRT-{0} not found", SRTNumber));
            }
        }

        public void LoadSRTDetailsbyCartId(string cartId)
        {
            DataTable dt = BL.Cart.GetDetailsForGivenCartId(cartId);

            if (dt.Rows.Count > 0)
            {
                this.textSRTBarcode.Text = string.Format("SRT-{0}", dt.Rows[0]["SRTNumber"]);
                SetDetailsFromDataRow(dt.Rows[0]);
            }
            else
            {
                MessageBox.Show(string.Format("Cart #{0} not found", cartId));
            }
        }

        private void SetDetailsFromDataRow(DataRow row)
        {
            this.txtCartID.Text = row["HumanReadableCartID"].ToString();
        
            // CustId
            if (row["CustId"] != DBNull.Value)
            {
                string custIdStr = row["CustId"].ToString();
                int custId;
                if (int.TryParse(custIdStr, out custId))
                {
                    this.cboCustomer.SelectedValue = custId;
                }
                else
                {
                    MessageBox.Show("Invalid Customer ID .");
                }
            }
        
            // CustomerDivisionID
            if (row["CustomerDivisionID"] != DBNull.Value)
            {
                string divisionIdStr = row["CustomerDivisionID"].ToString();
                int divisionId;
                if (int.TryParse(divisionIdStr, out divisionId))
                {
                    this.cboDivision.SelectedValue = divisionId;
                }
                else
                {
                    MessageBox.Show("Invalid Customer Division ID .");
                }
            }
        
            // Weight
            if (row["Weight"] != DBNull.Value)
            {
                string weightStr = row["Weight"].ToString();
                decimal weight;
                if (decimal.TryParse(weightStr, out weight))
                {
                    this.txtWeight.Text = Math.Floor(weight).ToString();
                }
                else
                {
                    MessageBox.Show("Invalid weight .");
                }
            }
        
            // Plant ID and Date
            if (row["PlantId"] != DBNull.Value && row["DateTimeProcessed"] != DBNull.Value)
            {
                this.txtPlantId.Text = string.Format("Plant- {0} {1:MM/dd/yyyy HH:mm}",
                    row["PlantId"], Convert.ToDateTime(row["DateTimeProcessed"]));
            }
        }

        void bwReadRFID_SRTBarcode_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread_SRTBarcode();
                this.PerformAfterGettingRFIDCode_SRTBarcode(sender, e, true);
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "cart dumping issue");
                Classes.Common.DisplayError(ex);
            }
        }        

        //private async void cmdUpdateSRT_Click(object sender, EventArgs e)
        //{
        //    //string enteredText = this.textSRTBarcode.Text.Trim();
        //    //string SRTNumber = string.Empty;
        //    //string dcartId = string.Empty;
        //    //if (enteredText.Length > 6)
        //    //{
        //    //    SRTNumber = enteredText.Substring(enteredText.Length - 6);
        //    //    dcartId = txtCartID.Text.Trim();

        //    //    // Run the synchronous operation on a background thread
        //    //    await Task.Run(() => BL.Cart.UpdateSRTForCartDumping(SRTNumber, dcartId));

        //    //    MessageBox.Show("Updated Successfully");

        //    //    // Delay for 1 second before clearing controls and enabling them
        //    //    await Task.Delay(1000);

        //    //    ClearControls();
        //    //    EnableDisableControlBasedOnOperation(operationMode);
        //    //}
        //    //else
        //    //{
        //    //    MessageBox.Show("Please enter a valid SRT number");
        //    //}
        //}


        private void textSRTBarcode_Enter(object sender, EventArgs e)
        {
            //string enteredText = this.textSRTBarcode.Text;
            //if(enteredText.Length >6){

            //    string SRTNumber = enteredText.Substring(enteredText.Length - 6);

            //    this.LoadSRTDetails(SRTNumber);

            //    this.btnUpdate.Focus();
            //}

        }

        private void btnScan_Click(object sender, EventArgs e)
        {

            SetOperationMode();
            if (this.operationMode == CartDumpingOperationEnum.Automatic)
            {
                if (string.IsNullOrEmpty(this.rfidData_SRTBarcode))
                {
                    this.RunRFIDThread_forSRTBarcode();
                }

            }
            else if(this.operationMode == CartDumpingOperationEnum.Manual)
            {
                if (string.IsNullOrEmpty(this.rfidData_CartID))
                {
                    this.RunRFIDThread_forCartId();
                }
            }
            else if (this.operationMode == CartDumpingOperationEnum.Intermediate)
            {
                this.txtCartID.Enabled = true;
                this.textSRTBarcode.Enabled = false;
                this.txtCartID.Focus();
            }
        }

        private void SetCurrentVariableValues()
        {
            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue);
            if (this.textSRTBarcode.Text.Length > 6)
            {
                this.currentPickupNumber = BL.Cart.GetPickUpNumberFromSRT(this.textSRTBarcode.Text.ToString().Substring(this.textSRTBarcode.Text.ToString().Length - 6));
            }
        }

        private void textSRTBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string enteredText = this.textSRTBarcode.Text.Trim();


                if (enteredText.Length > 6)
                {

                    string SRTNumber = enteredText.Substring(enteredText.Length - 6);

                    bool isSRTAvailable = Classes.Common.IsSRTAvailable(SRTNumber);

                    if (isSRTAvailable)
                    {
                        DataTable DtisSRTAlreadyDumped = BL.Cart.IsSRTAlreadyDumped(SRTNumber);

                        if (DtisSRTAlreadyDumped.Rows.Count > 0)
                        {

                            MessageBox.Show("Given Cart has been already dumped at " + DtisSRTAlreadyDumped.Rows[0]["UpdatedOn"].ToString());
                        }
                        else
                        {
                            this.LoadSRTDetails(SRTNumber);

                            SetCurrentVariableValues();

                            bool checkFlag = checkIftheCustomerIsChanged();

                            if (checkFlag)
                            {
                                // Show a message box with Ok and Cancel options
                                DialogResult result = MessageBox.Show("All carts received have not been sorted.  Ok to change Customer?", "Confirmation", MessageBoxButtons.OKCancel);

                                if (result == DialogResult.OK)
                                {
                                    this.btnUpdate.PerformClick();
                                    this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);
                                    this.timer_autosave.Start();
                                }
                                else
                                {
                                    ClearControls();


                                    // Handle Cancel action if needed
                                }
                            }
                            else
                            {
                                this.btnUpdate.PerformClick();
                                this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);
                                this.timer_autosave.Start();
                                // Handle the case when the customer has not changed
                            }
                            //bool checkFlag = checkIftheCustomerIsChanged();

                            //this.btnUpdate.PerformClick();

                            //this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);

                            //this.timer_autosave.Start();

                        }
                    }
                    else
                    {
                        MessageBox.Show("Given SRT is not available");
                    }

                }
                else
                {
                    MessageBox.Show("The barcode is too short. Please enter a valid barcode.");
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string enteredText = this.textSRTBarcode.Text.Trim();
            string srtlog = string.Empty;

            try
            {
                if (enteredText.Length > 6)
                {
                    string SRTNumber = enteredText.Substring(enteredText.Length - 6);
                    string dSRTNumber = "SRT-" + SRTNumber;
                    string dCartId = this.txtCartID.Text.Trim();
                    string dCustomerName = this.cboCustomer.SelectedValue.ToString()=="0"?"":this.cboCustomer.Text.Trim();
                    string dCostCenter =this.cboDivision.SelectedValue.ToString()=="0"?"": this.cboDivision.Text.Trim();
                    string dNetWt = this.txtWeight.Text==""?"":this.txtWeight.Text + " Lbs.";
                    string dPlantId = this.txtPlantId.Text;

                    string PlantName = string.Empty;
                    if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
                    {
                        PlantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
                    }

                    int plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);

                    BL.Cart.UpdateSRTForCartDumping(SRTNumber, dCartId, plantId, dCustomerName, dCostCenter, dNetWt, dPlantId);

                    // Create the dialog form instance
                    objDialog = new CartDumpingDialogForm(dSRTNumber, dCartId, dCustomerName, dCostCenter, dNetWt, dPlantId,DateTime.Now);
                    objDialog.SRTNumber = dSRTNumber;
                    objDialog.CartId = dCartId;
                    objDialog.customerName = dCustomerName;
                    objDialog.CostCenter = dCostCenter;
                    objDialog.NetWt = dNetWt;

                    // Show the dialog form
                    objDialog.Show();

                    // Start the autosave timer
                    this.timer_autosave.Start();

                    // Log string formatting using concatenation
                    string customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(this.cboCustomer.SelectedValue.ToString()));
                    srtlog = DateTime.Now.ToString("MM/dd/yyyy HH:mm") + " _ Plant " + plantId + " _ Cart Id: #" +
                             txtCartID.Text.Trim() + ", Net: " +
                             txtWeight.Text.Trim() + " " + customerCode;

                    // Add the scanned cart to the list
                    this.listScannedCarts.Items.Add(srtlog);

                    //Updating the previous customer value
                    this.prevCustomer = this.custId;
                    this.prevPickupNumber = this.currentPickupNumber;



                    // Clear the input fields
                    ClearControls();
                }
                else
                {
                    MessageBox.Show("Please enter a valid SRT barcode");
                }
            }
            catch (Exception ex)
            {
                // Log the exception or show a message to the user
                MessageBox.Show("An error occurred: " + ex.Message);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "cart dumping issue");
                // Optionally log the error to a file or monitoring system
            }
        }
        private void timer_autosave_Tick(object sender, EventArgs e)
        {
            // Stop the timer
            timer_autosave.Stop();

            // Close the dialog form if it's still open
            if (objDialog != null && !objDialog.IsDisposed)
            {
                objDialog.Close();  // Close the dialog when the timer expires
                objDialog.Dispose(); // Dispose the dialog if you want to free resources
            }

            // Optionally trigger another action (like clicking the scan button)
            this.btnScan.PerformClick();
        }
        #endregion

        #region Methods for manual option

        private void RunRFIDThread_forSRTBarcode()
        {
            if (!this.readingRFID_SRTBarcode)
            {

                if (this.isPortConfigured)
                {

                    this.rfidPort_SRTBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);
                    //BackgroundWorker 
                    if (bwReadRFID_SRTBarcode != null)
                    {
                        bwReadRFID_SRTBarcode.WorkerSupportsCancellation = true;
                        bwReadRFID_SRTBarcode.CancelAsync();
                        bwReadRFID_SRTBarcode.Dispose();
                    }

                    bwReadRFID_SRTBarcode = new BackgroundWorker();
                    bwReadRFID_SRTBarcode.DoWork += new DoWorkEventHandler(bwReadRFID_SRTBarcode_DoWork);
                    bwReadRFID_SRTBarcode.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bwReadRFID_SRTBarcode_RunWorkerCompleted);
                    bwReadRFID_SRTBarcode.RunWorkerAsync();
                }
            }
        }

        private void RunRFIDThread_forCartId()
        {
            if (!this.readingRFID_CartID)
            {               
                if (this.isPortConfigured)
                {
                    this.rfidPort_CartID = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);
                    //BackgroundWorker 
                    if (bwReadRFID_CartID != null)
                    {
                        bwReadRFID_CartID.WorkerSupportsCancellation = true;
                        bwReadRFID_CartID.CancelAsync();
                        bwReadRFID_CartID.Dispose();
                    }

                    bwReadRFID_CartID = new BackgroundWorker();
                    bwReadRFID_CartID.DoWork += new DoWorkEventHandler(bwReadRFID_CartID_DoWork);
                    bwReadRFID_CartID.RunWorkerCompleted +=
                        new RunWorkerCompletedEventHandler(bwReadRFID_CartID_RunWorkerCompleted);
                    bwReadRFID_CartID.RunWorkerAsync();
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.RunRFIDThread_forSRTBarcode();
        }

        void bwReadRFID_SRTBarcode_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Added by Ravi K on 08th Aug 2013 tto stop the background Worker process when port is not configured.
                if (isPortConfigured)
                {
                    rfidPort_SRTBarcode = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    if (!string.IsNullOrEmpty(rfidPort_SRTBarcode))
                    {
                        this.rfidData_SRTBarcode = this.ReadRFID_SRTBarcode();
                        //    do
                        //    {

                        //      this.rfidData_SRTBarcode = this.ReadRFID_SRTBarcode();

                        //    } while
                        //        ((string.IsNullOrEmpty(this.rfidData_SRTBarcode))
                        //        && (!this.readingRFID_SRTBarcode));
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, "cart dumping issue");
            }
        }

        void bwReadRFID_CartID_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                //Added by Ravi K on 08th Aug 2013 tto stop the background Worker process when port is not configured.
                if (isPortConfigured)
                {
                    rfidPort_CartID = BL.SystemSettings.SystemSettingsSelectValue(
                            Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                    if (!string.IsNullOrEmpty(rfidPort_CartID))
                    {
                        this.rfidData_CartID = this.ReadRFID_CartID();
                        
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void PerformAfterGettingRFIDCode_CartID(object sender, EventArgs e, bool flag)
        {
            try
            {
                if ((!string.IsNullOrEmpty(this.rfidData_CartID))
                    && (this.rfidData_CartID != this.preservedRfidData_CartID))
                {
                    int humanReadableCartID = 0;

                    string data = this.rfidData_CartID.TrimEnd('\r');

                    this.txtCartID.Text = data;

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data);

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(data))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data);

                            if (humanReadableCartID != 0)
                            {
                                this.LoadSRTDetailsbyCartId(this.txtCartID.Text);
                            }

                        }

                        this.SetCurrentVariableValues();
                        this.LoadAllCartsWithPendingStatus(this.custId, this.currentPickupNumber);

                        this.txtCartID.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Given Cart id is not valid");
                        this.RunRFIDThread_forCartId();
                        //Added by Ravi K on 23rd Sep 2013
                        //this.RunBarcodeThread();
                    }
                }
                //else
                //{
                //    if (!string.IsNullOrEmpty(this.preservedRfidData_CartID))
                //    {
                //        if (!string.IsNullOrEmpty(this.rfidData_CartID))
                //        {
                //            this.txtCartID.Text = Convert.ToString(
                //                BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData_CartID));

                //            this.LoadSRTDetailsbyCartId(this.txtCartID.Text);
                //        }

                //    }
                //}
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        void bwReadRFID_CartID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                this.CancelRFIDThread_CartID();
                this.PerformAfterGettingRFIDCode_CartID(sender, e, true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CancelRFIDThread_CartID()
        {
            try
            {
                if (bwReadRFID_CartID != null)
                {
                    if (this.bwReadRFID_CartID.IsBusy)
                    {
                        bwReadRFID_CartID.WorkerSupportsCancellation = true;
                        bwReadRFID_CartID.CancelAsync();
                        bwReadRFID_CartID.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                this.serialPortRFID_CartID.Close();
                this.serialPortRFID_CartID.Dispose();
                GC.Collect();
            }
        }
       
        //private void rdo_Automatic_CheckedChanged(object sender, EventArgs e)
        //{
        //    setOperationMode();
        //    this.btnScan.PerformClick();

        //}

        //private void rdo_Manual_CheckedChanged(object sender, EventArgs e)
        //{
        //    setOperationMode();
        //    EnableDisableControlBasedOnOperation();
        //    this.btnScan.PerformClick();
        //}

        //private void EnableDisableControlBasedOnOperation()
        //{
        //    this.textSRTBarcode.Enabled = false;
        //    this.txtCartID.Enabled = true;
        //}

        //private void rdo_Automatic_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (rdo_Automatic.Checked)
        //    {
        //        HandleOperationModeChange(CartDumpingOperationEnum.Automatic);
        //    }
        //    else
        //    {
        //        HandleOperationModeChange(CartDumpingOperationEnum.Manual);
        //    }
        //}

        //private void rdo_Manual_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (rdo_Automatic.Checked)
        //    {
        //        HandleOperationModeChange(CartDumpingOperationEnum.Automatic);
        //    }
        //    else
        //    {
        //        HandleOperationModeChange(CartDumpingOperationEnum.Manual);
        //    } 
        //}

        //private void HandleOperationModeChange(CartDumpingOperationEnum selectedMode)
        //{
        //    // Set the operation mode based on the selected radio button
        //    operationMode = selectedMode;

        //    // Enable/Disable controls based on the selected operation mode
        //    EnableDisableControlBasedOnOperation(selectedMode);

        //    // Trigger the Scan button click event
        //    this.btnScan.PerformClick();
        //}

        //private void EnableDisableControlBasedOnOperation(CartDumpingOperationEnum operationMode)
        //{
        //    // Enable/Disable controls based on the operation mode
        //    switch (operationMode)
        //    {
        //        case CartDumpingOperationEnum.Automatic:
        //            this.textSRTBarcode.Enabled = true;  // Enable in Automatic mode
        //            this.txtCartID.Enabled = false;     // Disable in Automatic mode
        //            break;

        //        case CartDumpingOperationEnum.Manual:
        //            this.textSRTBarcode.Enabled = false; // Disable in Manual mode
        //            this.txtCartID.Enabled = true;      // Enable in Manual mode
        //            break;

        //        case CartDumpingOperationEnum.Intermediate:
        //            // Define behavior for Intermediate mode if applicable
        //            break;
        //    }
        //}

        private void rdo_Automatic_CheckedChanged(object sender, EventArgs e)
        {
            // Handle operation mode change when Automatic radio button is checked
            if (rdo_Automatic.Checked)
            {
                HandleOperationModeChange(CartDumpingOperationEnum.Automatic);
            }
        }

        private void rdo_Manual_CheckedChanged(object sender, EventArgs e)
        {
            // Handle operation mode change when Manual radio button is checked
            if (rdo_cartBarcode.Checked)
            {
                HandleOperationModeChange(CartDumpingOperationEnum.Manual);
            }
        }

        private void rdo_Intermediate_CheckedChanged(object sender, EventArgs e)
        {
            SetOperationMode();
        }  

        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string enteredText = this.txtCartID.Text.Trim();

                //if (enteredText.Length > 6)
                //{
                //    string SRTNumber = enteredText.Substring(enteredText.Length - 6);

                 bool isCodeValid = Classes.Common.IsTransponderCodeValid(enteredText);
                 if (isCodeValid)
                 {
                     if (BL.Cart.CheckMachineRedableIDExists(enteredText))
                     {

                         this.LoadSRTDetailsbyCartId(enteredText);

                         this.btnUpdate.PerformClick();

                         this.timer_autosave.Start();

                     }
                     else
                     {
                         MessageBox.Show("Given Cart Id is not valid");
                     }
                 }
                 else
                 {
                     MessageBox.Show("Given Cart Id is not valid");
                 }

                //}
                //else
                //{
                //    MessageBox.Show("The barcode is too short. Please enter a valid barcode.");
                //}

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void rdo_ManualCart_CheckedChanged(object sender, EventArgs e)
        {
            if (rdo_ManualCart.Checked)
            {
                HandleOperationModeChange(CartDumpingOperationEnum.Intermediate);
            }
        }


        #endregion

        private void SetOperationMode()
        {
            if (rdo_Automatic.Checked)
            {
                operationMode = CartDumpingOperationEnum.Automatic;
            }
            else if (rdo_cartBarcode.Checked)
            {
                operationMode = CartDumpingOperationEnum.Manual;
            }
            else if (rdo_ManualCart.Checked)
            {
                operationMode = CartDumpingOperationEnum.Intermediate;
            }

            // Enable/Disable controls based on the selected operation mode
            EnableDisableControlBasedOnOperation(operationMode);
        }

        private void HandleOperationModeChange(CartDumpingOperationEnum selectedMode)
        {
            // Set the operation mode based on the selected radio button
            operationMode = selectedMode;

            // Enable/Disable controls based on the selected operation mode
            EnableDisableControlBasedOnOperation(selectedMode);

            // Trigger the Scan button click event
            this.btnScan.PerformClick();
        }

        private void EnableDisableControlBasedOnOperation(CartDumpingOperationEnum operationMode)
        {
            // Enable/Disable controls based on the operation mode
            switch (operationMode)
            {
                case CartDumpingOperationEnum.Automatic:
                    this.textSRTBarcode.Enabled = true;  // Enable in Automatic mode
                    this.txtCartID.Enabled = false;      // Disable in Automatic mode
                    if (this.textSRTBarcode.Enabled) this.textSRTBarcode.Focus();
                    break;

                case CartDumpingOperationEnum.Manual:
                    this.textSRTBarcode.Enabled = false; // Disable in Manual mode
                    this.txtCartID.Enabled = true;       // Enable in Manual mode
                    if (this.txtCartID.Enabled) this.txtCartID.Focus();
                    break;

                case CartDumpingOperationEnum.Intermediate:
                    // Define behavior for Intermediate mode if applicable
                    // Example: Enable both fields or disable specific controls
                    this.textSRTBarcode.Enabled = true;  // Example behavior
                    this.txtCartID.Enabled = true;       // Example behavior
                    break;
            }
        }
        
        private void ClearControls()
        {
            textSRTBarcode.Text = string.Empty;
            txtCartID.Text = string.Empty;
            this.cboCustomer.SelectedIndex = -1;
            this.cboDivision.SelectedIndex = -1;
            this.txtWeight.Text = string.Empty;

            SetControlsEnabledState(true);
        }

        private void SetControlsEnabledState(bool isEnabled)
        {
            this.textSRTBarcode.Enabled = isEnabled;
            this.txtCartID.Enabled = isEnabled;
            this.txtWeight.Enabled = isEnabled;
            this.cboCustomer.Enabled = isEnabled;
            this.cboDivision.Enabled = isEnabled;

        }

        private bool checkIftheCustomerIsChanged()
        {
            if (this.prevCustomer != 0)
            {

                if(this.prevCustomer != this.custId)
                {
                    //MessageBox.Show("Customer has been changed.");
                    
                    if(checkIfCartsPendingForPreviousCustomer(this.prevCustomer,this.prevPickupNumber))
                    {                    
                        //MessageBox.Show("Carts are pending from previous customer");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return false;
        }

        private void ReloadPickUpSummary(int custId, string pickUpNumber)
        {
            string PickUpSummaryHeader = string.Empty;
            string pickUpSummaryCarts = string.Empty;
            string pickPupPendingCarts = string.Empty;
           DataTable dt = BL.Cart.PickUpSummaryDetails(custId, pickUpNumber);

           if (dt.Rows.Count > 0)
           {
               int penidngCarts = Convert.ToInt32(dt.Rows[0]["TotalCartCount"].ToString()) - Convert.ToInt32(dt.Rows[0]["PendingCartCount"].ToString());
               PickUpSummaryHeader = dt.Rows[0]["Abbreviation"].ToString() + "-" + dt.Rows[0]["DeliverToName"].ToString() + "-" + dt.Rows[0]["Division"].ToString();
               pickUpSummaryCarts = "Received " + dt.Rows[0]["TotalCartCount"].ToString() + "  " + dt.Rows[0]["DateTimeProcessed"].ToString();
               pickPupPendingCarts = penidngCarts + " of " + dt.Rows[0]["TotalCartCount"].ToString() + " to go";
              
           }

           this.lblPickupSummary.Text = PickUpSummaryHeader;
           this.lblPickUpSummaryDetail.Text = pickUpSummaryCarts;
           this.lblCartsPending.Text = pickPupPendingCarts;
        }

        private void LoadAllCartsWithPendingStatus(int custId, string pickUpNumber)
        {
            try
            {
                this.ReloadPickUpSummary(custId, pickUpNumber);

                // Load the data from the database
                DataTable dt = BL.Cart.LoadAllCartsWithPendingStatus(custId, pickUpNumber);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No carts found with pending status.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Initialize DataGridView only once
                InitializeDataGridView();
                dgvPickupSummary.Rows.Clear(); // Clear existing rows

                // Sort the DataTable by the dumped status (where dumped is true/false)
                var sortedRows = dt.AsEnumerable()
                                   .OrderBy(row => BL.Cart.CheckTheCartIsAlreadyDumpedByCartId(row["CartIds"].ToString(), pickUpNumber)) // Sort dumped carts first (descending)
                                   .ThenBy(row => row["CartIds"]) // Optionally, sort by Cart ID as a secondary criterion
                                   .CopyToDataTable();

                // Calculate the number of columns needed
                int rowsPerColumn = 7;
                int totalRows = sortedRows.Rows.Count;
                int columnCount = (int)Math.Ceiling((double)totalRows / rowsPerColumn);

                // Add columns only if they don't already exist
                if (dgvPickupSummary.Columns.Count < columnCount)
                {
                    for (int i = dgvPickupSummary.Columns.Count; i < columnCount; i++)
                    {
                        dgvPickupSummary.Columns.Add(string.Format("Carts{0}", i + 1), string.Format("Carts {0}", i + 1));
                    }
                }

                // Fill the DataGridView
                for (int i = 0; i < totalRows; i++)
                {
                    string cartId = sortedRows.Rows[i]["CartIds"].ToString();
                    bool isDumped = BL.Cart.CheckTheCartIsAlreadyDumpedByCartId(cartId, pickUpNumber);

                    // Determine the column and row index
                    int columnIndex = i / rowsPerColumn; // Column index based on the current row
                    int rowIndex = i % rowsPerColumn; // Row index within the column

                    // Add a new row if it doesn't exist
                    if (dgvPickupSummary.Rows.Count <= rowIndex)
                    {
                        dgvPickupSummary.Rows.Add(); // Add a new row to accommodate the new data
                    }

                    // Set the cell value
                    var cell = dgvPickupSummary.Rows[rowIndex].Cells[columnIndex];
                    cell.Value = cartId;

                    // Get and set the color based on the cart's RGB value
                    string colorVisual = BL.Cart.GetRGBCartColor(Convert.ToInt32(cartId));
                    if (!string.IsNullOrEmpty(colorVisual))
                    {
                        // Set the foreground (text) color based on the RGB value
                        var cellForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColor(colorVisual));

                        // Calculate perceived brightness of the background color to decide text color
                        var clrBackground = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColor(colorVisual));
                        int brightness = (int)(0.2126 * clrBackground.R + 0.7152 * clrBackground.G + 0.0722 * clrBackground.B); // Perceived brightness formula

                        // If the background color is too light, make the text black
                        if (brightness > 200) // If brightness > 200, it’s considered a light color
                        {
                            cell.Style.ForeColor = Color.Black; // Set black text for light backgrounds
                        }
                        else
                        {
                            cell.Style.ForeColor = Color.White; // Set white text for dark backgrounds
                        }
                    }

                    // Highlight and mark as "dumped" with a different background and bold text
                    if (isDumped)
                    {
                        // Set a different background color (gray) for dumped carts
                        cell.Style.BackColor = Color.Gray;
                        cell.Style.Font = new Font(dgvPickupSummary.Font, FontStyle.Bold); // Make text bold
                        cell.Style.ForeColor = Color.White; // Ensure white text on gray background for dumped carts
                    }
                    else
                    {
                        // Set the background color based on RGB
                        if (!string.IsNullOrEmpty(colorVisual))
                        {
                            var backgroundColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColor(colorVisual));
                            cell.Style.BackColor = backgroundColor; // Set background based on colorVisual
                        }
                        else
                        {
                            cell.Style.BackColor = Color.White; // Fallback to white if no color provided
                        }
                    }
                }

                // Optionally, adjust column widths for better readability
                foreach (DataGridViewColumn column in dgvPickupSummary.Columns)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., log the error)
                MessageBox.Show(string.Format("An error occurred while loading carts: {0}\n{1}", ex.Message, ex.StackTrace), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //private void InitializeDataGridView()
        //{
        //    // Clear any existing columns
        //    this.dgvPickupSummary.Columns.Clear();
        //}

        private void InitializeDataGridView()
        {
            // Clear any existing columns
            this.dgvPickupSummary.Columns.Clear();

            // Add the necessary columns
            this.dgvPickupSummary.Columns.Add("CartId", "Cart ID"); // First column for Cart IDs
        }

        private bool checkIfCartsPendingForPreviousCustomer(int custId,string pickUpNumber)
        {

            bool status = BL.Cart.CheckIfCartsPendingFromGivenCustomerAndPickupNumber(custId, pickUpNumber);

            return status;
        }

        private void clearPickUpLogGrid()
        {
            this.dgvPickupSummary.Rows.Clear();
            this.lblPickupSummary.Text = "Pick-up summary -";
            this.lblCartsPending.Text = "Carts pending";
        }

        private void CCTInfoBtn_Click(object sender, EventArgs e)
        {
            DataSet ds=Common.Inline_Process("select top 1 * from [SRTCartDumped] order by 1 desc");
            if(ds!=null && ds.Tables[0].Rows.Count>0)
            {
                string SRTNumber = ds.Tables[0].Rows[0]["SRTNumber"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["SRTNumber"].ToString();
                string CartId = ds.Tables[0].Rows[0]["CartId"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["CartId"].ToString();
                string dCustomerName = ds.Tables[0].Rows[0]["dCustomerName"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["dCustomerName"].ToString();
                string dCostCenter = ds.Tables[0].Rows[0]["dCostCenter"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["dCostCenter"].ToString();
                string dNetWt = ds.Tables[0].Rows[0]["dNetWt"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["dNetWt"].ToString();
                string dPlantId = ds.Tables[0].Rows[0]["dPlantId"] == DBNull.Value ? "" : ds.Tables[0].Rows[0]["dPlantId"].ToString();
                DateTime DateTimeAdded = ds.Tables[0].Rows[0]["DateTimeAdded"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(ds.Tables[0].Rows[0]["DateTimeAdded"]);
                // Create the dialog form instance
                objDialog = new CartDumpingDialogForm(SRTNumber, CartId, dCustomerName, dCostCenter, dNetWt, dPlantId,DateTimeAdded);
                objDialog.SRTNumber = SRTNumber;
                objDialog.CartId = CartId;
                objDialog.customerName = dCustomerName;
                objDialog.CostCenter = dCostCenter;
                objDialog.NetWt = dNetWt;
                objDialog.Show();
            }        
        }

        //private void ReadRFID()
        //{
        //    // Get port name
        //    this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
        //        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
        //        , true);

        //    //comment Umesh
        //    //this.rfidPort = "COM1";

        //    this.readingRFID = true;
        //    //this.rfidData = string.Empty;
        //    //this.isCartManuanlyEntered = true;

         

        //    if (!string.IsNullOrEmpty(this.rfidPort))
        //    {
        //        try
        //        {
        //            if (this.serialPortRFID != null)
        //            {
        //                if (this.serialPortRFID.IsOpen)
        //                {
        //                    this.serialPortRFID.Close();
        //                }
        //            }

        //            this.serialPortRFID = new SerialPort(this.rfidPort, 9600, Parity.None, 8);

        //            if (!this.serialPortRFID.IsOpen)
        //            {
        //                this.serialPortRFID.Open();

        //                this.rfidData = string.Empty;
        //                //rfidData = "1300483462";
        //                this.rfidData = this.serialPortRFID.ReadLine();

        //            }
        //            else
        //            {
        //                this.serialPortRFID.Close();

        //                this.serialPortRFID.Open();

        //                this.rfidData = string.Empty;

        //                //Added by Umesh on 24/06/2022
        //                //for updating the flag of is cart Manual entered
        //                //this.isCartManuanlyEntered = false;


        //                this.rfidData = this.serialPortRFID.ReadLine();

        //                //UnCommented By Ravi on 27th Mar 2013 in a view that this could be 
        //                //one of the chances for storing Gross weight 0 
                     
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Classes.ErrorHandler.LogExceptionToDataBase(ex, "200 " + this.readingRFID);
        //        }
        //        //Added by Ravi K to dispose of the SerialPortRFID after 
        //        //finalizing the utilization for picking up the Data thru scale.
        //        finally
        //        {
        //            serialPortRFID.Close();
        //            serialPortRFID.Dispose();
        //            GC.Collect();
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
        //            this.isPortConfigured = false;
        //        }
        //    }

        //    if (!string.IsNullOrEmpty(this.rfidData))
        //    {
        //        this.rfidData = this.rfidData.TrimEnd('\r');
        //    }

        //    this.readingRFID = false;
        //}


        //private void PerformAfterGettingRFIDCode_CartID(object sender, EventArgs e, bool flag)
        //{
        //    try
        //    {
        //        string SRTNumber = string.Empty;
        //        if ((!string.IsNullOrEmpty(this.rfidData_SRTBarcode))
        //            && (this.rfidData_SRTBarcode != this.preservedRfidData_SRTBarcode))
        //        {
        //            int humanReadableCartID = 0;

        //            string data = this.rfidData_SRTBarcode.TrimEnd('\r');

        //            this.transponderCode_SRTBarcode = data;

        //            this.textSRTBarcode.Text = data;

        //            bool isCodeValid = Classes.Common.IsSRTBarcodeValid(data);

        //            if (isCodeValid)
        //            {
        //                SRTNumber = data.Substring(3);

        //                if (BL.Cart.CheckMachineRedableIDExists(data))
        //                {
        //                    humanReadableCartID =
        //                        BL.Cart.GetCartDetailsForMachineReadableCartID(data);
        //                }

        //                this.InfoMessageCartID(VC.ToString(humanReadableCartID));

        //                this.txtCartID.Focus();

        //                if ((humanReadableCartID != 0)
        //                   && (humanReadableCartID != 10000))
        //                {
        //                    this.cartTenThousand = false;
        //                    this.isTransponderKnown = true;
        //                    this.OnCartIDLeave();
        //                }
        //                else if (humanReadableCartID == 10000)
        //                {
        //                    this.cartTenThousand = true;
        //                    this.txtCartID.Focus();
        //                    this.txtCartID.Select();
        //                }
        //                else
        //                {
        //                    this.cartTenThousand = false;
        //                    this.DrResult = MessageBox.Show("Unknown RFID code " + this.rfidData_CartID.Trim()
        //                        + ".\nPlease enter Cart ID# manually.");
        //                    this.txtCartID.Text = string.Empty;
        //                    this.txtCartID.ForeColor = Color.Black;
        //                    this.isCartManuanlyEntered = true;
        //                    this.txtCartID.Select();
        //                    this.isTransponderKnown = false;
        //                    this.rfidData_CartID = string.Empty;

        //                    //Added by Ravi K on 16th July 2013 to display the Cart Editor Screen 
        //                    //when the xponder is unknown
        //                    if (this.DrResult == DialogResult.OK)
        //                    {
        //                        this.isCallCreateCart = true;
        //                        this.txtCartID.Focus();
        //                        //CallCreateCartForm(Enums.OperationEnum.Edit);
        //                    }
        //                    this.RunRFIDThread_forCartId();
        //                    //Added by Ravi K on 23rd Sep 2013
        //                    //this.RunBarcodeThread();
        //                }
        //            }
        //            else
        //            {
        //                MessageBox.Show("Transponder code invalid. Try again.");
        //                this.btnSelectCartID.Select();

        //                this.RunRFIDThread_forCartId();
        //                //Added by Ravi K on 23rd Sep 2013
        //                //this.RunBarcodeThread();
        //            }
        //        }
        //        else
        //        {
        //            if (!string.IsNullOrEmpty(this.preservedRfidData_CartID))
        //            {
        //                if (!string.IsNullOrEmpty(this.rfidData_CartID))
        //                {
        //                    this.txtCartID.Text = Convert.ToString(
        //                        BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData_CartID));
        //                }

        //                if (this.dgvPendingManifest.Rows.Count > 0)
        //                {
        //                    if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
        //                        == this.rfidData_CartID)
        //                    {
        //                        MessagePopup objMessagePopup = new MessagePopup();
        //                        objMessagePopup.MessageText = "This cart was the most recent one processed.";
        //                        objMessagePopup.TimerInterval = 7000;
        //                        objMessagePopup.ShowDialog();
        //                        this.VisibleCart(false, 0, false);
        //                        this.txtCartID.Text = string.Empty;
        //                        this.txtCartID.ForeColor = Color.Black;
        //                        this.lblRFIDCode1.Text = string.Empty;
        //                        this.isCartManuanlyEntered = true;
        //                        this.rfidData_CartID = string.Empty;
        //                    }

        //                    this.RunRFIDThread_forCartId();
        //                    //Added by Ravi K on 23rd Sep 2013
        //                    //this.RunBarcodeThread();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}


        //private void btnUpdate_Click(object sender, EventArgs e)
        //{
        //    string enteredText = this.textSRTBarcode.Text.Trim();

        //    if (enteredText.Length > 6)
        //    {
        //        string SRTNumber = enteredText.Substring(enteredText.Length - 6);
        //        string CartId = this.txtCartID.Text.Trim();
        //        string CustomerName = this.cboCustomer.SelectedText.ToString();
        //        string CostCenter = this.cboDivision.Text.Trim();
        //        string NetWt = this.txtWeight.Text + " Lbs.";


        //        BL.Cart.UpdateSRTForCartDumping(SRTNumber);
        //        //MessageBox.Show("Updated Successfully");
        //        CartDumpingDialogForm objDialog = new CartDumpingDialogForm(SRTNumber,CartId,CustomerName,CostCenter,NetWt);
        //        objDialog.SRTNumber = SRTNumber;
        //        objDialog.CartId = CartId;
        //        objDialog.customerName = CustomerName;
        //        objDialog.CostCenter = CostCenter;
        //        objDialog.NetWt = NetWt;
        //        objDialog.ShowDialog();

        //        this.timer_autosave.Start();


        //        this.listScannedCarts.Items.Add(txtCartID.Text.Trim());
        //        ClearControls();

        //    }
        //    else
        //    {
        //        MessageBox.Show("Please enter valid SRT barcode");
        //    }
        //}

        //private void timer_autosave_Tick(object sender, EventArgs e)
        //{
        //    timer_autosave.Stop();
        //    this.btnScan.PerformClick();

        //}
        //public void LoadSRTDetails(string SRTNumber)
        //{
        //    DataTable dt = BL.Cart.GetDetailsForGivenSRT(SRTNumber);

        //    if (dt.Rows.Count > 0)
        //    {
        //        this.txtCartID.Text = dt.Rows[0]["HumanReadableCartID"].ToString();
        //        this.cboCustomer.SelectedValue = Convert.ToInt32(dt.Rows[0]["CustId"].ToString());
        //        this.cboDivision.SelectedValue = Convert.ToInt32(dt.Rows[0]["CustomerDivisionID"].ToString());

        //        // Get the weight value and remove decimals by converting to integer
        //        decimal weight = Convert.ToDecimal(dt.Rows[0]["Weight"]);
        //        this.txtWeight.Text = Math.Floor(weight).ToString();
        //        this.txtPlantId.Text = "Plant- " + dt.Rows[0]["PlantId"].ToString() + " " + Convert.ToDateTime(dt.Rows[0]["DateTimeProcessed"]).ToString("dd/MM/yyyy HH:mm");
        //    }
        //    else
        //    {
        //        MessageBox.Show("SRT-" + SRTNumber + "not found");
        //    }


        //}

        //public void LoadSRTDetailsbyCartId(string cartId)
        //{
        //    DataTable dt = BL.Cart.GetDetailsForGivenCartId(cartId);

        //    if (dt.Rows.Count > 0)
        //    {
        //        this.textSRTBarcode.Text = "SRT-" + dt.Rows[0]["SRTNumber"].ToString();
        //        this.txtCartID.Text = dt.Rows[0]["HumanReadableCartID"].ToString();
        //        this.cboCustomer.SelectedValue = Convert.ToInt32(dt.Rows[0]["CustId"].ToString());
        //        this.cboDivision.SelectedValue = Convert.ToInt32(dt.Rows[0]["CustomerDivisionID"].ToString());

        //        // Get the weight value and remove decimals by converting to integer
        //        decimal weight = Convert.ToDecimal(dt.Rows[0]["Weight"]);
        //        this.txtWeight.Text = Math.Floor(weight).ToString();
        //        this.txtPlantId.Text = "Plant- " + dt.Rows[0]["PlantId"].ToString() + " " + Convert.ToDateTime(dt.Rows[0]["DateTimeProcessed"]).ToString("dd/MM/yyyy HH:mm");

        //    }
        //    else
        //    {
        //        MessageBox.Show("Cart #" + cartId + "not found");
        //    }


        //}
        
    }
}