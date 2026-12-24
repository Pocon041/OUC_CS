#include<stdio.h>
#include<math.h>

int main()
{
	double p,p1,p2,r1=0.0036,r2=0.0225,y,y1;
	printf("请输入你的存款：");
	scanf("%lf",&p);
	printf("请输入你存入的时间为多少年") ;
	scanf("%lf",&y);
	y1=floor(y);
	p1=p*(y+r1);
	p2=p*(y1+r2);
	if(p1<p2)
	{
		printf("更有利的是一年制定期存款\n");
		printf("你所获得的本息和为%lf",p2); 
	}
	else
	{
		printf("更有利的是活期存款\n");
		printf("你所获得的本息和为%lf",p1) ;
	}
	return 0;
 } 
