using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class CartDumpingDialogForm : Form
    {

        #region Variables

        private string sRTNumber = string.Empty;
        private string cartId = string.Empty;
        public string customerName = string.Empty;
        private string costCenter = string.Empty;
        private string netWt = string.Empty;
        private string plantId = string.Empty;
        private string PlantName = string.Empty;
        private int _plantId;
        private string DumpedPlantString = string.Empty;
        #endregion

        #region public variables

        public string  SRTNumber
        {
            set
            {
                this.sRTNumber = value;
            }
            get
            {
                return this.sRTNumber;
            }
        }

        public string CartId
        {
            set
            {
                this.cartId = value;
            }
            get
            {
                return this.cartId;
            }
        }

        public string CustomerName
        {
            set
            {
                this.customerName = value;
            }
            get
            {
                return this.customerName;
            }
        }

        public string CostCenter
        {
            set
            {
                this.costCenter = value;
            }
            get
            {
                return this.costCenter;
            }
        }

        public string NetWt
        {
            set
            {
                this.netWt = value;
            }
            get
            {
                return this.netWt;
            }
        }
        public string PlantId
        {
            set
            {
                this.plantId = value;
            }
            get
            {
                return this.plantId;
            }
        }
        public DateTime DatetimeAdded { get; set; }
        #endregion


        public CartDumpingDialogForm()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        public CartDumpingDialogForm(string srtNumber,string cartid, string customername, string costcenter, string netwt, string plantId,DateTime DatetimeAdded)
        {
            this.sRTNumber = srtNumber;
            this.cartId = cartid;
            this.customerName = customername;
            this.costCenter = costcenter;
            this.netWt = netwt;
            this.plantId = plantId;
            this.DatetimeAdded = DatetimeAdded;
            InitializeComponent();
        }

        private void CartDumpingDialogForm_Load(object sender, EventArgs e)
        {
            this.lblSRTNumber.Text = this.sRTNumber;
            this.lblCartId.Text = this.cartId;
            this.lblCostCenter.Text = this.costCenter;
            this.lblCustomerName.Text = this.customerName;
            this.lblNetWt.Text = this.netWt;
            GetPlantNameFromTextFile();
            this.lblDumped.Text = DumpedPlantString;
            this.lblScaledIn.Text = this.plantId;
            this.lblPickUp.Text = DatetimeAdded.ToString("MM/dd/yyyy HH:mm");
        }

        private void GetPlantNameFromTextFile()
        {
            
            if (System.IO.File.Exists("C:\\tcis\\ThisPc.txt"))
            {
                PlantName = File.ReadLines("C:\\tcis\\ThisPc.txt").ElementAtOrDefault(0);
            }


            _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);

            if (PlantName == "")
            {
                Classes.Common.ShowMessage("Please Check the ThisPc.txt file");
            }
            else
            {
                _plantId = BL.PlantMaster.GetPlantIdFromPlantName(PlantName);
            }

            this.DumpedPlantString = "Plant- " + _plantId + " " + DatetimeAdded.ToString("MM/dd/yyyy HH:mm");

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
