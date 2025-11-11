using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class Department
    {
        /// <summary>
        /// Funcation will fill department dropdown box
        /// Created By  : Suvarna S.    Date : 05-March-2012
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDepartmentCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            //Array strEnumValues = Enum.GetValues(typeof(Department));

            //StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            //DataTable dtCart = new DataTable();
            //dtCart.Columns.Add("Id");
            //dtCart.Columns.Add("Name");

            //int i = 1;
            //foreach (CartLocationEnum value in strEnumValues)
            //{
            //    string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

            //    if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
            //    {
            //        DataRow dtRow = dtCart.NewRow();

            //        dtRow["Id"] = i;
            //        dtRow["Name"] = strSplitString;
            //        dtCart.Rows.Add(dtRow);

            //        i++;
            //    }
            //}

            //DataView dtView = dtCart.DefaultView;
            //dtView.Sort = "Name";
            //dtCart = dtView.ToTable();

            //if (needFirstRecord)
            //{
            //    DataRow row = dtCart.NewRow();

            //    row["Id"] = 1;
            //    row["Name"] = "<" + VC.ToString(val) + ">";

            //    dtCart.Rows.InsertAt(row, 0);
            //}

            //if (dtCart.Rows.Count > 0)
            //{
            //    cbox.DataSource = dtCart;
            //    cbox.ValueMember = "Id";
            //    cbox.DisplayMember = "Name";

            //    if (cbox.Items.Count > 0)
            //    {
            //        cbox.SelectedIndex = 0;
            //    }
            //}

            return cbox;
        }
    }
}
