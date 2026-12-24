//1-2/3+3/5-4/7…… 
#include<stdio.h>
#define N 20

int main()
{
	int z=1,m=1,i,s=1;
	double t,sum;
	for(i=1;i<=N;i++)
	{
		t=1.0*s*z/m;
		sum+=t;
		z++;
		m+=2;
		s=-s;
	}
	printf("数列和为：%lf",sum);
}
