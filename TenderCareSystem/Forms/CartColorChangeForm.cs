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
    /// CartColorChangeForm.cs - File name : This class file is the code behind file 
    /// for CartColorChangeForm, which is used to add/modify color name
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 26-Sept-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartColorChangeForm : Form
    {
        #region Private variables

        private string color = string.Empty;
        private int colorID;
        private string colorVisual = string.Empty;
        private Color colorName;
        private int r;
        private int g;
        private int b;
        private OperationEnum operation;

        #endregion Private variables

        #region Public properties

        public string Color
        {
            set
            {
                this.color = value;
            }
            get
            {
                return this.color;
            }
        }

        public string ColorVisual
        {
            set
            {
                this.colorVisual = value;
            }
            get
            {
                return this.colorVisual;
            }
        }

        public int ColorID
        {
            set
            {
                this.colorID = value;
            }
            get
            {
                return this.colorID;
            }
        }

        public int R
        {
            set
            {
                this.r = value;
            }
            get
            {
                return this.r;
            }
        }

        public int G
        {
            set
            {
                this.g = value;
            }
            get
            {
                return this.g;
            }
        }

        public int B
        {
            set
            {
                this.b = value;
            }
            get
            {
                return this.b;
            }
        }

        #endregion Public properties

        #region Constructors

        public CartColorChangeForm(OperationEnum mode)
        {
            InitializeComponent();
            this.operation = mode;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does form load settings
        /// Created By  : Suvarna S.    Date : 26-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnFormLoad()
        {
            if (this.operation == OperationEnum.Edit)
            {
                this.Text = this.color;
            }
            else
            {
                this.Text = "Add Cart Color";
            }

            this.txtColor.Text = this.color;
        }

        /// <summary>
        /// Function opens color palette to select the color
        /// Created By  : Suvarna S.    Date : 12-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallChangeCartColorPalette()
        {
            ColorDialog colorDlg = new ColorDialog();

            colorDlg.FullOpen = true;
            colorDlg.AllowFullOpen = true;
            colorDlg.AnyColor = true;
            colorDlg.SolidColorOnly = false;           

            if (colorDlg.ShowDialog() == DialogResult.OK)
            {
                this.colorName = colorDlg.Color;
                this.r = colorDlg.Color.R;
                this.g = colorDlg.Color.G;
                this.b = colorDlg.Color.B;
            }
        }

        /// <summary>
        /// Function sets color property
        /// Created By  : Suvarna S.    Date : 26-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnOKClick()
        {   
            Entities.CartColor objCartColor = new Entities.CartColor();

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.CallChangeCartColorPalette();
                    objCartColor.Color = this.txtColor.Text.Trim();
                    objCartColor.ColorVisual = this.r + "," + this.g + "," + this.b;
                    objCartColor.R = this.r;
                    objCartColor.G = this.g;
                    objCartColor.B = this.b;
                    this.colorID = BL.Cart.CartColorInsert(objCartColor);
                    break;

                case OperationEnum.Edit:
                    objCartColor.ID = this.colorID;
                    objCartColor.Color = this.txtColor.Text.Trim();
                    objCartColor.ColorVisual = this.colorVisual;
                    objCartColor.R = this.r;
                    objCartColor.G = this.g;
                    objCartColor.B = this.b;
                    
                    BL.Cart.CartColorUpdate(objCartColor);
                    break;

                default:
                    break;
            }
            
            this.color = this.txtColor.Text.Trim();
            this.Close();
        }

        #endregion Functions

        #region Form Events

        private void CartColorChangeForm_Load(object sender, EventArgs e)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                this.OnOKClick();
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

        private void CartColorChangeForm_KeyDown(object sender, KeyEventArgs e)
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

        #endregion Form Events
    }
}