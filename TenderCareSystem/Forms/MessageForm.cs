using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// MessageForm.cs - File name : This class file is the code behind file 
    /// for MessageForm, which is used to display message and set dialog result selected
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 02-August-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class ActivateReportsForm : Form
    {
        #region Private variables

        private string message = string.Empty;
        private DialogResult drResult;

        #endregion Private variables

        #region Public properties

        public string Message
        {
            get
            {
                return this.message;
            }
            set
            {
                this.message = value;
            }
        }

        public DialogResult DrResult
        {
            get
            {
                return this.drResult;
            }
            set
            {
                this.drResult = value;
            }
        }

        #endregion Public properties

        #region Constructors

        public ActivateReportsForm()
        {
            InitializeComponent();
        }

        public ActivateReportsForm(Enums.OperationEnum mode, int widthParameter, int heightParameter
            , int createLocationXParameter, int createLocationYParameter
            , int cancelLocationXParameter, int cancelLocationYParameter
            , string createButtonTextParameter, string cancelButtonTextParameter
            , int lblSizeWidthParameter, int lblSizeHightParameter
            , string messageParameter, MessageFormEnum callFlag
            , int btnCreateSizex, int btnCreateSizey
            , int btnCancelSizex, int btnCancelSizey)
        {
            InitializeComponent();

            this.btnCreate.Size = new Size(btnCreateSizex, btnCreateSizey);
            this.btnCancel.Size = new Size(btnCancelSizex, btnCancelSizey);

            int boundWidth = Screen.PrimaryScreen.Bounds.Width;
            int boundHeight = Screen.PrimaryScreen.Bounds.Height;
            int x = 0;
            int y = 0;

            this.btnCreate.Text = createButtonTextParameter;
            this.btnCancel.Text = cancelButtonTextParameter;           

            this.Size = new Size(widthParameter, heightParameter);
            this.btnCreate.Location = new Point(createLocationXParameter, createLocationYParameter);
            this.btnCancel.Location = new Point(cancelLocationXParameter, cancelLocationYParameter);
            this.lblMessage.Size = new Size(lblSizeWidthParameter, lblSizeHightParameter);

            if (messageParameter.Contains("Owner-Level access credentials.") 
                || (messageParameter.Contains("next 4 hours"))
                || (messageParameter.Contains("REPROCESS")))
            {
                this.Text = "Warning!";
                lblMessage.BackColor = Color.Red ;
                lblMessage.ForeColor = Color.White ;
                lblMessage.Font = new Font(lblMessage.Font, FontStyle.Bold); 
            }
            this.lblMessage.Text = messageParameter;

            x = boundWidth - this.Width;
            y = boundHeight - this.Height;

            this.Location = new Point(x / 2, y / 2);

            switch (callFlag)
            {
                case MessageFormEnum.CartDataIncomplete:
                    Cursor.Position = new Point(720, 435);
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Created By: Ravi K
        /// Date      : 08th May 2013
        /// Remarks: Created a new constructor to remove the 
        ///          cancel button as per the Discussion with Richard
        ///          on 07th May 2012. But as per the code analysis, this being a common 
        ///          function being used at rest of the locations alongwith a cancel 
        ///          button.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="widthParameter"></param>
        /// <param name="heightParameter"></param>
        /// <param name="createLocationXParameter"></param>
        /// <param name="createLocationYParameter"></param>
        /// <param name="cancelLocationXParameter"></param>
        /// <param name="cancelLocationYParameter"></param>
        /// <param name="createButtonTextParameter"></param>
        /// <param name="cancelButtonTextParameter"></param>
        /// <param name="lblSizeWidthParameter"></param>
        /// <param name="lblSizeHightParameter"></param>
        /// <param name="messageParameter"></param>
        /// <param name="callFlag"></param>
        /// <param name="btnCreateSizex"></param>
        /// <param name="btnCreateSizey"></param>
        /// <param name="btnCancelSizex"></param>
        /// <param name="btnCancelSizey"></param>
        //public ActivateReportsForm(Enums.OperationEnum mode, int widthParameter, int heightParameter
        //    , int createLocationXParameter, int createLocationYParameter
        //    , string createButtonTextParameter, int lblSizeWidthParameter, int lblSizeHightParameter
        //    , string messageParameter, MessageFormEnum callFlag
        //    , int btnCreateSizex, int btnCreateSizey
        //    , int btnCancelSizex, int btnCancelSizey)
        //{
        //    InitializeComponent();

        //    this.btnCreate.Size = new Size(btnCreateSizex, btnCreateSizey);
        //    this.btnCancel.Size = new Size(btnCancelSizex, btnCancelSizey);

        //    int boundWidth = Screen.PrimaryScreen.Bounds.Width;
        //    int boundHeight = Screen.PrimaryScreen.Bounds.Height;
        //    int x = 0;
        //    int y = 0;

        //    this.btnCreate.Text = createButtonTextParameter;
        //    this.btnCancel.Text = cancelButtonTextParameter;

        //    this.Size = new Size(widthParameter, heightParameter);
        //    this.btnCreate.Location = new Point(createLocationXParameter, createLocationYParameter);
        //    this.btnCancel.Location = new Point(cancelLocationXParameter, cancelLocationYParameter);
        //    this.lblMessage.Size = new Size(lblSizeWidthParameter, lblSizeHightParameter);

        //    this.lblMessage.Text = messageParameter;

        //    x = boundWidth - this.Width;
        //    y = boundHeight - this.Height;

        //    this.Location = new Point(x / 2, y / 2);

        //    switch (callFlag)
        //    {
        //        case MessageFormEnum.CartDataIncomplete:
        //            Cursor.Position = new Point(710, 430);
        //            break;

        //        default:
        //            break;
        //    }
        //}
        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function set dialog result to cancel and closes the form
        /// Created By  : Suvarna S.    Date : 02-August-2011
        /// Modifed By  :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCancelClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Function sets dialog result to OK and closes the form
        /// Created By  : Suvarna S.    Date : 02-August-2011
        /// Modifed By  :               Date :
        /// Mod Reason  :
        /// </summary>
        private void OnCreateClick()
        {
            this.drResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        #endregion Functions

        #region Events

        private void MessageForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Escape:
                        this.OnCancelClick();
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

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnCreateClick();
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
                this.OnCancelClick();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events
    }
}