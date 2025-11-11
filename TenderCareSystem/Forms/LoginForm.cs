using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// LoginForm.cs - File name : This class file is the code behind file for Loginform dialog box, 
    /// which is used for user validation, before entering into system.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/03/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class LoginForm : BaseForm
    {
        #region Private variables

        private int passwordCount;
        private User user;
        private int tcisCount = 0;
        private TransactionTypeEnum transactionType;
        private bool validatedForIL = false;

        #endregion Private variables

        #region Public properties

        public User User
        {
            set
            {
                user = value;
            }
            get
            {
                return user;
            }
        }

        public TransactionTypeEnum TransactionType
        {
            set
            {
                this.transactionType = value;
            }
            get
            {
                return this.transactionType;
            }
        }

        public bool ValidatedForIL
        {
            set
            {
                this.validatedForIL = value;
            }

            get
            {
                return this.validatedForIL;
            }
        }

        #endregion Public properties

        #region Constructors

        public LoginForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Validate form input
        /// <summary>
        /// Function check whether username and password is entered.
        /// If any of the text is empty it will focus on it
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();
            this.CheckMonthlyCustomerWiseFolders();

            if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                errorProvider.SetError(txtPassword, "Please enter Password");
                txtPassword.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                errorProvider.SetError(txtUsername, "Please enter Username");
                txtUsername.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        /// <summary>        
        /// Function allows user to enter valid username and password for three times.
        /// If in three attempts user enters correct username and password then it will allow user to go ahead
        /// If user fails to enter correct username and password in three attempts 
        /// then the application will exit.
        /// Function will also enter record into database if database in empty i.e. 'admin/manager'
        /// Modified By: Ravi K     Date:26th Dec 2012
        /// Remarks :  To filter the data on the basis of Status to Hide and UnHide Inactive Users.
        /// Modified By: Ravi K     Date:07th May 2013
        /// Remarks : Added validation for the Usertype to allow only the Owner to have access 
        ///           allow the carts of one customer to be processed under another customer.
        /// </summary>
        /// <returns></returns>
        public bool ValidateUsernamePassword()
        {
            bool validateFlag = false;
            int status = 1;
            List<User> objUser = new List<User>();
            objUser = BL.User.UserSelect(status);

            ObjectResult<UserInsert_Result> objResult;
            user = new Entities.User();

            if (objUser.Count == 0) //Insert AdMin User by Default
            {
                if ((txtUsername.Text.ToUpper().Trim() == "ADMIN") && (txtPassword.Text.ToUpper().Trim() == "MANAGER"))
                {
                    ConnectionString objCon = new ConnectionString();
                    objResult = objCon.objTenderCareSystemContainer.UserInsert(txtUsername.Text, txtUsername.Text,
                        txtPassword.Text, 1, 1, string.Empty, TenderCareInformationSystemForm.AppVersion
                        , true, string.Empty);
                    user.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

                    TenderCareInformationSystemForm.UserName = txtUsername.Text.Trim();
                    TenderCareInformationSystemForm.UserID = Convert.ToInt32(user.ID);
                    TenderCareInformationSystemForm.UserType = 1;
                    TenderCareInformationSystemForm.LoggedInTime = DateTime.Now;
                    return true;
                }
                else
                {
                    if (passwordCount <= 3)
                    {
                        if (txtUsername.Text.ToUpper().Trim() != "ADMIN")
                        {
                            Classes.Common.ConfirmMessageOK("User ID or password not recognized. Please enter again");
                            txtUsername.Focus();
                        }

                        passwordCount++;
                        return false;
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK(Properties.Resources.MaximumAttemptsMessage);
                        Application.Exit();
                        validateFlag = false;
                    }
                }
            }
            else
            {
                if (passwordCount <= 3)
                {
                    string password = string.Empty;
                    status = 1;
                    foreach (User user1 in objUser)
                    {
                        if ((txtUsername.Text == user1.Username) || (this.Name == user1.Username))
                        {
                            //Added ReasonableWeight TransactionType Enum for validating Reasonable weight in Cart Packer
                            //by Ravi K on 27th May 2014.
                            //Modified By Ravi K on 7th May 2013 to enable the validation for 
                            //assigning the cart to the selected customer on IL Screen.
                            if ((this.transactionType == TransactionTypeEnum.ILEnum) || 
                                (this.TransactionType == TransactionTypeEnum.Manifest) ||
                                (this.TransactionType == TransactionTypeEnum.Cart) ||
                                (this.TransactionType == TransactionTypeEnum.ReasonableWeight))
                            {
                                if (user1.UserType == 1)
                                {
                                    TenderCareInformationSystemForm.UserName = user1.Username.Trim();
                                    TenderCareInformationSystemForm.UserID = Convert.ToInt32(user1.ID);
                                    TenderCareInformationSystemForm.UserType = VC.ToByte(user1.UserType);
                                    TenderCareInformationSystemForm.LoggedInTime = DateTime.Now;
                                    password = user1.Password;
                                    status = Convert.ToInt32(user1.Status);
                                    validateFlag = true;
                                    this.validatedForIL = true;
                                    break;
                                }
                                else
                                {
                                    validateFlag = false;
                                    this.validatedForIL = false;
                                    this.Close();
                                    return false;
                                }
                            }
                            else
                            {
                                TenderCareInformationSystemForm.UserName = user1.Username.Trim();
                                TenderCareInformationSystemForm.UserID = Convert.ToInt32(user1.ID);
                                TenderCareInformationSystemForm.UserType = VC.ToByte(user1.UserType);
                                TenderCareInformationSystemForm.LoggedInTime = DateTime.Now;
                                password = user1.Password;
                                status = Convert.ToInt32(user1.Status);
                                validateFlag = true;
                                break;
                            }
                        }
                        else
                        {
                            validateFlag = false;
                        }
                    }

                    passwordCount++;
                    if (status != 2)
                    {
                        if (txtPassword.Text.Trim() != password)
                        {
                            Classes.Common.ConfirmMessageOK("User ID or password not recognized. Please enter again");
                            txtUsername.Focus();
                            validateFlag = false;
                        }
                    }
                    else
                    {
                        Classes.Common.ConfirmMessageOK("This user is Inactive.");
                        validateFlag = false;
                    }
                }
                else
                {
                    Classes.Common.ConfirmMessageOK(Properties.Resources.MaximumAttemptsMessage);
                    Application.Exit();
                    validateFlag = false;
                }
            }

            //written by Ravi K on 18th Oct 2013 to Insert the PCName to the Database as 
            //login button is clicked.
            this.InsertPCName();

            return validateFlag;            
        }

        #endregion Validate form input

        #region Form Load and Button Click Functions

        /// <summary>
        /// Validate form input and username and password
        /// If input is valid then call to main form
        /// Modified By: Ravi K     Date: 07th May 2013
        /// Remarks: Added if condition to validate the IL TransactionTypoe and the 
        ///          User Type to allow only the Owner to facilitate the usage of
        ///          carts of one customer to another customer.
        /// Modified By: Ravi K     Date: 17th May 2013
        /// Remarks: Added if condition to validate the Report Printing TransactionType 
        ///          to replace the appl. restart functionality after printing DM and 
        ///          PU.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private bool OnOkClick()
        {
            bool loginFlag = false;

            if (ValidateForm())
            {
                if (ValidateUsernamePassword())
                {
                    Classes.Log.CreateMenuLogFile("User Login");
                    loginFlag = true;
                    //Added ReasonableWeight TransactionType Enum for validating Reasonable weight in Cart Packer
                    //by Ravi K on 27th May 2014.
                    if (((this.transactionType == TransactionTypeEnum.ILEnum) || 
                        (this.transactionType == TransactionTypeEnum.Manifest) 
                        || (this.transactionType == TransactionTypeEnum.ReasonableWeight)) 
                        && (this.ValidatedForIL))
                    {
                        this.Close();
                    }
                    else if (this.transactionType == TransactionTypeEnum.ReportPrint)
                    {
                        this.Close();
                        TenderCareInformationSystemForm objMainForm = new TenderCareInformationSystemForm();
                        objMainForm.ShowInTaskbar = false;
                        objMainForm.Visible = false;
                    }
                    else
                    {
                        TenderCareInformationSystemForm objMainForm = new TenderCareInformationSystemForm();
                        this.Visible = false;
                        string data = this.txtUsername.Text + "," + this.txtPassword.Text;
                        BL.EventLog.LogEntryForUserLogin(TransactionTypeEnum.Login, data);

                        if (!this.IsProcessOpen("TCIS"))
                        {
                            BL.EventLog.LogEntryForLoginFail(TransactionTypeEnum.LoginFailed
                                , VC.ToString(TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID)
                                , this.txtUsername.Text.Trim(), this.txtPassword.Text.Trim(), "");

                            objMainForm.ShowDialog();
                        }
                        else
                        {
                            Classes.Common.ShowMessage("TCIS is already running on this system.");
                            Application.Exit();
                        }

                        string data1 = this.txtUsername.Text + "," + this.txtPassword.Text;
                        BL.EventLog.LogEntryForUserLogout(TransactionTypeEnum.Logout, data1);
                        Application.Exit();
                    }
                }
                #region commented
                //else
                //{
                //    foreach (System.Diagnostics.Process clsProcess in System.Diagnostics.Process.GetProcesses())
                //    {
                //        if (clsProcess.ProcessName == "TCIS")
                //        {
                //            clsProcess.Kill();
                //        }
                //    }
                //}
                #endregion Commented
            }

            this.CheckMonthlyCustomerWiseFolders();

            return loginFlag;
        }

        /// <summary>
        /// Function will check if TCIS is already running on the system
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="name"> name of the task</param>
        /// <returns>true if task is already running</returns>
        public bool IsProcessOpen(string name)

        {
            //here we're going to get a list of all running processes on
            //the computer
            foreach (System.Diagnostics.Process clsProcess in System.Diagnostics.Process.GetProcesses())
            {
                //now we're going to see if any of the running processes
                //match the currently running processes. Be sure to not
                //add the .exe to the name you provide, i.e: NOTEPAD,
                //not NOTEPAD.EXE or false is always returned even if
                //notepad is running.
                //Remember, if you have the process running more than once, 
                //say IE open 4 times the loop thr way it is now will close all 4,
                //if you want it to just close the first one it finds
                //then add a return; after the Kill
                //if (clsProcess.ProcessName.Contains(name))
                if (clsProcess.ProcessName == name)
                {
                    tcisCount++;
                    //if the process is found to be running then we
                    //return a true

                    if (tcisCount > 1)
                    {
                        return true;
                    }
                }
            }

            //otherwise we return a false
            return false;
        }

        /// <summary>
        /// Created By: Ravi K  Date:18th Oct 2013
        /// Remarks: Insert the PCName to the Database
        /// </summary>
        private void InsertPCName()
        {
            string computerName = System.Environment.MachineName;

            if ((!(string.IsNullOrEmpty(computerName))) && (computerName != null))
            {
                BL.SystemSettings.PCNameInsert(computerName);
            }
        }
        #endregion Form Load and Button Click Functions

        #region Form events

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (Classes.Common.GetDatabaseVersion(this))
                {
                    this.OnOkClick();
                }
                    #region Commented
                    //Commented by Old Developer but as it might be required in future it is not being removed
                    //if (!this.OnOkClick())
                    //{
                    //    if (!this.IsProcessOpen("TCIS"))
                    //    {

                    //        BL.EventLog.LogEntryForLoginFail(TransactionTypeEnum.LoginFailed
                    //            , VC.ToString(TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID)
                    //            , this.txtUsername.Text.Trim(), this.txtPassword.Text.Trim(), "");
                    //    }
                    //    else
                    //    {
                    //        Classes.Common.ShowMessage("TCIS is already running on this system.");
                    //        Application.Exit();
                    //        return;
                    //    }
                    //}
                //}
                //else
                //{
                //    Classes.Common.ShowMessage("You are trying to connect with older / newer version of database. " +
                //    " Please update database / TCIS for database compatability.");
                //}
                    #endregion commented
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
                if (!((this.transactionType == TransactionTypeEnum.ILEnum) 
                    || (this.TransactionType == TransactionTypeEnum.ReportPrint) 
                    || (this.transactionType == TransactionTypeEnum.ReasonableWeight)))
                {
                    Application.Exit();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
            //Added by Ravi K on 7th May 2014 to move the unused objects to garbage collector.
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            try
            {
                ValidateSettingForm obj = new ValidateSettingForm();
                obj.ShowDialog();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtUsername, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtPassword, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        this.btnOK.Select();
                        btnOK.PerformClick();
                        break;

                    case Keys.Escape:
                        this.Close();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            try
            {

                //Added by Umesh Auto logged out functionality
                BL.Common.UpdateUserSessionLoggedInsert(Classes.Common.GetSystemName(),Classes.Common.GetSystemIpAddress());
                //Added ReasonableWeight TransactionType Enum for validating Reasonable weight in Cart Packer
                //by Ravi K on 27th May 2014.
                //written by Ravi K on 7th May 2013 for displaying the Login Screen in the IL 
                //process when the selected cart does not actually belong to the selected customer.
                if ((this.TransactionType == TransactionTypeEnum.ILEnum) ||(this.TransactionType == TransactionTypeEnum.Manifest)
                    || (this.TransactionType == TransactionTypeEnum.ReasonableWeight))
                {
                    btnSettings.Visible = false;
                    this.TopMost = true;
                    this.Focus();
                }                         
                this.Text = Text + " - Ver. - " +
                       GetVersionInfo()//System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.ToString() 
                       + "  - Login ";

                ShowStagingFromTextFile();

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
                //Added by Ravi K on 7th May 2014 to move the unused objects to garbage collector.
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }
        #endregion Form events

        #region Common Methods
        /// <summary>
        /// Written By: Ravi K  Date:06th Mar 2013
        /// Remarks: Added the function to convert the Version info to prefix with zero's
        /// </summary>
        /// <returns></returns>666
        private string GetVersionInfo()
        {
            string VersionInfo = string.Empty;
            int[] VersionCategories = new int[4];

            VersionCategories[0] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Major;
            VersionCategories[1] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Minor;
            VersionCategories[2] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Build;

            VersionCategories[3] = System.Reflection.Assembly.GetAssembly(this.GetType()).GetName().Version.Revision;

            VersionInfo = Convert.ToString("0" + VersionCategories[0] + ".") + Convert.ToString(  VersionCategories[1] + ".")
                + Convert.ToString( VersionCategories[2] + ".");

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


        private void ShowStagingFromTextFile()
        {
            string PlantName = "";
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            if (System.IO.File.Exists(sApplicationPath + "\\ApplicationType.txt"))
            {
                PlantName = File.ReadLines(sApplicationPath + "\\ApplicationType.txt").ElementAtOrDefault(0);
            }
                                                                                                 
            if (PlantName == "Staging")
            {
                label1.Visible = true;
            }
            if (PlantName == "TCIS2")
            {
                label1.Visible = true;
                label1.Text = "WARNING ! You are logging in on TCIS2";
                //label1.ForeColor = Color.Black;
            }

        }

        private void CheckMonthlyCustomerWiseFolders()
        {
            try
            {
                string basePath = "D:\\TCIS Major\\TCIS Reports\\CustomerWise";
                string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                string FolderPath = basePath + "\\" + MonthYear;

                // Check if the base path exists
                if (Directory.Exists(basePath))
                {
                    // Check if the monthly folder exists
                    if (!Directory.Exists(FolderPath))
                    {
                        // Create the monthly folder if it doesn't exist
                        System.IO.Directory.CreateDirectory(FolderPath);

                        // Get the list of customers
                        List<Customer> objCustomer = new List<Customer>();
                        DataTable dtCustomers = GetCustomerListSelect();

                        // Iterate through each customer to create folders
                        foreach (DataRow dtRow in dtCustomers.Rows)
                        {
                            string customerName = dtRow["DeliverToName"].ToString();
                            string customerCode = BL.Customer.GetCustomerAbbreviation(Convert.ToInt32(dtRow["ID"].ToString()));

                            // Create customer-wise folders
                            this.CreateCustomerWiseFolders(customerName, customerCode, FolderPath);
                        }
                    }
                }
                else
                {
                    // Show a warning if the base path is not available
                    Console.WriteLine("Warning: Base path does not exist.");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        private DataTable GetCustomerListSelect()
        {
            DataTable dt = new DataTable();

            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("CustomerListSelect", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = 1;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {

                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {

                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;

        }

        private void CreateCustomerWiseFolders(string customerName, string customerCode, string folderPath)
        {
            try
            {
                //MessageBox.Show("Creating folder for " + customerName);
                //string filePath = string.Empty;
                //filePath ="D:\\TCIS Major\\Customers\\"+ customerName;
                //string basePath = "D:\\TCIS Major\\" + ConfigurationManager.AppSettings["CustomerWiseFolder"].ToString();
                //string basePath = "D:\\TCIS Major\\TCIS Reports\\CustomerWise";
                //string basePath = "E:\\Tender-Care\\Test folder for new structure";
                //string MonthYear = DateTime.Now.Year.ToString() + DateTime.Now.ToString("MMM");
                //MessageBox.Show(basePath + "\\" + MonthYear);
                this.CreateIfMissing(folderPath);
                this.CreateIfMissing(folderPath + "\\" + customerName);
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "All Cost Centers");
                //this.CreateIfMissinfolderPathar + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Customer Service Issues");
                //this.CreateIfMissinfolderPathar + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports");
                //this.CreateIfMissinfolderPathar + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Deliveries");
                //this.CreateIfMissinfolderPathar + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Pick-ups");
                //this.CreateIfMissinfolderPathar + "\\" + customerName + "\\" + "All Cost Centers" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Reports \\" + "Cart Tracking");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "F&B" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Rooms" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Customer Service Issues");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Deliveries");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Pick-ups");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Cost Centers" + "\\" + "Spa" + "\\" + "Reports" + "\\" + "Soil-Clean Correlation");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Miscellaneous");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports");
                this.CreateIfMissing(folderPath + "\\" + customerName + "\\" + "Miscellaneous" + "\\" + "Reports" + "\\" + "Cart Tracking");
                this.CreateIfMissing(folderPath + "\\All Customers - All Cost Centers");
                this.CreateIfMissing(folderPath + "\\All Customers - Rooms");
                this.CreateIfMissing(folderPath + "\\All Customers - F&B");
                this.CreateIfMissing(folderPath + "\\All Customers - Spa");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Cart Tracking (CTR)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Clean Shipping (DM)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Customer Service Issues");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Misc");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Receiving (PU)");
                //this.CreateIfMissing(basePath + "\\" + customerName + "\\" + customerCode + " Soil Clean Correlation (SCC)");
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

            }
        }

        private void CreateIfMissing(string path)
        {
            System.IO.Directory.CreateDirectory(path);
        }

       


        #endregion Common Methods

        private void timer_Tick(object sender, EventArgs e)
        {
            //string LastUsedDateTime = BL.Common.GetLastUsedDateTimeInUserActivity(Classes.Common.GetSystemName(), Classes.Common.GetSystemIpAddress());
            //DateTime dtNow = DateTime.Now;
            //DateTime dtLastUsed = Convert.ToDateTime(LastUsedDateTime);

            //var timeDifference = (dtNow - dtLastUsed).Minutes;

            //int autologouttimer = Convert.ToInt32(ConfigurationManager.AppSettings["AutoLogoutTimer"].ToString());

            ////MessageBox.Show("Last used Time" + LastUsedDateTime + "  Time difference "+timeDifference.ToString());


            //if (timeDifference > autologouttimer - 1)
            //{
            //    //MessageBox.Show("Application will be closed soon");

            //}

            //if (timeDifference > autologouttimer)
            //{

                //Classes.Log.CreateMenuLogFile("LogOut");
                //Process.Start(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location + "\\TCIS.exe"));
                Application.Exit();
            //}
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID == 0)
            {
                Application.Exit();
            }
        }

        private void grpButtons_Enter(object sender, EventArgs e)
        {

        }

        private void grpLogin_Enter(object sender, EventArgs e)
        {

        }

        private void LoginWindowLoggerTimer_Tick(object sender, EventArgs e)
        {
            string systemNameFromFile = Classes.Common.GetSystemNameFromThisPCFile();
            string systemName = Classes.Common.GetSystemName();

            BL.Common.InsertUpdateUserLoggedIn(0,systemName,systemNameFromFile);


        }
    }
}