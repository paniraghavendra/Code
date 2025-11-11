using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateDailyReadingSelectForm.cs - File name : This class file is the code behind file 
    /// for UpdateDailyReadingSelectForm, 
    /// which is used to select utility item to view its reading history
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 11-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class UpdateDailyReadingSelectForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private int callingOption = 0;

        #endregion Private variables

        #region Constructors

        public UpdateDailyReadingSelectForm()
        {
            InitializeComponent();
        }

        public UpdateDailyReadingSelectForm(string menuName, int callingOption)
        {
            InitializeComponent();
            this.caption = menuName;
            this.callingOption = callingOption;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function sets caption and fills dropdown when form loads.
        /// Created By  : Suvarna S.    Date : 09-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFromLoad()
        {
            if (this.callingOption == 0)
            {
                this.Text = Classes.Common.FormCaption(this.caption + "\\" + "Select Supply");
                this.lblUtilityItem.Text = "Supply Item :";
            }
            else
            {
                this.Text = Classes.Common.FormCaption(this.caption + "\\" + "Select Utility");
                this.lblUtilityItem.Text = "Utility Item :";
            }

            BL.UtilityItem.FillUtilityItemsCombo(this.cboUtilityItem, true, SelectAllEnum.Select
                , this.callingOption);
        }

        /// <summary>
        /// Function will validate options selected.
        /// Created By  : Suvarna S.    Date : 20-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool ValidateForm()
        {
            bool validateFlag = true;

            if (this.cboUtilityItem.Text == "<" + Convert.ToString(Enums.SelectAllEnum.Select) + ">")
            {
                validateFlag = false;

                if (this.callingOption == 0)
                {
                    MessageBox.Show("Please select supply item");
                }
                else
                {
                    MessageBox.Show("Please select utility item");
                }

                this.cboUtilityItem.Select();
            }

            return validateFlag;
        }

        #endregion Functions

        #region Form Events

        private void UpdateDailyReadingSelectForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFromLoad();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.ValidateForm())
                {
                    int utilityID = Convert.ToInt32(this.cboUtilityItem.SelectedValue);

                    UpdateDailyReadingListForm objUpdateDailyReadingUtilityItemForm =
                        new UpdateDailyReadingListForm(this.Text, this.callingOption);
                    objUpdateDailyReadingUtilityItemForm.UtilityID = utilityID;
                    objUpdateDailyReadingUtilityItemForm.UtilityName = this.cboUtilityItem.Text.Trim();
                    objUpdateDailyReadingUtilityItemForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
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

        private void UpdateDailyReadingSelectForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.btnOK.PerformClick();
                }

                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboUtilityItem_SelectionChangeCommitted(object sender, EventArgs e)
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

        #endregion Form Events
    }
}