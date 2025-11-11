using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using System.Windows.Forms;
using System.Data;
using TenderCareSystem.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class IncomingSoil
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for top 5 IS records
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <returns>List entity</returns>
        public static List<Entities.vwIncomingSoilTop2Days> vwIncomingSoilTop2DaysSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwIncomingSoilTop2Days> objResult =
                objCon.objTenderCareSystemContainer.vwIncomingSoilTop2DaysSelect();

            return objResult.ToList<Entities.vwIncomingSoilTop2Days>();
        }

        /// <summary>
        /// Function gets incoming soil data and converts it to datatable for IS report
        /// Created By  : Suvarna S.    Date : 09-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable IncomingSoilTop2DaysSelect()
        {
            List<Entities.vwIncomingSoilTop2Days> objvwRptIncomingSoil =
                new List<Entities.vwIncomingSoilTop2Days>();
            objvwRptIncomingSoil = vwIncomingSoilTop2DaysSelect();

            DataTable dtIncomingSoilTop5 = new DataTable();

            if ((objvwRptIncomingSoil != null)

                && (objvwRptIncomingSoil.Count > 0))
            {
                dtIncomingSoilTop5 = Classes.Common.ListToDataTable(objvwRptIncomingSoil);
            }

            return dtIncomingSoilTop5;
        }



        public static DataTable IncomingSoilTop2DaysSelectOnLoad(DateTime StartDatetime, DateTime EndDatetime)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("IncomingSoilNumber");
            dt.Columns.Add("DateTimeProcessed");
            dt.Columns.Add("PickupDateTime");
            dt.Columns.Add("PickupDetailsOrderBy");
            dt.Columns.Add("PickupDetailsDisplay");
            dt.Columns.Add("PickupDate");
            dt.Columns.Add("PickupDateTimeHrs");
            dt.Columns.Add("PickupDateTimeMins");
            dt.Columns.Add("PickupDateTimeAmPm");
            dt.Columns.Add("PickupTime");
            dt.Columns.Add("CustomerID");
            dt.Columns.Add("DeliverToName");
            dt.Columns.Add("RoomC");
            dt.Columns.Add("FAndBC");
            dt.Columns.Add("SpaC");
            dt.Columns.Add("LoadedCarts");
            dt.Columns.Add("EmptyCarts");
            dt.Columns.Add("TotalCarts");
            dt.Columns.Add("TotalNetWeight");
            dt.Columns.Add("DriverID");
            dt.Columns.Add("DriverName");
            dt.Columns.Add("WeighmasterID");
            dt.Columns.Add("WeighmasterName");
            dt.Columns.Add("EntityKey");
            dt.Columns.Add("EntityState");

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("[dbo].[vwIncomingSoilTop2DaysSelectUmesh_Optimized]", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDateTime", SqlDbType.VarChar).Value = StartDatetime;
                cmd.Parameters.Add("@ToDateTime", SqlDbType.VarChar).Value = EndDatetime;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                return dt;
            }
        }


        /// <summary>
        /// Function Inserts record in Incoming Soil Header table
        /// Created By  : Suvarna S.    Date : 12-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objIncomingSoil">To insert into database</param>
        /// <param name="customerID">To insert into database</param>
        /// <param name="custDivisionID">To insert into database</param>
        /// <returns>Last inserted Incoming Soil ID</returns>  
        public int IncomingSoilHeaderInsert(Entities.IncomingSoilHeader objIncomingSoil
            , int customerID, int custDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilHeaderInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilHeaderInsert(
                objIncomingSoil.IncomingSoilNumber
                , customerID, objIncomingSoil.WeighmasterID
                , objIncomingSoil.DriverID, objIncomingSoil.DateTimeProcessed
                , objIncomingSoil.PickupDateTime
                , objIncomingSoil.PickupDateTimeHrs, objIncomingSoil.PickupDateTimeMins
                , objIncomingSoil.PickupDateTimeAmPm, objIncomingSoil.CartsLeftBehind
                , objIncomingSoil.IsSoiledIn,objIncomingSoil.SRTNumber,objIncomingSoil.PlantId);

            objIncomingSoil.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.SoilIn
                , VC.ToString(objIncomingSoil.ID), ""
                , "Incoming Soil Number - " + objIncomingSoil.IncomingSoilNumber
                , "Date - " + objIncomingSoil.DateTimeProcessed
                , "Customer - " + customerID
                , "Division - " + custDivisionID
                , "Pickup Time - " + objIncomingSoil.PickupDateTime
                , "Weighmaster - " + objIncomingSoil.WeighmasterID
                , "Driver - " + objIncomingSoil.DriverID
                , "Carts Left Behind - " + objIncomingSoil.CartsLeftBehind
                , string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objIncomingSoil.ID);
        }

        /// <summary>
        /// Function Inserts record in Incoming Soil Detail table
        /// Created By  : Suvarna S.    Date : 12-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objIncomingSoil">To insert into database</param>
        /// <param name="customerID">To insert into database</param>
        /// <param name="custDivisionID">To insert into database</param>
        /// <returns>Last inserted Incoming Soil ID</returns>  
        public int IncomingSoilDetailInsert(Entities.IncomingSoilDetail objIncomingSoil
            , int customerID, int custDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilDetailInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilDetailInsert(
                  objIncomingSoil.IncomingSoilNumber, objIncomingSoil.LinenTypeID
                , objIncomingSoil.CustomerDivisionID
                , objIncomingSoil.HumanReadableCartID
                , objIncomingSoil.MachineReadableCartID
                , objIncomingSoil.CartColor, objIncomingSoil.GrossWeight
                , objIncomingSoil.TareWeight, objIncomingSoil.NetWeight                
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , objIncomingSoil.IsCartManualyEntered
                , objIncomingSoil.DateTimeProcessed);

            objIncomingSoil.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objIncomingSoil.ID);
        }

        /// <summary>
        /// Function deletes record from Incoming Soil for provided customer, division and cart
        /// Created By  : Suvarna S.    Date : 12-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="incomingSoilNumber">For filter in stored procedure</param>
        /// <returns>Outgoing clean id</returns>
        public static int IncomingSoilHeaderDetailDelete(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilHeaderDetailDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilHeaderDetailDelete(incomingSoilNumber);

            int incomingSoilID = VC.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.SoilIn, VC.ToString(incomingSoilID), "");

            return incomingSoilID;
        }

        /// <summary>
        /// Function updates Is Soiled In flag in IS table
        /// Created By  : Suvarna S.    Date : 12-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="incomingSoilNumber">For searching the apppropriate record</param>
        /// <returns>Last update oc id</returns> 
        public static int IncomingSoilHeaderIsSoiledInFlagUpdate(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilHeaderIsSoiledInFlagUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilHeaderIsSoiledInFlagUpdate(
                incomingSoilNumber);

            int ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(ID);
        }

        /// <summary>
        /// Updates delete flag for carts during soil in process
        /// Created By  : Suvarna S.    Date : 16-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="incomingSoilNumber">For filter</param>
        /// <returns>List entity</returns>        
        public static List<Entities.IncomingSoilHeaderDeleteFlagUpdate_Result>
            IncomingSoilHeaderUpdateDeleteFlag(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilHeaderDeleteFlagUpdate_Result> objResult
                = objCon.objTenderCareSystemContainer.IncomingSoilHeaderDeleteFlagUpdate(
                incomingSoilNumber);

            return objResult.ToList<Entities.IncomingSoilHeaderDeleteFlagUpdate_Result>();
        }

        /// <summary>
        /// Gets data from EDM for Incoming Soil Detail for provided customer and division id
        /// Created By  : Suvarna S.    Date : 16-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="incomingSoilNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.IncomingSoilDetail> IncomingSoilDetailSelect(
            string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilDetail> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilDetailSelect(incomingSoilNumber);

            return objResult.ToList<Entities.IncomingSoilDetail>();
        }

        /// <summary>
        /// Function gets max manifest number from EDM
        /// Created By  : Suvarna S.    Date : 16-August-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max Incoming Soil number</returns>  
        public static string GetNextIncomingSoilNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwMaxIncomingSoilNumber> objResult =
                objCon.objTenderCareSystemContainer.GetMaxIncomingSoilNumber();

            int isNumber = Convert.ToInt32(objResult.FirstOrDefault().MaxIncomingSoilNumber);

            isNumber = isNumber + 1;

            string isNumberNew = "PU - " + isNumber.ToString();

            return isNumberNew;
        }

        /// <summary>
        /// Function gets data form EDM for IS report report
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>       
        /// <returns>List entity</returns>
        public static List<Entities.vwRptIncomingSoilHeaderDetail> RptIncomingSoilSelect(
            string fromDate, string toDate)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 300;
            ObjectResult<Entities.vwRptIncomingSoilHeaderDetail> objResult =
                objCon.objTenderCareSystemContainer.vwRptIncomingSoilSelect(fromDate, toDate);

            return objResult.ToList<Entities.vwRptIncomingSoilHeaderDetail>();
        }

        //public static List<Entities.vwRptIncomingSoilHeaderDetail> RptIncomingSoilSelectWithSingleCustomerDivision(
        //    string fromDate, string toDate, int customerDivision)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    objCon.objTenderCareSystemContainer.CommandTimeout = 300;
        //    ObjectResult<Entities.vwRptIncomingSoilHeaderDetail> objResult =
        //        objCon.objTenderCareSystemContainer.vwRptIncomingSoilSelectForAllCustomerAndSingleDivision(fromDate, toDate, customerDivision);

        //    return objResult.ToList<Entities.vwRptIncomingSoilHeaderDetail>();
        //}
        


        /// <summary>
        /// Function gets incoming soil data and converts it to datatable for IS report
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>        
        /// <returns>DataTable</returns>
        public static DataTable ISReportData(string fromDate, string toDate)
        {
            List<Entities.vwRptIncomingSoilHeaderDetail> objvwRptIncomingSoil =
                new List<Entities.vwRptIncomingSoilHeaderDetail>();
            objvwRptIncomingSoil = RptIncomingSoilSelect(fromDate, toDate);

            DataTable dtIncomingSoilDetails = new DataTable();

            if ((objvwRptIncomingSoil != null)
                && (objvwRptIncomingSoil.Count > 0))
            {
                dtIncomingSoilDetails = Classes.Common.ListToDataTable(objvwRptIncomingSoil);
            }

            return dtIncomingSoilDetails;
        }

        /// <summary>
        /// Function gets incoming soil data and converts it to datatable for IS report
        /// Created By  : Umesh W.    Date : 27-September-2022
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>        
        /// <returns>DataTable</returns>
        public static DataTable RptIncomingSoilSelectForAllCustomerAndSingleDivision(string fromDate, string toDate, int customerDivisionId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwRptIncomingSoilSelectForAllCustomerAndSingleDivision", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerDivision", SqlDbType.VarChar).Value = customerDivisionId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                return dt;
            }
        }

        /// <summary>
        /// Function gets data form EDM for IS report report
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwRptIncomingSoilHeaderDetail> RptIncomingSoilSelectForSingleCustomer(
            string fromDate, string toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwRptIncomingSoilHeaderDetail> objResult =
                objCon.objTenderCareSystemContainer.vwRptIncomingSoilSelectForSingleCustomer(
                fromDate, toDate, customerID);

            return objResult.ToList<Entities.vwRptIncomingSoilHeaderDetail>();
        }

        /// <summary>
        /// Function gets incoming soil data and converts it to datatable for IS report
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ISReportDataForSingleCustomer(string fromDate, string toDate
            , int customerID)
        {
            List<Entities.vwRptIncomingSoilHeaderDetail> objvwRptIncomingSoil =
                new List<Entities.vwRptIncomingSoilHeaderDetail>();
            objvwRptIncomingSoil = RptIncomingSoilSelectForSingleCustomer(fromDate, toDate, customerID);

            DataTable dtIncomingSoilDetails = new DataTable();

            if ((objvwRptIncomingSoil != null)
                && (objvwRptIncomingSoil.Count > 0))
            {
                dtIncomingSoilDetails = Classes.Common.ListToDataTable(objvwRptIncomingSoil);
            }

            return dtIncomingSoilDetails;
        }

        /// <summary>
        /// Function gets data form EDM for IS report report
        /// Created By  : Suvarna S.    Date : 22-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="customerDivisionID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwRptIncomingSoilHeaderDetail>
            RptIncomingSoilSelectForSingleCustomerAndSingleDivision(
            string fromDate, string toDate, int customerID, int customerDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwRptIncomingSoilHeaderDetail> objResult =
                objCon.objTenderCareSystemContainer.
                vwRptIncomingSoilSelectForSingleCustomerAndSingleDivision(
                fromDate, toDate, customerID, customerDivisionID);

            return objResult.ToList<Entities.vwRptIncomingSoilHeaderDetail>();
        }

        /// <summary>
        /// Function gets incoming soil data and converts it to datatable for IS report
        /// Created By  : Suvarna S.    Date : 18-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <param name="customerDivisionID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable ISReportDataForSingleCustomerAndSingleDivision(
            string fromDate, string toDate, int customerID, int customerDivisionID)
        {
            List<Entities.vwRptIncomingSoilHeaderDetail> objvwRptIncomingSoil =
                new List<Entities.vwRptIncomingSoilHeaderDetail>();
            objvwRptIncomingSoil = RptIncomingSoilSelectForSingleCustomerAndSingleDivision(
                fromDate, toDate, customerID, customerDivisionID);

            DataTable dtIncomingSoilDetails = new DataTable();

            if ((objvwRptIncomingSoil != null)
                && (objvwRptIncomingSoil.Count > 0))
            {
                dtIncomingSoilDetails = Classes.Common.ListToDataTable(objvwRptIncomingSoil);
            }

            return dtIncomingSoilDetails;
        }

        /// <summary>
        /// Function gets data form EDM vwIncomingSoilHeader
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwIncomingSoilHeader> vwIncomingSoilHeader(string inSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwIncomingSoilHeader> objResult =
                objCon.objTenderCareSystemContainer.vwIncomingSoilHeaderSelect(inSoilNumber);

            return objResult.ToList<Entities.vwIncomingSoilHeader>();
        }

        /// <summary>
        /// Function gets incoming soil data from vwIncomingSoilHeaderSelect
        /// and converts it to datatable
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable vwIncomingSoilHeaderSelect(string inSoilNumber)
        {
            List<Entities.vwIncomingSoilHeader> objvwIncomingSoil =
                new List<Entities.vwIncomingSoilHeader>();
            objvwIncomingSoil = vwIncomingSoilHeader(inSoilNumber);

            DataTable dtIncomingSoilHeader = new DataTable();

            if ((objvwIncomingSoil != null)
                && (objvwIncomingSoil.Count > 0))
            {
                dtIncomingSoilHeader = Classes.Common.ListToDataTable(objvwIncomingSoil);
            }

            return dtIncomingSoilHeader;
        }

        /// <summary>
        /// Function gets data form EDM vwIncomingSoilDetail
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>List entity</returns>
        private static List<Entities.vwIncomingSoilDetail> vwIncomingSoilDetail(string inSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwIncomingSoilDetail> objResult =
                objCon.objTenderCareSystemContainer.vwIncomingSoilDetailSelect(inSoilNumber);

            return objResult.ToList<Entities.vwIncomingSoilDetail>();
        }

        /// <summary>
        /// Function gets incoming soil data from vwIncomingSoilHeaderSelect
        /// and converts it to datatable
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable vwIncomingSoilDetailSelect(string inSoilNumber)
        {
            List<Entities.vwIncomingSoilDetail> objvwIncomingSoil =
                new List<Entities.vwIncomingSoilDetail>();
            objvwIncomingSoil = vwIncomingSoilDetail(inSoilNumber);

            DataTable dtIncomingSoilDetail = new DataTable();

            if ((objvwIncomingSoil != null)
                && (objvwIncomingSoil.Count > 0))
            {
                dtIncomingSoilDetail = Classes.Common.ListToDataTable(objvwIncomingSoil);
            }

            return dtIncomingSoilDetail;
        }

        /// <summary>
        /// Function gets data form EDM for last incoming soil entry
        /// Created By  : Suvarna S.    Date : 14-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <returns>List entity</returns>
        public static List<Entities.IncomingSoilHeader> IncomingSoilHeaderSelectLast()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilHeader> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilHeaderSelectLast();

            return objResult.ToList<Entities.IncomingSoilHeader>();
        }

        /// <summary>
        /// Function Inserts record in Incoming Soil temp table.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By : Ravi K        Date : 21st Jun 2013
        /// Mod Reason  : Added CCTNumber an Additional column to 
        ///               generate the CCT Report.
        /// </summary>   
        /// <param name="objIncomingSoilTemp">To insert into database</param>
        public static void IncomingSoilTempInsert(Entities.IncomingSoilTemp objIncomingSoilTemp)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempInsert_Result(
                  objIncomingSoilTemp.Seq, objIncomingSoilTemp.LinenTypeID
                , objIncomingSoilTemp.CustomerID
                , objIncomingSoilTemp.Customer
                , objIncomingSoilTemp.CustomerDivision
                , objIncomingSoilTemp.HumanReadableCartID, objIncomingSoilTemp.CartColor
                , objIncomingSoilTemp.GrossWt, objIncomingSoilTemp.TareWt
                , objIncomingSoilTemp.NetWt, objIncomingSoilTemp.CustomerDivisionID
                , objIncomingSoilTemp.DateTimeProcessed
                , objIncomingSoilTemp.SeqSave, objIncomingSoilTemp.MachineReadableCartID
                , objIncomingSoilTemp.IsCartManuallyEntered, objIncomingSoilTemp.SRTNumber);

        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        public static void IncomingSoilTempDelete()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempDelete();
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="seqNo">To delete from database</param>
        public static void IncomingSoilTempDeleteSingle(int seqNo)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempDeleteSingle_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempDeleteSingle(seqNo);
        }

        /// <summary>
        /// Function Inserts record in Incoming Soil temp header table.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objIncomingSoilTemp">To insert into database</param>
        public static void IncomingSoilTempHeaderInsert(
            Entities.IncomingSoilTempHeader objIncomingSoilTemp)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempHeaderInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempHeaderInsert(
                objIncomingSoilTemp.PickupNumber, objIncomingSoilTemp.PickupDate
                , objIncomingSoilTemp.CustomerID, objIncomingSoilTemp.Customer
                , objIncomingSoilTemp.DivisionID, objIncomingSoilTemp.Division
                , objIncomingSoilTemp.PickupHr, objIncomingSoilTemp.PickupMin
                , objIncomingSoilTemp.PickupAmPm
                , objIncomingSoilTemp.WeighmasterID, objIncomingSoilTemp.Weighmaster
                , objIncomingSoilTemp.DriverID, objIncomingSoilTemp.DriverName);
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table.
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        public static void IncomingSoilTempHeaderDelete()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempHeaderDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempHeaderDelete();
        }

        /// <summary>
        /// Function gets data form EDM temp records header
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <returns>List entity</returns>
        public static List<Entities.IncomingSoilTempHeader> IncomingSoilTempHeaderSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilTempHeader> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempHeaderSelect();

            return objResult.ToList<Entities.IncomingSoilTempHeader>();
        }

        /// <summary>
        /// Function gets data form EDM temp records
        /// Created By  : Suvarna S.    Date : 22-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <returns>List entity</returns>
        public static List<Entities.IncomingSoilTemp> IncomingSoilTempSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilTemp> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempSelect();

            return objResult.ToList<Entities.IncomingSoilTemp>();
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table 
        /// for provided customer id.
        /// Created By  : Suvarna S.    Date : 14-March-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="customerID">For filter</param>
        public static void IncomingSoilTempHeaderDeleteCustomer(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempHeaderDeleteCustomer_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempHeaderDeleteCustomer(
                customerID);
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table
        /// for provided customer id.
        /// Created By  : Suvarna S.    Date : 14-March-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="customerID">For filter</param>
        public static void IncomingSoilTempDeleteCustomer(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempDeleteCustomer_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempDeleteCustomer(
                customerID);
        }

        /// <summary>
        /// Gets data from EDM for Incoming Soil header for provided IS number
        /// Created By  : Suvarna S.    Date : 05-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="incomingSoilNumber">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.IncomingSoilHeader> IncomingSoilHeaderSelect(
            string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilHeader> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilHeaderSelect(incomingSoilNumber);

            return objResult.ToList<Entities.IncomingSoilHeader>();
        }

        /// <summary>
        /// Function gets incoming soil header information 
        /// for provided IS number and stors it in datatable
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable IncomingSoilHeaderData(string inSoilNumber)
        {
            DataTable dtInSoilHeader = new DataTable();

            List<Entities.IncomingSoilHeader> objIncomingSoilHeader =
                new List<Entities.IncomingSoilHeader>();
            objIncomingSoilHeader = IncomingSoilHeaderSelect(inSoilNumber);

            if (objIncomingSoilHeader != null)
            {
                dtInSoilHeader = Classes.Common.ListToDataTable(objIncomingSoilHeader);
            }

            return dtInSoilHeader;
        }

        /// <summary>
        /// Function gets incoming soil detail information 
        /// for provided IS number and stors it in datatable
        /// Created By  : Suvarna S.    Date : 09-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="inSoilNumber">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable IncomingSoilDetailData(string inSoilNumber)
        {
            DataTable dtInSoilDetail = new DataTable();

            List<Entities.IncomingSoilDetail> objIncomingSoilDetail =
                new List<Entities.IncomingSoilDetail>();
            objIncomingSoilDetail = IncomingSoilDetailSelect(inSoilNumber);

            if (objIncomingSoilDetail != null)
            {
                dtInSoilDetail = Classes.Common.ListToDataTable(objIncomingSoilDetail);
            }

            return dtInSoilDetail;
        }

        /// <summary>
        /// Function updates incoming soil temp division for cart processed
        /// Created By  : Suvarna S.    Date : 13-Arpil-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="seq">For searching the apppropriate record</param>
        /// <param name="customerDivisionID">For updating the record</param>
        /// <param name="customerDivision">For updating the record</param>
        public static void IncomingSoilTempUpdateDivision(
            int seq, int customerDivisionID, string customerDivision)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempUpdateDivision_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempUpdateDivision(
                seq, customerDivision, customerDivisionID);

            int ID = Convert.ToInt32(objResult.FirstOrDefault().Seq);
        }

        /// <summary>
        /// Function updates incoming soil detail division for cart processed
        /// Created By  : Suvarna S.    Date : 13-Arpil-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="seq">For searching the apppropriate record</param>
        /// <param name="customerDivisionID">For updating the record</param>
        /// <param name="customerDivision">For updating the record</param>
        public static void IncomingSoilDetailUpdateDivision(
            string incomingSoilID, int customerDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilDetailUpdateDivision_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilDetailUpdateDivision(
                incomingSoilID, customerDivisionID);

            int ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
        }

        /// <summary>
        /// Function will return the last seq no in incoming soil temp table
        /// Created By  : Suvarna S.    Date : 16-Arpil-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <returns>int seq no</returns>
        public static int IncomingSoilTempSelectTopOne()
        {
            List<Entities.IncomingSoilTemp> objTemp = new List<Entities.IncomingSoilTemp>();
            objTemp = BL.IncomingSoil.IncomingSoilTempSelect();

            int seqNo = 1;

            if ((objTemp != null) && (objTemp.Count > 0))
            {
                seqNo = objTemp.FirstOrDefault().Seq;
            }

            return seqNo;
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table
        /// for provided seq number
        /// Created By  : Suvarna S.    Date : 19-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="seqNo">For filter</param>
        public static void IncomingSoilTempDeleteSeqNo(int seqNo)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempDeleteSeqNo_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempDeleteSeqNo(
                seqNo);
        }

        /// <summary>
        /// Function deletes record from Incoming Soil temp table
        /// for provided cust id, div id and cart id
        /// Created By  : Suvarna S.    Date : 23-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="customerID">For filter</param>
        /// <param name="custDivID">For filter</param>
        /// <param name="cartID">For filter</param>
        public static void IncomingSoilTempDeleteCustomerDiv(
            int customerID, int custDivID, int cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<IncomingSoilTempDeleteCustomerDiv_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempDeleteCustomerDiv(
                customerID, custDivID, cartID);
        }

        /// <summary>
        /// Created By: Ravi k      Date: 07th Mar 2013
        /// Remarsk: Checks for the Existence of the Incoming Soil Number
        /// </summary>
        /// <param name="IncomingSoilNumber"></param>
        /// <returns></returns>
        public static bool CheckIncomingSoilNumberExists(string IncomingSoilNumber)
        {
            bool doesExists = false;
            try
            {
                List<Entities.IncomingSoilSelectWithCondition_Result> objIncomingSoilHeader = new List<Entities.IncomingSoilSelectWithCondition_Result>();
                objIncomingSoilHeader = IncomingSoilSelectWithCondition(IncomingSoilNumber);

                if ((objIncomingSoilHeader != null) && (objIncomingSoilHeader.Count > 0))
                {
                    Entities.IncomingSoilSelectWithCondition_Result objIncomingSoil = objIncomingSoilHeader.Find(
                                 delegate(Entities.IncomingSoilSelectWithCondition_Result isH)
                                 {
                                     return isH.IncomingSoilNumber == IncomingSoilNumber;
                                 }
                                 );

                    if (objIncomingSoilHeader != null)
                    {
                        doesExists = true;
                    }
                    else
                    {
                        doesExists = false;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return doesExists;

        }

        /// <summary>
        /// Created By: Ravi k      Date: 07th Mar 2013
        /// Remarsk: Checks for the Existence of the Incoming Soil Number
        /// </summary>
        /// <param name="IncomingSoilNumber"></param>
        /// <returns></returns>
        private static List<Entities.IncomingSoilSelectWithCondition_Result> IncomingSoilSelectWithCondition(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilSelectWithCondition_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilSelectWithCondition(incomingSoilNumber);

            return objResult.ToList<Entities.IncomingSoilSelectWithCondition_Result>();
        }

        #endregion Function

        /// <summary>
        /// Written By: Ravi K      Date:07th Mar 2013
        /// Remarks:    Fetches the Header Data for the 
        ///             Incoming Soil Report.
        /// </summary>
        /// <param name="incomingSoilNumber"></param>
        /// <returns></returns>
        public static DataTable RptIncomingSoilPickUpRecordSelect(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilSelectWithCondition_Result> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilSelectWithCondition(incomingSoilNumber);

            DataTable dtRptIncomingSoilPickUpRecordHeader = new DataTable();

            if (objResult != null)
            {
                List<Entities.IncomingSoilSelectWithCondition_Result> objIncomingSoilHeaderForPickupRecordHeader =
                    new List<Entities.IncomingSoilSelectWithCondition_Result>();
                objIncomingSoilHeaderForPickupRecordHeader = objResult.ToList<Entities.IncomingSoilSelectWithCondition_Result>();

                dtRptIncomingSoilPickUpRecordHeader = Classes.Common.ListToDataTable(objIncomingSoilHeaderForPickupRecordHeader);
            }
            return dtRptIncomingSoilPickUpRecordHeader;
        }

        /// <summary>
        /// Written By: Ravi K      Date:07th Mar 2013
        /// Remarks:    Fetches the Header Data for the 
        ///             Incoming Soil Report.
        /// </summary>
        /// <param name="incomingSoilNumber"></param>
        /// <returns></returns>
        public static DataTable RptIncomingSoilPickUpRecordItemSummarySelect(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilDetail> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilDetailSelect(incomingSoilNumber);

            DataTable dtPrintItemSummary = new DataTable();

            if (objResult != null)
            {
                List<Entities.IncomingSoilDetail> objIncomingSoilDetail =
                    new List<Entities.IncomingSoilDetail>();
                objIncomingSoilDetail =
                    objResult.ToList<Entities.IncomingSoilDetail>();

                dtPrintItemSummary = Classes.Common.ListToDataTable(objIncomingSoilDetail);
            }

            return dtPrintItemSummary;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 07th Mar 2013
        /// Remarks: Fetches the Details for the Report Data of the PickUp Record.
        /// </summary>
        /// <param name="incomingSoilNumber"></param>
        /// <returns></returns>
        public static string IncomingSoilDetailSelectforDivision(string incomingSoilNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.IncomingSoilDetail> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilDetailSelect(incomingSoilNumber);

            string isNumber = Convert.ToString(objResult.FirstOrDefault().IncomingSoilNumber);

            return isNumber;
        }

        /// <summary>
        /// Created By: Ravi K  Date:14th Mar 2013
        /// Remarks: Returns the Details of a Single Pickup Record Data
        /// </summary>
        /// <param name="pickupNumber"></param>
        /// <returns></returns>
        public static DataTable ISSingleRecordReportData(string pickupNumber)
        {
            List<Entities.vwRptIncomingSoilHeaderDetail> objvwRptIncomingSoil =
                new List<Entities.vwRptIncomingSoilHeaderDetail>();
            objvwRptIncomingSoil = RptIncomingSoilSinglePickupSelect(pickupNumber);

            DataTable dtIncomingSoilDetails = new DataTable();

            if ((objvwRptIncomingSoil != null)
                && (objvwRptIncomingSoil.Count > 0))
            {
                dtIncomingSoilDetails = Classes.Common.ListToDataTable(objvwRptIncomingSoil);
            }

            return dtIncomingSoilDetails;
        }

        /// <summary>
        /// Created By: Ravi K  Date:14th Mar 2013
        /// Remarks: Returns the Details of a Single Pickup Record Data
        /// </summary>
        /// <param name="pickupNumber"></param>
        /// <returns></returns>
        private static List<vwRptIncomingSoilHeaderDetail> RptIncomingSoilSinglePickupSelect(string pickupNumber)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwRptIncomingSoilHeaderDetail> objResult =
                objCon.objTenderCareSystemContainer.RptIncomingSoilSelectForSinglePickUP(pickupNumber);

            return objResult.ToList<Entities.vwRptIncomingSoilHeaderDetail>();
        }

        /// <summary>
        /// Added By Ravi K     Date: 21st Jun 2013
        /// Remarks: Fills the Manifest List in the SoilIN complete Form.
        /// </summary>
        /// <param name="customerID"></param>
        /// <returns></returns>
        public static DataTable FillManifestList(int customerID)
        {
            List<Entities.vwManifestTopTwo> objManifestView =
                    new List<Entities.vwManifestTopTwo>();
            objManifestView = BL.Manifest.ManifestTopTwoSelect(customerID);

            DataTable dtRecentManifests = new DataTable();

            if ((objManifestView != null) && (objManifestView.Count > 0))
            {
                dtRecentManifests =
                    Classes.Common.ListToDataTable(objManifestView);
            }
            return dtRecentManifests;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 21st Jun 2013
        /// Remarks:
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="divID"></param>
        /// <param name="cartID"></param>
        public static DataTable GetIncomingSoilCartReport(int custID, int divID, int cartID)
        {
            List<Entities.SelectAllIncomingSoilTempView> objSelectAllIncomingSoilTempView =
                new List<SelectAllIncomingSoilTempView>();
            objSelectAllIncomingSoilTempView = GetIncomingSoilCartDataforSelectedCart(custID, divID, cartID);
            DataTable dtRecentIncomingSoilCart = new DataTable();

            if ((objSelectAllIncomingSoilTempView != null) && (objSelectAllIncomingSoilTempView.Count > 0))
            {
                dtRecentIncomingSoilCart = Classes.Common.ListToDataTable(objSelectAllIncomingSoilTempView);
            }

            return dtRecentIncomingSoilCart;
        }

        /// <summary>
        /// Created By: Ravi K      Date: 21st Jun 2013
        /// Remarks:
        /// </summary>
        /// <param name="custID"></param>
        /// <param name="divID"></param>
        /// <param name="cartID"></param>
        /// <returns></returns>
        private static List<SelectAllIncomingSoilTempView> GetIncomingSoilCartDataforSelectedCart(int custID, int divID, int cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.SelectAllIncomingSoilTempView> objResult =
                objCon.objTenderCareSystemContainer.IncomingSoilTempSelectSinglePickup(cartID, custID, divID);

            return objResult.ToList<Entities.SelectAllIncomingSoilTempView>();
        }

        /// <summary>
        /// Added By: Ravi K        Date: 21st Jun 2013
        /// Remarks:
        /// </summary>
        /// <returns></returns>
        internal static int GetMaxISCCTNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwMaxIncomingSoilCCTNumber> objResult =
                objCon.objTenderCareSystemContainer.GetMaxIncomingSoilCCTNumber();

            int isNumber = Convert.ToInt32(objResult.FirstOrDefault().MaxIncomingSoilCCTNumber);

            isNumber = isNumber + 1;

            int isNumberNew = isNumber;

            return isNumberNew;
        }

        /// <summary>
        /// Added by: Ravi K        Date: 17th Oct 2013
        /// Remarks: to Get the Cart Counts for Pickup for a day before 
        ///          the current Date.
        /// Modified by: Ravi K     Date:22nd Oct 2013
        /// Remarks: Added Customer ID parameter to retrieve the details for a 
        ///          selected customer only.
        /// </summary>
        /// <returns></returns>
        public static List<Entities.PickupDayWiseCountsView> GetPickupCartsCount(int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.PickupDayWiseCountsView> objResult =
                objCon.objTenderCareSystemContainer.PickupDayWiseCartCount(customerID);

            return objResult.ToList<Entities.PickupDayWiseCountsView>();

        }

        public static void IncomingSoilDetailGrossWtUpdate(
            int ID, string incomingSoilNumber, decimal grossWt, decimal netWt, int CustomerDivisionID, int LinenTypeID)
        {

            ConnectionString objCon = new ConnectionString();

            var res = objCon.objTenderCareSystemContainer.IncomingSoilDetailGrossWtUpdate(incomingSoilNumber, ID, grossWt, netWt, CustomerDivisionID, LinenTypeID);

        }
 
        public static int GetCustomerMaxCartWeightByIncomingSoilNumber(string incomingSoilNumber)
        {
            int MaxartWt = 0;
            ConnectionString objCon = new ConnectionString();

            var res = objCon.objTenderCareSystemContainer.GetCustomerMaxCartWeightByIncomingSoilNumber(incomingSoilNumber).FirstOrDefault();

            double val = Double.Parse(res.ToString());
            string test = res.ToString();

            MaxartWt = Int32.Parse(res.ToString());
            return MaxartWt;
        }

        public static int GetCustomerMaxCartWeightByCustomerId(int customerId)
        {
            int MaxartWt = 0;
            ConnectionString objCon = new ConnectionString();

            var res = objCon.objTenderCareSystemContainer.GetCustomerMaxCartWeightByCustomerId(customerId.ToString()).FirstOrDefault();

            double val = Double.Parse(res.ToString());
            string test = res.ToString();

            MaxartWt = Int32.Parse(res.ToString());
            return MaxartWt;
        }

        //     public static void IncomingSoilDetailUpdateDivision(
        //    string incomingSoilID, int customerDivisionID)
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<IncomingSoilDetailUpdateDivision_Result> objResult =
        //        objCon.objTenderCareSystemContainer.IncomingSoilDetailUpdateDivision(
        //        incomingSoilID, customerDivisionID);

        //    int ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
        //}
        //public static List<Entities.IncomingSoilTemp> IncomingSoilTempSelect()
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.IncomingSoilTemp> objResult =
        //        objCon.objTenderCareSystemContainer.IncomingSoilTempSelect();

        //    return objResult.ToList<Entities.IncomingSoilTemp>();
        //}




        public static DataTable IncomingSoilTempHeaderNewSelect()
        {
            //BO.IncomingSoilTempHeaderNew objTemp = new BO.IncomingSoilTempHeaderNew();
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("IncomingSoilTempHeaderNewSelect", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;              
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }


                if (dt.Rows.Count > 0)
                {
                    //objTemp.IncomingSoilNumber = dt.Rows[0]["IncomingSoilNumber"].ToString();
                    //objTemp.ArchiveDate = dt.Rows[0]["ArchiveDate"].ToString();
                    //objTemp.CartsLeftBehind = Convert.ToInt32(dt.Rows[0]["CartsLeftBehind"].ToString());
                    //objTemp.CustomerID = Convert.ToInt32(dt.Rows[0]["CustomerID"]);
                    //objTemp.DateTimeProcessed = dt.Rows[0]

                }
                return dt;
            }
        }

        internal static void IncomingSoilTempHeaderNewInsert(TenderCareSystem.BO.IncomingSoilTempHeaderNew obj)
        {
            //BO.IncomingSoilTempHeaderNew objTemp = new BO.IncomingSoilTempHeaderNew();
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("IncomingSoilTempHeaderNewInsert", con))
            {
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = obj.IncomingSoilNumber;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = obj.CustomerID;
                cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = obj.WeighmasterID;
                cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = obj.DriverID;
                cmd.Parameters.Add("@DateTimeProcessed", SqlDbType.VarChar).Value = obj.DateTimeProcessed;
                cmd.Parameters.Add("@PickupDateTime", SqlDbType.VarChar).Value = obj.PickupDateTime;
                cmd.Parameters.Add("@PickupDateTimeHrs", SqlDbType.VarChar).Value = obj.PickupDateTimeHrs;
                cmd.Parameters.Add("@PickupDateTimeMins", SqlDbType.VarChar).Value = obj.PickupDateTimeMins;
                cmd.Parameters.Add("@PickupDateTimeAmPm", SqlDbType.VarChar).Value = obj.PickupDateTimeAmPm;
                cmd.Parameters.Add("@CartsLeftBehind", SqlDbType.VarChar).Value = obj.CartsLeftBehind;
                cmd.Parameters.Add("@IsSoiledIn", SqlDbType.VarChar).Value = obj.IsSoiledIn;
                cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = obj.SRTNumber;
                cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = obj.PlantId;
                cmd.Parameters.Add("@TruckId", SqlDbType.VarChar).Value = obj.TruckId;
                cmd.Parameters.Add("@IsArchive", SqlDbType.VarChar).Value = obj.IsArchive;
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
               
            }
        }

        internal static void IncomingSoilTempHeaderNewDetailDeleteCustomer(int customerId)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("IncomingSoilTempHeaderNewDetailDeleteCustomer", con))
            {
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerId;
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }


        internal static DataTable IncomingSoilTempHeaderNewSelectCustomer()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("IncomingSoilTempHeaderNewSelectCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
              
                return dt;
            }
        }

        internal static DataTable GetLastFiveIncomingSoilCCT()
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLastFiveIncomingSoilCCT", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetIncomingSoilDataForReprint(string incomingSoilNumber)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetIncomingSoilDataForReprint", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetIncomingSoilCartDataforSelectedCartForReprint(string incomingSoilDtlId, int cartID, int DivisionID)
        {
            DataTable dt = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetIncomingSoilCartDataforSelectedCartForReprint", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@incomingSoilDtlId", SqlDbType.VarChar).Value = incomingSoilDtlId;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartID;
                cmd.Parameters.Add("@DivisionID", SqlDbType.VarChar).Value = DivisionID;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetOtherItemForIncomingSoilTemp(int custID, int cartID)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetOtherItemForIncomingSoilTemp", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CustId", SqlDbType.VarChar).Value = custID;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartID;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                return dt;
            }
        }

        public static int GetHangerBarCountForIncomingSoilNumber(string incomingSoilNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetHangerBarCountFromIncomingSoilNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumberNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    return Convert.ToInt32(dt.Rows[0]["HBcount"].ToString());
                }
                else
                {
                    return 0;
                }
            }
        }

        internal static void InsertOtherItemWeightForIncomingSoilNumber(string incomingSoilNumber, int cartId, int otherTypeId, decimal weight)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("InsertOtherItemWeightForIncomingSoilNumber", con))
            {
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cartId;
                cmd.Parameters.Add("@TypeId", SqlDbType.VarChar).Value = otherTypeId;
                cmd.Parameters.Add("@GrossWeight", SqlDbType.VarChar).Value = weight;
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

            }
        }

        //internal static DataTable GetAllSoilReceivingOtherItems(DateTime fromdate, DateTime toDate, int custId)
        //{
        //    DataTable dt = new DataTable();
        //    ConnectionString objCon = new ConnectionString();
        //    SqlConnection con = new SqlConnection(objCon.GetConnectionString());

        //    using (SqlCommand cmd = new SqlCommand("GetAllSoilReceivingOtherItems", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Add("@custID", SqlDbType.VarChar).Value = custId;
        //        cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
        //        cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
        //        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
        //        {
        //            sda.Fill(dt);
        //        }

        //        return dt;
        //    }
        //}

        internal static DataTable GetAllSoilReceivingOtherItems()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllSoilReceivingOtherItems", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
               
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetDriverRouteActivityReportForManifest(int driverID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDriverRouteActivityReportForManifest", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@driverID", SqlDbType.VarChar).Value = driverID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetDriverRouteActivityReportForTruckingEvent(int driverID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDriverRouteActivityReportForTruckingEvent", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@driverID", SqlDbType.VarChar).Value = driverID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }


        internal static DataTable GetDriverRouteActivityReportForTruckingEventCheckOut(int driverID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDriverRouteActivityReportForTruckingEventCheckOut", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@driverID", SqlDbType.VarChar).Value = driverID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetDriverRouteActivityReportForTruckingEventCheckIn(int driverID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDriverRouteActivityReportForTruckingEventCheckIn", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@driverID", SqlDbType.VarChar).Value = driverID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }


        internal static DataTable GetDriverRouteActivityReportFForSoilReceiving(int driverID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDriverRouteActivityReportForSoilReceiving", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@driverID", SqlDbType.VarChar).Value = driverID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetQuickTurnReport(int custID,DateTime fromdate,DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetQuickTurnReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custID;                
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static string GetLastEmailStatusByIncomingSoilNumber(string incomingsoilnumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLastEmailStatusByIncomingSoilNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingsoilnumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0]["DeliveryStatus"].ToString();
                }
                else
                {
                    return "Failed";
                }

            }
        }

        internal static DataTable GetCartPackerOtherItemsReport(int custID, int categoryID, DateTime fromdate, DateTime toDate)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartPackerOtherItemsReport", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@customerID", SqlDbType.VarChar).Value = custID;
                cmd.Parameters.Add("@CategoryID", SqlDbType.VarChar).Value = categoryID;
                cmd.Parameters.Add("@fromdate", SqlDbType.VarChar).Value = fromdate;
                cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = toDate;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        internal static DataTable GetAllHangerBarForSRTNumber(int SRTNumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllHangerBarForSRTNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = SRTNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }
        



    }
}