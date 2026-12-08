using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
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

        private Image CarregarLogo()
        {
            try
            {
                string nomeArquivo = ConfigurationManager.AppSettings["LogoOficina"] ?? "Sem título.png";
                string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nomeArquivo);

                return File.Exists(caminho) ? Image.FromFile(caminho) : null;
            }
            catch (Exception)
            {
                return null; // a logo é opcional: se der problema, a OS sai sem ela
            }
        }

        // O Windows chama este método para "pintar" a página.
        private void Desenhar(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float largura = e.MarginBounds.Width;

            string nomeOficina = ConfigurationManager.AppSettings["NomeOficina"] ?? "NB Oficina de Motos";
            string enderecoOficina = ConfigurationManager.AppSettings["EnderecoOficina"] ?? "";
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
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;

                float topoCabecalho = y;
                float alturaLogo = 0;
                float larguraLogo = 0;

                Image logo = CarregarLogo();
                if (logo != null)
                {
                    using (logo)
                    {
                        float maxLargura = 300;   // aumente estes dois valores para uma logo maior
                        float maxAltura = 140;

                        float escala = Math.Min(maxLargura / logo.Width, maxAltura / logo.Height);
                        larguraLogo = logo.Width * escala;
                        alturaLogo = logo.Height * escala;

                        g.DrawImage(logo, x, topoCabecalho, larguraLogo, alturaLogo);
                    }
                }

                // O texto começa à direita da logo (ou na margem, se não houver logo).
                float xTexto = larguraLogo > 0 ? x + larguraLogo + 15 : x;
                float larguraTexto = x + largura - xTexto;

                // Escreve uma linha do cabeçalho, quebrando o texto se for comprido.
                void EscreverCabecalho(string texto, Font fonte)
                {
                    SizeF tamanho = g.MeasureString(texto, fonte, (int)larguraTexto);
                    g.DrawString(texto, fonte, Brushes.Black,
                        new RectangleF(xTexto, y, larguraTexto, tamanho.Height));
                    y += tamanho.Height + 2;
                }

                EscreverCabecalho(nomeOficina, fTitulo);
                EscreverCabecalho("Telefone: " + telefoneOficina, fTexto);

                if (!string.IsNullOrWhiteSpace(enderecoOficina))
                {
                    EscreverCabecalho("Endereço: " + enderecoOficina, fTexto);
                }

                y += 8;

                // Garante que o título da OS comece abaixo da logo, se ela for mais alta que o texto.
                y = Math.Max(y, topoCabecalho + alturaLogo + 8);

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

                // ---- Serviços realizados ----
                Secao("SERVIÇOS REALIZADOS / OBSERVAÇÕES");
                float alturaServicos = 150;
                g.DrawRectangle(caneta, x, y, largura, alturaServicos);

                if (!string.IsNullOrWhiteSpace(_os.ServicosRealizados))
                {
                    g.DrawString(_os.ServicosRealizados, fTexto, Brushes.Black,
                        new RectangleF(x + 4, y + 4, largura - 8, alturaServicos - 8));
                }
                else
                {
                    using (var pauta = new Pen(Color.Gray, 0.5f))
                    {
                        for (float linhaY = y + 25; linhaY < y + alturaServicos; linhaY += 25)
                        {
                            g.DrawLine(pauta, x + 4, linhaY, x + largura - 4, linhaY);
                        }
                    }
                }
                y += alturaServicos + 10;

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