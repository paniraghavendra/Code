using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CommonReportExportProject
{
 #region Public Variable

    public class ConnectionString{

        public TenderCareSystemContainer objTenderCareSystemContainer;

        #endregion Public Variable

        #region Constructor

        
        public ConnectionString()
        {
            //Added by Umesh for testing purpose

            //ConfigurationManager.AppSettings["InitialCatalog"] = "TenderCareSystem";
            //ConfigurationManager.AppSettings["DataSource"] = "UMESH_WAGHMARE\\MSSQLSERVER2019";
            //ConfigurationManager.AppSettings["UserID"] = "fziH1N5qq08=";
            //ConfigurationManager.AppSettings["Password"] = "ahb42+JkDpHkqQSYq/BCAw==";

            string ClientConnectionString = new System.Data.EntityClient.EntityConnectionStringBuilder
            {
                Metadata = "res://*/TenderCareSystem.csdl|res://*/TenderCareSystem.ssdl|res://*/TenderCareSystem.msl",
                Provider = "System.Data.SqlClient",
                ProviderConnectionString = new System.Data.SqlClient.SqlConnectionStringBuilder
                {
            

                    //InitialCatalog = ConfigurationManager.AppSettings["InitialCatalog"],
                    //DataSource = ConfigurationManager.AppSettings["DataSource"],
                    //UserID = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["UserID"])), 
                    //Password = EncryptionHelper.DecryptText(Convert.ToString(ConfigurationManager.AppSettings["Password"])),
                    InitialCatalog = "TenderCareSystem",
                    DataSource = "UMESH_WAGHMARE\\MSSQLSERVER2019",
                    UserID = EncryptionHelper.DecryptText(Convert.ToString("fziH1N5qq08=")),
                    Password = EncryptionHelper.DecryptText(Convert.ToString("ahb42+JkDpHkqQSYq/BCAw==")),
                    ConnectTimeout= 600,
                    MultipleActiveResultSets = true

                }.ConnectionString
            }.ConnectionString;
                        
            //ClientConnectionString = ClientConnectionString.Replace("User ID=tcis;Password=clarion", "Trusted_Connection=True");
            objTenderCareSystemContainer = new TenderCareSystemContainer(ClientConnectionString);
        }

        #endregion Constructor
    }
}
