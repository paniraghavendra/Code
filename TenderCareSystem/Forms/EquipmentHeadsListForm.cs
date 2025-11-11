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
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// EquipmentHeadsListForm.cs - File name : This class file is the code behind file 
    /// for EquipmentHeadsListForm, which is used to create, edit and delete equipment heads
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 11-May-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 20-June-2011
    /// Modified Reason : To add new funcationality ie. subassembly
    /// Modified Date   : 28-June-2011
    /// Modified Reason : Changes in hierarchy of subassembly and designation
    /// </history>
    
    public partial class EquipmentHeadsListForm : Form
    {
        #region Variables

        private EquipmentHeadsEnum equipmentHeadName;
        private OperationEnum operation;
        private int id;
        private int selectedIndex;
        private EquipmentHeadsForm objEquipmentHeadsForm;
        private DialogResult drResult;
        private string menuName = string.Empty;
        private bool handleFlag;

        #endregion Variables

        #region Constructors

        public EquipmentHeadsListForm()
        {
            InitializeComponent();
        }

        public EquipmentHeadsListForm(string mnuName, EquipmentHeadsEnum equHeadNm)
        {
            InitializeComponent();
            this.menuName = mnuName;
            this.equipmentHeadName = equHeadNm;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            this.objEquipmentHeadsForm = new EquipmentHeadsForm(OperationEnum.Create
                            , this.equipmentHeadName, this.Text);
            this.objEquipmentHeadsForm.ShowDialog();
            this.drResult = this.objEquipmentHeadsForm.DrResult;
            this.id = this.objEquipmentHeadsForm.Id;

            if (this.id != 0)
            {
                this.AddIntoGrid();
            }
        }

        /// <summary>
        /// Function call Equipment heads form in edit mode.
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallEquipmentHeadsFormInEditMode()
        {
            this.objEquipmentHeadsForm = new EquipmentHeadsForm(OperationEnum.Edit
                        , this.equipmentHeadName, this.Text);
            this.objEquipmentHeadsForm.Id = this.id;
            this.objEquipmentHeadsForm.ShowDialog();
            this.drResult = this.objEquipmentHeadsForm.DrResult;
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            if (this.dgvEquipmentHeadsList.Rows.Count > 0)
            {
                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.AssetGroup, this.id))
                        {
                            this.CallEquipmentHeadsFormInEditMode();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadAssetGroupUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Category:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Category, this.id))
                        {
                            this.CallEquipmentHeadsFormInEditMode();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadCategoryUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Type:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Type, this.id))
                        {
                            this.CallEquipmentHeadsFormInEditMode();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadTypeUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Subassembly, this.id))
                        {
                            this.CallEquipmentHeadsFormInEditMode();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadSubassemblyUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Designation:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Designation, this.id))
                        {
                            this.CallEquipmentHeadsFormInEditMode();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadDesignationUpdateLockedFlag(this.id, false);
                        }
                        break;

                    default:
                        break;                        
                }

                this.UpdateGrid();
            }
        }

        /// <summary>
        /// Function performs delete action on database as well as on grid.
        /// Created By  : Suvarna S.    Date : 26-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void PerfromDelete()
        {
            this.drResult = Classes.Common.ConfirmMessageYesNo
                                (Properties.Resources.DeleteMessage);
            if (drResult == System.Windows.Forms.DialogResult.Yes)
            {
                this.DeleteEquipmentHeads();
                this.DeleteFromGrid(this.selectedIndex);
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDeleteMode()
        {
            if (this.dgvEquipmentHeadsList.Rows.Count > 0)
            {
                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.AssetGroup, this.id))
                        {
                            this.PerfromDelete();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadAssetGroupUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Category:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Category, this.id))
                        {
                            this.PerfromDelete();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadCategoryUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Type:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Type, this.id))
                        {
                            this.PerfromDelete();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadTypeUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Subassembly, this.id))
                        {
                            this.PerfromDelete();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadSubassemblyUpdateLockedFlag(this.id, false);
                        }
                        break;

                    case EquipmentHeadsEnum.Designation:
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Designation, this.id))
                        {
                            this.PerfromDelete();

                            // Reset transaction flag
                            BL.Equipment.EquipmentHeadDesignationUpdateLockedFlag(this.id, false);
                        }
                        break;

                    default:
                        break;
                }                
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDefaultMode()
        {
            if (this.dgvEquipmentHeadsList.Rows.Count > 0)
            {
                this.objEquipmentHeadsForm = new EquipmentHeadsForm(OperationEnum.View
                    , this.equipmentHeadName, this.Text);
                this.objEquipmentHeadsForm.DisableInViewMode();
                this.objEquipmentHeadsForm.Id = this.id;
                this.objEquipmentHeadsForm.ShowDialog();
            }
        }

        /// <summary>
        /// Functions calls EquipmenHeadsForm 
        /// for Create, update, view functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By : Suvarna S.    Date : 20-June-2011
        /// Mod Reason  : To add delete case for subassembly
        /// </summary>        
        private void CallForm()
        {            
            // Get id of selected record and set Id property of EquipmenHeadsForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;
            if (this.dgvEquipmentHeadsList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(this.dgvEquipmentHeadsList.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvEquipmentHeadsList.SelectedRows[0].Index);
            }

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.InCreateMode();
                    break;

                case OperationEnum.Edit:
                    this.InEditMode(); 
                    break;

                case OperationEnum.Delete:
                    this.InDeleteMode();
                    break;

                default:
                    this.InDefaultMode();
                    break;
            }
        }

        /// <summary>
        /// Function deletes appropriate equipment head
        /// Created By  : Suvarna S.    Date : 11-May-2011
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void DeleteEquipmentHeads()
        {
            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    BL.Equipment.EquipmentHeadAssetGroupDelete(this.id);
                    break;

                case EquipmentHeadsEnum.Category:
                    BL.Equipment.EquipmentHeadCategoryDelete(this.id);
                    break;

                case EquipmentHeadsEnum.Type:
                    BL.Equipment.EquipmentHeadTypeDelete(this.id);
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    BL.Equipment.EquipmentHeadSubassemblyDelete(this.id);
                    break;

                case EquipmentHeadsEnum.Designation:
                    BL.Equipment.EquipmentHeadDesignationDelete(this.id);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function deletes row from DataGridView
        /// Created By  : Suvarna S.    Date : 12-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <param name="index"></param>
        private void DeleteFromGrid(int index)
        {
            this.dgvEquipmentHeadsList.Rows.RemoveAt(index);
            this.SetGrid();
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void AddIntoGrid()
        {
            this.FillGrid();            
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void UpdateGrid()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function fills DataGridView when form is called for Asset Group
        /// Created By  : Suvarna S.    Date : 21-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable AssetGroupData()
        {
            DataTable dtAssetGroup = new DataTable();

            List<EquipmentHeadAssetGroup> objEquipmentHeadAssetGroup =
                        new List<EquipmentHeadAssetGroup>();
            objEquipmentHeadAssetGroup = BL.Equipment.EquipmentHeadAssetGroupSelect();

            if ((objEquipmentHeadAssetGroup != null) && (objEquipmentHeadAssetGroup.Count > 0))
            {
                dtAssetGroup = Classes.Common.ListToDataTable(objEquipmentHeadAssetGroup);
            }

            return dtAssetGroup;
        }

        /// <summary>
        /// Function fills DataGridView when form is called for Category
        /// Created By  : Suvarna S.    Date : 21-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable CategoryData()
        {
            DataTable dtCategory = new DataTable();

            List<EquipmentHeadCategoryWithAssetGroupNameSelect> objEquipmentHeadCategory =
                        new List<EquipmentHeadCategoryWithAssetGroupNameSelect>();
            objEquipmentHeadCategory = BL.Equipment.EquipmentHeadCategoryWithAssetGroupName();

            if ((objEquipmentHeadCategory != null) && (objEquipmentHeadCategory.Count > 0))
            {
                dtCategory = Classes.Common.ListToDataTable(objEquipmentHeadCategory);
            }

            return dtCategory;
        }

        /// <summary>
        /// Function fills DataGridView when form is called for Type
        /// Created By  : Suvarna S.    Date : 21-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable TypeData()
        {
            DataTable dtType = new DataTable();

            List<EquipmentHeadTypeWithCategoryNameSelect> objEquipmentHeadType =
                        new List<EquipmentHeadTypeWithCategoryNameSelect>();
            objEquipmentHeadType = BL.Equipment.EquipmentHeadTypeWithCategoryName();

            if ((objEquipmentHeadType != null) && (objEquipmentHeadType.Count > 0))
            {
                dtType = Classes.Common.ListToDataTable(objEquipmentHeadType);
            }

            return dtType;
        }

        /// <summary>
        /// Function fills DataGridView when form is called for Subassembly
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable SubassemblyData()
        {
            DataTable dtSubassembly = new DataTable();

            // Get data from subassembly
            List<EquipmentHeadSubassemblyWithTypeNameSelect> objEquipmentHeadSubassembly =
                           new List<EquipmentHeadSubassemblyWithTypeNameSelect>();
            objEquipmentHeadSubassembly = BL.Equipment.EquipmentHeadSubassemblyWithTypeName();

            if ((objEquipmentHeadSubassembly != null) && (objEquipmentHeadSubassembly.Count > 0))
            {
                dtSubassembly = Classes.Common.ListToDataTable(objEquipmentHeadSubassembly);

                // Create filter string
                string rowFilter = string.Empty;

                DataView dvFilter = dtSubassembly.DefaultView;
                if (VC.ToInt32(this.cboGroup.SelectedValue) != 0)
                {
                    rowFilter = "AssetGroupID = " + VC.ToInt32(this.cboGroup.SelectedValue);
                }

                if ((VC.ToInt32(this.cboCategory.SelectedValue) != 0) &&
                    (VC.ToInt32(this.cboCategory.SelectedValue) != 1))
                {
                    rowFilter = rowFilter + " AND CategoryID = " +
                        VC.ToInt32(this.cboCategory.SelectedValue);
                }

                if ((VC.ToInt32(this.cboType.SelectedValue) != 0) &&
                    (VC.ToInt32(this.cboType.SelectedValue) != 1))
                {
                    rowFilter = rowFilter + " AND TypeID = " + VC.ToInt32(this.cboType.SelectedValue);
                }

                // Filter datatable
                if (!string.IsNullOrEmpty(rowFilter))
                {
                    dvFilter.RowFilter = rowFilter;
                    dtSubassembly = dvFilter.ToTable();
                }
            }

            return dtSubassembly;
        }

        /// <summary>
        /// Function fills DataGridView when form is called for Designation
        /// Created By  : Suvarna S.    Date : 21-March-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable DesignationData()
        {
            DataTable dtDesignation = new DataTable();

            List<EquipmentHeadDesignationWithSubassemblyNameSelect>
                        objEquipmentHeadDesignation =
                        new List<EquipmentHeadDesignationWithSubassemblyNameSelect>();
            objEquipmentHeadDesignation =
                BL.Equipment.EquipmentHeadDesignationWithSubassemblyName();

            if ((objEquipmentHeadDesignation != null) &&
                (objEquipmentHeadDesignation.Count > 0))
            {
                dtDesignation = Classes.Common.ListToDataTable(objEquipmentHeadDesignation);
            }

            return dtDesignation;
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            DataTable dtEquipmentHead = new DataTable();

            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    dtEquipmentHead = this.AssetGroupData();
                    break;

                case EquipmentHeadsEnum.Category:
                    dtEquipmentHead = this.CategoryData();
                    break;

                case EquipmentHeadsEnum.Type:
                    dtEquipmentHead = this.TypeData();                    
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    dtEquipmentHead = this.SubassemblyData();
                    break;

                case EquipmentHeadsEnum.Designation:
                    dtEquipmentHead = this.DesignationData();                    
                    break;
                
                default:
                    break;
            }

            if ((dtEquipmentHead != null) && (dtEquipmentHead.Rows.Count > 0))
            {
                this.dgvEquipmentHeadsList.DataSource = dtEquipmentHead;
                this.SetGrid();
            }
            else
            {
                this.dgvEquipmentHeadsList.DataSource = null;
            }
        }        

        /// <summary>
        /// Function sets grid for Asset Group
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridForAssetGroup()
        {
            this.dgvEquipmentHeadsList.Columns["ID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsLocked"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityState"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].Visible = false;

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].HeaderText = "Asset Group";

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].Width =
                ((this.dgvEquipmentHeadsList.Width * 97) / 100);

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].DisplayIndex = 0;
            this.dgvEquipmentHeadsList.Columns["ID"].DisplayIndex = 1;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].DisplayIndex = 2;
            this.dgvEquipmentHeadsList.Columns["EntityState"].DisplayIndex = 3;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].DisplayIndex = 4;
        }

        /// <summary>
        /// Function sets grid for Category
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridForCategory()
        {
            this.dgvEquipmentHeadsList.Columns["ID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsLocked"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityState"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].Visible = false;

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].HeaderText = "Asset Group";

            this.dgvEquipmentHeadsList.Columns["Category"].Width =
                ((this.dgvEquipmentHeadsList.Width * 47) / 100);
            this.dgvEquipmentHeadsList.Columns["AssetGroup"].Width =
                ((this.dgvEquipmentHeadsList.Width * 50) / 100);

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].DisplayIndex = 0;
            this.dgvEquipmentHeadsList.Columns["Category"].DisplayIndex = 1;
            this.dgvEquipmentHeadsList.Columns["ID"].DisplayIndex = 2;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].DisplayIndex = 3;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].DisplayIndex = 4;
            this.dgvEquipmentHeadsList.Columns["EntityState"].DisplayIndex = 5;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].DisplayIndex = 6;
        }

        /// <summary>
        /// Function sets grid for Type
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridForType()
        {
            this.dgvEquipmentHeadsList.Columns["ID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsLocked"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityState"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].Visible = false;

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].HeaderText = "Asset Group";

            this.dgvEquipmentHeadsList.Columns["Type"].Width =
                ((this.dgvEquipmentHeadsList.Width * 33) / 100);
            this.dgvEquipmentHeadsList.Columns["Category"].Width =
                ((this.dgvEquipmentHeadsList.Width * 32) / 100);
            this.dgvEquipmentHeadsList.Columns["AssetGroup"].Width =
                ((this.dgvEquipmentHeadsList.Width * 32) / 100);

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].DisplayIndex = 0;
            this.dgvEquipmentHeadsList.Columns["Category"].DisplayIndex = 1;
            this.dgvEquipmentHeadsList.Columns["Type"].DisplayIndex = 2;
            this.dgvEquipmentHeadsList.Columns["ID"].DisplayIndex = 3;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].DisplayIndex = 4;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].DisplayIndex = 5;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].DisplayIndex = 6;
            this.dgvEquipmentHeadsList.Columns["EntityState"].DisplayIndex = 7;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].DisplayIndex = 8;
        }

        /// <summary>
        /// Function sets grid for Subassembly
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridForSubassembly()
        {
            this.dgvEquipmentHeadsList.Columns["ID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["TypeID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsLocked"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityState"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].Visible = false;

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].HeaderText = "Asset Group";

            this.dgvEquipmentHeadsList.Columns["Subassembly"].Width =
               ((this.dgvEquipmentHeadsList.Width * 25) / 100);
            this.dgvEquipmentHeadsList.Columns["Type"].Width =
                ((this.dgvEquipmentHeadsList.Width * 24) / 100);
            this.dgvEquipmentHeadsList.Columns["Category"].Width =
                ((this.dgvEquipmentHeadsList.Width * 24) / 100);
            this.dgvEquipmentHeadsList.Columns["AssetGroup"].Width =
                ((this.dgvEquipmentHeadsList.Width * 24) / 100);

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].DisplayIndex = 0;
            this.dgvEquipmentHeadsList.Columns["Category"].DisplayIndex = 1;
            this.dgvEquipmentHeadsList.Columns["Type"].DisplayIndex = 2;
            this.dgvEquipmentHeadsList.Columns["Subassembly"].DisplayIndex = 3;
            this.dgvEquipmentHeadsList.Columns["ID"].DisplayIndex = 4;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].DisplayIndex = 5;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].DisplayIndex = 6;
            this.dgvEquipmentHeadsList.Columns["TypeID"].DisplayIndex = 7;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].DisplayIndex = 8;
            this.dgvEquipmentHeadsList.Columns["EntityState"].DisplayIndex = 9;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].DisplayIndex = 10;
        }

        /// <summary>
        /// Function sets grid for Designation
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridForDesignation()
        {
            this.dgvEquipmentHeadsList.Columns["ID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["TypeID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["SubassemblyID"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["IsLocked"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityState"].Visible = false;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].Visible = false;

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].HeaderText = "Asset Group";

            this.dgvEquipmentHeadsList.Columns["Designation"].Width =
               ((this.dgvEquipmentHeadsList.Width * 21) / 100);
            this.dgvEquipmentHeadsList.Columns["Subassembly"].Width =
              ((this.dgvEquipmentHeadsList.Width * 19) / 100);
            this.dgvEquipmentHeadsList.Columns["Type"].Width =
                ((this.dgvEquipmentHeadsList.Width * 19) / 100);
            this.dgvEquipmentHeadsList.Columns["Category"].Width =
                ((this.dgvEquipmentHeadsList.Width * 19) / 100);
            this.dgvEquipmentHeadsList.Columns["AssetGroup"].Width =
                ((this.dgvEquipmentHeadsList.Width * 19) / 100);

            this.dgvEquipmentHeadsList.Columns["AssetGroup"].DisplayIndex = 0;
            this.dgvEquipmentHeadsList.Columns["Category"].DisplayIndex = 1;
            this.dgvEquipmentHeadsList.Columns["Type"].DisplayIndex = 2;
            this.dgvEquipmentHeadsList.Columns["Subassembly"].DisplayIndex = 3;
            this.dgvEquipmentHeadsList.Columns["Designation"].DisplayIndex = 4;
            this.dgvEquipmentHeadsList.Columns["ID"].DisplayIndex = 5;
            this.dgvEquipmentHeadsList.Columns["AssetGroupID"].DisplayIndex = 6;
            this.dgvEquipmentHeadsList.Columns["CategoryID"].DisplayIndex = 7;
            this.dgvEquipmentHeadsList.Columns["TypeID"].DisplayIndex = 8;
            this.dgvEquipmentHeadsList.Columns["SubassemblyID"].DisplayIndex = 9;
            this.dgvEquipmentHeadsList.Columns["IsDeleted"].DisplayIndex = 10;
            this.dgvEquipmentHeadsList.Columns["EntityState"].DisplayIndex = 11;
            this.dgvEquipmentHeadsList.Columns["EntityKey"].DisplayIndex = 12;
        }

        /// <summary>
        /// Function sets selected row index in create mode
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetSelectedIndexInCreate()
        {
            if ((this.drResult == DialogResult.Cancel)
                            || (this.drResult == DialogResult.No))
            {
                if (this.selectedIndex > 1)
                {
                    this.dgvEquipmentHeadsList.Rows[this.selectedIndex - 1].
                        Selected = true;
                    this.dgvEquipmentHeadsList.Rows[this.selectedIndex - 1].
                        Cells["AssetGroup"].Selected = true;
                }
                else
                {
                    this.dgvEquipmentHeadsList.Rows[this.selectedIndex].
                        Selected = true;
                    this.dgvEquipmentHeadsList.Rows[this.selectedIndex].
                        Cells["AssetGroup"].Selected = true;
                }
            }
            else
            {
                this.dgvEquipmentHeadsList.Rows
                    [this.dgvEquipmentHeadsList.Rows.Count - 1].Selected = true;
                this.dgvEquipmentHeadsList.Rows
                    [this.dgvEquipmentHeadsList.Rows.Count - 1].
                    Cells["AssetGroup"].Selected = true;
            }
        }

        /// <summary>
        /// Function sets selected row index in edit mode
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetSelectedIndexInEdit()
        {
            if (this.dgvEquipmentHeadsList.Rows.Count >= this.selectedIndex)
            {
                this.dgvEquipmentHeadsList.Rows
                    [this.selectedIndex].Selected = true;
                this.dgvEquipmentHeadsList.Rows
                    [this.selectedIndex].Cells["AssetGroup"].Selected = true;
            }
            else
            {
                this.dgvEquipmentHeadsList.Rows[0].Selected = true;
                this.dgvEquipmentHeadsList.Rows[0].Cells["AssetGroup"].Selected = true;
            }
        }

        /// <summary>
        /// Function sets selected row index in default
        /// Created By  : Suvarna S.    Date : 28-June-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetSelectedIndexInDefault()
        {           
            if (this.selectedIndex > 0)
            {
                if (this.dgvEquipmentHeadsList.Rows.Count >= this.selectedIndex)
                {
                    this.dgvEquipmentHeadsList.Rows
                        [this.selectedIndex - 1].Selected = true;
                    this.dgvEquipmentHeadsList.Rows
                        [this.selectedIndex - 1].Cells["AssetGroup"].Selected = true;
                }
                else
                {
                    this.dgvEquipmentHeadsList.Rows[0].Selected = true;
                    this.dgvEquipmentHeadsList.Rows[0].Cells["AssetGroup"].Selected = true;
                }
            }
            else
            {
                this.dgvEquipmentHeadsList.Rows[0].Selected = true;
                this.dgvEquipmentHeadsList.Rows[0].Cells["AssetGroup"].Selected = true;
            }
        }

        /// <summary>
        /// Function does the settings for DataGridView
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    this.SetGridForAssetGroup();                    
                    break;

                case EquipmentHeadsEnum.Category:
                    this.SetGridForCategory();
                    break;

                case EquipmentHeadsEnum.Type:
                    this.SetGridForType();
                    break;
                  
                case EquipmentHeadsEnum.Subassembly:
                    this.SetGridForSubassembly();
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.SetGridForDesignation();
                    break;

                default:
                    break;
            }
          
            if (this.dgvEquipmentHeadsList.Rows.Count > 0)
            {
                switch (this.operation)
                {
                    case OperationEnum.Create:
                        this.SetSelectedIndexInCreate();                        
                        break;

                    case OperationEnum.Edit:
                        this.SetSelectedIndexInEdit();
                        break;

                    default:
                        this.SetSelectedIndexInDefault();
                        break;
                }
            }
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function does form load settings and fills grid
        /// Created By  : Suvarna S.    Date : 11-Mar-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Asset Group");
                    this.SetControlVisibilityAndLocation(false);
                    break;

                case EquipmentHeadsEnum.Category:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Category");
                    this.SetControlVisibilityAndLocation(false);
                    break;

                case EquipmentHeadsEnum.Type:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Type");
                    this.SetControlVisibilityAndLocation(false);
                    break;

                case EquipmentHeadsEnum.Subassembly:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Subassembly");
                    this.SetControlVisibilityAndLocation(true);
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Designation");
                    this.SetControlVisibilityAndLocation(false);
                    break;                

                default:
                    break;
            }
                 
            this.FillGrid();
        }

        /// <summary>
        /// Sub assembly option require filters on top. Rest options do not.
        /// So set location and size of group box and datagrid view accordingly.
        /// Also set visibility of filter group box.
        /// </summary>
        /// <param name="visibility"></param>
        private void SetControlVisibilityAndLocation(bool visibility)
        {
            switch (this.equipmentHeadName)
            {
                case EquipmentHeadsEnum.AssetGroup:
                    this.grpFilter.Visible = false;
                    this.grpEquipmentList.Location = new Point(12, 12);
                    this.grpEquipmentList.Size = new System.Drawing.Size(798, 395);
                    this.dgvEquipmentHeadsList.Size = new System.Drawing.Size(766, 355);
                    break;

                case EquipmentHeadsEnum.Category:
                    this.grpFilter.Visible = false;
                    this.grpEquipmentList.Location = new Point(12, 12);
                    this.grpEquipmentList.Size = new System.Drawing.Size(798, 395);
                    this.dgvEquipmentHeadsList.Size = new System.Drawing.Size(766, 355);
                    break;

                case EquipmentHeadsEnum.Type:
                    this.grpFilter.Visible = false;
                    this.grpEquipmentList.Location = new Point(12, 12);
                    this.grpEquipmentList.Size = new System.Drawing.Size(798, 395);
                    this.dgvEquipmentHeadsList.Size = new System.Drawing.Size(766, 355);
                    break;

                case EquipmentHeadsEnum.Subassembly:       
                    BL.Equipment.FillAssetGroupComboBox(this.cboGroup, true, SelectAllEnum.All);
                    BL.Equipment.FillCategoryComboBox(this.cboCategory, true, SelectAllEnum.All);
                    BL.Equipment.FillTypeComboBox(this.cboType, true, SelectAllEnum.All);   
                    break;

                case EquipmentHeadsEnum.Designation:
                    this.grpFilter.Visible = false;
                    this.grpEquipmentList.Location = new Point(12, 12);
                    this.grpEquipmentList.Size = new System.Drawing.Size(798, 395);
                    this.dgvEquipmentHeadsList.Size = new System.Drawing.Size(766, 355);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                //BL.Equipment.EquipmentUnlockAllTransactions();
                //MessageBox.Show("Transactions are unlocked.");

                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        BL.Equipment.AssetGroupUnlockAllTransactions();
                        break;

                    case EquipmentHeadsEnum.Category:
                        BL.Equipment.CategoryUnlockAllTransactions();
                        break;

                    case EquipmentHeadsEnum.Type:
                        BL.Equipment.TypeUnlockAllTransactions();
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        BL.Equipment.SubassemblyUnlockAllTransactions();
                        break;

                    case EquipmentHeadsEnum.Designation:
                        BL.Equipment.DesignationUnlockAllTransactions();
                        break;

                    default:
                        break;
                }

                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void EquipmentHeadsListForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();

                this.cboGroup_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Create;
                this.CallForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Edit;
                this.CallForm();
            }
            catch (Exception ex)
            {
                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadAssetGroupUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Category:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadCategoryUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Type:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadTypeUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadSubassemblyUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Designation:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadDesignationUpdateLockedFlag(this.id, false);
                        break;

                    default:
                        break;
                }
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Delete;
                this.CallForm();
            }
            catch (Exception ex)
            {
                switch (this.equipmentHeadName)
                {
                    case EquipmentHeadsEnum.AssetGroup:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadAssetGroupUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Category:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadCategoryUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Type:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadTypeUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Subassembly:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadSubassemblyUpdateLockedFlag(this.id, false);
                        break;

                    case EquipmentHeadsEnum.Designation:
                        // Reset transaction flag
                        BL.Equipment.EquipmentHeadDesignationUpdateLockedFlag(this.id, false);
                        break;

                    default:
                        break;
                }
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void EquipmentHeadsListForm_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvEquipmentHeadsList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    this.handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvEquipmentHeadsList_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;
                    this.btnEdit.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvEquipmentHeadsList_CellMouseDoubleClick(object sender
            , DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    this.btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void cboGroup_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Equipment.FillCategoryCombo(this.cboCategory, true, SelectAllEnum.All
                    , VC.ToInt32(this.cboGroup.SelectedValue));
                cboCategory_SelectionChangeCommitted(sender, e);
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategory.Text != "<" + SelectAllEnum.All.ToString() + ">")
                {
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.All
                        , VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue));
                }
                else
                {
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.All, 0, 0);
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void cboType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        } 

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}