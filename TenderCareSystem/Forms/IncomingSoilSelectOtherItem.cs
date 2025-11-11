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


    public partial class IncomingSoilSelectOtherItem : Form
    {

        private int otherTypeId = 0;
        private decimal grossWeight = 0;


        public int OtherTypeId
        {
            set
            {
                this.otherTypeId = value;
            }
            get
            {
                return this.otherTypeId;
            }
        }


        public decimal GrossWeight
        {
            set
            {
                this.grossWeight = value;
            }
            get
            {
                return this.grossWeight;
            }
        }

        public IncomingSoilSelectOtherItem()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.validateData())
            {
                this.setValues();
                this.Close();

            }
           


        }

        private void setValues()
        {
            this.otherTypeId = VC.ToInt32(this.cboOthertems.SelectedIndex);
            this.grossWeight = VC.ToDecimal(this.txtItemGrossWt.Text.ToString());
        }

        private bool validateData()
        {
            bool flag = true;


            if (this.cboOthertems.SelectedIndex == 0)
            {
                MessageBox.Show("Please select Other item type");
                this.cboOthertems.Focus();
                flag = false;
            }
            else if ((string.IsNullOrEmpty(this.txtItemGrossWt.Text)) || (VC.ToInt32(this.txtItemGrossWt.Text) == 0))
            {
                MessageBox.Show("Please enter gross weight");
                this.txtItemGrossWt.Select();
                flag = false;
            }

            return flag;
        }

        private void IncomingSoilSelectOtherItem_Load(object sender, EventArgs e)
        {
            this.cboOthertems.Text = "--Please select item type--";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
