using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using TenderCareSystem.BL;

namespace TenderCareSystem.Classes
{
    /// <summary>
    /// 
    /// </summary>
    class CustomerCommon
    {
      #region Functions
        public static string CustomerDifferentBillInfo(int customerID,int divisionID)
        {
            DataTable dtDiffBillToInfo = BL.CustomerDifferentBillToInfo.
                               CustomerDifferentBillToInfoSelect(customerID,
                               divisionID);
            string customerName = string.Empty;

            if ((dtDiffBillToInfo != null) && (dtDiffBillToInfo.Rows.Count > 0))
            {
                if (!string.IsNullOrEmpty(Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"])))
                {
                    foreach (DataRow dtRow in dtDiffBillToInfo.Rows)
                    {
                        customerName =Convert.ToString(dtDiffBillToInfo.Rows[0]["BillToName"]);
                    }
                }
            }

            return customerName;
        }
        #endregion Functions
    }
}
