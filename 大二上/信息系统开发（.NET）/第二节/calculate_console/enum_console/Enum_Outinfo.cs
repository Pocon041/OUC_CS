using System;

enum MyEn
{
	a=101,
	b,	//102
	c=207,
	d,	//208
	e,	//209
	f,	//210
	g	//211
}

namespace enum_console
{
	class Enum_Outinfo
	{
		static void Main()
		{
			//MyEn fifthElement = MyEn.e;
			int index=(int)MyEn.e;
			Console.WriteLine("第5个枚举元素的序号是："+index);
		}
	}
}