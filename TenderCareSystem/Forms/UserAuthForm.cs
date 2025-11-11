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
    public partial class UserAuthForm : Form
    {
        public UserAuthForm()
        {
            InitializeComponent();
        }
        public DataTable UserData { get; set; }
        public void btnOK_Click(object sender, EventArgs e)
        { 
            if (Validate())
            {
                var User = BL.User.UserSelect(1).Where(x => x.Username.ToLower() == txtUsername.Text.ToLower() && x.Password.ToLower() == txtPassword.Text.ToLower()).ToList();
                 if (User.Count>0)
                 {
                     if (TenderCareInformationSystemForm.UserID == User[0].ID)
                     {
                         UserData = Classes.Common.ListToDataTable(User);
                         this.DialogResult = DialogResult.OK;
                     }
                     else
                     {
                         MessageBox.Show("Login Username and password does not match with current one!");
                     }
                 }
                 else
                 {
                     MessageBox.Show("No user exists!");
                 }              
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private new bool Validate()
        {
            bool isvalid = true;
            if(String.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid username!");
                return isvalid = false;
            }
            if (String.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                MessageBox.Show("Please enter a valid password!");
                return isvalid = false;
            }
            return isvalid;
        }
    }
}
