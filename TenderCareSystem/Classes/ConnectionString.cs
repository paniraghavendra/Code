using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entities;
using System.Configuration;

namespace TenderCareSystem.Classes
{
    /// <summary>
    /// ConnectionString metadata required for EDM
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 06-Dec-2010
    /// Modified By     : Suvarna S.
    /// Modified Date   : --
    /// Modified Reason : --
    /// </history>
    
    public class ConnectionString
    {
        #region Public Variable

        public TenderCareSystemContainer objTenderCareSystemContainer;

        #endregion Public Variable

        #region Constructor

        
        public ConnectionString()
        {


            string ClientConnectionString = new System.Data.EntityClient.EntityConnectionStringBuilder
            {
                Metadata = "res://*/TenderCareSystem.csdl|res://*/TenderCareSystem.ssdl|res://*/TenderCareSystem.msl",
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = new System.Data.SqlClient.SqlConnectionStringBuilder
                {


                    InitialCatalog = ConfigurationManager.AppSettings["InitialCatalog"],
                    DataSource = ConfigurationManager.AppSettings["DataSource"],
                    UserID = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"])),
                    Password = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"])),
                    //InitialCatalog = "TenderCareSystem",
                    //DataSource = "UMESH_WAGHMARE\\MSSQLSERVER2019",
                    //UserID = EncryptionHelper.DecryptText(Convert.ToString("fziH1N5qq08=")),
                    //Password = EncryptionHelper.DecryptText(Convert.ToString("ahb42+JkDpHkqQSYq/BCAw==")),
                    ConnectTimeout= 600,
                    MultipleActiveResultSets = true

                }.ConnectionString
            }.ConnectionString;
                        
            //ClientConnectionString = ClientConnectionString.Replace("User ID=tcis;Password=clarion", "Trusted_Connection=True");
            objTenderCareSystemContainer = new TenderCareSystemContainer(ClientConnectionString);
        }
        public string GetConnectionString()
        {

            string ClientConnectionString = string.Empty;

            string InitialCatalog = "Initial Catalog=" + ConfigurationManager.AppSettings["InitialCatalog"];
            string DataSource = "Data Source=" + ConfigurationManager.AppSettings["DataSource"];
            string UserID = "User ID=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"]));
            string Password = "Password=" + EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"]));

            ClientConnectionString = DataSource + ";" + InitialCatalog + ";" + UserID + ";" + Password;

            return ClientConnectionString;
        }


        #endregion Constructor
    }
}