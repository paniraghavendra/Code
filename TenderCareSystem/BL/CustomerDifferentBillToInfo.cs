using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;

namespace TenderCareSystem.BL
{
    public static class CustomerDifferentBillToInfo
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM for different bill to info
        /// for provided customer and division id
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="customerID">For filter</param>
        /// <param name="customerDivisionID">For filter</param>
        /// <returns>List entity</returns>         
        private static List<Entities.CustomerDifferentBillToInfo> 
            SelectCustomerDifferentBillToInfo(
            int customerID, int customerDivisionID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDifferentBillToInfo> objResult =
                objCon.objTenderCareSystemContainer.CustomerDifferentBillToInfoSelect(
                customerID, customerDivisionID);

            return objResult.ToList<Entities.CustomerDifferentBillToInfo>();
        }

        /// <summary>
        /// Function gets data from customer diff bill to info list object 
        /// and adds it into datatable
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="customerID">For filter</param>
        /// <param name="customerDivisionID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable CustomerDifferentBillToInfoSelect(
            int customerID, int customerDivisionID)
        {
            DataTable dtCustBillToInfo = new DataTable();

            List<Entities.CustomerDifferentBillToInfo> objCustomerDifferentBillToInfo =
                new List<Entities.CustomerDifferentBillToInfo>();
            objCustomerDifferentBillToInfo = 
                SelectCustomerDifferentBillToInfo(customerID, customerDivisionID);

            if (objCustomerDifferentBillToInfo != null)
            {
                dtCustBillToInfo = Classes.Common.ListToDataTable(objCustomerDifferentBillToInfo);
            }

            return dtCustBillToInfo;
        }

        /// <summary>
        /// Function Inserts record in CustomerDifferentBillToInfo table
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objCustomerDifferentBillToInfo">To insert into database</param>
        /// <returns>Last inserted customer diff bill to info ID</returns>
        public static int CustomerDifferentBillToInfoInsert(
            Entities.CustomerDifferentBillToInfo objCustomerDifferentBillToInfo)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDifferentBillToInfoInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.CustomerDifferentBillToInfoInsert(
                  objCustomerDifferentBillToInfo.CustomerID
                , objCustomerDifferentBillToInfo.CustomerDivisionID
                , objCustomerDifferentBillToInfo.BillToName
                , objCustomerDifferentBillToInfo.AddLine1
                , objCustomerDifferentBillToInfo.AddLine2
                , objCustomerDifferentBillToInfo.City1
                , objCustomerDifferentBillToInfo.State1
                , objCustomerDifferentBillToInfo.ZipCode1
                , objCustomerDifferentBillToInfo.AttentionTo
                , objCustomerDifferentBillToInfo.Email
                , objCustomerDifferentBillToInfo.ContactNumber3
                , objCustomerDifferentBillToInfo.ContactNumber4
                , objCustomerDifferentBillToInfo.CreatedBy
                , objCustomerDifferentBillToInfo.CreatedDate
                );

            objCustomerDifferentBillToInfo.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return Convert.ToInt32(objCustomerDifferentBillToInfo.ID);
        }

        /// <summary>
        /// Function updates record in CustomerDifferentBillToInfo table
        /// Created By  : Suvarna S.    Date : 30-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objCustomerDifferentBillToInfo">To update into database</param>
        public static void CustomerDifferentBillToInfoUpdate(
            Entities.CustomerDifferentBillToInfo objCustomerDifferentBillToInfo)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CustomerDifferentBillToInfoUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.CustomerDifferentBillToInfoUpdate(
                  objCustomerDifferentBillToInfo.CustomerID
                , objCustomerDifferentBillToInfo.CustomerDivisionID
                , objCustomerDifferentBillToInfo.BillToName
                , objCustomerDifferentBillToInfo.AddLine1
                , objCustomerDifferentBillToInfo.AddLine2
                , objCustomerDifferentBillToInfo.City1
                , objCustomerDifferentBillToInfo.State1
                , objCustomerDifferentBillToInfo.ZipCode1
                , objCustomerDifferentBillToInfo.AttentionTo
                , objCustomerDifferentBillToInfo.Email
                , objCustomerDifferentBillToInfo.ContactNumber3
                , objCustomerDifferentBillToInfo.ContactNumber4
                , objCustomerDifferentBillToInfo.ModifiedBy
                , objCustomerDifferentBillToInfo.ModifiedDate
                );
        }

        #endregion Functions
    }
}