using System;

class Program
{
    static void Main()
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("===== CALCULADORA CADIO =====");
            Console.WriteLine("1. Suma");
            Console.WriteLine("2. Resta");
            Console.WriteLine("3. Multiplicación");
            Console.WriteLine("4. División");
            Console.WriteLine("5. Factorial");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            if (opcion >= 1 && opcion <= 4)
            {
                Console.Write("Ingrese el primer número: ");
                double num1 = double.Parse(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                double num2 = double.Parse(Console.ReadLine());

                double resultado = 0;

                switch (opcion)
                {
                    case 1:
                        resultado = num1 + num2;
                        Console.WriteLine($"Resultado: {num1} + {num2} = {resultado}");
                        break;
                    case 2:
                        resultado = num1 - num2;
                        Console.WriteLine($"Resultado: {num1} - {num2} = {resultado}");
                        break;
                    case 3:
                        resultado = num1 * num2;
                        Console.WriteLine($"Resultado: {num1} * {num2} = {resultado}");
                        break;
                    case 4:
                        if (num2 != 0)
                        {
                            resultado = num1 / num2;
                            Console.WriteLine($"Resultado: {num1} / {num2} = {resultado}");
                        }
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir por cero.");
                        }
                        break;
                }
            }
            else if (opcion == 5)
            {
                Console.Write("Ingrese un número entero no negativo: ");
                int num = int.Parse(Console.ReadLine());

                if (num < 0)
                {
                    Console.WriteLine("Error: No existe factorial para números negativos.");
                }
                else
                {
                    long factorial = 1;
                    for (int i = 1; i <= num; i++)
                    {
                        factorial *= i;
                    }
                    Console.WriteLine($"Factorial de {num} = {factorial}");
                }
            }
            else if (opcion != 6)
            {
                Console.WriteLine("Opción no válida. Intente de nuevo.");
            }

            if (opcion != 6)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 6);

        Console.WriteLine("Gracias por usar la calculadora.");
    }
}
