using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using OficinaMotos.Data;
using OficinaMotos.Models;

namespace OficinaMotos.Repositories
{
    public class ClienteRepository
    {
        public List<Cliente> ListarTodos()
        {
            var lista = new List<Cliente>();

            using (var conexao = Conexao.Criar())
                using (var cmd = new SqlCommand(
                    "SELECT Id, Nome, Telefone, Endereco FROM Clientes ORDER BY Nome", conexao))
            {
                conexao.Open();
                using (var leitor = cmd.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                       lista.Add(new Cliente
                       {
                           Id = (int)leitor["Id"],
                           Nome = (string)leitor["Nome"],
                           Telefone = (string)leitor["Telefone"],
                           Endereco = (string)leitor["Endereco"]
                       });
                    }
                }
            }
            return lista;
        }

        public int Inserir(Cliente cliente)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Clientes (Nome, Telefone, Endereco) VALUES (@Nome, @Telefone, @Endereco); SELECT CAST(SCOPE_IDENTITY() AS INT);", conexao))
            {
                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Endereco", cliente.Endereco);
                conexao.Open();

                return (int)cmd.ExecuteScalar();
            }
        }

        public void Atualizar(Cliente cliente)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"UPDATE Clientes SET Nome = @Nome, Telefone = @Telefone, Endereco = @Endereco WHERE Id = @Id", conexao))
            {

                cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
                cmd.Parameters.AddWithValue("@Telefone", cliente.Telefone);
                cmd.Parameters.AddWithValue("@Endereco", cliente.Endereco);
                cmd.Parameters.AddWithValue("@Id", cliente.Id);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"DELETE FROM Clientes WHERE Id = @Id", conexao))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
