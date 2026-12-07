using System.Data.SqlClient;
using System;
using OficinaMotos.Models;
using OficinaMotos.Repositories;
using System.Windows.Forms;
using System.Drawing;

namespace OficinaMotos.Forms
{
    public partial class FormClientes : Form
    {

        private readonly ClienteRepository _clienteRepository = new ClienteRepository();
        private Cliente _clienteAtual; //null porque vou cadastrar um novo cliiente

        public FormClientes()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            CarregarGrade();
            LimparCampos();
        }

        private void CarregarGrade()
        {
            dgvClientes.DataSource = _clienteRepository.ListarTodos();

            dgvClientes.Columns["Id"].Visible = false;
            dgvClientes.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvClientes.Columns["Telefone"].Width = 150;
            dgvClientes.Columns["Endereco"].Width = 400;
        }

        private void LimparCampos()
        {
            _clienteAtual = null;
            txtNome.Clear();
            txtTelefone.Clear();
            txtEndereco.Clear();
            dgvClientes.ClearSelection();
            txtNome.Focus();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            var cliente = dgvClientes.CurrentRow?.DataBoundItem as Cliente;
            if (cliente == null || !dgvClientes.CurrentRow.Selected) return;

            _clienteAtual = cliente;
            txtNome.Text = cliente.Nome;
            txtTelefone.Text = cliente.Telefone;
            txtEndereco.Text = cliente.Endereco;

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("O campo Telefone é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

         

            if (_clienteAtual == null)
            {
                _clienteRepository.Inserir(new Cliente
                {
                    Nome = txtNome.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim()
                });

            }
            else
            {
                _clienteAtual.Nome = txtNome.Text.Trim();
                _clienteAtual.Telefone = txtTelefone.Text.Trim();
                _clienteAtual.Endereco = txtEndereco.Text.Trim();
                _clienteRepository.Atualizar(_clienteAtual);
            }

            CarregarGrade();
            LimparCampos();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (_clienteAtual == null)
            {
                MessageBox.Show("Selecione um cliente para excluir.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resposta = MessageBox.Show(
                $"Tem certeza que deseja excluir o cliente {_clienteAtual.Nome}?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.No) return;

            try
            {

                _clienteRepository.Excluir(_clienteAtual.Id);
            CarregarGrade();
            LimparCampos();
            }
            catch (SqlException ex) when (ex.Number == 547) // 547 é o código de violação de chave estrangeira)
            {
                MessageBox.Show($"Erro ao excluir o cliente: {ex.Message} ele possui moto cadastrda. Exclua antes",
                    "Não foi possível excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }

        private void btnMotos_Click(object sender, EventArgs e)
        {
            if (_clienteAtual == null)
            {
                MessageBox.Show("Selecione um cliente para gerenciar suas motos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var telaMotos = new FormMotos(_clienteAtual))
            {
                telaMotos.ShowDialog();
            }
        }
    }
}
