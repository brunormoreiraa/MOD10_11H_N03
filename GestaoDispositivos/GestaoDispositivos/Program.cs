using GestaoDispositivos;

Dispositivo d= new Dispositivo(15, "Quarto");
Dispositivo l= new Lampada(75,15, "Sala");
Dispositivo e= new Ecra(1080,15, "Cozinha");

Console.WriteLine(d.Descricao());
Console.WriteLine(l.Descricao());
Console.WriteLine(e.Descricao());