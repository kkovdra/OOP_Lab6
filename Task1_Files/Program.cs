using System;
using System.IO;
using System.Text;

namespace Lab6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            StreamWriter noFile;
            StreamWriter badData;
            StreamWriter overflow;
            try
            {
                noFile = new StreamWriter("no_file.txt");
                badData = new StreamWriter("bad_data.txt");
                overflow = new StreamWriter("overflow.txt");
            }
            catch (Exception)
            {
                Console.WriteLine("Помилка: не вдалося створити або перезаписати файли no_file.txt, bad_data.txt, overflow.txt. Програму завершено.");
                return;
            }

            long sum = 0;
            int count = 0;

            for (int i = 10; i <= 29; i++)
            {
                string fileName = i + ".txt";
                try
                {
                    int a;
                    int b;
                    using (StreamReader reader = new StreamReader(fileName))
                    {
                        a = int.Parse(reader.ReadLine());
                        b = int.Parse(reader.ReadLine());
                    }
                    try
                    {
                        int product = checked(a * b);
                        sum += product;
                        count++;
                        Console.WriteLine(fileName + ": " + a + " * " + b + " = " + product);
                    }
                    catch (OverflowException)
                    {
                        overflow.WriteLine(fileName);
                        Console.WriteLine(fileName + ": добуток не поміщається в int");
                    }
                }
                catch (FileNotFoundException)
                {
                    noFile.WriteLine(fileName);
                    Console.WriteLine(fileName + ": файлу немає");
                }
                catch (DirectoryNotFoundException)
                {
                    noFile.WriteLine(fileName);
                    Console.WriteLine(fileName + ": файлу немає");
                }
                catch (FormatException)
                {
                    badData.WriteLine(fileName);
                    Console.WriteLine(fileName + ": погані дані");
                }
                catch (OverflowException)
                {
                    badData.WriteLine(fileName);
                    Console.WriteLine(fileName + ": число не поміщається в int");
                }
                catch (ArgumentNullException)
                {
                    badData.WriteLine(fileName);
                    Console.WriteLine(fileName + ": у файлі менше двох рядків");
                }
                catch (UnauthorizedAccessException)
                {
                    noFile.WriteLine(fileName);
                    Console.WriteLine(fileName + ": файл неможливо відкрити");
                }
            }

            noFile.Close();
            badData.Close();
            overflow.Close();

            try
            {
                long check = sum / count;
                Console.WriteLine("Середнє арифметичне добутків = " + ((double)sum / count));
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Жодного добутку обчислити не вдалося");
            }

            Console.ReadKey();
        }
    }
}
