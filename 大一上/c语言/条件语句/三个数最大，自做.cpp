//三个数中最大值，要求使用条件语句嵌套，测试时体现1 2 3的全排列 
#include<stdio.h>

int main()
{
	int a,b,c,max;
	scanf("%d %d %d",&a,&b,&c);
	if(a>b)
	{
		if(a>c)
			max=a;
		else
			max=c; 
	}
	else
	{
		if(b>c)
			max=b;
		else
			max=c;
	}
	printf("最大值为%d",max);
	return 0;
}
