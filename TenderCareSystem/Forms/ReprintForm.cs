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
    public partial class ReprintForm : Form
    {

        private string outgoingCleanNumber = string.Empty;

        public string OutgoingCleanNumber
        {
            set
            {
                this.outgoingCleanNumber = value;
            }
            get
            {
                return this.outgoingCleanNumber;
            }
        }

        public ReprintForm()
        {
            InitializeComponent();
        }

        private void ReprintForm_Load(object sender, EventArgs e)
        {
            
            DataTable dtOutgoingClean = BL.OutgoingClean.OutgoingCleanSelectTopFive();
            //if (dtOutgoingClean.Rows.Count > 0)
            //{
            //    dtOutgoingClean.Columns.Add("Re-Print");
            //}
            dgvData.Rows.Clear();
            foreach (DataRow row in dtOutgoingClean.Rows)
            {
                int rowIndex = dgvData.Rows.Add(); // Add a new row

                dgvData.Rows[rowIndex].Cells["ID"].Value = row["ID"];
                dgvData.Rows[rowIndex].Cells["OCN"].Value = row["OutgoingCleanNumber"];
                dgvData.Rows[rowIndex].Cells["CustomerID"].Value = row["CustomerID"];
                dgvData.Rows[rowIndex].Cells["CustomerName"].Value = row["DeliverToName"];
                dgvData.Rows[rowIndex].Cells["HumanReadableCartID"].Value = row["HumanReadableCartID"];
                dgvData.Rows[rowIndex].Cells["GrossWeight"].Value = row["GrossWeight"];
                dgvData.Rows[rowIndex].Cells["TareWeight"].Value = row["TareWeight"];
                dgvData.Rows[rowIndex].Cells["NetWeight"].Value = row["NetWeight"];
                dgvData.Rows[rowIndex].Cells["UserName"].Value = row["UserName"];
                dgvData.Rows[rowIndex].Cells["DateTimeProcessed"].Value = row["DateTimeProcessed"];
                dgvData.Rows[rowIndex].Cells["CartColor"].Value = row["CartColor"];
                dgvData.Rows[rowIndex].Cells["CCTNumber"].Value = row["CCTNumber"];
                dgvData.Rows[rowIndex].Cells["PlantId"].Value = row["PlantId"];

                string Plant = row["PlantId"].ToString() == "1" ? "Plant 1" :
                                   row["PlantId"].ToString() == "2" ? "Plant 2" :
                                   row["PlantId"].ToString() == "3" ? "Plant 3" :
                                   "Plant";
                dgvData.Rows[rowIndex].Cells["PlantName"].Value = Plant;
                //dgvData.Rows[rowIndex].Cells["ID"].Value = row["ID"];
                //dgvData.Rows[rowIndex].Cells["ID"].Value = row["ID"];
                // Set data to each cell in the row
                //for (int i = 0; i < dtOutgoingClean.Columns.Count; i++)
                //{
                //    dgvData.Rows[rowIndex].Cells[i].Value = row[i];
                //}
            }

            //dgvData.DataSource = dtOutgoingClean;
            //DataGridViewButtonColumn reprintColumn = new DataGridViewButtonColumn();
            //reprintColumn.HeaderText = "Re-Print";
            //reprintColumn.Text = "Re-Print";
            //reprintColumn.Name = "Re-Print";
            //reprintColumn.UseColumnTextForButtonValue = true;
            //dgvData.Columns.Add(reprintColumn);

            //dgvData.CellContentClick += dgvData_CellContentClick;

        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvData.Columns["RePrint"].Index)
        {
            // Handle the button click (you can perform any action here)
             this.outgoingCleanNumber = dgvData.Rows[e.RowIndex].Cells["OCN"].Value.ToString();

        }

            this.Close();
        }
    }
}
