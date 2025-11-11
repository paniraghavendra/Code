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
    /// CartsViewForm.cs - File name : This class file is the code behind file 
    /// for CartsViewForm, which is used to view Carts
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12/09/2010(MM/dd/yyyy)
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class CartViewForm : BaseForm
    {
        #region Private variables
                
        private int id;
        private OperationEnum operation;
        private DialogResult result;
        private Cart cart;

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
        
        public DialogResult Result
        {
            set
            {
                result = value;
            }
            get
            {
                return result;
            }
        }

        public Cart Cart
        {
            set
            {
                cart = value;
            }
            get
            {
                return cart;
            }
        }

        #endregion Public properties

        #region Constructors

        public CartViewForm()
        {
            InitializeComponent();
        }

        public CartViewForm(OperationEnum Mode)
        {
            InitializeComponent();                    
            operation = Mode;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function disables group boxes in view mode
        /// </summary>
        public void DisableInViewMode()
        {
            grpCartDetails.Enabled = false;
            grpCartAssignmentHistory.Enabled = false;
        }       

        /// <summary>
        /// Functions fills all the controls with appropriate values.        
        /// </summary>
        private void FillControls()
        {
            List<Cart> objCart = new List<Cart>();
            objCart = BL.Cart.CartSelect();

            if (id > 0)
            {
                BL.Customer.FillCustomerCombobox(cboCustomer, false, SelectAllEnum.Select);

                Entities.Cart Cart = objCart.Find(
                        delegate(Entities.Cart c)
                        {
                            return c.ID == id;
                        }
                        );

                if (Cart != null)
                {
                    txtMachineReadableCartID.Text = Cart.MachineRedableCartID;
                    txtHumanReadableCartID.Text = Convert.ToString(Cart.HumanRedableCartID);
                    txtTareWeight.Text = Convert.ToString(Cart.TareWeight);

                    bool locationFlag = Convert.ToBoolean(Cart.Location);
                    if (!locationFlag)
                    {
                        rdoPlant.Checked = true;
                    }
                    else
                    {
                        rdoCustomer.Checked = true;
                    }

                    bool isMaintenanceHold = Convert.ToBoolean(Cart.IsMaintenanceHold);
                    if (!isMaintenanceHold)
                    {
                        rdoYes.Checked = true;
                    }
                    else
                    {
                        rdoNo.Checked = true;
                    }

                    if (Cart.CustomerID != null)
                    {
                        cboCustomer.SelectedValue = Cart.CustomerID;
                    }

                    if (Cart.MaintenanceRequsetedDate != null)
                    {
                        dtpMaintenanceRequestedDate.Value = 
                            Convert.ToDateTime(Cart.MaintenanceRequsetedDate);
                    }

                    if (Cart.MaintenanceCompletedDate != null)
                    {
                        dtpMaintenanceCompletedDate.Value = 
                            Convert.ToDateTime(Cart.MaintenanceCompletedDate);
                    }
                    txtNotes.Text = Cart.Notes;

                    GetCartAssignmentHistory();
                }
            }            
        }

        /// <summary>
        /// Function to get cart assignment history and bind it to DataGridView
        /// </summary>
        private void GetCartAssignmentHistory()
        {
            List<CartAssignment> objCartAssignment = new List<CartAssignment>();
            objCartAssignment = BL.CartAssignment.CartAssignmentSelect();

            dgvCartAssignmentHistory.DataSource = objCartAssignment;            
        }

        /// <summary>
        /// Functions calls CartEditForm for update functionality
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            if (id > 0)
            {
                CartCreateForm objManageCartsMForm = new CartCreateForm(operation, this.Text.Trim());
                objManageCartsMForm.ID = id;
                objManageCartsMForm.ShowDialog();
                result = objManageCartsMForm.DrResult;
            }
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill controls in view and edit mode
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param> 
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(Text);            

            if (cboCustomer.Items.Count > 0)
            {
                cboCustomer.SelectedIndex = 0;
            }

            FillControls();
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
       
        private void ManageCartsVForm_Load(object sender, EventArgs e)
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

        private void btnEditCart_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.Edit;
                CallForm(operation);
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
                Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CartViewForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Form Events
    }
}