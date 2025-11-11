using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class ManifestDetailPageForDX : Form
    {

        #region Variables

        private string caption = string.Empty;
        private string incomingSoilNumber = string.Empty;
        private string deliverToName = string.Empty;
        private string weighmasterName = string.Empty;
        private string driverName = string.Empty;
        private string dateTimeProcessed = string.Empty;
        private string pickupDateTime = string.Empty;
        private string directTransferNumber = string.Empty;

        #endregion Variables

        public string DirectTransferNumber
        {
            set
            {
                this.directTransferNumber = value;
            }
            get
            {
                return this.directTransferNumber;
            }
        }


        public ManifestDetailPageForDX()
        {
            InitializeComponent();
        }

        private void ManifestDetailPageForDX_Load(object sender, EventArgs e)
        {
            this.OnFormLoad();
        }

        private void OnFormLoad()
        {

            this.Text = this.caption + " - " + this.Text;

            DataTable dtDirectTransferHeader =
                BL.CartLocation.GetDirectTransferDeliveryReceiptsHeader(this.directTransferNumber);
            DataTable dtDirectDetail =
                BL.CartLocation.GetDirectTransfersDeliveryCartIds(this.directTransferNumber);

         

            if ((dtDirectTransferHeader != null) && (dtDirectTransferHeader.Rows.Count > 0))
            {
                this.lblDirectTransferNumber.Text = this.directTransferNumber + "_DM";
                this.lblCustomerValue.Text = dtDirectTransferHeader.Rows[0]["DeliverToName"].ToString();
                this.lblWeighmasterValue.Text = dtDirectTransferHeader.Rows[0]["WeighMaster"].ToString();
                this.lblDriverValue.Text = dtDirectTransferHeader.Rows[0]["Driver"].ToString();             
                this.lblDeliveryTime.Text = dtDirectTransferHeader.Rows[0]["DeliveryDate"].ToString();             
                this.lblTruckNumberValue.Text =  dtDirectTransferHeader.Rows[0]["TruckNumber"].ToString();
                this.lblCostCenter.Text = "Rooms";
                

            }

            if (dtDirectDetail.Rows.Count > 0)
            {
                dgvDarectTransferCarts.Rows.Clear();
                dgvDarectTransferCarts.DataSource = dtDirectDetail;



                this.SetGrid();
            }

    }

        private void SetGrid()
        {


            this.dgvDarectTransferCarts.Columns["ID"].Visible = false;
            this.dgvDarectTransferCarts.Columns["ManifestNumber"].Visible = false;
            this.dgvDarectTransferCarts.Columns["CustomerDivisionID"].Visible = false;
            this.dgvDarectTransferCarts.Columns["Division"].Visible = false;
            this.dgvDarectTransferCarts.Columns["ColorVisual"].Visible = false;
            this.dgvDarectTransferCarts.Columns["Count"].Visible = false;
            this.dgvDarectTransferCarts.Columns["OutgoingCleanNumber"].Visible = false;
            this.dgvDarectTransferCarts.Columns["LinenTypeID"].Visible = false;
            this.dgvDarectTransferCarts.Columns["CCTNumber"].Visible = false;
            this.dgvDarectTransferCarts.Columns["EntityKey"].Visible = false;
            this.dgvDarectTransferCarts.Columns["EntityState"].Visible = false;
            this.dgvDarectTransferCarts.Columns["DateTimeProcessed"].Visible = false;



            this.dgvDarectTransferCarts.Columns["Color"].HeaderText = "Cart Color";
            this.dgvDarectTransferCarts.Columns["GrossWeight"].HeaderText = "Gross Wt.";
            this.dgvDarectTransferCarts.Columns["TareWeight"].HeaderText = "Tare Wt.";
            this.dgvDarectTransferCarts.Columns["NetWeight"].HeaderText = "Net Wt.";


            this.dgvDarectTransferCarts.Columns["GrossWeight"].ValueType = typeof(Int32);
            this.dgvDarectTransferCarts.Columns["GrossWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvDarectTransferCarts.Columns["TareWeight"].ValueType = typeof(Int32);
            this.dgvDarectTransferCarts.Columns["TareWeight"].DefaultCellStyle.Format = "#,#";
            this.dgvDarectTransferCarts.Columns["NetWeight"].ValueType = typeof(Int32);
            this.dgvDarectTransferCarts.Columns["NetWeight"].DefaultCellStyle.Format = "#,#";



            foreach (DataGridViewRow row in this.dgvDarectTransferCarts.Rows)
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

                row.Cells["Items"].Value = ">>>Empty Cart<<<";
                row.Cells["GrossWeight"].Value = "0";
                row.Cells["NetWeight"].Value = "0";

            }
        }

    }

}
