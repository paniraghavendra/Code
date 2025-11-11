using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace CustomControls
{ 
    /// <summary>
    /// Custome decimal text box control with default value. Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date :
    /// Modified By :            Date :
    /// </summary>

    public partial class CustomDecimalTextBox : TextBox
    {
        public CustomDecimalTextBox()
        {
            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;

            if (this.Text == "" || this.Text == "0")
            {
                this.Text = "0.00";
            }
        }

        public CustomDecimalTextBox(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;

            if (this.Text == "" || this.Text == "0")
            {
                this.Text = "0.00";
            }
        }

        private void CustomDecimalTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            string temp = sender.ToString();
            string[] temp1 = temp.Split('.');

            if (this.SelectionLength > 0)
            {
                //if (e.KeyChar > 31 && (e.KeyChar > '0' || e.KeyChar < '9'))               
                if(e.KeyChar >= '0' && e.KeyChar <= '9')
                {                    
                    Text = Convert.ToString(e.KeyChar);
                    SendKeys.Send("{RIGHT}");
                }
            }

            if (e.KeyChar != 8)
            {
                if (e.KeyChar > 31 && (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    if (e.KeyChar == 46)
                    {
                        if (this.SelectedText.Length > 0)
                        {
                            e.Handled = false;
                        }
                        else
                        {
                            if (temp1.Length > 2)
                            {
                                e.Handled = true;
                            }
                            else
                            {
                                e.Handled = false;
                            }
                        }
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
                else
                {
                    if (temp1.Length > 2)
                    {
                        if (temp1[2].Length < 2)
                        {
                            e.Handled = false;
                        }
                        else
                        {
                            e.Handled = true;
                        }
                    }
                }
            }
        }

        private void CustomDecimalTextBox_Leave(object sender, EventArgs e)
        {
            if (this.Text.Contains('.'))
            {
                string temp = sender.ToString();
                string[] temp1 = temp.Split('.', ',', ':');

                if (temp1[4].Trim().Length == 0)
                {
                    this.Text = this.Text + "00";
                }
                else if (temp1[4].Trim().Length == 1)
                {
                    this.Text = this.Text + "0";
                }
                else
                {
                    this.Text = temp1[3].Trim() + "." + temp1[4].Substring(0, 2);                    
                }

                if (temp1[3].Trim().Length == 0)
                {
                    this.Text = "0" + this.Text;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(this.Text.Trim()))
                {
                    this.Text = this.Text + ".00";
                }
                else 
                {
                    this.Text = "0.00";
                }
            }            
        }        
    }
}