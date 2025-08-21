


using ArenaDosHerois;

List<Heroi> herois = [new Guerreiro(), new Mago(), new Arqueiro()];

Console.WriteLine("Escrevara o Id de dois heróis para duelar:");
for (int i = 0; i < herois.Count; i++)
{
    Console.WriteLine($"{i + 1} - {herois[i].Nome}");
}

Console.Write("Herói 1: ");
int escolha1 = int.Parse(Console.ReadLine()!) - 1;
Console.Write("Herói 2: ");
int escolha2 = int.Parse(Console.ReadLine()!) - 1;

Heroi heroiSelecionado1 = herois[escolha1];
Heroi heroiSelecionado2 = herois[escolha2];

Console.WriteLine($"Heróis escolhidos: {heroiSelecionado1.Nome} vs {heroiSelecionado2.Nome}");
heroiSelecionado1.Atacar();
heroiSelecionado2.Atacar();

