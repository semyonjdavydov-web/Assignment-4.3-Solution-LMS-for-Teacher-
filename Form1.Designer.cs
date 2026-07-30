namespace Assignment_4._3_Solution__LMS_for_Teacher_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUserId = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(476, 157);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(254, 31);
            txtUserId.TabIndex = 0;
            txtUserId.Text = "Enter Username";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(476, 229);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(254, 31);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "Enter Password";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(541, 292);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(114, 35);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1158, 550);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUserId);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUserId;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}
