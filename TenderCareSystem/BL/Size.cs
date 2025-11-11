using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.Data;

namespace TenderCareSystem.BL
{
    public static class Size
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>  
        /// </summary>
        public static List<Entities.Size> SizeSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Size> objResult = objCon.objTenderCareSystemContainer.SizeSelect();

            return objResult.ToList<Entities.Size>();
        }

        /// <summary>
        /// Function fills Size combobox and sets it's selected index as 0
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
        /// </summary>
        public static CustomControls.CustomComboBox FillSizeComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {           
            List<Entities.Size> objSize = new List<Entities.Size>();
            objSize = SizeSelect();

            if ((objSize != null) && (objSize.Count > 0))
            {
                DataTable dtSize = new DataTable();
                dtSize.Columns.Add("Id");
                dtSize.Columns.Add("Size");

                foreach (Entities.Size item in objSize)
                {
                    if ((item.Size1 != null) && (item.Size1.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtSize.NewRow();

                        dtRow["Id"] = item.ID;
                        dtRow["Size"] = item.Size1;

                        dtSize.Rows.Add(dtRow);
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtSize.NewRow();

                    row["Id"] = 1;
                    row["Size"] = "<" + VC.ToString(val) + ">";

                    dtSize.Rows.InsertAt(row, 0);
                }

                if ((dtSize != null) && (dtSize.Rows.Count > 0))
                {
                    cbox.DataSource = dtSize;
                    cbox.DisplayMember = "Size";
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
        /// Function called from UI to get Size size ID
        /// Created By  : Suvarna S.    Date : 
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="sizeID">For filter</param>
        /// <returns>string</returns>
        public static string GetSize(int sizeID)
        {
            List<Entities.Size> objSize = new List<Entities.Size>();
            objSize = SizeSelect();

            string strSize = string.Empty;

            if ((objSize != null) && (objSize.Count != 0))
            {
                Entities.Size objSizeSingle = objSize.Find(
                        delegate(Entities.Size sze)
                        {
                            return sze.ID == sizeID;
                        }
                        );

                if (objSizeSingle != null)
                {
                    strSize = VC.ToString(objSizeSingle.Size1);
                }               
            }

            return strSize;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.Size> SizeSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Size> objResult =
                objCon.objTenderCareSystemContainer.SizeSelectSingleID(id);

            return objResult.ToList<Entities.Size>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="sizeID">For filter</param>
        /// <param name="flag">For filter</param>
        public static void SizeUpdateLockedFlag(int sizeID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.SizeUpdateLockedFlag(sizeID, flag);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void SizeUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.SizeUnlockAllTransactions();
        }

        #endregion Functions
    }
}