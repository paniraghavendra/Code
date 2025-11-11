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
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CartMaintenanceForm.cs - File name : This class file is the code behind file for 
    /// CartMaintenanceForm, which is used to add cart maintenance entry.    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/03/2011(MM/dd/yyyy)
    /// Modified By : --
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class CartMaintenanceForm : BaseForm
    {
        #region Private variables

        private CartMaintenance cartMaintenance;
        private DialogResult drResult;
        private string menuName;

        #endregion Private variables

        #region Constructors

        public CartMaintenanceForm()
        {
            InitializeComponent();
        }

        public CartMaintenanceForm(string menu)
        {
            InitializeComponent();
            menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function validates form input
        /// </summary>
        /// <returns></returns>
        private bool ValidateForm()
        {
            errorProvider.Clear();
                        
            if (string.IsNullOrEmpty(txtHumanReadableCartID.Text.Trim()))
            {
                if (string.IsNullOrEmpty(txtMachineReadableCartID.Text.Trim()))
                {
                    errorProvider.SetError(txtHumanReadableCartID
                        , "Please enter Human Readable Cart ID #");
                    errorProvider.SetError(txtMachineReadableCartID
                        , "Please enter Machine Readable Cart ID #");
                    txtHumanReadableCartID.Focus();
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Function inserts record into database through EDM
        /// </summary>
        /// <returns></returns>
        private bool CartMaintenanceInsert()
        {
            bool flagInsert = false;

            int humanReadableID = 0;

            if (!string.IsNullOrEmpty(txtHumanReadableCartID.Text.Trim()))
            {
                humanReadableID = Convert.ToInt32(txtHumanReadableCartID.Text.Trim());
            }

            bool activityFlag = BL.CartMaintenance.CheckActivity(humanReadableID);

            if ((activityFlag) && (rdoMaintenanceRequested.Checked))
            {
                if (!BL.CartMaintenance.CheckHumanRedableIDExists(humanReadableID))
                {
                    SetValues();

                    // Check whether cart is existing in cart table
                    if (BL.Cart.CheckMachineRedableIDExists(txtMachineReadableCartID.Text.Trim())
                        || BL.Cart.CheckHumanRedableIDExists(humanReadableID))
                    {
                        // Get cart Location
                        CartLocationEnum location = BL.Cart.GetLocation(humanReadableID);

                        // If location = customer then ask user to change cart location
                        if (location == CartLocationEnum.Customer)
                        {
                            drResult = Classes.Common.ConfirmMessageYesNo(
                                Properties.Resources.CartLocationMessage);
                            if (drResult == System.Windows.Forms.DialogResult.Yes)
                            {
                                drResult = BL.Cart.ChangeLocationToPlant(
                                    Convert.ToInt32(cartMaintenance.HumanRedableCartID)
                                    , cartMaintenance.MachineRedableCartID);
                                flagInsert = InsertCartMaintenance();
                            }
                        }
                        else
                        {
                            flagInsert = InsertCartMaintenance();
                        }
                    }
                    else
                    {
                        Classes.Common.ShowMessage(Properties.Resources.DoesnotExistsMessage);
                        txtMachineReadableCartID.Text = string.Empty;
                        txtHumanReadableCartID.Text = string.Empty;
                        txtMachineReadableCartID.Focus();
                        flagInsert = false;
                    }
                }
                else
                {
                    if ((activityFlag) && (rdoMaintenanceRequested.Checked))
                    {
                        drResult = Classes.Common.ConfirmMessageYesNo(
                            "Cart maintenance is already requested. " +
                            "Do you want to change the activity?");
                        if (drResult == DialogResult.Yes)
                        {
                            if (activityFlag)
                            {
                                flagInsert = false;
                            }
                        }
                    }
                    else
                    {
                        if (activityFlag)
                        {
                            SetValues();
                            UpdateCartMaintenance();
                            flagInsert = true;
                        }
                        else
                        {
                            flagInsert = false;
                        }
                    }
                }
            }
            else
            {
                if ((!activityFlag) && (rdoMaintenanceCompleted.Checked))
                {
                    SetValues();
                    UpdateCartMaintenance();
                    flagInsert = true;
                }
                else if ((!activityFlag) && (rdoMaintenanceRequested.Checked))
                {
                    drResult = Classes.Common.ConfirmMessageYesNo(
                        "Cart maintenance is already requested. " +
                        "Do you want to change the activity?");
                    if (drResult == DialogResult.Yes)
                    {
                        if (activityFlag)
                        {
                            flagInsert = false;
                        }
                    }
                }
                else
                {
                    Classes.Common.ShowMessage(
                        "There is no record for this cart to update the status.");
                    flagInsert = false;
                }
            }

            return flagInsert;
        }        

        /// <summary>
        /// Function sets value
        /// </summary>
        private void SetValues()
        {            
            cartMaintenance = new Entities.CartMaintenance();
            cartMaintenance.MachineRedableCartID = txtMachineReadableCartID.Text;
            if (!string.IsNullOrEmpty(txtHumanReadableCartID.Text.Trim()))
            {
                cartMaintenance.HumanRedableCartID = Convert.ToInt32(txtHumanReadableCartID.Text);
            }
            else
            {
                cartMaintenance.HumanRedableCartID = 0;
            }

            if (rdoMaintenanceRequested.Checked)
            {
                cartMaintenance.Activity = 0;
            }
            else
            {
                cartMaintenance.Activity = 1;
            }

            if (rdoPhysicalTagYes.Checked)
            {
                cartMaintenance.HasPhysicalTag = false;
            }
            else
            {
                cartMaintenance.HasPhysicalTag = true;
            }
            cartMaintenance.Note = txtNotes.Text;

            if (rdoFinalTagYes.Checked)
            {
                cartMaintenance.IsFinalCart = true;
            }
            else
            {
                cartMaintenance.IsFinalCart = false;
            }
        }

        /// <summary>
        /// Insert record into Cart Maintenance using EDM
        /// </summary>
        private bool InsertCartMaintenance()
        {            
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CartMaintenanceInsert_Result> objResult = 
                objCon.objTenderCareSystemContainer.CartMaintenanceInsert(
                cartMaintenance.MachineRedableCartID
                , cartMaintenance.HumanRedableCartID, cartMaintenance.Activity
                , cartMaintenance.CartLocation, cartMaintenance.HasPhysicalTag
                , cartMaintenance.Note, cartMaintenance.IsFinalCart, false);
            cartMaintenance.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForCreate(TransactionTypeEnum.CartMaintenance
                , VC.ToString(cartMaintenance.ID), ""
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty
                , string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
            Classes.Common.ShowMessage("Record inserted successfully");
                    
            return true;
        }

        /// <summary>
        /// Updates record in Cart Maintenance using EDM
        /// </summary>
        private bool UpdateCartMaintenance()
        {               
            ConnectionString objCon = new ConnectionString();
            ObjectResult<CartMaintenanceUpdate_Result> objResult = 
                objCon.objTenderCareSystemContainer.CartMaintenanceUpdate(
                cartMaintenance.MachineRedableCartID
                , cartMaintenance.HumanRedableCartID, cartMaintenance.Activity
                , 0, cartMaintenance.HasPhysicalTag
                , cartMaintenance.Note, cartMaintenance.IsFinalCart);
            cartMaintenance.ID = Convert.ToInt32(objResult.FirstOrDefault().ID);

            BL.EventLog.LogEntryForEdit(TransactionTypeEnum.CartMaintenance
                , VC.ToString(cartMaintenance.ID), "");
            Classes.Common.ShowMessage("Record updated successfully");

            return true;            
        }       

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// Function is used to perform insert operation for cart maintenance 
        /// It further calls ValidateForm() and CartMaintenanceInsert() form
        /// </summary>
        /// <returns></returns>
        private bool OnOkClick()
        {
            if (ValidateForm())
            {
                if (CartMaintenanceInsert())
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

        /// <summary>
        /// As soon as form loads set caption for the form       
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);
        }
        
        #endregion Form Load and Button Click Functions

        #region Form Events
                
        private void PerformCartMaintenanceForm_Load(object sender, EventArgs e)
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
                // If cart is physically tagged then allow inserting record
                // else ask user to continue with physical tag
                if (rdoPhysicalTagYes.Checked)
                {
                    if (OnOkClick())
                    {
                        if (rdoFinalTagYes.Checked || drResult == DialogResult.No)
                        {
                            this.Close();
                        }
                    }
                    else
                    {
                        drResult = System.Windows.Forms.DialogResult.Cancel;
                    }
                }
                else
                {
                    drResult = Classes.Common.ConfirmMessageYesNo(
                        "This cart is not physically tagged. " +
                        "Do you want to continue?");
                    if (drResult == System.Windows.Forms.DialogResult.Yes)
                    {
                        if (OnOkClick())
                        {
                            if (rdoFinalTagYes.Checked || drResult == DialogResult.No)
                            {
                                this.Close();
                            }
                        }
                        else
                        {
                            drResult = System.Windows.Forms.DialogResult.Cancel;
                        }
                    }                                      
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
                    // Get Cart data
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
                        txtMachineReadableCartID.Text = Cart.MachineRedableCartID;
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
                if (txtHumanReadableCartID.Text.Trim() != txtMachineReadableCartID.Text.Trim())
                {
                    // Get Cart data
                    List<Cart> objCart = new List<Cart>();
                    objCart = BL.Cart.CartSelect();

                    Entities.Cart Cart = objCart.Find(
                        delegate(Entities.Cart c)
                        {
                            return c.MachineRedableCartID == txtMachineReadableCartID.Text.Trim();
                        }
                        );

                    if (Cart != null)
                    {
                        txtHumanReadableCartID.Text = Convert.ToString(Cart.HumanRedableCartID);
                    }
                }
            }
            catch(Exception ex)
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

        private void CartMaintenanceForm_KeyDown(object sender, KeyEventArgs e)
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