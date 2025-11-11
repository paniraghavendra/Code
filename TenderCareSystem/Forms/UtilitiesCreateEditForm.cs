using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UtilitiesCreateEditForm.cs - File name : This class file is the code behind file 
    /// for UtilitiesCreateEditForm, 
    /// which is used to view, create, edit and delete Utilities And Supplies
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/04/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class UtilitiesCreateEditForm : BaseForm
    {
        #region Private variables
                
        private int id;
        private string utilityItemName;
        private OperationEnum operation;
        private DialogResult drResult;
        private UtilityItem utilityItem;
        private List<UtilityItem> objUtilityItem;
        private string menuName = string.Empty;

        #endregion Private variables

        #region Public properties

        public int Id
        {
            set
            {
                id = value;
            }
            get
            {
                return id;
            }
        }

        public DialogResult DrResult
        {
            set
            {
                drResult = value;
            }
            get
            {
                return drResult;
            }
        }

        public UtilityItem UtilityItem
        {
            set
            {
                utilityItem = value;
            }
            get
            {
                return utilityItem;
            }
        }

        #endregion Public properties

        #region Constructors

        public UtilitiesCreateEditForm()
        {
            InitializeComponent();
        }

        public UtilitiesCreateEditForm(OperationEnum Mode, string menu)
        {
            InitializeComponent();            
            operation = Mode;
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>
        public void DisableInViewMode()
        {
            grpUtilitiesAndSuppliesInfo.Enabled = false;
            btnOK.Enabled = false;
            btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            //if (string.IsNullOrEmpty(txtDaysBetweenInventories.Text.Trim()) || VC.ToInt32(txtDaysBetweenInventories.Text.Trim()) == 0)
            //{
            //    errorProvider.SetError(txtDaysBetweenInventories, "Please enter Days Between Inventories");
            //    txtDaysBetweenInventories.Select();
            //    validateFlag = false;
            //}

            //if (string.IsNullOrEmpty(txtReorderLevel.Text.Trim()) || VC.ToInt32(txtReorderLevel.Text.Trim()) == 0)
            //{
            //    errorProvider.SetError(txtReorderLevel, "Please enter Reorder Level");
            //    txtReorderLevel.Select();
            //    validateFlag = false;
            //}

            //if (string.IsNullOrEmpty(txtQuantityOnOrder.Text.Trim()) || VC.ToInt32(txtQuantityOnOrder.Text.Trim()) == 0)
            //{
            //    errorProvider.SetError(txtQuantityOnOrder, "Please enter Quantity On Order");
            //    txtQuantityOnOrder.Select();
            //    validateFlag = false;
            //}

            //if (string.IsNullOrEmpty(txtQuantityOnHand.Text.Trim()) || VC.ToInt32(txtQuantityOnHand.Text.Trim()) == 0)
            //{
            //    errorProvider.SetError(txtQuantityOnHand, "Please enter Quantity On Hand");
            //    txtQuantityOnHand.Select();
            //    validateFlag = false;
            //}     
       
            if(VC.ToDecimal(txtCostperUnit.Text.Trim()) == 0)
            {
                errorProvider.SetError(txtCostperUnit, "Please enter Cost per Unit");
                txtCostperUnit.Select();
                validateFlag = false;
            }

            if (cboUnitOfMeasurement.SelectedIndex == 0)
            {
                errorProvider.SetError(cboUnitOfMeasurement, "Please select Unit of Measure");
                cboUnitOfMeasurement.Select();
                validateFlag = false;
            }

            if (string.IsNullOrEmpty(txtUtilityItem.Text.Trim()))
            {
                errorProvider.SetError(txtUtilityItem, "Please enter Utility Item");
                txtUtilityItem.Select();
                validateFlag = false;
            }

            //if (validateFlag)
            //{
            //    int result = Classes.Common.CompareDates(dtpLastPhysicalInventory.Value.ToShortDateString(), Classes.Common.GetServerDate().ToShortDateString());
            //    if (result == 1)
            //    {
            //        Classes.Common.ShowMessage("Last physical inventory date should be less or equal to current date.");
            //        dtpLastPhysicalInventory.Value = Classes.Common.GetServerDate();
            //        dtpLastPhysicalInventory.Focus();
            //        dtpLastPhysicalInventory.Select();
            //        validateFlag = false;
            //    }
            //}

            //if (validateFlag)
            //{
            //    int result1 = Classes.Common.DateDifference(dtpLastPhysicalInventory.Value, dtpNextInventory.Value);
            //    if (result1 != Convert.ToInt32(txtDaysBetweenInventories.Text))
            //    {
            //        Classes.Common.ShowMessage("Number of days between Last Physical Inventory and Next Inventory are not matching.");
            //        dtpNextInventory.Value = Classes.Common.GetServerDate();
            //        dtpNextInventory.Focus();
            //        dtpNextInventory.Select();
            //        validateFlag = false;
            //    }
            //}

            if ((!string.IsNullOrEmpty(txtUtilityItem.Text.Trim())) && (objUtilityItem != null))
            {
                Entities.UtilityItem UtilityItem = objUtilityItem.Find(
                    delegate(Entities.UtilityItem c)
                    {
                        return (c.Name == txtUtilityItem.Text.Trim())
                            && (c.IsDeleted == false);
                    }
                    );

                if (UtilityItem != null)
                {
                    if (UtilityItem.Name == txtUtilityItem.Text.Trim())
                    {
                        if (utilityItemName == txtUtilityItem.Text.Trim())
                        {
                            if (operation != OperationEnum.Edit)
                            {
                                Classes.Common.ShowMessage("Utility Item already exists");
                                txtUtilityItem.Select();
                                validateFlag = false;
                            }
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Utility Item already exists");
                            txtUtilityItem.Select();
                            validateFlag = false;
                        }
                    }
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function to set values to entity object
        /// </summary>
        private void SetValues()
        {
            utilityItem = new Entities.UtilityItem();
            utilityItem.Name = txtUtilityItem.Text.Trim();
            //utilityItem.UnitOfMeasurement = Convert.ToByte(cboUnitOfMeasurement.SelectedIndex);
            utilityItem.UnitOfMeasurement = cboUnitOfMeasurement.Text.Trim();
            utilityItem.CostPerUnit = Convert.ToDecimal(txtCostperUnit.Text.Trim());
            utilityItem.QuantityOnHand = Convert.ToDecimal(txtQuantityOnHand.Text.Trim());
            utilityItem.QuantityOnOrder = Convert.ToDecimal(txtQuantityOnOrder.Text.Trim());
            utilityItem.DateExpected = Convert.ToDateTime(dtpDateExpected.Value.ToShortDateString());
            utilityItem.ReorderLevel = Convert.ToDecimal(txtReorderLevel.Text);
            utilityItem.LastPhysicalInventory = Convert.ToDateTime(dtpLastPhysicalInventory.Value.ToShortDateString());
            utilityItem.NextInventory = DateTime.Now;
            utilityItem.DaysBetweenInventories = Convert.ToInt32(txtDaysBetweenInventories.Text);
            utilityItem.MeterReading = this.txtMeterReading.Text.Trim();
            utilityItem.RateColumnHeading = this.txtRateColumnHeading.Text.Trim();
            utilityItem.Multiplier = this.txtMultiplier.Text.Trim();
            utilityItem.RateFormat = this.cboRateFormat.Text.Trim();
            utilityItem.Unit = this.txtUnit.Text.Trim();
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// </summary>
        private bool UtilityItemInsert()
        {            
            SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<UtilityItemInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.UtilityItemInsert(utilityItem.Name
                    , utilityItem.UnitOfMeasurement
                    , utilityItem.CostPerUnit
                    , utilityItem.QuantityOnHand
                    , utilityItem.QuantityOnOrder
                    , utilityItem.DateExpected, utilityItem.ReorderLevel
                    , utilityItem.LastPhysicalInventory, utilityItem.NextInventory
                    , utilityItem.DaysBetweenInventories, 1
                    , utilityItem.MeterReading
                    , TenderCareInformationSystemForm.UserID, DateTime.Now
                    , utilityItem.RateColumnHeading, utilityItem.Multiplier
                    , utilityItem.RateFormat, utilityItem.Unit);
            utilityItem.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = utilityItem.ID;

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.UtilitiesAndSupplies, VC.ToString(utilityItem.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            return true;                    
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool UtilityItemUpdate()
        {
            SetValues();            

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UtilityItemUpdate(id, utilityItem.Name
                            , utilityItem.UnitOfMeasurement
                            , utilityItem.CostPerUnit
                            , utilityItem.QuantityOnHand
                            , utilityItem.QuantityOnOrder
                            , utilityItem.DateExpected, utilityItem.ReorderLevel
                            , utilityItem.LastPhysicalInventory, utilityItem.NextInventory
                            , utilityItem.DaysBetweenInventories, 1
                            , utilityItem.MeterReading
                            , TenderCareInformationSystemForm.UserID, DateTime.Now
                            , utilityItem.RateColumnHeading, utilityItem.Multiplier
                            , utilityItem.RateFormat, utilityItem.Unit);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.UtilitiesAndSupplies, VC.ToString(id), "");

            return true;
        }

        /// <summary>
        /// Function sets Isdelete flag to true into database through form EDM
        /// </summary>
        public bool UtilityItemDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.UtilityItemDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.UtilitiesAndSupplies, VC.ToString(id), "");

            return true;
        }        

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// </summary>
        private void FillControls()
        {
            objUtilityItem = new List<UtilityItem>();
            objUtilityItem = BL.UtilityItem.UtilityItemSelect(1);

            BL.UtilityItem.FillUnitOfMeasurementCombo(cboUnitOfMeasurement, true, SelectAllEnum.Select, 1);

            if (id > 0)
            {                
                Entities.UtilityItem UtilityItem = objUtilityItem.Find(
                    delegate(Entities.UtilityItem c)
                    {
                        return c.ID == id;
                    }
                    );

                if (UtilityItem != null)
                {
                    txtUtilityItem.Text = UtilityItem.Name;
                    utilityItemName = UtilityItem.Name;
                    cboUnitOfMeasurement.Text = UtilityItem.UnitOfMeasurement;
                    txtCostperUnit.Text = Convert.ToString(UtilityItem.CostPerUnit);
                    txtQuantityOnHand.Text = Convert.ToString(UtilityItem.QuantityOnHand);
                    txtQuantityOnOrder.Text = Convert.ToString(UtilityItem.QuantityOnOrder);
                    dtpDateExpected.Value = Convert.ToDateTime(UtilityItem.DateExpected);
                    txtReorderLevel.Text = Convert.ToString(UtilityItem.ReorderLevel);
                    dtpLastPhysicalInventory.Value = Convert.ToDateTime(UtilityItem.LastPhysicalInventory);
                    txtDaysBetweenInventories.Text = Convert.ToString(UtilityItem.DaysBetweenInventories);
                    this.txtMeterReading.Text = Convert.ToString(UtilityItem.MeterReading);
                    this.txtRateColumnHeading.Text = Convert.ToString(UtilityItem.RateColumnHeading);
                    this.txtMultiplier.Text = Convert.ToString(UtilityItem.Multiplier);
                    this.cboRateFormat.Text = Convert.ToString(UtilityItem.RateFormat);
                    this.txtUnit.Text = Convert.ToString(UtilityItem.Unit);
                }
            }

            fillChemicals();

            this.cboChemicals.SelectedIndex = 0;
            this.cboChemicalType.SelectedIndex = 0;
        }

        private void fillChemicals()
        {
            DataTable dt = BL.UtilityItem.ChemicalsAllSelect();

            // Bind the DataTable to the ComboBox
            cboChemicals.DataSource = dt;
            cboChemicals.DisplayMember = "Name"; // Column name to display
            cboChemicals.ValueMember = "Id";     // Assuming there's an "Id" column for the value

            // Optional: Set a default selection (if needed)
            if (cboChemicals.Items.Count > 0)
            {
                cboChemicals.SelectedIndex = 0; // Select the first item by default
            }
            else
            {
                cboChemicals.SelectedIndex = -1; // Clear selection if no items exist
            }

        }

        #endregion Functions                      

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function performs insert, update and delete operation.
        /// It calls ValidateForm(). if Input is valid it will ask for confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {           
            bool flagPerformInsert = false;

             switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        flagPerformInsert = UtilityItemInsert();                        
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                case OperationEnum.Edit:
                    if (ValidateForm())
                    {
                        flagPerformInsert = UtilityItemUpdate();
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    
                    break;

                case OperationEnum.Delete:
                    drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                    if (drResult == System.Windows.Forms.DialogResult.Yes)
                    {
                        flagPerformInsert = UtilityItemDelete();                        
                    }
                    else
                    {
                        flagPerformInsert = false;
                    }
                    break;

                default:                    
                    break;
            }
            return flagPerformInsert;
        }

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        /// </summary>       
        private void OnFormLoad()
        {
            this.Text = this.menuName + " [" + operation + "]";
                        
            FillControls();
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
        
        private void UtilitiesCreateEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();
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
                if (OnOkClick())
                {
                    Close();
                }
                else
                {
                    drResult = DialogResult.Cancel;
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
                drResult = DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtUtilityItem_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtUtilityItem, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCostperUnit_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtCostperUnit, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtQuantityOnHand_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtQuantityOnHand, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtQuantityOnOrder_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtQuantityOnOrder, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtReorderLevel_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtReorderLevel, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDaysBetweenInventories_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtDaysBetweenInventories, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void UtilitiesCreateEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception)
            {
                // Exception is not displayed
                // Becouse its will display message for every key press.        
            }
        }

        private void cboUnitOfMeasurement_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboUnitOfMeasurement, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}