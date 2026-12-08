using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OficinaMotos.Data
{
    public static class TratadorErros
    {
        // Erros que vêm do SQL Server (têm um número que identifica a causa).
        public static void Exibir(SqlException ex)
        {
            string mensagem;

            switch (ex.Number)
            {
                case 26:
                case 53:
                case -1:
                    mensagem = "Não foi possível conectar ao banco de dados.\n" +
                               "Verifique se o SQL Server está ligado.";
                    break;
                case 4060:
                    mensagem = "O banco de dados OficinaMotos não foi encontrado.";
                    break;
                case 18456:
                    mensagem = "Falha de login no SQL Server.";
                    break;
                case 2627:
                    mensagem = "Já existe um cadastro com este dado (por exemplo, a mesma placa).";
                    break;
                case 547:
                    mensagem = "Este registro está ligado a outros dados e não pode ser removido.";
                    break;
                case 207:
                    mensagem = "Uma coluna usada pelo programa não existe no banco.\n" +
                               "Verifique se o banco está atualizado.\n\n" +
                               "Detalhe técnico: " + ex.Message;
                    break;
                case 208:
                    mensagem = "Uma tabela usada pelo programa não existe no banco.\n\n" +
                               "Detalhe técnico: " + ex.Message;
                    break;
                case 102:
                case 156:
                    mensagem = "Há um erro de escrita em um comando SQL do programa.\n\n" +
                               "Detalhe técnico: " + ex.Message;
                    break;
                default:
                    mensagem = "Erro ao acessar o banco de dados:\n" + ex.Message;
                    break;
            }

            // Mostra o número do erro em todas as mensagens, para facilitar achar a causa.
            mensagem += "\n\n(Código do erro SQL: " + ex.Number + ")";

            MessageBox.Show(mensagem, "Erro no banco de dados",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Qualquer outro erro que não seja do SQL Server.
        public static void Exibir(Exception ex)
        {
            MessageBox.Show(
                "Ocorreu um erro inesperado:\n" + ex.Message +
                "\n\n(Tipo do erro: " + ex.GetType().Name + ")",
                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}