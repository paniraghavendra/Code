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
    public partial class OutgoingCleanDisplayFormDetails_LinenUpdate : Form
    {
        #region Variables

        private int OutgoingCleanLinenItemsID;
        private int LinenItemID;
        private int cartID;
        private int weighMasterID;
        private int CusId;
        private int DivId;
        private string DiscartType;
        private string EstimatedQuantity;
        private string PhysicalCount;
        private string CalculatedNetWt;
        private string ActualNetWt;
        private string caption = string.Empty;
        private string outgoingCleanNumber = string.Empty;
        private OutgoingCleanDisplayForm obj;
        #endregion Variables
        public OutgoingCleanDisplayFormDetails_LinenUpdate()
        {
            InitializeComponent();
        }

        public OutgoingCleanDisplayFormDetails_LinenUpdate(int OutgoingCleanLinenItemsID, int LinenItemID,int CusId, int DivId, int crtID, string DiscartType, string EstimatedQuantity, string PhysicalCount, string CalculatedNetWt, string ActualNetWt, string cap, string outCleanNumber, int wmID,OutgoingCleanDisplayForm obj)
        {
            InitializeComponent();
            this.OutgoingCleanLinenItemsID = OutgoingCleanLinenItemsID;
            this.LinenItemID = LinenItemID;
            this.CusId = CusId;
            this.DivId = DivId;
            this.cartID = crtID;
            this.DiscartType = DiscartType;
            this.EstimatedQuantity = EstimatedQuantity;
            this.PhysicalCount = PhysicalCount;
            this.CalculatedNetWt = CalculatedNetWt;
            this.ActualNetWt = ActualNetWt;
            this.caption = cap;
            this.outgoingCleanNumber = outCleanNumber;
            this.weighMasterID = wmID;
            this.obj = obj;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            int UpdatedLinenItemId=Convert.ToInt32(cboLinenItem.SelectedValue);
            string Qry = String.Format("update OutgoingCleanLinenItems set LinenItemID={1} where ID={0}", OutgoingCleanLinenItemsID, UpdatedLinenItemId);
            int i=Common.Inline_ExecuteNonQry(Qry);
            if(i>0)
            {
                //inserting Log Message in [dbo].[LogTable]
                string LogMsg  = "OutgoingCleanLinenItems table LinenItemID updated from {0} to {1} for CustomerId={2} , DivId={3} , CartId={4}, outgoingCleanNumber={5} and OutgoingCleanLinenItemsID={6}";
                Qry = String.Format("insert into LogTable values('{0}','{1}')", DateTime.Now, LogMsg);
                Common.Inline_ExecuteNonQry(String.Format(Qry, LinenItemID, UpdatedLinenItemId, CusId, DivId, cartID, outgoingCleanNumber, OutgoingCleanLinenItemsID));
                MessageBox.Show("Linen Item Updated Successfully");
                //this.Hide();
                //this.obj.Hide();
                this.Close();
                this.obj.Hide();
                this.Dispose();
                this.obj.Dispose();
                var OutgoingCleanDisplayFormObj = new OutgoingCleanDisplayForm(CusId, cartID, outgoingCleanNumber, DivId, caption, false, weighMasterID);
                OutgoingCleanDisplayFormObj.ShowDialog();
                
            }
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OutgoingCleanDisplayFormDetails_LinenUpdate_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = this.caption + " - " + this.Text;
                BindComboBox();
                this.DiscardTypeLabel.Text = DiscartType;
                this.EstimatedQtyLabel.Text = EstimatedQuantity;
                this.PhysicalCountLabel.Text = PhysicalCount;
                this.CalculatedNetWtLabel.Text = CalculatedNetWt;
                this.ActualNetWtLabel.Text = ActualNetWt;
            }
            catch (Exception ex)
            {
                Common.DisplayError(ex);
            }
        }
        private void BindComboBox()
        {
            var objList = new List<Entities.LinenItemsExpectedWithName>();

            objList = BL.LinenItemsExpected.LinenItemsExpectedSelectForCustomer(
                this.CusId, this.DivId);

            if ((objList != null) && (objList.Count > 0))
            {
                DataTable dtLinenItems = Common.ListToDataTable(objList);

                if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                {


                    if ((dtLinenItems != null) && (dtLinenItems.Rows.Count > 0))
                    {
                        this.cboLinenItem.DataSource = dtLinenItems;
                        this.cboLinenItem.DisplayMember = "Name";
                        this.cboLinenItem.ValueMember = "LinenItemID";
                        this.cboLinenItem.SelectedValue = LinenItemID;
                    }

                }
            }
        }

        private void OutgoingCleanDisplayFormDetails_LinenUpdate_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
