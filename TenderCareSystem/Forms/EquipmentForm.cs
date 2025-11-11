using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Entities;
using TenderCareSystem.Classes;
using System.Data.Objects;
using System.IO;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// EquipmentForm.cs - File name : This class file is the code behind file 
    /// for EquipmentForm, which is used to create, edit and view equipments
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 22-Feb-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 20-Apr-2011
    /// Modified Reason : Continued working
    /// </history>

    public partial class EquipmentForm : BaseForm
    {
        #region Variables

        private int id;
        private OperationEnum operation;
        private DialogResult drResult;
        private Entities.Equipment objEquipment;
        private List<EquipmentSelectWithHeadName> objEquipmentList;
        private string preservedInitialDirectory = string.Empty;
        private OpenFileDialog dialog = new OpenFileDialog();
        private DataTable dtFileList;
        private string menuName = string.Empty;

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

        public EquipmentForm()
        {
            InitializeComponent();
        }

        public EquipmentForm(OperationEnum mode, string mnuName)
        {
            InitializeComponent();
            this.operation = mode;
            this.menuName = mnuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function performs form load actions and settings.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By : Suvarna S.    Date : 20-Apr-2011
        /// Mod Reason  : Added code to fill group and category combo box
        /// Modified By : Suvarna S.    Date : 10-May-2011
        /// Mod Reason  : Added new group box for asset info. Set label values in different mode.
        /// </summary>
        private void OnFormLoad()
        {
            // Set form caption           
            this.Text = Classes.Common.FormCaption(menuName + "\\" + this.Text) + " [" + operation + "]";

            // Fill drop downs           
            BL.Vendor.FillVendorComboBox(this.cboVendorName, true, SelectAllEnum.Select);
            BL.Equipment.FillAssetGroupCombo(this.cboGroup, true, SelectAllEnum.Select); 
            BL.Equipment.FillCategoryCombo(this.cboCategory, true, SelectAllEnum.Select, 0);
            BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.Select, 0, 0);
            BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true, SelectAllEnum.Select
                , 0, 0, 0);
            BL.Equipment.FillDesignationCombo(this.cboDesignation, true, SelectAllEnum.Select
                , 0, 0, 0, 0);
            BL.Equipment.FillBreakerPanelCombo(this.cboBreakerPanel, true, SelectAllEnum.Select);
            BL.Equipment.FillCircuitBreakerNoCombo(this.cboCircuitBreakerNo, true, SelectAllEnum.Select);

            // Set summary label values to empty
            this.lblAssetGroupInfoValue.Text = string.Empty;
            this.lblCategoryInfoValue.Text = string.Empty;
            this.lblTypeInfoValue.Text = string.Empty;
            this.lblDesignationInfoValue.Text = string.Empty;
            this.lblModelInfoValue.Text = string.Empty;
            this.lblSerialNoInfoValue.Text = string.Empty;

            // Fill controls
            this.FillControls();

            // Set selected tab to general tab when form loads
            this.tabEquipmentInfo.SelectedTab = this.tpGeneral;
            this.cboGroup.Focus();
        }

        /// <summary>
        /// Function loads values into Date in service, Color, Hanger Bar, Swivel Qty. and Size
        /// as of last record inserted.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By : Suvarna S.    Date : 20-Apr-2011
        /// Mod Reason  : Added code to fill group and category combo box
        /// Modified By : Suvarna S.    Date : 05-May-2011
        /// Mod Reason  : Added code to fill group ref doc tab controls
        /// Modified By : Suvarna S.    Date : 13-May-2011
        /// Mod Reason  : Changed the values of comboboxes, 
        /// initially the text was coming as it was set all the time, 
        /// Now the selected values are stored into database, 
        /// so need to check whether the value is numeric then set 
        /// value as selected value
        /// </summary>
        private void FillControls()
        {
            // Get data from database
            this.objEquipmentList = new List<EquipmentSelectWithHeadName>();
            this.objEquipmentList = BL.Equipment.EquipmentSelectWithHeadNameSelect();
                    
            // If operation is edit or view
            if (this.id > 0)
            {
                // Filter data for selected id
                Entities.EquipmentSelectWithHeadName Equipment = this.objEquipmentList.Find(
                   delegate(Entities.EquipmentSelectWithHeadName e)
                   {
                       return e.ID == this.id;
                   }
                   );

                // If object is not null then assign values to controls
                if (Equipment != null)
                {
                    int n;

                    this.cboVendorName.SelectedValue = VC.ToInt32(Equipment.VendorID);

                    bool isNumeric = int.TryParse(Equipment.EquipmentGroup, out n);
                    if (isNumeric)
                    {
                        if (VC.ToInt32(this.cboGroup.SelectedValue) > 0)
                        {
                            BL.Equipment.FillAssetGroupCombo(this.cboGroup, true, SelectAllEnum.Select);
                            this.cboGroup.SelectedValue = VC.ToInt32(Equipment.EquipmentGroup);
                        }
                    }

                    bool isNumericGroup = int.TryParse(Equipment.EquipmentGroup, out n);
                    if (isNumericGroup)
                    { 
                        if (VC.ToInt32(this.cboGroup.SelectedValue) > 0)
                        {
                            BL.Equipment.FillCategoryCombo(this.cboCategory, true
                                , SelectAllEnum.Select
                                , VC.ToInt32(this.cboGroup.SelectedValue));
                            this.cboCategory.SelectedValue = VC.ToInt32(Equipment.Category);
                        }
                    }

                    bool isNumericCategory = int.TryParse(Equipment.Category, out n);
                    if (isNumericCategory)
                    {
                        if (VC.ToInt32(this.cboCategory.SelectedValue) > 0)
                        {
                            BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.Select
                                , VC.ToInt32(this.cboGroup.SelectedValue)
                                , VC.ToInt32(this.cboCategory.SelectedValue));
                            this.cboType.SelectedValue = VC.ToInt32(Equipment.Type);
                        }
                    }
                   
                    bool isNumericType = int.TryParse(Equipment.Type, out n);
                    if (isNumericType)
                    {
                        if (VC.ToInt32(this.cboType.SelectedValue) > 0)
                        {
                            BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                                , SelectAllEnum.Select, VC.ToInt32(this.cboGroup.SelectedValue)
                                , VC.ToInt32(this.cboCategory.SelectedValue), 
                                VC.ToInt32(this.cboType.SelectedValue));
                            this.cboSubassembly.SelectedValue = VC.ToInt32(Equipment.Subassembly);
                        }
                    }

                    bool isNumericSubassembly = int.TryParse(Equipment.Subassembly, out n);
                    if (isNumericSubassembly)
                    {
                        if (VC.ToInt32(this.cboSubassembly.SelectedValue) > 0)
                        {
                            BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                                , SelectAllEnum.Select, VC.ToInt32(this.cboGroup.SelectedValue)
                                , VC.ToInt32(this.cboCategory.SelectedValue)
                                , VC.ToInt32(this.cboType.SelectedValue)
                                , VC.ToInt32(this.cboSubassembly.SelectedValue));
                        }
                    }

                    bool isNumericDesignation = int.TryParse(Equipment.Designation, out n);
                    if (isNumericDesignation)
                    {
                        this.cboDesignation.SelectedValue = VC.ToInt32(Equipment.Designation);
                    }

                    if (Equipment.DateCommissioned != DateTime.MinValue)
                    {
                        this.dtpDateCommissioned.Value = Equipment.DateCommissioned.Value;
                    }

                    if (Equipment.DateDecommissioned != DateTime.MinValue)
                    {
                        this.dtpDateDecommissioned.Value = Equipment.DateDecommissioned.Value;
                        this.dtpDateDecommissioned.Checked = true;
                    }

                    this.txtManufacturer.Text = Equipment.Manufacturer;
                    this.txtModelNo.Text = Equipment.ModelNo;
                    this.txtSerialNo.Text = Equipment.SerialNo;
                    this.txtNotes.Text = Equipment.Notes;
                    this.txtElectricityType.Text = Equipment.ElectricityType;
                    this.txtFuseSize.Text = Equipment.FuseSize;
                    this.txtMaxCurrentDraw.Text = Equipment.MaxCurrentDraw;
                    this.txtCircuitBreakerSize.Text = Equipment.CircuitBreakerSize;
                    this.txtCompressedAirMinPressure.Text = Equipment.CompressedAirMinPressure;
                    this.txtCompressedAirMaxPressure.Text = Equipment.CompressedAirMaxPressure;
                    this.txtCompressedAirNominalPressure.Text =
                        Equipment.CompressedAirNominalPressure;
                    this.txtCompressedAirConsumption.Text = Equipment.CompressedAirConsumption;
                    this.txtNaturalGasConnectionSize.Text = Equipment.NaturalGasConnectionSize;
                    this.txtNaturalGasMinInletPressure.Text = Equipment.NaturalGasMinInletPressure;
                    this.txtNaturalGasMaxInletPressure.Text = Equipment.NaturalGasMaxInletPressure;
                    this.txtNaturalGasConsumption.Text = Equipment.NaturalGasConsumption;
                    this.txtNaturalGasIdealPnletPressure.Text =
                        Equipment.NaturalGasIdealPnletPressure;
                    this.txtSteamConnectionSize.Text = Equipment.SteamConnectionSize;
                    this.txtSteamMaxPressure.Text = Equipment.SteamMaxPressure;
                    this.txtSteamConsumption.Text = Equipment.SteamConsumption;
                    this.txtWaterConnectionSize.Text = Equipment.WaterConnectionSize;
                    this.txtWaterFlowRate.Text = Equipment.WaterFlowRate;
                    this.txtWaterMaxPressure.Text = Equipment.WateMaxPressure;
                    this.txtDrainSize.Text = Equipment.DrainSize;
                    this.txtDrainQty.Text = VC.ToString(Equipment.DrainQty);
                    this.txtHeight.Text = VC.ToString(Equipment.Height);
                    this.txtWidth.Text = VC.ToString(Equipment.Width);
                    this.txtWeight.Text = VC.ToString(Equipment.Weight);
                    this.txtDepth.Text = VC.ToString(Equipment.Depth);
                    this.cboBreakerPanel.Text = VC.ToString(Equipment.BreakerPanel);
                    this.cboCircuitBreakerNo.Text = VC.ToString(Equipment.CircuitBreakerNo);

                    this.dtFileList = BL.Equipment.GetRefDocs(VC.ToInt32(Equipment.ID));
                    this.SetRefDocList(this.dtFileList);
                }
            }
        }

        /// <summary>
        /// Function to disable controls in view mode.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableInViewMode()
        {            
            this.lstFileList.Enabled = false;
            this.btnRemoveFile.Enabled = false;
            this.btnOpenFile.Enabled = false;
            this.btnSelectFile.Enabled = false;
            this.txtSelectFile.Enabled = false;
            this.txtDisplayName.Enabled = false;
            this.btnAddFileToList.Enabled = false;
            this.cboVendorName.Enabled = false;
            this.cboGroup.Enabled = false;
            this.cboCategory.Enabled = false;
            this.cboType.Enabled = false;
            this.cboDesignation.Enabled = false;
            this.cboSubassembly.Enabled = false;
            this.txtManufacturer.Enabled = false;
            this.txtModelNo.Enabled = false;
            this.txtSerialNo.Enabled = false;
            this.dtpDateCommissioned.Enabled = false;
            this.dtpDateDecommissioned.Enabled = false;
            this.txtNotes.Enabled = false;
            this.txtElectricityType.Enabled = false;
            this.txtMaxCurrentDraw.Enabled = false;
            this.txtFuseSize.Enabled = false;
            this.txtCircuitBreakerSize.Enabled = false;
            this.cboBreakerPanel.Enabled = false;
            this.cboCircuitBreakerNo.Enabled = false;
            this.txtCompressedAirMinPressure.Enabled = false;
            this.txtCompressedAirMaxPressure.Enabled = false;
            this.txtCompressedAirNominalPressure.Enabled = false;
            this.txtCompressedAirConsumption.Enabled = false;
            this.txtNaturalGasConnectionSize.Enabled = false;
            this.txtNaturalGasMinInletPressure.Enabled = false;
            this.txtNaturalGasMaxInletPressure.Enabled = false;
            this.txtNaturalGasConsumption.Enabled = false;
            this.txtNaturalGasIdealPnletPressure.Enabled = false;
            this.txtWaterConnectionSize.Enabled = false;
            this.txtWaterFlowRate.Enabled = false;
            this.txtWaterMaxPressure.Enabled = false;
            this.txtSteamConnectionSize.Enabled = false;
            this.txtSteamMaxPressure.Enabled = false;
            this.txtSteamConsumption.Enabled = false;
            this.txtDrainSize.Enabled = false;
            this.txtHeight.Enabled = false;
            this.txtWeight.Enabled = false;
            this.txtDrainQty.Enabled = false;
            this.txtWidth.Enabled = false;
            this.txtDepth.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form input.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            return validateFlag;
        }

        /// <summary>
        /// Function sets values to the object of equipment entity.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By : Suvarna S.    Date : 20-Apr-2011
        /// Mod Reason  : Added code to get group and category combo box
        /// Modified By : Suvarna S.    Date : 13-May-2011
        /// Mod Reason  : Changed values of comboboxes. 
        /// Initally the text was set as it is now selected values are set.
        /// </summary>       
        private void SetValues()
        {
            this.objEquipment = new Entities.Equipment();
            
            if ((this.cboGroup.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboGroup.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.EquipmentGroup = string.Empty;
            }
            else
            {
                this.objEquipment.EquipmentGroup = VC.ToString(this.cboGroup.SelectedValue);
            }

            if ((this.cboCategory.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboCategory.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.Category = string.Empty;
            }
            else
            {
                this.objEquipment.Category = VC.ToString(this.cboCategory.SelectedValue);
            }

            if ((this.cboDesignation.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboDesignation.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.Designation = string.Empty;
            }
            else
            {
                this.objEquipment.Designation = VC.ToString(this.cboDesignation.SelectedValue);
            }

            if ((this.cboType.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboType.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.Type = string.Empty;
            }
            else
            {
                this.objEquipment.Type = VC.ToString(this.cboType.SelectedValue);
            }

            if ((this.cboSubassembly.Text.Trim() == VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboSubassembly.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.Subassembly = string.Empty;
            }
            else
            {
                this.objEquipment.Subassembly = VC.ToString(this.cboSubassembly.SelectedValue);
            }

            this.objEquipment.DateCommissioned = this.dtpDateCommissioned.Value;

            if (this.dtpDateDecommissioned.Checked)
            {
                this.objEquipment.DateDecommissioned = this.dtpDateDecommissioned.Value;
            }
            else
            {
                this.objEquipment.DateDecommissioned = Convert.ToDateTime(DateTime.MinValue);
            }
           
            this.objEquipment.Manufacturer = this.txtManufacturer.Text.Trim();
            this.objEquipment.ModelNo = this.txtModelNo.Text.Trim();
            this.objEquipment.SerialNo = this.txtSerialNo.Text.Trim();
            this.objEquipment.ElectricityType = this.txtElectricityType.Text.Trim();
            this.objEquipment.FuseSize = this.txtFuseSize.Text.Trim();
            this.objEquipment.MaxCurrentDraw = this.txtMaxCurrentDraw.Text.Trim();
            this.objEquipment.CircuitBreakerSize = this.txtCircuitBreakerSize.Text.Trim();
            this.objEquipment.CompressedAirMinPressure = this.txtCompressedAirMinPressure.Text.Trim();
            this.objEquipment.CompressedAirMaxPressure = this.txtCompressedAirMaxPressure.Text.Trim();
            this.objEquipment.CompressedAirNominalPressure = 
                this.txtCompressedAirNominalPressure.Text.Trim();
            this.objEquipment.CompressedAirConsumption = this.txtCompressedAirConsumption.Text.Trim();
            this.objEquipment.NaturalGasConnectionSize = this.txtNaturalGasConnectionSize.Text.Trim();
            this.objEquipment.NaturalGasMinInletPressure = 
                this.txtNaturalGasMinInletPressure.Text.Trim();
            this.objEquipment.NaturalGasMaxInletPressure = 
                this.txtNaturalGasMaxInletPressure.Text.Trim();
            this.objEquipment.NaturalGasConsumption = this.txtNaturalGasConsumption.Text.Trim();
            this.objEquipment.NaturalGasIdealPnletPressure = 
                this.txtNaturalGasIdealPnletPressure.Text.Trim();
            this.objEquipment.SteamConnectionSize = this.txtSteamConnectionSize.Text.Trim();
            this.objEquipment.SteamMaxPressure = this.txtSteamMaxPressure.Text.Trim();
            this.objEquipment.SteamConsumption = this.txtSteamConsumption.Text.Trim();
            this.objEquipment.WaterConnectionSize = this.txtWaterConnectionSize.Text.Trim();
            this.objEquipment.WaterFlowRate = this.txtWaterFlowRate.Text.Trim();
            this.objEquipment.WateMaxPressure = this.txtWaterMaxPressure.Text.Trim();
            this.objEquipment.DrainSize = this.txtDrainSize.Text.Trim();
            this.objEquipment.DrainQty = VC.ToInt32(this.txtDrainQty.Text.Trim());
            this.objEquipment.Height = VC.ToInt32(this.txtHeight.Text.Trim());
            this.objEquipment.Width = VC.ToInt32(this.txtWidth.Text.Trim());
            this.objEquipment.Weight = VC.ToInt32(this.txtWeight.Text.Trim());
            this.objEquipment.Depth = VC.ToInt32(this.txtDepth.Text.Trim());
            this.objEquipment.RefDocPath = string.Empty;
            this.objEquipment.Notes = this.txtNotes.Text.Trim();

            if ((this.cboBreakerPanel.Text.Trim() == 
                VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboBreakerPanel.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.BreakerPanel = string.Empty;
            }
            else
            {
                this.objEquipment.BreakerPanel = this.cboBreakerPanel.Text.Trim();
            }

            if ((this.cboCircuitBreakerNo.Text.Trim() == 
                VC.ToString("<" + SelectAllEnum.Select + ">").Trim())
                || (this.cboCircuitBreakerNo.Text.Trim() == VC.ToString("System.Data.DataRowView")))
            {
                this.objEquipment.CircuitBreakerNo = string.Empty;
            }
            else
            {
                this.objEquipment.CircuitBreakerNo = this.cboCircuitBreakerNo.Text.Trim();
            }
        }

        /// <summary>
        /// Function interacts with equipment entity and updates database record for given entity.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By : Suvarna S.    Date : 20-Apr-2011
        /// Mod Reason  : To insert group and category values to database
        /// </summary>
        /// <returns>bool</returns>
        private bool EquipmentEdit()
        {
            // Set values to entity object
            this.SetValues();

            // Update Equipment table
            BL.Equipment.EquipmentUpdate(this.objEquipment, this.id
                , VC.ToInt32(this.cboVendorName.SelectedValue));

            // Delete all the entries of ref document for selected id and add all them again
            BL.Equipment.EquipmentRefDocDelete(Id);

            // Add entry to ref docs
            if (this.dtFileList != null)
            {
                foreach (DataRow dtRow in this.dtFileList.Rows)
                {
                    BL.Equipment.EquipmentReferenceDocInsert(this.Id
                       , VC.ToString(dtRow["DisplayName"])
                       , VC.ToString(dtRow["FilePath"]));
                }
            }

            return true;
        }

        /// <summary>
        /// Function interacts with equipment entity and inserts record into database.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By : Suvarna S.    Date : 20-Apr-2011
        /// Mod Reason  : To update group and category values to database
        /// </summary>
        /// <returns>bool</returns>
        private bool EquipmentCreate()
        {
            // Set values to entity object
            this.SetValues();

            // Add entry in Equipment table
            this.Id = BL.Equipment.EquipmentInsert(this.objEquipment, 
                VC.ToInt32(this.cboVendorName.SelectedValue));
            
            // Add entry to ref docs
            if (this.dtFileList != null)
            {
                foreach (DataRow dtRow in this.dtFileList.Rows)
                {
                    BL.Equipment.EquipmentReferenceDocInsert(this.Id
                        , VC.ToString(dtRow["DisplayName"])
                        , VC.ToString(dtRow["FilePath"])); 
                }
            }

            return true;
        }

        /// <summary>
        /// Function performs ok/ save click action.
        /// Created By  : Suvarna S.    Date : 22-Feb-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool OnOkClick()
        {
            bool okFlag = true;

            if (this.ValidateForm())
            {
                switch (this.operation)
                {
                    case OperationEnum.Create:
                        if (!this.EquipmentCreate())
                        {
                            okFlag = false;
                        }
                        break;

                    case OperationEnum.Edit:
                        if (!this.EquipmentEdit())
                        {
                            okFlag = false;
                        };
                        break;

                    default:
                        break;
                }
            }
            else
            {
                okFlag = false;
            }

            return okFlag;
        }

        /// <summary>
        /// Function opens file open dialog box and gets the file name.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSelectFileClick()
        {
            this.dialog.Filter = "All files (*.*)|*.*";

            if (string.IsNullOrEmpty(this.preservedInitialDirectory))
            {
                this.dialog.InitialDirectory = "c:\\";
            }
            else
            {
                this.dialog.InitialDirectory = this.preservedInitialDirectory;
            }

            this.dialog.Title = "Select a pdf file";
            this.dialog.FilterIndex = 2;
            this.dialog.RestoreDirectory = true;

            Stream myStream = null;

            if (this.dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    if ((myStream = this.dialog.OpenFile()) != null)
                    {
                        using (myStream)
                        {
                            this.txtSelectFile.Text = this.dialog.FileName;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: Could not read file from disk. Original error: " + 
                        ex.Message);
                }
            }
        }

        /// <summary>
        /// Function opens selected file in appropriate option.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOpenFileClick()
        {
            DataRow dtRow = this.dtFileList.Rows[this.lstFileList.SelectedIndex];
            string fileName = VC.ToString(dtRow["FilePath"]);
            System.Diagnostics.Process.Start(fileName);
            System.IO.FileInfo file = new FileInfo(fileName);
            this.preservedInitialDirectory = VC.ToString(file.Directory);
        }

        /// <summary>
        /// Function adds selected file into datatable and binds datatable to list box.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnAddFileToListClick()
        {
            if (this.dtFileList == null)
            {
                this.dtFileList = new DataTable();
                this.dtFileList.Columns.Add("ID");
                this.dtFileList.Columns.Add("EquipmentID");
                this.dtFileList.Columns.Add("DisplayName");
                this.dtFileList.Columns.Add("FilePath");

                DataRow dtRow = this.dtFileList.NewRow();
                dtRow["EquipmentID"] = this.id;
                dtRow["DisplayName"] = this.txtDisplayName.Text.Trim();
                dtRow["FilePath"] = this.txtSelectFile.Text.Trim();

                this.dtFileList.Rows.Add(dtRow);

                this.SetRefDocList(dtFileList);
            }
            else
            {
                DataRow dtRow = this.dtFileList.NewRow();
                dtRow["EquipmentID"] = this.Id;
                dtRow["DisplayName"] = this.txtDisplayName.Text.Trim();
                dtRow["FilePath"] = this.txtSelectFile.Text.Trim();

                this.dtFileList.Rows.Add(dtRow);

                this.SetRefDocList(this.dtFileList);
            }

            this.lstFileList.SelectedIndex = this.lstFileList.Items.Count - 1;
        }

        /// <summary>
        /// Function does list settings for ref doc list.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :  
        /// Mod Reason  :   
        /// </summary>
        private void SetRefDocList(DataTable dtFiles)
        {
            this.lstFileList.DataSource = dtFiles;
            this.lstFileList.DisplayMember = "DisplayName";
            this.lstFileList.ValueMember = "ID";

            if (this.lstFileList.Items.Count > 0)
            {
                this.lstFileList.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Function removes row from datatable and also from listbox.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnRemoveFileClick()
        {
            DataRow dtRow = this.dtFileList.Rows[this.lstFileList.SelectedIndex];
            this.dtFileList.Rows.Remove(dtRow);
        }

        /// <summary>
        /// Function sets values into textboxes on file name list selected index changes.
        /// Created By  : Suvarna S.    Date : 05-May-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFileListSelectedIndexChanged()
        {
            if (this.lstFileList.SelectedIndex >= 0)
            {
                DataRow dtRow = this.dtFileList.Rows[this.lstFileList.SelectedIndex];
                this.txtSelectFile.Text = VC.ToString(dtRow["FilePath"]);
                this.txtDisplayName.Text = VC.ToString(dtRow["DisplayName"]);
            }
        }

        #endregion Functions

        #region Events

        private void EquipmentForm_Load(object sender, EventArgs e)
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
                if (this.OnOkClick())
                {
                    this.Close();
                }
                else
                {
                    this.drResult = DialogResult.Cancel;
                }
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
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            } 
        }

        private void EquipmentForm_KeyDown(object sender, KeyEventArgs e)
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

        private void txtNotes_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpElectrical;
                this.txtElectricityType.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }       

        private void txtCompressedAirConsumption_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpNaturalGas;
                this.txtNaturalGasConnectionSize.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtNaturalGasIdealPnletPressure_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpWater;
                this.txtWaterConnectionSize.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtWaterMaxPressure_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpSteam;
                this.txtSteamConnectionSize.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtSteamConsumption_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpParts;
                this.txtDrainSize.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSelectFileClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOpenFileClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }   
        }        

        private void btnAddFileToList_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnAddFileToListClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void lstFileList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.OnFileListSelectedIndexChanged();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }       

        private void btnRemoveFile_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnRemoveFileClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }                     

        private void cboCircuitBreakerNo_Leave(object sender, EventArgs e)
        {
            try
            {
                this.tabEquipmentInfo.SelectedTab = this.tpCompressedAir;
                this.txtCompressedAirMinPressure.Focus();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }       

        private void cboGroup_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboGroup.Text.Trim() != "System.Data.DataRowView")
                    && (this.cboGroup.Text.Trim() != "<" +
                    VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblAssetGroupInfoValue.Text = this.cboGroup.Text.Trim();
                }
                else
                {
                    this.lblAssetGroupInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void cboCategory_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboCategory.Text.Trim() != "System.Data.DataRowView")
                    && (this.cboCategory.Text.Trim() != "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblCategoryInfoValue.Text = this.cboCategory.Text.Trim();
                }
                else
                {
                    this.lblCategoryInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboType_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboType.Text.Trim() != "System.Data.DataRowView")
                     && (this.cboType.Text.Trim() != "<" + 
                     VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblTypeInfoValue.Text = this.cboType.Text.Trim();
                }
                else
                {
                    this.lblTypeInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboDesignation_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboDesignation.Text.Trim() != "System.Data.DataRowView")
                    && (this.cboDesignation.Text.Trim() != "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblDesignationInfoValue.Text = this.cboDesignation.Text.Trim();
                }
                else
                {
                    this.lblDesignationInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtModelNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txtModelNo.Text.Trim() != string.Empty)
                {
                    this.lblModelInfoValue.Text = this.txtModelNo.Text.Trim();
                }
                else
                {
                    this.lblModelInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtSerialNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txtSerialNo.Text.Trim() != string.Empty)
                {
                    this.lblSerialNoInfoValue.Text = this.txtSerialNo.Text.Trim();
                }
                else
                {
                    this.lblSerialNoInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void cboGroup_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboGroup.Text.Trim() == "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategory, true
                        , SelectAllEnum.Select, 0);                   
                }
                else
                {
                    BL.Equipment.FillCategoryCombo(this.cboCategory, true, SelectAllEnum.Select
                        , VC.ToInt32(this.cboGroup.SelectedValue));
                }

                BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.Select, 0, 0);
                BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                    , SelectAllEnum.Select, 0, 0, 0);
                BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                    , SelectAllEnum.Select, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategory.Text.Trim() == "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    if (VC.ToInt32(this.cboGroup.SelectedValue) != 0)
                    {
                        BL.Equipment.FillCategoryCombo(this.cboCategory, true
                        , SelectAllEnum.Select, VC.ToInt32(this.cboGroup.SelectedValue));
                    }
                    else
                    {
                        BL.Equipment.FillCategoryCombo(this.cboCategory, true
                            , SelectAllEnum.Select, 0);
                    }
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.Select, 0, 0);
                    BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                        , SelectAllEnum.Select, 0, 0, 0);
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select, 0, 0, 0, 0);
                }
                else
                {
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.Select
                        , VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue));
                    BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                        , SelectAllEnum.Select, 0, 0, 0);
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select, 0, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboType.Text.Trim() == "<" + VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    if (((VC.ToInt32(this.cboGroup.SelectedValue)) != 0) 
                        && (VC.ToInt32(this.cboCategory.SelectedValue) != 0))
                    {
                        BL.Equipment.FillTypeCombo(this.cboType, true
                            , SelectAllEnum.Select, VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue));
                    }
                    else
                    {
                        BL.Equipment.FillTypeCombo(this.cboType, true
                            , SelectAllEnum.Select, 0, 0);
                    }
                    BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                        , SelectAllEnum.Select, 0, 0, 0);
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select, 0, 0, 0, 0);
                }
                else
                {
                    BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                        , SelectAllEnum.Select
                        , VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue)
                        , VC.ToInt32(this.cboType.SelectedValue));
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select, 0, 0, 0, 0);
                }                              
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboSubassembly_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboSubassembly.Text.Trim() != "System.Data.DataRowView")
                    && (this.cboSubassembly.Text.Trim() != "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblSubassemblyInfoValue.Text = this.cboSubassembly.Text.Trim();
                }
                else
                {
                    this.lblSubassemblyInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboSubassembly_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboSubassembly.Text.Trim() == "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">")
                {
                    if (((VC.ToInt32(this.cboGroup.SelectedValue)) != 0)
                        && (VC.ToInt32(this.cboCategory.SelectedValue) != 0)
                        && (VC.ToInt32(this.cboType.SelectedValue)) != 0)
                    {
                        BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                            , SelectAllEnum.Select
                            , VC.ToInt32(this.cboGroup.SelectedValue)
                            , VC.ToInt32(this.cboCategory.SelectedValue)
                            , VC.ToInt32(this.cboType.SelectedValue));
                    }
                    else
                    {
                        BL.Equipment.FillSubassemblyCombo(this.cboSubassembly, true
                            , SelectAllEnum.Select, 0, 0, 0);
                    }
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select, 0, 0, 0, 0);
                }
                else
                {
                    BL.Equipment.FillDesignationCombo(this.cboDesignation, true
                        , SelectAllEnum.Select
                        , VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue)
                        , VC.ToInt32(this.cboType.SelectedValue)
                        , VC.ToInt32(this.cboSubassembly.SelectedValue));
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void cboVendorName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.cboVendorName.Text.Trim() != "System.Data.DataRowView")
                    && (this.cboVendorName.Text.Trim() != "<" + 
                    VC.ToString(Enums.SelectAllEnum.Select) + ">"))
                {
                    this.lblVendorInfoValue.Text = this.cboVendorName.Text.Trim();
                }
                else
                {
                    this.lblVendorInfoValue.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events        
    }
}