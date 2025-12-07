using Microsoft.Data.SqlClient;
using sre_lms_ass.businesslogic.Services;
using sre_lms_ass.dataaccess;
using sre_lms_ass.utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sre_lms_ass.ui
{
    public partial class LoginPage : Form
    {
        private string username {  get; set; }
        private string password { get; set; }

        private TeacherAuthenticationService _authService;
        private TeacherDataAccessLayer _teacherDal;
        public LoginPage()
        {
            InitializeComponent();
            DatabaseConnection dbConn = new DatabaseConnection();
            _teacherDal = new TeacherDataAccessLayer(dbConn);
            _authService = new TeacherAuthenticationService(_teacherDal);
        }

        private void bt_login_Click(object sender, EventArgs e)
        {
            this.username = tb_username.Text;
            this.password = tb_password.Text;

            if (string.IsNullOrEmpty(username))
            {
                // Implement Error Handling
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                // Implement Error Handling
                return;
            }

            bt_login.Enabled = false;
            bt_login.Text = "Authenticating...";

            var (success, teacher, errorMessage) = _authService.Authenticate(username, password);

            if (success)
            {
                // Store teacher info in session
                SessionManager.TeacherId = teacher.TeacherId;
                SessionManager.TeacherName = teacher.FullName;

                // Open next form
                TeacherCourseOptions nextForm = new TeacherCourseOptions();
                this.Hide();
                nextForm.ShowDialog();
                this.Close();
            }
            else
            {
                // Show error
                lbl_error.Text = errorMessage;
                lbl_error.ForeColor = Color.Red;
                tb_password.Clear();
                tb_password.Focus();
                bt_login.Enabled = true;
            }
        }



    }
    }

