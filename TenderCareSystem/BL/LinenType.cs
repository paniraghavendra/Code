using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace TenderCareSystem.BL
{
    public static class LinenType
    {
        #region Functions

        /// <summary>
        /// Function gets data form enum and converts it into datatable
        /// Created By  : Suvarna S.    Date : 25-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>DataTable</returns>
        public static DataTable GetLinenTypes()
        {
            Array strEnumValues = Enum.GetValues(typeof(Enums.LinenTypeEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtLinenTypes = new DataTable();
            dtLinenTypes.Columns.Add("ID");
            dtLinenTypes.Columns.Add("Type");

            int i = 1;
            foreach (Enums.LinenTypeEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtLinenTypes.NewRow();

                    dtRow["ID"] = i;
                    dtRow["Type"] = strSplitString;
                    dtLinenTypes.Rows.Add(dtRow);

                    i++;
                }
            }

            return dtLinenTypes;
        }


      
        public static DataTable GetLinenTypesForCartPacker()
        {
            Array strEnumValues = Enum.GetValues(typeof(Enums.LinenTypeEnum));

            DataTable dtLinenTypes = new DataTable();
            dtLinenTypes.Columns.Add("ID", typeof(int));
            dtLinenTypes.Columns.Add("Type", typeof(string));

            int i = 1;
            foreach (Enums.LinenTypeEnum value in strEnumValues)
            {
                if (value == Enums.LinenTypeEnum.Circulating || value == Enums.LinenTypeEnum.Not_Our_Linen ||
                    value == Enums.LinenTypeEnum.Quality || value == Enums.LinenTypeEnum.Stained ||
                    value == Enums.LinenTypeEnum.Audit || value == Enums.LinenTypeEnum.Discards)
                {
                    continue; // Skip excluded values
                }

                string strSplitString = Classes.Common.SplitString(value.ToString());

                if (!string.IsNullOrWhiteSpace(strSplitString))
                {
                    DataRow dtRow = dtLinenTypes.NewRow();
                    dtRow["ID"] = i++;
                    dtRow["Type"] = strSplitString;
                    dtLinenTypes.Rows.Add(dtRow);
                }
            }

            return dtLinenTypes;
        }

        #endregion Functions
    }
}