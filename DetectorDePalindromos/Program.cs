


Console.WriteLine("Bem vindo ao Detector de Palíndromos");
Console.Write("Digite a palavra ou frase: ");

string? userInput = Console.ReadLine();

if (string.IsNullOrWhiteSpace(userInput))
{
    Console.WriteLine("Entrada inválida. Por favor, digite uma palavra ou frase.");
}
else
{
    string sanitizedInput = userInput.Replace(" ", "").ToLowerInvariant();
    string reversedInput = new string(sanitizedInput.ToCharArray().Reverse().ToArray());
    if (sanitizedInput == reversedInput)
    {
        Console.WriteLine("É um palíndromo!");
    }
    else
    {
        Console.WriteLine("Não é um palíndromo.");
    }
}
