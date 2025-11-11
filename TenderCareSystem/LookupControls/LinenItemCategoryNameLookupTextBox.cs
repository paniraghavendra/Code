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
    /// LinenItemCategoryNameLookupTextBox control is inherited from base control 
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

    public partial class LinenItemCategoryNameLookupTextBox : CustomBaseLookupTextBox
    {
        #region Private Variables

        private string division = string.Empty;

        #endregion Private Variables

        #region Construtors

        public LinenItemCategoryNameLookupTextBox()
        {
            InitializeComponent();
        }

        #endregion Construtors

        #region Public Properties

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

        #endregion Public Properties

        #region Functions

        /// <summary>
        /// Function gets data from EDM
        /// </summary>
        /// <returns></returns>
        public List<LinenItemCategoryNameSelect> LinenItemCategoryNameSelect()
        {
            ConnectionString objCon = new ConnectionString();
            ObjectResult<LinenItemCategoryNameSelect> Result =
                objCon.objTenderCareSystemContainer.LookupLinenItemCategoryNameSelect(this.Text.Trim(), this.division);
            return Result.ToList<LinenItemCategoryNameSelect>();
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
                List<LinenItemCategoryNameSelect> objLinenItemCategoryNameSelect = new List<LinenItemCategoryNameSelect>();
                objLinenItemCategoryNameSelect = LinenItemCategoryNameSelect();

                DataTable dt = Classes.Common.ListToDataTable(objLinenItemCategoryNameSelect);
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