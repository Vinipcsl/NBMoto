using OficinaMotos.Data;
using OficinaMotos.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace OficinaMotos.Repositories
{
    public class MotoRepository
    {
        public List<Moto> ListarPorCliente(int clienteId)
        {
            var lista = new List<Moto>();

            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"SELECT Id, ClienteId, Placa, Ano, Cor, Modelo
                  FROM Motos WHERE ClienteId = @ClienteId ORDER BY Placa", conexao))
            {
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                conexao.Open();

                using (var leitor = cmd.ExecuteReader())
                {
                    while (leitor.Read())
                        lista.Add(Mapear(leitor));
                }
            }
            return lista;
        }

        public int Inserir(Moto moto)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Motos (ClienteId, Placa, Ano, Cor, Modelo)
                  VALUES (@ClienteId, @Placa, @Ano, @Cor, @Modelo);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conexao))
            {
                PreencherParametros(cmd, moto);
                conexao.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Atualizar(Moto moto)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"UPDATE Motos
                  SET Placa = @Placa, Ano = @Ano, Cor = @Cor, Modelo = @Modelo
                  WHERE Id = @Id", conexao))
            {
                PreencherParametros(cmd, moto);
                cmd.Parameters.AddWithValue("@Id", moto.Id);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conexao = Conexao.Criar())
            using (var cmd = new SqlCommand("DELETE FROM Motos WHERE Id = @Id", conexao ))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Moto Mapear(SqlDataReader leitor)
        {
            return new Moto
            {
                Id = leitor.GetInt32(0),
                ClienteId = leitor.GetInt32(1),
                Placa = leitor.GetString(2),
                Ano = leitor.GetInt32(3),
                Cor = leitor.GetString(4),
                Modelo = leitor.GetString(5)
            };
        }

        private static void PreencherParametros(SqlCommand cmd, Moto moto)
        {
            cmd.Parameters.AddWithValue("@ClienteId", moto.ClienteId);
            cmd.Parameters.AddWithValue("@Placa", moto.Placa);
            cmd.Parameters.AddWithValue("@Ano", moto.Ano);
            cmd.Parameters.AddWithValue("@Cor", moto.Cor);
            cmd.Parameters.AddWithValue("@Modelo", moto.Modelo);
        }

    }
}
