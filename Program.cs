using System;
using System.Linq;

namespace Exercise4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Largest of 3 numbers
            Console.WriteLine("Nhập 3 số:");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            Console.WriteLine("Số lớn nhất = " + FindLargest(a, b, c));

            // 2. Factorial
            Console.Write("Nhập n để tính giai thừa: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine($"{n}! = " + Factorial(n));

            // 3. Prime check
            Console.Write("Nhập số để kiểm tra nguyên tố: ");
            int p = int.Parse(Console.ReadLine());
            Console.WriteLine($"{p} {(IsPrime(p) ? "là" : "không là")} số nguyên tố");

            // 4a. Prime numbers < N
            Console.Write("Nhập N để in tất cả số nguyên tố nhỏ hơn N: ");
            int n1 = int.Parse(Console.ReadLine());
            PrintPrimesLessThan(n1);

            // 4b. First N primes
            Console.Write("Nhập N để in ra N số nguyên tố đầu tiên: ");
            int N = int.Parse(Console.ReadLine());
            PrintFirstNPrimes(N);

            // 5. Perfect numbers < 1000
            Console.WriteLine("Các số hoàn hảo nhỏ hơn 1000:");
            for (int i = 1; i < 1000; i++)
                if (IsPerfect(i)) Console.WriteLine(i);

            // 6. Pangram
            Console.Write("Nhập chuỗi để kiểm tra Pangram: ");
            string s = Console.ReadLine();
            Console.WriteLine(IsPangram(s) ? "Chuỗi là pangram" : "Chuỗi KHÔNG là pangram");
        }

        static int FindLargest(int a, int b, int c) => Math.Max(a, Math.Max(b, c));

        static int FindLargestVarArg(params int[] numbers)
        {
            if (numbers.Length == 0)
                throw new ArgumentException("At least one number required");
            return numbers.Max();
        }

        static long Factorial(int n)
        {
            if (n < 0) throw new ArgumentException("Non-negative only");
            long result = 1;
            for (int i = 1; i <= n; i++) result *= i;
            return result;
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }

        static void PrintPrimesLessThan(int n)
        {
            for (int i = 2; i < n; i++)
                if (IsPrime(i)) Console.Write(i + " ");
            Console.WriteLine();
        }

        static void PrintFirstNPrimes(int N)
        {
            int count = 0, num = 2;
            while (count < N)
            {
                if (IsPrime(num))
                {
                    Console.Write(num + " ");
                    count++;
                }
                num++;
            }
            Console.WriteLine();
        }

        static bool IsPerfect(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n / 2; i++)
                if (n % i == 0) sum += i;
            return sum == n;
        }

        static bool IsPangram(string str)
        {
            str = str.ToLower();
            for (char c = 'a'; c <= 'z'; c++)
                if (!str.Contains(c)) return false;
            return true;
        }
    }
}
