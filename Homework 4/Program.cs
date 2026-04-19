namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            //С помощью цикла for (или while) выведите первые 10 чисел Фиббоначи(см.Задание из 3 урока)
            int n = 10; // количество чисел
            int[] fibonacci = new int[n];
            fibonacci[0] = 0;
            fibonacci[1] = 1;
            for (int i = 2; i < n; i++)
            {
                fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
            }
            Console.WriteLine(string.Join(", ", fibonacci));



            // Задание 2
            //Используя цикл for, выведите все чётные числа от 2 до 20
            for (int i = 2; i < 20; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }

            //Задание 3
            //С помощью вложенных циклов for выведите таблицу умножения от 1 до 5. Каждая строка таблицы должна быть выведена в отдельной строке.
            for (int factor1 = 1; factor1 < 5; factor1++)
            {
                for (int factor2 = 1; factor2 <= 10; factor2++)
                {
                    Console.WriteLine($"{factor1} * {factor2} = {factor1 * factor2}");
                }
            }

            //Задание 4
            //Дана строка string password = “qwerty”; Напишите программу для ввода пароля, которая считывает пользовательский ввод Console.ReadLine. Подсказка: используйте do-while
            string password = "qwerty";
            string inputPassword;
            do
            {
                Console.Write("Введите пароль: ");
                inputPassword = Console.ReadLine();
            }
            while (inputPassword != password);
            Console.WriteLine("Успех!");
        }
    }
}