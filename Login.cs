using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS314App_xwashington
{
    public partial class Login : Form
    {
        // add a constructor for the Home form 
        Home home; 
        public Login()
        {
            InitializeComponent();
      
        }
        private void Login_Load(object sender, EventArgs e)
        {

        }
        private void QuitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void LoginButton_Click(object sender, EventArgs e)
        {
            if (home == null || home.IsDisposed) // checks for instance of form
            {
                //creates instance of form
                home = new Home();
            }
            if (Username_TextBox.Text.Equals("admin") && Password_TextBox.Text.Equals("admin1"))
            {
                MessageBox.Show("Login Successful"); 
                home.Text = "Home - Admin";
                home.ShowDialog();
                return;
            } 
            else if (Username_TextBox.Text.Equals("user1") && Password_TextBox.Text.Equals("user123"))
            {
                MessageBox.Show("Login Successful");
                home.Text = "Home";
                home.ShowDialog();
                return;
            }
            else
            {
                MessageBox.Show("Login Failed");
            }
        } 
        private void Password_TextBox_TextChanged(object sender, EventArgs e)
        { 

        }
    }
}
