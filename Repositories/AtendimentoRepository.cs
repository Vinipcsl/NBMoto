using OficinaMotos.Data;
using OficinaMotos.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficinaMotos.Repositories
{
    public class AtendimentoRepository
    {
        public List<Atendimento> ListarPorMoto(int motoId)
        {
            var lista = new List<Atendimento>();

            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"SELECT Id, MotoId, Defeito, DataEntrada, DataSaida, ServicosRealizados
          FROM Atendimentos WHERE MotoId = @MotoId
          ORDER BY DataEntrada DESC", conn))
            {
                cmd.Parameters.AddWithValue("@MotoId", motoId);
                conn.Open();

                using (var leitor = cmd.ExecuteReader())
                {
                    while (leitor.Read())
                    {
                        lista.Add(new Atendimento
                        {
                            Id = leitor.GetInt32(0),
                            MotoId = leitor.GetInt32(1),
                            Defeito = leitor.GetString(2),
                            DataEntrada = leitor.GetDateTime(3),
                            DataSaida = leitor.IsDBNull(4) ? (DateTime?)null : leitor.GetDateTime(4),
                            ServicosRealizados = leitor.IsDBNull(5) ? "" : leitor.GetString(5)
                        });
                    }
                }
            }
            return lista;
        }

        public int Inserir(Atendimento atendimento)
        {
            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"INSERT INTO Atendimentos (MotoId, Defeito, DataEntrada)
                  VALUES (@MotoId, @Defeito, @DataEntrada);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);", conn))
            {
                cmd.Parameters.AddWithValue("@MotoId", atendimento.MotoId);
                cmd.Parameters.AddWithValue("@Defeito", atendimento.Defeito);
                cmd.Parameters.AddWithValue("@DataEntrada", atendimento.DataEntrada);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Atualizar(Atendimento atendimento)
        {
            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"UPDATE Atendimentos
                  SET Defeito = @Defeito, DataEntrada = @DataEntrada, DataSaida = @DataSaida
                  WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Defeito", atendimento.Defeito);
                cmd.Parameters.AddWithValue("@DataEntrada", atendimento.DataEntrada);
                cmd.Parameters.AddWithValue("@DataSaida", (object)atendimento.DataSaida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", atendimento.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool Concluir(int id, string servicos)
        {
            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                    @"UPDATE Atendimentos
              SET DataSaida = GETDATE(),
                  ServicosRealizados = @Servicos
              WHERE Id = @Id AND DataSaida IS NULL", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Servicos",
                    string.IsNullOrWhiteSpace(servicos) ? (object)DBNull.Value : servicos.Trim());

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public OrdemServico ObterOrdemServico(int atendimentoId)
        {
            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                @"SELECT a.Id, a.Defeito, a.DataEntrada, a.DataSaida,
                     m.Placa, m.Ano, m.Cor,
                     c.Nome, c.Telefone, c.Endereco,
                     a.ServicosRealizados
              FROM Atendimentos a
              INNER JOIN Motos m    ON m.Id = a.MotoId
              INNER JOIN Clientes c ON c.Id = m.ClienteId
              WHERE a.Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", atendimentoId);
                conn.Open();

                using (var leitor = cmd.ExecuteReader())
                {
                    if (!leitor.Read()) return null;

                    return new OrdemServico
                    {
                        Numero = leitor.GetInt32(0),
                        Defeito = leitor.GetString(1),
                        DataEntrada = leitor.GetDateTime(2),
                        DataSaida = leitor.IsDBNull(3) ? (DateTime?)null : leitor.GetDateTime(3),
                        MotoPlaca = leitor.GetString(4),
                        MotoAno = leitor.GetInt32(5),
                        MotoCor = leitor.GetString(6),
                        ClienteNome = leitor.GetString(7),
                        ClienteTelefone = leitor.GetString(8),
                        ClienteEndereco = leitor.IsDBNull(9) ? "" : leitor.GetString(9),
                        ServicosRealizados = leitor.IsDBNull(10) ? "" : leitor.GetString(10)
                    };
                }
            }
        }

        public void SalvarServicos(int id, string texto)
        {
            using (var conn = Conexao.Criar())
            using (var cmd = new SqlCommand(
                "UPDATE Atendimentos SET ServicosRealizados = @Texto WHERE Id = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Texto",
                    string.IsNullOrWhiteSpace(texto) ? (object)DBNull.Value : texto.Trim());

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
