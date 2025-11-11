using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace ReportAutomationScheduler
{
    public class Customer
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.Customer> CustomerSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Customer> objResult =
                objCon.objTenderCareSystemContainer.CustomerSelect();

            return objResult.ToList<Entities.Customer>();
        }

        /// <summary>
        /// Function fills Customer combobox and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCustomerCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                DataTable dtCustomer = new DataTable();
                dtCustomer.Columns.Add("ID");
                dtCustomer.Columns.Add("DeliverToName");

                int i = 1;
                foreach (Entities.Customer value in objCustomer)
                {
                    if ((value.DeliverToName != null) &&
                        (value.DeliverToName.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtCustomer.NewRow();

                        dtRow["ID"] = value.ID;
                        dtRow["DeliverToName"] = value.DeliverToName;
                        dtCustomer.Rows.Add(dtRow);

                        i++;
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtCustomer.NewRow();

                    row["ID"] = 0;
                    row["DeliverToName"] = "<" + VC.ToString(val) + ">";

                    dtCustomer.Rows.InsertAt(row, 0);
                }

                if ((dtCustomer != null) && (dtCustomer.Rows.Count > 0))
                {
                    cbox.DataSource = dtCustomer;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "DeliverToName";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function fills Customer combobox and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 09-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCustomerComboboxWithUniversal(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                DataTable dtCustomer = new DataTable();
                dtCustomer.Columns.Add("ID");
                dtCustomer.Columns.Add("DeliverToName");

                int i = 1;
                foreach (Entities.Customer value in objCustomer)
                {
                    if ((value.DeliverToName != null) &&
                        (value.DeliverToName.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtCustomer.NewRow();

                        dtRow["ID"] = value.ID;
                        dtRow["DeliverToName"] = value.DeliverToName;
                        dtCustomer.Rows.Add(dtRow);

                        i++;
                    }
                }

                DataRow rowNew = dtCustomer.NewRow();

                rowNew["ID"] = -1;
                rowNew["DeliverToName"] = "<Universal>";

                dtCustomer.Rows.InsertAt(rowNew, 0);

                if (needFirstRecord)
                {
                    DataRow row = dtCustomer.NewRow();

                    row["ID"] = 0;
                    row["DeliverToName"] = "<" + VC.ToString(val) + ">";

                    dtCustomer.Rows.InsertAt(row, 0);
                }

                if ((dtCustomer != null) && (dtCustomer.Rows.Count > 0))
                {
                    cbox.DataSource = dtCustomer;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "DeliverToName";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function called from UI to get Customer Name providing Customer ID
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>string</returns>
        public static string GetCustomerName(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            string strCust = string.Empty;

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                Entities.Customer objCustomerSingle = objCustomer.Find(
                         delegate(Entities.Customer cst)
                         {
                             return cst.ID == customerID;
                         }
                         );

                if (objCustomerSingle != null)
                {
                    strCust = Convert.ToString(objCustomerSingle.DeliverToName);
                }
            }

            return strCust;
        }

        /// <summary>
        /// Function called from UI to get Customer Abbreviation providing Customer ID
        /// Created By  : Umesh W.    Date :
        /// Modified By : Umesh W.    Date : 05-May-2022
        /// </summary>Umesh W.
        /// <param name="customerID">For filter</param>
        /// <returns>string</returns>
        public static string GetCustomerAbbreviation(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            string strCust = string.Empty;

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                Entities.Customer objCustomerSingle = objCustomer.Find(
                         delegate(Entities.Customer cst)
                         {
                             return cst.ID == customerID;
                         }
                         );

                if (objCustomerSingle != null)
                {
                    strCust = Convert.ToString(objCustomerSingle.Abbreviation);
                }
            }

            return strCust;
        }




        /// <summary>
        /// Get pickup number of deliveries for customer provided
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>int</returns>
        public static int GetPickupNumberOfDeliveries(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            int id = 0;

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                Entities.Customer objCustomerSingle = objCustomer.Find(
                       delegate(Entities.Customer cst)
                       {
                           return cst.ID == customerID;
                       }
                       );

                if (objCustomerSingle != null)
                {
                    id = Convert.ToInt32(objCustomerSingle.NoOfPickupDeliveries);
                }
            }

            return id;
        }

        /// <summary>
        /// Get Linen sorted yes / no for customer provided
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <returns>bool</returns>
        public static bool GetLinenSorted(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            bool linenSorted = false;

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                Entities.Customer objCustomerSingle = objCustomer.Find(
                        delegate(Entities.Customer cst)
                        {
                            return cst.ID == customerID;
                        }
                        );

                if (objCustomerSingle != null)
                {
                    // Field needs to be added to database
                    //linenSorted = Convert.ToBoolean(objCustomerSingle.LinenSorted);                
                }
            }

            return linenSorted;
        }

        /// <summary>
        /// Funcation fills color drop down box        
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillStateComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                var objCustomerGroupBy = objCustomer.GroupBy(
                    c => c.State.Trim(), (key, group) => group.First()).ToArray();

                if (objCustomerGroupBy != null)
                {
                    DataTable dtCustomer = new DataTable();
                    dtCustomer.Columns.Add("ID");
                    dtCustomer.Columns.Add("State");

                    int i = 2;
                    foreach (Entities.Customer value in objCustomerGroupBy)
                    {
                        if ((value.State != null) && (value.State.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCustomer.NewRow();

                            dtRow["ID"] = i;
                            dtRow["State"] = value.State;
                            dtCustomer.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    if (needFirstRecord)
                    {
                        DataRow row = dtCustomer.NewRow();

                        row["ID"] = 1;
                        row["State"] = "<" + VC.ToString(val) + ">";

                        dtCustomer.Rows.InsertAt(row, 0);
                    }

                    if ((dtCustomer != null) && (dtCustomer.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCustomer;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "State";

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
        /// Funcation fills color drop down box        
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillState1ComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                var objCustomerGroupBy = objCustomer.GroupBy(
                    c => c.State1.Trim(), (key, group) => group.First()).ToArray();

                if (objCustomerGroupBy != null)
                {
                    DataTable dtCustomer = new DataTable();
                    dtCustomer.Columns.Add("ID");
                    dtCustomer.Columns.Add("State");

                    int i = 2;
                    foreach (Entities.Customer value in objCustomerGroupBy)
                    {
                        if ((value.State1 != null) && (value.State1.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCustomer.NewRow();

                            dtRow["ID"] = i;
                            dtRow["State"] = value.State1;
                            dtCustomer.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    if (needFirstRecord)
                    {
                        DataRow row = dtCustomer.NewRow();
                        row["ID"] = 1;
                        row["State"] = "<" + VC.ToString(val) + ">";
                        dtCustomer.Rows.InsertAt(row, 0);
                    }

                    if ((dtCustomer != null) && (dtCustomer.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCustomer;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "State";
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
        /// Function gets data form EDM for customer wise division
        /// Created By  : Suvarna S.    Date : 17-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>  
        /// <param name="customerId">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerwiseDivision> CustomerwiseDivisionSelect(int customerId)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CustomerwiseDivision> objResult =
                objCon.objTenderCareSystemContainer.CustomerwiseDivisionSelect(customerId);
            return objResult.ToList<Entities.CustomerwiseDivision>();
        }

        /// <summary>
        /// Function fills division combobox for selected customer and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 19-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <param name="customerID">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDivisionComboboxForSelectedCustomer(
            CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val, int customerID)
        {
            List<Entities.CustomerwiseDivision> objCustomerwiseDivision =
                new List<Entities.CustomerwiseDivision>();
            objCustomerwiseDivision = CustomerwiseDivisionSelectForSelected(customerID);

            if ((objCustomerwiseDivision != null) && (objCustomerwiseDivision.Count > 0))
            {
                DataTable dtDivisions = new DataTable();
                dtDivisions.Columns.Add("ID");
                dtDivisions.Columns.Add("Division");

                foreach (Entities.CustomerwiseDivision item in objCustomerwiseDivision)
                {
                    if (item.CustomerDivisionID != 0) // Check if CustomerDivisionID is not equal to 0 (assuming 0 is considered as empty)
                    {
                        DataRow dtRow = dtDivisions.NewRow();

                        dtRow["ID"] = item.CustomerDivisionID;
                        dtRow["Division"] = CustomerDivision.GetCustomerDivision(item.CustomerDivisionID);

                        dtDivisions.Rows.Add(dtRow);
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtDivisions.NewRow();

                    row["ID"] = 0;
                    row["Division"] = "<" + VC.ToString(val) + ">";

                    dtDivisions.Rows.InsertAt(row, 0);
                }

                if ((dtDivisions != null) && (dtDivisions.Rows.Count > 0))
                {
                    cbox.DataSource = dtDivisions;
                    cbox.DisplayMember = "Division";
                    cbox.ValueMember = "ID";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }
            else
            {
                DataTable dtDivisions = new DataTable();
                dtDivisions.Columns.Add("ID");
                dtDivisions.Columns.Add("Division");

                DataRow row = dtDivisions.NewRow();

                row["ID"] = 0;
                row["Division"] = "<" + VC.ToString(val) + ">";

                dtDivisions.Rows.InsertAt(row, 0);

                if ((dtDivisions != null) && (dtDivisions.Rows.Count > 0))
                {
                    cbox.DataSource = dtDivisions;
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
        /// Function gets data form EDM for customer wise division for selected customer and division
        /// Created By  : Suvarna S.    Date : 21-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <param name="customerID">for filter</param>
        /// <param name="divisionID">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerwiseDivision> CustomerwiseDivisionBulkCostSelect(int customerID
            , int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerwiseDivision> objResult =
                objCon.objTenderCareSystemContainer.CustomerwiseDivisionBulkCostSelect(customerID, divisionID);

            return objResult.ToList<Entities.CustomerwiseDivision>();
        }

        /// <summary>
        /// Function gets data form CustomerwiseDivisionBulkCostSelect
        /// Checks for null and returns bulk cost
        /// Created By  : Suvarna S.    Date : 21-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="customerID">for filter</param>
        /// <param name="divisionID">for filter</param>
        /// <returns>decimal</returns>
        public static decimal GetBulkCost(int customerID, int divisionID)
        {
            List<Entities.CustomerwiseDivision> objCustomerwiseDivision
                = new List<Entities.CustomerwiseDivision>();
            objCustomerwiseDivision = CustomerwiseDivisionBulkCostSelect(customerID, divisionID);

            decimal bulkCost = 0;

            if ((objCustomerwiseDivision != null) && (objCustomerwiseDivision.Count > 0))
            {
                Entities.CustomerwiseDivision objCustomerSingle = objCustomerwiseDivision.Find(
                        delegate(Entities.CustomerwiseDivision cst)
                        {
                            return cst.CustomerID == customerID
                                && cst.CustomerDivisionID == divisionID;
                        }
                        );

                if (objCustomerSingle != null)
                {
                    bulkCost = objCustomerSingle.BulkCost;
                }
            }

            return bulkCost;
        }

        /// <summary>
        /// Function gets data form EDM for customer wise division for selected only
        /// Created By  : Suvarna S.    Date : 25-Mar-2011
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary> 
        /// <param name="customerId">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerwiseDivision> CustomerwiseDivisionSelectForSelected(int customerId)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerwiseDivision> objResult
                = objCon.objTenderCareSystemContainer.CustomerwiseDivisionSelectForSelected(customerId);

            return objResult.ToList<Entities.CustomerwiseDivision>();
        }

        /// <summary>
        /// Function will check whether the needs reasonability test or not
        /// Created By  : Suvarna S.    Date : 18-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>bool</returns>
        public static bool DoesRequireReasonabilityTest(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ReasonabilityTestSelect> objResult
                = objCon.objTenderCareSystemContainer.GetReasonabilityTest(customerID);

            bool reasonabilityTest = false;

            if (objResult != null)
            {
                reasonabilityTest = VC.ToBoolean(objResult.FirstOrDefault().ReasonabilityTest);
            }

            return reasonabilityTest;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="equipmentID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.CustomerRefDoc> CustomerRefDocSelect(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerRefDoc> objResult =
                objCon.objTenderCareSystemContainer.CustomerRefDocsSelect(customerID);

            return objResult.ToList<Entities.CustomerRefDoc>();
        }

        /// <summary>
        /// Function gets ref docs for customer and converts the list to datatable
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="equipmentID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetRefDocs(int customerID)
        {
            DataTable dtRefDocs = new DataTable();

            List<Entities.CustomerRefDoc> objCustomerRefDoc = new List<Entities.CustomerRefDoc>();
            objCustomerRefDoc = CustomerRefDocSelect(customerID);

            if (objCustomerRefDoc != null)
            {
                dtRefDocs = Common.ListToDataTable(objCustomerRefDoc);
            }

            return dtRefDocs;
        }

        /// <summary>
        /// Function will delete ref docs for provided customer id
        /// Created By  : Suvarna S.    Date : 5-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="equipmentID">For filter</param>
        public static void CustomerRefDocDelete(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerRefDocsDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.CustomerRefDocsDelete(customerID);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.Customer> CustomerSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Customer> objResult =
                objCon.objTenderCareSystemContainer.CustomerSelectSingleID(id);

            return objResult.ToList<Entities.Customer>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="customerID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void CustomerUpdateLockedFlag(int customerID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerUpdateLockedFlag(customerID, flag);
        }

        /// <summary>
        /// Function returns datatable with customer id and name.
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable SelectCustomerIDName()
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelect();

            DataTable dtCustomer = new DataTable();
            dtCustomer.Columns.Add("CustomerID");
            dtCustomer.Columns.Add("DeliverToName");

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                int i = 1;
                foreach (Entities.Customer value in objCustomer)
                {
                    if ((value.DeliverToName != null) &&
                        (value.DeliverToName.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtCustomer.NewRow();

                        dtRow["CustomerID"] = value.ID;
                        dtRow["DeliverToName"] = value.DeliverToName;
                        dtCustomer.Rows.Add(dtRow);

                        i++;
                    }
                }
            }

            return dtCustomer;
        }

        /// <summary>
        /// Function returns cart preferred colors array
        /// Created By  : Suvarna S.    Date : 13-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>string[]</returns>
        public static string[] GetCartColorsForCustomer(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelectSingleID(customerID);

            string[] cartColors = new string[5];

            if ((objCustomer != null) && (objCustomer.Count > 0))
            {
                if (!string.IsNullOrEmpty(objCustomer[0].PreferredCartColor1))
                {
                    cartColors[0] = objCustomer[0].PreferredCartColor1;
                }

                if (!string.IsNullOrEmpty(objCustomer[0].PreferredCartColor2))
                {
                    cartColors[1] = objCustomer[0].PreferredCartColor2;
                }

                if (!string.IsNullOrEmpty(objCustomer[0].PreferredCartColor3))
                {
                    cartColors[2] = objCustomer[0].PreferredCartColor3;
                }

                if (!string.IsNullOrEmpty(objCustomer[0].PreferredCartColor4))
                {
                    cartColors[3] = objCustomer[0].PreferredCartColor4;
                }

                if (!string.IsNullOrEmpty(objCustomer[0].PreferredCartColor5))
                {
                    cartColors[4] = objCustomer[0].PreferredCartColor5;
                }
            }
            else
            {
                cartColors[0] = string.Empty;
                cartColors[1] = string.Empty;
                cartColors[2] = string.Empty;
                cartColors[3] = string.Empty;
                cartColors[4] = string.Empty;
            }

            return cartColors;
        }

        /// <summary>
        /// Function returns SuppressAllWtInfoOnDMReprort value from database
        /// Created By  : Suvarna S.    Date : 19-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>bool</returns>
        public static bool doesSuppressAllWtInfoOnDMReprort(int customerID)
        {
            List<Entities.Customer> objCustomer = new List<Entities.Customer>();
            objCustomer = CustomerSelectSingleID(customerID);

            bool doesSuppressAllWtInfoOnDMReprort = false;

            if (objCustomer != null)
            {
                doesSuppressAllWtInfoOnDMReprort = objCustomer[0].SuppressAllWtInfoOnDMReprort;
            }

            return doesSuppressAllWtInfoOnDMReprort;
        }

        /// <summary>
        /// Function returns cart email id array
        /// Created By  : Suvarna S.    Date :04-October-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>string[]</returns>
        public static string GetEmailIDsForCustomer(int customerID)
        {
            List<Entities.CustomerwiseDivision> objCustomer =
                new List<Entities.CustomerwiseDivision>();
            objCustomer = CustomerwiseDivisionSelectForSelected(customerID);

            string[] emailIDs = new string[9];
            string emails = string.Empty;

            if (objCustomer != null)
            {
                foreach (Entities.CustomerwiseDivision custDiv in objCustomer)
                {
                    emailIDs[0] = custDiv.EmailID1;
                    emailIDs[1] = custDiv.EmailID2;
                    emailIDs[2] = custDiv.EmailID3;

                    if (!string.IsNullOrEmpty(emailIDs[0]))
                    {
                        emails = emailIDs[0];
                    }

                    if ((!string.IsNullOrEmpty(emailIDs[0]))
                        && (!string.IsNullOrEmpty(emailIDs[1])))
                    {
                        emails = emailIDs[0] + "," + emailIDs[1];
                    }

                    if ((!string.IsNullOrEmpty(emailIDs[0]))
                        && (!string.IsNullOrEmpty(emailIDs[1]))
                        && (!string.IsNullOrEmpty(emailIDs[2])))
                    {
                        emails = emailIDs[0] + "," + emailIDs[1] + "," + emailIDs[2];
                    }
                }
            }

            return emails;
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 28-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void CustomerUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CustomerUnlockAllTransactions();
        }

        /// <summary>
        /// Function inserts division wise email ids in database
        /// Created By  : Suvarna S.    Date : 05-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <param name="emailID">For filter</param>
        public static void CustomerEmailInsert(int customerID, int divisionID, string emailID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CustomerEmailInsert_Result> objResult;
            objResult = objCon.objTenderCareSystemContainer.CustomerEmailInsert(customerID
                , divisionID, emailID, TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now);
        }

        /// <summary>
        /// Function delete email ids for provided customer and division
        /// Created By  : Suvarna S.    Date : 05-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        public static void CustomerEmailDelete(int customerID, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerEmailDelete(customerID, divisionID);
        }

        /// <summary>
        /// Function gets data form EDM for customer emails
        /// Created By  : Suvarna S.    Date : 05-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="customerID">For filter</param>
        /// <param name="divisionID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerEmail> CustomerEmailSelect(int customerID, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerEmail> objResult =
                objCon.objTenderCareSystemContainer.CustomerEmailSelect(customerID, divisionID);

            return objResult.ToList<Entities.CustomerEmail>();
        }

        /// <summary>
        /// Function gets data form EDM for customer emails
        /// Created By  : Suvarna S.    Date : 05-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>  
        /// <param name="customerID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CustomerEmail> CustomerEmailSelectForCustomer(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerEmail> objResult =
                objCon.objTenderCareSystemContainer.CustomerEmailSelectForCustomer(customerID);

            return objResult.ToList<Entities.CustomerEmail>();
        }

        /// <summary>
        /// Function returns cart email id array
        /// Created By  : Suvarna S.    Date :05-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>string</returns>
        public static string GetEmailIDs(int customerID)
        {
            List<Entities.CustomerEmail> objCustomer =
                new List<Entities.CustomerEmail>();
            objCustomer = CustomerEmailSelectForCustomer(customerID);

            string emails = string.Empty;

            if (objCustomer != null)
            {
                DataTable dtEmails = new DataTable();
                dtEmails = Common.ListToDataTable(objCustomer);

                if ((dtEmails != null) && (dtEmails.Rows.Count > 0))
                {
                    string[] emailIDs = new string[dtEmails.Rows.Count];

                    int i = 0;

                    foreach (Entities.CustomerEmail custDiv in objCustomer)
                    {
                        emailIDs[i] = custDiv.EmailID;

                        if (string.IsNullOrEmpty(emails))
                        {
                            emails = custDiv.EmailID;
                        }
                        else
                        {
                            emails = emails + "," + custDiv.EmailID;
                        }

                        i++;
                    }
                }
            }

            return emails;
        }

        /// <summary>
        /// Function returns customer email id datatable
        /// Created By  : Suvarna S.    Date :13-January-2012
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns>DataTable</returns>
        public static DataTable GetEmailIDsInDatatable(int customerID)
        {
            List<Entities.CustomerEmail> objCustomer =
                new List<Entities.CustomerEmail>();
            objCustomer = CustomerEmailSelectForCustomer(customerID);

            DataTable dtEmails = new DataTable();

            if (objCustomer != null)
            {
                dtEmails = Common.ListToDataTable(objCustomer);
            }

            return dtEmails;
        }

        /// <summary>
        /// Created By: Ravi     Date:15th Mar 2013
        /// Remarks: Picks up the list of the Selected Customers
        /// </summary>
        /// <param name="CustomerStatus"></param>
        /// <returns></returns>
        public static List<Entities.Customer> CustomerListSelect(byte CustomerStatus)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Customer> objResult =
                objCon.objTenderCareSystemContainer.CustomerListSelect(Convert.ToByte(CustomerStatus));
            //objCon.objTenderCareSystemContainer.CustomerSelect();

            return objResult.ToList<Entities.Customer>();
        }

        /// <summary>
        /// Created By: Ravi K      Date: 15th March 2013
        /// Remarks: Fetches report Emailing Status for All Customers
        /// </summary>
        /// <returns></returns>
        public static DataTable SelectSingleCustomer(int CustomerID)
        {
            List<Entities.SelectSingleCustomersReports_Result> objCustomer =
                new List<Entities.SelectSingleCustomersReports_Result>();
            objCustomer = SelectSingleCustomersReports(CustomerID);

            DataTable dtReports = new DataTable();

            if (objCustomer != null)
            {
                dtReports = Common.ListToDataTable(objCustomer);
            }

            return dtReports;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 15th March 2013
        /// Remarks: Fetches report Emailing Status for All Customers
        /// Modified By: Ravi K     Date: 20th Mar 2013
        /// Remarks: Added parameter for reports.
        /// <returns></returns>
        /// </summary>
        /// <param name="CustomerID"></param>
        /// <returns></returns>
        public static List<Entities.SelectSingleCustomersReports_Result> SelectSingleCustomersReports(int CustomerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectSingleCustomersReports_Result> objResult =
                objCon.objTenderCareSystemContainer.SelectSingleCustomersReports(CustomerID);
            //objCon.objTenderCareSystemContainer.CustomerSelect();

            return objResult.ToList<Entities.SelectSingleCustomersReports_Result>();

        }




        /// <summary>
        /// Created By: Ravi K      Date: 15th March 2013
        /// Remarks: Fetches report Emailing Status for All Customers
        /// Modified By: Ravi K     Date: 20th Mar 2013
        /// Remarks: Added parameter for reports.
        /// </summary>
        /// <param name="CustomerID"></param>
        /// <param name="EmailReport"></param>
        /// <param name="ReportID"></param>
        public static void UpdateCustomerEmailReportStatus(int CustomerID, bool EmailReport, int ReportID)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.UpdateReportEmailToCustomer(ReportID, CustomerID, EmailReport);
        }

        //Commented By Ravi K on 09th Apr 2013 as this is the Old function that was called with only 2 parameters
        #region "Commented"
        ///// <summary>
        ///// Created By: Ravi K      Date: 20th March 2013
        ///// Remarks: Fetches report Emailing Status for Single Report for the selected Customer
        ///// </summary>
        ///// <param name="customerID"></param>
        ///// <param name="reportName"></param>
        ///// <returns></returns>
        //public static DataTable SelectSingleCustomerByReportName(int customerID, string reportName)
        //{
        //    List<Entities.SelectSingleCustomersByReportName_Result> objCustomer =
        //         new List<Entities.SelectSingleCustomersByReportName_Result>();
        //    objCustomer = SelectSingleCustomersByReportName(customerID, reportName);

        //    DataTable dtReports = new DataTable();

        //    if (objCustomer != null)
        //    {
        //        dtReports = Classes.Common.ListToDataTable(objCustomer);
        //    }

        //    return dtReports;
        //}

        /// <summary>
        /// Created By: Ravi K      Date: 20th March 2013
        /// Remarks: Fetches report Emailing Status for Single Report for the selected Customer
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="reportName"></param>
        /// <returns></returns>
        //private static List<Entities.SelectSingleCustomersByReportName_Result> SelectSingleCustomersByReportName(int customerID, string reportName)
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.SelectSingleCustomersByReportName_Result> objResult =
        //        objCon.objTenderCareSystemContainer.SelectSingleCustomersByReportName(customerID, reportName);


        //    return objResult.ToList<Entities.SelectSingleCustomersByReportName_Result>();
        //}
        #endregion

        /// <summary>
        /// Created By: Ravi K      Date: 09th Apr 2013
        /// Remarks: Fetches report Emailing Status for Single Report for the selected Customer
        ///          on the basis of CustomerID, ReportName, DivisionID
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="reportName"></param>
        /// <param name="divisionId"></param>
        /// <returns></returns>
        public static DataTable SelectSingleCustomerToEmailByReportName(int customerID, string reportName, int divisionId)
        {
            List<Entities.SelectSingleCustomersToEmailByReportName_Result> objCustomer =
                 new List<Entities.SelectSingleCustomersToEmailByReportName_Result>();
            objCustomer = SelectSingleCustomerToEmailByReportNameAndDivision(customerID, reportName, divisionId);

            DataTable dtReports = new DataTable();

            if (objCustomer != null)
            {
                dtReports = Common.ListToDataTable(objCustomer);
            }

            return dtReports;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 09th Apr 2013
        /// Remarks: Fetches report Emailing Status for Single Report for the selected Customer
        ///          on the basis of CustomerID, ReportName, DivisionID
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="reportName"></param>
        /// <returns></returns>
        private static List<Entities.SelectSingleCustomersToEmailByReportName_Result>
            SelectSingleCustomerToEmailByReportNameAndDivision(int customerID, string reportName, int divisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectSingleCustomersToEmailByReportName_Result> objResult =
                objCon.objTenderCareSystemContainer.SelectSingleCustomersToEmailByReportName(customerID, reportName, divisionID);


            return objResult.ToList<Entities.SelectSingleCustomersToEmailByReportName_Result>();
        }

        /// <summary>
        /// Written by: Ravi K      Date: 19th Nov 2013
        /// Remarks: fills the ComboBox Packing Type with the
        ///          enumerators designated for the Packing Type.
        /// </summary>
        /// <param name="cbox"></param>
        /// <param name="needFirstRecord"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public static CustomControls.CustomComboBox FillPackingTypeList(
            CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val, Type pkgTyp)
        {
            DataTable dtPacking = new DataTable();

            if (pkgTyp.Name == "PackingTypeEnum")
            {
                List<TenderCareSystem.Enums.PackingTypeEnum> objPackingType =
                    new List<TenderCareSystem.Enums.PackingTypeEnum>();

                if ((objPackingType != null) && (objPackingType.Count >= 0))
                {

                    dtPacking.Columns.Add("ID");
                    dtPacking.Columns.Add("Packing");
                    try
                    {
                        Array packingEnum = Enum.GetValues(typeof(TenderCareSystem.Enums.PackingTypeEnum));
                        foreach (int enumValue in packingEnum)
                        {
                            DataRow dtRow = dtPacking.NewRow();
                            dtRow["ID"] = enumValue;
                            dtRow["Packing"] = Enum.GetName(typeof(TenderCareSystem.Enums.PackingTypeEnum),
                                enumValue);
                            dtPacking.Rows.Add(dtRow);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                        //Common.DisplayError(ex);
                    }


                    if (needFirstRecord)
                    {
                        DataRow row = dtPacking.NewRow();

                        row["ID"] = 0;
                        row["Packing"] = "<" + VC.ToString(val) + ">";

                        dtPacking.Rows.InsertAt(row, 0);
                    }

                    if ((dtPacking != null) && (dtPacking.Rows.Count > 0))
                    {
                        cbox.DataSource = dtPacking;
                        cbox.DisplayMember = "Packing";
                        cbox.ValueMember = "ID";

                        if (cbox.Items.Count > 0)
                        {
                            cbox.SelectedIndex = 0;
                        }
                    }

                }
            }
            else if (pkgTyp.Name == "CustomerSelectionCallEnum")
            {
                List<TenderCareSystem.Enums.CustomerSelectionCallEnum> objPackingType =
                   new List<TenderCareSystem.Enums.CustomerSelectionCallEnum>();

                if ((objPackingType != null) && (objPackingType.Count >= 0))
                {

                    dtPacking.Columns.Add("ID");
                    dtPacking.Columns.Add("FunctionalLocation");
                    try
                    {
                        Array packingEnum = Enum.GetValues(typeof(TenderCareSystem.Enums.CustomerSelectionCallEnum));
                        foreach (int enumValue in packingEnum)
                        {
                            DataRow dtRow = dtPacking.NewRow();
                            dtRow["ID"] = enumValue;
                            dtRow["FunctionalLocation"] = Enum.GetName(typeof(TenderCareSystem.Enums.CustomerSelectionCallEnum),
                                enumValue);
                            dtPacking.Rows.Add(dtRow);
                        }
                    }
                    catch (Exception ex)
                    {
                        ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                        //Common.DisplayError(ex);
                    }


                    if (needFirstRecord)
                    {
                        DataRow row = dtPacking.NewRow();

                        row["ID"] = 0;
                        row["FunctionalLocation"] = "<" + VC.ToString(val) + ">";

                        dtPacking.Rows.InsertAt(row, 0);
                    }

                    if ((dtPacking != null) && (dtPacking.Rows.Count > 0))
                    {
                        cbox.DataSource = dtPacking;
                        cbox.DisplayMember = "FunctionalLocation";
                        cbox.ValueMember = "ID";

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
        /// Added by: Ravi K        Date: 21st May 2014
        /// Remarks: fill the TRacking numbers in the ComboBox for Tracking Numbers
        /// </summary>
        /// <param name="customComboBox"></param>
        /// <param name="p"></param>
        /// <param name="selectAllEnum"></param>
        public static CustomControls.CustomComboBox FillTrackingNumbers(CustomControls.CustomComboBox cBox,
            bool needFirstRecord, SelectAllEnum val, TenderCareSystem.BO.LinenItemBO boLinenItem)
        {
            List<Entities.SelectTrackedItemNumbers> objSelectedTrackingNumbers = new List<Entities.SelectTrackedItemNumbers>();
            objSelectedTrackingNumbers = SelectedTrackingNumbers(boLinenItem);

            if ((objSelectedTrackingNumbers != null) && (objSelectedTrackingNumbers.Count > 0))
            {
                DataTable dtTrackingNumber = new DataTable();
                dtTrackingNumber.Columns.Add("ID");
                dtTrackingNumber.Columns.Add("TrackingItemID");

                int i = 1;
                foreach (Entities.SelectTrackedItemNumbers value in objSelectedTrackingNumbers)
                {
                    if ((value.TrackingItemId != null) &&
                        (value.TrackingItemId.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtTrackingNumber.NewRow();

                        dtRow["ID"] = value.TrackingID;
                        dtRow["TrackingItemId"] = value.TrackingItemId;
                        dtTrackingNumber.Rows.Add(dtRow);

                        i++;
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtTrackingNumber.NewRow();

                    row["ID"] = 0;
                    row["TrackingItemId"] = "<" + VC.ToString(val) + ">";

                    dtTrackingNumber.Rows.InsertAt(row, 0);
                }

                if ((dtTrackingNumber != null) && (dtTrackingNumber.Rows.Count > 0))
                {
                    cBox.DataSource = dtTrackingNumber;
                    cBox.ValueMember = "ID";
                    cBox.DisplayMember = "TrackingItemId";

                    if (cBox.Items.Count > 0)
                    {
                        cBox.SelectedIndex = 0;
                    }
                }
            }

            return cBox;
        }

        /// <summary>
        /// Added by:   Ravi K      Date: 21st May 2014
        /// Remarks: Connects to the Datebase to fetch the Tracking
        ///          Numbers List.
        /// </summary>
        /// <returns></returns>
        public static List<Entities.SelectTrackedItemNumbers> SelectedTrackingNumbers(TenderCareSystem.BO.LinenItemBO boLinenItem)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectTrackedItemNumbers> objResult =
                objCon.objTenderCareSystemContainer.SelectTrackedItemNumbers(boLinenItem.boCustomer.customerID,
                boLinenItem.boCustomer.boDivision.divisionID, boLinenItem.linenItemID, boLinenItem.linenCategoryID,
                boLinenItem.scannedItemTrackID);

            return objResult.ToList<Entities.SelectTrackedItemNumbers>();
        }

        public static DataTable GetReportExecutionTime(string reportName)
        {
            DataTable dt = new DataTable();

            try
            {
                string ScheduledTime = string.Empty;
                ConnectionString objCon = new ConnectionString();
                var objResult = objCon.objTenderCareSystemContainer.LookupAutomationReportScheuleTime(reportName);

                List<Entities.LookupAutomationReportScheuleTime_Result> list = new List<Entities.LookupAutomationReportScheuleTime_Result>();

                if ((objResult != null))
                {
                    list = objResult.ToList<Entities.LookupAutomationReportScheuleTime_Result>();
                    dt = Common.ListToDataTable(list);                    
                }

                //ScheduledTime = objResult.ToString();
                //return ScheduledTime;
                return dt;
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                //var message = ex.Message;
                //Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return dt;
            }
        }
        public static void InsertReportAutomationLog(string ReportName)
        {
            ConnectionString objCon = new ConnectionString();

            var resultObj = objCon.objTenderCareSystemContainer.ReportAutomationLogInsert(ReportName);

        }

        #endregion Functions
    }

}
