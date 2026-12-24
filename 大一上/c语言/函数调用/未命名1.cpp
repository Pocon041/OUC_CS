#include<stdio.h>

int juedui(int x)
{
	x>0?(x=x):(x=-x);
	return x;
}

int main()
{
	int a;
	printf("请输入一个整数："); 
	scanf("%d",&a);
	a=juedui(a);
	printf("该数的绝对值是：%d",a);
	return 0;
}


