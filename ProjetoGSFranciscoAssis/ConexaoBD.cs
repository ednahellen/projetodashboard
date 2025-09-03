using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace SistemaArrecadacaoAlimentos
{
    public class ConexaoBD
    {
        private static string connectionString = "Server=localhost;Database=dbgpfrancisco;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestarConexao()
        {
            try
            {
                using (var conexao = GetConnection())
                {
                    conexao.Open();
                    return true;
                }

            }
            catch (Exception ex) 
            {
                MessageBox.Show("Erro na conexão: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;

            }

        }

    }
}
