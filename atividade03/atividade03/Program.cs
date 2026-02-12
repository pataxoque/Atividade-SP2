
double num1, num2, num3, divisao, resultado;

Console.WriteLine("Informe o nome do aluno:");
string nome = Console.ReadLine();
Console.WriteLine($"Digite as 3 notas de {nome} para obter sua média:");

Console.Write("Digite a primeira nota:");
num1= double.Parse(Console.ReadLine());

Console.Write("Digite a segunda nota:");
num2= double.Parse(Console.ReadLine());

Console.Write("Digite a terceira nota:");
num3= double.Parse(Console.ReadLine());

divisao = num1 + num2 + num3;
resultado = divisao / 3;


if (resultado <= 5)
{
    Console.WriteLine($"O aluno {nome} está reprovado. Sua média é de: {resultado}");
}
else if (resultado > 5)
{
    Console.WriteLine($"O aluno {nome} está aprovado. Sua média é de: {resultado}.");
}
