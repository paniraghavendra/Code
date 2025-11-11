using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class LinenItem
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM        
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItem> LinenItemSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItem> objResult =
                objCon.objTenderCareSystemContainer.LinenItemSelect();
            return objResult.ToList<Entities.LinenItem>();
        }

        ///// <summary>
        ///// Function gets data form EDM        
        ///// Created By  : Suvarna S.    Date :
        ///// Modified By : Suvarna S.    Date : 17-Apr-2011
        ///// Mod Reason  : For renaming the object
        ///// </summary>        
        ///// <returns>List entity</returns> 
        //public static List<Entities.LinenItem> LinenItemSelect(Byte LinenItemStatus)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    ObjectResult<Entities.LinenItem> objResult =
        //        objCon.objTenderCareSystemContainer.LinenItemListSelect(LinenItemStatus);
        //    return objResult.ToList<Entities.LinenItem>();
        //}

        /// <summary>
        /// Funcation fills linen item drop down box     
        /// Created By  : Suvarna S.    Date : 03-Mar-2011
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
        public static CustomControls.CustomComboBox FillLinenItemCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val, Byte LinenItemItemStatus)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                var objLinenItemGroupBby = objLinenItem.GroupBy(
                    c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                if (objLinenItemGroupBby != null)
                {
                    DataTable dtLinenItem = new DataTable();
                    dtLinenItem.Columns.Add("ID");
                    dtLinenItem.Columns.Add("LinenItem");

                    foreach (Entities.LinenItem value in objLinenItemGroupBby)
                    {
                        if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtLinenItem.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["LinenItem"] = value.Name;
                            dtLinenItem.Rows.Add(dtRow);
                        }
                    }

                    DataView dtView = dtLinenItem.DefaultView;
                    dtView.Sort = "LinenItem";
                    dtLinenItem = dtView.ToTable();                    

                    if (needFirstRecord)
                    {
                        DataRow row = dtLinenItem.NewRow();

                        row["ID"] = 0;
                        row["LinenItem"] = "<" + VC.ToString(val) + ">";

                        dtLinenItem.Rows.InsertAt(row, 0);
                    }

                    if ((dtLinenItem != null) && (dtLinenItem.Rows.Count > 0))
                    {
                        cbox.DataSource = dtLinenItem;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "LinenItem";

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
        /// Function gets data form LinenItemSelect
        /// Checks for null and returns unit cost
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date :
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="itemID">For filter</param>            
        /// <returns>decimal</returns>
        public static decimal GetUnitCost(int itemID)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            decimal unitCost = 0;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItem objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItem item)
                        {
                            return item.ID == itemID;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    unitCost = objLinenItemSingle.UnitCostInDollar;
                }
            }

            return unitCost;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 30-Mar-2011
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>     
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItem> LinenItemSelectSingle(int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItem> objResult =
                objCon.objTenderCareSystemContainer.LinenItemSelectSingle(linenItemID);
            return objResult.ToList<Entities.LinenItem>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 27-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>     
        /// <param name="linenItemID">For filter</param>
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItem> LinenItemSelectSingleID(int linenItemID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItem> objResult =
                objCon.objTenderCareSystemContainer.LinenItemSelectSingleID(linenItemID);
            return objResult.ToList<Entities.LinenItem>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 27-Apr-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItemNameAbbreviation> LinenItemNameAbbreviationSelect(int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemNameAbbreviation> objResult =
                objCon.objTenderCareSystemContainer.LinenItemNameAbbreviationSelect(customerID);
            return objResult.ToList<Entities.LinenItemNameAbbreviation>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 27-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>        
        /// <returns>List entity</returns> 
        public static void LinenItemUpdateLockedFlag(int linenItemID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.LinenItemUpdateLockedFlag(linenItemID, flag);
        }

        /// <summary>
        /// Function will return linen item id from its code
        /// Created By  : Suvarna S.    Date : 14-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="itemCode">For filter</param>            
        /// <returns>decimal</returns>
        public static int GetLinenItemIDFromCode(string itemCode)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            int linenItemID = 0;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItem objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItem item)
                        {
                            return item.Abbreviation == itemCode;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    linenItemID = objLinenItemSingle.ID;
                }
            }

            return linenItemID;
        }

        /// <summary>
        /// Function gets data form EDM for linen item view to fill linen item list  
        /// Created By  : Suvarna S.    Date : 11-Nov-2011
        /// Modified By : Ravi K        Date : 08th Jan 2013
        /// Mod Reason  : Added Status to display the Data on the basis of the Selected Status
        ///               in the Linen Item Editor Screen
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.vwLinenItem> vwLinenItemSelect(byte linenItemStatus)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwLinenItem> objResult =
                objCon.objTenderCareSystemContainer.vwLinenItemSelect(linenItemStatus);
            return objResult.ToList<Entities.vwLinenItem>();
        }

        /// <summary>
        /// Function gets data form EDM for linen items which are not yet been contracted
        /// Created By  : Suvarna S.    Date : 22-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.vwLinenItem> GetLinenItemsNotContractedYet()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwLinenItem> objResult =
                objCon.objTenderCareSystemContainer.GetLinenItemsNotContractedYet();
            return objResult.ToList<Entities.vwLinenItem>();
        }

        /// <summary>
        /// Function gets data form EDM        
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// Modified By : Ravi k.       Date : 11th Nov 2013
        /// Mod Reason  : Added Optional Parameter for Status
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItem> LinenItemSelectForCustomerDivisionCategory(
            int customerID, int divisionID, int categoryID, int status)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItem> objResult =
                objCon.objTenderCareSystemContainer.LinenItemSelectForCustomerDivisionCategory(
                customerID, divisionID, categoryID,status);
            return objResult.ToList<Entities.LinenItem>();
        }

        /// <summary>
        /// Funcation fills linen item drop down box 
        /// for provided customer id, division id and linen item category id 
        /// Created By  : Suvarna S.    Date : 31-Jan-2012
        /// Modified By : Ravi K        Date : 11th Nov 2013
        /// Mod Reason  : Added Status filter to fill the Combo Box on the basis of the 
        ///               filter selected in the ACCI report form defaulting to Active status 
        ///               Items.
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param> 
        /// <param name="customerID">For filering records from database</param> 
        /// <param name="divisionID">For filering records from database</param>
        /// <param name="categoryID">For filering records from database</param>     
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillLinenItemComboboxForSelected(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val
            , int customerID, int divisionID, int categoryID, int status = 1)
        {
            //Added status filter by Ravi K on 11th Nov 2013 to populate the list on the basis of the 
            //Item status in ACCI Report.
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
           objLinenItem = LinenItemSelectForCustomerDivisionCategory(
                    customerID, divisionID, categoryID,status);
            
            DataTable dtLinenItem = new DataTable();
            dtLinenItem.Columns.Add("ID");
            dtLinenItem.Columns.Add("LinenItem");

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                var objLinenItemGroupBby = objLinenItem.GroupBy(
                    c => c.Name.Trim(), (key, group) => group.First()).ToArray();

                if (objLinenItemGroupBby != null)
                {
                    foreach (Entities.LinenItem value in objLinenItemGroupBby)
                    {
                        if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtLinenItem.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["LinenItem"] = value.Name;
                            dtLinenItem.Rows.Add(dtRow);
                        }
                    }
                }

                DataView dtView = dtLinenItem.DefaultView;
                dtView.Sort = "LinenItem";
                dtLinenItem = dtView.ToTable();
            }

            if (needFirstRecord)
            {
                DataRow row = dtLinenItem.NewRow();

                row["ID"] = 0;
                row["LinenItem"] = "<" + VC.ToString(val) + ">";

                dtLinenItem.Rows.InsertAt(row, 0);
            }

            if ((dtLinenItem != null) && (dtLinenItem.Rows.Count > 0))
            {
                cbox.DataSource = dtLinenItem;
                cbox.ValueMember = "ID";
                cbox.DisplayMember = "LinenItem";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets data form EDM for provided customer and divisions     
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns> 
        private static List<Entities.LinenItem> LinenItemSelectForCustomerCategoy(
            int customerID, string categoryIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.LinenItem> objResult =
                objCon.objTenderCareSystemContainer.LinenItemSelectForCustomerDivision(
                customerID, categoryIDs);

            return objResult.ToList<Entities.LinenItem>();
        }

        /// <summary>
        /// Function gets data from linen items for provided customer and divisions
        /// Created By  : Suvarna S.    Date : 01-March-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <param name="categoryIDs">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable LinenItemSelectForCustomerCategories(
            int customerID, string categoryIDs)
        {
            DataTable dtLinenItem = new DataTable();

            List<Entities.LinenItem> objLinenItem =
                new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelectForCustomerCategoy(
                customerID, categoryIDs);

            if (objLinenItem != null)
            {
                dtLinenItem = Classes.Common.ListToDataTable(objLinenItem);
            }

            return dtLinenItem;
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void LinenItemUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.LinenItemUnlockAllTransactions();
        }

        /// <summary>
        /// Function will return linen item id from its code
        /// Created By  : Suvarna S.    Date : 16-Nov-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="itemCode">For filter</param>            
        /// <returns>decimal</returns>
        public static int GetLinenItemStatusFromID(int itemID)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            int status = 0;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItem objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItem item)
                        {
                            return item.ID == itemID;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    status = objLinenItemSingle.Status;
                }
            }

            return status;
        }


        public static DataTable GetLinenItemInCustomerContractList(int customerId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLinenItemInCustomerContractList", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = customerId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

            }
            return dt;

        }

        public static string GetLinenItemCategoryFromLinenId(int linenItemId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLinenItemCategoryFromLinenId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@linenId", SqlDbType.VarChar).Value = linenItemId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0]["LinenItemCategory"].ToString();
                    }
                    else
                    {
                        return "";
                    }

                }

            }

        }


        public static decimal GetLinenItemACPWFromLinenId(int linenItemId)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLinenItemACPWFromLinenId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@linenId", SqlDbType.VarChar).Value = linenItemId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        return Convert.ToDecimal(dt.Rows[0]["AvgCleanPcWeight"].ToString());
                    }
                    else
                    {
                        return 0;
                    }

                }

            }

        }




        #endregion Functions

        #region Data Tracking

        /// <summary>
        /// Function gets data from linen item tracking table
        /// to check whether the initial scan is performed yet or not
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.LinenItemUpdateHistory> LinenItemDataTrackingSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemUpdateHistory> objResult =
                objCon.objTenderCareSystemContainer.LinenItemUpdateHistorySelect();
            return objResult.ToList<Entities.LinenItemUpdateHistory>();
        }

        /// <summary>
        /// Function insert data to linen item data tracking table
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By : Ravi K        Date : 06th Feb 2014
        /// Mod Reason  : Added Parameter for Tracked Item identity.
        /// </summary>        
        /// <returns>id of newly added record</returns> 
        public static int LinenItemDataTrackingInsert(
            Entities.LinenItemUpdateHistory objItemHistory)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.LinenItemUpdateHistoryInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.LinenItemUpdateHistoryInsert(
                  objItemHistory.LinenItemID
                , objItemHistory.Name, objItemHistory.Abbreviation
                , objItemHistory.LinenItemCategoryID
                , objItemHistory.CustomerDivisionID, objItemHistory.CustomerID
                , objItemHistory.Notes
                , objItemHistory.AvgCleanPcWeight, objItemHistory.AuditorWeight
                , objItemHistory.SampleSize
                , objItemHistory.BillingMethod, objItemHistory.AuditorPrices
                , objItemHistory.CostPerPoundInDollar
                , objItemHistory.UnitCostInDollar, objItemHistory.CreatedDate
                , objItemHistory.ModifiedDate, objItemHistory.UserID
                , objItemHistory.Status, objItemHistory.PercentVarianceTest,objItemHistory.IsTrackedItem);

            int id = Convert.ToInt32(objResult.FirstOrDefault().ID);

            return id;
        }

        /// <summary>
        /// Function gets data from linen item tracking view
        /// Created By  : Suvarna S.    Date : 27-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>        
        /// <returns>List entity</returns> 
        public static List<Entities.vwLinenItemUpdateHistory> vwLinenItemDataTrackingSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.vwLinenItemUpdateHistory> objResult =
                objCon.objTenderCareSystemContainer.vwLinenItemUpdateHistorySelect();
            return objResult.ToList<Entities.vwLinenItemUpdateHistory>();
        }

        /// <summary>
        /// Function gets data form LinenItemSelect for abbreviation of provided item id
        /// Created By  : Suvarna S.    Date : 10-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="itemID">For filter</param>            
        /// <returns>string</returns>
        public static string GetAbbreviation(int itemID)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            string abbreviation = string.Empty;

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItem objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItem item)
                        {
                            return item.ID == itemID;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    abbreviation = objLinenItemSingle.Abbreviation;
                }
            }

            return abbreviation;
        }

        /// <summary>
        /// Function gets data form LinenItemSelect for abbreviation of provided item id
        /// Created By  : Suvarna S.    Date : 10-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="itemID">For filter</param>            
        /// <returns>DateTime</returns>
        public static DateTime GetCreatedDate(int itemID)
        {
            List<Entities.LinenItem> objLinenItem = new List<Entities.LinenItem>();
            objLinenItem = LinenItemSelect();

            DateTime createdDate = new DateTime();

            if ((objLinenItem != null) && (objLinenItem.Count > 0))
            {
                Entities.LinenItem objLinenItemSingle = objLinenItem.Find(
                        delegate(Entities.LinenItem item)
                        {
                            return item.ID == itemID;
                        }
                        );

                if (objLinenItemSingle != null)
                {
                    if (objLinenItemSingle.CreatedDate != null)
                    {
                        createdDate = Convert.ToDateTime(objLinenItemSingle.CreatedDate);
                    }
                }
            }

            return createdDate;
        }

        #endregion Data Tracking

        #region KeyItemsEvaluator
        /// <summary>
        /// created By: Ravi K      Date: 03rd Jan 2014
        /// Remarks: Retrieves the KeyItemsEvaluator Report Data.
        /// </summary>
        /// <param name="dateTime1"></param>
        /// <param name="dateTime2"></param>
        /// <param name="customerID"></param>
        /// <param name="customerDivisionID"></param>
        /// <returns></returns>
        internal static List<Entities.RptKeyItemsEvaluator> 
            GetKeyItemsReportData(int customerID, int customerDivisionID,DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.RptKeyItemsEvaluator> objResult =
                objCon.objTenderCareSystemContainer.RptKeyItemsEvaluator(customerID, customerDivisionID, fromDate, toDate);

            return objResult.ToList<Entities.RptKeyItemsEvaluator>();            
        }
        #endregion KeyItemsEvaluator
    }
}