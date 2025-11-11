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
    public partial class WhatsNewForm : Form
    {
        public WhatsNewForm()
        {
            InitializeComponent();
        }

        private void WhatsNewForm_Load(object sender, EventArgs e)
        {
            DataTable dt = BL.Common.GetAppReleaseDetails();

            //for (int i = 0; i < dt.Rows.Count; i++)
            //{
            //    dt.Rows[i]["SrNo"] = i + 1;
            //}

            dgvDetails.DataSource = dt;


            this.setEventsGrid();
        }

        private void setEventsGrid()
        {

            dgvDetails.Columns["VersionDetails"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvDetails.Columns["VersionDetails"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvDetails.Columns["VersionDetails"].HeaderText = "Description";
            dgvDetails.Columns["SrNo"].HeaderText = "Seq#";
            
            dgvDetails.Columns["SrNo"].Width = ((dgvDetails.Width * 17) / 100);
            dgvDetails.Columns["Version"].Width = ((dgvDetails.Width * 15) / 100);
            dgvDetails.Columns["VersionDetails"].Width = ((dgvDetails.Width * 64) / 100);
        }
    }
}
