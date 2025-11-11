using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.BL
{
    public static class Equipment
    {
        #region Functions

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date :
        /// Modified By : Suvarna S.    Date : 16-Apr-2011
        /// Mod Reason  : For renaming the object
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.Equipment> EquipmentSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Equipment> objResult = 
                objCon.objTenderCareSystemContainer.EquipmentSelect();

            return objResult.ToList<Entities.Equipment>();
        }

        /// <summary>
        /// Function Inserts record in Equipment table
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objEquipment">To insert into database</param>
        /// <param name="vendorID">To insert into database</param>
        /// <returns>Last inserted Equipment ID</returns>
        public static int EquipmentInsert(Entities.Equipment objEquipment, int vendorID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentInsert(objEquipment.EquipmentGroup
                , objEquipment.Category, objEquipment.Designation
                , objEquipment.Type, objEquipment.Subassembly
                , vendorID
                , objEquipment.DateCommissioned, objEquipment.DateDecommissioned
                , objEquipment.Manufacturer, objEquipment.ModelNo
                , objEquipment.SerialNo, objEquipment.ElectricityType
                , objEquipment.FuseSize, objEquipment.MaxCurrentDraw
                , objEquipment.CircuitBreakerSize
                , objEquipment.CompressedAirMinPressure, objEquipment.CompressedAirMaxPressure
                , objEquipment.CompressedAirNominalPressure, objEquipment.CompressedAirConsumption
                , objEquipment.NaturalGasConnectionSize, objEquipment.NaturalGasMinInletPressure
                , objEquipment.NaturalGasMaxInletPressure, objEquipment.NaturalGasConsumption
                , objEquipment.NaturalGasIdealPnletPressure, objEquipment.SteamConnectionSize
                , objEquipment.SteamMaxPressure, objEquipment.SteamConsumption
                , objEquipment.WaterConnectionSize, objEquipment.WaterFlowRate
                , objEquipment.WateMaxPressure, objEquipment.DrainSize, objEquipment.DrainQty
                , objEquipment.Height, objEquipment.Width
                , objEquipment.Weight, objEquipment.Depth
                , objEquipment.RefDocPath, objEquipment.Notes
                , objEquipment.BreakerPanel, objEquipment.CircuitBreakerNo);

            objEquipment.ID = VC.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.Equipment, VC.ToString(objEquipment.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objEquipment.ID);
        }

        /// <summary>
        /// Function Inserts record in Equipment Ref Docs table
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="id">To insert into database</param>
        /// <param name="displayName">To insert into database</param>
        /// <param name="filePath">To insert into database</param>
        public static void EquipmentReferenceDocInsert(int id, string displayName, string filePath)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentRefDocsInsert_Result> objRes =
                objCon.objTenderCareSystemContainer.EquipmentRefDocsInsert(id
                , displayName, filePath);
        }

        /// <summary>
        /// Function updates record in Equipment table
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objEquipment">To update into database</param>
        /// <param name="id">To update into database</param>
        /// <param name="vendorID">To update into database</param>
        /// <returns>Last updated Equipment ID</returns>
        public static void EquipmentUpdate(Entities.Equipment objEquipment, int id, int vendorID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentUpdate(id
                , objEquipment.EquipmentGroup
                , objEquipment.Category, objEquipment.Designation
                , objEquipment.Type, objEquipment.Subassembly
                , vendorID
                , objEquipment.DateCommissioned, objEquipment.DateDecommissioned
                , objEquipment.Manufacturer, objEquipment.ModelNo, objEquipment.SerialNo
                , objEquipment.ElectricityType, objEquipment.FuseSize, objEquipment.MaxCurrentDraw
                , objEquipment.CircuitBreakerSize, objEquipment.CompressedAirMinPressure
                , objEquipment.CompressedAirMaxPressure, objEquipment.CompressedAirNominalPressure
                , objEquipment.CompressedAirConsumption, objEquipment.NaturalGasConnectionSize
                , objEquipment.NaturalGasMinInletPressure, objEquipment.NaturalGasMaxInletPressure
                , objEquipment.NaturalGasConsumption, objEquipment.NaturalGasIdealPnletPressure
                , objEquipment.SteamConnectionSize, objEquipment.SteamMaxPressure
                , objEquipment.SteamConsumption, objEquipment.WaterConnectionSize
                , objEquipment.WaterFlowRate, objEquipment.WateMaxPressure, objEquipment.DrainSize
                , objEquipment.DrainQty, objEquipment.Height, objEquipment.Width
                , objEquipment.Weight, objEquipment.Depth, objEquipment.RefDocPath
                , objEquipment.Notes, objEquipment.BreakerPanel, objEquipment.CircuitBreakerNo);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.Equipment, VC.ToString(id), "");
        }

        /// <summary>
        /// Function fills designation drop down box  
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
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
        /// <param name="assetGroupID">For filer</param>
        /// <param name="categoryID">For filer</param>
        /// <param name="typeID">For filer</param>
        /// <param name="subassemblyID">For filer</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDesignationCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord
            , SelectAllEnum val, int assetGroupID
            , int categoryID, int typeID, int subassemblyID)
        {
            List<Entities.EquipmentHeadDesignation> objEquipment = 
                new List<Entities.EquipmentHeadDesignation>();
            objEquipment = EquipmentHeadDesignationSelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.Designation.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtDesignation = new DataTable();
                    dtDesignation.Columns.Add("ID");
                    dtDesignation.Columns.Add("Designation");                    
                    dtDesignation.Columns.Add("AssetGroupID");
                    dtDesignation.Columns.Add("CategoryID");
                    dtDesignation.Columns.Add("TypeID");
                    dtDesignation.Columns.Add("SubassemblyID");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadDesignation value in objEquipmentGroupBby)
                    {
                        if ((value.Designation != null) &&
                            (value.Designation.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtDesignation.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Designation"] = value.Designation;                            
                            dtRow["AssetGroupID"] = value.AssetGroupID;
                            dtRow["CategoryID"] = value.CategoryID;
                            dtRow["TypeID"] = value.TypeID;
                            dtRow["SubassemblyID"] = value.SubassemblyID;
                            dtDesignation.Rows.Add(dtRow);                           
                        }
                    }

                    // Filter datatable
                    DataView dtView = dtDesignation.DefaultView;
                    dtView.RowFilter = "AssetGroupID = " + assetGroupID + 
                        " AND CategoryID = " + categoryID + 
                        " AND TypeID = " + typeID +
                        " AND SubassemblyID = " + subassemblyID;
                    dtView.Sort = "Designation";
                    dtDesignation = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtDesignation.NewRow();

                        row["ID"] = 1;
                        row["Designation"] = "<" + VC.ToString(val) + ">";

                        dtDesignation.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtDesignation != null) && (dtDesignation.Rows.Count > 0))
                    {
                        cbox.DataSource = dtDesignation;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Designation";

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
        /// Function fills subassembly drop down box      
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 23-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <param name="assetGroupID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="typeID">For filter</param>        
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillSubassemblyCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val
            , int assetGroupID, int categoryID, int typeID)
        {
            List<Entities.EquipmentHeadSubassembly> objEquipment =
                new List<Entities.EquipmentHeadSubassembly>();
            objEquipment = EquipmentHeadSubassemblySelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.Subassembly.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtSubassembly = new DataTable();
                    dtSubassembly.Columns.Add("ID");
                    dtSubassembly.Columns.Add("Subassembly");                    
                    dtSubassembly.Columns.Add("AssetGroupID");
                    dtSubassembly.Columns.Add("CategoryID");
                    dtSubassembly.Columns.Add("TypeID");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadSubassembly value in objEquipmentGroupBby)
                    {
                        if ((value.Subassembly != null) &&
                            (value.Subassembly.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtSubassembly.NewRow();

                            dtRow["ID"] = value.ID;                            
                            dtRow["AssetGroupID"] = value.AssetGroupID;
                            dtRow["CategoryID"] = value.CategoryID;
                            dtRow["TypeID"] = value.TypeID;
                            dtRow["Subassembly"] = value.Subassembly;
                            dtSubassembly.Rows.Add(dtRow);
                        }
                    }

                    // Filter datatable
                    DataView dtView = dtSubassembly.DefaultView;
                    dtView.RowFilter = "AssetGroupID = " + assetGroupID +
                        " AND CategoryID = " + categoryID + 
                        " AND TypeID = " + typeID;
                    dtView.Sort = "Subassembly";
                    dtSubassembly = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtSubassembly.NewRow();

                        row["ID"] = 1;
                        row["Subassembly"] = "<" + VC.ToString(val) + ">";

                        dtSubassembly.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtSubassembly != null) && (dtSubassembly.Rows.Count > 0))
                    {
                        cbox.DataSource = dtSubassembly;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Subassembly";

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
        /// Function fills type drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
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
        /// <param name="assetGroupID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillTypeCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val
            , int assetGroupID, int categoryID)
        {
            List<Entities.EquipmentHeadType> objEquipment = 
                new List<Entities.EquipmentHeadType>();
            objEquipment = EquipmentHeadTypeSelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.Type, (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtType = new DataTable();
                    dtType.Columns.Add("ID");
                    dtType.Columns.Add("Type");                    
                    dtType.Columns.Add("AssetGroupID");
                    dtType.Columns.Add("CategoryID");

                    int i = 2;

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadType value in objEquipmentGroupBby)
                    {
                        if ((value.Type != null) && 
                            (value.Type.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtType.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Type"] = value.Type;                            
                            dtRow["AssetGroupID"] = value.AssetGroupID;
                            dtRow["CategoryID"] = value.CategoryID;
                            dtType.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    // Filter datatable
                    DataView dtView = dtType.DefaultView;
                    dtView.RowFilter = "AssetGroupID = " + assetGroupID + 
                        " AND CategoryID = " + categoryID;
                    dtView.Sort = "Type";
                    dtType = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtType.NewRow();

                        row["ID"] = 1;
                        row["Type"] = "<" + VC.ToString(val) + ">";

                        dtType.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtType != null) && (dtType.Rows.Count > 0))
                    {
                        cbox.DataSource = dtType;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Type";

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
        /// Function fills category drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <param name="vendorID">For filter</param>
        /// <param name="assetGroupID">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCategoryCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord
            , SelectAllEnum val, int assetGroupID)
        {
            List<Entities.EquipmentHeadCategory> objEquipment = 
                new List<Entities.EquipmentHeadCategory>();
            objEquipment = EquipmentHeadCategorySelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.Category, (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtCategory = new DataTable();

                    dtCategory.Columns.Add("ID");
                    dtCategory.Columns.Add("Category");                   
                    dtCategory.Columns.Add("AssetGroupID");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadCategory value in objEquipmentGroupBby)
                    {
                        if ((value.Category != null) && 
                            (value.Category.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCategory.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Category"] = value.Category;                           
                            dtRow["AssetGroupID"] = value.AssetGroupID;
                            dtCategory.Rows.Add(dtRow);
                        }
                    }

                    // Filter datatable
                    DataView dtView = dtCategory.DefaultView;
                    dtView.RowFilter = "AssetGroupID = " + assetGroupID;
                    dtView.Sort = "Category";
                    dtCategory = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtCategory.NewRow();

                        row["ID"] = 1;
                        row["Category"] = "<" + VC.ToString(val) + ">";

                        dtCategory.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtCategory != null) && (dtCategory.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCategory;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Category";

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
        /// Function fills group drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <param name="vendorID">For filter</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillAssetGroupCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord
            , SelectAllEnum val)
        {
            List<Entities.EquipmentHeadAssetGroup> objEquipment = 
                new List<Entities.EquipmentHeadAssetGroup>();
            objEquipment = EquipmentHeadAssetGroupSelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = 
                    objEquipment.GroupBy(c => c.AssetGroup, 
                    (key, group) => group.First()).ToArray();               

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtGroup = new DataTable();
                    dtGroup.Columns.Add("ID");
                    dtGroup.Columns.Add("AssetGroup");                    

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadAssetGroup value in objEquipmentGroupBby)
                    {
                        if ((value.AssetGroup != null)
                            && (value.AssetGroup.ToString() != string.Empty))
                        {
                            DataRow dtRow = dtGroup.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["AssetGroup"] = value.AssetGroup;                           
                            dtGroup.Rows.Add(dtRow);                          
                        }
                    }                   

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtGroup.NewRow();

                        row["ID"] = 1;
                        row["AssetGroup"] = "<" + VC.ToString(val) + ">";

                        dtGroup.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtGroup != null) && (dtGroup.Rows.Count > 0))
                    {
                        cbox.DataSource = dtGroup;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "AssetGroup";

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
        /// Function fills Breaker Panel drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 06-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillBreakerPanelCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Equipment> objEquipment = new List<Entities.Equipment>();
            objEquipment = EquipmentSelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.BreakerPanel, (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtBreakerPanel = new DataTable();

                    dtBreakerPanel.Columns.Add("ID");
                    dtBreakerPanel.Columns.Add("BreakerPanel");

                    int i = 2;

                    // Fill datatable to attach to combobox
                    foreach (Entities.Equipment value in objEquipmentGroupBby)
                    {
                        if ((value.BreakerPanel != null) 
                            && (value.BreakerPanel.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtBreakerPanel.NewRow();

                            dtRow["ID"] = i;
                            dtRow["BreakerPanel"] = value.BreakerPanel;
                            dtBreakerPanel.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    // Sort datatable
                    DataView dtView = dtBreakerPanel.DefaultView;
                    dtView.Sort = "BreakerPanel";
                    dtBreakerPanel = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtBreakerPanel.NewRow();

                        row["ID"] = 1;
                        row["BreakerPanel"] = "<" + VC.ToString(val) + ">";

                        dtBreakerPanel.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtBreakerPanel != null) && (dtBreakerPanel.Rows.Count > 0))
                    {
                        cbox.DataSource = dtBreakerPanel;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "BreakerPanel";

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
        /// Function fills category drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 06-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCircuitBreakerNoCombo(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.Equipment> objEquipment = new List<Entities.Equipment>();
            objEquipment = EquipmentSelect();

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentGroupBby = objEquipment.GroupBy(
                    c => c.CircuitBreakerNo, (key, group) => group.First()).ToArray();

                if (objEquipmentGroupBby != null)
                {
                    DataTable dtCircuitBreakerNo = new DataTable();

                    dtCircuitBreakerNo.Columns.Add("ID");
                    dtCircuitBreakerNo.Columns.Add("CircuitBreakerNo");

                    int i = 2;

                    // Fill datatable to attach to combobox
                    foreach (Entities.Equipment value in objEquipmentGroupBby)
                    {
                        if ((value.CircuitBreakerNo != null) 
                            && (value.CircuitBreakerNo.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtCircuitBreakerNo.NewRow();

                            dtRow["ID"] = i;
                            dtRow["CircuitBreakerNo"] = value.CircuitBreakerNo;
                            dtCircuitBreakerNo.Rows.Add(dtRow);

                            i++;
                        }
                    }

                    // Sort datatable
                    DataView dtView = dtCircuitBreakerNo.DefaultView;
                    dtView.Sort = "CircuitBreakerNo";
                    dtCircuitBreakerNo = dtView.ToTable();

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtCircuitBreakerNo.NewRow();

                        row["ID"] = 1;
                        row["CircuitBreakerNo"] = "<" + VC.ToString(val) + ">";

                        dtCircuitBreakerNo.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtCircuitBreakerNo != null) && (dtCircuitBreakerNo.Rows.Count > 0))
                    {
                        cbox.DataSource = dtCircuitBreakerNo;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "CircuitBreakerNo";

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
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="equipmentID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentRefDoc> EquipmentRefDocSelect(int equipmentID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentRefDoc> objResult =
                objCon.objTenderCareSystemContainer.EquipmentRefDocsSelect(equipmentID);

            return objResult.ToList<Entities.EquipmentRefDoc>();
        }

        /// <summary>
        /// Function gets ref docs for equipments and converts the list to datatable
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="equipmentID">For filter</param>
        /// <returns>DataTable</returns>
        public static DataTable GetRefDocs(int equipmentID)
        {
            DataTable dtRefDocs = new DataTable();

            List<Entities.EquipmentRefDoc> objEquipmentRefDoc = 
                new List<Entities.EquipmentRefDoc>();
            objEquipmentRefDoc = EquipmentRefDocSelect(equipmentID);

            if (objEquipmentRefDoc != null)
            {
                dtRefDocs = Classes.Common.ListToDataTable(objEquipmentRefDoc);
            }

            return dtRefDocs;
        }

        /// <summary>
        /// Function will delete ref docs for provided equipment id
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary> 
        /// <param name="equipmentID">For filter</param>
        public static void EquipmentRefDocDelete(int equipmentID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentRefDocsDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentRefDocsDelete(
                equipmentID);            
        }

        /// <summary>
        /// Function Inserts recored in EquipmentHeadAssetGroup table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objAssetGroup">To insert into database</param>        
        /// <returns>Last inserted Asset Group ID</returns>  
        /// </summary>
        public static int EquipmentHeadAssetGroupInsert(
            Entities.EquipmentHeadAssetGroup objAssetGroup)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroupInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupInsert(
                objAssetGroup.AssetGroup);

            objAssetGroup.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.EquipmentHeadAssetGroup
                , VC.ToString(objAssetGroup.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objAssetGroup.ID);
        }

        /// <summary>
        /// Function Inserts recored in EquipmentHeadCategory table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objCategory">To insert into database</param>        
        /// <returns>Last inserted Category ID</returns>  
        /// </summary>
        public static int EquipmentHeadCategoryInsert(Entities.EquipmentHeadCategory objCategory)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategoryInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategoryInsert(
                objCategory.Category, objCategory.AssetGroupID);

            objCategory.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.EquipmentHeadCategory
                , VC.ToString(objCategory.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objCategory.ID);
        }

        /// <summary>
        /// Function Inserts recored in EquipmentHeadType table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objType">To insert into database</param>        
        /// <returns>Last inserted Type ID</returns>  
        /// </summary>
        public static int EquipmentHeadTypeInsert(Entities.EquipmentHeadType objType)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadTypeInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeInsert(
                objType.Type, objType.AssetGroupID, objType.CategoryID);

            objType.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.EquipmentHeadType, VC.ToString(objType.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objType.ID);
        }

        /// <summary>
        /// Function Inserts recored in EquipmentHeadDesignation table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objDesignation">To insert into database</param>        
        /// <returns>Last inserted Designation ID</returns>  
        /// </summary>
        public static int EquipmentHeadDesignationInsert(
            Entities.EquipmentHeadDesignation objDesignation)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignationInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadDesignationInsert(
                objDesignation.Designation, objDesignation.AssetGroupID, objDesignation.CategoryID
                , objDesignation.TypeID, objDesignation.SubassemblyID);

            objDesignation.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.EquipmentHeadDesignation
                , VC.ToString(objDesignation.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objDesignation.ID);
        }

        /// <summary>
        /// Function Inserts recored in EquipmentHeadSubassembly table
        /// Created By  : Suvarna S.    Date : 21-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objSubassembly">To insert into database</param>        
        /// <returns>Last inserted Subassembly ID</returns>  
        /// </summary>
        public static int EquipmentHeadSubassemblyInsert(
            Entities.EquipmentHeadSubassembly objSubassembly)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassemblyInsert_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblyInsert(
                objSubassembly.Subassembly, objSubassembly.AssetGroupID
                , objSubassembly.CategoryID, objSubassembly.TypeID);

            objSubassembly.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.EquipmentHeadSubassembly
                , VC.ToString(objSubassembly.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);

            return VC.ToInt32(objSubassembly.ID);
        }
        
        /// <summary>
        /// Function Updates recored in EquipmentHeadAssetGroup table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objAssetGroup">To update into database</param>        
        /// <returns>Last updated Asset Group ID</returns>  
        /// </summary>
        public static int EquipmentHeadAssetGroupUpdate(
            Entities.EquipmentHeadAssetGroup objAssetGroup)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroupUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupUpdate(
                objAssetGroup.ID, objAssetGroup.AssetGroup);

            objAssetGroup.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.EquipmentHeadAssetGroup
                , VC.ToString(objAssetGroup.ID), "");

            return VC.ToInt32(objAssetGroup.ID);
        }

        /// <summary>
        /// Function Updates recored in EquipmentHeadCategory table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objCategory">To update into database</param>        
        /// <returns>Last updated Category ID</returns>  
        /// </summary>
        public static int EquipmentHeadCategoryUpdate(Entities.EquipmentHeadCategory objCategory)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategoryUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategoryUpdate(
                objCategory.ID, objCategory.Category, objCategory.AssetGroupID);

            objCategory.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.EquipmentHeadCategory
                , VC.ToString(objCategory.ID), "");

            return VC.ToInt32(objCategory.ID);
        }

        /// <summary>
        /// Function Updates recored in EquipmentHeadType table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objType">To update into database</param>        
        /// <returns>Last updated Type ID</returns>  
        /// </summary>
        public static int EquipmentHeadTypeUpdate(Entities.EquipmentHeadType objType)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadTypeUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeUpdate(
                objType.ID, objType.Type, objType.AssetGroupID, objType.CategoryID);

            objType.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.EquipmentHeadType, VC.ToString(objType.ID), "");

            return VC.ToInt32(objType.ID);
        }

        /// <summary>
        /// Function Updates recored in EquipmentHeadDesignation table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objDesignation">To update into database</param>        
        /// <returns>Last updated Designation ID</returns>  
        /// </summary>
        public static int EquipmentHeadDesignationUpdate(
            Entities.EquipmentHeadDesignation objDesignation)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignationUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadDesignationUpdate(
                objDesignation.ID, objDesignation.Designation
                , objDesignation.AssetGroupID, objDesignation.CategoryID, objDesignation.TypeID
                , objDesignation.SubassemblyID);

            objDesignation.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.EquipmentHeadDesignation
                , VC.ToString(objDesignation.ID), "");

            return VC.ToInt32(objDesignation.ID);
        }

        /// <summary>
        /// Function Updates record in EquipmentHeadSubassembly table
        /// Created By  : Suvarna S.    Date : 21-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="objSubassembly">To update into database</param>        
        /// <returns>Last updated Subassembly ID</returns>  
        /// </summary>
        public static int EquipmentHeadSubassemblyUpdate(
            Entities.EquipmentHeadSubassembly objSubassembly)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassemblyUpdate_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblyUpdate(
                objSubassembly.ID
                , objSubassembly.Subassembly, objSubassembly.AssetGroupID
                , objSubassembly.CategoryID, objSubassembly.TypeID);

            objSubassembly.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForUpdate(TransactionTypeEnum.EquipmentHeadSubassembly
                , VC.ToString(objSubassembly.ID), "");

            return VC.ToInt32(objSubassembly.ID);
        }
        
        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) in 
        /// EquipmentHeadAssetGroup table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="assetGroupID">To update into database</param>        
        /// <returns>Last deleted Asset Group ID</returns>  
        /// </summary>
        public static int EquipmentHeadAssetGroupDelete(int assetGroupID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroupDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupDelete(
                assetGroupID);

            assetGroupID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.EquipmentHeadAssetGroup
                , VC.ToString(assetGroupID), "");

            return VC.ToInt32(assetGroupID);
        }

        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) in 
        /// EquipmentHeadCategory table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="categoryID">To update into database</param>        
        /// <returns>Last deleted Category ID</returns>  
        /// </summary>
        public static int EquipmentHeadCategoryDelete(int categoryID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategoryDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategoryDelete(
                categoryID);

            categoryID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.EquipmentHeadCategory
                , VC.ToString(categoryID), "");

            return VC.ToInt32(categoryID);
        }

        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) in EquipmentHeadType table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="typeID">To update into database</param>        
        /// <returns>Last deleted Type ID</returns>  
        /// </summary>
        public static int EquipmentHeadTypeDelete(int typeID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadTypeDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeDelete(typeID);

            typeID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.EquipmentHeadType, VC.ToString(typeID), "");

            return VC.ToInt32(typeID);
        }

        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) 
        /// in EquipmentHeadDesignation table
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="designationID">To update into database</param>        
        /// <returns>Last deleted Designation ID</returns>  
        /// </summary>
        public static int EquipmentHeadDesignationDelete(int designationID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignationDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadDesignationDelete(
                designationID);

            designationID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.EquipmentHeadDesignation
                , VC.ToString(designationID), "");

            return VC.ToInt32(designationID);
        }

        /// <summary>
        /// Function Deletes record (Updates IsDeleted flag to 1) in 
        /// EquipmentHeadSubassembly table
        /// Created By  : Suvarna S.    Date : 20-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>   
        /// <param name="subassemblyID">To update into database</param>        
        /// <returns>Last deleted Designation ID</returns>  
        /// </summary>
        public static int EquipmentHeadSubassemblyDelete(int subassemblyID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassemblyDelete_Result> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblyDelete(
                subassemblyID);

            subassemblyID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.EquipmentHeadSubassembly
                , VC.ToString(subassemblyID), "");

            return VC.ToInt32(subassemblyID);
        }
        
        /// <summary>
        /// Gets data from EDM for EquipmentHeadAssetGroup
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadAssetGroup> EquipmentHeadAssetGroupSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroup> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupSelect();

            return objResult.ToList<Entities.EquipmentHeadAssetGroup>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadCategory
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadCategory> EquipmentHeadCategorySelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategory> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategorySelect();

            return objResult.ToList<Entities.EquipmentHeadCategory>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadType
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadType> EquipmentHeadTypeSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadType> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeSelect();

            return objResult.ToList<Entities.EquipmentHeadType>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadDesignation
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadDesignation> EquipmentHeadDesignationSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignation> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadDesignationSelect();

            return objResult.ToList<Entities.EquipmentHeadDesignation>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadSubassembly
        /// Created By  : Suvarna S.    Date : 21-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadSubassembly> EquipmentHeadSubassemblySelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassembly> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblySelect();

            return objResult.ToList<Entities.EquipmentHeadSubassembly>();
        }        

        /// <summary>
        /// Funcation fills AssetGroup drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillAssetGroupComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.EquipmentHeadAssetGroup> objEquipmentHeadAssetGroup = 
                new List<Entities.EquipmentHeadAssetGroup>();
            objEquipmentHeadAssetGroup = EquipmentHeadAssetGroupSelect();

            if ((objEquipmentHeadAssetGroup != null) && 
                (objEquipmentHeadAssetGroup.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentHeadAssetGroupGroupBy = objEquipmentHeadAssetGroup.GroupBy(
                    c => c.AssetGroup.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentHeadAssetGroupGroupBy != null)
                {
                    DataTable dtEquipmentHeadAssetGroup = new DataTable();
                    dtEquipmentHeadAssetGroup.Columns.Add("ID");
                    dtEquipmentHeadAssetGroup.Columns.Add("AssetGroup");

                    // Fill datatable to attach to combobox

                    foreach (Entities.EquipmentHeadAssetGroup value in 
                        objEquipmentHeadAssetGroupGroupBy)
                    {
                        if ((value.AssetGroup != null) 
                            && (value.AssetGroup.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtEquipmentHeadAssetGroup.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["AssetGroup"] = value.AssetGroup;
                            dtEquipmentHeadAssetGroup.Rows.Add(dtRow);
                        }
                    }

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtEquipmentHeadAssetGroup.NewRow();

                        row["ID"] = 0;
                        row["AssetGroup"] = "<" + VC.ToString(val) + ">";

                        dtEquipmentHeadAssetGroup.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtEquipmentHeadAssetGroup != null) && 
                        (dtEquipmentHeadAssetGroup.Rows.Count > 0))
                    {
                        cbox.DataSource = dtEquipmentHeadAssetGroup;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "AssetGroup";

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
        /// Funcation fills Category drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillCategoryComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.EquipmentHeadCategory> objEquipmentHeadCategory = 
                new List<Entities.EquipmentHeadCategory>();
            objEquipmentHeadCategory = EquipmentHeadCategorySelect();

            if ((objEquipmentHeadCategory != null) && (objEquipmentHeadCategory.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentHeadCategoryGroupBy = objEquipmentHeadCategory.GroupBy(
                    c => c.Category.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentHeadCategoryGroupBy != null)
                {
                    DataTable dtEquipmentHeadCategory = new DataTable();
                    dtEquipmentHeadCategory.Columns.Add("ID");
                    dtEquipmentHeadCategory.Columns.Add("Category");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadCategory value in 
                        objEquipmentHeadCategoryGroupBy)
                    {
                        if ((value.Category != null) && 
                            (value.Category.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtEquipmentHeadCategory.NewRow();

                            dtRow["ID"] =value.ID;
                            dtRow["Category"] = value.Category;
                            dtEquipmentHeadCategory.Rows.Add(dtRow);
                        }
                    }

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtEquipmentHeadCategory.NewRow();

                        row["ID"] = 0;
                        row["Category"] = "<" + VC.ToString(val) + ">";

                        dtEquipmentHeadCategory.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtEquipmentHeadCategory != null) && 
                        (dtEquipmentHeadCategory.Rows.Count > 0))
                    {
                        cbox.DataSource = dtEquipmentHeadCategory;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Category";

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
        /// Funcation fills Type drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillTypeComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.EquipmentHeadType> objEquipmentHeadType = 
                new List<Entities.EquipmentHeadType>();
            objEquipmentHeadType = EquipmentHeadTypeSelect();

            if ((objEquipmentHeadType != null) && (objEquipmentHeadType.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentHeadTypeGroupBy = objEquipmentHeadType.GroupBy(
                    c => c.Type.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentHeadTypeGroupBy != null)
                {
                    DataTable dtEquipmentHeadType = new DataTable();
                    dtEquipmentHeadType.Columns.Add("ID");
                    dtEquipmentHeadType.Columns.Add("Type");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadType value in objEquipmentHeadTypeGroupBy)
                    {
                        if ((value.Type != null) && 
                            (value.Type.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtEquipmentHeadType.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Type"] = value.Type;
                            dtEquipmentHeadType.Rows.Add(dtRow);                            
                        }
                    }

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtEquipmentHeadType.NewRow();

                        row["ID"] = 0;
                        row["Type"] = "<" + VC.ToString(val) + ">";

                        dtEquipmentHeadType.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtEquipmentHeadType != null) && (dtEquipmentHeadType.Rows.Count > 0))
                    {
                        cbox.DataSource = dtEquipmentHeadType;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Type";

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
        /// Funcation fills designation drop down box
        /// This functionality can not be broken in multiple parts,
        /// so function splitting can not be done.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By : Suvarna S.    Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="cbox">Function will use this combobox object 
        /// for binding the datasource and return it</param>
        /// <param name="needFirstRecord">It will be true/false. 
        /// if true 1st value will displayed in the combobox else not</param>
        /// <param name="val">It is used to display first value. 
        /// ie. select/all from the SelectAllEnum</param>
        /// <returns>CustomComboBox</returns>
        public static CustomControls.CustomComboBox FillDesignationComboBox(
            CustomControls.CustomComboBox cbox, bool needFirstRecord, SelectAllEnum val)
        {
            List<Entities.EquipmentHeadDesignation> objEquipmentHeadDesignation = 
                new List<Entities.EquipmentHeadDesignation>();
            objEquipmentHeadDesignation = EquipmentHeadDesignationSelect();

            if ((objEquipmentHeadDesignation != null) && 
                (objEquipmentHeadDesignation.Count > 0))
            {
                // Group by object with its primary key
                var objEquipmentHeadDesignationGroupBy = objEquipmentHeadDesignation.GroupBy(
                    c => c.Designation.Trim(), (key, group) => group.First()).ToArray();

                if (objEquipmentHeadDesignationGroupBy != null)
                {
                    DataTable dtEquipmentHeadDesignation = new DataTable();
                    dtEquipmentHeadDesignation.Columns.Add("ID");
                    dtEquipmentHeadDesignation.Columns.Add("Designation");

                    // Fill datatable to attach to combobox
                    foreach (Entities.EquipmentHeadDesignation value in 
                        objEquipmentHeadDesignationGroupBy)
                    {
                        if ((value.Designation != null) 
                            && (value.Designation.ToString().Trim() != string.Empty))
                        {
                            DataRow dtRow = dtEquipmentHeadDesignation.NewRow();

                            dtRow["ID"] = value.ID;
                            dtRow["Designation"] = value.Designation;
                            dtEquipmentHeadDesignation.Rows.Add(dtRow);
                        }
                    }

                    // Check whethere needed first record ie the value "Select/All"
                    if (needFirstRecord)
                    {
                        DataRow row = dtEquipmentHeadDesignation.NewRow();

                        row["ID"] = 0;
                        row["Designation"] = "<" + VC.ToString(val) + ">";

                        dtEquipmentHeadDesignation.Rows.InsertAt(row, 0);
                    }

                    // Datasource to combobox
                    if ((dtEquipmentHeadDesignation != null) && 
                        (dtEquipmentHeadDesignation.Rows.Count > 0))
                    {
                        cbox.DataSource = dtEquipmentHeadDesignation;
                        cbox.ValueMember = "ID";
                        cbox.DisplayMember = "Designation";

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
        /// Gets data from EDM for EquipmentHeadCategory 
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadCategoryWithAssetGroupNameSelect> 
            EquipmentHeadCategoryWithAssetGroupName()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategoryWithAssetGroupNameSelect> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategoryWithAssetGroupName();

            return objResult.ToList<Entities.EquipmentHeadCategoryWithAssetGroupNameSelect>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadType for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadTypeWithCategoryNameSelect> 
            EquipmentHeadTypeWithCategoryName()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadTypeWithCategoryNameSelect> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeWithCategoryName();

            return objResult.ToList<Entities.EquipmentHeadTypeWithCategoryNameSelect>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadDesignation for provided customer and cart id
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadDesignationWithSubassemblyNameSelect>
            EquipmentHeadDesignationWithSubassemblyName()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignationWithSubassemblyNameSelect> 
                objResult = objCon.objTenderCareSystemContainer.
                EquipmentHeadDesignationWithSubassemblyName();

            return objResult.ToList<Entities.
                EquipmentHeadDesignationWithSubassemblyNameSelect>();
        }

        /// <summary>
        /// Gets data from EDM for EquipmentHeadSubassembly
        /// Created By  : Suvarna S.    Date : 21-June-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>         
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadSubassemblyWithTypeNameSelect> 
            EquipmentHeadSubassemblyWithTypeName()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassemblyWithTypeNameSelect> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblyWithTypeName();

            return objResult.ToList<Entities.EquipmentHeadSubassemblyWithTypeNameSelect>();
        }        

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentSelectWithHeadName> 
            EquipmentSelectWithHeadNameSelect()
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentSelectWithHeadName> objResult =
                objCon.objTenderCareSystemContainer.EquipmentSelectWithHeadNamesSelect();

            return objResult.ToList<Entities.EquipmentSelectWithHeadName>();
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="assetGroup">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadAssetGroup> 
            EquipmentHeadAssetGroupSelectWithCondition(string assetGroup)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroup> objResult =
                objCon.objTenderCareSystemContainer.
                EquipmentHeadAssetGroupSelectWithCondition(assetGroup);

            return objResult.ToList<Entities.EquipmentHeadAssetGroup>();
        }

        /// <summary>
        /// Function called from UI to get Equipment Head 
        /// Asset Group Name for provided Asset Group ID
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="assetGroup">For filter</param>       
        /// <returns>string</returns>
        public static string GetEquipmentHeadAssetGroupName(string assetGroup)
        {
            List<Entities.EquipmentHeadAssetGroup> objEquipment = 
                new List<Entities.EquipmentHeadAssetGroup>();
            objEquipment = EquipmentHeadAssetGroupSelectWithCondition(assetGroup);

            string strCust = string.Empty;

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                Entities.EquipmentHeadAssetGroup objAssetGroupSingle = objEquipment.Find(
                         delegate(Entities.EquipmentHeadAssetGroup a)
                         {
                             return a.AssetGroup == assetGroup;                            
                         }
                         );

                if (objAssetGroupSingle != null)
                {
                    strCust = Convert.ToString(objAssetGroupSingle.AssetGroup);
                }
            }

            return strCust;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <param name="category">For filter</param>        
        /// <param name="assetGroupID">For filter</param>
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadCategory> 
            EquipmentHeadCategorySelectWithCondition(
            string category, int assetGroupID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategory> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategorySelectWithCondition(
                assetGroupID, category);

            return objResult.ToList<Entities.EquipmentHeadCategory>();
        }

        /// <summary>
        /// Function called from UI to get Equipment Head 
        /// Asset Group Name for provided Asset Group ID,
        /// Vendor ID and categoy
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="category">For filter</param>        
        /// <param name="assetGroupID">For filter</param>
        /// <returns>string</returns>
        public static string GetEquipmentHeadCategoryName(
            string category, int assetGroupID)
        {
            List<Entities.EquipmentHeadCategory> objEquipment = 
                new List<Entities.EquipmentHeadCategory>();
            objEquipment = EquipmentHeadCategorySelectWithCondition(
                category, assetGroupID);
            
            string strCust = string.Empty;

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                Entities.EquipmentHeadCategory objCategorySingle = objEquipment.Find(
                         delegate(Entities.EquipmentHeadCategory c)
                         {
                             return ((c.Category == category)
                                 && (c.AssetGroupID == assetGroupID));
                         }
                         );

                if (objCategorySingle != null)
                {
                    strCust = Convert.ToString(objCategorySingle.Category);
                }
            }

            return strCust;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="type">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param>        
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadType> EquipmentHeadTypeSelectWithCondition(
            string type, int categoryID, int assetGroupID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadType> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeSelectWithCondition(
                assetGroupID, categoryID, type);

            return objResult.ToList<Entities.EquipmentHeadType>();
        }

        /// <summary>
        /// Function called from UI to get Equipment Head Category Name for provided 
        /// Asset Group ID, Category ID and Vendor ID
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="type">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param>        
        /// <returns>string</returns>
        public static string GetEquipmentHeadTypeName(
            string type, int categoryID, int assetGroupID)
        {
            List<Entities.EquipmentHeadType> objEquipment = 
                new List<Entities.EquipmentHeadType>();
            objEquipment = EquipmentHeadTypeSelectWithCondition(
                type, categoryID, assetGroupID);

            string strCust = string.Empty;

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                Entities.EquipmentHeadType objTypeSingle = objEquipment.Find(
                         delegate(Entities.EquipmentHeadType t)
                         {
                             return ((t.Type == type)
                                 && (t.AssetGroupID == assetGroupID)
                                 && (t.CategoryID == categoryID));                             
                         }
                         );

                if (objTypeSingle != null)
                {
                    strCust = Convert.ToString(objTypeSingle.Type);
                }
            }

            return strCust;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        /// <param name="designation">For filter</param>
        /// <param name="subassemblyID">For filter</param>
        /// <param name="typeID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param>       
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadDesignation> 
            EquipmentHeadDesignationSelectWithCondition(
            string designation, int subassemblyID, int typeID
            , int categoryID, int assetGroupID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignation> objResult =
                objCon.objTenderCareSystemContainer.
                EquipmentHeadDesignationSelectWithCondition(
                assetGroupID, categoryID, typeID, subassemblyID, designation);

            return objResult.ToList<Entities.EquipmentHeadDesignation>();
        }

        /// <summary>
        /// Function called from UI to get Equipment Head Category Name 
        /// for provided Asset Group ID and category id
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="designation">For filter</param>
        /// <param name="subassemblyID">For filter</param>
        /// <param name="typeID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param>        
        /// <returns>string</returns>
        public static string GetEquipmentHeadDesignationName(
            string designation, int subassemblyID, int typeID
            , int categoryID, int assetGroupID)
        {
            List<Entities.EquipmentHeadDesignation> objEquipment = 
                new List<Entities.EquipmentHeadDesignation>();
            objEquipment = EquipmentHeadDesignationSelectWithCondition(
                designation, subassemblyID, typeID, categoryID, assetGroupID);

            string strCust = string.Empty;

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                Entities.EquipmentHeadDesignation objDesignationSingle = objEquipment.Find(
                         delegate(Entities.EquipmentHeadDesignation d)
                         {
                             return ((d.Designation == designation)
                                 && (d.SubassemblyID == subassemblyID)
                                 && (d.TypeID == typeID)
                                 && (d.AssetGroupID == assetGroupID)
                                 && (d.CategoryID == categoryID));
                         }
                         );

                if (objDesignationSingle != null)
                {
                    strCust = Convert.ToString(objDesignationSingle.Designation);
                }
            }

            return strCust;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 21-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>       
        /// <param name="subassembly">For filter</param>
        /// <param name="typeID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param> 
        /// <returns>List entity</returns>         
        public static List<Entities.EquipmentHeadSubassembly>
            EquipmentHeadSubassemblySelectWithCondition(
            string subassembly, int typeID, int categoryID, int assetGroupID)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassembly> objResult =
                objCon.objTenderCareSystemContainer.
                EquipmentHeadSubassemblySelectWithCondition(
                assetGroupID, categoryID, typeID, subassembly);

            return objResult.ToList<Entities.EquipmentHeadSubassembly>();
        }

        /// <summary>
        /// Function called from UI to get Equipment Head Subassembly Name 
        /// for provided Asset Group ID and category id, type id
        /// , designation id and subassembly name
        /// Created By  : Suvarna S.    Date : 13-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="subassembly">For filter</param>
        /// <param name="typeID">For filter</param>
        /// <param name="categoryID">For filter</param>
        /// <param name="assetGroupID">For filter</param>
        /// <returns>string</returns>
        public static string GetEquipmentHeadSubassemblyName(
            string subassembly, int typeID, int categoryID, int assetGroupID)
        {
            List<Entities.EquipmentHeadSubassembly> objEquipment =
                new List<Entities.EquipmentHeadSubassembly>();
            objEquipment = EquipmentHeadSubassemblySelectWithCondition(
                subassembly, typeID, categoryID, assetGroupID);

            string strSubA = string.Empty;

            if ((objEquipment != null) && (objEquipment.Count > 0))
            {
                Entities.EquipmentHeadSubassembly objSubassemblySingle = 
                    objEquipment.Find(
                         delegate(Entities.EquipmentHeadSubassembly s)
                         {
                             return ((s.Subassembly == subassembly)
                                 && (s.TypeID == typeID)
                                 && (s.AssetGroupID == assetGroupID)
                                 && (s.CategoryID == categoryID));
                         }
                         );

                if (objSubassemblySingle != null)
                {
                    strSubA = Convert.ToString(objSubassemblySingle.Subassembly);
                }
            }

            return strSubA;
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.Equipment> EquipmentSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.Equipment> objResult =
                objCon.objTenderCareSystemContainer.EquipmentSelectSingleID(id);

            return objResult.ToList<Entities.Equipment>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="equipmentID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentUpdateLockedFlag(int equipmentID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentUpdateLockedFlag(equipmentID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.EquipmentHeadAssetGroup> 
            EquipmentHeadAssetGroupSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadAssetGroup> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupSelectSingleID(id);

            return objResult.ToList<Entities.EquipmentHeadAssetGroup>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 25-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="assetGroupID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentHeadAssetGroupUpdateLockedFlag(int assetGroupID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentHeadAssetGroupUpdateLockedFlag(
                assetGroupID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.EquipmentHeadCategory>
            EquipmentHeadCategorySelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadCategory> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadCategorySelectSingleID(id);

            return objResult.ToList<Entities.EquipmentHeadCategory>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="categoryID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentHeadCategoryUpdateLockedFlag(int categoryID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentHeadCategoryUpdateLockedFlag(
                categoryID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.EquipmentHeadType>
            EquipmentHeadTypeSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadType> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadTypeSelectSingleID(id);

            return objResult.ToList<Entities.EquipmentHeadType>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="typeID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentHeadTypeUpdateLockedFlag(int typeID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentHeadTypeUpdateLockedFlag(
                typeID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.EquipmentHeadSubassembly>
            EquipmentHeadSubassemblySelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadSubassembly> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblySelectSingleID(id);

            return objResult.ToList<Entities.EquipmentHeadSubassembly>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="subassemblyID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentHeadSubassemblyUpdateLockedFlag(int subassemblyID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentHeadSubassemblyUpdateLockedFlag(
                subassemblyID, flag);
        }

        /// <summary>
        /// Function gets data form EDM
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>    
        /// <param name="id">For filter</param>
        /// <returns>List entity</returns>    
        public static List<Entities.EquipmentHeadDesignation>
            EquipmentHeadDesignationSelectSingleID(int id)
        {
            ConnectionString objCon = new ConnectionString();

            ObjectResult<Entities.EquipmentHeadDesignation> objResult =
                objCon.objTenderCareSystemContainer.EquipmentHeadDesignationSelectSingleID(id);

            return objResult.ToList<Entities.EquipmentHeadDesignation>();
        }

        /// <summary>
        /// Function updates transaction locked flag
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  :  
        /// <param name="designationID">For filter</param>
        /// <param name="flag">To update to true / false</param>
        /// </summary>
        public static void EquipmentHeadDesignationUpdateLockedFlag(int designationID, bool flag)
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentHeadDesignationUpdateLockedFlag(
                designationID, flag);
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void EquipmentUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.EquipmentUnlockAllTransactions();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void AssetGroupUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.AssetGroupUnlockAllTransactions();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void CategoryUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.CategoryUnlockAllTransactions();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void TypeUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.TypeUnlockAllTransactions();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void SubassemblyUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.SubassemblyUnlockAllTransactions();
        }

        /// <summary>
        /// Function unlocks all records in the table
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        public static void DesignationUnlockAllTransactions()
        {
            ConnectionString objCon = new ConnectionString();

            objCon.objTenderCareSystemContainer.DesignationUnlockAllTransactions();
        }

        #endregion Functions
    }
}