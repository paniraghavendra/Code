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

namespace TenderCareSystem.BL
{
    class SoilReceivingCleanShipping
    {
        /// <summary>
        /// Written By: Ravi K      Date: 13th Nov 2013
        /// Remarks:    Executes the SoilCleanCorrelation SP to Retrieve the
        ///             Data with Net weights for Clean Shipping and Soil Receiving.
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="divisionID"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        public static DataTable SoilCleanCorrelationData(int customerID, int divisionID, DateTime fromDate, DateTime toDate)
        {

            List<Entities.RptSoilCleanCorrelationData> objRptSoilCleanCorrelation =
                new List<Entities.RptSoilCleanCorrelationData>();
            objRptSoilCleanCorrelation = RptSoilCleanCorrelation(customerID, divisionID, fromDate, toDate);

            DataTable dtIncomingSoilDetails = new DataTable();

            if ((objRptSoilCleanCorrelation != null)
                && (objRptSoilCleanCorrelation.Count > 0))
            {
                dtIncomingSoilDetails = Classes.Common.ListToDataTable(objRptSoilCleanCorrelation);
            }

            return dtIncomingSoilDetails;
        }

        /// <summary>
        /// Written By: Ravi K      Date: 13th Nov 2013
        /// Remarks:   Retrieves the Data for the SoilCleanCorrelation Report
        /// </summary>
        /// <param name="divisionID"></param>
        /// <param name="customerID"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        private static List<RptSoilCleanCorrelationData> RptSoilCleanCorrelation(int customerID,int divisionID, DateTime fromDate, DateTime toDate)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CommandTimeout = 3000;
            ObjectResult<Entities.RptSoilCleanCorrelationData> objResult =
                objCon.objTenderCareSystemContainer.RptSoilCleanCorrelationData(customerID, divisionID, fromDate, toDate);

            return objResult.ToList<Entities.RptSoilCleanCorrelationData>();
        }
    }
}
