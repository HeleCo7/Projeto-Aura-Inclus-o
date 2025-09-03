using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Nardo
{
    public partial class Frm_1 : Form
    {
        public Frm_1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Frm_3 form = new Frm_3();
            form.Show();
            Hide();

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Frm_2 form = new Frm_2();
            form.Show();
            Hide();
        }

        private void Chk_most_CheckedChanged(object sender, EventArgs e)
        {
            Txt_Senha.PasswordChar = Chk_most.Checked ? '\0' : '*';
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
