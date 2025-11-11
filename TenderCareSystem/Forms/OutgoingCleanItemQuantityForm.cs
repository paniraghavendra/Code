using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// OutgoingCleanItemQuantityForm.cs - File name : This class file is the code behind file 
    /// for OutgoingCleanItemQuantityForm, which is used to enter the quantity if the selected item
    /// is billed by count in OC
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 09-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class OutgoingCleanItemQuantityForm : Form
    {
        #region Variables

        private int quantity;        

        private string itemName = string.Empty;
        private DialogResult drResult;
        private string menuName = string.Empty;
        private TenderCareSystem.Enums.OperationEnum operationEnum;
        private string discardMode = string.Empty;
        private int physicalCount=0;
        private int grossWt =0;
        private int linenItemID;
        private string linenItemName = string.Empty;
        private int custId = 0;
        private int custDivId = 0;
        private int billingMethod;
        private DataTable dtDiscardedItems;
        private bool isDiscardItem = false;
        private decimal grossWeight_GrossWtValidation = 0;
        private decimal tareWeight_GrossWtValidation = 0;
        private int dgvItemListCounter_GrossWtValidation = 0;
        private int prevNetWeight_GrossWtValidation = 0;
        private decimal maxcartwt_GrossWtValidation = 0;
        private decimal maxCustCartWt_GrossWtValidation = 0;
        private string discardDescription = string.Empty;

        #endregion Variables

        #region Public Properties

        public int Quantity
        {
            set
            {
                this.quantity = value;
            }
            get
            {
                return this.quantity;
            }
        }

        public string ItemName
        {
            set
            {
                this.itemName = value;
            }
            get
            {
                return this.itemName;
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

        public TenderCareSystem.Enums.OperationEnum OperationEnum
        {
            set
            {
                this.operationEnum = value;
            }
            get
            {
                return this.operationEnum;
            }
        
        }

        public int PhysicalCount
        {
            set
            {
                this.physicalCount = value;
            }

            get
            {
                return this.physicalCount;
            }
        }

        public int GrossWt
        {
            set
            {
                this.grossWt = value;
            }
            get
            {
                return this.grossWt;
            }
        }
        public int CustId
        {
            set
            {
                this.custId = value;
            }
            get
            {
                return this.custId;
            }
        }

        public int CustDivId
        {
            set
            {
                this.custDivId = value;
            }
            get
            {
                return this.custDivId;
            }
        }
        public int BillingMethod
        {
            set
            {
                this.billingMethod = value;
            }
            get
            {
                return this.billingMethod;
            }
        }

        public int LinenItemId
        {
            set
            {
                this.linenItemID = value;
            }
            get
            {
                return this.linenItemID;
            }
        }
        public string LinenItemName
        {
            set
            {
                this.linenItemName = value;
            }
            get
            {
                return this.linenItemName;
            }
        }
        public bool IsDiscardItem
        {
            set
            {
                this.isDiscardItem = value;
            }
            get
            {
                return this.isDiscardItem;
            }
        }
        public decimal GrossWeight_GrossWtValidation
        {
            set
            {
                this.grossWeight_GrossWtValidation = value;
            }
            get
            {
                return this.grossWeight_GrossWtValidation;
            }
        }

        public decimal MaxCartwt_GrossWtValidation
        {
            set
            {
                this.maxcartwt_GrossWtValidation = value;
            }
            get
            {
                return this.maxcartwt_GrossWtValidation;
            }
        }
        public decimal MaxCustCartwt_GrossWtValidation
        {
            set
            {
                this.maxcartwt_GrossWtValidation = value;
            }
            get
            {
                return this.maxcartwt_GrossWtValidation;
            }
        }

        public decimal TareWeight_GrossWtValidation
        {
            set
            {
                this.tareWeight_GrossWtValidation = value;
            }
            get
            {
                return this.tareWeight_GrossWtValidation;
            }
        }



        public int DgvItemListCounter_GrossWtValidation
        {
            set
            {
                this.dgvItemListCounter_GrossWtValidation = value;
            }
            get
            {
                return this.dgvItemListCounter_GrossWtValidation;
            }
        }
        public int PrevNetWeight_GrossWtValidation
        {
            set
            {
                this.prevNetWeight_GrossWtValidation = value;
            }

            get
            {
                return this.prevNetWeight_GrossWtValidation;

            }
        }
        public string DiscardDescription
        {
            set
            {
                this.discardDescription = value;
            }
            get
            {
                return this.discardDescription;
            }
        }
        public string DiscardMode
        {
            set
            {
                this.discardMode = value;
            }
            get
            {
                return this.discardMode;
            }
        }

        #endregion Public Properties

        #region Constructors

        public OutgoingCleanItemQuantityForm()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.maxCustCartWt_GrossWtValidation > 0) { }

        }

        /// <summary>
        /// Function fill list for contracted items for selected customer.
        /// Created By  : Umesh W.    Date : 19-Feb -2023
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        public bool FillContractedItemList(bool isDiscardsItem)
        {
            bool flagValidateList = true;

            List<Entities.LinenItemsExpectedWithName> objList =
                new List<Entities.LinenItemsExpectedWithName>();

            if (this.billingMethod == 0)
            {
                objList = BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(
                    this.custId, this.custDivId);

                if ((objList != null) && (objList.Count > 0))
                {
                    DataTable dtLinenItems = Common.ListToDataTable(objList);

                    dtDiscardedItems = dtLinenItems.Copy();
                }
                else
                {
                    flagValidateList = false;
                }
            }
            else
            {
                objList = BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(
                    this.custId, this.custDivId);

                DataTable dtList = Classes.Common.ListToDataTable(objList);


                if ((dtList != null) && (dtList.Rows.Count > 0))
                {
                    dtDiscardedItems = dtList.Copy();

                }
                else
                {
                    flagValidateList = false;
                }
            }

            return flagValidateList;
        }


        /// <summary>
        /// Function does settings on form load.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By : Ravi K        Date : 19th Dec 2013
        /// Remarks: Added Case statement to change the title display
        ///          dynamically.
        /// </summary>
        private void OnFormLoad()
        {
            //Added by Ravi K on 19th Dec 2013 to change the title text on the basis of the operation Enum
            switch(operationEnum)
            {
                case TenderCareSystem.Enums.OperationEnum.ObtainQuantity:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
                    this.lblPhysicalCount.Visible = false;
                    this.txtPhysicalCount.Visible = false;
                    this.lblErrorProviderPhysicalCount.Visible = false;
                    this.lblGrossWt.Visible = false;
                    this.txtItemGrossWt.Visible = false;
                    this.lblMandSignGrossWt.Visible = false;
                    break;

                case Enums.OperationEnum.ObtainPhysicalCount: 
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Physical Count");
                    if(!string.IsNullOrEmpty(this.discardMode)){
                        this.Text = Classes.Common.FormCaption(this.menuName + "\\Physical Count"+"\\"+ this.discardMode);
                    }
                    this.lblLinenItem.Visible = true;
                    this.lblQuantity.Visible = false;
                    this.txtQuantity.Visible = false;
                    this.lblErrorProviderQty.Visible = false;
                    this.lblPhysicalCount.Visible = true;
                    this.txtPhysicalCount.Visible = true;
                    this.lblErrorProviderPhysicalCount.Visible = true;
                    this.lblGrossWt.Visible = false;
                    this.txtItemGrossWt.Visible = false;
                    this.lblMandSignGrossWt.Visible = false;
                    this.lblLinenItem.Visible = true;
                    this.lblItemName.Visible = false;
                    this.cboLinenItems.Visible = true;

                   
                    if (this.IsDiscardItem)
                    {
                        //this.Text = Classes.Common.FormCaption(this.menuName + "\\Physical Count");
                        FillContractedItemList(true);
                        DataTable dt = dtDiscardedItems;
                        if (dt.Rows.Count > 0)
                        {

                            if (dt.Rows[0]["Name"].ToString() == ".")
                            {
                                dt.Rows.RemoveAt(0);
                                cboLinenItems.DataSource = dt;
                                cboLinenItems.ValueMember = "LinenItemId";
                                cboLinenItems.DisplayMember = "Name";

                            }
                            else
                            {
                                cboLinenItems.DataSource = dt;
                                cboLinenItems.ValueMember = "LinenItemId";
                                cboLinenItems.DisplayMember = "Name";

                            }
                        }

                    }
                    else
                    {
                        this.lblLinenItem.Visible = false;
                        this.lblItemName.Visible = false;
                        this.cboLinenItems.Visible = false;
                    }


                    break;

                case Enums.OperationEnum.ObtainQuantityAndNetWt:
                     this.Text = Classes.Common.FormCaption(this.menuName + "\\Physical Count And Gross wt");
                    this.lblLinenItem.Visible = false;
                    this.lblQuantity.Visible = false;
                    this.txtQuantity.Visible = false;
                    this.lblErrorProviderQty.Visible = false;
                    this.lblPhysicalCount.Visible = true;
                    this.txtPhysicalCount.Visible = true;
                    this.lblErrorProviderPhysicalCount.Visible = true;
                    this.lblGrossWt.Visible = true;
                    this.txtItemGrossWt.Visible = true;
                    this.lblMandSignGrossWt.Visible = true;

                    if (!string.IsNullOrEmpty(this.discardMode))
                    {
                        this.Text = Classes.Common.FormCaption(this.menuName + "\\Physical Count And Gross wt" + "\\" + this.discardMode);
                    }


                    break; 


                case Enums.OperationEnum.ObtainGrossWeight:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Gross weight");
                     this.lblGrossWt.Visible = true;
                    this.txtItemGrossWt.Visible = true;
                    this.lblMandSignGrossWt.Visible = true;
                    this.lblLinenItem.Visible = true;
                    this.lblQuantity.Visible = false;
                    this.txtQuantity.Visible = false;
                    this.lblErrorProviderPhysicalCount.Visible = false;
                    if (this.IsDiscardItem)
                    {
                        this.lblLinenItem.Visible = false;
                        this.lblItemName.Visible = false;
                        this.cboLinenItems.Visible = false; 
                    }

                    if (!string.IsNullOrEmpty(this.discardMode))
                    {
                        this.Text = Classes.Common.FormCaption(this.menuName + "\\Gross weight" + "\\" + this.discardMode);
                    }

                    break;


                default:
                    break;
            }
            
            this.lblItemName.Text = this.itemName;
            this.lblItemName.Left = (this.grpItems.Width - this.lblItemName.Width) / 2;

            if (IsDiscardItem)
            {
                this.lblDiscardTypeItemDescription.Visible = true;
                this.lblMandDiscardTypeItemDescription.Visible = true;
                this.txtDiscardTypeItemDescription.Visible = true;
            }
        }

        /// <summary>
        /// Function performs form validation.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By : Ravi K        Date : 19th Dec 2013
        /// Remarks: Added switch case to check for the null in 
        ///          only the when quantity to be entered or count to be entered.
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            //written Switch case by Ravi K to distinguish the validation 
            //as per the operation fo obtaining Physical Count or Quantity.

            if (isDiscardItem)
            {
                if (string.IsNullOrEmpty(this.txtDiscardTypeItemDescription.Text.Trim()))                   
                {
                    this.errorProvider.SetError(this.txtDiscardTypeItemDescription, "Please enter description");
                    this.txtDiscardTypeItemDescription.Select();
                    validateFlag = false;
                }
                if(this.txtDiscardTypeItemDescription.Text.Trim().Length < 4){
                    this.errorProvider.SetError(this.txtDiscardTypeItemDescription, "Description should be more than 4 characters");
                    this.txtDiscardTypeItemDescription.Select();
                    validateFlag = false;
                }
            }

            switch (OperationEnum)
            {
                case Enums.OperationEnum.ObtainQuantity:

                    if ((string.IsNullOrEmpty(this.txtQuantity.Text))
                        || (VC.ToInt32(this.txtQuantity.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtQuantity, "Please enter valid quantity.");
                        this.txtQuantity.Select();
                        validateFlag = false;
                    }
                    break;

                case Enums.OperationEnum.ObtainPhysicalCount:

                    if ((string.IsNullOrEmpty(this.txtPhysicalCount.Text))
                        || (VC.ToInt32(this.txtPhysicalCount.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtPhysicalCount, "Please enter valid Count.");
                        this.txtPhysicalCount.Select();
                        validateFlag = false;
                    }

                    

                    break;


                case Enums.OperationEnum.ObtainQuantityAndNetWt:

                    if ((string.IsNullOrEmpty(this.txtPhysicalCount.Text))
                     || (VC.ToInt32(this.txtPhysicalCount.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtPhysicalCount, "Please enter valid Count.");
                        this.txtPhysicalCount.Select();
                        validateFlag = false;
                    }

                    if ((string.IsNullOrEmpty(this.txtItemGrossWt.Text))
                     || (VC.ToInt32(this.txtItemGrossWt.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtItemGrossWt, "Please enter valid Gross wt.");
                        this.txtItemGrossWt.Select();
                        validateFlag = false;
                    }

                    if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) < grossWeight_GrossWtValidation)
                    {
                        this.errorProvider.SetError(this.txtItemGrossWt, "Gross wt is less than previous item gross wt.");
                        this.txtItemGrossWt.Select();
                        validateFlag = false;
                    }

                    //Added by Umesh on 27/03/2023

                    if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) < TareWeight_GrossWtValidation)
                    {
                        this.errorProvider.SetError(this.txtItemGrossWt, "Gross wt is less than Tare wt.");
                        this.txtItemGrossWt.Select();
                        validateFlag = false;
                    }
                    //if ((VC.ToInt32(this.txtItemGrossWt.Text) < 100))
                    //{
                    //    this.errorProvider.SetError(this.txtItemGrossWt, "Gross wt. should be greater than 100");
                    //    this.txtItemGrossWt.Select();
                    //    validateFlag = false;
                    //}
                    break;

                case Enums.OperationEnum.ObtainGrossWeight:
                       if ((string.IsNullOrEmpty(this.txtItemGrossWt.Text))
                        || (VC.ToInt32(this.txtItemGrossWt.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtItemGrossWt, "Please enter gross weight.");
                        this.txtItemGrossWt.Select();
                        validateFlag = false;
                    }


                       if ((string.IsNullOrEmpty(this.txtItemGrossWt.Text))                                                                                                   
                           || (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtItemGrossWt,
                            "Please enter valid gross weight.");
                        this.txtItemGrossWt.Select();
                        validateFlag = false;
                    }

                        if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) > MaxCartwt_GrossWtValidation)
                    {
                            MessageBox.Show("Gross wt limit was exceeded, Please enter gross weight less than " + MaxCartwt_GrossWtValidation + ".", "TCIS - Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.errorProvider.SetError(
                                this.txtItemGrossWt, " Gross wt limit is exceeded, Please enter valid gross weight.");
                            //Classes.Common.ShowMessage("Gross weight can not be less than Previous Gross Weight.");
                            this.txtItemGrossWt.Select();
                            validateFlag = false;
                    }
                    //    if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) < prevNetWeight_GrossWtValidation)
                    //{
                    //    MessageBox.Show("Gross wt is less than previous item gross wt" + prevNetWeight_GrossWtValidation + ".", "TCIS - Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //    this.errorProvider.SetError(
                    //        this.txtItemGrossWt, " Gross wt is less than previous item gross wt.");
                    //    //Classes.Common.ShowMessage("Gross weight can not be less than Previous Gross Weight.");
                    //    this.txtItemGrossWt.Select();
                    //    validateFlag = false;
                    //}

                        if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) < grossWeight_GrossWtValidation)
                        {
                            this.errorProvider.SetError(this.txtItemGrossWt, "Gross wt is less than previous item gross wt.");
                            this.txtItemGrossWt.Select();
                            validateFlag = false;
                        }

                    
                        if (Classes.VC.ToDecimal(this.txtItemGrossWt.Text) < tareWeight_GrossWtValidation)
                        {
                            this.errorProvider.SetError(this.txtItemGrossWt, "Gross wt is less than previous item gross wt.");
                            this.txtItemGrossWt.Select();
                            validateFlag = false;
                        }
                    
                    break;

                default:
                    break;



            }
            return validateFlag;
        }        

        /// <summary>
        /// Function validates the form and sets quantity,
        /// which is then used on OC.
        /// Created By  : Suvarna S.    Date : 09-Apr-2011
        /// Modified By : Ravi K        Date : 19th Dec 2013
        /// Remarks: Added switch case to acquire the integer value as
        ///          per the action intended to be either for Count or Quantity.
        /// </summary>
        private void OnOkClick()
        {
            if (this.ValidateForm())
            {
                this.drResult = DialogResult.OK;

                //Written by Ravi K on 19th Dec 2013 to obtain the relevant value depending on the 
                //Operation being performed by the user.
                if (this.OperationEnum == Enums.OperationEnum.ObtainQuantity)
                {
                    this.quantity = VC.ToInt32(this.txtQuantity.Text.Trim());
                }
                else if (this.OperationEnum == Enums.OperationEnum.ObtainPhysicalCount)
                {
                    this.physicalCount = VC.ToInt32(this.txtPhysicalCount.Text.Trim());
                    this.linenItemName = this.cboLinenItems.Text;
                    this.linenItemID = VC.ToInt32(this.cboLinenItems.SelectedValue);
                }
                else if (this.operationEnum == Enums.OperationEnum.ObtainQuantityAndNetWt)
                {
                    this.physicalCount = VC.ToInt32(this.txtPhysicalCount.Text.Trim());
                    this.grossWt = VC.ToInt32(this.txtItemGrossWt.Text.Trim());
                }
                else if (this.operationEnum == Enums.OperationEnum.ObtainGrossWeight)
                {
                    this.grossWt = VC.ToInt32(this.txtItemGrossWt.Text.Trim());
                    this.physicalCount = 1;
                }

                if (this.IsDiscardItem)
                {
                    this.discardDescription = txtDiscardTypeItemDescription.Text;
                }
                this.Close();
            }
        }

        #endregion Functions

        #region Events

        private void OutgoingCleanItemQuantityForm_Load(object sender, EventArgs e)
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
                this.OnOkClick();                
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

        private void OutgoingCleanItemQuantityForm_KeyDown(object sender, KeyEventArgs e)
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

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtQuantity, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtPhysicalCount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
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