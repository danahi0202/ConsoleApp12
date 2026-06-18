using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Завдання 1");
        Task1();

        Console.WriteLine("\nЗавдання 2");
        Task2();

        Console.WriteLine("\nЗавдання 3");
        Task3();
    }

    static void Task1()
    {
        int[] A = new int[5];
        double[,] B = new double[3, 4];
        Random rnd = new Random();

        Console.WriteLine("Введіть 5 чисел для масиву A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"A[{i}] = ");
            A[i] = int.Parse(Console.ReadLine());
        }

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
                B[i, j] = Math.Round(rnd.NextDouble() * 100, 2);

        Console.WriteLine("\nМасив A:");
        Console.WriteLine(string.Join(" ", A));

        Console.WriteLine("\nМасив B:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
                Console.Write(B[i, j] + "\t");
            Console.WriteLine();
        }

        double max = A[0], min = A[0], sum = 0, product = 1;

        foreach (int a in A)
        {
            if (a > max) max = a;
            if (a < min) min = a;
            sum += a;
            product *= a;
        }
        foreach (double b in B)
        {
            if (b > max) max = b;
            if (b < min) min = b;
            sum += b;
            product *= b;
        }

        int sumEvenA = 0;
        foreach (int a in A)
            if (a % 2 == 0) sumEvenA += a;

        double sumOddCols = 0;
        for (int j = 1; j < 4; j += 2)
            for (int i = 0; i < 3; i++)
                sumOddCols += B[i, j];

        Console.WriteLine($"\nЗагальний максимум: {max}");
        Console.WriteLine($"Загальний мінімум: {min}");
        Console.WriteLine($"Загальна сума: {sum}");
        Console.WriteLine($"Загальний добуток: {product}");
        Console.WriteLine($"Сума парних елементів A: {sumEvenA}");
        Console.WriteLine($"Сума елементів непарних стовпців B (2-й і 4-й): {sumOddCols}");
    }

    static void Task2()
    {
        int n = 5;
        int[,] arr = new int[n, n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                arr[i, j] = rnd.Next(-100, 101);

        Console.WriteLine("Масив 5x5:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write(arr[i, j] + "\t");
            Console.WriteLine();
        }

        int maxVal = arr[0, 0], minVal = arr[0, 0];
        int maxIdx = 0, minIdx = 0, idx = 0;

        foreach (int v in arr)
        {
            if (v > maxVal) { maxVal = v; maxIdx = idx; }
            if (v < minVal) { minVal = v; minIdx = idx; }
            idx++;
        }

        int from = Math.Min(minIdx, maxIdx);
        int to = Math.Max(minIdx, maxIdx);

        long sumBetween = 0;
        idx = 0;
        foreach (int v in arr)
        {
            if (idx > from && idx < to) sumBetween += v;
            idx++;
        }

        Console.WriteLine($"\nМаксимум: {maxVal} (позиція {maxIdx})");
        Console.WriteLine($"Мінімум: {minVal} (позиція {minIdx})");
        Console.WriteLine($"Сума елементів між мінімумом і максимумом: {sumBetween}");
    }

    static void Task3()
    {
        int[,] A = { { 1, 2 }, { 3, 4 } };
        int[,] B = { { 5, 6 }, { 7, 8 } };
        int scalar = 3;

        Console.WriteLine("Матриця A:");
        PrintMatrix(A);
        Console.WriteLine("Матриця B:");
        PrintMatrix(B);

        Console.WriteLine($"\nA * {scalar}:");
        PrintMatrix(MultiplyByScalar(A, scalar));

        Console.WriteLine("\nA + B:");
        PrintMatrix(AddMatrices(A, B));

        Console.WriteLine("\nA * B:");
        PrintMatrix(MultiplyMatrices(A, B));
    }

    static int[,] MultiplyByScalar(int[,] m, int k)
    {
        int rows = m.GetLength(0), cols = m.GetLength(1);
        int[,] result = new int[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = m[i, j] * k;
        return result;
    }

    static int[,] AddMatrices(int[,] a, int[,] b)
    {
        int rows = a.GetLength(0), cols = a.GetLength(1);
        int[,] result = new int[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[i, j] = a[i, j] + b[i, j];
        return result;
    }

    static int[,] MultiplyMatrices(int[,] a, int[,] b)
    {
        int rowsA = a.GetLength(0), colsA = a.GetLength(1);
        int colsB = b.GetLength(1);
        int[,] result = new int[rowsA, colsB];

        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsB; j++)
                for (int k = 0; k < colsA; k++)
                    result[i, j] += a[i, k] * b[k, j];

        return result;
    }

    static void PrintMatrix(int[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++)
                Console.Write(m[i, j] + "\t");
            Console.WriteLine();
        }
    }
}