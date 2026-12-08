using LojaProdutos;

Produto p = new Produto("Produto", 20, "Geral");
Produto c = new Computador(16, "Asus", 900, "Informática");
Produto t = new Telemovel(256, "Samsung", 500, "Telemóveis");

Console.WriteLine(p.Descricao());
Console.WriteLine(c.Descricao());
Console.WriteLine(t.Descricao());

Console.WriteLine(Produto.IVA);
Console.WriteLine(Produto.contador);