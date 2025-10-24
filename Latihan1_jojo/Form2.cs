using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Latihan1_jojo
{
    public partial class Form2 : Form
    {
        private string _namaUser;
        public Form2(string namaUser)
        {
            InitializeComponent();
            _namaUser = namaUser;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label1.Text = "Selamat Anda Mendapatkan " + _namaUser;
        }
    }
}
