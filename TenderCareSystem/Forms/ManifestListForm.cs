using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using System.Reflection;
namespace TenderCareSystem.Forms
{
    /// <summary>
    /// ManifestListForm.cs - File name : This class file is the code behind file 
    /// for ManifestListForm, which is used to display the list of manifests
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 18-May-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>
 
    public partial class ManifestListForm : Form
    {
        #region Variables

        private string menuName = string.Empty;
        private OperationEnum operation;
        private string id = string.Empty;
        private int selectedIndex;
        private DialogResult drResult;
        private bool handleFlag;
        private DataTable dtManifest;
        private bool ascendingFlag = false;
        private bool Descending = true;
        private string weighmasterName;
        private string driverName;
        private bool isDirectTransferEntry = false;
        #endregion Variables

        #region "Public Properties"

        public string WeighmasterName
        {
            set
            {
                this.weighmasterName = value;
            }
            get
            {
                return this.weighmasterName;
            }
        }

        public string DriverName
        {
            set
            {
                this.driverName = value;
            }
            get
            {
                return this.driverName;
            }
        }

        #endregion
        #region Constructors

        public ManifestListForm()
        {
            InitializeComponent();
        }

        public ManifestListForm(string mnuMenu)
        {
            InitializeComponent();
            this.menuName = mnuMenu;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function opens manifest form in create mode.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InCreateMode()
        {
            ManifestForm objManifestFormCreate = new ManifestForm(
                        OperationEnum.Create, this.Text, 2);
            objManifestFormCreate.ShowDialog();
            this.drResult = objManifestFormCreate.DrResult;
            this.id = objManifestFormCreate.Id;

            Cursor.Position = new Point(738, 610);

            this.AddIntoGrid();
        }

        /// <summary>
        /// Function opens manifest form in edit mode.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InEditMode()
        {
            if (this.dgvManifestsList.Rows.Count > 0)
            {
                ManifestForm objManifestFormEdit = new ManifestForm(
                    OperationEnum.Edit, this.Text, 2);
                objManifestFormEdit.Id = this.id;
                objManifestFormEdit.ShowDialog();

                this.drResult = objManifestFormEdit.DrResult;

                this.UpdateGrid();
            }
        }

        /// <summary>
        /// Function opens manifest form in view mode.
        /// Created By  : Suvarna S.    Date : 20-July-2011
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void InViewMode()
        {
            if (this.isDirectTransferEntry)
            {
                ManifestDetailPageForDX objManifestDetailPageForDx = new ManifestDetailPageForDX();
                objManifestDetailPageForDx.DirectTransferNumber = this.id;
                objManifestDetailPageForDx.ShowDialog();
            }

            else
            {
                if (this.dgvManifestsList.Rows.Count > 0)
                {
                    ManifestForm objManifestFormView = new ManifestForm(
                        OperationEnum.View, this.Text, 2);
                    objManifestFormView.DisableInViewMode();
                    objManifestFormView.Id = this.id;
                    objManifestFormView.CustomerID = Convert.ToInt32(
                        this.dgvManifestsList.SelectedRows[0].Cells["CustomerID"].Value);
                    objManifestFormView.CustomerName = Convert.ToString(
                        this.dgvManifestsList.SelectedRows[0].Cells["DeliverToName"].Value);
                    objManifestFormView.DriverID = Convert.ToInt32(
                        this.dgvManifestsList.SelectedRows[0].Cells["DriverID"].Value);
                    objManifestFormView.DriverName = Convert.ToString(
                        this.dgvManifestsList.SelectedRows[0].Cells["Driver"].Value);
                    objManifestFormView.WeighmasterID = Convert.ToInt32(
                        this.dgvManifestsList.SelectedRows[0].Cells["WeighMasterID"].Value);
                    objManifestFormView.WeighmasterName = Convert.ToString(
                        this.dgvManifestsList.SelectedRows[0].Cells["WeighMaster"].Value);
                    objManifestFormView.IsDirectTransferEntry = this.isDirectTransferEntry;
                    objManifestFormView.ShowDialog();

                    this.drResult = objManifestFormView.DrResult;

                    this.UpdateGrid();
                }
            }

        }

        /// <summary>
        /// Functions     calls ManifestForm
        /// for Viwe, Create, Edit functionality as per the operation provided
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// </summary>        
        private void CallForm()
        {
            this.isDirectTransferEntry = false;
            // Get id of selected record and set Id property of ManifestListForm
            // for view, edit and delete operation 
            // Also set selectedIndex of selected record so that when focus returns to datagridview
            // perticular record can be selected.
            this.id = string.Empty;

            if (this.dgvManifestsList.SelectedRows.Count > 0)
            {
                this.id = Convert.ToString(
                    this.dgvManifestsList.SelectedRows[0].Cells["ManifestNumber"].Value);
                this.selectedIndex = Convert.ToInt32(this.dgvManifestsList.SelectedRows[0].Index);

                if (this.id.Contains("DX"))
                {
                    this.isDirectTransferEntry = true;

                    var test  = this.id.Split('_');
                    this.id = test[0].ToString();
                }
            }

            switch (this.operation)
            {
                case OperationEnum.Create:
                    this.InCreateMode();
                    break;

                case OperationEnum.Edit:
                    this.InEditMode();
                    break;

                case OperationEnum.View:
                    this.InViewMode();
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// Function adds new row into DataGridView in create mode
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void AddIntoGrid()
        {
            this.FillGrid(false, false);
        }

        /// <summary>
        /// Function updates DataGridView in edit mode
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>        
        private void UpdateGrid()
        {
            this.FillGrid(false, false);
        }

        private string GetFilterString()
        {
            string filter = string.Empty;
            //Concat DM- because client require user to only enter number portion. added Yogesh 11-April-2019
            if (this.txtManifestNumberFrom.Text.Trim() != string.Empty)
            {
                filter = filter + " AND [ManifestNumber] >= 'DM-" + this.txtManifestNumberFrom.Text.Trim() + "'";

                if (this.txtManifestNumberTo.Text.Trim() != string.Empty)
                {
                    filter = filter + " AND [ManifestNumber] <= 'DM-" + this.txtManifestNumberTo.Text.Trim() + "'";
                }
                else
                {
                    filter = filter + " AND [ManifestNumber] <= 'DM-" + this.txtManifestNumberFrom.Text.Trim() + "'";
                }
            }

            if (Convert.ToInt32(this.cboCustomer.SelectedValue) != 0)
            {
                filter = filter + " AND [CustomerID] = '" + Convert.ToInt32(this.cboCustomer.SelectedValue) + "'";
            }

            if (Convert.ToInt32(this.cboWeighMaster.SelectedValue) != 0)
            {
                filter = filter + " AND [WeighMasterID] = " + Convert.ToInt32(this.cboWeighMaster.SelectedValue);
            }

            if (Convert.ToInt32(this.cboDriver.SelectedValue) != 0)
            {
                filter = filter + " AND [DriverID] = " + Convert.ToInt32(this.cboDriver.SelectedValue);
            }

            return filter;
        }


        private string GetFilterStringForDx()
        {
            string filter = string.Empty;
            //Concat DM- because client require user to only enter number portion. added Yogesh 11-April-2019
            if (this.txtManifestNumberFrom.Text.Trim() != string.Empty)
            {
                filter = filter + " AND DT.[DirectTransferNumber] >= 'DX-" + this.txtManifestNumberFrom.Text.Trim() + "'";

                if (this.txtManifestNumberTo.Text.Trim() != string.Empty)
                {
                    filter = filter + " AND DT.[DirectTransferNumber] <= 'DX-" + this.txtManifestNumberTo.Text.Trim() + "'";
                }
                else
                {
                    filter = filter + " AND  DT.[DirectTransferNumber] <= 'DX-" + this.txtManifestNumberFrom.Text.Trim() + "'";
                }
            }

            if (Convert.ToInt32(this.cboCustomer.SelectedValue) != 0)
            {
                filter = filter + " AND DT.FromCustomer = '" + Convert.ToInt32(this.cboCustomer.SelectedValue) + "'";
            }

            if (Convert.ToInt32(this.cboWeighMaster.SelectedValue) != 0)
            {
                filter = filter + " AND DT.WeightmasterId = " + Convert.ToInt32(this.cboWeighMaster.SelectedValue);
            }

            if (Convert.ToInt32(this.cboDriver.SelectedValue) != 0)
            {
                filter = filter + " AND DT.DriverId = " + Convert.ToInt32(this.cboDriver.SelectedValue);
            }

            return filter;
        }

        /// <summary>
        /// Function fills datagridview
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By : Suvarna S.    Date : 20-Ict-2011
        /// Mod Reason  : Checked for null when getting net wt.
        /// </summary>
        private void FillGrid(bool orderbyDate, bool orderbySeq)
        {
            DateTime dtFromDate;
            DateTime dtToDate ;
                       
            string dtFromDateTime = cboFromDateTimeHrs.Text + ":" + cboFromDateTimeMins.Text + ":00"; 
            string dtToDateTime = cboToDateTimeHrs.Text + ":" + cboToDateTimeMins.Text + ":00"; 

            
            TimeSpan fromtime = new TimeSpan(Convert.ToInt32(cboFromDateTimeHrs.Text), Convert.ToInt32(cboFromDateTimeMins.Text),00,00);
            TimeSpan totime = new TimeSpan(Convert.ToInt32(cboToDateTimeHrs.Text), Convert.ToInt32(cboToDateTimeMins.Text), 00,00);
            if (this.operation == OperationEnum.Refresh)
            {
                dtFromDate =Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));
                dtToDate = Convert.ToDateTime(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));
                dtFromDate = dtFromDate.Add(TimeSpan.Parse(dtFromDateTime));
                dtToDate = dtToDate.Add(TimeSpan.Parse(dtToDateTime));
                this.dtpDateFrom.Value = dtFromDate;
                this.dtpDateTo.Value = dtToDate;
            }
            else
            {
                //Added Yogesh Gugale 19-June-2019 date looks wiered
                dtFromDate =Convert.ToDateTime(this.dtpDateFrom.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));
                dtToDate = Convert.ToDateTime(this.dtpDateTo.Value.Date.ToString("MM/dd/yyyy HH:mm:ss"));

                dtFromDate = dtFromDate.Add(TimeSpan.Parse(dtFromDateTime));
                dtToDate = dtToDate.Add(TimeSpan.Parse(dtToDateTime));
            }

            string filter = this.GetFilterString();

            string filterDx = this.GetFilterStringForDx();

            List<Entities.ManifestViewNew> objManifest = new List<Entities.ManifestViewNew>();
            objManifest = BL.Manifest.ManifestViewSelectNew(dtFromDate, dtToDate, filter);

            dtManifest = new DataTable();

            //Added by Umesh on 19/07/2023. temp. change 
            DataTable dt = BL.Manifest.GetManifestViewSelectNewWithoutEntity(dtFromDate, dtToDate, filter);

            //Added by Umesh on 02/11/2023 for adding direct transfer entries

            DataTable dtDirectTransfer = BL.CartLocation.GetDirectTransferDeliveryReceipts(dtFromDate, dtToDate, filterDx);

            foreach (DataRow dr in dtDirectTransfer.Rows)
            {
                DataRow r = dt.NewRow();

                Entities.ManifestViewNew objManifestTemp =  new Entities.ManifestViewNew();

                EntityKey entity = new EntityKey();

                objManifestTemp.BillToName = dr["BillToName"].ToString();
                objManifestTemp.CreatedDate = Convert.ToDateTime(dr["DeliveryDate"].ToString());
                objManifestTemp.CustomerID = Convert.ToInt32(dr["CustomerID"].ToString());
                objManifestTemp.DateTime = Convert.ToDateTime(dr["DeliveryDate"].ToString());
                objManifestTemp.DateTimeDisplay = dr["DateTimeDisplay"].ToString();
                objManifestTemp.DateTimeOrderBy = dr["DateTimeOrderBy"].ToString();
                objManifestTemp.DeliverToName = dr["DeliverToName"].ToString();
                objManifestTemp.DeliveryStatus = "Delivered";
                objManifestTemp.Driver = dr["Driver"].ToString();
                objManifestTemp.DriverID = Convert.ToInt32(dr["DriverID"].ToString());
                objManifestTemp.EmptyCarts = dr["emptyCarts"].ToString();
                objManifestTemp.EntityKey = entity;
                objManifestTemp.FAndBC = "-";
                objManifestTemp.ID = Convert.ToInt32(dr["Id"].ToString());
                objManifestTemp.IsVoid = false;
                objManifestTemp.LoadedCarts = "-";
                objManifestTemp.ManifestNumber = dr["IncomingSoilNumber"].ToString() + "_DM";
                objManifestTemp.NetWeight = "-";
                objManifestTemp.NWt = "-";
                objManifestTemp.RoomC = "-";
                objManifestTemp.SpaC = "-";
                objManifestTemp.TotalCarts = dr["emptyCarts"].ToString();
                objManifestTemp.WeighMaster = dr["WeighMaster"].ToString();
                objManifestTemp.WeighMasterID = Convert.ToInt32(dr["WeighMasterID"].ToString());


                //TimeSpan sp = new TimeSpan(Convert.ToInt32(dr["DateTimeDisplay"].ToString()),30,0);
                //DateTime dtTime = Convert.ToDateTime(dr["DateTimeDisplay"].ToString());
                r["ID"] = dr["Id"];
                r["ManifestNumber"] =dr["IncomingSoilNumber"].ToString() + "_DM";
                r["DateTime"] = dr["DeliveryDate"];
                r["DateTimeOrderBy"] = dr["DateTimeOrderBy"];
                r["DateTimeDisplay"] = dr["DateTimeDisplay"];
                r["CustomerID"] = dr["CustomerID"];
                r["BillToName"] = dr["BillToName"]; 
                r["DeliverToName"] = dr["DeliverToName"];
                r["WeighMasterID"] = dr["WeighMasterID"];
                r["WeighMaster"] = dr["WeighMaster"];
                r["DriverID"] = dr["DriverID"];
                r["Driver"] = dr["Driver"]; 
                r["RoomC"]= "-";
                r["FAndBC"] = "-";
                r["SpaC"] = "-";
                r["LoadedCarts"] = "-";
                r["EmptyCarts"] = dr["emptyCarts"];
                r["TotalCarts"] = dr["emptyCarts"]; 
                r["NetWeight"]= "-"; 
                r["Bags"]= "-";
                r["DateTimeCreated"] = dr["DeliveryDate"]; 
                r["IsVoid"]= 0;
                r["CreatedDate"] = dr["DeliveryDate"];
                r["DeliveryStatus"]= "Delivered"; 
                r["Exception"]= "";
                r["NWt"] = 0;
                dt.Rows.Add(r);


                objManifest.Add(objManifestTemp);
                

            }

            if ((objManifest != null) && (objManifest.Count > 0))
            {
                dtManifest = Classes.Common.ListToDataTable(objManifest);

                dtManifest = dt;

                dtManifest.Columns.Add("EntityState");
                dtManifest.Columns.Add("EntityKey");
                string filterDT = string.Empty;

                //Added by Yogesh to change delivery status from Cancelled to Voided
                //Modified by Umesh on 18/07/2023 for getting Bag counts 
                foreach (DataRow dtRow in dtManifest.Rows)
                {
                    if (dtRow["DeliveryStatus"].ToString() == "Cancelled")
                    {
                        //commented and added by Umesh waghmare on 04/02/2023 for showing the status - mail not send
                        dtRow["DeliveryStatus"] = "Failed to send";
                    }

                    if (dtRow["Bags"].ToString() != "-")
                    {
                        int Bags = Convert.ToInt32(dtRow["Bags"].ToString());

                        if (dtRow["RoomC"].ToString() != "-")
                        {
                            dtRow["RoomC"] = Convert.ToInt32(dtRow["RoomC"].ToString()) - Bags;
                        }
                        if (dtRow["FAndBC"].ToString() != "-")
                        {
                            dtRow["FAndBC"] = Convert.ToInt32(dtRow["FAndBC"].ToString()) - Bags;
                        }
                        if (dtRow["SpaC"].ToString() != "-")
                        {
                            dtRow["SpaC"] = Convert.ToInt32(dtRow["SpaC"].ToString()) - Bags;
                        }

                    }

                    //if (!string.IsNullOrEmpty(dtRow["ManifestNumber"].ToString()))
                    //{
                    //    int BagCount = Convert.ToInt32(BL.Manifest.GetBagCountFromManifestNumber(dtRow["ManifestNumber"].ToString()));
                    //    dtRow["Bags"] = BagCount;
                    //    dtRow["LoadedCarts"] = Convert.ToInt32(dtRow["LoadedCarts"].ToString())  - Convert.ToInt32(dtRow["Bags"].ToString());

                    //    if (dtRow["RoomC"].ToString() != "-")
                    //    {
                    //        dtRow["RoomC"] = Convert.ToInt32(dtRow["RoomC"].ToString()) - Convert.ToInt32(dtRow["Bags"].ToString());
                    //    }
                    //    else if (dtRow["FAndBC"].ToString() != "-")
                    //    {
                    //        dtRow["FAndBC"] = Convert.ToInt32(dtRow["FAndBC"].ToString()) - Convert.ToInt32(dtRow["Bags"].ToString());
                    //    }
                    //    else
                    //    {
                    //        dtRow["SpaC"] = Convert.ToInt32(dtRow["SpaC"].ToString()) - Convert.ToInt32(dtRow["Bags"].ToString());
                    //    }

                    //}

                }

               if ((this.cboCustomerDivision.SelectedIndex != -1)
                    && (this.cboCustomerDivision.SelectedIndex != 0))
                {
                    switch (this.cboCustomerDivision.SelectedIndex)
                    {
                        case 1:
                            filterDT = "FAndBC <> '-'";
                            break;

                        case 2:
                            filterDT = "RoomC <> '-'";
                            break;

                        case 3:
                            filterDT = "SpaC <> '-'";
                            break;

                        default:
                            break;
                    }

                   
                    // Filter datatable
                    DataView dvFilter = dtManifest.DefaultView;
                    dvFilter.RowFilter = filterDT;
                    dtManifest = dvFilter.ToTable();
                }

                if (orderbyDate)
                {
                    if (!orderbySeq)
                    {
                        DataView dvSort = dtManifest.DefaultView;
                        dvSort.Sort = "DateTimeOrderBy ASC";
                        dtManifest = dvSort.ToTable();
                    }
                    else
                    {
                        DataView dvSort = dtManifest.DefaultView;
                        dvSort.Sort = "DateTimeOrderBy DESC";
                        dtManifest = dvSort.ToTable();
                    }
                }
                else
                {
                    DataView dvSort = dtManifest.DefaultView;
                    dvSort.Sort = "DateTimeCreated DESC";
                    dtManifest = dvSort.ToTable();
                }

                if ((dtManifest != null) && (dtManifest.Rows.Count > 0))
                {

                    this.dgvManifestsList.DataSource = dtManifest;
                    this.SetGrid();
                }
                else
                {
                    this.dgvManifestsList.DataSource = null;
                }
            }
            else
            {
                this.dgvManifestsList.DataSource = null;
            }

            this.SetTotalLabels();

         
        }

        /// <summary>
        /// Function counts for totals and displays in labels.
        /// Created By  : Suvarna S.    Date : 03-Oct-2011
        /// Modified By : Ravi K        Date : 09th Apr 2014
        /// Mod Reason  : changed foreach loop to for loop to check the performance.
        /// </summary>
        private void SetTotalLabels()
        {
            int roomTotal = 0;
            int fAndBTotal = 0;
            int spaTotal = 0;
            int loadedCartTotal = 0;
            int emptyCartTotal = 0;
            int bagsTotal = 0;
            int totalCartsTotal = 0;
            int totalNetWtTotal = 0;
            int dgvManifestListRow = 0;
            int hbCount = 0;
            if (dgvManifestsList.Rows.Count > 0)
            {
                //dgvManifestListRow = this.dgvManifestsList.Rows.Count;
                for(dgvManifestListRow = 0; dgvManifestListRow < this.dgvManifestsList.Rows.Count; dgvManifestListRow++) 
                {
                    //this.dgvManifestsList.Rows[dgvManifestListRow].Cells[
                    if (!Convert.ToBoolean(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["IsVoid"].Value))
                    {
                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["RoomC"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["RoomC"].Value) != "-"))
                        {
                            roomTotal = roomTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["RoomC"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["FAndBC"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["FAndBC"].Value) != "-"))
                        {
                            fAndBTotal = fAndBTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["FAndBC"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["SpaC"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["SpaC"].Value) != "-"))
                        {
                            spaTotal = spaTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["SpaC"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["LoadedCarts"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["LoadedCarts"].Value) != "-"))
                        {
                            loadedCartTotal = loadedCartTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["LoadedCarts"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["EmptyCarts"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["EmptyCarts"].Value) != "-"))
                        {
                            emptyCartTotal = emptyCartTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["EmptyCarts"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["TotalCarts"].Value)))
                            && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["TotalCarts"].Value) != "-"))
                        {
                            totalCartsTotal = totalCartsTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["TotalCarts"].Value);
                        }

                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["NWt"].Value)))
                             && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["NWt"].Value) != "-"))
                        {
                            totalNetWtTotal = totalNetWtTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["NWt"].Value);
                        }
                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["Bags"].Value)))
                             && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["Bags"].Value) != "-"))
                        {
                            bagsTotal = bagsTotal + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["Bags"].Value);
                        }
                        if ((!string.IsNullOrEmpty(VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["HB Count"].Value)))
                             && (VC.ToString(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["HB Count"].Value) != "-"))
                        {
                            hbCount = hbCount + VC.ToInt32(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["HB Count"].Value);
                        }

                    }
                    
                }
                
                //foreach (DataGridViewRow dgvRow in this.dgvManifestsList.Rows)
                //{
                //    if (!Convert.ToBoolean(this.dgvManifestsList.Rows[dgvManifestListRow].Cells["IsVoid"].Value))
                //    {
                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["RoomC"].Value)))
                //            && (VC.ToString(dgvRow.Cells["RoomC"].Value) != "-"))
                //        {
                //            roomTotal = roomTotal + VC.ToInt32(dgvRow.Cells["RoomC"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["FAndBC"].Value)))
                //            && (VC.ToString(dgvRow.Cells["FAndBC"].Value) != "-"))
                //        {
                //            fAndBTotal = fAndBTotal + VC.ToInt32(dgvRow.Cells["FAndBC"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["SpaC"].Value)))
                //            && (VC.ToString(dgvRow.Cells["SpaC"].Value) != "-"))
                //        {
                //            spaTotal = spaTotal + VC.ToInt32(dgvRow.Cells["SpaC"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["LoadedCarts"].Value)))
                //            && (VC.ToString(dgvRow.Cells["LoadedCarts"].Value) != "-"))
                //        {
                //            loadedCartTotal = loadedCartTotal + VC.ToInt32(dgvRow.Cells["LoadedCarts"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["EmptyCarts"].Value)))
                //            && (VC.ToString(dgvRow.Cells["EmptyCarts"].Value) != "-"))
                //        {
                //            emptyCartTotal = emptyCartTotal + VC.ToInt32(dgvRow.Cells["EmptyCarts"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["TotalCarts"].Value)))
                //            && (VC.ToString(dgvRow.Cells["TotalCarts"].Value) != "-"))
                //        {
                //            totalCartsTotal = totalCartsTotal + VC.ToInt32(dgvRow.Cells["TotalCarts"].Value);
                //        }

                //        if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NWt"].Value)))
                //             && (VC.ToString(dgvRow.Cells["NWt"].Value) != "-"))
                //        {
                //            totalNetWtTotal = totalNetWtTotal + VC.ToInt32(dgvRow.Cells["NWt"].Value);
                //        }
                //    }
                //}
            }
          
            if (roomTotal != 0)
            {
                this.lblRoomCartTotal.Text = (roomTotal > 999) ? string.Format("{0:#,#}", roomTotal) : roomTotal.ToString();
                //this.lblRoomCartTotal.Text = string.Format("{0:#,#}", roomTotal);
            }
            else
            {
                this.lblRoomCartTotal.Text = "-";
            }

            if (fAndBTotal != 0)
            {
                this.lblFAndBCartTotal.Text = (fAndBTotal > 999) ? string.Format("{0:#,#}", fAndBTotal) : fAndBTotal.ToString();
                //this.lblFAndBCartTotal.Text = string.Format("{0:#,#}", fAndBTotal);
            }
            else
            {
                this.lblFAndBCartTotal.Text = "-";
            }

            if (spaTotal != 0)
            {
                this.lblSpaCartTotal.Text = (spaTotal > 999) ? string.Format("{0:#,#}", spaTotal) : spaTotal.ToString();
                //this.lblSpaCartTotal.Text = string.Format("{0:#,#}", spaTotal);
            }
            else
            {
                this.lblSpaCartTotal.Text = "-";
            }

            if (loadedCartTotal != 0)
            {
                this.lblLoadedCartTotal.Text = (loadedCartTotal > 999) ? string.Format("{0:#,#}", loadedCartTotal) : loadedCartTotal.ToString();
                //this.lblLoadedCartTotal.Text = string.Format("{0:#,#}", loadedCartTotal);
            }
            else
            {
                this.lblLoadedCartTotal.Text = "-";
            }

            if (emptyCartTotal != 0)
            {
                this.lblEmptyCartTotal.Text = (emptyCartTotal > 999) ? string.Format("{0:#,#}", emptyCartTotal) : emptyCartTotal.ToString();
                //this.lblEmptyCartTotal.Text = string.Format("{0:#,#}", emptyCartTotal);
            }
            else
            {
                this.lblEmptyCartTotal.Text = "-";
            }

            if (totalCartsTotal != 0)
            {
                this.lblTotalCartsTotal.Text = (totalCartsTotal > 999) ? string.Format("{0:#,#}", totalCartsTotal) : totalCartsTotal.ToString();
                //this.lblTotalCartsTotal.Text = string.Format("{0:#,#}", totalCartsTotal);
            }
            else
            {
                this.lblTotalCartsTotal.Text = "-";
            }

            if (totalNetWtTotal != 0)
            {
                this.lblTotalNetWtTotal.Text = (totalNetWtTotal > 999) ? string.Format("{0:#,#}", totalNetWtTotal) : totalNetWtTotal.ToString();
                //this.lblTotalNetWtTotal.Text = string.Format("{0:#,#}", totalNetWtTotal);
            }
            else
            {
                this.lblTotalNetWtTotal.Text = "-";
            }

            if (bagsTotal != 0)
            {
                this.lblTotalBagsTotal.Text = (bagsTotal > 999) ? string.Format("{0:#,#}", bagsTotal) : bagsTotal.ToString();
                //this.lblTotalNetWtTotal.Text = string.Format("{0:#,#}", totalNetWtTotal);
            }
            else
            {
                this.lblTotalBagsTotal.Text = "-";
            }
            if (hbCount != 0)
            {
                this.lblTotalHBCount.Text = (hbCount > 999) ? string.Format("{0:#,#}", hbCount) : hbCount.ToString();
                //this.lblTotalNetWtTotal.Text = string.Format("{0:#,#}", totalNetWtTotal);
            }
            else
            {
                this.lblTotalHBCount.Text = "-";
            }

        }

        /// <summary>
        /// Function sets datagridview column visibility
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By : Ravi K        Date : 20th Jun 2013
        /// Mod Reason  : Commented the Loaded Carts Column to 
        ///               make it visible in the manifest list.
        /// </summary>
        private void SetGridColumnVisibility()
        {
            this.dgvManifestsList.Columns["ID"].Visible = false;
            this.dgvManifestsList.Columns["DateTime"].Visible = false;
            this.dgvManifestsList.Columns["CustomerID"].Visible = false;
            this.dgvManifestsList.Columns["WeighMasterID"].Visible = false;
            this.dgvManifestsList.Columns["DriverID"].Visible = false;
            this.dgvManifestsList.Columns["DateTimeOrderBy"].Visible = false;
            this.dgvManifestsList.Columns["EntityState"].Visible = false;
            this.dgvManifestsList.Columns["EntityKey"].Visible = false;
            this.dgvManifestsList.Columns["NWt"].Visible = false;
            this.dgvManifestsList.Columns["IsVoid"].Visible = false;
            this.dgvManifestsList.Columns["TotalCarts"].Visible = false;
            this.dgvManifestsList.Columns["BillToName"].Visible = false;
            this.dgvManifestsList.Columns["Exception"].Visible = false;
            this.dgvManifestsList.Columns["DateTimeCreated"].Visible = false;
            //commented as Richard requested to unhide the column display for the 
            //LoadedCarts Column on 20th Jun 2013.
            //commented as Richard requested to unhide the column display for the 
            //LoadedCarts Column on 29th Oct 2013.
            this.dgvManifestsList.Columns["LoadedCarts"].Visible = false;
        }

        /// <summary>
        /// Function sets datagridview column header text
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnHeaderText()
        {
            this.dgvManifestsList.Columns["ManifestNumber"].HeaderText = "Delivery Manifest #";
            this.dgvManifestsList.Columns["DateTimeDisplay"].HeaderText = "Departure Time";
            this.dgvManifestsList.Columns["DeliverToName"].HeaderText = "Customer";
             this.dgvManifestsList.Columns["WeighMaster"].HeaderText = "Weighmaster";
            this.dgvManifestsList.Columns["Driver"].HeaderText = "Driver";
            this.dgvManifestsList.Columns["RoomC"].HeaderText = "Rooms Carts";
            this.dgvManifestsList.Columns["FAndBC"].HeaderText = "F&B Carts";
            this.dgvManifestsList.Columns["SpaC"].HeaderText = "Spa Carts";
            this.dgvManifestsList.Columns["LoadedCarts"].HeaderText = "Total Loaded Carts";
            this.dgvManifestsList.Columns["EmptyCarts"].HeaderText = "Empty Carts";
            this.dgvManifestsList.Columns["TotalCarts"].HeaderText = "Total Carts";
            this.dgvManifestsList.Columns["NetWeight"].HeaderText = "Total Net Wt.";
            this.dgvManifestsList.Columns["CreatedDate"].HeaderText = "Email Sent";
            this.dgvManifestsList.Columns["DeliveryStatus"].HeaderText = "Email Status";
            this.dgvManifestsList.Columns["Bags"].HeaderText = "Bags";
        }

        /// <summary>
        /// Function sets datagridview column text alignment
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnAlignment()
        {
            //Added by yogesh Gugale 28-may-2019 Change the alignment of Grid as per richard inputs
            this.dgvManifestsList.Columns["ManifestNumber"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["DateTimeDisplay"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["RoomC"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["FAndBC"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["SpaC"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["LoadedCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["EmptyCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["TotalCarts"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["Bags"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["HB Count"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>
        /// Function sets datagridview column header text alignment
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnHeaderTextAlignment()
        {
            //Added by Yogesh Gugale 28-May-2019 changed the column header text alignment as per richard inputs
            this.dgvManifestsList.Columns["ManifestNumber"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["DateTimeDisplay"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["RoomC"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["FAndBC"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["SpaC"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["LoadedCarts"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["EmptyCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["TotalCarts"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["Bags"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvManifestsList.Columns["HB Count"].HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;

        }

        /// <summary>
        /// Function sets datagridview column display index
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnDisplayIndex()
        {
            this.dgvManifestsList.Columns["ID"].DisplayIndex = 0;
            this.dgvManifestsList.Columns["ManifestNumber"].DisplayIndex = 1;
            this.dgvManifestsList.Columns["CustomerID"].DisplayIndex = 2;
            this.dgvManifestsList.Columns["DeliverToName"].DisplayIndex = 3;
            this.dgvManifestsList.Columns["DateTimeDisplay"].DisplayIndex = 4;
            this.dgvManifestsList.Columns["RoomC"].DisplayIndex = 5;
            this.dgvManifestsList.Columns["FAndBC"].DisplayIndex = 6;
            this.dgvManifestsList.Columns["SpaC"].DisplayIndex = 7;
            this.dgvManifestsList.Columns["LoadedCarts"].DisplayIndex = 8;
            this.dgvManifestsList.Columns["EmptyCarts"].DisplayIndex = 9;
            this.dgvManifestsList.Columns["Bags"].DisplayIndex = 10;
            this.dgvManifestsList.Columns["TotalCarts"].DisplayIndex = 11;
            this.dgvManifestsList.Columns["NetWeight"].DisplayIndex = 12;
            this.dgvManifestsList.Columns["HB Count"].DisplayIndex = 13;
            this.dgvManifestsList.Columns["WeighMasterID"].DisplayIndex = 14;
            this.dgvManifestsList.Columns["WeighMaster"].DisplayIndex = 15;
            this.dgvManifestsList.Columns["DriverID"].DisplayIndex = 16;
            this.dgvManifestsList.Columns["Driver"].DisplayIndex = 17;
            this.dgvManifestsList.Columns["EntityState"].DisplayIndex = 18;
            this.dgvManifestsList.Columns["EntityKey"].DisplayIndex = 19;
            this.dgvManifestsList.Columns["DateTime"].DisplayIndex = 22;
            this.dgvManifestsList.Columns["DateTimeCreated"].DisplayIndex = 23;
            
            
        }

        /// <summary>
        /// Function sets datagridview column width
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnWidth()
        {
            this.dgvManifestsList.Columns["ManifestNumber"].Width =
                ((this.dgvManifestsList.Width * 10) / 100);
            this.dgvManifestsList.Columns["DateTimeDisplay"].Width =
                ((this.dgvManifestsList.Width * 10) / 100);
            this.dgvManifestsList.Columns["DeliverToName"].Width =
                ((this.dgvManifestsList.Width * 15) / 100);
            this.dgvManifestsList.Columns["WeighMaster"].Width =
                ((this.dgvManifestsList.Width * 8) / 100);
            this.dgvManifestsList.Columns["Driver"].Width =
                ((this.dgvManifestsList.Width * 8) / 100);
            this.dgvManifestsList.Columns["LoadedCarts"].Width =
                ((this.dgvManifestsList.Width * 6) / 100);
            this.dgvManifestsList.Columns["EmptyCarts"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
            this.dgvManifestsList.Columns["TotalCarts"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
            this.dgvManifestsList.Columns["RoomC"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
            this.dgvManifestsList.Columns["FAndBC"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
            this.dgvManifestsList.Columns["SpaC"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
            this.dgvManifestsList.Columns["Bags"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);

            this.dgvManifestsList.Columns["NetWeight"].Width =
                ((this.dgvManifestsList.Width * 7) / 100);
            this.dgvManifestsList.Columns["CreatedDate"].Width =
               ((this.dgvManifestsList.Width * 11) / 100);
            this.dgvManifestsList.Columns["HB Count"].Width =
                ((this.dgvManifestsList.Width * 5) / 100);
        }

        /// <summary>
        /// Function does datagridview settings
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By : Ravi K        Date : 10th Jan 2013
        /// Mod Reason  : Modified the Date Time format for Created Date
        ///               as it indicates Email Sent Value.
        /// Modified By : Ravi K        Date : 13th Feb 2013
        /// Remarks     : Implemented Changes to split the Drivername 
        ///               and Weighmaster Name in the Manifest List Grid.
        /// </summary>
        private void SetGrid()
        {
            this.SetGridColumnVisibility();
            this.SetGridColumnHeaderText();
            this.SetGridColumnAlignment();
            this.SetGridColumnHeaderTextAlignment();
            this.SetGridColumnDisplayIndex();
            this.SetGridColumnWidth();

            if ((this.operation == OperationEnum.Edit)
                || (this.operation == OperationEnum.View))
            {
                if (selectedIndex < this.dgvManifestsList.Rows.Count)
                {
                    this.dgvManifestsList.Rows[this.selectedIndex].Cells["ManifestNumber"].Selected = true;
                }
                else
                {
                    this.dgvManifestsList.Rows[this.dgvManifestsList.Rows.Count - 1].Cells["ManifestNumber"].Selected = true;
                }
            }
            else if ((this.operation == OperationEnum.Create)
                && (this.drResult != System.Windows.Forms.DialogResult.OK))
            {
                this.dgvManifestsList.Rows[this.selectedIndex].Cells["ManifestNumber"].Selected = true;
            }

            foreach (DataGridViewRow dgvRow in this.dgvManifestsList.Rows)
            {
                if (Convert.ToBoolean(dgvRow.Cells["Isvoid"].Value))
                {
                    dgvRow.Cells["ManifestNumber"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["DateTimeDisplay"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["DeliverToName"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["WeighMaster"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["Driver"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["RoomC"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["FAndBC"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["SpaC"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["LoadedCarts"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["EmptyCarts"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["TotalCarts"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["Bags"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["NetWeight"].Style.ForeColor = Color.Red;
                    dgvRow.Cells["CreatedDate"].Style.ForeColor = Color.Red;

                }

                try
                {
                    if ((!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NetWeight"].Value)))
                         && ((VC.ToString(dgvRow.Cells["NetWeight"].Value) != "-") && (VC.ToString(dgvRow.Cells["NetWeight"].Value) != "0")))
                    {
                        dgvRow.Cells["NWt"].Value = Convert.ToDecimal(dgvRow.Cells["NetWeight"].Value);

                            int netWt = VC.ToInt32(dgvRow.Cells["NetWeight"].Value);
                            dgvRow.Cells["NetWeight"].Value = string.Format("{0:#,###,###.##}", netWt);
                    }
                    else
                    {
                      
                        dgvRow.Cells["NWt"].Value =  0;
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["CreatedDate"].Value)))
                    {
                        dgvRow.Cells["CreatedDate"].Value = Convert.ToDateTime(dgvRow.Cells["CreatedDate"].Value).ToString("MM/dd/yyyy HH:mm");
                    }
                    else
                    {
                        dgvRow.Cells["CreatedDate"].Value = string.Empty;
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Driver"].Value)))
                    {
                        //Commented by Ravi K on 15th Oct 2013 as the splitting was implemented in SQL queries.
                        //string[] SplitDriverName = dgvRow.Cells["Driver"].Value.ToString().Trim().Split(' ');

                        //if (SplitDriverName.Length == 1)
                        //{
                        //    this.DriverName = SplitDriverName[0];
                        //}
                        //else
                        //{
                        //    if (!string.IsNullOrEmpty(SplitDriverName[1]))
                        //    {
                        //        this.DriverName = SplitDriverName[0] + " " + SplitDriverName[1].Substring(0, 1) + ".";
                        //    }
                        //    else
                        //    {
                        //        this.DriverName = SplitDriverName[0] + " " + SplitDriverName[2].Substring(0, 1) + ".";
                        //    }
                        //}
                        dgvRow.Cells["Driver"].Value = VC.ToString(dgvRow.Cells["Driver"].Value);
                    }
                    else
                    {
                        dgvRow.Cells["Driver"].Value = string.Empty;
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["Weighmaster"].Value)))
                    {
                        //Commented by Ravi K on 15th Oct 2013 as the splitting was implemented in SQL queries.
                        //string[] SplitWeighmasterName = dgvRow.Cells["Weighmaster"].Value.ToString().Trim().Split(' ');

                        //if (SplitWeighmasterName.Length == 1)
                        //{
                        //    this.WeighmasterName = SplitWeighmasterName[0];
                        //}
                        //else
                        //{
                        //    if (!string.IsNullOrEmpty(SplitWeighmasterName[1]))
                        //    {
                        //        this.WeighmasterName = SplitWeighmasterName[0] + " " + SplitWeighmasterName[1].Substring(0, 1) + ".";
                        //    }
                        //    else
                        //    {
                        //        this.WeighmasterName = SplitWeighmasterName[0] + " " + SplitWeighmasterName[2].Substring(0, 1) + ".";
                        //    }
                        //}

                        dgvRow.Cells["Weighmaster"].Value = VC.ToString(dgvRow.Cells["Weighmaster"].Value);
                    }
                    else
                    {
                        dgvRow.Cells["WeighMaster"].Value = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    throw new ArgumentException(ex.Message);
                }
            }
        }

        /// <summary>
        /// Funtion to clear filters.
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void ClearFilters()
        {
            this.FillGrid(false, false);
        }

        /// <summary>
        /// Funtion does form load settings
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void OnFormLoad()
        {

            this.Text = Classes.Common.FormCaption(this.menuName + "\\" + this.Text);

            //this.dtpDateFrom.Value = DateTime.Now.AddDays(-1);
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, SelectAllEnum.All);
          
            // Added by Yogesh Gugale 29-June-2019 to set default customer for ALL
            //this.cboCustomer.SelectedValue = 21;
            this.cboCustomer.SelectedIndex = 0;
            this.cboFromDateTimeHrs.SelectedIndex = 5;
            this.cboFromDateTimeMins.SelectedIndex = 0;
            this.cboToDateTimeHrs.SelectedIndex = 5;
            this.cboToDateTimeMins.SelectedIndex = 0;
            BL.CustomerDivision.FillDivisionCombobox(this.cboCustomerDivision, true, SelectAllEnum.All);
            BL.User.FillUserComboboxForWM(this.cboWeighMaster, true, SelectAllEnum.All);
            BL.User.FillUserComboboxForDriver(this.cboDriver, true, SelectAllEnum.All);

            //uncommented by Umesh on 02/07/2023 as per Richard
            this.chkSameAsDateFrom.Checked = false;
            this.dtpDateTo.Value = DateTime.Now.AddDays(+1);

            //Added by Umesh on 07/08/2023 to set from date as previous if its early than 5 AM

            if (DateTime.Now.Hour < 5)
            {
                this.dtpDateFrom.Value = DateTime.Now.AddDays(-1);
                this.dtpDateTo.Value = DateTime.Now;
            }


            this.FillGrid(false, false);

            Cursor.Position = new Point(525, 610);

            if ((TenderCareInformationSystemForm.UserType == 1)
                || (TenderCareInformationSystemForm.UserType == 10) || (TenderCareInformationSystemForm.UserType == 2))
            {
                this.lblTotalNetWtTotal.Visible = true;
            }
            else
            {
                this.lblTotalNetWtTotal.Visible = false;
            }
        }

        /// <summary>
        /// Funtion does datagridview cell mouse click action.
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void PerformManifestsListCellMouseClick(int columnIndex)
        {
            this.dgvManifestsList.Columns[columnIndex].SortMode =
                        DataGridViewColumnSortMode.Programmatic;

            if (!ascendingFlag)
            {
                this.FillGrid(true, false);
                this.ascendingFlag = true;
            }
            else
            {
                this.FillGrid(true, true);
                this.ascendingFlag = false;
            }
        }

        /// <summary>
        /// Funtion will check if DM is printed, If not update printed flag and restarted application.
        /// Created By  : Suvarna S.    Date : 26-Dec-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void CheckDMIsPrinted()
        {
            //bool isPrinted = BL.Manifest.IsManifestPrinted(this.id);

            //if (!isPrinted)
            {
                // Update is printed flag
                BL.Manifest.ManifestUpdatePrintedFlag(this.id, true);

                foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("TCIS.exe"))
                {
                    try
                    {
                        p.Kill();
                    }
                    catch (Win32Exception winException)
                    {
                        Console.WriteLine(winException);
                        // process was terminating or can't be terminated - deal with it
                    }
                    catch (InvalidOperationException invalidException)
                    {
                        Console.WriteLine(invalidException);
                        // process has already exited - might be able to let this one go
                    }
                }

                Application.Restart();
            }
        }

        #endregion Functions

        #region Events

        private void ManifestListForm_Load(object sender, EventArgs e)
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

        private void ManifestListForm_KeyDown(object sender, KeyEventArgs e)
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
                        //this.FillGrid(false, false);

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

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.operation = OperationEnum.View;
                this.CallForm();
                //Commented by Ravi K on 19th Jun 2013 as the cursor position 
                //is tend to set the location on the Close Button.
                this.Cursor = Cursors.Default;
                //Cursor.Position = new Point(738, 610);

                // Check if DM is printed, If not update printed flag and restarted application.
                //this.CheckDMIsPrinted();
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

                if (this.drResult == System.Windows.Forms.DialogResult.OK)
                {
                    // Check if DM is printed, If not update printed flag and restarted application.
                    this.CheckDMIsPrinted();
                }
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
                this.Close();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Print;
                this.CallForm();
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void dgvManifestsList_KeyPress(object sender, KeyPressEventArgs e)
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

        private void dgvManifestsList_KeyDown(object sender, KeyEventArgs e)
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

        private void dgvManifestsList_CellMouseDoubleClick(object sender
            , DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    this.btnView.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtManifestNumberFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid(false, false);
                }
                else
                {
                    if (char.IsDigit(e.KeyChar) || e.KeyChar == 46 || e.KeyChar == 8)
                        e.Handled = false;
                    else
                        e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void txtManifestNumberTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid(false, false);
                }
                else
                {
                    if (char.IsDigit(e.KeyChar) || e.KeyChar == 46 || e.KeyChar == 8)
                        e.Handled = false;
                    else
                        e.Handled = true;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dtpDateFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid(false, false);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void dtpDateTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == 13)
                {
                    this.FillGrid(false, false);
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid(false, false);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboWeighMaster_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid(false, false);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void cboDriver_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid(false, false);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
       
        /// <summary>
        /// 
        /// </summary>
        /// Modified By: Ravi k         Date: 06th Dec 2012
        /// Reason: to disable "EditDm" button when the user selects a void Transaction in Recent DM's
        /// <param name="sender">sender</param>
        /// <param name="e">DataGridViewCellMouseEventArgs</param>
        private void dgvManifestsList_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if ((e.ColumnIndex == 7) && (e.RowIndex == -1))
                {
                    this.PerformManifestsListCellMouseClick(e.ColumnIndex);
                }
                else
                {
                    //Added the if condition to Sort the following column properly. --Yogesh 11-April-2019
                    if ((this.dgvManifestsList.Columns[e.ColumnIndex].Name == "NetWeight" ||
                        this.dgvManifestsList.Columns[e.ColumnIndex].Name == "EmptyCarts" ||
                        this.dgvManifestsList.Columns[e.ColumnIndex].Name == "SpaC" ||
                        this.dgvManifestsList.Columns[e.ColumnIndex].Name == "FAndBC" ||
                        this.dgvManifestsList.Columns[e.ColumnIndex].Name == "RoomC") && (e.RowIndex == -1))
                    {
                        // to Sort the above column properly without comma and -
                        //DataTable dtCloned = dtManifest.Clone();

                        //dtCloned.Columns[e.ColumnIndex].DataType = Type.GetType("System.Int32");
                        //foreach (DataRow row in dtManifest.Rows)
                        //{
                        //    if (row["NetWeight"].ToString().Contains(","))
                        //        row["NetWeight"] = row["NetWeight"].ToString().Replace(",", "");
                        //    dtCloned.ImportRow(row);
                        //}

                        //DataView dv = dtCloned.DefaultView;
                        //if (Descending)
                        //{
                        //    dv.Sort = dtCloned.Columns[e.ColumnIndex].ColumnName + " DESC";
                        //    Descending = false;
                        //}
                        //else
                        //{
                        //    dv.Sort = dtCloned.Columns[e.ColumnIndex].ColumnName + " ASC";
                        //    Descending = true;
                        //}

                        //But Richard recommeded to Sort the above column properly with comma and -
                        //Do the following changes
                        int colindex = 0;
                        dtManifest.Columns.Add("ForSort", typeof(System.Int32));
                        dtManifest.AcceptChanges();
                        DataTable dtCloned = dtManifest.Clone();
                        colindex = dtManifest.Columns.IndexOf("ForSort");
                        foreach (DataRow row in dtManifest.Rows)
                        {
                            if (row[e.ColumnIndex].ToString().Contains(","))
                            {
                                string str = row[e.ColumnIndex].ToString();
                                row[colindex] = str.Replace(",", "");
                            }
                            else
                                if (row[e.ColumnIndex].ToString().Contains("-"))
                                row[colindex] = 0;
                            else
                                row[colindex] = row[e.ColumnIndex].ToString();

                            dtCloned.ImportRow(row);
                        }
                        DataView dv = dtCloned.DefaultView;
                        if (Descending)
                        {
                            dv.Sort = dtCloned.Columns[colindex].ColumnName + " DESC";
                            Descending = false;
                        }
                        else
                        {
                            dv.Sort = dtCloned.Columns[colindex].ColumnName + " ASC";
                            Descending = true;
                        }
                        DataTable dt = dv.ToTable();
                        dt.Columns.Remove("ForSort");
                        dt.AcceptChanges();

                        this.dgvManifestsList.Columns[e.ColumnIndex].SortMode =
                         DataGridViewColumnSortMode.NotSortable;

                        this.dgvManifestsList.DataSource = dt;
                        dtManifest.Columns.Remove("ForSort");
                        dtManifest.AcceptChanges();

                        this.SetGridColumnVisibility();
                        this.SetGridColumnHeaderText();
                        this.SetGridColumnAlignment();
                        this.SetGridColumnHeaderTextAlignment();
                        this.SetGridColumnDisplayIndex();
                        this.SetGridColumnWidth();

                        foreach (DataGridViewRow dgvRow in this.dgvManifestsList.Rows)
                        {
                            if (Convert.ToBoolean(dgvRow.Cells["Isvoid"].Value))
                            {
                                dgvRow.Cells["ManifestNumber"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["DateTimeDisplay"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["DeliverToName"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["WeighMaster"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["Driver"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["RoomC"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["FAndBC"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["SpaC"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["LoadedCarts"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["EmptyCarts"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["TotalCarts"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["NetWeight"].Style.ForeColor = Color.Red;
                                dgvRow.Cells["CreatedDate"].Style.ForeColor = Color.Red;

                            }
                        }

                    }
                    //End code by --Yogesh 11-April-2019
                    else
                    {
                        this.dgvManifestsList.Columns[e.ColumnIndex].SortMode =
                           DataGridViewColumnSortMode.Automatic;
                    }
                }
                //written by Ravi on 06th Dec 2012 to disable EditDm button when the user selects a void Transaction
                if (e.RowIndex != -1)
                {
                    if (Convert.ToBoolean(dgvManifestsList.Rows[e.RowIndex].Cells["IsVoid"].Value))
                    {
                        btnEditDM.Enabled = false;
                    }
                    else
                    {
                        btnEditDM.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(dgvManifestsList.Rows[e.RowIndex].Cells["CreatedDate"].Value.ToString()))
                    {
                        btnEditDM.Enabled = false;
                    }
                    else
                    {
                        btnEditDM.Enabled = true;
                    }
                }

            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }


        bool valueChanged = false;

        private void dtpDateFrom_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                valueChanged = true;

                chkSameAsDateFrom_CheckedChanged(sender, e);
                //if (this.chkSameAsDateFrom.Checked)
                //{
                //    this.dtpDateTo.Value = this.dtpDateFrom.Value;
                //}

                //this.FillGrid(false, false);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void chkSameAsDateFrom_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkSameAsDateFrom.Checked)
                {
                    this.dtpDateTo.Value = this.dtpDateFrom.Value;
                    this.dtpDateTo.Enabled = false;
                }
                else
                {
                    //this.dtpDateTo.Value = DateTime.Now;
                    this.dtpDateTo.Enabled = true;
                }

                if (valueChanged)
                {
                    //this.FillGrid(false, false);
                    valueChanged = false;
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnEditDM_Click(object sender, EventArgs e)
        {
            try
            {
                this.operation = OperationEnum.Edit;
                this.CallForm();
                Cursor.Position = new Point(738, 610);
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }

        private void cboCustomerDivision_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                this.FillGrid(false, false);
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        /// <summary>
        /// Modified by: Ravi K     Date:23rd Oct 2013
        /// Remarks: Added coede to change the Cursor
        ///          to wait Cursor.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPercentVariance_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (this.dgvManifestsList.SelectedRows.Count > 0)
                {
                    string manifestNumber = string.Empty;
                    string divs = string.Empty;

                    int index = this.dgvManifestsList.SelectedRows[0].Index;

                    if (Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["RoomC"].Value) != "-")
                    {
                        if (string.IsNullOrEmpty(divs))
                        {
                            divs = "1";
                        }
                        else
                        {
                            divs = divs + "," + "1";
                        }
                    }

                    if (Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["FAndBC"].Value) != "-")
                    {
                        if (string.IsNullOrEmpty(divs))
                        {
                            divs = "2";
                        }
                        else
                        {
                            divs = divs + "," + "2";
                        }
                    }

                    if (Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["SpaC"].Value) != "-")
                    {
                        if (string.IsNullOrEmpty(divs))
                        {
                            divs = "3";
                        }
                        else
                        {
                            divs = divs + "," + "3";
                        }
                    }

                    int customerID = 0;

                    if (!string.IsNullOrEmpty(Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["CustomerID"].Value)))
                    {
                        customerID = Convert.ToInt32(this.dgvManifestsList.SelectedRows[0].Cells["CustomerID"].Value);
                    }

                    DataTable dtPercentVarianceEnabledLinenItems =
                        BL.LinenItem.LinenItemSelectForCustomerCategories(
                        customerID, divs);

                    if ((dtPercentVarianceEnabledLinenItems != null)
                        && (dtPercentVarianceEnabledLinenItems.Rows.Count > 0))
                    {
                        LinenItemPercentVarianceTestEnabledForm objLinenItems =
                            new LinenItemPercentVarianceTestEnabledForm(dtPercentVarianceEnabledLinenItems
                            , Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["ManifestNumber"].Value)
                            , Convert.ToDecimal(this.dgvManifestsList.SelectedRows[0].Cells["NetWeight"].Value)
                            , 1, ""
                            , Convert.ToDateTime(this.dgvManifestsList.SelectedRows[0].Cells["DateTimeDisplay"].Value)
                            , Convert.ToDateTime(this.dgvManifestsList.SelectedRows[0].Cells["DateTimeDisplay"].Value)
                            , divs
                            , Convert.ToInt32(this.dgvManifestsList.SelectedRows[0].Cells["CustomerID"].Value)
                            , Convert.ToString(this.dgvManifestsList.SelectedRows[0].Cells["DeliverToName"].Value));
                        objLinenItems.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("No items are enabled for % Variance test.", "", MessageBoxButtons.OK);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Written By: Ravi K
        /// Date: 21st Feb 2013
        /// Remarks: Provided a Button to Refresh the Data in the DMList
        ///          to Check if there were any latest DM's
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.operation = OperationEnum.Refresh;
            OnFormLoad();
            this.operation = 0;
        }


        #endregion Events

        private void dgvManifestsList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void dgvManifestsList_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

        }

       
    }
}