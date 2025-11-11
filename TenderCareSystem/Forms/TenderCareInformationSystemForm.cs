using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Diagnostics;
using TenderCareSystem.Enums;
using TenderCareSystem.ReportForms;
using Microsoft.Win32;
using System.Configuration;
using System.IO;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// TenderCareInformationSystemForm.cs - File name : This class file is the code behind file 
    /// for TenderCareInformationSystemForm, 
    /// which is a main form for TCIS, all the menus get call from this form
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : +
    /// Modified By     : Suvarna S.
    /// Modified Date   : Gets updated frequently when need to call any new form from the main menu
    /// Modified Reason : 
    /// </history>

    public partial class TenderCareInformationSystemForm : BaseForm
    {



        #region Private variables

        private static string userName;
        private static int userID;
        private static byte userType;
        private static DateTime loggedInTime;
        // User permissions code has been commented, as client may want this feature in future
        //private bool flagShowDialog = false;
        private static string appVersion = string.Empty;
        public static string computerName;
        public static Timer timeoutTimer;

        //Added by Umesh on 4th Feb 2025 to store users info and send it to screen
        public static string currentUserInfo = string.Empty;
        private string mnuItem = string.Empty;
        private string machineName = string.Empty;
        private string plantName = string.Empty;
        private BO.LinenItemBO boLinenItem = new BO.LinenItemBO();
        #endregion Private variables

        #region Public properties

        public static string UserName
        {
            set
            {
                userName = value;
            }
            get
            {
                return userName;
            }
        }

        public static int UserID
        {
            set
            {
                userID = value;
            }
            get
            {
                return userID;
            }
        }

        public static byte UserType
        {
            set
            {
                userType = value;
            }
            get
            {
                return userType;
            }
        }

        public static DateTime LoggedInTime
        {
            set
            {
                loggedInTime = value;
            }
            get
            {
                return loggedInTime;
            }
        }

        public static string AppVersion
        {
            set
            {
                appVersion = value;
            }
            get
            {
                return appVersion;
            }
        }

        public string MnuItem
        {
            set
            {
                this.mnuItem = value;
            }
            get
            {
                return this.mnuItem;
            }
        }
        #endregion Public properties

        #region Constructors

        public TenderCareInformationSystemForm()
        {
            InitializeComponent();
            //timeoutTimer.Interval = 5000;           
        }

        #endregion Constructors

        #region Events

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Classes.Log.CreateMenuLogFile("Exit");
                Application.Exit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified By : Ravi K        Date : 20th Feb 2013
        /// Mod Reason  :  Removed Datettime Parameter as 
        ///                when Capturing Server Datetime while 
        ///                inserting entry, Logout times also need 
        ///                to captured as that of the Server.
        /// Modified By : Ravi K        Date : 06th Mar 2013
        /// Remarks: Added a function to pickup the changed format of the Version info
        /// Modified By : Ravi K        Date : 28th May 2013
        /// Remarks: Added if Condition to Validate and Make the Cart Audit Log MenuItem 
        ///          Visible only to the specific user
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TenderCareInformationSystemForm_Load(object sender, EventArgs e)
        {

            currentUserInfo = Classes.Common.getCurrentSystemInfoForScreenCaption();

            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());


            //Added by Umesh on 02/07/2023 for creating the folders customer wise

            Classes.MonthlyFoldersForClients.CreatMonthlyFoldersOfClient();

            try
            {
                appVersion = GetVersionInfo();
                //System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.ToString();

                BL.User.UserUpdateLoggedOnOutTime(userID, appVersion, true);


                //Added by Umesh on 11/01/2023
                DataTable dt = BL.AutomationSettings.GetAutomationSettings();
                int AutoLogoutTimer = 0;
                string ReportName = string.Empty;
                string ScheduledTime = string.Empty;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ReportName = dt.Rows[i]["ReportName"].ToString();
                    ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();

                    if (ReportName == "AutoLogoutTimer")
                    {
                        AutoLogoutTimer = Convert.ToInt32(ScheduledTime) / 60;
                    }
                }

                //int autologouttimer = Convert.ToInt32(ConfigurationManager.AppSettings["AutoLogoutTimer"].ToString());

                //MessageBox.Show("Last used Time" + LastUsedDateTime + "  Time difference "+timeDifference.ToString());


                TimeSpan time = TimeSpan.FromMinutes(AutoLogoutTimer);
                DateTime dateTime = DateTime.Today.Add(time);
                string displayTime = dateTime.ToString("mm:ss");
                //sstLblUsername.Text = " Logged in user - " + userName +
                //                      "                               Logged in date && time - " + loggedInTime;

               

                //Written by Ravi K on 28th May 2013 for allowing only specific users to write the 
                //Cart Details to the Audit Log.
                if ((UserType == 1) || (UserType == 2) || (UserType == 10))
                {
                    this.cartAuditLogToolStripMenuItem.Visible = true;
                }
                else
                {
                    this.cartAuditLogToolStripMenuItem.Visible = false;
                }

                // Temp comment
                //// Get user type and disable Help\Diagnostics\Serial Communications menu
                //List<Entities.User> objUserList = BL.User.UserSelectSingleID(userID);
                //if (objUserList[0].UserType != 1)
                //{
                //    diagnosticsToolStripMenuItem.Visible = false;
                //}

                computerName = System.Environment.MachineName;

                //written by Ravi K on 30th Sep 2013
                //if (System.IO.File.Exists("C:\\tcis\\PCName.txt"))
                //{
                //    System.IO.StreamReader strPCName = new System.IO.StreamReader("C:\\tcis\\PCName.txt");

                //    machineName = strPCName.ReadToEnd();
                //}
                //commented above code and added below to change the file name
                if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
                {
                    //commented and added by Umesh on 11/07/2022 for getting 2nd line 
                    
                    //System.IO.StreamReader strPCName = new System.IO.StreamReader("C:\\tcis\\ThisPc.txt");
                    //machineName = strPCName.ReadToEnd();

                    machineName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(1);
                    plantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
                    
                    if (machineName == "")
                    {
                        Classes.Common.ShowMessage("Please Check the ThisPc.txt file");
                    }
                }
                else
                {
                    Classes.Common.ShowMessage("Please Check the ThisPc.txt file");
                }



                //else if (System.IO.File.Exists(Application.StartupPath + "\\PCNameCP1.txt"))
                //{
                //    System.IO.StreamReader strPCName = new System.IO.StreamReader(Application.StartupPath + "\\PCNameCP1.txt");

                //    machineName = strPCName.ReadToEnd();
                //}


                 //TCIS Ver. 01.10.07.05  |  Location:  Plant 2  |  Device: North Truck Dock PC  |  User: r  |  Current login 7/5/2023 21:53:05.

                //Updated the label of bottom


                //sstLblUsername.Text = " Logged in user - " + userName +
                //      "                               Current login - " + loggedInTime +
                //      "                               Auto logout in - " + displayTime;

                this.Text = Text + " Ver. - " + GetVersionInfo() + " - " +
                    //System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.ToString() + " - " +
                    "Login : " + userName;

                this.Text = " Ver. - " + GetVersionInfo() + "                  " + "Location-  " + plantName + "        |        " + "Device-  " + machineName + "        |        " + "User-  " + userName + "        |        " + "Current login - " + loggedInTime + "        |        " + "Auto logout in - " + displayTime;

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                //TenderCareSystem.Classes.Utilities.RefreshMemoryFootprintInBackground(true); //refresh memoryfootprint instantly first
                //TenderCareSystem.Classes.Utilities.StartMemoryFootPrintMonitor(10, 35); //start periodic cleanup
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ChangePasswordForm objChangePasswordForm = new ChangePasswordForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + changePasswordToolStripMenuItem.Text.TrimStart('&'));
                    objChangePasswordForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void editorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartListForm objManageCartsForm = new CartListForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + editorsToolStripMenuItem.Text);

                    // User permissions code has been commented, as client may want this feature in future
                    //flagShowDialog = Classes.AccessPermission.UserPermissions
                    //(TransactionTypeEnum.Cart, TenderCareInformationSystemForm.UserID, objManageCartsForm);
                    //if (flagShowDialog)
                    //{
                    objManageCartsForm.ShowDialog();
                    //}
                    //else
                    //{
                    //    Classes.Common.ShowMessage("You do not have enough access permissions");
                    //}
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void editorsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CustomerListForm objManageCustomersForm = new CustomerListForm(currentUserInfo+  customersToolStripMenuItem.Text.Remove(1, 1));
                    // User permissions code has been commented, as client may want this feature in future
                    //flagShowDialog = Classes.AccessPermission.UserPermissions
                    //(TransactionTypeEnum.Customer, TenderCareInformationSystemForm.UserID, objManageCustomersForm);
                    //if (flagShowDialog)
                    //{
                    Classes.Log.CreateMenuLogFile(customersToolStripMenuItem.Text.Remove(1, 1) + "\\" + editorsToolStripMenuItem1.Text);
                    objManageCustomersForm.ShowDialog();
                    //}
                    //else
                    //{
                    //    Classes.Common.ShowMessage("You do not have enough access permissions");
                    //}
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void manifestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ManifestListForm objManifestListForm = new ManifestListForm(currentUserInfo +  productionToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + manifestsToolStripMenuItem.Text);
                    objManifestListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {

                //Added by Umesh Auto logged out functionality
                BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

                //if (Classes.Common.GetDatabaseVersion(this))
                //{
                UserListForm objManageUsersForm = new UserListForm(systemToolStripMenuItem.Text.TrimStart('&'));
                // User permissions code has been commented, as client may want this feature in future
                //flagShowDialog = Classes.AccessPermission.UserPermissions
                //(TransactionTypeEnum.User, TenderCareInformationSystemForm.Use+rID, objManageUsersForm);            
                //if (flagShowDialog)
                //{
                Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + usersToolStripMenuItem.Text.TrimStart('&'));
                objManageUsersForm.ShowDialog();
                //}
                //else
                //{
                //    Classes.Common.ShowMessage("You do not have enough access permissions");
                //}
                //}

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cleanOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OutgoingCleanForm objOutgoingCleanForm = new OutgoingCleanForm(currentUserInfo +  productionToolStripMenuItem.Text.TrimStart('&'));
                    objOutgoingCleanForm.EnableDisableButtonControls(false);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + cleanOutToolStripMenuItem.Text);
                    objOutgoingCleanForm.ShowDialog();


                    //OutgoingCleanForm objOutgoingCleanForm = 
                    //new OutgoingCleanForm(productionToolStripMenuItem.Text.TrimStart('&'));
                    //Classes.ApplicationIdle AppEvents = new Classes.ApplicationIdle();

                    //Application.Idle += new EventHandler(AppEvents.OnIdle);
                    //objOutgoingCleanForm.ShowDialog();iyy
                    //Application.Run(objOutgoingCleanForm);

                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void toDoListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ToDoListForm objToDoListForm = new ToDoListForm(systemToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + toDoListToolStripMenuItem.Text.TrimStart('&'));
                    objToDoListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void assignCartsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (Classes.Common.GetDatabaseVersion(this))
            //    {
            //        CleanCartAssignmentForm objPerformCleanCartAssignmentForm =
            //            new CleanCartAssignmentForm(productionToolStripMenuItem.Text.TrimStart('&'));
            //        Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + assignCartsToolStripMenuItem.Text.Trim('&'));
            //        objPerformCleanCartAssignmentForm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void maintenanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartMaintenanceForm objPerformCartMaintenanceForm =
                        new CartMaintenanceForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + maintenanceToolStripMenuItem.Text);
                    objPerformCartMaintenanceForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void sortingLaborToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SortingLaborForm objManageSortingLaborForm =
                        new SortingLaborForm(productionToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + sortingLaborToolStripMenuItem.Text);
                    objManageSortingLaborForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rewashAndReturnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    RewashAndReturnForm objManageRewashAndReturnForm =
                        new RewashAndReturnForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + rewashAndReturnToolStripMenuItem.Text);
                    objManageRewashAndReturnForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void inventoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InventoryForm objInventoryForm = new InventoryForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + inventoryToolStripMenuItem.Text);
                    objInventoryForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rushOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void itemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    LaundryItemListForm objManageLaundryItemsForm =
                        new LaundryItemListForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + itemsToolStripMenuItem.Text.TrimStart('&'));
                    objManageLaundryItemsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void itemCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    LaundryItemCategoryListForm objManageItemCategoryForm =
                        new LaundryItemCategoryListForm(currentUserInfo + itemsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + itemCategoryToolStripMenuItem.Text.TrimStart('&'));
                    objManageItemCategoryForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoicingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoiceOptionsForm objInvoiceOptionsForm =
                        new InvoiceOptionsForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + invoicingToolStripMenuItem.Text);
                    objInvoiceOptionsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void equipmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentListForm objEquipmentListForm = new EquipmentListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + equipmentsToolStripMenuItem.Text);
                    objEquipmentListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void customerUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CustomerUserListForm objCustomerUserListForm =
                        new CustomerUserListForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + customerUserToolStripMenuItem.Text);
                    objCustomerUserListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void TenderCareInformationSystemForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                Application.Exit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                AboutForm objAboutForm = new AboutForm(helpToolStripMenuItem.Text.TrimStart('&'));
                Classes.Log.CreateMenuLogFile(helpToolStripMenuItem.Text.TrimStart('&') + "\\" + aboutToolStripMenuItem.Text);
                objAboutForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void sizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SizeListForm objSizeListForm = new SizeListForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + sizeToolStripMenuItem.Text);
                    objSizeListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void customerDivisionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CustomerDivisionListForm objCustomerDivisionListForm =
                        new CustomerDivisionListForm(currentUserInfo +  customersToolStripMenuItem.Text.Remove(1, 1));
                    Classes.Log.CreateMenuLogFile(customersToolStripMenuItem.Text.Remove(1, 1) + "\\" + customerDivisionToolStripMenuItem.Text);
                    objCustomerDivisionListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void assetGroupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentHeadsListForm objEquipmentHeadsListForm =
                        new EquipmentHeadsListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1)
                        , EquipmentHeadsEnum.AssetGroup);
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + assetGroupToolStripMenuItem.Text);
                    objEquipmentHeadsListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentHeadsListForm objEquipmentHeadsListForm =
                        new EquipmentHeadsListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1)
                    , EquipmentHeadsEnum.Category);
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + categoryToolStripMenuItem.Text);
                    objEquipmentHeadsListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void typeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentHeadsListForm objEquipmentHeadsListForm =
                        new EquipmentHeadsListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1)
                    , EquipmentHeadsEnum.Type);
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + typeToolStripMenuItem.Text);
                    objEquipmentHeadsListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void designationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentHeadsListForm objEquipmentHeadsListForm =
                        new EquipmentHeadsListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1)
                    , EquipmentHeadsEnum.Designation);
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + designationToolStripMenuItem.Text);
                    objEquipmentHeadsListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartTrackingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartTrackingReportForm objCartTrackingReportForm = new CartTrackingReportForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&')  + "\\"+ reportsToolStripMenuItem.Text.TrimStart('&') );
                    objCartTrackingReportForm.MdiParent = this;
                    objCartTrackingReportForm.ReportNameEnum = ReportNameEnum.CartTracking;
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + cartTrackingToolStripMenuItem.Text);
                    objCartTrackingReportForm.Show();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartHistoryReportForm objCartHistoryReportForm = new CartHistoryReportForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') +"\\" +  reportsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objCartHistoryReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void subassemblyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EquipmentHeadsListForm objEquipmentHeadsListForm =
                        new EquipmentHeadsListForm(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1)
                   , EquipmentHeadsEnum.Subassembly);
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + subassemblyToolStripMenuItem.Text);
                    objEquipmentHeadsListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void vendorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    VendorListForm objVendorListForm = new VendorListForm
                        (plantMaintenanceToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(plantMaintenanceToolStripMenuItem.Text.Remove(6, 1) + "\\" + vendorToolStripMenuItem.Text);
                    objVendorListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date: 18th Oct 2013
        /// Remarks: Added ComputerName variable to display the name
        ///          of the PC in the Resources Tab.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SystemSettingsForm objSystemSettingsForm = new SystemSettingsForm
                        (currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&'));
                    objSystemSettingsForm.MachineName = computerName;
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + settingsToolStripMenuItem.Text.TrimStart('&'));
                    objSystemSettingsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void TenderCareInformationSystemForm_Activated(object sender, EventArgs e)
        {

        }

        //private void timer1_Tick(object sender, EventArgs e)
        //{
        //    timer1.Start();

        //}

        private void serialCommunicaitonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //SerialCommunicationFrom objSerialCommunicationFrom = new SerialCommunicationFrom();
                //objSerialCommunicationFrom.Show();
                //ProcessStartInfo info = new ProcessStartInfo
                //    (@"D:\Suvarna_Workspace\Richard Spielman\Code\TenderCareSystem\TenderCareSystem\bin
                //\Debug\ConsoleApplicationHelp\SerialPortCommunicationConsoleApp.exe");
                //info.UseShellExecute = false;
                //info.RedirectStandardError = true;
                //info.RedirectStandardInput = true;
                //info.RedirectStandardOutput = true;
                //info.CreateNoWindow = true;
                //info.ErrorDialog = false;
                //info.WindowStyle = ProcessWindowStyle.Hidden;

                //Process process = Process.Start(info);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void serialCommunicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                SerialCommunicationFrom objSerialCommunicationFrom =
                    new SerialCommunicationFrom(helpToolStripMenuItem.Text.TrimStart('&')
                        + "\\" + diagnosticsToolStripMenuItem.Text.TrimStart('&'));
                Classes.Log.CreateMenuLogFile(helpToolStripMenuItem.Text.TrimStart('&') + "\\" + diagnosticsToolStripMenuItem.Text + "\\" + serialCommunicationsToolStripMenuItem.Text);
                objSerialCommunicationFrom.ShowDialog();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartColorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartColorEditorForm objCartColorEditorForm = new CartColorEditorForm
                        (currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + cartColorsToolStripMenuItem.Text);
                    objCartColorEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartManualTransferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                //Added Yogesh Guglae 14-June-2019 As per discussion with Ricahrd, shift the current Manual Tranfer report into Carts\Report
                //and add replace (CartManulaTransferForm) it to CartManulaTransferLogForm
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartDirectTransfer objManageCartsForm = new CartDirectTransfer(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + cartManualTransferToolStripMenuItem1.Text);
                    //CartDirectTransfer objCartManualTransferLogForm = new CartDirectTransfer();
                    //objCartManualTransferLogForm.MdiParent = this;
                    objManageCartsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void percentileReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    PercentileReportForm objPercentileReportForm =
                        new PercentileReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + percentileReportToolStripMenuItem.Text);
                    objPercentileReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ancillaryChargesEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    AncillaryChargesListForm objAncillaryChargesForm =
                        new AncillaryChargesListForm(currentUserInfo + ancillaryChargesEditorToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + ancillaryChargesEditorToolStripMenuItem.Text);
                    objAncillaryChargesForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void ancillaryChargesApplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    AncillaryChargesApplierForm objAncillaryChargesApplierForm =
                        new AncillaryChargesApplierForm(currentUserInfo + ancillaryChargesEditorToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + ancillaryChargesApplierToolStripMenuItem.Text);
                    objAncillaryChargesApplierForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void initialScanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DataChangeTrackingLinenItemOptionsForm objItemDataTracking =
                        new DataChangeTrackingLinenItemOptionsForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + initialScanToolStripMenuItem.Text.TrimStart('&'));
                    objItemDataTracking.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void linenItemDataTrackingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DataChangeTrackingLinenItemsForm objItemDataTracking =
                        new DataChangeTrackingLinenItemsForm(currentUserInfo +  itemsToolStripMenuItem1.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + linenItemDataTrackingToolStripMenuItem.Text.TrimStart('&'));
                    objItemDataTracking.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void editorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SuppliesListForm objManageUtilitiesAndSuppliesForm =
                        new SuppliesListForm(efficiencyToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + suppliesToolStripMenuItem.Text + "\\" + editorToolStripMenuItem.Text);
                    objManageUtilitiesAndSuppliesForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void editorToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    UtilitiesListForm objUtilitiesListForm = new UtilitiesListForm(efficiencyToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + utilitiesToolStripMenuItem.Text + "\\" + editorToolStripMenuItem1.Text);
                    objUtilitiesListForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void updateDailyReadingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    //UpdateDailyReadingListForm objUpdateDailyReadingUtilityItemForm =
                    //    new UpdateDailyReadingListForm(efficiencyToolStripMenuItem.Text.Remove(6, 1), 0);
                    //objUpdateDailyReadingUtilityItemForm.ShowDialog();

                    UpdateDailyReadingSelectForm objUpdateDailyReadingSelectForm =
                      new UpdateDailyReadingSelectForm(efficiencyToolStripMenuItem.Text.Remove(6, 1), 0);
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + suppliesToolStripMenuItem.Text + "\\" + updateDailyReadingToolStripMenuItem.Text);
                    objUpdateDailyReadingSelectForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void updateDailyReadingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    //UpdateDailyReadingListForm objUpdateDailyReadingUtilityItemForm =
                    //   new UpdateDailyReadingListForm(efficiencyToolStripMenuItem.Text.Remove(6, 1), 1);
                    //objUpdateDailyReadingUtilityItemForm.ShowDialog();

                    UpdateDailyReadingSelectForm objUpdateDailyReadingSelectForm =
                       new UpdateDailyReadingSelectForm(efficiencyToolStripMenuItem.Text.Remove(6, 1), 1);
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + utilitiesToolStripMenuItem.Text + "\\" + updateDailyReadingToolStripMenuItem1.Text);
                    objUpdateDailyReadingSelectForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void updateDailyValuesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    UpdateDailyValueForm objUpdateDailyValueForm =
                        new UpdateDailyValueForm(efficiencyToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + laborToolStripMenuItem.Text + "\\" + updateDailyValuesToolStripMenuItem.Text);
                    objUpdateDailyValueForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void productionLevelReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionLevelReportForm objProductionLevelReportForm =
                        new ProductionLevelReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionLevelReportToolStripMenuItem.Text);
                    objProductionLevelReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void eventLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EventLogForm objEventLogForm = new EventLogForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&')
                            + "\\" + logsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + logsToolStripMenuItem.Text.TrimStart('&') + "\\"
                        + eventLogToolStripMenuItem.Text.TrimStart('&'));
                    objEventLogForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void errorLogToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ErrorLogForm objErrorLogForm = new ErrorLogForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&')
                            + "\\" + logsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + logsToolStripMenuItem.Text.TrimStart('&') + "\\"
                        + errorLogToolStripMenuItem1.Text.TrimStart('&'));
                    objErrorLogForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void emailLogToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EmailLogForm objEmailLogForm =
                        new EmailLogForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&')
                            + "\\" + logsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + logsToolStripMenuItem.Text.TrimStart('&') + "\\" 
                        + emailLogToolStripMenuItem1.Text.TrimStart('&'));
                    objEmailLogForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void productionLevelReportHourlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionLevelReportHourlyForm objProductionLevelReportForm =
                        new ProductionLevelReportHourlyForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionLevelReportHourlyToolStripMenuItem.Text);
                    objProductionLevelReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void itemOnDMsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ItemReferencesReportForm objItemReferencesReportForm =
                        new ItemReferencesReportForm();
                    objItemReferencesReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartScannerForDMsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartDMScannerReportForm objCartDMScannerReportForm =
                        new CartDMScannerReportForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') +"\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + cartScannerForDMsToolStripMenuItem.Text);
                    objCartDMScannerReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartsHavingCombinedDepartmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (Classes.Common.GetDatabaseVersion(this))
            //    {
            //        ProductionLevelHourlyCartFromCombinedDeptReport objProductionLevelReportForm =
            //            new ProductionLevelHourlyCartFromCombinedDeptReport(
            //                productionToolStripMenuItem.Text.TrimStart('&')  +"\\Reports\\" + cartsHavingCombinedDepartmentsToolStripMenuItem.Text);
            //        Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + cartsHavingCombinedDepartmentsToolStripMenuItem.Text);
            //        objProductionLevelReportForm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void avgClPcWtOfQtybilledItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InstancesOfItemsBilledByQuantityReportForm objInstancesOfItemsBilledByQuantityReportForm =
                        new InstancesOfItemsBilledByQuantityReportForm(itemsToolStripMenuItem1.Text.TrimStart('&'));
                    objInstancesOfItemsBilledByQuantityReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void productionLevelGraphToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionLevelGraphReportForm objProductionLevelReportForm =
                        new ProductionLevelGraphReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionLevelGraphToolStripMenuItem.Text);
                    objProductionLevelReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void varianceRepresentationOfAnItemByWeightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    VarianceRepresentationOfAnItemByWeightForm objVarianceRepresentationOfAnItemForm =
                        new VarianceRepresentationOfAnItemByWeightForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&') + "\\Reports\\" );
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\Reports\\" + varianceRepresentationOfAnItemByWeightToolStripMenuItem.Text.TrimStart('&'));
                    objVarianceRepresentationOfAnItemForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void processAvgRepresentationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProcessAvgRepresentationOldForm objProcessAvgRepresentationForm =
                        new ProcessAvgRepresentationOldForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&'));
                    //new ProcessAvgRepresentationForm(itemsToolStripMenuItem1.Text.TrimStart('&'));
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + processAvgRepresentationToolStripMenuItem.Text.TrimStart('&'));
                    objProcessAvgRepresentationForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        /// <summary>
        /// Modified By : Ravi K        Date : 20th Feb 2013
        /// Mod Reason  :  Removed Datettime Parameter as 
        ///                when Capturing Server Datetime while 
        ///                inserting entry, Logout times also need 
        ///                to captured as that of the Server.
        /// Modified By : Ravi K        Date : 17th May 2013
        /// Mod Reason  : Commented the code for logoff functionality 
        ///               created a common function for the providing the 
        ///               feature of logging off after printing the DM and PU,
        ///               replacing the existing restart functionality.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TenderCareInformationSystemForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            string lastLoggedIn = string.Empty;

            try
            {
                #region Commented
                //if (e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.FormOwnerClosing
                //    || e.CloseReason == CloseReason.ApplicationExitCall || e.CloseReason == CloseReason.TaskManagerClosing
                //    || e.CloseReason == CloseReason.UserClosing)
                //{
                // Get logged on since time
                ////////List<Entities.User> objUser = BL.User.UserSelectSingleID(userID);

                ////////DateTime dtLastLoggedInTime = new DateTime();

                ////////if ((objUser != null) && objUser.Count > 0)
                ////////{
                ////////    dtLastLoggedInTime = Convert.ToDateTime(objUser[0].LoggedOnSince);
                ////////}

                ////////lastLoggedIn = dtLastLoggedInTime.ToString("yyyy/MM/dd HH:mm:ss");

                ////////// Update last logged on time
                ////////BL.User.UserUpdateLoggedOnOutTime(userID, appVersion, Convert.ToDateTime(lastLoggedIn));

                ////////// Set logged on since time to null
                //////////BL.User.UserUpdateLoggedOnOutTime(userID, TenderCareInformationSystemForm.AppVersion, false,
                //////////    Convert.ToDateTime(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")));
                ////////BL.User.UserUpdateLoggedOnOutTime(userID, TenderCareInformationSystemForm.AppVersion, false);

                ////////// Update logged out time
                //////////BL.User.UserUpdateLoggedOutTime(userID, DateTime.Now);
                ////////BL.User.UserUpdateLoggedOutTime(userID);
                //}
                #endregion commented
                Classes.Common.UpdateLogout(userID, lastLoggedIn, appVersion);
            }
            catch (Exception ex)
            {
                //Classes.Common.DisplayError(ex);
                Classes.ErrorHandler.LogExceptionToDataBase(ex, lastLoggedIn);
            }
        }

        private void parkingLotToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    VehicleListForm objVehicleForm =
                        new VehicleListForm(efficiencyToolStripMenuItem.Text.Remove(6, 1));
                    Classes.Log.CreateMenuLogFile(efficiencyToolStripMenuItem.Text.Remove(6, 1) + "\\" + parkingLotToolStripMenuItem.Text);
                    objVehicleForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        private void outgoingCleanNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OutgoingCleanNewForm objOutgoingCleanForm =
                        new OutgoingCleanNewForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));
                    objOutgoingCleanForm.EnableDisableButtonControls(false);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + outgoingCleanNewToolStripMenuItem.Text);
                    objOutgoingCleanForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void incomingSoilProcessCartsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    IncomingSoilListForm objIncomingSoilForm =
                        new IncomingSoilListForm(productionToolStripMenuItem.Text.TrimStart('&') +
                        "\\" + soilInToolStripMenuItem.Text, 1);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + incomingSoilProcessCartsToolStripMenuItem.Text);
                    objIncomingSoilForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void outgoingCleanNewToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OutgoingCleanNewWithLinenTypeForm objOutgoingCleanForm =
                        new OutgoingCleanNewWithLinenTypeForm(
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOutgoingCleanForm.EnableDisableButtonControls(false);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + CleanShippingNewToolStripMenuItem1.Text);
                    objOutgoingCleanForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void incomingSoilProcessCartsNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ////try
            ////{
            ////    if (Classes.Common.GetDatabaseVersion(this))
            ////    {
            ////        IncomingSoilListForm objIncomingSoilForm =
            ////            new IncomingSoilListForm(productionToolStripMenuItem.Text.TrimStart('&') +
            ////            "\\" + soilInToolStripMenuItem.Text, 2);
            ////        objIncomingSoilForm.ShowDialog();
            ////    }
            ////}
            ////catch (Exception ex)
            ////{
            ////    Classes.Common.DisplayError(ex);
            ////}
        }

        private void cartPackersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartPackersForm objCartPackersForm =
                        new CartPackersForm(currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objCartPackersForm.EnableDisableButtonControls(false);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + cartPackersToolStripMenuItem.Text);
                    objCartPackersForm.MachineName = this.machineName;
                    objCartPackersForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartPackersManifestedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OutgoingCleanNewWithLinenTypeNewForm objOutgoingCleanForm =
                        new OutgoingCleanNewWithLinenTypeNewForm(
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOutgoingCleanForm.EnableDisableButtonControls(false);
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + cartPackersManifestedToolStripMenuItem.Text);
                    objOutgoingCleanForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by Ravi K      Date: 30th Spe 2013
        /// Remarks: Added Machine Name to segregate the functionality
        ///          on the basis of the machinename
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void oCNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    NewOCForm objCartPackersManifestedForm =
                        new NewOCForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));
                    objCartPackersManifestedForm.Machinename = this.machineName;
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + oCNewToolStripMenuItem.Text);
                    //Modified by Ravi K on 24th Mar 2014 to change the Modal Dialog to Modal Less dialog.
                    //objCartPackersManifestedForm.MdiParent = this;
                    objCartPackersManifestedForm.ShowDialog();//.ShowDialog();
                    //this.ShowChildForm(objCartPackersManifestedForm);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events

        #region Common Methods
        /// <summary>
        /// Written By: Ravi K  Date:06th Mar 2013
        /// Remarks: Added the function to convert the Version info to prefix with zero's
        /// </summary>
        /// <returns></returns>
        private string GetVersionInfo()
        {
            string VersionInfo = string.Empty;
            int[] VersionCategories = new int[4];

            VersionCategories[0] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Major;
            VersionCategories[1] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Minor;
            VersionCategories[2] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Build;
            VersionCategories[3] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Revision;

            VersionInfo = Convert.ToString("0" + VersionCategories[0] + ".") + Convert.ToString(VersionCategories[1] + ".")
      + Convert.ToString(VersionCategories[2] + ".");

            if (VersionCategories[3].ToString().Length == 1)
            {
                VersionInfo = VersionInfo + Convert.ToString("0" + VersionCategories[3]);
            }
            else
            {
                VersionInfo = VersionInfo + Convert.ToString(VersionCategories[3]);
            }
            return VersionInfo;
        }
        #endregion Common Methods

        #region commented
        ///// <summary>
        ///// Created By: Ravi K      Date: 08th Mar 2013
        ///// Remarks: Added teh functionality to show the Report Form for
        /////          generating the Reports required for Incoming Soil.
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //private void pickUpRecordDataToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    //try
        //    //{
        //    //    if (Classes.Common.GetDatabaseVersion(this))
        //    //    {
        //    //        IncomingSoilReportForm objIncomingSoilReportForm = new IncomingSoilReportForm(productionToolStripMenuItem.Text.TrimStart('&') +
        //    //            "\\" + soilInToolStripMenuItem.Text);
        //    //        this.mnuItem = soilInToolStripMenuItem.Text.Trim();
        //    //        objIncomingSoilReportForm.ShowDialog();
        //    //    }
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    Classes.Common.DisplayError(ex);
        //    //}
        //}
        #endregion commented

        private void ActivateEmailReports_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            ActivateEmailingForm objActivateEmailingForm = new ActivateEmailingForm(customersToolStripMenuItem.Text.Trim('&'));
            Classes.Log.CreateMenuLogFile(customersToolStripMenuItem.Text.Remove(1, 1) + "\\" + ActivateEmailReports.Text);
            objActivateEmailingForm.ShowDialog();

        }

        private void versionInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            if (Classes.Common.GetDatabaseVersion(this))
            {
                VersionInfoForm objVersionInfoForm =
                    new VersionInfoForm(helpToolStripMenuItem.Text.TrimStart('&') + "\\" + versionInfoToolStripMenuItem.Text.Trim());
                Classes.Log.CreateMenuLogFile(helpToolStripMenuItem.Text.TrimStart('&') + "\\" + versionInfoToolStripMenuItem.Text);
                objVersionInfoForm.ShowDialog();
            }
        }

        private void soilInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (Classes.Common.GetDatabaseVersion(this))
            //    {
            //        IncomingSoilListForm objIncomingSoilForm =
            //            new IncomingSoilListForm(productionToolStripMenuItem.Text.TrimStart('&') +
            //            "\\" + soilInToolStripMenuItem.Text, 2);
            //        objIncomingSoilForm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 02nd May 2013
        /// Remarks   : To Open the Interface for Report Filter Selection.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void consolidatedIncomingLinenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionReportSettingsForm objIncomingSoilReportForm = new ProductionReportSettingsForm
                        (currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    this.mnuItem = soilInToolStripMenuItem.Text.Trim();
                    objIncomingSoilReportForm.ReportName = ReportNameEnum.ConsolidatedIncomingLinen;
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + consolidatedIncomingLinenToolStripMenuItem.Text);
                    objIncomingSoilReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void consolidatedCleanShippingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionReportSettingsForm objIncomingSoilReportForm = new ProductionReportSettingsForm
                        (currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    objIncomingSoilReportForm.ReportName = ReportNameEnum.ConsolidatedCleanShipping;
                    this.mnuItem = consolidatedCleanShippingReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + consolidatedCleanShippingReportToolStripMenuItem.Text);
                    objIncomingSoilReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        private void cartAuditLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            CartAuditLog objCartAuditLogform = new CartAuditLog();
            Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + cartAuditLogToolStripMenuItem.Text);
            objCartAuditLogform.ShowDialog();
        }

        private void productionTrackedItemsToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Need to be removed in Future after confirming the 
        /// working of Flatwork Finishing and Soil Sort Menu functionality
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void trackedItemsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    TrackedItemScanForm objTrackedItemsForm =
                        new TrackedItemScanForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&').Replace("&", "") +
                        "\\" + trackedItemsToolStripMenuItem.Text.Replace("&", ""));
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + trackedItemsToolStripMenuItem1.Text);
                    objTrackedItemsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void SoilCleanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());


            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionReportSettingsForm objIncomingSoilReportForm = new ProductionReportSettingsForm
                        (currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    objIncomingSoilReportForm.ReportName = ReportNameEnum.SoilCleanCorrelation;
                    this.mnuItem = consolidatedCleanShippingReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + SoilCleanToolStripMenuItem.Text);
                    objIncomingSoilReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void newLinenReceivingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newLinenInventoryOnHandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    NewLinenInventoryOnHand objNewLinenInventoryOnHand =
                        new NewLinenInventoryOnHand(currentUserInfo + itemsToolStripMenuItem1.Text.Trim('&') +
                            "\\" + newLinenInventoryOnHandToolStripMenuItem.Text);
                    objNewLinenInventoryOnHand.MdiParent = this;
                    this.MnuItem = newLinenInventoryOnHandToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + newLinenInventoryOnHandToolStripMenuItem.Text.TrimStart('&'));
                    objNewLinenInventoryOnHand.Show();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void productionByLinenItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemReferencesReportForm =
                    new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemReferencesReportForm.MdiParent = this;
                objProductionbyItemReferencesReportForm.ReportName = ReportNameEnum.ProductionbyLinenItem;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionByLinenItemToolStripMenuItem.Text);
                objProductionbyItemReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void productionByLinenCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.ProductionbyLinenCategory;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionByLinenCategoryToolStripMenuItem.Text);
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void pickupEmailLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                PickupEmailLogForm objPickupEmailLogForm =
                    new PickupEmailLogForm(currentUserInfo + systemToolStripMenuItem.Text.TrimStart('&')
                        + "\\" + logsToolStripMenuItem.Text.TrimStart('&'));
                objPickupEmailLogForm.MdiParent = this;
                Classes.Log.CreateMenuLogFile(systemToolStripMenuItem.Text.TrimStart('&') + "\\" + logsToolStripMenuItem.Text.TrimStart('&') + "\\"
                       + pickupEmailLogToolStripMenuItem.Text.TrimStart('&'));
                objPickupEmailLogForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void byLocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                CartTrackingReportForm objCartTrackingbyLocationReportForm =
                    new CartTrackingReportForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                objCartTrackingbyLocationReportForm.MdiParent = this;
                objCartTrackingbyLocationReportForm.ReportNameEnum = ReportNameEnum.CartTrackingByLocationSummary;
                Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + byLocationToolStripMenuItem.Text);
                objCartTrackingbyLocationReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void keyItemsEvaluatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&') + "\\Reports\\");
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.KeyItemsEvaluator;
                Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\Reports\\" + keyItemsEvaluatorToolStripMenuItem.Text.TrimStart('&'));
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void scanActivityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objScanActivityReportForm =
                     new ItemReferencesReportForm(productionToolStripMenuItem.Text.TrimStart('&') +
                 "\\" + reportsToolStripMenuItem2 + "\\" + trackedItemsToolStripMenuItem2 + "\\" + trackedItemsScanActivityToolStripMenuItem.Text.Replace("&", "").Trim());
                objScanActivityReportForm.MdiParent = this;
                objScanActivityReportForm.ReportName = ReportNameEnum.TrackedItemsScanActivity;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\Tracked Items\\" + trackedItemsScanActivityToolStripMenuItem.Text);
                objScanActivityReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                IncomingSoilListForm objIncomingSoilForm =
                    new IncomingSoilListForm(productionToolStripMenuItem.Text.TrimStart('&') +
                    "\\" + soilInToolStripMenuItem.Text + "\\" + cartsToolStripMenuItem1.Text.Trim('&'), 2);
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + soilInToolStripMenuItem.Text + "\\" + cartsToolStripMenuItem1.Text.Trim('&'));
                objIncomingSoilForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void trackingItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                CleanShippingTrackedItemsScanForm objSoilReceivingTrackedItemsForm =
                    new CleanShippingTrackedItemsScanForm(productionToolStripMenuItem.Text.TrimStart('&'), this.machineName);
                objSoilReceivingTrackedItemsForm.MdiParent = this;
                boLinenItem.boEnums.customerCallSelectionEnum = CustomerSelectionCallEnum.SoilReceiving;
                boLinenItem.boCommon.titleText = productionToolStripMenuItem.Text.TrimStart('&') +
                    "\\" + trackingItemsToolStripMenuItem.Text.Replace("&", "").Trim();
                objSoilReceivingTrackedItemsForm.OnFormLoad(boLinenItem);
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + soilInToolStripMenuItem.Text + "\\" + trackingItemsToolStripMenuItem.Text);
                objSoilReceivingTrackedItemsForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void inspectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                //Written by Ravi K on 08th May 2014 to Display the Tracked Items Scan activity Module
                //Functionality when the scan activity is performed for inspection items.
                CleanShippingTrackedItemsScanForm objTrackedItemsScanInspectionForm =
                    new CleanShippingTrackedItemsScanForm(currentUserInfo +  productionToolStripMenuItem.Text.TrimStart('&')
                        , this.machineName);
                objTrackedItemsScanInspectionForm.MdiParent = this;
                boLinenItem.boEnums.customerCallSelectionEnum = CustomerSelectionCallEnum.Inspection;
                boLinenItem.boCommon.titleText = productionToolStripMenuItem.Text.TrimStart('&') +
                    "\\" + trackingItemsToolStripMenuItem.Text.Replace("&", "").Trim();
                objTrackedItemsScanInspectionForm.OnFormLoad(boLinenItem);
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\" + inspectionToolStripMenuItem.Text);
                objTrackedItemsScanInspectionForm.Show();
            }
            catch (Exception ex)
            { 
                Classes.Common.DisplayError(ex);
            }
        }

        private void trackedItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                TrackedItemsEditor objTrackedItemsEditorForm = new TrackedItemsEditor
                    (currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&') +
                    "\\" + trackedItemsToolStripMenuItem.Text, OperationEnum.Create);
                Classes.Log.CreateMenuLogFile(itemsToolStripMenuItem1.Text.TrimStart('&') + "\\" + trackedItemsToolStripMenuItem.Text.TrimStart('&'));
                objTrackedItemsEditorForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void trackedItemsBatchStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objScanActivityReportForm =
                     new ItemReferencesReportForm(productionToolStripMenuItem.Text.TrimStart('&') + 
                 "\\" + reportsToolStripMenuItem2 + "\\" + trackedItemsToolStripMenuItem2 + "\\" + trackedItemsBatchStatusToolStripMenuItem.Text.Replace("&", "").Trim());
                objScanActivityReportForm.MdiParent = this;
                objScanActivityReportForm.ReportName = ReportNameEnum.TrackedItemsBatchStatus;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\Tracked Items\\" + trackedItemsBatchStatusToolStripMenuItem.Text);
                objScanActivityReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void trackedItemHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objScanActivityReportForm =
                     new ItemReferencesReportForm(productionToolStripMenuItem.Text.TrimStart('&') +
                 "\\" + reportsToolStripMenuItem2 + "\\" + trackedItemsToolStripMenuItem2 + "\\" + trackedItemHistoryToolStripMenuItem.Text.Replace("&", "").Trim());
                objScanActivityReportForm.MdiParent = this;
                objScanActivityReportForm.ReportName = ReportNameEnum.TrackedItemsHistory;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\Tracked Items\\" + trackedItemHistoryToolStripMenuItem.Text);
                objScanActivityReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void emailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                Classes.Log.CreateMenuLogFile(helpToolStripMenuItem.Text.TrimStart('&') + "\\" + userGuideToolStripMenuItem.Text + "\\" + emailsToolStripMenuItem.Text);
                System.Diagnostics.Process.Start(ConfigurationManager.AppSettings["EmailHelpDocPath"].ToString());
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void discardsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.WearOutDiscardsReport;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + discardsReportToolStripMenuItem.Text);
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void discardsReportAbusedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.AbusedDiscardsReport;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + discardsReportAbusedToolStripMenuItem.Text);
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void trackedItemsWashCyclesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void newLinenItemsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.NewLinenReport;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + newLinenItemsReportToolStripMenuItem.Text);
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void manualTransferReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                //Added Yogesh Gugale 14-June-2019 Shifted from carts\Manual Transfer to Carts\Reports - Manual Transfer Reports
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartManualTransferForm objCartManualTransferForm = new CartManualTransferForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objCartManualTransferForm.MdiParent = this;
                    Classes.Log.CreateMenuLogFile(cartsToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + manualTransferReportToolStripMenuItem.Text);
                    objCartManualTransferForm.Show();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void selectKeyProductionByLinenItemCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
                //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                ItemReferencesReportForm objProductionbyItemCategoryReferencesReportForm =
                     new ItemReferencesReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                objProductionbyItemCategoryReferencesReportForm.MdiParent = this;
                objProductionbyItemCategoryReferencesReportForm.ReportName = ReportNameEnum.SelectKeyProductionbyLinenCategory;
                Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + selectKeyProductionByLinenItemCategoryToolStripMenuItem.Text);
                objProductionbyItemCategoryReferencesReportForm.Show();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void backupToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void trackedItemsToolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }

        private void editorsToolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                Classes.Log.CreateMenuLogFile("LogOut");
                Process.Start(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location + "\\TCIS.exe"));
                Application.Exit();
            }
            catch(Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        //private void productionStatisticsToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (Classes.Common.GetDatabaseVersion(this))
        //        {
        //            ProductionStatisticsDailyReport objIncomingSoilReportForm = new ProductionStatisticsDailyReport
        //                (productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports" +
        //                "\\" + productionStatisticsToolStripMenuItem.Text);
        //            objIncomingSoilReportForm.ReportName = ReportNameEnum.ProductionStatisticsReport;
        //            this.mnuItem = productionStatisticsToolStripMenuItem.Text.Trim();
        //            Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionStatisticsToolStripMenuItem.Text);
        //            objIncomingSoilReportForm.ShowDialog();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }
        //}

        private void productionStatistics2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ProductionStatistics2Report objProductionStatistics2ReportForm = new ProductionStatistics2Report
                        (currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    objProductionStatistics2ReportForm.ReportName = ReportNameEnum.ProductionStatisticsReport2;
                    this.mnuItem = productionStatistics2ToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(productionToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + productionStatistics2ToolStripMenuItem.Text);
                    objProductionStatistics2ReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void pPOHReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    PPOHReportForm objPPOHReportForm = new PPOHReportForm
                        (currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);
                    objPPOHReportForm.ReportName = ReportNameEnum.PPOHReport;
                    this.mnuItem = pPOHReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(pPOHReportToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + pPOHReportToolStripMenuItem.Text);
                    objPPOHReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void contractedLinenItemsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ContractedItemsReport objPPOHReportForm = new ContractedItemsReport(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&') + "\\Reports\\");
                    objPPOHReportForm.ReportName = ReportNameEnum.ContractedItemsReport;
                    this.mnuItem = contractedLinenItemsReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(contractedLinenItemsReportToolStripMenuItem.Text.TrimStart('&') + "\\Reports\\" + contractedLinenItemsReportToolStripMenuItem.Text);
                    objPPOHReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void serviceRequestsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CustomerServiceRequestForm objCustomerServiceRequestsForm = new CustomerServiceRequestForm(currentUserInfo + customersToolStripMenuItem.Text.TrimStart('&') );

                    this.mnuItem = serviceRequestsToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(serviceRequestsToolStripMenuItem.Text.TrimStart('&') + "\\" + serviceRequestsToolStripMenuItem.Text);
                    objCustomerServiceRequestsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void testForBarcodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    //Test_BarcodeScanFormCartBag objCustomerServiceRequestsForm = new Test_BarcodeScanFormCartBag();

                    //this.mnuItem = testForBarcodeToolStripMenuItem.Text.Trim();
                    //Classes.Log.CreateMenuLogFile(testForBarcodeToolStripMenuItem.Text.TrimStart('&') + "\\" + testForBarcodeToolStripMenuItem.Text);
                    //objCustomerServiceRequestsForm.ShowDialog();

                    //CustomerContactMailsForm objCustomerContactMailsForm = new CustomerContactMailsForm();
                    //Classes.Log.CreateMenuLogFile(testForBarcodeToolStripMenuItem.Text.TrimStart('&') + "\\" + testForBarcodeToolStripMenuItem.Text);
                    //objCustomerContactMailsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void emailByContactsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    //Test_BarcodeScanFormCartBag objCustomerServiceRequestsForm = new Test_BarcodeScanFormCartBag();

                    //this.mnuItem = testForBarcodeToolStripMenuItem.Text.Trim();
                    //Classes.Log.CreateMenuLogFile(testForBarcodeToolStripMenuItem.Text.TrimStart('&') + "\\" + testForBarcodeToolStripMenuItem.Text);
                    //objCustomerServiceRequestsForm.ShowDialog();

                    //CustomerContactMailsForm objCustomerContactMailsForm = new CustomerContactMailsForm();
                    //Classes.Log.CreateMenuLogFile(emailByContactsToolStripMenuItem.Text.TrimStart('&') + "\\" + emailByContactsToolStripMenuItem.Text);
                    //objCustomerContactMailsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void toDosListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ToDoListNewForm objToDoListNewForm = new ToDoListNewForm();

                    this.mnuItem = toDosListToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(toDosListToolStripMenuItem.Text.TrimStart('&') + "\\" + toDosListToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void logsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //MessageBox.Show("Click !!!");
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            Form FormType=Application.OpenForms["SoilSortForm"];
            if (FormType == null)
            {
                string LastUsedDateTime = BL.Common.GetLastUsedDateTimeInUserActivity(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());
                DateTime dtNow = DateTime.Now;
                DateTime dtLastUsed = Convert.ToDateTime(LastUsedDateTime);

                var timeDifference = (dtNow - dtLastUsed).Minutes;

                //var timeDifferenceInSec = timeDifference*60;

                //Added by Umesh on 11/01/2023
                DataTable dt = BL.AutomationSettings.GetAutomationSettings();
                int AutoLogoutTimer = 0;
                string ReportName = string.Empty;
                string ScheduledTime = string.Empty;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ReportName = dt.Rows[i]["ReportName"].ToString();
                    ScheduledTime = dt.Rows[i]["ScheduledTime"].ToString();

                    if (ReportName == "AutoLogoutTimer")
                    {
                        AutoLogoutTimer = Convert.ToInt32(ScheduledTime) / 60;
                    }
                }

                //int autologouttimer = Convert.ToInt32(ConfigurationManager.AppSettings["AutoLogoutTimer"].ToString());

                //MessageBox.Show("Last used Time" + LastUsedDateTime + "  Time difference "+timeDifference.ToString());


                TimeSpan time = TimeSpan.FromMinutes(AutoLogoutTimer - timeDifference);
                DateTime dateTime = DateTime.Today.Add(time);
                string displayTime = dateTime.ToString("mm:ss");


                //      sstLblUsername.Text = " Logged in user - " + userName +
                //"                               Current login - " + loggedInTime +
                //"                               Auto logout in - " + displayTime;


                this.Text = " Ver. - " + GetVersionInfo() + "   |   " + "Location-  " + plantName + "   |   " + "Device-  " + machineName + "   |   " + "User-  " + userName + "   |   " + "Current login - " + loggedInTime + "   |   " + "Auto logout in - " + displayTime;



                //if (timeDifferenceInSec > (AutoLogoutTimer*60 - 30))
                //{
                //    //MessageBox.Show("Application will be closed soon");
                //    if (DialogResult.Yes == (MessageBox.Show("Application will be closed soon !!!, Do you want to reset the timer? ", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                //    {
                //        BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());
                //        timeDifference = 0;

                //        time = TimeSpan.FromMinutes(AutoLogoutTimer - timeDifference);
                //        dateTime = DateTime.Today.Add(time);
                //        displayTime = dateTime.ToString("mm:ss");

                //        this.Text = " Ver. - " + GetVersionInfo() + "   |   " + "Location-  " + plantName + "   |   " + "Device-  " + machineName + "   |   " + "User-  " + userName + "   |   " + "Current login - " + loggedInTime + "   |   " + "Auto logout in - " + displayTime;
                //    }
                //    else
                //    {
                //        if (timeDifference > AutoLogoutTimer)
                //        {

                //            Classes.Log.CreateMenuLogFile("LogOut");
                //            //Process.Start(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location + "\\TCIS.exe"));
                //            Application.Exit();
                //        }

                //    }

                //}

                if (timeDifference > AutoLogoutTimer)
                {

                    Classes.Log.CreateMenuLogFile("LogOut");
                    //Process.Start(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location + "\\TCIS.exe"));
                    Application.Exit();
                }

                bool isAvailable = Classes.Common.IsNewVersionAvailable(this);
                if (isAvailable)
                {
                    DialogResult drResult = MessageBox.Show(
                                              "Please close TCIS as soon as possible so a new version can be deployed.", "TCIS"
                                              , MessageBoxButtons.OKCancel);

                    BL.Common.InsertUpdateUserLoggedIn(TenderCareInformationSystemForm.UserID,
                        Classes.Common.GetSystemName(),
                        Classes.Common.GetSystemNameFromThisPCFile());

                    if (drResult == DialogResult.OK)
                    {
                        Application.Exit();
                    }
                }
            }
        }

        private void emailSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    EmailSettings objToDoListNewForm = new EmailSettings();

                    this.mnuItem = emailSettingsToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(emailSettingsToolStripMenuItem.Text.TrimStart('&') + "\\" + emailSettingsToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void whatsNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    WhatsNewForm objToDoListNewForm = new WhatsNewForm();

                    this.mnuItem = whatsNewToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(whatsNewToolStripMenuItem.Text.TrimStart('&') + "\\" + whatsNewToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void pPOHByLICToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    PPOHByLICReportForm objToDoListNewForm = new PPOHByLICReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    this.mnuItem = pPOHByLICToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(pPOHByLICToolStripMenuItem.Text.TrimStart('&') + "\\" + pPOHByLICToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void hangerBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Added by Umesh Auto logged out functionality
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    HangerBarListForm objToDoListNewForm = new HangerBarListForm(currentUserInfo +cartsToolStripMenuItem.Text.TrimStart('&'));

                    this.mnuItem = hangerBarToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(hangerBarToolStripMenuItem.Text.TrimStart('&') + "\\" + hangerBarToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void reportCompareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    Form1 objToDoListNewForm = new Form1();

                    this.mnuItem = hangerBarToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(hangerBarToolStripMenuItem.Text.TrimStart('&') + "\\" + hangerBarToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
          
        }

        private void hangerBarTrackingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    HangerBarTracking objToDoListNewForm = new HangerBarTracking(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + reportsToolStripMenuItem.Text.TrimStart('&'));

                    this.mnuItem = hangerBarTrackingToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(hangerBarTrackingToolStripMenuItem.Text.TrimStart('&') + "\\" + hangerBarTrackingToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void soilReceivingOtherItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OtherItemsReport objToDoListNewForm = new OtherItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    this.mnuItem = soilReceivingOtherItemsToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(soilReceivingOtherItemsToolStripMenuItem.Text.TrimStart('&') + "\\" + soilReceivingOtherItemsToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void driverRouteActivityReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DriverRouterActivityReport objToDoListNewForm = new DriverRouterActivityReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    this.mnuItem = driverRouteActivityReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(driverRouteActivityReportToolStripMenuItem.Text.TrimStart('&') + "\\" + driverRouteActivityReportToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void quickTurnReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    QuickTurnReport objToDoListNewForm = new QuickTurnReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    this.mnuItem = driverRouteActivityReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(driverRouteActivityReportToolStripMenuItem.Text.TrimStart('&') + "\\" + driverRouteActivityReportToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartPackerOtherItemsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartPackerOtherItemsReport objToDoListNewForm = new CartPackerOtherItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    this.mnuItem = driverRouteActivityReportToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(driverRouteActivityReportToolStripMenuItem.Text.TrimStart('&') + "\\" + driverRouteActivityReportToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void hangerBarHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    HangerBarHistoryReportForm objToDoListNewForm = new HangerBarHistoryReportForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));

                    this.mnuItem = hangerBarHistoryToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(hangerBarHistoryToolStripMenuItem.Text.TrimStart('&') + "\\" + hangerBarHistoryToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartErrorLogsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartErrorLogForm objToDoListNewForm = new CartErrorLogForm(currentUserInfo + cartsToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));

                    this.mnuItem = cartErrorLogsToolStripMenuItem.Text.Trim();
                    Classes.Log.CreateMenuLogFile(cartErrorLogsToolStripMenuItem.Text.TrimStart('&') + "\\" + cartErrorLogsToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void contractedItemListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    LinenItemReportForm objToDoListNewForm = new LinenItemReportForm(currentUserInfo + customersToolStripMenuItem.Text.TrimStart('&') + "\\Reports");

                    //Classes.Log.CreateMenuLogFile(cartErrorLogsToolStripMenuItem.Text.TrimStart('&') + "\\" + cartErrorLogsToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void discardItemsReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DiscardsItemsReportForm objToDoListNewForm = new DiscardsItemsReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    //Classes.Log.CreateMenuLogFile(cartErrorLogsToolStripMenuItem.Text.TrimStart('&') + "\\" + cartErrorLogsToolStripMenuItem.Text);
                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void manualDiscardItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ManualDiscardItemsEntry objToDoListNewForm = new ManualDiscardItemsEntry(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&'));

                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void soilSortToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            //try
            //{
            //    if (Classes.Common.GetDatabaseVersion(this))
            //    {
            //        SoilSortForm objToDoListNewForm = new SoilSortForm();

            //        objToDoListNewForm.ShowDialog();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Classes.Common.DisplayError(ex);
            //}
        }

        private void cartDumpingReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartDumpingReportForm objToDoListNewForm = new CartDumpingReportForm();

                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        
        }

        private void cartDumpingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SoilSortForm objToDoListNewForm = new SoilSortForm();

                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartDumperToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    SoilSortForm objToDoListNewForm = new SoilSortForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cartDumpingMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CartDumpingReportForm objToDoListNewForm = new CartDumpingReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem1.Text);

                    objToDoListNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void newLinenEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    NewLinenEditorForm objNewLinenEditorForm = new NewLinenEditorForm(currentUserInfo + itemsToolStripMenuItem1.Text.TrimStart('&'));

                    objNewLinenEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void bulkInvoicingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoicingNewForm objInvoicingNewForm = new InvoicingNewForm();

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void billingSectionBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoicingNewForm objInvoicingNewForm = new InvoicingNewForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objInvoicingNewForm.ReportName = ReportNameEnum.BillingSectionB;
                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void billingSectionCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoicingNewForm objInvoicingNewForm = new InvoicingNewForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objInvoicingNewForm.ReportName = ReportNameEnum.BillingSectionC;
                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void avendraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoiceNewAvendraForm objInvoicingNewForm = new InvoiceNewAvendraForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoiceDetailAInvoiceSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoicingNewForm objInvoicingNewForm = new InvoicingNewForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objInvoicingNewForm.ReportName = ReportNameEnum.BillingSectionA;
                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoiceDetailDAncillaryChargesCreditsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    BillingUnderConstructionForm objInvoicingNewForm = new BillingUnderConstructionForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void contactListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CustomerContactListForm objInvoicingNewForm = new CustomerContactListForm(currentUserInfo + customersToolStripMenuItem.Text.TrimStart('&') + "\\Reports");

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoiceSummaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoiceSummaryNewReportForm objInvoicingNewForm = new InvoiceSummaryNewReportForm();

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void invoiceDetailBDeliveriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    InvoicingNewForm objInvoicingNewForm = new InvoicingNewForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&') + "\\" + reportsToolStripMenuItem.Text.TrimStart('&'));
                    objInvoicingNewForm.ReportName = ReportNameEnum.BillingSectionBDeliveries;
                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void characteristicsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CharacteristicsForm objInvoicingNewForm = new CharacteristicsForm(currentUserInfo + customersToolStripMenuItem.Text.TrimStart('&') + "\\Reports");

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void billingBDeliveriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    BillingDeliveryFeeSelectionForm objInvoicingNewForm = new BillingDeliveryFeeSelectionForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void addendumCreditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    BillingUnderConstructionForm objInvoicingNewForm = new BillingUnderConstructionForm(currentUserInfo + invoiceToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rewashToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OtherItemsEditorForm objOtherItemsEditorForm = new OtherItemsEditorForm(currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOtherItemsEditorForm.OtherLinenTypeEnum = OtherLinenTypeEnum.MissFold;
                    objOtherItemsEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void discardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OtherItemsEditorForm objOtherItemsEditorForm = new OtherItemsEditorForm(currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOtherItemsEditorForm.OtherLinenTypeEnum = OtherLinenTypeEnum.Discards;
                    objOtherItemsEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void misfoldsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    UnderConstructionPage objInvoicingNewForm = new UnderConstructionPage();

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void newLinenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OtherItemsEditorForm objOtherItemsEditorForm = new OtherItemsEditorForm(currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOtherItemsEditorForm.OtherLinenTypeEnum = OtherLinenTypeEnum.NewLinen;
                    objOtherItemsEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void editorToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    ChemicalsForm objOtherItemsEditorForm = new ChemicalsForm();
                    objOtherItemsEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void costEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    UnderConstructionPage objInvoicingNewForm = new UnderConstructionPage();

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void truckingEventEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    TruckingEventEditorForm objInvoicingNewForm = new TruckingEventEditorForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rewashReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DiscardLinenItemsReport objInvoicingNewForm = new DiscardLinenItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'),Enums.OtherLinenTypeEnum.MissFold);

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void discardsReportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DiscardLinenItemsReport objInvoicingNewForm = new DiscardLinenItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'), Enums.OtherLinenTypeEnum.Discards);

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    DiscardLinenItemsReport objInvoicingNewForm = new DiscardLinenItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'), Enums.OtherLinenTypeEnum.Discards);

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    RewashReportForm objRewashReportForm = new RewashReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objRewashReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    StainedAdjudicatorForm objInvoicingNewForm = new StainedAdjudicatorForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
             BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    AttemptReclaimDataEntry objInvoicingNewForm = new AttemptReclaimDataEntry(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CleanShippingOtherItemstoolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    CleanShippingOtherItemsReport objInvoicingNewForm = new CleanShippingOtherItemsReport(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void attemptReclaimVsReclaimedtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    AttemptReclaimVsReclaimedReportForm objInvoicingNewForm = new AttemptReclaimVsReclaimedReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void NewLinenComparisiontoolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    NewLinenComparisonReportForm objInvoicingNewForm = new NewLinenComparisonReportForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'));

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void checkInTruckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    TruckingEventEditorForm objInvoicingNewForm = new TruckingEventEditorForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'),TruckEventTypesEnum.check_in);

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void checkOutTruckToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    TruckingEventEditorForm objInvoicingNewForm = new TruckingEventEditorForm(currentUserInfo + productionToolStripMenuItem.Text.TrimStart('&'), TruckEventTypesEnum.check_out);

                    objInvoicingNewForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void customerDiscardsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    OtherItemsEditorForm objOtherItemsEditorForm = new OtherItemsEditorForm(currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&'));
                    objOtherItemsEditorForm.OtherLinenTypeEnum = OtherLinenTypeEnum.CustomerDiscards;
                    objOtherItemsEditorForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void rewashDataEntryByCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    string Menu = currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&');
                    RewashEditorByCategory RewashEditorByCategoryForm = new RewashEditorByCategory(Menu);
                    RewashEditorByCategoryForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void RewashByCategoryReport_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    string Menu = currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&');
                    RewashByCategoryFormReport RewashEditorByCategoryForm = new RewashByCategoryFormReport(Menu);
                    RewashEditorByCategoryForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void DiscardsItemsReportCustomerWise_Click(object sender, EventArgs e)
        {
            BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());

            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    string Menu = currentUserInfo +
                        productionToolStripMenuItem.Text.TrimStart('&');
                    DiscardTotalCustomerWiseReportForm DiscardTotalCustomerWiseReportForm = new DiscardTotalCustomerWiseReportForm(Menu);
                    DiscardTotalCustomerWiseReportForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        
    }
}