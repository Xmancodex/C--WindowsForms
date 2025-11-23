using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace CS314App_xwashington
{
    public partial class Home : Form
    {
        Admin_AddUserAccount admin_AddUserAccount;  
        Admin_ModifyUserAccount admin_ModifyUserAccount;
        public Home()  
        {
            InitializeComponent();
        }
        private void TestForm1_Load(object sender, EventArgs e)
        {
            if (this.Text == "Home - Admin")
            {
                ModifyUser_Button.Visible = true;
                AddNewUser_Button.Visible = true;
            }
            else
            {
                ModifyUser_Button.Visible = false;
                AddNewUser_Button.Visible = false; 
                MessageBox.Show("Coming Soon");
            }
        }
        private void ModifyUser_Button_Click(object sender, EventArgs e)
        {
            if (admin_ModifyUserAccount == null || admin_ModifyUserAccount.IsDisposed) // checks for instance of form
            {
                //creates instance of form
                admin_ModifyUserAccount = new Admin_ModifyUserAccount();  
                
            } 
            admin_ModifyUserAccount.ShowDialog();

        }
        private void AddNewUser_Button_Click(object sender, EventArgs e)
        {
            if (admin_AddUserAccount == null || admin_AddUserAccount.IsDisposed) // checks for instance of form
            {
                //creates instance of form
                admin_AddUserAccount = new Admin_AddUserAccount();
            }
            admin_AddUserAccount.ShowDialog();
        }
        private void SignOut_Button_Click(object sender, EventArgs e)
        {
            this.Close(); // login form will reappear
        }
    }
}
