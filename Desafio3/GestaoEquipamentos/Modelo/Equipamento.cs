using System;

namespace GestaoEquipamentos.Modelo
{
    public class Equipamento
    {
        public const int ANO_MINIMO_AQUISICAO = 2000;

        // Desafio
        public const int ANOS_PARA_RENOVAR = 5;

        // static: há UM só contador, partilhado por todos os equipamentos
        private static int proximoId = 1;

        // ---------- Parte B: métodos de validação (static) ----------
        public static bool TextoValido(string texto)
        {
            return texto != null && texto.Trim().Length >= 2;
        }

        public static bool AnoValido(int ano)
        {
            return ano >= ANO_MINIMO_AQUISICAO && ano <= DateTime.Today.Year;
        }

        public static bool PrecoValido(decimal preco)
        {
            return preco > 0;
        }

        // Parte D
        public static bool NumeroSerieValido(string numeroSerie)
        {
            return numeroSerie != null && numeroSerie.Trim().Length >= 5;
        }

        // ---------- Campos privados ----------
        private readonly int id;
        private string marca;
        private string modelo;
        private string numeroSerie;
        private string sala;
        private int anoAquisicao;
        private decimal precoCompra;

        // ---------- Propriedades ----------
        // Passo 12: só de leitura (só get)
        public int Id
        {
            get { return id; }
        }

        // Passo 7
        public string Marca
        {
            get { return marca; }
            set
            {
                if (TextoValido(value))
                {
                    marca = value.Trim();
                }
            }
        }

        // Passo 8
        public string Modelo
        {
            get { return modelo; }
            set
            {
                if (TextoValido(value))
                {
                    modelo = value.Trim();
                }
            }
        }

        // Parte D
        public string NumeroSerie
        {
            get { return numeroSerie; }
            set
            {
                if (NumeroSerieValido(value))
                {
                    numeroSerie = value.Trim().ToUpper();
                }
            }
        }

        // Passo 9: guarda sempre em maiúsculas
        public string Sala
        {
            get { return sala; }
            set
            {
                if (TextoValido(value))
                {
                    sala = value.Trim().ToUpper();
                }
            }
        }

        // Passo 10
        public int AnoAquisicao
        {
            get { return anoAquisicao; }
            set
            {
                if (AnoValido(value))
                {
                    anoAquisicao = value;
                }
            }
        }

        // Passo 11: propriedade com =>  (get curto) e set com condição ? a : b
        public decimal PrecoCompra
        {
            get => precoCompra;
            set => precoCompra = PrecoValido(value) ? value : precoCompra;
        }

        // Parte E: propriedade calculada (sem campo e sem set)
        public int AnosDeUso => DateTime.Today.Year - anoAquisicao;

        // Desafio
        public bool PrecisaRenovar => AnosDeUso > ANOS_PARA_RENOVAR;

        // ---------- Construtor (Passos 13 e 15) ----------
        // Ordem: marca, modelo, numeroSerie, sala, anoAquisicao, precoCompra
        public Equipamento(string marca, string modelo, string numeroSerie,
                           string sala, int anoAquisicao, decimal precoCompra)
        {
            // Cada equipamento recebe o número seguinte
            id = proximoId;
            proximoId++;

            // Usa as PROPRIEDADES (letra maiúscula), para passar pela validação
            Marca = marca;
            Modelo = modelo;
            NumeroSerie = numeroSerie;
            Sala = sala;
            AnoAquisicao = anoAquisicao;
            PrecoCompra = precoCompra;
        }

        // Texto com os dados do equipamento, para mostrar nos detalhes
        public string ObterDescricao()
        {
            string novaLinha = Environment.NewLine;
            return "Id: " + Id + novaLinha +
                   "Marca: " + Marca + novaLinha +
                   "Modelo: " + Modelo + novaLinha +
                   "N.º de série: " + NumeroSerie + novaLinha +
                   "Sala: " + Sala + novaLinha +
                   "Ano de aquisição: " + AnoAquisicao + novaLinha +
                   "Anos de uso: " + AnosDeUso + novaLinha +
                   "Preço de compra: " + PrecoCompra.ToString("0.00") + " €";
        }
    }
}
