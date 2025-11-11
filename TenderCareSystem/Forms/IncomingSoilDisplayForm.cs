using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    /// <summary>
    /// IncomingSoilDisplayForm.cs - File name : This class file is the code behind file 
    /// for IncomingSoilDisplayForm, which is used to display the details of Incoming Soil
    /// for selected incoming soil id
    /// </summary>
    /// <remarkds>
    /// </remarkds>
    /// <history>
    /// Created By      : Suvarna S.
    /// Created Date    : 29-August-2011
    /// Modified By     : 
    /// Modified Date   : 
    /// Modified Reason : 
    /// </history>

    public partial class IncomingSoilDisplayForm : Form
    {
        #region Variables

        private string caption = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private string deliverToName = string.Empty;
        private string weighmasterName = string.Empty;
        private string driverName = string.Empty;
        private string dateTimeProcessed = string.Empty;
        private string pickupDateTime = string.Empty;
        private bool isDirectTransferEntry = false;

        #endregion Variables




        #region Constructors

        public IncomingSoilDisplayForm()
        {
            InitializeComponent();
        }

        public IncomingSoilDisplayForm(string cap, string inSoilNumber, string custName, string wmName
                            , string drvrName, string dtProcessed, string dtPickedup, bool isDirectTransferEntry)
        {
            InitializeComponent();
            this.caption = cap;
            this.incomingSoilNumber = inSoilNumber;
            this.deliverToName = custName;
            this.weighmasterName = wmName;
            this.driverName = drvrName;
            this.dateTimeProcessed = dtProcessed;
            this.pickupDateTime = dtPickedup;
            this.isDirectTransferEntry = isDirectTransferEntry;
        }

        #endregion Constructors

        #region Functions

        /// <summary>
        /// Function does grid settings.
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date :
        /// Mod Reason  :
        /// </summary>
        private void Setgrid()
        {
            this.dgvISCarts.Columns["ID"].Visible = false;
            this.dgvISCarts.Columns["LinenTypeID"].Visible = false;
            this.dgvISCarts.Columns["ColorVisual"].Visible = false;
            this.dgvISCarts.Columns["CustomerDivisionID"].Visible = false;
            this.dgvISCarts.Columns["IncomingSoilNumber"].Visible = false;
            this.dgvISCarts.Columns["MachineReadableCartID"].Visible = false;
            this.dgvISCarts.Columns["UserID"].Visible = false;
            this.dgvISCarts.Columns["IsSoiledIn"].Visible = false;
            this.dgvISCarts.Columns["IsDeleted"].Visible = false;
            this.dgvISCarts.Columns["IsCartManualyEntered"].Visible = false;
            //added by Umesh on 03/08/2022
            this.dgvISCarts.Columns["Division"].Visible = false;


            this.dgvISCarts.Columns["LinenType"].HeaderText = "Type";
            this.dgvISCarts.Columns["Division"].HeaderText = "Cost Center";
            this.dgvISCarts.Columns["HumanReadableCartID"].HeaderText = "Cart ID#";
            this.dgvISCarts.Columns["Color"].HeaderText = "Cart Color";
            this.dgvISCarts.Columns["GrossWeight"].HeaderText = "Gross Wt.";
            this.dgvISCarts.Columns["TareWeight"].HeaderText = "Tare Wt.";
            this.dgvISCarts.Columns["NetWeight"].HeaderText = "Net Wt.";

            //this.dgvISCarts.Columns["LinenType"].DisplayIndex = 1;
            
            //commented and added by Umesh on 05/08/2022
            //this.dgvISCarts.Columns["Division"].DisplayIndex = 2;

            this.dgvISCarts.Columns["Seq"].DisplayIndex = 1;
            this.dgvISCarts.Columns["LinenType"].DisplayIndex = 8;
            this.dgvISCarts.Columns["DateTimeProcessed"].DisplayIndex = 2;
            this.dgvISCarts.Columns["HumanReadableCartID"].DisplayIndex = 3;
            this.dgvISCarts.Columns["Color"].DisplayIndex = 4;
            this.dgvISCarts.Columns["GrossWeight"].DisplayIndex = 5;
            this.dgvISCarts.Columns["TareWeight"].DisplayIndex = 6;
            this.dgvISCarts.Columns["NetWeight"].DisplayIndex = 7;


            this.dgvISCarts.Columns["GrossWeight"].ValueType = typeof(Int32);
            this.dgvISCarts.Columns["GrossWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvISCarts.Columns["TareWeight"].ValueType = typeof(Int32);
            this.dgvISCarts.Columns["TareWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvISCarts.Columns["NetWeight"].ValueType = typeof(Int32);
            this.dgvISCarts.Columns["NetWeight"].DefaultCellStyle.Format = "#,#";

            //Added by Umesh on 23/07/2022
            //this.dgvISCarts.Columns["GrossWeight"].ReadOnly = false;

            
            this.dgvISCarts.Columns["HumanReadableCartID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["GrossWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["TareWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["NetWeight"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["LinenType"].DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["DateTimeProcessed"].DefaultCellStyle.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["Seq"].DefaultCellStyle.Alignment =
             DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["Color"].DefaultCellStyle.Alignment =
              DataGridViewContentAlignment.MiddleCenter;


            this.dgvISCarts.Columns["HumanReadableCartID"].HeaderCell.Style.Alignment =
              DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["GrossWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["TareWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["NetWeight"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["LinenType"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["DateTimeProcessed"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;
            this.dgvISCarts.Columns["Color"].HeaderCell.Style.Alignment =
               DataGridViewContentAlignment.MiddleRight;

            //this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic,System.Drawing.GraphicsUnit.Point, ((byte)(204)));

            this.dgvISCarts.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Bold);
            //this.dgvISCarts.ColumnHeadersDefaultCellStyle.Font = new Font(DataGridView.DefaultFont, FontStyle.Italic);

            this.dgvISCarts.Columns["LinenType"].Width = ((this.dgvISCarts.Width * 8) / 100);
            this.dgvISCarts.Columns["DateTimeProcessed"].Width = ((this.dgvISCarts.Width * 20) / 100);
            this.dgvISCarts.Columns["HumanReadableCartID"].Width = ((this.dgvISCarts.Width * 10) / 100);
            this.dgvISCarts.Columns["Color"].Width = ((this.dgvISCarts.Width * 14) / 100);
            this.dgvISCarts.Columns["GrossWeight"].Width = ((this.dgvISCarts.Width * 14) / 100);
            this.dgvISCarts.Columns["TareWeight"].Width = ((this.dgvISCarts.Width * 14) / 100);
            this.dgvISCarts.Columns["NetWeight"].Width = ((this.dgvISCarts.Width * 14) / 100);
            this.dgvISCarts.Columns["Seq"].Width = ((this.dgvISCarts.Width * 6) / 100);

            //foreach (DataGridViewColumn dc in dgvISCarts.Columns)
            //{
            //    if (dc.Index.Equals(10))
            //    {
            //        dc.ReadOnly = false;   
            //    }
            //    else
            //    {
            //        dc.ReadOnly = true;
            //    }
            //}

            foreach (DataGridViewRow row in this.dgvISCarts.Rows)
            {
                if (!string.IsNullOrEmpty(VC.ToString(row.Cells["ColorVisual"].Value)))
                {
                    row.Cells["Color"].Style.BackColor = System.Drawing.ColorTranslator.FromHtml(
                                    Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value)));

                    System.Drawing.Color clrContras =
                        System.Drawing.ColorTranslator.FromHtml(Classes.Common.ToHexColorContras(
                        Classes.Common.ToHexColor(VC.ToString(row.Cells["ColorVisual"].Value))));

                    Color foreColor = (Classes.Common.PerceivedBrightness(clrContras) > 130 ?
                        Color.White : Color.Black);

                    row.Cells["Color"].Style.ForeColor = foreColor;

                }

                /*if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    if (!string.IsNullOrEmpty(Convert.ToString(row.Cells["MachineReadableCartID"].Value)))
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                    }
                }*/

                if (Convert.ToBoolean(row.Cells["IsCartManualyEntered"].Value))
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Red;
                }
                else
                {
                    row.Cells["HumanReadableCartID"].Style.ForeColor = Color.Purple;
                }

               
            }
        }

        private DataTable dtVwIncomingSoilDetail;

        /// <summary>
        /// Function will add columns to datatable for pending list.
        /// Created By  : Suvarna S.    Date : 17-April-2012
        /// Modified By :               Date : 
        /// Mod Reason  : 
        /// </summary>
        private void AddColumnsToDataTable()
        {
            this.dtVwIncomingSoilDetail = new DataTable();
            this.dtVwIncomingSoilDetail.Columns.Add("ID", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("Seq", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("IncomingSoilNumber");
            this.dtVwIncomingSoilDetail.Columns.Add("LinenTypeID");
            this.dtVwIncomingSoilDetail.Columns.Add("LinenType");
            this.dtVwIncomingSoilDetail.Columns.Add("CustomerDivisionID");
            this.dtVwIncomingSoilDetail.Columns.Add("Division");
            this.dtVwIncomingSoilDetail.Columns.Add("HumanReadableCartID");
            this.dtVwIncomingSoilDetail.Columns.Add("MachineReadableCartID");
            this.dtVwIncomingSoilDetail.Columns.Add("Color");
            this.dtVwIncomingSoilDetail.Columns.Add("ColorVisual");
            this.dtVwIncomingSoilDetail.Columns.Add("GrossWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("TareWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("NetWeight", typeof(System.Int32));
            this.dtVwIncomingSoilDetail.Columns.Add("UserID");
            this.dtVwIncomingSoilDetail.Columns.Add("IsSoiledIn", typeof(System.Boolean));
            this.dtVwIncomingSoilDetail.Columns.Add("IsDeleted", typeof(System.Boolean));
            this.dtVwIncomingSoilDetail.Columns.Add("IsCartManualyEntered", typeof(System.Boolean));
            this.dtVwIncomingSoilDetail.Columns.Add("DateTimeProcessed");
        }

        /// <summary>
        /// Function gets the data from database for provided cart, customer and division
        /// and sets in the controls.
        /// This function can not splitted in multiple parts, as logically it is not possible.
        /// Created By  : Suvarna S.    Date : 29-August-2011
        /// Modified By :               Date :
        /// </summary>
        private void OnFormLoad()
        {
            DataTable dtIncomingSoilHeader = new DataTable();
            DataTable dtIncomingSoilDetail = new DataTable();

            string costCenter = string.Empty;
            // Set caption
            this.Text = this.caption + " - " + this.Text;

            if (this.isDirectTransferEntry)
            {
                 dtIncomingSoilHeader =
                    BL.CartLocation.GetDirectTransferPickupReceiptsHeader(this.incomingSoilNumber);
                 dtIncomingSoilDetail =
                    BL.CartLocation.GetDirectTransferPickupReceiptsDetail(this.incomingSoilNumber);
            }
            else
            {
                 dtIncomingSoilHeader =
                    BL.IncomingSoil.vwIncomingSoilHeaderSelect(this.incomingSoilNumber);
                 dtIncomingSoilDetail =
                    BL.IncomingSoil.vwIncomingSoilDetailSelect(this.incomingSoilNumber);

            }


         

            if ((dtIncomingSoilHeader != null) && (dtIncomingSoilHeader.Rows.Count > 0))
            {
                if (this.isDirectTransferEntry)
                {
                    this.lblIncomingSoilNumberValue.Text = this.incomingSoilNumber + "_PU";
                }
                else
                {
                    this.lblIncomingSoilNumberValue.Text = this.incomingSoilNumber;
                }
                this.lblCustomerValue.Text = this.deliverToName;
                this.lblWeighmasterValue.Text = this.weighmasterName;
                this.lblDriverValue.Text = this.driverName;
                this.lblDateTimeProcessedValue.Text = //this.dateTimeProcessed;
                    Convert.ToDateTime(this.dateTimeProcessed).ToString("MM/dd/yyyy  HH:mm:ss");
                this.lblDateTimePickedupValue.Text = //this.pickupDateTime;
                    Convert.ToDateTime(this.pickupDateTime).ToString("MM/dd/yyyy  HH:mm:ss");
                this.lblDateTimePickedupCompletedValue.Text =
                    Convert.ToDateTime(dtIncomingSoilDetail.Rows[0]["DateTimeProcessed"].ToString()).ToString("MM/dd/yyyy  HH:mm:ss");


                if (this.isDirectTransferEntry)
                {
                    this.lblTruckNumberValue.Text = dtIncomingSoilHeader.Rows[0]["TruckNumber"].ToString();
                }

                this.lblSRTNumber.Text = getSRTNumberFromIncomingSoilNumber(this.incomingSoilNumber);
                this.AddColumnsToDataTable();

                // Fill grid
                if ((dtIncomingSoilDetail != null) && (dtIncomingSoilDetail.Rows.Count > 0))
                {
                    //this.dgvISCarts.DataSource = dtIncomingSoilDetail;                    
                    //this.Setgrid();

                    int count = dtIncomingSoilDetail.Rows.Count;

                    //foreach (DataRow dtRowTemp in dtIncomingSoilDetail.Rows)
                    //{
                    //    DataRow dtRow = this.dtVwIncomingSoilDetail.NewRow();
                    //    dtRow["ID"] = count;
                    //    dtRow["IncomingSoilNumber"] = dtRowTemp["IncomingSoilNumber"];
                    //    dtRow["LinenTypeID"] = dtRowTemp["LinenTypeID"];

                    //    switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                    //    {
                    //        case 1:
                    //            dtRow["LinenType"] = string.Empty;
                    //                //Convert.ToString(Enums.LinenTypeEnum.Regular);
                    //            break;

                    //        case 2:
                    //            dtRow["LinenType"] =
                    //                Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                    //            break;

                    //        case 3:
                    //            dtRow["LinenType"] =
                    //                Convert.ToString(Enums.LinenTypeEnum.Inventory);
                    //            break;

                    //        case 4:
                    //            dtRow["LinenType"] =
                    //                Convert.ToString(Enums.LinenTypeEnum.Discards);
                    //            break;

                    //        default:
                    //            dtRow["LinenType"] = string.Empty;
                    //            break;
                    //    }
                    //    dtRow["CustomerDivisionID"] = dtRowTemp["CustomerDivisionID"];
                    //    dtRow["Division"] = dtRowTemp["Division"];
                    //    dtRow["HumanReadableCartID"] = dtRowTemp["HumanReadableCartID"];
                    //    dtRow["MachineReadableCartID"] = dtRowTemp["MachineReadableCartID"];
                    //    dtRow["Color"] = dtRowTemp["Color"];
                    //    dtRow["ColorVisual"] = dtRowTemp["ColorVisual"];
                    //    dtRow["GrossWeight"] = Convert.ToDecimal(dtRowTemp["GrossWeight"]);
                    //    dtRow["TareWeight"] = Convert.ToDecimal(dtRowTemp["TareWeight"]);
                    //    dtRow["NetWeight"] = Convert.ToDecimal(dtRowTemp["NetWeight"]);
                    //    dtRow["UserID"] = dtRowTemp["UserID"];
                    //    dtRow["IsSoiledIn"] = dtRowTemp["IsSoiledIn"];
                    //    dtRow["IsDeleted"] = dtRowTemp["IsDeleted"];
                    //    dtRow["IsCartManualyEntered"] = dtRowTemp["IsCartManualyEntered"];
                    //    this.dtVwIncomingSoilDetail.Rows.Add(dtRow);

                    //    count = count - 1;
                    //}

                    //this.dgvISCarts.DataSource = dtVwIncomingSoilDetail;
                    //this.Setgrid();

                    this.dgvISCarts.Columns.Add("ID", "ID");
                    this.dgvISCarts.Columns.Add("Seq", "Seq.#");
                    this.dgvISCarts.Columns.Add("IncomingSoilNumber", "IncomingSoilNumber");
                    this.dgvISCarts.Columns.Add("LinenTypeID", "LinenTypeID");
                    this.dgvISCarts.Columns.Add("LinenType", "Type");
                    this.dgvISCarts.Columns.Add("CustomerDivisionID", "CustomerDivisionID");
                    this.dgvISCarts.Columns.Add("Division", "Division");
                    this.dgvISCarts.Columns.Add("HumanReadableCartID", "Cart ID#");
                    this.dgvISCarts.Columns.Add("MachineReadableCartID", "MachineReadableCartID");
                    this.dgvISCarts.Columns.Add("Color", "Cart Color");
                    this.dgvISCarts.Columns.Add("ColorVisual", "ColorVisual");
                    this.dgvISCarts.Columns.Add("GrossWeight", "Gross");
                    this.dgvISCarts.Columns.Add("TareWeight", "Tare");
                    this.dgvISCarts.Columns.Add("NetWeight", "Net");
                    this.dgvISCarts.Columns.Add("UserID", "UserID");
                    this.dgvISCarts.Columns.Add("IsSoiledIn", "IsSoiledIn");
                    this.dgvISCarts.Columns.Add("IsDeleted", "IsDeleted");
                    this.dgvISCarts.Columns.Add("IsCartManualyEntered", "IsCartManualyEntered");
                    this.dgvISCarts.Columns.Add("DateTimeProcessed", "Time Processed");

                    int j = 0;
                    int k = dtIncomingSoilDetail.Rows.Count;
                    foreach (DataRow dtRowTemp in dtIncomingSoilDetail.Rows)
                    {
                        this.dgvISCarts.Rows.Add();
                        this.dgvISCarts.Rows[j].Cells["Seq"].Value = k; 
                        this.dgvISCarts.Rows[j].Cells["ID"].Value = dtRowTemp["ID"]; 
                        this.dgvISCarts.Rows[j].Cells["IncomingSoilNumber"].Value = dtRowTemp["IncomingSoilNumber"];
                        this.dgvISCarts.Rows[j].Cells["LinenTypeID"].Value = dtRowTemp["LinenTypeID"];

                        switch (Convert.ToInt32(dtRowTemp["LinenTypeID"]))
                        {
                            case 1:
                                this.dgvISCarts.Rows[j].Cells["LinenType"].Value = string.Empty;
                                break;

                            case 2:
                                this.dgvISCarts.Rows[j].Cells["LinenType"].Value =
                                    Classes.Common.SplitString(Convert.ToString(Enums.LinenTypeEnum.NewLinen));
                                break;

                            case 3:
                                this.dgvISCarts.Rows[j].Cells["LinenType"].Value =
                                    Convert.ToString(Enums.LinenTypeEnum.Inventory);
                                break;

                            //Commented by Ravi K on 05th Sep 2013 as per the Richard's 
                            //confirmation to avoid Discards in the LinenType List.
                            //case 4:
                            //    this.dgvISCarts.Rows[j].Cells["LinenType"].Value =
                            //        Convert.ToString(Enums.LinenTypeEnum.Discards);
                            //    break;

                            default:
                                this.dgvISCarts.Rows[j].Cells["LinenType"].Value = string.Empty;
                                break;
                        }

                        this.dgvISCarts.Rows[j].Cells["CustomerDivisionID"].Value = dtRowTemp["CustomerDivisionID"];
                        this.dgvISCarts.Rows[j].Cells["Division"].Value = dtRowTemp["Division"];
                        this.dgvISCarts.Rows[j].Cells["HumanReadableCartID"].Value = dtRowTemp["HumanReadableCartID"];
                        this.dgvISCarts.Rows[j].Cells["MachineReadableCartID"].Value = dtRowTemp["MachineReadableCartID"];
                        this.dgvISCarts.Rows[j].Cells["Color"].Value = dtRowTemp["Color"];
                        this.dgvISCarts.Rows[j].Cells["ColorVisual"].Value = dtRowTemp["ColorVisual"];

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["GrossWeight"])))
                        {
                            this.dgvISCarts.Rows[j].Cells["GrossWeight"].Value = Convert.ToDecimal(dtRowTemp["GrossWeight"]);
                        }
                        else
                        {
                            this.dgvISCarts.Rows[j].Cells["GrossWeight"].Value = "0";
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["TareWeight"])))
                        {
                            this.dgvISCarts.Rows[j].Cells["TareWeight"].Value = Convert.ToDecimal(dtRowTemp["TareWeight"]);
                        }
                        else
                        {
                            this.dgvISCarts.Rows[j].Cells["TareWeight"].Value = "0";
                        }

                        if (!string.IsNullOrEmpty(Convert.ToString(dtRowTemp["NetWeight"])))
                        {
                            this.dgvISCarts.Rows[j].Cells["NetWeight"].Value = Convert.ToDecimal(dtRowTemp["NetWeight"]);
                        }
                        else
                        {
                            this.dgvISCarts.Rows[j].Cells["NetWeight"].Value = "0";
                            
                        }

                        if (this.dgvISCarts.Rows[j].Cells["NetWeight"].Value.ToString() == "0" || this.dgvISCarts.Rows[j].Cells["NetWeight"].Value == "" || this.dgvISCarts.Rows[j].Cells["NetWeight"].Value == " ")
                        {
                            this.dgvISCarts.Rows[j].Cells["LinenType"].Value = "<Empty>";
                        }

                        this.dgvISCarts.Rows[j].Cells["UserID"].Value = dtRowTemp["UserID"];
                        this.dgvISCarts.Rows[j].Cells["IsSoiledIn"].Value = dtRowTemp["IsSoiledIn"];
                        this.dgvISCarts.Rows[j].Cells["IsDeleted"].Value = dtRowTemp["IsDeleted"];
                        this.dgvISCarts.Rows[j].Cells["IsCartManualyEntered"].Value = dtRowTemp["IsCartManualyEntered"];
                        this.dgvISCarts.Rows[j].Cells["DateTimeProcessed"].Value =  Convert.ToDateTime(dtRowTemp["DateTimeProcessed"]).ToString("MM/dd/yyyy  HH:mm:ss");
                        this.dgvISCarts.Rows[j].Cells["GrossWeight"].ReadOnly = false;
                        j++;
                        k--;
                        count = count - 1;

                        lblCostCenter.Text = dtRowTemp["Division"].ToString();
                    }

                    if (lblCostCenter.Text == "F&B")
                    {
                        lblCostCenter.Text = "F&&B";
                    }

                    this.Setgrid();
                }
                else
                {
                    this.dgvISCarts.DataSource = null;
                }

                this.SetTotalLabels();
            }
        }


        internal static string getTruckNumberFromIncomingSoilNumber(string incomingSoilNumber)
        {
            DataTable dt = new DataTable();
            string colorvisual = string.Empty;
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("GetTruckNumberFromIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    colorvisual = dt.Rows[0]["TruckNumber"].ToString();
                }
                else
                {
                    colorvisual = "";
                }

                return colorvisual;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        private string getSRTNumberFromIncomingSoilNumber(string incomingSoilNumber)
        {
            DataTable dt = new DataTable();
            string srtNumber = string.Empty;
            try
            {

                ConnectionString objCon = new ConnectionString();
                SqlConnection con = new SqlConnection(objCon.GetConnectionString());

                using (SqlCommand cmd = new SqlCommand("getSRTNumberFromIncomingSoilNumber", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@IncomingSoilNumber", SqlDbType.VarChar).Value = incomingSoilNumber;
                    //cmd.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = toDate;

                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    srtNumber = dt.Rows[0]["SRTNumber"].ToString();
                }
                else
                {
                    srtNumber = "";
                }

                return srtNumber;
            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
                throw;
            }
        }

        /// <summary>
        /// Function counts for totals and displays in labels.
        /// Created By  : Suvarna S.    Date : 07-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetTotalLabels()
        {
            int gorssTotal = 0;
            int tareTotal = 0;
            int netTotal = 0;

            if (this.dgvISCarts.Rows.Count > 0)
            {
                foreach (DataGridViewRow dgvRow in this.dgvISCarts.Rows)
                {
                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["GrossWeight"].Value)))
                    {
                        gorssTotal = gorssTotal + VC.ToInt32(dgvRow.Cells["GrossWeight"].Value);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["TareWeight"].Value)))
                    {
                        tareTotal = tareTotal + VC.ToInt32(dgvRow.Cells["TareWeight"].Value);
                    }

                    if (!string.IsNullOrEmpty(VC.ToString(dgvRow.Cells["NetWeight"].Value)))
                    {
                        netTotal = netTotal + VC.ToInt32(dgvRow.Cells["NetWeight"].Value);
                    }
                }
            }

            //number.ToString("#,##0")

            var res1 = Convert.ToDouble(gorssTotal).ToString("N");

            this.lblGrossTotal.Text = (gorssTotal > 999) ? gorssTotal.ToString("N0") : gorssTotal.ToString();
            this.lblTareTotal.Text = (tareTotal > 999) ? tareTotal.ToString("N0") : tareTotal.ToString();
            this.lblNetTotal.Text = (netTotal > 999) ? netTotal.ToString("N0") : netTotal.ToString();


            if (gorssTotal != 0)
            {
                this.lblGrossTotal.Text = (gorssTotal > 999) ? string.Format("{0:#,#}", gorssTotal) : gorssTotal.ToString();
                //this.lblLoadedCartTotal.Text = string.Format("{0:#,#}", loadedCartTotal);
            }
            else
            {
                this.lblGrossTotal.Text = "-";
            }

            this.lblTotals.Text = this.lblCostCenter.Text + " Totals -->";

            //this.lblGrossTotal.Text = (gorssTotal > 999) ? string.Format("{0:#,#}", gorssTotal) : gorssTotal.ToString();
            //this.lblTareTotal.Text = (tareTotal > 999) ? string.Format("{0:#,#}", tareTotal) : tareTotal.ToString();
            //this.lblNetTotal.Text = (netTotal > 999) ? string.Format("{0:#,#}", netTotal) : netTotal.ToString();  


            //this.lblGrossTotal.Text = "....";
            //this.lblTareTotal.Text = string.Format("{0:#,#}", tareTotal);
            //this.lblNetTotal.Text = string.Format("{0:#,#}", netTotal);
        }

        /// <summary>
        /// Function counts for totals and displays in labels.
        /// Created By  : Suvarna S.    Date : 07-Oct-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        private void EditSoilCart()
        {
             
        }
        #endregion Functions

        #region Events

        private void IncomingSoilDisplayForm_Load(object sender, EventArgs e)
        {
            try
            {
                this.OnFormLoad();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

       private void IncomingSoilDisplayForm_KeyDown(object sender, KeyEventArgs e)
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
                Common.DisplayError(ex);
            }
        }

        private void dgvISCarts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1)
                {
                    this.Setgrid();
                }
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            SoilInCompleteForm frmSoilIncomplete = new SoilInCompleteForm();
            frmSoilIncomplete.IncomingSoilNumber = this.lblIncomingSoilNumberValue.Text.Trim();
            frmSoilIncomplete.Operation = Enums.OperationEnum.Print;
            frmSoilIncomplete.OpenISReportForm();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {

              
            }
            catch (Exception ex)
            {
                
                 Common.DisplayError(ex);
            }
        }
        #endregion Events

        private void dgvISCarts_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                  

            }
            catch (Exception ex)
            {
                
                 Common.DisplayError(ex);
            }
        }

        private void dgvISCarts_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
              
            }
            catch (Exception ex)
            {

                Common.DisplayError(ex);
            }
        }

        private void lblNetTotal_Click(object sender, EventArgs e)
        {

        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {

        }

        private void lblGrossWeightTest_Click(object sender, EventArgs e)
        {

        }

        private void customLabel4_Click(object sender, EventArgs e)
        {

        }

        private DataTable GetvwIncomingSoilHeaderSelectForDirectTransfer(string directTransferNumber)
        {
            DataTable dt = new DataTable();

            dt = BL.CartLocation.GetDirectTransferPickupReceiptsHeader(directTransferNumber);


           return dt;
        }

        private DataTable GetvwIncomingSoilDetailSelectForDirectTransfer(string directTransferNumber)
        {
            DataTable dt = new DataTable();

            dt = BL.CartLocation.GetDirectTransferDataForPU(directTransferNumber);


            return dt;
        }
    }
}