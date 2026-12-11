
using Contato.Application.Services;
using Contato.Infrastructure;
using Contatos.Domain.Entites;

namespace Contato.UI
{
    public partial class Form1 : Form
    {
        private readonly ContatoService _agenda = new(new AgendaService());
        private int? contatoSelecionadoId = null;

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;

            btnSalvar.Click += btnSalvar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnExcluir.Click += btnExcluir_Click;
            btnLimpar.Click += btnLimpar_Click;

            dgvContatos.CellClick += dgvContatos_CellClick;
            txtBusca.TextChanged += txtBusca_TextChanged;
        }

        private async void Form1_Load(object? sender, EventArgs e)
        {
            await CarregarContatos();
        }

        private async Task CarregarContatos()
        {
            try
            {
                MessageBox.Show("Iniciando carregamento dos contatos...");

                var contatos = await _agenda.ListarAsync();

                MessageBox.Show($"A API retornou {contatos.Count} contatos.");

                dgvContatos.DataSource = null;
                dgvContatos.DataSource = contatos;

                if (dgvContatos.Columns["Id"] != null)
                    dgvContatos.Columns["Id"]?.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Erro ao carregar contatos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("Preencha o nome e o telefone.");
                return;
            }

            try
            {
                var contato = new Contact
                {
                    Nome = txtNome.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                await _agenda.CriarAsync(contato);

                MessageBox.Show("Contato cadastrado com sucesso!");

                LimparCampos();
                await CarregarContatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao salvar");
            }
        }

        private async void btnAtualizar_Click(object? sender, EventArgs e)
        {
            if (contatoSelecionadoId == null)
            {
                MessageBox.Show("Selecione um contato na tabela.");
                return;
            }

            try
            {
                var contato = new Contact
                {
                    Id = contatoSelecionadoId.Value,
                    Nome = txtNome.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                await _agenda.AtualizarAsync(contato.Id, contato);

                MessageBox.Show("Contato atualizado com sucesso!");

                LimparCampos();
                await CarregarContatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao atualizar");
            }
        }

        private async void btnExcluir_Click(object? sender, EventArgs e)
        {
            if (contatoSelecionadoId == null)
            {
                MessageBox.Show("Selecione um contato na tabela.");
                return;
            }

            var resposta = MessageBox.Show(
                "Deseja realmente excluir este contato?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes)
                return;

            try
            {
                await _agenda.ExcluirAsync(contatoSelecionadoId.Value);

                MessageBox.Show("Contato excluído com sucesso!");

                LimparCampos();
                await CarregarContatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao excluir");
            }
        }

        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        private void dgvContatos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var linha = dgvContatos.Rows[e.RowIndex];

            contatoSelecionadoId = Convert.ToInt32(
                linha.Cells["Id"].Value);

            txtNome.Text = linha.Cells["Nome"].Value?.ToString() ?? "";
            txtTelefone.Text = linha.Cells["Telefone"].Value?.ToString() ?? "";
            txtEmail.Text = linha.Cells["Email"].Value?.ToString() ?? "";
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();

            contatoSelecionadoId = null;
            dgvContatos.ClearSelection();
        }

        private void txtBusca_TextChanged(object? sender, EventArgs e)
        {
            if (dgvContatos.DataSource is not List<Contact> contatos)
                return;

            var busca = txtBusca.Text.Trim();

            dgvContatos.DataSource = contatos
                .Where(c =>
                    c.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                    c.Telefone.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                    (c.Email ?? "").Contains(busca, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
