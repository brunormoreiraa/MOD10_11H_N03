using System;
using System.Collections.Generic;
using System.Text;

namespace LojaProdutos
{
    internal class Produto
    {
        private string nome;
        private double preco;

        public const int IVA = 23;

        public static int contador = 0;

        public string Categoria { get; set; }

        public Produto(string nome, double preco, string Categoria)
        {
            this.nome = nome;
            this.preco = preco;
            this.Categoria = Categoria;
            contador++;
        }

        public virtual string Descricao()
        {
            return "Produto Genérico";
        }
    }
}