using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using System.Diagnostics;
using TenderCareSystem.Classes;
using TenderCareSystem.BL;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// IncomingSoilForm.cs - File name : This class file is the code behind file 
    /// for IncomingSoilForm, which is used to perform Incoming Soil
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 23-May-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 05-Sept-2011
    /// Modified Reason : Added new controls to select pick up time.
    /// </history>

    public partial class IncomingSoilForm : Form
    {
        #region Variables

        private string menuName = string.Empty;
        private int customerID;
        private int divisionID;
        private string division = string.Empty;
        private int weightmasterID;
        private int driverID;
        private bool cartLeaveFlag;        
        private DialogResult drResult;
        private int grossWeight;
        private Entities.IncomingSoilHeader objIncomingSoilHeader;
        private Entities.IncomingSoilDetail objIncomingSoilDetail;
        private int incomingSoilHeaderID;
        private int incomingSoilDetailID;
        private string incomingSoilHeaderNumber = string.Empty;
        private static SerialPort serialPort = new SerialPort();
        private static SerialPort newSerialPort = new SerialPort();
        private bool cartNotExistingFlag = false;
        private DataTable dtPending;
        private string cartColorVisual = string.Empty;
        //private int totalNetWt;
        private bool hangerBar;
        private int swivelQuantity;
        private int humanReadableCartID;
        //private bool transponderCodeAssigned = false;
        private string machineReadableCartID = string.Empty;
        private string transponderCode = string.Empty;

        #endregion Variables

        #region Delegates

        private delegate void InfoMessageDel(String info);

        #endregion Delegates
               
        #region Constructors

        public IncomingSoilForm()
        {
            InitializeComponent();
        }

        public IncomingSoilForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;          
        }

        #endregion Constructors
          
        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.newTempGrossWt == 0 || this.tempFlag || this.rfidCounter == 0 || this.isUnknownTransponder ||
                this.transponderCodeIsKnown || this.transponderAssinged || this.isReading || this.timeAMPMLeaveFlag) { }

        }


        /// <summary>
        /// Function disable controls initally when the form is loaded into memory.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableControls()
        {
            this.btnSelectCustomerDivision.Enabled = false;
            this.btnSelectCartID.Enabled = false;
            this.btnManualCartID.Enabled = false;
            this.btnEditCart.Enabled = false;
            this.txtCartID.Enabled = false;
            this.dtpPickupDate.Enabled = false;
            this.cboPickupTimeHrs.Enabled = false;
            this.cboPickupTimeMins.Enabled = false;
            this.cboPickupTimeAmPm.Enabled = false;            
            this.rdoPickupTimeCustom.Checked = true;
            this.rdoPickupTimeCustom.Enabled = false;
            this.rdoPickupTime1.Visible = false;
            this.rdoPickupTime2.Visible = false;
            this.rdoPickupTime3.Visible = false;
            this.txtCartsLeftBehind.Enabled = false;
            this.cboWeighmaster.Enabled = false;
            this.cboDriver.Enabled = false;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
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

        /// <summary>
        /// Function sets grid when form loads
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGridWhenFormLoads()
        {            
            this.dgvPending.Columns["Delete"].Visible = false;
            this.dgvPending.Columns["ID"].Visible = false;
            this.dgvPending.Columns["IncomingSoilID"].Visible = false;
            this.dgvPending.Columns["HumanReadableCartID"].Visible = false;
            this.dgvPending.Columns["MachineReadableCartID"].Visible = false;
            this.dgvPending.Columns["CartColor"].Visible = false;
            this.dgvPending.Columns["GrossWt"].Visible = false;
            this.dgvPending.Columns["TareWt"].Visible = false;
            this.dgvPending.Columns["NetWt"].Visible = false;
            this.dgvPending.Columns["UserID"].Visible = false;
            this.dgvPending.Columns["IsSoiledIn"].Visible = false;
            this.dgvPending.Columns["IsDeleted"].Visible = false;
        }

        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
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
            this.txtCartID.Text = string.Empty;

            // Set Grid When Form Loads            
            this.SetGrid();

            // Fill comboboes programatically
            BL.User.FillUserComboboxForWM(this.cboWeighmaster, true, Enums.SelectAllEnum.Select);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, Enums.SelectAllEnum.Select);

            this.txtISNumber.Text = VC.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber());            

            // Datatable for pending carts
            this.dtPending = new DataTable();
            this.dtPending.Columns.Add("Seq", typeof(System.Int32));
            this.dtPending.Columns.Add("CustomerDivision");
            this.dtPending.Columns.Add("HumanReadableCartID");
            this.dtPending.Columns.Add("CartColor");
            this.dtPending.Columns.Add("CartColorVisual");
            this.dtPending.Columns.Add("GrossWt", typeof(System.Int32));
            this.dtPending.Columns.Add("TareWt", typeof(System.Int32));
            this.dtPending.Columns.Add("NetWt", typeof(System.Int32));
            this.dtPending.Columns.Add("CustomerDivisionID");
            this.dtPending.Columns.Add("DateTimeProcessed");

            this.VisibleCart(false, 0, false);
        }

        /// <summary>
        /// Function will set cart icon control visibility
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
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
        /// Created By  : Suvarna S.    Date : 28-Sept-2011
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
        /// Function will does setting after the division is set
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void AfterDivisionSettings()
        {
            this.txtCartID.Enabled = true;
            this.btnSelectCartID.Enabled = true;
            this.btnSelectCartID.BackColor = Color.LightGray;
            this.btnManualCartID.Enabled = true;
            this.btnEditCart.Enabled = true;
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

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }

            this.CalculateSums();
            this.cboDriver.Focus();
        }

        /// <summary>
        /// Function will get customer division when user selects customer
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetCustomerDivision()
        {
            List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                this.customerID);

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtCustDiv = Classes.Common.ListToDataTable(objCustomerDivision);
                dtCustDiv.Columns.Add("Division");

                foreach (DataRow dtRow in dtCustDiv.Rows)
                {
                    dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(dtRow["CustomerDivisionID"]));
                }

                DataView dvFilter = dtCustDiv.DefaultView;
                dvFilter.RowFilter = "Division = 'Rooms'";
                dtCustDiv = dvFilter.ToTable();

                if ((dtCustDiv != null) && (dtCustDiv.Rows.Count > 0))
                {
                    this.divisionID = VC.ToInt32(dtCustDiv.Rows[0]["CustomerDivisionID"]);
                    this.division = VC.ToString(dtCustDiv.Rows[0]["Division"]);
                    this.btnSelectCustomerDivision.Text = VC.ToString(dtCustDiv.Rows[0]["Division"]);
                }

                this.AfterDivisionSettings();  
            }                      
        }

        bool dropdownValuesAssinged = false;

        /// <summary>
        /// Function gets customer pickup and delivery times assigns values to dropdowns.
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>   
        private void AssignValuesToDropdowns()
        {
            if (!dropdownValuesAssinged)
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

        private void PerfromAfterCustomeSelect(object sender, EventArgs e)
        {            
            this.btnSelectCustomerDivision.Enabled = true;

            this.btnSelectCustomerDivision.Select();

            this.GetCustomerDivision();

            this.AssignValuesToDropdowns();

            this.rdoPickupTime1_CheckedChanged(sender, e);

            if (VC.ToInt32(this.cboWeighmaster.SelectedValue) == 0)
            {
                this.cboWeighmaster.SelectedValue = TenderCareInformationSystemForm.UserID;
            }

            this.cboDriver.Select();
        }

        /// <summary>
        /// Function opens select form to select customer.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectCustomerClick(object sender, EventArgs e)
        {
            SelectForm objSelectForm = new SelectForm(Enums.TransactionTypeEnum.Customer
                , this.menuName, 1);
            objSelectForm.ShowDialog();

            if (objSelectForm.ValueMember != 0)
            {
                this.customerID = objSelectForm.ValueMember;
                this.btnSelectCustomer.Text = objSelectForm.DisplayMember;

                this.PerfromAfterCustomeSelect(sender, e);
            }            
        }

        /// <summary>
        /// Function opens select form to select division.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Set selected index for newly added pickup time comboboxes
        /// And their enability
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
                this.division = objSelectForm.DisplayMember;
                this.btnSelectCustomerDivision.Text = 
                    objSelectForm.DisplayMember.ToString().Replace("&", "&&");

                this.txtCartID.Enabled = true;
                this.btnSelectCartID.Enabled = true;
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

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnSoilInComplete.Enabled = true;
                }
                else
                {
                    this.btnSoilInComplete.Enabled = false;
                }               
               
                this.CalculateSums();                
                //this.txtCartID.Focus();                
                this.cboDriver.Select();
            }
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
            Entities.ErrorLog objErrorLog = new Entities.ErrorLog();
            objErrorLog.Date = DateTime.Now;
            objErrorLog.Message = this.incomingSoilDetailID +
                " - Empty cart processed, when the gross wt. was greater than tare wt.";
            objErrorLog.StackTrace = string.Empty;
            objErrorLog.InnerException = string.Empty;
            objErrorLog.MachineName = string.Empty;
            objErrorLog.MachineIPAddress = string.Empty;

            BL.ErrorLog.ErrorLogInsert(objErrorLog);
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

        public void InfoMessageCartWeight(String info)
        {
            if (this.lblGrossNumber.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartWeight);
                this.lblGrossNumber.Invoke(method, new object[] { info });
            }

            if (VC.ToInt32(info) != 0)
            {
                this.lblGrossNumber.Text = info;

                if ((VC.ToInt32(info)) > (VC.ToInt32(lblTareNumber.Text.Trim())))
                {
                    this.lblNetNumber.Text =
                        VC.ToString(VC.ToInt32(info) - VC.ToInt32(lblTareNumber.Text.Trim()));
                }

                this.grossWeight = VC.ToInt32(info);
            }
            else
            {
                this.lblGrossNumber.Text = "0";
                this.lblNetNumber.Text = "0";
            }
        }

        int tempGrossWt = 0;
        int newTempGrossWt = 0;
        //EnterCartIDManuallyForm objEnterCartIDManuallyForm = new EnterCartIDManuallyForm();

       

        /// <summary>
        /// Function opens enter scale form to enter scale wt manually.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void GetScaleWeightManually()
        {
            OutgoingCleanScaleWeightForm objOutgoingCleanScaleWeight =
                        new OutgoingCleanScaleWeightForm(this.menuName, false);
            objOutgoingCleanScaleWeight.GrossWeight = VC.ToDecimal(this.lblGrossNumber.Text);
            objOutgoingCleanScaleWeight.TareWeight = VC.ToDecimal(this.lblTareNumber.Text);
            objOutgoingCleanScaleWeight.ShowDialog();

            this.grossWeight = VC.ToInt32(objOutgoingCleanScaleWeight.GrossWeight);
            this.tempGrossWt = VC.ToInt32(objOutgoingCleanScaleWeight.GrossWeight);

            if (this.grossWeight == VC.ToInt32(this.lblTareNumber.Text.Trim()))
            {
                this.PerformInsertIfGrossWtIsGreaterThanTareWt();
            }
            else
            {
                if (objOutgoingCleanScaleWeight.DrResult != System.Windows.Forms.DialogResult.Cancel)
                {
                    this.PerformScaleClick();
                    //this.btnNextCart.Focus();
                    //this.btnNextCart.PerformClick();
                }
            }
        }

        private int preservedGrossWt = 0;
        

        /// <summary>
        /// Function does necessary settings on scale click.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <param name="objOutgoingCleanScaleWeight">To get value of result</param>        
        private void PerformScaleClick()
        {
            if (this.grossWeight != 0)
            {
                this.lblNetNumber.Text = VC.ToString(
                    VC.ToDecimal(this.grossWeight) - VC.ToDecimal(this.lblTareNumber.Text));
                this.lblGrossNumber.Text = VC.ToString(this.grossWeight);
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

        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            // Set values for IS header
            this.objIncomingSoilHeader = new IncomingSoilHeader();           
            this.incomingSoilHeaderNumber = BL.IncomingSoil.GetNextIncomingSoilNumber();
            this.objIncomingSoilHeader.IncomingSoilNumber = this.incomingSoilHeaderNumber;
            this.objIncomingSoilHeader.CustomerID  = this.customerID;

            if (VC.ToInt32(this.cboWeighmaster.SelectedValue) > 0)
            {
                this.objIncomingSoilHeader.WeighmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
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
            this.objIncomingSoilHeader.CartsLeftBehind = VC.ToInt32(this.txtCartsLeftBehind.Text.Trim());
        }

        /// <summary>
        /// Function sets value to entity object.
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private Entities.CartLocation SetValuesForCartLocation(Entities.CartLocation objCartLocation)
        {
            objCartLocation.MachineRedableCartID = string.Empty;
            objCartLocation.HumanRedableCartID = VC.ToInt32(this.txtCartID.Text);
            objCartLocation.Location = 1;
            objCartLocation.CustomerIDTo = this.customerID;
            objCartLocation.CustomerIDFrom = 0;

            return objCartLocation;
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
            this.SetValues();                       

            // Entery in Incoming Soil and Event log
            BL.IncomingSoil objBLIncomingSoil = new BL.IncomingSoil();
            this.incomingSoilHeaderID = objBLIncomingSoil.IncomingSoilHeaderInsert(
                this.objIncomingSoilHeader, this.customerID, this.divisionID);

            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
            {
                this.objIncomingSoilDetail = new IncomingSoilDetail();
                this.objIncomingSoilDetail.IncomingSoilNumber = this.incomingSoilHeaderNumber;
                this.objIncomingSoilDetail.LinenTypeID = 0;
                this.objIncomingSoilDetail.CustomerDivisionID = 
                    VC.ToInt32(dgvRow.Cells["CustomerDivisionID"].Value);
                this.objIncomingSoilDetail.HumanReadableCartID = 
                    VC.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                this.objIncomingSoilDetail.MachineReadableCartID = string.Empty;
                this.objIncomingSoilDetail.CartColor = VC.ToString(dgvRow.Cells["CartColor"].Value);
                this.objIncomingSoilDetail.GrossWeight = VC.ToInt32(dgvRow.Cells["GrossWt"].Value);
                this.objIncomingSoilDetail.TareWeight = VC.ToInt32(dgvRow.Cells["TareWt"].Value);
                this.objIncomingSoilDetail.NetWeight = VC.ToInt32(dgvRow.Cells["NetWt"].Value);
                this.objIncomingSoilDetail.UserID = TenderCareInformationSystemForm.UserID;
                this.objIncomingSoilDetail.IsCartManualyEntered = false;

                BL.IncomingSoil objBLIncomingSoilDetail = new BL.IncomingSoil();
                this.incomingSoilDetailID = objBLIncomingSoilDetail.IncomingSoilDetailInsert(
                    objIncomingSoilDetail, this.customerID, this.divisionID);

                // Set values and Insert record into cart location
                Entities.CartLocation objCartLocation = new Entities.CartLocation();
                objCartLocation.MachineRedableCartID = string.Empty;
                objCartLocation.HumanRedableCartID = VC.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value);
                objCartLocation.Location = 1;
                objCartLocation.CustomerIDTo = this.customerID;

                objCartLocation.Date = DateTime.Now;

                if (VC.ToInt32(DateTime.Now.Hour) < 10)
                {
                    objCartLocation.TimeHrs = "0" + VC.ToString(DateTime.Now.Hour);
                }
                else
                {
                    objCartLocation.TimeHrs = VC.ToString(DateTime.Now.Hour);
                }

                objCartLocation.TimeMins = VC.ToString(DateTime.Now.Minute);

                if (VC.ToInt32(objCartLocation.TimeHrs) > 12)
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
               
                objCartLocation.TransferID = this.incomingSoilHeaderNumber;
                objCartLocation.UserID = TenderCareInformationSystemForm.UserID;
                objCartLocation.WeighmasterID = this.weightmasterID;
                objCartLocation.DriverID = this.driverID;

                BL.CartLocation.CartLocationInsert(objCartLocation,
                    VC.ToString(Classes.Common.SplitString(
                    VC.ToString(Enums.FixedValuesEnum.IncomingSoil))));

                // Update current cart location
                Entities.Cart objCart = new Entities.Cart();
                BL.Cart.CartCurrentLocationUpdate(VC.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), 1, 0);

                // Update OC delete flag
                BL.OutgoingClean.OutgoingCleanUpdateDeleteFlag(this.customerID
                    , this.divisionID, VC.ToInt32(dgvRow.Cells["HumanReadableCartID"].Value), true);

                // Entry in event log
                BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn,
                    VC.ToString(dgvRow.Cells["HumanReadableCartID"].Value), ""
                    , "Incoming Soil Number - " + this.incomingSoilHeaderNumber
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

            this.dtPending.Clear();

            // Next outgoing clean cart setting
            this.NextCartSettings();
        }

        /// <summary>
        /// Function does necessary settings after inserting current data for outgoing clean.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Set enability for newly added pickup time comboboxes
        /// </summary>
        private void NextCartSettings()
        {
            this.btnSelectCustomer.Enabled = true;
            this.btnSelectCustomerDivision.Enabled = true;
            this.btnSelectCartID.Enabled = true;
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
            this.lblCartColor.Text = string.Empty;
            this.lblGrossNumber.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.txtCartsLeftBehind.Text = "0";
            this.grossWeight = 0;
            //this.tempGrossWt = 0;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }

            this.VisibleCart(false, 0, false);

            this.lblRFIDCode.Text = string.Empty;

            this.btnSelectCartID.Enabled = true;
            this.btnSelectCartID.Select();
        }        

        /// <summary>
        /// Function sets datagridview column visibility.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By : Suvarna S.    Date : 08-August-2011
        /// Mod Reason  : Set visibility for newly added columns for pickup time
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            if (this.dgvPending.Rows.Count > 0)
            {
                this.dgvPending.Columns["Delete"].Visible = true;
                this.dgvPending.Columns["CartColorVisual"].Visible = false;
                this.dgvPending.Columns["CustomerDivisionID"].Visible = false;
                this.dgvPending.Columns["Seq"].HeaderText = "Seq.#";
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

        /// <summary>
        /// Function sets datagridview column display index.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnDisplayIndex()
        {
            if (this.dgvPending.Rows.Count > 0)
            {
                this.dgvPending.Columns["Seq"].DisplayIndex = 0;
                this.dgvPending.Columns["CustomerDivision"].DisplayIndex = 1;
                this.dgvPending.Columns["HumanReadableCartID"].DisplayIndex = 2;
                this.dgvPending.Columns["CartColor"].DisplayIndex = 3;
                this.dgvPending.Columns["GrossWt"].DisplayIndex = 4;
                this.dgvPending.Columns["TareWt"].DisplayIndex = 5;
                this.dgvPending.Columns["NetWt"].DisplayIndex = 6;
                this.dgvPending.Columns["DateTimeProcessed"].DisplayIndex = 7;                
                this.dgvPending.Columns["Delete"].DisplayIndex = 8;
                this.dgvPending.Columns["CustomerDivisionID"].DisplayIndex = 9;

                this.dgvPending.Columns["GrossWt"].ValueType = typeof(Int32);
                this.dgvPending.Columns["GrossWt"].DefaultCellStyle.Format = "#,#";
                this.dgvPending.Columns["TareWt"].ValueType = typeof(Int32);
                this.dgvPending.Columns["TareWt"].DefaultCellStyle.Format = "#,#";
                this.dgvPending.Columns["NetWt"].ValueType = typeof(Int32);
                this.dgvPending.Columns["NetWt"].DefaultCellStyle.Format = "#,#";      
            }
        }

        /// <summary>
        /// Function sets datagridview column width.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnWidth()
        {
            if (this.dgvPending.Rows.Count > 0)
            {
                this.dgvPending.Columns["HumanReadableCartID"].Width =
                  ((this.dgvPending.Width * 10) / 100);
                this.dgvPending.Columns["GrossWt"].Width =
                    ((this.dgvPending.Width * 8) / 100);
                this.dgvPending.Columns["TareWt"].Width =
                    ((this.dgvPending.Width * 8) / 100);
                this.dgvPending.Columns["NetWt"].Width =
                    ((this.dgvPending.Width * 8) / 100);
                this.dgvPending.Columns["CartColor"].Width =
                    ((this.dgvPending.Width * 15) / 100);
                this.dgvPending.Columns["Seq"].Width =
                    ((this.dgvPending.Width * 8) / 100);
                this.dgvPending.Columns["CustomerDivision"].Width =
                    ((this.dgvPending.Width * 11) / 100);
                this.dgvPending.Columns["DateTimeProcessed"].Width =
                    ((this.dgvPending.Width * 22) / 100);
            }
        }

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 25-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void SetDataGridViewColumnTextAllignment()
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

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void SetGrid()
        {
            this.SetDataGridViewColumnVisibility();
            this.SetDataGridViewColumnDisplayIndex();
            this.SetDataGridViewColumnWidth();
            this.SetDataGridViewColumnTextAllignment();
        }

        private bool ValidateDate()
        {
            bool validateFlag = true;

            DateTime dtServerDate = BL.Manifest.GetServerDate();

            DateTime dtFDate = dtServerDate.Date.AddDays(-1);

            if ((this.dtpPickupDate.Value.Date != dtFDate.Date)
                && (this.dtpPickupDate.Value.Date != dtServerDate.Date))
            {
                this.drResult = MessageBox.Show("                      " +
                    "Date is not today nor yesterday. Do you want to continue?",
                    "", MessageBoxButtons.OKCancel);

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    BL.EventLog.LogEntryForCreate(Enums.TransactionTypeEnum.SoilIn
                        , VC.ToString(this.incomingSoilHeaderNumber), ""
                        , "Incoming Soil Number - " + this.incomingSoilHeaderNumber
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
                else
                {
                    this.dtpPickupDate.Select();
                    validateFlag = false;
                }
            }

            return validateFlag;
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


            //if (CheckCartIsAlreadyInISList())
            //{
            //    this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
            //            " is currently in pending IS list.", "", MessageBoxButtons.OK);
            //    this.txtCartID.Text = string.Empty;
            //    this.txtCartID.Focus();
            //    validateFlag = false;
            //}

            if (validateFlag)
            {
                // Check if cart is already processed in the same pickip
                foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                {
                    if ((VC.ToString(dgvRow.Cells["HumanReadableCartID"].Value).Trim())
                        == this.txtCartID.Text.Trim())
                    {
                        this.btnNextCart.Enabled = false;
                        MessageBox.Show("This cart has been already processed in the current pick-up.");
                        this.txtCartID.Focus();
                        this.txtCartID.Text = string.Empty;
                        this.lblCartColor.Text = string.Empty;
                        validateFlag = false;
                        this.lblGrossNumber.Text = "0";
                        this.lblNetNumber.Text = "0";
                        this.lblTareNumber.Text = "0";
                        this.VisibleCart(false, 0, false);
                        break;
                    }
                }
            }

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

            //if (validateFlag)
            //{
            //    string dtPickupTime =
            //        Convert.ToDateTime(this.cboPickupTimeHrs.Text.Trim() + ":" +
            //           this.cboPickupTimeMins.Text.Trim() + " " + this.cboPickupTimeAmPm.Text.Trim()).ToString("MM/dd/yyyy H:mm");
            //    string dtCompareLess = DateTime.Now.AddHours(-4).ToString("MM/dd/yyyy H:mm");
            //    string dtCompareGreater = DateTime.Now.AddHours(4).ToString("MM/dd/yyyy H:mm");

            //    if (!((Convert.ToDateTime(dtCompareLess) <= Convert.ToDateTime(dtPickupTime))
            //        && (Convert.ToDateTime(dtPickupTime) <= Convert.ToDateTime(dtCompareGreater))))
            //    {
            //        MessageBox.Show("Please check pickup date and time");
            //        validateFlag = false;
            //    }
            //}

            return validateFlag;
        }
        
        /// <summary>
        /// Function performs necessary validations before inserting data into database.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void OnSoilInCompleteClick()
        {
            if (this.dgvPending.Rows.Count > 0)
            {
                this.PerformInsert();
                
                this.txtISNumber.Text = VC.ToString(BL.IncomingSoil.GetNextIncomingSoilNumber()); 
               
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

                if (this.dgvPending.Rows.Count > 0)
                {
                    this.btnSoilInComplete.Enabled = true;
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

        /// <summary>
        /// Function updates soiled in flag to true.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UpdateSoiledInFlag()
        { 
            foreach(DataGridViewRow dgvRow in this.dgvPending.Rows)
            {
                BL.IncomingSoil.IncomingSoilHeaderIsSoiledInFlagUpdate(
                    VC.ToString(dgvRow.Cells[""].Value));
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
            if (this.dgvPending.Rows.Count == 0)
            {
                this.Close();
            }
            else
            {
                this.drResult = MessageBox.Show("If you [Close] without clicking [Soil In Complete]," + 
                    " carts data for this pick-up will be lost.", "", MessageBoxButtons.OKCancel);

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.Close();
                }
                else
                {
                    this.btnSoilInComplete.Focus();
                    return;
                }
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
            this.btnClose.Enabled = true;
            this.lblGrossNumber.Text = "0";
            this.lblTareNumber.Text = "0";
            this.lblTareWt.Text = "0";
            this.lblNetNumber.Text = "0";
            this.lblCartColor.Text = string.Empty;           
            this.txtCartID.Enabled = true;
            this.btnSelectCartID.Enabled = true;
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
            this.btnScale.Enabled = false;
            this.btnManualWtEntry.Enabled = false;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }

            this.btnNextCart.Enabled = false;
            this.btnCancel.Enabled = false;

            this.btnSelectCartID.Enabled = true;
            this.btnSelectCartID.Select();
            this.btnSelectCustomer.Enabled = true;
            this.btnSelectCustomerDivision.Enabled = true;

            this.VisibleCart(false, 0, false);

            this.PerformScale();

            //this.lblGrossNumber.Text = "0";

        }

        /// <summary>
        /// Enable / disable controls when focus leaves cart id text box.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="flagFocus">To set focus on scale button</param>
        private void EnableDisableButtons(bool flagFocus)
        {
            this.cartLeaveFlag = true;
            this.btnScale.Enabled = true;
            this.btnManualWtEntry.Enabled = true;
            this.btnNextCart.Enabled = true;
            this.btnCancel.Enabled = true;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }           

            if (flagFocus)
            {
                this.btnScale.Select();
            }
        }

        /// <summary>
        /// Function displays message and also sets focus.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="message">Message to be displayed</param>
        /// <param name="flagDisplayMessage">Whether to display message or not</param>
        private void SetFocus(string message, bool flagDisplayMessage)
        {
            this.cartLeaveFlag = false;
            
            if (flagDisplayMessage)
            {
                Classes.Common.ShowMessage(message);
            }            
        }

        ///// <summary>
        ///// Function calls create cart form if user want to create new cart which is not existing.
        ///// Created By  : Suvarna S.    Date : 28-July-2011
        ///// Modified By :               Date :
        ///// Mod Reason  :
        ///// </summary>        
        //private void CallCreateCartForm(Enums.OperationEnum operation)
        //{
        //    CartCreateForm objCreateCartForm = new CartCreateForm(
        //        operation, this.Text.Trim());
        //    //objCreateCartForm.ID = VC.ToInt32(this.txtCartID.Text);
        //    objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text);
        //    objCreateCartForm.MachineReadableCartID = this.transponderCode;
        //    objCreateCartForm.ShowDialog();
        //    //this.transponderCode = string.Empty;

        //    if (objCreateCartForm.DrResult == System.Windows.Forms.DialogResult.OK)
        //    {
        //        this.txtCartID.Text = VC.ToString(objCreateCartForm.HumanReadableCartID);
        //        this.hangerBar = objCreateCartForm.HangerBar;
        //        this.swivelQuantity = objCreateCartForm.SwivelQuantity;
        //        this.drResult = objCreateCartForm.DrResult;

        //        this.VisibleCart(true, this.swivelQuantity, this.hangerBar);

        //        this.isUnknownTransponder = false;

        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Black;
        //        this.lblWaiting.ForeColor = Color.White;
        //        this.lblWaiting.Text = "Waiting for scale...";
        //    }
        //}

        /// <summary>
        /// Function calls create cart form if user want to create new cart 
        /// which is not existing.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <param name="operation">To pass it to create cart form for further opeation</param>
        private void CallCreateCartForm(Enums.OperationEnum operation)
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
                    //this.GetCartDetails();

                    //this.VisibleCart(true, this.swivelQuantity, this.hangerBar);
                }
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
            this.btnScale.Enabled = enableFlag;
            this.btnManualWtEntry.Enabled = enableFlag;
            this.btnNextCart.Enabled = enableFlag;
            this.btnSoilInComplete.Enabled = enableFlag;
            this.btnCancel.Enabled = enableFlag;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }
        }

        /// <summary>
        /// Function does settings if the dialogue result is cancel.
        /// Created By  : Suvarna S.    Date : 28-July-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        private void CancleResult()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.btnSelectCartID.Enabled = true;
            this.btnSelectCartID.Select();
            this.EnableButtons(false);
        }

        /// <summary>
        /// Function checks if cart is already in pending IS list
        /// If yes returns true else returns false.
        /// Created By  : Suvarna S.    Date : 19-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckCartIsAlreadyInISList()
        {
            bool existsFlag = false;

            foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
            {                
                bool machineReadCartID = BL.Cart.CheckMachineRedableIDExists(this.txtCartID.Text.Trim());

                if (VC.ToString(dgvRow.Cells["HumanReadableCartID"].Value) == this.txtCartID.Text.Trim())
                {                    
                    existsFlag = true;
                    break;
                }
            }           

            return existsFlag;
        }

        private void CreateCartForm()
        {
            this.EnableButtons(false);
            ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Create, 203, 148
            , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
            , Enums.MessageFormEnum.CartDoesNotExist
            , 75, 25, 75, 25);
            objMessageForm.TopMost = true;
            objMessageForm.ShowDialog();

            this.drResult = objMessageForm.DrResult;

            if (this.drResult == System.Windows.Forms.DialogResult.OK)
            {
                this.CallCreateCartForm(Enums.OperationEnum.Create);

                this.VisibleCart(true, this.swivelQuantity, this.hangerBar);

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    this.cartNotExistingFlag = true;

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
                    this.CancleResult();
                }
            }
            else
            {
                this.CancleResult();
            }
        }

        private void PerformCartLeave()
        {
            if (BL.Cart.CheckHumanRedableIDExists(this.humanReadableCartID))
            {
                this.cartNotExistingFlag = true;

                int[] cartInfo = BL.CartLocation.GetCartLocation(
                            (this.humanReadableCartID));

                if (cartInfo[0] == 2)
                {
                    if (cartInfo[1] != this.customerID)
                    {
                        ActivateReportsForm objMessageForm = new ActivateReportsForm(
                            Enums.OperationEnum.Continue, 687, 148, 262, 85
                        , 343, 85, "Continue", "Cancel", 657, 37
                        , "You are trying to return a cart from a " +
                        "location other than the one to which it was last sent."
                        , Enums.MessageFormEnum.CartLocationIsOtherThanToWhichItWasLastSent
                        , 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                        {
                            this.EnableDisableButtons(true);

                            BL.EventLog.LogEntryForISCartOverride(
                                Enums.TransactionTypeEnum.ISCartOverride
                                , VC.ToString(this.txtCartID.Text), "");

                            this.btnScale.PerformClick();

                            this.btnNextCart.PerformClick();
                        }
                        else
                        {
                            this.EnableButtons(false);
                            this.SetFocus("", false);
                            this.txtCartID.Text = string.Empty;
                            //this.btnSelectCartID.Select();
                            this.VisibleCart(false, 0, false);
                            this.lblGrossNumber.Text = "0";
                            this.lblTareNumber.Text = "0";
                            this.lblNetNumber.Text = "0";
                        }

                        Cursor.Position = new Point(280, 560);
                    }
                    else
                    {
                        this.EnableDisableButtons(true);

                        this.btnScale.PerformClick();

                        this.btnNextCart.PerformClick();

                        Cursor.Position = new Point(280, 560);
                    }
                }
                else
                {
                    this.drResult = MessageBox.Show(
                        "       Current cart location is plant. Do you want to continue?"
                        , "", MessageBoxButtons.YesNo);

                    if (this.drResult == System.Windows.Forms.DialogResult.Yes)
                    {
                        this.EnableDisableButtons(true);

                        BL.EventLog.LogEntryForISCartOverride(Enums.TransactionTypeEnum.ISCartOverride
                                , VC.ToString(this.txtCartID.Text), "");

                        this.btnScale.PerformClick();

                        this.btnNextCart.PerformClick();

                        Cursor.Position = new Point(280, 560);
                    }
                    else
                    {
                        this.txtCartID.Text = string.Empty;

                        this.VisibleCart(false, 0, false);

                        this.SetBackcolorOfCartColor(false, "255,255,255");

                        this.lblTareNumber.Text = "0";
                        this.lblCartColor.Text = string.Empty;

                        this.EnableButtons(false);
                        this.SetFocus("", false);
                    }
                }
            }
        }

        /// <summary>
        /// Function will call create cart window if cart does not exists.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CallCreateCart()
        {
            this.cartNotExistingFlag = false;
            CartCreateForm objCreateCartForm = new CartCreateForm(Enums.OperationEnum.Create, this.Text.Trim());
            objCreateCartForm.HumanReadableCartID = VC.ToInt32(this.txtCartID.Text.Trim());
            objCreateCartForm.MachineReadableCartID = this.transponderCode;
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
                this.cartNotExistingFlag = false;
                this.txtCartID.Text = string.Empty;
                this.txtCartID.Select();
                this.EnableButtons(false);
            }
        }

        /// <summary>
        /// Function will cancle create cart window if cart does not exists.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CancelCreateCart()
        {
            this.cartNotExistingFlag = false;
            this.txtCartID.Text = string.Empty;
            this.txtCartID.Select();
            this.EnableButtons(false);
        }

        bool tempFlag = false;

        private void PerformLeave()
        {
            this.btnScale.Select();
            //bool colorflag = true;

            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
                {
                    //if (!this.CheckCartIsAlreadyInISList())
                    {
                        if ((this.lblCartColor.Text.Trim() != "")
                            && (this.lblCartColor.Text.Trim() != "<" + Enums.SelectAllEnum.Unknown + ">"))
                        {
                            this.EnableButtons(true);
                            this.btnScale.PerformClick();
                        }
                        else
                        {
                            this.EnableButtons(false);
                        }
                    }
                    //else
                    //{
                    //    //this.SetValueToZero();
                    //    this.EnableButtons(false);

                    //    List<Entities.Cart> objCart = new List<Entities.Cart>();
                    //    objCart = BL.Cart.CartSelectSingle(VC.ToInt32(this.txtCartID.Text.Trim()));

                    //    if ((objCart != null) && (objCart.Count > 0))
                    //    {
                    //        string customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);

                    //        //this.drResult = MessageBox.Show("Records " +
                    //        //"indicate location of Cart ID# " + objCart[0].HumanRedableCartID +
                    //        //" is currently:  " + customerName +
                    //        //" .  Ship anyway?", "", MessageBoxButtons.OKCancel);

                    //        this.drResult = MessageBox.Show("Cart ID# " + objCart[0].HumanRedableCartID +
                    //            " is currently pending IS list.", "", MessageBoxButtons.OK);

                    //        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                    //        {
                    //            this.txtCartID.Text = string.Empty;
                    //            this.txtCartID.Focus();
                    //            //this.EnableButtons(true);
                    //            //this.GetCartDetails();
                    //            //this.btnNextItem.Select();
                    //        }
                    //        else
                    //        {
                    //            //this.txtCartID.Select();
                    //        }
                    //    }
                    //}

                    this.cartNotExistingFlag = false;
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

                        this.GetCartDetails();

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
        }        

        /// <summary>
        /// Function gets cart data from database for entered cart
        /// and sets into the labels.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 24-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool OnCartIDLeave()
        {
            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                if (BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim())))
                {
                    //    this.GetCartDetails();

                    //if (CheckCartIsAlreadyInISList())
                    //{
                    //    this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
                    //            " is currently in pending IS list.", "", MessageBoxButtons.OK);
                    //    this.txtCartID.Text = string.Empty;
                    //    this.txtCartID.Focus();
                    //    this.VisibleCart(false, 0, false);
                    //}
                    //else
                    //{
                        if ((this.isTransponderKnown) || (string.IsNullOrEmpty(this.transponderCode)))
                        {
                            this.PerformLeave();
                        }
                        else
                        {
                            this.CallCreateCartForm(Enums.OperationEnum.Edit);
                            this.PerformLeave();
                        }
                    //}
                }
                else
                {
                    this.EnableButtons(false);
                    //MessageForm objMessageForm = new MessageForm(Enums.OperationEnum.Create);
                    //objMessageForm.Message = "Cart does not exist.";
                    //objMessageForm.ShowDialog();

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
            }

            return this.cartLeaveFlag;

            //bool validCart = true;

            //if ((!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            //    && (this.txtCartID.Text.Trim() != "0"))
            //{
            //    this.GetCartDetails();

            //    if (!this.tempFlag)
            //    {
            //        if (CheckCartIsAlreadyInISList())
            //        {
            //            this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
            //                    " is currently in pending IS list.", "", MessageBoxButtons.OK);
            //            this.txtCartID.Text = string.Empty;
            //            this.txtCartID.Focus();
            //            validCart = false;
            //            this.VisibleCart(false, 0, false);
            //        }
            //    }

            //    if (validCart)
            //    //else
            //    {
            //        //validCart = true;
            //        //if ((!this.isUnknownTransponder))
            //        if (this.isUnknownTransponder)
            //        {
            //            this.GetScaleWeight();

            //            //this.btnScale.Select();

            //            this.PerformCartLeave();

            //            this.GetScaleWeight();
            //        }
            //        else
            //        {
            //            //    //this.CreateCartForm();
            //            //    this.EnableButtons(false);

            //            //    bool cartExists = BL.Cart.CheckHumanRedableIDExists(VC.ToInt32(this.txtCartID.Text.Trim()));

            //            //    if (cartExists)
            //            //    {
            //            //        this.CallCreateCartForm(Enums.OperationEnum.Edit);
            //            //    }
            //            //    else
            //            //    {
            //            //        this.CallCreateCartForm(Enums.OperationEnum.Create);
            //            //    }
            //            //    //if (this.CallCreateCartForm(Enums.OperationEnum.Edit))
            //            //    {
            //            //        this.VisibleCart(true, this.swivelQuantity, this.hangerBar);

            //            //        if (this.drResult == System.Windows.Forms.DialogResult.OK)
            //            //        {
            //            //            //this.GetScaleWeight();

            //            //            //this.btnScale.PerformClick();
            //            //            //this.btnScale.Select();

            //            //            //if (this.drResult == System.Windows.Forms.DialogResult.Yes)
            //            //            //{
            //            //            //    this.btnScale.Select();
            //            //            //}
            //            //            //else
            //            //            //{
            //            //            //    this.txtCartID.Select();
            //            //            //}
            //            //        }
            //            //        else
            //            //        {
            //            //            this.cartNotExistingFlag = false;
            //            //            this.txtCartID.Select();
            //            //            this.EnableButtons(false);
            //            //        }

            //            //        this.EnableDisableButtons(true);

            //            //        BL.EventLog.LogEntryForISCartOverride(Enums.TransactionTypeEnum.ISCartOverride
            //            //                , VC.ToString(this.txtCartID.Text), "");

            //            //        //this.btnScale.Select();

            //            //        Cursor.Position = new Point(280, 560);
            //            //    }

            //            //    //this.lblWaiting.Visible = true;
            //            //    //this.lblWaiting.BackColor = Color.Black;
            //            //    //this.lblWaiting.ForeColor = Color.White;
            //            //    //this.lblWaiting.Text = "Waiting for scale...";

            //            //    this.GetScaleWeight();

            //            //    this.PerformCartLeave();

            //            //    //this.PerformScale();
            //            //    this.GetScaleWeight();
            //            //}

            //            //this.cartLeaveFlag = true;
            //            ////this.btnScale.Select();

            //            //this.btnScale.PerformClick();
            //            //this.humanReadableCartID = 0;

            //            this.EnableButtons(false);
            //            //MessageForm objMessageForm = new MessageForm(Enums.OperationEnum.Create);
            //            //objMessageForm.Message = "Cart does not exist.";
            //            //objMessageForm.ShowDialog();

            //            MessageForm objMessageForm = new MessageForm(Enums.OperationEnum.Create, 203, 148
            //           , 19, 85, 100, 85, "Create", "Cancel", 173, 37, "Cart does not exist."
            //           , Enums.MessageFormEnum.CartDoesNotExist, 75, 25, 75, 25);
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

            //            this.GetScaleWeight();

            //            //this.btnScale.Select();

            //            this.PerformCartLeave();

            //            this.GetScaleWeight();
            //        }
            //        //}
            //    }
            //    else
            //    {
            //        //this.txtCartID.Text = string.Empty;
            //        //MessageBox.Show("Please enter Cart ID#");
            //    }
            //}

            //return validCart;
        }

        /// <summary>
        /// Function gets cart details for cart entered like its tare wt and color 
        /// and sets to appropriate controls.
        /// Created By  : Suvarna S.    Date : 01-Apr-2001
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private bool GetCartDetails()
        {
            bool validColorFlag = true;

            this.humanReadableCartID = 0;

            if (this.txtCartID.Text.Trim().Length > 4)
            {
                this.humanReadableCartID = BL.Cart.GetHumanReadableCartIDFromMachineReadableCartID(
                    this.txtCartID.Text.Trim());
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

                if (this.lblCartColor.Text.Trim() != "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                {
                    if (!cartColors.Contains(this.lblCartColor.Text.Trim()))
                    {
                        ActivateReportsForm objMessageForm = new ActivateReportsForm(Enums.OperationEnum.Continue, 375, 148, 106, 85
                        , 187, 85, "Continue", "Cancel", 344, 37, "Cart color has not been assigned to this customer."
                        , Enums.MessageFormEnum.CartColorNotBeenAssignedToCustomer, 75, 25, 75, 25);
                        objMessageForm.TopMost = true;
                        objMessageForm.ShowDialog();

                        this.drResult = objMessageForm.DrResult;

                        if (this.drResult == System.Windows.Forms.DialogResult.Cancel)
                        {
                            validColorFlag = false;
                            this.txtCartID.Text = string.Empty;

                            this.VisibleCart(false, 0, false);
                            this.SetBackcolorOfCartColor(false, "255,255,255");

                            return false;
                        }
                    }

                    if (objCart[0].CurrentLocation != 1)
                    {
                        if (this.customerID != VC.ToInt32(objCart[0].CurrentCustomerID))
                        {
                            string customerName = BL.Customer.GetCustomerName(objCart[0].CurrentCustomerID);

                            this.drResult = MessageBox.Show("Cart's current location is " +
                                customerName + ", other than the customer selected.", "", MessageBoxButtons.OK);
                        }
                    }

                    if (Convert.ToBoolean(objCart[0].IsMaintenanceHold))
                    {
                        MessageBox.Show("This cart has maintenenace hold set.");
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                this.txtCartID.Select();
            }

            return validColorFlag;
        }

        /// <summary>
        /// Function checks whether cart entered for outgoing clean is already cleaned out.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>If it is already cleaned out then it returs false else returns true</returns>
        private bool CartExists()
        {
            List<Entities.IncomingSoilDetail> objIncomingSoil = new List<Entities.IncomingSoilDetail>();
            objIncomingSoil = BL.IncomingSoil.IncomingSoilDetailSelect(this.incomingSoilHeaderNumber);

            if ((objIncomingSoil != null) && (objIncomingSoil.Count > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }        

        /// <summary>
        /// Function updates the total summary for current cart.
        /// Created By  : Suvarna S.    Date : 25-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void CalculateSums()
        {
            int totalWeight = 0;

            if (this.dgvPending.Rows.Count > 0)
            {
                this.lblCurrentTotalCartsValue.Text = VC.ToString(this.dgvPending.Rows.Count);

                foreach (DataGridViewRow dgvRow in this.dgvPending.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NetWt"])))
                    {
                        totalWeight = totalWeight + VC.ToInt32(dgvRow.Cells["NetWt"].Value);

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

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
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
            this.dgvPending.Rows.RemoveAt(this.dgvPending.SelectedRows[0].Index);

            if (this.dgvPending.Rows.Count > 0)
            {
                this.btnSoilInComplete.Enabled = true;
            }
            else
            {
                this.btnSoilInComplete.Enabled = false;
            }
        }

        /// <summary>
        /// Function fills data grid view
        /// Created By  : Suvarna S.    Date : 25-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            this.GetScaleWeight();

            DataRow dtRow = this.dtPending.NewRow();
            dtRow["Seq"] = this.dgvPending.Rows.Count + 1;
            dtRow["CustomerDivision"] = this.division;
            dtRow["HumanReadableCartID"] = this.txtCartID.Text.Trim();
            dtRow["CartColor"] = this.lblCartColor.Text.Trim();
            dtRow["CartColorVisual"] = this.cartColorVisual;
            //dtRow["GrossWt"] = this.lblGrossNumber.Text.Trim();
            dtRow["GrossWt"] = this.tempGrossWt;
            dtRow["TareWt"] = this.lblTareNumber.Text.Trim();
            dtRow["NetWt"] = this.lblNetNumber.Text.Trim();
            dtRow["CustomerDivisionID"] = this.divisionID;
            dtRow["DateTimeProcessed"] = DateTime.Now;

            this.dtPending.Rows.Add(dtRow);

            DataView dvSort = this.dtPending.DefaultView;
            dvSort.Sort = "Seq DESC";
            this.dtPending = dvSort.ToTable();

            this.dgvPending.DataSource = this.dtPending;

            foreach (DataGridViewRow row in this.dgvPending.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["CartColorVisual"].Value)))
                {
                    row.Cells["CartColor"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                               Classes.Common.ToHexColor(VC.ToString(row.Cells["CartColorVisual"].Value)));

                    System.Drawing.Color clrContras = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                          Classes.Common.ToHexColor(VC.ToString(row.Cells["CartColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ? Color.White : Color.Black);

                    row.Cells["CartColor"].Style.ForeColor = foreColor;
                }
            }

            //this.lblWaiting.Visible = true;
            //this.lblWaiting.BackColor = Color.Green;
            //this.lblWaiting.ForeColor = Color.White;
            //this.lblWaiting.Text = "Remove cart from scale";
            //this.btnNextCart.Select();

            //this.timerReadScaleWeight.Enabled = true;
        }

        /// <summary>
        /// Function makes entry in event log.
        /// Created By  : Suvarna S.    Date : 01-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InsertEventlog(string id)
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
                " Pickup Number - " + this.incomingSoilHeaderNumber + " " +
                " Pickup Date - " + this.dtpPickupDate.Text.Trim() + " " +
                " Customer - " + this.btnSelectCustomer.Text.Trim() + " " +
                " Division - " + this.btnSelectCustomerDivision.Text.Trim() + " " +
                " Pickup Time - " + this.cboPickupTimeHrs.Text.Trim() + ":" + 
                    this.cboPickupTimeMins.Text.Trim() + " " + this.cboPickupTimeAmPm.Text.Trim() +
                " Carts Left Behind - " + this.txtCartsLeftBehind.Text.Trim() + " " +
                " Weighmaster - " + this.cboWeighmaster.SelectedValue + " " +
                " Driver - " + this.cboDriver.SelectedValue + " " +
                " Cart ID# - " + this.txtCartID.Text.Trim() + " " +
                " Machine readable Cart ID#" + this.transponderCode + " " +
                " Gross wt. - " + this.lblGrossNumber.Text.Trim() + " " +
                " Tare wt. - " + this.lblTareNumber.Text.Trim() + " " +
                " Net wt. - " + this.lblNetNumber.Text.Trim() + " " +
                " Cart color - " + this.lblCartColor.Text.Trim();

            BL.EventLog.EventLogInsert(objEventLog);
        }

        private bool ValidatePickupInfo()
        {
            bool validateFlag = true;

            if ((this.customerID == 0) && (string.IsNullOrEmpty(VC.ToString(this.customerID))))
            {
                validateFlag = false;
            }

            if (validateFlag)
            {
                if ((this.divisionID == 0) && (string.IsNullOrEmpty(VC.ToString(this.divisionID))))
                {
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                if ((this.weightmasterID == 0) && (string.IsNullOrEmpty(VC.ToString(this.weightmasterID))))
                {
                    validateFlag = false;
                }
            }

            if (validateFlag)
            {
                if ((this.driverID == 0) && (string.IsNullOrEmpty(VC.ToString(this.driverID))))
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
                if (VC.ToString(this.cboPickupTimeHrs.Text.Trim()) == "00")
                {
                    validateFlag = false;
                }
            }

            return validateFlag;
        }

        private bool CheckCartData()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                validFlag = false;
            }

            if (validFlag)
            {
                if ((this.lblCartColor.Text == "<" + VC.ToString(Enums.SelectAllEnum.Unknown) + ">")
                    && (this.lblCartColor.Text.Trim() != ""))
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
                else
                {
                    validFlag = false;
                }
            }

            return validFlag;
        }

        private void PerformScale()
        {
            this.GetScaleWeight();

            //if ((this.grossWeight == 0) && (!string.IsNullOrEmpty(this.txtCartID.Text.Trim())))
            //{
            //    this.lblWaiting.Visible = true;
            //    this.lblWaiting.BackColor = Color.Black;
            //    this.lblWaiting.ForeColor = Color.White;
            //    this.lblWaiting.Text = "Waiting for scale...";
            //}
            //else if ((this.grossWeight == 0) && (string.IsNullOrEmpty(this.txtCartID.Text.Trim())))
            //{
            //    this.lblWaiting.Visible = true;
            //    this.lblWaiting.BackColor = Color.Blue;
            //    this.lblWaiting.ForeColor = Color.White;
            //    this.lblWaiting.Text = "Place cart on scale...";
            //}
            //else if ((this.grossWeight >= -5) && (this.grossWeight <= 5))
            //{
            //    this.lblWaiting.Visible = true;
            //    this.lblWaiting.BackColor = Color.Yellow;
            //    this.lblWaiting.ForeColor = Color.Black;
            //    this.lblWaiting.Text = "Waiting for scale to read zero";
            //    this.btnNextCart.Select();
            //}
            //else if (this.grossWeight > 5)
            //{
            //    //this.lblWaiting.Visible = true;
            //    //this.lblWaiting.BackColor = Color.Green;
            //    //this.lblWaiting.ForeColor = Color.White;
            //    //this.lblWaiting.Text = "Remove cart from scale";
            //    //this.btnNextCart.Select();
            //}
        }


        #endregion Functions

        #region Functions to read cart id
        
        /// <summary>
        /// Function opens enter scale form.
        /// Gets the gross wt entered and does necessary operations on this form.
        /// Created By  : Suvarna S.    Date : 23-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnScaleClick(bool isManual)
        {
            if (!isManual)
            {
                this.GetScaleWeight();
            }

            //MessageBox.Show("Gross Wt : " + this.grossWeight);
            //if (this.grossWeight == 0)
            //{
                //this.GetScaleWeightManually();
                //MessageBox.Show("Gross Wt : " + this.grossWeight);
            //}

            if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
            {
                if (this.grossWeight != 0)
                {
                    if (this.grossWeight == VC.ToInt32(this.lblTareNumber.Text.Trim()))
                    {
                        this.PerformInsertIfGrossWtIsGreaterThanTareWt();
                    }
                    else
                    {
                        this.PerformScaleClick();
                        
                        //this.btnSelectCartID.Select();
                    }
                }
                this.btnNextCart.Focus();
                this.btnNextCart.PerformClick();

                this.preservedGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());
            }
            else
            {
                this.PerformScale();
                //this.btnSelectCartID.Select();
                this.txtCartID.Select();
            }
        }
       

        /// <summary>
        /// This is done to avoid cross threading exception.
        /// Created By  : Suvarna S.    Date : 16-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>  
        public void InfoMessageCartID(String info)
        {
            if (txtCartID.InvokeRequired)
            {
                string data = serialPort.ReadLine();

                InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
                txtCartID.Invoke(method, new object[] { info });
            }

            if ((info != "0") && (VC.ToInt32(info) != 10000))
            {
                txtCartID.Text = info;
            }
            else
            {
                txtCartID.Text = string.Empty;
            }

            this.txtCartID.Select();

            //if (txtCartID.InvokeRequired)
            //{
            //    string data = newSerialPort.ReadLine();

            //    InfoMessageDel method = new InfoMessageDel(InfoMessageCartID);
            //    txtCartID.Invoke(method, new object[] { info });
            //}
            //if ((!string.IsNullOrEmpty(VC.ToString(info))) && (VC.ToString(info) != "0"))
            //{
            //    txtCartID.Text = info;
            //}
            //else
            //{
            //    txtCartID.Text = string.Empty;
            //}

            //this.txtCartID.Select();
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
            this.cboPickupTimeHrs.Text = arrayValues[0];
            this.cboPickupTimeMins.Text = arrayValues[1];
            this.cboPickupTimeAmPm.Text = arrayValues[2];
        }

        #endregion Functions to read cart id

        #region Events
        int rfidCounter = 0;

        private void IncomingSoilForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
                
                this.InsertEventlog("IncomingSoilForm_Load");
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
                this.OnSelectCustomerClick(sender, e);

                this.InsertEventlog("btnSelectCustomer_Click");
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

                this.InsertEventlog("btnSelectCustomerDivision_Click");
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
                    this.OnCartIDClick();                    

                    this.InsertEventlog("btnSelectCartID_Click");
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
                //this.OnScaleClick();

                //this.InsertEventlog("btnScale_Click");
                this.OnScaleClick(false);

                this.InsertEventlog("btnScale_Click");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void btnNextCart_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (this.ValidateForm())
            //    {
            //        this.PerformNextCartClick();
            //        Cursor.Position = new Point(360, 665);
            //    }

            //    this.InsertEventlog("btnNextCart_Click");
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}

            try
            {
                //if (this.ValidatePUTime())
                //{
                    if (this.ValidateForm())
                    {
                        if (ValidatePUTime())
                        {
                            //if (!this.CheckCartIsAlreadyInISList())
                            //{
                                this.InsertEventlog("btnNextCart_Click");

                                //this.timerReadScaleWeight.Enabled = true;
                                //this.GetScaleWeight();
                                int tempTime = grossWeight;

                                //this.GetScaleWeight();
                                int newTempTime = grossWeight;

                                if (tempTime == newTempTime)
                                {
                                    //this.grossWeight = 400;
                                    //if (this.grossWeight == 0)
                                    if (this.tempGrossWt == 0)
                                    {
                                        this.drResult = MessageBox.Show("                    " +
                                            "This cart is empty", "", MessageBoxButtons.OKCancel);

                                        if (this.drResult == System.Windows.Forms.DialogResult.OK)
                                        {
                                            this.FillGrid();

                                            // Next outgoing clean cart setting
                                            this.NextCartSettings();

                                            this.CalculateSums();

                                            Cursor.Position = new Point(280, 560);

                                            this.EnableButtons(false);
                                            this.SetFocus("", false);
                                        }
                                    }
                                    else
                                    {
                                        this.FillGrid();

                                        // Next outgoing clean cart setting
                                        this.NextCartSettings();

                                        this.CalculateSums();

                                        this.EnableButtons(false);
                                        this.SetFocus("", false);
                                    }


                                    this.SetGrid();

                                    this.PerfromAfterCustomeSelect(sender, e);



                                    //this.PerformScale();
                                    //this.timerReadScaleWeight.Enabled = true;

                                    this.lblGrossNumber.Text = "0";
                                    this.lblTareNumber.Text = "0";
                                    this.lblNetNumber.Text = "0";



                                    // Temp comment
                                    //this.timerReadScaleWeight.Enabled = true;

                                    // Temp comment before removing timer 06-Dec-2011
                                    //this.timerReadScaleWeight.Enabled = true;

                                    //this.txtCartID.Select();

                                    // Temp comment before removing timer 06-Dec-2011
                                    //this.lblWaiting.Visible = true;
                                    this.lblWaiting.BackColor = Color.Green;
                                    this.lblWaiting.ForeColor = Color.White;
                                    this.lblWaiting.Text = "Remove cart from scale";

                                    tempFlag = true;
                                }

                                this.transponderCode = string.Empty;
                                this.lblRFIDCode.Text = string.Empty;

                                // Comment when timer was removed 05-Dec-2011
                                //this.timerReadRFIDCode.Enabled = true;

                                //this.lblGo.Visible = true;
                                //this.lblGo.Text = "Go...";
                                this.btnSelectCartID.Enabled = true;
                                this.btnSelectCartID.Select();
                                this.lblRFIDCode.Text = "";
                                //this.txtCartID.Select();

                                //this.btnSelectCartID.PerformClick();
                            //}
                            //else
                            //{
                            //    this.drResult = MessageBox.Show("Cart ID# " + this.txtCartID.Text.Trim() +
                            //        " is currently in pending IS list.", "", MessageBoxButtons.OK);

                            //    if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            //    {
                            //        this.txtCartID.Text = string.Empty;
                            //        this.txtCartID.Focus();
                            //        //this.EnableButtons(true);
                            //        //this.GetCartDetails();
                            //        //this.btnNextItem.Select();
                            //    }
                            //    else
                            //    {
                            //        //this.txtCartID.Select();
                            //    }
                            //}
                        }
                        else
                        {
                            MessageBox.Show("Please check pickup date and time");
                            this.cboPickupTimeHrs.Select();
                        }
                    }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        

        //private void PerformScale()
        //{
        //    this.GetScaleWeight();

        //    this.GetScaleWeight();

        //    if (this.grossWeight == 0)
        //    {
        //        //this.GetScaleWeightManually();
        //    }

        //    if ((this.grossWeight == 0) && (!string.IsNullOrEmpty(this.txtCartID.Text)))
        //    {
        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Black;
        //        this.lblWaiting.Text = "Waiting for scale...";
        //    }
        //    if ((this.grossWeight == 0) && (string.IsNullOrEmpty(this.txtCartID.Text)))
        //    {
        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Blue;
        //        this.lblWaiting.Text = "Place cart on scale...";
        //    }
        //    else if ((this.grossWeight >= -5) && (this.grossWeight <= 5))
        //    {
        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Yellow;
        //        this.lblWaiting.Text = "Waiting for scale to read zero";
        //        this.btnNextCart.Select();
        //    }
        //    else if (this.grossWeight > 5)
        //    {
        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Green;
        //        this.lblWaiting.Text = "Remove cart from scale";
        //        this.btnNextCart.Select();
        //    }
        //    else
        //    {
        //        this.lblWaiting.Visible = true;
        //        this.lblWaiting.BackColor = Color.Yellow;
        //        this.lblWaiting.Text = "Waiting for scale to read zero";
        //        this.btnNextCart.Select();
        //    }
        //}

        private void btnSoilInComplete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cboWeighmaster.SelectedIndex == 0)
                {
                    Classes.Common.ShowMessage("Please select weighmaster.");                    
                    this.cboWeighmaster.Focus();
                    return;
                }

                if (this.cboDriver.SelectedIndex == 0)
                {
                    Classes.Common.ShowMessage("Please select driver.");                    
                    this.cboDriver.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(this.txtCartsLeftBehind.Text.Trim()))
                {
                    Classes.Common.ShowMessage("Please enter carts left behind.");                    
                    this.txtCartsLeftBehind.Focus();
                    return;
                }

                this.OnSoilInCompleteClick();

                this.InsertEventlog("btnSoilInComplete_Click");

                //this.timerReadRFIDCode.Enabled = false;
                // Temp comment before removing timer 06-Dec-2011
                //this.timerReadScaleWeight.Enabled = false;

                MessageBox.Show("Soil in is complete. The application will get restart in few moments.", "", MessageBoxButtons.OK);                

                Application.Exit();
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

                this.InsertEventlog("btnClose_Click");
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

                //this.timerReadScaleWeight.Enabled = true;

                this.InsertEventlog("btnCancel_Click");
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
                //this.GetCartDetails();

                if (!this.cartLeaveFlag)
                {
                    if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                    {
                        if (GetCartDetails())
                        {
                            //if (!this.cartLeaveFlag)
                            {
                                this.OnCartIDLeave();
                            }

                            if (this.btnNextCart.Enabled)
                            {
                                Cursor.Position = new Point(440, 665);
                            }
                        }
                        else
                        {
                            this.CallCreateCartForm(Enums.OperationEnum.Edit);
                            this.GetCartDetails();
                            
                            Cursor.Position = new Point(635, 595);

                            if (this.drResult == System.Windows.Forms.DialogResult.OK)
                            {
                                if (this.lblCartColor.Text != "<Unknown>")
                                {
                                    this.EnableButtons(true);
                                }
                                else
                                {
                                    this.EnableButtons(false);
                                }
                            }
                            else
                            {
                                this.EnableButtons(false);
                            }
                        }

                        this.InsertEventlog("txtCartID_Leave");
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

                //try
                //{
                //if (!this.cartLeaveFlag)
                //{
                //    if (this.OnCartIDLeave())
                //    {


                //        //this.btnScale.Select();

                //        //this.btnScale_Click(sender, e);
                //        //this.btnScale.PerformClick();
                //        //this.btnScale.Select();
                //        this.btnNextCart_Click(sender, e);
                //        this.InsertEventlog("txtCartID_Leave");

                //        //Temp comment
                //        this.timerReadScaleWeight.Enabled = true;                        
                //        this.cartLeaveFlag = true;
                //    }
                //}
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }       

        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(this.txtCartID.Text))
                {
                    if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                    {
                        if (!this.cartNotExistingFlag)
                        {
                            this.lblCartColor.Text = string.Empty;
                            this.VisibleCart(false, 0, false);
                            this.SetBackcolorOfCartColor(false, "255,255,255");

                            this.cartLeaveFlag = false;
                            this.OnCartIDLeave();
                        }
                    }
                }
                else
                {
                    if (e.KeyCode != Keys.Tab)
                    {
                        if (e.KeyCode == Keys.Enter)
                        {
                            this.EnableButtons(false);
                            MessageBox.Show("Please enter Cart ID#");
                        }
                    }
                }

                this.InsertEventlog("txtCartID_KeyDown");

                //if (!string.IsNullOrEmpty(this.txtCartID.Text))
                //{
                //    //if (!cartLeaveFlag)
                //    {
                //        if ((e.KeyCode == Keys.Enter) || (e.KeyCode == Keys.Tab))
                //        {
                //            if (!this.cartNotExistingFlag)
                //            {
                //                this.lblCartColor.Text = string.Empty;
                //                this.VisibleCart(false, 0, false);
                //                this.SetBackcolorOfCartColor(false, "255,255,255");
                //                this.cartLeaveFlag = false;
                //                //this.OnCartIDLeave(); 
                //            }
                //        }
                //    }
                //    //else
                //    {
                //        //btnScale.Select();
                //    }
                //}
                //else
                //{
                //    if (e.KeyCode != Keys.Tab)
                //    {
                //        if (e.KeyCode == Keys.Enter)
                //        {
                //            this.EnableButtons(false);
                //            MessageBox.Show("Please enter Cart ID#");
                //        }
                //    }
                //}

                //this.InsertEventlog("txtCartID_KeyDown");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

            //try
            //{
            //    if (e.KeyCode == Keys.Enter)
            //    {
            //        this.cartLeaveFlag = false;
            //        this.txtCartID_Leave(sender, e);
            //    }

            //    if (e.KeyCode == Keys.Tab)
            //    {
            //        if (!this.cartNotExistingFlag)
            //        {
            //            this.cartLeaveFlag = false;
            //            this.txtCartID_Leave(sender, e);
            //        }
            //    }

            //    this.InsertEventlog("txtCartID_KeyDown");
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void txtCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.lblCartID.Text = this.txtCartID.Text;

                this.errorProvider.SetError(this.txtCartID, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void IncomingSoilForm_KeyDown(object sender, KeyEventArgs e)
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

                    case Keys.Tab:
                        this.cartLeaveFlag = false;
                        this.OnCartIDLeave();
                        break;

                    default:
                        break;
                }

                this.InsertEventlog("IncomingSoilForm_KeyDown");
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

                        // Comment when timer was removed 05-Dec-2011
                        //this.timerReadRFIDCode.Enabled = false;
                    }
                }

                this.InsertEventlog("dgvPending_CellClick");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtCartID_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13) e.Handled = true;

                this.InsertEventlog("txtCartID_KeyPress");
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
                    this.weightmasterID = VC.ToInt32(this.cboWeighmaster.SelectedValue);
                }
                else
                {
                    this.weightmasterID = TenderCareInformationSystemForm.UserID;
                }

                this.InsertEventlog("cboWeighmaster_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private bool ValidatePUTime()
        {
            bool validateFlag = true;

            if (!string.IsNullOrEmpty(this.cboPickupTimeHrs.Text.Trim()))
            {
                DateTime dtForHrsBefore = DateTime.Now.AddHours(-4);
                DateTime dtForHrsLater = DateTime.Now.AddHours(4);

                string dtBefore = dtForHrsBefore.ToString("MM/dd/yyyy H:mm");
                string dtAfter = dtForHrsLater.ToString("MM/dd/yyyy H:mm");

                string dtPickupTime = Convert.ToDateTime(this.dtpPickupDate.Text + " " + this.cboPickupTimeHrs.Text.Trim() + ":" +
                           this.cboPickupTimeMins.Text.Trim() + " " + this.cboPickupTimeAmPm.Text.Trim()).ToString("MM/dd/yyyy H:mm");
                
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

            return validateFlag;
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboDriver.Items.Count > 0)
                {
                    this.driverID = VC.ToInt32(this.cboDriver.SelectedValue);
                }
                else
                {
                    this.driverID = TenderCareInformationSystemForm.UserID;
                }

                //this.txtCartID.Focus();
                this.btnSelectCartID.Enabled = true;
                this.btnSelectCartID.Select();
                this.InsertEventlog("cboDriver_SelectionChangeCommitted");

                //if (this.cboDriver.Items.Count > 0)
                //{                    
                //    ////this.timerCartID.Enabled = true;

                    
                //    //this.timerReadRFIDCode.Enabled = true;
                //    //this.timerReadScaleWeight.Enabled = true;

                //    this.driverID = VC.ToInt32(this.cboDriver.SelectedValue);

                //    ////this.txtCartID.Select();
                //    //this.txtCartsLeftBehind.Select();

                //    if (this.ValidatePUTime())
                //    {


                //        if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                //        {
                //            this.btnScale.PerformClick();
                //        }

                //        this.GetScaleWeight();





                //        //this.btnSelectCartID.PerformClick();

                //        ////this.btnSelectCartID.PerformClick();



                //        this.lblWaiting.Visible = true;
                //        this.lblWaiting.BackColor = Color.Blue;
                //        this.lblWaiting.Text = "Place cart on scale...";
                //        this.tempFlag = false;


                //        //this.timerReadRFIDCode.Enabled = true;
                //        //this.timerReadRFIDCode.Enabled = true;

                //        ////this.lblWaiting.Visible = true;
                //        ////this.lblWaiting.BackColor = Color.Blue;
                //        ////this.lblWaiting.Text = "Please enter Cart ID#";


                //        //if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()))
                //        //{
                //        //    this.btnScale.PerformClick();
                //        //}
                //        //else
                //        //{
                //        //    this.txtCartID.Select();
                //        //}


                //        //this.PerformScale();

                //        // Temp comment before removing timer 06-Dec-2011
                //        //this.timerReadScaleWeight.Enabled = true;
                //        //this.timer1.Enabled = true;
                //        this.GetScaleWeight();

                //        this.btnSelectCartID.Select();

                //        // Comment when timer was removed 05-Dec-2011
                //        //this.timerReadRFIDCode.Enabled = true;

                //        this.btnSelectCartID.PerformClick();
                //        this.InsertEventlog("cboDriver_SelectionChangeCommitted");
                //    }
                //    else
                //    {
                //        MessageBox.Show("Please check pickup date and time");
                //        this.cboPickupTimeHrs.Select();
                //    }

                //    //if (this.ValidatePUTime())
                //    //{
                //    //    this.timerReadRFIDCode.Enabled = true;
                //    //}
                //}

                this.btnSelectCartID.PerformClick();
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
                    this.GetScaleWeight();
                    this.btnSelectCartID.BackColor = Color.Magenta;
                }
                else
                {
                    this.GetScaleWeight();
                    this.btnSelectCartID.BackColor = Color.LightGray;
                }

                //this.InsertEventlog("btnSelectCartID_EnabledChanged");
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

                this.InsertEventlog("btnScale_EnabledChanged");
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

                this.InsertEventlog("btnNextCart_EnabledChanged");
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

                this.InsertEventlog("btnSoilInComplete_EnabledChanged");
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

                this.InsertEventlog("btnClose_EnabledChanged");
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

                this.InsertEventlog("btnCancel_EnabledChanged");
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

                this.InsertEventlog("rdoPickupTime1_CheckedChanged");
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

                this.InsertEventlog("rdoPickupTime2_CheckedChanged");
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

                this.InsertEventlog("rdoPickupTime3_CheckedChanged");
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
                this.rdoPickupTimeCustom.Checked = true;

                this.InsertEventlog("cboPickupTimeHrs_SelectionChangeCommitted");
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
                this.rdoPickupTimeCustom.Checked = true;

                this.InsertEventlog("cboPickupTimeMins_SelectionChangeCommitted");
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
                this.rdoPickupTimeCustom.Checked = true;

                this.InsertEventlog("cboPickupTimeAmPm_SelectionChangeCommitted");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void lblCartColor_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty((lblCartColor.Text.Trim())))
                {
                    lblCartColor.BackColor = System.Drawing.ColorTranslator.FromHtml(string.Empty);
                }
                this.rdoPickupTimeCustom.Checked = true;

                this.InsertEventlog("lblCartColor_TextChanged");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }   

        private void dtpPickupDate_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                this.ValidateDate();

                this.InsertEventlog("dtpPickupDate_Validating");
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

        private void ManualWeightEntry()
        {
            //if (this.grossWeight == 0)
            //{
            //    this.GetScaleWeightManually();
            //}

            //if (this.drResult != System.Windows.Forms.DialogResult.Cancel)
            //{
            //    if (this.preserveredGrossWt == this.grossWeight)
            //    {
            //        this.drResult = MessageBox.Show("Attn: Weighmaster:  " + this.linenItemName +
            //            " Items cannot have zero weight. Please reprocess Cart", "", MessageBoxButtons.OK);

            //        if (this.drResult == System.Windows.Forms.DialogResult.OK)
            //        {
            //            this.dgvItemsList.Rows.Clear();
            //            this.grossWeight = 0;
            //            this.preserveredGrossWt = 0;
            //            this.lblGrossNumber.Text = "0";
            //            this.lblNetNumber.Text = "0";
            //        }
            //    }
            //    else
            //    {
            //        if (this.grossWeight != 0)
            //        {
            //            if (this.grossWeight >= VC.ToInt32(this.lblTareNumber.Text.Trim())
            //                    && (this.dgvItemsList.Rows.Count == 0))
            //            {
            //                this.PerformInsertIfGrossWtIsGreaterThanTareWt();
            //            }
            //            else
            //            {
            //                if (this.dgvItemsList.Rows.Count >= 1)
            //                {
            //                    int selectedIndex = this.dgvItemsList.SelectedRows[0].Index;

            //                    if (this.billingMethod == 1)
            //                    {
            //                        if (this.IsWeightReasonable())
            //                        {
            //                            this.CalculateQuantity();
            //                            this.PerformScaleClick(selectedIndex);
            //                        }
            //                        else
            //                        {
            //                            this.lblGrossNumber.Text = "0";
            //                        }
            //                    }
            //                    else
            //                    {
            //                        this.CalculateQuantity();
            //                        this.PerformScaleClick(selectedIndex);
            //                    }

            //                    foreach (DataGridViewRow dgvRow in this.dgvItemsList.Rows)
            //                    {
            //                        dgvRow.Cells["Scaled"].Value = "1";
            //                    }
            //                }
            //                else
            //                {
            //                    if (this.IsWeightReasonable())
            //                    {
            //                        this.PerformScaleClick(0);
            //                    }
            //                }
            //            }

            //            this.scaleClickFlag = true;
            //        }
            //        //else
            //        //{
            //        //    this.GetScaleWeightManually();
            //        //}
            //    }

            //    this.scaleClickFlag = true;
            //}
            //else
            //{
            //    this.scaleClickFlag = false;
            //}

            //this.preserveredGrossWt = VC.ToInt32(this.lblGrossNumber.Text.Trim());
        }

        private void btnManualWtEntry_Click(object sender, EventArgs e)
        {
            try 
	        {
                //this.GetScaleWeightManually();

                ////this.PerformScale();

                //this.InsertEventlog("btnManualWtEntry_Click");

                //this.PerformScale();
                this.grossWeight = 0;
                this.GetScaleWeightManually();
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

                this.InsertEventlog("btnManualWtEntry_EnabledChanged");
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //string transponderCode = string.Empty;
        bool isUnknownTransponder = false;
        bool transponderCodeIsKnown = false;
        string transponderCodeNew = string.Empty;
        bool transponderAssinged = true;
        bool isReading = false;

        private string ReadCode()
        {
            string data = string.Empty;

            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    //serialPort = new SerialPort(port, 9600, Parity.None, 8);

                    //serialPort.Open();

                    //data = serialPort.ReadLine();

                    int humanReadableCartID = 0;

                    data = "ABCD124449";
                    
                    this.transponderCode = data;

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

                    if (isCodeValid)
                    {

                        if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
                        }

                        this.InfoMessageCartID(VC.ToString(humanReadableCartID));

                        this.txtCartID.Focus();

                        if (humanReadableCartID != 0)
                        {
                            this.isUnknownTransponder = false;
                            this.OnCartIDLeave();
                        }
                        else
                        {
                            MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.Select();
                            this.isUnknownTransponder = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnSelectCartID.Enabled = true;                        
                        this.btnSelectCartID.Select();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            //try
            //{
            //    if (string.IsNullOrEmpty(this.transponderCode))
            //    {
            //        // Get port name
            //        string port = BL.SystemSettings.SystemSettingsSelectValue(
            //            VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID));

            //        if (!string.IsNullOrEmpty(port))
            //        {
            //            if (newSerialPort != null)
            //            {
            //                if (newSerialPort.IsOpen)
            //                {
            //                    newSerialPort.Close();
            //                }
            //            }

            //            newSerialPort = new SerialPort(port, 9600, Parity.None, 8);

            //            this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " Before Port open(). Transponder code is : " + this.transponderCode);
            //            //newSerialPort.ReadTimeout = 10000;
            //            //newSerialPort.WriteTimeout = 10000;

            //            newSerialPort.Open();

            //            this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " Before ReadLine(). Transponder code is : " + this.transponderCode);

            //            data = newSerialPort.ReadLine();
            //            //data = "ABCD123456";
            //            this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " After ReadLine()");

            //            if (!string.IsNullOrEmpty(data))
            //            {
            //                this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " Before IsCodeValid(). Transponder code is : " + this.transponderCode);

            //                bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

            //                this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " After IsCodeValid(). Transponder code is : " + this.transponderCode);

            //                if (!isCodeValid)
            //                {
            //                    this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " If Not IsCodeValid(). Transponder code is : " + this.transponderCode);
            //                    data = string.Empty;
            //                    MessageBox.Show("Transponder code invalid. Try again.");
            //                    this.btnSelectCartID.Select();
            //                }
            //                else
            //                {
            //                    // Comment when timer was removed 05-Dec-2011
            //                    //this.timerReadRFIDCode.Enabled = false;
            //                    this.transponderCode = data.TrimEnd('\r');
            //                    this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " After assinging transponder code. Transponder code is : " + this.transponderCode);
            //                }

            //                this.lblRFIDCode.Text = data;
            //                this.lblRFIDCode1.Text = data;
            //            }
            //            else
            //            {
            //                this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " data is null. Transponder code is : " + this.transponderCode);
            //                data = string.Empty;
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Please specify port name in System Settings.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    this.InsertEventlog(ex + " Count - " + rfidCounter + " " + DateTime.Now + " From ReadCode()");
            //}
            //finally
            //{
            //    if (newSerialPort != null)
            //    {
            //        if (newSerialPort.IsOpen)
            //        {
            //            newSerialPort.Close();
            //        }
            //        newSerialPort.Dispose();
            //    }
            //}

            return data;
        }
        bool isTransponderKnown = false;
        bool cartTenThousand = false;
        /// <summary>
        /// Function checks for serial port object if its open first it closes it
        /// then creates event handler for data received event of serial port
        /// and finally opens serial port.
        /// Created By  : Suvarna S.    Date : 16-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        private void OnCartIDClick()
        {
            try
            {
                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);

                if (!string.IsNullOrEmpty(port))
                {
                    newSerialPort = new SerialPort(port, 9600, Parity.None, 8);

                    newSerialPort.Open();

                    string data = newSerialPort.ReadLine();
                    
                    //string data = "ABCDEF1234";
                    
                    this.lblRFIDCode.Text = data;

                    int humanReadableCartID = 0;

                    this.transponderCode = data;

                    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

                    if (isCodeValid)
                    {
                        if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
                        {
                            humanReadableCartID =
                                BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));

                            this.isTransponderKnown = true;
                        }

                        this.InfoMessageCartID(VC.ToString(humanReadableCartID));

                        //this.btnSelectCartID.Focus();

                        if ((humanReadableCartID != 0)
                            && (humanReadableCartID != 10000))
                        {
                            this.isTransponderKnown = true;
                            this.cartTenThousand = false;
                            this.OnCartIDLeave();
                            this.btnSelectCartID.Select();
                        }
                        else if (humanReadableCartID == 10000)
                        {
                            this.txtCartID.Focus();
                            this.txtCartID.Select();
                            this.cartTenThousand = true;
                        }
                        else
                        {
                            this.cartTenThousand = false;
                            MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.Select();
                            this.isTransponderKnown = false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Transponder code invalid. Try again.");
                        this.btnSelectCartID.Enabled = true;
                        this.GetScaleWeight();
                        this.btnSelectCartID.BackColor = Color.Magenta;
                        this.btnSelectCartID.Select();
                    }
                }
                //// Get port name
                //string port = BL.SystemSettings.SystemSettingsSelectValue(
                //    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID));

                //serialPort = new SerialPort(port, 9600, Parity.None, 8);

                //serialPort.Open();

                //string data = serialPort.ReadLine();

                //int humanReadableCartID = 0;

                //if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
                //{
                //    humanReadableCartID =
                //        BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
                //}

                //this.InfoMessageCartID(VC.ToString(humanReadableCartID));

                //this.txtCartID.Focus();

                //this.OnCartIDLeave();
            }
            catch (Exception ex)
            {
                //Classes.Common.DisplayError(ex);
                this.txtCartID.Select();
                this.lblRFIDCode.Text = string.Empty;
                throw ex;
            }
            finally
            {
                newSerialPort.Close();
            }

            //// Check if port is not null and not opened
            //if (serialPort != null)
            //{
            //    if (serialPort.IsOpen)
            //    {
            //        serialPort.Close();
            //    }
            //}

            //// Get port name
            //string portName = BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(
            //    Enums.SystemSettingsEnum.ReadMachineReadableCartID));

            //if (!string.IsNullOrEmpty(portName))
            //{
            //    serialPort = new SerialPort(portName
            //        , 9600, Parity.None, 8);
            //    serialPort.DataReceived +=
            //        new SerialDataReceivedEventHandler(this.serialPort1_DataReceived);
            //    serialPort.Open();
            //}

            //rfidCounter++;

            //string data = this.ReadCode();
            ////data = "ACAAAA1001";

            ////if (!string.IsNullOrEmpty(data))
            ////{
            ////    this.lblRFIDCode.Text = data + " Count - " + rfidCounter;

            ////    this.transponderCode = data.Trim();
            ////    this.transponderCodeNew = data.Trim();
            ////    this.lblRFIDCode.Text = data.Trim();

            ////    int tempID = 0;

            ////    if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
            ////    {
            ////        tempID =
            ////            BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
            ////        this.humanReadableCartID = tempID;
            ////        transponderAssinged = true;
            ////    }
            ////    else
            ////    {
            ////        transponderAssinged = false;
            ////    }

            ////    if ((!string.IsNullOrEmpty(VC.ToString(tempID)))
            ////        && (VC.ToString(tempID) != "0"))
            ////    {
            ////        txtCartID.Text = VC.ToString(tempID);
            ////    }
            ////    else
            ////    {
            ////        txtCartID.Text = string.Empty;
            ////    }

            ////    this.btnSelectCartID.Focus();

            ////    if ((tempID != 0) && (tempID != 10000))
            ////    {
            ////        this.transponderCodeIsKnown = true;
            ////        this.lblWaiting.Visible = true;
            ////        this.lblWaiting.BackColor = Color.Black;
            ////        this.lblWaiting.ForeColor = Color.White;
            ////        this.lblWaiting.Text = "Waiting for scale...";
            ////        //this.timerReadRFIDCode.Enabled = false;
            ////        this.timerReadScaleWeight.Enabled = false;
            ////        this.isUnknownTransponder = false;

            ////        this.OnCartIDLeave();
            ////    }
            ////    else if (tempID == 10000)
            ////    {
            ////        //this.timerReadRFIDCode.Enabled = false;
            ////        this.txtCartID.Focus();
            ////        this.txtCartID.Select();
            ////    }
            ////    else if (!transponderAssinged)
            ////    {
            ////        this.transponderCodeIsKnown = false;
            ////        this.lblWaiting.Visible = true;
            ////        this.lblWaiting.BackColor = Color.LightGray;
            ////        this.lblWaiting.ForeColor = Color.Black;
            ////        this.lblWaiting.Text = "Identify Unknown Cart...";

            ////        this.isUnknownTransponder = true;
            ////        MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            ////        this.txtCartID.Text = string.Empty;
            ////        this.txtCartID.Select();
            ////    }
            ////}
            ////else
            ////{
            ////    this.lblRFIDCode1.Text = string.Empty;
            ////}
        }
        
            //try
            //{
            //    string transponderCodeTemp = string.Empty;
               

            //    // Get port name
            //    string port = BL.SystemSettings.SystemSettingsSelectValue(
            //        VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID));

            //    if (!string.IsNullOrEmpty(port))
            //    {
            //        if (newSerialPort != null)
            //        {
            //            if (newSerialPort.IsOpen)
            //            {
            //                newSerialPort.Close();
            //            }
            //            //newSerialPort.Dispose();
            //        }

            //        newSerialPort = new SerialPort(port, 9600, Parity.None, 8);
            //        //newSerialPort.Handshake = Handshake.None;
            //        //MessageBox.Show("Opening Port : " + port);

            //        //if (newSerialPort.IsOpen)
            //        //{
            //        //    newSerialPort.Close();
            //        //}

            //        //newSerialPort.ReadTimeout = 1000;
            //        //newSerialPort.WriteTimeout = 1000;

            //        newSerialPort.Open();
            //        rfidCounter++;
            //        lblCount.Text = rfidCounter.ToString();

            //        //MessageBox.Show("IS Listening...");

            //        //MessageBox.Show("I'm here right before serial port");
            //        string data = newSerialPort.ReadLine();
            //        //string data = "ABCDEF1000";

            //        this.timerReadRFIDCode.Enabled = false;

            //        DialogResult r = MessageBox.Show("RFID code is : " + data + " Count is : " + rfidCounter);

            //        if (r == System.Windows.Forms.DialogResult.OK)
            //        {
            //            this.timerReadRFIDCode.Enabled = true;
            //        }
            //        else
            //        {
            //            this.timerReadRFIDCode.Enabled = false;
            //        }
            //        //MessageBox.Show("Now, I'm here after having read serial port");

            //        //string data = "ABCDEF1000";

            //        this.InsertEventlog(data + " Count - " + rfidCounter + " " + DateTime.Now + " After ReadLine()");
            //        this.lblRFIDCode.Text = data + " Count - " + rfidCounter ;
            //        //MessageBox.Show("Listening Done...the RFID code is : " + data);

            //        this.timerReadRFIDCode.Enabled = false;
            //        this.transponderCode = data.Trim();
            //        this.transponderCodeNew = data.Trim();
            //        this.lblRFIDCode.Text = data.Trim();
            //        transponderCodeTemp = data.Trim();

            //        //string data = "ABCD1234";
            //        bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

            //        if (isCodeValid)
            //        {
            //            int tempID = 0;
            //            //InfoMessageCartID(data);
            //            if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
            //            {
            //                tempID =
            //                    BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
            //                this.humanReadableCartID = tempID;
            //                transponderAssinged = true;
            //            }
            //            else
            //            {
            //                transponderAssinged = false;
            //            }

            //            if ((!string.IsNullOrEmpty(VC.ToString(tempID)))
            //                && (VC.ToString(tempID) != "0"))
            //            {
            //                txtCartID.Text = VC.ToString(tempID);
            //            }
            //            else
            //            {
            //                txtCartID.Text = string.Empty;
            //            }

            //            this.btnSelectCartID.Focus();


            //            if ((tempID != 0) && (tempID != 10000))
            //            {
            //                this.transponderCodeIsKnown = true;
            //                this.lblWaiting.Visible = true;
            //                this.lblWaiting.BackColor = Color.Black;
            //                this.lblWaiting.ForeColor = Color.White;
            //                this.lblWaiting.Text = "Waiting for scale...";
            //                this.timerReadRFIDCode.Enabled = false;
            //                this.timerReadScaleWeight.Enabled = false;
            //                this.isUnknownTransponder = false;

            //                this.OnCartIDLeave();
            //            }
            //            else if (tempID == 10000)
            //            {
            //                this.timerReadRFIDCode.Enabled = false;
            //                this.txtCartID.Focus();
            //                this.txtCartID.Select();
            //                //this.lblRFIDCode.Text = string.Empty;
            //            }
            //            else if (!transponderAssinged)
            //            {
            //                this.transponderCodeIsKnown = false;
            //                //this.transponderCodeAssigned = true;
            //                this.lblWaiting.Visible = true;
            //                this.lblWaiting.BackColor = Color.LightGray;
            //                this.lblWaiting.ForeColor = Color.Black;
            //                this.lblWaiting.Text = "Identify Unknown Cart...";

            //                this.isUnknownTransponder = true;
            //                MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            //                this.txtCartID.Text = string.Empty;
            //                this.txtCartID.Select();
            //            }
            //        }
            //        else
            //        {
            //            MessageBox.Show("Transponder code invalid. Try again.");
            //            this.btnSelectCartID.Select();
            //        }
            //        this.InsertEventlog(data);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Please specify port name in System Settings.");
            //    }

            //    ////this.lblTimerStatus.Text = Convert.ToString(Convert.ToBoolean(this.timerReadRFIDCode.Enabled));
            //    //string data = string.Empty;
            //    ////this.lblRFIDCode.Text = "";
            //    ////this.lblListening.Text = "Waiting...";
            //    ////Thread.Sleep(3000);

            //    //string transponderCodeTemp = string.Empty;
            //    //// Get port name
            //    //string port = BL.SystemSettings.SystemSettingsSelectValue(
            //    //    VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID));

            //    //if (!string.IsNullOrEmpty(port))
            //    //{
            //    //    //this.timerReadRFIDCode.Enabled = true;

            //    //    serialPort = new SerialPort(port, 9600, Parity.None, 8);

            //    //    //this.lblTimerStatus.Text = Convert.ToString(Convert.ToBoolean(this.timerReadRFIDCode.Enabled));
            //    //    //this.lblListening.Text = "Opening " + port;
            //    //    MessageBox.Show("Opening Port : " + port); 
            //    //    serialPort.Open();

            //    //    //Thread.Sleep(10000);

            //    //    //this.lblTimerStatus.Text = Convert.ToString(Convert.ToBoolean(this.timerReadRFIDCode.Enabled));
            //    //    //this.lblListening1.Text = "Setting timeout";
            //    //    MessageBox.Show("Setting timeout");
            //    //    serialPort.ReadTimeout = 10000;
            //    //    serialPort.WriteTimeout = 10000;
            //    //    //Thread.Sleep(10000);

            //    //    this.lblTimerStatus.Text = Convert.ToString(Convert.ToBoolean(this.timerReadRFIDCode.Enabled));
            //    //    //this.lblListening2.Text = "IS Listening...";
            //    //    MessageBox.Show("IS Listening...");
            //    //    data = serialPort.ReadLine();
            //    //    this.InsertEventlog(data + "After ReadLine()");
            //    //    this.lblRFIDCode.Text = data;
            //    //    //Thread.Sleep(10000);

            //    ////    //data = "";
            //    ////    //string data = "";
            //    ////    this.InsertEventlog(data + "After ReadLine()");
            //    ////    //string data = "ABCD123456";
            //    ////    //this.lblRFIDCode.Text = data;

            //    ////    //this.timerReadRFIDCode.Enabled = false;
            //    ////    this.transponderCode = data.Trim();
            //    ////    this.transponderCodeNew = data.Trim();
            //    ////    //this.lblRFIDCode.Text = data.Trim();
            //    ////    transponderCodeTemp = data.Trim();




            //    ////    //string data = "ABCD1234";
            //    ////    bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

            //    ////    this.InsertEventlog(data + "After isCodeValid");

            //    ////    if (isCodeValid)
            //    ////    {
            //    ////        this.InsertEventlog(data + "If Code is Valid");
            //    ////        if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
            //    ////        {
            //    ////            humanReadableCartID =
            //    ////                BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
            //    ////        }


            //    ////        //InfoMessageCartID(humanReadableCartID.ToString());
            //    ////        if ((!string.IsNullOrEmpty(VC.ToString(humanReadableCartID))) 
            //    ////            && (VC.ToString(humanReadableCartID) != "0"))
            //    ////        {
            //    ////            txtCartID.Text = VC.ToString(humanReadableCartID);
            //    ////        }
            //    ////        else
            //    ////        {
            //    ////            txtCartID.Text = string.Empty;
            //    ////        }

            //    ////        this.InsertEventlog(data);
            //    ////        this.btnSelectCartID.Focus();

            //    ////        if (humanReadableCartID != 0)
            //    ////        {
            //    ////            this.transponderCodeIsKnown = true;
            //    ////            this.lblWaiting.Visible = true;
            //    ////            this.lblWaiting.BackColor = Color.Black;
            //    ////            this.lblWaiting.ForeColor = Color.White;
            //    ////            this.lblWaiting.Text = "Waiting for scale...";
            //    ////            //this.timerReadRFIDCode.Enabled = false;
            //    ////            //this.timerReadScaleWeight.Enabled = false;
            //    ////            this.isUnknownTransponder = false;

            //    ////            this.OnCartIDLeave();
            //    ////        }
            //    ////        else if (!transponderAssinged)
            //    ////        {
            //    ////            this.transponderCodeIsKnown = false;
            //    ////            this.transponderCodeAssigned = true;
            //    ////            this.lblWaiting.Visible = true;
            //    ////            this.lblWaiting.BackColor = Color.LightGray;
            //    ////            this.lblWaiting.ForeColor = Color.Black;
            //    ////            this.lblWaiting.Text = "Identify Unknown Cart...";

            //    ////            this.isUnknownTransponder = true;
            //    ////            MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            //    ////            this.txtCartID.Text = string.Empty;
            //    ////            this.txtCartID.Select();
            //    ////        }
            //    ////    }
            //    ////    else
            //    ////    {
            //    ////        if ((!string.IsNullOrEmpty(VC.ToString(humanReadableCartID)))
            //    ////            && (VC.ToString(humanReadableCartID) != "0"))
            //    ////        {
            //    ////            this.timerReadRFIDCode.Enabled = false;
            //    ////            this.InsertEventlog(data + "If Code is not Valid");
            //    ////            MessageBox.Show("Transponder code invalid. Try again.");
            //    ////        }

            //    ////        this.lblRFIDCode.Text = "";
            //    ////        this.lblListening.Text = "Waiting...";
            //    ////        this.timerReadRFIDCode.Enabled = true;
            //    ////        Thread.Sleep(3000);
            //    ////        //this.btnSelectCartID.Select();
            //    ////    }

            //    ////    //if (!string.IsNullOrEmpty(data))
            //    ////    //{

            //    ////    //    this.lblRFIDCode.Text = data;
            //    ////    //    this.lblListening.Text = "Listening...";
            //    ////    //    this.timerReadRFIDCode.Enabled = true;
            //    ////    //    Thread.Sleep(5000);
            //    ////    //}
            //    ////    //else
            //    ////    //{

            //    ////    //    this.lblRFIDCode.Text = "";
            //    ////    //    this.lblListening.Text = "Waiting...";
            //    ////    //    this.timerReadRFIDCode.Enabled = true;
            //    ////    //    Thread.Sleep(5000);
            //    ////    //}
            //    //}
            //    //else
            //    //{
            //    //    this.timerReadRFIDCode.Enabled = false;
            //    //    this.timerReadScaleWeight.Enabled = false;
            //    //    MessageBox.Show("Please specify port name in System Settings.");
            //    //}
            //}
            //catch (Exception ex)
            //{
            //    this.InsertEventlog(ex.ToString());
            //    //Classes.Common.DisplayError(ex);
            //    Classes.ErrorHandler.LogExceptionToDataBase(ex);
            //    //this.txtCartID.Select();
            //    this.isUnknownTransponder = false;
            //    this.transponderCode = string.Empty;
            //    this.transponderCodeIsKnown = true;
            //    this.lblRFIDCode.Text = "";
               
            //}
            //finally
            //{
            //    if (newSerialPort != null)
            //    {
            //        if (newSerialPort.IsOpen)
            //        {
            //            newSerialPort.Close();
            //        }
            //        newSerialPort.Dispose();
            //    }
            //}

            ////try
            ////{
            ////    string transponderCodeTemp = string.Empty;

            ////    // Get port name
            ////    string port = BL.SystemSettings.SystemSettingsSelectValue(
            ////        VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID));

            ////    if (!string.IsNullOrEmpty(port))
            ////    {
            ////        newSerialPort = new SerialPort(port, 9600, Parity.None, 8, StopBits.None);

            ////        if (newSerialPort.IsOpen)
            ////        {
            ////            newSerialPort.Close();
            ////        }

            ////        Thread.Sleep(100);

            ////        MessageBox.Show("Opening Port : " + port);
            ////        newSerialPort.Open();

            ////        newSerialPort.ReadTimeout = 1000;
            ////        newSerialPort.WriteTimeout = 1000;
            ////        string data = newSerialPort.ReadLine();
            ////        //string data = "ABCDEF1234";
            ////        this.lblRFIDCode.Text = data;

            ////        //string data = "0104DB00011";
            ////        //string data = string.Empty;
            ////        this.timerReadRFIDCode.Enabled = false;
            ////        this.transponderCode = data.Trim();
            ////        this.transponderCodeNew = data.Trim();
            ////        this.lblRFIDCode.Text = data.Trim();
            ////        transponderCodeTemp = data.Trim();

            ////        int humanReadableCartID = 0;
                   
            ////        if (BL.Cart.CheckMachineRedableIDExists(data.TrimEnd('\r')))
            ////        {
            ////            humanReadableCartID =
            ////                BL.Cart.GetCartDetailsForMachineReadableCartID(data.TrimEnd('\r'));
            ////            transponderAssinged = true;
            ////        }
            ////        else
            ////        {
            ////            transponderAssinged = false;
            ////        }

            ////        this.InfoMessageCartID(VC.ToString(humanReadableCartID));

            ////        this.txtCartID.Focus();

            ////        this.transponderCode = data.TrimEnd('\r');

            ////        bool isCodeValid = Classes.Common.IsTransponderCodeValid(data.TrimEnd('\r'));

            ////        if (isCodeValid)
            ////        {
            ////            if (humanReadableCartID != 0)
            ////            {
            ////                this.transponderCodeIsKnown = true;
            ////                this.lblWaiting.Visible = true;
            ////                this.lblWaiting.BackColor = Color.Black;
            ////                this.lblWaiting.ForeColor = Color.White;
            ////                this.lblWaiting.Text = "Waiting for scale...";
            ////                this.timerReadRFIDCode.Enabled = false;
            ////                this.timerReadScaleWeight.Enabled = false;
            ////                this.isUnknownTransponder = false;

            ////                this.OnCartIDLeave();
            ////            }
            ////            else if (!transponderAssinged)
            ////            {
            ////                this.transponderCodeIsKnown = false;
            ////                this.transponderCodeAssigned = true;
            ////                this.lblWaiting.Visible = true;
            ////                this.lblWaiting.BackColor = Color.LightGray;
            ////                this.lblWaiting.ForeColor = Color.Black;
            ////                this.lblWaiting.Text = "Identify Unknown Cart...";

            ////                this.isUnknownTransponder = true;
            ////                MessageBox.Show("Unknown transponder code. Please enter Cart ID# manually.");
            ////                this.txtCartID.Text = string.Empty;
            ////                this.txtCartID.Select();
            ////            }
            ////        }
            ////        else
            ////        {
            ////            MessageBox.Show("Transponder code invalid. Try again.");
            ////            this.btnSelectCartID.Select();
            ////        }
            ////    }
            ////    isReading = false;
            ////}
            ////catch (Exception ex)
            ////{
            ////    Classes.Common.DisplayError(ex);
            ////    this.isUnknownTransponder = false;
            ////    this.transponderCode = string.Empty;
            ////    this.transponderCodeIsKnown = true;
            ////}
            ////finally
            ////{
            ////    if (newSerialPort != null)
            ////    {
            ////        if (newSerialPort.IsOpen)
            ////        {
            ////            newSerialPort.Close();
            ////        }
            ////        newSerialPort.Dispose();
            ////    }
            ////}
        //}

        int tmpGrWt = 0;
        private void GetScaleWeight()
        {
            try
            {
                //this.lblGrossNumber.Text = "0";

               

                // Get port name
                string port = BL.SystemSettings.SystemSettingsSelectValue(VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(port))
                {
                    // Open port
                    serialPort = new SerialPort(port, 9600, Parity.None, 8);

                    // Check if port is not null and not opened
                    if (serialPort != null)
                    {
                        if (serialPort.IsOpen)
                        {
                            serialPort.Close();
                        }
                    }

                    serialPort.Open();

                    // Fire print of equipment
                    serialPort.Write("P");

                    // Read data
                    Thread.Sleep(500);

                    //serialPort.ReadTimeout = 100;
                    //serialPort.WriteTimeout = 100;

                    string readData = serialPort.ReadExisting();


                    ////this.lblTimerEnabledValue.Text = "Enabled";
                    //this.lblTimerGrossWeightValue.Text = VC.ToString(readData.Substring(1, 8));
                    ////this.lblTempGrossWeight.Text = VC.ToString(this.tempGrossWt);
                    //this.lblTimerTimeValue.Text = VC.ToString(DateTime.Now);

                    if (!string.IsNullOrEmpty(readData))
                    {
                        //lblTempGrossWeightValue.Text = readData + "   " + VC.ToString(DateTime.Now);
                        this.tempGrossWt = Convert.ToInt32(readData.Substring(1, 8));
                        this.grossWeight = Convert.ToInt32(readData.Substring(1, 8));
                        this.tmpGrWt = Convert.ToInt32(readData.Substring(1, 8));
                    }
                    else
                    {
                        //lblTempGrossWeightValue.Text = "<Empty>" + "   " + VC.ToString(DateTime.Now);
                        this.transponderCode = string.Empty;
                        this.tempGrossWt = 0;
                        this.grossWeight = 0;
                        this.tmpGrWt = Convert.ToInt32(readData.Substring(1, 8));
                    }

                    //string readData = "101";

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        // Print data in textbox
                        this.InfoMessageCartWeight(dataTrimed);

                        this.tempGrossWt = Convert.ToInt32(dataTrimed);
                        this.grossWeight = Convert.ToInt32(dataTrimed);
                    }

                    if (this.grossWeight > 0)
                    {
                        this.btnSelectCartID.BackColor = Color.LightGray;
                    }
                    else 
                    {
                        //this.GetScaleWeight();
                        this.btnSelectCartID.BackColor = Color.Magenta;
                    }



                    //tempGrossWt = 101;

                    //if (tempGrossWt > 100)
                    //{



                    //    if (!objEnterCartIDManuallyForm.IsOpened)
                    //    {
                    //        objEnterCartIDManuallyForm = new EnterCartIDManuallyForm();
                    //        objEnterCartIDManuallyForm.TopMost = true;
                    //        objEnterCartIDManuallyForm.Show();
                    //    }
                    //    else
                    //    {
                    //        this.timerReadRFIDCode.Enabled = true;// this.OnCartIDClick();
                    //        if (!string.IsNullOrEmpty(this.transponderCode))
                    //        {
                    //            //objEnterCartIDManuallyForm.IsOpened = false;
                    //            objEnterCartIDManuallyForm.Close();

                    //        }
                    //        else
                    //        {
                    //            objEnterCartIDManuallyForm.Close();
                    //            if (!objEnterCartIDManuallyForm.IsOpened)
                    //            {
                    //                objEnterCartIDManuallyForm = new EnterCartIDManuallyForm();
                    //                objEnterCartIDManuallyForm.TopMost = true;
                    //                objEnterCartIDManuallyForm.Show();
                    //            }
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                //this.grossWeight = 000;
                //this.tempGrossWt = 000;

                //if (this.grossWeight > 0)
                //{
                //    this.btnSelectCartID.BackColor = Color.LightGray;
                //}
                //else
                //{
                //    this.btnSelectCartID.BackColor = Color.Magenta;
                //}
                //lblTempGrossWeight.Text = 400 + "   " + VC.ToString(DateTime.Now);
            }
            finally
            {
                // Close port
                if (serialPort != null)
                {
                    serialPort.Close();
                }
            }
        }

        // Temp comment before removing timer 06-Dec-2011
        //private void timerReadScaleWeight_Tick(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (timerReadScaleWeight.Enabled)
        //        {
                    
        //            this.GetScaleWeight();

        //            //this.lblTimerEnabled.Visible = true;
        //            //this.lblTimerEnabledValue.Visible = true;
        //            //this.lblTimerGrossWeight.Visible = true;
        //            //this.lblTimerGrossWeightValue.Visible = true;
        //            //this.lblTempGrossWeightValue.Visible = true;
        //            //this.lblTempGrossWeight.Visible = true;
        //            //this.lblTimerTime.Visible = true;
        //            //this.lblTimerTimeValue.Visible = true;

        //            //this.lblTimerGrossWeightValue.Text = VC.ToString(this.grossWeight);
        //            //this.lblTimerTimeValue.Text = VC.ToString(DateTime.Now);
        //        }

        //        if (this.tempGrossWt == 0)
        //        {
        //            // Temp comment
        //            //this.timerReadScaleWeight.Enabled = false;
                   
        //            //this.lblTimerEnabled.Visible = false;
        //            //this.lblTimerEnabledValue.Visible = false;
        //            //this.lblTimerGrossWeight.Visible = false;
        //            //this.lblTimerGrossWeightValue.Visible = false;
        //            //this.lblTempGrossWeightValue.Visible = false;
        //            //this.lblTempGrossWeight.Visible = false;
        //            //this.lblTimerTime.Visible = false;
        //            //this.lblTimerTimeValue.Visible = false;

        //            this.lblWaiting.Visible = true;
        //            this.lblWaiting.BackColor = Color.Blue;
        //            this.lblWaiting.ForeColor = Color.White;
        //            this.lblWaiting.Text = "Place cart on scale...";
        //            if (string.IsNullOrEmpty(this.transponderCode))
        //            {
        //                //this.timerReadRFIDCode.Enabled = true;
        //            }

        //            this.tempFlag = false;
        //            //this.btnSelectCartID.Select();
        //        }
        //        //else if ((this.tempGrossWt >= -5) && (this.tempGrossWt <= 5))
        //        else if (this.tempGrossWt < 50)
        //        {
        //            //this.timerReadScaleWeight.Enabled = true;

        //            this.lblWaiting.Visible = true;
        //            this.lblWaiting.BackColor = Color.Yellow;
        //            this.lblWaiting.ForeColor = Color.Black;
        //            this.lblWaiting.Text = "Waiting for scale to read zero";
        //        }
        //        else if (this.tempGrossWt > 50)
        //        {
        //            this.lblWaiting.Visible = true;
        //            this.lblWaiting.BackColor = Color.Green;
        //            this.lblWaiting.ForeColor = Color.White;
        //            this.lblWaiting.Text = "Remove cart from scale";

        //            this.tempFlag = true;
        //        }
        //        else if (!string.IsNullOrEmpty(this.txtCartID.Text.Trim()) || (this.tempGrossWt != 0))
        //        {
        //            //this.timerReadScaleWeight.Enabled = true;
        //            if (!string.IsNullOrEmpty(this.transponderCodeNew))
        //            {
        //                if (!this.isUnknownTransponder)
        //                {
        //                    this.lblWaiting.Visible = true;
        //                    this.lblWaiting.BackColor = Color.Green;
        //                    this.lblWaiting.ForeColor = Color.White;
        //                    this.lblWaiting.Text = "Remove cart from scale";

        //                    this.tempFlag = true;
        //                }
        //                else
        //                {
        //                    this.lblWaiting.Visible = true;
        //                    this.lblWaiting.BackColor = Color.Green;
        //                    this.lblWaiting.ForeColor = Color.White;
        //                    this.lblWaiting.Text = "Identify Unknown Cart";
        //                }
        //            }
        //            else
        //            {
        //                this.lblWaiting.Visible = true;
        //                this.lblWaiting.BackColor = Color.Purple;
        //                this.lblWaiting.ForeColor = Color.White;
        //                this.lblWaiting.Text = "Identify Cart";

        //                if (string.IsNullOrEmpty(this.transponderCode))
        //                {
        //                    //this.timerReadRFIDCode.Enabled = true;
        //                    this.btnSelectCartID.Select();
        //                }
        //            }
        //        }

        //        //this.lblTimerEnabledValue.Text = this.timerReadScaleWeight.Enabled.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        //Classes.Common.DisplayError(ex);
        //    }
        //}

        //int timerTicks = 0;

        //private void timerReadRFIDCode_Tick(object sender, EventArgs e)
        //{
            ////this.timerTicks = this.timerTicks + 1;

            //try
            //{
            //    //this.btnSelectCartID.Focus();

            //    //if (this.btnSelectCartID.Enabled)
            //    if (this.timerReadRFIDCode.Enabled)
            //    {
                    
            //        this.btnSelectCartID.PerformClick();
            //    }
            //    //this.lblListening.Text = "Not Listening...";
            //}
            //catch (Exception ex)
            //{
            //    //Classes.Common.DisplayError(ex);
            //}
        //}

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

        private void btnScale_Enter(object sender, EventArgs e)
        {
            try
            {
                // Temp comment before removing timer 06-Dec-2011
                //if (this.timerReadScaleWeight.Enabled)
                //{
                //    // Temp comment
                //    this.timerReadScaleWeight.Enabled = true;
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnScale_Leave(object sender, EventArgs e)
        {
            try
            {
                // Temp comment before removing timer 06-Dec-2011
                //if (this.timerReadScaleWeight.Enabled)
                //{
                //    // Temp comment
                //    this.timerReadScaleWeight.Enabled = false;
                //}
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void IncomingSoilForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                //this.timerReadRFIDCode.Enabled = false;
                // Temp comment before removing timer 06-Dec-2011
                //this.timerReadScaleWeight.Enabled = false;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events       

        private void timerReadRFIDCode_Tick(object sender, EventArgs e)
        {
            //try 
            //{
            //    if(this.timerReadRFIDCode.Enabled)
            //    {
            //        //this.lblGo.Visible = true;
            //        //this.lblGo.Text = "Go...";
            //        this.timerReadRFIDCode.Enabled = false;
            //        this.btnSelectCartID.PerformClick();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
          

        }


        private void cboPickupTimeHrs_Leave(object sender, EventArgs e)
        {

            //if (this.ValidatePUTime())
            //{
            //    // Comment when timer was removed 05-Dec-2011
            //    //this.timerReadRFIDCode.Enabled = true;
            //    if (this.driverID != 0)
            //    {
            //        this.btnSelectCartID.PerformClick();
            //    }
            //}
        }

        private void cboPickupTimeMins_Leave(object sender, EventArgs e)
        {
            //if (this.ValidatePUTime())
            //{
            //    // Comment when timer was removed 05-Dec-2011
            //    //this.timerReadRFIDCode.Enabled = true;
            //    if (this.driverID != 0)
            //    {
            //        this.btnSelectCartID.PerformClick();
            //    }
            //}
        }

        bool timeAMPMLeaveFlag = false;

        private void cboPickupTimeAmPm_Leave(object sender, EventArgs e)
        {
            //if (!timeAMPMLeaveFlag)
            //{
            //    timeAMPMLeaveFlag = true;

            //    if (this.ValidatePUTime())
            //    {
            //        // Comment when timer was removed 05-Dec-2011
            //        //this.timerReadRFIDCode.Enabled = true;

            //        if (this.driverID != 0)
            //        {
            //            this.btnSelectCartID.PerformClick();
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show("Please check pickup date and time");
            //        this.cboPickupTimeHrs.Select();
            //    }

            //    timeAMPMLeaveFlag = false;
            //}
        }

        private void btnSelectCartID_Enter(object sender, EventArgs e)
        {
            try
            {
                this.btnSelectCartID.Enabled = true;
                this.GetScaleWeight();
                this.btnSelectCartID.BackColor = Color.Magenta;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSelectCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                //this.btnSelectCartID.Enabled = false;
                this.btnSelectCartID.BackColor = Color.LightGray;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void IncomingSoilForm_MouseClick(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }

        private void IncomingSoilForm_MouseMove(object sender, MouseEventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

        }
    }
}