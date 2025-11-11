using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using TenderCareSystem.Classes;
using Entities;
using TenderCareSystem.Enums;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace TenderCareSystem.BL
{
    public static class Manifest
    {
        #region Functions

        /// <summary>
        /// Function gets max manifest number from EDM
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date :ju9aaa1q
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max manifest number</returns>  
        /// </summary>k
        public static string GetNextManifestNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.GetMaxManifestNumber_Result> objResult =
                objCon.objTenderCareSystemContainer.GetMaxManifestNumber();

            int manifestNumber = Convert.ToInt32(objResult.FirstOrDefault().MaxManifestNumber);

            manifestNumber = manifestNumber + 1;

            string manifestNumberNew = "DM-" + manifestNumber.ToString();

            return manifestNumberNew;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="manifestNumber">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.Manifest> ManifestSelectWithCondition(
            string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Manifest> objResult =
                objCon.objTenderCareSystemContainer.ManifestSelectWithCondition(
                manifestNumber);

            return objResult.ToList<Entities.Manifest>();
        }

        /// <summary>
        /// Function checks for manifest id exists
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="manifestNumber">for filter</param>
        /// <returns>bool</returns>
        public static bool CheckManifestNumberExists(string manifestNumber)
        {
            List<Entities.Manifest> objManifest = new List<Entities.Manifest>();
            objManifest = ManifestSelectWithCondition(manifestNumber);

            bool doesExists = false;

            if ((objManifest != null) && (objManifest.Count > 0))
            {
                Entities.Manifest objManifestSingle = objManifest.Find(
                             delegate(Entities.Manifest m)
                             {
                                 return m.ManifestNumber == manifestNumber;
                             }
                             );

                if (objManifest != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Function Inserts recored in Manifest
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objManifest">To insert into database</param>       
        /// <returns>Last inserted manifest ID</returns>  
        /// </summary>
        public static string ManifestInsert(Entities.Manifest objManifest)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<ManifestInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.ManifestInsert(objManifest.ManifestNumber
                ,objManifest.TruckNumber, objManifest.DateTime, objManifest.AmPm, objManifest.CustomerID
                , objManifest.WeighMasterID, objManifest.DriverID
                , objManifest.DeliveryMethod, objManifest.CartsPickedup, objManifest.Notes
                , objManifest.DateTimeCreated, objManifest.DateCreated
                , objManifest.HrsCreated, objManifest.MinsCreated, objManifest.AmPmCreated);

            objManifest.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Manifest, VC.ToString(objManifest.ID), ""
                , "Manifest Number - " + objManifest.ManifestNumber
                , "Datetime - " + objManifest.DateTime + " " + objManifest.AmPm
                , "Customer - " + objManifest.CustomerID
                , "Weighmaster - " + objManifest.WeighMasterID
                , "Driver - " + objManifest.DriverID
                , "Delivery Method - " + objManifest.DeliveryMethod
                , "Carts Picked Up - " + objManifest.CartsPickedup
                , "Notes " + objManifest.Notes
                , string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToString(objManifest.ManifestNumber);
        }

        /// <summary>
        /// Function Inserts recored in Manifest details
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objManifestDetail">To insert into database</param>       
        /// <returns>Last inserted manifest details ID</returns>  
        /// </summary>
        public static int ManifestDetailInsert(Entities.ManifestDetail objManifestDetail)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<ManifestDetailInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.ManifestDetailInsert(
                objManifestDetail.ManifestNumber, objManifestDetail.CustomerDivisionID
                , objManifestDetail.HumanReadableCartID, objManifestDetail.GrossWeight
                , objManifestDetail.TareWeight, objManifestDetail.NetWeight
                , objManifestDetail.Items, objManifestDetail.Count
                , objManifestDetail.OutgoingCleanNumber);

            objManifestDetail.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.ManifestDetail
                , VC.ToString(objManifestDetail.ID), ""
                , "Manifest Number - " + objManifestDetail.ManifestNumber
                , "Division - " + objManifestDetail.CustomerDivisionID
                , "CartID - " + objManifestDetail.HumanReadableCartID
                , "Gross Weight - " + objManifestDetail.GrossWeight
                , "Tare Weight - " + objManifestDetail.TareWeight
                , "Net Weight - " + objManifestDetail.NetWeight
                , "Items - " + objManifestDetail.Items
                , "Count - " + objManifestDetail.Count
                , "Outgoing Clean Number - " + objManifestDetail.OutgoingCleanNumber
                , string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objManifestDetail.ID);
        }

        /// <summary>
        /// Function updates manifest flag in oc table
        /// Created By  : Suvarna S.    Date : 17-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outgoingCleanNumber">For searching the apppropriate record</param> 
        /// <returns>Last update oc id</returns>  
        /// </summary>
        public static int OutgoingCleanManifestFlagUpdate(
            string outgoingCleanNumber, bool manifestedFlag)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<OutgoingCleanManifestFlagUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.OutgoingCleanManifestFlagUpdate(
                outgoingCleanNumber, manifestedFlag);

            int ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(ID);
        }

        /// <summary>
        /// Function gets data form EDM for manifest
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.Manifest> ManifestSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Manifest> objResult =
                objCon.objTenderCareSystemContainer.ManifestSelect();

            return objResult.ToList<Entities.Manifest>();
        }

        /// <summary>
        /// Function gets data form EDM for manifest details
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.ManifestDetail> ManifestDetailSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestDetail> objResult =
                objCon.objTenderCareSystemContainer.ManifestDetailSelect();

            return objResult.ToList<Entities.ManifestDetail>();
        }

        /// <summary>
        /// Function gets data form EDM for manifest view
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.ManifestView> ManifestViewSelect(DateTime dtFromDate, DateTime dtToDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestView> objResult =
                objCon.objTenderCareSystemContainer.ManifestViewSelect(dtFromDate, dtToDate);

            return objResult.ToList<Entities.ManifestView>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="manifestNumber">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.ManifestDetailView> ManifestDetailSelectWithCondition(
            string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestDetailView> objResult =
                objCon.objTenderCareSystemContainer.ManifestDetailViewSelectWithCondition
                (manifestNumber);

            return objResult.ToList<Entities.ManifestDetailView>();
        }

        /// <summary>
        /// Function gets manifest detail info in a datatable
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="manifestNumber">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ManifestDetailSelectToDisplayDetails(
            string manifestNumber)
        {
            List<Entities.ManifestDetailView> objManifestDetail =
                new List<Entities.ManifestDetailView>();
            objManifestDetail = ManifestDetailSelectWithCondition(manifestNumber);

            DataTable dtManifestDetails = new DataTable();

            if ((objManifestDetail != null) && (objManifestDetail.Count > 0))
            {
                dtManifestDetails =
                    Classes.Common.ListToDataTable(objManifestDetail);
            }

            return dtManifestDetails;
        }

        /// <summary>
        /// Function gets data form EDM for manifest view for 
        /// provided manifest number
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.ManifestView> ManifestViewSelectWithCondition(
            string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestView> objResult =
                objCon.objTenderCareSystemContainer.ManifestViewSelectWithCondition(
                manifestNumber);

            return objResult.ToList<Entities.ManifestView>();
        }

        /// <summary>
        /// Function gets manifest info from ManifestView in a datatable
        /// Created By  : Suvarna S.    Date : 19-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="manifestNumber">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ManifestSelectToDisplayDetails(string manifestNumber)
        {
            List<Entities.ManifestView> objManifest = new List<Entities.ManifestView>();
            objManifest = ManifestViewSelectWithCondition(manifestNumber);

            DataTable dtManifest = new DataTable();

            if ((objManifest != null) && (objManifest.Count > 0))
            {
                dtManifest = Classes.Common.ListToDataTable(objManifest);
            }

            return dtManifest;
        }

        /// <summary>
        /// Function gets data form EDM for DM report
        /// Created By  : Suvarna S.    Date : 08-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outGoingCleanIDs">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable RptDMViewSelect(string outGoingCleanIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.RptDMView> objResult =
                objCon.objTenderCareSystemContainer.RptDMViewSelect(
                outGoingCleanIDs);

            List<Entities.RptDMView> objDMView = new List<RptDMView>();
            objDMView = objResult.ToList<Entities.RptDMView>();

            DataTable dtDM = new DataTable();

            if (objDMView != null)
            {
                dtDM = Classes.Common.ListToDataTable(objDMView);
            }

            return dtDM;
        }

        /// <summary>
        /// Function gets data form EDM for DM report
        /// Created By  : Suvarna S.    Date : 12-July-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Changes in function entity name.
        /// </summary>   
        /// <param name="outGoingCleanIDs">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable RptDMReportOutgoingCleanLinenItemsWithNameSelect(
            string outGoingCleanIDs)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 60;
            ObjectResult<Entities.OutgoingCleanLinenItemsWithNameForDM> objResult =
                objCon.objTenderCareSystemContainer.
                RptDMReportOutgoingCleanLinenItemsWithNameSelect(outGoingCleanIDs);

            DataTable dtDM = new DataTable();

            if (objResult != null)
            {
                List<Entities.OutgoingCleanLinenItemsWithNameForDM> objOutgoingCleanLinenItemsWithName =
                    new List<Entities.OutgoingCleanLinenItemsWithNameForDM>();
                //objOutgoingCleanLinenItemsWithName =
                //    objResult.ToList<Entities.OutgoingCleanLinenItemsWithNameForDM>();
                objOutgoingCleanLinenItemsWithName =objResult.ToList();

                dtDM = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsWithName);
            }

            return dtDM;
        }

        /// <summary>
        /// Function gets data form EDM for DM report for quantity
        /// Created By  : Suvarna S.    Date : 04-October-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outGoingCleanID">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable RptDMReportOutgoingCleanLinenItemsWithNameSelectQuantity(
            string outGoingCleanIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.OutgoingCleanLinenItemsWithName> objResult =
                objCon.objTenderCareSystemContainer.
                RptDMReportOutgoingCleanLinenItemsWithNameSelectQuantity(outGoingCleanIDs);

            DataTable dtDM = new DataTable();

            if (objResult != null)
            {
                List<Entities.OutgoingCleanLinenItemsWithName> objOutgoingCleanLinenItemsWithName =
                    new List<Entities.OutgoingCleanLinenItemsWithName>();
                objOutgoingCleanLinenItemsWithName = objResult.ToList<Entities.OutgoingCleanLinenItemsWithName>();

                dtDM = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsWithName);
            }

            return dtDM;
        }

        /// <summary>
        /// Function gets data form EDM for server date
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static DateTime GetServerDate()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwServerTime> objResult =
                objCon.objTenderCareSystemContainer.vwServerTimeSelect();

            List<Entities.vwServerTime> objDMView =
                new List<vwServerTime>();
            objDMView = objResult.ToList<Entities.vwServerTime>();

            DateTime dtServerDate = new DateTime();

            if (objDMView != null)
            {
                dtServerDate = objDMView[0].Date;
            }

            return dtServerDate;
        }

        /// <summary>
        /// Function gets item summary to print DM
        /// Created By  : Suvarna S.    Date : 30-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outGoingCleanIDs">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable RptDMReportItemSummarySelect(
            string outGoingCleanIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestItemSummary> objResult =
                objCon.objTenderCareSystemContainer.ManifestItemSummarySelect(outGoingCleanIDs);

            DataTable dtPrintItemSummary = new DataTable();

            if (objResult != null)
            {
                List<Entities.vwManifestItemSummary> objOutgoingCleanLinenItemsWithName =
                    new List<Entities.vwManifestItemSummary>();
                objOutgoingCleanLinenItemsWithName =
                    objResult.ToList<Entities.vwManifestItemSummary>();

                dtPrintItemSummary = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsWithName);
            }

            return dtPrintItemSummary;
        }

        /// <summary>
        /// Function gets item summary in quantity to print DM quantity
        /// Created By  : Suvarna S.    Date : 01-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="outGoingCleanIDs">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable RptDMReportItemSummaryQuantitySelect(
            string outGoingCleanIDs)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestItemSummaryQuantity> objResult =
                objCon.objTenderCareSystemContainer.ManifestItemSummaryQuantitySelect(outGoingCleanIDs);

            DataTable dtPrintItemSummary = new DataTable();

            if (objResult != null)
            {
                List<Entities.vwManifestItemSummaryQuantity> objOutgoingCleanLinenItemsWithName =
                    new List<Entities.vwManifestItemSummaryQuantity>();
                objOutgoingCleanLinenItemsWithName =
                    objResult.ToList<Entities.vwManifestItemSummaryQuantity>();

                dtPrintItemSummary = Classes.Common.ListToDataTable(objOutgoingCleanLinenItemsWithName);
            }

            return dtPrintItemSummary;
        }

        /// <summary>
        /// Function gets max record from ManifestDetail for provided outgoingcleannumber
        /// Created By  : Suvarna S.    Date : 07-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <param name="outgoingCleanNumber"> for filter</param>
        /// <returns>string</returns>
        public static string
            ManifestDetailSelectMaxForOutgoingCleanNumber(string outgoingCleanNumber)
        {
            string manifestNumber = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestDetail> objResult =
                objCon.objTenderCareSystemContainer.ManifestDetailSelectMaxForOutgoingCleanNumber(
                outgoingCleanNumber);

            manifestNumber = Convert.ToString(objResult.FirstOrDefault().ManifestNumber);
            return manifestNumber;
        }

        /// <summary>
        /// Function fills combobox with manifest number and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 20-Dec-2011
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
        public static CustomControls.CustomComboBox FillManifestNumberCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Manifest> objManifest = new List<Entities.Manifest>();
            objManifest = ManifestSelect();

            if ((objManifest != null) && (objManifest.Count > 0))
            {
                DataTable dtManifest = new DataTable();
                dtManifest.Columns.Add("ID", typeof(System.Int32));
                dtManifest.Columns.Add("ManifestNumber");

                int i = 1;
                foreach (Entities.Manifest value in objManifest)
                {
                    if ((value.ManifestNumber != null) &&
                        (value.ManifestNumber.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtManifest.NewRow();

                        dtRow["ID"] = value.ID;
                        dtRow["ManifestNumber"] = value.ManifestNumber;
                        dtManifest.Rows.Add(dtRow);

                        i++;
                    }
                }

                DataView dvSort = dtManifest.DefaultView;
                dvSort.Sort = "ID DESC";
                dtManifest = dvSort.ToTable();

                if (needFirstRecord)
                {
                    DataRow row = dtManifest.NewRow();

                    row["ID"] = 0;
                    row["ManifestNumber"] = "<" + VC.ToString(val) + ">";

                    dtManifest.Rows.InsertAt(row, 0);
                }

                if ((dtManifest != null) && (dtManifest.Rows.Count > 0))
                {
                    cbox.DataSource = dtManifest;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "ManifestNumber";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets min date for DM's not yet invoiced
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.vwMinDateFromManifestForNotYetInvoiced>
            vwMinDateFromManifestForNotYetInvoicedSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwMinDateFromManifestForNotYetInvoiced> objResult =
                objCon.objTenderCareSystemContainer.vwMinDateFromManifestForNotYetInvoicedSelect();

            return objResult.ToList<Entities.vwMinDateFromManifestForNotYetInvoiced>();
        }

        /// <summary>
        /// Function updates transaction printed flag
        /// Created By  : Suvarna S.    Date : 23-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <param name="flag">For filter</param>
        public static void ManifestUpdatePrintedFlag(string manifestNumber, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.ManifestUpdatePrintedFlag(manifestNumber, flag);
        }

        /// <summary>
        /// Function returns bool value whether the transaction is already printed
        /// Created By  : Suvarna S.    Date : 23-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <returns>bool</returns>
        public static bool IsManifestPrinted(string manifestNumber)
        {
            List<Entities.Manifest> objManifest = new List<Entities.Manifest>();
            objManifest = ManifestSelectWithCondition(manifestNumber);

            bool isPrinted = false;

            if ((objManifest != null) && (objManifest.Count > 0))
            {
                if ((objManifest != null) && objManifest.Count > 0)
                {
                    isPrinted = objManifest[0].IsPrinted;
                }
            }

            return isPrinted;
        }

        /// <summary>
        /// Function updates record in Manifest head
        /// Created By  : Suvarna S.    Date : 01-Feb-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objManifest">To insert into database</param>       
        /// <returns>Last updated manifest ID</returns>  
        public static string ManifestUpdate(Entities.Manifest objManifest)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<ManifestUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.ManifestUpdate(objManifest.ManifestNumber
                , objManifest.DateTime, objManifest.AmPm, objManifest.CustomerID
                , objManifest.WeighMasterID, objManifest.DriverID
                , objManifest.DeliveryMethod, objManifest.CartsPickedup, objManifest.Notes
                , objManifest.DateTimeModified, objManifest.DateModified
                , objManifest.HrsModified, objManifest.MinsModified, objManifest.AmPmModified);

            objManifest.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToString(objManifest.ManifestNumber);
        }

        /// <summary>
        /// Function updates transaction is void flag
        /// Created By  : Suvarna S.    Date : 20-Feb-2012
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="manifestNumber">For filter</param>
        /// <param name="flag">For filter</param>
        public static void ManifestUpdateIsVoidFlag(string manifestNumber, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.ManifestUpdateIsVoidFlag(manifestNumber, flag);
        }

        /// <summary>
        /// Function gets data form EDM for manifest view for 
        /// provided single date
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="manifestDate">For filter</param>
        /// <returns>List entity</returns>
        private static List<Entities.ManifestView> ManifestViewSelectForSingleDateRange(
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.ManifestView> objResult =
                objCon.objTenderCareSystemContainer.ManifestViewSelectForSingleDate(
                fromDate, toDate);

            return objResult.ToList<Entities.ManifestView>();
        }

        /// <summary>
        /// Function gets DM data from EDM for single date
        /// Created By  : Suvarna S.    Date : 12-March-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="manifestDate">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ManifestViewSelectForSingleDate(
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            List<Entities.ManifestView> objDMList =
                ManifestViewSelectForSingleDateRange(fromDate, toDate);

            DataTable dtDM = new DataTable();

            if (objDMList != null)
            {
                dtDM = Classes.Common.ListToDataTable(objDMList);
            }
            return dtDM;
        }

        /// <summary>
        /// Function gets data form EDM for manifest view for most recent 10 dels
        /// Created By  : Suvarna S.    Date : 24-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.vwManifestTopTwo> ManifestTopTwoSelect(
            int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestTopTwo> objResult =
                objCon.objTenderCareSystemContainer.vwManifestTopTwoSelect(
                customerID);

            return objResult.ToList<Entities.vwManifestTopTwo>();
        }

        /// <summary>
        /// Function gets data form EDM for vwManifestDetail
        /// Created By  : Suvarna S.    Date : 27-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="manifestNumber">for filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwManifestDetail> vwManifestDetailSelect(
            string manifestNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwManifestDetail> objResult =
                objCon.objTenderCareSystemContainer.vwManifestDetailSelect
                (manifestNumber);

            return objResult.ToList<Entities.vwManifestDetail>();
        }

        /// <summary>
        /// Function gets manifest detail info in a datatable
        /// Created By  : Suvarna S.    Date : 27-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="manifestNumber">for filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ManifestDetailSelect(
            string manifestNumber)
        {
            List<Entities.vwManifestDetail> objManifestDetail =
                new List<Entities.vwManifestDetail>();
            objManifestDetail = vwManifestDetailSelect(manifestNumber);

            DataTable dtManifestDetails = new DataTable();

            if ((objManifestDetail != null) && (objManifestDetail.Count > 0))
            {
                dtManifestDetails =
                    Classes.Common.ListToDataTable(objManifestDetail);
            }

            return dtManifestDetails;
        }

        /// <summary>
        /// Function gets data form EDM for manifest view
        /// Created By  : Suvarna S.    Date : 22-October-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>           
        /// <returns>List entity</returns>
        public static List<Entities.ManifestViewNew> ManifestViewSelectNew(DateTime dtFromDate, DateTime dtToDate, string filter)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 300;
            ObjectResult<Entities.ManifestViewNew> objResult =
                objCon.objTenderCareSystemContainer.ManifestViewSelectNew(dtFromDate, dtToDate, filter);

            return objResult.ToList<Entities.ManifestViewNew>();
        }

       /// <summary>
       /// Created By: Ravi K           Date: 16th Sep 2013
       /// Remarks: Function retrieves the DM's for the Date Range 
       ///          for a specific customer
       /// </summary>
       /// <param name="fromDate"></param>
       /// <param name="toDate"></param>
       /// <param name="customerID"></param>
       /// <returns></returns>
        internal static DataTable ManifestViewSelectForSingleDateSingleCustomer(DateTime fromDate, 
		DateTime toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 300;
            List<Entities.ManifestView> objDMList =
                ManifestViewSelectForSingleDateSingleSelectedCustomer(fromDate, toDate,customerID);

            DataTable dtDM = new DataTable();
           
                if (objDMList != null)
                {
                    dtDM = Classes.Common.ListToDataTable(objDMList);
                }            
            return dtDM;
        }

        /// <summary>
        /// Created by: Ravi K          Date: 16th Sep 2013
        /// Remarks: Function queries the database for the DM's 
        ///          for a particular Date range and specific customer.
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="customerID"></param>
        /// <returns></returns>
        private static List<ManifestView> ManifestViewSelectForSingleDateSingleSelectedCustomer
		(DateTime fromDate, DateTime toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 300;
            ObjectResult<Entities.ManifestView> objResult =
                objCon.objTenderCareSystemContainer.ManifestViewSelectForSingleDateSingleCustomer(
                fromDate, toDate,customerID);

            return objResult.ToList<Entities.ManifestView>();
        }
        
        /// <summary>
        /// Created By: Ravi K      Date:17th Oct 2013
        /// Remarks: Get the details of the Delivered carts as off the 
        ///          current Day.
        /// Modified By: Ravi K     Date: 22nd Oct 2013
        /// Remarks: Added CustomerId Parameter to retrieve the details only for the 
        ///         selected customer.
        /// </summary>
        /// <returns></returns>
        public static List<Entities.DeliveryDayWiseCountsView> GetDeliveredCartCount(int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.DeliveryDayWiseCountsView> objResult =
                objCon.objTenderCareSystemContainer.DeliveryDayWiseCartCounts(customerID);                

            return objResult.ToList<Entities.DeliveryDayWiseCountsView>();
        }        

        /// <summary>
        /// Added by: Ravi K    Date:24th Oct 2013
        /// Remarks: To Call the Entity Function for Retrieving the 
        ///          Manifest Details for the Consolidated CleanShipping 
        ///          Report.
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        internal static DataTable ConsolidatedCleanShippingReportData(DateTime fromDate, DateTime toDate,int divisionID,int customerID)
        {
            List<Entities.RptConsolidatedManifestView> objRptConsolidatedManifest =
               new List<Entities.RptConsolidatedManifestView>();

            objRptConsolidatedManifest = RptConsolidatedManifestView(fromDate, toDate, divisionID, customerID);

            DataTable dtRptConsolidatedManifest = new DataTable();

            if ((objRptConsolidatedManifest != null)
                && (objRptConsolidatedManifest.Count > 0))
            {
                dtRptConsolidatedManifest = Classes.Common.ListToDataTable(objRptConsolidatedManifest);
            }

            return dtRptConsolidatedManifest;
        }


        internal static DataTable GetDataFromSimpleCode(DateTime fromDate, DateTime toDate, int divisionID, int customerID)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            //SqlCommand cmd = new SqlCommand("RptConsolidateCleanShippingSelect", con);
            using (SqlCommand cmd = new SqlCommand("RptConsolidateCleanShippingSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = "2022-07-10 05:00:00";
                //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = "2022-07-11 05:00:00";
                //cmd.Parameters.Add("@DivisionID", SqlDbType.VarChar).Value = 0;
                //cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = 63;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@DivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;

                cmd.CommandTimeout = 1200;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
                DataTable dtNew = new DataTable();
                dtNew = dt;
                dtNew.Columns.Remove("LineNo");
                dtNew.Columns.Remove("AutoId");
                dtNew.Columns.Remove("LineNumber");
                //dtNew.Columns.Remove("LineNumber");
                dtNew.Columns.Add("EntityState");
                dtNew.Columns.Add("EntityKey");


                DataTable dtNew2 = new DataTable();
                dtNew2 = dtNew.Copy();

                //DataTable table = new DataTable();
                //adpt.Fill(table);

                //con.Open();
                //cmd.ExecuteNonQuery();

                return dtNew2;
            }
        }

        internal static bool IsOtherPropertyCheckForPhysicalCountEntryMode(string outgoingCleanNumber)
        {
            bool flag = false;
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckForPhysicalCountEntryMode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@outgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        internal static bool CheckMultipleDMNumberForSingleOutgoingCleanNumber(string outgoingCleanNumber)
        {
            bool flag = false;
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckMultipleDMNumberForSingleOutgoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@outgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 1)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        internal static bool CheckIsVoidSelectedDM(string manifestNumber)
        {
            bool flag = false;
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckIsVoidSelectedDM", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@manifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        internal static DataTable GetMultipleDMNumberForSingleOutgoingCleanNumber(string outgoingCleanNumber)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetMultipleDMNumberForSingleOutgoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@outgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
           
            return dt;
        }


        internal static DataTable GetNegativeWeightValuesEntry()
        {
            
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetNegativeWeightValuesEntry", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            return dt;
        }

        internal static DataTable GetWrongCalculationData(string outgoingCleanNumber)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetWrongCalculationData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@outgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }

            return dt;
        }

        internal static DataTable getAllMisscalculatedOutgoingClean(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckForPhysicalCountEntryMode", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@outgoingCleanNumber", SqlDbType.VarChar).Value = fromDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
           
            return dt;
        }



        /// <summary>
        /// Created by: Ravi K      Date:24th Oct 2013
        /// Remarks: Fetch the Details of the Manifest Carts
        ///          for displaying the Consolidated 
        ///          Claen shipping Report
        /// Added by: Ravi K    Date:16th Apr 2014
        /// REmarks: Removed the Accessibility of View and Implemented the
        ///          accessibility of SP.
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        private static List<RptConsolidatedManifestView> RptConsolidatedManifestView
            (DateTime fromDate, DateTime toDate,int divisionID,int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 60;

            ObjectResult<Entities.RptConsolidatedManifestView> objResult =
                objCon.objTenderCareSystemContainer.RPTConsolidatedCleanShippingSelectAll(fromDate, toDate, divisionID, customerID);
           
            return objResult.ToList<Entities.RptConsolidatedManifestView>();
        }


        internal static DataTable GetDataFromSimpleCodeForPS2Report(DateTime fromDate, DateTime toDate, int divisionID, int customerID)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RptConsolidateCleanShippingSelectForPS2Report2", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@DivisionID", SqlDbType.VarChar).Value = divisionID;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
               
                return dt;
            }
        }


        /// <summary>
        /// Added by: Umesh W.    Date:22th Jun 2013
        /// Remarks: To get the data for API call fields without entity
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        internal static DataTable GetManifestDetailsForAPICall(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetManifestDetailsForAPICall", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }


        internal static DataTable GetCartBarcodesFromManifestNumber(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartBarcodesFromManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt;
            }
        }

        internal static string GetBagCountFromManifestNumber(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetBagCountFromManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                return dt.Rows[0]["BagCount"].ToString();
            }
        }

        internal static DataTable GetManifestViewSelectNewWithoutEntity(DateTime dtFromDate, DateTime dtToDate, string filter)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("ManifestViewSelectNew_19072023", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = dtFromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = dtToDate;
                cmd.Parameters.Add("@Filter", SqlDbType.VarChar).Value = filter;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                
            }

            dt.Columns.Add("HB Count");
            foreach (DataRow dr in dt.Rows)
            {
                int HBCount = BL.Manifest.GetHangerBarCountForManifestNumber(dr["ManifestNumber"].ToString());
                dr["HB Count"] = HBCount;
                if (dr["DeliveryStatus"].ToString() == "")
                {
                    dr["DeliveryStatus"] = "Failed";
                }
            }

            return dt;
        }

        public static int GetHangerBarCountForManifestNumber(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetHangerBarCountFromManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }

        public static string GetHangerBarFromOutgoingCleanNumber(string outgoingCleanNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetHangerBarFromOutgoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0]["HangerBarcode"].ToString();
                }
                else
                {
                    return "";
                }
            }
        }

        public static string GetHangerBarDetailsFromOutgoingCleanNumber(string outgoingCleanNumber)
        {
            string resultString = string.Empty;
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetHangerBarDetailsFromOutgoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
                if (dt.Rows.Count > 0)
                {
                    string CartTareWt = dt.Rows[0]["TareWeight"].ToString();
                    string HangerWeight = dt.Rows[0]["HangerWeight"].ToString();

                    int cartTareWt;
                    int hangerWeight;

                    // Safely parse TareWeight
                    if (!int.TryParse(CartTareWt, out cartTareWt))
                    {
                        // Handle parsing error
                        cartTareWt = 0; // Default value
                    }

                    // Safely parse HangerWeight
                    if (!int.TryParse(HangerWeight, out hangerWeight))
                    {
                        // Handle parsing error
                        hangerWeight = 0; // Default value
                    }

                    // Combine weights
                    int combineWt = cartTareWt + hangerWeight;

                    // Build result string
                    //string result = "Combined Weight: " + combineWt.ToString();

                    //int CombineWt = Convert.ToInt32(CartTareWt) + Convert.ToInt32(HangerWeight);
                    //Hanger bar B0054 +7 Lbs. Tare 137
                    //resultString = "Hanger bar "+ dt.Rows[0]["HangerBarcode"].ToString() + " +"+ dt.Rows[0]["HangerWeight"].ToString() +
                    //    " Lbs. Tare " + cartTareWt;
                    resultString = "HB " + dt.Rows[0]["HangerBarcode"].ToString() + " +" + dt.Rows[0]["HangerWeight"].ToString() +
                        " Lbs. Adj. Tare " + cartTareWt;
                }

                return resultString;
            }
        }



        internal static int GetHelperIdFromManifest(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetHelperIdFromManifest", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                if (dt.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dt.Rows[0]["Helper"].ToString()))
                    {
                        return Convert.ToInt32(dt.Rows[0]["Helper"].ToString());
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }
            }
        }
        internal static DataTable GetQuickBillableFlagFromManifest(string manifestNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetQuickBillableFromManifest", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                //if (dt.Rows.Count > 0)
                //{
                //    if (dt.Rows[0]["IsQuickBillableTurn"].ToString() == "True")
                //    {
                //        result = true;
                //    }
                //}
                //return result;
                return dt;
            }
        }

        internal static void UpdateHelperIdInManifest(int helperId, string manifestNumber)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateHelperIdInManifest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                    cmd.Parameters.Add("@HelperId", SqlDbType.VarChar).Value = helperId;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static void UpdateQuickTurnInManifest(bool isBillable,bool isQuickTurn, string manifestNumber)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateManifestQuickTurn", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@manifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                    cmd.Parameters.Add("@isQuickTurnBillable", SqlDbType.VarChar).Value = isQuickTurn;
                    cmd.Parameters.Add("@isBillable", SqlDbType.VarChar).Value = isBillable;
                    
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static void UpdateNegativeWeightValuesEntry(decimal  netweight, string outgoingCleanNumber,int ID)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateNegativeWeightValuesEntry", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                    cmd.Parameters.Add("@NetWeight", SqlDbType.VarChar).Value = netweight;
                    cmd.Parameters.Add("@ID", SqlDbType.VarChar).Value = ID;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static void DeleteVoidManifestForDuplicateEntries(string outgoingcleannumber, string manifestnumber)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("DeleteVoidManifestForDuplicateEntries", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingcleannumber;
                    cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestnumber;                    
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        internal static void UpdateWrongWeightCalculationValuesEntry(decimal netweight, string outgoingCleanNumber, string manifestNumber)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateWrongWeightCalculationValuesEntry", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                    cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;
                    cmd.Parameters.Add("@NetWeight", SqlDbType.VarChar).Value = netweight;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }


        internal static DataTable GetManifestViewForClientWiseSummaryWithoutEntity()
        {
            DataTable dt = new DataTable();

             ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetManifestViewForClientWiseSummaryWithoutEntity", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }


            return dt;
        }

        internal static void UpdateDeliveryFeeByManifestNumber(string ManifestNumber, decimal deliveryFee)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("UpdateDeliveryFeeByManifestNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = ManifestNumber;
                    cmd.Parameters.Add("@DeliveryFee", SqlDbType.VarChar).Value = deliveryFee;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        #endregion Functions








        
    }
}