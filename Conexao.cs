using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cadastroProfessor
{
    public class Conexao
    {
        //4 informaçoes para a conexao
        //servido,banco,usuario,senha
        string server = "localhost";
        string database = "cadastroprofessor";
        string user = "root";
        string password = ""; // padrao do xampp e sem senha
        public MySqlConnection conexao;

        public void abrirConexao()
        {
            //string de conexao
            string caminhoConexao = $"server={server};database={database};user={user};password={password}";
            conexao = new MySqlConnection(caminhoConexao);

            try
            {
                conexao.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao abrir a conexao: " + ex.Message);
            }
        }
        public void fecharConexao()
        {
            //string de conexao
            string caminhoConexao = $"server={server};database={database};user={user};password={password}";
            conexao = new MySqlConnection(caminhoConexao);
            try
            {
                conexao.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("erro ao fechar a conexao: " + ex.Message);
            }
        }
    }
        }






    



