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
    /// LaundryItemCategoryCreateEditDeleteForm.cs - File name : This class file is the code behind file 
    /// for LaundryItemCategoryCreateEditDeleteForm, 
    /// which is used to view, create, edit and delete linen item category
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/04/2010(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : 12/06/2010(MM/dd/yyyy)
    /// Modified Reason : To check duplicate for Laundry Item Category
    /// </history>

    public partial class LaundryItemCategoryCreateEditForm : BaseForm
    {
        #region Private variables

        private int id;
        private string linenItemName;
        private int customerDivision;
        private OperationEnum operation;
        private DialogResult drResult;
        private LinenItemCategory linenItemCategory;
        private List<LinenItemCategory> objLinenItemCategory;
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

        public LinenItemCategory LinenItemCategory
        {
            set
            {
                linenItemCategory = value;
            }
            get
            {
                return linenItemCategory;
            }
        }

        #endregion Public properties

        #region Constructors

        public LaundryItemCategoryCreateEditForm()
        {
            InitializeComponent();
        }

        public LaundryItemCategoryCreateEditForm(OperationEnum Mode, string menu)
        {
            InitializeComponent();
            operation = Mode;
            this.menuName = menu;
        }

        public LaundryItemCategoryCreateEditForm(OperationEnum Mode, int divID, string menu)
        {
            InitializeComponent();
            operation = Mode;
            id = divID;
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>
        public void DisableInViewMode()
        {
            grpCategoryDetails.Enabled = false;
        }

        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtItemCategory.Text.Trim()))
            {
                errorProvider.SetError(txtItemCategory, "Please enter Linen Item Category");
                txtItemCategory.Focus();
                txtItemCategory.Text = string.Empty;
                validateFlag = false;
            }

            if (cboCustomerDivision.SelectedIndex == 0)
            {
                errorProvider.SetError(cboCustomerDivision, "Please select Customer Division");
                cboCustomerDivision.Focus();
                validateFlag = false;
            }           

            if (validateFlag)
            {
                if ((!string.IsNullOrEmpty(txtItemCategory.Text.Trim())) 
                    && (objLinenItemCategory != null))
                {
                    Entities.LinenItemCategory LinenItemCategory = objLinenItemCategory.Find(
                        delegate(Entities.LinenItemCategory c)
                        {
                            return ((c.Name == txtItemCategory.Text.Trim())
                                && (c.CustomerDivisionID == VC.ToInt32(cboCustomerDivision.SelectedValue)));
                        }
                        );

                    if (LinenItemCategory != null)
                    {
                        if (LinenItemCategory.Name == txtItemCategory.Text.Trim())
                        {
                            if (linenItemName == txtItemCategory.Text.Trim())
                            {
                                if (operation != OperationEnum.Edit)
                                {
                                    Classes.Common.ShowMessage("Linen Item Category already exists");
                                    txtItemCategory.Focus();
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Linen Item Category already exists");
                                txtItemCategory.Focus();
                                validateFlag = false;
                            }
                        }

                        if (LinenItemCategory.CustomerDivisionID == VC.ToInt32(cboCustomerDivision.SelectedValue))
                        {
                            if (customerDivision == VC.ToInt32(cboCustomerDivision.SelectedValue))
                            {
                                if (operation != OperationEnum.Edit)
                                {
                                    Classes.Common.ShowMessage("Linen Item Category already exists");
                                    txtItemCategory.Focus();
                                    validateFlag = false;
                                }
                            }
                            else
                            {
                                Classes.Common.ShowMessage("Linen Item Category already exists");
                                txtItemCategory.Focus();
                                validateFlag = false;
                            }
                        }
                    }
                }
            }
           
            return validateFlag;
        }

        /// <summary>
        /// Function assigns values to entity object.
        /// </summary>
        private void SetValues()
        {
            linenItemCategory = new Entities.LinenItemCategory();
            linenItemCategory.Name = txtItemCategory.Text.Trim();
            linenItemCategory.Status = Convert.ToByte(cboStatus.SelectedIndex);
            linenItemCategory.CustomerDivisionID = VC.ToInt32(cboCustomerDivision.SelectedValue);
        }
        
        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool LinenItemCategoryInsert()
        {           
            SetValues();

            ConnectionString objCon = new ConnectionString();
            ObjectResult<LinenItemCategoryInsert_Result> objResult = objCon.objTenderCareSystemContainer.LinenItemCategoryInsert
                (linenItemCategory.Name, linenItemCategory.Status, linenItemCategory.CustomerDivisionID);
            linenItemCategory.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);
            Id = linenItemCategory.ID;

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.LaundryItemCategory, VC.ToString(linenItemCategory.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);                  

            return true;
        }        

        /// <summary>
        /// Function updates data to database through form EDM
        /// </summary>
        private bool LinenItemCategoryUpdate()
        {
            SetValues();

            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.LinenItemCategoryUpdate(id
                , linenItemCategory.Name, linenItemCategory.Status, linenItemCategory.CustomerDivisionID);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.LaundryItemCategory, VC.ToString(id), "");

            return true;
        }

        /// <summary>
        /// Function sets Isdelete flag to true into database through form EDM
        /// </summary>
        public bool LinenItemCategoryDelete()
        {
            ConnectionString objCon = new ConnectionString();
            objCon.objTenderCareSystemContainer.LinenItemCategoryDelete(id);

            BL.EventLog.LogEntryForDelete(TransactionTypeEnum.LaundryItemCategory, VC.ToString(id), "");

            return true;
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool CheckDuplicate()
        {
            Entities.LinenItemCategory LinenItemCategory = objLinenItemCategory.Find(
                        delegate(Entities.LinenItemCategory c)
                        {
                            return c.Name == txtItemCategory.Text.Trim();
                        }
                        );

            if (LinenItemCategory != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Functions fills all the controls with appropriate values in 
        /// edit, view mode.
        /// </summary>
        private void FillControls()
        {
            objLinenItemCategory = new List<LinenItemCategory>();
            objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelect();

            BL.CustomerDivision.FillDivisionCombobox(cboCustomerDivision, true, SelectAllEnum.Select);

            if (id > 0)
            {
                Entities.LinenItemCategory LinenItemCategory = objLinenItemCategory.Find(
                    delegate(Entities.LinenItemCategory c)
                    {
                        return c.ID == id;
                    }
                    );

                if (LinenItemCategory != null)
                {
                    txtItemCategory.Text = LinenItemCategory.Name;
                    linenItemName = LinenItemCategory.Name;
                    cboStatus.SelectedIndex = LinenItemCategory.Status;
                    cboCustomerDivision.SelectedValue = LinenItemCategory.CustomerDivisionID;
                    customerDivision = VC.ToInt32(LinenItemCategory.CustomerDivisionID);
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
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            bool okFlag = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        okFlag = LinenItemCategoryInsert();                        
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                case OperationEnum.Edit:                    
                    if (ValidateForm())
                    {
                        //if (CheckTransactionChanges())
                        //{
                            okFlag = LinenItemCategoryUpdate();
                        //}
                        //else
                        //{
                        //    okFlag = false;
                        //}
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                case OperationEnum.Delete:
                    drResult = Classes.Common.ConfirmMessageYesNo(Properties.Resources.DeleteMessage);
                    if (drResult == DialogResult.Yes)
                    {
                        okFlag = LinenItemCategoryDelete();                       
                    }
                    else
                    {
                        okFlag = false;
                    }
                    break;

                default:                    
                    break;
            }

            return okFlag;
        }

        ///// <summary>
        ///// Function will check whether there is any change in the trasaction
        ///// if it is, then return true else return false
        ///// Created By  : Suvarna S.    Date : 27-June-2010
        ///// Modified By :               Date :
        ///// </summary>
        ///// <returns>bool</returns>
        //private bool CheckTransactionChanges()
        //{
        //    bool changeFlag = true;

        //    objLinenItemCategory = new List<LinenItemCategory>();
        //    objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelectSingleID(this.id);

        //    if ((objLinenItemCategory != null) && (objLinenItemCategory.Count > 0))
        //    {
        //        if (objLinenItemCategory[0].CustomerDivisionID != this.customerDivision)
        //        {                    
        //            this.errorProvider.SetError(this.cboCustomerDivision, "Customer division has been changed by other user.");
        //            changeFlag = false;
        //        }

        //        if (objLinenItemCategory[0].Name != this.linenItemName)
        //        {                    
        //            this.errorProvider.SetError(this.txtItemCategory, "Category has been changed by other user.");
        //            changeFlag = false;
        //        }
        //    }

        //    if (!changeFlag)
        //    {
        //        drResult = Classes.Common.ConfirmMessageYesNo("Values has been changed by other user. Do you want to override?");
        //        if (drResult == System.Windows.Forms.DialogResult.Yes)
        //        {
        //            changeFlag = true;
        //        }
        //    }

        //    return changeFlag;
        //}

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnFormLoad()
        {            
            this.Text = menuName + " [" + operation + "]";

            if (cboStatus.Items.Count > 0)
            {
                cboStatus.SelectedIndex = 0;
            }

            FillControls();
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
        
        private void ManageItemCategoryAMDForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();

                if ((id != 0) && (this.operation == OperationEnum.Create))
                {
                    cboCustomerDivision.Enabled = false;
                    cboCustomerDivision.SelectedValue = id;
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

        private void txtItemCategory_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtItemCategory, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }            
        }

        private void LaundryItemCategoryCreateEditForm_KeyDown(object sender, KeyEventArgs e)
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
                // Becouse its will display message for every key down                .
            }
        }        

        private void cboCustomerDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboCustomerDivision, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}