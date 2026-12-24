using System;

namespace Count1
{
    class Count_1
    {
        static void Main(string[] args)
        {
            int m = 3, n = 5;
            bool a = ((m == m++) && (n == n--)), b = ((m == ++m) || (n == n--));
            Console.WriteLine("m="+m);Console.WriteLine();
            Console.WriteLine("n="+n);Console.WriteLine();
            Console.WriteLine("(m == m++)&&(n == n--)的值为" + a);
            Console.WriteLine();
            Console.WriteLine("(m == ++m) || (n == n--)的值为" + b);
        }
    }
}