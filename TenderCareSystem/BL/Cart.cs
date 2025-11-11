using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data;
using System.Text.RegularExpressions;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;
using TenderCareSystem.Forms;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;

namespace TenderCareSystem.BL
{
    public static class Cart
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.Cart> CartSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.Cart> objResult = objCon.objTenderCareSystemContainer.CartSelect();
            return objResult.ToList<Entities.Cart>();
        }

        /// <summary>
        /// Function checks for cart existance
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Made changes in filter condition while getting single record.
        /// </summary>
        /// <param name="cartId">for filter</param>
        /// <returns>bool</returns>
        public static bool CheckMachineRedableIDExists(string cartId)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            bool doesExists = false;

            if ((objCart != null) && (objCart.Count > 0))
            {
                Entities.Cart objCartSingle = objCart.Find(
                             delegate(Entities.Cart crt)
                             {
                                 return crt.MachineRedableCartID == cartId;
                             }
                             );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Function checks for cart existance
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cartId">for filter</param>
        /// <returns>bool</returns>
        public static bool CheckHumanRedableIDExists(int cartId)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            bool doesExists = false;

            if ((objCart != null) && (objCart.Count > 0))
            {
                Entities.Cart objCartSingle = objCart.Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartId;
                            }
                            );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Function gets location of cart ie. plant or customer
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cartId">For filter</param>
        /// <returns>CartLocationEnum</returns>
        public static CartLocationEnum GetLocation(int cartId)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = BL.Cart.CartSelect();

            CartLocationEnum location = CartLocationEnum.Plant;

            if ((objCart != null) && (objCart.Count > 0))
            {
                Entities.Cart objCartSingle = objCart.Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartId;
                            }
                            );

                if (objCartSingle != null)
                {
                    int loc = Convert.ToInt32(objCartSingle.Location);

                    switch (loc)
                    {
                        case 1:
                            location = CartLocationEnum.Customer;
                            break;

                        default:
                            location = CartLocationEnum.Plant;
                            break;
                    }
                }
                else
                {
                    location = CartLocationEnum.Plant;
                }
            }

            return location;
        }

        /// <summary>
        /// Function gets colors from cart color table
        /// Created By  : Suvarna S.    Date : 27-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.CartColor> CartColorSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<Entities.CartColor> objResult =
                objCon.objTenderCareSystemContainer.CartColorSelect();
            return objResult.ToList<Entities.CartColor>();
        }

        /// <summary>
        /// Funcation fills color drop down box   
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// Modified By : Suvarna S.    Date : 27-Sept-2011
        /// Mod Reason  : Filled color drop down from the colors 
        /// in cart color table instead of carts table
        /// </summary>
        /// <param name="cbox">Function will use this combobox 
        /// object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillColorComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.CartColor> objCartColor = new List<Entities.CartColor>();
            objCartColor = CartColorSelect();

            if ((objCartColor != null) && (objCartColor.Count > 0))
            {
                var objCartGroupBy =
                    objCartColor.GroupBy(c => c.Color.Trim(), (key, group) => group.First()).ToArray();

                if (objCartGroupBy != null)
                {
                    DataTable dtCart = new DataTable();
                    dtCart.Columns.Add("Id");
                    dtCart.Columns.Add("Color");
                    dtCart.Columns.Add("ColorVisual");

                    foreach (Entities.CartColor value in objCartGroupBy)
                    {
                        if ((value.Color != null) && (value.Color.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCart.NewRow();

                            dtRow["Id"] = value.ID;
                            dtRow["Color"] = value.Color;
                            dtRow["ColorVisual"] = value.ColorVisual;
                            dtCart.Rows.Add(dtRow);
                        }
                    }

                    DataView dtView = dtCart.DefaultView;
                    dtView.Sort = "Color";
                    dtCart = dtView.ToTable();

                    if (needFirstRecord)
                    {
                        DataRow row = dtCart.NewRow();

                        row["Id"] = 0;
                        row["Color"] = "<" + VC.ToString(val) + ">";
                        row["ColorVisual"] = "255,255,255";

                        dtCart.Rows.InsertAt(row, 0);
                    }

                    if ((dtCart != null) && (dtCart.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCart;
                        cbox.ValueMember = "Id";
                        cbox.DisplayMember = "Color";

                        if (cbox.Items.Count > 0)
                        {
                            cbox.SelectedIndex = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation fills manufa drop down box  
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillManufacturerComboBox(CustomControls.CustomComboBox cbox
            , bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            if ((objCart != null) && (objCart.Count > 0))
            {
                var objCartGroupBy = objCart.GroupBy(c => c.Manufacturer.Trim(), (key, group) => group.First()).ToArray();

                if (objCartGroupBy != null)
                {
                    DataTable dtCart = new DataTable();
                    dtCart.Columns.Add("ID");
                    dtCart.Columns.Add("Manufacturer");

                    int i = 2;
                    foreach (Entities.Cart value in objCartGroupBy)
                    {
                        if ((value.Manufacturer != null) &&
                            (value.Manufacturer.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCart.NewRow();

                            dtRow["ID"] = i;
                            dtRow["Manufacturer"] = value.Manufacturer;
                            dtCart.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    if (dtCart.Rows.Count > 0)
                    {
                        if (!needFirstRecord)
                        {
                            dtCart.Rows.RemoveAt(0);
                        }
                    }

                    DataView dtView = dtCart.DefaultView;
                    dtView.Sort = "Manufacturer";
                    dtCart = dtView.ToTable();

                    DataRow row = dtCart.NewRow();

                    row["ID"] = 1;
                    row["Manufacturer"] = "<" + VC.ToString(val) + ">";

                    dtCart.Rows.InsertAt(row, 0);

                    if ((dtCart != null) && (dtCart.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCart;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Manufacturer";

                        if (cbox.Items.Count > 0)
                        {
                            cbox.SelectedIndex = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Funcation will seperate enum values with blank spaces 
        /// and fill cart location combobox
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="cbox">Function will use this combobox object for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCartLocationCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            Array strEnumValues = Enum.GetValues(typeof(CartLocationEnum));

            StringBuilder newText = new StringBuilder(strEnumValues.Length * 2);
            DataTable dtCart = new DataTable();
            dtCart.Columns.Add("Id");
            dtCart.Columns.Add("Name");

            int i = 1;
            foreach (CartLocationEnum value in strEnumValues)
            {
                string strSplitString = Classes.Common.SplitString(Convert.ToString(value));

                if ((strSplitString != null) && (strSplitString.Trim() != string.Empty))
                {
                    DataRow dtRow = dtCart.NewRow();

                    dtRow["Id"] = i;
                    dtRow["Name"] = strSplitString;
                    dtCart.Rows.Add(dtRow);

                    i++;
                }
            }

            DataView dtView = dtCart.DefaultView;
            dtView.Sort = "Name";
            dtCart = dtView.ToTable();

            if (needFirstRecord)
            {
                DataRow row = dtCart.NewRow();

                row["Id"] = 1;
                row["Name"] = "<" + VC.ToString(val) + ">";

                dtCart.Rows.InsertAt(row, 0);
            }

            if (dtCart.Rows.Count > 0)
            {
                cbox.DataSource = dtCart;
                cbox.ValueMember = "Id";
                cbox.DisplayMember = "Name";

                if (cbox.Items.Count > 0)
                {
                    cbox.SelectedIndex = 0;
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function changes the cart location from customer to plant
        /// after providing appropriate password
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>
        /// <param name="humanReadableCartId">It is used to update into database</param>
        /// <param name="machineReadableCartId">It is used to update into database</param>
        /// <param name="passwordType">For filtering particular for particular password type</param>
        /// <param name="location">It is used to update into database</param>
        /// <param name="customerID">It is used to update into database</param>        
        /// <returns>DialogResult</returns>
        public static DialogResult ChangeLocationToCustomer(int humanReadableCartId
            , string machineReadableCartId, int passwordType, byte location, int customerID)
        {
            // Before changing location ask user to enter password
            PasswordForm objPasswordForm = new PasswordForm();
            objPasswordForm.ShowDialog();

            // Check whether the password entered is matching with stored password
            List<Entities.Password> objPassword = new List<Entities.Password>();
            objPassword = BL.Password.PasswordSelect();

            DialogResult drResult = new DialogResult();

            if ((objPassword != null) && (objPassword.Count > 0))
            {
                Entities.Password objPasswordSingle = objPassword.Find(
                            delegate(Entities.Password passwrd)
                            {
                                return passwrd.PasswordType == passwordType;
                            }
                            );

                if (objPasswordSingle != null)
                {
                    ConnectionString objCon = new ConnectionString();
                    objCon.objTenderCareSystemContainer.CartLocationUpdate
                        (humanReadableCartId, location, customerID);

                    drResult = Classes.Common.ConfirmMessageOK("Cart location updated successfully");
                }
                else
                {
                    Classes.Common.ShowMessage("Password does not match");
                }
            }

            return drResult;
        }

        /// <summary>
        /// Function changes the cart location from customer to plant
        /// after providing appropriate password
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : To check objects for null
        /// </summary>       
        /// <param name="humanReadableCartId">It is used to update into database</param>
        /// <param name="machineReadableCartId">It is used to update into database</param>
        /// <returns>DialogResult</returns>
        public static DialogResult ChangeLocationToPlant(
            int humanReadableCartId, string machineReadableCartId)
        {
            // Before changing location ask user to enter password
            PasswordForm objPasswordForm = new PasswordForm();
            objPasswordForm.ShowDialog();
            string strPass = objPasswordForm.Password;

            // Check whether the password entered is matching with stored password
            List<Entities.Password> objPassword = new List<Entities.Password>();
            objPassword = BL.Password.PasswordSelect();

            DialogResult drResult = new DialogResult();

            if ((objPassword != null) && (objPassword.Count > 0))
            {
                foreach (Entities.Password pwd in objPassword)
                {
                    if (pwd.PasswordType == 0)
                    {
                        // If password matches change the cart location to Plant
                        if (pwd.Password1.ToString() == strPass)
                        {
                            ConnectionString objCon = new ConnectionString();
                            objCon.objTenderCareSystemContainer.CartLocationUpdate
                                (humanReadableCartId, 1, 0);

                            drResult = Classes.Common.ConfirmMessageYesNoCancel(
                                "Cart location updated successfully! " +
                                "Do you want to send this cart for maintenance?");
                            break;
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Password does not match");
                        }
                    }
                }
            }

            return drResult;
        }

        /// <summary>
        /// Function gets data form EDM to select single cart
        /// Created By : Suvarna S.     Date : 30-Mar-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID"> This will be the cart id for which we need to fetch the information </param>
        /// <returns>List entity</returns>
        public static List<Entities.Cart> CartSelectSingle(int cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            return objResult.ToList<Entities.Cart>();
        }

        /// <summary>
        /// Function gets data form EDM to select single cart and returns its primary cust id
        /// Created By : Suvarna S.     Date : 20-Apr-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for 
        /// which we need to fetch the primary cust</param>        
        /// <returns>Primary cust id</returns>
        public static int GetPrimaryCustomerID(int cartID)
        {
            int primaryCustID = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    primaryCustID = VC.ToInt32(objCart.CustomerID);
                }
            }

            return primaryCustID;
        }

        /// <summary>
        /// Function gets data form EDM to select single cart and returns its color
        /// Created By : Suvarna S.     Date : 21-Apr-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for which we need to fetch the color</param>
        /// <returns>Color</returns>
        public static string GetCartColor(int cartID)
        {
            string cartColor = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    cartColor = VC.ToString(objCart.Color);
                }
            }

            return cartColor;
        }

        /// <summary>
        /// Function gets data form EDM to select single cart and returns its tare wt
        /// Created By : Suvarna S.     Date : 08-August-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for which we need to fetch the color</param>
        /// <returns>tare wt</returns>
        public static int GetCartTareWt(int cartID)
        {
            int cartTareWt = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    cartTareWt = VC.ToInt32(objCart.TareWeight);
                }
            }

            return cartTareWt;
        }

        /// <summary>
        /// Function gets data form EDM to select single cart details for provided machine readable cart id
        /// Created By : Suvarna S.     Date : 10-June-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID"> This will be the machine readable cart id 
        /// for which we need to fetch the information </param>        
        /// <returns>cart id</returns>
        public static int GetCartDetailsForMachineReadableCartID(string cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingleForMachineReadableCartID(cartID);

            int humanReadableCartID = 0;
            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.MachineRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    humanReadableCartID = VC.ToInt32(objCart.HumanRedableCartID);
                }
            }

            return humanReadableCartID;
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="cartID">For filter</param>
        /// <param name="flag">For filter</param>
        public static void CartUpdateLockedFlag(int cartID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CartUpdateLockedFlag(cartID, flag);
        }

        /// <summary>
        /// Function updates current cart location
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="humanReadableCartID"> For filter </param>
        /// <param name="location"> For filter </param>
        /// <param name="customerID"> For filter </param>
        public static void CartLocationUpdate(int humanReadableCartID
            , byte location, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartLocationUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.CartLocationUpdate(
                humanReadableCartID, location, customerID);
        }

        /// <summary>
        /// Function updates current cart location
        /// Created By  : Suvarna S.    Date : 08-August-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        /// <param name="humanReadableCartID"> For filter </param>
        /// <param name="location"> For filter </param>
        /// <param name="customerID"> For filter </param>
        public static void CartCurrentLocationUpdate(int humanReadableCartID
            , byte location, int customerID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartCurrentLocationUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.CartCurrentLocationUpdate(
                humanReadableCartID, location, customerID);
        }

        /// <summary>
        /// Funcation fills cart id drop down box   
        /// Created By  : Suvarna S.    Date : 08-August-2011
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
        public static CustomControls.CustomComboBox FillCartIDCombobox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            if ((objCart != null) && (objCart.Count > 0))
            {
                if (objCart != null)
                {
                    DataTable dtCart = new DataTable();
                    dtCart.Columns.Add("Id");
                    dtCart.Columns.Add("CartID");

                    int i = 2;
                    foreach (Entities.Cart value in objCart)
                    {
                        if ((value.HumanRedableCartID.ToString().Trim() != ""))
                        {
                            DataRow dtRow = dtCart.NewRow();

                            dtRow["Id"] = i;
                            dtRow["CartID"] = value.HumanRedableCartID;
                            dtCart.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    DataView dtView = dtCart.DefaultView;
                    dtView.Sort = "CartID";
                    dtCart = dtView.ToTable();

                    if (needFirstRecord)
                    {
                        DataRow row = dtCart.NewRow();

                        row["Id"] = 1;
                        row["CartID"] = "<" + VC.ToString(val) + ">";

                        dtCart.Rows.InsertAt(row, 0);
                    }

                    if ((dtCart != null) && (dtCart.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCart;
                        cbox.ValueMember = "Id";
                        cbox.DisplayMember = "CartID";

                        if (cbox.Items.Count > 0)
                        {
                            cbox.SelectedIndex = 0;
                        }
                    }
                }
            }

            return cbox;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 23-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>
        public static List<Entities.vwCartColor> vwCartColorSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCartColor> objResult =
                objCon.objTenderCareSystemContainer.vwCartColorSelect();

            return objResult.ToList<Entities.vwCartColor>();
        }

        /// <summary>
        /// Function will get list of available cart colors in a datatable
        /// Created By  : Suvarna S.    Date : 23-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>DataTable</returns>
        public static DataTable GetCartColors()
        {
            List<Entities.vwCartColor> objCart = new List<Entities.vwCartColor>();
            objCart = vwCartColorSelect();

            DataTable dtCartColors = new DataTable();

            if (objCart != null)
            {
                dtCartColors = Classes.Common.ListToDataTable(objCart);
            }

            return dtCartColors;
        }

        /// <summary>
        /// Function Inserts record in cart color
        /// Created By  : Suvarna S.    Date : 12-Oct-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objCartColor">To insert into database</param>
        /// <returns>Last inserted Equipment ID</returns>
        public static int CartColorInsert(Entities.CartColor objCartColor)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartColorInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.CartColorInsert(
                  objCartColor.Color, objCartColor.ColorVisual
                , objCartColor.R, objCartColor.G, objCartColor.B);

            objCartColor.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            return VC.ToInt32(objCartColor.ID);
        }

        /// <summary>
        /// Function updates cart color
        /// Created By  : Suvarna S.    Date : 20-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// </summary>
        public static void CartColorUpdate(Entities.CartColor objCartColor)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartColorUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.CartColorUpdate(objCartColor.ID
                , objCartColor.Color, objCartColor.ColorVisual, objCartColor.R
                , objCartColor.G, objCartColor.B);
        }

        /// <summary>
        /// Function gets data form EDM to select single cart and returns its color
        /// Created By : Suvarna S.     Date : 21-Apr-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for which we need to fetch the color</param>
        /// <returns>Color</returns>
        public static string GetRGBCartColor(int cartID)
        {
            string cartColor = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    cartColor = VC.ToString(objCart.ColorVisual);
                }
            }

            return cartColor;
        }

        /// <summary>
        /// Function will return human readable cart id from machine readable cart id
        /// Created By : Suvarna S.     Date : 02-Nov-2011
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID"> This will be the cart id for 
        /// which we need to fetch the information </param>        
        /// <returns>int</returns>
        public static int GetHumanReadableCartIDFromMachineReadableCartID(string cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingleForMachineReadableCartID(cartID);

            int humanReadableCartID = 0;

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.MachineRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    humanReadableCartID = VC.ToInt32(objCart.HumanRedableCartID);
                }
            }

            return humanReadableCartID;
        }

        /// <summary>
        /// Function gets data form EDM to fill cart list
        /// Created By  : Suvarna S.    Date : 16-Nov-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <returns>List entity</returns>
        public static List<Entities.vwCart> vwCartSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.vwCart> objResult =
                objCon.objTenderCareSystemContainer.vwCartSelect();

            return objResult.ToList<Entities.vwCart>();
        }

        /// <summary>
        /// Function machine readable cart id from human readable cart id
        /// Created By : Suvarna S.     Date : 26-March-2012
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for which we need to machine id</param>
        /// <returns>Machin readable id</returns>
        public static string GetMachineReadableCartID(int cartID)
        {
            string machID = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingle(cartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.HumanRedableCartID == cartID;
                            }
                            );

                if (objCart != null)
                {
                    machID = VC.ToString(objCart.MachineRedableCartID);
                }
            }

            return machID;
        }

        /// <summary>
        /// Function Retrieves Human Readable cart id from Barcode Asset Tag
        /// Created By : Ravi K.     Date : 24th-Sep-2013
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID">This will be the cart id for which we need to machine id</param>
        /// <returns>Machin readable id</returns>
        public static int GetHumanReadableCartIDByBarcode(string barcodeCartID)
        {
            int humanRedableCartID = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectByBarcode(barcodeCartID);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crtBarcode)
                            {
                                return crtBarcode.AssetTag == barcodeCartID;
                            }
                            );

                if (objCart != null)
                {
                    humanRedableCartID = VC.ToInt32(objCart.HumanRedableCartID);
                }
            }

            return humanRedableCartID;
        }

        /// <summary>
        /// Created By : Ravi K         Date:27th Sep 2013
        /// Remarks: Function searches for the machine readable cartID on the basis of the 
        ///          barcode asset tag provided during cart processing.
        /// </summary>
        /// <param name="cartBarcodeTag"></param>
        /// <returns></returns>
        public static string GetMachineReadableCartIDByBarcode(string cartBarcodeTag)
        {
            string machIDforBarcodeTag = string.Empty;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingleMachRedableCartByBarcode(cartBarcodeTag);

            if (objResult != null)
            {
                Entities.Cart objCart = objResult.ToList<Entities.Cart>().Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.AssetTag == cartBarcodeTag;
                            }
                            );

                if (objCart != null)
                {
                    machIDforBarcodeTag = VC.ToString(objCart.MachineRedableCartID);
                }
            }

            return machIDforBarcodeTag;
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void CartUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CartUnlockAllTransactions();
        }

        /// <summary>
        /// Function gets data form EDM to select single cart
        /// Created By : Suvarna S.     Date : 17-April-2012
        /// Modified By:                Date :
        /// </summary>
        /// <param name="cartID"> This will be the cart id for which we need to fetch the information </param>
        /// <returns>List entity</returns>
        public static List<Entities.Cart> CartSelectSingleForMachinReadableID(string cartID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectSingleForMachineReadableCartID(cartID);


            return objResult.ToList<Entities.Cart>();
        }

        /// <summary>
        /// Created By: Ravi K      Date: 28th May 2013
        /// Remarks:    Fetches the CartDetails from the 
        ///             Cart table to Write to the Audit Log
        /// </summary>
        /// <returns></returns>
        public static DataTable GetCartDataforAuditLog()
        {
            List<Entities.CartAuditLogView> objCart = new List<Entities.CartAuditLogView>();
            objCart = vwAllCartDetailsSelect();

            DataTable dtCartColors = new DataTable();

            if (objCart != null)
            {
                dtCartColors = Classes.Common.ListToDataTable(objCart);
            }

            return dtCartColors;
        }

        /// <summary>
        /// Created By: Ravi K  Date: 28th June 2013
        /// Remarks: function fetches the cart details for writing to the
        ///          cart audit log
        /// </summary>
        /// <returns></returns>
        public static List<Entities.CartAuditLogView> vwAllCartDetailsSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.CartAuditLogView> objResult =
                objCon.objTenderCareSystemContainer.GetCartDetailsforAuditLog();

            return objResult.ToList<Entities.CartAuditLogView>();
        }

        /// <summary>
        /// Created By: Ravi K          Date: 26th Sep 2013
        /// Remarks: function check for the the existence of the barcodeId and if
        ///          barcode does not exist, it will redirect the user to carts editor
        /// </summary>
        /// <param name="barCodeID"></param>
        /// <returns></returns>
        public static bool CheckBarcodeIDExists(string barCodeID)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            bool doesExists = false;

            if ((objCart != null) && (objCart.Count > 0))
            {
                Entities.Cart objCartSingle = objCart.Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.AssetTag == barCodeID;
                            }
                            );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        /// <summary>
        /// Created By: Ravi K      Date:30th Sep 2013
        /// remarks: this function Checks the existence
        ///          of humanreadable Cart Id for the specified
        ///          Barcode Cart ID.
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns></returns>
        public static bool CheckHumanRedableIDExists(string barcodeCartId)
        {
            List<Entities.Cart> objCart = new List<Entities.Cart>();
            objCart = CartSelect();

            bool doesExists = false;

            if ((objCart != null) && (objCart.Count > 0))
            {
                Entities.Cart objCartSingle = objCart.Find(
                            delegate(Entities.Cart crt)
                            {
                                return crt.AssetTag == barcodeCartId;
                            }
                            );

                if (objCartSingle != null)
                {
                    doesExists = true;
                }
                else
                {
                    doesExists = false;
                }
            }

            return doesExists;
        }

        public static int CheckBarcodeExists(string barcodeCartID)
        {
            int humanRedableCartID = 0;

            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Cart> objResult =
                objCon.objTenderCareSystemContainer.CartSelectByBarcode(barcodeCartID);

            if (objResult != null)
            {
                Entities.Cart objCart = null;
                if (barcodeCartID.Length == 5)
                {
                    objCart = objResult.ToList<Entities.Cart>().Find(
                                delegate(Entities.Cart crtBarcode)
                                {
                                    return crtBarcode.AssetTag == barcodeCartID;
                                }
                                );
                }
                if (barcodeCartID.Length == 12)
                {
                    objCart = objResult.ToList<Entities.Cart>().Find(
                                delegate(Entities.Cart crtBarcode)
                                {
                                    return crtBarcode.LinenMaster == barcodeCartID;
                                }
                                );
                }
                if (objCart != null)
                {
                    humanRedableCartID = VC.ToInt32(objCart.HumanRedableCartID);
                }
            }

            return humanRedableCartID;
        }

        /// <summary>
        /// Created by: Umesh W.          Date: 17th Oct 2022
        /// Remarks: function retrive the cart status from mapping table
        /// </summary>
        /// <param name="CartId"></param>
        /// <returns></returns>

        internal static CartStatusEnum GetCartStatusFromMapping(int cartId, string HumanReadableCartId)
        {
            CartStatusEnum cartstatusEnum = CartStatusEnum.IN_SERVICE; // Initialize with a default value

            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            using (SqlConnection con = new SqlConnection(objCon.GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("GetCartMappingStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.Int).Value = cartId;
                    cmd.Parameters.Add("@HumanReadableCartId", SqlDbType.VarChar).Value = HumanReadableCartId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }

            if (dt.Rows.Count > 0)
            {
                string cartStatusValue = dt.Rows[0]["CartStatus"].ToString();

                // Determine the CartStatusEnum based on the retrieved value
                switch (cartStatusValue)
                {
                    case "0":
                        cartstatusEnum = CartStatusEnum.IN_SERVICE;
                        break;
                    case "1":
                        cartstatusEnum = CartStatusEnum.RETIRED;
                        break;
                    case "2":
                        cartstatusEnum = CartStatusEnum.SOLD;
                        break;
                    case "3":
                        cartstatusEnum = CartStatusEnum.INTERPLANT;
                        break;
                    case "4":
                        cartstatusEnum = CartStatusEnum.ONLOAN;
                        break;
                    default:
                        cartstatusEnum = CartStatusEnum.IN_SERVICE; // Handle unexpected values
                        break;
                }
            }

            return cartstatusEnum;
        }

        internal static CartStatusEnum  GetCartStatusFromMappingWithCartID(int cartId)
        {
            //bool cartStatus = false;
            CartStatusEnum cartstatusEnum = CartStatusEnum.IN_SERVICE; // Initialize with a default value

            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartMappingStatusWithCartID", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {

                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                string cartStatusValue = dt.Rows[0]["CartStatus"].ToString();

                // Determine the CartStatusEnum based on the retrieved value
                switch (cartStatusValue)
                {
                    case "0":
                        cartstatusEnum = CartStatusEnum.IN_SERVICE;
                        break;
                    case "1":
                        cartstatusEnum = CartStatusEnum.RETIRED;
                        break;
                    case "2":
                        cartstatusEnum = CartStatusEnum.SOLD;
                        break;
                    default:
                        cartstatusEnum = CartStatusEnum.IN_SERVICE; // Handle unexpected values
                        break;
                }
            }

            return cartstatusEnum;
        }





        /// <summary>
        /// Created by: Ravi K          Date: 09th Apr 2014
        /// Remarks: function retrieves the data based on the 
        ///          filters selected on the User Interface.
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        //internal static List<Entities.vwCartSelectByCondition> vwCartSelectByConditions()
        //{
        //    ConnectionString objCon = new ConnectionString();

        //    ObjectResult<Entities.vwCartSelectByCondition> objCartSelectionByCondition =
        //    objCartSelectionByCondition = objCon.objTenderCareSystemContainer.vwCartSelectByCondition();

        //    //DataTable dtCartSelectionByCondition = new DataTable();

        //    //if((objCartSelectionByCondition != null) && (objCartSelectionByCondition.Count > 0))
        //    //{
        //    //    dtCartSelectionByCondition = Classes.Common.ListToDataTable(objCartSelectionByCondition);
        //    //}
        //    return objCartSelectionByCondition.ToList<Entities.vwCartSelectByCondition>();
        //}

        /// <summary>
        /// WRitten by: Ravi K      Date:10th Apr 2014
        /// Remarks: Connects to th db and fetches the details as per the filter
        ///          applied on the cart data.
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        //private static List<Entities.vwCartSelectByCondition> vwCartSelectByFilter(string filter)
        //{
        //    ConnectionString objCon = new ConnectionString();
        //    ObjectResult<Entities.vwCartSelectByCondition> objResult =
        //         objCon.objTenderCareSystemContainer.vwCartSelectByCondition(filter);

        //    return objResult.ToList<Entities.vwCartSelectByCondition>();
        //}


        internal static DataTable GetCartSelectWithoutManifest()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("vwCartSelect_22082023", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            return dt;
        }

        internal static DataTable GetCartsLastLocationDetails(int HumanReadableCartId)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartsLastLocationDetails", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HumanReadableCartId", SqlDbType.VarChar).Value = HumanReadableCartId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            return dt;
        }

        internal static bool CheckCartIdIsExists(int HumanReadableCartId, int CustomerId)
        {
            bool flag = false;
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckCartIdIsExists", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HumanReadableCartId", SqlDbType.VarChar).Value = HumanReadableCartId;
                cmd.Parameters.Add("@CustomerId", SqlDbType.VarChar).Value = CustomerId;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {
                return flag;

            }
            else
            {
                return flag;

            }
        }


        #endregion Functions

        internal static bool CheckHangerIdIdIsExists(string hangerBarcode)
        {
            bool flag = false;
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckHangerBarIdIsExists", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HangerBarId", SqlDbType.VarChar).Value = hangerBarcode;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {

                flag = true;
                return flag;

            }
            else
            {
                return flag;

            }
        }

        internal static int GetSelectedHangersWeight(string hangerBarcode)
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetSelectedHangersWeight", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HangerBarId", SqlDbType.VarChar).Value = hangerBarcode;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {

                    return VC.ToInt32(dt.Rows[0]["HangerWeight"].ToString());

                }
                else
                {
                    return 0;
                }
            }

          
        }


        internal static bool CheckHangerIdIsPendingManifest(string HangerBarcode)
        {
            bool flag = false;
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckHangerIdIsPendingManifest", con))
            {

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = HangerBarcode;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }

            if (dt.Rows.Count > 0)
            {

                flag = true;
                return flag;

            }
            else
            {
               
                return flag;

            }
        }

        internal static DataTable GetHangerBars()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("HangerBarSelectAll", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;                
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static DataTable GetLastHangerBarDetails()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetLastHangerBarDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static DataTable GetSelectedHangerBarDetails(string HangerBarcode)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetSelectedHangerBarDetails", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = HangerBarcode;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        public static void HangerCurrentLocationUpdate(string hangerbarcode
            , byte location, int customerID)
        {
            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("HangerLocationUpdate", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = hangerbarcode;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = customerID;
                    cmd.Parameters.Add("@CustomerID", SqlDbType.VarChar).Value = customerID;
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


        public static CustomControls.CustomComboBox FillHangerIDCombobox(
         CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {

            DataTable dtHangers = BL.Cart.GetHangerBars();
            DataTable dtCart = new DataTable();
            if(dtHangers.Rows.Count >0)
            {

                dtCart.Columns.Add("Id");
                dtCart.Columns.Add("CartID");

                int i = 2;
                foreach (DataRow dr in dtHangers.Rows)
                {
                    
                        DataRow dtRow = dtCart.NewRow();

                        dtRow["Id"] = i;
                        dtRow["CartID"] = dr["HangerBarcode"];
                        dtCart.Rows.Add(dtRow);

                        i++;
                    }
                }

                DataView dtView = dtCart.DefaultView;
                dtView.Sort = "CartID";
                dtCart = dtView.ToTable();

                if (needFirstRecord)
                {
                    DataRow row = dtCart.NewRow();

                    row["Id"] = 1;
                    row["CartID"] = "<" + VC.ToString(val) + ">";

                    dtCart.Rows.InsertAt(row, 0);
                }

                if ((dtCart != null) && (dtCart.Rows.Count > 0))
                {
                    cbox.DataSource = dtCart;
                    cbox.ValueMember = "Id";
                    cbox.DisplayMember = "CartID";

                    if (cbox.Items.Count > 0)
                    {
                        cbox.SelectedIndex = 0;
                    }
                }

            
    
            //if ((objCart != null) && (objCart.Count > 0))
            //{
            //    if (objCart != null)
            //    {
            //        DataTable dtCart = new DataTable();
            //        dtCart.Columns.Add("Id");
            //        dtCart.Columns.Add("CartID");

            //        int i = 2;
            //        foreach (Entities.Cart value in objCart)
            //        {
            //            if ((value.HumanRedableCartID != null)
            //                && (value.HumanRedableCartID.ToString().Trim() != string.Empty))
            //            {
            //                DataRow dtRow = dtCart.NewRow();

            //                dtRow["Id"] = i;
            //                dtRow["CartID"] = value.HumanRedableCartID;
            //                dtCart.Rows.Add(dtRow);

            //                i++;
            //            }
            //        }

            //        DataView dtView = dtCart.DefaultView;
            //        dtView.Sort = "CartID";
            //        dtCart = dtView.ToTable();

            //        if (needFirstRecord)
            //        {
            //            DataRow row = dtCart.NewRow();//''/'

            //            row["Id"] = 1;
            //            row["CartID"] = "<" + VC.ToString(val) + ">";

            //            dtCart.Rows.InsertAt(row, 0);
            //        }

            //        if ((dtCart != null) && (dtCart.Rows.Count > 0))
            //        {
            //            cbox.DataSource = dtCart;
            //            cbox.ValueMember = "Id";
            //            cbox.DisplayMember = "CartID";

            //            if (cbox.Items.Count > 0)
            //            {
            //                cbox.SelectedIndex = 0;
            //            }
            //        }
            //    }
            //}

            return cbox;
        }

        internal static void InsertRetiredCartLog(string datetime, string cartId, string eventName, string customer, string TransferID)
        {

            try
            {
                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("InsertRetiredCartLog", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DateTime", SqlDbType.VarChar).Value = datetime;
                    cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@eventName", SqlDbType.VarChar).Value = eventName;
                    cmd.Parameters.Add("@customer", SqlDbType.VarChar).Value = customer;
                    cmd.Parameters.Add("@TransferID", SqlDbType.VarChar).Value = TransferID;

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

        internal static DataTable GetCartRetiredErrorLog()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetCartRetiredErrorLog", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static CartStatusEnum CheckCartStatus(int cartID)
        {
           
            CartStatusEnum cartstatusEnum = CartStatusEnum.IN_SERVICE;
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckRetiredCart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartID;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                string cartStatusValue = dt.Rows[0]["CartStatus"].ToString();

                // Determine the CartStatusEnum based on the retrieved value
                switch (cartStatusValue)
                {
                    case "0":
                        cartstatusEnum = CartStatusEnum.IN_SERVICE;
                        break;
                    case "1":
                        cartstatusEnum = CartStatusEnum.RETIRED;
                        break;
                    case "2":
                        cartstatusEnum = CartStatusEnum.SOLD;
                        break;
                    case "3":
                        cartstatusEnum = CartStatusEnum.ONLOAN;
                        break;
                    default:
                        cartstatusEnum = CartStatusEnum.IN_SERVICE; // Handle unexpected values
                        break;
                }


            }
            return cartstatusEnum;
        }


        internal static DataTable GetAllMissingHangerBarInsert()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllMissingHangerBarInsert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static DataTable GetManifestDetailsFromOutGoingCleanNumber(string outgoingCleanNumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetManifestDetailsFromOutGoingCleanNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OutgoingCleanNumber", SqlDbType.VarChar).Value = outgoingCleanNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static bool CheckRetiredCart(int cartID)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("CheckRetiredCart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartID;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            if (dt.Rows.Count > 0)
            {
                string cartStatusValue = dt.Rows[0]["CartStatus"].ToString();

                // Determine the CartStatusEnum based on the retrieved value
                if (cartStatusValue == "1")
                {
                    return true;
                }

                
            }
            return false;
        }

        internal static void HangerLocationInsert(string hangerBarcode, string machineRedableCartID, int cartId, int location, int custId,
    DateTime date, string timeHrs, string timeMins, string timeAmPm, string transferID, int userID, int weighmasterID, int driverID,string Event)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try
            {
                using (SqlCommand cmd = new SqlCommand("HangerLocationInsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@MachineRedableCartID", SqlDbType.VarChar).Value = machineRedableCartID;
                    cmd.Parameters.Add("@HumanRedableCartID", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = location;
                    cmd.Parameters.Add("@CustomerIDTo", SqlDbType.VarChar).Value = custId;
                    cmd.Parameters.Add("@CustomerIDFrom", SqlDbType.VarChar).Value = 0;
                    cmd.Parameters.Add("@Date", SqlDbType.VarChar).Value = date;

                    cmd.Parameters.Add("@TimeHrs", SqlDbType.VarChar).Value = Convert.ToInt32(timeHrs);
                    cmd.Parameters.Add("@TimeMins", SqlDbType.VarChar).Value = timeMins;
                    cmd.Parameters.Add("@TimeAmPm", SqlDbType.VarChar).Value = timeAmPm;
                    cmd.Parameters.Add("@Event", SqlDbType.VarChar).Value = Event;
                    cmd.Parameters.Add("@TransferID", SqlDbType.VarChar).Value = transferID;
                    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userID;
                    cmd.Parameters.Add("@WeighmasterID", SqlDbType.VarChar).Value = weighmasterID;
                    cmd.Parameters.Add("@DriverID", SqlDbType.VarChar).Value = driverID;
                    cmd.Parameters.Add("@HangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();


                }
            }


            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }



        }

        internal static DataTable GetAllDuplicateEntriesOfHBLocation()
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllDuplicateEntriesOfHBLocation", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static DataTable GetAllCleanSHippingEntriesForGivenManifestNumber(string manfestNumber)
        {
            DataTable dt = new DataTable();
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            using (SqlCommand cmd = new SqlCommand("GetAllCleanSHippingEntriesForGivenManifestNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ManifestNumber", SqlDbType.VarChar).Value = manfestNumber;
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }
            }
            return dt;
        }

        internal static void DeleteDuplicateHBLocationEntry(string hangerBarcode, int cartId, string transferID)
        {


            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try
            {
                using (SqlCommand cmd = new SqlCommand("DeleteDuplicateHBLocationEntry", con))
                {

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@hangerBarcode", SqlDbType.VarChar).Value = hangerBarcode;
                    cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@transferID", SqlDbType.VarChar).Value = transferID;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }


            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        internal static void UpdateSRTForCartDumping(string srtBarcode, string cartId, int PlantId, string dCustomerName, string dCostCenter, string dNetWt, string dPlantId)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());

            try
            {
                using (SqlCommand cmd = new SqlCommand("UpdateSRTForCartDumping", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTBarcode", SqlDbType.VarChar).Value = srtBarcode;
                    cmd.Parameters.Add("@CartID", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@PlantId", SqlDbType.VarChar).Value = PlantId;
                    cmd.Parameters.Add("@dCustomerName", SqlDbType.VarChar).Value = dCustomerName;
                    cmd.Parameters.Add("@dCostCenter", SqlDbType.VarChar).Value = dCostCenter;
                    cmd.Parameters.Add("@dNetWt", SqlDbType.VarChar).Value = dNetWt;
                    cmd.Parameters.Add("@dPlantId", SqlDbType.VarChar).Value = dPlantId;
                    cmd.Parameters.Add("@DateTimeAdded", SqlDbType.VarChar).Value = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        internal static void CheckSRTNumberIsExist(string SRTNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("CheckSRTNumberIsExist", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = SRTNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {

                }
            }


            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }

        }

        internal static DataTable GetDetailsForGivenSRT(string SRTNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetDetailsForGivenSRT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = SRTNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt; // Ensures dt is returned even if an exception occurs
        }

        internal static DataTable GetDetailsForGivenCartId(string cartId)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetDetailsForGivenCartId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CartId", SqlDbType.VarChar).Value = cartId;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt; // Ensures dt is returned even if an exception occurs
        }


        internal static DataTable GetCartDumpingReport()
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetCartDumpingReport", con))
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
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt; // Ensures dt is returned even if an exception occurs
        }

        internal static DataTable GetCartDumpingReportHourly(DateTime fromdate, DateTime todate)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetCartDumpingReportHourly", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                    cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = todate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt; // Ensures dt is returned even if an exception occurs
        }

        internal static DataSet GetCartDumpingReportHourlyUpdated(DateTime fromdate, DateTime todate)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataSet ds = new DataSet();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetCartDumpingReportHourlyUpdated", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@fromDate", SqlDbType.VarChar).Value = fromdate;
                    cmd.Parameters.Add("@toDate", SqlDbType.VarChar).Value = todate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return ds; // Ensures dt is returned even if an exception occurs
        }


        internal static DataTable GetSRTNumberbySelection(DateTime selectedDate, int custId)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetSRTNumberbySelection", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add("@selectedDate", SqlDbType.VarChar).Value = selectedDate;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
            return dt; 
        }

        internal static bool CheckTheCartIsAlreadyDumpedByCartId(string cartId, string pickupNumber)
        {

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("CheckTheCartIsAlreadyDumpedByCartId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@cartId", SqlDbType.VarChar).Value = cartId;
                    cmd.Parameters.Add("@pickupNumber", SqlDbType.VarChar).Value = pickupNumber;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                return false;
            }


        }

        internal static bool CheckIfCartsPendingFromGivenCustomerAndPickupNumber(int custId, string pickUpNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("CheckIfCartsPendingFromGivenCustomerAndPickupNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pickupNumber", SqlDbType.VarChar).Value = pickUpNumber;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);

                return false;
            }

        }

        internal static DataTable LoadAllCartsWithPendingStatus(int custId, string pickUpNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("LoadAllCartsWithPendingStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pickupNumber", SqlDbType.VarChar).Value = pickUpNumber;
                    cmd.Parameters.Add("@custId", SqlDbType.VarChar).Value = custId;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return dt;

            }

        }

        internal static DataTable PickUpSummaryDetails(int custId, string pickUpNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("PickUpSummaryDetails", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pickUpNumber", SqlDbType.VarChar).Value = pickUpNumber;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return dt;

            }
        }

        internal static DataTable IsSRTAlreadyDumped(string SRTNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("IsSRTAlreadyDumped", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@SRTNumber", SqlDbType.VarChar).Value = SRTNumber;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return dt;

            }
        }

        internal static string GetSRTDetailsBySRtNumber(string SRTNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetSRTDetailsBySRtNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@srtNumber", SqlDbType.VarChar).Value = SRTNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            return dt.Rows[0]["Abbreviation"].ToString() + " " + dt.Rows[0]["Division"].ToString() + " " + dt.Rows[0]["NetWeight"].ToString() + " Lbs ";

                        }
                        else
                        {
                            return "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return "";

            }
        }

        internal static string GetPickUpNumberFromSRT( string srtNumber)
        {
            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());
            DataTable dt = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand("GetPickUpNumberFromSRT", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@srtNumber", SqlDbType.VarChar).Value = srtNumber;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            return dt.Rows[0]["IncomingSoilNumber"].ToString();

                        }
                        else
                        {
                            return "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                return "";

            }

        }
    }
}