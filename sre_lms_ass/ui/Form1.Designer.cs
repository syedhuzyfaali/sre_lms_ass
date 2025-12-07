namespace sre_lms_ass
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
            bt_login_student = new Button();
            bt_login_teacher = new Button();
            bt_login_admin = new Button();
            SuspendLayout();
            // 
            // bt_login_student
            // 
            bt_login_student.Enabled = false;
            bt_login_student.Location = new Point(297, 205);
            bt_login_student.Name = "bt_login_student";
            bt_login_student.Size = new Size(162, 53);
            bt_login_student.TabIndex = 0;
            bt_login_student.Text = "Login As Student";
            bt_login_student.UseVisualStyleBackColor = true;
            // 
            // bt_login_teacher
            // 
            bt_login_teacher.Location = new Point(297, 264);
            bt_login_teacher.Name = "bt_login_teacher";
            bt_login_teacher.Size = new Size(162, 53);
            bt_login_teacher.TabIndex = 1;
            bt_login_teacher.Text = "Login As Teacher";
            bt_login_teacher.UseVisualStyleBackColor = true;
            bt_login_teacher.Click += bt_login_teacher_Click;
            // 
            // bt_login_admin
            // 
            bt_login_admin.Enabled = false;
            bt_login_admin.Location = new Point(297, 323);
            bt_login_admin.Name = "bt_login_admin";
            bt_login_admin.Size = new Size(162, 53);
            bt_login_admin.TabIndex = 2;
            bt_login_admin.Text = "Login As Admin";
            bt_login_admin.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bt_login_admin);
            Controls.Add(bt_login_teacher);
            Controls.Add(bt_login_student);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
        }

        #endregion

        private Button bt_login_student;
        private Button bt_login_teacher;
        private Button bt_login_admin;
    }
}
