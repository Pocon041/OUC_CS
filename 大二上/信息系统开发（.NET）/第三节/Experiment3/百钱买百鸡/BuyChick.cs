namespace Buy
{
	class BuyChick
	{
		static void Main(string[] args)
		{
			int moneyCock = 5, moneyHen = 3, money3Chick = 1;
			int money = 100;
			for (int numCock = 0; numCock <= money/moneyCock; numCock++)
			{
				for (int numHen = 0; numHen <= (int)money/moneyHen; numHen++) {
					int num3Chick = (100 - moneyCock * numCock - moneyHen * numHen) / money3Chick;
					if (num3Chick >= 0 && moneyCock * numCock + moneyHen * numHen + num3Chick == money)
						if(num3Chick*3+numCock+numHen==100)
							Console.WriteLine($"公鸡: {numCock}只,\t 母鸡: {numHen}只, \t小鸡: {num3Chick*3}只");
				}
			}
		}
	}	
}