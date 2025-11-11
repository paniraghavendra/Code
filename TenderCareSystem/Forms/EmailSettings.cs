using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class EmailSettings : Form
    {
        public EmailSettings()
        {
            InitializeComponent();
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

        private void SaveData()
        {
            try
            {

            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function inserts values for email settings into database.
        /// Created By  : Umesh W.    Date : 25-May-2023
        /// Modified By : Umesh W.    Date : 25-May-2023
        /// </summary>
        private void OnOKClick()
        {

            #region General setting insert update

            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailMailServer)
            //    , this.txtMailServer.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailFromAddress)
            //    , this.txtFrom.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailPassword)
            //    , this.txtPassword.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailFilePath)
            //    , this.txtFilePath.Text.Trim(), true);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailPort)
            //    , this.txtPort.Text.Trim(), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailConnectionType)
            //    , VC.ToString(this.cboConnectionType.SelectedIndex), false);
            //BL.SystemSettings.SystemSettingsInsertUpdate(
            //    VC.ToString(Enums.SystemSettingsEnum.EmailUserName)
            //    , this.txtUserName.Text.Trim(), false);

            #endregion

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

            this.Close();
        }

        private void EmailSettings_Load(object sender, EventArgs e)
        {
            this.cboConnectionType.SelectedIndex = 0;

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
              VC.ToString(Enums.SystemSettingsEnum.EmailDisplayNameProduction), false);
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

        private void customButton1_Click(object sender, EventArgs e)
        {
            APITestForm objForm = new APITestForm();
            objForm.ShowDialog();
        }
    }
}
