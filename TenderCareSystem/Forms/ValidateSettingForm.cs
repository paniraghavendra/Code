using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Entities;
namespace TenderCareSystem.Forms
{
    public partial class ValidateSettingForm : Form
    {
        public ValidateSettingForm()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (ValidateToSettingUser())
            {
                this.Close();
                DatabaseSettingsForm objDatabaseSettingsForm = new DatabaseSettingsForm();
                objDatabaseSettingsForm.ShowDialog();
                
            }
        }

        public bool ValidateToSettingUser()
        {
            List<User> objUser = new List<User>();
            objUser = BL.User.UserSelect(1);
            bool bUser = true;
            foreach (User user1 in objUser)
            {
                if ((txtUsername.Text.Trim() == user1.Username) && (txtPassword.Text.Trim() == user1.Password))
                {
                        bUser = false;
                    if (user1.UserType == 1)
                    {
                        return true;
                    }
                    else
                    {

                        MessageBox.Show(user1.Name + " does not have Administrator rights !!!", "Tender Care System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                }
            }
             
            if(bUser)
                MessageBox.Show("Please enter correct user name and password","Tender Care System");

            return false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
