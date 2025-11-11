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
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SizeForm.cs - File name : This class file is the code behind file 
    /// for SizeForm, 
    /// which is used to view, create, edit sizes
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 28-Jan-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason :
    /// </history>

    public partial class SizeForm : BaseForm
    {
        #region Private variables

        private OperationEnum operation;
        private int id;
        private string sizeName;
        private DialogResult drResult;
        private Entities.Size sizeDesc;
        private List<Entities.Size> objSize;
        private string menuName = string.Empty;

        #endregion Private variables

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

        public Entities.Size SizeDesc
        {
            set
            {
                this.sizeDesc = value;
            }
            get
            {
                return this.sizeDesc;
            }
        }

        #endregion Public properties

        #region Constructors

        public SizeForm()
        {
            InitializeComponent();
        }

        public SizeForm(OperationEnum mode, string menu)
        {
            InitializeComponent();
            this.operation = mode;
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group box in view mode
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>       
        public void DisableInViewMode()
        {
            this.grpSize.Enabled = false;
            this.btnOK.Enabled = false;
            this.btnCancel.Text = "Close";
        }

        /// <summary>
        /// Function validates form for input.
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(this.txtSize.Text.Trim()))
            {
                errorProvider.SetError(this.txtSize, "Please enter Size");
                this.txtSize.Focus();
                validateFlag = false;
            }

            if (validateFlag)
            {
                Entities.Size Size = this.objSize.Find(
                        delegate(Entities.Size c)
                        {
                            return c.Size1 == VC.ToString(this.txtSize.Text.Trim());
                        }
                        );

                if (Size != null)
                {
                    if (Convert.ToString(Size.Size1) == this.txtSize.Text.Trim())
                    {
                        if (Convert.ToString(this.sizeName) == this.txtSize.Text.Trim())
                        {
                            if ((this.operation != OperationEnum.Edit) && 
                                (this.operation != OperationEnum.View))
                            {
                                Classes.Common.ShowMessage("Size already exists");
                                this.txtSize.Focus();
                                validateFlag = false;
                            }
                        }
                        else
                        {
                            Classes.Common.ShowMessage("Size already exists");
                            this.txtSize.Focus();
                            validateFlag = false;
                        }
                    }
                }
                else
                {
                    validateFlag = true;
                }
            }

            return  validateFlag;
        }

        /// <summary>
        /// Function sets values before inserting or updating record.
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void SetValues()
        {
            this.sizeDesc = new Entities.Size();
            this.sizeDesc.Size1 = VC.ToString(this.txtSize.Text.Trim());            
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool SizeInsert()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<SizeInsert_Result>  objResult = 
                objCon.objTenderCareSystemContainer.SizeInsert(this.sizeDesc.Size1);
            this.sizeDesc.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = this.sizeDesc.ID;
                    
            return true;
        }                

        /// <summary>
        /// Function updates data to database through form EDM
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool SizeUpdate()
        {
            this.SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.SizeUpdate(this.id, VC.ToString(this.txtSize.Text));

            return true;
        }        

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void FillControls()
        {
            this.objSize = new List<Entities.Size>();
            this.objSize = BL.Size.SizeSelect();

            if (this.id > 0)
            {                
                Entities.Size Size = this.objSize.Find(
                    delegate(Entities.Size c)
                    {
                        return c.ID == this.id;
                    }
                    );

                if (Size != null)
                {
                    this.txtSize.Text = VC.ToString(Size.Size1);
                    this.sizeName = VC.ToString(Size.Size1);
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
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool OnOkClick()
        {
            bool okFlag = false;

            switch (this.operation)
            {
                case OperationEnum.Create:
                    okFlag = this.SizeInsert();                    
                    break;

                case OperationEnum.Edit:
                    okFlag = this.SizeUpdate();
                    break;

                default:
                    okFlag = true;
                    break;
            }

            return okFlag;
        }

        /// <summary>
        /// Function performs form load settings.
        /// Created By  : Suvarna S.    Date : 28-Jan-2011
        /// Modified By : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {            
            this.Text = this.menuName + " [" + operation + "]";

            this.FillControls();
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void SizeForm_Load(object sender, EventArgs e)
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

        private void SizeForm_KeyDown(object sender, KeyEventArgs e)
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
                        this.drResult = DialogResult.OK;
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
                this.drResult = System.Windows.Forms.DialogResult.Cancel;
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void txtSize_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(this.txtSize, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void SizeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.drResult != System.Windows.Forms.DialogResult.OK)
                {
                    this.drResult = System.Windows.Forms.DialogResult.Cancel;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}