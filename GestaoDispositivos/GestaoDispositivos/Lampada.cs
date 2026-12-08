using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoDispositivos
{
    internal class Lampada : Dispositivo
    {
        private int intensidade;

        public Lampada(int _intensidade, int _n_serie, string _n_divisao) : base(_n_serie, _n_divisao)
        {
            intensidade = _intensidade;
        }

        public override string Descricao()
        {
            return "Lâmpada Inteligente";
        }
    }
}
