using System;
using System.Collections.Generic;
using System.Text;

namespace LojaProdutos
{
    internal class Computador : Produto
    {
        private int ram;

        public Computador(int _ram, string nome, double preco, string Categoria) : base(nome, preco, Categoria)
        {
            ram = _ram;
        }

        public override string Descricao()
        {
            return "Computador";
        }
    }
}