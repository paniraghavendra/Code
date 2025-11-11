using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class ConnectionErrorForm : BaseForm
    {
        public ConnectionErrorForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// To display this box, this method is useful
        /// </summary>
        /// <param name="ex">Exception occur while connecting to server</param>
        /// <returns>Return use action (OK, Cancel, Retry etc)</returns>
        public DialogResult ShowDialog(Exception ex)
        {
            try
            {
                ErrorHandler.LogExceptionToLocalFile(ex);
                return this.ShowDialog();
            }
            catch (Exception)
            {
                Classes.Common.DisplayError(ex);
                Classes.Common.DisplayError(ex, true);
                return DialogResult.Cancel;
            }
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            try
            {
                btnRetry.Enabled = false;
                btnRetry.Text = "Retrying...";
                this.Refresh();                
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseSettingsForm objDatabaseSettingsForm = new DatabaseSettingsForm();
                objDatabaseSettingsForm.ShowDialog();
                objDatabaseSettingsForm.Dispose();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                Application.Exit();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
    }
}
