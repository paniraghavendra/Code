using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using System.Windows.Forms;
using System.Data;
using System.Text.RegularExpressions;
using TenderCareSystem.Enums;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class UtilityItem
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>  
        public static List<Entities.UtilityItem> UtilityItemSelect(int flag)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UtilityItem> objResult =
                objCon.objTenderCareSystemContainer.UtilityItemSelect(flag);

            return objResult.ToList<Entities.UtilityItem>();
        }
        /// comment tested with umesh login
        /// <summary>
        /// Function gets Utility Items from database through EDM and fills combobox
        /// Also sets 
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUtilityItemsCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val
            , int suppliesOrUtility)
        {
            List<Entities.UtilityItem>  objUtilityItem = new List<Entities.UtilityItem>();
            objUtilityItem = UtilityItemSelect(suppliesOrUtility);

            if ((objUtilityItem != null) && (objUtilityItem.Count > 0))
            {
                DataTable dtUtilityItem = new DataTable();
                dtUtilityItem.Columns.Add("Id");
                dtUtilityItem.Columns.Add("Name");

                foreach (Entities.UtilityItem item in objUtilityItem)
                {
                    if ((item.Name != null) && (item.Name.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtUtilityItem.NewRow();

                        dtRow["Id"] = item.ID;
                        dtRow["Name"] = item.Name;

                        dtUtilityItem.Rows.Add(dtRow);
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUtilityItem.NewRow();

                    row["Id"] = 1;
                    row["Name"] = "<" + VC.ToString(val) + ">";

                    dtUtilityItem.Rows.InsertAt(row, 0);
                }

                if ((dtUtilityItem != null) && (dtUtilityItem.Rows.Count > 0))
                {
                    cbox.DataSource = dtUtilityItem;
                    cbox.DisplayMember = "Name";
                    cbox.ValueMember = "ID";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation fills Unit Of Measurement drop down box  
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// Modified By : Suvarna S.    Date : 30-Dec-2011
        /// Mod Reason  : Filled drop down with the values from database instead of enum
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUnitOfMeasurementCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val, int value)
        {
            List<Entities.UtilityItem> objUtilityItem = new List<Entities.UtilityItem>();
            objUtilityItem = UtilityItemSelect(value);

            if ((objUtilityItem != null) && (objUtilityItem.Count > 0))
            {
                DataTable dtUtilityItem = new DataTable();
                dtUtilityItem.Columns.Add("Id");
                dtUtilityItem.Columns.Add("Name");

                foreach (Entities.UtilityItem item in objUtilityItem)
                {
                    if ((item.UnitOfMeasurement != null) && 
                        (item.UnitOfMeasurement.ToString().Trim() != string.Empty))
                    {
                        DataRow[] existingRows = dtUtilityItem.Select(
                            "Name = '" + item.UnitOfMeasurement.Replace("'","''") + "'");

                        if (existingRows.Length == 0)
                        {
                            DataRow dtRow = dtUtilityItem.NewRow();

                            dtRow["Id"] = item.ID;
                            dtRow["Name"] = item.UnitOfMeasurement;

                            dtUtilityItem.Rows.Add(dtRow);
                        }
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUtilityItem.NewRow();

                    row["Id"] = 1;
                    row["Name"] = "<" + VC.ToString(val) + ">";

                    dtUtilityItem.Rows.InsertAt(row, 0);
                }

                if ((dtUtilityItem != null) && (dtUtilityItem.Rows.Count > 0))
                {
                    cbox.DataSource = dtUtilityItem;
                    cbox.DisplayMember = "Name";
                    cbox.ValueMember = "ID";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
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
        public static List<Entities.UtilityItem> UtilityItemSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UtilityItem> objResult =
                objCon.objTenderCareSystemContainer.UtilityItemSelectSingleID(id);

            return objResult.ToList<Entities.UtilityItem>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="utilityItemID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void UtilityItemUpdateLockedFlag(int utilityItemID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.UtilityItemUpdateLockedFlag(
                utilityItemID, flag);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void UtilityItemUnlockAllTransactions(bool utilityOrSupply)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.UtilityItemUnlockAllTransactions(utilityOrSupply);
        }

        internal static DataTable ChemicalsAllSelect()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("ChemicalsAllSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static void InsertUpdateChemicals(string ChemicalName, int typeId, decimal cost)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertUpdateChemicals", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@chemicalName", SqlDbType.VarChar).Value = ChemicalName;
                cmd.Parameters.Add("@typeId", SqlDbType.Int).Value = typeId;
                cmd.Parameters.Add("@cost", SqlDbType.Int).Value = cost;
                cmd.Parameters.Add("@addedBy", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@modifiedBy", SqlDbType.Int).Value = 1;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }



        #endregion Functions
    }
}