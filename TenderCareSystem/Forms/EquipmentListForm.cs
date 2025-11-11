using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using Entities;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// EquipmentListForm.cs - File name : This class file is the code behind file 
    /// for EquipmentListForm, which is used to display the list of equipments
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 23-Feb-2011
    /// Modified By     : Suvarna S.
    /// Modified Date   : 20-Apr-2011
    /// Modified Reason : Continued working
    /// </history>

    public partial class EquipmentListForm : BaseForm
    {
        #region Variables

        private bool handleFlag = false;
        private int id;
        private int selectedIndex;
        private EquipmentForm objEquipmentForm = new EquipmentForm();
        private DialogResult drResult;
        private OperationEnum operation;
        private string menuName = string.Empty;

        #endregion Variables

        #region Constructors

        public EquipmentListForm()
        {
            InitializeComponent();
        }

        public EquipmentListForm(string menu)
        {
            InitializeComponent();
            this.menuName = menu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            this.objEquipmentForm = new EquipmentForm(OperationEnum.Create, this.menuName);
            this.objEquipmentForm.ShowDialog();
            this.drResult = this.objEquipmentForm.DrResult;
            this.id = this.objEquipmentForm.Id;

            if (this.id != 0)
            {
                AddIntoGrid();
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            if (this.dgvEquipmentList.Rows.Count > 0)
            {
                if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Equipment, this.id))
                {
                    this.objEquipmentForm = new EquipmentForm(OperationEnum.Edit, this.menuName);
                    this.objEquipmentForm.Id = this.id;
                    this.objEquipmentForm.ShowDialog();
                    this.drResult = this.objEquipmentForm.DrResult;

                    // Reset transaction flag
                    BL.Equipment.EquipmentUpdateLockedFlag(this.id, false);

                    UpdateGrid();
                }
            }
        }

        /// <summary>
        /// Created to split CallForm() function.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InDefaultMode()
        {
            if (this.dgvEquipmentList.Rows.Count > 0)
            {
                this.objEquipmentForm = new EquipmentForm(OperationEnum.View, this.menuName);
                this.objEquipmentForm.DisableInViewMode();
                this.objEquipmentForm.Id = this.id;
                this.objEquipmentForm.ShowDialog();
            }
        }

        /// <summary>
        /// Functions calls EquipmentListForm .
        /// for Create, update, view functionality as per the operation provided.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>        
        private void CallForm()
        {           
            // Get id of selected record and set Id property of EquipmentListForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = 0;
            if (this.dgvEquipmentList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToInt32(this.dgvEquipmentList.SelectedRows[0].Cells["ID"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvEquipmentList.SelectedRows[0].Index);
            }

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.InCreateMode();
                    break;

                case OperationEnum.Edit:
                    this.InEditMode();
                    break;

                default:
                    this.InDefaultMode();
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void AddIntoGrid()
        {
            ClearFilters();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void UpdateGrid()
        {
            FillGrid();
        }

        /// <summary>
        /// Get data to gill datagridview.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        /// <returns>DataTable</returns>
        private DataTable GetDatatableToFillGrid()
        {
            // Get Cart data
            List<EquipmentSelectWithHeadName> objEquipment = new List<EquipmentSelectWithHeadName>();
            objEquipment = BL.Equipment.EquipmentSelectWithHeadNameSelect();

            // Get Datatable and add one new column to it ie CustomerName
            DataTable dtEquipment = Classes.Common.ListToDataTable(objEquipment);

            int totalRowCount = dtEquipment.Rows.Count;

            DataView dvFilter = dtEquipment.DefaultView;

            // Create filter string
            string filter = string.Empty;

            if ((this.cboVendor.SelectedIndex != 0) && (this.cboVendor.SelectedIndex != -1))
            {
                filter = " VendorName LIKE '%" + this.cboVendor.Text.Trim() + "%'";
            }

            if ((this.cboGroup.SelectedIndex != 0) && (this.cboGroup.SelectedIndex != -1))
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND AssetGroup LIKE '%" + this.cboGroup.Text.Trim() + "%'";
                }
                else
                {
                    filter = " AssetGroup LIKE '%" + this.cboCategory.Text.Trim() + "%'";
                }
            }

            if ((this.cboCategory.SelectedIndex != 0) && (this.cboCategory.SelectedIndex != -1))
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND CategoryName LIKE '%" + this.cboCategory.Text.Trim() + "%'";
                }
                else
                {
                    filter = " CategoryName LIKE '%" + this.cboCategory.Text.Trim() + "%'";
                }
            }

            if ((this.cboType.SelectedIndex != 0) && (this.cboType.SelectedIndex != -1))
            {
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter + " AND TypeName LIKE '%" + this.cboType.Text.Trim() + "%'";
                }
                else
                {
                    filter = " TypeName LIKE '%" + this.cboType.Text.Trim() + "%'";
                }
            }

            dvFilter.RowFilter = filter;
            dtEquipment = dvFilter.ToTable();

            // Get count of rows and display on the label
            int filteredRowCount = dtEquipment.Rows.Count;
            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " rows out of " + totalRowCount;
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount + " row out of " + totalRowCount;
            }

            return dtEquipment;
        }

        /// <summary>
        /// Function fills DataGridView.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void FillGrid()
        {
            // Get data to fill grid
            DataTable dtEquipment = this.GetDatatableToFillGrid();           

            // Clear datagridview
            this.dgvEquipmentList.Rows.Clear();

            // Add rows to datagridview
            int count = dtEquipment.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                this.dgvEquipmentList.Rows.Add();
            }

            int j = 0;
            this.selectedIndex = 0;

            // Add Data into DataGridView
            foreach (DataRow row in dtEquipment.Rows)
            {
                if (row["ID"].ToString() != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["ID"].Value = row["ID"].ToString();
                    if (Convert.ToInt32(row["ID"]) == this.id)
                    {
                        this.selectedIndex = Convert.ToInt32(this.dgvEquipmentList.Rows[j].Index);
                    }
                }                

                if (row["VendorID"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["VendorID"].Value = row["VendorID"].ToString();
                }

                if (row["VendorName"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["VendorName"].Value = 
                        row["VendorName"].ToString();
                }

                if (row["EquipmentGroup"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["EquipmentGroup"].Value = 
                        row["EquipmentGroup"].ToString();
                }

                if (row["AssetGroup"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["AssetGroup"].Value = 
                        row["AssetGroup"].ToString();
                }

                if (row["Category"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Category"].Value = row["Category"].ToString();
                }

                if (row["CategoryName"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CategoryName"].Value = 
                        row["CategoryName"].ToString();
                }

                if (row["Designation"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Designation"].Value = 
                        row["Designation"].ToString();
                }

                if (row["DesignationName"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["DesignationName"].Value = 
                        row["DesignationName"].ToString();
                }

                if (row["Type"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Type"].Value = row["Type"].ToString();
                }

                if (row["TypeName"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["TypeName"].Value = row["TypeName"].ToString();
                }

                if (row["Subassembly"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Subassembly"].Value = 
                        row["Subassembly"].ToString();
                }

                if (row["SubassemblyName"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["SubassemblyName"].Value = 
                        row["SubassemblyName"].ToString();
                }

                if (row["DateCommissioned"] != null)
                {                    
                    if (Convert.ToDateTime(row["DateCommissioned"]) != DateTime.MinValue)
                    {
                        this.dgvEquipmentList.Rows[j].Cells["DateCommissioned"].Value =
                            Convert.ToDateTime(VC.ToString(row["DateCommissioned"])).ToShortDateString();
                    }
                    else
                    {
                        this.dgvEquipmentList.Rows[j].Cells["DateCommissioned"].Value = "          ";
                    }
                }               

                if (row["DateDecommissioned"] != null)
                {
                    if (Convert.ToDateTime(row["DateDecommissioned"]) != DateTime.MinValue)
                    {
                        this.dgvEquipmentList.Rows[j].Cells["DateDecommissioned"].Value =
                            Convert.ToDateTime(VC.ToString(row["DateDecommissioned"])).
                            ToShortDateString();
                    }
                    else
                    {
                        this.dgvEquipmentList.Rows[j].Cells["DateDecommissioned"].Value = "          ";
                    }
                }

                if (row["Manufacturer"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Manufacturer"].Value = 
                        row["Manufacturer"].ToString();
                }

                if (row["ModelNo"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["ModelNo"].Value = row["ModelNo"].ToString();
                }

                if (row["SerialNo"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["SerialNo"].Value = row["SerialNo"].ToString();
                }

                if (row["ElectricityType"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["ElectricityType"].Value = 
                        row["ElectricityType"].ToString();
                }

                if (row["FuseSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["FuseSize"].Value = row["FuseSize"].ToString();
                }

                if (row["MaxCurrentDraw"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["MaxCurrentDraw"].Value = 
                        row["MaxCurrentDraw"].ToString();
                }

                if (row["CircuitBreakerSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CircuitBreakerSize"].Value = 
                        row["CircuitBreakerSize"].ToString();
                }

                if (row["CompressedAirMinPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CompressedAirMinPressure"].Value = 
                        row["CompressedAirMinPressure"].ToString();
                }

                if (row["CompressedAirMaxPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CompressedAirMaxPressure"].Value = 
                        row["CompressedAirMaxPressure"].ToString();
                }

                if (row["CompressedAirNominalPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CompressedAirNominalPressure"].Value = 
                        row["CompressedAirNominalPressure"].ToString();
                }

                if (row["CompressedAirConsumption"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["CompressedAirConsumption"].Value = 
                        row["CompressedAirConsumption"].ToString();
                }

                if (row["NaturalGasConnectionSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["NaturalGasConnectionSize"].Value = 
                        row["NaturalGasConnectionSize"].ToString();
                }

                if (row["NaturalGasMinInletPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["NaturalGasMinInletPressure"].Value = 
                        row["NaturalGasMinInletPressure"].ToString();
                }

                if (row["NaturalGasMaxInletPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["NaturalGasMaxInletPressure"].Value = 
                        row["NaturalGasMaxInletPressure"].ToString();
                }

                if (row["NaturalGasConsumption"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["NaturalGasConsumption"].Value = 
                        row["NaturalGasConsumption"].ToString();
                }

                if (row["NaturalGasIdealPnletPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["NaturalGasIdealPnletPressure"].Value = 
                        row["NaturalGasIdealPnletPressure"].ToString();
                }

                if (row["SteamConnectionSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["SteamConnectionSize"].Value = 
                        row["SteamConnectionSize"].ToString();
                }

                if (row["SteamMaxPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["SteamMaxPressure"].Value = 
                        row["SteamMaxPressure"].ToString();
                }

                if (row["SteamConsumption"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["SteamConsumption"].Value = 
                        row["SteamConsumption"].ToString();
                }

                if (row["WaterConnectionSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["WaterConnectionSize"].Value = 
                        row["WaterConnectionSize"].ToString();
                }

                if (row["WaterFlowRate"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["WaterFlowRate"].Value = 
                        row["WaterFlowRate"].ToString();
                }

                if (row["WateMaxPressure"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["WateMaxPressure"].Value = 
                        row["WateMaxPressure"].ToString();
                }

                if (row["DrainSize"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["DrainSize"].Value = row["DrainSize"].ToString();
                }

                if (row["DrainQty"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["DrainQty"].Value = row["DrainQty"].ToString();
                }

                if (row["Height"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Height"].Value = row["Height"].ToString();
                }

                if (row["Width"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Width"].Value = row["Width"].ToString();
                }

                if (row["Weight"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Weight"].Value = row["Weight"].ToString();
                }

                if (row["Depth"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["Depth"].Value = row["Depth"].ToString();
                }

                if (row["IsDeleted"] != null)
                {
                    this.dgvEquipmentList.Rows[j].Cells["IsDeleted"].Value = row["IsDeleted"].ToString();
                }

                j++;
            }

            this.SetGrid();
        }

        /// <summary>
        /// Funcation sets column visibility of datagridview.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnVisibility()
        {
            this.dgvEquipmentList.Columns["ID"].Visible = false;
            this.dgvEquipmentList.Columns["VendorID"].Visible = false;
            this.dgvEquipmentList.Columns["EquipmentGroup"].Visible = false;
            this.dgvEquipmentList.Columns["Category"].Visible = false;
            this.dgvEquipmentList.Columns["Type"].Visible = false;
            this.dgvEquipmentList.Columns["Designation"].Visible = false;
            this.dgvEquipmentList.Columns["Subassembly"].Visible = false;
            this.dgvEquipmentList.Columns["ElectricityType"].Visible = false;
            this.dgvEquipmentList.Columns["FuseSize"].Visible = false;
            this.dgvEquipmentList.Columns["MaxCurrentDraw"].Visible = false;
            this.dgvEquipmentList.Columns["CircuitBreakerSize"].Visible = false;
            this.dgvEquipmentList.Columns["CompressedAirMinPressure"].Visible = false;
            this.dgvEquipmentList.Columns["CompressedAirMaxPressure"].Visible = false;
            this.dgvEquipmentList.Columns["CompressedAirNominalPressure"].Visible = false;
            this.dgvEquipmentList.Columns["CompressedAirConsumption"].Visible = false;
            this.dgvEquipmentList.Columns["NaturalGasConnectionSize"].Visible = false;
            this.dgvEquipmentList.Columns["NaturalGasMinInletPressure"].Visible = false;
            this.dgvEquipmentList.Columns["NaturalGasMaxInletPressure"].Visible = false;
            this.dgvEquipmentList.Columns["NaturalGasConsumption"].Visible = false;
            this.dgvEquipmentList.Columns["NaturalGasIdealPnletPressure"].Visible = false;
            this.dgvEquipmentList.Columns["SteamConnectionSize"].Visible = false;
            this.dgvEquipmentList.Columns["SteamMaxPressure"].Visible = false;
            this.dgvEquipmentList.Columns["SteamConsumption"].Visible = false;
            this.dgvEquipmentList.Columns["WaterConnectionSize"].Visible = false;
            this.dgvEquipmentList.Columns["WaterFlowRate"].Visible = false;
            this.dgvEquipmentList.Columns["WateMaxPressure"].Visible = false;
            this.dgvEquipmentList.Columns["DrainSize"].Visible = false;
            this.dgvEquipmentList.Columns["DrainQty"].Visible = false;
            this.dgvEquipmentList.Columns["Height"].Visible = false;
            this.dgvEquipmentList.Columns["Width"].Visible = false;
            this.dgvEquipmentList.Columns["Weight"].Visible = false;
            this.dgvEquipmentList.Columns["Depth"].Visible = false;
            this.dgvEquipmentList.Columns["IsDeleted"].Visible = false;
        }

        /// <summary>
        /// Funcation sets column alignment of datagridview.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnAlignment()
        {
            this.dgvEquipmentList.Columns["VendorName"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["EquipmentGroup"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["Category"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["Designation"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["Type"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["Subassembly"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["DateCommissioned"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["DateDecommissioned"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["Manufacturer"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["ModelNo"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvEquipmentList.Columns["SerialNo"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Funcation sets column width of datagridview.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetDataGridViewColumnWidth()
        {
            this.dgvEquipmentList.Columns["VendorName"].Width =
                ((this.dgvEquipmentList.Width * 9) / 100);
            this.dgvEquipmentList.Columns["EquipmentGroup"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["Category"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["Designation"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["Type"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["Subassembly"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["DateCommissioned"].Width =
                ((this.dgvEquipmentList.Width * 8) / 100);
            this.dgvEquipmentList.Columns["DateDecommissioned"].Width =
                ((this.dgvEquipmentList.Width * 8) / 100);
            this.dgvEquipmentList.Columns["Manufacturer"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["ModelNo"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100);
            this.dgvEquipmentList.Columns["SerialNo"].Width =
                ((this.dgvEquipmentList.Width * 7) / 100); 
        }

        /// <summary>
        /// Function does the settings for DataGridView.
        /// Created By  : Suvarna S.    Date : 20-Apr-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGrid()
        {
            this.SetDataGridViewColumnVisibility();
            this.SetDataGridViewColumnAlignment();
            this.SetDataGridViewColumnWidth();                       

            if (dgvEquipmentList.Rows.Count > 0)
            {
                switch (this.operation)
                {
                    case OperationEnum.Create:
                        if ((this.drResult == DialogResult.Cancel)
                            || (this.drResult == DialogResult.No))
                        {                            
                            if (this.selectedIndex > 1)
                            {
                                this.dgvEquipmentList.Rows[this.selectedIndex - 1].
                                    Selected = true;
                                this.dgvEquipmentList.Rows[this.selectedIndex - 1].
                                    Cells["VendorName"].Selected = true;
                            }
                            else
                            {
                                this.dgvEquipmentList.Rows[this.selectedIndex].
                                    Selected = true;
                                this.dgvEquipmentList.Rows[this.selectedIndex].
                                    Cells["VendorName"].Selected = true;
                            }                            
                        }
                        else
                        {
                            this.dgvEquipmentList.Rows[this.selectedIndex].
                                Selected = true;
                            this.dgvEquipmentList.Rows[this.selectedIndex].
                                Cells["VendorName"].Selected = true;
                        }
                        break;

                    default:
                        this.dgvEquipmentList.Rows[this.selectedIndex].Selected = true;
                        this.dgvEquipmentList.Rows[this.selectedIndex].
                            Cells["VendorName"].Selected = true;
                        break;
                }
            }
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.FillGrid();
        }

        /// <summary>
        /// Function does form load settings and fills grid.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 23-Feb-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);

            BL.Vendor.FillVendorComboBox(this.cboVendor, true, SelectAllEnum.All);
            BL.Equipment.FillAssetGroupComboBox(this.cboGroup, true, SelectAllEnum.All);
            BL.Equipment.FillCategoryComboBox(this.cboCategory, true, SelectAllEnum.All);
            BL.Equipment.FillTypeComboBox(this.cboType, true, SelectAllEnum.All);   

            this.dgvEquipmentList.Columns.Add("ID", "ID");
            this.dgvEquipmentList.Columns.Add("VendorID", "Vendor ID");
            this.dgvEquipmentList.Columns.Add("VendorName", "Vendor Name"); 
            this.dgvEquipmentList.Columns.Add("EquipmentGroup", "Group");
            this.dgvEquipmentList.Columns.Add("AssetGroup", "Asset Group"); 
            this.dgvEquipmentList.Columns.Add("Category", "Category");
            this.dgvEquipmentList.Columns.Add("CategoryName", "Category");
            this.dgvEquipmentList.Columns.Add("Type", "Type");
            this.dgvEquipmentList.Columns.Add("TypeName", "Type");
            this.dgvEquipmentList.Columns.Add("Subassembly", "Subassembly");
            this.dgvEquipmentList.Columns.Add("SubassemblyName", "Subassembly");
            this.dgvEquipmentList.Columns.Add("Designation", "Designation");
            this.dgvEquipmentList.Columns.Add("DesignationName", "Designation");           
            this.dgvEquipmentList.Columns.Add("Manufacturer", "Manufacturer");
            this.dgvEquipmentList.Columns.Add("ModelNo", "Model No.");
            this.dgvEquipmentList.Columns.Add("SerialNo", "Serial No.");
            this.dgvEquipmentList.Columns.Add("DateCommissioned", "Date Commissioned");
            this.dgvEquipmentList.Columns.Add("DateDecommissioned", "Date Decommissioned");           
            this.dgvEquipmentList.Columns.Add("ElectricityType", "Electricity Type");
            this.dgvEquipmentList.Columns.Add("FuseSize", "Fuse Size");
            this.dgvEquipmentList.Columns.Add("MaxCurrentDraw", "Max Current Draw");
            this.dgvEquipmentList.Columns.Add("CircuitBreakerSize", "Circuit Breaker Size");
            this.dgvEquipmentList.Columns.Add("CompressedAirMinPressure", 
                "Compressed Air Min Pressure");
            this.dgvEquipmentList.Columns.Add("CompressedAirMaxPressure", 
                "Compressed Air Max Pressure");
            this.dgvEquipmentList.Columns.Add("CompressedAirNominalPressure", 
                "Compressed Air Nominal Pressure");
            this.dgvEquipmentList.Columns.Add("CompressedAirConsumption", 
                "Compressed Air Consumption");
            this.dgvEquipmentList.Columns.Add("NaturalGasConnectionSize", 
                "Natural Gas Connection Size");
            this.dgvEquipmentList.Columns.Add("NaturalGasMinInletPressure", 
                "Natural Gas Min Inlet Pressure");
            this.dgvEquipmentList.Columns.Add("NaturalGasMaxInletPressure", 
                "Natural Gas Max Inlet Pressure");
            this.dgvEquipmentList.Columns.Add("NaturalGasConsumption", 
                "Natural Gas Consumption");
            this.dgvEquipmentList.Columns.Add("NaturalGasIdealPnletPressure", 
                "Natural Gas Ideal Pnlet Pressure");
            this.dgvEquipmentList.Columns.Add("SteamConnectionSize", 
                "Steam Connection Size");
            this.dgvEquipmentList.Columns.Add("SteamMaxPressure", "Steam Max Pressure");
            this.dgvEquipmentList.Columns.Add("SteamConsumption", "Steam Consumption");
            this.dgvEquipmentList.Columns.Add("WaterConnectionSize", "Water Connection Size");
            this.dgvEquipmentList.Columns.Add("WaterFlowRate", "Water Flow Rate");
            this.dgvEquipmentList.Columns.Add("WateMaxPressure", "Water Max Pressure");
            this.dgvEquipmentList.Columns.Add("DrainSize", "Drain Size");
            this.dgvEquipmentList.Columns.Add("DrainQty", "Drain Qty.");
            this.dgvEquipmentList.Columns.Add("Height", "Height");
            this.dgvEquipmentList.Columns.Add("Width", "Width");
            this.dgvEquipmentList.Columns.Add("Weight", "Weight");
            this.dgvEquipmentList.Columns.Add("Depth", "Depth");
            this.dgvEquipmentList.Columns.Add("IsDeleted", "Is Deleted");

            this.FillGrid();            
        }

        /// <summary>
        /// Function unlock transactions in case they are locked due to unexpected situation.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void UnlockTransactions()
        {
            try
            {
                BL.Equipment.EquipmentUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Functions

        #region Form Events

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.View;
                this.CallForm();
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
                this.operation = OperationEnum.Create;
                this.CallForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Edit;
                this.CallForm();
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Equipment.EquipmentUpdateLockedFlag(this.id, false);
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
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

        private void EquipmentListForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();                

                this.cboGroup_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void EquipmentListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        this.ClearFilters();
                        break;

                    case Keys.Escape:
                        this.Close();                       
                        break;     
               
                    case Keys.Enter:
                        this.FillGrid();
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
       
        private void dgvCartList_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (this.handleFlag)
                {
                    this.handleFlag = false;
                    this.btnView.Focus();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvCartList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    this.handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }        

        private void dgvEquipmentList_CellMouseDoubleClick(object sender, 
            DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    this.btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboGroup_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                BL.Equipment.FillCategoryCombo(this.cboCategory, true, SelectAllEnum.All
                    , VC.ToInt32(this.cboGroup.SelectedValue));

                this.cboCategory_SelectionChangeCommitted(sender, e);

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCategory_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.cboCategory.Text != "<" + SelectAllEnum.All.ToString() + ">")
                {
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.All
                        , VC.ToInt32(this.cboGroup.SelectedValue)
                        , VC.ToInt32(this.cboCategory.SelectedValue));
                }
                else
                {
                    BL.Equipment.FillTypeCombo(this.cboType, true, SelectAllEnum.All, 0, 0);
                }

                this.FillGrid();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboType_SelectionChangeCommitted(object sender, EventArgs e)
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

        private void cboVendor_SelectionChangeCommitted(object sender, EventArgs e)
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

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Events
    }
}