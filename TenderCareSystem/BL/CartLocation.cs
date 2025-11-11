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
    public static class CartLocation
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for cart location
        /// Created By  : Suvarna S.    Date : 26-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="cartID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.CartLocation> CartLocationSelect(int cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartLocation> objResult =
                objCon.objTenderCareSystemContainer.CartLocationTableSelect(cartID);

            return objResult.ToList<Entities.CartLocation>();
        }

        /// <summary>
        /// Function Inserts recored in CartLocation table
        /// Created By  : Suvarna S.    Date : 26-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="cartLocation">An entity object to insert into database</param>
        /// <returns>Last inserted Cart Location ID</returns>  
        /// </summary>
        public static int CartLocationInsert(Entities.CartLocation objCartLocation, string eventOption)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartLocationInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.CartLocationInsert(
                  objCartLocation.MachineRedableCartID
                , objCartLocation.HumanRedableCartID, objCartLocation.Location
                , objCartLocation.CustomerIDTo, objCartLocation.CustomerIDFrom
                , objCartLocation.Date, objCartLocation.TimeHrs, objCartLocation.TimeMins
                , objCartLocation.TimeAmPm, eventOption, objCartLocation.TransferID, objCartLocation.UserID
                , objCartLocation.WeighmasterID, objCartLocation.DriverID);

            objCartLocation.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CartLocation, VC.ToString(objCartLocation.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objCartLocation.ID);
        }

        /// <summary>
        /// Function gets cart location
        /// Created By  : Suvarna S.    Date : 26-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cartId">for filter</param>
        /// <returns>int array</returns>
        public static int[] GetCartLocation(int cartID)
        {
            List<Entities.CartLocation> objCartLocation = new List<Entities.CartLocation>();
            objCartLocation = CartLocationSelect(cartID);
            
            int[] cartInfo = new int [2];

            if ((objCartLocation != null) && (objCartLocation.Count > 0))
            {
                cartInfo[0] = VC.ToInt32(objCartLocation.FirstOrDefault().Location);
                cartInfo[1] = VC.ToInt32(objCartLocation.FirstOrDefault().CustomerIDTo);
            }

            return cartInfo;
        }

        /// <summary>
        /// Function gets max transfer number
        /// Created By  : Suvarna S.    Date : 27-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <returns>List</returns>
        public static List<Entities.vwGetMaxManualTransferNumber> vwGetMaxManualTransferNumber()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwGetMaxManualTransferNumber> objResult =
                objCon.objTenderCareSystemContainer.GetMaxManualTransferNumber();

            return objResult.ToList<Entities.vwGetMaxManualTransferNumber>();
        }

        /// <summary>
        /// Function gets max transfer number
        /// Created By  : Suvarna S.    Date : 27-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <returns>string</returns>
        public static string GetMaxManualTransferNumber()
        {
            List<Entities.vwGetMaxManualTransferNumber> objCartLocation
                = new List<Entities.vwGetMaxManualTransferNumber>();
            objCartLocation = vwGetMaxManualTransferNumber();

            DataTable dtTransferNumber = Classes.Common.ListToDataTable(objCartLocation);

            string transferNumber = string.Empty;

            int trNumber = 0;

            if ((dtTransferNumber != null) && (dtTransferNumber.Rows.Count > 0))
            {
                transferNumber = VC.ToString(dtTransferNumber.Rows[0]["TransferID"]);
                trNumber = VC.ToInt32(transferNumber) + 1;

                string trnNumber = string.Empty;

                int trLength = VC.ToString(trNumber).Length;

                if (trLength < 7)
                {
                    while(trLength != 7)
                    {
                        if (string.IsNullOrEmpty(trnNumber))
                        {
                            trnNumber = VC.ToString(trNumber);
                        }
                        else
                        {
                            trnNumber = "0" + trnNumber;
                        }
                        trLength++;
                    }
                }

                transferNumber = "DX-" + VC.ToString(trnNumber);
            }
            else
            {
                transferNumber = "DX-000001";
            }

            return transferNumber;
        }



        /// <summary>
        /// Function gets max CSR number from CSR table 
        /// Created By  : Umesh W.    Date : 12-Mar-2023
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max csr number</returns>  
        /// </summary>
        public static string GetNextDirectTransferNumber()
        {
            DataTable dt = new DataTable();
            string DirectTransferNumberNew = string.Empty;
            ConnectionString objCon = new ConnectionString();

            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            using (SqlCommand cmd = new SqlCommand("GetMaxDirectTransferNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                int MaxDirectTransferRNumber = Convert.ToInt32(dt.Rows[0]["MaxDirectTransferNumber"]);

                MaxDirectTransferRNumber = MaxDirectTransferRNumber + 1;


                string result = MaxDirectTransferRNumber.ToString("D6");
                DirectTransferNumberNew = "DX-" + result;

            }


            return DirectTransferNumberNew;
        }


        /// <summary>
        /// Function saves the direct transfer entry 
        /// Created By  : Umesh W.    Date : 13-Oct-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <returns>string</returns>
        public static bool DirectTransfersCartInsert(string DirectTransferNumber, int HumanRedableCartID, int Location, int CustomerIDTo, int CustomerIDFrom,
                 DateTime TransferDate, int TimeHrs, int TimeMins, string TimeAmPm, string Event, int UserID, int WeighmasterID, int DriverID, int TruckNumber,string deliveryTimeHH,string deliveryTimeMM, string pickUpTimeHH, string pickUpTimeMM,
                 string PickupDate, string DeliveryDate)
        {
          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("DirectTransfersCartInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = HumanRedableCartID;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = Location;
                    cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = CustomerIDTo;
                    cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = CustomerIDFrom;
                    cmd.Parameters.Add("@TransferDate", SqlDbType.VarChar).Value = TransferDate;
                    cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = TimeHrs;
                    cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = TimeMins;
                    cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = TimeAmPm;
                    cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = Event;
                    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID;
                    cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = WeighmasterID;
                    cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = DriverID;
                    cmd.Parameters.Add("@TruckNumber", SqlDbType.VarChar).Value = TruckNumber;
                    cmd.Parameters.Add("@DeliveryTimeHH", SqlDbType.VarChar).Value = deliveryTimeHH;
                    cmd.Parameters.Add("@DeliveryTimeMM", SqlDbType.VarChar).Value = deliveryTimeMM;
                    cmd.Parameters.Add("@PickUpTimeHH", SqlDbType.VarChar).Value = pickUpTimeHH;
                    cmd.Parameters.Add("@PickUpTimeMM", SqlDbType.VarChar).Value = pickUpTimeMM;
                    cmd.Parameters.Add("@PickUpDate", SqlDbType.VarChar).Value = PickupDate;
                    cmd.Parameters.Add("@DeliveryDate", SqlDbType.VarChar).Value = DeliveryDate;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                return true;
           
        }


        public static void DirectTransferCartIdsInsert(string DirectTransferNumber, int HumanRedableCartID)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("DirectTransfersCartIdsInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = HumanRedableCartID;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function get the direct transfer entry 
        /// Created By  : Umesh W.    Date : 17-Oct-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>      
        /// <returns>string</returns>
        public static DataTable GetDirectTransferDataForDM(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();
           
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetDirectTransferDataForDM", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                   using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
                return dt;           
        }

        public static DataTable GetDirectTransferDataForPU(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferDataForPU", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static string GetRecentLocationOfCart(int CartId )
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetRecentLocationOfCart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = CartId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["CustomerNameTo"].ToString();
            }
            else
            {
                return "Plant";
            }
            
        }

        public static string GetRecentLocationOfCartWithCustId(int CartId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetRecentLocationOfCartWithCustId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = CartId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0]["CustomerIDTo"].ToString();
            }

            return "0";
        }

        public static DataTable GetDirectTransferReceiptData(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferReceiptData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }
        public static DataTable GetDirectTransferDeliveryReceipts(DateTime dtFromDate, DateTime dtToDate, string filter)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferDeliveryReceipts", con))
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
            return dt;
        }

        public static DataTable GetDirectTransferPickupReceipts()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferPickupReceipts", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }
        public static DataTable GetDirectTransferPickupReceipts(DateTime StartDtTime, DateTime EndDtTime)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferPickupForPeriod", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@StartDtTime", SqlDbType.VarChar).Value = StartDtTime;
                cmd.Parameters.Add("@EndDtTime", SqlDbType.VarChar).Value = EndDtTime;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDirectTransferReceiptDataForPU(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferReceiptDataForPU", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDirectTransferDeliveryReceiptsHeader(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferDeliveryReceiptsHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DXNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDirectTransfersDeliveryCartIds(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransfersDeliveryCartIds", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DirectTransferNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDirectTransferPickupReceiptsHeader(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferPickupReceiptsHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static DataTable GetDirectTransferPickupReceiptsDetail(string DirectTransferNumber)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetDirectTransferPickupReceiptsDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = DirectTransferNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static string  DeleteCartLastLocationByManifestNumber(string manifestNumber)
        {
            string LastLocationId = string.Empty;
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartLocationByManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manifestNumber;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                LastLocationId = dt.Rows[0]["CustomerIDFrom"].ToString();
            }

            return LastLocationId;
        }

        public static void HangerLocationInsert(Entities.CartLocation objCartLocation)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("HangerLocationInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = objCartLocation.MachineRedableCartID;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = objCartLocation.HumanRedableCartID;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = objCartLocation.Location;
                    cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = objCartLocation.CustomerIDTo;
                    cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = objCartLocation.CustomerIDFrom;
                    cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = objCartLocation.Date;
                    cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = objCartLocation.TimeHrs;
                    cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = objCartLocation.TimeMins;
                    cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = objCartLocation.TimeAmPm;
                    cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = objCartLocation.Event;
                    cmd.Parameters.Add("@TransferID", SqlDbType.VarChar).Value = objCartLocation.TransferID;
                    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = objCartLocation.UserID;
                    cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = objCartLocation.WeighmasterID;
                    cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = objCartLocation.DriverID;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Functions


    }
}