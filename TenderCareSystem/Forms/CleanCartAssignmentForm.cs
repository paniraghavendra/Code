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
    /// CleanCartAssignmentForm.cs - File name : This class file is the code behind file 
    /// for CleanCartAssignmentForm, 
    /// which is used to assign Carts to customer
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 12/24/2010(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CleanCartAssignmentForm : BaseForm
    {
        #region Private variables

        private DialogResult drResult;
        private CartAssignment cartAssignment;
        private bool cartDoesnotExists = false;
        private string menuName;

        #endregion Private variables

        #region Constructors

        public CleanCartAssignmentForm()
        {
            InitializeComponent();
        }

        public CleanCartAssignmentForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors

        #region Functions
        
        /// <summary>
        /// Function inserts data to database through EDM
        /// Check for duplicate values
        /// </summary>
        private bool CartAssignmentInsert()
        {
            bool flagPerformInsert = false;
            
            ObjectResult<CartAssignmentInsert_Result> objResult;
            cartAssignment = new Entities.CartAssignment();
            cartAssignment.MachineRedableCartID = txtMachineReadableCartID.Text;
            if (!string.IsNullOrEmpty(txtHumanReadableCartID.Text))
            {
                cartAssignment.HumanRedableCartID = Convert.ToInt32(txtHumanReadableCartID.Text);
            }
            cartAssignment.CustomerID = Convert.ToInt32(cboCustomer.SelectedValue);

            if (IsCartAssigned())
            {
                drResult = Classes.Common.ConfirmMessageYesNoCancel();
                switch (drResult)
                {
                    case DialogResult.Yes:                            
                        ConnectionString objCon = new ConnectionString();                            
                        objResult = objCon.objTenderCareSystemContainer.CartAssignmentInsert(
                        cartAssignment.MachineRedableCartID, cartAssignment.HumanRedableCartID
                        , Convert.ToDateTime(Classes.Common.GetServerDate().ToShortDateString()) 
                        , Convert.ToBoolean(0), Convert.ToByte(1), cartAssignment.CustomerID, false);
                        cartAssignment.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

                        // Once the cart is assigned to customer change its location from plant to customer 
                        // and also update customer id to whom its been assigned
                        // Get cart Location
                        CartLocationEnum location = BL.Cart.GetLocation(
                            Convert.ToInt32(txtHumanReadableCartID.Text.Trim()));

                        // If location = customer then ask user to change cart location
                        if (location == CartLocationEnum.Plant)
                        {
                            ConnectionString objConn = new ConnectionString();
                            objConn.objTenderCareSystemContainer.CartLocationUpdate(
                                Convert.ToInt32(txtHumanReadableCartID.Text.Trim()), 
                                1, cartAssignment.CustomerID);
                        }

                        BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CartAssignment
                            , VC.ToString(cartAssignment.ID), ""
                            , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                            , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                            , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                            , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
                            
                        flagPerformInsert = true;
                        break;

                    case DialogResult.No:
                        flagPerformInsert = true;
                        break;

                    case DialogResult.Cancel:
                        flagPerformInsert = false;
                        break;

                    default:
                        break;
                }                   
            }
            else
            {
                if (cartDoesnotExists)
                {
                    Classes.Common.ShowMessage("Cart does not exists");
                }
                else
                {
                    Classes.Common.ShowMessage("Cart is already assigned");
                }
                txtHumanReadableCartID.Focus();
                flagPerformInsert = false;
            }

            return flagPerformInsert;
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool IsCartAssigned()
        {
            cartDoesnotExists = false;
            if ((IsHumanRedableCartIDExists()) && (IsMachineRedableCartIDExists()))
            {
                if ((CheckHumanRedable()) && (CheckMachineRedable()))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }                   
            else
            {
                cartDoesnotExists = true;
                return false;
            }
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool IsMachineRedableCartIDExists()
        {
            List<Cart> objCart = new List<Cart>();
            objCart = BL.Cart.CartSelect();

            Entities.Cart Cart = objCart.Find(
                         delegate(Entities.Cart c)
                         {
                             return c.MachineRedableCartID == 
                                 txtMachineReadableCartID.Text.Trim();
                         }
                         );

            if (Cart != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool IsHumanRedableCartIDExists()
        {
            List<Cart> objCart = new List<Cart>();
            objCart = BL.Cart.CartSelect();

            Entities.Cart Cart = objCart.Find(
                         delegate(Entities.Cart c)
                         {
                             return c.HumanRedableCartID == 
                                 VC.ToInt32(txtHumanReadableCartID.Text.Trim());
                         }
                         );

            if (Cart != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }        

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool CheckHumanRedable()
        {
            List<CartAssignment> objCartAssignment = new List<CartAssignment>();
            objCartAssignment = BL.CartAssignment.CartAssignmentSelect();

            Entities.CartAssignment CartAssignment = objCartAssignment.Find(
                         delegate(Entities.CartAssignment c)
                         {
                             return c.HumanRedableCartID == 
                                 VC.ToInt32(txtHumanReadableCartID.Text.Trim());
                         }
                         );

            if (CartAssignment != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Function checks for necessary duplicate values
        /// </summary>
        /// <returns></returns>
        private bool CheckMachineRedable()
        {
            List<CartAssignment> objCartAssignment = new List<CartAssignment>();
            objCartAssignment = BL.CartAssignment.CartAssignmentSelect();

            Entities.CartAssignment CartAssignment = objCartAssignment.Find(
                         delegate(Entities.CartAssignment c)
                         {
                             return c.MachineRedableCartID == 
                                 txtMachineReadableCartID.Text.Trim();
                         }
                         );

            if (CartAssignment != null)
            {
                return true;
            }
            else
            {
                return false;
            }          
        }
        
        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            bool flagValidate = true;
            errorProvider.Clear();

            if (cboCustomer.SelectedIndex == -1)
            {
                errorProvider.SetError(cboCustomer, "Please select Customer");
                cboCustomer.Focus();
                flagValidate = false;
            }

            if (string.IsNullOrEmpty(txtHumanReadableCartID.Text.Trim()))
            {
                if (string.IsNullOrEmpty(txtMachineReadableCartID.Text.Trim()))
                {
                    errorProvider.SetError(txtHumanReadableCartID
                        , "Please enter Human Readable Cart ID #.");
                    errorProvider.SetError(txtMachineReadableCartID
                        , "Please enter Machine Readable Cart ID #.");
                    txtHumanReadableCartID.Focus();
                    flagValidate = false;
                }
            }

            return flagValidate;
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function performs insert
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            if (ValidateForm())
            {
                if (CartAssignmentInsert())
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events
        
        private void PerformCleanCartAssignmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

                BL.Customer.FillCustomerCombobox(cboCustomer, false, SelectAllEnum.Select);                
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
                if (!OnOkClick())
                {
                    drResult = DialogResult.Cancel;
                }                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        
       
        private void btnClose_Click(object sender, EventArgs e)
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

        /// <summary>
        /// If user enters human readable cart id 
        /// machine readable id will be populated automatically if its empty
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtHumanReadableCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtHumanReadableCartID.Text.Trim() != txtMachineReadableCartID.Text.Trim())
                {                    
                    List<Cart> objCart = new List<Cart>();
                    objCart = BL.Cart.CartSelect();

                    Entities.Cart Cart = objCart.Find(
                         delegate(Entities.Cart c)
                         {
                             return c.HumanRedableCartID == 
                                 VC.ToInt32(txtHumanReadableCartID.Text.Trim());
                         }
                         );

                    if (Cart != null)
                    {
                        if (string.IsNullOrEmpty(txtMachineReadableCartID.Text))
                        {
                            txtMachineReadableCartID.Text = Cart.MachineRedableCartID;
                        }
                    } 
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// If user enters machin readable cart id 
        /// human readable id will be populated automatically if its emtpy
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtMachineReadableCartID_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtHumanReadableCartID.Text.Trim() != 
                    txtMachineReadableCartID.Text.Trim())
                {
                    List<Cart> objCart = new List<Cart>();
                    objCart = BL.Cart.CartSelect();

                    Entities.Cart Cart = objCart.Find(
                         delegate(Entities.Cart c)
                         {
                             return c.MachineRedableCartID == 
                                 txtMachineReadableCartID.Text.Trim();
                         }
                         );

                    if (Cart != null)
                    {
                        if (string.IsNullOrEmpty(txtHumanReadableCartID.Text))
                        {
                            txtHumanReadableCartID.Text = 
                                Convert.ToString(Cart.HumanRedableCartID);
                        }
                    }    
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void txtHumanReadableCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtHumanReadableCartID, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtMachineReadableCartID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtMachineReadableCartID, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboCustomer, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CleanCartAssignmentForm_KeyDown(object sender, KeyEventArgs e)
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