using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// AncillaryChargesForm.cs - File name : This class file is the code behind file 
    /// for AncillaryChargesForm, 
    /// which is used to add ancillary charges.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Dec-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 05-Dec-2011
    /// Modified Reason : Started working on this editor.
    /// </history>

    public partial class AncillaryChargesForm : Form
    {
        #region Variables
        
        private string caption = string.Empty;
        private OperationEnum operation;
        private DialogResult drResult;
        private int id = 0;
        private string description = string.Empty;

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

        public AncillaryChargesForm()
        {
            InitializeComponent();
        }

        public AncillaryChargesForm(OperationEnum mode, string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
            this.operation = mode;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to disable controls in view mode.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        public void DisableInViewMode()
        {
            this.txtDescription.Enabled = false;
            this.txtUnit.Enabled = false;
            this.txtDecimalPlaces.Enabled = false;
            this.txtMinValue.Enabled = false;
            this.txtMaxValue.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function fills controls in view and edit mode.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void FillControls()
        {
            // If operation is edit or view
            if (this.id > 0)
            {
                // Get data from database
                List<Entities.AncillaryCharge> objAncillaryCharge = 
                    new List<Entities.AncillaryCharge>();
                objAncillaryCharge = BL.AncillaryCharges.AncillaryChargesSelectSingle(
                    this.id);

                // If object is not null then assign values to controls
                if ((objAncillaryCharge != null) && (objAncillaryCharge.Count > 0))
                {
                    this.txtDescription.Text = objAncillaryCharge[0].Description;
                    this.description = this.txtDescription.Text.Trim();
                    this.txtUnit.Text = objAncillaryCharge[0].Unit;
                    this.txtDecimalPlaces.Text = 
                        Convert.ToString(objAncillaryCharge[0].DecimalPlaces);
                    this.txtMinValue.Text = Convert.ToString(objAncillaryCharge[0].MinValue);
                    this.txtMaxValue.Text = Convert.ToString(objAncillaryCharge[0].MaxValue);
                }
            }
        }

        /// <summary>
        /// Function does form load settings
        /// Created By  : Suvarna S.    Date : 05-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnFormLoad()
        {
            // Set caption
            this.Text = Classes.Common.FormCaption(
                this.caption + " [" + this.operation + "]");

            // Fill controls
            this.FillControls();
        }

        /// <summary>
        /// Function sets values to entity object before saving data into database
        /// Created By  : Suvarna S.    Date : 05-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="objAncillaryCharge">Object to set values and return back</param>
        /// <returns>Object of Entities.AncillaryCharge</returns>
        private Entities.AncillaryCharge SetValues(Entities.AncillaryCharge objAncillaryCharge)
        {
            objAncillaryCharge.Description = this.txtDescription.Text.Trim();
            objAncillaryCharge.Unit = this.txtUnit.Text.Trim();
            objAncillaryCharge.DecimalPlaces = Convert.ToInt32(this.txtDecimalPlaces.Text.Trim());
            objAncillaryCharge.MinValue = Convert.ToString(this.txtMinValue.Text.Trim());
            objAncillaryCharge.MaxValue = Convert.ToString(this.txtMaxValue.Text.Trim());
            objAncillaryCharge.CreatedBy = TenderCareInformationSystemForm.UserID;

            return objAncillaryCharge;
        }

        /// <summary>
        /// Function inserts new record in database.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CreateAncillaryCharge()
        {
            Entities.AncillaryCharge objAncillaryCharge = new Entities.AncillaryCharge();

            objAncillaryCharge = this.SetValues(objAncillaryCharge);

            this.id = BL.AncillaryCharges.AncillaryChargesInsert(objAncillaryCharge);
        }

        /// <summary>
        /// Function updates existing record in database.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void EditAncillaryCharge()
        {
            Entities.AncillaryCharge objAncillaryCharge = new Entities.AncillaryCharge();

            objAncillaryCharge = this.SetValues(objAncillaryCharge);

            BL.AncillaryCharges.AncillaryChargesUpdate(objAncillaryCharge, this.id);
        }

        /// <summary>
        /// Function validates form input.
        /// Created By  : Suvarna S.    Date : 14-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateFormInput()
        {
            bool validFlag = true;

            if(string.IsNullOrEmpty(this.txtDescription.Text.Trim()))
            {
                this.errorProvider.SetError(this.txtDescription, 
                    "Please enter ancillary charge.");
                this.txtDescription.Select();
                validFlag = false;
            }

            if (validFlag)
            {
                if (this.operation == OperationEnum.Create)
                {
                    // Check duplicate in create mode.
                    List<Entities.AncillaryCharge> objAncillaryCharge = 
                        new List<Entities.AncillaryCharge>();
                    objAncillaryCharge = BL.AncillaryCharges.AncillaryChargesSelectSingleByName(
                        this.txtDescription.Text.Trim());

                    if ((objAncillaryCharge != null) && (objAncillaryCharge.Count > 0))
                    {
                        this.errorProvider.SetError(this.txtDescription, 
                            "Ancillary charge already exists.");
                        this.txtDescription.Select();
                        validFlag = false;
                    }
                }
                else if (this.operation == OperationEnum.Edit)
                {
                    // Check duplicate in edit mode.
                    if (this.description.Trim() != this.txtDescription.Text.Trim())
                    {
                        List<Entities.AncillaryCharge> objAncillaryCharge = 
                            new List<Entities.AncillaryCharge>();
                        objAncillaryCharge = BL.AncillaryCharges.AncillaryChargesSelectSingleByName(
                            this.txtDescription.Text.Trim());

                        if ((objAncillaryCharge != null) && (objAncillaryCharge.Count > 0))
                        {
                            this.errorProvider.SetError(this.txtDescription, 
                                "Ancillary charge already exists.");
                            this.txtDescription.Select();
                            validFlag = false;
                        }
                    }
                }
            }

            return validFlag;
        }

        /// <summary>
        /// Function performs OK click actions
        /// Created By  : Suvarna S.    Date : 05-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnOKClick()
        {
            if (this.ValidateFormInput())
            {
                if (this.operation == OperationEnum.Create)
                {
                    this.CreateAncillaryCharge();
                }
                else if (this.operation == OperationEnum.Edit)
                {
                    this.EditAncillaryCharge();
                }

                this.drResult = System.Windows.Forms.DialogResult.OK;

                this.Close();
            }
        }

        /// <summary>
        /// Function performs cancel click actions
        /// Created By  : Suvarna S.    Date : 05-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnCancelClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.Cancel;

            this.Close();
        }

        #endregion Functions

        #region Events

        private void AncillaryChargesForm_Load(object sender, EventArgs e)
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

        private void AncillaryChargesForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.btnCancel.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtDecimalPlaces_Leave(object sender, EventArgs e)
        {
            try
            {
                this.txtMinValue.DecimalAfter = Convert.ToInt32(this.txtDecimalPlaces.Text);
                this.txtMaxValue.DecimalAfter = Convert.ToInt32(this.txtDecimalPlaces.Text);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}