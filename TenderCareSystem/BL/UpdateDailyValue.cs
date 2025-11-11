using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Objects;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class UpdateDailyValue
    {
        #region Functions

        /// <summary>
        /// Function Inserts record in UpdateDailyValue table
        /// Created By  : Suvarna S.    Date : 06-Jan-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objUpdateDailyValue">To insert into database</param>
        /// <returns>Last inserted Update Daily Value ID</returns>
        public static int UpdateDailyValueInsert(
            Entities.UpdateDailyValue objUpdateDailyValue)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UpdateDailyValueInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.UpdateDailyValueInsert(
                objUpdateDailyValue.DateTime, objUpdateDailyValue.Department
                , objUpdateDailyValue.Hours
                , TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID
                , DateTime.Now);

            objUpdateDailyValue.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objUpdateDailyValue.ID);
        }

        /// <summary>
        /// Funcation will create datatable for department enum 
        /// Created By  : Suvarna S.    Date : 06-Jan-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable GetDepartmentEnumDatatable()
        { 
            Array strEnumValues = Enum.GetValues(typeof(DepartmentEnum));
            
            DataTable dtDepartments = new DataTable();
            dtDepartments.Columns.Add("ID");
            dtDepartments.Columns.Add("Department");
            dtDepartments.Columns.Add("Hours");

            int i = 0;
            foreach (DepartmentEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));
                
                if ((strSplitString!= null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtDepartments.NewRow();

                    dtRow["ID"] = i;

                    if (strSplitString == Convert.ToString(Enums.DepartmentEnum.Fulldry))
                    {
                        dtRow["Department"] = "Full-dry";
                    }
                    else
                    {
                        dtRow["Department"] = strSplitString;
                    }

                    dtDepartments.Rows.Add(dtRow);

                    i++;
                }
            }

            return dtDepartments;
        }

        #endregion Functions
    }
}