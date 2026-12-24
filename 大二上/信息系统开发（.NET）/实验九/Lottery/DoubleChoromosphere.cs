using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lottery
{


	public class DoubleChoromosphere
	{
		public int[] numbers = new int[33];

		public void InitializeNumbers()
		{
			for (int i = 1; i <= 33; i++)
			{
				numbers[i-1] = i;
			}
		}


		private Random random = new Random();
		public int[] redNumbers { get; set; }
		
		public int blueNumber { get; set; }
		
		public DoubleChoromosphere() 
		{
			redNumbers = new int[6];
			InitializeNumbers();
			//MessageBox.Show(numbers[1].ToString());
		}
		public void InsertionSort(int[] array)
		{
			int n = array.Length;
			for (int i = 1; i < n; i++)
			{
				int key = array[i]; 
				int j = i - 1;
				while (j >= 0 && array[j] > key)
				{
					array[j + 1] = array[j];
					j--;
				}
				array[j + 1] = key;
			}
		}
		public void Selector(int[] redNumbers, int  blueNumber)
		{
			InitializeNumbers();
			int n=redNumbers.Length;
			int site = 33;  //定义下限
			for (int i = 0; i < redNumbers.Length; i++) 
			{
				int index=random.Next(0,site-1);
				redNumbers[i] = numbers[index];
				numbers[index] =numbers[site-1];
				site--;
			}
			this.blueNumber=random.Next(1,16);
		}
	}
}
