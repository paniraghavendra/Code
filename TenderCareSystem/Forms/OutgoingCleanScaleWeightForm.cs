using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.Threading;
using TenderCareSystem.Classes;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// OutgoingCleanScaleWeightForm.cs - File name : This class file is the code behind file 
    /// for OutgoingCleanScaleWeightForm, which is used to enter/get scale wt from scale indicator
    /// is billed by weight in OC
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 07-Apr-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 07-Sept-2011
    /// Modified Reason : Worked on reading wt from scale indicator
    /// </history>

    public partial class OutgoingCleanScaleWeightForm : Form
    {
        #region Variables
        Byte CustomerStatus = 0;
        private decimal grossWeight;
        private decimal tareWeight;
        private string menuName = string.Empty;
        private int itemCount;
        private DialogResult drResult;
        private bool callOptionFlag;
        private static SerialPort objSerialPort;
        private int dgvItemListCounter = 0;
        private int prevNetWeight = 0;
        private decimal maxcartwt = 0;
        private decimal maxCustCartWt = 0;
        private bool isBagButtonClicked = false;
        #endregion Variables

        #region Delegate

        delegate void InfoMessageDel(String info);

        #endregion Delegate

        #region Public Properties

        public decimal GrossWeight
        {
            set
            {
                this.grossWeight = value;
            }
            get
            {
                return this.grossWeight;
            }
        }

        public decimal MaxCartwt
        {
            set
            {
                this.maxcartwt = value;
            }
            get
            {
                return this.maxcartwt;
            }
        }
        public decimal MaxCustCartwt
        {
            set
            {
                this.maxcartwt = value;
            }
            get
            {
                return this.maxcartwt;
            }
        }

        public decimal TareWeight
        {
            set
            {
                this.tareWeight = value;
            }
            get
            {
                return this.tareWeight;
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

        public int DgvItemListCounter
        {
            set
            {
                this.dgvItemListCounter = value;
            }
            get
            {
                return this.dgvItemListCounter;
            }
        }
        public int PrevNetWeight
        {
            set
            {
                this.prevNetWeight = value;
            }

            get
            {
                return this.prevNetWeight;
            
            }
        }
        public bool IsBagButtonClicked
        {
            set
            {
                this.isBagButtonClicked = value;
            }

            get
            {
                return this.isBagButtonClicked;
            }
        }
        #endregion Public Properties

        #region Constructors

        public OutgoingCleanScaleWeightForm()
        {
            InitializeComponent();
        }

        public  OutgoingCleanScaleWeightForm(string mnuNm, bool callFlag)
        {
            InitializeComponent();
            this.menuName = mnuNm;
            this.callOptionFlag = callFlag;
        }

        public OutgoingCleanScaleWeightForm(string mnuNm, int itmCount, bool callFlag)
        {
            InitializeComponent();
            this.menuName = mnuNm;
            this.itemCount = itmCount;
            this.callOptionFlag = callFlag;
        }

        public OutgoingCleanScaleWeightForm(string mnuNm, bool callFlag, decimal maxCartWt)
        {
            InitializeComponent();
            this.menuName = mnuNm;
            this.callOptionFlag = callFlag;
            this.MaxCustCartwt = maxCartWt;
        }
        #endregion Constructors

        #region Functions

        public void ResolveCodeSmellIssue()
        {
            if (this.CustomerStatus == 0 || this.maxCustCartWt >0) { }

        }

        /// <summary>
        /// Function does necessary validations for the form.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 07-Apr-2011
        /// Modified By : Ravi K        Date : 11th Jun 2013
        /// Mod Reason  : Removed the old Validations and implemented new Valdiations as per the 
        ///               Changes required by Richard.
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            
            bool validateFlag = true;
            //int MaxCartWt = BL.IncomingSoil.GetCustomerMaxCartWeightByCustomerId(Classes.VC.ToInt32(this.customerId));

            // Temporary condition. User will require to remove this in future.
            if (this.callOptionFlag)
            {
                if (!this.isBagButtonClicked)
                {
                    if ((string.IsNullOrEmpty(this.txtGrossWeight.Text)) ||
                        (Classes.VC.ToDecimal(this.txtGrossWeight.Text) == 0))
                    {
                        this.errorProvider.SetError(this.txtGrossWeight,
                            "Please enter valid gross weight.");
                        this.txtGrossWeight.Select();
                        validateFlag = false;
                    }

                    if (Classes.VC.ToDecimal(this.txtGrossWeight.Text) > MaxCartwt)
                    {
                        MessageBox.Show("Gross wt limit was exceeded, Please enter gross weight less than " + MaxCartwt + ".", "TCIS - Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.errorProvider.SetError(
                            this.txtGrossWeight, " Gross wt limit is exceeded, Please enter valid gross weight.");
                        //Classes.Common.ShowMessage("Gross weight can not be less than Previous Gross Weight.");
                        this.txtGrossWeight.Select();
                        validateFlag = false;
                    }

                }


                if (validateFlag)
                {

                    if (this.isBagButtonClicked)
                    {

                    }
                    else
                    {
                        if ((grossWeight != 0) &&
                            (grossWeight > Classes.VC.ToDecimal(this.txtGrossWeight.Text)))
                        {
                            this.errorProvider.SetError(
                                this.txtGrossWeight, "Please enter valid gross weight.");
                            //Classes.Common.ShowMessage("Gross weight can not be less than Previous Gross Weight.");
                            this.txtGrossWeight.Select();
                            //Changed th Validate Flag to True as the user must be allowed to 
                            //enter the gross weight less than the previous gross as per the discussion on 13th Sep 2013
                            //implemented on 16th Sep 2013 by Ravi K
                            //Written by Ravi K on 16th Sep 2013 to enable the user to enter 
                            //new Gross weight less than the existing Gross weight only in CP Screen.
                            if (!this.Text.Contains("Soil Receiving"))
                            {
                                validateFlag = true;
                            }
                            else
                            {
                                validateFlag = false;
                            }
                        }

                    }
                }
            }

            #region Commented
            //if (this.tareWeight > Classes.VC.ToDecimal(this.txtGrossWeight.Text))
            //{
            //    MessageBox.Show("Gross weight must be higher than tare weight.");
            //    this.txtGrossWeight.Select();
            //    validateFlag = false;
            //}

            //Below If condition was Written by Ravi K on 29th May 2013 to Validate the cart Weights to facilitate the 
            //Processing of Empty Carts with Gross weights +/- 10 Lbs

            //Commented By Ravi K on 05th Jun 2013 as Richard raised concern stating not to display this confirmation
            //if ((VC.ToDecimal(this.txtGrossWeight.Text) - this.TareWeight <= -10) 
            //    &&  (VC.ToDecimal(this.txtGrossWeight.Text) <= VC.ToDecimal(this.TareWeight) + 10)
            //{
            //    //VC.ToDecimal(this.txtGrossWeight.Text) = VC.ToDecimal(this.TareWeight) + 10;
            //    this.drResult = MessageBox.Show("Are you Sure to Process an Empty Cart?", "Cart Weights Validator",
            //        MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            //    if (drResult == DialogResult.No)
            //    {
            //        this.txtGrossWeight.Select();
            //        this.txtGrossWeight.Text = string.Empty;
            //        validateFlag = false;
            //    }
            //}


            //Commented By Ravi K on 05th Jun 2013 as Richard raised concern stating not to display this confirmation
            //if((VC.ToDecimal(this.txtGrossWeight.Text) <= this.TareWeight + 10))
            //{
            //    this.drResult = MessageBox.Show("Are you Sure to Process an Empty Cart?","Cart Weights Validator"
            //,MessageBoxButtons.YesNo,MessageBoxIcon.Information);

            //    if (drResult == DialogResult.No)
            //    {
            //        this.txtGrossWeight.Select();
            //        this.txtGrossWeight.Text = string.Empty;
            //        validateFlag = false;
            //    }
            //}
            #endregion Commented

            if ((VC.ToDecimal(this.txtGrossWeight.Text) < VC.ToDecimal(this.TareWeight) + 13) &&
                (!(VC.ToDecimal(this.txtGrossWeight.Text) == VC.ToDecimal(this.TareWeight))))
            {
                //Added the below if condition by Ravi K on 22nd Aug 2013 to avoid 
                //unnecessary confirmation message to the user when the itemlist counter in 
                //CP as CS-New screen is greater than 1
                if ((this.dgvItemListCounter > 0) && (this.dgvItemListCounter == 1))
                {

                    //Added by Umesh on 27/03/2023

                    if (this.isBagButtonClicked)
                    {
                        this.drResult = DialogResult.Yes;
                    }
                    else
                    {
                        //VC.ToDecimal(this.txtGrossWeight.Text) = VC.ToDecimal(this.TareWeight) + 10;
                        this.drResult = MessageBox.Show("Cart is Empty. Confirm?", "Cart Weights Validator",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    }


                    if (drResult == DialogResult.Yes)
                    {
                        this.txtGrossWeight.Select();
                        //this.txtGrossWeight.Text = string.Empty;
                        //validateFlag = true;
                        this.drResult = DialogResult.OK;
                    }
                    else
                    {
                        this.drResult = DialogResult.Cancel;
                    }
                }
                else if (this.Text.Contains("Soil Receiving"))
                {
                    //Added by Ravi K on 16th Sep 2013 as there was no confirmation when the cart gross weight
                    //is less than tare wt + 13 in SR Screen.
                    this.drResult = MessageBox.Show("Cart is Empty. Confirm?", "Cart Weights Validator",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (drResult == DialogResult.Yes)
                    {
                        this.txtGrossWeight.Select();
                        //this.txtGrossWeight.Text = string.Empty;
                        //validateFlag = true;
                        this.drResult = DialogResult.OK;
                    }
                    else
                    {
                        this.drResult = DialogResult.Cancel;
                    }
                }
            }

            if (((VC.ToDecimal(this.txtGrossWeight.Text) - VC.ToDecimal(this.TareWeight)) <= -10) && (drResult == DialogResult.OK))
            {
                MessageBox.Show("Gross Weight cannot be Less than the \nTare Weight beyond 10 Lbs, \n to Consider a Cart as Empty!!!");
                this.txtGrossWeight.Select();
                validateFlag = false;
            }

            //Added by Ravi k on 20th Sep 2013 to restrict the user from entering a gross weight less than the
            //gorss weight acquired for previous items.
            if (VC.ToInt32(this.txtGrossWeight.Text) < this.PrevNetWeight)
            {
                MessageBox.Show("Gross Weight cannot be Less than the Gross weight of Previous Items");
                this.txtGrossWeight.Select();
                validateFlag = false;
            }


            //Added by Umesh on 02/08/2022

            if (Classes.VC.ToDecimal(this.txtGrossWeight.Text) > this.MaxCustCartwt)
            {
                MessageBox.Show("Gross wt limit was exceeded, Please enter gross weight less than " + MaxCustCartwt + ".", "TCIS - Invalid Gross Weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //this.errorProvider.SetError(
                //    this.txtGrossWeight, " Gross wt limit is exceeded, Please enter valid gross weight.");
                //Classes.Common.ShowMessage("Gross weight can not be less than Previous Gross Weight.");
                this.txtGrossWeight.Select();
                validateFlag = false;
            }


            //Written By Ravi K on 16th Sep 2013
            if (!this.Text.Contains("Soil Receiving"))
            {
                if (validateFlag)
                {
                    this.drResult = DialogResult.OK;
                }
                else
                {
                    this.drResult = DialogResult.Cancel;
                }
            }
            return validateFlag;
        }

        /// <summary>
        /// Function does settings when form gets loaded.
        /// Created By  : Suvarna S.    Date : 07-Apr-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
        }

        #endregion Functions

        #region Read Weight

        /// <summary>
        /// Function will assign data obtained for cart weight to textbox using delegate pointer.
        /// Created By  : Suvarna S.    Date : 07-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <param name="info">Info received</param>
        public void InfoMessageCartWeight(String info)
        {
            if (this.txtGrossWeight.InvokeRequired)
            {
                InfoMessageDel method = new InfoMessageDel(InfoMessageCartWeight);
                this.txtGrossWeight.Invoke(method, new object[] { info });
            }

            this.txtGrossWeight.Text = info;
        }

        /// <summary>
        /// Funcation will open serial port, read weight and closes the port
        /// Created By  : Suvarna S.    Date : 07-Sept-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void ReadScaleWeight()
        {
            try
            {
                this.txtGrossWeight.Text = string.Empty;

                // Check if port is not null and not opened
                if (objSerialPort != null)
                {
                    if (objSerialPort.IsOpen)
                    {
                        objSerialPort.Close();
                    }
                }

                // Get port name
                string portName = BL.SystemSettings.SystemSettingsSelectValue(
                    VC.ToString(Enums.SystemSettingsEnum.ReadCartWeight), true);

                if (!string.IsNullOrEmpty(portName))
                {
                    // Open port
                    objSerialPort = new SerialPort(portName, 9600, Parity.None, 8);
                    objSerialPort.Open();

                    // Fire print of equipment
                    objSerialPort.Write("P");

                    // Read data
                    Thread.Sleep(50);

                    string readData = objSerialPort.ReadExisting();

                    if (!string.IsNullOrEmpty(readData))
                    {
                        // Trim data
                        string dataTrimed = readData.Substring(1, 8);

                        // Print data in textbox
                        this.InfoMessageCartWeight(dataTrimed);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {
                // Close port
                if (objSerialPort != null)
                {
                    objSerialPort.Close();
                }
            }
        }

        #endregion Read Weight

        #region Events

        private void OutgoingCleanScaleWeight_Load(object sender, EventArgs e)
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

        private void OutgoingCleanScaleWeight_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.btnCancel.PerformClick();
                }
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
                
                
                if (this.ValidateForm())
                {
                    this.grossWeight = Classes.VC.ToDecimal(this.txtGrossWeight.Text.Trim());
                    this.Close();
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
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtGrossWeight_KeyDown(object sender, KeyEventArgs e)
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

        private void txtGrossWeight_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.errorProvider.SetError(this.txtGrossWeight, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void OutgoingCleanScaleWeightForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (this.drResult != DialogResult.OK)
                {
                    this.drResult = DialogResult.Cancel;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnGrossWeight_Click(object sender, EventArgs e)
        {
            try
            {
                this.ReadScaleWeight();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtGrossWeight_Leave(object sender, EventArgs e)
        {
            try
            {
                this.btnOK.Select();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}