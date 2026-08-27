using System;

namespace EjerciciosProgramacion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Ejercicios de Programacion Basica ===\n");

            // ========== 1. Positive Power ==========
            Console.WriteLine("1. Positive Power");
            Console.Write("Ingresa un numero: ");
            int num1 = int.Parse(Console.ReadLine());
            if (num1 > 0)
                Console.WriteLine($"Resultado: {num1 * num1}");
            else if (num1 < 0)
                Console.WriteLine("Resultado: Numero negativo.");
            else
                Console.WriteLine("Resultado: 0");
            Console.WriteLine();

            // ========== 2. Double or Triple ==========
            Console.WriteLine("2. Double or Triple");
            Console.Write("Primer numero: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Segundo numero: ");
            int b = int.Parse(Console.ReadLine());
            if (a > b)
                Console.WriteLine($"Resultado: {a * 2}");
            else
                Console.WriteLine($"Resultado: {b * 3}");
            Console.WriteLine();

            // ========== 3. Root or Square ==========
            Console.WriteLine("3. Root or Square");
            Console.Write("Ingresa un numero: ");
            double num3 = double.Parse(Console.ReadLine());
            if (num3 > 0)
                Console.WriteLine($"Resultado: {Math.Sqrt(num3)}");
            else if (num3 < 0)
                Console.WriteLine($"Resultado: {num3 * num3}");
            else
                Console.WriteLine("Resultado: 0");
            Console.WriteLine();

            // ========== 4. Circle Perimeter ==========
            Console.WriteLine("4. Circle Perimeter");
            Console.Write("Ingresa el radio: ");
            double radio = double.Parse(Console.ReadLine());
            double perimetro = 2 * Math.PI * radio;
            Console.WriteLine($"Resultado: {perimetro:F2}");
            Console.WriteLine();

            // ========== 5. Midweek Day ==========
            Console.WriteLine("5. Midweek Day");
            Console.Write("Ingresa un numero del 1 al 7: ");
            int dia = int.Parse(Console.ReadLine());
            string nombreDia;
            switch (dia)
            {
                case 1: nombreDia = "Lunes"; break;
                case 2: nombreDia = "Martes"; break;
                case 3: nombreDia = "Miercoles"; break;
                case 4: nombreDia = "Jueves"; break;
                case 5: nombreDia = "Viernes"; break;
                case 6:
                case 7: nombreDia = "Numero fuera del rango laboral."; break;
                default: nombreDia = "Numero invalido."; break;
            }
            Console.WriteLine($"Resultado: {nombreDia}");
            Console.WriteLine();

            // ========== 6. Tax Calculator ==========
            Console.WriteLine("6. Tax Calculator");
            Console.Write("Salario anual: ");
            double salario = double.Parse(Console.ReadLine());
            if (salario > 12000)
            {
                double impuesto = (salario - 12000) * 0.15;
                Console.WriteLine($"Resultado: {impuesto}");
            }
            else
                Console.WriteLine("Resultado: No debe impuestos.");
            Console.WriteLine();

            // ========== 7. Remainder Finder ==========
            Console.WriteLine("7. Remainder Finder");
            Console.Write("Dividendo: ");
            int dividendo = int.Parse(Console.ReadLine());
            Console.Write("Divisor: ");
            int divisor = int.Parse(Console.ReadLine());
            Console.WriteLine($"Resultado: {dividendo % divisor}");
            Console.WriteLine();

            // ========== 8. Sum of Evens ==========
            Console.WriteLine("8. Sum of Evens");
            int sumaPares = 0;
            for (int i = 1; i <= 50; i++)
            {
                if (i % 2 == 0) sumaPares += i;
            }
            Console.WriteLine($"Resultado: {sumaPares}");
            Console.WriteLine();

            // ========== 9. Fraction Difference ==========
            Console.WriteLine("9. Fraction Difference");
            Console.Write("Fraccion 1 - Numerador: ");
            int n1 = int.Parse(Console.ReadLine());
            Console.Write("Fraccion 1 - Denominador: ");
            int d1 = int.Parse(Console.ReadLine());
            Console.Write("Fraccion 2 - Numerador: ");
            int n2 = int.Parse(Console.ReadLine());
            Console.Write("Fraccion 2 - Denominador: ");
            int d2 = int.Parse(Console.ReadLine());
            int numRes = n1 * d2 - n2 * d1;
            int denRes = d1 * d2;
            int mcd = CalcularMCD(Math.Abs(numRes), denRes);
            numRes /= mcd; denRes /= mcd;
            Console.WriteLine($"Resultado: {numRes}/{denRes}");
            Console.WriteLine();

            // ========== 10. String Length ==========
            Console.WriteLine("10. String Length");
            Console.Write("Escribe una palabra: ");
            string palabra = Console.ReadLine();
            Console.WriteLine($"Resultado: {palabra.Length}");
            Console.WriteLine();

            // ========== 11. Average of Four ==========
            Console.WriteLine("11. Average of Four");
            Console.Write("Numero 1: "); double nA = double.Parse(Console.ReadLine());
            Console.Write("Numero 2: "); double nB = double.Parse(Console.ReadLine());
            Console.Write("Numero 3: "); double nC = double.Parse(Console.ReadLine());
            Console.Write("Numero 4: "); double nD = double.Parse(Console.ReadLine());
            double promedio = (nA + nB + nC + nD) / 4;
            Console.WriteLine($"Resultado: {promedio}");
            Console.WriteLine();

            // ========== 12. Smallest of Five ==========
            Console.WriteLine("12. Smallest of Five");
            int menor = int.MaxValue;
            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Numero {i}: ");
                int num = int.Parse(Console.ReadLine());
                if (num < menor) menor = num;
            }
            Console.WriteLine($"Resultado: {menor}");
            Console.WriteLine();

            // ========== 13. Vowel Counter ==========
            Console.WriteLine("13. Vowel Counter");
            Console.Write("Escribe una palabra: ");
            string texto = Console.ReadLine().ToLower();
            int vocales = 0;
            foreach (char c in texto)
            {
                if ("aeiou".Contains(c)) vocales++;
            }
            Console.WriteLine($"Resultado: {vocales}");
            Console.WriteLine();

            // ========== 14. Factorial Finder ==========
            Console.WriteLine("14. Factorial Finder");
            Console.Write("Ingresa un numero: ");
            int numFac = int.Parse(Console.ReadLine());
            long factorial = 1;
            for (int i = 2; i <= numFac; i++) factorial *= i;
            Console.WriteLine($"Resultado: {factorial}");
            Console.WriteLine();

            // ========== 15. InRange Validator ==========
            Console.WriteLine("15. InRange Validator");
            Console.Write("Ingresa un numero: ");
            int numRango = int.Parse(Console.ReadLine());
            if (numRango >= 10 && numRango <= 20)
                Console.WriteLine("Resultado: Esta en el rango.");
            else
                Console.WriteLine("Resultado: Fuera del rango.");

            Console.WriteLine("\n=== Fin del programa ===");
        }

        static int CalcularMCD(int a, int b) => b == 0 ? a : CalcularMCD(b, a % b);
    }
}