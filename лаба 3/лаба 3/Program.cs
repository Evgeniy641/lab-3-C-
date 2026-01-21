using System;

namespace MatrixProject
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== ВЫПОЛНЕНИЕ ВСЕХ ЗАДАНИЙ 1-8 ===\n");

            // ========== ЗАДАНИЕ 1 ==========
            Console.WriteLine("========== ЗАДАНИЕ 1: СОЗДАНИЕ ТРЕХ МАССИВОВ ==========\n");

            Console.WriteLine("1. ПЕРВЫЙ МАССИВ: ввод с клавиатуры по столбцам снизу вверх");
            Console.Write("Введите количество строк (n): ");
            int n1 = int.Parse(Console.ReadLine());
            Console.Write("Введите количество столбцов (m): ");
            int m1 = int.Parse(Console.ReadLine());

            Matrix array1 = new Matrix(n1, m1);
            Console.WriteLine("\nПервый массив:");
            Console.WriteLine(array1);

            Console.WriteLine("\n2. ВТОРОЙ МАССИВ: квадратная матрица со специальным заполнением");
            Console.Write("Введите размер квадратной матрицы (n): ");
            int n2 = int.Parse(Console.ReadLine());

            Matrix array2 = new Matrix(n2, true);
            Console.WriteLine("\nВторой массив:");
            Console.WriteLine(array2);

            Console.WriteLine("\n3. ТРЕТИЙ МАССИВ: зигзагообразное заполнение до побочной диагонали");
            Console.WriteLine("Пример для n=5:");
            Matrix example5x5 = new Matrix(5);
            Console.WriteLine(example5x5);

            Console.Write("Теперь введите свой размер: ");
            int n3 = int.Parse(Console.ReadLine());
            Matrix array3 = new Matrix(n3);
            Console.WriteLine("\nТретий массив (размер " + n3 + "x" + n3 + "):");
            Console.WriteLine(array3);

            // ========== ЗАДАНИЕ 2 ==========
            Console.WriteLine("\n========== ЗАДАНИЕ 2: ПОИСК МИНИМАЛЬНОГО ПОВТОРЯЮЩЕГОСЯ ЭЛЕМЕНТА ==========");

            double minRepeating = array1.FindMinRepeatingElement();
            if (double.IsNaN(minRepeating))
            {
                Console.WriteLine("В первом массиве нет повторяющихся элементов");
            }
            else
            {
                Console.WriteLine($"Минимальный повторяющийся элемент в первом массиве: {minRepeating:F2}");
            }

            // ========== ЗАДАНИЕ 3 ==========
            Console.WriteLine("\n========== ЗАДАНИЕ 3: ВЫЧИСЛЕНИЕ МАТРИЧНОГО ВЫРАЖЕНИЯ ==========");
            Console.WriteLine("Вычисляем выражение: A + 2*B - 3*C^T\n");

            Console.WriteLine("Создаем три квадратные матрицы 3x3 для вычисления:");

            Matrix A = CreateMatrixA();
            Matrix B = CreateMatrixB();
            Matrix C = CreateMatrixC();

            Console.WriteLine("\nМатрица A:");
            Console.WriteLine(A);

            Console.WriteLine("\nМатрица B:");
            Console.WriteLine(B);

            Console.WriteLine("\nМатрица C:");
            Console.WriteLine(C);

            Console.WriteLine("\nМатрица C^T (транспонированная):");
            Console.WriteLine(C.Transpose());

            Console.WriteLine("\nВычисляем выражение: A + 2*B - 3*C^T");
            Matrix result = A + (2 * B) - (3 * C.Transpose());

            Console.WriteLine("\nРезультат выражения A + 2*B - 3*C^T:");
            Console.WriteLine(result);

            // ========== ЗАДАНИЯ 4-8 ==========
            ExecuteFileTasks();

            Console.WriteLine("\n=== ВСЕ ЗАДАНИЯ ВЫПОЛНЕНЫ ===");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static Matrix CreateMatrixA()
        {
            double[,] values = {
                { 1.0,  2.0,  3.0 },
                { 4.0,  5.0,  6.0 },
                { 7.0,  8.0,  9.0 }
            };
            return new Matrix(values);
        }

        static Matrix CreateMatrixB()
        {
            double[,] values = {
                { 2.0,  1.0,  0.0 },
                { 1.0,  3.0,  2.0 },
                { 0.0,  2.0,  4.0 }
            };
            return new Matrix(values);
        }

        static Matrix CreateMatrixC()
        {
            double[,] values = {
                { 1.0,  2.0,  4.0 },
                { 3.0,  5.0,  0.0 },
                { 6.0,  0.0,  0.0 }
            };
            return new Matrix(values);
        }

        static void ExecuteFileTasks()
        {
            Console.WriteLine("\n========== ЗАДАНИЯ 4-8: ОПЕРАЦИИ С ФАЙЛАМИ ==========\n");

            Console.WriteLine("ЗАДАНИЕ 4: Бинарный файл с числами");
            FileOperations.CreateBinaryFile("numbers.bin", 15);
            long product1 = FileOperations.GetOddNegativeProduct("numbers.bin");
            Console.WriteLine($"Произведение нечетных отрицательных компонент: {product1}\n");

            Console.WriteLine("ЗАДАНИЕ 5: XML файл с данными о багаже пассажиров");
            FileOperations.CreatePassengerFile("passengers.xml", 5);
            FileOperations.AnalyzePassengers("passengers.xml", out int moreThanTwo, out int aboveAverage);
            Console.WriteLine($"Пассажиров с более чем 2 единицами багажа: {moreThanTwo}");
            Console.WriteLine($"Пассажиров с количеством багажа выше среднего: {aboveAverage}\n");

            Console.WriteLine("ЗАДАНИЕ 6: Текстовый файл с числами по одному в строке");
            FileOperations.CreateTextFileOnePerLine("numbers1.txt", 12);
            long sumSquares = FileOperations.GetSumOfSquares("numbers1.txt");
            Console.WriteLine($"Сумма квадратов элементов: {sumSquares}\n");

            Console.WriteLine("ЗАДАНИЕ 7: Текстовый файл с несколькими числами в строке");
            FileOperations.CreateTextFileMultiplePerLine("numbers2.txt", 5, 4);
            long product2 = FileOperations.GetProduct("numbers2.txt");
            Console.WriteLine($"Произведение всех элементов: {product2}\n");

            Console.WriteLine("ЗАДАНИЕ 8: Работа с текстовым файлом");
            FileOperations.CreateTextFile("text.txt");

            Console.Write("Введите длину строк для копирования (например, 18): ");
            int length = int.Parse(Console.ReadLine());

            FileOperations.CopyLinesByLength("text.txt", "filtered.txt", length);

            Console.WriteLine("\nСодержимое файла filtered.txt:");
            if (System.IO.File.Exists("filtered.txt"))
            {
                string[] filteredLines = System.IO.File.ReadAllLines("filtered.txt");
                foreach (string line in filteredLines)
                {
                    Console.WriteLine($"  \"{line}\"");
                }
            }
        }

        static void PrintMatrixForOnlineCalculator(Matrix matrix)
        {
            int rows = matrix.GetData().GetLength(0);
            int cols = matrix.GetData().GetLength(1);

            Console.Write("[");
            for (int i = 0; i < rows; i++)
            {
                Console.Write("[");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix.GetElement(i, j).ToString("F1"));
                    if (j < cols - 1) Console.Write(", ");
                }
                Console.Write("]");
                if (i < rows - 1) Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }
}