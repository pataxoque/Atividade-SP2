double brl, usd, eur, ars, yen;

Console.WriteLine("Calculadora para conversão de real para moedas estrangeiras");
Console.WriteLine("Digite o valor em real:");
brl = double.Parse(Console.ReadLine());

Console.WriteLine("Escolha a moeda para conversão:");
Console.WriteLine("1 - Dólar Americano");
Console.WriteLine("2 - Euro");
Console.WriteLine("3 - Peso Argentino");
Console.WriteLine("4 - Iene Japonês");

switch (Console.ReadLine())
{
    case "1":
        usd = brl * 0.19; 
        Console.WriteLine($"O valor em Dólar convertido é: {usd}");
        break;
    case "2":
        eur = brl * 0.17; 
        Console.WriteLine($"O valor em Euro convertido é: {eur}");
        break;
    case "3":
        ars = brl * 15.50; 
        Console.WriteLine($"O valor em Peso Argentino convertido é: {ars}");
        break;
    case "4":
        yen = brl * 25.80; 
        Console.WriteLine($"O valor em Iene Japonês convertido é: {yen}");
        break;
}