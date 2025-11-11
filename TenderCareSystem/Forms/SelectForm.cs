using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// SelectForm.cs - File name : This class file is the code behind file 
    /// for SelectForm, which is used to select anything from the database
    /// and displayes in the list. Returns id and name of selected record.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 05-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 25-Apr-2012
    /// Modified Reason : Added new select case to fill list 
    /// and created new function for the same.
    /// </history>
    
    public partial class SelectForm : Form
    {
        #region Private Variables

        private TransactionTypeEnum tableName;
        private int valueMember;
        private string displayMember;
        private int customerID;
        private string menuName;
        private int callFrom;

        private bool isHideLinenType = false;
        
        #endregion Private Variables

        #region Public Properties

        public int ValueMember
        {
            set
            {
                this.valueMember = value;
            }
            get
            {
                return this.valueMember;
            }
        }

        public string DisplayMember
        {
            set
            {
                this.displayMember = value;
            }
            get
            {
                return this.displayMember;
            }
        }

        public int CustomerID
        {
            set
            {
                this.customerID = value;
            }
            get
            {
                return this.customerID;
            }
        }

        #endregion Public Properties

        #region Constructors

        public SelectForm()
        {
            InitializeComponent();
        }

        public SelectForm(TransactionTypeEnum tabName, string mnuNm, int clFrom)
        {
            InitializeComponent();
            this.tableName = tabName;
            this.menuName = mnuNm;
            this.callFrom = clFrom;
        }

        public SelectForm(TransactionTypeEnum tabName, string mnuNm, int clFrom, bool hideLinenTypes)
        {
            InitializeComponent();
            this.tableName = tabName;
            this.menuName = mnuNm;
            this.callFrom = clFrom;
            this.isHideLinenType = hideLinenTypes;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets form caption as it gets call for two different purpose
        /// Created By  : Suvarna S.    Date : 05-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetCaption()
        {
            switch (this.callFrom)
            {
                case 1:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Select Customer");
                    break;

                case 2:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Select Customer Division");
                    break;

                case 3:
                    this.Text = Classes.Common.FormCaption(this.menuName + "\\Select Type");
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function gets customers from EDM and fills list
        /// Created By  : Suvarna S.    Date : 05-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillListWithCustomer()
        {
            List<Customer> objCustomer = new List<Customer>();
            objCustomer = BL.Customer.CustomerSelect();
            
            if ((objCustomer != null) && (objCustomer.Count > 0))
            {                
                this.lstSelect.DataSource = objCustomer;
                this.lstSelect.DisplayMember = "DeliverToName";
                this.lstSelect.ValueMember = "ID";
                this.lstSelect.SelectedIndex = 0;
            }            
        }

        /// <summary>
        /// Function gets customer divisions from EDM and fills list
        /// Created By  : Suvarna S.    Date : 05-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillListWithCustomerDivision()
        {
            List<CustomerwiseDivision> objCustomerDivision = new List<CustomerwiseDivision>();
            objCustomerDivision = BL.Customer.CustomerwiseDivisionSelectForSelected(
                this.customerID);

            if ((objCustomerDivision != null) && (objCustomerDivision.Count > 0))
            {
                DataTable dtCustDiv = Common.ListToDataTable(objCustomerDivision);
                dtCustDiv.Columns.Add("Division");

                foreach (DataRow dtRow in dtCustDiv.Rows)
                {
                    dtRow["Division"] = BL.CustomerDivision.GetCustomerDivision(
                        VC.ToInt32(dtRow["CustomerDivisionID"]));
                }

                this.lstSelect.DataSource = dtCustDiv;
                this.lstSelect.DisplayMember = "Division";
                this.lstSelect.ValueMember = "CustomerDivisionID";
                this.lstSelect.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Function gets linen types form enum and fills list
        /// Created By  : Suvarna S.    Date : 25-Apr-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        //private void FillListWithLinenType()
        //{
        //    DataTable dtLinenType = BL.LinenType.GetLinenTypes();

        //    if ((dtLinenType != null) && (dtLinenType.Rows.Count > 0))
        //    {
        //        if (this.isHideLinenType)
        //        {
        //            int[] indicesToRemove = { 7, 8, 10, 11 };

        //            // Reverse the indices to remove them safely (start from the highest index)
        //            Array.Sort(indicesToRemove);
        //            Array.Reverse(indicesToRemove);

        //            foreach (int index in indicesToRemove)
        //            {
        //                if (index >= 0 && index < dtLinenType.Rows.Count)
        //                {
        //                    dtLinenType.Rows.RemoveAt(index);
        //                }
        //            }
        //            //// Remove the last three rows if there are at least three rows
        //            //int rowsToRemove = Math.Min(2, dtLinenType.Rows.Count);
        //            //for (int i = 0; i < rowsToRemove; i++)
        //            //{
        //            //    dtLinenType.Rows.RemoveAt(dtLinenType.Rows.Count - 1);
        //            //}

        //        }
        //        else
        //        {
        //            // Remove specific indices: 6 and 7
        //            int[] indicesToRemove = { 5, 6, 8 };

        //            // Reverse the indices to remove them safely (start from the highest index)
        //            Array.Sort(indicesToRemove);
        //            Array.Reverse(indicesToRemove);

        //            foreach (int index in indicesToRemove)
        //            {
        //                if (index >= 0 && index < dtLinenType.Rows.Count)
        //                {
        //                    dtLinenType.Rows.RemoveAt(index);
        //                }
        //            }
        //        }


        //        //Added Yogesh Gugale 18-June-2019 show the special linen types list (Hypoallergenic, Inventory, New Linen,
        //        //& Soil Counts) in alphabetical order
        //        dtLinenType.DefaultView.Sort = "Type asc";
        //        dtLinenType = dtLinenType.DefaultView.ToTable();

               

        //        this.lstSelect.DataSource = dtLinenType;
        //        this.lstSelect.DisplayMember = "Type";
        //        this.lstSelect.ValueMember = "ID";
        //        this.lstSelect.SelectedIndex = 0;
        //    }
        //}
        private void FillListWithLinenType()
        {
            DataTable dtLinenType = BL.LinenType.GetLinenTypes();

            if (dtLinenType == null || dtLinenType.Rows.Count == 0)
                return;

            // Determine indices to remove
            int[] indicesToRemove = this.isHideLinenType
                ? new[] { 7, 8, 9, 10, 11 }
                : new[] { 5, 6, 7 };

            // Remove specified indices
            RemoveRowsByIndices(dtLinenType, indicesToRemove);

            // Sort the data table by the "Type" column
            dtLinenType.DefaultView.Sort = "Type ASC";
            dtLinenType = dtLinenType.DefaultView.ToTable();

            // Bind the sorted and filtered DataTable to the ListBox
            BindDataToListBox(dtLinenType);
        }

        private void RemoveRowsByIndices(DataTable dataTable, int[] indicesToRemove)
        {
            // Reverse sort indices to remove safely
            Array.Sort(indicesToRemove);
            Array.Reverse(indicesToRemove);

            foreach (int index in indicesToRemove)
            {
                if (index >= 0 && index < dataTable.Rows.Count)
                {
                    dataTable.Rows.RemoveAt(index);
                }
            }
        }

        private void BindDataToListBox(DataTable dataTable)
        {
            if (dataTable.Rows.Count > 0)
            {
                this.lstSelect.DataSource = dataTable;
                this.lstSelect.DisplayMember = "Type";
                this.lstSelect.ValueMember = "ID";
                this.lstSelect.SelectedIndex = 0; // Set default selection
            }
            else
            {
                this.lstSelect.DataSource = null; // Clear the list if no data
            }
        }



        /// <summary>
        /// Function does initial settings when form loads and fill list
        /// Created By  : Suvarna S.    Date : 05-Apr-2011
        /// Modified By : Suvarna S.    Date : 25-Apr-2012
        /// Mod Reason  : Added new case to fill list for linen type
        /// </summary>
        private void OnFormLoad()
        {
            this.SetCaption();

            switch (this.tableName)
            {
                case TransactionTypeEnum.Customer:
                    this.FillListWithCustomer();
                    break;

                case TransactionTypeEnum.CustomerDivision:
                    this.FillListWithCustomerDivision();
                    break; 

                case TransactionTypeEnum.LinenType:
                    this.FillListWithLinenType();
                    break;


                case TransactionTypeEnum.HangerBar:
                    this.FillListWithHangerBars();
                    break;


                default:
                    break;
            }
        }

        #endregion Functions

        #region Events

        private void SelectForm_Load(object sender, EventArgs e)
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
                if (this.lstSelect.SelectedValue != null)
                {
                    this.valueMember = VC.ToInt32(this.lstSelect.SelectedValue);
                    this.displayMember = this.lstSelect.Text.Trim();//.ToString().Replace("&", "&&");                    
                }
                else
                {
                    this.valueMember = 0;
                    this.displayMember = string.Empty;
                }

                this.Close();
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

        private void lstSelect_DoubleClick(object sender, EventArgs e)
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

        private void SelectForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.Close();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }        

        private void lstSelect_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.Select();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Function gets hanger bars and fills list
        /// Created By  : Umesh W.    Date : 27-Dec-23
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillListWithHangerBars()
        {
            DataTable dtHangerBars = BL.Cart.GetHangerBars();

            if ((dtHangerBars != null) && (dtHangerBars.Rows.Count > 0))
            {
                dtHangerBars.DefaultView.Sort = "ID asc";
                dtHangerBars = dtHangerBars.DefaultView.ToTable();

                this.lstSelect.DataSource = dtHangerBars;
                this.lstSelect.DisplayMember = "MachineRedableCartID";
                this.lstSelect.ValueMember = "ID";
                this.lstSelect.SelectedIndex = 0;
            }
        }

        #endregion Events
    }
}