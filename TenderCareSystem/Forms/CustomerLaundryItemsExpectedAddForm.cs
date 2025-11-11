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
using System.Reflection;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateLaundryItemsExpectedForm.cs - File name : This class file is the code behind file 
    /// for UpdateLaundryItemsExpectedForm, 
    /// which is used to Update Laundry Items Expected
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/13/2010(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason :
    /// </history>

    public partial class CustomerLaundryItemsExpectedAddForm : BaseForm
    {
        #region Private variables

        private LinenItemsExpected linenItemsExpected;
        private OperationEnum operation;
        private DataTable dtItemDetails;
        private string itemIDs = string.Empty;
        private DialogResult drResult;
        private int customerID;
        private string divisionIDs;
        private int divisionID;
        private string menuName = string.Empty;

        #endregion Private variables

        #region Public properties

        public LinenItemsExpected LinenItemsExpected
        {
            set
            {
                linenItemsExpected = value;
            }
            get
            {
                return linenItemsExpected;
            }
        }

        public DataTable ItemDetails
        {
            set
            {
                dtItemDetails = value;
            }
            get
            {
                return dtItemDetails;
            }
        }

        public string ItemIDs
        {
            set
            {
                itemIDs = value;
            }
            get
            {
                return itemIDs;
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

        #endregion Public properties

        #region Constructors

        public CustomerLaundryItemsExpectedAddForm()
        {
            InitializeComponent();
        }

        public CustomerLaundryItemsExpectedAddForm(string mnuName, OperationEnum Mode, string itemIds, int custId, string divIDs, int divID)
        {
            InitializeComponent();
            operation = Mode;
            itemIDs = itemIds;
            customerID = custId;
            divisionIDs = divIDs;
            divisionID = divID;
            menuName = mnuName;
        }

        #endregion Constructors

        #region Functions
        
        /// <summary>
        /// Function fills Category Check listbox
        /// </summary>
        private void FillCategoryChecklist()
        {
            if (cboCustomerDivision.SelectedValue != null)
            {
                chklstCategory.DataSource = null;

                List<LinenItemCategory> objLinenItemCategory = new List<LinenItemCategory>();                
                objLinenItemCategory = BL.LinenItemCategory.LinenItemCategorySelectForCustomerDivisions(
                    cboCustomerDivision.SelectedValue.ToString());

                DataTable dtLinenItemCategory = Classes.Common.ListToDataTable(objLinenItemCategory);               
               
                if (objLinenItemCategory != null)
                {
                    chklstCategory.DataSource = objLinenItemCategory;
                    chklstCategory.DisplayMember = "Name";
                    chklstCategory.ValueMember = "ID";
                    chklstCategory.SelectedIndex = 0;
                }                
            }

            for (int itemCount = 0; itemCount <= this.chklstCategory.Items.Count - 1; itemCount ++)
            {
                this.chklstCategory.SetItemChecked(itemCount, true);
            }
        }        

        /// <summary>
        /// Function validates form input
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            if (chklstName.SelectedItems.Count > 0)
            {
                Classes.Common.ConfirmMessageYesNoCancel(Properties.Resources.SelectItemMessage);               
            }
            else
            {
                validateFlag = false;
            }

            return validateFlag;
        }

        /// <summary>
        /// Function is called on ok click which further calls insert function which 
        /// actually inserts data into database
        /// </summary>
        /// <returns></returns>
        private bool PerformInsertUpdate()
        {
            bool insertFlag = false;

            switch (operation)
            {
                case OperationEnum.Create:
                    if (ValidateForm())
                    {
                        insertFlag = Insert();                        
                    }
                    else
                    {
                        insertFlag = false;
                    }
                    break;

                default:
                    insertFlag = true;
                    break;
            }

            return insertFlag;
        }

        /// <summary>
        /// Function inserts data to database through form EDM
        /// Check for duplicate values
        /// </summary>
        private bool Insert()
        {
            bool insertFlag = false;

            drResult = Classes.Common.ConfirmMessageYesNoCancel();

            switch (drResult)
            {
                case DialogResult.Yes:
                case DialogResult.No:
                    insertFlag = true;
                    break;

                case DialogResult.Cancel:
                    insertFlag = false;
                    break;

                default:
                    break;
            }

            return insertFlag;
        }        

        /// <summary>
        /// Function fills Item Check list with the items which are not present in the 
        /// DataGridView on previous form
        /// Modified By: Ravi k     Date: 04th Mar 2013
        /// Remarks: Added a Status at Line No.:272 Filter to avoid display of Inactive Items 
        ///          in the Add Contracted Items Screen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FillItemChecklist()
        {
            chklstName.DataSource = null;
            List<LinenItem> objLinenItem = new List<LinenItem>();
            objLinenItem = BL.LinenItem.LinenItemSelect();

            if (objLinenItem != null)
            {
                DataTable dtLinenItem = Classes.Common.ListToDataTable(objLinenItem);

                if (dtLinenItem != null)
                {
                    string ids = string.Empty;

                    CheckedListBox.CheckedItemCollection collection = chklstCategory.CheckedItems;

                    foreach (LinenItemCategory col in collection)
                    {
                        if (ids == string.Empty) ids = VC.ToString(col.ID);
                        else
                        {
                            ids = ids + "," + VC.ToString(col.ID);
                        }
                    }

                    DataView dtFilter = new DataView(dtLinenItem);
                    if (!string.IsNullOrEmpty(ids))
                    {
                        dtFilter.RowFilter = "LinenItemCategoryID in (" + ids + ") and CustomerID = " + customerID;
                        dtLinenItem = dtFilter.ToTable();
                        if (!string.IsNullOrEmpty(itemIDs))
                        {
                            DataView dtFilter1 = new DataView(dtLinenItem);
                            dtFilter1.RowFilter = "ID Not IN(" + itemIDs + ") AND Status = 1";
                            //dtFilter1.RowFilter = " ";
                            dtLinenItem = dtFilter1.ToTable();
                        }

                        if (dtLinenItem.Rows.Count > 0)
                        {
                            chklstName.DataSource = dtLinenItem;
                            chklstName.DisplayMember = "Name";
                            chklstName.ValueMember = "ID";
                            chklstName.SelectedIndex = 0;
                        }
                        else
                        {
                            //Classes.Common.ShowMessage("No Item To Select");
                        }
                    }
                }
            }
            else
            {
                //Classes.Common.ShowMessage("No Item To Select");
            }
        }        

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function to perform form load settings
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = this.menuName + "\\" + this.Text + "\\[Add]";
            
            BL.CustomerDivision.FillDivisionComboboxForSelectedDivisions(cboCustomerDivision, false, SelectAllEnum.All, divisionIDs);

            if (this.divisionID != 0)
            {
                this.cboCustomerDivision.SelectedValue = this.divisionID;
            }

            FillCategoryChecklist();

            //if (operation == OperationEnum.Edit)
            {               
                FillItemChecklist();
            }
        }

        /// <summary>
        /// Selected Items are added as comma sepearated to itemIDs property
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>        
        private void OnOkClick()
        {
            CheckedListBox.CheckedItemCollection collectionItems = chklstName.CheckedItems;
            string items = Classes.Common.ListToCSV(collectionItems);

            if (string.IsNullOrEmpty(itemIDs))
            {
                itemIDs = items;
            }
            else
            {
                itemIDs = itemIDs + "," + items;
            }
            
            if (string.IsNullOrEmpty(itemIDs))
            {
                drResult = DialogResult.Cancel;

                if (chklstName.Items.Count == 0)
                {
                    Classes.Common.ShowMessage("Please select Linen item category and press Get Items button.");
                }
                else if (chklstName.CheckedItems.Count == 0)
                {
                    Classes.Common.ShowMessage("Please select Linen items");
                }
            }
            else
            {
                drResult = DialogResult.OK;
                this.Close();
            }
        }

        #endregion Form Load and Button Click Functions

        #region Events

        private void UpdateLaundryItemsExpectedForm_Load(object sender, EventArgs e)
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
                OnOkClick();                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
       
        private void btnGetItems_Click(object sender, EventArgs e)
        {
            try
            {
                FillItemChecklist();

                if (this.chklstName.Items.Count == 0)
                {
                    Classes.Common.ShowMessage("No Item To Select");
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

        private void CustomerLaundryItemsExpectedAddForm_KeyDown(object sender, KeyEventArgs e)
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
                // Becouse its will display message for every key down.
            }
        }       

        private void btnGetCategories_Click(object sender, EventArgs e)
        {
            try
            {
                FillCategoryChecklist();                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void cboCustomerDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillCategoryChecklist();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}