using System;
using System.Windows.Forms;
using GestaoEquipamentos.Modelo;

namespace GestaoEquipamentos.Interface
{
    public partial class FormEquipamento : Form
    {
        // Passo 20: propriedade automática (só este formulário pode alterar)
        public Equipamento EquipamentoCriado { get; private set; }

        // No modo editar aponta para o equipamento a alterar; no modo adicionar fica null
        private Equipamento equipamentoEmEdicao;

        // Construtor para ADICIONAR
        public FormEquipamento()
        {
            InitializeComponent();
            Text = "Adicionar equipamento";
            nudAno.Minimum = Equipamento.ANO_MINIMO_AQUISICAO;
            nudAno.Maximum = DateTime.Today.Year;
            nudAno.Value = DateTime.Today.Year;
        }

        // Construtor para EDITAR
        public FormEquipamento(Equipamento equipamento)
        {
            InitializeComponent();
            Text = "Editar equipamento";
            nudAno.Minimum = Equipamento.ANO_MINIMO_AQUISICAO;
            nudAno.Maximum = DateTime.Today.Year;

            equipamentoEmEdicao = equipamento;
            txtMarca.Text = equipamento.Marca;
            txtModelo.Text = equipamento.Modelo;
            txtNumeroSerie.Text = equipamento.NumeroSerie;   // Passo 17
            txtSala.Text = equipamento.Sala;
            nudAno.Value = equipamento.AnoAquisicao;
            nudPreco.Value = equipamento.PrecoCompra;        // Passo 11
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string marca = txtMarca.Text.Trim();
            string modelo = txtModelo.Text.Trim();
            string numeroSerie = txtNumeroSerie.Text.Trim();
            string sala = txtSala.Text.Trim();
            int anoAquisicao = (int)nudAno.Value;
            decimal precoCompra = nudPreco.Value;

            // Passo 19: juntar todos os erros numa só mensagem
            string erros = "";

            if (!Equipamento.TextoValido(marca))
                erros += "A marca tem de ter pelo menos 2 caracteres." + Environment.NewLine;

            if (!Equipamento.TextoValido(modelo))
                erros += "O modelo tem de ter pelo menos 2 caracteres." + Environment.NewLine;

            if (!Equipamento.NumeroSerieValido(numeroSerie))
                erros += "O número de série tem de ter pelo menos 5 caracteres." + Environment.NewLine;

            if (!Equipamento.TextoValido(sala))
                erros += "A sala tem de ter pelo menos 2 caracteres." + Environment.NewLine;

            if (!Equipamento.AnoValido(anoAquisicao))
                erros += "O ano de aquisição não é válido." + Environment.NewLine;

            if (!Equipamento.PrecoValido(precoCompra))
                erros += "O preço tem de ser maior do que zero." + Environment.NewLine;

            if (erros != "")
            {
                MessageBox.Show(erros, "Dados inválidos",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (equipamentoEmEdicao == null)
            {
                // Modo ADICIONAR (ordem: marca, modelo, numeroSerie, sala, ano, preço)
                EquipamentoCriado = new Equipamento(marca, modelo, numeroSerie, sala, anoAquisicao, precoCompra);
            }
            else
            {
                // Modo EDITAR
                equipamentoEmEdicao.Marca = marca;
                equipamentoEmEdicao.Modelo = modelo;
                equipamentoEmEdicao.NumeroSerie = numeroSerie;
                equipamentoEmEdicao.Sala = sala;
                equipamentoEmEdicao.AnoAquisicao = anoAquisicao;
                equipamentoEmEdicao.PrecoCompra = precoCompra;   // já não há AlterarPrecoCompra
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 6: ativar só o grupo do tipo escolhido (grpComputador, grpImpressora, grpProjetor)
        }
    }
}
