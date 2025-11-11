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
    public static class User
    {
        #region Variables
        private static string activeForm = string.Empty;
        //private static int prevSelectedID = 0;
        private static bool isPrevSelectedIdDifferent = false;

        public static string ActiveForm
        {
            set 
            {
                activeForm = value;
            }

            get
            {
                return activeForm;
            }
        }

        //public static int PrevSelectedID
        //{
        //    set
        //    {
        //        prevSelectedID = value;
        //    }

        //    get
        //    {
        //        return prevSelectedID;
        //    }
        //}

        #endregion Variables
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        /// </summary>
        public static List<Entities.User> UserSelect(int Status)
        {           
            ConnectionString objCon = new ConnectionString();            
            ObjectResult<Entities.User> objResult = objCon.objTenderCareSystemContainer.UserSelect(Status);
            return objResult.ToList<Entities.User>();           
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        /// </summary>
        public static List<Entities.UserPermission> UserPermissionSelect(int userID)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.UserPermission> objResult = 
                objCon.objTenderCareSystemContainer.UserPermissionSelect(userID);
            return objResult.ToList<Entities.UserPermission>();
        }

        /// <summary>
        /// Funcation fills user type drop down box       
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        /// </summary>
        public static CustomControls.CustomComboBox FillUserTypeComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            Array strEnumValues = Enum.GetValues(typeof(UserTypeEnum));

            if (strEnumValues.Length > 0)
            {
                StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (UserTypeEnum value in strEnumValues)
                {
                    string strSplitString = Classes.Common.SplitString(Convert.ToString(value));
                    if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                    {
                        DataRow dtRow = dtUser.NewRow();

                        dtRow["ID"] = i;
                        dtRow["UserType"] = strSplitString;
                        dtUser.Rows.Add(dtRow);

                        i++;
                    }
                }

                DataView dtView = dtUser.DefaultView;
                dtView.Sort = "UserType";
                dtUser = dtView.ToTable();

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 1;
                    row["UserType"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "UserType";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }
            return cbox;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 07-Apr-2011
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <param name="asemblyVersion">For filter</param>
        /// <returns>List entity</returns> 
        /// </summary>
        public static List<Entities.DatabaseVersion> DatabaseVersionSelect(string asemblyVersion)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.DatabaseVersion> objResult = 
                objCon.objTenderCareSystemContainer.DatabaseVersionsSelect(asemblyVersion);
            return objResult.ToList<Entities.DatabaseVersion>();
        }
        
        /// <summary>
        /// Function gets data form EDM DatabaseVersionSelect 
        /// and returns true /false if the assembly versoin matches.
        /// Created By  : Suvarna S.    Date : 07-Apr-2011
        /// Modified By :               Date :       
        /// </summary>
        /// <param name="asemblyVersion">Current assembly version</param>
        /// <returns>bool</returns>
        public static string GetDatabaseVersion(string asemblyVersion)
        {
            List<Entities.DatabaseVersion> objDatabaseVersion = new List<Entities.DatabaseVersion>();
            objDatabaseVersion = DatabaseVersionSelect(asemblyVersion);
            
            string assemblyVersion = string.Empty;

            if ((objDatabaseVersion != null) && (objDatabaseVersion.Count > 0))
            {
                assemblyVersion = VC.ToString(objDatabaseVersion[0].Version);
            }
           
            return assemblyVersion;
        }

        /// <summary>
        /// Function gets username for provided id
        /// Created By  : Suvarna S.    Date : 13-Apr-2011
        /// Modified By : Suvarna S.    Date : 17-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="userID">For filter</param>
        /// <returns>string</returns>
        public static string GetUsername(int userID)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            string strUsername = string.Empty;

            if ((objUser != null) && (objUser.Count > 0))
            {
                Entities.User objUserSingle = objUser.Find(
                        delegate(Entities.User usr)
                        {
                            return usr.ID == userID;
                        }
                        );

                if (objUserSingle != null)
                {
                    strUsername = objUserSingle.Username;
                }
            }

            return strUsername;
        }

        /// <summary>
        /// Function fills user combobox for wm and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 16-May-2011
        /// Modified By : Suvarna S.    Date : 06-July-2011
        /// Mod Reason  : Commented usertype check line
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserComboboxForWM(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        if ((!value.NotDriverNorWM) && (value.ID > 0))
                        {
                            DataRow dtRow = dtUser.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["User"] = value.Name;
                            dtRow["UserType"] = value.UserType;         
                            dtUser.Rows.Add(dtRow);

                            i++;
                        }
                    }
                }

                DataRow[] rows = dtUser.Select("UserType = " + TenderCareSystem.Forms.TenderCareInformationSystemForm.UserType);

                if (rows.Length == 0)
                {
                    DataRow dtRow = dtUser.NewRow();

                    dtRow["ID"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                    dtRow["User"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;
                    dtUser.Rows.Add(dtRow);
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";                   

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                    if (cbox.Items.Count > 0)
                    {
                        //Added by Ravi K on 12th Sep 2013 to make the wm and driver name defaulted 
                        //to the logged in user. when the logged in user are considered to be the 
                        //default WM and Driver, this resulted in failure in display of the DM's and IS List
                        if (ActiveForm == "SoilInProcessing")
                        {
                            //Written by Ravi K 0n 30th Sep 2013 to fill the weighmaster on the basis of the 
                            //difference from that of the previous selected combo value.
                            if (!isPrevSelectedIdDifferent)
                            {
                                cbox.SelectedValue = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                            }
                        }
                        else
                        {
                            cbox.SelectedValue = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function fills user combobox for driver and sets it's selected index as 0
        /// Created By  : Suvarna S.    Date : 16-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserComboboxForDriver(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        if ((VC.ToInt32(value.UserType) == 7) || 
                            (VC.ToInt32(value.UserType) == 1) || 
                            (VC.ToInt32(value.UserType) == 2) ||
                            (VC.ToInt32(value.UserType) == 4))
                        {
                            if ((!value.NotDriverNorWM) && (value.ID > 0))
                            {
                                DataRow dtRow = dtUser.NewRow();

                                dtRow["ID"] = value.ID;
                                dtRow["User"] = value.Name;
                                dtRow["UserType"] = value.UserType;
                                dtUser.Rows.Add(dtRow);

                                i++;
                            }
                        }
                    }
                }

                DataRow[] rows = dtUser.Select("UserType = " + 
                    TenderCareSystem.Forms.TenderCareInformationSystemForm.UserType);
                if (rows.Length == 0)
                {
                    DataRow dtRow = dtUser.NewRow();

                    dtRow["ID"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                    dtRow["User"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;
                    dtUser.Rows.Add(dtRow);
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                    if (cbox.Items.Count > 0)
                    {
                        //Added by Ravi K on 12th Sep 2013 to make the wm and driver name defaulted 
                        //to the logged in user. when the logged in user are considered to be the 
                        //default WM and Driver, this resulted in failure in display of the DM's and IS List
                        if (ActiveForm == "SoilInProcessing")
                        {
                            if (!isPrevSelectedIdDifferent)
                            {
                                cbox.SelectedValue = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                            }
                        }
                        else
                        {
                            cbox.SelectedValue = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function fills user combobox for helper and sets it's selected index as 0
        /// Created By  : Umesh W.    Date : 19-July-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserComboboxForHelper(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        if ((VC.ToInt32(value.UserType) == 7) ||
                           (VC.ToInt32(value.UserType) == 1) ||
                           (VC.ToInt32(value.UserType) == 2) ||
                           (VC.ToInt32(value.UserType) == 4) ||
                           (VC.ToInt32(value.UserType) == 16)) 
                        {

                                DataRow dtRow = dtUser.NewRow();

                                dtRow["ID"] = value.ID;
                                dtRow["User"] = value.Name;
                                dtRow["UserType"] = value.UserType;
                                dtUser.Rows.Add(dtRow);

                                i++;
                            
                        }
                    }
                }


                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                }
            }

            return cbox;
        }

        /// <summary>
        /// Function fills user combobox for all users and sets it's selected index as 0
        /// Created By  : Umesh W.    Date : 18-March-2023
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserComboboxForAllUsers(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        //if ((VC.ToInt32(value.UserType) == 7) ||
                        //    (VC.ToInt32(value.UserType) == 1) ||
                        //    (VC.ToInt32(value.UserType) == 2) ||
                        //    (VC.ToInt32(value.UserType) == 4))
                        //{
                            if (value.ID > 0)
                            {
                                DataRow dtRow = dtUser.NewRow();

                                dtRow["ID"] = value.ID;
                                dtRow["User"] = value.Name;
                                dtRow["UserType"] = value.UserType;
                                dtUser.Rows.Add(dtRow);

                                i++;
                            }
                        //}
                    }
                }

                DataRow[] rows = dtUser.Select("UserType = " +
                    TenderCareSystem.Forms.TenderCareInformationSystemForm.UserType);
                if (rows.Length == 0)
                {
                    DataRow dtRow = dtUser.NewRow();

                    dtRow["ID"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                    dtRow["User"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;
                    dtUser.Rows.Add(dtRow);
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                    if (cbox.Items.Count > 0)
                    {
                        //Added by Ravi K on 12th Sep 2013 to make the wm and driver name defaulted 
                        //to the logged in user. when the logged in user are considered to be the 
                        //default WM and Driver, this resulted in failure in display of the DM's and IS List
                        if (ActiveForm == "SoilInProcessing")
                        {
                            if (!isPrevSelectedIdDifferent)
                            {
                                cbox.SelectedValue = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                            }
                        }
                        else
                        {
                            cbox.SelectedValue = 0;
                        }
                    }
                }
            }

            return cbox;
        }


        /// <summary>
        /// Function fills user combobox for wm and sets it's selected index as 0
        /// Created By  : Umesh W.   Date : 16-May-2011
        /// Modified By : Suvarna S.    Date : 06-July-2011
        /// Mod Reason  : Commented usertype check line
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserComboboxForTruck(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        if ((!value.NotDriverNorWM) && (value.ID > 0))
                        {
                            DataRow dtRow = dtUser.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["User"] = value.Name;
                            dtRow["UserType"] = value.UserType;
                            dtUser.Rows.Add(dtRow);

                            i++;
                        }
                    }
                }

                DataRow[] rows = dtUser.Select("UserType = " + TenderCareSystem.Forms.TenderCareInformationSystemForm.UserType);

                if (rows.Length == 0)
                {
                    DataRow dtRow = dtUser.NewRow();

                    dtRow["ID"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                    dtRow["User"] = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserName;
                    dtUser.Rows.Add(dtRow);
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                    if (cbox.Items.Count > 0)
                    {
                        //Added by Ravi K on 12th Sep 2013 to make the wm and driver name defaulted 
                        //to the logged in user. when the logged in user are considered to be the 
                        //default WM and Driver, this resulted in failure in display of the DM's and IS List
                        if (ActiveForm == "SoilInProcessing")
                        {
                            //Written by Ravi K 0n 30th Sep 2013 to fill the weighmaster on the basis of the 
                            //difference from that of the previous selected combo value.
                            if (!isPrevSelectedIdDifferent)
                            {
                                cbox.SelectedValue = TenderCareSystem.Forms.TenderCareInformationSystemForm.UserID;
                            }
                        }
                        else
                        {
                            cbox.SelectedValue = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 22-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary> 
        /// <param name="userID">for filter</param>
        /// <param name="flag">for filter</param>
        /// <returns>List entity</returns> 
        public static void UserUpdateLockedFlag(int userID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.UserUpdateLockedFlag(userID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 27-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>    
        public static List<Entities.User> UserSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.User> objResult =
                objCon.objTenderCareSystemContainer.UserSelectSingleID(id);
            return objResult.ToList<Entities.User>();
        }

        /// <summary>
        /// Function updates Logged on / out time
        /// Created By  : Suvarna S.    Date : 11-August-2011
        /// Modified By : Ravi K        Date : 20th Feb 2013
        /// Mod Reason  :  Removed Datettime Parameter as 
        ///                when Capturing Server Datetime while 
        ///                inserting entry, Logout times also need 
        ///                to captured as that of the Server.
        /// </summary>     
        /// <param name="userID">for filter</param>
        /// <param name="appVersion">for filter</param>
        /// <param name="flag">for filter</param>
        /// <param name="dtDateTime">for filter</param>
        /// <returns>List entity</returns> 
        public static void UserUpdateLoggedOnOutTime(int userID, string appVersion
            , bool flag)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserUpdateLoggedOnOutTime(
                userID, flag, appVersion);


            UpdateSystemNameFromThisPCFile(userID, Classes.Common.GetSystemNameFromThisPCFile());

        }

        public static string GetSystemNameFromUsers(int UserId)
        {
            string systemName = string.Empty;
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetSystemNameFromUsers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@id", SqlDbType.VarChar).Value = UserId;                
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
                if (dt.Rows.Count > 0)
                {
                    systemName = dt.Rows[0]["SystemName"].ToString();
                }

            }
            return systemName;
        }

       
        public static void UpdateSystemNameFromThisPCFile(int UserId, string systemName)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("UpdateSystemNameFromThisPCFile", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@id", SqlDbType.VarChar).Value = UserId;
                cmd.Parameters.Add("@systemName", SqlDbType.VarChar).Value = systemName;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        /// <summary>
        /// Function updates Logged out time
        /// Created By  : Suvarna S.    Date : 21-December-2011
        /// Modified By : Ravi K        Date : 20th Feb 2013
        /// Mod Reason  :  Removed Datettime Parameter as 
        ///                when Capturing Server Datetime while 
        ///                inserting entry, Logout times also need 
        ///                to captured as that of the Server.  
        /// </summary>     
        /// <param name="userID">for filter</param>
        /// <param name="appVersion">for filter</param>
        /// <param name="dtDateTime">for filter</param>
        /// <returns>int</returns> 
        public static int UserUpdateLoggedOnOutTime(int userID, string appVersion
            , DateTime dtDateTime)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.UserUpdateLastLoggedOnTime_Result> objResult =
               objCon.objTenderCareSystemContainer.UserUpdateLastLoggedOnTime(
               userID,dtDateTime, appVersion);

            int id = VC.ToInt32(objResult.FirstOrDefault().ID);

            return id;
        }

        /// <summary>
        /// Function fills user combobox with users for auditors
        /// Created By  : Suvarna S.    Date : 18-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillUserCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            int Status = 1;

            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            if ((objUser != null) && (objUser.Count > 0))
            {
                DataTable dtUser = new DataTable();
                dtUser.Columns.Add("ID");
                dtUser.Columns.Add("User");
                dtUser.Columns.Add("UserType");

                int i = 1;
                foreach (Entities.User value in objUser)
                {
                    if ((value.Name != null) && (value.Name.ToString().Trim() != string.Empty))
                    {
                        DataRow dtRow = dtUser.NewRow();

                        dtRow["ID"] = value.ID;
                        dtRow["User"] = value.Name;
                        dtRow["UserType"] = value.UserType;
                        dtUser.Rows.Add(dtRow);

                        i++;
                    }
                }

                if (needFirstRecord)
                {
                    DataRow row = dtUser.NewRow();

                    row["ID"] = 0;
                    row["User"] = "<" + VC.ToString(val) + ">";

                    dtUser.Rows.InsertAt(row, 0);
                }

                if ((dtUser != null) && (dtUser.Rows.Count > 0))
                {
                    cbox.DataSource = dtUser;
                    cbox.ValueMember = "ID";
                    cbox.DisplayMember = "User";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets username for provided id
        /// Created By  : Suvarna S.    Date : 18-Nov-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="userID">For filter</param>
        /// <returns>string</returns>
        public static string GetName(int userID)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            string strUsername = string.Empty;

            if ((objUser != null) && (objUser.Count > 0))
            {
                Entities.User objUserSingle = objUser.Find(
                        delegate(Entities.User usr)
                        {
                            return usr.ID == userID;
                        }
                        );

                if (objUserSingle != null)
                {
                    strUsername = objUserSingle.Name;
                }
            }

            return strUsername;
        }

        /// <summary>
        /// Function gets user id for provided name
        /// Created By  : Suvarna S.    Date : 18-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="name">For filter</param>
        /// <returns>int</returns>
        public static int GetUserIDByName(string name)
        {
            int Status = 1;
            List<Entities.User> objUser = new List<Entities.User>();
            objUser = UserSelect(Status);

            int id = 0;
            
            if ((objUser != null) && (objUser.Count > 0))
            {
                Entities.User objUserSingle = objUser.Find(
                        delegate(Entities.User usr)
                        {
                            return usr.Name == name;
                        }
                        );

                if (objUserSingle != null)
                {
                    id = objUserSingle.ID;
                }
            }

            return id;
        }

        /// <summary>
        /// Function updates Logged out time
        /// Created By  : Suvarna S.    Date : 13-Jan-2012
        /// Modified By : Ravi K        Date : 20th Feb 2013
        /// Mod Reason  :  Removed Datettime Parameter as 
        ///                when Capturing Server Datetime while 
        ///                inserting entry, Logout times also need 
        ///                to captured as that of the Server.
        /// </summary>     
        /// <param name="userID">for filter</param>
        /// <param name="dtDateTime">for filter</param>
        public static void UserUpdateLoggedOutTime(int userID)
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UserUpdateLoggedOutTime(
                userID);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void UserUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.UserUnlockAllTransactions();
        }

        /// <summary>
        /// added by: Ravi K  Date: 12th Sep 2013
        /// 
        /// </summary>
        /// <param name="activeForm"></param>
        public static void GetActiveForm(string presentActiveForm)
        {
            activeForm = presentActiveForm;
        }

        /// <summary>
        /// Added by: Ravi K        Date:30th Sep 2013
        /// Remarks: to capture the previd selected and 
        ///          change the filter to the new driver/WM selected
        ///          basing on the change in the selection in SR Screen.
        /// </summary>
        /// <param name="prevID"></param>
        public static bool GetPrevSelectedID(int prevID,int selectedID)
        {
            isPrevSelectedIdDifferent = false;
            if (selectedID != prevID)
            {
                isPrevSelectedIdDifferent = true;
            }            
            return isPrevSelectedIdDifferent;
        }


        internal static void UpdateUserEmailId(int userId, string emailid)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("SaveEmailIdsForSelectedUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@userId", SqlDbType.VarChar).Value = userId;
                    cmd.Parameters.Add("@emailId", SqlDbType.VarChar).Value = emailid;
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

        internal static string GetUserEmailId(int userId)
        {
            string emailId = string.Empty;
            DataTable dt = new DataTable();
          
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetEmailIdsForSelectedUser", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@userId", SqlDbType.VarChar).Value = userId;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }

                    return dt.Rows[0]["EmailId"].ToString();                  
                }
                                   
            
        }

        #endregion Functions


    }
}