
namespace Contato.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Guna.UI2.WinForms.Guna2TextBox txtNome;
        private Guna.UI2.WinForms.Guna2TextBox txtTelefone;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtBusca;

        private Guna.UI2.WinForms.Guna2Button btnSalvar;
        private Guna.UI2.WinForms.Guna2Button btnAtualizar;
        private Guna.UI2.WinForms.Guna2Button btnExcluir;
        private Guna.UI2.WinForms.Guna2Button btnLimpar;

        private Guna.UI2.WinForms.Guna2DataGridView dgvContatos;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblLista;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            txtNome = new Guna.UI2.WinForms.Guna2TextBox();
            txtTelefone = new Guna.UI2.WinForms.Guna2TextBox();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            txtBusca = new Guna.UI2.WinForms.Guna2TextBox();
            btnSalvar = new Guna.UI2.WinForms.Guna2Button();
            btnAtualizar = new Guna.UI2.WinForms.Guna2Button();
            btnExcluir = new Guna.UI2.WinForms.Guna2Button();
            btnLimpar = new Guna.UI2.WinForms.Guna2Button();
            dgvContatos = new Guna.UI2.WinForms.Guna2DataGridView();
            lblTitulo = new Label();
            lblNome = new Label();
            lblTelefone = new Label();
            lblEmail = new Label();
            lblLista = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvContatos).BeginInit();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.BorderRadius = 4;
            txtNome.CustomizableEdges = customizableEdges1;
            txtNome.DefaultText = "";
            txtNome.Font = new Font("Segoe UI", 9F);
            txtNome.Location = new Point(30, 110);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Digite o nome";
            txtNome.SelectedText = "";
            txtNome.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtNome.Size = new Size(240, 36);
            txtNome.TabIndex = 5;
            // 
            // txtTelefone
            // 
            txtTelefone.BorderRadius = 4;
            txtTelefone.CustomizableEdges = customizableEdges3;
            txtTelefone.DefaultText = "";
            txtTelefone.Font = new Font("Segoe UI", 9F);
            txtTelefone.Location = new Point(300, 110);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.PlaceholderText = "Digite o telefone";
            txtTelefone.SelectedText = "";
            txtTelefone.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtTelefone.Size = new Size(220, 36);
            txtTelefone.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.BorderRadius = 4;
            txtEmail.CustomizableEdges = customizableEdges5;
            txtEmail.DefaultText = "";
            txtEmail.Font = new Font("Segoe UI", 9F);
            txtEmail.Location = new Point(550, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Digite o e-mail";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtEmail.Size = new Size(260, 36);
            txtEmail.TabIndex = 7;
            // 
            // txtBusca
            // 
            txtBusca.BorderRadius = 4;
            txtBusca.CustomizableEdges = customizableEdges7;
            txtBusca.DefaultText = "";
            txtBusca.Font = new Font("Segoe UI", 9F);
            txtBusca.Location = new Point(570, 240);
            txtBusca.Name = "txtBusca";
            txtBusca.PlaceholderText = "Buscar contato...";
            txtBusca.SelectedText = "";
            txtBusca.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtBusca.Size = new Size(240, 35);
            txtBusca.TabIndex = 8;
            // 
            // btnSalvar
            // 
            btnSalvar.BorderRadius = 4;
            btnSalvar.CustomizableEdges = customizableEdges9;
            btnSalvar.FillColor = Color.FromArgb(30, 100, 180);
            btnSalvar.Font = new Font("Segoe UI", 9F);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(30, 170);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnSalvar.Size = new Size(130, 38);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            // 
            // btnAtualizar
            // 
            btnAtualizar.BorderRadius = 4;
            btnAtualizar.CustomizableEdges = customizableEdges11;
            btnAtualizar.Font = new Font("Segoe UI", 9F);
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.Location = new Point(175, 170);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnAtualizar.Size = new Size(130, 38);
            btnAtualizar.TabIndex = 10;
            btnAtualizar.Text = "Atualizar";
            // 
            // btnExcluir
            // 
            btnExcluir.BorderRadius = 4;
            btnExcluir.CustomizableEdges = customizableEdges13;
            btnExcluir.FillColor = Color.Firebrick;
            btnExcluir.Font = new Font("Segoe UI", 9F);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(320, 170);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.ShadowDecoration.CustomizableEdges = customizableEdges14;
            btnExcluir.Size = new Size(130, 38);
            btnExcluir.TabIndex = 11;
            btnExcluir.Text = "Excluir";
            // 
            // btnLimpar
            // 
            btnLimpar.BorderRadius = 4;
            btnLimpar.CustomizableEdges = customizableEdges15;
            btnLimpar.Font = new Font("Segoe UI", 9F);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.Location = new Point(465, 170);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnLimpar.Size = new Size(130, 38);
            btnLimpar.TabIndex = 12;
            btnLimpar.Text = "Limpar";
            // 
            // dgvContatos
            // 
            dgvContatos.AllowUserToAddRows = false;
            dgvContatos.AllowUserToDeleteRows = false;
            dgvContatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvContatos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvContatos.ColumnHeadersHeight = 15;
            dgvContatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvContatos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvContatos.GridColor = Color.FromArgb(231, 229, 255);
            dgvContatos.Location = new Point(30, 290);
            dgvContatos.MultiSelect = false;
            dgvContatos.Name = "dgvContatos";
            dgvContatos.ReadOnly = true;
            dgvContatos.RowHeadersVisible = false;
            dgvContatos.Size = new Size(780, 260);
            dgvContatos.TabIndex = 13;
            dgvContatos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvContatos.ThemeStyle.ReadOnly = true;
            dgvContatos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvContatos.ThemeStyle.RowsStyle.Height = 25;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.Location = new Point(25, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(225, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Agenda Telefônica";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(30, 85);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(40, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome";
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new Point(300, 85);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(52, 15);
            lblTelefone.TabIndex = 2;
            lblTelefone.Text = "Telefone";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(550, 85);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(41, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "E-mail";
            // 
            // lblLista
            // 
            lblLista.AutoSize = true;
            lblLista.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLista.Location = new Point(30, 245);
            lblLista.Name = "lblLista";
            lblLista.Size = new Size(195, 25);
            lblLista.TabIndex = 4;
            lblLista.Text = "Contatos cadastrados";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(850, 600);
            Controls.Add(lblTitulo);
            Controls.Add(lblNome);
            Controls.Add(lblTelefone);
            Controls.Add(lblEmail);
            Controls.Add(lblLista);
            Controls.Add(txtNome);
            Controls.Add(txtTelefone);
            Controls.Add(txtEmail);
            Controls.Add(txtBusca);
            Controls.Add(btnSalvar);
            Controls.Add(btnAtualizar);
            Controls.Add(btnExcluir);
            Controls.Add(btnLimpar);
            Controls.Add(dgvContatos);
            MinimumSize = new Size(850, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Agenda Telefônica";
            ((System.ComponentModel.ISupportInitialize)dgvContatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

