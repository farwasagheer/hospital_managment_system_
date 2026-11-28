using Microsoft.VisualBasic.ApplicationServices;

namespace Hospital_Management_System_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


            string username = txtUserName.Text;
            string pass = txtPassword.Text;

            if (username == "Humayun" && pass == "Akmal")
            {
                //MessageBox.Show("Correct User Name & Password");

                timer1.Start();
                label5.Visible = true;
                progressBar1.Visible = true;

            }
            else
            {
                MessageBox.Show("Invalid User Name OR Password", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Increment(4);
            label5.Text = progressBar1.Value.ToString() + " %";
            if (progressBar1.Value == 100)
            {
                timer1.Stop();
                label5.Visible = false;
                progressBar1.Visible = false;

                this.Hide();
                Dashboard ds = new Dashboard();
                ds.Show();

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            label5.Visible = false;
            progressBar1.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
