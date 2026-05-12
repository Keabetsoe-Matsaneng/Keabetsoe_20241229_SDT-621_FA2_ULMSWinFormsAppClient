using ULMSWinFormsApp.Forms;

namespace ULMSWinFormsApp
{
    public partial class FrmLogin : Form
    {

        private int failedAttempts = 0;
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                return;
            }

            // Correct validation logic (for testing scenario)
            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("Login Successful!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                FrmDashboard dashboard = new FrmDashboard();
                dashboard.Show();
                this.Hide();
            }
            else
            {
                failedAttempts++;

                MessageBox.Show("Invalid Login Credentials",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            }
        }

        //btnclear
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

    }
}
