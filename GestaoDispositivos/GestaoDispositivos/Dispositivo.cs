using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoDispositivos
{
    internal class Dispositivo
    {
        private int n_serie;
        private string n_divisao;

        public Dispositivo (int _n_serie, string _n_divisao)
        {
            n_serie = _n_serie;
            n_divisao= _n_divisao;
        }

        public virtual string Descricao()
        {
            return "Dispositivo Genérico";
        }
    }
}
