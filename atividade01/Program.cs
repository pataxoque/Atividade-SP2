double num1, num2, num3, divisao, resultado;

Console.WriteLine("Olá, digite 3 números para obter sua média:");
Console.Write("Digite o primeiro número:");
num1= double.Parse(Console.ReadLine());

Console.Write("Digite o segundo número:");
num2= double.Parse(Console.ReadLine());

Console.Write("Digite o terceiro número:");
num3= double.Parse(Console.ReadLine());

divisao = num1 + num2 + num3;
resultado = divisao / 3;
Console.WriteLine($"A média obtida é de: {resultado}");
