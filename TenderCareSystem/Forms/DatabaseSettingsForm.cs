using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Xml;
using System.Reflection;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// DatabaseSettingsForm.cs - File name : This class file is the code behind file 
    /// for DatabaseSettingsForm, 
    /// which is used to save database settings in decrypted format
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 03/01/2011(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class DatabaseSettingsForm : BaseForm
    {
        #region Constructors

        public DatabaseSettingsForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function writes data into config file in decrypted format
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void WriteData(string key, string value)
        {
            // load config document for current assembly 
            XmlDocument doc = loadConfigDocument();

            // retrieve appSettings node 
            XmlNode node = doc.SelectSingleNode("//appSettings");

            if (node == null)
            {
                //XmlElement newitem = doc.CreateElement("ConnectionStrings");
                throw new InvalidOperationException("appSettings section not found in config file.");
            }

            try
            {
                // select the 'add' element that contains the key 
                XmlElement elem = (XmlElement)node.SelectSingleNode(string.Format("//add[@key='{0}']", key));

                if (elem != null)
                {
                    // add value for key 
                    elem.SetAttribute("value", value);
                }
                else
                {
                    // key was not found so create the 'add' element 
                    // and set it's key/value attributes 
                    elem = doc.CreateElement("add");
                    elem.SetAttribute("key", key);
                    elem.SetAttribute("value", value);

                    node.AppendChild(elem);
                }
                doc.Save(getConfigFilePath());
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        /// <summary>
        /// Function loads config document
        /// </summary>
        /// <returns></returns>
        public static XmlDocument loadConfigDocument()
        {
            XmlDocument doc = null;
            try
            {
                doc = new XmlDocument();
                doc.Load(getConfigFilePath());
                return doc;
            }
            catch (System.IO.FileNotFoundException e)
            {
                throw new Exception("No configuration file found.", e);
            }
        }

        /// <summary>
        /// Function gets path of config file
        /// </summary>
        /// <returns></returns>
        public static string getConfigFilePath()
        {
            return Assembly.GetExecutingAssembly().Location + ".config";
        }

        /// <summary>
        /// Function does necessary validation before saving the record
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtServer.Text.Trim()))
            {
                errorProvider.SetError(txtServer, "Please enter Server Name");
                txtServer.Focus();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtDatabase.Text.Trim()))
            {
                errorProvider.SetError(txtDatabase, "Please enter Database Name");
                txtDatabase.Focus();
                validateFlag = false;
            }

            return validateFlag;
        }

        #endregion Functions

        #region Form Events

        private void DatabaseSettingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Get the AppSettings section.
                txtServer.Text = Convert.ToString(ConfigurationManager.AppSettings["DataSource"]);
                txtDatabase.Text = Convert.ToString(ConfigurationManager.AppSettings["InitialCatalog"]);
                txtUserID.Text = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
                txtDatabasePassword.Text = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));
                //txtUserID.Text = "sa";
                //txtDatabasePassword.Text = "clarion";
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDatabaseSettingsSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateForm())
                {
                    WriteData("DataSource", txtServer.Text.Trim());
                    WriteData("InitialCatalog", txtDatabase.Text.Trim());
                    WriteData("UserID", EncryptionHelper.EncryptText(txtUserID.Text.Trim()));
                    WriteData("Password", EncryptionHelper.EncryptText(txtDatabasePassword.Text.Trim()));
                    //WriteData("UserID", EncryptionHelper.EncryptText("sa"));
                    //WriteData("Password", EncryptionHelper.EncryptText(""));

                    Classes.Common.ShowMessage("Settings saved successfully, kindly restart the application.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDatabaseSettingsClose_Click(object sender, EventArgs e)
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

        private void txtServer_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtServer, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDatabase_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtDatabase, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void DatabaseSettingsForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Form Events
    }
}