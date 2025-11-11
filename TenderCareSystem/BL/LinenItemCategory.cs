using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public class LinenItemCategory
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>    
        public static List<Entities.LinenItemCategory> LinenItemCategorySelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.LinenItemCategory> objResult = 
                objCon.objTenderCareSystemContainer.LinenItemCategorySelect();

            return objResult.ToList<Entities.LinenItemCategory>();        
        }

        /// <summary>
        /// Function called from UI to get Linen Item Category Name providing Linen Item Category ID
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="LinenItemCategoryID">For filter</param>
        /// <returns></returns>
        public static string GetLinenItemCategoryName(int LinenItemCategoryID)
        {
            List<Entities.LinenItemCategory> objLinenItemCategory = 
                new List<Entities.LinenItemCategory>();
            objLinenItemCategory = LinenItemCategorySelect();

            string strName = string.Empty;

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count != 0))
            {
                Entities.LinenItemCategory objLinenItemCategorySingle = objLinenItemCategory.Find(
                         delegate(Entities.LinenItemCategory cat)
                         {
                             return cat.ID == LinenItemCategoryID;
                         }
                         );

                if (objLinenItemCategorySingle != null)
                {
                    strName = Convert.ToString(objLinenItemCategorySingle.Name);
                }                
            }

            return strName;
        }

        /// <summary>
        /// Function will fill Linen Item Category list
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="lst"></param>
        /// <returns>CustomCheckedListBox</returns>
        public static CustomControls.CustomCheckedListBox FillLinenItemCategoryList(
            CustomControls.CustomCheckedListBox lst)
        {
            List<Entities.LinenItemCategory> objLinenItemCategory = new List<Entities.LinenItemCategory>();
            objLinenItemCategory = LinenItemCategorySelect();

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count != 0))
            {
                lst.DataSource = objLinenItemCategory;
                lst.ValueMember = "ID";
                lst.DisplayMember = "Name";
            }

            return lst;
        }

        public static CustomControls.CustomCheckedListBox FillLinenItemCategoryList(CustomControls.CustomCheckedListBox lst, bool needFirstRecord, SelectAllEnum val, int divisionID)
        {
            List<Entities.LinenItemCategory> objLinenItemCategory =
                new List<Entities.LinenItemCategory>();
            objLinenItemCategory = LinenItemCategorySelectForCustomerDivision(divisionID);

            DataTable dtCategory = new DataTable();
            dtCategory.Columns.Add("ID");
            dtCategory.Columns.Add("Category");

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
            {
                var objLinenItemCategoryGroupBby = objLinenItemCategory.GroupBy(
                    c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                if (objLinenItemCategoryGroupBby != null)
                {
                    foreach (Entities.LinenItemCategory value in objLinenItemCategoryGroupBby)
                    {
                        if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCategory.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Category"] = value.Name;
                            dtCategory.Rows.Add(dtRow);
                        }
                    }

                    DataView dtView = dtCategory.DefaultView;
                    dtView.Sort = "Category";
                    dtCategory = dtView.ToTable();
                }
            }

            if (needFirstRecord)
            {
                DataRow row = dtCategory.NewRow();

                row["ID"] = 0;
                row["Category"] = "<" + VC.ToString(val) + ">";

                dtCategory.Rows.InsertAt(row, 0);
            }

            if ((dtCategory != null) && (dtCategory.Rows.Count > 0))
            {
                lst.DataSource = dtCategory;
                lst.ValueMember = "ID";
                lst.DisplayMember = "Category";

                if (lst.Items.Count > 0)
                {
                    lst.SelectedIndex = 0;
                }
            }

            return lst;
        }
        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.LinenItemCategory> LinenItemCategorySelectForCustomerDivision(
            int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.LinenItemCategory> objResult = 
                objCon.objTenderCareSystemContainer.LinenItemCategorySelectForCustomerDivision(divisionID);

            return objResult.ToList<Entities.LinenItemCategory>();
        }

        /// <summary>
        /// Function gets data from EDM for selected customer Divisions
        /// Created By  : Suvarna S     Date : 05-Mar-2001
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="divisionIDs">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.LinenItemCategory> LinenItemCategorySelectForCustomerDivisions(
            string divisionIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.LinenItemCategory> objResult = 
                objCon.objTenderCareSystemContainer.LinenItemCategorySelectForCustomerDivisions(
                divisionIDs);

            return objResult.ToList<Entities.LinenItemCategory>();
        } 

        /// <summary>
        /// Funcation fills color drop down box        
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
        /// <param name="divisionID">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCategoryCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val, int divisionID)
        {
            List<Entities.LinenItemCategory> objLinenItemCategory = 
                new List<Entities.LinenItemCategory>();
            objLinenItemCategory = LinenItemCategorySelectForCustomerDivision(divisionID);

            DataTable dtCategory = new DataTable();
            dtCategory.Columns.Add("ID");
            dtCategory.Columns.Add("Category");

            if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
            {
                var objLinenItemCategoryGroupBby = objLinenItemCategory.GroupBy(
                    c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                if (objLinenItemCategoryGroupBby != null)
                {
                    foreach (Entities.LinenItemCategory value in objLinenItemCategoryGroupBby)
                    {
                        if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCategory.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Category"] = value.Name;
                            dtCategory.Rows.Add(dtRow);
                        }
                    }

                    DataView dtView = dtCategory.DefaultView;
                    dtView.Sort = "Category";
                    dtCategory = dtView.ToTable();                   
                }
            }

            if (needFirstRecord)
            {
                DataRow row = dtCategory.NewRow();

                row["ID"] = 0;
                row["Category"] = "<" + VC.ToString(val) + ">";

                dtCategory.Rows.InsertAt(row, 0);
            }

            if ((dtCategory != null) && (dtCategory.Rows.Count > 0))
            {
                cbox.DataSource = dtCategory;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "Category";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 27-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>    
        public static List<Entities.LinenItemCategory> LinenItemCategorySelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.LinenItemCategory> objResult =
                objCon.objTenderCareSystemContainer.LinenItemCategorySelectSingleID(id);

            return objResult.ToList<Entities.LinenItemCategory>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 22-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="linenItemCategoryID">For filter</param>
        /// <param name="flag">For filter</param>
        public static void LinenItemCategoryUpdateLockedFlag(
            int linenItemCategoryID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.LinenItemCategoryUpdateLockedFlag(
                linenItemCategoryID, flag);
        }



        /// <summary>
        /// Function gets linen item category name for provided category ID.
        /// Created By  : Suvarna S.    Date : 23-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="categoryID">For filter</param>            
        /// <returns>string</returns>
        public static string GetLinenItemCategory(int categoryID)
        {
            List<Entities.LinenItemCategory> objLinenItem = new List<Entities.LinenItemCategory>();
            objLinenItem = LinenItemCategorySelect();

            string category = string.Empty;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItemCategory objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItemCategory item)
                        {
                            return item.ID == categoryID;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    category = objLinenItemSingle.Name;
                }
            }

            return category;
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void LinenItemCategoryUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.LinenItemCategoryUnlockAllTransactions();
        }

        #endregion Functions
    }
}