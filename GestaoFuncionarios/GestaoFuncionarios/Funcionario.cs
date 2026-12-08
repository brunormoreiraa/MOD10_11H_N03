using System;
using System.Collections.Generic;
using System.Text;

namespace GestaoFuncionarios
{
    internal class Funcionario
    {
        private string nome;
        private int idade;

        public const int salario = 1000;

        public static int contador = 0;

        public string Departamento { get; set; }

        public Funcionario(string nome, int idade, string Departamento)
        {
            this.nome = nome;
            this.idade = idade;
            this.Departamento = Departamento;
            contador++;
        }

        public virtual string Descricao()
        {
            return "Funcionário Genérico";
        }
    }
}
