using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using GestaoEquipamentos.Modelo;
using GestaoEquipamentos.Logica;

namespace GestaoEquipamentos.Interface
{
    public partial class FormPrincipal : Form
    {
        private List<Equipamento> equipamentos = new List<Equipamento>();

        public FormPrincipal()
        {
            InitializeComponent();
            Text = "Gestão de Equipamentos - " + Escola.NOME;
            DadosExemplo.Carregar(equipamentos);
            txtResponsavel.Text = Escola.ObterResponsavel();

            MostrarEquipamentos();
        }

        // ---------- Mostrar dados ----------

        private void MostrarEquipamentos()
        {
            lvEquipamentos.Items.Clear();
            foreach (Equipamento equipamento in equipamentos)
            {
                lvEquipamentos.Items.Add(CriarLinha(equipamento));
            }
            txtDetalhes.Text = "";
            AtualizarResumo();
        }

        // Cria a linha da ListView com os dados de um equipamento
        private ListViewItem CriarLinha(Equipamento equipamento)
        {
            ListViewItem linha = new ListViewItem(equipamento.Id.ToString());
            linha.SubItems.Add("");                             // Tipo (Fase 6)
            linha.SubItems.Add(equipamento.Marca);
            linha.SubItems.Add(equipamento.Modelo);
            linha.SubItems.Add(equipamento.NumeroSerie);        // N.º de série
            linha.SubItems.Add(equipamento.Sala);
            linha.SubItems.Add(equipamento.AnoAquisicao.ToString());
            linha.SubItems.Add(equipamento.PrecoCompra.ToString("0.00") + " €");
            linha.SubItems.Add("");                             // Estado (Fase 8)
            linha.SubItems.Add("");                             // Valor atual (Fase 6)

            // Desafio: a vermelho os equipamentos que precisam de ser renovados
            if (equipamento.PrecisaRenovar)
            {
                linha.ForeColor = Color.Red;
            }

            return linha;
        }

        private void AtualizarResumo()
        {
            lblResumo.Text = "Equipamentos na lista: " + equipamentos.Count;
        }

        // Devolve o equipamento selecionado na lista, ou null se não houver nenhum selecionado
        private Equipamento ObterEquipamentoSelecionado()
        {
            if (lvEquipamentos.SelectedIndices.Count == 0)
            {
                return null;
            }
            int indice = lvEquipamentos.SelectedIndices[0];
            return equipamentos[indice];
        }

        // ---------- Botões ----------

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            FormEquipamento form = new FormEquipamento();
            if (form.ShowDialog() == DialogResult.OK)
            {
                equipamentos.Add(form.EquipamentoCriado);
                MostrarEquipamentos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Equipamento equipamento = ObterEquipamentoSelecionado();
            if (equipamento == null)
            {
                MessageBox.Show("Selecione primeiro um equipamento na lista.", "Editar",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FormEquipamento form = new FormEquipamento(equipamento);
            if (form.ShowDialog() == DialogResult.OK)
            {
                // Não é preciso "guardar na lista": o formulário alterou o próprio objeto,
                // e a lista aponta para esse mesmo objeto (é a mesma referência).
                MostrarEquipamentos();
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            Equipamento equipamento = ObterEquipamentoSelecionado();
            if (equipamento == null)
            {
                MessageBox.Show("Selecione primeiro um equipamento na lista.", "Remover",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult resposta = MessageBox.Show("Remover o equipamento " + equipamento.Marca + " " +
                                                    equipamento.Modelo + "?", "Remover",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta == DialogResult.Yes)
            {
                equipamentos.Remove(equipamento);
                // Já ninguém aponta para o objeto: o garbage collector pode libertar a memória
                equipamento = null;
                MostrarEquipamentos();
            }
        }

        private void lvEquipamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            Equipamento equipamento = ObterEquipamentoSelecionado();
            if (equipamento == null)
            {
                txtDetalhes.Text = "";
                return;
            }
            txtDetalhes.Text = equipamento.ObterDescricao();
        }

        // Duplo clique numa linha = Editar
        private void lvEquipamentos_DoubleClick(object sender, EventArgs e)
        {
            btnEditar_Click(sender, e);
        }

        private void btnAlterarResponsavel_Click(object sender, EventArgs e)
        {
            if (Escola.AlterarResponsavel(txtResponsavel.Text))
            {
                MessageBox.Show("Responsável de informática: " + Escola.ObterResponsavel(), Escola.NOME,
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("O nome tem de ter pelo menos 2 caracteres.", "Responsável",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtResponsavel.Text = Escola.ObterResponsavel();
            }
        }

        // ---------- Pesquisa e filtros ----------

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            // TODO Fase 5: mostrar só os equipamentos devolvidos por gestor.Pesquisar(txtPesquisa.Text)
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtPesquisa.Text = "";
            MostrarEquipamentos();
        }

        private void btnImpressorasCores_Click(object sender, EventArgs e)
        {
            // TODO Fase 7: mostrar só as impressoras a cores (gestor.ObterImpressorasACores())
        }

        private void btnPoucaRam_Click(object sender, EventArgs e)
        {
            // TODO Fase 7: mostrar só os computadores com 4 GB de RAM ou menos
            //              (gestor.ObterComputadoresComPoucaRam(4))
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 8: mostrar só os equipamentos do estado escolhido (gestor.Pesquisar(estado))
        }
    }
}
