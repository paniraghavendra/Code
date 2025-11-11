using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// UpdateDailyValueForm.cs - File name : This class file is the code behind file 
    /// for UpdateDailyValueForm, 
    /// which is used to update daily values for different departments.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 06-Jan-2012
    /// Modified By     : --
    /// Modified Date   : --
    /// Modified Reason :
    /// </history>

    public partial class UpdateDailyValueForm : Form
    {
        #region Private variables

        private string caption = string.Empty;
        private DataTable dtDepartments;

        #endregion Private variables

        #region Constructors

        public UpdateDailyValueForm()
        {
            InitializeComponent();
        }

        public UpdateDailyValueForm(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function will perform grid settings.
        /// Created By  : Suvarna S.    Date : 06-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.dgvUpdateDailyValue.Columns["ID"].Visible = false;

            this.dgvUpdateDailyValue.Columns["Department"].ReadOnly = true;

            this.dgvUpdateDailyValue.Columns["Hours"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            this.dgvUpdateDailyValue.Columns["Department"].Width =
                ((this.dgvUpdateDailyValue.Width * 75) / 100);
            this.dgvUpdateDailyValue.Columns["Hours"].Width =
                ((this.dgvUpdateDailyValue.Width * 18) / 100);
        }

        /// <summary>
        /// Function will get data from data base and fill grid.
        /// Created By  : Suvarna S.    Date : 06-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            this.dtDepartments = new DataTable();
            this.dtDepartments = BL.UpdateDailyValue.GetDepartmentEnumDatatable();

            if ((this.dtDepartments != null) && (this.dtDepartments.Rows.Count > 0))
            {
                foreach (DataRow dtRow in this.dtDepartments.Rows)
                {
                    this.dgvUpdateDailyValue.Rows.Add();

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["ID"])))
                    {
                        this.dgvUpdateDailyValue.Rows
                            [this.dgvUpdateDailyValue.Rows.Count - 1].Cells["ID"].Value = 
                            dtRow["ID"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Department"])))
                    {
                        this.dgvUpdateDailyValue.Rows
                            [this.dgvUpdateDailyValue.Rows.Count - 1].Cells["Department"].Value = 
                            dtRow["Department"];
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(dtRow["Hours"])))
                    {
                        this.dgvUpdateDailyValue.Rows
                            [this.dgvUpdateDailyValue.Rows.Count - 1].Cells["Hours"].Value = 
                            dtRow["Hours"];
                    }
                }

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function will perform form load settings.
        /// Created By  : Suvarna S.    Date : 06-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.dtpDate.Value = DateTime.Now.Date.AddDays(-1);

            this.dgvUpdateDailyValue.Columns.Add("ID", "ID");
            this.dgvUpdateDailyValue.Columns.Add("Department", "Department");
            this.dgvUpdateDailyValue.Columns.Add("Hours", "Hours");

            this.FillGrid();
        }

        /// <summary>
        /// Function will insert daily values for departments in database.
        /// Created By  : Suvarna S.    Date : 05-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnSaveClick()
        {
            foreach (DataGridViewRow dgvRow in this.dgvUpdateDailyValue.Rows)
            {
                Entities.UpdateDailyValue objUpdateDailyValue =
                    new Entities.UpdateDailyValue();                

                objUpdateDailyValue.DateTime = this.dtpDate.Value;
                objUpdateDailyValue.Department = Convert.ToInt32(dgvRow.Cells["ID"].Value);
                objUpdateDailyValue.Hours = Convert.ToDecimal(dgvRow.Cells["Hours"].Value );

                BL.UpdateDailyValue.UpdateDailyValueInsert(objUpdateDailyValue);
            }
        }

        /// <summary>
        /// Function will check for numeric values while entering in grid.
        /// Created By  : Suvarna S.    Date : 06-Jan-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        /// <returns>bool</returns>
        private bool IsNumeric(object Expression)
        {
            // Variable to collect the Return value of the TryParse method.
            bool isNumber;

            // Define variable to collect out parameter of the TryParse method. 
            // If the conversion fails, the out parameter is zero.
            double retNumber;

            // The TryParse method converts a string in a specified style and
            // culture-specific format to its double-precision floating point number equivalent.
            // The TryParse method does not generate an exception if the conversion fails. 
            // If the conversion passes, True is returned. If it does not, False is returned.
            isNumber = Double.TryParse(Convert.ToString(Expression), 
                System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo, out retNumber);
            return isNumber;
        }

        #endregion Functions

        #region Form Events

        private void UpdateDailyValueForm_Load(object sender, EventArgs e)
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

        private void UpdateDailyValueForm_KeyDown(object sender, KeyEventArgs e)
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnSaveClick();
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

        private void dgvUpdateDailyValue_CellValidating(
            object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                DataGridViewDataErrorContexts context = DataGridViewDataErrorContexts.Commit;
                this.dgvUpdateDailyValue.CommitEdit(context);

                int headerindex = this.dgvUpdateDailyValue.CurrentCell.ColumnIndex;

                // Abort validation if cell is not in the CompanyName column.
                if (headerindex != 2) return;

                string newValue = Convert.ToString(this.dgvUpdateDailyValue.CurrentCell.Value);

                if(!string.IsNullOrEmpty(newValue))
                {
                    if (!this.IsNumeric(newValue))
                    {
                        this.dgvUpdateDailyValue.CurrentCell.Value = string.Empty;
                        MessageBox.Show("Please enter correct hours.");
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.ToString().Contains("Input string was not in a correct format"))
                {
                    this.dgvUpdateDailyValue.CurrentCell.Value = string.Empty;
                    MessageBox.Show("Please enter correct hours.");
                    e.Cancel = true;
                }
            }
        }

        #endregion Form Events
    }
}