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
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class HangerBarListForm : Form
    {
        #region private variables

        private OperationEnum operation;
        private int Id;
        private DialogResult drResult;  
        HangerBarEditorForm objHangerBarEditor = new HangerBarEditorForm();
        private List<string> stylesList = new List<string>();
        #endregion


        public HangerBarListForm()
        {
            InitializeComponent();
        }

        public HangerBarListForm(string menuname)
        {
            InitializeComponent();
            this.Text = Classes.Common.FormCaption(menuname + "\\" + this.Text);

        }

        private void LoadStyleList()
        {
            this.stylesList = new List<string>();
            string sApplicationPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            if (System.IO.File.Exists(sApplicationPath + "\\Styles.txt"))
            {
                stylesList = File.ReadLines(sApplicationPath + "\\Styles.txt").ToList();
            }


            stylesList.Insert(0, "Please select style");
        }

        private void FillGrid()
        {
            LoadStyleList();

            if (dgvHangerBars.Rows.Count == 0)
            {
                InitializeDataGridViewColumns();
            }

            DataTable dtHangers = BL.Common.GetAllHangerBars();
            dgvHangerBars.Rows.Clear();
            if (dtHangers.Rows.Count > 0)
            {
               
                dtHangers.Columns.Add("RowNumber", typeof(int));

                int rowNumber = 1;

                foreach (DataRow dtRow in dtHangers.Rows)
                {
                    dtRow["RowNumber"] = rowNumber++;
                }


                int totalRowCount = dtHangers.Rows.Count;
                DataView dvFilter = dtHangers.DefaultView;

                string filter = "HangerBarcode LIKE '%" + txtHangerID.Text.Trim().Replace("'", "''") + "%'" +
                " AND CurrentLocation LIKE '%" + txtCity.Text.Trim().Replace("'", "''") + "%'";

                dvFilter.RowFilter = filter;
                dtHangers = dvFilter.ToTable();

                int j = 0;
                foreach (DataRow row in dtHangers.Rows)
                {


                    dgvHangerBars.Rows.Add();

                    this.dgvHangerBars.Rows[j].Cells["RowNumber"].Value = row["RowNumber"];
                    this.dgvHangerBars.Rows[j].Cells["HangerBarcode"].Value = VC.ToString(row["HangerBarcode"]);
                    this.dgvHangerBars.Rows[j].Cells["style"].Value = stylesList.ElementAtOrDefault(VC.ToInt32(row["style"]));
                    this.dgvHangerBars.Rows[j].Cells["Status"].Value = VC.ToBoolean(row["Status"]) ? "Yes" : "No";
                    this.dgvHangerBars.Rows[j].Cells["Length"].Value = VC.ToString(row["Length"]);
                    this.dgvHangerBars.Rows[j].Cells["TareWt"].Value = VC.ToString(row["TareWt"]);
                    this.dgvHangerBars.Rows[j].Cells["diameter"].Value = VC.ToString(row["diameter"]);
                    this.dgvHangerBars.Rows[j].Cells["Padded"].Value = VC.ToBoolean(row["Padded"]) ? "Yes" : "No";
                    this.dgvHangerBars.Rows[j].Cells["Created"].Value = Convert.ToDateTime(row["Created"].ToString()).ToString("yyyy/MM/dd H:mm");
                    this.dgvHangerBars.Rows[j].Cells["Modified"].Value = Convert.ToDateTime(row["Modified"].ToString()).ToString("yyyy/MM/dd H:mm");
                    this.dgvHangerBars.Rows[j].Cells["CurrentLocation"].Value = VC.ToString(row["CurrentLocation"]);
                    var lastLocationChangedValue = row["LastLocationChanged"];
                    if (lastLocationChangedValue != null && !string.IsNullOrWhiteSpace(lastLocationChangedValue.ToString()))
                    {
                        this.dgvHangerBars.Rows[j].Cells["LastLocationChanged"].Value = Convert.ToDateTime(lastLocationChangedValue.ToString()).ToString("yyyy/MM/dd H:mm");
                    }
                    else
                    {
                        // Handle the case when the value is null or empty, e.g., set a default value or leave the cell empty
                        this.dgvHangerBars.Rows[j].Cells["LastLocationChanged"].Value = string.Empty; // or any other default value
                    }
                    var HBProcessedChangedValue = row["Processed"];
                    if (HBProcessedChangedValue != null && !string.IsNullOrWhiteSpace(HBProcessedChangedValue.ToString()))
                    {
                        this.dgvHangerBars.Rows[j].Cells["Processed"].Value = Convert.ToDateTime(HBProcessedChangedValue.ToString()).ToString("yyyy/MM/dd H:mm");
                    }
                    else
                    {
                        // Handle the case when the value is null or empty, e.g., set a default value or leave the cell empty
                        this.dgvHangerBars.Rows[j].Cells["Processed"].Value = string.Empty; // or any other default value
                    }
                    

                    j++;
                }
            }
            this.SetGrid();
        }

        private void SetGrid()
        {

            dgvHangerBars.Columns["ID"].Visible = false;

            dgvHangerBars.Columns["RowNumber"].DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleRight;

            dgvHangerBars.Columns["Status"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;


            dgvHangerBars.Columns["RowNumber"].Width = ((dgvHangerBars.Width * 5) / 100);
            dgvHangerBars.Columns["HangerBarcode"].Width = ((dgvHangerBars.Width * 6) / 100);
            dgvHangerBars.Columns["CurrentLocation"].Width = ((dgvHangerBars.Width * 8) / 100);
            dgvHangerBars.Columns["Status"].Width = ((dgvHangerBars.Width * 6) / 100);
            dgvHangerBars.Columns["Length"].Width = ((dgvHangerBars.Width * 6) / 100);
            dgvHangerBars.Columns["diameter"].Width = ((dgvHangerBars.Width * 7) / 100);
            dgvHangerBars.Columns["TareWt"].Width = ((dgvHangerBars.Width * 5) / 100);
            dgvHangerBars.Columns["Padded"].Width = ((dgvHangerBars.Width * 6) / 100);
            dgvHangerBars.Columns["Created"].Width = ((dgvHangerBars.Width * 11) / 100);
            dgvHangerBars.Columns["Modified"].Width = ((dgvHangerBars.Width * 11) / 100);
            dgvHangerBars.Columns["LastLocationChanged"].Width = ((dgvHangerBars.Width * 11) / 100);
            dgvHangerBars.Columns["style"].Width = ((dgvHangerBars.Width * 6) / 100);

        }
        private void InitializeDataGridViewColumns()
        {
            dgvHangerBars.Columns.Add("RowNumber", "Seq. #");
            dgvHangerBars.Columns.Add("ID", "ID");
            dgvHangerBars.Columns.Add("HangerBarcode", "Hanger Bar ID");
            dgvHangerBars.Columns.Add("CurrentLocation", "Current Location");
            dgvHangerBars.Columns.Add("LastLocationChanged", "Last Location Changed Date");
            dgvHangerBars.Columns.Add("TareWt", "Tare Wt.");
            dgvHangerBars.Columns.Add("style", "Style");
            dgvHangerBars.Columns.Add("Length", "Length");
            dgvHangerBars.Columns.Add("diameter", "Diameter");
            dgvHangerBars.Columns.Add("Padded", "Padded");
            dgvHangerBars.Columns.Add("Created", "Created");
            dgvHangerBars.Columns.Add("Modified", "Modified");
            dgvHangerBars.Columns.Add("Processed", "HB Last Processed");
            dgvHangerBars.Columns.Add("Status", "Status");
        }

        private void SetFormattedCellValue(DataGridViewCell cell, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                cell.Value = Convert.ToDateTime(value).ToString("yyyy/MM/dd H:mm");
            }
        }
        //private void FillGrid()
        //{
        //    LoadStyleList();
        //    DataTable dtHangers = BL.Common.GetAllHangerBars();

        //    if (dgvHangerBars.Rows.Count == 0)
        //    {
        //        dgvHangerBars.Columns.Add("RowNumber", "Seq. #");
        //        dgvHangerBars.Columns.Add("ID", "ID");
        //        dgvHangerBars.Columns.Add("HangerBarcode", "Hanger Bar ID");
        //        dgvHangerBars.Columns.Add("style", "Style");
        //        dgvHangerBars.Columns.Add("Status", "Status");
        //        dgvHangerBars.Columns.Add("Length", "Length");
        //        dgvHangerBars.Columns.Add("diameter", "Diameter");
        //        dgvHangerBars.Columns.Add("Padded", "Padded");
        //        dgvHangerBars.Columns.Add("Created", "Created");
        //        dgvHangerBars.Columns.Add("Modified", "Modified");
        //        dgvHangerBars.Columns.Add("CurrentLocation", "Current Location");

        //    }

        //    //dgvHangerBars.Rows.Clear();


        //    if (dtHangers.Rows.Count > 0)
        //    {
        //        int j = 0;
        //        int rowNumber = 1;

        //        dtHangers.Columns.Add("RowNumber", typeof(System.Int32));

        //        foreach (DataRow dtRow in dtHangers.Rows)
        //        {
        //            dtRow["RowNumber"] = rowNumber;
        //            rowNumber++;
        //        }

        //        foreach (DataRow row in dtHangers.Rows)
        //        {

        //            //dgvHangerBars.Rows.Add();

        //            dgvHangerBars.Rows[j].Cells["RowNumber"].Value = row["RowNumber"];

        //            //if (VC.ToString(row["MachineRedableCartID"]) != null)
        //            //{
        //            //    dgvHangerBars.Rows[j].Cells["MachineRedableCartID"].Value = VC.ToString(row["MachineRedableCartID"]);                        
        //            //}
        //            if (VC.ToString(row["HangerBarcode"]) != null)
        //            {
        //                dgvHangerBars.Rows[j].Cells["HangerBarcode"].Value = VC.ToString(row["HangerBarcode"]);
        //            }
        //            if (VC.ToString(row["style"]) != null)
        //            {
        //                if (stylesList.Count > 0)
        //                {
        //                    dgvHangerBars.Rows[j].Cells["style"].Value = stylesList[Convert.ToInt32(VC.ToString(row["style"]))];
        //                }
        //            }

        //            if (row["Status"] != null)
        //            {
        //                if (VC.ToString(row["Status"]) == "False")
        //                {
        //                    dgvHangerBars.Rows[j].Cells["Status"].Value = "No";
        //                }
        //                else
        //                {
        //                    dgvHangerBars.Rows[j].Cells["Status"].Value = "Yes";
        //                }
        //            }

        //            if (VC.ToString(row["Length"]) != null)
        //            {
        //                dgvHangerBars.Rows[j].Cells["Length"].Value = VC.ToString(row["Length"]);
        //            }
        //            if (VC.ToString(row["diameter"]) != null)
        //            {
        //                dgvHangerBars.Rows[j].Cells["diameter"].Value = VC.ToString(row["diameter"]);
        //            }

        //            if (row["Padded"] != null)
        //            {
        //                if (VC.ToString(row["Padded"]) == "False")
        //                {
        //                    dgvHangerBars.Rows[j].Cells["Padded"].Value = "No";
        //                }
        //                else
        //                {
        //                    dgvHangerBars.Rows[j].Cells["Padded"].Value = "Yes";
        //                }
        //            }

        //            if (!string.IsNullOrEmpty(Convert.ToString(row["Created"])))
        //            {
        //                dgvHangerBars.Rows[j].Cells["Created"].Value =
        //                    Convert.ToDateTime(VC.ToString(row["Created"])).
        //                    ToString("yyyy/MM/dd H:mm");
        //            }
        //            if (!string.IsNullOrEmpty(Convert.ToString(row["Modified"])))
        //            {
        //                dgvHangerBars.Rows[j].Cells["Modified"].Value =
        //                    Convert.ToDateTime(VC.ToString(row["Modified"])).
        //                    ToString("yyyy/MM/dd H:mm");
        //            }

        //            if (VC.ToString(row["CurrentLocation"]) != null)
        //            {
        //                dgvHangerBars.Rows[j].Cells["CurrentLocation"].Value = VC.ToString(row["CurrentLocation"]);
        //            }

        //            j++;
        //            rowNumber++;
        //        }


        //    }

        //}

        private void HangerBarForm_Load(object sender, EventArgs e)
        {
            FillGrid();
            
            //if (dgvHangerBars.Rows.Count > 0)
            //{

            //}
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            operation = OperationEnum.Create;
            CallForm(operation);
        }

        private void CallForm(OperationEnum operation)
        {
            Id = 0;

            string hangerID = "";

            if (dgvHangerBars.SelectedRows.Count > 0)
            {
                Id = Convert.ToInt32(dgvHangerBars.SelectedRows[0].Cells["ID"].Value);
                hangerID = dgvHangerBars.SelectedRows[0].Cells["HangerBarcode"].Value.ToString();
            }

            switch (operation)
            {
                case OperationEnum.Create:
                    objHangerBarEditor  =
                        new HangerBarEditorForm(operation,this.Text);
                    //objCustomerServiceRequestsEdit.DisableInViewMode();
                    objHangerBarEditor.ShowDialog();
                    drResult = objHangerBarEditor.DrResult;
                    Id = objHangerBarEditor.ID;
                    this.FillGrid();
                  
                    break;

                case OperationEnum.Edit:
                    if (dgvHangerBars.Rows.Count > 0)
                    {
                        //if (!Classes.TransactionLock.CheckTransactionLock(ConcurrencyEnum.Customer, this.id))
                        //{
                        objHangerBarEditor =
                            new HangerBarEditorForm(operation,this.Text);
                        objHangerBarEditor.HangerBarcode = hangerID;
                        objHangerBarEditor.ShowDialog();
                        drResult = objHangerBarEditor.DrResult;
                        // Reset transaction flag
                        //BL.Customer.CustomerUpdateLockedFlag(this.id, false);
                        this.FillGrid();
                        //}
                    }
                    break;

                case OperationEnum.View:
                    if (dgvHangerBars.Rows.Count > 0)
                    {                       
                        objHangerBarEditor =
                            new HangerBarEditorForm(operation,this.Text);
                        objHangerBarEditor.HangerBarcode = hangerID;
                        objHangerBarEditor.ShowDialog();
                        drResult = objHangerBarEditor.DrResult;
                        this.FillGrid();
                    }
                    break;



                //default:
                //    if (dgvCustomersList.Rows.Count > 0)
                //    {
                //        objCustomersCreateEditDeleteForm =
                //            new CustomerCreateEditForm(operation);
                //        objCustomersCreateEditDeleteForm.DisableInViewMode();
                //        objCustomersCreateEditDeleteForm.Id = id;
                //        objCustomersCreateEditDeleteForm.ShowDialog();
                //    }
                //    break;
            }
        }

        private void UpdateGrid()
        {
            DataTable dtHangerBars = BL.Common.GetAllHangerBars();
            if (dtHangerBars.Rows.Count > 0)
            {                
                dgvHangerBars.DataSource = dtHangerBars;
            }
        }

        private void dgvHangerBars_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvHangerBars_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    btnEdit.PerformClick();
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
                operation = OperationEnum.Edit;
                CallForm(operation);
            }
            catch (Exception ex)
            {
              
                Classes.Common.DisplayError(ex);
            }
        }

        private void txtHangerID_Leave(object sender, EventArgs e)
        {
            this.FillGrid();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                operation = OperationEnum.View;
                CallForm(operation);
            }
            catch (Exception ex)
            {

                Classes.Common.DisplayError(ex);
            }
        }

        private void cmdUnlockTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                this.UnlockTransactions();
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }

        private void UnlockTransactions()
        {
            try
            {
                //BL.Customer.CustomerUnlockAllTransactions();
                MessageBox.Show("Transactions are unlocked.");
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
    }
}
