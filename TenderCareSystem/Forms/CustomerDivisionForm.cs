using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CustomerDivisionForm.cs - File name : This class file is the code behind file 
    /// for CustomerDivisionForm, 
    /// which is used to view, create, edit Customer Division
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 11-Feb-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CustomerDivisionForm : BaseForm
    {

        #region Variables

        private List<Entities.CustomerDivision> objCustomerDivision;
        private OperationEnum operation;
        private int id;
        private string custDiv;
        private DialogResult drResult;
        private Entities.CustomerDivision customerDivision;

        #endregion Variables        

        #region Constructors

        public CustomerDivisionForm()
        {
            InitializeComponent();
        }

        public CustomerDivisionForm(OperationEnum mode)
        {
            InitializeComponent();
            this.operation = mode;
        }

        #endregion Constructors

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

        public Entities.CustomerDivision CustomerDivision
        {
            set
            {
                this.customerDivision = value;
            }
            get
            {
                return this.customerDivision;
            }
        }

        #endregion Public properties

        #region Functions

        /// <summary>
        /// Function disables group box in view mode
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>       
        public void DisableInViewMode()
        {
            this.grpDivision.Enabled = false;
        }

        /// <summary>
        /// Function validates form for input.
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(this.txtDivision.Text.Trim()))
            {
                errorProvider.SetError(this.txtDivision, "Please enter Division");
                this.txtDivision.Focus();
                validateFlag = false;
            }

            if (validateFlag)
            {
                Entities.CustomerDivision CustomerDivision = this.objCustomerDivision.Find(
                        delegate(Entities.CustomerDivision c)
                        {
                            return c.Division == this.txtDivision.Text.Trim();
                        }
                        );

                if (CustomerDivision != null)
                {
                    if (Convert.ToString(CustomerDivision.Division) == this.txtDivision.Text.Trim())
                    {
                        if (Convert.ToString(this.custDiv) == this.txtDivision.Text.Trim())
                        {
                            if ((this.operation != OperationEnum.Edit) && 
                                (this.operation != OperationEnum.View))
                            {
                                Classes.Common.ShowMessage("Division already exists");
                                this.txtDivision.Focus();
                                validateFlag = false;
                            }
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Division already exists");
                            this.txtDivision.Focus();
                            validateFlag = false;
                        }
                    }
                }
                else
                {
                    validateFlag = true;
                }
            }

            return validateFlag;
        }

        /// <summary>
        /// Function sets values to the object of an entity before inserting or updating.
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.customerDivision = new Entities.CustomerDivision();
            this.customerDivision.Division = this.txtDivision.Text.Trim();
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CustomerDivisionInsert()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<CustomerDivisionInsert_Result> objResult
                = objCon.objTenderCareSystemContainer.CustomerDivisionInsert(
                this.customerDivision.Division);
            this.customerDivision.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            this.Id = this.customerDivision.ID;
            return true;                    
        }

        /// <summary>
        /// Function updates data to database through form EDM
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool CustomerDivisionUpdate()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.CustomerDivisionUpdate(this.id
                , this.customerDivision.Division);

            return true;
        }

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void FillControls()
        {
            this.objCustomerDivision = new List<Entities.CustomerDivision>();
            this.objCustomerDivision = BL.CustomerDivision.CustomerDivisionSelect();

            if (id > 0)
            {
                Entities.CustomerDivision CustomerDivision = this.objCustomerDivision.Find(
                    delegate(Entities.CustomerDivision c)
                    {
                        return c.ID == id;
                    }
                    );

                if (CustomerDivision != null)
                {
                    this.txtDivision.Text = CustomerDivision.Division;
                    this.custDiv = CustomerDivision.Division;                   
                }
            }
        }        

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function performs insert, update and delete operation.
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool OnOkClick()
        {
            bool onOkClickflag = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    onOkClickflag = this.CustomerDivisionInsert();                    
                    break;

                case OperationEnum.Edit:
                    onOkClickflag = this.CustomerDivisionUpdate();
                    break;

                default:                    
                    break;
            }

            return onOkClickflag;
        }

        /// <summary>
        /// Function performs form load settings.
        /// Created By  : Suvarna S.    Date :  11-Feb-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>        
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.Text) + " [" + this.operation + "]";

            this.FillControls();
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void CustomerDivisionForm_Load(object sender, EventArgs e)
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

        private void CustomerDivisionForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    if (this.OnOkClick())
                    {
                        this.Close();
                    }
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
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}