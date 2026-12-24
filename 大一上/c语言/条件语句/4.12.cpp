#include<stdio.h>
#include<math.h>

int main()
{
	double x,y;
	printf("请输入坐标：");
	scanf("%lf%lf",&x,&y);
	if((fabs(x)-2)*(fabs(x)-2)+(fabs(y)-2)*(fabs(y)-2)<=1)
		printf("高度为10m\n");
	else
		printf("高度为零\n");
	return 0; 
} 
