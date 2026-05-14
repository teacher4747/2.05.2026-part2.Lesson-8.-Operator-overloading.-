using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _2._05._2026__part2_
{
    public class Matrix
    {
        private double[,] data;
        private int rows;
        private int cols;

        // Конструктор
        public Matrix(int rows, int cols)
        {
            this.rows = rows;
            this.cols = cols;
            data = new double[rows, cols];
        }

        // Индексатор
        public double this[int i, int j]
        {
            get { return data[i, j]; }
            set { data[i, j] = value; }
        }

        // Умножение матрицы на матрицу
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.cols != b.rows)
                throw new ArgumentException("Число столбцов первой матрицы должно равняться числу строк второй.");
            Matrix result = new Matrix(a.rows, b.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < b.cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.cols; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        // Умножение матрицы на число
        public static Matrix operator *(Matrix m, double scalar)
        {
            Matrix result = new Matrix(m.rows, m.cols);
            for (int i = 0; i < m.rows; i++)
                for (int j = 0; j < m.cols; j++)
                    result[i, j] = m[i, j] * scalar;
            return result;
        }

        // Умножение числа на матрицу 
        public static Matrix operator *(double scalar, Matrix m)
        {
            return m * scalar;
        }

        // Сложение матриц
        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a.rows != b.rows || a.cols != b.cols)
                throw new ArgumentException("Матрицы должны быть одинакового размера.");
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] + b[i, j];
            return result;
        }

        // Вычитание матриц
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a.rows != b.rows || a.cols != b.cols)
                throw new ArgumentException("Матрицы должны быть одинакового размера.");
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] - b[i, j];
            return result;
        }

        // Сложение матрицы и числа (прибавляем число к каждому элементу)
        public static Matrix operator +(Matrix m, double scalar)
        {
            Matrix result = new Matrix(m.rows, m.cols);
            for (int i = 0; i < m.rows; i++)
                for (int j = 0; j < m.cols; j++)
                    result[i, j] = m[i, j] + scalar;
            return result;
        }

        public static Matrix operator +(double scalar, Matrix m)
        {
            return m + scalar;
        }

        // Вычитание числа из матрицы
        public static Matrix operator -(Matrix m, double scalar)
        {
            Matrix result = new Matrix(m.rows, m.cols);
            for (int i = 0; i < m.rows; i++)
                for (int j = 0; j < m.cols; j++)
                    result[i, j] = m[i, j] - scalar;
            return result;
        }

        public static Matrix operator -(double scalar, Matrix m)
        {
            Matrix result = new Matrix(m.rows, m.cols);
            for (int i = 0; i < m.rows; i++)
                for (int j = 0; j < m.cols; j++)
                    result[i, j] = scalar - m[i, j];
            return result;
        }

        // Сравнение матриц (по сумме элементов)
        private double Sum()
        {
            double s = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    s += data[i, j];
            return s;
        }

        public static bool operator >(Matrix a, Matrix b)
        {
            return a.Sum() > b.Sum();
        }

        public static bool operator <(Matrix a, Matrix b)
        {
            return a.Sum() < b.Sum();
        }

        // Вывод матрицы
        public void Print()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write($"{data[i, j],8:F2}");
                Console.WriteLine();
            }
        }

        public int Rows { get { return rows; } }
        public int Cols { get { return cols; } }
    }
}