#include<stdio.h>

int isleap(int year)
{
	if(year%400==0||year%4==0&&year%100!=0)
		return (1);
	else
		return (0);
}

int main()
{
	int sy=2020,fy=2100,i=0;
	printf("从%d到%d的闰年有\n",sy,fy);
	while(sy<fy)
	{
		if(isleap(sy))
		{
		printf("%-6d",sy);
		i++;
			if(i%10==0)
				putchar('\n');
		}
	sy++;
	}
	if(i%10!=0)
		putchar('\n');
	printf("共有%d个闰年\n",i);
	return 0;
}
