using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TenderCareSystem.Forms
{
    public partial class ToDoListNewForm : Form
    {
        private ToDoListNewEditForm objCustomerServiceRequestsEdit;

        public ToDoListNewForm()
        {
            InitializeComponent();
        }

        private void ToDoListNewForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            objCustomerServiceRequestsEdit =
                        new ToDoListNewEditForm();
            objCustomerServiceRequestsEdit.ShowDialog();
        }
    }
}
