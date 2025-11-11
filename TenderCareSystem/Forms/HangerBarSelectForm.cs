using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class HangerBarSelectForm : Form
    {

        #region variables

        private DialogResult drResult;
        private string incomingSoilNumber = string.Empty;
        private int HangerWeight = 0;
        private int customerId = 0;
        private int cartId = 0;
        //private DataTable dtHangerBars;
        private bool isPortConfigured = true;

        private Enums.OperationEnum operation;
        private string machineID = string.Empty;

        private BackgroundWorker bwReadRFID_HangerBarcode;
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

        public DataTable dtHangerBars { get; private set; }       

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

        public int CustomerId
        {
            get
            {
                return this.customerId;
            }
            set
            {
                this.customerId = value;
            }
        }

        public int CartId
        {
            get
            {
                return this.cartId;
            }
            set
            {
                this.cartId = value;
            }
        }



        private delegate void InfoMessageDel(String info);

        #endregion

        

        public HangerBarSelectForm(DataTable dtEdited,OperationEnum op)
        {
            InitializeComponent();
            this.dtHangerBars = dtEdited.Copy();
            operation = op;
        }

        public void ResolveCodeSmellIssue()
        {
            if (this.isPortConfigured) { }

        }

        private void addColumnToGrid()
        {
            this.dgvHangerBars.Columns.Add("Seq", "Seq.#");
            this.dgvHangerBars.Columns.Add("HangerBarcode", "Hanger Barcode");
            this.dgvHangerBars.Columns.Add("Weight", "Weight");
            this.dgvHangerBars.Rows.Clear();
        }
        private void setGrid()
        {

            this.dgvHangerBars.Columns["Seq"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvHangerBars.Columns["HangerBarcode"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            this.dgvHangerBars.Columns["Weight"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            this.dgvHangerBars.Columns["Seq"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvHangerBars.Columns["HangerBarcode"].DefaultCellStyle.Alignment =
              DataGridViewContentAlignment.MiddleRight;
            this.dgvHangerBars.Columns["Weight"].DefaultCellStyle.Alignment =
                          DataGridViewContentAlignment.MiddleRight;      

            this.dgvHangerBars.Columns["Seq"].Width = ((this.dgvHangerBars.Width * 16) / 100);
            this.dgvHangerBars.Columns["HangerBarcode"].Width = ((this.dgvHangerBars.Width * 50) / 100);
            this.dgvHangerBars.Columns["Weight"].Width = ((this.dgvHangerBars.Width * 33) / 100);
        }
        private void HangerBarSelectForm_Load(object sender, EventArgs e)
        {

            addColumnToGrid();
            setGrid();

            if(this.dtHangerBars != null && this.dtHangerBars.Rows.Count >0){
                int k =0;
                foreach (DataRow dr in dtHangerBars.Rows)
                {
                    this.dgvHangerBars.Rows.Add();
                    this.dgvHangerBars.Rows[k].Cells["Seq"].Value = k + 1;
                    this.dgvHangerBars.Rows[k].Cells["HangerBarcode"].Value = dr["HangerBarcode"].ToString();
                    this.dgvHangerBars.Rows[k].Cells["Weight"].Value = dr["Weight"].ToString();
                    k++;
                }

                int TotalHangerBarWeight = GetTotalHangerBarWeight();
                this.lblTotalHangerBarsWeight.Text = "Total Hanger bars Weight = " + TotalHangerBarWeight + " Lbs.";

            }


            if (operation == OperationEnum.View)
            {
                this.txtHangerBarcodeValue.Enabled = false;
                this.btnSave.Enabled = false;
                this.btnClear.Enabled = false;
            }
            else
            {
                this.txtHangerBarcodeValue.Enabled = true;
                this.txtHangerBarcodeValue.Focus();
                this.RunRFIDThread_forHangerBarcode();
            }

        }

        private void txtHangerBarValue_Click(object sender, EventArgs e)
        {
            this.RunRFIDThread_forHangerBarcode();
            this.txtHangerBarcodeValue.Enabled = true;
            this.txtHangerBarcodeValue.Focus();
           
        }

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
                        && (!this.readingRFID_HangerBarcode));
                    //&& (this.btnPause.Text == "II &Pause"));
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
                            MessageBox.Show("Hanger bar " + txtHangerBarcodeValue.Text + " does not exist.");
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

        private void AcceptHangerBarcodeIfValid()
        {
            if (!IsHangerBarIdValid()) return;

            string hangerBarcode = txtHangerBarcodeValue.Text.Trim();
            if (isAlreadySelected(hangerBarcode))
            {
                MessageBox.Show("Hanger bar already exists");
                return;
            }

            if (!CheckHangerBarExists()) return;

            if (IsHangerBarIdManifested()) return;

            // Get the hanger weight
            this.HangerWeight = BL.Cart.GetSelectedHangersWeight(hangerBarcode);

            // Add a new row to the DataGridView
            int rowCounter = this.dgvHangerBars.Rows.Count;
            this.dgvHangerBars.Rows.Add();

            // Assign values to the cells in the newly added row using the rowCounter
            this.dgvHangerBars.Rows[rowCounter].Cells["Seq"].Value = rowCounter + 1;
            this.dgvHangerBars.Rows[rowCounter].Cells["HangerBarcode"].Value = hangerBarcode;
            this.dgvHangerBars.Rows[rowCounter].Cells["Weight"].Value = this.HangerWeight;

            this.txtHangerBarcodeValue.Text = "";
            int TotalHangerBarWeight = GetTotalHangerBarWeight();
            this.lblTotalHangerBarsWeight.Text = "Total Hanger bars Weight = " + TotalHangerBarWeight + " Lbs.";
        }

        private int GetTotalHangerBarWeight()
        {
            int TotalWeight = 0;
            for (int rowindex = 0; rowindex < this.dgvHangerBars.Rows.Count; rowindex++)
            {
                if (this.dgvHangerBars.Rows[rowindex].IsNewRow) continue;

                var cellValue = Convert.ToInt32(this.dgvHangerBars.Rows[rowindex].Cells["Weight"].Value.ToString());

                TotalWeight = TotalWeight + cellValue;
            }

            return TotalWeight;
        }

        private void AcceptHangerBarcodeIfValid_Old()
        {
            if (IsHangerBarIdValid())
            {
                if (isAlreadySelected(txtHangerBarcodeValue.Text.Trim()))
                {

                    if (this.CheckHangerBarExists())
                    {

                        if (!IsHangerBarIdManifested())
                        {

                            this.HangerWeight
                                = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                            int rowCounter = this.dgvHangerBars.Rows.Count;

                            // Add a new row to the DataGridView
                            this.dgvHangerBars.Rows.Add();

                            // Assign values to the cells in the newly added row using the rowCounter
                            this.dgvHangerBars.Rows[rowCounter].Cells["Seq"].Value = rowCounter + 1;
                            this.dgvHangerBars.Rows[rowCounter].Cells["HangerBarcode"].Value = txtHangerBarcodeValue.Text.Trim();
                            this.dgvHangerBars.Rows[rowCounter].Cells["Weight"].Value = this.HangerWeight;



                            //if (!this.isHangerWeightAddedinCart)
                            //{
                            //    //this.chkPortableHangerBar.Enabled = false;
                            //    this.txtHangerBarcodeValue.Enabled = false;
                            //    this.EnableButtons(true);
                            //    //umesh:  adding the logic to increase cart tare weight by hanger weight

                            //    if (!this.isHangerWeightAddedinCart)
                            //    {
                            //        iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                            //        lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                            //        string ExistingTareWt = this.lblTareWt.Text;
                            //        if (this.chkHangerBarcodeNew.Checked)
                            //        {
                            //            this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                            //            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                            //        }
                            //        else
                            //        {
                            //            this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                            //            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                            //        }

                            //        this.isHangerWeightAddedinCart = true;

                            //    }
                            //}
                        }
                    }
                }
            }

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
                //bool isHangerInPendingManifest = BL.Cart.CheckHangerIdIsPendingManifest(hangerId);

                //if (isHangerInPendingManifest)
                //{
                //    isValid = false;
                //    MessageBox.Show("This hanger is pending for manifest");
                //    //this.txtHangerBarcode.Text = "";
                //}

            }
            else
            {

                isValid = false;
                MessageBox.Show("This hanger barcode is not available");
                //this.txtHangerBarcode.Text = "";
            }

            return isValid;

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

        private void txtHangerBarcodeValue_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //this.isHangerWeightAddedinCart = false;
                //this.errorProvider.SetError(this.txtHangerBarcodeValue, string.Empty);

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
                                //this.chkHangerBarcodeNew.Enabled = true;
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
                                    AcceptHangerBarcodeIfValid();
                                    //iPortableHangerBarWeight
                                    //    = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                    //lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                    //if (!isHangerWeightAddedinCart)
                                    //{
                                    //    this.txtHangerBarcodeValue.Enabled = false;
                                    //    this.EnableButtons(true);
                                    //    //umesh:  adding the logic to increase cart tare weight by hanger weight

                                    //    if (!this.isHangerWeightAddedinCart)
                                    //    {
                                    //        iPortableHangerBarWeight = BL.Cart.GetSelectedHangersWeight(txtHangerBarcodeValue.Text);

                                    //        lblHangerWeight.Text = "(+ " + iPortableHangerBarWeight + " lbs. hanger weight)";

                                    //        string ExistingTareWt = this.lblTareWt.Text;
                                    //        if (this.chkHangerBarcodeNew.Checked)
                                    //        {
                                    //            this.lblTareWt.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();
                                    //            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) + iPortableHangerBarWeight).ToString();

                                    //        }
                                    //        else
                                    //        {
                                    //            this.lbl0TareWt.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                    //            this.lblTareNumber.Text = (Convert.ToInt32(ExistingTareWt) - iPortableHangerBarWeight).ToString();
                                    //        }

                                    //        isHangerWeightAddedinCart = true;

                                    //    }

                                    //}
                                }
                            }
                            else
                            {
                                this.txtHangerBarcodeValue.Text = string.Empty;
                                this.txtHangerBarcodeValue.ForeColor = Color.Black;
                                this.isHangerBarManuanlyEntered = true;
                                this.txtHangerBarcodeValue.Select();
                                //this.EnableButtons(false);
                            }
                        }
                    }
                    else
                    {

                        MessageBox.Show("Invalid Barcode. Only Format Bnnnn is supported", "Barcode Value Error",
                       MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning);
                        this.txtHangerBarcodeValue.Text = string.Empty;
                        //     errorProvider.SetError(this.txtHangerBarcodeValue,
                        //"Please enter a Valid Barcode Value");
                        //     //this.txtHangerBarcodeValue.Select();
                        //     chkHangerBarcodeNew.Focus();


                    }


                }

            }
            catch (Exception ex)
            {
                Classes.Common.ShowMessage(ex.Message);
            }
        }

        private bool isAlreadySelected(string hangerbarcode)
        {
            for (int rowindex = 0; rowindex < this.dgvHangerBars.Rows.Count; rowindex++)
            {
                if (this.dgvHangerBars.Rows[rowindex].IsNewRow) continue;

                var cellValue = this.dgvHangerBars.Rows[rowindex].Cells["HangerBarcode"].Value.ToString();

                if (hangerbarcode == cellValue)
                {
                    return true;
                }
            }
                return false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear the TextBox
            this.txtHangerBarcodeValue.Text = "";

            // Clear the DataGridView
            if (this.dgvHangerBars != null)
            {
                this.dgvHangerBars.Rows.Clear();
            }

            // Clear the DataTable
            if (this.dtHangerBars != null)
            {
                this.dtHangerBars.Rows.Clear();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            addGridDataToDataTable();
            this.Close();
        }

        private void addGridDataToDataTable()
        {
            if (this.dgvHangerBars == null || this.dgvHangerBars.Rows.Count == 0)
            {
                return;
            }
            // Create or ensure the DataTable has the necessary columns
            if (dtHangerBars.Columns.Count == 0)
            {
                foreach (DataGridViewColumn column in dgvHangerBars.Columns)
                {
                    dtHangerBars.Columns.Add(column.Name, typeof(string)); // Assuming all columns are of type string, adjust if needed
                }
            }

            dtHangerBars.Rows.Clear();

            // Loop through DataGridView rows and add them to the DataTable
            foreach (DataGridViewRow dr in this.dgvHangerBars.Rows)
            {
                if (dr.IsNewRow) continue;

                // Create a new DataRow
                DataRow dtRow = dtHangerBars.NewRow();

                // Assign values to the DataRow
                foreach (DataGridViewColumn dc in dgvHangerBars.Columns)
                {
                    dtRow[dc.Name] = dr.Cells[dc.Name].Value ?? DBNull.Value;
                }

                // Add the DataRow to the DataTable
                dtHangerBars.Rows.Add(dtRow);
            }

            //foreach(DataGridViewRow dr in this.dgvHangerBars.Rows)
            //{
            //    if (dr.IsNewRow) continue;

            //    DataRow dtRow = dtHangerBars.NewRow();

            //    foreach(DataGridViewColumn dc in dgvHangerBars.Columns){
            //        dtRow["Seq"] = dr.Cells["Seq"].Value ?? DBNull.Value;
            //        dtRow["HangerBarcode"] = dr.Cells["HangerBarcode"].Value ?? DBNull.Value;
            //        dtRow["Weight"] = dr.Cells["Weight"].Value ?? DBNull.Value;
            //    }

            //}
        }
    }
}
