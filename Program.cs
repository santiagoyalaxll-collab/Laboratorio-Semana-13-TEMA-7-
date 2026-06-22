using System;

bool continuar = true;

while (continuar)
{
    Console.Clear();
    Console.WriteLine(" CALCULADORA ");
    Console.WriteLine("1. Sumar (+)");
    Console.WriteLine("2. Restar (-)");
    Console.WriteLine("3. Multiplicar (*)");
    Console.WriteLine("4. Dividir (/)");
    Console.WriteLine("5. Salir");
    Console.WriteLine("---------------------------------------");
    Console.Write("Selecciona una opción (1-5): ");

    string? opcion = Console.ReadLine();

    if (opcion == "5")
    {
        continuar = false;
        Console.WriteLine("\n¡Gracias! Hasta luego.");
        break;
    }

    if (opcion != "1" && opcion != "2" && opcion != "3" && opcion != "4")
    {
        Console.WriteLine("\n Opción no válida. Presiona Enter para intentar de nuevo. ");
        Console.ReadLine();
        continue;
    }

    double num1 = LeerNumero("Ingresa el primer número: ");
    double num2 = LeerNumero("Ingresa el segundo número: ");

    Console.WriteLine("\n---------------------------------------");

    switch (opcion)
    {
        case "1":
            Console.WriteLine($"Resultados: {num1} + {num2} = {num1 + num2}");
            break;
        case "2":
            Console.WriteLine($"Resultado: {num1} - {num2} = {num1 - num2}");
            break;
        case "3":
            Console.WriteLine($"Resultado: {num1} * {num2} = {num1 * num2}");
            break;
        case "4":
            if (num2 == 0)
            {
                Console.WriteLine(" Error: No se puede dividir entre cero. ");
            }
            else
            {
                Console.WriteLine($"Resultado: {num1} / {num2} = {num1 / num2}");
            }
            break;
    }

    Console.WriteLine("---------------------------------------");
    Console.WriteLine("\nPresiona Enter para continuar...");
    Console.ReadLine();
}

double LeerNumero(string mensaje)

{
    double numero;
    while (true)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine() ?? ""; 
        
        if (double.TryParse(entrada, out numero))
        {
            return numero;
        }
        Console.WriteLine(" Entrada inválida. Por favor, ingresa un número válido. ");
    }
}