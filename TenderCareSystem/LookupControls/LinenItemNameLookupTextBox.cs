using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;
using CustomControls;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.LookupControls
{
    /// <summary>
    /// LinenItemNameLookupTextBox control is inherited from base control 
    /// CustomBaseLookupTextBox for filter functionality    
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By : Suvarna S.
    /// Created Date : 01/18/2011(MM/dd/yyyy)
    /// Modified By : Suvarna S.
    /// Modified Date : --
    /// Modified Reason : --
    /// </history>

    public partial class LinenItemNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Private Variables

        private string category = string.Empty;
        private string division = string.Empty;
        private string customer = string.Empty;

        #endregion Private Variables

        #region Construtors

        public LinenItemNameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Public Properties

        public string Category
        {
            set
            {
                this.category = value;
            }
            get
            {
                return this.category;
            }
        }

        public string Division
        {
            set
            {
                this.division = value;
            }
            get
            {
                return this.division;
            }
        }

        public string Customer
        {
            set
            {
                this.customer = value;
            }
            get
            {
                return this.customer;
            }
        }

        #endregion Public Properties

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<LinenItemNameSelect> LinenItemNameSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<LinenItemNameSelect> Result =
                objCon.objTenderCareSystemContainer.LookupLinenItemNameSelect(this.Text.Trim(), this.category, this.division, this.customer);
            return Result.ToList<LinenItemNameSelect>();
        }

        #endregion Functions

        #region Events overriden

        public override void OnCriteriaChanged()
        {
            if (this.DesignMode)
            {
                return;
            }
            try
            {
                List<LinenItemNameSelect> objLinenItemNameSelect = new List<LinenItemNameSelect>();
                objLinenItemNameSelect = LinenItemNameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objLinenItemNameSelect);
                dgvLookup.DataSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        #endregion Events overriden
    }
}