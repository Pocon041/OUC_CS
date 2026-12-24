namespace DaffNum
{
	class DaffoNum
	{
        const int N = 500;

		static bool isDaffNum(int n)
		{
			int sum = 0;
			int temp = n;
			while (temp > 0) 
			{
				int wight = temp%10;
				sum += wight * wight * wight;
				temp /= 10;
			}
			if(sum==n) return true;
			return false;
		}
        static void Main(string[] args)
		{
			for (int i = 100; i < N; i++) 
			{
				if (isDaffNum(i)) { Console.WriteLine(i); }
			}
		}
	}
}