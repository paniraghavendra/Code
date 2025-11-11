using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Text.RegularExpressions;

namespace CustomControls
{
    /// <summary>
    /// Custom decimal text box control for four digits as decimal with default value.
    /// Used it on UI everywhere. Making changes in future will become easy.
    /// The change can be made at one place and will be reflected everywhere.
    /// Created By  : Suvarna    Date : 09-Mar-2011
    /// Modified By :            Date :
    /// </summary>
    
    public partial class CustomDecimalTextBoxWithFourDecimals : TextBox
    {
        private int decimalBefore;
        private int decimalAfter;
        public int DecimalBefore
        {
            set
            {
                this.decimalBefore = value;
            }
            get
            {
                return this.decimalBefore;
            }
        }

        public int DecimalAfter
        {
            set
            {
                this.decimalAfter = value;
            }
            get
            {
                return this.decimalAfter;
            }
        }

        public CustomDecimalTextBoxWithFourDecimals()
        {
            InitializeComponent();

            if (this.Text == "" || this.Text == "0")
            {                
                //this.Text = string.Format("{0:N4}", this.Text);
                if (this.decimalAfter == 4)
                {
                    this.Text = string.Format("{0:N4}", this.Text);
                }
                else if (this.decimalAfter == 3)
                {
                    this.Text = string.Format("{0:N3}", this.Text);
                }
                else if (this.decimalAfter == 2)
                {
                    this.Text = string.Format("{0:N2}", this.Text);
                }
                else if (this.decimalAfter == 1)
                {
                    this.Text = string.Format("{0:N1}", this.Text);
                }
                else if (this.decimalAfter == 0)
                {
                    this.Text = string.Format("{0:N0}", this.Text);
                }
            }

            this.TextAlign = HorizontalAlignment.Right;
        }

        public CustomDecimalTextBoxWithFourDecimals(IContainer container)
        {
            container.Add(this);

            InitializeComponent();

            this.TextAlign = HorizontalAlignment.Right;

            if (this.Text == "" || this.Text == "0")
            {
                if (this.decimalAfter == 4)
                {
                    this.Text = string.Format("{0:N4}", this.Text);
                }
                else  if (this.decimalAfter == 3)
                {
                    this.Text = string.Format("{0:N3}", this.Text);
                }
                else if (this.decimalAfter == 2)
                {
                    this.Text = string.Format("{0:N2}", this.Text);
                }
                else if (this.decimalAfter == 1)
                {
                    this.Text = string.Format("{0:N1}", this.Text);
                }
                else if (this.decimalAfter == 0)
                {
                    this.Text = string.Format("{0:N0}", this.Text);
                }
            }
        }

        private void CustomDecimalTextBoxWithFourDecimals_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {                
                e.Handled = true;
            }
        }

        private void CustomDecimalTextBoxWithFourDecimals_Leave(object sender, EventArgs e)
        {
            if (this.Text.Contains('.'))
            {
                string temp = sender.ToString();
                string[] temp1 = temp.Split('.', ',', ':');

                if (this.decimalAfter == 4)
                {
                    if (temp1[4].Trim().Length == 0)
                    {
                        this.Text = this.Text + "0000";
                    }
                    else if (temp1[4].Trim().Length == 1)
                    {
                        this.Text = this.Text + "000";
                    }
                    else if (temp1[4].Trim().Length == 2)
                    {
                        this.Text = this.Text + "00";
                    }
                    else if (temp1[4].Trim().Length == 3)
                    {
                        this.Text = this.Text + "0";
                    }
                    else
                    {
                        this.Text = temp1[3].Trim() + "." + temp1[4].Substring(0, 4);
                    }

                    if (temp1[3].Trim().Length == 0)
                    {
                        this.Text = "0" + this.Text;
                    }
                }
                else if (this.decimalAfter == 3)
                {
                    if (temp1[4].Trim().Length == 0)
                    {
                        this.Text = this.Text + "000";
                    }
                    else if (temp1[4].Trim().Length == 1)
                    {
                        this.Text = this.Text + "00";
                    }
                    else if (temp1[4].Trim().Length == 2)
                    {
                        this.Text = this.Text + "0";
                    }
                    else
                    {
                        this.Text = temp1[3].Trim() + "." + temp1[4].Substring(0, 3);
                    }

                    if (temp1[3].Trim().Length == 0)
                    {
                        this.Text = "0" + this.Text;
                    }
                }
                else if (this.decimalAfter == 2)
                {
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
                else if (this.decimalAfter == 1)
                {
                    if (temp1[4].Trim().Length == 0)
                    {
                        this.Text = this.Text + "0";
                    }
                    else
                    {
                        this.Text = temp1[3].Trim() + "." + temp1[4].Substring(0, 1);
                    }

                    if (temp1[3].Trim().Length == 0)
                    {
                        this.Text = "0" + this.Text;
                    }
                }
                else if (this.decimalAfter == 0)
                {
                    this.Text = temp1[3].Trim() + "." + temp1[4].Substring(0, 0);

                    if (temp1[3].Trim().Length == 0)
                    {
                        this.Text = "0" + this.Text;
                    }
                    else
                    {
                        this.Text = this.Text.TrimEnd('.');
                    }
                }
            }
            else
            {
                if (this.decimalAfter == 4)
                {
                    if (!string.IsNullOrEmpty(this.Text.Trim()))
                    {
                        this.Text = this.Text + ".0000";
                    }
                    else
                    {
                        this.Text = "0.0000";
                    }
                }
                else if (this.decimalAfter == 3)
                {
                    if (!string.IsNullOrEmpty(this.Text.Trim()))
                    {
                        this.Text = this.Text + ".000";
                    }
                    else
                    {
                        this.Text = "0.000";
                    }
                }
                else if (this.decimalAfter == 2)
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
                else if (this.decimalAfter == 1)
                {
                    if (!string.IsNullOrEmpty(this.Text.Trim()))
                    {
                        this.Text = this.Text + ".0";
                    }
                    else
                    {
                        this.Text = "0.0";
                    }
                }
                //else if (this.decimalAfter == 0)
                //{
                //    this.Text = "0";
                //}
            }
        }
        private bool nonNumberEntered = false;

        /// <summary>
        /// Function checks whether the string parameter is valid number
        /// Created By  : Suvarna S.    Date :  19-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="number">String to be validated for number</param>
        /// <returns>bool</returns>
        public bool IsNumber(string number, KeyEventArgs e)
        {
            // Initialize the flag to false.
            nonNumberEntered = false;

            // Determine whether the keystroke is a number from the top of the keyboard.
            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                // Determine whether the keystroke is a number from the keypad.
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                {
                    // Determine whether the keystroke is a backspace.
                    if (e.KeyCode != Keys.Back)
                    {
                        // A non-numerical keystroke was pressed.
                        // Set the flag to true and evaluate in KeyPress event.
                        nonNumberEntered = true;
                    }
                }
            }
            //If shift key was pressed, it's not a number.
            if (Control.ModifierKeys == Keys.Shift)
            {
                nonNumberEntered = true;
            }

            return nonNumberEntered;
        }

        private void CustomDecimalTextBoxWithFourDecimals_KeyDown(object sender, KeyEventArgs e)
        {
            if (IsNumber(this.Text, e))
            {
                if (this.Text != string.Empty)
                {
                    // 48 = 0
                    // 49 = 1 - 57 = 9
                    // 190 = .
                    // Initialize the flag to false.
                    nonNumberEntered = false;
                    // Determine whether the keystroke is a number from the top of the keyboard.
                    //if ((e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9) || (e.KeyValue < 47 || e.KeyValue > 60))
                    {
                        // Determine whether the keystroke is a number from the keypad.
                        string[] stringSplit = this.Text.Split('.');
                        //this.Text = this.Text.Replace(this.SelectedText, "");

                        string selectedText = this.SelectedText;




                        //this.Text = this.Text.Replace(selectedText, "");

                        if (e.KeyCode != Keys.Back)
                        {
                            if (stringSplit.Length == 2)
                            {
                                if ((stringSplit[0].Length == this.decimalBefore)
                                    && (stringSplit[1].Length == this.decimalAfter)
                                    && (this.SelectionLength == 0))
                                {
                                    nonNumberEntered = true;
                                }
                            }
                            else if (stringSplit.Length == 1)
                            {
                                if (((stringSplit[0].Length) == this.decimalBefore)
                                    && (e.KeyCode != Keys.Decimal)
                                    && (e.KeyValue != 190))
                                //&& this.Text.Contains('.'))
                                {
                                    nonNumberEntered = true;
                                }
                            }
                        }

                        if (this.SelectedText.Length > 0)
                        {
                            char[] selText = selectedText.ToCharArray();
                            //this.Text = this.Text.Trim(selText);
                            if (this.Text == this.SelectedText)
                            {
                                this.Text = this.Text.Replace(selectedText, "");
                            }
                            else
                            {
                                //char myChar = Convert.ToChar(e.KeyCode);

                                //int myKeyCode = Convert.ToInt32(myChar);

                                //this.Text = this.Text.Replace(selectedText, Convert.ToChar(e.KeyCode).ToString());
                            }
                        }

                        if (this.Text.Contains('.'))
                        {
                            string tempStr = this.SelectedText;
                            if (this.Text.Length < 6)
                            {
                                nonNumberEntered = false;
                            }
                        }
                        if (this.Text.Length < 6)
                        {
                            //nonNumberEntered = true;
                        }

                        if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                        {
                            // Determine whether the keystroke is a backspace.
                            if (e.KeyCode != Keys.Back)
                            {
                                if (e.KeyValue < 47 || e.KeyValue > 60)
                                {
                                    if ((e.KeyCode != Keys.Decimal) && (e.KeyValue != 190))
                                    {
                                        // A non-numerical keystroke was pressed.
                                        // Set the flag to true and evaluate in KeyPress event.
                                        nonNumberEntered = true;
                                    }
                                    else
                                    {
                                        if (this.Text.Contains('.'))
                                        {
                                            nonNumberEntered = true;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    //string temp = sender.ToString();
                    //string[] temp1 = temp.Split('.', ',', ':');
                    //string selectedText = this.SelectedText;


                    //if (temp1.Length > 4)
                    //{
                    //    if (temp1[4].ToString().Trim().Length >= 4)
                    //    {
                    //        e.Handled = true;
                    //    }
                    //}
                }
            }
            else
            {
                nonNumberEntered = false;

                //bool isNumber = IsNumber(Convert.ToString(this.Text));
                //if (!isNumber)
                //{
                //    nonNumberEntered = true;
                //}
                //else
                //{
                //    nonNumberEntered = false;
                //}
            }
        }

        /// <summary>
        /// Function converts buffer data from binary to text.
        /// Created By  : Suvarna S.    Date : 08-September-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        /// <param name="text">text to convert</param>
        /// <returns>string</returns>
        private string BinaryToText(string text)
        {
            // The encoding.
            ASCIIEncoding ascii = new ASCIIEncoding();

            // A Unicode string with two characters outside the ASCII code range.
            String unicodeString = text;

            //// Save positions of the special characters for later reference.
            //int indexOfPi = unicodeString.IndexOf('\u03a0');
            //int indexOfSigma = unicodeString.IndexOf('\u03a3');

            // Encode string.
            Byte[] encodedBytes = ascii.GetBytes(unicodeString);

            String decodedString = ascii.GetString(encodedBytes);

            return decodedString;
        }

        //private void CustomDecimalTextBoxWithFourDecimals_KeyUp(object sender, KeyEventArgs e)
        //{
        //    //string temp = sender.ToString();
        //    //string[] temp1 = temp.Split('.', ',', ':');
        //    //string selectedText = this.SelectedText;


        //    //if (temp1.Length > 4)
        //    //{
        //    //    if (temp1[4].ToString().Trim().Length >= 4)
        //    //    {
                   
        //    //    }
        //    //}
        //}

        //private void CustomDecimalTextBoxWithFourDecimals_Validating(object sender, CancelEventArgs e)
        //{
        //    string Text = ((TextBox)sender).Text;
        //    string[] Parts = Text.Split(new char[] { '.' });
        //    decimal Dummy;
        //    e.Cancel = !decimal.TryParse(Text, out Dummy) ||
        //        ((Parts.Length == 2) && (Parts[1].Length != 3));

        //}        
    }
}