using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoDispositivos
{
    internal class Ecra : Dispositivo
    {
        private int resolucao;

        public Ecra(int _resolucao, int _n_serie, string _n_divisao) : base(_n_serie, _n_divisao)
        {
            resolucao = _resolucao;
        }

        public override string Descricao()
        {
            return "Ecrã Inteligente";
        }
    }
}