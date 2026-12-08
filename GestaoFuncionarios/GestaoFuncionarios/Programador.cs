using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoFuncionarios
{
    internal class Programador : Funcionario
    {
        private string linguagem;

        public Programador(string _linguagem, string nome, int idade, string Departamento) : base(nome, idade, Departamento)
        {
            linguagem = _linguagem;
        }

        public override string Descricao()
        {
            return "Programador";
        }
    }
}