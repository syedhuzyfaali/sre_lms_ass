using sre_lms_ass.ui;

namespace sre_lms_ass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void bt_login_teacher_Click(object sender, EventArgs e)
        {
            LoginPage newLoginPage = new LoginPage();
            newLoginPage.Show();

            this.Hide();
        }

    }
}
