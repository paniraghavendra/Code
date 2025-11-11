using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;
using System.Data.Objects;
using System.Data;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class CustomerDivision
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>     
        public static List<Entities.CustomerDivision> CustomerDivisionSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDivision> objResult = 
                objCon.objTenderCareSystemContainer.CustomerDivisionSelect();

            return objResult.ToList<Entities.CustomerDivision>();
        }

        /// <summary>
        /// Function fills division combobox and sets it's selected index as 0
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
        public static CustomControls.CustomComboBox FillDivisionCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.CustomerDivision> objCustomerDivision = new List<Entities.CustomerDivision>();
            objCustomerDivision = CustomerDivisionSelect();

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtDivision = new DataTable();
                dtDivision.Columns.Add("ID");
                dtDivision.Columns.Add("Division");

                foreach (Entities.CustomerDivision item in objCustomerDivision)
                {
                    if ((item.Division != null) && (item.Division.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtDivision.NewRow();

                        dtRow["ID"] = item.ID;
                        dtRow["Division"] = item.Division;

                        dtDivision.Rows.Add(dtRow);
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtDivision.NewRow();

                    row["ID"] = 0;
                    row["Division"] = "<" + VC.ToString(val) + ">";

                    dtDivision.Rows.InsertAt(row, 0);
                }

                if ((dtDivision != null) && (dtDivision.Rows.Count > 0))
                {
                    cbox.DataSource = dtDivision;
                    cbox.DisplayMember = "Division";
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
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <param name="needFirstRecord">For filter</param>
        /// <returns>List entity</returns>   
        public static List<Entities.CustomerDivisionName> CustomerDivisionNameSelect(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDivisionName> objResult = 
                objCon.objTenderCareSystemContainer.CustomerDivisionNameSelect(id);

            return objResult.ToList<Entities.CustomerDivisionName>();            
        }

        /// <summary>
        /// Function gets data form CustomerDivisionNameSelect
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="id">For filter</param>
        /// <returns>string</returns>
        public static string GetCustomerDivision(int id)
        {
            List<Entities.CustomerDivisionName> objCustomerDivision = 
                new List<Entities.CustomerDivisionName>();
            objCustomerDivision = CustomerDivisionNameSelect(id);

            string strDivision = string.Empty;

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                Entities.CustomerDivisionName objCustomerDivisionSingle = objCustomerDivision.Find(
                        delegate(Entities.CustomerDivisionName div)
                        {
                            return div.ID == id;
                        }
                        );                

                if (objCustomerDivisionSingle != null)
                {
                    strDivision = objCustomerDivisionSingle.Division;
                }
            }

            return strDivision;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>
        /// <param name="divId">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerDivision> CustomerDivisionSelectSingle(int divId)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDivision> objResult =
                objCon.objTenderCareSystemContainer.CustomerDivisionSelectSingle(divId);

            return objResult.ToList<Entities.CustomerDivision>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 28-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>
        /// <param name="custDivisions">For filter</param>
        /// <param name="custID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustwiseDivwiseLinenItemsSelect> SelectCustomerwiseDivisionwiseLinenItemCategories(
            string custDivisions, int custID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustwiseDivwiseLinenItemsSelect> objResult =
                objCon.objTenderCareSystemContainer.SelectCustomerwiseDivisionwiseLinenItemCategories(
                custDivisions, custID);

            return objResult.ToList<Entities.CustwiseDivwiseLinenItemsSelect>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 29-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>
        /// <param name="custDivisions">For filter</param>       
        /// <returns>List entity</returns>
        public static List<Entities.CustomerDivision> CustomerDivisionSelectForSelectedDivisions(string custDivs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDivision> objResult = 
                objCon.objTenderCareSystemContainer.CustomerDivisionSelectForSelectedDivisions(custDivs);

            return objResult.ToList<Entities.CustomerDivision>();
        }

        /// <summary>
        /// Function fills division combobox and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 29-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <param name="custDivisions">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDivisionComboboxForSelectedDivisions(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val, string custDivs)
        {
            List<Entities.CustomerDivision> objCustomerDivision = new List<Entities.CustomerDivision>();
            objCustomerDivision = CustomerDivisionSelectForSelectedDivisions(custDivs);

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtDivision = new DataTable();
                dtDivision.Columns.Add("ID");
                dtDivision.Columns.Add("Division");

                foreach (Entities.CustomerDivision item in objCustomerDivision)
                {
                    if ((item.Division != null) && (item.Division.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtDivision.NewRow();

                        dtRow["ID"] = item.ID;
                        dtRow["Division"] = item.Division;

                        dtDivision.Rows.Add(dtRow);
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtDivision.NewRow();

                    row["ID"] = 0;
                    row["Division"] = "<" + VC.ToString(val) + ">";

                    dtDivision.Rows.InsertAt(row, 0);
                }

                if ((dtDivision != null) && (dtDivision.Rows.Count > 0))
                {
                    cbox.DataSource = dtDivision;
                    cbox.DisplayMember = "Division";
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
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="customerDivisionID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void CustomerDivisionUpdateLockedFlag(int customerDivisionID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerDivisionUpdateLockedFlag(
                customerDivisionID, flag);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void CustomerDivisionUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerDivisionUnlockAllTransactions();
        }

       
        public static CustomControls.CustomCheckedListBox FillCustomerDivisionList(
            CustomControls.CustomCheckedListBox lst)
        {
            List<Entities.CustomerDivision> objCustomerDivision = new List<Entities.CustomerDivision>();
            objCustomerDivision = CustomerDivisionSelect();

            if ((objCustomerDivision != null) && (objCustomerDivision.Count != 0))
            {
                lst.DataSource = objCustomerDivision;
                lst.ValueMember = "ID";
                lst.DisplayMember = "Division";
            }

            return lst;
        }

        #endregion Functions
    }
}