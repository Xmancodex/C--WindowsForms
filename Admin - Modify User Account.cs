using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS314App_xwashington
{
    public partial class Admin_ModifyUserAccount : Form
    {
        public Admin_ModifyUserAccount()
        {
            InitializeComponent();
            getCurrentUsers(); 
        }
        private void Admin_ModifyUserAccount_Load(object sender, EventArgs e)
        {

        }
        private void getCurrentUsers()
        {
            // TO DO: populate list box with current users from database   
            UserAccount_combobox.Items.Clear();
            UserAccount_combobox.Items.Add("Admin");
            UserAccount_combobox.Items.Add("User1");
        }
        private void Update_button_Click(object sender, EventArgs e)
        { 
            getCurrentUsers();
        }
        private void UserAccount_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
