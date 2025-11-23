namespace CS314App_xwashington
{
    partial class AdminAddUserAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Name_Label = new System.Windows.Forms.Label();
            this.Role_Label = new System.Windows.Forms.Label();
            this.Username_label = new System.Windows.Forms.Label();
            this.Password_label = new System.Windows.Forms.Label();
            this.RoleCb_combobox = new System.Windows.Forms.ComboBox();
            this.NameTb_textbox = new System.Windows.Forms.TextBox();
            this.UsernameTB_textbox = new System.Windows.Forms.TextBox();
            this.PasswordTB_textbox = new System.Windows.Forms.TextBox();
            this.AddUser_Button = new System.Windows.Forms.Button();
            this.Close_Button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Name_Label
            // 
            this.Name_Label.AutoSize = true;
            this.Name_Label.Location = new System.Drawing.Point(106, 102);
            this.Name_Label.Name = "Name_Label";
            this.Name_Label.Size = new System.Drawing.Size(38, 13);
            this.Name_Label.TabIndex = 0;
            this.Name_Label.Text = "Name:";
            // 
            // Role_Label
            // 
            this.Role_Label.AutoSize = true;
            this.Role_Label.Location = new System.Drawing.Point(112, 45);
            this.Role_Label.Name = "Role_Label";
            this.Role_Label.Size = new System.Drawing.Size(32, 13);
            this.Role_Label.TabIndex = 1;
            this.Role_Label.Text = "Role:";
            // 
            // Username_label
            // 
            this.Username_label.AutoSize = true;
            this.Username_label.Location = new System.Drawing.Point(86, 161);
            this.Username_label.Name = "Username_label";
            this.Username_label.Size = new System.Drawing.Size(58, 13);
            this.Username_label.TabIndex = 2;
            this.Username_label.Text = "Username:";
            // 
            // Password_label
            // 
            this.Password_label.AutoSize = true;
            this.Password_label.Location = new System.Drawing.Point(88, 221);
            this.Password_label.Name = "Password_label";
            this.Password_label.Size = new System.Drawing.Size(56, 13);
            this.Password_label.TabIndex = 3;
            this.Password_label.Text = "Password:";
            // 
            // RoleCb_combobox
            // 
            this.RoleCb_combobox.FormattingEnabled = true;
            this.RoleCb_combobox.Items.AddRange(new object[] {
            "Admin",
            "User"});
            this.RoleCb_combobox.Location = new System.Drawing.Point(150, 37);
            this.RoleCb_combobox.Name = "RoleCb_combobox";
            this.RoleCb_combobox.Size = new System.Drawing.Size(151, 21);
            this.RoleCb_combobox.TabIndex = 4;
            this.RoleCb_combobox.SelectedIndexChanged += new System.EventHandler(this.RoleCb_combobox_SelectedIndexChanged);
            // 
            // NameTb_textbox
            // 
            this.NameTb_textbox.Location = new System.Drawing.Point(150, 99);
            this.NameTb_textbox.Name = "NameTb_textbox";
            this.NameTb_textbox.Size = new System.Drawing.Size(151, 20);
            this.NameTb_textbox.TabIndex = 5;
            // 
            // UsernameTB_textbox
            // 
            this.UsernameTB_textbox.Location = new System.Drawing.Point(150, 158);
            this.UsernameTB_textbox.Name = "UsernameTB_textbox";
            this.UsernameTB_textbox.Size = new System.Drawing.Size(151, 20);
            this.UsernameTB_textbox.TabIndex = 6;
            // 
            // PasswordTB_textbox
            // 
            this.PasswordTB_textbox.Location = new System.Drawing.Point(150, 221);
            this.PasswordTB_textbox.Name = "PasswordTB_textbox";
            this.PasswordTB_textbox.Size = new System.Drawing.Size(151, 20);
            this.PasswordTB_textbox.TabIndex = 7;
            // 
            // AddUser_Button
            // 
            this.AddUser_Button.Location = new System.Drawing.Point(89, 304);
            this.AddUser_Button.Name = "AddUser_Button";
            this.AddUser_Button.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.AddUser_Button.Size = new System.Drawing.Size(100, 40);
            this.AddUser_Button.TabIndex = 8;
            this.AddUser_Button.Text = "Add User";
            this.AddUser_Button.UseVisualStyleBackColor = true;
            // 
            // Close_Button
            // 
            this.Close_Button.Location = new System.Drawing.Point(236, 304);
            this.Close_Button.Name = "Close_Button";
            this.Close_Button.Size = new System.Drawing.Size(100, 40);
            this.Close_Button.TabIndex = 9;
            this.Close_Button.Text = "Close";
            this.Close_Button.UseVisualStyleBackColor = true;
            // 
            // AdminAddUserAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 396);
            this.Controls.Add(this.Close_Button);
            this.Controls.Add(this.AddUser_Button);
            this.Controls.Add(this.PasswordTB_textbox);
            this.Controls.Add(this.UsernameTB_textbox);
            this.Controls.Add(this.NameTb_textbox);
            this.Controls.Add(this.RoleCb_combobox);
            this.Controls.Add(this.Password_label);
            this.Controls.Add(this.Username_label);
            this.Controls.Add(this.Role_Label);
            this.Controls.Add(this.Name_Label);
            this.Name = "AdminAddUserAccount";
            this.Text = "Admin- Add User Account";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Name_Label;
        private System.Windows.Forms.Label Role_Label;
        private System.Windows.Forms.Label Username_label;
        private System.Windows.Forms.Label Password_label;
        private System.Windows.Forms.ComboBox RoleCb_combobox;
        private System.Windows.Forms.TextBox NameTb_textbox;
        private System.Windows.Forms.TextBox UsernameTB_textbox;
        private System.Windows.Forms.TextBox PasswordTB_textbox;
        private System.Windows.Forms.Button AddUser_Button;
        private System.Windows.Forms.Button Close_Button;
    }
}