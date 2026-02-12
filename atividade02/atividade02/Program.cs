double celsius, fahrenheit;
Console.Write("Informe a temperatura em Celsius para conversão em Fahrenheit: ");
celsius = double.Parse(Console.ReadLine());
fahrenheit = (celsius * 1.8) + 32;
Console.WriteLine ($"A temperatura convertida em Fahrenheit é: {fahrenheit}°F");
