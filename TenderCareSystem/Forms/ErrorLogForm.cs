using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// ErrorLogForm.cs - File name : This class file is the code behind file 
    /// for ErrorLogForm. This form is used to display erroe log information in list
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 22-Aug-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ErrorLogForm : Form
    {
        #region Private variables
        
        private string menuName;

        #endregion Private variables

        #region Constructors

        public ErrorLogForm()
        {
            InitializeComponent();
        }

        public ErrorLogForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function to FillGrid
        /// Created By  : Suvarna S.    Date : 22-Aug-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // Get Cart data
            List<ErrorLog> objErrorLog = new List<ErrorLog>();
            objErrorLog = BL.ErrorLog.ErrorLogSelect();

            if ((objErrorLog != null) && (objErrorLog.Count > 0))
            {
                DataTable dtErrorLog = Classes.Common.ListToDataTable(objErrorLog);

                if ((dtErrorLog != null) && (dtErrorLog.Rows.Count > 0))
                {
                    this.dgvErrorLog.DataSource = dtErrorLog;
                    this.SetGrid();
                }
                else
                {
                    this.dgvErrorLog.DataSource = null;
                }                
            }
        }

        /// <summary>
        /// Function to set grid
        /// Created By  : Suvarna S.    Date : 22-Aug-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.dgvErrorLog.Columns["Date"].HeaderText = "TimeStamp";
            this.dgvErrorLog.Columns["Message"].HeaderText = "Message";
            this.dgvErrorLog.Columns["ApplicationVersion"].HeaderText = "Application Version";
          
            this.dgvErrorLog.Columns["ID"].Visible = false;
            this.dgvErrorLog.Columns["StackTrace"].Visible = false;
            this.dgvErrorLog.Columns["InnerException"].Visible = false;
            this.dgvErrorLog.Columns["MachineName"].Visible = false;
            this.dgvErrorLog.Columns["MachineIPAddress"].Visible = false;
            this.dgvErrorLog.Columns["UserID"].Visible = false;
            this.dgvErrorLog.Columns["EntityState"].Visible = false;
            this.dgvErrorLog.Columns["EntityKey"].Visible = false;

            this.dgvErrorLog.Columns["Date"].Width = ((this.dgvErrorLog.Width * 15) / 100);
            this.dgvErrorLog.Columns["Message"].Width = ((this.dgvErrorLog.Width * 64) / 100);
            this.dgvErrorLog.Columns["ApplicationVersion"].Width = ((this.dgvErrorLog.Width * 18) / 100);
        }

        /// <summary>
        /// Function performs form load settings
        /// Created By  : Suvarna S.    Date : 22-Aug-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);
            this.FillGrid();
        }

        #endregion Functions
        
        #region Events

        private void ErrorLogForm_Load(object sender, EventArgs e)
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

        private void ErrorLogForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        this.FillGrid();
                        break;

                    case Keys.Escape:
                        this.Close();
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }       
        
        #endregion Events
    }
}