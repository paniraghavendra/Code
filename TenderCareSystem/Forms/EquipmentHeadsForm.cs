using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// EquipmentHeadsForm.cs - File name : This class file is the code behind file 
    /// for EquipmentHeadsForm, which is used to create, edit equipment heads
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12-May-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 28-June-2011
    /// Modified Reason : Changed hierarchy of subassembly and designation
    /// </history>

    public partial class EquipmentHeadsForm : Form
    {
        #region Variables

        private OperationEnum operation;
        private EquipmentHeadsEnum equipmentHeadName;
        private int id;
        private DialogResult drResult;
        private Entities.EquipmentHeadAssetGroup objEquipmentHeadAssetGroup;
        private Entities.EquipmentHeadCategory objEquipmentHeadCategory;
        private Entities.EquipmentHeadType objEquipmentHeadType;
        private Entities.EquipmentHeadSubassembly objEquipmentHeadSubassembly;
        private Entities.EquipmentHeadDesignation objEquipmentHeadDesignation;        
        private List<Entities.EquipmentHeadAssetGroup> objEquipmentHeadAssetGroupList;
        private List<Entities.EquipmentHeadCategory> objEquipmentHeadCategoryList;
        private List<Entities.EquipmentHeadType> objEquipmentHeadTypeList;
        private List<Entities.EquipmentHeadSubassembly> objEquipmentHeadSubassemblyList;
        private List<Entities.EquipmentHeadDesignation> objEquipmentHeadDesignationList;
        private string assetGroupName = string.Empty;
        private string categoryName = string.Empty;
        private string typeName = string.Empty;
        private string subassemblyName = string.Empty;
        private string designationName = string.Empty;
        private string caption;

        #endregion Variables

        #region Public properties

        public int Id
        {
            set
            {
                this.id = value;
            }
            get
            {
                return this.id;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                this.drResult = value;
            }
            get
            {
                return this.drResult;
            }
        }

        #endregion Public properties

        #region Constructors

        public EquipmentHeadsForm()
        {
            InitializeComponent();
        }
        
        public EquipmentHeadsForm(OperationEnum mode, EquipmentHeadsEnum equHeadNm, string menu)
        {
            InitializeComponent();
            this.operation = mode;
            this.equipmentHeadName = equHeadNm;
            this.caption = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to disable controls in view mode.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableInViewMode()
        {
            this.grpAssetGroup.Enabled = false;
            this.grpCategory.Enabled = false;
            this.grpType.Enabled = false;
            this.grpSubassembly.Enabled = false;
            this.grpDesignation.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Text = "Close";
        }

        /// <summary>
        /// Set control visibility and position for Asset Group.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetControlLocationAndVisibilityForAssetGroup()
        {
            this.grpAssetGroup.Location = new Point(12, 12);
            this.grpAssetGroup.Visible = true;
            this.grpCategory.Visible = false;
            this.grpType.Visible = false;
            this.grpSubassembly.Visible = false;
            this.grpDesignation.Visible = false;
        }

        /// <summary>
        /// Set control visibility and position for Category.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetControlLocationAndVisibilityForCategory()
        {
            this.grpCategory.Location = new Point(12, 12);
            this.grpCategory.Visible = true;
            this.grpAssetGroup.Visible = false;
            this.grpType.Visible = false;
            this.grpSubassembly.Visible = false;
            this.grpDesignation.Visible = false;
        }

        /// <summary>
        /// Set control visibility and position for Type.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetControlLocationAndVisibilityForType()
        {
            this.grpType.Location = new Point(12, 12);
            this.grpType.Visible = true;
            this.grpAssetGroup.Visible = false;
            this.grpCategory.Visible = false;
            this.grpSubassembly.Visible = false;
            this.grpDesignation.Visible = false;
        }

        /// <summary>
        /// Set control visibility and position for Subassembly.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetControlLocationAndVisibilityForSubassembly()
        {
            this.grpSubassembly.Location = new Point(12, 12);
            this.grpSubassembly.Visible = true;
            this.grpDesignation.Visible = false;
            this.grpAssetGroup.Visible = false;
            this.grpCategory.Visible = false;
            this.grpType.Visible = false;
        }

        /// <summary>
        /// Set control visibility and position for Designation.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetControlLocationAndVisibilityForDesignation()
        {
            this.grpDesignation.Location = new Point(12, 12);
            this.grpDesignation.Visible = true;
            this.grpAssetGroup.Visible = false;
            this.grpCategory.Visible = false;
            this.grpType.Visible = false;
            this.grpSubassembly.Visible = false;
        }

        /// <summary>
        /// Function performs form load actions and settings.
        /// Based on equipment head selected, visibility for differnt controls has been set.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :     
        /// </summary>
        private void OnFormLoad()
        {            
            switch (equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    this.SetControlLocationAndVisibilityForAssetGroup();                   
                    break;

                case EquipmentHeadsEnum.Category:
                    this.SetControlLocationAndVisibilityForCategory();                    
                    break;

                case EquipmentHeadsEnum.Type:
                    this.SetControlLocationAndVisibilityForType();                    
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    this.SetControlLocationAndVisibilityForSubassembly();                    
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.SetControlLocationAndVisibilityForDesignation();                    
                    break;                

                default:
                    break;
            }

            // Function fills controls in edit and view mode.
            this.FillControls();

            // Set form caption
            this.Text = this.caption + " [" + this.operation + "]";
        }

        /// <summary>
        /// Function fills controls in edit and view mode based on equipment head selected.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void FillControls()
        {
            this.FillComboboxes();

            switch (this.equipmentHeadName)
            { 
                case EquipmentHeadsEnum.AssetGroup:
                    this.FillControlsEquipmentHeadAssetGroup();
                    break;

                case EquipmentHeadsEnum.Category:
                    this.FillControlsEquipmentHeadCategory();
                    break;

                case EquipmentHeadsEnum.Type:
                    this.FillControlsEquipmentHeadType();
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    this.FillControlsEquipmentHeadSubassembly();
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.FillControlsEquipmentHeadDesignation();
                    break;                

                default:
                    break;
            }           
        }

        /// <summary>
        /// Function fills control on the form when for is used during asset group.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillControlsEquipmentHeadAssetGroup()
        {
            // Get data from Asset Group
            this.objEquipmentHeadAssetGroupList = new List<Entities.EquipmentHeadAssetGroup>();
            this.objEquipmentHeadAssetGroupList = BL.Equipment.EquipmentHeadAssetGroupSelect();

            if (this.id > 0)
            {
                Entities.EquipmentHeadAssetGroup EquipmentHeadAssetGroup =
                    this.objEquipmentHeadAssetGroupList.Find(
                   delegate(Entities.EquipmentHeadAssetGroup e)
                   {
                       return e.ID == this.id;
                   }
                   );

                if (EquipmentHeadAssetGroup != null)
                {                                  
                    this.txtAssetGroup.Text = VC.ToString(EquipmentHeadAssetGroup.AssetGroup);

                    this.assetGroupName = VC.ToString(EquipmentHeadAssetGroup.AssetGroup);
                }
            }
        }

        /// <summary>
        /// Function fills control on the form when for is used during category.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillControlsEquipmentHeadCategory()
        {
            // Get data from Category
            this.objEquipmentHeadCategoryList = new List<Entities.EquipmentHeadCategory>();
            this.objEquipmentHeadCategoryList = BL.Equipment.EquipmentHeadCategorySelect();

            if (this.id > 0)
            {
                Entities.EquipmentHeadCategory EquipmentHeadCategory =
                    this.objEquipmentHeadCategoryList.Find(
                   delegate(Entities.EquipmentHeadCategory e)
                   {
                       return e.ID == this.id;
                   }
                   );

                if (EquipmentHeadCategory != null)
                {
                    BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupCategory, true
                       , SelectAllEnum.Select);

                    this.cboAssetGroupCategory.SelectedValue =
                        VC.ToInt32(EquipmentHeadCategory.AssetGroupID);
                    this.txtCategory.Text = VC.ToString(EquipmentHeadCategory.Category);
                    this.assetGroupName = VC.ToString(this.cboAssetGroupCategory.Text.Trim());
                    this.categoryName = VC.ToString(EquipmentHeadCategory.Category);
                }
            }
        }

        /// <summary>
        /// Function fills control on the form when for is used during type.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillControlsEquipmentHeadType()
        {
            // Get data from Type
            this.objEquipmentHeadTypeList = new List<Entities.EquipmentHeadType>();
            this.objEquipmentHeadTypeList = BL.Equipment.EquipmentHeadTypeSelect();

            if (this.id > 0)
            {
                Entities.EquipmentHeadType EquipmentHeadType = this.objEquipmentHeadTypeList.Find(
                   delegate(Entities.EquipmentHeadType e)
                   {
                       return e.ID == this.id;
                   }
                   );

                if (EquipmentHeadType != null)
                {
                    BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupType, true, SelectAllEnum.Select);
                    this.cboAssetGroupType.SelectedValue = VC.ToInt32(EquipmentHeadType.AssetGroupID);

                    BL.Equipment.FillCategoryCombo(this.cboCategoryType, true
                       , SelectAllEnum.Select
                       , VC.ToInt32(this.cboAssetGroupType.SelectedValue));
                    this.cboCategoryType.SelectedValue = VC.ToInt32(EquipmentHeadType.CategoryID);

                    this.txtType.Text = VC.ToString(EquipmentHeadType.Type);
                    this.assetGroupName = VC.ToString(this.cboAssetGroupType.Text.Trim());
                    this.categoryName = VC.ToString(this.cboCategoryType.Text.Trim());
                    this.typeName = VC.ToString(EquipmentHeadType.Type);
                }
            }
        }

        /// <summary>
        /// Function fills control on the form when for is used during subassembly.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillControlsEquipmentHeadSubassembly()
        {
            // Get data from Subassembly
            this.objEquipmentHeadSubassemblyList = new List<Entities.EquipmentHeadSubassembly>();
            this.objEquipmentHeadSubassemblyList = BL.Equipment.EquipmentHeadSubassemblySelect();

            if (this.id > 0)
            {
                Entities.EquipmentHeadSubassembly EquipmentHeadSubassembly = 
                    this.objEquipmentHeadSubassemblyList.Find(
                   delegate(Entities.EquipmentHeadSubassembly e)
                   {
                       return e.ID == this.id;
                   }
                   );

                if (EquipmentHeadSubassembly != null)
                {
                   BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupSubassembly, true
                       , SelectAllEnum.Select);
                    this.cboAssetGroupSubassembly.SelectedValue = 
                        VC.ToInt32(EquipmentHeadSubassembly.AssetGroupID);

                    BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly, true
                        , SelectAllEnum.Select
                        , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue));
                    this.cboCategorySubassembly.SelectedValue = 
                        VC.ToInt32(EquipmentHeadSubassembly.CategoryID);

                    BL.Equipment.FillTypeCombo(this.cboTypeSubassembly, true, SelectAllEnum.Select
                       , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue)
                       , VC.ToInt32(this.cboCategorySubassembly.SelectedValue));
                    this.cboTypeSubassembly.SelectedValue = VC.ToInt32(EquipmentHeadSubassembly.TypeID);

                    this.txtSubassembly.Text = VC.ToString(EquipmentHeadSubassembly.Subassembly);
                    this.subassemblyName = VC.ToString(EquipmentHeadSubassembly.Subassembly);
                    this.assetGroupName = VC.ToString(this.cboAssetGroupSubassembly.Text.Trim());
                    this.categoryName = VC.ToString(this.cboCategorySubassembly.Text.Trim());
                    this.typeName = VC.ToString(this.cboTypeSubassembly.Text.Trim());
                }
            }
        }

        /// <summary>
        /// Function fills control on the form when for is used during designation.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillControlsEquipmentHeadDesignation()
        {
            // Get data from Designation
            this.objEquipmentHeadDesignationList = new List<Entities.EquipmentHeadDesignation>();
            this.objEquipmentHeadDesignationList = BL.Equipment.EquipmentHeadDesignationSelect();

            if (this.id > 0)
            {
                Entities.EquipmentHeadDesignation EquipmentHeadDesignation = 
                    this.objEquipmentHeadDesignationList.Find(
                   delegate(Entities.EquipmentHeadDesignation e)
                   {
                       return e.ID == this.id;
                   }
                   );

                if (EquipmentHeadDesignation != null)
                {
                    BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupDesignation, true
                       , SelectAllEnum.Select);
                    this.cboAssetGroupDesignation.SelectedValue = 
                        VC.ToInt32(EquipmentHeadDesignation.AssetGroupID);

                    BL.Equipment.FillCategoryCombo(this.cboCategoryDesignation, true
                        , SelectAllEnum.Select
                        , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue));
                    this.cboCategoryDesignation.SelectedValue = 
                        VC.ToInt32(EquipmentHeadDesignation.CategoryID);

                    BL.Equipment.FillTypeCombo(this.cboTypeDesignation, true, SelectAllEnum.Select
                       , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue)
                       , VC.ToInt32(this.cboCategoryDesignation.SelectedValue));
                    this.cboTypeDesignation.SelectedValue = 
                        VC.ToInt32(EquipmentHeadDesignation.TypeID);

                    BL.Equipment.FillSubassemblyCombo(this.cboSubassemblyDesignation, true
                        , SelectAllEnum.Select
                       , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue)
                       , VC.ToInt32(this.cboCategoryDesignation.SelectedValue)
                       , VC.ToInt32(this.cboTypeDesignation.SelectedValue));
                    this.cboSubassemblyDesignation.SelectedValue = 
                        VC.ToInt32(EquipmentHeadDesignation.SubassemblyID);

                    this.txtDesignation.Text = VC.ToString(EquipmentHeadDesignation.Designation);
                    this.designationName = VC.ToString(EquipmentHeadDesignation.Designation);
                    this.assetGroupName = VC.ToString(this.cboAssetGroupDesignation.Text.Trim());
                    this.categoryName = VC.ToString(this.cboCategoryDesignation.Text.Trim());
                    this.typeName = VC.ToString(this.cboTypeDesignation.Text.Trim());
                    this.subassemblyName = VC.ToString(this.cboSubassemblyDesignation.Text.Trim());
                }
            }
        }

        /// <summary>
        /// Fill comboboxes for Category.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboboxesForCategory()
        {
            BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupCategory, true
                , SelectAllEnum.Select);
        }

        /// <summary>
        /// Fill comboboxes for Type.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboboxesForType()
        {
            BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupType, true
                            , SelectAllEnum.Select);
            BL.Equipment.FillCategoryCombo(this.cboCategoryType, true
                , SelectAllEnum.Select, 0);
        }

        /// <summary>
        /// Fill comboboxes for Subassembly.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboboxesForSubassembly()
        {
            BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupSubassembly, true
                        , SelectAllEnum.Select);
            BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly, true
                , SelectAllEnum.Select
                , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue));
            BL.Equipment.FillTypeCombo(this.cboTypeSubassembly, true, SelectAllEnum.Select
                , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue)
                , VC.ToInt32(this.cboCategorySubassembly.SelectedValue));
        }

        /// <summary>
        /// Fill comboboxes for Designation.
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillComboboxesForDesignation()
        {
            BL.Equipment.FillAssetGroupCombo(this.cboAssetGroupDesignation, true
                        , SelectAllEnum.Select);
            BL.Equipment.FillCategoryCombo(this.cboCategoryDesignation, true
                , SelectAllEnum.Select, 0);
            BL.Equipment.FillTypeCombo(this.cboTypeDesignation, true
                , SelectAllEnum.Select, 0, 0);
            BL.Equipment.FillSubassemblyCombo(this.cboSubassemblyDesignation, true
                , SelectAllEnum.Select, 0, 0, 0);
        }

        /// <summary>
        /// Function fills drop down boxes based on equipment head selected.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void FillComboboxes()
        {
            switch (this.equipmentHeadName)
            {
               case EquipmentHeadsEnum.Category:
                    this.FillComboboxesForCategory();                    
                    break;

                case EquipmentHeadsEnum.Type:
                    this.FillComboboxesForType();
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    this.FillComboboxesForSubassembly();
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.FillComboboxesForDesignation();
                    break;                

                default:
                    break;
            }
        }

        /// <summary>
        /// Function validates form for Asset Group.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormForAssetGroup()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtAssetGroup.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtAssetGroup, "Please enter asset group");
                this.txtAssetGroup.Select();
                validFlag = false;
            }

            if (this.operation == OperationEnum.Create)
            {
                string assetGroupName = BL.Equipment.GetEquipmentHeadAssetGroupName(
                    this.txtAssetGroup.Text.Trim());
                if (!string.IsNullOrEmpty(assetGroupName))
                {
                    Common.ShowMessage("Duplicate asset group");
                    this.txtAssetGroup.Focus();
                    validFlag = false;
                }
            }
            else if (this.operation == OperationEnum.Edit)
            {
                string assetGroup = BL.Equipment.GetEquipmentHeadAssetGroupName(
                    this.txtAssetGroup.Text.Trim());
                if (!string.IsNullOrEmpty(assetGroup))
                {
                    if (assetGroup != this.assetGroupName)
                    {
                        Common.ShowMessage("Duplicate asset group");
                        this.txtAssetGroup.Focus();
                        validFlag = false;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form for Category.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormForCategory()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtCategory.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtCategory,
                    "Please enter category");
                this.txtCategory.Select();
                validFlag = false;
            }

            if (this.cboAssetGroupCategory.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboAssetGroupCategory,
                    "Please select asset group");
                this.cboAssetGroupCategory.Select();
                validFlag = false;
            }

            if (this.operation == OperationEnum.Create)
            {
                string category = BL.Equipment.GetEquipmentHeadCategoryName(
                    this.txtCategory.Text.Trim(),
                    VC.ToInt32(this.cboAssetGroupCategory.SelectedValue));
                if (!string.IsNullOrEmpty(category))
                {
                    Common.ShowMessage("Duplicate category");
                    this.txtCategory.Focus();
                    validFlag = false;
                }
            }
            else if (this.operation == OperationEnum.Edit)
            {
                string category = BL.Equipment.GetEquipmentHeadCategoryName(
                    this.txtCategory.Text.Trim(),
                     VC.ToInt32(this.cboAssetGroupCategory.SelectedValue));

                if (!string.IsNullOrEmpty(category))
                {
                    if ((this.categoryName != this.txtCategory.Text.Trim())
                        || ((this.assetGroupName != this.cboAssetGroupCategory.Text.Trim())))
                    {
                        Common.ShowMessage("Duplicate category");
                        this.txtCategory.Focus();
                        validFlag = false;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form for Type.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormForType()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtType.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtType, "Please enter type");
                this.txtType.Select();
                validFlag = false;
            }

            if (this.cboCategoryType.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboCategoryType, "Please select category");
                this.cboCategoryType.Select();
                validFlag = false;
            }

            if (this.cboAssetGroupType.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboAssetGroupType, "Please select asset group");
                this.cboAssetGroupType.Select();
                validFlag = false;
            }

            if (this.operation == OperationEnum.Create)
            {
                string type = BL.Equipment.GetEquipmentHeadTypeName(this.txtType.Text.Trim(),
                    VC.ToInt32(this.cboCategoryType.SelectedValue),
                    VC.ToInt32(this.cboAssetGroupType.SelectedValue));
                if (!string.IsNullOrEmpty(type))
                {
                    Common.ShowMessage("Duplicate type");
                    this.txtCategory.Focus();
                    validFlag = false;
                }
            }
            else if (this.operation == OperationEnum.Edit)
            {
                string type = BL.Equipment.GetEquipmentHeadTypeName(this.txtType.Text.Trim(),
                    VC.ToInt32(this.cboCategoryType.SelectedValue),
                    VC.ToInt32(cboAssetGroupType.SelectedValue));

                if (!string.IsNullOrEmpty(type))
                {
                    if ((this.typeName != this.txtType.Text.Trim())
                        || ((this.assetGroupName != this.cboAssetGroupType.Text.Trim()))
                        || ((this.categoryName != this.cboCategoryType.Text.Trim())))
                    {


                        Common.ShowMessage("Duplicate type");
                        this.txtCategory.Focus();
                        validFlag = false;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form for Subassembly.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormForSubassembly()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtSubassembly.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtSubassembly,
                    "Please enter subassembly");
                this.txtSubassembly.Select();
                validFlag = false;
            }

            if (this.cboTypeSubassembly.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboTypeSubassembly,
                    "Please select type");
                this.cboTypeSubassembly.Select();
                validFlag = false;
            }

            if (this.cboCategorySubassembly.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboCategorySubassembly,
                    "Please select category");
                this.cboCategorySubassembly.Select();
                validFlag = false;
            }

            if (this.cboAssetGroupSubassembly.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboAssetGroupSubassembly,
                    "Please select asset group");
                this.cboAssetGroupSubassembly.Select();
                validFlag = false;
            }

            if (this.operation == OperationEnum.Create)
            {
                string subassembly = BL.Equipment.GetEquipmentHeadSubassemblyName(
                    this.txtSubassembly.Text.Trim(),
                    VC.ToInt32(this.cboTypeSubassembly.SelectedValue),
                    VC.ToInt32(this.cboCategorySubassembly.SelectedValue),
                    VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue));
                if (!string.IsNullOrEmpty(subassembly))
                {
                    Common.ShowMessage("Duplicate subassembly");
                    this.txtSubassembly.Focus();
                    validFlag = false;
                }
            }
            else if (this.operation == OperationEnum.Edit)
            {
                string subassembly = BL.Equipment.GetEquipmentHeadSubassemblyName(
                    this.txtSubassembly.Text.Trim(),
                     VC.ToInt32(this.cboTypeSubassembly.SelectedValue),
                     VC.ToInt32(this.cboCategorySubassembly.SelectedValue),
                     VC.ToInt32(cboAssetGroupSubassembly.SelectedValue));
                if (!string.IsNullOrEmpty(subassembly))
                {
                    if ((this.subassemblyName != this.txtSubassembly.Text.Trim())
                        || ((this.typeName != this.cboTypeSubassembly.Text.Trim()))
                        || ((this.assetGroupName != this.cboAssetGroupSubassembly.Text.Trim()))
                        || ((this.categoryName != this.cboCategorySubassembly.Text.Trim())))
                    {
                        Common.ShowMessage("Duplicate subassembly");
                        this.txtCategory.Focus();
                        validFlag = false;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form for Designation.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormForDesignation()
        {
            bool validFlag = true;

            if (string.IsNullOrEmpty(this.txtDesignation.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtDesignation,
                    "Please enter designation");
                this.txtDesignation.Select();
                validFlag = false;
            }

            if (this.cboSubassemblyDesignation.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboSubassemblyDesignation,
                    "Please select subassembly");
                this.cboSubassemblyDesignation.Select();
                validFlag = false;
            }

            if (this.cboTypeDesignation.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboTypeDesignation,
                    "Please select type");
                this.cboTypeDesignation.Select();
                validFlag = false;
            }

            if (this.cboCategoryDesignation.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboCategoryDesignation,
                    "Please select category");
                this.cboCategoryDesignation.Select();
                validFlag = false;
            }

            if (this.cboAssetGroupDesignation.SelectedIndex == 0)
            {
                this.errorProvider.SetError(this.cboAssetGroupDesignation,
                    "Please select asset group");
                this.cboAssetGroupDesignation.Select();
                validFlag = false;
            }

            if (this.operation == OperationEnum.Create)
            {
                string designation = BL.Equipment.GetEquipmentHeadDesignationName(
                    this.txtDesignation.Text.Trim(),
                    VC.ToInt32(this.cboSubassemblyDesignation.SelectedValue),
                    VC.ToInt32(this.cboTypeDesignation.SelectedValue),
                    VC.ToInt32(this.cboCategoryDesignation.SelectedValue),
                    VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue));
                if (!string.IsNullOrEmpty(designation))
                {
                    Common.ShowMessage("Duplicate designation");
                    this.txtCategory.Focus();
                    validFlag = false;
                }
            }
            else if (this.operation == OperationEnum.Edit)
            {
                string designation = BL.Equipment.GetEquipmentHeadDesignationName(
                    this.txtDesignation.Text.Trim(),
                    VC.ToInt32(this.cboSubassemblyDesignation.SelectedValue),
                    VC.ToInt32(this.cboTypeDesignation.SelectedValue),
                    VC.ToInt32(this.cboCategoryDesignation.SelectedValue),
                    VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue));
                if (!string.IsNullOrEmpty(designation))
                {
                    if ((this.designationName != this.txtDesignation.Text.Trim())
                        || ((this.subassemblyName != this.cboSubassemblyDesignation.Text.Trim()))
                        || ((this.typeName != this.cboTypeDesignation.Text.Trim()))
                        || ((this.assetGroupName != this.cboAssetGroupDesignation.Text.Trim()))
                        || ((this.categoryName != this.cboCategoryDesignation.Text.Trim())))
                    {
                        Common.ShowMessage("Duplicate designation");
                        this.txtCategory.Focus();
                        validFlag = false;
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function validates form input before saving into database.
        /// It checks for duplicate values as well
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    validateFlag = this.ValidateFormForAssetGroup();
                    break;

                case EquipmentHeadsEnum.Category:
                    validateFlag = this.ValidateFormForCategory();
                    break;

                case EquipmentHeadsEnum.Type:
                    validateFlag = this.ValidateFormForType();
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    validateFlag = this.ValidateFormForSubassembly();
                    break;

                case EquipmentHeadsEnum.Designation:
                    validateFlag = this.ValidateFormForDesignation();                   
                    break;

                default:
                    break;
            }

            return validateFlag;
        }

        /// <summary>
        /// Function sets values to entity object for Asset Group.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void SetValuesForAssetGroup()
        {
            this.objEquipmentHeadAssetGroup = new Entities.EquipmentHeadAssetGroup();
            this.objEquipmentHeadAssetGroup.AssetGroup = this.txtAssetGroup.Text.Trim();
            this.objEquipmentHeadAssetGroup.ID = this.id;
        }

        /// <summary>
        /// Function sets values to entity object for Category.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void SetValuesForCategory()
        {
            this.objEquipmentHeadCategory = new Entities.EquipmentHeadCategory();
            this.objEquipmentHeadCategory.Category = this.txtCategory.Text.Trim();
            this.objEquipmentHeadCategory.AssetGroupID =
                VC.ToInt32(this.cboAssetGroupCategory.SelectedValue);
            this.objEquipmentHeadCategory.ID = this.id;
        }

        /// <summary>
        /// Function sets values to entity object for Type.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void SetValuesForType()
        {
            this.objEquipmentHeadType = new Entities.EquipmentHeadType();
            this.objEquipmentHeadType.Type = this.txtType.Text.Trim();
            this.objEquipmentHeadType.AssetGroupID =
                VC.ToInt32(cboAssetGroupType.SelectedValue);
            this.objEquipmentHeadType.CategoryID = VC.ToInt32(cboCategoryType.SelectedValue);
            this.objEquipmentHeadType.ID = this.id;
        }

        /// <summary>
        /// Function sets values to entity object for Subassembly.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void SetValuesForSubassembly()
        {
            this.objEquipmentHeadSubassembly = new Entities.EquipmentHeadSubassembly();
            this.objEquipmentHeadSubassembly.Subassembly = this.txtSubassembly.Text.Trim();
            this.objEquipmentHeadSubassembly.AssetGroupID =
                VC.ToInt32(cboAssetGroupSubassembly.SelectedValue);
            this.objEquipmentHeadSubassembly.CategoryID =
                VC.ToInt32(cboCategorySubassembly.SelectedValue);
            this.objEquipmentHeadSubassembly.TypeID =
                VC.ToInt32(cboTypeSubassembly.SelectedValue);
            this.objEquipmentHeadSubassembly.ID = this.id;
        }

        /// <summary>
        /// Function sets values to entity object for Designation.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void SetValuesForDesignation()
        {
            objEquipmentHeadDesignation = new Entities.EquipmentHeadDesignation();
            objEquipmentHeadDesignation.Designation = this.txtDesignation.Text.Trim();
            objEquipmentHeadDesignation.AssetGroupID =
                VC.ToInt32(cboAssetGroupDesignation.SelectedValue);
            objEquipmentHeadDesignation.CategoryID =
                VC.ToInt32(cboCategoryDesignation.SelectedValue);
            objEquipmentHeadDesignation.TypeID =
                VC.ToInt32(cboTypeDesignation.SelectedValue);
            objEquipmentHeadDesignation.SubassemblyID =
                VC.ToInt32(cboSubassemblyDesignation.SelectedValue);
            objEquipmentHeadDesignation.ID = this.id;
        }

        /// <summary>
        /// Function sets values to entity objects before saving data into database.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>        
        private void SetValues()
        {
             switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        this.SetValuesForAssetGroup();
                        break;

                    case EquipmentHeadsEnum.Category:
                        this.SetValuesForCategory();
                        break;

                    case EquipmentHeadsEnum.Type:
                        this.SetValuesForType();
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        this.SetValuesForSubassembly();
                        break;

                    case EquipmentHeadsEnum.Designation:
                        this.SetValuesForDesignation();
                        break;                  

                    default:
                        break;
                }
        }

        /// <summary>
        /// Function inserts /updates Asset Group.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void InsertUpdateAssetGroup()
        {
            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.id = BL.Equipment.EquipmentHeadAssetGroupInsert(
                        objEquipmentHeadAssetGroup);
                    break;

                case OperationEnum.Edit:
                    this.id = BL.Equipment.EquipmentHeadAssetGroupUpdate(
                        objEquipmentHeadAssetGroup);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function inserts /updates Category.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void InsertUpdateCategory()
        {
            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.id = BL.Equipment.EquipmentHeadCategoryInsert(
                        objEquipmentHeadCategory);
                    break;

                case OperationEnum.Edit:
                    this.id = BL.Equipment.EquipmentHeadCategoryUpdate(
                        objEquipmentHeadCategory);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function inserts /updates Type.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void InsertUpdateType()
        {
            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.id = BL.Equipment.EquipmentHeadTypeInsert(objEquipmentHeadType);
                    break;

                case OperationEnum.Edit:
                    this.id = BL.Equipment.EquipmentHeadTypeUpdate(objEquipmentHeadType);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function inserts /updates Subassembly.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void InsertUpdateSubassembly()
        {
            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.id = BL.Equipment.EquipmentHeadSubassemblyInsert(
                        objEquipmentHeadSubassembly);
                    break;

                case OperationEnum.Edit:
                    this.id = BL.Equipment.EquipmentHeadSubassemblyUpdate(
                        objEquipmentHeadSubassembly);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function inserts /updates Designation.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void InsertUpdateDesignation()
        {
            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.id = BL.Equipment.EquipmentHeadDesignationInsert(
                        objEquipmentHeadDesignation);
                    break;

                case OperationEnum.Edit:
                    this.id = BL.Equipment.EquipmentHeadDesignationUpdate(
                        objEquipmentHeadDesignation);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function performs necessary action based on operation.
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnOKClick()
        {
            if (this.ValidateForm())
            {
                this.SetValues();

                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        this.InsertUpdateAssetGroup();
                        break;

                    case EquipmentHeadsEnum.Category:
                        this.InsertUpdateCategory();                        
                        break;

                    case EquipmentHeadsEnum.Type:
                        this.InsertUpdateType();
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        this.InsertUpdateSubassembly();
                        break;

                    case EquipmentHeadsEnum.Designation:
                        this.InsertUpdateDesignation();
                        break;                    

                    default:
                        break;
                }

                this.drResult = DialogResult.OK;
                this.Close();
            }
        }

        /// <summary>
        /// Function performs necessary on cancel click
        /// Created By  : Suvarna S.    Date : 12-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnCancelClick()
        {
            this.drResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion Functions

        #region Events

        private void EquipmentHeadsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }            
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {                
                this.OnOKClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }  
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCancelClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }  
        }

        private void EquipmentHeadsForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Equipment.FillCategoryCombo(this.cboCategoryType, true, SelectAllEnum.Select
                    , VC.ToInt32(this.cboAssetGroupType.SelectedValue));
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupDesignation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboAssetGroupSubassembly.Text.Trim() == 
                    "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategoryDesignation
                        , true, SelectAllEnum.Select, 0);
                }
                else
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategoryDesignation
                        , true, SelectAllEnum.Select
                        , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue));
                }

                BL.Equipment.FillTypeCombo(this.cboTypeDesignation
                    , true, SelectAllEnum.Select, 0, 0);
                BL.Equipment.FillSubassemblyCombo(this.cboSubassemblyDesignation
                    , true, SelectAllEnum.Select, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCategoryDesignation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Equipment.FillTypeCombo(this.cboTypeDesignation, true, SelectAllEnum.Select
                    , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue)
                    , VC.ToInt32(this.cboCategoryDesignation.SelectedValue));

                BL.Equipment.FillSubassemblyCombo(this.cboSubassemblyDesignation
                    , true, SelectAllEnum.Select, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }       

        private void cboAssetGroupSubassembly_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboAssetGroupSubassembly.Text.Trim() == 
                    "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly
                        , true, SelectAllEnum.Select, 0);
                    
                }
                else
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly
                        , true, SelectAllEnum.Select
                        , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue));
                }
                                
                BL.Equipment.FillTypeCombo(this.cboTypeSubassembly
                    , true, SelectAllEnum.Select, 0, 0);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCategorySubassembly_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategorySubassembly.Text.Trim() == 
                    "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    if (VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue) != 0)
                    {
                        BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly
                            , true, SelectAllEnum.Select
                            , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue));
                    }
                    else
                    {
                        BL.Equipment.FillCategoryCombo(this.cboCategorySubassembly
                            , true, SelectAllEnum.Select, 0);
                    }
                    BL.Equipment.FillTypeCombo(this.cboTypeSubassembly
                        , true, SelectAllEnum.Select, 0, 0);
                }
                else
                {
                    BL.Equipment.FillTypeCombo(this.cboTypeSubassembly, true, SelectAllEnum.Select
                        , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue)
                        , VC.ToInt32(this.cboCategorySubassembly.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboTypeSubassembly_SelectionChangeCommitted(object sender, EventArgs e)
        {            
            try
            {
                if (this.cboTypeSubassembly.Text.Trim() == 
                    "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    if (((VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue)) != 0) 
                        && (VC.ToInt32(this.cboCategorySubassembly.SelectedValue) != 0))
                    {
                        BL.Equipment.FillTypeCombo(this.cboTypeSubassembly
                            , true, SelectAllEnum.Select
                            , VC.ToInt32(this.cboAssetGroupSubassembly.SelectedValue)
                            , VC.ToInt32(this.cboCategorySubassembly.SelectedValue));
                    }
                    else
                    {
                        BL.Equipment.FillTypeCombo(this.cboTypeSubassembly
                            , true, SelectAllEnum.Select, 0, 0);
                    }                    
                } 
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        
        private void txtAssetGroup_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtAssetGroup, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAssetGroupCategory, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtCategory, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAssetGroupType, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCategoryType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategoryType.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboCategoryType, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtType_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtType, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAssetGroupDesignation, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCategoryDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategoryDesignation.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboCategoryDesignation, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboTypeDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboTypeDesignation.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboTypeDesignation, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDesignation_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtDesignation, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboAssetGroupSubassembly_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboAssetGroupSubassembly, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCategorySubassembly_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategorySubassembly.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboCategorySubassembly, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboTypeSubassembly_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboTypeSubassembly.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboTypeSubassembly, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void txtSubassembly_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtSubassembly, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void cboTypeDesignation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Equipment.FillSubassemblyCombo(this.cboSubassemblyDesignation
                    , true, SelectAllEnum.Select
                    , VC.ToInt32(this.cboAssetGroupDesignation.SelectedValue)
                    , VC.ToInt32(this.cboCategoryDesignation.SelectedValue)
                    , VC.ToInt32(this.cboTypeDesignation.SelectedValue));
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboSubassemblyDesignation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cboSubassemblyDesignation.SelectedIndex != 0)
                {
                    this.errorProvider.SetError(this.cboSubassemblyDesignation, string.Empty);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }           

        #endregion Events
    }
}