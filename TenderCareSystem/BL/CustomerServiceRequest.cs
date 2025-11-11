using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public class CustomerServiceRequest
    {
        //commenting
        #region functions

        public static DataTable GetCustomerServiceRequests()
        {       
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestSelect", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        public static DataTable GetCustomerServiceRequestsSingle(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestSelectSingle", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar).Value = Id;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }


        public static DataTable GetCustomerServiceRequestEventSingle(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("GetCustomerServiceRequestEventSingle", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EventId", SqlDbType.VarChar).Value = Id;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        /// <summary>
        /// Function gets max CSR number from CSR table 
        /// Created By  : Umesh W.    Date : 12-Mar-2023
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>max csr number</returns>  
        /// </summary>
        public static string GetNextCSRNumber()
        {
            DataTable dt = new DataTable();
            string CSRNumberNew = string.Empty;
            ConnectionString objCon = new ConnectionString();

            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            using (SqlCommand cmd = new SqlCommand("GetMaxCSRNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                int MaxCSRNumber = Convert.ToInt32(dt.Rows[0]["MaxCSRNumber"]);

                MaxCSRNumber = MaxCSRNumber + 1;

                CSRNumberNew = "CSR-" + MaxCSRNumber.ToString();

            }
  

            return CSRNumberNew;
        }

        public static DataTable GetEventsList(string CSRNumber)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestEventsList", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }


        public static DataTable GetCSRMailDetails(string  CSRNumber)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("GetCSRMailDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        public static DataTable GetEventDetails(int EventID)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("GetEventDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EventId", SqlDbType.VarChar).Value = EventID;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        public static DataTable GetCSRHeaderDetails(string CSRNumber)
        {
            DataTable dt = new DataTable();
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());
                using (SqlCommand cmd = new SqlCommand("CustomerServiceRequestSelectSingleByCSRNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CSRNumber", SqlDbType.VarChar).Value = CSRNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt;
        }

        
        #endregion




    }
}
