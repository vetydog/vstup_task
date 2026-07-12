namespace vstup_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Task 1
            //Console.WriteLine("It's easy to win forgiveness for being wrong;\n    being right is what gets you into real trouble\nBjarne Stroustrup");
            ////Task 2
            //int sum = 0;
            //int product = 1;

            //Console.Write("Число 1: ");
            //int num = Convert.ToInt32(Console.ReadLine());

            //int max = num;
            //int min = num;

            //sum += num;
            //product *= num;

            //for (int i = 1; i < 5; i++)
            //{
            //    Console.Write("Число " + (i + 1) + ": ");
            //    num = Convert.ToInt32(Console.ReadLine());

            //    sum += num;
            //    product *= num;

            //    if (num > max)
            //    {
            //        max = num;
            //    }

            //    if (num < min)
            //    {
            //        min = num;
            //    }
            //}

            //Console.WriteLine("Sum: " + sum);
            //Console.WriteLine("Product: " + product);
            //Console.WriteLine("Max: " + max);
            //Console.WriteLine("Min: " + min);

            //Task 3
            //Console.WriteLine("Enter 6-digit number: ");
            //string StringNum = Console.ReadLine();
            //string ReserveNum = "";
            //for (int i = 5; i >= 0; i--)
            //{
            //    ReserveNum += StringNum[i];
            //}
            //Console.WriteLine(ReserveNum);

            //Task 4
            //Console.Write("Enter start: ");
            //int start = int.Parse(Console.ReadLine());

            //Console.Write("Enter end: ");
            //int end = int.Parse(Console.ReadLine());

            //int a = 0;
            //int b = 1;

            //while (a <= end)
            //{
            //    if (a >= start)
            //    {
            //        Console.Write(a + " ");
            //    }

            //    int c = a + b;
            //    a = b;
            //    b = c;
            //}

            //Task 5
            //Console.Write("Enter A: ");
            //int A = int.Parse(Console.ReadLine());

            //Console.Write("Enter B: ");
            //int B = int.Parse(Console.ReadLine());

            //for (int i = A; i <= B; i++)
            //{
            //    for (int j = 0; j < i; j++)
            //    {
            //        Console.Write(i+ " ");
            //    }
            //    Console.WriteLine();
            //}

            //Task 6
            //Console.Write("Enter line length: ");
            //int length = int.Parse(Console.ReadLine());

            //Console.Write("Enter symbol: ");
            //char symbol = char.Parse(Console.ReadLine());

            //Console.Write("Enter direction (h - horizontal, v - vertical): ");
            //char direction = char.Parse(Console.ReadLine());

            //if (direction == 'h')
            //{
            //    for (int i = 0; i < length; i++)
            //    {
            //        Console.Write(symbol);
            //    }
            //}
            //else if (direction == 'v')
            //{
            //    for (int i = 0; i < length; i++)
            //    {
            //        Console.WriteLine(symbol);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Wrong direction!");
            //}

            //Task 7
            //Console.Write("Enter N: ");
            //int N = int.Parse(Console.ReadLine());

            //for (int i = 1; i <= N; i++)
            //{
            //    int number = i;
            //    int reverse = 0;

            //    while (number > 0)
            //    {
            //        reverse = reverse * 10 + number % 10;
            //        number /= 10;
            //    }

            //    if (i == reverse)
            //    {
            //        Console.Write(i + " ");
            //    }
            //}

            //Task 8
            Console.Write("Enter N: ");
            int N = int.Parse(Console.ReadLine());

            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }

                Console.WriteLine();
            } 
        }
    }
}
