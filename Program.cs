namespace Delegates
{
    internal class Program
    {
        static int[] arr = { 10, 9, 8, 7, 6, 1, 2, 3, 4, 5 };
        static int even_nums = 0;
        static int odd_nums = 0;
        static int prime_nums = 0;
        static int fibonacci_nums = 0;

        public delegate void WorkWithArray(int[] arr);
        static void Main(string[] args)
        {
            WorkWithArray even = GetEvenNumbers;
            WorkWithArray odd = GetOddNumbers;
            WorkWithArray prime = GetPrimeNumbers;
            WorkWithArray fib = GetFibonacciNumbers;

            even(arr);
            odd(arr);
            prime(arr);
            fib(arr);

        }

        static void GetEvenNumbers(int[] arr)
        {
            Console.WriteLine("Even numbers : ");
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    even_nums++;
                    Console.Write($"{arr[i]} ");
                }
            }
            Console.WriteLine();
        }
        static void GetOddNumbers(int[] arr)
        {
            Console.WriteLine("Odd numbers : ");
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 != 0)
                {
                    odd_nums++;
                    Console.Write($"{arr[i]} ");
                }
            }
            Console.WriteLine();
        }
        static void GetPrimeNumbers(int[] arr)
        {
            Console.WriteLine("Prime numbers : ");
            for (int i = 0; i < arr.Length; i++)
            {
                bool isPrime = true;
                if (arr[i] < 2)
                    isPrime = false;

                for (int j = 2; j < arr[i]; j++)
                {
                    if (arr[i] % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    prime_nums++;
                    Console.Write($"{arr[i]} ");
                }
            }
            Console.WriteLine();
        }
        static void GetFibonacciNumbers(int[] arr)
        {
            Console.WriteLine("Fibonacci numbers : ");
            for (int i = 0; i < arr.Length; i++)
            {
                int a = 0, b = 1;
                while (b < arr[i])
                {
                    int temp = a + b;
                    a = b;
                    b = temp;
                }

                if ((arr[i] == 0 || arr[i] == b))
                {
                    fibonacci_nums++;
                    Console.Write($"{arr[i]} ");
                }
            }
            Console.WriteLine();
        }

    }
}
