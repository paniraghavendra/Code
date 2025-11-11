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
    /// OutgoingCleanSelectItemsForm.cs - File name : This class file is the code behind file 
    /// for OutgoingCleanSelectItemsForm, which is used to select outgoing clean item
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 01-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class OutgoingCleanSelectItemsForm : Form
    {
        #region Private Variables

        private string menuName = string.Empty;
        private int customerID;
        private int divisionID;
        private int linenItemID;
        private string linenItemName = string.Empty;
        private string itemIDs = string.Empty;
        private int quantity;
        private decimal weight;
        private int billingMethod;
        //private int propertyType;
        private decimal avgClPcWeight;
        private DialogResult drResult;
        private string discardMode = string.Empty;
        private int physicalCount = 0;
        private int grossWt =0;
        private bool isHangerBarAddedInCart = false;
        //private bool isDiscards = false;

        #endregion Private Variables

        #region Public Properties

        public int LinenItemID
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

        public decimal Weight
        {
            set
            {
                this.weight = value;
            }
            get
            {
                return this.weight;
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

        public decimal AvgClPcWeight
        {
            set
            {
                this.avgClPcWeight = value;
            }
            get
            {
                return this.avgClPcWeight;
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

        public bool isDiscards
        {
            
            set; get;           
            //{
            //    return this.isDiscards;
            //}
        }

        public bool IsHangerBarAddedInCart
        {
            set
            {
                this.isHangerBarAddedInCart = value;
            }
            get
            {
                return this.isHangerBarAddedInCart;
            }
        }

        #endregion Public Properties

        #region Constructors

        public OutgoingCleanSelectItemsForm()
        {
            InitializeComponent();
        }

        public OutgoingCleanSelectItemsForm(string menuNm, int custID, int divID, string itmIDs,bool isHangerBarAdded)
        {
            InitializeComponent();
            this.menuName = menuNm;
            this.customerID = custID;
            this.divisionID = divID;
            this.itemIDs = itmIDs;
            this.isHangerBarAddedInCart = isHangerBarAdded;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does necessary settings when the form is loaded.
        /// Created By  : Suvarna S.    Date : 05-Apr-2001
        /// Modified By : Ravi K        Date : 08th Oct 2013
        /// Mod Reason  : Provided a new location for displaying the 
        ///               item selection screen to the right.
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            int currX = this.Location.X;
            int currY = this.Location.Y;
            this.Location = new Point(1150, 250);
            this.SetControlVisibility();
            this.txtQuantity.Focus();
           
            
            // ControlAdded by Umesh for loading empty list

            //while (lstDiscardItems.Items.Count > 1)
            //{
            //    lstDiscardItems.Items.RemoveAt(lstDiscardItems.Items.Count);
            //}

        }

        /// <summary>
        /// Function fill list for contracted items for selected customer.
        /// Created By  : Suvarna S.    Date : 01-Apr-2001
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        public bool FillContractedItemList(bool isDiscardsItem)
        {
            //Added by Umesh for understanding the logic
            //set the flag vadidate list is to true

            bool flagValidateList = true;

            //Added by Umesh for understanding the logic
            //initilize the objList for getting the item list
            List<Entities.LinenItemsExpectedWithName> objList =
                new List<Entities.LinenItemsExpectedWithName>();

            
            

            if (this.billingMethod == 0)
            {
                objList = BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(
                    this.customerID, this.divisionID);

                if ((objList != null) && (objList.Count > 0))
                {
                    DataTable dtLinenItems = Common.ListToDataTable(objList);

                    if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                    {
                        //if Condition written by Ravi K on 08th Jan 2014 to validate the filling of contracted Items 
                        //CheckList.
                        if (!isDiscardsItem)
                        {
                            //Added by Umesh for understanding the logic
                            //excluding the items which are already existed in grid
                            if (!string.IsNullOrEmpty(this.itemIDs))
                            {
                                DataView dtFilter = dtLinenItems.DefaultView;
                                dtFilter.RowFilter = "LinenItemID Not IN('" + this.itemIDs + "')";
                                dtLinenItems = dtFilter.ToTable();
                            }

                            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                            {
                                this.chklstItems.DataSource = dtLinenItems;
                                this.chklstItems.DisplayMember = "Name";
                                this.chklstItems.ValueMember = "LinenItemID";
                                this.chklstItems.SelectedIndex = 0;
                                flagValidateList = true;
                            }
                            else
                            {
                                flagValidateList = false;
                            }
                        }
                        else
                        {
                            //written by Ravi K on 08th Jan 2014 to fill all the items 
                            //even when the item was processed previously when the 
                            //processed Items are Discards.
                            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                            {
                                this.lstDiscardItems.DataSource = dtLinenItems;
                                this.lstDiscardItems.DisplayMember = "Name";
                                this.lstDiscardItems.ValueMember = "LinenItemID";
                                this.lstDiscardItems.SelectedIndex = 0;
                                this.lstDiscardItems.SelectedIndex = 0;
                                flagValidateList = true;
                            }
                            else
                            {
                                flagValidateList = false;
                            }
                        }
                    }
                }
                else
                {
                    flagValidateList = false;
                }
            }
            else
            {
                objList = BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(
                    this.customerID, this.divisionID);

                DataTable dtList = Classes.Common.ListToDataTable(objList);
                //Added by Ravi K on 09th Jan 2014 to enable the Processing of Items
                //billed by wt. in the case, Items billed by qty. are processed first and then 
                //select the Items billed by Wt.
                if (!isDiscardsItem)
                {
                    DataView dvFilter = dtList.DefaultView;
                    dvFilter.RowFilter = "BillingMethod = 1";
                    dtList = dvFilter.ToTable();
                }

                if ((dtList != null) && (dtList.Rows.Count > 0))
                {
                    DataTable dtLinenItems = dtList.Copy();

                    if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                    {
                        //if Condition written by Ravi K on 08th Jan 2014 to validate the filling of contracted Items 
                        //CheckList.
                        if (!isDiscardsItem)
                        {
                            if (!string.IsNullOrEmpty(this.itemIDs))
                            {
                                    DataView dtFilter = dtLinenItems.DefaultView;
                                    dtFilter.RowFilter = "LinenItemID Not IN('" + this.itemIDs + "')";
                                    dtLinenItems = dtFilter.ToTable();
                            }

                            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                            {
                                this.chklstItems.DataSource = dtLinenItems;
                                this.chklstItems.DisplayMember = "Name";
                                this.chklstItems.ValueMember = "LinenItemID";
                                this.chklstItems.SelectedIndex = 0;
                            }
                            else
                            {
                                flagValidateList = false;
                            }
                        }
                        else
                        {
                            //written by Ravi K on 08th Jan 2014 to fill all the items 
                            //even when the item was processed previously when the 
                            //processed Items are Discards.
                            if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                            {
                                this.lstDiscardItems.DataSource = dtLinenItems;
                                this.lstDiscardItems.DisplayMember = "Name";
                                this.lstDiscardItems.ValueMember = "LinenItemID";
                                this.lstDiscardItems.SelectedIndex = 0;
                                flagValidateList = true;
                            }
                            else
                            {
                                flagValidateList = false;
                            }
                        }
                    }
                }
                else
                {
                    flagValidateList = false;
                }
            }

            return flagValidateList;
        }

        /// <summary>
        /// Function performs Ok click action. 
        /// It sets selected item id and name to the properties,
        /// which are then used on Outgoing Clean program to add into datagridview
        /// Created By  : Suvarna S.    Date : 01-Apr-2001
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnOkClick()
        {
            if (this.ValidateForm())
            {
                this.drResult = DialogResult.OK;
                if (!this.isDiscards)
                {
                    if (this.chklstItems.Items.Count > 0)
                    {
                        if (this.chklstItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.chklstItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.chklstItems.Text);
                            this.DiscardMode = this.discardMode;
                            this.Close();
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }
                //else
                //{
                //    if (this.lstDiscardItems.Items.Count > 0)
                //    {
                //        if (this.lstDiscardItems.SelectedValue != null)
                //        {
                //            this.linenItemID = Classes.VC.ToInt32(this.chklstItems.SelectedValue);
                //            this.linenItemName = Classes.VC.ToString(this.chklstItems.Text);
                //            this.DiscardMode = this.discardMode;
                //            this.Close();
                //        }
                //    }
                //    else
                //    {
                //        Classes.Common.ShowMessage("There are no more contracted items.");
                //        this.Close();
                //    }
                //}
            }
        }

        /// <summary>
        /// Function does necessary validations before closing the form.
        /// Created By  : Suvarna S.    Date : 01-Apr-2001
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
        /// Created By: Ravi K      Date:09th Jan 2014
        /// Remarks: Sets the Visibility of the Controls between
        ///          Discards and Normal Items.
        /// </summary>
        private void SetControlVisibility()
        {
            if (isDiscards)
            {
                this.btnOK.Visible = false;
                this.btnViewImage.Visible = false;
                this.chklstItems.Visible = false;
                this.lstDiscardItems.Visible = true;                
                this.btnWearOut.Visible = true;
                this.btnAbused.Visible = false;
                this.btnEmptyCart.Visible = true;
                this.lblWarning.Visible = false;                
                this.btnWearOut.Enabled = true;
                this.btnAbused.Enabled = true;
                //this.btnWearOut.Location = new Point(242, 122);
                this.btnAbused.Location = new Point(242, 80);
                this.btnCancel.Location = new Point(242, 290);

            }
            else
            {
                lblWarning.Text = "Once an item has been selected which bills-by-quantity,\n " +
                                  "items billed-by-weight are no longer available for selection.";
                this.btnOK.Visible = true;
                this.btnViewImage.Visible = true;
                this.chklstItems.Visible = true;
                this.lstDiscardItems.Visible = false;                
                this.btnWearOut.Visible = false;
                this.btnAbused.Visible = false;
                this.btnGuestProperty.Visible = false;
                this.btnHotelDamage.Visible = false;
                this.btnLaundryDamange.Visible = false;
                this.btnHotelProperty.Visible = false;
                this.cmdTrash.Visible = false;
                //this.cmdTrash.Visible = false;
                this.btnEmptyCart.Visible = true;
                this.btnViewImage.Location = new Point(242, 125);
                //this.btnCancel.Location = new Point(242, 205);
                this.btnCancel.Visible = false;
            }
            if (this.isHangerBarAddedInCart)
            {
                this.cmdSelectHanger.Enabled = false;
            }
            if (this.itemIDs != "")
            {
                this.cmdSelectHanger.Enabled = false;
            }
        }

        #endregion Functions

        #region Form Events

        private void OutgoingCleanSelectItemsForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();

                //this.Location = new Point(830, 180);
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

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtQuantity, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtNetWeight_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtNetWeight, string.Empty);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void OutgoingCleanSelectItemsForm_KeyDown(object sender, KeyEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        private void chklstItems_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                this.btnOK.PerformClick();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void chklstItems_KeyDown(object sender, KeyEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        private void btnWearOut_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainPhysicalCount;
                            objPhysicalCountInput.ItemName = this.linenItemName;
                            
                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.WearOut);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                    Convert.ToString(Enums.DiscardsEnum.WearOut) + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void btnAbused_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainPhysicalCount;
                            objPhysicalCountInput.ItemName = this.linenItemName;
                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.Abused);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " + this.DiscardMode + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }

            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {
                
            }
        }

        private void btnEmptyCart_Click(object sender, EventArgs e)
        {
            if (this.ValidateForm())
            {
                this.drResult = DialogResult.OK;
                if (!this.isDiscards)
                {
                    this.linenItemID = Classes.VC.ToInt32(this.chklstItems.SelectedValue);
                    this.linenItemName = Classes.VC.ToString(this.chklstItems.Text);
                    this.DiscardMode = "EmptyCart";
                    this.Close();
                }
                else
                {
                    Classes.Common.ShowMessage("There are no more contracted items.");
                    this.Close();
                }
            }
        }



        private void btnGuestProperty_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            //this.linenItemID = 0;
                            //this.linenItemName = "Guest Property";
                            this.Close();


                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainQuantityAndNetWt;
                            objPhysicalCountInput.ItemName = this.linenItemName;

                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.Quantity = objPhysicalCountInput.PhysicalCount;
                                this.GrossWt = objPhysicalCountInput.GrossWt;

                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.GuestProperty);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                    Convert.ToString(Enums.DiscardsEnum.GuestProperty) + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void btnHotelProperty_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            //this.linenItemID = 0;
                            //this.linenItemName = "Laundry Damage";
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainQuantityAndNetWt;
                            objPhysicalCountInput.ItemName = this.linenItemName;

                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.HotelProperty);
                                this.GrossWt = objPhysicalCountInput.GrossWt;
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                    Convert.ToString(Enums.DiscardsEnum.HotelProperty) + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void btnLaundryDamange_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            //this.linenItemID = 0;
                            //this.linenItemName = "Laundry Damage";
                            //this.linenItemID = 0;
                            //this.linenItemName = "Laundry Damage";
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainPhysicalCount;
                            objPhysicalCountInput.ItemName = this.linenItemName;

                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.GrossWt = objPhysicalCountInput.GrossWt;
                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.LaundryDamage);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                //Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                //    Convert.ToString(Enums.DiscardsEnum.LaundryDamage) + " ?");
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for Laundry Damage ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void btnHotelDamage_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            //this.linenItemID = 0;
                            //this.linenItemName = "Laundry Damage";
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainPhysicalCount;
                            objPhysicalCountInput.ItemName = this.linenItemName;

                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.PhysicalCount = objPhysicalCountInput.PhysicalCount;
                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.HotelDamage);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                    Convert.ToString(Enums.DiscardsEnum.HotelDamage) + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void cmdTrash_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;

                    if (this.lstDiscardItems.Items.Count > 0)
                    {
                        if (this.lstDiscardItems.SelectedValue != null)
                        {
                            this.linenItemID = Classes.VC.ToInt32(this.lstDiscardItems.SelectedValue);
                            this.linenItemName = Classes.VC.ToString(this.lstDiscardItems.Text);
                            //this.linenItemID = 0;
                            //this.linenItemName = "Laundry Damage";
                            this.Close();

                            OutgoingCleanItemQuantityForm objPhysicalCountInput = new OutgoingCleanItemQuantityForm();
                            objPhysicalCountInput.OperationEnum = Enums.OperationEnum.ObtainGrossWeight;
                            objPhysicalCountInput.ItemName = this.linenItemName;

                            objPhysicalCountInput.ShowDialog();

                            if (objPhysicalCountInput.DrResult == DialogResult.OK)
                            {
                                this.grossWt = objPhysicalCountInput.GrossWt;
                                //this.physicalCount = objPhysicalCountInput.PhysicalCount;
                                this.discardMode = Convert.ToString(Enums.DiscardsEnum.Trash);
                                this.btnOK.PerformClick();
                            }
                            else
                            {
                                //Added by Ravi K on 8th Jan 2014 to avoid the repetitive display of
                                //Physical count form when the user cancels physical count entry.
                                this.drResult = DialogResult.Cancel;
                                this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.CartPacker);
                                Common.ConfirmMessageOK("Do you really intend to Skip Physical Count for " +
                                    Convert.ToString(Enums.DiscardsEnum.Trash) + " ?");
                            }
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage("There are no more contracted items.");
                        this.Close();
                    }
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
        }

        private void cmdSelectHanger_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    this.drResult = DialogResult.OK;
                    this.DiscardMode = Convert.ToString(Enums.DiscardsEnum.HangerBar);
                  
                }


            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {

            }
            this.drResult = DialogResult.OK;

            this.Close();
            
        }

        //private void btnDiscards_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        this.btnAbused.Enabled = true;
        //        this.btnWearOut.Enabled = true;
        //        this.lstDiscardItems.Visible = true;
        //        this.chklstItems.Visible = false;
        //        this.isDiscards = true;
        //        this.lstDiscardItems.Visible = true;
        //        this.FillContractedItemList();
        //        this.btnOK.Enabled = false;                
        //    }
        //    catch (Exception ex)
        //    {
        //        Classes.Common.DisplayError(ex);
        //    }

        //}

        //private void btnClose_Click(object sender, EventArgs e)
        //{
        //    //try
        //    //{
        //    //    this.drResult = DialogResult.Cancel;
        //    //    this.Close();
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    Common.DisplayError(ex);
        //    //}
        //}
        #endregion Form Events
    }
}