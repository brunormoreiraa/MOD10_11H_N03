using GestaoFuncionarios;

Funcionario f = new Funcionario("Bruno", 16, "Geral");
Funcionario p = new Programador("C#", "João", 25, "Informática");
Funcionario d = new Designer("Photoshop", "Pedro", 30, "Design");

Console.WriteLine(f.Descricao());
Console.WriteLine(p.Descricao());
Console.WriteLine(d.Descricao());

Console.WriteLine(Funcionario.salario);
Console.WriteLine(Funcionario.contador);