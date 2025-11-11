using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateDailyReadingUtilityItemForm.cs - File name : This class file is the code behind file 
    /// for UpdateDailyReadingUtilityItemForm, 
    /// which is used to update daily consumption/reading of utility items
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

    public partial class UpdateDailyReadingForm : BaseForm
    {
        #region Private variables

        private DialogResult drResult;
        private UtilityItemDailyReading utilityItemDailyReading;
        //private List<Entities.UtilityItem> objUtilityItem;
        private string menuName;
        private int callingOption = 0;
        private int id = 0;
        private Enums.OperationEnum operation;
        private string utilityName = string.Empty;
        private string uom = string.Empty;
        private int utilityID = 0;
        private Entities.UtilityItemDailyReading UtilityItemDailyReading;

        #endregion Private variables

        #region Public properties

        public int ID
        {
            set
            {
                this.id = value;
            }
            get
            {
                return this.id;
            }
        }

        public int UtilityID
        {
            set
            {
                this.utilityID = value;
            }
            get
            {
                return this.utilityID;
            }
        }

        public string UtilityName
        {
            set
            {
                this.utilityName = value;
            }
            get
            {
                return this.utilityName;
            }
        }

        public string UOM
        {
            set
            {
                this.uom = value;
            }
            get
            {
                return this.uom;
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

        #endregion Public properties

        #region Constructors

        public UpdateDailyReadingForm()
        {
            InitializeComponent();
        }

        public UpdateDailyReadingForm(string menu, int callOption, Enums.OperationEnum mode)
        {
            InitializeComponent();
            this.menuName = menu;
            this.callingOption = callOption;
            this.operation = mode;
        }
        
        #endregion Constructors

        #region Functions
        
        /// <summary>
        /// Function validates form for input.
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;
            errorProvider.Clear();

            if (string.IsNullOrEmpty(txtReading.Text.Trim()))
            {
                errorProvider.SetError(txtReading, "Please enter reading");
                errorProvider.SetIconPadding(this.txtReading, 23);
                txtReading.Focus();
                validateFlag = false;
            }

            if (this.callingOption == 1)
            {
                if (cboTimeMins.Text.Trim() == string.Empty)
                {
                    errorProvider.SetError(cboTimeMins, "Please select mins");
                    cboTimeMins.Focus();
                    validateFlag = false;
                }

                if (cboTimeHrs.Text.Trim() == string.Empty)
                {
                    errorProvider.SetError(cboTimeHrs, "Please select hrs");
                    cboTimeHrs.Focus();
                    validateFlag = false;
                }
            }

            return validateFlag;
        }        

        /// <summary>
        /// Function checks for whether the utility item exists 
        /// </summary>
        /// <returns>bool</returns>
        private bool CheckItemExists(DateTime date)
        {
            bool IsExists = false;
            List<UtilityItemDailyReading> objUtilityItemDailyReading = new List<UtilityItemDailyReading>();
            objUtilityItemDailyReading = BL.UtilityItemDailyReading.UtilityItemDailyReadingSelect();

            if (date != null)
            {
                UtilityItemDailyReading = objUtilityItemDailyReading.Find(
                delegate(Entities.UtilityItemDailyReading c)
                {
                    return ((c.UtilityItemID == Convert.ToInt32(this.id))
                        && (c.Datetime == date));
                }
                );

                if (UtilityItemDailyReading != null)
                {
                    IsExists = true;
                }
                else
                {
                    IsExists = false;
                }
            }

            return IsExists;
        }

        /// <summary>
        /// Function inserts data to database through EDM
        /// Check for duplicate values
        /// </summary>
        private bool DailyReadingUtitlityItemInsertUpdate()
        {
            bool insertUpdateFlag = false;

            utilityItemDailyReading = new Entities.UtilityItemDailyReading();
            utilityItemDailyReading.ID = Convert.ToInt32(this.id);

            if (this.callingOption == 1)
            {
                utilityItemDailyReading.Hrs = Convert.ToString(this.cboTimeHrs.Text.Trim());
                utilityItemDailyReading.Mins = Convert.ToString(this.cboTimeMins.Text.Trim());
            }
            else
            {
                utilityItemDailyReading.Hrs = "00";
                utilityItemDailyReading.Mins = "00";
            }

            utilityItemDailyReading.AmPm = string.Empty;
            utilityItemDailyReading.UtilityItemID = this.utilityID;
            utilityItemDailyReading.Reading = Convert.ToDecimal(this.txtReading.Text.Trim());

            if (this.rdoUsage.Checked)
            {
                utilityItemDailyReading.UsageOrAdjustment = false;
            }
            else
            {
                utilityItemDailyReading.UsageOrAdjustment = true;
            }

            DateTime date = Convert.ToDateTime(dtpDate.Value.ToShortDateString());
            string[] dateArray = Convert.ToString(date).Split(' ');

            if (this.callingOption == 1)
            {
                utilityItemDailyReading.Datetime = Convert.ToDateTime(dateArray[0] +
                    " " + cboTimeHrs.Text + ":" + cboTimeMins.Text + ":00 ");
            }
            else
            {
                utilityItemDailyReading.Datetime = Convert.ToDateTime(dateArray[0] +
                   " 00:00:00 ");
            }

            if(this.operation == OperationEnum.Create)
            {
                utilityItemDailyReading.Reading = Convert.ToDecimal(txtReading.Text.Trim());
                ObjectResult<UtilityItemDailyReadingInsert_Result> objResult;
                ConnectionString objCon = new ConnectionString();
                objResult = objCon.objTenderCareSystemContainer.UtilityItemDailyReadingInsert
                    (utilityItemDailyReading.UtilityItemID, utilityItemDailyReading.Datetime
                    , utilityItemDailyReading.Reading
                    , utilityItemDailyReading.Hrs
                    , utilityItemDailyReading.Mins
                    , utilityItemDailyReading.AmPm
                    , utilityItemDailyReading.UsageOrAdjustment
                    , TenderCareInformationSystemForm.UserID, DateTime.Now);
                this.id = VC.ToInt32(objResult.FirstOrDefault().ID);
                
                txtReading.Text = string.Empty;
                insertUpdateFlag = true;
            }
            else
            {
                utilityItemDailyReading.Reading = Convert.ToDecimal(txtReading.Text.Trim());
                ObjectResult<UtilityItemDailyReadingUpdate_Result> objResult;
                ConnectionString objCon = new ConnectionString();
                objResult = objCon.objTenderCareSystemContainer.UtilityItemDailyReadingUpdate
                    (utilityItemDailyReading.ID
                    , utilityItemDailyReading.Datetime
                    , utilityItemDailyReading.Reading
                    , utilityItemDailyReading.Hrs
                    , utilityItemDailyReading.Mins
                    , utilityItemDailyReading.AmPm
                    , utilityItemDailyReading.UsageOrAdjustment
                    , TenderCareInformationSystemForm.UserID, DateTime.Now);
                       
                txtReading.Text = string.Empty;
                insertUpdateFlag = true;
            }

            return insertUpdateFlag;
        }

        /// <summary>
        /// Function performs insert
        /// It calls ValidateForm(). if Input is valid, 
        /// It will check for necessary duplicate values and ask for user confirmation
        /// If user confirms input then appropriate operation takes place.
        /// Function returns true if operation is performed 
        /// else returns false;
        /// </summary>
        /// <returns></returns>
        private bool PerformInsert()
        {
            if (ValidateForm())
            {
                if (DailyReadingUtitlityItemInsertUpdate())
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
        /// Function returns date and time as consolidated single date
        /// </summary>
        /// <returns></returns>
        private DateTime GetDateTime()
        {
            DateTime date = Convert.ToDateTime(dtpDate.Value.ToShortDateString());
            string[] dateArray = Convert.ToString(date).Split(' ');
            DateTime dateReturn = new DateTime();

            if (cboTimeHrs.Text.Trim() == string.Empty)
            {
                dateReturn = Convert.ToDateTime(dateArray[0] +
                    " 00:00:00 AM");
            }
            else if (cboTimeMins.Text.Trim() == string.Empty)
            {
                dateReturn = Convert.ToDateTime(dateArray[0] +
                    " " + cboTimeHrs.Text + ":00:00 ");
            }
            else
            {
                dateReturn = Convert.ToDateTime(dateArray[0] +
                    " " + cboTimeHrs.Text + ":" + cboTimeMins.Text + ":00 ");
            }
            //else if (cboTimeMins.Text.Trim() == string.Empty)
            //{
            //    dateReturn = Convert.ToDateTime(dateArray[0] +
            //        " " + cboTimeHrs.Text + ":00:00 " + cboTimeAmPm.Text);
            //}
            //else
            //{
            //    dateReturn = Convert.ToDateTime(dateArray[0] +
            //        " " + cboTimeHrs.Text + ":" + cboTimeMins.Text + ":00 " + cboTimeAmPm.Text);
            //}

            return dateReturn;
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        private void FillControls()
        {
            DataTable dtDailyReading = BL.UtilityItemDailyReading.UtilityItemDailyReadingSelectSingleID(this.id);

            if ((dtDailyReading != null) && (dtDailyReading.Rows.Count > 0))
            {
                this.dtpDate.Value = Convert.ToDateTime(dtDailyReading.Rows[0]["DateTime"]);
                string hours = Convert.ToString(dtDailyReading.Rows[0]["Hrs"]);
                this.cboTimeHrs.Text = hours;

                string minutes = Convert.ToString(dtDailyReading.Rows[0]["Mins"]);
                this.cboTimeMins.Text = minutes;
                
                this.txtReading.Text = Convert.ToString(Classes.VC.ToInt32(
                    Math.Round(Convert.ToDecimal(dtDailyReading.Rows[0]["Reading"]))));
                this.lblUnitOfMeasure.Text = Convert.ToString(dtDailyReading.Rows[0]["UnitOfMeasurement"]);

                bool isUsage = Convert.ToBoolean(dtDailyReading.Rows[0]["UsageOrAdjustment"]);

                if (!isUsage)
                {
                    this.rdoUsage.Checked = true;
                }
                else
                {
                    this.rdoAdjustment.Checked = true;
                }
            }
        }

        private void OnFormLoad(object sender, EventArgs e)
        {
            this.Text = this.menuName + "\\" + this.Text;

            if (this.callingOption != 0)
            {
                this.grpUsageOrAdjustment.Visible = false;
            }
            else
            {
                this.lblTime.Visible = false;
                this.cboTimeHrs.Visible = false;
                this.cboTimeMins.Visible = false;
            }

            this.lblUtilityName.Text = this.utilityName;
            this.lblUnitOfMeasure.Text = this.uom;

            if (this.operation == OperationEnum.Edit)
            {
                this.FillControls();
            }
            else if (this.operation == OperationEnum.Create)
            {
                List<Entities.UtilityItemDailyReading> objUtilityItemDailyReading = 
                    new List<Entities.UtilityItemDailyReading>();
                objUtilityItemDailyReading = 
                    BL.UtilityItemDailyReading.UtilityItemDailyReadingSelectTopOneForRecentDate(
                    this.utilityID);

                if((objUtilityItemDailyReading != null) && (objUtilityItemDailyReading.Count > 0))
                {
                    this.dtpDate.Value = Convert.ToDateTime(objUtilityItemDailyReading[0].Datetime);
                }

                string hrs = Convert.ToString(DateTime.Now.ToShortTimeString()).Substring(0,2);
                //MessageBox.Show("" + DateTime.Now);

                int hr = DateTime.Now.Hour;

                this.cboTimeHrs.Text = Convert.ToString(hr);

                //hrs = "3";

                //if (Convert.ToInt32(hrs) > 12)
                //{
                //    int hr = Convert.ToInt32(hrs) - 12;

                //    if (hr < 10)
                //    {
                //        this.cboTimeHrs.Text = "0" + Convert.ToString(Convert.ToInt32(hrs) - 12);
                //    }
                //    else
                //    {
                //        this.cboTimeHrs.Text = Convert.ToString(Convert.ToInt32(hrs) - 12);
                //    }
                //}
                //else
                //{
                //    int hr = Convert.ToInt32(hrs) - 12;

                //    if (hr < 10)
                //    {
                //        this.cboTimeHrs.Text = "0" + hrs;
                //    }
                //    else
                //    {
                //        this.cboTimeHrs.Text = hrs;
                //    }
                //}

                string mins = Convert.ToString(DateTime.Now.Minute);
                
                if((Convert.ToInt32(mins) > 0) && (Convert.ToInt32(mins) <= 15))
                {
                    mins = "00";
                }
                else if((Convert.ToInt32(mins) > 15) && (Convert.ToInt32(mins) <= 30))
                {
                    mins = "15";
                }
                else if((Convert.ToInt32(mins) > 30) && (Convert.ToInt32(mins) <= 45))
                {
                    mins = "30";
                }
                else
                {
                    mins = "45";
                }

                this.cboTimeMins.Text = mins;

                //int longHrs = DateTime.Now.Hour;
                //if (longHrs > 12)
                //{
                //    this.cboTimeAmPm.Text = "PM";
                //}
                //else
                //{
                //    this.cboTimeAmPm.Text = "AM";
                //}
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void UpdateDailyReadingUtilityItemForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad(sender, e);                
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
                if (PerformInsert())
                {
                    drResult = DialogResult.OK;
                    this.Close();
                }
                else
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
                this.drResult = DialogResult.Cancel;
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void UpdateDailyReadingUtilityItemForm_KeyDown(object sender, KeyEventArgs e)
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
                Classes.Common.DisplayError(ex);
            }
        } 
        
        private void cboTimeHrs_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboTimeHrs, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboTimeMins_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(cboTimeMins, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboTimeAmPm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //errorProvider.SetError(cboTimeAmPm, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtReading_TextChanged(object sender, EventArgs e)
        {
            try
            {
                errorProvider.SetError(txtReading, string.Empty);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtReading_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                string keyValue = VC.ToString(sender);
                string[] keyValueArray = keyValue.Split('.');

                if ((e.KeyChar > 31) && (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    if (e.KeyChar == 46)
                    {
                        if (keyValueArray.Length > 2)
                        {
                            e.Handled = true;
                        }
                        else
                        {
                            e.Handled = false;
                        }
                    }
                    else
                    {
                        e.Handled = true;
                    }
                }
                else
                {
                    if (keyValueArray.Length > 2)
                    {
                        if (keyValueArray[2].Length < 2)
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
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       

        private void txtReading_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtReading.Text.Contains('.'))
                {
                    string keyValue = VC.ToString(txtReading.Text);
                    string[] keyValueArray = keyValue.Split('.');

                    if (keyValueArray[1].Trim().Length == 0)
                    {
                        txtReading.Text = txtReading.Text + "00";
                    }
                    else if (keyValueArray[1].Trim().Length == 1)
                    {
                        txtReading.Text = txtReading.Text + "0";
                    }
                    else
                    {
                        txtReading.Text = keyValueArray[0].Trim() + "." + keyValueArray[1].Substring(0, 2);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtReading.Text.Trim()))
                    {
                        txtReading.Text = txtReading.Text + ".00";
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtReading_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Form Events
    }
}