using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public class CartTracking
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for cart tracking report
        /// Created By  : Suvarna S.    Date : 30-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CartTrackingView> CartTrackingViewSelect(
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartTrackingView> objResult = 
                objCon.objTenderCareSystemContainer.RptCartTrackingViewSelect(
                fromDate, toDate);

            return objResult.ToList<Entities.CartTrackingView>();
        }       

        /// <summary>
        /// Function gets cart tracking data and converts it to datatable
        /// Created By  : Suvarna S.    Date : 30-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartTrackingInformation(DateTime fromDate, DateTime toDate)
        {
            List<Entities.CartTrackingView> objCartTrackingView = 
                new List<Entities.CartTrackingView>();
            objCartTrackingView = CartTrackingViewSelect(fromDate, toDate);

            DataTable dtCartTrackingDetails = new DataTable();

            if ((objCartTrackingView != null) && (objCartTrackingView.Count > 0))
            {
                dtCartTrackingDetails = Classes.Common.ListToDataTable(objCartTrackingView);
            }

            return dtCartTrackingDetails;
        }




        /// <summary>
        /// Function gets data form EDM for cart tracking report
        /// Created By  : Suvarna S.    Date : 04-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.CartTrackingView> CartTrackingViewSelectForSingleCustomer(
            DateTime fromDate, DateTime toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartTrackingView> objResult =
                objCon.objTenderCareSystemContainer.RptCartTrackingViewSelectForSingleCustomer(
                fromDate, toDate, customerID);

            return objResult.ToList<Entities.CartTrackingView>();
        }
       
        /// <summary>
        /// Function gets cart tracking data and converts it to datatable
        /// Created By  : Suvarna S.    Date : 04-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="customerID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartTrackingInformationForSingleCustomer(
            DateTime fromDate, DateTime toDate
            , int customerID)
        {
            List<Entities.CartTrackingView> objCartTrackingView =
                new List<Entities.CartTrackingView>();
            objCartTrackingView = CartTrackingViewSelectForSingleCustomer(
                fromDate, toDate, customerID);

            DataTable dtCartTrackingDetails = new DataTable();

            if ((objCartTrackingView != null) && (objCartTrackingView.Count > 0))
            {
                dtCartTrackingDetails = Classes.Common.ListToDataTable(objCartTrackingView);
            }

            return dtCartTrackingDetails;
        }

        /// <summary>
        /// Function gets data form EDM for cart history report
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By : Suvarna S.    Date : 27-September-2011
        /// Mod Reason  : Changes in entity name vwCartLocation to vwCartLocationWithDay
        /// Modfied By: Ravi k          Date: 15th Apr 2014
        /// Remarks: Changed the Access of View to th SP to improve speed of data retrieval.
        /// </summary>     
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="cartID">For filter</param> 
        /// <returns>List entity</returns>
        public static List<Entities.RptCartHistorySelect_Modified_Result> CartLocationSelect(
           DateTime fromDate, DateTime toDate, int cartID)
        {

                ConnectionString objCon = new ConnectionString();
                objCon.objTenderCareSystemContainer.CommandTimeout = 260;
                ObjectResult<Entities.RptCartHistorySelect_Modified_Result> objResult =
                    objCon.objTenderCareSystemContainer.RptCartHistorySelect_Modified(
                    fromDate, toDate, cartID);
                return objResult.ToList<Entities.RptCartHistorySelect_Modified_Result>();            
        }
        //public static List<Entities.vwCartLocationWithDay> CartLocationSelect(
        //    DateTime fromDate, DateTime toDate, int cartID)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    objCon.objTenderCareSystemContainer.CommandTimeout = 180;
        //    ObjectResult<Entities.vwCartLocationWithDay> objResult =
        //        objCon.objTenderCareSystemContainer.RptCartHistorySelect(
        //        fromDate, toDate, cartID);
            
        //    return objResult.ToList<Entities.vwCartLocationWithDay>();           
        //}

        /// <summary>
        /// Function gets cart histroy data and converts it to datatable
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By : Suvarna S.    Date : 27-September-2011
        /// Mod Reason  : Changes in entity name vwCartLocation to vwCartLocationWithDay
        /// Modified by : Ravi K        Date: 15th Apr 2014
        /// Remarks: changed the accessing view to acceess the sp to improve the retrieval speed.
        /// 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="cartID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartHistoryInformation(
            DateTime fromDate, DateTime toDate, int cartID)
        {
            //List<Entities.vwCartLocationWithDay> objCartLocation =
            //    new List<Entities.vwCartLocationWithDay>();
            //objCartLocation = CartLocationSelect(fromDate, toDate, cartID);
            List<Entities.RptCartHistorySelect_Modified_Result> objCartLocation =
                new List<Entities.RptCartHistorySelect_Modified_Result>();
            objCartLocation = CartLocationSelect(fromDate, toDate, cartID);
            DataTable dtCartHistoryDetails = new DataTable();

            if ((objCartLocation != null) && (objCartLocation.Count > 0))
            {
                dtCartHistoryDetails = Classes.Common.ListToDataTable(objCartLocation);
            }

            return dtCartHistoryDetails;
        }

        /// <summary>
        /// Function gets data form EDM for cart history report for manually transferred carts
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>     
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="weighmasterID">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwCartLocationManualTransfer> CartLocationManualTransferSelect(
            DateTime fromDate, DateTime toDate, int weighmasterID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCartLocationManualTransfer> objResult =
                objCon.objTenderCareSystemContainer.RptCartLocationManualTransfer(
                fromDate, toDate, weighmasterID);

            return objResult.ToList<Entities.vwCartLocationManualTransfer>();
        }

        /// <summary>
        /// Function gets data form EDM for cart history report for manually transferred carts
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <param name="weighMasterID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartLocationManualTransferInformation(DateTime fromDate
            , DateTime toDate, int weighMasterID)
        {
            List<Entities.vwCartLocationManualTransfer> objCartLocation =
                new List<Entities.vwCartLocationManualTransfer>();
            objCartLocation = CartLocationManualTransferSelect(fromDate, toDate, weighMasterID);

            DataTable dtCartHistoryDetails = new DataTable();

            if ((objCartLocation != null) && (objCartLocation.Count > 0))
            {
                dtCartHistoryDetails = Classes.Common.ListToDataTable(objCartLocation);
            }

            return dtCartHistoryDetails;
        }

        /// <summary>
        /// Function gets data form EDM for cart history report for manually transferred carts
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>     
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.vwCartLocationManualTransfer> CartLocationManualTransferSelectForDate(
            DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCartLocationManualTransfer> objResult =
                objCon.objTenderCareSystemContainer.RptCartLocationManualTransferForDate(
                fromDate, toDate);

            return objResult.ToList<Entities.vwCartLocationManualTransfer>();
        }

        /// <summary>
        /// Function gets data form EDM for cart history report for manually transferred carts
        /// Created By  : Suvarna S.    Date : 29-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartLocationManualTransferInformationForDate(
            DateTime fromDate, DateTime toDate)
        {
            List<Entities.vwCartLocationManualTransfer> objCartLocation =
                new List<Entities.vwCartLocationManualTransfer>();
            objCartLocation = CartLocationManualTransferSelectForDate(fromDate, toDate);

            DataTable dtCartHistoryDetails = new DataTable();

            if ((objCartLocation != null) && (objCartLocation.Count > 0))
            {
                dtCartHistoryDetails = Classes.Common.ListToDataTable(objCartLocation);
            }

            return dtCartHistoryDetails;
        }

        /// <summary>
        /// Function gets cart tracking data and converts it to datatable
        /// Created By  : Ravi K.    Date : 05th Dec 2013
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>      
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetCartTrackingWithAgingInformation(DateTime fromDate, DateTime toDate, int customerID)
        {
            List<Entities.RptCartTrackingWithAgingDetails> objCartTrackingView =
                new List<Entities.RptCartTrackingWithAgingDetails>();
            objCartTrackingView = CartTrackingWithAgingSelect(fromDate, toDate, customerID);

            DataTable dtCartTrackingDetails = new DataTable();

            if ((objCartTrackingView != null) && (objCartTrackingView.Count > 0))
            {
                dtCartTrackingDetails = Classes.Common.ListToDataTable(objCartTrackingView);
            }

            return dtCartTrackingDetails;
        }

        /// <summary>
        /// Function gets data form EDM for cart tracking report
        /// Created By  : Ravi K.    Date : 05-Dec-2013
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="fromDate">For filter</param>
        /// <param name="toDate">For filter</param>
        /// <returns>List entity</returns>
        public static List<Entities.RptCartTrackingWithAgingDetails> CartTrackingWithAgingSelect(
            DateTime fromDate, DateTime toDate, int customerID)
        {
            ConnectionString objCon = new ConnectionString();
            //objCon.objTenderCareSystemContainer.CommandTimeout = 180;
            ObjectResult<Entities.RptCartTrackingWithAgingDetails> objResult =
                objCon.objTenderCareSystemContainer.RptCartTrackingWithAgingDetails(
                fromDate, toDate, customerID);

            return objResult.ToList<Entities.RptCartTrackingWithAgingDetails>();
        }

        /// <summary>
        /// Created by: Ravi K      Date:11th Dec 2013
        /// Remarks: Fetches the details to be displayed for CartsbyLocation
        ///          Report.
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="customerID"></param>
        /// <returns></returns>
        public static DataTable GetCartLocationAgingSummary(DateTime fromDate, DateTime toDate)
        {
            List<Entities.RptCartTrackingByLocationAgedSummary> objCartTrackingView =
                new List<Entities.RptCartTrackingByLocationAgedSummary>();
            objCartTrackingView = GetCartLocationAgingCountSummary(fromDate, toDate);

            DataTable dtCartTrackingDetails = new DataTable();

            if ((objCartTrackingView != null) && (objCartTrackingView.Count > 0))
            {
                dtCartTrackingDetails = Classes.Common.ListToDataTable(objCartTrackingView);
            }

            return dtCartTrackingDetails;
        }

        /// <summary>
        /// Created by: Ravi K      Date:11th Dec 2013
        /// Remarks: Fetches the details to be displayed for CartsbyLocation
        ///          Report Counts from edmx file.
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="customerID"></param>
        /// <returns></returns>
        public static List<Entities.RptCartTrackingByLocationAgedSummary> GetCartLocationAgingCountSummary(
           DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.RptCartTrackingByLocationAgedSummary> objResult =
                objCon.objTenderCareSystemContainer.RptCartTrackingByLocationAgedSummary(
                fromDate, toDate);

            return objResult.ToList<Entities.RptCartTrackingByLocationAgedSummary>();
        }

        public static DataTable GetHangerTrackingWithAgingInformation(DateTime fromDate, DateTime toDate, int customerID)
        {
            DataTable dtCartTrackingDetails = new DataTable();

           
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("RpHangerTrackingWithAgingDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                    cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dtCartTrackingDetails);
                    }
                }
            
          

            return dtCartTrackingDetails;
        }

        public static DataTable GetHangerTrackingData(DateTime fromDate, DateTime toDate, int customerID)
        {
            DataTable dtCartTrackingDetails = new DataTable();


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("RpHangerTrackingData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = fromDate;
                cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;
                cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dtCartTrackingDetails);
                }
            }



            return dtCartTrackingDetails;
        }


        #endregion Functions
    }
}