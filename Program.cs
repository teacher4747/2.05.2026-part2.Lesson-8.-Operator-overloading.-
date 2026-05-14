using System;

namespace _2._05._2026__part2_
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Практическая работа №3: ===\n");

            // ---------- Вариант 1: Абитуриент ----------
            Console.WriteLine("---  Абитуриент и поступление ---");
            Applicant[] applicants = new Applicant[3];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nВведите данные абитуриента {i + 1}:");
                Console.Write("ФИО: ");
                string name = Console.ReadLine();
                Console.Write("Средний балл аттестата: ");
                double grade = double.Parse(Console.ReadLine());
                Console.Write("Баллы за личные достижения: ");
                int achievements = int.Parse(Console.ReadLine());
                Console.Write("Дата подачи документов (дд.мм.гггг): ");
                DateTime date = DateTime.Parse(Console.ReadLine());
                applicants[i] = new Applicant(name, grade, achievements, date);
            }

            Console.WriteLine("\nРезультаты сравнения абитуриентов (по успеваемости):");
            for (int i = 0; i < 2; i++)
            {
                if (applicants[i] > applicants[i + 1])
                    Console.WriteLine($"{applicants[i].FullName} лучше, чем {applicants[i + 1].FullName}");
                else if (applicants[i] < applicants[i + 1])
                    Console.WriteLine($"{applicants[i + 1].FullName} лучше, чем {applicants[i].FullName}");
                else
                    Console.WriteLine($"{applicants[i].FullName} и {applicants[i + 1].FullName} равны");
            }

            Console.WriteLine($"\nПроходной балл: {Admission.PassingScore}");
            foreach (var a in applicants)
            {
                bool passed = Admission.CheckPassing(a);
                Console.WriteLine($"{a.FullName}: {(passed ? "ПРОШЁЛ" : "НЕ ПРОШЁЛ")}");
            }

            // ---------- Вариант 2: Вклад и Кредит ----------
            Console.WriteLine("\n---  Вклад и Кредит ---");
            Deposit deposit = new Deposit("Иванов И.И.", 10000);
            Console.WriteLine($"До увеличения: {deposit}");
            deposit++;
            Console.WriteLine($"После начисления процентов (++): {deposit}");
            Console.WriteLine($"Процентная ставка по вкладам: {Deposit.GetInterestRate() * 100}%");

            Credit credit = new Credit("Петров П.П.", 50000);
            Console.WriteLine($"\nДо оплаты: {credit}");
            credit = credit - 10000;
            Console.WriteLine($"После оплаты 10000 (-): {credit}");
            Console.WriteLine($"Процентная ставка по кредитам: {Credit.GetInterestRate() * 100}%");

            // ---------- Матрица ----------
            Console.WriteLine("\n--- Класс Матрица  ---");
            // Ввод размеров и элементов матриц
            Console.Write("Введите количество строк и столбцов матрицы A (через пробел): ");
            string[] sizes = Console.ReadLine().Split();
            int rowsA = int.Parse(sizes[0]);
            int colsA = int.Parse(sizes[1]);
            Matrix A = new Matrix(rowsA, colsA);
            Console.WriteLine("Введите элементы матрицы A построчно (числа через пробел):");
            for (int i = 0; i < rowsA; i++)
            {
                string[] row = Console.ReadLine().Split();
                for (int j = 0; j < colsA; j++)
                    A[i, j] = double.Parse(row[j]);
            }

            Console.Write("Введите количество строк и столбцов матрицы B (через пробел): ");
            sizes = Console.ReadLine().Split();
            int rowsB = int.Parse(sizes[0]);
            int colsB = int.Parse(sizes[1]);
            Matrix B = new Matrix(rowsB, colsB);
            Console.WriteLine("Введите элементы матрицы B построчно:");
            for (int i = 0; i < rowsB; i++)
            {
                string[] row = Console.ReadLine().Split();
                for (int j = 0; j < colsB; j++)
                    B[i, j] = double.Parse(row[j]);
            }

            Console.WriteLine("\nМатрица A:");
            A.Print();
            Console.WriteLine("Матрица B:");
            B.Print();

            // Демонстрация операций
            if (colsA == rowsB)
            {
                Matrix C = A * B;
                Console.WriteLine("A * B =");
                C.Print();
            }
            else
                Console.WriteLine("Умножение невозможно: число столбцов A != числу строк B");

            Console.Write("Введите число для операций с матрицей: ");
            double scalar = double.Parse(Console.ReadLine());
            Matrix D = A + scalar;
            Console.WriteLine($"A + {scalar} =");
            D.Print();

            Matrix E = A - scalar;
            Console.WriteLine($"A - {scalar} =");
            E.Print();

            if (rowsA == rowsB && colsA == colsB)
            {
                Matrix F = A + B;
                Console.WriteLine("A + B =");
                F.Print();

                Matrix G = A - B;
                Console.WriteLine("A - B =");
                G.Print();
            }
            else
                Console.WriteLine("Сложение/вычитание невозможно: размеры матриц не совпадают.");

            
            if (A > B)
                Console.WriteLine("Сумма элементов матрицы A больше суммы B");
            else if (A < B)
                Console.WriteLine("Сумма элементов матрицы B больше суммы A");
            else
                Console.WriteLine("Суммы элементов равны");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}