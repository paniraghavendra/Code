using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class Vendor
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 29-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.Vendor> VendorSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Vendor> objResult =
                objCon.objTenderCareSystemContainer.VendorSelect();

            return objResult.ToList<Entities.Vendor>();
        }

        /// <summary>
        /// Function gets data form EDM for single
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.Vendor> VendorSelectSingle(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Vendor> objResult =
                objCon.objTenderCareSystemContainer.VendorSelectSingle(id);

            return objResult.ToList<Entities.Vendor>();
        }

        /// <summary>
        /// Function Inserts recored in Vendor table
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objVendor">To insert into database</param>        
        /// <returns>Last inserted Vendor ID</returns>  
        /// </summary>
        public static int VendorInsert(Entities.Vendor objVendor)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VendorInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.VendorInsert(objVendor.Name
                , objVendor.StreetAddress
                , objVendor.City, objVendor.State, objVendor.PhoneNumber, objVendor.Contact);

            objVendor.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Vendor, VC.ToString(objVendor.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objVendor.ID);
        }

        /// <summary>
        /// Function updates record in Vendor table
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objVendor">To update into database</param>        
        /// <returns>Last updated Vendor ID</returns>  
        /// </summary>
        public static int VendorUpdate(Entities.Vendor objVendor)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VendorUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.VendorUpdate(objVendor.ID, objVendor.Name
                , objVendor.StreetAddress, objVendor.City, objVendor.State
                , objVendor.PhoneNumber, objVendor.Contact);

            objVendor.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.Vendor, VC.ToString(objVendor.ID), "");

            return VC.ToInt32(objVendor.ID);
        }

        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) in Vendor table
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="vendorID">To update into database</param>        
        /// <returns>Last deleted Vendor ID</returns>  
        /// </summary>
        public static int VendorDelete(int vendorID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.VendorDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.VendorDelete(vendorID);

            vendorID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.Vendor, VC.ToString(vendorID), "");

            return VC.ToInt32(vendorID);
        }

        /// <summary>
        /// Function called from UI to get Vendor Name for provided Vendor ID
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="vendorName">For filter</param>
        /// <returns>string</returns>
        public static string GetVendorName(string vendorName)
        {
            List<Entities.Vendor> objVendor = new List<Entities.Vendor>();
            objVendor = VendorSelect();

            string strName = string.Empty;

            if ((objVendor != null) && (objVendor.Count > 0))
            {
                Entities.Vendor objVendorSingle = objVendor.Find(
                         delegate(Entities.Vendor vendor)
                         {
                             return vendor.Name == vendorName;
                         }
                         );

                if (objVendorSingle != null)
                {
                    strName = Convert.ToString(objVendorSingle.Name);
                }
            }

            return strName;
        }

        /// <summary>
        /// Funcation fills Vendor drop down box              
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 30-June-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillVendorComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Vendor> objVendor =
                new List<Entities.Vendor>();
            objVendor = VendorSelect();

            if ((objVendor != null) && (objVendor.Count > 0))
            {
                // Group by object with its primary key
                var objVendorGroupBy = objVendor.GroupBy(
                    c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                if (objVendorGroupBy != null)
                {
                    DataTable dtVendor = new DataTable();
                    dtVendor.Columns.Add("ID");
                    dtVendor.Columns.Add("Name");

                    // Fill datatable to attach to combobox
                    foreach (Entities.Vendor value in objVendorGroupBy)
                    {
                        if ((value.Name != null)
                            && (value.Name.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtVendor.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Name"] = value.Name;
                            dtVendor.Rows.Add(dtRow);
                        }
                    }

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtVendor.NewRow();

                        row["ID"] = 0;
                        row["Name"] = "<" + VC.ToString(val) + ">";

                        dtVendor.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtVendor != null) && (dtVendor.Rows.Count > 0))
                    {
                        cbox.DataSource = dtVendor;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Name";

                        if (cbox.Items.Count > 0)
                        {
                            cbox.SelectedIndex = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.Vendor> VendorSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Vendor> objResult =
                objCon.objTenderCareSystemContainer.VendorSelectSingle(id);

            return objResult.ToList<Entities.Vendor>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="vendorID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void VendorUpdateLockedFlag(int vendorID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.VendorUpdateLockedFlag(vendorID, flag);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void VendorUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.VendorUnlockAllTransactions();
        }

        #endregion Functions
    }
}