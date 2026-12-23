using System;
using System.Text;

namespace Lab6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("1) Автоматичне виправлення: коло з від'ємним радіусом");
            TCircle c1;
            try
            {
                c1 = new TCircle(-5);
            }
            catch (NegativeRadiusException e)
            {
                Console.WriteLine("Помилка: " + e.Message);
                Console.WriteLine("Виправляємо автоматично: беремо модуль " + Math.Abs(e.Value));
                c1 = new TCircle(Math.Abs(e.Value));
            }
            Console.WriteLine(c1);
            Console.WriteLine();

            Console.WriteLine("2) Автоматичне виправлення: віднімання більшого кола від меншого");
            TCircle c2 = new TCircle(8);
            TCircle diff;
            try
            {
                diff = c1 - c2;
            }
            catch (BadSubtractionException e)
            {
                Console.WriteLine("Помилка: " + e.Message);
                Console.WriteLine("Виправляємо автоматично: віднімаємо навпаки");
                diff = c2 - c1;
            }
            Console.WriteLine("Різниця: " + diff);
            Console.WriteLine();

            Console.WriteLine("3) Перехоплення через базовий клас CircleException");
            try
            {
                TCylinder z = new TCylinder(2, -4);
                Console.WriteLine(z);
            }
            catch (CircleException e)
            {
                Console.WriteLine("Перехоплено " + e.GetType().Name + ": " + e.Message);
            }
            Console.WriteLine();

            Console.WriteLine("4) Перепитуємо користувача: введіть радіус і висоту циліндра");
            TCylinder z4 = new TCylinder();
            bool ok = false;
            while (!ok)
            {
                try
                {
                    z4.Input();
                    ok = true;
                }
                catch (NegativeRadiusException e)
                {
                    Console.WriteLine("Помилка: " + e.Message + ". Введіть ще раз.");
                }
                catch (NegativeHeightException e)
                {
                    Console.WriteLine("Помилка: " + e.Message + ". Введіть ще раз.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: потрібно ввести число. Введіть ще раз.");
                }
            }
            z4.Output();

            Console.ReadKey();
        }
    }
}
