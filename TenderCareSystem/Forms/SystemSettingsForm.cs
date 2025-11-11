using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Collections;
using TenderCareSystem.Classes;
using Entities;
using System.Drawing.Printing;
using TenderCareSystem.Enums;
using System.Management;
using System.Diagnostics;
using System.IO;
using Microsoft.Reporting.WinForms;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// DefinePortsForm.cs - File name : This class file is the code behind file 
    /// for DefinePortsForm, which is used to define ports for RFID reader 
    /// and TI-500 Ess scale indicator
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 07-June-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 09-Sept-2011
    /// Modified Reason : Added comboboxes to get available ports into it.
    /// Modified By     : Vijay P.
    /// Modified Date   : 07-Mar-2017
    /// Modified Reason : Added test print buttons on printer tab
    /// </history>

    public partial class SystemSettingsForm : Form
    {
        #region Private Variables

        //Umesh - delete 
        private List<Microsoft.Reporting.WinForms.ReportParameter> objReportParameterList;


        private string menuName = string.Empty;
        private string machineName = string.Empty;
        private string pcID = string.Empty;
        private string resourceID = string.Empty;
        private string resourceName = string.Empty;
        String content = "";
        #endregion Private Variables

        #region Public Properties
        public string MachineName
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

        #endregion public Properties

        #region Constructors

        public SystemSettingsForm()
        {
            InitializeComponent();
        }

        public SystemSettingsForm(string mnuName)
        {
            InitializeComponent();
            this.menuName = mnuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets values to textbox for port values.
        /// Created By  : Suvarna S.    Date : 07-June-2011
        /// Modified By : Suvarna S.    Date : 04-Oct-2011
        /// Mod Reason  : Added email related controls and code for it.
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            // Get available ports
            this.GetPortNames();

            // Set default values
            this.cboConnectionType.SelectedIndex = 0;
            this.txtReasonabilityTestTolerance.Text = "0";

            // Set values
            this.cboRFIDPort.Text =
                BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID), true);
            this.cboCommPort.Text =
                BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);
            this.txtReasonabilityTestTolerance.Text =
                BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance), false);
            this.txtPrintNumberOfDMs.Text =
                BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.NumberOfCopiesOfDM), true);
            //this.txtMailServer.Text =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);
            //this.txtFrom.Text =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);
            //this.txtUserName.Text =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailUserName), false);
            //this.txtPassword.Text =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailPassword), false);
            //this.txtFilePath.Text =
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);
            //this.txtPort.Text =                                           
            //   BL.SystemSettings.SystemSettingsSelectValue(
            //   VC.ToString(Enums.SystemSettingsEnum.EmailPort), false);
            //this.txtDisplayName.Text =
            //   BL.SystemSettings.SystemSettingsSelectValue(
            //   VC.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);
            //this.cboConnectionType.SelectedIndex = VC.ToInt32(
            //    BL.SystemSettings.SystemSettingsSelectValue(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailConnectionType), false));
            //this.txtUniversalEmailRecipient1.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1), false);
            //this.txtUniversalEmailRecipient2.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2), false);
            //this.txtUniversalEmailRecipient3.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3), false);
            //this.txtUniversalEmailRecipient4.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4), false);
            //this.txtUniversalEmailRecipient5.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5), false);
            //this.txtBccRecipient1.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1), false);
            //this.txtBccRecipient2.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2), false);
            //this.txtBccRecipient3.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3), false);
            //this.txtBccRecipient4.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4), false);
            //this.txtBccRecipient5.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5), false);


            ////Added by Umesh on 08-Apr-2023

            //this.txtUniversalCSREmailRecipient1.Text =
            // BL.SystemSettings.SystemSettingsSelectValue(
            // VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient1), false);
            //this.txtUniversalCSREmailRecipient2.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient2), false);
            //this.txtUniversalCSREmailRecipient3.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient3), false);
            //this.txtUniversalCSREmailRecipient4.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient4), false);
            //this.txtUniversalCSREmailRecipient5.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient5), false);
            //this.txtCSRBccRecipient1.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient1), false);
            //this.txtCSRBccRecipient2.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient2), false);
            //this.txtCSRBccRecipient3.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient3), false);
            //this.txtCSRBccRecipient4.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient4), false);
            //this.txtCSRBccRecipient5.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient5), false);

            //added by Yogesh G. on 30 Nov 2019
            this.txtThreshholdWeight.Text =
            BL.SystemSettings.SystemSettingsSelectValue(
             VC.ToString(Enums.SystemSettingsEnum.Threshholdweight), false);

            if (string.IsNullOrEmpty(this.txtThreshholdWeight.Text.Trim()))
            {
                this.txtThreshholdWeight.Text = "0";
            }

            if (string.IsNullOrEmpty(this.txtReasonabilityTestTolerance.Text.Trim()))
            {
                this.txtReasonabilityTestTolerance.Text = "0";
            }

            string cctNumber = BL.SystemSettings.SystemSettingsSelectValue(
               VC.ToString(Enums.SystemSettingsEnum.CCTNumber), true);

            if (string.IsNullOrEmpty(cctNumber))
            {
                this.txtCCTNumber.Text = "000001";
            }
            else
            {
                this.txtCCTNumber.Text = cctNumber;
            }

            //commenetd and added below by Umesh to change the file name


            //if (System.IO.File.Exists("C:\\tcis\\PCName.txt"))
            //{
            //    System.IO.StreamReader strPCName = new System.IO.StreamReader("C:\\tcis\\PCName.txt");

            //    this.txtPCName.Text = strPCName.ReadToEnd();
            //}

            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {

                using (StreamReader inputFile = new StreamReader("C:\\tcis\\ThisPc.txt"))
                {

                    for (int i = 1; i < 3; i++)
                    {
                        //inputFile.ReadLine();
                        if (i == 1)
                        {
                            this.txtPlantLocation.Text = inputFile.ReadLine();

                        }
                        if (i == 2)
                        {
                            this.txtPCName.Text = inputFile.ReadLine();
                        }

                    }
                }



                //System.IO.StreamReader strPCName = new System.IO.StreamReader("C:\\tcis\\ThisPc.txt");

                //var PCDetailsFromTextFile = strPCName.ReadLine();
                //this.txtPCName.Text = strPCName.ReadToEnd();

                //this.txtPlantLocation.Text = strPCName.ReadToEnd();
            }


            DataTable dt = BL.AutomationSettings.GetAutomationSettings();

            string ReportName = string.Empty;
            string ScheduledTime = string.Empty;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ReportName = dt.Rows[i]["ReportName"].ToString();
                ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();

                if (ReportName == "InactivityTimer")
                {
                    txtInactivityTimer.Text = (Convert.ToInt32(ScheduledTime) / 60).ToString();
                }

                if (ReportName == "AutoLogoutTimer")
                {
                    txtAutologoutTimer.Text = (Convert.ToInt32(ScheduledTime) / 60).ToString();
                }
            }

            //commented by Ravi K on 07th Oct 2013
            //as per the skype Task provided by Richard.
            //this.txtCCTPrinterName.Text =
            //  BL.SystemSettings.SystemSettingsSelectValue(
            //  VC.ToString(Enums.SystemSettingsEnum.CCTPrinterName), false);

            //Added By Ravi on 07th Jun 2013 to Load the Default Printer Settings
            if (VC.ToString(txtDMISPrinter.Text) == string.Empty)
            {
                this.txtDMISPrinter.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.ReceiptPrinter), true);
            }

            if (VC.ToString(txtTktPrinter.Text) == string.Empty)
            {
                this.txtTktPrinter.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.TicketPrinter), true);
            }

            string cartVerificationWeightTolerance = BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.CartVerificationWeightTolerance), false);

            if ((cartVerificationWeightTolerance != "5.0") && (!string.IsNullOrEmpty(cartVerificationWeightTolerance)))
            {
                this.txtCartVerWtTolerance.Text = cartVerificationWeightTolerance;
            }
            else
            {
                this.txtCartVerWtTolerance.Text = "5.0";
            }

            //written by Ravi K on 18th Oct 2013 to display the computername
            //on the Resources Tab.
            if ((!string.IsNullOrEmpty(this.machineName)) && (this.machineName != null))
            {
                this.tabPgResources.Text = this.tabPgResources.Text + " - " + this.machineName;
            }

            //Added by Ravi K on 18th Oct 2013 to get the PCName and ResourceName
            this.GetPCIDbyName();
            //this.GetResourceIDbyName();
            this.SetResourceStatus();

            this.SetAutomationTabData();

            this.SetPPOHReportData();

            this.SetAllEmailTabData();
            tabCSREmail.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabCSREmail.DrawItem += tabCSREmail_DrawItem;
        }

        private void tabCSREmail_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabPage page = tabCSREmail.TabPages[e.Index];
            Rectangle rect = e.Bounds;

            // Check if this is the selected tab
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // Background
            Color backColor = selected ?  Color.LightGray:Color.Transparent;
            using (Brush br = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(br, rect);
            }

            // Border
            using (Pen p = new Pen(Color.Black, selected ? 2 : 1))
            {
                e.Graphics.DrawRectangle(p, rect);
            }

            // Text
            TextRenderer.DrawText(
                e.Graphics,
                page.Text,
                e.Font,
                rect,
                Color.Black
                //TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }

        public void SetAllEmailTabData()
        {
            try
            {

                #region Load General settings

                this.cboConnectionType.SelectedIndex = VC.ToInt32(
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailConnectionType), false));
                this.txtMailServer.Text =
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailMailServer), false);
                this.txtFrom.Text =
                    BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.EmailFromAddress), false);
                this.txtUserName.Text =
                    BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.EmailUserName), false);
                this.txtPassword.Text =
                    BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.EmailPassword), false);
                this.txtFilePath.Text =
                    BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);
                this.txtPort.Text =
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailPort), false);
                this.txtDisplayName.Text =
                    BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayName), false);


                #endregion

                #region Load Billing page

                this.txtDisplayNameBilling.Text =
                BL.SystemSettings.SystemSettingsSelectValue(
                VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameBilling), false);

                this.txtUniversalEmailRecipient1Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Billing), false);
                this.txtUniversalEmailRecipient2Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Billing), false);
                this.txtUniversalEmailRecipient3Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Billing), false);
                this.txtUniversalEmailRecipient4Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Billing), false);
                this.txtUniversalEmailRecipient5Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Billing), false);

                this.txtBccRecipient1Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Billing), false);
                this.txtBccRecipient2Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Billing), false);
                this.txtBccRecipient3Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Billing), false);
                this.txtBccRecipient4Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Billing), false);
                this.txtBccRecipient5Billing.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Billing), false);

                #endregion

                #region Production tab

                this.txtDisplayNameProductionDeliveryManifest.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest), false);
                this.txtDisplayNameProductionPickUpReport.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup), false);
                this.txtDisplayNameProductionCartTrackingReport.Text =
                 BL.SystemSettings.SystemSettingsSelectValue(
                 VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionCartTracking), false);
                this.txtDisplayNameProductionSoilCorrelationReport.Text =
                 BL.SystemSettings.SystemSettingsSelectValue(
                 VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionSoilCorrelationReport), false);




                this.txtUniversalEmailRecipient1Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Production), false);
                this.txtUniversalEmailRecipient2Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Production), false);
                this.txtUniversalEmailRecipient3Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Production), false);
                this.txtUniversalEmailRecipient4Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Production), false);
                this.txtUniversalEmailRecipient5Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Production), false);

                this.txtBccRecipient1Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Production), false);
                this.txtBccRecipient2Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Production), false);
                this.txtBccRecipient3Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Production), false);
                this.txtBccRecipient4Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Production), false);
                this.txtBccRecipient5Production.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Production), false);


                if ((BL.SystemSettings.SystemSettingsSelectValue(
              VC.ToString(Enums.SystemSettingsEnum.CSRClientMails), false)) == "1")
                {
                    this.rdoCSRMailEnable.Checked = true;
                    this.rdoCSRMailsDisable.Checked = false;
                }
                else
                {
                    this.rdoCSRMailEnable.Checked = false;
                    this.rdoCSRMailsDisable.Checked = true;

                }


                #endregion

                #region Customer Service tab

                this.txtDisplayNameCustomerService.Text =
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService), false);

                this.txtUniversalEmailRecipient1CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1CustomerService), false);
                this.txtUniversalEmailRecipient2CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2CustomerService), false);
                this.txtUniversalEmailRecipient3CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3CustomerService), false);
                this.txtUniversalEmailRecipient4CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4CustomerService), false);
                this.txtUniversalEmailRecipient5CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5CustomerService), false);

                this.txtBccRecipient1CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1CustomerService), false);
                this.txtBccRecipient2CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2CustomerService), false);
                this.txtBccRecipient3CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3CustomerService), false);
                this.txtBccRecipient4CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4CustomerService), false);
                this.txtBccRecipient5CustomerService.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5CustomerService), false);


                #endregion

                #region Maintenance tab

                this.txtDisplayNameMaintenance.Text =
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameMaintenance), false);

                this.txtUniversalEmailRecipient1Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Maintenance), false);
                this.txtUniversalEmailRecipient2Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Maintenance), false);
                this.txtUniversalEmailRecipient3Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Maintenance), false);
                this.txtUniversalEmailRecipient4Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Maintenance), false);
                this.txtUniversalEmailRecipient5Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Maintenance), false);

                this.txtBccRecipient1Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Maintenance), false);
                this.txtBccRecipient2Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Maintenance), false);
                this.txtBccRecipient3Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Maintenance), false);
                this.txtBccRecipient4Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Maintenance), false);
                this.txtBccRecipient5Maintenance.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Maintenance), false);


                #endregion

                #region Leadership tab

                this.txtDisplayNameLeadership.Text =
                   BL.SystemSettings.SystemSettingsSelectValue(
                   VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameLeadership), false);

                this.txtUniversalEmailRecipient1LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Leadership), false);
                this.txtUniversalEmailRecipient2LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Leadership), false);
                this.txtUniversalEmailRecipient3LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Leadership), false);
                this.txtUniversalEmailRecipient4LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Leadership), false);
                this.txtUniversalEmailRecipient5LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Leadership), false);

                this.txtBccRecipient1LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Leadership), false);
                this.txtBccRecipient2LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Leadership), false);
                this.txtBccRecipient3LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Leadership), false);
                this.txtBccRecipient4LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Leadership), false);
                this.txtBccRecipient5LeaderShip.Text =
                  BL.SystemSettings.SystemSettingsSelectValue(
                  VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Leadership), false);

                #endregion

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        public void SetAutomationTabData()
        {
            try
            {
                DataTable dt = BL.AutomationSettings.GetAutomationSettings();
                string ReportName = string.Empty;
                string ScheduledTime = string.Empty;
                string IsActive = string.Empty;
                string HHr = string.Empty;
                string MMr = string.Empty;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ReportName = dt.Rows[i]["ReportName"].ToString();
                    ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();
                    IsActive = dt.Rows[i]["IsActive"].ToString();
                    if (ReportName == "CartTrackingReport")
                    {

                        var startTime = ScheduledTime.Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        int item = cboCTRTimeHrs.Items.IndexOf(HHr);
                        int item2 = cboCTRTimeMins.Items.IndexOf(MMr);

                        cboCTRTimeHrs.SelectedIndex = item;
                        cboCTRTimeMins.SelectedIndex = item2;

                        txtCTRScheduledTime.Text = ScheduledTime;
                        if (IsActive == "True")
                        {
                            rdbCartTrackingYes.Checked = true;
                        }
                        else
                        {
                            rdbCartTrackingNo.Checked = true;
                        }
                    }
                    if (ReportName == "SCRReport")
                    {
                        var startTime = ScheduledTime.Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        int item = cboCCRTimeHrs.Items.IndexOf(HHr);
                        int item2 = cboCCRTimeMins.Items.IndexOf(MMr);

                        cboCCRTimeHrs.SelectedIndex = item;
                        cboCCRTimeMins.SelectedIndex = item2;

                        txtCCRScheduledTime.Text = ScheduledTime;
                        if (IsActive == "True")
                        {
                            rdbCCRYes.Checked = true;
                        }
                        else
                        {
                            rdbCCRNo.Checked = true;
                        }
                    }
                    if (ReportName == "InvoicingReport")
                    {
                        var startTime = ScheduledTime.Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        int item = cboInvRepTimeHrs.Items.IndexOf(HHr);
                        int item2 = cboInvReportTimeMins.Items.IndexOf(MMr);

                        cboInvRepTimeHrs.SelectedIndex = item;
                        cboInvReportTimeMins.SelectedIndex = item2;

                        txtINVScheduledTime.Text = ScheduledTime;
                        if (IsActive == "True")
                        {
                            rdbInvoicingYes.Checked = true;
                        }
                        else
                        {
                            rdbInvoicingNo.Checked = true;
                        }
                    }
                    if (ReportName == "Auto Logout")
                    {
                        var startTime = ScheduledTime.Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        int item = cbo_AutoLogoutHH.Items.IndexOf(HHr);
                        int item2 = cbo_AutoLogoutMM.Items.IndexOf(MMr);

                        cbo_AutoLogoutHH.SelectedIndex = item;
                        cbo_AutoLogoutMM.SelectedIndex = item2;

                        if (IsActive == "True")
                        {
                            rdo_AutoLogoutYes.Checked = true;
                        }
                        else
                        {
                            rdo_autoLogoutNo.Checked = true;
                        }
                    }


                    if (ReportName == "PPOH")
                    {
                        var startTime = ScheduledTime.Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        int item = cbo_PPOH_HH.Items.IndexOf(HHr);
                        int item2 = cbo_PPOH_MM.Items.IndexOf(MMr);

                        cbo_PPOH_HH.SelectedIndex = item;
                        cbo_PPOH_MM.SelectedIndex = item2;


                        if (IsActive == "True")
                        {
                            rdoPPOH_Yes.Checked = true;
                        }
                        else
                        {
                            rdoPPOH_No.Checked = true;
                        }
                    }

                    if (ReportName == "CleanStaleReports")
                    {
                        var CountDownDays = ScheduledTime;
                        TxtBoxCleanStaleReports.Text = CountDownDays.ToString();
                        //var startTime = ScheduledTime.Split(':');
                        //HHr = startTime[0].ToString();
                        //MMr = startTime[1].ToString();

                        //int item = cbo_PPOH_HH.Items.IndexOf(HHr);
                        //int item2 = cbo_PPOH_MM.Items.IndexOf(MMr);

                        //cbo_PPOH_HH.SelectedIndex = item;
                        //cbo_PPOH_MM.SelectedIndex = item2;


                        if (IsActive == "True")
                        {
                            rdo_CleanStaleReportsYes.Checked = true;
                        }
                        else
                        {
                            rdo_CleanStaleReportsNo.Checked = true;
                        }
                    }
                    if (ReportName == "ErrorLogUpdate")
                    {
                        var CountDownDays = ScheduledTime;
                        TxtBoxCleanStaleReports.Text = CountDownDays.ToString();

                        //cbo_PPOH_MM.SelectedIndex = item2;


                        if (IsActive == "True")
                        {
                            rdo_CleanStaleReportsYes.Checked = true;
                        }
                        else
                        {
                            rdo_CleanStaleReportsNo.Checked = true;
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
        /// Function gets all available ports and adds into comboboxes.
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void GetPortNames()
        {
            foreach (string s in SerialPort.GetPortNames())
            {
                this.cboRFIDPort.Items.Add(s);
                this.cboCommPort.Items.Add(s);
            }
        }

        /// <summary>
        /// Function inserts values for ports into database.
        /// Created By  : Suvarna S.    Date : 07-June-2001
        /// Modified By : Suvarna S.    Date : 04-Oct-2011
        /// Mod Reason  : Added email related controls and code for it.
        /// </summary>
        private void OnOKClick()
        {

            this.validateEmailIds();

            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.ReadMachineReadableCartID)
                , this.cboRFIDPort.Text.Trim(), true);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight)
                , this.cboCommPort.Text.Trim(), true);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.ReasonabilityTestTolerance)
                , this.txtReasonabilityTestTolerance.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
               VC.ToString(Enums.SystemSettingsEnum.NumberOfCopiesOfDM)
               , this.txtPrintNumberOfDMs.Text.Trim(), true);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailMailServer)
                , this.txtMailServer.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailFromAddress)
                , this.txtFrom.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailPassword)
                , this.txtPassword.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailFilePath)
                , this.txtFilePath.Text.Trim(), true);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailPort)
                , this.txtPort.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailDisplayName)
                , this.txtDisplayName.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailConnectionType)
                , VC.ToString(this.cboConnectionType.SelectedIndex), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1)
            //    , this.txtUniversalEmailRecipient1.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2)
            //    , this.txtUniversalEmailRecipient2.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3)
            //    , this.txtUniversalEmailRecipient3.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4)
            //    , this.txtUniversalEmailRecipient4.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5)
            //    , this.txtUniversalEmailRecipient5.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1)
            //   , this.txtBccRecipient1.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2)
            //    , this.txtBccRecipient2.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3)
            //    , this.txtBccRecipient3.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4)
            //    , this.txtBccRecipient4.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5)
            //    , this.txtBccRecipient5.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient1)
            //    , this.txtUniversalCSREmailRecipient1.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient2)
            //    , this.txtUniversalCSREmailRecipient2.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient3)
            //    , this.txtUniversalCSREmailRecipient3.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient4)
            //    , this.txtUniversalCSREmailRecipient4.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.UniversalCSREmailRecipient5)
            //    , this.txtUniversalCSREmailRecipient5.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //   VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient1)
            //   , this.txtCSRBccRecipient1.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient2)
            //    , this.txtCSRBccRecipient2.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient3)
            //    , this.txtCSRBccRecipient3.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient4)
            //    , this.txtCSRBccRecipient4.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.CSRBccRecipient5)
            //    , this.txtCSRBccRecipient5.Text.Trim(), false);

            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.CCTNumber)
                , this.txtCCTNumber.Text.Trim(), false);

            //Added by Yogesh G. on 30 Nov 2019
            BL.SystemSettings.SystemSettingsInsertUpdate(
               VC.ToString(Enums.SystemSettingsEnum.Threshholdweight)
               , this.txtThreshholdWeight.Text.Trim(), false);
            //Commented by Ravi K on 07th Oct as per the 
            //skype Task request mentioned by Richard.
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //   VC.ToString(Enums.SystemSettingsEnum.CCTPrinterName)
            //   , this.txtCCTPrinterName.Text.Trim(), false);
            BL.SystemSettings.SystemSettingsInsertUpdate(
               VC.ToString(Enums.SystemSettingsEnum.ReceiptPrinter)
               , this.txtDMISPrinter.Text.Trim(), true);
            BL.SystemSettings.SystemSettingsInsertUpdate(
               VC.ToString(Enums.SystemSettingsEnum.TicketPrinter)
               , this.txtTktPrinter.Text.Trim(), true);
            //Added By Ravi K on 23rd Aug 2013 to store the Cart Verification Weight
            //tolerance. This should be calculated in percentages at the dependent Location
            Decimal cartVerWtTolerance = VC.ToDecimal(this.txtCartVerWtTolerance.Text);

            if ((cartVerWtTolerance < 50) && (cartVerWtTolerance > 0))
            {
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.CartVerificationWeightTolerance)
                    , this.txtCartVerWtTolerance.Text.Trim(), false);
            }
            else
            {
                Classes.Common.ShowMessage("Please enter a Value between 0 to 50 Only");
            }

            BL.SystemSettings.SystemSettingsInsertUpdate(
                VC.ToString(Enums.SystemSettingsEnum.EmailUserName)
                , this.txtUserName.Text.Trim(), false);
            //Written by Ravi K on 18th Oct 2013 to save the allotted Resources for each system.


            if (this.rdoCSRMailEnable.Checked)
            {
                BL.SystemSettings.SystemSettingsInsertUpdate(
    VC.ToString(Enums.SystemSettingsEnum.CSRClientMails)
    , "1", false);
            }
            else
            {
                BL.SystemSettings.SystemSettingsInsertUpdate(
    VC.ToString(Enums.SystemSettingsEnum.CSRClientMails)
    , "0", false);
            }


            this.SaveAllotedResources();

            this.SaveAutomationTabData();

            this.SavePPOHReportData();

            this.SaveEmailTypeWiseData();

            this.Close();
        }


        private void SaveEmailTypeWiseData()
        {
            try
            {

                #region Production tab

                //BL.SystemSettings.SystemSettingsInsertUpdate(
                //    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProduction)
                //    , this.txtDisplayNameProductionDeliveryManifest.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionDeliveryManifest)
                    , this.txtDisplayNameProductionDeliveryManifest.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionPickup)
                    , this.txtDisplayNameProductionPickUpReport.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionCartTracking)
                    , this.txtDisplayNameProductionCartTrackingReport.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProductionSoilCorrelationReport)
                    , this.txtDisplayNameProductionSoilCorrelationReport.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Production)
                    , this.txtUniversalEmailRecipient1Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Production)
                    , this.txtUniversalEmailRecipient2Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Production)
                    , this.txtUniversalEmailRecipient3Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Production)
                    , this.txtUniversalEmailRecipient4Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Production)
                    , this.txtUniversalEmailRecipient5Production.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Production)
                   , this.txtBccRecipient1Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Production)
                    , this.txtBccRecipient2Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Production)
                    , this.txtBccRecipient3Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Production)
                    , this.txtBccRecipient4Production.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Production)
                    , this.txtBccRecipient5Production.Text.Trim(), false);

                #endregion

                #region Billing tab

                BL.SystemSettings.SystemSettingsInsertUpdate(
                  VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameBilling)
                  , this.txtDisplayNameBilling.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Billing)
                    , this.txtUniversalEmailRecipient1Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Billing)
                    , this.txtUniversalEmailRecipient2Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Billing)
                    , this.txtUniversalEmailRecipient3Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Billing)
                    , this.txtUniversalEmailRecipient4Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Billing)
                    , this.txtUniversalEmailRecipient5Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Billing)
                   , this.txtBccRecipient1Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Billing)
                    , this.txtBccRecipient2Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Billing)
                    , this.txtBccRecipient3Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Billing)
                    , this.txtBccRecipient4Billing.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Billing)
                    , this.txtBccRecipient5Billing.Text.Trim(), false);


                #endregion

                #region Customer Service tab

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameCustomerService)
                    , this.txtDisplayNameCustomerService.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1CustomerService)
                    , this.txtUniversalEmailRecipient1CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2CustomerService)
                    , this.txtUniversalEmailRecipient2CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3CustomerService)
                    , this.txtUniversalEmailRecipient3CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4CustomerService)
                    , this.txtUniversalEmailRecipient4CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5CustomerService)
                    , this.txtUniversalEmailRecipient5CustomerService.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1CustomerService)
                   , this.txtBccRecipient1CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2CustomerService)
                    , this.txtBccRecipient2CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3CustomerService)
                    , this.txtBccRecipient3CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4CustomerService)
                    , this.txtBccRecipient4CustomerService.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5CustomerService)
                    , this.txtBccRecipient5CustomerService.Text.Trim(), false);


                #endregion

                #region Maintenance tab

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameMaintenance)
                    , this.txtDisplayNameMaintenance.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Maintenance)
                    , this.txtUniversalEmailRecipient1Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Maintenance)
                    , this.txtUniversalEmailRecipient2Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Maintenance)
                    , this.txtUniversalEmailRecipient3Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Maintenance)
                    , this.txtUniversalEmailRecipient4Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Maintenance)
                    , this.txtUniversalEmailRecipient5Maintenance.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Maintenance)
                   , this.txtBccRecipient1Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Maintenance)
                    , this.txtBccRecipient2Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Maintenance)
                    , this.txtBccRecipient3Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Maintenance)
                    , this.txtBccRecipient4Maintenance.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Maintenance)
                    , this.txtBccRecipient5Maintenance.Text.Trim(), false);

                #endregion

                #region Leadership

                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameLeadership)
                    , this.txtDisplayNameLeadership.Text.Trim(), false);

                BL.SystemSettings.SystemSettingsInsertUpdate(
                     VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient1Leadership)
                     , this.txtUniversalEmailRecipient1LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient2Leadership)
                    , this.txtUniversalEmailRecipient2LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient3Leadership)
                    , this.txtUniversalEmailRecipient3LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient4Leadership)
                    , this.txtUniversalEmailRecipient4LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.UniversalEmailRecipient5Leadership)
                    , this.txtUniversalEmailRecipient5LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                   VC.ToString(Enums.SystemSettingsEnum.BccRecipient1Leadership)
                   , this.txtBccRecipient1LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient2Leadership)
                    , this.txtBccRecipient2LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient3Leadership)
                    , this.txtBccRecipient3LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient4Leadership)
                    , this.txtBccRecipient4LeaderShip.Text.Trim(), false);
                BL.SystemSettings.SystemSettingsInsertUpdate(
                    VC.ToString(Enums.SystemSettingsEnum.BccRecipient5Leadership)
                    , this.txtBccRecipient5LeaderShip.Text.Trim(), false);

                #endregion
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        // <summary>
        // Function will validate email id entered.
        // Created By  : Umesh W.      Date : 08/06/2023
        // Modified By :               Date :
        // Mod Reason  :
        // </summary>
        // <returns>bool</returns>
        //private bool IsValidEmail()
        //{
        //    bool isValid = Classes.Common.IsEmailValid(this.txtDivisionEmail1.Text.Trim());

        //    return isValid;
        //}

        private void validateEmailIds()
        {
            try
            {

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        private void SaveAutomationTabData()
        {
            try
            {

                string ReportName = "CartTrackingReport";
                //string ScheduledTime = txtCTRScheduledTime.Text;
                string ScheduledTime = cboCTRTimeHrs.Text + ":" + cboCTRTimeMins.Text + ":00";
                bool isActive = false;
                if (rdbCartTrackingYes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);

                ReportName = "SCRReport";
                ScheduledTime = cboCCRTimeHrs.Text + ":" + cboCCRTimeMins.Text + ":00";
                isActive = false;
                if (rdbCCRYes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);

                ReportName = "InvoicingReport";
                ScheduledTime = cboInvRepTimeHrs.Text + ":" + cboInvReportTimeMins.Text + ":00";
                isActive = false;
                if (rdbInvoicingYes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);

                ReportName = "Auto Logout";
                ScheduledTime = cbo_AutoLogoutHH.Text + ":" + cbo_AutoLogoutMM.Text + ":00";
                isActive = false;
                if (rdo_AutoLogoutYes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);


                ReportName = "PPOH";
                ScheduledTime = cbo_PPOH_HH.Text + ":" + cbo_PPOH_MM.Text + ":00";
                isActive = false;
                if (rdoPPOH_Yes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);


                ReportName = "CleanStaleReports";
                ScheduledTime = TxtBoxCleanStaleReports.Text;
                isActive = false;
                if (rdo_CleanStaleReportsYes.Checked == true)
                {
                    isActive = true;
                }
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);


                ReportName = "InactivityTimer";
                ScheduledTime = txtInactivityTimer.Text;
                ScheduledTime = (Convert.ToInt32(ScheduledTime) * 60).ToString();
                isActive = true;
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);


                ReportName = "AutoLogoutTimer";
                ScheduledTime = txtAutologoutTimer.Text;
                ScheduledTime = (Convert.ToInt32(ScheduledTime) * 60).ToString();
                isActive = true;
                BL.AutomationSettings.AutomationSettingsInsertUpdate(ReportName, ScheduledTime, isActive);


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date: 18th Oct 2013
        /// Remarks: to save the Allotted Resources status to the Database
        /// </summary>
        private void SaveAllotedResources()
        {

            if (rdbScaleYes.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 1, true,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }
            else if (rdbScaleNo.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 1, false,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }

            if (rdbRFIDYes.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 2, true,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }
            else if (rdbRFIDNo.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 2, false,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }

            if (rdbBarcodeYes.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 3, true,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }
            else if (rdbBarcodeNo.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 3, false,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }

            if (rdbSheetPrinterYes.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 4, true,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }
            else if (rdbSheetPrinterNo.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 4, false,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }

            if (rdbTicketPrinterYes.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 5, true,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }
            else if (rdbTicketPrinterNo.Checked)
            {
                BL.SystemSettings.InsertUpdateAllottedResource(VC.ToInt32(this.pcID), 5, false,
                    DateTime.Now, DateTime.Now, TenderCareInformationSystemForm.UserID, TenderCareInformationSystemForm.UserID);
            }

        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: 
        /// </summary>
        private void GetPCIDbyName()
        {
            List<Entities.GetPCNameView> objGetPCIDbyName =
                BL.SystemSettings.GetPCIDbyPCName(this.machineName);

            if (!((objGetPCIDbyName == null) && (objGetPCIDbyName.Count > 0)))
            {
                this.pcID = VC.ToString(objGetPCIDbyName[0].PCID);
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks:
        /// </summary>
        private void GetResourceIDbyName()
        {
            List<Entities.GetMasterResourcesView> objGetMasterResourceIDbyName =
                BL.SystemSettings.GetResourceIDbyResourceName(this.resourceName);

            if ((!(objGetMasterResourceIDbyName == null)) && (objGetMasterResourceIDbyName.Count > 0))
            {
                this.resourceID = VC.ToString(objGetMasterResourceIDbyName[0].ResourceID);
            }
        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: function gets the resources allotted to each PC
        /// </summary>
        private DataTable GetAllResourceStatus(string pcID)
        {
            DataTable dtGetAllResources = new DataTable();

            if (!((string.IsNullOrEmpty(pcID)) && (pcID == null)))
            {

                List<Entities.GetAllAllottedResourcesView> objGetAllResources =
                    BL.SystemSettings.GetAllResourcesStatusbyPCID(VC.ToInt32(pcID));

                if ((!(objGetAllResources == null) && (objGetAllResources.Count > 0)))
                {
                    dtGetAllResources = Classes.Common.ListToDataTable(objGetAllResources);
                }
            }
            return dtGetAllResources;
        }

        /// <summary>
        /// 
        /// </summary>
        private void SetResourceStatus()
        {
            DataTable dtSetResource = new DataTable();

            dtSetResource = this.GetAllResourceStatus(this.pcID);

            foreach (DataRow dtResourceRow in dtSetResource.Rows)
            {
                if (VC.ToString(dtResourceRow["ResourceID"]) == "1")
                {
                    if (VC.ToBoolean(dtResourceRow["IsAvailable"]))
                    {
                        this.rdbScaleYes.Checked = true;
                    }
                    else
                    {
                        this.rdbScaleNo.Checked = true;
                    }
                }

                if (VC.ToString(dtResourceRow["ResourceID"]) == "2")
                {
                    if (VC.ToBoolean(dtResourceRow["IsAvailable"]))
                    {
                        this.rdbRFIDYes.Checked = true;
                    }
                    else
                    {
                        this.rdbRFIDNo.Checked = true;
                    }
                }

                if (VC.ToString(dtResourceRow["ResourceID"]) == "3")
                {
                    if (VC.ToBoolean(dtResourceRow["IsAvailable"]))
                    {

                        this.rdbBarcodeYes.Checked = true;
                    }
                    else
                    {
                        this.rdbBarcodeNo.Checked = true;
                    }
                }


                if (VC.ToString(dtResourceRow["ResourceID"]) == "4")
                {
                    if (VC.ToBoolean(dtResourceRow["IsAvailable"]))
                    {
                        this.rdbSheetPrinterYes.Checked = true;
                    }
                    else
                    {
                        this.rdbSheetPrinterNo.Checked = true;
                    }
                }

                if (VC.ToString(dtResourceRow["ResourceID"]) == "5")
                {
                    if (VC.ToBoolean(dtResourceRow["IsAvailable"]))
                    {
                        this.rdbTicketPrinterYes.Checked = true;
                    }
                    else
                    {
                        this.rdbTicketPrinterNo.Checked = true;
                    }
                }
            }

        }

        ///// <summary>
        ///// Created by: Ravi K      Date: 19th Oct 2013
        ///// </summary>
        ///// <returns></returns>
        //private string GetResourceID( string resourceName)
        //{
        //    if (resourceName == "scale")
        //    {
        //        this.resourceID = "1";
        //    }

        //    if (rdbRFIDYes.Checked || this.rdbRFIDNo.Checked)
        //    {
        //        this.resourceID = "2";
        //    }

        //    if (rdbBarcodeYes.Checked || this.rdbBarcodeNo.Checked)
        //    {
        //        this.resourceID = "3"; 
        //    }
        //    else if (rdbSheetPrinterYes.Checked || this.rdbSheetPrinterNo.Checked)
        //    {
        //        this.resourceID = "4"; 
        //    }
        //    else if (rdbSheetPrinterYes.Checked || this.rdbSheetPrinterNo.Checked)
        //    {
        //        this.resourceID = "5"; 
        //    }

        //    return this.resourceID;
        //}
        #endregion Functions

        #region Form Events

        private void DefinePortsForm_Load(object sender, EventArgs e)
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

        private void DefinePortsForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.btnCancel.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOKClick();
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

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                FolderBrowserDialog fbDialog = new FolderBrowserDialog();
                fbDialog.SelectedPath = @"D:\TCIS\Customers\";
                fbDialog.ShowDialog();
                this.txtFilePath.Text = fbDialog.SelectedPath;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }


        private void btnDM_ISPrinter_Click(object sender, EventArgs e)
        {
            try
            {
                PrinterSelectionForm frmPrintSelection = new PrinterSelectionForm();
                frmPrintSelection.ShowDialog(VC.ToString(txtDMISPrinter.Text), PrinterTypeEnum.A4);
                switch (frmPrintSelection.DialogResult)
                {
                    case DialogResult.OK:
                        this.txtDMISPrinter.Text = frmPrintSelection.PrinterName;
                        break;
                    case DialogResult.Cancel:
                        break;
                }
                frmPrintSelection.Dispose();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnTktPrinter_Click(object sender, EventArgs e)
        {
            try
            {
                PrinterSelectionForm frmPrintSelection = new PrinterSelectionForm();
                frmPrintSelection.ShowDialog(VC.ToString(txtTktPrinter.Text), PrinterTypeEnum.Receipt);
                switch (frmPrintSelection.DialogResult)
                {
                    case DialogResult.OK:
                        this.txtTktPrinter.Text = frmPrintSelection.PrinterName;
                        break;
                    case DialogResult.Cancel:
                        break;
                }
                frmPrintSelection.Dispose();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events

        private void btnPrintTestpage1_Click(object sender, EventArgs e)
        {
            //PrintDialog printDlg = new PrintDialog();
            //PrintDocument printDoc = new PrintDocument();
            //printDoc.DocumentName = "fileName";
            //printDlg.Document = printDoc;
            //printDlg.AllowSelection = true;
            //printDlg.AllowSomePages = true;
            //printDoc.PrinterSettings.PrinterName = txtDMISPrinter.Text;
            ////Call ShowDialog
            //if (printDlg.ShowDialog() == DialogResult.OK)
            //{
            //    printDoc.PrintPage += new PrintPageEventHandler(pd_PrintPage);
            //    printDoc.Print();
            //}
            var directory = new DirectoryInfo(Application.StartupPath + "\\Customers\\");
            //var myFile = directory.GetFiles()
            // .OrderByDescending(f => f.LastWriteTime)
            // .First();

            var myFile = directory.GetFiles("*", SearchOption.AllDirectories)
                .OrderByDescending(f => (f == null ? DateTime.MinValue : f.LastWriteTime))
                .FirstOrDefault();


            Process process = new Process();

            process.StartInfo.FileName = myFile.FullName;
            //process.UseShellExecute = true;
            process.StartInfo.Verb = "printto";
            process.StartInfo.Arguments = "\"" + txtDMISPrinter.Text + "\"";
            process.Start();

            process.WaitForInputIdle();
            process.Kill();
        }

        private void btnPrintTestpage2_Click(object sender, EventArgs e)
        {

            var directory = new DirectoryInfo(Application.StartupPath + "\\Cart Tickets\\Cart Contents\\");
            var myFile = directory.GetFiles()
                .OrderByDescending(f => f.LastWriteTime)
                .FirstOrDefault(); // Use FirstOrDefault to handle the case where no files are found

            if (myFile != null)
            {
                Process process = new Process();

                process.StartInfo.FileName = myFile.FullName;
                process.StartInfo.Verb = "printto";
                process.StartInfo.Arguments = "\"" + txtTktPrinter.Text + "\"";
                process.Start();

                // Wait for the process to exit
                process.WaitForExit();

                // Optionally, retrieve the exit code if needed
                int exitCode = process.ExitCode;

                // Close the process to release resources
                process.Close();
            }
            else
            {
                // Handle the case where no files are found in the directory
                MessageBox.Show("No files found in the specified directory.");
            }

            //var directory = new DirectoryInfo(Application.StartupPath + "\\Cart Tickets\\Cart Contents\\");
            //var myFile = directory.GetFiles()
            // .OrderByDescending(f => f.LastWriteTime)
            // .First();

            //Process process = new Process();

            //process.StartInfo.FileName = myFile.FullName;
            ////process.UseShellExecute = true;
            //process.StartInfo.Verb = "printto";
            //process.StartInfo.Arguments = "\"" + txtTktPrinter.Text + "\"";
            //process.Start();

            //process.WaitForInputIdle();
            //process.Kill();

            //PrintDialog printDlg = new PrintDialog();
            //PrintDocument printDoc = new PrintDocument();
            //printDoc.DocumentName = "fileName";
            //printDlg.Document = printDoc;
            //printDlg.AllowSelection = true;
            //printDlg.AllowSomePages = true;
            //printDoc.PrinterSettings.PrinterName = txtTktPrinter.Text;
            ////Call ShowDialog
            //if (printDlg.ShowDialog() == DialogResult.OK)
            //{
            //    printDoc.PrintPage += new PrintPageEventHandler(pd_PrintPage);
            //    printDoc.Print();
            //}
        }

        private void pd_PrintPage(object sender, PrintPageEventArgs ev)
        {
            Font printFont = new Font("Arial", 10);
            ev.Graphics.DrawString(content, printFont, Brushes.Black,
                            ev.MarginBounds.Left, 0, new StringFormat());
        }

        private void btnReRunCTRAutomation_Click(object sender, EventArgs e)
        {

        }

        private void tabAutomation_Click(object sender, EventArgs e)
        {

        }

        private void btnReRunCTRReport_Click(object sender, EventArgs e)
        {
            try
            {
                string ReportName = string.Empty;

                ReportName = "CartTrackingReport";
                BL.AutomationSettings.DeleteReportAutomationLog(ReportName);
            }
            catch (Exception ex)
            {

                Common.DisplayError(ex);
            }
        }

        private void tabPpohReport_Click(object sender, EventArgs e)
        {

        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            this.GenerateReportNewTestingForQtyForNewTable();
        }


        private void GenerateReportNewTestingForQtyForNewTable()
        {
            try
            {
                //#region declaration


                //DataTable dtProductionStatisticsForLast30Days = new DataTable();
                //DataTable dtProductionStatisticsOfYesterDay = new DataTable();
                //DataTable dtProductionStatisticsForSelectedDay = new DataTable();




                //#endregion

                //#region DataTable definition

                //DataTable dtFinalData = new DataTable();
                //DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
                //DataTable dtFinalDataNewTable = new DataTable();

                //dtManifestedbyLinenCategoryReportData.Columns.Add("ID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerName");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("DivisionID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("CustomerDivision");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("ManifestNumber");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategoryID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("LinenCategory");
                //// dtManifestedReportData.Columns.Add("LinenItemID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("Linen");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("DeliveryDateTime");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("CartID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("LinenItemID");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("Name");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("NetWeight", typeof(System.String));
                //dtManifestedbyLinenCategoryReportData.Columns.Add("Quantity");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("CalculatedNetWt");
                //dtManifestedbyLinenCategoryReportData.Columns.Add("PercentDifference");
                ////Added by Ravi to Get The Avg. Clean PC Wt. on the Report.
                //dtManifestedbyLinenCategoryReportData.Columns.Add("AvgCleanPCWeight");

                //dtFinalData.Columns.Add("LinenItemCategoryID");
                //dtFinalData.Columns.Add("TotalNetWt", typeof(System.Double));
                //dtFinalData.Columns.Add("Quantity", typeof(System.Double));
                //dtFinalData.Columns.Add("LinenItemCategory");
                //dtFinalData.Columns.Add("PercentageByWt", typeof(System.Double));
                //dtFinalData.Columns.Add("PercentageByQty", typeof(System.Double));
                //dtFinalData.Columns.Add("TotalQuantity", typeof(System.Double));

                //dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
                //dtFinalDataNewTable.Columns.Add("LinenItemCategory");
                //dtFinalDataNewTable.Columns.Add("ACPW", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("Weight", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("PercentByWt", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("Quantity", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("PercentageByQty", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("WeightDistribution", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("ActualValue", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("ActualPercentage", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("TargetValue", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("TotalNetWt", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("DailyAverage", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("soilFactor", typeof(System.Double));
                //dtFinalDataNewTable.Columns.Add("TodaysCS");
                //dtFinalDataNewTable.Columns.Add("SoilFactorValue", typeof(System.Double));

                //#endregion

                //#region preparing data for report

                //TimeSpan newTime = new TimeSpan(05, 0, 0);
                //DateTime currentDateTime = DateTime.Now.Date + newTime;


                ////string datetime1 = this.previousDate.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                ////string datetime2 = this.previousDate.ToString("MM/dd/yyyy  HH:mm:ss");

                //string datetime1 = currentDateTime.AddDays(-1).ToString("MM/dd/yyyy  HH:mm:ss");
                //string datetime2 = currentDateTime.ToString("MM/dd/yyyy  HH:mm:ss");

                //dtProductionStatisticsOfYesterDay = BL.OutgoingClean.vwProductionStatisticsReportSelectForPS2BasedOnSoilReceiving(datetime1, datetime2);


                //double YesterdaysTotalWeight = 0;
                //if (dtProductionStatisticsOfYesterDay.Rows.Count > 0)
                //{
                //    foreach (DataRow dtRow in dtProductionStatisticsOfYesterDay.Rows)
                //    {
                //        YesterdaysTotalWeight = YesterdaysTotalWeight + Convert.ToDouble(dtRow["NetWeight"]);
                //    }
                //}

                //double soilFactor = Convert.ToDouble(txt_SoilFactorPPOH.Text);

                //double lessSoilFactorValue = YesterdaysTotalWeight - (YesterdaysTotalWeight * (soilFactor / 100));

                //double PPoHValue = Convert.ToDouble(txtPPOHValuePlant2.Text);

                //double totalHours = lessSoilFactorValue / PPoHValue;

                //double totalAssociates = 53;

                //double requiredHours = totalHours / totalAssociates;

                //#region new table data

                //DataRow dataRowNew = dtFinalDataNewTable.NewRow();
                //dataRowNew["LinenItemCategoryID"] = 32;
                //dataRowNew["LinenItemCategory"] = Convert.ToDouble(YesterdaysTotalWeight);
                //dataRowNew["ACPW"] = Convert.ToDouble(soilFactor);
                //dataRowNew["Weight"] = Convert.ToDouble(lessSoilFactorValue);
                //dataRowNew["PercentByWt"] = Convert.ToDouble(PPoHValue);
                //dataRowNew["Quantity"] = Convert.ToDouble(totalHours);
                //dataRowNew["PercentageByQty"] = Convert.ToDouble(totalAssociates);
                //dataRowNew["WeightDistribution"] = Convert.ToDouble(requiredHours);
                //dataRowNew["ActualValue"] = Convert.ToDouble(0);
                //dataRowNew["ActualPercentage"] = Convert.ToDouble(0);
                //dataRowNew["TargetValue"] = Convert.ToDouble(0);
                //dataRowNew["TotalNetWt"] = 0;
                //dataRowNew["YesterdaysTotalWeight"] = 0;
                //dataRowNew["DailyAverage"] = 0;
                //dataRowNew["soilFactor"] = 0;
                //dataRowNew["TodaysCS"] = 0;
                //dataRowNew["SoilFactorValue"] = Convert.ToDouble(0);
                //dtFinalDataNewTable.Rows.Add(dataRowNew);


                //#endregion

                //#endregion

                //DataSet dsProductionStatistics = new System.Data.DataSet();
                //dsProductionStatistics.Tables.Add(dtFinalDataNewTable);

                //// Call report viewer form
                //this.OpenReportViewer(Enums.ReportNameEnum.ProductionStatisticsReport
                //    , dsProductionStatistics, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void GenerateReportNewTestingForQtyForPPOH()
        {
            try
            {
                #region declaration


                DataTable dtProductionStatisticsForLast30Days = new DataTable();
                DataTable dtProductionStatisticsOfYesterDay = new DataTable();
                DataTable dtProductionStatisticsForSelectedDay = new DataTable();




                #endregion

                #region DataTable definition

                DataTable dtFinalData = new DataTable();
                DataTable dtManifestedbyLinenCategoryReportData = new DataTable();
                DataTable dtFinalDataNewTable = new DataTable();
                DataTable dtPPOHData = new DataTable();

                dtFinalDataNewTable.Columns.Add("LinenItemCategoryID");
                dtFinalDataNewTable.Columns.Add("LinenItemCategory");
                dtFinalDataNewTable.Columns.Add("ACPW", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("Weight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentByWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("Quantity", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("PercentageByQty", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("WeightDistribution", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("ActualPercentage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TargetValue", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TotalNetWt", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("YesterdaysTotalWeight", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("DailyAverage", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("soilFactor", typeof(System.Double));
                dtFinalDataNewTable.Columns.Add("TodaysCS");
                dtFinalDataNewTable.Columns.Add("SoilFactorValue", typeof(System.Double));

                dtPPOHData.Columns.Add("ID");
                dtPPOHData.Columns.Add("TotalLbs");
                dtPPOHData.Columns.Add("SoilFactor");
                dtPPOHData.Columns.Add("SoilFactorValue");
                dtPPOHData.Columns.Add("PPOH");
                dtPPOHData.Columns.Add("TotalHours");
                dtPPOHData.Columns.Add("Associates");
                dtPPOHData.Columns.Add("ReqHours");




                #endregion

                #region preparing data for report


                #region new table data

                DataRow dataRowNew = dtPPOHData.NewRow();
                dataRowNew["ID"] = 32;
                dataRowNew["TotalLbs"] = 32;
                dataRowNew["SoilFactor"] = 32;
                dataRowNew["SoilFactorValue"] = 32;
                dataRowNew["PPOH"] = 32;
                dataRowNew["TotalHours"] = 32;
                dataRowNew["Associates"] = 32;
                dataRowNew["ReqHours"] = 32;
                dataRowNew["ID"] = 32;
                dtPPOHData.Rows.Add(dataRowNew);


                DataRow dataRow = dtFinalDataNewTable.NewRow();
                dataRow["LinenItemCategoryID"] = 1;
                dataRow["LinenItemCategory"] = "Duvet Covers";
                dataRow["ACPW"] = Convert.ToDouble(0);
                dataRow["Weight"] = Convert.ToDouble(0);
                dataRow["PercentByWt"] = Convert.ToDouble(0);
                dataRow["Quantity"] = Convert.ToDouble(0);
                dataRow["PercentageByQty"] = Convert.ToDouble(0);
                dataRow["WeightDistribution"] = Convert.ToDouble(0);
                dataRow["ActualValue"] = Convert.ToDouble(0);
                dataRow["ActualPercentage"] = Convert.ToDouble(0);
                dataRow["TargetValue"] = Convert.ToDouble(0);
                dataRow["TotalNetWt"] = 0;
                dataRow["YesterdaysTotalWeight"] = 0;
                dataRow["DailyAverage"] = 0;
                dataRow["soilFactor"] = 0;
                dataRow["TodaysCS"] = 0;
                dataRow["SoilFactorValue"] = Convert.ToDouble(0);
                dtFinalDataNewTable.Rows.Add(dataRow);



                #endregion

                #endregion

                DataSet dsProductionStatistics = new System.Data.DataSet();
                dsProductionStatistics.Tables.Add(dtPPOHData);

                // Call report viewer form
                this.OpenReportViewer(Enums.ReportNameEnum.PPOHReport
                    , dsProductionStatistics, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OpenReportViewer(Enums.ReportNameEnum objRptName
         , DataSet dsReportDataset, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {

                ReportViewerForm objReportViewerForm = new ReportViewerForm(0);

                objReportViewerForm.DsReportData = dsReportDataset;
                objReportViewerForm.ReportName = ReportNameEnum.PPOHReport;
                objReportViewerForm.PickUpDate = DateTime.Now;
                objReportViewerForm.ReportParameters = this.GetReportParameters(
                    dsReportDataset.Tables[0].Rows.Count, totalWt, wtIgnored, perIgnored);
                objReportViewerForm.Show();



            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private List<ReportParameter> GetReportParameters(
            int cartCount, Double totalWt, double wtIgnored, double perIgnored)
        {
            try
            {
                // Set report parameters
                this.objReportParameterList =
                    new List<Microsoft.Reporting.WinForms.ReportParameter>();
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "FromDate", VC.ToString(this.selectedDate.ToShortDateString())));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "ToDate", VC.ToString(this.toDate.ToShortDateString())));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //    "TotalWeight", VC.ToString(totalWt)));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //   "WeightIgnored", VC.ToString(wtIgnored)));
                //this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                //   "PercentageIgnored", VC.ToString(perIgnored)));
                DateTime dt = new DateTime();

                this.objReportParameterList.Add(new Microsoft.Reporting.WinForms.ReportParameter(
                    "SelectedDate", VC.ToString(dt.ToShortDateString())));

                // Return report parametes list
                return this.objReportParameterList;

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        public ReportNameEnum ReportName { get; set; }

        private void SetPPOHReportData()
        {
            try
            {
                string HHr = string.Empty;
                string MMr = string.Empty;
                int item = 0;
                int item2 = 0;
                DataTable dt = GetDataForPPOHReport();
                foreach (DataRow dtRow in dt.Rows)
                {

                    if (VC.ToString(dtRow["Name"]) == "Monday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtMondayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Tuesday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtTuesdayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Wednesday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtWednesdayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Thursday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtThursdayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Friday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtFridayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Saturday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtSaturdayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "Sunday" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtSundayAssociatesPlant2.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtPPOHValuePlant2.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "MondayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Monday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Monday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Monday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Monday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "TuesdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Tuesday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Tuesday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Tuesday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Tuesday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "WednesdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Wednesday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Wednesday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Wednesday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Wednesday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "ThursdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Thursday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Thursday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Thursday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Thursday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "FridayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Friday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Friday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Friday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Friday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "SaturdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Saturday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Saturday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Saturday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Saturday_MM_Plant2.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "SundayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Sunday_HH_Plant2.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Sunday_MM_Plant2.Items.IndexOf(MMr);

                        cbo_PPOH_Sunday_HH_Plant2.SelectedIndex = item;
                        cbo_PPOH_Sunday_MM_Plant2.SelectedIndex = item2;
                    }



                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "2")
                    {
                        txtWeightDistributionForPlant2.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "Monday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtMondayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Tuesday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtTuesdayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Wednesday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtWednesdayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Thursday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtThursdayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Friday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtFridayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }

                    if (VC.ToString(dtRow["Name"]) == "Saturday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtSaturdayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "Sunday" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtSundayAssociatesPlant3.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "PPOH" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtPPOHValuePlant3.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "EstimatedRatio" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        txtWeightDistributionForPlant3.Text = VC.ToString(dtRow["Value"]);
                    }
                    if (VC.ToString(dtRow["Name"]) == "MondayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Monday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Monday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Monday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Monday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "TuesdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Tuesday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Tuesday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Tuesday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Tuesday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "WednesdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Wednesday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Wednesday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Wednesday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Wednesday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "ThursdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Thursday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Thursday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Thursday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Thursday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "FridayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Friday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Friday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Friday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Friday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "SaturdayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Saturday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Saturday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Saturday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Saturday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "SundayStartTime" && VC.ToString(dtRow["Plant_Id"]) == "3")
                    {
                        var startTime = VC.ToString(dtRow["Value"]).Split(':');
                        HHr = startTime[0].ToString();
                        MMr = startTime[1].ToString();

                        item = cbo_PPOH_Sunday_HH_Plant3.Items.IndexOf(HHr);
                        item2 = cbo_PPOH_Sunday_MM_Plant3.Items.IndexOf(MMr);

                        cbo_PPOH_Sunday_HH_Plant3.SelectedIndex = item;
                        cbo_PPOH_Sunday_MM_Plant3.SelectedIndex = item2;
                    }
                    if (VC.ToString(dtRow["Name"]) == "SoilFactor")
                    {
                        txt_SoilFactorPPOH.Text = VC.ToString(dtRow["Value"]);
                    }



                }



            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static DataTable GetDataForPPOHReport()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptPPOHReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        private void SavePPOHReportData()
        {
            try
            {
                SaveDataForPPOHReport();
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void SaveDataForPPOHReport()
        {
            DataTable dt = new DataTable();
            string mondayPlant2 = this.txtMondayAssociatesPlant2.Text;
            string TuesdayPlant2 = this.txtTuesdayAssociatesPlant2.Text;
            string WeddayPlant2 = this.txtWednesdayAssociatesPlant2.Text;
            string ThursdayPlant2 = this.txtThursdayAssociatesPlant2.Text;
            string FridayPlant2 = this.txtFridayAssociatesPlant2.Text;
            string SatdayPlant2 = this.txtSaturdayAssociatesPlant2.Text;
            string SundayPlant2 = this.txtSundayAssociatesPlant2.Text;
            string PPOHPlant2 = this.txtPPOHValuePlant2.Text;
            string WeightRatioPlant2 = this.txtWeightDistributionForPlant2.Text;

            string mondayPlant3 = this.txtMondayAssociatesPlant3.Text;
            string TuesdayPlant3 = this.txtTuesdayAssociatesPlant3.Text;
            string WeddayPlant3 = this.txtWednesdayAssociatesPlant3.Text;
            string ThursdayPlant3 = this.txtThursdayAssociatesPlant3.Text;
            string FridayPlant3 = this.txtFridayAssociatesPlant3.Text;
            string SatdayPlant3 = this.txtSaturdayAssociatesPlant3.Text;
            string SundayPlant3 = this.txtSundayAssociatesPlant3.Text;
            string PPOHPlant3 = this.txtPPOHValuePlant3.Text;
            string WeightRatioPlant3 = this.txtWeightDistributionForPlant3.Text;

            string SoilFactor = this.txt_SoilFactorPPOH.Text;


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateDataPPOHReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Monday", SqlDbType.VarChar).Value = mondayPlant2;
                cmd.Parameters.Add("@Tuesday", SqlDbType.VarChar).Value = TuesdayPlant2;
                cmd.Parameters.Add("@Wednesday", SqlDbType.VarChar).Value = WeddayPlant2;
                cmd.Parameters.Add("@Thursday", SqlDbType.VarChar).Value = ThursdayPlant2;
                cmd.Parameters.Add("@Friday", SqlDbType.VarChar).Value = FridayPlant2;
                cmd.Parameters.Add("@Saturday", SqlDbType.VarChar).Value = SatdayPlant2;
                cmd.Parameters.Add("@Sunday", SqlDbType.VarChar).Value = SundayPlant2;
                cmd.Parameters.Add("@PPOH", SqlDbType.VarChar).Value = PPOHPlant2;
                cmd.Parameters.Add("@SoilFactor", SqlDbType.VarChar).Value = SoilFactor;
                cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = 2;
                cmd.Parameters.Add("@WeightDistribution", SqlDbType.VarChar).Value = WeightRatioPlant2;
                cmd.Parameters.Add("@MondayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Monday_HH_Plant2.Text + ":" + cbo_PPOH_Monday_MM_Plant2.Text;
                cmd.Parameters.Add("@TuesdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Tuesday_HH_Plant2.Text + ":" + cbo_PPOH_Thursday_MM_Plant2.Text;
                cmd.Parameters.Add("@WednesdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Wednesday_HH_Plant2.Text + ":" + cbo_PPOH_Wednesday_MM_Plant2.Text;
                cmd.Parameters.Add("@ThursdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Thursday_HH_Plant2.Text + ":" + cbo_PPOH_Thursday_MM_Plant2.Text;
                cmd.Parameters.Add("@FridayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Friday_HH_Plant2.Text + ":" + cbo_PPOH_Friday_MM_Plant2.Text;
                cmd.Parameters.Add("@SaturdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Saturday_HH_Plant2.Text + ":" + cbo_PPOH_Saturday_MM_Plant2.Text;
                cmd.Parameters.Add("@SundayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Sunday_HH_Plant2.Text + ":" + cbo_PPOH_Sunday_MM_Plant2.Text;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }


            //Added by Umesh fir Plant 3


            using (SqlCommand cmd = new SqlCommand("UpdateDataPPOHReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Monday", SqlDbType.VarChar).Value = mondayPlant3;
                cmd.Parameters.Add("@Tuesday", SqlDbType.VarChar).Value = TuesdayPlant3;
                cmd.Parameters.Add("@Wednesday", SqlDbType.VarChar).Value = WeddayPlant3;
                cmd.Parameters.Add("@Thursday", SqlDbType.VarChar).Value = ThursdayPlant3;
                cmd.Parameters.Add("@Friday", SqlDbType.VarChar).Value = FridayPlant3;
                cmd.Parameters.Add("@Saturday", SqlDbType.VarChar).Value = SatdayPlant3;
                cmd.Parameters.Add("@Sunday", SqlDbType.VarChar).Value = SundayPlant3;
                cmd.Parameters.Add("@PPOH", SqlDbType.VarChar).Value = PPOHPlant3;
                cmd.Parameters.Add("@SoilFactor", SqlDbType.VarChar).Value = SoilFactor;
                cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = 3;
                cmd.Parameters.Add("@WeightDistribution", SqlDbType.VarChar).Value = WeightRatioPlant3;
                cmd.Parameters.Add("@MondayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Monday_HH_Plant3.Text + ":" + cbo_PPOH_Monday_MM_Plant3.Text;
                cmd.Parameters.Add("@TuesdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Tuesday_HH_Plant3.Text + ":" + cbo_PPOH_Thursday_MM_Plant3.Text;
                cmd.Parameters.Add("@WednesdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Wednesday_HH_Plant3.Text + ":" + cbo_PPOH_Wednesday_MM_Plant3.Text;
                cmd.Parameters.Add("@ThursdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Thursday_HH_Plant3.Text + ":" + cbo_PPOH_Thursday_MM_Plant3.Text;
                cmd.Parameters.Add("@FridayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Friday_HH_Plant3.Text + ":" + cbo_PPOH_Friday_MM_Plant3.Text;
                cmd.Parameters.Add("@SaturdayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Saturday_HH_Plant3.Text + ":" + cbo_PPOH_Saturday_MM_Plant3.Text;
                cmd.Parameters.Add("@SundayStartTime", SqlDbType.VarChar).Value = cbo_PPOH_Sunday_HH_Plant3.Text + ":" + cbo_PPOH_Sunday_MM_Plant3.Text;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }

        }

        private void customLabel16_Click(object sender, EventArgs e)
        {

        }

        private void grpButtons_Enter(object sender, EventArgs e)
        {

        }

        private void tabEmail_Click(object sender, EventArgs e)
        {

        }

        private void customDecimalTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_SoilFactorPPOH_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabCSREmail_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as TabControl).SelectedTab.Text == "RewashCleanPieceWtAvg")
            {
                BindCustomerComboBox();
                BindCategoryComboBoxs();
            }

        }
        private void BindCustomerComboBox()
        {
            try
            {
                DataSet ds = Common.Inline_Process("select Id,DeliverToName from Customer where ([Status] <> 2  and [IsDeleted] = 0) order by DeliverToName asc");
                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    this.CustomerCombo.DataSource = dt;
                    this.CustomerCombo.DisplayMember = "DeliverToName";
                    this.CustomerCombo.ValueMember = "Id";
                    this.CustomerCombo.SelectedItem = null;
                    this.CustomerCombo.SelectedText = "--select--";
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        private void BindCategoryComboBoxs()
        {
            try
            {

                BindCategoryComboBox1();
                BindCategoryComboBox2();
                BindCategoryComboBox3();
                BindCategoryComboBox4();

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void BindCategoryComboBox1()
        {
            DataSet ds = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds != null)
            {
                DataTable dt = ds.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "CategoryName";
                    comboBox1.ValueMember = "Id";
                    comboBox1.SelectedValue = 1;
                }
            }
        }
        private void BindCategoryComboBox2()
        {
            DataSet ds1 = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds1 != null)
            {
                DataTable dt1 = ds1.Tables[0];
                if (dt1.Rows.Count > 0)
                {
                    comboBox2.DataSource = dt1;
                    comboBox2.DisplayMember = "CategoryName";
                    comboBox2.ValueMember = "Id";
                    comboBox2.SelectedValue = 2;
                }
            }
        }
        private void BindCategoryComboBox3()
        {
            DataSet ds2 = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds2 != null)
            {
                DataTable dt2 = ds2.Tables[0];
                if (dt2.Rows.Count > 0)
                {
                    comboBox3.DataSource = dt2;
                    comboBox3.DisplayMember = "CategoryName";
                    comboBox3.ValueMember = "Id";
                    comboBox3.SelectedValue = 3;
                }
            }
        }
        private void BindCategoryComboBox4()
        {
            DataSet ds3 = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds3 != null)
            {
                DataTable dt3 = ds3.Tables[0];
                if (dt3.Rows.Count > 0)
                {
                    comboBox4.DataSource = dt3;
                    comboBox4.DisplayMember = "CategoryName";
                    comboBox4.ValueMember = "Id";
                    comboBox4.SelectedValue = 4;
                }
            }
        }
        private void txtUniversalEmailRecipient1Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient1Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient1Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient1Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient2Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient2Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient2Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient2Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient3Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient3Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient3Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient3Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient4Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient4Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient4Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient4Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient5Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient5Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient5Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient5Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient1Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient1Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient1Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient1Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient2Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient2Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient2Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient2Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient3Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient3Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient3Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient3Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient4Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient4Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient4Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient4Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient5Production_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient5Production.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient5Production.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient5Production.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient1Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient1Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient1Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient1Billing.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient2Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient2Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient2Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient2Billing.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient3Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient3Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient3Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient3Billing.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient4Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient4Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient4Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient4Billing.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient5Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient5Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient5Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient5Billing.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient1Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient1Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient1Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient1Billing.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient2Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient2Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient2Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient2Billing.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient3Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient3Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient3Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient3Billing.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient4Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient4Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient4Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient4Billing.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient5Billing_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient5Billing.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient5Billing.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient5Billing.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient1CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient1CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient1CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient1CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient2CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient2CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient2CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient2CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient3CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient3CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient3CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient3CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient4CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient4CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient4CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient4CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient5CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient5CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient5CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient5CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient1CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient1CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient1CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient1CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient2CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient2CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient2CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient2CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient3CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient3CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient3CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient3CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient4CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient4CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient4CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient4CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient5CustomerService_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient5CustomerService.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient5CustomerService.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient5CustomerService.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient1Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient1Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient1Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient1Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient2Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient2Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient2Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient2Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient3Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient3Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient3Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient3Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient4Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient4Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient4Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient4Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient5Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient5Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient5Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient5Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient1Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient1Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient1Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient1Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient2Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient2Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient2Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient2Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient3Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient3Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient3Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient3Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient4Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient4Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient4Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient4Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient5Maintenance_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient5Maintenance.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient5Maintenance.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient5Maintenance.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient1LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient1LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient1LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient1LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient2LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient2LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient2LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient2LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient3LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient3LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient3LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient3LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient4LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient4LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient4LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient4LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtUniversalEmailRecipient5LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtUniversalEmailRecipient5LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtUniversalEmailRecipient5LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtUniversalEmailRecipient5LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient1LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient1LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient1LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient1LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient2LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient2LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient2LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient2LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient3LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient3LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient3LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient3LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient4LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient4LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient4LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient4LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtBccRecipient5LeaderShip_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBccRecipient5LeaderShip.Text))
                {
                    bool validateEmail = Classes.Common.IsEmailValid(txtBccRecipient5LeaderShip.Text.Trim());

                    if (!validateEmail)
                    {
                        Common.ShowMessage("Please enter valid email id");
                        txtBccRecipient5LeaderShip.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtWeightDistributionForPlant2_TextChanged(object sender, EventArgs e)
        {
            // Check if the TextBox contains any text
            if (!string.IsNullOrEmpty(txtWeightDistributionForPlant2.Text))
            {
                int WeightdistributionForPlant2 = Int32.Parse(txtWeightDistributionForPlant2.Text);
                // Try to parse the input text to an integer
                // If the value is greater than 100, set it to 100
                if (WeightdistributionForPlant2 > 100)
                {
                    txtWeightDistributionForPlant2.Text = "100";
                    txtWeightDistributionForPlant3.Text = "0";
                }
                else
                {

                    txtWeightDistributionForPlant3.Text = (100 - WeightdistributionForPlant2).ToString();
                }
            }
        }

        private void txtWeightDistributionForPlant3_TextChanged(object sender, EventArgs e)
        {
            // Check if the TextBox contains any text
            if (!string.IsNullOrEmpty(txtWeightDistributionForPlant3.Text))
            {
                int WeightdistributionForPlant3 = Int32.Parse(txtWeightDistributionForPlant3.Text);
                // Try to parse the input text to an integer
                // If the value is greater than 100, set it to 100
                if (WeightdistributionForPlant3 > 100)
                {
                    txtWeightDistributionForPlant3.Text = "100";
                    txtWeightDistributionForPlant2.Text = "0";
                }
                else
                {

                    txtWeightDistributionForPlant2.Text = (100 - WeightdistributionForPlant3).ToString();
                }
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow backspace and colon characters
            if (e.KeyChar == '\b' || e.KeyChar == ':')
            {
                return;
            }

            // Allow digits only
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = (TextBox)sender;
            string input = textBox.Text + e.KeyChar;

            // Validate the hh:mm tt format
            if (input.Length > 8)
            {
                e.Handled = true;
            }
        }
        class RewashByCategoryCpwt
        {
            public int CategoryId { get; set; }
            public int CustomerId { get; set; }
            public decimal CleanPeiceAvgWt { get; set; } 
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsValid())
                {                   
                        DataSet data=Common.Inline_Process(String.Format("select count(CustomerId) as Count from RewashByCategoryCpwtTbl where CustomerId={0}", CustomerCombo.SelectedValue));
                        int Cnt=Convert.ToInt32(data.Tables[0].Rows[0]["Count"]);
                        if (Cnt == 0)
                        {
                            int CustId = Convert.ToInt32(CustomerCombo.SelectedValue);
                            List<RewashByCategoryCpwt> items = new List<RewashByCategoryCpwt>();
                            items.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox1.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric1.Value) });
                            items.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox2.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric2.Value) });
                            items.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox3.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric3.Value) });
                            items.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox4.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric4.Value) });
                            foreach (var obj in items)
                            {
                                string Qry = String.Format("insert into RewashByCategoryCpwtTbl values ({0},{1},{2},'{3}')", obj.CustomerId, obj.CategoryId, obj.CleanPeiceAvgWt,DateTime.Now.ToString());
                                int i = Common.Inline_ExecuteNonQry(Qry);
                            }
                            MessageBox.Show("Data has been saved successfully");
                        }
                        else
                        {
                            int CustId = Convert.ToInt32(CustomerCombo.SelectedValue);
                            List<RewashByCategoryCpwt> item = new List<RewashByCategoryCpwt>();
                            item.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox1.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric1.Value) });
                            item.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox2.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric2.Value) });
                            item.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox3.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric3.Value) });
                            item.Add(new RewashByCategoryCpwt { CustomerId = CustId, CategoryId = Convert.ToInt32(comboBox4.SelectedValue), CleanPeiceAvgWt = Convert.ToDecimal(Numeric4.Value) });
                            foreach (var obj in item)
                            {
                                string Qry = String.Format("update RewashByCategoryCpwtTbl set CleanPieceWtAvg={0}, DateTime='{3}' where CategoryId={1} and CustomerId={2}", obj.CleanPeiceAvgWt, obj.CategoryId,obj.CustomerId,DateTime.Now );
                                int i = Common.Inline_ExecuteNonQry(Qry);
                            }
                            MessageBox.Show("Data has been saved successfully");
                        }
                    }                   
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        private bool IsValid()
        {
            bool _isValid = true;
            if(CustomerCombo.SelectedValue == null)
            {
                MessageBox.Show("Please Select a Customer");
                _isValid = false;
                return _isValid;
            }        
            if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null || comboBox3.SelectedValue == null || comboBox4.SelectedValue == null)
            {
                MessageBox.Show("Please Select a Category");
                _isValid = false;
                return _isValid;
            }        
            return _isValid;
        }
        private void CustomerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CustomerCombo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (CustomerCombo.SelectedValue != null)
            {
                DataSet ds = Common.Inline_Process(String.Format("select * from RewashByCategoryCpwtTbl where CustomerId={0} order by CategoryId asc", CustomerCombo.SelectedValue));
                if (ds != null)
                {
                    DataTable dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            int CategoryId = Convert.ToInt32(row["CategoryId"]);
                            decimal CleanPieceWtAvg = Convert.ToDecimal(row["CleanPieceWtAvg"]);
                            if (CategoryId==1)
                            {
                                comboBox1.SelectedValue = CategoryId;
                                Numeric1.Value = CleanPieceWtAvg;
                            }
                            if(CategoryId == 2)
                            {
                                comboBox2.SelectedValue = CategoryId;
                                Numeric2.Value = CleanPieceWtAvg;
                            }
                            if(CategoryId == 3)
                            {
                                comboBox3.SelectedValue = CategoryId;
                                Numeric3.Value = CleanPieceWtAvg;
                            }
                            if(CategoryId == 4)
                            {
                                comboBox4.SelectedValue = CategoryId;
                                Numeric4.Value = CleanPieceWtAvg;
                            }
                            
                        }
                    }
                    else
                    {
                        ResetControl();
                    }
                }
            }
        }
        private void ResetControl()
        {
            Decimal CleanPeiceAvgWt = Convert.ToDecimal(0.00);
            Numeric1.Value = CleanPeiceAvgWt;
            Numeric2.Value = CleanPeiceAvgWt;
            Numeric3.Value = CleanPeiceAvgWt;
            Numeric4.Value = CleanPeiceAvgWt;
        }

        private void tabPgResources_Click(object sender, EventArgs e)
        {

        }
        //private bool IsValidTimeFormat(string input)
        //{
        //    // Parse the input string and check if it's a valid time
        //    if (DateTime.TryParseExact(input, "hh:mm tt", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, DateTime.Now))
        //    {
        //        return true;    
        //    }

        //    return false;
        //}




        //private void PrintRecentDM()
        //{
        //    string dirPath =string.Empty;
        //    string filePath=string.Empty;

        //    dirPath = BL.SystemSettings.SystemSettingsSelectValue(
        //          Convert.ToString(Enums.SystemSettingsEnum.EmailFilePath), true);


        //    //Added a new condition for CCT Print Path to Print the Report thru Cart Packer Screen by Ravi K on 13th Jun 2013
        //    if (!string.IsNullOrEmpty(dirPath))
        //    {
        //        if (this.ReportName == ReportNameEnum.ISPickupRecord || this.ReportName == ReportNameEnum.ISNew)
        //        {
        //            filePath = dirPath + customerName + "\\" + IncomingSoilNumber + ".pdf";
        //        }
        //        else if ((this.ReportName == ReportNameEnum.CartTicket) || (this.ReportName == ReportNameEnum.IncomingSoilCCT))
        //        {
        //            filePath = dirPath + customerName + "\\" + CCTNumber.Trim() + ".pdf";
        //        }
        //        else
        //        {
        //            filePath = dirPath + customerName + "\\" + dMNumber + ".pdf";
        //        }
        //    }
        //}
    }
}
