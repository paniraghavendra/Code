using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Classes;

namespace TenderCareSystem.Forms
{
    public partial class BackendUpdateForm : Form
    {
        public BackendUpdateForm()
        {
            InitializeComponent();
        }

        private void BackendUpdateForm_Load(object sender, EventArgs e)
        {
            //dataGridView1.DataSource = GetAllOtherLinenData();
        }


        public static DataTable GetAllOtherLinenData()
        {
            DataTable dt = new DataTable();

            ConnectionString objCon = new ConnectionString();
            SqlConnection con = new SqlConnection(objCon.GetConnectionString());


            using (SqlCommand cmd = new SqlCommand("GetAllOtherLinenData", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                }

                return dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            DataTable dt= GetAllOtherLinenData();
            dataGridView1.DataSource = dt;

            label1.Text = dt.Rows.Count.ToString();



        }

        public class LinenRecord
        {
            public string LinenNumber;
            public int CustomerId;
            public int CostCenterId;
            public int TypeId;
            public DateTime SelectedDate;
            public string ItemList; // Comma-separated string of sorted item IDs
        }
        private void button2_Click(object sender, EventArgs e)
        {

            // Build list of records
            List<LinenRecord> allRecords = new List<LinenRecord>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                LinenRecord record = new LinenRecord();
                record.LinenNumber = row.Cells["OtherItemLinenNumber"].Value.ToString();
                record.CustomerId = Convert.ToInt32(row.Cells["CustomerId"].Value);
                record.CostCenterId = Convert.ToInt32(row.Cells["CostCenterId"].Value);
                record.TypeId = Convert.ToInt32(row.Cells["TypeId"].Value);
                record.SelectedDate = Convert.ToDateTime(row.Cells["SelectedDate"].Value);

                // Get detail item IDs (sorted and joined into a string)
                List<int> detailItems = GetDetailItems(record.LinenNumber); // you provide this
                detailItems.Sort();
                record.ItemList = string.Join(",", detailItems);

                allRecords.Add(record);
            }

            // Now group manually using a dictionary
            Dictionary<string, List<LinenRecord>> duplicateGroups = new Dictionary<string, List<LinenRecord>>();

            foreach (LinenRecord r in allRecords)
            {
                // Build a composite key
                string key = r.CustomerId + "|" + r.CostCenterId + "|" + r.TypeId + "|" + r.SelectedDate.ToString("yyyy-MM-dd") + "|" + r.ItemList;

                if (!duplicateGroups.ContainsKey(key))
                {
                    duplicateGroups[key] = new List<LinenRecord>();
                }
                duplicateGroups[key].Add(r);
            }

            // Output duplicates
            foreach (string key in duplicateGroups.Keys)
            {
                List<LinenRecord> group = duplicateGroups[key];
                if (group.Count > 1)
                {
                    Console.WriteLine("Duplicate group:");
                    foreach (LinenRecord r in group)
                    {
                        Console.WriteLine("  " + r.LinenNumber + " | " + r.CustomerId + " | " + r.CostCenterId + " | " + r.TypeId + " | " + r.SelectedDate.ToShortDateString());
                    }
                    Console.WriteLine();
                }
            }


        }
        public List<int> GetDetailItems(string otherItemLinenNumber)
        {
            List<int> itemIds = new List<int>();

            //foreach (DataRow row in dataTableDetail.Rows)
            //{
            //    if (row["OtherItemLinenNumber"].ToString() == otherItemLinenNumber)
            //    {
            //        int itemId = Convert.ToInt32(row["LinenItemId"]);
            //        itemIds.Add(itemId);
            //    }
            //}

            return itemIds;
        }
    }
}
