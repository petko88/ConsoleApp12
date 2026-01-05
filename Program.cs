using System;

namespace BaseConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Конвертор на бройни системи ---");
            Console.WriteLine("1. От 10-тична към друга (2-16)");
            Console.WriteLine("2. От друга (2-16) към 10-тична");
            Console.Write("Избор (1 или 2): ");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                Console.Write("Въведи число в 10-тична система: ");
                int number = int.Parse(Console.ReadLine());
                Console.Write("Към коя бройна система (основа): ");
                int targetBase = int.Parse(Console.ReadLine());

                string result = DecimalToOther(number, targetBase);
                Console.WriteLine($"Резултат: {result}");
            }
            else if (choice == 2)
            {
                Console.Write("Въведи числото: ");
                string numberStr = Console.ReadLine().ToUpper();
                Console.Write("От коя бройна система е (основа): ");
                int sourceBase = int.Parse(Console.ReadLine());

                long result = OtherToDecimal(numberStr, sourceBase);
                Console.WriteLine($"Резултат в 10-тична: {result}");
            }
            else
            {
                Console.WriteLine("Невалиден избор!");
            }
        }

        // Метод за превръщане от 10-тична в друга
        static string DecimalToOther(int n, int b)
        {
            string res = "";
            string digits = "0123456789ABCDEF";

            if (n == 0) return "0";

            while (n > 0)
            {
                int remainder = n % b;
                res = digits[remainder] + res; // Добавяме отпред
                n /= b;
            }
            return res;
        }

        // Метод за превръщане от друга в 10-тична
        static long OtherToDecimal(string n, int b)
        {
            long res = 0;
            string digits = "0123456789ABCDEF";
            int power = 0;

            // Тръгваме от последната цифра към първата
            for (int i = n.Length - 1; i >= 0; i--)
            {
                int digitValue = digits.IndexOf(n[i]);
                res += digitValue * (long)Math.Pow(b, power);
                power++;
            }
            return res;
        }
    }
}