using System;

class Program
{
    static void Main()
    {
        // ===== BÀI 1 =====
        Console.WriteLine("Bài 1:");
        for (int i = 1; i <= 100; i++)
        {
            Console.Write(i + " ");
        }
        Console.WriteLine("\n");

        // ===== BÀI 2 =====
        Console.WriteLine("Bài 2:");
        Console.Write("Nhập n: ");
        int n2 = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n2; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine("\n");

        // ===== BÀI 3 =====
        Console.WriteLine("Bài 3:");
        Console.Write("Nhập n: ");
        int n3 = int.Parse(Console.ReadLine());

        int sum = 0;
        for (int i = 1; i <= n3; i++)
        {
            sum += i;
        }
        Console.WriteLine("Tổng = " + sum);
        Console.WriteLine();

        // ===== BÀI 4 =====
        Console.WriteLine("Bài 4:");
        Console.Write("Nhập số: ");
        int x = int.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(x + " x " + i + " = " + (x * i));
        }
        Console.WriteLine();

        // ===== BÀI 5 =====
        Console.WriteLine("Bài 5:");
        Console.Write("Nhập n: ");
        int n5 = int.Parse(Console.ReadLine());

        long fact = 1;
        for (int i = 1; i <= n5; i++)
        {
            fact *= i;
        }
        Console.WriteLine("Giai thừa = " + fact);
        Console.WriteLine();

        // ===== BÀI 6 =====
        Console.WriteLine("Bài 6:");
        Console.Write("Nhập n: ");
        int n6 = int.Parse(Console.ReadLine());

        double s = 0;
        for (int i = 1; i <= n6; i++)
        {
            s += 1.0 / i;
        }
        Console.WriteLine("Tổng = " + s);
        Console.WriteLine();

        // ===== BÀI 7 =====
        Console.WriteLine("Bài 7:");
        Console.Write("Nhập n: ");
        int n7 = int.Parse(Console.ReadLine());

        int a = 1, b = 1;
        for (int i = 1; i <= n7; i++)
        {
            Console.Write(a + " ");
            int temp = a + b;
            a = b;
            b = temp;
        }
        Console.WriteLine("\n");

        // ===== BÀI 8 =====
        Console.WriteLine("Bài 8:");
        Console.Write("Nhập m: ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Nhập n: ");
        int n8 = int.Parse(Console.ReadLine());

        for (int i = 1; i <= m; i++)
        {
            for (int j = 1; j <= n8; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        // ===== BÀI 9 =====
        Console.WriteLine("Bài 9:");
        Console.Write("Nhập h: ");
        int h = int.Parse(Console.ReadLine());

        for (int i = 1; i <= h; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        // ===== BÀI 10 =====
        Console.WriteLine("Bài 10:");
        Console.Write("Nhập h: ");
        int h10 = int.Parse(Console.ReadLine());

        for (int i = 1; i <= h10; i++)
        {
            for (int j = 1; j <= h10 - i; j++)
            {
                Console.Write(" ");
            }
            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
    }
}