using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
using Entities;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Reflection;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// CartsForm.cs - File name : fThis class file is the code behind file for 
    /// CartsForm, which is used to display Carts.
    /// This form will also allow user Create, Edit Carts
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 12/06/2010(MM/dd/yyyy)
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class CartListForm : BaseForm
    {
        #region Private variables

        private OperationEnum operation;
        private int selectedIndex;
        private DialogResult drResult;
        private bool handleFlag;
        private bool enterFlag = false;
        private bool downFlag = false;
        private int id;
        private int humanReadableCartID;
        private string menuName;
        private bool cartNotExitsFlag = false;
        private bool ascendingFlag = true;
        private string sortOrder = string.Empty;
        private DataTable dtCart;
        private CartStatusEnum cartStatusEnum;
        #endregion Private variables

        #region Constructors

        public CartListForm()
        {
            InitializeComponent();
        }

        public CartListForm(string menu)
        {
            InitializeComponent();
            menuName = menu.Replace("&&", "&");
            this.dtCart = new DataTable(); 
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Functions calls LaundryItemsCreateEditDeleteForm 
        /// for Create, update, view functionality as per the operation provided
        /// </summary>
        /// <param name="operation"></param>
        private void CallForm(OperationEnum operation)
        {
            // Get id of selected record and set Id property of LaundryItemsCreateEditDeleteForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            id = 0;
            if (dgvCartList.SelectedRows.Count > 0)
            {
                id = Convert.ToInt32(dgvCartList.SelectedRows[0].Cells["ID"].Value);
                selectedIndex = Convert.ToInt32(dgvCartList.SelectedRows[0].Index);
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    CartCreateForm objManageCartsAForm = new CartCreateForm(
                        operation, this.Text.Trim());
                    if (cartNotExitsFlag)
                    {
                        if (!string.IsNullOrEmpty(this.txtHumanReadableCartIDLookup.Text.Trim()))
                        {
                            objManageCartsAForm.HumanReadableCartID =
                                VC.ToInt32(this.txtHumanReadableCartIDLookup.Text.Trim());
                        }
                    }
                    else
                    {
                        objManageCartsAForm.HumanReadableCartID = 0;
                    }

                    objManageCartsAForm.ShowDialog();
                    drResult = objManageCartsAForm.DrResult;
                    id = objManageCartsAForm.ID;

                    if (id != 0)
                    {
                        //Added by Yogesh 6-June-2019 if any new cart get created , it should added into datagrid.
                        this.Cursor = Cursors.WaitCursor;
                        dtCart.Rows.Clear();
                        AddIntoGrid();
                        this.Cursor = Cursors.Default;
                    }
                    break;

                case OperationEnum.Edit:
                    if (dgvCartList.Rows.Count > 0)
                    {
                        if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Cart
                            , Convert.ToInt32(
                            dgvCartList.SelectedRows[0].Cells["HumanRedableCartID"].Value)))
                        {
                            CartCreateForm objManageCartsMForm = new CartCreateForm(
                                operation, this.Text.Trim());
                            objManageCartsMForm.ID = id;
                            objManageCartsMForm.MachineReadableCartID =
                                Convert.ToString(
                                dgvCartList.SelectedRows[0].Cells["MachineRedableCartID"].Value);
                            ////Added by Ravi K on 04th Oct 2013 to display the barcode value for
                            ////the cart when cart create form openede in edit mode.
                            //objManageCartsMForm.CartBarcodeAssetTag = Convert.ToString(
                            //    dgvCartList.SelectedRows[0].Cells["AssetTag"].Value);
                            objManageCartsMForm.ShowDialog();
                            drResult = objManageCartsMForm.DrResult;
                            id = objManageCartsMForm.ID;

                            // Reset transaction flag
                            BL.Cart.CartUpdateLockedFlag(
                                Convert.ToInt32(
                                dgvCartList.SelectedRows[0].Cells["HumanRedableCartID"].Value)
                                , false);

                            UpdateGrid();
                        }
                    }
                    break;

                default:
                    if (dgvCartList.Rows.Count > 0)
                    {
                        CartCreateForm objManageCartsMForm = new CartCreateForm(
                            operation, this.Text.Trim());
                        objManageCartsMForm.DisableInViewMode();
                        objManageCartsMForm.ID = id;
                        objManageCartsMForm.ShowDialog();
                    }
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void AddIntoGrid()
        {
            ClearFilters();
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// </summary>
        /// <param name="objLaundryItemCategoryAdd"></param>
        private void UpdateGrid()
        {
            FillGrid("HumanRedableCartID", false);
        }

        /// <summary>
        /// Function generates filter string to fill list
        /// Created By  : Suvarna S.    Date : 16-Nov-2011
        /// Modified By : ravi k        Date : 09th Apr 2014
        /// Mod Reason  : Implemented stringbuilder in the place of
        ///               to improve the speed of the data filters.
        /// </summary>
        /// <returns>filer string</returns>
        private string GetFilterString()
        {
            StringBuilder filter = new StringBuilder();

            if (!string.IsNullOrEmpty(txtHumanReadableCartIDLookup.Text.Trim()))
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND HumanRedableCartID = " +
                        txtHumanReadableCartIDLookup.Text.Trim().Replace("'", "''"));
                }
                else
                {
                    filter.Append("HumanRedableCartID = " +
                        txtHumanReadableCartIDLookup.Text.Trim().Replace("'", "''"));
                }
            }

            if ((this.cboRFID.SelectedIndex != 0) && (this.cboRFID.SelectedIndex != -1))
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    if (this.cboRFID.SelectedIndex == 1)
                    {
                        filter.Append(" AND MachineRedableCartID <> ''");
                    }
                    else
                    {
                        filter.Append(" AND MachineRedableCartID = ''");
                    }
                }
                else
                {
                    if (this.cboRFID.SelectedIndex == 1)
                    {
                        filter.Append("MachineRedableCartID <> ''");
                    }
                    else
                    {
                        filter.Append("MachineRedableCartID = ''");
                    }
                }
            }

            if (cboLocation.SelectedIndex != 0)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND CurrentLocation = " + (cboLocation.SelectedValue));
                }
                else
                {
                    filter.Append("CurrentLocation = " + (cboLocation.SelectedValue));
                }
            }

            if (cboMaintenanceHold.SelectedIndex == 1)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND IsMaintenanceHold = false");
                }
                else
                {
                    filter.Append("IsMaintenanceHold = false");
                }
            }
            else if (cboMaintenanceHold.SelectedIndex == 2)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND IsMaintenanceHold = true");
                }
                else
                {
                    filter.Append("IsMaintenanceHold = true");
                }
            }

            if (cboColor.SelectedIndex != 0)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND Color = '" + cboColor.Text.Trim().Replace("'", "''") + "'");
                }
                else
                {
                    filter.Append("Color = '" + cboColor.Text.Trim().Replace("'", "''") + "'");
                }
            }

            if (cboHangerBar.SelectedIndex != 0)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    if (cboHangerBar.SelectedIndex == 1)
                    {
                        filter.Append(" AND HangerBar = false");
                    }
                    else
                    {
                        filter.Append(" AND HangerBar = true");
                    }
                }
                else
                {
                    if (cboHangerBar.SelectedIndex == 1)
                    {
                        filter.Append("HangerBar = false");
                    }
                    else
                    {
                        filter.Append("HangerBar = true");
                    }
                }
            }

            if (cboSize.SelectedIndex != 0)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND Size = " + (cboSize.SelectedValue));
                }
                else
                {
                    filter.Append("Size = " + (cboSize.SelectedValue));
                }
            }

            if (cboSwivelQty.SelectedIndex != 0)
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    filter.Append(" AND SwivelQuantity = " + (cboSwivelQty.Text));
                }
                else
                {
                    filter.Append("SwivelQuantity = " + (cboSwivelQty.Text));
                }
            }

            //written by Ravi K on 07th Oct 2013 to provide the filter for the
            //barcode asset tag in the filter settings.
            if ((this.cboBarcodeStatus.SelectedIndex != 0) && (this.cboBarcodeStatus.SelectedIndex != -1))
            {
                if (!string.IsNullOrEmpty(VC.ToString(filter)))
                {
                    if (this.cboBarcodeStatus.SelectedIndex == 1)
                    {
                        filter.Append(" AND AssetTag <> ''");
                    }
                    else
                    {
                        filter.Append(" AND AssetTag = ''");
                    }
                }
                else
                {
                    if (this.cboBarcodeStatus.SelectedIndex == 1)
                    {
                        filter.Append("AssetTag <> ''");
                    }
                    else
                    {
                        filter.Append("AssetTag = ''");
                    }
                }
            }

            return VC.ToString(filter);
        }


        private void CopyDataRow(DataRow sourceRow, DataRow targetRow)
        {
            foreach (DataColumn column in dtCart.Columns)
            {
                targetRow[column.ColumnName] = sourceRow[column.ColumnName];
            }
        }

        private void SetDataTableColumns()
        {
            if (!dtCart.Columns.Contains("RowNumber"))
            {
                dtCart.Columns.Add("RowNumber", typeof(int));
                dtCart.Columns.Add("SizeNew", typeof(string));
                dtCart.Columns.Add("HangerBarNew", typeof(string));
            }
        }


        private DataTable OrderDataTable(DataTable dataTable, string orderByColumnName, bool orderbySeq)
        {
            DataView dvSort = dataTable.DefaultView;

            if (orderbySeq)
            {
                dvSort.Sort = orderByColumnName + " ASC";
            }
            else
            {
                dvSort.Sort = orderByColumnName + " DESC";
            }

            return dvSort.ToTable();
        }


        private void PopulateDataGridView(DataTable dataTable)
        {
            int j = 0;
            int rowNumber = 1;

            foreach (DataRow row in dataTable.Rows)
            {
                dgvCartList.Rows.Add();
                dgvCartList.Rows[j].Cells["RowNumber"].Value = rowNumber;
          
                
                    if (VC.ToString(row["ID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                        if (VC.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = VC.ToInt32(dgvCartList.Rows[j].Index);
                        }
                    }

                    if (row["HumanRedableCartID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value =
                            VC.ToInt32(row["HumanRedableCartID"]);
                    }

                    if (row["SwivelQuantity"] != null)
                    {
                        dgvCartList.Rows[j].Cells["SwivelQuantity"].Value =
                            VC.ToString(row["SwivelQuantity"]);
                    }

                    if (row["Color"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Color"].Value =
                            VC.ToString(row["Color"]);
                    }

                    if ((!string.IsNullOrEmpty(Convert.ToString(row["ColorVisual"])))
                       && (Convert.ToString(row["ColorVisual"]) != "<" +
                       Convert.ToString(Enums.SelectAllEnum.Unknown) + ">"))
                    {
                        System.Drawing.Color clr = System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColor(row["ColorVisual"].ToString()));
                        this.dgvCartList.Rows[j].Cells["Color"].Style.BackColor = clr;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.BackColor = clr;

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColorContras(
                           Classes.Common.ToHexColor(row["ColorVisual"].ToString())));
                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                            Color.White : Color.Black);
                        this.dgvCartList.Rows[j].Cells["Color"].Style.ForeColor = foreColor;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.ForeColor = foreColor;
                    }

                    if (row["DateTareWeightVerified"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DateTareWeightVerified"].Value =
                            Convert.ToDateTime(
                            VC.ToString(row["DateTareWeightVerified"])).ToString("MM/dd/yyyy");
                    }

                    if (row["DateInspected"] != null)
                    {
                        if (Convert.ToDateTime(row["DateInspected"]) != DateTime.MinValue)
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value =
                                Convert.ToDateTime(
                                VC.ToString(row["DateInspected"])).ToShortDateString();
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value = "          ";
                        }
                    }

                    if (row["TareWeight"] != null)
                    {
                        dgvCartList.Rows[j].Cells["TareWeight"].Value = row["TareWeight"];
                        //VC.ToString(row["TareWeight"]);
                    }

                    if (row["Size"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Size"].Value = row["SizeNew"];
                        //BL.Size.GetSize(VC.ToInt32(row["Size"]));
                    }

                    if (row["HangerBar"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HangerBar"].Value = row["HangerBarNew"];

                        //if (Convert.ToBoolean(row["HangerBar"]))
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.Yes;
                        //}
                        //else
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.No;
                        //}
                    }

                    if (row["Location"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Location"].Value =
                            VC.ToString(row["Location"]);

                    }

                    if (row["IsMaintenanceHold"] != null)
                    {
                        if (Convert.ToBoolean(row["IsMaintenanceHold"]))
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "Yes";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "No";
                        }
                    }

                    if ((row["CustomerID"] != null) &&
                        (Convert.ToString(row["CustomerID"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CustomerID"].Value =
                            VC.ToString(row["CustomerID"]);
                        dgvCartList.Rows[j].Cells["CustomerName"].Value =
                            BL.Customer.GetCustomerName(Convert.ToInt32(
                            VC.ToString(row["CustomerID"])));
                    }

                    if ((row["CurrentLocation"] != null) &&
                        (Convert.ToString(row["CurrentLocation"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                            VC.ToString(row["CurrentLocationName"]);

                        //Added by Umesh on 26/10/2023 for showing the customer location as To customer
                        dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                            BL.CartLocation.GetRecentLocationOfCart(VC.ToInt32(row["HumanRedableCartID"]));

                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                    {
                        dgvCartList.Rows[j].Cells["Created"].Value =
                            VC.ToString(row["Created"]);
                        //Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Modified"])))
                    {
                        dgvCartList.Rows[j].Cells["Modified"].Value =
                            VC.ToString(row["Modified"]);
                        //Convert.ToDateTime(VC.ToString(row["Modified"])).ToString("yyyy/MM/dd");
                    }

                    if (row["Notes"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Notes"].Value = VC.ToString(row["Notes"]);
                    }

                    if (row["MaintenanceRequsetedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceRequsetedDate"].Value =
                            VC.ToString(row["MaintenanceRequsetedDate"]);
                    }

                    if (row["MaintenanceCompletedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceCompletedDate"].Value =
                            VC.ToString(row["MaintenanceCompletedDate"]);
                    }
                    if (row["LocationChangedTo"] != null)
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedTo"].Value =
                            VC.ToString(row["LocationChangedTo"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["LocationChangedDate"])))
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedDate"].Value =
                            Convert.ToDateTime(VC.ToString(row["LocationChangedDate"])).
                            ToString("yyyy/MM/dd H:mm");
                    }

                    if (row["DeliveryManifestID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DeliveryManifestID"].Value =
                            VC.ToString(row["DeliveryManifestID"]);
                    }

                    if (row["ManifestType"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestType"].Value =
                            VC.ToString(row["ManifestType"]);
                    }

                    if (row["ManifestDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestDate"].Value =
                            VC.ToString(row["ManifestDate"]);
                    }

                    if (VC.ToString(row["IsDeleted"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["IsDeleted"].Value =
                            VC.ToString(row["IsDeleted"]);
                    }

                    if (VC.ToString(row["MachineRedableCartID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["MachineRedableCartID"].Value =
                            VC.ToString(row["MachineRedableCartID"]);
                    }

                    if (row["IsBranded"] != null)
                    {
                        if (VC.ToString(row["IsBranded"]) == "False")
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "No";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "Yes";
                        }
                    }

                    //Added By Ravi for the AssetTag/Barcode Column
                    if (VC.ToString(row["AssetTag"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["AssetTag"].Value =
                            VC.ToString(row["AssetTag"]);
                    }

                    if (VC.ToString(row["LinenMaster"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["LinenMaster"].Value =
                            VC.ToString(row["LinenMaster"]);
                    }

                    this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dgvCartList.Rows[j].Cells["ID"].Value.ToString()), dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value.ToString());

                    if (this.cartStatusEnum == CartStatusEnum.RETIRED)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.Pink;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.SOLD)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        Color pastelGreen = Color.FromArgb(204, 255, 204);
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = pastelGreen;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.ONLOAN)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.RoyalBlue;
                    }


                    j++;
                    rowNumber++;
                }
               
        }


        /// <summary>
        /// Function fills DataGridView.
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Added filter for RFID.
        /// Modified By : Ravi K.    Date : 26-Dec-2012
        /// Mod Reason  : Added Filter for AssetTag/Barcode
        /// Modified By : Ravi K.    Date : 01-Feb-2013
        /// Mod Reason  : Changed the Format for LocationchangedDate
        ///               to display the format in 24 hr format
        /// Modified by : Ravi K        Date:26th Apr 2013
        /// Modified by : Umesh W  Date : 17/11/2023
        /// Mod Reason  : optimising the code for better readability. old version is commented at the bottom
        /// Remarks     :  As per the concern rasied 
        ///              for the Timing Dispalyed in the M.R.Location Changed Date by 12 hrs off               
        /// </summary>
        //private void FillGrid(string orderByColumnName, bool orderbySeq)
        //{
        //    // Create filter string
        //    string filter = this.GetFilterString();

        //    // Get Cart data
        //    List<vwCart> objCart = BL.Cart.vwCartSelect();
        //    dtCart = Classes.Common.ListToDataTable(objCart);

        //    double totalRowCount = dtCart.Rows.Count;

        //    DataView dvFilter = dtCart.DefaultView;
        //    dvFilter.RowFilter = VC.ToString(filter);
        //    dtCart = dvFilter.ToTable();


        //    // Get carts only having dupliate transponder codes
        //    if (this.cboTransponderCode.SelectedIndex == 1)
        //    {
        //        DataTable dtNewCart = dtCart.Clone();

        //        foreach (DataRow dtRow in dtCart.Rows)
        //        {

        //            DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
        //                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");


        //            if (findRows.Length > 1)
        //            {
        //                DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
        //                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");
                        
        //                if (findRowInNewTable.Length == 0)
        //                {

        //                    DataRow row = dtNewCart.NewRow();
        //                    CopyDataRow(dtRow, row);
        //                    dtNewCart.Rows.Add(row);
                            
        //                }
        //            }
        //        }

        //        dtCart = dtNewCart;
        //    }


        //    double filteredRowCount = dtCart.Rows.Count;
        //    double percentage = totalRowCount > 0 ? Math.Round(filteredRowCount / totalRowCount * 100) : 0;

        //    lblRowsOutOf.Text = String.Format("Displaying {0} rows out of {1} ({2}%)", filteredRowCount, totalRowCount, percentage);


        //    dgvCartList.Rows.Clear();

        //    if (dtCart.Rows.Count > 0)
        //    {
        //        SetDataTableColumns();

        //        dtCart = OrderDataTable(dtCart, orderByColumnName, orderbySeq);

        //        PopulateDataGridView(dtCart);
        //    }
        //    else
        //    {
        //        cartNotExitsFlag = true;
        //        humanReadableCartID = VC.ToInt32(txtHumanReadableCartIDLookup.Text.Trim());
        //    }
        //}

        /// <summary>
        /// Modified By: Ravi K     Date: 26th Dec 2012
        /// Remarks: Added width for the AssetTag/Barcode Column
        ///  Function does the settings for DataGridView
        /// </summary>
        private void SetGrid()
        {
            dgvCartList.Columns["ID"].Visible = false;
            dgvCartList.Columns["Location"].Visible = false;
            dgvCartList.Columns["CustomerID"].Visible = false;
            dgvCartList.Columns["Notes"].Visible = false;
            dgvCartList.Columns["MaintenanceRequsetedDate"].Visible = false;
            dgvCartList.Columns["MaintenanceCompletedDate"].Visible = false;
            dgvCartList.Columns["LocationChangedTo"].Visible = false;
            dgvCartList.Columns["DeliveryManifestID"].Visible = false;
            dgvCartList.Columns["ManifestType"].Visible = false;
            dgvCartList.Columns["ManifestDate"].Visible = false;
            dgvCartList.Columns["IsDeleted"].Visible = false;
            dgvCartList.Columns["CustomerName"].Visible = false;
            dgvCartList.Columns["DateTareWeightVerified"].Visible = false;
            dgvCartList.Columns["DateInspected"].Visible = false;
            dgvCartList.Columns["MachineRedableCartID"].Visible = false;

            dgvCartList.Columns["RowNumber"].DisplayIndex = 0;
            dgvCartList.Columns["HumanRedableCartID"].DisplayIndex = 1;
            dgvCartList.Columns["AssetTag"].DisplayIndex = 3;
            dgvCartList.Columns["LinenMaster"].DisplayIndex = 4;
            dgvCartList.Columns["Color"].DisplayIndex = 2;
            dgvCartList.Columns["TareWeight"].DisplayIndex = 5;
            dgvCartList.Columns["LocationChangedDate"].DisplayIndex = 6;
            dgvCartList.Columns["CurrentLocationName"].DisplayIndex = 7;
            dgvCartList.Columns["Size"].DisplayIndex = 8;
            dgvCartList.Columns["HangerBar"].DisplayIndex = 9;
            dgvCartList.Columns["SwivelQuantity"].DisplayIndex = 10;
            dgvCartList.Columns["IsBranded"].DisplayIndex = 11;

            dgvCartList.Columns["RowNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["HumanRedableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["MachineRedableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["LinenMaster"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["SwivelQuantity"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvCartList.Columns["Color"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvCartList.Columns["DateTareWeightVerified"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["DateInspected"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["TareWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvCartList.Columns["Size"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["HangerBar"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvCartList.Columns["CustomerName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCartList.Columns["CurrentLocationName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            dgvCartList.Columns["Created"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["Modified"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["IsBranded"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgvCartList.Columns["IsMaintenanceHold"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCartList.Columns["RowNumber"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["HumanRedableCartID"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["MachineRedableCartID"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["LinenMaster"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["SwivelQuantity"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["DateTareWeightVerified"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["DateInspected"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["TareWeight"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["Size"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["HangerBar"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["Created"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["Modified"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["IsBranded"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            dgvCartList.Columns["IsMaintenanceHold"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            dgvCartList.Columns["RowNumber"].Width = ((dgvCartList.Width * 4) / 100);
            dgvCartList.Columns["HumanRedableCartID"].Width = ((dgvCartList.Width * 6) / 100);
            dgvCartList.Columns["MachineRedableCartID"].Width = ((dgvCartList.Width * 7) / 100);
            dgvCartList.Columns["SwivelQuantity"].Width = ((dgvCartList.Width * 5) / 100);
            dgvCartList.Columns["Color"].Width = ((dgvCartList.Width * 8) / 100);
            dgvCartList.Columns["DateTareWeightVerified"].Width = ((dgvCartList.Width * 8) / 100);
            dgvCartList.Columns["DateInspected"].Width = ((dgvCartList.Width * 7) / 100);
            dgvCartList.Columns["TareWeight"].Width = ((dgvCartList.Width * 5) / 100);
            dgvCartList.Columns["Size"].Width = ((dgvCartList.Width * 6) / 100);
            dgvCartList.Columns["HangerBar"].Width = ((dgvCartList.Width * 6) / 100);
            dgvCartList.Columns["CurrentLocationName"].Width = ((dgvCartList.Width * 11) / 100);
            dgvCartList.Columns["Created"].Width = ((dgvCartList.Width * 7) / 100);
            dgvCartList.Columns["Modified"].Width = ((dgvCartList.Width * 7) / 100);
            dgvCartList.Columns["IsBranded"].Width = ((dgvCartList.Width * 6) / 100);
            dgvCartList.Columns["IsMaintenanceHold"].Width = ((dgvCartList.Width * 7) / 100);
            dgvCartList.Columns["LocationChangedDate"].Width = ((dgvCartList.Width * 12) / 100);
            dgvCartList.Columns["AssetTag"].Width = ((dgvCartList.Width * 6) / 100);
            dgvCartList.Columns["LinenMaster"].Width = ((dgvCartList.Width * 10) / 100);

            if (dgvCartList.Rows.Count > 0)
            {
                //dgvCartList.SortOrder.Equals(SortOrder.Descending);                
                dgvCartList.Rows[selectedIndex].Selected = true;
                dgvCartList.Rows[selectedIndex].Cells["HumanRedableCartID"].Selected = true;
            }
            dgvCartList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvCartList.ScrollBars = ScrollBars.Both;
        }

        /// <summary>
        /// Funtion to clear filters.
        /// </summary>
        private void ClearFilters()
        {
            txtHumanReadableCartIDLookup.Text = string.Empty;
            cboLocation.SelectedIndex = 0;
            cboHangerBar.SelectedIndex = 0;
            cboColor.SelectedIndex = 0;
            cboMaintenanceHold.SelectedIndex = 0;
            FillGrid("HumanRedableCartID", false);
        }

        /// <summary>
        /// Function gets user permissions for logged in user and sets rights
        /// Created By  : Suvarna S.    Date : 06-Apr-2011
        /// Modified By :               Date :
        /// </summary>
        private void SetUserPermissions()
        {
            // Get user permissions
            DataTable dtUserPermissions = Classes.AccessPermission.UserPermissions(
                TenderCareInformationSystemForm.UserID, 3);

            if ((dtUserPermissions != null) && (dtUserPermissions.Rows.Count > 0))
            {
                switch (Convert.ToInt32(dtUserPermissions.Rows[0]["RightID"]))
                {
                    case 1:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = false;
                        this.btnEdit.Enabled = false;
                        this.btnClose.Enabled = true;
                        break;

                    case 2:
                        this.btnView.Enabled = false;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnClose.Enabled = true;
                        break;

                    case 3:
                        this.btnView.Enabled = true;
                        this.btnCreate.Enabled = true;
                        this.btnEdit.Enabled = true;
                        this.btnClose.Enabled = true;
                        break;

                    default:
                        break;
                }
            }
            else
            {
                if (TenderCareInformationSystemForm.UserID != 1)
                {
                    this.btnView.Enabled = false;
                    this.btnCreate.Enabled = false;
                    this.btnEdit.Enabled = false;
                    this.btnClose.Enabled = true;
                }
                else
                {
                    this.btnView.Enabled = true;
                    this.btnCreate.Enabled = true;
                    this.btnEdit.Enabled = true;
                    this.btnClose.Enabled = true;
                }
            }
        }

        #endregion Functions

        #region Form Load and Button Click Functions

        /// <summary>
        /// As soon as form loads set caption for the form
        /// Also set combobox selected index to 0 if item count > 0
        /// Fill DataGridView
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>     
        private void OnFormLoad()
        {
            this.Text = Classes.Common.FormCaption(menuName + "\\" + Text);

            this.SetUserPermissions();

            operation = OperationEnum.View;

            if (cboSwivelQty.Items.Count > 0)
            {
                cboSwivelQty.SelectedIndex = 0;
            }

            BL.Cart.FillColorComboBox(cboColor, true, SelectAllEnum.All);
            BL.Size.FillSizeComboBox(cboSize, true, SelectAllEnum.All);
            BL.Cart.FillCartLocationCombo(cboLocation, true, SelectAllEnum.All);
            BL.Common.FillYesNoComboBox(cboMaintenanceHold, true, SelectAllEnum.All);
            BL.Common.FillYesNoComboBox(cboHangerBar, true, SelectAllEnum.All);

            if (dgvCartList.Rows.Count == 0)
            {
                dgvCartList.Columns.Add("RowNumber", "Seq. #");
                dgvCartList.Columns.Add("ID", "ID");
                dgvCartList.Columns.Add("HumanRedableCartID", "Human Readable Cart ID #");
                dgvCartList.Columns.Add("AssetTag", "TCIS Barcode");
                dgvCartList.Columns.Add("LinenMaster", "LinenMaster Barcode");
                dgvCartList.Columns.Add("TareWeight", "Tare Wt.");
                dgvCartList.Columns.Add("SwivelQuantity", "Swivel Qty.");
                dgvCartList.Columns.Add("Color", "Color");
                dgvCartList.Columns.Add("DateTareWeightVerified", "Date Tare Wt. Verified");
                dgvCartList.Columns.Add("DateInspected", "Date Inspected");
                dgvCartList.Columns.Add("Size", "Size");
                dgvCartList.Columns.Add("HangerBar", "Hanger Bar");
                dgvCartList.Columns.Add("Location", "Location");
                dgvCartList.Columns.Add("IsMaintenanceHold", "Maintenance Hold");
                dgvCartList.Columns.Add("CustomerID", "Customer ID");
                dgvCartList.Columns.Add("MachineRedableCartID", "RFID");
                dgvCartList.Columns.Add("Notes", "Notes");
                dgvCartList.Columns.Add("MaintenanceRequsetedDate", "Maintenance Requseted Date");
                dgvCartList.Columns.Add("MaintenanceCompletedDate", "Maintenance Completed Date");
                dgvCartList.Columns.Add("LocationChangedTo", "Location Changed To");
                dgvCartList.Columns.Add("LocationChangedDate", "Most-recent Location Change");
                dgvCartList.Columns.Add("DeliveryManifestID", "Delivery Manifest ID");
                dgvCartList.Columns.Add("ManifestType", "Manifest Type");
                dgvCartList.Columns.Add("ManifestDate", "Manifest Date");
                dgvCartList.Columns.Add("IsDeleted", "Is Deleted");
                dgvCartList.Columns.Add("CustomerName", "Primary Customer");
                dgvCartList.Columns.Add("CurrentLocationName", "Location");
                dgvCartList.Columns.Add("IsBranded", "Branded");
                dgvCartList.Columns.Add("Created", "Created");
                dgvCartList.Columns.Add("Modified", "Modified");

                dgvCartList.Columns["Created"].ValueType = typeof(DateTime);
                dgvCartList.Columns["Modified"].ValueType = typeof(DateTime);
                dgvCartList.Columns["LocationChangedDate"].ValueType = typeof(DateTime);
                dgvCartList.Columns["RowNumber"].ValueType = typeof(Int32);
                dgvCartList.Columns["TareWeight"].ValueType = typeof(Int32);
            }
            FillGrid("HumanRedableCartID", false);
            //commented by Ravi K on 26th Jun 2013 as Richard wants the focus to be in the List
            //this.txtHumanReadableCartIDLookup.Select();
            this.dgvCartList.Select();

            this.cboRFID.SelectedIndex = 0;
            this.cboTransponderCode.SelectedIndex = 0;
            this.cboBarcodeStatus.SelectedIndex = 0;
            this.cboCartStatus.SelectedIndex = 0;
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
                BL.Cart.CartUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        #endregion Form Load and Button Click Functions

        #region Form Events

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.View;
                CallForm(operation);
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
                operation = OperationEnum.Create;
                CallForm(operation);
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
                operation = OperationEnum.Edit;
                CallForm(operation);
            }
            catch (Exception ex)
            {
                // Reset transaction flag
                BL.Cart.CartUpdateLockedFlag(
                    Convert.ToInt32(dgvCartList.SelectedRows[0].Cells["HumanRedableCartID"].Value)
                    , false);

                Classes.Common.DisplayError(ex);
            }
        }

        private void ManageCartsForm_Load(object sender, EventArgs e)
        {
            try
            {
                OnFormLoad();
            }
            catch (Exception ex)
            {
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

        /// <summary>
        /// Form keydown code. 
        /// F4 - Clear filters 
        /// Escape - Decide whether to close the form
        /// Enter - Refresh Grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CartListForm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                switch (e.KeyCode)
                {
                    case Keys.F4:
                        ClearFilters();
                        break;

                    case Keys.Escape:
                        if (
                            ((!string.IsNullOrEmpty(VC.ToString(
                            (CustomControls.CustomBaseLookupTextBox)(txtHumanReadableCartIDLookup))))
                        && ((CustomControls.CustomBaseLookupTextBox)
                        (txtHumanReadableCartIDLookup)).IsDropDownPopulated == false)
                            )
                        {
                            this.Close();
                        }
                        break;

                    case Keys.Down:
                        downFlag = true;
                        break;

                    case Keys.Enter:
                        enterFlag = true;
                        if (handleFlag)
                        {
                            FillGrid("HumanRedableCartID", false);
                        }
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
                if (handleFlag)
                {
                    handleFlag = false;
                    btnView.Focus();
                }
            }
            catch (Exception)
            {
                // No need to show this exception as this wil occure on every keypress
                // Classes.Common.DisplayError(ex);
            }
        }

        private void dgvCartList_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    handleFlag = true;
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtHumanReadableCartIDLookup_LookupRecordSelected(
            CustomControls.LookupRecordSelectedEventArgs e)
        {
            try
            {
                if ((enterFlag) && (downFlag))
                {
                    dgvCartList.Focus();
                    txtHumanReadableCartIDLookup.Text = VC.ToString(e.Row[1]);
                    enterFlag = false;
                    downFlag = false;
                    txtHumanReadableCartIDLookup.Focus();
                }
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        
        private void cboLocation_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtHumanReadableCartIDLookup_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    FillGrid("HumanRedableCartID", false);
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvCartList_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboRFID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboTransponderCode_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        int preservedColumnIndex = 0;

        /// <summary>
        /// Modified By: Ravi K     Date: 26th Jun 2013
        /// Remarks: changed the ascending flag to false in the condition
        ///          preservedColumnIndex !=ColumnIndex
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvCartList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1)
                {
                    string columnName = dgvCartList.Columns[e.ColumnIndex].Name;

                    if (preservedColumnIndex != e.ColumnIndex)
                    {
                        this.ascendingFlag = false;
                    }

                    if (!this.ascendingFlag)
                    {
                        this.FillGrid(columnName, false);
                        this.ascendingFlag = true;
                    }
                    else
                    {
                        this.FillGrid(columnName, true);
                        this.ascendingFlag = false;
                    }

                    this.preservedColumnIndex = e.ColumnIndex;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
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

        private void cboBarcodeStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        ///// <summary>
        ///// Function fills DataGridView.
        ///// Modified By : Suvarna S.    Date : 20-Ict-2011
        ///// Mod Reason  : Added filter for RFID.
        ///// Modified By : Ravi K.    Date : 26-Dec-2012
        ///// Mod Reason  : Added Filter for AssetTag/Barcode
        ///// Modified By : Ravi K.    Date : 01-Feb-2013
        ///// Mod Reason  : Changed the Format for LocationchangedDate
        /////               to display the format in 24 hr format
        ///// Modified by : Ravi K        Date:26th Apr 2013
        ///// Remarks     :  As per the concern rasied 
        /////              for the Timing Dispalyed in the M.R.Location Changed Date by 12 hrs off               
        ///// </summary>
        //private void FillGrid(string orderByColumnName, bool orderbySeq)
        //{
        //    // Create filter string
        //    string filter = this.GetFilterString();
           
        //    // Get Cart data
        //    List<vwCart> objCart = new List<vwCart>();
        //    objCart = BL.Cart.vwCartSelect();
        //    dtCart = Classes.Common.ListToDataTable(objCart);


        //    double totalRowCount = dtCart.Rows.Count;

        //    DataView dvFilter = dtCart.DefaultView;
        //    //// Create filter string
        //    //string filter = this.GetFilterString();

        //    dvFilter.RowFilter = VC.ToString(filter);
        //    dtCart = dvFilter.ToTable();

        //    #region Get carts only having dupliate transponder codes
        //    // Get carts only having dupliate transponder codes
        //    if (this.cboTransponderCode.SelectedIndex == 1)
        //    {
        //        DataTable dtNewCart = dtCart.Clone();

        //        foreach (DataRow dtRow in dtCart.Rows)
        //        {
        //            DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
        //            dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString();
        //            dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();


        //            DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
        //                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

        //            //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

        //            if (findRows.Length > 1)
        //            {
        //                DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
        //                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

        //                if (findRowInNewTable.Length == 0)
        //                {
        //                    DataRow row = dtNewCart.NewRow();

        //                    row["ID"] = dtRow["ID"];
        //                    row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
        //                    row["LinenMaster"] = dtRow["LinenMaster"];
        //                    row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
        //                    row["DateInService"] = dtRow["DateInService"];
        //                    row["DateOutOfService"] = dtRow["DateOutOfService"];
        //                    row["SwivelQuantity"] = dtRow["SwivelQuantity"];
        //                    row["Color"] = dtRow["Color"];
        //                    row["ColorVisual"] = dtRow["ColorVisual"];
        //                    row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
        //                    row["DateInspected"] = dtRow["DateInspected"];
        //                    row["TareWeight"] = dtRow["TareWeight"];
        //                    row["Size"] = dtRow["Size"];
        //                    row["HangerBar"] = dtRow["HangerBar"];
        //                    row["Location"] = dtRow["Location"];
        //                    row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
        //                    row["CustomerID"] = dtRow["CustomerID"];
        //                    row["CustomerName"] = dtRow["CustomerName"];
        //                    row["Created"] = dtRow["Created"];
        //                    row["Modified"] = dtRow["Modified"];
        //                    row["Notes"] = dtRow["Notes"];
        //                    row["Manufacturer"] = dtRow["Manufacturer"];
        //                    row["ModelNo"] = dtRow["ModelNo"];
        //                    row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
        //                    row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
        //                    row["LocationChangedTo"] = dtRow["LocationChangedTo"];
        //                    row["LocationChangedDate"] = dtRow["LocationChangedDate"];
        //                    row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
        //                    row["ManifestType"] = dtRow["ManifestType"];
        //                    row["ManifestDate"] = dtRow["ManifestDate"];
        //                    row["IsDeleted"] = dtRow["IsDeleted"];
        //                    row["IsLocked"] = dtRow["IsLocked"];
        //                    row["CurrentLocation"] = dtRow["CurrentLocation"];
        //                    row["CurrentLocationName"] = dtRow["CurrentLocationName"];
        //                    row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
        //                    row["CreatedDate"] = dtRow["CreatedDate"];
        //                    row["ModifiedDate"] = dtRow["ModifiedDate"];
        //                    row["IsBranded"] = dtRow["IsBranded"];
        //                    row["AssetTag"] = dtRow["AssetTag"];
        //                    dtNewCart.Rows.Add(row);
        //                }
        //            }
        //        }

        //        dtCart = dtNewCart;
        //    }

        //    #endregion


        //    // Display label for DataGridView showing number of records in DataGridView
        //    double filteredRowCount = dtCart.Rows.Count;
        //    double percentage = 0;

        //    if (totalRowCount > 0)
        //    {
        //        percentage = filteredRowCount / totalRowCount * 100;
        //        percentage = Math.Round(percentage);
        //    }

        //    if (filteredRowCount > 1)
        //    {
        //        lblRowsOutOf.Text = "Displaying " + filteredRowCount +
        //            " rows out of " + totalRowCount + " (" + percentage + "%)";
        //    }
        //    else if (filteredRowCount == 1)
        //    {
        //        lblRowsOutOf.Text = "Displaying " + filteredRowCount +
        //            " row out of " + totalRowCount + " (" + percentage + "%)";
        //    }
        //    else
        //    {
        //        lblRowsOutOf.Text = "Displaying " + filteredRowCount +
        //            " rows out of " + totalRowCount + " (" + percentage + "%)";
        //    }

        //    dgvCartList.Rows.Clear();
        //    int count = dtCart.Rows.Count;

           
        //    if (count > 0)
        //    {
        //        int j = 0;
        //        selectedIndex = 0;
        //        int rowNumber = 1;

        //        AddMissingColumns(dtCart);

        //        foreach (DataRow dtRow in dtCart.Rows)
        //        {
        //            UpdateLocationDetails(dtRow);

        //            UpdateDateColumns(dtRow, "Modified");
        //            UpdateDateColumns(dtRow, "Created");
        //            UpdateDateColumns(dtRow, "LocationChangedDate");

        //            UpdateIntColumn(dtRow, "TareWeight");

        //            UpdateSizeColumn(dtRow);
        //            UpdateHangerBarColumn(dtRow);

        //            rowNumber++;
        //        }

        //        UpdateOrderByColumn(dtCart, ref orderByColumnName, orderbySeq);

        //        SetDataGridViewProperties(orderByColumnName, orderbySeq);

        //        AddRowNumberColumn(dtCart, rowNumber);

        //        PopulateDataGridView(dtCart, ref j);
        //    }
        //    else
        //    {
        //        this.cartNotExitsFlag = true;
        //        this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartIDLookup.Text.Trim());
        //    }
        //}

        private void UpdateIntColumn(DataRow dtRow, string columnName)
        {
         
            if (!string.IsNullOrEmpty(VC.ToString(dtRow[columnName])))
            {
                dtRow[columnName] = Convert.ToInt32(dtRow[columnName]);
            }
        }

        private void UpdateSizeColumn(DataRow dtRow)
        {
            if (!string.IsNullOrEmpty(VC.ToString(dtRow["Size"])))
            {
                dtRow["SizeNew"] = BL.Size.GetSize(VC.ToInt32(dtRow["Size"]));
            }
        }

        private void UpdateHangerBarColumn(DataRow dtRow)
        {
            if (!string.IsNullOrEmpty(VC.ToString(dtRow["HangerBar"])))
            {
                dtRow["HangerBarNew"] = Convert.ToBoolean(dtRow["HangerBar"]) ? "Yes" : "No";
            }
        }

        private void UpdateOrderByColumn(DataTable dtCart, ref string orderByColumnName, bool orderbySeq)
        {
            if (orderByColumnName == "Size")
            {
                orderByColumnName = "SizeNew";
            }
            else if (orderByColumnName == "HangerBar")
            {
                orderByColumnName = "HangerBarNew";
            }

            DataView dvSort = dtCart.DefaultView;
            dvSort.Sort = orderbySeq ? orderByColumnName + " ASC" : orderByColumnName + " DESC";
            dtCart = dvSort.ToTable();
        }

        private void SetDataGridViewProperties(string orderByColumnName, bool orderbySeq)
        {
            if (!orderbySeq)
            {
                dgvCartList.SortOrder.Equals(SortOrder.Descending);
            }
        }

        private void AddRowNumberColumn(DataTable dtCart, int rowNumber)
        {
            foreach (DataRow dtRow in dtCart.Rows)
            {
                dtRow["RowNumber"] = rowNumber;
                rowNumber++;
            }
        }

        private void UpdateDateColumns(DataRow dtRow, string columnName)
        {
            if (columnName == "LocationChangedDate")
            {
                //dtRow[columnName] = Convert.ToDateTime(VC.ToString(dtRow[columnName])).ToString("yyyy/MM/dd H:mm");
            }
            else
            {
                if (!string.IsNullOrEmpty(VC.ToString(dtRow[columnName])))
                {
                    dtRow[columnName] = Convert.ToDateTime(VC.ToString(dtRow[columnName])).ToString("yyyy/MM/dd");
                }

            }

        }

        private void AddMissingColumns(DataTable dtCart)
        {
            if (!(dtCart.Columns.Contains("RowNumber")))
            {
                dtCart.Columns.Add("RowNumber", typeof(int));
                dtCart.Columns.Add("SizeNew", typeof(string));
                dtCart.Columns.Add("HangerBarNew", typeof(string));
            }
        }

        private void UpdateLocationDetails(DataRow dtRow)
        {
            DataTable lastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));

            if (lastLocationDetails.Rows.Count > 0)
            {
                dtRow["Location"] = lastLocationDetails.Rows[0]["Location"].ToString();
                dtRow["LocationChangedDate"] = lastLocationDetails.Rows[0]["Date"].ToString();
            }
        }

        private void PopulateDataGridView(DataTable dtCart, ref int j)
        {
            foreach (DataRow row in dtCart.Rows)
            {
                dgvCartList.Rows.Add();


                dgvCartList.Rows[j].Cells["RowNumber"].Value = row["RowNumber"];

                if (VC.ToString(row["ID"]) != null)
                {
                    dgvCartList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                    if (VC.ToInt32(row["ID"]) == id)
                    {
                        selectedIndex = VC.ToInt32(dgvCartList.Rows[j].Index);
                    }
                }

                if (row["HumanRedableCartID"] != null)
                {
                    dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value =
                        VC.ToInt32(row["HumanRedableCartID"]);
                }

                if (row["SwivelQuantity"] != null)
                {
                    dgvCartList.Rows[j].Cells["SwivelQuantity"].Value =
                        VC.ToString(row["SwivelQuantity"]);
                }

                if (row["Color"] != null)
                {
                    dgvCartList.Rows[j].Cells["Color"].Value =
                        VC.ToString(row["Color"]);
                }

                if ((!string.IsNullOrEmpty(Convert.ToString(row["ColorVisual"])))
                   && (Convert.ToString(row["ColorVisual"]) != "<" +
                   Convert.ToString(Enums.SelectAllEnum.Unknown) + ">"))
                {
                    System.Drawing.Color clr = System.Drawing.ColorTranslator.FromHtml(
                        Classes.Common.ToHexColor(row["ColorVisual"].ToString()));
                    this.dgvCartList.Rows[j].Cells["Color"].Style.BackColor = clr;
                    this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.BackColor = clr;

                    System.Drawing.Color clrContras =
                        System.Drawing.ColorTranslator.FromHtml(
                        Classes.Common.ToHexColorContras(
                       Classes.Common.ToHexColor(row["ColorVisual"].ToString())));
                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                        Color.White : Color.Black);
                    this.dgvCartList.Rows[j].Cells["Color"].Style.ForeColor = foreColor;
                    this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.ForeColor = foreColor;
                }

                if (row["DateTareWeightVerified"] != null)
                {
                    dgvCartList.Rows[j].Cells["DateTareWeightVerified"].Value =
                        Convert.ToDateTime(
                        VC.ToString(row["DateTareWeightVerified"])).ToString("MM/dd/yyyy");
                }

                if (row["DateInspected"] != null)
                {
                    if (Convert.ToDateTime(row["DateInspected"]) != DateTime.MinValue)
                    {
                        dgvCartList.Rows[j].Cells["DateInspected"].Value =
                            Convert.ToDateTime(
                            VC.ToString(row["DateInspected"])).ToShortDateString();
                    }
                    else
                    {
                        dgvCartList.Rows[j].Cells["DateInspected"].Value = "          ";
                    }
                }

                if (row["TareWeight"] != null)
                {
                    dgvCartList.Rows[j].Cells["TareWeight"].Value = row["TareWeight"];
                    //VC.ToString(row["TareWeight"]);
                }

                if (row["Size"] != null)
                {
                    dgvCartList.Rows[j].Cells["Size"].Value = row["SizeNew"];
                    //BL.Size.GetSize(VC.ToInt32(row["Size"]));
                }

                if (row["HangerBar"] != null)
                {
                    dgvCartList.Rows[j].Cells["HangerBar"].Value = row["HangerBarNew"];

                    //if (Convert.ToBoolean(row["HangerBar"]))
                    //{
                    //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.Yes;
                    //}
                    //else
                    //{
                    //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.No;
                    //}
                }

                if (row["Location"] != null)
                {
                    dgvCartList.Rows[j].Cells["Location"].Value =
                        VC.ToString(row["Location"]);

                }

                if (row["IsMaintenanceHold"] != null)
                {
                    if (Convert.ToBoolean(row["IsMaintenanceHold"]))
                    {
                        dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "Yes";
                    }
                    else
                    {
                        dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "No";
                    }
                }

                if ((row["CustomerID"] != null) &&
                    (Convert.ToString(row["CustomerID"]) != string.Empty))
                {
                    dgvCartList.Rows[j].Cells["CustomerID"].Value =
                        VC.ToString(row["CustomerID"]);
                    dgvCartList.Rows[j].Cells["CustomerName"].Value =
                        BL.Customer.GetCustomerName(Convert.ToInt32(
                        VC.ToString(row["CustomerID"])));
                }

                if ((row["CurrentLocation"] != null) &&
                    (Convert.ToString(row["CurrentLocation"]) != string.Empty))
                {
                    dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                        VC.ToString(row["CurrentLocationName"]);

                    //Added by Umesh on 26/10/2023 for showing the customer location as To customer
                    //dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                    //    BL.CartLocation.GetRecentLocationOfCart(VC.ToInt32(row["HumanRedableCartID"]));

                    dgvCartList.Rows[j].Cells["CurrentLocationName"].Value = "";

                }



                if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                {
                    dgvCartList.Rows[j].Cells["Created"].Value =
                        VC.ToString(row["Created"]);
                    //Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                }

                if (!string.IsNullOrEmpty(VC.ToString(row["Modified"])))
                {
                    dgvCartList.Rows[j].Cells["Modified"].Value =
                        VC.ToString(row["Modified"]);
                    //Convert.ToDateTime(VC.ToString(row["Modified"])).ToString("yyyy/MM/dd");
                }

                if (row["Notes"] != null)
                {
                    dgvCartList.Rows[j].Cells["Notes"].Value = VC.ToString(row["Notes"]);
                }

                if (row["MaintenanceRequsetedDate"] != null)
                {
                    dgvCartList.Rows[j].Cells["MaintenanceRequsetedDate"].Value =
                        VC.ToString(row["MaintenanceRequsetedDate"]);
                }

                if (row["MaintenanceCompletedDate"] != null)
                {
                    dgvCartList.Rows[j].Cells["MaintenanceCompletedDate"].Value =
                        VC.ToString(row["MaintenanceCompletedDate"]);
                }
                if (row["LocationChangedTo"] != null)
                {
                    dgvCartList.Rows[j].Cells["LocationChangedTo"].Value =
                        VC.ToString(row["LocationChangedTo"]);
                }

                if (!string.IsNullOrEmpty(Convert.ToString(row["LocationChangedDate"])))
                {
                    dgvCartList.Rows[j].Cells["LocationChangedDate"].Value =
                        Convert.ToDateTime(VC.ToString(row["LocationChangedDate"])).
                        ToString("yyyy/MM/dd H:mm");
                }

                if (row["DeliveryManifestID"] != null)
                {
                    dgvCartList.Rows[j].Cells["DeliveryManifestID"].Value =
                        VC.ToString(row["DeliveryManifestID"]);
                }

                if (row["ManifestType"] != null)
                {
                    dgvCartList.Rows[j].Cells["ManifestType"].Value =
                        VC.ToString(row["ManifestType"]);
                }

                if (row["ManifestDate"] != null)
                {
                    dgvCartList.Rows[j].Cells["ManifestDate"].Value =
                        VC.ToString(row["ManifestDate"]);
                }

                if (VC.ToString(row["IsDeleted"]) != null)
                {
                    dgvCartList.Rows[j].Cells["IsDeleted"].Value =
                        VC.ToString(row["IsDeleted"]);
                }

                if (VC.ToString(row["MachineRedableCartID"]) != null)
                {
                    dgvCartList.Rows[j].Cells["MachineRedableCartID"].Value =
                        VC.ToString(row["MachineRedableCartID"]);
                }

                if (row["IsBranded"] != null)
                {
                    if (VC.ToString(row["IsBranded"]) == "False")
                    {
                        dgvCartList.Rows[j].Cells["IsBranded"].Value = "No";
                    }
                    else
                    {
                        dgvCartList.Rows[j].Cells["IsBranded"].Value = "Yes";
                    }
                }

                //Added By Ravi for the AssetTag/Barcode Column
                if (VC.ToString(row["AssetTag"]) != null)
                {
                    dgvCartList.Rows[j].Cells["AssetTag"].Value =
                        VC.ToString(row["AssetTag"]);
                }

                if (VC.ToString(row["LinenMaster"]) != null)
                {
                    dgvCartList.Rows[j].Cells["LinenMaster"].Value =
                        VC.ToString(row["LinenMaster"]);
                }

                this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dgvCartList.Rows[j].Cells["ID"].Value.ToString()), dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value.ToString());

                if (this.cartStatusEnum == CartStatusEnum.RETIRED)
                {
                    //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                    dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.Pink;
                }
                else if (this.cartStatusEnum == CartStatusEnum.SOLD)
                {
                    //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                    Color pastelGreen = Color.FromArgb(204, 255, 204);
                    dgvCartList.Rows[j].DefaultCellStyle.BackColor = pastelGreen;
                }
                else if (this.cartStatusEnum == CartStatusEnum.ONLOAN)
                {
                    //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                    dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.RoyalBlue;
                }



                j++;
            }

            this.cartNotExitsFlag = false;
            SetGrid();
        }

        /// <summary>
        /// Function fills DataGridView.
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Added filter for RFID.
        /// Modified By : Ravi K.    Date : 26-Dec-2012
        /// Mod Reason  : Added Filter for AssetTag/Barcode
        /// Modified By : Ravi K.    Date : 01-Feb-2013
        /// Mod Reason  : Changed the Format for LocationchangedDate
        ///               to display the format in 24 hr format
        /// Modified by : Ravi K        Date:26th Apr 2013
        /// Remarks     :  As per the concern rasied 
        ///              for the Timing Dispalyed in the M.R.Location Changed Date by 12 hrs off               
        /// </summary>
        private void FillGrid_(string orderByColumnName, bool orderbySeq)
        {
            //Modified by Ravi K on 09th Apr 2014
            //to improve the retrieval sped of the Filtered
            //Cart data as per the filters applied.

            // Create filter string
            string filter = this.GetFilterString();

            // Get Cart data
            List<vwCart> objCart = new List<vwCart>();
            //commented by Umesh for testing
            objCart = BL.Cart.vwCartSelect();
            // Get Datatable and add one new column to it ie CustomerName
            dtCart = Classes.Common.ListToDataTable(objCart);


            ////added by Umesh retrive the cart list without entity framework
            //DataTable dtCartSelectWithoutManifest = BL.Cart.GetCartSelectWithoutManifest();

            //dtCart = dtCartSelectWithoutManifest.Clone();

            //foreach (DataRow row in dtCartSelectWithoutManifest.Rows)
            //{
            //    dtCart.ImportRow(row);
            //}



            /* if (this.dtCart.Rows.Count == 0)
             {
                 // Get Cart data
                 List<vwCart> objCart = new List<vwCart>();
                 objCart = BL.Cart.vwCartSelect();
                 // Get Datatable and add one new column to it ie CustomerName
                 dtCart = Classes.Common.ListToDataTable(objCart);
             }*/
            double totalRowCount = dtCart.Rows.Count;

            DataView dvFilter = dtCart.DefaultView;
            //// Create filter string
            //string filter = this.GetFilterString();

            dvFilter.RowFilter = VC.ToString(filter);
            dtCart = dvFilter.ToTable();


            if (this.cboCartStatus.SelectedIndex == 2)
            {

                DataTable dtNewCartForStatus = dtCart.Clone();
                foreach (DataRow dtRow in dtCart.Rows)
                {
                    string CartID = dtRow["HumanRedableCartID"].ToString();


                    bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

                    if (isRetiredCart)
                    {
                        DataRow row = dtNewCartForStatus.NewRow();

                        row["ID"] = dtRow["ID"];
                        row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                        row["LinenMaster"] = dtRow["LinenMaster"];
                        row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                        row["DateInService"] = dtRow["DateInService"];
                        row["DateOutOfService"] = dtRow["DateOutOfService"];
                        row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                        row["Color"] = dtRow["Color"];
                        row["ColorVisual"] = dtRow["ColorVisual"];
                        row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                        row["DateInspected"] = dtRow["DateInspected"];
                        row["TareWeight"] = dtRow["TareWeight"];
                        row["Size"] = dtRow["Size"];
                        row["HangerBar"] = dtRow["HangerBar"];
                        row["Location"] = dtRow["Location"];
                        row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                        row["CustomerID"] = dtRow["CustomerID"];
                        row["CustomerName"] = dtRow["CustomerName"];
                        row["Created"] = dtRow["Created"];
                        row["Modified"] = dtRow["Modified"];
                        row["Notes"] = dtRow["Notes"];
                        row["Manufacturer"] = dtRow["Manufacturer"];
                        row["ModelNo"] = dtRow["ModelNo"];
                        row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                        row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                        row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                        row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                        row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                        row["ManifestType"] = dtRow["ManifestType"];
                        row["ManifestDate"] = dtRow["ManifestDate"];
                        row["IsDeleted"] = dtRow["IsDeleted"];
                        row["IsLocked"] = dtRow["IsLocked"];
                        row["CurrentLocation"] = dtRow["CurrentLocation"];
                        row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                        row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                        row["CreatedDate"] = dtRow["CreatedDate"];
                        row["ModifiedDate"] = dtRow["ModifiedDate"];
                        row["IsBranded"] = dtRow["IsBranded"];
                        row["AssetTag"] = dtRow["AssetTag"];
                        dtNewCartForStatus.Rows.Add(row);

                    }


                }

                dtCart = dtNewCartForStatus;
            }
            else if (this.cboCartStatus.SelectedIndex == 1)
            {
                DataTable dtNewCartForStatus = dtCart.Clone();
                foreach (DataRow dtRow in dtCart.Rows)
                {
                    string CartID = dtRow["HumanRedableCartID"].ToString();


                    bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

                    if (!isRetiredCart)
                    {
                        DataRow row = dtNewCartForStatus.NewRow();

                        row["ID"] = dtRow["ID"];
                        row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                        row["LinenMaster"] = dtRow["LinenMaster"];
                        row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                        row["DateInService"] = dtRow["DateInService"];
                        row["DateOutOfService"] = dtRow["DateOutOfService"];
                        row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                        row["Color"] = dtRow["Color"];
                        row["ColorVisual"] = dtRow["ColorVisual"];
                        row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                        row["DateInspected"] = dtRow["DateInspected"];
                        row["TareWeight"] = dtRow["TareWeight"];
                        row["Size"] = dtRow["Size"];
                        row["HangerBar"] = dtRow["HangerBar"];
                        row["Location"] = dtRow["Location"];
                        row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                        row["CustomerID"] = dtRow["CustomerID"];
                        row["CustomerName"] = dtRow["CustomerName"];
                        row["Created"] = dtRow["Created"];
                        row["Modified"] = dtRow["Modified"];
                        row["Notes"] = dtRow["Notes"];
                        row["Manufacturer"] = dtRow["Manufacturer"];
                        row["ModelNo"] = dtRow["ModelNo"];
                        row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                        row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                        row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                        row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                        row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                        row["ManifestType"] = dtRow["ManifestType"];
                        row["ManifestDate"] = dtRow["ManifestDate"];
                        row["IsDeleted"] = dtRow["IsDeleted"];
                        row["IsLocked"] = dtRow["IsLocked"];
                        row["CurrentLocation"] = dtRow["CurrentLocation"];
                        row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                        row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                        row["CreatedDate"] = dtRow["CreatedDate"];
                        row["ModifiedDate"] = dtRow["ModifiedDate"];
                        row["IsBranded"] = dtRow["IsBranded"];
                        row["AssetTag"] = dtRow["AssetTag"];
                        dtNewCartForStatus.Rows.Add(row);

                    }


                }

                dtCart = dtNewCartForStatus;
            }
            // Get carts only having dupliate transponder codes
            if (this.cboTransponderCode.SelectedIndex == 1)
            {
                DataTable dtNewCart = dtCart.Clone();

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    //DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
                    //dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString() ;
                    //dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();

                    string CartID = dtRow["HumanRedableCartID"].ToString();

                    if (this.cboCartStatus.SelectedIndex == 2)
                    {
                        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

                        if (isRetiredCart)
                        {
                            DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                            if (findRows.Length > 1)
                            {
                                DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                                if (findRowInNewTable.Length == 0)
                                {
                                    DataRow row = dtNewCart.NewRow();

                                    row["ID"] = dtRow["ID"];
                                    row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                    row["LinenMaster"] = dtRow["LinenMaster"];
                                    row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                    row["DateInService"] = dtRow["DateInService"];
                                    row["DateOutOfService"] = dtRow["DateOutOfService"];
                                    row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                    row["Color"] = dtRow["Color"];
                                    row["ColorVisual"] = dtRow["ColorVisual"];
                                    row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                    row["DateInspected"] = dtRow["DateInspected"];
                                    row["TareWeight"] = dtRow["TareWeight"];
                                    row["Size"] = dtRow["Size"];
                                    row["HangerBar"] = dtRow["HangerBar"];
                                    row["Location"] = dtRow["Location"];
                                    row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                    row["CustomerID"] = dtRow["CustomerID"];
                                    row["CustomerName"] = dtRow["CustomerName"];
                                    row["Created"] = dtRow["Created"];
                                    row["Modified"] = dtRow["Modified"];
                                    row["Notes"] = dtRow["Notes"];
                                    row["Manufacturer"] = dtRow["Manufacturer"];
                                    row["ModelNo"] = dtRow["ModelNo"];
                                    row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                    row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                    row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                    row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                    row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                    row["ManifestType"] = dtRow["ManifestType"];
                                    row["ManifestDate"] = dtRow["ManifestDate"];
                                    row["IsDeleted"] = dtRow["IsDeleted"];
                                    row["IsLocked"] = dtRow["IsLocked"];
                                    row["CurrentLocation"] = dtRow["CurrentLocation"];
                                    row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                    row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                    row["CreatedDate"] = dtRow["CreatedDate"];
                                    row["ModifiedDate"] = dtRow["ModifiedDate"];
                                    row["IsBranded"] = dtRow["IsBranded"];
                                    row["AssetTag"] = dtRow["AssetTag"];
                                    dtNewCart.Rows.Add(row);
                                }
                            }
                        }

                    }
                    else
                    {
                        DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                        //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                        if (findRows.Length > 1)
                        {
                            DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                            " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            if (findRowInNewTable.Length == 0)
                            {
                                DataRow row = dtNewCart.NewRow();

                                row["ID"] = dtRow["ID"];
                                row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                row["LinenMaster"] = dtRow["LinenMaster"];
                                row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                row["DateInService"] = dtRow["DateInService"];
                                row["DateOutOfService"] = dtRow["DateOutOfService"];
                                row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                row["Color"] = dtRow["Color"];
                                row["ColorVisual"] = dtRow["ColorVisual"];
                                row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                row["DateInspected"] = dtRow["DateInspected"];
                                row["TareWeight"] = dtRow["TareWeight"];
                                row["Size"] = dtRow["Size"];
                                row["HangerBar"] = dtRow["HangerBar"];
                                row["Location"] = dtRow["Location"];
                                row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                row["CustomerID"] = dtRow["CustomerID"];
                                row["CustomerName"] = dtRow["CustomerName"];
                                row["Created"] = dtRow["Created"];
                                row["Modified"] = dtRow["Modified"];
                                row["Notes"] = dtRow["Notes"];
                                row["Manufacturer"] = dtRow["Manufacturer"];
                                row["ModelNo"] = dtRow["ModelNo"];
                                row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                row["ManifestType"] = dtRow["ManifestType"];
                                row["ManifestDate"] = dtRow["ManifestDate"];
                                row["IsDeleted"] = dtRow["IsDeleted"];
                                row["IsLocked"] = dtRow["IsLocked"];
                                row["CurrentLocation"] = dtRow["CurrentLocation"];
                                row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                row["CreatedDate"] = dtRow["CreatedDate"];
                                row["ModifiedDate"] = dtRow["ModifiedDate"];
                                row["IsBranded"] = dtRow["IsBranded"];
                                row["AssetTag"] = dtRow["AssetTag"];
                                dtNewCart.Rows.Add(row);
                            }
                        }
                    }
                    
                }

                dtCart = dtNewCart;
            }

            // Display label for DataGridView showing number of records in DataGridView
            double filteredRowCount = dtCart.Rows.Count;
            double percentage = 0;

            if (totalRowCount > 0)
            {
                percentage = filteredRowCount / totalRowCount * 100;
                percentage = Math.Round(percentage);
            }

            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " row out of " + totalRowCount + " (" + percentage + "%)";
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }

            dgvCartList.Rows.Clear();
            int count = dtCart.Rows.Count;

            if (count > 0)
            {
                int j = 0;
                selectedIndex = 0;
                int rowNumber = 1;

                if (!(this.dtCart.Columns.Contains("Rownumber")))
                {
                    dtCart.Columns.Add("RowNumber", typeof(System.Int32));
                    dtCart.Columns.Add("SizeNew", typeof(System.String));
                    dtCart.Columns.Add("HangerBarNew", typeof(System.String));
                }
                foreach (DataRow dtRow in dtCart.Rows)
                {


                    //DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
                    //if (LastLocationDetails.Rows.Count > 0)
                    //{
                    //    dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString();
                    //    dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();

                    //}


                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Modified"])))
                    {
                        dtRow["Modified"] = Convert.ToDateTime(VC.ToString(dtRow["Modified"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Created"])))
                    {
                        dtRow["Created"] = Convert.ToDateTime(VC.ToString(dtRow["Created"])).ToString("yyyy/MM/dd");
                    }

                    //Modified by Ravi K on 26th Apr 2013 as per the concern rasied for the Timing Dispalyed in the M.R.Location Changed Date by 12 hrs off
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["LocationChangedDate"])))
                    {
                        dtRow["LocationChangedDate"] = Convert.ToDateTime(VC.ToString(dtRow["LocationChangedDate"])).ToString("yyyy/MM/dd H:mm");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                    {
                        dtRow["TareWeight"] = Convert.ToInt32(dtRow["TareWeight"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Size"])))
                    {
                        dtRow["SizeNew"] = BL.Size.GetSize(VC.ToInt32(dtRow["Size"]));
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["HangerBar"])))
                    {
                        if (Convert.ToBoolean(dtRow["HangerBar"]))
                        {
                            dtRow["HangerBarNew"] = "Yes";
                        }
                        else
                        {
                            dtRow["HangerBarNew"] = "No";
                        }
                    }
                }

                if (orderByColumnName == "Size")
                {
                    orderByColumnName = "SizeNew";
                }
                else if (orderByColumnName == "HangerBar")
                {
                    orderByColumnName = "HangerBarNew";
                }

                if (orderbySeq)
                {
                    DataView dvSort = dtCart.DefaultView;
                    dvSort.Sort = orderByColumnName + " ASC";
                    dtCart = dvSort.ToTable();
                }
                else
                {
                    dgvCartList.SortOrder.Equals(SortOrder.Descending);
                    DataView dvSort = dtCart.DefaultView;
                    dvSort.Sort = orderByColumnName + " DESC";
                    dtCart = dvSort.ToTable();

                }

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    dtRow["RowNumber"] = rowNumber;
                    rowNumber++;
                }

                // Add Data into DataGridView
                foreach (DataRow row in dtCart.Rows)
                {
                    dgvCartList.Rows.Add();

                    dgvCartList.Rows[j].Cells["RowNumber"].Value = row["RowNumber"];

                    if (VC.ToString(row["ID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                        if (VC.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = VC.ToInt32(dgvCartList.Rows[j].Index);
                        }
                    }

                    if (row["HumanRedableCartID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value =
                            VC.ToInt32(row["HumanRedableCartID"]);
                    }

                    if (row["SwivelQuantity"] != null)
                    {
                        dgvCartList.Rows[j].Cells["SwivelQuantity"].Value =
                            VC.ToString(row["SwivelQuantity"]);
                    }

                    if (row["Color"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Color"].Value =
                            VC.ToString(row["Color"]);
                    }

                    if ((!string.IsNullOrEmpty(Convert.ToString(row["ColorVisual"])))
                       && (Convert.ToString(row["ColorVisual"]) != "<" +
                       Convert.ToString(Enums.SelectAllEnum.Unknown) + ">"))
                    {
                        System.Drawing.Color clr = System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColor(row["ColorVisual"].ToString()));
                        this.dgvCartList.Rows[j].Cells["Color"].Style.BackColor = clr;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.BackColor = clr;

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColorContras(
                           Classes.Common.ToHexColor(row["ColorVisual"].ToString())));
                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                            Color.White : Color.Black);
                        this.dgvCartList.Rows[j].Cells["Color"].Style.ForeColor = foreColor;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.ForeColor = foreColor;
                    }

                    if (row["DateTareWeightVerified"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DateTareWeightVerified"].Value =
                            Convert.ToDateTime(
                            VC.ToString(row["DateTareWeightVerified"])).ToString("MM/dd/yyyy");
                    }

                    if (row["DateInspected"] != null)
                    {
                        if (Convert.ToDateTime(row["DateInspected"]) != DateTime.MinValue)
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value =
                                Convert.ToDateTime(
                                VC.ToString(row["DateInspected"])).ToShortDateString();
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value = "          ";
                        }
                    }

                    if (row["TareWeight"] != null)
                    {
                        dgvCartList.Rows[j].Cells["TareWeight"].Value = row["TareWeight"];
                        //VC.ToString(row["TareWeight"]);
                    }

                    if (row["Size"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Size"].Value = row["SizeNew"];
                        //BL.Size.GetSize(VC.ToInt32(row["Size"]));
                    }

                    if (row["HangerBar"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HangerBar"].Value = row["HangerBarNew"];

                        //if (Convert.ToBoolean(row["HangerBar"]))
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.Yes;
                        //}
                        //else
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.No;
                        //}
                    }

                    if (row["Location"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Location"].Value =
                            VC.ToString(row["Location"]);
                    }

                    if (row["IsMaintenanceHold"] != null)
                    {
                        if (Convert.ToBoolean(row["IsMaintenanceHold"]))
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "Yes";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "No";
                        }
                    }

                    if ((row["CustomerID"] != null) &&
                        (Convert.ToString(row["CustomerID"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CustomerID"].Value =
                            VC.ToString(row["CustomerID"]);
                        dgvCartList.Rows[j].Cells["CustomerName"].Value =
                            BL.Customer.GetCustomerName(Convert.ToInt32(
                            VC.ToString(row["CustomerID"])));
                    }

                    if ((row["CurrentLocation"] != null) &&
                        (Convert.ToString(row["CurrentLocation"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                            VC.ToString(row["CurrentLocationName"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                    {
                        dgvCartList.Rows[j].Cells["Created"].Value =
                            VC.ToString(row["Created"]);
                        //Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Modified"])))
                    {
                        dgvCartList.Rows[j].Cells["Modified"].Value =
                            VC.ToString(row["Modified"]);
                        //Convert.ToDateTime(VC.ToString(row["Modified"])).ToString("yyyy/MM/dd");
                    }

                    if (row["Notes"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Notes"].Value = VC.ToString(row["Notes"]);
                    }

                    if (row["MaintenanceRequsetedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceRequsetedDate"].Value =
                            VC.ToString(row["MaintenanceRequsetedDate"]);
                    }

                    if (row["MaintenanceCompletedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceCompletedDate"].Value =
                            VC.ToString(row["MaintenanceCompletedDate"]);
                    }
                    if (row["LocationChangedTo"] != null)
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedTo"].Value =
                            VC.ToString(row["LocationChangedTo"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["LocationChangedDate"])))
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedDate"].Value =
                            Convert.ToDateTime(VC.ToString(row["LocationChangedDate"])).
                            ToString("yyyy/MM/dd H:mm");
                    }

                    if (row["DeliveryManifestID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DeliveryManifestID"].Value =
                            VC.ToString(row["DeliveryManifestID"]);
                    }

                    if (row["ManifestType"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestType"].Value =
                            VC.ToString(row["ManifestType"]);
                    }

                    if (row["ManifestDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestDate"].Value =
                            VC.ToString(row["ManifestDate"]);
                    }

                    if (VC.ToString(row["IsDeleted"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["IsDeleted"].Value =
                            VC.ToString(row["IsDeleted"]);
                    }

                    if (VC.ToString(row["MachineRedableCartID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["MachineRedableCartID"].Value =
                            VC.ToString(row["MachineRedableCartID"]);
                    }

                    if (row["IsBranded"] != null)
                    {
                        if (VC.ToString(row["IsBranded"]) == "False")
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "No";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "Yes";
                        }
                    }

                    //Added By Ravi for the AssetTag/Barcode Column
                    if (VC.ToString(row["AssetTag"]) != null)
                    { 
                        dgvCartList.Rows[j].Cells["AssetTag"].Value =
                            VC.ToString(row["AssetTag"]);
                    }

                    if (VC.ToString(row["LinenMaster"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["LinenMaster"].Value =
                            VC.ToString(row["LinenMaster"]);
                    }

                    this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dgvCartList.Rows[j].Cells["ID"].Value.ToString()), dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value.ToString());

                    if (this.cartStatusEnum == CartStatusEnum.RETIRED)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.Pink;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.SOLD)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        Color pastelGreen = Color.FromArgb(204, 255, 204);
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = pastelGreen;
                    }

                    else if (this.cartStatusEnum == CartStatusEnum.ONLOAN)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.RoyalBlue;
                    }
                    j++;
                    rowNumber++;
                }

                this.cartNotExitsFlag = false;
                SetGrid();
            }
            else
            {
                this.cartNotExitsFlag = true;
                this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartIDLookup.Text.Trim());
            }
        }

        #endregion Form Events

        private void cboCartStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboCartStatus_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                FillGrid("HumanRedableCartID", false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }

        }


        private void ProcessCart(int count, string orderByColumnName, bool orderbySeq)
        {
            if (count <= 0) return;
        
            InitializeDataTableColumns();
        
            int rowNumber = 1;
            foreach (DataRow dtRow in dtCart.Rows)
            {
                ProcessDataRow(dtRow);
                dtRow["RowNumber"] = rowNumber++;
            }
        
            SortDataTable(orderByColumnName, orderbySeq);
            PopulateDataGridView();
            this.cartNotExitsFlag = false;
            SetGrid();
        }

        private void InitializeDataTableColumns()
{
    if (!dtCart.Columns.Contains("RowNumber"))
    {
        dtCart.Columns.Add("RowNumber", typeof(int));
        dtCart.Columns.Add("SizeNew", typeof(string));
        dtCart.Columns.Add("HangerBarNew", typeof(string));
    }
}
        
        private void ProcessDataRow(DataRow dtRow)
{
    FormatDateColumn(dtRow, "Modified");
    FormatDateColumn(dtRow, "Created");
    FormatDateColumn(dtRow, "LocationChangedDate", "yyyy/MM/dd H:mm");
    
    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
        dtRow["TareWeight"] = Convert.ToInt32(dtRow["TareWeight"]);

    dtRow["SizeNew"] = GetSizeFromRow(dtRow);
    dtRow["HangerBarNew"] = GetHangerBarFromRow(dtRow);
}
        
        private void FormatDateColumn(DataRow dtRow, string columnName, string format = "yyyy/MM/dd")
{
    if (!string.IsNullOrEmpty(VC.ToString(dtRow[columnName])))
    {
        dtRow[columnName] = Convert.ToDateTime(VC.ToString(dtRow[columnName])).ToString(format);
    }
}
        
        private string GetSizeFromRow(DataRow dtRow)
{
    return !string.IsNullOrEmpty(VC.ToString(dtRow["Size"])) ? 
        BL.Size.GetSize(VC.ToInt32(dtRow["Size"])) : null;
}
        
        private string GetHangerBarFromRow(DataRow dtRow)
{
    if (string.IsNullOrEmpty(VC.ToString(dtRow["HangerBar"]))) return null;
    return Convert.ToBoolean(dtRow["HangerBar"]) ? "Yes" : "No";
}
        
        private void SortDataTable(string orderByColumnName, bool orderbySeq)
{
    if (orderByColumnName == "Size") orderByColumnName = "SizeNew";
    else if (orderByColumnName == "HangerBar") orderByColumnName = "HangerBarNew";

    DataView dvSort = dtCart.DefaultView;
    dvSort.Sort = orderByColumnName + " " + (orderbySeq ? "ASC" : "DESC");
    dtCart = dvSort.ToTable();
}
        
        private void PopulateDataGridView()
{
    dgvCartList.Rows.Clear();
    int j = 0;

    foreach (DataRow row in dtCart.Rows)
    {
        dgvCartList.Rows.Add();
        PopulateRowCells(row, j);
        SetRowColorBasedOnStatus(row, j);
        j++;
    }
}
        
        private void PopulateRowCells(DataRow row, int index)
{
    SetCellValue(index, "RowNumber", row["RowNumber"]);
    SetCellValue(index, "ID", row["ID"], true);
    SetCellValue(index, "HumanRedableCartID", VC.ToInt32(row["HumanRedableCartID"]));
    SetCellValue(index, "SwivelQuantity", row["SwivelQuantity"]);
    SetCellValue(index, "Color", row["Color"]);

    SetCellColor(index, row);
    SetCellValue(index, "DateTareWeightVerified", Convert.ToDateTime(VC.ToString(row["DateTareWeightVerified"])).ToString("MM/dd/yyyy"));
    SetCellValue(index, "DateInspected", Convert.ToDateTime(row["DateInspected"]).ToShortDateString());
    SetCellValue(index, "TareWeight", row["TareWeight"]);
    SetCellValue(index, "Size", row["SizeNew"]);
    SetCellValue(index, "HangerBar", row["HangerBarNew"]);
    SetCellValue(index, "Location", row["Location"]);
    SetCellValue(index, "IsMaintenanceHold", row["IsMaintenanceHold"], true);
    SetCellValue(index, "CustomerID", row["CustomerID"]);
    SetCellValue(index, "CurrentLocationName", row["CurrentLocationName"]);
    SetCellValue(index, "Created", row["Created"]);
    SetCellValue(index, "Modified", row["Modified"]);
    SetCellValue(index, "Notes", row["Notes"]);
    SetCellValue(index, "MaintenanceRequsetedDate", row["MaintenanceRequsetedDate"]);
    SetCellValue(index, "MaintenanceCompletedDate", row["MaintenanceCompletedDate"]);
    SetCellValue(index, "LocationChangedTo", row["LocationChangedTo"]);
    SetCellValue(index, "LocationChangedDate", Convert.ToDateTime(VC.ToString(row["LocationChangedDate"])).ToString("yyyy/MM/dd H:mm"));
    SetCellValue(index, "DeliveryManifestID", row["DeliveryManifestID"]);
    SetCellValue(index, "ManifestType", row["ManifestType"]);
    SetCellValue(index, "ManifestDate", row["ManifestDate"]);
    SetCellValue(index, "IsDeleted", row["IsDeleted"]);
    SetCellValue(index, "MachineRedableCartID", row["MachineRedableCartID"]);
    SetCellValue(index, "IsBranded", row["IsBranded"] == null ? null : (VC.ToString(row["IsBranded"]) == "False" ? "No" : "Yes"));
    SetCellValue(index, "AssetTag", row["AssetTag"]);
    SetCellValue(index, "LinenMaster", row["LinenMaster"]);
}
        
        private void SetCellValue(int rowIndex, string columnName, object value, bool checkNull = false)
{
    if (checkNull && value == null) return;
    dgvCartList.Rows[rowIndex].Cells[columnName].Value = VC.ToString(value);
}
        
        private void SetCellColor(int rowIndex, DataRow row)
        {
            //string colorVisual = VC.ToString(row["ColorVisual"]);
            //if (!string.IsNullOrEmpty(colorVisual) && colorVisual != "<" + Convert.ToString(Enums.SelectAllEnum.Unknown) + ">")
            //{
            //    Color color = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColor(colorVisual));
            //    dgvCartList.Rows[rowIndex].Cells["Color"].Style.BackColor = color;
            //    dgvCartList.Rows[rowIndex].Cells["HumanRedableCartID"].Style.BackColor = color;
                
            //    Color contrastColor = System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(color));
            //    dgvCartList.Rows[rowIndex].Cells["Color"].Style.ForeColor = Classes.Common.PerceivedBrightness(contrastColor) > 130 ? Color.White : Color.Black;
            //    dgvCartList.Rows[rowIndex].Cells["HumanRedableCartID"].Style.ForeColor = Classes.Common.PerceivedBrightness(contrastColor) > 130 ? Color.White : Color.Black;
            //}
        }
        
        private void SetRowColorBasedOnStatus(DataRow row, int rowIndex)
        {
            this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(
                Convert.ToInt32(dgvCartList.Rows[rowIndex].Cells["ID"].Value.ToString()),
                dgvCartList.Rows[rowIndex].Cells["HumanRedableCartID"].Value.ToString());
        
            switch (this.cartStatusEnum)
            {
                case CartStatusEnum.RETIRED:
                    dgvCartList.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Pink;
                    break;
                case CartStatusEnum.SOLD:
                    dgvCartList.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(204, 255, 204);
                    break;
                case CartStatusEnum.INTERPLANT:
                    dgvCartList.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Goldenrod;
                    break;
                case CartStatusEnum.ONLOAN:
                    dgvCartList.Rows[rowIndex].DefaultCellStyle.BackColor = Color.RoyalBlue;
                    break;
            }
        }

        private void FillGrid_InProcess(string orderByColumnName, bool orderbySeq)
        {

            // Create filter string
            string filter = this.GetFilterString();

            // Get Cart data
            List<vwCart> objCart = new List<vwCart>();
            //commented by Umesh for testing
            objCart = BL.Cart.vwCartSelect();
            // Get Datatable and add one new column to it ie CustomerName
            dtCart = Classes.Common.ListToDataTable(objCart);


            double totalRowCount = dtCart.Rows.Count;

            DataView dvFilter = dtCart.DefaultView;
            //// Create filter string
            //string filter = this.GetFilterString();

            dvFilter.RowFilter = VC.ToString(filter);
            dtCart = dvFilter.ToTable();

            #region Filter the grid if cart status selected
            if (this.cboCartStatus.SelectedIndex == 1 || this.cboCartStatus.SelectedIndex == 2 || this.cboCartStatus.SelectedIndex == 3 || this.cboCartStatus.SelectedIndex == 4 || this.cboCartStatus.SelectedIndex == 5)
            {
                bool filterForRetired = (this.cboCartStatus.SelectedIndex == 2);
                bool filterForSold = (this.cboCartStatus.SelectedIndex == 3);
                bool filterForInService = (this.cboCartStatus.SelectedIndex == 1);
                bool filterForInterplant = (this.cboCartStatus.SelectedIndex == 4);
                bool filterForOnLoan = (this.cboCartStatus.SelectedIndex == 5);

                DataTable dtNewCartForStatus = dtCart.Clone();
                CartStatusEnum cartStatusEnum = CartStatusEnum.IN_SERVICE;

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    string CartID = dtRow["HumanRedableCartID"].ToString();
                    cartStatusEnum = BL.Cart.CheckCartStatus(Convert.ToInt32(CartID));
                    //bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));
                    //bool isSoldCart = BL.Cart.CheckSoldCart(Convert.ToInt32(CartID));
                    //bool isInServiceCart = BL.Cart.CheckInServiceCart(Convert.ToInt32(CartID));

                    if ((filterForRetired && cartStatusEnum == CartStatusEnum.RETIRED) ||
                        (filterForSold && cartStatusEnum == CartStatusEnum.SOLD) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.IN_SERVICE) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.INTERPLANT) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.ONLOAN))
                    {
                        DataRow row = dtNewCartForStatus.NewRow();

                        // Copy all columns from dtRow to row in dtNewCartForStatus
                        foreach (DataColumn col in dtNewCartForStatus.Columns)
                        {
                            row[col.ColumnName] = dtRow[col.ColumnName];
                        }

                        dtNewCartForStatus.Rows.Add(row);
                    }
                }

                dtCart = dtNewCartForStatus;
            }

            #endregion

            #region commented code for refactoring
            //if (this.cboCartStatus.SelectedIndex == 2)
            //{

            //    DataTable dtNewCartForStatus = dtCart.Clone();
            //    foreach (DataRow dtRow in dtCart.Rows)
            //    {
            //        string CartID = dtRow["HumanRedableCartID"].ToString();


            //        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

            //        if (isRetiredCart)
            //        {
            //            DataRow row = dtNewCartForStatus.NewRow();

            //            row["ID"] = dtRow["ID"];
            //            row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
            //            row["LinenMaster"] = dtRow["LinenMaster"];
            //            row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
            //            row["DateInService"] = dtRow["DateInService"];
            //            row["DateOutOfService"] = dtRow["DateOutOfService"];
            //            row["SwivelQuantity"] = dtRow["SwivelQuantity"];
            //            row["Color"] = dtRow["Color"];
            //            row["ColorVisual"] = dtRow["ColorVisual"];
            //            row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
            //            row["DateInspected"] = dtRow["DateInspected"];
            //            row["TareWeight"] = dtRow["TareWeight"];
            //            row["Size"] = dtRow["Size"];
            //            row["HangerBar"] = dtRow["HangerBar"];
            //            row["Location"] = dtRow["Location"];
            //            row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
            //            row["CustomerID"] = dtRow["CustomerID"];
            //            row["CustomerName"] = dtRow["CustomerName"];
            //            row["Created"] = dtRow["Created"];
            //            row["Modified"] = dtRow["Modified"];
            //            row["Notes"] = dtRow["Notes"];
            //            row["Manufacturer"] = dtRow["Manufacturer"];
            //            row["ModelNo"] = dtRow["ModelNo"];
            //            row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
            //            row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
            //            row["LocationChangedTo"] = dtRow["LocationChangedTo"];
            //            row["LocationChangedDate"] = dtRow["LocationChangedDate"];
            //            row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
            //            row["ManifestType"] = dtRow["ManifestType"];
            //            row["ManifestDate"] = dtRow["ManifestDate"];
            //            row["IsDeleted"] = dtRow["IsDeleted"];
            //            row["IsLocked"] = dtRow["IsLocked"];
            //            row["CurrentLocation"] = dtRow["CurrentLocation"];
            //            row["CurrentLocationName"] = dtRow["CurrentLocationName"];
            //            row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
            //            row["CreatedDate"] = dtRow["CreatedDate"];
            //            row["ModifiedDate"] = dtRow["ModifiedDate"];
            //            row["IsBranded"] = dtRow["IsBranded"];
            //            row["AssetTag"] = dtRow["AssetTag"];
            //            dtNewCartForStatus.Rows.Add(row);

            //        }


            //    }

            //    dtCart = dtNewCartForStatus;
            //}
            //else if (this.cboCartStatus.SelectedIndex == 1)
            //{
            //    DataTable dtNewCartForStatus = dtCart.Clone();
            //    foreach (DataRow dtRow in dtCart.Rows)
            //    {
            //        string CartID = dtRow["HumanRedableCartID"].ToString();

            //        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

            //        if (!isRetiredCart)
            //        {
            //            DataRow row = dtNewCartForStatus.NewRow();

            //            row["ID"] = dtRow["ID"];
            //            row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
            //            row["LinenMaster"] = dtRow["LinenMaster"];
            //            row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
            //            row["DateInService"] = dtRow["DateInService"];
            //            row["DateOutOfService"] = dtRow["DateOutOfService"];
            //            row["SwivelQuantity"] = dtRow["SwivelQuantity"];
            //            row["Color"] = dtRow["Color"];
            //            row["ColorVisual"] = dtRow["ColorVisual"];
            //            row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
            //            row["DateInspected"] = dtRow["DateInspected"];
            //            row["TareWeight"] = dtRow["TareWeight"];
            //            row["Size"] = dtRow["Size"];
            //            row["HangerBar"] = dtRow["HangerBar"];
            //            row["Location"] = dtRow["Location"];
            //            row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
            //            row["CustomerID"] = dtRow["CustomerID"];
            //            row["CustomerName"] = dtRow["CustomerName"];
            //            row["Created"] = dtRow["Created"];
            //            row["Modified"] = dtRow["Modified"];
            //            row["Notes"] = dtRow["Notes"];
            //            row["Manufacturer"] = dtRow["Manufacturer"];
            //            row["ModelNo"] = dtRow["ModelNo"];
            //            row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
            //            row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
            //            row["LocationChangedTo"] = dtRow["LocationChangedTo"];
            //            row["LocationChangedDate"] = dtRow["LocationChangedDate"];
            //            row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
            //            row["ManifestType"] = dtRow["ManifestType"];
            //            row["ManifestDate"] = dtRow["ManifestDate"];
            //            row["IsDeleted"] = dtRow["IsDeleted"];
            //            row["IsLocked"] = dtRow["IsLocked"];
            //            row["CurrentLocation"] = dtRow["CurrentLocation"];
            //            row["CurrentLocationName"] = dtRow["CurrentLocationName"];
            //            row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
            //            row["CreatedDate"] = dtRow["CreatedDate"];
            //            row["ModifiedDate"] = dtRow["ModifiedDate"];
            //            row["IsBranded"] = dtRow["IsBranded"];
            //            row["AssetTag"] = dtRow["AssetTag"];
            //            dtNewCartForStatus.Rows.Add(row);

            //        }


            //    }

            //    dtCart = dtNewCartForStatus;
            //}
            // Get carts only having dupliate transponder codes


            #endregion

            #region Filter the grid if transponded code is selected
            if (this.cboTransponderCode.SelectedIndex == 1)
            {
                DataTable dtNewCart = dtCart.Clone();

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    //DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
                    //dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString() ;
                    //dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();

                    string CartID = dtRow["HumanRedableCartID"].ToString();

                    if (this.cboCartStatus.SelectedIndex == 2)
                    {
                        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

                        if (isRetiredCart)
                        {
                            DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                            if (findRows.Length > 1)
                            {
                                DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                                if (findRowInNewTable.Length == 0)
                                {
                                    DataRow row = dtNewCart.NewRow();

                                    row["ID"] = dtRow["ID"];
                                    row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                    row["LinenMaster"] = dtRow["LinenMaster"];
                                    row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                    row["DateInService"] = dtRow["DateInService"];
                                    row["DateOutOfService"] = dtRow["DateOutOfService"];
                                    row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                    row["Color"] = dtRow["Color"];
                                    row["ColorVisual"] = dtRow["ColorVisual"];
                                    row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                    row["DateInspected"] = dtRow["DateInspected"];
                                    row["TareWeight"] = dtRow["TareWeight"];
                                    row["Size"] = dtRow["Size"];
                                    row["HangerBar"] = dtRow["HangerBar"];
                                    row["Location"] = dtRow["Location"];
                                    row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                    row["CustomerID"] = dtRow["CustomerID"];
                                    row["CustomerName"] = dtRow["CustomerName"];
                                    row["Created"] = dtRow["Created"];
                                    row["Modified"] = dtRow["Modified"];
                                    row["Notes"] = dtRow["Notes"];
                                    row["Manufacturer"] = dtRow["Manufacturer"];
                                    row["ModelNo"] = dtRow["ModelNo"];
                                    row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                    row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                    row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                    row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                    row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                    row["ManifestType"] = dtRow["ManifestType"];
                                    row["ManifestDate"] = dtRow["ManifestDate"];
                                    row["IsDeleted"] = dtRow["IsDeleted"];
                                    row["IsLocked"] = dtRow["IsLocked"];
                                    row["CurrentLocation"] = dtRow["CurrentLocation"];
                                    row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                    row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                    row["CreatedDate"] = dtRow["CreatedDate"];
                                    row["ModifiedDate"] = dtRow["ModifiedDate"];
                                    row["IsBranded"] = dtRow["IsBranded"];
                                    row["AssetTag"] = dtRow["AssetTag"];
                                    dtNewCart.Rows.Add(row);
                                }
                            }
                        }

                    }
                    else
                    {
                        DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                        //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                        if (findRows.Length > 1)
                        {
                            DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                            " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            if (findRowInNewTable.Length == 0)
                            {
                                DataRow row = dtNewCart.NewRow();

                                row["ID"] = dtRow["ID"];
                                row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                row["LinenMaster"] = dtRow["LinenMaster"];
                                row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                row["DateInService"] = dtRow["DateInService"];
                                row["DateOutOfService"] = dtRow["DateOutOfService"];
                                row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                row["Color"] = dtRow["Color"];
                                row["ColorVisual"] = dtRow["ColorVisual"];
                                row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                row["DateInspected"] = dtRow["DateInspected"];
                                row["TareWeight"] = dtRow["TareWeight"];
                                row["Size"] = dtRow["Size"];
                                row["HangerBar"] = dtRow["HangerBar"];
                                row["Location"] = dtRow["Location"];
                                row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                row["CustomerID"] = dtRow["CustomerID"];
                                row["CustomerName"] = dtRow["CustomerName"];
                                row["Created"] = dtRow["Created"];
                                row["Modified"] = dtRow["Modified"];
                                row["Notes"] = dtRow["Notes"];
                                row["Manufacturer"] = dtRow["Manufacturer"];
                                row["ModelNo"] = dtRow["ModelNo"];
                                row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                row["ManifestType"] = dtRow["ManifestType"];
                                row["ManifestDate"] = dtRow["ManifestDate"];
                                row["IsDeleted"] = dtRow["IsDeleted"];
                                row["IsLocked"] = dtRow["IsLocked"];
                                row["CurrentLocation"] = dtRow["CurrentLocation"];
                                row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                row["CreatedDate"] = dtRow["CreatedDate"];
                                row["ModifiedDate"] = dtRow["ModifiedDate"];
                                row["IsBranded"] = dtRow["IsBranded"];
                                row["AssetTag"] = dtRow["AssetTag"];
                                dtNewCart.Rows.Add(row);
                            }
                        }
                    }

                }

                dtCart = dtNewCart;
            }

            #endregion

            // Display label for DataGridView showing number of records in DataGridView
            double filteredRowCount = dtCart.Rows.Count;
            double percentage = 0;

            if (totalRowCount > 0)
            {
                percentage = filteredRowCount / totalRowCount * 100;
                percentage = Math.Round(percentage);
            }

            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " row out of " + totalRowCount + " (" + percentage + "%)";
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }

            dgvCartList.Rows.Clear();
            int count = dtCart.Rows.Count;

            if (count > 0)
            {
                ProcessCart(count,orderByColumnName,orderbySeq);
            }
            else
            {
                this.cartNotExitsFlag = true;
                this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartIDLookup.Text.Trim());
            }
        }

        private void FillGrid(string orderByColumnName, bool orderbySeq)
        {

            // Create filter string
            string filter = this.GetFilterString();

            // Get Cart data
            List<vwCart> objCart = new List<vwCart>();
            //commented by Umesh for testing
            objCart = BL.Cart.vwCartSelect();
            // Get Datatable and add one new column to it ie CustomerName
            dtCart = Classes.Common.ListToDataTable(objCart);


            double totalRowCount = dtCart.Rows.Count;

            DataView dvFilter = dtCart.DefaultView;
            //// Create filter string
            //string filter = this.GetFilterString();

            dvFilter.RowFilter = VC.ToString(filter);
            dtCart = dvFilter.ToTable();

            #region Filter the grid if cart status selected
            if (this.cboCartStatus.SelectedIndex == 1 || this.cboCartStatus.SelectedIndex == 2 || this.cboCartStatus.SelectedIndex == 3 || this.cboCartStatus.SelectedIndex == 4 || this.cboCartStatus.SelectedIndex == 5)
            {
                bool filterForRetired = (this.cboCartStatus.SelectedIndex == 2);
                bool filterForSold = (this.cboCartStatus.SelectedIndex == 3);
                bool filterForInService = (this.cboCartStatus.SelectedIndex == 1);
                bool filterForInterplant = (this.cboCartStatus.SelectedIndex == 4);
                bool filterForOnLoan = (this.cboCartStatus.SelectedIndex == 5);

                DataTable dtNewCartForStatus = dtCart.Clone();
                CartStatusEnum cartStatusEnum = CartStatusEnum.IN_SERVICE;

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    string CartID = dtRow["HumanRedableCartID"].ToString();
                    cartStatusEnum = BL.Cart.CheckCartStatus(Convert.ToInt32(CartID));
                    //bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));
                    //bool isSoldCart = BL.Cart.CheckSoldCart(Convert.ToInt32(CartID));
                    //bool isInServiceCart = BL.Cart.CheckInServiceCart(Convert.ToInt32(CartID));

                    if ((filterForRetired && cartStatusEnum == CartStatusEnum.RETIRED) ||
                        (filterForSold && cartStatusEnum == CartStatusEnum.SOLD) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.IN_SERVICE) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.INTERPLANT) ||
                        (filterForInService && cartStatusEnum == CartStatusEnum.ONLOAN))
                    {
                        DataRow row = dtNewCartForStatus.NewRow();

                        // Copy all columns from dtRow to row in dtNewCartForStatus
                        foreach (DataColumn col in dtNewCartForStatus.Columns)
                        {
                            row[col.ColumnName] = dtRow[col.ColumnName];
                        }

                        dtNewCartForStatus.Rows.Add(row);
                    }
                }

                dtCart = dtNewCartForStatus;
            }

            #endregion

            #region commented code for refactoring
            //if (this.cboCartStatus.SelectedIndex == 2)
            //{

            //    DataTable dtNewCartForStatus = dtCart.Clone();
            //    foreach (DataRow dtRow in dtCart.Rows)
            //    {
            //        string CartID = dtRow["HumanRedableCartID"].ToString();


            //        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

            //        if (isRetiredCart)
            //        {
            //            DataRow row = dtNewCartForStatus.NewRow();

            //            row["ID"] = dtRow["ID"];
            //            row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
            //            row["LinenMaster"] = dtRow["LinenMaster"];
            //            row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
            //            row["DateInService"] = dtRow["DateInService"];
            //            row["DateOutOfService"] = dtRow["DateOutOfService"];
            //            row["SwivelQuantity"] = dtRow["SwivelQuantity"];
            //            row["Color"] = dtRow["Color"];
            //            row["ColorVisual"] = dtRow["ColorVisual"];
            //            row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
            //            row["DateInspected"] = dtRow["DateInspected"];
            //            row["TareWeight"] = dtRow["TareWeight"];
            //            row["Size"] = dtRow["Size"];
            //            row["HangerBar"] = dtRow["HangerBar"];
            //            row["Location"] = dtRow["Location"];
            //            row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
            //            row["CustomerID"] = dtRow["CustomerID"];
            //            row["CustomerName"] = dtRow["CustomerName"];
            //            row["Created"] = dtRow["Created"];
            //            row["Modified"] = dtRow["Modified"];
            //            row["Notes"] = dtRow["Notes"];
            //            row["Manufacturer"] = dtRow["Manufacturer"];
            //            row["ModelNo"] = dtRow["ModelNo"];
            //            row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
            //            row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
            //            row["LocationChangedTo"] = dtRow["LocationChangedTo"];
            //            row["LocationChangedDate"] = dtRow["LocationChangedDate"];
            //            row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
            //            row["ManifestType"] = dtRow["ManifestType"];
            //            row["ManifestDate"] = dtRow["ManifestDate"];
            //            row["IsDeleted"] = dtRow["IsDeleted"];
            //            row["IsLocked"] = dtRow["IsLocked"];
            //            row["CurrentLocation"] = dtRow["CurrentLocation"];
            //            row["CurrentLocationName"] = dtRow["CurrentLocationName"];
            //            row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
            //            row["CreatedDate"] = dtRow["CreatedDate"];
            //            row["ModifiedDate"] = dtRow["ModifiedDate"];
            //            row["IsBranded"] = dtRow["IsBranded"];
            //            row["AssetTag"] = dtRow["AssetTag"];
            //            dtNewCartForStatus.Rows.Add(row);

            //        }


            //    }

            //    dtCart = dtNewCartForStatus;
            //}
            //else if (this.cboCartStatus.SelectedIndex == 1)
            //{
            //    DataTable dtNewCartForStatus = dtCart.Clone();
            //    foreach (DataRow dtRow in dtCart.Rows)
            //    {
            //        string CartID = dtRow["HumanRedableCartID"].ToString();

            //        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

            //        if (!isRetiredCart)
            //        {
            //            DataRow row = dtNewCartForStatus.NewRow();

            //            row["ID"] = dtRow["ID"];
            //            row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
            //            row["LinenMaster"] = dtRow["LinenMaster"];
            //            row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
            //            row["DateInService"] = dtRow["DateInService"];
            //            row["DateOutOfService"] = dtRow["DateOutOfService"];
            //            row["SwivelQuantity"] = dtRow["SwivelQuantity"];
            //            row["Color"] = dtRow["Color"];
            //            row["ColorVisual"] = dtRow["ColorVisual"];
            //            row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
            //            row["DateInspected"] = dtRow["DateInspected"];
            //            row["TareWeight"] = dtRow["TareWeight"];
            //            row["Size"] = dtRow["Size"];
            //            row["HangerBar"] = dtRow["HangerBar"];
            //            row["Location"] = dtRow["Location"];
            //            row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
            //            row["CustomerID"] = dtRow["CustomerID"];
            //            row["CustomerName"] = dtRow["CustomerName"];
            //            row["Created"] = dtRow["Created"];
            //            row["Modified"] = dtRow["Modified"];
            //            row["Notes"] = dtRow["Notes"];
            //            row["Manufacturer"] = dtRow["Manufacturer"];
            //            row["ModelNo"] = dtRow["ModelNo"];
            //            row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
            //            row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
            //            row["LocationChangedTo"] = dtRow["LocationChangedTo"];
            //            row["LocationChangedDate"] = dtRow["LocationChangedDate"];
            //            row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
            //            row["ManifestType"] = dtRow["ManifestType"];
            //            row["ManifestDate"] = dtRow["ManifestDate"];
            //            row["IsDeleted"] = dtRow["IsDeleted"];
            //            row["IsLocked"] = dtRow["IsLocked"];
            //            row["CurrentLocation"] = dtRow["CurrentLocation"];
            //            row["CurrentLocationName"] = dtRow["CurrentLocationName"];
            //            row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
            //            row["CreatedDate"] = dtRow["CreatedDate"];
            //            row["ModifiedDate"] = dtRow["ModifiedDate"];
            //            row["IsBranded"] = dtRow["IsBranded"];
            //            row["AssetTag"] = dtRow["AssetTag"];
            //            dtNewCartForStatus.Rows.Add(row);

            //        }


            //    }

            //    dtCart = dtNewCartForStatus;
            //}
            // Get carts only having dupliate transponder codes


            #endregion

            #region Filter the grid if transponded code is selected
            if (this.cboTransponderCode.SelectedIndex == 1)
            {
                DataTable dtNewCart = dtCart.Clone();

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    //DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
                    //dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString() ;
                    //dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();

                    string CartID = dtRow["HumanRedableCartID"].ToString();

                    if (this.cboCartStatus.SelectedIndex == 2)
                    {
                        bool isRetiredCart = BL.Cart.CheckRetiredCart(Convert.ToInt32(CartID));

                        if (isRetiredCart)
                        {
                            DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                            if (findRows.Length > 1)
                            {
                                DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                                " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                                if (findRowInNewTable.Length == 0)
                                {
                                    DataRow row = dtNewCart.NewRow();

                                    row["ID"] = dtRow["ID"];
                                    row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                    row["LinenMaster"] = dtRow["LinenMaster"];
                                    row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                    row["DateInService"] = dtRow["DateInService"];
                                    row["DateOutOfService"] = dtRow["DateOutOfService"];
                                    row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                    row["Color"] = dtRow["Color"];
                                    row["ColorVisual"] = dtRow["ColorVisual"];
                                    row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                    row["DateInspected"] = dtRow["DateInspected"];
                                    row["TareWeight"] = dtRow["TareWeight"];
                                    row["Size"] = dtRow["Size"];
                                    row["HangerBar"] = dtRow["HangerBar"];
                                    row["Location"] = dtRow["Location"];
                                    row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                    row["CustomerID"] = dtRow["CustomerID"];
                                    row["CustomerName"] = dtRow["CustomerName"];
                                    row["Created"] = dtRow["Created"];
                                    row["Modified"] = dtRow["Modified"];
                                    row["Notes"] = dtRow["Notes"];
                                    row["Manufacturer"] = dtRow["Manufacturer"];
                                    row["ModelNo"] = dtRow["ModelNo"];
                                    row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                    row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                    row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                    row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                    row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                    row["ManifestType"] = dtRow["ManifestType"];
                                    row["ManifestDate"] = dtRow["ManifestDate"];
                                    row["IsDeleted"] = dtRow["IsDeleted"];
                                    row["IsLocked"] = dtRow["IsLocked"];
                                    row["CurrentLocation"] = dtRow["CurrentLocation"];
                                    row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                    row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                    row["CreatedDate"] = dtRow["CreatedDate"];
                                    row["ModifiedDate"] = dtRow["ModifiedDate"];
                                    row["IsBranded"] = dtRow["IsBranded"];
                                    row["AssetTag"] = dtRow["AssetTag"];
                                    dtNewCart.Rows.Add(row);
                                }
                            }
                        }

                    }
                    else
                    {
                        DataRow[] findRows = dtCart.Select("MachineRedableCartID <> ''" +
                        " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                        //bool cartStatus = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dtRow["ID"].ToString()), dtRow["HumanRedableCartID"].ToString());

                        if (findRows.Length > 1)
                        {
                            DataRow[] findRowInNewTable = dtNewCart.Select("MachineRedableCartID <> ''" +
                            " AND MachineRedableCartID = '" + dtRow["MachineRedableCartID"] + "'");

                            if (findRowInNewTable.Length == 0)
                            {
                                DataRow row = dtNewCart.NewRow();

                                row["ID"] = dtRow["ID"];
                                row["MachineRedableCartID"] = dtRow["MachineRedableCartID"];
                                row["LinenMaster"] = dtRow["LinenMaster"];
                                row["HumanRedableCartID"] = dtRow["HumanRedableCartID"];
                                row["DateInService"] = dtRow["DateInService"];
                                row["DateOutOfService"] = dtRow["DateOutOfService"];
                                row["SwivelQuantity"] = dtRow["SwivelQuantity"];
                                row["Color"] = dtRow["Color"];
                                row["ColorVisual"] = dtRow["ColorVisual"];
                                row["DateTareWeightVerified"] = dtRow["DateTareWeightVerified"];
                                row["DateInspected"] = dtRow["DateInspected"];
                                row["TareWeight"] = dtRow["TareWeight"];
                                row["Size"] = dtRow["Size"];
                                row["HangerBar"] = dtRow["HangerBar"];
                                row["Location"] = dtRow["Location"];
                                row["IsMaintenanceHold"] = dtRow["IsMaintenanceHold"];
                                row["CustomerID"] = dtRow["CustomerID"];
                                row["CustomerName"] = dtRow["CustomerName"];
                                row["Created"] = dtRow["Created"];
                                row["Modified"] = dtRow["Modified"];
                                row["Notes"] = dtRow["Notes"];
                                row["Manufacturer"] = dtRow["Manufacturer"];
                                row["ModelNo"] = dtRow["ModelNo"];
                                row["MaintenanceRequsetedDate"] = dtRow["MaintenanceRequsetedDate"];
                                row["MaintenanceCompletedDate"] = dtRow["MaintenanceCompletedDate"];
                                row["LocationChangedTo"] = dtRow["LocationChangedTo"];
                                row["LocationChangedDate"] = dtRow["LocationChangedDate"];
                                row["DeliveryManifestID"] = dtRow["DeliveryManifestID"];
                                row["ManifestType"] = dtRow["ManifestType"];
                                row["ManifestDate"] = dtRow["ManifestDate"];
                                row["IsDeleted"] = dtRow["IsDeleted"];
                                row["IsLocked"] = dtRow["IsLocked"];
                                row["CurrentLocation"] = dtRow["CurrentLocation"];
                                row["CurrentLocationName"] = dtRow["CurrentLocationName"];
                                row["CurrentCustomerID"] = dtRow["CurrentCustomerID"];
                                row["CreatedDate"] = dtRow["CreatedDate"];
                                row["ModifiedDate"] = dtRow["ModifiedDate"];
                                row["IsBranded"] = dtRow["IsBranded"];
                                row["AssetTag"] = dtRow["AssetTag"];
                                dtNewCart.Rows.Add(row);
                            }
                        }
                    }

                }

                dtCart = dtNewCart;
            }

            #endregion

            // Display label for DataGridView showing number of records in DataGridView
            double filteredRowCount = dtCart.Rows.Count;
            double percentage = 0;

            if (totalRowCount > 0)
            {
                percentage = filteredRowCount / totalRowCount * 100;
                percentage = Math.Round(percentage);
            }

            if (filteredRowCount > 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }
            else if (filteredRowCount == 1)
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " row out of " + totalRowCount + " (" + percentage + "%)";
            }
            else
            {
                lblRowsOutOf.Text = "Displaying " + filteredRowCount +
                    " rows out of " + totalRowCount + " (" + percentage + "%)";
            }

            dgvCartList.Rows.Clear();
            int count = dtCart.Rows.Count;

            if (count > 0)
            {
                int j = 0;
                selectedIndex = 0;
                int rowNumber = 1;

                if (!(this.dtCart.Columns.Contains("Rownumber")))
                {
                    dtCart.Columns.Add("RowNumber", typeof(System.Int32));
                    dtCart.Columns.Add("SizeNew", typeof(System.String));
                    dtCart.Columns.Add("HangerBarNew", typeof(System.String));
                }
                foreach (DataRow dtRow in dtCart.Rows)
                {


                    //DataTable LastLocationDetails = BL.Cart.GetCartsLastLocationDetails(VC.ToInt32(dtRow["HumanRedableCartID"].ToString()));
                    //if (LastLocationDetails.Rows.Count > 0)
                    //{
                    //    dtRow["Location"] = LastLocationDetails.Rows[0]["CustomerIDTo"].ToString();
                    //    dtRow["LocationChangedDate"] = LastLocationDetails.Rows[0]["Date"].ToString();

                    //}


                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Modified"])))
                    {
                        dtRow["Modified"] = Convert.ToDateTime(VC.ToString(dtRow["Modified"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Created"])))
                    {
                        dtRow["Created"] = Convert.ToDateTime(VC.ToString(dtRow["Created"])).ToString("yyyy/MM/dd");
                    }

                    //Modified by Ravi K on 26th Apr 2013 as per the concern rasied for the Timing Dispalyed in the M.R.Location Changed Date by 12 hrs off
                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["LocationChangedDate"])))
                    {
                        dtRow["LocationChangedDate"] = Convert.ToDateTime(VC.ToString(dtRow["LocationChangedDate"])).ToString("yyyy/MM/dd H:mm");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["TareWeight"])))
                    {
                        dtRow["TareWeight"] = Convert.ToInt32(dtRow["TareWeight"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["Size"])))
                    {
                        dtRow["SizeNew"] = BL.Size.GetSize(VC.ToInt32(dtRow["Size"]));
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dtRow["HangerBar"])))
                    {
                        if (Convert.ToBoolean(dtRow["HangerBar"]))
                        {
                            dtRow["HangerBarNew"] = "Yes";
                        }
                        else
                        {
                            dtRow["HangerBarNew"] = "No";
                        }
                    }
                }

                if (orderByColumnName == "Size")
                {
                    orderByColumnName = "SizeNew";
                }
                else if (orderByColumnName == "HangerBar")
                {
                    orderByColumnName = "HangerBarNew";
                }

                if (orderbySeq)
                {
                    DataView dvSort = dtCart.DefaultView;
                    dvSort.Sort = orderByColumnName + " ASC";
                    dtCart = dvSort.ToTable();
                }
                else
                {
                    dgvCartList.SortOrder.Equals(SortOrder.Descending);
                    DataView dvSort = dtCart.DefaultView;
                    dvSort.Sort = orderByColumnName + " DESC";
                    dtCart = dvSort.ToTable();

                }

                foreach (DataRow dtRow in dtCart.Rows)
                {
                    dtRow["RowNumber"] = rowNumber;
                    rowNumber++;
                }

                // Add Data into DataGridView
                foreach (DataRow row in dtCart.Rows)
                {
                    dgvCartList.Rows.Add();

                    dgvCartList.Rows[j].Cells["RowNumber"].Value = row["RowNumber"];

                    if (VC.ToString(row["ID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["ID"].Value = VC.ToString(row["ID"]);
                        if (VC.ToInt32(row["ID"]) == id)
                        {
                            selectedIndex = VC.ToInt32(dgvCartList.Rows[j].Index);
                        }
                    }

                    if (row["HumanRedableCartID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value =
                            VC.ToInt32(row["HumanRedableCartID"]);
                    }

                    if (row["SwivelQuantity"] != null)
                    {
                        dgvCartList.Rows[j].Cells["SwivelQuantity"].Value =
                            VC.ToString(row["SwivelQuantity"]);
                    }

                    if (row["Color"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Color"].Value =
                            VC.ToString(row["Color"]);
                    }

                    if ((!string.IsNullOrEmpty(Convert.ToString(row["ColorVisual"])))
                       && (Convert.ToString(row["ColorVisual"]) != "<" +
                       Convert.ToString(Enums.SelectAllEnum.Unknown) + ">"))
                    {
                        System.Drawing.Color clr = System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColor(row["ColorVisual"].ToString()));
                        this.dgvCartList.Rows[j].Cells["Color"].Style.BackColor = clr;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.BackColor = clr;

                        System.Drawing.Color clrContras =
                            System.Drawing.ColorTranslator.FromHtml(
                            Classes.Common.ToHexColorContras(
                           Classes.Common.ToHexColor(row["ColorVisual"].ToString())));
                        Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                            Color.White : Color.Black);
                        this.dgvCartList.Rows[j].Cells["Color"].Style.ForeColor = foreColor;
                        this.dgvCartList.Rows[j].Cells["HumanRedableCartID"].Style.ForeColor = foreColor;
                    }

                    if (row["DateTareWeightVerified"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DateTareWeightVerified"].Value =
                            Convert.ToDateTime(
                            VC.ToString(row["DateTareWeightVerified"])).ToString("MM/dd/yyyy");
                    }

                    if (row["DateInspected"] != null)
                    {
                        if (Convert.ToDateTime(row["DateInspected"]) != DateTime.MinValue)
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value =
                                Convert.ToDateTime(
                                VC.ToString(row["DateInspected"])).ToShortDateString();
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["DateInspected"].Value = "          ";
                        }
                    }

                    if (row["TareWeight"] != null)
                    {
                        dgvCartList.Rows[j].Cells["TareWeight"].Value = row["TareWeight"];
                        //VC.ToString(row["TareWeight"]);
                    }

                    if (row["Size"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Size"].Value = row["SizeNew"];
                        //BL.Size.GetSize(VC.ToInt32(row["Size"]));
                    }

                    if (row["HangerBar"] != null)
                    {
                        dgvCartList.Rows[j].Cells["HangerBar"].Value = row["HangerBarNew"];

                        //if (Convert.ToBoolean(row["HangerBar"]))
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.Yes;
                        //}
                        //else
                        //{
                        //    dgvCartList.Rows[j].Cells["HangerBar"].Value = YesNoEnum.No;
                        //}
                    }

                    if (row["Location"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Location"].Value =
                            VC.ToString(row["Location"]);
                    }

                    if (row["IsMaintenanceHold"] != null)
                    {
                        if (Convert.ToBoolean(row["IsMaintenanceHold"]))
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "Yes";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsMaintenanceHold"].Value = "No";
                        }
                    }

                    if ((row["CustomerID"] != null) &&
                        (Convert.ToString(row["CustomerID"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CustomerID"].Value =
                            VC.ToString(row["CustomerID"]);
                        dgvCartList.Rows[j].Cells["CustomerName"].Value =
                            BL.Customer.GetCustomerName(Convert.ToInt32(
                            VC.ToString(row["CustomerID"])));
                    }

                    if ((row["CurrentLocation"] != null) &&
                        (Convert.ToString(row["CurrentLocation"]) != string.Empty))
                    {
                        dgvCartList.Rows[j].Cells["CurrentLocationName"].Value =
                            VC.ToString(row["CurrentLocationName"]);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Created"])))
                    {
                        dgvCartList.Rows[j].Cells["Created"].Value =
                            VC.ToString(row["Created"]);
                        //Convert.ToDateTime(VC.ToString(row["Created"])).ToString("yyyy/MM/dd");
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(row["Modified"])))
                    {
                        dgvCartList.Rows[j].Cells["Modified"].Value =
                            VC.ToString(row["Modified"]);
                        //Convert.ToDateTime(VC.ToString(row["Modified"])).ToString("yyyy/MM/dd");
                    }

                    if (row["Notes"] != null)
                    {
                        dgvCartList.Rows[j].Cells["Notes"].Value = VC.ToString(row["Notes"]);
                    }

                    if (row["MaintenanceRequsetedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceRequsetedDate"].Value =
                            VC.ToString(row["MaintenanceRequsetedDate"]);
                    }

                    if (row["MaintenanceCompletedDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["MaintenanceCompletedDate"].Value =
                            VC.ToString(row["MaintenanceCompletedDate"]);
                    }
                    if (row["LocationChangedTo"] != null)
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedTo"].Value =
                            VC.ToString(row["LocationChangedTo"]);
                    }

                    if (!string.IsNullOrEmpty(Convert.ToString(row["LocationChangedDate"])))
                    {
                        dgvCartList.Rows[j].Cells["LocationChangedDate"].Value =
                            Convert.ToDateTime(VC.ToString(row["LocationChangedDate"])).
                            ToString("yyyy/MM/dd H:mm");
                    }

                    if (row["DeliveryManifestID"] != null)
                    {
                        dgvCartList.Rows[j].Cells["DeliveryManifestID"].Value =
                            VC.ToString(row["DeliveryManifestID"]);
                    }

                    if (row["ManifestType"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestType"].Value =
                            VC.ToString(row["ManifestType"]);
                    }

                    if (row["ManifestDate"] != null)
                    {
                        dgvCartList.Rows[j].Cells["ManifestDate"].Value =
                            VC.ToString(row["ManifestDate"]);
                    }

                    if (VC.ToString(row["IsDeleted"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["IsDeleted"].Value =
                            VC.ToString(row["IsDeleted"]);
                    }

                    if (VC.ToString(row["MachineRedableCartID"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["MachineRedableCartID"].Value =
                            VC.ToString(row["MachineRedableCartID"]);
                    }

                    if (row["IsBranded"] != null)
                    {
                        if (VC.ToString(row["IsBranded"]) == "False")
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "No";
                        }
                        else
                        {
                            dgvCartList.Rows[j].Cells["IsBranded"].Value = "Yes";
                        }
                    }

                    //Added By Ravi for the AssetTag/Barcode Column
                    if (VC.ToString(row["AssetTag"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["AssetTag"].Value =
                            VC.ToString(row["AssetTag"]);
                    }

                    if (VC.ToString(row["LinenMaster"]) != null)
                    {
                        dgvCartList.Rows[j].Cells["LinenMaster"].Value =
                            VC.ToString(row["LinenMaster"]);
                    }

                    this.cartStatusEnum = BL.Cart.GetCartStatusFromMapping(Convert.ToInt32(dgvCartList.Rows[j].Cells["ID"].Value.ToString()), dgvCartList.Rows[j].Cells["HumanRedableCartID"].Value.ToString());

                    if (this.cartStatusEnum == CartStatusEnum.RETIRED)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.Pink;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.SOLD)
                    {
                        //dgvCartList.DefaultCellStyle.BackColor = Color.Red;
                        Color pastelGreen = Color.FromArgb(204, 255, 204);
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = pastelGreen;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.INTERPLANT)
                    {
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.Goldenrod;
                    }
                    else if (this.cartStatusEnum == CartStatusEnum.ONLOAN)
                    {
                        dgvCartList.Rows[j].DefaultCellStyle.BackColor = Color.RoyalBlue;
                    }


                    j++;
                    rowNumber++;
                }

                this.cartNotExitsFlag = false;
                SetGrid();
            }
            else
            {
                this.cartNotExitsFlag = true;
                this.humanReadableCartID = VC.ToInt32(this.txtHumanReadableCartIDLookup.Text.Trim());
            }
        }
    }
}

