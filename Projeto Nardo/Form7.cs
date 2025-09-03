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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            CBX_ACOMPANHANTE.Items.Add("Sim");
            CBX_ACOMPANHANTE.Items.Add("Não");

            CBX_DEFICIENCIA.Items.Add("Visual");
            CBX_DEFICIENCIA.Items.Add("Auditiva");
            CBX_DEFICIENCIA.Items.Add("deficiência Fisíca");
            CBX_DEFICIENCIA.Items.Add("Fisíca/Mobilidade Reduzida");
            CBX_DEFICIENCIA.Items.Add("Autismo");
        }

        private void Pic_Image_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog(); // cria uma nova janela de seleção de arquivos 
            dialog.Filter = "Imagens| .jpg;.jpeg;.png;.bmp"; // define o tipo de imagem que ele pode por 
            dialog.Title = "Selecione uma imagem"; // Titulo da janela de seleção do arquivo

            if (dialog.ShowDialog() == DialogResult.OK) // verifica se o usuario escolheu um arquivo e clicou em "OK"
            {
                Pic_Image.Image = Image.FromFile(dialog.FileName); // carrega a imagem escolhida
                Pic_Image.SizeMode = PictureBoxSizeMode.StretchImage; // define o modo de exibir a imagem escolhida para preencher a tela
            }
        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            Frm_3 form = new Frm_3();
            form.Show();
            Hide();
        }

        private void Btn_Salvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_Email.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(Txt_Nascimento.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(Txt_Nome.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(Txt_Senha.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(Mask_CPF.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(Mask_Tel.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(CBX_ACOMPANHANTE.Text) || // verifica se a string é nula ou vazia 
         string.IsNullOrEmpty(CBX_DEFICIENCIA.Text))  // verifica se a string é nula ou vazia 
        
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Dados salvos com sucesso", "INFORMAÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
