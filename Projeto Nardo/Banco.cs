using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Projeto_Nardo
{
    
    
        public class Banco
        {
            string db = "SERVER=localhost;USER=root;DATABASE=bd_addlocal2";
            public MySqlConnection conexao;
            public void Conectar()
            {
                try
                {
                    conexao = new MySqlConnection(db);
                    conexao.Open();
                }
                catch
                {
                    MessageBox.Show("erro ao tentar fazer conexao");
                }


            }

            public void Desconectar()
            {
                try
                {
                    conexao = new MySqlConnection(db);
                    conexao.Close();
                }
                catch
                {
                    MessageBox.Show("Erro ao tentar conectar");
                }


            }
        }



    }

