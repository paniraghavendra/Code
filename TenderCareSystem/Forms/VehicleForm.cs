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

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// VehicleForm.cs - File name : This class file is the code behind file 
    /// for VehicleForm, which is used to create, edit, delete vehicles from database.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 09-April-2012
    /// Modified By     : Suvarna S.
    /// Modified Date   : 10-April-2012
    /// Modified Reason : Continued working.
    /// </history>

    public partial class VehicleForm : Form
    {
        #region Variables

        private int id = 0;
        private DialogResult drResult;
        private OperationEnum operation;
        private string menuName = string.Empty;
        //private List<Entities.Vehicle> objVehicleList;
        private Entities.Vehicle objVehicle;
        private string vendorName = string.Empty;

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

        public VehicleForm()
        {
            InitializeComponent();
        }

        public VehicleForm(OperationEnum mode, string mnuName)
        {
            InitializeComponent();
            this.operation = mode;
            this.menuName = mnuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to disable controls in view mode
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableInViewMode()
        {
            try
            {
                this.grpVehicle.Enabled = false;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs form load actions and settings.       
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :     
        /// </summary>
        private void OnFormLoad()
        {
            try
            {
                // Fill driver combo box
                this.cboDriver = BL.User.FillUserComboboxForDriver(
                    this.cboDriver, true, SelectAllEnum.Select);

                // Function fills controls in edit and view mode
                this.FillControls();

                this.Text = this.menuName + " [" + this.operation + "]";
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function fills controls in edit and view mode
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        private void FillControls()
        {
            try
            {
                if (this.id > 0)
                {
                    // Get data from vehicle
                    DataTable dtVehicleSingle = BL.Vehicle.VehicleDataSingle(this.id);

                    if ((dtVehicleSingle != null) && (dtVehicleSingle.Rows.Count > 0))
                    {
                        this.txtMake.Text = VC.ToString(dtVehicleSingle.Rows[0]["Make"]);
                        this.txtModel.Text = VC.ToString(dtVehicleSingle.Rows[0]["Model"]);
                        this.txtStyle.Text = VC.ToString(dtVehicleSingle.Rows[0]["Style"]);
                        this.txtColor.Text = VC.ToString(dtVehicleSingle.Rows[0]["Color"]);
                        this.txtDoors.Text = VC.ToString(dtVehicleSingle.Rows[0]["Doors"]);
                        this.txtLicensePlate.Text = 
                            VC.ToString(dtVehicleSingle.Rows[0]["LicensePlate"]);
                        this.txtState.Text = VC.ToString(dtVehicleSingle.Rows[0]["State"]);
                        this.cboDriver.SelectedValue = 
                            VC.ToString(dtVehicleSingle.Rows[0]["Driver"]);
                        this.txtPhoneNumber1.Text = 
                            VC.ToString(dtVehicleSingle.Rows[0]["PhoneNumber1"]);
                        this.txtDriver.Text = VC.ToString(dtVehicleSingle.Rows[0]["AdditionalInfo1"]);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function validates form input before saving into database
        /// It checks for duplicate values as well
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            try
            {
                if (this.cboDriver.SelectedIndex == 0)
                {
                    if (string.IsNullOrEmpty(this.txtDriver.Text.Trim()))
                    {
                        this.errorProvider.SetError(this.cboDriver, "Please enter driver");
                        this.cboDriver.Select();
                        validateFlag = false;
                    }
                }

                if (string.IsNullOrEmpty(this.txtState.Text.Trim()))
                {
                    this.errorProvider.SetError(this.txtState, "Please enter state");
                    this.txtState.Select();
                    validateFlag = false;
                }

                if (string.IsNullOrEmpty(this.txtLicensePlate.Text.Trim()))
                {
                    this.errorProvider.SetError(this.txtLicensePlate, "Please enter license plate");
                    this.txtLicensePlate.Select();
                    validateFlag = false;
                }

                if (string.IsNullOrEmpty(this.txtModel.Text.Trim()))
                {
                    this.errorProvider.SetError(this.txtModel, "Please enter model");
                    this.txtModel.Select();
                    validateFlag = false;
                }

                if (string.IsNullOrEmpty(this.txtMake.Text.Trim()))
                {
                    this.errorProvider.SetError(this.txtMake, "Please enter make");
                    this.txtMake.Select();
                    validateFlag = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }

            return validateFlag;
        }

        /// <summary>
        /// Function sets values to entity objects before saving data into database
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary>        
        private void SetValues()
        {
            try
            {
                this.objVehicle = new Entities.Vehicle();
                this.objVehicle.ID = this.id;
                this.objVehicle.Make = this.txtMake.Text.Trim();
                this.objVehicle.Model = this.txtModel.Text.Trim();
                this.objVehicle.Style = this.txtStyle.Text.Trim();
                this.objVehicle.Color = this.txtColor.Text.Trim();
                this.objVehicle.Doors = this.txtDoors.Text.Trim();
                this.objVehicle.LicensePlate = this.txtLicensePlate.Text.Trim();
                this.objVehicle.State = this.txtState.Text.Trim();
                this.objVehicle.Driver = Convert.ToString(this.cboDriver.SelectedValue);
                this.objVehicle.PhoneNumber1 = this.txtPhoneNumber1.Text.Trim();
                this.objVehicle.PhoneNumber2 = string.Empty;
                this.objVehicle.PhoneNumber3 = string.Empty;
                this.objVehicle.PhoneNumber4 = string.Empty;
                this.objVehicle.PhoneNumber5 = string.Empty;
                this.objVehicle.IsLocked = false;
                this.objVehicle.IsDeleted = false;

                if (this.operation == OperationEnum.Create)
                {
                    this.objVehicle.CreatedBy = TenderCareInformationSystemForm.UserID;
                    this.objVehicle.CreatedDate = DateTime.Now;
                }
                else if (this.operation == OperationEnum.Edit)
                {
                    this.objVehicle.ModifiedBy = TenderCareInformationSystemForm.UserID;
                    this.objVehicle.ModifiedDate = DateTime.Now;
                }

                this.objVehicle.AdditionalInfo1 = this.txtDriver.Text.Trim();
                this.objVehicle.AdditionalInfo2 = string.Empty;
                this.objVehicle.AdditionalInfo3 = string.Empty;
                this.objVehicle.AdditionalInfo4 = string.Empty;
                this.objVehicle.AdditionalInfo5 = string.Empty;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs necessary action based on operation
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnOKClick()
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.SetValues();

                    switch (this.operation)
                    {
                        case OperationEnum.Create:
                            this.id = BL.Vehicle.VehicleInsert(this.objVehicle);
                            break;

                        case OperationEnum.Edit:
                            this.id = BL.Vehicle.VehicleUpdate(this.objVehicle);
                            break;

                        default:
                            break;
                    }

                    this.drResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function performs necessary on cancel click
        /// Created By  : Suvarna S.    Date : 10-April-2012
        /// Modified By :               Date :
        /// Mod Reason  : 
        /// </summary> 
        private void OnCancelClick()
        {
            try
            {
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Events

        private void VehicleForm_Load(object sender, EventArgs e)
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
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void VehicleForm_KeyDown(object sender, KeyEventArgs e)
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

        private void txtMake_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtMake, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtModel_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtModel, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtStyle_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtStyle, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtColor_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtColor, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDoors_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtDoors, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtLicensePlate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtLicensePlate, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtState_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtState, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboDriver, string.Empty);
                
                if (this.cboDriver.SelectedIndex != 0)
                {
                    this.txtDriver.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtPhoneNumber1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtPhoneNumber1, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDriver_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.cboDriver, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}