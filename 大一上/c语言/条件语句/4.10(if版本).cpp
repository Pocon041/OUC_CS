#include<stdio.h>

int main()
{
	double I,p;
	printf("请输入你的月利润(RMB)："); 
	scanf("%lf",&I);
	if(I<=1e5) p=I*0.1; 
	else if(I<=2e5) 
		p=(I-1e5)*0.075+1e5*0.1;
	else if(I<=4e5) 
		p=(I-2e5)*0.05+1e5*0.075+1e5*0.1;
	else if(I<=6e5) 
		p=(I-4e5)*0.03+2e5*0.05+1e5*0.075+1e5*0.1;
	else if(I<=1e6) 
		p=(I-6e5)*0.015+2e5*0.03+2e5*0.05+1e5*0.075+1e5*0.1;
	else 
		p=(I-1e6)*0.01+4e5*0.015+2e5*0.03+2e5*0.05+1e5*0.075+1e5*0.1;
	printf("你的奖金为：%.2lf\n",p);
	return 0;
} 
