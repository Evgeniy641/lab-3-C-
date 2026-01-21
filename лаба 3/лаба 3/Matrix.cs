using System;
using System.Text;

namespace MatrixProject
{
    public class Matrix
    {
        // Единственное поле - двумерный массив
        private double[,] data;

        // Конструктор 1: Первый массив - ввод с клавиатуры по столбцам снизу вверх
        public Matrix(int n, int m)
        {
            data = new double[n, m];
            FillFromKeyboard(n, m);
        }

        // Конструктор 2: Второй массив - специальное заполнение квадратной матрицы
        public Matrix(int n, bool isSecondArray)
        {
            data = new double[n, n];
            FillSpecialSquareMatrix(n);
        }

        // Конструктор 3: Третий массив - зигзагообразное заполнение как для n=5
        public Matrix(int n)
        {
            data = new double[n, n];
            FillZigZagLikePhoto(n);
        }

        // Конструктор 4: Из существующего массива (для операторов)
        public Matrix(double[,] array)
        {
            data = (double[,])array.Clone();
        }

        // Метод 1: Заполнение с клавиатуры по столбцам снизу вверх
        private void FillFromKeyboard(int n, int m)
        {
            Console.WriteLine($"\nЗаполнение массива {n}x{m} с клавиатуры (по столбцам снизу вверх):");

            for (int col = 0; col < m; col++)
            {
                Console.WriteLine($"Столбец {col + 1}:");
                for (int row = n - 1; row >= 0; row--)
                {
                    Console.Write($"  Элемент [{row},{col}]: ");
                    string input = Console.ReadLine();

                    if (!double.TryParse(input, out double value))
                    {
                        Console.WriteLine("Ошибка ввода. Введите число.");
                        row++;
                        continue;
                    }

                    data[row, col] = value;
                }
            }
        }

        // Метод 2: Специальное заполнение квадратной матрицы
        private void FillSpecialSquareMatrix(int n)
        {
            Random rand = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (j > i)
                    {
                        data[i, j] = rand.NextDouble() * (45.675 - (-4.5)) + (-4.5);
                    }
                    else
                    {
                        data[i, j] = rand.NextDouble() * (100 - (-100)) + (-100);
                    }
                }
            }
        }

        // Метод 3: Зигзагообразное заполнение включая побочную диагональ
        private void FillZigZagLikePhoto(int n)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    data[i, j] = 0;
                }
            }

            int currentNumber = 1;

            for (int diag = 0; diag < 2 * n - 1; diag++)
            {
                if (diag % 2 == 0)
                {
                    for (int row = Math.Min(diag, n - 1); row >= 0; row--)
                    {
                        int col = diag - row;
                        if (col >= 0 && col < n && row + col <= n - 1)
                        {
                            data[row, col] = currentNumber++;
                        }
                    }
                }
                else
                {
                    for (int row = 0; row <= Math.Min(diag, n - 1); row++)
                    {
                        int col = diag - row;
                        if (col >= 0 && col < n && row + col <= n - 1)
                        {
                            data[row, col] = currentNumber++;
                        }
                    }
                }
            }
        }

        // Задание 2: Поиск минимального повторяющегося элемента
        public double FindMinRepeatingElement()
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            var elementCounts = new System.Collections.Generic.Dictionary<double, int>();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double value = data[i, j];
                    if (elementCounts.ContainsKey(value))
                    {
                        elementCounts[value]++;
                    }
                    else
                    {
                        elementCounts[value] = 1;
                    }
                }
            }

            double minRepeating = double.MaxValue;
            bool found = false;

            foreach (var pair in elementCounts)
            {
                if (pair.Value > 1 && pair.Key < minRepeating)
                {
                    minRepeating = pair.Key;
                    found = true;
                }
            }

            return found ? minRepeating : double.NaN;
        }

        // Задание 3: Перегрузка операторов для матричных операций

        // Сложение матриц
        public static Matrix operator +(Matrix a, Matrix b)
        {
            int rows = a.data.GetLength(0);
            int cols = a.data.GetLength(1);

            if (rows != b.data.GetLength(0) || cols != b.data.GetLength(1))
            {
                throw new ArgumentException("Матрицы должны быть одного размера для сложения");
            }

            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = a.data[i, j] + b.data[i, j];
                }
            }

            return new Matrix(result);
        }

        // Вычитание матриц
        public static Matrix operator -(Matrix a, Matrix b)
        {
            int rows = a.data.GetLength(0);
            int cols = a.data.GetLength(1);

            if (rows != b.data.GetLength(0) || cols != b.data.GetLength(1))
            {
                throw new ArgumentException("Матрицы должны быть одного размера для вычитания");
            }

            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = a.data[i, j] - b.data[i, j];
                }
            }

            return new Matrix(result);
        }

        // Умножение матрицы на скаляр
        public static Matrix operator *(Matrix matrix, double scalar)
        {
            int rows = matrix.data.GetLength(0);
            int cols = matrix.data.GetLength(1);

            double[,] result = new double[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix.data[i, j] * scalar;
                }
            }

            return new Matrix(result);
        }

        // Умножение скаляра на матрицу
        public static Matrix operator *(double scalar, Matrix matrix)
        {
            return matrix * scalar;
        }

        // Транспонирование матрицы
        public Matrix Transpose()
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            double[,] transposed = new double[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    transposed[j, i] = data[i, j];
                }
            }

            return new Matrix(transposed);
        }

        // Перегрузка ToString() для форматированного вывода
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (data[i, j] == Math.Truncate(data[i, j]))
                    {
                        sb.AppendFormat("{0,4:F0}", data[i, j]);
                    }
                    else
                    {
                        sb.AppendFormat("{0,8:F2}", data[i, j]);
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        // Метод для получения элемента матрицы
        public double GetElement(int row, int col)
        {
            return data[row, col];
        }

        // Метод для получения копии данных матрицы
        public double[,] GetData()
        {
            return (double[,])data.Clone();
        }
    }
}