using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
using System.Text.RegularExpressions;

namespace TenderCareSystem.Forms
{
    public partial class ValidCartID : BaseForm
    {
        private List<Cart> objCart;
        public int CartID = 0;
        private string strBarCode = string.Empty;

        private bool ValidateCartID()
        {
            bool isValid = true;

            try
            {
                if (this.txtCartID.Text.Trim().Length == 4)
                {
                    Regex scanCode = new Regex(@"^[0-9]{4}$");
                    if (!scanCode.IsMatch(this.txtCartID.Text))
                    {
                        this.txtCartID.Focus();
                        isValid = false;
                    }
                    else
                    {
                        isValid = true;
                    }
                }
                else
                {
                    this.txtCartID.Focus();
                    isValid = false;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "TCIS", MessageBoxButtons.OK);
            }

            return isValid;
        }

        public ValidCartID(string Barcode)
        {
            InitializeComponent();
            this.strBarCode = Barcode;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                OnAssignClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCartID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    OnAssignClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtCartID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                e.Handled = true;
        }

        private void OnAssignClick()
        {
            if (ValidateCartID())
            {
                this.objCart = BL.Cart.CartSelect();

                Entities.Cart Cart = this.objCart.Find(
                       delegate(Entities.Cart c)
                       {
                           return c.HumanRedableCartID == int.Parse(this.txtCartID.Text.Trim());
                       }
                       );

                if (Cart == null)
                {
                    MessageBox.Show("Cart does not exist", "TCIS", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    this.txtCartID.Text = string.Empty;
                    this.txtCartID.Focus();
                }
                else
                {
                    if (strBarCode.Length == 5 && Cart.AssetTag != "0")
                    {
                        MessageBox.Show("This cart already has a barcode assigned", "TCIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (DialogResult.Yes == (MessageBox.Show("Unknown barcode. Assign to a cart?", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                        {
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.Focus();
                        }
                        else
                        {
                            this.Close();
                        }
                    }
                    else if (strBarCode.Length == 12 && !string.IsNullOrEmpty(Cart.LinenMaster))
                    {
                        MessageBox.Show("This cart already has a Linen Master assigned", "TCIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (DialogResult.Yes == (MessageBox.Show("Unknown barcode. Assign to a cart?", "TCIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
                        {
                            this.txtCartID.Text = string.Empty;
                            this.txtCartID.Focus();
                        }
                        else
                        {
                            this.Close();
                        }
                    }
                    else
                    {
                        this.CartID = int.Parse(this.txtCartID.Text.Trim());
                        this.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Enter a Valid Cart ID to Proceed", "TCIS", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                this.txtCartID.Text = string.Empty;
                this.txtCartID.Focus();

            }
        }
    }
}
