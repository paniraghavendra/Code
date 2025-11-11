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
    /// CartColorEditorForm.cs - File name : This class file is the code behind file 
    /// for CartColorEditorForm, which is used to assign color to customers
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12-Sept-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartColorEditorForm : Form
    {
        #region Private variables

        private DataTable dtCartColors;               
        private string menuName = string.Empty;
        private int colorID;
        private int selectedIndex;

        #endregion Private variables

        #region Constructors

        public CartColorEditorForm()
        {
            InitializeComponent();
        }

        public CartColorEditorForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }   

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does datagridview settings
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void SetGrid()
        {
            this.dgvColors.Columns["ID"].Visible = false;
            this.dgvColors.Columns["ColorVisualValue"].Visible = false;           

            this.dgvColors.Columns["Color"].Width =
                ((this.dgvColors.Width * 73) / 100);
            this.dgvColors.Columns["ColorVisual"].Width =
                ((this.dgvColors.Width * 20) / 100);
        }

        /// <summary>
        /// Function fills data grid view
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void FillGrid()
        {
            this.dgvColors.Rows.Clear();

            this.dtCartColors = BL.Cart.GetCartColors();
           
            if ((this.dtCartColors != null) && (this.dtCartColors.Rows.Count > 0))
            {
                int i = 0;

                foreach (DataRow dtRow in this.dtCartColors.Rows)
                {
                    if (Convert.ToInt32(dtRow["ID"]) == this.colorID)
                    {
                        selectedIndex = i;
                    }

                    i++;

                    this.dgvColors.Rows.Add();

                    this.dgvColors.Rows[this.dgvColors.Rows.Count - 1].Cells["ID"].Value = 
                        dtRow["ID"];
                    this.dgvColors.Rows[this.dgvColors.Rows.Count - 1].Cells["Color"].Value = 
                        dtRow["Color"];
                    
                    if ((!string.IsNullOrEmpty(Convert.ToString(dtRow["ColorVisual"])))
                        && (Convert.ToString(dtRow["ColorVisual"]) != 
                        "<" + Convert.ToString(Enums.SelectAllEnum.Unknown) + ">"))
                    {
                        System.Drawing.Color clr = System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColor(dtRow["ColorVisual"].ToString()));

                        this.dgvColors.Rows[this.dgvColors.Rows.Count - 1].
                            Cells["ColorVisual"].Style.BackColor = clr;
                        this.dgvColors.Rows[this.dgvColors.Rows.Count - 1].
                            Cells["ColorVisualValue"].Value = dtRow["ColorVisual"].ToString();
                    }
                }

                this.SetGrid();
            }
        }

        /// <summary>
        /// Function fills combobox and datagridview when form loads
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + Text);

            this.dgvColors.Columns.Add("ID", "Cart ID");
            this.dgvColors.Columns.Add("Color", "Color");
            this.dgvColors.Columns.Add("ColorVisual", "Color Visual");
            this.dgvColors.Columns.Add("ColorVisualValue", "Color Visual");

            this.FillGrid();
        }

        /// <summary>
        /// Function updates cart color into database on ok click
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void OnOKClick()
        {            
            this.Close();
        }

        /// <summary>
        /// Function opens new window to enter color name to add or edit
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void CallChangeCartColor(OperationEnum operation)
        {
            CartColorChangeForm objCartColorChangeForm = new CartColorChangeForm(operation);            

            switch (operation)
            {
                case OperationEnum.Create:
                    objCartColorChangeForm.Color = string.Empty;

                    objCartColorChangeForm.ShowDialog();

                    colorID = objCartColorChangeForm.ColorID;       
             
                    this.FillGrid();

                    this.dgvColors.Rows[selectedIndex].Selected = true;
                    this.dgvColors.Rows[selectedIndex].Cells[1].Selected = true;
                   
                    break;

                case OperationEnum.Edit:
                    objCartColorChangeForm.Color = 
                        Convert.ToString(this.dgvColors.SelectedRows[0].Cells["Color"].Value);
                    objCartColorChangeForm.ColorID =
                       Convert.ToInt32(this.dgvColors.SelectedRows[0].Cells["ID"].Value);

                    if (!string.IsNullOrEmpty(Convert.ToString(
                        this.dgvColors.SelectedRows[0].Cells["ColorVisualValue"].Value)))
                    {
                        objCartColorChangeForm.ColorVisual =
                            Convert.ToString(
                            this.dgvColors.SelectedRows[0].Cells["ColorVisualValue"].Value);

                        string[] rgbcolors = objCartColorChangeForm.ColorVisual.ToString().Split(',');

                        objCartColorChangeForm.R =
                           Convert.ToInt32(rgbcolors[0]);
                        objCartColorChangeForm.G =
                           Convert.ToInt32(rgbcolors[1]);
                        objCartColorChangeForm.B =
                           Convert.ToInt32(rgbcolors[2]);
                    }
                    else
                    {
                        objCartColorChangeForm.ColorVisual = string.Empty; 
                        objCartColorChangeForm.R = 0;
                        objCartColorChangeForm.G = 0;
                        objCartColorChangeForm.B = 0;
                    }

                    objCartColorChangeForm.ShowDialog();
                    
                    this.FillGrid();
                    this.dgvColors.Rows[selectedIndex].Selected = true;
                    this.dgvColors.Rows[selectedIndex].Cells[1].Selected = true;
                    break;

                default:
                    break;
            }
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

            string color = Convert.ToString(
                this.dgvColors.SelectedRows[0].Cells["ColorVisualValue"].Value);

            if (!string.IsNullOrEmpty(color))
            {
                string[] strRGB = color.Split(',');
                int r = Convert.ToInt32(strRGB[0]);
                int g = Convert.ToInt32(strRGB[1]);
                int b = Convert.ToInt32(strRGB[2]);
                Color clr = Color.FromArgb(r, g, b);
                colorDlg.Color = clr;
            }
            else
            {
                Color clr = Color.FromArgb(127, 127, 127);
                colorDlg.Color = clr;
            }

            if (colorDlg.ShowDialog() == DialogResult.OK)
            {
                this.dgvColors.SelectedRows[0].Cells["ColorVisual"].Style.BackColor = 
                    colorDlg.Color;
                this.dgvColors.SelectedRows[0].Cells["ColorVisualValue"].Value =
                    colorDlg.Color.R + "," + colorDlg.Color.G + "," + colorDlg.Color.B;
            }

            Entities.CartColor objCartColor = new Entities.CartColor();
            objCartColor.ID = Convert.ToInt32(
                this.dgvColors.SelectedRows[0].Cells["ID"].Value);
            objCartColor.Color = Convert.ToString(
                this.dgvColors.SelectedRows[0].Cells["Color"].Value);
            objCartColor.ColorVisual = colorDlg.Color.R + "," + 
                colorDlg.Color.G + "," + colorDlg.Color.B;
            objCartColor.R = colorDlg.Color.R;
            objCartColor.G = colorDlg.Color.G;
            objCartColor.B = colorDlg.Color.B;

            BL.Cart.CartColorUpdate(objCartColor);
        }

        /// <summary>
        /// Function performs datagridview double click actions.
        /// It will open either new window to add/modify color text
        /// or will open color palette to assign color to it
        /// Created By  : Suvarna S.    Date : 12-Sept-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void DataGridViewCellMouseDoubleClick(int columnIndex)
        {
            switch (columnIndex)
            {
                case 1:
                    this.colorID = Convert.ToInt32(this.dgvColors.SelectedRows[0].Cells["ID"].Value);
                    this.CallChangeCartColor(OperationEnum.Edit);
                    break;

                case 2:
                    this.CallChangeCartColorPalette();                    
                    break;

                default:
                    break;
            }
        }

        #endregion Functions

        #region Form Events

        private void CartColorEditorForm_Load(object sender, EventArgs e)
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
       
        private void cboColor_TextChanged(object sender, EventArgs e)
        {
            try
            {                
                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void CartColorEditorForm_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvCustomers_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                this.DataGridViewCellMouseDoubleClick(e.ColumnIndex);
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
                this.CallChangeCartColor(OperationEnum.Create);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditText_Click(object sender, EventArgs e)
        {
            try
            {
                this.colorID = Convert.ToInt32(this.dgvColors.SelectedRows[0].Cells["ID"].Value);
                this.CallChangeCartColor(OperationEnum.Edit);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEditColor_Click(object sender, EventArgs e)
        {
            try
            {
                this.CallChangeCartColorPalette();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}