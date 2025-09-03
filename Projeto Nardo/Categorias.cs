using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace pifront
{
    public class Local
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public Image Imagem { get; set; }
        public List<string> Deficiencias { get; set; }  // Lista de deficiências que o local atende
        public List<string> TiposDeLocal { get; set; }  // Lista de tipos de local (ex: alimentação, saúde, etc.)

        public Local(string nome, string descricao, Image imagem, List<string> deficiencias, List<string> tiposDeLocal)
        {
            Nome = nome;
            Descricao = descricao;
            Imagem = imagem;
            Deficiencias = deficiencias;
            TiposDeLocal = tiposDeLocal;
        }
    }

}
