namespace CS314App_xwashington
{
    partial class Admin_ModifyUserAccount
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
            this.label1 = new System.Windows.Forms.Label();
            this.UserAccount_combobox = new System.Windows.Forms.ComboBox();
            this.Role_Combobox2 = new System.Windows.Forms.ComboBox();
            this.Role_label2 = new System.Windows.Forms.Label();
            this.Name_label2 = new System.Windows.Forms.Label();
            this.Username_label2 = new System.Windows.Forms.Label();
            this.Password_label2 = new System.Windows.Forms.Label();
            this.Name_Textbox2 = new System.Windows.Forms.TextBox();
            this.Username_Textbox2 = new System.Windows.Forms.TextBox();
            this.Password_Textbox2 = new System.Windows.Forms.TextBox();
            this.Update_button = new System.Windows.Forms.Button();
            this.Close_button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "User Accounts:";
            // 
            // UserAccount_combobox
            // 
            this.UserAccount_combobox.FormattingEnabled = true;
            this.UserAccount_combobox.Location = new System.Drawing.Point(136, 49);
            this.UserAccount_combobox.Name = "UserAccount_combobox";
            this.UserAccount_combobox.Size = new System.Drawing.Size(207, 21);
            this.UserAccount_combobox.TabIndex = 1;
            this.UserAccount_combobox.SelectedIndexChanged += new System.EventHandler(this.UserAccount_combobox_SelectedIndexChanged);
            // 
            // Role_Combobox2
            // 
            this.Role_Combobox2.FormattingEnabled = true;
            this.Role_Combobox2.Items.AddRange(new object[] {
            "Admin ",
            "User"});
            this.Role_Combobox2.Location = new System.Drawing.Point(138, 122);
            this.Role_Combobox2.Name = "Role_Combobox2";
            this.Role_Combobox2.Size = new System.Drawing.Size(163, 21);
            this.Role_Combobox2.TabIndex = 2;
            // 
            // Role_label2
            // 
            this.Role_label2.AutoSize = true;
            this.Role_label2.Location = new System.Drawing.Point(100, 125);
            this.Role_label2.Name = "Role_label2";
            this.Role_label2.Size = new System.Drawing.Size(32, 13);
            this.Role_label2.TabIndex = 3;
            this.Role_label2.Text = "Role:";
            // 
            // Name_label2
            // 
            this.Name_label2.AutoSize = true;
            this.Name_label2.Location = new System.Drawing.Point(94, 172);
            this.Name_label2.Name = "Name_label2";
            this.Name_label2.Size = new System.Drawing.Size(38, 13);
            this.Name_label2.TabIndex = 4;
            this.Name_label2.Text = "Name:";
            // 
            // Username_label2
            // 
            this.Username_label2.AutoSize = true;
            this.Username_label2.Location = new System.Drawing.Point(74, 217);
            this.Username_label2.Name = "Username_label2";
            this.Username_label2.Size = new System.Drawing.Size(58, 13);
            this.Username_label2.TabIndex = 5;
            this.Username_label2.Text = "Username:";
            // 
            // Password_label2
            // 
            this.Password_label2.AutoSize = true;
            this.Password_label2.Location = new System.Drawing.Point(74, 265);
            this.Password_label2.Name = "Password_label2";
            this.Password_label2.Size = new System.Drawing.Size(56, 13);
            this.Password_label2.TabIndex = 6;
            this.Password_label2.Text = "Password:";
            // 
            // Name_Textbox2
            // 
            this.Name_Textbox2.Location = new System.Drawing.Point(138, 169);
            this.Name_Textbox2.Name = "Name_Textbox2";
            this.Name_Textbox2.Size = new System.Drawing.Size(162, 20);
            this.Name_Textbox2.TabIndex = 7;
            // 
            // Username_Textbox2
            // 
            this.Username_Textbox2.Location = new System.Drawing.Point(138, 214);
            this.Username_Textbox2.Name = "Username_Textbox2";
            this.Username_Textbox2.Size = new System.Drawing.Size(163, 20);
            this.Username_Textbox2.TabIndex = 8;
            // 
            // Password_Textbox2
            // 
            this.Password_Textbox2.Location = new System.Drawing.Point(136, 262);
            this.Password_Textbox2.Name = "Password_Textbox2";
            this.Password_Textbox2.Size = new System.Drawing.Size(163, 20);
            this.Password_Textbox2.TabIndex = 9;
            // 
            // Update_button
            // 
            this.Update_button.Location = new System.Drawing.Point(77, 347);
            this.Update_button.Name = "Update_button";
            this.Update_button.Size = new System.Drawing.Size(114, 37);
            this.Update_button.TabIndex = 10;
            this.Update_button.Text = "Update Account";
            this.Update_button.UseVisualStyleBackColor = true;
            this.Update_button.Click += new System.EventHandler(this.Update_button_Click);
            // 
            // Close_button2
            // 
            this.Close_button2.Location = new System.Drawing.Point(208, 347);
            this.Close_button2.Name = "Close_button2";
            this.Close_button2.Size = new System.Drawing.Size(105, 37);
            this.Close_button2.TabIndex = 11;
            this.Close_button2.Text = "Close";
            this.Close_button2.UseVisualStyleBackColor = true;
            // 
            // Admin_ModifyUserAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 446);
            this.Controls.Add(this.Close_button2);
            this.Controls.Add(this.Update_button);
            this.Controls.Add(this.Password_Textbox2);
            this.Controls.Add(this.Username_Textbox2);
            this.Controls.Add(this.Name_Textbox2);
            this.Controls.Add(this.Password_label2);
            this.Controls.Add(this.Username_label2);
            this.Controls.Add(this.Name_label2);
            this.Controls.Add(this.Role_label2);
            this.Controls.Add(this.Role_Combobox2);
            this.Controls.Add(this.UserAccount_combobox);
            this.Controls.Add(this.label1);
            this.Name = "Admin_ModifyUserAccount";
            this.Text = "Admin - Modify User Account";
            this.Load += new System.EventHandler(this.Admin_ModifyUserAccount_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox UserAccount_combobox;
        private System.Windows.Forms.ComboBox Role_Combobox2;
        private System.Windows.Forms.Label Role_label2;
        private System.Windows.Forms.Label Name_label2;
        private System.Windows.Forms.Label Username_label2;
        private System.Windows.Forms.Label Password_label2;
        private System.Windows.Forms.TextBox Name_Textbox2;
        private System.Windows.Forms.TextBox Username_Textbox2;
        private System.Windows.Forms.TextBox Password_Textbox2;
        private System.Windows.Forms.Button Update_button;
        private System.Windows.Forms.Button Close_button2;
    }
}