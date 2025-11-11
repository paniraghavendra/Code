using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;
using System.Data.Objects;
using System.Windows.Forms;

namespace TenderCareSystem.BL
{
    /// <summary>
    /// Created By: Ravi K  Date: 17th June 2013
    /// Remarks: This class provides the functionality to
    ///          Save and retrieve the information on the 
    ///          Resources alloted to each PC.
    /// </summary>
    public static class SystemSettings
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 17-June-2011
        /// Modified By : Suvarna S.    Date : 30-Sept-2011
        /// Mod Reason  : Provided computer name parameter to EMD function
        /// </summary>    
        /// <param name="portValue">To set filter</param>
        /// <returns>string</returns>         
        public static string SystemSettingsSelectName(string portValue, bool withComName)
        {
            string value = string.Empty;

            ConnectionString objCon = new ConnectionString();

            if (withComName)
            {
                ObjectResult<Entities.SystemSetting> objResult =
                    objCon.objTenderCareSystemContainer.SystemSettingsSelectSingle(portValue
                    , TenderCareSystem.Forms.TenderCareInformationSystemForm.computerName);

                List<Entities.SystemSetting> objPorts = new List<Entities.SystemSetting>();
                objPorts = objResult.ToList<Entities.SystemSetting>();

                if ((objPorts != null) && (objPorts.Count > 0)) 
                {
                    value = Convert.ToString(objPorts[0].Name);
                }
            }
            else
            {
                ObjectResult<Entities.SystemSetting> objResult =
                    objCon.objTenderCareSystemContainer.SystemSettingsSelectSingle(portValue
                    , string.Empty);

                List<Entities.SystemSetting> objPorts = new List<Entities.SystemSetting>();
                objPorts = objResult.ToList<Entities.SystemSetting>();

                if ((objPorts != null) && (objPorts.Count > 0))
                {
                    value = Convert.ToString(objPorts[0].Name);
                }
            }

            return value;
        }

        /// <summary>
        /// Function gets data form EDM.
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="portValue">To set filter</param>
        /// <returns>string</returns>         
        public static string SystemSettingsSelectValue(string portValue, bool withComName)
        {
            string value = string.Empty;
            
            ConnectionString objCon = new ConnectionString();
            try
            {

                if (withComName)
                {
                    ObjectResult<Entities.SystemSetting> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsSelectSingle(portValue
                        , TenderCareSystem.Forms.TenderCareInformationSystemForm.computerName);

                    List<Entities.SystemSetting> objPorts = new List<Entities.SystemSetting>();
                    objPorts = objResult.ToList<Entities.SystemSetting>();

                    if ((objPorts != null) && (objPorts.Count > 0))
                    {
                        value = Convert.ToString(objPorts[0].Value);
                    }
                }
                else
                {
                    ObjectResult<Entities.SystemSetting> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsSelectSingle(portValue
                        , string.Empty);

                    List<Entities.SystemSetting> objPorts = new List<Entities.SystemSetting>();
                    objPorts = objResult.ToList<Entities.SystemSetting>();

                    if ((objPorts != null) && (objPorts.Count > 0))
                    {
                        value = Convert.ToString(objPorts[0].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Print Ex:" + ex.Message.ToString());
            }
            return value;
        }

        /// <summary>
        /// Function Inserts/Updates record in ports table
        /// Created By  : Suvarna S.    Date : 17-June-2011
        /// Modified By : Suvarna S.    Date : 30-Sept-2011
        /// Mod Reason  : Provided computer name parameter to EMD function
        /// </summary>   
        /// <param name="value">For filter</param>
        /// <param name="name">For filter</param>        
        /// </summary>
        public static void SystemSettingsInsertUpdate(string value, string name, bool withComName)
        {
            string pName = SystemSettingsSelectName(value, withComName);

            ConnectionString objCon = new ConnectionString();

            if (!string.IsNullOrEmpty(pName))
            {
                if (withComName)
                {
                    ObjectResult<Entities.SystemSettingsUpdate_Result> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsUpdate(value, name
                        , TenderCareSystem.Forms.TenderCareInformationSystemForm.computerName);
                }
                else
                {
                    ObjectResult<Entities.SystemSettingsUpdate_Result> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsUpdate(value, name
                        , string.Empty);
                }
            }
            else
            {
                if (withComName)
                {
                    ObjectResult<Entities.SystemSettingsInsert_Result> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsInsert(value, name
                        , TenderCareSystem.Forms.TenderCareInformationSystemForm.computerName);
                }
                else
                {
                    ObjectResult<Entities.SystemSettingsInsert_Result> objResult =
                        objCon.objTenderCareSystemContainer.SystemSettingsInsert(value, name
                        , string.Empty);
                }
            }
        }
        
        /// <summary>
        /// Added by: Ravi K        Date:18th Oct 2013
        /// Remarks: inserts the PCName to the Database.
        /// </summary>
        /// <param name="computerName"></param>
        internal static void PCNameInsert(string computerName)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.InsertPCName_Result> objResult =
                objCon.objTenderCareSystemContainer.InsertPCName_Result(computerName);
        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: Inserts the allotment of the Hardware Resources
        ///          whose status is set to tru to be indicated as allotted.
        /// </summary>
        internal static void InsertUpdateAllottedResource(int pcID,int resourceID,bool isAvbl
            ,DateTime createdDate,DateTime modifiedDate,int createdByUserID,int modifiedByUserID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.InsertAllottedResources_Result> objResult =
                objCon.objTenderCareSystemContainer.InsertAllottedResources(pcID,resourceID,
                isAvbl, createdDate, modifiedDate, createdByUserID, modifiedByUserID);
        }
        
        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: Gets the PCName by PCID
        /// </summary>
        /// <param name="computerName"></param>
        /// <returns></returns>
        internal static List<Entities.GetPCNameView> GetPCIDbyPCName(string computerName)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.GetPCNameView> objResult =
                objCon.objTenderCareSystemContainer.
                GetPCIDbyName(computerName);

            return objResult.ToList<Entities.GetPCNameView>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: Gets the ResourceID by ResourceName
        /// </summary>
        /// <param name="computerName"></param>
        /// <returns></returns>
        internal static List<Entities.GetMasterResourcesView> GetResourceIDbyResourceName(string ResourceName)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.GetMasterResourcesView> objResult =
                objCon.objTenderCareSystemContainer.
                GetResourceIDbyName(ResourceName);

            return objResult.ToList<Entities.GetMasterResourcesView>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:18th Oct 2013
        /// Remarks: Gets the ResourceID by PCID
        /// </summary>
        /// <param name="pCID"></param>
        /// <returns></returns>
        internal static List<Entities.GetAllAllottedResourcesView> GetAllResourcesStatusbyPCID(int pCID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.GetAllAllottedResourcesView> objResult =
                objCon.objTenderCareSystemContainer.
                GetAllottedResourcesbyPCID(pCID);

            return objResult.ToList<Entities.GetAllAllottedResourcesView>();
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date : 21st Oct 2013
        /// Remarks: Gets the status of the Resource Allotted to the
        ///          for Availablility.
        /// </summary>
        /// <param name="pCID"></param>
        /// <param name="resourceID"></param>
        /// <returns></returns>
        internal static List<Entities.GetAllAllottedResourcesView> GetResourceStatusbyResourceIDandPCID(int pCID, int resourceID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.GetAllAllottedResourcesView> objResult =
                objCon.objTenderCareSystemContainer.
                GetAllottedResourceStatusbyResourceIDPCID(pCID,resourceID);

            return objResult.ToList<Entities.GetAllAllottedResourcesView>();
        }
        #endregion Functions
    }
}