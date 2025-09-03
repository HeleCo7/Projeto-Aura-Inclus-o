using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MySql.Data.MySqlClient;
namespace Projeto_Nardo
{
    public partial class Frm_AddLocal : Form

    {
        public void Cadastrar()
        {
            try
            {
                Banco banco = new Banco();
                banco.Conectar();
                String sql = "INSERT INTO tb_endereco (ID_Local ,Rua, Bairro, Cidade, Estado, CEP, SiteeInstagram, Descrição, Categoria, Foto) VALUES (DEFAULT,@Rua, @Bairro, @Cidade, @Estado, @CEP, @SiteeInstagram, @Descrição, @Categoria, @Foto)";
                MySqlCommand cmd = new MySqlCommand(sql, banco.conexao);
                cmd.Parameters.AddWithValue("@Rua", Variaveis.rua);
                cmd.Parameters.AddWithValue("@Bairro", Variaveis.bairro);
                cmd.Parameters.AddWithValue("@Estado", Variaveis.estado);
                cmd.Parameters.AddWithValue("@Cidade", Variaveis.cidade);
                cmd.Parameters.AddWithValue("@SiteeInstagram", Variaveis.site);
                cmd.Parameters.AddWithValue("@Descrição", Variaveis.descricao);
                cmd.Parameters.AddWithValue("@CEP", Variaveis.CEP);
                cmd.Parameters.AddWithValue("@Categoria", Variaveis.categoria);
                cmd.Parameters.AddWithValue("@Foto", Variaveis.foto);
                cmd.ExecuteNonQuery();
                banco.Desconectar();
                MessageBox.Show("Cadastro Feito Com Sucesso!!!");
                Txt_Rua.Clear();
                Txt_Bairro.Clear();
                Txt_Descricao.Clear();
                Txt_Estado.Clear();
                Txt_CEP.Clear();
                Txt_Cidade.Clear();
                Txt_Site.Clear();


            }
            catch
            {

                MessageBox.Show("Erro ao Cadastrar!!!");
            }


        }

        public Frm_AddLocal()
        {
            InitializeComponent();
        }

        private void Frm_AddLocal_Load(object sender, EventArgs e)
        {


            // Borda laranja
            Pic_Image.Paint += (s, ePaint) => // Desenha uma borda personalizada ao redor do controle Pic_Image
            {
                ControlPaint.DrawBorder(ePaint.Graphics, // Superfície gráfica onde será desenhada a borda
                    Pic_Image.ClientRectangle,  // Retângulo que define os limites do controle
                    Color.Gold, 3, ButtonBorderStyle.Solid, // Borda superior: cor, espessura, estilo
                    Color.Gold, 3, ButtonBorderStyle.Solid, // Borda esquerda
                    Color.Gold, 3, ButtonBorderStyle.Solid, // Borda inferior
                    Color.Gold, 3, ButtonBorderStyle.Solid); // Borda direita
            };


        }

        // Ao clicar no botão adicionar se os campos estiverem vazio aparcer aviso.
        private void Btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Txt_Bairro.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Rua.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Estado.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_CEP.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Cidade.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Site.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Descricao.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Cbb_Categoria.Text) || // verifica se a string é nula ou vazia 
        string.IsNullOrEmpty(Txt_Site.Text) || // verifica se a string é nula ou vazia 
        Pic_Image.Image == null) // verifica se a string é nula ou vazia 
            {
                MessageBox.Show("Por favor, preencha todos os campos obrigatórios.", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Agradecemos sua colaboração, Nossa equipe irá analisar o local com carinho", "INFORMAÇÃO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            Variaveis.rua = Txt_Rua.Text;
            Variaveis.bairro = Txt_Bairro.Text;
            Variaveis.cidade = Txt_Cidade.Text;
            Variaveis.estado = Txt_Estado.Text;
            Variaveis.CEP = Txt_CEP.Text;
            Variaveis.site = Txt_Site.Text;
            Variaveis.descricao = Txt_Descricao.Text;
            Variaveis.categoria = Cbb_Categoria.Text;
            Variaveis.foto = Pic_Image.Text;
            if (Txt_Rua.Text != "" && Txt_Bairro.Text != "" && Txt_Cidade.Text != "" && Txt_Estado.Text != "" && Txt_CEP.Text != "" && Txt_Site.Text != "" && Txt_Descricao.Text != "" && Cbb_Categoria.SelectedItem != null && Pic_Image.Image != null)
            {
                Cadastrar();

            }
            else
            {
                MessageBox.Show("Erro ao tentar fazer o Cadastro");
            }
        }
        // Progamando para o usuário colocar a foto
        private void Pic_Image_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog(); // cria uma nova janela de seleção de arquivos 
            dialog.Filter = "Imagens| *.jpg;*.jpeg;*.png;*.bmp"; // define o tipo de imagem que ele pode por 
            dialog.Title = "Selecione uma imagem"; // Titulo da janela de seleção do arquivo

            if (dialog.ShowDialog() == DialogResult.OK) // verifica se o usuario escolheu um arquivo e clicou em "OK"
            {
                Pic_Image.Image = Image.FromFile(dialog.FileName); // carrega a imagem escolhida
                Pic_Image.SizeMode = PictureBoxSizeMode.StretchImage; // define o modo de exibir a imagem escolhida para preencher a tela
            }

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Frm_3 form = new Frm_3();
            form.Show();
            Hide();
        }

        private void Frm_AddLocal_Load_1(object sender, EventArgs e)
        {

        }

        private void Pic_Image_Click_1(object sender, EventArgs e)
        {

        }

        private void Btn_Add_Click_1(object sender, EventArgs e)
        {

        }
    }
}
