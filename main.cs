using System;
using System.Globalization;

namespace TeamProjectVar3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Создание объекта ResearchTeam и вывод через ToShortString()
            ResearchTeam team = new ResearchTeam();
            Console.WriteLine("Исходное состояние (ToShortString):");
            Console.WriteLine(team.ToShortString());
            Console.WriteLine();

            // 2. Значения индексатора для TimeFrame.Year, TimeFrame.TwoYears, TimeFrame.Long
            Console.WriteLine("Значения индексатора:");
            Console.WriteLine($"TimeFrame.Year:     {team[TimeFrame.Year]}");
            Console.WriteLine($"TimeFrame.TwoYears: {team[TimeFrame.TwoYears]}");
            Console.WriteLine($"TimeFrame.Long:     {team[TimeFrame.Long]}");
            Console.WriteLine();

            // 3. Присваивание значений всем свойствам ResearchTeam и вывод через ToString()
            team.ResearchTopic = "Машинное обучение в биоинформатике";
            team.Organization = "НИИ Вычислительной биологии";
            team.RegistrationNumber = 1042;
            team.Duration = TimeFrame.Long;
            team.Papers = new[]
            {
                new Paper(
                    "Анализ геномных последовательностей",
                    new Person("Анна", "Смирнова", new DateTime(1992, 5, 14)),
                    new DateTime(2023, 11, 20)
                )
            };

            Console.WriteLine("После присваивания всех свойств (ToString):");
            Console.WriteLine(team.ToString());

            // 4. Добавление публикаций через AddPapers и повторный вывод
            Paper paper1 = new Paper(
                "Глубокое обучение для предсказания структур белков",
                new Person("Дмитрий", "Волков", new DateTime(1988, 3, 9)),
                new DateTime(2025, 2, 15)
            );
            Paper paper2 = new Paper(
                "Оптимизация трансформеров на CPU",
                new Person("Елена", "Козлова", new DateTime(1995, 9, 27)),
                new DateTime(2024, 7, 1)
            );

            team.AddPapers(paper1, paper2);

            Console.WriteLine("После вызова AddPapers (ToString):");
            Console.WriteLine(team.ToString());

            // 5. Публикация с самой поздней датой выхода
            Console.WriteLine("Публикация с самой поздней датой выхода (LatestPaper):");
            Console.WriteLine(team.LatestPaper != null ? team.LatestPaper.ToString() : "(нет публикаций)");
            Console.WriteLine();

            // 6. Сравнение времени выполнения операций с массивами типа Paper
            Console.Write("Введите число строк и столбцов (разделители: пробел, запятая, точка с запятой, ';', '/'): ");
            string input = Console.ReadLine() ?? string.Empty;

            char[] separators = { ' ', ',', ';', '/', '|' };
            string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            int nrow = int.Parse(parts[0], CultureInfo.InvariantCulture);
            int ncolumn = int.Parse(parts[1], CultureInfo.InvariantCulture);
            int totalElements = nrow * ncolumn;

            // Распределение памяти
            Paper[] oneDim = new Paper[totalElements];
            Paper[,] twoDimRect = new Paper[nrow, ncolumn];
            Paper[][] twoDimJagged = new Paper[nrow][];
            for (int i = 0; i < nrow; i++)
            {
                twoDimJagged[i] = new Paper[ncolumn];
            }

            // Инициализация элементов конструктором без параметров
            for (int i = 0; i < totalElements; i++)
            {
                oneDim[i] = new Paper();
            }

            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    twoDimRect[i, j] = new Paper();
                    twoDimJagged[i][j] = new Paper();
                }
            }

            // Измерение времени операций с одномерным массивом
            int startOneDim = Environment.TickCount;
            for (int i = 0; i < totalElements; i++)
            {
                oneDim[i].Title = "1D";
            }
            int timeOneDim = Environment.TickCount - startOneDim;

            // Измерение времени операций с двумерным прямоугольным массивом
            int startRect = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    twoDimRect[i, j].Title = "2D_RECT";
                }
            }
            int timeRect = Environment.TickCount - startRect;

            // Измерение времени операций с двумерным ступенчатым массивом
            int startJagged = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    twoDimJagged[i][j].Title = "2D_JAGGED";
                }
            }
            int timeJagged = Environment.TickCount - startJagged;

            Console.WriteLine();
            Console.WriteLine($"nrow = {nrow}, ncolumn = {ncolumn} (всего элементов: {totalElements})");
            Console.WriteLine($"Время операции для одномерного массива (Paper[]):              {timeOneDim} мс");
            Console.WriteLine($"Время операции для двумерного прямоугольного массива (Paper[,]): {timeRect} мс");
            Console.WriteLine($"Время операции для двумерного ступенчатого массива (Paper[][]): {timeJagged} мс");
        }
    }
}