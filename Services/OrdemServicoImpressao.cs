using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using OficinaMotos.Models;

namespace OficinaMotos.Services
{
    public class OrdemServicoImpressao
    {
        private readonly OrdemServico _os;

        public OrdemServicoImpressao(OrdemServico os)
        {
            _os = os;
        }

        // Abre a prévia. De lá o usuário imprime ou salva em PDF.
        public void MostrarPrevia()
        {
            using (var doc = new PrintDocument())
            using (var previa = new PrintPreviewDialog())
            {
                doc.DocumentName = "OS " + _os.Numero.ToString("D6");
                doc.PrintPage += Desenhar;

                previa.Document = doc;
                previa.WindowState = FormWindowState.Maximized;
                previa.ShowDialog();
            }
        }

        // O Windows chama este método para "pintar" a página.
        private void Desenhar(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float largura = e.MarginBounds.Width;

            string nomeOficina = ConfigurationManager.AppSettings["NomeOficina"] ?? "Oficina de Motos";
            string telefoneOficina = ConfigurationManager.AppSettings["TelefoneOficina"] ?? "";

            using (var fTitulo = new Font("Arial", 18, FontStyle.Bold))
            using (var fSecao = new Font("Arial", 11, FontStyle.Bold))
            using (var fTexto = new Font("Arial", 10))
            using (var caneta = new Pen(Color.Black, 1))
            {
                // Título de seção com uma linha embaixo
                void Secao(string texto)
                {
                    y += 12;
                    g.DrawString(texto, fSecao, Brushes.Black, x, y);
                    y += fSecao.GetHeight(g) + 2;
                    g.DrawLine(caneta, x, y, x + largura, y);
                    y += 6;
                }

                // Uma linha "Rótulo: valor"
                void Campo(string rotulo, string valor)
                {
                    g.DrawString(rotulo + " " + valor, fTexto, Brushes.Black, x, y);
                    y += fTexto.GetHeight(g) + 4;
                }

                // ---- Cabeçalho ----
                g.DrawString(nomeOficina, fTitulo, Brushes.Black, x, y);
                y += fTitulo.GetHeight(g) + 2;
                g.DrawString("Telefone: " + telefoneOficina, fTexto, Brushes.Black, x, y);
                y += fTexto.GetHeight(g) + 10;

                g.DrawString("ORDEM DE SERVIÇO Nº " + _os.Numero.ToString("D6"),
                    fSecao, Brushes.Black, x, y);
                y += fSecao.GetHeight(g) + 4;
                Campo("Entrada:", _os.DataEntrada.ToString("dd/MM/yyyy HH:mm"));

                // ---- Cliente ----
                Secao("CLIENTE");
                Campo("Nome:", _os.ClienteNome);
                Campo("Telefone:", _os.ClienteTelefone);
                Campo("Endereço:", _os.ClienteEndereco);

                // ---- Moto ----
                Secao("MOTOCICLETA");
                Campo("Placa:", _os.MotoPlaca);
                Campo("Ano:", _os.MotoAno.ToString());
                Campo("Cor:", _os.MotoCor);

                // ---- Defeito relatado (quadro com quebra de linha automática) ----
                Secao("DEFEITO RELATADO");
                g.DrawRectangle(caneta, x, y, largura, 90);
                g.DrawString(_os.Defeito, fTexto, Brushes.Black,
                    new RectangleF(x + 4, y + 4, largura - 8, 82));
                y += 100;

                // ---- Serviços realizados (em branco, para preencher à mão) ----
                Secao("SERVIÇOS REALIZADOS / OBSERVAÇÕES");
                g.DrawRectangle(caneta, x, y, largura, 150);
                y += 160;

                // ---- Situação ----
                string saida = _os.DataSaida.HasValue
                    ? _os.DataSaida.Value.ToString("dd/MM/yyyy HH:mm")
                    : "em andamento";
                Campo("Saída:", saida);

                // ---- Assinaturas ----
                y += 50;
                float meio = largura / 2;
                g.DrawLine(caneta, x, y, x + meio - 20, y);
                g.DrawLine(caneta, x + meio + 20, y, x + largura, y);
                y += 4;
                g.DrawString("Assinatura do cliente", fTexto, Brushes.Black, x, y);
                g.DrawString("Assinatura da oficina", fTexto, Brushes.Black, x + meio + 20, y);
            }

            e.HasMorePages = false; // a OS cabe em uma página
        }
    }
}