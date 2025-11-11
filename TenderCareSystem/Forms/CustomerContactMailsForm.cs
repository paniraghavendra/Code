using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TenderCareSystem.Classes;
using TenderCareSystem.Enums;

namespace TenderCareSystem.Forms
{
    public partial class CustomerContactMailsForm : Form
    {
        #region private variables

        int custId = 0;
        int custDivId = 0;


        #endregion

        #region public variables

        public int CustomerID
        {
            set
            {
                this.custId = value;
            }
            get
            {
                return this.custId;
            }
        }

        public int CustomerDivisionID
        {
            set
            {
                this.custDivId  = value;
            }
            get
            {
                return this.custDivId;
            }
        }

        #endregion



        public CustomerContactMailsForm()
        {
            InitializeComponent();
        }

        public CustomerContactMailsForm(int custId, int custDivId)
        {
            // TODO: Complete member initialization
            this.custId = custId;
            this.custDivId = custDivId;
            
            InitializeComponent();
        }

        private void lblCustomerName_Click(object sender, EventArgs e)
        {

        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CustomerContactMailsForm_Load(object sender, EventArgs e)
        {

           
                BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

                BL.Customer.FillDivisionComboboxForSelectedCustomerForReport(
                           this.cboCostCentre, true, SelectAllEnum.Select, 0);



                //List<KeyValuePair<string, string>> items = new List<KeyValuePair<string, string>>();
                //foreach (KeyValuePair<string, string> item in this.cboCostCentre.Items)
                //{
                //    items.Add(item);
                //}

                //// Add the new item
                //items.Insert(3, new KeyValuePair<string, string>("3", "<Hotel Management>"));

                //// Now, bind the updated items back to your ComboBox
                //this.cboCostCentre.DataSource = new BindingSource(items, null);
                //this.cboCostCentre.DisplayMember = "Value"; // Set the property to display
                //this.cboCostCentre.ValueMember = "Key"; // Set the property to use as value

                //DataTable dtDivisions = new DataTable();
                //dtDivisions.Columns.Add("ID");
                //dtDivisions.Columns.Add("Division");

                //DataRow row = dtDivisions.NewRow();

                //row["ID"] = 3;
                //row["Division"] = "<Hotel Management>";

                //dtDivisions.Rows.InsertAt(row, 0);

                //if ((dtDivisions != null) && (dtDivisions.Rows.Count > 0))
                //{
                   

                //}


                if (this.custId != 0)
                {
                    this.cboCustomer.SelectedValue = this.custId;
                    this.cboCostCentre.SelectedValue = this.custDivId;
                }

                this.FillGrid();
            


        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.SaveData())
                {
                    MessageBox.Show("Saved Successfully");
                    //dataGridView1.Rows.Clear();

                    BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

                    BL.Customer.FillDivisionComboboxForSelectedCustomerForReport(
                               this.cboCostCentre, true, SelectAllEnum.Select, 0);

                    this.FillGrid();
                }
                this.Close();
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void FillGridForSrManagement()
        {
            dataGridView1.Rows.Clear();
            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue.ToString());
            this.custDivId = 0;
            try
            {
                DataTable dt = BL.Common.GetReportEnabledCustomerContactWise(this.custId, this.custDivId);

                int j = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    this.dataGridView1.Rows.Add();
                    this.dataGridView1.Rows[j].Cells["Column1"].Value = dr["DeliverToName"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column2"].Value = dr["Division"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column4"].Value = dr["UserName"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column10"].Value = dr["JobTitle"].ToString();
                    this.dataGridView1.Rows[j].Cells["CustomerId"].Value = dr["CustId"].ToString();
                    this.dataGridView1.Rows[j].Cells["CostCenterId"].Value = dr["CostCenter"].ToString();
                    this.dataGridView1.Rows[j].Cells["ContactId"].Value = dr["CustomerContactId"].ToString();

                    var t = dr["Report1"].ToString();

                    if (dr["Report1"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report1"].Value = true;
                    }
                    if (dr["Report2"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report2"].Value = true;
                    }
                    if (dr["Report3"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report3"].Value = true;
                    }
                    if (dr["Report4"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report4"].Value = true;
                    }
                    if (dr["Report5"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report5"].Value = true;
                    }
                    if (dr["Report6"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report6"].Value = true;
                    }
                    if (dr["Report7"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report7"].Value = true;
                    }

                    j++;
                }


                //Adding new contacts 
                List<Entities.CustomerEmail> objCustomerEmail = new List<Entities.CustomerEmail>();
                objCustomerEmail = BL.Customer.CustomerEmailSelect(this.custId, this.custDivId);
                DataTable dtMails1 = Classes.Common.ListToDataTable(objCustomerEmail);

                dt = BL.Common.GetReportEnabledCustomerContactWise(this.custId, this.custDivId);

                if (dt.Rows.Count > 0)
                {

                }
                else
                {
                    //int k =  0;
                    //foreach (DataRow dr in dtMails1.Rows)
                    //{
                    //    this.dataGridView1.Rows.Add();

                    //    this.dataGridView1.Rows[k].Cells["Column1"].Value = dr["DeliverToName"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column2"].Value = dr["Division"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column4"].Value = dr["UserName"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column10"].Value = dr["JobTitle"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["CustomerId"].Value = dr["CustId"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["CostCenterId"].Value = dr["CostCenter"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["ContactId"].Value = dr["CustomerContactId"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["report1"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report2"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report3"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report4"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report5"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report6"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report7"].Value = false;
                    //}

                }

                foreach (DataRow dr in dt.Rows)
                {
                    //string checkContactId = dr["ID"].ToString();
                    //foreach (DataRow o in dtMails1.Select("ID <> '" + checkContactId + "'"))
                    //{

                    //}

                }


                //foreach (DataRow drNew in dtMails1.Rows)
                //{
                //    int checkContactId = Convert.ToInt32(drNew["CustomerContactId"].ToString());
                //   foreach(DataRow o in dt.Select("NAME <> 'SAM'")
                //    {

                //    }
                //}


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }
        private void FillGrid()
        {
            dataGridView1.Rows.Clear();
            this.custId = Convert.ToInt32(this.cboCustomer.SelectedValue.ToString());
            this.custDivId = Convert.ToInt32(this.cboCostCentre.SelectedValue.ToString());
            try
            {
                DataTable dt = BL.Common.GetReportEnabledCustomerContactWise(this.custId, this.custDivId);

                int j = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    this.dataGridView1.Rows.Add();
                    this.dataGridView1.Rows[j].Cells["Column1"].Value = dr["DeliverToName"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column2"].Value = dr["Division"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column4"].Value = dr["UserName"].ToString();
                    this.dataGridView1.Rows[j].Cells["Column10"].Value = dr["JobTitle"].ToString();
                    this.dataGridView1.Rows[j].Cells["CustomerId"].Value = dr["CustId"].ToString();
                    this.dataGridView1.Rows[j].Cells["CostCenterId"].Value = dr["CostCenter"].ToString();
                    this.dataGridView1.Rows[j].Cells["ContactId"].Value = dr["CustomerContactId"].ToString();

                    var t = dr["Report1"].ToString();

                    if (dr["Report1"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report1"].Value = true;
                    }
                    if (dr["Report2"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report2"].Value = true;
                    }
                    if (dr["Report3"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report3"].Value = true;
                    }
                    if (dr["Report4"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report4"].Value = true;
                    }
                    if (dr["Report5"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report5"].Value = true;
                    }
                    if (dr["Report6"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report6"].Value = true;
                    }
                    if (dr["Report7"].ToString() == "True")
                    {
                        this.dataGridView1.Rows[j].Cells["report7"].Value = true;
                    }

                    j++;
                }

                //Adding new contacts 
                List<Entities.CustomerEmail> objCustomerEmail = new List<Entities.CustomerEmail>();
                objCustomerEmail = BL.Customer.CustomerEmailSelect(this.custId, this.custDivId);
                DataTable dtMails1 = Classes.Common.ListToDataTable(objCustomerEmail);

                dt = BL.Common.GetReportEnabledCustomerContactWise(this.custId, this.custDivId);

                if (dt.Rows.Count > 0)
                {

                }
                else
                {
                    //int k =  0;
                    //foreach (DataRow dr in dtMails1.Rows)
                    //{
                    //    this.dataGridView1.Rows.Add();
                    //    this.dataGridView1.Rows[k].Cells["Column1"].Value = dr["DeliverToName"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column2"].Value = dr["Division"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column4"].Value = dr["UserName"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["Column10"].Value = dr["JobTitle"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["CustomerId"].Value = dr["CustId"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["CostCenterId"].Value = dr["CostCenter"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["ContactId"].Value = dr["CustomerContactId"].ToString();
                    //    this.dataGridView1.Rows[k].Cells["report1"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report2"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report3"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report4"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report5"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report6"].Value = false;
                    //    this.dataGridView1.Rows[k].Cells["report7"].Value = false;
                    //}

                }

                foreach (DataRow dr in dt.Rows)
                {
                    //string checkContactId = dr["ID"].ToString();
                    //foreach (DataRow o in dtMails1.Select("ID <> '" + checkContactId + "'"))
                    //{

                    //}

                }


                //foreach (DataRow drNew in dtMails1.Rows)
                //{
                //    int checkContactId = Convert.ToInt32(drNew["CustomerContactId"].ToString());
                //   foreach(DataRow o in dt.Select("NAME <> 'SAM'")
                //    {

                //    }
                //}


            }
            catch (Exception ex)
            {
                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void customButton3_Click(object sender, EventArgs e)
        {
            try
            {


                BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

                BL.Customer.FillDivisionComboboxForSelectedCustomer(
                           this.cboCostCentre, true, SelectAllEnum.Select, 0);


                this.FillGrid();

                //DataTable dtInsert = new DataTable();
                //Byte CustomerStatus = 0;
                //// Get Customer data


                //List<Customer> objCustomer = new List<Customer>();
                //objCustomer = BL.Customer.CustomerListSelect(CustomerStatus);

                //// Get Datatable
                //DataTable dtCustomer = Classes.Common.ListToDataTable(objCustomer);

                //foreach (DataRow dr in dtCustomer.Rows)
                //{

                //    int customerId = Convert.ToInt32(dr["ID"].ToString());
                //    if (customerId == 13)
                //    {

                //    }

                //    for (int i = 1; i < 4; i++)
                //    {
                //        List<Entities.CustomerEmail> objCustomerEmail = new List<Entities.CustomerEmail>();
                //        objCustomerEmail = BL.Customer.CustomerEmailSelect(customerId, i);

                //        DataTable dtMails1 = Classes.Common.ListToDataTable(objCustomerEmail);

                //        foreach (DataRow drN in dtMails1.Rows)
                //        {
                //            int custContId = Convert.ToInt32(drN["ID"].ToString());
                //            //int custId,int costcenter,int custcontId,bool report1,bool report2,bool report3,bool report4,bool report5,bool report6,bool report7
                //            BL.Common.CustomerContactsMailFormInsertdata(customerId, i, custContId, false, false, false, false, false, false, false);
                //        }

                //    }






                //}


            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private void cboCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.FillGrid();
        }

        private void cboCostCentre_SelectionChangeCommitted(object sender, EventArgs e)
        {
            this.FillGrid();
        }

        private void customButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.SaveData())
                {
                    MessageBox.Show("Saved Successfully");
                    //dataGridView1.Rows.Clear();

                    BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

                    BL.Customer.FillDivisionComboboxForSelectedCustomer(
                               this.cboCostCentre, true, SelectAllEnum.Select, 0);

                    this.FillGrid();
                }
            }
            catch (Exception ex)
            {

                Classes.ErrorHandler.LogExceptionToDataBase(ex, string.Empty);
            }
        }

        private bool SaveData()
        {
            bool flag = false;

            foreach (DataGridViewRow dgvRow in dataGridView1.Rows)
            {
                int rowIndex = 0;
                int custId = 0;
                int custdivId = 0;
                int custContId = 0;
                bool report1 = false;
                bool report2 = false;
                bool report3 = false;
                bool report4 = false;
                bool report5 = false;
                bool report6 = false;
                bool report7 = false;
                rowIndex = dgvRow.Index;


                //this.dataGridView1.Rows[j].Cells["Column1"].Value = dr["DeliverToName"].ToString();
                //this.dataGridView1.Rows[j].Cells["Column2"].Value = dr["Division"].ToString();
                //this.dataGridView1.Rows[j].Cells["Column4"].Value = dr["UserName"].ToString();
                //this.dataGridView1.Rows[j].Cells["Column10"].Value = dr["JobTitle"].ToString();
                //this.dataGridView1.Rows[j].Cells["CustomerId"].Value = dr["CustId"].ToString();
                //this.dataGridView1.Rows[j].Cells["CostCenterId"].Value = dr["CostCenter"].ToString();
                //this.dataGridView1.Rows[j].Cells["ContactId"].Value = dr["CustomerContactId"].ToString();
                //
                if ((dgvRow.Cells["CustomerId"].Value != null)
                    && (VC.ToString(dgvRow.Cells["CustomerId"].Value) != string.Empty))
                {
                    custId = VC.ToInt32(dgvRow.Cells["CustomerId"].Value);
                }
                else
                {
                    custId = 0;
                }
                if ((dgvRow.Cells["CostCenterId"].Value != null)
                    && (VC.ToString(dgvRow.Cells["CostCenterId"].Value) != string.Empty))
                {
                    custdivId = VC.ToInt32(dgvRow.Cells["CostCenterId"].Value);
                }
                else
                {
                    custdivId = 0;
                }
                if ((dgvRow.Cells["ContactId"].Value != null)
                  && (VC.ToString(dgvRow.Cells["ContactId"].Value) != string.Empty))
                {
                    custContId = VC.ToInt32(dgvRow.Cells["ContactId"].Value);
                }
                else
                {
                    custContId = 0;
                }

                if (dgvRow.Cells["report1"].Value != null)
                {
                    if (dgvRow.Cells["report1"].Value.ToString() == "True")
                    {
                        report1 = true;
                    }

                }
                else
                {
                    report1 = false;
                }
                if (dgvRow.Cells["report2"].Value != null)
                {
                    if (dgvRow.Cells["report2"].Value.ToString() == "True")
                    {
                        report2 = true;
                    }

                }
                else
                {
                    report2 = false;
                }

                if (dgvRow.Cells["report3"].Value != null)
                {
                    if (dgvRow.Cells["report3"].Value.ToString() == "True")
                    {
                        report3 = true;
                    }

                }
                else
                {
                    report3 = false;
                }
                if (dgvRow.Cells["report4"].Value != null)
                {
                    if (dgvRow.Cells["report4"].Value.ToString() == "True")
                    {
                        report4 = true;
                    }

                }
                else
                {
                    report4 = false;
                }
                if (dgvRow.Cells["report5"].Value != null)
                {
                    if (dgvRow.Cells["report5"].Value.ToString() == "True")
                    {
                        report5 = true;
                    }

                }
                else
                {
                    report5 = false;
                }
                if (dgvRow.Cells["report6"].Value != null)
                {
                    if (dgvRow.Cells["report6"].Value.ToString() == "True")
                    {
                        report6 = true;
                    }

                }
                else
                {
                    report6 = false;
                }
                if (dgvRow.Cells["report7"].Value != null)
                {
                    if (dgvRow.Cells["report7"].Value.ToString() == "True")
                    {
                        report7 = true;
                    }

                }
                else
                {
                    report7 = false;
                }

                if (custdivId == 4)
                {
                    BL.Common.CustomerContactsMailFormInsertdataForSrManagement(custId, custdivId, custContId, report1, report2, report3, report4, report5, report6, report7);
                }
                else
                {
                    BL.Common.CustomerContactsMailFormInsertdata(custId, custdivId, custContId, report1, report2, report3, report4, report5, report6, report7);
                }



            }
            flag = true;
            return flag;
        }

        private void customButton2_Click(object sender, EventArgs e)
        {
            BL.Customer.FillCustomerCombobox(this.cboCustomer, true, Enums.SelectAllEnum.Select);

            BL.Customer.FillDivisionComboboxForSelectedCustomer(
                       this.cboCostCentre, true, SelectAllEnum.Select, 0);


            this.FillGrid();
        }
    }
}