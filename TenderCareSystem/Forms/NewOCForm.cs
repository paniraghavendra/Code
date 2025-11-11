using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;
using CustomControls;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using Entities;
using Microsoft.Reporting.WinForms;
using System.IO;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// 
    /// </summary>
    public partial class NewOCForm : Form
    {
        List<string> FilterId = new List<string>();
        #region Private Variables
        private string menuName = string.Empty;
        //private long idleCounter = 0;
        //private bool messageFlag = false;
        private int customerID = 0;
        private int emptyCarts = 0;
        private int loadedCarts = 0;
        private BackgroundWorker bwReadRFID;
        private string rfidPort = string.Empty;
        private int grossWeight = 0;
        private string rfidData = string.Empty;
        private bool readingRFID = false;
        private bool isCartManuanlyEntered = false;
        private SerialPort serialPortRFID = new SerialPort();
        private bool readingWeight = false;
        private SerialPort serialPortScale = new SerialPort();
        private bool isOpened = false;
        private bool isWeightManualyEntered = false;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        /// <summary>
        /// Added by: Ravi K        Date: 13th Dec 2012
        /// Reason:   To implement functionality for LinenType Selection
        /// </summary>
        private string outgoingCleanNumber;
        private int linenItemID =0;
        private string linenItemName = string.Empty;

        private int linenTypeID = 1;
        private string linenType = string.Empty;
        private string cctNumberforTicket;
        private int HumanreadableCartID = 0;

        bool isFormLoadComplete = false;
        bool isLoadCompleteFlag = false;

        private bool cartLeaveFlag = false;
        private bool nextItemFlag = false;
        private bool pendingListflag = false;
        private string customerName = string.Empty;
        private int divisionID = 0;
        private string divisionName = string.Empty;
        private string screenOpenedFrom = string.Empty;
        private bool isOpenedFromCP = false;
        private string titleText = string.Empty;
        private bool isPortConfigured = true;
        private string machineName = string.Empty;
        private DataTable dtPercentVarianceLinenItems = new DataTable();
        private string machineID = string.Empty;
        private string reportTitle = string.Empty;
        #endregion Private Variables

        #region "public properties"

        public string CCTNumberforTicket
        {
            set
            {
                this.cctNumberforTicket = value;
            }
            get
            {
                return this.cctNumberforTicket;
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

        public string CustomerName
        {
            get;
            set;
        }

        public string ScreenOpenedFrom
        {
            set
            {
                this.screenOpenedFrom = value;
            }
            get
            {
                return this.screenOpenedFrom;
            }
        }

        public bool IsOpenedFromCP
        {
            set
            {
                this.isOpenedFromCP = value;
            }
            get
            {
                return this.isOpenedFromCP;
            }
        }

        public string Machinename
        {
            set
            {
                this.machineName = value;
            }
            get
            {
                return this.machineName;
            }
        }
        #endregion

        #region Constructors
        public NewOCForm()
        {
            InitializeComponent();
            this.MdiParent = new TenderCareInformationSystemForm();
        }
        /// <summary>
        /// Modified By: Ravi K     Date:18th Dec 2012
        /// Reason: Commented as per the Skype Discussion on 18th Dec 2012, It was notified by 
        ///         Richard to stop the Re Login Request for operations other than OC
        /// </summary>
        /// <param name="menu"></param>
        public NewOCForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;

            //Classes.ApplicationIdleTimer.ApplicationIdle += new ApplicationIdleTimer.
            //ApplicationIdleEventHandler(this.App_Idle);
            //Application.Idle += new System.EventHandler(this.Idle_Count);
            //this.timerApplicationTimeOut.Start();
        }
        #endregion Constructors

        #region Delegates

        private delegate void InfoMessageDel(String info);

        #endregion Delegates

        #region ButtonEvents

        private void btnCreateDM_Click(object sender, EventArgs e)
        {
            try
            {
                //this.dmIsClicked = true;

                this.CancelRFIDThread();

                this.CancelScaleWtThread();
                //Added Timer Stop functionality by Ravi K on 10th Oct 2013
                //To avoid the suspected unhandled exception 
                //that appeared for DM List Window.
                //this.timerVariance.Stop();

                this.CallManifestForm();

                //this.dmIsClicked = false;

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    foreach (System.Diagnostics.Process p in System.Diagnostics.Process.
                        GetProcessesByName("TCIS.exe"))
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
                else
                {
                    this.RunRFIDThread();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectCustomerClick();
                //Added by Ravi K on 16th Sep 2013 to change the back color of the 
                //grid row which has baseline -100%.
                if ((this.dgvPercentVarianceItems.Rows.Count > 0) && (this.dgvPercentVarianceItems != null))
                {
                    ChangePercentVarianceGridBackColor(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi k     Date: 15th July 2013
        /// Remarks: added an if condition to check the pending manifest grid row count
        ///          as the absence of this validation resulted in an error.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEditCartContents_Click(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                //Written by Ravi K on 15th July 2013 as there was an error in editing the cart contents when
                //there exist's no rows in the pending manifest grid.
                if (dgvPendingManifest.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {

                        foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                        {
                            if (this.txtCartID.Text.Trim() == Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value))
                            {
                                index = dgvRow.Index;
                                break;
                            }
                        }

                    }
                    else
                    {
                        index = this.dgvPendingManifest.SelectedRows[0].Index;
                    }

                    CartPackersForm objCartPackersForm = new CartPackersForm();
                    objCartPackersForm.OutgoingCleanNumber = Convert.ToString(
                        this.dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value);
                    //this.OnPendingManifestCellClick(index);
                    objCartPackersForm.Operation = OperationEnum.Edit;
                    objCartPackersForm.ShowDialog();
                    this.OnPendingManifestCellClick(index);

                    if (this.customerID == 0)
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(true);
                    }
                    else
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(false);
                    }
                }
                else
                {
                    MessageBox.Show("No Pending Carts", "Pending Carts", MessageBoxButtons.OK);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnBaselinePeriod_Click(object sender, EventArgs e)
        {
            try
            {
                this.GetBaseLineDetailsForCustAndDiv();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnBaselinePeriod_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnBaselinePeriod.Enabled)
                {
                    this.btnBaselinePeriod.BackColor = Color.Salmon;
                }
                else
                {
                    this.btnBaselinePeriod.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditCartContents_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnEditCartContents.Enabled)
                {
                    this.btnEditCartContents.BackColor = Color.YellowGreen;
                }
                else
                {
                    this.btnEditCartContents.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCreateDM_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnCreateDM.Enabled)
                {
                    this.btnCreateDM.BackColor = Color.SkyBlue;
                }
                else
                {
                    this.btnCreateDM.BackColor = Color.LightGray;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPrintTicket_Click(object sender, EventArgs e)
        {
            try
            {
                int custID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value);
                int cartID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["HumanReadableCartID"].Value);
                int divID = Convert.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerDivisionID"].Value);
                this.OnPrintTicketClick(custID, cartID, divID);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPrintTicket_EnabledChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.btnPrintTicket.Enabled)
                {
                    this.btnPrintTicket.BackColor = Color.Chocolate;
                }
                else
                {
                    this.btnPrintTicket.BackColor = Color.LightGray;
                }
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
                this.timerVariance.Stop();
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
            }

        }

        private void btnManifestCart_Click(object sender, EventArgs e)
        {
            try
            {
                this.UpdateCartManifesting(true);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        /// <summary>
        /// Modified by Ravi K      Date:18th Sep 2013
        /// Remarks: Added the GetPendingManifestCartsforCustomerand division
        ///          to get the carts list refreshed after returning to CS 
        ///          closing CP.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCartPacker_Click(object sender, EventArgs e)
        {
            //this.Close();
            CartPackersForm objCartPackersForm = new CartPackersForm(this.Text);
            objCartPackersForm.EnableDisableButtonControls(false);
            objCartPackersForm.CustomerID = this.customerID;
            objCartPackersForm.CustomerName = this.btnSelectCustomer.Text;
            objCartPackersForm.MachineName = this.machineName;
            objCartPackersForm.MachineID = this.machineID;
            objCartPackersForm.ShowDialog();
            //Added by Ravi K on 18th Sep 2013 to refresh the Pending Carts grid
            //for the selected customer after closing CP and returning to CS.
            this.GetPendingManifestCartsForCustomerAndDivision(false);
            //Writen by Ravi K on 22nd Oct 2013 to Refresh the Cart Qty's as per the Delivered  
            //and Pickedup carts.
            this.GetCartPickedupDeliveredQuantities(this.customerID);
        }

        private void btnDeManifestCart_Click(object sender, EventArgs e)
        {
            try
            {
                this.UpdateCartManifesting(false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void btnRefreshPercentVariance_Click(object sender, EventArgs e)
        {
            this.RefreshPercentVarianceGrid();
        }
        #endregion ButtonEvents

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if(this.bwReadRFID != null || this.isCartManuanlyEntered || this.readingWeight || this.isOpened ||
                this.isWeightManualyEntered || HumanreadableCartID ==0 || this.cartLeaveFlag || this.nextItemFlag ||
                this.pendingListflag) { } 

        }


        private DialogResult drResult;

        /// <summary>
        /// Functions calls ManifestForm for create functionality
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallManifestForm()
        {
            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                if (this.dgvPendingManifest.SelectedRows.Count > 0)
                {
                    this.customerID = VC.ToInt32(
                        this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value);

                    ManifestForm objManifestFormCreate = new ManifestForm(
                                OperationEnum.Create, this.Text, 1);
                    objManifestFormCreate.CustomerID = this.customerID;
                    objManifestFormCreate.ShowDialog();
                    this.drResult = objManifestFormCreate.DrResult;

                    if (this.customerID == 0)
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(true);
                    }
                    else
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(false);
                    }
                }
            }
        }

        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By : Ravi K on     Date : 25th July 2013
        /// Mod Reason  : Implemented functionality to dispaly the Customer Selected in 
        ///               Cart Packer screen in the CS-New Screen after closing the 
        ///               Cart Packer screen.
        /// </summary>
        private void OnFormLoad()
        {
            this.isOpened = true;
            //this.StartPosition = FormStartPosition.CenterParent;
            //int locationX = this.Location.X;
            //int locationY = this.Location.Y;
            //this.Location = new Point(locationX-70, locationY - 60);
            if (this.menuName.Contains("Cart Packer [Create]"))
            {
                this.titleText = this.Text;
                this.Text = Classes.Common.FormCaption(this.menuName.Replace("\\Cart Packer [Create]", "[Create]"));
            }
            else
            {
                this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text.Trim());
            }
            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartColor.Text = string.Empty;

            this.VisibleCart(false, 0, false);
            this.SetBackcolorOfCartColor(false, "255,255,255");

            this.btnSelectCustomer.Text = "&Select Customer";
            this.btnSelectCustomerDivision.Enabled = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.ForeColor = Color.Black;
            //this.isCartManuanlyEntered = true;
            this.dgvPendingManifest.DataSource = null;
            this.btnCreateDM.Enabled = false;

            this.btnNoCart.Enabled = false;
            this.btnEmpty.Enabled = false;
            this.btnEditCartContents.Enabled = false;
            this.btnBaselinePeriod.Enabled = false;
            this.btnCreateDM.Enabled = false;
            this.btnEditCartContents.Enabled = false;
            this.btnPrintTicket.Enabled = false;
            this.btnManifestCart.Enabled = false;
            this.btnCartPacker.Enabled = false;
            this.lblText.Visible = false;

            this.chkPlant2.Checked = true;
            this.chkPlant3.Checked = true;
            this.chkBags.Checked = true;
            this.chkCarts.Checked = true;


            this.dgvPendingManifest.Columns["Delete"].Visible = false;
            //Added by Ravi K on 25th July 2013 to dispaly the Customer Selected in 
            //Cart Packer screen in the CS-New Screen after closing the Cart Packer screen
            if (this.CustomerID != 0)
            {
                this.OnSelectCustomerClick();
                this.GetPendingManifestCartsForCustomerAndDivision(false);
                //Added by Ravi K on 19th Aug 2013 to keep the Manifest Cart Button
                //disabled until the customer is selected.
                this.btnManifestCart.Enabled = true;
            }
            else
            {
                this.GetPendingManifestCartsForCustomerAndDivision(true);
                //Added by Ravi K on 19th Aug 2013 to keep the Manifest Cart Button
                //disabled until the customer is selected.
                this.btnManifestCart.Enabled = false;
            }

            this.VisibleCart(false, 0, false);
        }

        /// <summary>
        /// Modified by: Ravi K     Date: 12th Aug 2013
        /// Remarks: validation if(isPortConfigured) Added
        ///          to Avoid the repetitive message due to 
        ///          unavailability of the port name under settings.
        /// </summary>
        private void RunRFIDThread()
        {
            if (!this.readingRFID)
            {
                //validation Added by Ravi K on 12th Aug 2013 to Avoid the 
                //repetitive message due to unavailability of the port name
                //under settings.
                if (this.isPortConfigured)
                {
                    //// Get port name
                    this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                        , true);

                    //BackgroundWorker 
                    if (bwReadRFID != null)
                    {
                        bwReadRFID.WorkerSupportsCancellation = true;
                        bwReadRFID.CancelAsync();
                        bwReadRFID.Dispose();
                    }

                    //Commented on 31st Aug 2013 by Ravi K as this code snippet caused failure 
                    //in RFID comm. 
                    //bwReadRFID = new BackgroundWorker();
                    //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
                    //bwReadRFID.RunWorkerCompleted +=
                    //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
                    //bwReadRFID.RunWorkerAsync();
                }
            }
        }

        /// <summary>
        /// Function reads scale wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private int GetScaleWeight()
        {
            try
            {
                this.readingWeight = true;
                this.grossWeight = 0;

                // Check if port is not null and not opened
                if (serialPortScale != null)
                {
                    if (serialPortScale.IsOpen)
                    {
                        serialPortScale.Close();
                    }
                }

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(port))
                {
                    // Open port
                    serialPortScale = new SerialPort(port, 9600, Parity.None, 8);
                    serialPortScale.Open();

                    // Fire print of equipment
                    serialPortScale.Write("P");

                    // Read data
                    Thread.Sleep(50);

                    string readData = serialPortScale.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        this.InfoMessageCartWeight(dataTrimed);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            finally
            {
                // Close port
                if (serialPortScale != null)
                {
                    serialPortScale.Close();
                }
            }

            this.readingWeight = false;
            return this.grossWeight;
        }

        /// <summary>
        /// Function will read RFID code for the transponder provided.
        /// Created By  : Suvarna S.    Date : 11-April-2012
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
            //rfidData = "01095C3536";
            //rfidData = "0104DB9B25";
            //rfidData = "0103C5D475";
            //rfidData = "0103963578";
            //rfidData = "0103C7EF19";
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
                    if (serialPortRFID != null)
                    {
                        if (serialPortRFID.IsOpen)
                        {
                            serialPortRFID.Close();
                        }
                    }

                    serialPortRFID = new SerialPort(rfidPort, 9600, Parity.None, 8);

                    if (!serialPortRFID.IsOpen)
                    {
                        serialPortRFID.Open();
                        rfidData = serialPortRFID.ReadLine();
                    }
                    else
                    {
                        serialPortRFID.Close();
                        serialPortRFID.Open();
                        rfidData = serialPortRFID.ReadLine();
                    }

                    this.isCartManuanlyEntered = false;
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
                //retained the below code as it might require in future.
                #region Commented 21st Oct 2013
                //Added by Ravi K on 12th Aug 2013 to avoid repetitive display of the 
                //RFID Port Configuration message.
                //if (this.isPortConfigured)
                //{
                //    if (MessageBox.Show("This PC Does NOT have a RFID Capability",
                //        "Port Name Unavailable", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                //    {
                //        this.isPortConfigured = false;
                //    }
                //}
                #endregion Commented 21st Oct 2013
            }

            this.readingRFID = false;

            return rfidData;
        }

        /// <summary>
        /// Call to delegate after receiving cart wt.
        /// Created By  : Suvarna S.    Date : 10-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        public void InfoMessageCartWeight(String info)
        {
            if (this.lblGrossNumber.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartWeight);
                this.lblGrossNumber.Invoke(method, new object[] { info });
            }

            if (!string.IsNullOrEmpty(Convert.ToString(info)))
            {
                // Check if number 
                int number1;
                bool isNumber;
                isNumber = int.TryParse(info, out number1);

                if (isNumber)
                {
                    this.grossWeight = VC.ToInt32(info);
                }

                else
                {
                    this.grossWeight = 0;
                    MessageBox.Show("Please 0 the scale");
                }
            }
        }

        /// <summary>
        /// Function checks whether the wt is reasonable if selected items billing method is count.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsWeightReasonable()
        {
            bool isReasonableFlag = true;
            #region Commented
            //if (this.CheckReasonability())
            //{
            //    // Get reasonability test tolerance percentage from global settings.
            //    int reasonabilityPercentage = VC.ToInt32(
            //    BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false));

            //    decimal netItemWeight = 0;

            //    int scalledCount = 0;

            //    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //    {
            //        if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //        {
            //            if (dgvRow.Cells["Scaled"].Value.ToString() == "1")
            //            {
            //                scalledCount++;
            //            }
            //        }
            //    }

            //    if (this.dgvItemsList.SelectedRows.Count > 0)
            //    {
            //        if (VC.ToDecimal(this.grossWeight) != 0)
            //        {
            //            netItemWeight = this.grossWeight - this.preserveredGrossWt;
            //        }
            //        else
            //        {
            //            netItemWeight = this.grossWeight - VC.ToDecimal(this.lblTareNumber.Text);
            //        }

            //        decimal netItemWeightAc = 0;

            //        foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //        {
            //            if (string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Scaled"].Value)))
            //            {
            //                netItemWeightAc = netItemWeightAc + VC.ToDecimal(
            //                this.dgvItemsList.SelectedRows[0].Cells["NetWeight1"].Value);
            //            }
            //        }

            //        decimal netItemWeightTemp = this.quantity * avgClPcWeight;

            //        if (netItemWeight != netItemWeightTemp)
            //        {
            //            if (reasonabilityPercentage != 0)
            //            {
            //                decimal netWeightCriteria = ((netItemWeightTemp * reasonabilityPercentage) / 100);
            //                decimal minNetWeight = netItemWeightTemp - netWeightCriteria;
            //                decimal maxNetWeight = netItemWeightTemp + netWeightCriteria;

            //                if ((minNetWeight <= netItemWeight) && (netItemWeight <= maxNetWeight))
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    Classes.Common.ShowMessage("Weight is not reasonable");
            //                    this.btnScale.Select();
            //                    isReasonableFlag = false;
            //                }
            //            }
            //            else
            //            {
            //                this.drResult = MessageBox.Show("Selected customer has reasonability test enabled" +
            //                    " and Reasonability percentage are not defined in system settings for selected." +
            //                    " Do you want to continue?", "", MessageBoxButtons.YesNo);

            //                if (this.drResult == System.Windows.Forms.DialogResult.Yes)
            //                {
            //                    isReasonableFlag = true;
            //                }
            //                else
            //                {
            //                    isReasonableFlag = false;
            //                }
            //            }
            //        }
            //        else
            //        {
            //            isReasonableFlag = true;
            //        }
            //    }
            //    else
            //    {
            //        this.drResult = MessageBox.Show(
            //            "           This cart is being shipped empty", string.Empty
            //            , MessageBoxButtons.OKCancel);
            //        if (this.drResult == DialogResult.OK)
            //        {
            //            isReasonableFlag = true;
            //        }
            //        else
            //        {
            //            isReasonableFlag = false;
            //        }
            //    }
            //}
            #endregion Commented
            return isReasonableFlag;
        }

        private BackgroundWorker bwReadScaleWt;

        private void RunScaleThread()
        {
            if (bwReadScaleWt != null)
            {
                bwReadScaleWt.WorkerSupportsCancellation = true;
                bwReadScaleWt.CancelAsync();
                bwReadScaleWt.Dispose();
            }
            //Commented on 31st Aug 2013 by Ravi K as this code snippet caused failure 
            //in RFID comm. 
            //bwReadScaleWt = new BackgroundWorker();
            //bwReadScaleWt.DoWork += new DoWorkEventHandler(bwReadScaleWt_DoWork);
            //bwReadScaleWt.RunWorkerCompleted +=
            //    new RunWorkerCompletedEventHandler(bwReadScaleWt_RunWorkerCompleted);
            //bwReadScaleWt.RunWorkerAsync();
        }

        //Commented on 31st Aug 2013 by Ravi K as this code snippet caused failure 
        //in RFID comm. 
        #region Commented
        /// <summary>
        /// Generated new event to start reading RFID 
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        //void bwReadRFID_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        if (isPortConfigured)
        //        {
        //            this.rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
        //                    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

        //            do
        //            {
        //                if (this.isCartManuanlyEntered)
        //                {
        //                    if (!isWeightManualyEntered)
        //                    {
        //                        if (!readingWeight)
        //                        {
        //                            this.grossWeight = this.GetScaleWeight();
        //                        }
        //                    }

        //                    if (this.grossWeight == 0)
        //                    {
        //                        this.rfidData = this.ReadRFID();
        //                    }
        //                }
        //                else
        //                {
        //                    this.rfidData = this.ReadRFID();
        //                }

        //            } while
        //                ((this.isOpened)
        //                && (this.isCartManuanlyEntered)
        //                && (string.IsNullOrEmpty(this.rfidData))
        //                && (!this.readingRFID));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        /// <summary>
        /// Generated new event to stop RFID thread and perform next action
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        //void bwReadRFID_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        this.CancelRFIDThread();
        //        this.OnCartIDLeave();
        //        //this.PerformAfterGettingRFIDCode(sender, e, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}


        //void bwReadScaleWt_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    try
        //    {
        //        do
        //        {
        //            this.grossWeight = this.GetScaleWeight();
        //        } while ((this.grossWeight != 0)
        //            && (this.isOpened));

        //        #region Commented
        //        //latestGrWt = this.GetScaleWeight();

        //        //if (latestGrWt != 0)
        //        //{
        //        //    do
        //        //    {
        //        //        int wt = 0;

        //        //        if (!this.readingWeight)
        //        //        {
        //        //            wt = this.GetScaleWeight();
        //        //        }
        //        //        else
        //        //        {
        //        //            wt = this.grossWeight;
        //        //        }

        //        //        if ((!string.IsNullOrEmpty(Convert.ToString(wt)))
        //        //            && (Convert.ToString(wt) != "0"))
        //        //        {
        //        //            if (Convert.ToInt32(wt) < 25)
        //        //            {
        //        //                MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
        //        //                break;
        //        //            }
        //        //            else
        //        //            {
        //        //                latestGrWt = Convert.ToInt32(wt);
        //        //            }
        //        //        }
        //        //        else
        //        //        {
        //        //            Thread.Sleep(2000);

        //        //            int wtNew = 0;

        //        //            if (!readingWeight)
        //        //            {
        //        //                wtNew = this.GetScaleWeight();
        //        //            }
        //        //            else
        //        //            {
        //        //                wtNew = this.grossWeight;
        //        //            }

        //        //            if (!readingWeight)
        //        //            {
        //        //                wtNew = this.GetScaleWeight();
        //        //            }
        //        //            else
        //        //            {
        //        //                wtNew = this.grossWeight;
        //        //            }

        //        //            if ((!string.IsNullOrEmpty(Convert.ToString(wtNew)))
        //        //                && (Convert.ToString(wtNew) != "0"))
        //        //            {
        //        //                if (Convert.ToInt32(wtNew) < 25)
        //        //                {
        //        //                    MessageBox.Show("Please 0 the scale.", "", MessageBoxButtons.OK);
        //        //                    break;
        //        //                }
        //        //                else
        //        //                {
        //        //                    latestGrWt = Convert.ToInt32(wtNew);
        //        //                }
        //        //            }
        //        //            else
        //        //            {
        //        //                latestGrWt = -1;
        //        //            }
        //        //        }
        //        //    } while ((latestGrWt != 0) && (latestGrWt != -1));
        //        //}
        //        #endregion Commented
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        //void bwReadScaleWt_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        //{
        //    try
        //    {
        //        if (this.isOpened)
        //        {
        //            //this.txtCartID.Text = string.Empty;
        //            //this.RunRFIDThread();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}
        #endregion Commented

        /// <summary>
        /// Function will perform action after reading transponder code.
        /// Created By  : Suvarna S.    Date : 11-April-2012
        /// Modified By : Suvarna S.    Date :
        /// Mod Reason  : 
        /// </summary>
        private void PerformAfterGettingRFIDCode(object sender, EventArgs e, bool flag)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.rfidData))
                {
                    int cartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(this.rfidData);
                    this.txtCartID.Text = Convert.ToString(cartID);

                    this.grossWeight = this.GetScaleWeight();

                    foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                    {
                        if (Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value) == cartID)
                        {
                            if (this.IsWeightReasonable())
                            {
                                dgvRow.Cells["NWt"].Value = this.grossWeight - Convert.ToInt32(dgvRow.Cells["TWt"].Value);
                                dgvRow.Cells["GWt"].Value = this.grossWeight;
                                //dgvRow.Cells["No"].Value = 1;
                                dgvRow.Cells["IsProcessed"].Value = true;
                                //break;
                            }
                        }
                        else
                        {
                            //dgvRow.Cells["No"].Value = Convert.ToInt32(dgvRow.Cells["No"].Value) + 1;
                        }
                    }

                    this.dgvPendingManifest.Sort(this.dgvPendingManifest.Columns["IsProcessed"], ListSortDirection.Ascending);
                    this.SetPendingManifestGrid();

                    //this.RefreshPercentVarianceGrid();
                }

                this.RunScaleThread();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            #region Commented
            //try
            //{
            //    if ((!string.IsNullOrEmpty(this.rfidData))
            //        && (this.rfidData != this.preservedRfidData))
            //    {
            //        int humanReadableCartID = 0;

            //        string data = this.rfidData.TrimEnd('\r');

            //        this.transponderCode = data;

            //        this.lblRFIDCode1.Text = data;

            //        bool isCodeValid = Classes.Common.IsTransponderCodeValid(data);

            //        if (isCodeValid)
            //        {
            //            if (BL.Cart.CheckMachineRedableIDExists(data))
            //            {
            //                humanReadableCartID =
            //                    BL.Cart.GetCartDetailsForMachineReadableCartID(data);
            //                //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + "Human readable = 
            //                                              " + humanReadableCartID);
            //            }

            //            this.InfoMessageCartID(VC.ToString(humanReadableCartID));

            //            this.txtCartID.Focus();

            //            if ((humanReadableCartID != 0)
            //               && (humanReadableCartID != 10000))
            //            {
            //                this.cartTenThousand = false;
            //                this.isTransponderKnown = true;
            //                this.OnCartIDLeave();
            //            }
            //            else if (humanReadableCartID == 10000)
            //            {
            //                this.cartTenThousand = true;
            //                this.txtCartID.Focus();
            //                this.txtCartID.Select();
            //            }
            //            else
            //            {
            //                //this.InsertEventRFIDThreadlog("3765 - RFID DATA = " + data + " Human readable 
            //                      = " + humanReadableCartID);
            //                this.cartTenThousand = false;
            //                MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            //                this.txtCartID.Text = string.Empty;
            //                this.txtCartID.ForeColor = Color.Black;
            //                this.isCartManuanlyEntered = true;
            //                this.txtCartID.Select();
            //                this.isTransponderKnown = false;
            //                this.rfidData = string.Empty;

            //                this.RunRFIDThread();
            //                //// Get port name
            //                //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
            //                //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
            //                //    , true);

            //                ////BackgroundWorker 
            //                //if (bwReadRFID != null)
            //                //{
            //                //    bwReadRFID.WorkerSupportsCancellation = true;
            //                //    bwReadRFID.CancelAsync();
            //                //    bwReadRFID.Dispose();
            //                //}

            //                //bwReadRFID = new BackgroundWorker();
            //                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //                //bwReadRFID.RunWorkerCompleted +=
            //                //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //                //bwReadRFID.RunWorkerAsync();
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Transponder code invalid. Try again.");
            //            this.btnSelectCartID.Select();

            //            this.RunRFIDThread();
            //            //// Get port name
            //            //rfidPort = BL.SystemSettings.SystemSettingsSelectValue(
            //            //    Convert.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
            //            //    , true);

            //            ////BackgroundWorker 
            //            //if (bwReadRFID != null)
            //            //{
            //            //    bwReadRFID.WorkerSupportsCancellation = true;
            //            //    bwReadRFID.CancelAsync();
            //            //    bwReadRFID.Dispose();
            //            //}

            //            //bwReadRFID = new BackgroundWorker();
            //            //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //            //bwReadRFID.RunWorkerCompleted +=
            //            //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //            //bwReadRFID.RunWorkerAsync();
            //        }
            //    }
            //    else
            //    {
            //        if (!string.IsNullOrEmpty(this.preservedRfidData))
            //        {
            //            //cartAlreadyProcessed = true;  
            //            if (!string.IsNullOrEmpty(this.rfidData))
            //            {
            //                this.txtCartID.Text = Convert.ToString(
            //                    BL.Cart.GetCartDetailsForMachineReadableCartID(this.rfidData));
            //            }

            //            if (this.dgvPendingManifest.Rows.Count > 0)
            //            {
            //                if (Convert.ToString(this.dgvPendingManifest.Rows[0].Cells["MachineReadableCartID"].Value)
            //                    == this.rfidData)
            //                {
            //                    MessagePopup objMessagePopup = new MessagePopup();
            //                    objMessagePopup.MessageText = "This cart was the most recent one processed.";
            //                    objMessagePopup.TimerInterval = 7000;
            //                    objMessagePopup.ShowDialog();
            //                    this.VisibleCart(false, 0, false);
            //                    this.txtCartID.Text = string.Empty;
            //                    this.txtCartID.ForeColor = Color.Black;
            //                    this.lblRFIDCode1.Text = string.Empty;
            //                    //this.rfidData = string.Empty;
            //                    //this.OnCartIDClick(sender, e);

            //                    this.isCartManuanlyEntered = true;
            //                    this.rfidData = string.Empty;
            //                }

            //                this.RunRFIDThread();
            //                ////BackgroundWorker 
            //                //if (bwReadRFID != null)
            //                //{
            //                //    bwReadRFID.WorkerSupportsCancellation = true;
            //                //    bwReadRFID.CancelAsync();
            //                //    bwReadRFID.Dispose();
            //                //}

            //                //bwReadRFID = new BackgroundWorker();
            //                //bwReadRFID.DoWork += new DoWorkEventHandler(bwReadRFID_DoWork);
            //                //bwReadRFID.RunWorkerCompleted +=
            //                //    new RunWorkerCompletedEventHandler(bwReadRFID_RunWorkerCompleted);
            //                //bwReadRFID.RunWorkerAsync();
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            //}
            #endregion Commented
        }

        private void CancelRFIDThread()
        {
            if (bwReadRFID != null)
            {
                if (this.bwReadRFID.IsBusy)
                {
                    bwReadRFID.WorkerSupportsCancellation = true;
                    bwReadRFID.CancelAsync();
                    bwReadRFID.Dispose();
                }
            }
        }

        private void CancelScaleWtThread()
        {
            if (bwReadScaleWt != null)
            {
                if (this.bwReadScaleWt.IsBusy)
                {
                    bwReadScaleWt.WorkerSupportsCancellation = true;
                    bwReadScaleWt.CancelAsync();
                    bwReadScaleWt.Dispose();
                }
            }
        }

        /// <summary>
        /// Function gets outgoing clean details from the database for selected customer.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns> Function makes changes in datatable as per client requirement 
        /// and returns datatable modified
        /// </returns>
        private DataTable DeliveryManifest(bool allCustomers)
        {
            this.emptyCarts = 0;
            this.loadedCarts = 0;
            //bool isPlant2,isPlant3,isCarts,isBags;

            DataTable dtOC = new DataTable();

            List<Entities.OutgoingCleanView> objOutgoingClean = new List<Entities.OutgoingCleanView>();

            if (!allCustomers)
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(this.customerID);
                dtOC = BL.OutgoingClean.OutgoingCleanSelectAllForCustomerWithoutEntity(this.customerID);
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectAllForCustomer(0);
                dtOC = BL.OutgoingClean.OutgoingCleanSelectAllForCustomerWithoutEntity(0);
            }


            //DataTable dtOC = new DataTable();

            if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
            {
                //dtOC = Classes.Common.ListToDataTable(objOutgoingClean);

                DataView dvFilterNew = dtOC.DefaultView;

                string filter = this.GetFilterString();

                dvFilterNew.RowFilter = filter;
                dtOC = dvFilterNew.ToTable();





                dtOC.Columns.Add("No", typeof(System.Int32));
                dtOC.Columns.Add("Items");
                dtOC.Columns.Add("BillingMethod");
                dtOC.Columns.Add("Qty");
                dtOC.Columns.Add("HangerBar");
                int number = 1;
                if ((dtOC != null) && (dtOC.Rows.Count > 0))
                {
                    foreach (DataRow dtRowOC in dtOC.Rows)
                    {
                        if (string.IsNullOrEmpty((dtRowOC["CartColor"]).ToString()))
                        {
                            dtRowOC["CartColor"] =
                                BL.Cart.GetCartColor(VC.ToInt32(dtRowOC["HumanReadableCartID"]));
                        }

                        if (string.IsNullOrEmpty((dtRowOC["BillingMethod"]).ToString()))
                        {
                            dtRowOC["BillingMethod"] = BL.LinenItemsExpected.GetBillingMethod(
                                this.customerID, VC.ToInt32(dtRowOC["OutgoingCleanID"]));
                        }

                        dtRowOC["HangerBar"] =
                                BL.Manifest.GetHangerBarFromOutgoingCleanNumber(VC.ToString(dtRowOC["OutgoingCleanNumber"]));

                        dtRowOC["No"] = number;
                        List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem
                            = new List<Entities.OutgoingCleanLinenItemsWithName>();
                        objOutgoingCleanLinenItem =
                            BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                            VC.ToString(dtRowOC["OutgoingCleanNumber"]));

                        if (objOutgoingCleanLinenItem != null)
                        {
                            DataTable dtItems =
                                Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                            DataView dvFilter = dtItems.DefaultView;
                            dvFilter.RowFilter = "LinenItemID <> 0";
                            dtItems = dvFilter.ToTable();

                            dtItems.DefaultView.ToTable(true, "LinenItemID");

                            if ((dtItems != null) && (dtItems.Rows.Count > 0))
                            {
                                foreach (DataRow dtRowItem in dtItems.Rows)
                                {
                                    string[] itemCodes = VC.ToString(dtRowOC["Items"]).Trim().Split(' ');

                                    if (!itemCodes.Contains(VC.ToString(dtRowItem["Abbreviation"])))
                                    {
                                        dtRowOC["Items"] = dtRowOC["Items"] + " " + dtRowItem["Abbreviation"];
                                        dtRowOC["Qty"] = dtRowItem["Quanity"];
                                    }

                                    if (Convert.ToInt32(dtRowItem["PhysicalCountEntryMode"].ToString()) == 6 ||
                                        Convert.ToInt32(dtRowItem["PhysicalCountEntryMode"].ToString()) == 7 ||
                                        Convert.ToInt32(dtRowItem["PhysicalCountEntryMode"].ToString()) == 8)
                                    {
                                        dtRowOC["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(dtRowItem["PhysicalCountEntryMode"].ToString()));
                                    }
                                }
                               

                                //Added by Umesh on 24/03/2023

                                //if (dtRowOC["Items"].ToString() == ".")
                                //{
                                //    dtRowOC["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(dtRowOC["PhysicalCountEntryMode"].ToString()));
                                //}

                                this.loadedCarts = this.loadedCarts + 1;
                            }
                            else
                            {
                                dtRowOC["Items"] = ">>>Empty Cart<<<";
                                this.emptyCarts = this.emptyCarts + 1;
                            }
                        }

                     

                        number++;
                    }
                }
            }

            return dtOC;
        }

        /// <summary>
        /// Function sets visibility and header text of datagridview.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By : ravi kuchimanchi    Date : 04th Dec 2012
        /// Mod Reason  : As per the Task List, it was requested to change the column header for CCTNumber to CCT#
        /// </summary>
        private void SetVisibilityAndHeaderText()
        {
            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = true;
            }
            else
            {
                this.dgvPendingManifest.Columns["Delete"].Visible = false;
            }
            //Implemented by Ravi to change the Column Header for CCTNumber
            this.dgvPendingManifest.Columns["CCTNumber"].HeaderText = "CCT#";

            this.dgvPendingManifest.Columns["ColorVisual"].Visible = false;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].Visible = false;
            this.dgvPendingManifest.Columns["CustomerID"].Visible = false;
            this.dgvPendingManifest.Columns["IsCartManualyEntered"].Visible = false;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].HeaderText = "Processed";
            this.dgvPendingManifest.Columns["Division"].HeaderText = "Cost Center";
            this.dgvPendingManifest.Columns["DeliverToName"].HeaderText = "Customer";
            this.dgvPendingManifest.Columns["CustomerDivisionID"].Visible = false;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvPendingManifest.Columns["MachineReadableCartID"].Visible = false;
            this.dgvPendingManifest.Columns["CartsCompleted"].Visible = false;
            this.dgvPendingManifest.Columns["GrossWeight"].Visible = false;
            this.dgvPendingManifest.Columns["TareWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NetWeight"].Visible = false;
            this.dgvPendingManifest.Columns["NWt"].HeaderText = "Cart Net Wt.";
            this.dgvPendingManifest.Columns["GWt"].HeaderText = "Cart Gross Wt.";
            this.dgvPendingManifest.Columns["TWt"].HeaderText = "Cart Tare Wt.";
            this.dgvPendingManifest.Columns["Manifested"].Visible = false;
            this.dgvPendingManifest.Columns["IsDeleted"].Visible = false;
            this.dgvPendingManifest.Columns["UserID"].Visible = false;
            // this.dgvPendingManifest.Columns["DateTimeProcessed"].Visible = false;
            //this.dgvPendingManifest.Columns["EntityState"].Visible = false;
            //this.dgvPendingManifest.Columns["EntityKey"].Visible = false;
            this.dgvPendingManifest.Columns["Items"].HeaderText = "Linen Item Code(s)";
            this.dgvPendingManifest.Columns["No"].HeaderText = "Seq.";
            this.dgvPendingManifest.Columns["BillingMethod"].Visible = false;
            this.dgvPendingManifest.Columns["Qty"].Visible = false;
            this.dgvPendingManifest.Columns["CartColor"].HeaderText = "Cart Color";
            this.dgvPendingManifest.Columns["OutgoingCleanNumber"].Visible = false;
            this.dgvPendingManifest.Columns["IsProcessed"].Visible = false;
            this.dgvPendingManifest.Columns["PlantId"].Visible = false;
            this.dgvPendingManifest.Columns["HangerBar"].HeaderText = "Hanger Bar";

            //this.dgvPendingManifest.Columns["CCTNumber"].Visible = false;


            this.dgvPendingManifest.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);

        }




        private string GetFilterString()
        {
            string filter = string.Empty;

            if (chkPlant2.Checked && chkPlant3.Checked)
            {
                filter = "PlantId in (2,3)";
            }
            else if (!chkPlant2.Checked && chkPlant3.Checked)
            {
                filter = "PlantId in (3)";
            }
            else if (chkPlant2.Checked && !chkPlant3.Checked)
            {
                filter = "PlantId in (2)";
            }
            else if (!chkPlant2.Checked && !chkPlant3.Checked)
            {
                filter = "PlantId not in (2,3)";
            }



            if (!chkCarts.Checked && chkBags.Checked)
            {
                filter = filter + " AND ";
                filter = filter + "HumanReadableCartID <0";
            }
            else if (chkCarts.Checked && !chkBags.Checked)
            {
                filter = filter + " AND ";
                filter = filter + "HumanReadableCartID >0";
            }
            else if (!chkCarts.Checked && !chkBags.Checked)
            {
                filter = filter + " AND ";
                filter = filter + "HumanReadableCartID >0 AND HumanReadableCartID <0";
            }
            //if (chkCarts.Checked)
            //{
            //    filter = filter + " AND ";
            //    filter = filter + "HumanReadableCartID >0";
            //}
            //if (chkBags.Checked)
            //{
            //    filter = filter + " AND ";
            //    filter = filter + "HumanReadableCartID < 0";
            //}


            return filter;
        }

        /// <summary>
        /// Function set display index of datagridview columns.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date : 04th Dec 2012
        /// Mod Reason  : 
        /// </summary>
        private void SetDisplayIndex()
        {
            this.dgvPendingManifest.Columns["No"].DisplayIndex = 0;
            this.dgvPendingManifest.Columns["DateTimeProcessed"].DisplayIndex = 1;
            this.dgvPendingManifest.Columns["DeliverToName"].DisplayIndex = 2;
            this.dgvPendingManifest.Columns["Division"].DisplayIndex = 3;
            this.dgvPendingManifest.Columns["CCTNumber"].DisplayIndex = 4;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].DisplayIndex = 5;
            this.dgvPendingManifest.Columns["CartColor"].DisplayIndex = 6;
            this.dgvPendingManifest.Columns["HangerBar"].DisplayIndex = 7;
            this.dgvPendingManifest.Columns["Items"].DisplayIndex = 8;
            //Added by Yogesh Gugale 28-May-2019 Changes the display index as per richard inputs
            this.dgvPendingManifest.Columns["GWt"].DisplayIndex = 9;

            this.dgvPendingManifest.Columns["TWt"].DisplayIndex = 10;
            this.dgvPendingManifest.Columns["NWt"].DisplayIndex = 11;
            this.dgvPendingManifest.Columns["OutgoingCleanID"].DisplayIndex = 12;
            this.dgvPendingManifest.Columns["CustomerID"].DisplayIndex = 13;
            this.dgvPendingManifest.Columns["CustomerDivisionID"].DisplayIndex = 14;
            this.dgvPendingManifest.Columns["MachineReadableCartID"].DisplayIndex = 15;
            this.dgvPendingManifest.Columns["CartsCompleted"].DisplayIndex = 16;
            this.dgvPendingManifest.Columns["GrossWeight"].DisplayIndex = 17;
            this.dgvPendingManifest.Columns["TareWeight"].DisplayIndex = 18;
            this.dgvPendingManifest.Columns["NetWeight"].DisplayIndex = 19;
            this.dgvPendingManifest.Columns["Manifested"].DisplayIndex = 20;
            this.dgvPendingManifest.Columns["IsDeleted"].DisplayIndex = 21;
            this.dgvPendingManifest.Columns["UserID"].DisplayIndex = 22;
            //  this.dgvPendingManifest.Columns["DateTimeProcessed"].DisplayIndex = 21;
            //this.dgvPendingManifest.Columns["EntityState"].DisplayIndex = 22;
            //this.dgvPendingManifest.Columns["EntityKey"].DisplayIndex = 23;
        }

        /// <summary>
        /// Function sets width of datagridview columns.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By : Ravi Kuchimanchi             Date : 04th N
        /// Mod Reason  : Adjusted Width for the column Division
        /// </summary>
        private void SetWidth()
        {
            //Added by Yogesh Gugale 28-May-2019 Changes the width as per richard inputs to view linen items clearly
            this.dgvPendingManifest.Columns["DateTimeProcessed"].Width =
                ((this.dgvPendingManifest.Width * 14) / 100);
            //width increased by Umesh on 10/08/2022
            //this.dgvPendingManifest.Columns["DeliverToName"].Width =
            //    ((this.dgvPendingManifest.Width * 11) / 100);
            this.dgvPendingManifest.Columns["DeliverToName"].Width =
               ((this.dgvPendingManifest.Width * 19) / 100);
            this.dgvPendingManifest.Columns["HumanReadableCartID"].Width =
                ((this.dgvPendingManifest.Width * 5) / 100);
            this.dgvPendingManifest.Columns["Division"].Width =
               ((this.dgvPendingManifest.Width * 6) / 100);            //10 9
            this.dgvPendingManifest.Columns["Items"].Width =
                ((this.dgvPendingManifest.Width * 16) / 100);          //13   20
            this.dgvPendingManifest.Columns["No"].Width =                 //8  6
                ((this.dgvPendingManifest.Width * 5) / 100);
            this.dgvPendingManifest.Columns["CartColor"].Width =
                ((this.dgvPendingManifest.Width * 11) / 100);      //8 7
            this.dgvPendingManifest.Columns["HangerBar"].Width =
                ((this.dgvPendingManifest.Width * 5) / 100);      //8 7

            this.dgvPendingManifest.Columns["NWt"].Width =
                ((this.dgvPendingManifest.Width * 5) / 100);     //8     7
            this.dgvPendingManifest.Columns["GWt"].Width =
                ((this.dgvPendingManifest.Width * 6) / 100);    //8   7
            this.dgvPendingManifest.Columns["TWt"].Width =
                ((this.dgvPendingManifest.Width * 5) / 100);    //8  6
            this.dgvPendingManifest.Columns["CCTNumber"].Width =
                ((this.dgvPendingManifest.Width * 6) / 100);       //10  8
            //this.dgvPendingManifest.Columns["HumanReadableCartID"].Width =
            //    ((this.dgvPendingManifest.Width * 8) / 100);
        }

        /// <summary>
        /// Function does necessary grid settings.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By : Ravi K        Date : 29th Oct 2013
        /// Mod Reason  : Added if condition to arrange the Order of the Pink Carts 
        ///               in Descending if the cart is processed thru CP.
        /// Mod Reason  :
        /// </summary>
        private void SetPendingManifestGrid()
        {
            int processedCount = 0;
            int nonProcessedCount = 0;

            int processedRooms = 0;
            int nonProcessedRooms = 0;

            int processedFAndB = 0;
            int nonProcessedFAndB = 0;

            int processedSpa = 0;
            int nonProcessedSpa = 0;

            int totalNetWt = 0;

            //Added by Ravi K on 29th Oct 2013 to Display the Carts in 
            //Pink background if the carts are processed thru CP.
            if (VC.ToBoolean(this.dgvPendingManifest.Columns["IsProcessed"]))
            {
                this.dgvPendingManifest.Sort(this.dgvPendingManifest.Columns["IsProcessed"], ListSortDirection.Ascending);
            }
            else
            {
                this.dgvPendingManifest.Sort(this.dgvPendingManifest.Columns["IsProcessed"], ListSortDirection.Descending);
            }

            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
             
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    row.Cells["CartColor"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                               Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.
                        ToHexColorContras(Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                    row.Cells["CartColor"].Style.ForeColor = foreColor;
                }

                if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    if (row.Cells["CartColor"].Value.ToString() == "<Plastic Bag>")
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Black;
                      
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        /*string machID = BL.Cart.GetMachineReadableCartID(Convert.ToInt32(row.Cells["HumanReadableCartID"].Value));

                        if (!string.IsNullOrEmpty(machID))
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        }
                        else
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                        }*/

                    }
                }
                else
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                }

                //Added by Umesh on 19/06/2023
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["NWt"].Value)))
                {
                    totalNetWt = totalNetWt + Convert.ToInt32(row.Cells["NWt"].Value);
                }

                row.Cells["DeliverToName"].Style.BackColor = Color.Pink;
                row.Cells["HumanReadableCartID"].Style.BackColor = Color.White;
                row.Cells["Division"].Style.BackColor = Color.Pink;
                row.Cells["Items"].Style.BackColor = Color.Pink;
                row.Cells["No"].Style.BackColor = Color.Pink;
                row.Cells["NWt"].Style.BackColor = Color.Pink;
                row.Cells["GWt"].Style.BackColor = Color.Pink;
                row.Cells["TWt"].Style.BackColor = Color.Pink;
                row.Cells["CCTNumber"].Style.BackColor = Color.Pink;

                if (Convert.ToBoolean(row.Cells["IsProcessed"].Value))
                {
                    row.Cells["DeliverToName"].Style.BackColor = Color.PaleGreen;
                    row.Cells["HumanReadableCartID"].Style.BackColor = Color.White;
                    row.Cells["Division"].Style.BackColor = Color.PaleGreen;
                    row.Cells["Items"].Style.BackColor = Color.PaleGreen;
                    row.Cells["No"].Style.BackColor = Color.PaleGreen;
                    row.Cells["NWt"].Style.BackColor = Color.PaleGreen;
                    row.Cells["GWt"].Style.BackColor = Color.PaleGreen;
                    row.Cells["TWt"].Style.BackColor = Color.PaleGreen;
                    row.Cells["CCTNumber"].Style.BackColor = Color.PaleGreen;

                    processedCount++;

                    switch (Convert.ToString(row.Cells["CustomerDivisionID"].Value))
                    {
                        case "1":
                            processedRooms++;
                            break;

                        case "2":
                            processedFAndB++;
                            break;

                        case "3":
                            processedSpa++;
                            break;

                        default:
                            break;
                    }
                }
                else
                {
                    nonProcessedCount++;

                    switch (Convert.ToString(row.Cells["CustomerDivisionID"].Value))
                    {
                        case "1":
                            nonProcessedRooms++;
                            break;

                        case "2":
                            nonProcessedFAndB++;
                            break;

                        case "3":
                            nonProcessedSpa++;
                            break;

                        default:
                            break;
                    }
                    setLogForNonProcessed(row);
                }
            }

            this.SetVisibilityAndHeaderText();
            this.SetDisplayIndex();
            this.SetWidth();

            //Added by Yogesh Hugale 28-May-2019 to set the alignment of header cell and value
            this.dgvPendingManifest.Columns["No"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPendingManifest.Columns["No"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvPendingManifest.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            foreach (DataGridViewRow row in this.dgvPendingManifest.Rows)
            {
                if (row.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                {
                    row.Cells["Items"].Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    Font fnt = new System.Drawing.Font("Sans Serif", 9);

                    row.Cells["Items"].Style.Font = fnt;
                }
            }

            this.dgvPendingManifest.Columns["NWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["GWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Format = "#,#";
            this.dgvPendingManifest.Columns["TWt"].ValueType = typeof(Int32);
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Format = "#,#";

            this.dgvPendingManifest.Columns["NWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["NWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["GWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["GWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["TWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvPendingManifest.Columns["TWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.lblProcessedRoomsValue.Text = Convert.ToString(nonProcessedRooms);
            this.lblProcessedFAndBValue.Text = Convert.ToString(nonProcessedFAndB);
            this.lblProcessedSpaValue.Text = Convert.ToString(nonProcessedSpa);

            this.lblManifestedRoomsValue.Text = Convert.ToString(processedRooms);
            this.lblManifestedFAndBValue.Text = Convert.ToString(processedFAndB);
            this.lblManifestedSpaValue.Text = Convert.ToString(processedSpa);

            this.lblProcessedTotalValue.Text = Convert.ToString(nonProcessedCount);
            this.lblManifestedTotalValue.Text = Convert.ToString(processedCount);


            //Added by Umesh on 19/06/2023
            this.lblTotalNetWt.Text = "Total Net Wt. -  " + VC.ToString(String.Format("{0:#,#}", totalNetWt)) + " Lbs.";
        }
        private void setLogForNonProcessed(DataGridViewRow row)
        {
            string CustName=row.Cells["DeliverToName"].Value== DBNull.Value?"":Convert.ToString(row.Cells["DeliverToName"].Value);
            string OutGoingCleanID = row.Cells["OutGoingCleanID"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["OutGoingCleanID"].Value);
            string OutgoingCleanNumber = row.Cells["OutgoingCleanNumber"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["OutgoingCleanNumber"].Value);
            string CartId = row.Cells["HumanReadableCartID"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["HumanReadableCartID"].Value);
            string CustomerDivisionID = row.Cells["CustomerDivisionID"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["CustomerDivisionID"].Value);
            string PlantId = row.Cells["PlantId"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["PlantId"].Value);
            DateTime DateTimeProcessed = row.Cells["DateTimeProcessed"].Value == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row.Cells["DateTimeProcessed"].Value);

            string path = Application.StartupPath + "\\CleanShippingNotProcessed\\" + CustName;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            string FilePath = CustName + "_" + DateTime.Now.ToString("yyyy-MM-dd  hh.mm tt") + "_" + "log.txt";
            string FileContent = String.Format("CustomerName {0} with CartId={1} ,OutgoingCleanNumber={2}, CustomerDivisionID={3}, PlantId={4}, DateTimeProcessed={5} with OutGoingCleanID={6} is NotProcessed."+ System.Environment.NewLine
                , CustName, CartId, OutgoingCleanNumber, CustomerDivisionID, PlantId, DateTimeProcessed.ToString("yyyy-MM-dd hh.mm tt"), OutGoingCleanID);
            string fullPath = Path.Combine(path, FilePath);
            if (!FilterId.Contains(OutGoingCleanID))
            File.AppendAllText(fullPath, FileContent);
            FilterId.Add(OutGoingCleanID);
        }
        /// <summary>
        /// Function will get data from outgoing clean cart table
        /// for which manifest is pending.
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetPendingManifestCartsForCustomerAndDivision(bool allCustomers)
        {
            this.FilterGrid(allCustomers);

            this.RefreshPercentVarianceGrid();
        }

        private void FilterGrid(bool allCustomers)
        {
            try
            {
                DataTable dtOC = this.DeliveryManifest(allCustomers);
                dtOC.Columns.Add("NWt", typeof(decimal));
                dtOC.Columns.Add("GWt", typeof(decimal));
                dtOC.Columns.Add("TWt", typeof(decimal));

                //dtOC.Columns.Add("PlantId", typeof(string));

                if ((dtOC != null) && (dtOC.Rows.Count > 0))
                {
                    foreach (DataRow dtRow in dtOC.Rows)
                    {

                        ////Added by Umesh on 20 July 2023 for adding the plant id for filtering on that basis
                        //dtRow["PlantId"] = BL.OutgoingClean.GetPlantIdFromOutgoingClean(VC.ToString(dtRow["OutgoingCleanNumber"]));


                        //string 

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                        {
                            dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                        {
                            if (Convert.ToDecimal(dtRow["GrossWeight"]) == 0)
                            {
                                //Written by Ravi K on 23rd Oct 2013 to avoid the 
                                //exeception raised while processign an emtoy cart
                                //after clicking on Bag
                                if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                                {
                                    dtRow["GWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                                    dtRow["NWt"] = 0;
                                }
                                else
                                {
                                    dtRow["GWt"] = 0;
                                    dtRow["NWt"] = 0;
                                }
                            }
                            else
                            {
                                dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                            }
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                        {
                            dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["DateTimeProcessed"])))
                        {
                            dtRow["DateTimeProcessed"] = Convert.ToDateTime(dtRow["DateTimeProcessed"]).ToString("MM/dd/yyyy hh:mm tt");
                        }
                    }

                 

                    DataView dvSort = dtOC.DefaultView;
                    dvSort.Sort = "No DESC";
                    dtOC = dvSort.ToTable();

                    this.dgvPendingManifest.DataSource = dtOC;
                    this.GetCartPickedupDeliveredQuantities(this.CustomerID);
                    this.SetPendingManifestGrid();
                }
                else
                {

                    this.dgvPendingManifest.DataSource = null;
                    this.dgvPendingManifest.Columns["Delete"].Visible = false;
                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            //List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            //objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
            //    this.customerID);

            //if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            //{
            //    DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
            //    dtCustDiv.Columns.Add("Division");

            //    foreach (DataRow dtRow in dtCustDiv.Rows)
            //    {
            //        dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
            //            VC.ToInt32(dtRow["CustomerDivisionID"]));
            //    }

            //    if (dtCustDiv.Rows.Count > 1)
            //    {
            //        DataView dvFilter = dtCustDiv.DefaultView;
            //        dvFilter.RowFilter = "Division = 'Rooms'";
            //        dtCustDiv = dvFilter.ToTable();
            //    }

            //    if (dtCustDiv.Rows.Count == 1)
            //    {
            //        this.divisionID = VC.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
            //        this.btnSelectCustomerDivision.Text = VC.ToString(dtCustDiv.Rows[0]["Division"]).
            //            ToString().Replace("&", "&&");
            this.AfterDivisionSettings();
            //        this.RunRFIDThread();
            //        this.RefreshPercentVarianceGrid();
            //        this.Cursor = Cursors.Default;
            //    }
            //    else
            //    {
            this.btnSelectCustomerDivision.Text = "Select &Customer Division";

            this.txtCartID.Enabled = false;
            //Added by Ravi  K on 26th July 2013 to display ahour glass after selecting the Customer
            //and the division.
            this.Cursor = Cursors.WaitCursor;
            //commented below function call as this was mentioned in the function AfterDivisionSettings
            //by Ravi K on 26th Nov 2013.
            //this.GetPendingManifestCartsForCustomerAndDivision(false);
            //this.txtCartID.Select();
            this.btnNoCart.Enabled = false;
            this.btnBaselinePeriod.Enabled = false;
            this.btnCreateDM.Enabled = false;
            this.btnEditCartContents.Enabled = false;
            this.btnPrintTicket.Enabled = true;
            this.btnEmpty.Enabled = false;
            //this.dgvPendingManifest.DataSource = null;
            this.CancelRFIDThread();
            //this.dgvPercentVarianceItems.DataSource = null;

            //this.GetBaseLineDetailsForCustAndDiv();
            this.Cursor = Cursors.Default;
            //    }

            //}
        }

        /// <summary>
        /// Function will does setting after the division is set
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AfterDivisionSettings()
        {
            //Added by Ravi  K on 26th July 2013 to display ahour glass after selecting the Customer
            //and the division.
            this.Cursor = Cursors.WaitCursor;
            this.txtCartID.Enabled = true;
            this.GetPendingManifestCartsForCustomerAndDivision(false);
            this.txtCartID.Select();
            this.btnNoCart.Enabled = true;
            this.btnBaselinePeriod.Enabled = true;
            this.btnCreateDM.Enabled = true;
            this.btnEditCartContents.Enabled = true;
            this.btnPrintTicket.Enabled = true;
            this.GetBaseLineDetailsForCustAndDiv();
            this.btnCartPacker.Enabled = true;
            this.btnManifestCart.Enabled = true;
        }

        /// <summary>
        /// Function opens select form to select division
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By : Ravi K        Date : 12the Jul 2013
        /// Mod Reason  : Enables the button Manifest this cart only after 
        ///               making the customer selection by the user.
        /// </summary>
        private void OnSelectCustomerClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                , this.menuName, 1);

            #region Commented
            //commented by Ravi K on 17th July as the below functionality was modified as per the
            //requirement asked by Richard to switch between CS-New and CartPacker screens.
            //objSelectForm.ShowDialog();

            //if (objSelectForm.ValueMember != 0)
            //{
            //    this.customerID = objSelectForm.ValueMember;
            //    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
            //    this.btnSelectCustomerDivision.Enabled = true;

            //    this.btnSelectCustomerDivision.Select();

            //    this.GetCustomerDivision();

            //    if (this.dgvPendingManifest.Rows.Count > 0)
            //    {
            //        //this.btnCreateDM.Enabled = true;
            //        //this.btnEditCartContents.Enabled = true;

            //        //Added by Ravi K on 12th July 2013 to enable the new button manifest
            //        //this cart after selecting the customer only when the user intends to
            //        //mark a cart as ready to manifesting.
            //        this.btnManifestCart.Enabled = true;
            //        this.btnCartPacker.Enabled = true;
            //    }
            //    else
            //    {
            //        this.btnManifestCart.Enabled = false;
            //        this.btnCartPacker.Enabled = false;
            //    }
            //}
            #endregion commented

            if ((this.customerID != 0) && (this.screenOpenedFrom.Contains("Cart Packer")))
            {
                if (IsOpenedFromCP)
                {
                    objSelectForm.ValueMember = this.CustomerID;
                    this.btnSelectCustomer.Text = this.CustomerName;
                    this.IsOpenedFromCP = false;
                }
                else
                {
                    objSelectForm.ShowDialog();

                    if (objSelectForm.ValueMember != 0)
                    {
                        this.customerID = objSelectForm.ValueMember;
                        this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                        this.CustomerName = this.btnSelectCustomer.Text;
                        this.FillDMList();

                        //Written by Ravi K on 17th Oct 2013 to display the Qty's Pickedup
                        //yesterday and delivered Today.
                        this.GetCartPickedupDeliveredQuantities(this.customerID);
                    }
                }

            }
            else
            {
                objSelectForm.ShowDialog();

                if (objSelectForm.ValueMember != 0)
                {
                    this.customerID = objSelectForm.ValueMember;
                    this.btnSelectCustomer.Text = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                    this.CustomerName = this.btnSelectCustomer.Text;
                    this.FillDMList();
                    //Written by Ravi K on 17th Oct 2013 to display the Qty's Pickedup
                    //yesterday and delivered Today.
                    this.GetCartPickedupDeliveredQuantities(this.customerID);
                }
            }

            this.btnSelectCustomerDivision.Enabled = true;

            this.btnSelectCustomerDivision.Select();

            this.GetCustomerDivision();

            if ((this.dgvPendingManifest.Rows.Count > 0) && (VC.ToInt32(this.lblManifestedTotalValue.Text) != 0))
            {
                this.btnCreateDM.Enabled = true;
                this.btnEditCartContents.Enabled = true;
            }
            else
            {
                if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    if (Convert.ToBoolean(this.dgvPendingManifest.SelectedRows[this.dgvPendingManifest.
                        Rows[0].Index].Cells["IsProcessed"].Value))
                    {
                        this.btnManifestCart.Enabled = true;
                    }
                }
                else
                {
                    this.btnManifestCart.Enabled = false;
                }
            }
        }

        /// <summary>
        /// Function will set cart icon control visibility
        /// Created By  : Suvarna S.    Date : 02-November-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void VisibleCart(bool visiblityFlag, int swivelQty, bool hangerBar)
        {
            this.lblCartID.Visible = visiblityFlag;
            this.lblTareWt.Visible = visiblityFlag;
            this.lblCartColor.Visible = visiblityFlag;
            this.shpWheelOne.Visible = visiblityFlag;
            this.shpWheelTwo.Visible = visiblityFlag;

            if (hangerBar)
            {
                lblHangerbarLine.Visible = true;
            }
            else
            {
                lblHangerbarLine.Visible = false;
            }

            System.Drawing.Font fontStyleOriginal = new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Regular);
            System.Drawing.Font fontStyle = new System.Drawing.Font("Microsoft Sans Serif", 20, FontStyle.Italic);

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

        /// <summary>
        /// Function will set cart icon backcolor and fore color of labes on it
        /// Created By  : Suvarna S.    Date : 02-November-2012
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

                this.lblCartColor.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));
                this.lblTareWt.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                      Classes.Common.ToHexColor(colorRGB)));
                this.lblCartID.ForeColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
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

                System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                  Classes.Common.ToHexColor(colorRGB)));

                Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);
                this.lblCartColor.ForeColor = clrContras;
                this.lblTareWt.ForeColor = clrContras;
                this.lblCartID.ForeColor = clrContras;
            }
        }

        /// <summary>
        /// Function deletes data from OC and updates the datagridview
        /// Created By  : Suvarna S.    Date : 19-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnPendingManifestCellClick(int index)
        {
            if (!string.IsNullOrEmpty(VC.ToString(
                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value)))
            {
                int cartID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["HumanReadableCartID"].Value);

                int custID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerID"].Value);

                int divID = VC.ToInt32(
                                this.dgvPendingManifest.Rows[index].Cells["CustomerDivisionID"].Value);

                string outgoingCleanNumber = Convert.ToString(
                    this.dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value);

                if (!string.IsNullOrEmpty(outgoingCleanNumber))
                {
                    BL.OutgoingClean.OutgoingCleanDelete(outgoingCleanNumber);
                    BL.OutgoingClean.OutgoingCleanLinenItemDelete(outgoingCleanNumber);

                    this.GetPendingManifestCartsForCustomerAndDivision(false);
                }
                else
                {
                    if (index != 0)
                    {
                        if (this.dgvPendingManifest.Rows.Count > 0)
                        {
                            this.dgvPendingManifest.Rows.RemoveAt(index);
                        }
                    }
                }

                if (index != 0)
                {
                    if (this.dgvPendingManifest.Rows.Count > index)
                    {
                        this.dgvPendingManifest.Rows[index - 1].Selected = true;
                    }
                    else if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[this.dgvPendingManifest.Rows.Count - 1].Selected = true;
                    }
                }
                else
                {
                    if (this.dgvPendingManifest.Rows.Count > 0)
                    {
                        this.dgvPendingManifest.Rows[0].Selected = true;
                    }
                }
            }
        }

        private void GetKeyItemsOfIdentifiedCart(int cartID, string outgoingCleanNumber)
        {
            //List<Entities.vwOutgoingCleanLinenItemsProductionLevel> objOutgoingCleanLinenItems =
            //    new List<Entities.vwOutgoingCleanLinenItemsProductionLevel>();
            //objOutgoingCleanLinenItems = BL.OutgoingClean.vwOutgoingCleanLinenItemsSelect(outgoingCleanNumber);

            DataTable dtLinenItems =
                BL.LinenItem.LinenItemSelectForCustomerCategories(
                customerID, "1,2,3");

            dtLinenItems.Columns.Add("BasePercentVariance", typeof(System.Decimal));
            dtLinenItems.Columns.Add("PercentInCurrntDM", typeof(System.Decimal));
            dtLinenItems.Columns.Add("PercentVariance");

            foreach (DataRow dtRow in dtLinenItems.Rows)
            {
                int id = 0;

                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                {
                    id = Convert.ToInt32(dtRow["ID"]);
                }

                // Get variance value from database for item.
                dtRow["BasePercentVariance"] =
                    BL.ProcessedAvgRepresentationData.GetLinenItemPercentVarianceValue(id);

                decimal itemWt = 0;
                decimal totalItemWt = 0;

                List<Entities.vwOutgoingCleanLinenItem> objOutgoingClean =
                    BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                    outgoingCleanNumber);

                DataTable dtOcItems = Classes.Common.ListToDataTable(objOutgoingClean);

                // If selected item found in OC, get total net wt of that item
                foreach (DataRow row in dtOcItems.Rows)
                {
                    if (Convert.ToInt32(row["LinenItemID"]) == Convert.ToInt32(dtRow["ID"]))
                    {
                        if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                        {
                            itemWt = itemWt + Convert.ToDecimal(row["NetWeight"]);
                        }
                    }
                    totalItemWt = totalItemWt + itemWt;
                }

                // Get percent of item in current DM
                decimal PercentInThisDM = Math.Round(
                    Convert.ToDecimal(dtRow["BasePercentVariance"]), 1);

                // Calculate average percentage
                decimal agvPer = 0;

                if (totalItemWt > 0)
                {
                    agvPer = Math.Round((Convert.ToDecimal(itemWt) * 100) / totalItemWt, 1);
                }

                if (itemWt > 0)
                {
                    dtRow["PercentInCurrntDM"] = agvPer;
                }
                else
                {
                    dtRow["PercentInCurrntDM"] = "0";
                }

                // Calcuate variance value.
                decimal calcualtedValue = 0;

                if (PercentInThisDM != 0)
                {
                    calcualtedValue = ((agvPer / PercentInThisDM) - 1) * 100;
                }

                if (itemWt > 0)
                {
                    if (calcualtedValue >= 0)
                    {
                        dtRow["PercentVariance"] = "+" +
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                    else
                    {
                        dtRow["PercentVariance"] =
                            String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                    }
                }
                else
                {
                    //dtRow["PercentVariance"] = "??????????";
                    dtRow["PercentVariance"] = "-100";
                }
            }

            // Set datasource to grid and do grid settings.
            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
            {
                this.dgvPercentVarianceItems.DataSource = dtLinenItems;
                this.SetGrid();
            }
        }

        /// <summary>
        /// Function will set volumn visibility for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibility()
        {
            this.dgvPercentVarianceItems.Columns["ID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["LinenItemCategoryID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Abbreviation"].Visible = false;
            this.dgvPercentVarianceItems.Columns["IsDeleted"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CustomerDivisionID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Owner"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CustomerID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["UnitCostInDollar"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Locked"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CreatedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["UpdatedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["ModifiedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Notes"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Department"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Status"].Visible = false;
            this.dgvPercentVarianceItems.Columns["PercentVarianceTest"].Visible = false;
            this.dgvPercentVarianceItems.Columns["EntityState"].Visible = false;
            this.dgvPercentVarianceItems.Columns["EntityKey"].Visible = false;
        }

        /// <summary>
        /// Function will set header text and text alignments for Item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetHeaderTextAndDisplayIndexAndTextAlignment()
        {
            this.dgvPercentVarianceItems.Columns["Name"].HeaderText = "Item";
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].HeaderText = "Baseline %";
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].HeaderText = "% Rep. Today's Deliveries";
            this.dgvPercentVarianceItems.Columns["PercentVariance"].HeaderText = "% Variance from Baseline";

            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentVariance"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentVariance"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvPercentVarianceItems.Columns["Name"].DisplayIndex = 0;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].DisplayIndex = 2;
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].DisplayIndex = 1;
        }

        /// <summary>
        /// Function will set column width for Item list grid.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnWidth()
        {
            this.dgvPercentVarianceItems.Columns["Name"].Width =
                ((this.dgvPercentVarianceItems.Width * 30) / 100);
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].Width =
                ((this.dgvPercentVarianceItems.Width * 21) / 100);
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Width =
                ((this.dgvPercentVarianceItems.Width * 24) / 100);
            this.dgvPercentVarianceItems.Columns["PercentVariance"].Width =
               ((this.dgvPercentVarianceItems.Width * 20) / 100);
        }

        /// <summary>
        /// Function sets text color for variance value in item list grid based on value range.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetTextColour()
        {
            foreach (DataGridViewRow row in this.dgvPercentVarianceItems.Rows)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["PercentVariance"].Value)))
                {
                    if (Convert.ToString(row.Cells["PercentVariance"].Value) == "-100")
                    {
                        if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Green;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > 33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 66))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -66)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= -33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Red;
                            row.Cells["BasePercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["Name"].Style.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        row.Cells["PercentVariance"].Style.ForeColor = Color.Green;
                        row.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Green;
                        row.Cells["BasePercentVariance"].Style.ForeColor = Color.Green;
                        row.Cells["Name"].Style.ForeColor = Color.Green;
                    }
                }
            }
        }

        /// <summary>
        /// Function does datagridview settings for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetColumnVisibility();
            this.SetHeaderTextAndDisplayIndexAndTextAlignment();
            this.SetColumnWidth();
            this.SetTextColour();
        }

        /// <summary>
        /// Function gets cart details for cart entered like its tare wt and color 
        /// and sets to appropriate controls.
        /// Created By  : Suvarna S.    Date : 01-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCartDetails()
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = BL.Cart.CartSelectSingle(VC.ToInt32(this.txtCartID.Text.Trim()));

            if ((objCart != null) && (objCart.Count > 0))
            {
                this.lblTareNumber.Text = VC.ToString(objCart[0].TareWeight);
                this.lblTareWt.Text = VC.ToString(objCart[0].TareWeight);
                this.lblCartColor.Text = VC.ToString(objCart[0].Color);
                this.lblRFIDCode.Text = VC.ToString(objCart[0].MachineRedableCartID);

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
            }
        }

        /// <summary>
        /// Function gets cart data from database for entered cart
        /// and sets into the labels.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By : Ravi K        Date : 16th July 2013
        /// Mod Reason  : Added Validation to recognize an unknown xponder
        ///               and open up the cart editor screen to update/insert the 
        ///               Cart data into the Database
        /// </summary>
        private void OnCartIDLeave()
        {
            try
            {
                int cartID = 0;
                if (!string.IsNullOrEmpty(this.rfidData))
                {
                    cartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(this.rfidData);
                    this.txtCartID.Text = Convert.ToString(cartID);
                }
                else
                {
                    cartID = Convert.ToInt32(this.txtCartID.Text.Trim());
                }
                if (!string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    this.GetCartDetails();

                    this.grossWeight = this.GetScaleWeight();

                    foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                    {
                        if (Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value) == cartID)
                        {
                            if (this.IsWeightReasonable())
                            {
                                dgvRow.Cells["NWt"].Value = this.grossWeight - Convert.ToInt32(dgvRow.Cells["TWt"].Value);
                                dgvRow.Cells["GWt"].Value = this.grossWeight;
                                dgvRow.Cells["No"].Value = 1;
                                dgvRow.Cells["IsProcessed"].Value = true;
                                BL.OutgoingClean.OutgoingCleanUpdateIsProcessedFlag(
                                    Convert.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value), true);
                                BL.OutgoingClean.OutgoingCleanUpdateGrossAndNetWeight(
                                    Convert.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value),
                                    Convert.ToInt32(dgvRow.Cells["GWt"].Value),
                                    Convert.ToInt32(dgvRow.Cells["NWt"].Value));

                                this.GetKeyItemsOfIdentifiedCart(Convert.ToInt32(this.txtCartID.Text.Trim()),
                                    Convert.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value));
                            }
                        }
                        else
                        {
                            dgvRow.Cells["No"].Value = Convert.ToInt32(dgvRow.Cells["No"].Value) + 1;
                        }
                    }

                    this.SetPendingManifestGrid();
                    //this.txtCartID.Text = string.Empty;
                    this.RunScaleThread();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void RefreshPercentVarianceGrid()
        {
            if (this.isFormLoadComplete)
            {
                //if (this.dgvPendingManifest.Rows.Count > 0)
                {
                    this.divisionID = 1;
                    string divs = Convert.ToString(this.divisionID);
                    int customerID = this.customerID;
                    string customerName = BL.Customer.GetCustomerName(customerID);

                    DataTable dtPercentVarianceEnabledLinenItems =
                        BL.LinenItem.LinenItemSelectForCustomerCategories(
                        customerID, divs);

                    if (divs != "0")
                    {
                        if ((dtPercentVarianceEnabledLinenItems != null)
                            && (dtPercentVarianceEnabledLinenItems.Rows.Count > 0))
                        {
                            // Add new columns to datatable
                            dtPercentVarianceEnabledLinenItems.Columns.Add("BasePercentVariance", typeof(System.Decimal));
                            dtPercentVarianceEnabledLinenItems.Columns.Add("PercentInCurrntDM", typeof(System.Decimal));
                            dtPercentVarianceEnabledLinenItems.Columns.Add("PercentVariance");
                            //Added by Ravi K on 17th Dec 2013 to display the Missin Key Item text for 
                            //the items whose %variance is -100
                            dtPercentVarianceEnabledLinenItems.Columns.Add("Text");

                            int id = 0;
                            foreach (DataRow dtRow in dtPercentVarianceEnabledLinenItems.Rows)
                            {

                                if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                                {
                                    id = Convert.ToInt32(dtRow["ID"]);
                                    //Commented by Ravi K on 16th Apr 2014
                                    //InsertEventlog("Percent Variance Item ID: " + id + " Step 1");
                                }

                                decimal itemWt = 0;
                                decimal totalNetWt = 0;

                                // Get variance value from database for item.
                                dtRow["BasePercentVariance"] =
                                    BL.ProcessedAvgRepresentationData.GetLinenItemPercentVarianceValue(id);

                                //dtRow["Text"] = "Missing Key Item!!!";
                                dtRow["Text"] = "";
                                //InsertEventlog("Fetched Base Percent Variance of Item ID: " + id + " having a variance of " +
                                //    dtRow["BasePercentVariance"] + " Step 2");
                                //Added additional condition dgvDMList.Rows.Count by Ravi K on 29th Oct 2013
                                //as the Variance is not being calculated when there are no carts pending for manifest.
                                if (this.dgvPendingManifest.Rows.Count > 0 || this.dgvDMList.Rows.Count > 0)
                                {
                                    //written by Ravi K on 08th Oct 2013 to get the outgoingclean numbers of all 
                                    //the carts including manifested carts.
                                    DataTable dtOutgoingCleanDetails = this.GetOutGoingCleanNumbersforCurrentDate
                                        (this.customerID, Convert.ToDateTime(DateTime.Now.ToShortDateString()),
                                        Convert.ToDateTime(DateTime.Now.AddDays(1).ToShortDateString()));

                                    //DataTable dtOutgoingCleanDetails = this.GetOutGoingCleanNumbersforCurrentDate
                                    //    (this.customerID, Convert.ToDateTime(DateTime.Now.AddDays(-1).ToShortDateString()),
                                    //    Convert.ToDateTime(DateTime.Now.AddDays(-1).ToShortDateString()));

                                    if ((dtOutgoingCleanDetails != null) && (dtOutgoingCleanDetails.Rows.Count > 0))
                                    {
                                        //foreach (DataGridViewRow dgvRow in this.dgvPendingManifest.Rows)
                                        //{
                                        foreach (DataRow OutgoingCleanCartRow in dtOutgoingCleanDetails.Rows)
                                        {
                                            string outgoingCleanNumber = Convert.ToString(OutgoingCleanCartRow["OutgoingCleanNumber"]);

                                            List<Entities.OutgoingClean> objOutgoingCleanNetWt =
                                                BL.OutgoingClean.OutgoingCleanSelectSingle(outgoingCleanNumber);

                                            if ((objOutgoingCleanNetWt != null) && (objOutgoingCleanNetWt.Count > 0))
                                            {
                                                totalNetWt = totalNetWt +
                                                    Convert.ToDecimal(objOutgoingCleanNetWt[0].NetWeight);
                                            }

                                            //        InsertEventlog("Total Net Wt. Calculation for Item ID: " + id + " having Net Wt.:" +
                                            //totalNetWt + " for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 3");

                                            // Get OC items
                                            List<Entities.vwOutgoingCleanLinenItem> objOutgoingClean =
                                                BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(
                                                outgoingCleanNumber);

                                            DataTable dtOcItems = Classes.Common.ListToDataTable(objOutgoingClean);

                                            // If selected item found in OC, get total net wt of that item
                                            foreach (DataRow row in dtOcItems.Rows)
                                            {
                                                if (Convert.ToInt32(row["LinenItemID"]) == Convert.ToInt32(dtRow["ID"]))
                                                {
                                                    if (!string.IsNullOrEmpty(Convert.ToString(row["NetWeight"])))
                                                    {
                                                        itemWt = itemWt + Convert.ToDecimal(row["NetWeight"]);
                                                        //InsertEventlog("Item Wt. Calculation for Item ID: " + id +
                                                        //    " having Item Wt.:" + itemWt + " for cart ID: " +
                                                        //    VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 4");
                                                    }

                                                }
                                            }

                                            // Get percent of item in current DM
                                            decimal PercentInThisDM = Math.Round(
                                                Convert.ToDecimal(dtRow["BasePercentVariance"]), 1);
                                            //Commented by Ravi K on 16th Apr 2014
                                            //InsertEventlog("PercentInThisDM Calculation for Item ID: " + id +
                                            //                " and Percentage acquired is :" + PercentInThisDM + " for cart ID: " +
                                            //                VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 5");
                                            // Calculate average percentage
                                            decimal agvPer = 0;

                                            if (totalNetWt > 0)
                                            {
                                                agvPer = Math.Round((Convert.ToDecimal(itemWt / totalNetWt) * 100), 1);
                                                //Commented by Ravi K on 16th Apr 2014
                                                //InsertEventlog("avgPercentage Calculation for Item ID: " + id +
                                                //            " having Item Wt. :" + itemWt + " and Total Net Wt: " +
                                                // "Avg. Percentage: " + agvPer + "and Total Net Wt.: " + totalNetWt +
                                                // "for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 6");

                                            }

                                            if (itemWt > 0)
                                            {
                                                dtRow["PercentInCurrntDM"] = agvPer;
                                                //Commented by Ravi K on 16th Apr 2014
                                                //InsertEventlog("As Item Wt. is greater Than Zero for Item ID: " + id +
                                                //            " having Item Wt. :" + itemWt + "agvPer is inserted to " +
                                                //            " PercentinCurrentDM" +
                                                // "Avg. Percentage: " + agvPer + "and Total Net Wt.: " + totalNetWt +
                                                // "for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 7");
                                            }
                                            else
                                            {
                                                dtRow["PercentInCurrntDM"] = "0";
                                            }

                                            // Calcuate variance value.
                                            decimal calcualtedValue = 0;

                                            if (PercentInThisDM != 0)
                                            {
                                                calcualtedValue = ((agvPer / PercentInThisDM) - 1) * 100;
                                                //Commented by Ravi K on 16th Apr 2014
                                                //InsertEventlog("When PercentInThisDM is not Zero for Item ID: " + id +
                                                //            " having Item Wt. :" + itemWt + "CalculatedValue: " +
                                                //            calcualtedValue +
                                                // "Avg. Percentage: " + agvPer + "and Total Net Wt.: " + totalNetWt +
                                                // "for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 8");
                                            }

                                            if (itemWt > 0)
                                            {
                                                if (calcualtedValue >= 0)
                                                {
                                                    dtRow["PercentVariance"] = "+" +
                                                        String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                                                    //Commented by Ravi K on 16th Apr 2014
                                                    //   InsertEventlog("When Item WT is greater than Zero " +
                                                    //   " And CalculatedValue >=0, for Item ID: " + id +
                                                    //           " having Item Wt. :" + itemWt + "CalculatedValue: " +
                                                    //           calcualtedValue +
                                                    //"Avg. Percentage: " + agvPer + "and Total Net Wt.: " + totalNetWt +
                                                    //"for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 9");
                                                }
                                                else
                                                {
                                                    dtRow["PercentVariance"] =
                                                        String.Format("{0:F0}", Math.Round(calcualtedValue, 0));
                                                    //Commented by Ravi K on 16th Apr 2014
                                                    //   InsertEventlog("When Item WT is greater than Zero " +
                                                    //   " And CalculatedValue <0, for Item ID: " + id +
                                                    //           " having Item Wt. :" + itemWt + "CalculatedValue: " +
                                                    //           calcualtedValue +
                                                    //"Avg. Percentage: " + agvPer + "and Total Net Wt.: " + totalNetWt +
                                                    //"for cart ID: " + VC.ToString(OutgoingCleanCartRow["HumanReadableCartID"]) + " Step 10");
                                                }

                                                this.lblText.Visible = false;
                                                dtRow["Text"] = " ";
                                            }
                                            else
                                            {
                                                dtRow["PercentVariance"] = "-100";
                                                dtRow["Text"] = "Missing Key Item!!!";
                                                this.lblText.Visible = true;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    dtRow["PercentInCurrntDM"] = "0";
                                    dtRow["PercentVariance"] = "-100";
                                    dtRow["Text"] = "Missing Key Item!!!";
                                    this.lblText.Visible = true;
                                }
                            }
                            //// Set summary lables and data source to grid view
                            //this.SetLablesAndDataSourceToDataGridView();

                            // Set datasource to grid and do grid settings.
                            if ((dtPercentVarianceEnabledLinenItems != null) &&
                                (dtPercentVarianceEnabledLinenItems.Rows.Count > 0))
                            {
                                this.timerVariance.Start();
                                this.dgvPercentVarianceItems.DataSource = dtPercentVarianceEnabledLinenItems;
                                this.SetPercentVarianceGrid();
                            }
                        }
                        else
                        {
                            if (this.isLoadCompleteFlag)
                            {
                                this.dgvPercentVarianceItems.DataSource = null;
                                this.lblText.Visible = false;
                                //MessageBox.Show("No items are enabled for % Variance test.", "", MessageBoxButtons.OK);
                                //this.OnOkClick();
                            }
                        }
                    }
                }
                //else
                //{
                //    this.dgvPercentVarianceItems.DataSource = null;
                //}
                //Written by Ravi K on 18th Sep 2013 to enable the Refresh % Variance button 
                //only when the percent variance grid has rows in it.
                if ((this.dgvPercentVarianceItems != null) && (this.dgvPercentVarianceItems.Rows.Count > 0))
                {
                    this.btnRefreshPercentVariance.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Function will check whehter cart data is complete.
        /// Created By  : Ravi K    Date : 16th-Jul-2013
        /// Modified By :           Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckCartData()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtCartID.Text))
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
        /// Function does datagridview settings for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetPercentVarianceGrid()
        {
            this.SetColumnVisibilityPercentVariance();
            this.SetHeaderTextAndDisplayIndexAndTextAlignmentPercentVariance();
            this.SetColumnWidthPercentVariance();
            this.SetTextColourPercentVariance();
        }

        /// <summary>
        /// Function will set volumn visibility for item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnVisibilityPercentVariance()
        {
            this.dgvPercentVarianceItems.Columns["ID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["LinenItemCategoryID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Abbreviation"].Visible = false;
            this.dgvPercentVarianceItems.Columns["IsDeleted"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CustomerDivisionID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Owner"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CustomerID"].Visible = false;
            this.dgvPercentVarianceItems.Columns["UnitCostInDollar"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Locked"].Visible = false;
            this.dgvPercentVarianceItems.Columns["CreatedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["UpdatedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["ModifiedDate"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Notes"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Department"].Visible = false;
            this.dgvPercentVarianceItems.Columns["Status"].Visible = false;
            this.dgvPercentVarianceItems.Columns["PercentVarianceTest"].Visible = false;
            this.dgvPercentVarianceItems.Columns["EntityState"].Visible = false;
            this.dgvPercentVarianceItems.Columns["EntityKey"].Visible = false;
        }

        /// <summary>
        /// Function will set header text and text alignments for Item list grid.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetHeaderTextAndDisplayIndexAndTextAlignmentPercentVariance()
        {
            this.dgvPercentVarianceItems.Columns["Name"].HeaderText = "Item";
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].HeaderText = "Baseline %";
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].HeaderText = "% Rep. Today's Deliveries";
            //this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].HeaderText = "% Rep. selected OC";
            this.dgvPercentVarianceItems.Columns["PercentVariance"].HeaderText = "% Variance from Baseline";

            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentVariance"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvPercentVarianceItems.Columns["PercentVariance"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            this.dgvPercentVarianceItems.Columns["Name"].DisplayIndex = 0;
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].DisplayIndex = 2;
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].DisplayIndex = 1;
        }

        /// <summary>
        /// Function will set column width for Item list grid.
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetColumnWidthPercentVariance()
        {
            this.dgvPercentVarianceItems.Columns["Name"].Width =
                ((this.dgvPercentVarianceItems.Width * 30) / 100);
            this.dgvPercentVarianceItems.Columns["BasePercentVariance"].Width =
                ((this.dgvPercentVarianceItems.Width * 15) / 100);
            this.dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Width =
                ((this.dgvPercentVarianceItems.Width * 15) / 100);
            this.dgvPercentVarianceItems.Columns["PercentVariance"].Width =
               ((this.dgvPercentVarianceItems.Width * 20) / 100);
            this.dgvPercentVarianceItems.Columns["Text"].Width =
               ((this.dgvPercentVarianceItems.Width * 25) / 100);
        }

        /// <summary>
        /// Function sets text color for variance value in item list grid based on value range.
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetTextColourPercentVariance()
        {
            foreach (DataGridViewRow row in this.dgvPercentVarianceItems.Rows)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["PercentVariance"].Value)))
                {
                    if (Convert.ToString(row.Cells["PercentVariance"].Value) == "-100")
                    {
                        if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Green;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > 33)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= 66))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else if ((Convert.ToInt32(row.Cells["PercentVariance"].Value) > -66)
                            && (Convert.ToInt32(row.Cells["PercentVariance"].Value) <= -33))
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Orange;
                        }
                        else
                        {
                            row.Cells["PercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Red;
                            row.Cells["BasePercentVariance"].Style.ForeColor = Color.Red;
                            row.Cells["Name"].Style.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        row.Cells["PercentVariance"].Style.ForeColor = Color.Green;
                        row.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Green;
                        row.Cells["BasePercentVariance"].Style.ForeColor = Color.Green;
                        row.Cells["Name"].Style.ForeColor = Color.Green;
                    }
                }
            }
        }

        /// <summary>
        /// Function opens select form to select customer
        /// Created By  : Suvarna S.    Date : 14-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerDivisionClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.CustomerDivision
                , this.menuName, 2);
            objSelectForm.CustomerID = this.customerID;
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.divisionID = objSelectForm.ValueMember;
                this.divisionName = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectCustomerDivision.Text = this.divisionName;

                this.AfterDivisionSettings();
                //this.txtCartID.Enabled = true;
                //this.btnNoCart.Enabled = true;
                //this.GetPendingManifestCartsForCustomerAndDivision(false);
                //this.txtCartID.Select();
                //this.GetBaseLineDetailsForCustAndDiv();
            }
        }

        /// <summary>
        /// Function will display baseline period for selected cust and div.
        /// Created By  : Suvarna S.    Date : 20-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetBaseLineDetailsForCustAndDiv()
        {
            if ((this.customerID != 0) && (this.divisionID != 0))
            {
                List<Entities.ProcessedAvgRepresentationData> objProcAvgRepData = new List<ProcessedAvgRepresentationData>();
                objProcAvgRepData = BL.ProcessedAvgRepresentationData.ProcessedAvgRepresentationDataSelectTopOneDesc(
                    this.customerID, this.divisionID);

                if ((objProcAvgRepData != null) && (objProcAvgRepData.Count > 0))
                {
                    this.lblBaselineFromDateValue.Text = Convert.ToString(Convert.ToDateTime(objProcAvgRepData[0].FromDate)
                                                            .ToShortDateString());
                    this.lblBaselineToDateValue.Text = Convert.ToString(Convert.ToDateTime(objProcAvgRepData[0].ToDate)
                                                       .ToShortDateString());
                }
                else
                {
                    MessageBox.Show("Baseline is not yet set for selected customer and division.");
                }
            }
            //else
            //{
            //    MessageBox.Show("No data found!");
            //}
        }

        /// <summary>
        /// Created By: RavK        Date: 16th July 2013
        /// Remarks: this Function gets the details of the 
        ///          Outgoing Clean numbers to generate CCT
        ///          Report for the Otugoin Clean Ticket
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="cartID"></param>
        /// <param name="divID"></param>
        private void OnPrintTicketClick(int custID, int cartID, int divID)
        {
            // Get latest OC number
            string OCNumber = BL.OutgoingClean.OutgoingCleanSelectID(custID, cartID, divID);

            // Get manifests within daterange for cart selected
            List<Entities.vwOutgoingCleanLinenItem> objOutgoingCleanLinenItem =
                BL.OutgoingClean.OutgoingCleanLinenItemsViewSelectForOutgoingCleanNumber(OCNumber);

            DataTable dtOutgoingCleanLinenItem = Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

            // Generate datatable to send it to report
            DataTable dtOutgoingCleanLinens = new DataTable();
            dtOutgoingCleanLinens = this.GenerateDataTableStructure(dtOutgoingCleanLinens);

            decimal totalNetWt = 0;

            if ((dtOutgoingCleanLinenItem != null) &&
                (dtOutgoingCleanLinenItem.Rows.Count > 0))
            {
                foreach (DataRow dtRow in dtOutgoingCleanLinenItem.Rows)
                {
                    DataRow dRow = dtOutgoingCleanLinens.NewRow();

                    dRow["LinenItemID"] = dtRow["LinenItemID"];
                    dRow["LinenItemName"] = dtRow["LinenItem"];

                    //Added by Ravi K on 13th Jan 2014 to avoid the Display of the 
                    //Net weight for Items billed by qty.
                    if (!(Convert.ToString(dtRow["BillingMethod"]) == "1"))
                    {
                        dRow["NetWeight"] = dtRow["NetWeight"];
                        totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
                    }
                    else
                    {
                        dRow["NetWeight"] = 0;
                    }
                    dRow["Quantity"] = dtRow["Quanity"];

                    //added by Ravi K on 13th JAn 2014 to pass the DiscardType value to the 
                    //CCT Report.
                    dRow["DiscardTypeID"] = dtRow["DiscardTypeID"];
                    dtOutgoingCleanLinens.Rows.Add(dRow);
                }

                DataView dvsort = dtOutgoingCleanLinens.DefaultView;
                dvsort.Sort = "DiscardTypeID DESC";
                dtOutgoingCleanLinens = dvsort.ToTable();

                // Generate dataset to send to report
                DataSet dsOutgoingCleanLinens = new DataSet();
                dsOutgoingCleanLinens.Tables.Add(dtOutgoingCleanLinens);

                List<Entities.OutgoingClean> objOC = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

                int userID = objOC[0].UserID;
                //Added by Ravi K on 25th Oct 2013 to display the report title
                //if bags are processed "Bag Contents" and if carts "Carts Content"
                if (cartID < 0)
                {
                    this.reportTitle = "Bag Contents";
                }
                else
                {
                    this.reportTitle = "Cart Contents";
                }
                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.CartTicket, dsOutgoingCleanLinens,
                    Convert.ToInt32(totalNetWt), custID, cartID, divID, userID, reportTitle);
            }
            else
            {
                Classes.Common.ShowMessage("No records to print.");
            }
        }

        /// <summary>
        /// Written By : Ravi K     Date: 15th July 2013
        /// Remarks: this function updates the Manifesting cart Status
        ///          in the database after selecting the cart for manifesting.
        /// </summary>
        private void UpdateCartManifesting(bool processed)
        {
            bool isProcessed = processed;

            if (this.dgvPendingManifest.Rows.Count > 0)
            {
                //int selectedRowIndex = this.dgvPendingManifest.SelectedRows[0].Index;

                if (!string.IsNullOrEmpty(this.dgvPendingManifest.SelectedRows[0]
                    .Cells["HumanReadableCartID"].Value.ToString()))
                {
                    this.outgoingCleanNumber = VC.ToString(this.dgvPendingManifest.SelectedRows[0]
                        .Cells["OutgoingCleanNumber"].Value);
                    isProcessed = VC.ToBoolean(this.dgvPendingManifest.SelectedRows[0]
                        .Cells["ISProcessed"].Value);

                    //if (!VC.ToBoolean(isProcessed))
                    //{
                    BL.OutgoingClean.OutgoingCleanUpdateIsProcessedFlag(
                       Convert.ToString(dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value), processed);
                    //}
                    //else
                    //{
                    //    MessageBox.Show("The Selected Cart " + dgvPendingManifest.SelectedRows[0]
                    //.Cells["HumanReadableCartID"].
                    //        Value.ToString() + " is already Manifested");
                    //}

                    if (this.customerID == 0)
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(true);
                    }
                    else
                    {
                        this.GetPendingManifestCartsForCustomerAndDivision(false);
                    }
                }

            }
        }

        /// <summary>
        /// Function genereates datatable structure as per report requirement
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By : Ravi K        Date : 13th Jan 2014
        /// Mod Reason  :Added Additional Column for Discard Type
        /// </summary>
        /// <param name="dtCartReferences">Datatable to add columns</param>
        /// <returns>DataTable structure to send it to report</returns>
        private DataTable GenerateDataTableStructure(DataTable dtOutoingCleanLinens)
        {
            dtOutoingCleanLinens.Columns.Add("LinenItemID");
            dtOutoingCleanLinens.Columns.Add("LinenItemName");
            dtOutoingCleanLinens.Columns.Add("NetWeight");
            dtOutoingCleanLinens.Columns.Add("Quantity");
            dtOutoingCleanLinens.Columns.Add("DiscardTypeID");

            return dtOutoingCleanLinens;
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By : Ravi K        Date : 18th Dec 2012
        /// Mod Reason  : Added if conditions to pass the shortname if avbl. else the name with Firstname
        /// and First Letter of LastName in the CCT Print.
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, int totalNetWeight,
            int custID, int cartID, int divID, int ocUserID, string reportTitle)
        {
            // Set report parameters
            int trWt = BL.Cart.GetCartTareWt(cartID);
            string cust = BL.Customer.GetCustomerName(custID);
            string divName = BL.CustomerDivision.GetCustomerDivision(divID);

            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartID", Convert.ToString(cartID)));
            //Added by Ravi K on 25th Oct 2013 to avoid the error reflected when bags are processed.
            if (this.reportTitle == "Bag Contents")
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TareWeight", "NA"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TareWeight", Convert.ToString(trWt + "#")));
            }
            //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
            //    "TareWeight", Convert.ToString(trWt + "#")));
            string cartColor = BL.Cart.GetCartColor(cartID);
            //Written by Ravi K on 25th Oct 2013 to avoid the error reflected when BCT is being printed
            //after processign bags.
            if (string.IsNullOrEmpty(cartColor))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", "NA"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", Convert.ToString(cartColor)));
            }
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Customer", Convert.ToString(cust.PadRight(15))));
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Division", Convert.ToString(divName)));

            List<Entities.User> objUser =
                BL.User.UserSelectSingleID(ocUserID);
            string[] userN = objUser[0].Name.ToString().Split(' ');

            //Added by Ravi to Display the Short Name in the CCT Print.
            string userShortName = string.Empty;
            if (objUser[0].ShortName != null)
            {
                userShortName = objUser[0].ShortName.Trim();
            }
            string userName = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;

            if (string.IsNullOrEmpty(userShortName))
            {
                if (userN.Length == 1)
                {
                    userName = userN[0];
                }
                else
                {
                    userName = userN[0] + " " + userN[1].Substring(0, 1) + ".       ";
                }
            }
            else
            {
                userName = userShortName;
            }

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "Username", Convert.ToString(userName)));

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "TotalNetWeight", Convert.ToString(totalNetWeight)));

            //string cctNumber = BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.CCTNumber), true);

            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

            objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectSingle(
                    Convert.ToString(this.dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value));

            string cctNumber = Convert.ToString(objOutgoingClean[0].CCTNumber);

            if (string.IsNullOrEmpty(cctNumber))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CCTNumber", "000000"));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CCTNumber", Convert.ToString(Convert.ToInt32(cctNumber)).PadLeft(6, '0')));

            }

            //Added by Ravi K on 30th Jul 2013 to generate a barcode image for the CCTNumber and 
            //pass the barcode value as a parameter for the image control in Cart Ticket Report
            GenerateBarcode objBarCodeGenerator = new GenerateBarcode();
            objBarCodeGenerator.BarcodeText = "CCT" + cctNumber.ToString();
            //the default path will be the application startup with the folder Barcode 
            //as the default storage path for the barcode image generated.
            objBarCodeGenerator.BarcodeFilePath = Application.StartupPath + "\\Barcode\\";
            byte[] arrPic = objBarCodeGenerator.GetBarcodeImage();
            string barCodeImageBase64 = Convert.ToBase64String(arrPic);

            if (!string.IsNullOrEmpty(barCodeImageBase64))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "BarcodePath", barCodeImageBase64));
            }

            string dateTimeProcessed = BL.OutgoingClean.OutgoingCleanSelectDatetimeProcessed(
                custID, cartID, divID);

            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "DateTimeProcessed", Convert.ToString(dateTimeProcessed)));

            //written by Ravi K on 25th Oct 2013 to display the Title as Bag Contents when
            //the Processed cart is identified to be a bag.            
            this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                                   "ReportTitle", VC.ToString(reportTitle)));
            // Return report parametes list
            return this.objReportParameterList;
        }

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By : Ravi K        Date : 25th Oct 2013
        /// Mod Reason  : Added Report title Parameter to display Bag Contents or Cart Contents
        ///               in the Title.
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, int totalNetWeight,
            int custID, int cartID, int divID, int ocUserID, string reportTitle)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset,
                                                    totalNetWeight, custID, cartID, divID, ocUserID, reportTitle);
            objReportViewerForm.CCTNumber = Convert.ToString(PickupCCTNumber());
            objReportViewerForm.Humancart = VC.ToString(cartID);
            objReportViewerForm.Show();
            objReportViewerForm.Close();
        }

        /// <summary>
        /// Written By: Ravi K          Date:13th Dec 2012
        /// Remarks: to Pickup CCTNumber for storing the file with CCTNumber inspite of DateTime.
        /// </summary>
        private string PickupCCTNumber()
        {
            CCTNumberforTicket = Convert.ToString(this.dgvPendingManifest.SelectedRows[0].Cells["CCTNumber"].Value);
            return CCTNumberforTicket;
        }

        /// <summary>
        /// Function will call out going clean information display form
        /// Created By  : Ravi K.    Date : 11-Dec-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallOutgoingCleanDisplayForm()
        {
            OutgoingCleanDisplayForm objOutgoingCleanDisplayForm = new OutgoingCleanDisplayForm(
                  VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerID"].Value)
                , VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["HumanReadableCartID"].Value)
                , VC.ToString(this.dgvPendingManifest.SelectedRows[0].Cells["OutgoingCleanNumber"].Value)
                , VC.ToInt32(this.dgvPendingManifest.SelectedRows[0].Cells["CustomerDivisionID"].Value)
                , this.Text, true, 0);
            objOutgoingCleanDisplayForm.ShowDialog();
        }

        /// <summary>
        /// Function makes entry in event log
        /// when the gross wt is greater that tare wt.
        /// Created By  : Ravi K.    Date : 11-Dec-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
        {
            Entities.EventLog objEventLog = new Entities.EventLog();
            objEventLog.TransactionType = "Outgoing Clean New";
            objEventLog.OperationType = "Create";
            objEventLog.TransactionID = "";
            objEventLog.UserID = TenderCareInformationSystemForm.UserID;
            objEventLog.Date = DateTime.Now;
            objEventLog.LoggedIn = TenderCareInformationSystemForm.LoggedInTime;
            objEventLog.LoggedOut = DateTime.Now;
            objEventLog.Data = id + " " +
                " OutoingCleanNumber - " + this.outgoingCleanNumber + " " +
                " Customer - " + this.btnSelectCustomer.Text.Trim() + " " +
                " Division - " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                " Cart ID# - " + this.txtCartID.Text.Trim() + " " +
                " Gross wt. - " + this.lblGrossNumber.Text.Trim() + " " +
                " Tare wt. - " + this.lblTareNumber.Text.Trim() + " " +
                " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color - " + this.lblCartColor.Text.Trim() + " " +
                " Item ID - " + this.linenItemID + " " +
                " Item Name - " + this.linenItemName;

            BL.EventLog.EventLogInsert(objEventLog);
        }

        /// <summary>
        /// Function opens select form to select LinenType
        /// Created By  : Ravi K.    Date : 13th Dec 2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectLinenTypeClick()
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.LinenType
                , this.menuName, 3);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.linenTypeID = objSelectForm.ValueMember;
                this.linenType = objSelectForm.DisplayMember.ToString().Replace("&", "&&");
                this.btnSelectLinenType.Text = this.linenType;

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
        /// Created by: Ravi K      Date:26th July 2013
        /// Remarks: this function enables the Timer  
        ///          to provide a blinking effect for the Customer Button
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ChangeSelectCustomerBackColor(object sender, EventArgs e)
        {
            if (this.CustomerID == 0)
            {
                timerChangeButtonColor.Interval = 10000;
                timerChangeButtonColor.Enabled = true;
                timerChangeButtonColor.Start();

                if (this.btnSelectCustomer.BackColor != Color.DarkBlue)
                {
                    this.timerChangeButtonColor.Stop();
                    this.btnSelectCustomer.BackColor = Color.DarkBlue;
                    this.btnSelectCustomer.ForeColor = Color.White;
                }
                else
                {
                    this.btnSelectCustomer.BackColor = DefaultBackColor;
                    this.btnSelectCustomer.ForeColor = DefaultForeColor;
                }
            }
            else
            {
                this.timerChangeButtonColor.Stop();
                this.timerChangeButtonColor.Enabled = false;
                this.btnSelectCustomer.BackColor = DefaultBackColor;
                this.btnSelectCustomer.ForeColor = DefaultForeColor;
                this.btnSelectCustomer.FlatStyle = FlatStyle.Standard;
            }
        }

        /// <summary>
        /// Added by: Ravi K        Date: 06th Sep 2013
        /// Remarks: this function fills the list of the DM's Generated in a day.
        /// Modified By : Ravi K        Date : 16th Sep 2013
        /// Mod Reason  : Implemented Functionality to return the DM List 
        ///               to CS Screen.
        /// </summary>
        private void FillDMList()
        {
            DataTable dtPercentVarianceEnabledLinenItems =
                        BL.LinenItem.LinenItemSelectForCustomerCategories(
                        this.customerID, " ");

            if ((dtPercentVarianceEnabledLinenItems != null)
                && (dtPercentVarianceEnabledLinenItems.Rows.Count > 0))
            {
                DataTable dtLinenItemPercentVarianceItems = new DataTable();

                dtLinenItemPercentVarianceItems = this.ReturnDMList();

                // Set datasource to datagridview.

                this.dgvDMList.Columns.Clear();
                this.dgvDMList.Rows.Clear();

                if ((dtLinenItemPercentVarianceItems != null) && (dtLinenItemPercentVarianceItems.Rows.Count > 0))
                {
                    this.dgvDMList.Columns.Add("ManifestNumber", "ManifestNumber");
                    this.dgvDMList.Columns.Add("DateTime", "DateTime");
                    this.dgvDMList.Columns.Add("TotalCarts", "TotalCarts");
                    this.dgvDMList.Columns.Add("NetWeight", "NetWeight");

                    int dgvDMListRowIndex = 0;
                    foreach (DataRow dtRow in dtLinenItemPercentVarianceItems.Rows)
                    {
                        this.dgvDMList.Rows.Add();
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["ManifestNumber"].Value = dtRow["ManifestNumber"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["DateTime"].Value = dtRow["DateTimeDisplay"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["TotalCarts"].Value = dtRow["TotalCarts"];
                        this.dgvDMList.Rows[dgvDMListRowIndex].Cells["NetWeight"].Value = string.Format("{0:#,###,###.##}",
                            Convert.ToInt32(dtRow["NetWeight"]));
                        dgvDMListRowIndex++;
                    }

                    this.SetDMGrid();
                }
            }
        }

        private DataTable ReturnDMList()
        {
            // Get DMs for selected date and div
            DataTable dtDMsForSelectedDate =
                BL.Manifest.ManifestViewSelectForSingleDateSingleCustomer(Convert.ToDateTime(DateTime.Now.ToShortDateString())
                , Convert.ToDateTime(DateTime.Now.ToShortDateString()), this.CustomerID);
            return dtDMsForSelectedDate;
        }
        /// <summary>
        /// Function does datagridview settings for DM list grid
        /// Created By  : Ravi K.    Date : 16 Sep 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGrid()
        {
            this.SetDMGRidHeaderTextAndAlignments();
            this.SetDMGridColumnWidth();
        }

        /// <summary>
        /// Function will set header text and text alignments for DM list grid.
        /// Created By  : Ravi K.    Date : 16 Sep 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGRidHeaderTextAndAlignments()
        {
            this.dgvDMList.Columns["ManifestNumber"].HeaderText = "DM#";
            this.dgvDMList.Columns["DateTime"].HeaderText = "DM Datetime";
            this.dgvDMList.Columns["TotalCarts"].HeaderText = "# of Carts";
            this.dgvDMList.Columns["NetWeight"].HeaderText = "Net Wt.";

            this.dgvDMList.Columns["TotalCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvDMList.Columns["TotalCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvDMList.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function will set column width for DM list grid.
        /// Created By  : Ravi K.    Date : 16 Sep 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDMGridColumnWidth()
        {
            this.dgvDMList.Columns["ManifestNumber"].Width =
                ((this.dgvDMList.Width * 27) / 100);
            this.dgvDMList.Columns["DateTime"].Width =
                ((this.dgvDMList.Width * 27) / 100);
            this.dgvDMList.Columns["TotalCarts"].Width =
                ((this.dgvDMList.Width * 21) / 100);
            this.dgvDMList.Columns["NetWeight"].Width =
               ((this.dgvDMList.Width * 20) / 100);
        }

        /// <summary>
        /// Added By: Ravi K        Date: 13th Sep 2013
        /// Remarks: this function provides blinking to the 
        ///          rows that are below100% for the baseline percentage
        ///          in order to alert the user for corss checking the items 
        ///          from time to time.
        /// Modified by: Ravi K     Date:09th Oct 2013
        /// Remarks: added if condition to hide/display the columns 
        ///          for the percentile variance when the back and fore colors 
        ///          are being altered on the basis of the text in the item name 
        ///          textbox in the grid.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ChangePercentVarianceGridBackColor(object sender, EventArgs e)
        {
            timerVariance.Interval = 2000;
            timerVariance.Enabled = true;
            timerVariance.Start();

            if ((this.dgvPercentVarianceItems.Rows.Count > 0) && (this.dgvPercentVarianceItems != null))
            {
                if (this.dgvPercentVarianceItems.Rows.Count == 1)
                {
                    this.dgvPercentVarianceItems.Rows[0].Selected = false;
                }

                if ((this.dgvPercentVarianceItems != null) && (this.dgvPercentVarianceItems.Rows.Count > 0)
                    && (this.dgvPercentVarianceItems.SelectedRows.Count > 0))
                {
                    if (Convert.ToString(this.dgvPercentVarianceItems.Rows[0].Cells["PercentVariance"].Value) == "  Key Items ")
                    {
                        dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = false;
                        dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = false;
                    }
                    else
                    {
                        dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = true;
                        dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = true;
                    }

                    foreach (DataGridViewRow dgvPercentVarianceRow in this.dgvPercentVarianceItems.Rows)
                    {
                        if (Convert.ToString(dgvPercentVarianceRow.Cells["PercentVariance"].Value) == "-100")
                        {
                            this.lblText.Visible = true;
                            if (dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor == Color.White)
                            {
                                //this.timerVariance.Stop();
                                //Set the Back color to Default color                            
                                dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.White;
                                dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.White;
                                dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.White;
                                dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.White;
                                dgvPercentVarianceRow.Cells["Text"].Style.BackColor = Color.White;

                                dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.Red;
                                dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Red;
                                dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.Red;
                                dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.Red;
                                dgvPercentVarianceRow.Cells["Text"].Style.ForeColor = Color.Red;

                                this.lblText.BackColor = Color.LightGray;
                                this.lblText.ForeColor = Color.Red;
                            }
                            else
                            {
                                dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                                dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                                dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                                dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;
                                dgvPercentVarianceRow.Cells["Text"].Style.BackColor = Color.Red;

                                dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                                dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                                dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                                dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;
                                dgvPercentVarianceRow.Cells["Text"].Style.ForeColor = Color.White;

                                this.lblText.BackColor = Color.Red;
                                this.lblText.ForeColor = Color.White;

                            }
                        }

                        #region Commented
                        //if (Convert.ToString(dgvPercentVarianceRow.Cells["PercentVariance"].Value) == "  Key Items ")
                        //{
                        //    if (dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor == Color.Red)
                        //    {
                        //        this.timerVariance.Stop();
                        //        //Set the Backcolor to Red to Higlight the values with baseline -100%
                        //        //dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;

                        //        //dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                        //        //dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;

                        //        //dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                        //        //dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;

                        //        this.RefreshPercentVarianceGrid();
                        //    }
                        //    //else
                        //    //{
                        //    //    //Set the Back color to Default color
                        //    //    //dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                        //    //    //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                        //    //    //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                        //    //    //dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;

                        //    //    //dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                        //    //    //dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                        //    //    //dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                        //    //    //dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;

                        //    //    dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                        //    //    dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                        //    //    dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                        //    //    dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;

                        //    //    dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                        //    //    dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                        //    //    dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                        //    //    dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;

                        //    //    dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = true;
                        //    //    dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = true;

                        //    //    //dgvPercentVarianceRow.Cells["PercentVariance"].Value = "  Key Items ";
                        //    //    //dgvPercentVarianceRow.Cells["Name"].Value = "Missing ";
                        //    //    //dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = false;
                        //    //    //dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = false;
                        //    //}

                        //}
                        //else if (Convert.ToString(dgvPercentVarianceRow.Cells["PercentVariance"].Value) == "-100")
                        //{

                        //    if (dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor == Color.White)
                        //    {
                        //        //Set the Back color to Default color                            
                        //        dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.White;

                        //        dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.Red;

                        //        dgvPercentVarianceRow.Cells["PercentVariance"].Value = "  Key Items ";
                        //        dgvPercentVarianceRow.Cells["Name"].Value = "Missing ";
                        //        dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = false;
                        //        dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = false;
                        //        //dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = true;
                        //        //dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = true;
                        //    }
                        //    else
                        //    {
                        //        dgvPercentVarianceRow.Cells["PercentVariance"].Style.BackColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.BackColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.BackColor = Color.Red;
                        //        dgvPercentVarianceRow.Cells["Name"].Style.BackColor = Color.Red;

                        //        dgvPercentVarianceRow.Cells["PercentVariance"].Style.ForeColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["PercentInCurrntDM"].Style.ForeColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["BasePercentVariance"].Style.ForeColor = Color.White;
                        //        dgvPercentVarianceRow.Cells["Name"].Style.ForeColor = Color.White;

                        //        dgvPercentVarianceItems.Columns["BasePercentVariance"].Visible = true;
                        //        dgvPercentVarianceItems.Columns["PercentInCurrntDM"].Visible = true;
                        //    }
                        //}
                        #endregion Commented
                    }
                }
            }
        }

        /// <summary>
        /// written By: Ravi K  Date: 08th Oct 2013
        /// remarks: fetches the outgoingCleannumbers in DM's as well
        ///          as from manifest pending list of the carts.
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="fromDate"></param>
        /// <param name="ToDate"></param>
        /// <returns></returns>
        private DataTable GetOutGoingCleanNumbersforCurrentDate(int custID, DateTime fromDate, DateTime ToDate)
        {
            List<Entities.OutgoingClean> objOutgoingCleanCartsListDetails =
                                                BL.OutgoingClean.OutgoingCleanSelectSingleCustomerCurrentDate(custID, fromDate, ToDate);
            DataTable dtOutGoingCleanCartsList = new DataTable();

            if (objOutgoingCleanCartsListDetails != null && objOutgoingCleanCartsListDetails.Count > 0)
            {
                dtOutGoingCleanCartsList = Classes.Common.ListToDataTable(objOutgoingCleanCartsListDetails);
            }
            return dtOutGoingCleanCartsList;
        }

        /// <summary>
        /// Created By: Ravi K  Date:17th Oct 2013
        /// Remarks: to Get the Cart Counts to Calculate the
        ///          difference in Pickedup and Delivered and display the
        ///          counts in the respective colors.
        /// </summary>
        private void GetCartPickedupDeliveredQuantities(int customerID)
        {
            this.lblSubtractionSymbol.ForeColor = Color.DodgerBlue;
            this.lblPickupCartCount.ForeColor = Color.DodgerBlue;
            this.lblDeliveredCartCount.ForeColor = Color.DodgerBlue;

            /*List<Entities.PickupDayWiseCountsView> objPickupCartsDetails = BL.IncomingSoil.GetPickupCartsCount(customerID);
            
            if ((objPickupCartsDetails != null) && (objPickupCartsDetails.Count > 0))
            {
                if (!String.IsNullOrEmpty(VC.ToString(objPickupCartsDetails[0].DateTimePickedUp)))
                {
                    this.customLabel1.Text = VC.ToString(objPickupCartsDetails[0].DateTimePickedUp) + " )=";
                }
                else
                {
                    this.customLabel1.Text = VC.ToString(DateTime.Now.AddDays(-1).ToShortDateString()) + " )=";
                }
                this.lblPickupCartCount.Text = VC.ToString(objPickupCartsDetails[0].PickupCount);
            }
            else
            {
                this.customLabel1.Text = VC.ToString(DateTime.Now.AddDays(-1).ToShortDateString()) + " )=";
                this.lblPickupCartCount.Text = "0";
            }
            
            List<Entities.DeliveryDayWiseCountsView> objDeliveredCartDetails = BL.Manifest.GetDeliveredCartCount(customerID);

            if ((objDeliveredCartDetails != null) && (objDeliveredCartDetails.Count > 0))
            {
                this.lblDeliveredCartCount.Text = VC.ToString(objDeliveredCartDetails[0].DeliveryCount);
                this.lblCurrDelDateValue.Text = VC.ToString(objDeliveredCartDetails[0].DateTimeDelivered) + "  )";
            }
            else
            {
                this.lblDeliveredCartCount.Text = "0";
                this.lblCurrDelDateValue.Text = VC.ToString(DateTime.Now.ToShortDateString()) + "  )";
            }

            int totalProcessedCartsCount = 0;

            if (((objPickupCartsDetails != null) && (objPickupCartsDetails.Count > 0))
                || ((objDeliveredCartDetails != null) && (objDeliveredCartDetails.Count > 0)))
            {
                if ((this.lblPickupCartCount.Text != "0") && (this.lblDeliveredCartCount.Text != "0"))
                {
                    totalProcessedCartsCount = VC.ToInt32(objDeliveredCartDetails[0].DeliveryCount) -
                                                            VC.ToInt32(objPickupCartsDetails[0].PickupCount);
                }
                else if ((this.lblPickupCartCount.Text != "0") && (this.lblDeliveredCartCount.Text == "0"))
                {
                    totalProcessedCartsCount = VC.ToInt32(this.lblDeliveredCartCount.Text.Trim())
                        - VC.ToInt32(this.lblPickupCartCount.Text.Trim());
                }
                else if ((this.lblPickupCartCount.Text == "0") && (this.lblDeliveredCartCount.Text != "0"))
                {
                    totalProcessedCartsCount = VC.ToInt32(this.lblDeliveredCartCount.Text.Trim())
                                                - VC.ToInt32(this.lblPickupCartCount.Text.Trim());
                }

                if (totalProcessedCartsCount > 0)
                {
                    this.lblTotalProcessedCartCount.Text = "+" + VC.ToString(totalProcessedCartsCount);
                    this.lblTotalProcessedCartCount.ForeColor = Color.Green;
                }
                else if (totalProcessedCartsCount == 0)
                {
                    this.lblTotalProcessedCartCount.Text = VC.ToString(totalProcessedCartsCount);
                    this.lblTotalProcessedCartCount.ForeColor = Color.Blue;
                }
                else if (totalProcessedCartsCount < 0)
                {
                    this.lblTotalProcessedCartCount.Text = "-" + VC.ToString(totalProcessedCartsCount);
                    this.lblTotalProcessedCartCount.ForeColor = Color.Red;
                }
            }
            */

            int cartCount = 0;
            decimal netWt = 0;

            List<Entities.PickupDayWiseCountsView> objPickupCartsDetails = BL.IncomingSoil.GetPickupCartsCount(customerID);

            if ((objPickupCartsDetails != null) && (objPickupCartsDetails.Count > 0))
            {
                //this.lblSoil.Text = VC.ToString(objPickupCartsDetails[0].PickupCount) + " Carts   " +
                //    VC.ToString(objPickupCartsDetails[0].NetWeight) + " Lbs.";
                //this.lblSoil.Text = VC.ToString(objPickupCartsDetails[0].PickupCount) + " Carts   " +
                //    VC.ToString(String.Format("{0:C0}", objPickupCartsDetails[0].NetWeight)) + " Lbs.";

                if (objPickupCartsDetails[0].NetWeight > 999)
                {
                    this.lblSoil.Text = VC.ToString(objPickupCartsDetails[0].PickupCount) + " Carts   " +
                      VC.ToString(String.Format("{0:#,#}", objPickupCartsDetails[0].NetWeight)) + " Lbs.";
                }
                else
                {
                    this.lblSoil.Text = VC.ToString(objPickupCartsDetails[0].PickupCount) + " Carts   " +
                        VC.ToString(String.Format("{0:C0}", objPickupCartsDetails[0].NetWeight)) + " Lbs.";
                }               

            }
            else
            {
                this.lblSoil.Text = "0 Lbs.";
            }

            List<Entities.DeliveryDayWiseCountsView> objDeliveredCartDetails = BL.Manifest.GetDeliveredCartCount(customerID);

            if ((objDeliveredCartDetails != null) && (objDeliveredCartDetails.Count > 0))
            {
                cartCount = (int)objDeliveredCartDetails[0].DeliveryCount + cartCount;
                netWt = (decimal)objDeliveredCartDetails[0].NetWeight + netWt;
                //customLabel3.Text = VC.ToString(netWt);
            }

            if (dgvPendingManifest.Rows.Count > 0)
            {
                foreach (DataGridViewRow grRow in dgvPendingManifest.Rows)
                {
                    if ((grRow.Cells["Division"].Value).ToString() == "Rooms" && Convert.ToInt32(grRow.Cells["CustomerID"].Value) == customerID)
                    //if ((grRow.Cells["Division"].Value).ToString() == "Rooms")
                    {
                        cartCount++;
                        netWt = netWt + Convert.ToDecimal(grRow.Cells["NWt"].Value);
                    }
                }

                //customLabel7.Text = VC.ToString(netWt);
            }

            if (cartCount > 0 || netWt > 0)
            {
                if (netWt > 999)
                {
                    this.lblClean.Text = VC.ToString(cartCount) + " Carts   " +
                     VC.ToString(String.Format("{0:#,#}", netWt)) + " Lbs.";
                }
                else
                {
                    this.lblClean.Text = VC.ToString(cartCount) + " Carts   " +
                     VC.ToString(String.Format("{0:C0}", netWt)) + " Lbs.";
                }

                //this.lblClean.Text = VC.ToString(cartCount) + " Carts   " +
                //     VC.ToString(String.Format("{0:C0}", netWt)) + " Lbs.";
            }
            else
            {
                this.lblClean.Text = "0 Lbs.";
            }

            if ((netWt > 0) && (objPickupCartsDetails != null) && (objPickupCartsDetails.Count > 0))
            {
                //decimal result = (decimal)((netWt / (objPickupCartsDetails[0].NetWeight - 1)) * 100);
                decimal result = (decimal)((objPickupCartsDetails[0].NetWeight / (netWt - 1)) * 100);
                decimal resultper = 100 - Math.Round(result, 1);
                //this.lbldifferernce.Text = result.ToString("#.##") + " %";
                if (resultper > 0)
                    this.lbldifferernce.Text = "-" + resultper.ToString() + " %";
                else
                    this.lbldifferernce.Text = resultper.ToString().Replace("-", "") + " %";
            }
            else
            {
                this.lbldifferernce.Text = "00.0 %";
            }
            //Added by Ravi K on 21st Oct 2013 to Pickup the machine ID from the database
            //on the basis of the machine.
            List<Entities.GetPCNameView> objGetPCIDbyName =
            BL.SystemSettings.GetPCIDbyPCName(System.Environment.MachineName);

            if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
            {
                this.machineID = VC.ToString(objGetPCIDbyName[0].PCID);
            }

        }

        #endregion Functions

        #region GridEvents
        /// <summary>
        /// Modified By: Ravi K   Date: 19th July 2013
        /// Remarks: Added if conditions for valdiating and enabling the
        ///          demanifest and manifest buttons on the basis of the 
        ///          processed value(background color "pale green")
        ///          which indicate the cart as manifested.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvPendingManifest_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvPendingManifest.Rows.Count > 0)
                {
                    if (dgvPendingManifest.SelectedRows.Count != 0)
                    {
                        if (Convert.ToBoolean(this.dgvPendingManifest.Rows[dgvPendingManifest.SelectedRows[0].Index].Cells["IsProcessed"].Value))
                        {
                            this.btnDeManifestCart.Enabled = true;
                            //Added by Ravi K on 19th Aug 2013 to keep the manifest Cart button
                            //disabled till the Customer is Selected.
                            if (this.btnSelectCustomer.Text != "&Select Customer")
                            {
                                this.btnManifestCart.Enabled = false;
                            }
                            //Added by Ravi K on 27th Aug 2013 to keep the CreateDeliveryManifest button enabled 
                            //When processed flag Value is true.
                            this.btnCreateDM.Enabled = true;
                        }
                        else
                        {
                            this.btnDeManifestCart.Enabled = false;
                            //Added by Ravi K on 19th Aug 2013 to keep the manifest Cart button
                            //disabled till the Customer is Selected
                            if (this.btnSelectCustomer.Text != "&Select Customer")
                            {
                                this.btnManifestCart.Enabled = true;
                            }
                            //Added by Ravi K on 27th Aug 2013 to keep the CreateDeliveryManifest button Disabled 
                            //as long as there processed flag Value is false.
                            this.btnCreateDM.Enabled = false;
                        }
                    }
                }
                //this.RefreshPercentVarianceGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date: 21st Aug 2013
        /// Remarks: Added a confirmation message for deleting the 
        ///          the cart from the pending manifest cart list.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvPendingManifest_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    if (e.ColumnIndex == 0)
                    {
                        int index = this.dgvPendingManifest.SelectedRows[0].Index;
                        //Added by Ravi to Validate the selected row Deletion on the basis 
                        //of the Delete column clicked in the grid by the user.
                        if (MessageBox.Show("Delete this Cart?", "Delete Cart",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            this.OnPendingManifestCellClick(index);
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
        /// Opens a new window to display the details of the Double Clicked Cell Content
        /// Created By  : Ravi K.       Date : 11-Dec-2012
        /// Modified By :               Date :
        /// Mod Reason  :To Display the Details of the Doubleclicked Cellcontent 
        ///              in the Grid for cart pending Manifests
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void dgvPendingManifest_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if ((e.RowIndex != -1) && (e.ColumnIndex != -1))
                {
                    this.CallOutgoingCleanDisplayForm();
                }

                this.InsertEventlog("dgvPendingManifest_CellDoubleClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        #endregion GridEvents

        #region FormEvents
        private void NewOCForm_KeyDown(object sender, KeyEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.Close();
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

        private void NewOCForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                this.isOpened = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void NewOCForm_Load(object sender, EventArgs e)
        {
            try
            {
                //Added By Ravi K on 26th July 2013 to display blinking for the
                //Customer selection button when the form is loaded.
                System.Windows.Forms.Timer customerButtonTimer = new System.Windows.Forms.Timer();
                customerButtonTimer.Tick += new EventHandler(ChangeSelectCustomerBackColor);
                customerButtonTimer.Interval = 500;
                customerButtonTimer.Start();

                //Added by Ravi K on 13th Sep 2013 to blink the datagrid row for %variance
                if ((this.dgvPercentVarianceItems.Rows.Count > 0) && (this.dgvPercentVarianceItems != null))
                {
                    System.Windows.Forms.Timer percentVarianceTimer = new System.Windows.Forms.Timer();
                    customerButtonTimer.Tick += new EventHandler(ChangePercentVarianceGridBackColor);
                    customerButtonTimer.Interval = 500;
                    customerButtonTimer.Start();
                }
                this.OnFormLoad();
                this.isFormLoadComplete = true;
                //this.dgvPendingManifest_SelectionChanged(sender, e);
                this.isLoadCompleteFlag = true;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void timerChangeButtonColor_Tick(object sender, EventArgs e)
        {
            //functionality to alternate the customer  selection button based on Timer Tick event
            ChangeSelectCustomerBackColor(sender, e);
        }

        private void timerVariance_Tick(object sender, EventArgs e)
        {
            //Functionality to Alternate the color of the Variance Grid Row whose variance 
            //is low by 100% of baseline indicating -100
            this.ChangePercentVarianceGridBackColor(sender, e);
        }
        private void NewOCForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void NewOCForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void chkPlant3_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void chkPlant2_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void chkCarts_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkBags_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void chkPlant2_CheckStateChanged(object sender, EventArgs e)
        {
            if (this.CustomerID != 0)
            {
                this.GetPendingManifestCartsForCustomerAndDivision(false);
            }
            else
            {
                this.GetPendingManifestCartsForCustomerAndDivision(true);
            }
        }

        private void chkPlant3_CheckStateChanged(object sender, EventArgs e)
        {
            if (this.CustomerID != 0)
            {
                this.GetPendingManifestCartsForCustomerAndDivision(false);
            }
            else
            {
                this.GetPendingManifestCartsForCustomerAndDivision(true);
            }
        }

        private void chkCarts_CheckStateChanged(object sender, EventArgs e)
        {
            if (this.CustomerID != 0)
            {
                this.GetPendingManifestCartsForCustomerAndDivision(false);
            }
            else
            {
                this.GetPendingManifestCartsForCustomerAndDivision(true);
            }
        }

        private void chkBags_CheckStateChanged(object sender, EventArgs e)
        {
            if (this.CustomerID != 0)
            {
                this.GetPendingManifestCartsForCustomerAndDivision(false);
            }
            else
            {
                this.GetPendingManifestCartsForCustomerAndDivision(true);
            }
        }

        #endregion FormEvents

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


       

    }

}