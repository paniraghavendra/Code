using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TenderCareSystem.ReportForms
{
    public partial class Form1 : Form
    {
        private Form1()
        {
            InitializeComponent();


        }

        public Form1(int q){

    }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    class Base{
        static  void main(){

    Form1 f =  new Form1(2);
}
    }
     
}
