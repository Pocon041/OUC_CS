#include<stdio.h>

int main()
{
	int a,b;
	scanf("%d%d",&a,&b);
	if (b>a)
	{
	
		a=a+b;
		b=a-b;
		a=a-b;
	}
	else
		;
	printf("%d,%d",a,b);
	return 0;
}
