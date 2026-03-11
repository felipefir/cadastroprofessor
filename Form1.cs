using cadastroProfessor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace cadastroProfessor

{
    public partial class frmPrincipal : Form
    {
        Conexao conexao = new Conexao();
        string sql;
        MySqlCommand comando;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnCadastra_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtDataNascimanto.Text == "" || txtTelefone.Text == "")
            {
                MessageBox.Show("preencha todos os campos para cadastra o professor");
            }
            else
            {
                try
                {
                    conexao.abrirConexao();
                    sql = "INSERT INTO professor (nome, dataNascimento, telefone) VALUES (@nome, @dataNascimento, @telefone)";
                    comando = new MySqlCommand(sql, conexao.conexao);
                    comando.Parameters.AddWithValue("@nome", txtNome.Text);
                    comando.Parameters.AddWithValue("@dataNascimento", txtDataNascimanto.Text);
                    comando.Parameters.AddWithValue("@telefone", txtTelefone.Text);

                    comando.ExecuteNonQuery();

                    MessageBox.Show("Professor cadastro com sucesso!");
                    limparCampos();
                    txtNome.Focus();
                }

                catch (Exception ex)
                {
                    MessageBox.Show("erro." + ex.Message);
                }
                finally
                {
                    conexao.fecharConexao();
                }
            }
        }
        
        public void limparCampos()
        {
            txtNome.Clear();
            txtDataNascimanto.Clear();
            txtTelefone.Clear();
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}