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
    /// MessagePopup.cs - File name : This class file is the code behind file 
    /// for MessagePopup, which is used to display custom messages as pop up on timer.
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 05-April-2012
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class MessagePopup : Form
    {
        #region Variables

        private string messageText = string.Empty;
        private int timerInterval = 0;
        private Timer timerCloseForm;
        private Color windowBackColor;
        private Color windowForeColor;

        #endregion Variables

        #region Public properties

        public string MessageText
        {
            set
            {
                this.messageText = value;
            }
            get
            {
                return this.messageText;
            }
        }

        public int TimerInterval
        {
            set
            {
                this.timerInterval = value;
            }
            get
            {
                return this.timerInterval;
            }
        }

        public Color WindowBackColor
        {
            set
            {
                this.windowBackColor = value;
            }
            get
            {
                return this.windowBackColor;
            }
        }

        public Color WindowForeColor
        {
            set
            {
                this.windowForeColor = value;
            }
            get
            {
                return this.windowForeColor;
            }
        }

        #endregion Public properties

        #region Constructors

        public MessagePopup()
        {
            InitializeComponent();
        }

        #endregion Constructors

        #region Events

        private void MessagePopup_Load(object sender, EventArgs e)
        {
            try
            {
                this.BackColor = windowBackColor;
                this.ForeColor = windowForeColor;

                this.Location = new Point(770, 250);
                this.lblIncomingSoilNumber.Text = messageText;

                this.timerCloseForm = new Timer();
                this.timerCloseForm.Interval = timerInterval;
                this.timerCloseForm.Enabled = true;
                this.timerCloseForm.Start();
                this.timerCloseForm.Tick += new EventHandler(timerCloseForm_Tick);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void timerCloseForm_Tick(object sender, EventArgs e)
        {
            try
            {
                this.timerCloseForm.Stop();
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}