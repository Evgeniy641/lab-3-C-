using System;
using System.IO;
using System.Xml.Serialization;

namespace MatrixProject
{
    [Serializable]
    public struct LuggageItem
    {
        public string Name;
        public double Weight;

        public LuggageItem(string name, double weight)
        {
            Name = name;
            Weight = weight;
        }
    }

    [Serializable]
    public class PassengerInfo
    {
        public LuggageItem[] Items;
    }

    public static class FileOperations
    {
        // ========== ЗАДАНИЕ 4 ==========
        public static void CreateBinaryFile(string filename, int count)
        {
            int[] staticNumbers = { 5, -3, 8, -7, 2, -9, 4, -1, 6, -5, 3, -11, 7, -13, 1 };

            using (BinaryWriter writer = new BinaryWriter(File.Create(filename)))
            {
                for (int i = 0; i < Math.Min(count, staticNumbers.Length); i++)
                    writer.Write(staticNumbers[i]);
            }

            Console.WriteLine($"Создан бинарный файл '{filename}' со статичными числами");
        }

        public static long GetOddNegativeProduct(string filename)
        {
            long product = 1;
            bool found = false;

            using (BinaryReader reader = new BinaryReader(File.OpenRead(filename)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    int num = reader.ReadInt32();
                    if (num < 0 && num % 2 != 0)
                    {
                        product *= num;
                        found = true;
                    }
                }
            }

            return found ? product : 0;
        }

        // ========== ЗАДАНИЕ 5 ==========
        public static void CreatePassengerFile(string filename, int passengerCount)
        {
            PassengerInfo[] passengers = new PassengerInfo[5];

            passengers[0] = new PassengerInfo();
            passengers[0].Items = new LuggageItem[1];
            passengers[0].Items[0] = new LuggageItem("Чемодан", 15.5);

            passengers[1] = new PassengerInfo();
            passengers[1].Items = new LuggageItem[3];
            passengers[1].Items[0] = new LuggageItem("Сумка", 8.2);
            passengers[1].Items[1] = new LuggageItem("Рюкзак", 5.7);
            passengers[1].Items[2] = new LuggageItem("Пакет", 2.3);

            passengers[2] = new PassengerInfo();
            passengers[2].Items = new LuggageItem[2];
            passengers[2].Items[0] = new LuggageItem("Чемодан", 20.1);
            passengers[2].Items[1] = new LuggageItem("Коробка", 12.8);

            passengers[3] = new PassengerInfo();
            passengers[3].Items = new LuggageItem[4];
            passengers[3].Items[0] = new LuggageItem("Сумка", 7.5);
            passengers[3].Items[1] = new LuggageItem("Рюкзак", 6.3);
            passengers[3].Items[2] = new LuggageItem("Пакет", 1.8);
            passengers[3].Items[3] = new LuggageItem("Коробка", 18.2);

            passengers[4] = new PassengerInfo();
            passengers[4].Items = new LuggageItem[1];
            passengers[4].Items[0] = new LuggageItem("Чемодан", 22.0);

            XmlSerializer serializer = new XmlSerializer(typeof(PassengerInfo[]));
            using (FileStream fs = File.Create(filename))
                serializer.Serialize(fs, passengers);

            Console.WriteLine($"Создан XML файл '{filename}' со статичными данными 5 пассажиров");
        }

        public static void AnalyzePassengers(string filename, out int moreThanTwo, out int aboveAverage)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(PassengerInfo[]));
            PassengerInfo[] passengers;

            using (FileStream fs = File.OpenRead(filename))
                passengers = (PassengerInfo[])serializer.Deserialize(fs);

            double avg = 0;
            foreach (var p in passengers)
                avg += p.Items.Length;
            avg /= passengers.Length;

            moreThanTwo = 0;
            aboveAverage = 0;

            foreach (var p in passengers)
            {
                if (p.Items.Length > 2) moreThanTwo++;
                if (p.Items.Length > avg) aboveAverage++;
            }
        }

        // ========== ЗАДАНИЕ 6 ==========
        public static void CreateTextFileOnePerLine(string filename, int count)
        {
            int[] staticNumbers = { 2, -4, 6, -8, 10, -12, 14, -16, 18, -20, 22, -24 };

            using (StreamWriter writer = new StreamWriter(filename))
            {
                for (int i = 0; i < Math.Min(count, staticNumbers.Length); i++)
                    writer.WriteLine(staticNumbers[i]);
            }

            Console.WriteLine($"Создан текстовый файл '{filename}' со статичными числами");
        }

        public static long GetSumOfSquares(string filename)
        {
            long sum = 0;

            using (StreamReader reader = new StreamReader(filename))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line, out int num))
                        sum += num * num;
                }
            }

            return sum;
        }

        // ========== ЗАДАНИЕ 7 ==========
        public static void CreateTextFileMultiplePerLine(string filename, int lines, int numbersPerLine)
        {
            int[,] staticNumbers = {
                { 1, -2, 3, -4 },
                { 5, -6, 7, -8 },
                { 9, -10, 11, -12 },
                { 13, -14, 15, -16 },
                { 17, -18, 19, -20 }
            };

            using (StreamWriter writer = new StreamWriter(filename))
            {
                for (int i = 0; i < Math.Min(lines, staticNumbers.GetLength(0)); i++)
                {
                    for (int j = 0; j < Math.Min(numbersPerLine, staticNumbers.GetLength(1)); j++)
                    {
                        writer.Write(staticNumbers[i, j]);
                        if (j < numbersPerLine - 1) writer.Write(" ");
                    }
                    writer.WriteLine();
                }
            }

            Console.WriteLine($"Создан текстовый файл '{filename}' со статичными числами");
        }

        public static long GetProduct(string filename)
        {
            long product = 1;
            bool found = false;

            using (StreamReader reader = new StreamReader(filename))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split(' ');
                    foreach (string part in parts)
                    {
                        if (int.TryParse(part, out int num))
                        {
                            product *= num;
                            found = true;
                        }
                    }
                }
            }

            return found ? product : 0;
        }

        // ========== ЗАДАНИЕ 8 ==========
        public static void CreateTextFile(string filename)
        {
            string[] lines = {
                "Кот",
                "Собака бежит",
                "Птица летит высоко",
                "Рыба",
                "Солнце светит ярко",
                "Дом",
                "Машина едет быстро",
                "Книга",
                "Цветок растет в саду",
                "Вода течет"
            };

            File.WriteAllLines(filename, lines);
            Console.WriteLine($"Создан текстовый файл '{filename}' со статичным текстом");
        }

        public static void CopyLinesByLength(string source, string dest, int length)
        {
            int copiedCount = 0;

            using (StreamReader reader = new StreamReader(source))
            using (StreamWriter writer = new StreamWriter(dest))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Length == length)
                    {
                        writer.WriteLine(line);
                        copiedCount++;
                    }
                }
            }

            Console.WriteLine($"Скопировано {copiedCount} строк длиной {length} символов");
        }
    }
}