using System;

namespace ResearchTeamApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Создание объекта и вывод краткой информации
            ResearchTeam team = new ResearchTeam();
            Console.WriteLine("1. Краткая информация (ToShortString):");
            Console.WriteLine(team.ToShortString());
            Console.WriteLine();

            // 2. Значения индексатора
            Console.WriteLine("2. Значения индексатора:");
            Console.WriteLine($"TimeFrame.Year: {team[TimeFrame.Year]}");
            Console.WriteLine($"TimeFrame.TwoYears: {team[TimeFrame.TwoYears]}");
            Console.WriteLine($"TimeFrame.Long: {team[TimeFrame.Long]}");
            Console.WriteLine();

            // 3. Присвоение значений всем свойствам и вывод через ToString()
            team.ResearchTopic = "Искусственный интеллект в медицине";
            team.Organization = "Технический университет";
            team.RegistrationNumber = 12345;
            team.Duration = TimeFrame.TwoYears;
            team.Papers = new Paper[]
            {
                new Paper("Первичный анализ данных",
                          new Person("Анна", "Петрова", new DateTime(1990, 5, 12)),
                          new DateTime(2021, 3, 15))
            };
            Console.WriteLine("3. Полная информация (ToString):");
            Console.WriteLine(team.ToString());

            // 4. Добавление публикаций через AddPapers
            team.AddPapers(
                new Paper("Нейросети для диагностики",
                          new Person("Олег", "Сидоров", new DateTime(1985, 11, 3)),
                          new DateTime(2023, 6, 20)),
                new Paper("Обзор методов машинного обучения",
                          new Person("Мария", "Орлова", new DateTime(1992, 2, 28)),
                          new DateTime(2022, 9, 1)),
                new Paper());
            Console.WriteLine("4. После добавления публикаций:");
            Console.WriteLine(team.ToString());

            // 5. Публикация с самой поздней датой выхода
            Console.WriteLine("5. Публикация с самой поздней датой выхода:");
            Console.WriteLine(team.LatestPaper);
            Console.WriteLine();

            // 6. Сравнение времени выполнения операций с массивами
            Console.WriteLine("6. Сравнение времени работы с массивами элементов типа Paper");
            Console.WriteLine("Введите число строк и число столбцов через разделители " +
                              "(допустимы пробел, запятая, точка с запятой, символ x), например: 100; 200");
            string input = Console.ReadLine();

            string[] parts = input.Split(new char[] { ' ', ',', ';', 'x' },
                                         StringSplitOptions.RemoveEmptyEntries);
            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);
            int total = nrow * ncolumn;

            // Выделение памяти и инициализация (вне измеряемых блоков)
            Paper[] oneDim = new Paper[total];
            Paper[,] rect = new Paper[nrow, ncolumn];
            Paper[][] jagged = new Paper[nrow][];

            for (int i = 0; i < total; i++)
            {
                oneDim[i] = new Paper();
            }

            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rect[i, j] = new Paper();
                }
            }

            for (int i = 0; i < nrow; i++)
            {
                jagged[i] = new Paper[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    jagged[i][j] = new Paper();
                }
            }

            // Одномерный массив
            int start = Environment.TickCount;
            for (int i = 0; i < oneDim.Length; i++)
            {
                oneDim[i].Title = "Новое название";
            }
            int timeOneDim = Environment.TickCount - start;

            // Двумерный прямоугольный массив
            start = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rect[i, j].Title = "Новое название";
                }
            }
            int timeRect = Environment.TickCount - start;

            // Двумерный ступенчатый массив
            start = Environment.TickCount;
            for (int i = 0; i < jagged.Length; i++)
            {
                for (int j = 0; j < jagged[i].Length; j++)
                {
                    jagged[i][j].Title = "Новое название";
                }
            }
            int timeJagged = Environment.TickCount - start;

            Console.WriteLine();
            Console.WriteLine($"Число строк nrow = {nrow}, число столбцов ncolumn = {ncolumn}");
            Console.WriteLine($"Одномерный массив: {timeOneDim} мс");
            Console.WriteLine($"Двумерный прямоугольный массив: {timeRect} мс");
            Console.WriteLine($"Двумерный ступенчатый массив: {timeJagged} мс");
        }
    }
}
