using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TenderCareSystem.Enums;
using TenderCareSystem.Classes;
using DocumentFormat.OpenXml.Wordprocessing;
using OfficeOpenXml;
using System.IO;
using System.Data.SqlClient;

namespace TenderCareSystem
{
    public partial class RewashEditorByCategory : Form
    {
        #region variable declaration
        private string caption = string.Empty;
        private DataTable dtExcel;
        #endregion
        public RewashEditorByCategory()
        {
            InitializeComponent();
        }
        public RewashEditorByCategory(string menuName)
        {
            InitializeComponent();
            this.caption = menuName;
        }

        private void RewashEditorByCategory_Load(object sender, EventArgs e)
        {
            string FormName = this.Text;
            this.Text = Classes.Common.FormCaption(this.caption)+"\\"+ FormName;
            BindCustomerComboBox();
            BindCategoryCombo();
            BindIroner();
            BindTowelFolder();
            BindRewashType();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if(IsValid())
            {
                DataSet da=Common.Inline_Process(String.Format("select CleanPieceWtAvg from RewashByCategoryCpwtTbl where CustomerId={0} and CategoryId={1}", Convert.ToInt32(CustCombo.SelectedValue), Convert.ToInt32(CategoryCombo.SelectedValue)));
                if(da!=null)
                {
                    DataTable dt=da.Tables[0];
                    if(dt.Rows.Count>0)
                    {
                        decimal CleanPieceWtAvg = Convert.ToDecimal(dt.Rows[0]["CleanPieceWtAvg"]);
                        decimal CalculatedWt = CleanPieceWtAvg * Convert.ToInt32(Quantity.Value);
                        string Qry = String.Format("insert into RewashByCategoryTbl(CustomerId,SelectedDate,CategoryId,Quantity,CalculatedWt,[DateTime],RewashTypeId,Ironer,TowelFolder) values ({0},'{1}',{2},{3},{4},'{5}',{6},{7},{8})",
                            Convert.ToInt32(CustCombo.SelectedValue), dateTimePicker1.Value.ToShortDateString(), Convert.ToInt32(CategoryCombo.SelectedValue), Convert.ToInt32(Quantity.Value), CalculatedWt, DateTime.Now.ToString(), Convert.ToInt32(RewashTypeCombo.SelectedValue), IronerCombo.SelectedValue.ToString() == "-1" ? "NULL" : IronerCombo.SelectedValue, FolderCombo.SelectedValue.ToString() == "-1" ? "NULL" : FolderCombo.SelectedValue);
                        int i=Common.Inline_ExecuteNonQry(Qry);
                        MessageBox.Show("Data has been saved successfully");
                        ResetControls();
                    }
                    else
                    {
                        MessageBox.Show("CleanPieceWtAvg for this customer and category is not defined.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                } 
            }
        }
        private bool IsValid()
        {
            bool _IsValid = true;
            if (CustCombo.SelectedValue==null)
            {
                MessageBox.Show("Please select a Customer.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CustCombo.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if(CategoryCombo.SelectedValue==null)
            {
                MessageBox.Show("Please select a Category.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CategoryCombo.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if (Quantity.Value <= 0)
            {
                MessageBox.Show("Please enter a Valid Quantity.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Quantity.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if (IronerCombo.SelectedValue == null || IronerCombo.SelectedValue.ToString() == "-1" && FolderCombo.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Please select either Ironer/Towel Folder.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                IronerCombo.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if (FolderCombo.SelectedValue == null || FolderCombo.SelectedValue.ToString() == "-1" && IronerCombo.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Please select either Ironer/Towel Folder.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FolderCombo.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if (RewashTypeCombo.SelectedValue == null || RewashTypeCombo.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Please select a Rewash type.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RewashTypeCombo.Focus();
                _IsValid = false;
                return _IsValid;
            }
            if(dateTimePicker1.Value==null)
            {
                MessageBox.Show("Please select a Valid Date.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Focus();
                _IsValid = false;
                return _IsValid;
            }
       
            return _IsValid;
        }

        private void ResetControls()
        {
            this.CustCombo.SelectedValue = -1;
            this.CustCombo.SelectedText = "--select--";
            this.CategoryCombo.SelectedValue = -1;
            this.CategoryCombo.SelectedText = "--select--";

            this.IronerCombo.SelectedValue = -1;

            this.FolderCombo.SelectedValue = -1;

            this.RewashTypeCombo.SelectedValue = -1;

            this.dateTimePicker1.Value=DateTime.Now;
            this.Quantity.Value=0;
        }
        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BindCustomerComboBox()
        {
            try
            {
                DataSet CustDs = Common.Inline_Process("select Id,DeliverToName from Customer where ([Status] <> 2  and [IsDeleted] = 0) order by DeliverToName");
                if (CustDs != null)
                {
                    DataTable CustDsDt = CustDs.Tables[0];
                    this.CustCombo.DataSource = CustDsDt;
                    this.CustCombo.DisplayMember = "DeliverToName";
                    this.CustCombo.ValueMember = "Id";
                    this.CustCombo.SelectedValue = -1;
                    this.CustCombo.SelectedText = "--select--";
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
            }
        }
        private void BindCategoryCombo()
        {
            DataSet ds1 = Common.Inline_Process("select * from newrewashCategoryTbl");
            if (ds1 != null)
            {
                DataTable dt1 = ds1.Tables[0];
                if (dt1.Rows.Count > 0)
                {
                    CategoryCombo.DataSource = dt1;
                    CategoryCombo.DisplayMember = "CategoryName";
                    CategoryCombo.ValueMember = "Id";
                   CategoryCombo.SelectedValue = -1;
                    CategoryCombo.SelectedText = "--select--";
                }
            }
        }
        private void BindIroner()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("--select--", -1);

            for (int i = 1; i <= 15; i++)
            {
                dt.Rows.Add(i.ToString(), i);
            }

            IronerCombo.DataSource = dt;
            IronerCombo.DisplayMember = "Text";
            IronerCombo.ValueMember = "Value";

        }
        private void BindTowelFolder()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("--select--", -1);

            for (int i = 1; i <= 15; i++)
            {
                dt.Rows.Add(i.ToString(), i);
            }

            FolderCombo.DataSource = dt;
            FolderCombo.DisplayMember = "Text";
            FolderCombo.ValueMember = "Value";
        }
        private void BindRewashType()
        {

            DataTable dt = new DataTable();
            dt.Columns.Add("Text");
            dt.Columns.Add("Value");

            dt.Rows.Add("--select--", -1);

            dt.Rows.Add("Stains",1);
            dt.Rows.Add("Misfolds-wrinkles", 2);

            RewashTypeCombo.DataSource = dt;
            RewashTypeCombo.DisplayMember = "Text";
            RewashTypeCombo.ValueMember = "Value";
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void IronerCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IronerCombo.SelectedIndex>0)
            {
                FolderCombo.Enabled = false;
            }
            else
            {
                FolderCombo.Enabled = true;
            }
        }

        private void FolderCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FolderCombo.SelectedIndex > 0)
            {
                IronerCombo.Enabled = false;
            }
            else
            {
                IronerCombo.Enabled = true;
            }
        }

        private int ConvertToInt(object val)
        {
            int n;
            return (val == null || !int.TryParse(val.ToString(), out n)) ? 0 : n;
        }

        private DateTime ConvertToDate(object val)
        {
            DateTime d;
            return (val == null || !DateTime.TryParse(val.ToString(), out d)) ? DateTime.Now : d;
        }

        private DataTable CreateTableStructure()
        {
            DataTable table = new DataTable();
            table.Columns.Add("RowOrder", typeof(int));
            table.Columns.Add("CustomerId", typeof(int));
            table.Columns.Add("SelectedDate", typeof(DateTime));
            table.Columns.Add("CategoryId", typeof(int));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("CalculatedWt", typeof(double));
            table.Columns.Add("DateTime", typeof(DateTime));
            table.Columns.Add("RewashTypeId", typeof(int));
            DataColumn ironerCol = new DataColumn("Ironer", typeof(int));
            ironerCol.AllowDBNull = true;
            table.Columns.Add(ironerCol);

            DataColumn towelCol = new DataColumn("TowelFolder", typeof(int));
            towelCol.AllowDBNull = true;
            table.Columns.Add(towelCol);
            
            return table;
        }

        private DataTable ReadExcel(string filePath)
        {
            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            DataTable table = CreateTableStructure();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets.FirstOrDefault();;
                int rows = ws.Dimension.Rows;

                for (int i = 2; i <= rows; i++) // skip header
                {
                    DataRow dr = table.NewRow();
                    dr["RowOrder"] = i;
                    dr["CustomerId"] = ConvertToInt(ws.Cells[i, 1].Value);
                    dr["SelectedDate"] = ConvertToDate(ws.Cells[i, 2].Value);
                    dr["CategoryId"] = ConvertToInt(ws.Cells[i, 3].Value);
                    dr["Quantity"] = ConvertToInt(ws.Cells[i, 4].Value);
                    object ironerCell = ws.Cells[i, 5].Value;
                    object towelFolderCell = ws.Cells[i, 6].Value;

                    if (ironerCell == null || string.IsNullOrWhiteSpace(ironerCell.ToString()))
                        dr["Ironer"] = DBNull.Value;
                    else
                        dr["Ironer"] = Convert.ToInt32(ironerCell);

                    if (towelFolderCell == null || string.IsNullOrWhiteSpace(towelFolderCell.ToString()))
                        dr["TowelFolder"] = DBNull.Value;
                    else
                        dr["TowelFolder"] = Convert.ToInt32(towelFolderCell);



                    dr["RewashTypeId"] = ConvertToInt(ws.Cells[i, 7].Value);
                    table.Rows.Add(dr);
                }
            }

            return table;
        }


        private async void btnBrowse_Click(object sender, EventArgs e)
        {
           
            
            progressBar1.Value = 0;
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv";
                    ofd.Title = "Select File";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        btnUpload.Enabled = false;       // Disable Upload until done
                        progressBar1.Visible = true;     // Show progress
                        txtFilePath.Text = ofd.FileName;
                        string ext = System.IO.Path.GetExtension(ofd.FileName).ToLower();

                        if (ext == ".xlsx")
                            dtExcel = ReadExcel(ofd.FileName);

                        int totalRows = dtExcel.Rows.Count;
                        if (totalRows == 0) 
                        {
                            MessageBox.Show("No data found in Excel file!");
                            return;
                        }

                        var progress = new Progress<int>(percent =>
                        {
                            progressBar1.Value = percent;
                        });

                        int currentRow = 0;
                        await Task.Run(() =>
                        {
                        foreach (DataRow row in dtExcel.Rows)
                        {
                            int customerId = row["CustomerId"] != DBNull.Value ? Convert.ToInt32(row["CustomerId"]) : 0;
                            int categoryId = row["CategoryId"] != DBNull.Value ? Convert.ToInt32(row["CategoryId"]) : 0;
                            int qty = row["Quantity"] != DBNull.Value ? Convert.ToInt32(row["Quantity"]) : 0;

                            decimal cleanPieceWtAvg = GetCleanPieceWtAvg(customerId, categoryId);
                            row["CalculatedWt"] = qty * cleanPieceWtAvg;
                            row["DateTime"] = DateTime.Now;

                            // Report progress
                            currentRow++;
                            if (currentRow % 10 == 0 || currentRow == totalRows) // update every 10 rows to reduce UI lag
                            {
                                int percentComplete = (int)((currentRow * 100.0) / totalRows);
                                ((IProgress<int>)progress).Report(percentComplete);
                            }
                        }
                        });
                        
                        MessageBox.Show("✅ Excel reading completed.Please press upload Button to upload all data!");
                    }
                    else
                    {
                        Reset();
                    }
                }
            }
            catch (Exception ex)
            {
                Classes.Common.DisplayError(ex);
                MessageBox.Show("❌ Error: " + ex.Message);
            }
            finally
            {
                btnUpload.Enabled = true;
            }

        }

        private decimal GetCleanPieceWtAvg(int customerId, int categoryId)
        {
            decimal CleanPieceWtAvg = 0;
             DataSet ds=Common.Inline_Process(String.Format("select CleanPieceWtAvg from RewashByCategoryCpwtTbl where CustomerId={0} and CategoryId={1}", customerId, categoryId));
             if (ds != null)
             {
                 DataTable dtRow = ds.Tables[0];
                 if (dtRow.Rows.Count > 0)
                 {
                     CleanPieceWtAvg = Convert.ToDecimal(dtRow.Rows[0]["CleanPieceWtAvg"]);
                 }
             }
             return CleanPieceWtAvg;
        }
        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (dtExcel == null || dtExcel.Rows.Count == 0)
            {
                MessageBox.Show("No data loaded!");
                return;
            }

            try
            {  
                this.btnUpload.Enabled = false;
                ConnectionString objCon = new ConnectionString();
                using (SqlConnection conn = new SqlConnection(objCon.GetConnectionString()))
                {
                    conn.Open();

                    using (SqlBulkCopy bulk = new SqlBulkCopy(conn))
                    {
                        bulk.DestinationTableName = "RewashByCategoryTbl";

                        bulk.ColumnMappings.Add("CustomerId", "CustomerId");
                        bulk.ColumnMappings.Add("SelectedDate", "SelectedDate");
                        bulk.ColumnMappings.Add("CategoryId", "CategoryId");
                        bulk.ColumnMappings.Add("Quantity", "Quantity");
                        bulk.ColumnMappings.Add("Ironer", "Ironer");
                        bulk.ColumnMappings.Add("TowelFolder", "TowelFolder");
                        bulk.ColumnMappings.Add("RewashTypeId", "RewashTypeId");
                        bulk.ColumnMappings.Add("CalculatedWt", "CalculatedWt");
                        bulk.ColumnMappings.Add("DateTime", "DateTime");

                        bulk.BatchSize = 5000;
                        bulk.BulkCopyTimeout = 400;

                        DataView dv = dtExcel.DefaultView;
                        dv.Sort = "RowOrder ASC";
                        DataTable sortedTable = dv.ToTable();

                        bulk.WriteToServer(sortedTable);
                    }
                }
                Reset();
                MessageBox.Show("✅ Upload completed successfully!");
            
            }
            catch(Exception ex)
            {
                Classes.Common.DisplayError(ex);
                MessageBox.Show("❌ Error: " + ex.Message);
            }
            finally
            {
                this.btnUpload.Enabled = true;
            }
        }
        private void Reset()
        {
            if (dtExcel != null)
            {
                // Clear DataTable memory
                dtExcel.Clear();
                dtExcel.Dispose();
                dtExcel = null;
            }

            // Clear file path textbox
            txtFilePath.Text = string.Empty;
            progressBar1.Visible = false; 
        }
     }
}
