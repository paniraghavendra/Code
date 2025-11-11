using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Drawing;

namespace CustomControls
{
    //Delegate Declaration 
    public delegate void LookupRecordSelectedEventHandler(LookupRecordSelectedEventArgs e);

#if DEBUG
    public partial class CustomBaseLookupTextBox : TextBox
    {
#else
    public abstract partial class CustomBaseLookupTextBox : TextBox
    {
#endif
        protected DataTable dtSearchResults;
        protected DataGridView dgvLookup;
        protected bool UserSelectedValue;
        private string strOriginalValue;
        protected Timer timerForSearch;
        private bool blnSkipTextChangedEvent;

        //Event Declaration 
        public event LookupRecordSelectedEventHandler LookupRecordSelected;

        public CustomBaseLookupTextBox()
        {
            InitializeComponent();
            this.InitializeGrid();
            this.InitializedTimer();

            //this.BackColor = System.Drawing.Color.FromArgb(253, 250, 241);
            this.BackColor = System.Drawing.Color.FromArgb(213, 231, 253);

            this.dgvLookup.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(253, 250, 241);
            this.dgvLookup.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
        }

        #region Properties

        public int MinimumCharsForSearch
        {
            get
            {
                return _MinimumCharsForSearch;
            }
            set
            {
                _MinimumCharsForSearch = value;
            }
        }
        protected int _MinimumCharsForSearch = 3;

        public object SelectedValue
        {
            get
            {
                if (dgvLookup.CurrentRow != null)
                {
                    _SelectedValue = _SelectedRow[_ReturnValueColumnIndex];
                }
                else
                {
                    _SelectedValue = null;
                }
                return _SelectedValue;
            }
        }
        protected object _SelectedValue;

        public DataRow SelectedRow
        {
            get
            {
                if (dgvLookup.CurrentRow == null)
                {
                    _SelectedRow = null;
                }
                else
                {
                    _SelectedRow = (dgvLookup.CurrentRow.DataBoundItem as DataRowView).Row;
                }
                return _SelectedRow;
            }
        }
        protected DataRow _SelectedRow;

        public int ReturnValueColumnIndex
        {
            get
            {
                return _ReturnValueColumnIndex;
            }
            set
            {
                _ReturnValueColumnIndex = value;
            }
        }
        protected int _ReturnValueColumnIndex = 0;

        public bool EnsureExists
        {
            get
            {
                return _EnsureExists;
            }
            set
            {
                _EnsureExists = value;
            }
        }
        protected bool _EnsureExists = true;

        public Size LookupLocationMargin
        {
            get
            {
                return _LookupLocationMargin;
            }
            set
            {
                _LookupLocationMargin = value;
            }
        }
        protected Size _LookupLocationMargin = new Size(0, 0);

        public Size LookupDropDownSize
        {
            get
            {
                return _LookupDropDownSize;
            }
            set
            {
                _LookupDropDownSize = value;
            }
        }
        protected Size _LookupDropDownSize = new Size(423, 190);
        
        public object LookupParameter
        {
            get
            {
                return this._LookupParameter;
            }
            set
            {
                this._LookupParameter = value;
            }
        }
        protected object _LookupParameter;

        public bool IsDropDownPopulated
        {
            get
            {
                return _IsDropDownPopulated;
            }
            set
            {
                _IsDropDownPopulated = value;
            }
        }
        protected bool _IsDropDownPopulated = false;
                
        #endregion

        #region Common Methods

        private void InitializeGrid()
        {
            // initialize gird variable
            this.dgvLookup = new System.Windows.Forms.DataGridView();

            // set all required properties
            this.dgvLookup.AllowUserToAddRows = false;
            this.dgvLookup.AllowUserToDeleteRows = false;
            this.dgvLookup.AllowUserToResizeRows = false;
            this.dgvLookup.ColumnHeadersVisible = false;
            this.dgvLookup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLookup.BackgroundColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvLookup.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvLookup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLookup.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;

            this.dgvLookup.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.dgvLookup.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgvLookup.MultiSelect = false;
            this.dgvLookup.Name = "dgvLookup";
            this.dgvLookup.RowHeadersVisible = false;
            this.dgvLookup.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            //this.dgvLookup.Size = new System.Drawing.Size(453, 190);
            //this.dgvLookup.Size = new System.Drawing.Size(423, 190);
            this.dgvLookup.Size = this.LookupDropDownSize;
            this.dgvLookup.TabIndex = 1;

            // bind events
            this.dgvLookup.BindingContextChanged += new System.EventHandler(this.dgvLookup_BindingContextChanged);
            this.dgvLookup.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvLookup_CellMouseDoubleClick);
            
            // Added by Suvarna
            this.dgvLookup.CellMouseClick +=new DataGridViewCellMouseEventHandler(dgvLookup_CellMouseClick);
            // End by Suvarna
            this.dgvLookup.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvLookup_KeyDown);
            this.dgvLookup.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgvLookup_MouseDoubleClick);
            //this.dgvLookup.MouseClick +=new MouseEventHandler(dgvLookup_MouseClick);
            this.dgvLookup.Visible = false;
        }

        private void InitializedTimer()
        {
            this.timerForSearch = new Timer();
            this.timerForSearch.Interval = 450;
            this.timerForSearch.Enabled = false;
            // Events
            this.timerForSearch.Tick += new System.EventHandler(this.timerForSearch_Tick);
        }

        private void ShowDropDownGrid()
        {
            if (this.DesignMode == true || this.ReadOnly == true)
            {
                return;
            }

            try
            {
                Form frm;
                frm = this.FindForm();

                //Check does form exist or not
                if (frm == null)
                {
                    return;
                }

                if (this.dgvLookup.Visible == false)
                {
                    //strOriginalValue = this.Text;

                    // add to form's controls collection
                    frm.Controls.Add(this.dgvLookup);
                    frm.Controls.SetChildIndex(this.dgvLookup, 0);

                    // set location on form
                    this.SetLookupLocation();

                    // display lookup
                    // Added by Yogesh for size adjustment and Esc Related issue
                    this.dgvLookup.Size = this.LookupDropDownSize;
                    this.IsDropDownPopulated = true;
                    this.dgvLookup.Visible = true;
                    this.dgvLookup.Show();

                    // Added by Suvarna
                    for (int i = 2; i <= dgvLookup.Columns.Count; i++ )
                    {
                        dgvLookup.Columns[i].Visible = false;                    
                    }
                    // End Suvarna
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public void HideDropDownGrid()
        {
            try
            {
                this.IsDropDownPopulated = false;
                this.dgvLookup.Hide();
                this.dgvLookup.Visible = false;
                if (this.Parent != null)
                {
                    this.Parent.Controls.Remove(this.dgvLookup);
                }
                this.UserSelectedValue = false;
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void SetLookupLocation()
        {
            Point gridLocation = this.Location;
            gridLocation.Y = gridLocation.Y + this.Height;

            Control ctrl = this.Parent;
            if (ctrl != null)
            {
                gridLocation = ctrl.PointToScreen(gridLocation);
            }

            Form frm = this.FindForm();
            if (frm != null)
            {
                gridLocation = frm.PointToClient(gridLocation);
            }

            // add location margins
            gridLocation = gridLocation + LookupLocationMargin;

            this.dgvLookup.Location = gridLocation;
        }

        protected virtual void OnLookupRecordSelected(object sender, LookupRecordSelectedEventArgs e)
        {
            try
            {
                if (this.LookupRecordSelected != null
                   && this.SelectedValue != null
                   && this.UserSelectedValue == true)
                {
                    //Just Make visisble false GridView
                    this.HideDropDownGrid();
                    LookupRecordSelected(new LookupRecordSelectedEventArgs(this.SelectedValue, this.SelectedRow));
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        #endregion

        #region Grid Events

        public virtual void dgvLookup_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1 && e.Button == MouseButtons.Left)
                {
                    this.OnSelectValue();
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        /// <summary>
        /// Suvarna
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public virtual void dgvLookup_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1 && e.Button == MouseButtons.Left)
                {
                    // Added by Suvarna
                    this.Text = dgvLookup.Rows[e.RowIndex].Cells[1].Value.ToString();
                    // End Suvarna
                    this.OnSelectValue();
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void dgvLookup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.Enter:
                        this.OnSelectValue();
                        break;
                    case Keys.Escape:
                        this.OnCancelLookup();
                        break;
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void dgvLookup_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //try
            //{
            //    if (dgvLookup.CurrentRow == null)
            //    {
            //        if (e.Button == MouseButtons.Left)
            //        {
            //            this.OnSelectValue();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    //OnScreenMessages.DisplayError(ex);
            //}
        }

        public virtual void dgvLookup_BindingContextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvLookup.Columns.Count > 0)
                {
                    dgvLookup.Columns[0].Visible = false;
                    if (dgvLookup.CurrentRow == null)
                    {
                        //Always show first Row as selected
                        if (dgvLookup.Rows.Count > 0 && dgvLookup.Columns.Count > 0)
                        {
                            dgvLookup.CurrentCell = dgvLookup[
                                dgvLookup.Columns.GetFirstColumn(DataGridViewElementStates.Visible).Index,
                                dgvLookup.Rows.GetFirstRow(DataGridViewElementStates.Visible)
                                ];
                        }
                    }
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void dgvLookup_MouseHover(object sender, EventArgs e)
        {
            try
            {
                if (dgvLookup.Columns.Count > 0)
                {
                    this.OnSelectValue();
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        #endregion

        #region TextBox Events
        
       public virtual void LookupTextBox_KeyDown(object sender, KeyEventArgs e)              
       {
           try
           {
               switch (e.KeyCode)
               {
                   case Keys.Up:
                       // move current selection by one row
                       if (dgvLookup.CurrentCellAddress.Y > 0)
                       {
                           dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, dgvLookup.CurrentCellAddress.Y - 1];
                       }
                       e.Handled = true;
                       break;
                   case Keys.Down:
                       // move current selection by one row
                       if(dgvLookup.SelectedRows.Count == 0)
                       {
                           dgvLookup.Rows[0].Selected = true;
                       }
                       else if (dgvLookup.CurrentCellAddress.Y < dgvLookup.Rows.Count - 1)
                       {
                           dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, dgvLookup.CurrentCellAddress.Y + 1];
                       }
                       e.Handled = true;
                       break;
                   case Keys.PageUp:
                       // check the displayed page size and shift selection accordingly
                       if (dgvLookup.CurrentCellAddress.Y > 0)
                       {
                           int intTargetRowIndex = dgvLookup.SelectedRows[0].Index - dgvLookup.DisplayedRowCount(false);
                           if (intTargetRowIndex < 0)
                           {
                               intTargetRowIndex = 0;
                           }
                           dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, intTargetRowIndex];
                       }
                       e.Handled = true;
                       break;
                   case Keys.PageDown:
                       // check the displayed page size and shift selection accordingly
                       if (dgvLookup.CurrentCellAddress.Y < dgvLookup.Rows.Count - 1)
                       {
                           int intTargetRowIndex = dgvLookup.SelectedRows[0].Index + dgvLookup.DisplayedRowCount(false);
                           if (intTargetRowIndex > dgvLookup.Rows.Count - 1)
                           {
                               intTargetRowIndex = dgvLookup.Rows.Count - 1;
                           }
                           dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, intTargetRowIndex];
                       }
                       e.Handled = true;
                       break;
                   case Keys.Home:
                       // select first row (Ctrl + Home)
                       // Ctrl + Home is not required in TextBox, so this combination can be safely simulated for DataGridView
                       if (e.Alt == false && e.Control == true && e.Shift == false)
                       {
                           if (dgvLookup.CurrentCellAddress.Y > 0)
                           {
                               dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, 0];
                           }
                           e.Handled = true;
                       }
                       break;
                   case Keys.End:
                       // select last row (Ctrl + End)
                       // Ctrl + Home is not required in TextBox, so this combination can be safely simulated for DataGridView
                       if (e.Alt == false && e.Control == true && e.Shift == false)
                       {
                           if (dgvLookup.CurrentCellAddress.Y < dgvLookup.Rows.Count - 1)
                           {
                               dgvLookup.CurrentCell = dgvLookup[dgvLookup.CurrentCellAddress.X, dgvLookup.Rows.Count - 1];
                           }
                           e.Handled = true;
                       }
                       break;
                   case Keys.Enter:
                       this.OnSelectValue();
                       break;
                   case Keys.Escape:                       
                       this.OnCancelLookup();
                       break;
                   case Keys.F5:
                       // Press F5 (ShortCut Key)
                       this.OnCriteriaChanged();
                       this.ShowDropDownGrid();
                       break;
               }
           }
           catch (Exception)
           {
               //OnScreenMessages.DisplayError(ex);
           }
        }

        public virtual void LookupTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!blnSkipTextChangedEvent)
                {
                    if (this.Focused)
                    {
                        //timerForSearch.Enabled = false;
                        this.timerForSearch.Enabled = true;
                    }
                }

                ////this.MinimumCharsForSearch = 2;
                //if (((TextBox)sender).Text.Length >= _MinimumCharsForSearch)
                //{
                //    this.OnCriteriaChanged();
                //    this.ShowDropDownGrid();
                //    if (this.dgvLookup.Visible == false)
                //    {
                //        this.strOriginalValue = this.Text;
                //    }
                //    this.dgvLookup.ClearSelection();
                //}
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void LookupTextBox_Leave(object sender, EventArgs e)
        {
            try
            {
                if (this.IsDropDownPopulated == true && this.dgvLookup.Focused == false)
                {
                    // Commented by Suvarna on 28-Jan-2011 as textbox was getting clear 
                    // if user presses tab and moves focus to next control
                    this.OnCancelLookup();
                }
                this.timerForSearch.Enabled = false;
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        public virtual void LookupTextBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                // Used short cut key (MouseDoubleClick) 
                //this.OnCriteriaChanged();
                //this.ShowDropDownGrid();
                // Code modified for fast lookup (30 May 2010)               
                this.timerForSearch.Enabled = true;
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        private void LookupTextBox_Enter(object sender, EventArgs e)
        {
            try
            {
                //this.strOriginalValue = this.Text;
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }       
        
        #endregion

        #region Lookup Methods

        /// <summary>
        /// Occurs when user selected a row
        /// </summary>
        public virtual void OnSelectValue()
        {
            try
            {
                if (dgvLookup.Visible)
                {
                    if (dgvLookup.CurrentRow != null)
                    {
                        _SelectedRow = (dgvLookup.CurrentRow.DataBoundItem as DataRowView).Row;
                        _SelectedValue = _SelectedRow[_ReturnValueColumnIndex];
                        this.UserSelectedValue = true;
                        // Added by Suvarna
                        strOriginalValue = Convert.ToString(dgvLookup.CurrentCell.Value);

                        if (dgvLookup.SelectedRows.Count > 0)
                        {
                            this.Text = Convert.ToString(dgvLookup.CurrentCell.Value);
                        }
                        // End Suvarna
                    }
                    this.dgvLookup.Hide();
                    Application.DoEvents();
                    //Raise the event
                    //if (this.SelectedValue != null)
                    {
                        this.strOriginalValue = this.Text;
                        OnLookupRecordSelected(this, new LookupRecordSelectedEventArgs(this.SelectedValue, this.SelectedRow));
                    }
                }
                else
                {
                    // Added by Suvarna on 18/01/2011
                    // To clear the text of control if user presses delete and then moves on to next control
                    //this.strOriginalValue = this.Text;
                    // End Suvarna
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        /// <summary>
        /// Occurs when user Cancels the search
        /// </summary>
        public virtual void OnCancelLookup()
        {
            try
            {
                if (this.UserSelectedValue == false)
                {
                    if (this.EnsureExists)
                    {
                        //this.Text = String.Empty;
                        this.blnSkipTextChangedEvent = true;
                        this.Text = strOriginalValue;
                        this.blnSkipTextChangedEvent = false;                        
                        //this.Undo();
                    }
                    //this.timerForSearch.Enabled = false;
                }

                this.UserSelectedValue = false;
                this.HideDropDownGrid();
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

#if DEBUG
        public virtual void OnCriteriaChanged()
        {
            throw new NotImplementedException();
        }
#else
        public abstract void OnCriteriaChanged();
#endif

        #endregion

        #region Timer Tick Event

        private void timerForSearch_Tick(object sender, EventArgs e)
        {
            try
            {
                this.MinimumCharsForSearch = 2;
                if (this.Text.Length >= _MinimumCharsForSearch)
                {
                    this.OnCriteriaChanged();
                    this.ShowDropDownGrid();
                    //if (this.dgvLookup.Visible == false)
                    //{
                    //    this.strOriginalValue = this.Text;
                    //}
                    this.dgvLookup.ClearSelection();
                    this.timerForSearch.Enabled = false;
                }
            }
            catch (Exception)
            {
                //OnScreenMessages.DisplayError(ex);
            }
        }

        #endregion 
    }
}