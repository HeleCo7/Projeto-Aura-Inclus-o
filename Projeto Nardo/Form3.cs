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
    public partial class Frm_3 : Form
    {
        public Frm_3()
        {
            InitializeComponent();



            LstviwResultados.View = View.Details;

            // Limpa colunas antigas (se houver)
            LstviwResultados.Columns.Clear();

            // Adiciona colunas com larguras definidas
            LstviwResultados.Columns.Add("Nome", 250);        // Coluna para nome do local
            LstviwResultados.Columns.Add("Descrição", 250);   // Coluna para descrição do local
                                                              // Cria e adiciona um item com nome e link na descrição
            ListViewItem item = new ListViewItem("Restaurante X");
        }

       

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Frm_AddLocal form = new Frm_AddLocal();
            form.Show();
            Hide();
        }

        private void Frm_3_Load(object sender, EventArgs e)
        {
            CkbTipDef.Items.Add("Auditiva");
            CkbTipDef.Items.Add("Mobilidade Reduzida");
            CkbTipDef.Items.Add("Visual");
            CkbTipDef.Items.Add("Autismo");
            CkbTipDef.Items.Add("Física");


            CkbTipLoc.Items.Add("Lazer");
            CkbTipLoc.Items.Add("Alimentação");
            CkbTipLoc.Items.Add("Educação");
            CkbTipLoc.Items.Add("Saúde");
            CkbTipLoc.Items.Add("Outros");
        }

        private void CkbTipDef_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            bool temItemSelecionado1 = CkbTipDef.CheckedItems.Count > 0; // Para o primeiro CheckedListBox
            bool temItemSelecionado2 = CkbTipLoc.CheckedItems.Count > 0; // Para o segundo CheckedListBox

            // Se ambos tiverem ao menos um item marcado
            if (temItemSelecionado1 && temItemSelecionado2)
            {
                MessageBox.Show("Busca iniciada!");
                // Aqui você pode colocar a lógica de busca que desejar
            }
            else
            {
                MessageBox.Show("Por favor, selecione pelo menos um item de cada lista!");
            }

            // Criando a ImageList
            ImageList imageList = new ImageList();
            imageList.ImageSize = new Size(100, 100); // Defina o tamanho da imagem
            LstviwResultados.SmallImageList = imageList;

            // Limpar os itens do ListView antes de adicionar novos
            LstviwResultados.Items.Clear();

            // Percorrer as opções selecionadas em CkbTipDef (Deficiência)
            foreach (object selectedDef in CkbTipDef.CheckedItems)
            {
                string deficienciaSelecionada = selectedDef.ToString();
                // Percorrer as opções selecionadas em CkbTipLoc (Tipo de Local)

                foreach (object selectedLoc in CkbTipLoc.CheckedItems) // !!!!!!!!!!! Aqui é onde a variável selectedLoc está corretamente declarada
                {
                    string tipoLocalSelecionado = selectedLoc.ToString(); // Agora 'selectedLoc' está dentro do escopo correto



                    // Verificando as opções de deficiência selecionadas
                    if (deficienciaSelecionada == "Mobilidade Reduzida" && tipoLocalSelecionado == "Educação")
                    {
                        // Adicionar local que atende a deficiência
                        try
                        {
                            imageList.Images.Add(Properties.Resources.senacPenha);

                            // Atribui o ImageList ao ListView
                            LstviwResultados.SmallImageList = imageList;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao carregar a imagem: " + ex.Message);
                            return; // Retorna se houver erro na imagem
                        }

                        ListViewItem item = new ListViewItem("Senac Penha");
                        item.ImageIndex = 0; // Índice da imagem adicionada
                        item.SubItems.Add("Instituição de Ensino");
                        LstviwResultados.Items.Add(item);



                    }

                    // Verificando as opções de deficiência selecionadas
                    if (deficienciaSelecionada == "Auditiva" && tipoLocalSelecionado == "Alimentação")
                    {
                        // Adicionar local que atende a deficiência auditiva
                        try
                        {
                            imageList.Images.Add(Properties.Resources.restaurante);

                            // Atribui o ImageList ao ListView
                            LstviwResultados.SmallImageList = imageList;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao carregar a imagem: " + ex.Message);
                            return; // Retorna se houver erro na imagem
                        }

                        ListViewItem item = new ListViewItem("Restaurante X");
                        item.ImageIndex = 1; // Índice da imagem adicionada
                        item.SubItems.Add("Restaurante Self-Service");
                        LstviwResultados.Items.Add(item);




                    }


                }
            }
        }

        private void BtnSair_Click(object sender, EventArgs e)
        {
            Frm_1 form = new Frm_1();
            form.Show();
            Hide();
        }

        private void BtnSair_Click_1(object sender, EventArgs e)
        {
            Frm_1 form = new Frm_1();
            form.Show();
            Hide();
        }

        private void BtnAvaliacoes_Click(object sender, EventArgs e)
        {
            Form6 form = new Form6();
            form.Show();
            Hide();
        }

        private void BtnFAvaliacoes_Click(object sender, EventArgs e)
        {
            Form5 form = new Form5();
            form.Show();
            Hide();
        }

        private void BtnPerfil_Click(object sender, EventArgs e)
        {
            Form7 form = new Form7();
            form.Show();
            Hide();
        }
    }
}
