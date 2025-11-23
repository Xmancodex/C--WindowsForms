namespace CS314App_xwashington
{
    partial class Home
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
            this.ModifyUser_Button = new System.Windows.Forms.Button();
            this.AddNewUser_Button = new System.Windows.Forms.Button();
            this.SignOut_Button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ModifyUser_Button
            // 
            this.ModifyUser_Button.Location = new System.Drawing.Point(438, 56);
            this.ModifyUser_Button.Name = "ModifyUser_Button";
            this.ModifyUser_Button.Size = new System.Drawing.Size(214, 77);
            this.ModifyUser_Button.TabIndex = 0;
            this.ModifyUser_Button.Text = "Modify User Account";
            this.ModifyUser_Button.UseVisualStyleBackColor = true;
            this.ModifyUser_Button.Click += new System.EventHandler(this.ModifyUser_Button_Click);
            // 
            // AddNewUser_Button
            // 
            this.AddNewUser_Button.Location = new System.Drawing.Point(29, 56);
            this.AddNewUser_Button.Name = "AddNewUser_Button";
            this.AddNewUser_Button.Size = new System.Drawing.Size(199, 77);
            this.AddNewUser_Button.TabIndex = 1;
            this.AddNewUser_Button.Text = "Add New User Account";
            this.AddNewUser_Button.UseVisualStyleBackColor = true;
            this.AddNewUser_Button.Click += new System.EventHandler(this.AddNewUser_Button_Click);
            // 
            // SignOut_Button
            // 
            this.SignOut_Button.Location = new System.Drawing.Point(245, 300);
            this.SignOut_Button.Name = "SignOut_Button";
            this.SignOut_Button.Size = new System.Drawing.Size(165, 61);
            this.SignOut_Button.TabIndex = 2;
            this.SignOut_Button.Text = "Sign Out";
            this.SignOut_Button.UseVisualStyleBackColor = true;
            this.SignOut_Button.Click += new System.EventHandler(this.SignOut_Button_Click);
            // 
            // Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 461);
            this.Controls.Add(this.SignOut_Button);
            this.Controls.Add(this.AddNewUser_Button);
            this.Controls.Add(this.ModifyUser_Button);
            this.Name = "Home";
            this.Text = "Home";
            this.Load += new System.EventHandler(this.TestForm1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ModifyUser_Button;
        private System.Windows.Forms.Button AddNewUser_Button;
        private System.Windows.Forms.Button SignOut_Button;
    }
}