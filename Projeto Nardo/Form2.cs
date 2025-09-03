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
    public partial class Frm_2 : Form
    {
        public Frm_2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {



            MessageBox.Show("Cadastro eftuado com sucesso", " Concluido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Frm_1 form = new Frm_1();
            form.Show();
            Hide();

           


        }

        private void guna2ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Frm_1 form = new Frm_1();
            form.Show();
            Hide();
        }
    }
}
