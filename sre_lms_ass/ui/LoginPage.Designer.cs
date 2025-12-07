namespace sre_lms_ass.ui
{
    partial class LoginPage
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
            tb_username = new TextBox();
            tb_password = new TextBox();
            bt_login = new Button();
            lbl_error = new Label();
            SuspendLayout();
            // 
            // tb_username
            // 
            tb_username.Location = new Point(363, 172);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(125, 27);
            tb_username.TabIndex = 0;
            // 
            // tb_password
            // 
            tb_password.Location = new Point(363, 221);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(125, 27);
            tb_password.TabIndex = 1;
            // 
            // bt_login
            // 
            bt_login.Location = new Point(363, 305);
            bt_login.Name = "bt_login";
            bt_login.Size = new Size(94, 29);
            bt_login.TabIndex = 2;
            bt_login.Text = "Login";
            bt_login.UseVisualStyleBackColor = true;
            bt_login.Click += bt_login_Click;
            // 
            // lbl_error
            // 
            lbl_error.AutoSize = true;
            lbl_error.Location = new Point(380, 145);
            lbl_error.Name = "lbl_error";
            lbl_error.Size = new Size(39, 20);
            lbl_error.TabIndex = 3;
            lbl_error.Text = "..........";
            // 
            // LoginPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_error);
            Controls.Add(bt_login);
            Controls.Add(tb_password);
            Controls.Add(tb_username);
            Name = "LoginPage";
            Text = "LoginPage";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_username;
        private TextBox tb_password;
        private Button bt_login;
        private Label lbl_error;
    }
}