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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized; //Abrir maximizado
            guna2Panel2.BorderRadius = 20; // Deixa os cantos arredondados
        }
        // public Form5(string nomeLugar) : this()
        // {
        //   Lbl_Lugar.Text = "Você está avaliando: " + nomeLugar;
        // } //Buscar nome do lugar no form anterior a esse

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void Btn_Enviar_Click(object sender, EventArgs e)
        { }

        private void Btn_Enviar_Click_1(object sender, EventArgs e)
        {
            {
                {
                    // Captura o valor da avaliação (nota)
                    float notaAvaliada = guna2RatingStar1.Value;

                    // Verifica se a avaliação foi feita (nota do GunaRating)
                    if (notaAvaliada <= 0)
                    {
                        // Se a nota for 0 ou menor, interrompe e exibe mensagem
                        MessageBox.Show("Por favor, marque pelo menos uma estrela para registrar sua avaliação.",
                                        "Obrigatório para registrar sua avaliação!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Interrompe a execução da função
                    }
                    // Caso a avaliação tenha sido feita, verifica as opções de recurso
                    else if (!Chk_NenhumaOp.Checked &&
                             !(Chk_Elevador.Checked || Chk_AvisoSonoro.Checked || Chk_SistemaAlVisual.Checked ||
                               Chk_AmbTranquilo.Checked || Chk_BanheiroAdap.Checked || Chk_AudioDescr.Checked ||
                               Chk_AvSonoroApVisual.Checked || Chk_AutoReg.Checked || Chk_Rampa.Checked ||
                               Chk_Braille.Checked || Chk_SinVisualClara.Checked || Chk_LingSimples.Checked ||
                               Chk_EstacionamentoAdap.Checked || Chk_PisoTatil.Checked || Chk_AtendLibras.Checked ||
                               Chk_FonesAbaf.Checked || Chk_TecNavegação.Checked || Chk_AtendInclusivo.Checked))
                    {
                        // Se nenhuma opção de recurso foi marcada, exibe mensagem
                        MessageBox.Show("Por favor, marque pelo menos uma opção de recurso para registrar sua avaliação.",
                                        "Obrigatório para registrar sua avaliação!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Interrompe a execução da função
                    }
                    else
                    {
                        // Se tudo estiver ok, exibe mensagem de sucesso
                        MessageBox.Show("Obrigado pela sua avaliação! Sua opinião é essencial para melhorar a acessibilidade " +
                                        "e tornar a cidade mais inclusiva. Continue contribuindo!",
                                        "Sua avaliação foi registrada com sucesso!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //Limpa o formulário se a avaliação for efetuada
                        LimparFormulario();

                    }
                }
            }
        }

        private void Btn_Limpar_Click(object sender, EventArgs e)
        {
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            // Limpar as estrelas 

            guna2RatingStar1.Value = 0;

            // Limpar checkboxes
            Chk_Elevador.Checked = false;
            Chk_AvisoSonoro.Checked = false;
            Chk_SistemaAlVisual.Checked = false;
            Chk_AmbTranquilo.Checked = false;
            Chk_BanheiroAdap.Checked = false;
            Chk_AudioDescr.Checked = false;
            Chk_AvSonoroApVisual.Checked = false;
            Chk_AutoReg.Checked = false;
            Chk_Rampa.Checked = false;
            Chk_Braille.Checked = false;
            Chk_SinVisualClara.Checked = false;
            Chk_LingSimples.Checked = false;
            Chk_EstacionamentoAdap.Checked = false;
            Chk_PisoTatil.Checked = false;
            Chk_AtendLibras.Checked = false;
            Chk_FonesAbaf.Checked = false;
            Chk_TecNavegação.Checked = false;
            Chk_AtendInclusivo.Checked = false;

            // Resetar o TextBox de comentário
            Txt_Comentarios1.Clear();

            // Se "Nenhuma Opção" estiver marcada, desmarque-a também
            Chk_NenhumaOp.Checked = false;

            // Reabilitar as checkboxes se necessário (caso "Nenhuma Opção" não esteja marcada)
            Chk_Elevador.Enabled = true;
            Chk_AvisoSonoro.Enabled = true;
            Chk_SistemaAlVisual.Enabled = true;
            Chk_AmbTranquilo.Enabled = true;
            Chk_BanheiroAdap.Enabled = true;
            Chk_AudioDescr.Enabled = true;
            Chk_AvSonoroApVisual.Enabled = true;
            Chk_AutoReg.Enabled = true;
            Chk_Rampa.Enabled = true;
            Chk_Braille.Enabled = true;
            Chk_SinVisualClara.Enabled = true;
            Chk_LingSimples.Enabled = true;
            Chk_EstacionamentoAdap.Enabled = true;
            Chk_PisoTatil.Enabled = true;
            Chk_AtendLibras.Enabled = true;
            Chk_FonesAbaf.Enabled = true;
            Chk_TecNavegação.Enabled = true;
            Chk_AtendInclusivo.Enabled = true;
        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            // Fecha a avaliação e leva para o menu principal
            Frm_3 form = new Frm_3();
            form.Show();
            Hide();

            // Abre o formulário anterior (substituir por form de avaliações feitas?)
            // Form formOrigem = new NomeDoFormDeOrigem();
            // formOrigem.Show();
        }

        private void Chk_NenhumaOp_CheckedChanged(object sender, EventArgs e)
        {
            {
                // Se "Nenhuma Opção" for marcada
                if (Chk_NenhumaOp.Checked)
                {
                    // Desmarcar todas as outras checkboxes
                    Chk_Elevador.Checked = false;
                    Chk_AvisoSonoro.Checked = false;
                    Chk_SistemaAlVisual.Checked = false;
                    Chk_AmbTranquilo.Checked = false;
                    Chk_BanheiroAdap.Checked = false;
                    Chk_AudioDescr.Checked = false;
                    Chk_AvSonoroApVisual.Checked = false;
                    Chk_AutoReg.Checked = false;
                    Chk_Rampa.Checked = false;
                    Chk_Braille.Checked = false;
                    Chk_SinVisualClara.Checked = false;
                    Chk_LingSimples.Checked = false;
                    Chk_EstacionamentoAdap.Checked = false;
                    Chk_PisoTatil.Checked = false;
                    Chk_AtendLibras.Checked = false;
                    Chk_FonesAbaf.Checked = false;
                    Chk_TecNavegação.Checked = false;
                    Chk_AtendInclusivo.Checked = false;

                    // Desabilitar as outras checkboxes
                    Chk_Elevador.Enabled = false;
                    Chk_AvisoSonoro.Enabled = false;
                    Chk_SistemaAlVisual.Enabled = false;
                    Chk_AmbTranquilo.Enabled = false;
                    Chk_BanheiroAdap.Enabled = false;
                    Chk_AudioDescr.Enabled = false;
                    Chk_AvSonoroApVisual.Enabled = false;
                    Chk_AutoReg.Enabled = false;
                    Chk_Rampa.Enabled = false;
                    Chk_Braille.Enabled = false;
                    Chk_SinVisualClara.Enabled = false;
                    Chk_LingSimples.Enabled = false;
                    Chk_EstacionamentoAdap.Enabled = false;
                    Chk_PisoTatil.Enabled = false;
                    Chk_AtendLibras.Enabled = false;
                    Chk_FonesAbaf.Enabled = false;
                    Chk_TecNavegação.Enabled = false;
                    Chk_AtendInclusivo.Enabled = false;
                }
                else
                {
                    // Habilitar as outras checkboxes se "Nenhuma Opção" não estiver marcada
                    Chk_Elevador.Enabled = true;
                    Chk_AvisoSonoro.Enabled = true;
                    Chk_SistemaAlVisual.Enabled = true;
                    Chk_AmbTranquilo.Enabled = true;
                    Chk_BanheiroAdap.Enabled = true;
                    Chk_AudioDescr.Enabled = true;
                    Chk_AvSonoroApVisual.Enabled = true;
                    Chk_AutoReg.Enabled = true;
                    Chk_Rampa.Enabled = true;
                    Chk_Braille.Enabled = true;
                    Chk_SinVisualClara.Enabled = true;
                    Chk_LingSimples.Enabled = true;
                    Chk_EstacionamentoAdap.Enabled = true;
                    Chk_PisoTatil.Enabled = true;
                    Chk_AtendLibras.Enabled = true;
                    Chk_FonesAbaf.Enabled = true;
                    Chk_TecNavegação.Enabled = true;
                    Chk_AtendInclusivo.Enabled = true;
                }
            }
        }

        private void guna2RatingStar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Frm_3 form = new Frm_3();
            form.Show();
            Hide();
        }
    }
}
