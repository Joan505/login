using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Latihan1_jojo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("username yidak boleh kosong");
                return;
            }
            using (SqlConnection logincon = new SqlConnection("Data Source=mypcpro\\sqlexpress;Initial Catalog=db_loginApp_jojo;Integrated Security=True;TrustServerCertificate=True"))
            {
                logincon.Open();
                string query = "SELECT * FROM table_user WHERE Username =@Username AND Password =@Password";
                using (SqlCommand cmd = new SqlCommand(query, logincon))
                {
                    cmd.Parameters.AddWithValue("username", username);
                    cmd.Parameters.AddWithValue("password", password);

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        string namauser = reader["Username"].ToString();
                        Form2 f2 = new Form2(namauser);
                        f2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah");
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                }
            }
        }
    }

}