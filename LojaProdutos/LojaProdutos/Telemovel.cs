using System;
using System.Collections.Generic;
using System.Text;

namespace LojaProdutos
{
    internal class Telemovel : Produto
    {
        private int armazenamento;

        public Telemovel(int _armazenamento, string nome, double preco, string Categoria) : base(nome, preco, Categoria)
        {
            armazenamento = _armazenamento;
        }

        public override string Descricao()
        {
            return "Telemóvel";
        }
    }
}