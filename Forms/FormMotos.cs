using OficinaMotos.Data;
using OficinaMotos.Models;
using OficinaMotos.Repositories;
using OficinaMotos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OficinaMotos.Forms
{
    public partial class FormMotos : Form
    {

        private readonly MotoRepository _motoRepository = new MotoRepository();
        private readonly AtendimentoRepository _atendimentoRepository = new AtendimentoRepository();
        private readonly Cliente _cliente;
        private Moto _motoAtual;


        public FormMotos(Cliente cliente)
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            _cliente = cliente;
        }
        private void FormMotos_Load(object sender, EventArgs e)
        {
            lblCliente.Text = "Cliente: " + _cliente.Nome;
            numAno.Minimum = 1980;
            numAno.Maximum = DateTime.Now.Year + 1;
            
            CarregarMotos();
            LimparCamposMoto();
        }

        private void CarregarMotos()
        {
            try
            {
                dgvMotos.DataSource = _motoRepository.ListarPorCliente(_cliente.Id);

                dgvMotos.Columns["Id"].Visible = false;
                dgvMotos.Columns["ClienteId"].Visible = false;
                dgvMotos.Columns["Placa"].Width = 90;
                dgvMotos.Columns["Ano"].Width = 60;
                dgvMotos.Columns["Modelo"].Width = 100;
                dgvMotos.Columns["Cor"].Width = 100;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar motos: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
    
        }

        private void LimparCamposMoto()
        {
            _motoAtual = null;
            txtPlaca.Clear();
            txtCor.Clear();
            numAno.Value = DateTime.Now.Year;
            txtModelo.Clear();
            dgvMotos.ClearSelection();

            CarregarAtendimentos();
            txtPlaca.Focus();
        }



        private void dgvMotos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMotos.CurrentRow == null || !dgvMotos.CurrentRow.Selected ) return;

            var moto = dgvMotos.CurrentRow.DataBoundItem as Moto;
            if (moto == null) return;

            _motoAtual = moto;
            txtPlaca.Text = moto.Placa;
            txtCor.Text = moto.Cor;
            txtModelo.Text = moto.Modelo;
            numAno.Value = Math.Max(numAno.Minimum, Math.Min(numAno.Maximum, moto.Ano));

            CarregarAtendimentos();

        }
        

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCamposMoto();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper().Replace("-", "");

            if (!Regex.IsMatch(placa, @"^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$"))
            {
                MessageBox.Show("Placa inválida. O formato correto é ABC1234 ou ABC1D23.", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPlaca.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCor.Text))
            {
                MessageBox.Show("A cor da moto não pode ser vazia.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCor.Focus();
                return;
            }

            try
            {
                if (_motoAtual == null)
                {
                    _motoRepository.Inserir(new Moto
                    {
                        ClienteId = _cliente.Id,
                        Placa = placa,
                        Ano = (int)numAno.Value,
                        Cor = txtCor.Text.Trim(),
                        Modelo = txtModelo.Text.Trim()
                    });
                }
                else
                {
                    _motoAtual.Placa = placa;
                    _motoAtual.Ano = (int)numAno.Value;
                    _motoAtual.Cor = txtCor.Text.Trim();
                    _motoAtual.Modelo = txtModelo.Text.Trim();
                    _motoRepository.Atualizar(_motoAtual);
                }
                CarregarMotos();
                LimparCamposMoto();

            }
            catch (Exception ex)
            {
                TratadorErros.Exibir(ex);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (_motoAtual == null)
            {
                MessageBox.Show("Selecione uma moto para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resposta = MessageBox.Show($"Tem certeza que deseja excluir a moto com placa {_motoAtual.Placa}?",
                "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta == DialogResult.No) return;

            try
                {
                _motoRepository.Excluir(_motoAtual.Id);
                CarregarMotos();
                LimparCamposMoto();

            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Esta moto possui atendimentos registrados e por isso não pode ser excluída.\n\n" +
                        "O histórico de ordens de serviço é mantido para consulta.",
                        "Não foi possível excluir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    TratadorErros.Exibir(ex);
                }
            }
            catch (Exception ex)
            {
                TratadorErros.Exibir(ex);
            }
        }


        private void CarregarAtendimentos()
        {
            bool temMotoSelecionada = _motoAtual != null;
            txtDefeito.Enabled = temMotoSelecionada;
            btnRegistrarDefeito.Enabled = temMotoSelecionada;

            if (!temMotoSelecionada)
            {
                dgvAtendimentos.DataSource = null;
                dgvAtendimentos.Columns.Clear();
                return;
            }

            try
            {
                dgvAtendimentos.SuspendLayout();
                dgvAtendimentos.DataSource = null;
                dgvAtendimentos.Columns.Clear();
                dgvAtendimentos.AutoGenerateColumns = false;

                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Id",
                    DataPropertyName = "Id",
                    Visible = false
                });
                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "MotoId",
                    DataPropertyName = "MotoId",
                    Visible = false
                });
                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Defeito",
                    DataPropertyName = "Defeito",
                    HeaderText = "Defeito",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });
                
                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "DataEntrada",
                    DataPropertyName = "DataEntrada",
                    HeaderText = "Data de Entrada",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                });
                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "DataSaida",
                    DataPropertyName = "DataSaida",
                    HeaderText = "Data de Saída",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
                });


                dgvAtendimentos.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "ServicosRealizados",
                    DataPropertyName = "ServicosRealizados",
                    HeaderText = "Serviços realizados",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                });


                dgvAtendimentos.DataSource = _atendimentoRepository.ListarPorMoto(_motoAtual.Id);
            }
            catch (Exception ex)
            {
                TratadorErros.Exibir(ex);
            }
            finally
            {
                dgvAtendimentos.ResumeLayout();
            }
        }
        private void btnRegistrarDefeito_Click(object sender, EventArgs e)
        {
            if (_motoAtual == null) return;

            if (string.IsNullOrWhiteSpace(txtDefeito.Text))
            {
                MessageBox.Show("A descrição do defeito não pode ser vazia.", "Erro", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDefeito.Focus();
                return;
            }

            try
            {
                _atendimentoRepository.Inserir(new Atendimento
                {
                    MotoId = _motoAtual.Id,
                    DataEntrada = DateTime.Now,
                    DataSaida = null,
                    Defeito = txtDefeito.Text.Trim()
                });
                CarregarAtendimentos();
                txtDefeito.Clear();

            }
            catch (Exception ex)
            {
                TratadorErros.Exibir(ex);
            }

        
        }

        private void btnConcluir_Click(object sender, EventArgs e)
        {
            var atendimento = dgvAtendimentos.CurrentRow?.DataBoundItem as Atendimento;

            if (atendimento == null)
            {
                MessageBox.Show("Selecione um atendimento na lista.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (atendimento.DataSaida.HasValue)
            {
                MessageBox.Show(
                    "Este atendimento já foi concluído.\n" +
                    "Para corrigir os serviços, use o botão Salvar serviços.",
                    "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string pergunta = string.IsNullOrWhiteSpace(txtServicos.Text)
                ? "Nenhum serviço foi descrito.\nConcluir mesmo assim e registrar a saída da moto agora?"
                : "Salvar os serviços realizados e registrar a saída da moto agora?";

            var resposta = MessageBox.Show(pergunta, "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes) return;

            try
            {
                bool concluiu = _atendimentoRepository.Concluir(atendimento.Id, txtServicos.Text);

                if (!concluiu)
                {
                    MessageBox.Show("Este atendimento já havia sido concluído.", "Informação",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CarregarAtendimentos();
                SelecionarAtendimento(atendimento.Id);
            }
            catch (SqlException ex)
            {
               TratadorErros.Exibir(ex);

            };

        }



        private void btnEmitirOS_Click(object sender, EventArgs e)
        {
            var atendimentoSelecionado = dgvAtendimentos.CurrentRow?.DataBoundItem as Atendimento;

            if (atendimentoSelecionado == null)
            {
                MessageBox.Show("Selecione um atendimento para emitir a ordem de serviço.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(txtServicos.Text))
                {
                    _atendimentoRepository.SalvarServicos(atendimentoSelecionado.Id, txtServicos.Text);
                }

                OrdemServico os = _atendimentoRepository.ObterOrdemServico(atendimentoSelecionado.Id);

                if (os == null)
                {
                    MessageBox.Show("Atendimento não encontrado.", "Atenção",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                new OrdemServicoImpressao(os).MostrarPrevia();
            }
            catch (SqlException ex)
            {
                TratadorErros.Exibir(ex);
            }


        }
       
        private void SelecionarAtendimento(int id)
        {
            foreach (DataGridViewRow linha in dgvAtendimentos.Rows)
            {
                var a = linha.DataBoundItem as Atendimento;
                if (a != null && a.Id == id)
                {
                    linha.Selected = true;
                    dgvAtendimentos.CurrentCell = linha.Cells["Defeito"];
                    return;
                }
            }
        }

        private void dgvAtendimentos_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            var atendimento = dgvAtendimentos.CurrentRow?.DataBoundItem as Atendimento;
            txtServicos.Text = atendimento?.ServicosRealizados ?? "";
        }
    }

}