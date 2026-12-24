//4.9
#include<stdio.h>

int main()
{
	int num,t,a,b,i=0,weight=0;
	printf("请输入一个非负整数：");
	scanf("%d",&num);
	t=num;
 	printf("逆序为："); 
	do
	{
		a=num%10;
		num=num/10;
		printf("%d",a);
		i++;
		if(weight==0) weight=1;
		else weight=weight*10;
	}while(num>0);
	printf("\n这个数是%d位数\n",i);
	printf("各位数字是:");
	while(i>0)
	{
		b=t/weight;
		t=t%weight;
		weight=weight/10;
		i--;
		printf("%d ",b);
	}
	printf("\n");
}