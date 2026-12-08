using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoFuncionarios
{
    internal class Designer : Funcionario
    {
        private string programa;

        public Designer(string _programa, string nome, int idade, string Departamento) : base(nome, idade, Departamento)
        {
            programa = _programa;
        }

        public override string Descricao()
        {
            return "Designer";
        }
    }
}