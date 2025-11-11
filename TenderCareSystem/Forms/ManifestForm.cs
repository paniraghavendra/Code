using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.Reporting.WinForms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Net.Mail;
using Entities;
using System.Runtime.InteropServices;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;
using TenderCareSystem.BO;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Headers;
namespace TenderCareSystem.Forms
{
    /// <summary>
    /// ManifestForm.cs - File name : This class file is the code behind file 
    /// for ManifestForm, which is used to display the pending manifest 
    /// and then create and print manifests
    /// selected cart id
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 16-May-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 05-Sept-2011
    /// Modified Reason : Small modifications in task 152
    /// </history>

    public partial class ManifestForm : Form
    {

        #region Variables

        private string menuName = string.Empty;
        private int customerID;
        private string customerName = string.Empty;
        private int weighmasterID;
        private string weighmasterName = string.Empty;
        private int driverID;
        private string driverName = string.Empty;
        private int deliveryMethodID;
        private string deliveryMethodName = string.Empty;
        private int timeHrs;
        private int timeMins;
        private string amPm = string.Empty;
        private int emptyCarts;
        private int loadedCarts;
        private int checkedCount;
        private double totalNetWt;
        private DataTable dtOC = new DataTable();
        private string manifestNumber = string.Empty;
        private OperationEnum operation;
        private string id = string.Empty;
        private DialogResult drResult;
        private bool savedFlag;
        private string caption = string.Empty;
        private bool cancelClickFlag;
        private bool printClickFlag = false;
        private int callOption;
        private string[] receipientEmailIDs;
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;
        private string _CCTNumberforReport;

        private string deliveryStatus;
        private string innerException;
        private string divisionName = string.Empty;
        private int customerDivisionID = 0;
        private DateTime deliveryDateTime;
        private string truckDetail;
        private string sLogFilePath = string.Empty; //Yogesh Gugale 6-June-2019 to store the log file path


        //Added by Umesh on 22/06/2023 for API fields
        private string address1;
        private string city;
        private string state;
        private string zip_code;
        private string county;
        private string phone;
        private string alt_phone;

        private string work_order_number;
        private string work_order_type;
        private string requested_timestamp;
        private string due_timestamp;
        private string name;
        private string description;
        private string hazards;
        private List<string> delivery_barcodes;
        private List<string> pickup_barcodes { get; set; }

        private int CartsCount = 0;
        private int BagsCount = 0;

        private int helperID;
        private string helperName = string.Empty;

        private bool isQuickTurn = false;
        private bool isDirectTransferEntry = false;

        #endregion Variables

        #region Public properties

        public string Id
        {
            set
            {
                this.id = value;
            }
            get
            {
                return this.id;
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
                this.weighmasterID = value;
            }
            get
            {
                return this.weighmasterID;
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

        public string HelperName
        {
            set
            {
                this.helperName = value;
            }
            get
            {
                return this.helperName;
            }
        }

        public string[] ReceipientEmailIDs
        {
            set
            {
                this.receipientEmailIDs = value;
            }
            get
            {
                return this.receipientEmailIDs;
            }
        }

        public string CCTNumberforReport
        {
            set
            {
                this._CCTNumberforReport = value;
            }
            get
            {
                return this._CCTNumberforReport;
            }
        }

        public string DeliveryStatus
        {
            set
            {
                this.deliveryStatus = value;
            }
            get
            {
                return this.deliveryStatus;
            }
        }

        public string InnerException
        {
            set
            {
                this.innerException = value;
            }
            get
            {
                return this.innerException;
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

        public DateTime DeliveryDateTime
        {
            set
            {
                this.deliveryDateTime = value;
            }
            get
            {
                return this.deliveryDateTime;
            }
        }
        public bool IsDirectTransferEntry
        {
            set
            {
                this.isDirectTransferEntry = value;
            }
            get
            {
                return this.isDirectTransferEntry;
            }
        }

        #endregion Public properties

        #region Constructors

        public ManifestForm()
        {
            InitializeComponent();
        }

        public ManifestForm(OperationEnum mode, string menu, int callOpt)
        {
            InitializeComponent();
            this.operation = mode;
            this.caption = menu;
            this.callOption = callOpt;
        }

        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.printClickFlag || this.county == "" || this.work_order_type == "" || this.due_timestamp == "" ||
                this.description == "" || this.hazards == "" || this.delivery_barcodes != null) { }

        }

        /// <summary>
        /// Function to disable controls in view mode
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By : Ravi K.       Date : 19th Mar 2013
        /// Mod Reason  : Commented the line btnVoidDM to enable the Void DM
        ///               button allowing the user to void the DM.
        /// </summary>
        public void DisableInViewMode()
        {
            this.grpManifest.Enabled = false;
            this.dgvManifestedCarts.ReadOnly = false;
            this.btnRefresh.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Enabled = false;
            //this.btnVoidDM.Enabled = false;
        }

        /// <summary>
        /// Function fills comboboxes and sets selected indexes for them
        /// Created By  : Suvarna S.    Date : 16-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboes()
        {
            // Set combobox selected indexes for predefined comboes
            this.cboDeliveryTimeHrs.SelectedIndex = 0;
            this.cboDeliveryTimeMins.SelectedIndex = 0;
            this.cboDeliveryTimeAmPm.SelectedIndex = 0;
            this.cboDeliveryMethod.SelectedIndex = 0;

            // Fill comboboes programatically
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForWM(this.cboWeighMaster, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForHelper(this.cboHelper, true, Enums.SelectAllEnum.Select);
        }

        /// <summary>
        /// Function does setttings for time controls.
        /// Created By  : Suvarna S.    Date : 23-August-2011
        /// Modified By : Ravi K        Date : 04th Jan 2013
        /// Mod Reason  : Passed the Converted PickupCurrentHour 
        ///               value to cbodeliveryTimeHrs
        /// </summary>
        private void SetTimeComboAndRadioButtons()
        {
            string SelectedHour = PickupCurrentHour(DateTime.Now.ToShortTimeString() + DateTime.Now.AddHours(2).ToString()).ToString();
            this.cboDeliveryTimeHrs.Text = SelectedHour; //"1";
            this.cboDeliveryTimeMins.Text = "00";
            this.cboDeliveryTimeAmPm.Text = "AM";
            this.rdoPickupTime1.Text = "1:00 AM";
            this.rdoPickupTime2.Text = "1:00 AM";
            this.rdoPickupTime3.Text = "1:00 AM";
        }

        //Added by Yogesh Gugale 12-April-2019 As per Richard inputs, want to change the existing truck number
        //Create a note pad file so in future, he can changed the truck numbers.
        private void FillComboTruckNumber()
        {
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            using (StreamReader sr = File.OpenText(sApplicationPath + "\\Truck Numbers.txt"))
            {
                cboTruckNumber.Items.Add("<Select>");
                string s = String.Empty;
                while ((s = sr.ReadLine()) != null)
                {
                    cboTruckNumber.Items.Add(s);
                }
            }
            if (cboTruckNumber.Items.Count > 0)
                cboTruckNumber.SelectedIndex = 1;
        }

        private void CheckPlantFilters()
        {
            this.chkPlant2.Checked = true;
            this.chkPlant3.Checked = true;
        }

        private void SelectCustomerFromLastEntryAndByPlant()
        {
            int selectedPlant = 0;
            if (this.chkPlant2.Checked && this.chkPlant3.Checked)
            {
                selectedPlant = 0;
            }
            else if (this.chkPlant2.Checked)
            {
                selectedPlant = 2;
            }
            else if (this.chkPlant3.Checked)
            {
                selectedPlant = 3;
            }
            this.cboCustomer.SelectedValue = BL.OutgoingClean.OutgoingCleanSelectTopOneCustomerByPlant(selectedPlant);
        }

        /// <summary>
        /// Function does form load settings
        /// Created By  : Suvarna S.    Date : 16-May-2011
        /// Modified By : Suvarna S.    Date : 17-May-2011
        /// Mod Reason  : To get manifest number
        /// </summary>
        private void OnFormLoad(object sender, EventArgs e)
        {
            if (this.operation == OperationEnum.View)
            {
                this.Text = "TCIS - Production\\Delivery Manifests [" + this.operation + " DM]";
            }
            else
            {
                this.Text = "TCIS - Production\\Delivery Manifests [" + this.operation + "]";
            }

            // When form load filled combo boxes 
            // and made first col visible false as initally grid is emtpy and displays added column
            this.FillComboTruckNumber();
            this.FillComboes();


            this.dgvManifestedCarts.Columns["chkChecked"].Visible = false;



            switch (this.operation)
            {
                case OperationEnum.Create:
                    // Get next manifest number
                    this.txtManifestNumber.Text = VC.ToString(BL.Manifest.GetNextManifestNumber());

                    this.SetTimeComboAndRadioButtons();
                    this.CheckPlantFilters();

                    this.cboWeighMaster.SelectedValue = TenderCareInformationSystemForm.UserID;
                    this.weighmasterID = VC.ToInt32(this.cboWeighMaster.SelectedValue);

                    //Commented the existing logic Added by Umesh for filtering based on plant selection
                    //this.cboCustomer.SelectedValue = BL.OutgoingClean.OutgoingCleanSelectTopOneCustomer();
                    SelectCustomerFromLastEntryAndByPlant();

                    if (this.customerID == 0)
                    {
                        this.customerID = VC.ToInt32(this.cboCustomer.SelectedValue);
                    }
                    else
                    {
                        this.cboCustomer.SelectedValue = this.customerID;
                    }

                    this.lblDateTimeCreatedValue.Text = "";

                    this.btnPrint.Enabled = false;
                    this.btnOK.Enabled = true;
                    this.lblVoidDMMessage.Visible = false;
                    //Added by Ravi K on 31st Oct 2013 to default the Truck Number to Select
                    this.cboTruckNumber.SelectedIndex = 0;
                    this.isNonBillable.Checked = false;
                    this.IsBillable.Checked = false;

                    break;

                case OperationEnum.Edit:
                    // Fill controls in view and edit mode
                    this.FillControls(sender, e);

                    // Disable sorting for columns
                    for (int i = 0; i <= this.dgvManifestedCarts.Columns.Count - 1; i++)
                    {
                        this.dgvManifestedCarts.Columns[i].SortMode =
                            DataGridViewColumnSortMode.Programmatic;
                    }

                    this.btnGetCarts.Enabled = false;
                    //Added by Ravi K on 31st Oct 2013 to default the Truck Number to Select
                    this.cboTruckNumber.SelectedIndex = 0;
                    break;

                case OperationEnum.View:
                    // Fill controls in view and edit mode
                    this.FillControls(sender, e);

                    // Disable sorting for columns
                    for (int i = 0; i <= this.dgvManifestedCarts.Columns.Count - 1; i++)
                    {
                        this.dgvManifestedCarts.Columns[i].SortMode =
                            DataGridViewColumnSortMode.Programmatic;
                    }
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function fills controls with values in edit and view mode
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Modified By : Ravi k.    Date : 06-Dec-2011
        /// Mod Reason  : Changes to avoid duplicate values in item code.
        /// Mod Reason  : Written the code for Print CCT Button to be disabled when the User 
        ///               selects a Void DM for Viewing.
        /// Modified By : Ravi k.    Date : 29-Jan-2011
        /// Mod Reason  : to display the Bill to Name when available in the place of DelivertoName
        /// 
        ///               
        /// </summary>
        private void FillControls(object sender, EventArgs e)
        {
            // Get data from manifest table and fill into controls

            DataTable dtManifest = new DataTable();

            if (isDirectTransferEntry)
            {
                dtManifest = DirectTransferReceiptSelectToDisplayDetails(VC.ToString(this.id));
            }
            else
            {

                dtManifest =
                    BL.Manifest.ManifestSelectToDisplayDetails(VC.ToString(this.id));

                dtManifest.Columns.Add("Plant");
                foreach (DataRow dr in dtManifest.Rows)
                {
                    string manifestnumber = dr["ManifestNumber"].ToString();

                    string plantID = BL.OutgoingClean.GetPlantIdFromOutgoingCleanByManifestNumber(manifestnumber);
                    dr["Plant"] = plantID;

                    //string outgoingCleanNumber = dr["OutgoingCleanNumber"].ToString();

                    //string HangerBarcode = BL.Manifest.GetHangerBarFromOutgoingCleanNumber(manifestnumber);
                }
            }


            if ((dtManifest != null) && (dtManifest.Rows.Count > 0))
            {



                if (Convert.ToBoolean(dtManifest.Rows[0]["IsVoid"]))
                {
                    this.lblVoidDMMessage.Visible = true;
                    //written by Ravi on 06th Dec 2012 to disable the Print CCT Button a Void DM is selected for viewing.
                    btnPrintCCT.Enabled = false;
                }
                else
                {
                    this.lblVoidDMMessage.Visible = false;
                    btnPrintCCT.Enabled = true;
                }

                this.txtManifestNumber.Text = VC.ToString(dtManifest.Rows[0]["ManifestNumber"]);

                this.helperID = BL.Manifest.GetHelperIdFromManifest(this.txtManifestNumber.Text);

                DataTable dtQuickTurn = BL.Manifest.GetQuickBillableFlagFromManifest(this.txtManifestNumber.Text);
                if (dtQuickTurn.Rows.Count > 0)
                {
                    if (dtQuickTurn.Rows[0]["IsQuickBillableTurn"].ToString() == "True")
                    {
                        if (dtQuickTurn.Rows[0]["IsBillable"].ToString() == "True")
                        {
                            this.isQuickTurn = true;
                            IsBillable.Checked = true;
                        }
                        else
                        {
                            this.isQuickTurn = false;
                            isNonBillable.Checked = true;
                        }
                    }
                    else
                    {
                        IsBillable.Checked = false;
                        isNonBillable.Checked = false;
                    }

                }
                else
                {
                    IsBillable.Checked = false;
                    isNonBillable.Checked = false;
                }


                this.cboHelper.SelectedValue = VC.ToString(this.helperID);

                this.dtpDate.Value = Convert.ToDateTime(
                    Convert.ToDateTime(dtManifest.Rows[0]["Date"]).ToShortDateString());
                try
                {
                    //Ravi K on 29th Jan 2013 to display the Bill to Name when available for DelivertoName

                    if (this.operation == OperationEnum.View)
                    {

                        if (!string.IsNullOrEmpty(VC.ToString(dtManifest.Rows[0]["BillToName"])))
                        {
                            this.cboCustomer.Visible = false;
                            this.txtCustomerAltName.Visible = true;
                            this.txtCustomerAltName.Text = dtManifest.Rows[0]["BillToName"].ToString();
                            this.cboCustomer.SelectedValue = VC.ToString(dtManifest.Rows[0]["CustomerID"]);
                        }
                        else
                        {
                            this.cboCustomer.SelectedValue = VC.ToString(dtManifest.Rows[0]["CustomerID"]);
                        }
                    }

                    this.cboCustomer_SelectionChangeCommitted(sender, e);
                    this.customerID = VC.ToInt32(dtManifest.Rows[0]["CustomerID"]);

                    if (!string.IsNullOrEmpty(VC.ToString(dtManifest.Rows[0]["BillToName"])))
                    {
                        this.CustomerName = this.txtCustomerAltName.Text;
                    }
                }
                catch (Exception ex)
                {
                    throw new ArgumentException(ex.Message + "<Space> " + ex.InnerException);
                }

                string time = VC.ToString(dtManifest.Rows[0]["Time"]);

                if (!((dtManifest.Rows[0]["AmPm"].ToString() == "AM")
                    || (string.IsNullOrEmpty(dtManifest.Rows[0]["AmPm"].ToString()))))
                {
                    time = Common.ConvertHours(dtManifest.Rows[0]["Time"] + " " + dtManifest.Rows[0]["AmPm"]);
                }
                else
                {
                    if ((dtManifest.Rows[0]["Time"].ToString()).Length == 4)
                    {
                        time = "0" + dtManifest.Rows[0]["Time"].ToString();
                    }
                    else
                    {
                        time = dtManifest.Rows[0]["Time"].ToString();
                    }

                }

                if (time.Length > 4)
                {
                    this.cboDeliveryTimeHrs.Text = time.Substring(0, 2);
                }
                else
                {
                    if (this.cboDeliveryTimeHrs.Text.Trim() != time.Substring(0, 1))
                    {
                        this.cboDeliveryTimeHrs.Text = time.Substring(0, 2);
                        this.rdoPickupTimeCustom.Checked = true;
                    }
                }

                if (VC.ToString(dtManifest.Rows[0]["Time"]).Length > 4)
                {
                    this.cboDeliveryTimeMins.Text =
                        VC.ToString(dtManifest.Rows[0]["Time"]).Substring(3, 2);
                }
                else
                {
                    if (this.cboDeliveryTimeMins.Text.Trim() != time.Substring(2, 2))
                    {
                        this.cboDeliveryTimeMins.Text =
                        VC.ToString(dtManifest.Rows[0]["Time"]).Substring(2, 2);
                        this.rdoPickupTimeCustom.Checked = true;
                    }
                }

                if (this.cboDeliveryTimeAmPm.Text.Trim() !=
                    VC.ToString(dtManifest.Rows[0]["AmPm"]).Trim())
                {
                    this.rdoPickupTimeCustom.Checked = true;
                }


                this.cboDeliveryTimeAmPm.Text = VC.ToString(dtManifest.Rows[0]["AmPm"]);
                this.cboWeighMaster.SelectedValue = VC.ToString(dtManifest.Rows[0]["WeighMasterID"]);
                this.weighmasterID = VC.ToInt32(dtManifest.Rows[0]["WeighMasterID"]);
                this.cboDriver.SelectedValue = VC.ToString(dtManifest.Rows[0]["DriverID"]);
                this.driverID = VC.ToInt32(dtManifest.Rows[0]["DriverID"]);
                this.cboDeliveryMethod.SelectedIndex = VC.ToInt32(dtManifest.Rows[0]["DeliveryMethod"]);
                this.txtNotes.Text = VC.ToString(dtManifest.Rows[0]["Notes"]);
                this.lblDateTimeCreatedValue.Text = VC.ToString(dtManifest.Rows[0]["DateTimeCreated"]);



                //Added by Ravi K on 11th Nov 2013 to Display the Truck number in the Trucknumber combo.
                //start 11th Nov 2013
                this.txtTruckDetails.Visible = true;
                int currentLocationX = this.txtTruckDetails.Location.X;
                int currentLocationY = this.txtTruckDetails.Location.Y;

                this.txtTruckDetails.Location = new Point(currentLocationX - 120, currentLocationY);
                this.txtTruckDetails.Text = VC.ToString(dtManifest.Rows[0]["TruckNumber"]);
                this.cboTruckNumber.Visible = false;
                //end 11th Nov 2013
                // Get data from manifest details and fill and set grid
                //Added by Ravi K to check the if the ManifestDetail is not null
                if (this.isDirectTransferEntry)
                {
                    if (BL.CartLocation.GetDirectTransfersDeliveryCartIds(VC.ToString(this.id)) != null)
                    {
                        DataTable dtManifestDetails =
                            BL.CartLocation.GetDirectTransfersDeliveryCartIds(VC.ToString(this.id));

                        dtManifestDetails.Columns.Add("ItemsByQty");
                        dtManifestDetails.Columns.Add("GWt", typeof(decimal));
                        dtManifestDetails.Columns.Add("TWt", typeof(decimal));
                        dtManifestDetails.Columns.Add("NWt", typeof(decimal));
                        dtManifestDetails.Columns.Add("IsCartManualyEntered");
                        dtManifestDetails.Columns.Add("MachineReadableCartID");
                        dtManifestDetails.Columns.Add("LinenType");

                        foreach (DataRow dtRow in dtManifestDetails.Rows)
                        {
                            if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                            {
                                dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                            {
                                dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                            }

                            if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                            {
                                dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                            }

                            switch (Convert.ToInt32(dtRow["LinenTypeID"]))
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

                                //Added Yogesh Gugale 24-June-2019 when any DM after manifested, if you want to view at that time special linen type should be added into the 
                                //Type column
                                case 4:
                                    dtRow["LinenType"] =
                                       Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.SoilCounts));
                                    break;
                                case 5:
                                    dtRow["LinenType"] =
                                        Convert.ToString(Enums.LinenTypeEnum.Hypoallergenic);
                                    break;
                                case 6:
                                    dtRow["LinenType"] =
                                        Convert.ToString(Enums.LinenTypeEnum.Discontinued);
                                    break;
                                case 7:
                                    dtRow["LinenType"] =
                                        Convert.ToString(Enums.LinenTypeEnum.Reclaimed);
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
                        }

                        if ((dtManifestDetails != null) && (dtManifestDetails.Rows.Count > 0))
                        {
                            foreach (DataRow dtRow in dtManifestDetails.Rows)
                            {
                                List<Entities.OutgoingClean> objOutgoingClean
                                      = new List<Entities.OutgoingClean>();

                                string ocNumber = VC.ToString(dtRow["OutgoingCleanNumber"]);

                                dtRow["Items"] = ">>>Empty Cart<<<";

                            }

                            this.SetGrid(dtManifestDetails);
                        }

                        // This function calcuates loaded, empty and total carts 
                        // and sets them to lables on the form
                        this.DeliveryManifest();
                    }

                }
                if (BL.Manifest.ManifestDetailSelect(VC.ToString(this.id)) != null)
                {
                    DataTable dtManifestDetails =
                        BL.Manifest.ManifestDetailSelect(VC.ToString(this.id));


                    dtManifestDetails.Columns.Add("Plant");

                    foreach (DataRow dr in dtManifestDetails.Rows)
                    {
                        string manifestnumber = dr["ManifestNumber"].ToString();

                        string plantID = BL.OutgoingClean.GetPlantIdFromOutgoingCleanByManifestNumber(manifestnumber);
                        dr["Plant"] = plantID;
                    }


                    dtManifestDetails.Columns.Add("ItemsByQty");
                    dtManifestDetails.Columns.Add("GWt", typeof(decimal));
                    dtManifestDetails.Columns.Add("TWt", typeof(decimal));
                    dtManifestDetails.Columns.Add("NWt", typeof(decimal));
                    dtManifestDetails.Columns.Add("IsCartManualyEntered");
                    dtManifestDetails.Columns.Add("MachineReadableCartID");
                    dtManifestDetails.Columns.Add("LinenType");

                    foreach (DataRow dtRow in dtManifestDetails.Rows)
                    {
                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                        {
                            dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                        {
                            dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                        }

                        if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                        {
                            dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                        }

                        switch (Convert.ToInt32(dtRow["LinenTypeID"]))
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

                            //Added Yogesh Gugale 24-June-2019 when any DM after manifested, if you want to view at that time special linen type should be added into the 
                            //Type column
                            case 4:
                                dtRow["LinenType"] =
                                   Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.SoilCounts));
                                break;
                            case 5:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Hypoallergenic);
                                break;
                            case 6:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Discontinued);
                                break;
                            case 7:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Reclaimed);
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
                    }

                    if ((dtManifestDetails != null) && (dtManifestDetails.Rows.Count > 0))
                    {
                        foreach (DataRow dtRow in dtManifestDetails.Rows)
                        {
                            List<Entities.OutgoingClean> objOutgoingClean
                                  = new List<Entities.OutgoingClean>();

                            string ocNumber = VC.ToString(dtRow["OutgoingCleanNumber"]);

                            objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectForManifested(ocNumber);
                            //VC.ToString(dtRow["OutgoingCleanNumber"]));

                            List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem
                                  = new List<Entities.OutgoingCleanLinenItemsWithName>();

                            objOutgoingCleanLinenItem =
                                BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                                VC.ToString(dtRow["OutgoingCleanNumber"]));

                            if (objOutgoingCleanLinenItem != null)
                            {
                                DataTable dtItems =
                                       Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                                DataView dvFilter = dtItems.DefaultView;
                                dvFilter.RowFilter = "LinenItemID <> 0";
                                dtItems = dvFilter.ToTable();

                                dtItems.DefaultView.ToTable(true, "LinenItemID");

                                if (objOutgoingCleanLinenItem != null)
                                {
                                    // Get items and set them as space seperated
                                    dtItems = Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                                    if ((dtItems != null) && (dtItems.Rows.Count > 0))
                                    {
                                        dtRow["Items"] = string.Empty;
                                        dtRow["ItemsByQty"] = string.Empty;

                                        foreach (DataRow row in dtItems.Rows)
                                        {
                                            if (!string.IsNullOrEmpty(VC.ToString(row["BillingMethod"])))
                                            {
                                                if (VC.ToInt32(row["BillingMethod"]) == 1)
                                                {
                                                    string[] itemCodes =
                                                        VC.ToString(dtRow["ItemsByQty"]).Trim().Split(' ');

                                                    if (!itemCodes.Contains(VC.ToString(row["Abbreviation"])))
                                                    {
                                                        dtRow["ItemsByQty"] =
                                                            dtRow["ItemsByQty"] + " " + row["Abbreviation"];
                                                        dtRow["Count"] = row["Quanity"];
                                                    }
                                                }
                                                else
                                                {
                                                    string[] itemCodes =
                                                        VC.ToString(dtRow["Items"]).Trim().Split(' ');

                                                    if (!itemCodes.Contains(VC.ToString(row["Abbreviation"])))
                                                    {
                                                        dtRow["Items"] =
                                                            dtRow["Items"] + " " + row["Abbreviation"];
                                                        dtRow["Count"] = row["Quanity"];
                                                    }
                                                }
                                            }

                                            if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 6 ||
                                                                   Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 7 ||
                                                                   Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 8 ||
                                                                   Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                                            {
                                                dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                                            }


                                            if (objOutgoingClean.Count > 0)
                                            {
                                                if (!string.IsNullOrEmpty(Convert.ToString(objOutgoingClean[0].IsCartManualyEntered)))
                                                {
                                                    dtRow["IsCartManualyEntered"] =
                                                            Convert.ToBoolean(objOutgoingClean[0].IsCartManualyEntered);
                                                }
                                                if (!string.IsNullOrEmpty(Convert.ToString(objOutgoingClean[0].MachineReadableCartID)))
                                                {
                                                    dtRow["MachineReadableCartID"] =
                                                            Convert.ToString(objOutgoingClean[0].MachineReadableCartID);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        dtRow["Items"] = ">>>Empty Cart<<<";
                                    }
                                }
                            }
                        }

                        this.SetGrid(dtManifestDetails);
                    }

                    // This function calcuates loaded, empty and total carts 
                    // and sets them to lables on the form
                    this.DeliveryManifest();
                }
            }
        }

        /// <summary>
        /// Function adds columns to dtOC datatable.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void AddColumnsToDtOC()
        {
            this.dtOC.Columns.Add("Checked");
            this.dtOC.Columns.Add("No");
            this.dtOC.Columns.Add("Items");
            this.dtOC.Columns.Add("BillingMethod");
            this.dtOC.Columns.Add("Count");
            this.dtOC.Columns.Add("LinenType");
        }

        /// <summary>
        /// Function sets datasource to null.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDataSourceToNull()
        {
            this.dgvManifestedCarts.DataSource = null;
            this.dgvManifestedCarts.Columns["chkChecked"].Visible = false;
            //Common.ShowMessage("No records to select.");

            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Canceled);
            //Added by Umesh on 18/10/2024 for enabling the customer selection if data is not available for selected
            cboCustomer.Enabled = true;

        }

        /// <summary>
        /// Function generates datasets that can be bind to report.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool CreateDatatableForReport()
        {
            bool reportFlag = true;

            // Get data from outgoing clean and outgoing clean view (wts in integer format)
            List<Entities.vwOutgoingClean> objOutgoingCleanView =
                new List<Entities.vwOutgoingClean>();
            List<Entities.vwOutgoingCleanManifested> objOutgoingClean =
                new List<Entities.vwOutgoingCleanManifested>();

            if (this.operation == OperationEnum.Create)
            {
                objOutgoingCleanView =
                    BL.OutgoingClean.vwOutgoingCleanSelectAllForCustomer(this.customerID);

                if ((objOutgoingCleanView != null) && (objOutgoingCleanView.Count > 0))
                {
                    // Create own datatable to send it to report
                    this.dtOC = Classes.Common.ListToDataTable(objOutgoingCleanView);
                    this.AddColumnsToDtOC();
                }
                else
                {
                    this.SetDataSourceToNull();
                    reportFlag = false;
                }
            }
            else
            {
                objOutgoingClean = BL.OutgoingClean.vwOutgoingCleanManifestedSelect(
                    this.customerID, VC.ToString(this.id));

                if ((objOutgoingClean != null) && (objOutgoingClean.Count > 0))
                {
                    // Create own datatable to send it to report
                    this.dtOC = Classes.Common.ListToDataTable(objOutgoingClean);
                    this.AddColumnsToDtOC();
                }
                else
                {
                    this.SetDataSourceToNull();
                    reportFlag = false;
                }
            }



            return reportFlag;
        }

        /// <summary>
        /// Function calculates summary of carts loaded, empty and total.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CalculateSummaryOfCarts()
        {
            this.emptyCarts = 0;
            this.loadedCarts = 0;
            this.checkedCount = 0;
            this.totalNetWt = 0;
            int fandBLoaded = 0;
            int spaLoaded = 0;
            int roomsLoaded = 0;

            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
            {
                if (dgvRow.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                {
                    this.emptyCarts = this.emptyCarts + 1;
                }
                else
                {
                    this.loadedCarts = this.loadedCarts + 1;
                }

                //if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 6 ||
                //                       Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 7 ||
                //                       Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 8 ||
                //                       Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                //{
                //    dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                //}

                //if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                //{
                //    dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                //}

                this.checkedCount = this.emptyCarts + this.loadedCarts;
                this.totalNetWt = this.totalNetWt + Convert.ToDouble(dgvRow.Cells["NetWeight"].Value);

                if (dgvRow.Cells["Items"].Value.ToString() != ">>>Empty Cart<<<")
                {
                    switch (VC.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value))
                    {
                        case 1:
                            roomsLoaded = roomsLoaded + 1;
                            break;

                        case 2:
                            fandBLoaded = fandBLoaded + 1;
                            break;

                        case 3:
                            spaLoaded = spaLoaded + 1;
                            break;

                        default:
                            break;
                    }
                }
            }

            this.lblRoomsNumber.Text = VC.ToString(roomsLoaded);
            this.lblFAndBNumber.Text = VC.ToString(fandBLoaded);
            this.lblSpaNumber.Text = VC.ToString(spaLoaded);
            this.lblTotalLoadedNumber.Text = VC.ToString(this.loadedCarts);
            this.lblEmptyNumber.Text = VC.ToString(this.emptyCarts);
            this.lblTotalNumber.Text = VC.ToString(this.checkedCount);
            this.lblTotalNetWtNumber.Text = string.Format("{0:0,0}", Convert.ToInt32(this.totalNetWt));
        }

        private void FilterDataByPlant()
        {

            string plantFilter = "";
            if (chkPlant2.Checked == true && chkPlant3.Checked == false)
            {
                plantFilter = "2";
            }
            else if (chkPlant2.Checked == false && chkPlant3.Checked == true)
            {
                plantFilter = "3";
            }
            else if (chkPlant2.Checked && chkPlant3.Checked)
            {
                plantFilter = "2,3";
            }

            if (!this.dtOC.Columns.Contains("Plant"))
            {

                this.dtOC.Columns.Add("Plant");

                foreach (DataRow dr in this.dtOC.Rows)
                {
                    string outgoingCleanNumber = dr["OutgoingCleanNumber"].ToString();

                    string plantID = BL.OutgoingClean.GetPlantIdFromOutgoingClean(outgoingCleanNumber);
                    dr["Plant"] = plantID;
                }

            }


            DataView dvFilter = this.dtOC.DefaultView;
            dvFilter.RowFilter = "Plant IN (" + plantFilter + ")";
            this.dtOC = dvFilter.ToTable();

        }

        /// <summary>
        /// Function gets outgoing clean details from the database for selected customer to generate DM.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 16-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DeliveryManifest()
        {
            bool DMFlag = this.CreateDatatableForReport();

            if (this.operation == OperationEnum.Create)
            {
                this.FilterDataByPlant();
            }

            if (this.isDirectTransferEntry)
            {

            }
            if (DMFlag)
            {
                int number = 1;

                if ((dtOC != null) && (dtOC.Rows.Count > 0))
                {
                    dtOC.Columns.Add("ItemsByQty");

                    // Generate own datatable to send it to report
                    foreach (DataRow dtRow in dtOC.Rows)
                    {
                        switch (Convert.ToInt32(dtRow["LinenTypeID"]))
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
                            //Added by Yogesh Gugale 19-June-2019 to show the linen type if it was Soil Counts or Hypoallergenic
                            case 4:
                                dtRow["LinenType"] =
                                    Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.SoilCounts));
                                break;
                            case 5:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Hypoallergenic);
                                break;
                            case 6:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Discontinued);
                                break;

                            case 7:
                                dtRow["LinenType"] =
                                    Convert.ToString(Enums.LinenTypeEnum.Reclaimed);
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


                        //Added by Umesh on 20/06/2023

                        //if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 6 ||
                        //    Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 7 ||
                        //    Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 8 ||
                        //    Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                        //{
                        //    dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                        //}

                        //if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                        //{
                        //    dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                        //}

                        if (string.IsNullOrEmpty((dtRow["CartColor"]).ToString()))
                        {
                            dtRow["CartColor"] =
                                BL.Cart.GetCartColor(VC.ToInt32(dtRow["HumanReadableCartID"]));
                        }

                        dtRow["No"] = number;

                        List<Entities.OutgoingClean> objOutgoingClean
                              = new List<Entities.OutgoingClean>();

                        objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectForNoYetManifested(
                                VC.ToString(dtRow["OutgoingCleanNumber"]));

                        List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItem
                           = new List<Entities.OutgoingCleanLinenItemsWithName>();

                        if (this.operation == OperationEnum.Create)
                        {
                            if (string.IsNullOrEmpty((dtRow["BillingMethod"]).ToString()))
                            {
                                dtRow["BillingMethod"] = BL.LinenItemsExpected.GetBillingMethod(
                                    this.customerID, VC.ToInt32(dtRow["OutgoingCleanID"]));
                                objOutgoingCleanLinenItem =
                                    BL.OutgoingClean.OutgoingCleanLinenItemsWithNameSelect(
                                    VC.ToString(dtRow["OutgoingCleanNumber"]));
                            }
                        }

                        dtRow["Checked"] = true;

                        if (objOutgoingCleanLinenItem != null)
                        {
                            // Get items and set them as space seperated
                            DataTable dtItems =
                                Classes.Common.ListToDataTable(objOutgoingCleanLinenItem);

                            DataView dvFilter = dtItems.DefaultView;
                            dvFilter.RowFilter = "LinenItemID <> 0";
                            dtItems = dvFilter.ToTable();

                            dtItems.DefaultView.ToTable(true, "LinenItemID");

                            if ((dtItems != null) && (dtItems.Rows.Count > 0))
                            {
                                foreach (DataRow row in dtItems.Rows)
                                {
                                    if (!string.IsNullOrEmpty(VC.ToString(row["BillingMethod"])))
                                    {
                                        if (VC.ToInt32(row["BillingMethod"]) == 1)
                                        {
                                            string[] itemCodes =
                                                VC.ToString(dtRow["ItemsByQty"]).Trim().Split(' ');

                                            if (!itemCodes.Contains(VC.ToString(row["Abbreviation"])))
                                            {
                                                dtRow["ItemsByQty"] =
                                                    dtRow["ItemsByQty"] + " " + row["Abbreviation"];
                                                dtRow["Count"] = row["Quanity"];
                                            }
                                        }
                                        else
                                        {
                                            string[] itemCodes =
                                                VC.ToString(dtRow["Items"]).Trim().Split(' ');

                                            if (!itemCodes.Contains(VC.ToString(row["Abbreviation"])))
                                            {
                                                dtRow["Items"] = dtRow["Items"] + " " + row["Abbreviation"];
                                                dtRow["Count"] = row["Quanity"];
                                            }
                                        }

                                        if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 6 ||
                                        Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 7 ||
                                        Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 8 ||
                                        Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                                        {
                                            dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                                        }

                                        if (Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()) == 9)
                                        {
                                            dtRow["Items"] = BL.Common.GetLinenItemNameFromDiscardType(Convert.ToInt32(row["PhysicalCountEntryMode"].ToString()));
                                        }

                                    }

                                    if (objOutgoingClean.Count > 0)
                                    {
                                        if (!string.IsNullOrEmpty(Convert.ToString(objOutgoingClean[0].IsCartManualyEntered)))
                                        {
                                            dtRow["IsCartManualyEntered"] =
                                                    Convert.ToBoolean(objOutgoingClean[0].IsCartManualyEntered);
                                        }

                                        if (!string.IsNullOrEmpty(Convert.ToString(objOutgoingClean[0].MachineReadableCartID)))
                                        {
                                            dtRow["MachineReadableCartID"] =
                                                    Convert.ToString(objOutgoingClean[0].MachineReadableCartID);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                dtRow["Items"] = ">>>Empty Cart<<<";
                            }
                        }

                        number++;
                    }
                }

                dtOC.Columns.Add("GWt", typeof(decimal));
                dtOC.Columns.Add("TWt", typeof(decimal));
                dtOC.Columns.Add("NWt", typeof(decimal));

                foreach (DataRow dtRow in dtOC.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["GrossWeight"])))
                    {
                        dtRow["GWt"] = Convert.ToDecimal(dtRow["GrossWeight"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                    {
                        dtRow["TWt"] = Convert.ToDecimal(dtRow["TareWeight"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["NetWeight"])))
                    {
                        dtRow["NWt"] = Convert.ToDecimal(dtRow["NetWeight"]);
                    }
                }

                // Set datasource to gridview in create mode
                if (this.operation == OperationEnum.Create)
                {
                    this.SetGrid(dtOC);
                }

                // Calculate summary of carts and display on the labels
                this.CalculateSummaryOfCarts();
            }

        }

        /// <summary>
        ///// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnVisibilityAndHeaderTextInCreateMode()
        {
            this.dgvManifestedCarts.Columns["chkChecked"].Visible = true;

            if (this.operation == OperationEnum.Create)
            {
                this.dgvManifestedCarts.Columns["OutgoingCleanID"].Visible = false;
            }
            else
            {
                this.dgvManifestedCarts.Columns["ID"].Visible = false;
            }

            this.dgvManifestedCarts.Columns["LinenTypeID"].Visible = false;
            this.dgvManifestedCarts.Columns["ColorVisual"].Visible = false;
            this.dgvManifestedCarts.Columns["GrossWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["TareWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["NetWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["DeliverToName"].Visible = false;
            this.dgvManifestedCarts.Columns["CustomerID"].Visible = false;
            this.dgvManifestedCarts.Columns["CustomerDivisionID"].Visible = false;
            this.dgvManifestedCarts.Columns["MachineReadableCartID"].Visible = false;
            this.dgvManifestedCarts.Columns["CartsCompleted"].Visible = false;
            this.dgvManifestedCarts.Columns["Manifested"].Visible = false;
            this.dgvManifestedCarts.Columns["IsDeleted"].Visible = false;
            this.dgvManifestedCarts.Columns["UserID"].Visible = false;
            this.dgvManifestedCarts.Columns["DateTimeProcessed"].Visible = false;
            this.dgvManifestedCarts.Columns["EntityState"].Visible = false;
            this.dgvManifestedCarts.Columns["EntityKey"].Visible = false;
            this.dgvManifestedCarts.Columns["No"].Visible = false;
            this.dgvManifestedCarts.Columns["BillingMethod"].Visible = false;
            this.dgvManifestedCarts.Columns["Checked"].Visible = false;
            this.dgvManifestedCarts.Columns["Count"].Visible = false;
            this.dgvManifestedCarts.Columns["OutgoingCleanNumber"].Visible = false;
            this.dgvManifestedCarts.Columns["IsCartManualyEntered"].Visible = false;
            this.dgvManifestedCarts.Columns["IsProcessed"].Visible = false;
            this.dgvManifestedCarts.Columns["Division"].HeaderText = "Cost Center";
            this.dgvManifestedCarts.Columns["LinenType"].HeaderText = "Type";
            this.dgvManifestedCarts.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvManifestedCarts.Columns["GWt"].HeaderText = "Gross Wt.";
            this.dgvManifestedCarts.Columns["TWt"].HeaderText = "Tare Wt.";
            this.dgvManifestedCarts.Columns["NWt"].HeaderText = "Net Wt.";
            this.dgvManifestedCarts.Columns["Items"].HeaderText = "Items (Wt.)";
            this.dgvManifestedCarts.Columns["ItemsByQty"].HeaderText = "Items (Qty.)";
            this.dgvManifestedCarts.Columns["CCTNumber"].HeaderText = "CCT#";
            this.dgvManifestedCarts.Columns["CartColor"].HeaderText = "Cart Color";
            //this.dgvManifestedCarts.Columns["PlantId"].HeaderText = "Plant";

        }

        /// <summary>
        /// Function sets datagridview columns valuetype and text alignment.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnDefaultValuesAndTextAlignmentInCreateMode()
        {
            this.dgvManifestedCarts.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["GWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["TWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["NWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["Items"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["ItemsByQty"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["CCTNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvManifestedCarts.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["GWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["TWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["NWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["Items"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["ItemsByQty"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["CCTNumber"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvManifestedCarts.Columns["GWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["GWt"].DefaultCellStyle.Format = "#,#";
            this.dgvManifestedCarts.Columns["TWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["TWt"].DefaultCellStyle.Format = "#,#";
            this.dgvManifestedCarts.Columns["NWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["NWt"].DefaultCellStyle.Format = "#,#";
        }

        /// <summary>
        /// Function sets columns display index and readonly property.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDisplayIndexAndReadOnlyInCreateMode()
        {
            this.dgvManifestedCarts.Columns["LinenType"].DisplayIndex = 1;
            this.dgvManifestedCarts.Columns["Plant"].DisplayIndex = 2;
            this.dgvManifestedCarts.Columns["Division"].DisplayIndex = 3;
            this.dgvManifestedCarts.Columns["CCTNumber"].DisplayIndex = 4;
            this.dgvManifestedCarts.Columns["HumanReadableCartID"].DisplayIndex = 5;
            this.dgvManifestedCarts.Columns["CartColor"].DisplayIndex = 6;
            this.dgvManifestedCarts.Columns["Items"].DisplayIndex = 7;
            this.dgvManifestedCarts.Columns["ItemsByQty"].DisplayIndex = 8;
            this.dgvManifestedCarts.Columns["GWt"].DisplayIndex = 9;
            this.dgvManifestedCarts.Columns["TWt"].DisplayIndex = 10;
            this.dgvManifestedCarts.Columns["NWt"].DisplayIndex = 11;

            this.dgvManifestedCarts.Columns["chkChecked"].ReadOnly = false;
            this.dgvManifestedCarts.Columns["Division"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["LinenType"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Plant"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["HumanReadableCartID"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["CartColor"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Items"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["ItemsByQty"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["GWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["TWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["NWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["CCTNumber"].ReadOnly = true;
        }

        /// <summary>
        /// Function sets width of datagridview columns.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By : Ravi K        Date : 06th Jan 2014
        /// Mod Reason  : Increased the width of the LinenType coluimn to Display completely
        ///               inspite of double clicking the column border. 
        /// </summary>
        private void SetColumnWidthInCreateMode()
        {
            this.dgvManifestedCarts.Columns["Division"].Width =
              ((this.dgvManifestedCarts.Width * 7) / 100);
            this.dgvManifestedCarts.Columns["LinenType"].Width =
                ((this.dgvManifestedCarts.Width * 6) / 100);    //10  6
            this.dgvManifestedCarts.Columns["Plant"].Width =
                ((this.dgvManifestedCarts.Width * 4) / 100);
            this.dgvManifestedCarts.Columns["HumanReadableCartID"].Width =
               ((this.dgvManifestedCarts.Width * 5) / 100);  //9  5
            this.dgvManifestedCarts.Columns["CartColor"].Width =
              ((this.dgvManifestedCarts.Width * 10) / 100);
            this.dgvManifestedCarts.Columns["Items"].Width =
                ((this.dgvManifestedCarts.Width * 26) / 100); //15 26
            this.dgvManifestedCarts.Columns["ItemsByQty"].Width =
                ((this.dgvManifestedCarts.Width * 11) / 100); //14 11
            this.dgvManifestedCarts.Columns["GWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100);  //8 5
            this.dgvManifestedCarts.Columns["TWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100); //8 5
            this.dgvManifestedCarts.Columns["NWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100); //8 5
            this.dgvManifestedCarts.Columns["CCTNumber"].Width =
                ((this.dgvManifestedCarts.Width * 6) / 100); //8 6
        }

        /// <summary>
        /// Function sets datagridview.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGridInCreateMode()
        {
            this.SetColumnVisibilityAndHeaderTextInCreateMode();
            this.SetDisplayIndexAndReadOnlyInCreateMode();
            this.SetColumnWidthInCreateMode();
            this.SetColumnDefaultValuesAndTextAlignmentInCreateMode();
        }

        /// <summary>
        /// Function sets datagridview columns visibility and header text in edit mode.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnVisibilityAndHeaderTextInEditViewMode()
        {
            this.dgvManifestedCarts.Columns["chkChecked"].Visible = true;

            if (this.operation == OperationEnum.Create)
            {
                this.dgvManifestedCarts.Columns["OutgoingCleanID"].Visible = false;
            }
            else
            {
                this.dgvManifestedCarts.Columns["ID"].Visible = false;
            }

            this.dgvManifestedCarts.Columns["ColorVisual"].Visible = false;
            this.dgvManifestedCarts.Columns["LinenTypeID"].Visible = false;
            this.dgvManifestedCarts.Columns["CustomerDivisionID"].Visible = false;
            this.dgvManifestedCarts.Columns["ManifestNumber"].Visible = false;
            this.dgvManifestedCarts.Columns["EntityState"].Visible = false;
            this.dgvManifestedCarts.Columns["EntityKey"].Visible = false;
            this.dgvManifestedCarts.Columns["Count"].Visible = false;
            this.dgvManifestedCarts.Columns["OutgoingCleanNumber"].Visible = false;
            this.dgvManifestedCarts.Columns["GrossWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["TareWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["NetWeight"].Visible = false;
            this.dgvManifestedCarts.Columns["IsCartManualyEntered"].Visible = false;
            this.dgvManifestedCarts.Columns["MachineReadableCartID"].Visible = false;

            this.dgvManifestedCarts.Columns["CartID"].HeaderText = "Cart ID#";
            this.dgvManifestedCarts.Columns["LinenType"].HeaderText = "Type";
            this.dgvManifestedCarts.Columns["Division"].HeaderText = "Cost Center";
            this.dgvManifestedCarts.Columns["GWt"].HeaderText = "Gross Wt.";
            this.dgvManifestedCarts.Columns["TWt"].HeaderText = "Tare Wt.";
            this.dgvManifestedCarts.Columns["NWt"].HeaderText = "Net Wt.";
            this.dgvManifestedCarts.Columns["Items"].HeaderText = "Items (Wt.)";
            this.dgvManifestedCarts.Columns["ItemsByQty"].HeaderText = "Items (Qty.)";
            this.dgvManifestedCarts.Columns["DateTimeProcessed"].HeaderText = "Processed";
            this.dgvManifestedCarts.Columns["CCTNumber"].HeaderText = "CCT#";
            this.dgvManifestedCarts.Columns["Color"].HeaderText = "Cart Color";
        }

        /// <summary>
        /// Function sets datagridview columns default value type in edit mode.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetColumnDefaultValuesInEditViewMode()
        {
            this.dgvManifestedCarts.Columns["GWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["GWt"].DefaultCellStyle.Format = "#,#";
            this.dgvManifestedCarts.Columns["TWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["TWt"].DefaultCellStyle.Format = "#,#";
            this.dgvManifestedCarts.Columns["NWt"].ValueType = typeof(Int32);
            this.dgvManifestedCarts.Columns["NWt"].DefaultCellStyle.Format = "#,#";

            this.dgvManifestedCarts.Columns["CartID"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["GWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["TWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["NWt"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["Items"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["ItemsByQty"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["CCTNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            this.dgvManifestedCarts.Columns["CartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["GWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["TWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["NWt"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["Items"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["ItemsByQty"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleLeft;
            this.dgvManifestedCarts.Columns["CCTNumber"].HeaderCell.Style.Alignment =
             DataGridViewContentAlignment.MiddleLeft;
        }

        /// <summary>
        /// Function sets datagridview columns display index and read only property in edit mode.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetDisplayIndexAndReadOnlyInEditViewMode()
        {
            this.dgvManifestedCarts.Columns["LinenType"].DisplayIndex = 1;
            this.dgvManifestedCarts.Columns["Plant"].DisplayIndex = 2;
            this.dgvManifestedCarts.Columns["Division"].DisplayIndex = 3;
            this.dgvManifestedCarts.Columns["CCTNumber"].DisplayIndex = 4;
            this.dgvManifestedCarts.Columns["CartID"].DisplayIndex = 5;
            this.dgvManifestedCarts.Columns["Color"].DisplayIndex = 6;
            this.dgvManifestedCarts.Columns["DateTimeProcessed"].DisplayIndex = 7;
            this.dgvManifestedCarts.Columns["Items"].DisplayIndex = 8;
            this.dgvManifestedCarts.Columns["ItemsByQty"].DisplayIndex = 9;
            this.dgvManifestedCarts.Columns["GWt"].DisplayIndex = 10;
            this.dgvManifestedCarts.Columns["TWt"].DisplayIndex = 11;
            this.dgvManifestedCarts.Columns["NWt"].DisplayIndex = 12;

            this.dgvManifestedCarts.Columns["chkChecked"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Division"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["CartID"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Color"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["GWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["TWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["NWt"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Items"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["ItemsByQty"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["DateTimeProcessed"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["CCTNumber"].ReadOnly = true;
            this.dgvManifestedCarts.Columns["Plant"].ReadOnly = true;
        }

        /// <summary>
        /// Function sets datagridview columns width in edit mode.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By : Ravi K        Date : 06th Jan 2014
        /// Mod Reason  : Increased the width of the LinenType coluimn to Display completely
        ///               inspite of double clicking the column border.
        /// </summary>
        private void SetColumnWidthInEditViewMode()
        {
            this.dgvManifestedCarts.Columns["Division"].Width =
                ((this.dgvManifestedCarts.Width * 7) / 100);
            this.dgvManifestedCarts.Columns["LinenType"].Width =
                ((this.dgvManifestedCarts.Width * 4) / 100);   //10  6
            this.dgvManifestedCarts.Columns["Plant"].Width =
               ((this.dgvManifestedCarts.Width * 4) / 100);
            this.dgvManifestedCarts.Columns["CartID"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100);  //7  5
            this.dgvManifestedCarts.Columns["Color"].Width =
             ((this.dgvManifestedCarts.Width * 8) / 100);
            this.dgvManifestedCarts.Columns["GWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100);  //7 5
            this.dgvManifestedCarts.Columns["TWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100);  //7 5
            this.dgvManifestedCarts.Columns["NWt"].Width =
                ((this.dgvManifestedCarts.Width * 5) / 100);  //7 5
            this.dgvManifestedCarts.Columns["Items"].Width =
                ((this.dgvManifestedCarts.Width * 26) / 100);  //12 26
            this.dgvManifestedCarts.Columns["ItemsByQty"].Width =
                ((this.dgvManifestedCarts.Width * 11) / 100);
            this.dgvManifestedCarts.Columns["DateTimeProcessed"].Width =
                ((this.dgvManifestedCarts.Width * 12) / 100);
            this.dgvManifestedCarts.Columns["CCTNumber"].Width =
               ((this.dgvManifestedCarts.Width * 6) / 100);  //8 6
        }

        /// <summary>
        /// Function sets datagridview in edit mode.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGridInEditAndViewMode()
        {
            this.SetColumnVisibilityAndHeaderTextInEditViewMode();
            this.SetColumnDefaultValuesInEditViewMode();
            this.SetDisplayIndexAndReadOnlyInEditViewMode();
            this.SetColumnWidthInEditViewMode();
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>       
        private void SetGrid(DataTable dt)
        {
            this.dgvManifestedCarts.DataSource = dt;

            foreach (DataGridViewRow row in this.dgvManifestedCarts.Rows)
            {
                row.Cells["chkChecked"].Value = true;

                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    if (this.operation == OperationEnum.Create)
                    {
                        row.Cells["CartColor"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                                Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                              Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                        Color foreColor =
                            (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                        row.Cells["CartColor"].Style.ForeColor = foreColor;
                    }
                    else if ((this.operation == OperationEnum.Edit) || (this.operation == OperationEnum.View))
                    {

                        row.Cells["Color"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                                Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                              Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                        Color foreColor =
                            (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                        row.Cells["Color"].Style.ForeColor = foreColor;
                    }
                }

                row.Cells["ItemsByQty"].Style.ForeColor = Color.Blue;

                if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["IsCartManualyEntered"].Value)))
                {
                    if (this.operation == OperationEnum.Create)
                    {
                        if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                        }
                        else
                        {
                            row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                        }
                    }
                    else
                    {
                        if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                        {
                            row.Cells["CartID"].Style.ForeColor = Color.Red;
                        }
                        else
                        {
                            row.Cells["CartID"].Style.ForeColor = Color.Purple;
                        }
                    }
                    /*if (this.operation == OperationEnum.Create)
                    {
                        if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["MachineReadableCartID"].Value)))
                            {
                                row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                            }
                            else
                            {
                                row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["MachineReadableCartID"].Value)))
                            {
                                row.Cells["CartID"].Style.ForeColor = Color.Red;
                            }
                            else
                            {
                                row.Cells["CartID"].Style.ForeColor = Color.Purple;
                            }
                        }
                    }*/
                }
            }

            if (this.operation == OperationEnum.Create)
            {
                this.SetGridInCreateMode();
            }
            else if ((this.operation == OperationEnum.Edit) || (this.operation == OperationEnum.View))
            {
                this.SetGridInEditAndViewMode();
            }
        }

        /// <summary>
        /// Function sets values to the object of manifest entity which is then passed to database.
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By : Ravi K        Date : 03rd May 2013
        /// Mod Reason  : Commented the AMPM related Combo Box text to avid insertion of 
        ///               AM/PM to the Database.
        /// Modified By : Ravi K        Date : 11th Nov 2013
        /// Mod Reason  : Added Field value for Truck number to store in the database.
        /// </summary>
        /// <param name="manifest">Manifest entity object to set values</param>
        /// <returns>Manifest entity object</returns>
        private Entities.Manifest SetValues(Entities.Manifest objManifest)
        {
            if (this.operation == OperationEnum.Create)
            {
                objManifest.ManifestNumber = VC.ToString(BL.Manifest.GetNextManifestNumber());
            }
            else
            {
                objManifest.ManifestNumber = VC.ToString(this.txtManifestNumber.Text.Trim());
            }

            string date = dtpDate.Value.ToShortDateString();

            objManifest.AmPm = string.Empty; //cboDeliveryTimeAmPm.Text.Trim();
            objManifest.DateTime = Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                    cboDeliveryTimeHrs.Text.Trim() + ":" +
                    cboDeliveryTimeMins.Text.Trim());
            objManifest.CustomerID = this.customerID;
            objManifest.WeighMasterID = this.weighmasterID;
            objManifest.DriverID = this.driverID;
            objManifest.DeliveryMethod = this.cboDeliveryMethod.SelectedIndex;
            objManifest.CartsPickedup = VC.ToInt32(this.lblCartsPickedupNumber.Text.Trim());
            objManifest.Notes = this.txtNotes.Text.Trim();

            //for temp. we are storing helper id in local variable
            this.helperID = this.cboHelper.SelectedIndex;

            //Added by Ravi K on 11th Nov 2013 to store the truck Number in the Database
            //Changed the Selected Index to Text as there is chance for change in the Index number in future
            //which results in an exception of Input string not in correct Format, by Ravi K on 28th Nov 2013
            if ((this.cboTruckNumber.SelectedIndex != 0) && (this.cboTruckNumber.Text != "<Other>"))
            {
                objManifest.TruckNumber = VC.ToInt32(this.cboTruckNumber.Text);
            }
            else if (this.cboTruckNumber.Text == "<Other>")
            {
                objManifest.TruckNumber = VC.ToInt32(this.txtTruckDetails.Text.Trim());
            }

            if (this.operation == OperationEnum.Create)
            {
                objManifest.DateTimeCreated = DateTime.Now;
                objManifest.DateCreated = DateTime.Now.Date;
                objManifest.HrsCreated = DateTime.Now.Hour;
                objManifest.MinsCreated = DateTime.Now.Minute;
                //Removed AM PM by Ravi K on 20th May 2013 as the timing was changed to Military Format as
                //per the discussion with Richard and retaining this resulted in discrepancy in the data 
                //Commented by Ravi K on 27th May 2013 to avoid the AMPM field entry a the timings were to be resulted in 
                //Military Format.
                //if (DateTime.Now.Hour >= 12)
                //{
                objManifest.AmPmCreated = "";
                //}
                //else
                //{
                //    objManifest.AmPmCreated = " ";
                //}
            }
            else
            {
                objManifest.DateTimeModified = DateTime.Now;
                objManifest.DateModified = DateTime.Now.Date;
                objManifest.HrsModified = DateTime.Now.Hour;
                objManifest.MinsModified = DateTime.Now.Minute;

                if (DateTime.Now.Hour >= 12)
                {
                    objManifest.AmPmModified = " ";
                }
                else
                {
                    objManifest.AmPmModified = " ";
                }
            }

            return objManifest;
        }

        /// <summary>
        /// Function validates data and saves it into database
        /// Displays appropriate messages as per requirement.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            // Validate data
            if (this.ValidateData())
            {
                // Make save flag true when data is validated to insure the record is saved
                // this flag is then used on Print button to confirm that the record is saved
                this.savedFlag = true;
                this.Cursor = Cursors.WaitCursor;

                if (this.dgvManifestedCarts.Rows.Count > 0)
                {
                    // Check whether the recored is saved in database, if no allow saving 
                    // else display message 
                    if (this.operation == OperationEnum.Create)
                    {
                        if (!this.CheckRecordIsSaved())
                        {
                            DataTable dtSave = this.GetDatatableToPrint();

                            if ((dtSave != null) && dtSave.Rows.Count > 0)
                            {
                                DataRow[] drRooms = dtSave.Select("CustomerDivisionID = 1");
                                DataRow[] drFAndB = dtSave.Select("CustomerDivisionID = 2");
                                DataRow[] drSpa = dtSave.Select("CustomerDivisionID = 3");

                                if (this.checkedCount > 0)
                                {
                                    if (drRooms.Length > 0)
                                    {
                                        // Insert record in manifesthead
                                        Entities.Manifest objManifest = new Entities.Manifest();
                                        objManifest = this.SetValues(objManifest);

                                        this.manifestNumber = VC.ToString(BL.Manifest.ManifestInsert(objManifest));

                                        if (!IsBillable.Checked && !isNonBillable.Checked)
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, false, this.manifestNumber);

                                        }
                                        else
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, true, this.manifestNumber);
                                        }


                                        if ((this.cboHelper.SelectedIndex > 0))
                                        {
                                            BL.Manifest.UpdateHelperIdInManifest(Convert.ToInt32(this.cboHelper.SelectedValue), this.manifestNumber);
                                        }


                                        // Insert record in manifestdetail
                                        Entities.ManifestDetail objManifestDetail = new Entities.ManifestDetail();

                                        foreach (DataRow dtRow in drRooms)
                                        {
                                            // Update manifested flag to true in oc in database table
                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                BL.Manifest.OutgoingCleanManifestFlagUpdate(
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]), true);
                                            }

                                            objManifestDetail.ManifestNumber = this.manifestNumber;

                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                objManifestDetail.HumanReadableCartID = VC.ToInt32(dtRow["HumanReadableCartID"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["GrossWeight"].ToString()))
                                            {
                                                objManifestDetail.GrossWeight = VC.ToDecimal(dtRow["GrossWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["TareWeight"].ToString()))
                                            {
                                                objManifestDetail.TareWeight = VC.ToDecimal(dtRow["TareWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["NetWeight"].ToString()))
                                            {
                                                objManifestDetail.NetWeight = VC.ToDecimal(dtRow["NetWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Items"].ToString()))
                                            {
                                                objManifestDetail.Items = VC.ToString(dtRow["Items"]);

                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = objManifestDetail.Items +
                                                        " " + VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }
                                            else
                                            {
                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Count"].ToString()))
                                            {
                                                objManifestDetail.Count = VC.ToInt32(dtRow["Count"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["OutgoingCleanNumber"].ToString()))
                                            {
                                                objManifestDetail.OutgoingCleanNumber =
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["CustomerDivisionID"].ToString()))
                                            {
                                                objManifestDetail.CustomerDivisionID =
                                                    VC.ToInt32(dtRow["CustomerDivisionID"]);
                                            }

                                            BL.Manifest.ManifestDetailInsert(objManifestDetail);

                                            InsertHangerBars(this.manifestNumber, VC.ToInt32(objManifestDetail.HumanReadableCartID), this.customerID);


                                            // Set values and Insert record into cart location
                                            Entities.CartLocation objCartLocation = new Entities.CartLocation();
                                            objCartLocation.MachineRedableCartID = string.Empty;
                                            objCartLocation.HumanRedableCartID = VC.ToInt32(objManifestDetail.HumanReadableCartID);
                                            objCartLocation.Location = 2;
                                            objCartLocation.CustomerIDTo = this.customerID;
                                            //Convert.ToInt32(this.cboHelper.SelectedValue)
                                            objCartLocation.Date = this.dtpDate.Value;

                                            //Added additional Validation for the Length of the cboDeliveryTimeHrs 
                                            //by Ravi K on 20th Aug 2013 as this was expected to cause 00:00 for Time Stamp
                                            // during Delivery manifest resulting in 00:00 time stamp in Cart Tracking report.

                                            if ((VC.ToInt32(this.cboDeliveryTimeHrs.Text.Trim()) < 10) &&
                                                (this.cboDeliveryTimeHrs.Text.Length != 2))
                                            {
                                                objCartLocation.TimeHrs = "0" + this.cboDeliveryTimeHrs.Text.Trim();
                                            }
                                            else
                                            {
                                                objCartLocation.TimeHrs = this.cboDeliveryTimeHrs.Text.Trim();
                                            }

                                            objCartLocation.TimeMins = this.cboDeliveryTimeMins.Text.Trim();
                                            //Commented by Ravi K o 20th May 2013 for resolving the concern of capturing AM for the AMPM
                                            //Column in the Manifest entries.
                                            objCartLocation.TimeAmPm = "";// this.cboDeliveryTimeAmPm.Text.Trim();
                                            //By Ravi K on 20th Aug 2013, Changed the txtmanifestNumber.
                                            //Text to this.Manifest Number as there was a concern 
                                            //raised by Richard that the Cart History Report Reflected the previous DM number
                                            //for the Cart 2364 wher the actual DM number that need to be reflected is 'DM-123463'
                                            //where as the DM number reflected was 'DM-123462' //this.txtManifestNumber.Text.Trim();
                                            objCartLocation.TransferID = this.manifestNumber;
                                            objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                            objCartLocation.WeighmasterID = this.weighmasterID;
                                            objCartLocation.DriverID = this.driverID;

                                            BL.CartLocation.CartLocationInsert(objCartLocation,
                                                VC.ToString(Classes.Common.SplitString(
                                                VC.ToString(Enums.FixedValuesEnum.OutgoingClean))));


                                            // Update current cart location
                                            Entities.Cart objCart = new Entities.Cart();
                                            BL.Cart.CartCurrentLocationUpdate(VC.ToInt32(dtRow["HumanReadableCartID"]),
                                                2, this.customerID);


                                            //Hanger bar location update




                                        }
                                    }

                                    if (drFAndB.Length > 0)
                                    {
                                        // Insert record in manifesthead
                                        Entities.Manifest objManifest = new Entities.Manifest();
                                        objManifest = this.SetValues(objManifest);

                                        this.manifestNumber = VC.ToString(BL.Manifest.ManifestInsert(objManifest));

                                        if (!IsBillable.Checked && !isNonBillable.Checked)
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, false, this.manifestNumber);

                                        }
                                        else
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, true, this.manifestNumber);
                                        }


                                        if ((this.cboHelper.SelectedIndex > 0))
                                        {
                                            BL.Manifest.UpdateHelperIdInManifest(Convert.ToInt32(this.cboHelper.SelectedValue), this.manifestNumber);
                                        }

                                        // Insert record in manifestdetail
                                        Entities.ManifestDetail objManifestDetail = new Entities.ManifestDetail();

                                        foreach (DataRow dtRow in drFAndB)
                                        {
                                            // Update manifested flag to true in oc in database table
                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                BL.Manifest.OutgoingCleanManifestFlagUpdate(
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]), true);
                                            }

                                            objManifestDetail.ManifestNumber = this.manifestNumber;

                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                objManifestDetail.HumanReadableCartID = VC.ToInt32(dtRow["HumanReadableCartID"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["GrossWeight"].ToString()))
                                            {
                                                objManifestDetail.GrossWeight = VC.ToDecimal(dtRow["GrossWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["TareWeight"].ToString()))
                                            {
                                                objManifestDetail.TareWeight = VC.ToDecimal(dtRow["TareWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["NetWeight"].ToString()))
                                            {
                                                objManifestDetail.NetWeight = VC.ToDecimal(dtRow["NetWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Items"].ToString()))
                                            {
                                                objManifestDetail.Items = VC.ToString(dtRow["Items"]);

                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = objManifestDetail.Items +
                                                        " " + VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }
                                            else
                                            {
                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Count"].ToString()))
                                            {
                                                objManifestDetail.Count = VC.ToInt32(dtRow["Count"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["OutgoingCleanNumber"].ToString()))
                                            {
                                                objManifestDetail.OutgoingCleanNumber =
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["CustomerDivisionID"].ToString()))
                                            {
                                                objManifestDetail.CustomerDivisionID =
                                                    VC.ToInt32(dtRow["CustomerDivisionID"]);
                                            }

                                            BL.Manifest.ManifestDetailInsert(objManifestDetail);

                                            InsertHangerBars(this.manifestNumber, VC.ToInt32(objManifestDetail.HumanReadableCartID), this.customerID);

                                            // Set values and Insert record into cart location
                                            Entities.CartLocation objCartLocation = new Entities.CartLocation();
                                            objCartLocation.MachineRedableCartID = string.Empty;
                                            objCartLocation.HumanRedableCartID = VC.ToInt32(objManifestDetail.HumanReadableCartID);
                                            objCartLocation.Location = 2;
                                            objCartLocation.CustomerIDTo = this.customerID;
                                            objCartLocation.Date = this.dtpDate.Value;

                                            //Added additional Validation for the Length of the cboDeliveryTimeHrs 
                                            //by Ravi K on 20th Aug 2013 as this was expected to cause 00:00 for Time Stamp
                                            // during Delivery manifest resulting in 00:00 time stamp in Cart Tracking report.

                                            if ((VC.ToInt32(this.cboDeliveryTimeHrs.Text.Trim()) < 10) &&
                                                (this.cboDeliveryTimeHrs.Text.Length != 2))
                                            {
                                                objCartLocation.TimeHrs = "0" + this.cboDeliveryTimeHrs.Text.Trim();
                                            }
                                            else
                                            {
                                                objCartLocation.TimeHrs = this.cboDeliveryTimeHrs.Text.Trim();
                                            }

                                            objCartLocation.TimeMins = this.cboDeliveryTimeMins.Text.Trim();
                                            //Commented by Ravi K on 20th May 2013 for resolving the 
                                            //concern of capturing AM for the AMPM
                                            //Column in the Manifest entries.
                                            objCartLocation.TimeAmPm = ""; //this.cboDeliveryTimeAmPm.Text.Trim();
                                            //By Ravi K on 20th Aug 2013, Changed the txtmanifestNumber.Text to this.
                                            //Manifest Number as there was a concern 
                                            //raised by Richard that the Cart History Report Reflected the previous DM number
                                            //for the Cart 2364 wher the actual DM number that need to be reflected is 'DM-123463'
                                            //where as the DM number reflected was 'DM-123462' //this.txtManifestNumber.Text.Trim();
                                            objCartLocation.TransferID = this.manifestNumber;
                                            objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                            objCartLocation.WeighmasterID = this.weighmasterID;
                                            objCartLocation.DriverID = this.driverID;

                                            BL.CartLocation.CartLocationInsert(objCartLocation,
                                                VC.ToString(Classes.Common.SplitString(
                                                VC.ToString(Enums.FixedValuesEnum.OutgoingClean))));

                                            // Update current cart location
                                            Entities.Cart objCart = new Entities.Cart();
                                            BL.Cart.CartCurrentLocationUpdate(VC.ToInt32(dtRow["HumanReadableCartID"]),
                                                2, this.customerID);
                                        }
                                    }

                                    if (drSpa.Length > 0)
                                    {
                                        // Insert record in manifesthead
                                        Entities.Manifest objManifest = new Entities.Manifest();
                                        objManifest = this.SetValues(objManifest);

                                        this.manifestNumber = VC.ToString(BL.Manifest.ManifestInsert(objManifest));

                                        if (!IsBillable.Checked && !isNonBillable.Checked)
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, false, this.manifestNumber);

                                        }
                                        else
                                        {
                                            BL.Manifest.UpdateQuickTurnInManifest(this.isQuickTurn, true, this.manifestNumber);
                                        }

                                        if ((this.cboHelper.SelectedIndex > 0))
                                        {
                                            BL.Manifest.UpdateHelperIdInManifest(Convert.ToInt32(this.cboHelper.SelectedValue), this.manifestNumber);
                                        }


                                        // Insert record in manifestdetail
                                        Entities.ManifestDetail objManifestDetail = new Entities.ManifestDetail();

                                        foreach (DataRow dtRow in drSpa)
                                        {
                                            // Update manifested flag to true in oc in database table
                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                BL.Manifest.OutgoingCleanManifestFlagUpdate(
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]), true);
                                            }

                                            objManifestDetail.ManifestNumber = this.manifestNumber;

                                            if (!string.IsNullOrEmpty(dtRow["HumanReadableCartID"].ToString()))
                                            {
                                                objManifestDetail.HumanReadableCartID = VC.ToInt32(dtRow["HumanReadableCartID"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["GrossWeight"].ToString()))
                                            {
                                                objManifestDetail.GrossWeight = VC.ToDecimal(dtRow["GrossWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["TareWeight"].ToString()))
                                            {
                                                objManifestDetail.TareWeight = VC.ToDecimal(dtRow["TareWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["NetWeight"].ToString()))
                                            {
                                                objManifestDetail.NetWeight = VC.ToDecimal(dtRow["NetWeight"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Items"].ToString()))
                                            {
                                                objManifestDetail.Items = VC.ToString(dtRow["Items"]);

                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = objManifestDetail.Items +
                                                        " " + VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }
                                            else
                                            {
                                                if (!string.IsNullOrEmpty(dtRow["ItemsByQty"].ToString()))
                                                {
                                                    objManifestDetail.Items = VC.ToString(dtRow["ItemsByQty"]);
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["Count"].ToString()))
                                            {
                                                objManifestDetail.Count = VC.ToInt32(dtRow["Count"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["OutgoingCleanNumber"].ToString()))
                                            {
                                                objManifestDetail.OutgoingCleanNumber =
                                                    VC.ToString(dtRow["OutgoingCleanNumber"]);
                                            }

                                            if (!string.IsNullOrEmpty(dtRow["CustomerDivisionID"].ToString()))
                                            {
                                                objManifestDetail.CustomerDivisionID =
                                                    VC.ToInt32(dtRow["CustomerDivisionID"]);
                                            }

                                            BL.Manifest.ManifestDetailInsert(objManifestDetail);

                                            InsertHangerBars(this.manifestNumber, VC.ToInt32(objManifestDetail.HumanReadableCartID), this.customerID);

                                            // Set values and Insert record into cart location
                                            Entities.CartLocation objCartLocation = new Entities.CartLocation();
                                            objCartLocation.MachineRedableCartID = string.Empty;
                                            objCartLocation.HumanRedableCartID = VC.ToInt32(objManifestDetail.HumanReadableCartID);
                                            objCartLocation.Location = 2;
                                            objCartLocation.CustomerIDTo = this.customerID;
                                            objCartLocation.Date = this.dtpDate.Value;

                                            //Added additional Validation for the Length of the cboDeliveryTimeHrs 
                                            //by Ravi K on 20th Aug 2013 as this was expected to cause 00:00 for Time Stamp
                                            // during Delivery manifest resulting in 00:00 time stamp in Cart Tracking report.

                                            if ((VC.ToInt32(this.cboDeliveryTimeHrs.Text.Trim()) < 10) &&
                                                (this.cboDeliveryTimeHrs.Text.Length != 2))
                                            {
                                                objCartLocation.TimeHrs = "0" + this.cboDeliveryTimeHrs.Text.Trim();
                                            }
                                            else
                                            {
                                                objCartLocation.TimeHrs = this.cboDeliveryTimeHrs.Text.Trim();
                                            }

                                            objCartLocation.TimeMins = this.cboDeliveryTimeMins.Text.Trim();
                                            //Commented by Ravi K o 20th May 2013 for resolving the concern 
                                            //of capturing AM for the AMPM
                                            //Column in the Manifest entries.
                                            objCartLocation.TimeAmPm = "";// this.cboDeliveryTimeAmPm.Text.Trim();
                                            //By Ravi K on 20th Aug 2013, Changed the txtmanifestNumber.Text 
                                            //to this.Manifest Number as there was a concern 
                                            //raised by Richard that the Cart History Report 
                                            //Reflected the previous DM number
                                            //for the Cart 2364 wher the actual DM number that 
                                            //need to be reflected is 'DM-123463'
                                            //where as the DM number reflected was 'DM-123462' 
                                            //this.txtManifestNumber.Text.Trim();
                                            objCartLocation.TransferID = this.manifestNumber;
                                            objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                                            objCartLocation.WeighmasterID = this.weighmasterID;
                                            objCartLocation.DriverID = this.driverID;

                                            BL.CartLocation.CartLocationInsert(objCartLocation,
                                                VC.ToString(Classes.Common.SplitString(
                                                VC.ToString(Enums.FixedValuesEnum.OutgoingClean))));

                                            // Update current cart location
                                            Entities.Cart objCart = new Entities.Cart();
                                            BL.Cart.CartCurrentLocationUpdate(VC.ToInt32(dtRow["HumanReadableCartID"]),
                                                2, this.customerID);
                                        }
                                    }

                                    this.drResult = System.Windows.Forms.DialogResult.OK;
                                    this.id = this.manifestNumber;

                                    this.btnPrint.Enabled = true;
                                    this.btnOK.Enabled = false;

                                    return;
                                }
                            }
                            else
                            {
                                Common.ShowMessage("Please select carts to be manifested.");
                                return;
                            }
                        }
                        else
                        {
                            Common.ShowMessage("Manifest has been already saved.");
                            return;
                        }
                    }
                    else
                    {
                        // Update record in manifesthead
                        Entities.Manifest objManifest = new Entities.Manifest();
                        objManifest = this.SetValues(objManifest);

                        this.manifestNumber = VC.ToString(BL.Manifest.ManifestUpdate(objManifest));

                        this.drResult = System.Windows.Forms.DialogResult.OK;
                        this.id = this.manifestNumber;

                        this.btnPrint.Enabled = true;
                        this.btnOK.Enabled = false;
                    }
                }
                else
                {
                    Common.ShowMessage("Please select carts to be manifested.");
                    return;
                }
            }
        }


        private void InsertHangerBars(string manifestNumber, int cartId, int custId)
        {
            try
            {

                InsertHangerLocation(manifestNumber, cartId, custId);
            }

            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void InsertHangerLocation(string manifestNumber, int cartId, int custId)
        {
            try
            {
                DataTable dtHangerData = GetAllHangerBarForManifestNumber(manifestNumber, cartId);
                string hangerBarcode = string.Empty;
                int hangerWeight = 0;
                int location = 2;
                DateTime date = dtpDate.Value;
                string timeHrs = cboDeliveryTimeHrs.Text.Trim();
                string timeMins = string.IsNullOrEmpty(cboDeliveryTimeMins.Text) ? "00" : cboDeliveryTimeMins.Text.Trim();
                string transferId = manifestNumber.Trim();
                int userId = TenderCareInformationSystemForm.UserID;
                int weighmasterId = VC.ToInt32(cboWeighMaster.SelectedValue);
                int driverId = VC.ToInt32(cboDriver.SelectedValue);

                foreach (DataRow dr in dtHangerData.Rows)
                {

                    hangerBarcode = dr["HangerBarcode"].ToString();
                    hangerWeight = Convert.ToInt32(dr["Weight"].ToString());
                    HangerLocationInsert(hangerBarcode, "", Convert.ToInt32(cartId), location, custId, date, timeHrs, timeMins, "",
    transferId, userId, weighmasterId, driverId);

                }


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static DataTable GetAllHangerBarForManifestNumber(string manifestNumber, int cartId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllHangerBarForManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        private void HangerLocationInsert(string hangerBarcode, string machineRedableCartID, int cartId, int location, int custId,
           DateTime date, string timeHrs, string timeMins, string timeAmPm, string transferID, int userID, int weighmasterID, int driverID)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try
            {
                using (SqlCommand cmd = new SqlCommand("HangerLocationInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = machineRedableCartID;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = location;
                    cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = 0;
                    cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = date;
                    cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = Convert.ToInt32(timeHrs);
                    cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = timeMins;
                    cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = timeAmPm;
                    cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = "Outgoin Clean";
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


        /// <summary>
        /// Function calculates cart summary when Cell Content Click event occurs.
        /// Created By  : Suvarna S.    Date : 21-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CalculateSummaryOfCartsOnCellContentClick()
        {
            // Get count of empty carts, loaded carts and then total carts
            this.emptyCarts = 0;
            this.loadedCarts = 0;
            this.checkedCount = 0;
            this.totalNetWt = 0;

            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
            {
                string strCheckboxValue = dgvRow.Cells["chkChecked"].Value.ToString();

                if (strCheckboxValue == "True")
                {
                    string strTemp = dgvRow.Cells["Items"].Value.ToString();

                    if (dgvRow.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                    {
                        this.emptyCarts = this.emptyCarts + 1;
                    }
                    else
                    {
                        this.loadedCarts = this.loadedCarts + 1;
                    }

                    this.totalNetWt = this.totalNetWt +
                        Convert.ToDouble(dgvRow.Cells["NetWeight"].Value);
                }
            }

            // Set counts to labels
            this.lblTotalLoadedNumber.Text = VC.ToString(this.loadedCarts);
            this.lblEmptyNumber.Text = VC.ToString(this.emptyCarts);
            this.lblTotalNumber.Text = VC.ToString(this.loadedCarts + this.emptyCarts);
            this.lblTotalNetWtNumber.Text = string.Format("{0:0,0}", Convert.ToInt32(this.totalNetWt));
        }

        /// <summary>
        /// Function validates data and saves it into database
        /// Displays appropriate messages as per requirement
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="sender">Datagridview</param>
        /// <param name="columnIndex">Column Index to identity which column in clicked</param>
        /// <param name="rowIndex">Row Index to identify which row is clicked</param>
        private void OnDgvManifestedCartsCellContentClick(object sender, int columnIndex, int rowIndex)
        {
            if (columnIndex == 0)
            {
                if (this.operation == OperationEnum.Create)
                {
                    if ((bool)((DataGridView)sender)[columnIndex, rowIndex].Value)
                    {
                        this.dgvManifestedCarts.Rows[rowIndex].Cells["Checked"].Value = true;
                        this.dtOC.Rows[rowIndex]["Checked"] = true;
                    }
                    else
                    {
                        this.dgvManifestedCarts.Rows[rowIndex].Cells["Checked"].Value = false;
                        this.dtOC.Rows[rowIndex]["Checked"] = false;
                    }
                }

                // Commit changes to datagridview
                DataGridViewCheckBoxCell chkBox =
                    (DataGridViewCheckBoxCell)this.dgvManifestedCarts.CurrentCell;
                DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
                this.dgvManifestedCarts.CommitEdit(context);

                // Calculate summary
                this.CalculateSummaryOfCartsOnCellContentClick();
            }
        }

        /// <summary>
        /// Function checks whether the record is saved into database        
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckRecordIsSaved()
        {
            return BL.Manifest.CheckManifestNumberExists(this.txtManifestNumber.Text.Trim());
        }

        /// <summary>
        /// Function filters datatable and creates final datatable for printing
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetDatatableToPrint()
        {
            DataTable dtPrint = new DataTable();

            if (dtOC.Rows.Count > 0)
            {
                this.emptyCarts = 0;
                this.loadedCarts = 0;
                this.checkedCount = 0;

                dtPrint = this.dtOC.Copy();
                DataView dvFiler = dtPrint.DefaultView;

                if (this.operation == OperationEnum.Create)
                {
                    dvFiler.RowFilter = "Checked = True";
                }

                dtPrint = dvFiler.ToTable();

                this.checkedCount = dtPrint.Rows.Count;

                foreach (DataRow dtRow in dtPrint.Rows)
                {
                    if (dtRow["Items"].ToString() == ">>>Empty Cart<<<")
                    {
                        this.emptyCarts = this.emptyCarts + 1;
                    }
                    else
                    {
                        this.loadedCarts = this.loadedCarts + 1;
                    }
                }

                this.lblTotalLoadedNumber.Text = VC.ToString(this.loadedCarts);
                this.lblEmptyNumber.Text = VC.ToString(this.emptyCarts);
                this.lblTotalNumber.Text = VC.ToString(this.checkedCount);
            }

            return dtPrint;
        }

        /// <summary>
        /// Function validates form input
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateDate()
        {
            bool validFlag = true;

            DateTime dtServerDate = BL.Manifest.GetServerDate();

            DateTime dtFDate = dtServerDate.Date.AddDays(-1);

            if ((this.dtpDate.Value.Date != dtFDate.Date)
                && (this.dtpDate.Value.Date != dtServerDate.Date))
            {
                this.drResult = MessageBox.Show("                      " +
                    "Date is not today nor yesterday. Are you sure you want to continue?"
                    , "", MessageBoxButtons.OKCancel);

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Manifest
                        , this.txtManifestNumber.Text.Trim(), ""
                        , "Manifest Number - " + this.txtManifestNumber.Text.Trim()
                        , "Date - " + this.dtpDate.Value
                        , "Customer - " + this.cboCustomer.SelectedValue
                        , "Delivery Time - " + this.cboDeliveryTimeHrs.Text.Trim() + ":"
                        + this.cboDeliveryTimeMins.Text.Trim() + " "
                        + this.cboDeliveryTimeAmPm.Text.Trim()
                        , "Weighmaster - " + this.cboWeighMaster.SelectedValue
                        , "Driver - " + this.cboDriver.SelectedValue
                        , "Delivery Method - " + this.cboDeliveryMethod.Text.Trim()
                        , "Carts Picked Up - " + this.lblCartsPickedupNumber.Text.Trim()
                        , string.Empty, string.Empty
                        , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                        , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
                }
                else
                {
                    this.dtpDate.Select();
                    validFlag = false;
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form input
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateData()
        {
            bool validFlag = true;

            if ((this.operation != OperationEnum.View)) //&& (!this.printClickFlag))
            {
                if (validFlag)
                {
                    if (this.customerID <= 0)
                    {
                        Common.ShowMessage("Please select customer");
                        this.cboCustomer.Select();
                        validFlag = false;
                    }
                }

                if (validFlag)
                {
                    if (this.weighmasterID <= 0)
                    {
                        Common.ShowMessage("Please select weigh master");
                        this.cboWeighMaster.Select();
                        validFlag = false;
                    }
                }

                if (validFlag)
                {
                    if (this.driverID <= 0)
                    {
                        if (!((this.cboDeliveryMethod.SelectedIndex == 1)
                            || (this.cboDeliveryMethod.SelectedIndex == 2)
                            || (this.cboDeliveryMethod.SelectedIndex == 3)))
                        {
                            Common.ShowMessage("Please select driver");
                            this.cboDriver.Select();
                            validFlag = false;
                        }
                    }
                }
                //Added by Ravi K on 31st Oct 2013 to validate the 
                //trucknumber selection.
                if (validFlag)
                {
                    //if (string.IsNullOrEmpty(this.truckDetail))
                    //{
                    if (!(this.cboTruckNumber.SelectedIndex > 0))
                    {
                        Common.ShowMessage("Please select or Enter Truck Number");
                        this.cboTruckNumber.Select();
                        validFlag = false;
                    }
                    else if (string.IsNullOrEmpty(cboTruckNumber.GetItemText(this.cboTruckNumber.SelectedItem)))
                    {
                        Common.ShowMessage("Please select or Enter Truck Number");
                        this.cboTruckNumber.Select();
                        validFlag = false;
                    }
                    //}
                }

                //Added by Umesh on 27/04/2024 for selecting plant filter
                if (validFlag)
                {
                    if (this.chkPlant2.Checked == false && this.chkPlant3.Checked == false)
                    {
                        Common.ShowMessage("Please select Plant filter");
                        this.grbPlantFilter.Select();
                        validFlag = false;
                    }
                }


            }

            return validFlag;
        }

        /// <summary>
        /// Function sets time combobox text
        /// Created By  : Suvarna S.    Date : 05-Sept-2011
        /// Modified By : Ravi K        Date : 04th Jan 2013
        /// Mod Reason  : Passing the PickupCurrentHour Calculated
        ///               value to the cboDelivertTimeHrs.
        /// </summary>
        /// <param name="arrayValues">string array to assign values to dropdowns</param>
        private void SetComboIndex(string[] arrayValues)
        {
            this.cboDeliveryTimeHrs.Text = arrayValues[0];
            //PickupCurrentHour(DateTime.Now.ToString() + DateTime.Now.AddHours(2).
            //ToString("HH:mm"));//arrayValues[0];
            this.cboDeliveryTimeMins.Text = arrayValues[1];
            this.cboDeliveryTimeAmPm.Text = arrayValues[2];
        }

        /// <summary>
        /// Function gets customer pickup and delivery times assigns values to dropdowns.
        /// Created By  : Suvarna S.    Date : 05-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void AssignValuesToDropdowns()
        {
            DataTable dtPickupDetails =
                        BL.CustomerPickupDelivery.CustomerPickupDeliverySelectForSingleCustomer(
                        this.customerID);

            if (dtPickupDetails.Rows.Count > 0)
            {
                this.rdoPickupTime1.Checked = true;

                switch (dtPickupDetails.Rows.Count)
                {
                    case 1:
                        this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[0]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[0]["DeliveryTimeAmPm"];
                        this.rdoPickupTime2.Text = "1:00 AM";
                        this.rdoPickupTime3.Text = "1:00 AM";
                        this.rdoPickupTime2.Visible = false;
                        this.rdoPickupTime3.Visible = false;
                        break;

                    case 2:
                        this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[0]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[0]["DeliveryTimeAmPm"];
                        this.rdoPickupTime2.Text = dtPickupDetails.Rows[1]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[1]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[1]["DeliveryTimeAmPm"];
                        this.rdoPickupTime3.Text = "1:00 AM";
                        this.rdoPickupTime3.Visible = false;
                        break;

                    case 3:
                        this.rdoPickupTime1.Text = dtPickupDetails.Rows[0]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[0]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[0]["DeliveryTimeAmPm"];
                        this.rdoPickupTime2.Text = dtPickupDetails.Rows[1]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[1]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[1]["DeliveryTimeAmPm"];
                        this.rdoPickupTime3.Text = dtPickupDetails.Rows[2]["DeliveryTimeHrs"]
                        + ":" + dtPickupDetails.Rows[2]["DeliveryTimeMins"]
                        + " " + dtPickupDetails.Rows[2]["DeliveryTimeAmPm"];
                        break;

                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Created By: Ravi K      Date: 13th Dec 2012
        /// Remarks: Function converts Selected hours from AM/PM format to 24 hr format
        ///          during passing delivery time parameter to DM Report for displaying in 24 hr Format
        /// </summary>
        /// <param name="ConvertedHours"></param>
        /// <returns></returns>
        private string ConvertHours(string ConvertedHours)
        {
            DateTime convertedTime;
            convertedTime = Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                    cboDeliveryTimeHrs.Text.Trim() + ":" +
                    cboDeliveryTimeMins.Text.Trim() + this.cboDeliveryTimeAmPm.Text.Trim());
            ConvertedHours = convertedTime.ToString("H:mm");
            return ConvertedHours;
        }

        /// <summary>
        /// Created By: Ravi K  Date: 4th Jan 2013
        /// Remarks: To Pickup the Time in Hrs and pass the Hrs to the Hours Combo on the Screen. 
        ///          To Implement the functionality of addign 2 hrs ahead of the current time 
        ///          to delivery time.
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string PickupCurrentHour(string time)
        {
            string convertedHour = DateTime.Now.AddHours(2).ToString("HH:mm");
            string[] timeSplit = convertedHour.Split(':');
            time = timeSplit[0];
            return time;
        }

        /// <summary>
        /// Created By: Ravi k      Date: 07th Jan 2013
        /// Remarks: Added the function to Calculate the Time difference for the selected Delivery Time
        /// to implement the constraint of disabling the user from processing if the Selected Delivery Time is > 6 
        /// 
        /// </summary>
        /// <returns></returns>
        private bool captureTimeDifference()
        {
            bool timeByHrs = false;
            //Convert.ToDateTime(dtpDate.Text.Trim() + " " + cboDeliveryTimeHrs.Text.Trim() 
            //+ ":" + cboDeliveryTimeMins.Text.Trim());
            DateTime selectedDeliveryDatetime = Convert.ToDateTime(this.dtpDate.Text + " "
                + cboDeliveryTimeHrs.Text.Trim() + ":" + cboDeliveryTimeMins.Text.Trim());
            //Convert.ToDateTime(cboDeliveryTimeHrs.Text.Trim() + ":" + cboDeliveryTimeMins.Text.Trim());
            DateTime CurrentDateTime = Convert.ToDateTime(DateTime.Now.ToString());

            TimeSpan span = selectedDeliveryDatetime - CurrentDateTime;
            int TimeDiffinHrs = Convert.ToInt32(span.Hours);

            if ((Convert.ToInt32(TimeDiffinHrs) >= 6) || (Convert.ToInt32(TimeDiffinHrs) <= -4))
            {

                timeByHrs = true;
            }
            else
            {
                timeByHrs = false;
            }
            return timeByHrs;
        }
        #endregion Functions

        #region Print Functions

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By : Ravi K        Date : 13th Dec 2012
        /// Mod Reason  : converted Time in 12 hrs format to 24 hr format 
        ///               to display military Time format for the Timing 
        ///               displayed in the Report.
        /// Modified By : Ravi K        Date : 1st Feb 2013
        /// Mod Reason  : Added functionality to display the Driver Name 
        ///               and Weight Master Name in the Format of 
        ///               FirstName + First Letter of Last Name 
        ///               in the Report.
        /// Modified By : Ravi K        Date : 8th Feb 2013
        /// Mod Reason  : Added an If condition for passing the Bill to 
        ///               Different Name to the DM Report.
        /// Modified By : Ravi K        Date : 21st Feb 2013
        /// Mod Reason  : Added an If condition for passing the DriverName and Weigh Master
        ///               when there is an extra space in the First Name and Lastname
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(string manifestNumber
            , int loadedCount, int emptyCount, int divisionCount, int bagsCount)
        {
            LogSaveDMData(this.txtCustomerAltName.Text, this.cboCustomer.Text, manifestNumber, VC.ToString(this.dtpDate.Value), VC.ToString(this.operation));
            // Set report parameters
            List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            if (!string.IsNullOrEmpty(this.customerName))
            {
                    objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "CustomerName", this.customerName));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CustomerName", " "));
            }

            if (!string.IsNullOrEmpty(this.txtManifestNumber.Text.Trim()))
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DeliveryNumber", manifestNumber));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DeliveryNumber", " "));
            }

            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
               "DeliveryDate", VC.ToString(this.dtpDate.Value)));

            //converted Time in 12 hrs format to 24 hr format by Ravi on 13th Dec 2012 to display 
            //military Time format for the Timing displayed in the Report.
            //Removed the Conversion for Time to military format as it reflected and invalid 
            //string format execption during Report Generation.
            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "DeliveryTime", cboDeliveryTimeHrs.Text.Trim() + ":" +
                    cboDeliveryTimeMins.Text.Trim()));
            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "EmptyCarts", emptyCount.ToString()));
            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "LoadedCarts", loadedCount.ToString()));
            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CartsCount", this.CartsCount.ToString()));
            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "BagCount", bagsCount.ToString()));

            if (!string.IsNullOrEmpty(this.cboDriver.Text.Trim()))
            {
                string[] SplitDriverName = this.cboDriver.Text.Trim().Split(' ');

                if (SplitDriverName.Length == 1)
                {
                    this.DriverName = SplitDriverName[0];
                }
                else
                {
                    if (!string.IsNullOrEmpty(SplitDriverName[1]))
                    {
                        this.DriverName = SplitDriverName[0] + " " + SplitDriverName[1].Substring(0, 1) + ".";
                    }
                    else
                    {
                        this.DriverName = SplitDriverName[0] + " " + SplitDriverName[2].Substring(0, 1) + ".";
                    }
                }
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "DriverName", this.DriverName.Trim()));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DriverName", " "));
            }

            if (!string.IsNullOrEmpty(this.cboWeighMaster.Text.Trim()))
            {
                string[] SplitWeighmasterName = this.cboWeighMaster.Text.Trim().Split(' ');

                if (SplitWeighmasterName.Length == 1)
                {
                    this.WeighmasterName = SplitWeighmasterName[0];
                }
                else
                {
                    if (!string.IsNullOrEmpty(SplitWeighmasterName[1]))
                    {
                        this.WeighmasterName = SplitWeighmasterName[0] + " " + SplitWeighmasterName[1].Substring(0, 1) + ".";
                    }
                    else
                    {
                        this.WeighmasterName = SplitWeighmasterName[0] + " " + SplitWeighmasterName[2].Substring(0, 1) + ".";
                    }
                }
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "WeighmasterName", this.WeighmasterName.Trim()));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "WeighmasterName", " "));
            }

            //Added by Umesh on 22/07/2023 for adding helper name in DM 

            if (this.cboHelper.SelectedIndex != 0)
            {

                string[] SplitHelperName = this.cboHelper.Text.Trim().Split(' ');

                if (SplitHelperName.Length == 1)
                {
                    this.HelperName = SplitHelperName[0];
                }
                else
                {
                    if (!string.IsNullOrEmpty(SplitHelperName[1]))
                    {
                        this.HelperName = SplitHelperName[0] + " " + SplitHelperName[1].Substring(0, 1) + ".";
                    }
                    else
                    {
                        this.HelperName = SplitHelperName[0] + " " + SplitHelperName[2].Substring(0, 1) + ".";
                    }
                }
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "HelperName", this.HelperName.Trim()));


            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "HelperName", " "));
            }

            objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "DivisionCount", divisionCount.ToString()));

            if (this.lblVoidDMMessage.Visible)
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "IsVoid", "This is a void DM"));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "IsVoid", " "));
            }

            if ((this.cboTruckNumber.Visible) && (this.cboTruckNumber.Text != "Others"))
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "TruckNumber", this.cboTruckNumber.Text));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TruckNumber", this.txtTruckDetails.Text.Trim()));
            }
            if (this.IsBillable.Checked)
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "isBillable", "Quick-turn (Billable)"));
            }
            else if (this.isNonBillable.Checked)
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "isBillable", "Quick-turn (Non-Billable)"));
            }
            else
            {
                objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                        "isBillable", " "));
            }
            
            // Return report parametes list
            return objReportParameterList;
        }

        private void LogSaveDMData(string txtCustomerAltName, string cboCustomer, string manifestNumber, string DeliveryDate, string operation)
        {
            try
            {
                int UserId = TenderCareInformationSystemForm.UserID;
                string UserName = TenderCareInformationSystemForm.UserName;
                string data = "Username-" + UserName + " UserId-" + UserId + " saved manifest number " + manifestNumber + " on " + DeliveryDate + " where txtCustomerAltName=" + txtCustomerAltName + " and cboCustomer=" + cboCustomer + " and this.customerName=" + this.customerName;
                string Qry = String.Format("insert into EventLog values('{0}','{1}','{2}','{3}','{4}','{5}','{6}',{7},'{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}')"
                    , "LogSaveDMData", operation, "", UserId, DateTime.Now, DateTime.Now, DateTime.Now, 0, data.Replace("'", "''"), manifestNumber, txtCustomerAltName, cboCustomer.Replace("'", "''"),this.customerName.Replace("'", "''"), UserId, UserName, "", "", "", "", "", "", "", "", "", "", "", "", "", "");
                Common.Inline_ExecuteNonQry(Qry);
            }
            catch(Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        /// <summary>
        /// Function returns outgoing clean ids listed in the datagridview
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetOutgoingCleanIDs()
        {
            string ids = string.Empty;

            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
            {
                bool nowChecked = (bool)(dgvRow.Cells["chkChecked"].Value);

                if (nowChecked)
                {
                    if (string.IsNullOrEmpty(ids))
                    {
                        ids = VC.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value);
                    }
                    else
                    {
                        ids = ids + "," + VC.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value);
                    }
                }
            }

            return ids;
        }

        /// <summary>
        /// Function returns outgoing clean ids listed in the datagridview
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetDivs(DataTable dtDivs)
        {
            string ids = string.Empty;

            foreach (DataRow dtRow in dtDivs.Rows)
            {
                if (string.IsNullOrEmpty(ids))
                {
                    ids = VC.ToString(dtRow["CustomerDivisionID"]);
                }
                else
                {
                    ids = ids + "','" + VC.ToString(dtRow["CustomerDivisionID"]);
                }
            }

            return ids;
        }

        /// <summary>
        /// Function returns dataset for new format of DM
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="outGoingCleanIDs">For passing to query</param>
        /// <returns>DataTable</returns>
        private DataTable GetReportDataSetForNewDM(string outGoingCleanIDs)
        {
            // Generate datatable for Linen items and its abbreviation            
            DataTable dtDMViewSelect =
                BL.Manifest.RptDMReportOutgoingCleanLinenItemsWithNameSelect(outGoingCleanIDs);



            int rowIndex = 0;
            foreach (DataRow dtRow in dtDMViewSelect.Rows)
            {
                rowIndex++;

                if (string.IsNullOrEmpty(dtRow["CustomerDivisionID"].ToString()))
                {
                    dtRow["CustomerDivisionID"] = dtDMViewSelect.Rows[rowIndex - 2]["CustomerDivisionID"];
                    dtRow["Division"] = dtDMViewSelect.Rows[rowIndex - 2]["Division"];
                    dtDMViewSelect.AcceptChanges();
                }
            }

            // Return dataset            
            return dtDMViewSelect;
        }

        /// <summary>
        /// Function returns dataset for new format of DM
        /// Created By  : Suvarna S.    Date : 04-October-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataSet</returns>
        private DataTable GetReportDataSetForNewDMQuantity(string outGoingCleanIDs)
        {
            // Generate datatable for Linen items and its abbreviation            
            DataTable dtDMViewSelect =
                BL.Manifest.RptDMReportOutgoingCleanLinenItemsWithNameSelectQuantity(outGoingCleanIDs);

            int rowIndex = 0;
            foreach (DataRow dtRow in dtDMViewSelect.Rows)
            {
                rowIndex++;

                if (string.IsNullOrEmpty(dtRow["CustomerDivisionID"].ToString()))
                {
                    dtRow["CustomerDivisionID"] = dtDMViewSelect.Rows[rowIndex - 2]["CustomerDivisionID"];
                    dtRow["Division"] = dtDMViewSelect.Rows[rowIndex - 2]["Division"];
                    dtDMViewSelect.AcceptChanges();
                }
            }

            // Return dataset            
            return dtDMViewSelect;
        }

        /// <summary>
        /// Generate different dataset based on linen item categories to provide them to report.
        /// Created By  : Suvarna S.    Date : 04-October-2011
        /// Modified By : Ravi k.       Date : 20th Dec 2012
        /// Modified By : Ravi k.       Date : 25th Dec 2012
        /// Mod Reason  : Added the function to call creating a PDF file and enable auto emailing functionality  
        /// Modified By : Ravi k.       Date : 05th Feb 2013
        /// Mod Reason  : Commented the Functionality and the Filter for Combined DM's as it reflected in 
        ///               printing multiple divisions to a single DM.
        /// Modified By : Ravi k.       Date : 09th Feb 2013
        /// Mod Reason  : Added an if condition to check the availability of the 
        ///               Bill To Different Name for a selected DM.
        /// Modified By : Ravi k.       Date : 15th Feb 2013
        /// Mod Reason  : Added a parameter for Capturing Operation Mode to send to the EmailLog.
        /// Modified By : Ravi k.       Date : 18th Feb 2013
        /// Mod Reason  : Added an if Condition to capture the DM number of the Current DM 
        /// if it different from the DM fetched from the Database for generating the DM.
        /// Modified By : Ravi k.       Date : 18th Apr 2013
        /// Mod Reason  : Added the variables and and formatting functionalities for 
        ///               dispalying the Title for the Report viewer for each division while 
        ///               generating DM. The title is supposed to be in the Format of the Email 
        ///               subject Line.
        /// Modified By : Ravi k.       Date : 1st Jul 2013
        /// Mod Reason  : Added Try Catch Block as per the errorlog identified for the screen shot
        ///               emailed with the error while processing the cart during creating manifest
        ///               thru the Clean Shipping Form.
        /// </summary>
        /// <param name="suppressAllWtInfoOnDMReprort">For performing further actions</param>
        /// <param name="dtReportData">For performing further actions</param>
        /// <param name="dtItemSummary">For performing further actions</param>
        private void ProcessReports(bool suppressAllWtInfoOnDMReprort, DataTable dtReportData, DataTable dtItemSummary)
        {


            if (dtReportData.Rows.Count > 0)
            {
                string manifestNumber = this.txtManifestNumber.Text;
                string HumanReadableCartId = string.Empty;
                string outgoingCleanNumber = string.Empty;
                foreach (DataRow dr in dtReportData.Rows)
                {
                    HumanReadableCartId = dr["HumanReadableCartID"].ToString();
                    outgoingCleanNumber = dr["OutgoingCleanNumber"].ToString();
                    string HBNumber = BL.Manifest.GetHangerBarFromOutgoingCleanNumber(outgoingCleanNumber);


                }
            }

            //var distinctRows = dtReportData.AsEnumerable().Distinct(DataRowComparer.Default);

            // Creating a DataView from the DataTable


            if ((dtReportData != null) && (dtReportData.Rows.Count > 0))
            {
                DataView dvFilter = dtReportData.DefaultView;
                //dvFilter.RowFilter = "PrintOnSeparatePage = 0";
                DataTable dtCombined = dvFilter.ToTable();

                string combinedDivs = this.GetDivs(dtCombined);

                //if (!string.IsNullOrEmpty(combinedDivs))
                //{
                //    DataView dvFilterItems = dtItemSummary.DefaultView;
                //    dvFilterItems.RowFilter = "CustomerDivisionID IN ('" + combinedDivs + "')";
                //    DataTable dtItems = dvFilterItems.ToTable();
                //}

                DataView dvDivsNotIn = dtReportData.DefaultView;
                //dvDivsNotIn.RowFilter = "CustomerDivisionID NOT IN ('" + combinedDivs + "')";
                DataTable dtDivsNotIn = dvDivsNotIn.ToTable();

                DataView dvRoomFilter = dtDivsNotIn.DefaultView;
                dvRoomFilter.RowFilter = "CustomerDivisionID = 1";
                DataTable dtRooms = dvRoomFilter.ToTable();

                DataView dvRoomFilterItems = dtItemSummary.DefaultView;
                dvRoomFilterItems.RowFilter = "CustomerDivisionID = 1";
                DataTable dtRoomsItems = dvRoomFilterItems.ToTable();

                DataView dvFAndBFilter = dtDivsNotIn.DefaultView;
                dvFAndBFilter.RowFilter = "CustomerDivisionID = 2";
                DataTable dtFAndB = dvFAndBFilter.ToTable();

                DataView dvFAndBFilterItems = dtItemSummary.DefaultView;
                dvFAndBFilterItems.RowFilter = "CustomerDivisionID = 2";
                DataTable dtFAndBItems = dvFAndBFilterItems.ToTable();

                DataView dvSpaFilter = dtDivsNotIn.DefaultView;
                dvSpaFilter.RowFilter = "CustomerDivisionID = 3";
                DataTable dtSpa = dvSpaFilter.ToTable();

                DataView dvSpaFilterItems = dtItemSummary.DefaultView;
                dvSpaFilterItems.RowFilter = "CustomerDivisionID = 3";
                DataTable dtSpaItems = dvSpaFilterItems.ToTable();

                #region Commented

                ////if (dtCombined.Rows.Count > 0)
                ////{
                ////    ReportViewerForm objReportViewerForm3 = new ReportViewerForm(1);
                ////    objReportViewerForm3.DMNumber = BL.Manifest.ManifestDetailSelectMaxForOutgoingCleanNumber(
                ////        VC.ToString(dtCombined.Rows[0]["OutgoingCleanNumber"]));

                ////    if (suppressAllWtInfoOnDMReprort)
                ////    {
                ////        objReportViewerForm3.ReportName = Enums.ReportNameEnum.DMNewQuantity;
                ////    }
                ////    else
                ////    {
                ////        objReportViewerForm3.ReportName = Enums.ReportNameEnum.DMNew;
                ////    }

                ////    // Add datatables in dataset
                ////    DataSet dsReportData = new DataSet();
                ////    dsReportData.Tables.Add(dtCombined);
                ////    dsReportData.Tables.Add(dtItemSummary);

                ////    DataView view = new DataView(dtCombined);
                ////    DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                ////    int divisionCount = distinctValues.Rows.Count;

                ////    int emptyCount = 0;
                ////    int loadedCount = 0;

                ////    DataView dvFilterForCount = dtCombined.DefaultView;
                ////    DataTable dtUniqueCarts = dvFilterForCount.ToTable(true, "HumanReadableCartID");

                ////    if (this.operation != OperationEnum.Create)
                ////    {
                ////        foreach (DataRow dtRow in dtUniqueCarts.Rows)
                ////        {
                ////            int cartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);

                ////            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
                ////            {
                ////                if ((dgvRow.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                ////                    && (Convert.ToInt32(dgvRow.Cells["CartID"].Value.ToString()) == cartID))
                ////                {
                ////                    emptyCount = emptyCount + 1;
                ////                }
                ////                else if ((dgvRow.Cells["Items"].Value.ToString() != ">>>Empty Cart<<<")
                ////                    && (Convert.ToInt32(dgvRow.Cells["CartID"].Value.ToString()) == cartID))
                ////                {
                ////                    loadedCount = loadedCount + 1;
                ////                }
                ////            }
                ////        }
                ////    }
                ////    else
                ////    {
                ////        foreach (DataRow dtRow in dtUniqueCarts.Rows)
                ////        {
                ////            int cartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);

                ////            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
                ////            {
                ////                if ((dgvRow.Cells["Items"].Value.ToString() == ">>>Empty Cart<<<")
                ////                    && (Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value.ToString()) == cartID))
                ////                {
                ////                    emptyCount = emptyCount + 1;
                ////                }
                ////                else if ((dgvRow.Cells["Items"].Value.ToString() != ">>>Empty Cart<<<")
                ////                    && (Convert.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value.ToString()) == cartID))
                ////                {
                ////                    loadedCount = loadedCount + 1;
                ////                }
                ////            }
                ////        }
                ////    }

                ////    DataTable dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.
                ////       CustomerDifferentBillToInfoSelect(this.customerID,
                ////       Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]));

                ////    if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
                ////    {
                ////        if (!string.IsNullOrEmpty(Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"])))
                ////        {
                ////            foreach (DataRow dtRow in dsReportData.Tables[0].Rows)
                ////            {
                ////                dtRow["Division"] = dtDiffBillToInfo.Rows[0]["BillToName"];
                ////            }
                ////        }
                ////    }

                ////    objReportViewerForm3.DsReportData = dsReportData;
                ////    objReportViewerForm3.CustomerName = this.customerName;
                ////    objReportViewerForm3.CustomerID = this.customerID;
                ////    objReportViewerForm3.DivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                ////    objReportViewerForm3.WeighmasterID = this.weighmasterID;
                ////    objReportViewerForm3.DriverID = this.driverID;
                ////    objReportViewerForm3.LoadedCarts = loadedCount;
                ////    objReportViewerForm3.EmptyCarts = emptyCount;

                ////    objReportViewerForm3.DeliveryDateTime =
                ////                Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                ////                cboDeliveryTimeHrs.Text.Trim() + ":" +
                ////                cboDeliveryTimeMins.Text.Trim());
                ////    objReportViewerForm3.Hrs = this.cboDeliveryTimeHrs.Text.Trim();
                ////    objReportViewerForm3.Mins = this.cboDeliveryTimeMins.Text.Trim();
                ////    objReportViewerForm3.AmPm = this.cboDeliveryTimeAmPm.Text.Trim();
                ////    objReportViewerForm3.ReportParameters = this.GetReportParameters(
                ////        objReportViewerForm3.DMNumber, loadedCount, emptyCount, divisionCount);
                ////    objReportViewerForm3.Show();

                ////    //Added by Ravi to call the AutoEmail functionality soon after the opening the report viewer form.
                ////    //Commented on 25th Dec 2012 as a change in the functionality was opted by Richard.
                ////    //UnCommented on 28th Dec 2012 as a change in the functionality was opted by Richard.
                ////    objReportViewerForm3.createPDFandSendEmail();
                ////}
                #endregion commented

                try
                {
                    #region roomsDivision
                    if (dtRooms.Rows.Count > 0)
                    {

                        double TotalNetWtForDMFileName = 0;

                        ReportViewerForm objReportViewerForm = new ReportViewerForm(1);
                        objReportViewerForm.DMNumber = BL.Manifest.ManifestDetailSelectMaxForOutgoingCleanNumber(
                            VC.ToString(dtRooms.Rows[0]["OutgoingCleanNumber"]));

                        //Written By Ravi on 18th Feb 2013 as the DM Number Displayed shows the Voided DM number 
                        //in the place of the Actual DM Number
                        if ((objReportViewerForm.DMNumber != this.txtManifestNumber.Text) && (this.lblVoidDMMessage.Visible))
                        {
                            objReportViewerForm.DMNumber = this.txtManifestNumber.Text.Trim();
                        }

                        if (objReportViewerForm.DMNumber != this.txtManifestNumber.Text)
                        {
                            objReportViewerForm.DMNumber = this.txtManifestNumber.Text.Trim();
                        }

                        if (suppressAllWtInfoOnDMReprort)
                        {
                            objReportViewerForm.ReportName = Enums.ReportNameEnum.DMNewQuantity;
                        }
                        else
                        {
                            objReportViewerForm.ReportName = Enums.ReportNameEnum.DMNew;
                        }

                        // Add datatables in dataset
                        DataSet dsReportData = new DataSet();
                        dsReportData.Tables.Add(dtRooms);
                        dsReportData.Tables.Add(dtRoomsItems);

                        DataView view = new DataView(dtRooms);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int emptyCount = 0;
                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        //TotalNetWtForDMFileName = 0;
                        foreach (DataRow dtRow in dtRooms.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if ((dtRow["Name"].ToString() == ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "1"))
                                {
                                    emptyCount = emptyCount + 1;
                                }
                                else if ((dtRow["Name"].ToString() != ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "1"))
                                {

                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);

                            if (dtRow["NetWeight"].ToString() != "")
                            {
                                TotalNetWtForDMFileName = TotalNetWtForDMFileName + Convert.ToDouble(dtRow["NetWeight"]);
                            }

                            //var test = Convert.ToDouble(dtRow["NetWeight"]);
                            //342
                        }

                        DataTable dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.
                           CustomerDifferentBillToInfoSelect(this.customerID,
                           Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]));

                        if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"])))
                            {
                                foreach (DataRow dtRow in dsReportData.Tables[0].Rows)
                                {
                                    dtRow["Division"] = dtDiffBillToInfo.Rows[0]["BillToName"];
                                }
                            }
                        }

                        objReportViewerForm.DsReportData = dsReportData;
                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);
                        this.DeliveryDateTime = Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                            cboDeliveryTimeHrs.Text.Trim() + ":" +
                            cboDeliveryTimeMins.Text.Trim());
                        this.timeHrs = Convert.ToInt32(this.cboDeliveryTimeHrs.Text.Trim());
                        //this.timeMins = Convert.ToInt32(this.cboDeliveryTimeMins.Text.Trim());
                        this.manifestNumber = this.txtManifestNumber.Text.Trim();

                        string timeInHrs = this.timeHrs.ToString();
                        string timeInMins = this.cboDeliveryTimeMins.Text.Trim();




                        if (timeInHrs.Length == 1)
                        {
                            timeInHrs = "0" + this.timeHrs;
                        }

                        if (timeInMins.Length == 1)
                        {
                            timeInMins = "0" + timeInMins;
                        }

                        objReportViewerForm.CustomerName = this.customerName;
                        objReportViewerForm.CustomerID = this.customerID;
                        objReportViewerForm.customerCode = objReportViewerForm.customerCode = BL.Customer.GetCustomerAbbreviation(this.customerID);
                        objReportViewerForm.DivisionID = this.customerDivisionID;//Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        objReportViewerForm.WeighmasterID = this.weighmasterID;
                        objReportViewerForm.DriverID = this.driverID;
                        objReportViewerForm.LoadedCarts = loadedCount;
                        objReportViewerForm.EmptyCarts = emptyCount;
                        objReportViewerForm.Text = this.customerName + " " +
                                        (objReportViewerForm.LoadedCarts + this.emptyCarts) + "-" +
                                        this.DivisionName + " " +
                                        timeInHrs + ":" + timeInMins + " " +
                                        this.DeliveryDateTime.ToString("MM/dd") + " " +
                                        objReportViewerForm.DMNumber;
                        objReportViewerForm.DeliveryDateTime = this.DeliveryDateTime;
                        objReportViewerForm.Hrs = this.cboDeliveryTimeHrs.Text.Trim();
                        objReportViewerForm.Mins = this.cboDeliveryTimeMins.Text.Trim();
                        //objReportViewerForm.AmPm = this.cboDeliveryTimeAmPm.Text.Trim();
                        objReportViewerForm.OperationMode = this.operation.ToString();


                        DataView dataView = new DataView(dtRooms);

                        DataTable distinctTable = dataView.ToTable(true, "HumanReadableCartID");

                        var result = from row in distinctTable.AsEnumerable()
                                     where row.Field<int>("HumanReadableCartID") < 0
                                     select row;

                        //var t = result.Distinct();

                        this.BagsCount = result.Count();

                        loadedCount = loadedCount - this.BagsCount;

                        //objReportViewerForm.DMPartialFileName = loadedCount + " " + this.BagsCount + " " + lblTotalNetWtNumber.Text;

                        objReportViewerForm.DMPartialFileName = loadedCount + " " + this.BagsCount + " " + TotalNetWtForDMFileName;

                        objReportViewerForm.ReportParameters = this.GetReportParameters(
                            objReportViewerForm.DMNumber, loadedCount, emptyCount, divisionCount, this.BagsCount);
                        objReportViewerForm.Show();

                        //Added by Ravi to call the AutoEmail functionality soon after the opening the report viewer form.
                        //Commented on 25th Dec 2012 as a change in the functinality was opted by Richard.
                        //UnCommented on 28th Dec 2012 as a change in the functinality was opted by Richard.
                        objReportViewerForm.createPDFandSendEmail();



                    }
                    #endregion roomsDivision

                    #region FAndBDivision
                    if (dtFAndB.Rows.Count > 0)
                    {
                        double TotalNetWtForDMFileName = 0;
                        ReportViewerForm objReportViewerForm1 = new ReportViewerForm(1);
                        objReportViewerForm1.DMNumber = BL.Manifest.ManifestDetailSelectMaxForOutgoingCleanNumber(
                            VC.ToString(dtFAndB.Rows[0]["OutgoingCleanNumber"]));

                        //Written By Ravi on 18th Feb 2013 as the DM Number Displayed shows the Voided DM number 
                        //in the place of the Actual DM Number
                        if ((objReportViewerForm1.DMNumber != this.txtManifestNumber.Text) && (this.lblVoidDMMessage.Visible))
                        {
                            objReportViewerForm1.DMNumber = this.txtManifestNumber.Text.Trim();
                        }
                        //objReportViewerForm1.DMNumber = this.txtManifestNumber.Text.Trim();

                        if (suppressAllWtInfoOnDMReprort)
                        {
                            objReportViewerForm1.ReportName = Enums.ReportNameEnum.DMNewQuantity;
                        }
                        else
                        {
                            objReportViewerForm1.ReportName = Enums.ReportNameEnum.DMNew;
                        }

                        // Add datatables in dataset
                        DataSet dsReportData = new DataSet();
                        dsReportData.Tables.Add(dtFAndB);
                        dsReportData.Tables.Add(dtFAndBItems);

                        DataView view = new DataView(dtFAndB);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int emptyCount = 0;
                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        foreach (DataRow dtRow in dtFAndB.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if ((dtRow["Name"].ToString() == ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "2"))
                                {
                                    emptyCount = emptyCount + 1;
                                }
                                else if ((dtRow["Name"].ToString() != ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "2"))
                                {
                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);
                            TotalNetWtForDMFileName = TotalNetWtForDMFileName + Convert.ToDouble(dtRow["NetWeight"]);
                        }

                        DataTable dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.
                           CustomerDifferentBillToInfoSelect(this.customerID,
                           Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]));

                        if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"])))
                            {
                                foreach (DataRow dtRow in dsReportData.Tables[0].Rows)
                                {
                                    dtRow["Division"] = dtDiffBillToInfo.Rows[0]["BillToName"];
                                }
                            }
                        }

                        objReportViewerForm1.DsReportData = dsReportData;

                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);
                        this.DeliveryDateTime = Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                            cboDeliveryTimeHrs.Text.Trim() + ":" +
                            cboDeliveryTimeMins.Text.Trim());
                        this.timeHrs = Convert.ToInt32(this.cboDeliveryTimeHrs.Text.Trim());

                        string timeInHrs = this.timeHrs.ToString();
                        string timeInMins = this.cboDeliveryTimeMins.Text.Trim();


                        if (timeInHrs.Length == 1)
                        {
                            timeInHrs = "0" + this.timeHrs;
                        }

                        if (timeInMins.Length == 1)
                        {
                            timeInMins = "0" + timeInMins;
                        }
                        //commented as the variable is declared as int and takes only 1 zero in the place of 2 zeros

                        //this.timeMins = Convert.ToInt32(this.cboDeliveryTimeMins.Text.Trim());
                        //changed by Ravi K on 25th Oct 2013
                        //to Display the ReportViewer title with the corresponding DM Number.
                        this.manifestNumber = objReportViewerForm1.DMNumber;//this.txtManifestNumber.Text.Trim();

                        objReportViewerForm1.CustomerName = this.customerName;
                        objReportViewerForm1.CustomerID = this.customerID;
                        objReportViewerForm1.DivisionID = this.customerDivisionID;
                        //Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        objReportViewerForm1.WeighmasterID = this.weighmasterID;
                        objReportViewerForm1.DriverID = this.driverID;
                        objReportViewerForm1.LoadedCarts = loadedCount;
                        objReportViewerForm1.EmptyCarts = emptyCount;
                        //Assigned the Value captured in DeliveryDateTime to avoid the conversion for the
                        //date time being captured by Ravi K on 25th Oct 2013
                        objReportViewerForm1.DeliveryDateTime = this.DeliveryDateTime;
                        //    Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                        //cboDeliveryTimeHrs.Text.Trim() + ":" +
                        //cboDeliveryTimeMins.Text.Trim());
                        objReportViewerForm1.Hrs = timeInHrs;//this.cboDeliveryTimeHrs.Text.Trim();
                        objReportViewerForm1.Mins = VC.ToString(this.timeMins); //this.cboDeliveryTimeMins.Text.Trim();
                        //objReportViewerForm1.AmPm = this.cboDeliveryTimeAmPm.Text.Trim();
                        objReportViewerForm1.OperationMode = VC.ToString(this.operation);
                        objReportViewerForm1.Text = this.customerName + " " +
                                        (objReportViewerForm1.LoadedCarts + this.emptyCarts) + "-" +
                                        divisionName + " " +
                                        timeInHrs + ":" + timeInMins + " " +
                                        this.DeliveryDateTime.ToString("MM/dd") + " " +
                                        objReportViewerForm1.DMNumber;


                        DataView dataView = new DataView(dtFAndB);

                        DataTable distinctTable = dataView.ToTable(true, "HumanReadableCartID");

                        var result = from row in distinctTable.AsEnumerable()
                                     where row.Field<int>("HumanReadableCartID") < 0
                                     select row;

                        this.BagsCount = result.Count();

                        loadedCount = loadedCount - this.BagsCount;

                        objReportViewerForm1.DMPartialFileName = loadedCount + " " + this.BagsCount + " " + TotalNetWtForDMFileName;

                        objReportViewerForm1.ReportParameters = this.GetReportParameters(
                            objReportViewerForm1.DMNumber, loadedCount, emptyCount, divisionCount, this.BagsCount);
                        objReportViewerForm1.Show();

                        //Added by Ravi to call the AutoEmail functionality soon after the opening the report viewer form.
                        //Commented on 25th Dec 2012 as a change in the functinality was opted by Richard.
                        //UnCommented on 28th Dec 2012 as a change in the functinality was opted by Richard.
                        objReportViewerForm1.createPDFandSendEmail();
                    }
                    #endregion FAndBDivision

                    #region SpaDivision
                    if (dtSpa.Rows.Count > 0)
                    {
                        double TotalNetWtForDMFileName = 0;

                        ReportViewerForm objReportViewerForm2 = new ReportViewerForm(1);
                        objReportViewerForm2.DMNumber = BL.Manifest.ManifestDetailSelectMaxForOutgoingCleanNumber(
                            VC.ToString(dtSpa.Rows[0]["OutgoingCleanNumber"]));

                        //Written By Ravi on 18th Feb 2013 as the DM Number Displayed shows the Voided DM number 
                        //in the place of the Actual DM Number
                        if ((objReportViewerForm2.DMNumber != this.txtManifestNumber.Text) && (this.lblVoidDMMessage.Visible))
                        {
                            objReportViewerForm2.DMNumber = this.txtManifestNumber.Text.Trim();
                        }

                        if (suppressAllWtInfoOnDMReprort)
                        {
                            objReportViewerForm2.ReportName = Enums.ReportNameEnum.DMNewQuantity;
                        }
                        else
                        {
                            objReportViewerForm2.ReportName = Enums.ReportNameEnum.DMNew;
                        }

                        // Add datatables in dataset
                        DataSet dsReportData = new DataSet();
                        dsReportData.Tables.Add(dtSpa);
                        dsReportData.Tables.Add(dtSpaItems);

                        DataView view = new DataView(dtSpa);
                        DataTable distinctValues = view.ToTable(true, "CustomerDivisionID");
                        int divisionCount = distinctValues.Rows.Count;

                        int emptyCount = 0;
                        int loadedCount = 0;

                        int preserverdCartID = 0;

                        foreach (DataRow dtRow in dtSpa.Rows)
                        {
                            if (preserverdCartID != Convert.ToInt32(dtRow["HumanReadableCartID"]))
                            {
                                if ((dtRow["Name"].ToString() == ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "3"))
                                {
                                    emptyCount = emptyCount + 1;
                                }
                                else if ((dtRow["Name"].ToString() != ">>>Empty Cart<<<")
                                    && (dtRow["CustomerDivisionID"].ToString() == "3"))
                                {
                                    loadedCount = loadedCount + 1;
                                }
                            }
                            preserverdCartID = Convert.ToInt32(dtRow["HumanReadableCartID"]);

                            //TotalNetWtForDMFileName = TotalNetWtForDMFileName + Convert.ToDouble(dtRow["NetWeight"]);
                            double netWeight = 0.0;
                            if (dtRow["NetWeight"] != DBNull.Value)
                            {
                                netWeight = Convert.ToDouble(dtRow["NetWeight"]);
                            }
                            TotalNetWtForDMFileName += netWeight;

                        }

                        DataTable dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.
                            CustomerDifferentBillToInfoSelect(this.customerID,
                            Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]));

                        if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
                        {
                            if (!string.IsNullOrEmpty(Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"])))
                            {
                                foreach (DataRow dtRow in dsReportData.Tables[0].Rows)
                                {
                                    dtRow["Division"] = dtDiffBillToInfo.Rows[0]["BillToName"];
                                    //this.customerName = dtDiffBillToInfo.Rows[0]["BillToName"].ToString ().Trim();
                                }
                            }
                        }

                        objReportViewerForm2.DsReportData = dsReportData;
                        //Added by Ravi to pickup the Bill to Different Name 
                        //in case of availability for the specified division on 09h Feb 2013
                        if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
                        {
                            if (!string.IsNullOrEmpty(dtDiffBillToInfo.Rows[0]["BillToName"].ToString()))
                            {
                                objReportViewerForm2.CustomerName = VC.ToString(dtDiffBillToInfo.Rows[0]["BillToName"]);
                            }
                        }
                        else
                        {
                            objReportViewerForm2.CustomerName = this.customerName;
                        }

                        //Added By RaviK on 18th Apr 2013 to Get the Division Name on the Basis of the Division ID
                        //and Change the Title of the ReportViewer correlative to the Email subject Line
                        this.customerDivisionID = Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        this.DivisionName = BL.CustomerDivision.GetCustomerDivision(this.customerDivisionID);
                        this.DeliveryDateTime = Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                            cboDeliveryTimeHrs.Text.Trim() + ":" +
                            cboDeliveryTimeMins.Text.Trim());
                        this.timeHrs = Convert.ToInt32(this.cboDeliveryTimeHrs.Text.Trim());
                        //this.timeMins = Convert.ToInt32(this.cboDeliveryTimeMins.Text.Trim());
                        this.manifestNumber = this.txtManifestNumber.Text.Trim();
                        string timeInHrs = this.timeHrs.ToString();
                        string timeInMins = this.cboDeliveryTimeMins.Text.Trim();


                        if (timeInHrs.Length == 1)
                        {
                            timeInHrs = "0" + this.timeHrs;
                        }

                        if (timeInMins.Length == 1)
                        {
                            timeInMins = "0" + timeInMins;
                        }

                        objReportViewerForm2.CustomerID = this.customerID;
                        objReportViewerForm2.DivisionID = this.customerDivisionID;
                        //Convert.ToInt32(distinctValues.Rows[0]["CustomerDivisionID"]);
                        objReportViewerForm2.WeighmasterID = this.weighmasterID;
                        objReportViewerForm2.DriverID = this.driverID;
                        objReportViewerForm2.LoadedCarts = loadedCount;
                        objReportViewerForm2.EmptyCarts = emptyCount;
                        objReportViewerForm2.DeliveryDateTime =
                            Convert.ToDateTime(dtpDate.Value.ToShortDateString() + " " +
                        cboDeliveryTimeHrs.Text.Trim() + ":" +
                        cboDeliveryTimeMins.Text.Trim());
                        objReportViewerForm2.Hrs = this.cboDeliveryTimeHrs.Text.Trim();
                        objReportViewerForm2.Mins = this.cboDeliveryTimeMins.Text.Trim();
                        //objReportViewerForm2.AmPm = this.cboDeliveryTimeAmPm.Text.Trim();
                        objReportViewerForm2.OperationMode = this.operation.ToString();
                        objReportViewerForm2.Text = this.customerName + " " +
                                        (objReportViewerForm2.LoadedCarts + this.emptyCarts) + "-" +
                                        this.DivisionName + " " +
                                        timeInHrs + ":" + timeInMins + " " +
                                        this.DeliveryDateTime.ToString("MM/dd") + " " +
                                        objReportViewerForm2.DMNumber;


                        DataView dataView = new DataView(dtSpa);

                        DataTable distinctTable = dataView.ToTable(true, "HumanReadableCartID");

                        var result = from row in distinctTable.AsEnumerable()
                                     where row.Field<int>("HumanReadableCartID") < 0
                                     select row;

                        this.BagsCount = result.Count();

                        loadedCount = loadedCount - this.BagsCount;

                        objReportViewerForm2.DMPartialFileName = loadedCount + " " + this.BagsCount + " " + TotalNetWtForDMFileName;


                        objReportViewerForm2.ReportParameters = this.GetReportParameters(
                            objReportViewerForm2.DMNumber, loadedCount, emptyCount, divisionCount, this.BagsCount);
                        objReportViewerForm2.Show();
                        //Added by Ravi to call the AutoEmail functionality soon after the opening the report viewer form.
                        //Commented on 25th Dec 2012 as a change in the functinality was opted by Richard.
                        //UnCommented on 28th Dec 2012 as a change in the functinality was opted by Richard.
                        objReportViewerForm2.createPDFandSendEmail();
                    }
                    #endregion SpaDivision




                }
                catch (Exception ex)
                {
                    Classes.Common.DisplayError(ex);
                    Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                    SelectEmailIDsForm objSendMail = new SelectEmailIDsForm();
                    objSendMail.SendWarningMail();
                }
            }
        }



        //public async Task<string> CallAPIWithData()
        //{
        //    try
        //    {

        //        var RequestObj = new APICallModel
        //       {
        //           work_order_number = this.work_order_number,
        //           work_order_type = this.work_order_type,
        //           requested_timestamp = this.requested_timestamp,
        //           due_timestamp = this.due_timestamp,
        //           address1 = this.address1,
        //           city = this.city,
        //           state = this.state,
        //           zip_code = this.zip_code,
        //           county = this.county,
        //           name = this.name,
        //           phone = this.phone,
        //           alt_phone = this.alt_phone,
        //           description = this.description,
        //           hazards = this.hazards,
        //           delivery_barcodes = this.delivery_barcodes,
        //           pickup_barcodes = this.pickup_barcodes
        //       };

        //        //await Classes.APIIntegration.PostURI(RequestObj);


        //        string response = string.Empty;


        //        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

        //        using (var client = new HttpClient())
        //        {

        //            string output = JsonConvert.SerializeObject(RequestObj);
        //            var content = new StringContent(output, Encoding.UTF8, "application/json");
        //            client.BaseAddress = new Uri("https://techdispatch-staging.kutirmobility.com/");


        //            var byteArray = Encoding.ASCII.GetBytes("admin@clariontech.example.com:clariontech");

        //            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

        //            client.DefaultRequestHeaders.Accept.Add(
        //               new MediaTypeWithQualityHeaderValue("application/json"));

        //            try
        //            {
        //                HttpResponseMessage result = await client.PostAsync("api/public/import_work_order", content);

        //                if (result.IsSuccessStatusCode)
        //                {
        //                    response = result.StatusCode.ToString();
        //                }
        //            }
        //            catch (Exception ex)
        //            {

        //                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //            }

        //            return "Async task completed.";

        //        }
        //    }
        //    catch (Exception)
        //    {

        //        Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
        //    }
        //}

        /// <summary>
        /// Function get the data from tables for API fields.
        /// Created By  : Umesh W.    Date : 22-06-2023
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetDataForAPICall(string manifestNumber)
        {


            this.work_order_number = this.txtManifestNumber.Text.Trim();
            this.work_order_type = "STOP";
            this.requested_timestamp = Classes.Common.ToUniversalIso8601(this.DeliveryDateTime);
            this.due_timestamp = "";
            this.county = "";
            this.name = this.customerName;
            this.description = "";
            this.hazards = "";
            this.delivery_barcodes = null;
            this.pickup_barcodes = null;

            try
            {
                DataTable dt = new DataTable();
                dt = BL.Manifest.GetManifestDetailsForAPICall(manifestNumber);

                if (dt.Rows.Count > 0)
                {
                    this.address1 = dt.Rows[0]["address1"].ToString();
                    this.city = dt.Rows[0]["city"].ToString();
                    this.state = dt.Rows[0]["state"].ToString();
                    this.zip_code = dt.Rows[0]["zip_code"].ToString();
                    this.phone = dt.Rows[0]["phone"].ToString();
                    this.alt_phone = dt.Rows[0]["alt_phone"].ToString();
                }

                //CreateRequestDataString();
                //CallAPIWithRequestedData();




            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }



        /// <summary>
        /// Function opens report viewer form and passes report dataset and report parameters to it.
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void DisplayReportViewer()
        {
            string outGoingCleanIDs = string.Empty;
            outGoingCleanIDs = this.GetOutgoingCleanIDs();

            bool suppressAllWtInfoOnDMReprort =
                BL.Customer.doesSuppressAllWtInfoOnDMReprort(this.customerID);

            DataTable dtReportData = new DataTable();
            DataTable dtItemSummary = new DataTable();

            if (suppressAllWtInfoOnDMReprort)
            {
                dtReportData = this.GetReportDataSetForNewDMQuantity(outGoingCleanIDs);
                DataView dvFilter = dtReportData.DefaultView;
                dvFilter.RowFilter = "Name = '>>>Empty Cart<<<' OR LinenItemID <> 0";
                dtReportData = dvFilter.ToTable();

                dtReportData.Columns.Add("DiscardDescription");
                dtReportData.Columns.Add("DiscardType");

                if ((dtReportData != null) && (dtReportData.Rows.Count > 0))
                {
                    foreach (DataRow dRow in dtReportData.Rows)
                    {
                        string discardItemDescription = Convert.ToString(BL.OutgoingClean.GetDiscardItemDescription(Convert.ToString(dRow["Id"])));

                        dRow["DiscardDescription"] = discardItemDescription;

                        string discardType = Classes.Common.GetDIscardTypeFromPhysicalCountEntryMode(Convert.ToInt32(dRow["PhysicalCountEntryMode"].ToString()));

                        dRow["DiscardType"] = discardType;
                    }
                }

                dtItemSummary = BL.Manifest.RptDMReportItemSummaryQuantitySelect(outGoingCleanIDs);
                this.ProcessReports(suppressAllWtInfoOnDMReprort, dtReportData, dtItemSummary);
            }
            else
            {
                dtReportData = this.GetReportDataSetForNewDM(outGoingCleanIDs);
                //dtReportData.Columns.Add("ColorVisual",typeof(string));
                string colorvisual = string.Empty;

                dtReportData.Columns.Add("DiscardDescription");
                dtReportData.Columns.Add("DiscardType");
                dtReportData.Columns.Add("HangerBarDetails");

                foreach (DataRow dtRow in dtReportData.Rows)
                {
                    string color = dtRow["Color"].ToString();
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

                    string discardItemDescription = Convert.ToString(BL.OutgoingClean.GetDiscardItemDescription(Convert.ToString(dtRow["Id"])));

                    dtRow["DiscardDescription"] = discardItemDescription;

                    string discardType = Classes.Common.GetDIscardTypeFromPhysicalCountEntryMode(Convert.ToInt32(dtRow["PhysicalCountEntryMode"].ToString()));

                    dtRow["DiscardType"] = discardType;

                    string HBDetailsLine = BL.Manifest.GetHangerBarDetailsFromOutgoingCleanNumber(Convert.ToString(dtRow["OutgoingCleanNumber"]));

                    dtRow["HangerBarDetails"] = HBDetailsLine;
                }

                dtItemSummary = BL.Manifest.RptDMReportItemSummarySelect(outGoingCleanIDs);

                for (int index = 0; index <= dtReportData.Rows.Count - 1; index++)
                {
                    DataRow row = dtReportData.Rows[index];

                    if (Convert.ToString(row["Name"]) == "      Combined Net Wt.")
                    {
                        if (Convert.ToInt32(dtReportData.Rows[index - 1]["BillingMethod"]) == 1)
                        {
                            dtReportData.Rows.Remove(row);
                        }
                    }
                }

                this.ProcessReports(suppressAllWtInfoOnDMReprort, dtReportData, dtItemSummary);
            }



            //commented by Umesh on 02/07/2023 for testing it properly
            APITestForm obj = new APITestForm(this.txtManifestNumber.Text.Trim(), Classes.Common.ToUniversalIso8601(this.DeliveryDateTime), this.customerName);
            obj.ShowDialog();

            //var SqNum = Task.Run<int>(async () => await CallAPIWithData(2));

            //string result = CallAPIWithData().Result;

            //var tasks = CallAPIWithData();
            //var result = tasks.Result;
            //CallAPIWithData().GetAwaiter().GetResult();
            //Task task = Task.Run(async () => await CallAPIWithData()); 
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

        /// <summary>
        /// Function gets final datatable for printing and calls report view 
        /// and sends datatables and parameters to it
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnPrintClick()
        {
            if (this.ValidateData())
            {
                if (this.dgvManifestedCarts.Rows.Count > 0)
                {

                    // Check record is saved,
                    // if yes then allow to print else ask user to save it before printing
                    if (this.CheckRecordIsSaved())
                    {
                        if (checkedCount > 0)
                        {
                            if (this.dtOC.Rows.Count > 0)
                            {
                                this.DisplayReportViewer();
                            }
                        }
                        else
                        {
                            Common.ShowMessage("Please select carts to be manifested.");
                            return;
                        }
                    }
                    else
                    {
                        Common.ShowMessage("Please save the manifest before printing.");
                        return;
                    }
                }
                else
                {
                    Common.ShowMessage("Please select carts to be manifested.");
                    return;
                }
            }
        }

        /// <summary>
        /// Function will call out going clean information display form
        /// Created By  : Suvarna S.    Date : 05-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallOutgoingCleanDisplayForm()
        {
            int cartID = 0;

            if (this.operation == OperationEnum.Create)
            {
                cartID = VC.ToInt32(
                    this.dgvManifestedCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value);
            }
            else
            {
                cartID = VC.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CartID"].Value);
            }

            //if (cartID != -1)
            {
                DataRow[] dtRow = dtOC.Select("HumanReadableCartID = " + cartID + " and OutgoingCleanNumber = '" + this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value + "'");

                if (dtRow != null)
                {
                    if (this.operation == OperationEnum.Create)
                    {
                        OutgoingCleanDisplayForm objOutgoingCleanDisplayForm =
                            new OutgoingCleanDisplayForm(this.customerID
                            , VC.ToInt32(
                                this.dgvManifestedCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value)
                            , VC.ToString(
                            this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value)
                            , VC.ToInt32(dtRow[0]["CustomerDivisionID"]), this.Text, true
                            , Convert.ToInt32(this.cboWeighMaster.SelectedValue));
                        objOutgoingCleanDisplayForm.ShowDialog();
                    }
                    else
                    {
                        OutgoingCleanDisplayForm objOutgoingCleanDisplayForm = new OutgoingCleanDisplayForm(
                              this.customerID
                            , VC.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CartID"].Value)
                            , VC.ToString(
                            this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value)
                            , VC.ToInt32(dtRow[0]["CustomerDivisionID"]), this.Text, false
                            , Convert.ToInt32(this.cboWeighMaster.SelectedValue));
                        objOutgoingCleanDisplayForm.ShowDialog();
                    }
                }
            }
        }

        /// <summary>
        /// Function makes entry in error log if user tries to perform manifest with invalid pu date and time
        /// when the gross wt is greater that tare wt.
        /// Created By  : Suvarna S.    Date : 21-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertErrorlog()
        {
            Entities.ErrorLog objErrorLog = new Entities.ErrorLog();
            objErrorLog.Date = DateTime.Now;
            objErrorLog.Message = this.txtManifestNumber.Text.Trim() +
                " - DM entry with invalid date and time";
            objErrorLog.StackTrace = string.Empty;
            objErrorLog.InnerException = string.Empty;
            objErrorLog.MachineName = string.Empty;
            objErrorLog.MachineIPAddress = string.Empty;

            BL.ErrorLog.ErrorLogInsert(objErrorLog);
        }

        /// <summary>
        /// Function will validate DM time for -2 hrs and +8 hrs,
        /// Created By  : Suvarna S.    Date : 18-Jan-2012
        /// Modified By : Ravi K        Date : 13th May 2013
        /// Mod Reason  : Implemented functionality to allow the user to change
        ///               the default delivery datetime only when the usertype is Owner/Supervisor
        /// </summary>
        private bool ValidateDMTime()
        {
            bool validateFlag = true;

            if (this.operation == OperationEnum.Create)
            {
                if (!string.IsNullOrEmpty(this.cboDeliveryTimeHrs.Text.Trim()))
                {
                    DateTime dtForHrsBefore = DateTime.Now.AddHours(-2);
                    DateTime dtForHrsLater = DateTime.Now.AddHours(8);

                    string dtBefore = dtForHrsBefore.ToString("MM/dd/yyyy H:mm");
                    string dtAfter = dtForHrsLater.ToString("MM/dd/yyyy H:mm");

                    string dtPickupTime = Convert.ToDateTime(this.dtpDate.Text + " " + this.cboDeliveryTimeHrs.Text.Trim() + ":" +
                               this.cboDeliveryTimeMins.Text.Trim()).ToString("MM/dd/yyyy H:mm");

                    if (!((Convert.ToDateTime(dtBefore) <= Convert.ToDateTime(dtPickupTime))
                       && (Convert.ToDateTime(dtPickupTime) <= Convert.ToDateTime(dtAfter))))
                    {

                        int userID = TenderCareInformationSystemForm.UserID;
                        string userType = string.Empty;

                        List<Entities.User> objUser = new List<Entities.User>();
                        objUser = BL.User.UserSelect(1);

                        if (objUser != null)
                        {
                            foreach (User activeUser in objUser)
                            {
                                if (userID == activeUser.ID)
                                {
                                    if (!((activeUser.UserType == Convert.ToInt32(UserTypeEnum.Owner))
                                        || (activeUser.UserType == Convert.ToInt32(UserTypeEnum.Supervisor))))
                                    {
                                        ActivateReportsForm objMessageForm =
                                                            new ActivateReportsForm(Enums.OperationEnum.Continue, 420, 158, 100, 75
                                                                , 170, 95, "Continue", "Cancel", 380, 67
                                                                , "The Delivery Time selected is not within the next 4 hours! \n"
                                                                , Enums.MessageFormEnum.ManifestDeliveryDateTimeInvalid
                                                                , 0, 0, 55, 25);
                                        objMessageForm.TopMost = true;
                                        objMessageForm.ShowDialog();
                                        this.drResult = objMessageForm.DrResult;

                                        if (this.drResult == DialogResult.Cancel)
                                        {
                                            ActivateReportsForm objRightNonViolationMessageForm =
                                                            new ActivateReportsForm(Enums.OperationEnum.Continue, 380, 178, 160, 95
                                                                , 160, 95, "Continue", "Cancel", 340, 67
                                                                , "In order to continue with the selected date time,\n" +
                                                                "You must Log In using Owner-Level access credentials."
                                                                , Enums.MessageFormEnum.ManifestDeliveryDateTimeInvalid
                                                                , 55, 25, 55, 25);
                                            objRightNonViolationMessageForm.TopMost = true;
                                            objRightNonViolationMessageForm.ShowDialog();
                                            SetTimeComboAndRadioButtons();
                                            this.dtpDate.Text = DateTime.Now.ToShortDateString();
                                            validateFlag = false;
                                        }

                                    }
                                    else
                                    {
                                        ActivateReportsForm objMessageForm =
                                                             new ActivateReportsForm(Enums.OperationEnum.Continue, 420, 158, 140, 95
                                                                 , 210, 95, "Continue", "Cancel", 380, 67
                                                                 , "The Delivery Time selected is not within the next 4 hours! \n"
                                                                 , Enums.MessageFormEnum.ManifestDeliveryDateTimeInvalid
                                                                 , 65, 25, 55, 25);
                                        objMessageForm.TopMost = true;
                                        objMessageForm.ShowDialog();
                                        this.drResult = objMessageForm.DrResult;

                                        if (this.drResult == DialogResult.OK)
                                        {
                                            LoginForm frmLogin = new LoginForm();
                                            frmLogin.TransactionType = TransactionTypeEnum.Manifest;
                                            frmLogin.ShowDialog();

                                            if (frmLogin.ValidatedForIL)
                                            {
                                                frmLogin.Close();
                                            }
                                            else
                                            {
                                                frmLogin.Close();
                                                ActivateReportsForm objMessageRestrictedAccessForm =
                                                             new ActivateReportsForm(Enums.OperationEnum.Continue, 430, 158, 140, 95
                                                                 , 190, 85, "Continue", "Cancel", 390, 57
                                                                 , "The Delivery Time selected is not within the next 4 hours! \n"
                                                                 , Enums.MessageFormEnum.ManifestDeliveryDateTimeInvalid
                                                                 , 0, 0, 55, 25);
                                                objMessageRestrictedAccessForm.TopMost = true;
                                                objMessageRestrictedAccessForm.ShowDialog();
                                                SetTimeComboAndRadioButtons();
                                                this.dtpDate.Text = DateTime.Now.ToShortDateString();
                                                ;
                                                return false;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        #region commented
                        //Commented by Ravi K on 13th may 2013 for implementing new functionality as per the skype conv. on 13th May 2013
                        //this.drResult = MessageBox.Show("Are you confirmed about the manifest time?", "", MessageBoxButtons.YesNo);

                        //if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                        //{
                        //    validateFlag = true;

                        //    this.InsertErrorlog();
                        //}
                        //else
                        //{
                        //    validateFlag = false;
                        //}
                        #endregion commented
                    }
                }
                else
                {
                    validateFlag = false;
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function will make the DM void. ie. All effects of void DM 
        /// Created By  : Suvarna S.    Date : 18-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnVoidDM(string FullName)
        {
            BL.Manifest.ManifestUpdateIsVoidFlag(this.id, true);

            //BL.CartLocation.GetCartLocationByManifestNumber(this.id);
            string CartId = string.Empty;
            string Division = string.Empty;
            string LogHdrStr = string.Empty;
            string LogDtlStr = string.Empty;
            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
            {
                // Update manifested flag to false in oc in database table
                if (!string.IsNullOrEmpty(dgvRow.Cells["OutgoingCleanNumber"].Value.ToString()))
                {
                    BL.Manifest.OutgoingCleanManifestFlagUpdate(
                        VC.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value), false);
                }
                if (!string.IsNullOrEmpty(dgvRow.Cells["CartID"].Value.ToString()))
                {
                    CartId = dgvRow.Cells["CartID"].Value.ToString();
                }

                if (!string.IsNullOrEmpty(dgvRow.Cells["Division"].Value.ToString()))
                {
                    Division = dgvRow.Cells["Division"].Value.ToString();
                }
                LogDtlStr += Division + " - #" + CartId + Environment.NewLine;
            }

            LogHdrStr = DateTime.Now.ToString("dd/MM/yyyy hh.mm.ss tt") + " Username - " + TenderCareInformationSystemForm.UserName + " Full name - " + FullName + " voided " + this.txtManifestNumber.Text;
            CreateLogTxtFileForVoidDM(LogHdrStr, LogDtlStr);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.ManifestVoid
                , VC.ToString(this.txtManifestNumber.Text.Trim()), ""
                , "Manifest Number - " + this.txtManifestNumber.Text.Trim()
                , "UserID - " + TenderCareInformationSystemForm.UserID
                , string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);



            this.lblVoidDMMessage.Visible = true;
        }

        /// <summary>
        /// Function email ids for to field
        /// Created By  : Suvarna S.    Date : 19-March-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetToEmailIDs()
        {
            string emailIDs = string.Empty;

            DataTable dtEmailIDs =
                BL.EmailLog.EmailLogSelectSingleManifest(
                this.txtManifestNumber.Text.Trim());

            this.receipientEmailIDs = new string[dtEmailIDs.Rows.Count];

            int i = 0;

            if ((dtEmailIDs != null) && (dtEmailIDs.Rows.Count > 0))
            {
                foreach (DataRow dgvRow in dtEmailIDs.Rows)
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(dgvRow["ReceipientEmail"])))
                    {
                        if (string.IsNullOrEmpty(emailIDs))
                        {
                            emailIDs = Convert.ToString(dgvRow["ReceipientEmail"]);

                            this.receipientEmailIDs[i] = Convert.ToString(dgvRow["ReceipientEmail"]);
                        }
                        else
                        {
                            emailIDs = emailIDs + "," +
                                Convert.ToString(dgvRow["ReceipientEmail"]);

                            this.receipientEmailIDs[i] = Convert.ToString(dgvRow["ReceipientEmail"]);
                        }

                        i++;
                    }
                }
            }

            return emailIDs;
        }

        /// <summary>
        /// Function email ids for cc field
        /// Created By  : Suvarna S.    Date : 19-March-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetCCEmailIDs()
        {
            string ccEmailIDs = string.Empty;

            string ccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
            string ccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
            string ccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
            string ccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
            string ccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);

            // Append all CC email ids in one string with comma seperated
            if (!string.IsNullOrEmpty(ccEmailID1))
            {
                ccEmailIDs = ccEmailID1;
            }

            if (!string.IsNullOrEmpty(ccEmailID2))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID2;
                }
                else
                {
                    ccEmailIDs = ccEmailID2;
                }
            }

            if (!string.IsNullOrEmpty(ccEmailID3))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID3;
                }
                else
                {
                    ccEmailIDs = ccEmailID3;
                }
            }

            if (!string.IsNullOrEmpty(ccEmailID4))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID4;
                }
                else
                {
                    ccEmailIDs = ccEmailID4;
                }
            }

            if (!string.IsNullOrEmpty(ccEmailID5))
            {
                if (!string.IsNullOrEmpty(ccEmailIDs))
                {
                    ccEmailIDs = ccEmailIDs + "," + ccEmailID5;
                }
                else
                {
                    ccEmailIDs = ccEmailID5;
                }
            }

            return ccEmailIDs;
        }

        /// <summary>
        /// Function email ids for bcc field
        /// Created By  : Suvarna S.    Date : 19-March-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>string</returns>
        private string GetBCCEmailIDs()
        {
            string bccEmailIDs = string.Empty;

            string bccEmailID1 = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.BccRecipient1), false);
            string bccEmailID2 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.BccRecipient2), false);
            string bccEmailID3 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.BccRecipient3), false);
            string bccEmailID4 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.BccRecipient4), false);
            string bccEmailID5 = BL.SystemSettings.SystemSettingsSelectValue(
               Convert.ToString(Enums.SystemSettingsEnum.BccRecipient5), false);

            // Append all CC email ids in one string with comma seperated
            if (!string.IsNullOrEmpty(bccEmailID1))
            {
                bccEmailIDs = bccEmailID1;
            }

            if (!string.IsNullOrEmpty(bccEmailID2))
            {
                if (!string.IsNullOrEmpty(bccEmailIDs))
                {
                    bccEmailIDs = bccEmailIDs + "," + bccEmailID2;
                }
                else
                {
                    bccEmailIDs = bccEmailID2;
                }
            }

            if (!string.IsNullOrEmpty(bccEmailID3))
            {
                if (!string.IsNullOrEmpty(bccEmailIDs))
                {
                    bccEmailIDs = bccEmailIDs + "," + bccEmailID3;
                }
                else
                {
                    bccEmailIDs = bccEmailID3;
                }
            }

            if (!string.IsNullOrEmpty(bccEmailID4))
            {
                if (!string.IsNullOrEmpty(bccEmailIDs))
                {
                    bccEmailIDs = bccEmailIDs + "," + bccEmailID4;
                }
                else
                {
                    bccEmailIDs = bccEmailID4;
                }
            }

            if (!string.IsNullOrEmpty(bccEmailID5))
            {
                if (!string.IsNullOrEmpty(bccEmailIDs))
                {
                    bccEmailIDs = bccEmailIDs + "," + bccEmailID5;
                }
                else
                {
                    bccEmailIDs = bccEmailID5;
                }
            }

            return bccEmailIDs;
        }

        /// <summary>
        /// Function will log entry for email in email log table
        /// and performs email sending action
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void LogEmail()
        {
            if (this.ReceipientEmailIDs.Length != 0)
            {
                foreach (string emailID in this.receipientEmailIDs)
                {
                    if (!string.IsNullOrEmpty(emailID))
                    {
                        Entities.EmailLog objEmailLog = new Entities.EmailLog();

                        objEmailLog.CustomerID = this.customerID;
                        objEmailLog.ManifestNumber = this.txtManifestNumber.Text;
                        objEmailLog.DeliveryDateTime = this.dtpDate.Value;
                        objEmailLog.ManifestAmPm = this.amPm;
                        objEmailLog.LoadedCarts = this.loadedCarts;
                        objEmailLog.EmptyCarts = this.emptyCarts;
                        objEmailLog.WeighmasterID = this.weighmasterID;
                        objEmailLog.DriverID = this.driverID;
                        objEmailLog.CreatedBy = TenderCareInformationSystemForm.UserID;
                        objEmailLog.CreatedDate = Convert.ToDateTime(
                            DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss tt"));
                        objEmailLog.ReceipientEmail = emailID;

                        objEmailLog.DeliveryStatus = DeliveryStatus + "Manifest";
                        objEmailLog.EmailFailureReason = InnerException;

                        DataTable dtEmailCount = BL.EmailLog.EmailLogSelectSingleManifestAndEmailReceipient(
                            this.txtManifestNumber.Text, emailID);

                        objEmailLog.EmailCount = dtEmailCount.Rows.Count + 1;

                        // Log in to email log
                        BL.EmailLog.EmailLogInsert(objEmailLog);
                    }
                }
            }
        }

        /// <summary>
        /// Function gets required details from database to send email
        /// and performs email sending action
        /// Created By  : Suvarna S.    Date : 19-March-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SendEmail()
        {
            try
            {
                // Get mail server
                string mailServer = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);

                // Get from eamil address
                string fromAddress = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);

                // Get username
                string username = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailUserName), false);

                string password = BL.SystemSettings.SystemSettingsSelectValue(
                    Convert.ToString(Enums.SystemSettingsEnum.EmailPassword), false);

                // Get email ids to send email
                string emailIDs = this.GetToEmailIDs();

                // Get CC email ids
                string ccEmailIDs = this.GetCCEmailIDs();

                // Get BCC email ids
                string bccEmailIDs = this.GetBCCEmailIDs();

                if (string.IsNullOrEmpty(emailIDs))
                {
                    emailIDs = this.GetBCCEmailIDs();
                }

                if (!string.IsNullOrEmpty(emailIDs))
                {
                    // Perform mail settings
                    string toAddress = emailIDs;
                    string ccAddress = ccEmailIDs;
                    string bccAddress = bccEmailIDs;

                    System.Net.Mail.MailMessage message = new System.Net.Mail.MailMessage();

                    string displayName = BL.SystemSettings.SystemSettingsSelectValue(
                        Convert.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);


                    if (!string.IsNullOrEmpty(displayName))
                    {
                        if (!string.IsNullOrEmpty(fromAddress))
                        {
                            if (!string.IsNullOrEmpty(username))
                            {
                                System.Net.Mail.MailAddress FromEmail =
                                    new System.Net.Mail.MailAddress(fromAddress.Trim(), displayName);
                                message.From = FromEmail;
                                message.To.Add(toAddress.Trim());

                                if (!string.IsNullOrEmpty(ccAddress))
                                {
                                    message.CC.Add(ccAddress.Trim());
                                }

                                if (!string.IsNullOrEmpty(bccAddress))
                                {
                                    message.Bcc.Add(bccAddress.Trim());
                                }

                                message.Subject = this.txtManifestNumber.Text.Trim() + " required a change.  " +
                                    "An update will follow.  (eom)  ";

                                string port = BL.SystemSettings.SystemSettingsSelectValue(
                                    Convert.ToString(Enums.SystemSettingsEnum.EmailPort), false);

                                if (!string.IsNullOrEmpty(port))
                                {
                                    if (!string.IsNullOrEmpty(mailServer))
                                    {
                                        System.Net.Mail.SmtpClient smtpClient =
                                            new System.Net.Mail.SmtpClient(mailServer, Convert.ToInt32(port));

                                        int enalbeSsl = Convert.ToInt32(
                                            BL.SystemSettings.SystemSettingsSelectValue(
                                            Convert.ToString(Enums.SystemSettingsEnum.EmailConnectionType)
                                            , false));

                                        if (enalbeSsl == 0)
                                        {
                                            smtpClient.EnableSsl = true;
                                        }
                                        else
                                        {
                                            smtpClient.EnableSsl = false;
                                        }

                                        smtpClient.UseDefaultCredentials = true;
                                        smtpClient.Credentials = new System.Net.NetworkCredential(
                                            fromAddress.Trim(), password.Trim());
                                        smtpClient.Send(message);

                                        MessageBox.Show("Email sent successfully.");
                                    }
                                    else
                                    {
                                        MessageBox.Show("Please specify outgoing email " +
                                            "server in System -> Settings.");
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Please specify outgoing email " +
                                        "server port number in System -> Settings.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please specify UserName in System -> Settings.");
                            }
                        }

                        else
                        {
                            MessageBox.Show("Please specify from email id in System -> Settings.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please specify display name in System -> Settings.");
                    }
                }
                else
                {
                    MessageBox.Show("Please select email id.");
                }

                // log entry to email log
                this.LogEmail();
            }
            catch (SmtpException ex)
            {
                if (ex.ToString().Contains("The operation has timed out."))
                {
                    MessageBox.Show("Can not send email using the port " +
                        "mentioned in System -> Settings.");
                }
                else if (ex.ToString().Contains("The SMTP server requires a secure connection " +
                    "or the client was not authenticated"))
                {
                    MessageBox.Show("The SMTP server requires a secure " +
                        "connection or the client was not authenticated. " +
                        "Please check settings in System -> Settings.");
                }
                else if (ex.ToString().Contains("Server does not support secure connections"))
                {
                    MessageBox.Show("The SMTP server does not supports a secure connection. " +
                                           "Please check settings in System -> Settings.");
                }
                else
                {
                    MessageBox.Show("Email needs authetication. Please confrim usename " +
                        "and password in System -> Settings.");
                }

                // log entry to email log
                this.LogEmail();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);

                // log entry to email log
                this.LogEmail();
            }
        }

        #endregion Print Functions

        #region Functions To Print Cart Ticket

        private void OnPrintTicketClick()
        {
            // Get latest OC number
            string OCNumber = VC.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value);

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
                    dRow["NetWeight"] = dtRow["NetWeight"];
                    dRow["Quantity"] = dtRow["Quanity"];
                    totalNetWt = totalNetWt + Convert.ToDecimal(dtRow["NetWeight"]);
                    dtOutgoingCleanLinens.Rows.Add(dRow);
                }

                // Generate dataset to send to report
                DataSet dsOutgoingCleanLinens = new DataSet();
                dsOutgoingCleanLinens.Tables.Add(dtOutgoingCleanLinens);

                List<Entities.OutgoingClean> objOC = BL.OutgoingClean.OutgoingCleanSelectSingle(OCNumber);

                int userID = objOC[0].UserID;

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.CartTicket, dsOutgoingCleanLinens, Convert.ToInt32(totalNetWt), userID);
            }
            else
            {
                Classes.Common.ShowMessage("No records to print.");
            }
        }

        /// <summary>
        /// Function genereates datatable structure as per report requirement
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="dtCartReferences">Datatable to add columns</param>
        /// <returns>DataTable structure to send it to report</returns>
        private DataTable GenerateDataTableStructure(DataTable dtOutoingCleanLinens)
        {
            dtOutoingCleanLinens.Columns.Add("LinenItemID");
            dtOutoingCleanLinens.Columns.Add("LinenItemName");
            dtOutoingCleanLinens.Columns.Add("NetWeight");
            dtOutoingCleanLinens.Columns.Add("Quantity");

            return dtOutoingCleanLinens;
        }

        string cctFile = string.Empty;

        /// <summary>
        /// Function opens report viewer and displays report into it
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By : Ravi K        Date : 11th Dec 2012
        /// Mod Reason  : Added CCTNumber Parameter for Report FileName.
        /// </summary>
        /// <param name="objRptName">To identify which report to open</param>
        /// <param name="dsReportDataset">Data to display in report</param>
        private void OpenReportViewer(Enums.ReportNameEnum objRptName, DataSet dsReportDataset, int totalNetWeight, int ocUserID)
        {
            ReportViewerForm objReportViewerForm = new ReportViewerForm(0);
            objReportViewerForm.ReportName = objRptName;
            objReportViewerForm.DsReportData = dsReportDataset;
            objReportViewerForm.ReportParameters = this.GetReportParameters(dsReportDataset, totalNetWeight, ocUserID);
            objReportViewerForm.CCTNumber = Convert.ToString(PickupCCTNumber());
            objReportViewerForm.Show();
            cctFile = objReportViewerForm.CctFileName;
            objReportViewerForm.Close();
        }

        /// <summary>
        /// Written By: Ravi K          Date:11th Dec 2012
        /// Remarks: to Pickup CCTNumber for storing the file with CCTNumber inspite of DateTime.
        ///          Added If condition to check if the selected rows count is greater than 0
        /// </summary>
        private string PickupCCTNumber()
        {
            if (this.dgvManifestedCarts.SelectedRows.Count > 0)
            {
                CCTNumberforReport = Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["CCTNumber"].Value);
            }
            return CCTNumberforReport;
        }

        /// <summary>
        /// Function sets report parameters
        /// Created By  : Suvarna S.    Date : 30-October-2012
        /// Modified By : Ravi K        Date : 09th-Dec-2012
        /// Mod Reason  : Added a Parameter of the OutCleanNumber for Picking Up the 
        ///               correct DatetimeProcessed value.
        ///               2) Changed the parameter CCTNumber to OutgoingCleanNumber for ObjOutGoingCleanNumber
        ///               as initially the value parameter CCTNumber produces a null Value.
        /// </summary>
        /// <returns>Report parameter list</returns>
        private List<ReportParameter> GetReportParameters(DataSet dsReportDataset, int totalNetWeight, int ocUserID)
        {
            // Set report parameters
            this.objReportParameterList =
                new List<Microsoft.Reporting.WinForms.ReportParameter>();

            if (this.operation == OperationEnum.Create)
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CartID", Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TareWeight", Convert.ToString((this.dgvManifestedCarts.SelectedRows[0].Cells["TareWeight"].Value) + "#")));
                string cartColor = BL.Cart.GetCartColor(
                    Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", Convert.ToString(cartColor)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Customer", Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["DeliverToName"].Value).PadRight(15)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Division", Convert.ToString(BL.CustomerDivision.GetCustomerDivision(
                    Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CustomerDivisionID"].Value)))));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "CartID", Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["CartID"].Value)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "TareWeight", Convert.ToString((this.dgvManifestedCarts.SelectedRows[0].Cells["TareWeight"].Value) + "#")));
                string cartColor = BL.Cart.GetCartColor(
                    Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CartID"].Value));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Color", Convert.ToString(cartColor)));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Customer", Convert.ToString(cboCustomer.Text.Trim().PadRight(15))));
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "Division", Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["Division"].Value)));
            }

            List<Entities.User> objUser =
                BL.User.UserSelectSingleID(ocUserID);
            string[] userN = objUser[0].Name.ToString().Split(' ');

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

            List<Entities.OutgoingClean> objOutgoingClean = new List<Entities.OutgoingClean>();

            objOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectSingle(
                    Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value));

            string cctNumber = Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["CCTNumber"].Value);

            //written by Ravi K on 11th Dec 2012 to pass the CCTNumber to the Report for Filenaming convention
            this.CCTNumberforReport = cctNumber;

            if (string.IsNullOrEmpty(cctNumber))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CCTNumber", "000000"));
            }
            else
            {
                //cctNumber = cctNumber.Substring(5);
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                "CCTNumber", Convert.ToString(cctNumber)));
            }

            string dateTimeProcessed = string.Empty;
            //need to change this for the report as it is picking up all the entries due to missing parameter of HumanCartReadableID by Ravi on 5th Dec 2012
            if (this.operation == OperationEnum.Create)
            {
                dateTimeProcessed = BL.OutgoingClean.OutgoingCleanSelectDatetimeProcessed(
                    this.customerID, Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["HumanReadableCartID"].Value),
                    Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CustomerDivisionID"].Value));
            }
            else
            {
                //Added a parameter for picking Up the right parameter value for the Print CCT by Ravi K
                dateTimeProcessed = BL.OutgoingClean.OutgoingCleanSelectForManifestedDatetimeProcessed(
                    this.customerID, Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CartID"].Value),
                    Convert.ToInt32(this.dgvManifestedCarts.SelectedRows[0].Cells["CustomerDivisionID"].Value),
                    Convert.ToString(this.dgvManifestedCarts.SelectedRows[0].Cells["OutgoingCleanNumber"].Value));
            }

            if (!string.IsNullOrEmpty(dateTimeProcessed))
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "DateTimeProcessed", Convert.ToString(dateTimeProcessed)));
            }
            else
            {
                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                   "DateTimeProcessed", Convert.ToString(DateTime.Now)));
            }

            // Return report parametes list
            return this.objReportParameterList;
        }

        #endregion Functions To Print Cart Ticket

        #region Events

        private void ManifestForm_Load(object sender, EventArgs e)
        {
            try
            {
                //Yogesh Gugale 6-June-2019 To store the lpg file path
                sLogFilePath = Log.CheckedAndCreateLogFile();
                this.OnFormLoad(sender, e);
                this.cboCustomer_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ManifestForm_KeyDown(object sender, KeyEventArgs e)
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

        /// <summary>
        /// Modified By: Ravi K        Date: 27th Dec 2012
        /// Remarks: Added a call to btnPrint_click event to save, 
        /// send an email and generate a Printable DM.
        /// Modified By: Ravi K        Date: 19th Feb 2013
        /// Remarks : Added EmailLog call to log Email Sent Status if succeeded
        ///           else Innerexception if Failed.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                //validating selected delivery time
                if (!captureTimeDifference())
                {
                    #region validating data
                    if (this.ValidateData())
                    {
                        if (this.ValidateDMTime())
                        {

                            string divs = string.Empty;
                            string ocNumbers = string.Empty;
                            string sCartId = string.Empty; //Yogesh Gugale 6-June-2019 added a variable to store the checked cart ids
                            foreach (DataGridViewRow dgvRow in this.dgvManifestedCarts.Rows)
                            {
                                if (Convert.ToBoolean(dgvRow.Cells[0].Value))
                                {
                                    if (string.IsNullOrEmpty(divs))
                                    {
                                        divs = Convert.ToString(dgvRow.Cells["CustomerDivisionID"].Value);
                                    }
                                    else
                                    {
                                        divs = divs + "," + Convert.ToString(dgvRow.Cells["CustomerDivisionID"].Value);
                                    }

                                    if (string.IsNullOrEmpty(ocNumbers))
                                    {
                                        ocNumbers = Convert.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value);
                                    }
                                    else
                                    {
                                        ocNumbers = ocNumbers + "," + Convert.ToString(dgvRow.Cells["OutgoingCleanNumber"].Value);
                                    }

                                    //Yogesh Gugale 6-June-2019 to get comma seperated cart Id
                                    if (string.IsNullOrEmpty(sCartId))
                                    {
                                        sCartId = Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value);
                                    }
                                    else
                                    {
                                        sCartId = sCartId + "," + Convert.ToString(dgvRow.Cells["HumanReadableCartID"].Value);
                                    }
                                }
                            }



                            //Commented by Ravi K on 17th Oct 2013 as per the concern
                            //raised by Richard to Avoid the Percentile variance calculation
                            //screen after clicking Save/Email/Print Button.
                            #region Commented as per the discussion on 16th Oct 2013
                            //DataTable dtPercentVarianceEnabledLinenItems =
                            //    BL.LinenItem.LinenItemSelectForCustomerCategories(
                            //    this.customerID, divs);

                            //if ((dtPercentVarianceEnabledLinenItems != null)
                            //    && (dtPercentVarianceEnabledLinenItems.Rows.Count > 0))
                            //{
                            //    LinenItemPercentVarianceTestEnabledForm objLinenItems =
                            //        new LinenItemPercentVarianceTestEnabledForm(dtPercentVarianceEnabledLinenItems
                            //            , this.txtManifestNumber.Text.Trim()
                            //            , Convert.ToDecimal(this.lblTotalNetWtNumber.Text.Trim()), 0
                            //            , ocNumbers
                            //            , this.dtpDate.Value, this.dtpDate.Value, divs
                            //            , this.customerID, this.customerName);
                            //    objLinenItems.ShowDialog();
                            //    this.drResult = objLinenItems.DrResult;

                            //    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            //    {
                            //Yogesh Gugale 12-June-2019 Added if condition to validate the controls
                            if (this.ValidateData())
                            {
                                //Added by Yogesh Gugale 6-June-2019 to write the cart location details into log file
                                string[] arrCartId = sCartId.Split(',');
                                for (int i = 0; i < arrCartId.Length; i++)
                                {
                                    Classes.Log.WriteLog(sLogFilePath, arrCartId[i], "<Plant>", cboCustomer.GetItemText(this.cboCustomer.SelectedItem), txtManifestNumber.Text);
                                }

                                this.OnOkClick();

                                //Added By Ravi K. on 27th Dec 2012 to enable Print and 
                                //Email Functionality when the DM is being Saved
                                btnPrint_Click(sender, e);
                                this.Cursor = Cursors.Default;

                                //    }
                                //}
                                //else
                                //{
                                //    MessageBox.Show("No items are enabled for % Variance test.", "", MessageBoxButtons.OK);
                                //    this.Cursor = Cursors.WaitCursor;
                                //    this.OnOkClick();
                                //    btnPrint_Click(sender, e);

                                //    
                                //}


                            #endregion Commented as per the discussion on 16th Oct 2013
                                //this.deliveryStatus = "Succeeded";  
                                //this.LogEmail();


                            }
                        }
                        else
                        {
                            this.cboDeliveryTimeHrs.Select();
                        }
                    }
                    #endregion
                }
                else
                {
                    MessageBox.Show("Please Rectify!!! The Delivery Time Selected is more than 6 hrs.\n" +
                        "Cannot Proceed Until you Select the Correct Delivery Time!!!", "Delivery Time Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    SetTimeComboAndRadioButtons();
                }


            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                this.deliveryStatus = "Failed:" + TenderCareInformationSystemForm.ActiveForm;
                this.InnerException = ex.InnerException.ToString();
                //this.LogEmail();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.cancelClickFlag = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                // Set customer id and name after selecting
                this.customerID = VC.ToInt32(this.cboCustomer.SelectedValue);
                this.customerName = this.cboCustomer.Text.Trim();

                if (this.operation != OperationEnum.View)
                {
                    if (this.customerID != 0)
                    {
                        this.AssignValuesToDropdowns();
                    }
                    else
                    {
                        this.SetTimeComboAndRadioButtons();
                    }

                    this.rdoPickupTime1_CheckedChanged(sender, e);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboWeighMaster_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                // Set weigh master id and name after selecting
                this.weighmasterID = VC.ToInt32(this.cboWeighMaster.SelectedValue);
                this.weighmasterName = this.cboWeighMaster.Text.Trim();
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
                // Set driver id and name after selecting
                this.driverID = VC.ToInt32(this.cboDriver.SelectedValue);
                this.driverName = this.cboDriver.Text.Trim();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDeliveryMethod_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                // Set delivery method id and name after selecting
                this.cboDriver.DataSource = null;
                if ((this.cboDeliveryMethod.SelectedIndex == 1)
                    || (this.cboDeliveryMethod.SelectedIndex == 2)
                    || (this.cboDeliveryMethod.SelectedIndex == 3))
                {
                    this.cboDriver.Items.Add("n/a");
                    this.cboDriver.SelectedIndex = 0;
                    this.cboDriver.Enabled = false;
                }
                else
                {
                    this.cboDriver.Enabled = true;
                    BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);
                    this.deliveryMethodID = VC.ToInt32(this.cboDeliveryMethod.SelectedIndex);
                    this.deliveryMethodName = this.cboDeliveryMethod.Text.Trim();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By: Ravi k     Date: 07th Jan 2013
        /// Remarks:  Added IF Condition to Implement the Warning functionality if the selected Delivery Time is 
        /// more than 6 hrs from the Current Time.
        /// Modified By: Ravi k     Date: 07th Jan 2013
        /// Remarks: Altered the Message and Added the functionality to set the 
        ///          Delivery Time defaulted to Actual Delivery Time + 2hrs.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboDeliveryTimeHrs_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.rdoPickupTimeCustom.Checked = true;

                if (!captureTimeDifference())
                {
                    this.timeHrs = VC.ToInt32(this.cboDeliveryTimeHrs.Text.Trim());
                }
                else
                {
                    MessageBox.Show("Please Rectify!!! The Delivery Time Selected is more than 6 hrs.\n" +
                        "Cannot Proceed Until you Select the Correct Delivery Time!!!", "Delivery Time Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    SetTimeComboAndRadioButtons();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboDeliveryTimeMins_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.rdoPickupTimeCustom.Checked = true;
                this.timeMins = VC.ToInt32(this.cboDeliveryTimeMins.Text.Trim());
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboDeliveryTimeAmPm_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.rdoPickupTimeCustom.Checked = true;
                this.amPm = VC.ToString(this.cboDeliveryTimeAmPm.Text.Trim());
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnGetCarts_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateData())
                {
                    cboTruckNumber.Enabled = false;
                    cboDriver.Enabled = false;
                    cboWeighMaster.Enabled = false;
                    grbPlantFilter.Enabled = false;
                    //added by Umesh. disabling customer selection once click on get carts
                    cboCustomer.Enabled = false;
                    this.DeliveryManifest();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvManifestedCarts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.OnDgvManifestedCartsCellContentClick(sender, e.ColumnIndex, e.RowIndex);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                this.printClickFlag = true;
                this.Cursor = Cursors.WaitCursor;
                this.OnPrintClick();

                this.printClickFlag = false;

                //commented by Umesh on 02/07/2023 for testing it properly
                APITestForm obj = new APITestForm(this.txtManifestNumber.Text.Trim(), Classes.Common.ToUniversalIso8601(this.DeliveryDateTime), this.customerName);
                obj.ShowDialog();



            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.DeliveryManifest();

                if (this.savedFlag)
                {
                    this.txtManifestNumber.Text = VC.ToString(BL.Manifest.GetNextManifestNumber());
                    this.savedFlag = false;
                }

                this.btnPrint.Enabled = false;
                this.btnOK.Enabled = true;
                this.btnGetCarts.Enabled = true;

                if (this.dgvManifestedCarts.Rows.Count > 0)
                {
                    this.btnOK.Enabled = true;
                }
                else
                {
                    this.btnOK.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvManifestedCarts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            try
            {
                var dgv = (DataGridView)sender;

                if (dgv.IsCurrentCellDirty)
                {
                    if (dgv.CurrentCell.GetType() == typeof(DataGridViewCheckBoxCell))
                    {
                        dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvManifestedCarts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgvManifestedCarts.Columns[e.ColumnIndex].Name == "chkChecked")
                {
                    bool nowChecked = (bool)((DataGridView)sender)[e.ColumnIndex, e.RowIndex].Value;

                    if (nowChecked)
                    {
                        ((DataGridView)sender)[e.ColumnIndex, e.RowIndex].Value = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void ManifestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.operation == OperationEnum.Create)
                {
                    if (!this.cancelClickFlag)
                    {
                        if ((this.dgvManifestedCarts.Rows.Count > 0) && (!savedFlag))
                        {
                            Classes.Common.ShowMessage(
                                "You must save Delivery Manifest before canceling it.");
                            e.Cancel = true;
                            return;
                        }

                        if (this.dgvManifestedCarts.Rows.Count > 0)
                        {
                            DataTable dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSingleManifest(this.txtManifestNumber.Text.Trim());

                            if ((dtEmailDate == null) || (dtEmailDate.Rows.Count == 0))
                            {
                                MessageBox.Show("This DM has not been emailed, yet", "", MessageBoxButtons.OK);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                this.Dispose();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dgvManifestedCarts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.CallOutgoingCleanDisplayForm();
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
                Common.DisplayError(ex);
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
                Common.DisplayError(ex);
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
                Common.DisplayError(ex);
            }
        }

        private void dtpDate_Leave(object sender, EventArgs e)
        {
            try
            {
                this.ValidateDate();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnPrintItemSummary_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvManifestedCarts.SelectedRows.Count > 0)
                {
                    if (this.dgvManifestedCarts.SelectedRows[0].Index != -1)
                    {
                        this.CallOutgoingCleanDisplayForm();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        private void CreateLogTxtFileForVoidDM(string LogHdrStr, string LogDtlStr)
        {
            try
            {
                string CurrDate = DateTime.Now.ToString("yyyyMMMMdd");
                if (!Directory.Exists(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DeliveryManifestLogs"))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DeliveryManifestLogs");
                }
                string slogPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\DeliveryManifestLogs\\DMVoid" + "_" + CurrDate + " log.txt";

                if (!File.Exists(slogPath))
                {
                    File.Create(slogPath).Dispose();
                }
                using (TextWriter tw = new StreamWriter(slogPath, true))
                {
                    tw.WriteLine("---------------------------");
                    tw.WriteLine(LogHdrStr);
                    tw.WriteLine("The following are now located in Clean Shipping:");
                    tw.WriteLine(LogDtlStr);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }

        }
        /// <summary>
        /// Modified By: Ravi K     Date: 14th Feb 2013
        /// Remarks: When the DM is voided, The DM picks up the 
        ///          Email Date assume the the Manifest number to be the 
        ///          Manifest number of the DM that is currently being voided.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnVoidDM_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                          "Are you sure ?",
                          "Confirmation",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question
                           );

                if (result == DialogResult.Yes)
                {
                    UserAuthForm auth = new UserAuthForm();
                    if (auth.ShowDialog() == DialogResult.OK)
                    {
                        if(auth.UserData!=null)
                        {
                            string FullName = Convert.ToString(auth.UserData.Rows[0]["Name"]);
                            this.OnVoidDM(FullName);
                        }                       
                    }
                }

                

                DataTable dtEmailDate = BL.EmailLog.EmailLogSelectTopOneSingleManifest(
                    this.txtManifestNumber.Text.Trim());

                //if ((dtEmailDate != null) && (dtEmailDate.Rows.Count > 0))
                //{
                //    this.SendEmail();
                //}
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnPrintCCT_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnPrintTicketClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboTruckNumber_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboTruckNumber.Text == "<Other>")
                {
                    this.txtTruckDetails.Visible = true;
                    this.txtTruckDetails.Focus();
                    this.truckDetail = this.cboTruckNumber.Text;
                }
                else
                {
                    this.truckDetail = this.cboTruckNumber.Text;
                    this.txtTruckDetails.Visible = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        #endregion Events

        private void WriteLog()
        {

        }

        private void grpManifestDetails_Enter(object sender, EventArgs e)
        {

        }


        private DataTable getCustomerwiseSummaryofPickupTime()
        {

            DataTable dt = BL.Manifest.GetManifestViewForClientWiseSummaryWithoutEntity();


            return dt;

        }

        private void IsBillable_CheckedChanged(object sender, EventArgs e)
        {
            this.isQuickTurn = true;
            this.isNonBillable.Checked = false;

        }

        private void isNonBillable_CheckedChanged(object sender, EventArgs e)
        {
            this.isQuickTurn = false;
            this.IsBillable.Checked = false;
        }

        private DataTable DirectTransferReceiptSelectToDisplayDetails(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();


            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("ManifestNumber", typeof(string));
            dt.Columns.Add("DateTime", typeof(string));
            dt.Columns.Add("DateTimeOrderBy", typeof(string));
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Time", typeof(string));
            dt.Columns.Add("AmPm", typeof(string));
            dt.Columns.Add("DateTimeDisplay", typeof(string));
            dt.Columns.Add("CustomerID", typeof(string));
            dt.Columns.Add("BillToName", typeof(string));
            dt.Columns.Add("DeliverToName", typeof(string));
            dt.Columns.Add("WeighMasterID", typeof(string));
            dt.Columns.Add("WeighMaster", typeof(string));
            dt.Columns.Add("DriverID", typeof(string));
            dt.Columns.Add("Driver", typeof(string));
            dt.Columns.Add("DeliveryMethod", typeof(string));
            dt.Columns.Add("CartsPickedup", typeof(string));
            dt.Columns.Add("Notes", typeof(string));
            dt.Columns.Add("RoomC", typeof(string));
            dt.Columns.Add("FAndBC", typeof(string));
            dt.Columns.Add("SpaC", typeof(string));
            dt.Columns.Add("LoadedCarts", typeof(string));
            dt.Columns.Add("EmptyCarts", typeof(string));
            dt.Columns.Add("TotalCarts", typeof(string));
            dt.Columns.Add("NetWeight", typeof(string));
            dt.Columns.Add("OrderByDate", typeof(string));
            dt.Columns.Add("SuppressAllWtInfoOnDMReprort", typeof(string));
            dt.Columns.Add("DateTimeCreated", typeof(string));
            dt.Columns.Add("DateCreated", typeof(string));
            dt.Columns.Add("HrsCreated", typeof(string));
            dt.Columns.Add("MinsCreated", typeof(string));
            dt.Columns.Add("AmPmCreated", typeof(string));
            dt.Columns.Add("DateTimeModified", typeof(string));
            dt.Columns.Add("DateModified", typeof(string));
            dt.Columns.Add("HrsModified", typeof(string));
            dt.Columns.Add("MinsModified", typeof(string));
            dt.Columns.Add("AmPmModified", typeof(string));
            dt.Columns.Add("IsVoid", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(string));
            dt.Columns.Add("DeliveryStatus", typeof(string));
            dt.Columns.Add("Exception", typeof(string));
            dt.Columns.Add("TruckNumber", typeof(string));

            DataTable dtDirectTransfer = BL.CartLocation.GetDirectTransferDeliveryReceiptsHeader(DirectTransferNumber);

            DataRow dr = dt.NewRow();

            dr["ID"] = dtDirectTransfer.Rows[0]["Id"];
            dr["ManifestNumber"] = dtDirectTransfer.Rows[0]["IncomingSoilNumber"];
            dr["DateTime"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["DateTimeOrderBy"] = dtDirectTransfer.Rows[0]["DateTimeOrderBy"];
            dr["Date"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["Time"] = Convert.ToInt32(dtDirectTransfer.Rows[0]["DeliveryTimeHH"].ToString()) + ":" + Convert.ToInt32(dtDirectTransfer.Rows[0]["DeliveryTimeMM"].ToString());
            dr["AmPm"] = "";
            dr["DateTimeDisplay"] = dtDirectTransfer.Rows[0]["DateTimeDisplay"];
            dr["CustomerID"] = dtDirectTransfer.Rows[0]["CustomerID"];
            dr["BillToName"] = "";
            dr["DeliverToName"] = dtDirectTransfer.Rows[0]["DeliverToName"];
            dr["WeighMasterID"] = dtDirectTransfer.Rows[0]["WeighMasterID"];
            dr["WeighMaster"] = dtDirectTransfer.Rows[0]["WeighMaster"];
            dr["DriverID"] = dtDirectTransfer.Rows[0]["DriverID"];
            dr["Driver"] = dtDirectTransfer.Rows[0]["Driver"];
            dr["DeliveryMethod"] = "0";
            dr["CartsPickedup"] = dtDirectTransfer.Rows[0]["emptyCarts"];
            dr["Notes"] = "";
            dr["RoomC"] = "0";
            dr["FAndBC"] = "0";
            dr["SpaC"] = "0";
            dr["LoadedCarts"] = "0";
            dr["EmptyCarts"] = dtDirectTransfer.Rows[0]["emptyCarts"];
            dr["TotalCarts"] = dtDirectTransfer.Rows[0]["emptyCarts"];
            dr["NetWeight"] = "0";
            dr["OrderByDate"] = dtDirectTransfer.Rows[0]["DateTimeOrderBy"];
            dr["SuppressAllWtInfoOnDMReprort"] = "0";
            dr["DateTimeCreated"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["DateCreated"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["HrsCreated"] = dtDirectTransfer.Rows[0]["DeliveryTimeHH"].ToString();
            dr["MinsCreated"] = dtDirectTransfer.Rows[0]["DeliveryTimeMM"].ToString();
            dr["AmPmCreated"] = "";
            dr["DateTimeModified"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["DateModified"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["HrsModified"] = dtDirectTransfer.Rows[0]["DeliveryTimeHH"].ToString();
            dr["MinsModified"] = dtDirectTransfer.Rows[0]["DeliveryTimeMM"].ToString();
            dr["AmPmModified"] = "";
            dr["IsVoid"] = "false";
            dr["CreatedDate"] = dtDirectTransfer.Rows[0]["DeliveryDate"];
            dr["DeliveryStatus"] = "Delivered";
            dr["Exception"] = "";
            dr["TruckNumber"] = dtDirectTransfer.Rows[0]["TruckNumber"];

            dt.Rows.Add(dr);

            return dt;

        }

        private bool CreateDatatableForDirectTransferReport()
        {
            bool reportFlag = true;

            return reportFlag;

        }

        private void chkPlant2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPlant2.Checked == false && chkPlant3.Checked == false)
            {
                cboCustomer.SelectedValue = 0;
                MessageBox.Show("Please select at least one Plant");
                this.grbPlantFilter.Focus();
            }
            else
            {
                SelectCustomerFromLastEntryAndByPlant();
            }
        }

        private void chkPlant3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPlant2.Checked == false && chkPlant3.Checked == false)
            {
                cboCustomer.SelectedValue = 0;
                MessageBox.Show("Please select at least one Plant");
                this.grbPlantFilter.Focus();
            }
            else
            {
                SelectCustomerFromLastEntryAndByPlant();
            }
        }

    }
}


