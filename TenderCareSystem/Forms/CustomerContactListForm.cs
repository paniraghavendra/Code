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
    public partial class CustomerContactListForm : Form
    {
        public CustomerContactListForm()
        {
            InitializeComponent();
        }

        public CustomerContactListForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + Text);

        }

        private void CustomerContactListForm_Load(object sender, EventArgs e)
        {
            LoadDataGridView(false);

         
        }

        //private void LoadDataGridView(bool sorting)
        //{
        //    // Create a sample DataTable (replace this with your actual data source)
        //    DataTable dataTable = BL.Customer.GetCustomerContactList();

        //    // Clear existing rows from the DataGridView
        //    ClearDataGridView();

        //    // Set the DataSource of the DataGridView
        //    dgvData.DataSource = dataTable;

        //    // Auto resize the columns for better UI (optional)
        //    //dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        //    SetGrid();

        //}


        private void LoadDataGridView(bool sorting)
        {
            // Create a sample DataTable (replace this with your actual data source)
            DataTable dataTable = BL.Customer.GetCustomerContactList();

            // Convert to DataView for sorting
            DataView dataView = dataTable.DefaultView;

            // Clear existing rows from the DataGridView
            ClearDataGridView();

            // Apply sorting if enabled
            if (sorting)
            {
                if (cboSorting.SelectedIndex == 1)
                {
                    dataView.Sort = "Contact ASC";
                }
                else if (cboSorting.SelectedIndex == 2)
                {
                    dataView.Sort = "CustomerCode ASC";
                }
            }

            // Set the DataSource of the DataGridView
            dgvData.DataSource = dataView;

            // Add SeqNo column dynamically if it doesn't already exist
            if (!dgvData.Columns.Contains("SeqNo"))
            {
                DataGridViewTextBoxColumn seqNoColumn = new DataGridViewTextBoxColumn
                {
                    Name = "SeqNo",
                    HeaderText = "SeqNo",
                    ReadOnly = true
                };
                dgvData.Columns.Insert(0, seqNoColumn);  // Insert SeqNo as the first column
            }

            // Enable sorting for specific columns (user interaction)
            foreach (DataGridViewColumn column in dgvData.Columns)
            {
                column.SortMode = sorting ? DataGridViewColumnSortMode.Automatic : DataGridViewColumnSortMode.NotSortable;
            }

            // Optionally, auto resize the columns for better UI
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Set other properties (if needed)
            SetGrid();

            // Handle RowPostPaint event to update SeqNo dynamically
            dgvData.RowPostPaint += dgvData_RowPostPaint;
        }

        private void dgvData_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Calculate the sequence number based on the row index
            int seqNo = e.RowIndex + 1;  // RowIndex is zero-based, so add 1 for SeqNo

            // Set the SeqNo value in the first column (SeqNo column)
            dgvData.Rows[e.RowIndex].Cells["SeqNo"].Value = seqNo;
        }

        private void SetGrid()
        {
            this.SetGridColumnVisibility();
            this.SetGridColumnHeaderText();
            this.SetGridColumnAlignment();
            this.SetGridColumnHeaderTextAlignment();
            this.SetGridColumnDisplayIndex();
            this.SetGridColumnWidth();
        }

        private void SetGridColumnVisibility()
        {
            
        }

       
        private void SetGridColumnHeaderText()
        {
            this.dgvData.Columns["SeqNo"].HeaderText = "SeqNo #";
            this.dgvData.Columns["CustomerCode"].HeaderText = "Customer Code";
            this.dgvData.Columns["Customer"].HeaderText = "Customer";
            this.dgvData.Columns["Contact"].HeaderText = "Contact";
            this.dgvData.Columns["JobTitle"].HeaderText = "Job Title";
            this.dgvData.Columns["EmailID"].HeaderText = "Email ID";
            this.dgvData.Columns["Created"].HeaderText = "Created";
            this.dgvData.Columns["Modified"].HeaderText = "Modified";
            
        }

        private void SetGridColumnAlignment()
        {
            this.dgvData.Columns["SeqNo"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
           
        }


        private void SetGridColumnHeaderTextAlignment()
        {
            //this.dgvData.Columns["ManifestNumber"].HeaderCell.Style.Alignment =
            //    DataGridViewContentAlignment.MiddleRight;

        }


        private void SetGridColumnDisplayIndex()
        {
            //this.dgvData.Columns["ID"].DisplayIndex = 0;


        }

        /// <summary>
        /// Function sets datagridview column width
        /// Created By  : Suvarna S.    Date : 18-May-2011
        /// Modified By :               Date : 
        /// Mod Reason  :
        /// </summary>
        private void SetGridColumnWidth()
        {
            this.dgvData.Columns["SeqNo"].Width =
                ((this.dgvData.Width * 4) / 100);
            this.dgvData.Columns["CustomerCode"].Width =
                ((this.dgvData.Width * 5) / 100);
            this.dgvData.Columns["Customer"].Width =
                ((this.dgvData.Width * 18) / 100);
            this.dgvData.Columns["Contact"].Width =
                ((this.dgvData.Width * 15) / 100);
            this.dgvData.Columns["JobTitle"].Width =
                ((this.dgvData.Width * 15) / 100);
            this.dgvData.Columns["EmailID"].Width =
                ((this.dgvData.Width * 20) / 100);
            this.dgvData.Columns["Created"].Width =
                ((this.dgvData.Width * 11) / 100);
            this.dgvData.Columns["Modified"].Width =
                ((this.dgvData.Width * 11) / 100);
        }
        private void ClearDataGridView()
        {
            if (dgvData.DataSource != null)
            {
                dgvData.DataSource = null; // Reset the DataSource
            }
            else
            {
                dgvData.Rows.Clear(); // Clear rows manually if not using a DataSource
            }
        }

        private void cboSorting_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (cboSorting.SelectedIndex == 0)
            //{
            //    LoadDataGridView(false);
            //}
            //else
            //{
            //    LoadDataGridView(true);
            //}
        }

        private void dgvData_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
          
        }

        private void dgvData_ColumnDividerDoubleClick(object sender, DataGridViewColumnDividerDoubleClickEventArgs e)
        {

        }

        private void dgvData_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }
        
        private void ExportDataGridViewToCSV(string filePath)
        {
            // Open the file for writing
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                // Write the headers to the CSV file
                for (int i = 0; i < dgvData.Columns.Count; i++)
                {
                    // Avoid writing "SeqNo" column, which is auto-generated
                    if (dgvData.Columns[i].Name != "SeqNo")
                    {
                        sw.Write(dgvData.Columns[i].HeaderText);  // Write column header
                        if (i < dgvData.Columns.Count - 1)
                            sw.Write(",");  // Add a comma between columns
                    }
                }
                sw.WriteLine();  // Move to the next line after the header

                // Write the data from each row
                foreach (DataGridViewRow row in dgvData.Rows)
                {
                    for (int i = 0; i < dgvData.Columns.Count; i++)
                    {
                        // Avoid writing "SeqNo" column
                        if (dgvData.Columns[i].Name != "SeqNo")
                        {
                            sw.Write(row.Cells[i].Value.ToString());  // Write the cell value
                            if (i < dgvData.Columns.Count - 1)
                                sw.Write(",");  // Add a comma between columns
                        }
                    }
                    sw.WriteLine();  // Move to the next line after each row
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // Create a SaveFileDialog to prompt user for a save location and file name
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                FileName = "ExportedData.csv",  // Default file name
                DefaultExt = "csv"
            };

            // Show the SaveFileDialog and check if the user selected a file
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Call the method to export the DataGridView data to a CSV file
                ExportDataGridViewToCSV(saveFileDialog.FileName);
            }
        }

        private void cboSorting_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSorting.SelectedIndex == 0)
            {
                LoadDataGridView(false);
            }
            else
            {
                LoadDataGridView(true);
            }

        }

    }
}
