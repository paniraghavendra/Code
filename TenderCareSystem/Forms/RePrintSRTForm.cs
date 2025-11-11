using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class RePrintSRTForm : Form
    {

        private string incomingSoilNumber = string.Empty;

        public string IncomingSoilNumber
        {
            set
            {
                this.incomingSoilNumber = value;
            }
            get
            {
                return this.incomingSoilNumber;
            }
        }
        public string IncomingSoilDtlID { get; set; }
        public RePrintSRTForm()
        {
            InitializeComponent();
        }

        private void RePrintSRTForm_Load(object sender, EventArgs e)
        {
            DataTable dtOutgoingClean = BL.IncomingSoil.GetLastFiveIncomingSoilCCT();
            //if (dtOutgoingClean.Rows.Count > 0)
            //{
            //    dtOutgoingClean.Columns.Add("Re-Print");
            //}
            dgvData.Rows.Clear();
            foreach (DataRow row in dtOutgoingClean.Rows)
            {
                int rowIndex = dgvData.Rows.Add(); // Add a new row

                dgvData.Rows[rowIndex].Cells["ID"].Value = row["ID"];
                dgvData.Rows[rowIndex].Cells["OCN"].Value = row["IncomingSoilNumber"];
                dgvData.Rows[rowIndex].Cells["CustomerID"].Value = row["CustomerID"];
                dgvData.Rows[rowIndex].Cells["CustomerName"].Value = row["DeliverToName"];
                dgvData.Rows[rowIndex].Cells["HumanReadableCartID"].Value = row["HumanReadableCartID"];
                dgvData.Rows[rowIndex].Cells["GrossWeight"].Value = row["GrossWeight"];
                dgvData.Rows[rowIndex].Cells["TareWeight"].Value = row["TareWeight"];
                dgvData.Rows[rowIndex].Cells["NetWeight"].Value = row["NetWeight"];
                dgvData.Rows[rowIndex].Cells["UserName"].Value = row["UserName"];
                dgvData.Rows[rowIndex].Cells["DateTimeProcessed"].Value = row["DateTimeProcessed"];
                dgvData.Rows[rowIndex].Cells["CartColor"].Value = row["CartColor"];
                dgvData.Rows[rowIndex].Cells["CCTNumber"].Value = row["SRTNumber"];
                dgvData.Rows[rowIndex].Cells["PlantId"].Value = row["PlantId"];

                string Plant = row["PlantId"].ToString() == "1" ? "Plant 1" :
                                   row["PlantId"].ToString() == "2" ? "Plant 2" :
                                   row["PlantId"].ToString() == "3" ? "Plant 3" :
                                   "Plant";
                dgvData.Rows[rowIndex].Cells["PlantName"].Value = Plant;
            }

        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvData.Columns["RePrint"].Index)
            {
                // Handle the button click (you can perform any action here)
                this.IncomingSoilDtlID = dgvData.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                this.Close();
            }

           

        }
    }
}
