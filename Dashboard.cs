using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;


namespace Hospital_Management_System_Project
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;

        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            labelindicator1.ForeColor = System.Drawing.Color.Red;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;
            panel1.Visible = true;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;

        }

        private void btnAddDiagnosis_Click(object sender, EventArgs e)
        {
            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Red;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;
            panel1.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            panel2.Visible = true;
        }

        private void btnFullHistory_Click(object sender, EventArgs e)
        {
            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Red;
            labelindicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = false;
            panel2.Visible = false;
            panel4.Visible = false;
            panel3.Visible = true;

            SqlConnection con = new SqlConnection();
            con.ConnectionString = "data source = W10-22H2-23\\SQLEXPRESS;database = hospitalmanage;integrated security = True;TrustServerCertificate=true";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "select * from AddPatient inner join PatientMore on AddPatient.pid = PatientMore.pid ";
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet DS = new DataSet();
            da.Fill(DS);
            dataGridView2.DataSource = DS.Tables[0];


        }

        private void btnHospital_Click(object sender, EventArgs e)
        {
            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Red;

            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = true;

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void BTNsAVE_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                string address = txtAddress.Text;
                Int64 contact = Convert.ToInt64(txtContact.Text);
                int age = Convert.ToInt32(txtAge.Text);  // Assuming age is in txtAge
                string gender = comboGender.Text;
                string blood = txtBlood.Text;
                string any = txtAny.Text;
                int pid = Convert.ToInt32(txtPid.Text);

                using (SqlConnection con = new SqlConnection("data source=W10-22H2-23\\SQLEXPRESS; database=hospitalmanage; integrated security=True; TrustServerCertificate=true"))
                {
                    con.Open();

                    string query = "INSERT INTO AddPatient VALUES (@Name, @Address, @Contact, @Age, @Gender, @Blood, @Any, @Pid)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Address", address);
                        cmd.Parameters.AddWithValue("@Contact", contact);
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@Blood", blood);
                        cmd.Parameters.AddWithValue("@Any", any);
                        cmd.Parameters.AddWithValue("@Pid", pid);

                        cmd.ExecuteNonQuery(); // Execute the INSERT query
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

            MessageBox.Show("Data Saved", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);


            txtName.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtAge.Clear();
            txtBlood.Clear();
            txtAny.Clear();
            txtPid.Clear();
            comboGender.ResetText();

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (textBox1.Text != "")
            {
                int pid = Convert.ToInt32(textBox1.Text);
                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source = W10-22H2-23\\SQLEXPRESS;database = hospitalmanage;integrated security = True;TrustServerCertificate=true";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "select * from AddPatient where pid= " + pid + "";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet DS = new DataSet();
                da.Fill(DS);
                dataGridView1.DataSource = DS.Tables[0];


            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int pid = Convert.ToInt32(textBox1.Text);
                String sympt = txtBxSymptoms.Text;
                String diag = txtBxDiagnosis.Text;
                String medicine = txtBxMedicines.Text;
                String ward = combobxward.Text;
                String wardType = comboBxWardType.Text;

                SqlConnection con = new SqlConnection();
                con.ConnectionString = "data source = W10-22H2-23\\SQLEXPRESS;database = hospitalmanage;integrated security = True;TrustServerCertificate=true";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandText = "insert into PatientMore values (" + pid + ",'" + sympt + "','" + diag + "','" + medicine + "','" + ward + "','" + wardType + "')";
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet DS = new DataSet();
                da.Fill(DS);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            MessageBox.Show("Data Saved", "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBox1.Clear();
            txtBxSymptoms.Clear();
            txtBxMedicines.Clear();
            txtBxDiagnosis.Clear();
            combobxward.ResetText();
            comboBxWardType.ResetText();
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            label22.Visible = true;
            pictureBox3.Visible = false;
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            label22.Visible = false;
            pictureBox3.Visible = true;
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 f = new Form1();
            f.Show();

        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void printSlipToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void yesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;


            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {

            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {

            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {

            labelindicator1.ForeColor = System.Drawing.Color.Black;
            labelindicator2.ForeColor = System.Drawing.Color.Black;
            labelindicator3.ForeColor = System.Drawing.Color.Black;
            labelindicator4.ForeColor = System.Drawing.Color.Black;

            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Hide();
            DrInfo drin = new DrInfo();
            drin.Show();
        }

        private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DrInfo drin2 = new DrInfo();
            drin2.Show();
        }
    }
}
